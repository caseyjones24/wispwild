// The Lantern Well: a dungeon that goes down, hanging in the dark under the edge of Hollowmoon. The moon's rule all the
// way: the stairs are ghost slabs, solid only in light.
//   The landing: a lamp hangs in the middle of the well. Throw fire across to it and its light holds the spiral stair; the
//     last steps want the lamp on the next landing, which you light by throwing fire down.
//   The middle landing: a lantern on a rail runs out and down to the deep landing; gust it ahead of you and walk in its light.
//   The deep landing: three lamps, a garrison of gloomwings, and a chest: the Moonlight Lantern. From then on you carry your
//   own light: ghost slabs are solid wherever you stand, on Hollowmoon and down here. And a sun shard.
// State key `well` ({ seen, done }). Its lamps save through `state.moon.lamps` like the bridge lamps.
import * as THREE from 'three';
import { P, groundAt, colliders, MOON } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Gloomwing } from './entities.js';
import { placeNew } from './levels.js';

export class Well {
  constructor(G) {
    this.G = G; const M = G.moon, s = G.scene; G.state.well = G.state.well || {};
    const d = new THREE.Vector3(0.7071, 0, 0.7071), C = M.C.clone().addScaledVector(d, 64); this.C = C; const top = M.cy;
    const lv = (o) => { o.userData.level = 'moon'; s.add(o); return o; };
    this.y1 = top - 14; this.y2 = top - 32; this.y3 = top - 46;
    // the way in: a beam at the edge of the moon, and a landing below it
    { const e = M.C.clone().addScaledVector(d, 39); e.y = groundAt(e.x, e.z, top + 10); const beam = lightBeam(0xc8d8ff, 22, 1); beam.position.copy(e); beam.userData.level = 'moon'; s.add(beam); this.entry = e; }
    const L1 = C.clone().addScaledVector(d, -8).setY(this.y1); M.pad(L1, 4.5); const H = C.clone().setY(this.y1 - 7); M.pad(H, 1.3); this.lamp1 = M.lamp('w1', H, 0.8); // the hanging lamp in the middle of the well: throw fire across to it
    // the spiral: from the landing round and down to the middle landing
    const L2 = C.clone().setY(this.y2); M.pad(L2, 4);
    const sp = []; const n = 14; for (let i = 1; i <= n; i++) { const a = Math.atan2(L1.z - C.z, L1.x - C.x) + i / n * 5.2, r = 8 + Math.sin(i / n * 3.1) * 1.5; sp.push(new THREE.Vector3(C.x + Math.cos(a) * r, this.y1 - (this.y1 - this.y2 - 1) * i / n, C.z + Math.sin(a) * r)); }
    M.slabRun(sp, (i) => Math.atan2(sp[i].x - C.x, sp[i].z - C.z));
    this.lamp2 = M.lamp('w2', L2.clone().add(new THREE.Vector3(1.8, 0, -1.8)), 0.9);
    // the lantern run: out and down to the deep landing
    const L3 = C.clone().addScaledVector(d, 30).setY(this.y3); M.pad(L3, 6);
    { const a = L2.clone().addScaledVector(d, 4), b = L3.clone().addScaledVector(d, -5.5), len = a.distanceTo(b), k = Math.round(len / 2.3), pts = []; for (let i = 0; i <= k; i++) pts.push(a.clone().lerp(b, i / k));
      const set = M.slabRun(pts, () => Math.atan2(d.x, d.z)); const g = lv(new THREE.Group()); g.add(new THREE.Mesh(new THREE.OctahedronGeometry(0.55), new THREE.MeshBasicMaterial({ color: 0xfff0b0 }))); g.add(glowSprite(0xffd080, 5, 0.85));
      const rail = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, len, 4), new THREE.MeshBasicMaterial({ color: 0x6a6a80 }))); rail.position.copy(a.clone().lerp(b, 0.5)).setY((a.y + b.y) / 2 + 4); rail.lookAt(b.x, b.y + 4, b.z); rail.rotateX(Math.PI / 2);
      Object.assign(set, { a, b, dir: d.clone(), len, lantern: { g, t: 0.02, want: 0.02, lit: true } }); this.run = set; }
    // the deep landing: three lamps and the chest
    this.lamps3 = [0, 1, 2].map((i) => { const a = i / 3 * 6.283 + 0.5, q = L3.clone().add(new THREE.Vector3(Math.cos(a) * 4.4, 0, Math.sin(a) * 4.4)); return M.lamp('w3' + i, q, 0.8); });
    this.L3 = L3; this.chest = lv(new THREE.Group()); this.chest.position.copy(L3);
    { const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a5a7a, flatShading: true })), silver = new THREE.MeshLambertMaterial({ color: 0xdfe6ff, emissive: 0x2a3a6a });
      const box = new THREE.Mesh(new THREE.BoxGeometry(1.8, 1, 1.2), wood); box.position.y = 0.5; this.chest.add(box); this.lid = new THREE.Group(); this.lid.position.set(0, 1, -0.6); this.chest.add(this.lid);
      const lid = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.4, 1.2), wood); lid.position.set(0, 0.2, 0.6); this.lid.add(lid); const band = new THREE.Mesh(new THREE.BoxGeometry(1.86, 0.12, 1.26), silver); band.position.set(0, 0.42, 0.6); this.lid.add(band);
      this.glow = glowSprite(0xc8d8ff, 0.01, 0.8); this.glow.position.y = 1.4; this.chest.add(this.glow); colliders.push({ x: L3.x, z: L3.z, r: 1.1, top: L3.y + 1.2 }); this.chest.visible = false; }
    this.guards = []; G.missions.extra('moon', 'well', 'Descend the Lantern Well', () => !!G.state.well.seen);
  }
  restore() { const G = this.G, Ms = G.state.moon; for (const l of [this.lamp1, this.lamp2, ...this.lamps3]) if (Ms.lamps[l.mid]) l.light(G, true); if (G.state.well.done) this.open(true); }
  open(quiet) { const G = this.G; G.state.well.done = 1; this.chest.visible = true; this.lid.rotation.x = -1.8;
    if (quiet) return; sfx('fanfare'); rumble(1, 1, 600); burst(this.chest.position.clone().setY(this.chest.position.y + 1.5), { n: 120, color: 0xc8d8ff, speed: 9, life: 1.4, size: 0.6, up: 4 });
    G.celebrate?.('from the deep chest', 'The Moonlight Lantern', 'You carry your own light now: ghost stairs hold wherever you stand');
    setTimeout(() => G.missions.win('moon', 'well', this.chest.position.clone().add(new THREE.Vector3(0, 0, 2.5))), 10); G.save(); }
  fireAt() { return false; } waterAt() { return false; } gust() {} solidHit() { return false; }
  targets(consider, wantFire) { const G = this.G; if (G.level !== 'moon' || !wantFire) return; const p = G.player.pos; for (const l of [this.lamp1, this.lamp2, ...this.lamps3]) if (!l.lit && Math.abs(l.pos.y - p.y) < 24) consider(l.top, 0.2); }
  interact(pl) { const G = this.G; if (G.level !== 'moon' || G.state.well.done || !this.chest.visible) return null; const c = this.chest.position; if (Math.hypot(pl.x - c.x, pl.z - c.z) > 2.6 || Math.abs(pl.y - c.y) > 2) return null;
    if (this.guards.some((g) => !g.dead)) return { html: 'The chest is sealed while the gloomwings circle', act: () => {} }; return { html: '<span class="btn x">X</span> Open the chest', act: () => this.open() }; }
  update(dt) {
    const G = this.G; if (G.level !== 'moon') return; const p = G.player.pos, W = G.state.well;
    if (!W.seen && p.y < this.y1 + 2 && Math.hypot(p.x - this.C.x, p.z - this.C.z) < 40) { W.seen = 1; G.ui.banner('under the moon', 'The Lantern Well', 'Only what is lit is there'); G.save(); }
    if (!W.done && this.lamps3.every((l) => l.lit) && !this.chest.visible) { this.chest.visible = true; sfx('chime'); G.ui.hint('A chest has risen out of the dark.', 5);
      this.guards = [0, 1, 2].map((i) => { const a = i * 2.1, g = new Gloomwing(this.L3.clone().add(new THREE.Vector3(Math.cos(a) * 5, 3, Math.sin(a) * 5)), G.scene, 'moon'); g.obj.userData.level = 'moon'; placeNew(g.obj); G.gloomlings.push(g); return g; }); }
    this.glow.scale.setScalar(this.chest.visible && !W.done ? 3 + Math.sin(G.time * 3) * 0.5 : 0.01);
  }
}
