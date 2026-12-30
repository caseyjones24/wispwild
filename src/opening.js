// The opening (docs/the-story.md, "Before"): mending Sable's roof for soup, three bowls on the table, the morning the sun broke, and one lantern
// kept alight. Then three years go by, and something very small wakes you up. It plays once, for a new journey and once for a save from before
// it existed (`state.road.said.dawn`), and any of it can be skipped by holding B. While it plays `playing` is true: main.js holds still,
// `G.hang` is this module (it poses the hero), and `day` (1 a morning, 0 the dark) stands in for how awake the world is.
import * as THREE from 'three';
import { P, groundAt, world } from './world.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { showLevel } from './levels.js';
import { chunk } from './road.js';

const V3 = THREE.Vector3, v = new V3(), sm = (a, b, x) => { const t = Math.min(1, Math.max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t); };
const CRACK = 15.5, BREAK = 18.6, LAND = 28.4, DARK = 47; // seconds: the crack, the sun comes apart, the last piece lands, everything goes black

export class Opening {
  constructor(G) {
    this.G = G; this.playing = false; this.day = null; this.apart = 0; this.t = 0; this.hold = 0; this.bits = [];
    // Sable's lantern
    const g = this.lantern = new THREE.Group(), iron = new THREE.MeshLambertMaterial({ color: 0x8a94a8 }), put = (geo, y, m = iron) => { const q = new THREE.Mesh(geo, m); q.position.y = y; g.add(q); return q; };
    put(new THREE.CylinderGeometry(0.17, 0.2, 0.07, 10), 0.03); put(new THREE.CylinderGeometry(0.05, 0.2, 0.14, 10), 0.46); const ring = put(new THREE.TorusGeometry(0.08, 0.015, 6, 14), 0.58); ring.castShadow = false; for (let i = 0; i < 4; i++) { const b = put(new THREE.CylinderGeometry(0.014, 0.014, 0.36, 5), 0.23), a = i * 1.571; b.position.x = Math.cos(a) * 0.15; b.position.z = Math.sin(a) * 0.15; }
    this.lamp = put(new THREE.SphereGeometry(0.085, 12, 10), 0.2, new THREE.MeshBasicMaterial({ color: 0x3a3640 })); this.lamp.scale.y = 1.4; this.lampGlow = glowSprite(0xffc46a, 0.01, 0.9); this.lampGlow.position.y = 0.22; g.add(this.lampGlow); g.visible = false; g.userData.level = 'home'; G.scene.add(g);
    this.egg = chunk(0.13, 9); this.egg.visible = false; G.scene.add(this.egg); this.crack = null;
  }
  // `after`: what happens when it is over. An older save sees the morning the sun broke and then goes back to where it was.
  start(old, after) {
    const G = this.G, pl = G.player, H = G.house; this.playing = true; this.old = old; this.after = after; this.t = 0; this.hold = 0; this.day = 1; this.apart = 0; this.from = pl.pos.clone(); this.yaw0 = pl.yaw; this.said = {}; this.stage = 'before'; G.hang = this;
    pl.teleport(H.roof, H.yaw + Math.PI); G.region = 'home'; showLevel(G, 'home'); G.needWorld?.('home'); this.beams = world.beams.visible; world.beams.visible = false; G.ui.showHud(false); G.ui.prompt(null); G.ui.objective('', 0.01); G.ui.flash(1, '#000'); G.ui.skipHint(true); for (const k in G.wisps) if (G.wisps[k].friend || k === 'ember') G.wisps[k].obj.visible = false;
    this.gone = G.gloomlings.filter((g) => g.obj.visible); for (const g of this.gone) g.obj.visible = false; // there were none, then
    this.keep = G.keeper.pos.clone(); this.bits = []; const D = G.backdrop.dir, far = D.clone().multiplyScalar(420); far.y += 20; const R = (i) => Math.abs(Math.sin(i * 127.1 + 3) * 43758.5) % 1;
    for (let i = 0; i < 14; i++) { const c = chunk(4 + R(i) * 3, i + 1), a = Math.atan2(-D.z, -D.x) + (R(i + 40) - 0.5) * 4.4, d = 130 + R(i + 80) * 300; c.visible = false; G.scene.add(c); this.bits.push({ c, a: far.clone().add(new V3((R(i + 9) - 0.5) * 60, (R(i + 19) - 0.5) * 50, (R(i + 29) - 0.5) * 60)), b: new V3(H.p.x + Math.cos(a) * d, -60, H.p.z + Math.sin(a) * d), t0: BREAK + 0.2 + R(i + 60) * 4.2, T: 4.6 + R(i + 70) * 2.6, up: 40 + R(i + 50) * 60 }); }
    this.makeCrack();
  }
  makeCrack() { // jagged lines of light running out from the sun, right across the sky, drawn a piece at a time
    const G = this.G, D = G.backdrop.dir, g = this.crack = new THREE.Group(), mat = new THREE.MeshBasicMaterial({ color: 0xfff6dc, fog: false, depthWrite: false, side: THREE.DoubleSide }); this.parts = []; const az = Math.atan2(D.z, D.x), el = Math.asin(D.y), at = (a, e) => new V3(Math.cos(a) * Math.cos(e), Math.sin(e), Math.sin(a) * Math.cos(e)).multiplyScalar(820), R = (i) => Math.abs(Math.sin(i * 91.7) * 9173.3) % 1 - 0.5;
    const run = (a0, e0, da, de, n, w, t0, seed) => { let a = a0, e = e0; for (let i = 0; i < n; i++) { const a1 = a + da * (0.7 + R(seed + i) * 0.7), e1 = e + de + R(seed + i * 3 + 1) * 0.13, p = at(a, e), q = at(a1, e1), k = w * (1 - i / n) + 0.5, u = q.clone().sub(p), nn = u.clone().cross(p).normalize().multiplyScalar(k), geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(new Float32Array([p.x - nn.x, p.y - nn.y, p.z - nn.z, p.x + nn.x, p.y + nn.y, p.z + nn.z, q.x + nn.x * 0.9, q.y + nn.y * 0.9, q.z + nn.z * 0.9, p.x - nn.x, p.y - nn.y, p.z - nn.z, q.x + nn.x * 0.9, q.y + nn.y * 0.9, q.z + nn.z * 0.9, q.x - nn.x * 0.9, q.y - nn.y * 0.9, q.z - nn.z * 0.9]), 3)); const m = new THREE.Mesh(geo, mat); m.frustumCulled = false; m.renderOrder = -5; m.visible = false; m.userData.crisp = true; g.add(m); this.parts.push({ m, t: t0 + i * 0.055 }); a = a1; e = e1; if (w > 3 && i > 3 && i % 5 === 2) run(a, e, da * 0.5, (R(seed + i * 7) > 0 ? 1 : -1) * 0.07, 6, w * 0.45, t0 + i * 0.055, seed + 50 + i); } };
    run(az, el, 0.085, 0.012, 24, 4.6, 0, 3); run(az, el, -0.085, 0.016, 24, 4.6, 0, 211); run(az, el, 0.02, 0.09, 12, 3.6, 0.2, 307); g.userData.global = true; g.visible = false; G.scene.add(g); this.crackMat = mat;
  }
  say(k, t, who, text, secs = 3) { if (this.t < t || this.said[k]) return; this.said[k] = 1; this.G.ui.call(who, text, secs); sfx('talk'); }
  once(k, t, f) { if (this.t >= t && !this.said[k]) { this.said[k] = 1; f(); } }
  sable(p, yaw) { const k = this.G.keeper; k.pos.copy(p); k.model.position.copy(p); if (yaw !== undefined) k.model.rotation.y = yaw; }

  // main.js calls this in place of the player's own movement
  swing(dt, input) {
    const G = this.G, pl = G.player; this.t += dt; if (this.stage === 'before') { this.hold = input.held.back ? this.hold + dt : 0; if (this.hold > 0.45 && this.t < DARK) { this.t = DARK; G.ui.endCall(); G.ui.fadeTo(1, 0.01); } this.before(dt); } else this.wake(dt);
    pl.vel.set(0, 0, 0); if (G.hang === this) { pl.hangPose(dt, G, 0, 0, this.anim || 'Idle'); pl.grounded = true; } // so the staff is held upright
  }
  before(dt) {
    const G = this.G, H = G.house, pl = G.player, t = this.t, D = G.backdrop.dir, D2 = v.set(D.x, 0, D.z).normalize().clone(), cam = (pos, at, fov = 50) => { G.camView = { pos, at, fov }; }, yard = H.yard, gy = (p, up) => p.setY(groundAt(p.x, p.z, p.y + 6) + up);
    this.anim = 'Idle';
    if (t < 9.4) { // up on the roof
      this.anim = '1H_Melee_Attack_Chop'; pl.pos.copy(H.roof); pl.yaw = H.yaw - 1.75; const k = t / 9.4; cam(H.w(-6.2 + k * 1.6, 7.6 - k * 0.5, 8.2), H.w(-1, 5.2, 1.4), 46); this.sable(H.w(-4.9, 0, 9.2).setY(H.yard.y), H.yaw + Math.PI + 0.3); if (Math.floor(t / 1.05) !== Math.floor((t - dt) / 1.05) && t > 0.6) { sfx('thud', 0.5); burst(H.w(-2.1, 5, 2.4), { n: 4, color: 0xd8b870, speed: 2, life: 0.6, size: 0.18 }); }
      this.say('a', 1.4, 'Sable', 'Mind that hole! There\'s a little room under it. It\'s only storage.', 3.8); this.say('b', 5.9, 'Sable', 'Come on down. Soup\'s ready!', 3);
    } else if (t < 15) { // three bowls
      const T = H.table, k = (t - 9.4) / 5.6; pl.pos.copy(T).add(v.set(-1.5, 0, 0.9)); pl.pos.y = groundAt(pl.pos.x, pl.pos.z, T.y + 2); pl.yaw = Math.atan2(T.x - pl.pos.x, T.z - pl.pos.z); this.sable(gy(T.clone().add(new V3(1.6, 0, -0.5)), 0), -1.4); cam(gy(T.clone().add(new V3(-0.4 + k * 0.5, 0, 3.5 - k * 0.4)), 2.1), T.clone().add(new V3(0, 0.95, 0)), 44); this.say('c', 10.6, 'Sable', 'Three bowls. I always do that.', 3.2);
    } else if (t < 24.5) { // everybody looks up
      const p = P('home', 1.2, 1.8), s = gy(p.clone().add(new V3(-D2.z * 1.7, 0, D2.x * 1.7)), 0); pl.pos.copy(p); pl.yaw = Math.atan2(D2.x, D2.z); this.sable(s, pl.yaw); const pos = gy(p.clone().addScaledVector(D2, -5.4).add(new V3(-D2.z * 0.9, 0, D2.x * 0.9)), 1.15); cam(pos, pos.clone().addScaledVector(D2, 10).setY(pos.y + 3.1), 62);
    } else if (t < 30.6) { // from high up: the color runs out of everything
      const k = (t - 24.5) / 6.1, a = Math.atan2(-D.z, -D.x) + 0.7 - k * 0.25; cam(new V3(H.p.x + Math.cos(a) * 34 - 6, H.p.y + 17 - k * 4, H.p.z + Math.sin(a) * 34 + 4), new V3(H.p.x - 5, H.p.y + 1, H.p.z + 5), 50); pl.pos.copy(P('home', 1.2, 1.8)); pl.yaw = Math.atan2(D2.x, D2.z);
    } else { // one lantern
      const s = H.w(0.6, 0, 5.3), L = H.w(-0.35, 0, 5.5); for (const q of [s, L]) q.y = groundAt(q.x, q.z, H.p.y + 3); const n = H.w(-1.5, 0, 5.7); n.y = groundAt(n.x, n.z, H.p.y + 3); this.sable(s, H.yaw - 0.75); this.lantern.position.copy(L); this.lantern.visible = true; const k = sm(34.5, 37.5, t), far = H.w(-5.2, 0, 6.4); far.y = groundAt(far.x, far.z, H.p.y + 3); pl.pos.lerpVectors(far, n, k); pl.pos.y = groundAt(pl.pos.x, pl.pos.z, H.p.y + 3); pl.yaw = Math.atan2(L.x - pl.pos.x, L.z - pl.pos.z); this.anim = t < 34.5 || t > 37.4 ? 'Idle' : 'Walking_A'; if (t > 38.4 && t < 43.4) this.anim = 'Interact'; if (t >= 43.4) this.anim = 'Lie_Down';
      const u = sm(30.6, 43, t); cam(H.w(-0.5 + u * 0.1, 1.3 - u * 0.1, 8.55 - u * 0.25), H.w(-0.45, 1.0, 5.4), 62);
      this.say('d', 31.2, 'Sable', 'Come on. Light.', 2.6); this.say('e', 34.4, 'Sable', 'Please light.', 2.6); for (const [i, q] of [31, 32.7, 34.3, 36].entries()) this.once('m' + i, q, () => { sfx('spark', 0.5); burst(L.clone().setY(L.y + 0.5), { n: 9, color: 0xffd98a, speed: 1.6, life: 0.35, size: 0.16 }); });
      if (t > 39 && t < 43) { const q = sm(39, 42.6, t); this.lampGlow.scale.setScalar(0.01 + q * 3.4); this.lamp.material.color.setRGB(0.23 + q * 0.77, 0.21 + q * 0.7, 0.25 + q * 0.4); if (Math.random() < dt * 60) { const a = Math.random() * 6.28; spawn(new V3(pl.pos.x + Math.cos(a) * 0.5, pl.pos.y + 0.4 + Math.random() * 1.1, pl.pos.z + Math.sin(a) * 0.5), { x: (L.x - pl.pos.x) * 1.4, y: (L.y + 0.2 - pl.pos.y - 0.9) * 1.2, z: (L.z - pl.pos.z) * 1.4 }, { color: 0xffd98a, life: 0.8, size: 0.22, drag: 0 }); } }
      this.once('lit', 42.6, () => { sfx('brazier'); sfx('wisp'); rumble(0.6, 0.6, 500); burst(L.clone().setY(L.y + 0.3), { n: 60, color: 0xffd98a, speed: 5, life: 1.1, size: 0.35 }); }); this.once('fall', 43.9, () => sfx('thud')); this.say('f', 44.3, 'Sable', 'You did it! It\'s... Hey. Hey! Oh, no.', 2.8); this.once('black', 45.4, () => G.ui.fadeTo(1, 1.4));
    }
    this.sky(dt); if (t < DARK) return;
    // black. An older save goes back to where it was; a new one sleeps for three years
    this.clear(); G.ui.skipHint(false); if (this.old) { this.stop(); pl.teleport(this.from, this.yaw0); G.region = G.state.checkpoint; showLevel(G, G.levelOf(G.state.checkpoint)); G.snapCamera(); G.ui.fadeTo(0, 1.2); G.ui.showHud(true); this.after?.(); return; }
    this.stage = 'wake'; this.t = 0; this.said = {}; this.day = 0; G.join('ember');
  }
  sky(dt) { // the crack, the break, the pieces coming down
    const G = this.G, H = G.house, t = this.t, c = G.camera.position; this.crack.visible = t > CRACK && t < BREAK + 1.4; this.crack.position.copy(G.camView ? G.camView.pos : c); if (this.crack.visible) { for (const q of this.parts) q.m.visible = t - CRACK > q.t * 1.5; const k = t < BREAK ? 1 : Math.max(0, 1 - (t - BREAK) / 1.4); this.crackMat.color.setRGB(k, 0.96 * k, 0.86 * k); if (k < 0.5) this.crack.visible = false; }
    this.once('crack', CRACK, () => { sfx('thunder'); G.shake(0.5); rumble(0.7, 0.5, 700); }); this.once('low', CRACK - 0.9, () => { sfx('growl', 0.7); rumble(0.3, 0.1, 800); G.shake(0.12); }); this.once('up', CRACK + 1.4, () => { sfx('thunder', 0.7); G.shake(0.3); });
    this.once('break', BREAK, () => { sfx('heart'); sfx('thunder'); sfx('terra'); G.shake(1); rumble(1, 1, 1200); G.ui.flash(0.9, '#fff3d0'); });
    this.apart = Math.max(0, t - BREAK) / 1.6; this.day = 1 - sm(21, 29.5, t);
    for (const b of this.bits) { const k = (t - b.t0) / b.T; b.c.visible = k > 0 && k < 1; if (!b.c.visible) { if (k >= 1 && !b.done) { b.done = 1; sfx('thud', 0.4); G.shake(0.1); } continue; } const e = k * (0.6 + 0.4 * k); b.c.position.lerpVectors(b.a, b.b, e); b.c.position.y += Math.sin(Math.min(1, e) * Math.PI) * b.up; b.c.rotation.x += dt * 2; b.c.rotation.z += dt * 1.4; for (let i = 0; i < 2; i++) spawn(v.copy(b.c.position).add(new V3((Math.random() - 0.5) * 4, (Math.random() - 0.5) * 4, (Math.random() - 0.5) * 4)), { x: 0, y: 2, z: 0 }, { color: i ? 0xff9a3a : 0x5a4a50, life: i ? 1.1 : 2.4, size: i ? 5 : 7, drag: 0 }); }
    if (t > LAND - 2.2 && t < DARK) { const k = Math.min(1, (t - LAND + 2.2) / 2.2), to = H.w(-3.4, 0, 6.4); to.y = groundAt(to.x, to.z, H.p.y + 3) + 0.12; this.egg.visible = true; this.egg.position.set(to.x - (1 - k) * 34, to.y + (1 - k * k) * 48, to.z + (1 - k) * 30); if (k < 1) { this.egg.scale.setScalar(4 - 3 * k); spawn(this.egg.position, { x: 0, y: 1, z: 0 }, { color: 0xffb050, life: 1.2, size: 1.2, drag: 0 }); } else this.once('egg', LAND, () => { sfx('pop'); burst(to, { n: 30, color: 0xffc860, speed: 4, life: 0.8, size: 0.3 }); this.egg.scale.setScalar(1); }); if (t > 35) this.egg.visible = false; }
  }
  clear() { const G = this.G; for (const g of this.gone) if (!g.dead) g.obj.visible = true; G.scene.remove(this.crack); for (const q of this.parts) q.m.geometry.dispose(); for (const b of this.bits) { G.scene.remove(b.c); b.c.userData.rock.geometry.dispose(); } this.bits = []; this.egg.visible = false; this.lantern.visible = false; this.apart = 0; world.beams.visible = this.beams; this.sable(this.keep, 0.6); }

  // ----- three years later -----
  wake(dt) {
    const G = this.G, pl = G.player, t = this.t, e = G.wisps.ember, bed = P('home', 0.6, 2.2); pl.pos.copy(bed); pl.yaw = 2.3; this.anim = 'Lie_Idle'; const n = bed.clone().add(new V3(Math.sin(pl.yaw) * -0.55, 0.62, Math.cos(pl.yaw) * -0.55)); // about an inch from your nose
    if (t < 2.2) { G.camView = { pos: bed.clone().add(new V3(1.6, 1.1, 1.8)), at: bed.clone().setY(bed.y + 0.35), fov: 40 }; return; } this.once('in', 2.2, () => { G.ui.fadeTo(0, 2.2); G.ui.skipHint(false); });
    e.obj.visible = true; e.obj.position.copy(n).add(v.set(Math.sin(t * 3.1) * 0.05, Math.abs(Math.sin(t * 4)) * 0.1, 0)); const k = sm(2.2, 12, t); G.camView = { pos: bed.clone().add(new V3(1.5 - k * 0.3, 1.0 + k * 0.5, 2 + k * 0.5)), at: bed.clone().lerp(G.keeper.pos, 0.2 * k).setY(bed.y + 0.4 + k * 0.35), fov: 42 };
    this.say('a', 3.4, 'Ember', 'He\'s moving! Sable, he\'s moving!', 2.6); this.say('b', 6.2, 'Sable', 'You said that on Monday.', 2.3); this.say('c', 8.7, 'Ember', 'That was a beetle. This is really him.', 2.8);
    if (t > 11.2) this.anim = 'Lie_StandUp'; this.once('bowl', 11.7, () => { sfx('clang'); burst(G.keeper.pos.clone().setY(G.keeper.pos.y + 0.8), { n: 14, color: 0xd8a860, speed: 2.5, life: 0.5, size: 0.2 }); });
    if (t > 12.8) this.once('talk', 12.8, () => this.talk());
  }
  talk() {
    const G = this.G; this.stop(); G.player.play('Idle', 0.3); G.player.lastSafe.copy(G.player.pos); G.story.scene([
      ['sable', 'Oh. Hello. Don\'t get up. No, do. Can you?', 'This is Ember. Ember\'s small, but...'], ['ember', 'Medium.', 'Tell him how long he\'s been asleep.'], ['sable', 'I was getting to that.'], ['ember', 'Three years!'],
      ['sable', 'Ember! ...Yes. It\'s three years. I put a blanket on you when it snowed.', 'You remember the sun breaking? We haven\'t had a morning since. Nothing grows.', 'The pieces came down all over the islands. If we got them back, I think we could mend it.', 'There\'s one up that tower on Emberfall. It was a lot brighter last week.'],
      ['ember', 'So are we going? We\'re going.'], ['sable', 'He\'s been awake for one minute.', 'At least have some soup. Where did I put the soup?']], () => { sfx('wisp'); G.ui.banner('three years later', 'The Long Night', 'Fourteen pieces of the sun'); G.save(); this.after?.(); });
  }
  stop() { const G = this.G; this.playing = false; this.day = null; if (G.hang === this) G.hang = null; G.camView = null; G.wisps.ember.obj.visible = true; for (const k in G.wisps) if (G.wisps[k].friend) G.wisps[k].obj.visible = true; G.state.road.said.dawn = 1; G.save(); }

  // the hooks every module in G.extras has
  fireAt() { return false; }
  waterAt() { return false; }
  gust() {}
  targets() {}
  solidHit() { return false; }
  pound() {}
  interact() { return null; }
  update() {}
}
