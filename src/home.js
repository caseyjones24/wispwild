// Lantern Rest grows: lost villagers to rescue (each opens something at home), a garden, Wren's stall, Moss's trial board,
// and critters to befriend. Every rescue and every critter uses a rule the player already knows.
import { FRIENDS } from './beasts.js';
import * as THREE from 'three';
import { P, colliders, placeProp } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx, bell } from './audio.js';
import { placeNew } from './levels.js';
import { Keeper, Lantern, beacon } from './entities.js';

const v3 = new THREE.Vector3();

// ---------- villagers ----------
const VILLAGERS = { // the home isles' people. Where they are until their isle wakes, and what they let go of, is in kin.js
  bram: { name: 'Bram, the gardener', home: ['home', -11, 1.5],
    found: ['I haven\'t turned around in three years. It\'s a nice island, isn\'t it? Somebody could\'ve told me.', 'It was Juniper who got that light going again, when it was nearly out. She had a burning coal in a lantern, and she was going from island to island with it. She came from Highwick, up north.', 'If you find her, would you tell her I\'m sorry I didn\'t look?', 'I used to have a garden. Do you think Sable would let me plant one at Lantern Rest?'] },
  wren: { name: 'Wren, the trader', home: ['home', 12.5, -1.5],
    found: ['Did you see that? Three years I\'ve been pulling on that thing! I definitely loosened it.', 'I ran the ferry here. When the water stopped, I put wheels on it. It doesn\'t work, but I\'ve still got the tickets.', 'A girl named Juniper asked me for a ride across. I told her to come back when there was a lake. So she walked. It\'s a long way around, and I sat there and watched her go.', 'Is there room at Lantern Rest for a stall? I\'ve got a lot of spoons.'] },
  nell: { name: 'Nell, the bell-ringer', home: ['home', 4, -12.5],
    found: ['Did you hear that? Of course you did. They heard that on Mistmere! I bet it broke a window!', 'Forty years I\'ve rung the bells here. Weddings, mostly. I didn\'t know how much I missed it.', 'And somebody answered. Did you catch that? From the hills, out west. You never get an answer if you don\'t make a noise.', 'Is there any room at Lantern Rest? I\'ll bring some bells with me. Small ones.'] },
  moss: { name: 'Moss, the record keeper', home: ['home', -4.5, 7.5],
    found: ['Eighty-nine and eleven is a hundred. I\'ve written it down, and I\'ve signed it.', 'Not that page. That page is crossed out.', 'A girl came past my camp one night with an empty lantern. She asked if I had a light to spare. I said I had eleven, and I couldn\'t break up the set.', 'She said that was all right. She even counted them for me. Then she went off down the south road, in the dark.', 'I\'m going to put up a board at Lantern Rest and keep score of things. I\'d like to be useful. And I think I\'ll hang on to the jar.'] },
};
// ---------- critters ----------
const CRITTERS = {
  pup: { name: 'Emberpup', isle: 'main', at: ['main', 14, -40], col: 0xff9a5a, ear: 0xffd08a, need: 'fire', perk: 'digs up a few motes for you whenever you come home',
    wild: 'A tiny puppy, shivering with cold.', tip: 'It\'s freezing. Try warming it up with some fire.' },
  puff: { name: 'Mudpuff', isle: 'mist', at: ['mist', -30, -4], col: 0x8a6a4a, ear: 0x6aa8ff, need: 'water', perk: 'keeps the garden wet twice as long',
    wild: 'A dried-out little puff of mud, too stiff to move.', tip: 'It\'s dried out completely. It needs some water.' },
  hop: { name: 'Thistlehop', isle: 'gale', at: ['gale', 24, -20], col: 0xbfe8ff, ear: 0xffffff, need: 'wind', perk: 'your gust-hop throws you higher',
    wild: 'A fluffy seed with feet. It looks like it wants to fly.', tip: 'It\'s waiting for a breeze. Try giving it one.' },
  moth: { name: 'Glowmoth', isle: 'dusk', at: ['dusk', -33, 10], col: 0xfff0a8, ear: 0xffc8e6, need: 'light', perk: 'the dark of Duskmoor wears you down more slowly',
    wild: 'A moth that glows faintly. It only settles near a lit lantern.', tip: 'It\'ll only come to you when you\'re standing in lantern light.' },
  skit: { name: 'Skitter', isle: 'hush', at: ['hush', 16, -12], col: 0x9a8aff, ear: 0xffd27a, need: 'catch', perk: 'motes fly to you from further away',
    wild: 'A quick little thing. It runs if you walk up to it.', tip: 'It\'s too quick to walk up to. Try dodging into it.' },
};
const SHOP = [
  { id: 'compass', name: 'Trial lanterns', desc: 'a beam of light over every trial you have not solved', cost: 35 },
  { id: 'bell', name: 'Sparkling bell', desc: 'lost sparklings show a faint pink beam', cost: 45 },
  { id: 'boots', name: 'Wind-sole boots', desc: 'run a little faster', cost: 60 },
];
export const TRIAL_NAMES = { 'main-torch': 'Emberfall torches', 'main-plates': 'Emberfall plates', 'main-run': 'Emberfall hill run', 'mist-wheel': 'Mistmere pinwheels', 'mist-nest': 'Mistmere gloom nest', 'mist-basin': 'Mistmere basins',
  'gale-run': 'Galecrest sky run', 'gale-plates': 'Galecrest plates', 'dusk-torch': 'Duskmoor torches', 'dusk-nest': 'Duskmoor gloom nest', 'hush-mix': 'Hushpeak fire, water and wind', 'hush-run': 'Hushpeak ring run',
  'main-tower': 'Emberfall watchtower', 'mist-grove': 'Mistmere thirsty grove', 'gale-boulders': 'Galecrest boulders', 'dusk-bowls': 'Duskmoor fire bowls',
  'main-lantern': 'Emberfall Great Ember Tree', 'mist-fish': 'Mistmere fishing', 'gale-harp': 'Galecrest wind harp', 'dusk-stars': 'Duskmoor star stones', 'cinder-ridge': 'Cinderglass ridge', 'rime-spire': 'Rimehollow ice spire', 'clock-bell': 'Clockroot tower bell', 'tide-stack': 'Tidewell sea stack', 'cspout-chimney': 'Spoutfield chimney', 'craft-isle': 'Pumice Drift islet', 'chollow-spire': 'Cinder Hollow spire' };

class Critter {
  constructor(id, def, scene) {
    this.id = id; this.def = def; this.state = 'wild'; this.ready = def.need === 'light' || def.need === 'catch'; this.t = Math.random() * 9; this.pos = P(...def.at); this.spot = this.pos.clone(); this.dir = Math.random() * 6;
    const g = new THREE.Group(); this.look = FRIENDS[id](); this.look.obj.scale.setScalar(1.55); g.add(this.look.obj);
    this.glow = glowSprite(def.col, 1.8, id === 'moth' ? 0.4 : 0.16); this.glow.position.y = 0.5; g.add(this.glow);
    g.position.copy(this.pos); scene.add(g); this.obj = g;
  }
  touch(kind, G) { if (this.state === 'wild' && !this.ready && kind === this.def.need) { this.ready = true; sfx('wisp'); burst(this.pos.clone().setY(this.pos.y + 0.6), { n: 30, color: this.def.col, speed: 4, life: 0.8, size: 0.4 }); G.hintOnce('critter-' + this.id, `The ${this.def.name} perks up. Go and say hello.`, 6); } }
  update(dt, G) {
    this.t += dt; const pl = G.player, p = this.pos, d = Math.hypot(pl.pos.x - p.x, pl.pos.z - p.z); let hop = 0;
    if (this.state === 'wild') {
      if (this.def.need === 'light') { const lit = G.inLight(p.x, p.z) || G.inLight(pl.pos.x, pl.pos.z); this.ready = lit; this.obj.visible = lit || d > 12 || Math.sin(this.t * 3) > 0; p.y = this.spot.y + 1 + Math.sin(this.t * 4) * 0.3; }
      else if (this.def.need === 'catch') {
        if (d < 6 && pl.dodgeT <= 0) { const a = Math.atan2(p.x - pl.pos.x, p.z - pl.pos.z); this.dir = a; } else this.dir += (Math.random() - 0.5) * dt * 2;
        const sp = d < 6 ? 7.5 : 1.2, nx = p.x + Math.sin(this.dir) * sp * dt, nz = p.z + Math.cos(this.dir) * sp * dt;
        if (Math.hypot(nx - this.spot.x, nz - this.spot.z) < 11) { p.x = nx; p.z = nz; } else this.dir += 2;
        p.y = P(this.def.at[0], p.x - P(this.def.at[0], 0, 0).x, p.z - P(this.def.at[0], 0, 0).z).y; hop = Math.abs(Math.sin(this.t * 14)) * 0.3;
        if (pl.dodgeT > 0 && d < 1.8) { this.state = 'caught'; this.ready = true; G.home.befriend(this); return; }
      } else { const shiver = this.ready ? 0 : Math.sin(this.t * 40) * 0.04; this.obj.rotation.z = shiver; }
    } else {
      // at home: potter around near its spot
      this.dir += (Math.random() - 0.5) * dt * 2; const nx = p.x + Math.sin(this.dir) * dt * 1.4, nz = p.z + Math.cos(this.dir) * dt * 1.4;
      if (Math.hypot(nx - this.spot.x, nz - this.spot.z) < 3) { p.x = nx; p.z = nz; hop = Math.abs(Math.sin(this.t * 8)) * 0.2; } else this.dir += 2;
      if (this.id === 'moth') p.y = this.spot.y + 1.2 + Math.sin(this.t * 3) * 0.3;
    }
    this.look.tick(this.t, hop > 0); this.obj.position.set(p.x, p.y + hop, p.z); this.obj.rotation.y = d < 6 && this.state !== 'caught' && this.def.need !== 'catch' ? Math.atan2(pl.pos.x - p.x, pl.pos.z - p.z) : this.dir;
    if (this.ready && this.state === 'wild' && Math.random() < dt * 3) spawn(v3.set(p.x, p.y + 1.1, p.z), { x: 0, y: 1, z: 0 }, { color: 0xffe08a, life: 0.6, size: 0.2 });
  }
}

class Plot {
  constructor(i, pos, scene) {
    this.i = i; this.pos = pos.clone(); this.g = -1; this.wet = 0; // g: -1 empty, 0..1 growing, 1 ripe
    const soil = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.3, 2.2), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a3e2a }))); soil.position.copy(pos).y += 0.1; soil.receiveShadow = true; scene.add(soil); this.soil = soil;
    this.plant = new THREE.Group(); this.plant.position.copy(pos).y += 0.25; scene.add(this.plant);
    const stem = new THREE.MeshLambertMaterial({ color: 0x6ac24a }); for (let k = 0; k < 3; k++) { const m = new THREE.Mesh(new THREE.ConeGeometry(0.18, 1, 5), stem); m.position.set((k - 1) * 0.6, 0.5, (k % 2) * 0.4 - 0.2); this.plant.add(m); }
    this.fruit = []; for (let k = 0; k < 3; k++) { const f = new THREE.Mesh(new THREE.SphereGeometry(0.2, 8, 6), new THREE.MeshBasicMaterial({ color: 0xffd27a })); f.position.set((k - 1) * 0.6, 1.05, (k % 2) * 0.4 - 0.2); f.add(glowSprite(0xffd27a, 1.2, 0.5)); this.plant.add(f); this.fruit.push(f); }
  }
  update(dt, G) {
    if (this.g >= 0 && this.g < 1 && this.wet > 0) { this.g = Math.min(1, this.g + dt / 45); if (this.g >= 1) { sfx('twinkle', 0.8); burst(this.pos.clone().setY(this.pos.y + 1), { n: 20, color: 0xffd27a, speed: 3, life: 0.8, size: 0.35 }); } }
    this.wet = Math.max(0, this.wet - dt); this.soil.material.color.setHex(this.wet > 0 ? 0x3a2618 : 0x5a3e2a);
    this.plant.visible = this.g >= 0; const s = 0.25 + 0.75 * Math.max(0, this.g); this.plant.scale.set(s, s, s); for (const f of this.fruit) f.visible = this.g >= 1;
    if (this.wet > 0 && this.g >= 0 && this.g < 1 && Math.random() < dt * 2) spawn(v3.set(this.pos.x + (Math.random() - 0.5) * 2, this.pos.y + 0.4, this.pos.z + (Math.random() - 0.5) * 2), { x: 0, y: 0.6, z: 0 }, { color: 0x9be87a, life: 0.8, size: 0.2 });
  }
}

export class Home {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; this.v = {}; this.critters = {}; this.plots = []; this.giftT = 0;
    // the villagers where they are lost
    for (const id in VILLAGERS) this.v[id] = { id, d: VILLAGERS[id], atHome: false };
    { const pos = P('dusk', -20, -30), l = new Lantern(90, P('dusk', -20, -30).add(new THREE.Vector3(2.2, 0, 1.4)), s); l.isle = 'dusk'; l.eternal = true; G.fires.push(l); G.allLamps.push(l); G.lanterns.push(l); this.jar = { pos, dead: false, n: 11 }; this.camp = l; } // Moss's camp on the moor: his lamp post, and the lights in his jar (glim.js, kin.js)
    for (const id in CRITTERS) this.critters[id] = new Critter(id, CRITTERS[id], s);
    this.board = null; this.stall = null;
  }
  restore() {
    const st = this.G.state; st.villagers = st.villagers || {}; st.critters = st.critters || {}; st.garden = st.garden || [];
    for (const id in this.v) if (st.villagers[id]) this.moveHome(id, true);
    for (const id in this.critters) if (st.critters[id]) this.critterHome(this.critters[id]);
    this.apply();
  }
  apply() { const G = this.G, st = G.state, c = st.critters || {}; G.runMul = st.up.boots ? 1.12 : 1; G.hopV = c.hop ? 13.5 : 10.5; G.darkRate = c.moth ? 0.55 : 1; G.magnet = (G.magnet ?? 4.6) + (c.skit ? 3 : 0); this.beams(); }
  // villagers
  moveHome(id, quiet, from) {
    const v = this.v[id], G = this.G; if (v.atHome) return;
    v.home = new Keeper('v-' + id, P(...v.d.home, 0), G.scene); v.atHome = true;
    if (id === 'bram') { const base = [[-15.5, 0.5], [-15, 3.8], [-12.6, -2.8]]; base.forEach(([x, z], i) => { const p = new Plot(i, P('home', x, z), G.scene); const sv = G.state.garden[i]; if (sv) { p.g = sv.g; p.wet = sv.wet || 0; } this.plots.push(p); }); }
    if (id === 'wren') { placeProp(G.scene, G.assets.crate_A_big, 'home', 13.8, -3.6, 4.6, 0.3, 0.9); placeProp(G.scene, G.assets.barrel, 'home', 11, -4, 4.6, 0, 0.7); placeProp(G.scene, G.assets.sack, 'home', 14.2, -0.5, 4.6, 1); }
    if (id === 'moss') { const post = new THREE.Group(), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a5f3c })); for (const sx of [-0.9, 0.9]) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.12, 2.4, 6), wood); m.position.set(sx, 1.2, 0); post.add(m); } const bd = new THREE.Mesh(new THREE.BoxGeometry(2.2, 1.3, 0.12), patchLit(new THREE.MeshLambertMaterial({ color: 0xc9a77a }))); bd.position.y = 1.8; bd.castShadow = true; post.add(bd); post.position.copy(P('home', -6.5, 9)); post.rotation.y = 0.5; G.scene.add(post); }
    if (id === 'nell') this.hangChimes();
    if (!quiet) { G.state.villagers[id] = 1; G.ui.banner('moving to Lantern Rest', v.d.name.split(',')[0], v.d.name.split(', ')[1]); burst(from.clone().setY(from.y + 1), { n: 50, color: 0xffd98a, speed: 6, life: 1, size: 0.5 }); G.save(); }
  }
  hangChimes() { // Nell's frame of bells: a gust rings them, up the scale and then down
    const G = this.G, g = new THREE.Group(), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5636 })), brass = patchLit(new THREE.MeshLambertMaterial({ color: 0xd0a040, side: THREE.DoubleSide })); g.position.copy(P('home', 7.6, -12.4)); g.rotation.y = -0.5;
    for (const x of [-2.1, 2.1]) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.15, 3.2, 8), wood); m.position.set(x, 1.6, 0); m.castShadow = true; g.add(m); colliders.push({ x: g.position.x + Math.cos(-0.5) * x, z: g.position.z + Math.sin(0.5) * x, r: 0.3, top: g.position.y + 3 }); } const bar = new THREE.Mesh(new THREE.BoxGeometry(4.9, 0.2, 0.24), wood); bar.position.y = 3.1; bar.castShadow = true; g.add(bar);
    this.chimes = [0, 1, 2, 3, 4].map((i) => { const o = new THREE.Group(), k = 0.62 - i * 0.075, m = new THREE.Mesh(new THREE.LatheGeometry([[0.05, 0.62], [0.24, 0.6], [0.34, 0.45], [0.4, 0.1], [0.5, -0.25], [0.72, -0.55], [0.76, -0.68], [0.66, -0.66], [0.5, -0.35]].map(([x, y]) => new THREE.Vector2(x * k, y * k)), 18), brass); o.position.set(-1.5 + i * 0.75, 3, 0); m.position.y = -0.95; m.castShadow = true; o.add(m); const r = new THREE.Mesh(new THREE.CylinderGeometry(0.025, 0.025, 0.7, 5), wood); r.position.y = -0.35; o.add(r); g.add(o); return { o, i, k: 0, wait: 0 }; });
    this.rack = g; G.scene.add(g); placeNew(g);
  }
  ring(pl) { const g = this.rack; if (!g || Math.hypot(g.position.x - pl.pos.x, g.position.z - pl.pos.z) > 9) return; this.up = !this.up; for (const c of this.chimes) c.wait = 0.05 + (this.up ? c.i : 4 - c.i) * 0.13; }
  // critters
  befriend(c) {
    const G = this.G; G.state.critters[c.id] = 1; sfx('spark'); sfx('wisp'); burst(c.pos.clone().setY(c.pos.y + 0.6), { n: 50, color: c.def.col, speed: 6, life: 1, size: 0.45 });
    G.ui.banner('a new friend', c.def.name, `It ${c.def.perk}`); G.ui.hint(`The ${c.def.name} heads off to Lantern Rest.`, 5); this.critterHome(c); G.applyUpgrades(); G.save();
  }
  critterHome(c) { const k = Object.keys(CRITTERS).indexOf(c.id), a = k / 5 * 6.283 + 0.4; c.state = 'home'; c.spot = P('home', Math.cos(a) * 8, 3 + Math.sin(a) * 6); c.pos.copy(c.spot); c.obj.visible = true; }
  // spells
  fireAt(pos, r) {
    let hit = false;
    for (const c of Object.values(this.critters)) if (c.state === 'wild' && Math.hypot(c.pos.x - pos.x, c.pos.z - pos.z) < r + 1.6 && Math.abs(c.pos.y - pos.y) < 3) { c.touch('fire', this.G); hit = true; }
    for (const p of this.plots) if (p.g >= 0 && p.g < 1 && Math.hypot(p.pos.x - pos.x, p.pos.z - pos.z) < r + 1.4 && Math.abs(p.pos.y - pos.y) < 3) { p.g = -1; hit = true; sfx('burn'); burst(p.pos.clone().setY(p.pos.y + 0.5), { n: 20, color: 0xff7a2a, speed: 3, life: 0.6, size: 0.4 }); this.G.hintOnce('plot-burn', 'Oops! Fire and seedlings don\'t mix.', 5); }
    return hit;
  }
  waterAt(pos, r) {
    let hit = false; const near = (q, rr) => Math.hypot(q.x - pos.x, q.z - pos.z) < rr && Math.abs(q.y - pos.y) < 4;
    for (const p of this.plots) if (near(p.pos, r + 1.4)) { p.wet = this.G.state.critters.puff ? 90 : 45; hit = true; }
    for (const c of Object.values(this.critters)) if (c.state === 'wild' && near(c.pos, r + 1)) { c.touch('water', this.G); hit = true; }
    return hit;
  }
  // auto-aim: a shivering pup wants fire, a dried puff wants water
  targets(consider, wantFire, wantWater) { for (const c of Object.values(this.critters)) if (c.state === 'wild' && !c.ready && ((wantFire && c.def.need === 'fire') || (wantWater && c.def.need === 'water'))) consider(c.pos.clone().setY(c.pos.y + 0.5), 0);  if (wantWater) for (const p of this.plots) if (p.g >= 0 && p.g < 1 && p.wet < 5) consider(p.pos.clone().setY(p.pos.y + 0.3), 0.3); }
  gust(pl, f) { this.ring(pl); for (const c of Object.values(this.critters)) { if (c.state !== 'wild') continue; const dx = c.pos.x - pl.pos.x, dz = c.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 11 && Math.abs(c.pos.y - pl.pos.y) < 5 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.35)) c.touch('wind', this.G); } }
  // what X does nearby
  interact(pl) {
    const G = this.G, st = G.state, near = (q, r = 3.4) => Math.hypot(q.x - pl.x, q.z - pl.z) < r && Math.abs(q.y - pl.y) < 3;
    for (const p of this.plots) if (near(p.pos, 2.2)) {
      if (p.g < 0) return { html: `<span class="btn x">X</span> Plant a glowseed`, act: () => { p.g = 0; sfx('pop'); G.hintOnce('plant', 'Planted. It grows only while the soil is wet: water it with Tide.', 6); this.saveGarden(); } };
      if (p.g >= 1) return { html: `<span class="btn x">X</span> Harvest`, act: () => { p.g = -1; G.addMotes(8); burst(p.pos.clone().setY(p.pos.y + 1), { n: 30, color: 0xffd27a, speed: 5, life: 0.8, size: 0.4 }); this.saveGarden(); } };
    }
    for (const id in this.v) { const v = this.v[id];
      if (v.atHome && near(v.home.pos, 2.8)) { if (id === 'wren') return { html: `<span class="btn x">X</span> Trade with Wren`, act: () => this.openShop() }; if (id === 'moss') return { html: `<span class="btn x">X</span> Read Moss's trial board`, act: () => this.openBoard() }; if (id === 'nell') return { html: `<span class="btn x">X</span> Talk to Nell`, act: () => G.ui.say(v.d.name, ['Try using a gust of wind on my bells. Go on, make as much noise as you like!', 'Sable says it\'s a bit much before breakfast. I think before breakfast is the best time.']) }; if (id === 'bram') return { html: `<span class="btn x">X</span> Talk to Bram`, act: () => G.ui.say(v.d.name, ['Plant a seed in the soil, then water it with your Tide wisp. It\'ll only grow while the soil\'s wet, so keep an eye on it.', 'When the fruit starts to glow, it\'s ready to pick, and you\'ll get a handful of motes for it. Just please keep your fire away from my seedlings!']) }; }
    }
    for (const c of Object.values(this.critters)) if (c.state === 'wild' && near(c.pos, 3)) return c.ready ? { html: `<span class="btn x">X</span> Make friends with the ${c.def.name}`, act: () => this.befriend(c) } : (G.ui.prompt(null), G.hintOnce('cwild-' + c.id, `${c.def.wild} ${c.def.tip}`, 7), null);
    return null;
  }
  saveGarden() { this.G.state.garden = this.plots.map((p) => ({ g: +p.g.toFixed(3), wet: Math.round(p.wet) })); this.G.save(); }
  openShop() {
    const G = this.G, s = G.state;
    G.ui.openPause(SHOP.map((u) => ({
      label: () => s.up[u.id] ? `${u.name} &nbsp;&middot;&nbsp; yours` : `${u.name}: ${u.desc} &nbsp;&middot;&nbsp; ${u.cost} motes`,
      act: () => { if (s.up[u.id]) return; if (s.motes < u.cost) { sfx('clang'); G.ui.hint(`You need ${u.cost - s.motes} more motes for that.`, 4); return; } s.motes -= u.cost; s.up[u.id] = 1; G.ui.motes(s.motes); sfx('buy'); G.applyUpgrades(); G.save(); },
    })).concat([{ label: () => `Leave &nbsp;&middot;&nbsp; you have ${s.motes} motes`, act: () => G.ui.closePause() }]), "Wren's stall", false);
  }
  openBoard() {
    const G = this.G, s = G.state, Q = G.quests;
    const rows = Object.keys(TRIAL_NAMES).filter((id) => /^(rime|clock|tide)-/.test(id) ? s.wonders?.[id.split('-')[0]] : !/^c(inder|spout|raft|hollow)-/.test(id) || s.wonders?.cinder).map((id) => ({ label: () => `${TRIAL_NAMES[id]} &nbsp;&middot;&nbsp; ${s.solved[id] ? (s.blossoms[id] ? 'done' : 'solved, blossom waiting') : 'not yet'}${s.runBest[id] ? ` &nbsp;&middot;&nbsp; best ${s.runBest[id]} s` : ''}`, act: () => {} }));
    rows.push({ label: () => `Friends: ${Object.values(CRITTERS).map((c) => s.critters[Object.keys(CRITTERS).find((k) => CRITTERS[k] === c)] ? c.name : '?').join(' &nbsp;&middot;&nbsp; ')}`, act: () => {} });
    rows.push({ label: () => 'Leave', act: () => G.ui.closePause() }); G.ui.openPause(rows, `Moss's board · ${Q.count()} of ${Q.all.length} blossoms`, false); G.ui.pause.sel = rows.length - 1; G.ui.drawPause();
  }
  // shop items that show the way
  beams() {
    const G = this.G, st = G.state;
    if (st.up.compass && !this.trialBeams) { this.trialBeams = []; for (const id in G.quests.blossoms) { const b = beacon(0xffd27a); b.material.opacity = 0.14; b.position.copy(G.quests.blossoms[id].pos); b.userData.id = id; G.scene.add(b); this.trialBeams.push(b); } }
    if (st.up.bell && !this.sparkBeams) { this.sparkBeams = G.sparks.map((sp) => { const b = beacon(0xff9ec4); b.material.opacity = 0.1; b.position.copy(sp.pos); G.scene.add(b); return b; }); }
  }
  update(dt) {
    const G = this.G, st = G.state, pl = G.player.pos;
    if (!this.camp.lit) this.camp.light(G, true);
    for (const v of Object.values(this.v)) if (v.home) v.home.update(dt, G);
    if (this.chimes) for (const c of this.chimes) { c.k = Math.max(0, c.k - dt * 0.6); c.o.rotation.x = Math.sin(G.time * 9 + c.i) * 0.55 * c.k + Math.sin(G.time * 1.1 + c.i) * 0.03; if (c.wait > 0 && (c.wait -= dt) <= 0) { c.k = 1; bell([0, 4, 7, 12, 16][c.i] + (this.up ? 0 : -5), 0.8); burst(c.o.getWorldPosition(new THREE.Vector3()).setY(c.o.parent.position.y + 1.9), { n: 8, color: 0xffe6a8, speed: 2.5, life: 0.6, size: 0.3 }); } }
    for (const c of Object.values(this.critters)) c.update(dt, G);
    for (const p of this.plots) p.update(dt, G);
    if (this.plots.length && (this.saveT = (this.saveT || 0) + dt) > 10) { this.saveT = 0; this.saveGarden(); }
    if (this.trialBeams) for (const b of this.trialBeams) b.visible = !st.solved[b.userData.id];
    if (this.sparkBeams) this.sparkBeams.forEach((b, i) => { b.visible = !G.sparks[i].taken; });
    // Emberpup's gift: a few motes each time you come home after a while away
    this.giftT -= dt; if (st.critters.pup && G.region === 'home' && this.wasAway && this.giftT <= 0) { this.giftT = 90; const c = this.critters.pup; for (let i = 0; i < 4; i++) G.motes.add(v3.set(c.pos.x + (Math.random() - 0.5) * 2, c.pos.y + 1, c.pos.z + (Math.random() - 0.5) * 2), false); G.ui.hint('Emberpup dug something up for you.', 4); }
    this.wasAway = G.region !== 'home';
  }
  journal() { const st = this.G.state; return `Villagers ${Object.keys(st.villagers || {}).length}/4 &nbsp;&middot;&nbsp; Friends ${Object.keys(st.critters || {}).length}/5`; }
}
