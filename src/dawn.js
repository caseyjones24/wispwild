// The end of the story (docs/the-story.md, from "The offer" on). This module knows how far along it you are and moves you from one part to the
// next: 0 the offer, 1 the night before, 2 the crossing (reach.js), 3 the giant and her first three pieces (giant.js), 4 the lights go out and
// you fall (fall.js), 5 everybody comes (allhands.js), 6 the hand on the fleet, 7 the dive, 8 the yard inside the sun (yard.js), 9 the last
// piece, 10 morning (morning.js), 11 afterwards. Each is a checkpoint: come back later and the ship at home takes you to where you were.
// State key `dawn` ({ at, no: 1 once you have turned her down, m: pieces won with everybody's help }). Test: tools/dawntest.js.
import * as THREE from 'three';
import { P, SHELL, groundAt, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Sculpt, lathe, tube, egg, skin } from './beasts.js';
import { showLevel, placeNew } from './levels.js';
import { Actor } from './kin.js';
import { Reach } from './reach.js';
import { Fleet } from './fleet.js';
import { Drop } from './drop.js';
import { AllHands } from './allhands.js';
import { Dive } from './dive.js';
import { Yard } from './yard.js';
import { Morning } from './morning.js';

const V3 = THREE.Vector3, v = new V3();
const ASK = [
  ['lark', "Don't get up. I've only come to talk. I made tea."],
  ['lark', "I could take that last piece off you. I can't take Ember. I tried, and it hurt.", "So I'm asking. Isn't that what you wanted, little one?", "I can do one island. I've worked it all out. Warm, forever, and everybody you like can come. Sable's there already.", "I can't do all of them. I tried. A little girl died.", "Just say yes. You must be so tired."],
];
const AGAIN = [['lark', "It isn't real yet. It could be.", "Your tea's going cold."]];
const NO = [
  ['ember', "No!"],
  ['lark', "No. I didn't think so."],
  ['ember', "And I'm not little. I'm medium."],
  ['lark', "Then I'll have to come and get you. I'm sorry. I really am.", "Drink the tea, at least. It's cold out there."],
];
const DOCK = [
  ['juniper', "I'm not coming with you.", "I gave it to her. I gave it all to her, and I thought I was being kind.", "I've never asked anybody for anything. I just show up and hand things over.", "So I'm going to stay here and ask. It's going to be horrible."],
  ['juniper', "Here. Put this inside your coat. It's the first one she ever wrote.", "Somebody should read it to her. The right somebody."],
  ['orrin', "So. We get her pieces and put them back in the shell. That's the whole plan.", "I had a longer one, but it was mostly screaming."],
];
const DREAM = { // nobody here ever gets to the end of a sentence
  sable: ["Sit down, sit down. I've made", "Isn't it lovely? I was just saying", "You don't have to go anywhere. You can just"], moss: ["What an evening. I haven't seen a gloomling since", "I was going to go home, but then I"], nell: ["Listen to that. You can hear the", "I had a tune in my head, and now it's"], wren: ["The lake's full. I think. I haven't been to", "Have some soup. It's still"], bram: ["I'm not even scared. I can't remember what I was"], agnes: ["We should have a dance. We should always have a", "Fitch was here a minute ago. He was"],
};
const NIGHT = {
  moss: ["Eleven lights in a jar. It isn't much, but I've always thought eleven was a good number."], nell: ["I brought the small bells. I couldn't carry the big one. I did try."], wren: ["That's my good barrel. I've got nineteen more like it. You never know."], bram: ["I don't care for boats. Or bridges. I walked here with my eyes shut.", "I'm not staying long. I'm staying till it's done."], agnes: ["We left every fire in Highwick burning. Every single one. Fitch is sitting up with them."],
  tully: ["There are forty boats tied up under your island. We ran out of things to tie them to."], hesper: ["I left the Far Lamp lit. I turned it round to face up."], dot: ["I'm supposed to be in bed."], marl: ["The hares came as well. Nobody asked them. They just came."], cobb: ["Nice stove, isn't it? It came all the way across the bridge on that cart. So did I, mostly."], hob: ["Go on. We'll keep it warm."],
};

export class Dawn {
  constructor(G) {
    this.G = G; const s = G.state; this.S = s.dawn = { at: 0, ...(s.dawn || {}) }; if (s.sunEnd) this.S.at = 11; this.mode = null; this.t = 0; this.phase = null; this.said = {}; this.sable = false; this.orrin = false; const V = G.voyage; V.moors.cnight = this.mooring(P('home', -96, 40).setY(15)); V.moors.cgulf = this.mooring(new V3(SHELL.x, SHELL.y + 3, SHELL.z + 1500), 0); V.moors.cwreck = this.mooring(new V3(SHELL.x + 33, SHELL.y + 3, SHELL.z + 37), 2.4);
    this.lit = new THREE.MeshLambertMaterial({ vertexColors: true }); this.clay = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true })); this.fleet = new Fleet(G); this.reach = new Reach(G, this); this.drop = new Drop(G, this); this.all = new AllHands(G, this); this.dive = new Dive(G, this); this.yard = new Yard(G, this); this.morn = new Morning(G, this); this.parts = { reach: this.reach, drop: this.drop, all: this.all, dive: this.dive, yard: this.yard, morn: this.morn };
    this.table(); if (this.on) this.set();
  }
  mooring(c, yaw = 0) { const d = new V3(Math.cos(yaw), 0, -Math.sin(yaw)); return { id: 'dawn', shore: c.clone().addScaledVector(d, 3.2), c: c.clone(), yaw, dir: d.negate() }; }
  // ----- where it stands -----
  get on() { const G = this.G; return !!G.loss?.gone() && !!G.state.heart12 && this.S.at < 11; }
  get night() { return this.on && this.S.at >= 1; } // Juniper is at home
  get hush() { return this.on && this.phase !== 'giant' && this.phase !== 'all'; } // the giant keeps still, and Loft doesn't come
  set() { const s = this.G.state.story; if (s.told < 3) s.told = 3; }
  to(k) { if (this.S.at < k) { this.S.at = k; this.G.save(); } }
  get belfry() { return this.phase === 'all' && this.all.mode === 'play' && this.all.r === 3 ? this.all.belfry : this.phase === 'dive' ? this.dive.belfry : null; }
  get still() { return !!this.trip || !!this.phase && !!this.part()?.still; } // nobody moves while something is being shown
  part() { return this.parts[this.phase]; }
  spawnAt() { return null; }
  fainted() { // back in it within a moment, and nothing anybody said is said again
    const G = this.G; if (!this.on || !this.phase) return false; this.faints = (this.faints || 0) + 1; if (this.phase === 'giant') { const c = G.giant.c; G.player.teleport(new V3(c.x, G.giant.floor(c.x, c.z + 20) + 0.2, c.z + 20), Math.PI); G.giant.start(); G.snapCamera(); if (this.faints % 3 === 0) { G.player.maxHp = Math.max(G.player.maxHp, G.state.maxHp); G.ui.call('Orrin', 'Have an apple. I keep one in my boot.', 3); } return true; } return !!this.part()?.again();
  }
  cast(kind) { return !!this.phase && !!this.part()?.cast?.(kind); }
  next() {
    const G = this.G, S = this.S; if (!this.on) return null; const ship = { t: 'Sail home to Lantern Rest', at: G.voyage.ship.position }; if (this.phase === 'giant') return G.giant.next(); if (this.phase) return this.part().next?.() || { t: 'Get the sun back', at: null };
    if (S.at === 0) return ship; if (G.level !== 'home') return ship; if (S.at === 1) return { t: 'Find Juniper on the dock', at: G.loss.june.pos, lv: 'home' }; return { t: 'Take the helm, and sail into the sun', at: G.voyage.helmPos(), lv: 'home' };
  }

  // ----- from one part to the next -----
  via(w) { // the ship is about to sail: where to? null if something has to happen first
    const G = this.G, S = this.S; if (!this.on || w.own) return w;
    if (w.id === 'wisp' && S.at === 0) return { ...w, own: 1, berth: 'cnight' };
    if (w.id !== 'sun' || S.at < 2) return w; const go = { ...w, own: 1, home: 'shell', name: 'The Sun', berth: 'cgulf' }; if (S.at === 2 && !this.said.um && !G.simmed) { this.said.um = 1; this.um(() => G.voyage.sail(go)); return null; } return go;
  }
  um(done) { // what you see over your shoulder as you go
    const G = this.G, J = G.loss.june.pos, c = this.crate ||= this.box(), p = this.spots.crate; c.position.copy(p); c.visible = true; J.copy(p).y += 0.62; G.loss.june.watch = false; G.loss.june.yaw = this.face(p, this.spots.fire); const f = v.copy(this.spots.fire).sub(p).setY(0).normalize().clone(), e = p.clone().addScaledVector(f, 4.9).add(new V3(f.z * 1.8, 1.7, -f.x * 1.8)); G.ui.showHud(false); G.player.frozen = true; this.mode = 'um'; G.camView = { pos: e, at: p.clone().setY(p.y + 1.7), fov: 42 }; for (const id in this.crowd) { const a = this.crowd[id]; a.watch = false; a.yaw = this.face(a.pos, p); } G.ui.say('Juniper', ['Um.'], () => { this.mode = null; G.camView = null; G.player.frozen = false; G.ui.showHud(true); done(); });
  }
  arrive(w) { const G = this.G; if (w.berth === 'cnight') { G.state.checkpoint = 'home'; this.offer(); return; } G.state.checkpoint = 'home'; this.begin(Math.min(7, Math.max(2, this.S.at))); }
  begin(k) {
    const G = this.G; this.to(k); if (this.phase) this.part()?.stop?.(); this.mode = null; this.said = {}; const pl = G.player; pl.frozen = false; G.camView = null; if (k >= 3 && k <= 7) this.wreck(); this.orrin = k >= 2 && k < 11; this.unset();
    if (k === 2) { this.phase = 'reach'; this.reach.start(); } else if (k === 3) { this.phase = 'giant'; this.ashore(); } else if (k === 4) { this.phase = 'drop'; this.drop.start(); } else if (k === 5 || k === 6) { this.phase = 'all'; this.all.start(k); } else if (k === 7) { this.phase = 'dive'; this.dive.start(); } else if (k === 8 || k === 9) { this.phase = 'yard'; this.yard.start(k); } else if (k === 10) { this.phase = 'morn'; this.morn.start(); }
  }
  ashore() { // standing up out of the wreck
    const G = this.G, c = G.giant.c, y = G.giant.floor(c.x, c.z + 26); G.player.teleport(new V3(c.x, y + 0.1, c.z + 26), Math.PI); G.turnCamera(0, 0.1); G.snapCamera(); this.person(this.orr, new V3(c.x + 24, G.giant.floor(c.x + 24, c.z + 29), c.z + 29), c, 'shell'); G.giant.live = false; G.ui.showHud(true); if (!this.said.up) { this.said.up = 1; G.ui.call('Orrin', 'I\'ll stay with the ship! What\'s left of it! You go and annoy her!', 4.5); }
  }
  wreck() { const G = this.G, V = G.voyage; if (V.at !== 'cwreck') V.moorAt('cwreck'); V.planks.visible = false; V.ship.rotation.set(0.12, V.moors.cwreck.yaw, 0.26); G.state.shipAt = 'home'; }
  unwreck() { const V = this.G.voyage; V.ship.rotation.set(0, V.ship.rotation.y, 0); V.planks.visible = true; }
  // to another level, in the dark; `then` runs when the picture comes back
  move(level, name, place, then) { const G = this.G; this.trip = { t: 0, level, name, place, then }; G.player.frozen = true; G.ui.showHud(false); G.ui.fadeTo(1, 0.6); }
  tripStep(dt) {
    const G = this.G, T = this.trip; if (T.wait) { if (!T.wait.done) return; T.wait = null; } T.t += dt; if (T.t > 0.8 && !T.built) { T.built = 1; T.wait = G.loadWorld(T.level, T.name); return; }
    if (T.built && !T.moved) { T.moved = 1; G.region = T.level; showLevel(G, G.levelOf(T.level)); G.needWorld?.(T.level); T.place(); G.snapCamera(); T.wait = G.paintWorld(); return; } if (T.moved) { this.trip = null; G.ui.sail(null); G.ui.fadeTo(0, 1); G.player.frozen = false; T.then?.(); }
  }

  // ----- people -----
  face(a, b) { return Math.atan2(b.x - a.x, b.z - a.z); }
  person(a, p, look, lv) { a.pos.copy(p); a.yaw = this.face(p, look); a.lv = lv; a.watch = false; a.move = null; a.ran = false; a.model.userData.level = lv; a.model.visible = true; a.model.position.copy(p); a.model.rotation.set(0, a.yaw, 0); a.play('Idle'); if (a.flame) { a.flame.g.userData.level = lv; a.flame.g.visible = true; placeNew(a.flame.g); } placeNew(a.model); return a; }
  away(a) { a.model.visible = false; if (a.flame) a.flame.g.visible = false; }
  get orr() { return this.G.deep.orrin; }
  get lark() { return this.G.loss.lark; }
  get june() { return this.G.loss.june; }
  borrow() { // everybody you have met, from the fair; the same people, so nothing new to build
    const F = this.G.lands.fair; for (let i = 0; i < 20 && F.come(); i++); const o = {}; for (const id in F.a) if (id !== 'juniper') o[id] = F.a[id]; return o;
  }
  lend() { const F = this.G.lands.fair; for (const id in F.a) if (F.a[id].lv !== 'fair' && F.spot[id]) { const a = F.a[id]; this.person(a, F.spot[id], F.spot[id], 'fair'); a.watch = true; } }
  who(id) { const F = this.G.lands.fair; return F.names[id] || id; }

  // ----- the offer -----
  table() {
    const s = new Sculpt(), g = this.tea = new THREE.Group(); s.add(new THREE.CylinderGeometry(0.62, 0.62, 0.07, 26), 0x8a6040, [0, 0.72, 0]); s.add(tube([[0, 0, 0], [0, 0.35, 0], [0, 0.72, 0]], [0.16, 0.06, 0.12], 9, 6), 0x5a3c28); s.add(egg(0.2, 0.17, 0.2, null, 18), 0x4a6a8a, [0.05, 0.92, 0]); s.add(tube([[0.2, 0.9, 0], [0.33, 0.96, 0], [0.38, 1.05, 0]], [0.045, 0.035, 0.025], 7, 5), 0x4a6a8a); s.add(egg(0.05, 0.04, 0.05, null, 8), 0xd8b060, [0.05, 1.1, 0]); for (const z of [-0.36, 0.36]) s.add(lathe([[0.05, 0], [0.1, 0.03], [0.12, 0.13], [0.105, 0.12], [0.02, 0.09]], null, 14), 0xe8dcc8, [-0.12, 0.76, z]); s.mesh(this.clay, g); g.visible = false; g.userData.level = 'home'; this.G.scene.add(g);
  }
  offer() {
    const G = this.G, V = G.voyage, pl = G.player, d = (x, z) => V.deckAt(x, z); this.mode = 'offer'; this.t = 0; this.dreams = 0; pl.frozen = true; G.ui.showHud(false); this.orrin = false; this.away(this.orr); this.tea.position.copy(d(0, 0.9)); this.tea.rotation.y = V.ship.rotation.y; this.tea.visible = true; this.back(); G.ui.call('Ember', 'Everybody\'s asleep. Except us. And... her.', 3.5);
  }
  back() { const G = this.G, V = G.voyage, me = V.deckAt(0, -0.7), her = V.deckAt(0, 2.3); G.player.teleport(me.setY(me.y + 0.02), this.face(me, her)); this.person(this.lark, her, me, 'home'); G.turnCamera(this.face(her, me) - 0.6, 0.15); G.snapCamera(); }
  ask() { const G = this.G; this.mode = 'choose'; G.ui.openPause([{ label: () => 'Yes', act: () => { G.ui.closePause(); this.mode = 'yes'; } }, { label: () => 'No', act: () => { G.ui.closePause(); this.mode = 'no'; } }], 'Just say yes', false); }
  offerStep(dt) {
    const G = this.G; G.loss.gloom = this.mode === 'dream' ? 0 : 0.86; if (this.mode !== 'dream') G.opening.day = 0.15; if (this.mode === 'offer' && this.t > 3.4) { this.mode = 'talk'; G.story.scene(ASK, () => { G.ui.showHud(false); this.hold(); this.ask(); }); }
    else if (this.mode === 'choose' && !G.ui.pause.open) this.ask(); // there is no way round answering
    else if (this.mode === 'yes') { this.mode = 'going'; this.t = 0; sfx('chime'); G.ui.fadeTo(1, 1.4); } else if (this.mode === 'going' && this.t > 1.6) this.dream();
    else if (this.mode === 'no') { this.mode = 'talk'; G.story.scene(NO, () => { G.ui.showHud(false); burst(v.copy(this.lark.pos).setY(this.lark.pos.y + 1), { n: 60, color: 0x2a1e3c, speed: 5, life: 1.3, size: 1.1 }); sfx('gust'); this.away(this.lark); this.S.no = 1; this.mode = 'leave'; this.t = 0; }); }
    else if (this.mode === 'leave' && this.t > 1.6) { this.mode = 'fade'; this.t = 0; G.ui.fadeTo(1, 0.9); } else if (this.mode === 'fade' && this.t > 1.1) this.home();
    else if (this.mode === 'dream') this.dreamStep(dt); else if (this.mode === 'waking' && this.t > 1.2) { this.wakeUp(); }
    if (this.tea.visible && Math.random() < dt * 5) { v.copy(this.tea.position).y += 1.15; spawn(v, { x: 0, y: 0.5, z: 0 }, { color: 0xd8e0f0, life: 1.2, size: 0.18 }); }
  }
  hold() { const G = this.G, a = G.player.pos, b = this.lark.pos, m = a.clone().lerp(b, 0.5), d = v.set(b.x - a.x, 0, b.z - a.z).normalize(); G.camView = { pos: m.clone().add(new V3(-d.z * 4.6, 2.2, d.x * 4.6)), at: m.clone().setY(m.y + 1), fov: 40 }; }
  // she shows you what it would be like
  dream() {
    const G = this.G, pl = G.player, H = G.house, b = G.loss.bed; this.mode = 'dream'; this.t = 0; this.dreams++; this.dark = 0; this.said = {}; G.camView = null; G.opening.day = 0.9; this.sable = true; this.away(this.lark); const k = G.keeper, at = (x, z) => { const q = b.clone().add(new V3(x, 0, z)); q.y = groundAt(q.x, q.z, b.y + 3); return q; };
    const s = at(1.9, -2.9); this.was = k.pos.clone(); k.pos.copy(s); k.model.position.copy(s); k.model.visible = true; if (k.flame) k.flame.g.visible = true; this.dreamers = this.borrow(); let i = 0; for (const id of ['moss', 'nell', 'wren', 'bram', 'agnes']) { const a = this.dreamers[id]; if (!a) continue; const an = 2.2 + i++ * 0.85, q = at(1.2 + Math.cos(an) * 4.6, -2.6 + Math.sin(an) * 4.6); this.person(a, q, s, 'home'); }
    pl.teleport(at(1.2, 1.2), this.face(at(1.2, 1.2), s)); pl.frozen = false; G.turnCamera(this.face(s, pl.pos), 0.2); G.snapCamera(); G.ui.fadeTo(0, 1.6); G.ui.showHud(false); this.arch ||= this.gate(); this.arch.visible = true; this.far ||= this.isles(); this.far.forEach((q) => { q.visible = true; q.userData.k = 1; });
  }
  gate() { const s = new Sculpt(), g = new THREE.Group(), p = this.spots0(); for (const e of [-1, 1]) s.add(tube([[e * 1.1, -0.3, 0], [e * 1.1, 1.2, 0], [e * 1.1, 2.3, 0]], [0.12, 0.1, 0.1], 8, 5), 0x8a6a48); s.add(tube([[-1.15, 2.25, 0], [0, 2.7, 0], [1.15, 2.25, 0]], [0.09, 0.08, 0.09], 8, 12), 0x8a6a48); for (let i = 0; i < 12; i++) s.add(egg(0.16, 0.14, 0.16, null, 9), [0xf2b8c8, 0x6fa05a, 0xf6e2a0][i % 3], [-1.1 + i * 0.2, 2.3 + Math.sin(i / 11 * Math.PI) * 0.42, 0.08 * (i % 2 ? 1 : -1)]); s.mesh(this.clay, g); g.position.copy(p.gate); g.rotation.y = this.face(p.gate, this.G.loss.bed); g.userData.level = 'home'; this.G.scene.add(g); placeNew(g); return g; }
  isles() { const l = [], b = this.G.loss.bed; for (let i = 0; i < 9; i++) { const a = i * 0.7 + 0.3, m = glowSprite([0xffc060, 0xffd890, 0xffa850][i % 3], 9, 0.95); m.position.set(b.x + Math.cos(a) * 130, b.y - 4 + (i % 3) * 5, b.z + Math.sin(a) * 130); m.userData.global = true; this.G.scene.add(m); l.push(m); } return l; }
  dreamStep(dt) {
    const G = this.G, p = G.player.pos, t = this.t, say = (k, at, l, s = 4) => { if (t > at && !this.said[k]) { this.said[k] = 1; G.ui.call('Ember', l, s); } }; for (const id in this.dreamers) { const a = this.dreamers[id]; if (a.lv === 'home') { a.update(dt, G); a.person.joy = 1; } }
    if (this.dreams === 1) { say('a', 3, 'It\'s warm! Is it finished? Did we do it?'); say('b', 14, 'Nobody\'s eating the soup.'); say('c', 27, 'A light just went out, over the sea. Nobody looked.'); say('d', 44, 'Why doesn\'t anybody finish what they\'re saying?'); say('e', 62, 'I want to go. Can we go? The gate\'s open.'); } else say('e', 5, 'Not again. The gate\'s over there.');
    const n = Math.min(9, Math.floor(Math.max(0, t - 9) / 7)); if (n > this.dark) { this.dark = n; sfx('pop', 0.5); rumble(0.15, 0, 120); } this.far.forEach((q, i) => { q.userData.k += ((i < this.dark ? 0 : 1) - q.userData.k) * Math.min(1, dt * 1.5); q.material.opacity = 0.95 * q.userData.k; });
    const g = this.arch.position, b = G.loss.bed; if (t > 1 && (Math.hypot(p.x - g.x, p.z - g.z) < 1.7 || Math.hypot(p.x - b.x, p.z - b.z) > 30 || p.y < b.y - 6)) { this.mode = 'waking'; this.t = 0; G.player.frozen = true; G.ui.fadeTo(1, 0.8); sfx('gust'); }
  }
  wakeUp() { const G = this.G, k = G.keeper; this.sable = false; k.model.visible = false; if (k.flame) k.flame.g.visible = false; if (this.was) k.pos.copy(this.was); for (const id in this.dreamers) if (this.dreamers[id].lv === 'home') this.away(this.dreamers[id]); this.lend(); this.arch.visible = false; this.far.forEach((q) => q.visible = false); this.back(); G.ui.fadeTo(0, 0.8); this.mode = 'talk'; G.story.scene(AGAIN, () => { G.ui.showHud(false); this.hold(); this.ask(); }); }
  home() { const G = this.G, V = G.voyage, pl = G.player; this.tea.visible = false; this.lend(); G.camView = null; V.moorAt('home'); const h = V.helmPos(); pl.teleport(h.addScaledVector(V.moors.home.dir, -0.01).clone(), V.ship.rotation.y); pl.frozen = false; this.mode = null; G.loss.gloom = 0; this.to(1); this.setNight(); G.snapCamera(); G.ui.fadeTo(0, 1.4); G.ui.showHud(true); G.ui.banner('the night before', 'Lantern Rest', 'Nobody told them to come'); G.ui.objective('Find Juniper on the dock', 12); }

  // ----- the night before -----
  spots0() { const b = this.G.loss.bed, q = (x, z) => { const p = b.clone().add(new V3(x, 0, z)); p.y = groundAt(p.x, p.z, b.y + 3); return p; }; return { gate: q(3, 11), fire: q(-4.5, -1.5) }; }
  stage(f) { // where she can stand up and be seen: the side of the fire with the most room
    let best = -9, k = 0; const free = (x, z) => Math.min(4, ...colliders.filter((o) => o.top === undefined || o.top > f.y + 0.6).map((o) => Math.hypot(o.x - x, o.z - z) - o.r)); for (let a = 0; a < 6.28; a += 0.2) { const c = Math.cos(a), s = Math.sin(a), y = groundAt(f.x + c * 6.5, f.z + s * 6.5, f.y + 3), n = Math.min(free(f.x + c * 6.5, f.z + s * 6.5), free(f.x + c * 1.6 - s * 1.8, f.z + s * 1.6 + c * 1.8), free(f.x + c * 9, f.z + s * 9)) - Math.abs(y - f.y); if (n > best) { best = n; k = a; } } const p = new V3(f.x + Math.cos(k) * 6.5, 0, f.z + Math.sin(k) * 6.5); p.y = groundAt(p.x, p.z, f.y + 3); return { p, k };
  }
  box() { const s = new Sculpt(), g = new THREE.Group(); s.add(new THREE.BoxGeometry(0.95, 0.6, 0.95), 0x9a7448, [0, 0.31, 0]); for (const e of [-1, 1]) { s.add(new THREE.BoxGeometry(1.02, 0.09, 0.09), 0x6a4a2c, [0, 0.55, e * 0.47]); s.add(new THREE.BoxGeometry(1.02, 0.09, 0.09), 0x6a4a2c, [0, 0.08, e * 0.47]); } s.mesh(this.clay, g); g.userData.level = 'home'; this.G.scene.add(g); placeNew(g); return g; }
  stove(p) { const s = new Sculpt(), g = new THREE.Group(); s.add(new THREE.BoxGeometry(1.5, 0.14, 2.3), 0x8a6440, [0, 0.55, 0]); for (const x of [-0.85, 0.85]) for (const z of [-0.7, 0.7]) s.add(new THREE.TorusGeometry(0.42, 0.07, 8, 22), 0x5a3c26, [x, 0.44, z], [0, Math.PI / 2, 0]); s.add(lathe([[0.02, 0], [0.55, 0], [0.62, 0.12], [0.62, 1.05], [0.5, 1.2], [0.02, 1.24]], null, 26), 0x3a3a44, [0, 0.62, 0]); s.add(tube([[0, 1.8, 0], [0, 2.7, 0], [0.12, 3.2, 0]], [0.12, 0.12, 0.13], 10, 8), 0x2c2c34); s.add(egg(0.2, 0.16, 0.2, null, 14), 0x9a5a3a, [0.18, 1.98, 0.22]); s.mesh(this.clay, g); const d = new THREE.Mesh(new THREE.CircleGeometry(0.27, 18), new THREE.MeshBasicMaterial({ color: 0xffa040 })); d.position.set(0, 1.18, 0.63); g.add(d); const h = glowSprite(0xffa040, 7, 0.6); h.position.set(0, 1.3, 0.8); g.add(h); g.position.copy(p); g.userData.level = 'home'; this.G.scene.add(g); placeNew(g); colliders.push({ x: p.x, z: p.z, r: 1.1, top: p.y + 2 }); return g; }
  setNight() { // ten people close to, and the rest of ten islands behind them, each with a light
    const G = this.G; if (this.crowd) return; const sp = this.spots = this.spots0(), f = sp.fire; this.crowd = {}; const all = this.borrow(), st = this.stage(f); sp.crate = st.p; this.fire = this.stove(f); let i = 0;
    for (const id of ['agnes', 'bram', 'moss', 'nell', 'wren', 'hesper', 'tully', 'dot', 'marl', 'cobb', 'hob']) { const a = all[id]; if (!a) continue; const an = st.k + 0.75 + i * 0.48, r = 3.4 + (i % 3) * 0.9, q = new V3(f.x + Math.cos(an) * r, 0, f.z + Math.sin(an) * r); i++; q.y = groundAt(q.x, q.z, f.y + 3); this.person(a, q, f, 'home'); a.watch = true; this.crowd[id] = a; }
    this.people ||= this.many(); this.people.visible = true; const m = G.voyage.moors.home, j = m.shore.clone().addScaledVector(m.dir, -4); j.y = groundAt(j.x, j.z, m.shore.y + 3); this.person(this.june, j, m.c, 'home'); const o = j.clone().add(new V3(m.dir.z * 2, 0, -m.dir.x * 2)); o.y = groundAt(o.x, o.z, j.y + 3); this.orrin = true; this.person(this.orr, o, m.c, 'home'); this.june.watch = this.orr.watch = true;
  }
  many() { // hoods and candles, drawn in two goes
    const G = this.G, n = 46, b = this.G.loss.bed, g = new THREE.Group(), body = lathe([[0.02, 1.62], [0.2, 1.56], [0.25, 1.38], [0.17, 1.2], [0.34, 1.05], [0.4, 0.6], [0.5, 0]], null, 12), im = new THREE.InstancedMesh(body, patchLit(new THREE.MeshLambertMaterial({ color: 0xffffff })), n), fl = new THREE.InstancedMesh(new THREE.SphereGeometry(0.075, 8, 6).scale(1, 1.7, 1), new THREE.MeshBasicMaterial({ color: 0xffc860 }), n), m = new THREE.Matrix4(), q = new THREE.Quaternion(), e = new THREE.Euler(), s = new V3(), c = new THREE.Color(), C = [0x5a4a6a, 0x6a5040, 0x3f5a62, 0x70604a, 0x4a5a48, 0x7a4a44]; let k = 0;
    for (let i = 0; i < 400 && k < n; i++) { const a = i * 2.39996, r = 9 + (i * 0.618 % 1) * 9, x = b.x - 3 + Math.cos(a) * r, z = b.z + Math.sin(a) * r, y = groundAt(x, z, b.y + 3); if (Math.hypot(x - this.G.voyage.moors.home.shore.x, z - this.G.voyage.moors.home.shore.z) < 9 || y < b.y - 2.5 || y > b.y + 3 || colliders.some((o) => Math.hypot(o.x - x, o.z - z) < o.r + 0.7)) continue; const yaw = Math.atan2(this.spots.fire.x - x, this.spots.fire.z - z), h = 0.82 + (i * 0.37 % 1) * 0.3; q.setFromEuler(e.set(0, yaw, 0)); im.setMatrixAt(k, m.compose(v.set(x, y, z), q, s.set(h, h, h))); im.setColorAt(k, c.setHex(C[i % 6])); fl.setMatrixAt(k, m.compose(v.set(x + Math.sin(yaw) * 0.45, y + 1.02 * h, z + Math.cos(yaw) * 0.45), q, s.set(1, 1, 1))); if (k % 5 === 0) { const l = glowSprite(0xffb850, 3.4, 0.5); l.position.copy(v); g.add(l); } k++; }
    im.count = fl.count = k; im.castShadow = true; g.add(im, fl); g.userData.level = 'home'; g.traverse((o) => { o.userData.crisp = true; }); G.scene.add(g); placeNew(g); return g;
  }
  unset() { this.G.opening.day = null; if (!this.crowd) return; this.lend(); this.crowd = null; this.people.visible = false; this.fire.visible = false; if (this.crate) this.crate.visible = false; for (const k in this.G.lands.fair.a) if (this.G.lands.fair.a[k].lv === 'fair') this.G.lands.fair.a[k].model.visible = true; }

  unset2() { if (this.dressed) { this.lend(); this.dressed = false; } if (this.people) this.people.visible = false; for (const k in this.G.lands.fair.a) if (this.G.lands.fair.a[k].lv === 'fair') this.G.lands.fair.a[k].model.visible = true; }

  // ----- the hooks -----
  each(f) { if (this.phase && this.phase !== 'giant') { const p = this.part(); return p ? f(p) : undefined; } return undefined; }
  fireAt(p, r) { return !!this.each((q) => q.fireAt?.(p, r)); }
  waterAt(p, r) { return !!this.each((q) => q.waterAt?.(p, r)); }
  gust(pl, f) { this.each((q) => q.gust?.(pl, f)); }
  pound(p, r) { this.each((q) => q.pound?.(p, r)); }
  solidHit(p) { return !!this.each((q) => q.solidHit?.(p)); }
  targets(c, fire, water) { this.each((q) => q.targets?.(c, fire, water)); }
  terraHere(p) { return !!this.each((q) => q.terraHere?.(p)); }
  interact(p) { { const q = this.morn.talkTo(p); if (q) return q; }
    const G = this.G; if (!this.on || this.trip) return null; if (this.mode === 'dream') { const who = [['sable', G.keeper.pos]].concat(Object.keys(this.dreamers).filter((id) => this.dreamers[id].lv === 'home').map((id) => [id, this.dreamers[id].pos])).find(([, q]) => q.distanceTo(p) < 2.6); if (!who || !DREAM[who[0]]) return null; const l = DREAM[who[0]], k = 'd' + who[0]; return { html: '<span class="btn x">X</span> Talk', act: () => { this.said[k] = (this.said[k] ?? -1) + 1; G.ui.say(who[0] === 'sable' ? 'Sable' : this.who(who[0]).split(',')[0], [l[this.said[k] % l.length]]); } }; }
    if (this.phase) return this.phase === 'giant' ? null : this.part()?.interact?.(p) || null; if (!this.crowd || G.level !== 'home') return null;
    if (this.S.at === 1 && p.distanceTo(this.june.pos) < 3.4) return { html: '<span class="btn x">X</span> Talk to Juniper', act: () => this.dock() }; if (p.distanceTo(this.june.pos) < 2.8) return { html: '<span class="btn x">X</span> Talk to Juniper', act: () => G.cold.chat('I\'ve got it all worked out. I\'m going to stand on something, and then I\'m going to say it.') };
    for (const id in this.crowd) if (p.distanceTo(this.crowd[id].pos) < 2.5) return { html: `<span class="btn x">X</span> Talk to ${this.who(id).split(',')[0]}`, act: () => G.ui.say(this.who(id), NIGHT[id] || ['We came as soon as we heard.']) }; return null;
  }
  dock() { const G = this.G, j = this.june.pos, m = G.voyage.moors.home.dir, free = (p) => Math.min(5, ...colliders.filter((o) => o.top === undefined || o.top > p.y + 0.6).map((o) => Math.hypot(o.x - p.x, o.z - p.z) - o.r)), at = (s, k) => { const p = j.clone().add(new V3(m.z * s * k, 0, -m.x * s * k)); p.y = groundAt(p.x, p.z, j.y + 2); return p; }, s = free(at(1, 3.6)) - Math.abs(at(1, 3.6).y - j.y) > free(at(-1, 3.6)) - Math.abs(at(-1, 3.6).y - j.y) ? 1 : -1, me = at(s, 2); /* he stands along the shore from her, so nothing is behind the camera */ this.orr.pos.copy(at(-s, 1.6)).addScaledVector(m, -0.8); G.player.teleport(me, this.face(me, j)); this.june.yaw = this.face(j, me); this.mode = 'dock'; G.story.scene(DOCK, () => { this.mode = null; this.to(2); G.ui.objective('Take the helm, and sail into the sun', 14); G.ui.hint('Rest first, if you want to. Talk to people. Nobody\'s going anywhere.', 9); G.save(); }); }
  update(dt) {
    this.t += dt; const G = this.G; if (G.mode === 'title' || this.S.at >= 11 && this.phase !== 'morn') { if (this.S.at >= 11) this.morn.after(dt); return; } if (!this.on && this.phase !== 'morn') return; if (this.trip) { this.tripStep(dt); if (this.phase) this.part()?.wait?.(dt); return; }
    if (this.mode && this.mode !== 'dock' && this.mode !== 'um') { this.offerStep(dt); if (this.lark.model.visible) this.lark.update(dt, G); return; }
    if (this.phase) { G.loss.gloom = this.phase === 'giant' ? 0 : this.part().gloom ?? 0; if (this.phase !== 'giant') this.part().update(dt); if (this.orr.model.visible) this.orr.update(dt, G); return; }
    if (this.S.at >= 8 && G.level === 'home' && !G.cut) { this.begin(this.S.at); return; }
    if (this.S.at >= 1 && G.level === 'home') { this.setNight(); this.set(); G.loss.gloom = 0.74; G.opening.day = 0.4; const p = G.player.pos; for (const id in this.crowd) this.crowd[id].update(dt, G); if (!this.june.model.visible) this.june.model.visible = true; this.june.update(dt, G); this.orr.update(dt, G); if (p.distanceTo(this.spots.fire) < 9 && !this.said.n) { this.said.n = 1; G.ui.call('Ember', 'Look at all of them! It isn\'t very bright. It\'s really, really nice.', 5); } if (Math.random() < dt * 6) { v.copy(this.spots.fire).y += 3.3; spawn(v, { x: 0.2, y: 1.4, z: 0 }, { color: 0x8a8898, life: 1.6, size: 0.5 }); } } else if (this.crowd && G.level !== 'home') { G.loss.gloom = 0; G.opening.day = null; }
  }
  restore() {}
}
