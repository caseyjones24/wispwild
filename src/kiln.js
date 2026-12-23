// The Bottle Kiln: Slipdale's dungeon, a brick kiln on an islet east of the dale. Its clay is Slipdale's own (`Slip.column`),
// so it keeps the dale's rules: a gust leans soft clay a step until it rests on something, ember bakes it, Tide softens it,
// soft clay gives under you, Terra raises a column on a bed. Its floors are `Slip.decks`, so a column can rest on their rims.
//   The ground: the hearth. An empty bed by the kiln's hearth, under the first floor's rim. The hearth bakes any soft clay
//   near it within `HEAT_T` of it standing up: raise a column and lean it onto the rim before the fire sets it, or put the
//   fire out with Tide first (it rekindles after `DOUSE_T`). Leaned in time, the hearth bakes it for you.
//   The first floor: a bed by the rim of the second floor, `F2 - F1` higher. Stand on the bed and raise a column under your
//   own feet: it lifts you to the second floor. Step off before it gives.
//   The second floor: a soft column to lean onto the chimney's rim, but a baked post stands in its way and it rests on that
//   instead, too steep to climb. Soften the post and stand on it till it slumps (or knock it flat), then lean the column.
//   The top: the chimney, the garrison, the chest and the Kiln Mitts: a ground pound sets the ground round you alight.
// State key `skiln` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn, glowSprite } from './fx.js';
import { Brazier } from './entities.js';

const F1 = 8, F2 = 15, TOP = 23, R1 = 7, R2 = 7, RT = 6, HEAT_T = 4.5, HEAT_R = 6.5, DOUSE_T = 12;
const BAKE_C = new THREE.Color(0xc0643a);

export class Kiln extends Dungeon {
  constructor(G) {
    super(G, { key: 'skiln', isle: 'skiln', home: 'slip', level: 'slip', world: 'slip', short: 'Bottle Kiln', title: 'The Bottle Kiln', where: 'east of Slipdale', tagline: 'Clay climbs, fire sets it',
      mission: 'Reach the top of the Bottle Kiln', hint: 'The Bottle Kiln keeps the dale\'s rules: the wind leans soft clay, fire sets it, water softens it.', stone: 0x9a5a3e,
      prize: { name: 'The Kiln Mitts', desc: 'A ground pound sets the ground round you alight', color: 0xff9a50 } });
    const Sl = this.Sl = G.slip, C = this.C, y0 = this.y0, lv = this.lv;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const brickM = L(0xa85a3a), darkM = L(0x3a2a24), sootM = L(0x5a4a42);
    // a point at (a, b) from the islet's centre: a away from Slipdale, b to the side
    const at = this.at = (a, b, y) => new THREE.Vector3(C.x + this.dir.x * a + this.side.x * b, y, C.z + this.dir.z * a + this.side.z * b);
    const A = this.dir.clone(), B = this.side.clone(); this.decks = [];
    const deck = (p, y, r) => { const d = { x: p.x, z: p.z, r, top: y }; this.decks.push(d); Sl.decks.push(d); return d; };
    const posts = (c, top, rr = 5.2) => { for (const k of [0.25, 0.75, 1.25, 1.75]) { const an = k * Math.PI, x = c.x + Math.cos(an) * rr, z = c.z + Math.sin(an) * rr, m = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.9, top - y0 + 1, 7), brickM)); m.position.set(x, (y0 + top - 1) / 2, z); m.castShadow = true; m.userData.look = 'brick'; colliders.push({ x, z, r: 0.85, top: top - 1.2 }); } };

    // ----- the first floor on four brick posts; the hearth below its rim -----
    const f1 = this.f1 = at(-6, 0, y0 + F1); this.floor(f1, y0 + F1, R1, 0xffb070); deck(f1, y0 + F1, R1); posts(f1, y0 + F1);
    { const hp = this.hearthAt = at(-6, -12.2, y0); const g = lv(new THREE.Group()); g.position.copy(hp);
      for (let k = 0; k < 9; k++) { const an = k / 9 * 6.283, s = lv(new THREE.Mesh(new THREE.BoxGeometry(0.7, 0.55, 0.5), brickM)); s.position.set(hp.x + Math.cos(an) * 1.5, y0 + 0.27, hp.z + Math.sin(an) * 1.5); s.rotation.y = -an; }
      const bz = this.hearth = new Brazier('skiln-hearth', hp.clone().setY(y0 + 0.2), G.scene); bz.obj.userData.level = 'slip'; bz.top.copy(hp).setY(y0 + 0.9); bz.light(G, true);
      this.heatGlow = glowSprite(0xff7a30, 9, 0.35); this.heatGlow.position.copy(hp).setY(y0 + 1.5); lv(this.heatGlow); this.douseT = 0; }
    // the bed by the hearth, under the first floor's rim (the column leans toward the floor)
    { const b = at(-6, -17.65, 0); b.y = groundAt(b.x, b.z, y0 + 3); this.colG = Sl.column('KG', b, Math.hypot(9.5, y0 + F1 - b.y) + 3, { dir: B, none: true }); }

    // ----- the second floor, higher and further out; a bed on the first floor beside its rim -----
    const f2 = this.f2 = at(5, 0, y0 + F2); this.floor(f2, y0 + F2, R2, 0xffb070); deck(f2, y0 + F2, R2); posts(f2, y0 + F2);
    this.colR = Sl.column('KR', at(-3.3, 0, y0 + F1), F2 - F1, { dir: A, none: true });

    // ----- the chimney: a brick stack past the second floor's rim, the top on it -----
    const ch = this.chim = at(5 + 1.15 + 8.8 + RT, 0, y0);
    { const prof = [[RT + 1.6, 0], [RT + 1.2, (TOP - 1) * 0.45], [RT - 0.2, TOP - 1.6], [RT, TOP - 1]].map(([r, y]) => new THREE.Vector2(r, y)), m = lv(new THREE.Mesh(new THREE.LatheGeometry(prof, 18), brickM)); m.position.copy(ch).setY(y0); m.userData.look = 'brick'; m.castShadow = m.receiveShadow = true;
      for (let k = 0; k < 3; k++) { const band = lv(new THREE.Mesh(new THREE.TorusGeometry(RT + 1.45 - k * 0.5, 0.18, 5, 28), sootM)); band.rotation.x = Math.PI / 2; band.position.copy(ch).setY(y0 + 3 + k * 6.5); }
      colliders.push({ x: ch.x, z: ch.z, r: RT + 0.8, top: y0 + TOP - 1.2 });
      const T = ch.clone().setY(y0 + TOP); this.floor(T, y0 + TOP, RT, 0xffd27a); deck(ch, y0 + TOP, RT);
      this.makeChest(T.clone().addScaledVector(A, 2.2), 0x4a3a2a, 0xffb070); this.beam(T.clone().setY(y0 + TOP + 6), 0xffb070); }
    // the column to lean onto it, and the baked post in its way
    this.colT = Sl.column('KT', at(5, 0, y0 + F2), Math.hypot(8.8, TOP - F2) + 3, { dir: A });
    this.post = Sl.column('KP', at(10, 0, y0 + F2), 5, { dir: B, baked: true });
    // a mouth in the chimney's foot, glowing
    { const mo = lv(new THREE.Mesh(new THREE.CircleGeometry(1.1, 12), new THREE.MeshBasicMaterial({ color: 0x2a1208 }))); const p = ch.clone().addScaledVector(A, -(RT + 1.62)).setY(y0 + 1.2); mo.position.copy(p); mo.lookAt(p.clone().addScaledVector(A, -1)); const gl = glowSprite(0xff7a30, 3, 0.4); gl.position.copy(p); lv(gl); }
  }

  // ----- hooks -----
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; } // a splash lands on a floor, not through it
  fireAt(pos, r) { if (!this.here() || this.hearth.lit) return false; if (pos.distanceTo(this.hearth.top) < 1.6 + r) { this.relight(); return true; } return false; }
  waterAt(pos, r) { if (!this.here() || !this.hearth.lit) return false; if (pos.distanceTo(this.hearth.top) < 1.8 + r) { this.douse(); return true; } return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, h = this.hearth.top, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind;
    if (Math.hypot(h.x - p.x, h.z - p.z) > 18 || Math.abs(h.y - p.y) > 6) return;
    if ((k === 'tide' || k === 'water') && this.hearth.lit) consider(h.clone(), 0.3);
    if ((k === 'ember' || k === 'fire') && !this.hearth.lit) consider(h.clone(), 0.1); }
  douse() { const G = this.G; this.hearth.snuff(); this.douseT = DOUSE_T; sfx('splash'); burst(this.hearth.top.clone(), { n: 30, color: 0xd8e8f0, speed: 4, life: 0.8, size: 0.6, up: 2 }); G.hintOnce('skiln-doused', 'The hearth is out, for now. Take your time.', 6); }
  relight() { const G = this.G; this.douseT = 0; this.hearth.light(G, true); sfx('brazier'); burst(this.hearth.top.clone(), { n: 30, color: 0xff9a50, speed: 5, life: 0.8, size: 0.5, up: 2 }); }

  // ----- each frame -----
  tick(dt) {
    const G = this.G, Sl = this.Sl, p = G.player.pos, y0 = this.y0;
    // the hearth: out for a while after a soaking, then it rekindles; while it burns it bakes soft clay near it
    if (!this.hearth.lit && this.douseT > 0 && (this.douseT -= dt) <= 0) this.relight();
    this.heatGlow.material.opacity = this.hearth.lit ? 0.3 + Math.sin(this.t * 5) * 0.06 : 0;
    { const c = this.colG, near = Math.hypot(c.bed.x - this.hearthAt.x, c.bed.z - this.hearthAt.z) < HEAT_R;
      if (c.soft && c.state === 'up' && c.k >= 1 && near && this.hearth.lit) { c.heat = (c.heat || 0) + dt; const k = Math.min(1, c.heat / HEAT_T); c.mat.color.setHex(0x948f86).lerp(BAKE_C, k * 0.7);
        if (Math.random() < dt * 10 * k) spawn(Sl.mid(c), { x: (Math.random() - 0.5) * 2, y: 2.2, z: (Math.random() - 0.5) * 2 }, { color: 0xd8c8b0, life: 0.9, size: 0.6 });
        if (c.heat > HEAT_T) { c.heat = 0; Sl.bake(c); G.hintOnce('skiln-set', c.lean > 0.7 ? 'The hearth has set it where it leans.' : 'The hearth set it before it reached the floor. Soften it with Tide, or put the fire out first.', 9); } }
      else if (!c.soft || c.state !== 'up') c.heat = 0; }
    // words for each floor
    const near = (q, r, dy = 4) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.colG.bed, 9, 4)) G.hintOnce('skiln-hearth', 'A clay bed by the hearth, under the floor above. The hearth sets soft clay near it in a few breaths: raise a column and lean it quickly, or put the fire out first.', 12);
    if (p.y > y0 + F1 - 0.5 && p.y < y0 + F1 + 2 && near(this.f1, R1 + 1, 3)) G.hintOnce('skiln-f1', 'Terra raises clay on a bed, and whatever stands on the bed with it. Step off before it gives.', 10);
    if (p.y > y0 + F2 - 0.5 && p.y < y0 + F2 + 2 && near(this.f2, R2 + 1, 3)) G.hintOnce('skiln-f2', 'Lean this column onto the chimney. The baked post in its way would stop it short: soften the post and knock it down first.', 10);
  }
  prize() { this.G.ui.hint('A ground pound now sets the ground round you alight.', 7); }
}
