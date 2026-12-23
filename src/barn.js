// The Bellwether Barn: Woolbright's dungeon, a timber tower of lofts on an islet east of the downs. Its lumbs are Woolbright's
// own (`Wool.addLumb`, folds through `Wool.fold`, hot air through `Wool.hots`, floors through `Wool.decks` and `causeway`), so
// they follow the same rules: they come to water, bolt from fire, float in hot air and are a springboard to land on.
//   The ground: Bell, the bellwether, in a stall behind a gorse gate. Burn the gate, then a puddle under the first loft's rim
//   draws her there, and a bounce off her back reaches the loft.
//   The first loft: two lumbs and a hearth under the second loft's rim. Light it (they bolt), then a puddle beside it walks them
//   into its hot air: they float up and the warm air spills them onto the second loft. Ride it up yourself.
//   The second loft: a fold across a plank. Gust them along the plank into it (or walk behind them: they keep a step away), and
//   the stair round the hay tower comes down. The top: the garrison, and a chest with the Ramshorn Gloves (wall kicks go higher).
// The top stands higher than a bounce off a loft lumb and every jump after it can reach, so the fold is the way up.
// State key `barn` ({ seen, gate, stair, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt, ramps } from './world.js';
import { Brazier } from './entities.js';
import { sfx } from './audio.js';
import { burst, glowSprite } from './fx.js';
import { rumble } from './input.js';

const F1 = 8, F2 = 19, TOP = 37, HOT_R = 3.0, SEGS = 9, HELIX_R = 4.2;
const v3 = new THREE.Vector3();

export class Barn extends Dungeon {
  constructor(G) {
    super(G, { key: 'barn', isle: 'wbarn', home: 'wool', level: 'wool', world: 'wool', short: 'Bellwether Barn', title: 'The Bellwether Barn', where: 'east of Woolbright', tagline: 'Where the flock goes, follow',
      mission: 'Reach the top of the Bellwether Barn', hint: 'The barn\'s lumbs keep the downs\' rules. And a lumb is a springboard: land on one.', stone: 0x9a8a76, prize: { name: 'The Ramshorn Gloves', desc: 'Wall kicks reach higher', color: 0xe8c070 } });
    const W = this.W = G.wool, C = this.C, y0 = this.y0, at = (x, z, y = 0) => new THREE.Vector3(C.x + x, y0 + y, C.z + z), gat = (x, z) => { const p = at(x, z); p.y = groundAt(p.x, p.z, y0 + 4); return p; };
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const woodM = this.woodM = L(0x7a5434), darkM = L(0x4a3424), hayM = this.hayM = L(0xd8b860), gorseM = L(0x4a6a2a), flowerM = new THREE.MeshLambertMaterial({ color: 0xf0d040, emissive: 0x4a3a00 });
    const col = (c) => { colliders.push(c); W.cols.push(c); return c; };
    // ----- the lofts: round timber floors on four posts -----
    const loft = (p, r) => { this.floor(p, p.y, r, 0xffe0a0); W.decks.push({ x: p.x, z: p.z, r: r - 0.25, top: p.y, hard: true }); const h = p.y - y0;
      for (let k = 0; k < 4; k++) { const a = k / 4 * 6.283 + 0.785, x = p.x + Math.cos(a) * (r - 1.2), z = p.z + Math.sin(a) * (r - 1.2), m = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.8, h, 0.8), woodM)); m.position.set(x, y0 + h / 2 - 0.6, z); m.castShadow = true;
        col({ x, z, r: 0.6, top: p.y - 1.2, bottom: y0 - 1 }); } };
    this.f1 = at(4, 2, F1); loft(this.f1, 6.5); this.f2 = at(0, -6, F2); loft(this.f2, 6);
    // ----- the ground: Bell's stall, its gorse gate facing the loft, and the flagstone under the loft's rim -----
    { const c = this.stallC = gat(-11, 10), R = 2.6, n = 13, gap = Math.atan2(this.f1.z - c.z, this.f1.x - c.x);
      for (let k = 0; k < n; k++) { const a = k / n * 6.283; if (Math.abs(Math.atan2(Math.sin(a - gap), Math.cos(a - gap))) < 0.7) continue; const x = c.x + Math.cos(a) * R, z = c.z + Math.sin(a) * R, y = groundAt(x, z, c.y + 3);
        const hm = this.lv(new THREE.Mesh(new THREE.BoxGeometry(1.3, 1.0, 0.18), woodM)); hm.position.set(x, y + 0.6, z); hm.rotation.y = -a + Math.PI / 2; col({ x, z, r: 0.6, top: y + 1.3, bottom: y - 1 }); }
      const gp = this.gateAt = c.clone().add(v3.set(Math.cos(gap) * R, 0, Math.sin(gap) * R)); gp.y = groundAt(gp.x, gp.z, c.y + 3); const g = this.gate = this.lv(new THREE.Group()); g.position.copy(gp);
      for (let j = 0; j < 6; j++) { const b = new THREE.Mesh(new THREE.IcosahedronGeometry(0.65 + (j % 3) * 0.08, 0), gorseM); b.position.set((j % 2 - 0.5) * 0.9, 0.5 + (j % 3) * 0.25, (Math.floor(j / 2) - 1) * 0.9); b.position.applyAxisAngle(v3.set(0, 1, 0), -gap); g.add(b); const fl = new THREE.Mesh(new THREE.SphereGeometry(0.1, 5, 4), flowerM); fl.position.copy(b.position).add(v3.set(0.3, 0.4, 0.2)); g.add(fl); }
      this.gateCol = col({ x: gp.x, z: gp.z, r: 1.6, top: gp.y + 1.6, bottom: gp.y - 1 });
      this.bell = W.addLumb('barn0', c.clone()); this.bellMark = glowSprite(0xffe0a0, 0.6, 0.9); this.bellMark.position.set(0, 2.1, 0); this.bell.mesh.add(this.bellMark); // Bell wears a bell
      const fs = this.flag = gat(-1.6, 2); const st = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.1, 0.12, 10), L(0xb0a898))); st.position.copy(fs).setY(fs.y + 0.05); }
    // ----- the first loft: two lumbs, and a hearth under the second loft's rim -----
    { const f = this.f1; for (const [x, z] of [[2.6, 2.4], [3.4, -0.8]]) W.addLumb('barn1', f.clone().add(v3.set(x, 0, z)));
      const hp = this.hearthAt = f.clone().add(v3.set(-2.2, 0, -3.6)); this.hearth = new Brazier('barnhearth', hp, G.scene); this.hearth.obj.userData.level = 'wool';
      W.hots.push({ b: this.hearth, top: F2 + y0 + 1.6, to: this.f2.clone(), lift: 13, r: HOT_R, hint: ['barn-hearth', 'Its hot air rises through the loft above. A lumb in it would float up, and so would you.'] }); }
    // ----- the second loft: a plank to the fold -----
    { const f = this.f2, w = new THREE.Vector3(-1, 0, -0.25).normalize(), pc = this.penC = f.clone().addScaledVector(w, 6 + 3.6 + 4.4); loft(pc, 4.8);
      const a = f.clone().addScaledVector(w, 5.5), b = pc.clone().addScaledVector(w, -4.3), len = a.distanceTo(b), mid = a.clone().lerp(b, 0.5); this.plankA = a; this.plankB = b;
      const m = this.lv(new THREE.Mesh(new THREE.BoxGeometry(3.4, 0.4, len), woodM)); m.position.copy(mid).setY(mid.y - 0.2); m.rotation.y = Math.atan2(w.x, w.z); m.castShadow = m.receiveShadow = true;
      for (let k = 0; k <= len; k += 1.1) { const q = a.clone().lerp(b, k / len); G.platforms.push({ x: q.x, z: q.z, r: 1.65, top: q.y, bottom: q.y - 0.4, solid: true }); }
      W.causeway.push({ a: a.clone().addScaledVector(w, -0.8), b: b.clone().addScaledVector(w, 0.8), w: 1.6 }); // a little into each loft, so no corner is left between them
      { const n = new THREE.Vector3(w.z, 0, -w.x); for (const sd of [-1, 1]) { // a low rail each side, so a gusted lumb cannot go over the edge
          const r = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.14, len), woodM)); r.position.copy(mid).addScaledVector(n, sd * 1.6).setY(mid.y + 0.75); r.rotation.y = m.rotation.y; r.castShadow = true;
          for (let k = 0; k <= len + 0.01; k += len / Math.max(1, Math.round(len / 2.2))) { const q = a.clone().lerp(b, k / len).addScaledVector(n, sd * 1.6); const po = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.8, 0.16), woodM)); po.position.copy(q).setY(q.y + 0.4); po.rotation.y = m.rotation.y; }
          for (let k = 0.4; k < len; k += 0.7) { const q = a.clone().lerp(b, k / len).addScaledVector(n, sd * 1.6); col({ x: q.x, z: q.z, r: 0.2, top: q.y + 1.3, bottom: q.y - 0.5 }); } } }
      this.fold = W.fold(-3, pc, 4.0, 2, Math.atan2(-w.z, -w.x), { onFull: () => this.lowerStair() }); }
    // ----- the hay tower and its stair (a helix of ramps that swings down when the fold is full), and the top -----
    { const f = this.f2, e = new THREE.Vector3(0.75, 0, -0.66).normalize(), Q = this.towerC = f.clone().addScaledVector(e, 6 + HELIX_R - 0.6); Q.y = y0;
      const th0 = Math.atan2(f.z - Q.z, f.x - Q.x), turn = 1.55 * 6.283, pt = (k) => { const a = th0 + turn * k / SEGS; return new THREE.Vector3(Q.x + Math.cos(a) * HELIX_R, F2 + y0 + (TOP - F2) * k / SEGS, Q.z + Math.sin(a) * HELIX_R); };
      const hh = TOP + 1 - 0; const tw = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(HELIX_R - 1.4, HELIX_R - 1.0, hh, 10), hayM)); tw.position.copy(Q).setY(y0 + hh / 2 - 0.6); tw.castShadow = true; tw.userData.look = 'straw'; col({ x: Q.x, z: Q.z, r: HELIX_R - 1.1, top: y0 + TOP - 0.5, bottom: y0 - 1 });
      for (let k = 1; k < 7; k++) { const band = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(HELIX_R - 1.32, HELIX_R - 1.32, 0.35, 10), darkM)); band.position.copy(Q).setY(y0 + k * hh / 7); }
      this.segs = []; for (let k = 0; k < SEGS; k++) { const A = pt(k), B = pt(k + 1), d = B.clone().sub(A), len = d.length(), mid = A.clone().lerp(B, 0.5), g = this.lv(new THREE.Group()); g.position.copy(mid);
        const board = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.3, len + 0.3), woodM); board.rotation.order = 'YXZ'; board.rotation.y = Math.atan2(d.x, d.z); board.rotation.x = -Math.asin(d.y / len); board.castShadow = true; g.add(board);
        this.segs.push({ A, B, g, ramp: { a: A, b: B, w: 1.2 }, k, t: 0, on: false }); g.visible = false; }
      const aE = th0 + turn, out = new THREE.Vector3(Math.cos(aE), 0, Math.sin(aE)), tc = Q.clone().addScaledVector(out, HELIX_R + 4.2); tc.y = y0 + TOP; this.topC = tc; this.floor(tc, tc.y, 5, 0xffe0a0); this.beam(tc, 0xe8c070);
      // a little roof on posts over the chest
      for (let k = 0; k < 4; k++) { const a = k / 4 * 6.283 + 0.785, x = tc.x + Math.cos(a) * 3.6, z = tc.z + Math.sin(a) * 3.6, p = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.5, 4, 0.5), woodM)); p.position.set(x, tc.y + 2, z); col({ x, z, r: 0.4, top: tc.y + 4, bottom: tc.y - 0.5 }); }
      const roof = this.lv(new THREE.Mesh(new THREE.ConeGeometry(4.6, 2.6, 4), L(0x8a3a2a))); roof.position.copy(tc).setY(tc.y + 5.3); roof.rotation.y = 0.785; roof.castShadow = true;
      this.makeChest(tc.clone().add(v3.set(0, 0, 0)), 0x6a4a2e, 0xe8c070); }
    // an open hay shed over the bales by the landing: red roof on posts, so the barn reads as a barn from the boat
    { const c = gat(11, 11), redM = L(0x9a3a2a), yaw = -0.5, W2 = 4.4, D2 = 3.4, EAVE = 4.2, RISE = 2.2, cy = Math.cos(yaw), sy = Math.sin(yaw), pt = (x, z) => new THREE.Vector3(c.x + x * cy + z * sy, c.y, c.z - x * sy + z * cy);
      for (const [x, z] of [[-W2, -D2], [0, -D2], [W2, -D2], [-W2, D2], [0, D2], [W2, D2]]) { const q = pt(x, z); q.y = groundAt(q.x, q.z, y0 + 4); const po = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.32, EAVE + 0.4, 0.32), woodM)); po.position.copy(q).setY(q.y + EAVE / 2 - 0.2); po.rotation.y = yaw; po.castShadow = true; col({ x: q.x, z: q.z, r: 0.3, top: q.y + EAVE, bottom: q.y - 1 }); }
      const sl = Math.hypot(D2 + 0.6, RISE); for (const sd of [-1, 1]) { const r = this.lv(new THREE.Mesh(new THREE.BoxGeometry(2 * W2 + 1.2, 0.22, sl), redM)), q = pt(0, sd * (D2 + 0.6) / 2); r.position.copy(q).setY(c.y + EAVE + RISE / 2); r.rotation.set(sd * Math.atan2(RISE, D2 + 0.6), yaw, 0, 'YXZ'); r.castShadow = r.receiveShadow = true; }
      for (const sx of [-1, 1]) { const g = new THREE.BufferGeometry(), A = pt(sx * W2, -D2 - 0.6), B = pt(sx * W2, D2 + 0.6), T = pt(sx * W2, 0); g.setAttribute('position', new THREE.Float32BufferAttribute([A.x, c.y + EAVE, A.z, B.x, c.y + EAVE, B.z, T.x, c.y + EAVE + RISE, T.z], 3)); g.computeVertexNormals(); const gm = this.lv(new THREE.Mesh(g, redM)); gm.material.side = THREE.DoubleSide; } }
    // hay bales round the foot (only to look at)
    for (const [x, z, a] of [[10, 12, 0.3], [12, 9.5, 1.2], [-4, 14, 2.0], [-15, -4, 0.7], [15, -6, 2.6]]) { const p = gat(x, z), b = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 0.9, 1.6, 10), hayM)); b.rotation.set(Math.PI / 2, a, 0); b.position.copy(p).setY(p.y + 0.9); b.castShadow = true; b.userData.look = 'straw'; col({ x: p.x, z: p.z, r: 1.0, top: p.y + 1.8, bottom: p.y - 1 }); }
  }
  restoreMore() { const S = this.S, W = this.W; if (S.gate) this.burnGate(true); if (S.stair) { this.lowerStair(true); const ls = W.lumbs.filter((l) => l.grp === 'barn1'); ls.forEach((l, k) => { l.pos.set(this.penC.x + (k ? 1.2 : -1.2), this.penC.y, this.penC.z); l.home = l.pos.clone(); }); } }
  burnGate(quiet) { const G = this.G; this.S.gate = 1; this.gate.visible = false; this.gateCol.top = -1e9; if (quiet) return; burst(this.gateAt.clone().setY(this.gateAt.y + 1), { n: 40, color: 0xffa040, speed: 5, life: 0.8, size: 0.5, up: 3 }); sfx("burn"); this.W.scare(this.gateAt, 6, 1.0); G.hintOnce('barn-gate', 'Bell is out. Call her to the flagstone under the loft with water, then land on her.', 8); G.save(); }
  lowerStair(quiet) { const G = this.G; if (!this.S.stair) { this.S.stair = 1; G.save(); } for (const s of this.segs) { s.on = true; if (quiet) s.t = 1; if (!ramps.includes(s.ramp)) ramps.push(s.ramp); }
    if (!quiet) { sfx('heart'); rumble(0.8, 0.6, 400); G.ui.banner('the Bellwether Barn', 'The stair comes down', 'Up round the hay tower'); burst(this.fold.c.clone().setY(this.fold.c.y + 1.5), { n: 60, color: 0xfff0c0, speed: 7, life: 1, size: 0.5, up: 3 }); } }
  fireAt(pos, r) { if (!this.here() || this.S.gate) return false; const g = this.gateAt; if (Math.hypot(pos.x - g.x, pos.z - g.z) < r + 1.5 && Math.abs(pos.y - g.y - 0.8) < 2.4) { this.burnGate(); return true; } return false; }
  targets(consider, wantFire) { if (!this.here()) return; const k = wantFire ? 'fire' : this.G.spells.kind, p = this.G.player.pos; if ((k === 'fire' || k === 'ember') && !this.S.gate && Math.hypot(p.x - this.gateAt.x, p.z - this.gateAt.z) < 13) consider(this.gateAt.clone().setY(this.gateAt.y + 0.8), 0.3); }
  tick(dt) { const G = this.G, p = G.player.pos;
    for (const l of this.W.lumbs) if (l.grp === 'barn1' && !l.float && l.pos.y < this.f1.y - 2 && (l.downT = (l.downT || 0) + dt) > 3) { l.downT = 0; this.W.lost(l); } // a loft lumb that fell goes home
    for (const s of this.segs) if (s.on && s.t < 1) { s.t = Math.min(1, s.t + dt * 1.4); const k = Math.max(0, Math.min(1, s.t * SEGS - s.k * 0.6)); s.g.visible = k > 0; s.g.scale.set(1, 1, Math.max(0.01, k)); if (k >= 1 && !s.thud) { s.thud = true; sfx('land', 0.6); } } else if (s.on) s.g.visible = true;
    if (!this.S.gate && Math.hypot(p.x - this.stallC.x, p.z - this.stallC.z) < 9) G.hintOnce('barn-stall', 'Bell, the bellwether, behind a gate of gorse. Gorse burns.', 7);
    if (this.S.gate && !this.S.stair && p.y > this.f2.y - 0.5 && Math.hypot(p.x - this.f2.x, p.z - this.f2.z) < 7) G.hintOnce('barn-plank', 'A fold across the plank. Two lumbs in it and something comes down. Gust them along, or walk behind them.', 8); }
}
