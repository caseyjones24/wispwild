// The Lantern Sea's water and what floats on it. `Sea.height` is the same sum of waves the water's shader draws, so a hull sits where you see
// the water. `Boat` is the Dabchick, yours to sail: the stick steers and rows, a gust fills the sail, Tide throws up a swell under you, Terra
// drops the anchor for a hard turn, and Ember still shoots. Cross a crest fast enough and it leaves the water; A jumps, which adds to it. B hops off.
// She comes to whichever shore you are standing on. Aboard, `G.hang` is this and `swing()` moves the player.
import * as THREE from 'three';
import { makeSea, WAVES, patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Sculpt, egg, tube, lathe, skin } from './beasts.js';

const v = new THREE.Vector3(), v2 = new THREE.Vector3(), wrap = (a) => Math.atan2(Math.sin(a), Math.cos(a)), sst = (a, b, x) => { const t = Math.max(0, Math.min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); };
const ROW = 10, GRAV = 22;

export class Sea {
  constructor(scene, c, R, bed, quality) {
    this.c = c; this.bed = bed; this.t = 0; this.sw = [0, 1].map(() => ({ x: 0, z: 0, dx: 0, dz: 1, t: 9, a: 0 })); this.k = 0; this.extra = [];
    this.mesh = makeSea(R * 2, [76, 112, 150][quality], R, (x, z) => -bed(x, z)); this.mesh.position.set(c.x, c.y, c.z); this.mesh.renderOrder = 2; this.mesh.userData.level = 'reed'; this.mesh.userData.crisp = true; scene.add(this.mesh);
  }
  depth(x, z) { return -this.bed(x - this.c.x, z - this.c.z); }
  height(x, z) {
    const X = x - this.c.x, Z = z - this.c.z, e = sst(0, 5, -this.bed(X, Z)); let h = 0; for (const [kx, kz, w, a] of WAVES) h += a * Math.sin(X * kx + Z * kz - this.t * w);
    for (const s of this.sw) if (s.a > 0.01) { const dx = X - s.x, dz = Z - s.z, u = dx * s.dx + dz * s.dz, c = dx * s.dz - dz * s.dx; h += s.a * Math.exp(-u * u / 22 - c * c / 150); } return this.c.y + h * e;
  }
  // what a hull rides on: the water, and anything big and round in it
  surf(x, z) { let y = this.height(x, z); for (const f of this.extra) { const q = f(x, z); if (q > y) y = q; } return y; }
  swell(x, z, dx, dz) { const s = this.sw[this.k = 1 - this.k]; Object.assign(s, { x: x - this.c.x, z: z - this.c.z, dx, dz, t: 0, a: 0 }); }
  update(dt) {
    this.t += dt; const u = this.mesh.material.uniforms; u.uSeaT.value = this.t; this.sw.forEach((s, i) => { s.t += dt; s.a = 4 * sst(0, 0.55, s.t) * (1 - sst(2.6, 4.6, s.t)); s.x += s.dx * 21 * dt; s.z += s.dz * 21 * dt; u.uSw.value[i].set(s.x, s.z, s.dx, s.dz); u.uSa.value.setComponent(i, s.a); });
  }
}

// A little clinker boat. o: hull and sail colours, `bird` for the Dabchick's carved head.
export function boatShape(o = {}) {
  const g = new THREE.Group(), s = new Sculpt(), C = (h) => new THREE.Color(h), hull = C(o.hull ?? 0xa8643a), trim = C(o.trim ?? 0xf0e2c0), wood = 0x8a5c34, L = 2.9, NI = 22, NJ = 12, tmp = new THREE.Color();
  const W = (t) => 1.12 * Math.sqrt(Math.max(0, 1 - Math.abs(t) ** 2.6)) + 0.03, sheer = (t) => 0.62 + 0.42 * t * t + (t > 0 ? 0.22 * t ** 3 : 0), D = (t) => 0.95 * (1 - 0.35 * t * t);
  const skinG = (k, up, flip) => { const pos = [], idx = []; for (let i = 0; i <= NI; i++) { const t = i / NI * 2 - 1; for (let j = 0; j <= NJ; j++) { const a = Math.PI * j / NJ, y = sheer(t) - Math.sin(a) ** 0.75 * D(t) * k; pos.push(Math.cos(a) * W(t) * k, Math.max(up, y), t * L * (flip ? 0.97 : 1)); } } for (let i = 0; i < NI; i++) for (let j = 0; j < NJ; j++) { const a = i * (NJ + 1) + j, b = a + NJ + 1; flip ? idx.push(a, a + 1, b, a + 1, b + 1, b) : idx.push(a, b, a + 1, a + 1, b, b + 1); } const q = new THREE.BufferGeometry(); q.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); q.setIndex(idx); q.computeVertexNormals(); return q; };
  s.add(skinG(1, -9, false), (q) => tmp.copy(q.y > sheer(q.z / L) - 0.24 ? trim : hull).multiplyScalar(0.82 + 0.18 * Math.abs(Math.sin(q.y * 15)))); s.add(skinG(0.9, 0.12, true), (q) => tmp.set(wood).multiplyScalar(q.y < 0.13 ? 0.7 + 0.12 * Math.sin(q.x * 14) : 0.9));
  for (const e of [-1, 1]) s.add(tube([-1, -0.6, -0.2, 0.2, 0.6, 1].map((t) => [e * W(t), sheer(t) + 0.02, t * L]), [0.07, 0.09, 0.07], 8, 20), 0x6a4426);
  s.add(new THREE.BoxGeometry(1.9, 0.09, 0.42), wood, [0, 0.48, -1.1]); s.add(new THREE.BoxGeometry(1.7, 0.09, 0.36), wood, [0, 0.5, 1.25]);
  s.add(tube([[0, 0.1, 0.75], [0, 2.4, 0.72], [0, 4.7, 0.66]], [0.1, 0.085, 0.06], 8, 6), 0x7a5230); s.add(tube([[0, 1.25, 0.8], [0, 1.2, -0.7], [0, 1.3, -2.1]], [0.055, 0.055, 0.045], 6, 6), 0x7a5230);
  s.add(tube([[0, 1.0, L + 0.02], [0, 1.45, L + 0.12], [0, 1.95, L + 0.05]], [0.12, 0.11, 0.09], 8, 6), 0x6a4426);
  if (o.bird) { const B = 0xe8a848; s.add(egg(0.27, 0.27, 0.36, null, 16), B, [0, 2.12, L + 0.12]); s.add(egg(0.09, 0.07, 0.24, null, 10), 0xd8583a, [0, 2.07, L + 0.5]); for (const e of [-1, 1]) { s.add(egg(0.07, 0.08, 0.06, null, 10), 0x1c1820, [e * 0.2, 2.2, L + 0.26]); s.add(egg(0.05, 0.02, 0.24, null, 8), 0x8a4a2a, [e * 0.16, 2.36, L + 0.02], [0.5, 0, 0]); } }
  s.add(tube([[0, 0.95, -L + 0.1], [0, 1.9, -L - 0.12], [0, 2.05, -L - 0.4]], [0.06, 0.05, 0.04], 6, 8), 0x3a3038); s.add(lathe([[0.02, 0.42], [0.17, 0.34], [0.15, 0.3], [0.13, 0.04], [0.17, 0], [0.02, -0.03]], null, 12), 0x4a3c34, [0, 1.6, -L - 0.42]);
  s.mesh(skin({ tex: 0, grain: 1.5 }), g);
  // the sail: a bellied sheet that swings and fills
  const NX = 10, NY = 10, sp = [], sc = [], si = [], a = C(o.sail ?? 0xf4e8cc), b = C(o.stripe ?? 0xd8583a); for (let j = 0; j <= NY; j++) for (let i = 0; i <= NX; i++) { const y = j / NY, x = i / NX; sp.push(0, 1.4 + y * 3.1, -x * 2.85 * (1 - y * 0.86)); const q = Math.floor(y * 5) % 2 ? b : a; sc.push(q.r, q.g, q.b); }
  for (let j = 0; j < NY; j++) for (let i = 0; i < NX; i++) { const q = j * (NX + 1) + i, r = q + NX + 1; si.push(q, q + 1, r, q + 1, r + 1, r); } const sg = new THREE.BufferGeometry(); sg.setAttribute('position', new THREE.Float32BufferAttribute(sp, 3)); sg.setAttribute('color', new THREE.Float32BufferAttribute(sc, 3)); sg.setIndex(si); sg.computeVertexNormals();
  const sail = new THREE.Mesh(sg, patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide }))); sail.position.z = 0.72; sail.castShadow = true; sail.userData.crisp = true; g.add(sail); let was = 9;
  const belly = (k) => { if (Math.abs(k - was) < 0.02) return; was = k; const P = sg.attributes.position; for (let j = 0; j <= NY; j++) for (let i = 0; i <= NX; i++) P.setX(j * (NX + 1) + i, Math.sin(i / NX * Math.PI * 0.85) * Math.sin(Math.min(1, j / NY * 1.15 + 0.12) * Math.PI) * k); P.needsUpdate = true; sg.computeVertexNormals(); }; belly(0.25);
  const glow = glowSprite(0xffc060, 0.01, 0.95); glow.position.set(0, 1.78, -L - 0.42); g.add(glow); return { g, sail, belly, glow };
}

// Sit a hull on the water: height from the caller, nose and heel from the slope of what it is on.
export function settle(sea, sh, p, yaw, dt, lean = 0, air = 0) {
  const s = Math.sin(yaw), c = Math.cos(yaw), f = sea.surf(p.x + s * 2.2, p.z + c * 2.2), b = sea.surf(p.x - s * 2.2, p.z - c * 2.2), l = sea.surf(p.x + c, p.z - s), r = sea.surf(p.x - c, p.z + s), k = Math.min(1, dt * 7);
  sh.pitch = (sh.pitch || 0) + ((air ? -air : -Math.atan2(f - b, 4.4)) - (sh.pitch || 0)) * k; sh.roll = (sh.roll || 0) + ((air ? 0 : Math.atan2(l - r, 2)) * 0.7 + lean - (sh.roll || 0)) * k; sh.g.position.copy(p); sh.g.rotation.set(sh.pitch, yaw, sh.roll, 'YXZ');
}

export class Boat {
  constructor(G, sea, home, yaw) {
    this.G = G; this.sea = sea; this.pos = home.clone(); this.home = home.clone(); this.yaw = yaw; this.homeYaw = yaw; this.sp = 0; this.vy = 0; this.puff = 0; this.on = false; this.off = 0; this.t = 0; this.airT = 0; this.air = false; this.airs = 0; this.locked = false; this.rocks = [];
    this.shape = boatShape({ bird: 1, hull: 0x2f7a80 }); this.shape.g.userData.level = 'reed'; G.scene.add(this.shape.g); this.pf = { x: home.x, z: home.z, r: 1.5, top: home.y + 0.3, bottom: home.y - 0.4, solid: true, vx: 0, vy: 0, vz: 0 }; G.platforms.push(this.pf);
  }
  board() { const G = this.G, pl = G.player; this.on = true; this.going = null; G.hang = this; pl.vel.set(0, 0, 0); this.seat = null; G.camOut = 5; sfx('land'); this.vy = -2; if (!G.state.seen.boat) { G.state.seen.boat = 1; G.ui.hint('A gust fills the sail. Tide throws up a wave. <span class="btn a">A</span> jumps, best off a crest. <span class="btn">B</span> hops off.', 12); } }
  leave(hop = true) { const G = this.G, pl = G.player; this.on = false; this.off = 0.7; if (G.hang === this) G.hang = null; G.camOut = 0; if (hop) { const f = 0.45 * this.sp; pl.vel.set(Math.sin(this.yaw) * f, 12.5, Math.cos(this.yaw) * f); pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.jumpsUsed = 0; pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; pl.play('Jump_Start', 0.05, true, 1.6); pl.lockT = 0.16; sfx('jump'); } }
  cast(kind) { // spells cast aboard (Spells.cast asks first); Ember is not taken: it still shoots
    if (!this.on || this.locked) return this.on && this.locked; const s = Math.sin(this.yaw), c = Math.cos(this.yaw), p = this.pos;
    if (kind === 'gale') { this.puff = 1; sfx('gust'); rumble(0.4, 0.25, 140); for (let i = 0; i < 26; i++) spawn(v.set(p.x - s * 5 + (Math.random() - 0.5) * 5, p.y + 0.5 + Math.random() * 4, p.z - c * 5 + (Math.random() - 0.5) * 5), { x: s * 28, y: 0, z: c * 28 }, { color: 0xd8f4ff, life: 0.5, size: 0.45, drag: 1.2 }); return true; }
    if (kind === 'tide') { this.sea.swell(p.x - s * 2, p.z - c * 2, s, c); this.puff = Math.max(this.puff, 0.8); sfx('tide'); sfx('splash'); rumble(0.5, 0.3, 200); burst(v.copy(p), { n: 40, color: 0xcdf2ff, speed: 7, life: 0.8, size: 0.6, up: 4 }); return true; }
    if (kind === 'terra') { this.drift = 0.7; sfx('terra'); burst(v.copy(p), { n: 26, color: 0xcdf2ff, speed: 6, life: 0.6, size: 0.5, flat: true }); return true; }
    return false;
  }
  interact(p) { if (this.on || this.off > 0) return null; if (Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 4 && Math.abs(p.y - this.pos.y) < 3.4) return { html: '<span class="btn x">X</span> Climb aboard', act: () => this.board() }; return null; }
  open(x, z) { if (this.sea.depth(x, z) < 1.1) return false; for (const r of this.rocks) if (Math.hypot(x - r.x, z - r.z) < r.r + 1.3) return false; return true; }
  move(dt, ax, az) {
    const p = this.pos, G = this.G, mag = Math.min(1, Math.hypot(ax, az)); this.puff = Math.max(0, this.puff - dt * 0.34); this.drift = Math.max(0, (this.drift || 0) - dt); let lean = 0;
    if (mag > 0.15) { const d = wrap(Math.atan2(ax, az) - this.yaw), rate = (this.drift ? 7 : this.air ? 1.5 : 2.5) * Math.min(1, 0.55 + Math.abs(this.sp) / 16), step = Math.max(-rate * dt, Math.min(rate * dt, d)); this.yaw = wrap(this.yaw + step); lean = -step / Math.max(dt, 1e-3) * 0.1 * Math.min(1, this.sp / 10); }
    if (!this.air) { const want = this.locked ? 0 : Math.max(ROW * mag, this.puff > 0.04 ? 9 + 17 * this.puff ** 0.6 : 0); this.sp += (want - this.sp) * Math.min(1, dt * (want > this.sp ? 2.2 : this.drift ? 1.6 : 0.8)); }
    const nx = p.x + Math.sin(this.yaw) * this.sp * dt, nz = p.z + Math.cos(this.yaw) * this.sp * dt; if (this.open(nx, nz)) { p.x = nx; p.z = nz; } else { // aground: slide along if it can, else bump off
      const hit = Math.abs(this.sp); if (this.open(nx, p.z)) { p.x = nx; this.sp *= 1 - dt * 3; } else if (this.open(p.x, nz)) { p.z = nz; this.sp *= 1 - dt * 3; } else { this.sp *= -0.35; if (!this.open(p.x, p.z)) { const r = Math.hypot(p.x - this.sea.c.x, p.z - this.sea.c.z) > 120 ? -1 : 1, a = Math.atan2(p.x - this.sea.c.x, p.z - this.sea.c.z); let best = null, bd = -1e9; for (let k = 0; k < 12; k++) { const b = a + k / 12 * Math.PI * 2, q = this.sea.depth(p.x + Math.sin(b) * 3, p.z + Math.cos(b) * 3); if (q > bd) { bd = q; best = b; } } p.x += Math.sin(best) * dt * 9; p.z += Math.cos(best) * dt * 9; } }
      if (hit > 8 && !this.bumpT) { this.bumpT = 0.5; sfx('thud'); if (this.on) { rumble(0.6, 0.3, 140); G.shake(0.25); } } } this.bumpT = Math.max(0, (this.bumpT || 0) - dt);
    // up and down: it follows the water until the water drops away faster than it falls
    const y = this.sea.surf(p.x, p.z), vs = Math.max(-14, Math.min(13, (y - (this.ly ?? y)) / Math.max(dt, 1e-3))); this.ly = y; const wasAir = this.air; this.vy -= GRAV * dt;
    if (this.jump && !this.air) { this.vy = Math.max(0, vs) * 0.9 + 9.6; this.air = true; this.airT = 0; sfx('jump'); burst(v.copy(p), { n: 20, color: 0xdaf6ff, speed: 5, life: 0.5, size: 0.5, flat: true }); } this.jump = false;
    p.y += this.vy * dt; if (p.y <= y || (!wasAir && !this.air && this.vy > vs - GRAV * dt * 1.02 - 0.4 && p.y - y < 0.25)) { if (wasAir) { const big = this.airT > 0.45; sfx('splash'); if (big) { this.airs++; if (this.on) { rumble(0.5, 0.4, 130); this.sp = Math.min(27, this.sp + 3); } } burst(v.copy(p), { n: big ? 60 : 16, color: 0xe4faff, speed: big ? 10 : 5, life: 0.8, size: 0.6, up: big ? 5 : 1 }); } p.y = y; this.vy = vs; this.air = false; this.airT = 0; } else { this.air = true; this.airT += dt; }
    return lean;
  }
  swing(dt, input, cam) {
    const G = this.G, pl = G.player; if (!this.on || (this.seat && pl.pos.distanceTo(this.seat) > 6)) { this.leave(false); pl.update(dt, input, cam.yaw, G); return; }
    if (!this.locked) { if (input.pressed.dodge) { this.leave(); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; } if (input.pressed.jump) this.jump = true; }
    const c = Math.cos(cam.yaw), s = Math.sin(cam.yaw), mx = input.moveX, my = input.moveY; this.lean = this.move(dt, c * mx + s * my, -s * mx + c * my);
    if (input.usingPad && Math.abs(input.lookX || 0) < 0.2 && this.sp > 4) cam.yaw += wrap(this.yaw - Math.PI - cam.yaw) * Math.min(1, dt * 1.7);
    const b = v2.set(0, 0.32, -0.55).applyEuler(this.shape.g.rotation); pl.pos.copy(this.pos).add(b); pl.vel.set(Math.sin(this.yaw) * this.sp, this.vy, Math.cos(this.yaw) * this.sp); pl.yaw = this.yaw; pl.lift = 0; this.seat = pl.pos.clone(); pl.hangPose(dt, G, this.shape.pitch || 0, this.shape.roll || 0, this.air && this.airT > 0.2 ? 'Jump_Idle' : 'Idle'); pl.airT = 0;
  }
  // the nearest water beside the shore you stand on
  near(p) { let best = null, bd = 1e9; for (let r = 4; r < 34 && !best; r += 3) for (let k = 0; k < 16; k++) { const x = p.x + Math.sin(k * 0.393) * r, z = p.z + Math.cos(k * 0.393) * r; if (this.sea.depth(x, z) > 2 && this.open(x, z)) { const d = r + 0.02 * Math.hypot(x - this.pos.x, z - this.pos.z); if (d < bd) { bd = d; best = new THREE.Vector3(x, this.sea.c.y, z); } } } return best; }
  update(dt, swimming) {
    const G = this.G, pl = G.player, p = this.pos, ox = p.x, oz = p.z, oy = p.y; this.t += dt; this.off = Math.max(0, this.off - dt); if (this.on && G.hang !== this) this.leave(false);
    if (!this.on && this.off <= 0 && pl.standingOn === this.pf && !G.hang && !pl.frozen && !G.ui.dialogueActive()) this.board(); // jump in and you are off
    if (!this.on) { // left alone it follows you round the shore
      this.lookT = (this.lookT || 0) - dt; const d = Math.hypot(p.x - pl.pos.x, p.z - pl.pos.z); if (this.lookT <= 0) { this.lookT = 1; if (d > 17 && (pl.grounded || swimming)) { const q = this.near(pl.pos); if (q && Math.hypot(q.x - p.x, q.z - p.z) > 6) { this.going = q; if (Math.hypot(q.x - p.x, q.z - p.z) > 70) { const a = Math.atan2(this.sea.c.x - q.x, this.sea.c.z - q.z); for (let r = 45; r > 5; r -= 8) if (this.open(q.x + Math.sin(a) * r, q.z + Math.cos(a) * r)) { p.x = q.x + Math.sin(a) * r; p.z = q.z + Math.cos(a) * r; this.ly = undefined; break; } } } } }
      let ax = 0, az = 0; if (this.going) { const dx = this.going.x - p.x, dz = this.going.z - p.z, e = Math.hypot(dx, dz); this.goT = (this.goT || 0) + dt; if (e < 2.5 || this.goT > 9) { if (this.goT > 9) { p.x = this.going.x; p.z = this.going.z; this.ly = undefined; } this.going = null; this.goT = 0; } else { ax = dx / e; az = dz / e; this.puff = Math.max(this.puff, Math.min(0.5, e / 60)); } } else this.puff = 0; this.lean = this.move(dt, ax, az);
    }
    settle(this.sea, this.shape, p, this.yaw, dt, this.lean || 0, this.air && this.airT > 0.12 ? Math.max(-0.45, Math.min(0.45, this.vy * 0.045)) : 0);
    const k = this.puff > 0.05 ? 0.4 + this.puff * 0.75 : 0.2 + Math.sin(this.t * 2) * 0.04; this.bk = (this.bk ?? 0.2) + (k - (this.bk ?? 0.2)) * Math.min(1, dt * 6); this.shape.belly(this.bk); this.shape.sail.rotation.y = Math.sin(this.t * 1.1) * 0.06 + Math.max(-0.5, Math.min(0.5, (this.lean || 0) * 2)); this.shape.glow.scale.setScalar(1.5 + Math.sin(this.t * 7) * 0.12);
    if (!this.air && this.sp > 5) for (const e of [-1, 1]) if (Math.random() < dt * this.sp * 1.6) spawn(v.set(p.x + Math.sin(this.yaw) * 2 + Math.cos(this.yaw) * e, p.y + 0.25, p.z + Math.cos(this.yaw) * 2 - Math.sin(this.yaw) * e), { x: Math.cos(this.yaw) * e * this.sp * 0.25, y: 1.5 + this.sp * 0.12, z: -Math.sin(this.yaw) * e * this.sp * 0.25 }, { color: 0xe8faff, life: 0.55, size: 0.45 });
    Object.assign(this.pf, { x: p.x, z: p.z, r: this.on ? 0.01 : 1.5, top: p.y + 0.32, bottom: p.y - 0.4, vx: (p.x - ox) / Math.max(dt, 1e-3), vz: (p.z - oz) / Math.max(dt, 1e-3), vy: (p.y - oy) / Math.max(dt, 1e-3) });
  }
}
