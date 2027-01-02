// Wispwild: boot, main loop, camera, story beats, saving.
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { EffectComposer } from 'three/addons/postprocessing/EffectComposer.js';
import { RenderPass } from 'three/addons/postprocessing/RenderPass.js';
import { UnrealBloomPass } from 'three/addons/postprocessing/UnrealBloomPass.js';
import { OutputPass } from 'three/addons/postprocessing/OutputPass.js';
import { FinishPass, makeTarget } from './post.js';
import { U, SKY, makeSky, makeCloudSea, patchLit, DETAIL, mattModel } from './shaders.js';
const patchLitMat = (color) => patchLit(new THREE.MeshLambertMaterial({ color, flatShading: true }));
import { soften } from './soften.js';
import { dress } from './dress.js';
import { buildWorld, growOne, groundJobs, makeGround, worldKey, updateWorld, world, P, groundAt, rng, colliders, LAKE, placeProp, regionAt, CINDER_ISLES, SOLO, MOON, SUN, SHELL, STORM, levelAt, ROADS } from './world.js';
import { initFx, updateFx, setFxScale, burst, glowSprite, spawn, lightBeam, tickBeacons } from './fx.js';
import { initAudio, updateAudio, sfx, setAwake, setMusic } from './audio.js';
import { initInput, pollInput, consumeMouse, input, rumble } from './input.js';
import { ui, WISP_INFO, VIEW_BTN, DPAD_UP } from './ui.js';
import { Player } from './player.js';
import { loadCast } from './cast.js';
import { populate, Motes, Keeper, Gloomling, Gloomwing } from './entities.js';
import { Fight } from './fight.js';
import { placeFoes } from './foes.js';
import { Spells, COOLDOWN, comboKey } from './spells.js';
import { Quests, BLOSSOMS_PER_HEART } from './quests.js';
import { Wonders } from './wonders.js';
import { Cinder } from './cinder.js';
import { Rime } from './rime.js';
import { Clock } from './clock.js';
import { Tide } from './tide.js';
import { Guardians } from './guardians.js';
import { Keepsakes } from './keepsakes.js';
import { Bond } from './bond.js';
import { Cheer } from './cheer.js';
import { Vista } from './vista.js';
import { drawLogo } from './logo.js';
import { Atlas, worldOfLevel } from './atlas.js';
import { SkyRay } from './skyray.js';
import { Charms } from './charms.js';
import { Missions } from './missions.js';
import { Sun } from './sun.js';
import { Folk } from './folk.js';
import { Bloom } from './bloom.js';
import { Moon } from './moon.js';
import { Dune } from './dune.js';
import { Storm } from './storm.js';
import { Prism } from './prism.js';
import { Echo } from './echo.js';
import { Cap } from './cap.js';
import { Bub } from './bub.js';
import { Tee } from './tee.js';
import { Roll } from './roll.js';
import { Ring } from './ring.js';
import { Year } from './year.js';
import { Tind } from './tind.js';
import { Weir } from './weir.js';
import { Wool } from './wool.js';
import { Waterstair } from './waterstair.js';
import { Barn } from './barn.js';
import { Roundhouse } from './roundhouse.js';
import { Lodestar } from './lodestar.js';
import { Trun } from './trun.js';
import { Lode } from './lode.js';
import { Slip } from './slip.js';
import { Sway } from './sway.js';
import { Span } from './span.js';
import { Mum } from './mum.js';
import { Gliss } from './gliss.js';
import { Kiln } from './kiln.js';
import { Oak } from './oak.js';
import { Spin } from './spin.js';
import { Playhouse } from './playhouse.js';
import { Rimelight } from './rimelight.js';
import { Backdrop } from './backdrop.js';
import { Feats } from './feats.js';
import { Spire } from './spire.js';
import { Well } from './well.js';
import { Tower } from './tower.js';
import { Forge } from './forge.js';
import { Vault } from './vault.js';
import { Grotto } from './grotto.js';
import { Thornkeep } from './thornkeep.js';
import { Pyramid } from './pyramid.js';
import { StormTower } from './stormtower.js';
import { Kaleido } from './kaleido.js';
import { Sporeway } from './sporeway.js';
import { Bell } from './bell.js';
import { Scalehouse } from './scalehouse.js';
import { Mill } from './mill.js';
import { Gyre } from './gyre.js';
import { Almanac } from './almanac.js';
import { Granary } from './granary.js';
import { CIsles } from './cisles.js';
import { Voyage } from './voyage.js';
import { Home } from './home.js';
import { Story, CHAPTERS } from './story.js';
import { Road, sunIcon } from './road.js';
import { Giant } from './giant.js';
import { Opening } from './opening.js';
import { skin } from './beasts.js';
import { SableHouse } from './cottage.js';
import { HotAir } from './hotair.js';
import { Surf } from './surf.js';
import { Peal } from './peal.js';
import { Glim } from './glim.js';
import { Hush } from './hush.js';
import { Lands } from './lands.js';
import { Loss } from './loss.js';
import { Cold } from './cold.js';
import { Dawn } from './dawn.js';
import { Kin } from './kin.js';
import { showLevel, levelFor, lookOf, LOOK, placeNew } from './levels.js';

const params = new URLSearchParams(location.search);
const QUALITY_KEY = 'wispwild-quality', SLOT_KEY = 'wispwild-slot', SLOTS = 3;
// Three saves. The first keeps the key the game always used, so a save from before there were slots is Save 1.
const slotKey = (n) => 'wispwild-save-v1' + (n > 1 ? `-${n}` : ''), readSlot = (n) => { try { const s = JSON.parse(localStorage.getItem(slotKey(n))); return s && s.wisps ? s : null; } catch (e) { return null; } };
const slotNums = Array.from({ length: SLOTS }, (_, i) => i + 1);
let slot = Math.min(SLOTS, Math.max(1, parseInt(localStorage.getItem(SLOT_KEY), 10) || 1));
if (!sessionStorage.getItem('wispwild-begin') && !readSlot(slot)) slot = slotNums.find(readSlot) || slot; // the last one played was erased: offer one that is not
const SAVE_KEY = slotKey(slot);
// If the last visit never finished loading (a console tab that ran out of memory), start on Low so it cannot keep crashing.
const BOOT_KEY = 'wispwild-booting', crashed = !params.get('q') && localStorage.getItem(BOOT_KEY) && (localStorage.getItem(QUALITY_KEY) ?? '1') !== '0';
if (crashed) localStorage.setItem(QUALITY_KEY, '0');
try { localStorage.setItem(BOOT_KEY, '1'); } catch (e) { /* private mode */ }
const quality = Math.min(2, Math.max(0, parseInt(params.get('q') ?? localStorage.getItem(QUALITY_KEY) ?? '1', 10)));
DETAIL.on = quality > 0;
const QNAMES = ['Low', 'Medium', 'High'];

const canvas = document.getElementById('game');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: quality > 0, powerPreference: 'high-performance' });
renderer.shadowMap.enabled = true; renderer.shadowMap.type = quality > 0 ? THREE.PCFSoftShadowMap : THREE.PCFShadowMap;
if (quality === 0) { // Low: a shadow edge is made of five looks at the shadow map instead of some twenty-five, for every pixel of every surface
  const C = THREE.ShaderChunk, a = C.shadowmap_pars_fragment.indexOf('#if defined( SHADOWMAP_TYPE_PCF )'), b = C.shadowmap_pars_fragment.indexOf('#elif defined( SHADOWMAP_TYPE_PCF_SOFT )');
  if (a > 0 && b > a) C.shadowmap_pars_fragment = C.shadowmap_pars_fragment.slice(0, a) + `#if defined( SHADOWMAP_TYPE_PCF )
    vec2 tx = shadowRadius * 0.75 / shadowMapSize; vec2 q = shadowCoord.xy; float z = shadowCoord.z;
    shadow = ( texture2DCompare( shadowMap, q, z ) * 2.0 + texture2DCompare( shadowMap, q + vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( -tx.x * 0.4, tx.y ), z )
      + texture2DCompare( shadowMap, q - vec2( tx.x, tx.y * 0.4 ), z ) + texture2DCompare( shadowMap, q + vec2( tx.x * 0.4, -tx.y ), z ) ) / 6.0;
  ` + C.shadowmap_pars_fragment.slice(b); }
renderer.toneMapping = THREE.ACESFilmicToneMapping; renderer.toneMappingExposure = 0.98;
const scene = new THREE.Scene();
scene.fog = new THREE.Fog(0x7d8aa6, 60, 430);
const camera = new THREE.PerspectiveCamera(58, 1, 0.3, 1500);

const sunDir = new THREE.Vector3(-0.55, 0.62, 0.56).normalize();
const hemi = new THREE.HemisphereLight(0x8fa3c8, 0x3a3f55, 2.6); scene.add(hemi);
const sun = new THREE.DirectionalLight(0xc7d3f0, 1.4); sun.castShadow = true;
const shR = new THREE.Vector3(), shU = new THREE.Vector3(), SH = [1024, 2048, 2048][quality]; sun.shadow.mapSize.set(SH, SH);
Object.assign(sun.shadow.camera, { left: -42, right: 42, top: 42, bottom: -42, near: 1, far: 220 }); sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.06;
scene.add(sun, sun.target);
const skyWarm = { value: 0 }, skyDim = { value: 1 };
const sky = makeSky(sunDir); sky.scale.setScalar(1000); sky.material.uniforms.uGlobal = skyWarm; sky.material.uniforms.uDim = skyDim; scene.add(sky);
const cloudSea = makeCloudSea(); cloudSea.material.uniforms.uGlobal = skyWarm; cloudSea.material.uniforms.uDim = skyDim; scene.add(cloudSea);

let composer = null, bloom = null, resScale = 1, renderPass = null, finish = null;
function setupComposer() {
  if (quality === 0) return;
  composer = new EffectComposer(renderer, makeTarget(renderer, quality === 2 ? 4 : 2)); // real antialiasing, and a depth texture for the contact shadows
  composer.addPass(renderPass = new RenderPass(scene, camera));
  composer.addPass(finish = new FinishPass(camera, quality === 2 ? 14 : 8));
  bloom = new UnrealBloomPass(new THREE.Vector2(640, 360), 0.42, 0.6, 1.0); composer.addPass(bloom);
  composer.addPass(new OutputPass());
}
function resize() {
  const w = innerWidth, h = innerHeight, base = [0.8, 1, Math.min(devicePixelRatio || 1, 1.5)][quality];
  // cap the internal height: TVs report 4K, which is too many pixels for a browser game
  const pr = Math.min(base, 1260 / h) * resScale;
  renderer.setPixelRatio(pr); renderer.setSize(w, h, false);
  if (composer) { composer.setPixelRatio(pr); composer.setSize(w, h); }
  camera.aspect = w / h; camera.updateProjectionMatrix(); setFxScale(h * pr);
}
addEventListener('resize', resize);

// ---------- game state ----------
const G = { quality,
  scene, camera, time: 0, platforms: [], player: null, MAIN_Y: 2, MIST_Y: 4, dark: 0, darkT: 0, region: 'home', mode: 'loading', cut: null, ferry: null, warm: 0, shakeAmt: 0,
  state: freshState(),
  shake(a) { this.shakeAmt = Math.max(this.shakeAmt, a); },
  stopT: 0, slowT: 0, gloomTurn: null, gloomRest: 0,
  hitStop(t) { this.stopT = Math.max(this.stopT, t); }, // a blow lands: play all but stands still for a moment
  slowMo(t) { this.slowT = Math.max(this.slowT, t); }, // a last-instant dodge: a breath of slow motion
  addMotes(n) { n = Math.round(n * (this.moteMul || 1)); this.state.motes += n; for (let i = 0; i < n; i++) sfx('mote'); ui.motes(this.state.motes); queueSave(); },
  banner(a, b, c) { ui.banner(a, b, c); },
  hearts() { return ORDER.map((id) => this.heartOf[id]).concat(this.lands ? this.lands.hearts() : []).concat(this.sun ? [this.sun.heart] : []); },
  awakeAt(x, z) { return this.hearts().some((h) => h.wave > 0 && Math.hypot(x - h.pos.x, z - h.pos.z) < h.wave); },
  // Light is: anywhere an awake heartstone reaches, or inside the glow of any lit lamp on any isle.
  inLight(x, z, margin = 0) {
    if (this.awakeAt(x, z)) return true;
    for (const b of this.allLamps) if (b.lit && Math.hypot(x - b.pos.x, z - b.pos.z) < b.radius - 2 - margin) return true;
    return false;
  },
  lightPushAt(x, z) {
    for (const b of this.allLamps) { if (!b.lit) continue; const dx = x - b.pos.x, dz = z - b.pos.z, d = Math.hypot(dx, dz); if (d < b.radius - 2) return { x: dx / (d || 1), z: dz / (d || 1) }; }
    return null;
  },
  hintOnce(key, text, secs = 8) { if (this.state.seen[key]) return; this.state.seen[key] = 1; ui.hint(text, secs); },
  onNearDodge() { rumble(0.25, 0.6, 120); G.player.dodgeCd = Math.min(G.player.dodgeCd, 0.15); }, // you may dodge again at once
  onHushWakes(part) { if (!part) ui.banner('the last dark', 'The Hush', 'It was told to keep the light safe, and it won\'t let go'); sfx('terra'); this.shake(0.6); },
  onHushDefeated(h) {
    h.clear(); h.obj.visible = false; sfx('heart'); rumble(1, 1, 900); this.shake(1); ui.flash(0.9, '#fff3d0');
    burst(h.pos, { n: 200, color: 0xffd27a, speed: 18, life: 2, size: 0.9 }); burst(h.pos, { n: 80, color: 0x8a5cf0, speed: 9, life: 1.2, size: 0.7 });
    for (const g of this.gloomlings) if (g.add && !g.dead) g.die(this, true);
    this.heart3.setProgress(3); this.dawnT = 1.6; // the last heartstone wakes by itself a moment later
  },
  // One of an isle's three lamps has been lit (brazier, spring, chime or pyre).
  onLamp(l) {
    const I = ISLE[l.isle], arr = this.state[I.lampKey]; arr[l.id] = 1; const n = arr.reduce((a, c) => a + c, 0); this.heartOf[l.isle].setProgress(n); rumble(0.6, 0.6, 300);
    if (n < 3) { ui.banner(I.one, `${n} of 3`, I.sub); ui.objective(`${I.goal} &nbsp; ${n} / 3`, 9); }
    else { ui.banner(I.all[0], I.all[1], I.all[2]); ui.objective(I.wake, 14); if (l.isle === 'mist') { LAKE.level = Math.max(LAKE.level, -8.6); sfx('heart'); } }
    if (l.isle === 'main' && n === 1) this.hintOnce('gloom', 'Gloomlings hate the light. Stand somewhere colorful and they\'ll back away.', 9);
    save();
  },
  onSpring(sp) { this.onLamp(sp); },
  onBrazier(b) { this.onLamp(b); },
  onSpark(sp) {
    const s = this.state; s.sparks[sp.id] = 1; sp.take(); sfx('spark'); rumble(0.3, 0.6, 200); burst(sp.pos, { n: 40, color: 0xffc8e6, speed: 6, life: 1, size: 0.45 });
    const n = Object.keys(s.sparks).length; ui.sparks(n, this.sparks.length); ui.hint(n === 1 ? `You found a lost sparkling! There are ${this.sparks.length} of them hidden around the islands, usually somewhere tricky to reach. Sable would love to hear about them.` : `Sparkling found &nbsp; ${n} / ${this.sparks.length}`, n === 1 ? 10 : 4); save();
  },
  spinWindmill() { this.millSpin = 14; if (!this.state.seen.mill) { this.state.seen.mill = 1; sfx('windmill'); const p = world.windmill.position; for (let i = 0; i < 10; i++) this.motes.add(new THREE.Vector3(p.x + (Math.random() - 0.5) * 7, p.y + 7 + Math.random() * 3, p.z + 4 + (Math.random() - 0.5) * 5), false); ui.hint('The old mill starts turning again.', 5); save(); } },
};
G.onEmberfallAwake = () => { // the flame has landed (hotair.js)
  ui.banner('the isle of', 'Emberfall', 'is awake'); growHome(true); showLevel(G, G.level); save();
};
G.onMistmereAwake = () => { // the last water has reached the lake (surf.js)
  ui.banner('the isle of', 'Mistmere', 'is awake'); growHome(true); showLevel(G, G.level); save();
};
G.onGalecrestAwake = () => { // the great bell has rung (peal.js)
  ui.banner('the isle of', 'Galecrest', 'is awake'); growHome(true); showLevel(G, G.level); save();
};
G.onDuskmoorAwake = () => { // the dome is broken and the lights have gone up (glim.js)
  ui.banner('the isle of', 'Duskmoor', 'is awake'); growHome(true); showLevel(G, G.level); save();
};
G.waking = () => Object.values(G.showpiece || {}).some((m) => m.busy); // missions, their chiefs and new outfits wait until an isle has finished waking
window.__G = G; window.__R = renderer; G.P = P; G.regionAt = regionAt; G.groundAt = groundAt; G.ui = ui; G.save = () => save();
// The isles in story order. Each has three lamps of its own kind and a heartstone; waking the heartstone sets `flag`.
const ISLE = {
  main: { name: 'Emberfall', flag: 'heart', lampKey: 'braziers', wave: 96, one: 'brazier lit', sub: 'Color returns where the fire reaches', goal: 'Take the piece of the sun from the top of the tower', all: ['all three burn', 'The heart stirs', 'Go to the heartstone at the center of the isle'], wake: 'Wake the heartstone at the center of the isle' },
  mist: { name: 'Mistmere', flag: 'heart2', lampKey: 'springs', wave: 66, one: 'a spring wakes', sub: 'Water remembers the way', goal: 'Get the piece out of the spring, up at the top', all: ['all three run', 'The lake returns', 'Wade out to the heartstone in the middle'], wake: 'Wake the heartstone on the islet in the lake' },
  gale: { name: 'Galecrest', flag: 'heart4', lampKey: 'chimes', wave: 64, one: 'a chime rings', sub: 'The wind carries it across the isle', goal: 'Ring the great bell, and shake the piece out of it', all: ['all three ring', 'The heart stirs', 'Go to the heartstone at the center of the isle'], wake: 'Wake the heartstone at the center of Galecrest' },
  dusk: { name: 'Duskmoor', flag: 'heart5', lampKey: 'pyres', wave: 68, one: 'a pyre burns', sub: 'The dark draws back', goal: 'Gather the lost lights before Moss does', all: ['all three burn', 'The heart stirs', 'Go to the heartstone in the middle of the moor'], wake: 'Wake the heartstone in the middle of Duskmoor' },
  hush: { name: 'Hushpeak', flag: 'heart3', wave: 60 },
  cinder: { name: 'Cinderglass', flag: 'heart6', wave: 75 },
  cspout: { name: 'Spoutfield', flag: 'heart7', wave: 64, goal: 'Light the three forges of Spoutfield' },
  craft: { name: 'Pumice Drift', flag: 'heart8', wave: 70, goal: 'Ring the three glass bells of Pumice Drift' },
  chollow: { name: 'Cinder Hollow', flag: 'heart9', wave: 64, goal: 'Douse the three ember nests of Cinder Hollow' },
  rime: { name: 'Rimehollow', flag: 'heart10', wave: 82, goal: 'Light the three watchfires of Rimehollow' },
  clock: { name: 'Clockroot', flag: 'heart11', wave: 76, goal: 'Wind the three clocks of Clockroot' },
  tide: { name: 'Tidewell', flag: 'heart12', wave: 80, goal: 'Sound the three conch shrines of Tidewell' },
  dune: { name: 'Dunereach', flag: 'heart15', wave: 86, goal: 'Wake the three sundials of Dunereach' },
  storm: { name: 'Stormcrest', flag: 'heart16', wave: 86, goal: 'Strike the three lightning rods of Stormcrest' },
  prism: { name: 'Prismhold', flag: 'heart17', wave: 86, goal: 'Light the three prism lamps of Prismhold' },
  echo: { name: 'Echovale', flag: 'heart18', wave: 86, goal: 'Light the three echo lamps of Echovale' },
  cap: { name: 'Capwood', flag: 'heart19', wave: 86, goal: 'Light the three glowcaps of Capwood' },
  bub: { name: 'Bubblemere', flag: 'heart20', wave: 86, goal: 'Light the three pearl lamps of Bubblemere' },
  tee: { name: 'Teeterfall', flag: 'heart21', wave: 86, goal: 'Light the three brass lamps of Teeterfall' },
  roll: { name: 'Tumbledown', flag: 'heart22', wave: 90, goal: 'Ring the three gongs of Tumbledown' },
  ring: { name: 'Ringwold', flag: 'heart23', wave: 90, goal: 'Light the three beacons of Ringwold' },
  year: { name: 'Yearwood', flag: 'heart24', wave: 90, goal: 'Light the three beacons of Yearwood' },
  tind: { name: 'Tinderfell', flag: 'heart25', wave: 90, goal: 'Light the three beacons of Tinderfell' },
  weir: { name: 'Weirholm', flag: 'heart26', wave: 90, goal: 'Light the three beacons of Weirholm' },
  wool: { name: 'Woolbright', flag: 'heart27', wave: 90, goal: 'Light the three beacons of Woolbright' },
  trun: { name: 'Trundlewick', flag: 'heart28', wave: 90, goal: 'Light the three beacons of Trundlewick' },
  lode: { name: 'Lodemoor', flag: 'heart29', wave: 90, goal: 'Light the three beacons of Lodemoor' },
  slip: { name: 'Slipdale', flag: 'heart30', wave: 90, goal: 'Light the three kilns of Slipdale' },
  sway: { name: 'Swaybough', flag: 'heart31', wave: 90, goal: 'Light the three canopy lanterns of Swaybough' },
  span: { name: 'Spanfell', flag: 'heart32', wave: 90, goal: 'Light the three beacons of Spanfell' },
  mum: { name: 'Mummerfold', flag: 'heart33', wave: 90, goal: 'Light the three stage lanterns of Mummerfold' },
  gliss: { name: 'Glissmere', flag: 'heart34', wave: 90, goal: 'Light the three frost lanterns of Glissmere' },
  moon: { name: 'Hollowmoon', flag: 'heart14', wave: 86, goal: 'Light the three moon beacons of Hollowmoon' },
  bloom: { name: 'Bloomreach', flag: 'heart13', wave: 84, goal: 'Open the three sunflowers of Bloomreach' },
};
const ORDER = ['main', 'mist', 'gale', 'dusk', 'hush', ...CINDER_ISLES, ...SOLO];
const known = (id) => SOLO.includes(id) ? !!G.state.wonders?.[id] : !CINDER_ISLES.includes(id) || !!G.state.wonders?.cinder; // Cinderglass stays off the lists until the telescope finds it
const sum = (a) => a.reduce((x, y) => x + y, 0);
function freshState() { return { wisps: [], slot1: null, slot2: null, braziers: [0, 0, 0], springs: [0, 0, 0], chimes: [0, 0, 0], pyres: [0, 0, 0], heart: false, heart2: false, heart3: false, heart4: false, heart5: false, sparks: {}, sparkTier: 0, blossoms: {}, solved: {}, runBest: {}, wonders: {}, caches: {}, lighthouse: false, crown: false, motes: 0, motesTaken: {}, maxHp: 3, seen: {}, up: {}, checkpoint: 'home' }; }
// test hook: step the game without rendering, with scripted input
window.__sim = (n, inp = {}) => { for (let i = 0; i < n; i++) { Object.assign(input, { moveX: 0, moveY: 0, lookX: 0, lookY: 0 }, inp.axes || {}); for (const a of ['jump', 'dodge', 'spell1', 'spell2', 'combo', 'swap1', 'swap2', 'pause', 'interact', 'up', 'down', 'confirm', 'back', 'map', 'call', 'run', 'swing', 'page1', 'page2']) { input.held[a] = !!(inp.held && inp.held.includes(a)); input.pressed[a] = i === 0 && !!(inp.press && inp.press.includes(a)); } update(1 / 60); } };
let saveT = 0; function queueSave() { saveT = 1.5; }
function save() { try { localStorage.setItem(SAVE_KEY, JSON.stringify(G.state)); } catch (e) { /* storage may be off */ } }
function load() { try { const s = JSON.parse(localStorage.getItem(SAVE_KEY)); if (s && s.wisps) Object.assign(G.state, s); } catch (e) { /* fresh start */ } }

// ---------- camera ----------
G.turnCamera = (yaw, pitch = 0.2) => { cam.yaw = yaw; cam.pitch = pitch; }; // which way it looks; call snapCamera after
G.startHeart = (isle) => wakeHeart(isle); // the heartstone scene, when something other than the prompt sets it off
G.snapCamera = () => updateCamera(0, true);
const cam = window.__cam = { yaw: 0, pitch: 0.29, dist: 8.0, target: new THREE.Vector3(), idle: 0, distNow: 8.0 };
const camPos = new THREE.Vector3(), CAM_MIN = 5, THIN = 1.9;
G.cam = cam; G.input = input; G.simmed = !!params.get('sim');
function updateCamera(dt, snap = false) {
  const pl = G.player, [mdx, mdy] = consumeMouse();
  if (!G.cut && G.mode === 'play') {
    const lx = input.lookX, ly = input.lookY;
    cam.yaw -= lx * 2.9 * dt + mdx * 0.0026; cam.pitch += ly * 1.9 * dt + mdy * 0.002;
    cam.idle = (lx || ly || mdx || mdy) ? 0 : cam.idle + dt;
    const sp = Math.hypot(pl.vel.x, pl.vel.z);
    if (cam.idle > 1.1 && sp > 2 && input.usingPad) { // drift behind the player when they aren't steering the camera
      let d = (pl.yaw - Math.PI) - cam.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); if (Math.abs(d) < 2.3) cam.yaw += d * Math.min(1, dt * 0.9);
    }
    cam.pitch = Math.min(1.15, Math.max(-0.85, cam.pitch)); // below level the view turns up toward the sky
  }
  const wantDist = G.cut ? 20 : G.ray?.riding ? 13 : (pl.gliding ? 10.5 : 8.0) + (G.camOut || 0) + (G.missions?.active?.camOut || 0); cam.distNow += (wantDist - cam.distNow) * Math.min(1, dt * 2);
  const tx = pl.pos.x, ty = pl.pos.y + 1.7 + (G.missions?.active?.camOut || 0) * 0.28, /* look up at something big */ tz = pl.pos.z;
  if (snap) cam.target.set(tx, ty, tz); else { const k = Math.min(1, dt * 12); cam.target.x += (tx - cam.target.x) * k; cam.target.z += (tz - cam.target.z) * k; cam.target.y += (ty - cam.target.y) * Math.min(1, dt * 7); }
  const cp = Math.cos(cam.pitch);
  // pull the camera in if a tree, rock or building sits between it and the player
  const up = Math.max(0, -cam.pitch) / 0.85; // 0 at level, 1 when looking all the way up
  let dist = cam.distNow * (1 - 0.42 * up); const hx = Math.sin(cam.yaw) * cp, hy = Math.sin(cam.pitch), hz = Math.cos(cam.yaw) * cp;
  // never closer than CAM_MIN: if something blocks nearer than that, lift the camera over it instead of zooming into the player
  // It keeps still while things pass by: what is thin (a trunk, a post) is let through unless the camera itself would stand in it, and
  // for what is big it moves over gently, stays there a moment, and only then drifts back. It never jumps from one frame to the next.
  let lift = 0;
  for (let d = 2.5; d <= dist; d += 0.75) {
    const x = cam.target.x + hx * d, y = cam.target.y + hy * d, z = cam.target.z + hz * d; let hit = null;
    for (const c of colliders) { const r = (c.cr ?? c.r) + 0.2; if (r < THIN && d < dist - 1.6) continue; if (y < (c.ctop ?? c.top) && y > (c.bottom ?? -1e9) && (x - c.x) ** 2 + (z - c.z) ** 2 < r * r && (pl.pos.x - c.x) ** 2 + (pl.pos.z - c.z) ** 2 > (r + 1) ** 2) { hit = c; break; } }
    if (hit) { dist = Math.max(CAM_MIN, d - 0.9); if (d - 0.9 < CAM_MIN) lift = Math.min(4, Math.max(0, (hit.ctop ?? hit.top) - y + 0.6)); break; }
  }
  const soft = (now, to, inward, outward) => now + (to - now) * Math.min(1, dt * (to < now ? inward : outward));
  if (snap || cam.clip === undefined) { cam.clip = dist; cam.lift = lift; cam.hold = 0; }
  if (dist < cam.clip - 0.05 || lift > cam.lift + 0.05) { cam.block = (cam.block || 0) + dt; if (cam.block > 0.15) { cam.hold = 0.7; cam.clip = Math.min(cam.clip, soft(cam.clip, dist, 3.5, 1)); if (lift > cam.lift) cam.lift = soft(cam.lift, lift, 1, 2.2); } }
  else { cam.block = 0; if ((cam.hold = (cam.hold || 0) - dt) <= 0) { cam.clip = soft(cam.clip, dist, 3.5, 1.3); cam.lift = soft(cam.lift, lift, 1.3, 2.2); } }
  dist = cam.clip;
  camPos.set(cam.target.x + hx * dist, cam.target.y + hy * dist + 0.6 + cam.lift, cam.target.z + hz * dist);
  // don't sink into hills: follow the ground from the hero to the camera, so that an island floating overhead is not taken for a hill
  { let g = -1e9; for (let k = 1; k <= 4; k++) { const u = k / 4, y = cam.target.y + (camPos.y - cam.target.y) * u; g = groundAt(cam.target.x + (camPos.x - cam.target.x) * u, cam.target.z + (camPos.z - cam.target.z) * u, Math.max(y + 0.8, g + 1.5)); }
    const need = g > -1e8 ? Math.max(0, g + 1.1 - camPos.y) : 0; if (snap || cam.hill === undefined) cam.hill = need; cam.hill = soft(cam.hill, need, 2, 7); camPos.y += Math.max(cam.hill, need - 0.7); }
  G.camPos = camPos; G.camDist = camPos.distanceTo(cam.target);
  if (G.shakeAmt > 0) { camPos.x += (Math.random() - 0.5) * G.shakeAmt; camPos.y += (Math.random() - 0.5) * G.shakeAmt; G.shakeAmt = Math.max(0, G.shakeAmt - dt * 1.6); }
  cam.tall = (cam.tall || 0) + ((G.camUp || 0) - (cam.tall || 0)) * Math.min(1, dt * 1.5); G.camUp = 0; // asked for again every frame by whatever is that tall
  camera.position.copy(camPos); camera.lookAt(cam.target.x, cam.target.y + up * up * 11 + cam.tall * (1 - up) * Math.max(0, 1 - Math.max(0, cam.pitch - 0.3) * 2), cam.target.z); // aim high when looking up
  sky.position.copy(camera.position); cloudSea.position.x = camera.position.x; cloudSea.position.z = camera.position.z; // the cloud sea is endless: it follows you to other worlds
  G.backdrop?.update(dt);
}

// ---------- story beats ----------
const SPAWN = { down: () => P('down', 126, 6), holl: () => P('holl', 0, -88), fair: () => P('fair', -30, 52), reed: () => P('reed', -112, 5), wick: () => P('wick', 0, 74), gliss: () => P('gliss', 0, 40), mum: () => P('mum', 0, 38), span: () => P('span', 0, 38), sway: () => P('sway', 0, 38), slip: () => P('slip', 0, 38), lode: () => P('lode', 0, 38), trun: () => P('trun', 0, 38), wool: () => P('wool', 0, 38), weir: () => P('weir', 0, 38), tind: () => P('tind', 0, 38), year: () => P('year', 0, 38), ring: () => P('ring', 0, 38), roll: () => P('roll', 0, 38), tee: () => P('tee', 0, 38), bub: () => P('bub', 0, 38), cap: () => P('cap', 0, 38), echo: () => P('echo', 0, 38), prism: () => P('prism', 0, 38), storm: () => P('storm', 0, 38), spire: () => P('spire', 0, 7), dune: () => P('dune', 0, 38), moon: () => P('moon', 0, 22), bloom: () => P('bloom', 0, 38), sun: () => P('sun', 0, 40), shell: () => P('shell', 0, 26), home: () => P('home', 3, 8), main: () => P('main', 0, 47), mist: () => P('mist', -38, 0), hush: () => P('hush', -28, 0), arena: () => P('arena', 0, 13), gale: () => P('gale', 34, 0), dusk: () => P('dusk', 0, -35), cinder: () => P('cinder', 0, 36), cspout: () => P('cspout', 27, 0), craft: () => P('craft', -38, 0), chollow: () => P('chollow', 0, 34), rime: () => P('rime', 3, 36), clock: () => P('clock', 3, 33), tide: () => P('tide', 3, 38) };
function respawn(full) {
  const pl = G.player; G.ray?.drop(); ui.flash(1, '#0b0f1a'); if (full && G.dawn.fainted()) { pl.hp = pl.maxHp; pl.iframes = 1.5; return; }
  if (full) { pl.hp = pl.maxHp; G.hush.reset(G); for (const g of G.guardians.all) if (g.awake) g.reset(); for (const g of G.gloomlings) if (g.add && !g.dead) { g.dead = true; g.obj.visible = false; } if (G.street.on) G.street.again(); pl.teleport(G.cold.spawnAt(G.state.checkpoint) || G.road.spawnAt(G.state.checkpoint) || SPAWN[G.state.checkpoint](), Math.PI); ui.hint(G.road.S.rest[G.state.checkpoint] ? 'You wake up by the lamp.' : 'You wake up somewhere safe.', 4); }
  else pl.teleport(pl.lastSafe.clone());
  pl.iframes = 1.5; updateCamera(0, true);
}
G.join = (kind) => { if (!G.state.wisps.includes(kind)) G.state.wisps.push(kind); slotWisps(); }; // a wisp comes along, with no fuss made
G.slotWisps = () => slotWisps(); G.levelOf = (id) => levelFor(id); G.lightUp = () => applyLighthouse(false);
function slotWisps() {
  const s = G.state; if (s.slot1 && !s.wisps.includes(s.slot1)) s.slot1 = null; if (s.slot2 && !s.wisps.includes(s.slot2)) s.slot2 = null;
  if (!s.slot1) s.slot1 = s.wisps.find((w) => w !== s.slot2) || null; if (!s.slot2) s.slot2 = s.wisps.find((w) => w !== s.slot1) || null;
  s.wisps.forEach((k, i) => { G.wisps[k].friend = true; G.wisps[k].slot = i; }); G.friendCount = s.wisps.length;
  G.player.canGlide = s.wisps.includes('gale');
}
const WISP_BLURB = {
  ember: ['Ember', `<span class="btn x">X</span> throws fire. It lights, and it burns.`, `Ember sets light to anything dry.`],
  gale: ['Gale', `Hold <span class="btn a">A</span> in the air to glide. Its spell is a gust of wind.`, `Hold <span class="btn a">A</span> in the air to glide. A gust in mid-air lifts you once. <span class="btn">RT</span> joins your two wisps into one bigger spell.`],
  tide: ['Tide', `Throws water. It runs uphill in the old flumes, grows seeds and puts out fire.`, `Water the brown seed pods and see what grows. Tide pairs with every other wisp: try Geyser, Frostpath and Bloom on <span class="btn">RT</span>.`],
  terra: ['Terra', `Raises a pillar of stone under your feet, or under your foes.`, `Stand still and cast Terra to ride a pillar up. Left and right on the d-pad change which wisps are ready. Every pair makes a different <span class="btn">RT</span> spell.`],
};
function befriend(kind) {
  const s = G.state, w = G.wisps[kind]; if (s.wisps.includes(kind)) return;
  s.wisps.push(kind); slotWisps(); sfx('wisp'); rumble(0.5, 0.8, 400); w.pulse = 2; G.player.oneShot('Cheer', 1.2);
  burst(w.obj.position, { n: 60, color: w.color, speed: 7, life: 1.2, size: 0.5 });
  const [name, sub, hint] = WISP_BLURB[kind]; ui.banner('a wisp joins you', name, sub); ui.hint(hint, 12);
  if (kind === 'ember') ui.objective('Cross the bridge to Emberfall. There\'s a piece of the sun at the top of the tower', 12);
  if (kind === 'tide') ui.objective(ISLE.mist.goal, 12);
  save();
}
function keeperLines() {
  const s = G.state;
  if (!s.wisps.length) return [['You\'re awake! Oh, thank goodness. That\'s three years, you know. I put a blanket on you when it snowed.', 'We haven\'t had a morning since the sun broke. The pieces came down all over the islands. If we got them back, I think we could mend it.', 'There\'s one up that tower on Emberfall. Take Ember with you. That\'s Ember, over there. It\'s been wanting to meet you for nine days.']];
  if (G.road.waiting() > 0) { const first = !s.lighthouse, n = G.road.count(), last = n >= G.missions.gate; return [first ? ['Is that it? Can I hold it? No, better not. My hands are shaking.', 'I know where it goes. Come on.'] : last ? ['That\'s the last one. That\'s all of them.', 'Go on, then. You do it.'] : [[`That's ${n}! Come on, let's get it up there with the rest.`, 'Another one! Careful, careful. Up it goes.', 'Look at you. You\'ve got straw on you. Come on, let\'s put it with the others.'][n % 3]], () => G.road.place(() => { if (first) ui.say('Sable, keeper of the lantern', ['You can see it from everywhere, now. Anybody who looks up will know somebody\'s home.', 'Thirteen more. That\'s not so many. That\'s fewer than fourteen.'], () => G.road.after()); else G.road.after(); })]; }
  if (s.sparkTier < SPARK_REWARDS.length && Object.keys(s.sparks).length >= SPARK_REWARDS[s.sparkTier][0]) { const r = SPARK_REWARDS[s.sparkTier]; return [[r[1], `They brought you something. ${r[2]}.`], () => { s.sparkTier++; r[3](s); applyUpgrades(); sfx('wisp'); ui.banner('the sparklings thank you', r[2].split(':')[0], r[2].split(':')[1] || ''); save(); }]; }
  if (G.loss.canSup()) return [['There you are. That\'s nine of them up there now. Come and sit down before you fall down.', 'I\'ve made soup.'], () => G.loss.supper()];
  if (s.heart3 && G.loss.due()) return [['You go on ahead. I\'ll be along when I\'ve found my good hat.']];
  if (s.heart3 && !G.loss.S.done) { const q = G.road.next(); return [['Half the sky lit up last night. I was so proud I burned the toast.', q ? `There\'s still a piece at ${q.name}. Come home when you\'ve got it, and I\'ll make us a real supper.` : 'Go and get cleaned up. Supper\'s nearly ready.']]; }
  if (s.wonders?.cinder && !s.ship) return [['So you saw it through the telescope? A whole world made of fire, just hanging there? Orrin always swore it was real, and I never believed a word of it.', 'Then it\'s time I showed you something. There\'s a ship under that big sheet off the west cliff. It\'s Orrin\'s ship, the Wayfarer.', 'It sailed home on its own, the same day the sun broke. There was nobody on board, and the kettle was still warm.', 'The ship remembers the way Orrin went. I\'ve always been too scared to follow. But I think you could.'], () => { s.ship = 1; G.voyage.reveal(false); save(); }];
  if (G.story.ready()) return null; // a chapter ends: the scene is in story.js
  if (s.sunEnd) return [['Good morning.', 'I say that to everyone now. I even say it to the lantern.', 'The roof\'s still leaking, by the way. Whenever you get a minute.']];
  if (G.story.gateOpen()) return [['The gate to the sun\'s open. It\'s the big bright one in the middle of the star map.', 'Take your time. Eat something first.']];
  if (s.heart3 && G.story.S.told >= 1) { const q = G.road.next(); return [{
    1: s.wonders?.cinder ? ['Orrin used to stop by the heartstones, to get warm. If anything got left behind out there, that\'s where I\'d look.', 'I\'m not worried about you. I\'m only standing out here because I like the fresh air.'] : ['Orrin used to say that old telescope on Duskmoor could see right past our sky. You have to light the five star stones around it first.', 'I never believed it. But then, I never thought the sun would fall in my yard.'],
    2: ['I can\'t stop thinking about that voice. "Thank you for collecting them for me." As if you\'d been out doing its shopping!', q ? `There's still a piece out by ${q.name}, if I've counted right. And I've counted a lot.` : 'I like them up in the lighthouse. I can see them from bed.'],
  }[Math.min(2, G.story.S.told)] || ['Go on. I\'ll be here.']]; }
  if (s.heart5) return [['That\'s Duskmoor lit up! I never thought I\'d see that. I could see the lights go up from here.', 'There\'s a piece on Hushpeak, right at the top. Something\'s sitting on it, and it\'s the same something that\'s been putting out all the lights.', 'The ferry stone will take you there. Bring everybody. And stop by Pip\'s workshop first.']];
  if (s.heart4) return [['Can you hear that? Those are the bells on Galecrest! I haven\'t heard them in years.', 'There\'s a piece on Duskmoor, south of here. It\'s the darkest of all the islands. You\'ll want to stay near a light.', 'There are lots of little lost lights out there, too. They\'ll follow you, if you let them.']];
  if (s.heart2) return [['The lake\'s full! I can hear the water from here.', 'The next piece is on Galecrest, a long way west. It\'s all bells over there, and they used to ring all day long.', 'You ring them with wind. And don\'t bother climbing. Use a gust near a bell and it\'ll throw you right up to it. People used to cross the whole island that way.']];
  if (s.heart && s.lighthouse) return [s.wick?.night ? ['The next piece is on Mistmere. Take the ferry stone, by the east dock.', 'There used to be a lake there, with slides that ran uphill. Orrin used to ride them on a tea tray. I\'ve never laughed so hard.'] : ['There\'s a piece up at Highwick, north of Emberfall. It\'s a farming village. They used to have a harvest dance.', 'Their balloon\'s been sitting in the stone circle on Emberfall for weeks, with nobody in it. You could take it home for them.', 'Or there\'s one on Mistmere, if you\'d rather get wet. The ferry stone goes there.']];
  if (s.heart) return [['Look at all that color! I\'d honestly forgotten that grass was green.']];
  if (!s.wisps.includes('gale')) return [['The bridge is that way. The piece is right at the top of the tall tower.', 'The stairs fell down years ago, but there\'s old hay all over the place. When it burns, the hot air will lift you right off your feet. That\'s how my laundry ended up on the lighthouse.']];
  return [['I can see it from my window at night, up on that tower. It\'s been getting smaller.', 'Watch out for the gloomlings. They\'ll run over and stamp out any fire they can reach. Give them a whack with your staff, or jump on their heads. They hate that.']];
}
// ---------- home grows: Pip's workshop, where motes buy upgrades ----------
const UPGRADES = [
  { id: 'magnet', name: 'Mote lure', desc: 'motes fly to you from further away', cost: 20 },
  { id: 'light', name: 'Brighter wisps', desc: 'your circle of color grows', cost: 30 },
  { id: 'swift', name: 'Quick hands', desc: 'spells are ready again sooner', cost: 40 },
  { id: 'heart', name: 'Stout heart', desc: 'one more heart', cost: 50 },
  { id: 'feather', name: 'Feather step', desc: 'jump a second time in mid-air', cost: 60 },
];
function applyUpgrades() { const u = G.state.up; G.magnet = u.magnet ? 9.5 : 4.6; G.cdRate = u.swift ? 1.4 : 1; G.comboRate = u.bond ? 1.7 : 1; G.player.canDouble = !!u.feather; G.player.airJumps = u.feather ? 1 : 0; if (G.home) G.home.apply(); G.charms?.apply(); }
G.applyUpgrades = () => applyUpgrades();
G.openShop = () => openShop(); // exposed for tools/shot.js
function openShop() {
  const s = G.state;
  ui.openPause(UPGRADES.map((u) => ({
    label: () => s.up[u.id] ? `${u.name} &nbsp;&middot;&nbsp; yours` : `${u.name}: ${u.desc} &nbsp;&middot;&nbsp; ${u.cost} motes`,
    act: () => {
      if (s.up[u.id]) return; if (s.motes < u.cost) { sfx('clang'); ui.hint(`You need ${u.cost - s.motes} more motes for that.`, 4); return; }
      s.motes -= u.cost; s.up[u.id] = 1; ui.motes(s.motes); sfx('buy'); rumble(0.4, 0.6, 200);
      if (u.id === 'heart') { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; }
      applyUpgrades(); save();
    },
  })).concat([{ label: () => `Leave &nbsp;&middot;&nbsp; you have ${s.motes} motes`, act: () => ui.closePause() }]), "Pip's workshop", false);
}
// Lantern Rest fills up as isles wake: stage 1 after Emberfall (Pip and a stall), stage 2 after Mistmere (a cottage and a well).
function growHome(announce) {
  const s = G.state, A = G.assets;
  if (s.heart && !G.pip) {
    G.pip = new Keeper('pip', P('home', 8.5, 11), scene); G.pip.model.rotation.y = -2.4;
    placeProp(scene, A.tent, 'home', 11, 13.2, 4.6, 2.3, 1.7); placeProp(scene, A.crate_A_big, 'home', 6.6, 13, 4.6, 0.5, 0.9); placeProp(scene, A.barrel, 'home', 11.4, 9.6, 4.6, 0, 0.7);
    if (announce) burst(G.pip.pos.clone().setY(G.pip.pos.y + 1), { n: 40, color: 0xffd98a, speed: 5, life: 1, size: 0.5 });
  }
  if (s.heart2 && !G.cottage) {
    G.cottage = placeProp(scene, A.building_home_B_blue, 'home', -9.5, 12.5, 6.4, 0.9, 3); placeProp(scene, A.building_well_blue, 'home', -3, 14, 4.6, 0, 1.3); placeProp(scene, A.flag_blue, 'home', -13, 8.5, 5, 1);
  }
}

// The end of the second chapter: every heart of the first five worlds is awake. The turn itself is Sable's (story.js).
const WORLD_HEARTS = ['heart', 'heart2', 'heart4', 'heart5', 'heart3', 'heart6', 'heart7', 'heart8', 'heart9', 'heart10', 'heart11', 'heart12'];
function solarDone() { return WORLD_HEARTS.every((k) => G.state[k]); }
function solarFinale() {
  const s = G.state, first = !s.solar; s.solar = 1;
  if (first) { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; G.addMotes(100); }
  ui.banner('every heart you\'ve found', 'Five worlds awake', first ? 'One more heart, and 100 motes' : ''); sfx('heart'); sfx('chime'); rumble(1, 1, 900); G.shake(0.6);
  burst(G.player.pos.clone().setY(G.player.pos.y + 2), { n: 160, color: 0xffe8a0, speed: 12, life: 2.2, size: 0.8, up: 6 });
  ui.objective(G.loss.gone() ? 'Get Orrin aboard, and sail home' : 'Sail home and talk to Sable', 14); save();
}
// What the Hush says as it goes: the end of the first chapter
function hushGoes() {
  const q = G.hush.hand?.position; if (q) { const pl = G.player.pos, d = new THREE.Vector3(pl.x - q.x, 0, pl.z - q.z); if (d.lengthSq() < 1) d.set(0, 0, 1); d.normalize(); G.camView = { pos: q.clone().addScaledVector(d, 5).add(new THREE.Vector3(-d.z * 2, 3, d.x * 2)), at: q.clone().setY(q.y + 0.3), fov: 40 }; }
  ui.say('What\'s left of the Hush', ['I\'m just the hand.', 'She said, "Fetch."'], () => { G.camView = null; ui.call('Ember', 'She? Who\'s she?', 4); ui.objective('Take the piece home to Sable', 14); });
}

// What Sable gives when enough sparklings are home: [count needed, what Sable says, reward text, what it does]
const SPARK_REWARDS = [
  [8, 'You\'ve brought eight of them home! Listen to them all chattering away.', 'Stout heart: one more heart', (s) => { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; }],
  [18, 'That\'s eighteen sparklings! There\'s hardly any room left in my lantern.', 'Kindled bond: combined spells are ready much sooner', (s) => { s.up.bond = 1; }],
  [30, 'Thirty of them! They\'ve started following Pip around everywhere.', 'Stout heart: one more heart', (s) => { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; }],
  [46, 'You found every single one. There isn\'t a lost sparkling left out there!', 'Lightbringer: a hundred motes, and their thanks', (s) => { s.motes += 100; ui.motes(s.motes); }],
];

function applyLighthouse(instant) { world.lampMat.color.set(0xffe9a8); world.beams.visible = true; G.lhGrow = instant ? 1 : 0; if (!G.lampGlow) { G.lampGlow = glowSprite(0xffd98a, 16, 0.9); G.lampGlow.position.set(0, 15.9, 0); world.lighthouse.add(G.lampGlow); } }
function wakeHeart(isle = 'main') { G.cut = { t: 0, stage: 0, isle, h: G.heartOf[isle] }; G.player.frozen = true; G.player.vel.set(0, 0, 0); ui.prompt(null); sfx('combo'); }
const WAVE = Object.fromEntries(Object.entries(ISLE).map(([k, v]) => [k, v.wave])); // how far each heartstone's colour reaches once awake
function updateCutscene(dt) {
  const c = G.cut, h = c.h, main = c.isle === 'main', dawn = c.isle === 'hush'; c.t += dt; cam.yaw += dt * 0.22; cam.pitch += (0.42 - cam.pitch) * dt;
  if (c.stage === 0 && c.t > 1.3) { c.stage = 1; h.awake = true; G.state[ISLE[c.isle].flag] = true; sfx('heart'); ui.flash(0.9, '#fff3d0'); rumble(1, 1, 900); G.shake(0.8); burst(h.pos.clone().setY(h.pos.y + 5), { n: 140, color: 0xffd27a, speed: 16, life: 1.8, size: 0.8 }); G.player.oneShot('Cheer', 3); }
  if (c.stage >= 1) { const t = Math.min(1, (c.t - 1.3) / 6); h.wave = WAVE[c.isle] * (1 - (1 - t) * (1 - t)); for (const g of G.gloomlings) if (!g.dead && !g.chief && g.isle === c.isle && (dawn || g.pos.distanceTo(h.pos) < h.wave)) g.die(G, true); /* a chief stands its ground */ if (dawn) U.uGlobal.value = t * t * (3 - 2 * t); }
  if (c.stage === 1 && c.t > 2.6) { c.stage = 2; if (dawn) ui.banner('the light is back', 'Dawn', 'Every isle is awake'); else ui.banner('the isle of', ISLE[c.isle].name, 'is awake'); }
  if (c.stage === 2 && c.t > 8.5) {
    G.cut = null; G.player.frozen = false; h.wave = WAVE[c.isle];
        growHome(true); showLevel(G, G.level);
    if (c.isle === 'cinder') { G.addMotes(40); G.state.wonders.rime = 1; ui.objective('The furnace is out. Sail on to Rimehollow', 14); }
    else if (CINDER_ISLES.includes(c.isle)) {
      const left = CINDER_ISLES.filter((id) => !G.state[ISLE[id].flag]).map((id) => ISLE[id].name); G.addMotes(40);
      if (!left.length) { ui.banner('a whole world', 'Cinderglass is awake', 'You feel stronger: one more heart'); G.state.maxHp += 1; G.player.maxHp = G.state.maxHp; G.player.hp = G.state.maxHp; ui.objective('All four isles of Cinderglass are awake', 14); }
      else { ui.objective(`${ISLE[c.isle].name} is awake. Still asleep: ${left.join(', ')}`, 14); ui.hint('The heart gives you 40 motes. The roads of hot air lead back to the landing isle and the Wayfarer.', 12); }
    }
    else if (c.isle === 'rime') { G.addMotes(50); G.state.wonders.clock = 1; ui.objective('Rimehollow is awake. A new world shines on the star map: Clockroot', 14); ui.hint('The Rime Heart gives you 50 motes, and its light finds a small world close to the sun. Take the Wayfarer\'s helm.', 12); }
    else if (c.isle === 'clock') { G.addMotes(50); G.state.wonders.tide = 1; ui.objective('Clockroot is awake. A new world shines on the star map: Tidewell', 14); ui.hint('The Root Heart gives you 50 motes. Its clocks all point the same way: to a blue world far from the sun.', 12); }
    else if (c.isle === 'tide') { G.addMotes(50); if (!solarDone()) { ui.objective('Get Orrin aboard, and sail home', 14); } }
    else if (G.story.woke(c.isle)) { /* chapters three to five: story.js says what comes next */ }
    else if (!main && !dawn) { ui.objective(`${ISLE[c.isle].name} is awake. The dark is not gone yet.`, 14); ui.hint('Talk to Sable at Lantern Rest.', 12); }
    if (dawn) { U.uGlobal.value = 1; ui.objective('Every isle is awake', 14); if (solarDone()) solarFinale(); hushGoes(); }
    else if (c.isle === 'tide' && solarDone()) solarFinale();
    save();
  }
}

// ---------- wind roads ----------
// A road wakes once the ferry serves the isles at both of its ends and you can glide.
const isleOpen = (id) => { const s = G.state; return CINDER_ISLES.includes(id) || SOLO.includes(id) || id === 'home' || id === 'main' || (id === 'wick' && s.heart) || (id === 'reed' && s.heart2) || (id === 'down' && s.heart4) || (id === 'holl' && s.heart5) || (id === 'fair' && s.heart3 && (G.loss?.S.supper || s.fair?.met)) || (id === 'mist' && s.heart && s.lighthouse) || (id === 'gale' && s.heart2) || (id === 'dusk' && s.heart4) || (id === 'hush' && (s.heart5 || s.heart3)); };
const roadOpen = (r) => G.player.canGlide && isleOpen(r.from) && isleOpen(r.to);
const CACHE_NOTES = {
  down: ['It\'s completely silent here. I dropped a pin to check. I couldn\'t hear it.', 'There\'s something huge asleep on the hill, and it\'s got ears. I didn\'t wake it up to see what it was, and I\'ve regretted that ever since.'],
  holl: ['I fell asleep on somebody\'s doorstep last night. When I woke up, the house had gone.', 'Always knock before you go into a house here. Some of them kick.'],
  fair: ['I won a goldfish at the fair! I let it go in the sea on the way home. It looked happy.', 'If you\'ve come this far, you deserve a rest. Sit down, and somebody will bring you something to eat on a stick.'],
  reed: ['Every boat\'s in the harbor, and there\'s nobody out at sea. That can\'t be right.', 'I asked a little girl how many boats there are. She told me straight away. Then she told me how many there should be.'],
  wick: ['I knocked on every door in Highwick. A voice told me there was nobody home. I was almost convinced.', 'All the fires are out in this village. If you\'ve got a light with you, try dropping it down the chimneys.'],
  mist: ['I put these stepping stones here so that nobody would have to wait for the ferry. The ferry was always late.', 'Let the rising air carry you up, then glide to the next stone. Don\'t aim for the clouds. I tried that once.'],
  gale: ['The wind on Galecrest will carry you if you trust it. You have to jump first, though. That\'s the hard part.', 'I\'ve left some motes here for whoever comes by next. You could leave some too, if you\'re feeling kind.'],
  dusk: ['Try not to glide to Duskmoor at night. It\'s always night on Duskmoor, so this isn\'t very useful advice.', 'The dark here will hurt you if you stand in it for too long. Find a lantern, and if there isn\'t one, light one.'],
  cspout: ['The fountains here go off in a rhythm. Count along with them, and you\'ll know when it\'s safe to go.', 'If you splash one of these fountains, it turns to stone and you can climb it. Just don\'t sneeze fire on it when you\'re at the top. I did.'],
  craft: ['Pumice stone floats on lava! Nobody ever believes me until they\'re standing on it.', 'The current here goes round in a circle. Blow some wind while you\'re on the raft and you can steer it, like a sail.'],
  chollow: ['Those little fire creatures in the Hollow eat flames, so fire only makes them stronger. I learned that the hard way.', 'They hate water even more than I hate wet socks. Soak their nests properly and they\'ll go out for good.'],
  hush: ['The last island is so quiet because something up there is listening.', 'Bring plenty of light with you, and bring your friends. I didn\'t bring either, so this is where I turned back.'],
};
function openCache(c) {
  const s = G.state; s.caches[c.to] = 1; c.lid.rotation.x = -1.2; c.lid.position.z = -0.3; c.glow.visible = false;
  sfx('spark'); burst(c.pos.clone().setY(c.pos.y + 1), { n: 40, color: 0xffd27a, speed: 6, life: 0.9, size: 0.45, up: 2 }); G.addMotes(15); save();
  ui.say(`A wayfarer's note (${Object.keys(s.caches).length} of ${G.caches.length})`, CACHE_NOTES[c.to].concat(['There are 15 motes tucked under this note. It\'s signed: Orrin.']));
}
function updateRoads(dt) {
  const pl = G.player.pos;
  if (G.ferryStone) G.ferryStone.beam.visible = !G.ferry && !!(G.state.heart && G.state.lighthouse);
  for (const v of G.roadVents) { const open = roadOpen(v.road); if (open) v.timer = 1; if (v.beam) v.beam.visible = open; const d = Math.hypot(pl.x - v.pos.x, pl.z - v.pos.z);
    if (d < 4 && Math.abs(pl.y - v.pos.y) < 3) G.hintOnce(open ? 'road' : 'road-asleep', open ? 'A wind road. Step into the vent, ride the air up, then hold <span class="btn a">A</span> to glide to the next islet.' : 'This vent isn\'t working yet. It\'ll start once the ferry goes to the islands at both ends, and you can glide.', 9); }
}

// ---------- interaction ----------
function findInteract() {
  const pl = G.player.pos, s = G.state;
  for (const k of ['ember', 'gale', 'terra', 'tide']) { const w = G.wisps[k]; if (!w.friend && !G.state.loss?.wisps.includes(k) && w.obj.position.distanceTo(pl) < 4) return { html: `<span class="btn x">X</span> Reach out to the little light`, act: () => befriend(k) }; }
  if (G.pip && G.pip.pos.distanceTo(pl) < 3.6) return { html: `<span class="btn x">X</span> Visit Pip's workshop`, act: () => { if (s.seen.pip) return openShop(); s.seen.pip = 1; ui.say('Pip, the tinker', ['Oh, my first customer! I came over as soon as I saw the colors come back on Emberfall.', 'I\'m Pip, and I make things out of light. Bring me some of those little floating motes and I\'ll build you something useful. Have a look!'], openShop); } };
  { const q = G.road.S.lantern === 1 && G.road.waiting() === 0 && G.road.interact(pl); if (q) return q; } // the door is close to where Sable stands
  if (!G.loss.gone() && !G.dawn.S.done && G.keeper.pos.distanceTo(pl) < 3.6) return { html: `<span class="btn x">X</span> Talk to Sable`, act: () => { const said = keeperLines(); if (!said) return G.story.tell(); const [lines, done] = said; ui.say('Sable, keeper of the lantern', lines, done); } };
  if (G.orrin && G.orrin.pos.distanceTo(pl) < 3) return { html: `<span class="btn x">X</span> Talk to Orrin`, act: () => ui.say('Orrin, the wayfarer', HOME_ORRIN[G.orrinSaid = ((G.orrinSaid ?? -1) + 1) % HOME_ORRIN.length]) };
  for (const id of ORDER) { const h = G.heartOf[id]; if (id !== 'hush' && h.ready && !s[ISLE[id].flag] && h.pos.distanceTo(pl) < (id === 'main' ? 8 : 6)) return { html: `<span class="btn x">X</span> Wake the heartstone`, act: () => wakeHeart(id) }; }
  { const q = G.quests.interact(pl) || G.wonders.interact(pl) || G.cisles.interact(pl) || G.extras.reduce((q, m) => q || m.interact(pl), null) || G.voyage.interact(pl) || G.ray.interact(pl) || G.home.interact(pl) || G.guardians.callOut(); if (q) return q; }
  for (const c of G.caches) if (!s.caches[c.to] && c.pos.distanceTo(pl) < 2.8) return { html: `<span class="btn x">X</span> Open the wayfarer's cache`, act: () => openCache(c) };
  const fs = G.ferryStone;
  if (!G.ferry && Math.hypot(pl.x - fs.x, pl.z - fs.z) < 6.5 && Math.abs(pl.y - fs.top) < 3) {
    if (fs.at !== 'home') return { html: `<span class="btn x">X</span> Ride the ferry stone home`, act: () => startFerry('home') };
    const dests = [['mist', 'Mistmere', s.heart && s.lighthouse], ['gale', 'Galecrest', s.heart2], ['dusk', 'Duskmoor', s.heart4], ['hush', 'Hushpeak, the last isle', s.heart5 || s.heart3]].filter((d) => d[2]);
    if (dests.length === 1) return { html: `<span class="btn x">X</span> Ride the ferry stone to ${dests[0][1]}`, act: () => startFerry(dests[0][0]) };
    if (dests.length) return { html: `<span class="btn x">X</span> Ride the ferry stone`, act: () => ui.openPause(dests.map(([id, name]) => ({ label: () => name + (s[ISLE[id].flag] ? ' &nbsp;&middot;&nbsp; awake' : ''), act: () => { ui.closePause(); startFerry(id); } })).concat([{ label: () => 'Stay here', act: () => ui.closePause() }]), 'Where to?', false) };
    return { html: `<span class="btn x">X</span> Touch the ferry stone`, act: () => ui.hint('The ferry stone is asleep. It\'ll wake up once there\'s a light in the lighthouse.', 7) };
  }
  return null;
}
// ---------- the ferry stone: travel between Lantern Rest and Mistmere ----------
const FERRY_POS = () => Object.fromEntries(Object.entries(world.docks).map(([k, d]) => [k, d.pos.clone().addScaledVector(d.out, 3.9).setY(d.pos.y - 0.15)])); // the stone rests just beyond each jetty
function makeFerry(at) {
  const geo = new THREE.CylinderGeometry(2.6, 1.3, 1.1, 9); geo.translate(0, -0.55, 0);
  const mesh = new THREE.Mesh(geo, patchLitMat(0x8d7f78)); mesh.castShadow = true; mesh.receiveShadow = true; scene.add(mesh);
  const glow = glowSprite(0x7fe6ff, 7, 0.5); glow.position.y = -1.3; mesh.add(glow);
  const beam = lightBeam(0x7fe6ff, 18, 1.6); beam.position.y = -0.2; mesh.add(beam); // seen from across the isle once the stone is awake
  const p = FERRY_POS()[at]; G.ferryStone = { x: p.x, z: p.z, r: 2.6, top: p.y, bottom: p.y - 1.2, solid: true, at, mesh, glow, beam, vx: 0, vz: 0 }; mesh.position.copy(p); G.platforms.push(G.ferryStone);
}
// ---------- moving between levels ----------
// Walking or gliding into another level: a soft flash of its fog colour and its title.
function enterLevel(lv) {
  const prev = G.level; showLevel(G, lv); const L = lookOf(lv);
  if (G.mode !== 'play' || !prev) return;
  ui.flash(0.55, '#' + new THREE.Color(L.fog[G.state[ISLE[lv]?.flag] ? 1 : 0]).getHexString());
  if (!lv.startsWith('road-') && !prev.startsWith('road-')) ui.banner(lv === 'home' ? 'home' : 'you enter', L.name, L.sub);
  else if (!lv.startsWith('road-')) ui.banner('you reach', L.name, L.sub);
  else if (!G.state.seen['road-' + lv]) { G.state.seen['road-' + lv] = 1; ui.banner('a wind road', 'To ' + lookOf(lv.slice(5)).name, 'Ride the air from islet to islet'); }
}
function startFerry(to) {
  const fs = G.ferryStone; G.ferry = { t: 0, dest: to, moved: false };
  G.player.teleport(new THREE.Vector3(fs.x, fs.top, fs.z), G.player.yaw); sfx('combo'); rumble(0.5, 0.5, 300); ui.prompt(null); ui.fadeTo(1, 0.7);
}
// The ferry stone is the door between levels: the screen fades, and you step off at the other isle.
function updateFerry(dt) {
  const f = G.ferry, fs = G.ferryStone, pl = G.player; f.t += dt;
  pl.pos.set(fs.x, fs.top, fs.z); pl.vel.set(0, 0, 0); pl.grounded = true; pl.standingOn = fs;
  if (Math.random() < dt * 40) burst(new THREE.Vector3(fs.x, fs.top - 1, fs.z), { n: 1, color: 0x9fefff, speed: 2, life: 0.7, size: 0.4 });
  if (f.t < 0.8) { fs.top += dt * 3; fs.bottom = fs.top - 1.2; fs.mesh.position.y = fs.top; fs.mesh.rotation.y += dt * 2; return; }
  if (!f.moved) { // in the dark: move the stone, the player and the level
    f.moved = true; const p = FERRY_POS()[f.dest]; fs.x = p.x; fs.z = p.z; fs.top = p.y + 2.4; fs.bottom = fs.top - 1.2; fs.mesh.position.set(fs.x, fs.top, fs.z);
    pl.pos.set(fs.x, fs.top, fs.z); pl.lastSafe.copy(p); G.region = f.dest; showLevel(G, levelFor(f.dest)); updateCamera(0, true); f.wait = G.paintWorld() || { done: true };
  }
  if (f.wait) { if (!f.wait.done) { f.t = 0.85; return; } f.wait = null; ui.fadeTo(0, 1.1); }
  if (f.t < 1.6) { fs.top = Math.max(FERRY_POS()[f.dest].y, fs.top - dt * 3); fs.bottom = fs.top - 1.2; fs.mesh.position.y = fs.top; fs.mesh.rotation.y += dt; return; }
  {
    G.ferry = null; fs.at = f.dest; fs.top = FERRY_POS()[f.dest].y; fs.bottom = fs.top - 1.2; fs.mesh.position.y = fs.top; G.state.checkpoint = f.dest; sfx('land');
    const L = lookOf(f.dest); ui.banner(f.dest === 'home' ? 'home' : 'you arrive at', L.name, L.sub);
    if (f.dest === 'hush' && !G.state.seen.hush) { G.state.seen.hush = 1; ui.banner('the last isle', 'Hushpeak', 'Something at the top has been taking all the light'); ui.objective('Climb the floating tiers to the top', 14); ui.hint('Water the seed pods: each one throws you up to the next tier.', 12); }
    if (f.dest === 'gale' && !G.state.seen.gale) { G.state.seen.gale = 1; ui.banner('a windswept isle', 'Galecrest', 'Its bells hang silent in the sky'); ui.objective(ISLE.gale.goal, 12); }
    if (f.dest === 'dusk' && !G.state.seen.dusk) { G.state.seen.dusk = 1; ui.banner('the deep dark', 'Duskmoor', 'Lots of small lights are lost out there'); ui.objective(ISLE.dusk.goal, 12); }
    if (f.dest === 'mist' && !G.state.seen.mist) { G.state.seen.mist = 1; ui.banner('a silent isle', 'Mistmere', 'Its lake is dry and its springs are still'); ui.objective('Something blue is glowing up the path', 12); }
    save();
  }
}

function cycleSlot(which) {
  const s = G.state; if (s.wisps.length < 3) { if (s.wisps.length === 2) { [s.slot1, s.slot2] = [s.slot2, s.slot1]; sfx('ui'); } return; }
  const other = which === 1 ? s.slot2 : s.slot1, cur = which === 1 ? s.slot1 : s.slot2; let i = s.wisps.indexOf(cur);
  for (let n = 0; n < 4; n++) { i = (i + 1) % s.wisps.length; if (s.wisps[i] !== other) break; }
  if (which === 1) s.slot1 = s.wisps[i]; else s.slot2 = s.wisps[i]; sfx('ui'); G.wisps[s.wisps[i]].pulse = 1;
}

// ---------- lighting that follows the story ----------
const cA = new THREE.Color(), cB = new THREE.Color();

// Each level's own palette (sky, fog, light, cloud sea), blended over a second or two when you arrive.
const PKEYS = ['top', 'hor', 'fog', 'sun', 'hemi', 'sea'], PAL = Object.fromEntries(PKEYS.map((k) => [k, [new THREE.Color(), new THREE.Color()]]));
const SEA = cloudSea.material.uniforms, shA = new THREE.Color(0x3a4563), shB = new THREE.Color(0xe8a98c);
const shRA = [shA.r / SEA.aCol.value.r, shA.g / SEA.aCol.value.g, shA.b / SEA.aCol.value.b], shRB = [shB.r / SEA.bCol.value.r, shB.g / SEA.bCol.value.g, shB.b / SEA.bCol.value.b];
let palInit = false, fogK = 1;
function blendLook(dt) {
  const lk = lookOf(G.level), r = palInit ? Math.min(1, dt * 0.9) : 1; palInit = true;
  for (const k of PKEYS) for (let i = 0; i < 2; i++) PAL[k][i].lerp(cB.set(lk[k][i]), r);
  fogK += (lk.fogK - fogK) * r; setMusic(lk.music);
  SKY.asleepTop.copy(PAL.top[0]); SKY.awakeTop.copy(PAL.top[1]); SKY.asleepHor.copy(PAL.hor[0]); SKY.awakeHor.copy(PAL.hor[1]);
  SEA.aCol.value.copy(PAL.sea[0]); SEA.bCol.value.copy(PAL.sea[1]);
  const a = PAL.sea[0], b = PAL.sea[1]; SEA.aSh.value.setRGB(a.r * shRA[0], a.g * shRA[1], a.b * shRA[2]); SEA.bSh.value.setRGB(b.r * shRB[0], b.g * shRB[1], b.b * shRB[2]);
}

// Weather: a few particles around the player, different on every isle, gentler once it wakes.
const WX = { rate: [0.5, 1, 1.4][quality] }, wv = new THREE.Vector3(), wp = new THREE.Vector3();
let wxAcc = 0, boltT = 8;
function updateWeather(dt) {
  if (G.mode !== 'play' || G.ferry || G.voyage.travel) return;
  const lk = lookOf(G.level), k = G.warm, p = G.player.pos, R = (a) => (Math.random() * 2 - 1) * a;
  const per = { ash: 26 * (1 - 0.5 * (G.state.cinder?.vents || []).filter(Boolean).length / 3), embers: 16, rain: 110 * (1 - 0.75 * k), wind: 34, fireflies: 10, storm: 40 * (1 - k), pollen: 12, leaves: 20, spray: 18, snow: 40 * (1 - 0.6 * k) * (G.rime?.gusting ? 3 : 1) }[lk.weather] || 0;
  wxAcc += per * WX.rate * dt;
  for (; wxAcc >= 1; wxAcc--) {
    switch (lk.weather) {
      case 'embers': // sparks rise while asleep; once awake, autumn leaves drift down
        if (k < 0.5) spawn(wp.set(p.x + R(18), p.y - 1 + Math.random() * 6, p.z + R(18)), wv.set(R(0.6), 0.9 + Math.random() * 0.8, R(0.6)), { color: 0xff8a3a, life: 3.2, size: 0.22, drag: 0.1 });
        else spawn(wp.set(p.x + R(18), p.y + 6 + Math.random() * 6, p.z + R(18)), wv.set(0.8 + R(0.5), -1.1, R(0.5)), { color: Math.random() < 0.5 ? 0xe0802c : 0xf2b440, life: 5, size: 0.32, drag: 0.05 });
        break;
      case 'rain': spawn(wp.set(p.x + R(16), p.y + 12 + Math.random() * 4, p.z + R(16)), wv.set(1.2, -24, 0.4), { color: 0x9db2c6, life: 0.8, size: 0.11, drag: 0 }); break;
      case 'wind': spawn(wp.set(p.x - 16 + R(4), p.y + Math.random() * 9, p.z + R(18)), wv.set(17 + R(3), 0.4, 2.5), { color: 0xeef6ff, life: 1.8, size: 0.13, drag: 0 }); break;
      case 'fireflies': spawn(wp.set(p.x + R(14), p.y + 0.3 + Math.random() * 3.5, p.z + R(14)), wv.set(R(0.5), R(0.3), R(0.5)), { color: k > 0.5 ? 0xffa8d8 : 0xd4ff6a, life: 4.5, size: 0.28, drag: 0 }); break;
      case 'storm': spawn(wp.set(p.x - 14 + R(4), p.y + Math.random() * 10, p.z + R(16)), wv.set(12 + R(3), -3, 1.5), { color: 0xb8acd8, life: 1.6, size: 0.12, drag: 0 }); break;
      case 'spray': spawn(wp.set(p.x + R(18), p.y - 0.5 + Math.random() * 3, p.z + R(18)), wv.set(1.2 + R(0.4), 0.3 + R(0.2), 0.4 + R(0.3)), { color: k > 0.5 ? 0xfff2c8 : 0xdff4ff, life: 3, size: 0.18, drag: 0.05 }); break;
      case 'leaves': spawn(wp.set(p.x + R(18) - 6, p.y + 5 + Math.random() * 7, p.z + R(18)), wv.set(2.2 + R(0.8), -1.3 - Math.random() * 0.4, 0.6 + R(0.6)), { color: [0xe07a2a, 0xd8a030, 0xc84a2a, 0xb05a28][Math.floor(Math.random() * 4)], life: 5, size: 0.28, drag: 0.04 }); break; // Yearwood's autumn
      case 'pollen': spawn(wp.set(p.x + R(16), p.y + Math.random() * 6, p.z + R(16)), wv.set(R(0.4), 0.15 + R(0.2), R(0.4)), { color: k > 0.5 ? 0xffe28a : 0xd8d0a0, life: 6, size: 0.2, drag: 0.05 }); break;
      case 'snow': { // soft snow; in the blizzard it streams south across the field
        const gst = G.rime?.gusting; spawn(wp.set(p.x + R(18), p.y + 2 + Math.random() * 9, p.z + R(18) - (gst ? 10 : 0)), wv.set(0.4 + R(0.3), gst ? -2 : -1.4 - Math.random() * 0.4, gst ? 15 + R(3) : R(0.3)), { color: k > 0.5 && Math.random() < 0.3 ? 0xc8ffe8 : 0xf4f8ff, life: gst ? 2 : 7, size: gst ? 0.18 : 0.26, drag: 0.02 });
        break; }
      case 'ash': // grey ash drifts down while the vents smoke; once awake, glass glitter rises instead
        if (k < 0.5) spawn(wp.set(p.x + R(18), p.y + 4 + Math.random() * 8, p.z + R(18)), wv.set(0.6 + R(0.4), -0.7 - Math.random() * 0.5, R(0.4)), { color: Math.random() < 0.8 ? 0x7a6e70 : 0xff8a3a, life: 6, size: 0.24, drag: 0.05 });
        else spawn(wp.set(p.x + R(16), p.y - 0.5 + Math.random() * 3, p.z + R(16)), wv.set(R(0.3), 0.5 + Math.random() * 0.5, R(0.3)), { color: Math.random() < 0.5 ? 0xc8a8ff : 0xffc890, life: 4, size: 0.2, drag: 0.1 });
        break;
    }
  }
  if (lk.weather === 'storm' && k < 0.5 && (boltT -= dt) <= 0) { boltT = 7 + Math.random() * 9; ui.flash(0.22, '#dfe2ff'); sfx('thunder', 0.8); }
}

function updateLook(dt) {
  blendLook(dt); updateWeather(dt);
  const s = G.state, pl = G.player, L = U.uLit.value;
  const bubble = ([0, 7, 8.5, 10, 11][s.wisps.length] + (s.up.light && s.wisps.length ? 3.5 : 0)) * (G.charms?.on('fleece') ? 1.6 : 1); // the Fleece Charm: the colour reaches further
  for (const id in G.lampsOf) for (const b of G.lampsOf[id]) b.beacon.visible = !s[ISLE[id].flag]; G.bubble = (G.bubble ?? 0) + (bubble * (1 - 0.55 * G.dark) - (G.bubble ?? 0)) * Math.min(1, dt * 1.5);
  L[0].set(pl.pos.x, pl.pos.y + 1, pl.pos.z, Math.max(G.bubble, G.glim.n ? G.glim.r * 1.15 : 0));
  { const d2 = (b) => (b.pos.x - pl.pos.x) ** 2 + (b.pos.z - pl.pos.z) ** 2, near = G.allLamps.filter((b) => b.lit).sort((a, b) => d2(a) - d2(b)); // the four nearest lit lamps get the colour slots
    for (let i = 0; i < 4; i++) { const b = near[i]; if (b) L[1 + i].set(b.pos.x, b.pos.y + 2, b.pos.z, b.arena ? b.radius * 0.6 : b.radius); else L[1 + i].w = 0; }
    const awake = G.hearts().filter((h) => h.wave > 0).sort((a, b) => d2(a) - d2(b)); for (let i = 0; i < 3; i++) { const h = awake[i]; if (h) L[7 + i].set(h.pos.x, h.pos.y, h.pos.z, h.wave); else L[7 + i].w = 0; } } // and the three nearest awake heartstones
  if (s.lighthouse) { G.lhGrow = Math.min(1, (G.lhGrow ?? 1) + dt * 0.3); const lp = world.lighthouse.position; L[5].set(lp.x, lp.y, lp.z, G.road.reach * G.lhGrow); }
  if (G.opening.day !== null) for (let i = 1; i < 10; i++) L[i].w = 0; // the morning the sun broke, nothing else gives any color

  const w = G.spells.whirls[0]; if (w) L[6].set(w.pos.x, w.pos.y + 3, w.pos.z, 9 * Math.min(1, w.life)); else L[6].w = 0;
  const hd = G.hush.dead; G.heart3.crystal.visible = hd; G.heart3.glow.visible = hd; for (const sh of G.heart3.shards) sh.visible = hd;
  if (G.dawnT > 0 && (G.dawnT -= dt) <= 0 && !s.heart3) wakeHeart('hush');

  // sky, fog and sun are warm wherever the land is awake, and cool again out in the dark
  const sm = (a, b, x) => { const t = Math.min(1, Math.max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };
  const cover = (h) => h.wave > 1 ? 1 - sm(h.wave - 14, h.wave + 22, Math.hypot(pl.pos.x - h.pos.x, pl.pos.z - h.pos.z)) : 0;
  const night = G.level === 'holl' && !s.holl?.open; if (G.opening.day !== null) U.uGlobal.value = G.opening.day; else if (G.opening.was) { G.opening.was = false; U.uGlobal.value = 0; } if (s.heart3 && !G.cut && G.opening.day === null) U.uGlobal.value = night ? 0 : 1; // Hollin End is dark until she is found, whatever else is awake
  let want = Math.max(...G.hearts().map(cover), U.uGlobal.value); if (s.lighthouse) want = Math.max(want, 0.7 * (1 - sm(22, 48, Math.hypot(pl.pos.x - world.lighthouse.position.x, pl.pos.z - world.lighthouse.position.z))));
  if (G.opening.day !== null) { want = G.warm = G.opening.day; G.opening.was = true; } G.warm += (want - G.warm) * Math.min(1, dt * 1.3); const k = G.warm; skyWarm.value = k; setAwake(k > 0.5 ? 1 : 0);
  // Mistmere's lake rises once its three springs run
  if (s.springs[0] && s.springs[1] && s.springs[2] && LAKE.level < LAKE.full) LAKE.level = Math.min(LAKE.full, LAKE.level + dt * 1.3);
  world.beamLock = s.heart && s.lighthouse && !s.heart2;
  // Duskmoor's deep dark: thick black fog and dim light until its heartstone wakes
  G.dark += (((G.region === 'dusk' && !s.heart5) || G.hush.night ? 1 : G.loss.gloom) - G.dark) * Math.min(1, dt * 0.9); const dk = G.dark; skyDim.value = 1 - 0.82 * dk;
  scene.fog.color.copy(PAL.fog[0]).lerp(PAL.fog[1], k); scene.fog.color.lerp(cB.set(0x0b0d16), dk); scene.fog.near = (60 + k * 50) * fogK * (1 - dk) + 7 * dk; scene.fog.far = (430 + k * 170) * Math.min(1.2, fogK) * (1 - dk) + 52 * dk;
  hemi.color.copy(PAL.hemi[0]).lerp(PAL.hemi[1], k); hemi.groundColor.set(0x3a3f55).lerp(cB.set(0x8a6a48), k); hemi.intensity = (2.6 - k * 0.5) * (1 - 0.7 * dk); U.uLight.value = (0.86 + k * 0.04) * (1 - 0.6 * dk);
  sun.color.copy(PAL.sun[0]).lerp(PAL.sun[1], k); sun.intensity = (3.0 + k * 1.3) * (1 - 0.8 * dk);
  for (const m of G.mills) if (m.spin > 0.05) { m.spin *= Math.max(0, 1 - dt * 0.11); for (const b of m.blades) b.rotation.z += m.spin * dt; }
  { // move the shadow map in whole texels, so shadow edges hold still while you run
    const tx = 84 / SH, r = shR.set(sunDir.z, 0, -sunDir.x).normalize(), u = shU.crossVectors(sunDir, r), c = sun.target.position.copy(pl.pos), a = c.dot(r), b = c.dot(u);
    c.addScaledVector(r, Math.round(a / tx) * tx - a).addScaledVector(u, Math.round(b / tx) * tx - b); sun.position.copy(c).addScaledVector(sunDir, 90); }
  if (world.windmill && G.millSpin > 0.05) { G.millSpin *= Math.max(0, 1 - dt * 0.25); for (const b of world.windmill.userData.blades) b.rotation.z += G.millSpin * dt; }
}

// ---------- main update ----------
function update(dt) {
  if (G.stopT > 0) { G.stopT -= dt; dt *= 0.08; } else if (G.slowT > 0) { G.slowT -= dt; dt *= 0.35; } G.gloomRest = Math.max(0, G.gloomRest - dt); if (G.gloomTurn?.dead) G.gloomTurn = null;
  G.time += dt; U.uTime.value = G.time; idle = input.moveX || input.moveY || input.lookX || input.lookY || input.mouseDX || input.mouseDY || input.anyPressed ? 0 : idle + dt; if (G.mode === 'play' && !ui.pause.open && idle < 60) /* put down the controller and the clock stops */ G.state.playSecs = (G.state.playSecs || 0) + dt;
  const pl = G.player, s = G.state;
  if (G.mode === 'title') {
    G.dtLast = dt; cam.yaw += dt * 0.07; pl.update(dt, { moveX: 0, moveY: 0, pressed: {}, held: {} }, cam.yaw, G); G.camView = titleView(G.time); if (vista) vista.update(dt);
    if (G.ready) updateTitle(input);
  } else if (G.voyage.map) {
    G.voyage.updateMap(dt); ui.prompt(null); updateAudio(); return;
  } else if (G.atlas.open) {
    G.atlas.tick(dt, input); ui.prompt(null); updateAudio(); return;
  } else if (ui.pause.open) {
    ui.updatePause(input); if (input.pressed.back && ui.pause.onBack) { sfx('ui'); ui.pause.onBack(); } else if (input.pressed.pause || input.pressed.back) ui.closePause(); return;
  } else {
    if (input.pressed.pause && !G.cut && !G.opening.playing) { openPause(); return; }
    if (input.pressed.map && !G.cut && !G.opening.playing && !G.ferry && !G.voyage.travel && !ui.dialogueActive()) { G.atlas.show(); return; }
    if (input.pressed.call && !pl.frozen) G.ray.call();
    const talking = ui.dialogueActive(); pl.frozen = talking || !!G.cut || !!G.ferry || !!G.voyage.travel || !!G.celeb || G.sun.giveT > 0 || !!G.road.placing || G.opening.playing || G.loss.still || G.dawn.still;
    let it = null; if (G.opening.playing) ui.prompt(null); else
    if (!talking && !G.cut && !G.ferry && !G.camView && !G.voyage.travel) { it = pl.grounded ? findInteract() : null; ui.prompt(it ? it.html : null); if (it && (input.pressed.interact)) { it.act(); input.pressed.spell1 = false; input.pressed.confirm = false; input.pressed.jump = false; } }
    else ui.prompt(null);
    if (!pl.frozen && !ui.dialogueActive()) {
      if (input.pressed.swap1) cycleSlot(1); if (input.pressed.swap2) cycleSlot(2);
      if (!it || !input.usingPad) { if (input.pressed.spell1 && s.slot1) castSlot('X', s.slot1); }
      if (input.pressed.spell2 && s.slot2) castSlot('Y', s.slot2);
      if (input.pressed.combo) { if (s.slot1 && s.slot2) { if (G.spells.combo(s.slot1, s.slot2)) popSlot('RT'); } else if (s.slot1) castSlot('X', s.slot1); }
    }
    G.ray.update(dt);
    if (G.ray.riding) G.ray.ride(dt, ui.dialogueActive() || G.cut ? { moveX: 0, moveY: 0, pressed: {}, held: {} } : input, cam);
    else if (G.hang) G.hang.swing(dt, ui.dialogueActive() || G.cut ? { moveX: 0, moveY: 0, pressed: {}, held: {} } : input, cam); // hanging on a liana (Swaybough)
    else pl.update(dt, ui.dialogueActive() ? { moveX: 0, moveY: 0, pressed: {}, held: {} } : input, cam.yaw, G);
    if (G.cut) updateCutscene(dt);
    if (G.ferry) updateFerry(dt);
    // falling and fainting
    if (pl.pos.y < (G.level === 'moon' ? MOON.y - 75 : G.level === 'sun' ? SUN.y - 40 : G.level === 'shell' ? SHELL.y - 34 : -34)) { sfx('fall'); if (G.state.bell?.done && G.time - (G.wardT ?? -99) > 20) { G.wardT = G.time; ui.hint('The Bubble Ward caught you.', 3); } else pl.hp -= 1; respawn(pl.hp <= 0); } // the Bubble Ward: a free fall every 20 s
    else if (pl.hp <= 0 && !G.lands.lunch()) respawn(true);
    G.region = regionAt(pl.pos.x, pl.pos.z, pl.pos.y) || G.region;
    if (!G.ferry && !G.voyage.travel && !G.opening.playing && levelFor(G.region) !== G.level) enterLevel(levelFor(G.region));
    if (pl.grounded && !pl.standingOn && !G.ferry && G.region !== s.checkpoint && SPAWN[G.region] && !G.opening.playing && regionAt(pl.pos.x, pl.pos.z, pl.pos.y)) { s.checkpoint = G.region; queueSave(); }
    // the dark of Duskmoor wears you down unless you stand in lamp light (your own wisps are not enough here)
    if (G.region === 'dusk' && !s.heart5 && !G.cut && !G.ferry && !ui.dialogueActive()) {
      const wh = G.spells.whirls[0], safe = G.inLight(pl.pos.x, pl.pos.z, -1.5) || (wh && Math.hypot(wh.pos.x - pl.pos.x, wh.pos.z - pl.pos.z) < 8) || G.peace || G.glim.n > 0;
      G.darkT = safe ? Math.max(0, G.darkT - dt * 2.5) : G.darkT + dt * (G.darkRate || 1);
      if (G.darkT > 3.4) { G.darkT = 0.9; pl.hp -= 1; sfx('hurt'); rumble(0.7, 0.4, 250); ui.flash(0.4, '#140a26'); G.hintOnce('dark', 'The dark on Duskmoor slowly hurts you. Stay close to a light and it\'ll leave you alone.', 8); }
    } else G.darkT = 0;
    ui.dark(G.darkT / 3.4);
    if (s.checkpoint === 'main') { if (!s.seen.arrive) { s.seen.arrive = 1; if (!s.heart) ui.banner('you reach', 'Emberfall', 'There\'s a piece of the sun up that tower'); } }
    // the secret blossom on the crown islet
    if (!s.crown && G.blossom && pl.pos.distanceTo(G.blossom.position) < 2.4) { s.crown = true; s.maxHp += 1; pl.maxHp = s.maxHp; pl.hp = s.maxHp; G.blossom.visible = false; sfx('wisp'); burst(G.blossom.position, { n: 70, color: 0xff9ec4, speed: 8, life: 1.2, size: 0.6 }); ui.banner('a secret in the sky', 'Heart Blossom', 'One more heart'); G.addMotes(15); save(); }
  }
  for (const k in G.wisps) G.wisps[k].update(dt, G);
  G.motes.update(dt, G); for (const b of G.braziers) b.update(dt, G); for (const b of G.brambles) b.update(dt, G); for (const g of G.gloomlings) g.update(dt, G); G.fight.update(dt);
  for (const b of G.springs) b.update(dt, G); for (const b of G.seeds) b.update(dt, G); for (const b of G.chimes) b.update(dt, G); for (const b of G.vents) b.update(dt, G); for (const b of G.pyres) b.update(dt, G); for (const b of G.lanterns) b.update(dt, G); for (const b of G.sparks) b.update(dt, G); G.heart4.update(dt, G); G.heart5.update(dt, G); G.heart3.update(dt, G);
  G.heart.update(dt, G); G.heart2.update(dt, G); G.keeper.update(dt, G); if (G.orrin) G.orrin.update(dt, G); else if (G.state.sunEnd && G.level === 'home') goHome(); G.quests.update(dt); G.missions.update(dt); G.wonders.update(dt); G.cinder.update(dt); G.cisles.update(dt); for (const m of G.extras) m.update(dt); G.voyage.update(dt); G.home.update(dt); updateRoads(dt); if (G.pip) G.pip.update(dt, G); G.spells.update(dt); updateWorld(dt, G.time, pl.pos);
  if (G.blossom) { G.blossom.rotation.y += dt; G.blossom.position.y = G.blossomY + Math.sin(G.time * 2) * 0.2; }
  G.cheer.update(dt); updateFx(dt); tickBeacons(dt); updateLook(dt); updateCamera(dt); { const f = G.camView?.fov || 58; if (camera.fov !== f) { camera.fov = f; camera.updateProjectionMatrix(); } } if (G.camView) { camera.position.copy(G.camView.pos); camera.lookAt(G.camView.at); G.backdrop?.update(0); } // a fixed view, such as through a telescope
  else if (G.celeb) { // a piece of the sun, or a job well done: the camera comes round to face you while you cheer
    const c = G.celeb; c.t += dt; const a = pl.yaw + 0.45 - c.t * 0.12, R = (c.piece ? 7.6 : 6.2) - Math.min(1, c.t) * 1.2, p = pl.pos;
    camera.position.set(p.x + Math.sin(a) * R, p.y + 1.8, p.z + Math.cos(a) * R); camera.lookAt(p.x, p.y + (c.piece ? 0.7 : 1.2), p.z);
    if (c.t > 0.5 && !c.shown) { c.shown = true; ui.banner(`<span style="font-family:var(--sc);font-weight:700;font-style:normal;font-size:4.4vh;color:#ffd25a">${c.small}</span>`, c.big, `<span style="font-family:var(--disp);font-size:3.4vh">${c.sub}</span>`, !!c.piece); }
    if (c.t > 4.2) { G.celeb = null; cam.yaw = pl.yaw + Math.PI; ui.showHud(true); } }
  else if (G.titleBlend > 0 && TITLE.view) { // glide from the start screen's view down to the play camera
    G.titleBlend = Math.max(0, G.titleBlend - dt / 1.6); const k = G.titleBlend * G.titleBlend * (3 - 2 * G.titleBlend), v = TITLE.view;
    const at = camera.getWorldDirection(new THREE.Vector3()).multiplyScalar(10).add(camera.position);
    camera.position.lerp(v.pos, k); camera.lookAt(at.lerp(v.at, k)); }
  U.uPlayer.value.copy(pl.pos);
  if (!G.cut && !G.paused) G.charms.update(dt);
  ui.update(dt, input); G.atlas.update(dt, !ui.dialogueActive() && !G.cut && !G.camView && !G.ferry); ui.hearts(pl.hp, pl.maxHp); { const ga = G.guardians.active || G.sun.active, ch = G.missions?.active || (G.lands?.boss && !G.lands.boss.dead ? G.lands.boss : null); if (ga) ui.boss(ga.frac, ga.name.replace(/^the /, 'The ')); else if (ch) ui.boss(Math.max(0, ch.hp / ch.maxHp), ch.name); else ui.boss(G.hush.dead || G.hush.state === 'sleep' ? null : G.hush.hp / G.hush.maxHp); }
  const sp = G.spells, key = s.slot1 && s.slot2 ? comboKey(s.slot1, s.slot2) : null;
  ui.slots(s.slot1, s.slot2, key, s.slot1 ? sp.cd[s.slot1] / COOLDOWN[s.slot1] : 0, s.slot2 ? sp.cd[s.slot2] / COOLDOWN[s.slot2] : 0, sp.cd.combo / COOLDOWN.combo);
  updateAudio(); if (saveT > 0 && (saveT -= dt) <= 0) save();
}
function popSlot(id) { const e = document.getElementById('slot-' + id); if (e) { e.classList.remove('fire'); void e.offsetWidth; e.classList.add('fire'); } }
function castSlot(id, kind) { if (G.spells.cast(kind)) popSlot(id); }

function endPage(lines, facts) { return lines.map((l) => `<p class="pg-next">${l}</p>`).join('') + `<p class="pg-foot">${facts}</p>`; }
function sunEnding() { // the last page
  const s = G.state, page = () => endPage(['Cleaned the lamps, fed the sun, and sent the morning out to every world.', 'It was a good day. I love this job.'], `${G.missions.count()} of ${G.missions.gate} pieces of the sun &nbsp;&middot;&nbsp; ${G.quests.count()} of ${G.quests.all.length} heart blossoms &nbsp;&middot;&nbsp; ${playTime()}<br>Orrin is waiting at the ship. Thank you for playing.`);
  U.uGlobal.value = 1; s.sunEnd = 1; ui.openPause([{ label: () => 'Take Orrin home', act: () => { ui.closePause(); ui.objective('Sail home', 12); }, page }], 'Morning', false); G.save();
}
G.morningPage = () => { // the last page of the book
  const s = G.state, page = () => endPage(['Got up. Cleaned the lamps, fed the sun, and sent out the morning. It was a bit crooked.', 'Tomorrow there\'s another one.'], `Every piece of the sun is home &nbsp;&middot;&nbsp; ${G.quests.count()} of ${G.quests.all.length} heart blossoms &nbsp;&middot;&nbsp; ${playTime()}<br>You can go anywhere now, in the daylight. Sable\'s at the sun, if you\'d like some breakfast.<br>Thank you for playing.`);
  U.uGlobal.value = 1; ui.openPause([{ label: () => s.sunEnd ? 'Back to the roof' : '', act: () => { ui.closePause(); ui.objective('The rest of the roof, or anywhere at all', 10); }, page }], 'Morning', false);
};
function celebrate(small, big, sub) { // the moment of getting something that matters
  const pl = G.player; G.celeb = { t: 0, small, big, sub }; pl.vel.set(0, 0, 0); ui.showHud(false); pl.play('Cheer', 0.15, true, 1); pl.lockT = 4; sfx('fanfare'); rumble(0.6, 0.4, 300);
  burst(pl.pos.clone().setY(pl.pos.y + 1.6), { n: 80, color: 0xffd25a, speed: 6, life: 1.4, size: 0.5 }); G.shake?.(0.15);
}
const HOME_ORRIN = [['Sable had a hat waiting for me when I got home. It\'s been sitting there ever since I left. It\'s a truly awful hat.', 'I\'m never taking it off.'], ['I still think about that hammer. I\'d do it again, but I\'d write everyone a much better letter first.'], ['You know, there are worlds on that map you\'ve never even visited. The ship\'s yours now. I only want the window seat.']];
function goHome() { // Orrin, back where they belong
  if (!G.state.sunEnd || G.orrin) return; G.orrin = new Keeper('orrin', P('home', -4.6, 1.6), scene); G.orrin.model.userData.level = 'home'; placeNew(G.orrin.model); }
function placeName(id) { return LOOK[id] && !ISLE[id] && id !== 'home' && id !== 'keep' ? LOOK[id].name : id === 'home' || !ISLE[id] ? 'Lantern Rest' : ISLE[id].name; }
let idle = 0;
function playTime() { const m = Math.round((G.state.playSecs || 0) / 60); return m >= 60 ? `${Math.floor(m / 60)} h ${m % 60} min` : `${m} min`; }
function journeyPage() { // where you are in the story, isle by isle
  const s = G.state, nx = G.atlas.next(), W = { wisp: 'Wispwild', cinder: 'Cinderglass', ...Object.fromEntries(SOLO.map((w) => [w, ISLE[w].name])) };
  const frac = (a, b) => b ? `<span class="${a >= b ? 'ok' : a ? '' : 'dim'}">${a} / ${b}</span>` : '<span class="dim">&ndash;</span>';
  let html = (nx ? `<div class="pg-next">${nx.t.replace(/&nbsp;/g, ' ')}</div>` : '') + `<div style="display:flex;align-items:center;gap:2vh;margin:1vh 0">${sunIcon(G.missions.count(), '10vh')}<div class="pg-h" style="margin:0">Pieces of the sun &nbsp;${G.missions.count()} / ${G.missions.gate}</div></div>`;
  for (const w of Object.keys(W)) {
    const ids = (w === 'wisp' ? ['home'] : []).concat(ORDER.filter((id) => known(id) && worldOfLevel(id) === w)); if (!ids.length || (w !== 'wisp' && !ids.some((id) => id !== 'home'))) continue;
    html += `<div class="pg-h">${W[w]}</div><table class="pg-t"><tr><th>Isle</th><th>Heart</th><th class="n">Blossoms</th><th class="n">Sparklings</th></tr>`;
    for (const id of ids) { const [ba, bb] = id === 'home' ? [0, 0] : G.quests.countOn(id), sp = G.sparks.filter((q) => q.isle === id);
      html += `<tr><td>${placeName(id)}</td><td>${id === 'home' ? '<span class="dim">&ndash;</span>' : s[ISLE[id].flag] ? '<span class="ok">awake</span>' : '<span class="dim">asleep</span>'}</td><td class="n">${frac(ba, bb)}</td><td class="n">${frac(sp.filter((q) => q.taken).length, sp.length)}</td></tr>`; }
    html += '</table>';
  }
  return html + `<div class="pg-foot">${G.home.journal()} &nbsp;&middot;&nbsp; Motes ${s.motes} &nbsp;&middot;&nbsp; ${BLOSSOMS_PER_HEART - G.quests.count() % BLOSSOMS_PER_HEART} more blossoms for a heart</div>`;
}
function optionsMenu() {
  let sure = false;
  ui.openPause([
    { label: () => `On-screen checklist: ${G.state.opt?.track === 0 ? 'off' : 'on'}`, act: () => { const o = G.state.opt = G.state.opt || {}; o.track = o.track === 0 ? 1 : 0; save(); } },
    { label: () => `Picture quality: ${QNAMES[quality]} &nbsp;<small>(reloads)</small>`, act: () => { localStorage.setItem(QUALITY_KEY, (quality + 1) % 3); save(); location.reload(); } },
    { label: () => sure ? `Press again to erase Save ${slot}` : `Erase Save ${slot} and start over`, act: () => { if (!sure) { sure = true; return; } localStorage.removeItem(SAVE_KEY); openSlot(slot, false); } },
    { label: () => 'Back', act: () => openPause(7) },
  ], 'Options'); ui.pause.onBack = () => openPause(7);
}
function tasksMenu() { // what is left to do here; A on one asks Sable for a clue (atlas.js, clues.js)
  const T = G.atlas.tasks(), back = () => openPause(2), n = T.items.length;
  if (!n) T.items.push({ label: () => 'All done here', page: () => '<div class="pg-h">All done here</div><div class="clue">There\'s nothing left on your list for this place. You can still look around, of course.</div>' });
  ui.openPause([...T.items, { label: () => 'Back', act: back }], 'Tasks', false, `${T.title} &nbsp;&middot;&nbsp; ${n} left${T.done ? `, ${T.done} done` : ''}`); ui.pause.onBack = back;
}
function openPause(sel = 0) {
  ui.openPause([
    { label: () => 'Resume', act: () => ui.closePause() },
    { label: () => `Map &nbsp;${VIEW_BTN} ${DPAD_UP}`, act: () => { ui.closePause(); G.atlas.show(); } },
    { label: () => 'Tasks and clues', act: tasksMenu, page: () => { const T = G.atlas.tasks(); return `<div class="pg-h">${T.title}</div><div class="clue">${T.items.length ? 'Stuck on something? Press A here, choose it, and ask Sable for a clue.' : 'Everything here is done.'}</div>` + T.items.map((q) => `<div class="pg-li">${q.label()}</div>`).join(''); } },
    { label: () => 'Journey', page: journeyPage },
    { label: () => 'Story', page: () => G.story.page() },
    { label: () => 'Wisps', page: () => G.bond.page() },
    { label: () => 'Charms', page: () => G.charms.page(), act: () => { G.charms.menu(() => openPause(6)); if (ui.pause.items[0]?.label() !== 'Resume') ui.pause.onBack = () => openPause(6); } },
    { label: () => 'Options', act: optionsMenu },
    { label: () => 'Controls', page: () => document.getElementById('pause-controls').outerHTML.replace('id="pause-controls"', 'style="display:block"') },
    { label: () => 'Return to title', act: () => { save(); location.reload(); } },
  ], 'Paused', false, `${G.level?.startsWith('road-') ? 'A wind road' : placeName(G.level)} &nbsp;&middot;&nbsp; ${playTime()}`);
  ui.pause.sel = sel; ui.drawPause();
}
// ---------- the start screen ----------
let vista = null; drawLogo(document.getElementById('logo'));
const TITLE = { sel: 0, sure: false, controls: false, items: [], list: null };
function openSlot(n, play) { localStorage.setItem(SLOT_KEY, n); if (play) sessionStorage.setItem('wispwild-begin', '1'); location.reload(); } // the world is built from the save, so another save means loading again
function titleView(t) { // close by, drifting to and fro in front of you, with you off to the right so the title has the left of the screen
  const p = G.player.pos, a = G.player.yaw + 0.25 + Math.sin(t * 0.13) * 0.55, R = 5.4 + Math.sin(t * 0.09) * 0.5, pos = new THREE.Vector3(p.x + Math.sin(a) * R, 0, p.z + Math.cos(a) * R);
  const clear = (h) => { for (let i = 1; i <= 14; i++) { const f = i / 14, x = p.x + (pos.x - p.x) * f, z = p.z + (pos.z - p.z) * f, y = p.y + 1.4 + (h - 1.4) * f; // can you be seen from this height?
    if (y < groundAt(x, z, y + 2) + 0.4) return false; for (const c of colliders) { const r = (c.cr ?? c.r) + 0.9 + f * f * 3.5; if (y < (c.ctop ?? c.top) + 1.5 && (x - c.x) ** 2 + (z - c.z) ** 2 < r * r) return false; } } return true; };
  let h = 1.7; while (h < 16 && !clear(h)) h += h < 5 ? 0.8 : 1.5; // rise over trees and buildings rather than hide you
  TITLE.h = TITLE.h == null ? h : TITLE.h + (h - TITLE.h) * Math.min(1, (G.dtLast || 0.016) * 1.2); pos.y = Math.max(p.y + TITLE.h, groundAt(pos.x, pos.z, p.y + 20) + 1.1);
  const fx = -Math.sin(a), fz = -Math.cos(a), at = new THREE.Vector3(p.x + fz * 1.75, p.y + 1.15, p.z - fx * 1.75); // a point to your left, so you stand right of centre
  return (TITLE.view = { pos, at });
}
function saveLine(s = G.state) {
  const hearts = Object.values(ISLE).filter((i) => s[i.flag]).length, worlds = 1 + ['cinder', ...SOLO].filter((w) => s.wonders?.[w]).length;
  const m = Math.round((s.playSecs || 0) / 60), time = m >= 60 ? `${Math.floor(m / 60)} h ${m % 60} min` : `${m} min`;
  const at = placeName(levelFor(s.checkpoint));
  return [at, hearts ? `${hearts} heart${hearts > 1 ? 's' : ''} awake` : null, worlds > 1 ? `${worlds} worlds` : null, time].filter(Boolean).join(' &nbsp;&middot;&nbsp; ');
}
const ASK = { saves: 'your saves', new: 'all three saves are used: which should the new journey replace?', erase: 'which save should go?' };
function titleList(list, sel = 0) { TITLE.list = list; TITLE.sel = sel; TITLE.sure = false; }
function slotItem(n) { // one save in a list: play it, or (after a second press) replace or erase it
  const sv = n === slot && G.state.wisps.length ? G.state : readSlot(n), L = TITLE.list, sure = TITLE.sure && TITLE.sel === n - 1;
  return { label: sure ? `${L === 'new' ? 'Replace' : 'Erase'} Save ${n}? Press again` : `Save ${n}`, sub: sure ? 'It will be gone for good' : sv ? saveLine(sv) : L === 'saves' ? 'Empty. Start a new journey here' : 'Empty', dim: !sv && L !== 'saves',
    act: () => {
      if (L === 'saves') return n === slot && sv ? startPlay() : openSlot(n, true);
      if (!sv) return; if (!TITLE.sure) { TITLE.sure = true; return; }
      localStorage.removeItem(slotKey(n)); if (L === 'new') openSlot(n, true); else if (n === slot) location.reload(); else titleList('saves', n - 1); } };
}
function titleItems() {
  const has = G.state.wisps.length > 0, used = slotNums.filter((n) => readSlot(n)).length;
  if (TITLE.list) return [...slotNums.map(slotItem), TITLE.list === 'saves' && used && { label: 'Erase a save', act: () => titleList('erase') }, { label: 'Back', act: titleBack }].filter(Boolean);
  return [
    has && { label: 'Continue', sub: `Save ${slot} &nbsp;&middot;&nbsp; ${saveLine()}`, act: startPlay },
    { label: has ? 'New journey' : 'Begin', sub: has && used < SLOTS ? 'Your other saves are kept' : null,
      act: () => { if (!has) return startPlay(); const free = slotNums.find((n) => !readSlot(n) && n !== slot); if (free) openSlot(free, true); else titleList('new'); } },
    used && { label: 'Saves', act: () => titleList('saves', slot - 1) },
    { label: 'Controls', act: () => { TITLE.controls = true; ui.titleControls(true); } },
    { label: `Picture quality: ${QNAMES[quality]}`, sub: 'Low is smoothest. Changing it reloads the page.', act: () => { localStorage.setItem(QUALITY_KEY, (quality + 1) % 3); location.reload(); } },
  ].filter(Boolean);
}
function titleBack() { if (TITLE.list === 'erase') titleList('saves', SLOTS); else { titleList(null); TITLE.sel = Math.max(0, titleItems().findIndex((it) => it.label === 'Saves')); } }
function drawTitle() { const s = G.state; document.querySelector('.title-over').textContent = TITLE.list ? ASK[TITLE.list] : s.sunEnd ? 'good morning' : s.heart3 && G.story ? CHAPTERS[G.story.ch].name.toLowerCase() : s.heart ? 'a world finding its light' : 'a world waiting for its light';
  TITLE.items = titleItems(); TITLE.sel = Math.min(TITLE.sel, TITLE.items.length - 1); ui.titleMenu(TITLE.items, TITLE.sel, pickTitle); }
function pickTitle(i, go) {
  if (G.mode !== 'title' || TITLE.controls) return;
  if (i !== TITLE.sel) { TITLE.sel = i; TITLE.sure = false; sfx('ui'); drawTitle(); }
  if (go) { initAudio(); sfx('ui'); TITLE.items[i].act(); if (G.mode === 'title') drawTitle(); }
}
function updateTitle(inp) {
  const P = inp.pressed;
  if (TITLE.controls) { if (P.back || P.confirm || P.jump || P.pause || P.dodge) { TITLE.controls = false; ui.titleControls(false); sfx('ui'); } return; }
  const n = TITLE.items.length;
  if (P.down || P.up) { TITLE.sel = (TITLE.sel + (P.down ? 1 : n - 1)) % n; TITLE.sure = false; sfx('ui'); drawTitle(); }
  if (P.confirm || P.jump || P.pause) pickTitle(TITLE.sel, true);
  if (P.back && TITLE.sure) { TITLE.sure = false; drawTitle(); } else if (P.back && TITLE.list) { sfx('ui'); titleBack(); drawTitle(); }
}

const KEYS = `<span class="btn">LS</span> move (click it to sprint) &nbsp; <span class="btn">RS</span> look around &nbsp; <span class="btn a">A</span> jump &nbsp; <span class="btn b">B</span> dodge`;
function startPlay() {
  playOn(); const s = G.state, want = params.get('intro') || (!params.get('autostart') && !s.road.said.dawn && worldKey(levelFor(G.region)) === 'wisp'); if (!want) return;
  const old = s.wisps.length > 0 || s.heart; ui.endHint(); G.titleBlend = 0;
  G.opening.start(old, () => { if (old) { ui.call('Ember', 'You were dreaming about that day again. You talk in your sleep, you know. It\'s the only time you do.', 7); const q = G.atlas.next(); if (q) ui.objective(q.t, 12); } else { ui.objective('Cross the bridge to Emberfall', 12); ui.hint(KEYS, 14); } });
}
function playOn() {
  if (vista) { vista.drop(); vista = null; G.mapView = null; } G.camView = null; G.titleBlend = TITLE.view ? 1 : 0; ui.titleControls(false);
  initAudio(); G.mode = 'play'; ui.hideTitle(); ui.showHud(true); cam.idle = 0; sfx('wisp');
  const s = G.state;
  if (s.checkpoint === 'cinder') ui.objective(s.heart6 ? 'The Glass Heart is awake. Roads of hot air lead west, east and north.' : G.street.on ? 'Get across the roofs before the street sinks' : G.cinder.goal(), 10);
  else if (s.checkpoint === 'span') ui.objective(s.heart32 ? 'Spanfell is awake' : `Light the three beacons of Spanfell &nbsp; ${sum(s.span.lamps)} / 3`, 10);
  else if (s.checkpoint === 'gliss') ui.objective(s.heart34 ? 'Glissmere is awake' : `Light the three frost lanterns of Glissmere &nbsp; ${sum(s.gliss.lamps)} / 3`, 10);
  else if (s.checkpoint === 'mum') ui.objective(s.heart33 ? 'Mummerfold is awake' : `Light the three stage lanterns of Mummerfold &nbsp; ${sum(s.mum.lamps)} / 3`, 10);
  else if (s.checkpoint === 'sway') ui.objective(s.heart31 ? 'Swaybough is awake' : `Light the three canopy lanterns of Swaybough &nbsp; ${sum(s.sway.lamps)} / 3`, 10);
  else if (s.checkpoint === 'slip') ui.objective(s.heart30 ? 'Slipdale is awake' : `Light the three kilns of Slipdale &nbsp; ${sum(s.slip.lamps)} / 3`, 10);
  else if (s.checkpoint === 'lode') ui.objective(s.heart29 ? 'Lodemoor is awake' : `Light the three beacons of Lodemoor &nbsp; ${sum(s.lode.lamps)} / 3`, 10);
  else if (s.checkpoint === 'trun') ui.objective(s.heart28 ? 'Trundlewick is awake' : `Light the three beacons of Trundlewick &nbsp; ${sum(s.trun.lamps)} / 3`, 10);
  else if (s.checkpoint === 'wool') ui.objective(s.heart27 ? 'Woolbright is awake' : `Light the three beacons of Woolbright &nbsp; ${sum(s.wool.lamps)} / 3`, 10);
  else if (s.checkpoint === 'weir') ui.objective(s.heart26 ? 'Weirholm is awake' : `Light the three beacons of Weirholm &nbsp; ${sum(s.weir.lamps)} / 3`, 10);
  else if (s.checkpoint === 'tind') ui.objective(s.heart25 ? 'Tinderfell is awake' : `Light the three beacons of Tinderfell &nbsp; ${sum(s.tind.lamps)} / 3`, 10);
  else if (s.checkpoint === 'year') ui.objective(s.heart24 ? 'Yearwood is awake' : `Light the three beacons of Yearwood &nbsp; ${sum(s.year.lamps)} / 3`, 10);
  else if (s.checkpoint === 'ring') ui.objective(s.heart23 ? 'Ringwold is awake' : `Light the three beacons of Ringwold &nbsp; ${sum(s.ring.lamps)} / 3`, 10);
  else if (s.checkpoint === 'roll') ui.objective(s.heart22 ? 'Tumbledown is awake' : `Ring the three gongs of Tumbledown &nbsp; ${sum(s.roll.gongs)} / 3`, 10);
  else if (s.checkpoint === 'tee') ui.objective(s.heart21 ? 'Teeterfall is awake' : `Light the three brass lamps of Teeterfall &nbsp; ${sum(s.tee.lamps)} / 3`, 10);
  else if (s.checkpoint === 'bub') ui.objective(s.heart20 ? 'Bubblemere is awake' : `Light the three pearl lamps of Bubblemere &nbsp; ${sum(s.bub.lamps)} / 3`, 10);
  else if (s.checkpoint === 'cap') ui.objective(s.heart19 ? 'Capwood is awake' : `Light the three glowcaps of Capwood &nbsp; ${sum(s.cap.lamps)} / 3`, 10);
  else if (s.checkpoint === 'echo') ui.objective(s.heart18 ? 'Echovale is awake' : `Light the three echo lamps of Echovale &nbsp; ${sum(s.echo.lamps)} / 3`, 10);
  else if (s.checkpoint === 'prism') ui.objective(s.heart17 ? 'Prismhold is awake' : `Light the three prism lamps of Prismhold &nbsp; ${sum(s.prism.lamps)} / 3`, 10);
  else if (s.checkpoint === 'storm') ui.objective(s.heart16 ? 'Stormcrest is awake' : `Strike the three lightning rods of Stormcrest &nbsp; ${sum(s.storm.rods)} / 3`, 10);
  else if (s.checkpoint === 'dune') ui.objective(s.heart15 ? 'Dunereach is awake' : `Wake the three sundials of Dunereach &nbsp; ${sum(s.dune.dials)} / 3`, 10);
  else if (s.checkpoint === 'moon') ui.objective(s.heart14 ? 'Hollowmoon is awake' : `Light the three moon beacons &nbsp; ${sum(s.moon.beacons)} / 3`, 10);
  else if (s.checkpoint === 'bloom') ui.objective(s.heart13 ? 'Bloomreach is awake' : `Open the three sunflowers of Bloomreach &nbsp; ${sum(s.bloom.flowers)} / 3`, 10);
  else if (s.checkpoint === 'tide') ui.objective(s.heart12 ? 'Tidewell is awake' : `Sound the three conch shrines of Tidewell &nbsp; ${sum(s.tide.shrines)} / 3`, 10);
  else if (s.checkpoint === 'clock') ui.objective(s.heart11 ? 'Clockroot is awake' : `Wind the three clocks of Clockroot &nbsp; ${sum(s.clock.clocks)} / 3`, 10);
  else if (s.checkpoint === 'rime') ui.objective(s.heart10 ? 'Rimehollow is awake' : `Light the three watchfires of Rimehollow &nbsp; ${sum(s.rime.fires)} / 3`, 10);
  else if (CINDER_ISLES.includes(s.checkpoint)) { const id = s.checkpoint, key = { cspout: 'forge', craft: 'bells', chollow: 'nests' }[id]; ui.objective(s[ISLE[id].flag] ? `${ISLE[id].name} is awake` : `${ISLE[id].goal} &nbsp; ${sum(s.cisles[key])} / 3`, 10); }
  else if (!s.wisps.length) { ui.objective('Talk to Sable', 12); ui.hint(KEYS, 12); }
  else if (!s.heart) ui.objective('Take the piece of the sun from the top of Emberfall\'s tower', 9);
  else if (s.heart5 && !s.heart3) ui.objective(s.seen.hush ? 'Climb Hushpeak and face whatever took the light' : 'The next piece is on Hushpeak. Talk to Sable.', 10);
  else if (s.heart2 && !s.heart5) { const id = s.heart4 ? 'dusk' : 'gale'; ui.objective(s.seen[id] ? `${ISLE[id].goal}` : `The next piece is on ${ISLE[id].name}. Talk to Sable.`, 10); }
  else if (s.wisps.includes('tide') && !s.heart2) ui.objective(ISLE.mist.goal, 9);
}

// ---------- boot ----------
// Ready the shaders of everything in view before the first frame. The graphics driver compiles them on its own threads where it can,
// so the loading bar keeps moving; drawing without this froze the page until every one was done (minutes, on an Xbox).
async function prepareShaders(tell) {
  const seen = new Map(), waiting = new Set(), w = worldKey(G.level); // the whole of this world, so walking to the next isle never waits
  for (const root of scene.children) { const lv = root.userData.levels; if (lv?.length && !lv.some((l) => worldKey(l) === w)) continue; root.traverse((o) => {
    if (!(o.isMesh || o.isPoints || o.isLine || o.isSprite) || !o.material) return;
    for (const m of [].concat(o.material)) { const k = m.uuid + (o.isInstancedMesh ? 'i' : '') + (o.isSkinnedMesh ? 's' : '') + (o.receiveShadow ? 'r' : ''); if (!seen.has(k)) seen.set(k, o); } }); }
  const list = [...new Set(seen.values())], part = { traverse: (f) => list.forEach(f), traverseVisible() {} };
  renderer.setRenderTarget(composer ? composer.readBuffer : null); for (const m of renderer.compile(part, camera, scene)) waiting.add(renderer.properties.get(m).currentProgram); renderer.setRenderTarget(null);
  const all = waiting.size, t0 = performance.now(); if (!G.ready) REPORT.programs = all; if (!renderer.extensions.get('KHR_parallel_shader_compile')) return;
  while (waiting.size && performance.now() - t0 < 180000) { for (const p of waiting) if (!p || p.isReady()) waiting.delete(p); tell(1 - waiting.size / all, all - waiting.size, all); await new Promise((r) => setTimeout(r, 30)); }
}
// ---------- building one world at a time ----------
// Only the world you stand in has its ground, its smooth stones, its undergrowth and its grass. The others wait until you sail
// there: worldSteps() is the list of what is left to do, and G.loadWorld() works through it behind the loading screen.
const built = new Set(), begun = new Set(); let things = [];
function worldSteps(w) {
  const steps = groundJobs(w).map((q) => () => makeGround(q));
  if (!begun.has(w)) { begun.add(w); let roots; const left = things.filter((o) => { const lv = o.userData.levels; return !lv?.length || lv.some((l) => worldKey(l) === w); }), take = new Set(left);
    things = things.filter((o) => !take.has(o)); roots = left.filter((o) => o.parent === scene);
    for (let i = 0; i < roots.length; i += 60) { const part = roots.slice(i, i + 60); steps.push(() => soften(part, quality, (o) => levelAt(o.matrixWorld.elements[12], o.matrixWorld.elements[14]))); }
    steps.push(() => { dress(G, scene, quality, w, scene.children.filter((o) => { const lv = o.userData.levels; return !lv?.length || lv.some((l) => worldKey(l) === w); })); if (G[w]?.cols && w === 'lode') G.lode.cols = null; }); }
  for (const j of world.grassJobs) if (j.w === w) steps.push(() => growOne(w));
  return steps;
}
// All at once, if it was not done behind a loading screen (a test that jumps, a respawn).
function needWorld(level) { const w = worldKey(level); if (!built.has(w) || world.grassJobs.some((j) => j.w === w)) { for (const s of worldSteps(w)) s(); built.add(w); } }
// What check.html shows: how the last start and the last play went on this machine. It stays on the machine.
const REPORT = { at: 0, q: quality, steps: [], done: 0, programs: 0, paint: 0, sails: [], play: null };
const report = () => { try { localStorage.setItem('wispwild-report', JSON.stringify(REPORT)); } catch { /* storage is full or off */ } };
const breathe = () => new Promise((r) => setTimeout(r, 0));
G.loadWorld = (level, name) => {
  const w = worldKey(level); if (params.get('sim') || (built.has(w) && !world.grassJobs.some((j) => j.w === w))) return null;
  const job = { done: false }; ui.sail(name); G.covered = world.hold = true;
  (async () => { await new Promise((r) => setTimeout(r, 60)); const steps = worldSteps(w), t00 = performance.now(); let t = t00;
    for (let i = 0; i < steps.length; i++) { steps[i](); if (performance.now() - t > 40) { ui.sailProgress(0.8 * (i + 1) / steps.length); await breathe(); t = performance.now(); } } built.add(w); REPORT.sails.push([name, Math.round(performance.now() - t00)]); report(); job.done = true; })();
  return job;
};
// In the dark, after you have been moved: have the graphics chip ready before the picture comes back.
G.paintWorld = () => {
  if (params.get('sim')) return null; const job = { done: false }; G.covered = true;
  (async () => { try { await prepareShaders((k) => ui.sailProgress(0.8 + 0.2 * k)); } finally { G.covered = world.hold = false; } for (let i = 0; i < 3; i++) await new Promise((r) => requestAnimationFrame(r)); job.done = true; })(); // three frames drawn in the dark
  return job;
};
async function boot() {
  resize(); setupComposer(); resize();
  const manager = new THREE.LoadingManager(); manager.onProgress = (_u, a, b) => ui.loadProgress(0.6 * a / b);
  REPORT.at = Date.now(); const step = (f, note) => { REPORT.steps.push([Math.round(performance.now()), note.replace('…', '')]); report(); ui.loadProgress(f, note); return new Promise((r) => setTimeout(r, 30)); }; // let the bar redraw between the long steps
  const loader = new GLTFLoader(manager), get = (u) => loader.loadAsync(u);
  const worldNames = ['tree_single_A', 'tree_single_B', 'rock_single_A', 'rock_single_B', 'rock_single_C', 'rock_single_D', 'rock_single_E', 'cloud_big', 'cloud_small', 'waterlily_A', 'waterplant_A', 'building_home_A_blue', 'building_home_B_blue', 'building_windmill_blue', 'building_well_blue', 'building_destroyed', 'barrel', 'crate_A_big', 'tent', 'flag_blue', 'sack', 'wheelbarrow'];
  const greet = !params.get('autostart') && !sessionStorage.getItem('wispwild-begin'); // the start screen will be seen
  const [mage, painting, ...models] = await Promise.all([get('assets/models/chars/Mage.glb'), greet ? get('assets/title/title.glb') : null, ...worldNames.map((n) => get(`assets/models/world/${n}.gltf`))]);
  const assets = G.assets = {}; await loadCast(mage, renderer, quality); worldNames.forEach((n, i) => { assets[n] = models[i].scene; if (!DETAIL.on) mattModel(assets[n]); });

  load(); if (params.get('fresh')) G.state = freshState();
  if (params.get('give')) G.state.wisps = +params.get('give') > 1 ? ['ember', 'gale', 'terra', 'tide'] : ['ember', 'gale', 'terra'];
  if (params.get('wisps')) G.state.wisps = params.get('wisps').split(','); // exactly these, for testing what can be done early
  if (+params.get('awake') > 1) Object.assign(G.state, { springs: [1, 1, 1], heart2: true });
  if (+params.get('awake') > 2) Object.assign(G.state, { chimes: [1, 1, 1], heart4: true });
  if (+params.get('awake') > 3) Object.assign(G.state, { pyres: [1, 1, 1], heart5: true });
  if (+params.get('awake') > 4) G.state.heart3 = true;
  if (params.get('ship')) Object.assign(G.state, { wonders: { ...G.state.wonders, cinder: 1 }, ship: 1 }); // test: the telescope has found Cinderglass and the ship is yours
  if (params.get('rime')) Object.assign(G.state, { wonders: { ...G.state.wonders, cinder: 1, rime: 1 }, ship: 1 }); // test: Rimehollow is on the star map
  if (params.get('worlds')) Object.assign(G.state, { wonders: { ...G.state.wonders, cinder: 1, rime: 1, clock: 1, tide: 1, bloom: 1, moon: 1, dune: 1, storm: 1, prism: 1, echo: 1, cap: 1, bub: 1, tee: 1, roll: 1, ring: 1, year: 1, tind: 1, weir: 1, wool: 1, trun: 1, lode: 1, slip: 1, sway: 1, span: 1, mum: 1, gliss: 1 }, ship: 1 }); // test: every world is on the star map
  if (params.get('cold')) { // test: after the night she came. 1 only Ember is left, 2 Cinderglass is done and Tide is back, 3 Rimehollow and Terra, 4 Clockroot and Gale
    const n = Math.min(5, +params.get('cold')), F = ['heart6', 'heart10', 'heart11', 'heart12'], W = ['cinder', 'rime', 'clock', 'tide'], K = ['tide', 'terra', 'gale'], s = G.state; Object.assign(s, { braziers: [1, 1, 1], springs: [1, 1, 1], chimes: [1, 1, 1], pyres: [1, 1, 1], heart: true, heart2: true, heart3: true, heart4: true, heart5: true, lighthouse: true, ship: 1, wick: { gift: 1, open: 1, night: 1, met: 1 }, reed: { open: 1, eel: 1, met: 1 }, down: { open: 1, mole: 1, hare: 1, met: 1 }, holl: { open: 1, land: 1, lit: 1, met: 1 }, fair: { open: 1, big: 1, met: 1 }, story: { told: 1, pages: {} } });
    s.wisps = ['ember', ...K.slice(0, n - 1)]; s.evo = { ember: 1 }; for (const k of K.slice(0, n - 1)) s.evo[k] = 1; for (const f of F.slice(0, n - 1)) s[f] = true; s.wonders = { ...s.wonders }; for (const w of W.slice(0, n)) s.wonders[w] = 1; s.loss = { supper: 1, party: 1, done: 1, taken: ['main', 'wick', 'mist', 'reed', 'gale', 'down', 'dusk', 'holl', 'hush', 'fair'], wisps: K.slice(n - 1) }; s.maxHp = 9;
  }
  if (params.get('cp')) G.state.checkpoint = params.get('cp');
  if (params.get('awake')) Object.assign(G.state, { braziers: [1, 1, 1], heart: true, lighthouse: true });
  initFx(scene); setFxScale(innerHeight * renderer.getPixelRatio());
  await step(0.62, 'Raising the isles…'); buildWorld(scene, assets, quality); await step(0.68, 'Waking the creatures…');
  G.player = new Player(mage); scene.add(G.player.root);
  G.motes = new Motes(scene); G.spells = new Spells(G);
  G.fight = new Fight(G); populate(G, assets, rng(99)); placeFoes(G); await step(0.72, 'Lighting the lamps…');
  for (const k of ['blossoms', 'solved', 'runBest']) G.state[k] = G.state[k] || {}; // older saves
  G.quests = new Quests(G); G.allLamps.push(...G.quests.lights()); G.wonders = new Wonders(G); G.allLamps.push(...G.wonders.lights()); G.cinder = new Cinder(G); G.cisles = new CIsles(G); G.allLamps.push(...G.cisles.lights()); G.rime = new Rime(G); G.clock = new Clock(G); G.tide = new Tide(G); G.guardians = new Guardians(G); G.allLamps.push(...G.guardians.by.rime.bowls); G.keepsakes = new Keepsakes(G); G.bloom = new Bloom(G); G.moon = new Moon(G); G.allLamps.push(...G.moon.lights()); G.dune = new Dune(G); G.storm = new Storm(G); G.prism = new Prism(G); G.echo = new Echo(G); G.cap = new Cap(G); G.bub = new Bub(G); G.tee = new Tee(G); G.roll = new Roll(G); G.ring = new Ring(G); G.year = new Year(G); G.tind = new Tind(G); G.weir = new Weir(G); G.wool = new Wool(G); G.trun = new Trun(G); G.lode = new Lode(G); G.slip = new Slip(G); G.sway = new Sway(G); G.span = new Span(G); G.mum = new Mum(G); G.gliss = new Gliss(G); G.allLamps.push(...G.gliss.lights(), ...G.slip.lights(), ...G.sway.lights(), ...G.span.lights(), ...G.mum.lights(), ...G.lode.lights(), ...G.trun.lights(), ...G.wool.lights(), ...G.weir.lights(), ...G.tind.lights(), ...G.year.lights(), ...G.ring.lights(), ...G.roll.lights(), ...G.tee.lights(), ...G.dune.lights(), ...G.storm.lights(), ...G.prism.lights(), ...G.echo.lights(), ...G.cap.lights(), ...G.bub.lights()); G.sun = new Sun(G); G.allLamps.push(...G.sun.lights()); G.extras = [G.rime, G.clock, G.tide, G.bloom, G.moon, G.dune, G.storm, G.prism, G.echo, G.cap, G.bub, G.tee, G.roll, G.ring, G.year, G.tind, G.weir, G.wool, G.trun, G.lode, G.slip, G.sway, G.span, G.mum, G.gliss, G.guardians, G.keepsakes, G.sun]; G.voyage = new Voyage(G); G.backdrop = new Backdrop(G, scene, sky, sunDir); G.quests.restore(); G.wonders.restore(); G.cinder.restore(); G.cisles.restore(); for (const m of G.extras) m.restore(); G.voyage.restore(); for (const c of G.caches) if (G.state.caches[c.to]) { c.lid.rotation.x = -1.2; c.lid.position.z = -0.3; c.glow.visible = false; }
  await step(0.76, 'Setting out the villages…'); G.home = new Home(G);
  // restore saved progress
  const s = G.state; slotWisps(); G.player.maxHp = s.maxHp; G.player.hp = s.maxHp;

  G.heartOf = { main: G.heart, mist: G.heart2, gale: G.heart4, dusk: G.heart5, hush: G.heart3, cinder: G.cinder.heart, ...G.cisles.hearts, rime: G.rime.heart, clock: G.clock.heart, tide: G.tide.heart, bloom: G.bloom.heart, moon: G.moon.heart, dune: G.dune.heart, storm: G.storm.heart, prism: G.prism.heart, echo: G.echo.heart, cap: G.cap.heart, bub: G.bub.heart, tee: G.tee.heart, roll: G.roll.heart, ring: G.ring.heart, year: G.year.heart, tind: G.tind.heart, weir: G.weir.heart, wool: G.wool.heart, trun: G.trun.heart, lode: G.lode.heart, slip: G.slip.heart, sway: G.sway.heart, span: G.span.heart, mum: G.mum.heart, gliss: G.gliss.heart }; G.lampsOf = { main: G.braziers, mist: G.springs, gale: G.chimes, dusk: G.pyres };
  for (const id in G.lampsOf) { const arr = s[ISLE[id].lampKey]; G.lampsOf[id].forEach((b, i) => { if (arr[i]) b.kindle(G, true); }); G.heartOf[id].setProgress(sum(arr)); }
  for (const sp of G.sparks) if (s.sparks[sp.id]) sp.take(); ui.sparks(Object.keys(s.sparks).length, G.sparks.length);
  for (const b of G.brambles) if ([s.braziers[1] || s.heart, s.springs[2], s.pyres[1]][b.group]) { b.state = 1; b.t = 2; }

  if (s.springs[0] && s.springs[1] && s.springs[2]) LAKE.level = LAKE.full;
  if (s.heart3) { U.uGlobal.value = 1; G.heart3.setProgress(3); }
  for (const id of ORDER) if (s[ISLE[id].flag]) { const h = G.heartOf[id]; h.awake = true; h.wave = WAVE[id]; for (const g of G.gloomlings) if (g.isle === id) { g.dead = true; g.obj.visible = false; } }
  makeFerry(world.docks[s.checkpoint] ? s.checkpoint : s.checkpoint === 'arena' ? 'hush' : 'home'); G.region = s.checkpoint;
  s.up = s.up || {}; if (params.get('up')) for (const u of UPGRADES) s.up[u.id] = 1;
  G.home.restore(); applyUpgrades(); growHome(false); if (params.get('shards')) s.road = { ...(s.road || {}), test: +params.get('shards') }; G.road = new Road(G); if (params.get('gain')) { delete s.road.got.main; s.road.placed = 0; } G.extras.push(G.road); G.house = new SableHouse(G, skin({ tex: 1, grain: 1.3 })); G.opening = new Opening(G); G.missions = new Missions(G); G.folk = new Folk(G); G.folk.restore(); G.extras.push(G.folk); G.feats = new Feats(G); G.extras.push(G.feats); G.cheer = new Cheer(G); G.story = new Story(G, ISLE, G.missions.gate); G.extras.push(G.story); if (params.get('told')) G.story.S.told = +params.get('told'); goHome(); G.spire = new Spire(G); G.spire.restore(); G.extras.push(G.spire); G.well = new Well(G); G.well.restore(); G.extras.push(G.well); G.tower = new Tower(G); G.tower.restore(); G.extras.push(G.tower); G.forge = new Forge(G); G.forge.restore(); G.extras.push(G.forge); G.vault = new Vault(G); G.vault.restore(); G.extras.push(G.vault); G.grotto = new Grotto(G); G.grotto.restore(); G.extras.push(G.grotto); G.thornkeep = new Thornkeep(G); G.thornkeep.restore(); G.extras.push(G.thornkeep); G.pyramid = new Pyramid(G); G.pyramid.restore(); G.extras.push(G.pyramid); G.stormtower = new StormTower(G); G.stormtower.restore(); G.extras.push(G.stormtower); G.kaleido = new Kaleido(G); G.kaleido.restore(); G.extras.push(G.kaleido); G.sporeway = new Sporeway(G); G.sporeway.restore(); G.extras.push(G.sporeway); G.bell = new Bell(G); G.bell.restore(); G.extras.push(G.bell); G.scalehouse = new Scalehouse(G); G.scalehouse.restore(); G.extras.push(G.scalehouse); G.mill = new Mill(G); G.mill.restore(); G.extras.push(G.mill); G.gyre = new Gyre(G); G.gyre.restore(); G.extras.push(G.gyre); G.alm = new Almanac(G); G.alm.restore(); G.extras.push(G.alm); G.gran = new Granary(G); G.gran.restore(); G.extras.push(G.gran); G.wstair = new Waterstair(G); G.wstair.restore(); G.extras.push(G.wstair); G.barn = new Barn(G); G.barn.restore(); G.extras.push(G.barn); G.round = new Roundhouse(G); G.round.restore(); G.extras.push(G.round); G.lstar = new Lodestar(G); G.lstar.restore(); G.extras.push(G.lstar); G.skiln = new Kiln(G); G.skiln.restore(); G.extras.push(G.skiln); G.oak = new Oak(G); G.oak.restore(); G.extras.push(G.oak); G.spin = new Spin(G); G.spin.restore(); G.extras.push(G.spin); G.play = new Playhouse(G); G.play.restore(); G.extras.push(G.play); G.rlight = new Rimelight(G); G.rlight.restore(); G.extras.push(G.rlight); G.isleName = (id) => ISLE[id]?.name || id; G.celebrate = celebrate; G.onSunRekindled = sunEnding; if (params.get('shards')) for (let k = 0; k < +params.get('shards'); k++) s.shards['test-' + k] = 1;
  G.bond = new Bond(G); G.bond.restore(); G.atlas = new Atlas(G, ISLE); G.ray = new SkyRay(G); G.charms = new Charms(G); applyUpgrades(); if (params.get('ray')) G.state.ray = 1; G.roadOpen = roadOpen; if (params.get('evo')) for (const k of G.state.wisps) G.bond.evolve(k, true);
  G.hot = new HotAir(G); G.extras.push(G.hot); G.surf = new Surf(G); G.extras.push(G.surf); G.peal = new Peal(G); G.extras.push(G.peal); G.glim = new Glim(G); G.extras.push(G.glim); G.showpiece = { main: G.hot, mist: G.surf, gale: G.peal, dusk: G.glim }; G.hush = new Hush(G); G.gloomlings.push(G.hush); G.kin = new Kin(G); G.extras.push(G.kin); G.lands = new Lands(G); G.extras.push(...G.lands.list); G.giant = new Giant(G); G.extras.push(G.giant); G.loss = new Loss(G); G.extras.push(G.loss); G.cold = new Cold(G); G.extras.push(G.cold); G.dawn = new Dawn(G); G.extras.push(G.dawn); G.allLamps.push(...G.giant.lights()); G.allLamps.push(...G.lands.lights()); if (s.heart3) { G.hush.dead = true; G.hush.obj.visible = false; } // isles with one goal instead of three lamps: `taken`, `busy`, `T` (where)
  for (const to of ['wick', 'reed', 'down', 'holl', 'fair']) G.roadMotes(ROADS.find((r) => r.to === to)); for (const i in s.motesTaken) G.motes.kill(+i); // after everything that places sparklings
  if (s.lighthouse) applyLighthouse(true);
  if (!s.crown) { const b = new THREE.Mesh(new THREE.OctahedronGeometry(0.55, 0), new THREE.MeshBasicMaterial({ color: 0xff9ec4 })); b.position.copy(P('crown', 0, 0, 1.6)); b.add(glowSprite(0xff7ab0, 5, 0.8)); scene.add(b); G.blossom = b; G.blossomY = b.position.y; }
  ui.motes(s.motes);

  G.player.teleport(G.cold.spawnAt(s.checkpoint) || (SPAWN[s.checkpoint] ? SPAWN[s.checkpoint]() : SPAWN.home()), Math.PI); cam.yaw = 0.5;
  const tp = params.get('tp'); if (tp) { const [x, y, z] = tp.split(',').map(Number); G.player.teleport(new THREE.Vector3(x, y, z)); }
  if (params.get('yaw')) cam.yaw = +params.get('yaw'); if (params.get('pitch')) cam.pitch = +params.get('pitch');
  G.player.root.userData.global = true; G.ferryStone.mesh.userData.global = true; sky.userData.global = true; cloudSea.userData.global = true;
  world.onGrass = (gm) => placeNew(gm); G.needWorld = needWorld; G.region = regionAt(G.player.pos.x, G.player.pos.z, G.player.pos.y) || G.region;
  { const lv = levelFor(G.region), w = worldKey(lv); showLevel({ scene, quiet: true }, lv); things = [...scene.children]; const steps = worldSteps(w); let t = performance.now(); // showLevel here only sorts everything into levels
    for (let i = 0; i < steps.length; i++) { steps[i](); if (performance.now() - t > 60) { await step(0.78 + 0.11 * (i + 1) / steps.length, 'Growing the grass…'); t = performance.now(); } }
    built.add(w); showLevel(G, lv); }
  updateCamera(0, true); await step(0.89, 'Painting the world…'); await prepareShaders((k, n, all) => ui.loadProgress(0.89 + 0.1 * k, `Painting the world… ${n} of ${all}`)); await step(1, 'Opening the gate…');
  if (greet) { vista = new Vista(G, painting); G.mapView = { scene: vista.scene, camera: vista.camera }; }
  G.mode = 'title'; G.ready = true; REPORT.done = Math.round(performance.now()); report(); ui.titleReady(); drawTitle(); localStorage.removeItem(BOOT_KEY);
  if (crashed) ui.hint('The last visit did not finish loading, so picture quality is now Low. You can raise it in the pause menu.', 10);
  initInput(canvas, () => { if (G.mode === 'play') initAudio(); });
  if (params.get('autostart') || sessionStorage.getItem('wispwild-begin')) { sessionStorage.removeItem('wispwild-begin'); startPlay(); }

  let last = performance.now(), fpsT = 0, frames = 0, low = 0, tick = false, steady = false, drawn = 0, skip = false; if (quality === 0) renderer.shadowMap.autoUpdate = false;
  function frame(now) {
    requestAnimationFrame(frame);
    // A machine that cannot hold 60 pictures a second looks far smoother at an even 30 than jumping between the two.
    if (steady && now - drawn < 25) return; drawn = now;
    const raw = (now - last) / 1000; last = now;
    if (G.mode === 'play' && !document.hidden && !G.covered && !skip) { const P = REPORT.play ??= { n: 0, t: 0, worst: 0, long: 0, hist: [0, 0, 0, 0] }; P.n++; P.t += raw; if (raw > 0.1) P.long++; if (raw > P.worst && P.n > 30) { P.worst = raw; P.where = G.level; } P.hist[raw < 0.02 ? 0 : raw < 0.036 ? 1 : raw < 0.06 ? 2 : 3]++; if (P.n % 300 === 0) { P.sharp = resScale; P.steady = steady; P.level = G.level; report(); } } const dt = Math.min(0.05, Math.max(0.001, raw));
    if (!params.get('sim')) { pollInput(); update(dt); }
    if (G.covered) { skip = true; return; } if (skip) { skip = false; fpsT = frames = 0; return; } // a loading screen is up: the time belongs to the building
    const mv = G.mapView; if (renderPass) { renderPass.scene = mv ? mv.scene : scene; renderPass.camera = mv ? mv.camera : camera; finish.enabled = !mv; }
    // Only what this level can see takes part in the drawing. The other worlds hold tens of thousands of objects: walking through
    // them, just to skip them, cost more than anything else the processor did in a frame.
    const all = scene.children; scene.children = all.filter((o) => o.visible && (o.layers.mask & 1));
    if (quality === 0) renderer.shadowMap.needsUpdate = (tick = !tick); // Low: shadows are redrawn every other frame
    try { if (composer) composer.render(); else renderer.render(mv ? mv.scene : scene, mv ? mv.camera : camera); } finally { scene.children = all; }
    // if the console can't keep up, quietly lower the internal resolution
    frames++; fpsT += raw; if (fpsT >= 1.5) { const fps = frames / fpsT; G.fps = fps; frames = 0; fpsT = 0; if (!document.hidden && !params.get('nodyn')) { const floor = quality === 0 ? 0.6 : 0.55; if (fps < (steady ? 27 : 42) && resScale > floor) { if (++low >= 2) { resScale = Math.max(floor, resScale - 0.15); resize(); low = 0; } } else if (fps < 54 && !steady) { if (++low >= 2) { steady = true; low = 0; } } else low = 0; } }
  }
  requestAnimationFrame(frame);
}
addEventListener('error', (e) => ui.error('Something went wrong: ' + e.message + '\n' + (e.filename || '') + ':' + e.lineno));
addEventListener('unhandledrejection', (e) => ui.error('Something went wrong: ' + (e.reason && (e.reason.stack || e.reason.message) || e.reason)));
document.addEventListener('visibilitychange', () => { if (document.hidden && G.mode === 'play' && !ui.pause.open && !G.cut) openPause(); });
boot();
