// The foes that belong to one isle. The gloom is the keeper's fear, and on each isle it has taken the shape of what that isle lost:
//   Lamplighters (Emberfall): they used to light every lamp on the island. Now they go round putting them out, with a snuffer as big as a
//     church bell. The big swing gets stuck in the ground, the low one you jump. Ember lights the lamps on their own belts: three, and
//     they are blind. Plain foes everywhere are Sootlings, what was left in the grate when the fires went out (entities.js, shapes.js).
//   Gulpers (Mistmere): fat toads who drank the lake. They spit it at you as mud: send it back with the staff. Water fills them
//     up, and a full one bursts over everything near it.
//   Buffets (Galecrest): rams who chase a wind that is not there. Heavy, so a blow does not stop them: step aside and they run into
//     something. A gust turns one round in the middle of its charge.
//   Doorlings (Duskmoor): gloom hiding behind somebody's front door. The door takes your blows until it breaks; go round it, burn it,
//     blow it off its hinges or come down on them from above.
//   Hushlings (Hushpeak): pieces of the Hush. No spell sounds near one, and it comes for whatever makes a noise. The staff it cannot hush.
import * as THREE from 'three';
import { P, groundAt, colliders } from './world.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { Gloomling, gloomMat, sootGeo, sulkEye } from './entities.js';
import { lamplighter, poseLamplighter } from './shapes.js';
import { egg, tube, lathe, Sculpt, skin } from './beasts.js';

const v = new THREE.Vector3(), v2 = new THREE.Vector3(), once = {}, shape = (k, f) => once[k] ??= f();
const cloth = () => once.cloth ??= skin(); /* what they stole keeps its colour, even on a grey isle: that is how you tell them apart */
const part = (k, f, mat, parent) => { const m = new THREE.Mesh(shape(k, () => { const s = new Sculpt(); f(s); return s.geo(); }), mat); m.castShadow = true; m.userData.crisp = true; parent.add(m); return m; };
const say = (G, k, text) => { const s = G.state.seen; if (s['foe-' + k] || !G.state.wisps.length) return; s['foe-' + k] = 1; G.ui.call('Ember', text, 5); };
const eyes = (o, r, x, y, z, color = 0xf0e8ff, lid = 0.25) => { const em = o.eyeM = new THREE.MeshBasicMaterial({ color }); for (const s of [-1, 1]) { const e = new THREE.Mesh(shape(`eye${r}${s}${lid}`, () => sulkEye(r, s, lid)), em); e.position.set(s * x, y, z); e.rotation.y = s * 0.38; o.obj.add(e); } };

export class Lamplighter extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hp = 9; this.reward = 8; this.fighter = this.poise = this.fearless = true; this.girth = 0.75; this.tall = 3; this.mid = 1.5; this.want = 3.3; this.n = Math.floor(Math.random() * 2); }
  build(g) { this.rig = lamplighter(); g.add(this.rig.g); g.scale.setScalar(0.88); this.lit0 = 0; }
  notice(G) { super.notice(G); say(G, 'snuff', 'Hey, that\'s a lamplighter! They\'re supposed to light the lamps, not put them out!'); }
  damage(n, from, G, knock, heavy) {
    const fire = G.spells.hitKind === 'fire' && !heavy; if (this.dead) return false;
    if (fire && this.mode !== 'glare' && this.soak <= 0 && this.lit0 < 3) { this.lit0++; sfx('chime', 0.7); burst(v.set(this.pos.x, this.pos.y + 1.2, this.pos.z), { n: 14, color: 0xffd070, speed: 4, life: 0.6, size: 0.4 }); G.hintOnce('lamps3', 'Ember lights the lamps on its belt. Light all three and it won\'t be able to see a thing.', 8); }
    const r = super.damage(n, from, G, knock, heavy); if (this.dead) return r; if (heavy) { this.mode = 'rest'; this.mt = 1; } if (this.lit0 === 3 && this.mode !== 'glare') { this.letGo(G); this.mode = 'glare'; this.mt = 4; this.open = 4; sfx('gong', 0.5); say(G, 'glare', 'It can\'t see! Its own lamps are blinding it!'); } return r; }
  drink() { if (this.mode !== 'glare' && this.lit0 > 0) { this.lit0 = 0; sfx('burn', 0.4); } } // water puts its lamps out again
  die(G, drop) { const was = this.dead; super.die(G, drop); if (was) return; for (let i = 0; i < 3; i++) burst(v.set(this.pos.x + (i - 1) * 0.5, this.pos.y + 1.4, this.pos.z), { n: 12, color: 0xffd070, speed: 2, life: 1.6, size: 0.5, up: 5 }); say(G, 'lampsout', 'Did you see that? Its lamps all came on, right at the end.'); }
  hits(G, x, z, r, high) { const pl = G.player; if (!G.peace && pl.iframes <= 0 && Math.hypot(pl.pos.x - x, pl.pos.z - z) < r && Math.abs(pl.pos.y - this.pos.y) < high) pl.hurt(this.pos, G); }
  fight(dt, G) {
    const p = this.pos, pl = G.player, slow = this.soak > 0 ? 0.5 : 1; this.mt -= dt; this.atkCd -= dt; const m = this.mode, dk = G.decoy && G.decoy.t > 0 && Math.hypot(G.decoy.pos.x - p.x, G.decoy.pos.z - p.z) < 16 ? G.decoy.pos : null, tq = dk || pl.pos, dx = tq.x - p.x, dz = tq.z - p.z, d = Math.hypot(dx, dz) || 0.01, ux = dx / d, uz = dz / d, face = Math.atan2(ux, uz);
    this.open = m === 'stuck' || m === 'glare' ? Math.max(0.01, this.mt) : 0;
    if (m === 'glare') { if (this.mt <= 0) { this.lit0 = 0; this.open = 0; this.mode = 'stalk'; this.atkCd = 0.6; } return true; }
    if (m === 'swing') { const fx = this.lunge.x, fz = this.lunge.z; if (this.att === 'sweep') { this.step(fx, fz, dt, G, 4); if (this.mt > 0.08 && this.mt < 0.36) { const e = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z); if (e < 1 || ((pl.pos.x - p.x) * fx + (pl.pos.z - p.z) * fz) / e > -0.25) this.hits(G, p.x, p.z, 4, 1.2); } }
      if (this.mt <= 0) { this.letGo(G); if (this.att === 'slam') { const x = p.x + fx * 3, z = p.z + fz * 3; sfx('gong', 0.6); sfx('thud'); G.shake(0.3); burst(v.set(x, p.y + 0.3, z), { n: 26, color: 0xd8c0a0, speed: 7, life: 0.5, size: 0.5, flat: true }); this.hits(G, x, z, 2, 1.8); this.mode = 'stuck'; this.mt = 1.5; } else { this.mode = 'rest'; this.mt = 0.9; } } return true; }
    if (m === 'stuck' || m === 'rest') { if (this.mt <= 0) { this.open = 0; this.mode = 'stalk'; this.atkCd = 0.8 + Math.random() * 0.6; } return true; }
    if (this.stun > 0) { this.letGo(G); if (this.mode !== 'roam') this.mode = 'stalk'; return true; }
    if (m === 'tell') { if (this.mt > 0.2) { this.obj.rotation.y = face; this.lunge.set(ux, 0, uz); if (d > 3) this.step(ux, uz, dt, G, 2.4 * slow); } if (this.mt <= 0) { this.mode = 'swing'; this.mt = this.att === 'slam' ? 0.16 : 0.44; sfx('dodge'); } return true; }
    if (this.errand) { const q = this.errand, ex = q.pos.x - p.x, ez = q.pos.z - p.z, e = Math.hypot(ex, ez) || 1; this.obj.rotation.y = Math.atan2(ex, ez); if (e > q.r + 1.1) this.step(ex / e, ez / e, dt, G, 5); return true; } // a fire somebody lit. That is its job now
    const sees = !G.peace && !pl.frozen && Math.abs(tq.y - p.y) < 6 && !(G.masked && !dk); if (!sees || d > 20) { this.letGo(G); this.mode = 'roam'; return false; } if (m === 'roam') { if (d > 15) return false; this.notice(G); }
    this.obj.rotation.y = face; const near = d < this.want - 0.7 ? -1 : d > this.want + 0.9 ? 1 : 0; let mx = ux * near - uz * this.side * 0.45, mz = uz * near + ux * this.side * 0.45; const l = Math.hypot(mx, mz) || 1; if (!this.step(mx / l, mz / l, dt, G, (d > 7 ? 4.6 : 2.8) * slow)) this.side *= -1;
    if (this.atkCd <= 0 && d < 4.8 && !G.gloomTurn && !(G.gloomRest > 0) && Math.abs(tq.y - p.y) < 1.8) { G.gloomTurn = this; this.att = this.n++ % 2 ? 'sweep' : 'slam'; this.mode = 'tell'; this.tellT = this.att === 'slam' ? 0.85 : 0.7; this.mt = this.tellT; this.lunge.set(ux, 0, uz); sfx('growl'); if (this.att === 'sweep') G.hintOnce('sweep', 'It\'s swinging low! Jump over it, or roll through.', 5); }
    return true;
  }
  pose(dt) { poseLamplighter(this, dt); }
}

export class Gulper extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hp = 4; this.reward = 6; this.mode = 'sit'; this.mt = 1.5 + Math.random() * 2; this.full = 0; this.swell = 0; this.girth = 1.1; this.tall = 1.9; this.sink = 0; this.wetHurts = this.poise = true; }
  build(g) {
    this.body = part('gulper', (s) => { const back = 0x2c3f46, belly = new THREE.Color(0x8fa08a), b = new THREE.Color(back); s.add(egg(1.15, 0.82, 1.05, (q, u) => { if (u.y < 0) q.y *= 0.8; q.x *= 1 + 0.16 * Math.max(0, -u.y); }, 34), (q) => q.y < 0.1 && q.z > 0.1 ? belly : b, [0, 0.72, 0]);
      s.add(tube([[-0.92, 0.9, 0.5], [-0.5, 0.78, 0.98], [0, 0.74, 1.12], [0.5, 0.78, 0.98], [0.92, 0.9, 0.5]], [0.05, 0.1, 0.11, 0.1, 0.05], 10, 30), 0x1a262c); s.pair((e) => { s.add(egg(0.32, 0.34, 0.32, null, 18), back, [e * 0.52, 1.42, 0.35]); s.add(egg(0.42, 0.3, 0.62, null, 18), back, [e * 0.98, 0.3, -0.1], [0, e * 0.5, 0]); s.add(egg(0.3, 0.12, 0.42, null, 14), 0x3c5258, [e * 0.85, 0.1, 0.72], [0, e * 0.4, 0]); });
      for (let i = 0; i < 9; i++) { const a = i * 2.4, r = 0.25 + 0.07 * i; s.add(egg(0.11, 0.07, 0.11, null, 10), 0x47606a, [Math.cos(a) * r, 1.44 - r * 0.35, Math.sin(a) * r - 0.25]); } }, gloomMat({ color: 0xffffff, emissive: 0x0a1418, vertexColors: true, rim: 0x6ab0b8 }), g);
    eyes(this, 0.22, 0.52, 1.46, 0.58, 0xffe49a, 0.1);
  }
  blown(G, fx, fz) { if (this.sink > 0.5) return; this.damage(1, v2.set(this.pos.x - fx, this.pos.y, this.pos.z - fz).clone(), G, 1); if (this.soak > 0 && !this.dead) this.freeze(G); }
  damage(n, from, G, knock, heavy) { if (this.sink > 0.6) return false; if (this.returned) { n = 9; say(G, 'gulp2', 'Ha! Right back where it came from!'); } const r = super.damage(n, from, G, knock, heavy); if (r && !this.dead && !(this.frozen > 0) && this.mode !== 'duck') { this.mode = 'duck'; this.mt = 0.9; } return r; }
  drink(G) { if (this.sink > 0.6) return; this.full++; this.soak = this.full > 1 ? 0 : 3; sfx('tide', 0.7); if (this.full < 2) { G.hintOnce('gulper', 'It drank that! It\'s looking very full. One more splash ought to do it.', 7); return; }
    const p = this.pos.clone(); this.die(G, true); sfx('splash'); G.shake(0.4); burst(p.clone().setY(p.y + 1), { n: 80, color: 0xa8e4ff, speed: 11, life: 1, size: 0.6, up: 6, gravity: 10 }); for (const g of G.gloomlings) if (!g.dead && !g.boss && Math.hypot(g.pos.x - p.x, g.pos.z - p.z) < 5 && Math.abs(g.pos.y - p.y) < 3) { if (g.drink) g.drink(G); else { g.damage(2, p, G, 9); g.soak = 5; } } }
  hop() { // down it goes, and up somewhere else near home
    for (let i = 0; i < 12; i++) { const a = Math.random() * 6.283, r = 4 + Math.random() * 6, x = this.home.x + Math.cos(a) * r, z = this.home.z + Math.sin(a) * r, y = groundAt(x, z, this.home.y + 2); if (y > -1e8 && Math.abs(y - this.home.y) < 2.5 && clear(x, z, y, 1.4)) { this.pos.set(x, y, z); return; } } }
  update(dt, G) {
    if (this.dead) return; this.timers(dt); if (this.dead) return; const p = this.pos, pl = G.player; if (this.fall(dt, G) || this.stun > 0) { if (!this.dead) this.pose(dt); return; }
    const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz), sees = !G.peace && d < 24 && Math.abs(pl.pos.y - p.y) < 7 && !G.masked; this.mt -= dt;
    if (this.mode === 'duck') { this.sink = Math.min(1, this.sink + dt * 5); if (Math.random() < dt * 20) spawn(v.set(p.x + Math.random() - 0.5, p.y + 0.1, p.z + Math.random() - 0.5), { x: 0, y: 2.5, z: 0 }, { color: 0x8a9a88, life: 0.5, size: 0.4, gravity: 8 }); if (this.mt <= 0) { this.hop(); this.mode = 'sit'; this.mt = 1; sfx('splash', 0.5); burst(p, { n: 18, color: 0x8a9a88, speed: 5, life: 0.5, size: 0.45, up: 3 }); } }
    else { this.sink = Math.max(0, this.sink - dt * 6); if (d < 26) this.obj.rotation.y = Math.atan2(dx, dz); if (sees) say(G, 'gulp', 'So that\'s where the lake went. They drank it!');
      if (this.mode === 'sit') { if (sees && d < 2.6) this.near = (this.near || 0) + dt; else this.near = 0; if (this.near > 1.1) { this.near = 0; this.mode = 'duck'; this.mt = 0.9; } else if (sees && this.mt <= 0) { this.mode = 'tell'; this.mt = 0.75; sfx('growl', 0.6); } }
      else if (this.mode === 'tell' && this.mt <= 0) { this.mode = 'sit'; this.mt = 2.4 + Math.random(); const from = new THREE.Vector3(p.x + dx / d * 1.3, p.y + 1.1, p.z + dz / d * 1.3); G.fight.shoot(this, from, v2.set(pl.pos.x + pl.vel.x * 0.25, pl.pos.y + 0.9, pl.pos.z + pl.vel.z * 0.25), 15, 0x9ab8a0, 0.12); G.hintOnce('bat', 'Swing your staff as the shot gets to you, and you\'ll knock it right back.', 9); } }
    this.pose(dt); }
  pose(dt) { const p = this.pos, t = this.mode === 'tell' ? 1 - Math.max(0, this.mt) / 0.75 : 0; this.swell += ((this.full ? 0.28 : 0) + t * 0.22 - this.swell) * Math.min(1, dt * 9); const b = Math.sin(this.t * 2.4) * 0.025, s = 1 + this.swell; this.obj.position.set(p.x, p.y - this.sink * 2.1, p.z); this.obj.scale.set(s + b, (s - b) * (this.hitT > 0 ? 0.82 : 1) * (1 - t * 0.12), s + b); this.obj.rotation.x = -0.28 * t; this.body.material.emissive.setHex(this.hitT > 0 ? 0xffffff : t > 0 ? 0x2a4a3a : 0x0a1418); }
}

export class Buffet extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.fighter = this.poise = true; this.hp = 7; this.reward = 7; this.girth = 1; this.tall = 2.1; this.reach = 1.9; this.rush = 23; this.lungeT = 0.85; this.tellT = 0.85; this.far = 13; this.want = 9; this.side = Math.random() < 0.5 ? -1 : 1; }
  build(g) {
    this.body = part('buffet', (s) => { const dark = 0x2c2a44, wool = 0x6a6e92; s.add(egg(0.8, 0.72, 1.05, null, 30), dark, [0, 0.95, -0.15]); s.shag([0, 1.0, -0.2], [0.84, 0.76, 1.05], 260, 0.36, 0.17, wool, 0.55, (u) => u.y > -0.5 && u.z < 0.75, 5); s.add(egg(0.46, 0.5, 0.58, (q, u) => { if (u.z > 0) q.x *= 1 - 0.25 * u.z; }, 24), dark, [0, 1.15, 0.95]); }, gloomMat({ color: 0xffffff, emissive: 0x10101e, vertexColors: true, rim: 0x8fc8ff }), g); this.body.position.y = 0;
    this.horns = part('buffetH', (s) => s.pair((e) => s.add(tube([[e * 0.2, 1.5, 0.95], [e * 0.62, 1.75, 0.7], [e * 0.95, 1.45, 0.45], [e * 0.9, 1.0, 0.65], [e * 0.66, 0.95, 1.05], [e * 0.72, 1.15, 1.3]], [0.2, 0.2, 0.17, 0.14, 0.1, 0.03], 14, 44, (t) => 1 + 0.09 * Math.sin(t * 90)), 0xd8cdb0)), cloth(), g);
    this.legs = [[-0.4, 0.45], [0.4, 0.45], [-0.4, -0.7], [0.4, -0.7]].map(([x, z]) => { const l = part('buffetL', (s) => { s.add(tube([[0, 0.1, 0], [0, -0.3, 0.03], [0, -0.58, 0]], [0.15, 0.1, 0.1], 10, 12), 0x24223a); s.add(egg(0.13, 0.09, 0.16, null, 12), 0xa89c80, [0, -0.6, 0.03]); }, cloth(), g); l.position.set(x, 0.66, z); return l; });
    eyes(this, 0.13, 0.27, 1.28, 1.4); }
  notice(G) { super.notice(G); say(G, 'buffet', 'They used to race the wind up here. There isn\'t any now, so they just charge at nothing. Watch out!'); }
  blown(G, fx, fz, sp, up) { if (this.mode !== 'lunge') { super.blown(G, fx, fz, sp, up); return; } const s = Math.max(20, this.lunge.length()); this.lunge.set(fx * s, 0, fz * s); this.mt = 0.9; this.turned = true; this.beaten = false; sfx('gust'); G.slowMo(0.2); burst(v.set(this.pos.x, this.pos.y + 1, this.pos.z), { n: 30, color: 0xcff0ff, speed: 8, life: 0.5, size: 0.5 }); G.hintOnce('buffet-turn', 'The wind turned it right around!', 4); }
  update(dt, G) { super.update(dt, G); if (this.dead || this.mode !== 'lunge') { if (this.turned && !this.dead) { this.turned = false; this.tumble(G, false); } return; }
    if (this.turned) for (const g of G.gloomlings) if (g !== this && !g.dead && !g.boss && Math.hypot(g.pos.x - this.pos.x, g.pos.z - this.pos.z) < 2 && Math.abs(g.pos.y - this.pos.y) < 2) { g.damage(3, this.pos.clone(), G, 14); } }
  pose(dt) { super.pose(dt); this.body.position.y = 0; const m = this.mode, run = m === 'lunge' ? 26 : m === 'tell' ? 0 : m === 'down' ? 0 : 9; this.legs.forEach((l, i) => { l.rotation.x = m === 'tell' && i === 1 ? Math.sin(this.t * 16) * 0.8 : Math.sin(this.t * run + (i % 3 ? Math.PI : 0)) * (run ? 0.6 : 0); }); this.obj.rotation.x = m === 'lunge' ? 0.18 : m === 'tell' ? 0.12 : 0; }
}

const DOORS = [0xb8483a, 0x3a6a8a, 0x4a7a4a, 0xd0a040, 0x6a4a7a];
export class Doorling extends Gloomling {
  constructor(pos, scene, isle, n = 0) { super(pos, scene, isle); this.fighter = true; this.door = 5; this.reward = 6; this.reach = 1.9; this.rush = 13; this.yaw = Math.random() * 6; this.tint(n); this.want = 4; }
  build(g) { super.build(g); this.slab = new THREE.Group(); this.slab.position.set(0, 1.15, 0.98); g.add(this.slab); }
  tint(n) { const col = DOORS[n % DOORS.length], dk = new THREE.Color(col).multiplyScalar(0.62); part('door' + (n % 5), (s) => { s.add(egg(0.92, 1.32, 0.08, null, 30, 9), col); for (const [x, y, w, h] of [[-0.4, 0.62, 0.3, 0.42], [0.4, 0.62, 0.3, 0.42], [-0.4, -0.52, 0.3, 0.55], [0.4, -0.52, 0.3, 0.55]]) s.add(egg(w, h, 0.1, null, 20, 9), dk, [x, y, 0.01]); s.add(egg(0.1, 0.1, 0.1, null, 16), 0xe8c050, [0.72, 0.03, 0.16]); s.add(egg(0.26, 0.05, 0.05, null, 14, 6), 0xe8c050, [0, 0.14, 0.1]); s.pair((e) => s.add(egg(0.07, 0.16, 0.05, null, 12, 6), 0x5a5048, [-0.9, e * 0.8, 0.06])); }, cloth(), this.slab); }
  front(from) { const dx = from.x - this.pos.x, dz = from.z - this.pos.z, d = Math.hypot(dx, dz) || 1; return this.door > 0 && (dx * Math.sin(this.yaw) + dz * Math.cos(this.yaw)) / d > 0.1; }
  lose(G, up = 5) { if (this.door <= 0) return; this.door = 0; this.reach = 1.45; this.rush = 16.5; this.want = 4.8; sfx('thud'); G.fight.toss(this.slab, up); this.hopT = 0.35; }
  ignite(G) { if (this.door <= 0) super.ignite(G); else if (!this.char) this.char = 1.5; }
  blown(G, fx, fz, sp, up) { if (this.door > 0) { this.lose(G, 7); this.stun = Math.max(this.stun, 1); G.hintOnce('doorling', 'Off its hinges!', 3); return; } super.blown(G, fx, fz, sp, up); }
  damage(n, from, G, knock, heavy) {
    if (this.dead || this.frozen > 0 || this.door <= 0 || heavy || G.spells.hitKind === 'stomp' || !this.front(from)) { if (heavy) this.lose(G); return super.damage(n, from, G, knock, heavy); }
    this.door -= n; this.jolt = 0.22; sfx('thud'); G.hitStop(0.04); G.shake(0.12); burst(v.set(this.pos.x + Math.sin(this.yaw) * 1.1, this.pos.y + 1.2, this.pos.z + Math.cos(this.yaw) * 1.1), { n: 12, color: 0xd8b080, speed: 5, life: 0.5, size: 0.3, gravity: 10 }); if (this.door <= 0) { this.door = 1; this.lose(G); this.stun = 0.5; } else G.hintOnce('door', 'The door\'s in the way. Get around behind it, jump on top, or just keep hitting it. It\'s only a door.', 8); return true; }
  notice(G) { super.notice(G); say(G, 'door', 'Is that somebody\'s front door? It\'s hiding behind it!'); }
  update(dt, G) { if (this.char > 0 && !this.dead) { this.char -= dt; for (let i = 0; i < 2; i++) if (Math.random() < dt * 30) spawn(v.set(this.pos.x + Math.sin(this.yaw) * 1.1 + Math.random() - 0.5, this.pos.y + Math.random() * 2.2, this.pos.z + Math.cos(this.yaw) * 1.1 + Math.random() - 0.5), { x: 0, y: 3, z: 0 }, { color: 0xff8a3a, life: 0.5, size: 0.55 }); if (this.char <= 0) { this.char = 0; const s = this.slab; burst(s.getWorldPosition(v).clone(), { n: 30, color: 0x5a4a44, speed: 4, life: 0.9, size: 0.5 }); this.door = 1; this.lose(G, 2); super.ignite(G); } }
    super.update(dt, G); if (this.dead) return; let a = this.obj.rotation.y - this.yaw; a = Math.atan2(Math.sin(a), Math.cos(a)); this.yaw += Math.max(-2.1 * dt, Math.min(2.1 * dt, a)); if (this.door > 0) this.obj.rotation.y = this.yaw; }
  pose(dt) { super.pose(dt); this.jolt = Math.max(0, (this.jolt || 0) - dt); if (this.door > 0) { const m = this.mode; this.slab.position.set(0, 1.15, 0.98 - this.jolt * 1.5); this.slab.rotation.x = m === 'lunge' ? 0.7 : m === 'tell' ? -0.35 : Math.sin(this.t * 6) * 0.03; this.slab.rotation.z = this.jolt * 0.5; } }
}

export class Hushling extends Gloomling {
  constructor(pos, scene, isle) { super(pos, scene, isle); this.hush = 7.5; this.heard = 0; this.reward = 6; this.mode = 'hum'; this.mt = 0; this.fearless = true; this.vx = new THREE.Vector3();
    this.ring = new THREE.Mesh(shape('hushR', () => new THREE.RingGeometry(0.975, 1, 72).rotateX(-Math.PI / 2)), new THREE.MeshBasicMaterial({ color: 0xc8c0e8, transparent: true, opacity: 0.35, side: THREE.DoubleSide, depthWrite: false })); this.ring.userData.level = this.obj.userData.level; this.ring.userData.crisp = true; scene.add(this.ring); }
  build(g) { // pale, long and hooded in its own smoke, with one finger always up
    this.body = part('hushling', (s) => { const c = new THREE.Color(0xd4d0e8), d = new THREE.Color(0x2c2644); s.add(lathe([[0.05, 0.1], [0.34, 0.25], [0.5, 0.7], [0.46, 1.2], [0.5, 1.6], [0.52, 1.95], [0.36, 2.3], [0.04, 2.48]], (q, a, k) => { if (k < 0.3) { q.x *= 1 + 0.16 * Math.sin(a * 5); q.z *= 1 + 0.16 * Math.sin(a * 5); } }, 34), (q) => d.clone().lerp(c, Math.min(1, Math.max(0, (q.y - 0.3) / 1.4)))); s.add(tube([[0.42, 1.25, 0.1], [0.5, 1.2, 0.5], [0.2, 1.45, 0.68], [0.03, 1.82, 0.66]], [0.11, 0.09, 0.07, 0.045], 10, 22), 0xa09cba); }, gloomMat({ color: 0xffffff, emissive: 0x16122a, vertexColors: true, rim: 0xd8d0ff }), g); eyes(this, 0.13, 0.2, 2.02, 0.5, 0xfff4d0, 0.0); }
  die(G, drop) { if (!this.dead) { this.ring.visible = false; burst(this.pos, { n: 40, color: 0xe0d8ff, speed: 10, life: 0.7, size: 0.4, flat: true }); sfx('chime'); } super.die(G, drop); }
  update(dt, G) {
    if (this.dead) { this.ring.visible = false; return; } this.timers(dt); if (this.dead) return; const p = this.pos, pl = G.player; this.heard = Math.max(0, this.heard - dt); if (this.fall(dt, G) || this.stun > 0) { this.ring.visible = false; if (!this.dead) this.pose(dt); return; }
    const dx = pl.pos.x - p.x, dz = pl.pos.z - p.z, d = Math.hypot(dx, dz) || 1, on = !G.peace && d < 20 && Math.abs(pl.pos.y - p.y) < 6; this.mt -= dt;
    if (this.mode === 'rush') { const nx = p.x + this.vx.x * dt, nz = p.z + this.vx.z * dt; if (groundAt(nx, nz, p.y + 1.5) > -1e8) { p.x = nx; p.z = nz; } if (d < 1.5 && Math.abs(pl.pos.y - p.y) < 2 && !G.peace) pl.hurt(p, G); if (this.mt <= 0) { this.mode = 'hum'; this.mt = 1; } }
    else if (this.mode === 'turn') { this.obj.rotation.y = Math.atan2(dx, dz); if (this.mt <= 0) { this.mode = 'rush'; this.mt = 0.6; this.vx.set(dx / d * 17, 0, dz / d * 17); sfx('dodge'); } }
    else { if (this.heard > 0 && on && this.mt <= 0) { this.heard = 0; this.mode = 'turn'; this.mt = 0.55; sfx('growl', 0.8); } let mx = 0, mz = 0, sp = 0; if (on) { const k = d > 7 ? 1 : d < 4.5 ? -1 : 0; mx = dx / d * k - dz / d * 0.5; mz = dz / d * k + dx / d * 0.5; sp = k < 0 ? 4.6 : 2.6; this.obj.rotation.y = Math.atan2(dx, dz); } else { const a = this.t * 0.4; mx = this.home.x + Math.cos(a) * 3 - p.x; mz = this.home.z + Math.sin(a) * 3 - p.z; sp = Math.min(2, Math.hypot(mx, mz)); this.obj.rotation.y = Math.atan2(mx, mz); } const l = Math.hypot(mx, mz) || 1; this.step(mx / l, mz / l, dt, G, sp * (this.soak > 0 ? 0.4 : 1)); }
    p.y = groundAt(p.x, p.z, p.y + 1.5); this.ring.visible = d < 30; this.ring.position.set(p.x, p.y + 0.16, p.z); const k = (this.t * 0.5) % 1; this.ring.scale.setScalar(this.hush * (0.25 + 0.75 * k)); this.ring.material.opacity = 0.5 * Math.sin(k * Math.PI); this.pose(dt); }
  pose() { const p = this.pos, t = this.mode === 'turn'; this.obj.position.set(p.x + (t ? (Math.random() - 0.5) * 0.12 : 0), p.y + (this.air ? 0 : 0.25 + Math.sin(this.t * 1.9) * 0.14), p.z); this.obj.rotation.x = this.mode === 'rush' ? 0.7 : 0; this.body.scale.y = this.hitT > 0 ? 0.8 : 1; this.body.material.emissive.setHex(this.hitT > 0 ? 0xffffff : t ? 0x6a3050 : 0x16122a); }
}

function clear(x, z, y, r) { for (const c of colliders) if (!c.camOnly && y < c.top && y + 1.5 > (c.bottom ?? -1e9) && (c.x - x) ** 2 + (c.z - z) ** 2 < (c.r + r) ** 2) return false; return true; }
const WHERE = {
  main: [Lamplighter, [[14, 25], [33, -6], [-20, -18]]],
  /* these four still have to get the bodies the owner chose for them, so they wait
  mist: [Gulper, [[-18, 10], [20, 22], [-30, -2], [13, -20]]],
  gale: [Buffet, [[12, 6], [-14, -10], [24, 8], [-5, 22]]],
  dusk: [Doorling, [[-12, -16], [14, 2], [-16, 10], [4, 22], [24, -8]]],
  hush: [Hushling, [[-14, 2], [8, 16], [12, -14]]], */
};
export function placeFoes(G) { // the nearest clear ground to where each was meant to stand
  for (const id in WHERE) { const [Foe, at] = WHERE[id]; at.forEach(([x, z], n) => { for (let i = 0; i < 40; i++) { const a = i * 2.4, r = i * 0.25, q = P(id, x + Math.cos(a) * r, z + Math.sin(a) * r), y = groundAt(q.x, q.z, q.y + 2); if (y < -1e8 || !clear(q.x, q.z, y, 1.6)) continue; q.y = y; G.gloomlings.push(new Foe(q, G.scene, id, n)); return; } }); }
}
