// Weirholm: the nineteenth world, a terraced hill. A spring on the summit feeds stone channels that run down the terraces,
// falling where they reach a cliff. Where a channel splits, its water divides evenly among the branches that are open; so a
// branch that wants all the water needs the others dammed. A Terra pillar raised in a channel's mouth is a dam, and while
// water presses on it, it does not sink (but you can only hold three at once: a fourth sinks the oldest). A gust swings a
// wooden sluice gate open or shut, and pushes the raft. Fire on a full pool boils it into steam that lifts you.
//   East: the lock, a stone tower filled from the bottom; its float rises with the water, and only all of the water fills
//   it to the top, where the first beacon is.
//   North: a channel splits again on the middle terrace; half of it spills over a falls. The rest turns the wheel by the
//   north shore, which lowers the drawbridge to the sea stack (the second beacon) while at least half the water turns it.
//   West: behind the sluice gate the flume runs out over the sky to the west islet; the raft rides it, faster the more
//   water runs. The islet's pool fills from the flume; boil it to ride the steam home. The third beacon is there.
//   South: Brook's goat troughs, at the end of the south channel.
// State key `weir` ({ lamps, gate, troughs }). Network: `edges` (each with `q`, the water it carries now, and `want`).
import * as THREE from 'three';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { P, groundAt, colliders, ramps, ISLANDS, WF } from './world.js';
import { clump, leafMat } from './flora.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const EASE = 1.4, LOCK_H = 22, FILL = 2.4, DRAIN = 0.6, FLUME_V = 13, STEAM_T = 7, STEAM_H = 34, WHEEL_Q = 0.6, FLOAT_Q = 0.45, PIECE = 1.4;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), m4 = new THREE.Matrix4(), q4 = new THREE.Quaternion(), s3 = new THREE.Vector3(), UP = new THREE.Vector3(0, 1, 0);

export class Weir {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.weir = st.weir || {}; const S = st.weir; S.lamps = S.lamps || [0, 0, 0]; S.troughs = S.troughs || [0, 0, 0];
    this.t = 0; this.lamps = []; this.edges = []; this.nodes = {}; this.pieces = []; this.falls = [];
    const isl = this.isl = ISLANDS.find((i) => i.id === 'weir'), Sc = isl.S;
    const lv = this.lv = (o) => { o.userData.level = 'weir'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.stoneM = L(0x9a9a90); this.darkM = L(0x4a5048); this.woodM = L(0x7a5a3a); this.mossM = L(0x5a8a4a);
    this.waterM = new THREE.MeshLambertMaterial({ color: 0x4a9ad8, emissive: 0x123a5a, transparent: true, opacity: 0.88 });
    const D = (lx, lz) => P('weir', lx, lz), H = (h) => isl.cy + h, cW = D(WF.c.x, WF.c.z); this.c = cW;
    // ----- the terraces: the cliffs are colliders; stairs (ramps) climb them -----
    const stair = (deg, r, h0, h1) => { const a = deg * Math.PI / 180, R = r * Sc, tp = cW.clone().add(v3.set(Math.cos(a) * (R - 0.6), 0, Math.sin(a) * (R - 0.6))), t = new THREE.Vector3(-Math.sin(a), 0, Math.cos(a)), len = (h1 - h0) * 2.3;
      const b = tp.clone(); b.y = H(h1); const lo = cW.clone().add(v3.set(Math.cos(a) * (R + 1.6), 0, Math.sin(a) * (R + 1.6))).addScaledVector(t, len); lo.y = H(h0); ramps.push({ a: lo, b, w: 1.6 });
      const d = b.clone().sub(lo), n = Math.ceil(d.length() / 1.1); for (let k = 0; k < n; k++) { const p = lo.clone().addScaledVector(d, (k + 0.5) / n), m = lv(new THREE.Mesh(new THREE.BoxGeometry(3.2, 0.5, 1.1), this.stoneM)); m.position.copy(p).setY(p.y - 0.25); m.rotation.y = Math.atan2(d.x, d.z); m.receiveShadow = true; }
      return { lo, b }; };
    this.stairs = [stair(110, WF.t1.r, WF.base, WF.t1.h), stair(55, WF.sum.r, WF.t1.h, WF.sum.h)];
    // each cliff is a ring of stone posts, with a gap where its stair comes up
    const segD = (px, pz, a, b) => { const dx = b.x - a.x, dz = b.z - a.z, t = Math.max(0, Math.min(1, ((px - a.x) * dx + (pz - a.z) * dz) / (dx * dx + dz * dz))); return Math.hypot(px - a.x - dx * t, pz - a.z - dz * t); };
    for (const [r, h] of [[WF.t1.r, WF.t1.h], [WF.sum.r, WF.sum.h]]) { const R = (r + 0.45) * Sc, n = Math.ceil(R * 6.283 / 1.5);
      for (let k = 0; k < n; k++) { const a = k / n * 6.283, x = cW.x + Math.cos(a) * R, z = cW.z + Math.sin(a) * R; if (this.stairs.some((st) => segD(x, z, st.lo, st.b) < 2.6)) continue; colliders.push({ x, z, r: 1.1, top: H(h) - 0.3 }); } }
    // ----- the network: the spring splits four ways; the north channel splits again -----
    this.spring = D(0, -4); this.spring.y = H(WF.sum.h);
    const node = (id, lx, lz, o = {}) => { const p = D(lx, lz); this.nodes[id] = { id, p, out: [], inn: [], q: 0, ...o }; return this.nodes[id]; };
    node('spring', 0, -4, { src: 1 }); node('lock', 14.4, -4); node('n1', 0, -17.5); node('wheel', 6, -38.6); node('pond', -1, -27.5); node('flume', -7.6, -4); node('j2', 4.4, 28.5); node('tr0', 0.4, 32.6); node('tr1', 4.4, 33.4); node('tr2', 8.4, 32.6);
    const edge = (id, from, to) => { const e = { id, from: this.nodes[from], to: this.nodes[to], pts: WF.ch[id].map(([x, z]) => D(x, z)), q: 0, want: 0 }; e.from.out.push(e); e.to.inn.push(e); this.edges.push(e); return e; };
    edge('e', 'spring', 'lock'); edge('n', 'spring', 'n1'); edge('w', 'spring', 'flume'); edge('s', 'spring', 'j2');
    edge('nw', 'n1', 'wheel'); edge('ns', 'n1', 'pond'); edge('t0', 'j2', 'tr0'); edge('t1', 'j2', 'tr1'); edge('t2', 'j2', 'tr2');
    // each channel: pieces of trough along it (falls where it drops), a dam spot near its mouth
    for (const e of this.edges) { e.pieces = []; let prev = null;
      for (let k = 0; k < e.pts.length - 1; k++) { const a = e.pts[k], b = e.pts[k + 1], L2 = Math.hypot(b.x - a.x, b.z - a.z), n = Math.max(1, Math.round(L2 / PIECE));
        for (let i = 0; i < n; i++) { const p0 = v3.set(a.x + (b.x - a.x) * i / n, 0, a.z + (b.z - a.z) * i / n).clone(), p1 = new THREE.Vector3(a.x + (b.x - a.x) * (i + 1) / n, 0, a.z + (b.z - a.z) * (i + 1) / n);
          p0.y = groundAt(p0.x, p0.z, isl.cy + 30); p1.y = groundAt(p1.x, p1.z, isl.cy + 30); const y0 = prev ?? p0.y;
          if (y0 - p1.y > 1.2) { const last = this.falls[this.falls.length - 1]; if (last && last.e === e && last.k === e.pieces.length - 1) { last.h = last.at.y - p1.y; last.k = e.pieces.length; } else this.falls.push({ e, k: e.pieces.length, at: p0.clone().setY(y0), h: y0 - p1.y, yaw: Math.atan2(b.x - a.x, b.z - a.z) }); }
          const pc = { e, a: p0.clone().setY(p1.y), b: p1.clone(), y: Math.min(y0, p1.y) }; if (y0 - p1.y > 1.2) pc.a.y = p1.y; e.pieces.push(pc); this.pieces.push(pc); prev = p1.y; } }
      const a = e.pts[0], b = e.pts[1], d = v3.set(b.x - a.x, 0, b.z - a.z).normalize(); e.dam = a.clone().addScaledVector(d, e.from.id === 'spring' ? 1.6 : 1.2); e.dam.y = groundAt(e.dam.x, e.dam.z, isl.cy + 30); }
    this.buildChannels();
    // ----- the spring: a stone basin bubbling on the summit -----
    { const g = lv(new THREE.Group()); g.position.copy(this.spring); const rim = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.35, 6, 16), this.stoneM); rim.rotation.x = Math.PI / 2; rim.position.y = 0.3; g.add(rim);
      const pool = new THREE.Mesh(new THREE.CircleGeometry(1.4, 16), this.waterM); pool.rotation.x = -Math.PI / 2; pool.position.y = 0.32; g.add(pool); const glow = glowSprite(0x9ad8ff, 2, 0.6); glow.position.y = 0.8; g.add(glow);
      colliders.push({ x: this.spring.x, z: this.spring.z, r: 1.6, top: this.spring.y + 0.55 }); }
    // ----- the gate across the west channel's mouth: a gust swings it -----
    { const e = this.edge('w'), p = e.pts[0].clone().lerp(e.pts[1], 0.42); p.y = groundAt(p.x, p.z, isl.cy + 30); const g = lv(new THREE.Group()); g.position.copy(p); this.gateAt = p;
      for (const sd of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.35, 2.2, 0.35), this.woodM); post.position.set(0, 1.1, sd * 1.1); g.add(post); }
      const hinge = new THREE.Group(); hinge.position.set(0, 0, -1.0); g.add(hinge); const leaf = new THREE.Mesh(new THREE.BoxGeometry(0.22, 1.5, 2.0), this.woodM); leaf.position.set(0, 0.8, 1.0); hinge.add(leaf);
      for (const y of [0.4, 1.2]) { const band = new THREE.Mesh(new THREE.BoxGeometry(0.26, 0.14, 2.04), this.darkM); band.position.set(0, y, 1.0); hinge.add(band); } this.gateLeaf = hinge; this.gateA = S.gate ? 1 : 0; }
    // ----- the lock: a stone tower on the middle terrace, filled from below; its float rises with the water -----
    { const lc = this.lockC = D(16.4, -4); lc.y = H(WF.t1.h); const R = 3.4, top = lc.y + LOCK_H + 0.3, g = lv(new THREE.Group()); g.position.copy(lc); this.lockTop = top;
      const n = 14; for (let k = 0; k < n; k++) { const a = k / n * Math.PI * 2; if (Math.abs(a - Math.PI / 2) < 0.3) continue; // the doorway faces south
        const x = Math.cos(a) * R, z = Math.sin(a) * R, col = new THREE.Mesh(new THREE.BoxGeometry(1.7, LOCK_H + 1, 0.8), this.stoneM); col.position.set(x, (LOCK_H + 1) / 2, z); col.rotation.y = -a + Math.PI / 2; col.castShadow = true; g.add(col);
        colliders.push({ x: lc.x + x, z: lc.z + z, r: 0.85, top: top - 0.3 }); }
      const lintel = new THREE.Mesh(new THREE.BoxGeometry(2.2, 1.0, 1.0), this.darkM); lintel.position.set(0, 3.2, R); g.add(lintel);
      this.lockWater = new THREE.Mesh(new THREE.CylinderGeometry(R - 0.5, R - 0.5, 1, 18), this.waterM); this.lockWater.position.y = 0.05; g.add(this.lockWater);
      const fl = new THREE.Group(); g.add(fl); const deck = new THREE.Mesh(new THREE.CylinderGeometry(2.3, 2.3, 0.5, 12), this.woodM); fl.add(deck); for (const sd of [-1, 1]) { const log = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.3, 4.4, 6), L(0x5a4028)); log.rotation.z = Math.PI / 2; log.position.set(0, -0.35, sd * 1.1); fl.add(log); }
      this.float = fl; this.floatPf = { x: lc.x, z: lc.z, r: 2.3, top: lc.y + 0.3, bottom: lc.y - 0.15, solid: true, vy: 0 }; G.platforms.push(this.floatPf); this.lockLevel = 0;
      // the balcony at the top, east of the shaft, with the first beacon
      const bp = lc.clone().add(v3.set(R + 1.7, 0, 0)); bp.y = top; const bal = new THREE.Mesh(new THREE.CylinderGeometry(2.6, 2.0, 0.6, 12), this.stoneM); bal.position.copy(bp).setY(top - 0.3); lv(bal);
      G.platforms.push({ x: bp.x, z: bp.z, r: 2.6, top, bottom: top - 0.5, solid: true }); const ring = new THREE.Mesh(new THREE.CylinderGeometry(R + 0.9, R + 0.9, 0.5, 18, 1, true), this.stoneM); ring.position.set(0, LOCK_H + 1.25, 0); g.add(ring);
      this.lamp(0, bp.clone().add(v3.set(0.8, 0, 0)), 'lock'); }
    // ----- the wheel by the north shore, and the drawbridge to the sea stack -----
    { const wn = this.nodes.wheel.p, g = lv(new THREE.Group()); g.position.copy(wn); g.position.y = groundAt(wn.x, wn.z, isl.cy + 20); this.wheelG = new THREE.Group(); this.wheelG.position.set(-2.2, 3.2, 0); g.add(this.wheelG);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(3, 0.25, 5, 20), this.woodM); rim.rotation.y = Math.PI / 2; this.wheelG.add(rim);
      for (let k = 0; k < 10; k++) { const a = k / 10 * Math.PI * 2, pad = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.15, 1.1), this.woodM); pad.position.set(0, Math.cos(a) * 3, Math.sin(a) * 3); pad.rotation.x = -a; this.wheelG.add(pad);
        const spoke = new THREE.Mesh(new THREE.BoxGeometry(0.15, 3, 0.15), this.woodM); spoke.position.set(0, Math.cos(a) * 1.5, Math.sin(a) * 1.5); spoke.rotation.x = -a; this.wheelG.add(spoke); }
      for (const sd of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.5, 3.6, 0.5), this.darkM); post.position.set(-2.2 + sd * 1.0, 1.8, 0); g.add(post); } colliders.push({ x: wn.x - 2.2, z: wn.z, r: 1.6, top: g.position.y + 6.2 }); this.wheelA = 0;
      const ni = ISLANDS.find((i) => i.id === 'weirN'), stack = this.nStack = new THREE.Vector3(ni.cx, 0, ni.cz); stack.y = groundAt(stack.x, stack.z, ni.cy + 10);
      let hx = wn.x + 1.2, hz = wn.z, hy = 0; for (let z = wn.z; z > wn.z - 30; z -= 0.25) { const y = groundAt(hx, z, isl.cy + 10); if (y === -Infinity) break; hz = z; hy = y; } this.hinge = new THREE.Vector3(hx, hy, hz + 0.6);
      let ez = ni.cz; for (let z = ni.cz; z < ni.cz + 20; z += 0.25) { if (groundAt(hx, z, ni.cy + 10) === -Infinity) break; ez = z; } this.bridgeEnd = new THREE.Vector3(hx, groundAt(hx, ez - 0.8, ni.cy + 10), ez - 0.8);
      const len = this.hinge.z - this.bridgeEnd.z, br = lv(new THREE.Group()); br.position.copy(this.hinge); this.bridgeG = br; this.bridgeLen = len;
      const plank = new THREE.Mesh(new THREE.BoxGeometry(3.0, 0.35, len), this.woodM); plank.position.set(0, -0.17, -len / 2); br.add(plank);
      for (let k = 0; k < len; k += 3) for (const sd of [-1, 1]) { const rail = new THREE.Mesh(new THREE.BoxGeometry(0.12, 1.0, 0.12), this.darkM); rail.position.set(sd * 1.4, 0.5, -k - 1); br.add(rail); }
      this.bridgePfs = []; const n = Math.ceil(len / 2.6); for (let k = 0; k < n; k++) { const t = (k + 0.5) / n, pf = { x: hx, z: this.hinge.z - len * t, r: 1.55, top: -1e9, bottom: -1e9, solid: false, t }; G.platforms.push(pf); this.bridgePfs.push(pf); }
      this.bridgeA = 0; this.lamp(1, stack.clone().add(v3.set(0, 0, -2.2)), 'stack');
      // the chain from the wheel to the bridge's end
      this.chain = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 1, 4), this.darkM)); }
    // ----- the spill: a stone spout carries it out past the cliff's foot, so there is room behind its falls; the blossom hides there -----
    { const f = this.falls.find((q) => q.e.id === 'ns'), dir = new THREE.Vector3(Math.sin(f.yaw), 0, Math.cos(f.yaw)), side = new THREE.Vector3(dir.z, 0, -dir.x), r0 = Math.hypot(f.at.x - cW.x, f.at.z - cW.z), top = f.at.clone();
      const OUT = 36.6; f.at.addScaledVector(dir, OUT - r0); this.spill = { dir, side, top, sheetR: OUT };
      const sp = lv(new THREE.Mesh(new THREE.BoxGeometry(1.9, 0.4, OUT - r0 + 0.6), this.stoneM)); sp.position.copy(top).addScaledVector(dir, (OUT - r0) / 2).setY(top.y - 0.15); sp.rotation.y = f.yaw;
      for (const sd of [-1, 1]) { const w = lv(new THREE.Mesh(new THREE.BoxGeometry(0.25, 0.5, OUT - r0 + 0.6), this.stoneM)); w.position.copy(sp.position).addScaledVector(side, sd * 0.85).setY(top.y + 0.2); w.rotation.y = f.yaw; }
      const bp = top.clone().addScaledVector(dir, 34.3 - r0); bp.y = groundAt(bp.x, bp.z, isl.cy + 4); this.behind = bp;
      for (const sd of [-1, 1]) { const rp = top.clone().addScaledVector(dir, 35.4 - r0).addScaledVector(side, sd * 2.9); rp.y = groundAt(rp.x, rp.z, isl.cy + 4); const rk = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1.5, 0), this.stoneM)); rk.position.copy(rp).setY(rp.y + 1.2); rk.scale.set(1, 1.9, 1.3); colliders.push({ x: rp.x, z: rp.z, r: 1.4, top: rp.y + 3.6 }); }
      const Q = G.quests; this.blossomAt = bp.clone().setY(bp.y + 1.2); Q.blossoms['weir-falls'] = new Blossom('weir-falls', 'weir', this.blossomAt, s); Q.blossoms['weir-falls'].show(true); Q.all = Object.values(Q.blossoms); this.fallsAt = f.at.clone().setY(bp.y);
      const pond = lv(new THREE.Mesh(new THREE.CircleGeometry(2.6, 18), this.waterM)); pond.rotation.x = -Math.PI / 2; const pp = f.at.clone().addScaledVector(dir, 1.2); pond.position.copy(pp).setY(groundAt(pp.x, pp.z, isl.cy + 4) + 0.06); this.pond = pond;
      const prim = lv(new THREE.Mesh(new THREE.TorusGeometry(2.7, 0.3, 5, 18), this.stoneM)); prim.rotation.x = Math.PI / 2; prim.position.copy(pond.position).setY(pond.position.y + 0.05); }
    // ----- the flume: a wooden trough on trestles from the summit's west edge out to the west islet; the raft rides it -----
    { const wi = ISLANDS.find((i) => i.id === 'weirW'), head = D(-8.1, -4); head.y = H(WF.sum.h) + 0.5; const pool = this.poolC = new THREE.Vector3(wi.cx, 0, wi.cz); pool.y = groundAt(pool.x, pool.z, wi.cy + 10);
      const end = pool.clone().add(v3.set(3.4, 0, 0)); end.y = pool.y + 1.6; this.flumeA = head; this.flumeB = end; const d = end.clone().sub(head), len = this.flumeLen = d.length(), yaw = Math.atan2(d.x, d.z), pitch = Math.asin(d.y / len);
      const fg = lv(new THREE.Group()); fg.position.copy(head); fg.rotation.order = 'YXZ'; fg.rotation.set(-pitch, yaw, 0);
      const base = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.25, len), this.woodM); base.position.set(0, -0.12, len / 2); fg.add(base); for (const sd of [-1, 1]) { const side = new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.9, len), this.woodM); side.position.set(sd * 1.2, 0.3, len / 2); fg.add(side); }
      this.flumeWater = new THREE.Mesh(new THREE.BoxGeometry(2.1, 0.2, len), this.waterM); this.flumeWater.position.set(0, 0.06, len / 2); fg.add(this.flumeWater);
      for (let k = 4; k < len - 2; k += 7) { const p = head.clone().addScaledVector(d, k / len), gy = groundAt(p.x, p.z, p.y - 0.5), ground = gy > -1e9 && p.y - gy < 24, h = ground ? p.y - gy : 1.2;
        for (const sd of [-1, 1]) { const leg = lv(new THREE.Mesh(new THREE.BoxGeometry(0.28, h, 0.28), this.woodM)); leg.position.copy(p).addScaledVector(v4.set(Math.cos(yaw), 0, -Math.sin(yaw)), sd * 1.15).setY(p.y - 0.25 - h / 2); }
        const bar = lv(new THREE.Mesh(new THREE.BoxGeometry(2.8, 0.25, 0.3), this.woodM)); bar.position.copy(p).setY(p.y - 0.25 - Math.min(h, 1.2)); bar.rotation.y = yaw; }
      // the raft: a moving platform the current carries along the flume
      const rg = lv(new THREE.Group()); for (let k = -1; k <= 1; k++) { const log = new THREE.Mesh(new THREE.CylinderGeometry(0.32, 0.32, 2.6, 7), L(0x6a4a2a)); log.rotation.x = Math.PI / 2; log.position.set(k * 0.62, 0, 0); rg.add(log); }
      const sail = new THREE.Mesh(new THREE.PlaneGeometry(1.2, 1.4), L(0xd8c8a0, { side: THREE.DoubleSide })); sail.position.set(0, 1.4, -0.6); rg.add(sail); const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, 2.2, 4), this.darkM); mast.position.set(0, 1.0, -0.6); rg.add(mast);
      this.raftG = rg; this.raft = { s: 0, v: 0, push: 0, wait: 0, pf: { x: head.x, z: head.z, r: 1.3, top: head.y + 0.4, bottom: head.y - 0.1, solid: true, vx: 0, vy: 0, vz: 0 } }; G.platforms.push(this.raft.pf); this.placeRaft(0);
      // the islet's pool: filled by the flume; fire on it makes steam
      const pg = lv(new THREE.Group()); pg.position.copy(pool); const prim = new THREE.Mesh(new THREE.TorusGeometry(3, 0.4, 6, 20), this.stoneM); prim.rotation.x = Math.PI / 2; prim.position.y = 0.35; pg.add(prim);
      this.poolWater = new THREE.Mesh(new THREE.CircleGeometry(2.8, 20), this.waterM); this.poolWater.rotation.x = -Math.PI / 2; pg.add(this.poolWater); this.poolLevel = 0; this.steamT = 0;
      this.lamp(2, pool.clone().add(v3.set(-4.6, 0, -2.6)), 'islet'); this.wIslet = pool; }
    // ----- Brook's goat troughs at the south channel's end -----
    this.troughs = ['tr0', 'tr1', 'tr2'].map((id, i) => { const p = this.nodes[id].p.clone(); p.y = groundAt(p.x, p.z, isl.cy + 10); const g = lv(new THREE.Group()); g.position.copy(p);
      const box = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.8, 1.2), this.woodM); box.position.y = 0.4; g.add(box); const w = new THREE.Mesh(new THREE.BoxGeometry(2.1, 0.1, 0.9), this.waterM); w.position.y = 0.2; w.scale.y = 0.01; g.add(w);
      colliders.push({ x: p.x, z: p.z, r: 1.1, top: p.y + 0.8 }); return { i, p, w, fill: S.troughs[i] ? 1 : 0 }; });
    // ----- trees by the water, reeds -----
    { const R = mulberry(911), leaf = [0x5fa050, 0x74ac54, 0x4f9458].map((c) => leafMat({ color: c })), bark = L(0x5a4430);
      for (let k = 0; k < 26; k++) { const a = R() * 6.283, d = (WF.t1.r + 4 + R() * 14) * Sc, p = cW.clone().add(v3.set(Math.cos(a) * d, 0, Math.sin(a) * d)); if (Math.hypot(p.x - isl.cx, p.z - isl.cz) > (isl.R - 4) * Sc) continue;
        if (this.pieces.some((q) => Math.hypot(q.b.x - p.x, q.b.z - p.z) < 4) || Math.abs(p.x - this.nodes.wheel.p.x) < 6 || Math.hypot(p.x - (isl.cx + WF.guard.x * Sc), p.z - (isl.cz + WF.guard.z * Sc)) < 19 || Math.hypot(p.x - isl.cx, p.z - (isl.cz + 38 * Sc)) < 10) continue;
        p.y = groundAt(p.x, p.z, isl.cy + 10); if (p.y === -Infinity) continue; const g = lv(new THREE.Group()); g.position.copy(p); const h = 3 + R() * 2.5;
        const trunk = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.35, h, 5), bark); trunk.position.y = h / 2; g.add(trunk);
        for (let j = 0; j < 3; j++) { const c = new THREE.Mesh(clump(170, 0.21), leaf[k % 3]); c.scale.setScalar(1.75 - j * 0.3); c.castShadow = true; c.position.set((R() - 0.5) * 1.2, h + j * 0.8 - 0.3, (R() - 0.5) * 1.2); g.add(c); } colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + h }); } }
    // ----- the heart, foes -----
    this.heart = new Heart(D(-14, 30), s, 1); this.heart.mat.color.setHex(0x7ad0ff);
    const foes = [[-22, 20, 0], [20, 22, 0], [-30, -6, 0], [26, -24, 1], [-12, -30, 1], [12, 10, 0], [-10, 2, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('weir', x, z, 3), s, 'weir') : new Gloomling(P('weir', x, z), s, 'weir'); g.obj.userData.level = 'weir'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
  }
  edge(id) { return this.edges.find((e) => e.id === id); }
  lamp(i, pos, how) { const p = pos.clone(); if (how !== 'lock') p.y = groundAt(p.x, p.z, p.y + 6); const b = new Brazier('weir' + i, p, this.G.scene); b.obj.userData.level = 'weir'; this.lamps[i] = { i, pos: p, how, lamp: b }; }
  // ----- the channels, drawn as instances: troughs, water strips in them, and falls -----
  buildChannels() {
    const tg = mergeGeometries([new THREE.BoxGeometry(2.0, 0.3, 1).translate(0, -0.1, 0), new THREE.BoxGeometry(0.32, 0.62, 1).translate(-0.84, 0.25, 0), new THREE.BoxGeometry(0.32, 0.62, 1).translate(0.84, 0.25, 0)]), wg = new THREE.BoxGeometry(1.4, 0.16, 1.02), fg = new THREE.PlaneGeometry(1.4, 1); fg.translate(0, -0.5, 0);
    this.troughs3 = new THREE.InstancedMesh(tg, this.stoneM, this.pieces.length); this.water3 = new THREE.InstancedMesh(wg, this.waterM, this.pieces.length); this.falls3 = new THREE.InstancedMesh(fg, new THREE.MeshLambertMaterial({ color: 0xa8d8f8, emissive: 0x2a5a7a, transparent: true, opacity: 0.8, side: THREE.DoubleSide }), Math.max(1, this.falls.length));
    for (const im of [this.troughs3, this.water3, this.falls3]) { im.userData.level = 'weir'; im.frustumCulled = false; this.G.scene.add(im); }
    this.pieces.forEach((pc, i) => { const len = Math.hypot(pc.b.x - pc.a.x, pc.b.z - pc.a.z); q4.setFromAxisAngle(UP, Math.atan2(pc.b.x - pc.a.x, pc.b.z - pc.a.z)); pc.q = q4.clone(); pc.len = len; pc.mid = new THREE.Vector3((pc.a.x + pc.b.x) / 2, pc.y, (pc.a.z + pc.b.z) / 2);
      s3.set(1, 1, len + 0.05); m4.compose(v3.copy(pc.mid).setY(pc.y), pc.q, s3); this.troughs3.setMatrixAt(i, m4); });
    this.troughs3.receiveShadow = true; this.drawWater(true); }
  drawWater(all) {
    this.pieces.forEach((pc, i) => { const q = pc.e.q; if (!all && Math.abs(q - (pc.drawn ?? -1)) < 0.02) return; pc.drawn = q; const k = q < 0.01 ? 0 : 0.35 + 0.65 * Math.min(1, q);
      s3.set(k, k ? 0.5 + Math.min(1, q) * 1.8 : 0, pc.len + 0.05); m4.compose(v3.copy(pc.mid).setY(pc.y + 0.1 + Math.min(1, q) * 0.16), pc.q, s3); this.water3.setMatrixAt(i, m4); });
    this.falls.forEach((f, i) => { const q = f.e.q, k = q < 0.01 ? 0 : 0.4 + 0.6 * Math.min(1, q); q4.setFromAxisAngle(UP, f.yaw); s3.set(k, f.h, 1); m4.compose(v3.copy(f.at).setY(f.at.y + 0.15), q4, s3); this.falls3.setMatrixAt(i, m4); });
    this.water3.instanceMatrix.needsUpdate = true; this.falls3.instanceMatrix.needsUpdate = true; }
  // ----- the water -----
  dammed(e) { const ps = this.G.spells?.pillars; if (!ps) return null; for (const p of ps) if (p.life > 0 && Math.hypot(p.x - e.dam.x, p.z - e.dam.z) < p.r + 0.4 && Math.abs(p.base - e.dam.y) < 3) return p; return null; }
  open(e) { return !this.dammed(e) && !(e.id === 'w' && !this.G.state.weir.gate); }
  flow(dt) {
    for (const id of ['spring', 'n1', 'j2']) { const n = this.nodes[id], fin = n.src ? 1 : n.inn.reduce((a, e) => a + e.q, 0), op = n.out.filter((e) => this.open(e));
      for (const e of n.out) { e.want = op.includes(e) ? fin / op.length : 0; const p = this.dammed(e); if (p && p.life > 0.5 && fin > 0.05) p.life = Math.max(p.life, 1.5); } // water holds a dam in place (not one already told to sink)
      for (const e of n.out) { e.q += Math.max(-EASE * dt, Math.min(EASE * dt, e.want - e.q)); if (e.q < 0.004) e.q = 0; } }
    for (const id of ['lock', 'wheel', 'pond', 'flume', 'tr0', 'tr1', 'tr2']) { const n = this.nodes[id]; n.q = n.inn.reduce((a, e) => a + e.q, 0); } }
  // ----- the raft -----
  placeRaft(s) { const r = this.raft, d = v3.copy(this.flumeB).sub(this.flumeA), t = Math.min(1, s / this.flumeLen), p = this.flumeA.clone().addScaledVector(d, t); if (s > this.flumeLen) { const k = Math.min(1, (s - this.flumeLen) / 3.4); p.copy(this.flumeB).add(v4.set(-3.4 * k, -1.2 * k, 0)); p.y = Math.max(p.y, this.poolC.y + 0.25 + this.poolLevel * 0.5); }
    this.raftG.position.copy(p).setY(p.y + 0.25); this.raftG.rotation.y = Math.atan2(d.x, d.z); r.pos = p; return p; }
  // ----- spells -----
  here() { return this.G.level === 'weir'; }
  fireAt(pos, r) { if (!this.here()) return false;
    for (const l of this.lamps) if (!l.lamp.lit && l.lamp.top.distanceTo(pos) < r + 1.2) { this.lightLamp(l.i); return true; }
    if (this.poolLevel > 0.6 && this.steamT <= 0 && Math.hypot(pos.x - this.poolC.x, pos.z - this.poolC.z) < 3 + r && Math.abs(pos.y - this.poolC.y) < 2.5) { this.steamT = STEAM_T; this.poolLevel = 0.5; sfx('burn'); sfx('splash', 0.5); burst(this.poolC.clone().setY(this.poolC.y + 1), { n: 60, color: 0xf0f4f8, speed: 6, life: 1.4, size: 0.9, up: 6 });
      this.G.hintOnce('weir-steam', 'Fire on the full pool boils it: ride the steam up, and glide home.', 8); return true; }
    return false; }
  waterAt() { return false; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const p = pl.pos, S = this.G.state.weir;
    const g = this.gateAt, dx = g.x - p.x, dz = g.z - p.z, d = Math.hypot(dx, dz); if (d < 9 && Math.abs(g.y - p.y) < 4 && (dx * f.x + dz * f.z) / (d || 1) > 0.5) { S.gate = S.gate ? 0 : 1; sfx('clang'); this.G.ui.hint(S.gate ? 'The sluice gate swings open: the west channel runs' : 'The sluice gate swings shut', 2.5); this.G.save(); }
    const r = this.raft, rp = r.pos; if (rp && Math.hypot(rp.x - p.x, rp.z - p.z) < 6 && Math.abs(rp.y - p.y) < 3) { r.push = 8; sfx('gust'); } }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, pl = G.player, kind = wantFire ? 'fire' : wantWater ? 'water' : G.spells.kind;
    if (kind === 'fire' || kind === 'ember') { for (const l of this.lamps) if (!l.lamp.lit && Math.abs(l.lamp.top.y - pl.pos.y) < 6) consider(l.lamp.top.clone(), 0.3); if (this.poolLevel > 0.6 && this.steamT <= 0) { const c = this.poolC, d = Math.hypot(pl.pos.x - c.x, pl.pos.z - c.z); consider(d < 2.5 ? c.clone().add(v4.set(Math.sin(pl.yaw) * 2, 0.4, Math.cos(pl.yaw) * 2)) : c.clone().setY(c.y + 0.4), 0.15); } }
    if (kind === 'terra') for (const e of this.edges) { if (this.dammed(e) || e.q + e.want < 0.02 && e.from.id !== 'spring') continue; const d = Math.hypot(e.dam.x - pl.pos.x, e.dam.z - pl.pos.z); if (d > 1.2 && d < 8 && Math.abs(e.dam.y - pl.pos.y) < 2.5) consider(e.dam.clone(), 0.2); } }
  solidHit() { return false; }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.weir, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0x9ad8ff, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Weirholm &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Weir Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Weir Heart', 14); }
    G.save(); }
  restore() { const G = this.G, S = G.state.weir; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); this.gateA = S.gate ? 1 : 0; }
  // ----- the frame -----
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) return;
    const S = G.state.weir, pl = G.player, p = pl.pos, cW = this.c, isl = this.isl; this.flow(dt); this.drawWater(false);
    // the gate swings
    this.gateA += ((S.gate ? 1 : 0) - this.gateA) * Math.min(1, dt * 4); this.gateLeaf.rotation.y = this.gateA * 1.5;
    // the lock fills to its share of the water; the float rides it
    { const aboard = pl.standingOn === this.floatPf, want = aboard ? LOCK_H * Math.min(1, this.nodes.lock.q / 0.98) : 0, was = this.lockLevel; this.lockLevel += Math.max(-(aboard ? DRAIN : 2.5) * dt, Math.min(FILL * dt, want - this.lockLevel)); // the float sits on the drain: aboard, your weight seals it
      if (aboard) G.hintOnce('weir-float', 'Your weight seals the drain and the lock fills, but only as high as its share of the spring\'s water.', 8); const y = this.lockC.y + 0.3 + this.lockLevel;
      this.floatPf.vy = (this.lockLevel - was) / Math.max(dt, 1e-4); this.floatPf.top = y; this.floatPf.bottom = y - 0.45; this.float.position.y = y - 0.25; this.lockWater.scale.y = Math.max(0.01, this.lockLevel + 0.2); this.lockWater.position.y = (this.lockLevel + 0.2) / 2; }
    // the wheel turns with the water; while it turns with at least half the water, it winds the bridge down
    { const q = this.nodes.wheel.q; this.wheelA += dt * q * 2.2; this.wheelG.rotation.x = this.wheelA; const onBridge = this.bridgePfs.some((f) => f.solid && pl.standingOn === f);
      const down = q >= WHEEL_Q || S.lamps[1], wasA = this.bridgeA; if (down) this.bridgeA = Math.min(1, this.bridgeA + dt * 0.7); else if (!onBridge) this.bridgeA = Math.max(0, this.bridgeA - dt * 0.35);
      if (wasA < 1 && this.bridgeA >= 1) { sfx('clang'); rumble(0.5, 0.5, 200); } const ang = (1 - this.bridgeA) * 1.45; this.bridgeG.rotation.x = ang;
      for (const f of this.bridgePfs) { f.solid = this.bridgeA > 0.97; const z = this.hinge.z - this.bridgeLen * f.t * Math.cos(ang), y = this.hinge.y + this.bridgeLen * f.t * Math.sin(ang); f.z = z; f.top = f.solid ? y : -1e9; f.bottom = f.top - 0.4; }
      const tip = v3.set(this.hinge.x, this.hinge.y + this.bridgeLen * Math.sin(ang), this.hinge.z - this.bridgeLen * Math.cos(ang)), w0 = v4.copy(this.nodes.wheel.p).setY(this.wheelG.parent.position.y + 3.2); w0.x -= 2.2;
      const mid = tip.clone().add(w0).multiplyScalar(0.5); this.chain.position.copy(mid); this.chain.scale.y = tip.distanceTo(w0); this.chain.lookAt(tip); this.chain.rotateX(Math.PI / 2); }
    // the spill's falls: while it runs, it pushes you out from behind it
    { const q = this.edge('ns').q, sp = this.spill, dx = p.x - cW.x, dz = p.z - cW.z, along = dx * sp.dir.x + dz * sp.dir.z, lat = (p.x - this.behind.x) * sp.side.x + (p.z - this.behind.z) * sp.side.z;
      if (q > 0.05 && Math.abs(lat) < 2.6 && along > 33.4 && along < sp.sheetR + 0.4 && p.y < this.behind.y + 4) { const push = sp.sheetR + 0.9 - along; p.x += sp.dir.x * push; p.z += sp.dir.z * push; pl.vel.x = sp.dir.x * 4; pl.vel.z = sp.dir.z * 4; G.hintOnce('weir-falls', 'The falls drives you back. Something glints behind it: stop the water that feeds it.', 8); } }
    // the raft rides the flume while water runs in it
    { const r = this.raft, q = this.nodes.flume.q, was = r.pos.clone(); r.push = Math.max(0, r.push - dt * 4); const v = (q >= FLOAT_Q ? FLUME_V * q : 0) + r.push; const onRaft = pl.standingOn === r.pf;
      if (onRaft && q > 0.02 && q < FLOAT_Q && r.s < 1) G.hintOnce('weir-shallow', 'Too little water runs in the flume to float the raft. Send it more: dam the other channels.', 8);
      if (r.s >= this.flumeLen + 3.4 && onRaft) this.round = true; // the feat: out on the raft and home on the steam, never a foot on the islet
      if (this.round && pl.grounded && !pl.standingOn) { if (Math.hypot(p.x - this.wIslet.x, p.z - this.wIslet.z) < 16) this.round = false; else if (Math.hypot(p.x - isl.cx, p.z - isl.cz) < isl.R * isl.S + 2) { this.round = false; this.roundAt = G.time; } }
      if (r.s >= this.flumeLen + 3.4) { if (!onRaft) { r.wait += dt; if (r.wait > 4) { r.s = 0; r.wait = 0; r.go = false; burst(this.flumeA.clone().setY(this.flumeA.y + 1), { n: 20, color: 0xd8c8a0, speed: 3, life: 0.6, size: 0.4 }); } } }
      else if ((q >= FLOAT_Q || r.push > 0) && (r.go || onRaft)) { r.go = true; r.s += v * dt; if (onRaft) G.hintOnce('weir-raft', 'The current carries the raft. More water, faster: dam the other channels. A gust gives it a push.', 8); }
      const np = this.placeRaft(r.s), pf = r.pf; pf.vx = (np.x - was.x) / Math.max(dt, 1e-4); pf.vz = (np.z - was.z) / Math.max(dt, 1e-4); pf.vy = (np.y - was.y) / Math.max(dt, 1e-4); pf.x = np.x; pf.z = np.z; pf.top = np.y + 0.55; pf.bottom = np.y - 0.1;
      this.flumeWater.scale.set(q > 0.01 ? 0.4 + 0.6 * Math.min(1, q) : 0.001, 1, 1); }
    // the islet's pool fills from the flume; steam lifts you
    { const q = this.nodes.flume.q; if (q > 0.1) this.poolLevel = Math.min(1, this.poolLevel + dt * 0.5 * q); else this.poolLevel = Math.max(0, this.poolLevel - dt * 0.01); this.poolWater.position.y = 0.05 + this.poolLevel * 0.5; this.poolWater.visible = this.poolLevel > 0.02;
      if (this.steamT > 0) { this.steamT -= dt; const c = this.poolC; if (Math.random() < dt * 30) spawn(v3.set(c.x + (Math.random() - 0.5) * 4, c.y + 0.6, c.z + (Math.random() - 0.5) * 4), { x: 0, y: 8 + Math.random() * 6, z: 0 }, { color: 0xf0f4f8, life: 2.2, size: 1.1 });
        if (Math.hypot(p.x - c.x, p.z - c.z) < 3.8 && p.y > c.y - 0.5 && p.y < c.y + STEAM_H && !G.ray?.riding) { pl.lift = Math.max(pl.lift, 17); pl.vel.x += (c.x - p.x) * dt * 3; pl.vel.z += (c.z - p.z) * dt * 3; // the plume draws you to its middle
          if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; } } } }
    // Brook's troughs fill while water runs into them
    this.troughs.forEach((t, i) => { const q = this.nodes['tr' + i].q; if (q > 0.12 && t.fill < 1) { t.fill = Math.min(1, t.fill + dt * q * 0.6); if (t.fill >= 1) { S.troughs[i] = 1; sfx('splash', 0.6); G.save(); } } t.w.scale.y = Math.max(0.01, t.fill * 5); t.w.position.y = 0.2 + t.fill * 0.25; });
    // foam on running water, spray at the falls, the spring bubbling
    for (let k = 0; k < 6; k++) { if (Math.random() > dt * 20) continue; const pc = this.pieces[Math.floor(Math.random() * this.pieces.length)]; if (pc.e.q < 0.05) continue; const d = v4.copy(pc.b).sub(pc.a).normalize();
      spawn(v3.copy(pc.a).setY(pc.y + 0.3), { x: d.x * 4, y: 0.3, z: d.z * 4 }, { color: 0xe8f4ff, life: 0.5, size: 0.25 }); }
    for (const f of this.falls) if (f.e.q > 0.05 && Math.random() < dt * 8) spawn(v3.copy(f.at).setY(f.at.y - f.h + 0.3), { x: (Math.random() - 0.5) * 3, y: 2 + Math.random() * 2, z: (Math.random() - 0.5) * 3 }, { color: 0xe8f4ff, life: 0.6, size: 0.4 });
    if (Math.random() < dt * 10) spawn(v3.copy(this.spring).setY(this.spring.y + 0.5), { x: (Math.random() - 0.5) * 1.5, y: 2.5, z: (Math.random() - 0.5) * 1.5 }, { color: 0xcfeeff, life: 0.7, size: 0.3 });
    // words when you first come near each puzzle
    const near = (q, r, dy = 6) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.spring, 9)) G.hintOnce('weir-spring', 'The spring splits its water evenly among the channels that are open. Raise a stone (Terra) in a channel\'s mouth to dam it: while the water presses on a dam, it stands. Three dams at most.', 12);
    if (!S.lamps[0] && near(this.lockC, 9, 8)) G.hintOnce('weir-lock', 'The lock fills from the bottom, and its float rises with the water. Only all of the spring\'s water fills it to the top.', 9);
    if (!S.lamps[1] && near(this.hinge, 12, 8)) G.hintOnce('weir-wheel', 'The wheel winds the drawbridge down while at least half of the water turns it. The channel splits again on the terrace above: half of it spills away.', 10);
    if (!S.lamps[2] && near(this.gateAt, 8, 4)) G.hintOnce('weir-gate', 'A sluice gate. A gust swings it open or shut. Behind it, the flume runs out to the west islet.', 8);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
