// Missions: once an isle's heart is awake, the isle offers three named missions in the same space, like the stars of a
// painting world. Each pays out a sun shard: a piece of the sun's lost light, the thing the sun's gate counts.
// Getting one is a moment: the game stops, the hero cheers, a fanfare plays (`G.celebrate` in main.js).
//   tokens  eight small things hidden around the isle, three of them up high (red coins)
//   chief   a big gloomling that stands its ground, fearless of light, and hits hard; a ground pound flips it
//   stones  three humming stones that only a ground pound breaks
// State keys: `missions` { tokens: { main: [0/1 x8] }, stones: { main: [0/1 x3] }, seen: { main: 1 } } and `shards` { 'main-chief': 1 } (taken),
// `solved['m-main-chief']` (the shard has appeared).
import * as THREE from 'three';
import { P, rng, surfaceAt, ISLANDS } from './world.js';
import { Gloomling } from './entities.js';
import { burst } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';

const ISLES = ['main', 'mist', 'gale', 'dusk'];
export const MISSIONS = {
  main: { tokens: 'Eight embers in high places', chief: 'The Ash Chief by the old mill', stones: 'Stamp on the humming stones', tok: 'ember', col: 0xff8a3a, flag: 'heart' },
  mist: { tokens: 'Eight pearls along the water', chief: 'The Mire Chief in the reeds', stones: 'Three stones sunk in the mud', tok: 'pearl', col: 0xe8f4ff, flag: 'heart2' },
  gale: { tokens: 'Eight feathers on the wind', chief: 'The Cliff Chief keeps watch', stones: 'Stones the wind cannot move', tok: 'feather', col: 0xbfefff, flag: 'heart4' },
  dusk: { tokens: 'Eight stars fallen on the moor', chief: 'The Dusk Chief in the deep dark', stones: 'Wake the sleeping stones', tok: 'star', col: 0xfff0a0, flag: 'heart5' },
};

// A gloomling twice the size that does not run from light and takes a real fight
class Chief extends Gloomling {
  constructor(pos, scene, isle, name) { super(pos, scene, isle); this.name = name; this.hp = this.maxHp = 10; this.speed = 3.4; this.reach = 2.6; this.reward = 20; this.fearless = true; this.obj.scale.setScalar(2.1); this.flipped = 0; this.thrown = false; this.chief = true; }
  blocks(heavy) { return this.flipped <= 0 && !heavy && Math.random() < 0.5; } // half of plain hits glance off until it is flipped
  landed() { if (this.thrown) { this.flipped = 3; this.stun = 3; this.thrown = false; sfx('land'); } }
}

export class Missions {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.missions = st.missions || {}; const M = st.missions; for (const k of ['tokens', 'chief', 'stones', 'seen']) M[k] = M[k] || {};
    this.tokens = {}; this.stones = {}; this.chiefs = {}; this.chiefAt = {}; this.shards = {};
    for (const id of ISLES) {
      const isl = ISLANDS.find((i) => i.id === id), R = isl.R, r = rng(9000 + isl.seed * 31), m = MISSIONS[id];
      const spot = (minR, maxR, up) => { for (let k = 0; k < 60; k++) { const a = r() * 6.283, d = R * (minR + r() * (maxR - minR)), p = P(id, Math.cos(a) * d, Math.sin(a) * d, up), q = surfaceAt(p.x, p.z); if (q && q.id === id && Math.abs(q.y + up - p.y) < 0.2) return p; } return P(id, 0, 0, up); };
      M.tokens[id] = M.tokens[id] || [0, 0, 0, 0, 0, 0, 0, 0]; M.stones[id] = M.stones[id] || [0, 0, 0];
      this.tokens[id] = M.tokens[id].map((got, i) => { const p = spot(0.2, 0.82, i < 3 ? 2.5 : 1); const o = this.token(m, p); o.visible = false; return { p, o, got: !!got }; });
      this.stones[id] = M.stones[id].map((b, i) => { const p = spot(0.25, 0.75, 0); const o = this.stone(m, p); return { p, o, broken: !!b }; });
      this.chiefAt[id] = spot(0.3, 0.6, 0);
      for (const k of ['tokens', 'chief', 'stones']) this.shards[`${id}-${k}`] = this.shard(id, k);
    }
    st.shards = st.shards || {};
    this.v = new THREE.Vector3();
  }
  token(m, p) { // a little thing in the isle's colour: an ember, a pearl, a feather, a star
    const g = new THREE.Group(), mat = new THREE.MeshBasicMaterial({ color: m.col });
    const geo = m.tok === 'feather' ? new THREE.ConeGeometry(0.14, 0.75, 6) : m.tok === 'star' ? new THREE.OctahedronGeometry(0.32) : m.tok === 'pearl' ? new THREE.SphereGeometry(0.27, 12, 8) : new THREE.TetrahedronGeometry(0.34);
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
    g.visible = false; this.G.scene.add(g); placeNew(g); return { id: `${id}-${k}`, isle: id, k, o: g, p: new THREE.Vector3(), shown: false };
  }
  showShard(sh, at, quiet) { sh.p.copy(at); sh.o.position.copy(at); sh.o.visible = true; sh.shown = true; if (!quiet) { sfx('wisp'); burst(at, { n: 60, color: 0xffd25a, speed: 7, life: 1.1, size: 0.55 }); } }
  count() { return Object.keys(this.G.state.shards || {}).length; }
  total() { return Object.keys(this.shards).length; }
  open(id) { return !!this.G.state[MISSIONS[id].flag]; }
  done(id, k) { return !!this.G.state.solved[`m-${id}-${k}`]; }
  restore() {
    const st = this.G.state;
    for (const id of ISLES) { for (const s of this.stones[id]) if (s.broken) this.breakStone(s, true); for (const k of ['tokens', 'chief', 'stones']) { const sh = this.shards[`${id}-${k}`]; if (st.solved[`m-${sh.id}`] && !st.shards[sh.id]) this.showShard(sh, P(id, 0, 0, 2.2), true); } }
  }
  win(id, k, at) { // a mission is done: its sun shard appears where it ended
    const G = this.G; if (G.state.solved[`m-${id}-${k}`]) return; G.state.solved[`m-${id}-${k}`] = 1;
    this.showShard(this.shards[`${id}-${k}`], this.v.copy(at).setY(at.y + 1.8)); G.ui.hint('A sun shard', 4); G.save();
  }
  rows(id) { // for the checklist
    if (!MISSIONS[id] || !this.open(id)) return [];
    const t = this.G.state.missions.tokens[id], s = this.G.state.missions.stones[id], m = MISSIONS[id];
    return [{ t: m.tokens, n: this.done(id, 'tokens') ? 8 : t.reduce((a, c) => a + c, 0), of: 8 }, { t: m.chief, n: this.done(id, 'chief') ? 1 : 0, of: 1 }, { t: m.stones, n: this.done(id, 'stones') ? 3 : s.reduce((a, c) => a + c, 0), of: 3 }];
  }
  get active() { const c = this.chiefs[this.G.level]; return c && !c.dead && c.awake ? c : null; }
  pound(p, r) { // a ground pound breaks a humming stone you land on or beside
    const id = this.G.level; if (!this.stones[id] || !this.open(id)) return;
    this.stones[id].forEach((s, i) => { if (!s.broken && Math.hypot(s.p.x - p.x, s.p.z - p.z) < r * 0.75 && Math.abs(p.y - s.p.y) < 2.2) {
      this.breakStone(s); this.G.state.missions.stones[id][i] = 1; const n = this.G.state.missions.stones[id].reduce((a, c) => a + c, 0);
      if (n === 3) this.win(id, 'stones', s.p); else this.G.ui.hint(`${MISSIONS[id].stones} &nbsp; ${n} / 3`, 4); this.G.save(); } });
  }
  breakStone(s, quiet) {
    s.broken = true; s.o.visible = false; const i = this.G.platforms.indexOf(s.o.userData.plat); if (i >= 0) this.G.platforms.splice(i, 1);
    if (!quiet) { sfx('terra'); sfx('chime'); this.G.shake(0.3); burst(this.v.copy(s.p).setY(s.p.y + 1), { n: 30, color: 0x9a96a0, speed: 6, life: 0.7, size: 0.5 }); }
  }
  update(dt) {
    const G = this.G, id = G.level, st = G.state;
    for (const k in this.shards) { const sh = this.shards[k]; if (!sh.shown || st.shards[k]) continue; sh.o.rotation.y += dt * 2.6; sh.o.position.y = sh.p.y + Math.sin(G.time * 2) * 0.25;
      const pl = G.player.pos; if (!G.cut && Math.hypot(pl.x - sh.o.position.x, pl.y + 1 - sh.o.position.y, pl.z - sh.o.position.z) < 1.8) { st.shards[k] = 1; sh.o.visible = false; G.save(); G.celebrate('Sun shard', MISSIONS[sh.isle][sh.k], `${this.count()} of ${this.total()}`); } }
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
    if (!this.done(id, 'chief') && !this.chiefs[id]) { const c = this.chiefs[id] = new Chief(this.chiefAt[id], G.scene, id, MISSIONS[id].chief.replace(/ (by|in|keeps).*/, '')); c.awake = false; G.gloomlings.push(c); c.onDie = () => this.win(id, 'chief', c.pos); }
    const c = this.chiefs[id]; if (c && !c.dead && !c.awake && !G.celeb && Math.hypot(pl.x - c.pos.x, pl.z - c.pos.z) < 14) { c.awake = true; sfx('horn'); G.ui.banner('a chief stands its ground', c.name, 'Throw it onto its back first'); }
    if (c && !c.awake) c.stun = 1; // it waits
    if (c && c.dead && !this.done(id, 'chief')) this.win(id, 'chief', c.pos);
  }
}
