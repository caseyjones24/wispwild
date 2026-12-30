// The giant on the sun. She is far too big to hurt, but she can't help grabbing, and a hand that is holding something can't hit you. So you
// fill her hands: Terra under a falling palm jams it on the stone, and you run up the arm; water and then wind freezes the arm that
// sweeps the floor, and a ground pound shatters it; fire in an open hand makes it close, and the hot air out of the fist carries you up. Each
// way ends with a piece torn out of her crown, and you slam it home in the shell of the sun (`socket`). Three pieces is her first part.
// Level `shell`; saved as `shell` { n: how many are home }. Test: tools/gianttest.js.
import * as THREE from 'three';
import { P, groundAt, ramps } from './world.js';
import { glowSprite, lightBeam, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { gloomMat, sulkEye } from './entities.js';
import { shiny } from './shaders.js';
import { egg, tube, lathe } from './beasts.js';
import { chunk } from './road.js';
import { Land } from './land.js';

const v = new THREE.Vector3(), w = new THREE.Vector3(), up = new THREE.Vector3(0, 1, 0), TAU = Math.PI * 2, clamp = (x, a, b) => Math.max(a, Math.min(b, x)), wrap = (a) => Math.atan2(Math.sin(a), Math.cos(a)), ease = (k) => k * k * (3 - 2 * k);
const SHOULDER = { x: 24, y: 35, z: -62 }, HOLES = [[-17, 10], [17, 10], [0, -14]], PIECES = 13, NEED = 3;
const STUCK_T = 15, ICE_T = 11, FIST_T = 11, HOT_R = 9.5, HOT_TOP = 58, PALM = 1.9; // seconds she is held, and the hot air over her fist
const SAY = { slam: 'Her hand\'s coming down! Put a rock under it!', stuck: 'It\'s stuck! Quick, run up her arm!', sweep: 'She\'s going to wipe us off like crumbs! Water, then wind!', ice: 'She\'s frozen solid! Smash it!', grab: 'She wants to grab something. Throw her some fire!', fist: 'She\'s got hold of it! Look at the hot air coming out!', learned: 'She\'s not falling for that again!', got: 'We\'ve got one! Slam it into a hole!' };

// one of her hands: a long palm, four fingers of three bones, a thumb. s is 1 for her left
export function handShape(add, par, mat, s) {
  const h = new THREE.Group(), fs = []; par.add(h); add(egg(5.6, PALM, 6.6, (q) => { const x = q.x; q.x *= 0.86 + q.z * 0.024; q.y += Math.cos(x * 1.05) * 0.16 * (q.y > 0 ? 1 : 0) * clamp(q.z / 5, 0, 1); }, 34, 3), h, mat);
  for (let i = 0; i < 4; i++) { const x = (i - 1.5) * 2.75, L = [5.2, 5.9, 5.6, 4.4][s > 0 ? i : 3 - i], r = 1.28; const a = new THREE.Group(), b = new THREE.Group(), c = new THREE.Group(); a.position.set(x, 0.1, 5.4); b.position.z = L; c.position.z = L * 0.72; h.add(a); a.add(b); b.add(c); a.rotation.y = x * 0.03;
    add(tube([[0, -0.1, -2], [0, 0.1, L * 0.45], [0, 0, L + 0.7]], [r * 1.02, r * 0.84, r * 0.93, r * 0.9], 14, 26), a, mat); add(tube([[0, 0, -0.7], [0, 0.06, L * 0.36], [0, 0, L * 0.72 + 0.6]], [r * 0.92, r * 0.76, r * 0.82, r * 0.78], 14, 24), b, mat); add(tube([[0, 0, -0.6], [0, 0.04, L * 0.3], [0, -0.12, L * 0.62]], [r * 0.8, r * 0.7, r * 0.66, r * 0.56], 14, 18), c, mat); /* the bones overlap, so a finger reads as one long shape */ fs.push({ a, b, c }); }
  const a = new THREE.Group(), b = new THREE.Group(); a.position.set(-s * 4.4, -0.2, -1.6); b.position.z = 4.6; h.add(a); a.add(b); add(tube([[0, 0, -2.4], [0, 0.1, 2.2], [0, 0, 5.3]], [2.1, 1.5, 1.28, 1.2], 14, 26), a, mat); add(tube([[0, 0, -0.7], [0, 0.05, 1.8], [0, -0.1, 3.8]], [1.22, 1, 0.92, 0.74], 14, 18), b, mat); return { h, f: fs, th: { a, b }, s };
}
export function curlHand(H, c, t, open) { // c 0 flat, 1 a fist; open: fingers that have been pried loose, 0 to 1 each, the thumb last
  H.f.forEach((q, i) => { const k = c * (1 - (open ? open[i] : 0)), e = Math.sin(t * 1.6 + i * 0.9 + H.s) * 0.05 * (1 - k); q.a.rotation.x = k * 1.35 + e; q.b.rotation.x = k * 1.65 + e; q.c.rotation.x = k * 1.1 + e; }); const k = c * (1 - (open ? open[4] : 0)); H.th.a.rotation.set(0.25 + k * 0.5, -H.s * (0.95 - k * 1.25), 0, 'YXZ'); H.th.b.rotation.set(k * 0.5, H.s * k * 0.8, 0, 'YXZ');
}
class Arm {
  constructor(B, s) {
    this.B = B; this.s = s; this.mode = 'idle'; this.t = 0; this.pos = new THREE.Vector3(); this.yaw = 0; this.curl = 0.25; this.k = 0; this.roll = 0; this.wet = 0; this.cracks = 0; this.shake = 0; this.spot = new THREE.Vector3();
    const C = B.c, g = this.g = new THREE.Group(); this.S = new THREE.Vector3(C.x + s * SHOULDER.x, C.y + SHOULDER.y, C.z + SHOULDER.z); this.E = new THREE.Vector3(); this.W = new THREE.Vector3(); this.meshes = [];
    const add = (geo, par, mat = B.skin) => { const m = new THREE.Mesh(geo, mat); m.castShadow = true; m.userData.crisp = true; m.frustumCulled = false; par.add(m); this.meshes.push(m); return m; };
    { const H = this.H = handShape(add, g, B.skin, s); this.h = H.h; this.f = H.f; this.th = H.th; }
    // the sleeve: two lengths of dark, folded like a heavy coat, drawn out between shoulder, elbow and wrist
    const sleeve = (r0, r1, seed) => { const o = lathe([[r0, 0], [r0 * 1.04, 0.12], [(r0 * 2 + r1) / 3, 0.3], [(r0 + r1) / 2 * 1.05, 0.5], [(r0 + r1 * 2) / 3, 0.72], [r1, 1]], (q, a, k) => { const n = 1 + Math.sin(a * 5 + k * 5 + seed) * 0.05 + Math.sin(a * 9 - k * 9 + seed * 2) * 0.03; q.x *= n * 1.16; q.z *= n * 0.94; }, 32); return o; };
    this.fore = add(sleeve(4.4, 4.3, s), g, B.coat); this.upper = add(sleeve(4.3, 6.4, s * 2 + 1), g, B.coat); this.wrist = add(tube([[0, -1, 0], [0, 2.5, 0], [0, 5, 0]], [2.9, 2.3, 2.6], 16, 20), g); this.knob = add(egg(4.7, 4.5, 4.7, null, 24), g, B.coat); const pad = add(egg(8, 6.2, 8, null, 28), g, B.coat); pad.position.copy(this.S).y -= 1; this.keepOn = pad;
    this.fire = glowSprite(0xff9a3a, 0.01, 1); g.add(this.fire); this.col = lightBeam(0xff9a40, HOT_TOP, HOT_R); this.col.visible = false; g.add(this.col); this.shade = B.shadow(); g.add(this.shade);
    g.userData.level = 'shell'; B.G.scene.add(g); this.ramps = [5, 4.8, 3.8, 4.8].map((r) => { const q = { a: new THREE.Vector3(), b: new THREE.Vector3(1, 0, 0), w: -1, full: r }; ramps.push(q); return q; }); this.pf = { x: this.S.x, z: this.S.z, r: 6, top: this.S.y + 5.1, bottom: this.S.y + 4.7, solid: true }; B.G.platforms.push(this.pf);
    this.home = new THREE.Vector3(C.x + s * 25, C.y + 17, C.z - 34); this.pos.copy(this.home); this.lump = [];
  }
  get held() { return this.mode === 'stuck' || this.mode === 'ice' || this.mode === 'fist' || this.mode === 'grip'; }
  get free() { return this.mode === 'idle' && this.t > 0.6; }
  set(m) { this.mode = m; this.t = 0; }
  to(x, y, z, k) { this.pos.x += (x - this.pos.x) * k; this.pos.y += (y - this.pos.y) * k; this.pos.z += (z - this.pos.z) * k; }
  dress(mat, coat) { for (const m of this.meshes) m.material = m === this.fore || m === this.upper || m === this.knob || m === this.keepOn ? coat : mat; }
  // is a point on top of this arm
  on(p) { return this.ramps.some((r) => { const dx = r.b.x - r.a.x, dz = r.b.z - r.a.z, t = ((p.x - r.a.x) * dx + (p.z - r.a.z) * dz) / (dx * dx + dz * dz); if (t < -0.02 || t > 1.02) return false; return Math.hypot(p.x - r.a.x - dx * t, p.z - r.a.z - dz * t) < r.full && Math.abs(p.y - r.a.y - (r.b.y - r.a.y) * t) < 2.5 && p.y > this.B.c.y + 1.5; }); }
  release(now) { // she gets it back
    const B = this.B, pl = B.G.player; if (this.mode === 'ice') this.dress(B.skin, B.coat); if (!now && this.on(pl.pos)) { const x = B.c.x - pl.pos.x, z = B.c.z - pl.pos.z, d = Math.hypot(x, z) || 1; Land.fling(pl, x / d * 12, 17, z / d * 12); sfx('gust'); rumble(0.6, 0.6, 250); }
    this.fire.scale.setScalar(0.01); this.col.visible = false; this.shake = 0; this.wet = 0; for (const r of this.ramps) r.w = -1; for (const l of this.lump) l.m.visible = false; this.lump.length = 0; this.set('idle');
  }
  pose(dt) { // everything that hangs from where the hand is
    const B = this.B, s = this.s, sh = this.shake, j = (n) => sh * (Math.sin(this.B.t * 43 + n) + Math.sin(this.B.t * 29 + n * 2)) * 0.12; this.h.position.set(this.pos.x + j(0), this.pos.y + j(1), this.pos.z + j(2)); this.h.rotation.set(this.k, this.yaw, this.roll, 'YXZ'); const c = this.curl;
    curlHand(this.H, c, B.t, this.open);
    this.h.updateMatrixWorld(); this.W.set(0, 0.1, -9.5).applyMatrix4(this.h.matrixWorld); const W = this.W, S = this.S, E = this.E.lerpVectors(W, S, 0.5); E.x += s * 7; E.y += 5 + Math.max(0, 20 - W.distanceTo(S) * 0.2);
    const lay = (m, a, b) => { v.subVectors(b, a); const L = v.length(); m.position.copy(a); m.quaternion.setFromUnitVectors(up, v.divideScalar(L)); m.scale.set(1, L, 1); }; lay(this.fore, W, E); lay(this.upper, E, S); this.knob.position.copy(E); w.set(0, 0.1, -5).applyMatrix4(this.h.matrixWorld); this.wrist.position.copy(w); this.wrist.quaternion.setFromUnitVectors(up, v.subVectors(W, w).normalize());
    if (!this.held || this.mode === 'fist') return; const at = (q, x, y, z) => q.set(this.pos.x + Math.sin(this.yaw) * z + Math.cos(this.yaw) * x, this.pos.y + y, this.pos.z + Math.cos(this.yaw) * z - Math.sin(this.yaw) * x), R = this.ramps; // the way up, from her fingertips
    at(R[0].a, 0, 0, 19); R[0].a.y = Math.min(this.pos.y, B.floor(R[0].a.x, R[0].a.z) + 0.2); at(R[0].b, 0, PALM + 0.1, 5); R[1].a.copy(R[0].b); at(R[1].b, 0, PALM + 1.4, -8); R[2].a.copy(R[1].b); R[2].b.copy(E).y += 4.5; R[3].a.copy(R[2].b); R[3].b.copy(S).y += 5; if (this.mode === 'grip') { at(R[0].a, 0, 0, 21.5); R[0].a.y = B.floor(R[0].a.x, R[0].a.z) - 0.2; at(R[0].b, 0, PALM - 0.1, 5.5); } for (const r of R) r.w = r.full;
  }
}

export class Giant {
  constructor(G) {
    this.G = G; this.lv = 'shell'; this.t = 0; this.S = G.state.shell = { n: 0, ...(G.state.shell || {}) }; this.c = P('shell', 0, 0); this.said = {}; this.gap = 4; this.turn = 0; this.carry = null; this.drop = null; this.rings = []; this.bits = []; this.head = { x: 0, y: 47, z: -66 };
    this.skin = gloomMat({ color: 0x5c5672, emissive: 0x14101f, rim: 0x5d5490 }); this.coat = gloomMat({ color: 0x1b1626, emissive: 0x0a0712, rim: 0x4a3a78 }); this.icy = shiny({ color: 0xd4f1ff, emissive: 0x3f78b0, emissiveIntensity: 0.7, roughness: 0.2, transparent: true, opacity: 0.93, flatShading: true });
    this.body(); this.arms = [new Arm(this, 1), new Arm(this, -1)]; this.shell(); // her left is on your right
    this.piece = chunk(0.75, 5); this.piece.visible = false; G.scene.add(this.piece); this.mark = lightBeam(0xffd98a, 30, 1.4); this.mark.visible = false; this.mark.userData.level = 'shell'; G.scene.add(this.mark);
    const ig = new THREE.IcosahedronGeometry(1.5, 0); for (let i = 0; i < 34; i++) { const m = new THREE.Mesh(ig, this.icy); m.visible = false; m.userData.crisp = true; m.userData.level = 'shell'; G.scene.add(m); this.bits.push({ m, vel: new THREE.Vector3(), t: 9 }); }
    this.lumpGeo = egg(1.3, 1.2, 1.3, (q) => { q.multiplyScalar(1 + Math.sin(q.x * 4) * Math.sin(q.y * 5) * 0.1); }, 16);
  }
  floor(x, z) { const y = groundAt(x, z, this.c.y + 8); return y > -1e8 ? y : this.c.y; }
  shadow() { const m = new THREE.Mesh(new THREE.CircleGeometry(1, 40).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x000000, transparent: true, opacity: 0, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -3, polygonOffsetUnits: -3 })); m.userData.crisp = true; m.renderOrder = 4; return m; }
  body() { // a hooded coat of dark as big as a storm, two tired eyes, and the crown
    const C = this.c, g = this.b = new THREE.Group(), add = (geo, mat, par) => { const m = new THREE.Mesh(geo, mat); m.userData.crisp = true; m.frustumCulled = false; par.add(m); return m; };
    const m = add(lathe([[64, -95], [58, -60], [47, -25], [38, 5], [31, 22], [22, 34], [12, 41], [5, 45]], (q, a, k) => { const f = 1 + (Math.sin(a * 9) * 0.05 + Math.sin(a * 17 + 1) * 0.03 + Math.sin(a * 5 + k * 6) * 0.05) * (1 - k * 0.7); q.x *= f * 1.05; q.z *= f * 0.62; }, 72), this.coat, g); m.position.set(C.x, C.y, C.z - 86);
    const h = this.hd = new THREE.Group(); g.add(h); add(lathe([[11, -13], [12, -7], [11.6, 0], [9.4, 7], [5.4, 11.6], [0.4, 13.6]], (q, a, k) => { const f = Math.cos(a), open = f > 0 ? 1 - Math.max(0, f - 0.45) * 0.75 * (k < 0.75 ? 1 : 0.4) : 1; q.z *= open * 1.08; q.x *= 1 + Math.sin(a * 7 + k * 4) * 0.025; q.z -= k * k * 3.2; }, 48), this.coat, h);
    add(egg(7.4, 9, 5.6, null, 30), new THREE.MeshBasicMaterial({ color: 0x07050d }), h).position.set(0, -1.5, 5.4); this.eyeMat = new THREE.MeshBasicMaterial({ color: 0xffe6b8, fog: false }); this.eyes = [-1, 1].map((s) => { const e = add(sulkEye(1.5, s, 0.12, -0.28), this.eyeMat, h); e.position.set(s * 2.9, 0, 10.5); return e; }); this.look = glowSprite(0xffc878, 15, 0.22); this.look.position.set(0, 0, 11); h.add(this.look);
    this.crown = new THREE.Group(); this.crown.position.y = 8.5; h.add(this.crown); this.gems = []; for (let i = 0; i < PIECES; i++) { const a = i / PIECES * TAU, o = chunk(1.25, i + 2); o.userData.global = false; o.position.set(Math.sin(a) * 9.6, Math.cos(i * 2.4) * 0.5 + 1, Math.cos(a) * 9.6 - 1.4); this.crown.add(o); const q = add(tube([[Math.sin(a) * 8.6, -3.4, Math.cos(a) * 8.6 - 1.4], [Math.sin(a) * 9.9, -1.4, Math.cos(a) * 9.9 - 1.4], [Math.sin(a) * 9.5, 0.6, Math.cos(a) * 9.5 - 1.4]], [0.9, 0.7, 0.3], 7, 8), this.coat, this.crown); this.gems.push({ o, q, on: true }); }
    g.userData.level = 'shell'; this.G.scene.add(g);
  }
  shell() { // the crust: three broken holes, and cracks that take fire when a piece goes home
    const C = this.c, dark = gloomMat({ color: 0x2a2228, emissive: 0x100a0c, rim: 0x6a3a1a }); let seed = 5; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647; this.holes = HOLES.map(([x, z], i) => {
      const p = new THREE.Vector3(C.x + x, this.floor(C.x + x, C.z + z), C.z + z), g = new THREE.Group(), pit = new THREE.Mesh(new THREE.CircleGeometry(2.9, 30).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x1a0c06 })); pit.position.copy(p).y += 0.08; g.add(pit);
      for (let k = 0; k < 11; k++) { const a = k / 11 * TAU + rnd() * 0.3, r = new THREE.Mesh(egg(0.9 + rnd() * 0.7, 0.5 + rnd() * 0.5, 0.8, null, 9, 4), dark); r.position.set(p.x + Math.cos(a) * 3.4, p.y + 0.12, p.z + Math.sin(a) * 3.4); r.rotation.set(rnd() * 0.5, rnd() * 6, rnd() * 0.5); r.userData.crisp = true; g.add(r); }
      const pos = [], idx = [], n = 15; for (let k = 0; k < n; k++) { let a = k / n * TAU + rnd() * 0.3, px = p.x + Math.cos(a) * 3.2, pz = p.z + Math.sin(a) * 3.2; const steps = 5 + Math.floor(rnd() * 5); for (let j = 0; j < steps; j++) { a += (rnd() - 0.5) * 1.1; const L = 2 + rnd() * 1.6, nx = px + Math.cos(a) * L, nz = pz + Math.sin(a) * L; if (Math.hypot(nx - C.x, nz - C.z) > 41) break; const wd = 0.26 * (1 - j / steps) + 0.05, sx = -Math.sin(a) * wd, sz = Math.cos(a) * wd, o = pos.length / 3; pos.push(px - sx, this.floor(px, pz) + 0.07, pz - sz, px + sx, this.floor(px, pz) + 0.07, pz + sz, nx - sx * 0.7, this.floor(nx, nz) + 0.07, nz - sz * 0.7, nx + sx * 0.7, this.floor(nx, nz) + 0.07, nz + sz * 0.7); idx.push(o, o + 1, o + 2, o + 1, o + 3, o + 2); px = nx; pz = nz; } }
      const ge = new THREE.BufferGeometry(); ge.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); ge.setIndex(idx); const mat = new THREE.MeshBasicMaterial({ color: 0x5a1e0c, side: THREE.DoubleSide, polygonOffset: true, polygonOffsetFactor: -2, polygonOffsetUnits: -2 }), cr = new THREE.Mesh(ge, mat); cr.userData.crisp = true; g.add(cr);
      const seat = chunk(1.05, i + 21); seat.userData.global = false; seat.position.copy(p).y += 0.6; seat.visible = false; g.add(seat); const beam = lightBeam(0xffb050, 26, 2.6); beam.position.copy(p); beam.visible = false; g.add(beam); g.userData.level = 'shell'; this.G.scene.add(g); return { p, pit, mat, seat, beam, heat: 0, on: false };
    });
  }
  // ---- how it stands ----
  get n() { return this.S.n; }
  get all() { const D = this.G.dawn; return D?.phase === 'all' ? D.all : null; } // the second half of the battle: every opening is somebody's
  get here() { return this.G.level === 'shell'; }
  get calm() { const G = this.G; return !!G.cut || G.ui.dialogueActive() || !!G.celeb || G.peace; }
  say(k, who = 'Ember', secs = 4.5) { if (this.said[k]) return; this.said[k] = 1; this.G.ui.call(who, SAY[k], secs); sfx('talk'); }
  start() { // arriving, or getting up again: what is home stays home
    this.live = true; this.gap = 3; this.turn = 0; this.carry = null; this.drop = null; this.piece.visible = false; for (const a of this.arms) { a.release(true); a.pos.copy(a.home); a.g.visible = true; } this.gems.forEach((q, i) => { q.on = !this.lost(i); q.o.visible = q.on; }); this.holes.forEach((h, i) => { h.on = i < this.n; h.heat = h.on ? 1 : 0; h.seat.visible = h.on; });
    if (!this.all) this.G.ui.banner('she won\'t let go', 'The giant', 'Three pieces, three holes in the shell'); if (!this.all) this.G.ui.objective('Tear a piece of the sun out of her crown', 10); sfx('thunder');
  }
  lost(i) { return this.S.gone ? this.S.gone.includes(i) : false; }
  // ---- a turn ----
  pick() { if (this.all) return this.all.pick(); const l = this.n === 0 ? ['slam'] : this.n === 1 ? ['sweep', 'slam', 'sweep'] : ['grab', 'sweep', 'grab', 'slam']; return l[this.turn % l.length]; }
  strike() {
    const k = this.pick(); if (!k) { this.gap = 0.5; return; } const pl = this.G.player, ready = this.arms.filter((a) => a.free); if (!ready.length) return; let a = ready[this.turn % ready.length]; if (k !== 'sweep') { const near = ready.find((q) => q.s * (pl.pos.x - this.c.x) > 0); if (near && Math.random() < 0.7) a = near; } this.turn++;
    if (k === 'slam') { a.set('rise'); if (!this.all) this.say('slam'); } else if (k === 'sweep') { a.set('wind'); a.zc = clamp(pl.pos.z - this.c.z - 5, -24, 20); this.all ? this.all.wind(a) : this.say('sweep'); } else { a.set('reach'); this.say('grab'); } sfx('growl'); this.gap = (this.n === 2 ? 1.5 : 2.2) * (this.all?.slow || 1);
  }
  arm(a, dt) {
    const G = this.G, pl = G.player, p = pl.pos, C = this.c, t = a.t += dt, hx = p.x - a.pos.x, hz = p.z - a.pos.z, d = Math.hypot(hx, hz); let curl = 0.3, k = 0, roll = 0, yaw = Math.atan2(a.pos.x - a.S.x, a.pos.z - a.S.z) * 0.8, sh = 0, shr = 0; a.wet = Math.max(0, a.wet - dt); const L = Math.min(1, dt * 3);
    if (a.mode === 'idle') { a.to(a.home.x, a.home.y + Math.sin(this.t * 0.9 + a.s) * 1.6, a.home.z + Math.sin(this.t * 0.6 + a.s * 2) * 1.5, Math.min(1, dt * 2)); k = 0.35; }
    else if (a.mode === 'gone') { if (t > 7) { a.g.visible = true; a.release(true); a.pos.copy(a.home).y -= 40; } }
    // the slam: up over you, a shadow that follows, then down
    else if (a.mode === 'rise') { const lag = Math.min(1, dt * (t < 1.7 ? 5 : 0)); const tx = clamp(p.x + pl.vel.x * 0.12, C.x - 30, C.x + 30), tz = clamp(p.z + pl.vel.z * 0.12, C.z - 26, C.z + 22); a.spot.x += (tx - a.spot.x) * (t < 0.1 ? 1 : lag); a.spot.z += (tz - a.spot.z) * (t < 0.1 ? 1 : lag); a.spot.y = this.floor(a.spot.x, a.spot.z); a.to(a.spot.x, a.spot.y + 24 + (t > 1.7 ? (t - 1.7) * 8 : 0), a.spot.z, Math.min(1, dt * 6)); curl = -0.06; sh = Math.min(1, t / 1.4); shr = 9; if (t > 2.15) { a.set('fall'); sfx('gust'); } }
    else if (a.mode === 'fall') { curl = 0; sh = 1; shr = 8; a.pos.y -= 120 * dt; const stone = G.spells.pillars.find((q) => q.life > 0.05 && Math.hypot(q.x - a.pos.x, q.z - a.pos.z) < 7.5) || (a.pos.y < a.spot.y + 9 ? this.all?.stomp(a) : null), rest = (stone ? stone.top : a.spot.y) + PALM; if (a.pos.y <= rest) { a.pos.y = rest; if (stone) this.jam(a, stone); else this.crash(a, d); } }
    else if (a.mode === 'down') { curl = 0.02; if (t > 0.9) a.set('idle'); }
    else if (a.mode === 'stuck') { curl = 0.2; const left = STUCK_T - t; a.shake = left < 3 ? 1.6 : 0.5 + 0.4 * Math.sin(this.t * 3); if (a.stone.life > 0) a.stone.life = Math.max(a.stone.life, 0.5); if (left < 3 && left + dt >= 3) { sfx('growl'); G.ui.hint('She\'s pulling loose!', 2.5); } this.lumps(a, dt); if (left <= 0) { a.stone.life = 0.01; a.release(); G.shake(0.5); } }
    // the sweep: a flat hand right across the floor, the way you'd wipe crumbs off a table
    else if (a.mode === 'wind') { const x = C.x + a.s * 41; a.zc += (clamp(p.z - C.z - 5, -24, 20) - a.zc) * Math.min(1, dt * 1.5); a.to(x, this.floor(C.x + a.s * 36, C.z + a.zc) + PALM + 0.4, C.z + a.zc, Math.min(1, dt * 4)); curl = 0.04; a.shake = t > 1 ? 0.7 : 0; yaw = a.s * -0.25; if (t > 1.7) { a.set('sweep'); a.shake = 0; a.v = 0; sfx('gust'); } }
    else if (a.mode === 'sweep') { a.v = Math.min(36, a.v + dt * 40); a.pos.x -= a.s * a.v * dt; a.pos.y += (this.floor(a.pos.x, a.pos.z) + PALM + 0.4 - a.pos.y) * L * 3; curl = 0.02; yaw = a.s * -0.12; roll = a.s * -0.07; this.skim(a, dt); if (Math.abs(hx) < 6.6 && hz > -7.5 && hz < 17 && p.y < a.pos.y + 1.9) this.hit(a.pos.x - a.s * -4, p.z); if (a.s * (a.pos.x - C.x) < -42) a.set('idle'); }
    else if (a.mode === 'ice') { a.v = Math.max(0, (a.v || 0) - dt * 60); a.pos.x -= a.s * a.v * dt; curl = 0.02; yaw = a.yaw; if (ICE_T - t < 2.5) a.shake = 0.7; if (t > ICE_T) { sfx('ice'); burst(a.pos, { n: 50, color: 0xdff6ff, speed: 9, life: 0.8, size: 0.6 }); a.release(); } }
    else if (a.mode === 'lured') { const s = this.all?.pool.position; if (!s) a.set('idle'); else { a.to(s.x, this.floor(s.x, s.z) + 7.5, s.z - 3, Math.min(1, dt * 1.7)); curl = -0.1 + Math.max(0, Math.sin(t * 2.4)) * 0.35; k = -0.7 + Math.sin(this.t * 4) * 0.08; } }
    else if (a.mode === 'grip') { curl = a.want ?? 1; a.shake = Math.max(0.15, a.shake - dt * 1.4); k = 0; yaw = 0; }
    // the grab: an open hand that comes after you, or after anything bright
    else if (a.mode === 'reach') { const l = d || 1; if (t < 2.4) a.to(p.x - hx / l * 9 + (l < 1 ? 6 : 0), this.floor(p.x, p.z) + 7.5, p.z - Math.max(5, Math.abs(hz) / l * 9), Math.min(1, dt * 2.6)); curl = -0.1; k = -0.75 + Math.sin(this.t * 5) * 0.05; yaw = Math.atan2(hx, hz) * 0.6; sh = 0.6; shr = 6; if (t > 2.4) a.spot.copy(p); if (t > 2.75) { a.set('snap'); sfx('gust'); } }
    else if (a.mode === 'snap') { a.to(a.spot.x, a.spot.y + 2.6, a.spot.z, Math.min(1, dt * 14)); curl = Math.min(1, t * 4.5); k = -0.3; if (t > 0.24 && !a.did) { a.did = 1; if (d < 6 && p.y < a.pos.y + 4 && !(pl.iframes > 0) && !pl.frozen) { a.set('hold'); a.did = 0; pl.hurt(a.pos, G); } } if (t > 0.9) { a.did = 0; a.set('idle'); } }
    else if (a.mode === 'hold') { a.to(a.spot.x, this.floor(a.spot.x, a.spot.z) + 15, a.spot.z, Math.min(1, dt * 5)); curl = 0.85; a.shake = 0.8; p.copy(a.pos).y -= 0.4; pl.vel.set(0, 0, 0); pl.grounded = false; pl.iframes = Math.max(pl.iframes, 0.3); if (t > 0.75) { const x = C.x - p.x, z = C.z + 10 - p.z, q = Math.hypot(x, z) || 1; Land.fling(pl, x / q * 11, 13, z / q * 11); a.shake = 0; sfx('gust'); a.set('idle'); } }
    else if (a.mode === 'fist') { curl = 1; const y = this.floor(a.spot.x, a.spot.z) + 3.4; a.to(a.spot.x, y, a.spot.z, Math.min(1, dt * 6)); yaw = 0; const left = FIST_T - t, f = Math.min(1, t * 2) * (left < 2.5 ? 0.7 + 0.3 * Math.sin(this.t * 24) : 1); a.shake = left < 2.5 ? 1.3 : 0.35; a.fire.position.copy(a.pos).y += 0.6; a.fire.scale.setScalar(17 * f + Math.sin(this.t * 13)); a.col.visible = true; a.col.position.set(a.pos.x, y - 3, a.pos.z); this.hot(a, y, dt); if (left <= 0) { sfx('pop'); burst(a.pos, { n: 40, color: 0x8a8090, speed: 6, life: 1.2, size: 0.9, up: 4 }); a.release(); } }
    const e = Math.min(1, dt * 9); if (a.mode !== 'ice') { a.curl += (curl - a.curl) * e; a.k += (k - a.k) * e; a.roll += (roll - a.roll) * e; a.yaw += wrap(yaw - a.yaw) * e; } const M = a.shade.material; M.opacity += (sh * 0.62 - M.opacity) * Math.min(1, dt * 8); a.shade.visible = M.opacity > 0.02; if (a.shade.visible) { const q = a.mode === 'reach' ? a.pos : a.spot; a.shade.position.set(q.x, this.floor(q.x, q.z) + 0.12, q.z); a.shade.scale.set((shr || 8) * (1.5 - sh * 0.5), 1, (shr || 8) * (1.7 - sh * 0.5)); }
    a.pose(dt);
  }
  hit(x, z) { const G = this.G, pl = G.player; if (this.G.peace) return; v.set(x, pl.pos.y, z); if (pl.hurt(v, G)) G.shake(0.5); }
  jam(a, stone) { // the palm comes down on your stone and stays there
    const G = this.G; sfx('thud'); sfx('terra'); G.hitStop(0.14); G.shake(0.9); rumble(1, 1, 400); burst(v.set(a.pos.x, a.pos.y - 2, a.pos.z), { n: 60, color: 0xd9c9a8, speed: 12, life: 0.8, size: 0.7, flat: true });
    if (this.n > 0) { stone.life = 0.01; this.say('learned'); a.set('down'); return; } a.stone = stone; a.lumpT = 2.2; a.set('stuck'); sfx('growl'); this.say('stuck'); G.ui.objective('Run up her arm, and tear a piece out of the crown', 9);
  }
  crash(a, d) { // nothing under it but you
    const G = this.G, p = G.player.pos; a.set('down'); sfx('thud'); sfx('thunder'); G.shake(1); rumble(1, 0.9, 350); burst(v.copy(a.pos).setY(a.spot.y + 0.4), { n: 70, color: 0xb8a090, speed: 16, life: 0.7, size: 0.7, flat: true }); if (Math.abs(p.x - a.pos.x) < 6.6 && p.z - a.pos.z > -7 && p.z - a.pos.z < 17 && p.y < a.spot.y + 6) this.hit(a.pos.x, a.pos.z - 4);
    const m = new THREE.Mesh(this.ringGeo ||= new THREE.TorusGeometry(1, 0.03, 5, 60), new THREE.MeshBasicMaterial({ color: 0xffa050 })); m.rotation.x = Math.PI / 2; m.userData.level = 'shell'; m.userData.crisp = true; m.position.set(a.pos.x, a.spot.y + 0.5, a.pos.z); G.scene.add(m); this.rings.push({ m, r: 7, hit: false });
  }
  lumps(a, dt) { // dark runs down the sleeve at whoever is coming up it
    const G = this.G, p = G.player.pos, R = a.ramps, on = a.on(p) && p.y > a.pos.y + 1; if (on && p.distanceTo(a.S) > 24 && (a.lumpT -= dt) <= 0 && a.t < STUCK_T - 3) { a.lumpT = 2.8; const m = new THREE.Mesh(this.lumpGeo, this.skin); m.userData.level = 'shell'; m.userData.crisp = true; G.scene.add(m); a.lump.push({ m, s: 0.97, hit: false }); sfx('pop'); }
    for (let i = a.lump.length - 1; i >= 0; i--) { const l = a.lump[i], len = R[2].a.distanceTo(R[2].b) + R[3].a.distanceTo(R[3].b); l.s -= dt * 15 / len; const j = l.s > 0.5 ? R[3] : R[2], q = l.s > 0.5 ? (l.s - 0.5) * 2 : l.s * 2; l.m.position.lerpVectors(j.a, j.b, q).y += 1.1; l.m.rotation.x += dt * 9; if (!l.hit && l.m.position.distanceTo(v.copy(p).setY(p.y + 0.8)) < 1.7) { l.hit = true; if (!G.peace && G.player.hurt(l.m.position, G)) { G.player.vel.x *= 0.5; G.player.vel.z *= 0.6; } l.s = 0; burst(l.m.position, { n: 20, color: 0x6a5a90, speed: 6, life: 0.6, size: 0.6 }); } if (l.s < 0.02 || !m2(l)) { G.scene.remove(l.m); a.lump.splice(i, 1); } }
  }
  skim(a, dt) { for (let i = 0; i < 3; i++) if (Math.random() < dt * 60) spawn(v.set(a.pos.x - a.s * 5, a.pos.y - 1, a.pos.z + Math.random() * 20 - 6), { x: -a.s * (6 + Math.random() * 8), y: 3 + Math.random() * 5, z: (Math.random() - 0.5) * 5 }, { color: a.wet > 0 ? 0x9fdcff : 0xc8a890, life: 0.6, size: 0.6, gravity: 14 }); }
  freeze(a) { // water, then wind
    const G = this.G; if (a.mode !== 'sweep' && a.mode !== 'wind') return; if (a.mode === 'wind') a.v = 0; a.set('ice'); a.wet = 0; a.cracks = 0; a.shake = 0; a.dress(this.icy, this.icy); sfx('ice'); G.hitStop(0.12); G.shake(0.6); rumble(0.9, 0.6, 350); burst(a.pos, { n: 110, color: 0xdff6ff, speed: 15, life: 1, size: 0.8 }); this.say('ice'); G.ui.objective('Smash the ice! Jump, let go of the stick, and dodge to slam down', 9);
  }
  shatter(a) {
    const G = this.G, pl = G.player; sfx('ice'); sfx('thunder'); sfx('growl'); G.hitStop(0.16); G.slowMo(0.5); G.shake(1); rumble(1, 1, 700); G.ui.flash(0.25, '#e8f8ff'); const R = a.ramps; this.bits.forEach((q, i) => { const k = i / this.bits.length * 4, r = R[Math.min(3, Math.floor(k))]; q.m.position.lerpVectors(r.a, r.b, k % 1).add(v.set((Math.random() - 0.5) * 6, Math.random() * 3, (Math.random() - 0.5) * 6)); q.m.scale.setScalar(0.25 + Math.random() * 0.8); q.vel.set((Math.random() - 0.5) * 22, 8 + Math.random() * 16, (Math.random() - 0.3) * 22); q.t = 0; q.m.visible = true; }); for (let i = 0; i < 4; i++) burst(R[i].b, { n: 40, color: 0xdff6ff, speed: 14, life: 1.1, size: 0.8 });
    a.release(true); a.set('gone'); a.g.visible = false; for (const r of R) r.w = -1; if (pl.grounded || pl.pos.distanceTo(a.pos) < 12) Land.fling(pl, 0, 16, 5); this.reel = 2.2; if (this.all) this.all.won(a.pos); else this.shed();
  }
  shed() { // a piece is shaken loose: it comes bouncing down, and she wants it back
    const i = this.near(this.G.player.pos), q = this.gems[i]; if (this.carry || this.drop) return; q.o.getWorldPosition(v); q.on = false; q.o.visible = false; const C = this.c, p = this.G.player.pos, a = Math.random() * TAU, x = clamp(p.x + Math.cos(a) * 14, C.x - 26, C.x + 26), z = clamp(p.z + Math.sin(a) * 14, C.z - 20, C.z + 24), T = 2; this.drop = { i, p: v.clone(), v: new THREE.Vector3((x - v.x) / T, (this.floor(x, z) - v.y + 0.5 * 20 * T * T) / T, (z - v.z) / T), t: 0, n: 0 }; this.G.ui.objective('Catch the piece before she picks it up!', 8);
  }
  near(p) { let b = -1, bd = 1e9; this.gems.forEach((q, i) => { if (!q.on) return; const d = q.o.getWorldPosition(w).distanceTo(p); if (d < bd) { bd = d; b = i; } }); this.nd = bd; return b; }
  hot(a, y, dt) { // the column over a fist with a fire in it
    const G = this.G, pl = G.player, p = pl.pos; for (let i = 0; i < 3; i++) if (Math.random() < dt * 60) { const q = Math.random() * TAU, r = Math.random() * HOT_R; spawn(v.set(a.pos.x + Math.cos(q) * r, y + Math.random() * 30, a.pos.z + Math.sin(q) * r), { x: -Math.sin(q) * 2, y: 14, z: Math.cos(q) * 2 }, { color: Math.random() < 0.5 ? 0xff9a3a : 0xffd890, life: 1.1, size: 0.5 }); }
    if (Math.hypot(p.x - a.pos.x, p.z - a.pos.z) < HOT_R && p.y < this.c.y + HOT_TOP - 4 && !pl.pound && !this.carry && a.t > 0.5) { pl.lift = Math.max(pl.lift, 21); pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; pl.longJ = false; if (pl.grounded) { pl.vel.y = 10; pl.grounded = false; pl.standingOn = null; pl.airT = 0.13; sfx('glide'); } pl.launched = true; }
  }
  fill(a) { // fire in an open hand: it can't help closing
    const G = this.G; a.set('fist'); a.did = 0; const C = this.c; a.spot.set(clamp(a.pos.x, C.x - 20, C.x + 20), 0, clamp(a.pos.z, C.z - 18, C.z - 6)); sfx('ember'); sfx('growl'); G.shake(0.5); rumble(0.7, 0.7, 300); burst(a.pos, { n: 60, color: 0xffa040, speed: 9, life: 0.8, size: 0.7 }); this.say('fist'); G.ui.objective('Ride the hot air up to her crown', 9);
  }
  tear(i) { // out of the crown with it
    const G = this.G, pl = G.player, q = this.gems[i]; q.o.getWorldPosition(v); q.on = false; q.o.visible = false; this.take(i); G.hitStop(0.18); G.slowMo(0.7); G.shake(0.8); rumble(1, 1, 600); G.ui.flash(0.3, '#fff0c0'); burst(v, { n: 120, color: 0xffd98a, speed: 16, life: 1.2, size: 0.8 }); sfx('growl'); this.reel = 2.6; for (const a of this.arms) if (a.held) { if (a.stone) a.stone.life = Math.min(a.stone.life, 0.01); a.release(true); }
    const x = this.c.x - pl.pos.x, z = this.c.z + 6 - pl.pos.z, d = Math.hypot(x, z) || 1; Land.fling(pl, x / d * 17, 15, z / d * 17); pl.flingV = 17; pl.yaw = Math.atan2(x, z); pl.iframes = 1.5;
  }
  take(i) { const G = this.G; if (this.all) { this.all.won(this.hd.position); return; } this.carry = { i }; this.drop = null; this.piece.visible = true; sfx('wisp'); sfx('chime'); this.gap = 3; this.say('got'); G.ui.objective('Slam it into a hole in the shell', 9); }
  slot(p) { let b = null, bd = 6.2; for (const h of this.holes) if (!h.on) { const d = Math.hypot(p.x - h.p.x, p.z - h.p.z); if (d < bd && Math.abs(p.y - h.p.y) < 4) { bd = d; b = h; } } return b; }
  home(h) { // a piece of the sun goes back where it belongs
    const G = this.G, pl = G.player, S = this.S; (S.gone ||= []).push(this.carry.i); this.carry = null; this.piece.visible = false; h.on = true; h.seat.visible = true; S.n++; sfx('heart'); sfx('thunder'); sfx('brazier'); G.hitStop(0.2); G.slowMo(0.6); G.shake(1); rumble(1, 1, 900); G.ui.flash(0.4, '#ffe0a0'); for (let i = 0; i < 26; i++) { const a = i / 26 * TAU; burst(v.set(h.p.x + Math.cos(a) * 4, h.p.y + 0.5, h.p.z + Math.sin(a) * 4), { n: 7, color: i % 2 ? 0xffb040 : 0xffe6a0, speed: 9, life: 1.2, size: 0.7, up: 8 }); }
    pl.hp = Math.min(pl.maxHp, pl.hp + 2); if (pl.pos.distanceTo(h.p) < 6) Land.fling(pl, 0, 14, 0); for (const a of this.arms) if (!a.held && a.mode !== 'gone') a.set('idle'); this.reel = 3; this.gap = 4.5; this.turn = 0; G.save(); G.ui.objective(`Pieces home &nbsp; ${S.n} / ${NEED}`, 6); if (S.n >= NEED) { this.wonT = 0; }
  }
  // ---- hooks ----
  fireAt(pos) {
    if (!this.here) return false; for (const a of this.arms) { const d = pos.distanceTo(a.pos); if (a.mode === 'reach' && d < 7.5) { this.fill(a); return true; } if (a.mode === 'ice' && d < 9) { a.cracks++; sfx('ice'); burst(pos, { n: 24, color: 0xdff6ff, speed: 7, life: 0.6, size: 0.5 }); a.shake = 0.6; if (a.cracks >= 4) this.shatter(a); return true; } } return false;
  }
  waterAt(pos, r) { if (!this.here) return false; let hit = false; for (const a of this.arms) if ((a.mode === 'wind' || a.mode === 'sweep') && Math.abs(pos.x - a.pos.x) < 8 + r && pos.z - a.pos.z > -9 - r && pos.z - a.pos.z < 18 + r && Math.abs(pos.y - a.pos.y) < 8) { a.wet = 7; hit = true; burst(a.pos, { n: 60, color: 0x9fdcff, speed: 9, life: 0.7, size: 0.6, up: 2 }); sfx('splash'); } return hit; }
  gust(pl, f) { if (!this.here) return; for (const a of this.arms) if (a.wet > 0) { const x = a.pos.x - pl.pos.x, z = a.pos.z + 4 - pl.pos.z, d = Math.hypot(x, z) || 1; if (d < 26 && (d < 9 || (x * f.x + z * f.z) / d > 0.35)) this.freeze(a); } }
  pound(p, r) { if (!this.here) return; for (const a of this.arms) if (a.mode === 'ice' && (a.on(p) || Math.hypot(p.x - a.pos.x, p.z - a.pos.z) < 9 + r)) { this.shatter(a); return; } if (this.carry) { const h = this.slot(p); if (h) this.home(h); } }
  solidHit(pos) { return this.here && this.arms.some((a) => ['wind', 'sweep', 'ice', 'reach'].includes(a.mode) && Math.abs(pos.x - a.pos.x) < 7 && pos.z - a.pos.z > -8 && pos.z - a.pos.z < 15 && Math.abs(pos.y - a.pos.y) < 3.4); }
  targets(consider, fire, water) { if (!this.here) return; for (const a of this.arms) { if (fire && a.mode === 'reach') consider(a.pos.clone(), 0.9); if (fire && a.mode === 'ice') consider(a.pos.clone(), 0.3); if (water && (a.mode === 'wind' || a.mode === 'sweep')) consider(v.set(a.pos.x - a.s * (a.mode === 'sweep' ? 9 : 0), a.pos.y + 1, a.pos.z + 5).clone(), 1); } }
  terraHere(p) { // a stone under the palm that hangs over you, not under your own feet
    if (!this.here) return false; const a = this.arms.find((q) => q.mode === 'rise' && Math.hypot(q.spot.x - p.x, q.spot.z - p.z) < 9); if (!a) return false; const f = this.G.player.facing(), x = p.x + f.x * 3.4, z = p.z + f.z * 3.4; this.G.spells.stone(x, this.floor(x, z), z); return true;
  }
  interact(p) { if (!this.here || !this.carry) return null; const h = this.slot(p); return h ? { html: '<span class="btn x">X</span> Slam it home', act: () => this.home(h) } : null; }
  lights() { const B = this; return [{ pos: this.c, top: this.c, lit: true, grow: 1, get radius() { return 24 + B.S.n * 12; }, kindle() {}, update() {}, beacon: { visible: false } }]; } // the crust takes its color back as the pieces go home
  next() { return this.carry ? { t: 'Slam the piece into a hole in the shell', at: this.holes.find((h) => !h.on)?.p, lv: 'shell' } : { t: 'Fill her hands, then take a piece from her crown', at: this.c, lv: 'shell' }; }
  restore() {}
  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; if (!this.here || G.dawn.hush) { if (this.live) { this.live = false; G.camOut = 0; for (const a of this.arms) a.release(true); this.piece.visible = false; this.mark.visible = false; for (const r of this.rings) G.scene.remove(r.m); this.rings.length = 0; } return; }
    if (!this.live) this.start(); this.t += dt; G.camOut = 8; const held = this.arms.find((a) => a.held); if (!held && p.y < this.c.y + 6) G.camUp = 4.6; /* on the ground the view tips up, so that you see her face over you */
    if (this.wonT !== undefined && G.dawn.on) { this.wonT += dt; if (this.wonT > 2.6) { this.wonT = undefined; G.dawn.begin(4); return; } }
    else if (this.wonT !== undefined) { this.wonT += dt; if (this.wonT > 5) { this.wonT = undefined; this.S.n = 0; this.S.gone = []; G.save(); this.start(); return; } } // a test room for now: it begins again
    else if (!this.calm && !held && !this.arms.some((a) => ['rise', 'fall', 'wind', 'sweep', 'reach', 'snap', 'hold'].includes(a.mode)) && (this.gap -= dt * (this.carry || this.drop ? 0.55 : 1)) <= 0 && !(this.reel > 0.6)) this.strike();
    for (const a of this.arms) this.arm(a, dt);
    // her head: it watches you, leans in over whatever hand is held, and jerks back when a piece goes
    this.reel = Math.max(0, (this.reel || 0) - dt); const H = this.head, C = this.c; let hx = Math.sin(this.t * 0.4) * 3 + clamp((p.x - C.x) * 0.2, -7, 7), hy = 48 + Math.sin(this.t * 0.8) * 1.2, hz = -62; if (held) { if (held.mode === 'fist') { hx = (held.pos.x - C.x) * 0.55; hy = 39; hz = -43; } else { hx = held.s * 11; hy = 38; hz = -61; } } if (this.reel > 0) { hy += 7; hz -= 9; }
    const e = Math.min(1, dt * (this.reel > 0 ? 5 : 2.2)); H.x += (hx - H.x) * e; H.y += (hy - H.y) * e; H.z += (hz - H.z) * e; this.hd.position.set(C.x + H.x, C.y + H.y, C.z + H.z); const yaw = clamp(Math.atan2(p.x - C.x - H.x, p.z - C.z - H.z), -0.7, 0.7), pit = clamp(Math.atan2(C.y + H.y - p.y, Math.hypot(p.x - C.x - H.x, p.z - C.z - H.z)), -0.1, 0.75) * 0.7 - (this.reel > 0 ? 0.7 : 0); this.hd.rotation.set(this.hd.rotation.x + (pit - this.hd.rotation.x) * e, this.hd.rotation.y + (yaw - this.hd.rotation.y) * e, 0, 'YXZ'); this.hd.updateMatrixWorld(true);
    const bl = Math.sin(this.t * 0.7) > 0.992 ? 0.15 : 1; for (const q of this.eyes) q.scale.y = bl; this.gems.forEach((q, i) => { q.o.userData.rock.rotation.y += dt * (0.4 + i * 0.03); }); this.crown.rotation.y = Math.sin(this.t * 0.3) * 0.1;
    // a piece within reach of your hands
    if (!this.carry && !this.drop && !pl.frozen && this.wonT === undefined && !(this.all && this.all.mode !== 'play')) { const i = this.near(v.copy(p).setY(p.y + 1.4)); if (i >= 0 && this.nd < 5) this.tear(i); this.mark.visible = !!held && held.mode !== 'ice' && i >= 0; if (this.mark.visible) { this.gems[i].o.getWorldPosition(this.mark.position); } } else this.mark.visible = false;
    if (this.drop) { const q = this.drop; q.t += dt; q.v.y -= 20 * dt; q.p.addScaledVector(q.v, dt); const y = this.floor(q.p.x, q.p.z) + 1; if (q.p.y < y && q.v.y < 0) { q.p.y = y; q.v.y = q.n < 3 ? Math.min(11, Math.abs(q.v.y) * 0.5) : 0; const s = q.n < 3 ? Math.min(1, 5 / (Math.hypot(q.v.x, q.v.z) || 1)) : 0; q.v.x *= s; q.v.z *= s; if (q.n++ < 3) { sfx('clang'); burst(q.p, { n: 14, color: 0xffd98a, speed: 5, life: 0.6, size: 0.5 }); } } this.piece.visible = true; this.piece.position.copy(q.p); this.piece.scale.setScalar(1.5); this.mark.visible = true; this.mark.position.copy(q.p); if (q.t > 1 && q.p.distanceTo(v.copy(p).setY(p.y + 1)) < 3) { burst(q.p, { n: 40, color: 0xffd98a, speed: 8, life: 0.8, size: 0.6 }); this.take(q.i); } else if (q.t > 11) { this.gems[q.i].on = true; this.gems[q.i].o.visible = true; this.drop = null; this.piece.visible = false; sfx('growl'); G.ui.hint('She\'s picked it up again. Freeze the other hand!', 4); } }
    if (this.carry) { this.piece.position.set(p.x - pl.vel.x * 0.03, p.y + 2.9 + Math.sin(this.t * 4) * 0.08, p.z - pl.vel.z * 0.03); this.piece.scale.setScalar(1.15); if (Math.random() < dt * 30) spawn(this.piece.position, { x: (Math.random() - 0.5) * 2, y: 0.5, z: (Math.random() - 0.5) * 2 }, { color: 0xffd98a, life: 0.9, size: 0.4 }); }
    this.piece.userData.rock.rotation.y += dt * 2; for (const h of this.holes) { h.beam.visible = !h.on && !!this.carry; h.heat += ((h.on ? 1 : 0) - h.heat) * Math.min(1, dt * 1.4); const b = 0.9 + 0.1 * Math.sin(this.t * 2 + h.p.x); h.mat.color.setRGB(0.12 + h.heat * 1.1 * b, 0.02 + h.heat * 0.5 * b, 0.01 + h.heat * 0.1); h.pit.material.color.setRGB(0.05 + h.heat * 1.1, 0.02 + h.heat * 0.6, 0.01 + h.heat * 0.15); if (h.on) h.seat.userData.rock.rotation.y += dt * 0.6; }
    for (let i = this.rings.length - 1; i >= 0; i--) { const r = this.rings[i]; r.r += dt * 17; r.m.scale.setScalar(r.r); const d = Math.hypot(p.x - r.m.position.x, p.z - r.m.position.z); if (!r.hit && Math.abs(d - r.r) < 0.9 && p.y < r.m.position.y + 0.7) { r.hit = true; this.hit(r.m.position.x, r.m.position.z); } if (r.r > 27) { G.scene.remove(r.m); this.rings.splice(i, 1); } }
    for (const q of this.bits) if (q.m.visible) { q.t += dt; q.vel.y -= 26 * dt; q.m.position.addScaledVector(q.vel, dt); q.m.rotation.x += dt * 5; q.m.rotation.z += dt * 3; const y = groundAt(q.m.position.x, q.m.position.z, q.m.position.y + 1.5); if (y > q.m.position.y - 0.5 && q.vel.y < 0) { q.vel.y *= -0.3; q.vel.x *= 0.6; q.vel.z *= 0.6; q.m.position.y = y + 0.5; } if (q.t > 2.4) { q.m.scale.multiplyScalar(1 - Math.min(1, dt * 4)); if (q.t > 3.4) q.m.visible = false; } }
  }
}
const m2 = (l) => l.m.parent !== null;
