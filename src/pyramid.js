// The Glass Pyramid: a dungeon on an islet west of Dunereach, built on its rules: quicksand slows and swallows, water firms
// sand for a while, fire on wet sand makes glass for good, gusts blow sand away.
//   The ground floor: a band of quicksand (Dunereach's own pits, so its rules apply) between you and the pyramid.
//   Up to the first floor: a stair buried under three drifts. Gust each one away.
//   Up to the top: soft sand shelves round the central column crumble underfoot. Water firms one for a while; fire on a
//     wet one bakes it into glass for good.
//   The top: the garrison, and a chest with the Sandstrider Sandals (long jumps go a quarter farther) and a sun shard.
// State key `pyramid` ({ seen, drifts: [..], glass: [..], done }).
import * as THREE from 'three';
import { groundAt, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { burst } from './fx.js';
import { sfx } from './audio.js';
import { Dungeon } from './dungeon.js';

const F1 = 12, F2 = 24, WET_SECS = 12, NSTEP = 9, NSHELF = 6;

export class Pyramid extends Dungeon {
  constructor(G) {
    super(G, { key: 'pyramid', isle: 'dpyr', home: 'dune', level: 'dune', world: 'dune', short: 'pyramid', title: 'The Glass Pyramid', where: 'west of Dunereach', tagline: 'Firm, blow, bake, climb',
      mission: 'Climb the Glass Pyramid', hint: 'Quicksand bars the way. Firm it with water; fire bakes wet sand into glass.', stone: 0xc8a878, prize: { name: 'The Sandstrider Sandals', desc: 'Long jumps carry a quarter farther', color: 0xffc070 } });
    const C = this.C, y0 = this.y0, dir = this.dir, side = this.side, lv = this.lv, S = this.S; S.drifts = S.drifts || [0, 0, 0]; S.glass = S.glass || [];
    const sandM = patchLit(new THREE.MeshLambertMaterial({ color: 0xd8b880, flatShading: true }));
    this.wetM = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true })); this.softM = sandM;
    this.glassM = new THREE.MeshStandardMaterial({ color: 0xffc070, emissive: 0x6a3a10, roughness: 0.1, metalness: 0.2, transparent: true, opacity: 0.85 });
    // the quicksand band: three of Dunereach's pits
    const D = G.dune; this.myPits = [-7.5, 0, 7.5].map((o) => { const c = C.clone().addScaledVector(dir, -6.5).addScaledVector(side, o); c.y = y0; const R = 4.6, g = lv(new THREE.Group()); g.position.set(c.x, c.y + 0.06, c.z);
      const disc = new THREE.Mesh(new THREE.CircleGeometry(R, 32), patchLit(new THREE.MeshLambertMaterial({ color: 0x9a7448 }))); disc.rotation.x = -Math.PI / 2; g.add(disc); const sw = new THREE.Group(); g.add(sw);
      for (let k = 1; k <= 3; k++) { const ring = new THREE.Mesh(new THREE.TorusGeometry(R * k / 3.6, 0.08, 4, 32, 4.6), new THREE.MeshBasicMaterial({ color: 0x6a4a28, transparent: true, opacity: 0.6 })); ring.rotation.x = Math.PI / 2; ring.position.y = 0.02 * k; ring.rotation.z = k; sw.add(ring); }
      const pit = { c, R, g, sw }; D.pits.push(pit); return pit; });
    // the pyramid: floor 1 and the top, a central column between them
    const F = this.F = C.clone().addScaledVector(dir, 2.5); F.y = y0; this.floor(F, y0 + F1, 7, 0xffc070);
    { const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(3, 3.2, F2 - F1, 10), sandM)); col.position.set(F.x, y0 + (F1 + F2) / 2, F.z); col.castShadow = true; col.userData.look = 'brick'; G.platforms.push({ x: F.x, z: F.z, r: 3, top: y0 + F2, bottom: y0 + F1, solid: true }); }
    this.floor(F, y0 + F2, 5.6, 0xffc070); this.beam(F.clone().setY(y0 + F2), 0xffc070); this.makeChest(F.clone().setY(y0 + F2).addScaledVector(dir, 1.6), 0x7a5a3a, 0xffc070);
    for (let k = 0; k < 4; k++) { const an = k / 4 * 6.283 + 0.785, x = F.x + Math.cos(an) * 12.6, z = F.z + Math.sin(an) * 12.6, c = lv(new THREE.Mesh(new THREE.ConeGeometry(1.1, F1 + 3, 4), sandM)); c.position.set(x, y0 + (F1 + 3) / 2, z); colliders.push({ x, z, r: 1.1, top: y0 + F1 + 2 }); }
    // the buried stair: a spiral up the outside of floor 1, three drifts over it
    const a0 = Math.atan2(-dir.z, -dir.x) + 0.5; this.steps = []; const stepM = patchLit(new THREE.MeshLambertMaterial({ color: 0xb89868, flatShading: true }));
    for (let k = 0; k < NSTEP; k++) { const an = a0 + k * 0.36, x = F.x + Math.cos(an) * 8.7, z = F.z + Math.sin(an) * 8.7, y = y0 + 1.3 * (k + 1);
      const m = lv(new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.5, 2.4), stepM)); m.position.set(x, y - 0.25, z); m.rotation.y = -an; m.visible = false; this.steps.push({ m, p: { x, z, r: 1.4, top: y, bottom: y - 0.4, solid: true } }); }
    this.drifts = [0, 1, 2].map((i) => { const mid = this.steps[i * 3 + 1].p, m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1, 0), sandM)); m.scale.set(3.4, 2.4 + i * 1.6, 3.4); m.position.set(mid.x, y0 + (2.4 + i * 1.6) * 0.5, mid.z); m.castShadow = true;
      const col = { x: mid.x, z: mid.z, r: 2.6, top: y0 + 2.4 + i * 3.2, bottom: y0 - 1 }; colliders.push(col); return { i, m, col, at: new THREE.Vector3(mid.x, y0 + 1, mid.z) }; });
    // soft shelves spiralling up the column
    this.shelves = []; for (let k = 0; k < NSHELF; k++) { const an = a0 + Math.PI + k * 0.62, x = F.x + Math.cos(an) * 4.5, z = F.z + Math.sin(an) * 4.5, y = y0 + F1 + 1.75 * (k + 1);
      const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.2, 0.5, 8), sandM)); m.position.set(x, y - 0.25, z); this.shelves.push({ k, m, at: new THREE.Vector3(x, y, z), t: 0, glass: false, p: { x, z, r: 1.4, top: y, bottom: y - 0.4, solid: true } }); }
  }
  prize() {}
  restoreMore() { const S = this.S; S.drifts.forEach((v, i) => { if (v) this.blow(this.drifts[i], true); }); for (const k of S.glass) this.bake(this.shelves[k], true);
    const D = this.G.dune; for (const [x, z] of this.G.state.dune.glass || []) if (this.myPits.some((pt) => Math.hypot(x - pt.c.x, z - pt.c.z) < pt.R) && !D.patches.some((q) => Math.hypot(x - q.x, z - q.z) < 0.5)) D.addPatch(x, z, true, true); }
  blow(d, quiet) { this.S.drifts[d.i] = 1; d.m.visible = false; const i = colliders.indexOf(d.col); if (i >= 0) colliders.splice(i, 1); for (const s of this.steps.slice(d.i * 3, d.i * 3 + 3)) { s.m.visible = true; if (!this.G.platforms.includes(s.p)) this.G.platforms.push(s.p); }
    if (quiet) return; sfx('gust'); burst(d.at.clone().setY(d.at.y + 1.5), { n: 60, color: 0xe0c080, speed: 8, life: 1.2, size: 0.6, up: 2 }); const n = this.S.drifts.filter(Boolean).length; this.G.ui.hint(n < 3 ? `The drift blows away. ${n} of 3.` : 'The stair is clear.', 3); this.G.save(); }
  setShelf(s, on) { const i = this.G.platforms.indexOf(s.p); if (on && i < 0) this.G.platforms.push(s.p); if (!on && i >= 0) this.G.platforms.splice(i, 1); }
  bake(s, quiet) { s.glass = true; s.m.material = this.glassM; this.setShelf(s, true); if (!this.S.glass.includes(s.k)) this.S.glass.push(s.k); if (quiet) return; sfx('ice'); burst(s.at, { n: 30, color: 0xffc070, speed: 4, life: 0.7, size: 0.45, up: 2 }); this.G.hintOnce('pyr-glass', 'Glass! This shelf will hold for good.', 5); this.G.save(); }
  waterAt(pos, r) { if (!this.here()) return false; let hit = false; for (const s of this.shelves) if (!s.glass && pos.distanceTo(s.at) < r + 1.8) { if (s.t <= 0) sfx('splash'); s.t = WET_SECS; s.m.material = this.wetM; this.setShelf(s, true); hit = true; }
    if (hit) this.G.hintOnce('pyr-wet', 'Wet sand holds, for a while. Fire bakes it into glass.', 6); return hit; }
  fireAt(pos, r) { if (!this.here()) return false; let hit = false; for (const s of this.shelves) if (!s.glass && s.t > 0 && pos.distanceTo(s.at) < r + 1.8) { this.bake(s); hit = true; } return hit; }
  gust(pl, f) { if (!this.here()) return; for (const d of this.drifts) { if (this.S.drifts[d.i]) continue; const dx = d.at.x - pl.pos.x, dz = d.at.z - pl.pos.z, dd = Math.hypot(dx, dz); if (dd < 11 && Math.abs(d.at.y - pl.pos.y) < 8 && (dd < 3.5 || (dx * f.x + dz * f.z) / dd > 0.6)) { this.blow(d); return; } } }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const p = this.G.player.pos; if (Math.hypot(p.x - this.C.x, p.z - this.C.z) > 30) return;
    if (wantWater) for (const s of this.shelves) if (!s.glass && s.t <= 0 && s.at.y > p.y - 1 && s.at.y < p.y + 4) consider(s.at, 0.2);
    if (wantFire) for (const s of this.shelves) if (!s.glass && s.t > 0 && Math.abs(s.at.y - p.y) < 4) consider(s.at, 0.25);
    if (!wantFire && !wantWater) for (const d of this.drifts) if (!this.S.drifts[d.i]) consider(d.at, 0.15); }
  tick(dt) { for (const s of this.shelves) if (!s.glass && s.t > 0) { s.t -= dt; if (s.t <= 0) { s.m.material = this.softM; this.setShelf(s, false); sfx('pop', 0.4); } else s.m.position.y = s.at.y - 0.25 - (s.t < 2 ? (2 - s.t) * 0.05 : 0); } }
}
