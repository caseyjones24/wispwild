// Woolbright, the twentieth world: rolling downs where a glowing flock grazes. The rule is the flock. Lumbs (woolly, softly
// glowing beasts) drift together and keep a step away from you, so walking behind them drives them.
//   Fire near the ground scares every lumb within FLEE_R: they bolt away from it.
//   Water makes a puddle (or fills a trough), and lumbs within REACH come to drink. A trough's lure can follow a path (the
//   ramp, the causeway), so lumbs walk it in order.
//   A gust pushes the lumbs in front of you. A lumb never walks off a drop or up a step higher than a stile.
//   A Terra pillar is a wall to a lumb, but one raised under a lumb carries it up, and from the top it steps off onto
//   anything level.
//   Hot air over a lit fire bowl floats a lumb up (they are that fluffy); at the top the warm air spills over the crag and
//   carries it onto the shelf. Wolves (gloomlings) scatter them. Land on a lumb and it bounces you high.
// A fold lights its beacon when enough lumbs are penned in it. East: burn the gorse at the ramp's foot, fill the trough in the
// fold on the mesa; the flock walks up the ramp to the terrace and waits at the step, where Terra lifts it up. North: light the
// bowl at the crag's foot and splash beside it; the flock floats up onto the crag. West: burn the wolves' den on the islet,
// fill its trough; the flock walks the causeway. Three beacons ready the Wool Heart (`heart27`).
// State key `wool` ({ lamps, gorse, den, pen }).
import * as THREE from 'three';
import { P, groundAt, colliders, ramps, ISLANDS, WO } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';
import { placeNew } from './levels.js';

const WANDER = 1.1, LURE_V = 3.6, FLEE_V = 7, SHY_V = 2.8, SHY_R = 3.6, FLEE_R = 7, WOLF_R = 6, PUDDLE_T = 10, TROUGH_T = 30, REACH = 20, DRAG = 2.5, PUSH = 9,
  RISE = 3.2, LIFT_H = 16, SINK = 1.1, BOUNCE = 24, HOT_R = 3.3, DEN_T = 15;
export const LUMB = { REACH, FLEE_R };
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3();

export class Wool {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.wool = st.wool || {}; const S = st.wool; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.lamps = []; this.lumbs = []; this.lures = []; this.puddles = []; this.folds = []; this.troughs = []; this.causeway = []; this.decks = [];
    const isl = this.isl = ISLANDS.find((i) => i.id === 'wool'), Sc = isl.S, W = ISLANDS.find((i) => i.id === 'woolW');
    const lv = this.lv = (o) => { o.userData.level = 'wool'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.stoneM = L(0xb0a898); this.darkM = L(0x5a5248); this.woodM = L(0x7a5a3a); this.gorseM = L(0x4a6a2a); this.flowerM = new THREE.MeshLambertMaterial({ color: 0xf0d040, emissive: 0x4a3a00 });
    this.waterM = new THREE.MeshLambertMaterial({ color: 0x5aa8e0, emissive: 0x123a5a, transparent: true, opacity: 0.85 });
    const D = (lx, lz) => P('wool', lx, lz), M = WO.mesa, Cg = WO.crag;
    this.mesaC = D(M.x, M.z); this.mesaC.y = isl.cy + M.h; this.cragC = D(Cg.x, Cg.z); this.cragC.y = isl.cy + Cg.h;
    // ----- cliffs: rings of posts the player cannot walk through (lumbs keep off steep ground anyway) -----
    const ring = (c, R, top, skip = () => false) => { const n = Math.ceil(R * 6.283 / 1.4); for (let k = 0; k < n; k++) { const a = k / n * 6.283, x = c.x + Math.cos(a) * R, z = c.z + Math.sin(a) * R; if (skip(x, z, a)) continue; colliders.push({ x, z, r: 0.9, top }); } };
    const rB = D(WO.rampB.x, WO.rampB.z), rA = D(WO.rampA.x, WO.rampA.z); this.rampA = rA; this.rampB = rB;
    ring(this.mesaC, (M.tr + 0.4) * Sc, isl.cy + M.th + 0.2, (x, z) => Math.hypot(x - rB.x, z - rB.z) < 4.6);
    // the player's stair up the mesa's north side (too steep for a lumb: lumbs use `groundAt`, not ramps)
    const stair = (lo, hi) => { ramps.push({ a: lo, b: hi, w: 1.5 }); const d = hi.clone().sub(lo), n = Math.ceil(d.length() / 1.1);
      for (let k = 0; k < n; k++) { const p = lo.clone().addScaledVector(d, (k + 0.5) / n), m = lv(new THREE.Mesh(new THREE.BoxGeometry(3.0, 0.5, 1.1), this.stoneM)); m.position.copy(p).setY(p.y - 0.25); m.rotation.y = Math.atan2(d.x, d.z); m.receiveShadow = true; } };
    { const a = -1.75, top = this.mesaC.clone().add(v3.set(Math.cos(a) * (M.r - 0.4) * Sc, 0, Math.sin(a) * (M.r - 0.4) * Sc)); this.stairTop = top.clone();
      const out = new THREE.Vector3(Math.cos(a), 0, Math.sin(a)), tan = new THREE.Vector3(-out.z, 0, out.x), lo = this.mesaC.clone().addScaledVector(out, (M.tr + 2.4) * Sc).addScaledVector(tan, 22); lo.y = groundAt(lo.x, lo.z, isl.cy + 8);
      const mid = this.mesaC.clone().addScaledVector(out, (M.tr - 1.5) * Sc).addScaledVector(tan, 4); mid.y = isl.cy + M.th; stair(lo, mid); const hi = top.clone(); hi.y = isl.cy + M.h; stair(mid.clone().addScaledVector(out, 0.6), hi); }
    ring(this.mesaC, (M.r + 0.35) * Sc, isl.cy + M.h + 0.1, (x, z) => Math.hypot(x - this.stairTop.x, z - this.stairTop.z) < 2.6);
    // the crag: posts round it, a stair up its west side for the player
    { const c = this.cragC, R = (Cg.r + 0.35) * Sc, a = Math.PI + 0.25, top = c.clone().add(v3.set(Math.cos(a) * (R - 1.4), 0, Math.sin(a) * (R - 1.4))); top.y = c.y;
      ring(c, R, c.y + 0.1, (x, z) => Math.hypot(x - top.x, z - top.z) < 2.4); const lo = top.clone().add(v3.set(-3, 0, 19)); lo.y = groundAt(lo.x, lo.z, isl.cy + 6); stair(lo.clone(), top.clone().add(v3.set(-0.8, 0, 0.8))); }
    // ----- the tor: a rock column in the south-east; the blossom on top (bounce off a lumb to reach it) -----
    { const t = this.torAt = D(WO.tor.x, WO.tor.z), h = WO.tor.h, r = WO.tor.r * Sc, m = lv(new THREE.Mesh(new THREE.CylinderGeometry(r * 0.85, r * 1.15, h + 2, 7), this.stoneM)); m.position.copy(t).setY(t.y + h / 2 - 1); m.castShadow = true;
      colliders.push({ x: t.x, z: t.z, r, top: t.y + h }); G.platforms.push({ x: t.x, z: t.z, r: r * 0.9, top: t.y + h, bottom: t.y + h - 0.5, solid: true });
      const Q = G.quests; Q.blossoms['wool-tor'] = new Blossom('wool-tor', 'wool', t.clone().setY(t.y + h + 1.1), s); Q.blossoms['wool-tor'].show(true); Q.all = Object.values(Q.blossoms); }
    // ----- the causeway to the west islet: a stone strip on the water-worn rocks -----
    { const a = new THREE.Vector3(isl.cx - (isl.R - 3) * Sc, 0, W.cz), b = new THREE.Vector3(W.cx + W.R - 3, 0, W.cz); a.y = groundAt(a.x, a.z, isl.cy + 8) + 0.05; b.y = groundAt(b.x, b.z, W.cy + 4) + 0.05;
      this.cwA = a; this.cwB = b; const len = Math.hypot(b.x - a.x, b.z - a.z), n = Math.ceil(len / 4);
      for (let k = 0; k < n; k++) { const p0 = a.clone().lerp(b, k / n), p1 = a.clone().lerp(b, (k + 1) / n), mid = p0.clone().lerp(p1, 0.5), m = lv(new THREE.Mesh(new THREE.BoxGeometry(len / n + 0.1, 1.2, 2.8), this.stoneM)); m.position.copy(mid).setY(mid.y - 0.6); m.rotation.z = Math.atan2(p0.y - p1.y, len / n) * (b.x < a.x ? 1 : -1); m.receiveShadow = true; }
      for (let k = 0; k <= len; k += 2.2) { const q = a.clone().lerp(b, k / len); G.platforms.push({ x: q.x, z: q.z, r: 1.55, top: q.y, bottom: q.y - 0.4, solid: true }); }
      for (let k = 4; k < len - 2; k += 9) for (const sd of [-1, 1]) { const q = a.clone().lerp(b, k / len), st = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.4, 2.2, 6), this.stoneM)); st.position.set(q.x, q.y + 0.8, q.z + sd * 1.55); }
      this.causeway.push({ a, b, w: 1.4 }); }
    // ----- folds: rings of hurdles; a beacon in each lights when enough lumbs are penned -----
    const fold = this.fold = (i, c, r, need, gap, o = {}) => { const f = { i, c: c.clone(), r, need, gap, n: 0, ...o }; const n = Math.ceil(r * 6.283 / 1.3);
      for (let k = 0; k < n; k++) { const a = k / n * 6.283; if (gap !== null && Math.abs(Math.atan2(Math.sin(a - gap), Math.cos(a - gap))) < 0.5) continue; const x = c.x + Math.cos(a) * r, z = c.z + Math.sin(a) * r, y = Math.max(groundAt(x, z, c.y + 3), this.floorAt(x, z, c.y + 0.5));
        const h = lv(new THREE.Mesh(new THREE.BoxGeometry(1.3, 1.0, 0.18), this.woodM)); h.position.set(x, y + 0.6, z); h.rotation.y = -a + Math.PI / 2; const hc = { x, z, r: 0.6, top: y + 1.3, bottom: y - 1 }; colliders.push(hc); this.cols?.push(hc); }
      if (i >= 0) { const bp = c.clone().add(v3.set(Math.cos(gap + Math.PI) * (r - 1.4), 0, Math.sin(gap + Math.PI) * (r - 1.4))); bp.y = groundAt(bp.x, bp.z, c.y + 3); const b = new Brazier('wool' + i, bp, s); b.obj.userData.level = 'wool'; this.lamps[i] = { i, pos: bp, lamp: b }; f.lamp = this.lamps[i]; }
      this.folds.push(f); return f; };
    const trough = this.trough = (p, path, key) => { const g = lv(new THREE.Group()); g.position.copy(p); const box = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.7, 1.1), this.woodM); box.position.y = 0.35; g.add(box);
      const w = new THREE.Mesh(new THREE.BoxGeometry(2.1, 0.1, 0.8), this.waterM); w.position.y = 0.62; w.visible = false; g.add(w); const tc = { x: p.x, z: p.z, r: 1.0, top: p.y + 0.7, bottom: p.y - 1 }; colliders.push(tc); this.cols?.push(tc);
      const t = { p, path, w, key, until: -1 }; this.troughs.push(t); return t; };
    { const c = this.mesaC.clone(); this.foldE = fold(0, c, 5.2, 4, Math.PI / 2 + 0.25); this.stepFoot = this.mesaC.clone().add(v3.set(Math.cos(Math.PI / 2 + 0.25) * (M.r + 1.2) * Sc, 0, Math.sin(Math.PI / 2 + 0.25) * (M.r + 1.2) * Sc)); this.stepFoot.y = isl.cy + M.th;
      const tp = c.clone().add(v3.set(1.5, 0, -1.2)); tp.y = c.y; this.troughE = trough(tp, [rA, rB, this.stepFoot, c.clone()], 'E'); }
    { const c = this.cragC.clone(); this.foldN = fold(1, c, 6.2, 3, null); }
    { const c = new THREE.Vector3(W.cx - 1, 0, W.cz); c.y = groundAt(c.x, c.z, W.cy + 4); this.foldW = fold(2, c, 5, 3, 0); const tp = c.clone().add(v3.set(-1.6, 0, 0.6)); tp.y = c.y; this.troughW = trough(tp, [this.cwA.clone(), this.cwB.clone(), c.clone()], 'W'); }
    // Wendel's pen by the landing (folk.js reads `pen`)
    { const c = D(14, 34); this.pen = fold(-1, c, 4.4, 3, -Math.PI / 2, { pen: true }); const tp = c.clone().add(v3.set(0, 0, 1.2)); tp.y = groundAt(tp.x, tp.z, c.y + 3); const out = c.clone().add(v3.set(0, 0, -5.4)); out.y = groundAt(out.x, out.z, c.y + 3); this.troughP = trough(tp, [out, c.clone()], 'P'); this.troughP.only = 'stray'; // in through the gate
      // a drystone wall between the pen and the strays' corner, with a gap at its east end
      const w0 = D(4, 26), w1 = D(22, 26); const dw = w1.clone().sub(w0), n = Math.ceil(dw.length() / 1.2); for (let k = 0; k < n; k++) { const p = w0.clone().addScaledVector(dw, k / n); if (k > n - 4) continue; p.y = groundAt(p.x, p.z, isl.cy + 8);
        const st = lv(new THREE.Mesh(new THREE.BoxGeometry(1.3, 1.2, 0.9), this.stoneM)); st.position.copy(p).setY(p.y + 0.5); st.rotation.y = Math.atan2(dw.x, dw.z) + Math.PI / 2 + (k % 3 - 1) * 0.08; colliders.push({ x: p.x, z: p.z, r: 0.7, top: p.y + 1.25 }); }
      this.wallGap = w0.clone().addScaledVector(dw, (n - 2) / n); this.wallGap.y = groundAt(this.wallGap.x, this.wallGap.z, isl.cy + 8);
      const gN = this.wallGap.clone().add(v3.set(0, 0, -2)), gS = this.wallGap.clone().add(v3.set(0, 0, 2)); gN.y = groundAt(gN.x, gN.z, isl.cy + 8); gS.y = groundAt(gS.x, gS.z, isl.cy + 8); this.troughP.path = [gN, gS, ...this.troughP.path]; this.dry = { x0: w0.x, x1: gN.x - 1.6, z: w0.z, gN, gS }; } // round by the wall's gap
    // ----- gorse across the ramp's foot (it burns) -----
    { this.gorse = []; const d = rB.clone().sub(rA).normalize(), side = new THREE.Vector3(-d.z, 0, d.x), at = rA.clone().addScaledVector(d, 3.2);
      for (const k of [-1.6, 0, 1.6]) { const p = at.clone().addScaledVector(side, k); p.y = groundAt(p.x, p.z, isl.cy + 8); const g = lv(new THREE.Group()); g.position.copy(p);
        for (let j = 0; j < 4; j++) { const b = new THREE.Mesh(new THREE.IcosahedronGeometry(0.6 + j * 0.08, 0), this.gorseM); b.position.set((j % 2 - 0.5) * 0.7, 0.5 + j * 0.2, ((j >> 1) - 0.5) * 0.7); g.add(b); const fl = new THREE.Mesh(new THREE.SphereGeometry(0.1, 5, 4), this.flowerM); fl.position.copy(b.position).add(v3.set(0, 0.55, 0)); g.add(fl); }
        const col = { x: p.x, z: p.z, r: 1.0, top: p.y + 1.6 }; colliders.push(col); this.gorse.push({ p, g, col }); } }
    // ----- the north bowl: lit, its hot air floats lumbs (and you) up past the crag's rim -----
    { const p = D(WO.bowl.x, WO.bowl.z); this.bowl = new Brazier('woolbowl', p, s); this.bowl.obj.userData.level = 'wool'; this.bowlAt = p;
      this.hots = [{ b: this.bowl, top: p.y + LIFT_H, to: this.cragC, lift: 13, hint: ['wool-bowl', 'Its hot air rises past the crag\'s rim. A lumb in it would float up (they are that fluffy).'] }]; } // hot air: lumbs (and you) rise to `top`, then it spills them toward `to`
    // ----- the wolves' den on the west islet: two wolves keep coming back to the causeway's end until it burns -----
    { const p = new THREE.Vector3(W.cx - 6, 0, W.cz - 5); p.y = groundAt(p.x, p.z, W.cy + 4); const g = lv(new THREE.Group()); g.position.copy(p); this.denAt = p;
      for (let j = 0; j < 7; j++) { const a = j / 7 * 6.283, b = new THREE.Mesh(new THREE.ConeGeometry(0.5, 2.4, 5), this.darkM); b.position.set(Math.cos(a) * 1.3, 0.9, Math.sin(a) * 1.3); b.rotation.set(Math.sin(a) * 0.5, 0, -Math.cos(a) * 0.5); g.add(b); }
      const hole = new THREE.Mesh(new THREE.SphereGeometry(1.1, 8, 6), new THREE.MeshBasicMaterial({ color: 0x14101a })); hole.scale.y = 0.6; hole.position.y = 0.4; g.add(hole); this.den = g; this.denCol = { x: p.x, z: p.z, r: 1.6, top: p.y + 2 }; colliders.push(this.denCol);
      this.wolves = []; this.wolfT = 0; }
    // ----- the flocks -----
    this.bodyGeo = new THREE.IcosahedronGeometry(0.72, 1); this.headGeo = new THREE.BoxGeometry(0.42, 0.42, 0.5); this.legGeo = new THREE.CylinderGeometry(0.07, 0.07, 0.5, 4); this.earGeo = new THREE.BoxGeometry(0.28, 0.08, 0.14);
    this.woolM = new THREE.MeshLambertMaterial({ color: 0xfff6e0, emissive: 0x8a7a50, flatShading: true }); this.faceM = new THREE.MeshLambertMaterial({ color: 0x3a3238 });
    const flock = (grp, cx, cz, n, spread = 2.6) => { const c = D(cx, cz); for (let k = 0; k < n; k++) { const a = k * 2.4, d = spread * Math.sqrt((k + 0.5) / n); this.addLumb(grp, c.clone().add(v3.set(Math.cos(a) * d, 0, Math.sin(a) * d))); } };
    flock('east', 6, 22, 5); flock('north', 6, -15, 5); flock('west', -36, 6, 4, 2.2); flock('hound', -14, 26, 4, 2.2); flock('tor', 25, 29, 2, 1.4); // a pair grazing below the tor
    { const c = D(12, 20); for (const [x, z] of [[-3, -1], [1, -2.6], [3.4, 0.4]]) this.addLumb('stray', c.clone().add(v3.set(x, 0, z))); }
    // ----- scatter: heather tufts, stones -----
    { const R = mulberry(1213), hm = L(0x8a6a9a), sm = this.stoneM; for (let k = 0; k < 40; k++) { const a = R() * 6.283, d = (8 + R() * 32) * Sc, p = isl ? new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d) : null; p.y = groundAt(p.x, p.z, isl.cy + 20); if (p.y === -Infinity) continue;
      if (Math.hypot(p.x - this.mesaC.x, p.z - this.mesaC.z) < (M.tr + 2) * Sc || Math.hypot(p.x - this.cragC.x, p.z - this.cragC.z) < (Cg.r + 3) * Sc || Math.hypot(p.x - isl.cx, p.z - (isl.cz + 38 * Sc)) < 10) continue;
      const m = lv(new THREE.Mesh(k % 4 ? new THREE.IcosahedronGeometry(0.5 + R() * 0.5, 0) : new THREE.DodecahedronGeometry(0.7 + R() * 0.6, 0), k % 4 ? hm : sm)); m.position.copy(p).setY(p.y + 0.2); m.scale.y = k % 4 ? 0.6 : 0.8; } }
    // ----- the heart, foes -----
    this.heart = new Heart(D(WO.heart.x, WO.heart.z), s, 1); this.heart.mat.color.setHex(0xfff0c0);
    const foes = [[-28, -10, 0], [20, -18, 0], [-6, -14, 1], [30, -24, 1], [-30, 30, 0], [8, 6, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('wool', x, z, 3), s, 'wool') : new Gloomling(P('wool', x, z), s, 'wool'); g.obj.userData.level = 'wool'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
    // colliders on this level only, for the lumbs
    this.cols = colliders.filter((c) => Math.hypot(c.x - isl.cx, c.z - isl.cz) < isl.R * Sc + 20 || Math.hypot(c.x - W.cx, c.z - W.cz) < W.R + 6);
  }
  addLumb(grp, at, o = {}) { const G = this.G, g = this.lv(new THREE.Group()), p = at.clone(); { const fy = this.floorAt(p.x, p.z, p.y + 0.3); p.y = fy > -Infinity && Math.abs(fy - at.y) < 1.5 ? fy : groundAt(p.x, p.z, p.y + 20); } // on a floor, if it was put on one
    const body = new THREE.Mesh(this.bodyGeo, this.woolM); body.scale.set(1, 0.86, 1.22); body.position.y = 0.78; g.add(body); const head = new THREE.Mesh(this.headGeo, this.faceM); head.position.set(0, 0.95, 0.92); g.add(head);
    for (const e of [-1, 1]) { const ear = new THREE.Mesh(this.earGeo, this.faceM); ear.position.set(e * 0.27, 1.12, 0.82); ear.rotation.z = e * 0.4; g.add(ear); }
    const legs = []; for (const [x, z] of [[-0.3, 0.45], [0.3, 0.45], [-0.3, -0.45], [0.3, -0.45]]) { const l = new THREE.Mesh(this.legGeo, this.faceM); l.position.set(x, 0.25, z); g.add(l); legs.push(l); }
    const glow = glowSprite(0xfff0c0, 2.4, 0.35); glow.position.y = 0.8; g.add(glow); g.position.copy(p);
    const pf = { x: p.x, z: p.z, r: 0.95, top: p.y + 1.3, bottom: p.y + 0.5, solid: true, bounce: BOUNCE, vx: 0, vz: 0, lumb: true }; G.platforms.push(pf);
    const l = { i: this.lumbs.length, grp, home: p.clone(), pos: p.clone(), vx: 0, vz: 0, px: 0, pz: 0, vy: 0, fleeT: 0, fx: 0, fz: 0, wt: Math.random() * 3, wx: 0, wz: 0, lure: null, wp: 0, float: false, bowl: null, mesh: g, body, legs, pf, yaw: Math.random() * 6, step: Math.random() * 6, ...o };
    this.lumbs.push(l); return l; }
  here() { return this.G.level === 'wool'; }
  // the highest surface a lumb could stand on at (x, z), not far above y
  floorAt(x, z, y) { let f = groundAt(x, z, y + 1.2);
    for (const c of this.causeway) { const dx = c.b.x - c.a.x, dz = c.b.z - c.a.z, L2 = dx * dx + dz * dz, t = ((x - c.a.x) * dx + (z - c.a.z) * dz) / L2; if (t < 0 || t > 1) continue; const cy = c.a.y + (c.b.y - c.a.y) * t; if (Math.hypot(x - c.a.x - dx * t, z - c.a.z - dz * t) < c.w && cy <= y + 1.2) f = Math.max(f, cy); }
    for (const d of this.decks) if (Math.hypot(x - d.x, z - d.z) < d.r && d.top <= y + 1.2 && d.top > f) f = d.top;
    for (const p of this.G.spells?.pillars || []) if (p.life > 0 && Math.hypot(x - p.x, z - p.z) < p.r && p.top <= y + 1.2 && p.top > f) f = p.top;
    return f; }
  // a wall in the way: colliders and pillars that stand higher than a stile
  wall(x, z, y) { for (const c of this.cols) { if ((c.top ?? 1e9) <= y + 1.1 || (c.bottom ?? -1e9) > y + 1.5) continue; if (Math.hypot(x - c.x, z - c.z) < c.r + 0.45) return c; }
    for (const p of this.G.spells?.pillars || []) if (p.life > 0 && p.top > y + 1.1 && p.base < y + 1 && Math.hypot(x - p.x, z - p.z) < p.r + 0.4) return p; return null; }
  foldOf(l) { for (const f of this.folds) if (Math.hypot(l.pos.x - f.c.x, l.pos.z - f.c.z) < f.r - 0.45 && Math.abs(l.pos.y - f.c.y) < 2.5) return f; return null; }
  floating() { return this.lumbs.filter((l) => l.float).length; }
  // ----- spells -----
  scare(pos, r = FLEE_R, t = 2.4) { let n = 0; for (const l of this.lumbs) { if (l.float || l.pen) continue; const dx = l.pos.x - pos.x, dz = l.pos.z - pos.z, d = Math.hypot(dx, dz); if (d < r && Math.abs(l.pos.y - pos.y) < 4) { l.fleeT = t; l.fx = dx / (d || 1); l.fz = dz / (d || 1); l.lure = null; n++; } }
    if (n) { sfx('pop'); this.G.hintOnce('wool-scare', 'Fire scares the lumbs: they bolt from it. Light things first, then call them back with water.', 7); } return n; }
  fireAt(pos, r) { if (!this.here()) return false; const G = this.G, gy = this.floorAt(pos.x, pos.z, pos.y + 0.8); let hit = false;
    for (const h of this.hots) { const b = h.b; if (!b.lit && b.top.distanceTo(pos) < r + 1.3) { b.light(G, true); sfx('brazier'); burst(b.top, { n: 30, color: 0xffa040, speed: 5, life: 0.7, size: 0.5, up: 3 }); hit = true; if (h.hint) G.hintOnce(h.hint[0], h.hint[1], 8); } }
    if (!G.state.wool.gorse) for (const g of this.gorse) if (Math.hypot(pos.x - g.p.x, pos.z - g.p.z) < r + 1.4 && Math.abs(pos.y - g.p.y) < 2.5) { this.burnGorse(); hit = true; break; }
    if (!G.state.wool.den && Math.hypot(pos.x - this.denAt.x, pos.z - this.denAt.z) < r + 1.8 && Math.abs(pos.y - this.denAt.y) < 3) { this.burnDen(); hit = true; }
    if (hit || pos.y - gy < 2.2) this.scare(pos); return hit; }
  waterAt(pos, r) { if (!this.here()) return false; const G = this.G;
    for (const h of this.hots) if (h.b.lit && h.b.top.distanceTo(pos) < 1.0) { h.b.snuff(); sfx('splash'); return true; }
    for (const t of this.troughs) if (Math.hypot(pos.x - t.p.x, pos.z - t.p.z) < r + 1.4 && Math.abs(pos.y - t.p.y) < 2.5) { t.until = this.t + TROUGH_T; t.w.visible = true; sfx('splash', 0.6); this.lures = this.lures.filter((q) => q.trough !== t); this.lures.push({ pos: t.p.clone(), path: t.path, trough: t, until: t.until, only: t.only }); G.hintOnce('wool-trough', 'A full trough: the lumbs nearby come to drink.', 6); return true; }
    const gy = this.floorAt(pos.x, pos.z, pos.y + 0.5); if (gy === -Infinity || pos.y - gy > 1.5) return false;
    this.puddle(new THREE.Vector3(pos.x, gy, pos.z)); return false; }
  puddle(p) { if (this.puddles.length >= 4) { const o = this.puddles.shift(); this.G.scene.remove(o.mesh); this.lures = this.lures.filter((q) => q !== o.lure); }
    const m = this.lv(new THREE.Mesh(new THREE.CircleGeometry(1.2, 14), this.waterM)); m.rotation.x = -Math.PI / 2; m.position.copy(p).setY(p.y + 0.06); const lure = { pos: p.clone(), path: null, until: this.t + PUDDLE_T }; this.lures.push(lure); this.puddles.push({ mesh: m, lure, until: lure.until });
    this.G.hintOnce('wool-puddle', 'A puddle: the lumbs nearby come to drink.', 6); }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const p = pl.pos; let n = 0;
    for (const l of this.lumbs) { const dx = l.pos.x - p.x, dz = l.pos.z - p.z, d = Math.hypot(dx, dz); if (d > 11 || Math.abs(l.pos.y - p.y) > (l.float ? 8 : 4) || (dx * f.x + dz * f.z) / (d || 1) < 0.45) continue; const k = l.float ? 7 : PUSH; l.px += f.x * k; l.pz += f.z * k; l.lure = null; n++; }
    if (n) this.G.hintOnce('wool-gust', 'A gust pushes the lumbs in front of you. They will not walk off a drop.', 6); }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'fire' : wantWater ? 'water' : G.spells.kind, S = G.state.wool;
    const near = (q, r) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < 6;
    if (k === 'fire' || k === 'ember') { for (const h of this.hots) if (!h.b.lit && near(h.b.top, 14)) consider(h.b.top.clone(), 0.3); if (!S.gorse) for (const g of this.gorse) if (near(g.p, 12)) consider(g.p.clone().setY(g.p.y + 0.8), 0.25); if (!S.den && near(this.denAt, 12)) consider(this.denAt.clone().setY(this.denAt.y + 1), 0.25); }
    if (k === 'water' || k === 'tide') for (const t of this.troughs) if (t.until < this.t && near(t.p, 10)) consider(t.p.clone().setY(t.p.y + 0.6), 0.3);
    if (k === 'terra') { const w = this.waiting(); if (w && near(w, 8) && Math.hypot(w.x - p.x, w.z - p.z) > 1.4) consider(w, 0.35); } }
  // where lumbs wait at the foot of the step (Terra lifts them)
  waiting() { const at = this.lumbs.filter((l) => !l.float && Math.hypot(l.pos.x - this.stepFoot.x, l.pos.z - this.stepFoot.z) < 3.4 && Math.abs(l.pos.y - this.stepFoot.y) < 1); if (!at.length) return null;
    const dm = (l) => Math.hypot(l.pos.x - this.mesaC.x, l.pos.z - this.mesaC.z), l = at.reduce((a, b) => (dm(b) < dm(a) ? b : a)), c = l.pos.clone(), m = dm(l), want = WO.mesa.r * this.isl.S + 1.0;
    if (m > want) c.addScaledVector(v4.copy(this.mesaC).sub(c).setY(0).normalize(), Math.min(1.1, m - want)); return c; } // the lumb nearest the cliff, nudged toward it so the pillar's top meets the mesa's
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (d.hard && Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; } // a splash lands on a floor (`hard` decks), not through it
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  burnGorse() { const G = this.G; G.state.wool.gorse = 1; for (const g of this.gorse) { burst(g.p.clone().setY(g.p.y + 1), { n: 30, color: 0xffa040, speed: 5, life: 0.8, size: 0.5, up: 3 }); g.g.visible = false; g.col.top = -1e9; } sfx('burn'); G.save(); }
  burnDen() { const G = this.G; G.state.wool.den = 1; burst(this.denAt.clone().setY(this.denAt.y + 1.4), { n: 70, color: 0xffa040, speed: 7, life: 1.1, size: 0.6, up: 4 }); this.den.visible = false; this.denCol.top = -1e9; sfx('burn'); G.ui.hint('The den burns. No more wolves will come from it.', 5); G.save(); }
  lightLamp(i) { const G = this.G, S = G.state.wool, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xfff0c0, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a fold is full', `${n} of 3`, 'Its beacon finds the heart'); G.ui.objective(`Light the three beacons of Woolbright &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Wool Heart stirs', 'Go to the heart'); G.ui.objective('The Wool Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.wool; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length);
    if (S.gorse) for (const g of this.gorse) { g.g.visible = false; g.col.top = -1e9; } if (S.den) { this.den.visible = false; this.denCol.top = -1e9; }
    // a fold that is full keeps its flock: put the lumbs that filled it back in it
    const put = (f, grp) => { const ls = this.lumbs.filter((l) => l.grp === grp).slice(0, f.need); ls.forEach((l, k) => { const a = k / ls.length * 6.283; l.pos.set(f.c.x + Math.cos(a) * 1.8, 0, f.c.z + Math.sin(a) * 1.8); l.pos.y = this.floorAt(l.pos.x, l.pos.z, f.c.y + 1); l.pen = f; }); };
    if (S.lamps[0]) put(this.foldE, 'east'); if (S.lamps[1]) put(this.foldN, 'north'); if (S.lamps[2]) put(this.foldW, 'west'); if (S.pen) put(this.pen, 'stray'); }
  // ----- the flock -----
  stepLumb(l, dt) { const G = this.G, p = l.pos, pl = G.player.pos;
    l.pen = this.foldOf(l); if (l.pen && !l.float) { l.fleeT = 0; if (l.lure && !l.lure.trough) l.lure = null; }
    // floating: hot air lifts it; at the top the warm air spills it toward the crag; outside the column it sinks slowly
    const inH = (h) => h.b.lit && Math.hypot(p.x - h.b.pos.x, p.z - h.b.pos.z) < (h.r ?? HOT_R) && p.y < h.top + 0.5 && p.y > h.b.pos.y - 1.5 && (l.float || p.y < h.to.y - 0.3), /* not one already standing up where it spills them */ cur = this.hots.find(inH), inHot = !!cur; if (cur) l.hot = cur; const H = l.hot || this.hots[0];
    if (inHot && !l.float) { l.float = true; l.vy = 0; l.lure = null; sfx('pop', 0.5); }
    if (l.float) { const top = H.top, to = H.to; if (inHot && p.y < top - 0.05) l.vy += (RISE - l.vy) * Math.min(1, dt * 3); else if (inHot && !l.spill) { l.vy = 0; p.y = top; } else l.vy += (-SINK - l.vy) * Math.min(1, dt * 1.5);
      if (inHot && p.y >= top - 0.3) l.spill = true; // at the top the warm air spills over the crag's rim and carries it in
      if (l.spill && p.y > to.y + 0.3) { const dx = to.x - p.x, dz = to.z - p.z, d = Math.hypot(dx, dz); if (d > 1.2 && d < 20) { p.x += dx / d * 2.8 * dt; p.z += dz / d * 2.8 * dt; } }
      const nx = p.x + l.px * dt, nz = p.z + l.pz * dt; p.x = nx; p.z = nz; l.px *= Math.exp(-DRAG * 0.4 * dt); l.pz *= Math.exp(-DRAG * 0.4 * dt); p.y += l.vy * dt;
      const f = this.floorAt(p.x, p.z, p.y + 0.3); if (l.vy <= 0 && f > -Infinity && p.y <= f + 0.02) { p.y = f; l.float = false; l.spill = false; l.hot = null; l.vy = 0; l.px = l.pz = 0; sfx('land', 0.4); burst(v3.set(p.x, p.y + 0.3, p.z), { n: 8, color: 0xfff6e0, speed: 3, life: 0.4, size: 0.4, flat: true }); }
      if (p.y < this.isl.cy - 40) this.lost(l); return; }
    // carried up by a rising Terra pillar
    for (const q of G.spells?.pillars || []) if (q.life > 0 && Math.hypot(p.x - q.x, p.z - q.z) < q.r && q.top > p.y + 0.02 && q.top < p.y + 1.2) p.y = q.top;
    // where it wants to go
    let wx = 0, wz = 0, sp = 0; l.fleeT -= dt; l.drinking = false;
    let wolf = null; if (!l.pen) for (const g of G.gloomlings) { if (g.dead || !g.obj.visible) continue; const d = Math.hypot(g.pos.x - p.x, g.pos.z - p.z); if (d < WOLF_R && Math.abs(g.pos.y - p.y) < 4) { wolf = g; break; } }
    if (G.guardians?.all) for (const g of G.guardians.all) if (g.scares?.(p)) { wolf = g; break; }
    if (wolf && !l.pen) { const dx = p.x - wolf.pos.x, dz = p.z - wolf.pos.z, d = Math.hypot(dx, dz) || 1; l.fleeT = Math.max(l.fleeT, 0.6); l.fx = dx / d; l.fz = dz / d; l.lure = null; }
    if (l.fleeT > 0) { wx = l.fx; wz = l.fz; sp = FLEE_V; }
    else { // a lure: the nearest within reach, or the one it follows
      if (l.lure && (l.lure.until < this.t || (l.pen && l.pen !== this.foldAt(l.lure.pos)))) l.lure = null;
      if (!l.lure && !(l.pen && l.pen.i >= 0)) { let best = null, bd = REACH; for (const q of this.lures) { if (q.until < this.t || (q.only && q.only !== l.grp)) continue; for (const s0 of q.path || [q.pos]) { const d = Math.hypot(s0.x - p.x, s0.z - p.z); if (d < bd && Math.abs(s0.y - p.y) < 8) { bd = d; best = q; } } } // any point of its way within reach
        if (best) { l.lure = best; l.wp = 0; if (best.path) { let k = 0, bdd = 1e9; best.path.forEach((q, i) => { const d = Math.hypot(q.x - p.x, q.z - p.z) + Math.abs(q.y - p.y) * 3; if (d < bdd) { bdd = d; k = i; } }); l.wp = Math.min(k + (bdd < 2 ? 1 : 0), best.path.length - 1); } } }
      if (l.lure) { const q = this.round(p, l.lure.path ? l.lure.path[Math.min(l.wp, l.lure.path.length - 1)] : l.lure.pos), dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz); l.drinking = !l.lure.path && d < 1.3 && q === l.lure.pos || (l.lure.path && l.wp >= l.lure.path.length - 1 && d < 2.2);
        if (l.lure.path && q === l.lure.path[l.wp] && l.wp < l.lure.path.length - 1 && d < 1.3 && (Math.abs(q.y - p.y) < 1.5 || p.y > q.y)) l.wp++; else if (d > (l.lure.trough && q !== this.dry.gN && q !== this.dry.gS ? 1.1 : 0.5)) { wx = dx / d; wz = dz / d; sp = LURE_V; } } // right onto a puddle
      else { // wander, and keep near the others of its flock
        if ((l.wt -= dt) <= 0) { l.wt = 2 + Math.random() * 3; const a = Math.random() * 6.283, still = Math.random() < 0.4; l.wx = still ? 0 : Math.cos(a); l.wz = still ? 0 : Math.sin(a); }
        let cx = 0, cz = 0, n = 0; for (const o of this.lumbs) { if (o === l || o.grp !== l.grp || o.float) continue; const d = Math.hypot(o.pos.x - p.x, o.pos.z - p.z); if (d < 10) { cx += o.pos.x; cz += o.pos.z; n++; } }
        wx = l.wx; wz = l.wz; if (n) { cx /= n; cz /= n; const d = Math.hypot(cx - p.x, cz - p.z); if (d > 3.5) { wx += (cx - p.x) / d * 0.8; wz += (cz - p.z) / d * 0.8; } }
        { const hd = Math.hypot(l.home.x - p.x, l.home.z - p.z); if (!l.pen && hd > 14) { wx += (l.home.x - p.x) / hd * 1.2; wz += (l.home.z - p.z) / hd * 1.2; } } // a lumb chased far off drifts back to its pasture
        const m = Math.hypot(wx, wz); if (m > 0.01) { wx /= m; wz /= m; sp = WANDER; } } }
    // shy of you: it keeps a step away (that is how you drive it)
    if (!l.pen && G.player.grounded && !l.drinking) { const dx = p.x - pl.x, dz = p.z - pl.z, d = Math.hypot(dx, dz); if (d < SHY_R && Math.abs(pl.y - p.y) < 3 && l.fleeT <= 0) { /* not of you in the air (so you can land on one), nor while it drinks */ const k = (SHY_R - d) / SHY_R; wx = wx * (1 - k) + dx / (d || 1) * k * 1.6; wz = wz * (1 - k) + dz / (d || 1) * k * 1.6; sp = Math.max(sp, SHY_V * k + 0.6); } }
    // keep apart from the others
    let sx = 0, sz = 0; for (const o of this.lumbs) { if (o === l || o.float) continue; const dx = p.x - o.pos.x, dz = p.z - o.pos.z, d = Math.hypot(dx, dz); if (d < 1.5 && d > 0.001 && Math.abs(o.pos.y - p.y) < 1.5) { sx += dx / d * (1.5 - d); sz += dz / d * (1.5 - d); } }
    const k = Math.min(1, dt * 5), sep = l.lure ? 1.3 : 2.2; l.vx += (wx * sp + sx * sep - l.vx) * k; l.vz += (wz * sp + sz * sep - l.vz) * k;
    let mx = (l.vx + l.px) * dt, mz = (l.vz + l.pz) * dt; l.px *= Math.exp(-DRAG * dt); l.pz *= Math.exp(-DRAG * dt);
    // move a step, one axis at a time, never off a drop, up a step or through a wall (or out of a fold it is penned in)
    const ok = (x, z) => { const m = Math.hypot(x - p.x, z - p.z) || 1, ax = x + (x - p.x) / m * 0.5, az = z + (z - p.z) / m * 0.5, f = this.floorAt(ax, az, p.y), f0 = this.floorAt(x, z, p.y); if (f === -Infinity || f > p.y + 0.95 || f < p.y - 1.0 || f0 < p.y - 1.0) return false; /* the spot itself too: a corner between two floors */ if (this.wall(x, z, p.y)) return false;
      if (l.pen && Math.hypot(x - l.pen.c.x, z - l.pen.c.z) > l.pen.r - 0.7) return false; return true; };
    if (mx || mz) { const c = !ok(p.x + mx, p.z + mz) && this.wall(p.x + mx, p.z + mz, p.y); if (c) { const nx = p.x - c.x, nz = p.z - c.z, nl = Math.hypot(nx, nz) || 1, dot = (mx * nx + mz * nz) / nl; if (dot < 0) { mx -= nx / nl * dot; mz -= nz / nl * dot; } } // slide along a wall (a rail of posts) rather than stick on it
      if (ok(p.x + mx, p.z + mz)) { p.x += mx; p.z += mz; } else if (mx && ok(p.x + mx, p.z)) { p.x += mx; l.vz *= -0.3; l.pz = 0; } else if (mz && ok(p.x, p.z + mz)) { p.z += mz; l.vx *= -0.3; l.px = 0; } else { l.vx *= -0.3; l.vz *= -0.3; l.px = l.pz = 0; } }
    const f = this.floorAt(p.x, p.z, p.y); if (f > -Infinity && f < p.y + 1.05) p.y += (f - p.y) * Math.min(1, dt * 14); else if (f === -Infinity) this.lost(l);
  }
  // the drystone wall stands between a lumb and where it is going: it makes for the gap first
  round(p, q) { const w = this.dry; if (!w || p.x < w.x0 - 40 || Math.abs(p.z - w.z) > 24) return q; const a = p.z - w.z, b = q.z - w.z; if (a * b >= 0) return q; const x = p.x + (q.x - p.x) * a / (a - b); return x < w.x0 - 1 || x > w.x1 ? q : a > 0 ? w.gS : w.gN; }
  foldAt(pos) { for (const f of this.folds) if (Math.hypot(pos.x - f.c.x, pos.z - f.c.z) < f.r && Math.abs(pos.y - f.c.y) < 2.5) return f; return null; }
  lost(l) { l.pos.copy(l.home); l.float = false; l.vy = 0; l.px = l.pz = l.vx = l.vz = 0; l.lure = null; l.fleeT = 0; burst(v3.copy(l.pos).setY(l.pos.y + 1), { n: 16, color: 0xfff0c0, speed: 4, life: 0.6, size: 0.5 }); }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); for (const h of this.hots) h.b.update?.(dt, G); if (!this.here()) return;
    const S = G.state.wool, pl = G.player, p = pl.pos;
    // puddles dry, troughs empty
    for (let i = this.puddles.length - 1; i >= 0; i--) { const q = this.puddles[i], k = q.until - this.t; q.mesh.scale.setScalar(Math.max(0.05, Math.min(1, k / 2))); if (k <= 0) { G.scene.remove(q.mesh); this.puddles.splice(i, 1); } }
    this.lures = this.lures.filter((q) => q.until > this.t); for (const t of this.troughs) t.w.visible = t.until > this.t;
    // the flock
    for (const l of this.lumbs) { this.stepLumb(l, dt); const m = l.mesh, sp = Math.hypot(l.vx + l.px, l.vz + l.pz); if (sp > 0.3) l.yaw += Math.atan2(Math.sin(Math.atan2(l.vx + l.px, l.vz + l.pz) - l.yaw), Math.cos(Math.atan2(l.vx + l.px, l.vz + l.pz) - l.yaw)) * Math.min(1, dt * 6);
      l.step += dt * (2 + sp * 3); m.position.set(l.pos.x, l.pos.y + (l.float ? Math.sin(this.t * 2 + l.i) * 0.15 : Math.abs(Math.sin(l.step)) * Math.min(0.18, sp * 0.06)), l.pos.z); m.rotation.y = l.yaw;
      for (let j = 0; j < 4; j++) l.legs[j].rotation.x = l.float ? 0.6 : Math.sin(l.step * 2 + (j % 2) * Math.PI) * Math.min(0.6, sp * 0.2);
      const f = l.pf, was = f.top; f.x = l.pos.x; f.z = l.pos.z; f.top = l.pos.y + 1.3; f.bottom = l.pos.y + 0.5; f.vx = l.vx + l.px; f.vz = l.vz + l.pz; f.vy = (f.top - was) / Math.max(dt, 1e-4); }
    // the folds count their flocks
    for (const f of this.folds) { f.n = this.lumbs.filter((l) => !l.float && this.foldOf(l) === f && (f.pen ? l.grp === 'stray' : true)).length;
      if (f.i >= 0 && !S.lamps[f.i] && f.n >= f.need) this.lightLamp(f.i); if (f.pen && !S.pen && f.n >= f.need) { S.pen = 1; G.save(); } if (f.onFull && !f.full && f.n >= f.need) { f.full = true; f.onFull(f); } }
    // wolves come from the den until it burns
    if (!S.den) { this.wolves = this.wolves.filter((g) => !g.dead); if (this.wolves.length < 2 && (this.wolfT -= dt) <= 0) { this.wolfT = DEN_T; const a = Math.random() * 6.283, at = this.denAt.clone().add(v3.set(Math.cos(a) * 2.5 + 3, 0, Math.sin(a) * 2.5 + 4));
      at.y = groundAt(at.x, at.z, this.denAt.y + 3); const g = new Gloomling(at, G.scene, 'wool'); g.obj.userData.level = 'wool'; placeNew(g.obj); G.gloomlings.push(g); this.wolves.push(g); } }
    // you in the bowl's hot air rise too
    for (const h of this.hots) { const b = h.b; if (b.lit) { if (Math.hypot(p.x - b.pos.x, p.z - b.pos.z) < (h.r ?? HOT_R) && p.y < h.top + 1 && p.y > b.pos.y - 1.5 && !G.ray?.riding) { pl.lift = Math.max(pl.lift, h.lift); if (pl.grounded && p.y < h.top - 2) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; } if (!pl.grounded && p.y < h.top) { const k = Math.min(1, dt * 2.5); p.x += (b.pos.x - p.x) * k; p.z += (b.pos.z - p.z) * k; pl.vel.x *= 1 - k; pl.vel.z *= 1 - k; } } // it takes you off your feet and draws you to the middle while you rise
      if (Math.random() < dt * 14) spawn(v3.set(b.pos.x + (Math.random() - 0.5) * 3, b.pos.y + 1.5, b.pos.z + (Math.random() - 0.5) * 3), { x: 0, y: 7 + Math.random() * 4, z: 0 }, { color: 0xffd8a0, life: 1.6, size: 0.6 }); } }
    // the feat: seven lumbs afloat at once (more than the north flock: bring others over)
    if (this.floating() >= 7) this.fiveAt = this.t;
    // words when you first come near each puzzle
    const near = (q, r, dy = 6) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.lumbs.some((l) => near(l.pos, 8))) G.hintOnce('wool-flock', 'Lumbs: they keep a step away from you, so walking behind them drives them. Fire scares them, water draws them, a gust pushes them.', 12);
    if (!S.lamps[0] && near(this.rampA, 10)) G.hintOnce('wool-ramp', 'A ramp up to the mesa\'s terrace, and a fold on the top. Lumbs follow the way to a full trough.', 9);
    if (!S.lamps[0] && near(this.stepFoot, 8, 3) && this.waiting()) G.hintOnce('wool-step', 'The last step is too high for a lumb. Raise a Terra pillar under them: it carries them up.', 9);
    if (!S.lamps[1] && near(this.bowlAt, 12)) G.hintOnce('wool-crag', 'A fold up on the crag, and a fire bowl at its foot. Hot air would float a lumb up.', 9);
    if (!S.lamps[2] && near(this.cwA, 12)) G.hintOnce('wool-causeway', 'The causeway runs to the west islet. Wolves come from a den there, and lumbs run from wolves.', 9);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
