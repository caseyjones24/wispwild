// Pudding, Highwick's runaway pig, and the pigs of the harvest derby (wick.js). Catch her at a sprint or drop onto her back, hold on
// while she tries to throw you, and she is yours to ride: fast, heavy, not good at corners. She bowls over whatever is in the way.
import * as THREE from 'three';
import { groundAt, colliders } from './world.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Sculpt, egg, tube, blade, eye, skin } from './beasts.js';

const v = new THREE.Vector3(), V0 = 16.5, BOOST = 25, HOLD = 6.5, wrap = (a) => Math.atan2(Math.sin(a), Math.cos(a));
export function pigShape(col = 0xf0a8a0, spot = 0x8a5a4a, seed = 1) {
  const g = new THREE.Group(), m = skin({ grain: 2.4, emissive: 0x1a0a08 }), A = new THREE.Color(col), B = new THREE.Color(spot), P = new THREE.Color(col).lerp(new THREE.Color(0xffe0d4), 0.45), o = new THREE.Color();
  const coat = (q) => { const n = Math.sin(q.x * 3.1 + seed) + Math.sin(q.z * 2.7 + seed * 2.1) + Math.sin(q.y * 3.7 + seed); return o.copy(n > 1.15 && q.y > -0.1 ? B : A).lerp(P, Math.max(0, -q.y * 0.9)); };
  const body = new THREE.Group(); body.position.y = 1.02; g.add(body); const s = new Sculpt();
  s.add(egg(0.78, 0.72, 1.12, (q, u) => { q.y *= u.y < 0 ? 1.06 : 0.96; q.x *= 1 + 0.12 * Math.max(0, -u.z); }, 34), coat); s.pair((e) => { s.add(egg(0.36, 0.42, 0.42, null, 18), coat, [e * 0.42, -0.2, -0.62]); s.add(egg(0.3, 0.36, 0.34, null, 18), coat, [e * 0.42, -0.24, 0.6]); });
  s.shag([0, 0.1, 0], [0.7, 0.66, 1.05], 90, 0.2, 0.03, col, 0.25, (u) => u.y > 0.75 && Math.abs(u.x) < 0.35, seed); // a crest of bristles
  s.add(egg(0.46, 0.09, 0.42, null, 22), 0xc8483a, [0, 0.68, 0.02]); s.add(tube([[-0.8, 0.1, 0.05], [-0.55, 0.62, 0.05], [0, 0.73, 0.05], [0.55, 0.62, 0.05], [0.8, 0.1, 0.05], [0.5, -0.62, 0.05], [0, -0.78, 0.05], [-0.5, -0.62, 0.05], [-0.8, 0.1, 0.05]], [0.05, 0.05, 0.05], 6, 40), 0x7a4426); s.mesh(m, body);
  const tail = new Sculpt(), pts = []; for (let i = 0; i < 18; i++) { const a = i * 0.75; pts.push([Math.cos(a) * 0.1, Math.sin(a) * 0.1, -i * 0.018]); } tail.add(tube(pts, [0.05, 0.045, 0.02], 7, 60), col); const tm = tail.mesh(m, body, [0, 0.25, -1.1]);
  const h = new Sculpt(); h.add(egg(0.5, 0.48, 0.52, (q, u) => { if (u.z > 0) { q.x *= 1 - 0.2 * u.z; q.y *= 1 - 0.18 * u.z; } }, 28), coat); h.add(egg(0.27, 0.23, 0.2, null, 20, 3), P, [0, -0.1, 0.5]); h.add(egg(0.25, 0.21, 0.05, null, 20), new THREE.Color(col).multiplyScalar(0.86), [0, -0.09, 0.69]);
  h.pair((e) => { h.add(egg(0.05, 0.075, 0.03, null, 10), 0x5a2a2a, [e * 0.09, -0.08, 0.735]); eye(h, e * 0.25, 0.14, 0.4, 0.07, e * 0.4); h.add(egg(0.08, 0.05, 0.03, null, 10), 0xf07a7a, [e * 0.33, -0.05, 0.36], [0, e * 0.7, 0]); }); h.add(tube([[-0.17, -0.26, 0.47], [0, -0.31, 0.53], [0.17, -0.26, 0.47]], [0.014, 0.016, 0.014], 6), 0x6a2f2a);
  const head = h.mesh(m, body, [0, 0.2, 1.16]); const ears = [-1, 1].map((e) => { const q = new Sculpt(); q.add(blade(0.44, 0.38, 0.5, 0.2), (k) => o.copy(A).lerp(P, k.y), [0, 0, 0], [0.75, 0, 0]); return q.mesh(m, head, [e * 0.27, 0.36, 0.06]); }); ears.forEach((q, i) => { q.rotation.z = (i ? -1 : 1) * 0.5; });
  const legs = [[-1, 1], [1, 1], [-1, -1], [1, -1]].map(([e, f]) => { const q = new Sculpt(); q.add(tube([[0, 0.1, 0], [0, -0.22, 0.02], [0, -0.44, 0]], [0.21, 0.16, 0.13], 12), coat); q.add(egg(0.15, 0.1, 0.17, null, 14, 3), 0x5a3a34, [0, -0.5, 0.02]); return q.mesh(m, body, [e * 0.4, -0.42, f * 0.6]); });
  return { g, body, head, ears, tail: tm, legs };
}

export class Pig {
  constructor(G, pos, lv, o = {}) {
    this.G = G; this.lv = lv; this.home = pos.clone(); this.pos = pos.clone(); this.vy = 0; this.sp = 0; this.yaw = o.yaw || 0; this.t = Math.random() * 9; this.air = false; this.name = o.name || 'Pudding'; this.shape = pigShape(o.col, o.spot, o.seed); this.shape.g.userData.level = lv; G.scene.add(this.shape.g); this.shape.g.scale.setScalar(o.scale || 1.12);
    this.state = o.state || 'wild'; this.boost = 0; this.dizzy = 0; this.on = false; this.lean = 0; this.st = 0; this.go = 0; this.off = 0;
  }
  mount(tame) { const G = this.G, pl = G.player; this.on = true; G.hang = this; this.holdT = 0; this.bal = 0; pl.yaw = this.yaw; pl.vel.set(0, 0, 0); pl.pound = 0; pl.pos.set(this.pos.x, this.pos.y + 1.6, this.pos.z); this.seat = pl.pos.clone(); G.camOut = 3; sfx('pop'); this.squeal(); rumble(0.5, 0.5, 200); if (!tame) { this.state = 'rodeo'; G.ui.hint('Hold on! Lean the <b>other way</b> from her.', HOLD); } else if (!G.state.seen.pig) { G.state.seen.pig = 1; G.ui.hint('<span class="btn a">A</span> jumps, <span class="btn">B</span> hops off. She does not stop for gloomlings.', 8); } }
  squeal() { sfx('slip'); sfx('pop'); }
  leave(up = 9, side = 0) { const G = this.G, pl = G.player; this.on = false; this.off = 0.8; if (G.hang === this) G.hang = null; G.camOut = 0; pl.vel.set(Math.sin(this.yaw) * this.sp * 0.5 + Math.cos(this.yaw) * side, up, Math.cos(this.yaw) * this.sp * 0.5 - Math.sin(this.yaw) * side); pl.grounded = false; pl.standingOn = null; pl.jumpsUsed = 0; pl.airDodged = false; pl.airDodges = 0; pl.gustJumped = false; }
  // one step over the ground: she climbs, drops, bounces off what is solid; returns what she hit
  run(dt, sp, tame = true) {
    const p = this.pos, fx = Math.sin(this.yaw), fz = Math.cos(this.yaw); let hit = null; const nx = p.x + fx * sp * dt, nz = p.z + fz * sp * dt, gy = groundAt(nx, nz, p.y + 1.4);
    if (gy < -1e8 && !this.air && !this.on) return 'edge'; p.x = nx; p.z = nz;
    for (const c of colliders) { if (c.camOnly || p.y > c.top - 0.4 || p.y + 1 < (c.bottom ?? -1e9)) continue; const dx = p.x - c.x, dz = p.z - c.z, r = c.r + 0.75, d2 = dx * dx + dz * dz; if (d2 < r * r && d2 > 1e-6) { const d = Math.sqrt(d2), into = -(fx * dx + fz * dz) / d; p.x = c.x + dx / d * r; p.z = c.z + dz / d * r; if (into > 0.75) hit = c; } }
    const g = groundAt(p.x, p.z, p.y + 1.4); if (this.air) { this.vy -= 34 * dt; p.y += this.vy * dt; if (p.y <= g) { p.y = g; this.air = false; if (this.vy < -12) { sfx('land'); rumble(0.4, 0.3, 90); burst(p, { n: 14, color: 0xe0c890, speed: 4, life: 0.4, size: 0.4, flat: true }); } this.vy = 0; } }
    else if (g < p.y - 0.9) { this.air = true; this.vy = Math.max(0, this.rise || 0); } else { this.rise = Math.min(9, (g - p.y) / Math.max(dt, 1e-3)); p.y = g; }
    if (p.y < -30) { p.copy(this.home); this.air = false; this.vy = 0; this.sp = 0; } return hit;
  }
  hop(k = 13) { if (this.air) return; this.air = true; this.vy = k + Math.max(0, (this.rise || 0) * 0.35); this.pos.y += 0.05; sfx('jump'); }
  smash() { // what a pig at speed does
    const G = this.G, p = this.pos; if (Math.abs(this.sp) < 9) return;
    for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < 2.1 && Math.abs(g.pos.y - p.y) < 2.2 && !(g.pigT > G.time)) { g.pigT = G.time + 0.6; g.damage(2, p, G, 15, true); this.G.shake(0.2); rumble(0.5, 0.3, 90); }
    G.lands?.smash?.(p, 1.7);
  }
  swing(dt, input, cam) {
    const G = this.G, pl = G.player, none = { ...input, pressed: {} }; if (!this.on || pl.pos.distanceTo(this.seat) > 5) { this.leave(0); pl.update(dt, input, cam.yaw, G); return; } this.off = 0;
    if (this.state === 'rodeo') {
      this.holdT += dt; this.yaw += (Math.sin(this.t * 1.7) * 1.9 + Math.sin(this.t * 3.1) * 1.4) * dt; this.sp += (12 - this.sp) * Math.min(1, dt * 3); if (this.run(dt, this.sp) || groundAt(this.pos.x + Math.sin(this.yaw) * 7, this.pos.z + Math.cos(this.yaw) * 7, this.pos.y + 3) < -1e8) this.yaw += dt * 9; if (Math.sin(this.t * 7) > 0.9) this.hop(6);
      const shove = Math.sin(this.t * 1.35) * 1.25 + Math.sin(this.t * 2.6 + 1) * 0.6, k = Math.min(1, this.holdT / 2); this.bal += (shove * k + this.bal * 0.8 + (input.moveX || 0) * 3.2) * dt; this.bal *= 1 - dt * 0.35; this.lean += (this.bal * 0.95 - this.lean) * Math.min(1, dt * 9);
      if (Math.abs(this.bal) > 1.05) { this.leave(11, Math.sign(this.bal) * -9); this.state = 'wild'; this.squeal(); G.ui.call('Gus', 'Ouch. That\'s exactly how she got me!', 4); pl.update(dt, none, cam.yaw, G); return; }
      if (this.holdT > HOLD) { this.state = 'tame'; this.bal = 0; this.onTame?.(); }
    } else {
      if (input.pressed.dodge) { this.leave(); pl.update(dt, none, cam.yaw, G); return; } if (input.pressed.jump) this.hop();
      const mx = input.moveX, my = input.moveY, mag = Math.min(1, Math.hypot(mx, my)), c = Math.cos(cam.yaw), s = Math.sin(cam.yaw), top = (this.boost > 0 ? BOOST : V0) * mag; this.boost = Math.max(0, this.boost - dt);
      if (this.locked) this.sp = 0; else if (mag > 0.15) { const d = wrap(Math.atan2(c * mx + s * my, -s * mx + c * my) - this.yaw), turn = (3.9 - Math.min(1, this.sp / BOOST) * 1.5) * dt; this.yaw += Math.max(-turn, Math.min(turn, d)); this.lean += (Math.max(-0.38, Math.min(0.38, -d * 0.4 * this.sp / V0)) - this.lean) * Math.min(1, dt * 7); this.sp += (top * (Math.abs(d) > 2 ? 0.35 : 1) - this.sp) * Math.min(1, dt * (top > this.sp ? 1.7 : 2.6)); } else { this.sp *= Math.max(0, 1 - dt * 2.4); this.lean *= 1 - dt * 6; }
      if (this.run(dt, this.sp) && this.sp > 8) { this.sp *= -0.35; this.squeal(); G.shake(0.3); rumble(0.7, 0.4, 150); }
      if (input.usingPad && Math.abs(input.lookX || 0) < 0.2 && this.sp > 3) cam.yaw += wrap(this.yaw - Math.PI - cam.yaw) * Math.min(1, dt * 2.2);
    }
    this.smash(); if (!this.air && this.sp > 10 && Math.random() < dt * 30) spawn(v.copy(this.pos).setY(this.pos.y + 0.2), { x: -Math.sin(this.yaw) * 4, y: 2, z: -Math.cos(this.yaw) * 4 }, { color: this.boost > 0 ? 0xffc050 : 0xd8c090, life: 0.5, size: 0.5 });
    const bob = this.air ? 0 : Math.abs(Math.sin(this.t * 1.0 * Math.max(4, this.sp) * 0.75)) * 0.14 * Math.min(1, Math.abs(this.sp) / 8); pl.pos.set(this.pos.x, this.pos.y + 1.62 + bob, this.pos.z); pl.vel.set(Math.sin(this.yaw) * this.sp, this.vy, Math.cos(this.yaw) * this.sp); pl.yaw = this.yaw; pl.grounded = false; pl.airT = 0; this.seat = pl.pos.clone(); if (groundAt(pl.pos.x, pl.pos.z, pl.pos.y) > -1e8 && !this.air) pl.lastSafe.copy(this.pos); pl.ridePose(dt, G, this.lean, 0); if (this.state === 'rodeo') pl.model.rotation.z = -this.lean * 1.3;
  }
  drive(dt, yaw, sp) { this.yaw += Math.max(-5 * dt, Math.min(5 * dt, wrap(yaw - this.yaw))); this.sp += (sp - this.sp) * Math.min(1, dt * 2.5); return this.run(dt, this.sp); }
  update(dt, near = true) {
    const G = this.G, pl = G.player, p = this.pos, S = this.shape; this.t += dt; this.off = Math.max(0, this.off - dt); if (this.on && G.hang !== this) this.leave(0);
    if (!this.on && !this.racing) {
      const dx = p.x - pl.pos.x, dz = p.z - pl.pos.z, d = Math.hypot(dx, dz);
      if (this.state === 'wild') { // she keeps ahead of anybody walking; run properly, or come from above
        if (d < 13 && this.off <= 0) this.go = 1.4; this.go = Math.max(0, this.go - dt); let want = 0, y = this.yaw + Math.sin(this.t * 0.5) * 0.01;
        if (this.go > 0) { want = 10.4; y = Math.atan2(dx, dz) + Math.sin(this.t * 1.9) * 0.9; const h = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (h > 34) y = Math.atan2(this.home.x - p.x, this.home.z - p.z) + Math.sin(this.t) * 0.7; if (groundAt(p.x + Math.sin(y) * 7, p.z + Math.cos(y) * 7, p.y + 4) < -1e8) y = Math.atan2(this.home.x - p.x, this.home.z - p.z); if (Math.random() < dt * 0.8) this.squeal(); }
        const hit = this.drive(dt, y, want); if (hit) this.yaw += dt * 12; if (d < 2 && Math.abs(pl.pos.y - p.y - 0.8) < 2 && this.off <= 0 && !pl.frozen && !G.hang && (pl.sprint || !pl.grounded || pl.dodgeT > 0 || this.sp < 2)) this.mount(false);
      } else if (this.state === 'tame') { // she comes along when you wander off
        const far = d > 46 && G.level === this.lv && !this.air; if (far) this.come = true; if (d < 9) this.come = false; if (this.come) { if (this.drive(dt, Math.atan2(-dx, -dz), 13)) { this.hop(11); this.yaw += dt * 6; } } else this.drive(dt, this.yaw, 0);
      }
    }
    const run = Math.min(1, Math.abs(this.sp) / 9), f = this.t * (5 + Math.abs(this.sp) * 0.75); S.g.position.copy(p); S.g.rotation.y = this.yaw; S.body.rotation.z = this.lean * 0.8; S.body.rotation.x = this.air ? -Math.max(-0.4, Math.min(0.4, this.vy * 0.03)) : Math.sin(f) * 0.07 * run; S.body.position.y = 1.02 + (this.air ? 0 : Math.abs(Math.sin(f * 0.5)) * 0.14 * run) + Math.sin(this.t * 2) * 0.012;
    S.legs.forEach((l, i) => { l.rotation.x = this.air ? (i < 2 ? -0.8 : 0.8) : Math.sin(f + (i % 3 ? Math.PI : 0)) * 0.85 * run; }); S.tail.rotation.z = Math.sin(this.t * 7) * 0.4; S.ears.forEach((e, i) => { e.rotation.x = -run * 0.7 + Math.sin(this.t * 3 + i) * 0.08 - (this.air ? 0.5 : 0); }); S.head.rotation.x = Math.sin(this.t * 1.3) * 0.06 + (run ? Math.sin(f + 1) * 0.05 : 0); S.head.rotation.y = this.on ? 0 : Math.sin(this.t * 0.6) * 0.3 * (1 - run);
  }
}
