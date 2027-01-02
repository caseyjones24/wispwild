// The Furnace: Emberfall's big fight. For a hundred years it kept the whole village warm. Then the fires went out, nobody came to feed it,
// and it got up to look for them. It is not wicked. It is cold, and it is angry about it, so it does not die: beaten, it goes down on its
// knees with its door hanging open and its coals nearly black, and what it needs is a light. Give it one and it sits down for good.
// Every blow hurts it. With its door open each one counts double, and the door opens when it spits coals, or when it is knocked silly:
//   water on the open coals chokes it; so does one of its own coals sent back with the staff; and when it runs at you, a tree, a rock or
//   a stone pillar stops it dead.
// Its moves: one fist after another (one, two, three as it gets angrier), both fists at once (jump the ring), a fan of coals that leaves the
// ground burning, and from two thirds of its strength a charge, and from one third every chimney at once.
import * as THREE from 'three';
import { groundAt, colliders } from './world.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';
import { Gloomling } from './entities.js';
import { furnace, poseFurnace, STACKS } from './shapes.js';

const v = new THREE.Vector3(), v2 = new THREE.Vector3(), HP = 100, SZ = 0.9, RING_V = 10, RING_R = 13, discGeo = new THREE.CircleGeometry(1, 28).rotateX(-Math.PI / 2), rimGeo = new THREE.RingGeometry(0.9, 1, 40).rotateX(-Math.PI / 2), waveGeo = new THREE.RingGeometry(0.86, 1, 56).rotateX(-Math.PI / 2);
const REACH = { fist: 5.4, both: 4.2 };

export class Furnace extends Gloomling {
  constructor(pos, scene, isle, name) {
    super(pos, scene, isle); this.scene = scene; this.name = name; this.sub = 'Nobody\'s fed it in a very long time'; this.hp = this.maxHp = HP; this.girth = 1.9; this.tall = 5; this.mid = 2.6; this.reward = 20; this.fearless = this.chief = this.poise = this.fireproof = this.wetHurts = true;
    this.camOut = 5; this.mode = 'sit'; this.round = 0; this.atkCd = 1; this.att = ''; this.n = 0; this.left = 0; this.helpers = []; this.pools = []; this.marks = []; this.aimAt = pos.clone(); this.ringR = 99; this.awake = false; this.calm = false;
    this.ring = new THREE.Mesh(waveGeo, new THREE.MeshBasicMaterial({ color: 0xffb060, transparent: true, opacity: 0.8, side: THREE.DoubleSide, depthWrite: false })); this.ring.visible = false; this.keep(this.ring);
    this.mark = this.disc(0xff5a20, 0.3); this.rim = this.disc(0xffc070, 0.8, rimGeo); this.mark.visible = this.rim.visible = false;
  }
  keep(m) { m.userData.level = this.obj.userData.level; m.userData.crisp = true; this.scene.add(m); placeNew(m); }
  disc(color, opacity, geo = discGeo) { const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ color, transparent: true, opacity, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 })); this.keep(m); return m; }
  build(g) { this.rig = furnace(); g.add(this.rig.g); g.scale.setScalar(SZ); this.doorK = 0; this.doorWant = 0; this.glow = 0.45; this.armK = 1; }
  get openNow() { return this.doorK > 0.45; }

  // ---- what you do to it
  damage(n, from, G, knock, heavy) {
    if (G.spells.hitKind === 'fire' && this.doorK < 0.5 && this.awake && !this.calm && this.mode !== 'kneel') { n *= 0.35; G.hintOnce('furnace-fire', 'It\'s a furnace. Fire barely bothers it while its door is shut.', 5); }
    if (this.dead || !this.awake) return false; const fire = G.spells.hitKind === 'fire';
    if (this.mode === 'kneel') { if (fire) this.relight(G); else { this.hitT = 0.1; G.hintOnce('feed', 'It\'s beaten. It just needs a light. Give it some Ember.', 6); } return true; }
    const wide = this.openNow; if (this.returned) n = 4; if (wide) n *= 2; this.hp = Math.max(0, this.hp - n); this.hitT = 0.18; sfx(wide ? 'hit' : 'thud', wide ? 1 : 0.6); G.hitStop(wide ? 0.05 : 0.025); G.shake(wide ? 0.25 : 0.1);
    v.set(from.x - this.pos.x, 0, from.z - this.pos.z).setLength(1.5); burst(v.set(this.pos.x + v.x, this.pos.y + 2.2, this.pos.z + v.z), { n: wide ? 20 : 8, color: wide ? 0xffb040 : 0xc8b8a8, speed: 6, life: 0.45, size: 0.45 });
    if (this.hp <= 0) { this.beat(G); return true; } if (this.returned && wide) { this.stagger(G, 3.4, 'Straight back where it came from! It\'s seeing stars. Hit it with everything!'); return true; }
    const r = Math.min(2, Math.floor((1 - this.hp / this.maxHp) * 3)); if (r > this.round) { this.round = r; this.roar(G); } return true;
  }
  ignite() {} freeze(G) { this.drink(G); } blown(G) { if (!this.dead) this.damage(1, G.player.pos, G, 1); } pound() {}
  drink(G) { // water. Only its open mouth minds
    this.soak = 0; if (this.dead || !this.awake || this.mode === 'kneel') return; if (!this.openNow || this.mode === 'down') { this.damage(1, G.player.pos, G, 1); return; }
    burst(v.set(this.pos.x, this.pos.y + 2.8, this.pos.z), { n: 60, color: 0xe8e8f0, speed: 6, life: 1.3, size: 0.9, up: 5 }); sfx('burn'); this.glow = 0.12; this.damage(2, G.player.pos, G, 1); if (this.hp > 0) this.stagger(G, 4, 'You put its fire out! While its door\'s hanging open, everything hurts it twice as much.'); }
  stagger(G, t, text) { this.clear(); this.mode = 'down'; this.mt = t; this.doorWant = 1; this.left = 0; G.slowMo(0.25); G.shake(0.5); sfx('gong', 0.6); if (text) G.hintOnce('furnace-' + text.length, text, 6); }
  clear() { this.mark.visible = this.rim.visible = false; for (const m of this.marks) this.scene.remove(m.o); this.marks.length = 0; }
  roar(G) { // angrier: it stamps, and calls whoever is hiding in the ash
    this.clear(); this.mode = 'wake'; this.mt = 1.5; this.did = false; this.doorWant = 0; this.left = 0; this.atkCd = 0.6; sfx('growl'); sfx('horn', 0.6); const pl = G.player.pos;
    for (const s of this.round === 1 ? [-1, 1] : [-1, 0, 1]) { const a = Math.atan2(this.pos.x - pl.x, this.pos.z - pl.z) + s * 1.1, at = this.pos.clone(); at.x += Math.sin(a) * 4; at.z += Math.cos(a) * 4; at.y = groundAt(at.x, at.z, at.y + 6); if (at.y < -1e8) continue; const g = new Gloomling(at, this.scene, this.isle); g.fearless = true; g.reward = 1; this.helpers.push(g); G.gloomlings.push(g); burst(at, { n: 24, color: 0x5a5058, speed: 5, life: 0.7, size: 0.7, up: 3 }); } }
  beat(G) { this.clear(); this.tidy(); this.mode = 'kneel'; this.kt = 0; this.doorWant = 1; this.glow = 0.07; G.slowMo(0.9); G.shake(0.7); sfx('fall'); sfx('thud'); }
  relight(G) { // the end of the fight, and what it wanted all along
    this.dead = true; this.calm = true; this.mode = 'calm'; this.doorWant = 1; this.ct = 0; sfx('brazier'); sfx('fanfare'); G.shake(0.3); const p = this.pos; burst(v.set(p.x, p.y + 2.6, p.z), { n: 90, color: 0xffb040, speed: 9, life: 1.3, size: 0.6, up: 4 }); this.stand();
    for (let i = 0; i < this.reward; i++) G.motes.add(v2.set(p.x + (Math.random() - 0.5) * 5, p.y + 2.4, p.z + (Math.random() - 0.5) * 5), false); G.ui.call('Ember', 'There you go, big guy. It was never mad at us. It was just cold.', 6); }
  stand() { colliders.push({ x: this.pos.x, z: this.pos.z, r: 1.9, top: this.pos.y + 3.4 }); } // from now on it is part of the place
  settle() { this.dead = this.awake = this.calm = true; this.mode = 'calm'; this.doorWant = 1; this.doorK = 1; this.glow = 1.1; this.yOff = -0.95; this.stand(); } // a save where it has been fed
  tidy() { for (const q of this.pools) this.scene.remove(q.m); this.pools.length = 0; for (const g of this.helpers) if (!g.dead) { g.dead = true; g.obj.visible = false; burst(g.pos, { n: 20, color: 0x5a5058, speed: 5, life: 0.6, size: 0.5 }); } this.helpers.length = 0; }

  // ---- what it does to you
  hurtAt(G, x, z, r, high) { const pl = G.player, p = pl.pos; if (G.peace || pl.iframes > 0 || Math.hypot(p.x - x, p.z - z) > r || p.y > this.pos.y + high || p.y < this.pos.y - 3) return; pl.hurt(v2.set(x, this.pos.y, z), G); }
  point(x, z, r) { const y = groundAt(x, z, this.pos.y + 3), on = y > -1e8; this.mark.visible = this.rim.visible = on; if (!on) return; this.mark.position.set(x, y + 0.12, z); this.rim.position.set(x, y + 0.14, z); this.rim.scale.setScalar(r); this.mark.scale.setScalar(r * (1 - Math.max(0, this.mt) / this.tellT)); }
  pick(G, d) { // a different move each time, coals every third one: that is your chance
    this.n++; const r = this.round, can = d < 7 ? ['fist', 'both'] : ['coals']; if (this.n % 3 === 0) { this.begin(G, 'coals'); return; } if (r > 0 && d > 5) can.push('rush'); if (r > 1) can.push('rain'); const o = can.filter((k) => k !== this.att), k = o.length ? o[Math.floor(Math.random() * o.length)] : can[0]; this.begin(G, k); }
  begin(G, k) { this.att = k; this.mode = 'tell'; const q = 1 - this.round * 0.1; this.tellT = (k === 'fist' ? 0.85 : k === 'both' ? 1.05 : k === 'coals' ? 1.1 : 0.95) * q; this.mt = this.tellT; this.left = k === 'fist' ? this.round : 0; this.doorWant = k === 'coals' ? 1 : 0; this.did = false; this.vol = 0; sfx('growl'); if (k === 'fist') this.armK = -this.armK; }
  slam(G, x, z, r) { const y = groundAt(x, z, this.pos.y + 3); sfx('thud'); sfx('land'); G.shake(0.45); if (y > -1e8) burst(v.set(x, y + 0.3, z), { n: 34, color: 0xc8a888, speed: 8, life: 0.6, size: 0.6, flat: true }); this.hurtAt(G, x, z, r, 1.9); this.mark.visible = this.rim.visible = false; }
  wave(G, x, z) { this.ring.visible = true; this.ring.position.set(x, this.pos.y + 0.25, z); this.ringR = 1.5; this.struck = false; G.hintOnce('chief-ring', 'Jump over the ring!', 4); }
  spit(G) { const p = this.pos, pl = G.player, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1, ux = dx / d, uz = dz / d, n = 3 + this.round, off = (this.vol % 2) * 0.13; sfx('burn'); G.shake(0.25); const from = new THREE.Vector3(p.x + ux * 1.7, p.y + 2.5, p.z + uz * 1.7);
    for (let i = 0; i < n; i++) { const a = (i - (n - 1) / 2) * 0.26 + off, c = Math.cos(a), s = Math.sin(a), r = Math.max(6, d); G.fight.shoot(this, from, v.set(p.x + (ux * c - uz * s) * r, pl.pos.y + 0.7, p.z + (ux * s + uz * c) * r), 13 + this.round, 0xff8a3a, 0.22); G.fight.shots[G.fight.shots.length - 1].end = (q) => this.scorch(q, 1.5); } }
  scorch(q, r) { const y = groundAt(q.x, q.z, q.y + 2); if (y < -1e8 || this.dead || this.mode === 'kneel' || this.pools.length > 13) return; const m = this.disc(0xff7a2a, 0.5); m.position.set(q.x, y + 0.1, q.z); m.scale.setScalar(r); this.pools.push({ m, t: 3.4 }); }
  drop(G) { // one burning brick out of a chimney
    const pl = G.player, k = 0.5 + Math.random() * 0.4, a = Math.random() * 6.283, r = this.vol % 2 ? 0 : 2 + Math.random() * 3.5, x = pl.pos.x + pl.vel.x * k + Math.cos(a) * r, z = pl.pos.z + pl.vel.z * k + Math.sin(a) * r, y = groundAt(x, z, pl.pos.y + 3); const S = STACKS[this.vol % 3]; burst(this.obj.localToWorld(v.set(S[0], 4.3 + S[2], S[1])), { n: 12, color: 0xff8a3a, speed: 5, life: 0.5, size: 0.6, up: 9 }); if (y < -1e8) return;
    const o = this.disc(0xff5a20, 0.34); o.position.set(x, y + 0.12, z); this.marks.push({ o, t: 1.15 }); G.fight.shoot(this, new THREE.Vector3(x + 2, y + 17, z + 2), v.set(x, y, z), 15, 0xff8a3a); G.fight.shots[G.fight.shots.length - 1].end = (q) => this.scorch(q, 1.3); }

  think(dt, G) {
    const p = this.pos, pl = G.player, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 0.01, ux = dx / d, uz = dz / d, face = Math.atan2(ux, uz), yaw = this.obj.rotation.y; this.mt -= dt; this.atkCd -= dt;
    const turn = (sp) => { const e = Math.atan2(Math.sin(face - yaw), Math.cos(face - yaw)); this.obj.rotation.y = yaw + Math.max(-sp * dt, Math.min(sp * dt, e)); }, fx = Math.sin(this.obj.rotation.y), fz = Math.cos(this.obj.rotation.y), m = this.mode, a = this.att;
    if (this.glow < 0.45 + this.round * 0.25) this.glow += dt * 0.25;
    if (m === 'wake') { turn(4); if (this.mt < 0.75 && !this.did) { this.did = true; sfx('horn'); this.slam(G, p.x, p.z, 0); this.wave(G, p.x, p.z); } if (this.mt <= 0) { this.mode = 'stalk'; this.atkCd = 0.5; } return; }
    if (m === 'down') { if (this.mt <= 0) { this.mode = 'stalk'; this.doorWant = 0; this.atkCd = 0.5; } return; }
    if (m === 'rest') { if (this.mt <= 0) { this.mode = 'stalk'; this.doorWant = 0; this.atkCd = 0.9 - this.round * 0.25; } return; }
    if (m === 'tell') {
      if (a === 'fist') { if (this.mt > 0.26) { turn(5); const r = Math.min(d, REACH.fist); this.aimAt.set(p.x + ux * r, p.y, p.z + uz * r); } this.point(this.aimAt.x, this.aimAt.z, 2.4); }
      else if (a === 'both') { if (this.mt > 0.3) { turn(3); this.aimAt.set(p.x + fx * REACH.both, p.y, p.z + fz * REACH.both); } this.point(this.aimAt.x, this.aimAt.z, 3.1); }
      else turn(a === 'rush' ? (this.mt > 0.25 ? 6 : 0) : 4);
      if (a === 'coals') { G.hintOnce('sp-ash', 'Its door\'s open! Hit it now, or throw water on those coals.', 7); if (Math.random() < dt * 40) spawn(v.set(p.x + fx * 2.6 + (Math.random() - 0.5) * 2, p.y + 2 + Math.random() * 2, p.z + fz * 2.6 + (Math.random() - 0.5) * 2), { x: -fx * 5, y: 0.5, z: -fz * 5 }, { color: 0xffa040, life: 0.4, size: 0.45 }); }
      if (this.mt > 0) return;
      if (a === 'fist') { this.mode = 'hit'; this.mt = this.left > 0 ? 0.42 : 0.95; this.slam(G, this.aimAt.x, this.aimAt.z, 2.5); } else if (a === 'both') { this.mode = 'hit'; this.mt = 1.15; this.slam(G, this.aimAt.x, this.aimAt.z, 3.2); this.wave(G, this.aimAt.x, this.aimAt.z); }
      else if (a === 'coals') { this.mode = 'spit'; this.mt = 0; } else if (a === 'rain') { this.mode = 'rain'; this.mt = 0; sfx('burn'); } else { this.mode = 'rush'; this.mt = 1.9; this.lunge.set(fx, 0, fz); sfx('dodge'); G.hintOnce('rush', 'Get something solid between you and it. A tree or a Terra pillar will do.', 7); } return; }
    if (m === 'hit') { if (this.mt > 0) return; if (this.left > 0) { this.left--; this.armK = -this.armK; this.mode = 'tell'; this.tellT = this.mt = 0.5; return; } this.mode = 'rest'; this.mt = 0.35; return; }
    if (m === 'spit') { turn(2.5); if (this.mt <= 0) { if (this.vol > this.round) { this.mode = 'rest'; this.mt = 1.5; return; } this.spit(G); this.vol++; this.mt = 0.62; } return; }
    if (m === 'rain') { turn(2); if (this.mt <= 0) { if (this.vol >= 9) { this.mode = 'rest'; this.mt = 1; this.doorWant = 1; return; } this.drop(G); this.vol++; this.mt = 0.3; } return; }
    if (m === 'rush') { const e = Math.max(-0.7 * dt, Math.min(0.7 * dt, Math.atan2(Math.sin(face - yaw), Math.cos(face - yaw)))); this.obj.rotation.y = yaw + e; const sp = (12 + this.round * 1.5) * dt, nx = p.x + fx * sp, nz = p.z + fz * sp, y = groundAt(nx, nz, p.y + 1.5); if (Math.random() < dt * 40) burst(v.set(p.x - fx, p.y + 0.3, p.z - fz), { n: 3, color: 0xb8a898, speed: 3, life: 0.6, size: 0.6 }); if (Math.floor(this.mt * 5) !== Math.floor((this.mt + dt) * 5)) { G.shake(0.18); sfx('thud', 0.5); }
      this.hurtAt(G, p.x + fx, p.z + fz, this.girth + 0.7, 3.6); if (y < -1e8 || y < p.y - 2.5 || this.mt <= 0) { this.mode = 'rest'; this.mt = 0.9; return; } p.set(nx, y, nz); if (this.bonk(G)) { p.x -= fx * 0.6; p.z -= fz * 0.6; G.shake(0.7); sfx('fall'); this.stagger(G, 4, 'It ran right into that! Hit it while it\'s seeing stars!'); } return; }
    turn(2.6); if (d > 4.6) this.step(ux, uz, dt, G, 2.6 + this.round * 0.5); if (this.atkCd <= 0 && d < 20 && !G.peace) this.pick(G, d);
  }
  apart() { // it does not walk through trees and rocks (only when it is running does it forget them)
    if (this.mode === 'rush') return; const p = this.pos; for (const c of colliders) if (!c.camOnly && p.y + 0.5 < c.top && p.y + 2 > (c.bottom ?? -1e9)) { const dx = p.x - c.x, dz = p.z - c.z, r = c.r + this.girth, d = Math.hypot(dx, dz); if (d < r && d > 0.01) { const x = c.x + dx / d * r, z = c.z + dz / d * r, y = groundAt(x, z, p.y + 1.5); if (y > -1e8) p.set(x, y, z); } } }
  update(dt, G) {
    if (this.dead && !this.calm) return; const p = this.pos, pl = G.player; this.t += dt; this.hitT -= dt; this.soak = 0;
    for (let i = this.pools.length - 1; i >= 0; i--) { const q = this.pools[i], m = q.m; q.t -= dt; m.material.opacity = 0.5 * Math.min(1, q.t); if (Math.random() < dt * 14) spawn(v.set(m.position.x + (Math.random() - 0.5) * 2, m.position.y + 0.1, m.position.z + (Math.random() - 0.5) * 2), { x: 0, y: 2.6, z: 0 }, { color: 0xff8a3a, life: 0.5, size: 0.5 }); if (pl.grounded && !G.peace && pl.iframes <= 0 && Math.hypot(pl.pos.x - m.position.x, pl.pos.z - m.position.z) < m.scale.x * 0.85 && Math.abs(pl.pos.y - m.position.y) < 1) pl.hurt(m.position, G); if (q.t <= 0) { this.scene.remove(m); this.pools.splice(i, 1); } }
    for (let i = this.marks.length - 1; i >= 0; i--) { const q = this.marks[i]; q.t -= dt; q.o.scale.setScalar(1.7 * (1 - Math.max(0, q.t) / 1.15) + 0.2); if (q.t <= 0) { this.scene.remove(q.o); this.marks.splice(i, 1); } }
    if (this.ring.visible) { this.ringR += RING_V * dt; const R = this.ringR, q = this.ring.position; this.ring.scale.setScalar(R); this.ring.material.opacity = 0.85 * (1 - R / RING_R); const e = Math.hypot(pl.pos.x - q.x, pl.pos.z - q.z); if (!this.struck && !G.peace && Math.abs(e - R) < 0.7 && pl.pos.y - groundAt(pl.pos.x, pl.pos.z, pl.pos.y + 1) < 0.7 && Math.abs(pl.pos.y - q.y) < 3 && pl.iframes <= 0) { this.struck = true; pl.hurt(q, G); } if (R > RING_R) this.ring.visible = false; }
    const gy = groundAt(p.x, p.z, p.y + 1.5); if (gy > -1e8) p.y = gy;
    if (this.calm) { this.ct = (this.ct || 0) + dt; this.glow += (1.1 - this.glow) * Math.min(1, dt * 1.5); }
    else if (!this.awake) { this.mode = 'sit'; this.glow = 0.2; }
    else if (this.mode === 'kneel') { this.kt += dt; this.glow = 0.05 + 0.03 * Math.sin(this.t * 3); if (this.kt > 1.6 && !this.asked) { this.asked = true; G.ui.call('Ember', 'Wait, look at its coals. It\'s almost out. I think it\'s freezing. Let me at it!', 6); } if (this.kt > 9) { this.kt = 2; G.ui.hint('Give it some Ember', 5); } }
    else { if (this.mode === 'sit') { this.mode = 'wake'; this.mt = 1.7; this.did = false; } this.think(dt, G); this.apart();
      const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz); if (d < this.girth + 0.35 && d > 0.01 && pl.pos.y < p.y + 4 && pl.pos.y > p.y - 1.5) { pl.pos.x = p.x + dx / d * (this.girth + 0.35); pl.pos.z = p.z + dz / d * (this.girth + 0.35); }
      if (Math.hypot(pl.pos.x - this.home.x, pl.pos.z - this.home.z) > 46) { this.hp = this.maxHp; this.round = 0; this.awake = false; this.doorWant = 0; this.clear(); this.tidy(); this.ring.visible = false; p.copy(this.home); } } // you left: it sits down again
    if (Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z) < 70) { const q = this.calm ? 0.5 : this.mode === 'kneel' || !this.awake ? 0.12 : 1; if (Math.random() < dt * 9 * q) { const S = STACKS[Math.floor(Math.random() * 3)]; spawn(this.obj.localToWorld(v.set(S[0], 4.4 + S[2], S[1])), { x: 0.5, y: 2.2, z: 0 }, { color: this.calm ? 0xcfc8c8 : 0x6a6268, life: 2.2, size: 1.1 }); } }
    this.pose(dt);
  }
  pose(dt) { poseFurnace(this, dt); }
}
