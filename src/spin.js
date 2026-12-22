// The Spindle: Spanfell's dungeon, an old timber headframe on an islet east of the moor, its galleries hung round it on beams.
// Its towers and lines are Spanfell's own (`Span.tower`, `Span.line`), so they keep the moor's rules: a line carries you
// downhill and you come to rest in its dip, Terra raises a tower a step, Ember tightens hemp and Tide lets it sag.
//   The ground: a tower by the stepping stones and a slack hemp line down to a bare post under the first gallery. The post has
//   no stop: arrive fast enough and it flings you up onto the gallery. Tighten the line and raise the tower.
//   The first gallery: a tower whose hemp line runs out past the second gallery to a tall bare pole. Raise it all the way, then
//   let the line sag once, so that its dip hangs over the second gallery; rest there and drop.
//   The second gallery: a tower and a slack line up to a post on the top. Raised once the line is nearly level, but its dip is too
//   deep to climb out of: tighten it, catch it, and a gust carries you out of the dip and up onto the top.
//   The top: the winding wheel, the garrison, the chest and the Spyglass: your map marks every lost sparkling still to find.
// State key `spin` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders } from './world.js';

const F1 = 9, F2 = 17, TOP = 25, R1 = 4.5, R2 = 4.5, RT = 6, CORE = 3;

export class Spin extends Dungeon {
  constructor(G) {
    super(G, { key: 'spin', isle: 'sspin', home: 'span', level: 'span', world: 'span', short: 'Spindle', title: 'The Spindle', where: 'east of Spanfell', tagline: 'The old headframe still winds',
      mission: 'Reach the winding wheel atop the Spindle', hint: 'The Spindle keeps the moor\'s rules: a line carries you downhill, Terra raises a tower, fire tightens hemp and water lets it sag.', stone: 0x8a8478,
      prize: { name: 'The Spyglass', desc: 'Your map marks every lost sparkling still to find', color: 0xffd08a } });
    const S = this.Sp = G.span, C = this.C, y0 = this.y0, lv = this.lv;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const woodM = L(0x7a5e40), darkM = L(0x4a3a2a), ironM = L(0x4a4e56);
    // a point at (a, b) from the islet's centre: a away from Spanfell, b to the side
    const at = this.at = (a, b, y) => new THREE.Vector3(C.x + this.dir.x * a + this.side.x * b, y, C.z + this.dir.z * a + this.side.z * b);
    this.decks = [];
    const deck = (p, y, r) => { const f = this.floor(p, y, r, 0xffd08a); this.decks.push({ x: p.x, z: p.z, r, top: y }); return f; };
    const beam = (a, b, r = 0.35, m = woodM) => { const d = b.clone().sub(a), len = d.length(), o = lv(new THREE.Mesh(new THREE.BoxGeometry(r, r, len), m)); o.position.copy(a).add(b).multiplyScalar(0.5); o.lookAt(b); o.castShadow = true; return o; };

    // ----- the headframe: four legs leaning in, braced every few units, the winding wheel on top -----
    { const c = at(0, 0, y0), legs = [[-1, -1], [1, -1], [1, 1], [-1, 1]];
      const foot = (k, y, w) => at(legs[k][0] * w, legs[k][1] * w, y);
      for (let k = 0; k < 4; k++) beam(foot(k, y0, 3.4), foot(k, y0 + TOP, 2.2), 0.6);
      for (let y = 5; y < TOP; y += 6) { const w = 3.4 - (y / TOP) * 1.2; for (let k = 0; k < 4; k++) beam(foot(k, y0 + y, w), foot((k + 1) % 4, y0 + y, w), 0.3); }
      colliders.push({ x: c.x, z: c.z, r: CORE, top: y0 + TOP - 0.5 }); /* under the top's floor, so nobody on it is pushed */
      const wheel = this.wheel = lv(new THREE.Mesh(new THREE.TorusGeometry(3.2, 0.25, 6, 24), ironM)); wheel.position.copy(at(0, 0, y0 + TOP + 3.6)); wheel.rotation.y = Math.atan2(this.side.x, this.side.z);
      for (let k = 0; k < 6; k++) { const sp = new THREE.Mesh(new THREE.BoxGeometry(0.14, 6.2, 0.14), ironM); sp.rotation.z = k / 6 * Math.PI; wheel.add(sp); }
      for (const e of [-1, 1]) beam(at(e * 1.6, 0, y0 + TOP), at(0, 0, y0 + TOP + 3.6), 0.3, darkM); }

    // ----- the ground: a tower by the stepping stones, a slack hemp line down to a bare post that flings you up to the first gallery -----
    const f1 = this.f1 = at(4.5, -12, y0 + F1); deck(f1, y0 + F1, R1); beam(at(1.8, -2.5, y0 + F1 - 3), at(4.5, -10, y0 + F1 - 0.6), 0.5);
    { this.tG = S.tower('SG', at(-14, 7, y0), { raise: true, step: 4 }); this.tO = S.tower('SO', at(-3, -5, y0), { post: true });
      this.lineG = S.line('SG', this.tG, this.tO, { sag: 3, hemp: true, step: 3, min: 0, max: 6, throwB: { to: at(4.5, -10.6, y0 + F1 + 0.2), need: 21 } }); }

    // ----- the first gallery: a tower raised all the way; its hemp line to a tall bare pole past the second gallery -----
    const f2 = this.f2 = at(9.5, 4, y0 + F2); deck(f2, y0 + F2, R2); beam(at(2.5, 1, y0 + F2 - 3.5), at(8, 3.4, y0 + F2 - 0.6), 0.5);
    { this.t1 = S.tower('S1', at(4.5, -15.2, y0 + F1), { raise: true });
      this.pole = S.tower('SP', at(12.5, 13, y0), { mast: true, endUp: 25 });
      this.line1 = S.line('S1', this.t1, this.pole, { sag: 1.5, hemp: true, step: 2, min: 0, max: 7.5 }); }

    // ----- the second gallery: a tower raised once; a slack line up to a post on the top -----
    const T = this.topAt = at(0, 0, y0 + TOP); deck(T, y0 + TOP, RT);
    { this.t2 = S.tower('S2', at(11.2, 6.2, y0 + F2), { raise: true, step: 6, max: 1 }); this.tP = S.tower('STP', at(2.6, 2.6, y0 + TOP), { post: true, endUp: 2.2 });
      this.line2 = S.line('S2', this.t2, this.tP, { sag: 3, hemp: true, step: 2.5, min: 0.5, max: 5.5 }); }
    this.makeChest(T.clone().addScaledVector(this.dir, -2.4), 0x5a4632, 0xffd08a); this.beam(T.clone().setY(y0 + TOP + 8), 0xffd08a);
  }

  // ----- hooks: the towers and lines are Spanfell's; the floors stop a splash -----
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; }
  tick(dt) {
    const G = this.G, p = G.player.pos, y0 = this.y0; this.wheel.rotation.x += dt * (this.S.done ? 0.6 : 0.08);
    const near = (q, r, dy = 4) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.tG.base, 8)) G.hintOnce('spin-g', 'This line ends at a bare post under the gallery. Arrive fast and it flings you up; slack hemp runs slow.', 11);
    if (near(this.f1, R1 + 1, 3)) G.hintOnce('spin-f1', 'This line runs out past the next gallery to a bare pole. Where its dip hangs, you come to rest.', 11);
    if (near(this.f2, R2 + 1, 3)) G.hintOnce('spin-f2', 'The line to the top sags too deep to climb out of its dip. Tighten it, and a gust carries you out.', 11);
  }
  prize() { this.G.ui.hint('Open the map: every lost sparkling still to find is marked on it.', 8); }
}
