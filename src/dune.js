// Dunereach, the eighth world: a desert isle of dunes and quicksand. Its rule is sand.
// Quicksand slows you and swallows you if you stand in it (put back on firm ground, one heart lost). Water firms a patch of
// it for a little while; fire on a wet patch bakes it into glass, which stays for good. Wind moves sand: three gusts blow a
// dune away.
// Three sundials sleep under the sand. North: under a dune. West: on a rock in a quicksand pool. East: on a rock in the
// middle of the wide quicksand lake, reached by a road of glass you make yourself. Fire wakes each dial; three wake the Dune
// Heart (`heart15`). State key `dune` ({ dials: [0/1 x3], mound: gusts so far, glass: [[x, z], ...] }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, DPITS } from './world.js';
import { frondGeo, leafMat } from './flora.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, Gloomshell } from './entities.js';
import { placeNew } from './levels.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), PATCH_R = 2.5, WET_SECS = 12, SINK_SECS = 2.2, MAX_GLASS = 40;

export class Dune {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.dune = st.dune || {}; const D = st.dune; D.dials = D.dials || [0, 0, 0]; D.mound = D.mound || 0; D.glass = D.glass || [];
    const I = this.isl = ISLANDS.find((i) => i.id === 'dune'); this.cy = I.cy;
    const lv = (o) => { o.userData.level = 'dune'; s.add(o); return o; };
    // ----- quicksand pits: a dark swirl you can see coming -----
    this.pits = DPITS.map((d) => { const c = P('dune', d.x, d.z), R = d.r * I.S, g = lv(new THREE.Group()); g.position.set(c.x, c.y + 0.06, c.z);
      const disc = new THREE.Mesh(new THREE.CircleGeometry(R, 40), patchLit(new THREE.MeshLambertMaterial({ color: 0x9a7448 }))); disc.rotation.x = -Math.PI / 2; g.add(disc);
      const sw = new THREE.Group(); g.add(sw); for (let k = 1; k <= 4; k++) { const ring = new THREE.Mesh(new THREE.TorusGeometry(R * k / 4.6, 0.08, 4, 40, 4.6), new THREE.MeshBasicMaterial({ color: 0x6a4a28, transparent: true, opacity: 0.6 })); ring.rotation.x = Math.PI / 2; ring.position.y = 0.02 * k; ring.rotation.z = k; sw.add(ring); }
      return { c, R, g, sw }; });
    this.patchGeo = new THREE.CircleGeometry(PATCH_R, 18); this.patchGeo.rotateX(-Math.PI / 2);
    this.wetM = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a5034 })); this.glassM = new THREE.MeshStandardMaterial({ color: 0xffc070, emissive: 0x6a3a10, roughness: 0.1, metalness: 0.2, transparent: true, opacity: 0.85 });
    this.patches = [];
    // ----- the three sundials -----
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a878, flatShading: true })), dark = patchLit(new THREE.MeshLambertMaterial({ color: 0x7a5a3a, flatShading: true }));
    const SPOTS = [[0, -32], [DPITS[1].x, DPITS[1].z], [DPITS[0].x, DPITS[0].z]];
    this.dials = SPOTS.map(([lx, lz], i) => { const p = P('dune', lx, lz); if (i) { p.y += 1.2; } const g = lv(new THREE.Group()); g.position.copy(p);
      const base = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.8, 1, 10), stone); base.position.y = 0.5; g.add(base); const face = new THREE.Mesh(new THREE.CylinderGeometry(1.35, 1.35, 0.12, 24), dark); face.position.y = 1.05; g.add(face);
      const gn = new THREE.Mesh(new THREE.ConeGeometry(0.5, 1.6, 3), stone); gn.position.set(0, 1.6, 0); gn.rotation.z = 0.5; g.add(gn); const glow = glowSprite(0xffc060, 0.01, 0.9); glow.position.y = 1.8; g.add(glow);
      colliders.push({ x: p.x, z: p.z, r: 1.6, top: p.y + 1.1 }); return { i, pos: p, g, glow, top: p.clone().setY(p.y + 1.4), lit: false, radius: 0, face }; });
    // the rock in the lake that carries the east dial
    for (const d of this.dials.slice(1)) { const rock = lv(new THREE.Mesh(new THREE.CylinderGeometry(3, 3.6, 3, 9), stone)); rock.position.copy(d.pos).setY(d.pos.y - 1.5); G.platforms.push({ x: d.pos.x, z: d.pos.z, r: 3, top: d.pos.y, bottom: d.pos.y - 3, solid: true }); }
    // ----- the north dune over the first dial -----
    { const d = this.dials[0], m = lv(new THREE.Mesh(new THREE.SphereGeometry(6, 18, 10, 0, 6.283, 0, 1.45), patchLit(new THREE.MeshLambertMaterial({ color: 0xe0b878, flatShading: true }))));
      m.position.copy(d.pos).setY(d.pos.y - 1.2); m.scale.y = 0.75; this.mound = { m, plat: { x: d.pos.x, z: d.pos.z, r: 5.4, top: d.pos.y + 3, bottom: d.pos.y - 2, solid: true } }; G.platforms.push(this.mound.plat); }
    // ----- the heart, palms, cacti, bones of old things -----
    this.heart = new Heart(P('dune', 0, 0), s, 1); this.heart.mat.color.setHex(0xffb040);
    const R = mulberry(4040), cactus = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a8a4a, flatShading: true })), trunk = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a6a4a, flatShading: true })), frond = leafMat({ color: 0x7ab04a });
    for (let i = 0; i < 30; i++) { const a = R() * 6.283, dd = 9 + R() * 34, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (DPITS.some((q) => Math.hypot(lx - q.x, lz - q.z) < q.r + 3) || SPOTS.some(([x, z]) => Math.hypot(lx - x, lz - z) < 8) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('dune', lx, lz), g = lv(new THREE.Group()); g.position.copy(p);
      if (i % 3) { const h = 1.6 + R() * 1.4, c = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.4, h, 7), cactus); c.position.y = h / 2; g.add(c); for (const sd of [-1, 1]) if (R() < 0.7) { const arm = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.22, 0.9, 6), cactus); arm.position.set(sd * 0.55, h * 0.6, 0); g.add(arm); const el = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.2, 0.6, 6), cactus); el.rotation.z = Math.PI / 2; el.position.set(sd * 0.35, h * 0.45, 0); g.add(el); } colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + h }); }
      else { const h = 5 + R() * 3, t = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.35, h, 6), trunk); t.position.y = h / 2; t.rotation.z = (R() - 0.5) * 0.3; g.add(t); for (let k = 0; k < 11; k++) { const f = new THREE.Mesh(frondGeo(), frond); f.position.set(-Math.sin(t.rotation.z) * h / 2, h * (0.5 + Math.cos(t.rotation.z) / 2) - 0.1, 0); f.rotation.set(k < 7 ? 0.95 : 0.45, k / 7 * 6.283 + (k > 6 ? 0.5 : 0), 0, 'YXZ'); f.castShadow = true; g.add(f); } colliders.push({ x: p.x, z: p.z, r: 0.4, top: p.y + h }); } }
    // a heart blossom on a stone in the middle of the path's quicksand
    { const Q = G.quests, pit = this.pits[2], p = pit.c.clone().add(new THREE.Vector3(pit.R * 0.55, 0.6, 0)), m = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.1, 1, 8), stone)); m.position.copy(p).setY(p.y - 0.5); G.platforms.push({ x: p.x, z: p.z, r: 0.9, top: p.y, bottom: p.y - 0.4, solid: true });
      Q.blossoms['dune-sink'] = new Blossom('dune-sink', 'dune', p.clone().setY(p.y + 1.3), s); Q.summits.push(new Summit('dune-sink', p, 1)); Q.all = Object.values(Q.blossoms); }
    // the gloom: sandcrawlers
    const foes = [[-12, 22, 0], [14, 24, 0], [-34, -16, 0], [10, -24, 0], [-20, -30, 1], [34, 16, 1]].map(([x, z, k]) => { const g = k ? new Gloomshell(P('dune', x, z), s, 'dune') : new Gloomling(P('dune', x, z), s, 'dune'); g.obj.userData.level = 'dune'; return g; });
    G.gloomlings.push(...foes);
    this.sink = 0; this.safe = null; this.t = 0;
  }
  lights() { return this.dials; }
  restore() { const D = this.G.state.dune; for (const [x, z] of D.glass) this.addPatch(x, z, true, true); this.setMound(D.mound, true); this.dials.forEach((d, i) => { if (D.dials[i]) this.wake(d, true); }); this.heart.setProgress(D.dials.filter(Boolean).length); }
  setMound(n, quiet) { const m = this.mound, k = Math.max(0, 1 - n / 3); m.m.scale.set(k, 0.75 * k, k); m.m.visible = k > 0; m.plat.top = this.dials[0].pos.y + 3 * k; m.plat.r = 5.4 * k; if (k <= 0) { const i = this.G.platforms.indexOf(m.plat); if (i >= 0) this.G.platforms.splice(i, 1); if (!quiet) { this.G.ui.hint('The dune is gone. A sundial was asleep under it.', 6); sfx('chime'); } } }
  pitAt(x, z) { return this.pits.find((p) => Math.hypot(x - p.c.x, z - p.c.z) < p.R) || null; }
  firmAt(x, z) { return this.patches.some((q) => Math.hypot(x - q.x, z - q.z) < PATCH_R); }
  addPatch(x, z, glass, quiet) {
    const pit = this.pitAt(x, z); if (!pit) return null; let q = this.patches.find((o) => Math.hypot(x - o.x, z - o.z) < PATCH_R * 0.6);
    if (!q) { const m = new THREE.Mesh(this.patchGeo, glass ? this.glassM : this.wetM); m.position.set(x, pit.c.y + 0.1, z); m.userData.level = 'dune'; this.G.scene.add(m); if (!quiet) placeNew(m); q = { x, z, m, t: WET_SECS, glass }; this.patches.push(q); }
    else q.t = WET_SECS;
    if (glass && !q.glass) { q.glass = true; q.m.material = this.glassM; } return q;
  }
  wake(d, quiet) { const G = this.G, D = G.state.dune; d.lit = true; d.radius = 15; d.face.material = new THREE.MeshBasicMaterial({ color: 0xffd080 }); D.dials[d.i] = 1;
    if (quiet) return; const n = D.dials.filter(Boolean).length; this.heart.setProgress(n); sfx('brazier'); sfx('heart'); rumble(0.7, 0.6, 300); burst(d.top, { n: 60, color: 0xffc060, speed: 7, life: 1, size: 0.5, up: 3 });
    if (n < 3) { G.ui.banner('a sundial wakes', `${n} of 3`, 'Its shadow points to the heart'); G.ui.objective(`Wake the three sundials of Dunereach &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three wake', 'The Dune Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Dune Heart', 14); } G.save(); }
  // ----- hooks -----
  waterAt(pos, r) { if (this.G.level !== 'dune') return false; const pit = this.pitAt(pos.x, pos.z); if (!pit || pos.y > pit.c.y + 2.5) return false;
    const q = this.addPatch(pos.x, pos.z, false); if (q) { sfx('splash'); burst(v3.set(pos.x, pit.c.y + 0.3, pos.z), { n: 20, color: 0xa08060, speed: 3, life: 0.6, size: 0.4, up: 1 }); this.G.hintOnce('dune-wet', 'Wet sand holds your weight, for a while. Fire bakes it into glass.', 6); } return !!q; }
  fireAt(pos, r) {
    const G = this.G; if (G.level !== 'dune') return false; let hit = false;
    for (const d of this.dials) if (!d.lit && d.top.distanceTo(pos) < r + 1.6 && !(d.i === 0 && G.state.dune.mound < 3)) { this.wake(d); hit = true; }
    for (const q of this.patches) if (!q.glass && Math.hypot(pos.x - q.x, pos.z - q.z) < PATCH_R + r * 0.5 && pos.y < this.cy + 6) { q.glass = true; q.m.material = this.glassM; sfx('ice'); burst(v3.set(q.x, q.m.position.y + 0.2, q.z), { n: 30, color: 0xffc070, speed: 4, life: 0.7, size: 0.45, up: 2 });
      const D = G.state.dune; if (D.glass.length < MAX_GLASS) D.glass.push([+q.x.toFixed(2), +q.z.toFixed(2)]); G.hintOnce('dune-glass', 'Glass! It will not sink again.', 5); G.save(); hit = true; }
    return hit;
  }
  gust(pl, f) { const G = this.G; if (G.level !== 'dune') return; const D = G.state.dune, m = this.mound; if (D.mound >= 3) return; const c = this.dials[0].pos, dx = c.x - pl.pos.x, dz = c.z - pl.pos.z, d = Math.hypot(dx, dz) || 1;
    if (d < 14 && (dx * f.x + dz * f.z) / d > 0.5) { D.mound++; this.setMound(D.mound); sfx('gust'); burst(v3.copy(c).setY(c.y + 2), { n: 60, color: 0xe0c080, speed: 8, life: 1.2, size: 0.6, up: 2 }); G.save(); } }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'dune') return;
    if (wantFire) { for (const d of this.dials) if (!d.lit && !(d.i === 0 && G.state.dune.mound < 3)) consider(d.top, 0.15); } }
  solidHit() { return false; }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; if (G.level !== 'dune') { G.sandMul = 1; return; } const pl = G.player, p = pl.pos;
    for (const pit of this.pits) pit.sw.rotation.y += dt * 0.4;
    for (let i = this.patches.length - 1; i >= 0; i--) { const q = this.patches[i]; if (q.glass) continue; q.t -= dt; q.m.material.opacity = 1; if (q.t <= 0) { G.scene.remove(q.m); this.patches.splice(i, 1); } else q.m.scale.setScalar(q.t < 2 ? 0.6 + q.t * 0.2 : 1); }
    for (const d of this.dials) d.glow.scale.setScalar(d.lit ? 4 + Math.sin(this.t * 3) * 0.3 : 0.01);
    // quicksand
    const pit = this.pitAt(p.x, p.z), inSand = pit && !pl.standingOn && p.y < pit.c.y + 0.4 && !this.firmAt(p.x, p.z);
    if (inSand) { G.sandMul = G.charms?.on('scarab') ? 0.8 : 0.35; this.sink += dt; if (Math.random() < dt * 20) spawn(v3.set(p.x + (Math.random() - 0.5), pit.c.y + 0.2, p.z + (Math.random() - 0.5)), { x: 0, y: 1, z: 0 }, { color: 0xc8a070, life: 0.5, size: 0.35 });
      G.hintOnce('dune-sink', 'Quicksand! Get out, or firm it with water.', 5);
      if (this.sink > SINK_SECS) { this.sink = 0; pl.hurt(p, G); const dest = this.safe || P('dune', 0, 36); pl.teleport(dest.clone().setY(dest.y + 0.3)); pl.vel.set(0, 0, 0); G.ui.flash(0.4, '#e0c080'); G.snapCamera?.(); sfx('fall'); } }
    else { G.sandMul = 1; this.sink = Math.max(0, this.sink - dt * 2); if (pl.grounded && !pit && !pl.standingOn) (this.safe = this.safe || new THREE.Vector3()).copy(p); }
    if (Math.random() < dt * 4) spawn(v3.set(p.x + (Math.random() - 0.5) * 30, p.y + 0.3 + Math.random() * 2, p.z + (Math.random() - 0.5) * 30), { x: 2.5, y: 0.1, z: 0.4 }, { color: 0xe8c890, life: 2, size: 0.2, drag: 0 });
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
