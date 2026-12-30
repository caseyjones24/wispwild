// Tidewell's story (docs/the-story.md, "On the crossing to Tidewell" and "Tidewell"). On the way there a lamp comes walking over the water, and
// Juniper gives Lark the three new pieces; Lark cries, and takes them, and goes. Then, once the three conches have sounded (tide.js), the sea
// round the isle goes right out. A path runs down the bare sea bed to an old diving bell with a rusted hatch, where Orrin is telling a joke to
// the last piece of the sun. Heat the hatch and douse it and it cracks; then you both run for it with the sea coming back. The letter from the
// clock was never Orrin's. State key `deep` ({ bow, out, open, done, wheel }). Test: tools/coldtest.js h, i, j.
import * as THREE from 'three';
import { P, groundAt, colliders, ramps, TIDE } from './world.js';
import { patchLit, makeWater } from './shaders.js';
import { glowSprite, lightBeam, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Actor } from './kin.js';
import { chunk } from './road.js';

const V3 = THREE.Vector3, v = new V3(), HIGH = 1.45, LOW = -19.5, TH = 0.96, SEG = 12, LEN = 12.5, HALF = 4.6; // the outer sea at its height and right out; which way the path leaves the rim; its pieces
const BOW = [
  ['juniper', "It's all right. I've got this.", "Lark? I'm Juniper. I've been reading your letters. I hope that's okay.", "I know about Isa. I know about all of it. I'm so sorry nobody came.", "These are yours. You can have them back."],
  ['lark', "Oh.", "That's the kindest thing anyone's done for me in nineteen years."],
];
const GONE = [
  ['juniper', "She was crying. She meant it. I know she meant it."],
  ['ember', "She TOOK them!"],
  ['juniper', "The letter said she'd let go."],
  ['ember', "Then the letter's wrong!"],
];
const HATCH = [
  ['orrin', "Oh. Hello.", "Please be real. I only have the one goat joke."],
  ['ember', "Are you ORRIN? We thought you were dead!"],
  ['orrin', "So did I, for the first month. Then I got company.", "Is that noise what I think it is?"],
  ['ember', "It's the sea! It's coming back! Run!"],
];
const SLANT = [
  ['juniper', "You're Orrin. You're really Orrin."],
  ['orrin', "What's left. Three years in a bucket. What did I miss?"],
  ['juniper', "We found your letter. The one in the clock. We did what it said."],
  ['orrin', "...", "I didn't write that."],
  ['juniper', "It's signed."],
  ['orrin', "There isn't a single joke in it.", "It slants left. That's Lark. She always smudged."],
  ['juniper', "I knew that writing. I've been reading it for weeks. I told myself I didn't."],
];
const WHEEL = [
  ['ember', "Why did you break it, though?"],
  ['orrin', "She was keeping all of it. Every day a little more. I begged her.", "I thought if I cracked it, some would get out. I didn't know it would do that.", "Nobody's laughing. No. Fair enough."],
  ['ember', "Was she inside?"],
  ['orrin', "Yes."],
  ['orrin', "You're a bright little thing, aren't you? Where did Sable say she found...", "Is anybody hungry? I'm hungry. I've had nothing but seaweed for three years."],
];

export class Deep {
  constructor(G) {
    this.G = G; this.S = G.state.deep = { ...(G.state.deep || {}) }; const S = this.S; if (G.state.heart12) S.bow = S.out = S.open = S.done = 1; this.t = 0; this.mode = null; this.hot = 0; this.hits = 0; this.y = S.out && !S.done ? LOW : HIGH; this.said = {}; const lv = (o) => { o.userData.level = 'tide'; G.scene.add(o); return o; };
    // the sea outside the rim
    const w = this.sea = lv(makeWater(300)); w.geometry = new THREE.RingGeometry(52, 300, 96, 6).rotateX(-Math.PI / 2); w.renderOrder = 2; w.material.side = THREE.DoubleSide; w.position.set(TIDE.x, TIDE.y + this.y, TIDE.z);
    // the path down the sea bed
    const dx = Math.sin(TH), dz = Math.cos(TH); let r = 0, last = null; for (; r < 90; r += 0.5) { const x = TIDE.x + dx * r, z = TIDE.z + dz * r, y = groundAt(x, z, TIDE.y + 30); if (y === -Infinity) break; last = new V3(x, y, z); }
    const pts = this.pts = [last.clone().addScaledVector(v.set(dx, 0, dz), -1.6)]; pts[0].y = groundAt(pts[0].x, pts[0].z, TIDE.y + 30); this.top = pts[0].clone(); let a = TH; for (let i = 0; i < SEG; i++) { a = TH + Math.sin(i * 1.25 + 0.4) * 0.62; const q = pts[pts.length - 1]; pts.push(new V3(q.x + Math.sin(a) * LEN, i === SEG - 1 ? q.y : q.y - (i ? 1.62 : 0.8), q.z + Math.cos(a) * LEN)); }
    for (let i = 0; i < SEG; i++) ramps.push({ a: pts[i], b: pts[i + 1], w: HALF });
    { const pos = [], col = [], idx = [], X = [-10, -7, -4.9, -1.6, 1.6, 4.9, 7, 10], Y = [-16, -3.4, -0.1, 0, 0, -0.1, -3.4, -16], sand = new THREE.Color(0xc8b48a), wet = new THREE.Color(0x8f8468), rock = new THREE.Color(0x4a5560), c = new THREE.Color(), N = SEG * 5;
      for (let i = 0; i <= N; i++) { const s = Math.min(SEG - 1e-4, i / 5), k = Math.floor(s), f = s - k, A = pts[k], B = pts[k + 1], pr = pts[Math.max(0, k - (f < 0.5 ? 1 : 0))], nx = pts[Math.min(SEG, k + (f < 0.5 ? 1 : 2))], tx = nx.x - pr.x, tz = nx.z - pr.z, L = Math.hypot(tx, tz) || 1; for (let j = 0; j < 8; j++) { const e = j === 0 || j === 7 || j === 1 || j === 6, n = Math.sin(i * 2.1 + j * 1.7) * (e ? 0.9 : 0); pos.push(A.x + (B.x - A.x) * f + tz / L * (X[j] + n), A.y + (B.y - A.y) * f + Y[j] + (e ? n * 0.6 : 0), A.z + (B.z - A.z) * f - tx / L * (X[j] + n)); c.copy(e ? rock : wet).lerp(sand, e ? 0.1 : 0.5 + 0.4 * Math.sin(i * 0.9 + j)); col.push(c.r, c.g, c.b); } if (i < N) for (let j = 0; j < 7; j++) { const q = i * 8 + j; idx.push(q, q + 1, q + 8, q + 1, q + 9, q + 8); } }
      const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); g.setIndex(idx); g.computeVertexNormals(); const m = lv(new THREE.Mesh(g, patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })))); m.receiveShadow = true; m.userData.crisp = true; this.bed = m; }
    // what the sea has been keeping: the ribs of a ship over the path, masts, weed, shells
    const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x4f3d30 })), weed = patchLit(new THREE.MeshLambertMaterial({ color: 0x3f8a56 })), coral = patchLit(new THREE.MeshLambertMaterial({ color: 0xd8705a })), iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5a3e })), along = (s) => { const k = Math.min(SEG - 1, Math.floor(s)), f = s - k, A = pts[k], B = pts[k + 1], L = Math.hypot(B.x - A.x, B.z - A.z); return { x: A.x + (B.x - A.x) * f, y: A.y + (B.y - A.y) * f, z: A.z + (B.z - A.z) * f, tx: (B.x - A.x) / L, tz: (B.z - A.z) / L }; }; this.along = along;
    for (let i = 0; i < 7; i++) { const q = along(4.2 + i * 0.36), m = lv(new THREE.Mesh(new THREE.TorusGeometry(5.4 - Math.abs(i - 3) * 0.35, 0.3, 8, 28, Math.PI * (i % 3 === 1 ? 0.72 : 1)), wood)); m.position.set(q.x, q.y - 0.5, q.z); m.rotation.y = Math.atan2(q.tx, q.tz); m.castShadow = true; }
    for (const [s, off] of [[2.5, 0], [7.4, 0], [9.6, 0]]) { const q = along(s), m = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.34, 0.45, 9, 10), wood)); m.position.set(q.x, q.y + 0.42, q.z); m.rotation.set(Math.PI / 2, 0, Math.PI / 2 - Math.atan2(q.tx, q.tz), 'YXZ'); m.rotation.set(0, Math.atan2(q.tx, q.tz), Math.PI / 2, 'YXZ'); m.castShadow = true; for (let j = -4; j <= 4; j++) colliders.push({ x: q.x + q.tz * j + off, z: q.z - q.tx * j, r: 0.6, top: q.y + 0.75, bottom: q.y - 2 }); }
    { const n = 90, im = lv(new THREE.InstancedMesh(new THREE.ConeGeometry(0.2, 2.6, 5).translate(0, 1.3, 0), weed, n)), cm = lv(new THREE.InstancedMesh(new THREE.IcosahedronGeometry(0.6, 1), coral, 40)), m4 = new THREE.Matrix4(), e = new THREE.Euler(), q4 = new THREE.Quaternion(), sc = new V3(); for (let i = 0; i < n + 40; i++) { const q = along(0.7 + (i * 0.618 % 1) * (SEG - 1.2)), sd = i % 2 ? 1 : -1, o = sd * (3.7 + (i * 0.37 % 1) * 1.1), k = 0.6 + (i * 0.73 % 1) * 0.8; q4.setFromEuler(e.set(Math.sin(i) * 0.3, i, Math.cos(i * 2) * 0.3)); m4.compose(v.set(q.x + q.tz * o, q.y - 0.1, q.z - q.tx * o), q4, sc.set(k, k, k)); if (i < n) im.setMatrixAt(i, m4); else cm.setMatrixAt(i - n, m4); } im.castShadow = cm.castShadow = true; }
    // the diving bell
    const E = pts[SEG], q = along(SEG - 0.35), g = this.bell = lv(new THREE.Group()); this.at = new V3(q.x, q.y, q.z); g.position.copy(this.at); g.rotation.y = Math.atan2(-q.tx, -q.tz); const dome = new THREE.Mesh(new THREE.LatheGeometry([[2.5, 0], [2.5, 0.35], [2.2, 0.4], [2.15, 2.3], [1.75, 3.5], [0.95, 4.2], [0, 4.4]].map(([x, y]) => new THREE.Vector2(x, y)), 36), iron); dome.castShadow = true; g.add(dome); const loop = new THREE.Mesh(new THREE.TorusGeometry(0.5, 0.12, 8, 20), iron); loop.position.y = 4.8; g.add(loop);
    for (let i = 0; i < 16; i++) { const b = new THREE.Mesh(new THREE.SphereGeometry(0.1, 8, 6), iron), A = i / 16 * Math.PI * 2; b.position.set(Math.cos(A) * 2.18, 2.2, Math.sin(A) * 2.18); g.add(b); }
    this.hatchM = new THREE.MeshLambertMaterial({ color: 0x9a6240 }); const h = this.hatch = new THREE.Group(), d = new THREE.Mesh(new THREE.CylinderGeometry(1.05, 1.05, 0.3, 28), this.hatchM); d.rotation.x = Math.PI / 2; const wh = new THREE.Mesh(new THREE.TorusGeometry(0.45, 0.08, 8, 24), this.hatchM); wh.position.z = 0.32; h.add(d, wh); h.position.set(0, 1.35, 2.2); g.add(h); const hole = new THREE.Mesh(new THREE.CircleGeometry(0.98, 28), new THREE.MeshBasicMaterial({ color: 0xffb84a })); hole.position.set(0, 1.35, 2.24); g.add(hole); for (const s of [-1, 1]) { const wn = new THREE.Mesh(new THREE.CircleGeometry(0.32, 20), new THREE.MeshBasicMaterial({ color: 0xffc860 })); wn.position.set(s * 1.55, 2.0, 1.55); wn.rotation.y = s * 0.78; g.add(wn); } this.glow = glowSprite(0xffb84a, 7, 0.5); this.glow.position.set(0, 1.6, 2.6); g.add(this.glow); g.traverse((o) => { if (o.isMesh) o.userData.crisp = true; }); this.face = new V3(this.at.x - q.tx * 2.4, this.at.y + 1.35, this.at.z - q.tz * 2.4); colliders.push({ x: this.at.x, z: this.at.z, r: 2.4, top: this.at.y + 4.4, bottom: this.at.y - 3 });
    this.beam = lightBeam(0xffd98a, 20, 0.9); this.beam.position.copy(this.top); this.beam.visible = false; lv(this.beam);
    // people
    const o = this.orrin = new Actor('orrin', this.face.clone().setY(this.at.y), G.scene, 'tide'), k = this.lark = new Actor('lark', this.at.clone(), G.scene, 'tide'); for (const q of [o, k]) { q.model.visible = false; if (q.flame) q.flame.g.visible = false; } this.lamp = lv(glowSprite(0xcfe2ff, 6, 0.95)); this.lamp.visible = false; this.held = [0, 1, 2].map((i) => { const c = chunk(0.26, i + 3); c.visible = false; G.scene.add(c); return c; });
    if (this.due) { const h = G.heartOf.tide; h.ready = false; h.setProgress(2); }
  }
  get story() { return this.G.loss.gone() && !this.S.done && !this.G.state.heart12 && !this.G.state.guard?.tide; }
  get due() { return this.story && this.G.state.tide.shrines.every(Boolean); }
  get low() { return this.due && this.S.out; } // the sea is right out: tide.js keeps its own low too
  next() { const G = this.G; if (G.level !== 'tide' || !this.due) return null; return this.mode === 'run' ? { t: 'Back up, before the sea does!', at: this.top, lv: 'tide' } : { t: this.S.open ? 'Bring Orrin up out of the sea' : 'Follow the sea bed down to the light', at: Math.hypot(G.player.pos.x - TIDE.x, G.player.pos.z - TIDE.z) < 60 ? this.top : this.at, lv: 'tide' }; }

  // ----- the crossing -----
  crossing() { return this.G.loss.gone() && !this.S.bow && !this.G.state.heart12; }
  moor() { const d = new V3(0, 0, 1), c = new V3(TIDE.x - 30, TIDE.y + HIGH + 0.8, TIDE.z + 205); return { id: 'cbow', shore: c.clone().addScaledVector(d, -2.2), c, yaw: 0.5, dir: d }; }
  meet() {
    const G = this.G, V = G.voyage, pl = G.player; this.S.bow = 1; for (const id of ['cinder', 'rime', 'clock']) if (!G.loss.S.taken.includes(id)) G.loss.S.taken.push(id); this.mode = 'bow'; this.t = 0; pl.frozen = true; G.cold.held = 1; G.ui.showHud(false); const F = (z, x = 0) => V.deckAt(x, z); this.stage = { a: F(62, 14), b: F(11.2, 0) }; for (const q of [this.stage.a, this.stage.b]) q.y = TIDE.y + HIGH + 0.05;
    pl.teleport(F(1.4, -0.9).setY(F(0, 0).y + 0.1), Math.atan2(this.stage.b.x - F(1.4).x, this.stage.b.z - F(1.4).z)); G.cold.stand(F(5.4), this.stage.b, 'tide'); this.held.forEach((c) => c.visible = true); this.show(this.lark, this.stage.a, this.stage.b); this.lark.play('Walking_A', false, 0.8); G.ui.call('Ember', 'There\'s a light out there. It\'s coming this way.', 4);
  }
  show(a, p, look) { a.pos.copy(p); a.yaw = Math.atan2(look.x - p.x, look.z - p.z); a.watch = false; a.model.visible = true; a.model.position.copy(p); if (a.flame && a === this.lark) a.flame.g.visible = true; }
  bow(dt) {
    const G = this.G, Z = this.stage, L = this.lark, J = G.cold.june; if (this.mode === 'bow') { const k = Math.min(1, this.t / 8.5); L.pos.lerpVectors(Z.a, Z.b, k); G.loss.gloom = 0.6; G.camView = { pos: G.voyage.deckAt(3.4, -1.2).setY(Z.b.y + 4.1), at: v.copy(L.pos).lerp(J.pos, 0.4).setY(Z.b.y + 1.9).clone(), fov: 50 }; if (k === 1) { this.mode = 'talk'; L.play('Idle'); G.story.scene(BOW, () => { this.mode = 'give'; this.t = 0; G.ui.showHud(false); }); } }
    else if (this.mode === 'give' || this.mode === 'leave') { G.loss.gloom = 0.6; if (this.mode === 'give' && this.t > 1.8) { this.mode = 'leave'; this.t = 0; L.yaw += Math.PI; L.play('Walking_A', false, 0.8); G.ui.call('Lark', 'I\'ll look after them. I promise.', 4); } G.camView = { pos: G.voyage.deckAt(2.9, 1.6).setY(Z.b.y + 3.6), at: v.copy(this.mode === 'give' ? J.pos : L.pos).lerp(Z.b, 0.5).setY(Z.b.y + 1.7).clone(), fov: 46 }; if (this.mode === 'leave') { L.pos.lerpVectors(Z.b, Z.a, Math.min(1, this.t / 8)); if (this.t > 5.5) { this.mode = 'said'; G.story.scene(GONE, () => { this.mode = 'fade'; this.t = 0; G.ui.showHud(false); G.ui.fadeTo(1, 0.9); }); } } }
    else if (this.mode === 'said') L.pos.lerpVectors(Z.b, Z.a, Math.min(1, this.t / 8));
    else if (this.mode === 'fade' && this.t > 1.1) { const V = G.voyage, pl = G.player; this.mode = null; L.model.visible = L.flame.g.visible = false; this.lamp.visible = false; this.held.forEach((c) => c.visible = false); V.moorAt('tide'); const h = V.helmPos(); pl.teleport(h.addScaledVector(V.moors.tide.dir, -0.01), V.ship.rotation.y); pl.frozen = false; G.camView = null; G.loss.gloom = 0; G.cold.held = 0; G.snapCamera(); G.ui.fadeTo(0, 1.2); G.ui.showHud(true); G.ui.banner('the last world', 'Tidewell', 'The sea that breathes'); G.state.seen.tide = 1; G.ui.objective('Sound the three conch shrines of Tidewell &nbsp; 0 / 3', 14); G.save(); return; }
    const n = this.held, to = this.mode === 'bow' || this.mode === 'talk' ? J : this.mode === 'give' ? null : L, k = this.mode === 'give' ? Math.min(1, this.t / 1.4) : 0; n.forEach((c, i) => { const A = v.copy(J.pos).addScaledVector(new V3(Math.sin(J.yaw), 0, Math.cos(J.yaw)), 0.55), B = L.pos.clone().addScaledVector(new V3(Math.sin(L.yaw), 0, Math.cos(L.yaw)), 0.5), p = to === J ? A : to === L ? B : A.clone().lerp(B, k); c.position.set(p.x + (i - 1) * 0.36, p.y + 1.05 + Math.sin(this.t * 2 + i) * 0.04 + Math.sin(k * Math.PI) * 0.8, p.z); c.rotation.y += dt; });
    if (L.model.visible) { L.update(dt, G); this.lamp.visible = true; this.lamp.position.set(L.pos.x + 0.5, L.pos.y + 1.1, L.pos.z); if (Math.random() < dt * 8) burst(v.set(L.pos.x, Z.b.y, L.pos.z), { n: 3, color: 0xcfe2ff, speed: 1.4, life: 0.8, size: 0.35, flat: true }); }
  }

  // ----- the sea goes out -----
  sounded(n) { // tide.js says so: true if this one is ours to tell
    const G = this.G; if (!this.story || n < 3) return false; this.S.out = 1; sfx('thunder'); G.shake(0.6); rumble(1, 0.6, 1200); G.ui.banner('all three sound', 'The sea goes out', 'All the way out'); G.ui.call('Juniper', 'There\'s a light on the bottom! Past the rim, on the east side! There\'s something down there!', 6); G.ui.objective('Follow the sea bed down to the light', 14); G.save(); return true;
  }
  open() { const G = this.G; if (this.S.open) return; this.S.open = 1; this.hatch.visible = false; sfx('clang'); sfx('thud'); G.shake(0.7); rumble(1, 1, 400); burst(this.face, { n: 80, color: 0xffd080, speed: 11, life: 1, size: 0.7, up: 4 }); G.save(); this.mode = 'hatch'; this.t = 0; }
  run() { const G = this.G; this.mode = 'run'; this.y = LOW; this.t = 0; this.said = {}; sfx('thunder'); G.shake(0.5); G.player.frozen = false; G.turnCamera(Math.atan2(this.top.x - this.at.x, this.top.z - this.at.z) - Math.PI, 0.2); G.snapCamera(); this.orrin.ran = true; G.ui.objective('Back up, before the sea does!', 8); }
  caught() { const G = this.G, pl = G.player, q = this.along(SEG - 0.95); sfx('splash'); G.ui.flash(0.7, '#1e4466'); pl.iframes = 0; pl.hurt(v.set(pl.pos.x, this.y, pl.pos.z), G); if (pl.hp <= 0) { this.mode = 'wait'; this.y = LOW; return; } pl.teleport(new V3(q.x, q.y + 0.2, q.z)); pl.vel.set(0, 0, 0); pl.iframes = 1.2; this.orrin.pos.copy(this.face).y = this.at.y; this.run(); G.ui.call('Orrin', 'Not that way! That way\'s sea!', 3); }
  up() { const G = this.G, pl = G.player, o = this.orrin, p = P('tide', 0, 5.6), s = (x, z) => { const q = P('tide', x, z); q.y = groundAt(q.x, q.z, q.y + 3); return q; }; this.mode = 'up'; this.S.done = 1; pl.frozen = true; G.ui.fadeTo(1, 0.5); sfx('splash'); this.t = 0; this.set = () => { pl.teleport(new V3(p.x, groundAt(p.x, p.z, p.y + 3) + 0.05, p.z), Math.PI); this.show(o, s(1.1, 4.3), p); o.ran = false; o.play('Idle'); const j = s(-1.1, 4.4); G.cold.held = 1; G.cold.stand(j, o.pos, 'tide'); G.turnCamera(Math.PI, 0.2); G.snapCamera(); this.y = HIGH; }; }
  // at the wheel afterwards, with nowhere for Orrin to hide
  wheel() { const G = this.G; if (!G.loss.gone() || !G.state.heart12 || this.S.wheel || G.simmed && !G.readLetters) return false; this.S.wheel = 1; this.aboard(); G.story.scene(WHEEL, () => { G.save(); G.ui.objective('Sail home to Lantern Rest', 14); }); return true; }
  aboard() { const G = this.G, o = this.orrin, V = G.voyage, q = V.deckAt(-1.4, -2.2); if (o.pos.distanceTo(q) > 0.6 || !o.model.visible) { this.show(o, q, G.player.pos); o.ran = false; o.play('Idle'); } o.watch = true; o.model.userData.level = V.ship.userData.level; }

  // ----- the hooks -----
  get near() { return this.G.level === 'tide' && this.low && !this.S.open; }
  targets(consider, wantFire, wantWater) { if (this.near && this.face.distanceTo(this.G.player.pos) < 20 && (wantFire && this.hot <= 0 || wantWater && this.hot > 0)) consider(this.face, 0.7); }
  fireAt(pos, r) { if (!this.near || this.face.distanceTo(pos) > r + 1.6) return false; if (this.hot <= 0) { sfx('burn'); this.G.ui.call('Ember', 'It\'s glowing! Tide! Now! Go!', 3); } this.hot = 9; return true; }
  waterAt(pos, r) { if (!this.near || this.face.distanceTo(pos) > r + 1.8) return false; if (this.hot > 0) this.open(); else this.G.hintOnce('deep-cold', 'Water runs off the rusted hatch. Hot iron cracks when it\'s doused.', 6); return true; }
  gust() {} pound(p, r) { if (this.near && p.distanceTo(this.face) < r + 2.6) { this.hits++; sfx('clang'); this.G.shake(0.3); if (this.hits >= 3) this.open(); } }
  solidHit(p) { return this.G.level === 'tide' && (Math.hypot(p.x - this.at.x, p.z - this.at.z) < 2.4 && p.y > this.at.y && p.y < this.at.y + 4.4 || !this.low && p.y < TIDE.y + this.y && Math.hypot(p.x - TIDE.x, p.z - TIDE.z) > 62); }
  interact(p) { return this.G.level === 'tide' && this.mode === 'wait' && p.distanceTo(this.orrin.pos) < 5 ? { html: '<span class="btn x">X</span> Come on, Orrin', act: () => this.run() } : null; }

  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos, o = this.orrin; this.t += dt; const ship = G.voyage, with_ = !G.dawn.orrin && G.loss.gone() && G.state.heart12 && !this.mode && !!this.S.wheel && ship.ship.visible && !ship.travel; if (with_) { this.aboard(); o.update(dt, G); } if (G.level !== 'tide') { if (!with_ && !G.dawn.orrin) o.model.visible = false; if (this.mode && this.mode !== 'bow') { this.mode = null; } return; }
    if (['bow', 'talk', 'give', 'leave', 'said', 'fade'].includes(this.mode)) { this.bow(dt); return; }
    const out = this.low; if (this.mode === 'run') { if (!G.ui.dialogueActive() && this.t > 1.6 && !G.peace) this.y += dt * (p.y - TIDE.y - this.y > 6.5 ? 1.75 : 1.05); } else if (this.mode !== 'up') this.y += ((out ? LOW : HIGH) - this.y) * Math.min(1, dt * (out ? 0.7 : 1.5)); this.sea.position.y = TIDE.y + this.y + Math.sin(G.time * 0.9) * 0.05; this.beam.visible = out && !this.S.open; this.hatch.visible = !this.S.open;
    // the hatch
    if (this.hot > 0) { this.hot -= dt; if (Math.random() < dt * 20) spawn(this.face, { x: 0, y: 2, z: 0 }, { color: 0xff8a30, life: 0.6, size: 0.4 }); } this.hatchM.color.setHex(0x9a6240).lerp(v2.setHex(0xff7a30), Math.min(1, this.hot / 3)); this.hatchM.emissive.setHex(0xff4a10).multiplyScalar(Math.min(0.9, this.hot / 4)); this.glow.scale.setScalar((this.S.open ? 9 : 5) + Math.sin(this.t * 3) * 0.4);
    if (out && !this.S.open) { const d = p.distanceTo(this.at); if (d < 34 && !this.said.a) { this.said.a = 1; G.ui.call('Somebody in the bell', '...so the goat says, "That\'s not my hat!"', 5); } if (d < 13 && !this.said.b && this.t > 0) { this.said.b = 1; this.bT = 5; } if (this.bT > 0 && (this.bT -= dt) <= 0) G.ui.call('Ember', 'The hatch is rusted solid. Get it hot! Then get it wet!', 5); }
    if (this.mode === 'hatch' && this.t > 0.7) { this.mode = 'meet'; pl.frozen = true; const f = v.copy(this.face).sub(this.at).setY(0).normalize().clone(); this.show(o, this.face.clone().addScaledVector(f, 0.9).setY(this.at.y), p); G.story.scene(HATCH, () => this.run()); }
    if (out && this.S.open && !this.mode) { this.mode = 'wait'; this.y = LOW; this.show(o, this.face.clone().setY(this.at.y), this.top); }
    if (this.mode === 'wait') o.watch = true;
    if (this.mode === 'run') { // Orrin, two steps behind, the whole way
      const b = v.set(p.x - Math.sin(pl.yaw) * 2.2, p.y, p.z - Math.cos(pl.yaw) * 2.2), dx = b.x - o.pos.x, dz = b.z - o.pos.z, d = Math.hypot(dx, dz); if (d > 0.3) { const s = Math.min(d, dt * Math.max(7, d * 3)); o.pos.x += dx / d * s; o.pos.z += dz / d * s; o.yaw = Math.atan2(dx, dz); } const y = groundAt(o.pos.x, o.pos.z, o.pos.y + 2); if (y > -1e4) o.pos.y += (y - o.pos.y) * Math.min(1, dt * 12); o.watch = false; o.play(d > 0.6 ? 'Running_A' : 'Idle', false, 1.3); const k = p.distanceTo(this.at); if (k > 22 && !this.said.r1) { this.said.r1 = 1; G.ui.call('Orrin', 'I haven\'t run anywhere in three years!', 3); } if (k > 65 && !this.said.r2) { this.said.r2 = 1; G.ui.call('Orrin', 'My legs have gone to sleep! Both of them! Separately!', 3.5); } if (k > 105 && !this.said.r3) { this.said.r3 = 1; G.ui.call('Ember', 'It\'s right behind us! Don\'t stop!', 3); }
      if (Math.random() < dt * 40) { const a = Math.random() * 6; burst(v.set(p.x + Math.cos(a) * 9, TIDE.y + this.y + 0.3, p.z + Math.sin(a) * 9), { n: 5, color: 0xdff4ff, speed: 5, life: 0.7, size: 0.6, up: 4 }); } if (p.y < TIDE.y + this.y - 0.5) { this.caught(); return; } if (Math.hypot(p.x - this.top.x, p.z - this.top.z) < 3.4 || Math.hypot(p.x - TIDE.x, p.z - TIDE.z) < Math.hypot(this.top.x - TIDE.x, this.top.z - TIDE.z) && p.y > TIDE.y + 1.5) { this.up(); return; } }
    if (this.mode === 'up' && this.set && this.t > 0.7) { this.set(); this.set = null; G.ui.fadeTo(0, 0.8); G.story.scene(SLANT, () => { this.mode = 'stay'; pl.frozen = false; G.cold.held = 0; G.heartOf.tide.setProgress(3); G.ui.objective('Wake the Tide Heart', 14); G.save(); }); }
    if (o.model.visible) o.update(dt, G); if (o.flame) o.flame.g.visible = false; if (this.mode === 'stay' && G.state.heart12 && p.distanceTo(o.pos) > 22) { this.mode = null; o.model.visible = false; }
    // off the path, or into water that has come back
    if (!pl.frozen && !G.cut && Math.hypot(p.x - TIDE.x, p.z - TIDE.z) > 56 && !pl.standingOn && this.mode !== 'run' && !G.ray?.riding) { if (pl.grounded && p.y > TIDE.y + this.y + 0.2) (this.dry ||= new V3()).copy(p); if (p.y < TIDE.y + this.y - 1 && this.dry || out && p.y < this.at.y - 4) { sfx('splash'); G.ui.flash(0.4, '#cfefff'); pl.teleport(v.copy(this.dry || this.top).setY((this.dry || this.top).y + 0.3).clone()); pl.iframes = 1; G.snapCamera(); } }
  }
}
const v2 = new THREE.Color();
