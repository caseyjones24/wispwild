// The one road (docs/one-road-plan.md): the sun broke into fourteen pieces, one at each main place, and every one of them is needed. A place
// gives its piece in its big moment (a flag its own module sets); nobody else has any. The pieces are kept in the lighthouse at home, whose
// light grows with each one. This module knows which you have (`PIECES`), makes getting one an occasion (`gain`), carries it up into the
// lighthouse (`place`), and holds what goes with the road: Lark the Lamplighter, the path lamps you rest by, and what Ember says in passing.
// State key `road` ({ got: { <place>: 1 }, placed: how many are in the lighthouse, rest: { <isle>: 1 }, lantern: 0 | 1 given | 2 hung, said }).
import * as THREE from 'three';
import { P, WICK, groundAt, colliders, world } from './world.js';
import { glowSprite, burst, spawn, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { placeNew } from './levels.js';
import { Keeper } from './entities.js';
import { Sculpt, tube, lathe, egg, skin } from './beasts.js';

export const PIECES = [
  { id: 'main', name: 'Emberfall', has: (s) => !!s.heart },
  { id: 'wick', name: 'Highwick', has: (s) => !!s.wick?.gift },
  { id: 'mist', name: 'Mistmere', has: (s) => !!s.heart2 },
  { id: 'reed', name: 'The Lantern Sea', has: (s) => !!s.reed?.eel },
  { id: 'gale', name: 'Galecrest', has: (s) => !!s.heart4 },
  { id: 'down', name: 'The Long Downs', has: (s) => !!s.down?.mole },
  { id: 'dusk', name: 'Duskmoor', has: (s) => !!s.heart5 },
  { id: 'holl', name: 'Hollin End', has: (s) => !!s.holl?.land },
  { id: 'hush', name: 'Hushpeak', has: (s) => !!s.heart3 },
  { id: 'fair', name: 'Morrow Fair', has: (s) => !!s.fair?.big },
  { id: 'cinder', name: 'Cinderglass', has: (s) => !!s.heart6 },
  { id: 'rime', name: 'Rimehollow', has: (s) => !!s.heart10 },
  { id: 'clock', name: 'Clockroot', has: (s) => !!s.heart11 },
  { id: 'tide', name: 'Tidewell', has: (s) => !!s.heart12 },
];
const LANDS = ['wick', 'reed', 'down', 'holl', 'fair'];
export const hasPiece = (s, q) => q.has(s) || !!s.road?.had?.[q.id];
export const piecesOf = (s) => Math.min(PIECES.length, PIECES.filter((q) => hasPiece(s, q)).length - (s.sunEnd ? 0 : s.loss?.taken.length || 0) + (s.road?.test || 0)); // the ones you still have
export const foundOf = (s) => Math.min(PIECES.length, PIECES.filter((q) => hasPiece(s, q)).length + (s.road?.test || 0)); // every one you ever found, whoever has it now
// The sun as it stands: a wedge for each piece, bright for the ones you have.
export function sunIcon(n, size = '7vh') {
  let h = ''; const N = PIECES.length, at = (r, k) => { const a = k / N * 6.28318 - 1.5708; return `${(12 + Math.cos(a) * r).toFixed(2)} ${(12 + Math.sin(a) * r).toFixed(2)}`; };
  for (let i = 0; i < N * 2; i++) h += `${i ? ' L' : '<path d="M'}${at(12, i / 2)}`; h += ' z" fill="rgba(18,16,34,.72)"/>'; // a dark plate behind it
  for (let i = 0; i < N; i++) h += `<path d="M${at(3.2, i + 0.14)} L${at(11, i + 0.09)} L${at(11.4, i + 0.5)} L${at(11, i + 0.91)} L${at(3.2, i + 0.86)} z" fill="${i < n ? '#ffc94d' : 'rgba(150,160,195,.4)'}"/>`;
  return `<svg viewBox="0 0 24 24" style="width:${size};height:${size}">${h}</svg>`;
}
// A lump of the sun: broken like glass, lit from inside.
export function chunk(r = 0.5, seed = 1) {
  const g = new THREE.IcosahedronGeometry(1, 1), p = g.attributes.position, col = new Float32Array(p.count * 3), a = new THREE.Color(0xff9a2a), b = new THREE.Color(0xfff0b8), c = new THREE.Color();
  const rough = (x, y, z) => 0.72 + 0.42 * Math.abs(Math.sin(x * 3.1 + seed) * Math.cos(y * 2.7 + seed * 2) + 0.5 * Math.sin(z * 4.3 + seed * 3));
  for (let i = 0; i < p.count; i++) { const x = p.getX(i), y = p.getY(i), z = p.getZ(i), k = rough(x, y, z) * r; p.setXYZ(i, x * k, y * k * 1.25, z * k); }
  for (let i = 0; i < p.count; i += 3) { const k = Math.abs(Math.sin(i * 12.9 + seed)); c.copy(a).lerp(b, k); for (let j = 0; j < 3; j++) { col[(i + j) * 3] = c.r; col[(i + j) * 3 + 1] = c.g; col[(i + j) * 3 + 2] = c.b; } }
  g.setAttribute('color', new THREE.BufferAttribute(col, 3)); const m = new THREE.Mesh(g, new THREE.MeshBasicMaterial({ vertexColors: true, fog: false })); m.userData.crisp = true;
  const o = new THREE.Group(); o.add(m); const gl = glowSprite(0xffb84a, r * 7, 0.7); o.add(gl); o.userData.global = true; o.userData.rock = m; o.userData.glow = gl; return o;
}

// where the path lamps stand: [isle, x, z] in the isle's own layout, and where Lark stands beside it
const by = (id, x, z, dx, dz) => { const p = P(id, x, z); p.x += dx; p.z += dz; return p; };
const LAMPS = { main: () => P('main', 4.5, 41), wick: () => new THREE.Vector3(WICK.x + 7, 0, WICK.z + 70), mist: () => by('mist', -38, 0, 3.8, 3.9), reed: () => by('reed', -112, 5, 3.8, 3.9), gale: () => by('gale', 34, 0, -4.1, 3.7), down: () => by('down', 126, 6, -4.1, 3.7), dusk: () => by('dusk', 0, -35, 3.8, 3.9) };
// what she says beside each lamp, the first time you talk to her there
const BESIDE = {
  mist: [['lark', 'The lake used to come right up to where you\'re standing. I had wet boots for years.', 'You look worn out. Sit down a minute. It\'s been gone this long, it can wait.']],
  reed: [['lark', 'There are four boats still out there. I leave this one burning a little brighter than the others. Just in case.'], ['ember', 'Just in case what?'], ['lark', 'Just in case somebody\'s looking.']],
  gale: [['lark', 'You hear that?'], ['ember', 'No.'], ['lark', 'Me neither. You used to have to shout up here. I never thought I\'d miss it.']],
  down: [['lark', 'I\'ve put this lamp up four times. I come back in the morning and it\'s flat on the ground.', 'I think one of those hills has ears.'], ['ember', 'Hills don\'t have ears!'], ['lark', 'That\'s what I said.']],
  dusk: [['lark', 'I don\'t like doing this one. You light it, and then you can see how much dark there is.', 'Are you sleeping all right? You don\'t look like you\'re sleeping.'], ['ember', 'I sleep in a pocket!'], ['lark', 'I was asking your friend.']],
};
const DOOR = 0.9; // which way the lighthouse door looks

export class Road {
  constructor(G) {
    this.G = G; const s = G.state, old = s.wisps.length > 0, S = this.S = s.road = { got: {}, placed: 0, rest: {}, lantern: 0, said: {}, ...(s.road || {}) }; this.t = 0; this.quietT = 0; this.callT = 4; this.lamps = {};
    if (!S.v) { // the first time: what an older save has done counts, and its old shards become motes
      S.v = 1; S.had = {}; if (s.sunEnd) for (const q of PIECES) S.had[q.id] = 1; /* the sun is mended already */ for (const id of LANDS) if (s[id]?.open) S.had[id] = 1; for (const q of PIECES) if (hasPiece(s, q)) S.got[q.id] = 1; S.placed = s.lighthouse || s.sunEnd ? Object.keys(S.got).length : 0;
      const n = Object.keys(s.shards || {}).length; if (n) s.motes += n * 10; s.shards = {}; if (old) S.said.main = S.said.mist = 1;
    }
    this.at = world.lighthouse.position.clone(); this.top = this.at.clone().setY(this.at.y + 15.9); this.door = this.at.clone().add(new THREE.Vector3(Math.sin(DOOR) * 5, 0, Math.cos(DOOR) * 5)); this.door.y = groundAt(this.door.x, this.door.z, this.at.y + 6);
    this.piece = chunk(0.55, 3); this.piece.visible = false; G.scene.add(this.piece);
    this.beam = lightBeam(0xffd98a, 16, 0.8); this.beam.position.copy(this.door); this.beam.visible = false; this.beam.userData.level = 'home'; G.scene.add(this.beam);
    const iron = skin({ tex: 4 }); for (const id in LAMPS) this.lamps[id] = this.post(id, LAMPS[id](), iron); this.spare = this.lantern(iron); this.spare.visible = S.lantern === 2;
    this.beside = {}; for (const id in LAMPS) { const L = this.lamps[id], pos = this.beside[id] = L.pos.clone().add(new THREE.Vector3(1.9, 0, 0.9)); pos.y = groundAt(pos.x, pos.z, pos.y + 4); } const lark = this.lark = new Keeper('v-lark', this.beside.main, G.scene); lark.col = colliders[colliders.length - 1];
    this.where();
  }
  // ----- the pieces -----
  count() { return piecesOf(this.G.state); }
  got() { return Object.keys(this.S.got).length; }
  waiting() { return this.placing || this.G.loss?.S.party && !this.G.state.sunEnd ? 0 : this.got() - this.S.placed; } // pieces you are carrying
  next() { return PIECES.find((q) => !hasPiece(this.G.state, q)) || null; }
  quiet() {
    const G = this.G, pl = G.player; return G.mode === 'play' && !G.cut && !G.celeb && !G.camView && !G.hang && !G.ferry && !G.voyage.travel && !G.ray.riding && !G.balloon?.on && pl.grounded && !pl.standingOn?.vy && !G.ui.dialogueActive() && !G.ui.pause.open && !G.waking() && !G.guardians.active && !G.lands.boss && !this.placing && !this.playing; }
  gain(q) { // the moment of getting one
    const G = this.G, S = this.S; S.got[q.id] = 1; this.holding = false; G.ui.endCall(); this.callT = 6; const n = this.count(); G.celebrate('a piece of the sun', q.name, `${sunIcon(n, '10vh')}<br>${n} of ${PIECES.length}`); G.celeb.piece = true; this.show = 4.2; this.piece.visible = true; for (const k in G.wisps) if (G.wisps[k].friend) G.wisps[k].obj.visible = false; this.first = n === 1; G.save();
  }
  place(done) { // up into the lighthouse with it
    const G = this.G, pl = G.player, n = this.waiting(); if (n <= 0) return; this.placing = { t: 0, n, done, first: !G.state.lighthouse, a: pl.pos.clone().setY(pl.pos.y + 2.6), lit: 0 }; this.piece.visible = true; G.ui.showHud(false); G.ui.prompt(null); sfx('wisp'); pl.oneShot('Spellcast_Raise', 1.4);
    const f = Math.atan2(this.at.x - pl.pos.x, this.at.z - pl.pos.z); pl.yaw = f;
  }
  placeStep(dt) {
    const Q = this.placing, G = this.G, s = G.state, d = new THREE.Vector3(Math.sin(DOOR + 0.35), 0, Math.cos(DOOR + 0.35)), pos = this.at.clone().addScaledVector(d, 23); pos.y = Math.max(this.at.y + 5, groundAt(pos.x, pos.z, 30) + 2); Q.t += dt;
    G.camView = { pos, at: this.at.clone().setY(this.at.y + 8.6 + Math.min(1, Q.t / 2.4) * 2), fov: 52 };
    if (!Q.lit) { const k = Math.min(1, Q.t / 2.3), e = k * k * (3 - 2 * k), w = (1 - e) * 5; this.piece.position.lerpVectors(Q.a, this.top, e); this.piece.position.x += Math.sin(k * 9) * w * 0.45; this.piece.position.z += Math.cos(k * 9) * w * 0.45 - (1 - e) * 2.2; this.piece.scale.setScalar(1.4); if (Math.random() < dt * 50) spawn(this.piece.position, { x: 0, y: 0.6, z: 0 }, { color: 0xffc860, life: 1, size: 0.4 });
      if (k === 1) { Q.lit = 1; this.piece.visible = false; this.S.placed += Q.n; sfx('heart'); sfx('brazier'); rumble(0.9, 0.7, 500); G.shake(0.4); burst(this.top, { n: 130, color: 0xffd98a, speed: 14, life: 1.6, size: 0.8 }); if (Q.first) { s.lighthouse = true; s.maxHp += 1; G.player.maxHp = s.maxHp; G.player.hp = s.maxHp; G.lightUp(); } G.lhGrow = 0.55; this.glow();
        G.ui.banner(Q.first ? 'the lighthouse is lit' : 'one more in the lighthouse', `${this.S.placed + (this.S.test || 0)} of ${PIECES.length}`, Q.first ? 'You feel stronger: one more heart' : ''); G.save(); } }
    if (Q.t > 5.4) { this.placing = null; G.camView = null; G.ui.showHud(true); G.snapCamera(); Q.done && Q.done(); }
  }
  glow() { const g = this.G.lampGlow; if (g) g.scale.setScalar(13 + this.S.placed * 1.4); } // the more of them, the brighter
  get reach() { return 30 + Math.max(1, this.S.placed) * 4; }

  // ----- lamps to rest by -----
  post(id, p, iron) {
    p.y = groundAt(p.x, p.z, 90); const s = new Sculpt(), D = 0x3c3f4a; s.add(tube([[0, -0.4, 0], [0, 2.9, 0], [0.12, 3.35, 0], [0.5, 3.5, 0], [0.85, 3.3, 0]], [0.09, 0.075, 0.06, 0.05, 0.045], 8, 22), D); s.add(lathe([[0.3, -0.2], [0.26, 0.12], [0.13, 0.3], [0.09, 0.5]], null, 14), 0x4a4d58);
    s.add(lathe([[0.02, 0.34], [0.1, 0.26], [0.3, 0.1], [0.3, 0.06], [0.2, 0.05]], null, 8), D, [0.85, 2.92, 0]); s.add(lathe([[0.2, -0.5], [0.24, -0.46], [0.22, -0.4], [0.02, -0.4]], null, 8), D, [0.85, 2.92, 0]); for (let i = 0; i < 4; i++) { const a = i * 1.5708 + 0.785; s.add(tube([[0.85 + Math.cos(a) * 0.2, 2.5, Math.sin(a) * 0.2], [0.85 + Math.cos(a) * 0.25, 3, Math.sin(a) * 0.25]], [0.02, 0.02], 5), D); }
    const g = new THREE.Group(); s.mesh(iron, g); const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.15, 12, 10), new THREE.MeshBasicMaterial({ color: 0xfff0c0 })); lamp.scale.y = 1.35; lamp.position.set(0.85, 2.72, 0); g.add(lamp); const gl = glowSprite(0xffc46a, 3.4, 0.7); gl.position.copy(lamp.position); g.add(gl);
    g.position.copy(p); g.userData.level = id; this.G.scene.add(g); colliders.push({ x: p.x, z: p.z, r: 0.35, top: p.y + 3 });
    const L = { pos: p, isle: id, lit: true, radius: 9, gl, heal: 0, kindle() {}, update() {}, beacon: { visible: false }, lamp }; this.G.allLamps.push(L); return L;
  }
  spawnAt(id) { const L = this.lamps[id]; return L && this.S.rest[id] ? L.pos.clone().add(new THREE.Vector3(0.6, 0, 2.2)) : null; } // where you come round on this isle
  restStep(dt) {
    const G = this.G, pl = G.player, L = this.lamps[G.level]; if (!L || !L.lit) return; L.gl.scale.setScalar(3.4 + Math.sin(this.t * 7) * 0.12); if (Math.hypot(pl.pos.x - L.pos.x, pl.pos.z - L.pos.z) > 3.6 || Math.abs(pl.pos.y - L.pos.y) > 3 || !pl.grounded) { L.heal = 0; return; }
    if (!this.S.rest[L.isle]) { this.S.rest[L.isle] = 1; sfx('spark'); G.hintOnce('lamp', 'Rest by a lamp to get your hearts back. If you faint, you\'ll wake up here.', 8); G.save(); }
    if (pl.hp < pl.maxHp && (L.heal += dt) > 1.3) { L.heal = 0; pl.hp += 1; sfx('chime'); burst(pl.pos.clone().setY(pl.pos.y + 1), { n: 14, color: 0xffd98a, speed: 2, life: 0.9, size: 0.3, up: 2 }); }
  }
  lantern(iron) { // Lark's spare one, on a bracket out over the lighthouse door
    const s = new Sculpt(), D = 0x8a94a8, g = new THREE.Group(); s.add(tube([[0, 0.5, -1], [0, 0.55, -0.1], [0, 0.4, 0]], [0.05, 0.05, 0.03], 7), 0x3c3f4a); s.add(lathe([[0.02, 0.42], [0.09, 0.34], [0.27, 0.16], [0.27, 0.12], [0.18, 0.1]], null, 8), D); s.add(lathe([[0.18, -0.42], [0.22, -0.38], [0.2, -0.32], [0.02, -0.32]], null, 8), D); for (let i = 0; i < 4; i++) { const a = i * 1.5708 + 0.785; s.add(tube([[Math.cos(a) * 0.19, -0.4, Math.sin(a) * 0.19], [Math.cos(a) * 0.23, 0.13, Math.sin(a) * 0.23]], [0.018, 0.018], 5), D); } s.mesh(iron, g);
    const l = new THREE.Mesh(new THREE.SphereGeometry(0.13, 12, 10), new THREE.MeshBasicMaterial({ color: 0xe8f2ff })); l.scale.y = 1.4; l.position.y = -0.12; g.add(l); const gl = glowSprite(0xcfe2ff, 2.6, 0.6); gl.position.y = -0.12; g.add(gl); g.position.copy(this.at).add(new THREE.Vector3(Math.sin(DOOR) * 3.9, 3.7, Math.cos(DOOR) * 3.9)); g.rotation.y = DOOR; g.userData.level = 'home'; this.G.scene.add(g); return g;
  }

  // ----- Lark -----
  where() { // always a few lamps ahead of you: on Emberfall until Highwick's long night is over, then at the next place with a piece in it; once the supper has begun she is off the road
    const s = this.G.state, dark = !!this.G.loss?.gone(); if (dark !== this.dark) { this.dark = dark; for (const id in this.lamps) { const L = this.lamps[id]; L.lit = !dark; L.gl.visible = !dark; L.lamp.visible = !dark; } }
    const at = s.sunEnd || s.loss?.party || s.loss?.done ? '' : !s.wick?.night ? 'main' : !this.S.lantern && !s.heart2 ? 'wick' : ['mist', 'reed', 'gale', 'down'].find((id) => !hasPiece(s, PIECES.find((q) => q.id === id))) || 'dusk'; if (at === this.larkAt) return; this.larkAt = at;
    const k = this.lark, i = colliders.indexOf(k.col); if (i >= 0) colliders.splice(i, 1); k.model.visible = k.flame.g.visible = !!at; if (!at) return; const p = this.beside[at]; k.pos.copy(p); k.model.position.copy(p); k.met = false; k.col.x = p.x; k.col.z = p.z; k.col.top = p.y + 2; colliders.push(k.col); for (const o of [k.model, k.flame.g]) { o.userData.level = at; placeNew(o); }
  }
  larkPos() { return this.lark.pos; }
  talk() {
    const G = this.G, S = this.S, D = S.said, say = (list, done) => G.story.scene(list, done), n = D.lark = (D.lark || 0) + 1;
    if (this.larkAt !== 'main' && !S.lantern && G.state.wick?.night) return say([['lark', 'There you are. You held off the whole dark with one bonfire. I\'d have paid to see that.'], ['ember', 'We\'re keeping the pieces in the lighthouse! All of them!'], ['lark', 'Are you? Then you\'ll want a good lantern up there. I\'ve got a spare.', 'It\'s an old one, but it\'s never gone out on me.']], () => { S.lantern = 1; sfx('wisp'); G.ui.objective('Hang Lark\'s lantern in the lighthouse at home', 9); G.save(); });
    if (n === 1) return say([['lark', 'You\'re new. I know everybody on this road.', 'I\'m Lark. I do the lamps. Somebody has to.', 'Sit by one when you\'re tired. It\'ll put you right.', 'How are you, though?'], ['ember', 'We\'re great!'], ['lark', 'I was asking your friend.']]);
    if (n === 2) return say([['ember', 'What happened to your hand?'], ['lark', 'This? Old burn. I\'m terrible with stoves.']]);
    const b = BESIDE[this.larkAt]; if (b && !D['lk' + this.larkAt]) { D['lk' + this.larkAt] = 1; G.save(); return say(b); }
    const more = this.larkAt !== 'main' ? ['Agnes tried to give me a pie. I said I\'d just eaten.', 'I\'ll be a few lamps ahead of you, most likely. I walk faster than I look.', 'How\'s Bram? Did he ever turn around?'] : ['This one was out for a year before anybody told me. Imagine that. A whole year, and everybody just walked past it in the dark.', 'If you see a lamp that\'s lit, that was me. If you see one that isn\'t, I\'m getting to it.', 'You\'ve got straw in your hair. No, other side.'];
    G.ui.say('Lark, the lamplighter', [more[n % 3]]);
  }

  // ----- what Ember says in passing -----
  passing(dt) {
    const G = this.G, s = G.state, D = this.S.said, p = G.player.pos, lv = G.level; if (!s.wisps.includes('ember') || G.cut || G.celeb || G.camView || G.ui.dialogueActive() || this.placing || G.lands.boss || G.ui.calling() || (this.callT -= dt) > 0) return; this.callT = 0.5;
    const e = (k, on, text, who = 'Ember') => { if (D[k] || !on) return false; D[k] = 1; this.callT = 7; G.ui.call(who, text); sfx('talk'); G.save(); return true; }, near = (q, r) => q && Math.hypot(q.x - p.x, q.z - p.z) < r;
    if (lv === 'home') return e('door', this.waiting() > 0 && s.lighthouse, 'Hurry up, let\'s get it inside! It\'s heavy! Not for me, I\'m not carrying it.') || e('bigger', this.S.placed === 2, 'The sun looks a little fatter. Does it look fatter to you?');
    if (lv === 'main') return e('lark0', this.larkAt === 'main' && !D.lark && near(this.larkPos(), 9), 'Watch your step. I haven\'t got to that one yet.', 'Somebody with a lamp') || e('up', !s.heart && G.player.lift > 7 && !G.player.grounded, 'We\'re flying! Is this flying? I think this is flying!') || e('see', !s.heart && p.y > G.hot.top - 26 && near(G.hot.T, 40), 'There\'s somebody up there. They\'re just sitting there.') || e('grass', !!s.heart && G.hot.stage === 3 && G.showpiece.main.busy === false, 'Is grass always green? Nobody told me it was green!');
    if (lv === 'wick') return e('here', !s.wick.open, 'There\'s a piece here somewhere. Somebody has to know where. Is anybody home?') || e('hide', !s.wick.open && Object.keys(G.lands.wick.said).some((q) => q.startsWith('no')), 'I just saw a curtain move. There are people in there!') || e('toast', !!s.wick.open && !s.wick.night, 'I like it here. It smells like toast.') || e('lark1', this.larkAt === 'wick' && !this.S.lantern && near(this.larkPos(), 30), 'Hey, it\'s Lark!');
    if (lv === 'mist') return e('lake', !s.heart2, 'This was a lake? Where did it all go?') || e('tide', !s.heart2 && s.wisps.includes('tide'), 'It says it\'s only a drip. The rest of it is stuck up there, behind our piece!') || e('cork', !s.heart2 && G.surf.stage === 0 && p.distanceTo(G.surf.cis) < 26, 'I can see it! It\'s jammed in the spring like a cork!');
    if (lv === 'gale') return e('bell', !s.heart4, 'What\'s a bell? Is it a loud thing? I hope it\'s a loud thing.') || e('peal', !s.heart4 && G.peal.chain.length === 5, 'Don\'t touch the ground! Don\'t touch the ground!') || e('answer', !!s.heart4 && G.peal.stage === 3 && !G.showpiece.gale.busy && !!this.S.got.gale, 'Hello? Is anybody there?', 'Somebody, a long way off') || e('answer2', !!D.answer, 'Somebody answered! It came from the hills, out west!');
    const kd = G.kin.a.dusk, R = s.reed || {}, W = s.down || {}, H = s.holl || {};
    if (lv === 'dusk') return e('dark', !s.heart5, 'It\'s really dark here. I\'m not scared. Are you scared?') || e('race', !s.heart5 && kd?.run && kd.bag.length > 1, 'Moss is taking all our lights! Go bump into Moss!') || e('one', G.glim.one, 'They\'re one piece again! It was one piece the whole time!');
    if (lv === 'reed') return e('sea', !R.open, 'That\'s a lot of water. I think that\'s too much water.') || e('goat', !R.open && G.lands.reed.chain.some((q) => q.i === 3), 'There\'s a goat on that one! Hi, goat!') || e('lamp', !!R.open && !R.eel && !G.lands.reed.far.lit, 'Our piece is in that lamp! I can see it from here!');
    if (lv === 'down') return e('hill', !W.hare, 'That hill\'s breathing. Do hills breathe?') || e('voice', !!W.hare && !W.open, 'It\'s only a voice! Where\'s the rest of her?') || e('feet', !!W.open && !W.mole, 'It\'s using our piece as a foot warmer? That\'s so rude!');
    if (lv === 'holl') return e('fog', !H.lit, 'I don\'t like that fog. Can we stay up high?') || e('knees', !!H.lit && !H.land && G.lands.holl.houses.some((h) => h.on), 'We\'re wearing a house!') || e('well', !!H.land && !H.open, 'Look, down by the well! There\'s somebody sitting there!');
    return false;
  }

  // ----- the hooks every module in G.extras has -----
  fireAt() { return false; }
  waterAt() { return false; }
  gust() {}
  targets() {}
  solidHit() { return false; }
  pound() {}
  interact(p) {
    const G = this.G; if (this.larkAt === G.level && p.distanceTo(this.larkPos()) < 3.4) return { html: '<span class="btn x">X</span> Talk to Lark', act: () => this.talk() };
    if (G.level !== 'home' || Math.hypot(p.x - this.door.x, p.z - this.door.z) > 2.6) return null;
    if (this.waiting() > 0) return { html: `<span class="btn x">X</span> Put ${this.waiting() > 1 ? 'the pieces' : 'the piece'} in the lighthouse`, act: () => this.place(() => this.after()) };
    if (this.S.lantern === 1) return { html: '<span class="btn x">X</span> Hang up Lark\'s lantern', act: () => { this.S.lantern = 2; this.spare.visible = true; sfx('brazier'); burst(this.spare.position, { n: 40, color: 0xdfeaff, speed: 4, life: 1, size: 0.4 }); G.save(); G.ui.call('Sable', 'That\'s a nice one. It looks right up there.', 5); } };
    return null;
  }
  after() { const q = this.G.atlas.next(); if (q) this.G.ui.objective(q.t, 12); }
  update(dt) {
    this.t += dt; const G = this.G, s = G.state, p = G.player.pos; this.where(); if (this.larkAt === G.level) this.lark.update(dt, G);
    if (this.placing) { this.piece.userData.rock.rotation.y += dt * 2.4; this.placeStep(dt); return; }
    if (this.show > 0) { this.show -= dt; const k = Math.min(1, (4.2 - this.show) * 2); this.piece.position.set(p.x, p.y + 2.2 + k * 0.75 + Math.sin(this.t * 2) * 0.06, p.z); this.piece.scale.setScalar(k * 1.15); this.piece.userData.rock.rotation.y += dt * 1.5; if (Math.random() < dt * 24) spawn(this.piece.position, { x: (Math.random() - 0.5) * 2, y: 1, z: (Math.random() - 0.5) * 2 }, { color: 0xffd98a, life: 0.9, size: 0.3 });
      if (this.show <= 0) { this.piece.visible = false; for (const k in G.wisps) if (G.wisps[k].friend) G.wisps[k].obj.visible = true; G.ui.objective(this.first ? 'Take it home to Sable' : 'Take it home to the lighthouse', 10); this.first = false; } return; }
    if (this.holding && G.mode !== 'title') { const pv = G.player.vel; this.piece.visible = true; this.piece.position.set(p.x - pv.x * 0.02, p.y + 2.6, p.z - pv.z * 0.02); this.piece.scale.setScalar(1.15); this.piece.userData.rock.rotation.y += dt * 2; if (Math.random() < dt * 40) spawn(this.piece.position, { x: -pv.x * 0.2 + (Math.random() - 0.5) * 2, y: 1, z: -pv.z * 0.2 + (Math.random() - 0.5) * 2 }, { color: 0xffd98a, life: 0.8, size: 0.4 }); }
    this.beam.visible = G.level === 'home' && (this.waiting() > 0 || this.S.lantern === 1); if (G.mode === 'title') return;
    const q = PIECES.find((x) => !this.S.got[x.id] && x.has(s)); if (q && this.quiet()) { if ((this.quietT += dt) > 3) { this.quietT = 0; this.gain(q); } } else this.quietT = 0;
    this.restStep(dt); this.passing(dt);
  }
}
