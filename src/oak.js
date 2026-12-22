// The Hollow Oak: Swaybough's dungeon, a great dead oak on an islet east of the forest. Its lianas are Swaybough's own
// (`Sway.liana`), so they keep the forest's rules: Tide grows a liana longer, Ember burns it shorter, you swing on a free one.
//   The ground: a basket hangs from a bough, up at the first floor's rim. Water lowers it to you, two steps; stand in it and
//   fire lifts you back up.
//   The first floor: a brazier under a liana. Its heat keeps the liana shrivelled out of reach (it burns back anything that
//   grows). Put the fire out with Tide (it rekindles after `DOUSE_T`), grow the liana twice, catch it and swing up and over
//   to the second floor.
//   The second floor: three planks hang from the oak's last living bough on lianas of their own, a stair to the top if they
//   hung right. The first and second hang too low (fire lifts them), the third too high (water lowers it). Each is set from
//   the step below it.
//   The top: the broken crown, the garrison, the chest and the Bark Bracers: jump against a trunk, rock or pillar and you
//   cling to it, sliding slowly, and can kick off it any time.
// State key `oak` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn, glowSprite } from './fx.js';
import { Brazier } from './entities.js';

const F1 = 8, F2 = 14, TOP = 22, R1 = 5, R2 = 5, RT = 6, TR = 4.5, DOUSE_T = 16, HEAT_EVERY = 1.2;

export class Oak extends Dungeon {
  constructor(G) {
    super(G, { key: 'oak', isle: 'shoak', home: 'sway', level: 'sway', world: 'sway', short: 'Hollow Oak', title: 'The Hollow Oak', where: 'east of Swaybough', tagline: 'Its lianas still hang',
      mission: 'Reach the crown of the Hollow Oak', hint: 'The Hollow Oak keeps the forest\'s rules: water grows a liana, fire burns it shorter.', stone: 0x6a5a44,
      prize: { name: 'The Bark Bracers', desc: 'Jump against a trunk or a rock and you cling to it, and can kick off any time', color: 0xa8e07a } });
    const W = this.W = G.sway, C = this.C, y0 = this.y0, lv = this.lv;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const barkM = L(0x4e4030), deadM = L(0x6a5a48), mossM = L(0x5a7a3a);
    // a point at (a, b) from the islet's centre: a away from Swaybough, b to the side
    const at = this.at = (a, b, y) => new THREE.Vector3(C.x + this.dir.x * a + this.side.x * b, y, C.z + this.dir.z * a + this.side.z * b);
    this.decks = [];
    const deck = (p, y, r) => { const f = this.floor(p, y, r, 0xa8e07a); this.decks.push({ x: p.x, z: p.z, r, top: y }); return f; };
    const limb = (a, b, r) => W.limb(a, b, r, barkM);

    // ----- the oak: a hollow trunk, dead grey above, its crown broken off at the top -----
    { const prof = [[TR + 2.2, 0], [TR + 0.6, 2.5], [TR, 8], [TR - 0.3, TOP - 3], [TR + 0.4, TOP - 0.8], [RT - 0.2, TOP - 0.6]].map(([r, y]) => new THREE.Vector2(r, y));
      const m = lv(new THREE.Mesh(new THREE.LatheGeometry(prof, 14), barkM)); m.position.copy(at(0, 0, y0)); m.castShadow = m.receiveShadow = true;
      colliders.push({ x: m.position.x, z: m.position.z, r: TR + 0.4, top: y0 + TOP - 0.4 }); /* under the crown's floor, so nobody on it is pushed */
      for (let k = 0; k < 7; k++) { const an = k / 7 * 6.283 + 0.3, r0 = at(0, 0, y0).add(new THREE.Vector3(Math.cos(an) * (TR + 1), 0.4, Math.sin(an) * (TR + 1))), r1 = r0.clone().add(new THREE.Vector3(Math.cos(an) * 4, -0.6, Math.sin(an) * 4)); limb(r0, r1, 0.9); } // roots
      for (let k = 0; k < 9; k++) { const an = k / 9 * 6.283, s = lv(new THREE.Mesh(new THREE.ConeGeometry(0.5, 1.6 + (k % 3) * 0.6, 4), deadM)); s.position.copy(at(0, 0, y0 + TOP + 0.4)).add(new THREE.Vector3(Math.cos(an) * (RT - 0.3), 0, Math.sin(an) * (RT - 0.3))); } // the crown's broken stumps
      const mo = lv(new THREE.Mesh(new THREE.CircleGeometry(1.3, 10), new THREE.MeshBasicMaterial({ color: 0x1a140e }))); const mp = at(-(TR + 0.15), 0, y0 + 1.6); mo.position.copy(mp); mo.lookAt(at(-10, 0, y0 + 1.6)); // a hollow
      for (let k = 0; k < 5; k++) { const p = at(-TR + 0.2, (k - 2) * 1.6, y0 + 4 + k * 3.3), mm = lv(new THREE.Mesh(new THREE.SphereGeometry(0.9, 6, 4), mossM)); mm.position.copy(p); mm.scale.set(1, 0.5, 1); } }

    // ----- the first floor: a shelf of bough on the oak's near side; the basket at its rim -----
    const f1 = this.f1 = at(-9.5, 0, y0 + F1); deck(f1, y0 + F1, R1); limb(at(-TR + 0.4, 0, y0 + F1 - 3.5), at(-9.5, 0, y0 + F1 - 0.6), 1.1);
    { const A = at(-9.5, 6.6, y0 + 17); limb(at(-TR + 0.6, 2.2, y0 + 15.5), A.clone().setY(A.y + 0.4), 0.55); /* the basket's bough */
      this.basket = W.liana('OB', A, 17 - F1 - 1.3 + 0.05, { step: 4, min: 17 - F1 - 1.3 + 0.05, max: 17 - 1.3 + 0.05 + 0.2, basket: true }); }

    // ----- the brazier on the first floor, under a liana from the bough above it -----
    { const bp = this.brazAt = at(-7, -3.3, y0 + F1); const bz = this.braz = new Brazier('oak-braz', bp.clone(), G.scene); bz.obj.userData.level = 'sway'; bz.top.copy(bp).setY(y0 + F1 + 0.9); bz.light(G, true);
      this.heat = glowSprite(0xff7a30, 4, 0.3); this.heat.position.copy(bp).setY(y0 + F1 + 3); lv(this.heat); this.douseT = 0; this.heatT = 0;
      const A = at(-7, -3.3, y0 + 21); limb(at(-TR + 0.5, -1.6, y0 + 19.5), A.clone().setY(A.y + 0.4), 0.6);
      this.vine = W.liana('OV', A, 3, { step: 3, min: 3, max: 9 }); colliders.push({ x: bp.x, z: bp.z, r: 0.7, top: y0 + F1 + 1.1 }); }

    // ----- the second floor: further round, higher, on a bough of its own -----
    const f2 = this.f2 = at(0, -13, y0 + F2); deck(f2, y0 + F2, R2); limb(at(0, -TR + 0.4, y0 + F2 - 4), at(0, -12, y0 + F2 - 0.6), 1.0);

    // ----- the crown: the top, with the chest; the last living bough arcs over the plank stair -----
    const T = this.topAt = at(0, 0, y0 + TOP); deck(T, y0 + TOP, RT);
    this.makeChest(T.clone().addScaledVector(this.dir, 2.2), 0x5a4632, 0xa8e07a); this.beam(T.clone().setY(y0 + TOP + 6), 0xa8e07a);
    const steps = [[6.5, -11.5, F2 - 1, F2 + 2], [9, -8, F2 - 2, F2 + 4], [8.4, -3.2, TOP + 1, F2 + 6]]; // where each plank hangs, where it starts and where the stair needs it
    const BY = TOP + 4; { const pts = [at(4.5, -2.2, y0 + TOP - 1), at(8.8, -2.3, y0 + BY + 0.6), at(9.6, -8, y0 + BY + 0.6), at(6.5, -11.8, y0 + BY + 0.4), at(4.5, -13, y0 + BY - 1.2)]; for (let k = 0; k < pts.length - 1; k++) limb(pts[k], pts[k + 1], 0.5 - k * 0.06);
      for (const p of pts.slice(1, 4)) { const lf = lv(new THREE.Mesh(new THREE.IcosahedronGeometry(2.2, 0), mossM)); lf.position.copy(p).setY(p.y + 1.2); lf.scale.set(1.2, 0.5, 1.2); } }
    this.planks = steps.map(([a, b, from, want], i) => { const A = at(a, b, y0 + BY), nx = steps[Math.min(i + 1, 2)], pv = steps[Math.max(i - 1, 0)], u = at(nx[0], nx[1], 0).sub(at(pv[0], pv[1], 0)).setY(0).normalize();
      const Lf = BY - from - 0.35, Lw = BY - want - 0.35, l = W.liana('OP' + i, A, Lf, { step: 3, min: Math.min(Lf, Lw) - 3, max: Math.max(Lf, Lw) + 3, plank: { u }, fixed: true }); l.want = y0 + want; return l; });
  }

  // ----- hooks -----
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; } // a splash lands on a floor, not through it
  fireAt(pos, r) { if (!this.here() || this.braz.lit) return false; if (pos.distanceTo(this.braz.top) < 1.5 + r) { this.relight(); return true; } return false; }
  waterAt(pos, r) { if (!this.here() || !this.braz.lit) return false; if (pos.distanceTo(this.braz.top) < 1.8 + r) { this.douse(); return true; } return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, h = this.braz.top, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind;
    if (Math.hypot(h.x - p.x, h.z - p.z) > 16 || Math.abs(h.y - p.y) > 5) return;
    if ((k === 'tide' || k === 'water') && this.braz.lit) consider(h.clone(), 0.45); }
  douse() { const G = this.G; this.braz.snuff(); this.douseT = DOUSE_T; sfx('splash'); burst(this.braz.top.clone(), { n: 30, color: 0xd8e8f0, speed: 4, life: 0.8, size: 0.6, up: 2 }); G.hintOnce('oak-doused', 'The brazier is out, for a while. Its heat no longer withers the liana.', 7); }
  relight() { this.douseT = 0; this.braz.light(this.G, true); sfx('brazier'); burst(this.braz.top.clone(), { n: 30, color: 0xff9a50, speed: 5, life: 0.8, size: 0.5, up: 2 }); }

  // ----- each frame -----
  tick(dt) {
    const G = this.G, W = this.W, p = G.player.pos, y0 = this.y0, v = this.vine;
    // the brazier: out for a while after a soaking; while it burns, its heat withers the liana above it, a step at a time
    if (!this.braz.lit && this.douseT > 0 && (this.douseT -= dt) <= 0) this.relight();
    this.heat.material.opacity = this.braz.lit ? 0.28 + Math.sin(this.t * 5) * 0.06 : 0;
    if (this.braz.lit && v.L > v.min + 1e-3) { if ((this.heatT += dt) > HEAT_EVERY) { this.heatT = 0; W.burn(v); if (Math.hypot(p.x - v.T.x, p.z - v.T.z) < 14) G.hintOnce('oak-wither', 'The brazier\'s heat withers the liana as fast as it grows.', 7); } }
    else this.heatT = 0;
    if (this.braz.lit && Math.random() < dt * 6) spawn(this.braz.top.clone().setY(this.braz.top.y + 0.6), { x: (Math.random() - 0.5) * 0.6, y: 3.5, z: (Math.random() - 0.5) * 0.6 }, { color: 0xffc080, life: 1.2, size: 0.4 });
    // words for each floor
    const near = (q, r, dy = 4) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.basket.A, 10, 22) && p.y < y0 + 3) G.hintOnce('oak-basket', 'The basket waits up at the first floor. Water lowers it to you; stand in it, and fire lifts it.', 11);
    if (near(this.f1, R1 + 1, 3)) G.hintOnce('oak-f1', 'A liana hangs over the brazier, withered short by its heat. Put the fire out, then grow it.', 11);
    if (near(this.f2, R2 + 1, 3)) G.hintOnce('oak-f2', 'Three planks hang from the bough, a stair if they hung right. Fire lifts a plank, water lowers it; set each from the one below.', 12);
  }
  prize() { this.G.ui.hint('Jump against a trunk, a rock or a pillar: you cling to it and slide slowly, and a jump kicks off it.', 8); }
}
