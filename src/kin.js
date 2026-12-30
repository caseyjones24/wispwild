// The people of the home isles, and what each of them is up to where their isle wakes. Bram sits by the last flame on Emberfall's tower, Wren has
// spent three years trying to pull the piece out of Mistmere's spring, Nell can't wait to hear Galecrest's great bell, Moss sits with eleven lights in a jar on Duskmoor.
// They let go while you play: they talk in passing (`ui.call`), never in a box that stops you, and nobody says out loud what it means (STORY.md).
// Afterwards they stand by the heartstone until you have talked to them, and move to Lantern Rest (home.js). On Hushpeak they send their light.
import * as THREE from 'three';
import { P, groundAt, colliders, LAKE } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Keeper } from './entities.js';
import { animations } from './cast.js';

const v = new THREE.Vector3(), turn = (a, b, k) => a + Math.atan2(Math.sin(b - a), Math.cos(b - a)) * k;
const AFTER = { main: 'heart', mist: 'heart2', gale: 'heart4', dusk: 'heart5' }, WHO = { main: 'bram', mist: 'wren', gale: 'nell', dusk: 'moss' };
const SPOT = { main: [5, 6], mist: [-30, 18], gale: [6, 5], dusk: [5, 6] }; // where they end up: world offsets from the heartstone
const OWN = 89, BAG = 7; // the lights you need before Moss adds the eleven from the jar; how many more Moss can grab on the way
const TAUNT = ['Mine!', 'Too slow!', 'I saw that one first!', 'That\'s going in the notebook!', 'Finders keepers!', 'Ooh, that\'s a good one!'], DROP = ['Hey! Those were alphabetical!', 'Ow! I just sorted those!', 'All right, all right! Take them!', 'You bumped me on purpose!'];
// what they shout from home when the Hush has put out every light: [seconds into the night, who, line]
const SENT = [[3.4, 'bram', 'I\'ve sent you my best lamp! I\'m not even looking at it!'], [7, 'wren', 'You can borrow mine! But I want it back!'], [10.6, 'nell', 'Louder!'], [14.2, 'moss', 'I sent seventy lights. I counted them, so I want all seventy back!'], [17.8, 'sable', 'You can do this! And there\'s soup when you get home!']];

export class Actor extends Keeper { // a Keeper who can get up and go
  constructor(id, pos, scene, lv) { super('v-' + id, pos, scene); colliders.pop(); this.id = id; this.lv = lv; this.model.userData.level = lv; this.acts = {}; this.now = this.idle; this.yaw = this.model.rotation.y; this.watch = true; this.move = null; }
  play(name, once, speed = 1) {
    const c = animations().find((a) => a.name === name); if (!c) return; const a = this.acts[name] ||= this.mixer.clipAction(c); if (a === this.now && !once) { a.timeScale = speed; return; }
    a.reset().setLoop(once ? THREE.LoopOnce : THREE.LoopRepeat, once ? 1 : Infinity); a.clampWhenFinished = true; a.timeScale = speed; a.play(); if (this.now && this.now !== a) a.crossFadeFrom(this.now, 0.18, false); this.now = a; this.onceT = once ? c.duration / speed : 0;
  }
  // through the air: from here to `to`, up `hop` first, in `T` seconds
  fly(to, T, hop, done) { this.move = { a: this.pos.clone(), to: to.clone(), T, hop, t: 0, done }; this.watch = false; this.play('Jump_Idle'); }
  stand(pos) { if (pos) this.pos.copy(pos); this.move = null; this.watch = true; this.play('Idle'); if (!this.col) colliders.push(this.col = { x: this.pos.x, z: this.pos.z, r: 0.6, top: this.pos.y + 2, bottom: this.pos.y - 1 }); }
  update(dt, G) {
    const p = G.player.pos, m = this.move;
    if (m) { m.t = Math.min(1, m.t + dt / m.T); const k = m.t, e = k * (2 - k * 0.6) / 1.4; this.pos.lerpVectors(m.a, m.to, e); this.pos.y = m.a.y + (m.to.y - m.a.y) * k ** 1.15 + Math.sin(k * Math.PI) * m.hop; this.yaw = Math.atan2(m.to.x - m.a.x, m.to.z - m.a.z) + Math.sin(k * 14) * 0.25; if (k === 1) { this.move = null; m.done?.(); } }
    else if (this.watch && Math.hypot(p.x - this.pos.x, p.z - this.pos.z) < 14) this.yaw = turn(this.yaw, Math.atan2(p.x - this.pos.x, p.z - this.pos.z), Math.min(1, dt * 4));
    if (this.onceT > 0 && (this.onceT -= dt) <= 0) this.play(this.rest || 'Idle');
    this.model.position.copy(this.pos); this.model.rotation.set(0, this.yaw, m ? Math.sin(m.t * 14) * 0.12 : 0); this.mixer.update(dt); this.person.joy += (0.6 - this.person.joy) * Math.min(1, dt * 2); this.person.update(dt, m || this.ran ? 7 : 0, m ? -3 : 0);
  }
}

export class Kin {
  constructor(G) {
    this.G = G; this.t = 0; this.said = {}; this.a = {}; this.crumbs = []; const S = G.state;
    this.wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5636 })); this.rope = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a868 })); this.brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8963c }));
    const make = (lv, pos) => { const id = WHO[lv]; if (S.villagers?.[id]) return null; const a = this.a[lv] = new Actor(id, pos, G.scene, lv); if (S[AFTER[lv]]) this.settle(a); return a; };
    this.props = { main: this.seat(), mist: this.winch(), gale: { at: P('gc3', -3.4, -3.2), cut: !!S.heart4 }, dusk: G.home.jar };
    { const T = G.hot.T, a = make('main', new THREE.Vector3(T.x + 2.5, G.hot.top, T.z + 0.5)); if (a && !a.free) { a.rest = 'Sit_Floor_Idle'; a.play('Sit_Floor_Idle'); a.watch = false; a.yaw = Math.atan2(-2.5, 0.6); } }
    { const c = G.surf.cis, w = this.props.mist.at, l = Math.hypot(w.x - c.x, w.z - c.z), a = make('mist', new THREE.Vector3(c.x + (w.x - c.x) / l * 5.3, c.y, c.z + (w.z - c.z) / l * 5.3)); if (a) { a.tray = this.tray(); a.tray.visible = false; } }
    { const q = this.props.gale.at, a = make('gale', new THREE.Vector3(q.x - 1.6, q.y, q.z - 1)); if (a) { a.kite = this.kite(); a.kite.visible = false; } }
    { const j = G.home.jar, a = make('dusk', j.pos.clone()); if (a) { this.lamp(a, !a.free); if (a.free) j.dead = true; else { a.rest = 'Sit_Floor_Idle'; a.play('Sit_Floor_Idle'); a.watch = false; } } else j.dead = true; }
    this.hand();
  }
  // ---- props ----
  put(m, lv) { m.traverse((o) => { if (o.isMesh) o.castShadow = o.receiveShadow = true; }); m.userData.level = lv; this.G.scene.add(m); return m; }
  seat() { // what somebody has up there after years of it: a blanket, a kettle, a pile of straw hats' worth of kindling
    const H = this.G.hot, g = new THREE.Group(), rug = new THREE.Mesh(new THREE.CylinderGeometry(1.15, 1.2, 0.09, 20), patchLit(new THREE.MeshLambertMaterial({ color: 0x9a4a3a }))); rug.position.y = 0.04; g.add(rug); g.position.set(H.T.x + 2.5, H.top, H.T.z + 0.5); g.rotation.y = 2.4;
    const pot = new THREE.Mesh(new THREE.SphereGeometry(0.3, 14, 10), this.brass); pot.scale.y = 0.85; pot.position.set(-1.5, 0.26, 0.5); g.add(pot); const sp = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.08, 0.36, 7), this.brass); sp.rotation.z = -0.9; sp.position.set(-1.2, 0.34, 0.5); g.add(sp); const h = new THREE.Mesh(new THREE.TorusGeometry(0.2, 0.03, 6, 14, Math.PI), this.wood); h.position.set(-1.5, 0.48, 0.5); g.add(h);
    for (let i = 0; i < 7; i++) { const s = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.07, 1, 6), this.wood); s.rotation.set(Math.PI / 2, 0, 0.3 + (i % 3) * 0.12); s.position.set(-0.6 + (i % 4) * 0.15, 0.08 + Math.floor(i / 4) * 0.13, -1.7); g.add(s); }
    return this.put(g, 'main');
  }
  winch() { // Wren's machine for getting a piece of the sun out of a spring: three poles, a rope, a winch, and a very large spoon
    const c = this.G.surf.cis, g = new THREE.Group(), gate = new THREE.Group(), rod = (a, b, r, mat, par) => { const d = b.clone().sub(a), m = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.85, r, d.length(), 8), mat); m.position.copy(a).add(b).multiplyScalar(0.5); m.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), d.normalize()); par.add(m); return m; }, V = (x, y, z) => new THREE.Vector3(x, y, z); g.position.copy(c);
    const top = V(0, 6.4, 0); for (let i = 0; i < 3; i++) { const a = i * 2.094 + 0.5; rod(V(Math.cos(a) * 4.3, 0, Math.sin(a) * 4.3), top.clone().add(V(-Math.cos(a) * 0.3, 0.4, -Math.sin(a) * 0.3)), 0.13, this.wood, gate); } for (let i = 0; i < 3; i++) { const m = new THREE.Mesh(new THREE.TorusGeometry(0.3, 0.07, 6, 14), this.rope); m.rotation.x = Math.PI / 2; m.position.set(0, 6.2 + i * 0.14, 0); gate.add(m); }
    rod(V(0, 6.3, 0), V(0, 2.2, 0), 0.06, this.rope, gate); for (const s of [0, 1.05]) { const m = new THREE.Mesh(new THREE.TorusGeometry(1.35, 0.07, 6, 20), this.rope); m.position.y = 1.2; m.rotation.y = s * 1.5; m.scale.y = 0.9; gate.add(m); }
    const spoon = new THREE.Group(); rod(V(0, 0, 0), V(0, 4.6, 0), 0.1, this.brass, spoon); const bowl = new THREE.Mesh(new THREE.SphereGeometry(0.75, 18, 12), this.brass); bowl.scale.set(0.8, 1.15, 0.28); bowl.position.y = 5.2; spoon.add(bowl); spoon.position.set(-2.4, 0.2, 2.6); spoon.rotation.set(-0.42, 0, -0.34); gate.add(spoon); g.add(gate);
    const w = new THREE.Group(), l = Math.hypot(this.G.surf.pt(this.G.surf.down, 2.2).x - c.x, this.G.surf.pt(this.G.surf.down, 2.2).z - c.z), q = this.G.surf.pt(this.G.surf.down, 2.2), a = Math.atan2(q.z - c.z, q.x - c.x) + 1.1; const at = V(c.x + Math.cos(a) * 5, c.y, c.z + Math.sin(a) * 5); w.position.set(at.x - c.x, 1, at.z - c.z); w.rotation.y = -a; const drum = new THREE.Mesh(new THREE.CylinderGeometry(0.4, 0.4, 1, 14), this.rope); drum.rotation.x = Math.PI / 2; w.add(drum); const wh = new THREE.Mesh(new THREE.TorusGeometry(0.55, 0.07, 8, 20), this.brass); wh.position.z = 0.7; w.add(wh); for (let i = 0; i < 3; i++) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.04, 0.04, 1.1, 6), this.brass); m.position.z = 0.7; m.rotation.z = i * 1.047; w.add(m); } g.add(w); for (const z of [-0.65, 0.65]) rod(V(at.x - c.x, 0, at.z - c.z).add(V(Math.sin(a) * z, 0, -Math.cos(a) * z)), V(at.x - c.x, 1.1, at.z - c.z).add(V(Math.sin(a) * z, 0, -Math.cos(a) * z)), 0.12, this.wood, g);
    this.put(g, 'mist'); this.boat(); if (this.G.state.heart2) gate.visible = false; return { gate, w, at, k: this.G.state.heart2 ? 1 : 0, l };
  }
  boat() { // the ferry. It has wheels now. It doesn't work, and tickets are still for sale.
    const G = this.G, c = P('mist', 0, 0), q = P('mist', -12.1, 16.7), g = new THREE.Group(), hull = new THREE.Group(), red = patchLit(new THREE.MeshLambertMaterial({ color: 0xb0503c })), cream = patchLit(new THREE.MeshLambertMaterial({ color: 0xe8dcc0 })); q.y = groundAt(q.x, q.z, c.y + 10);
    const h = new THREE.Mesh(new THREE.SphereGeometry(1, 28, 16, 0, Math.PI * 2, Math.PI / 2, Math.PI / 2), red); h.scale.set(3.4, 1.35, 1.6); h.position.y = 1.75; hull.add(h); const deck = new THREE.Mesh(new THREE.CylinderGeometry(1, 1, 0.12, 28), this.wood); deck.scale.set(3.4, 1, 1.6); deck.position.y = 1.78; hull.add(deck); const rim = new THREE.Mesh(new THREE.TorusGeometry(1, 0.045, 8, 40), cream); rim.rotation.x = Math.PI / 2; rim.scale.set(3.42, 1.62, 1.6); rim.position.y = 1.84; hull.add(rim);
    for (const [x, z] of [[-1.8, -0.7], [-1.8, 0.7], [1.4, -0.7], [1.4, 0.7]]) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, 1.7, 6), cream); m.position.set(x, 2.6, z); hull.add(m); } const roof = new THREE.Mesh(new THREE.BoxGeometry(3.9, 0.14, 2), red); roof.position.set(-0.2, 3.5, 0); hull.add(roof); const bench = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.4, 0.5), this.wood); bench.position.set(-0.2, 2.05, 0); hull.add(bench); g.add(hull);
    this.wheels = [[-1.7, 1.5], [1.7, 1.5], [-1.7, -1.5], [1.7, -1.5]].map(([x, z]) => { const w = new THREE.Group(); w.add(new THREE.Mesh(new THREE.TorusGeometry(0.62, 0.1, 8, 20), this.wood)); for (let i = 0; i < 4; i++) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, 1.2, 6), this.wood); m.rotation.z = i * 0.785; w.add(m); } w.position.set(x, 0.7, z); g.add(w); return w; });
    g.position.copy(q); g.rotation.y = 0.5; this.put(g, 'mist'); const s = new THREE.Group(), post = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, 1.7, 7), this.wood); post.position.y = 0.8; s.add(post); const box = new THREE.Mesh(new THREE.BoxGeometry(0.6, 0.42, 0.4), this.brass); box.position.set(0, 1.15, 0.2); s.add(box); const board = new THREE.Mesh(new THREE.BoxGeometry(1.5, 0.75, 0.1), cream); board.position.y = 2; s.add(board); const sp = new THREE.Vector3(q.x + 1.6, 0, q.z + 3.4); sp.y = groundAt(sp.x, sp.z, c.y + 10); s.position.copy(sp); s.rotation.y = 0.5; this.put(s, 'mist');
    colliders.push({ x: q.x, z: q.z, r: 2, top: q.y + 3 }); const pf = { x: q.x, z: q.z, r: 1.9, top: q.y + 3.57, bottom: q.y + 3.2, solid: true }; G.platforms.push(pf); this.fer = { g, hull, q, sp, t: -1, pf, yaw: 0.5 }; if (G.state.ticket) this.broke();
  }
  broke() { const f = this.fer, w = this.wheels[1]; f.hull.rotation.x = 0; f.hull.rotation.z = -0.1; f.hull.position.y = -0.12; w.rotation.x = Math.PI / 2; w.position.set(3.2, 0.12, 2.6); }
  ticket() { // five motes to go two feet
    const G = this.G; if (G.state.motes < 5) { G.ui.hint('Tickets are 5 motes.', 4); return; } G.state.motes -= 5; G.ui.motes(G.state.motes); G.state.ticket = 1; this.fer.t = 0; sfx('buy'); G.save();
  }
  ride(dt) {
    const f = this.fer; if (f.t < 0 || f.t > 4) return; const G = this.G, a = f.t; f.t += dt; const t = f.t; f.hull.rotation.x = Math.sin(t * 40) * 0.03 * (t < 2 ? 1 : 0); f.hull.position.y = Math.sin(t * 33) * 0.05 * (t < 2 ? 1 : 0); if (t < 2 && Math.random() < dt * 20) spawn(v.copy(f.q).setY(f.q.y + 3.8), { x: 1, y: 3, z: 0 }, { color: 0xd8d8d8, life: 0.9, size: 0.6 }); if (a < 1 && t >= 1) sfx('clang');
    if (t > 2) { const k = Math.min(1, t - 2), w = this.wheels[1]; if (a <= 2) { sfx('clang'); sfx('thud'); G.shake(0.2); } w.rotation.x = k * Math.PI / 2; w.position.set(1.7 + k * 1.5, 0.7 - k * 0.58 + Math.sin(k * Math.PI) * 0.7, 1.5 + k * 1.1); f.hull.rotation.x = 0; f.hull.rotation.z = -0.1 * k; f.hull.position.y = -0.12 * k; } if (a < 3.4 && t >= 3.4) G.ui.call('Ember', 'Is that it? Is that the whole ride?', 4);
  }
  tray() { const g = new THREE.Group(), m = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 0.8, 0.09, 26), new THREE.MeshLambertMaterial({ color: 0xd8dce4, emissive: 0x2a2e36 })); g.add(m); const r = new THREE.Mesh(new THREE.TorusGeometry(0.94, 0.06, 6, 28), this.brass); r.rotation.x = Math.PI / 2; r.position.y = 0.05; g.add(r); return this.put(g, 'mist'); }
  kite() { const g = new THREE.Group(), geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.Float32BufferAttribute([0, 0, 1.9, -1.7, -0.25, 0, 0, 0.35, 0, 0, 0, 1.9, 0, 0.35, 0, 1.7, -0.25, 0, -1.7, -0.25, 0, 0, 0, -1.5, 0, 0.35, 0, 0, 0.35, 0, 0, 0, -1.5, 1.7, -0.25, 0], 3)); geo.computeVertexNormals(); const m = new THREE.Mesh(geo, new THREE.MeshLambertMaterial({ color: 0xd8583a, side: THREE.DoubleSide, emissive: 0x3a1208 })); m.position.y = 3.6; m.userData.crisp = true; g.add(m); for (const s of [-1, 1]) { const l = new THREE.Mesh(new THREE.CylinderGeometry(0.02, 0.02, 2.1, 4), this.rope); l.position.set(s * 0.3, 2.6, 0); l.rotation.z = -s * 0.12; g.add(l); } return this.put(g, 'gale'); }
  lamp(a, full) { // Moss's jar, held in one hand
    const g = new THREE.Group(), glass = new THREE.Mesh(new THREE.CylinderGeometry(0.17, 0.17, 0.34, 12), new THREE.MeshBasicMaterial({ color: full ? 0xffd890 : 0x4a4a5a, transparent: true, opacity: 0.75 })), cap = new THREE.Mesh(new THREE.CylinderGeometry(0.19, 0.19, 0.07, 12), this.brass), glow = glowSprite(0xffb860, full ? 2.6 : 0.01, 0.7); cap.position.y = 0.2; g.add(glass, cap, glow); g.position.y = -0.25; a.person.b.handslotr.add(g); a.jar = { glass, glow };
  }
  hand() { // pressed into the mud of the empty lake: a hand as long as a house. Nobody mentions it.
    const c = P('mist', 0, 0), ox = c.x - 5, oz = c.z + 13.5, rot = 2.7, L = []; const cap = (x, y, ax, ay, bx, by, r) => { const dx = bx - ax, dy = by - ay, k = Math.max(0, Math.min(1, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy))); return Math.hypot(x - ax - dx * k, y - ay - dy * k) - r * (1 - k * 0.22); };
    const sd = (x, y) => Math.min(cap(x, y, -0.7, -1.2, 0.7, -1, 2.1), cap(x, y, -0.8, 0, 0.9, 0.2, 1.9), cap(x, y, -2, 1.4, -2.9, 5.2, 0.62), cap(x, y, -0.7, 1.8, -0.95, 6.5, 0.68), cap(x, y, 0.75, 1.8, 1.05, 6.3, 0.66), cap(x, y, 2, 1, 2.9, 4.7, 0.56), cap(x, y, -1.8, -1.6, -4.7, 0.9, 0.72));
    const N = 72, st = 0.21, pos = [], col = [], idx = [], id = new Map(), at = (i, j) => { const key = i * 1000 + j; if (id.has(key)) return id.get(key); const x = (i - N / 2) * st, y = (j - N / 2) * st, d = sd(x, y - 0.6), wx = ox + x * Math.cos(rot) - y * Math.sin(rot), wz = oz + x * Math.sin(rot) + y * Math.cos(rot); pos.push(wx, groundAt(wx, wz, c.y + 6) + 0.07 + Math.max(0, 0.16 - Math.abs(d - 0.2) * 0.5), wz); const dark = d < 0; col.push(dark ? 0.05 : 0.2, dark ? 0.05 : 0.19, dark ? 0.07 : 0.22, dark ? Math.min(0.8, -d * 2.2) : Math.max(0, 0.45 - d * 1.2)); id.set(key, L.length); L.push(1); return L.length - 1; };
    for (let i = 0; i < N; i++) for (let j = 0; j < N; j++) if (sd((i - N / 2) * st, (j - N / 2) * st - 0.6) < 0.55) { const a = at(i, j), b = at(i + 1, j), d = at(i, j + 1), e = at(i + 1, j + 1); idx.push(a, d, b, b, d, e); }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 4)); g.setIndex(idx); g.computeVertexNormals(); const m = this.print = new THREE.Mesh(g, new THREE.MeshBasicMaterial({ vertexColors: true, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2, polygonOffsetUnits: -2 })); m.userData.crisp = true; m.userData.level = 'mist'; m.receiveShadow = false; this.G.scene.add(m);
  }
  // ---- talking ----
  call(id, text, secs) { const d = id === 'sable' ? 'Sable' : id[0].toUpperCase() + id.slice(1); this.G.ui.call(d, text, secs); sfx('talk'); this.quietT = 0; }
  once(id, key, text) { if (this.said[key]) return false; this.said[key] = 1; this.call(id, text); return true; }
  spot(lv) { const h = { main: 'heart', mist: 'heart2', gale: 'heart4', dusk: 'heart5' }[lv], o = this.G[h].pos, x = o.x + SPOT[lv][0], z = o.z + SPOT[lv][1]; return new THREE.Vector3(x, groundAt(x, z, o.y + 6), z); }
  settle(a) { a.free = true; a.rest = null; a.stand(this.spot(a.lv)); if (a.tray) a.tray.visible = false; if (a.kite) a.kite.visible = false; if (a.jar) { a.jar.glow.visible = false; a.jar.glass.material.color.set(0x4a4a5a); } }
  land(a) { this.settle(a); a.play('Cheer', true); burst(v.copy(a.pos).setY(a.pos.y + 0.3), { n: 16, color: 0xe8dcc0, speed: 4, life: 0.5, size: 0.4, flat: true }); }
  leave(a) { a.model.visible = false; const i = colliders.indexOf(a.col); if (i >= 0) colliders.splice(i, 1); delete this.a[a.lv]; } // gone home (home.js puts them there)

  // ---- hooks ----
  fireAt() { return false; } waterAt() { return false; } gust(pl) { const a = this.a.dusk; if (this.G.level === 'dusk' && a?.run && a.bag.length && a.pos.distanceTo(pl.pos) < 12) this.spill(a, 'No fair! That\'s wind!'); } targets() {} solidHit() { return false; }
  interact(pl) {
    const G = this.G, a = this.a[G.level], f = this.fer; if (G.level === 'mist' && pl.distanceTo(f.sp) < 2.8) return G.state.ticket ? { html: '<span class="btn x">X</span> Read the sign', act: () => G.ui.say('The back of the sign', ['No refunds.']) } : { html: '<span class="btn x">X</span> Buy a ferry ticket &nbsp; 5 motes', act: () => G.ui.say('A sign', ['Ferry. Every ten minutes, water permitting.', 'Please put your 5 motes in the tin and hold on tight.'], () => this.ticket()) }; if (!a?.free || a.move || a.pos.distanceTo(pl) > 3.6) return null; const d = G.home.v[a.id].d;
    return { html: `<span class="btn x">X</span> Talk to ${d.name.split(',')[0]}`, act: () => G.ui.say(d.name, d.found, () => { if (this.a[a.lv] !== a) return; this.leave(a); G.home.moveHome(a.id, false, a.pos); }) };
  }
  update(dt) {
    const G = this.G, lv = G.level; this.t += dt; this.quietT = (this.quietT || 0) + dt; if (lv === 'hush') { this.night(); return; } if (!AFTER[lv]) return;
    const a = this.a[lv]; this[lv](dt, a, G.player.pos); if (!a || this.a[lv] !== a) return;
    if (!a.free && !a.move && !a.ride && G.state[AFTER[lv]] && G.showpiece[lv].stage === 3) this.settle(a); // woken some other way: they have come to look
    a.update(dt, G);
  }
  main(dt, a, p) {
    const H = this.G.hot; if (!a || a.free) return; if (H.stage === 0) { if (p.y > H.top - 13 && p.y < H.top - 4 && Math.hypot(p.x - H.T.x, p.z - H.T.z) < 14) this.once('bram', 'b0', 'Hello? Is somebody down there? Please don\'t make a breeze!'); return; }
    if (!a.up) { a.up = 1; a.rest = null; a.watch = true; a.play('Use_Item', true, 1.3); }
    if (H.stage === 2 && a.up === 1) { a.up = 2; a.wait = 1.1; } if (a.up === 2 && (a.wait -= dt) <= 0) { a.up = 3; this.once('bram', 'b2', 'Wait a minute! How am I supposed to get down?'); a.fly(this.spot('main'), 9.5, 3, () => this.land(a)); }
  }
  mist(dt, a, p) {
    const W = this.G.surf, w = this.props.mist; this.ride(dt); if (W.stage > 0 && w.k < 1) { w.k = Math.min(1, w.k + dt * 0.8); const k = w.k; w.gate.position.set(k * 14, Math.sin(k * 2.4) * 15, -k * 10); w.gate.rotation.set(k * 5, 0, -k * 3); if (k === 1) w.gate.visible = false; } /* there goes the machine */ if (W.stage === 0 && a && !a.free) w.w.rotation.z = Math.sin(this.t * 0.9) * 0.5; if (this.print) this.print.visible = LAKE.level < -3;
    if (!a || a.free) return; const c = W.cis;
    if (W.stage === 0) { const d = p.distanceTo(c), ui = this.G.ui; if (d < 11) this.once('wren', 'w0', 'Stand back! It\'s about to come loose. It\'s been about to come loose for three years.'); else if (d > 16 || ui.calling()) return; if (this.quietT > 6.5) this.once('wren', 'wa', 'I\'ve tried ropes. I\'ve tried a winch. I\'ve tried a very large spoon.') || (this.quietT > 9 && this.once('wren', 'wb', 'What it needs is a good push from behind. But the only thing behind it is water!')); return; }
    if (!a.up) { a.up = 1; a.wait = 0.55; a.watch = false; a.play('Interact', true, 1.6); this.call('wren', 'I loosened it!', 2.6); }
    if (a.up === 1 && (a.wait -= dt) <= 0) { a.up = 2; a.ride = 6; a.v = 16; a.tray.visible = true; a.play('Sit_Floor_Idle'); a.rest = 'Sit_Floor_Idle'; }
    if (!a.ride) { if (a.move) a.tray.position.copy(a.pos); return; }
    const me = W.cur?.ch === W.down ? W.cur : null; if (!me && !(a.up === 2)) return; const want = me ? Math.max(me.v, 14) + (me.s + 15 - a.ride) * 1.5 : 26; a.v += (Math.max(12, Math.min(52, want)) - a.v) * Math.min(1, dt * 4); a.ride += a.v * dt;
    if (a.ride > W.down.len * 0.3) this.once('wren', 'w1', 'This is my good tray! Best day of my life!');
    if (a.ride >= W.down.len - 1) { const q = W.pt(W.down, W.down.len - 1); a.ride = 0; a.pos.copy(q); a.play('Jump_Idle'); a.fly(this.spot('mist'), 2.6, 11, () => this.land(a)); a.tray.position.copy(a.pos); return; }
    const q = W.pt(W.down, a.ride), d = W.dir(W.down, a.ride); a.pos.copy(q).y += 0.42; a.yaw = Math.atan2(d.x, d.z) + Math.sin(this.t * 2.2) * 0.5; a.tray.position.copy(a.pos).y -= 0.04; a.tray.rotation.x = -d.y * 0.6;
    for (let i = 0; i < 2; i++) if (Math.random() < dt * 40) spawn(v.copy(a.pos), { x: -d.x * 6 + (Math.random() - 0.5) * 4, y: 3 + Math.random() * 3, z: -d.z * 6 + (Math.random() - 0.5) * 4 }, { color: 0xe8f8ff, life: 0.5, size: 0.45, gravity: 12 });
  }
  gale(dt, a, p) {
    const B = this.G.peal, r = this.props.gale, n = B.chain.length;
    if (!r.cut && (n >= 8 || B.stage > 0)) { r.cut = true; if (a && !a.free) { a.play('Cheer', true); this.call('nell', 'Now the big one! Hit it as hard as you can!', 3.5); } }
    if (!a || a.free) return; if (a.kite.visible) { a.kite.position.copy(a.pos); a.kite.rotation.y = a.yaw; }
    if (B.stage === 0) {
      if (p.distanceTo(a.pos) < 8) { this.once('nell', 'n0', 'See the big one? I rang it once, after that thing fell in. It took the roof off the chapel!'); if (this.quietT > 6.5) this.once('nell', 'na', 'I\'ve been dying to do it again. I just can\'t get up there! You could.'); }
      if (n === 4) this.once('nell', 'n1', 'That\'s it! Louder!'); if (n === 6) this.once('nell', 'n2', 'I can feel it in my teeth!');
      if (this.lastN >= 5 && n === 0) this.once('nell', 'n3', 'Oh, you were so close! Go again!'); this.lastN = n; return;
    }
    if (!a.up) { a.up = 1; a.wait = 2; } if (a.up === 1 && (a.wait -= dt) <= 0) { a.up = 2; a.kite.visible = true; a.fly(this.spot('gale'), 8, 4, () => this.land(a)); this.once('nell', 'n4', 'NOW that was a noise! I can\'t hear a thing!'); }
  }
  dusk(dt, a, p) {
    const G = this.G, L = G.glim, j = this.props.dusk; if (!a || a.free) return; const pl = G.player, d = p.distanceTo(a.pos);
    if (!a.with) {
      if (L.stage !== 0) return; a.bag ||= []; a.jar.glow.scale.setScalar(2.6); if (a.sum !== undefined) { this.sums(dt, a, p, d); return; }
      if (L.n >= OWN) { a.sum = 0; a.said = 0; if (d > 14) this.pop(a, 5); return; }
      if (!a.run) { if (d < 11) { a.yaw = turn(a.yaw, Math.atan2(p.x - a.pos.x, p.z - a.pos.z), Math.min(1, dt * 3)); if (this.once('moss', 'm0', 'Eleven lights, all labeled! Wait. You\'re not collecting them too, are you?')) a.getT = 3.6; } if (L.n >= 6 && a.getT === undefined) a.getT = 0; if (a.getT !== undefined && (a.getT -= dt) <= 0) { a.run = true; a.hold = 0.9; a.rest = null; a.play('Sit_Floor_StandUp', true, 1.6); if (a.col) { colliders.splice(colliders.indexOf(a.col), 1); a.col = null; } this.call('moss', 'Then it\'s a race! And I know all the shortcuts!', 3); } return; }
      this.race(dt, a, p, d); return;
    }
    // he comes along, in your light: he walks where you walked
    if (a.wait > 0) { a.wait -= dt; return; }
    if (L.comet) this.once('moss', 'm1', 'A hundred! It\'s a hundred! Go on, before I change my mind!'); if (L.stage === 2 && this.once('moss', 'm2', 'I\'m writing this down! How do you spell "whoosh"?')) { a.watch = true; }
    if (L.stage >= 2) { a.ran = false; a.play('Idle'); if (L.stage === 3) this.land(a); return; }
    const C = this.crumbs, last = C[C.length - 1]; if (pl.grounded && groundAt(p.x, p.z, p.y + 1) > p.y - 0.6 && (!last || last.distanceTo(p) > 1)) C.push(p.clone());
    if (d > 32 && C.length > 3) { C.splice(0, C.length - 3); a.pos.copy(C[0]); } // far behind, out of the light: he has found a short cut
    let go = d > 3.2 && C.length > 2 ? Math.min(20, 3 + d * 1.1) : 0; a.ran = go > 5; a.watch = !go; a.play(go > 5 ? 'Running_A' : go ? 'Walking_A' : 'Idle', false, go > 5 ? Math.min(1.7, go / 8) : 1);
    let left = go * dt; while (left > 0 && C.length > 2) { v.copy(C[0]).sub(a.pos); const h = v.length(); if (h > 0.05) a.yaw = turn(a.yaw, Math.atan2(v.x, v.z), Math.min(1, dt * 12)); if (h <= left) { a.pos.copy(C.shift()); left -= h; } else { a.pos.addScaledVector(v, left / h); left = 0; } }
    const gy = groundAt(a.pos.x, a.pos.z, a.pos.y + 1.5); if (gy > a.pos.y - 1.5) a.pos.y = gy;
  }
  // Moss, on the moor, in the dark: after the nearest light, and never where you left him
  race(dt, a, p, d) {
    const G = this.G, L = G.glim, step = (sp, yaw) => { a.yaw = turn(a.yaw, yaw, Math.min(1, dt * 9)); const x = a.pos.x + Math.sin(a.yaw) * sp * dt, z = a.pos.z + Math.cos(a.yaw) * sp * dt, gy = groundAt(x, z, a.pos.y + 2); if (gy < a.pos.y - 2.5) { a.yaw += dt * 9; return; } a.pos.x = x; a.pos.z = z; a.pos.y = gy; for (const c of colliders) { const r = c.r + 0.5, dx = a.pos.x - c.x, dz = a.pos.z - c.z, q = dx * dx + dz * dz; if (q < r * r && q > 1e-4 && c.top > a.pos.y + 0.6 && !(c.bottom > a.pos.y + 2) && !c.camOnly) { const l = Math.sqrt(q); a.pos.x = c.x + dx / l * r; a.pos.z = c.z + dz / l * r; } } };
    a.tauntT = Math.max(0, (a.tauntT || 0) - dt); a.grabT = Math.max(0, (a.grabT || 0) - dt); a.watch = false; if (a.hold > 0) { a.hold -= dt; a.ran = false; return; }
    if (d < 1.9 && Math.abs(p.y - a.pos.y) < 2.5 && a.bag.length) { this.spill(a, DROP[(a.dn = (a.dn || 0) + 1) % DROP.length]); return; }
    if (d > 38) { this.pop(a, 12); return; }
    a.findT = (a.findT || 0) - dt; if (a.findT <= 0 || (a.goal && a.goal.st !== 'wait' && a.goal.st !== 'loose')) { a.findT = 0.8; a.goal = null; let b = 40; if (a.bag.length < BAG) for (const g of L.all) if ((g.st === 'wait' || (g.st === 'loose' && g.out > 1.5)) && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < 36) { const q = Math.hypot(g.pos.x - a.pos.x, g.pos.z - a.pos.z); if (q < b) { b = q; a.goal = g; } } }
    const g = a.goal, run = g || d < 9; a.ran = !!run; a.play(run ? 'Running_A' : 'Idle', false, run ? 1.25 : 1); // full up, or nothing near: dances about just out of reach
    if (g) { step(8, Math.atan2(g.pos.x - a.pos.x, g.pos.z - a.pos.z)); if (Math.hypot(g.pos.x - a.pos.x, g.pos.z - a.pos.z) < 1.4 && !a.grabT) { a.grabT = 1.1; g.st = 'bag'; g.bag = a; a.bag.push(g); a.goal = null; sfx('pop'); if (!a.tauntT && !G.ui.calling()) { a.tauntT = 7; this.call('moss', TAUNT[(a.tn = (a.tn || 0) + 1) % TAUNT.length], 2.2); } } }
    else if (d < 9) step(6.6, Math.atan2(a.pos.x - p.x, a.pos.z - p.z) + Math.sin(this.t * 1.7) * 0.8); else a.yaw = turn(a.yaw, Math.atan2(p.x - a.pos.x, p.z - a.pos.z), Math.min(1, dt * 5));
  }
  spill(a, line) { // everything but the jar goes flying, and it's yours if you're quick
    for (const g of a.bag) { g.st = 'loose'; g.out = 0; g.hold = 0.35; g.call = 2.6; const k = Math.random() * 6.28; g.vel.set(Math.cos(k) * 5, 8, Math.sin(k) * 5); } a.bag.length = 0; a.hold = 2.4; a.goal = null; a.rest = null; a.play('Hit_A', true, 0.9); sfx('pop'); sfx('chime'); rumble(0.4, 0.3, 120); burst(v.copy(a.pos).setY(a.pos.y + 1.2), { n: 30, color: 0xffd890, speed: 6, life: 0.7, size: 0.45 }); this.call('moss', line, 2.6);
  }
  pop(a, far) { // a shortcut: out of the ground just ahead of you
    const G = this.G, pl = G.player, p = pl.pos, c = G.glim.c; for (let i = 0; i < 12; i++) { const k = pl.yaw + (i % 2 ? 1 : -1) * Math.ceil(i / 2) * 0.5, x = p.x + Math.sin(k) * far, z = p.z + Math.cos(k) * far, y = groundAt(x, z, p.y + 3); if (Math.abs(y - p.y) > 4 || Math.hypot(x - c.x, z - c.z) < 16 || colliders.some((q) => Math.hypot(q.x - x, q.z - z) < q.r + 1 && q.top > y + 0.6)) continue; a.pos.set(x, y, z); a.yaw = Math.atan2(p.x - x, p.z - z); burst(v.copy(a.pos).setY(y + 0.4), { n: 26, color: 0x7a6a8a, speed: 6, life: 0.6, size: 0.6, up: 4 }); sfx('pop'); a.hold = 0.5; a.play('Jump_Land', true, 1.4); if (!a.tauntT) { a.tauntT = 9; if (a.sum === undefined && !G.ui.calling()) this.call('moss', 'Shortcut!', 2); } return true; } return false;
  }
  sums(dt, a, p, d) { // eighty-nine and eleven
    const G = this.G, L = G.glim, S = [[0.4, 'Stop! Hold still a second. You\'ve got eighty-nine. I\'ve got eleven.', 3.6], [4.2, 'Eighty-nine and eleven. That can\'t be right. Let me do that again.', 3.8], [8.2, 'Eighty-nine... and eleven...', 2.6]];
    a.sum += dt; a.ran = false; if (d > 9 && !(a.popT > this.t)) { a.popT = this.t + 1.5; this.pop(a, 4.5); } a.watch = true; if (!(a.onceT > 0)) a.play('Idle'); const q = S[a.said]; if (q && a.sum > q[0]) { a.said++; this.call('moss', q[1], q[2]); sfx('talk'); }
    if (a.sum < 11.4) return; const j = this.props.dusk; j.pos.copy(a.pos); j.dead = true; a.with = true; a.wait = 2.4; a.play('Interact', true, 1.2); a.jar.glow.visible = false; a.jar.glass.material.color.set(0x4a4a5a); if (a.bag.length) { for (const g of a.bag) { g.st = 'loose'; g.hold = 0.4; g.call = 3; g.out = 0; g.vel.set((Math.random() - 0.5) * 8, 8, (Math.random() - 0.5) * 8); } a.bag.length = 0; } sfx('wisp'); burst(v.copy(a.pos).setY(a.pos.y + 1), { n: 40, color: 0xffd890, speed: 5, life: 0.9, size: 0.45, up: 3 }); this.call('moss', 'Take them. They\'re supposed to be together.', 3.4); this.crumbs = [];
  }
  night() { // Hushpeak, every light out: the people you have met send theirs, and have something to say about it
    const G = this.G, H = G.hush; if (!H?.night) { this.nt = 0; return; } const i = this.nt || 0, s = SENT[i]; if (!s || H.nightT < s[0]) return; this.nt = i + 1; if (s[1] === 'sable' || G.state.villagers?.[s[1]]) this.call(s[1], s[2], 3.2);
  }
}
