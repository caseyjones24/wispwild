// Folk of the other worlds: one person on each, by the ship's landing, with a small favour that uses that world's rule.
// Each favour pays a sun shard (G.missions.extra), so the people are part of the road to the sun.
//   Ferro, Cinderglass: her glass kiln. Fire makes the glass glow; water while it glows sets it. Too slow and it cools.
//   Brannoch, Rimehollow: his door is frozen shut under three slabs of ice. Fire melts them.
//   Pell, Clockroot: her music box only plays while its spring is wound. Three gusts on the crank, quickly.
//   Marrow, Tidewell: three bottles wash up on the sandbars at low tide. Grab them before the sea takes them back.
// And anywhere awake, now and then: a mote moth. It flits off; any spell or a touch bursts it into motes.
// State key `folk` ({ talked: { ferro: 1 }, bottles: [0/1 x3] }).
import * as THREE from 'three';
import { P, groundAt, colliders, TBARS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Keeper } from './entities.js';
import { villagerModel } from './home.js';

const v3 = new THREE.Vector3();
const FOLK = {
  ferro: { world: 'cinder', name: 'Ferro, the glassblower', tint: 0xc86a3a, side: 1, quest: 'Help Ferro set her glass',
    hello: ['Mind the lava, stranger. I am Ferro. I make glass out here, when my kiln will let me.', 'It has gone cold. Glass wants fire to soften it and water to set it, and the water has to come while it still glows.', 'Do that for me and I will give you the best thing I ever pulled out of it.'],
    thanks: ['Look at that. Clear as morning. Here, this was in the bottom of the kiln when I first lit it. It is warmer than glass has any right to be.'] },
  brannoch: { world: 'rime', name: 'Brannoch, the trapper', tint: 0x6a8aa8, side: -1, quest: 'Thaw Brannoch\'s door',
    hello: ['Frozen out of my own hut. Three slabs of ice over the door, and my fire on the wrong side of it.', 'You have the look of someone who carries a spark. Would you?'],
    thanks: ['Ahh. Warm. Take this, I found it on the ice the night the cold came. It never went dark, not once.'] },
  pell: { world: 'clock', name: 'Pell, the tinker', tint: 0x9a7a3a, side: 1, quest: 'Wind Pell\'s music box',
    hello: ['Shh. Listen. Nothing. My music box has not played since the gears went quiet.', 'It needs its spring wound, and the crank only turns in a good wind. A few gusts, quickly, before the spring slips.'],
    thanks: ['There it is! That tune is older than this whole wood. The box was holding this for me. Hold it for me instead.'] },
  marrow: { world: 'tide', name: 'Marrow, the beachcomber', tint: 0x4a8a8a, side: -1, quest: 'Find Marrow\'s three bottles',
    hello: ['Every low tide the sandbars come up with something. This week it is my letters, three bottles of them, that the sea stole off my porch.', 'They only show at low tide, mind. When the water comes back it takes them again.'],
    thanks: ['All three! The sea gave you something for your trouble too, by the look of it. Here.'] },
};

class Moth { // a fat little moth full of motes
  constructor(G, at) {
    this.G = G; this.pos = at.clone(); this.t = 0; this.life = 25; this.dir = Math.random() * 6.28; this.dead = false; this.level = G.level;
    const g = new THREE.Group(), body = new THREE.Mesh(new THREE.SphereGeometry(0.28, 10, 8), new THREE.MeshBasicMaterial({ color: 0xffd25a })); body.scale.set(0.8, 0.8, 1.3); g.add(body);
    this.wings = [-1, 1].map((s) => { const w = new THREE.Mesh(new THREE.CircleGeometry(0.42, 10), new THREE.MeshBasicMaterial({ color: 0xfff0c0, transparent: true, opacity: 0.8, side: THREE.DoubleSide })); w.position.x = s * 0.35; g.add(w); return w; });
    g.add(glowSprite(0xffd25a, 2.4, 0.5)); g.userData.global = true; G.scene.add(g); this.o = g;
  }
  update(dt) {
    const G = this.G, pl = G.player.pos; this.t += dt; this.life -= dt; const d = Math.hypot(pl.x - this.pos.x, pl.z - this.pos.z);
    if (d < 7) this.dir = Math.atan2(this.pos.z - pl.z, this.pos.x - pl.x) + Math.sin(this.t * 3) * 0.8; else this.dir += (Math.random() - 0.5) * dt * 4;
    const sp = d < 7 ? 6.2 : 2.5; this.pos.x += Math.cos(this.dir) * sp * dt; this.pos.z += Math.sin(this.dir) * sp * dt;
    const gy = groundAt(this.pos.x, this.pos.z, this.pos.y + 4); this.pos.y += ((gy === -Infinity ? this.pos.y : gy + 1.6 + Math.sin(this.t * 2.5) * 0.6) - this.pos.y) * Math.min(1, dt * 3);
    this.o.position.copy(this.pos); this.o.rotation.y = -this.dir + Math.PI / 2; this.wings.forEach((w, j) => { w.rotation.y = (j ? 1 : -1) * (0.3 + Math.abs(Math.sin(this.t * 18)) * 1.1); });
    if (Math.random() < dt * 10) spawn(this.pos, { x: 0, y: -0.3, z: 0 }, { color: 0xffd25a, life: 0.6, size: 0.25 });
    if (Math.hypot(pl.x - this.pos.x, pl.y + 1 - this.pos.y, pl.z - this.pos.z) < 1.2) this.pop();
    if (this.life <= 0 || G.level !== this.level) { this.dead = true; burst(this.pos, { n: 10, color: 0xfff0c0, speed: 2, life: 0.5, size: 0.3 }); this.G.scene.remove(this.o); }
  }
  pop() { if (this.dead) return; const G = this.G; this.dead = true; G.scene.remove(this.o); sfx('pop'); sfx('spark'); burst(this.pos, { n: 50, color: 0xffd25a, speed: 6, life: 0.8, size: 0.45 }); G.addMotes(20); G.ui.hint('A mote moth! &nbsp;+20 motes', 3); rumble(0.3, 0.3, 120); }
}

export class Folk {
  constructor(G) {
    this.G = G; const st = G.state; st.folk = st.folk || {}; const F = st.folk; F.talked = F.talked || {}; F.bottles = F.bottles || [0, 0, 0];
    const s = G.scene, stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a7a6a, flatShading: true })), wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }));
    const lv = (o, l) => { o.userData.level = l; s.add(o); return o; };
    this.people = {};
    for (const [id, d] of Object.entries(FOLK)) { // by the landing, a few steps to the side
      const m = G.voyage.moors[d.world], side = new THREE.Vector3(-m.dir.z, 0, m.dir.x).multiplyScalar(d.side), pos = m.shore.clone().addScaledVector(m.dir, -5).addScaledVector(side, 7); pos.y = groundAt(pos.x, pos.z, pos.y + 6);
      const k = new Keeper(villagerModel(G, d.tint), pos, s); k.model.userData.level = d.world; const prop = pos.clone().addScaledVector(side, 2.6).addScaledVector(m.dir, -0.6); prop.y = groundAt(prop.x, prop.z, prop.y + 6);
      this.people[id] = { id, d, k, pos, prop, sh: G.missions.extra(d.world, 'folk-' + id, d.quest, () => !!G.state.folk.talked[id]) };
    }
    // Ferro's kiln: a squat dome with a mouth; glows when fired
    { const P0 = this.people.ferro.prop, g = lv(new THREE.Group(), 'cinder'); g.position.copy(P0); const dome = new THREE.Mesh(new THREE.SphereGeometry(1.3, 12, 8, 0, 6.283, 0, 1.6), stone); g.add(dome);
      const mouth = new THREE.Mesh(new THREE.CircleGeometry(0.5, 10), new THREE.MeshBasicMaterial({ color: 0x1a1010 })); mouth.position.set(0, 0.5, 1.28); g.add(mouth); this.kilnMouth = mouth; this.kilnGlow = glowSprite(0xff8030, 0.01, 0.9); this.kilnGlow.position.y = 0.8; g.add(this.kilnGlow);
      colliders.push({ x: P0.x, z: P0.z, r: 1.3, top: P0.y + 1.3 }); this.kiln = { pos: P0, top: P0.clone().setY(P0.y + 0.9), hot: 0 }; }
    // Brannoch's hut with three ice slabs over the door
    { const P0 = this.people.brannoch.prop, g = lv(new THREE.Group(), 'rime'); g.position.copy(P0); const hut = new THREE.Mesh(new THREE.BoxGeometry(3, 2.4, 3), wood); hut.position.y = 1.2; g.add(hut);
      const roof = new THREE.Mesh(new THREE.ConeGeometry(2.6, 1.6, 4), new THREE.MeshLambertMaterial({ color: 0xe8f0f8 })); roof.position.y = 3.2; roof.rotation.y = 0.785; g.add(roof);
      const ice = new THREE.MeshStandardMaterial({ color: 0xbfe8ff, transparent: true, opacity: 0.8, roughness: 0.1, flatShading: true });
      this.slabs = [0, 1, 2].map((i) => { const m = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.6, 0.4), ice); m.position.set(0, 0.4 + i * 0.62, 1.6); m.rotation.z = (i - 1) * 0.12; g.add(m); return m; });
      colliders.push({ x: P0.x, z: P0.z, r: 1.7, top: P0.y + 2.4 }); this.hut = { pos: P0, door: P0.clone() }; this.hut.door.y += 1; }
    // Pell's music box: a brass box with a crank wheel
    { const P0 = this.people.pell.prop, g = lv(new THREE.Group(), 'clock'); g.position.copy(P0); const box = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.9, 1), new THREE.MeshLambertMaterial({ color: 0xc09040 })); box.position.y = 0.45; g.add(box);
      const wheel = new THREE.Mesh(new THREE.TorusGeometry(0.42, 0.07, 5, 12), new THREE.MeshLambertMaterial({ color: 0x6a5030 })); wheel.position.set(0.8, 0.55, 0); wheel.rotation.y = Math.PI / 2; g.add(wheel); this.crank = wheel;
      colliders.push({ x: P0.x, z: P0.z, r: 0.9, top: P0.y + 0.9 }); this.box = { pos: P0, winds: 0, t: 0, play: 0 }; }
    // Marrow's three bottles, out on the sandbars
    { const glass = new THREE.MeshStandardMaterial({ color: 0x6ad8a0, transparent: true, opacity: 0.75, roughness: 0.1 }); const spots = [TBARS[0][2], TBARS[1][2], TBARS[0][3]];
      this.bottles = spots.map(([x, z], i) => { const p = P('tide', x, z, 0.25), g = lv(new THREE.Group(), 'tide'); g.position.copy(p); const b = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.22, 0.6, 8), glass); b.rotation.z = 1.3; g.add(b);
        const n = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, 0.22, 6), glass); n.position.set(-0.38, 0.08, 0); n.rotation.z = 1.3; g.add(n); g.add(glowSprite(0xbfffe0, 1.2, 0.4)); return { p, g, i }; }); }
    this.moth = null; this.mothT = 40;
  }
  restore() { const F = this.G.state.folk; if (this.done('brannoch')) this.slabs.forEach((m) => m.visible = false); }
  done(id) { return !!this.G.state.solved[`m-${FOLK[id].world}-folk-${id}`]; }
  finish(id) { const p = this.people[id], G = this.G; G.ui.say(p.d.name, p.d.thanks, () => G.missions.win(p.d.world, 'folk-' + id, p.pos.clone().setY(p.pos.y + 0.6))); }
  interact(pl) {
    const G = this.G;
    for (const p of Object.values(this.people)) { if (G.level !== p.d.world || p.pos.distanceTo(pl) > 3.2) continue; const F = G.state.folk;
      return { html: `<span class="btn x">X</span> Talk to ${p.d.name.split(',')[0]}`, act: () => {
        if (this.done(p.id)) return G.ui.say(p.d.name, ['Safe travels. And thank you again.']);
        if (p.id === 'brannoch' && this.slabs.every((m) => !m.visible)) return this.finish('brannoch');
        if (p.id === 'marrow' && F.bottles.every((b) => b)) return this.finish('marrow');
        F.talked[p.id] = 1; G.save(); G.ui.say(p.d.name, p.d.hello); } }; }
    return null;
  }
  fireAt(pos, r) {
    const G = this.G; let hit = false;
    if (G.level === 'cinder' && !this.done('ferro') && this.kiln.top.distanceTo(pos) < r + 1.8) { this.kiln.hot = 6; sfx('brazier'); hit = true; }
    if (G.level === 'rime' && this.hut.door.distanceTo(pos) < r + 2) { const m = this.slabs.find((x) => x.visible); if (m) { m.visible = false; sfx('ice'); burst(this.hut.door, { n: 24, color: 0xbfe8ff, speed: 4, life: 0.6, size: 0.4, up: 2 }); hit = true; if (this.slabs.every((x) => !x.visible)) G.ui.hint('The door is free. Brannoch is waiting.', 4); } }
    for (const m of [this.moth]) if (m && !m.dead && m.pos.distanceTo(pos) < r + 1.4) { m.pop(); hit = true; }
    return hit;
  }
  waterAt(pos, r) {
    const G = this.G; let hit = false;
    if (G.level === 'cinder' && this.kiln.top.distanceTo(pos) < r + 2) { hit = true; if (this.kiln.hot > 0 && !this.done('ferro')) { this.kiln.hot = 0; sfx('splash'); sfx('chime'); burst(this.kiln.top, { n: 40, color: 0xbfefff, speed: 5, life: 0.8, size: 0.5, up: 3 }); G.state.folk.talked.ferro = 1; this.finish('ferro'); } }
    if (this.moth && !this.moth.dead && this.moth.pos.distanceTo(pos) < r + 1.4) { this.moth.pop(); hit = true; }
    return hit;
  }
  gust(pl, f) {
    const G = this.G, b = this.box;
    if (G.level === 'clock' && !this.done('pell') && b.pos.distanceTo(pl.pos) < 10) { b.winds++; b.t = 4; sfx('windmill'); if (b.winds >= 3) { b.play = 6; b.winds = 0; G.state.folk.talked.pell = 1; [0, 4, 7, 12, 7, 4, 0].forEach((n, i) => setTimeout(() => sfx('twinkle'), i * 180)); this.finish('pell'); } else G.ui.hint(`The spring tightens &nbsp;${b.winds} / 3`, 2); }
    const m = this.moth; if (m && !m.dead) { const dx = m.pos.x - pl.pos.x, dz = m.pos.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 11 && (dx * f.x + dz * f.z) / d > 0.6) m.pop(); }
  }
  solidHit() { return false; }
  targets(consider) { const m = this.moth; if (m && !m.dead) consider(m.pos.clone(), 0.1); }
  update(dt) {
    const G = this.G, pl = G.player.pos; for (const p of Object.values(this.people)) if (G.level === p.d.world) p.k.update(dt, G);
    if (this.kiln.hot > 0) { this.kiln.hot -= dt; if (this.kiln.hot <= 0) G.ui.hint('The kiln has cooled. Glass wants water while it glows.', 4); }
    this.kilnGlow.scale.setScalar(this.kiln.hot > 0 ? 3 + Math.sin(G.time * 8) * 0.3 : 0.01); this.kilnMouth.material.color.setHex(this.kiln.hot > 0 ? 0xffa040 : 0x1a1010);
    const b = this.box; if (b.t > 0) { b.t -= dt; this.crank.rotation.x += dt * 8; if (b.t <= 0) b.winds = 0; } if (b.play > 0) { b.play -= dt; this.crank.rotation.x += dt * 4; }
    // bottles: out at low tide only
    if (G.level === 'tide') { const low = G.tide.phase === 'low' || G.tide.phase === 'falling' && G.tide.tideK?.() < 0.15; const F = G.state.folk;
      for (const bt of this.bottles) { const on = !F.bottles[bt.i] && G.tide.phase === 'low'; bt.g.visible = on; if (on) { bt.g.rotation.y += dt; if (Math.hypot(pl.x - bt.p.x, pl.y - bt.p.y, pl.z - bt.p.z) < 1.6) { F.bottles[bt.i] = 1; F.talked.marrow = 1; sfx('spark'); burst(bt.p, { n: 20, color: 0x9fffd0, speed: 4, life: 0.6, size: 0.4 }); const n = F.bottles.reduce((a, c) => a + c, 0); G.ui.hint(n < 3 ? `A bottle with a letter in it &nbsp;${n} / 3` : 'All three bottles. Marrow will be glad.', 4); G.save(); } } } }
    // the mote moth: on any awake place, now and then
    if (this.moth) { this.moth.update(dt); if (this.moth.dead) this.moth = null; }
    else if (!G.cut && !G.camView && (this.mothT -= dt) <= 0) { this.mothT = 50 + Math.random() * 70; const h = G.heartOf?.[G.level]; if ((h && h.awake) || G.level === 'home') { const a = Math.random() * 6.28, at = v3.set(pl.x + Math.cos(a) * 14, pl.y, pl.z + Math.sin(a) * 14); const gy = groundAt(at.x, at.z, pl.y + 8); if (gy > -1e9) { at.y = gy + 1.6; this.moth = new Moth(G, at); sfx('twinkle'); } } }
  }
}
