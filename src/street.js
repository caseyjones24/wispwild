// Glass Street, the way into Cinderglass (docs/the-story.md, "Cinderglass"). The glassmakers put their piece of the sun in the furnace and could
// not stop, and now the ground is melting. Your ship comes in at the far end of the street, the street starts to sink, and you go over the
// roofs of the kilns with the lava coming up behind. All you have is Ember, and Ember is furious: fire in the mouth of a furnace and its hot
// air throws you clean across to the next roof. Roofs marked `c` crack and drop a moment after you land on them. At the other end an old woman
// is sitting on her step, quite dry, with Tide on her knee.
// State key `street` ({ done: across, tide: 1 you have Tide back }). `G.street.on` while the street still has to be crossed. Test: tools/coldtest.js a.
import * as THREE from 'three';
import { CINDER, groundAt } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Actor } from './kin.js';
import { Sculpt, lathe, tube } from './beasts.js';

const V3 = THREE.Vector3, v = new V3(), X = CINDER.x, Z = CINDER.z, UP = 31, DOWN = 44; // gravity on the way up and down (player.js)
// x, z, height of the roof, its radius, what it is: r a roof, c one that cracks, f a furnace that throws you on to the next
const ROOFS = [[0, 318, 3, 6.5, 'r'], [-2, 304, 3.8, 4, 'r'], [4, 292, 4.8, 4.2, 'f'], [0, 266, 14, 4.6, 'r'], [-6, 254.5, 13.6, 3.6, 'c'], [-1, 243, 14, 3.6, 'c'], [5, 231, 14.6, 4.2, 'f'], [-6, 204, 24, 4.6, 'r'], [-1, 192, 24, 3.6, 'c'], [5, 181, 23.6, 3.6, 'c'], [2, 169, 24.6, 4.2, 'f'], [-8, 143, 33, 4.6, 'r'], [-3, 131, 32.6, 3.6, 'c'], [4, 120, 32, 3.6, 'c'], [0, 107, 32.6, 4.8, 'f']];
export const QUAY = new V3(X + ROOFS[0][0], ROOFS[0][2], Z + ROOFS[0][1]);
const END = new V3(X, 0, Z + 66), BACK = 27; // where the last one throws you; how far behind you the lava starts again after a fall

export class Street {
  constructor(G) {
    this.G = G; this.S = G.state.street = { ...(G.state.street || {}) }; if (G.state.heart6 || G.state.sunEnd) this.S.done = this.S.tide = 1; this.t = 0; this.run = 0; this.front = 1e9; this.last = 0; this.said = {}; this.y = -3; this.bombs = [];
    const g = this.g = new THREE.Group(); g.userData.level = 'cinder'; G.scene.add(g); END.y = groundAt(END.x, END.z, 40);
    const clay = this.clay = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true })), kiln = (r, h, f) => { // a bottle kiln with a walk round its shoulder; built from its roof down
      const s = new Sculpt(), B = 0x9a5a40, D = 0x6e3e30, K = 0xc8a888; s.add(lathe([[r * 1.5, -h], [r * 1.46, -h * 0.72], [r * 1.2, -h * 0.3], [r * 0.98, -1.6], [r * 0.96, -0.7]], (q, a, k) => { const n = 1 + Math.sin(a * 9) * 0.012; q.x *= n; q.z *= n; }, 28), B); s.add(lathe([[r * 0.96, -0.75], [r * 1.05, -0.6], [r * 1.05, -0.1], [r * 1.0, 0], [0.02, 0]], null, 28), K);
      for (const y of [-2.6, -5.4, -8.6]) if (y > -h) s.add(lathe([[r * (1.0 + -y * 0.024), y - 0.16], [r * (1.04 + -y * 0.024), y], [r * (1.0 + -y * 0.024), y + 0.16]], null, 28), 0x3c3440); if (f) s.add(lathe([[1.75, 0], [1.7, 0.5], [1.5, 0.62], [1.35, 0.5], [1.3, 0.1]], null, 22), D); const m = new THREE.Group(); s.mesh(clay, m); return m; };
    const geo = {}; this.roofs = ROOFS.map(([x, z, y, r, kind], i) => {
      const h = y + 8, key = kind + r + Math.round(h / 9), m = i ? kiln(r, h, kind === 'f') : this.quay(r); m.position.set(X + x, y, Z + z); m.userData.level = 'cinder'; g.add(m); const q = { i, x: X + x, z: Z + z, y, r, kind, m, dy: 0, sink: 0, crack: 0, lit: 0, pf: { x: X + x, z: Z + z, r: r * 1.02, top: y, bottom: y - 7, solid: true } }; q.m.scale.setScalar(1); G.platforms.push(q.pf);
      if (kind === 'f') { q.mouth = new THREE.Mesh(new THREE.CircleGeometry(1.36, 22).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x4a1a10 })); q.mouth.position.y = 0.3; m.add(q.mouth); q.glow = glowSprite(0xff8a30, 0.01, 0.9); q.glow.position.y = 1.2; m.add(q.glow); q.col = lightBeam(0xffa040, 26, 1.5); q.col.visible = false; m.add(q.col); q.at = new V3(q.x, y + 0.6, q.z); }
      return q; });
    // the rest of the street: kilns and roofs nobody can reach, down both sides
    this.side = []; const lit = new THREE.MeshBasicMaterial({ color: 0xffa850 }), wg = new THREE.PlaneGeometry(1.1, 1.7); for (let i = 0; i < 26; i++) { const s = i % 2 ? 1 : -1, z = 322 - i * 8.6, hgt = 6 + (i * 37 % 13) + (322 - z) * 0.08, r = 3 + (i * 7 % 5) * 0.5, m = kiln(r, hgt + 8, false); m.position.set(X + s * (19 + (i * 13 % 9)), hgt, Z + z); m.rotation.y = i; g.add(m); for (let k = 0; k < 2; k++) { const w = new THREE.Mesh(wg, lit); w.position.set(-s * Math.cos(k - 0.5) * r * 1.13, -3 - k * 2.4, Math.sin(k - 0.5) * r * 1.13); w.rotation.y = -s * Math.PI / 2 + s * (k - 0.5) - i; w.rotation.y = 0; w.lookAt(w.position.x * 3, w.position.y, w.position.z * 3); m.add(w); } this.side.push({ m, z: Z + z, y: hgt, v: 0 }); }
    // the lava, and the lip of it that comes up the street
    const mat = this.mat = new THREE.MeshBasicMaterial({ map: G.cinder.tex.clone(), color: new THREE.Color(1.6, 0.8, 0.45) }); mat.map.wrapS = mat.map.wrapT = THREE.RepeatWrapping; mat.map.repeat.set(12, 32); const pl = this.lava = new THREE.Mesh(new THREE.PlaneGeometry(150, 330).rotateX(-Math.PI / 2), mat); pl.position.set(X, this.y, Z + 246); pl.userData.crisp = true; g.add(pl);
    const lip = this.lip = new THREE.Mesh(new THREE.CylinderGeometry(3.4, 3.4, 96, 14, 1).rotateZ(Math.PI / 2), mat); lip.scale.y = 0.7; lip.userData.crisp = true; g.add(lip); this.lipGlow = []; for (let i = -3; i <= 3; i++) { const q = glowSprite(0xff7a28, 22, 0.4); g.add(q); this.lipGlow.push(q); }
    this.ferro = new Actor('ferro', new V3(QUAY.x - 3, QUAY.y, QUAY.z - 1.4), G.scene, 'cinder'); this.ferro.stand();
    this.nan = new Actor('nan', new V3(X + 5.5, 0, Z + 60), G.scene, 'cinder'); this.nan.pos.y = groundAt(this.nan.pos.x, this.nan.pos.z, 40); this.nan.rest = 'Sit_Floor_Idle'; this.nan.play('Sit_Floor_Idle'); this.nan.watch = false; this.nan.yaw = -0.5; this.step();
    if (this.S.done) this.clear();
  }
  get on() { return !this.S.done && !!this.G.loss?.gone(); } // only on the cold road
  quay(r) { const s = new Sculpt(), g = new THREE.Group(); s.add(lathe([[r * 0.8, -9], [r * 0.86, -4], [r * 0.96, -1.2], [r, -0.5], [r, 0], [0.02, 0]], null, 30), 0x8a7a74); for (let i = 0; i < 5; i++) { const a = 2.2 + i * 0.42, x = Math.cos(a) * r * 0.72, z = Math.sin(a) * r * 0.72 - 2; s.add(lathe([[0.02, 0], [0.3, 0], [0.42, 0.35], [0.3, 0.75], [0.14, 0.95], [0.24, 1.15]], null, 16), [0x7ad0e8, 0xe88ac0, 0xf0c060, 0x8ae0a0, 0xb08af0][i], [x, 0, z], [0, 0, 0], 1 + (i % 2) * 0.4); } s.mesh(this.clay, g); return g; }
  step() { // the old woman's step, and Tide on it
    const s = new Sculpt(), p = this.nan.pos; s.add(new THREE.BoxGeometry(2.6, 0.34, 1.5), 0x9a8a80, [0, 0.12, 0]); const m = new THREE.Group(); s.mesh(this.clay, m); m.position.copy(p); m.rotation.y = -0.5; m.userData.level = 'cinder'; this.G.scene.add(m); this.nan.pos.y += 0.28; this.lap = p.clone().add(new V3(-0.25, 1.05, 0.55));
  }
  clear() { for (const q of this.roofs) { q.pf.top = -1e4; q.pf.bottom = -1e4 - 1; } this.g.visible = false; this.ferro.model.visible = false; if (this.ferro.flame) this.ferro.flame.g.visible = false; if (this.S.tide) { this.nan.model.visible = true; } }
  spawnAt() { return this.on ? new V3(QUAY.x, QUAY.y + 0.2, QUAY.z) : null; }
  next() { return this.on ? { t: 'Get across the roofs before the street sinks', at: this.roofs[Math.min(this.last + 1, this.roofs.length - 1)].pf, lv: 'cinder' } : this.S.done && !this.S.tide && this.G.loss.S.wisps.includes('tide') ? { t: 'Talk to the old woman on the step', at: this.nan.pos, lv: 'cinder' } : null; }

  begin() { // it starts to go
    const G = this.G; this.run = 1; this.front = QUAY.z + 34; sfx('thunder'); G.shake(0.8); rumble(1, 0.8, 900); G.ui.call('Juniper', 'The street\'s sinking! Take the roofs! I\'ll bring the ship round!', 5); G.ui.objective('Get across the roofs before the street sinks', 9); this.sayT = 5.2; this.sayQ = ['Ferro', 'I\'ll go with the ship! The vases can\'t swim!'];
  }
  throwTo(q) { // the furnace goes off under you
    const G = this.G, pl = G.player, n = this.roofs[q.i + 1], to = n ? v.set(n.x, n.y, n.z) : v.copy(END), gk = G.gravK || 1, dy = to.y - pl.pos.y, h = Math.max(dy, 0) + (n ? 6.5 : 15), vy = Math.sqrt(2 * UP * gk * h), T = vy / (UP * gk) + Math.sqrt(2 * (h - dy) / (DOWN * gk));
    pl.pos.y = Math.max(pl.pos.y, q.y + 0.5); pl.vel.set((to.x - pl.pos.x) / T, vy, (to.z - pl.pos.z) / T); pl.grounded = false; pl.standingOn = null; pl.launched = true; pl.jumpsUsed = 0; pl.pound = 0; pl.dodgeT = 0; pl.airT = 0.1; pl.cannonT = T + 0.3; pl.yaw = Math.atan2(pl.vel.x, pl.vel.z); pl.play('Jump_Start', 0.05, true, 1.5);
    sfx('thunder'); sfx('gust'); rumble(1, 0.7, 350); G.shake(0.5); burst(q.at, { n: 90, color: 0xffa040, speed: 14, life: 1, size: 0.9, up: 12 }); this.flew = q.i;
    if (!n) G.ui.call('Ember', 'We\'re higher than the lighthouse!', 4); else if (q.i === 2) G.ui.call('Ember', 'Ha! That\'s for Tide! And Terra! And Gale!', 4); else if (q.i === 6) G.ui.call('Ember', 'Don\'t look back! I looked back!', 4);
  }
  // ----- the hooks -----
  fireAt(pos, r) { if (!this.run) return false; let hit = false; for (const q of this.roofs) if (q.at && !q.lit && !q.sink && Math.hypot(q.x - pos.x, q.z - pos.z) < r + 1.7 && Math.abs(q.at.y - pos.y) < r + 1.6) { q.lit = 9; hit = true; sfx('burn'); sfx('brazier'); burst(q.at, { n: 50, color: 0xffa040, speed: 9, life: 0.8, size: 0.7, up: 9 }); if (!this.said.lit) { this.said.lit = 1; this.G.ui.call('Ember', 'It\'s lit! Jump in!', 3); } } return hit; }
  waterAt() { return false; } gust() {} pound() {}
  targets(consider, wantFire) { if (this.on && wantFire && this.G.level === 'cinder') for (const q of this.roofs) if (q.at && !q.lit && !q.sink) consider(q.at, 0.5); }
  solidHit(p) { return this.g.visible && this.G.level === 'cinder' && this.roofs.some((q) => !q.at && p.y < q.y + q.dy - 0.2 && p.y > q.y - 9 && Math.hypot(p.x - q.x, p.z - q.z) < q.r); }
  interact(p) { return this.G.level === 'cinder' && !this.on && this.nan.model.visible && p.distanceTo(this.nan.pos) < 3.6 ? { html: '<span class="btn x">X</span> Talk to the old woman', act: () => this.talk() } : null; }
  talk() {
    const G = this.G; if (!G.loss.S.wisps.includes('tide') || this.S.tide) { this.n = (this.n || 0) + 1; G.ui.say('The old woman on the step', [G.state.heart6 ? ['It\'s chilly tonight. I\'d forgotten chilly. I\'ve put a cardigan on.', 'They\'re all standing round that cold furnace looking at their hands. It\'ll do them good.'][this.n % 2] : ['The furnace is right in the middle of town. You can\'t miss it. It\'s the thing that\'s on fire.', 'I told them one bowl. "We only want to make one bowl." That was three years ago.', 'No, I\'m all right here. I\'ve got my feet in a bucket.'][this.n % 3]]); return; }
    G.story.scene([['nan', 'Is this yours? It came in at my window and put my stove out.', 'I didn\'t mind. It\'s the first time I\'ve been cool in three years.'], ['ember', 'Tide! You\'re huge! How did you get so big?'], ['nan', 'It\'s been in my rain barrel. And the bath. And then the well.', 'Your piece of the sun is in the big furnace. They put it in to make one bowl, and it was the loveliest bowl anybody ever saw, and they\'ve not been able to stop since.', 'Somebody has to put that fire out. They won\'t.']], () => { this.S.tide = 1; G.loss.back('tide'); G.ui.objective(G.cinder.goal(), 14); G.save(); });
  }

  update(dt) {
    const G = this.G, pl = G.player, p = pl.pos; if (G.level !== 'cinder') return; this.t += dt; const Wd = G.loss?.gone() || this.S.done && this.S.nan; this.nan.model.visible = !!G.loss?.gone() || !!G.state.heart6; if (this.nan.flame) this.nan.flame.g.visible = false; if (this.nan.model.visible && Math.hypot(p.x - this.nan.pos.x, p.z - this.nan.pos.z) < 80) this.nan.update(dt, G);
    if (this.nan.model.visible && !this.S.tide && G.loss.S.wisps.includes('tide')) { const w = G.wisps.tide; w.obj.visible = true; w.obj.position.copy(this.lap).y += Math.sin(this.t * 1.8) * 0.06; w.obj.scale.setScalar(1.35); w.obj.userData.level = 'cinder'; }
    if (!this.on) { if (this.g.visible) this.clear(); return; } if (!this.g.visible) this.g.visible = true; if (G.voyage.at !== 'cstreet' && !G.voyage.travel && G.state.ship) G.voyage.moorAt('cstreet');
    this.ferro.update(dt, G); this.mat.map.offset.y += dt * 0.012; this.mat.map.offset.x += dt * 0.004;
    if ((this.sayT -= dt) <= 0 && this.sayQ) { G.ui.call(...this.sayQ, 4); this.sayQ = null; }
    if (!this.run) { this.lip.visible = false; this.wait = (this.wait || 0) + (pl.grounded && !pl.frozen && !G.voyage.travel ? dt : 0); if (this.wait > 1.2 && !this.said.hi) { this.said.hi = 1; G.ui.call('Ferro', 'You\'ve come at a bad time! No, you haven\'t! Look at this vase!', 4); } if (this.wait > 4.6 || this.wait > 0 && p.z < QUAY.z - 7) this.begin(); return; }
    // how fast it comes: never far behind, never quite on you unless you stop
    const lead = this.front - p.z, sp = lead > 40 ? 15 : lead > 26 ? 8.4 : 6.2; if (pl.hp > 0) this.front -= sp * dt; this.y = Math.min(1.2, this.y + dt * 0.1); this.lava.position.y = this.y; this.lip.visible = true; this.lip.position.set(X, this.y + 0.2 + Math.sin(this.t * 3) * 0.3, this.front); this.lip.rotation.x -= dt * 1.4; this.lipGlow.forEach((q, i) => q.position.set(X + (i - 3) * 14, this.y + 3.5 + Math.sin(this.t * 4 + i) * 0.8, this.front - 1));
    if (Math.random() < dt * 50) spawn(v.set(X + (Math.random() - 0.5) * 70, this.y + 2, this.front - 2), { x: 0, y: 7 + Math.random() * 6, z: -5 }, { color: Math.random() < 0.5 ? 0xff7a28 : 0xffc060, life: 1.2, size: 0.8, gravity: 9 }); if (Math.floor(this.t * 0.7) !== Math.floor((this.t - dt) * 0.7) && lead < 34) { sfx('growl', 0.3); G.shake(0.12); }
    for (const q of this.roofs) {
      const here = pl.standingOn === q.pf; if (here && pl.grounded && !q.sink) { if (q.i > this.last) { this.last = q.i; if (q.i === 11) G.ui.call('Ember', 'I can see the end! There\'s somebody sitting on a step!', 4); if (q.i === 14) G.ui.call('Ember', 'Big one! That\'s the big one! Light it!', 4); } if (q.kind === 'c' && !q.crack) { q.crack = 1.7; sfx('clang'); G.hintOnce('street-crack', 'That roof is going! Keep moving!', 3); } }
      if (q.crack > 0 && (q.crack -= dt) <= 0) this.drop(q); if (!q.sink && q.z > this.front - 1) this.drop(q);
      if (q.sink) { q.sink += dt; const a = Math.max(0, q.sink - 0.5); q.dy = -Math.min(q.y + 9, a * a * 7); q.m.position.y = q.y + q.dy + (a ? 0 : Math.sin(this.t * 60) * 0.06); q.m.rotation.x = -a * 0.06; q.m.rotation.z = Math.sin(q.i * 3) * a * 0.09; q.pf.top = q.dy < -q.y ? -1e4 : q.y + q.dy; q.pf.bottom = q.pf.top - 7; if (q.dy <= -(q.y + 9)) q.m.visible = false; }
      if (q.crack > 0) q.m.rotation.z = Math.sin(this.t * 40) * 0.008;
      if (q.at) { if (q.lit > 0) { q.lit -= dt; q.mouth.material.color.setHex(0xffc060); q.glow.scale.setScalar(9 + Math.sin(this.t * 14)); q.col.visible = true; if (Math.random() < dt * 60) spawn(v.set(q.x + (Math.random() - 0.5) * 2, q.y + 0.6, q.z + (Math.random() - 0.5) * 2), { x: 0, y: 16, z: 0 }, { color: Math.random() < 0.5 ? 0xff7a28 : 0xffd080, life: 1, size: 0.7 });
          if (!q.sink && Math.hypot(p.x - q.x, p.z - q.z) < 1.9 && p.y > q.y - 0.3 && p.y < q.y + 4 && !(pl.cannonT > 0) && pl.hp > 0) this.throwTo(q); }
        else { q.lit = 0; q.mouth.material.color.setHex(0x5a2014); q.glow.scale.setScalar(2.4 + Math.sin(this.t * 3) * 0.4); q.col.visible = false; } }
    }
    for (const q of this.side) if (q.z > this.front - 4 && q.v < 9) { if (!q.v) { burst(v.set(q.m.position.x, this.y + 2, q.z), { n: 40, color: 0xff8a30, speed: 10, life: 1.1, size: 1, up: 9 }); sfx('thud', 0.5); } q.v += dt; q.m.position.y = q.y - q.v * q.v * 3; q.m.rotation.z = q.v * 0.07 * Math.sign(q.m.position.x - X); if (q.v >= 9) q.m.visible = false; }
    // into the lava: out again, one heart shorter, on the next roof that is still there
    if (p.y < this.y + 1.2 && p.z > Z + 84 && pl.hp > 0 && !pl.frozen) { this.fall(); return; }
    if (pl.grounded && !pl.standingOn && p.z < Z + 82) this.across();
  }
  drop(q) { if (q.sink) return; q.sink = 0.001; q.crack = 0; sfx('thud'); if (Math.abs(q.z - this.G.player.pos.z) < 30) { this.G.shake(0.3); rumble(0.6, 0.3, 200); } burst(v.set(q.x, q.y, q.z), { n: 40, color: 0xb09080, speed: 7, life: 0.8, size: 0.7 }); }
  fall() {
    const G = this.G, pl = G.player; let i = this.last; pl.iframes = 0; pl.hurt(v.set(pl.pos.x, this.y, pl.pos.z), G); sfx('burn'); G.ui.flash(0.45, '#ff7a30'); burst(pl.pos, { n: 60, color: 0xff8a30, speed: 10, life: 0.9, size: 0.8, up: 8 }); if (pl.hp <= 0) return;
    for (let k = i; k < this.roofs.length; k++) { const q = this.roofs[k]; if (q.kind === 'c' && k < this.roofs.length - 1) continue; i = k; break; } this.rise(i); const q = this.roofs[i]; pl.teleport(new V3(q.x, q.y + 0.3, q.z + (q.at ? 3 : 0)), Math.PI); pl.iframes = 1.5; pl.cannonT = 0; this.front = q.z + BACK; G.turnCamera(Math.PI, 0.2); G.snapCamera();
  }
  rise(from) { for (const q of this.roofs) if (q.i >= from) { q.sink = q.crack = q.dy = q.lit = 0; q.m.visible = true; q.m.position.y = q.y; q.m.rotation.set(0, 0, 0); q.pf.top = q.y; q.pf.bottom = q.y - 7; } for (const s of this.side) if (s.z < this.front && s.v) { s.v = 0; s.m.visible = true; s.m.position.y = s.y; s.m.rotation.z = 0; } this.last = Math.min(this.last, from); }
  again() { this.rise(0); this.last = 0; this.run = 0; this.wait = 1; this.front = 1e9; this.y = -3; for (const s of this.side) { s.v = 0; s.m.visible = true; s.m.position.y = s.y; s.m.rotation.z = 0; } } // you fainted: from the quay again
  across() {
    const G = this.G; this.S.done = 1; this.run = 0; this.clear(); G.voyage.moorAt('cinder'); G.state.checkpoint = 'cinder'; sfx('thud'); G.shake(0.4); G.ui.banner('Cinderglass', 'The town that couldn\'t stop', ''); G.ui.objective('Talk to the old woman on the step', 10); G.save();
  }
}
