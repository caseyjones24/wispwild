// Ringwold, the sixteenth world: a lilac moor of standing stones where every stone ring has a twin. Its rule:
//   what goes into a ring's open face comes out of its twin's open face, the same way round: you, an ember bolt, a
//   splash, a gust. The back of a ring is solid stone. Big rings take you and your spells; the small eye rings take
//   only spells. A spell that comes out of a ring finds the nearest thing it wants in front of the twin.
//   A gust turns a ring that stands on a turntable a quarter turn (unless it goes straight in at the open face);
//   Terra raises a ring that has sunk into the ground.
//   East: a turntable ring in a stone pen faces the back wall; turn it to face the doorway (two gusts) and step through
//   onto the beacon pillar.
//   North: the beacon brazier stands in a walled court with no door; an eye ring outside sends ember in.
//   West: a ring at the west edge leads to the islet `ringW`; there an eye ring sends a gust up the wind spire to the
//   pinwheel that lights the beacon.
//   South-east: a sunk ring; raise it with Terra and step through to the top of the needle (the heart blossom
//   `ring-needle`). South-west: two rings face each other, the endless lane (the feat: three passes in eight seconds).
//   The three beacons ready the Ring Heart (`heart23`). Eight eye rings round the Ringhorn's home are for its fight.
// State key `ring` ({ lamps: [..], turns: { ringIndex: quarter turns }, raised }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const BIG = { R: 2.4, T: 0.38, H: 2.45 }, EYE = { R: 0.95, T: 0.18, H: 2.3 }, SINK = 5.2, TURN_T = 0.6, RAISE_T = 1.6, LANE_T = 8;
const v3 = new THREE.Vector3(), vA = new THREE.Vector3(), vP = new THREE.Vector3();
const rotXZ = (x, z, a) => [x * Math.cos(a) + z * Math.sin(a), -x * Math.sin(a) + z * Math.cos(a)]; // turns a direction of yaw y to yaw y + a

export class Ring {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.ring = st.ring || {}; const S = st.ring; S.lamps = S.lamps || [0, 0, 0]; S.turns = S.turns || {};
    this.t = 0; this.rings = []; this.courts = []; this.wanted = []; this.wheels = []; this.lamps = []; this.lane = []; this.pc = null;
    const lv = this.lv = (o) => { o.userData.level = 'ring'; s.add(o); return o; };
    this.stoneM = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a96b0, flatShading: true })); this.darkM = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4a5c, flatShading: true }));
    this.mossM = patchLit(new THREE.MeshLambertMaterial({ color: 0x9aa86a, flatShading: true })); this.woodM = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }));
    const snap = this.snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; };
    // ----- east: the beacon pillar, and a turntable ring in a pen that faces the wrong way -----
    { const E = snap(P('ring', 36, -6)), top = this.pillar(E, 4.2, 14), pen = snap(P('ring', 20, -6)); this.pen(pen, 3.6, 5.5);
      const a = this.addRing(pen, Math.PI / 2, { turn: true }), b = this.addRing(top.clone().add(v3.set(-2.6, 0, 0)), Math.PI / 2, {}); this.link(a, b, 0xffb060); this.penRing = a;
      this.lamp(0, top.clone(), 'touch'); }
    // ----- north: the walled court with no door; an eye ring outside, its twin inside -----
    { const N = snap(P('ring', 0, -36)); this.court(N, 6.5, 12); this.lamp(1, N.clone(), 'fire'); this.courtC = N;
      const a = this.addRing(snap(P('ring', 0, -22)), 0, { eye: true }), b = this.addRing(N.clone().add(v3.set(0, 0, 4.6)), Math.PI, { eye: true, wall: 1.9, h: 3.2 }); this.link(a, b, 0xff7aa8); this.northEye = a; }
    // ----- west: a ring to the islet; there an eye sends a gust up the wind spire -----
    { const isl = ISLANDS.find((i) => i.id === 'ringW'), W = this.wIslet = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz));
      const a = this.addRing(snap(P('ring', -36, 6)), Math.PI / 2, {}), b = this.addRing(snap(W.clone().add(v3.set(5, 0, 3))), -Math.PI / 2, {}); this.link(a, b, 0x5ae0d0); this.westRing = a; this.isleRing = b;
      const top = this.pillar(snap(W.clone().add(v3.set(-4, 0, -2))), 2.3, 9); this.spireTop = top;
      this.lamp(2, top.clone().add(v3.set(0, 0, 1.0)), 'wind'); this.wheel(top.clone().add(v3.set(-0.9, 0, -0.7)), 2);
      const ea = this.addRing(snap(W.clone().add(v3.set(2, 0, -5))), 0, { eye: true }), eb = this.addRing(top.clone().add(v3.set(1.3, 0, -0.7)), -Math.PI / 2, { eye: true, h: 1.5 }); this.link(ea, eb, 0x8ac8ff); this.isleEye = ea; }
    // ----- south-east: the needle and a ring sunk in the heath -----
    { const Nd = snap(P('ring', 30, 28)), top = this.pillar(Nd, 3.2, 16); this.needleTop = top;
      const a = this.addRing(snap(P('ring', 16, 34)), -Math.PI / 2, { sunk: true }), b = this.addRing(top.clone().add(v3.set(-2.0, 0, 0)), Math.PI / 2, {}); this.link(a, b, 0xffe070); this.sunk = a;
      const Q = G.quests, bp = top.clone().add(v3.set(0.6, 0, 0)); Q.blossoms['ring-needle'] = new Blossom('ring-needle', 'ring', bp.clone().setY(bp.y + 1.3), s); Q.summits.push(new Summit('ring-needle', bp, 2.2)); Q.all = Object.values(Q.blossoms); }
    // ----- south-west: the endless lane -----
    { const a = this.addRing(snap(P('ring', -21, 22)), Math.PI / 2, { tag: 'lane' }), b = this.addRing(snap(P('ring', -9, 22)), -Math.PI / 2, { tag: 'lane' }); this.link(a, b, 0xb08aff); this.laneA = a; }
    // ----- the Ringhorn's home: four eyes outside, their twins inside on the far side, facing in -----
    { const H0 = this.arenaC = snap(P('ring', -20, -18)); this.arena = [];
      for (let k = 0; k < 4; k++) { const a = k * Math.PI / 2 + Math.PI / 4, d = new THREE.Vector3(Math.sin(a), 0, Math.cos(a));
        const o = this.addRing(snap(H0.clone().addScaledVector(d, 15)), a, { eye: true }), i = this.addRing(snap(H0.clone().addScaledVector(d, -5.5)), a, { eye: true }); this.link(o, i, 0xd8c8ff); this.arena.push(o, i); } }
    // what a spell wants on the far side of a ring: the beacons it can light, the Ringhorn's back
    this.wanted.push((kind) => kind === 'fire' ? this.lamps.filter((l) => !l.lamp.lit && l.how !== 'wind').map((l) => l.lamp.top) : []);
    this.wanted.push((kind) => { const g = this.G.guardians?.by?.ring; return g && g.awake && (kind === 'fire' || kind === 'water') ? [g.backPoint()] : []; });
    // ----- the heart, scatter, foes -----
    this.heart = new Heart(P('ring', 0, -2), s, 1); this.heart.mat.color.setHex(0xb8a8ff);
    const R = mulberry(2939), keep = [[0, 38], [0, -2], [36, -6], [20, -6], [0, -36], [0, -22], [-36, 6], [-21, 22], [-9, 22], [-15, 22], [30, 28], [16, 34], [-20, -18], [-6, 40], [-10, 40], [-2, 44], [6, 40]];
    const heath = patchLit(new THREE.MeshLambertMaterial({ color: 0xa08ab8, flatShading: true }));
    for (let i = 0; i < 46; i++) { const a = R() * 6.283, dd = 8 + R() * 34, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 9) || Math.hypot(lx + 20, lz + 18) < 17) continue;
      const p = snap(P('ring', lx, lz)), g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = R() * 6.283;
      if (R() < 0.5) { const h = 1.6 + R() * 2.6, m = new THREE.Mesh(new THREE.BoxGeometry(0.9 + R() * 0.5, h, 0.6 + R() * 0.3), R() < 0.5 ? this.stoneM : this.darkM); m.position.y = h / 2 - 0.2; m.rotation.z = (R() - 0.5) * 0.2; g.add(m); colliders.push({ x: p.x, z: p.z, r: 0.8, top: p.y + h - 0.2 }); } // a standing stone
      else for (let k = 0; k < 5; k++) { const b = new THREE.Mesh(new THREE.IcosahedronGeometry(0.4 + R() * 0.25, 0), heath); b.position.set((R() - 0.5) * 2.2, 0.22, (R() - 0.5) * 2.2); b.scale.y = 0.6; g.add(b); } } // heather
    const foes = [[16, 16, 0], [-14, 8, 0], [14, -18, 1], [-32, -4, 0], [26, -24, 1], [10, 6, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('ring', x, z, 3), s, 'ring') : new Gloomling(P('ring', x, z), s, 'ring'); g.obj.userData.level = 'ring'; return g; });
    G.gloomlings.push(...foes);
  }
  // ----- parts -----
  // a ring standing on `base`, its open face toward yaw. o.eye: a small ring for spells only (o.wall: mounted on a wall
  // this far behind it, else on a post); o.turn: on a turntable; o.sunk: sunk in the ground until Terra raises it
  addRing(base, yaw, o = {}) {
    const big = !o.eye, D = big ? BIG : EYE, H = o.h ?? D.H, g = this.lv(new THREE.Group()), lift = new THREE.Group(); g.add(lift); g.position.copy(base);
    const tor = new THREE.Mesh(new THREE.TorusGeometry(D.R, D.T, 8, big ? 32 : 20), this.stoneM); tor.position.y = H; tor.castShadow = true; lift.add(tor);
    const film = new THREE.Mesh(new THREE.CircleGeometry(D.R - D.T * 0.3, 28), new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, opacity: 0.42, depthWrite: false })); film.position.set(0, H, 0.03); lift.add(film);
    const back = new THREE.Mesh(new THREE.CircleGeometry(D.R - D.T * 0.3, 28), this.darkM); back.rotation.y = Math.PI; back.position.set(0, H, -0.05); lift.add(back);
    const runeM = new THREE.MeshBasicMaterial({ color: 0xffffff }), nr = big ? 8 : 4; for (let k = 0; k < nr; k++) { const a = k / nr * 6.283, m = new THREE.Mesh(new THREE.BoxGeometry(big ? 0.22 : 0.12, big ? 0.22 : 0.12, 0.08), runeM); m.position.set(Math.cos(a) * D.R, H + Math.sin(a) * D.R, D.T * 0.85); m.rotation.z = a; lift.add(m); }
    if (big) for (const e of [-1, 1]) { const f = new THREE.Mesh(new THREE.BoxGeometry(1.0, 0.9, 1.1), this.stoneM); f.position.set(e * D.R * 0.72, 0.42, 0); lift.add(f); }
    else if (o.wall) { const br = new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.3, o.wall), this.darkM); br.position.set(0, H, -o.wall / 2); lift.add(br); }
    else { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.24, H - D.R, 6), this.stoneM); post.position.y = (H - D.R) / 2; lift.add(post); }
    if (o.turn && !o.bare) { const tt = new THREE.Mesh(new THREE.CylinderGeometry(D.R + 0.6, D.R + 0.8, 0.3, 20), this.darkM); tt.position.y = 0.1; g.add(tt); }
    const glow = glowSprite(0xffffff, 0.01, 0.5); glow.position.y = H; lift.add(glow);
    const r = { i: this.rings.length, big, D, H, base: base.clone(), yaw, g, lift, film, runeM, glow, turn: !!o.turn, sunk: o.sunk ? 1 : 0, sinkable: !!o.sunk, twin: -1, col: 0xffffff, tag: o.tag || null,
      c: new THREE.Vector3(), n: new THREE.Vector3(), rv: new THREE.Vector3(), cols: [], turnT: 0, from: yaw, to: yaw, raiseT: 0 };
    if (big) r.cols = [-1, 1].map(() => { const c = { x: 0, z: 0, r: 0.6, top: 0 }; colliders.push(c); return c; });
    else if (!o.wall) colliders.push({ x: base.x, z: base.z, r: 0.32, top: base.y + H - D.R });
    this.rings.push(r); this.place(r); return r;
  }
  place(r) { r.n.set(Math.sin(r.yaw), 0, Math.cos(r.yaw)); r.rv.set(Math.cos(r.yaw), 0, -Math.sin(r.yaw)); r.c.copy(r.base).setY(r.base.y + r.H - r.sunk * SINK); r.g.rotation.y = r.yaw; r.lift.position.y = -r.sunk * SINK;
    r.cols.forEach((c, k) => { const e = k ? 1 : -1; c.x = r.base.x + r.rv.x * e * (r.D.R + 0.05); c.z = r.base.z + r.rv.z * e * (r.D.R + 0.05); c.top = r.base.y + r.H + 1.2 - r.sunk * SINK; }); }
  link(a, b, col) { a.twin = b.i; b.twin = a.i; for (const r of [a, b]) { r.col = col; r.film.material.color.setHex(col); r.runeM.color.setHex(col); r.glow.material.color.setHex(col); } }
  open(r) { const b = this.rings[r.twin]; return !!b && r.sunk < 0.02 && b.sunk < 0.02 && r.turnT <= 0 && b.turnT <= 0; }
  // a tall stone column with a flat mossy top you can stand on; returns the middle of the top
  pillar(c, r, h) { const g = this.lv(new THREE.Group()); g.position.copy(c);
    const col = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.96, r * 1.12, h + 3, 12, 4), this.stoneM); col.position.y = (h - 3) / 2; col.castShadow = true; g.add(col);
    { const pa = col.geometry.attributes.position, R2 = mulberry(Math.round(c.x * 7 + c.z * 13)); for (let i = 0; i < pa.count; i++) { const q = 1 + (R2() - 0.5) * 0.12; pa.setX(i, pa.getX(i) * q); pa.setZ(i, pa.getZ(i) * q); } col.geometry.computeVertexNormals(); }
    const cap = new THREE.Mesh(new THREE.CylinderGeometry(r * 1.0, r * 0.95, 0.5, 12), this.mossM); cap.position.y = h - 0.2; g.add(cap);
    this.G.platforms.push({ x: c.x, z: c.z, r, top: c.y + h, bottom: c.y - 3, solid: true }); colliders.push({ x: c.x, z: c.z, r, top: c.y + h, camOnly: true });
    return c.clone().setY(c.y + h); }
  // a round stone pen with one doorway, to the west
  pen(c, r, h) { const g = this.lv(new THREE.Group()); g.position.copy(c); const gap = 0.42;
    const wall = new THREE.Mesh(new THREE.CylinderGeometry(r, r, h, 24, 1, true, -Math.PI / 2 + gap, Math.PI * 2 - gap * 2), this.stoneM); wall.material = this.stoneM.clone(); wall.material.side = THREE.DoubleSide; wall.position.y = h / 2 - 0.3; g.add(wall);
    for (let k = 0; k <= 22; k++) { const th = -Math.PI / 2 + gap + k / 22 * (Math.PI * 2 - gap * 2); colliders.push({ x: c.x + Math.sin(th) * r, z: c.z + Math.cos(th) * r, r: 0.45, top: c.y + h - 0.3 }); }
    for (const e of [-1, 1]) { const th = -Math.PI / 2 + e * gap, p = new THREE.Mesh(new THREE.BoxGeometry(0.7, h + 0.6, 0.7), this.darkM); p.position.set(Math.sin(th) * r, h / 2, Math.cos(th) * r); g.add(p); } }
  // a round walled court with no door: spells hit the wall
  court(c, r, h, mat) { const g = this.lv(new THREE.Group()); g.position.copy(c); const m = mat || this.stoneM.clone(); m.side = THREE.DoubleSide;
    const wall = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.04, h + 1, 28, 1, true), m); wall.position.y = (h - 1) / 2; wall.castShadow = !mat; g.add(wall);
    if (!mat) { const rim = new THREE.Mesh(new THREE.TorusGeometry(r, 0.35, 6, 28), this.darkM); rim.rotation.x = Math.PI / 2; rim.position.y = h; g.add(rim); const band = rim.clone(); band.position.y = h * 0.45; band.scale.setScalar(1.02); g.add(band);
      for (let k = 0; k < 8; k++) { const a = (k + 0.5) / 8 * 6.283, bt = new THREE.Mesh(new THREE.BoxGeometry(1.1, h * 0.8, 1.0), this.stoneM); bt.position.set(Math.sin(a) * (r + 0.45), h * 0.4 - 0.4, Math.cos(a) * (r + 0.45)); bt.rotation.y = a; bt.castShadow = true; g.add(bt); } } // buttresses
    const n = Math.ceil(r * 6.283 / 1.1); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.sin(a) * r, z: c.z + Math.cos(a) * r, r: 0.6, top: c.y + h }); }
    const ct = { c: c.clone(), r, top: c.y + h, base: c.y, g }; this.courts.push(ct); return ct; }
  // a beacon brazier; how: 'touch' (walk up to it, or fire), 'fire', 'wind' (only its pinwheel lights it)
  lamp(i, pos, how) { const b = new Brazier('ring' + i, pos, this.G.scene); b.obj.userData.level = 'ring'; this.lamps[i] = { i, pos: pos.clone(), how, lamp: b }; }
  // a pinwheel on a mast; a gust within 5 spins it, and it lights lamp `li`
  wheel(pos, li) { const g = this.lv(new THREE.Group()); g.position.copy(pos); const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.14, 2.2, 6), this.woodM); mast.position.y = 1.1; g.add(mast);
    const hub = new THREE.Group(); hub.position.y = 2.2; g.add(hub); const sail = patchLit(new THREE.MeshLambertMaterial({ color: 0xe8e0f0, side: THREE.DoubleSide }));
    for (let k = 0; k < 4; k++) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.06, 1.1, 0.45), sail); b.position.y = 0.6; const arm = new THREE.Group(); arm.rotation.x = k * Math.PI / 2; arm.add(b); hub.add(arm); }
    this.wheels.push({ pos: pos.clone().setY(pos.y + 2.2), hub, li, spin: 0, spun: false }); }
  spinWheel(w) { const G = this.G; w.spin = 6; sfx('windmill'); if (!w.spun) { w.spun = true; this.lightLamp(w.li); } }
  turnRing(r) { const G = this.G, S = G.state.ring; r.from = r.yaw; r.to = r.yaw + Math.PI / 2; r.turnT = TURN_T; sfx('windmill'); sfx('thud'); rumble(0.4, 0.3, 120);
    burst(r.base.clone().setY(r.base.y + 0.4), { n: 24, color: 0xd8d0e0, speed: 4, life: 0.5, size: 0.4, flat: true }); S.turns[r.i] = ((S.turns[r.i] || 0) + 1) % 4;
    G.hintOnce('ring-turn', 'A gust turns a ring on a turntable a quarter turn. Only its glowing face is open.', 7); G.save(); }
  raise(r, quiet) { const G = this.G; if (quiet) { r.sunk = 0; this.place(r); return; } r.raiseT = RAISE_T; G.state.ring.raised = 1; sfx('thud'); rumble(0.8, 0.6, 600); G.shake(0.4);
    G.hintOnce('ring-raise', 'The ring rises out of the heath.', 5); G.save(); }
  lightLamp(i) { const G = this.G, S = G.state.ring, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xd8c8ff, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Ringwold &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Ring Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Ring Heart', 14); }
    G.save(); }
  // ----- carrying things through -----
  // a point (and a velocity) from A's open face to B's: the same offset and the same way round
  carry(A, B, p, vel) { const a = B.yaw + Math.PI - A.yaw, [x, z] = rotXZ(p.x - A.c.x, p.z - A.c.z, a); p.set(B.c.x + x, B.c.y + (p.y - A.c.y), B.c.z + z);
    if (vel) { const [vx, vz] = rotXZ(vel.x, vel.z, a); vel.x = vx; vel.z = vz; } return a; }
  // does the path p0 to p1 go in at A's open face, within `rad` of its middle?
  cross(A, p0, p1, rad) { const n = A.n, w0 = (p0.x - A.c.x) * n.x + (p0.z - A.c.z) * n.z, w1 = (p1.x - A.c.x) * n.x + (p1.z - A.c.z) * n.z; if (!(w0 > 0 && w1 <= 0)) return null;
    const t = w0 / (w0 - w1), q = new THREE.Vector3(p0.x + (p1.x - p0.x) * t, p0.y + (p1.y - p0.y) * t, p0.z + (p1.z - p0.z) * t), u = (q.x - A.c.x) * A.rv.x + (q.z - A.c.z) * A.rv.z;
    return Math.hypot(u, q.y - A.c.y) < rad ? { t, q } : null; }
  // the stone back of a ring (and an eye, and a ring that is shut) stops you
  block(A, p0, p1, both) { if (A.turnT > 0 || A.raiseT > 0 || A.sunk > 0.5) return; const n = A.n, w0 = (p0.x - A.c.x) * n.x + (p0.z - A.c.z) * n.z, w1 = (p1.x - A.c.x) * n.x + (p1.z - A.c.z) * n.z;
    const fromBack = w0 < 0 && w1 >= -0.06, fromFront = both && w0 > 0 && w1 <= 0.06; if (!fromBack && !fromFront) return;
    const u = (p1.x - A.c.x) * A.rv.x + (p1.z - A.c.z) * A.rv.z; if (Math.hypot(u, p1.y - A.c.y) > A.D.R + 0.3) return;
    const pl = this.G.player, side = fromBack ? -1 : 1, push = side * 0.08 - w1; pl.pos.x += n.x * push; pl.pos.z += n.z * push; const vn = pl.vel.x * n.x + pl.vel.z * n.z; if (vn * side < 0) { pl.vel.x -= n.x * vn; pl.vel.z -= n.z * vn; } }
  walkThrough(A) { const G = this.G, pl = G.player, B = this.rings[A.twin], p = vP.set(pl.pos.x, pl.pos.y + 0.9, pl.pos.z);
    burst(A.c, { n: 30, color: A.col, speed: 5, life: 0.5, size: 0.45 }); const a = this.carry(A, B, p, pl.vel); p.addScaledVector(B.n, 0.25);
    pl.pos.set(p.x, p.y - 0.9, p.z); pl.yaw += a; G.cam.yaw += a; pl.standingOn = null; pl.grounded = false; G.snapCamera?.();
    burst(B.c, { n: 30, color: A.col, speed: 5, life: 0.5, size: 0.45 }); sfx('wisp'); rumble(0.3, 0.2, 80);
    if (A.tag === 'lane') { this.lane.push(G.time); this.lane = this.lane.filter((t) => G.time - t < LANE_T); if (this.lane.length >= 3) this.looped = G.time; }
    G.hintOnce('ring-walk', 'In at one ring, out of its twin, the same way round. Spells go through too.', 7); }
  sendThrough(b, A, q, kind, dt) { const G = this.G, B = this.rings[A.twin], p = q.clone(); burst(A.c, { n: 14, color: A.col, speed: 4, life: 0.4, size: 0.35 });
    this.carry(A, B, p, b.vel); p.addScaledVector(B.n, 0.2); const t = b.side ? null : this.aimOut(B, kind);
    if (t) { if (kind === 'fire') { const sp = b.vel.length(); b.vel.copy(t).sub(p).normalize().multiplyScalar(sp); } else { const dx = t.x - p.x, dz = t.z - p.z, T = Math.max(0.3, Math.hypot(dx, dz) / 20); b.vel.set(dx / T, (t.y - p.y + 13 * T * T) / T, dz / T); } }
    b.pos.copy(p).addScaledVector(b.vel, -dt); b.ringT = G.time; b.ringed = (b.ringed || 0) + 1; b.life = Math.max(b.life, kind === 'fire' ? 1.2 : 2.5);
    burst(B.c, { n: 14, color: A.col, speed: 4, life: 0.4, size: 0.35 }); G.hintOnce('ring-spell', 'Your spell went in one ring and out of its twin.', 6); }
  // the best thing a spell of this kind wants in front of a ring's open face
  aimOut(B, kind) { let best = null, bs = -1e9; const take = (p) => { const dx = p.x - B.c.x, dz = p.z - B.c.z, d = Math.hypot(dx, dz); if (d > 30 || d < 0.4) return; const dot = (dx * B.n.x + dz * B.n.z) / d;
      if (dot < 0.72 || Math.abs(p.y - B.c.y) > d * 0.8 + 2) return; const sc = dot - d / 60; if (sc > bs) { bs = sc; best = p.clone(); } };
    for (const w of this.wanted) for (const p of w(kind, B)) take(p); // a wanted list can name the one ring it is for (B)
    for (const g of this.G.gloomlings) if (!g.dead && g.isle === 'ring') take(vA.set(g.pos.x, g.pos.y + 0.8, g.pos.z));
    return best; }
  // what a gust out of B would touch; `aim`: only the things worth aiming a gust at
  gustTargets(B, aim) { const out = [], front = (p, reach, dy = 3) => { const dx = p.x - B.c.x, dz = p.z - B.c.z, d = Math.hypot(dx, dz) || 0.01; return d < reach && Math.abs(p.y - B.c.y) < dy && (d < 1.2 || (dx * B.n.x + dz * B.n.z) / d > 0.55); };
    for (const w of this.wheels) if ((!aim || !w.spun) && front(w.pos, 7)) out.push(() => this.spinWheel(w));
    const g = this.G.guardians?.by?.ring; if (g?.awake && front(g.hitSphere(), 11, 4)) out.push(() => g.windHit(B));
    if (!aim) { for (const r of this.rings) if (r !== B && r.turn && r.turnT <= 0 && front(r.c, 11, 5)) out.push(() => this.turnRing(r));
      for (const gl of this.G.gloomlings) if (!gl.dead && gl.isle === 'ring' && front(gl.pos, 10, 4)) out.push(() => gl.damage(1, B.c, this.G, 12)); }
    return out; }
  gustOut(A, B) { const G = this.G, n = B.n; burst(A.c, { n: 16, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.35 });
    for (let i = 0; i < 30; i++) spawn(v3.set(B.c.x + (Math.random() - 0.5) * B.D.R, B.c.y + (Math.random() - 0.5) * B.D.R, B.c.z + (Math.random() - 0.5) * B.D.R), { x: n.x * (12 + Math.random() * 8), y: (Math.random() - 0.5) * 2, z: n.z * (12 + Math.random() * 8) }, { color: 0xcff6ff, life: 0.5, size: 0.35 });
    for (const f of this.gustTargets(B, false)) f(); G.hintOnce('ring-gust', 'The gust went in one ring and out of its twin.', 6); }
  // ----- hooks -----
  wallHit(pos) { for (const ct of this.courts) { const d = Math.hypot(pos.x - ct.c.x, pos.z - ct.c.z); if (Math.abs(d - ct.r) < 0.7 && pos.y < ct.top + 0.3 && pos.y > ct.base - 1) return true;
      if (ct.dome && pos.y > ct.top && Math.abs(Math.hypot(d, pos.y - ct.top) - ct.r) < 0.6) return true; } // a glass dome over it
    for (const A of this.rings) { if (A.sunk > 0.5) continue; const w = (pos.x - A.c.x) * A.n.x + (pos.z - A.c.z) * A.n.z, u = (pos.x - A.c.x) * A.rv.x + (pos.z - A.c.z) * A.rv.z;
      if (Math.abs(w) < 0.45 && (w < 0 || !this.open(A)) && Math.hypot(u, pos.y - A.c.y) < A.D.R) return true; }
    return false; }
  fireAt(pos, r) { const G = this.G; if (G.level !== 'ring') return false;
    for (const l of this.lamps) if (!l.lamp.lit && l.how !== 'wind' && l.lamp.top.distanceTo(pos) < r + 1.2) { this.lightLamp(l.i); return true; }
    return this.wallHit(pos); }
  waterAt() { return false; }
  solidHit(pos) { return this.G.level === 'ring' && this.wallHit(pos); }
  gust(pl, f) { const G = this.G; if (G.level !== 'ring') return; const reach = G.state.evo?.gale ? 15 : 11, py = pl.pos.y + 1;
    let thru = null, td = 1e9; // straight in at an open face: it comes out of the twin
    for (const A of this.rings) { if (!this.open(A)) continue; const dx = A.c.x - pl.pos.x, dz = A.c.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > reach || d < 0.6 || Math.abs(A.c.y - py) > 3.5) continue;
      if (-(dx * A.n.x + dz * A.n.z) < d * 0.5 || (dx * f.x + dz * f.z) / d < 0.85) continue; if (d < td) { td = d; thru = A; } }
    if (thru) { this.gustOut(thru, this.rings[thru.twin]); return; }
    let best = null, bd = 1e9; for (const r of this.rings) { if (!r.turn || r.turnT > 0) continue; const dx = r.base.x - pl.pos.x, dz = r.base.z - pl.pos.z, d = Math.hypot(dx, dz) || 0.01; if (d < reach && Math.abs(r.base.y - pl.pos.y) < 5 && (d < 3 || (dx * f.x + dz * f.z) / d > 0.5) && d < bd) { bd = d; best = r; } }
    if (best) this.turnRing(best);
    for (const w of this.wheels) { const dx = w.pos.x - pl.pos.x, dz = w.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 0.01; if (d < 5 && Math.abs(w.pos.y - py) < 3 && (d < 1.5 || (dx * f.x + dz * f.z) / d > 0.4)) this.spinWheel(w);
      else if (!w.spun && d < 9 && w.pos.y - py > 3) G.hintOnce('ring-high', 'The wind cannot climb that high on its own. A ring could carry it up.', 7); } }
  terraAt(t) { const G = this.G; if (G.level !== 'ring') return false; for (const r of this.rings) if (r.sinkable && r.sunk > 0.5 && r.raiseT <= 0 && Math.hypot(t.x - r.base.x, t.z - r.base.z) < 3.5) { this.raise(r); return true; } return false; }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'ring') return; const pl = G.player, kind = wantFire ? 'fire' : wantWater ? 'water' : G.spells.kind;
    if (kind === 'terra') for (const r of this.rings) if (r.sinkable && r.sunk > 0.5 && r.raiseT <= 0) consider(r.base.clone(), 0.5);
    if (wantFire) for (const l of this.lamps) if (!l.lamp.lit && l.how === 'touch' && Math.abs(l.lamp.top.y - pl.pos.y) < 4) consider(l.lamp.top.clone(), 0.1);
    for (const A of this.rings) { if (!this.open(A)) continue; const dx = A.c.x - pl.pos.x, dz = A.c.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 1 || -(dx * A.n.x + dz * A.n.z) < d * 0.5) continue; // you stand before its open face
      const B = this.rings[A.twin], out = kind === 'gale' ? this.gustTargets(B, true).length > 0 : (kind === 'fire' || kind === 'water') && this.aimOut(B, kind); if (out) consider(A.c.clone(), 0.35); } }
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  restore() { const G = this.G, S = G.state.ring; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length);
    for (const w of this.wheels) if (S.lamps[w.li]) w.spun = true;
    for (const [k, n] of Object.entries(S.turns)) { const r = this.rings[+k]; if (r?.turn) { r.yaw += n * Math.PI / 2; this.place(r); } }
    if (S.raised) for (const r of this.rings) if (r.sinkable) this.raise(r, true); }
  // ----- the frame -----
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G);
    if (G.level !== 'ring') { this.pc = null; return; }
    for (const r of this.rings) {
      if (r.turnT > 0) { r.turnT = Math.max(0, r.turnT - dt); const k = 1 - r.turnT / TURN_T, e = k * k * (3 - 2 * k); r.yaw = r.from + (r.to - r.from) * e; if (r.turnT <= 0) r.yaw = Math.atan2(Math.sin(r.to), Math.cos(r.to)); this.place(r); }
      if (r.raiseT > 0) { r.raiseT = Math.max(0, r.raiseT - dt); r.sunk = r.raiseT / RAISE_T; this.place(r); if (Math.random() < dt * 30) spawn(v3.set(r.base.x + (Math.random() - 0.5) * 5, r.base.y + 0.3, r.base.z + (Math.random() - 0.5) * 5), { x: 0, y: 3, z: 0 }, { color: 0xa89878, life: 0.6, size: 0.45 }); }
      const op = this.open(r); r.film.material.opacity = op ? 0.38 + Math.sin(this.t * 3 + r.i) * 0.08 : 0.1; r.glow.scale.setScalar(op ? (r.big ? 4.5 : 2.2) : 0.01);
      if (op && Math.random() < dt * (r.big ? 5 : 2) && r.c.distanceToSquared(G.player.pos) < 1600) { const a = Math.random() * 6.283, rr = Math.random() * r.D.R * 0.8; // motes drift out of the open face
        spawn(v3.set(r.c.x + r.rv.x * Math.cos(a) * rr, r.c.y + Math.sin(a) * rr, r.c.z + r.rv.z * Math.cos(a) * rr), { x: r.n.x * 1.5, y: 0.2, z: r.n.z * 1.5 }, { color: r.col, life: 1.2, size: 0.25 }); } }
    for (const w of this.wheels) { if (w.spin > 0) w.spin = Math.max(0, w.spin - dt); w.hub.rotation.x += dt * (w.spin > 0 ? 14 : w.spun ? 1.5 : 0); }
    // you: through an open face, stopped by a stone back or an eye
    const pl = G.player, now = v3.set(pl.pos.x, pl.pos.y + 0.9, pl.pos.z);
    if (this.pc && !G.ray?.riding && this.pc.distanceTo(now) < 4) for (const A of this.rings) {
      if (A.big && this.open(A) && this.cross(A, this.pc, now, A.D.R + 0.1)) { this.walkThrough(A); break; }
      this.block(A, this.pc, now, !A.big || !this.open(A)); }
    this.pc = (this.pc || new THREE.Vector3()).set(pl.pos.x, pl.pos.y + 0.9, pl.pos.z);
    // ember bolts and splashes: caught on the way in, before they move
    const sp = G.spells; for (const [list, kind] of [[sp.bolts, 'fire'], [sp.splashes, 'water']]) for (const b of list) { if (b.ringT && G.time - b.ringT < 0.05) continue;
      const gr = kind === 'water' ? 26 : 0, p1 = vP.set(b.pos.x + b.vel.x * dt, b.pos.y + (b.vel.y - gr * dt) * dt, b.pos.z + b.vel.z * dt);
      for (const A of this.rings) { if (!this.open(A)) continue; const h = this.cross(A, b.pos, p1, A.D.R - 0.05); if (h) { this.sendThrough(b, A, h.q, kind, dt); break; } } }
    // the east beacon: walk up to it
    for (const l of this.lamps) if (l.how === 'touch' && !l.lamp.lit && Math.hypot(pl.pos.x - l.pos.x, pl.pos.z - l.pos.z) < 2.6 && Math.abs(pl.pos.y - l.pos.y) < 2.5) this.lightLamp(l.i);
    if (Math.random() < dt * 3) { const a = Math.random() * 6.283, d = Math.random() * 30, p = pl.pos; spawn(v3.set(p.x + Math.cos(a) * d, p.y + 1 + Math.random() * 4, p.z + Math.sin(a) * d), { x: 0.4, y: 0.3, z: 0.2 }, { color: 0xd8c8ff, life: 2.5, size: 0.12 }); }
  }
}

function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
