// A fight in the air: something is falling, and you jump after it. You steer with the stick and hold A to dive. Things it throws come up at you;
// gold rings throw you down faster. When you catch it, you hit it, and it tears loose and falls on. Used for the end of the Hush (hush.js) and
// again in the last battle. While it runs `G.hang` is this, the camera looks down past you, and the place you fall through is empty sky a long
// way from the isle, so the fall can last as long as it needs to.
// new Fall(G, { at, foe(pos, t, dt), hits, throwT, col, hit(n, pos), done() }).start()
import * as THREE from 'three';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';

const V3 = THREE.Vector3, v = new V3(), R = 13, clamp = (x, a, b) => Math.max(a, Math.min(b, x));
export class Fall {
  constructor(G, o) {
    this.G = G; this.o = o; this.on = false; this.t = 0; this.grp = new THREE.Group(); this.grp.userData.global = true; this.things = []; this.streaks = [];
    const sm = new THREE.MeshBasicMaterial({ color: 0xcfe0ff, transparent: true, opacity: 0.28, depthWrite: false, fog: false, blending: THREE.AdditiveBlending }), sg = new THREE.BoxGeometry(0.05, 6, 0.05);
    for (let i = 0; i < 46; i++) { const m = new THREE.Mesh(sg, sm); m.userData.crisp = true; const a = i * 2.4, r = 5 + (i * 7 % 23); m.position.set(Math.cos(a) * r, (i * 13 % 90) - 60, Math.sin(a) * r); this.streaks.push(m); this.grp.add(m); }
    this.puffs = []; for (let i = 0; i < 14; i++) { const m = glowSprite(0x8a94b8, 16 + (i % 4) * 6, 0.13), a = i * 1.7; m.position.set(Math.cos(a) * (15 + i % 5 * 5), i * 9 - 90, Math.sin(a) * (15 + i % 5 * 5)); this.puffs.push(m); this.grp.add(m); }
    this.ringG = new THREE.TorusGeometry(2.7, 0.16, 8, 40).rotateX(Math.PI / 2); this.ringM = new THREE.MeshBasicMaterial({ color: 0xffd060, fog: false }); this.lumpG = new THREE.IcosahedronGeometry(1.25, 1); this.lumpM = new THREE.MeshBasicMaterial({ color: this.o.col || 0x5a3a90, fog: false });
  }
  start() {
    const G = this.G, pl = G.player; this.on = true; this.t = 0; this.n = 0; this.x = 0; this.z = 5; this.vx = 0; this.vz = 0; this.gap = 42; this.spin = 0; this.throwT = 1.6; this.ringT = 3; this.boost = 0; this.stunT = 0; this.foe = new V3(); this.fx = 0; this.fz = 0; this.at = this.o.at.clone(); this.grp.position.copy(this.at); G.scene.add(this.grp); G.hang = this; pl.gliding = false; pl.sail.visible = false; pl.pound = 0; G.ui.showHud(true); G.ui.prompt(null); G.ui.objective(this.o.goal || 'Hold <span class="btn a">A</span> to dive after it', 6); sfx('gust'); this.view(1);
  }
  add(kind, x, z, y) { const m = kind === 'ring' ? new THREE.Mesh(this.ringG, this.ringM) : new THREE.Mesh(this.lumpG, this.lumpM); m.userData.crisp = true; m.add(glowSprite(kind === 'ring' ? 0xffc040 : 0x9a6af0, kind === 'ring' ? 8 : 5, 0.45)); m.position.set(x, y, z); this.grp.add(m); this.things.push({ m, kind, x, z, y }); }
  view(k = 0.12) { const G = this.G, c = this.cp ||= new V3(), a = this.ca ||= new V3(), sh = this.stunT > 0 ? Math.sin(this.t * 60) * 0.25 : 0; v.set(this.at.x + this.x * 0.82 + sh, this.at.y + 7.6, this.at.z + this.z * 0.82 + 6.4); c.lerp(v, k); v.set(this.at.x + this.x * 0.7 + this.fx * 0.2, this.at.y - 9, this.at.z + this.z * 0.7 + this.fz * 0.2 - 1.5); a.lerp(v, k); G.camView = { pos: c, at: a, fov: 62 + Math.min(12, this.dive * 6 || 0) }; }
  swing(dt, input) {
    const G = this.G, pl = G.player, o = this.o; if (!this.on) return; this.t += dt; if (o.low !== undefined) { this.at.y = Math.max(o.low, this.at.y - dt * (4 + this.n * 3)); this.grp.position.copy(this.at); } this.stunT -= dt; this.boost = Math.max(0, this.boost - dt); const ok = this.stunT <= 0, ax = ok ? input.moveX || 0 : 0, az = ok ? input.moveY || 0 : 0, dive = ok && (input.held.jump || false); this.dive = dive ? 1 : 0;
    const k = Math.min(1, dt * 5), sp = dive ? 11 : 15; this.vx += (ax * sp - this.vx) * k; this.vz += (az * sp - this.vz) * k; this.x += this.vx * dt; this.z += this.vz * dt; const r = Math.hypot(this.x, this.z); if (r > R) { this.x *= R / r; this.z *= R / r; }
    const rate = (dive ? 7.4 : 3) + (this.boost > 0 ? 13 : 0) - (this.stunT > 0 ? 9 : 0); this.gap = clamp(this.gap - rate * dt, 0, 50); const up = (32 + rate * 2.4) * dt;
    // what is falling: it swings about under you, wider the more it is hurt
    const w = 5 + this.n * 1.7; this.fx = Math.sin(this.t * (0.75 + this.n * 0.16)) * w; this.fz = Math.cos(this.t * (0.52 + this.n * 0.13) + 1) * w * 0.7; this.foe.set(this.at.x + this.fx, this.at.y - 2 - this.gap, this.at.z + this.fz); o.foe(this.foe, this.t, dt);
    if ((this.throwT -= dt) <= 0) { this.throwT = (o.throwT || 1.15) - this.n * 0.18; this.add('lump', clamp(this.x + this.vx * 0.5 + (Math.random() - 0.5) * 7, -R, R), clamp(this.z + this.vz * 0.5 + (Math.random() - 0.5) * 7, -R, R), -52); sfx('tide', 0.4); }
    if ((this.ringT -= dt) <= 0) { this.ringT = 3.1; const a = Math.random() * 6.283; this.add('ring', Math.cos(a) * 7, Math.sin(a) * 6, -60); }
    for (let i = this.things.length - 1; i >= 0; i--) { const q = this.things[i]; const was = q.y; q.y += up; q.m.position.y = q.y; if (q.kind === 'lump') q.m.rotation.x += dt * 4;
      if (was < 1 && q.y >= 1 || Math.abs(q.y) < 1) { const d = Math.hypot(q.x - this.x, q.z - this.z); if (q.kind === 'ring' && d < 3.2) { this.boost = 0.75; sfx('chime'); sfx('gust', 0.6); rumble(0.4, 0.4, 150); burst(v.set(this.at.x + q.x, this.at.y, this.at.z + q.z), { n: 40, color: 0xffd060, speed: 9, life: 0.6, size: 0.5 }); q.y = 99; } else if (q.kind === 'lump' && d < 2.1 && this.stunT <= -0.8 && !G.peace) { this.stunT = 0.75; this.boost = 0; sfx('hurt'); sfx('thud'); rumble(0.9, 0.6, 300); G.ui.flash(0.3, '#2a1238'); burst(v.set(this.at.x + q.x, this.at.y, this.at.z + q.z), { n: 40, color: 0x8a5cf0, speed: 9, life: 0.7, size: 0.6 }); q.y = 99; } }
      if (q.y > 16) { this.grp.remove(q.m); this.things.splice(i, 1); } }
    for (const m of this.streaks) { m.position.y += up * 1.7; if (m.position.y > 24) m.position.y -= 90; } for (const m of this.puffs) { m.position.y += up; if (m.position.y > 30) m.position.y -= 126; }
    if (Math.random() < dt * 40) spawn(v.copy(this.foe).setY(this.foe.y + 1), { x: (Math.random() - 0.5) * 4, y: 14, z: (Math.random() - 0.5) * 4 }, { color: this.n > 1 ? 0xffd060 : 0x8a5cf0, life: 0.8, size: 0.7, drag: 0 });
    // caught
    if (this.gap < 1.6) { const d = Math.hypot(this.fx - this.x, this.fz - this.z); if (d < 4.4) { this.n++; this.gap = 40; this.boost = 0; sfx('hit'); sfx('heart'); G.hitStop(0.14); G.slowMo(0.3); G.shake(0.6); rumble(1, 0.9, 380); burst(this.foe, { n: 90, color: 0xffd27a, speed: 15, life: 1, size: 0.8 }); o.hit && o.hit(this.n, this.foe); if (this.n >= o.hits) { this.end(); return; } } else this.gap = 1.6; }
    this.spin += dt; pl.pos.set(this.at.x + this.x, this.at.y, this.at.z + this.z); pl.vel.set(0, 0, 0); pl.yaw = Math.atan2(this.fx - this.x, this.fz - this.z || -1); pl.iframes = Math.max(pl.iframes, 0.1); pl.hangPose(dt, G, this.stunT > 0 ? this.t * 9 : dive ? 2.5 : 1.45, clamp(-this.vx * 0.03, -0.5, 0.5)); if (this.stunT > 0) pl.model.visible = true; this.view();
  }
  end() { const G = this.G; this.on = false; if (G.hang === this) G.hang = null; G.camView = null; G.scene.remove(this.grp); for (const q of this.things) this.grp.remove(q.m); this.things = []; this.o.done(); }
}
