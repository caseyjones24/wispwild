// Trundlewick, the twenty-first world: an old quarry where little carts (trundles) still run on the lines. The rule is the rails.
//   A cart rolls along its rail under its own weight: down a grade it gathers speed, up one it slows and rolls back. A buffer
//   stops it (and a fast stop pitches its rider forward).
//   A gust shoves the cart in front of you along its line, or the one you ride the way you face; on a steep grade the wind
//   hardly moves it. A gust at a points lever throws the points: a cart running down through them takes the way the arrow
//   shows (one coming the other way goes through whatever they are set to).
//   A cart's kettle: Tide fills it, then Ember boils it, and the cart runs under steam (STEAM_T seconds, or to the end of the
//   line) and climbs any grade. Ember on a dry kettle only puffs. Steam runs away from you, or the way you face if you ride.
//   A Terra pillar on the line is a buffer. A pillar on the stump under the broken trestle props it up.
// East: fill and boil the cart at the foot of the incline and ride it up the mesa; the beacon is on top (the points at the top
//   can send it down the far side instead, onto the kicker: a fast enough run throws you onto the needle, the heart blossom).
// North: prop the trestle with Terra and ride the cart out to the islet. West: throw both points of the yard so the cart runs
//   onto the viaduct to the west islet. Steam brings you back from either islet. Three beacons ready the Rail Heart (`heart28`);
//   lighting the north beacon mends the trestle for good.
// State key `trun` ({ lamps, sw, mended, bram }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, TR, TRUN } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const GR = 16, FRIC = 0.35, STATIC = 0.08, STEAM_T = 22, STEAM_V = 9, STEAM_A = 12, PUSH = 7, VMAX = 22, KICK_UP = 14, KICK_H = 12, THROW_V = 12.5,
  RAIL_H = 0.35, FLOOR = 0.6, CART_R = 1.15, STEP = 1.0;
export const RAIL = { STEAM_T, PUSH, KICK_UP, GR, RAIL_H, FLOOR, CART_R };
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), q4 = new THREE.Quaternion(), m4 = new THREE.Matrix4(), sc3 = new THREE.Vector3(), up3 = new THREE.Vector3(0, 1, 0);

export class Trun {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.trun = st.trun || {}; const S = st.trun; S.lamps = S.lamps || [0, 0, 0]; S.sw = S.sw || [0, 0, 0];
    this.t = 0; this.lamps = []; this.rails = {}; this.carts = []; this.levers = []; this.piers = [];
    const isl = this.isl = ISLANDS.find((i) => i.id === 'trun'), Sc = isl.S, NI = ISLANDS.find((i) => i.id === 'trunN'), WI = ISLANDS.find((i) => i.id === 'trunW');
    const lv = this.lv = (o) => { o.userData.level = 'trun'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.woodM = L(0x6a4a32); this.darkM = L(0x3a3430); this.ironM = L(0x5a5a62); this.steelM = L(0x9a9aa4); this.rustM = L(0x9a5a3a); this.brassM = L(0xc8a050); this.stoneM = L(0x9a9088);
    this.waterM = new THREE.MeshLambertMaterial({ color: 0x5aa8e0, emissive: 0x123a5a }); this.fireM = new THREE.MeshBasicMaterial({ color: 0xffa040 });
    const gy = (x, z) => groundAt(x, z, TRUN.y + 30);
    const Lp = (lx, lz, y) => new THREE.Vector3(isl.cx + lx * Sc, y === undefined ? NaN : TRUN.y + y, isl.cz + lz * Sc); // a point in design coordinates; no y: on the ground
    const Wp = (dx, dz, y) => new THREE.Vector3(TRUN.x + dx, y === undefined ? NaN : TRUN.y + y, TRUN.z + dz);      // a point at a world offset
    // where the island ends along a line out from a point (the trestle and the viaduct start there)
    const edge = (from, dx, dz) => { let last = from.clone(); for (let k = 0; k < 200; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5; if (gy(x, z) === -Infinity || gy(x, z) < TRUN.y - 3) break; last = new THREE.Vector3(x, gy(x, z), z); } return last; };
    this.gy = gy;
    // ----- the lines -----
    const rail = (id, ctrl) => this.mkRail(id, ctrl);
    // East: the station at the foot, the incline up the mesa, the points on top; T to the beacon, K down the far side to the kicker
    const E = rail('E', [Lp(-4, 15.6), Lp(0, 13.2), Lp(3, 11.5), Lp(17.5, 2.6, 12.2), Lp(20.5, 1.0, 12.2)]);
    const T = rail('T', [Lp(20.5, 1.0, 12.2), Lp(22.5, -0.6, 12.2), Lp(24.5, -2.6, 12.2)]);
    const K = rail('K', [Lp(20.5, 1.0, 12.2), Lp(23.2, 2.4, 12.2), Lp(25.6, 4.2, 12.2), Lp(27.0, 6.2, 12.2), Lp(27.6, 9.4, 8.2), Lp(28.0, 13.2, 3.9), Lp(28.2, 15.6, 3.9), Lp(28.4, 18.2, 5.6)]);
    E.b = { sw: 2, opts: [{ rail: T, end: 'a' }, { rail: K, end: 'a' }] }; T.a = { rail: E, end: 'b' }; K.a = { rail: E, end: 'b' }; K.b = 'kick';
    // North: from a buffer on the plain to the edge, then the trestle down to the islet
    const nA = Lp(0, -31), nE = edge(Lp(0, -36), 0, -1), nIs = new THREE.Vector3(NI.cx, NI.cy + 0.2 + RAIL_H, NI.cz + 4); this.nEdge = nE;
    const N = rail('N', [nA, Lp(0, -36), new THREE.Vector3(nE.x, NaN, nE.z + 1.5), new THREE.Vector3(nE.x, nE.y + RAIL_H + 0.4, nE.z - 2), nIs]);
    // the broken span: the first one past the edge
    { const s0 = this.sAt(N, nE.z - 1), s1 = s0 + 8; this.gap = { s0, s1, mid: (s0 + s1) / 2 }; const m = this.at(N, this.gap.mid, new THREE.Vector3());
      this.stump = new THREE.Vector3(m.x, m.y - 0.25 - 4.7, m.z); this.gapY = m.y; }
    // West: the yard. The trunk runs down from the depot to points S0: A to the shed, B on to points S1: C to the siding, D to the edge and the viaduct
    const tr = rail('Y', [Lp(-6, -12), Lp(-10, -11), Lp(-17, -8.4)]);
    const A = rail('A', [Lp(-17, -8.4), Lp(-21, -4), Lp(-25, 3), Lp(-27, 8.5)]);
    const B = rail('B', [Lp(-17, -8.4), Lp(-22, -7.6), Lp(-28.5, -7)]);
    const C = rail('C', [Lp(-28.5, -7), Lp(-31.5, -10.5), Lp(-34.5, -17)]);
    const wE = edge(Lp(-34, -7), -1, 0), wIs = new THREE.Vector3(WI.cx + 4, WI.cy + 0.2 + RAIL_H, WI.cz); this.wEdge = wE;
    const D = rail('D', [Lp(-28.5, -7), Lp(-33, -7.2), new THREE.Vector3(wE.x + 1.5, NaN, wE.z), new THREE.Vector3(wE.x - 2, wE.y + RAIL_H + 0.3, wE.z), wIs]);
    tr.b = { sw: 0, opts: [{ rail: A, end: 'a' }, { rail: B, end: 'a' }] }; A.a = { rail: tr, end: 'b' }; B.a = { rail: tr, end: 'b' };
    B.b = { sw: 1, opts: [{ rail: C, end: 'a' }, { rail: D, end: 'a' }] }; C.a = { rail: B, end: 'b' }; D.a = { rail: B, end: 'b' };
    this.trestle = N; this.yard = { tr, A, B, C, D }; this.inc = { E, T, K };
    this.drawRails(Object.values(this.rails));
    for (const [r, end] of [[E, 'a'], [T, 'b'], [N, 'a'], [N, 'b'], [tr, 'a'], [A, 'b'], [C, 'b'], [D, 'b'], [K, 'b']]) this.buffer(r, end); // buffers at the ends of the lines (and the kicker's lip)
    // ----- points levers: a gust throws them; an arrow over the points shows the way -----
    this.lever(0, tr, -1); this.lever(1, B, 1); this.lever(2, E, -1);
    // ----- the carts -----
    this.cartGeo = { tub: new THREE.BoxGeometry(1.7, 0.16, 2.3), side: new THREE.BoxGeometry(0.12, 0.6, 2.3), end: new THREE.BoxGeometry(1.7, 0.6, 0.12), wheel: new THREE.CylinderGeometry(0.32, 0.32, 0.16, 10), kettle: new THREE.CylinderGeometry(0.34, 0.38, 0.8, 10), chim: new THREE.CylinderGeometry(0.1, 0.14, 0.6, 6) };
    this.cart('E', E, 1.6); this.cart('N', N, 1.6); this.cart('W', tr, 1.4); this.cart('bram', C, C.len - 1.4, { parcels: true });
    // ----- beacons: ember lights them -----
    const beacon = (i, p) => { p.y = gy(p.x, p.z); const b = new Brazier('trun' + i, p, s); b.obj.userData.level = 'trun'; this.lamps[i] = { i, pos: p, lamp: b }; };
    beacon(0, Lp(24.5, -5.6)); beacon(1, new THREE.Vector3(NI.cx + 4, 0, NI.cz - 2)); beacon(2, new THREE.Vector3(WI.cx - 2, 0, WI.cz + 4));
    // ----- the mesa's cliff cannot be climbed (a ring of posts, below the top so the incline passes over it) -----
    { const M = TR.mesa, c = Lp(M.x, M.z), R = (M.r + 0.75) * Sc, n = Math.ceil(R * 6.283 / 1.2); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.cos(a) * R, z: c.z + Math.sin(a) * R, r: 0.8, top: TRUN.y + M.h - 0.5, camOnly: false }); } }
    // ----- the needle past the kicker: the heart blossom on top -----
    { const lip = this.at(K, K.len, new THREE.Vector3()), t = this.tan(K, K.len, new THREE.Vector3()); t.y = 0; t.normalize(); const c = lip.clone().addScaledVector(t, 11.5); const top = lip.y + 1.0, base = gy(c.x, c.z); this.needle = c.setY(top);
      const h = top - (base === -Infinity ? top - 8 : base) + 1; const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.7, 2.3, h, 8), this.rustM)); col.position.set(c.x, top - h / 2, c.z); col.castShadow = true;
      G.platforms.push({ x: c.x, z: c.z, r: 1.8, top, bottom: top - 0.45, solid: true }); colliders.push({ x: c.x, z: c.z, r: 2.2, top: top - 0.6 });
      const Q = G.quests; Q.blossoms['trun-needle'] = new Blossom('trun-needle', 'trun', c.clone().setY(top + 1.1), s); Q.blossoms['trun-needle'].show(true); Q.all = Object.values(Q.blossoms); }
    // ----- the depot: a platform shed and a water tower (to look at); scatter -----
    { const c = Lp(-2, -18); c.y = gy(c.x, c.z); const g = lv(new THREE.Group()); g.position.copy(c); const roofM = L(0x8a4a32);
      for (const [x, z] of [[-3, -2], [3, -2], [-3, 2], [3, 2]]) { const p = new THREE.Mesh(new THREE.BoxGeometry(0.3, 3.2, 0.3), this.woodM); p.position.set(x, 1.6, z); g.add(p); colliders.push({ x: c.x + x, z: c.z + z, r: 0.3, top: c.y + 3.2 }); }
      const rf = new THREE.Mesh(new THREE.BoxGeometry(7.4, 0.25, 5.2), roofM); rf.position.y = 3.3; rf.rotation.z = 0.08; g.add(rf);
      const tw = Lp(4, -20); tw.y = gy(tw.x, tw.z); const tg = lv(new THREE.Group()); tg.position.copy(tw); for (const [x, z] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) { const p = new THREE.Mesh(new THREE.BoxGeometry(0.25, 4, 0.25), this.woodM); p.position.set(x, 2, z); tg.add(p); }
      const tank = new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.6, 2.2, 10), this.woodM); tank.position.y = 5.1; tg.add(tank); const cap = new THREE.Mesh(new THREE.ConeGeometry(1.8, 1, 10), roofM); cap.position.y = 6.7; tg.add(cap); colliders.push({ x: tw.x, z: tw.z, r: 1.6, top: tw.y + 7 });
      const R = mulberry(2213); for (let k = 0; k < 34; k++) { const a = R() * 6.283, d = (10 + R() * 30) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = gy(p.x, p.z); if (p.y === -Infinity) continue;
        if (this.nearLine(p, 4) || Math.hypot(p.x - Lp(TR.mesa.x, TR.mesa.z).x, p.z - Lp(TR.mesa.x, TR.mesa.z).z) < (TR.mesa.r + 3) * Sc || Math.hypot(p.x - isl.cx, p.z - (isl.cz + 38 * Sc)) < 10 || Math.hypot(p.x - Lp(TR.guard.x, TR.guard.z).x, p.z - Lp(TR.guard.x, TR.guard.z).z) < (TR.loopR + 3) * Sc) continue;
        const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(0.5 + R() * 0.9, 0), k % 3 ? this.stoneM : this.rustM)); m.position.copy(p).setY(p.y + 0.15); m.scale.y = 0.7; m.rotation.y = R() * 6; } }
    // ----- the heart, foes -----
    this.heart = new Heart(Lp(TR.heart.x, TR.heart.z).setY(gy(Lp(TR.heart.x, TR.heart.z).x, Lp(TR.heart.x, TR.heart.z).z)), s, 1); this.heart.mat.color.setHex(0xffc080);
    const foes = [[-14, 4, 0], [10, -14, 0], [-30, -16, 1], [12, 24, 0], [-2, -26, 1], [30, 24, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('trun', x, z, 3), s, 'trun') : new Gloomling(P('trun', x, z), s, 'trun'); g.obj.userData.level = 'trun'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
  }
  mkRail(id, ctrl) { const pts = [], gy = this.gy; // resample every STEP, ground points follow the ground, then smooth
    for (let i = 0; i < ctrl.length - 1; i++) { const a = ctrl[i], b = ctrl[i + 1], d = Math.hypot(b.x - a.x, b.z - a.z), n = Math.max(1, Math.ceil(d / STEP));
      for (let k = 0; k < n; k++) { const t = k / n, x = a.x + (b.x - a.x) * t, z = a.z + (b.z - a.z) * t; let y;
        if (isNaN(a.y) && isNaN(b.y)) y = gy(x, z) + RAIL_H; else { const ya = isNaN(a.y) ? gy(a.x, a.z) + RAIL_H : a.y, yb = isNaN(b.y) ? gy(b.x, b.z) + RAIL_H : b.y; y = ya + (yb - ya) * t; }
        pts.push(new THREE.Vector3(x, y, z)); } }
    { const b = ctrl[ctrl.length - 1]; pts.push(new THREE.Vector3(b.x, isNaN(b.y) ? gy(b.x, b.z) + RAIL_H : b.y, b.z)); }
    for (let pass = 0; pass < 4; pass++) { const c = pts.map((p) => p.clone()); for (let i = 1; i < pts.length - 1; i++) pts[i].set((c[i - 1].x + 2 * c[i].x + c[i + 1].x) / 4, (c[i - 1].y + 2 * c[i].y + c[i + 1].y) / 4, (c[i - 1].z + 2 * c[i].z + c[i + 1].z) / 4); }
    const cum = [0]; for (let i = 1; i < pts.length; i++) cum.push(cum[i - 1] + pts[i].distanceTo(pts[i - 1]));
    const r = { id, pts, cum, len: cum[cum.length - 1], a: null, b: null }; this.rails[id] = r; return r; }
  // sleepers, rails, posts under raised track, piers on floating rocks over the void (the trestle's broken span hangs apart)
  drawRails(list, o = {}) { const G = this.G, lv = this.lv, gy = this.gy, N = this.trestle; { const sl = [], rl = [], po = [], rk = [], span = [];
      for (const r of list) { const pts = r.pts;
        for (let i = 0; i < pts.length - 1; i++) { const a = pts[i], b = pts[i + 1], mid = v3.copy(a).add(b).multiplyScalar(0.5), d = v4.copy(b).sub(a), len = d.length(); if (len < 1e-4) continue;
          const yaw = Math.atan2(d.x, d.z), pitch = -Math.asin(d.y / len), sMid = (r.cum[i] + r.cum[i + 1]) / 2, inGap = r === N && !!this.gap && sMid > this.gap.s0 && sMid < this.gap.s1;
          const qq = new THREE.Quaternion().setFromEuler(new THREE.Euler(pitch, yaw, 0, 'YXZ')), side = new THREE.Vector3(1, 0, 0).applyQuaternion(qq);
          const list = inGap ? span : null;
          for (const e of [-0.62, 0.62]) { const p = mid.clone().addScaledVector(side, e); p.y += 0.07; const m = new THREE.Matrix4().compose(p, qq, new THREE.Vector3(1, 1, len + 0.02)); (list || rl).push(list ? { k: 'r', m } : m); }
          { const p = mid.clone(); p.y -= 0.12; const m = new THREE.Matrix4().compose(p, qq, new THREE.Vector3(1, 1, 1)); (list || sl).push(list ? { k: 's', m } : m); }
          // posts under raised track (every 4 along), or a pier to a floating rock where there is no ground
          if (i % 4 === 0 && !inGap && !o.noPosts) { const g = gy(mid.x, mid.z), base = g === -Infinity || g < mid.y - 14 ? null : g;
            if (base !== null && mid.y - base > 0.9) for (const e of [-0.8, 0.8]) { const p = mid.clone().addScaledVector(side, e), h = mid.y - 0.2 - base; po.push(new THREE.Matrix4().compose(v3.set(p.x, base + h / 2, p.z), q4.identity(), sc3.set(1, h, 1))); }
            else if (base === null && i % 8 === 0 && !(r === N && Math.abs(sMid - this.gap.mid) <= 6)) { const h = 5; po.push(new THREE.Matrix4().compose(v3.set(mid.x, mid.y - 0.2 - h / 2, mid.z), q4.identity(), sc3.set(1.3, h, 1.3)));
              rk.push(new THREE.Matrix4().compose(v3.set(mid.x, mid.y - 0.2 - h - 0.8, mid.z), q4.setFromEuler(new THREE.Euler(i, i * 0.7, 0)), sc3.set(1.6, 1.2, 1.6))); } } } }
      const inst = (geo, mat, ms) => { const m = lv(new THREE.InstancedMesh(geo, mat, Math.max(1, ms.length))); ms.forEach((x, i) => m.setMatrixAt(i, x)); m.count = ms.length; m.frustumCulled = false; m.castShadow = true; m.receiveShadow = true; return m; };
      inst(new THREE.BoxGeometry(2.0, 0.16, 0.5), this.woodM, sl); inst(new THREE.BoxGeometry(0.13, 0.14, 1), this.steelM, rl); inst(new THREE.BoxGeometry(0.3, 1, 0.3), this.woodM, po); inst(new THREE.DodecahedronGeometry(1, 0), this.stoneM, rk);
      if (!span.length) return; // the broken span hangs from its near end; a pier stone under its middle (the stump) and its post fallen
      const p0 = this.at(N, this.gap.s0, new THREE.Vector3()), t0 = this.tan(N, this.gap.s0, new THREE.Vector3());
      const g = this.spanG = lv(new THREE.Group()); g.position.copy(p0); g.rotation.order = 'YXZ'; g.rotation.y = Math.atan2(t0.x, t0.z); this.spanPitch = -Math.asin(t0.y); g.rotation.x = this.spanPitch;
      const inv = new THREE.Matrix4().compose(p0, new THREE.Quaternion().setFromEuler(new THREE.Euler(this.spanPitch, g.rotation.y, 0, 'YXZ')), new THREE.Vector3(1, 1, 1)).invert();
      const sg = new THREE.BoxGeometry(2.0, 0.16, 0.5), rg = new THREE.BoxGeometry(0.13, 0.14, 1);
      for (const e of span) { const m = new THREE.Mesh(e.k === 's' ? sg : rg, e.k === 's' ? this.woodM : this.steelM); e.m.decompose(m.position, m.quaternion, m.scale); m.applyMatrix4(inv); g.add(m); }
      const st = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1.6, 0), this.stoneM)); st.position.copy(this.stump).setY(this.stump.y - 1.1); st.scale.set(1.3, 0.9, 1.3);
      this.stumpPf = { x: this.stump.x, z: this.stump.z, r: 1.5, top: this.stump.y, bottom: this.stump.y - 0.45, solid: true }; G.platforms.push(this.stumpPf);
      this.pier = lv(new THREE.Mesh(new THREE.BoxGeometry(1.4, 4.7, 1.4), this.stoneM)); this.pier.position.copy(this.stump).setY(this.stump.y + 2.35); this.pier.visible = false; } } // the mended pier
  buffer(r, end) { const s = end === 'a' ? 0 : r.len, p = this.at(r, s, new THREE.Vector3()), t = this.tan(r, s, new THREE.Vector3()).multiplyScalar(end === 'a' ? -1 : 1), cn = r[end];
    const g = this.lv(new THREE.Group()); g.position.copy(p); g.rotation.y = Math.atan2(t.x, t.z); if (cn === 'kick' || cn?.kick) { const lip = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.3, 1.6), this.woodM); lip.position.set(0, 0.2, 0.4); lip.rotation.x = -0.5; g.add(lip); return g; }
    const beam = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.4, 0.4), this.rustM); beam.position.set(0, 0.8, 0.6); g.add(beam); for (const e of [-0.8, 0.8]) { const ps = new THREE.Mesh(new THREE.BoxGeometry(0.3, 1.2, 0.3), this.woodM); ps.position.set(e, 0.45, 0.7); g.add(ps); } return g; }
  lever(i, r, side, fy) { const lv = this.lv, gy = (x, z) => fy ?? this.gy(x, z); const p = this.at(r, r.len, new THREE.Vector3()), t = this.tan(r, r.len, new THREE.Vector3()), n = new THREE.Vector3(-t.z, 0, t.x).multiplyScalar(side);
    const at = p.clone().addScaledVector(n, 2.6).addScaledVector(t, -1.5); at.y = gy(at.x, at.z); if (at.y === -Infinity) at.y = p.y; const g = lv(new THREE.Group()); g.position.copy(at);
    const box = new THREE.Mesh(new THREE.BoxGeometry(0.7, 0.6, 0.5), this.ironM); box.position.y = 0.3; g.add(box); const arm = new THREE.Group(); arm.position.y = 0.6; g.add(arm); g.rotation.y = Math.atan2(t.x, t.z);
    const rod = new THREE.Mesh(new THREE.BoxGeometry(0.12, 1.4, 0.12), this.rustM); rod.position.y = 0.7; arm.add(rod); const knob = new THREE.Mesh(new THREE.SphereGeometry(0.16, 6, 5), this.brassM); knob.position.y = 1.4; arm.add(knob);
    const mast = lv(new THREE.Group()); const mp = p.clone().addScaledVector(t, 1.2).addScaledVector(n, 1.4); mast.position.copy(mp).setY(Math.max(p.y, gy(mp.x, mp.z) === -Infinity ? p.y : gy(mp.x, mp.z)));
    const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, 3.2, 5), this.ironM); pole.position.y = 1.6; mast.add(pole);
    const arrow = new THREE.Group(); arrow.position.y = 3.3; mast.add(arrow); const am = new THREE.MeshBasicMaterial({ color: 0xffd060 }); const sh = new THREE.Mesh(new THREE.BoxGeometry(0.22, 0.22, 1.2), am); arrow.add(sh); const hd = new THREE.Mesh(new THREE.ConeGeometry(0.4, 0.7, 4), am); hd.rotation.x = Math.PI / 2; hd.position.z = 0.9; arrow.add(hd);
    const dirs = r.b.opts.map((o) => { const a = this.at(o.rail, 0, new THREE.Vector3()), b = this.at(o.rail, Math.min(o.rail.len, 7), new THREE.Vector3()); return Math.atan2(b.x - a.x, b.z - a.z); });
    const L2 = { i, pos: at, arm, arrow, dirs, r }; this.levers[i] = L2; return L2; }
  // ----- rail geometry -----
  idx(r, s) { const c = r.cum; let lo = 0, hi = c.length - 1; if (s <= 0) return 0; if (s >= r.len) return c.length - 2; while (hi - lo > 1) { const m = (lo + hi) >> 1; if (c[m] <= s) lo = m; else hi = m; } return lo; }
  at(r, s, out) { const i = this.idx(r, s), a = r.pts[i], b = r.pts[i + 1], t = Math.max(0, Math.min(1, (s - r.cum[i]) / Math.max(1e-6, r.cum[i + 1] - r.cum[i]))); return out.copy(a).lerp(b, t); }
  tan(r, s, out) { const i = this.idx(r, s); return out.copy(r.pts[i + 1]).sub(r.pts[i]).normalize(); }
  sAt(r, z) { let best = 0, bd = 1e9; for (let i = 0; i < r.pts.length; i++) { const d = Math.abs(r.pts[i].z - z); if (d < bd) { bd = d; best = r.cum[i]; } } return best; }
  nearLine(p, d) { for (const r of Object.values(this.rails)) for (let i = 0; i < r.pts.length; i += 2) if (Math.hypot(r.pts[i].x - p.x, r.pts[i].z - p.z) < d) return true; return false; }
  // ----- carts -----
  cart(key, r, s, o = {}) { const G = this.G, g = this.lv(new THREE.Group()), C = this.cartGeo, body = new THREE.Group(); g.add(body);
    const tub = new THREE.Mesh(C.tub, this.rustM); tub.position.y = 0.55; body.add(tub); for (const e of [-0.83, 0.83]) { const m = new THREE.Mesh(C.side, this.rustM); m.position.set(e, 0.85, 0); body.add(m); } for (const e of [-1.12, 1.12]) { const m = new THREE.Mesh(C.end, this.rustM); m.position.set(0, 0.85, e); body.add(m); }
    const wheels = []; for (const [x, z] of [[-0.9, -0.7], [0.9, -0.7], [-0.9, 0.7], [0.9, 0.7]]) { const w = new THREE.Mesh(C.wheel, this.darkM); w.rotation.z = Math.PI / 2; w.position.set(x, 0.32, z); body.add(w); wheels.push(w); }
    const kettle = new THREE.Mesh(C.kettle, this.brassM); kettle.position.set(0, 1.05, 0.72); body.add(kettle); const chim = new THREE.Mesh(C.chim, this.darkM); chim.position.set(0, 1.7, 0.72); body.add(chim);
    const fire = new THREE.Mesh(new THREE.BoxGeometry(0.4, 0.22, 0.12), this.fireM); fire.position.set(0, 0.85, 1.12); fire.visible = false; body.add(fire); const glow = glowSprite(0xffa040, 2.2, 0.8); glow.position.set(0, 1, 1.2); glow.visible = false; body.add(glow);
    const water = new THREE.Mesh(new THREE.CircleGeometry(0.3, 10), this.waterM); water.rotation.x = -Math.PI / 2; water.position.set(0, 1.47, 0.72); water.visible = false; body.add(water);
    if (o.flat) kettle.visible = chim.visible = false; // a wagon: no kettle
    if (o.parcels) for (const [x, z, h] of [[-0.4, -0.5, 0.5], [0.4, -0.3, 0.4], [0, -0.1, 0.35]]) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.6, h, 0.55), this.woodM); b.position.set(x, 0.63 + h / 2 + (z > -0.2 ? 0.45 : 0), z); body.add(b); }
    const pf = { x: 0, z: 0, r: CART_R, top: 0, bottom: 0, solid: true, vx: 0, vz: 0, cart: true }; if (!o.parcels) G.platforms.push(pf);
    const c = { key, rail: r, s, v: 0, held: true, home: { rail: r, s }, water: 0, steamT: 0, dir: 1, mesh: g, body, wheels, kettle, fire, glow, waterM: water, pf, off: false, pos: new THREE.Vector3(), prev: new THREE.Vector3(), yaw: 0, rideT: 0, roll: 0, parcels: !!o.parcels, flat: !!o.flat };
    this.carts.push(c); this.place(c); c.prev.copy(c.pos); return c; }
  place(c) { this.at(c.rail, c.s, c.pos); const t = this.tan(c.rail, c.s, v4); c.yaw = Math.atan2(t.x, t.z); c.mesh.position.copy(c.pos); c.mesh.rotation.set(0, 0, 0); c.mesh.rotation.order = 'YXZ'; c.mesh.rotation.y = c.yaw; c.mesh.rotation.x = -Math.asin(Math.max(-1, Math.min(1, t.y)));
    const pf = c.pf; pf.x = c.pos.x; pf.z = c.pos.z; pf.top = c.pos.y + FLOOR; pf.bottom = pf.top - 0.45; }
  kettleAt(c) { return v3.set(0, 1.05, 0.72).applyEuler(c.mesh.rotation).add(c.pos); }
  mine(c) { const p = this.G.player.pos; return Math.hypot(p.x - c.pos.x, p.z - c.pos.z) < 1.9 && p.y > c.pos.y - 0.5 && p.y < c.pos.y + 3; } // you are in it (or just bounced in it)
  riding(c) { return this.G.player.standingOn === c.pf || c.rideT > 0; }
  rider() { return this.carts.find((c) => !c.off && this.G.player.standingOn === c.pf); }
  steaming() { return this.carts.filter((c) => !c.off && c.fireT > 0).length; } // kettles boiling (a cart at the end of its line still burns)
  boil(c, from) { const G = this.G; if (!c.water) { c.fireT = STEAM_T; sfx('burn'); burst(this.kettleAt(c).clone(), { n: 12, color: 0xffa040, speed: 3, life: 0.6, size: 0.4 }); G.hintOnce('trun-dry', 'The firebox is lit, but the kettle is dry. Water on a hot kettle makes steam.', 7); return; }
    const t = this.tan(c.rail, c.s, v4), cy = G.cam?.yaw ?? 0; let dir; // away from a buffer it rests by; else the way it rolls; else the way you look (riding) or away from you
    if (c.s < 3 && !this.endOpen(c.rail, 'a')) dir = 1; else if (c.s > c.rail.len - 3 && !this.endOpen(c.rail, 'b')) dir = -1; else if (Math.abs(c.v) > 0.5) dir = Math.sign(c.v);
    else if (this.mine(c)) dir = Math.sign(-Math.sin(cy) * t.x - Math.cos(cy) * t.z) || 1; else dir = Math.sign((c.pos.x - from.x) * t.x + (c.pos.z - from.z) * t.z) || 1;
    c.dir = dir; c.steamT = STEAM_T; c.fireT = Math.max(c.fireT || 0, STEAM_T); c.water = 0; sfx('burn'); sfx('gust'); burst(this.kettleAt(c).clone(), { n: 30, color: 0xf0f0f0, speed: 5, life: 0.9, size: 0.6, up: 3 }); rumble(0.5, 0.4, 200);
    G.hintOnce('trun-steam', 'Under steam! It runs until the end of the line, and climbs any grade.', 8); }
  endOpen(r, end) { const c = r[end]; return !!c && c !== 'kick' && !c.kick; }
  hitBuffer(c, kick) { const G = this.G, pl = G.player, sp = Math.abs(c.v), t = this.tan(c.rail, c.s, v4).multiplyScalar(Math.sign(c.v) || 1);
    if (this.riding(c) && (kick ? sp > 3 : sp > THROW_V)) { const h = kick ? (kick.fixed ? kick.h : Math.min(sp, kick.h ?? KICK_H)) / (Math.hypot(t.x, t.z) || 1) : sp * 0.55; pl.vel.set(t.x * h, kick ? kick.up ?? KICK_UP : 8, t.z * h); pl.grounded = false; pl.standingOn = null; pl.launched = true; if (kick) { pl.cannonT = 2; this.kickAt = this.t; this.kickV = sp; sfx('gust'); } c.rideT = 0; }
    if (sp > 2) { sfx('thud'); burst(this.at(c.rail, c.s, v3).clone().setY(c.pos.y + 0.8), { n: 10, color: 0xd0c0a0, speed: 3, life: 0.5, size: 0.4 }); if (sp > 6) G.shake(0.2); }
    const rode = this.mine(c) && !c.parcels; c.v = !rode && Math.abs(c.v) > 1 ? -c.v * 0.15 : 0; c.steamT = 0; if (rode) c.held = true; } // a rider sets the brake; an empty cart bounces back
  derail(c, hint) { const G = this.G; c.off = true; c.fallT = 2.6; const t = this.tan(c.rail, c.s, v4); c.fv = new THREE.Vector3(t.x * c.v, 2, t.z * c.v); c.steamT = c.fireT = 0; c.pf.top = -1e9; c.pf.bottom = -1e9 - 1; c.rideT = 0; sfx('thud'); if (hint) G.hintOnce(hint[0], hint[1], 9); else G.hintOnce('trun-fell', 'The span gave way. Prop it from the stump below first: Terra.', 8); }
  stepCart(c, dt) { const G = this.G, S = G.state.trun;
    if (c.off) { c.fv.y -= 30 * dt; c.pos.addScaledVector(c.fv, dt); c.mesh.position.copy(c.pos); c.mesh.rotation.z += dt * 2; if ((c.fallT -= dt) <= 0) { c.off = false; c.rail = c.home.rail; c.s = c.home.s; c.v = 0; c.held = true; c.water = 0; c.steamT = c.fireT = 0; this.place(c); burst(c.pos.clone().setY(c.pos.y + 1), { n: 20, color: 0xffd8a0, speed: 4, life: 0.6, size: 0.5 }); } return; }
    let r = c.rail; const t = this.tan(r, c.s, v4), slope = t.y; let a = -GR * slope;
    c.fireT = Math.max(0, (c.fireT || 0) - dt); if (c.steamT > 0) { c.steamT -= dt; if (c.v * c.dir < STEAM_V) a += STEAM_A * c.dir; if (Math.random() < dt * 16) spawn(v3.set(0, 2.0, 0.72).applyEuler(c.mesh.rotation).add(c.pos), { x: (Math.random() - 0.5), y: 3 + Math.random() * 2, z: (Math.random() - 0.5) }, { color: 0xf4f4f4, life: 1.1, size: 0.7 }); }
    if (c.drive?.(c, dt)) { /* something else moves it (a rope) */ } else if (c.held && !(c.steamT > 0) && Math.abs(c.v) < 0.05) c.v = 0; else if (Math.abs(c.v) < 0.25 && Math.abs(slope) < STATIC && !(c.steamT > 0)) c.v = 0; else { c.v += a * dt; c.v -= Math.sign(c.v) * Math.min(Math.abs(c.v), FRIC * dt); }
    c.v = Math.max(-VMAX, Math.min(VMAX, c.v)); if (Math.abs(c.v) > 0.05) c.held = false; // the brake is off once it moves
    // a Terra pillar on the line ahead is a buffer
    if (Math.abs(c.v) > 0.05) { const ahead = this.at(r, Math.max(0, Math.min(r.len, c.s + Math.sign(c.v) * 1.6)), v3); for (const p of G.spells?.pillars || []) if (p.life > 0 && Math.hypot(ahead.x - p.x, ahead.z - p.z) < p.r + 0.4 && p.top > ahead.y + 0.6 && p.top - 6 < ahead.y + 1) { this.hitBuffer(c, false); break; } }
    c.s += c.v * dt;
    for (let guard = 0; guard < 4 && (c.s > r.len || c.s < 0); guard++) { const end = c.s > r.len ? 'b' : 'a', ov = end === 'b' ? c.s - r.len : -c.s; let cn = r[end]; if (cn && cn.sw !== undefined) cn = cn.opts[S.sw[cn.sw] || 0];
      if (cn?.broken) { c.s = end === 'b' ? r.len : 0; this.derail(c, cn.hint); return; } // the line ends in mid-air
      if (!cn || cn === 'kick' || cn.kick) { c.s = end === 'b' ? r.len : 0; this.hitBuffer(c, cn === 'kick' ? {} : cn?.kick || false); break; } // a buffer, or a kicker ({ up, h } for its own throw)
      const sp = Math.abs(c.v); r = c.rail = cn.rail; if (cn.end === 'a') { c.s = ov; c.v = sp; } else { c.s = r.len - ov; c.v = -sp; } if (c.steamT > 0) c.dir = Math.sign(c.v); }
    if (r === this.trestle && !this.propped() && c.s > this.gap.s0 + 0.5 && c.s < this.gap.s1 - 0.5) { this.derail(c); return; }
    // two carts on one line knock together
    for (const o of this.carts) if (o !== c && !o.off && o.rail === c.rail && Math.abs(o.s - c.s) < 2.4) { const d = Math.sign(o.s - c.s) || 1; if ((c.v - o.v) * d > 0) { const cv = c.v; c.v = o.v; o.v = cv; if (c.steamT > 0) { c.steamT = 0; } } c.s = o.s - d * 2.4; if (c.s < 0 || c.s > c.rail.len) c.s = Math.max(0, Math.min(c.rail.len, c.s)); }
    c.prev.copy(c.pos); this.place(c); const roll = c.v * dt / 0.32; for (const w of c.wheels) w.rotation.x += roll;
    // its rider goes with it
    if (G.player.standingOn === c.pf) c.rideT = 0.15; else c.rideT -= dt;
    if (c.rideT > 0 && !c.parcels) { const pl = G.player; if (Math.hypot(pl.pos.x - c.prev.x, pl.pos.z - c.prev.z) < CART_R + 0.6 && pl.pos.y > c.prev.y - 0.5 && pl.pos.y < c.prev.y + FLOOR + 1.2) pl.pos.add(v3.copy(c.pos).sub(c.prev)); else c.rideT = 0; }
    // looks: water in the kettle, the fire under it
    c.waterM.visible = !!c.water; c.fire.visible = c.glow.visible = c.fireT > 0; }
  propped() { if (this.G.state.trun.mended) return true; const st = this.stump; return (this.G.spells?.pillars || []).some((p) => p.life > 0 && Math.hypot(p.x - st.x, p.z - st.z) < 1.2 && p.top > this.gapY - 1.0); }
  // ----- the spells -----
  here() { return this.G.level === 'trun'; }
  fireAt(pos, r) { if (!this.here()) return false; const G = this.G, S = G.state.trun; let hit = false;
    for (const l of this.lamps) if (!S.lamps[l.i] && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); hit = true; }
    if (!hit) for (const c of this.carts) if (!c.off && !c.flat && pos.distanceTo(this.kettleAt(c)) < 1.5 + r && !(c.steamT > 0) && (!this.mine(c) || c.water)) { if (!(c.fireT > 0) || c.water) this.boil(c, G.player.pos); hit = true; break; } // from your own cart a bolt passes the kettle unless it is full // a bolt from your own cart passes its kettle unless it is ready to boil
    return hit; }
  waterAt(pos, r) { if (!this.here()) return false; const G = this.G; let hit = false;
    for (const c of this.carts) if (!c.off && !c.flat && pos.distanceTo(this.kettleAt(c)) < 1.7 + r && !(c.steamT > 0) && (!this.mine(c) || !c.water)) { // water on a hot kettle is steam at once; on a cold one it waits
      if (c.fireT > 0) { c.water = 1; this.boil(c, G.player.pos); } else if (!c.water) { c.water = 1; sfx('splash'); burst(this.kettleAt(c).clone(), { n: 16, color: 0x8ad0ff, speed: 3, life: 0.6, size: 0.4 }); G.hintOnce('trun-fill', 'The kettle is full. Now light it with Ember.', 7); } hit = true; break; }
    return hit; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const G = this.G, S = G.state.trun, p = pl.pos;
    // a points lever in front of you (or right beside you)
    let lb = null, ld = 1e9; for (const L of this.levers) { const dx = L.pos.x - p.x, dz = L.pos.z - p.z, d = Math.hypot(dx, dz); if (d < 11 && Math.abs(L.pos.y - p.y) < 6 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.55) && d < ld) { lb = L; ld = d; } }
    const ride = this.rider(); let c = ride, cd = 1e9; if (!c) for (const o of this.carts) { if (o.off) continue; const dx = o.pos.x - p.x, dz = o.pos.z - p.z, d = Math.hypot(dx, dz); if (d < 9 && d < cd && Math.abs(o.pos.y - p.y) < 4 && (dx * f.x + dz * f.z) / (d || 1) > 0.45) { cd = d; c = o; } }
    if (lb && !ride && ld < cd) { S.sw[lb.i] = S.sw[lb.i] ? 0 : 1; sfx('clang'); sfx('chime'); burst(lb.pos.clone().setY(lb.pos.y + 1.4), { n: 12, color: 0xffd060, speed: 3, life: 0.5, size: 0.4 }); G.hintOnce('trun-points', 'The points are thrown: the arrow shows where a cart going down through them will go.', 8); G.save(); return; } // the nearer of a lever and a cart in front
    if (!c) return; const t = this.tan(c.rail, c.s, v4), d = t.x * f.x + t.z * f.z; if (Math.abs(d) < 0.2) return; const sg = Math.sign(d), upK = 1 - Math.max(0, Math.min(0.9, sg * t.y * 3));
    c.v += sg * PUSH * upK; c.v = Math.max(-VMAX, Math.min(VMAX, c.v)); burst(c.pos.clone().setY(c.pos.y + 1), { n: 10, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.4, flat: true });
    if (upK < 0.5) G.hintOnce('trun-steep', 'Too steep for the wind to push it up. Steam would climb it.', 7); }
  terraAt(t) { if (!this.here() || this.G.state.trun.mended) return false; const st = this.stump; if (Math.hypot(t.x - st.x, t.z - st.z) > 1.4 || Math.abs(t.y - st.y) > 2) return false;
    this.G.spells.stone(st.x, st.y, st.z); this.G.hintOnce('trun-prop', 'The pillar props the span. Quick, while it stands: ride a cart over.', 8); return true; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.trun;
    const near = (q, r) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < 7;
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && near(l.lamp.top, 14)) consider(l.lamp.top.clone(), 0.3); for (const c of this.carts) if (!c.off && !c.flat && c.water && !(c.fireT > 0) && near(c.pos, 12)) consider(this.kettleAt(c).clone(), this.mine(c) ? 1.6 : 0.35); } // your own ready kettle, even behind you
    if (k === 'tide' || k === 'water') for (const c of this.carts) if (!c.off && !c.flat && !(c.steamT > 0) && (!c.water || c.fireT > 0) && near(c.pos, 12)) consider(this.kettleAt(c).clone(), this.mine(c) ? 1.6 : 0.3); // your own kettle first while you ride
    if (k === 'terra' && !S.mended && !this.propped() && near(this.stump, 10)) consider(this.stump.clone(), 0.6); }
  solidHit(pos) { if (!this.here()) return false; for (const c of this.carts) if (!c.off && !c.flat && !(this.mine(c) && c.water) && pos.distanceTo(this.kettleAt(c)) < 1.1) return true; return false; } // a splash stops at a kettle (one up on a floor, too)
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.trun, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffc080, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (i === 1 && !S.mended) { S.mended = 1; this.mend(); G.ui.hint('The beacon\'s light sets a stone pier under the broken span. The trestle holds now.', 8); }
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Trundlewick &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Rail Heart stirs', 'Go to the heart'); G.ui.objective('The Rail Heart is ready: go to it', 12); }
    G.save(); }
  mend() { this.pier.visible = true; this.spanG.rotation.x = this.spanPitch; }
  restore() { const G = this.G, S = G.state.trun; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); if (S.mended) this.mend();
    if (S.bram) { const c = this.carts.find((q) => q.key === 'bram'); c.rail = this.yard.A; c.s = this.yard.A.len - 1.4; c.home = { rail: c.rail, s: c.s }; this.place(c); } }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) return;
    const S = G.state.trun, pl = G.player, p = pl.pos;
    for (const c of this.carts) this.stepCart(c, dt);
    // a pillar propping the span holds while a cart is on the trestle near it
    const pr = this.propped(); if (pr && !S.mended) for (const c of this.carts) if (!c.off && c.rail === this.trestle && c.s > this.gap.s0 - 10 && c.s < this.gap.s1 + 10) for (const q of G.spells?.pillars || []) if (q.life > 0 && Math.hypot(q.x - this.stump.x, q.z - this.stump.z) < 1.2) q.life = Math.max(q.life, 1.5);
    if (!S.mended) { const want = pr ? this.spanPitch : this.spanPitch + 0.42; this.spanG.rotation.x += (want - this.spanG.rotation.x) * Math.min(1, dt * 6); }
    // the levers and arrows
    for (const L of this.levers) { const k = S.sw[L.i] || 0; L.arm.rotation.z += ((k ? -0.6 : 0.6) - L.arm.rotation.z) * Math.min(1, dt * 10); const want = L.dirs[k]; L.arrow.rotation.y += Math.atan2(Math.sin(want - L.arrow.rotation.y), Math.cos(want - L.arrow.rotation.y)) * Math.min(1, dt * 8); }
    // Bram's parcels: home when his cart rests at the shed
    { const c = this.carts.find((q) => q.key === 'bram'); if (!S.bram && c && !c.off && c.rail === this.yard.A && c.s > c.rail.len - 3 && Math.abs(c.v) < 0.6) { S.bram = 1; c.home = { rail: c.rail, s: c.s }; sfx('chime'); G.save(); } }
    // the feat: three carts under steam at once
    if (this.steaming() >= 3) this.steamAt = this.t;
    // words when you first come near each puzzle
    const near = (q, r, dy = 6) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.carts.some((c) => near(c.pos, 7))) G.hintOnce('trun-cart', 'A cart on the old line. Stand in it and gust the way you face to roll. Its kettle: Tide fills it, then Ember boils it, and it runs under steam.', 13);
    if (!S.lamps[0] && near(this.carts[0].pos, 9)) G.hintOnce('trun-incline', 'The incline climbs the mesa: far too steep to push. Fill the kettle, light it, and ride.', 9);
    if (!S.lamps[1] && near(this.nEdge, 10)) G.hintOnce('trun-trestle', 'The first span of the trestle has lost its pier. A stone stump is left under it: raise Terra on it to prop the span.', 10);
    if (!S.lamps[2] && near(this.levers[0].pos, 9)) G.hintOnce('trun-yard', 'Points! A gust at a lever throws them; the arrow shows the way. Two sets between here and the viaduct.', 10);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
