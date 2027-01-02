// How he fights: the staff (RB), a jump onto a head, and what the two have in common with the spells.
//   The staff: three swings in a row. The first two are quick, the third goes all the way round him, hits twice as hard and sends
//   whatever it meets flying. A swing turns to the nearest foe and steps in, and knocks shots back where they came from.
//   A jump onto a head hurts a lot and throws you back up, so you can go from one to the next (`chain`) without touching the ground.
// `G.fight`. Foes ask it to shoot (`shoot`), and spells ask it whether a Hushling is keeping them quiet (`muted`).
import * as THREE from 'three';
import { groundAt, colliders } from './world.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';

export const SWING = [
  { anim: '1H_Melee_Attack_Slice_Diagonal', sp: 2.7, dur: 0.34, at: 0.11, n: 1, r: 2.2, arc: 0.05, knock: 4, turn: -1 },
  { anim: '1H_Melee_Attack_Slice_Horizontal', sp: 2.9, dur: 0.34, at: 0.11, n: 1, r: 2.2, arc: 0.05, knock: 4, turn: 1 },
  { anim: '2H_Melee_Attack_Spinning', sp: 1.5, dur: 0.5, at: 0.16, n: 2, r: 2.9, arc: -2, knock: 14, turn: -1 },
];
const STOMP = 3, v = new THREE.Vector3(), v2 = new THREE.Vector3(), q0 = new THREE.Quaternion(), orbGeo = new THREE.SphereGeometry(0.42, 12, 9), mats = {};
const slashGeo = new THREE.RingGeometry(1.5, 2.9, 30, 1, 0, 2.5); slashGeo.rotateX(-Math.PI / 2);

export class Fight {
  constructor(G) {
    this.G = G; this.k = -1; this.t = 0; this.buf = 0; this.win = 0; this.struck = true; this.chain = 0; this.shots = []; this.bits = []; this.air = 0;
    this.slash = new THREE.Mesh(slashGeo, new THREE.MeshBasicMaterial({ color: 0xfff0c8, transparent: true, opacity: 0, depthWrite: false, side: THREE.DoubleSide, blending: THREE.AdditiveBlending })); this.slash.userData.global = true; this.slash.userData.crisp = true; this.slash.visible = false; G.scene.add(this.slash);
  }
  get busy() { return this.k >= 0; }
  get boss() { const G = this.G; return G.guardians?.active || G.sun?.active || null; }
  // the foe, guardian or shot you most likely mean: close, and not behind you
  nearest(pl) {
    const G = this.G, f = pl.facing(), fx = f.x, fz = f.z, p = pl.pos; let best = null, bs = 1e9;
    const see = (q, girth) => { const dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz) || 0.01, gap = d - girth; if (gap > 4.2 || Math.abs(q.y - p.y) > 4) return; const s = gap - 1.6 * (dx * fx + dz * fz) / d; if (s < bs) { bs = s; best = { x: dx / d, z: dz / d, gap }; } };
    if (!G.peace) for (const g of G.gloomlings) if (!g.dead) see(g.pos, g.girth || 0.6); const b = this.boss; if (b) see(b.centre(), b.wide); return best;
  }
  // from Player.update, once a step, before he moves
  step(dt, pl, input) { this.dt = dt;
    if (pl.grounded) { this.chain = 0; this.air = 0; } this.buf -= dt; this.win -= dt; if (input.pressed.swing && !pl.frozen) this.buf = 0.24;
    if (this.k >= 0) { const s = SWING[this.k]; this.t += dt; if (!this.struck && this.t >= s.at) { this.struck = true; this.strike(pl, s); } if (this.t >= s.dur || pl.dodgeT > 0 || pl.pound) { this.win = this.k < 2 && pl.dodgeT <= 0 ? 0.4 : 0; this.last = this.k; this.k = -1; } }
    if (this.buf > 0 && this.k < 0 && pl.dodgeT <= 0 && !pl.pound && !pl.frozen && !(pl.cannonT > 0) && !pl.swimming) {
      this.buf = 0; this.k = this.win > 0 ? this.last + 1 : 0; this.t = 0; this.struck = false; const s = SWING[this.k], q = this.nearest(pl); pl.gliding = false;
      if (q) pl.yaw = Math.atan2(q.x, q.z); const f = pl.facing(), push = q ? Math.max(0, Math.min(11, (q.gap - 0.9) / 0.13)) : 3.5; if (pl.grounded) { pl.vel.x = f.x * push; pl.vel.z = f.z * push; } else if (this.air++ < 3) { pl.vel.y = Math.max(pl.vel.y, 2.5); pl.launched = true; }
      pl.oneShot(s.anim, s.dur, s.sp); sfx('dodge', this.k === 2 ? 0.9 : 0.55);
      const m = this.slash; m.visible = true; m.position.set(pl.pos.x, pl.pos.y + 1.05, pl.pos.z); m.userData.yaw = pl.yaw; m.userData.t = 0; m.userData.s = s; if (pl.look) m.material.color.copy(pl.look.col).lerp(v2c.set(0xffffff), 0.35);
    }
  }
  strike(pl, s) {
    const G = this.G, p = pl.pos, f = pl.facing().clone(); let got = 0; G.spells.hitKind = 'staff';
    for (const g of G.gloomlings) { if (g.dead) continue; const dx = g.pos.x - p.x, dz = g.pos.z - p.z, d = Math.hypot(dx, dz) || 0.01, dy = g.pos.y - p.y; if (d - (g.girth || 0.6) > s.r || dy > 2.4 + (g.girth || 0) || dy < -2.6 || (d > 0.9 && (dx * f.x + dz * f.z) / d < s.arc)) continue; if (g.damage(s.n, p, G, s.knock, false)) got++; else got += 0.5; if (s.n > 1) g.battered?.(G); }
    const b = this.boss; if (b) { const c = b.centre(), dx = c.x - p.x, dz = c.z - p.z, d = Math.hypot(dx, dz) || 0.01; if (d - b.wide < s.r && Math.abs(c.y - p.y - 1) < b.wide + 2.6 && (dx * f.x + dz * f.z) / d > s.arc - 0.2) { v.set(p.x + dx / d * Math.min(d, 1.8), p.y + 1.3, p.z + dz / d * Math.min(d, 1.8)); b.struck(s.n, v.clone()); got++; } }
    for (const m of G.extras) if (m.staffHit?.(p, f, s.r, s.n)) got++;
    G.spells.hitKind = null; if (this.bat(pl, f, s.r + 1.2)) got++;
    if (got) { G.hitStop(s.n > 1 ? 0.1 : 0.045); G.shake(s.n > 1 ? 0.3 : 0.12); rumble(s.n > 1 ? 0.8 : 0.4, 0.4, s.n > 1 ? 160 : 70); }
  }
  // a shot met by the staff goes back to whoever sent it
  bat(pl, f, r) {
    const G = this.G, p = pl.pos; let n = 0; const turn = (o, to) => { if (o.back || Math.hypot(o.pos.x - p.x, o.pos.z - p.z) > r || Math.abs(o.pos.y - p.y - 1) > 2.4) return; const sp = Math.max(22, o.vel.length() * 1.7); if (to) v.copy(to).sub(o.pos).normalize(); else v.copy(f); o.vel.copy(v).multiplyScalar(sp); o.back = true; o.g = 0; o.life = 2.5; n++; burst(o.pos, { n: 18, color: 0xfff0c8, speed: 7, life: 0.35, size: 0.4 }); };
    for (const o of this.shots) turn(o, o.by && !o.by.dead ? v2.copy(o.by.pos).setY(o.by.pos.y + 0.8) : null); const b = this.boss; if (b) for (const o of b.orbs) turn(o, b.centre()); const h = G.hush; if (h && h.orbs.length) for (const o of h.orbs) turn(o, h.pos);
    if (n) { sfx('clang'); G.slowMo(0.12); } return n;
  }
  shoot(by, from, to, speed, color, arc = 0) { // a foe's shot: dodge it, put a pillar in its way, or send it back
    const m = new THREE.Mesh(orbGeo, mats[color] ??= new THREE.MeshBasicMaterial({ color })); m.add(glowSprite(color, 2.2, 0.6)); m.userData.global = true; this.G.scene.add(m);
    const vel = to.clone().sub(from), d = vel.length(); vel.normalize().multiplyScalar(speed); if (arc) vel.y += arc * d / speed; this.shots.push({ mesh: m, pos: from.clone(), vel, life: 4, color, g: arc ? 2 * arc : 0, by }); sfx('tide', 0.6);
  }
  drop(i) { const o = this.shots[i]; if (!o.back) o.end?.(o.pos); burst(o.pos, { n: 12, color: o.color, speed: 5, life: 0.4, size: 0.4 }); this.G.scene.remove(o.mesh); this.shots.splice(i, 1); }
  // a jump onto a head; from Player.update after he has moved
  stomp(pl) {
    const G = this.G, p = pl.pos, vy = pl.vel.y; if (vy > -2.6 || pl.grounded || pl.pound || pl.gliding || G.peace) return false;
    let near = null, nd = 2.6; for (const g of G.gloomlings) { if (g.dead || g.boss || g.noStomp || p.y < g.pos.y + 1 || p.y > g.pos.y + 6) continue; const d = Math.hypot(g.pos.x - p.x, g.pos.z - p.z); if (d < nd) { nd = d; near = g; } }
    if (near && !near.hat && nd > 0.25) { /* a little help: coming down beside a head, you drift onto it */ const dx = near.pos.x - p.x, dz = near.pos.z - p.z, k = Math.min(1, this.dt * 9), s = Math.min(6, nd * 6); pl.vel.x += (dx / nd * s - pl.vel.x) * k; pl.vel.z += (dz / nd * s - pl.vel.z) * k; }
    for (const g of G.gloomlings) { if (g.dead || g.boss || g.noStomp) continue; const tall = g.tall || 1.5, dy = p.y - g.pos.y; if (dy < tall * 0.45 || dy > tall + 0.4 || Math.hypot(p.x - g.pos.x, p.z - g.pos.z) > (g.girth || 0.6) + 0.75) continue;
      const up = () => { pl.vel.y = pl.springy ?? 15; pl.launched = true; pl.longJ = false; pl.airDodged = false; pl.airDodges = 0; pl.jumpsUsed = 0; pl.gustJumped = false; pl.airT = 0.1; pl.coyote = 0; };
      if (g.spiked?.(G)) { up(); pl.iframes = Math.min(pl.iframes, 0); pl.hurt(g.pos, G); return true; }
      const spore = G.charms?.on('spore'); this.chain++; pl.iframes = Math.max(pl.iframes, 0.22); up(); if (spore) pl.vel.y = 18; if (this.chain > 1) { g.reward = (g.reward ?? 3) + this.chain; sfx('chime'); }
      G.spells.hitKind = 'stomp'; g.damage(spore ? STOMP * 2 : STOMP, v.copy(g.pos), G, 0.5, false); G.spells.hitKind = null; if (!g.dead) g.stun = Math.max(g.stun, 0.5); sfx('pop'); rumble(0.5, 0.3, 90); G.hitStop(0.05); burst(p, { n: 14 + this.chain * 4, color: spore ? 0xd8a0ff : 0xfff0c8, speed: 4, life: 0.4, size: 0.4, flat: true }); return true; }
    return false;
  }
  // a Hushling close by: spells make no sound, so they do nothing
  muted(p) { for (const g of this.G.gloomlings) if (g.hush && !g.dead && g.stun <= 0 && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < g.hush && Math.abs(g.pos.y - p.y) < 6) return g; return null; }
  // something knocked off a foe (a hat, a door, a shell) goes flying and is gone
  toss(o, up = 5) { const p = this.G.player.pos; o.updateWorldMatrix(true, false); o.matrixWorld.decompose(v, q0, v2); const at = v.clone(), s = v2.clone(); this.G.scene.add(o); o.position.copy(at); o.quaternion.copy(q0); o.scale.copy(s); o.userData.global = true; v.set(at.x - p.x, 0, at.z - p.z).normalize(); this.bits.push({ o, vel: new THREE.Vector3(v.x * 7, up + 3, v.z * 7), t: 0, s, r: 4 + Math.random() * 6 }); }
  update(dt) {
    for (let i = this.bits.length - 1; i >= 0; i--) { const b = this.bits[i], o = b.o; b.t += dt; b.vel.y -= 22 * dt; o.position.addScaledVector(b.vel, dt); const gy = groundAt(o.position.x, o.position.z, o.position.y + 1.5) + 0.3; if (o.position.y < gy && b.vel.y < 0) { o.position.y = gy; b.vel.set(b.vel.x * 0.5, b.vel.y * -0.4, b.vel.z * 0.5); b.r *= 0.5; if (b.t < 1.4) sfx('thud', 0.3); } o.rotation.x += b.r * dt; o.rotation.z += b.r * 0.7 * dt; if (b.t > 1.6) o.scale.copy(b.s).multiplyScalar(Math.max(0.01, 1 - (b.t - 1.6) * 3)); if (b.t > 1.92) { this.G.scene.remove(o); this.bits.splice(i, 1); } }
    const G = this.G, pl = G.player, m = this.slash; if (m.visible) { const u = m.userData, s = u.s, k = (u.t += dt) / (s.dur * 0.72), big = s.n > 1; if (k >= 1) m.visible = false; else { m.position.set(pl.pos.x, pl.pos.y + 1.05, pl.pos.z); m.rotation.y = u.yaw - Math.PI / 2 - 1.25 + s.turn * (big ? k * 6.3 : (k - 0.5) * 2.4); m.scale.setScalar(big ? 1.2 : 0.95); m.material.opacity = 0.75 * (1 - k) * Math.min(1, k * 8); } }
    for (let i = this.shots.length - 1; i >= 0; i--) {
      const o = this.shots[i]; o.life -= dt; o.vel.y -= o.g * dt; o.pos.addScaledVector(o.vel, dt); o.mesh.position.copy(o.pos); if (Math.random() < dt * 30) spawn(o.pos, { x: 0, y: 0.5, z: 0 }, { color: o.back ? 0xfff0c8 : o.color, life: 0.35, size: 0.35 });
      if (o.back) { let hit = null; for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - o.pos.x, g.pos.z - o.pos.z) < 1.1 + (g.girth || 0.6) && Math.abs(g.pos.y + 0.8 - o.pos.y) < 2.2 + (g.girth || 0)) { hit = g; break; } if (hit) { hit.returned = true; hit.damage(3, o.pos, G, 9, false); hit.returned = false; this.drop(i); continue; } }
      else if (!G.peace && o.pos.distanceTo(v.set(pl.pos.x, pl.pos.y + 1, pl.pos.z)) < 1.15) { pl.hurt(o.pos, G); this.drop(i); continue; }
      if (o.life <= 0 || G.level !== (o.lv ??= G.level) || o.pos.y < groundAt(o.pos.x, o.pos.z, o.pos.y + 2) + 0.15 || this.wall(o.pos)) this.drop(i);
    }
  }
  wall(q) { for (const c of colliders) if (!c.camOnly && q.y < c.top && q.y > (c.bottom ?? -1e9) && (q.x - c.x) ** 2 + (q.z - c.z) ** 2 < (c.r + 0.25) ** 2) return true; for (const c of this.G.platforms) if (c.solid && c.base !== undefined && q.y < c.top + 0.2 && q.y > c.base - 0.5 && (q.x - c.x) ** 2 + (q.z - c.z) ** 2 < (c.r + 0.3) ** 2) return true; return false; }
}
const v2c = new THREE.Color();
