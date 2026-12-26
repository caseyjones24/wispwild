// The harvest balloon: Highwick's, moored in Emberfall's stone circle since the day it came home empty (wick.js).
// Ember burns under it and it climbs; it cools and sinks by itself, faster with Tide. A gust shoves it along, and so do the streams of
// air: one blows north at treetop height, a second blows south higher up. The stick leans you gently. A jumps out, and out is half the fun.
// It is found where you left it; the bell at any of its moorings calls it. Aboard, `G.hang` is this and `swing()` moves the player.
import * as THREE from 'three';
import { groundAt, rampAt, regionAt, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx, bell } from './audio.js';
import { rumble } from './input.js';
import { Sculpt, lathe, tube, egg, skin } from './beasts.js';

const v = new THREE.Vector3(), TOP = 64, LOW = -10, STICK = 7, clamp = (a, b, x) => Math.max(a, Math.min(b, x));
export const AIR = [{ y0: 26, y1: 42, z: -6.5 }, { y0: 48, y1: 66, z: 6.5 }]; // the two streams: north, then south above it

export function balloonShape(cols = [0xd8583a, 0xf2e2bc, 0xe8a83a]) {
  const g = new THREE.Group(), env = new Sculpt(), N = 16, C = cols.map((c) => new THREE.Color(c)), o = new THREE.Color();
  env.add(lathe([[0.9, 0], [1.15, 0.5], [2.3, 2], [3.7, 4], [4.45, 6.2], [4.4, 8], [3.7, 9.7], [2.3, 11], [0.9, 11.6], [0.05, 11.75]], (q, a) => { const k = 1 + 0.045 * Math.abs(Math.sin(a * N / 2)); q.x *= k; q.z *= k; }, 96),
    (q) => { const a = Math.atan2(q.x, q.z), i = Math.floor((a / Math.PI / 2 + 1) * N) % N, band = q.y > 7 && q.y < 8.2 || q.y < 0.7; return o.copy(band ? C[2] : i % 2 ? C[1] : C[0]).multiplyScalar(0.94 + 0.06 * Math.sin(q.y * 5 + a * 9)); });
  const em = env.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })), g, [0, 4.1, 0]);
  const b = new Sculpt(), W = 0x9a6a3a, D = 0x6a4424;
  b.add(lathe([[1.05, 0], [1.2, 0.12], [1.38, 0.95]], (q, a, k) => { const r = 1 + 0.03 * Math.sin(a * 24) * Math.sin(k * 40); q.x *= r; q.z *= r; }, 72), (q) => new THREE.Color(W).multiplyScalar(0.8 + 0.25 * Math.abs(Math.sin(q.y * 18 + Math.atan2(q.x, q.z) * 12))));
  b.add(lathe([[1.33, 0.95], [1.24, 0.9], [1.08, 0.14], [0.01, 0.12]], null, 36), D); b.add(new THREE.TorusGeometry(1.38, 0.1, 8, 40), 0xc89858, [0, 0.98, 0], [Math.PI / 2, 0, 0]);
  for (let i = 0; i < 8; i++) { const a = i / 8 * Math.PI * 2 + 0.2; b.add(tube([[Math.cos(a) * 1.36, 0.95, Math.sin(a) * 1.36], [Math.cos(a) * 1.18, 2.6, Math.sin(a) * 1.18], [Math.cos(a) * 1, 4.25, Math.sin(a) * 1]], [0.035, 0.03, 0.03], 6), 0xd8c090); }
  for (const a of [0.7, 2.5, 4.4]) b.add(egg(0.24, 0.3, 0.22, null, 14), 0xcbb588, [Math.cos(a) * 1.52, 0.5, Math.sin(a) * 1.52]);
  b.add(new THREE.TorusGeometry(0.42, 0.06, 8, 24), 0x8a5a2a, [0, 3.2, 0], [Math.PI / 2, 0, 0]); b.add(lathe([[0.1, 0], [0.34, 0.1], [0.4, 0.34], [0.34, 0.36]], null, 24), 0xb8843a, [0, 2.95, 0]);
  b.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true })), g); return { g, em };
}

export class Balloon {
  constructor(G, moorings) {
    this.G = G; this.t = 0; this.pos = moorings[0].pos.clone(); this.vel = new THREE.Vector3(); this.push = new THREE.Vector3(); this.heat = 0; this.on = false; this.weight = 0; this.moor = moorings; this.last = moorings[0]; this.off = 0;
    const { g, em } = balloonShape(); this.o = g; this.env = em; g.userData.global = true; G.scene.add(g); this.flame = glowSprite(0xffa040, 2, 0.95); this.flame.position.y = 3.7; g.add(this.flame); this.glow = glowSprite(0xffb860, 12, 0.35); this.glow.position.y = 7; g.add(this.glow);
    this.pf = { x: this.pos.x, z: this.pos.z, r: 1.15, top: this.pos.y + 0.14, bottom: this.pos.y - 0.3, solid: true, vx: 0, vz: 0, vy: 0 }; G.platforms.push(this.pf);
    const wood = new THREE.Color(0x7a5434); for (const m of moorings) { const s = new Sculpt(), at = m.bell = m.pos.clone().add(v.set(...(m.off || [4, 0, 2.5]))); at.y = groundAt(at.x, at.z, m.pos.y + 8);
      s.add(tube([[0, -0.4, 0], [0.04, 1.6, 0], [0, 2.9, 0]], [0.17, 0.14, 0.13], 8), wood); s.add(tube([[0, 2.75, 0], [0.5, 2.8, 0], [0.95, 2.7, 0]], [0.1, 0.09, 0.07], 8), wood); s.add(tube([[0.05, 2, 0], [0.32, 2.35, 0], [0.6, 2.72, 0]], [0.05, 0.05, 0.05], 6), wood);
      const post = s.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true }))); post.position.copy(at); post.userData.level = m.lv; G.scene.add(post); const b = new Sculpt(); b.add(lathe([[0.3, -0.5], [0.25, -0.38], [0.2, -0.12], [0.1, 0], [0.01, 0.02]], null, 20), 0xd8a840); b.add(tube([[0, -0.4, 0], [0, -0.9, 0], [0.03, -1.3, 0]], [0.02, 0.02, 0.05], 6), 0xd8c090);
      m.swing = b.mesh(patchLit(new THREE.MeshLambertMaterial({ vertexColors: true })), post, [0.82, 2.66, 0]); m.ring = 0; colliders.push({ x: at.x, z: at.z, r: 0.25, top: at.y + 3 }); }
  }
  get ready() { return !!this.G.state.heart; }
  floor(x, z, y) { return Math.max(groundAt(x, z, y + 6), rampAt(x, z, y + 1.5)); }
  board() { const G = this.G, pl = G.player; this.on = true; this.going = null; G.hang = this; pl.vel.set(0, 0, 0); pl.pos.copy(this.pos).y += 0.16; this.seat = pl.pos.clone(); G.camOut = 8; sfx('land'); if (!G.state.seen.balloon) { G.state.seen.balloon = 1; G.ui.hint('Ember <b>burns</b>: up. A gust <b>shoves</b>. Tide <b>cools</b>: down. <span class="btn a">A</span> jumps out. The air blows north low down, and south higher up.', 14); } }
  leave(hop = true) { const G = this.G, pl = G.player; this.on = false; this.off = 0.7; if (G.hang === this) G.hang = null; G.camOut = 0; if (hop) { pl.vel.set(this.vel.x, 12.5, this.vel.z); pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.jumpsUsed = 0; pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; pl.play('Jump_Start', 0.05, true, 1.6); pl.lockT = 0.16; sfx('jump'); } }
  // spells cast from the basket belong to the balloon (Spells.cast asks first); true if it took one
  cast(kind) {
    if (!this.on) return false; const G = this.G, f = G.player.facing();
    if (kind === 'ember') { this.heat = Math.min(1.25, this.heat + 0.24); this.kick = 1; this.vel.y += 2.2; sfx('burn'); sfx('ember'); rumble(0.3, 0.5, 120); burst(v.copy(this.pos).setY(this.pos.y + 3.6), { n: 22, color: 0xffa040, speed: 3, life: 0.6, size: 0.6, up: 6 }); return true; }
    if (kind === 'tide') { this.heat = Math.max(0, this.heat - 0.3); sfx('splash'); burst(v.copy(this.pos).setY(this.pos.y + 3.6), { n: 26, color: 0xe8f0f8, speed: 3, life: 0.9, size: 0.7, up: 3 }); return true; }
    if (kind === 'gale') { this.push.x += f.x * 15; this.push.z += f.z * 15; if (this.push.length() > 26) this.push.setLength(26); sfx('gust'); rumble(0.4, 0.2, 120); for (let i = 0; i < 30; i++) spawn(v.set(this.pos.x - f.x * 4 + (Math.random() - 0.5) * 6, this.pos.y + Math.random() * 10, this.pos.z - f.z * 4 + (Math.random() - 0.5) * 6), { x: f.x * 24, y: 0, z: f.z * 24 }, { color: 0xc8f0ff, life: 0.6, size: 0.5, drag: 1.5 }); return true; }
    return false;
  }
  call(m) { m.ring = 1; bell(4, 0.6); bell(11, 0.3); if (this.on) return; const d = m.pos.distanceTo(this.pos); if (d > 90) this.pos.copy(m.pos).add(v.set(50, 30, 40)); this.going = m; }
  interact(p) {
    const G = this.G; if (!this.ready || this.on) return null;
    if (!this.going && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.2 && Math.abs(p.y - this.pos.y) < 2.4) return { html: '<span class="btn x">X</span> Climb in', act: () => this.board() };
    for (const m of this.moor) if (p.distanceTo(m.bell) < 2.8 && m.lv === G.level && !this.going && m.pos.distanceTo(this.pos) > 9) return { html: '<span class="btn x">X</span> Ring for the balloon', act: () => this.call(m) }; return null;
  }
  move(dt, ax, az) {
    const p = this.pos, u = this.vel; this.heat = Math.max(0, this.heat - dt * (this.on ? 0.042 : 0.09)); this.push.multiplyScalar(Math.max(0, 1 - dt * 0.55));
    for (const f of this.G.lands?.fires?.() || []) if (Math.hypot(f.x - p.x, f.z - p.z) < 5 && p.y > f.y - 1 && p.y < f.y + 24) { this.heat = Math.min(1.1, this.heat + dt * 0.4); u.y += dt * 6; }
    let wz = 0; if (this.on) for (const a of AIR) if (p.y > a.y0 && p.y < a.y1) wz = a.z;
    const fl = this.floor(p.x, p.z, p.y), down = p.y <= fl + 0.02, want = Math.max(fl > -1e8 ? fl : LOW, LOW + this.heat * (TOP - LOW) * (1 - this.weight * 0.16)), k = down ? 4 : 0.75;
    u.x += (ax * STICK * (down ? 0 : 1) + (down ? 0 : this.push.x) - u.x) * Math.min(1, dt * k); u.z += (az * STICK * (down ? 0 : 1) + (down ? 0 : this.push.z + wz) - u.z) * Math.min(1, dt * k); const vy = clamp(this.on ? -5 : -7, 7.5, (want - p.y) * 0.5); u.y += (vy - u.y) * Math.min(1, dt * 1.6);
    // it belongs to Emberfall's sky: out past the edges a cross wind brings it round
    if (p.x > 135) u.x -= dt * 16; if (p.x < -135) u.x += dt * 16; if (p.z < -505) u.z += dt * 16; if (p.z > -120) u.z -= dt * 16;
    p.addScaledVector(u, dt); const f2 = this.floor(p.x, p.z, p.y); if (p.y < f2) { if (u.y < -3.5 && this.on) { sfx('thud'); rumble(0.4, 0.2, 90); burst(p, { n: 14, color: 0xd8c8a0, speed: 4, life: 0.5, size: 0.4, flat: true }); } p.y = f2; u.y = Math.max(0, u.y); } if (p.y < LOW) { p.y = LOW; u.y = Math.max(0, u.y); }
    this.down = p.y <= f2 + 0.05;
  }
  swing(dt, input, cam) { // in place of player.update
    const G = this.G, pl = G.player; if (!this.on || (this.seat && pl.pos.distanceTo(this.seat) > 5)) { this.leave(false); pl.update(dt, input, cam.yaw, G); return; }
    if (input.pressed.jump || input.pressed.dodge) { this.leave(); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    const mx = input.moveX, my = input.moveY, c = Math.cos(cam.yaw), s = Math.sin(cam.yaw), ax = c * mx + s * my, az = -s * mx + c * my; this.move(dt, ax, az);
    if (Math.hypot(mx, my) > 0.2) { let d = Math.atan2(ax, az) - pl.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); pl.yaw += d * Math.min(1, dt * 7); }
    pl.pos.set(this.pos.x, this.pos.y + 0.16, this.pos.z); pl.vel.copy(this.vel); pl.lift = 0; this.seat = pl.pos.clone(); pl.hangPose(dt, G, 0, 0, 'Idle'); if (this.down) pl.lastSafe.copy(pl.pos); pl.grounded = false; pl.airT = 0;
    if (!regionAt(this.pos.x, this.pos.z) && this.pos.z < -205 && this.pos.z > -300) G.region = 'road-wick'; // out over the gap you see both shores
    if (!this.down) for (const a of AIR) if (this.pos.y > a.y0 - 8 && this.pos.y < a.y1 + 8) for (let i = 0; i < 2; i++) if (Math.random() < dt * 26) spawn(v.set(this.pos.x + (Math.random() - 0.5) * 46, a.y0 + Math.random() * (a.y1 - a.y0), this.pos.z - Math.sign(a.z) * 14 + (Math.random() - 0.5) * 30), { x: 0, y: 0, z: a.z * 2.6 }, { color: 0xeaf6ff, life: 1.1, size: 0.4 });
  }
  update(dt) {
    const G = this.G, pl = G.player, p = this.pos; this.t += dt; this.off = Math.max(0, this.off - dt); this.kick = Math.max(0, (this.kick || 0) - dt * 1.6); const ox = p.x, oy = p.y, oz = p.z;
    for (const m of this.moor) { m.ring = Math.max(0, m.ring - dt * 0.5); m.swing.rotation.z = Math.sin(this.t * 9) * m.ring * 0.7; }
    const near = Math.hypot(p.x - pl.pos.x, p.z - pl.pos.z) < 330 && ['main', 'wick', 'road-wick'].includes(G.level); this.o.visible = near; if (!near) { if (this.on) this.leave(false); this.pf.top = -999; this.pf.bottom = -1000; return; }
    if (this.on && G.hang !== this) this.leave(false);
    if (this.going) { const m = this.going.pos, d = v.copy(m).sub(p), h = Math.hypot(d.x, d.z), sp = Math.min(24, 3 + h * 0.8); if (h > 0.4) { p.x += d.x / h * Math.min(h, sp * dt); p.z += d.z / h * Math.min(h, sp * dt); } const y = Math.max(m.y + Math.min(16, h * 0.7), this.floor(p.x, p.z, p.y + 20) + (h > 6 ? 5 : 0)); p.y += (y - p.y) * Math.min(1, dt * 1.6); if (h < 0.5 && p.y - m.y < 0.3) { p.copy(m); this.last = this.going; this.going = null; this.heat = 0; this.vel.set(0, 0, 0); sfx('land'); } }
    else if (!this.on && this.ready) { this.move(dt, 0, 0); if (p.y <= LOW + 0.5 && this.floor(p.x, p.z, p.y) < -1e8) { let best = this.moor[0]; for (const m of this.moor) if (m.pos.distanceTo(pl.pos) < best.pos.distanceTo(pl.pos)) best = m; this.going = best; } } // nobody at the burner over open sky: it goes to a mooring by itself
    // the look of it: limp until Emberfall is awake
    const up = this.ready ? 1 : 0.16, o = this.o; o.position.copy(p); o.rotation.set(clamp(-0.12, 0.12, this.vel.z * 0.012) + Math.sin(this.t * 0.9) * 0.012, 0, clamp(-0.12, 0.12, -this.vel.x * 0.012) + Math.sin(this.t * 0.7) * 0.012); const br = 1 + Math.sin(this.t * 1.3) * 0.008; this.env.scale.set(br * (this.ready ? 1 : 1.1), up, br * (this.ready ? 1 : 1.1)); this.env.position.y = this.ready ? 4.1 : 1.2;
    const fk = this.ready ? 0.5 + this.heat * 1.4 + this.kick * 2.4 + Math.sin(this.t * 17) * 0.15 : 0.01; this.flame.scale.set(fk * 1.1, fk * 1.9, 1); this.glow.scale.setScalar(this.ready ? 8 + this.kick * 7 + this.heat * 4 : 0.01);
    Object.assign(this.pf, { x: p.x, z: p.z, r: this.on ? 0.01 : 1.15, top: p.y + 0.14, bottom: p.y - 0.3, vx: (p.x - ox) / Math.max(dt, 1e-3), vy: (p.y - oy) / Math.max(dt, 1e-3), vz: (p.z - oz) / Math.max(dt, 1e-3) });
  }
}
