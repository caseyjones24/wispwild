// Jobs: what there is to do on an isle once it is awake, besides the story. A chief that stands its ground, a thief on Tidewell, and whatever
// other parts of the game add with `extra()`: a favour for somebody, a dungeon, a feat. None of them gives a piece of the sun: those come only
// from the big moment of a place (road.js). A job gives motes, and whatever the person who asked gives you.
// State keys: `solved['m-main-chief']`, `missions.seen`. (Tokens, humming stones and ring races are gone; their places are still rolled, so chiefs stand where they did.)
import * as THREE from 'three';
import { P, rng, surfaceAt, groundAt, ISLANDS, TSEA, colliders } from './world.js';
import { Gloomling, gloomMat } from './entities.js';
import { patchLit } from './shaders.js';
import { Sculpt, egg, tube, blade } from './beasts.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';
import { Furnace } from './furnace.js';
import { PIECES, piecesOf, foundOf } from './road.js';

export const MISSIONS = {
  main: { chief: 'The Furnace by the east cliff', flag: 'heart' },
  mist: { chief: 'The Mire Chief in the reeds', flag: 'heart2' },
  gale: { chief: 'The Cliff Chief keeps watch', flag: 'heart4' },
  dusk: { chief: 'The Dusk Chief in the deep dark', flag: 'heart5' },
  cinder: { chief: 'The Slag Chief on the black ridge', flag: 'heart6' },
  cspout: { chief: 'The Spout Chief among the fountains', flag: 'heart7' },
  craft: { chief: 'The Drift Chief on the far shore', flag: 'heart8' },
  chollow: { chief: 'The Hollow Chief under the nests', flag: 'heart9' },
  rime: { chief: 'The Frost Chief in the snow', flag: 'heart10' },
  clock: { chief: 'The Gear Chief in the works', flag: 'heart11' },
  bub: { chief: 'The Bubble Chief on the sand bar', flag: 'heart20' },
  tee: { chief: 'The Teeter Chief by the windmill', flag: 'heart21' },
  sway: { chief: 'The Bough Chief among the roots', flag: 'heart31' },
  gliss: { chief: 'The Floe Chief by the needle', flag: 'heart34' },
  mum: { chief: 'The Green Chief by the maypoles', flag: 'heart33' },
  span: { chief: 'The Crag Chief by the towers', flag: 'heart32' },
  slip: { chief: 'The Kiln Chief by the pits', flag: 'heart30' },
  lode: { chief: 'The Rust Chief among the stones', flag: 'heart29' },
  trun: { chief: 'The Yard Chief among the sidings', flag: 'heart28' },
  wool: { chief: 'The Bell Chief by the walls', flag: 'heart27' },
  weir: { chief: 'The Sluice Chief on the terraces', flag: 'heart26' },
  tind: { chief: 'The Smoulder Chief in the stubble', flag: 'heart25' },
  year: { chief: 'The Bramble Chief in the old wood', flag: 'heart24' },
  ring: { chief: 'The Ring Chief by the standing stones', flag: 'heart23' },
  roll: { chief: 'The Tumble Chief on the summit', flag: 'heart22' },
  cap: { chief: 'The Cap Chief under the gills', flag: 'heart19' },
  echo: { chief: 'The Echo Chief in the mist', flag: 'heart18' },
  prism: { chief: 'The Prism Chief among the crystals', flag: 'heart17' },
  storm: { chief: 'The Gale Chief on the moor', flag: 'heart16' },
  dune: { chief: 'The Sand Chief in the sinks', flag: 'heart15' },
  moon: { chief: 'The Hollow Chief in the crater', flag: 'heart14' },
  bloom: { chief: 'The Thorn Chief in the ferns', flag: 'heart13' },
  tide: { chief: 'The Brine Chief on the beach', flag: 'heart12', thief: 'Catch Nab, the gull thief' },
};
const ISLES = Object.keys(MISSIONS);

// The chiefs: what is left of the gloom once an isle's heart is awake. Each is the one that held on hardest there, twice the size of the
// rest and not afraid of the light. Every blow hurts one. What opens it is its own trick going wrong (`special`), or a charge that misses;
// then it is dizzy and each blow counts double. At two thirds and at one third of its strength it leaps up, comes down in a ring you
// have to jump, and is angrier from then on. Four kinds (`STYLE`):
//   ash    ate Emberfall's fires. It coughs them back up in a fan that leaves the ground burning. Water down its throat first.
//   mire   drank the lake. It sinks out of sight and comes up under you. A ground pound on its shadow brings it up early.
//   cliff  swallowed Galecrest's wind. It breathes in and blows you off your feet. A gust in the face while it breathes in chokes it.
//   dusk   stole the moor's lights. There are three of it, and only the one with the lights inside is real.
const v3 = new THREE.Vector3(), v3b = new THREE.Vector3(), CHIEF_HP = 36, RING_V = 9.5, RING_R = 12, patchGeo = new THREE.CircleGeometry(1, 24).rotateX(-Math.PI / 2);
const STYLE = { ash: { col: 0x3a1c18, rim: 0xff8a4a, sub: 'It ate every fire on the island' }, mire: { col: 0x1c3436, rim: 0x6ad0b0, sub: 'It drank the lake, and it wants more' }, cliff: { col: 0x2c3458, rim: 0x9ad8ff, sub: 'It swallowed the wind' }, dusk: { col: 0x2a1a44, rim: 0xc08aff, sub: 'It keeps the lights it stole' } };
const KINDS = Object.keys(STYLE), shapeL = new THREE.SphereGeometry(0.085, 12, 9);
const antlers = (s) => s.pair((e) => { s.add(tube([[e * 0.2, 0, 0], [e * 0.55, 0.45, 0], [e * 0.5, 0.95, 0], [e * 0.85, 1.3, 0.1]], [0.12, 0.09, 0.07, 0.02], 10, 24), 0x8a7a9a); s.add(tube([[e * 0.54, 0.6, 0], [e * 0.95, 0.75, 0.05], [e * 1.05, 1.05, 0.1]], [0.07, 0.05, 0.015], 8, 14), 0x8a7a9a); });
class Chief extends Gloomling {
  constructor(pos, scene, isle, name) { super(pos, scene, isle); this.name = name; this.kind = KINDS[Math.max(0, ISLES.indexOf(isle)) % 4]; this.sub = STYLE[this.kind].sub; this.hp = this.maxHp = CHIEF_HP; this.reach = 2.6; this.girth = 1.5; this.tall = 3.1; this.rush = 18; this.tellT = 0.7; this.far = 9; this.want = 6.5; this.reward = 20; this.fearless = this.fighter = this.chief = this.poise = true; this.obj.scale.setScalar(2.1); this.left = 0; this.throwCd = 0; this.round = 0; this.spCd = 4; this.sp = null; this.spT = 0; this.helpers = []; this.pools = []; this.dress();
    const flat = (color, opacity) => { const m = new THREE.Mesh(patchGeo, new THREE.MeshBasicMaterial({ color, transparent: true, opacity, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 })); m.visible = false; m.userData.level = this.obj.userData.level; m.userData.crisp = true; scene.add(m); placeNew(m); return m; }; this.flat = flat; this.shade = flat(0x0a0614, 0.55);
    this.ring = new THREE.Mesh(new THREE.RingGeometry(0.86, 1, 56), new THREE.MeshBasicMaterial({ color: 0xffb060, transparent: true, opacity: 0.8, side: THREE.DoubleSide, depthWrite: false })); this.ring.rotation.x = -Math.PI / 2; this.ring.visible = false; this.ring.userData.level = this.obj.userData.level; scene.add(this.ring); placeNew(this.ring); this.ringR = 0; }
  dress() { // what it took shows on it
    const S = STYLE[this.kind], s = new Sculpt(), g = this.obj; this.body.material = gloomMat({ color: S.col, emissive: 0x180f2e, rim: S.rim }); let mat = null;
    if (this.kind === 'ash') { for (let i = 0; i < 7; i++) { const a = i / 7 * 6.283; s.add(tube([[Math.cos(a) * 0.3, 0, Math.sin(a) * 0.3], [Math.cos(a) * 0.5, 0.3, Math.sin(a) * 0.5], [Math.cos(a) * 0.42, 0.75, Math.sin(a) * 0.42]], [0.13, 0.1, 0.02], 8, 12), 0xff9a3a); } mat = new THREE.MeshBasicMaterial({ vertexColors: true }); }
    else if (this.kind === 'mire') for (let i = 0; i < 11; i++) { const a = i * 2.4, r = 0.1 + i * 0.035; s.add(tube([[Math.cos(a) * r, 0, Math.sin(a) * r], [Math.cos(a) * r * 1.5, 0.6, Math.sin(a) * r * 1.5], [Math.cos(a) * r * 2.4, 1.15 - i * 0.04, Math.sin(a) * r * 2.4]], [0.04, 0.035, 0.015], 7, 12), i % 2 ? 0x6a8a4a : 0x8aa05a); if (i % 3 === 0) s.add(egg(0.07, 0.19, 0.07, null, 12), 0x6a4428, [Math.cos(a) * r * 2.1, 0.95 - i * 0.03, Math.sin(a) * r * 2.1]); }
    else if (this.kind === 'cliff') { s.pair((e) => s.add(tube([[e * 0.25, 0, 0], [e * 0.8, 0.3, -0.1], [e * 1.15, 0.8, 0], [e * 1.0, 1.25, 0.2]], [0.19, 0.16, 0.11, 0.02], 12, 30, (t) => 1 + 0.08 * Math.sin(t * 60)), 0xe0d6bc)); for (let i = 0; i < 9; i++) s.add(blade(0.8, 0.22, 0.25), i % 2 ? 0xdfe8f4 : 0x9ab0cc, [0, -0.1, -0.15], [-0.9 - 0.1 * (i % 3), (i - 4) * 0.3, 0]); }
    else { antlers(s); this.lamp = new THREE.Group(); for (let i = 0; i < 5; i++) { const q = new THREE.Mesh(shapeL, new THREE.MeshBasicMaterial({ color: 0xffd890 })), b = (i - 2) * 0.42; q.position.set(Math.sin(b) * 0.72, 0.42 + (i % 2) * 0.16, Math.cos(b) * 0.72); this.lamp.add(q); } const gl = glowSprite(0xffc060, 2.2, 0.7); gl.position.set(0, 0.5, 0.8); this.lamp.add(gl); g.add(this.lamp); }
    this.crown = s.mesh(mat || patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })), g, [0, 1.35, -0.05]); }
  damage(n, from, G, knock, heavy) {
    if (this.dead || !this.awake || this.sunk) return false; const open = this.mode === 'down' && this.open > 0; if (this.returned) n = 4; if (this.soak > 0) n += 0.5; if (open) n *= 2;
    this.hp -= n; this.hitT = 0.2; sfx('hit'); G.hitStop(this.hp <= 0 ? 0.14 : 0.03); G.shake(open ? 0.25 : 0.12); burst(v3.set(this.pos.x, this.pos.y + 1.8, this.pos.z), { n: open ? 18 : 9, color: open ? 0xffd98a : STYLE[this.kind].rim, speed: 6, life: 0.45, size: 0.45 });
    if (this.hp <= 0) { this.die(G, true); return true; } const r = Math.min(2, Math.floor((1 - this.hp / this.maxHp) * 3)); if (r > this.round) { this.round = r; this.rise(G); return true; }
    if (heavy && this.throwCd <= 0 && !open && this.mode !== 'lunge' && !this.sp) { this.throwCd = 9; this.tumble(G, false); } return true; }
  freeze() { this.soak = 0; this.stun = Math.max(this.stun, 0.8); sfx('ice'); } // too big to freeze solid
  die(G, drop) { super.die(G, drop); this.tidy(); }
  tidy() { this.endSp(); for (const q of this.pools) q.m.visible = false; this.pools.length = 0; for (const g of this.helpers) if (!g.dead) { g.dead = true; g.obj.visible = false; burst(g.pos, { n: 20, color: 0x6a4fb0, speed: 5, life: 0.6, size: 0.5 }); } this.helpers.length = 0; }
  // stronger and angrier: a leap, and a ring where it lands
  rise(G) { this.endSp(); this.letGo(G); this.open = 0; this.mode = 'stalk'; this.atkCd = 1.6; this.spCd = 2.6; this.leap = true; this.air = true; this.vel.set(0, 13, 0); sfx('growl'); G.shake(0.3);
    if (this.round === 1 && this.kind !== 'dusk') for (const s of [-1, 1]) { const at = this.pos.clone(); at.x += s * 5; at.y = groundAt(at.x, at.z, at.y + 6); if (at.y > -1e8) { const g = new Gloomling(at, G.scene, this.isle); g.fearless = true; this.helpers.push(g); G.gloomlings.push(g); burst(at, { n: 24, color: 0x6a4fb0, speed: 5, life: 0.6, size: 0.6 }); } } }
  landed() { if (this.leap) { this.leap = false; this.boom = true; } }
  tumble(G, perfect) { if (perfect && this.left > 0) { this.again(); return; } // it wheels round and comes again
    super.tumble(G, perfect); this.open = perfect ? 3.2 : 2.8; this.left = 0; this.spCd = Math.max(this.spCd, 2); G.hintOnce('chief-open', 'It\'s seeing stars! Everything hurts it twice as much right now.', 5); }
  again() { this.left--; this.mode = 'tell'; this.mt = 0.46; this.beaten = false; this.lunge.setLength(1); sfx('growl'); }
  fight(dt, G) {
    if (this.stun <= 0 && (this.sp || (this.mode === 'stalk' && (this.spCd -= dt) <= 0 && G.gloomTurn !== this && !G.peace && Math.hypot(G.player.pos.x - this.pos.x, G.player.pos.z - this.pos.z) < 22))) { this.special(dt, G); return true; }
    const was = this.mode, busy = super.fight(dt, G); if (this.mode === 'tell' && was === 'stalk') this.left = this.round; if (this.mode === 'rest' && was === 'lunge' && this.left > 0) { G.gloomTurn = this; this.again(); } return busy; }
  endSp() { this.sp = null; this.sunk = false; this.noStomp = false; this.shade.visible = false; this.spCd = 6.5 - this.round * 1.2; if (this.fakes) for (const f of this.fakes) if (!f.dead) { f.dead = true; f.obj.visible = false; burst(f.pos, { n: 26, color: 0xa88ad8, speed: 5, life: 0.6, size: 0.6 }); } this.fakes = null; }
  choke(G, text) { this.endSp(); this.tumble(G, false); this.open = 3.6; this.spCd = 7; G.slowMo(0.25); if (text) G.hintOnce('choke-' + this.kind, text, 5); }
  special(dt, G) {
    const p = this.pos, pl = G.player, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1, ux = dx / d, uz = dz / d, hint = (t) => G.hintOnce('sp-' + this.kind, t, 8); this.spT += dt; const t = this.spT;
    if (!this.sp) { this.sp = this.kind; this.spT = 0; this.did = 0; sfx('growl'); if (this.kind === 'dusk') this.split(G); return; }
    if (this.sp === 'ash') { this.obj.rotation.y = Math.atan2(ux, uz); if (t < 0.95) { hint('It\'s about to cough up fire! Throw water down its throat.'); if (this.soak > 4) { burst(v3.set(p.x, p.y + 2.4, p.z), { n: 40, color: 0xe4e4ec, speed: 5, life: 1, size: 0.8, up: 4 }); this.choke(G, 'It choked on it!'); return; } if (Math.random() < dt * 40) spawn(v3.set(p.x + ux * 1.6, p.y + 1.8, p.z + uz * 1.6), { x: 0, y: 3, z: 0 }, { color: 0xff8a3a, life: 0.4, size: 0.7 }); }
      else if (!this.did) { this.did = 1; sfx('burn'); G.shake(0.3); const n = 3 + this.round * 2, from = new THREE.Vector3(p.x + ux * 1.8, p.y + 2, p.z + uz * 1.8); for (let i = 0; i < n; i++) { const a = (i - (n - 1) / 2) * 0.27, c = Math.cos(a), s = Math.sin(a), r = Math.max(6, d); G.fight.shoot(this, from, v3.set(p.x + (ux * c - uz * s) * r, pl.pos.y + 0.6, p.z + (ux * s + uz * c) * r), 13, 0xff8a3a, 0.22); G.fight.shots[G.fight.shots.length - 1].end = (q) => this.scorch(q); } }
      else if (t > 1.7) this.endSp(); }
    else if (this.sp === 'mire') { if (t < 0.5) { this.sunk = this.noStomp = true; if (Math.random() < dt * 60) spawn(v3.set(p.x + (Math.random() - 0.5) * 3, p.y + 0.2, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 4, z: 0 }, { color: 0x6a8a80, life: 0.5, size: 0.5, gravity: 9 }); } else if (t < 2.1) { hint('It went under! Keep moving. A ground pound on its shadow will bring it up early.'); if (t < 1.75) { const nx = p.x + ux * Math.min(d, 8.2 * dt), nz = p.z + uz * Math.min(d, 8.2 * dt), y = groundAt(nx, nz, p.y + 2); if (y > -1e8) p.set(nx, y, nz); } this.shade.visible = true; this.shade.position.set(p.x, p.y + 0.12, p.z); this.shade.scale.setScalar(1.6 + Math.max(0, t - 1.6) * 2.4); }
      else if (!this.did) { this.did = 1; this.sunk = this.noStomp = false; this.shade.visible = false; this.boom = true; sfx('splash'); G.shake(0.5); burst(p, { n: 60, color: 0x8ab0a0, speed: 10, life: 0.8, size: 0.7, up: 6, gravity: 9 }); if (d < 2.8 && Math.abs(pl.pos.y - p.y) < 3 && !G.peace && pl.iframes <= 0) { pl.hurt(p, G); pl.vel.y = 15; } } else if (t > 3) this.endSp(); }
    else if (this.sp === 'cliff') { this.obj.rotation.y = Math.atan2(ux, uz); if (t < 1.1) { hint('It\'s breathing in! Gust it right in the face, or get behind something.'); if (Math.random() < dt * 60) { const a = Math.random() * 1.2 - 0.6, r = 5 + Math.random() * 4, c = Math.cos(a), s = Math.sin(a), qx = ux * c - uz * s, qz = ux * s + uz * c; spawn(v3.set(p.x + qx * r, p.y + 1 + Math.random() * 2, p.z + qz * r), { x: -qx * 12, y: 0, z: -qz * 12 }, { color: 0xcff0ff, life: 0.5, size: 0.35 }); } }
      else if (t < 2.5) { if (!this.did) { this.did = 1; sfx('gust'); this.bx = ux; this.bz = uz; } this.obj.rotation.y = Math.atan2(this.bx, this.bz); for (let i = 0; i < 3; i++) if (Math.random() < dt * 50) spawn(v3.set(p.x + this.bx * 2, p.y + 1 + Math.random() * 1.8, p.z + this.bz * 2), { x: this.bx * 26 + (Math.random() - 0.5) * 10, y: 0, z: this.bz * 26 + (Math.random() - 0.5) * 10 }, { color: 0xdff6ff, life: 0.6, size: 0.45 }); if (d < 16 && ux * this.bx + uz * this.bz > 0.72 && Math.abs(pl.pos.y - p.y) < 4 && !this.cover(p, pl.pos)) { const k = (pl.grounded ? 62 : 46) * dt; pl.vel.x += this.bx * k * 1.25; pl.vel.z += this.bz * k * 1.25; pl.pos.x += this.bx * 7 * dt; pl.pos.z += this.bz * 7 * dt; } } else if (t > 3) this.endSp(); }
    else { hint('There are three of them now! Only one\'s still carrying the lights.'); if (!this.fakes) { this.endSp(); return; } this.obj.rotation.y = Math.atan2(ux, uz); if (this.hp < this.hp0) { this.choke(G, 'That\'s the real one!'); return; } const live = this.fakes.filter((f) => !f.dead), a = G.cam.yaw; this.a0 += dt * 1.3; const put = (q, k) => { const b = a + Math.sin(this.a0 + k * 2.094) * 1.15, r = 6.5 + Math.cos(this.a0 + k * 2.094) * 1.8, x = pl.pos.x - Math.sin(b) * r, z = pl.pos.z - Math.cos(b) * r, y = groundAt(x, z, pl.pos.y + 3); if (y > -1e8 && Math.abs(y - pl.pos.y) < 5) q.lerp(v3.set(x, y, z), Math.min(1, dt * 4)); }; put(p, 0); for (const f of live) { put(f.pos, f.k); f.vel.set(0, 0, 0); }
      if (!live.length || t > 7) { for (const f of live) G.fight.shoot(f, f.pos.clone().setY(f.pos.y + 2), v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z), 15, 0xb88aff); G.fight.shoot(this, v3b.set(p.x, p.y + 2, p.z), v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z), 15, 0xb88aff); this.endSp(); } else if (Math.floor(t / 1.5) > this.did) { this.did++; const f = live[this.did % live.length]; G.fight.shoot(f, f.pos.clone().setY(f.pos.y + 2), v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z), 13, 0xb88aff); } } }
  split(G) { const p = this.pos; this.hp0 = this.hp; this.a0 = Math.random() * 6.28; this.fakes = [1, 2].map((k) => { const f = new Shade2(p.clone(), G.scene, this.isle); f.k = k; G.gloomlings.push(f); return f; }); burst(v3.set(p.x, p.y + 1.5, p.z), { n: 60, color: 0xa88ad8, speed: 9, life: 0.7, size: 0.7 }); sfx('slip'); }
  cover(a, b) { const dx = b.x - a.x, dz = b.z - a.z, l = Math.hypot(dx, dz) || 1; const hid = (c, top) => { const u = ((c.x - a.x) * dx + (c.z - a.z) * dz) / l; if (u < 1.5 || u > l - 0.3 || top < b.y + 1) return false; return Math.abs((c.x - a.x) * dz - (c.z - a.z) * dx) / l < c.r + 0.25; }; for (const c of colliders) if (!c.camOnly && (c.bottom ?? -1e9) < b.y + 1 && hid(c, c.top)) return true; for (const c of this.G0.platforms) if (c.base !== undefined && hid(c, c.top)) return true; return false; }
  scorch(q) { const y = groundAt(q.x, q.z, q.y + 2); if (y < -1e8 || this.dead) return; const m = this.flat(0xff7a2a, 0.5); m.visible = true; m.position.set(q.x, y + 0.1, q.z); m.scale.setScalar(1.5); this.pools.push({ m, t: 3.6 }); }
  blown(G, fx, fz) { if (this.sp === 'cliff' && this.spT < 1.1) { this.choke(G, 'It swallowed the wrong way!'); return; } if (!this.sunk) this.damage(1, this.pos, G, 1); }
  pound(p, r) { if (this.sp === 'mire' && this.sunk && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < r + 1.6) { this.sunk = this.noStomp = false; this.obj.visible = true; sfx('splash'); this.choke(this.G0, 'Got it!'); } }
  update(dt, G) {
    this.G0 = G; for (let i = this.pools.length - 1; i >= 0; i--) { const q = this.pools[i], m = q.m, pl = G.player; q.t -= dt; m.material.opacity = 0.5 * Math.min(1, q.t); if (Math.random() < dt * 16) spawn(v3.set(m.position.x + (Math.random() - 0.5) * 2, m.position.y + 0.1, m.position.z + (Math.random() - 0.5) * 2), { x: 0, y: 2.6, z: 0 }, { color: 0xff8a3a, life: 0.5, size: 0.5 }); if (pl.grounded && !G.peace && Math.hypot(pl.pos.x - m.position.x, pl.pos.z - m.position.z) < 1.3 && Math.abs(pl.pos.y - m.position.y) < 1) pl.hurt(m.position, G); if (q.t <= 0) { G.scene.remove(m); this.pools.splice(i, 1); } }
    if (this.dead) { if (this.ring.visible) this.ring.visible = false; return; }
    this.throwCd -= dt; super.update(dt, G); if (this.dead) return; const p = this.pos, pl = G.player;
    if (this.boom) { this.boom = false; this.ringR = 1.5; this.ring.visible = true; this.ring.position.set(p.x, p.y + 0.25, p.z); this.struck = false; sfx('land'); G.shake(0.5); burst(v3.set(p.x, p.y + 0.2, p.z), { n: 30, color: 0xffb060, speed: 8, life: 0.5, size: 0.5, flat: true }); G.hintOnce('chief-ring', 'Jump over the ring!', 4); }
    if (this.ring.visible) { this.ringR += RING_V * dt; const R = this.ringR, q = this.ring.position; this.ring.scale.setScalar(R); this.ring.material.opacity = 0.85 * (1 - R / RING_R); const d = Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z);
      if (!this.struck && !G.peace && Math.abs(d - R) < 0.7 && pl.pos.y - groundAt(pl.pos.x, pl.pos.z, pl.pos.y + 1) < 0.7 && Math.abs(pl.pos.y - q.y) < 3 && pl.iframes <= 0) { this.struck = true; pl.hurt(q, G); } if (R > RING_R) this.ring.visible = false; }
    if (this.awake && Math.hypot(pl.pos.x - this.home.x, pl.pos.z - this.home.z) > 46) { this.hp = this.maxHp; this.round = 0; this.mode = 'roam'; this.awake = false; this.tidy(); this.pos.copy(this.home); } // you left: it gets its breath back
  }
  pose(dt) { super.pose(dt); const t = this.spT; this.obj.visible = !(this.sunk && t > 0.5); if (this.sunk) this.obj.position.y -= Math.min(1, t / 0.5) * 3.4; if (this.sp === 'ash' || this.sp === 'cliff') { const k = Math.min(1, t); this.body.scale.multiplyScalar(t < 1 ? 1 + 0.35 * k : 1); this.crown.position.y = 1.35 + (t < 1 ? 0.3 * k : 0); } else this.crown.position.y = this.mode === 'tell' ? 1.05 : 1.35; }
}
// one of the two that are only pretending: a blow and it is smoke
class Shade2 extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hp = 1; this.reward = 0; this.fearless = this.fake = this.chief = this.fireproof = this.wetHurts = true; this.girth = 1.5; this.tall = 3.1; this.obj.scale.setScalar(2.1); this.body.material = gloomMat({ color: 0x2a1a44, emissive: 0x180f2e, rim: 0xc08aff }); const s = new Sculpt(); antlers(s); s.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })), this.obj, [0, 1.35, -0.05]); }
  blown(G) { this.die(G, false); }
  update(dt, G) { if (this.dead) return; this.timers(dt); const pl = G.player.pos; this.obj.rotation.y = Math.atan2(pl.x - this.pos.x, pl.z - this.pos.z); this.pose(dt); }
}

// Nab the gull: it stole somebody's gold and hops from perch to perch round Tidewell, always just ahead of you.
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
    if (!this.seen && d < 18) { this.seen = true; sfx('horn'); G.ui.banner('a thief!', 'Nab the gull', 'Whatever that is, it isn\'t his'); }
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

export class Missions {
  constructor(G) {
    this.G = G; const st = G.state; st.missions = st.missions || {}; const M = st.missions; M.seen = M.seen || {};
    this.extras = {}; this.chiefs = {}; this.chiefAt = {}; this.shards = {};
    for (const id of ISLES) {
      const isl = ISLANDS.find((i) => i.id === id), R = isl.R, r = rng(9000 + isl.seed * 31), m = MISSIONS[id];
      const ok = (p) => !G.dune?.pitAt(p.x, p.z) && !G.platforms.some((q) => q.solid && Math.hypot(p.x - q.x, p.z - q.z) < q.r + 1.2) && (!G.cinder || !G.cinder.cellsNear(p.x, p.z, 2.6).length) && (id !== 'tide' || p.y > isl.cy + TSEA.high + 0.6) && !isl.wet?.((p.x - isl.cx) / (isl.S || 1), (p.z - isl.cz) / (isl.S || 1)); // never on lava, below the high tide or in Yearwood's river
      const spot = (minR, maxR, up) => { for (let k = 0; k < 90; k++) { const a = r() * 6.283, d = R * (minR + r() * (maxR - minR)), p = P(id, Math.cos(a) * d, Math.sin(a) * d, up), q = surfaceAt(p.x, p.z); if (q && q.id === id && Math.abs(q.y + up - p.y) < 0.2 && ok(q)) return p; } return P(id, 0, 0, up); };
      for (let i = 0; i < 8; i++) spot(0.2, 0.82, i < 3 ? 2.5 : 1); for (let i = 0; i < 3; i++) spot(0.25, 0.75, 0); // where the old tokens and stones were
      this.chiefAt[id] = spot(0.3, 0.6, 0);
      if (id === 'main') this.chiefAt.main = P('main', 42.5, -11.25); // the Furnace wants room to swing
      for (const k of this.kinds(id)) this.shards[`${id}-${k}`] = { id: `${id}-${k}`, isle: id, k, name: m[k] };
      if (m.thief) for (let i = 0; i < 12; i++) r(); if (m.thief) this.perches = Array.from({ length: 9 }, (_, i) => spot(0.3 + (i % 3) * 0.17, 0.4 + (i % 3) * 0.17, 0.05)).sort((a, b) => Math.atan2(a.z - isl.cz, a.x - isl.cx) - Math.atan2(b.z - isl.cz, b.x - isl.cx));
    }
    this.gate = PIECES.length; this.v = new THREE.Vector3();
  }
  // a job from somewhere else (a villager's favour): named, listed on its isle's checklist, won with win(id, k, at)
  extra(id, k, name, open = () => true) { const q = this.shards[`${id}-${k}`] = { id: `${id}-${k}`, isle: id, k, name }; (this.extras[id] = this.extras[id] || []).push({ k, name, open }); return q; }
  kinds(id) { return MISSIONS[id].thief ? ['chief', 'thief'] : ['chief']; }
  gust(pl, f) { if (this.thief && this.G.level === 'tide' && this.open('tide')) this.thief.gust(pl, f); }
  found() { return foundOf(this.G.state); }
  count() { return piecesOf(this.G.state); } // pieces of the sun
  total() { return PIECES.length; }
  open(id) { return !!this.G.state[MISSIONS[id].flag] && !this.G.showpiece?.[id]?.busy; }
  done(id, k) { return !!this.G.state.solved[`m-${id}-${k}`]; }
  win(id, k, at) { // a job is done
    const G = this.G, key = `${id}-${k}`, q = this.shards[key]; if (G.state.solved['m-' + key]) return; G.state.solved['m-' + key] = 1; const n = k === 'chief' ? 60 : 30;
    sfx('chime'); burst(this.v.copy(at).setY(at.y + 1.2), { n: 50, color: 0xffd98a, speed: 6, life: 1, size: 0.45, up: 3 }); G.addMotes(n); G.ui.hint(`${q.name} &nbsp;&middot;&nbsp; done &nbsp;&middot;&nbsp; ${n} motes`, 5); G.cheer?.won(id, at); G.save();
  }
  rows(id) { // for the checklist
    const ex = (this.extras[id] || []).filter((e) => e.open()).map((e) => ({ k: e.k, t: e.name, n: this.done(id, e.k) ? 1 : 0, of: 1 }));
    if (!MISSIONS[id] || !this.open(id)) return ex;
    return this.kinds(id).map((k) => ({ k, t: MISSIONS[id][k], n: this.done(id, k) ? 1 : 0, of: 1 })).concat(ex);
  }
  get active() { const c = this.chiefs[this.G.level]; return c && !c.dead && c.awake ? c : null; }
  pound(p, r) { this.active?.pound(p, r); }
  update(dt) {
    const G = this.G, id = G.level, st = G.state;
    if (!MISSIONS[id] || !this.open(id)) return; const pl = G.player.pos;
    // the chief: made the first time you visit an awake isle, waits until you come close
    if (!this.done(id, 'chief') && !this.chiefs[id] && !G.cut) { /* not during the heart's waking, whose wave would take it */ const name = MISSIONS[id].chief.replace(/ (by|in|keeps).*/, ''), c = this.chiefs[id] = id === 'main' ? new Furnace(this.chiefAt[id], G.scene, id, name) : new Chief(this.chiefAt[id], G.scene, id, name); c.awake = false; G.gloomlings.push(c); c.onDie = () => this.win(id, 'chief', c.pos); }
    if (id === 'main' && this.done(id, 'chief') && !this.chiefs[id] && !G.cut) { const q = this.chiefs[id] = new Furnace(this.chiefAt[id], G.scene, id, 'The Furnace'); q.settle(); G.gloomlings.push(q); } /* fed, and it stays */
    const c = this.chiefs[id]; if (c && !c.dead && !c.awake && !G.celeb && Math.hypot(pl.x - c.pos.x, pl.z - c.pos.z) < 14) { c.awake = true; sfx('horn'); if (id === 'main') G.ui.call('Ember', 'Uh... that furnace just stood up.'); else G.ui.banner('it won\'t let go of this place', c.name, c.sub); } /* a big title would stand in front of the Furnace as it gets up */
    if (c && !c.awake) c.stun = 1; // it waits
    if (c && c.dead && !this.done(id, 'chief')) this.win(id, 'chief', c.pos);
    if (MISSIONS[id].thief && !this.done(id, 'thief')) { if (!this.thief) this.thief = new Thief(G, this.perches); if (this.thief.update(dt) === 'caught') { sfx('pop'); this.win(id, 'thief', this.thief.pos); } }
  }
}
