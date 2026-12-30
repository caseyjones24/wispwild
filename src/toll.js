// The clock (docs/the-story.md, "Clockroot"). Gale got away from Lark and has been going round and round inside a drum by the landing, trying to turn
// the whole clock alone: a stone from Terra jams the drum and lets it out. Once you wind the first of the three clocks (clock.js) the iron guard
// steps down from its plinth and comes after you; a gust in its gears winds it the wrong way for a while. When the third strikes, the clock plays
// back every morning Lark ever sent, sixteen years of them, and you see how good they were, and then you see them shrink. A letter falls out of
// the works. State key `toll` ({ gale, done }). Test: tools/coldtest.js f, g.
import * as THREE from 'three';
import { P, groundAt, CLOCK, SC } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { BEASTS } from './beasts.js';
import { gearMesh } from './clock.js';

const V3 = THREE.Vector3, v = new V3(), YEARS = 16, K = 0.72; // how big the guard is next to the Sentinel
const SPEED = [0, 3.6, 4.6, 0]; // how fast it walks, by how many clocks are wound
const VOICE = { 0: 'Good morning! Good morning, everybody!', 2: 'Good morning! That one was pink. Did you like it?', 4: 'Happy birthday, Sable!', 7: 'Good morning! Seven years! Look at the edges on that!', 10: 'I\'m late. I\'m late, I\'m sorry, I\'m late.', 12: 'Good morning. That\'s enough for today.', 15: 'It\'s only a little one. I have to be careful.' };
const LETTER = [
  ['ember', "Something fell out of the works! It's got writing on it!"],
  ['juniper', "It's from Orrin. It says, \"To whoever comes next.\"", "\"Don't fight her. She's been alone too long. Give it back to her, all of it, and she'll let go.\""],
  ['ember', "Give it BACK? She's already got ten of them!"],
  ['juniper', "You heard those mornings. That's the same person, Ember. She just got frightened, and nobody came.", "Orrin was her friend. If anybody knows what she needs, it's Orrin."],
  ['ember', "I don't like it."],
  ['juniper', "You don't have to like it. You just have to be nice to her."],
];

export class Toll {
  constructor(G) {
    this.G = G; this.S = G.state.toll = { ...(G.state.toll || {}) }; if (G.state.heart11) this.S.done = this.S.gale = 1; this.t = 0; this.stun = 0; this.walk = 0; this.show = null; const lv = (o) => { o.userData.level = 'clock'; G.scene.add(o); return o; };
    const brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc89a48, emissive: 0x2a1a06 }));
    // the drum: two wheels and the bars between them, on a pair of posts
    const c = this.at = P('clock', 9, 27), d = this.drum = new THREE.Group(), stand = lv(new THREE.Group()); stand.position.copy(c); d.position.y = 2.7; for (const s of [-1, 1]) { const w = gearMesh(2, 14, 0.3, brass); w.position.z = s * 1.1; d.add(w); const post = new THREE.Mesh(new THREE.BoxGeometry(0.4, 3, 0.35), brass); post.position.set(0, 1.4, s * 1.55); post.castShadow = true; stand.add(post); for (const m of w.children) if (m.geometry.type === 'CylinderGeometry' && m.geometry.parameters?.radiusTop === 2) m.visible = false; const ring = new THREE.Mesh(new THREE.TorusGeometry(2, 0.16, 8, 40), brass); ring.position.z = s * 1.1; ring.castShadow = true; d.add(ring); }
    for (let i = 0; i < 12; i++) { const a = i / 12 * Math.PI * 2, b = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 2.2, 8), brass); b.rotation.x = Math.PI / 2; b.position.set(Math.cos(a) * 1.95, Math.sin(a) * 1.95, 0); b.castShadow = true; d.add(b); } stand.add(d);
    // the guard
    const g = this.guard = lv(new THREE.Group()), q = BEASTS.sentinel(g); this.legs = q.legs; g.scale.setScalar(K); g.visible = false; this.wheel = gearMesh(1.4, 10, 0.3, brass); this.wheel.position.set(0, 4.6, -1.35); g.add(this.wheel); this.home = P('clock', 0, 9); this.pos = this.home.clone(); this.yaw = Math.PI;
    // the mornings
    const s = this.sun = new THREE.Group(); this.halo = glowSprite(0xffb050, 1, 0.9); this.disc = new THREE.Mesh(new THREE.CircleGeometry(0.17, 40), new THREE.MeshBasicMaterial({ color: 0xfff0c0, fog: false })); s.add(this.halo, this.disc); s.visible = false; s.userData.global = true; G.scene.add(s);
    if (this.due) { const h = G.heartOf.clock; h.ready = false; h.setProgress(2); }
  }
  get story() { return this.G.loss.gone() && !this.S.done && !this.G.state.heart11 && !this.G.state.guard?.clock; }
  get n() { return this.G.state.clock.clocks.filter(Boolean).length; }
  get due() { return this.story && this.n >= 3; } // the clock has struck, but nobody has seen it yet
  get caged() { return !this.S.gale && this.G.loss.S.wisps.includes('gale'); }
  next() { const G = this.G; if (G.level !== 'clock') return null; if (this.caged) return { t: 'Jam the spinning drum and let Gale out', at: this.at, lv: 'clock' }; return this.due ? { t: 'Listen to the great clock', at: G.heartOf.clock.pos, lv: 'clock' } : null; }

  // ----- Gale -----
  free() {
    const G = this.G; this.S.gale = 1; this.jam = 1.2; sfx('clang'); sfx('gust'); rumble(0.8, 0.6, 400); G.shake(0.4); burst(v.copy(this.at).setY(this.at.y + 2.7), { n: 70, color: 0xbff0d8, speed: 10, life: 1, size: 0.6, up: 4 }); G.wisps.gale.obj.position.copy(this.at).y += 3; G.loss.back('gale'); G.ui.call('Ember', 'Gale! It says it nearly had it going. It says it did NOT need help.', 5); G.ui.objective('Wind the three clocks of Clockroot &nbsp; 0 / 3', 14); G.save();
  }
  // ----- the hooks -----
  targets(consider) { const G = this.G; if (G.level === 'clock' && this.caged && G.spells.kind === 'terra' && this.at.distanceTo(G.player.pos) < 13) consider(v.copy(this.at).setY(this.at.y + 0.2).clone(), 1.6); }
  gust(pl, f) { if (!this.guard.visible || this.G.level !== 'clock') return; const dx = this.pos.x - pl.pos.x, dz = this.pos.z - pl.pos.z, d = Math.hypot(dx, dz) || 1; if (d < 9 && Math.abs(this.pos.y - pl.pos.y) < 5 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.3)) { this.stun = 5; sfx('windmill'); burst(v.copy(this.pos).setY(this.pos.y + 3), { n: 30, color: 0xffd890, speed: 6, life: 0.7, size: 0.4 }); this.G.hintOnce('toll-stun', 'The gust winds it the wrong way. It won\'t last.', 5); } }
  fireAt() { return false; } waterAt() { return false; } solidHit(p) { return this.guard.visible && this.G.level === 'clock' && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 1.4 && p.y < this.pos.y + 5 && p.y > this.pos.y; } pound(p, r) { if (this.guard.visible && p.distanceTo(this.pos) < r + 1) this.stun = 4; }
  interact(p) { return this.due && !this.show && this.G.level === 'clock' && p.distanceTo(this.G.heartOf.clock.pos) < 6 ? { html: '<span class="btn x">X</span> Listen to the great clock', act: () => this.strike() } : null; }
  wound(n) { // clock.js says so: true if this one is ours to tell
    const G = this.G; if (!this.story) return false; if (n === 1) { this.start(); G.ui.call('Ember', 'Did that statue just get DOWN?', 4); } if (n === 2) G.ui.call('Ember', 'It\'s speeding up! One more! One more!', 4); if (n >= 3) this.strike(); return n >= 3;
  }
  start() { this.pos.copy(this.home); this.stun = 1.5; this.guard.visible = true; sfx('clang'); this.G.shake(0.4); }

  // ----- sixteen years of mornings -----
  strike() {
    const G = this.G, pl = G.player; this.guard.visible = false; pl.frozen = true; pl.vel.set(0, 0, 0); this.show = { i: -1, k: 1, T: 1.4 }; const h = G.heartOf.clock.pos; this.eye = new V3(h.x, h.y + 7, h.z - 7); G.ui.endCall(); G.ui.showHud(false); sfx('horn'); G.shake(0.5); rumble(1, 0.8, 700); this.night = 0.95;
  }
  amp(i) { return i < 9 ? 1 : i === 10 ? 0.62 : Math.max(0.1, 1 - (i - 8) * 0.125); } // nine good years, the late one, and then less and less
  mornings(dt) {
    const G = this.G, q = this.show; q.k += dt / q.T; if (q.i > 0 && G.input.pressed.back) q.i = YEARS; if (q.k >= 1) { q.i++; q.k = 0; if (q.i >= YEARS) { this.after(); return; } const a = this.amp(q.i); q.a = a; q.T = q.i === 0 ? 3.6 : q.i < 9 ? 1.9 : 1.7; if (q.i === 10) q.k = -0.7; sfx('morning', a); if (VOICE[q.i]) G.ui.call('Lark', VOICE[q.i], q.i ? 3 : 3.4); if (q.i === 13) this.halo.material.color.setHex(0xd89a70); }
    const k = Math.max(0, q.k), th = Math.PI * (k * 1.12 - 0.06), y = Math.sin(th); this.sun.visible = q.i >= 0; this.sun.position.set(this.eye.x + Math.cos(Math.PI - th) * 74, this.eye.y + y * 46 * (0.45 + (q.a || 1) * 0.55) - 6, this.eye.z - 110); const s = 90 * (q.a || 1); this.halo.scale.setScalar(s * (0.9 + y * 0.3)); this.disc.scale.setScalar(s); this.disc.position.z = 0.2;
    const day = q.i < 0 ? 0 : Math.max(0, y) * (q.a || 1); G.loss.gloom = G.dark = 0.95 - day * 0.95; G.warm = day; G.camView = { pos: this.eye, at: v.set(this.eye.x, this.eye.y + 17, this.eye.z - 110).clone(), fov: 62 };
  }
  after() {
    const G = this.G, pl = G.player, h = G.heartOf.clock.pos; this.sun.visible = false; this.show = { i: 99, k: 0, T: 1, end: 1 }; G.loss.gloom = 0.35; G.dark = 0.6; G.camView = null; sfx('thud'); const x = h.x, z = h.z + 7; pl.teleport(new V3(x, groundAt(x, z, h.y + 5) + 0.1, z), Math.PI); G.cold.stand(new V3(x + 1.7, groundAt(x + 1.7, z - 1.6, h.y + 5), z - 1.6), pl.pos, 'clock'); G.cold.held = 1; G.turnCamera(Math.PI, 0.2); G.snapCamera();
    G.ui.showHud(true); G.story.scene(LETTER, () => { this.S.done = 1; this.show = null; G.loss.gloom = 0; pl.frozen = false; G.cold.held = 0; G.heartOf.clock.setProgress(3); G.save(); G.ui.objective('Wake the Root Heart', 14); });
  }
  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; if (G.level !== 'clock') { if (this.guard.visible) this.guard.visible = false; return; } this.t += dt; const S0 = G.guardians.all.find((q) => q.isle === 'clock');
    if (this.show) { if (!this.show.end) this.mornings(dt); return; }
    this.jam = Math.max(0, (this.jam || 0) - dt); if (this.caged) { this.drum.rotation.z += dt * 9; const w = G.wisps.gale; w.home.copy(this.at).y += 2.7; w.obj.visible = true; w.obj.position.copy(w.home).add(v.set(Math.cos(this.t * 7) * 1.1, Math.sin(this.t * 7) * 1.1, 0)); if (Math.random() < dt * 14) spawn(v.set(this.at.x + (Math.random() - 0.5) * 3, this.at.y + 2.7 + (Math.random() - 0.5) * 3, this.at.z), { x: 4, y: 1, z: 0 }, { color: 0xbff0d8, life: 0.7, size: 0.5 });
      if (!this.hey && p.distanceTo(this.at) < 26 && !G.voyage.travel) { this.hey = 1; G.ui.call('Ember', 'That\'s Gale in there! It can\'t stop! Terra, stick something in it!', 5); } if (G.spells.pillars.some((q) => Math.hypot(q.x - this.at.x, q.z - this.at.z) < q.r + 2)) this.free(); }
    // the iron guard
    const on = this.story && this.n > 0 && this.n < 3; if (on && !this.guard.visible) this.start(); if (!on) { this.guard.visible = false; return; } if (S0) S0.obj.visible = false;
    const q = this.pos, dx = p.x - q.x, dz = p.z - q.z, d = Math.hypot(dx, dz) || 1; let mv = 0; if (this.stun > 0) { this.stun -= dt; this.wheel.rotation.z -= dt * 22; this.guard.rotation.z = Math.sin(this.t * 34) * 0.03; } else if (!G.ui.dialogueActive() && !G.cut && !G.peace) { this.guard.rotation.z = 0; this.wheel.rotation.z += dt * 3; const da = Math.atan2(dx, dz) - this.yaw; this.yaw += Math.atan2(Math.sin(da), Math.cos(da)) * Math.min(1, dt * 4); mv = d > 1.4 ? SPEED[this.n] : 0; const x = q.x + dx / d * mv * dt, z = q.z + dz / d * mv * dt; if (Math.hypot(x - CLOCK.x, z - CLOCK.z) < 36 * SC && groundAt(x, z, q.y + 2) > -1e4) { q.x = x; q.z = z; } else mv = 0; }
    q.y += (groundAt(q.x, q.z, q.y + 2) - q.y) * Math.min(1, dt * 10); const was = Math.sin(this.walk); this.walk += dt * mv * 1.1; if (mv && was * Math.sin(this.walk) < 0) { sfx('thud', Math.max(0.05, 0.6 - d / 45)); if (d < 14) rumble(0.3 * (1 - d / 14), 0, 90); } this.legs.forEach((l, i) => { l.rotation.x = Math.sin(this.walk + i * Math.PI) * 0.45 * (mv ? 1 : 0); }); this.guard.position.copy(q); this.guard.rotation.y = this.yaw;
    if (d < 1.9 && this.stun <= 0 && Math.abs(p.y - q.y) < 3 && pl.iframes <= 0 && !pl.frozen && !G.peace) { pl.hurt(q.clone(), G); pl.vel.y = 9; this.stun = 2.4; G.shake(0.5); }
  }
}
