// Things that live on the islands: wisps, motes, braziers, brambles, gloomlings, the heartstone, the keeper.
import * as THREE from 'three';
import { P, groundAt, colliders, POND } from './world.js';
import { patchLit, patchTree } from './shaders.js';
import { burst, spawn, glowSprite, GLOW } from './fx.js';
import { sfx } from './audio.js';
import { WISP_INFO } from './ui.js';

const v3 = new THREE.Vector3(), v3b = new THREE.Vector3();
export const WISP_COL = { ember: 0xff8a3c, gale: 0x7fe6ff, terra: 0xb6e36a, tide: 0x5a9cff };

// ---------- wisps ----------
function faceTexture(hex) {
  const c = document.createElement('canvas'); c.width = c.height = 128; const x = c.getContext('2d');
  const gr = x.createRadialGradient(64, 58, 4, 64, 64, 56); gr.addColorStop(0, '#ffffff'); gr.addColorStop(0.45, hex); gr.addColorStop(0.85, hex); gr.addColorStop(1, 'rgba(255,255,255,0)');
  x.fillStyle = gr; x.beginPath(); x.arc(64, 64, 58, 0, 7); x.fill();
  x.fillStyle = '#2a2233'; for (const ex of [44, 84]) { x.beginPath(); x.ellipse(ex, 60, 8, 12, 0, 0, 7); x.fill(); }
  x.fillStyle = '#fff'; for (const ex of [47, 87]) { x.beginPath(); x.arc(ex, 55, 3.4, 0, 7); x.fill(); }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t;
}
export class Wisp {
  constructor(kind, pos, scene) {
    this.kind = kind; this.color = WISP_COL[kind]; this.friend = false; this.home = pos.clone(); this.t = Math.random() * 10; this.slot = 0; this.pulse = 0;
    this.obj = new THREE.Group(); this.obj.position.copy(pos);
    this.glow = glowSprite(this.color, 3.2, 0.75); this.obj.add(this.glow);
    this.face = new THREE.Sprite(new THREE.SpriteMaterial({ map: faceTexture(WISP_INFO[kind].color), transparent: true, depthWrite: false, fog: false })); this.face.scale.setScalar(0.78); this.face.renderOrder = 21; this.obj.add(this.face);
    scene.add(this.obj);
  }
  update(dt, G) {
    this.t += dt; this.pulse = Math.max(0, this.pulse - dt * 2);
    const p = this.obj.position, blink = (this.t % 3.7) < 0.12 ? 0.15 : 1;
    this.face.scale.set(0.78 * (1 + this.pulse * 0.6), 0.78 * blink * (1 + this.pulse * 0.6), 1); this.glow.scale.setScalar(3.2 + Math.sin(this.t * 3) * 0.3 + this.pulse * 3);
    if (this.friend) {
      const pl = G.player, a = G.time * 1.1 + this.slot * 2.2, r = 1.25;
      v3.set(pl.pos.x + Math.cos(a) * r, pl.pos.y + 1.9 + Math.sin(this.t * 2.3) * 0.22 + this.slot * 0.25, pl.pos.z + Math.sin(a) * r);
      p.lerp(v3, Math.min(1, dt * 7));
    } else { p.y = this.home.y + Math.sin(this.t * 1.6) * 0.3; }
    if (Math.random() < dt * 9) spawn(p, { x: (Math.random() - 0.5) * 0.6, y: 0.5 + Math.random() * 0.5, z: (Math.random() - 0.5) * 0.6 }, { color: this.color, life: 0.7, size: 0.2 });
  }
}

// ---------- motes (collectable light) ----------
const MOTE_CAP = 220;
export class Motes {
  constructor(scene) {
    this.pos = new Float32Array(MOTE_CAP * 3).fill(-9999); this.base = []; this.alive = new Uint8Array(MOTE_CAP); this.count = 0; this.vy = new Float32Array(MOTE_CAP); this.fixedCount = 0;
    const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(this.pos, 3));
    this.points = new THREE.Points(geo, new THREE.PointsMaterial({ map: GLOW.tex, color: 0xfff0a8, size: 1.15, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false, fog: false, sizeAttenuation: true }));
    this.points.frustumCulled = false; this.points.renderOrder = 19; scene.add(this.points);
  }
  add(p, fixed = true) { let i = this.count; if (i >= MOTE_CAP) { i = this.fixedCount + Math.floor(Math.random() * (MOTE_CAP - this.fixedCount)); } else this.count++; this.base[i] = p.clone(); this.alive[i] = 1; this.vy[i] = fixed ? 0 : 6; this.pos.set([p.x, p.y, p.z], i * 3); if (fixed) this.fixedCount = this.count; return i; }
  update(dt, G) {
    const pl = G.player.pos; let got = 0;
    for (let i = 0; i < this.count; i++) {
      if (!this.alive[i]) continue; const b = this.base[i];
      if (this.vy[i] !== 0) { this.vy[i] -= 20 * dt; b.y += this.vy[i] * dt; const gy = groundAt(b.x, b.z, b.y + 2) + 0.9; if (b.y < gy) { b.y = gy; this.vy[i] = 0; } }
      const dx = pl.x - b.x, dy = pl.y + 1 - b.y, dz = pl.z - b.z, d = Math.sqrt(dx * dx + dy * dy + dz * dz);
      if (d < 1.5) { this.alive[i] = 0; this.pos[i * 3 + 1] = -9999; got++; burst(b, { n: 6, color: 0xfff0a8, speed: 2.5, life: 0.4, size: 0.3 }); if (i < this.fixedCount) G.state.motesTaken[i] = 1; continue; }
      if (d < 4.6) { const s = (1 - d / 4.6) * 22 * dt / d; b.x += dx * s; b.y += dy * s; b.z += dz * s; }
      this.pos[i * 3] = b.x; this.pos[i * 3 + 1] = b.y + Math.sin(G.time * 2.4 + i) * 0.18; this.pos[i * 3 + 2] = b.z;
    }
    this.points.geometry.attributes.position.needsUpdate = true;
    if (got) G.addMotes(got);
  }
  kill(i) { this.alive[i] = 0; this.pos[i * 3 + 1] = -9999; }
}

// ---------- braziers ----------
export class Brazier {
  constructor(id, pos, scene) {
    this.id = id; this.pos = pos.clone(); this.lit = false; this.t = 0; this.grow = 0;
    const g = new THREE.Group(); g.position.copy(pos);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8794 })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4658 }));
    const add = (geo, mat, y) => { const m = new THREE.Mesh(geo, mat); m.position.y = y; m.castShadow = true; m.receiveShadow = true; g.add(m); return m; };
    add(new THREE.CylinderGeometry(1.1, 1.35, 0.5, 8), stone, 0.25); add(new THREE.CylinderGeometry(0.42, 0.62, 1.5, 8), stone, 1.2); add(new THREE.CylinderGeometry(1.05, 0.5, 0.6, 10), dark, 2.2);
    this.coal = add(new THREE.CylinderGeometry(0.9, 0.9, 0.12, 10), new THREE.MeshBasicMaterial({ color: 0x1d1b26 }), 2.5); this.coal.castShadow = false;
    this.flame = glowSprite(0xffa040, 0.01, 1); this.flame.position.y = 3.2; g.add(this.flame);
    this.halo = glowSprite(0xff7a2a, 0.01, 0.35); this.halo.position.y = 3; g.add(this.halo);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 2.6);
    colliders.push({ x: pos.x, z: pos.z, r: 1.0, top: pos.y + 2.4 });
  }
  light(G, quiet = false) {
    if (this.lit) return; this.lit = true; this.coal.material.color.set(0xffc76a);
    if (!quiet) { sfx('brazier'); burst(this.top, { n: 50, color: 0xffb060, speed: 8, life: 1.2, size: 0.5, up: 3 }); G.onBrazier(this); } else this.grow = 1;
  }
  update(dt, G) {
    if (!this.lit) return; this.t += dt; this.grow = Math.min(1, this.grow + dt * 0.45);
    const f = 1 + Math.sin(this.t * 13) * 0.12 + Math.sin(this.t * 7.3) * 0.1;
    this.flame.scale.set(2.6 * f, 3.6 * f, 1); this.halo.scale.setScalar(11 + Math.sin(this.t * 3) * 0.8);
    if (Math.random() < dt * 26) spawn(v3.set(this.top.x + (Math.random() - 0.5) * 0.9, this.top.y, this.top.z + (Math.random() - 0.5) * 0.9), { x: (Math.random() - 0.5) * 0.5, y: 2.2 + Math.random() * 2, z: (Math.random() - 0.5) * 0.5 }, { color: Math.random() < 0.5 ? 0xffa23c : 0xffe08a, life: 0.9, size: 0.45, drag: 0.6 });
  }
  get radius() { return this.lit ? 17 * (1 - Math.pow(1 - this.grow, 3)) : 0; }
}

// ---------- springs (Mistmere's braziers: wake them with water) ----------
export class Spring {
  constructor(id, pos, scene) {
    this.id = id; this.pos = pos.clone(); this.lit = false; this.t = 0; this.grow = 0;
    const g = new THREE.Group(); g.position.copy(pos);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8c8794 }));
    const rim = new THREE.Mesh(new THREE.TorusGeometry(1.5, 0.42, 7, 14), stone); rim.rotation.x = Math.PI / 2; rim.position.y = 0.4; rim.castShadow = true; rim.receiveShadow = true; g.add(rim);
    this.pool = new THREE.Mesh(new THREE.CylinderGeometry(1.45, 1.45, 0.3, 14), new THREE.MeshBasicMaterial({ color: 0x23222e })); this.pool.position.y = 0.3; g.add(this.pool);
    const spout = new THREE.Mesh(new THREE.CylinderGeometry(0.28, 0.42, 1.5, 7), stone); spout.position.y = 0.9; spout.castShadow = true; g.add(spout);
    this.halo = glowSprite(0x5a9cff, 0.01, 0.4); this.halo.position.y = 2; g.add(this.halo);
    scene.add(g); this.obj = g; this.top = pos.clone().setY(pos.y + 1.2);
    colliders.push({ x: pos.x, z: pos.z, r: 1.7, top: pos.y + 0.9 });
  }
  // Water wakes a spring, unless thorns still choke it.
  wake(G, quiet = false) {
    if (this.lit) return false;
    if (!quiet && G.brambles.some((b) => b.state !== 2 && Math.hypot(b.pos.x - this.pos.x, b.pos.z - this.pos.z) < 3.4)) { G.hintOnce('choked', 'Thorns are choking this spring. Burn them first, then bring water.'); burst(this.top, { n: 10, color: 0x8fb8ff, speed: 3, life: 0.5, size: 0.35 }); return false; }
    this.lit = true; this.pool.material.color.set(0x7fd0ff);
    if (!quiet) { sfx('brazier'); burst(this.top, { n: 60, color: 0x8fd0ff, speed: 9, life: 1.2, size: 0.5, up: 5, gravity: 14 }); G.onSpring(this); } else this.grow = 1;
    return true;
  }
  update(dt, G) {
    if (!this.lit) return; this.t += dt; this.grow = Math.min(1, this.grow + dt * 0.45);
    this.halo.scale.setScalar(9 + Math.sin(this.t * 3) * 0.8);
    for (let k = 0; k < 2; k++) if (Math.random() < dt * 40) spawn(v3.set(this.top.x, this.top.y + 0.4, this.top.z), { x: (Math.random() - 0.5) * 2.6, y: 6 + Math.random() * 2.5, z: (Math.random() - 0.5) * 2.6 }, { color: Math.random() < 0.5 ? 0x8fd0ff : 0xe8f8ff, life: 0.95, size: 0.4, drag: 0.3, gravity: 15 });
  }
  get radius() { return this.lit ? 17 * (1 - Math.pow(1 - this.grow, 3)) : 0; }
}

// ---------- seed pods: water them and they become bouncy leaf pads ----------
export class SeedPod {
  constructor(pos, height, scene) {
    this.pos = pos.clone(); this.h = height; this.grown = false; this.t = 0; this.scene = scene; this.plat = null;
    this.bulb = new THREE.Mesh(new THREE.SphereGeometry(0.55, 8, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }))); this.bulb.scale.set(1, 1.3, 1); this.bulb.position.copy(pos).y += 0.5; this.bulb.castShadow = true; scene.add(this.bulb);
    this.tip = new THREE.Mesh(new THREE.ConeGeometry(0.22, 0.6, 5), patchLit(new THREE.MeshLambertMaterial({ color: 0x6fbf5a }))); this.tip.position.copy(pos).y += 1.4; scene.add(this.tip);
  }
  grow(G) {
    if (this.grown) return false; this.grown = true; this.bulb.visible = false; this.tip.visible = false; sfx('windmill');
    const stalkG = new THREE.CylinderGeometry(0.22, 0.34, 1, 6); stalkG.translate(0, 0.5, 0);
    this.stalk = new THREE.Mesh(stalkG, patchLit(new THREE.MeshLambertMaterial({ color: 0x4f9a4a }))); this.stalk.position.copy(this.pos); this.stalk.castShadow = true; this.scene.add(this.stalk);
    this.pad = new THREE.Group(); const leaf = new THREE.Mesh(new THREE.CylinderGeometry(1.75, 1.3, 0.32, 9), patchLit(new THREE.MeshLambertMaterial({ color: 0x7ed957, flatShading: true }))); leaf.position.y = -0.16; leaf.castShadow = true; leaf.receiveShadow = true; this.pad.add(leaf);
    const dot = new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.7, 0.06, 9), patchLit(new THREE.MeshLambertMaterial({ color: 0xff9ec4 }))); dot.position.y = 0.02; this.pad.add(dot); this.scene.add(this.pad);
    this.plat = { x: this.pos.x, z: this.pos.z, r: 1.75, top: this.pos.y, bottom: this.pos.y - 0.4, solid: true, bounce: 17, bounceT: 0 }; G.platforms.push(this.plat);
    burst(this.pos, { n: 24, color: 0x9be87a, speed: 5, life: 0.7, size: 0.4, up: 3 });
    return true;
  }
  update(dt, G) {
    if (!this.grown) { this.t += dt; this.tip.rotation.z = Math.sin(this.t * 2) * 0.2; return; }
    this.t = Math.min(1, this.t + dt * 2.2); const e = 1 - Math.pow(1 - Math.min(1, this.t), 3), p = this.plat;
    p.top = this.pos.y + this.h * e; p.bottom = p.top - 0.4; p.bounceT = Math.max(0, p.bounceT - dt);
    this.stalk.scale.y = Math.max(0.01, this.h * e - 0.2); const sq = 1 - Math.sin(p.bounceT / 0.35 * Math.PI) * 0.35;
    this.pad.position.set(this.pos.x, p.top - (1 - sq) * 0.5, this.pos.z); this.pad.scale.set(1 + (1 - sq) * 0.4, sq, 1 + (1 - sq) * 0.4);
  }
}

// ---------- brambles (burn them) ----------
export class Bramble {
  constructor(pos, scene, rand, group = 0) {
    this.group = group; this.pos = pos.clone(); this.state = 0; this.t = 0; this.col = { x: pos.x, z: pos.z, r: 1.35, top: pos.y + 3.2 }; colliders.push(this.col);
    const g = new THREE.Group(); g.position.copy(pos);
    const mat = patchLit(new THREE.MeshLambertMaterial({ color: 0x4b2f4f, flatShading: true })), thorn = patchLit(new THREE.MeshLambertMaterial({ color: 0x2c1f38, flatShading: true }));
    for (let i = 0; i < 5; i++) { const m = new THREE.Mesh(new THREE.IcosahedronGeometry(0.75 + rand() * 0.5, 0), mat); m.position.set((rand() - 0.5) * 1.5, 0.5 + rand() * 1.9, (rand() - 0.5) * 1.5); m.scale.y = 0.8 + rand() * 0.6; m.castShadow = true; g.add(m); }
    for (let i = 0; i < 9; i++) { const m = new THREE.Mesh(new THREE.ConeGeometry(0.16, 1.2, 4), thorn); m.position.set((rand() - 0.5) * 2, 0.6 + rand() * 2.2, (rand() - 0.5) * 2); m.rotation.set(rand() * 3, rand() * 3, rand() * 3); g.add(m); }
    scene.add(g); this.obj = g;
  }
  ignite() { if (this.state === 0) { this.state = 1; this.t = 0; sfx('burn'); } }
  douse() { if (this.state === 1 && this.t < 1.2) { this.state = 0; this.obj.scale.setScalar(1); return true; } return false; } // water saves a burning bramble
  update(dt, G) {
    if (this.state !== 1) return; this.t += dt;
    for (let k = 0; k < 3; k++) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 2, this.pos.y + Math.random() * 2.5, this.pos.z + (Math.random() - 0.5) * 2), { x: 0, y: 3 + Math.random() * 3, z: 0 }, { color: Math.random() < 0.6 ? 0xff7a2a : 0xffd060, life: 0.8, size: 0.6, drag: 0.5 });
    const pl = G.player; if (Math.hypot(pl.pos.x - this.pos.x, pl.pos.z - this.pos.z) < 2.2 && pl.pos.y > this.pos.y + 1 && pl.pos.y < this.pos.y + 9) pl.lift = Math.max(pl.lift, 10); // hot air rises
    if (this.t > 0.45) for (const b of G.brambles) if (b.state === 0 && b.pos.distanceTo(this.pos) < 3.6) b.ignite(); // fire spreads
    this.obj.scale.setScalar(Math.max(0.01, 1 - Math.max(0, this.t - 0.6) / 1.1));
    if (this.t > 1.7) { this.state = 2; this.obj.visible = false; const i = colliders.indexOf(this.col); if (i >= 0) colliders.splice(i, 1); burst(this.pos, { n: 20, color: 0x8a8a8a, speed: 3, life: 0.8, size: 0.5, up: 2 }); }
  }
}

// ---------- gloomlings ----------
const gloomGeo = new THREE.SphereGeometry(0.8, 14, 10), eyeGeo = new THREE.SphereGeometry(0.13, 6, 5);
export class Gloomling {
  constructor(pos, scene, isle = 'main') {
    this.isle = isle; this.soak = 0; this.home = pos.clone(); this.pos = pos.clone(); this.vel = new THREE.Vector3(); this.hp = 2; this.dead = false; this.t = Math.random() * 9; this.air = false; this.hitT = 0; this.wander = Math.random() * 6.28; this.fleeT = 0;
    const g = new THREE.Group();
    this.body = new THREE.Mesh(gloomGeo, new THREE.MeshLambertMaterial({ color: 0x1a1426, emissive: 0x180f2e })); this.body.castShadow = true; this.body.position.y = 0.75; g.add(this.body);
    const em = new THREE.MeshBasicMaterial({ color: 0xe8e2ff }); for (const s of [-1, 1]) { const e = new THREE.Mesh(eyeGeo, em); e.position.set(s * 0.3, 0.95, 0.66); g.add(e); }
    const aura = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x000000, transparent: true, opacity: 0.55, depthWrite: false })); aura.scale.setScalar(4.2); aura.position.y = 0.7; g.add(aura);
    scene.add(g); this.obj = g;
  }
  damage(n, from, G, knock = 9) {
    if (this.dead) return; this.hp -= n; this.hitT = 0.25; sfx('hit');
    const dx = this.pos.x - from.x, dz = this.pos.z - from.z, d = Math.hypot(dx, dz) || 1; this.vel.set(dx / d * knock, 6, dz / d * knock); this.air = true;
    burst(v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z), { n: 10, color: 0xb9a2ff, speed: 4, life: 0.4, size: 0.4 });
    if (this.hp <= 0) this.die(G, true);
  }
  die(G, drop) {
    if (this.dead) return; this.dead = true; this.obj.visible = false; sfx('pop');
    v3.set(this.pos.x, this.pos.y + 0.8, this.pos.z); burst(v3, { n: 26, color: 0x6a4fb0, speed: 6, life: 0.7, size: 0.6 }); burst(v3, { n: 12, color: 0xfff0a8, speed: 3, life: 0.9, size: 0.35, up: 2 });
    if (drop) for (let i = 0; i < 3; i++) G.motes.add(v3b.set(this.pos.x + (Math.random() - 0.5) * 1.6, this.pos.y + 1.2, this.pos.z + (Math.random() - 0.5) * 1.6), false); else G.addMotes(3);
  }
  update(dt, G) {
    if (this.dead) return; this.t += dt; this.hitT -= dt; this.soak = Math.max(0, this.soak - dt); const p = this.pos, pl = G.player;
    const gy = groundAt(p.x, p.z, p.y + 1.5);
    if (this.air) { this.vel.y -= 30 * dt; p.addScaledVector(this.vel, dt); if (p.y <= gy && this.vel.y < 0) { p.y = gy; this.air = false; this.vel.set(0, 0, 0); } if (p.y < -25) { this.die(G, false); return; } }
    else if (gy === -Infinity) { this.air = true; }
    else {
      const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz); let mx = 0, mz = 0, sp = 0;
      const lightPush = G.lightPushAt(p.x, p.z);
      if (lightPush) { mx = lightPush.x; mz = lightPush.z; sp = 5; }                                  // light drives them out
      else if (!G.peace && d < 16 && Math.abs(pl.pos.y - p.y) < 6 && !G.inLight(pl.pos.x, pl.pos.z, 1.5)) { mx = dx / d; mz = dz / d; sp = 4.6; }
      else { this.wander += (Math.random() - 0.5) * dt * 3; const hx = this.home.x - p.x, hz = this.home.z - p.z, hd = Math.hypot(hx, hz); if (hd > 6) { mx = hx / hd; mz = hz / hd; } else { mx = Math.cos(this.wander); mz = Math.sin(this.wander); } sp = 1.3; }
      if (this.soak > 0) { sp *= 0.4; if (Math.random() < dt * 8) spawn(v3.set(p.x, p.y + 1.2, p.z), { x: 0, y: -1, z: 0 }, { color: 0x8fd0ff, life: 0.5, size: 0.25, gravity: 8 }); } // soaked gloomlings are slow
      const nx = p.x + mx * sp * dt, nz = p.z + mz * sp * dt;
      if (groundAt(nx, nz, p.y + 1.5) > -1e8 && !(sp < 5 && G.inLight(nx, nz, 0))) { p.x = nx; p.z = nz; } // never walk off the edge or into light
      p.y = groundAt(p.x, p.z, p.y + 1.5);
      if (sp > 0) this.obj.rotation.y = Math.atan2(mx, mz);
      if (!G.peace && d < 1.45 && Math.abs(pl.pos.y - p.y) < 1.7) pl.hurt(p, G);
    }
    const hop = this.air ? 0 : Math.abs(Math.sin(this.t * 6)) * 0.45, sq = 1 + Math.sin(this.t * 12) * 0.08;
    this.obj.position.set(p.x, p.y + hop, p.z); this.body.scale.set(1 / sq, sq * (this.hitT > 0 ? 0.6 : 1), 1 / sq);
    this.body.material.emissive.setHex(this.hitT > 0 ? 0xffffff : 0x180f2e);
  }
}

// ---------- the heartstone ----------
export class Heart {
  constructor(pos, scene, scale = 1) {
    this.pos = pos.clone(); this.ready = false; this.awake = false; this.t = 0; this.wave = 0;
    const g = new THREE.Group(); g.position.copy(pos); g.scale.setScalar(scale);
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a94a6 }));
    const dais = new THREE.Mesh(new THREE.CylinderGeometry(5.2, 5.8, 0.5, 20), stone); dais.position.y = 0.2; dais.receiveShadow = true; g.add(dais);
    const ring = new THREE.Mesh(new THREE.TorusGeometry(3.4, 0.18, 6, 28), new THREE.MeshBasicMaterial({ color: 0x3a3c55 })); ring.rotation.x = Math.PI / 2; ring.position.y = 0.5; g.add(ring); this.ring = ring;
    this.mat = new THREE.MeshStandardMaterial({ color: 0x3b3f5c, emissive: 0x10121f, roughness: 0.25, metalness: 0.1, flatShading: true });
    this.crystal = new THREE.Mesh(new THREE.OctahedronGeometry(1.5, 0), this.mat); this.crystal.scale.set(1, 2.1, 1); this.crystal.position.y = 5; this.crystal.castShadow = true; g.add(this.crystal);
    this.shards = []; for (let i = 0; i < 5; i++) { const s = new THREE.Mesh(new THREE.OctahedronGeometry(0.35, 0), this.mat); g.add(s); this.shards.push(s); }
    this.glow = glowSprite(0xffd27a, 0.01, 0.9); this.glow.position.y = 5; g.add(this.glow);
    this.runes = []; for (let i = 0; i < 3; i++) { const a = i / 3 * 6.283 + 0.5; const m = new THREE.Mesh(new THREE.BoxGeometry(0.7, 2.2, 0.7), new THREE.MeshBasicMaterial({ color: 0x2c2e44 })); m.position.set(Math.cos(a) * 4.3, 1.4, Math.sin(a) * 4.3); m.rotation.y = -a; g.add(m); this.runes.push(m); const base = new THREE.Mesh(new THREE.BoxGeometry(1.1, 0.5, 1.1), stone); base.position.set(Math.cos(a) * 4.3, 0.5, Math.sin(a) * 4.3); base.rotation.y = -a; g.add(base); }
    scene.add(g); this.obj = g; colliders.push({ x: pos.x, z: pos.z, r: 1.2 * scale, top: pos.y + 1.2 * scale });
  }
  setProgress(n) { this.runes.forEach((r, i) => r.material.color.set(i < n ? 0xffc46a : 0x2c2e44)); if (n >= 3 && !this.ready) { this.ready = true; this.ring.material.color.set(0xffd27a); } }
  update(dt, G) {
    this.t += dt; const lvl = this.awake ? 1 : this.ready ? 0.45 + Math.sin(this.t * 3) * 0.15 : 0.03;
    this.crystal.rotation.y += dt * (this.awake ? 0.9 : this.ready ? 0.5 : 0.12); this.crystal.position.y = 5 + Math.sin(this.t * 1.3) * 0.3;
    this.mat.emissive.setRGB(1.0 * lvl * 1.6, 0.62 * lvl * 1.6, 0.3 * lvl * 1.6); this.mat.color.setHex(this.awake ? 0xffd9a0 : this.ready ? 0x8a7a8c : 0x3b3f5c);
    this.glow.scale.setScalar(lvl > 0.1 ? 7 + lvl * 12 + Math.sin(this.t * 2) : 0.01);
    this.shards.forEach((s, i) => { const a = this.t * (0.5 + lvl) + i * 1.256; s.position.set(Math.cos(a) * 2.6, 5 + Math.sin(a * 1.7 + i) * 1.2, Math.sin(a) * 2.6); s.rotation.set(a, a * 1.3, 0); });
    if ((this.ready || this.awake) && Math.random() < dt * 14) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 6, this.pos.y + 0.5, this.pos.z + (Math.random() - 0.5) * 6), { x: 0, y: 1.5 + Math.random() * 2, z: 0 }, { color: 0xffd27a, life: 1.6, size: 0.3, drag: 0.2 });
  }
}

// ---------- the keeper ----------
export class Keeper {
  constructor(gltf, pos, scene) {
    this.pos = pos.clone(); this.model = gltf.scene; this.model.scale.setScalar(0.78); this.model.position.copy(pos); this.model.rotation.y = 0.6;
    this.model.traverse((o) => { if (o.isMesh) { o.castShadow = true; o.frustumCulled = false; } if (['Knife_Offhand', '1H_Crossbow', '2H_Crossbow', 'Knife', 'Throwable'].includes(o.name)) o.visible = false; });
    patchTree(this.model);
    this.mixer = new THREE.AnimationMixer(this.model); const clip = gltf.animations.find((a) => a.name === 'Idle'); if (clip) this.mixer.clipAction(clip).play();
    this.cheer = gltf.animations.find((a) => a.name === 'Cheer');
    scene.add(this.model); colliders.push({ x: pos.x, z: pos.z, r: 0.6, top: pos.y + 2 });
  }
  update(dt, G) { this.mixer.update(dt); const d = G.player.pos.clone().sub(this.pos); if (d.length() < 9) { const want = Math.atan2(d.x, d.z); let dd = want - this.model.rotation.y; dd = Math.atan2(Math.sin(dd), Math.cos(dd)); this.model.rotation.y += dd * Math.min(1, dt * 4); } }
}

// ---------- level layout ----------
export function populate(G, assets, rand) {
  const s = G.scene, M = (lx, lz, up = 1.1) => P('main', lx, lz, up);
  G.wisps = { ember: new Wisp('ember', P('home', 5.5, -2.5, 1.5), s), gale: new Wisp('gale', P('main', -26, -8, 1.8), s), terra: new Wisp('terra', P('main', -4, -40, 1.6), s), tide: new Wisp('tide', P('mist', -24, 6, 1.6), s) };
  G.braziers = [new Brazier(0, P('main', 6, 34), s), new Brazier(1, P('main', 22, -30), s), new Brazier(2, P('perch', 0, 0), s)];
  G.brambles = []; for (let i = 0; i < 11; i++) { const a = i / 11 * 6.283; G.brambles.push(new Bramble(P('main', 22 + Math.cos(a) * 4.6, -30 + Math.sin(a) * 4.6), s, rand)); }
  G.heart = new Heart(P('main', 0, 0), s);
  // Mistmere
  const Q = (lx, lz, up = 1.1) => P('mist', lx, lz, up);
  G.springs = [new Spring(0, P('mist', 4, 28), s), new Spring(1, P('ledge', 0, 0), s), new Spring(2, P('mist', -20, 26), s)];
  for (let i = 0; i < 9; i++) { const a = i / 9 * 6.283; G.brambles.push(new Bramble(P('mist', -20 + Math.cos(a) * 4.3, 26 + Math.sin(a) * 4.3), s, rand, 1)); }
  G.brambles.push(new Bramble(P('mist', -20.6, 25.2, 0.3), s, rand, 1)); // one sits right on the spring
  G.seeds = [new SeedPod(P('mist', 11.5, -24), 0.6, s), new SeedPod(P('mist', 14.6, -24.6), 3.6, s), new SeedPod(P('mist', 17.6, -25.2), 6.4, s), new SeedPod(P('mist', -9, 9), 5.5, s)];
  G.heart2 = new Heart(P('mist', 0, 0), s, 0.6);
  G.keeper = new Keeper(assets.keeper, P('home', -1.5, -0.5), s);
  G.gloomlings = [[-6, 22], [10, 12], [-12, 6], [14, -8], [-16, -22], [6, -24], [-6, -36], [-1, -44], [-9, -42], [30, -18], [-36, 10], [28, 30]].map(([x, z]) => new Gloomling(P('main', x, z), s))
    .concat([[-12, 25], [12, 31], [-30, -14], [-6, -33], [24, -8], [31, 10], [0, -11], [9, 9], [-11, -4], [-28, 22]].map(([x, z]) => new Gloomling(P('mist', x, z), s, 'mist')));

  // motes: trails that lead the eye toward the next interesting thing
  const m = G.motes, line = (a, b, n) => { for (let i = 0; i < n; i++) m.add(a.clone().lerp(b, n === 1 ? 0 : i / (n - 1))); };
  const arc = (a, b, n, h) => { for (let i = 0; i < n; i++) { const t = i / (n - 1), p = a.clone().lerp(b, t); p.y += Math.sin(t * Math.PI) * h; m.add(p); } };
  const ring = (c, r, n) => { for (let i = 0; i < n; i++) { const a = i / n * 6.283; m.add(v3.set(c.x + Math.cos(a) * r, c.y, c.z + Math.sin(a) * r)); } };
  line(P('home', 1, 4, 1.1), P('home', 0, -12, 1.1), 5);
  line(P('home', 0, -19, 1.2), M(0, 50, 1.2), 6);                    // over the bridge
  line(M(2, 44), M(5, 37), 4);
  line(M(2, 26), M(1, 12), 5);                                      // toward the heart
  line(M(-8, 10), M(-20, -1), 5); ring(M(-26, -8, 1.3), 3.4, 8);     // up the hill
  arc(M(-31, -9, 3.5), P('perch', 6, 1, 3.5), 9, 2);                 // the glide to the perch
  ring(P('perch', 0, 0, 1.2), 4.5, 6);
  line(M(6, -10), M(15, -20), 4);                                   // toward the brambles
  line(M(1, -14), M(-2, -32), 5);                                   // toward the stone circle
  ring(M(POND.lx, POND.lz, 0).setY(G.MAIN_Y + POND.level + 1.3), 5, 8); // over the pond
  ring(M(15, 24), 3, 5); line(M(-10, 34), M(-10, 26), 3);
  arc(M(30, 24, 3), P('step1', 0, 0, 1.4), 4, 2); m.add(P('step2', 0, 0, 1.4)); ring(P('crown', 0, 0, 1.3), 3.2, 10); // the secret climb
  for (const [x, z] of [[-40, 20], [38, -6], [-20, 40], [40, 28], [-34, -30], [12, -44], [-44, -4]]) m.add(M(x, z));
  // Mistmere motes (added after Emberfall's so old saves keep their collected ones)
  line(Q(-40, 0), Q(-28, 4), 5);
  line(Q(-20, 16), Q(-2, 27), 6); line(Q(-22, -8), Q(-2, -29), 7);
  ring(Q(0, 0, 0).setY(G.MIST_Y - 6.2), 9, 12);                      // down in the dry lake bed
  ring(P('mist', 0, 0, 1.3), 1.8, 4);
  arc(Q(11.5, -24, 3), P('ledge', -4, 0, 2), 7, 3); ring(P('ledge', 0, 0, 1.3), 3.6, 8);
  arc(Q(-9, 9, 7), P('mist', 0, 0, 3), 5, 2);
  for (const [x, z] of [[30, 24], [36, -4], [-34, -22], [10, 38], [-14, -38], [38, 16], [-36, 18]]) m.add(Q(x, z));
}
