// The Hush: the thing that swallowed the light, on top of Hushpeak. The fight asks for what each isle taught, one after another, and a faint
// puts you back at the start of the part you had reached (`phase`):
//   0 Emberfall   it floats out of reach and never looks up: ride a haystack's hot air over it and come down on its crown
//   1 Mistmere    it drops and rolls at you: water, then wind, freezes it solid, and anything shatters the ice
//   2 Galecrest   it flees into the sky among bells: a tune long enough ends on the Hush itself
//   3 Duskmoor    it puts out every light there is. Then the isles you woke send theirs (`last`, a Glim), and you take them to it
// The last of it is caught in mid-air (fall.js), and what is left is a hand. On the way up the spire it hunts you: it circles below, growls, and
// bites up out of the rock where you stand (`hunt`).
// Bells also hang up the north side of the spire, a second way to the top beside the seed pads.
import * as THREE from 'three';
import { P, groundAt, ARENA_R } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn, GLOW } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomling, Gloomwing, gloomMat, sootGeo, sulkEye } from './entities.js';
import { makeBell } from './peal.js';
import { Glim } from './glim.js';
import { Fall } from './fall.js';
import { Land } from './land.js';
import { egg, tube, Sculpt } from './beasts.js';

const v = new THREE.Vector3(), orbGeo = new THREE.SphereGeometry(0.5, 12, 9), ringGeo = new THREE.TorusGeometry(1, 0.035, 5, 48), NEEDS = [2, 3, 2, 1], TUNES = [5, 7], LIGHTS = 70;
const SENT = [0xff9a40, 0x6ac0ff, 0xdff8ff, 0xc89aff, 0xffd98a]; // Emberfall, Mistmere, Galecrest, Duskmoor, home
export class Hush extends Gloomling {
  constructor(G) {
    const pos = P('arena', 0, 0); super(pos, G.scene, 'hush'); this.G = G; this.scene = G.scene; this.base = pos.clone(); this.boss = true; this.fearless = true; this.girth = 2.6; this.maxHp = this.hp = 8; this.state = 'sleep'; this.phase = 0; this.hits = 0; this.mode = 'stalk'; this.mt = 2; this.orbT = 2; this.ringT = 5; this.addT = 6; this.orbs = []; this.rings = []; this.size = 1; this.sq = 1; this.safeT = 0; this.pos.y += 7; this.ice.scale.setScalar(3.6); this.ice.position.y = 0;
    this.stacks = [0.5, 2.6, 4.7].map((a) => { const q = G.hot.stack(P('arena', Math.cos(a) * 9.5, Math.sin(a) * 9.5), 'l', 27, true); q.lv = 'hush'; q.pf = G.platforms[G.platforms.length - 1]; return q; });
    const mat = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })), h = P('hush', 0, 0), ring = (n, r, a0, a1, y0, y1, c) => Array.from({ length: n }, (_, i) => { const a = (a0 + (a1 - a0) * i / (n - 1)) * Math.PI / 180; return makeBell(G.scene, mat, new THREE.Vector3(c.x + Math.cos(a) * r, y0 + (y1 - y0) * i / (n - 1), c.z + Math.sin(a) * r), i, '', 0); });
    this.climb = { bells: ring(7, 35, 196, 330, h.y + 9, this.base.y + 7, h), great: null };
    this.sky = { bells: ring(10, 19, 0, 360 * 0.9, this.base.y + 8, this.base.y + 17, this.base), great: { great: true, pos: this.pos, ring: 0 }, hit: (n) => this.rung(n) }; for (const b of this.sky.bells) b.obj.visible = false;
    const lights = []; for (let i = 0; i < 100; i++) { const a = i * 2.39996, r = 5 + Math.sqrt(i / 100) * (ARENA_R - 7), x = this.base.x + Math.cos(a) * r, z = this.base.z + Math.sin(a) * r; lights.push({ home: new THREE.Vector3(x, groundAt(x, z, this.base.y + 3) + 1.1, z), col: SENT[i % 5] }); }
    this.last = new Glim(G, { lv: 'hush', c: this.base.clone(), need: LIGHTS, lights });
  }
  // ----- on the way up: it is under you -----
  hunt(dt, pl) {
    const G = this.G, h = this.hn ||= { t: 9, m: 'prowl', at: new THREE.Vector3(), k: 0, hit: false }, p = this.pos, c = this.base, q = pl.pos; if (!this.shadow) { this.shadow = new THREE.Mesh(new THREE.CircleGeometry(1, 30).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x6a2ad0, transparent: true, opacity: 0.5, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 })); this.shadow.userData.level = 'hush'; this.shadow.userData.crisp = true; this.scene.add(this.shadow); }
    const calm = !pl.grounded && h.m === 'prowl' || G.hang || G.peal.zip || G.ui.dialogueActive() || G.camView || q.y > c.y - 6 || Math.hypot(q.x - c.x, q.z - c.z) < 12 && q.y > c.y - 14; this.shadow.visible = h.m === 'tell'; h.t -= dt;
    if (h.m === 'prowl') { const a = this.t * 0.55, r = 46; p.x += (c.x + Math.cos(a) * r - p.x) * Math.min(1, dt * 1.5); p.z += (c.z + Math.sin(a) * r - p.z) * Math.min(1, dt * 1.5); p.y += (q.y - 8 + Math.sin(this.t) * 2 - p.y) * Math.min(1, dt * 1.5); if (h.t <= 0 && !calm) { h.m = 'tell'; h.t = 1.15; h.at.copy(q); sfx('growl', 1); G.shake(0.25); rumble(0.5, 0.2, 400); if (!this.told) { this.told = 1; G.ui.call('Ember', 'It\'s right under us! Move!', 3); } } return; }
    if (h.m === 'tell') { if (h.t > 0.5 && pl.grounded) h.at.lerp(q, Math.min(1, dt * 4)); this.shadow.position.copy(h.at).y += 0.12; this.shadow.scale.setScalar(2.9 * (1.15 - h.t) + 0.6); p.set(h.at.x, h.at.y - 11, h.at.z); if (Math.random() < dt * 50) spawn(v.set(h.at.x + (Math.random() - 0.5) * 4, h.at.y + 0.1, h.at.z + (Math.random() - 0.5) * 4), { x: 0, y: 4, z: 0 }, { color: 0x9a8aa8, life: 0.5, size: 0.4, gravity: 9 }); if (h.t <= 0) { h.m = 'bite'; h.t = 0.85; h.hit = false; sfx('thud'); sfx('terra'); G.shake(0.6); rumble(1, 0.5, 300); burst(h.at, { n: 60, color: 0x8a7aa0, speed: 11, life: 0.8, size: 0.7, up: 5 }); } return; }
    const k = 1 - h.t / 0.85; p.set(h.at.x, h.at.y - 6 + Math.sin(k * Math.PI) * 8, h.at.z); if (!h.hit && k < 0.6 && !G.peace && Math.hypot(q.x - p.x, q.z - p.z) < 3 && Math.abs(q.y - p.y) < 4.2) { h.hit = true; pl.hurt(p, G); const dx = c.x - q.x, dz = c.z - q.z, d = Math.hypot(dx, dz) || 1; Land.fling(pl, dx / d * 6, 17, dz / d * 6); } if (h.t <= 0) { h.m = 'prowl'; h.t = 5.2 + Math.random() * 2; }
  }
  // ----- the last of it -----
  drop() { // it goes straight up with what light it has left, and you go after it
    const G = this.G, pl = G.player, s = this; this.falling = true; this.last.giveAll(); this.daybreak(); this.clear(); for (const g of G.gloomlings) if (g.add && !g.dead) g.die(G, true); G.loss.gloom = 0.45; this.core.visible = true; this.ice.visible = false; this.body.visible = true;
    this.dive = new Fall(G, { at: this.base.clone().add(new THREE.Vector3(0, 330, 0)), low: this.base.y + 60, hits: 3, foe: (p, t) => { s.pos.copy(p); s.obj.position.copy(p); s.obj.rotation.set(Math.sin(t * 2) * 0.35, t * 2.3, Math.cos(t * 1.6) * 0.35); s.core.position.y = 2.5; s.core.scale.setScalar(0.9 + s.dive.n * 0.35 + Math.sin(t * 7) * 0.08); s.coreGlow.scale.setScalar(12); s.obj.scale.setScalar(1.25 - s.dive.n * 0.24); s.body.material.emissive.setHex(s.dive.gap > 38.5 ? 0xb09af0 : 0x3a2468); }, hit: (n) => { if (n < 3) G.ui.call('Ember', n === 1 ? 'Got it! It\'s coming apart! Again!' : 'One more! Get it one more time!', 2.5); }, done: () => s.landed3() });
    G.ui.call('Ember', 'It\'s getting away! Jump!', 3); G.ui.flash(0.6, '#fff3d0'); this.dive.start();
  }
  landed3() { const G = this.G, pl = G.player, b = this.base; G.loss.gloom = 0; this.falling = false; this.coreGlow.scale.setScalar(6); this.obj.rotation.set(0, 0, 0); this.obj.scale.setScalar(1); this.pos.copy(b).y += 4; pl.teleport(v.set(b.x, b.y + 5, b.z + 7).clone(), Math.PI); G.snapCamera(); this.end(); }
  showHand() { // what was in the middle of it: a left hand, open, on its back
    if (this.hand) return; const s = new Sculpt(), g = this.hand = new THREE.Group(), C = 0x2a2140; s.add(egg(1.25, 0.5, 1.4, null, 26), C); [[-0.95, 1.5], [-0.33, 1.85], [0.33, 1.75], [0.92, 1.3]].forEach(([x, l]) => s.add(tube([[x * 0.8, 0, 0.7], [x, 0.18, 1 + l * 0.5], [x * 1.02, 0.6, 1 + l * 0.95], [x * 0.95, 1, 1 + l]], [0.36, 0.31, 0.26, 0.2], 12, 18), C)); s.add(tube([[1, 0, -0.3], [1.7, 0.15, 0.2], [2, 0.6, 0.6]], [0.42, 0.34, 0.24], 12, 14), C); s.add(tube([[0, 0, -1], [0, 0.05, -1.9], [0, 0.3, -2.5]], [0.72, 0.6, 0.12], 14, 12), C); s.mesh(gloomMat({ color: 0x3a2f58, emissive: 0x1a1030 }), g); g.position.set(this.base.x + 3.4, 0, this.base.z + 5.5); g.position.y = groundAt(g.position.x, g.position.z, this.base.y + 3) + 0.4; g.rotation.y = 2.5; g.userData.level = 'hush'; this.scene.add(g); }
  get belfry() { return this.dead || this.state === 'sleep' ? this.climb : this.phase === 2 ? this.sky : null; } // no way off by accident while it is awake
  build(g) {
    this.body = new THREE.Mesh(sootGeo(2.6, [[1.4, 0.1, 2.3, 0.5], [3.5, 0.55, 1.7, 0.45], [5.8, 0.55, 1.7, 0.45], [2.6, 0.95, 1.2, 0.4], [0.5, 0.95, 1.2, 0.4], [4.7, 0.9, 1.4, 0.4]], 0.9), gloomMat({ color: 0x1c142c, emissive: 0x150c28 })); this.body.castShadow = true; g.add(this.body);
    this.core = new THREE.Mesh(new THREE.IcosahedronGeometry(1.1, 2), new THREE.MeshBasicMaterial({ color: 0xffd27a })); g.add(this.core); this.coreGlow = glowSprite(0xffc060, 6, 0.8); this.core.add(this.coreGlow);
    const em = new THREE.MeshBasicMaterial({ color: 0xf2ecff }); this.eyes = []; for (const s of [-1, 1]) { const e = new THREE.Mesh(sulkEye(0.44, s, 0.2, 0.5), em); e.position.set(s * 0.95, 0.55, 2.3); g.add(e); this.eyes.push(e); }
    this.shroud = new THREE.Sprite(new THREE.SpriteMaterial({ map: GLOW.tex, color: 0x000000, transparent: true, opacity: 0.6, depthWrite: false })); this.shroud.scale.setScalar(13); g.add(this.shroud);
  }
  die() {} pose() {} landed() {}
  freeze(G) { if (this.wary > 0 || this.phase !== 1 || this.state !== 'fight' || this.frozen > 0) return; this.frozen = 5; this.soak = 0; this.ice.visible = true; sfx('ice'); G.shake(0.3); burst(this.pos, { n: 60, color: 0xdff6ff, speed: 9, life: 0.8, size: 0.6 }); }
  damage(n, from, G) {
    if (this.dead || this.state !== 'fight') return false; if (this.phase === 1 && this.frozen > 0) { this.frozen = 0; this.ice.visible = false; burst(this.pos, { n: 90, color: 0xdff6ff, speed: 14, life: 1, size: 0.7 }); sfx('ice'); this.hurtIt(); return true; }
    if (this.phase < 3 && this.hitT <= 0.1) { this.chips = (this.chips || 0) + n; if (this.chips >= 16) { this.chips = 0; this.hurtIt(); return true; } }
    if (this.hitT <= 0) { this.hitT = 0.12; sfx('hit', 0.7); burst(v.copy(this.pos), { n: 8, color: 0x9a86d0, speed: 5, life: 0.3, size: 0.35 }); if (this.phase === 0) G.hintOnce('hush-up', 'It isn\'t paying you any attention. You\'ll need to get above it.', 5); } return false;
  }
  hurtIt() { // a blow that counts
    const G = this.G; this.hits++; this.hp--; this.hitT = 0.5; sfx('hit'); sfx('heart'); G.hitStop(0.12); G.slowMo(0.25); G.shake(0.6); rumble(1, 0.8, 350); burst(this.pos, { n: 70, color: 0xffd27a, speed: 13, life: 1, size: 0.7 });
    if (this.phase === 3) { this.drop(); return; } if (this.hits < NEEDS[this.phase]) { this.mode = 'stalk'; this.mt = this.phase === 1 ? 0.5 : 2.4; this.wary = 1 + this.hits; this.ringT = 1.2; return; }
    this.hits = 0; this.phase++; this.enter();
  }
  enter() { // the start of a part, after a hit or after a faint
    const G = this.G; this.mode = 'stalk'; this.mt = 2.5; this.orbT = 3; this.ringT = 4; this.soak = this.frozen = this.wary = 0; this.ice.visible = false; this.clear(); for (const b of this.sky.bells) b.obj.visible = this.phase === 2; this.sky.great.ring = 0;
    if (this.phase === 1) { sfx('thud'); G.shake(0.7); } if (this.phase === 2) { sfx('gust'); for (const b of this.sky.bells) burst(b.pos, { n: 14, color: 0xffe2a0, speed: 5, life: 0.7, size: 0.4 }); }
    if (this.phase === 3) this.nightfall();
  }
  nightfall() { const G = this.G; this.night = true; this.nightT = 0; this.addT = 9; this.moor = this.moor || G.glim; G.glim = this.last; this.last.start(3.2); for (const q of this.stacks) if (q.on) G.hot.out(q); sfx('thunder'); G.ui.flash(1.2, '#05030c'); G.shake(0.8); G.ui.banner('', 'It puts out every light', ''); }
  daybreak() { const G = this.G; this.night = false; if (this.moor) { this.last.boost(0, true); G.glim = this.moor; } }
  end() { // you carried them all the way
    const G = this.G, pl = G.player; this.dead = true; this.showHand(); Object.assign(pl, { grounded: false, standingOn: null, launched: true, airT: 0.1, coyote: 0 }); pl.vel.set(0, 20, 0); G.onHushDefeated(this);
  }
  rung(n) { // the bell at the end of the tune is the Hush
    const G = this.G, pl = G.player; v.set(pl.pos.x - this.pos.x, 0, pl.pos.z - this.pos.z).normalize(); pl.vel.copy(v).multiplyScalar(9); G.peal.drop(12, 1); G.peal.chain.length = 0;
    if (n >= TUNES[Math.min(1, this.hits)]) this.hurtIt(); else { this.hitT = 0.2; sfx('clang'); G.ui.hint('It barely felt that. A longer tune would hit it harder.', 4); }
  }
  reset(G) { if (this.dead || this.state === 'sleep') return; this.state = 'sleep'; this.hits = 0; this.hp = this.maxHp - NEEDS.slice(0, this.phase).reduce((a, c) => a + c, 0); this.clear(); this.frozen = this.soak = 0; this.ice.visible = false; for (const b of this.sky.bells) b.obj.visible = false; if (this.night) { this.last.stop(); this.daybreak(); } }
  clear() { for (const o of this.orbs) this.scene.remove(o.mesh); for (const r of this.rings) this.scene.remove(r.mesh); this.orbs = []; this.rings = []; }
  ringOut() { const m = new THREE.Mesh(ringGeo, new THREE.MeshBasicMaterial({ color: 0x8a5cf0 })); m.rotation.x = Math.PI / 2; m.position.set(this.pos.x, this.base.y + 0.35, this.pos.z); this.scene.add(m); this.rings.push({ mesh: m, x: this.pos.x, z: this.pos.z, r: 1.5, hit: false }); sfx('terra'); }
  orb(sp) { const pl = this.G.player, m = new THREE.Mesh(orbGeo, new THREE.MeshBasicMaterial({ color: 0x2a1650 })); m.add(glowSprite(0x8a5cf0, 3, 0.7)); this.scene.add(m); const from = this.pos.clone(), to = new THREE.Vector3(pl.pos.x + pl.vel.x * 0.4, pl.pos.y + 1, pl.pos.z + pl.vel.z * 0.4); this.orbs.push({ mesh: m, pos: from, vel: to.sub(from).normalize().multiplyScalar(sp), life: 4 }); sfx('tide', 0.6); }

  update(dt, G) {
    if (this.dead || this.falling) { this.last.update(dt); if (this.hand) this.hand.rotation.z = Math.sin(this.t += dt) * 0.03; return; } if (this.shadow && this.state !== 'sleep') this.shadow.visible = false; if (G.level !== 'hush') { this.reset(G); return; }
    this.t += dt; this.hitT -= dt; const pl = G.player, p = this.pos, b = this.base, dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1, out = Math.hypot(pl.pos.x - b.x, pl.pos.z - b.z), on = out < ARENA_R + 3 && pl.pos.y > b.y - 4, awake = on && !G.peace, soak = this.soak; this.vel.set(0, 0, 0); this.air = false; this.stun = 0;
    const to = (x, y, z, k) => { p.x += (x - p.x) * Math.min(1, dt * k); p.y += (y - p.y) * Math.min(1, dt * k); p.z += (z - p.z) * Math.min(1, dt * k); }; let spin = Math.atan2(dx, dz), size = 1;
    if (this.state === 'sleep') { if (!on && !G.peace) this.hunt(dt, pl); else { if (this.shadow) this.shadow.visible = false; to(b.x, b.y + 7, b.z, 2); } if (awake && pl.grounded) { this.state = 'fight'; G.onHushWakes(this.phase); this.enter(); } }
    else if (this.phase === 0) { to(b.x + Math.cos(this.t * 0.4) * 4, b.y + 9.5 + Math.sin(this.t * 1.3) * 0.5, b.z + Math.sin(this.t * 0.4) * 4, 2); this.shoot(dt, awake, 2.4 - this.hits * 0.6, 12); if ((this.ringT -= dt) <= 0) { this.ringT = 6 - this.hits; this.ringOut(); }
      if (pl.vel.y < 1 && d < 3.7 && pl.pos.y > p.y + 0.4 && pl.pos.y < p.y + 4 && this.hitT < 0.1) { pl.pound = 0; pl.vel.set(dx / d * 7, 17, dz / d * 7); pl.launched = true; pl.gliding = false; this.hurtIt(); } }
    else if (this.phase === 1) { const fl = groundAt(p.x, p.z, b.y + 4), y = (fl > -1e8 ? fl : b.y) + 2.2; this.mt -= dt;
      if (this.frozen > 0) { p.y += (y - p.y) * Math.min(1, dt * 9); if ((this.frozen -= dt) <= 0) { this.ice.visible = false; this.mode = 'stalk'; this.mt = 1.2; sfx('ice'); } spin = this.obj.rotation.y; }
      else { if (this.wary > 0) this.soak = 0; /* just shattered: it shakes water off until it has charged */ const slow = this.soak > 0 ? 0.5 : 1; this.soak = Math.max(0, this.soak - dt); let sp = 0;
        if (this.mode === 'stalk') { sp = 5.5; this.dir = { x: dx / d, z: dz / d }; if (this.mt <= 0) { this.mode = 'tell'; this.mt = 0.85; sfx('growl', 0.8); } } else if (this.mode === 'tell') { size = 1.12 + Math.sin(this.t * 40) * 0.05; if (this.mt > 0.18) this.dir = { x: dx / d, z: dz / d }; if (this.mt <= 0) { this.mode = 'charge'; this.mt = 1.5; sfx('dodge'); G.shake(0.2); } }
        else if (this.mode === 'charge') { sp = 25; if (Math.random() < dt * 50) spawn(v.set(p.x, p.y - 1.6, p.z), { x: 0, y: 2, z: 0 }, { color: 0x8a5cf0, life: 0.5, size: 0.8 }); const c = G.arenaCover.find((q) => Math.hypot(p.x + this.dir.x - q.x, p.z + this.dir.z - q.z) < q.r + 2); if (c || this.mt <= 0) { this.wary = Math.max(0, (this.wary || 0) - 1); this.mode = 'rest'; this.mt = this.wary ? 0.25 : c ? 2.6 : 1; if (c) { sfx('thud'); G.shake(0.5); this.hitT = 0.2; } } } else if (this.mt <= 0) { this.mode = 'stalk'; this.mt = this.wary ? 0.2 : 1.8 - this.hits * 0.4; }
        const nx = p.x + (this.dir?.x || 0) * sp * slow * dt, nz = p.z + (this.dir?.z || 0) * sp * slow * dt; if (Math.hypot(nx - b.x, nz - b.z) < ARENA_R - 3) { p.x = nx; p.z = nz; } else if (this.mode === 'charge') { this.wary = Math.max(0, (this.wary || 0) - 1); this.mode = 'rest'; this.mt = this.wary ? 0.25 : 1; } p.y += (y + (this.mode === 'stalk' ? Math.abs(Math.sin(this.t * 7)) * 0.4 : 0) - p.y) * Math.min(1, dt * 9);
        if (awake && this.mode !== 'rest' && d < 3 && Math.abs(pl.pos.y - p.y + 1) < 2.8) pl.hurt(p, G); if (soak > 0 && Math.random() < dt * 20) spawn(v.set(p.x + (Math.random() - 0.5) * 4, p.y + 1, p.z + (Math.random() - 0.5) * 4), { x: 0, y: -1, z: 0 }, { color: 0x8fd0ff, life: 0.5, size: 0.4, gravity: 9 }); } }
    else if (this.phase === 2) { to(b.x, b.y + 21 + Math.sin(this.t) * 0.7, b.z, 2); this.shoot(dt, awake && !G.peal.zip, 3.2, 14); if ((this.ringT -= dt) <= 0 && pl.grounded) { this.ringT = 6; this.ringOut(); } }
    else { this.nightT += dt; size = 1.75; const y = b.y + 3.6, sp = Math.min(5.6, 1 + this.nightT * 0.2), g = this.last, big = g.comet; if (this.nightT > 3) { const s = big ? -3 : sp, nx = p.x + dx / d * s * dt, nz = p.z + dz / d * s * dt; if (Math.hypot(nx - b.x, nz - b.z) < ARENA_R - 4) { p.x = nx; p.z = nz; } } p.y += (y - p.y) * Math.min(1, dt * 3); if (big) size = 1.45 + Math.sin(this.t * 34) * 0.04;
      if (this.nightT > 6) this.shoot(dt, awake && !big, 4.2, 11); if (this.nightT > 4 && (this.addT -= dt) <= 0 && awake) { this.addT = 14; this.adds(); }
      if (d < 4.6 && Math.abs(pl.pos.y - p.y + 2.5) < 5.5) { if (big) { this.hurtIt(); return; } if (awake && this.nightT > 3) pl.hurt(p, G); } }
    if (this.phase !== 1) this.soak = 0;
    if (this.state === 'fight' && pl.pos.y < b.y - 7 && !G.peace) { const k = (ARENA_R - 6) / (out || 1); pl.teleport(v.set(b.x + (pl.pos.x - b.x) * k, b.y + 2, b.z + (pl.pos.z - b.z) * k).clone(), pl.yaw); pl.iframes = 0; pl.hurt(p, G); pl.vel.set(0, 6, 0); G.ui.hint('The wisps catch you.', 3); sfx('wisp'); } // off the edge: back up for a heart (or some lights), not the whole climb
    // looks
    this.size += (size - this.size) * Math.min(1, dt * 6); this.obj.scale.setScalar(this.size); this.core.position.y = this.phase === 0 ? 2.25 : this.phase === 2 ? -2.2 : 0; this.core.visible = this.phase === 0 || this.phase === 2 || this.hitT > 0; this.core.scale.setScalar(0.75 + Math.sin(this.t * 6) * 0.08); this.body.visible = !(this.hitT > 0.1 && Math.floor(this.t * 24) % 2); const L = this.sky.great; L.ring = Math.max(0, L.ring - dt);
    this.obj.position.copy(p); this.obj.rotation.y = spin; this.body.rotation.x = this.mode === 'charge' && this.phase === 1 ? this.body.rotation.x + dt * 14 : 0; this.body.material.emissive.setHex(this.hitT > 0 ? 0x8a6ad0 : soak > 0 ? 0x1c4a80 : this.mode === 'tell' && this.phase === 1 ? 0x6a2a60 : 0x150c28);
    this.last.update(dt); this.shots(dt);
  }
  adds() { const G = this.G, n = G.gloomlings.filter((g) => g.add && !g.dead).length; if (n > 3) return; for (const s of [-1, 1]) { const q = P('arena', s * 9, 7 * s), a = Math.random() < 0.25 ? new Gloomwing(q, this.scene, 'hush') : new Gloomling(q, this.scene, 'hush'); a.add = true; a.reward = 2; a.need = 12; a.lights = []; this.last.foes.push(a); G.gloomlings.push(a); burst(a.pos.clone().setY(a.pos.y + 1), { n: 16, color: 0x6a4fb0, speed: 4, life: 0.6, size: 0.5 }); } }
  shoot(dt, ok, every, sp) { if ((this.orbT -= dt) <= 0 && ok) { this.orbT = every; this.orb(sp); } }
  shots(dt) { // its attacks in flight
    const G = this.G, pl = G.player, b = this.base;
    for (let i = this.orbs.length - 1; i >= 0; i--) {
      const o = this.orbs[i]; o.life -= dt; o.pos.addScaledVector(o.vel, dt); o.mesh.position.copy(o.pos); if (Math.random() < dt * 30) spawn(o.pos, { x: 0, y: 0.5, z: 0 }, { color: 0x8a5cf0, life: 0.4, size: 0.4 });
      if (o.back && o.pos.distanceTo(this.pos) < 3.8) { this.hitT = 0; this.damage(5, o.pos, G); this.scene.remove(o.mesh); this.orbs.splice(i, 1); if (this.falling || this.dead) return; continue; } // its own shot, sent back with the staff
      const hitP = !G.peace && !o.back && o.pos.distanceTo(v.set(pl.pos.x, pl.pos.y + 1, pl.pos.z)) < 1.35; if (hitP) pl.hurt(o.pos, G);
      const blocked = G.platforms.some((c) => c.solid && c.base !== undefined && o.pos.y < c.top + 0.3 && o.pos.y > c.base - 0.5 && (o.pos.x - c.x) ** 2 + (o.pos.z - c.z) ** 2 < (c.r + 0.3) ** 2);
      if (hitP || blocked || o.life <= 0 || o.pos.y < groundAt(o.pos.x, o.pos.z, o.pos.y + 2) + 0.2) { burst(o.pos, { n: 14, color: 0x8a5cf0, speed: 5, life: 0.5, size: 0.45 }); this.scene.remove(o.mesh); this.orbs.splice(i, 1); }
    }
    for (let i = this.rings.length - 1; i >= 0; i--) { // a wave along the ground: jump it
      const r = this.rings[i]; r.r += 9 * dt; r.mesh.scale.set(r.r, r.r, 6);
      if (!G.peace && !r.hit && Math.abs(Math.hypot(pl.pos.x - r.x, pl.pos.z - r.z) - r.r) < 0.8 && pl.pos.y < b.y + 1.1 && Math.abs(pl.pos.y - b.y) < 3) { r.hit = true; pl.hurt(b, G); }
      if (r.r > ARENA_R + 4) { this.scene.remove(r.mesh); this.rings.splice(i, 1); }
    }
  }
}
