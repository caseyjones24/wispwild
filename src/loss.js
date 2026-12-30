// The night she came (docs/the-story.md, from "That night, at home" to the end of part one). Nine pieces are in the lighthouse and Sable makes
// supper; a rocket goes up and the whole world throws a party; and in the middle of the crowd Lark claps, with both hands. You run home across the
// bridge as the lamps go out, and get there too late: she has every piece, three of your four wisps, and Sable goes with her. What is left is
// Ember, who is furious and has never burned so hot, a box of letters, Juniper, and a ship that comes in by itself.
// State key `loss` { supper, party, done: 1 each, taken: [pieces], wisps: [wisps still gone], old: 1 (the sun was mended before this was written) }.
// `G.hang` is this module while you sit at supper. Test: tools/losstest.js.
import * as THREE from 'three';
import { P, groundAt, world } from './world.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { showLevel, placeNew } from './levels.js';
import { Actor } from './kin.js';
import { animations } from './cast.js';
import { chunk, PIECES, hasPiece } from './road.js';

const V3 = THREE.Vector3, v = new V3(), FIRST = PIECES.slice(0, 9), HOME = PIECES.slice(0, 10);
const LET = { // strokes on a grid one wide and 1.4 high
  P: [[0, 0, 0, 1.4], [0, 1.4, 0.8, 1.3], [0.8, 1.3, 0.8, 0.75], [0.8, 0.75, 0, 0.65]], A: [[0, 0, 0.45, 1.4], [0.45, 1.4, 0.9, 0], [0.18, 0.5, 0.72, 0.5]],
  R: [[0.8, 0, 0.8, 1.4], [0.8, 1.4, 0, 1.3], [0, 1.3, 0, 0.75], [0, 0.75, 0.8, 0.65], [0.5, 0.68, 0, 0]], T: [[0, 1.4, 0.9, 1.4], [0.45, 1.4, 0.45, 0]], Y: [[0, 1.4, 0.45, 0.7], [0.9, 1.4, 0.45, 0.7], [0.45, 0.7, 0.45, 0]],
}; // the R is backward. Fitch did the lettering

export class Loss {
  constructor(G) {
    this.G = G; const s = G.state; this.t = 0; this.S = s.loss = { supper: 0, party: 0, done: 0, taken: [], wisps: [], ...(s.loss || {}) }; if (s.sunEnd && !this.S.done) { this.S.supper = this.S.done = this.S.old = 1; }
    this.mode = null; this.ch = []; this.gloom = 0; /* how dark it is, for main.js */ this.frame = null; /* a camera of our own while people talk */ this.bed = P('home', 0.6, 2.2);
    const lark = this.lark = new Actor('lark', this.bed, G.scene, 'home'), june = this.june = new Actor('juniper', this.bed, G.scene, 'home'); lark.model.visible = false; lark.flame.g.visible = false; june.model.visible = false; june.person.wear(G.lands.holl.coat());
    // the dent you slept in for three years
    const g = new THREE.CircleGeometry(1, 28).rotateX(-Math.PI / 2), m = new THREE.Mesh(g, new THREE.MeshBasicMaterial({ color: 0x10180c, transparent: true, opacity: 0.32, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -3, polygonOffsetUnits: -3 })); m.scale.set(0.55, 1, 1.05); m.rotation.y = 2.3; m.position.copy(this.bed).y += 0.05; m.userData.crisp = true; m.userData.level = 'home'; G.scene.add(m); this.dent = m;
    if (this.S.done && !this.S.old) this.empty();
  }
  // ----- where things stand -----
  get on() { return !!this.mode; }
  canSup() { const s = this.G.state; return !this.S.supper && FIRST.every((q) => hasPiece(s, q)) && !this.G.road.waiting(); }
  due() { return !!this.S.supper && !this.S.done; } // the party ends the way it ends
  at(who) { return who === 'lark' && this.lark.model.visible ? this.lark.pos : who === 'juniper' && this.june.model.visible ? this.june.pos : null; }
  gone() { return !!this.S.done && !this.S.old && !this.G.state.sunEnd; }
  get still() { return this.mode === 'supper' || this.mode === 'rocket' || this.mode === 'going' || this.mode === 'gone'; } // you can't walk away from these
  put(a, p, look, lv = 'home') { a.pos.copy(p); a.pos.y = groundAt(p.x, p.z, p.y + 3); if (look) a.yaw = Math.atan2(look.x - p.x, look.z - p.z); a.lv = lv; a.model.userData.level = lv; a.watch = false; a.model.visible = true; a.model.position.copy(a.pos); a.play('Idle'); if (a.flame) { a.flame.g.userData.level = lv; a.flame.g.visible = true; } placeNew(a.model); if (a.flame) placeNew(a.flame.g); }
  hide(a) { a.model.visible = false; if (a.flame) a.flame.g.visible = false; }
  empty() { // the lighthouse with nothing in it, and nobody home
    const G = this.G, k = G.keeper; if (world.beams) world.beams.visible = false; if (G.lampGlow) G.lampGlow.visible = false; k.model.visible = false; if (k.flame) k.flame.g.visible = false; G.absent = true;
  }

  // ----- supper -----
  supper() {
    const G = this.G, pl = G.player, b = this.bed, k = G.keeper; this.mode = 'supper'; this.gloom = 0.85; this.keep = k.pos.clone(); G.hang = this; pl.pos.copy(b); pl.vel.set(0, 0, 0); const s = b.clone().add(new V3(1.5, 0, -0.75)); s.y = groundAt(s.x, s.z, b.y + 2); k.pos.copy(s); k.model.position.copy(s); k.model.rotation.y = Math.atan2(b.x - s.x, b.z - s.z); this.seat(k, true);
    G.story.scene([['ember', 'You left a dent! There\'s a dent in the grass and it\'s shaped like you!'], ['sable', 'Leave him alone, Ember. He was very tired.', 'That roof still leaks, you know. You only did half.', 'Does anyone want more soup?'], ['ember', 'You always do that.'], ['sable', 'Do what?'], ['ember', 'Soup.'],
      ['sable', 'I couldn\'t get my lantern to light that night. I\'d found a hot little stone in the yard, so I put that in. Still nothing.', 'And you came down off my roof and lit it for me. I could see it was taking everything you had.', 'I could have stopped you. I held the lantern still.', 'That\'s why you slept so long. I\'m so sorry.'],
      ['ember', 'He\'s holding his bowl out. I think he wants more.', 'Can we watch the morning from here? When there is one? All three of us?'], ['sable', 'I\'ll bring a blanket.', 'Listen, there\'s something else. About the sun. I should\'ve...']], () => this.rocket());
  }
  seat(k, on) { const c = animations().find((a) => a.name === 'Sit_Floor_Idle'); if (!c) return; const a = this.sit ||= k.mixer.clipAction(c); if (on) { a.reset().play(); k.idle.stop(); } else { a.stop(); k.idle.reset().play(); } if (k.staff) k.staff.visible = !on; if (k.flame) k.flame.g.scale.setScalar(on ? 0.001 : 1); }
  rocket() { // over the hill, with one letter the wrong way round
    const G = this.G; this.mode = 'rocket'; this.t = 0; G.ui.showHud(false); const d = this.sky = new V3(0.5, 0, 0.87).normalize(), b = this.bed; this.word = b.clone().addScaledVector(d, 92).setY(b.y + 38); this.eye = b.clone().addScaledVector(d, -4.4).add(new V3(0.75, 0, -0.38)); this.eye.y = Math.max(b.y + 1.3, groundAt(this.eye.x, this.eye.z, b.y + 3) + 1.1); sfx('gust');
  }
  letters() { // PARTY, in sparks
    const G = this.G, d = this.sky, r = new V3(-d.z, 0, d.x), pts = [], col = [], c = new THREE.Color(), H = [0xffd060, 0xff7a5a, 0x7ad0ff, 0xff9ad0, 0x9af08a]; [...'PARTY'].forEach((ch, i) => { c.setHex(H[i]); for (const [x0, y0, x1, y1] of LET[ch]) { const n = Math.ceil(Math.hypot(x1 - x0, y1 - y0) * 20); for (let j = 0; j <= n; j++) { const x = (x0 + (x1 - x0) * j / n + i * 1.35 - 3.2) * 9.5, y = (y0 + (y1 - y0) * j / n - 0.7) * 11; pts.push(r.x * x, y, r.z * x); col.push(c.r, c.g, c.b); } } });
    const g = new THREE.BufferGeometry(); this.tgt = new Float32Array(pts); g.setAttribute('position', new THREE.BufferAttribute(new Float32Array(pts.length), 3)); g.setAttribute('color', new THREE.BufferAttribute(new Float32Array(col), 3)); const m = this.ink = new THREE.Points(g, new THREE.PointsMaterial({ size: 1.7, vertexColors: true, transparent: true, depthWrite: false, fog: false, blending: THREE.AdditiveBlending })); m.position.copy(this.word); m.frustumCulled = false; m.userData.global = true; G.scene.add(m);
  }
  skyStep(dt) {
    const G = this.G, t = this.t, b = this.bed; G.story.wisps(false); G.camView = { pos: this.eye, at: b.clone().addScaledVector(this.sky, 40).setY(b.y + 13), fov: 62 }; G.player.yaw = Math.atan2(this.sky.x, this.sky.z);
    if (t < 1.5) { const k = t / 1.5; v.copy(this.word); v.y = b.y - 10 + (this.word.y - b.y + 10) * k; for (let i = 0; i < 3; i++) spawn(v, { x: (Math.random() - 0.5) * 3, y: -4, z: (Math.random() - 0.5) * 3 }, { color: 0xffd890, life: 0.9, size: 1.6, drag: 0 }); return; }
    if (!this.ink) { this.letters(); sfx('thunder'); sfx('fanfare'); rumble(0.6, 0.5, 400); G.ui.flash(0.5, '#fff0c0'); G.ui.call('Ember', 'Party! It says party! What\'s a party?', 4); }
    const a = this.ink.geometry.attributes.position, q = t - 1.5, k = 1 - Math.exp(-q * 5), f = Math.max(0, q - 3); for (let i = 0; i < a.count; i++) { a.array[i * 3] = this.tgt[i * 3] * k; a.array[i * 3 + 1] = this.tgt[i * 3 + 1] * k - f * f * 1.8 * (1 + (i % 5) * 0.3); a.array[i * 3 + 2] = this.tgt[i * 3 + 2] * k; } a.needsUpdate = true; this.ink.material.opacity = Math.max(0, 1 - f / 2);
    if (t > 6.2) { G.scene.remove(this.ink); this.ink.geometry.dispose(); this.ink.material.dispose(); this.ink = null; this.mode = null; if (G.hang === this) G.hang = null; G.camView = null; this.S.supper = 1; const p = G.keeper; this.gloom = 0; this.seat(p, false); G.story.wisps(true); p.pos.copy(this.keep); p.model.position.copy(this.keep); G.ui.showHud(true); G.snapCamera(); G.ui.banner('everybody\'s invited', 'Morrow Fair', 'Follow the hot air past Hushpeak'); G.ui.objective('Go to the party at Morrow Fair', 14); G.save(); }
  }
  swing(dt) { const pl = this.G.player; pl.vel.set(0, 0, 0); pl.hangPose(dt, this.G, 0, 0, 'Sit_Floor_Idle'); pl.grounded = true; }

  // ----- the party, until it isn't -----
  party() { // you've come down off the rocket; everybody is cheering
    const G = this.G, F = G.lands.fair, J = F.a.juniper, p = G.player.pos; this.S.party = 1; this.mode = 'party'; const d = v.set(p.x - J.pos.x, 0, p.z - J.pos.z).normalize(), at = J.pos.clone().add(new V3(-d.z * 7 - d.x * 2, 0, d.x * 7 - d.z * 2)); this.put(this.lark, at, p, 'fair'); this.hide(this.june); this.crowd(at, p); const pieces = G.state.road; pieces.got.fair = 1; G.road.holding = true; G.save();
    G.story.scene([['agnes', 'Look at that! You could see it from anywhere!'], ['do', () => { this.lark.play('Cheer'); sfx('fanfare'); const l = this.lark.pos, f = v.set(p.x - l.x, 0, p.z - l.z).normalize(), e = l.clone().addScaledVector(f, 5).add(new V3(-f.z * 1.1, 1.7, f.x * 1.1)), a = l.clone().setY(l.y + 1.25); this.frame = () => ({ pos: e.addScaledVector(f, -0.004), at: a, fov: 40 }); }], ['ember', 'Hey, it\'s Lark! Lark came!', 'She\'s got her hand out of her pocket. She\'s clapping!'], ['do', () => { this.frame = null; }], ['juniper', 'That\'s her.', 'She\'s the lady who told me to sit down at the well.'], ['do', () => { this.gloom = 0.75; const l = this.lark.pos.clone(), e = l.clone().lerp(p, 0.6).add(new V3(0, 3.4, 0)); this.frame = () => ({ pos: e, at: l.clone().setY(l.y + 2.4), fov: 58 }); this.hide(this.lark); G.ui.flash(0.7, '#05030c'); sfx('thunder'); G.shake(0.6); this.G.opening.day = 0.04; F.out = true; }], ['ember', 'The lamps are going out. All of them!', 'The lighthouse! Come on! Run!']], () => { this.frame = null; G.ui.fadeTo(1, 0.7); this.mode = 'going'; this.t = 0; });
  }
  crowd(at, p) { // they've all come running to see you land
    const F = this.G.lands.fair, f = v.set(at.x - p.x, 0, at.z - p.z).normalize(), S = [[1.3, -1.6], [1.5, 1.6], [2.8, -0.5], [2.9, 0.9], [3.2, -2.6], [3, 2.8], [4.6, 0.2], [4.6, -1.7], [4.5, 2]]; let i = 0;
    for (const id of ['moss', 'nell', 'bram', 'wren', 'tully', 'hesper', 'dot', 'marl', 'cobb']) { const a = F.a[id], q = S[i++]; if (!a) continue; a.pos.set(at.x + f.x * q[0] - f.z * q[1], 0, at.z + f.z * q[0] + f.x * q[1]); a.pos.y = groundAt(a.pos.x, a.pos.z, at.y + 3); a.watch = false; a.yaw = Math.atan2(-f.x, -f.z); a.play('Cheer', false, 0.85 + (i % 4) * 0.1); }
  }
  run() { // home across the bridge
    const G = this.G, pl = G.player; this.mode = 'run'; this.t = 0; this.gloom = 0.7; pl.frozen = false; { const F = G.lands.fair; for (const id in F.a) if (F.spot[id] && !F.a[id].watch) { F.a[id].stand(F.spot[id]); F.a[id].watch = true; } } const from = new V3(0, 0, -96); from.y = groundAt(0, -96, 20) + 0.1; G.keeper.model.visible = false; if (G.keeper.flame) G.keeper.flame.g.visible = false; this.calm = G.peace; G.peace = true; pl.teleport(from, 0); G.region = 'home'; showLevel(G, 'home'); G.needWorld?.('home'); G.level = 'home'; G.turnCamera(Math.PI, 0.12); G.snapCamera(); G.opening.day = 0.04; G.ui.showHud(true); G.ui.fadeTo(0, 0.8); this.n = 9; this.said = 0; G.state.checkpoint = 'home'; if (world.beams) world.beams.visible = true; if (G.lampGlow) G.lampGlow.visible = true;
    this.put(this.lark, G.road.door.clone().add(new V3(0.9, 0, 0.7)), new V3(0, 0, -12)); this.ring(); G.ui.objective('Get to the lighthouse!', 20); sfx('growl');
  }
  ring() { for (const c of this.ch) this.G.scene.remove(c); this.ch = []; for (let i = 0; i < 9; i++) { const c = chunk(0.3, i + 3); c.visible = false; c.userData.level = 'home'; this.ch.push(c); this.G.scene.add(c); } }
  runStep(dt) { // the light goes out of it one piece at a time, and it's always one ahead of you
    const G = this.G, p = G.player.pos, D = G.road.door, d = Math.hypot(p.x - D.x, p.z - D.z), left = Math.min(this.n, Math.floor(Math.max(0, d - 6) / 9.4), Math.max(0, 9 - Math.floor(this.t / 2.4))); if (left < this.n) { const c = this.ch[this.n - 1]; this.n = left; for (let i = left; i < 9; i++) this.ch[i].visible = true; c.position.copy(G.road.top); burst(G.road.top, { n: 40, color: 0xffd98a, speed: 10, life: 0.8, size: 0.7 }); sfx('pop'); sfx('growl', 0.5); G.shake(0.25); rumble(0.5, 0.2, 200); }
    if (G.lampGlow) G.lampGlow.scale.setScalar(4 + this.n * 2.4); if (world.beams) world.beams.visible = this.n > 0 && Math.sin(this.t * 31) > -0.7; this.orbit(dt);
    if (this.t > 1.2 && !this.said) { this.said = 1; G.ui.call('Ember', 'It\'s getting darker! Faster!', 3); } if (this.t > 5 && this.said === 1) { this.said = 2; G.ui.call('Juniper', 'I\'m right behind you! Don\'t wait for me!', 3); } if (d < 6.5 || this.t > 45) this.thief();
  }
  orbit(dt) { const L = this.lark.pos; this.ch.forEach((c, i) => { if (!c.visible) return; const a = i / 9 * 6.283 + this.G.time * 0.9; v.set(L.x + Math.cos(a) * 1.35, L.y + 2.5 + Math.sin(a * 2 + this.G.time) * 0.25, L.z + Math.sin(a) * 1.35); c.position.lerp(v, Math.min(1, dt * 3.4)); c.userData.rock.rotation.y += dt * 2; }); }

  // ----- the lighthouse -----
  thief() {
    const G = this.G, pl = G.player, D = G.road.door, L = this.lark.pos, S = this.S; this.mode = 'thief'; this.n = 0; for (const c of this.ch) c.visible = true; if (G.lampGlow) G.lampGlow.visible = false; if (world.beams) world.beams.visible = false; const q = new V3(L.x + 3, 0, L.z + 0.6); q.y = groundAt(q.x, q.z, L.y + 3) + 0.05; pl.teleport(q, Math.atan2(L.x - q.x, L.z - q.z)); pl.gliding = false; pl.sail.visible = false; this.lark.yaw = Math.atan2(q.x - L.x, q.z - L.z); G.ui.objective('', 0.01);
    const taken = ['gale', 'terra', 'tide'].filter((k) => G.state.wisps.includes(k)), sab = () => { const k = G.keeper, z = new V3(D.x - 0.4, 0, D.z + 3.1); z.y = groundAt(z.x, z.z, D.y + 3); k.pos.copy(z); k.model.position.copy(z); k.model.visible = true; if (k.flame) k.flame.g.visible = true; };
    G.story.scene([['lark', 'You\'ve been so good at this. I couldn\'t wake a single one. They just go cold on me.'], ['do', () => { G.road.holding = false; G.road.piece.visible = false; const c = chunk(0.4, 21); c.position.copy(pl.pos).y += 2.4; this.ch.push(c); G.scene.add(c); sfx('gust'); rumble(0.7, 0.5, 300); S.taken = HOME.concat(PIECES.slice(10, 13)).filter((x) => G.state.road.got[x.id]).map((x) => x.id); }], ['ember', 'Hey! Those are ours! We found those!'],
      ['do', () => { S.wisps = taken; for (const k of taken) { const w = G.wisps[k]; burst(w.obj.position.copy(pl.pos).setY(pl.pos.y + 2), { n: 34, color: w.color, speed: 6, life: 0.9, size: 0.5 }); this.lose(k); } G.slotWisps(); sfx('wisp'); sfx('hurt'); rumble(0.9, 0.7, 500); G.shake(0.4); }], ['ember', 'Gale! Terra! Tide! Give them back!', 'You can\'t just grab me! You have to ask!'], ['do', () => { burst(L.clone().setY(L.y + 1.4), { n: 50, color: 0xff8a30, speed: 7, life: 0.7, size: 0.5 }); sfx('ember'); sfx('hurt'); this.lark.play('Hit_A', true, 0.9); }],
      ['lark', 'Ow.', 'I\'d have left you one, you know. For a night-light.'], ['do', sab], ['sable', 'Lark?'], ['lark', 'Oh, there you are. You\'re late.']], () => { this.mode = 'gone'; this.t = 0; G.ui.showHud(false); this.eye = pl.pos.clone().add(new V3(3.4, 2.6, 2.6)); });
  }
  lose(k) { const w = this.G.wisps[k], s = this.G.state, i = s.wisps.indexOf(k); if (i >= 0) s.wisps.splice(i, 1); w.friend = false; w.obj.visible = false; w.obj.position.y = -900; w.home.y = -900; if (s.slot1 === k) s.slot1 = null; if (s.slot2 === k) s.slot2 = null; }
  // she comes back stronger, whoever she is. Gives the wisp back; one that had already grown is worth a heart instead
  back(k) {
    const G = this.G, S = this.S, s = G.state, i = S.wisps.indexOf(k); if (i < 0) return false; S.wisps.splice(i, 1); G.join(k); const w = G.wisps[k]; w.obj.visible = true; w.obj.position.copy(G.player.pos).y += 2; if (G.bond.evolved(k)) { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; G.ui.banner('back with you', { gale: 'Gale', terra: 'Terra', tide: 'Tide' }[k], 'You feel stronger: one more heart'); sfx('wisp'); } else G.bond.evolve(k); G.save(); return true;
  }
  goneStep(dt) { // she holds out her arm, and Sable takes it
    const G = this.G, L = this.lark.pos, k = G.keeper, t = this.t; G.camView = { pos: this.eye, at: L.clone().lerp(k.pos, 0.5).setY(L.y + 1.1), fov: 50 }; this.orbit(dt); if (t < 2.2) { v.set(L.x - k.pos.x, 0, L.z - k.pos.z); const d = v.length(); if (d > 1.1) { k.pos.addScaledVector(v, dt * 1.5 / d); k.pos.y = groundAt(k.pos.x, k.pos.z, L.y + 2); k.model.position.copy(k.pos); k.model.rotation.y = Math.atan2(v.x, v.z); } return; }
    if (this.lark.model.visible) { for (const q of [L, k.pos]) burst(v.copy(q).setY(q.y + 1), { n: 46, color: 0x2a1e3c, speed: 5, life: 1.2, size: 1.1 }); this.hide(this.lark); for (const c of this.ch) G.scene.remove(c); this.ch = []; this.empty(); sfx('gust'); G.shake(0.3); }
    if (t > 4.2 && !this.fade) { this.fade = 1; G.ui.fadeTo(1, 1); } if (t > 5.6) { this.fade = 0; this.letterBox(); }
  }

  // ----- what's left -----
  letterBox() {
    const G = this.G, H = G.house, pl = G.player; this.mode = 'left'; this.gloom = 0.35; const j = H.yard.clone(); this.put(this.june, j, null); const q = H.w(1.6, 0, 9.4); q.y = groundAt(q.x, q.z, H.p.y + 3) + 0.05; pl.teleport(q, Math.atan2(j.x - q.x, j.z - q.z)); this.june.yaw = Math.atan2(q.x - j.x, q.z - j.z); G.ui.fadeTo(0, 1.4);
    G.story.scene([['juniper', 'There\'s another room back there. Under the hole in the roof.', 'There\'s a little bed in it, and a hat on a hook. It\'s much too small for Orrin.', 'And there\'s a box of letters. Forty-one of them, all from the sun.', 'Nobody\'s opened them. Not one.'],
      ['ember', 'She took Gale. She took Terra. She took Tide!', 'I\'m so angry I could set fire to the SEA!'], ['do', () => { const s = G.state; if (G.bond.evolved('ember')) { s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; } else G.bond.evolve('ember', true); const w = G.wisps.ember.obj.position; burst(w, { n: 120, color: 0xff7a20, speed: 14, life: 1.2, size: 0.9, up: 4 }); sfx('brazier'); sfx('evolve'); G.shake(0.5); rumble(1, 0.8, 500); }],
      ['juniper', 'Ember. Look at you. You\'re enormous.'], ['ember', 'Medium!'], ['do', () => { G.state.ship = 1; G.state.shipAt = 'home'; G.voyage.reveal(true); sfx('thud'); sfx('clang'); }], ['juniper', 'What was that?', 'It\'s a ship. It just bumped into the island, all by itself. There\'s nobody on it.', 'It says Wayfarer on the side.'], ['ember', 'That\'s Orrin\'s! We can go after her!', 'And there are four pieces she hasn\'t got yet. We could get there first!'], ['juniper', 'Can you sail?', 'No? Me neither.']], () => this.finish());
  }
  finish() {
    const G = this.G, s = G.state; this.mode = null; this.gloom = 0; this.S.done = 1; G.peace = this.calm; G.opening.day = null; G.lands.fair.out = false; s.wonders.cinder = 1; s.checkpoint = 'home'; G.story.S.told = Math.max(1, G.story.S.told); G.ui.showHud(true); G.snapCamera(); G.ui.banner('part two', 'The Cold Road', 'Four pieces left'); sfx('heart'); G.ui.objective('Get on Orrin\'s ship, off the west cliff', 14); G.ui.hint('Ember throws three bolts at once now, and a fire Ember lights sends you much higher.', 10); G.save();
  }

  // the hooks every module in G.extras has
  fireAt() { return false; }
  waterAt() { return false; }
  gust() {}
  targets() {}
  solidHit() { return false; }
  pound() {}
  interact(p) { return this.gone() && !this.mode && !this.G.dawn.night && this.june.model.visible && p.distanceTo(this.june.pos) < 3.2 ? { html: '<span class="btn x">X</span> Talk to Juniper', act: () => this.talk() } : null; }
  talk() { const l = [['You don\'t need to know how to sail. I looked. It only does one thing, and that\'s go where Orrin went.', 'I\'ll sit up front and shout if we\'re about to hit something.'], ['I read the back of one of the envelopes. It says "Please write back."', 'I don\'t think anyone did.'], ['Sable didn\'t even look surprised. Did you see that? She looked sorry.']]; this.nth = (this.nth ?? -1) + 1; if (this.nth < l.length) this.G.ui.say('Juniper', l[this.nth]); else this.G.cold.chat('There\'s a whole box of these. I\'ve been putting them in order.'); }
  next() { // where the story points between the Hush and the ship
    const G = this.G, s = G.state; if (this.mode === 'run') return { t: 'Get to the lighthouse!', at: G.road.door }; if (this.canSup()) return { t: 'Have supper with Sable', at: G.keeper.pos }; if (this.S.supper) return { t: 'Go to the party at Morrow Fair', at: null }; const q = FIRST.find((x) => !hasPiece(s, x)); return { t: q ? `Get the piece of the sun at ${q.name}` : 'Go home to Sable', at: null };
  }
  update(dt) {
    this.t += dt; const G = this.G, S = this.S; if (G.mode === 'title') return; for (const k of S.wisps) if (G.wisps[k].obj.visible || G.wisps[k].friend) this.lose(k); if (this.gone() && !this.mode && !G.dawn.sable && (G.keeper.model.visible || world.beams.visible)) this.empty(); if (G.absent && !this.gone() && !this.mode) { G.absent = false; G.keeper.model.visible = true; if (G.keeper.flame) G.keeper.flame.g.visible = true; world.beams.visible = true; if (G.lampGlow) G.lampGlow.visible = true; }
    if (this.gone() && !this.mode && !G.dawn.night && !this.june.model.visible) this.put(this.june, G.house.yard, null);
    for (const a of [this.lark, this.june]) if (a.model.visible) a.update(dt, G);
    if (this.mode === 'rocket') this.skyStep(dt); else if (this.mode === 'going') { if (this.t > 1) this.run(); } else if (this.mode === 'run') this.runStep(dt); else if (this.mode === 'thief') this.orbit(dt); else if (this.mode === 'gone') this.goneStep(dt); else if (S.party && !S.done && !this.mode && G.mode === 'play' && !G.ui.dialogueActive() && !G.camView) this.run(); /* the game was closed in the middle of it */
  }
}
