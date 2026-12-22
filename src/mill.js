// The Rumble Mill: Tumbledown's dungeon, on an islet east of the heath. Its boulders, gongs and mud are Tumbledown's own
// (Roll.addBoulder, Roll.makeGong, Roll.mud), so every rule holds: boulders roll downhill, fire burns a chock, water makes
// mud that stops a boulder dead, a gust bowls the nearest one. The floors and chutes are added to the boulders' world
// (`decks` and world `ramps`), so they roll down the chutes you walk up.
//   The ground: a chute climbs to the first floor, a portcullis at its top and a chocked boulder just below it. Burn the
//   chock, get out of the way, and send the boulder into the gong off to the side (stop it in mud and bowl it, or gust it
//   as it passes): the portcullis rises.
//   The first floor: a second chute climbs to the second floor, and a hopper at its top keeps sending boulders down it.
//   Mud at its foot stops them and they pile up; climb over them before the mud dries (or run up between them).
//   The second floor: the top hangs over its edge, too high to jump to. Mud under the overhang, bowl the floor's boulder
//   into it, stand on the boulder and jump.
//   The top: the garrison, and a chest with the Millstone Greaves (a longer dodge) and a sun shard.
// State key `mill` ({ seen, gate, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, ramps } from './world.js';
import { sfx } from './audio.js';
import { burst } from './fx.js';
import { rumble } from './input.js';

const F1 = 6, F2 = 12, TOP = 17.2, STREAM = 3;

export class Mill extends Dungeon {
  constructor(G) {
    super(G, { key: 'mill', isle: 'rmill', home: 'roll', level: 'roll', world: 'roll', short: 'Rumble Mill', title: 'The Rumble Mill', where: 'east of Tumbledown', tagline: 'Mind the chutes',
      mission: 'Reach the top of the Rumble Mill', hint: 'Boulders come down the chutes you go up. Mud stops them.', stone: 0x9a8a72, prize: { name: 'The Millstone Greaves', desc: 'Your dodge rolls a third further', color: 0xd8a070 } });
    const R = this.R = G.roll, C = this.C, y0 = this.y0, dir = this.dir, side = this.side, at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6a44, flatShading: true }));
    const deck = (p, r) => { this.floor(p, p.y, r, 0xd8a070); R.decks.push({ x: p.x, z: p.z, r, top: p.y }); const h = p.y - y0;
      const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.7, h, 10), this.stoneM)); col.position.copy(p).setY(y0 + h / 2 - 0.6); colliders.push({ x: p.x, z: p.z, r: 1.5, top: p.y - 0.8 }); };
    const chute = (a, b) => { const d = b.clone().sub(a), L = d.length(); ramps.push({ a: a.clone(), b: b.clone(), w: 2.0 });
      const m = this.lv(new THREE.Mesh(new THREE.BoxGeometry(4.2, 0.4, L + 0.6), wood)); m.position.copy(a).add(b).multiplyScalar(0.5).setY((a.y + b.y) / 2 - 0.22); m.lookAt(b.x, b.y - 0.22, b.z); m.receiveShadow = true;
      for (const e of [-1, 1]) { const rail = new THREE.Mesh(new THREE.BoxGeometry(0.25, 0.5, L + 0.6), wood); rail.position.set(e * 2.1, 0.4, 0); m.add(rail); }
      const legs = Math.floor(L / 3); for (let k = 1; k < legs; k++) { const q = a.clone().lerp(b, k / legs), lg = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.28, q.y - y0, 6), wood)); lg.position.copy(q).setY((q.y + y0) / 2 - 0.3); }
      return m; };
    // the floors
    this.f1 = at(6, -6, F1); deck(this.f1, 5); this.f2 = at(16, 10, F2); deck(this.f2, 5);
    const Tc = at(10.5, 14, TOP); this.T = Tc; this.floor(Tc, Tc.y, 5, 0xd8a070); R.decks.push({ x: Tc.x, z: Tc.z, r: 5, top: Tc.y });
    { const h = TOP; const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.6, h, 10), this.stoneM)); col.position.copy(Tc).setY(y0 + h / 2 - 0.6); colliders.push({ x: Tc.x, z: Tc.z, r: 1.4, top: Tc.y - 0.8 }); }
    this.beam(Tc, 0xd8a070); this.makeChest(Tc.clone().addScaledVector(dir, -1.6).addScaledVector(side, 1.2), 0x6a4a28, 0xd8a070);
    // the ground: chute one down toward the landing, the portcullis at its top, the chocked boulder, the gong to the side
    const u1 = dir.clone().negate(); this.A1 = this.f1.clone().addScaledVector(u1, 4); this.B1 = this.A1.clone().addScaledVector(u1, 10).setY(y0); chute(this.A1, this.B1);
    const cb = this.A1.clone().addScaledVector(u1, 1.9); cb.y = this.A1.y + (this.B1.y - this.A1.y) * (1.9 / 10); this.first = R.addBoulder(cb, { chock: u1 }); this.first.mill = 1;
    { const g = this.lv(new THREE.Group()); g.position.copy(this.A1); this.bars = g; this.barCols = [];
      for (let k = -2; k <= 2; k++) { const p = this.A1.clone().addScaledVector(side, k * 0.85), bar = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.16, 3.4, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a5650, flatShading: true }))); bar.position.set(p.x - this.A1.x, 1.7, p.z - this.A1.z); g.add(bar);
        const c = { x: p.x, z: p.z, r: 0.42, top: this.A1.y + 3.4, bottom: this.A1.y - 1 }; colliders.push(c); this.barCols.push(c); }
      const top = new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.3, 4.2), wood); top.position.y = 3.45; top.rotation.y = Math.atan2(u1.x, u1.z) + Math.PI / 2; g.add(top); }
    const gp = at(-9, 5, 0); gp.y = R.snap(gp.clone().setY(y0 + 6)).y; const face = this.B1.clone().sub(gp).setY(0).normalize();
    this.gong = R.makeGong(gp, face, 'rollmill'); this.gong.onRing = () => this.openGate(); R.xg.push(this.gong); G.allLamps?.push(this.gong.lamp);
    // the first floor: chute two from the second floor, the hopper at its top
    const u2 = this.f1.clone().sub(this.f2).setY(0).normalize(); this.u2 = u2; this.A2 = this.f2.clone().addScaledVector(u2, 4); this.B2 = this.f1.clone().addScaledVector(u2, -3.5); chute(this.A2, this.B2);
    const hp = this.A2.clone().addScaledVector(u2, 1.2); hp.y = this.A2.y + (this.B2.y - this.A2.y) * (1.2 / this.A2.distanceTo(this.B2.clone().setY(this.A2.y))); this.hopper = hp;
    { const box = this.lv(new THREE.Mesh(new THREE.BoxGeometry(4.6, 3.2, 3), wood)); box.position.copy(this.A2).addScaledVector(u2, -2.2).setY(this.A2.y + 1.6); box.rotation.y = Math.atan2(u2.x, u2.z); }
    this.stream = []; for (let k = 0; k < STREAM; k++) { const b = R.addBoulder(hp.clone()); b.mill = 2; this.stream.push(b); if (k) this.vanish(b, 1.6 * k); }
    // the second floor: its own boulder, opposite the overhang
    this.dirT = Tc.clone().sub(this.f2).setY(0).normalize(); this.lens = this.f2.clone().addScaledVector(this.dirT, 3.6); const c3 = this.f2.clone().addScaledVector(this.dirT, -1.0); this.last = R.addBoulder(c3); this.last.mill = 3;
    this.restT = 0;
  }
  vanish(b, t) { b.state = 'gone'; b.gone = t; b.m.visible = false; b.plat.solid = false; b.vel.set(0, 0, 0); }
  openGate(quiet) { const G = this.G; this.S.gate = 1; for (const c of this.barCols) { const i = colliders.indexOf(c); if (i >= 0) colliders.splice(i, 1); } this.barCols = []; this.lift = quiet ? 3.6 : 0;
    if (quiet) { this.bars.position.y = this.A1.y + 3.6; this.bars.visible = false; this.gong.rung = true; this.gong.lamp.light(G, true); return; }
    sfx('heart'); rumble(0.6, 0.5, 400); G.ui.banner('the gong rings', 'The portcullis rises', 'Up the chute'); G.save(); }
  restoreMore() { if (this.S.gate) this.openGate(true); }
  tick(dt) {
    const G = this.G, R = this.R, p = G.player.pos, S = this.S;
    if (this.lift !== undefined && this.lift < 3.6) { this.lift = Math.min(3.6, this.lift + dt * 2.4); this.bars.position.y = this.A1.y + this.lift; if (this.lift >= 3.6) this.bars.visible = false; }
    // the first boulder: lost on the ground, it crumbles and comes back chocked
    const b1 = this.first; if (!S.gate && b1.state === 'rest' && b1.pos.y < this.y0 + 2 && Math.hypot(b1.vel.x, b1.vel.z) < 0.05 && !R.inMud(b1.pos)) { if ((this.restT += dt) > 6) { this.restT = 0; this.crumble(b1, 1); } } else this.restT = 0;
    // the stream: off the first floor it crumbles; the hopper waits while its mouth is full or you are up there
    const far = Math.hypot(p.x - this.C.x, p.z - this.C.z) > 50, up = far || p.y > this.f2.y - 1.2 && Math.hypot(p.x - this.f2.x, p.z - this.f2.z) < 7 || p.y > this.T.y - 1;
    for (const b of this.stream) {
      if (b.state === 'rest' && b.pos.y < this.f1.y - 2.5) this.crumble(b, 2.2);
      if (b.state === 'gone' && b.gone < 0.3 && (up || Math.hypot(p.x - this.hopper.x, p.z - this.hopper.z) < 3 || this.stream.some((o) => o !== b && o.state !== 'gone' && o.pos.distanceTo(this.hopper) < 3.4))) b.gone = 0.3; }
    if (up && !this.hinted) { this.hinted = true; G.hintOnce('mill-top', 'The top hangs over this floor. A boulder makes a good step, if something stops it in the right place.', 9); }
    // the second floor's boulder: off the floor it comes back to its place
    const b3 = this.last; if (b3.state === 'rest' && b3.pos.y < this.f2.y - 3) this.crumble(b3, 1.5);
  }
  crumble(b, t) { burst(b.pos.clone(), { n: 30, color: 0xa89878, speed: 6, life: 0.7, size: 0.5, up: 2 }); sfx('thud'); this.vanish(b, t); }
  prize() {}
}
