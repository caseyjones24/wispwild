// The crossing (docs/the-story.md, "The battle for the sun"): Orrin's ship, a black sky full of broken sun, and her hands reaching up out of it.
// You are at the wheel: the stick steers and A hops. A hand grabs at whatever is brightest, so fire thrown aside takes it with it; Gale fills
// the sail, Terra swings the ship hard over, Tide throws a swell under it. Then the last hand of all closes, and you go out between its fingers
// and into the sun at full speed. `G.hang` is this while it runs. Three places to start again from.
import * as THREE from 'three';
import { SHELL } from './world.js';
import { shiny } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { gloomMat } from './entities.js';
import { egg } from './beasts.js';
import { handShape, curlHand } from './giant.js';

const V3 = THREE.Vector3, v = new V3(), W = 17, SPEED = 25, FROM = 1500, END = 1395, clamp = (x, a, b) => Math.max(a, Math.min(b, x)), AGAIN = [0, 470, 900];
const HANDS = [[230, 1], [400, -1], [560, 1], [690, -1], [820, 1], [835, -1], [980, -1], [1090, 1], [1105, -1], [1230, 1]]; // how far along, and from which side
export class Reach {
  constructor(G, D) { this.G = G; this.D = D; this.gloom = 0; this.built = false; }
  build() {
    const G = this.G, g = this.g = new THREE.Group(); this.built = true; g.userData.level = 'shell'; G.scene.add(g); let seed = 11; const R = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
    // wreckage: some in the way, some to jump, a great deal more to either side
    const rock = new THREE.MeshLambertMaterial({ color: 0x57403c, emissive: 0x1c0a08 }), hot = shiny({ color: 0x9a5a30, emissive: 0xc05010, emissiveIntensity: 0.5, roughness: 0.8 }), geo = [0, 1, 2].map((k) => egg(1, 1, 1, (q) => { const n = 1 + Math.sin(q.x * 4 + k * 2) * 0.16 + Math.sin(q.y * 5 + q.z * 3 + k) * 0.14 + Math.sin(q.z * 7 - q.x * 2) * 0.09; q.multiplyScalar(n); }, 22)); this.rocks = [];
    for (let s = 90; s < END - 60; s += 26 + R() * 14) { if (HANDS.some((h) => Math.abs(h[0] - s) < 34)) continue; const low = R() < 0.3, x = low ? 0 : (R() - 0.5) * 26, r = low ? 1 : 3.2 + R() * 2.6, m = new THREE.Mesh(geo[Math.floor(R() * 3)], low ? hot : rock); m.position.set(x, low ? -2.2 : -1 + R() * 2, -s); if (low) m.scale.set(26, 1.5, 2); else m.scale.set(r, r * (1 + R()), r); m.rotation.set(low ? 0 : R() * 6, low ? 0 : R() * 6, 0); g.add(m); this.rocks.push({ s, x, r, low, m }); }
    const far = new THREE.InstancedMesh(geo[0], rock, 150), M = new THREE.Matrix4(), q = new THREE.Quaternion(), e = new THREE.Euler(), sc = new V3(); for (let i = 0; i < 150; i++) { const sd = i % 2 ? 1 : -1, k = 4 + R() * 16, x = sd * (34 + k * 1.3 + R() * 70); q.setFromEuler(e.set(R() * 6, R() * 6, R() * 6)); far.setMatrixAt(i, M.compose(v.set(x, -30 + R() * 60, -R() * 1450), q, sc.set(k, k * (0.4 + R() * 0.6), k))); } far.frustumCulled = false; g.add(far); g.traverse((o) => { o.userData.crisp = true; });
    this.skin = gloomMat({ color: 0x5c5672, emissive: 0x14101f, rim: 0x6d64a8 }); this.hands = [0, 1, 2].map((i) => { const o = new THREE.Group(), H = handShape((geo2, par, mat) => { const m = new THREE.Mesh(geo2, mat); m.userData.crisp = true; m.frustumCulled = false; par.add(m); return m; }, o, this.skin, i % 2 ? 1 : -1); const arm = new THREE.Mesh(new THREE.CylinderGeometry(3.1, 5.5, 60, 20, 6).rotateX(Math.PI / 2).translate(0, 0, -36), this.skin); arm.userData.crisp = true; arm.frustumCulled = false; H.h.add(arm); o.visible = false; g.add(o); return { o, H, k: null, curl: 0 }; });
    this.bait = glowSprite(0xff9a3a, 5, 1); this.bait.visible = false; g.add(this.bait); this.burn = glowSprite(0xff8a30, 0.01, 0.9); g.add(this.burn);
  }
  start() {
    const G = this.G, V = G.voyage; if (!this.built) this.build(); this.at = new V3(SHELL.x, SHELL.y + 3, SHELL.z + FROM); this.g.position.copy(this.at); this.g.visible = true; if (V.at !== 'cgulf') V.moorAt('cgulf'); V.planks.visible = false; this.on = true; G.hang = this; this.cp = this.cp || 0; this.D.orrin = true; this.D.away(G.deep.orrin); this.reset(AGAIN[this.cp]);
    if (!this.cp) { G.ui.banner('the battle for the sun', 'The crossing', 'She knows you\'re coming'); G.ui.hint('<span class="btn">LS</span> steer &nbsp; <span class="btn a">A</span> hop. Your spells work, too: see what each one does to a ship.', 9); sfx('thunder'); } G.ui.showHud(true); G.ui.objective('Sail into the sun', 10);
  }
  reset(s) { this.s = s; this.x = 0; this.vx = 0; this.y = 0; this.vy = 0; this.t = 0; this.boost = 0; this.dash = 0; this.lure = null; this.bait.visible = false; this.done = 0; this.G.player.frozen = false; for (const h of this.hands) { h.k = null; h.o.visible = false; } this.used = HANDS.filter((h) => h[0] < s + 60).length; this.talk = {}; this.burn.scale.setScalar(0.01); this.view(1); }
  again() { const G = this.G; this.cp = AGAIN.filter((q) => q <= this.s).length - 1; this.reset(AGAIN[this.cp]); G.ui.call('Orrin', ['Again! We nearly had it! I say "we."', 'She doesn\'t like fire. No, she LOVES fire. That\'s it! Throw it somewhere else!', 'Same again, but without that last part!'][(this.D.faints || 0) % 3], 4); return true; }
  stop() { const G = this.G; this.on = false; if (G.hang === this) G.hang = null; G.camView = null; if (this.g) this.g.visible = false; }
  next() { return { t: 'Sail into the sun', at: null }; }
  say(k, who, l, s = 3.5) { if (this.talk[k]) return; this.talk[k] = 1; this.G.ui.call(who, l, s); }
  // each spell, from the deck of a ship
  cast(kind) {
    const G = this.G; if (!this.on || this.done) return true; const dir = (G.input?.moveX || 0) > 0.2 ? -1 : (G.input?.moveX || 0) < -0.2 ? 1 : this.x > 0 ? -1 : 1; // fire goes the other way from the one you're turning
    if (kind === 'ember') { this.lure = { x: clamp(this.x + dir * 15, -21, 21), s: this.s + 46, t: 0 }; sfx('ember'); rumble(0.3, 0.2, 120); }
    else if (kind === 'gale') { this.boost = 1.5; sfx('gust'); rumble(0.4, 0.4, 200); } else if (kind === 'terra') { this.dash = 0.4; this.dashD = -dir; sfx('terra'); G.shake(0.3); rumble(0.8, 0.4, 200); G.player.iframes = Math.max(G.player.iframes, 0.5); } else { if (this.y < 0.4) { this.vy = 21; sfx('tide'); burst(v.set(this.at.x + this.x, this.at.y - 1, this.at.z - this.s), { n: 40, color: 0x9fdcff, speed: 9, life: 0.7, size: 0.7, flat: true }); } } return true;
  }
  hit(from) { const G = this.G, pl = G.player; if (G.peace || pl.iframes > 0) return; v.set(from, pl.pos.y, pl.pos.z); if (pl.hurt(v, G)) { sfx('thud'); G.shake(0.8); this.vx += (this.x > from ? 1 : -1) * 12; } }
  swing(dt, input) {
    const G = this.G, pl = G.player; if (!this.on) return; this.t += dt; const k = Math.min(1, dt * 3.2); this.boost = Math.max(0, this.boost - dt); this.dash -= dt; let sp = SPEED + (this.boost > 0 ? 17 : 0);
    if (this.done) { sp = 34; this.x += (0 - this.x) * Math.min(1, dt * 2); this.vx = 0; } else { this.vx += ((input.moveX || 0) * 17 - this.vx) * k; if (this.dash > 0) this.vx = this.dashD * 34; this.x = clamp(this.x + this.vx * dt, -W, W); if (Math.abs(this.x) === W) this.vx = 0; if (input.pressed.jump && this.y < 0.3) { this.vy = 14; sfx('jump'); } } this.vy -= 30 * dt; this.y = Math.max(0, this.y + this.vy * dt); if (this.y === 0) { if (this.vy < -9) { sfx('land'); G.shake(0.2); rumble(0.4, 0.2, 90); } this.vy = 0; } this.s += sp * dt;
    // what is in the way
    for (const r of this.rocks) { const d = r.s - this.s; if (Math.abs(d) < 4 && (r.low ? this.y < 1.5 : Math.abs(r.x - this.x) < r.r + 1.9 && this.y < 5)) { this.hit(this.at.x + r.x); if (r.low && pl.hurtT > 0.9) this.vy = Math.max(this.vy, 9); } if (r.low && d > 0 && d < 60) this.say('jump', 'Orrin', 'Up! Up! Over it! Ships go up, I\'ve seen it!'); }
    if (this.lure) { this.lure.t += dt; this.bait.visible = true; this.bait.position.set(this.lure.x, 3 + Math.sin(this.lure.t * 9) * 0.4, -this.lure.s); this.bait.scale.setScalar(6 + Math.sin(this.lure.t * 23)); spawn(v.copy(this.bait.position).add(this.at), { x: 0, y: 3, z: 0 }, { color: 0xffa040, life: 0.7, size: 0.7 }); if (this.lure.t > 3 || this.lure.s < this.s - 6) { this.lure = null; this.bait.visible = false; } }
    // her hands
    if (this.used < HANDS.length && HANDS[this.used][0] - this.s < 105) { const h = this.hands.find((q) => !q.k); if (h) { const [s, side] = HANDS[this.used++]; h.k = { s, side, t: 0, tx: side * 15, did: 0 }; h.x = side * 24; h.y = -26; h.o.visible = true; h.curl = 0; this.say('hand', 'Ember', 'That mountain\'s got FINGERS!'); if (this.used === 2) this.say('fire', 'Orrin', 'She grabs whatever\'s brightest! Throw some fire! Not at us!', 4.5); if (this.used === 5) this.say('two', 'Orrin', 'Two of them! Left! No, my left!'); if (this.used === 8) this.say('luck', 'Ember', 'She keeps falling for it!'); sfx('growl', 0.7); } }
    for (const h of this.hands) if (h.k) { const q = h.k, d = q.s - this.s; q.t += dt; const e = Math.min(1, dt * (d < 60 ? 3.4 : 1.8)), l = this.lure; if (!q.did) { if (l && !q.l && d > 8) q.l = l; const to = q.l ? q.l.x : d < 66 ? this.x : q.side * 13; if (d > 17 || q.l) q.tx = to; h.x += (q.tx + q.side * 1 - h.x) * e; h.y += (3.4 - h.y) * Math.min(1, dt * 2.4); if (d < (q.l ? 26 : 5)) { q.did = 1; sfx('thud'); G.shake(q.l ? 0.3 : 0.6); if (q.l) { sfx('growl'); burst(v.set(this.at.x + h.x, this.at.y + 3, this.at.z - q.s), { n: 60, color: 0xffa040, speed: 10, life: 0.8, size: 0.8 }); if (this.lure === q.l) { this.lure = null; this.bait.visible = false; } } else if (Math.abs(h.x - this.x) < 6 && this.y < 5) this.hit(this.at.x + h.x + q.side); } } else { h.y -= dt * 7; }
      h.curl += ((q.did ? 1 : d < 40 ? 0.12 : -0.05) - h.curl) * Math.min(1, dt * (q.did ? 11 : 4)); h.o.position.set(h.x, h.y, -q.s - 2); h.o.rotation.set(-0.95, q.side * -0.25, q.side * 0.35, 'YXZ'); curlHand(h.H, h.curl, this.t); if (d < -16) { h.k = null; h.o.visible = false; } }
    if (this.s > 470) this.say('see', 'Ember', 'I can see her. I can see her whole face.', 4); if (this.s > 900) this.say('drum', 'Orrin', 'Hold it steady! Steady! I once knew a goat who... never mind!', 4);
    if (!this.done && this.s > END - 130) this.last(); if (this.done) { this.lastStep(dt); if (!this.on) return; }
    this.view(Math.min(1, dt * 7)); this.pose(dt, sp);
  }
  last() { // both hands, over everything, and one gap
    const G = this.G; this.done = 1; this.lt = 0; for (const h of this.hands) { h.k = null; h.o.visible = false; } G.ui.call('Orrin', 'She\'s closing on us! There! Between those two! GO!', 3.5); sfx('growl'); sfx('thunder'); rumble(1, 0.6, 1200); for (const h of this.hands.slice(0, 2)) { h.o.visible = true; h.curl = 0; }
  }
  lastStep(dt) {
    const G = this.G; this.lt += dt; const c = clamp(this.lt / 3, 0, 1); [0, 1].forEach((i) => { const h = this.hands[i], sd = i ? 1 : -1; h.curl = c * 0.3; h.o.scale.setScalar(2.4); h.o.position.set(sd * (32 - c * 11), -4, -END - 4); h.o.rotation.set(-1.45, 0, 0, 'YXZ'); curlHand(h.H, h.curl, this.t); });
    if (this.s > END - 14 && !this.fire) { this.fire = 1; sfx('burn'); sfx('gust'); G.ui.call('Ember', 'We\'re on fire! WE\'RE ON FIRE! THIS IS GREAT!', 2.5); } this.burn.scale.setScalar(this.fire ? 16 + Math.sin(this.t * 21) * 2 : 0.01); this.burn.position.set(this.x, 7, -this.s); if (this.fire) for (let i = 0; i < 3; i++) spawn(v.set(this.at.x + this.x + (Math.random() - 0.5) * 3, this.at.y + 5 + Math.random() * 4, this.at.z - this.s), { x: 0, y: 4, z: 16 }, { color: 0xff8a30, life: 0.8, size: 1 });
    if (this.s > FROM - 52 && this.done === 1) { this.done = 2; sfx('thunder'); sfx('thud'); sfx('clang'); G.shake(1); rumble(1, 1, 900); G.ui.flash(1, '#ffe0b0'); G.ui.fadeTo(1, 0.15); this.ht = 0; } if (this.done === 2) { this.ht += dt; if (this.ht > 1.3) { for (const h of this.hands) h.o.scale.setScalar(1); this.fire = 0; this.stop(); G.ui.fadeTo(0, 1); G.giant.S.n = 0; G.giant.S.gone = []; this.D.begin(3); } }
  }
  view(k) { const G = this.G, c = this.cv ||= new V3(), a = this.av ||= new V3(), x = this.at.x + this.x * 0.8, z = this.at.z - this.s, j = G.player.hurtT > 0.7 ? Math.sin(this.t * 55) * 0.3 : 0; v.set(x + j, this.at.y + 20 + this.y * 0.4, 0); c.lerp(v, k); c.z = z + 16 + this.boost * 2; v.set(x + this.vx * 0.12, this.at.y - 1 + this.y * 0.3, 0); a.lerp(v, k); a.z = z - 28; G.camView = { pos: c, at: a, fov: 60 + this.boost * 7 }; }
  pose(dt, sp) {
    const G = this.G, V = G.voyage, s = V.ship, pl = G.player, y = this.at.y + this.y + Math.sin(this.t * 1.7) * 0.15; V.moors.cgulf.c.y = y; s.position.set(this.at.x + this.x, y, this.at.z - this.s); s.rotation.set(clamp(this.vy * 0.018, -0.3, 0.3), Math.PI, clamp(this.vx * 0.022, -0.45, 0.45)); s.updateMatrixWorld(true); const h = V.helmPos(); pl.pos.set(h.x, h.y - 0.55, h.z + 1); pl.vel.set(0, 0, 0); pl.yaw = Math.PI; pl.lastSafe.copy(pl.pos); pl.hangPose(dt, G, 0, 0, 'Idle');
    if (Math.random() < dt * sp * 1.4) spawn(v.set(s.position.x + (Math.random() - 0.5) * 60, y + (Math.random() - 0.3) * 24, s.position.z - 60), { x: 0, y: 0, z: 20 }, { color: Math.random() < 0.5 ? 0xff9a50 : 0x8a80c0, life: 2, size: 0.5, drag: 0 });
  }
  update() {}
}
