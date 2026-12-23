// World guardians: one per single-isle world, woken once that world's heart is awake. Each is beaten with its world's rule
// rather than by trading blows:
//   Clockroot, the Brass Sentinel: armoured in front, it turns slowly. Get behind it and gust the mainspring gear on its back;
//     it overwinds, stalls and opens its chest. Then ember.
//   Rimehollow, the Rimewarden: armoured in ice. Light the fire bowls round the heart and lure it close to one; the fire
//     melts its armour (and the warden's chill puts the bowl out). Then ember.
//   Tidewell, the Leviathan: it swims at high tide and spits water at you. At low tide it is stranded on the sand, but its
//     hide is too wet for fire: gust it dry, then ember.
// Each gives a heart and 60 motes. State key `guard` ({ clock, rime, tide }).
import * as THREE from 'three';
import { P, groundAt, ISLANDS, WF, WO, TR, LD, SD, SW, SP, MF, GL, GLISS, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Brazier, gloomMat, sootGeo, sulkEye } from './entities.js';
import { clump, leafMat } from './flora.js';

const v3 = new THREE.Vector3(), v3b = new THREE.Vector3();
const orbGeo = new THREE.SphereGeometry(0.5, 10, 8), ringGeo = new THREE.TorusGeometry(1, 0.16, 6, 40);
const lvl = (o, l) => { o.userData.level = l; return o; };

// ---------- shared: health, waking, shots, ground waves, the reward ----------
export class Guardian {
  constructor(G, id, name, isle, hp, cap) {
    this.G = G; this.id = id; this.name = name; this.isle = isle; this.maxHp = this.hp = hp; this.cap = cap; this.state = 'sleep'; this.t = 0; this.took = 0; this.hitT = 0;
    this.home = P(isle, 0, 0); this.pos = this.home.clone(); this.orbs = []; this.rings = []; this.obj = lvl(new THREE.Group(), isle); G.scene.add(this.obj);
  }
  get dead() { return !!this.G.state.guard[this.id]; }
  get awake() { return this.state !== 'sleep' && !this.dead; }
  get frac() { return this.hp / this.maxHp; }
  // wakes when the player comes near the heart of an awake isle
  // it stays asleep for a while after the heart wakes (or after you arrive), so the waking is not the first thing you meet
  shouldWake() { const G = this.G, p = G.player.pos; if (this.dead || G.cut || G.level !== this.isle || !G.state[this.heartKey] || G.peace) return false;
    if (this.since === undefined) { this.since = G.time; G.hintOnce('guard-near-' + this.id, `Something old sleeps near the heart of this isle. It will wake when you come close again.`, 9); }
    return G.time - this.since > 20 && Math.hypot(p.x - this.home.x, p.z - this.home.z) < 13; }
  wake() { const G = this.G; this.state = 'fight'; this.hp = this.maxHp; this.took = 0; G.ui.banner('a guardian stirs', this.name, this.intro); G.ui.objective(`Defeat ${this.name}`, 10); sfx('thunder'); G.shake(0.6); rumble(1, 0.8, 500); }
  reset() { this.state = 'sleep'; this.hp = this.maxHp; this.clear(); this.sleepPose(); }
  clear() { for (const o of this.orbs) this.G.scene.remove(o.mesh); for (const r of this.rings) this.G.scene.remove(r.mesh); this.orbs = []; this.rings = []; }
  // a hit while open; `n` capped per opening so it cannot be finished in one window
  hurt(n, at) {
    const G = this.G; if (this.took >= this.cap) { this.clang(at); return; }
    const d = Math.min(n, this.cap - this.took); this.hp -= d; this.took += d; this.hitT = 0.2; sfx('hit'); G.shake(0.25); burst(at, { n: 20, color: 0xffd27a, speed: 7, life: 0.6, size: 0.5 });
    if (this.hp <= 0) this.defeat(); else if (this.took >= this.cap) this.close();
  }
  clang(at) { this.hitT = 0.1; sfx('clang'); burst(at, { n: 8, color: 0xdfe6ff, speed: 5, life: 0.3, size: 0.35 }); this.G.hintOnce('guard-' + this.id, this.hint, 9); }
  defeat() {
    const G = this.G, s = G.state; s.guard[this.id] = 1; this.state = 'sleep'; this.clear(); this.obj.visible = false;
    s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; G.addMotes(60);
    sfx('heart'); sfx('chime'); rumble(1, 1, 700); G.shake(0.7); burst(this.pos.clone().setY(this.pos.y + 3), { n: 160, color: 0xffe8a0, speed: 12, life: 1.8, size: 0.7, up: 5 });
    G.ui.banner('guardian defeated', this.name, 'One more heart, and 60 motes'); G.ui.objective(`${this.name} rests. ${G.guardians.left()}`, 12); G.charms?.found(this.id); G.save();
  }
  shoot(from, to, speed, color, arc = 0) { const G = this.G, m = new THREE.Mesh(orbGeo, new THREE.MeshBasicMaterial({ color })); m.add(glowSprite(color, 2.6, 0.7)); G.scene.add(m);
    const vel = to.clone().sub(from); const d = vel.length(); vel.normalize().multiplyScalar(speed); if (arc) vel.y += arc * d / speed;
    this.orbs.push({ mesh: m, pos: from.clone(), vel, life: 4, color, g: arc ? 2 * arc : 0 }); sfx('tide'); }
  ringOut(at, color, speed) { const m = new THREE.Mesh(ringGeo, new THREE.MeshBasicMaterial({ color })); m.rotation.x = Math.PI / 2; m.position.set(at.x, at.y + 0.35, at.z); this.G.scene.add(m); this.rings.push({ mesh: m, r: 1.5, hit: false, at: at.clone(), speed }); sfx('terra'); this.G.shake(0.3); }
  updateShots(dt) {
    const G = this.G, pl = G.player;
    for (let i = this.orbs.length - 1; i >= 0; i--) {
      const o = this.orbs[i]; o.life -= dt; o.vel.y -= o.g * dt; o.pos.addScaledVector(o.vel, dt); o.mesh.position.copy(o.pos); if (Math.random() < dt * 30) spawn(o.pos, { x: 0, y: 0.5, z: 0 }, { color: o.color, life: 0.4, size: 0.4 });
      const hitP = o.pos.distanceTo(v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z)) < 1.3; if (hitP) pl.hurt(o.pos, G);
      const blocked = G.platforms.some((c) => c.solid && c.base !== undefined && o.pos.y < c.top + 0.3 && o.pos.y > c.base - 0.5 && (o.pos.x - c.x) ** 2 + (o.pos.z - c.z) ** 2 < (c.r + 0.3) ** 2);
      if (hitP || blocked || o.life <= 0 || o.pos.y < groundAt(o.pos.x, o.pos.z, o.pos.y + 2) + 0.2) { burst(o.pos, { n: 14, color: o.color, speed: 5, life: 0.5, size: 0.45 }); G.scene.remove(o.mesh); this.orbs.splice(i, 1); }
    }
    for (let i = this.rings.length - 1; i >= 0; i--) { // a wave along the ground: jump it
      const r = this.rings[i], pd = Math.hypot(pl.pos.x - r.at.x, pl.pos.z - r.at.z); r.r += r.speed * dt; r.mesh.scale.set(r.r, r.r, 6);
      if (!r.hit && Math.abs(pd - r.r) < 0.8 && pl.pos.y < r.at.y + 1.1 && Math.abs(pl.pos.y - r.at.y) < 3) { r.hit = true; pl.hurt(r.at, G); }
      if (r.r > 22) { G.scene.remove(r.mesh); this.rings.splice(i, 1); }
    }
  }
  // standing inside it hurts and pushes you out
  touch(R, top) { const G = this.G, pl = G.player, dx = pl.pos.x - this.pos.x, dz = pl.pos.z - this.pos.z, d = Math.hypot(dx, dz) || 1;
    if (d < R && pl.pos.y < this.pos.y + top && pl.pos.y > this.pos.y - 1) { pl.pos.x = this.pos.x + dx / d * R; pl.pos.z = this.pos.z + dz / d * R; pl.hurt(this.pos, G); } }
  // the common frame: wake, give up if the player leaves or falls, shots and waves, a hit flash
  tick(dt) {
    const G = this.G; if (this.dead) { this.obj.visible = false; return false; } this.t += dt; this.hitT -= dt;
    if (this.state === 'sleep') { if (this.shouldWake()) this.wake(); else { this.sleepPose(dt); return false; } }
    const p = G.player.pos; if (G.level !== this.isle || Math.hypot(p.x - this.home.x, p.z - this.home.z) > 48 || G.player.hp <= 0) { this.reset(); return false; }
    this.updateShots(dt); return true;
  }
  sleepPose() {}
}

// ---------- Clockroot: the Brass Sentinel ----------
class Sentinel extends Guardian {
  constructor(G) {
    super(G, 'clock', 'the Brass Sentinel', 'clock', 8, 4); this.heartKey = 'heart11'; this.intro = 'Its mainspring is on its back'; this.hint = 'Its front is armoured. Get behind it and gust the big gear on its back.';
    this.yaw = Math.PI; this.stall = 0; this.wind = 0; this.shotT = 3; this.stompT = 2; this.walk = 0; this.home = P('clock', 0, 9); this.pos.copy(this.home);
    const brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc89a48, emissive: 0x2a1a06, flatShading: true })), iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a5660, flatShading: true }));
    const g = this.obj, add = (geo, mat, x, y, z, par = g) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    this.legs = [-1, 1].map((s) => { const h = new THREE.Group(); h.position.set(s * 1.1, 3, 0); g.add(h); add(new THREE.CylinderGeometry(0.45, 0.55, 3, 8), iron, 0, -1.5, 0, h); add(new THREE.BoxGeometry(1.1, 0.4, 1.6), brass, 0, -2.9, 0.2, h); return h; });
    this.torso = add(new THREE.BoxGeometry(3.2, 2.8, 2.2), brass, 0, 4.4, 0); add(new THREE.SphereGeometry(0.9, 12, 8), brass, 0, 6.4, 0.1);
    this.eye = add(new THREE.SphereGeometry(0.28, 8, 6), new THREE.MeshBasicMaterial({ color: 0x9ae8ff }), 0, 6.5, 0.85);
    for (const s of [-1, 1]) add(new THREE.CylinderGeometry(0.35, 0.3, 2.6, 7), iron, s * 2, 4.2, 0).rotation.z = s * 0.25;
    this.door = add(new THREE.BoxGeometry(1.6, 1.6, 0.2), iron, 0, 4.4, 1.15); this.core = add(new THREE.IcosahedronGeometry(0.6, 1), new THREE.MeshBasicMaterial({ color: 0xffd27a }), 0, 4.4, 0.9); this.core.visible = false;
    this.gear = new THREE.Group(); this.gear.position.set(0, 4.6, -1.35); g.add(this.gear); const rim = add(new THREE.CylinderGeometry(1.4, 1.4, 0.3, 20), brass, 0, 0, 0, this.gear); rim.rotation.x = Math.PI / 2;
    for (let k = 0; k < 10; k++) { const a = k / 10 * Math.PI * 2, tth = add(new THREE.BoxGeometry(0.4, 0.4, 0.3), brass, Math.cos(a) * 1.55, Math.sin(a) * 1.55, 0, this.gear); tth.rotation.z = a; }
    this.gearGlow = glowSprite(0xffd890, 4, 0.35); this.gearGlow.position.copy(this.gear.position); g.add(this.gearGlow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.yaw = Math.PI; this.stall = 0; this.wind = 0; this.obj.position.copy(this.pos); this.obj.rotation.y = this.yaw; this.obj.visible = !this.dead; this.core.visible = false; this.door.visible = true; }
  get open() { return this.stall > 0 && this.wind <= 0; }
  close() { this.stall = Math.min(this.stall, 0.3); }
  hitSphere() { return v3b.set(this.pos.x + Math.sin(this.yaw) * 0.6, this.pos.y + 4.4, this.pos.z + Math.cos(this.yaw) * 0.6); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz);
    if (this.wind > 0) { this.wind -= dt; this.gear.rotation.z += dt * 30; if (this.wind <= 0) { this.stall = 6; this.took = 0; sfx('clang'); G.ui.banner('it stalls', 'Now!', 'Its chest is open'); } }
    else if (this.stall > 0) { this.stall -= dt; if (this.stall <= 0) { this.ringOut(p, 0xffc070, 9); this.shotT = 1.5; } }
    else { // turn slowly toward the player and walk; stomp when close, throw cogs when far
      const want = Math.atan2(dx, dz); let da = want - this.yaw; da = Math.atan2(Math.sin(da), Math.cos(da)); this.yaw += Math.sign(da) * Math.min(Math.abs(da), 1.1 * dt);
      if (d > 4.5) { const sp = 2.2 * dt; p.x += Math.sin(this.yaw) * sp; p.z += Math.cos(this.yaw) * sp; this.walk += dt * 4; }
      const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 18) { p.x = this.home.x + (p.x - this.home.x) * 18 / hp; p.z = this.home.z + (p.z - this.home.z) * 18 / hp; }
      p.y = groundAt(p.x, p.z, p.y + 3);
      if ((this.stompT -= dt) <= 0 && d < 7) { this.stompT = 3.2; this.ringOut(p, 0xffc070, 9); }
      if ((this.shotT -= dt) <= 0 && d > 6) { this.shotT = 2.6; const from = this.hitSphere().clone().setY(p.y + 6.4); this.shoot(from, v3.set(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.4), 13, 0xffc070); }
    }
    this.legs.forEach((l, i) => { l.rotation.x = Math.sin(this.walk + i * Math.PI) * 0.4 * (this.stall > 0 || this.wind > 0 ? 0 : 1); });
    this.core.visible = this.open; this.door.visible = !this.open; this.core.rotation.y += dt * 3; this.gearGlow.material.opacity = this.open ? 0 : 0.25 + 0.15 * Math.sin(this.t * 4);
    this.torso.material.emissive.setHex(this.hitT > 0 ? 0x8a6a20 : 0x2a1a06);
    this.obj.position.copy(p); this.obj.rotation.y = this.yaw; this.obj.rotation.z = this.wind > 0 ? Math.sin(this.t * 40) * 0.04 : 0; this.touch(2, 7);
  }
  gust(pl, f) { if (!this.awake || this.wind > 0 || this.stall > 0) return; const p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1;
    if (d > 13 || (-dx * f.x - dz * f.z) / d < 0.4) return; const behind = (dx * Math.sin(this.yaw) + dz * Math.cos(this.yaw)) / d < -0.25;
    if (behind) { this.wind = 1.6; sfx('windmill'); burst(this.gear.getWorldPosition(v3), { n: 30, color: 0xffd890, speed: 6, life: 0.6, size: 0.45 }); } else this.clang(this.hitSphere()); }
  fireAt(pos) { if (!this.awake) return false; if (pos.distanceTo(this.hitSphere()) > 2.4) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  targets(consider, wantFire) { if (this.awake && this.open && wantFire) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Rimehollow: the Rimewarden ----------
class Warden extends Guardian {
  constructor(G) {
    super(G, 'rime', 'the Rimewarden', 'rime', 8, 4); this.heartKey = 'heart10'; this.intro = 'Fire melts its armour'; this.hint = 'Ice turns your fire away. Light a bowl and lure the warden close to it: the fire melts its armour.';
    this.melt = 0; this.shotT = 3; this.walk = 0; this.home = P('rime', 0, 4); this.pos.copy(this.home);
    const ice = patchLit(new THREE.MeshLambertMaterial({ color: 0xbfe6ff, emissive: 0x16304a, flatShading: true, transparent: true, opacity: 0.92 })), rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a6a80, flatShading: true }));
    const g = this.obj, add = (geo, mat, x, y, z, par = g) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    this.inner = add(new THREE.DodecahedronGeometry(1.5, 0), rock, 0, 3.2, 0); add(new THREE.DodecahedronGeometry(0.8, 0), rock, 0, 5, 0.2);
    for (const s of [-1, 1]) { add(new THREE.CylinderGeometry(0.5, 0.7, 2.2, 6), rock, s * 0.9, 1.1, 0); add(new THREE.DodecahedronGeometry(0.7, 0), rock, s * 2, 3.2, 0.3); }
    this.shell = new THREE.Group(); g.add(this.shell); this.iceMat = ice;
    for (let k = 0; k < 9; k++) { const a = k / 9 * Math.PI * 2, c = add(new THREE.ConeGeometry(0.5, 2.6, 5), ice, Math.cos(a) * 1.4, 3.4 + (k % 3) * 0.6, Math.sin(a) * 1.4, this.shell); c.rotation.set(Math.sin(a) * 0.9, 0, -Math.cos(a) * 0.9); }
    add(new THREE.ConeGeometry(0.4, 2.2, 5), ice, 0, 6.3, 0, this.shell);
    this.eyes = [-1, 1].map((s) => add(new THREE.SphereGeometry(0.16, 6, 4), new THREE.MeshBasicMaterial({ color: 0x9affe8 }), s * 0.3, 5.1, 0.75));
    // four fire bowls round the heart, lit by Ember, burning 20 seconds
    this.bowls = [[10, 4], [-10, 4], [0, 14], [0, -8]].map(([lx, lz], i) => { const q = P('rime', lx, lz), b = new Brazier('ward' + i, q, G.scene); b.obj.scale.setScalar(1.2); b.top.y = q.y + 3.1; lvl(b.obj, 'rime'); b.isle = 'rime'; b.life = 0; b.obj.visible = false; return b; });
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.melt = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.shell.visible = true; for (const b of this.bowls) { b.snuff(); b.obj.visible = this.awake; } }
  wake() { super.wake(); for (const b of this.bowls) b.obj.visible = true; }
  defeat() { super.defeat(); for (const b of this.bowls) { b.snuff(); b.obj.visible = false; } }
  get open() { return this.melt > 0; }
  close() { this.melt = Math.min(this.melt, 0.3); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3.4, this.pos.z); }
  update(dt) {
    for (const b of this.bowls) { b.update(dt, this.G); if (b.lit && (b.life -= dt) <= 0) b.snuff(); }
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz);
    if (this.melt > 0) { this.melt -= dt; if (this.melt <= 0) { this.shell.visible = true; sfx('ice'); burst(this.hitSphere(), { n: 30, color: 0xdff6ff, speed: 6, life: 0.6, size: 0.5 }); this.shotT = 1.2; } }
    else {
      if (d > 2.6) { const sp = 2.4 * dt; p.x += dx / d * sp; p.z += dz / d * sp; this.walk += dt * 4; }
      const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 20) { p.x = this.home.x + (p.x - this.home.x) * 20 / hp; p.z = this.home.z + (p.z - this.home.z) * 20 / hp; }
      // a lit bowl close by melts its armour, and its chill puts the bowl out
      for (const b of this.bowls) if (b.lit && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < 4.2) { this.melt = 6; this.took = 0; this.shell.visible = false; b.snuff(); sfx('burn'); burst(this.hitSphere(), { n: 50, color: 0xcfeaff, speed: 8, life: 1, size: 0.6, up: 3 }); G.ui.banner('the ice melts', 'Now!', 'Its armour is gone'); break; }
      if ((this.shotT -= dt) <= 0 && d > 4) { this.shotT = 3.2; const from = v3.set(p.x, p.y + 5.5, p.z).clone(); for (const k of [-1, 0, 1]) { const side = new THREE.Vector3(-dz / d, 0, dx / d).multiplyScalar(k * 2.2); this.shoot(from, v3b.set(pl.pos.x + side.x, pl.pos.y + 1, pl.pos.z + side.z).clone(), 11, 0xbfe6ff); } }
    }
    p.y = groundAt(p.x, p.z, p.y + 3); this.obj.position.copy(p); this.obj.rotation.y = Math.atan2(dx, dz); this.obj.position.y += Math.abs(Math.sin(this.walk)) * 0.15;
    this.inner.material.emissive?.setHex(this.hitT > 0 ? 0x6a4a20 : this.open ? 0x401808 : 0x000000); this.touch(2, 6);
  }
  fireAt(pos) {
    if (!this.awake) return false; let hit = false;
    for (const b of this.bowls) if (!b.lit && b.top.distanceTo(pos) < 1.7) { b.light(this.G, true); b.life = 20; sfx('brazier'); burst(b.top, { n: 40, color: 0xffb060, speed: 7, life: 1, size: 0.5, up: 3 }); hit = true; }
    if (pos.distanceTo(this.hitSphere()) < 2.4) { if (this.open) this.hurt(1, pos); else this.clang(pos); hit = true; }
    return hit;
  }
  waterAt(pos, r) { if (!this.awake) return false; let hit = false; for (const b of this.bowls) if (b.lit && b.top.distanceTo(pos) < r + 1) { b.snuff(); hit = true; } return hit; }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.4; }
  targets(consider, wantFire) { if (!this.awake || !wantFire) return; if (this.open) consider(this.hitSphere().clone(), 0.5); else for (const b of this.bowls) if (!b.lit) consider(b.top, 0.2); }
  get lamps() { return this.bowls; }
}

// ---------- Tidewell: the Leviathan ----------
const SEGS = 9;
class Leviathan extends Guardian {
  constructor(G) {
    super(G, 'tide', 'the Leviathan', 'tide', 8, 4); this.heartKey = 'heart12'; this.intro = 'Stranded at low tide'; this.hint = 'Its hide is too wet to burn. Gust it dry first, then fire.';
    const I = ISLANDS.find((i) => i.id === 'tide'); this.c = new THREE.Vector3(I.cx, I.cy, I.cz); this.ang = 0; this.dry = 0; this.mode = 'swim'; this.shotT = 2.5; this.beach = null;
    // where it strands: three spots on the dune's edge, head up the sand
    this.beaches = [0.5, 2.7, 4.3].map((a) => ({ a, head: new THREE.Vector3(I.cx + Math.cos(a) * 15.5, 0, I.cz + Math.sin(a) * 15.5) }));
    const hide = patchLit(new THREE.MeshLambertMaterial({ color: 0x2f6a80, emissive: 0x08202a, flatShading: true })), belly = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8d8b0, flatShading: true }));
    this.hide = hide; this.segs = [];
    for (let k = 0; k < SEGS; k++) { const r = k === 0 ? 1.5 : 1.35 - k * 0.1, m = lvl(new THREE.Group(), 'tide'); const b = new THREE.Mesh(new THREE.SphereGeometry(r, 12, 8), hide); b.scale.set(1, 0.85, 1.2); b.castShadow = true; m.add(b);
      if (k > 0 && k % 2) { const fin = new THREE.Mesh(new THREE.ConeGeometry(0.4, 1.6, 4), belly); fin.position.y = r * 0.9; fin.rotation.x = -0.5; m.add(fin); }
      if (k === 0) { for (const s of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.22, 6, 4), new THREE.MeshBasicMaterial({ color: 0xfff2a0 })); e.position.set(s * 0.7, 0.5, 1.2); m.add(e); } const jaw = new THREE.Mesh(new THREE.BoxGeometry(1.6, 0.3, 1.2), belly); jaw.position.set(0, -0.6, 1); m.add(jaw); }
      G.scene.add(m); this.segs.push(m); }
    this.steam = 0; this.sleepPose();
  }
  get pos2() { return this.segs[0].position; }
  sleepPose() { this.mode = 'swim'; this.dry = 0; this.beach = null; for (const m of this.segs) { m.visible = !this.dead && this.awake; } }
  wake() { super.wake(); for (const m of this.segs) m.visible = true; this.mode = this.G.tide.phase === 'low' ? 'swim' : 'swim'; }
  defeat() { super.defeat(); for (const m of this.segs) m.visible = false; }
  get open() { return this.mode === 'stranded' && this.dry > 0; }
  close() { this.dry = Math.min(this.dry, 0.2); }
  hitSphere() { return this.segs[0].position; }
  update(dt) {
    if (!this.tick(dt)) { if (this.dead) for (const m of this.segs) m.visible = false; return; }
    const G = this.G, T = G.tide, pl = G.player, sy = T.seaY, c = this.c;
    if (this.mode === 'swim') {
      if (T.phase === 'low') { // stranded on the beach nearest the player
        const pa = Math.atan2(pl.pos.z - c.z, pl.pos.x - c.x); this.beach = this.beaches.reduce((a, b) => Math.abs(Math.atan2(Math.sin(b.a - pa), Math.cos(b.a - pa))) < Math.abs(Math.atan2(Math.sin(a.a - pa), Math.cos(a.a - pa))) ? b : a);
        this.mode = 'stranded'; this.took = 0; this.dry = 0; sfx('splash'); G.ui.banner('the tide goes out', 'It is stranded', 'Gust it dry, then fire'); }
      else { this.ang += dt * 0.32; const rr = 22.5; for (let k = 0; k < SEGS; k++) { const a = this.ang - k * 0.09, m = this.segs[k]; m.position.set(c.x + Math.cos(a) * rr, sy - 0.2 + Math.sin(this.t * 2 + k * 0.7) * 0.35, c.z + Math.sin(a) * rr); m.rotation.y = -a; }
        // the head rears up to spit
        const h = this.segs[0]; if ((this.shotT -= dt) < 0.8) h.position.y += (0.8 - Math.max(0, this.shotT)) * 3;
        if (this.shotT <= 0) { this.shotT = 3; this.shoot(h.position.clone(), v3.set(pl.pos.x, pl.pos.y + 0.8, pl.pos.z), 14, 0x8fd8ff, 0.6); } }
    }
    if (this.mode === 'stranded') {
      const B = this.beach, ux = Math.cos(B.a), uz = Math.sin(B.a);
      for (let k = 0; k < SEGS; k++) { const r = 15.5 + k * 2.1, x = c.x + ux * r + Math.sin(this.t * 3 + k) * 0.25 * (k ? 1 : 2), z = c.z + uz * r, m = this.segs[k]; m.position.set(x, Math.max(groundAt(x, z, c.y + 10), sy - 0.6) + 0.9, z); m.rotation.y = Math.atan2(-ux, -uz); }
      if (this.dry > 0) { this.dry -= dt; if (this.dry <= 0) this.hide.color.setHex(0x2f6a80); }
      if (T.phase === 'rising') { this.mode = 'swim'; this.dry = 0; this.hide.color.setHex(0x2f6a80); this.ang = B.a; sfx('splash'); this.shotT = 3; }
      // it thrashes: too close to the head hurts
      const h = this.segs[0].position; if (pl.pos.distanceTo(h) < 2.3) pl.hurt(h, G);
    }
    this.hide.emissive.setHex(this.hitT > 0 ? 0x6a4a20 : this.open ? 0x2a1808 : 0x08202a);
  }
  gust(pl, f) { if (!this.awake || this.mode !== 'stranded' || this.dry > 0) return; const h = this.segs[0].position, dx = h.x - pl.pos.x, dz = h.z - pl.pos.z, d = Math.hypot(dx, dz) || 1;
    if (d < 14 && (dx * f.x + dz * f.z) / d > 0.4) { this.dry = 7; this.took = 0; this.hide.color.setHex(0x7a8a70); sfx('windmill'); burst(h, { n: 40, color: 0xeef6ff, speed: 7, life: 0.8, size: 0.5 }); this.G.ui.banner('its hide dries', 'Now!', 'Burn it'); } }
  fireAt(pos) { if (!this.awake) return false; const h = this.segs[0].position; if (pos.distanceTo(h) > 2.2) return false; if (this.open) this.hurt(1, pos); else { this.clang(pos); burst(h, { n: 14, color: 0xeef6ff, speed: 3, life: 0.6, size: 0.5, up: 2 }); } return true; }
  targets(consider, wantFire) { if (this.awake && this.mode === 'stranded' && wantFire) consider(this.segs[0].position.clone(), 0.5); }
}


// ---------- Cinderglass: the Slag Titan ----------
// Fire feeds it. Water cools its molten skin to stone and it stands still; a Terra pillar raised under the stone shatters it.
// Cooling slag: a dark crust split by glowing seams, which dim with emissiveIntensity as it is cooled.
const crustMat = () => { const m = new THREE.MeshLambertMaterial({ color: 0x3a2a2a, emissive: 0xff5a10, emissiveIntensity: 0.6 }); m.onBeforeCompile = (sh) => { sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vCr;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvCr = position;');
  sh.fragmentShader = sh.fragmentShader.replace('#include <common>', `#include <common>
varying vec3 vCr; vec3 h3(vec3 p) { p = vec3(dot(p, vec3(127.1, 311.7, 74.7)), dot(p, vec3(269.5, 183.3, 246.1)), dot(p, vec3(113.5, 271.9, 124.6))); return fract(sin(p) * 43758.5453); }
float seam(vec3 x) { vec3 n = floor(x), f = fract(x); float a = 8.0, b = 8.0; for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { vec3 g = vec3(float(i), float(j), float(k)), r = g + h3(n + g) - f; float d = dot(r, r); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return sqrt(b) - sqrt(a); }`).replace('#include <emissivemap_fragment>', 'float se = seam(vCr * 1.15); totalEmissiveRadiance *= 0.12 + 2.6 * smoothstep(0.17, 0.02, se) + 0.5 * smoothstep(0.4, 0.1, se); diffuseColor.rgb *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);'); }; m.customProgramCacheKey = () => 'crust'; return m; };
class Titan extends Guardian {
  constructor(G) {
    super(G, 'cinder', 'the Slag Titan', 'cinder', 8, 4); this.heartKey = 'heart6'; this.intro = 'Cool it, then break it'; this.hint = 'Fire only feeds it. Cool it with water until it turns to stone, then raise a Terra pillar under it.';
    this.cool = 0; this.wet = 0; this.stone = 0; this.shotT = 2.5; this.ringT = 4; this.walk = 0; this.seen = new WeakSet(); this.home = P('cinder', 0, 6); this.pos.copy(this.home);
    this.hot = crustMat();
    const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a3440, flatShading: true })), g = this.obj;
    const add = (geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; g.add(m); return m; };
    this.torso = add(new THREE.DodecahedronGeometry(2, 0), this.hot, 0, 4, 0); add(new THREE.DodecahedronGeometry(1, 0), this.hot, 0, 6.4, 0.3); add(new THREE.DodecahedronGeometry(0.62, 0), rock, 0, 6.92, 0.88).scale.set(1.5, 0.42, 0.75); /* a heavy brow */ add(new THREE.DodecahedronGeometry(0.6, 0), rock, 0, 5.75, 0.75).scale.set(1.4, 0.6, 1);
    for (const sx of [-1, 1]) { add(new THREE.DodecahedronGeometry(1.1, 0), rock, sx * 2.6, 4.6, 0); add(new THREE.CylinderGeometry(0.6, 0.9, 2.6, 6), rock, sx * 2.9, 2.6, 0.2); add(new THREE.CylinderGeometry(0.7, 0.9, 2.2, 6), rock, sx * 1, 1.1, 0); }
    for (let k = 0; k < 8; k++) { const a = k / 8 * Math.PI * 2, sp = add(new THREE.ConeGeometry(0.35, 1.4, 4), rock, Math.cos(a) * 1.6, 4.8 + (k % 2) * 0.6, Math.sin(a) * 1.6); sp.rotation.set(Math.sin(a) * 0.8, 0, -Math.cos(a) * 0.8); }
    this.eyes = [-1, 1].map((sx) => add(sulkEye(0.26, sx), new THREE.MeshBasicMaterial({ color: 0xffe9a0 }), sx * 0.38, 6.52, 1.24));
    this.glow = glowSprite(0xff6a20, 9, 0.35); this.glow.position.y = 4; g.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.cool = 0; this.stone = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.paint(); }
  paint() { const k = this.stone > 0 ? 0 : 1 - this.cool; this.hot.emissiveIntensity = 0.08 + 0.6 * k; this.hot.color.setHex(this.stone > 0 ? 0x6a6470 : 0x3a2a2a); this.glow.material.opacity = 0.35 * k; }
  get open() { return this.stone > 0; }
  close() { this.stone = Math.min(this.stone, 0.3); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 4, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz);
    if (this.stone > 0) {
      this.stone -= dt; if (this.stone <= 0) { this.cool = 0; sfx('burn'); burst(this.hitSphere(), { n: 50, color: 0xff7a2a, speed: 8, life: 0.8, size: 0.6, up: 3 }); this.ringOut(p, 0xff7a2a, 9); this.shotT = 1.5; }
      // a Terra pillar rising under it breaks the stone
      for (const q of G.spells.pillars) if (!this.seen.has(q)) { this.seen.add(q); if (Math.hypot(q.x - p.x, q.z - p.z) < 3 && q.rising) { this.hurt(2, this.hitSphere().clone()); G.shake(0.5); burst(this.hitSphere(), { n: 40, color: 0x8a8490, speed: 9, life: 0.8, size: 0.6, up: 4 }); } }
    } else {
      for (const q of G.spells.pillars) this.seen.add(q); // pillars raised while it is molten simply melt into it
      this.cool = Math.max(0, this.cool - dt * 0.12);
      if (d > 3) { const sp = 2.3 * (1 - this.cool * 0.6) * dt; p.x += dx / d * sp; p.z += dz / d * sp; this.walk += dt * 3.5; }
      const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 18) { p.x = this.home.x + (p.x - this.home.x) * 18 / hp; p.z = this.home.z + (p.z - this.home.z) * 18 / hp; }
      if ((this.shotT -= dt) <= 0 && d > 5) { this.shotT = 2.8; this.shoot(v3.set(p.x, p.y + 6.5, p.z).clone(), v3b.set(pl.pos.x + pl.vel.x * 0.5, pl.pos.y + 0.5, pl.pos.z + pl.vel.z * 0.5).clone(), 11, 0xff7a2a, 0.9); }
      if ((this.ringT -= dt) <= 0 && d < 8) { this.ringT = 4; this.ringOut(p, 0xff7a2a, 9); }
    }
    p.y = groundAt(p.x, p.z, p.y + 3); this.obj.position.copy(p); this.obj.position.y += Math.abs(Math.sin(this.walk)) * 0.2; this.obj.rotation.y = Math.atan2(dx, dz);
    if (this.hitT > 0) this.hot.color.setHex(0xaa7a5a); this.paint(); this.touch(2.3, 7);
    if (this.stone <= 0 && Math.random() < dt * 20) spawn(v3.set(p.x + (Math.random() - 0.5) * 3, p.y + 3 + Math.random() * 3, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 2, z: 0 }, { color: 0xff8a3a, life: 0.6, size: 0.3 });
  }
  waterAt(pos, r) { if (!this.awake || this.stone > 0 || pos.distanceTo(this.hitSphere()) > r + 2.6) return false;
    this.cool += 0.38; sfx('burn'); burst(this.hitSphere(), { n: 30, color: 0xeef0f4, speed: 5, life: 0.9, size: 0.6, up: 3 });
    if (this.cool >= 1) { this.stone = 6; this.took = 0; sfx('ice'); this.G.ui.banner('its skin turns to stone', 'Now!', 'Raise a pillar under it'); } return true; }
  fireAt(pos) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6) return false; if (this.stone <= 0) { if (this.hp < this.maxHp && Math.random() < 0.5) this.hp += 1; this.cool = Math.max(0, this.cool - 0.3); this.clang(pos); } else this.clang(pos); return true; }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.6; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; if (wantWater && this.stone <= 0) consider(this.hitSphere().clone(), 0.5); if (this.stone > 0 && this.G.spells.kind === 'terra') consider(this.pos.clone().setY(this.pos.y + 0.3), 0.8); }
}

// ---------- Bloomreach: the Thornmother ----------
// A huge closed bud on a mound of thorns. Fire is turned away by its thorns. Water makes it bloom: three splashes and its
// petals open on a glowing heart, and while it is open anything hurts it. It spits seed pods that root into thorn rings.
class Thornmother extends Guardian {
  constructor(G) {
    super(G, 'bloom', 'the Thornmother', 'bloom', 8, 4); this.heartKey = 'heart13'; this.intro = 'Water makes it bloom'; this.hint = 'Thorns turn fire away. Water it: three splashes and it opens.';
    this.home = P('bloom', 0, 14); this.pos.copy(this.home); this.wet = 0; this.wetT = 0; this.openT = 0; this.shotT = 3; this.ringT = 5;
    const green = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a6a2a, flatShading: true })), thorn = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a2a3a, flatShading: true }));
    const g = this.obj, add = (geo, mat, x, y, z, par = g) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    add(new THREE.SphereGeometry(3, 12, 8, 0, 6.283, 0, 1.4), green, 0, 0, 0);
    for (let i = 0; i < 18; i++) { const a = i / 18 * 6.283, t = add(new THREE.ConeGeometry(0.3, 2.4, 4), thorn, Math.cos(a) * 2.6, 1.2 + (i % 3) * 0.5, Math.sin(a) * 2.6); t.rotation.set(Math.sin(a) * 0.9, 0, -Math.cos(a) * 0.9); }
    this.stem = add(new THREE.CylinderGeometry(0.5, 0.8, 4, 8), green, 0, 4.5, 0); this.head = new THREE.Group(); this.head.position.y = 7; g.add(this.head);
    this.core = add(new THREE.IcosahedronGeometry(0.9, 1), new THREE.MeshBasicMaterial({ color: 0xffe070 }), 0, 0, 0, this.head); this.coreGlow = glowSprite(0xffe070, 0.01, 0.8); this.head.add(this.coreGlow);
    this.petals = []; for (let i = 0; i < 6; i++) { const piv = new THREE.Group(); piv.rotation.y = i / 6 * 6.283; this.head.add(piv); const pm = new THREE.Mesh(new THREE.SphereGeometry(1.6, 8, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0xc03a6a, flatShading: true }))); pm.scale.set(0.6, 1.3, 0.25); pm.position.set(0, 1.3, 0.9); const hold = new THREE.Group(); hold.add(pm); piv.add(hold); this.petals.push(hold); }
    this.sleepPose();
  }
  sleepPose() { this.wet = 0; this.openT = 0; this.obj.position.copy(this.home); this.obj.visible = !this.dead; this.petals.forEach((p) => p.rotation.x = -0.1); }
  get open() { return this.openT > 0; }
  close() { this.openT = Math.min(this.openT, 0.4); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 7, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, d = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z);
    if (this.openT > 0) { this.openT -= dt; if (this.openT <= 0) { this.wet = 0; this.ringOut(p, 0xc03a6a, 8); sfx('burn'); } }
    else { if ((this.wetT -= dt) <= 0) this.wet = 0;
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.2; const from = this.hitSphere().clone(); this.shoot(from, v3.set(pl.pos.x + pl.vel.x * 0.5, pl.pos.y + 0.5, pl.pos.z + pl.vel.z * 0.5), 11, 0x9ad04a, 0.9); }
      if ((this.ringT -= dt) <= 0) { this.ringT = d < 9 ? 3.5 : 6; this.ringOut(p, 0x6a3a4a, 8); } }
    const want = this.openT > 0 ? 1.3 : -0.1 + this.wet * 0.25; this.petals.forEach((q) => q.rotation.x += (want - q.rotation.x) * Math.min(1, dt * 4));
    this.coreGlow.scale.setScalar(this.openT > 0 ? 5 : 0.01); this.head.rotation.y += dt * (this.openT > 0 ? 0.2 : 0.6); this.stem.material.emissive?.setHex(this.hitT > 0 ? 0x5a3a10 : 0);
    this.obj.position.copy(p); this.touch(3.2, 4);
  }
  waterAt(pos, r) { if (!this.awake) return false; const hs = this.hitSphere(); if (Math.hypot(pos.x - hs.x, pos.z - hs.z) > 3.6 + r || pos.y > hs.y + 3) return false;
    if (this.open) { this.hurt(1, pos); return true; } this.wet++; this.wetT = 6; sfx('splash');
    if (this.wet >= 3) { this.openT = 6.5; this.took = 0; sfx('chime'); this.G.ui.banner('it blooms', 'Now!', 'Its heart is open'); burst(hs, { n: 50, color: 0xff8ac0, speed: 6, life: 0.8, size: 0.5 }); } else this.G.hintOnce('guard-bloom-w', 'It drinks it in. Again!', 4); return true; }
  fireAt(pos, r) { if (!this.awake) return false; const hs = this.hitSphere(); if (pos.distanceTo(hs) > 2.8 + r && Math.hypot(pos.x - hs.x, pos.z - hs.z) > 3.4) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 5) this.hurt(2, this.hitSphere().clone()); }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; if (this.open || wantWater) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Hollowmoon: the Pale Shade ----------
// A shade of the long night. Out of the light it is only a shadow: spells pass through it. It has two lamps of its own by the
// heart; light them and lure it into their light, and there it is solid. It puts out a lamp it lingers in.
class Shade extends Guardian {
  constructor(G) {
    super(G, 'moon', 'the Pale Shade', 'moon', 8, 4); this.heartKey = 'heart14'; this.intro = 'Only light makes it solid'; this.hint = 'It is only a shadow in the dark. Light its lamps and draw it into the light.';
    this.home = P('moon', 0, 8); this.pos.copy(this.home); this.pos.y += 2; this.shotT = 3; this.inLight = 0; this.lingers = 0; this.ang = 0;
    const g = this.obj; this.body = new THREE.Mesh(new THREE.ConeGeometry(1.6, 5, 10, 1, true), new THREE.MeshBasicMaterial({ color: 0x1a1a30, transparent: true, opacity: 0.35, side: THREE.DoubleSide, depthWrite: false })); this.body.position.y = 2.5; this.body.rotation.x = Math.PI; g.add(this.body);
    this.headM = new THREE.Mesh(new THREE.SphereGeometry(1, 12, 10), new THREE.MeshBasicMaterial({ color: 0x2a2a48, transparent: true, opacity: 0.4 })); this.headM.position.y = 5.4; g.add(this.headM);
    this.eyes = [-1, 1].map((s) => { const e = new THREE.Mesh(new THREE.SphereGeometry(0.16, 6, 4), new THREE.MeshBasicMaterial({ color: 0xc8d8ff })); e.position.set(s * 0.35, 5.5, 0.85); g.add(e); return e; });
    this.lamps = [-1, 1].map((s, i) => { const q = P('moon', s * 11, 4); const b = new Brazier('shade' + i, q, G.scene); b.obj.userData.level = 'moon'; b.isle = 'moon'; G.allLamps.push(b); return b; });
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5) + 0.5; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.inLight = 0; this.lingers = 0; }
  litLamp() { return this.lamps.find((l) => l.lit && Math.hypot(l.pos.x - this.pos.x, l.pos.z - this.pos.z) < 6.5) || null; }
  get open() { return this.inLight > 0; }
  close() { this.flee = 3; this.inLight = 0; sfx('thunder'); } // driven off; it will come back
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 4, this.pos.z); }
  update(dt) {
    for (const l of this.lamps) l.update(dt, this.G);
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1;
    // drift toward the player, keeping a little distance; circle
    this.ang += dt * 0.6; const sp = this.flee > 0 ? -5 : d > 6 ? 3.6 : 1; this.flee = (this.flee || 0) - dt; p.x += (dx / d * sp + Math.cos(this.ang) * 1.2) * dt; p.z += (dz / d * sp + Math.sin(this.ang) * 1.2) * dt;
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 20) { p.x = this.home.x + (p.x - this.home.x) * 20 / hp; p.z = this.home.z + (p.z - this.home.z) * 20 / hp; }
    const gy = groundAt(p.x, p.z, p.y + 5); p.y += ((gy === -Infinity ? p.y : gy + 0.5 + Math.sin(this.t * 2) * 0.3) - p.y) * Math.min(1, dt * 3);
    const L = this.flee > 0 ? null : this.litLamp(); if (L) { if (this.inLight <= 0) this.took = 0; this.inLight = 0.3; if ((this.lingers += dt) > 5) { L.snuff(); this.lingers = 0; sfx('burn'); G.hintOnce('guard-moon-snuff', 'It smothered the lamp. Light it again.', 5); } } else { this.inLight -= dt; this.lingers = Math.max(0, this.lingers - dt); }
    if ((this.shotT -= dt) <= 0) { this.shotT = this.open ? 3.4 : 2.4; this.shoot(this.hitSphere().clone(), v3.set(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.4), 12, 0x8a7aff); }
    const op = this.open ? 0.95 : 0.35; this.body.material.opacity += (op - this.body.material.opacity) * Math.min(1, dt * 5); this.headM.material.opacity = this.body.material.opacity;
    this.body.material.color.setHex(this.open ? (this.hitT > 0 ? 0xc8c8ff : 0x6a6aa8) : 0x1a1a30); this.headM.material.color.copy(this.body.material.color);
    this.obj.position.copy(p); this.obj.rotation.y = Math.atan2(dx, dz); if (this.open) this.touch(1.6, 6);
  }
  hitAny(pos, r, n) { if (!this.awake) return false; if (pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) { this.hurt(n, pos); return true; } this.G.hintOnce('guard-' + this.id, this.hint, 8); return false; }
  fireAt(pos, r) { let hit = false; if (this.G.level === 'moon') for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.6) { l.light(this.G, true); l.grow = 0; sfx('brazier'); hit = true; } return this.hitAny(pos, r, 1) || hit; }
  waterAt(pos, r) { return this.hitAny(pos, r, 1); }
  gust(pl, f) { if (!this.awake) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) { if (this.open) this.hurt(1, this.hitSphere().clone()); else { this.pos.x += f.x * 4; this.pos.z += f.z * 4; sfx('gust'); } } }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 4.5) this.hurt(2, this.hitSphere().clone()); }
  targets(consider, wantFire) { if (this.G.level !== 'moon') return; if (wantFire) for (const l of this.lamps) if (!l.lit && (this.awake || this.G.state.heart14)) consider(l.top, 0.25); if (this.awake && this.open) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Dunereach: the Sandwyrm ----------
// It swims under the sand, a moving mound, and bursts up to snap and spit sand when it is close. Fire and blows find only
// sand. Water on its mound firms the sand round it: it is stuck half out, and anything hurts it until it digs free.
class Sandwyrm extends Guardian {
  constructor(G) {
    super(G, 'dune', 'the Sandwyrm', 'dune', 8, 4); this.heartKey = 'heart15'; this.intro = 'Wet sand holds it'; this.hint = 'It is under the sand. Water its mound and the sand will hold it.';
    this.home = P('dune', 0, -12); this.pos.copy(this.home); this.mode = 'swim'; this.modeT = 3; this.stuck = 0; this.shotT = 2;
    const hide = patchLit(new THREE.MeshLambertMaterial({ color: 0xa8743a, emissive: 0x201008, flatShading: true })), sand = patchLit(new THREE.MeshLambertMaterial({ color: 0xe0b878, flatShading: true }));
    const g = this.obj; this.mound = new THREE.Mesh(new THREE.SphereGeometry(2.4, 12, 6, 0, 6.283, 0, 1.4), sand); this.mound.scale.y = 0.5; g.add(this.mound);
    this.body = new THREE.Group(); g.add(this.body); this.hide = hide;
    for (let k = 0; k < 5; k++) { const seg = new THREE.Mesh(new THREE.SphereGeometry(1.3 - k * 0.12, 10, 8), hide); seg.position.set(0, 1 + k * 1.2, -k * 0.35); this.body.add(seg); }
    const head = new THREE.Group(); head.position.set(0, 6.4, -1.4); this.body.add(head); const jaw = new THREE.Mesh(new THREE.ConeGeometry(1.1, 2, 6), hide); jaw.rotation.x = Math.PI / 2; jaw.position.z = 1.2; head.add(jaw);
    for (const sd of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.2, 6, 4), new THREE.MeshBasicMaterial({ color: 0xff6a2a })); e.position.set(sd * 0.6, 0.5, 0.6); head.add(e); }
    this.head = head; this.rise = 0; this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5); this.mode = 'swim'; this.stuck = 0; this.rise = 0; this.obj.position.copy(this.pos); this.body.position.y = -7; this.obj.visible = !this.dead; }
  get open() { return this.stuck > 0; }
  close() { this.stuck = Math.min(this.stuck, 0.4); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + this.rise * 4 + 1, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1;
    let want = 0;
    if (this.stuck > 0) { this.stuck -= dt; want = 0.6; if (this.stuck <= 0) { this.mode = 'swim'; this.modeT = 2; this.ringOut(p, 0xe0b070, 8); sfx('burn'); } }
    else if (this.mode === 'swim') { want = 0; const sp = 6.5 * dt; p.x += dx / d * sp; p.z += dz / d * sp; if (Math.random() < dt * 30) spawn(v3.set(p.x + (Math.random() - 0.5) * 2, p.y + 0.4, p.z + (Math.random() - 0.5) * 2), { x: 0, y: 2, z: 0 }, { color: 0xe0c080, life: 0.6, size: 0.4 });
      if ((this.modeT -= dt) <= 0 && d < 7) { this.mode = 'up'; this.modeT = 2.6; sfx('thunder'); G.shake(0.4); this.ringOut(p, 0xe0b070, 10); } }
    else { want = 1; if ((this.shotT -= dt) <= 0) { this.shotT = 1.1; this.shoot(this.head.getWorldPosition(v3).clone(), v3b.set(pl.pos.x, pl.pos.y + 1, pl.pos.z).clone(), 12, 0xd8a050, 0.6); } if ((this.modeT -= dt) <= 0) { this.mode = 'swim'; this.modeT = 3 + Math.random() * 2; } }
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 24) { p.x = this.home.x + (p.x - this.home.x) * 24 / hp; p.z = this.home.z + (p.z - this.home.z) * 24 / hp; }
    p.y = groundAt(p.x, p.z, p.y + 5); this.rise += (want - this.rise) * Math.min(1, dt * 5); this.body.position.y = -7 + this.rise * 7; this.body.rotation.y = Math.atan2(dx, dz); this.body.rotation.z = this.stuck > 0 ? Math.sin(this.t * 20) * 0.05 : 0;
    this.hide.emissive.setHex(this.hitT > 0 ? 0x8a4a10 : this.stuck > 0 ? 0x3a2a08 : 0x201008); this.mound.scale.set(1, 0.5 + this.rise * 0.2, 1); this.mound.material.color.setHex(this.stuck > 0 ? 0x7a5a38 : 0xe0b878);
    this.obj.position.copy(p); if (this.rise > 0.4) this.touch(2.2, 7);
  }
  waterAt(pos, r) { if (!this.awake) return false; if (Math.hypot(pos.x - this.pos.x, pos.z - this.pos.z) > 3 + r || pos.y > this.pos.y + 3 + this.rise * 6) return false;
    if (this.open) { this.hurt(1, pos); return true; } this.stuck = 6.5; this.took = 0; this.mode = 'stuck'; sfx('splash'); sfx('clang'); this.G.ui.banner('the sand sets', 'Now!', 'It is stuck fast'); return true; }
  fireAt(pos, r) { if (!this.awake) return false; if (pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 4.5) this.hurt(2, this.hitSphere().clone()); }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; if (this.open || wantWater) consider(this.hitSphere().clone().setY(this.pos.y + 0.6 + this.rise * 3), 0.5); }
}

// ---------- Stormcrest: the Thunderhawk ----------
// Out of reach in the air, and plain hits glance off its storm-feathers. It cannot resist a thundercloud: make one (three
// soakings) and it dives to drink the lightning, which knocks it out of the sky. Down on the ground it is open to anything.
class Thunderhawk extends Guardian {
  constructor(G) {
    super(G, 'storm', 'the Thunderhawk', 'storm', 8, 4); this.heartKey = 'heart16'; this.intro = 'It hungers for lightning'; this.hint = 'Its feathers turn every hit. It drinks lightning: soak a cloud three times and see what it does.';
    this.home = P('storm', 0, -8); this.pos.copy(this.home); this.mode = 'fly'; this.down = 0; this.shotT = 2; this.ang = 0; this.target = null;
    const body = this.mat = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a4a6a, emissive: 0x0a1020, flatShading: true })), pale = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8d4ea, flatShading: true }));
    const g = this.bird = new THREE.Group(); this.obj.add(g); const b = new THREE.Mesh(new THREE.SphereGeometry(1, 10, 8), body); b.scale.set(1, 0.9, 1.8); g.add(b);
    const head = new THREE.Mesh(new THREE.SphereGeometry(0.65, 8, 6), body); head.position.set(0, 0.6, 1.6); g.add(head); const beak = new THREE.Mesh(new THREE.ConeGeometry(0.25, 0.9, 5), new THREE.MeshLambertMaterial({ color: 0xe0b040 })); beak.rotation.x = Math.PI / 2; beak.position.set(0, 0.5, 2.3); g.add(beak);
    for (const sd of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.12, 6, 4), new THREE.MeshBasicMaterial({ color: 0xbfe0ff })); e.position.set(sd * 0.35, 0.8, 2); g.add(e); }
    this.wings = [-1, 1].map((sd) => { const w = new THREE.Group(); w.position.set(sd * 0.8, 0.3, 0); g.add(w); const m = new THREE.Mesh(new THREE.BoxGeometry(3.6, 0.15, 1.6), body); m.position.x = sd * 1.8; w.add(m); const tip = new THREE.Mesh(new THREE.BoxGeometry(1.2, 0.16, 1.2), pale); tip.position.x = sd * 3.8; w.add(tip); w.sd = sd; return w; });
    const tail = new THREE.Mesh(new THREE.BoxGeometry(1.2, 0.12, 1.4), pale); tail.position.set(0, 0.1, -2); g.add(tail);
    this.spark = glowSprite(0xbfd8ff, 0.01, 0.9); g.add(this.spark); this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5) + 0.9; this.mode = 'fly'; this.down = 0; this.obj.position.copy(this.pos); this.bird.rotation.set(0, 0, 0); this.wings.forEach((w) => w.rotation.z = -w.sd * 0.3); this.obj.visible = !this.dead; }
  get open() { return this.down > 0; }
  close() { this.down = Math.min(this.down, 0.5); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 0.4, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, S = G.storm; let flap = 6;
    if (this.down > 0) { this.down -= dt; flap = 0; const gy = groundAt(p.x, p.z, p.y + 2); p.y = Math.max(gy + 0.9, p.y - 14 * dt); this.bird.rotation.z = 0.9; if (this.down <= 0) { this.mode = 'fly'; sfx('gust'); this.ringOut(p, 0xbfd8ff, 9); } }
    else { this.bird.rotation.z *= 0.9;
      const tc = S?.clouds.filter((c) => c.thunder > 0 && Math.hypot(c.pos.x - this.home.x, c.pos.z - this.home.z) < 40).sort((a, b) => a.pos.distanceTo(p) - b.pos.distanceTo(p))[0];
      if (tc) { if (this.mode !== 'seek') { this.mode = 'seek'; G.ui.hint('The Thunderhawk turns towards the thundercloud!', 4); } v3.subVectors(tc.pos, p); const d = v3.length(); v3.setLength(Math.min(d, 9 * dt)); p.add(v3); flap = 12;
        if (d < 2.6) { tc.thunder = 0; tc.wet = 0; S.zap(tc.pos, p.clone()); this.down = 6.5; this.took = 0; this.mode = 'down'; sfx('clang'); G.shake(0.5); G.ui.banner('struck by its own storm', 'Now!', 'It is down'); } }
      else { this.mode = 'fly'; this.ang += dt * 0.6; const want = v3.set(pl.pos.x + Math.cos(this.ang) * 9, pl.pos.y + 7, pl.pos.z + Math.sin(this.ang) * 9); const k = Math.min(1, dt * 1.2); p.lerp(want, k);
        if ((this.shotT -= dt) <= 0) { this.shotT = 2; this.shoot(p.clone(), v3b.set(pl.pos.x, pl.pos.y + 1, pl.pos.z).clone(), 13, 0xbfd8ff); } } }
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 34) { p.x = this.home.x + (p.x - this.home.x) * 34 / hp; p.z = this.home.z + (p.z - this.home.z) * 34 / hp; }
    this.wings.forEach((w) => w.rotation.z = -w.sd * (flap ? Math.sin(this.t * flap) * 0.6 : 0.1)); this.bird.rotation.y = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z);
    this.mat.emissive.setHex(this.hitT > 0 ? 0x6a7aaa : this.down > 0 ? 0x2a3a6a : 0x0a1020); this.spark.scale.setScalar(this.down > 0 ? 3 + Math.random() * 2 : 0.01);
    this.obj.position.copy(p); if (this.down > 0) this.touch(2, 2);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.4 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  waterAt(pos, r) { return this.fireAt(pos, r); }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 4.5) this.hurt(2, this.hitSphere().clone()); }
  targets(consider) { if (this.awake && this.open) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Prismhold: the Prism Golem ----------
// A giant of crystal that, like every crystal here, keeps the last spell that touched it and throws it back at you. A spell
// it already remembers glances off; a different one cracks it and becomes the one it remembers. So change spells: ember,
// then tide, then a gust, then a Terra pillar under it...
const GKIND_COL = { none: 0x8a84a8, fire: 0xff7a30, wind: 0x9ae8ff, water: 0x3a8ad8, stone: 0xc8a878 };
class Golem extends Guardian {
  constructor(G) {
    super(G, 'prism', 'the Prism Golem', 'prism', 8, 8); this.heartKey = 'heart17'; this.intro = 'It remembers every spell'; this.hint = 'It shrugs off the spell it remembers. Hit it with a different one each time.';
    this.home = P('prism', 0, -12); this.pos.copy(this.home); this.kind = 'none'; this.shotT = 2.5; this.walk = 0; this.yaw = 0; this.seen = new Set();
    this.mat = new THREE.MeshLambertMaterial({ color: GKIND_COL.none, emissive: 0x100818, flatShading: true, transparent: true, opacity: 0.92 }); const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a3e66, flatShading: true }));
    const g = this.obj, add = (geo, mat, x, y, z, par = g) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    this.legs = [-1, 1].map((s) => { const h = new THREE.Group(); h.position.set(s * 1.1, 2.4, 0); g.add(h); add(new THREE.CylinderGeometry(0.5, 0.7, 2.4, 6), rock, 0, -1.2, 0, h); return h; });
    this.body = add(new THREE.OctahedronGeometry(1.9, 0), this.mat, 0, 4.4, 0); this.body.scale.set(1, 1.3, 0.9); add(new THREE.OctahedronGeometry(0.8, 0), this.mat, 0, 7, 0);
    this.arms = [-1, 1].map((s) => { const h = new THREE.Group(); h.position.set(s * 2.1, 5.2, 0); g.add(h); const a = add(new THREE.OctahedronGeometry(0.7, 0), this.mat, 0, -1.2, 0, h); a.scale.set(0.8, 2, 0.8); return h; });
    this.eye = add(new THREE.SphereGeometry(0.22, 8, 6), new THREE.MeshBasicMaterial({ color: 0xffffff }), 0, 7.1, 0.7); this.glow = glowSprite(0xe0c8ff, 5, 0.4); this.glow.position.y = 4.4; g.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5); this.setKind('none'); this.obj.position.copy(this.pos); this.obj.visible = !this.dead; }
  setKind(k) { this.kind = k; const c = GKIND_COL[k]; this.mat.color.setHex(c); this.mat.emissive.setHex(k === 'none' ? 0x100818 : new THREE.Color(c).multiplyScalar(0.3).getHex()); this.glow.material.color.setHex(c); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 4.4, this.pos.z); }
  hitBy(k, at) { if (!this.awake) return; if (k === this.kind) { this.clang(at); return; } this.setKind(k); this.took = 0; this.hurt(1, at); this.seen.add(k);
    if (this.hp > 0) { burst(at, { n: 30, color: GKIND_COL[k], speed: 7, life: 0.6, size: 0.5 }); if (this.seen.size === 1) this.G.ui.hint('It cracked! Now it remembers that spell. Use a different one.', 5); } }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz);
    for (const q of G.spells.pillars) if (q.life > 0 && !q.golemSeen) { q.golemSeen = true; if (Math.hypot(q.x - p.x, q.z - p.z) < q.r + 2.2) { this.hitBy('stone', this.hitSphere().clone()); p.y += 1; } }
    this.yaw = Math.atan2(dx, dz); if (d > 5) { const sp = 1.8 * dt; p.x += dx / d * sp; p.z += dz / d * sp; this.walk += dt * 4; }
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 20) { p.x = this.home.x + (p.x - this.home.x) * 20 / hp; p.z = this.home.z + (p.z - this.home.z) * 20 / hp; }
    p.y = groundAt(p.x, p.z, p.y + 3);
    // it throws back whatever it remembers
    if ((this.shotT -= dt) <= 0) { const k = this.kind, from = this.hitSphere().clone().setY(p.y + 7), to = v3.set(pl.pos.x + pl.vel.x * 0.3, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.3);
      if (k === 'stone') { this.shotT = 3; this.ringOut(p, GKIND_COL.stone, 8); }
      else if (k === 'wind') { this.shotT = 2.6; sfx('gust'); if (d < 14) { pl.vel.x += dx / (d || 1) * 16; pl.vel.z += dz / (d || 1) * 16; pl.vel.y = Math.max(pl.vel.y, 6); burst(pl.pos, { n: 24, color: GKIND_COL.wind, speed: 6, life: 0.5, size: 0.4 }); } }
      else if (k === 'water') { this.shotT = 2.2; for (const o of [-0.25, 0, 0.25]) this.shoot(from, to.clone().add(v3b.set(Math.cos(this.yaw) * o * d, 0, -Math.sin(this.yaw) * o * d)), 12, GKIND_COL.water, 0.5); }
      else { this.shotT = k === 'fire' ? 1.6 : 2.4; this.shoot(from, to, 14, GKIND_COL[k]); } }
    this.legs.forEach((l, i) => { l.rotation.x = Math.sin(this.walk + i * Math.PI) * 0.4; }); this.arms.forEach((a, i) => { a.rotation.x = Math.sin(this.t * 2 + i) * 0.3; });
    this.body.rotation.y += dt * 0.6; this.mat.emissive.setHex(this.hitT > 0 ? 0xffffff : this.kind === 'none' ? 0x100818 : new THREE.Color(GKIND_COL[this.kind]).multiplyScalar(0.3).getHex());
    this.obj.position.copy(p); this.obj.rotation.y = this.yaw; this.touch(2.2, 8);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.hitBy('fire', pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.hitBy('water', pos); return true; }
  gust(pl, f) { if (!this.awake) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 12 && (dx * f.x + dz * f.z) / d > 0.6) this.hitBy('wind', this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.2; }
  targets(consider) { if (this.awake) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Echovale: the Hollow Choir ----------
// Three masks singing round one hollow voice. It sings away any single hit; only two hits at the same moment crack it.
// One caster cannot do that alone, but an echo stone can: cast at it from a stone, then hit it again as the echo fires.
// Three stones stand round its home for that.
class Choir extends Guardian {
  constructor(G) {
    super(G, 'echo', 'the Hollow Choir', 'echo', 6, 6); this.heartKey = 'heart18'; this.intro = 'It sings away every blow'; this.hint = 'It sings away a single hit. Strike it twice at the same moment: cast from an echo stone, then again as the echo fires.';
    this.home = P('echo', 0, -10); this.pos.copy(this.home); this.lastHit = -9; this.shotT = 2.5; this.ringT = 5; this.ang = 0;
    const mask = new THREE.MeshLambertMaterial({ color: 0xd8e8e0, emissive: 0x1a2a26, flatShading: true }); this.maskM = mask;
    this.masks = [0, 1, 2].map((k) => { const g = new THREE.Group(); this.obj.add(g); const f = new THREE.Mesh(new THREE.SphereGeometry(0.9, 10, 8, 0, Math.PI), mask); f.rotation.y = -Math.PI / 2; g.add(f);
      for (const sd of [-1, 1]) { const e = new THREE.Mesh(new THREE.CircleGeometry(0.16, 8), new THREE.MeshBasicMaterial({ color: 0x0a1210 })); e.position.set(sd * 0.32, 0.18, 0.9); g.add(e); }
      const m = new THREE.Mesh(new THREE.CircleGeometry(0.22, 10), new THREE.MeshBasicMaterial({ color: 0x0a1210 })); m.scale.y = 1.6; m.position.set(0, -0.32, 0.9); g.add(m); g.userData.k = k; return g; });
    this.core = new THREE.Mesh(new THREE.IcosahedronGeometry(0.7, 1), new THREE.MeshBasicMaterial({ color: 0x9af0d8 })); this.obj.add(this.core); this.halo = glowSprite(0x9af0d8, 5, 0.5); this.obj.add(this.halo);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5) + 2.2; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.place(0); }
  place(spread) { this.masks.forEach((g, k) => { const a = this.ang + k * 2.094; g.position.set(Math.cos(a) * (1.6 + spread), 1.6 + Math.sin(this.t * 2 + k) * 0.3, Math.sin(a) * (1.6 + spread)); g.rotation.y = Math.atan2(Math.cos(a), Math.sin(a)); }); this.core.position.y = 1.6; this.halo.position.y = 1.6; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 1.6, this.pos.z); }
  strike(at) { if (!this.awake) return; const t = this.G.time, d = t - this.lastHit; this.lastHit = t;
    if (d < 0.3) { this.took = 0; // under Ember's cooldown, so one caster alone cannot do it
      this.hurt(1, at); this.lastHit = -9; this.G.ui.hint('Two at once: it cracks!', 3); } else { this.clang(at); burst(at, { n: 16, color: 0x9af0d8, speed: 5, life: 0.5, size: 0.4 }); } }
  update(dt) {
    if (!this.tick(dt)) { this.ang += dt * 0.4; if (!this.dead) this.place(0); return; } const G = this.G, pl = G.player, p = this.pos; this.ang += dt * 1.2;
    const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz); if (d > 6) { p.x += dx / d * 1.4 * dt; p.z += dz / d * 1.4 * dt; }
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 14) { p.x = this.home.x + (p.x - this.home.x) * 14 / hp; p.z = this.home.z + (p.z - this.home.z) * 14 / hp; }
    p.y += ((groundAt(p.x, p.z, p.y + 3) + 2.2) - p.y) * Math.min(1, dt * 3);
    if ((this.shotT -= dt) <= 0) { this.shotT = 2.4; const from = this.hitSphere().clone(); this.shoot(from, v3.set(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.4), 12, 0x9af0d8); }
    if ((this.ringT -= dt) <= 0) { this.ringT = 6; this.ringOut(p.clone().setY(groundAt(p.x, p.z, p.y)), 0x9af0d8, 8); }
    this.place(this.hitT > 0 ? 0.8 : 0); this.maskM.emissive.setHex(this.hitT > 0 ? 0x6a8a80 : 0x1a2a26); this.core.rotation.y += dt * 2; this.obj.position.copy(p); this.touch(1.6, 3.4);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.strike(pos.clone()); return true; }
  waterAt(pos, r) { return this.fireAt(pos, r); }
  gust(pl, f) { if (!this.awake) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 12 && (dx * f.x + dz * f.z) / d > 0.6) this.strike(this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2; }
  targets(consider) { if (this.awake) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Capwood: the Sporeking ----------
// A giant mushroom that hops at you. Its cap is armour, and a trampoline: land on it and it throws you off. Ember burns
// the cap down a size at a time; bare-headed it reels for a few seconds and anything hurts it (a ground pound most).
// Then the cap grows back, bigger the angrier it gets. Tide makes it grow, so do not.
class Sporeking extends Guardian {
  constructor(G) {
    super(G, 'cap', 'the Sporeking', 'cap', 8, 3); this.heartKey = 'heart19'; this.intro = 'Its cap is its crown'; this.hint = 'Its cap turns every blow. Burn it down with ember, then strike its bare head.';
    this.home = P('cap', 0, -10); this.pos.copy(this.home); this.size = 3; this.bare = 0; this.burnT = 0; this.hopT = 2; this.vy = 0; this.air = false; this.shotT = 3; this.k = 3;
    const stalk = patchLit(new THREE.MeshLambertMaterial({ color: 0xe8dcc8, flatShading: true })); this.capM = new THREE.MeshLambertMaterial({ color: 0xc03a5a, emissive: 0x1a0408, flatShading: true });
    const g = this.obj; this.stalk = new THREE.Mesh(new THREE.CylinderGeometry(1, 1.3, 3, 10), stalk); this.stalk.position.y = 1.5; g.add(this.stalk);
    for (const sd of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.22, 8, 6), new THREE.MeshBasicMaterial({ color: 0x1a0a10 })); e.position.set(sd * 0.4, 2.2, 0.95); g.add(e); }
    this.head = new THREE.Mesh(new THREE.SphereGeometry(1.05, 12, 8), stalk); this.head.position.y = 3; g.add(this.head);
    this.capMesh = new THREE.Mesh(new THREE.SphereGeometry(1, 18, 8, 0, 6.283, 0, Math.PI / 2), this.capM); this.capMesh.position.y = 3.2; g.add(this.capMesh);
    for (let k = 0; k < 7; k++) { const d = new THREE.Mesh(new THREE.CircleGeometry(0.14, 8), new THREE.MeshBasicMaterial({ color: 0xfff0e0 })); const a = k * 0.9; d.position.set(Math.cos(a) * 0.6, 0.72, Math.sin(a) * 0.6); d.lookAt(Math.cos(a) * 2, 2.4, Math.sin(a) * 2); this.capMesh.add(d); }
    this.plat = { x: 0, z: 0, r: 2, top: -999, bottom: -1000, solid: true, bounce: 20 }; G.platforms.push(this.plat);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5); this.size = 3; this.bare = 0; this.k = 3; this.air = false; this.vy = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.plat.solid = false; this.plat.top = -999; }
  get open() { return this.bare > 0; }
  close() { this.bare = Math.min(this.bare, 0.3); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3, this.pos.z); }
  burn(at) { if (this.burnT > 0 || this.size === 0) return; this.burnT = 0.5; this.size--; sfx('burn'); burst(at, { n: 30, color: 0xff7a30, speed: 6, life: 0.6, size: 0.5, up: 2 });
    if (this.size === 0) { this.bare = 5; this.took = 0; sfx('clang'); this.G.ui.banner('its cap is gone', 'Now!', 'Strike its bare head'); } }
  update(dt) {
    if (!this.tick(dt)) { if (!this.dead) { this.plat.solid = false; this.plat.top = -999; } return; } const G = this.G, pl = G.player, p = this.pos; this.burnT -= dt;
    if (this.bare > 0) { this.bare -= dt; if (this.bare <= 0) { this.size = 3; sfx('tide'); this.ringOut(p, 0xd8a0ff, 9); } }
    else { // hop at the player; land with a ring
      const gy = groundAt(p.x, p.z, p.y + 3);
      if (!this.air && (this.hopT -= dt) <= 0) { this.hopT = 2.6; this.air = true; this.vy = 13; const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1; this.hv = { x: dx / d * Math.min(7, d / 1.6), z: dz / d * Math.min(7, d / 1.6) }; }
      if (this.air) { this.vy -= 22 * dt; p.x += this.hv.x * dt; p.z += this.hv.z * dt; p.y += this.vy * dt; const g2 = groundAt(p.x, p.z, p.y + 3); if (p.y <= g2 && this.vy < 0) { p.y = g2; this.air = false; this.ringOut(p, 0xd8a0ff, 8); G.shake(0.3); } }
      else p.y = gy;
      if ((this.shotT -= dt) <= 0) { this.shotT = 3; for (const a of [-0.3, 0, 0.3]) { const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, c = Math.cos(a), sn = Math.sin(a); this.shoot(this.hitSphere().clone().setY(p.y + 4), v3.set(p.x + (dx * c - dz * sn), pl.pos.y + 1, p.z + (dx * sn + dz * c)), 10, 0xd8a0ff, 0.6); } } }
    const hp = Math.hypot(p.x - this.home.x, p.z - this.home.z); if (hp > 18) { p.x = this.home.x + (p.x - this.home.x) * 18 / hp; p.z = this.home.z + (p.z - this.home.z) * 18 / hp; }
    this.k += (this.size - this.k) * Math.min(1, dt * 6); const cr = 0.6 + this.k * 0.75; this.capMesh.scale.set(cr, cr * 0.6, cr); this.capMesh.visible = this.k > 0.08;
    Object.assign(this.plat, { x: p.x, z: p.z, r: cr * 0.95, top: p.y + 3.2 + cr * 0.6, solid: this.size > 0, bounce: 14 + this.size * 4 }); this.plat.bottom = this.plat.top - 0.4;
    this.capM.emissive.setHex(this.hitT > 0 ? 0x8a2a3a : this.bare > 0 ? 0x000000 : 0x1a0408); this.head.material.emissive?.setHex?.(this.bare > 0 && this.hitT > 0 ? 0x6a4a3a : 0);
    this.obj.position.copy(p); this.obj.rotation.y = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z); this.obj.rotation.z = this.bare > 0 ? Math.sin(this.t * 6) * 0.15 : 0; this.touch(1.4, 3);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else this.burn(pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else if (this.size < 3) { this.size++; sfx('tide'); this.G.hintOnce('king-grow', 'Water only makes its cap grow back.', 5); } else this.clang(pos); return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3) this.hurt(2, this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2; }
  targets(consider, wantFire) { if (this.awake && (wantFire || this.open)) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Bubblemere: the Brine Maw ----------
// A giant clam with two anemones of its own. Shut, it spits bubbles at you; every so often it gapes and breathes in,
// pulling in whatever floats near (you too, gently). A bubble it swallows chokes it: shell open, pearl bare, and then
// anything hurts it. So blow a bubble from one of its anemones while it is shut, and be ready when it gapes.
class Maw extends Guardian {
  constructor(G) {
    super(G, 'bub', 'the Brine Maw', 'bub', 6, 3); this.heartKey = 'heart20'; this.intro = 'It breathes in the sea'; this.hint = 'Its shell turns every blow. Feed it a bubble when it gapes.';
    this.home = P('bub', 16, -12); this.pos.copy(this.home); this.phase = 'shut'; this.phT = 4; this.shotT = 1.5; this.choke = 0; this.gape = 0; this.wells = null;
    const shellM = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a9aa8, flatShading: true })), g = this.obj;
    this.lower = new THREE.Mesh(new THREE.SphereGeometry(3, 16, 8, 0, 6.283, Math.PI / 2, Math.PI / 2), shellM); this.lower.scale.y = 0.45; this.lower.position.y = 1.4; g.add(this.lower);
    this.lid = new THREE.Group(); this.lid.position.set(0, 1.4, -2.6); g.add(this.lid); const up = new THREE.Mesh(new THREE.SphereGeometry(3, 16, 8, 0, 6.283, 0, Math.PI / 2), shellM); up.scale.y = 0.5; up.position.z = 2.6; this.lid.add(up);
    for (let k = -3; k <= 3; k++) { const r = new THREE.Mesh(new THREE.BoxGeometry(0.18, 0.2, 5.6), shellM); r.position.set(k * 0.75, 1.35 - Math.abs(k) * 0.12, 2.6); r.rotation.y = k * 0.12; this.lid.add(r); }
    this.pearlM = new THREE.MeshLambertMaterial({ color: 0xf4eef8, emissive: 0x4a3a5a }); this.pearl = new THREE.Mesh(new THREE.SphereGeometry(0.9, 16, 12), this.pearlM); this.pearl.position.set(0, 1.6, 0.2); g.add(this.pearl);
    this.glow = glowSprite(0x9ae8ff, 0.01, 0.6); this.glow.position.set(0, 2, 1.5); g.add(this.glow);
    this.sleepPose();
  }
  setup() { if (this.wells || !this.G.bub) return; const B = this.G.bub, h = this.home; this.wells = [[-7, 7], [7, 7]].map(([dx, dz]) => { const p = h.clone().add(new THREE.Vector3(dx, 0, dz)); p.y = groundAt(p.x, p.z, p.y + 6); return B.addWell(p, 2.6); }); }
  sleepPose() { this.setup(); this.pos.copy(this.home); this.pos.y = groundAt(this.home.x, this.home.z, this.home.y + 5); this.phase = 'shut'; this.phT = 4; this.choke = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.lid.rotation.x = 0; }
  get open() { return this.choke > 0; }
  close() { this.choke = Math.min(this.choke, 0.4); }
  mouth() { return v3b.set(this.pos.x + Math.sin(this.obj.rotation.y) * 2.4, this.pos.y + 1.8, this.pos.z + Math.cos(this.obj.rotation.y) * 2.4); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 1.8, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, B = G.bub;
    if (this.choke > 0) { this.choke -= dt; if (this.choke <= 0) { this.phase = 'shut'; this.phT = 4.5; this.took = 0; this.ringOut(p, 0x9ae8ff, 9); } }
    else if ((this.phT -= dt) <= 0) { if (this.phase === 'shut') { this.phase = 'gape'; this.phT = 4; sfx('gust'); G.hintOnce('maw-gape', 'It gapes and breathes in. Feed it a bubble!', 6); } else { this.phase = 'shut'; this.phT = 5; } }
    if (this.choke <= 0) this.obj.rotation.y = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z);
    if (this.phase === 'shut' && this.choke <= 0 && (this.shotT -= dt) <= 0) { this.shotT = 1.7; this.shoot(this.mouth().clone(), v3.set(pl.pos.x, pl.pos.y + 1, pl.pos.z), 9, 0x9ae8ff); }
    if (this.phase === 'gape' && this.choke <= 0) { const m = this.mouth(); // breathing in
      for (const b of B?.bubbles || []) { const dx = m.x - b.pos.x, dz = m.z - b.pos.z, d = Math.hypot(dx, dz); if (d < 16) { b.vel.x += dx / Math.max(d, 0.1) * 9 * dt; b.vel.z += dz / Math.max(d, 0.1) * 9 * dt; }
        if (d < 2.6 && Math.abs(b.pos.y - m.y) < 4) { B.pop(b, true); this.choke = 6; this.took = 0; sfx('clang'); G.shake(0.4); burst(m, { n: 40, color: 0xc8f4ff, speed: 6, life: 0.6, size: 0.5 }); G.ui.banner('it chokes', 'Now!', 'Strike the pearl'); break; } }
      const dx = m.x - pl.pos.x, dz = m.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 11 && d > 1 && pl.grounded) { pl.pos.x += dx / d * 2.2 * dt; pl.pos.z += dz / d * 2.2 * dt; }
      if (Math.random() < dt * 30) spawn(v3.set(m.x + (Math.random() - 0.5) * 12, m.y + Math.random() * 3, m.z + (Math.random() - 0.5) * 12), { x: (m.x - v3.x) * 0.6, y: 0, z: (m.z - v3.z) * 0.6 }, { color: 0xc8f4ff, life: 0.5, size: 0.25 }); }
    this.gape += ((this.choke > 0 ? 1.1 : this.phase === 'gape' ? 0.55 : 0) - this.gape) * Math.min(1, dt * 5); this.lid.rotation.x = -this.gape;
    this.pearlM.emissive.setHex(this.hitT > 0 ? 0xffd27a : this.choke > 0 ? 0x8a7a9a : 0x2a2a3a); this.glow.scale.setScalar(this.choke > 0 ? 5 : 0.01); this.touch(3, 3);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.4 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.4 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.6) this.hurt(2, this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.6; }
  targets(consider, wantFire, wantWater) { if (this.awake && this.open) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Teeterfall: the Anvil Toad ----------
// A toad as heavy as two stones (4) squats on a pan of its own scale and spits at you. Every few seconds it leaps onto the
// other pan, which sinks and throws whatever stood on the pan it left. Weigh down the pan it sits on (five or more,
// a stone and three splashes): when it leaps, the other pan cannot sink, so it bounces off and lands on its back.
// Getting up, it shakes the scale and tips both pans out, so load it again for the next round.
class Toad extends Guardian {
  constructor(G) {
    super(G, 'tee', 'the Anvil Toad', 'tee', 6, 3); this.heartKey = 'heart21'; this.intro = 'It weighs as much as two stones'; this.hint = 'Its hide turns every blow. Weigh down the pan it sits on: when it leaps, the scale cannot tip, and it falls.';
    this.home = P('tee', 16, -12); this.pos.copy(this.home); this.sc = null; this.k = 0; this.phase = 'sit'; this.phT = 3.5; this.shotT = 1.8; this.lie = 0; this.flip = 0;
    const skin = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a7a3a, flatShading: true })), iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4a52, flatShading: true }));
    this.bellyM = new THREE.MeshLambertMaterial({ color: 0xd8c890, emissive: 0x000000 }); const g = this.body = new THREE.Group(); this.obj.add(g);
    const add = (geo, mat, x, y, z, par = g) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    add(new THREE.SphereGeometry(1.5, 14, 10), skin, 0, 1.2, 0).scale.set(1.25, 0.8, 1.15); add(new THREE.SphereGeometry(1.3, 12, 8), this.bellyM, 0, 0.9, 0.15).scale.set(1.1, 0.6, 1.05);
    for (const s of [-1, 1]) { add(new THREE.SphereGeometry(0.42, 10, 8), skin, s * 0.75, 2.15, 0.9); add(new THREE.SphereGeometry(0.22, 8, 6), new THREE.MeshBasicMaterial({ color: 0xffd060 }), s * 0.8, 2.3, 1.2);
      add(new THREE.SphereGeometry(0.5, 8, 6), skin, s * 1.5, 0.35, 0.9).scale.set(1, 0.5, 1.4); add(new THREE.SphereGeometry(0.55, 8, 6), skin, s * 1.6, 0.4, -0.8).scale.set(1, 0.5, 1.4); }
    add(new THREE.BoxGeometry(1.6, 0.55, 0.9), iron, 0, 2.25, -0.3); add(new THREE.ConeGeometry(0.28, 0.9, 6), iron, 0, 2.25, 0.55).rotation.x = Math.PI / 2; add(new THREE.BoxGeometry(0.8, 0.5, 0.6), iron, 0, 1.85, -0.3);
    this.glow = glowSprite(0xe8c060, 0.01, 0.6); this.glow.position.set(0, 0.6, 0); this.obj.add(this.glow);
    this.sleepPose();
  }
  setup() { if (this.sc || !this.G.tee) return; const T = this.G.tee; this.sc = T.addScale(T.pivotOver(this.home), new THREE.Vector3(1, 0, 0), {}); }
  panPos(k) { return this.sc.pans[k].g.position; }
  sleepPose() { this.setup(); if (!this.sc) return; const sc = this.sc; this.k = 0; this.phase = 'sit'; this.phT = 3.5; this.lie = 0; this.flip = 0; sc.extra[0] = this.dead ? 0 : 4; sc.extra[1] = 0;
    this.pos.copy(this.G.tee.panPosAt(sc, 0)); this.obj.position.copy(this.pos); this.obj.visible = !this.dead; this.body.rotation.z = 0; }
  get open() { return this.phase === 'lie'; }
  close() { this.lie = Math.min(this.lie, 0.4); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 1.2, this.pos.z); }
  defeat() { if (this.sc) this.sc.extra = [0, 0]; super.defeat(); }
  update(dt) {
    this.setup(); if (!this.tick(dt) || !this.sc) return; const G = this.G, pl = G.player, sc = this.sc, T = G.tee, p = this.pos;
    if (this.phase === 'sit') { p.copy(this.panPos(this.k)); sc.extra[this.k] = 4; sc.extra[1 - this.k] = 0; this.obj.rotation.y = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z);
      if ((this.shotT -= dt) <= 0) { this.shotT = 1.8; this.shoot(v3.set(p.x, p.y + 1.8, p.z), v3b.set(pl.pos.x, pl.pos.y + 1, pl.pos.z).clone(), 11, 0xe8c060, 0.35); }
      if ((this.phT -= dt) <= 0) { this.phase = 'leap'; this.phT = 0; this.from = p.clone(); sc.extra[this.k] = 0; this.k = 1 - this.k; sfx('jump'); } }
    else if (this.phase === 'leap') { const u = Math.min(1, this.phT += dt / 0.9), to = this.panPos(this.k); p.lerpVectors(this.from, to, u); p.y += Math.sin(u * Math.PI) * 6;
      if (u >= 1) { const other = T.weight(sc, 1 - this.k), here = T.weight(sc, this.k) + 4;
        if (other - here >= 0.5) { this.phase = 'fall'; this.phT = 0; this.from = p.clone(); const f = sc.pivot.clone().addScaledVector(sc.side, 4.5); f.y = groundAt(f.x, f.z, f.y); this.fallTo = f; sfx('clang'); G.shake(0.3); G.ui.banner('the scale holds', 'It bounces off!', 'Strike while it is on its back'); }
        else { sc.extra[this.k] = 4; sc.snapT = 0.4; this.phase = 'sit'; this.phT = 3.5; sfx('clang'); G.shake(0.4); rumble(0.5, 0.5, 200); this.ringOut(v3.set(sc.pivot.x, groundAt(sc.pivot.x, sc.pivot.z, sc.pivot.y), sc.pivot.z).clone(), 0xe8c060, 9);
          if (pl.standingOn === sc.pans[1 - this.k].plat) T.fling(sc, 1); G.hintOnce('toad-slam', 'Its leap sinks the pan it lands on. Weigh down the pan it sits on first.', 8); } } }
    else if (this.phase === 'fall') { const u = Math.min(1, this.phT += dt / 0.7); p.lerpVectors(this.from, this.fallTo, u); p.y += Math.sin(u * Math.PI) * 3; this.flip = u;
      if (u >= 1) { this.phase = 'lie'; this.lie = 5; this.took = 0; G.shake(0.5); this.ringOut(p.clone(), 0xe8c060, 8); } }
    else if (this.phase === 'lie') { this.flip = 1; if ((this.lie -= dt) <= 0) { // up it gets, shakes the scale empty, and hops back on
      sc.water = [0, 0]; sc.stone = [0, 0]; for (const pn of sc.pans) burst(pn.g.position.clone().setY(pn.g.position.y + 0.6), { n: 24, color: 0xc8b890, speed: 5, life: 0.5, size: 0.4 }); sfx('clang');
      this.phase = 'leap'; this.phT = 0; this.from = p.clone(); this.k = sc.s > 0 ? 0 : 1; this.flip = 0; } }
    this.body.rotation.z += ((this.flip > 0.5 ? Math.PI : 0) - this.body.rotation.z) * Math.min(1, dt * 8); this.body.position.y = this.flip > 0.5 ? 2.4 : 0;
    this.bellyM.emissive.setHex(this.hitT > 0 ? 0xffd27a : this.open ? 0x5a4a20 : 0); this.glow.scale.setScalar(this.open ? 5 : 0.01);
    this.obj.position.copy(p); if (this.phase === 'lie' || this.phase === 'sit') this.touch(2.2, 2.6);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.6) this.hurt(2, this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2; }
  targets(consider) { if (this.awake && this.open) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Tumbledown: the Rumbleback, a stone armadillo that curls up and rolls like a boulder ----------
// It obeys the world's rule: mud stops it dead and a Terra pillar stops it like a wall, and either leaves it dazed on its
// back for a while. Its shell turns every blow while it walks or rolls.
class Rumbleback extends Guardian {
  constructor(G) {
    super(G, 'roll', 'the Rumbleback', 'roll', 6, 3); this.heartKey = 'heart22'; this.intro = 'It rolls like the boulders do'; this.hint = 'Its shell turns every blow. Stop it as it rolls: mud or a Terra pillar in its way, and it tumbles onto its back.';
    this.home = P('roll', -22, 22); this.pos.copy(this.home); this.phase = 'watch'; this.phT = 2.5; this.shotT = 1.6; this.vel = new THREE.Vector3(); this.flip = 0; this.daze = 0;
    const shell = patchLit(new THREE.MeshLambertMaterial({ color: 0x8e887a, flatShading: true })), skin = patchLit(new THREE.MeshLambertMaterial({ color: 0xb08a6a, flatShading: true })), band = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a564c, flatShading: true }));
    this.bellyM = new THREE.MeshLambertMaterial({ color: 0xd8b890, emissive: 0x000000 });
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const w = this.walk = new THREE.Group(); this.obj.add(w);
    add(w, new THREE.SphereGeometry(1.9, 14, 10, 0, 6.283, 0, Math.PI / 2), shell, 0, 0.55, 0).scale.set(1, 0.95, 1.35);
    for (let k = -2; k <= 2; k++) add(w, new THREE.TorusGeometry(1.75, 0.12, 5, 18, Math.PI), band, 0, 0.55, k * 0.55).scale.set(1, 1.0, 1);
    add(w, new THREE.SphereGeometry(1.75, 12, 8), this.bellyM, 0, 0.6, 0).scale.set(1, 0.42, 1.3);
    const head = add(w, new THREE.SphereGeometry(0.6, 10, 8), skin, 0, 0.75, 2.45); head.scale.set(0.85, 0.75, 1.3); add(w, new THREE.SphereGeometry(0.13, 6, 5), new THREE.MeshBasicMaterial({ color: 0x1a1410 }), 0, 0.75, 3.2);
    for (const e of [-1, 1]) { add(w, new THREE.ConeGeometry(0.17, 0.55, 6), skin, e * 0.32, 1.3, 2.25); add(w, new THREE.SphereGeometry(0.11, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffc060 }), e * 0.34, 0.98, 2.85);
      for (const z of [-1.1, 1.1]) add(w, new THREE.CylinderGeometry(0.3, 0.34, 0.6, 6), skin, e * 1.35, 0.3, z); }
    add(w, new THREE.ConeGeometry(0.32, 1.6, 6), shell, 0, 0.5, -2.7).rotation.x = -Math.PI / 2 - 0.2;
    const b = this.ball = new THREE.Group(); this.obj.add(b); b.visible = false; b.position.y = 1.9;
    add(b, new THREE.DodecahedronGeometry(1.9, 1), shell, 0, 0, 0); for (let k = 0; k < 3; k++) { const t = add(b, new THREE.TorusGeometry(1.92, 0.13, 5, 24), band, 0, 0, 0); t.rotation.y = k * Math.PI / 3; }
    this.glow = glowSprite(0xd8a070, 0.01, 0.6); this.glow.position.set(0, 1, 0); this.obj.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.phase = 'watch'; this.phT = 2.5; this.flip = 0; this.daze = 0; this.vel.set(0, 0, 0); this.walk.visible = true; this.ball.visible = false; this.walk.rotation.z = 0; this.walk.position.y = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; }
  get open() { return this.phase === 'dazed'; }
  close() { this.daze = Math.min(this.daze, 0.4); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 1.2, this.pos.z); }
  stopped(why) { const G = this.G; this.phase = 'dazed'; this.daze = 5; this.took = 0; this.vel.set(0, 0, 0); this.ball.visible = false; this.walk.visible = true; sfx('thud'); sfx('clang'); G.shake(0.5); rumble(0.7, 0.6, 250);
    burst(this.pos.clone().setY(this.pos.y + 1), { n: 40, color: why === 'mud' ? 0x6a4a30 : 0xb6e36a, speed: 7, life: 0.7, size: 0.5, up: 3 }); G.ui.banner(why === 'mud' ? 'stuck in the mud' : 'it hits the pillar', 'It tumbles over!', 'Strike while it is on its back'); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, R = G.roll;
    const toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1;
    if (this.phase === 'watch') { this.obj.rotation.y = Math.atan2(toP.x, toP.z); if (dP > 6) { const nx = p.x + toP.x / dP * 2.2 * dt, nz = p.z + toP.z / dP * 2.2 * dt, gy = groundAt(nx, nz, p.y + 2); if (gy > p.y - 2) { p.x = nx; p.z = nz; p.y = gy; } }
      if ((this.shotT -= dt) <= 0) { this.shotT = 1.6; this.shoot(v3b.set(p.x, p.y + 1.6, p.z).clone(), new THREE.Vector3(pl.pos.x, pl.pos.y + 1, pl.pos.z), 10, 0xb8a888, 0.4); }
      if ((this.phT -= dt) <= 0) { this.phase = 'curl'; this.phT = 0.7; sfx('dodge'); } }
    else if (this.phase === 'curl') { this.walk.scale.setScalar(Math.max(0.6, this.walk.scale.x - dt)); if (Math.random() < dt * 30) spawn(v3b.set(p.x + (Math.random() - 0.5) * 3, p.y + 0.3, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 2, z: 0 }, { color: 0xb8a888, life: 0.5, size: 0.4 });
      if ((this.phT -= dt) <= 0) { this.phase = 'roll'; this.phT = 3.2; this.walk.visible = false; this.walk.scale.setScalar(1); this.ball.visible = true; this.vel.set(toP.x / dP * 11, 0, toP.z / dP * 11); sfx('thud'); G.hintOnce('roll-guard', 'It rolls at you like a boulder. What stops a boulder?', 8); } }
    else if (this.phase === 'roll') { // a slight turn toward you, the world's rule on mud and pillars, the island's edge
      const want = Math.atan2(toP.x, toP.z), cur = Math.atan2(this.vel.x, this.vel.z); let dA = want - cur; dA = Math.atan2(Math.sin(dA), Math.cos(dA)); const a = cur + Math.max(-0.8 * dt, Math.min(0.8 * dt, dA));
      this.vel.set(Math.sin(a) * 11, 0, Math.cos(a) * 11); const nx = p.x + this.vel.x * dt, nz = p.z + this.vel.z * dt, gy = groundAt(nx, nz, p.y + 2);
      if (gy < p.y - 3) { this.vel.multiplyScalar(-1); } else { p.x = nx; p.z = nz; p.y = gy; }
      const AX = v3b.set(this.vel.z, 0, -this.vel.x).normalize(); this.ball.rotateOnWorldAxis(AX, 11 * dt / 1.9);
      if (R?.inMud(p)) { this.stopped('mud'); return; }
      for (const q of G.spells.pillars) if (q.life > 0 && q.top > p.y + 0.5 && Math.hypot(q.x - p.x, q.z - p.z) < q.r + 1.9) { this.stopped('pillar'); return; }
      if (Math.random() < dt * 20) spawn(v3b.set(p.x, p.y + 0.2, p.z), { x: -this.vel.x * 0.1, y: 1.5, z: -this.vel.z * 0.1 }, { color: 0xa89878, life: 0.5, size: 0.35 });
      if ((this.phT -= dt) <= 0) { this.phase = 'watch'; this.phT = 2.2; this.ball.visible = false; this.walk.visible = true; } }
    else if (this.phase === 'dazed') { if ((this.daze -= dt) <= 0) { this.phase = 'watch'; this.phT = 2.5; this.ringOut(p.clone(), 0xd8a070, 9); sfx('clang'); } }
    this.flip += ((this.phase === 'dazed' ? 1 : 0) - this.flip) * Math.min(1, dt * 8); this.walk.rotation.z = this.flip * Math.PI; this.walk.position.y = this.flip * 1.9;
    this.bellyM.emissive.setHex(this.hitT > 0 ? 0xffd27a : this.open ? 0x5a4a20 : 0); this.glow.scale.setScalar(this.open ? 5 : 0.01);
    this.obj.position.copy(p); if (this.phase === 'roll') this.touch(2.3, 3.6); else if (this.phase !== 'dazed') this.touch(2.0, 2.4);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else this.clang(pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos); else { this.clang(pos); this.G.roll?.mud(this.pos.x + this.vel.x * 0.15, this.pos.z + this.vel.z * 0.15); } return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.hurt(1, this.hitSphere().clone()); }
  pound(p) { if (this.awake && this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.6) this.hurt(2, this.hitSphere().clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.2; }
  targets(consider) { if (!this.awake) return; if (this.open) consider(this.hitSphere().clone(), 0.5); else if (this.phase === 'roll' && this.G.spells.kind === 'terra') consider(this.pos.clone().addScaledVector(this.vel, 0.45), 0.5); else if (this.phase === 'roll') consider(this.hitSphere().clone(), 0.3); }
}

// ---------- Ringwold: the Ringhorn ----------
// A stag of grey stone whose antlers grow into a ring. It always turns to face you, and the ring of its antlers turns
// every blow from the front. Hit its back: send a spell (ember, water or a gust) in at one of the eye rings round its
// home, and it comes out of the twin on the far side, behind it; or slip behind it while it gets its breath after a charge.
class Ringhorn extends Guardian {
  constructor(G) {
    super(G, 'ring', 'the Ringhorn', 'ring', 6, 2); this.heartKey = 'heart23'; this.intro = 'Its antlers turn every blow from the front';
    this.hint = 'Blows from the front glance off its antlers. Send a spell in at one of the eye rings round its home: it comes out of the twin, behind the Ringhorn. Or get behind it while it rests after a charge.';
    this.home = P('ring', -20, -18); this.pos.copy(this.home); this.yaw = 0; this.phase = 'watch'; this.phT = 3; this.shotT = 1.5; this.vel = new THREE.Vector3(); this.head = 0;
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x9a96b0, flatShading: true })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a586a, flatShading: true }));
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const g = this.obj; add(g, new THREE.SphereGeometry(1.25, 12, 9), stone, 0, 2.3, 0).scale.set(0.95, 0.8, 1.7);
    for (const x of [-0.65, 0.65]) for (const z of [-1.2, 1.1]) add(g, new THREE.CylinderGeometry(0.24, 0.17, 2.0, 6), dark, x, 1.0, z);
    add(g, new THREE.ConeGeometry(0.25, 0.7, 5), stone, 0, 2.6, -2.15).rotation.x = -2.2;
    const nk = this.neck = new THREE.Group(); nk.position.set(0, 2.8, 1.5); g.add(nk);
    add(nk, new THREE.CylinderGeometry(0.38, 0.5, 1.6, 7), stone, 0, 0.6, 0.2).rotation.x = 0.5;
    add(nk, new THREE.BoxGeometry(0.62, 0.6, 1.2), stone, 0, 1.35, 0.75); add(nk, new THREE.BoxGeometry(0.4, 0.3, 0.4), dark, 0, 1.2, 1.4);
    for (const e of [-1, 1]) add(nk, new THREE.SphereGeometry(0.09, 6, 5), new THREE.MeshBasicMaterial({ color: 0xd8c8ff }), e * 0.31, 1.45, 1.05);
    const ant = new THREE.Mesh(new THREE.TorusGeometry(1.45, 0.15, 6, 26), dark); ant.position.set(0, 3.0, 0.5); nk.add(ant);
    for (let k = 0; k < 7; k++) { const a = Math.PI * (0.15 + k / 6 * 0.7), t = add(nk, new THREE.ConeGeometry(0.08, 0.6, 4), dark, Math.cos(a) * 1.55, 3.0 + Math.sin(a) * 1.55, 0.5); t.rotation.z = a - Math.PI / 2; }
    this.film = new THREE.Mesh(new THREE.CircleGeometry(1.35, 24), new THREE.MeshBasicMaterial({ color: 0xb8a8ff, transparent: true, opacity: 0.35, depthWrite: false, side: THREE.DoubleSide })); this.film.position.set(0, 3.0, 0.5); nk.add(this.film);
    this.backM = new THREE.MeshBasicMaterial({ color: 0x3a3450 }); add(g, new THREE.CircleGeometry(0.55, 12), this.backM, 0, 3.05, -0.9).rotation.x = -Math.PI / 2 + 0.3; // the weak spot: a rune on its back
    this.glow = glowSprite(0xb8a8ff, 0.01, 0.6); this.glow.position.set(0, 3.2, -0.9); g.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.yaw = 0; this.phase = 'watch'; this.phT = 3; this.vel.set(0, 0, 0); this.head = 0; this.obj.position.copy(this.pos); this.obj.rotation.y = 0; this.neck.rotation.x = 0.35; this.obj.visible = !this.dead; }
  facing() { return v3b.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 2.4, this.pos.z); }
  backPoint() { const f = this.facing(); return new THREE.Vector3(this.pos.x - f.x * 1.7, this.pos.y + 2.4, this.pos.z - f.z * 1.7); }
  behind(p) { const dx = p.x - this.pos.x, dz = p.z - this.pos.z, d = Math.hypot(dx, dz) || 1; return (dx * Math.sin(this.yaw) + dz * Math.cos(this.yaw)) / d < -0.25; }
  close() { if (this.phase === 'recover') this.phT = Math.min(this.phT, 0.5); }
  blow(p, n = 1) { if (this.behind(p)) this.hurt(n, p.clone()); else { this.clang(p.clone()); this.film.material.opacity = 0.95; } } // the antler ring flares
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos;
    const toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1, want = Math.atan2(toP.x, toP.z);
    const turn = (rate) => { let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-rate * dt, Math.min(rate * dt, d)); };
    const walk = (to, sp) => { const dx = to.x - p.x, dz = to.z - p.z, d = Math.hypot(dx, dz); if (d < 0.5) return; const nx = p.x + dx / d * sp * dt, nz = p.z + dz / d * sp * dt, gy = groundAt(nx, nz, p.y + 2); if (gy > p.y - 2) { p.x = nx; p.z = nz; p.y = gy; } };
    const away = Math.hypot(p.x - this.home.x, p.z - this.home.z);
    if (this.phase === 'watch') { if (away > 2) { walk(this.home, 4.5); this.yaw += Math.atan2(Math.sin(Math.atan2(this.home.x - p.x, this.home.z - p.z) - this.yaw), Math.cos(Math.atan2(this.home.x - p.x, this.home.z - p.z) - this.yaw)) * Math.min(1, dt * 5); } else turn(2.4); this.head += (0 - this.head) * Math.min(1, dt * 4); // back home first, then it watches you
      if ((this.shotT -= dt) <= 0) { this.shotT = 1.7; const f = this.facing(); this.shoot(new THREE.Vector3(p.x + f.x * 2.2, p.y + 5.8, p.z + f.z * 2.2), new THREE.Vector3(pl.pos.x, pl.pos.y + 1, pl.pos.z), 12, 0xb8a8ff, 0.25); }
      if ((this.phT -= dt) <= 0 && away < 2.5) { this.phase = 'lower'; this.phT = 0.7; sfx('horn'); } }
    else if (this.phase === 'lower') { turn(3); this.head = Math.min(1, this.head + dt * 2); if ((this.phT -= dt) <= 0) { this.phase = 'charge'; this.phT = 1.1; this.vel.set(toP.x / dP * 15, 0, toP.z / dP * 15); sfx('thud'); G.shake(0.3); } }
    else if (this.phase === 'charge') { const nx = p.x + this.vel.x * dt, nz = p.z + this.vel.z * dt, gy = groundAt(nx, nz, p.y + 2);
      if (gy < p.y - 2.5 || Math.hypot(nx - this.home.x, nz - this.home.z) > 12) this.phT = 0; else { p.x = nx; p.z = nz; p.y = gy; } // it never leaves the ring of eyes
      if (Math.random() < dt * 25) spawn(v3b.set(p.x, p.y + 0.2, p.z), { x: -this.vel.x * 0.1, y: 1.5, z: -this.vel.z * 0.1 }, { color: 0xa89cc0, life: 0.5, size: 0.4 });
      if ((this.phT -= dt) <= 0) { this.phase = 'recover'; this.phT = 2.8; this.took = 0; this.ringOut(p.clone(), 0xb8a8ff, 9); sfx('clang'); G.hintOnce('ring-guard-back', 'It is out of breath. Quick, get behind it!', 6); } }
    else if (this.phase === 'recover') { turn(0.45); walk(this.home, 1.5); this.head += (0.2 - this.head) * Math.min(1, dt * 3); if ((this.phT -= dt) <= 0) { this.phase = 'watch'; this.phT = 3.2; this.took = 0; } }
    this.neck.rotation.x = 0.1 + this.head * 0.75; this.obj.position.copy(p); this.obj.rotation.y = this.yaw;
    this.backM.color.setHex(this.hitT > 0 ? 0xffd27a : this.took < this.cap ? 0x8a78c8 : 0x3a3450); this.glow.scale.setScalar(this.took < this.cap ? 2.4 + Math.sin(this.t * 5) * 0.4 : 0.01);
    this.film.material.opacity += (0.35 - this.film.material.opacity) * Math.min(1, dt * 4);
    this.touch(this.phase === 'charge' ? 2.5 : 2.1, 4.5);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.blow(pos); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.blow(pos); return true; }
  gust(pl, f) { if (!this.awake) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) this.blow(pl.pos); }
  windHit(B) { this.blow(B.c); }
  pound(p) { if (this.awake && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.8) this.blow(p, 2); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.0; }
  targets(consider) { if (!this.awake) return; if (this.behind(this.G.player.pos)) consider(this.backPoint(), 0.5); }
}

// ---------- Yearwood: the Frostbark ----------
// An old oak that keeps the wood in winter: it turns the year to winter when it wakes. Its frost bark turns every blow in any
// season but summer; bring summer (ember at a season stone: its glade has one) and fire burns it, until it roars the winter
// back. Spring rain heals it.
class Frostbark extends Guardian {
  constructor(G) {
    super(G, 'year', 'the Frostbark', 'year', 9, 3); this.heartKey = 'heart24'; this.intro = 'It keeps the wood in winter';
    this.hint = 'Frost bark turns every blow. Bring summer: ember at the season stone in its glade, then burn it before it roars the winter back.';
    this.home = P('year', 18, 16); this.pos.copy(this.home); this.yaw = 0; this.shotT = 2; this.ringT = 5; this.sumT = 0; this.healT = 0;
    const bark = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a4030, flatShading: true })); this.leafM = leafMat({ color: 0xe8f0f8 });
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.CylinderGeometry(1.0, 1.5, 5.2, 8), bark, 0, 2.6, 0);
    for (const e of [-1, 1]) add(b, new THREE.CylinderGeometry(0.4, 0.6, 1.6, 6), bark, e * 0.9, 0.5, 0).rotation.z = e * 0.4; // roots for feet
    this.arms = [-1, 1].map((e) => { const piv = new THREE.Group(); piv.position.set(e * 1.1, 4.0, 0); b.add(piv); add(piv, new THREE.CylinderGeometry(0.22, 0.38, 3.0, 6), bark, e * 1.2, 0.6, 0).rotation.z = -e * 1.0;
      for (let k = 0; k < 2; k++) add(piv, new THREE.CylinderGeometry(0.08, 0.14, 1.0, 5), bark, e * (2.2 + k * 0.3), 1.4 + k * 0.4, (k - 0.5) * 0.6).rotation.z = -e * 0.4; return piv; });
    this.crown = new THREE.Group(); this.crown.position.y = 6.2; b.add(this.crown); for (let k = 0; k < 6; k++) { const a = k / 6 * 6.283; add(this.crown, clump(240, 0.17), this.leafM, Math.cos(a) * 1.6, (k % 3) * 0.4, Math.sin(a) * 1.6).scale.setScalar(1.7 + (k % 2) * 0.4); }
    add(this.crown, clump(240, 0.17), this.leafM, 0, 0.9, 0).scale.setScalar(2.1);
    for (const e of [-1, 1]) add(b, new THREE.SphereGeometry(0.16, 6, 5), new THREE.MeshBasicMaterial({ color: 0x9ae0ff }), e * 0.42, 4.3, 1.15);
    this.eyeG = glowSprite(0x9ae0ff, 0.01, 0.6); this.eyeG.position.set(0, 4.3, 1.3); b.add(this.eyeG);
    this.frost = add(b, new THREE.CylinderGeometry(1.35, 1.8, 5.6, 8), new THREE.MeshLambertMaterial({ color: 0xcfeeff, transparent: true, opacity: 0.45, depthWrite: false }), 0, 2.8, 0); // its frost bark
    this.sleepPose();
  }
  get armored() { return this.G.state.year?.season !== 'summer'; }
  sleepPose() { this.pos.copy(this.home); this.yaw = 0; this.sumT = 0; this.obj.position.copy(this.pos); this.obj.rotation.y = 0; this.obj.visible = !this.dead; }
  wake() { super.wake(); this.G.year?.setSeason('winter', { pos: this.pos.clone() }); }
  roar() { const G = this.G; this.sumT = 0; this.took = 0; sfx('horn'); G.shake(0.5); this.ringOut(this.pos.clone(), 0xbfe4ff, 9); G.year?.setSeason('winter', { pos: this.pos.clone() }); G.ui.hint('It roars the winter back.', 3); }
  close() { this.sumT = Math.max(this.sumT, 8.2); } // burnt enough for one summer: it roars soon
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3.2, this.pos.z); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, sea = G.state.year?.season;
    const toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1; let d = Math.atan2(toP.x, toP.z) - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-2 * dt, Math.min(2 * dt, d));
    const sp = sea === 'summer' ? 0.8 : 1.8;
    if (dP > 4) { const nx = p.x + toP.x / dP * sp * dt, nz = p.z + toP.z / dP * sp * dt, gy = groundAt(nx, nz, p.y + 2); if (gy > p.y - 2 && Math.hypot(nx - this.home.x, nz - this.home.z) < 10) { p.x = nx; p.z = nz; p.y = gy; } }
    if (sea === 'summer') { this.sumT += dt; if (this.sumT > 9) this.roar(); else G.hintOnce('year-guard-thaw', 'Its bark is thawing. Burn it!', 5); }
    else { this.sumT = 0;
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.2; const f = v3b.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); this.shoot(new THREE.Vector3(p.x + f.x * 1.6, p.y + 5, p.z + f.z * 1.6), new THREE.Vector3(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 0.8, pl.pos.z + pl.vel.z * 0.4), 13, 0xbfe4ff, 0.5); }
      if ((this.ringT -= dt) <= 0) { this.ringT = dP < 9 ? 4 : 6.5; this.ringOut(p.clone(), 0x8ac0e0, 8); }
      if (sea === 'spring' && this.hp < this.maxHp && (this.healT -= dt) <= 0) { this.healT = 2.5; this.hp += 1; burst(this.hitSphere().clone(), { n: 16, color: 0x8ae070, speed: 4, life: 0.6, size: 0.4, up: 2 }); G.hintOnce('year-guard-heal', 'Spring rain heals it. Not spring!', 5); } }
    this.frost.visible = this.armored; this.leafM.color.setHex({ spring: 0x9ae070, summer: 0x4a9a3a, autumn: 0xe07a2a, winter: 0xe8f0f8 }[sea] || 0xe8f0f8);
    this.arms.forEach((a, i) => a.rotation.x = Math.sin(this.t * 2 + i * 3) * 0.3); this.body.rotation.z = Math.sin(this.t * 1.3) * 0.05;
    this.eyeG.scale.setScalar(this.hitT > 0 ? 3 : 1.5); this.obj.position.copy(p); this.obj.rotation.y = this.yaw;
    this.touch(1.9, 6);
  }
  blow(pos, n) { if (this.armored) this.clang(pos.clone()); else this.hurt(n, pos.clone()); }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.blow(pos, 2); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; this.clang(pos.clone()); return true; }
  pound(p) { if (this.awake && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.8) this.blow(p, 1); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.0; }
  targets(consider, wantFire) { if (!this.awake) return; if (!this.armored && (wantFire || this.G.spells.kind === 'ember')) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Tinderfell: the Haywarden, a straw giant kept soaked by its trough ----------
// Wet straw will not burn: ember only hisses. Gusts dry it a third at a time, or a running grass fire dries and lights it at
// once. Alight, it burns a heart away every 1.4 s, any blow hurts it and it sets the grass under it alight while it runs
// for its trough; there (or once it has taken three) it douses itself and is soaked again. Water on it puts it out.
class Haywarden extends Guardian {
  constructor(G) {
    super(G, 'tind', 'the Haywarden', 'tind', 9, 3); this.heartKey = 'heart25'; this.intro = 'It keeps the heath from burning';
    this.hint = 'Soaked straw will not burn. Dry it first: gust it, or drive a grass fire into it. Then set it alight.';
    this.home = P('tind', -20, 22); this.pos.copy(this.home); this.yaw = 0; this.shotT = 2.5; this.ringT = 6; this.wetK = 1; this.burnT = 0; this.tickT = 0; this.dryT = 0;
    this.trough = P('tind', -26, 27); this.trough.y = groundAt(this.trough.x, this.trough.z, this.trough.y + 6);
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })); this.strawM = L(0x5a5030); this.sackM = L(0x8a7a5a); const wood = L(0x6a4a30), hat = L(0x4a3a2a);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.CylinderGeometry(0.25, 0.3, 6.2, 6), wood, 0, 3.1, 0); // the pole it hangs on
    add(b, new THREE.ConeGeometry(1.7, 3.6, 9), this.strawM, 0, 2.2, 0).rotation.x = Math.PI; // a straw skirt
    add(b, new THREE.CylinderGeometry(1.0, 1.3, 2.2, 9), this.sackM, 0, 4.3, 0); // the coat
    add(b, new THREE.SphereGeometry(0.95, 10, 8), this.sackM, 0, 6.1, 0); // the sack head
    add(b, new THREE.CylinderGeometry(1.8, 1.8, 0.12, 14), hat, 0, 6.8, 0); add(b, new THREE.ConeGeometry(0.9, 1.4, 10), hat, 0, 7.5, 0);
    this.arms = add(b, new THREE.CylinderGeometry(0.16, 0.16, 5.4, 5), wood, 0, 5.0, 0); this.arms.rotation.z = Math.PI / 2;
    for (const e of [-1, 1]) { const t = add(b, new THREE.ConeGeometry(0.5, 1.4, 6), this.strawM, e * 2.9, 5.0, 0); t.rotation.z = e * Math.PI / 2; }
    for (const e of [-1, 1]) add(b, new THREE.SphereGeometry(0.15, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffa040 }), e * 0.36, 6.2, 0.86);
    this.glow = glowSprite(0xff7a20, 0.01, 0.9); this.glow.position.y = 4; b.add(this.glow);
    // its trough
    const tr = this.troughM = lvl(new THREE.Group(), 'tind'); tr.position.copy(this.trough); G.scene.add(tr); add(tr, new THREE.BoxGeometry(3.4, 0.9, 1.6), wood, 0, 0.45, 0);
    const wm = new THREE.Mesh(new THREE.PlaneGeometry(3.0, 1.2), patchLit(new THREE.MeshLambertMaterial({ color: 0x4a8ab8 }))); wm.rotation.x = -Math.PI / 2; wm.position.y = 0.82; tr.add(wm);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.yaw = 0; this.wetK = 1; this.burnT = 0; this.obj.position.copy(this.pos); this.obj.rotation.y = 0; this.obj.visible = !this.dead; this.paint(); }
  paint() { const k = this.burnT > 0 ? 0 : this.wetK; this.strawM.color.setHex(0xe0c060).lerp(v3c.setHex(0x5a5030), k); this.glow.scale.setScalar(this.burnT > 0 ? 7 : 0.01); }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3.8, this.pos.z); }
  ignite() { const G = this.G; if (this.burnT > 0) return; this.wetK = 0; this.burnT = 7; this.tickT = 0.4; this.took = 0; sfx('brazier'); burst(this.hitSphere().clone(), { n: 50, color: 0xff8a30, speed: 8, life: 0.8, size: 0.6, up: 3 }); G.ui.hint('It is alight! Anything hurts it now.', 3); }
  douse(by) { const G = this.G; this.burnT = 0; this.wetK = 1; this.took = 0; this.soakT = 3; sfx('splash'); burst(this.hitSphere().clone(), { n: 40, color: 0xc8d8e8, speed: 6, life: 0.8, size: 0.6, up: 3 }); if (by === 'trough') G.ui.hint('It soaks itself in its trough. Dry it again.', 3); }
  close() { this.burnT = Math.min(this.burnT, 0.05); }
  update(dt) {
    if (!this.tick(dt)) return; const G = this.G, pl = G.player, p = this.pos, T = G.tind;
    const toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1;
    if (this.burnT > 0) { this.burnT -= dt; // alight: it runs for the trough, setting the grass alight as it goes
      const tt = v3b.set(this.trough.x - p.x, 0, this.trough.z - p.z), dT = tt.length() || 1; this.yaw += Math.atan2(Math.sin(Math.atan2(tt.x, tt.z) - this.yaw), Math.cos(Math.atan2(tt.x, tt.z) - this.yaw)) * Math.min(1, dt * 4);
      if (dT > 1.8) { p.x += tt.x / dT * 3.2 * dt; p.z += tt.z / dT * 3.2 * dt; p.y = groundAt(p.x, p.z, p.y + 2); }
      if ((this.tickT -= dt) <= 0) { this.tickT = 1.4; this.hurt(1, this.hitSphere().clone()); }
      T?.igniteAt(p, 2.4); if (Math.random() < dt * 40) spawn(v3.set(p.x + (Math.random() - 0.5) * 2, p.y + 2 + Math.random() * 4, p.z + (Math.random() - 0.5) * 2), { x: 0, y: 4, z: 0 }, { color: Math.random() < 0.5 ? 0xffb040 : 0xff6020, life: 0.6, size: 0.6 });
      if (!this.dead && (dT < 1.9 || this.burnT <= 0)) this.douse('trough'); }
    else { let d = Math.atan2(toP.x, toP.z) - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-2 * dt, Math.min(2 * dt, d));
      if (dP > 4.5) { const nx = p.x + toP.x / dP * 1.6 * dt, nz = p.z + toP.z / dP * 1.6 * dt, gy = groundAt(nx, nz, p.y + 2); if (gy > p.y - 2 && Math.hypot(nx - this.home.x, nz - this.home.z) < 12) { p.x = nx; p.z = nz; p.y = gy; } }
      if ((this.soakT = (this.soakT || 0) - dt) <= 0 && T?.burningAt(p, 2.2)) { G.hintOnce('tind-guard-fire', 'The grass fire dries it and lights it at once!', 4); this.ignite(); }
      else {
        if ((this.shotT -= dt) <= 0) { this.shotT = 2.4; const f = v3b.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); this.shoot(new THREE.Vector3(p.x + f.x * 2, p.y + 5, p.z + f.z * 2), new THREE.Vector3(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 0.8, pl.pos.z + pl.vel.z * 0.4), 15, 0x6a5030, 0.35); }
        if ((this.ringT -= dt) <= 0) { this.ringT = dP < 9 ? 4.5 : 7; this.ringOut(p.clone(), 0x8a7040, 8); }
        if (this.wetK < 1 && (this.dryT -= dt) <= 0 && this.wetK > 0) this.wetK = Math.min(1, this.wetK + dt * 0.04); } // it slowly drinks the damp back up
      if (Math.random() < dt * 8 * this.wetK) spawn(v3.set(p.x + (Math.random() - 0.5) * 2.4, p.y + 3 + Math.random() * 2, p.z + (Math.random() - 0.5) * 2.4), { x: 0, y: -3, z: 0 }, { color: 0x9ac0e0, life: 0.5, size: 0.25 }); } // dripping
    this.paint(); this.body.rotation.z = Math.sin(this.t * (this.burnT > 0 ? 9 : 1.5)) * (this.burnT > 0 ? 0.12 : 0.05);
    this.obj.position.copy(p); this.obj.rotation.y = this.yaw; this.touch(1.9, 7);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false;
    if (this.burnT > 0) this.hurt(2, pos.clone()); else if (this.wetK > 0.05) { this.clang(pos.clone()); burst(pos.clone(), { n: 12, color: 0xd8e0e8, speed: 3, life: 0.7, size: 0.6, up: 2 }); this.G.hintOnce('tind-guard-wet', 'It hisses: the straw is soaked through. Dry it first.', 5); } else { this.ignite(); this.hurt(1, pos.clone()); }
    return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.burnT > 0) { this.douse(); this.G.ui.hint('You put it out, and soaked it again.', 3); } else { this.wetK = 1; this.clang(pos.clone()); } return true; }
  gust(pl, f) { if (!this.awake || this.burnT > 0) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz), reach = this.G.state.evo?.gale ? 16 : 12;
    if (d > reach || (d > 3 && (dx * f.x + dz * f.z) / d < 0.5)) return; this.wetK = Math.max(0, this.wetK - 0.34); this.dryT = 4; burst(this.hitSphere().clone(), { n: 24, color: 0xc8d8e8, speed: 6, life: 0.6, size: 0.5 });
    if (this.wetK <= 0.01) { this.wetK = 0; this.G.ui.hint('Dry as tinder. Now fire!', 3); } else this.G.ui.hint('The wind dries its straw a little.', 2); }
  pound(p) { if (this.awake && this.burnT > 0 && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 3.8) this.hurt(1, p); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.0; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; const k = this.G.spells.kind; if ((wantFire || k === 'ember') && (this.wetK <= 0.05 || this.burnT > 0)) consider(this.hitSphere().clone(), 0.5); else if (!wantFire && !wantWater && k === 'gale' && this.wetK > 0.05) consider(this.hitSphere().clone(), 0.5); }
}
const v3c = new THREE.Color();

// ---------- Weirholm: the Millwheel, a waterwheel that woke ----------
// Two channels of its own run from basins either side to stone towers that pour onto its paddles. While water turns it,
// its paddles throw off every blow. Dam both channels (a Terra stone in each mouth) and it stops: then ember hurts it, and a
// ground pound beside it hurts twice as much. Stopped too long (or hit three times), it heaves and breaks both dams. Water
// on it while it is stopped turns it again for a moment.
const MILL_OPEN = 6.5;
// Woolbright, the Gloamhound: a great wolf of gloom that hunts the flock. Its gloom turns every blow. It fears the lumbs'
// light: while lumbs come near it cowers, and with three of them close round it the gloom burns off (dazzled) and anything
// hurts it. Then it howls, and the flock scatters. Water at its feet makes a puddle that brings its lumbs in.
const HOUND_DAZ = 5;
class Gloamhound extends Guardian {
  constructor(G) {
    super(G, 'wool', 'the Gloamhound', 'wool', 9, 3); this.heartKey = 'heart27'; this.intro = 'It hunts the flock in the dark';
    this.hint = 'Its gloom turns every blow. It fears the lumbs\' light: bring three of them close round it (water at its feet draws them).';
    this.home = P('wool', WO.guard.x, WO.guard.z); this.pos.copy(this.home); this.dazT = 0; this.coolT = 0; this.howlT = 0; this.shotT = 2.6; this.yaw = 0; this.step = 0;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })), fur = gloomMat({ color: 0x2a2140, emissive: 0x140e24 }), dark = L(0x1a1622);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const o = this.obj, b = this.body = new THREE.Group(); o.add(b);
    add(b, sootGeo(1.6, [[1.57, 0.55, 0.9, 0.42], [1.57, 0.0, 1.1, 0.42], [4.71, 0.6, 0.9, 0.42], [0.5, 0.85, 0.5, 0.4], [2.6, 0.85, 0.5, 0.4]], 0.95), fur, 0, 2.4, 0).scale.set(1, 0.8, 1.7); /* smoke stands up along its back */ const head = this.head = new THREE.Group(); head.position.set(0, 3.2, 2.6); b.add(head);
    add(head, new THREE.IcosahedronGeometry(0.95, 1), fur, 0, 0, 0).scale.set(1, 0.9, 1.1); add(head, new THREE.BoxGeometry(0.7, 0.55, 1.2), fur, 0, -0.25, 0.9);
    for (const e of [-1, 1]) { add(head, new THREE.ConeGeometry(0.28, 0.8, 4), fur, e * 0.5, 0.85, -0.1).rotation.z = -e * 0.25; }
    this.eyes = [-1, 1].map((e) => add(head, sulkEye(0.22, e), new THREE.MeshBasicMaterial({ color: 0xb08aff }), e * 0.38, 0.2, 0.86));
    this.legs = []; for (const [x, z] of [[-0.8, 1.4], [0.8, 1.4], [-0.8, -1.4], [0.8, -1.4]]) { const g = new THREE.Group(); g.position.set(x, 2.0, z); b.add(g); add(g, new THREE.CylinderGeometry(0.22, 0.16, 2.0, 5), dark, 0, -1.0, 0); this.legs.push(g); }
    this.tail = add(b, new THREE.ConeGeometry(0.35, 2.2, 5), fur, 0, 2.6, -2.8); this.tail.rotation.x = -2.2;
    this.shroud = glowSprite(0x3a2a5a, 9, 0.55); this.shroud.position.y = 2.6; this.shroud.material.blending = THREE.NormalBlending; o.add(this.shroud);
    this.sleepPose();
  }
  get dazzled() { return this.awake && this.dazT > 0; }
  lumbsNear(r) { const W = this.G.wool; if (!W) return 0; let n = 0; for (const l of W.lumbs) if (!l.float && Math.hypot(l.pos.x - this.pos.x, l.pos.z - this.pos.z) < r && Math.abs(l.pos.y - this.pos.y) < 3) n++; return n; }
  scares(p) { return this.awake && this.howlT > 0 && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 12; } // the lumbs run from its howl
  sleepPose() { this.pos.copy(this.home); this.dazT = 0; this.coolT = 0; this.howlT = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; if (this.body) { this.body.rotation.x = 0; this.body.position.y = -1.0; this.shroud.visible = true; } }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 2.6, this.pos.z); }
  close() { this.howl(); }
  howl() { const G = this.G; this.dazT = 0; this.took = 0; this.coolT = 3; this.howlT = 0.8; G.wool?.scare(this.pos, 12, 1.2); /* a short bolt: a puddle nearby calls them back */ this.ringOut(this.pos.clone(), 0x8a6aff, 9); sfx('thunder'); G.shake(0.5); rumble(0.8, 0.5, 400);
    G.ui.hint('It howls, and the flock scatters. Bring them back.', 3); }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { if (this.body) this.body.position.y = -1.0; return; }
    const G = this.G, pl = G.player, p = this.pos; this.coolT -= dt; this.howlT -= dt; this.body.position.y += (0 - this.body.position.y) * Math.min(1, dt * 4);
    const near = this.lumbsNear(5), fear = this.lumbsNear(10) > 0;
    if (this.dazT <= 0 && this.coolT <= 0 && near >= 3) { this.dazT = HOUND_DAZ; this.took = 0; sfx('chime'); burst(this.hitSphere().clone(), { n: 50, color: 0xfff0c0, speed: 8, life: 0.9, size: 0.6 }); G.hintOnce('wool-guard-open', 'The lumbs\' light burns its gloom away! Hit it now.', 5); }
    if (this.dazT > 0) { this.dazT -= dt; if (this.dazT <= 0) this.howl(); }
    this.shroud.visible = this.dazT <= 0; for (const m of this.eyes) m.material.color.setHex(this.dazT > 0 ? 0xffe08a : 0xb08aff);
    // it cowers while lumbs are near or it is dazzled; otherwise it hunts you
    const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1, hx = this.home.x - p.x, hz = this.home.z - p.z, hd = Math.hypot(hx, hz);
    let vx = 0, vz = 0; if (this.dazT <= 0 && !fear) { if (d < 18 && hd < 14) { vx = dx / d * 4.6; vz = dz / d * 4.6; } else if (hd > 1) { vx = hx / hd * 3; vz = hz / hd * 3; } }
    if (d < 3.2) { vx = vz = 0; } p.x += vx * dt; p.z += vz * dt; const gy = groundAt(p.x, p.z, p.y + 3); if (gy > -Infinity) p.y = gy;
    const want = Math.atan2(vx || dx, vz || dz); this.yaw += Math.atan2(Math.sin(want - this.yaw), Math.cos(want - this.yaw)) * Math.min(1, dt * 5); this.obj.rotation.y = this.yaw;
    this.step += dt * Math.hypot(vx, vz) * 1.6; this.legs.forEach((g, i) => { g.rotation.x = Math.sin(this.step + (i % 2) * Math.PI) * 0.5; }); this.body.rotation.x = this.dazT > 0 || fear ? -0.18 : 0; this.head.position.y = this.dazT > 0 || fear ? 2.6 : 3.2;
    this.obj.position.copy(p);
    if (this.dazT <= 0 && !fear && d > 6 && (this.shotT -= dt) <= 0) { this.shotT = 2.8; this.shoot(new THREE.Vector3(p.x, p.y + 3.4, p.z), new THREE.Vector3(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 0.8, pl.pos.z + pl.vel.z * 0.4), 15, 0x8a6aff, 0.3); }
    if (this.dazT <= 0) this.touch(2.8, 4);
    if (Math.random() < dt * 8 && this.dazT <= 0) spawn(v3.set(p.x + (Math.random() - 0.5) * 3, p.y + 1 + Math.random() * 3, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 1, z: 0 }, { color: 0x4a3a6a, life: 0.8, size: 0.7 });
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.dazT > 0) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt() { return false; } // a splash goes on to the ground: a puddle at its feet
  pound(q) { if (this.dazT > 0 && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.4; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; const k = this.G.spells.kind;
    if ((wantFire || k === 'ember') && this.dazT > 0) consider(this.hitSphere().clone(), 0.5);
    if ((wantWater || k === 'tide') && this.dazT <= 0) { const pl = this.G.player.pos, f = v3b.set(this.pos.x, this.pos.y + 0.3, this.pos.z); if (Math.hypot(f.x - pl.x, f.z - pl.z) < 14) consider(f.clone().add(v3.set(pl.x - f.x, 0, pl.z - f.z).normalize().multiplyScalar(2.4)), 0.4); } }
}
class Millwheel extends Guardian {
  constructor(G) {
    super(G, 'weir', 'the Millwheel', 'weir', 9, 3); this.heartKey = 'heart26'; this.intro = 'It turns the water of the whole hill';
    this.hint = 'Its paddles throw off every blow while the water turns it. Dam both of its channels with Terra.';
    this.home = P('weir', WF.guard.x, WF.guard.z); this.pos.copy(this.home); this.spin = 1; this.openT = 0; this.kick = 0; this.shotT = 2.4; this.ringT = 6; this.ang = 0;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })), wood = L(0x6a4a2a), stone = L(0x8a8e88), moss = L(0x4a7a3a), water = new THREE.MeshLambertMaterial({ color: 0x5aa8e8, emissive: 0x123a5a, transparent: true, opacity: 0.85, side: THREE.DoubleSide });
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const o = this.obj; this.wheel = new THREE.Group(); this.wheel.position.y = 4.6; o.add(this.wheel);
    for (const zz of [-0.9, 0.9]) add(this.wheel, new THREE.TorusGeometry(3.4, 0.22, 6, 24), wood, 0, 0, zz);
    for (let k = 0; k < 12; k++) { const a = k / 12 * Math.PI * 2, pad = add(this.wheel, new THREE.BoxGeometry(1.3, 0.16, 2.0), wood, Math.cos(a) * 3.5, Math.sin(a) * 3.5, 0); pad.rotation.z = a;
      if (k % 2 === 0) { const sp = add(this.wheel, new THREE.BoxGeometry(3.4, 0.18, 0.18), wood, Math.cos(a) * 1.7, Math.sin(a) * 1.7, 0); sp.rotation.z = a; } }
    add(this.wheel, new THREE.CylinderGeometry(0.9, 0.9, 2.2, 10), moss, 0, 0, 0).rotation.x = Math.PI / 2;
    this.eyes = []; for (const zz of [-1.12, 1.12]) for (const e of [-1, 1]) { const m = add(o, new THREE.SphereGeometry(0.2, 8, 6), new THREE.MeshBasicMaterial({ color: 0x9ae8ff }), e * 0.38, 4.85, zz); this.eyes.push(m); }
    for (const zz of [-1.5, 1.5]) { add(o, new THREE.BoxGeometry(0.5, 4.8, 0.5), stone, 0, 2.4, zz); add(o, new THREE.BoxGeometry(2.6, 0.5, 0.6), stone, 0, 0.25, zz); }
    // its two channels: a basin, a trough, a tower with a spout over the paddles
    this.chans = [-1, 1].map((e) => { const loc = (x, y = 0) => this.home.clone().add(v3.set(x * e, 0, 0)).setY(groundAt(this.home.x + x * e, this.home.z, this.home.y + 6) + y);
      const basin = loc(11.5), dam = loc(8.6), tower = loc(4.2), g = lvl(new THREE.Group(), 'weir'); G.scene.add(g);
      const b = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.7, 0.8, 12), stone); b.position.copy(basin).setY(basin.y + 0.4); g.add(b); const bw = new THREE.Mesh(new THREE.CircleGeometry(1.3, 12), water); bw.rotation.x = -Math.PI / 2; bw.position.copy(basin).setY(basin.y + 0.75); g.add(bw);
      const len = basin.distanceTo(tower), mid = basin.clone().lerp(tower, 0.5); const tr = new THREE.Mesh(new THREE.BoxGeometry(len, 0.5, 1.9), stone); tr.position.copy(mid).setY(mid.y + 0.05); g.add(tr);
      const wm = new THREE.Mesh(new THREE.BoxGeometry(len, 0.14, 1.3), water); wm.position.copy(mid).setY(mid.y + 0.34); g.add(wm);
      const tw = new THREE.Mesh(new THREE.BoxGeometry(1.6, 9, 1.6), stone); tw.position.copy(tower).setY(tower.y + 4.5); g.add(tw); colliders.push({ x: tower.x, z: tower.z, r: 1.1, top: tower.y + 9 });
      const spout = new THREE.Mesh(new THREE.BoxGeometry(2.6, 0.35, 1.1), stone); spout.position.copy(tower).add(v3.set(-e * 1.6, 8.7, 0)); g.add(spout);
      const fall = new THREE.Mesh(new THREE.PlaneGeometry(1.0, 1.2), water); fall.position.copy(tower).add(v3.set(-e * 2.8, 8.0, 0)); fall.rotation.y = Math.PI / 2; g.add(fall);
      return { e, basin, dam, tower, water: wm, fall, flow: 1 }; });
    for (const z of [-1.5, 1.5]) colliders.push({ x: this.home.x, z: this.home.z + z, r: 0.5, top: this.home.y + 4.8 });
    this.sleepPose();
  }
  dammed(c) { const ps = this.G.spells?.pillars || []; return ps.find((p) => p.life > 0 && Math.hypot(p.x - c.dam.x, p.z - c.dam.z) < p.r + 0.5 && Math.abs(p.base - c.dam.y) < 3) || null; }
  get open() { return this.awake && this.spin < 0.15; }
  sleepPose() { this.pos.copy(this.home); this.spin = 1; this.openT = 0; this.kick = 0; this.obj.position.copy(this.pos); this.obj.visible = !this.dead; for (const c of this.chans || []) { c.water.visible = c.fall.visible = !this.dead; } }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 4.6, this.pos.z); }
  close() { this.heave(); }
  heave() { const G = this.G; for (const c of this.chans) { const p = this.dammed(c); if (p) p.life = 0.05; } this.openT = 0; this.took = 0; this.kick = 1.2; this.ringOut(this.pos.clone(), 0x6ab8e8, 9); sfx('thud'); G.shake(0.6); rumble(0.9, 0.6, 400);
    G.ui.hint('It heaves, and the dams crumble. The water turns it again.', 3); }
  update(dt) {
    if (this.dead) { this.obj.visible = false; for (const c of this.chans) c.water.visible = c.fall.visible = false; }
    const G = this.G, here = G.level === 'weir';
    if (here && this.chans) { let n = 0; for (const c of this.chans) { c.flow = this.dammed(c) ? 0 : 1; n += c.flow; c.water.visible = c.flow > 0 && !this.dead; c.fall.visible = c.water.visible; c.fall.scale.y = 1 + Math.sin(G.time * 13 + c.e) * 0.05; }
      this.kick = Math.max(0, this.kick - dt); const want = Math.max(n / 2, this.kick > 0 ? 1 : 0); this.spin += Math.max(-dt * 1.2, Math.min(dt * 2, want - this.spin)); this.ang += this.spin * dt * 2.2; this.wheel.rotation.z = this.ang; }
    if (!this.tick(dt)) return; const pl = G.player, p = this.pos, d = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z);
    const open = this.spin < 0.15; for (const m of this.eyes) m.material.color.setHex(open ? 0xffd27a : 0x9ae8ff);
    if (open) { this.openT += dt; G.hintOnce('weir-guard-open', 'It has stopped! Ember now, or a ground pound beside it.', 5); if (this.openT > MILL_OPEN) this.heave(); }
    else { this.openT = 0;
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.3; this.shoot(new THREE.Vector3(p.x, p.y + 8.2, p.z), new THREE.Vector3(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 0.8, pl.pos.z + pl.vel.z * 0.4), 15, 0x5ab0f0, 0.4); }
      if ((this.ringT -= dt) <= 0) { this.ringT = d < 10 ? 4.5 : 7; this.ringOut(p.clone(), 0x6ab8e8, 8); }
      for (const c of this.chans) if (c.flow && Math.random() < dt * 14) spawn(v3.copy(p).add(v3b.set(-c.e * 1.4, 7.6, (Math.random() - 0.5) * 1.4)), { x: -c.e * 2 + (Math.random() - 0.5) * 3, y: 1 + Math.random() * 2, z: (Math.random() - 0.5) * 3 }, { color: 0xd8eeff, life: 0.6, size: 0.35 }); }
    this.touch(3.0, 8.4);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.6 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.6 + r) return false; if (this.open) { this.kick = 2.5; this.G.ui.hint('Water turns it again! Not water.', 3); } return true; }
  pound(p) { if (this.open && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 5.2) this.hurt(2, p.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 3.2; }
  targets(consider, wantFire) { if (!this.awake) return; const k = this.G.spells.kind, pl = this.G.player.pos;
    if ((wantFire || k === 'ember') && this.open) consider(this.hitSphere().clone(), 0.5);
    if (k === 'terra') for (const c of this.chans) { const dd = Math.hypot(c.dam.x - pl.x, c.dam.z - pl.z); if (!this.dammed(c) && dd > 1.2 && dd < 8) consider(c.dam.clone(), 0.35); } }
}

// Trundlewick, the Old Hauler: an iron engine that runs its own loop of track and will not stop. Its plate turns every blow
// and it runs down whatever stands on its rails. A Terra pillar on the rails derails it: it lies on its side for HAUL_OFF
// seconds and then anything hurts it (a ground pound beside it twice). Then it heaves itself back onto the rails.
const HAUL_OFF = 6;
class Hauler extends Guardian {
  constructor(G) {
    super(G, 'trun', 'the Old Hauler', 'trun', 9, 3); this.heartKey = 'heart28'; this.intro = 'It runs its loop and will not stop';
    this.hint = 'Its iron plate turns every blow, and nothing stops it head on. Raise a Terra pillar on its rails.';
    this.home = P('trun', TR.guard.x, TR.guard.z); this.pos.copy(this.home); this.R = TR.loopR * 1.6; this.a = 0; this.spd = 0; this.offT = 0; this.shotT = 2.5; this.ringT = 5; this.tip = 0;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })), iron = L(0x3a3a44), rust = L(0x8a4a30), brass = L(0xc8a050), dark = L(0x1e1c22);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const o = this.obj, b = this.body = new THREE.Group(); o.add(b);
    add(b, new THREE.BoxGeometry(2.6, 1.0, 5.2), iron, 0, 1.0, 0); add(b, new THREE.CylinderGeometry(1.15, 1.15, 3.4, 12), rust, 0, 2.3, 0.6).rotation.x = Math.PI / 2; // the boiler
    add(b, new THREE.BoxGeometry(2.4, 2.4, 1.6), iron, 0, 2.6, -1.8); add(b, new THREE.BoxGeometry(2.6, 0.3, 1.9), dark, 0, 3.9, -1.8); // the cab
    this.chim = add(b, new THREE.CylinderGeometry(0.32, 0.5, 1.6, 8), dark, 0, 3.9, 1.6); add(b, new THREE.CylinderGeometry(0.62, 0.36, 0.4, 8), dark, 0, 4.8, 1.6);
    const cc = add(b, new THREE.ConeGeometry(1.3, 1.1, 4), brass, 0, 0.7, 2.9); cc.rotation.x = Math.PI / 2; cc.rotation.y = Math.PI / 4; cc.scale.set(1, 1, 0.6); // the cowcatcher
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.26, 8, 6), new THREE.MeshBasicMaterial({ color: 0xffd27a }), e * 0.6, 2.4, 2.35));
    this.wheels = []; for (const z of [-1.7, 0, 1.7]) for (const e of [-1, 1]) { const w = add(b, new THREE.CylinderGeometry(0.7, 0.7, 0.3, 12), dark, e * 1.25, 0.7, z); w.rotation.z = Math.PI / 2; this.wheels.push(w); }
    this.fire = glowSprite(0xff8a30, 3, 0.9); this.fire.position.set(0, 1.6, -2.7); b.add(this.fire);
    // its loop: sleepers and two rails, part of the isle (drawn even while it sleeps)
    { const g = lvl(new THREE.Group(), 'trun'); G.scene.add(g); const n = 44, sg = new THREE.BoxGeometry(2.0, 0.16, 0.5), rg = new THREE.BoxGeometry(0.13, 0.14, 1);
      for (let k = 0; k < n; k++) { const a = k / n * Math.PI * 2, x = this.home.x + Math.cos(a) * this.R, z = this.home.z + Math.sin(a) * this.R, y = groundAt(x, z, this.home.y + 4) + 0.23;
        const sl = new THREE.Mesh(sg, L(0x6a4a32)); sl.position.set(x, y, z); sl.rotation.y = -a; g.add(sl);
        for (const e of [-0.62, 0.62]) { const rr = this.R + e, len = rr * Math.PI * 2 / n + 0.05, r = new THREE.Mesh(rg, L(0x9a9aa4)); r.position.set(this.home.x + Math.cos(a + Math.PI / n) * rr, y + 0.19, this.home.z + Math.sin(a + Math.PI / n) * rr); r.rotation.y = -(a + Math.PI / n); r.scale.z = len; g.add(r); } } }
    this.sleepPose();
  }
  get off() { return this.awake && this.offT > 0; }
  at(a, out) { const x = this.home.x + Math.cos(a) * this.R, z = this.home.z + Math.sin(a) * this.R; return out.set(x, groundAt(x, z, this.home.y + 4), z); }
  sleepPose() { this.a = Math.PI * 0.5; this.spd = 0; this.offT = 0; this.tip = 0; this.at(this.a, this.pos); this.pose(); this.obj.visible = !this.dead; }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.set(0, 0, 0); o.rotation.order = 'YXZ'; o.rotation.y = -this.a; // its front (+z) faces the way it runs
    this.body.rotation.z = this.tip * 1.35; this.body.position.x = this.tip * 1.6; this.body.position.y = -this.tip * 0.2; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 2.0, this.pos.z); }
  close() { this.rerail(); }
  rerail() { const G = this.G; this.offT = 0; this.took = 0; this.spd = 2; this.ringOut(this.pos.clone(), 0xffa040, 9); sfx('thud'); G.shake(0.6); rumble(0.9, 0.6, 400); G.ui.hint('It heaves itself back onto the rails.', 3); }
  derail(p) { const G = this.G; this.offT = HAUL_OFF; this.took = 0; this.spd = 0; p.life = Math.min(p.life, 0.05); sfx('thud'); sfx('clang'); G.shake(0.8); rumble(1, 0.8, 500);
    burst(this.hitSphere().clone(), { n: 60, color: 0xd8c0a0, speed: 9, life: 1, size: 0.6 }); G.hintOnce('trun-guard-open', 'Off the rails! Hit it now, or pound the ground beside it.', 5); }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.tip += (0 - this.tip) * Math.min(1, dt * 4); this.pose(); return; }
    const G = this.G, pl = G.player;
    if (this.offT > 0) { this.offT -= dt; this.tip += (1 - this.tip) * Math.min(1, dt * 6); if (this.offT <= 0) this.rerail(); }
    else { this.tip += (0 - this.tip) * Math.min(1, dt * 5); this.spd = Math.min(11, this.spd + dt * 2.2); const da = this.spd * dt / this.R; this.a += da; this.at(this.a, this.pos);
      for (const w of this.wheels) w.rotation.x += this.spd * dt / 0.7;
      // a pillar on its rails ahead
      const fx = -Math.sin(this.a), fz = Math.cos(this.a);
      for (const p of G.spells?.pillars || []) { if (!(p.life > 0)) continue; const dx = p.x - this.pos.x, dz = p.z - this.pos.z, along = dx * fx + dz * fz, rr = Math.hypot(p.x - this.home.x, p.z - this.home.z);
        if (Math.abs(rr - this.R) < p.r + 0.7 && along > 0 && along < 3.4 && Math.abs(dx * fz - dz * fx) < p.r + 1.4) { this.derail(p); break; } }
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.6; this.shoot(this.pos.clone().setY(this.pos.y + 4.8), new THREE.Vector3(pl.pos.x + pl.vel.x * 0.5, pl.pos.y + 0.6, pl.pos.z + pl.vel.z * 0.5), 13, 0xff7a30, 0.5); }
      if ((this.ringT -= dt) <= 0) { this.ringT = 7; this.ringOut(this.pos.clone(), 0xffa040, 8); }
      if (Math.random() < dt * 14) spawn(v3.copy(this.pos).add(v3b.set(-Math.sin(this.a) * 1.6, 5, Math.cos(this.a) * 1.6)), { x: (Math.random() - 0.5), y: 3 + Math.random() * 2, z: (Math.random() - 0.5) }, { color: 0x6a6460, life: 1.2, size: 0.9 });
      this.touch(2.6, 4.4); }
    this.pose(); for (const m of this.eyes) m.material.color.setHex(this.offT > 0 ? 0xff7a50 : 0xffd27a);
  }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.0 + r) return false; if (this.offT > 0) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 3.0 + r) return false; if (this.offT > 0) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  pound(q) { if (this.offT > 0 && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.6; }
  // Terra aims at the rails ahead of it, at the point nearest you
  railAhead() { const pl = this.G.player.pos; let best = null, bd = 1e9; for (let k = 3; k <= 26; k++) { const q = this.at(this.a + k / this.R, new THREE.Vector3()), d = Math.hypot(q.x - pl.x, q.z - pl.z); if (d > 1.6 && d < bd) { bd = d; best = q; } } return bd < 8 ? best : null; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; const k = this.G.spells.kind;
    if ((wantFire || wantWater || k === 'ember' || k === 'tide') && this.offT > 0) consider(this.hitSphere().clone(), 0.5);
    if (k === 'terra' && this.offT <= 0) { const q = this.railAhead(); if (q) consider(q, 0.6); } }
}

// ---------- Lodemoor: the Iron Ram ----------
// Iron through and through: every blow rings off it. Four stones stand round its field, hot. Cool one with Tide and when the
// ram comes within RAM_PULL the stone drags it in and holds it (`pinned`, PIN_T): then anything hurts it, a ground pound
// twice. It tears free, and the struggle leaves the stone hot again. A Terra pillar is a lodestone here too.
const RAM_PULL = 8, PIN_T = 5;
class Ram extends Guardian {
  constructor(G) {
    super(G, 'lode', 'the Iron Ram', 'lode', 9, 3); this.heartKey = 'heart29'; this.intro = 'Iron horns, iron hide';
    this.hint = 'Every blow rings off its iron. But it is iron: cool one of the stones round its field with Tide, and lure it near.';
    this.home = P('lode', LD.guard.x, LD.guard.z); this.pos.copy(this.home); this.phase = 'stalk'; this.phT = 2; this.dir = new THREE.Vector3(0, 0, 1); this.pin = null; this.pinT = 0; this.yaw = 0;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })), iron = L(0x5a606c), dark = L(0x2a2e36), rust = L(0x8a5a44);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.BoxGeometry(2.2, 1.7, 3.4), iron, 0, 2.0, 0); add(b, new THREE.BoxGeometry(2.4, 0.3, 3.6), dark, 0, 2.95, 0); // the barrel and its plate ridge
    for (const z of [-1.1, 0, 1.1]) add(b, new THREE.BoxGeometry(2.3, 1.8, 0.16), rust, 0, 2.0, z); // rivet bands
    const head = this.head = new THREE.Group(); head.position.set(0, 2.5, 1.9); b.add(head);
    add(head, new THREE.BoxGeometry(1.3, 1.2, 1.4), iron, 0, 0, 0.3); add(head, new THREE.BoxGeometry(1.0, 0.7, 0.6), dark, 0, -0.35, 1.1);
    for (const e of [-1, 1]) { const h = add(head, new THREE.TorusGeometry(0.55, 0.2, 6, 12, Math.PI * 1.4), rust, e * 0.85, 0.25, 0.1); h.rotation.y = Math.PI / 2; h.rotation.z = e > 0 ? 0 : Math.PI; }
    this.eyes = [-1, 1].map((e) => add(head, new THREE.SphereGeometry(0.15, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffb050 }), e * 0.5, 0.15, 0.95));
    this.legs = []; for (const [x, z] of [[-0.75, -1.2], [0.75, -1.2], [-0.75, 1.2], [0.75, 1.2]]) { const g = new THREE.Group(); g.position.set(x, 1.2, z); b.add(g); add(g, new THREE.BoxGeometry(0.5, 1.2, 0.5), dark, 0, -0.6, 0); this.legs.push(g); }
    this.glow = glowSprite(0x9ac8ff, 0.01, 0.7); this.glow.position.y = 2; this.obj.add(this.glow);
    this.sleepPose();
  }
  stones() { return this.G.lode ? this.G.lode.mags.filter((m) => m.ram) : []; }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.pos.x, this.pos.z, this.pos.y + 4); this.phase = 'stalk'; this.phT = 2; this.pin = null; this.pinT = 0; this.obj.position.copy(this.pos); this.obj.rotation.set(0, Math.PI, 0); this.body.rotation.set(0, 0, 0); this.obj.visible = !this.dead; }
  reset() { super.reset(); for (const m of this.stones()) { m.hot = true; this.G.lode.look(m); } }
  get open() { return this.phase === 'pinned'; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 2.0, this.pos.z); }
  close() { this.pinT = Math.min(this.pinT, 0.4); }
  // the nearest thing that pulls it: a cool stone of its field (or of the moor) or a standing Terra pillar
  puller() { const Lo = this.G.lode; if (!Lo) return null; let best = null, bd = RAM_PULL; for (const m of Lo.actives()) { if (m.dock && !m.ram) continue; const d = Math.hypot(m.pos.x - this.pos.x, m.pos.z - this.pos.z); if (d < bd) { bd = d; best = m; } } return best; }
  tearFree() { const G = this.G, m = this.pin; this.pin = null; this.phase = 'stalk'; this.phT = 1.4; this.took = 0;
    if (m?.pillar) m.pillar.life = Math.min(m.pillar.life, 0.05); else if (m) G.lode.heat(m);
    this.ringOut(this.pos.clone(), 0x9ac8ff, 9); sfx('thud'); G.shake(0.6); rumble(0.9, 0.6, 400); G.ui.hint('It tears free, and the stone glows hot from the struggle.', 4); }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos, toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1;
    const move = (vx, vz) => { const nx = p.x + vx * dt, nz = p.z + vz * dt, gy = groundAt(nx, nz, p.y + 2); if (gy === -Infinity || gy < p.y - 2.5 || Math.hypot(nx - this.home.x, nz - this.home.z) > 20) return false; p.x = nx; p.z = nz; p.y = gy; return true; };
    const face = (x, z, k) => { const want = Math.atan2(x, z); let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-k * dt, Math.min(k * dt, d)); };
    // the pull: anything that pulls within reach drags it in and pins it
    if (this.phase !== 'pinned') { const m = this.puller(); if (m) { const dx = m.pos.x - p.x, dz = m.pos.z - p.z, d = Math.hypot(dx, dz), rr = m.r + 1.9;
      if (d > rr) { move(dx / d * 12, dz / d * 12); face(-dx, -dz, 8); if (Math.random() < dt * 30) spawn(v3b.copy(p).lerp(m.pos, Math.random()).setY(p.y + 1.5), { x: 0, y: 0.6, z: 0 }, { color: 0x9ac8ff, life: 0.35, size: 0.4 }); }
      else { this.phase = 'pinned'; this.pin = m; this.pinT = PIN_T; this.took = 0; sfx('clang'); sfx('thud'); G.shake(0.5); rumble(0.8, 0.6, 300); burst(this.hitSphere().clone(), { n: 50, color: 0x9ac8ff, speed: 8, life: 0.8, size: 0.5 });
        G.ui.banner('the stone has it', 'Held fast!', 'Strike while it struggles'); G.hintOnce('lode-guard-open', 'Held! Hit it now, or pound the ground beside it.', 5); }
      this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 14 + i) * 0.5); this.pose(); return; } }
    if (this.phase === 'pinned') { this.pinT -= dt; this.body.rotation.z = Math.sin(this.t * 22) * 0.06; this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 18 + i * 1.7) * 0.6); if (this.pinT <= 0) this.tearFree(); this.pose(); return; }
    this.body.rotation.z = 0;
    if (this.phase === 'stalk') { face(toP.x, toP.z, 3); if (dP > 5) move(Math.sin(this.yaw) * 3.2, Math.cos(this.yaw) * 3.2); this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 7 + (i % 2) * Math.PI) * 0.4);
      if ((this.phT -= dt) <= 0) { this.phase = 'paw'; this.phT = 0.9; sfx('dodge'); } }
    else if (this.phase === 'paw') { face(toP.x, toP.z, 6); this.legs[2].rotation.x = Math.sin(this.t * 16) * 0.8; if (Math.random() < dt * 20) spawn(v3b.set(p.x + Math.sin(this.yaw) * 1.5, p.y + 0.2, p.z + Math.cos(this.yaw) * 1.5), { x: (Math.random() - 0.5) * 2, y: 1.5, z: (Math.random() - 0.5) * 2 }, { color: 0x9a9080, life: 0.6, size: 0.6 });
      if ((this.phT -= dt) <= 0) { this.phase = 'charge'; this.phT = 1.5; this.dir.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); sfx('thud'); G.hintOnce('lode-guard-charge', 'It charges! Jump aside, or lead it past a cool stone.', 6); } }
    else if (this.phase === 'charge') { const ok = move(this.dir.x * 14, this.dir.z * 14); this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 20 + (i % 2) * Math.PI) * 0.7);
      if (!ok || (this.phT -= dt) <= 0) { this.phase = 'stalk'; this.phT = 2.2; this.ringOut(p.clone(), 0xc8b8a0, 8); } }
    this.touch(2.2, 3.2); this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.set(0, this.yaw, 0); for (const m of this.eyes) m.material.color.setHex(this.phase === 'pinned' ? 0x9ac8ff : 0xffb050); this.glow.scale.setScalar(this.phase === 'pinned' ? 5 : 0.01); }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) this.hurt(1, this.hitSphere().clone()); }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.2; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; const k = this.G.spells.kind, p = this.G.player.pos;
    if (this.open && (wantFire || k === 'ember' || k === 'gale')) consider(this.hitSphere().clone(), 0.5);
    if ((wantWater || k === 'tide') && !this.open) for (const m of this.stones()) if (m.hot && Math.hypot(m.pos.x - p.x, m.pos.z - p.z) < 22) consider(this.G.lode.aimPt(m), 0.45); }
}

// ---------- Slipdale: the Daubgiant ----------
// A giant of soft clay by its slip pool. Every blow sinks into soft clay and does nothing. Ember bakes it hard (`BAKE_T`):
// then it is brittle, and anything cracks it (a ground pound beside it twice). It lumbers back to its pool to soften itself;
// Tide on it softens it at once. Soft, it throws clods and stamps.
const BAKE_T = 6;
class Daubgiant extends Guardian {
  constructor(G) {
    super(G, 'slip', 'the Daubgiant', 'slip', 9, 3); this.heartKey = 'heart30'; this.intro = 'Soft as river clay';
    this.hint = 'Every blow sinks into soft clay. Bake it hard first: then it cracks.';
    this.home = P('slip', SD.guard.x, SD.guard.z); this.pool = P('slip', SD.pool.x, SD.pool.z); this.pos.copy(this.home); this.yaw = 0; this.bakeT = 0; this.shotT = 2; this.stompT = 5;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })); this.mat = L(0x948f86); const dark = L(0x4a3e36);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.SphereGeometry(1.7, 12, 9), this.mat, 0, 2.6, 0).scale.set(1, 1.15, 0.85); add(b, new THREE.SphereGeometry(1.0, 10, 8), this.mat, 0, 4.6, 0.1);
    this.arms = [-1, 1].map((e) => { const g = new THREE.Group(); g.position.set(e * 1.8, 3.4, 0); b.add(g); add(g, new THREE.CylinderGeometry(0.45, 0.6, 2.4, 8), this.mat, 0, -1.2, 0); add(g, new THREE.SphereGeometry(0.7, 8, 6), this.mat, 0, -2.5, 0); return g; });
    this.legs = [-1, 1].map((e) => { const g = new THREE.Group(); g.position.set(e * 0.8, 1.4, 0); b.add(g); add(g, new THREE.CylinderGeometry(0.55, 0.7, 1.4, 8), this.mat, 0, -0.7, 0); return g; });
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.17, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffc070 }), e * 0.38, 4.75, 0.9));
    add(b, new THREE.BoxGeometry(0.7, 0.12, 0.1), dark, 0, 4.25, 0.95);
    // its slip pool: a round of wet grey clay
    { const pm = lvl(new THREE.Mesh(new THREE.CircleGeometry(SD.pool.r * 1.6, 20), new THREE.MeshLambertMaterial({ color: 0x6a6a68 })), 'slip'); pm.rotation.x = -Math.PI / 2; pm.position.copy(this.pool).setY(this.pool.y + 0.06); G.scene.add(pm); }
    this.glow = glowSprite(0xff9a50, 0.01, 0.7); this.glow.position.y = 3; this.obj.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.pos.copy(this.home); this.pos.y = groundAt(this.pos.x, this.pos.z, this.pos.y + 4); this.bakeT = 0; this.look(); this.obj.position.copy(this.pos); this.obj.rotation.set(0, 0, 0); this.body.scale.set(1, 0.92, 1); this.obj.visible = !this.dead; }
  get open() { return this.bakeT > 0; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3.0, this.pos.z); }
  close() { this.bakeT = Math.min(this.bakeT, 0.4); }
  look() { this.mat.color.setHex(this.bakeT > 0 ? 0xc0643a : 0x948f86); }
  bake() { const G = this.G; this.bakeT = BAKE_T; this.took = 0; this.look(); sfx('brazier'); burst(this.hitSphere().clone(), { n: 50, color: 0xff9a50, speed: 7, life: 0.8, size: 0.55, up: 2 }); G.ui.banner('baked hard', 'Brittle!', 'Crack it before it softens'); G.hintOnce('slip-guard-open', 'Baked hard and brittle: hit it now, or pound the ground beside it. It will make for its pool.', 6); }
  soften(quiet) { this.bakeT = 0; this.look(); if (!quiet) { sfx('splash'); burst(this.hitSphere().clone(), { n: 30, color: 0xd8e8f0, speed: 5, life: 0.7, size: 0.5 }); } }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos, toP = v3.set(pl.pos.x - p.x, 0, pl.pos.z - p.z), dP = toP.length() || 1;
    const move = (vx, vz) => { const nx = p.x + vx * dt, nz = p.z + vz * dt, gy = groundAt(nx, nz, p.y + 2); if (gy === -Infinity || gy < p.y - 2.5 || Math.hypot(nx - this.home.x, nz - this.home.z) > 22) return false; p.x = nx; p.z = nz; p.y = gy; return true; };
    const face = (x, z, k) => { const want = Math.atan2(x, z); let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-k * dt, Math.min(k * dt, d)); };
    const walk = (k) => { this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * k + i * Math.PI) * 0.5); this.arms.forEach((g, i) => g.rotation.x = -Math.sin(this.t * k + i * Math.PI) * 0.4); };
    if (this.open) { // baked: stiff and slow, it makes for its pool to soften
      this.bakeT -= dt; const tx = this.pool.x - p.x, tz = this.pool.z - p.z, d = Math.hypot(tx, tz); face(tx, tz, 2); if (d > 1.5) move(tx / d * 1.6, tz / d * 1.6); walk(4);
      if (Math.random() < dt * 6) spawn(v3b.set(p.x + (Math.random() - 0.5) * 2, p.y + 3 + Math.random() * 2, p.z + (Math.random() - 0.5) * 2), { x: 0, y: 1.2, z: 0 }, { color: 0xff9a50, life: 0.6, size: 0.4 });
      if (d < 1.8 && this.bakeT > 0.6) { this.bakeT = 0.6; G.hintOnce('slip-guard-pool', 'Back in its pool, the clay goes soft again.', 5); }
      if (this.bakeT <= 0) { this.soften(); this.shotT = 1.5; } }
    else { face(toP.x, toP.z, 2.5); if (dP > 6) move(Math.sin(this.yaw) * 2.6, Math.cos(this.yaw) * 2.6); walk(5);
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.4; const from = v3b.set(p.x, p.y + 4.4, p.z).clone(); this.shoot(from, pl.pos.clone().setY(pl.pos.y + 0.8), 13, 0x8a7a68, 0.25); this.arms[1].rotation.x = -2; }
      if ((this.stompT -= dt) <= 0) { this.stompT = 6.5; this.ringOut(p.clone(), 0xb09a7e, 8); G.shake(0.4); } }
    this.touch(2.0, 5.0); this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.set(0, this.yaw, 0); this.glow.scale.setScalar(this.open ? 4 : 0.01); this.body.position.y = this.open ? 0 : Math.sin(this.t * 3) * 0.06; }
  fireAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.bake(); return true; }
  waterAt(pos, r) { if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) { this.soften(); this.G.hintOnce('slip-guard-wet', 'Water softens it again. Not that!', 5); } return true; }
  gust(pl, f) { if (!this.awake) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) { if (this.open) this.hurt(1, this.hitSphere().clone()); else this.clang(this.hitSphere().clone()); } }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5.5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.4; }
  targets(consider, wantFire, wantWater) { if (!this.awake) return; const k = this.G.spells.kind; if (wantFire || k === 'ember' || (this.open && k === 'gale')) consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Swaybough: the Canopy King ----------
// A great mossy ape in its clearing's tree. It swings on the four vines that hang from its boughs (`G.sway.kingVines`) and
// throws seed pods from up there, where blows glance off it. Every few seconds it eyes another vine (that vine's knot
// flashes, `mark`) and leaps for it: burn that vine before it lands and it lets go of the burning vine and falls flat on its
// back for `DOWN_T`. Then anything hurts it, a ground pound beside it twice. It roars and leaps back up to a whole vine.
// The vines grow back (sway.js, `regrow`).
const DOWN_T = 6, EYE_T = 1.5, LEAP_T = 1.0, HOLD = 6, BELOW = 5.4;
class CanopyKing extends Guardian {
  constructor(G) {
    super(G, 'sway', 'the Canopy King', 'sway', 9, 3); this.heartKey = 'heart31'; this.intro = 'Lord of the high boughs';
    this.hint = 'Up in the vines it is out of reach. Watch which vine it eyes, and burn that vine before it lands.';
    this.home = P('sway', SW.guard.x, SW.guard.z); this.pos.copy(this.home); this.yaw = 0; this.mode = 'sleep'; this.vine = -1; this.next = -1; this.modeT = 0; this.shotT = 2; this.vy = 0;
    this.H = new THREE.Vector3(); this.Hs = new THREE.Vector3();
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true })), fur = L(0x5a6a3e), face = L(0x6a5240), moss = L(0x4e8a3a);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.SphereGeometry(1.4, 12, 9), fur, 0, 2.3, 0).scale.set(1.1, 1.2, 0.9); add(b, new THREE.SphereGeometry(0.85, 10, 8), fur, 0, 4.0, 0.15); add(b, new THREE.SphereGeometry(0.5, 8, 6), face, 0, 3.75, 0.75).scale.set(1.2, 0.8, 0.8);
    for (let k = 0; k < 6; k++) { const a = k / 6 * 6.283, c = add(b, new THREE.ConeGeometry(0.22, 0.8, 4), moss, Math.cos(a) * 0.55, 4.75, Math.sin(a) * 0.55 + 0.1); c.rotation.set(Math.sin(a) * 0.5, 0, -Math.cos(a) * 0.5); } // a crown of leaves
    this.arms = [-1, 1].map((e) => { const g = new THREE.Group(); g.position.set(e * 1.45, 3.2, 0); b.add(g); add(g, new THREE.CylinderGeometry(0.34, 0.44, 2.6, 7), fur, 0, -1.3, 0); add(g, new THREE.SphereGeometry(0.5, 8, 6), face, 0, -2.7, 0); return g; });
    this.legs = [-1, 1].map((e) => { const g = new THREE.Group(); g.position.set(e * 0.7, 1.2, 0); b.add(g); add(g, new THREE.CylinderGeometry(0.4, 0.5, 1.2, 7), fur, 0, -0.6, 0); return g; });
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.13, 6, 5), new THREE.MeshBasicMaterial({ color: 0xc8ff8a }), e * 0.32, 4.15, 0.85));
    this.glow = glowSprite(0xa8f08a, 0.01, 0.7); this.glow.position.y = 2.3; this.obj.add(this.glow);
    this.sleepPose();
  }
  vines() { return this.G.sway?.kingVines || []; }
  hold(i, out) { const l = this.vines()[i]; if (!l) return out.copy(this.home); const u = v3.subVectors(l.T, l.A).normalize(); return out.copy(l.A).addScaledVector(u, Math.min(HOLD, l.Lc - 0.5)); }
  whole(l) { return l.L >= l.L0 - 0.5; }
  unmark() { for (const l of this.vines()) l.mark = false; }
  sleepPose() { this.mode = 'sleep'; this.unmark(); this.pos.copy(this.home).add(v3.set(0, 0, 4.2)); this.pos.y = groundAt(this.pos.x, this.pos.z, this.pos.y + 4); this.yaw = 0; this.obj.position.copy(this.pos); this.obj.rotation.set(0, 0, 0); this.body.position.y = -0.6; this.arms.forEach((a) => a.rotation.set(0, 0, 0)); this.obj.visible = !this.dead; }
  reset() { super.reset(); this.vine = -1; }
  get open() { return this.mode === 'down'; }
  hitSphere() { return this.mode === 'down' ? v3b.set(this.pos.x, this.pos.y + 1.2, this.pos.z) : v3b.set(this.pos.x, this.pos.y + 2.6, this.pos.z); }
  close() { if (this.mode === 'down') this.modeT = Math.min(this.modeT, 0.4); }
  wake() { super.wake(); this.climb(); }
  // leap from where it is now to a whole vine (the nearest to it when climbing, the nearest to you otherwise)
  pick(toPlayer) { const G = this.G, vs = this.vines(), q = toPlayer ? G.player.pos : this.pos; let best = -1, bd = 1e9; vs.forEach((l, i) => { if (i === this.vine || !this.whole(l)) return; const d = Math.hypot(l.T.x - q.x, l.T.z - q.z); if (d < bd) { bd = d; best = i; } }); return best; }
  climb() { const j = this.pick(false); if (j < 0) { this.mode = 'wait'; return; } this.vine = -1; this.next = j; this.mode = 'leap'; this.modeT = 0; this.Hs.set(this.pos.x, this.pos.y + BELOW, this.pos.z); sfx('jump'); }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos, vs = this.vines(); this.modeT += dt;
    const face = (x, z, k) => { const want = Math.atan2(x - p.x, z - p.z); let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-k * dt, Math.min(k * dt, d)); };
    this.body.position.y = 0; this.obj.rotation.x = 0;
    if (this.mode === 'hang' || this.mode === 'eye') { const l = vs[this.vine]; this.hold(this.vine, this.H); p.set(this.H.x, this.H.y - BELOW, this.H.z);
      if (l) { const tx = pl.pos.x - l.T.x, tz = pl.pos.z - l.T.z, d = Math.hypot(tx, tz) || 1; l.V.x += Math.sin(this.t * 1.6) * tx / d * 6 * dt; l.V.z += Math.sin(this.t * 1.6) * tz / d * 6 * dt; } // it sways its vine
      face(pl.pos.x, pl.pos.z, 3); this.arms[1].rotation.x = -Math.PI; this.arms[0].rotation.x = Math.sin(this.t * 3) * 0.3; this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 2 + i) * 0.3);
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.4; this.shoot(v3b.set(p.x, p.y + 3, p.z).clone(), pl.pos.clone().setY(pl.pos.y + 0.8), 14, 0x8a6a3a, 0.25); this.arms[0].rotation.x = -2; }
      if (this.mode === 'hang' && this.modeT > 3.2) { const j = this.pick(true); if (j >= 0) { this.next = j; this.mode = 'eye'; this.modeT = 0; vs[j].mark = true; sfx('thunder'); G.hintOnce('sway-guard-eye', 'It eyes another vine, the one that flashes. Burn it before it lands!', 7); } else this.modeT = 0; }
      if (this.mode === 'eye') { const l2 = vs[this.next]; if (l2) face(l2.T.x, l2.T.z, 5); if (this.modeT > EYE_T) { this.mode = 'leap'; this.modeT = 0; this.Hs.copy(this.H); this.vine = -1; sfx('jump'); } } }
    else if (this.mode === 'leap') { const s = Math.min(1, this.modeT / LEAP_T), l = vs[this.next]; this.hold(this.next, this.H); const at = v3.lerpVectors(this.Hs, this.H, s); at.y += 4 * Math.sin(Math.PI * s); p.set(at.x, at.y - BELOW, at.z);
      if (l) face(l.T.x, l.T.z, 6); this.arms.forEach((a) => a.rotation.x = -2.6); this.legs.forEach((g) => g.rotation.x = 0.6);
      if (s >= 1) { if (l) l.mark = false; if (l && this.whole(l)) { this.vine = this.next; this.mode = 'hang'; this.modeT = 0; sfx('dodge'); }
        else { this.mode = 'fall'; this.vy = 0; sfx('hurt'); burst(this.H.clone(), { n: 30, color: 0xff8a3a, speed: 5, life: 0.6, size: 0.45 }); G.ui.banner('it grabbed a burning vine', 'It falls!', 'Hit it while it is down'); } } }
    else if (this.mode === 'fall') { this.vy -= 30 * dt; p.y += this.vy * dt; const gy = groundAt(p.x, p.z, p.y + 3); this.arms.forEach((a) => a.rotation.x = -2); this.obj.rotation.x = -Math.min(1.4, this.modeT * 3);
      if (p.y <= gy) { p.y = gy; this.mode = 'down'; this.modeT = 0; this.took = 0; G.shake(0.5); sfx('thud'); rumble(0.6, 0.5, 200); burst(p.clone().setY(p.y + 0.3), { n: 30, color: 0x8a7a5a, speed: 5, life: 0.6, size: 0.6, flat: true }); G.hintOnce('sway-guard-down', 'On its back! Anything hurts it now; a ground pound beside it hurts twice.', 7); } }
    else if (this.mode === 'down') { this.obj.rotation.x = -1.4; this.arms.forEach((a, i) => a.rotation.x = -1 + Math.sin(this.t * 6 + i) * 0.4); this.touch(2.4, 2.5);
      if (this.modeT > DOWN_T) { this.ringOut(p.clone(), 0x9ad07a, 9); sfx('thunder'); this.climb(); } }
    else if (this.mode === 'wait') { this.touch(2.2, 4.5); face(pl.pos.x, pl.pos.z, 2); if (this.modeT > 0.5) { this.modeT = 0; this.climb(); } }
    this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.y = this.yaw; this.glow.scale.setScalar(this.open ? 4 : 0.01); }
  fireAt(pos, r) { if (!this.awake || this.mode === 'sleep' || pos.distanceTo(this.hitSphere()) > 2.4 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { return this.awake && this.open && pos.distanceTo(this.hitSphere()) < 2.4 + r; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) this.hurt(1, this.hitSphere().clone()); }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5.5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && this.open && pos.distanceTo(this.hitSphere()) < 2.2; }
  targets(consider, wantFire, wantWater) { if (!this.awake || !this.open || wantWater) return; const k = this.G.spells.kind; if (wantFire || k === 'ember' || k === 'gale') consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Spanfell: the Hornback ----------
// A great ram of the high crags, on the crag in its field. Four towers stand round the field and a line runs from each up to a
// post on the crag (`G.span.kingTowers`, `kingLines`). Blows glance off its horns, and it throws stones. Raise a tower until its
// line runs down to the crag and ride in: arrive fast (`RAM_V`) while it stands there and you knock it off its crag, onto its
// back for `HB_DOWN`. Then anything hurts it, a ground pound beside it twice. It climbs back, and as it lands it stamps: every
// raised tower round the field sinks back down. Standing on the crag with it gets you butted off.
const RAM_V = 9, HB_DOWN = 6, HB_CLIMB = 1.2;
class Hornback extends Guardian {
  constructor(G) {
    super(G, 'span', 'the Hornback', 'span', 9, 3); this.heartKey = 'heart32'; this.intro = 'Keeper of the high crag';
    this.hint = 'Blows glance off its horns. Raise a tower until its line runs down to the crag, and ride in fast.';
    const c = P('span', SP.crag.x, SP.crag.z); c.y = groundAt(c.x, c.z, c.y + 30); this.home = c; this.pos.copy(c); this.yaw = 0; this.mode = 'sleep'; this.modeT = 0; this.shotT = 2; this.from = new THREE.Vector3(); this.to = new THREE.Vector3();
    const L = (col) => patchLit(new THREE.MeshLambertMaterial({ color: col, flatShading: true })), wool = L(0x9a948a), dark = L(0x4a4440), horn = L(0xd8c8a0);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.SphereGeometry(1.6, 12, 9), wool, 0, 2.4, 0).scale.set(1, 0.9, 1.4); add(b, new THREE.SphereGeometry(0.75, 10, 8), dark, 0, 3.1, 2.1).scale.set(0.9, 1, 1.2);
    for (let k = 0; k < 10; k++) { const a = k / 10 * 6.283, t = add(b, new THREE.DodecahedronGeometry(0.55, 0), wool, Math.cos(a) * 1.3, 3.1 + Math.sin(a * 2) * 0.2, Math.sin(a) * 1.7); t.rotation.set(a, a, 0); } // tufts of fleece
    this.horns = [-1, 1].map((e) => { const h = add(b, new THREE.TorusGeometry(0.6, 0.22, 6, 12, 4.4), horn, e * 0.75, 3.55, 1.85); h.rotation.set(0, e * 1.3, 0.4 * e); return h; });
    this.legs = [[-0.8, 1.2], [0.8, 1.2], [-0.8, -1.2], [0.8, -1.2]].map(([x, z]) => { const g = new THREE.Group(); g.position.set(x, 1.4, z); b.add(g); add(g, new THREE.CylinderGeometry(0.22, 0.28, 1.4, 6), dark, 0, -0.7, 0); return g; });
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.12, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffd08a }), e * 0.4, 3.3, 2.75));
    this.glow = glowSprite(0xffd08a, 0.01, 0.7); this.glow.position.y = 2.4; this.obj.add(this.glow);
    this.sleepPose();
  }
  sleepPose() { this.mode = 'sleep'; this.pos.copy(this.home); this.yaw = 0; this.obj.position.copy(this.pos); this.obj.rotation.set(0, 0, 0); this.body.position.y = -0.9; this.legs.forEach((g) => g.rotation.x = 1.4); this.obj.visible = !this.dead; }
  reset() { super.reset(); this.G.span?.sink(this.G.span.kingTowers); }
  get open() { return this.mode === 'down'; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + (this.mode === 'down' ? 1.4 : 2.6), this.pos.z); }
  close() { if (this.mode === 'down') this.modeT = Math.min(this.modeT, HB_DOWN - 0.4); }
  wake() { super.wake(); this.mode = 'stand'; this.modeT = 0; this.shotT = 1.5; }
  // you rode a crag line in at speed `v`: knocked off its crag (true), or it shrugs
  rammed(v, l) { if (!this.awake || this.mode !== 'stand') return false; const G = this.G, e = l.B, d = Math.hypot(e.x - this.pos.x, e.z - this.pos.z);
    if (d > 5) return false; if (v < RAM_V) { G.hintOnce('span-guard-slow', 'Too slow to shift it. Raise the tower higher so the line runs down faster.', 8); return false; }
    const ax = this.pos.x - l.A.x, az = this.pos.z - l.A.z, al = Math.hypot(ax, az) || 1; this.from.copy(this.pos); this.to.set(this.pos.x + ax / al * (SP.crag.r * 1.6 + 4.5), 0, this.pos.z + az / al * (SP.crag.r * 1.6 + 4.5)); this.to.y = groundAt(this.to.x, this.to.z, this.home.y - 2);
    this.mode = 'fall'; this.modeT = 0; sfx('thud'); sfx('hit'); G.shake(0.6); rumble(1, 0.7, 300); burst(this.pos.clone().setY(this.pos.y + 2.4), { n: 40, color: 0xffe0a0, speed: 7, life: 0.6, size: 0.5 });
    G.ui.banner('rammed off its crag', 'It falls!', 'Hit it while it is down'); return true; }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos; this.modeT += dt;
    const face = (x, z, k) => { const want = Math.atan2(x - p.x, z - p.z); let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-k * dt, Math.min(k * dt, d)); };
    this.body.position.y = 0; this.obj.rotation.x = 0; this.obj.rotation.z = 0;
    if (this.mode === 'stand') { p.copy(this.home); face(pl.pos.x, pl.pos.z, 3); this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 2 + i) * 0.1);
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.6; this.shoot(v3b.set(p.x, p.y + 3.2, p.z).clone(), pl.pos.clone().setY(pl.pos.y + 0.8), 15, 0x9a8a70, 0.25); this.body.rotation.x = -0.3; } else this.body.rotation.x *= 0.9;
      if (Math.abs(pl.pos.y - p.y) < 2.5) this.touch(2.6, 3.5); } // on its crag with it: butted off
    else if (this.mode === 'fall') { const s = Math.min(1, this.modeT / 0.9), at = v3.lerpVectors(this.from, this.to, s); at.y += 3 * Math.sin(Math.PI * s); p.copy(at); this.obj.rotation.z = s * 2.6; this.legs.forEach((g) => g.rotation.x = 0.8);
      if (s >= 1) { this.mode = 'down'; this.modeT = 0; this.took = 0; G.shake(0.5); sfx('thud'); rumble(0.6, 0.5, 200); burst(p.clone().setY(p.y + 0.3), { n: 30, color: 0x8a8070, speed: 5, life: 0.6, size: 0.6, flat: true }); G.hintOnce('span-guard-down', 'On its back! Anything hurts it now; a ground pound beside it hurts twice.', 7); } }
    else if (this.mode === 'down') { this.obj.rotation.z = 2.6; this.legs.forEach((g, i) => g.rotation.x = Math.sin(this.t * 7 + i) * 0.6); this.touch(2.4, 2.5);
      if (this.modeT > HB_DOWN) { this.mode = 'climb'; this.modeT = 0; this.from.copy(p); sfx('jump'); } }
    else if (this.mode === 'climb') { const s = Math.min(1, this.modeT / HB_CLIMB), at = v3.lerpVectors(this.from, this.home, s); at.y += 5 * Math.sin(Math.PI * s); p.copy(at); this.obj.rotation.z = (1 - s) * 2.6; this.legs.forEach((g) => g.rotation.x = -0.6);
      if (s >= 1) { this.mode = 'stand'; this.modeT = 0; this.shotT = 2; G.span?.sink(G.span.kingTowers); this.ringOut(this.home.clone(), 0xd8c8a0, 9); sfx('thunder'); G.shake(0.5); G.hintOnce('span-guard-stamp', 'It stamps, and every tower round the field sinks back down.', 7); } }
    this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.y = this.yaw; this.glow.scale.setScalar(this.open ? 4 : 0.01); }
  fireAt(pos, r) { if (!this.awake || this.mode === 'sleep' || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { return this.awake && this.open && pos.distanceTo(this.hitSphere()) < 2.6 + r; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) this.hurt(1, this.hitSphere().clone()); }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5.5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && this.open && pos.distanceTo(this.hitSphere()) < 2.4; }
  targets(consider, wantFire, wantWater) { if (!this.awake || !this.open || wantWater) return; const k = this.G.spells.kind; if (wantFire || k === 'ember' || k === 'gale') consider(this.hitSphere().clone(), 0.5); }
}

// ---------- Mummerfold: the Masquer ----------
// A giant bronze mummer in a ring of four fire bowls of its own (`bowls`) in the north-west field. Like every mummer it copies
// you, but mirrored through the middle of its ring: it walks to the point across the ring from you (`MQ_R` at most from the
// middle). Blows glance off its mask, and it throws masks of its own. Light a bowl, then walk to the bowl across the ring: it
// walks into the fire, its mask cracks, and for `MQ_OPEN` anything hurts it, a ground pound beside it twice. The bowl it
// stepped in goes out. Water puts a bowl out.
const MQ_R = 11, MQ_V = 7.5, MQ_OPEN = 5.5, MQ_BOWL = 10.5;
class Masquer extends Guardian {
  constructor(G) {
    super(G, 'mum', 'the Masquer', 'mum', 9, 3); this.heartKey = 'heart33'; this.intro = 'Leader of the bronze troupe';
    this.hint = 'Blows glance off its mask. It always stands across its ring from you. Light a bowl, and stand where it must step into the fire.';
    const c = P('mum', MF.guard.x, MF.guard.z); c.y = groundAt(c.x, c.z, c.y + 20); this.home = c; this.pos.copy(c); this.yaw = 0; this.mode = 'sleep'; this.modeT = 0; this.shotT = 2;
    const L = (col) => patchLit(new THREE.MeshLambertMaterial({ color: col, flatShading: true })), bronze = L(0x8a6a3a), robe = L(0x5a3a3a), gold = L(0xe8c060), dark = L(0x2a2018);
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    add(b, new THREE.CylinderGeometry(0.9, 2.0, 3.8, 10), robe, 0, 1.9, 0); add(b, new THREE.SphereGeometry(0.95, 12, 9), bronze, 0, 4.6, 0);
    this.arms = [-1, 1].map((e) => { const g = new THREE.Group(); g.position.set(e * 1.2, 3.6, 0); b.add(g); add(g, new THREE.CylinderGeometry(0.28, 0.36, 2.4, 6), bronze, 0, -1.1, 0.2).rotation.x = -0.3; return g; });
    this.mask = add(b, new THREE.SphereGeometry(0.85, 12, 9, 0, 6.283, 0, 1.6), gold, 0, 4.65, 0.4); this.mask.rotation.x = Math.PI / 2; this.mask.scale.set(1, 0.5, 1.1);
    this.cracks = [0.4, -0.5, 1.2].map((a) => { const k = add(b, new THREE.BoxGeometry(0.06, 0.9, 0.06), dark, Math.sin(a) * 0.3, 4.7, 0.92); k.rotation.z = a; k.visible = false; return k; });
    add(b, new THREE.CylinderGeometry(1.5, 1.5, 0.3, 14), bronze, 0, 5.6, 0); add(b, new THREE.CylinderGeometry(0.7, 0.8, 0.8, 10), bronze, 0, 6.0, 0);
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.12, 6, 5), new THREE.MeshBasicMaterial({ color: 0xffc860 }), e * 0.3, 4.8, 1.25));
    this.glow = glowSprite(0xffd070, 0.01, 0.7); this.glow.position.y = 4.4; this.obj.add(this.glow);
    this.bowls = [0, 1, 2, 3].map((k) => { const a = k * Math.PI / 2, q = new THREE.Vector3(c.x + Math.cos(a) * MQ_BOWL, 0, c.z + Math.sin(a) * MQ_BOWL); q.y = groundAt(q.x, q.z, c.y + 4); const bw = new Brazier('masq' + k, q, G.scene); bw.obj.userData.level = 'mum'; bw.isle = 'mum'; G.allLamps.push(bw); return bw; });
    const stM = L(0x9a8c78); for (let k = 0; k < 28; k++) { const a = k / 28 * 6.283, st = new THREE.Mesh(new THREE.DodecahedronGeometry(0.45, 0), stM); st.position.set(c.x + Math.cos(a) * 14.5, groundAt(c.x + Math.cos(a) * 14.5, c.z + Math.sin(a) * 14.5, c.y + 4) + 0.2, c.z + Math.sin(a) * 14.5); st.scale.y = 0.6; lvl(st, 'mum'); G.scene.add(st); }
    this.sleepPose();
  }
  sleepPose() { this.mode = 'sleep'; this.pos.copy(this.home); this.yaw = 0; this.obj.position.copy(this.pos); this.obj.rotation.set(0, 0, 0); this.body.position.y = 0; this.cracks.forEach((k) => k.visible = false); this.eyes.forEach((e) => e.visible = false); this.obj.visible = !this.dead; }
  reset() { super.reset(); for (const b of this.bowls) b.snuff(); }
  get open() { return this.mode === 'open'; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + 3.2, this.pos.z); }
  close() { if (this.open) this.modeT = Math.max(this.modeT, MQ_OPEN - 0.4); }
  wake() { super.wake(); this.mode = 'walk'; this.modeT = 0; this.shotT = 1.5; this.eyes.forEach((e) => e.visible = true); }
  // where it wants to stand: across the ring from you
  across() { const p = this.G.player.pos, c = this.home; let x = c.x - (p.x - c.x), z = c.z - (p.z - c.z); const d = Math.hypot(x - c.x, z - c.z); if (d > MQ_R) { x = c.x + (x - c.x) / d * MQ_R; z = c.z + (z - c.z) / d * MQ_R; } return [x, z]; }
  update(dt) {
    for (const b of this.bowls) b.update?.(dt, this.G);
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos; this.modeT += dt;
    const want = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z); let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-4 * dt, Math.min(4 * dt, d));
    if (this.mode === 'walk') { const [x, z] = this.across(), dx = x - p.x, dz = z - p.z, dl = Math.hypot(dx, dz), st = Math.min(dl, MQ_V * dt); if (dl > 1e-3) { p.x += dx / dl * st; p.z += dz / dl * st; } p.y = groundAt(p.x, p.z, p.y + 2);
      this.body.position.y = st > 0.01 ? Math.abs(Math.sin(this.t * 7)) * 0.2 : 0; this.arms.forEach((a, i) => a.rotation.x = Math.sin(this.t * 7 + i * Math.PI) * 0.4 * Math.min(1, st / (MQ_V * dt + 1e-6)));
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.8; this.shoot(v3b.set(p.x, p.y + 4.6, p.z).clone(), pl.pos.clone().setY(pl.pos.y + 0.8), 14, 0xe8c060, 0.2); }
      this.touch(2.4, 6);
      for (const b of this.bowls) if (b.lit && Math.hypot(b.pos.x - p.x, b.pos.z - p.z) < 2.0) { b.snuff(); this.mode = 'open'; this.modeT = 0; this.took = 0; sfx('hit'); sfx('brazier'); G.shake(0.5); rumble(0.9, 0.6, 300);
        burst(p.clone().setY(p.y + 3), { n: 50, color: 0xff9a40, speed: 8, life: 0.9, size: 0.6, up: 3 }); G.ui.banner('it stepped in the fire', 'Its mask cracks!', 'Hit it now'); G.hintOnce('mum-guard-open', 'Its mask is cracked: anything hurts it now, a ground pound beside it twice.', 7); break; } }
    else if (this.mode === 'open') { this.body.position.y = 0; this.arms.forEach((a, i) => a.rotation.x = -1.2 + Math.sin(this.t * 9 + i) * 0.2); this.body.rotation.z = Math.sin(this.t * 3) * 0.08;
      if (Math.random() < dt * 10) spawn(p.clone().setY(p.y + 1), { x: (Math.random() - 0.5) * 2, y: 3, z: (Math.random() - 0.5) * 2 }, { color: 0xff8a40, life: 0.7, size: 0.5 });
      if (this.modeT > MQ_OPEN) { this.mode = 'walk'; this.modeT = 0; this.shotT = 1.2; this.body.rotation.z = 0; this.ringOut(p.clone(), 0xe8c060, 9); sfx('thunder'); } }
    this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.y = this.yaw; this.glow.scale.setScalar(this.open ? 5 : 0.01); this.cracks.forEach((k) => k.visible = this.open); }
  fireAt(pos, r) { if (this.G.level !== 'mum' || this.dead) return false;
    for (const b of this.bowls) if (!b.lit && pos.distanceTo(b.top) < 1.6 + r) { b.light(this.G, true); sfx('brazier'); burst(b.top.clone(), { n: 30, color: 0xffa050, speed: 6, life: 0.8, size: 0.5, up: 2 }); if (!this.awake) return true; this.G.hintOnce('mum-guard-bowl', 'A lit bowl. It always stands across the ring from you: go to the bowl opposite this one.', 8); return true; }
    if (!this.awake || pos.distanceTo(this.hitSphere()) > 2.8 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { if (this.G.level !== 'mum' || this.dead) return false; for (const b of this.bowls) if (b.lit && pos.distanceTo(b.top) < 1.8 + r) { b.snuff(); sfx('splash'); return true; } return this.awake && this.open && pos.distanceTo(this.hitSphere()) < 2.8 + r; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) this.hurt(1, this.hitSphere().clone()); }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5.5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.6; }
  targets(consider, wantFire, wantWater) { if (!this.awake || this.G.level !== 'mum') return; const k = this.G.spells.kind, p = this.G.player.pos;
    if (wantFire || k === 'ember') for (const b of this.bowls) if (!b.lit && Math.hypot(b.top.x - p.x, b.top.z - p.z) < 24) consider(b.top.clone(), 0.45);
    if (this.open && !wantWater && (wantFire || k === 'ember' || k === 'gale')) consider(this.hitSphere().clone(), 0.6); }
}

// ---------- Glissmere: the Floe Tusker ----------
// An old bull of the mere on the cracked rink. Its hide turns every blow. It eyes you, then charges in a straight line and
// slides on until it reaches the rink's edge or a rock. Ember melts cracked ice into open water: a charge across a hole and
// it founders, stuck to the shoulders for FOUND_T seconds while anything hurts it (a ground pound beside it twice); then it
// heaves out and the hole freezes over.
const TK_V = 16, TK_EYE = 1.5, FOUND_T = 6;
class Tusker extends Guardian {
  constructor(G) {
    super(G, 'gliss', 'the Floe Tusker', 'gliss', 9, 3); this.heartKey = 'heart34'; this.intro = 'Old bull of the frozen mere';
    this.hint = 'Blows glance off its hide. Ember melts the cracked ice into holes: stand where its charge must cross one.';
    const c = new THREE.Vector3(GLISS.x + GL.guard.x, 0, GLISS.z + GL.guard.z); c.y = groundAt(c.x, c.z, GLISS.y + 10); this.home = c; this.pos.copy(c); this.yaw = 0; this.mode = 'sleep'; this.modeT = 0; this.shotT = 2; this.dir = new THREE.Vector3();
    const L = (col, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: col, flatShading: true, ...o })), hide = L(0x6a7a8a), dark = L(0x3a4450), ivory = L(0xf0ead8), frost = L(0xdff2fc, { emissive: 0x1a3040 });
    const add = (par, geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; par.add(m); return m; };
    const b = this.body = new THREE.Group(); this.obj.add(b);
    const trunk = add(b, new THREE.SphereGeometry(1.6, 12, 9), hide, 0, 1.6, -0.4); trunk.scale.set(1.15, 0.95, 1.6);
    const head = this.head = add(b, new THREE.SphereGeometry(1.05, 10, 8), hide, 0, 2.1, 2.0); head.scale.set(1, 0.9, 0.95);
    add(b, new THREE.SphereGeometry(0.55, 8, 6), dark, 0, 1.75, 2.85).scale.set(1.3, 0.8, 0.8); // the muzzle
    this.tusks = [-1, 1].map((e) => { const t = add(b, new THREE.ConeGeometry(0.18, 2.2, 6), ivory, e * 0.45, 0.9, 3.0); t.rotation.x = Math.PI - 0.25; return t; });
    for (const e of [-1, 1]) add(b, new THREE.SphereGeometry(0.5, 7, 5), dark, e * 1.5, 0.45, 0.9).scale.set(0.8, 0.35, 1.5); // flippers
    for (let k = 0; k < 6; k++) { const s = add(b, new THREE.ConeGeometry(0.22, 0.8, 5), frost, (k % 2 ? 0.35 : -0.35), 3.0 - Math.abs(k - 2.5) * 0.12, 1.0 - k * 0.7); s.rotation.x = -0.3; } // frost along its back
    this.eyes = [-1, 1].map((e) => add(b, new THREE.SphereGeometry(0.11, 6, 5), new THREE.MeshBasicMaterial({ color: 0x9adfff }), e * 0.45, 2.45, 2.8));
    this.glow = glowSprite(0xbfe8ff, 0.01, 0.7); this.glow.position.y = 2.2; this.obj.add(this.glow);
    this.sleepPose();
  }
  rink() { return this.G.gliss?.rinks.arena; }
  sleepPose() { this.mode = 'sleep'; this.pos.copy(this.home); this.yaw = 0; this.obj.position.copy(this.pos); this.obj.rotation.set(0, 0, 0); this.body.position.y = 0; this.eyes.forEach((e) => e.visible = false); this.obj.visible = !this.dead; }
  get open() { return this.mode === 'founder'; }
  hitSphere() { return v3b.set(this.pos.x, this.pos.y + (this.open ? 0.9 : 2.0), this.pos.z); }
  close() { if (this.open) this.modeT = Math.max(this.modeT, FOUND_T - 0.4); }
  wake() { super.wake(); this.mode = 'eye'; this.modeT = 0; this.shotT = 1.8; this.eyes.forEach((e) => e.visible = true); }
  // is (x, z) still on its rink and clear of rock, studs and pillars?
  free(x, z) { const R = this.rink(), m = 2.0; if (!R || x < R.x0 + m || z < R.z0 + m || x > R.x0 + R.cols * 3 - m || z > R.z0 + R.nr * 3 - m) return false; const Gl = this.G.gliss;
    const i = Math.floor((x - R.x0) / 3), j = Math.floor((z - R.z0) / 3); for (let b = -1; b <= 1; b++) for (let a = -1; a <= 1; a++) { if (Gl.kind(R, i + a, j + b) !== '#') continue; const q = Gl.cellPos(R, i + a, j + b); if (Math.hypot(q.x - x, q.z - z) < 3.2) return false; }
    for (const u of Gl.studs) if (u.h > 0.3 && Math.hypot(u.x - x, u.z - z) < 3.0) return false; for (const q of this.G.spells.pillars) if (q.life > 0 && Math.hypot(q.x - x, q.z - z) < q.r + 1.8) return false; return true; }
  update(dt) {
    if (this.dead) { this.obj.visible = false; return; }
    if (!this.tick(dt)) { this.obj.position.copy(this.pos); return; }
    const G = this.G, pl = G.player, p = this.pos, R = this.rink(), Gl = G.gliss; this.modeT += dt;
    const want = Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z);
    if (this.mode === 'eye') { let d = want - this.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); this.yaw += Math.max(-3 * dt, Math.min(3 * dt, d)); this.body.position.y = Math.abs(Math.sin(this.t * 6)) * 0.1;
      if ((this.shotT -= dt) <= 0) { this.shotT = 2.6; this.shoot(v3b.set(p.x, p.y + 2.2, p.z).clone(), pl.pos.clone().setY(pl.pos.y + 0.8), 15, 0xcfefff, 0.15); }
      this.touch(2.8, 3.2);
      if (this.modeT > TK_EYE && Math.abs(d) < 0.2) { this.mode = 'charge'; this.modeT = 0; this.dir.set(Math.sin(this.yaw), 0, Math.cos(this.yaw)); sfx('horn'); G.shake(0.3); rumble(0.5, 0.4, 200); } }
    else if (this.mode === 'charge') { const nx = p.x + this.dir.x * TK_V * dt, nz = p.z + this.dir.z * TK_V * dt; this.body.position.y = Math.abs(Math.sin(this.t * 14)) * 0.15;
      if (!this.free(nx, nz) || this.modeT > 4) { this.mode = 'skid'; this.modeT = 0; sfx('thud'); G.shake(0.35); burst(v3b.set(p.x, p.y + 0.4, p.z).clone(), { n: 30, color: 0xe8f8ff, speed: 6, life: 0.6, size: 0.5, flat: true }); }
      else { p.x = nx; p.z = nz; if (Math.random() < dt * 30) spawn(v3b.set(p.x, p.y + 0.2, p.z), { x: -this.dir.x * 3, y: 1.5, z: -this.dir.z * 3 }, { color: 0xe8f8ff, life: 0.5, size: 0.45 }); }
      const c = Gl?.cellAt(p.x, p.z, p.y); if (c && Gl.kind(c.R, c.i, c.j) === '~') { const q = Gl.cellPos(c.R, c.i, c.j); p.x = q.x; p.z = q.z; this.cell = c; this.mode = 'founder'; this.modeT = 0; this.took = 0;
        sfx('splash'); sfx('hit'); G.shake(0.6); rumble(0.9, 0.6, 300); burst(q.setY(p.y + 0.5), { n: 60, color: 0xcfefff, speed: 8, life: 1, size: 0.6, up: 4 });
        G.ui.banner('it went through the ice', 'It founders!', 'Hit it now'); G.hintOnce('gliss-guard-open', 'Stuck in the hole: anything hurts it now, a ground pound beside it twice.', 7); }
      else this.touch(2.8, 3.2); }
    else if (this.mode === 'skid') { this.body.position.y = 0; if (this.modeT > 0.9) { this.mode = 'eye'; this.modeT = 0; } }
    else if (this.mode === 'founder') { this.body.position.y = -1.3 + Math.sin(this.t * 3) * 0.12; this.body.rotation.z = Math.sin(this.t * 4) * 0.08;
      if (Math.random() < dt * 8) spawn(v3b.set(p.x + (Math.random() - 0.5) * 3, p.y + 0.2, p.z + (Math.random() - 0.5) * 3), { x: 0, y: 2, z: 0 }, { color: 0xcfefff, life: 0.6, size: 0.4 });
      if (this.modeT > FOUND_T) { this.mode = 'eye'; this.modeT = 0; this.shotT = 1.2; this.body.rotation.z = 0; const c = this.cell; if (c) { const n = Gl.idx(c.R, c.i, c.j); if (c.R.t[n] > 0) c.R.t[n] = 0.001; } // it heaves out and the hole freezes over
        this.ringOut(p.clone(), 0xbfe8ff, 9); sfx('thunder'); } }
    this.pose();
  }
  pose() { const o = this.obj; o.position.copy(this.pos); o.rotation.y = this.yaw; this.glow.scale.setScalar(this.open ? 5 : 0.01); }
  fireAt(pos, r) { if (this.G.level !== 'gliss' || !this.awake || pos.distanceTo(this.hitSphere()) > 2.6 + r) return false; if (this.open) this.hurt(1, pos.clone()); else this.clang(pos.clone()); return true; }
  waterAt(pos, r) { return this.G.level === 'gliss' && this.awake && pos.distanceTo(this.hitSphere()) < 2.6 + r; }
  gust(pl, f) { if (!this.awake || !this.open) return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 9 && (dx * f.x + dz * f.z) / (d || 1) > 0.4) this.hurt(1, this.hitSphere().clone()); }
  pound(q) { if (this.open && Math.hypot(q.x - this.pos.x, q.z - this.pos.z) < 5.5) this.hurt(2, q.clone()); }
  solidHit(pos) { return this.awake && pos.distanceTo(this.hitSphere()) < 2.4; }
  targets(consider, wantFire, wantWater) { if (!this.awake || this.G.level !== 'gliss') return; const k = this.G.spells.kind;
    if (this.open && !wantWater && (wantFire || k === 'ember' || k === 'gale')) consider(this.hitSphere().clone(), 0.6); }
}

// ---------- the module: same hooks as the world modules ----------
export class Guardians {
  constructor(G) { this.G = G; G.state.guard = G.state.guard || {}; this.all = [new Titan(G), new Sentinel(G), new Warden(G), new Leviathan(G), new Thornmother(G), new Shade(G), new Sandwyrm(G), new Thunderhawk(G), new Golem(G), new Choir(G), new Sporeking(G), new Maw(G), new Toad(G), new Rumbleback(G), new Ringhorn(G), new Frostbark(G), new Haywarden(G), new Millwheel(G), new Gloamhound(G), new Ram(G), new Hauler(G), new Daubgiant(G), new CanopyKing(G), new Hornback(G), new Masquer(G), new Tusker(G)]; this.by = Object.fromEntries(this.all.map((g) => [g.id, g])); }
  left() { const l = this.all.filter((g) => !g.dead); return l.length ? `Still to find: ${l.map((g) => g.name.replace(/^the /, 'the ')).join(', ')}` : 'Every guardian rests'; }
  get active() { return this.all.find((g) => g.awake) || null; }
  restore() { for (const g of this.all) g.sleepPose(); }
  update(dt) { for (const g of this.all) g.update(dt); }
  interact() { return null; }
  pound(p, r) { for (const g of this.all) g.pound?.(p, r); }
  gust(pl, f) { for (const g of this.all) g.gust?.(pl, f); }
  fireAt(pos, r) { let hit = false; for (const g of this.all) if (g.fireAt(pos, r)) hit = true; return hit; }
  waterAt(pos, r) { let hit = false; for (const g of this.all) if (g.waterAt?.(pos, r)) hit = true; return hit; }
  solidHit(pos) { return this.all.some((g) => g.solidHit?.(pos)); }
  targets(consider, wantFire, wantWater) { for (const g of this.all) g.targets(consider, wantFire, wantWater); }
}
