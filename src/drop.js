// She puts everything out, tips you off, and you fall (docs/the-story.md). The pieces, the sky and the ground go dark, your spells do not come, and
// the floor turns out to be her hand. Then a fall that is yours to play: steer for the one blue speck, which is Ember. After that there is
// nothing under you, until somebody sounds a horn. Ends on Juniper's deck.
import * as THREE from 'three';
import { SHELL } from './world.js';
import { glowSprite, burst, spawn } from './fx.js';
import { sfx, setQuiet } from './audio.js';
import { rumble } from './input.js';
import { Fall } from './fall.js';
import { Land } from './land.js';

const V3 = THREE.Vector3, v = new V3(), sm = (k) => { const x = Math.max(0, Math.min(1, k)); return x * x * (3 - 2 * x); };
export class Drop {
  constructor(G, D) { this.G = G; this.D = D; this.gloom = 0; this.mode = null; this.t = 0; }
  start() {
    const G = this.G, B = G.giant, pl = G.player, c = B.c; this.mode = 'look'; this.t = 0; this.said = {}; this.gloom = 0; B.S.n = 0; B.S.gone = []; G.save(); if (G.hang) G.hang = null; pl.teleport(new V3(c.x, B.floor(c.x, c.z + 4) + 0.1, c.z + 4), Math.PI); pl.frozen = true; pl.hp = pl.maxHp; G.ui.showHud(false); G.ui.objective(''); B.gems.forEach((q, i) => { q.o.visible = q.on = i > 2; }); for (const h of B.holes) h.on = true; for (const a of B.arms) { a.g.visible = true; a.release(true); }
    this.blue ||= glowSprite(0x6ab4ff, 4, 1); this.blue.visible = false; this.blue.userData.global = true; G.scene.add(this.blue); this.spark ||= glowSprite(0xffc870, 3, 1); this.spark.userData.global = true; this.spark.visible = false; G.scene.add(this.spark); if (B.hd.position.y < c.y + 20) { B.hd.position.set(c.x, c.y + 48, c.z - 62); B.head.x = 0; B.head.y = 48; B.head.z = -62; } B.hd.updateMatrixWorld(true); const h = B.hd.position; G.camView = { pos: new V3(c.x + 5, c.y + 5, c.z + 13), at: h.clone().setY(h.y - 5), fov: 52 };
  }
  stop() { const G = this.G; if (this.fall?.on) { this.fall.on = false; G.scene.remove(this.fall.grp); } if (G.hang === this || G.hang === this.fall) G.hang = null; G.camView = null; G.player.frozen = false; if (this.blue) this.blue.visible = this.spark.visible = false; this.hand(null); for (const k in G.wisps) if (G.wisps[k].friend) { G.wisps[k].obj.visible = true; G.wisps[k].obj.scale.setScalar(1); } G.giant.body0?.(); setQuiet(false); this.D.dud = false; }
  again() { this.stop(); this.start(); return true; }
  get still() { return this.mode === 'look' || this.mode === 'deck'; }
  next() { return { t: this.mode === 'fall' ? 'Catch Ember' : 'Hold on', at: null }; }
  once(k, f) { if (this.said[k]) return; this.said[k] = 1; f(); }
  cast(kind) { // nothing comes
    if (this.mode === 'deck') return true; const p = this.G.player.pos; sfx('pop', 0.35); for (let i = 0; i < 5; i++) spawn(v.set(p.x + (Math.random() - 0.5), p.y + 1.2, p.z + (Math.random() - 0.5)), { x: 0, y: 0.8, z: 0 }, { color: 0x4a4858, life: 0.7, size: 0.4 }); return true;
  }
  hand(p) { // the floor that turns out to be hers
    const G = this.G; if (!this.pf) { this.pf = { x: 0, z: 0, r: 6, top: -1e4, bottom: -1e4, solid: true, vx: 0, vy: 0, vz: 0 }; G.platforms.push(this.pf); } if (!p) { this.pf.top = this.pf.bottom = -1e4; return; } Object.assign(this.pf, { x: p.x, z: p.z + 2, top: p.y + 2, bottom: p.y + 0.5 });
  }
  dark() { // all of it at once
    const G = this.G, B = G.giant, c = B.c, a = B.arms[0]; this.mode = 'dark'; this.t = 0; this.gloom = 1; G.dark = 1; setQuiet(true); G.ui.flash(1, '#000000'); sfx('thud'); rumble(1, 0, 900); for (const q of B.gems) q.o.visible = false; for (const h of B.holes) { h.on = false; h.heat = 0; h.seat.visible = false; h.mat.color.setRGB(0.02, 0.01, 0.02); h.pit.material.color.setRGB(0, 0, 0); } this.lark = 0; for (const k in G.wisps) G.wisps[k].obj.visible = false; this.spark.visible = false;
    a.pos.set(c.x, c.y + 27, c.z - 14); a.yaw = 0; a.k = 0; a.roll = 0; a.curl = 0.12; a.pose(0); this.hand(a.pos); G.player.teleport(new V3(c.x, c.y + 29.1, c.z - 11), Math.PI); G.player.frozen = false; G.camView = null; G.turnCamera(0, 0.05); G.snapCamera(); G.ui.showHud(true);
  }
  begin() { // steer for the blue speck
    const G = this.G, D = this.D; this.mode = 'fall'; this.t = 0; this.hand(null); G.camView = null; this.blue.visible = true; this.fall = new Fall(G, { at: new V3(SHELL.x + 500, SHELL.y + 160, SHELL.z + 500), hits: 1, throwT: 0.62, col: 0x8a4420, goal: 'Catch Ember! &nbsp; Hold <span class="btn a">A</span> to dive', foe: (p, t) => { this.blue.position.copy(p); this.blue.scale.setScalar(2.4 + Math.sin(t * 7) * 0.5); }, hit: () => { this.blue.visible = false; }, done: () => this.caught() }); this.fall.start(); this.fall.gap = 48; this.G.shake(0.4);
  }
  caught() { const G = this.G; this.mode = 'nothing'; this.t = 0; this.p = G.player.pos.clone(); this.p.set(SHELL.x, SHELL.y + 120, SHELL.z + 360); G.hang = this; G.camView = null; G.ui.objective(''); G.ui.showHud(false); G.ui.call('Ember', 'You came and got me.', 3); }
  swing(dt) { // nothing underneath you
    const G = this.G, pl = G.player, t = this.t, F = this.D.fleet; if (this.mode === 'nothing') { const near = t > 11 ? sm((t - 11) / 3.2) : 0; if (near > 0) { v.copy(F.at).add(new V3(0.6, 1.2 + (1 - near) * 40, 0.6)); this.p.lerp(v, near < 1 ? Math.min(1, dt * 3 + near * 0.15) : 1); } pl.pos.copy(this.p); pl.yaw = Math.PI + t * 0.2 * (1 - near); pl.vel.set(0, 0, 0); pl.lastSafe.copy(pl.pos); pl.hangPose(dt, G, 1.35 * (1 - near), Math.sin(t * 0.8) * 0.2 * (1 - near)); const a = 0.6 + t * 0.09, r = 6.5 + near * 5; G.camView = { pos: new V3(this.p.x + Math.sin(a) * r, this.p.y + 3.4 + near * 3, this.p.z + Math.cos(a) * r), at: new V3(this.p.x, this.p.y - 0.6, this.p.z), fov: 56 }; if (Math.random() < dt * 30) spawn(v.set(this.p.x + (Math.random() - 0.5) * 16, this.p.y - 8, this.p.z + (Math.random() - 0.5) * 16), { x: 0, y: 26 * (1 - near), z: 0 }, { color: 0x4a5a80, life: 0.8, size: 0.25, drag: 0 }); if (near === 1 && this.p.distanceTo(v.copy(F.at)) < 6) this.deck(); }
  }
  deck() {
    const G = this.G, D = this.D, F = D.fleet, pl = G.player, d = F.at; this.mode = 'deck'; this.t = 0; G.hang = null; pl.teleport(new V3(d.x + 0.4, F.pf.top + 0.05, d.z + 0.6), Math.PI + 0.3); pl.frozen = true; sfx('thud'); G.shake(0.4); rumble(0.6, 0.4, 200); D.person(D.june, new V3(d.x - 0.8, F.pf.top, d.z - 2.1), pl.pos, 'shell'); G.camView = { pos: new V3(d.x + 6.2, d.y + 3.6, d.z + 4.6), at: new V3(d.x - 0.4, d.y + 1.6, d.z - 0.8), fov: 48 };
  }
  flare() { // Ember catches from her lantern
    const G = this.G, D = this.D, w = G.wisps.ember; D.june.play('Cheer', true); setQuiet(false); this.gloom = 0.25; sfx('burn'); sfx('fanfare'); sfx('heart'); G.ui.flash(0.8, '#ffd890'); rumble(1, 1, 700); G.shake(0.4); burst(w.obj.position, { n: 220, color: 0xffa838, speed: 17, life: 1.6, size: 0.9 }); w.pulse = 2; for (const k in G.wisps) if (G.wisps[k].friend) G.wisps[k].obj.visible = true; w.obj.scale.setScalar(1);
  }
  update(dt) {
    this.t += dt; const G = this.G, B = G.giant, pl = G.player, t = this.t, F = this.D.fleet, once = (k, f) => this.once(k, f); if (this.mode === 'look') { B.hd.rotation.x += (0.62 - B.hd.rotation.x) * dt; B.hd.position.y -= dt * 2; if (t > 1.6) { this.spark.visible = true; const k = sm((t - 1.6) / 1.8); this.spark.position.set(B.c.x, B.c.y + 2.5, B.c.z + 4).lerp(v.copy(B.hd.position).setY(B.hd.position.y - 6), k); once('take', () => { sfx('chime'); G.ui.call('Ember', 'She\'s got our piece! She just TOOK it!', 2.4); }); } if (t > 3.8) this.dark(); }
    else if (this.mode === 'dark') { this.gloom = 1; for (const k in G.wisps) G.wisps[k].obj.visible = false; const a = B.arms[0]; if (t > 3.2) { const k = sm((t - 3.2) / 1.5); a.roll = k * 1.5; a.shake = 0.6; a.pose(dt); once('tip', () => { sfx('growl'); rumble(0.7, 0.4, 900); G.shake(0.5); }); if (k > 0.35 && this.pf.top > 0) { this.hand(null); Land.fling(pl, 9, 2, 2); } } if (t > 5.4) this.begin(); }
    else if (this.mode === 'fall') { this.gloom = 0.9; for (const k in G.wisps) G.wisps[k].obj.visible = false; }
    else if (this.mode === 'nothing') { for (const k in G.wisps) G.wisps[k].obj.visible = k === 'ember'; const w = G.wisps.ember; w.obj.position.copy(pl.pos).add(v.set(Math.sin(pl.yaw) * 0.7, 0.3, Math.cos(pl.yaw) * 0.7)); w.obj.scale.setScalar(0.45); this.gloom = 1; if (t > 4.4) once('horn', () => { sfx('horn'); rumble(0.3, 0, 500); }); if (t > 6.6) once('who', () => G.ui.call('Juniper', 'Is anybody there?', 3)); if (t > 8.6) { this.gloom = 0.6; once('up', () => { F.show(1); sfx('chime'); sfx('horn'); }); } }
    else if (this.mode === 'deck') { const w = G.wisps.ember; D2(this, w, F, t); if (t > 1.3) once('fire', () => this.flare()); if (t > 2.2) once('a', () => G.ui.call('Juniper', 'I asked. I just asked them! And they all said YES!', 3.6)); if (t > 6) once('b', () => { G.ui.call('Juniper', 'Hold on. I\'m going to be sick again.', 2.6); this.D.june.watch = false; this.D.june.yaw = Math.PI * 0.6; }); if (t > 8.8) once('c', () => { G.ui.call('Ember', 'Everybody\'s here! EVERYBODY! Let\'s go back up there!', 3); G.ui.fadeTo(1, 1); }); if (t > 10.2) { G.ui.fadeTo(0, 0.9); this.D.begin(5); } this.D.june.update(dt, G); }
    F.update(dt);
  }
}
const D2 = (o, w, F, t) => { if (t < 1.3) { w.obj.position.lerp(v.copy(F.at).add(new V3(-0.6, 2.6, -2.6)), Math.min(1, t)); w.obj.scale.setScalar(0.45); w.obj.visible = true; } };
