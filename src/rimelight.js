// The Rimelight: Glissmere's dungeon, an ice spire on an islet east of the mere, with two square floors of rink hung beside it.
// Its rinks, blocks, plates and studs are Glissmere's own (`GL.rinks.l0/l1/l2`, built by `Gliss`), so they keep the mere's rules:
// a gust shoves a block until something stops it, Terra raises a stud on the ice, Ember melts a block back to its home,
// a block that sinks plugs the water it sank in.
//   The ground: a row of warm springs crosses the rink. They never freeze, so the block cannot cross until one of them is
//   plugged: sink the block in one (it forms again at home), then shove it over the plug onto the plate by the lift.
//   While the plate is pressed the lift carries you to the first floor (`lift`: it works by itself from then on).
//   The first floor: the gangway to the second floor hangs over the middle of the rink's south edge, a double jump above a
//   block's top and out of reach from the floor. Rocks keep the block out of that corner of the rink; a stud stops it there.
//   The second floor: two plates. With a block on each, an ice stair grows round the spire to the top (`stair`).
//   The top: the garrison, the chest and the Skater's Blades (`G.blades`: sprint a moment and you skate faster still).
// Once you have stood on the second floor (`f2`) icicle steps hang from the gangway, so the way up stays open.
// State key `rlight` ({ seen, done, lift, f2, stair }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, ramps, GL } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn } from './fx.js';
import { rumble } from './input.js';

const LIFT_V = 3.4, STEPS = 12, STEP_R = 1.25, STAIR_R = 6.5, SPIRE_R = 2.4, TOP_R = 5.5, STEP_T = 0.18;
const v3 = new THREE.Vector3();

export class Rimelight extends Dungeon {
  constructor(G) {
    super(G, { key: 'rlight', isle: 'glight', home: 'gliss', level: 'gliss', world: 'gliss', short: 'Rimelight', title: 'The Rimelight', where: 'east of Glissmere', tagline: 'A spire of old ice',
      mission: 'Reach the lantern atop the Rimelight', hint: 'The Rimelight keeps the mere\'s rules: a gust shoves a block, Terra raises a stud, Ember melts a block home, and a block that sinks plugs the water.', stone: 0xbfd2e0,
      prize: { name: 'The Skater\'s Blades', desc: 'Sprint a moment and you skate faster still', color: 0xbfe4f6 } });
    const Gl = this.Gl = G.gliss, C = this.C, y0 = this.y0, lv = this.lv, R0 = Gl.rinks.l0, R1 = Gl.rinks.l1, R2 = Gl.rinks.l2;
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    const iceM = this.iceM = L(0xa6dcf4, { emissive: 0x143e52 }), snowM = L(0xeef2f8), deepM = L(0x6aa8cc, { emissive: 0x0a2a3a }), frostM = L(0xf2fbff, { emissive: 0x3a5464 });
    const w = this.w = (dx, dz, y = y0) => new THREE.Vector3(C.x + dx, y, C.z + dz);
    const box = (sx, sy, sz, m, p, ry = 0) => { const b = lv(new THREE.Mesh(new THREE.BoxGeometry(sx, sy, sz), m)); b.position.copy(p); b.rotation.y = ry; b.castShadow = b.receiveShadow = true; return b; };
    const F1 = this.F1 = R1.y, F2 = this.F2 = R2.y, TOP = this.TOPy = y0 + GL.light.TOP;
    this.decks = [];
    // a square floor: a world ramp with no rise (so a block's rink is ground, not a platform, and the mere's rules see it), a slab of packed snow
    const deck = (x0, x1, z0, z1, y, legs = true) => { const zc = (z0 + z1) / 2; ramps.push({ a: w(x0, zc, y), b: w(x1, zc, y), w: (z1 - z0) / 2 });
      box(x1 - x0, 1.0, z1 - z0, snowM, w((x0 + x1) / 2, zc, y - 0.5)); this.decks.push({ x0: C.x + x0, x1: C.x + x1, z0: C.z + z0, z1: C.z + z1, y });
      if (legs) for (const x of [x0 + 1.2, x1 - 1.2]) for (const z of [z0 + 1.2, z1 - 1.2]) { const h = y - 1 - y0, c = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.7, 1.0, h, 6), iceM)); c.position.copy(w(x, z, y0 + h / 2)); c.castShadow = true; colliders.push({ x: C.x + x, z: C.z + z, r: 1.0, top: y - 1.1 }); } };
    const inlay = (R) => { const wd = R.cols * GL.CS, ht = R.nr * GL.CS; box(wd, 0.03, ht, deepM, new THREE.Vector3(R.x0 + wd / 2, R.y, R.z0 + ht / 2)); };
    const lx = (R) => R.x0 - C.x, lz = (R) => R.z0 - C.z; // a rink's corner in the islet's own offsets
    inlay(R0);
    deck(lx(R1) - 3, lx(R1) + 24, lz(R1) - 3, lz(R1) + 24, F1); inlay(R1);
    deck(lx(R2) - 3, lx(R2) + 24, lz(R2) - 3, lz(R2) + 24, F2); inlay(R2);

    // ----- the spire, the top and the stair that grows round it -----
    const S = this.spireAt = w(-19, 0);
    { const g = lv(new THREE.Mesh(new THREE.CylinderGeometry(SPIRE_R, SPIRE_R + 0.8, TOP - y0, 8), iceM)); g.position.copy(S).setY(y0 + (TOP - y0) / 2 - 0.4); g.castShadow = true;
      for (let k = 0; k < 7; k++) { const a = k / 7 * 6.283, sp = lv(new THREE.Mesh(new THREE.ConeGeometry(0.7, 5 + (k % 3) * 2, 5), frostM)); sp.position.copy(S).add(v3.set(Math.cos(a) * (SPIRE_R + 0.9), 1.6 + (k % 3), Math.sin(a) * (SPIRE_R + 0.9))); sp.rotation.set(Math.sin(a) * 0.25, 0, -Math.cos(a) * 0.25); }
      colliders.push({ x: S.x, z: S.z, r: SPIRE_R + 0.3, top: TOP - 0.35 }); }
    const T = this.topAt = S.clone().setY(TOP); this.floor(T, TOP, TOP_R, 0xbfe4f6);
    for (let k = 0; k < 8; k++) { const a = k / 8 * 6.283 + 0.2, c = lv(new THREE.Mesh(new THREE.ConeGeometry(0.35, 2.2 + (k % 2), 5), frostM)); c.position.copy(T).add(v3.set(Math.cos(a) * (TOP_R - 0.4), 1.1, Math.sin(a) * (TOP_R - 0.4))); }
    for (let k = 0; k < 10; k++) { const a = k / 10 * 6.283, c = lv(new THREE.Mesh(new THREE.ConeGeometry(0.3, 1.4 + (k % 3) * 0.8, 5), iceM)); c.position.copy(T).add(v3.set(Math.cos(a) * (TOP_R - 0.6), -1.4 - (k % 3) * 0.4, Math.sin(a) * (TOP_R - 0.6))); c.rotation.x = Math.PI; } // icicles under the rim
    this.makeChest(T.clone(), 0x5a7a92, 0xbfe4f6); this.beam(T.clone().setY(TOP + 2), 0xbfe4f6);
    this.steps = [];
    for (let k = 0; k < STEPS; k++) { const a = 0.8 + k * 0.3, y = F2 + (k + 1) * (TOP - F2) / (STEPS + 0.5), p = S.clone().add(v3.set(Math.cos(a) * STAIR_R, 0, Math.sin(a) * STAIR_R)).setY(y);
      const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(STEP_R, STEP_R * 0.5, 0.6, 7), iceM)); m.position.copy(p).setY(y - 0.3); m.scale.setScalar(0.01); m.visible = false;
      const pf = { x: p.x, z: p.z, r: STEP_R, top: -1e9, bottom: -1e9, solid: false }; G.platforms.push(pf); this.steps.push({ p, y, m, pf, on: false }); }
    this.stairT = 0;

    // ----- the ground: steam over the warm springs; the lift by the plate up to the first floor -----
    this.springs = []; for (let i = 0; i < R0.cols; i++) for (let j = 0; j < R0.nr; j++) if (R0.base[j][i] === 'o') this.springs.push([i, j]);
    this.plate0 = Gl.plates.find((q) => q.R === R0);
    { const lp = this.liftAt = w(9, 0); this.lift = { x: lp.x, z: lp.z, r: 1.6, top: y0 + 0.3, bottom: y0 - 0.1, solid: true, vy: 0 }; G.platforms.push(this.lift);
      const g = this.liftM = lv(new THREE.Group()); g.position.copy(lp).setY(this.lift.top); const d = new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.3, 0.5, 10), iceM); d.position.y = -0.25; d.castShadow = d.receiveShadow = true; g.add(d);
      const rg = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.08, 4, 20), new THREE.MeshBasicMaterial({ color: 0xbfe4f6 })); rg.rotation.x = Math.PI / 2; rg.position.y = 0.04; g.add(rg);
      for (const e of [-1, 1]) { const post = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.2, F1 - y0 + 3, 6), iceM)); post.position.copy(lp).add(v3.set(e * 2.2, 0, 0)).setY(y0 + (F1 - y0 + 3) / 2); colliders.push({ x: lp.x + e * 2.2, z: lp.z, r: 0.25, top: F1 + 2.5 }); } }

    // ----- the first floor: the gangway out from the second floor, over the middle of the rink's south edge -----
    { const z0 = lz(R1) + 18, z1 = lz(R2) - 3; ramps.push({ a: w(0, z0, F2), b: w(0, z1, F2), w: 1.5 }); box(3, 0.6, z1 - z0, iceM, w(0, (z0 + z1) / 2, F2 - 0.3));
      for (const e of [-1, 1]) box(0.18, 0.7, z1 - z0, frostM, w(e * 1.45, (z0 + z1) / 2, F2 + 0.35)); // its rails
      for (let k = 0; k < 7; k++) { const c = lv(new THREE.Mesh(new THREE.ConeGeometry(0.22, 1 + (k % 3) * 0.7, 5), frostM)); c.position.copy(w(-1.2 + k * 0.4, z0 + 0.3 + (k % 2) * 0.5, F2 - 0.9 - (k % 3) * 0.35)); c.rotation.x = Math.PI; }
      this.gangTip = w(0, z0 + 1.2, F2); }
    this.icicles = [[3.2, -2.6, F1 + 2.3], [3.2, 0.4, F1 + 4.6]].map(([x, z, y]) => { const p = w(x, z, y), m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 0.2, 1.6, 6), frostM)); m.position.copy(p).setY(y - 0.8); m.visible = false;
      const pf = { x: p.x, z: p.z, r: 1.1, top: -1e9, bottom: -1e9, solid: false, y }; G.platforms.push(pf); return { m, pf }; });
    this.plates2 = Gl.plates.filter((q) => q.R === R2);
  }
  restoreMore() { const S = this.S; if (S.f2) this.showIcicles(); if (S.stair) this.stairT = 99; }
  showIcicles() { for (const c of this.icicles) { c.m.visible = true; c.pf.solid = true; c.pf.top = c.pf.y; c.pf.bottom = c.pf.y - 0.4; } }
  prize() {} // the Skater's Blades: Charms.apply reads state.rlight.done
  onDeck(p, dy = 1.5) { return this.decks.find((d) => p.x > d.x0 && p.x < d.x1 && p.z > d.z0 && p.z < d.z1 && Math.abs(p.y - d.y) < dy); }
  // Terra on a floor off the ice: the floors are too thin for a pillar (the ice itself takes a stud: Glissmere sees to that first)
  fizzle(p) { burst(v3.set(p.x, p.y + 0.3, p.z), { n: 10, color: 0xdff4ff, speed: 2, life: 0.4, size: 0.3 }); this.G.hintOnce('rlight-terra', 'The Rimelight\'s floors are too thin for a pillar. On the ice, Terra raises a stud.', 8); return true; }
  terraHere(p) { if (!this.here() || this.Gl.cellAt(p.x, p.z, p.y) || !this.onDeck(p)) return false; return this.fizzle(p); }
  terraAt(t) { if (!this.here() || this.Gl.cellAt(t.x, t.z, t.y) || !this.onDeck(t) || !this.onDeck(this.G.player.pos)) return false; return this.fizzle(t); }
  solidHit(pos) { if (!this.here()) return false; const d = this.onDeck(pos, 1.2); return !!d && pos.y < d.y + 0.2; }
  tick(dt) {
    const G = this.G, S = this.S, pl = G.player, p = pl.pos, Gl = this.Gl;
    // steam off the warm springs that are still open
    if (Math.random() < dt * 14) { const [i, j] = this.springs[(Math.random() * this.springs.length) | 0], R = Gl.rinks.l0; if (Gl.kind(R, i, j) === 'o') { const c = Gl.cellPos(R, i, j); spawn(v3.set(c.x + (Math.random() - 0.5) * 2.4, c.y + 0.2, c.z + (Math.random() - 0.5) * 2.4), { x: 0, y: 1.4, z: 0 }, { color: 0xeaf6ff, life: 1.4, size: 0.9 }); } }
    // the lift: up while the plate is pressed (or ever was) and you ride it; down a moment after you step off
    { const L = this.lift, on = pl.standingOn === L, go = S.lift || this.plate0?.pressed; this.offT = on ? 0 : (this.offT || 0) + dt;
      if (go && !S.lift && on) { S.lift = 1; G.save(); sfx('chime'); }
      const want = go && on ? this.F1 : (this.offT > 1.5 ? this.y0 + 0.3 : L.top), d = want - L.top, mv = Math.sign(d) * Math.min(Math.abs(d), LIFT_V * dt);
      L.top += mv; L.bottom = L.top - 0.4; L.vy = mv / Math.max(dt, 1e-4); this.liftM.position.y = L.top; }
    // the second floor: once you have stood there, icicle steps hang from the gangway
    if (!S.f2 && pl.grounded && this.onDeck(p, 0.6)?.y === this.F2) { S.f2 = 1; this.showIcicles(); G.save(); sfx('ice'); G.ui.banner('the Rimelight', 'The second floor', 'Icicles grow down from the gangway'); }
    // both plates of the second floor pressed: the stair grows round the spire
    if (!S.stair && this.plates2.length && this.plates2.every((q) => q.pressed)) { S.stair = 1; this.stairT = 0; G.save(); sfx('fanfare'); rumble(0.6, 0.5, 500); G.ui.banner('both plates held', 'The stair grows', 'Round the spire, to the top'); }
    if (S.stair) { this.stairT += dt; for (let k = 0; k < this.steps.length; k++) { const s = this.steps[k], due = this.stairT > k * STEP_T;
      if (due && !s.on) { s.on = true; s.m.visible = true; s.pf.solid = true; s.pf.top = s.y; s.pf.bottom = s.y - 0.4; if (this.stairT < 30) { sfx('ice'); burst(s.p, { n: 12, color: 0xe8f8ff, speed: 3, life: 0.5, size: 0.4 }); } }
      if (s.on && s.m.scale.x < 1) s.m.scale.setScalar(Math.min(1, s.m.scale.x + dt * 5)); } }
    // words for each floor
    const near = (q, r, dy = 4) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.liftAt, 18)) G.hintOnce('rlight-0', 'Warm springs: they never freeze. A block that sinks in one plugs it, and forms again at home. The plate by the lift wants a block.', 12);
    if (Math.abs(p.y - this.F1) < 1.5 && this.onDeck(p)) G.hintOnce('rlight-1', 'The gangway overhead is a double jump from a block\'s top. A stud stops a sliding block where no rock will.', 12);
    if (Math.abs(p.y - this.F2) < 1.5 && this.onDeck(p)) G.hintOnce('rlight-2', 'Two plates. A block on each, and the spire grows a stair. Ember melts a block back home if one sticks.', 12);
  }
}
