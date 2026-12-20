// Wisp spells and their combinations. A few simple rules that interact: fire lights and burns, wind pushes and lifts, stone raises ground.
import * as THREE from 'three';
import { groundAt, world } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';

const v3 = new THREE.Vector3(), v3b = new THREE.Vector3();
export const COOLDOWN = { ember: 0.32, gale: 0.75, terra: 1.1, combo: 3.2 };
export const comboKey = (a, b) => [a, b].sort().join('+');
const rockMat = () => patchLit(new THREE.MeshLambertMaterial({ color: 0x8d7f78, flatShading: true }));

export class Spells {
  constructor(G) { this.G = G; this.bolts = []; this.pillars = []; this.whirls = []; this.stones = []; this.meteors = []; this.cd = { ember: 0, gale: 0, terra: 0, combo: 0 }; }

  // Pick what the player most likely means: something in front, close to where they face.
  aim(range, wantFire) {
    const G = this.G, pl = G.player, f = pl.facing(), fx = f.x, fz = f.z; let best = null, bestScore = 0.55;
    const consider = (pos, bonus = 0) => { const dx = pos.x - pl.pos.x, dz = pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d > range || d < 0.01) return; const dot = (dx * fx + dz * fz) / d; const sc = dot + bonus - d / range * 0.25 + (d < 7 ? 0.35 : 0); if (sc > bestScore) { bestScore = sc; best = pos; } };
    for (const g of G.gloomlings) if (!g.dead) consider(v3b.set(g.pos.x, g.pos.y + 0.8, g.pos.z).clone(), 0.1);
    if (wantFire) { for (const b of G.braziers) if (!b.lit) consider(b.top, 0.05); for (const b of G.brambles) if (b.state === 0) consider(b.pos.clone().setY(b.pos.y + 1.4)); }
    return best;
  }
  faceTo(t) { const pl = this.G.player; if (t) pl.yaw = Math.atan2(t.x - pl.pos.x, t.z - pl.pos.z); }

  cast(kind) {
    if (this.cd[kind] > 0) return false; const G = this.G, pl = G.player; this.cd[kind] = COOLDOWN[kind]; G.wisps[kind].pulse = 1;
    if (kind === 'ember') {
      const t = this.aim(34, true); this.faceTo(t); const f = pl.facing(), from = new THREE.Vector3(pl.pos.x + f.x * 0.9, pl.pos.y + 1.35, pl.pos.z + f.z * 0.9);
      const dir = t ? t.clone().sub(from).normalize() : new THREE.Vector3(f.x, 0.02, f.z).normalize();
      const spr = glowSprite(0xffa040, 1.8, 1); G.scene.add(spr); this.bolts.push({ pos: from, vel: dir.multiplyScalar(34), life: 1.4, spr });
      pl.oneShot('Spellcast_Shoot', 0.3, 2.2); sfx('ember'); rumble(0.2, 0.4, 60);
    } else if (kind === 'gale') {
      const t = this.aim(11, false); this.faceTo(t); const f = pl.facing().clone();
      pl.oneShot('Spellcast_Shoot', 0.35, 1.8); sfx('gust'); rumble(0.4, 0.2, 120);
      for (let i = 0; i < 46; i++) { const sp = 0.5; spawn(v3.set(pl.pos.x + f.x, pl.pos.y + 0.6 + Math.random() * 1.6, pl.pos.z + f.z), { x: (f.x + (Math.random() - 0.5) * sp) * (14 + Math.random() * 14), y: (Math.random() - 0.3) * 4, z: (f.z + (Math.random() - 0.5) * sp) * (14 + Math.random() * 14) }, { color: 0xcff6ff, life: 0.55, size: 0.4, drag: 2.5 }); }
      for (const g of G.gloomlings) { if (g.dead) continue; const dx = g.pos.x - pl.pos.x, dz = g.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 11 && (dx * f.x + dz * f.z) / (d || 1) > 0.45) { g.vel.set(f.x * 19, 9, f.z * 19); g.air = true; g.hitT = 0.25; sfx('hit'); } }
      for (const w of this.whirls) { const dx = w.pos.x - pl.pos.x, dz = w.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 12 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) { w.drift.set(f.x * 6, 0, f.z * 6); } } // blow a firewhirl along
      for (const m of this.meteors) { const dx = m.pos.x - pl.pos.x, dz = m.pos.z - pl.pos.z; if (Math.hypot(dx, dz) < 10) { m.dir.set(f.x, 0, f.z); m.speed += 6; } }
      const wm = world.windmill; if (wm && Math.hypot(wm.position.x - pl.pos.x, wm.position.z - pl.pos.z) < 20) G.spinWindmill();
      if (!pl.grounded && !pl.gustJumped) { pl.gustJumped = true; pl.vel.y = Math.max(pl.vel.y, 10.5); pl.launched = true; burst(pl.pos, { n: 14, color: 0xcff6ff, speed: 5, life: 0.4, size: 0.4, flat: true }); } // gust-hop
    } else if (kind === 'terra') {
      const t = this.aim(8, false); let x = pl.pos.x, z = pl.pos.z, under = true;
      if (t) { this.faceTo(t); x = t.x; z = t.z; under = false; }
      const gy = groundAt(x, z, pl.pos.y + 0.5);
      if (gy === -Infinity || pl.pos.y - gy > 14) { this.cd.terra = 0.3; burst(pl.pos, { n: 8, color: 0xb6e36a, speed: 2, life: 0.4, size: 0.3 }); return false; } // nothing to raise
      this.raisePillar(x, gy, z, 4.7, 1.75, 11); pl.oneShot('Spellcast_Raise', 0.4, 1.8);
      if (!under) for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - x, g.pos.z - z) < 2.4) { g.damage(2, v3.set(x, 0, z), G, 2); g.vel.y = 15; }
    }
    return true;
  }

  raisePillar(x, gy, z, h, r, life) {
    const G = this.G; if (this.pillars.length >= 3) this.pillars[0].life = Math.min(this.pillars[0].life, 0.01);
    const geo = new THREE.CylinderGeometry(r * 0.92, r * 1.12, h + 2, 7); geo.translate(0, -(h + 2) / 2, 0);
    const mesh = new THREE.Mesh(geo, rockMat()); mesh.castShadow = true; mesh.receiveShadow = true; mesh.rotation.y = Math.random() * 6; mesh.position.set(x, gy, z); G.scene.add(mesh);
    const cap = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.96, r * 0.92, 0.18, 7), patchLit(new THREE.MeshLambertMaterial({ color: 0x79b84a }))); cap.position.y = 0.02; mesh.add(cap);
    const p = { x, z, r, base: gy, top: gy, target: gy + h, vy: h / 0.32, solid: true, bottom: gy - 1, life, mesh, rising: true };
    G.platforms.push(p); this.pillars.push(p); sfx('terra'); rumble(0.8, 0.3, 260); G.shake(0.3);
    burst(v3.set(x, gy + 0.2, z), { n: 26, color: 0xd9c9a8, speed: 5, life: 0.7, size: 0.5, flat: true, up: 1 });
    return p;
  }

  combo(a, b) {
    if (this.cd.combo > 0) return false; const G = this.G, pl = G.player, key = comboKey(a, b), f = pl.facing().clone(); this.cd.combo = COOLDOWN.combo;
    G.wisps[a].pulse = 1; G.wisps[b].pulse = 1; sfx('combo'); rumble(0.7, 0.7, 260); pl.oneShot('Spellcast_Long', 0.5, 2.2);
    if (key === 'ember+gale') { // Firewhirl: burns, pulls enemies in, and is a column of rising air you can ride
      const t = this.aim(16, true); this.faceTo(t); const x = t ? t.x : pl.pos.x + f.x * 6, z = t ? t.z : pl.pos.z + f.z * 6; let gy = groundAt(x, z, pl.pos.y + 3); if (gy === -Infinity) gy = pl.pos.y - 1;
      this.whirls.push({ pos: new THREE.Vector3(x, gy, z), life: 7.5, t: 0, tick: 0, drift: new THREE.Vector3() });
    } else if (key === 'gale+terra') { // Skystone: a flying stone you ride and steer
      for (const s of this.stones) s.life = Math.min(s.life, 0.01);
      const geo = new THREE.CylinderGeometry(2.3, 1.2, 0.9, 8); geo.translate(0, -0.45, 0);
      const mesh = new THREE.Mesh(geo, rockMat()); mesh.castShadow = true; mesh.position.set(pl.pos.x, pl.pos.y - 0.05, pl.pos.z); G.scene.add(mesh);
      const glow = glowSprite(0x7fe6ff, 6, 0.6); glow.position.y = -1; mesh.add(glow);
      const s = { x: pl.pos.x, z: pl.pos.z, r: 2.3, top: pl.pos.y - 0.05, bottom: pl.pos.y - 1.2, vx: f.x * 8.5, vz: f.z * 8.5, vy: 2.4, solid: true, life: 6.5, mesh };
      G.platforms.push(s); this.stones.push(s); pl.vel.y = 0;
    } else if (key === 'ember+terra') { // Meteor: a molten boulder that rolls, burns and bursts
      const mesh = new THREE.Mesh(new THREE.IcosahedronGeometry(1.25, 0), new THREE.MeshStandardMaterial({ color: 0x3a2a26, emissive: 0xff5a1a, emissiveIntensity: 1.3, flatShading: true, roughness: 0.8 }));
      mesh.castShadow = true; G.scene.add(mesh); const glow = glowSprite(0xff7a2a, 7, 0.6); mesh.add(glow);
      this.meteors.push({ pos: new THREE.Vector3(pl.pos.x + f.x * 2, pl.pos.y + 1.4, pl.pos.z + f.z * 2), dir: f.clone(), speed: 15, vy: 3, life: 3.4, mesh, hit: new Set() });
    }
    return true;
  }

  // Fire touches the world: light braziers, burn brambles, hurt gloomlings.
  fireAt(pos, r, dmg) {
    const G = this.G; let hit = false;
    for (const b of G.braziers) if (!b.lit && b.top.distanceTo(pos) < r + 1.2) { b.light(G); hit = true; }
    for (const b of G.brambles) if (b.state === 0 && Math.hypot(b.pos.x - pos.x, b.pos.z - pos.z) < r + 1.3 && Math.abs(b.pos.y + 1.5 - pos.y) < r + 2.5) { b.ignite(); hit = true; }
    if (dmg) for (const g of G.gloomlings) if (!g.dead && Math.hypot(g.pos.x - pos.x, g.pos.z - pos.z) < r + 0.9 && Math.abs(g.pos.y + 0.8 - pos.y) < r + 1.4) { g.damage(dmg, pos, G); hit = true; }
    return hit;
  }

  update(dt) {
    const G = this.G, pl = G.player; for (const k in this.cd) this.cd[k] = Math.max(0, this.cd[k] - dt);
    // ember bolts
    for (let i = this.bolts.length - 1; i >= 0; i--) {
      const b = this.bolts[i]; b.life -= dt; b.pos.addScaledVector(b.vel, dt); b.spr.position.copy(b.pos); b.spr.scale.setScalar(1.6 + Math.random() * 0.5);
      for (let k = 0; k < 2; k++) spawn(b.pos, { x: (Math.random() - 0.5) * 2, y: (Math.random() - 0.5) * 2, z: (Math.random() - 0.5) * 2 }, { color: k ? 0xffd070 : 0xff7a2a, life: 0.35, size: 0.4 });
      const hit = this.fireAt(b.pos, 0.5, 1), ground = b.pos.y < groundAt(b.pos.x, b.pos.z, b.pos.y + 3) + 0.1;
      if (hit || ground || b.life <= 0) { burst(b.pos, { n: 16, color: 0xffa040, speed: 5, life: 0.45, size: 0.45 }); G.scene.remove(b.spr); this.bolts.splice(i, 1); }
    }
    // pillars
    for (let i = this.pillars.length - 1; i >= 0; i--) {
      const p = this.pillars[i];
      if (p.rising) { p.top = Math.min(p.target, p.top + p.vy * dt); if (p.top >= p.target) { p.rising = false; p.vy = 0; if (pl.standingOn === p) { pl.vel.y = 10.5; pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.coyote = 0.12; } } }
      p.life -= dt; if (p.life < 1) { p.mesh.position.x = p.x + (Math.random() - 0.5) * 0.08; }
      if (p.life <= 0) { p.solid = false; p.top -= 14 * dt; if (p.top < p.base - 1) { burst(v3.set(p.x, p.base + 0.3, p.z), { n: 18, color: 0xd9c9a8, speed: 4, life: 0.6, size: 0.5, flat: true }); G.scene.remove(p.mesh); G.platforms.splice(G.platforms.indexOf(p), 1); this.pillars.splice(i, 1); continue; } }
      p.mesh.position.y = p.top;
    }
    // skystones
    for (let i = this.stones.length - 1; i >= 0; i--) {
      const s = this.stones[i]; s.life -= dt;
      if (pl.standingOn === s) { const f = pl.facing(); s.vx += (f.x * 8.5 - s.vx) * Math.min(1, dt * 2.5); s.vz += (f.z * 8.5 - s.vz) * Math.min(1, dt * 2.5); } // steer by facing
      s.x += s.vx * dt; s.z += s.vz * dt; s.top += s.vy * dt; s.bottom = s.top - 1.2; s.mesh.position.set(s.x, s.top, s.z); s.mesh.rotation.y += dt * 0.8;
      if (Math.random() < dt * 30) spawn(v3.set(s.x + (Math.random() - 0.5) * 3, s.top - 0.8, s.z + (Math.random() - 0.5) * 3), { x: 0, y: -2, z: 0 }, { color: 0x9fefff, life: 0.6, size: 0.35 });
      if (s.life < 1.2) s.mesh.position.x += (Math.random() - 0.5) * 0.1;
      if (s.life <= 0) { burst(v3.set(s.x, s.top, s.z), { n: 24, color: 0xbfd8d0, speed: 5, life: 0.6, size: 0.5 }); sfx('land'); G.scene.remove(s.mesh); G.platforms.splice(G.platforms.indexOf(s), 1); this.stones.splice(i, 1); }
    }
    // firewhirls
    for (let i = this.whirls.length - 1; i >= 0; i--) {
      const w = this.whirls[i]; w.life -= dt; w.t += dt; w.tick -= dt; w.pos.addScaledVector(w.drift, dt); w.drift.multiplyScalar(Math.max(0, 1 - dt * 0.6));
      const gy = groundAt(w.pos.x, w.pos.z, w.pos.y + 3); if (gy > -1e8) w.pos.y = gy;
      const str = Math.min(1, w.life, w.t * 3);
      for (let k = 0; k < 7; k++) { const h = Math.random() * 15, a = w.t * 9 + h * 0.9 + k, r = (0.8 + h * 0.16) * str; spawn(v3.set(w.pos.x + Math.cos(a) * r, w.pos.y + h, w.pos.z + Math.sin(a) * r), { x: -Math.sin(a) * 5, y: 6 + Math.random() * 4, z: Math.cos(a) * 5 }, { color: h < 5 ? 0xff6a1a : (Math.random() < 0.5 ? 0xffc060 : 0xa8eeff), life: 0.6, size: 0.75 * str, drag: 0.8 }); }
      const dx = pl.pos.x - w.pos.x, dz = pl.pos.z - w.pos.z, d = Math.hypot(dx, dz);
      if (d < 3.4 && pl.pos.y > w.pos.y - 1 && pl.pos.y < w.pos.y + 15) { pl.lift = Math.max(pl.lift, 14 * str); if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; } pl.launched = true; }
      if (w.tick <= 0) { w.tick = 0.45; this.fireAt(v3.set(w.pos.x, w.pos.y + 1.5, w.pos.z), 3.2, 1); for (const g of G.gloomlings) { if (g.dead || g.air) continue; const gx = w.pos.x - g.pos.x, gz = w.pos.z - g.pos.z, gd = Math.hypot(gx, gz); if (gd < 9 && gd > 0.5) { g.pos.x += gx / gd * 0.9; g.pos.z += gz / gd * 0.9; } } }
      if (w.life <= 0) this.whirls.splice(i, 1);
    }
    // meteors
    for (let i = this.meteors.length - 1; i >= 0; i--) {
      const m = this.meteors[i]; m.life -= dt; m.pos.x += m.dir.x * m.speed * dt; m.pos.z += m.dir.z * m.speed * dt; m.vy -= 30 * dt; m.pos.y += m.vy * dt;
      const gy = groundAt(m.pos.x, m.pos.z, m.pos.y + 2); if (gy > -1e8 && m.pos.y < gy + 1.2) { m.pos.y = gy + 1.2; if (m.vy < -6) { m.vy = -m.vy * 0.35; G.shake(0.2); } else m.vy = 0; }
      m.mesh.position.copy(m.pos); m.mesh.rotateOnWorldAxis(v3.set(m.dir.z, 0, -m.dir.x), m.speed * dt / 1.25);
      for (let k = 0; k < 3; k++) spawn(m.pos, { x: (Math.random() - 0.5) * 3, y: 1 + Math.random() * 3, z: (Math.random() - 0.5) * 3 }, { color: k ? 0xff7a2a : 0xffd070, life: 0.6, size: 0.7 });
      this.fireAt(m.pos, 0.9, 0);
      let boom = m.life <= 0 || m.pos.y < -30;
      for (const g of G.gloomlings) if (!g.dead && !m.hit.has(g) && g.pos.distanceTo(m.pos) < 2.4) { m.hit.add(g); g.damage(3, m.pos, G, 14); }
      if (boom) { burst(m.pos, { n: 60, color: 0xff8a2a, speed: 11, life: 0.9, size: 0.9 }); burst(m.pos, { n: 30, color: 0xffe08a, speed: 6, life: 0.6, size: 0.6 }); this.fireAt(m.pos, 5, 3); sfx('terra'); G.shake(0.6); rumble(1, 1, 300); G.scene.remove(m.mesh); this.meteors.splice(i, 1); }
    }
  }
}
