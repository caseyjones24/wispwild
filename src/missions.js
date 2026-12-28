// Missions: once an isle's heart is awake, the isle offers three named missions in the same space, like the stars of a
// painting world. Each pays out a sun shard: a piece of the sun's lost light, the thing the sun's gate counts.
// Getting one is a moment: the game stops, the hero cheers, a fanfare plays (`G.celebrate` in main.js).
//   tokens  eight small things hidden around the isle, three of them up high (red coins)
//   chief   a big gloomling that stands its ground, fearless of light: a fight in three rounds (class Chief)
//   stones  three humming stones that only a ground pound breaks
// State keys: `missions` { tokens: { main: [0/1 x8] }, stones: { main: [0/1 x3] }, seen: { main: 1 } } and `shards` { 'main-chief': 1 } (taken),
// `solved['m-main-chief']` (the shard has appeared).
import * as THREE from 'three';
import { P, rng, surfaceAt, groundAt, lakeAt, ISLANDS, TSEA } from './world.js';
import { Gloomling } from './entities.js';
import { burst } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';
import { SUN_GATE } from './voyage.js';

export const MISSIONS = {
  main: { tokens: 'Eight embers in high places', chief: 'The Ash Chief by the old mill', stones: 'Stamp on the humming stones', tok: 'ember', col: 0xff8a3a, flag: 'heart', sky: 'Ride Loft through the ember rings' },
  mist: { tokens: 'Eight pearls along the water', chief: 'The Mire Chief in the reeds', stones: 'Three stones sunk in the mud', tok: 'pearl', col: 0xe8f4ff, flag: 'heart2', sky: 'Ride Loft through the mist rings' },
  gale: { tokens: 'Eight feathers on the wind', chief: 'The Cliff Chief keeps watch', stones: 'Stones the wind cannot move', tok: 'feather', col: 0xbfefff, flag: 'heart4', sky: 'Ride Loft round the windy crown' },
  dusk: { tokens: 'Eight stars fallen on the moor', chief: 'The Dusk Chief in the deep dark', stones: 'Wake the sleeping stones', tok: 'star', col: 0xfff0a0, flag: 'heart5', sky: 'Ride Loft under the stars' },
  cinder: { tokens: 'Eight glass drops in the ash', chief: 'The Slag Chief on the black ridge', stones: 'Crack the cooling stones', tok: 'glass', col: 0xff6a3a, flag: 'heart6' , sky: 'Ride Loft over the lava' },
  cspout: { tokens: 'Eight sparks over the spouts', chief: 'The Spout Chief among the fountains', stones: 'Stones between the fountains', tok: 'ember', col: 0xffb040, flag: 'heart7' },
  craft: { tokens: 'Eight cinders adrift', chief: 'The Drift Chief on the far shore', stones: 'Stones on the pumice shore', tok: 'glass', col: 0xffd0a0, flag: 'heart8' },
  chollow: { tokens: 'Eight coals in the hollow', chief: 'The Hollow Chief under the nests', stones: 'Stones the cinderlings guard', tok: 'ember', col: 0xff4a20, flag: 'heart9' },
  rime: { tokens: 'Eight frost flowers', chief: 'The Frost Chief in the snow', stones: 'Stones frozen in the drifts', tok: 'flake', col: 0xcff0ff, flag: 'heart10' , sky: 'Ride Loft through the aurora' },
  clock: { tokens: 'Eight brass cogs', chief: 'The Gear Chief in the works', stones: 'Stones that keep time', tok: 'cog', col: 0xe0b050, flag: 'heart11' , sky: 'Ride Loft round the towers' },
  bub: { tokens: 'Eight pearls in the shallows', chief: 'The Bubble Chief on the sand bar', stones: 'Stones under the coral', tok: 'star', col: 0x9ae8ff, flag: 'heart20', sky: 'Ride Loft over the bubbles' },
  tee: { tokens: 'Eight brass weights in the meadow', chief: 'The Teeter Chief by the windmill', stones: 'Stones under the hay', tok: 'star', col: 0xe8c060, flag: 'heart21', sky: 'Ride Loft over the scales' },
  sway: { tokens: 'Eight acorns in the canopy', chief: 'The Bough Chief among the roots', stones: 'Stones the roots have swallowed', tok: 'star', col: 0x7ac86a, flag: 'heart31', sky: 'Ride Loft between the great trees' },
  gliss: { tokens: 'Eight frost stars on the mere', chief: 'The Floe Chief by the needle', stones: 'Stones under the snow', tok: 'star', col: 0xbfe4f6, flag: 'heart34', sky: 'Ride Loft round the needle' },
  mum: { tokens: 'Eight bronze masks on the green', chief: 'The Green Chief by the maypoles', stones: 'Stones under the clover', tok: 'star', col: 0xe8c060, flag: 'heart33', sky: 'Ride Loft round the maypoles' },
  span: { tokens: 'Eight brass pulleys on the moor', chief: 'The Crag Chief by the towers', stones: 'Stones the heather has swallowed', tok: 'star', col: 0xd8c08a, flag: 'heart32', sky: 'Ride Loft between the towers' },
  slip: { tokens: 'Eight clay beads in the dale', chief: 'The Kiln Chief by the pits', stones: 'Stones the clay has swallowed', tok: 'star', col: 0xd0784a, flag: 'heart30', sky: 'Ride Loft round the chimneys' },
  lode: { tokens: 'Eight iron rivets on the moor', chief: 'The Rust Chief among the stones', stones: 'Stones the heather hides', tok: 'star', col: 0x7a9ad8, flag: 'heart29', sky: 'Ride Loft round the standing stones' },
  trun: { tokens: 'Eight brass tickets along the lines', chief: 'The Yard Chief among the sidings', stones: 'Stones in the ballast', tok: 'star', col: 0xd08a50, flag: 'heart28', sky: 'Ride Loft along the trestle' },
  wool: { tokens: 'Eight bells on the downs', chief: 'The Bell Chief by the walls', stones: 'Stones among the heather', tok: 'star', col: 0xf0dca0, flag: 'heart27', sky: 'Ride Loft over the folds' },
  weir: { tokens: 'Eight drops in the high places', chief: 'The Sluice Chief on the terraces', stones: 'Stones in the stream beds', tok: 'star', col: 0x5ab0e8, flag: 'heart26', sky: 'Ride Loft down the falls' },
  tind: { tokens: 'Eight embers in the high places', chief: 'The Smoulder Chief in the stubble', stones: 'Stones under the ash', tok: 'star', col: 0xff7a30, flag: 'heart25', sky: 'Ride Loft over the burning heath' },
  year: { tokens: 'Eight acorns from the tall places', chief: 'The Bramble Chief in the old wood', stones: 'Stones under the leaves', tok: 'star', col: 0xe0a040, flag: 'heart24', sky: 'Ride Loft through the four seasons' },
  ring: { tokens: 'Eight moonstones on the moor', chief: 'The Ring Chief by the standing stones', stones: 'Stones among the heather', tok: 'star', col: 0xb8a8ff, flag: 'heart23', sky: 'Ride Loft over the rings' },
  roll: { tokens: 'Eight bronze discs on the heath', chief: 'The Tumble Chief on the summit', stones: 'Stones in the heather', tok: 'star', col: 0xd8a070, flag: 'heart22', sky: 'Ride Loft round the hill' },
  cap: { tokens: 'Eight spore pearls', chief: 'The Cap Chief under the gills', stones: 'Stones grown over with moss', tok: 'star', col: 0xd8a0ff, flag: 'heart19', sky: 'Ride Loft over the caps' },
  echo: { tokens: 'Eight echoes of a lost song', chief: 'The Echo Chief in the mist', stones: 'Stones that hum back', tok: 'star', col: 0x9af0d8, flag: 'heart18', sky: 'Ride Loft through the valley' },
  prism: { tokens: 'Eight shards of coloured glass', chief: 'The Prism Chief among the crystals', stones: 'Stones the crystals sing to', tok: 'star', col: 0xe0c8ff, flag: 'heart17', sky: 'Ride Loft round the crystals' },
  storm: { tokens: 'Eight sparks in the wind', chief: 'The Gale Chief on the moor', stones: 'Stones that hum before thunder', tok: 'star', col: 0xbfd8ff, flag: 'heart16', sky: 'Ride Loft through the storm' },
  dune: { tokens: 'Eight scarabs in the dunes', chief: 'The Sand Chief in the sinks', stones: 'Stones under the sand', tok: 'star', col: 0xffc060, flag: 'heart15' , sky: 'Ride Loft along the dunes' },
  moon: { tokens: 'Eight moonstones in the dust', chief: 'The Hollow Chief in the crater', stones: 'Stones that float', tok: 'star', col: 0xc8d8ff, flag: 'heart14' },
  bloom: { tokens: 'Eight seeds in the canopy', chief: 'The Thorn Chief in the ferns', stones: 'Stones under the roots', tok: 'flake', col: 0x9aff6a, flag: 'heart13' , sky: 'Ride Loft over the canopy' },
  tide: { tokens: 'Eight shells above the tide line', chief: 'The Brine Chief on the beach', stones: 'Stones the sea buried', tok: 'pearl', col: 0xffc8d8, flag: 'heart12', thief: 'Catch Nab, the gull thief' , sky: 'Ride Loft over the breakers' },
};
const ISLES = Object.keys(MISSIONS);

// A gloomling twice the size that does not run from light and takes a real fight
// A chief fights like Emberfall's gloomlings (`fight` in entities.js), only bigger and never afraid of light. Its hide turns every blow
// until it is on its back: dodge its charge as it arrives, let it run into a tree, a rock or a pillar you raised, or throw it (a ground
// pound, stone or steam). Each time it can lose a third of its strength, then it leaps up and comes down hard: jump the ring. Every
// round it charges once more in a row, and the last charge is the one that leaves it open; the second round it calls two helpers.
const v3 = new THREE.Vector3(), CHIEF_HP = 12, CHIEF_ROUND = 4, RING_V = 9.5, RING_R = 12;
class Chief extends Gloomling {
  constructor(pos, scene, isle, name) { super(pos, scene, isle); this.name = name; this.hp = this.maxHp = CHIEF_HP; this.reach = 2.6; this.girth = 1.3; this.rush = 18; this.reward = 20; this.fearless = this.fighter = this.chief = true; this.obj.scale.setScalar(2.1); this.flipped = 0; this.thrown = false; this.took = 0; this.left = 0; this.throwCd = 0; this.helpers = [];
    this.ring = new THREE.Mesh(new THREE.RingGeometry(0.86, 1, 56), new THREE.MeshBasicMaterial({ color: 0xffb060, transparent: true, opacity: 0.8, side: THREE.DoubleSide, depthWrite: false })); this.ring.rotation.x = -Math.PI / 2; this.ring.visible = false; this.ring.userData.level = this.obj.userData.level; scene.add(this.ring); placeNew(this.ring); this.ringR = 0; }
  get round() { return Math.min(2, Math.floor((this.maxHp - this.hp) / CHIEF_ROUND)); }
  damage(n, from, G, knock, heavy) {
    if (this.dead || !this.awake) return false; const open = this.mode === 'down' && this.open > 0;
    if (!open) { const thrown = this.thrown || heavy; this.thrown = false;
      if (thrown && this.throwCd <= 0 && this.mode !== 'lunge') { this.throwCd = 9; this.left = 0; this.tumble(G, false); return true; }
      this.hitT = 0.12; sfx('clang'); burst(v3.set(this.pos.x, this.pos.y + 2, this.pos.z), { n: 8, color: 0xdfe6ff, speed: 5, life: 0.3, size: 0.3 }); G.hintOnce('chief-hide', 'Its thick hide blocks your attacks. Dodge when it charges, or get it to crash into something hard, and it\'ll fall on its back.', 9); return false; }
    n = Math.min(n + (this.soak > 0 ? 1 : 0), CHIEF_ROUND - this.took, this.hp); this.thrown = false; if (n <= 0) return false;
    this.took += n; this.hp -= n; this.hitT = 0.25; sfx('hit'); G.hitStop(this.hp <= 0 ? 0.14 : 0.06); G.shake(0.25); burst(v3.set(this.pos.x, this.pos.y + 1.4, this.pos.z), { n: 14, color: 0xb9a2ff, speed: 5, life: 0.5, size: 0.5 });
    if (this.hp <= 0) this.die(G, true); else if (this.took >= CHIEF_ROUND) this.rise(G); return true;
  }
  freeze() { this.soak = 0; this.stun = Math.max(this.stun, 0.8); sfx('ice'); } // too big to freeze solid
  // back on its feet with a leap; the landing sends out the ring
  rise(G) { this.open = 0; this.mode = 'stalk'; this.atkCd = 1.6; this.leap = true; this.air = true; this.vel.set(0, 13, 0); sfx('growl');
    if (this.round === 1 && !this.helpers.length) for (const s of [-1, 1]) { const at = this.pos.clone(); at.x += s * 5; at.y = groundAt(at.x, at.z, at.y + 6); if (at.y > -1e8) { const g = new Gloomling(at, G.scene, this.isle); this.helpers.push(g); G.gloomlings.push(g); burst(at, { n: 24, color: 0x6a4fb0, speed: 5, life: 0.6, size: 0.6 }); } } }
  landed() { if (this.leap) { this.leap = false; this.boom = true; } else if (this.flung) { this.flung = false; this.heave = true; } }
  tumble(G, perfect) {
    if (perfect && this.left > 0) { this.again(); return; } // it wheels round and comes again
    super.tumble(G, perfect); this.open = perfect ? 3.4 : 2.8; this.took = 0; this.left = 0; G.hintOnce('chief-open', 'It is on its back. Hit it with everything you have!', 5); }
  again() { this.left--; this.mode = 'tell'; this.mt = 0.46; this.beaten = false; this.lunge.setLength(1); sfx('growl'); }
  fight(dt, G) {
    const was = this.mode, busy = super.fight(dt, G);
    if (this.mode === 'tell' && was === 'stalk') this.left = this.round;
    if (this.mode === 'rest' && was === 'lunge' && this.left > 0) { G.gloomTurn = this; this.again(); }
    if (this.mode === 'stalk' && was === 'down' && this.open <= 0 && !this.leap) this.rise(G); return busy; }
  update(dt, G) {
    if (this.dead) { if (this.ring.visible) this.ring.visible = false; for (const g of this.helpers) if (!g.dead) g.die(G, true); return; }
    this.throwCd -= dt; if (this.air && !this.leap && this.vel.y > 12) this.flung = true; super.update(dt, G); const p = this.pos, pl = G.player;
    if (this.heave) { this.heave = false; if (this.throwCd <= 0) { this.throwCd = 9; this.left = 0; this.tumble(G, false); } else this.boom = true; }
    if (this.boom) { this.boom = false; this.ringR = 1.5; this.ring.visible = true; this.ring.position.set(p.x, p.y + 0.25, p.z); this.struck = false; sfx('land'); G.shake(0.5); burst(v3.set(p.x, p.y + 0.2, p.z), { n: 30, color: 0xffb060, speed: 8, life: 0.5, size: 0.5, flat: true }); G.hintOnce('chief-ring', 'Jump over the ring!', 4); }
    if (this.ring.visible) { this.ringR += RING_V * dt; const R = this.ringR, q = this.ring.position; this.ring.scale.setScalar(R); this.ring.material.opacity = 0.85 * (1 - R / RING_R); const d = Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z);
      if (!this.struck && !G.peace && Math.abs(d - R) < 0.7 && pl.pos.y - groundAt(pl.pos.x, pl.pos.z, pl.pos.y + 1) < 0.7 && Math.abs(pl.pos.y - q.y) < 3 && pl.iframes <= 0) { this.struck = true; pl.hurt(q, G); } if (R > RING_R) this.ring.visible = false; }
    if (this.awake && this.hp < this.maxHp && Math.hypot(pl.pos.x - this.home.x, pl.pos.z - this.home.z) > 42) { this.hp = this.maxHp; this.mode = 'roam'; this.awake = false; for (const g of this.helpers) if (!g.dead) { g.dead = true; g.obj.visible = false; } this.helpers.length = 0; } // you left: it gets its breath back
  }
}

// Nab the gull: it stole a sun shard and hops from perch to perch round Tidewell, always just ahead of you.
// Wind is the rule: a gust that catches it knocks it down, dazed, and then you can grab it.
class Thief {
  constructor(G, perches) {
    this.G = G; this.perches = perches; this.at = 0; this.pos = perches[0].clone(); this.from = this.pos.clone(); this.to = this.pos.clone(); this.state = 'perch'; this.t = 0; this.seen = false;
    const g = new THREE.Group(), white = new THREE.MeshLambertMaterial({ color: 0xf2f4f6 }), grey = new THREE.MeshLambertMaterial({ color: 0x8a96a2 }), beak = new THREE.MeshLambertMaterial({ color: 0xf0b030 });
    const body = new THREE.Mesh(new THREE.SphereGeometry(0.5, 10, 8), white); body.scale.set(0.8, 0.75, 1.3); body.position.y = 0.55; g.add(body);
    const head = new THREE.Mesh(new THREE.SphereGeometry(0.3, 10, 8), white); head.position.set(0, 0.95, 0.5); g.add(head);
    const b = new THREE.Mesh(new THREE.ConeGeometry(0.09, 0.42, 6), beak); b.rotation.x = Math.PI / 2; b.position.set(0, 0.9, 0.86); g.add(b);
    for (const sx of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.06, 6, 4), new THREE.MeshBasicMaterial({ color: 0x101010 })); e.position.set(sx * 0.17, 1.02, 0.68); g.add(e); }
    const cap = new THREE.Mesh(new THREE.SphereGeometry(0.31, 10, 6, 0, 6.283, 0, 1.2), new THREE.MeshLambertMaterial({ color: 0x2a2a34 })); cap.position.set(0, 0.98, 0.48); cap.rotation.x = -0.4; g.add(cap); // a little bandit cap
    this.wings = [-1, 1].map((sx) => { const w = new THREE.Mesh(new THREE.BoxGeometry(1.3, 0.06, 0.5), grey); w.geometry.translate(sx * 0.65, 0, 0); w.position.set(sx * 0.3, 0.7, 0); g.add(w); return w; });
    const loot = new THREE.Mesh(new THREE.OctahedronGeometry(0.22), new THREE.MeshBasicMaterial({ color: 0xffd25a })); loot.position.set(0, 0.78, 1.05); g.add(loot); this.loot = loot;
    g.scale.setScalar(1.3); g.position.copy(this.pos); G.scene.add(g); placeNew(g); g.userData.level = 'tide'; this.o = g;
  }
  hop() { // to whichever of the next three perches is farthest from you
    const pl = this.G.player.pos; let best = -1, bd = -1;
    for (let k = 1; k <= 3; k++) { const i = (this.at + k) % this.perches.length, q = this.perches[i], d = Math.hypot(q.x - pl.x, q.z - pl.z); if (d > bd) { bd = d; best = i; } }
    this.at = best; this.from.copy(this.pos); this.to.copy(this.perches[best]); this.state = 'fly'; this.t = 0; this.dur = Math.max(1.2, this.from.distanceTo(this.to) / 10); sfx('gust', 0.5);
  }
  gust(pl, f) {
    if (this.state === 'dazed' || this.state === 'caught') return false; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz);
    if (d > 14 || Math.abs(this.pos.y - pl.pos.y) > 8 || (dx * f.x + dz * f.z) / d < 0.6) return false;
    this.state = 'fall'; this.t = 0; this.from.copy(this.pos); this.to.copy(this.pos).addScaledVector(f, 2.5); this.to.y = this.G.groundAt(this.to.x, this.to.z, this.pos.y + 1); sfx('hit'); return true;
  }
  update(dt) {
    const G = this.G, pl = G.player.pos, o = this.o; this.t += dt; const d = Math.hypot(pl.x - this.pos.x, pl.z - this.pos.z);
    if (!this.seen && d < 18) { this.seen = true; sfx('horn'); G.ui.banner('a thief!', 'Nab the gull', 'It has a sun shard'); }
    if (this.state === 'perch') { if (d < 8.5 && this.seen) this.hop(); this.wings.forEach((w, j) => w.rotation.z = (j ? -1 : 1) * 0.1); }
    else if (this.state === 'fly') { const u = Math.min(1, this.t / this.dur); this.pos.lerpVectors(this.from, this.to, u); this.pos.y += Math.sin(u * Math.PI) * 5;
      o.rotation.y = Math.atan2(this.to.x - this.from.x, this.to.z - this.from.z); this.wings.forEach((w, j) => w.rotation.z = (j ? -1 : 1) * Math.sin(this.t * 14) * 0.7); if (u >= 1) { this.state = 'perch'; this.t = 0; } }
    else if (this.state === 'fall') { const u = Math.min(1, this.t / 0.6); this.pos.lerpVectors(this.from, this.to, u); o.rotation.z = u * 1.4; if (u >= 1) { this.state = 'dazed'; this.t = 0; burst(this.pos, { n: 16, color: 0xffffff, speed: 3, life: 0.6, size: 0.3 }); } }
    else if (this.state === 'dazed') { o.rotation.z = 1.4; if (Math.random() < dt * 6) burst(this.v ? this.v.copy(this.pos).setY(this.pos.y + 1.4) : (this.v = this.pos.clone()), { n: 1, color: 0xfff0a0, speed: 1, life: 0.5, size: 0.25 });
      if (d < 1.8 && Math.abs(pl.y - this.pos.y) < 2) { this.state = 'caught'; this.t = 0; this.loot.visible = false; return 'caught'; }
      if (this.t > 4.5) { o.rotation.z = 0; this.hop(); } }
    else if (this.state === 'caught') { this.pos.y += dt * 6; this.wings.forEach((w, j) => w.rotation.z = (j ? -1 : 1) * Math.sin(this.t * 16) * 0.7); o.rotation.z = 0; if (this.t > 3) { o.visible = false; this.state = 'gone'; } }
    o.position.copy(this.pos); return null;
  }
}

// A stone on the bed of a lake could never be reached once the lake has filled: move it straight out to the muddy edge.
function ashore(p) {
  const w = lakeAt(p.x, p.z, true); if (!w || w.depth < 0.5) return; const d = Math.hypot(p.x - w.x, p.z - w.z) || 1, ux = (p.x - w.x) / d || 1, uz = (p.z - w.z) / d;
  for (let r = d; r < d + 40; r += 0.5) { const x = w.x + ux * r, z = w.z + uz * r, q = lakeAt(x, z, true); if (q && q.depth >= 0.5) continue; const g = surfaceAt(x, z); if (g) p.set(x, g.y, z); return; }
}

export class Missions {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.missions = st.missions || {}; const M = st.missions; for (const k of ['tokens', 'chief', 'stones', 'seen']) M[k] = M[k] || {};
    this.tokens = {}; this.stones = {}; this.sky = {}; this.extras = {}; this.chiefs = {}; this.chiefAt = {}; this.shards = {};
    for (const id of ISLES) {
      const isl = ISLANDS.find((i) => i.id === id), R = isl.R, r = rng(9000 + isl.seed * 31), m = MISSIONS[id];
      const ok = (p) => !G.dune?.pitAt(p.x, p.z) && !G.platforms.some((q) => q.solid && Math.hypot(p.x - q.x, p.z - q.z) < q.r + 1.2) && (!G.cinder || !G.cinder.cellsNear(p.x, p.z, 2.6).length) && (id !== 'tide' || p.y > isl.cy + TSEA.high + 0.6) && !isl.wet?.((p.x - isl.cx) / (isl.S || 1), (p.z - isl.cz) / (isl.S || 1)); // never on lava, below the high tide or in Yearwood's river
      const spot = (minR, maxR, up) => { for (let k = 0; k < 90; k++) { const a = r() * 6.283, d = R * (minR + r() * (maxR - minR)), p = P(id, Math.cos(a) * d, Math.sin(a) * d, up), q = surfaceAt(p.x, p.z); if (q && q.id === id && Math.abs(q.y + up - p.y) < 0.2 && ok(q)) return p; } return P(id, 0, 0, up); };
      M.tokens[id] = M.tokens[id] || [0, 0, 0, 0, 0, 0, 0, 0]; M.stones[id] = M.stones[id] || [0, 0, 0];
      this.tokens[id] = M.tokens[id].map((got, i) => { const p = spot(0.2, 0.82, i < 3 ? 2.5 : 1), w = lakeAt(p.x, p.z, true); if (w) p.y = Math.max(p.y, w.y + 1); /* over the water, not on the bed of the lake */ const o = this.token(m, p); o.visible = false; return { p, o, got: !!got }; });
      this.stones[id] = M.stones[id].map((b, i) => { const p = spot(0.25, 0.75, 0); ashore(p); const o = this.stone(m, p); return { p, o, broken: !!b }; });
      this.chiefAt[id] = spot(0.3, 0.6, 0);
      for (const k of this.kinds(id)) this.shards[`${id}-${k}`] = this.shard(id, k);
      if (m.sky) { // ten rings in a loop over the isle, rising and falling, for Loft
        const ringMat = () => new THREE.MeshBasicMaterial({ color: 0xffd27a, transparent: true, opacity: 0.3, blending: THREE.AdditiveBlending, depthWrite: false }), a0 = r() * 6.283, dir = r() < 0.5 ? 1 : -1;
        this.sky[id] = { on: false, i: 0, t: 0, rings: Array.from({ length: 10 }, (_, k) => { const a = a0 + dir * k / 10 * 6.283, rr = R * (isl.S || 1) * (0.45 + 0.2 * Math.sin(k * 1.7)), p = new THREE.Vector3(isl.cx + Math.cos(a) * rr, isl.cy + 15 + 9 * Math.sin(k * 0.9 + 1) + r() * 3, isl.cz + Math.sin(a) * rr);
          const o = new THREE.Mesh(this.ringGeo || (this.ringGeo = new THREE.TorusGeometry(3.2, 0.28, 8, 36)), ringMat()); o.position.copy(p); o.lookAt(isl.cx + Math.cos(a + dir * 0.3) * rr, p.y, isl.cz + Math.sin(a + dir * 0.3) * rr); o.userData.level = id; this.G.scene.add(o); placeNew(o); o.visible = false; return { p, o }; }) }; }
      if (m.thief) this.perches = Array.from({ length: 9 }, (_, i) => spot(0.3 + (i % 3) * 0.17, 0.4 + (i % 3) * 0.17, 0.05)).sort((a, b) => Math.atan2(a.z - isl.cz, a.x - isl.cx) - Math.atan2(b.z - isl.cz, b.x - isl.cx));
    }
    st.shards = st.shards || {}; this.gate = SUN_GATE;
    this.v = new THREE.Vector3();
  }
  token(m, p) { // a little thing in the isle's colour: an ember, a pearl, a feather, a star
    const g = new THREE.Group(), mat = new THREE.MeshBasicMaterial({ color: m.col });
    const geo = m.tok === 'cog' ? new THREE.TorusGeometry(0.26, 0.1, 5, 8) : m.tok === 'flake' ? new THREE.OctahedronGeometry(0.34, 0) : m.tok === 'glass' ? new THREE.ConeGeometry(0.22, 0.6, 5) : m.tok === 'feather' ? new THREE.ConeGeometry(0.14, 0.75, 6) : m.tok === 'star' ? new THREE.OctahedronGeometry(0.32) : m.tok === 'pearl' ? new THREE.SphereGeometry(0.27, 12, 8) : new THREE.TetrahedronGeometry(0.34);
    const mesh = new THREE.Mesh(geo, mat); g.add(mesh); const rim = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ color: 0x241a10, side: THREE.BackSide })); rim.scale.setScalar(1.25); g.add(rim);
    g.position.copy(p); this.G.scene.add(g); placeNew(g); return g;
  }
  stone(m, p) { // a squat standing stone with a pale seam; it hums when you are near
    const g = new THREE.Group(), body = new THREE.Mesh(new THREE.CylinderGeometry(0.75, 0.95, 1.1, 7), new THREE.MeshLambertMaterial({ color: 0x6a6670 }));
    body.position.y = 0.55; g.add(body); const cap = new THREE.Mesh(new THREE.SphereGeometry(0.75, 7, 5, 0, 6.283, 0, 1.4), body.material); cap.position.y = 1.08; g.add(cap);
    const seam = new THREE.Mesh(new THREE.TorusGeometry(0.8, 0.06, 4, 14), new THREE.MeshBasicMaterial({ color: m.col })); seam.rotation.x = Math.PI / 2; seam.position.y = 0.9; g.add(seam);
    g.position.copy(p); this.G.scene.add(g); placeNew(g); this.G.platforms.push({ x: p.x, z: p.z, r: 0.95, top: p.y + 1.4, bottom: p.y, solid: true }); g.userData.plat = this.G.platforms[this.G.platforms.length - 1]; return g;
  }
  shard(id, k) { // a sun shard: a spinning eight-pointed piece of gold light, the size of your head
    const g = new THREE.Group(), gold = new THREE.MeshBasicMaterial({ color: 0xffd25a }), dark = new THREE.MeshBasicMaterial({ color: 0x5a3a08, side: THREE.BackSide });
    for (const [sx, sy] of [[1, 1.6], [1.6, 1]]) { const m = new THREE.Mesh(new THREE.OctahedronGeometry(0.55), gold); m.scale.set(sx * 0.55, sy * 0.95, 0.35); g.add(m); const e = m.clone(); e.material = dark; e.scale.multiplyScalar(1.12); g.add(e); }
    const core = new THREE.Mesh(new THREE.SphereGeometry(0.22, 10, 8), new THREE.MeshBasicMaterial({ color: 0xfff6d8 })); g.add(core);
    g.visible = false; this.G.scene.add(g); placeNew(g); return { id: `${id}-${k}`, isle: id, k, o: g, p: new THREE.Vector3(), shown: false, name: MISSIONS[id]?.[k] };
  }
  showShard(sh, at, quiet) { sh.p.copy(at); sh.o.position.copy(at); sh.o.visible = true; sh.shown = true; if (!quiet) { sfx('wisp'); burst(at, { n: 60, color: 0xffd25a, speed: 7, life: 1.1, size: 0.55 }); } }
  // a shard from somewhere else (a villager's favour): named, listed on its isle's checklist, won with win(id, k, at)
  extra(id, k, name, open = () => true) { const sh = this.shards[`${id}-${k}`] = this.shard(id, k); sh.name = name; (this.extras[id] = this.extras[id] || []).push({ k, name, open }); if (this.G.state.solved[`m-${sh.id}`] && !this.G.state.shards[sh.id]) this.showShard(sh, P(id, 0, 0, 2.2), true); return sh; }
  kinds(id) { const m = MISSIONS[id]; return ['tokens', 'chief', 'stones', ...(m.thief ? ['thief'] : []), ...(m.sky ? ['sky'] : [])]; }
  gust(pl, f) { if (this.thief && this.G.level === 'tide' && this.open('tide')) this.thief.gust(pl, f); }
  count() { return Object.keys(this.G.state.shards || {}).length; }
  total() { return Object.keys(this.shards).length; }
  open(id) { return !!this.G.state[MISSIONS[id].flag] && !this.G.showpiece?.[id]?.busy; }
  done(id, k) { return !!this.G.state.solved[`m-${id}-${k}`]; }
  restore() {
    const st = this.G.state;
    for (const id of ISLES) { for (const s of this.stones[id]) if (s.broken) this.breakStone(s, true); for (const k of this.kinds(id)) { const sh = this.shards[`${id}-${k}`]; if (st.solved[`m-${sh.id}`] && !st.shards[sh.id]) this.showShard(sh, P(id, 0, 0, 2.2), true); } }
  }
  win(id, k, at) { // a mission is done: its sun shard appears where it ended
    const G = this.G; if (G.state.solved[`m-${id}-${k}`]) return; G.state.solved[`m-${id}-${k}`] = 1;
    this.showShard(this.shards[`${id}-${k}`], this.v.copy(at).setY(at.y + 1.8)); G.ui.hint('A sun shard', 4); G.cheer?.won(id, at); G.save();
  }
  rows(id) { // for the checklist
    const ex = (this.extras[id] || []).filter((e) => e.open()).map((e) => ({ k: e.k, t: e.name, n: this.done(id, e.k) ? 1 : 0, of: 1 }));
    if (!MISSIONS[id] || !this.open(id)) return ex; const sky = MISSIONS[id].sky && this.G.state.ray ? [{ k: 'sky', t: MISSIONS[id].sky, n: this.done(id, 'sky') ? 1 : 0, of: 1 }] : [];
    const t = this.G.state.missions.tokens[id], s = this.G.state.missions.stones[id], m = MISSIONS[id];
    return [{ k: 'tokens', t: m.tokens, n: this.done(id, 'tokens') ? 8 : t.reduce((a, c) => a + c, 0), of: 8 }, { k: 'chief', t: m.chief, n: this.done(id, 'chief') ? 1 : 0, of: 1 }, { k: 'stones', t: m.stones, n: this.done(id, 'stones') ? 3 : s.reduce((a, c) => a + c, 0), of: 3 }].concat(m.thief ? [{ k: 'thief', t: m.thief, n: this.done(id, 'thief') ? 1 : 0, of: 1 }] : [], sky, ex);
  }
  get active() { const c = this.chiefs[this.G.level]; return c && !c.dead && c.awake ? c : null; }
  pound(p, r) { // a ground pound breaks a humming stone you land on or beside
    const id = this.G.level; if (!this.stones[id] || !this.open(id)) return;
    this.stones[id].forEach((s, i) => { if (!s.broken && Math.hypot(s.p.x - p.x, s.p.z - p.z) < r * 0.75 && Math.abs(p.y - s.p.y) < 2.2) {
      this.breakStone(s); this.G.state.missions.stones[id][i] = 1; const n = this.G.state.missions.stones[id].reduce((a, c) => a + c, 0);
      if (n === 3) this.win(id, 'stones', s.p); else this.G.ui.hint(`${MISSIONS[id].stones} &nbsp; ${n} / 3`, 4); this.G.save(); } });
  }
  updateSky(id, dt) { // the ring course: fly through the first ring on Loft to start; 45 seconds for all ten
    const G = this.G, k = this.sky[id], done = this.done(id, 'sky'), met = !!G.state.ray, pl = G.player.pos, LIMIT = 45;
    k.rings.forEach((g, i) => { g.o.visible = met && !done && (k.on ? i >= k.i : true); g.o.material.opacity = k.on ? (i === k.i ? 0.95 : 0.25) : i === 0 ? 0.9 : 0.15; g.o.scale.setScalar(k.on && i === k.i ? 1 + Math.sin(G.time * 6) * 0.05 : i === 0 && !k.on ? 1.2 : 0.85); });
    if (done || !met) return; const riding = G.ray?.riding, cur = k.rings[k.on ? k.i : 0];
    if (riding && cur.p.distanceTo(this.v.set(pl.x, pl.y + 0.6, pl.z)) < 3.6) {
      if (!k.on) { k.on = true; k.i = 0; k.t = 0; G.ui.banner('a ring course', MISSIONS[id].sky, `${LIMIT} seconds`); }
      k.i++; sfx('chime'); burst(cur.p, { n: 30, color: 0xffd27a, speed: 6, life: 0.6, size: 0.5 });
      if (k.i >= k.rings.length) { k.on = false; this.win(id, 'sky', cur.p); return; } G.ui.hint(`${k.i} / ${k.rings.length} &nbsp; ${Math.ceil(LIMIT - k.t)} s`, 2);
    }
    if (k.on) { k.t += dt; if (k.t > LIMIT || (!riding && k.t > 2)) { k.on = false; sfx('fall'); G.ui.hint(riding ? 'Out of time. The first ring is waiting.' : 'The course ends when you leave Loft.', 4); } }
  }
  breakStone(s, quiet) {
    s.broken = true; s.o.visible = false; const i = this.G.platforms.indexOf(s.o.userData.plat); if (i >= 0) this.G.platforms.splice(i, 1);
    if (!quiet) { sfx('terra'); sfx('chime'); this.G.shake(0.3); burst(this.v.copy(s.p).setY(s.p.y + 1), { n: 30, color: 0x9a96a0, speed: 6, life: 0.7, size: 0.5 }); }
  }
  update(dt) {
    const G = this.G, id = G.level, st = G.state;
    for (const k in this.shards) { const sh = this.shards[k]; if (!sh.shown || st.shards[k]) continue; sh.o.rotation.y += dt * 2.6; sh.o.position.y = sh.p.y + Math.sin(G.time * 2) * 0.25;
      const pl = G.player.pos; if (!G.cut && Math.hypot(pl.x - sh.o.position.x, pl.y + 1 - sh.o.position.y, pl.z - sh.o.position.z) < 1.8) { st.shards[k] = 1; sh.o.visible = false; G.save(); G.celebrate('Sun shard', sh.name, `${this.count()} of ${this.total()}`); } }
    if (!MISSIONS[id]) return;
    const on = this.open(id);
    for (const t of this.tokens[id]) t.o.visible = on && !t.got;
    if (!on) return;
    if (!st.missions.seen[id] && !G.cut) { st.missions.seen[id] = 1; G.ui.banner('three missions', G.isleName?.(id) || id, 'Look for them on the list'); G.save(); }
    const pl = G.player.pos;
    this.tokens[id].forEach((t, i) => { if (t.got) return; t.o.rotation.y += dt * 2.2; t.o.position.y = t.p.y + Math.sin(G.time * 2.4 + i) * 0.15;
      if (Math.hypot(pl.x - t.p.x, pl.y + 0.9 - t.p.y, pl.z - t.p.z) < 1.25) { t.got = true; st.missions.tokens[id][i] = 1; const n = st.missions.tokens[id].reduce((a, c) => a + c, 0);
        sfx('spark'); burst(t.p, { n: 24, color: MISSIONS[id].col, speed: 5, life: 0.6, size: 0.4 }); G.ui.hint(`${MISSIONS[id].tokens} &nbsp; ${n} / 8`, 3); if (n === 8) this.win(id, 'tokens', t.p); G.save(); } });
    for (const s of this.stones[id]) if (!s.broken) s.o.children[2].material.color.setHex(Math.hypot(pl.x - s.p.x, pl.z - s.p.z) < 6 && Math.sin(G.time * 8) > 0 ? 0xffffff : MISSIONS[id].col);
    // the chief: made the first time you visit an awake isle, waits until you come close
    if (!this.done(id, 'chief') && !this.chiefs[id] && !G.cut) { /* not during the heart's waking, whose wave would take it */ const c = this.chiefs[id] = new Chief(this.chiefAt[id], G.scene, id, MISSIONS[id].chief.replace(/ (by|in|keeps).*/, '')); c.awake = false; G.gloomlings.push(c); c.onDie = () => this.win(id, 'chief', c.pos); }
    const c = this.chiefs[id]; if (c && !c.dead && !c.awake && !G.celeb && Math.hypot(pl.x - c.pos.x, pl.z - c.pos.z) < 14) { c.awake = true; sfx('horn'); G.ui.banner('a chief stands its ground', c.name, 'Dodge its charge as it arrives'); }
    if (c && !c.awake) c.stun = 1; // it waits
    if (c && c.dead && !this.done(id, 'chief')) this.win(id, 'chief', c.pos);
    if (this.sky[id]) this.updateSky(id, dt);
    if (MISSIONS[id].thief && !this.done(id, 'thief')) { if (!this.thief) this.thief = new Thief(G, this.perches); if (this.thief.update(dt) === 'caught') { sfx('pop'); this.win(id, 'thief', this.thief.pos); } }
  }
}
