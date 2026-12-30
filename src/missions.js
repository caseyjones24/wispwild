// Jobs: what there is to do on an isle once it is awake, besides the story. A chief that stands its ground, a thief on Tidewell, and whatever
// other parts of the game add with `extra()`: a favour for somebody, a dungeon, a feat. None of them gives a piece of the sun: those come only
// from the big moment of a place (road.js). A job gives motes, and whatever the person who asked gives you.
// State keys: `solved['m-main-chief']`, `missions.seen`. (Tokens, humming stones and ring races are gone; their places are still rolled, so chiefs stand where they did.)
import * as THREE from 'three';
import { P, rng, surfaceAt, groundAt, ISLANDS, TSEA } from './world.js';
import { Gloomling } from './entities.js';
import { burst } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';
import { PIECES, piecesOf, foundOf } from './road.js';

export const MISSIONS = {
  main: { chief: 'The Ash Chief by the old mill', flag: 'heart' },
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
  pound() {}
  update(dt) {
    const G = this.G, id = G.level, st = G.state;
    if (!MISSIONS[id] || !this.open(id)) return; const pl = G.player.pos;
    // the chief: made the first time you visit an awake isle, waits until you come close
    if (!this.done(id, 'chief') && !this.chiefs[id] && !G.cut) { /* not during the heart's waking, whose wave would take it */ const c = this.chiefs[id] = new Chief(this.chiefAt[id], G.scene, id, MISSIONS[id].chief.replace(/ (by|in|keeps).*/, '')); c.awake = false; G.gloomlings.push(c); c.onDie = () => this.win(id, 'chief', c.pos); }
    const c = this.chiefs[id]; if (c && !c.dead && !c.awake && !G.celeb && Math.hypot(pl.x - c.pos.x, pl.z - c.pos.z) < 14) { c.awake = true; sfx('horn'); G.ui.banner('a chief stands its ground', c.name, 'Dodge its charge as it arrives'); }
    if (c && !c.awake) c.stun = 1; // it waits
    if (c && c.dead && !this.done(id, 'chief')) this.win(id, 'chief', c.pos);
    if (MISSIONS[id].thief && !this.done(id, 'thief')) { if (!this.thief) this.thief = new Thief(G, this.perches); if (this.thief.update(dt) === 'caught') { sfx('pop'); this.win(id, 'thief', this.thief.pos); } }
  }
}
