// Thistle, the great hare of the Long Downs (downs.js). She is all momentum: downhill gathers speed, uphill spends it, and she leaves the ground
// wherever it drops away faster than she falls. Hold A and she is heavy: she presses down a slope, or dives out of the air. Let go and she springs.
// Land along a falling slope and none of it is lost; land against a rising one and most of it is. A gust kicks her on, B gets off. `slam` is
// called when she comes down hard from a dive.
import * as THREE from 'three';
import { groundAt, colliders, DOWN } from './world.js';
import { burst, spawn } from './fx.js';
import { sfx, bell } from './audio.js';
import { rumble } from './input.js';
import { Sculpt, egg, tube, blade, eye, skin } from './beasts.js';
import { Land } from './land.js';

const v = new THREE.Vector3(), wrap = (a) => Math.atan2(Math.sin(a), Math.cos(a)), CRUISE = 17, MAX = 47;
export function hareShape() {
  const g = new THREE.Group(), body = new THREE.Group(), m = skin({ grain: 2 }), o = new THREE.Color(), A = new THREE.Color(0xb07a4a), B = new THREE.Color(0xf2e4cc), D = new THREE.Color(0x7a4a2e); g.add(body);
  const coat = (q) => o.copy(A).lerp(D, Math.max(0, q.y) * 0.35 + Math.max(0, Math.sin(q.x * 5 + q.z * 4) * 0.1)).lerp(B, Math.min(1, Math.max(0, -q.y * 1.5)));
  const s = new Sculpt(); s.add(egg(0.72, 0.74, 1.35, (q, u) => { q.y += (u.z < 0 ? 0.16 : 0) * -u.z; }, 34), coat); s.add(egg(0.52, 0.56, 0.6, null, 22), coat, [0, 0.12, 0.95]); s.shag([0, 0.05, 0.1], [0.68, 0.7, 1.2], 260, 0.3, 0.07, (u) => o.copy(u.y < -0.3 ? B : u.y > 0.5 ? D : A), 0.7, (u) => u.z < 0.75, 5);
  s.shag([0, -0.1, 1.25], [0.42, 0.45, 0.34], 90, 0.34, 0.07, 0xf2e4cc, 0.7, (u) => u.z > -0.2, 9); s.add(egg(0.4, 0.4, 0.4, null, 16), B, [0, 0.35, -1.5]); s.shag([0, 0.35, -1.5], [0.36, 0.36, 0.36], 70, 0.22, 0.07, 0xfaf2e4, 0.5, null, 3);
  s.add(egg(0.5, 0.1, 0.5, null, 20), 0x3f7a9a, [0, 0.76, 0.1]); s.add(egg(0.4, 0.09, 0.4, null, 18), 0xe8b04a, [0, 0.81, 0.1]); s.mesh(m, body);
  const h = new Sculpt(); h.add(egg(0.4, 0.42, 0.56, (q, u) => { if (u.z > 0) { q.x *= 1 - 0.28 * u.z; q.y *= 1 - 0.2 * u.z; } }, 26), coat); h.pair((e) => { h.add(egg(0.17, 0.15, 0.17, null, 14), B, [e * 0.1, -0.13, 0.45]); eye(h, e * 0.31, 0.1, 0.24, 0.105, e * 1.0); for (let i = 0; i < 3; i++) h.add(tube([[e * 0.18, -0.1, 0.5], [e * 0.5, -0.06 + i * 0.09, 0.55]], [0.012, 0.004], 4, 3), 0xfaf6ee); h.shag([e * 0.2, 0, 0.05], [0.24, 0.3, 0.3], 26, 0.18, 0.06, 0xc89060, 0.6, (u) => u.x * e > 0.2, 11); }); h.add(egg(0.07, 0.05, 0.05, null, 10), 0xd87a7a, [0, -0.02, 0.6]);
  const head = h.mesh(m, body, [0, 0.72, 1.32]), ears = [-1, 1].map((e) => { const q = new Sculpt(); q.add(blade(1.65, 0.42, 0.4, 0.15), (k) => o.copy(k.y > 0.86 ? D : A)); q.add(blade(1.4, 0.26, 0.4, 0.15), 0xe8b09a, [0, 0.05, 0.03]); const x = q.mesh(m, head, [e * 0.16, 0.34, -0.08]); x.rotation.z = -e * 0.18; return x; });
  const legs = [[-1, 0.85], [1, 0.85], [-1, -0.75], [1, -0.75]].map(([e, z], i) => { const q = new Sculpt(); if (i < 2) { q.add(tube([[0, 0.1, 0], [0, -0.35, 0.06], [0, -0.78, 0]], [0.2, 0.13, 0.1], 10), coat); q.add(egg(0.13, 0.09, 0.2, null, 12), B, [0, -0.82, 0.07]); } else { q.add(egg(0.32, 0.5, 0.5, null, 20), coat, [0, -0.05, 0.05]); q.add(tube([[0, -0.3, -0.1], [0, -0.6, -0.32], [0, -0.8, -0.1]], [0.17, 0.12, 0.1], 10), coat); q.add(egg(0.15, 0.09, 0.42, null, 14), B, [0, -0.83, 0.16]); } return q.mesh(m, body, [e * 0.42, -0.2, z]); });
  return { g, body, head, ears, legs };
}
export class Hare {
  constructor(G, pos, land) { this.G = G; this.land = land; this.lv = 'down'; this.pos = pos.clone(); this.home = pos.clone(); this.yaw = 0.6; this.sp = 0; this.vy = 0; this.t = 0; this.off = 0; this.on = false; this.air = false; this.airT = 0; this.hold = 0; this.chain = 0; this.pitch = 0; this.roll = 0; this.f = 0; this.from = pos.clone(); this.top = pos.y; this.asleep = !G.state.down?.hare; this.shape = hareShape(); this.shape.g.scale.setScalar(1.25); this.shape.g.userData.level = 'down'; G.scene.add(this.shape.g); }
  slope() { const p = this.pos, s = Math.sin(this.yaw), c = Math.cos(this.yaw), a = groundAt(p.x + s * 1.2, p.z + c * 1.2, p.y + 6), b = groundAt(p.x - s * 1.2, p.z - c * 1.2, p.y + 6); return a > -1e8 && b > -1e8 ? Math.max(-1.6, Math.min(1.6, (a - b) / 2.4)) : 0; }
  board() { const G = this.G, pl = G.player; this.on = true; G.hang = this; G.camOut = 6; this.seat = null; pl.vel.set(0, 0, 0); pl.pound = 0; this.sp = Math.max(this.sp, 3); sfx('pop'); if (this.asleep) { this.asleep = false; G.state.down.hare = 1; G.save(); this.sp = 26; this.vy = 13; this.air = true; this.airT = 0; this.from = this.pos.clone(); this.top = this.pos.y; this.pos.y += 0.3; sfx('jump'); rumble(0.8, 0.5, 300); G.shake(0.3); } this.land.onBoard?.(); if (!G.state.seen.hare) { G.state.seen.hare = 1; G.ui.hint('Hold <span class="btn a">A</span> going down, let go going up. <span class="btn">B</span> gets off.', 12); } }
  leave(hop = true) { const G = this.G, pl = G.player; this.on = false; this.off = 0.8; if (G.hang === this) G.hang = null; G.camOut = 0; if (hop) { Land.fling(pl, Math.sin(this.yaw) * this.sp * 0.5, 12, Math.cos(this.yaw) * this.sp * 0.5); sfx('jump'); } }
  cast(kind) { if (!this.on || kind !== 'gale') return false; this.sp = Math.min(MAX, this.sp + 12); if (this.air && !this.puffed) { this.puffed = true; this.vy = Math.max(this.vy + 4, 6); } sfx('gust'); rumble(0.4, 0.2, 130); for (let i = 0; i < 24; i++) spawn(v.set(this.pos.x + (Math.random() - 0.5) * 3, this.pos.y + Math.random() * 3, this.pos.z + (Math.random() - 0.5) * 3), { x: -Math.sin(this.yaw) * 22, y: 1, z: -Math.cos(this.yaw) * 22 }, { color: 0xe0f6ff, life: 0.45, size: 0.4 }); return true; }
  move(dt, ax, az, heavy) {
    const p = this.pos, G = this.G, mag = Math.min(1, Math.hypot(ax, az)); let turn = 0;
    if (mag > 0.15) { const d = wrap(Math.atan2(ax, az) - this.yaw), r = (this.air ? 1.5 : 3.4 - 1.5 * Math.min(1, this.sp / MAX)) * dt; turn = Math.max(-r, Math.min(r, d)); this.yaw = wrap(this.yaw + turn); if (Math.abs(d) > 2.2 && !this.air) this.sp *= 1 - dt * 2.5; }
    if (!this.air) {
      const s = this.slope(), was = this.hold; this.hold = heavy ? Math.min(1, this.hold + dt * 2.2) : 0; const pull = -s * (heavy ? 46 : 27); this.sp += pull * dt; const want = CRUISE * mag; if (this.sp < want) this.sp += (want - this.sp) * Math.min(1, dt * 1.8); else this.sp -= (this.sp - want) * dt * (mag > 0.15 ? 0.16 : 1.3); this.sp = Math.max(0, Math.min(MAX, this.sp));
      const len = Math.sqrt(1 + s * s), ds = this.sp * dt / len; p.x += Math.sin(this.yaw) * ds; p.z += Math.cos(this.yaw) * ds; const gy = groundAt(p.x, p.z, p.y + 6), vs = s * this.sp / len;
      if (gy < -1e8) { this.air = true; this.vy = 0; } else if (was && !heavy) { this.air = true; this.vy = Math.max(vs, 0) + 8 + was * 8; p.y = gy + 0.1; sfx('jump'); rumble(0.3, 0.3, 80); } // let go: she springs
      else { const next = this.slope(); if (!heavy && this.sp > 15 && (next - s) * this.sp / Math.max(dt, 1e-3) < -30 && vs > 2) { this.air = true; this.vy = vs; p.y = Math.max(gy, p.y); } else p.y = gy; }
      if (this.air) { this.airT = 0; this.from = p.clone(); this.top = p.y; }
    } else {
      this.airT += dt; this.vy -= (heavy ? 78 : this.vy > 0 ? 19 : 14) * dt; if (!heavy) this.vy = Math.max(this.vy, -24); p.x += Math.sin(this.yaw) * this.sp * dt; p.z += Math.cos(this.yaw) * this.sp * dt; p.y += this.vy * dt; this.top = Math.max(this.top, p.y); this.dive = heavy && this.vy < -14; const gy = groundAt(p.x, p.z, p.y + 3.5);
      if (p.y <= gy) { p.y = gy; const s = this.slope(), len = Math.sqrt(1 + s * s), hard = this.vy, sp = (this.sp + this.vy * s) / len; this.air = false; this.puffed = false; this.hold = 0; const good = s < -0.12 && this.airT > 0.35; if (this.airT > 0.3) { sfx('land'); burst(p, { n: good ? 34 : 14, color: good ? 0xfff0a0 : 0xd8e0a0, speed: good ? 9 : 5, life: 0.5, size: 0.5, flat: true }); }
        this.sp = Math.max(this.sp * 0.45, Math.min(MAX, sp)); if (good) { this.sp = Math.min(MAX, this.sp + 5); this.chain++; if (this.on) { bell(-5 + Math.min(14, this.chain * 2), 0.6); rumble(0.4, 0.3, 90); } } else if (this.airT > 0.35) this.chain = 0; const far = this.from ? Math.hypot(p.x - this.from.x, p.z - this.from.z) : 0; if (this.on) { this.land.landed?.(far, this.top - p.y); if (hard <= -22) { G.shake(0.4); rumble(0.9, 0.5, 200); sfx('thud'); this.land.slam?.(p); } } this.vy = 0; }
    }
    const cx = p.x - DOWN.x, cz = p.z - DOWN.z, r = Math.hypot(cx, cz); if (r > 149) { p.x = DOWN.x + cx / r * 149; p.z = DOWN.z + cz / r * 149; const out = Math.atan2(cx, cz), d = wrap(this.yaw - out); if (Math.abs(d) < 1.5) this.yaw = wrap(this.yaw + (d >= 0 ? 1 : -1) * dt * 5); } if (p.y < DOWN.y - 30) { p.copy(this.home); this.air = false; this.sp = 0; }
    for (const c of colliders) { if (c.camOnly || p.y > c.top - 0.3 || p.y + 1.5 < (c.bottom ?? -1e9)) continue; const dx = p.x - c.x, dz = p.z - c.z, q = c.r + 0.9, d2 = dx * dx + dz * dz; if (d2 < q * q && d2 > 1e-6) { const d = Math.sqrt(d2); p.x = c.x + dx / d * q; p.z = c.z + dz / d * q; if (!this.air && this.sp > 6) { this.air = true; this.vy = 12; this.airT = 0; this.from = p.clone(); this.top = p.y; } this.sp *= 1 - Math.min(1, dt * 3); } }
    this.roll += (Math.max(-0.4, Math.min(0.4, -turn / Math.max(dt, 1e-3) * 0.14)) - this.roll) * Math.min(1, dt * 7);
  }
  swing(dt, input, cam) {
    const G = this.G, pl = G.player; if (!this.on || (this.seat && pl.pos.distanceTo(this.seat) > 6)) { this.leave(false); pl.update(dt, input, cam.yaw, G); return; } if (input.pressed.dodge) { this.leave(); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    const c = Math.cos(cam.yaw), s = Math.sin(cam.yaw), mx = input.moveX, my = input.moveY; this.move(dt, c * mx + s * my, -s * mx + c * my, !!input.held.jump); if (input.usingPad && Math.abs(input.lookX || 0) < 0.2 && this.sp > 5) cam.yaw += wrap(this.yaw - Math.PI - cam.yaw) * Math.min(1, dt * 2);
    G.camOut = 5 + Math.min(5, this.sp * 0.11); this.sit(dt); pl.vel.set(Math.sin(this.yaw) * this.sp, this.vy, Math.cos(this.yaw) * this.sp); pl.lift = 0; pl.airT = 0; this.seat = pl.pos.clone(); if (pl.yaw !== undefined) pl.yaw = this.yaw; pl.ridePose(dt, G, this.roll * 0.6, -this.pitch * 0.5); pl.grounded = false; pl.standingOn = null;
  }
  sit() { this.G.player.pos.set(this.pos.x, this.pos.y + 2.5 + (this.bob || 0), this.pos.z); }
  update(dt) {
    const G = this.G, pl = G.player, p = this.pos, S = this.shape; this.t += dt; this.off = Math.max(0, this.off - dt); if (this.on && G.hang !== this) this.leave(false); const d = Math.hypot(p.x - pl.pos.x, p.z - pl.pos.z);
    if (!this.on) {
      if (this.off <= 0 && !G.hang && !pl.frozen && !pl.grounded && pl.vel.y < 0 && d < 1.7 && Math.abs(pl.pos.y - p.y - 1.9) < 1.1) { this.board(); return; } // drop onto her back and away
      if (!this.asleep) { let ax = 0, az = 0; if (d > 16) { ax = (pl.pos.x - p.x) / d; az = (pl.pos.z - p.z) / d; if (d > 120 && pl.grounded) { p.set(pl.pos.x - ax * 45, 0, pl.pos.z - az * 45); p.y = groundAt(p.x, p.z, 1e9); } } this.move(dt, ax * Math.min(1, d / 30), az * Math.min(1, d / 30), false); if (d < 14 && !this.air) this.sp *= 1 - Math.min(1, dt * 4); }
    }
    const gal = !this.air && this.sp > 2, run = Math.min(1, this.sp / 14); this.f += dt * (4 + this.sp * 0.42); const beat = Math.sin(this.f), sl = this.air ? Math.atan2(this.vy, Math.max(8, this.sp)) : Math.atan(this.slope()); this.pitch += (-sl - this.pitch) * Math.min(1, dt * (this.air ? 5 : 11)); this.bob = gal ? Math.max(0, beat) * 0.35 * run : 0; const low = this.asleep ? 0.62 : this.hold * 0.3;
    S.g.position.copy(p); S.g.rotation.set(this.pitch, this.yaw, this.roll, 'YXZ'); S.body.position.y = 1.08 - low * 0.8 + this.bob; S.body.rotation.x = gal ? Math.cos(this.f) * 0.16 * run : 0; S.body.scale.set(1 + low * 0.12, 1 - low * 0.12 + (this.asleep ? Math.sin(this.t * 1.5) * 0.025 : 0), 1);
    S.legs.forEach((l, i) => { const b = i > 1; l.rotation.x = this.asleep ? (b ? 0.2 : -1.3) : this.air ? (this.hold || this.dive ? (b ? -0.5 : 0.6) : b ? 0.95 : -1.05) : gal ? Math.sin(this.f + (b ? 2.1 : 0) + (i % 2) * 0.35) * 0.95 * run : 0; }); const back = this.asleep ? 1.45 : Math.min(1.35, 0.1 + this.sp * 0.03 + (this.dive ? 0.3 : 0)); S.ears.forEach((e, i) => { e.rotation.x += (-back + Math.sin(this.t * (3 + this.sp * 0.3) + i * 1.7) * (0.05 + this.sp * 0.004) - e.rotation.x) * Math.min(1, dt * 6); }); S.head.rotation.x = -this.pitch * 0.45 + (this.asleep ? 0.45 : Math.sin(this.t * 1.3) * 0.05); S.head.rotation.y = !this.on && !this.asleep && d < 14 ? Math.max(-0.8, Math.min(0.8, wrap(Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z) - this.yaw))) : 0;
    if (this.on && !this.air && this.sp > 20 && Math.random() < dt * this.sp) spawn(v.set(p.x, p.y + 0.2, p.z), { x: (Math.random() - 0.5) * 5, y: 2.5, z: (Math.random() - 0.5) * 5 }, { color: 0xd8e8a0, life: 0.5, size: 0.4 });
  }
}
