// Capwood, the twelfth world: a dark wood of giant mushrooms. Its rule: a mushroom cap is a trampoline whose size the
// spells change. Tide grows it one size (a higher bounce), ember shrinks it one size, a gust tilts it the way you gusted
// so it throws you that way too. A puffcap (grey, soft) never bounces: it only grows and shrinks.
// Three glowcaps light when you ground-pound them:
//   East, on a mesa: grow the mushroom at its foot to full size and bounce up.
//   West, on an islet across the gap: grow the edge mushroom to full size and gust it towards the islet: it throws you across.
//   North, inside a ring of tall stones: a puffcap fills the only gap; burn it small, step over, then bounce onto the
//     ledge and grow the bud on the ledge from nothing to bounce onto the pillar.
// The three glowcaps ready the Cap Heart (`heart19`). State key `cap` ({ lamps: [..], sizes: [..], dirs: [..] }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS } from './world.js';
import { capGeo, gillGeo } from './flora.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const H = [0.5, 1.6, 2.6, 3.6], CR = [0.5, 1.3, 1.8, 2.3], B = [0, 16, 21, 26], FLING = 15;
const CAPCOL = [0xc05a8a, 0xd06a6a, 0xd89a4a, 0x8a5ad0]; // by spot: the caps differ a little
const v3 = new THREE.Vector3();

export class Cap {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.cap = st.cap || {}; const S = st.cap; S.lamps = S.lamps || [0, 0, 0]; S.sizes = S.sizes || []; S.dirs = S.dirs || [];
    this.C = P('cap', 0, 0); this.t = 0; this.shrooms = []; this.chain = new Set();
    const lv = this.lv = (o) => { o.userData.level = 'cap'; s.add(o); return o; };
    this.stalkM = patchLit(new THREE.MeshLambertMaterial({ color: 0xe8dcc8, flatShading: true })); this.rockM = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a4250, flatShading: true }));
    const W = (a, dx, dz) => a.clone().add(new THREE.Vector3(dx, 0, dz)), snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; };
    // ----- east: a mesa with a mushroom at its foot -----
    const E = P('cap', 30, 0), eTop = this.pillar(E, 6, 9.5, this.rockM);
    this.addShroom(snap(W(E, -7.4, 0)), 1);
    // ----- west: the islet and the edge mushroom -----
    const isl = ISLANDS.find((i) => i.id === 'capW'), wTop = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz));
    this.addShroom(snap(P('cap', -41, 0)), 1);
    // ----- north: the ring of stones, the puffcap in its gap, the ledge, the bud, the pillar -----
    const Q = P('cap', 0, -32); // the ledge, the ring's centre
    for (let k = 0; k < 18; k++) { const a = k / 18 * 6.283; if (Math.abs(Math.atan2(Math.sin(a - Math.PI / 2), Math.cos(a - Math.PI / 2))) < 0.2) continue; // the gap faces south
      const p = snap(W(Q, Math.cos(a) * 9, Math.sin(a) * 9)), m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.8, 20, 7), this.rockM)); m.position.copy(p).setY(p.y + 8); m.castShadow = true; colliders.push({ x: p.x, z: p.z, r: 1.7, top: p.y + 18 }); }
    const ledge = this.pillar(Q, 3, 8, this.rockM);
    this.puff = this.addShroom(snap(W(Q, 0, 9)), 3, { puff: true });
    this.addShroom(snap(W(Q, 2.6, 3.2)), 3); // on the ground inside the ring, by the ledge
    const NP = W(Q, 0, -5.6); NP.y = Q.y; snap(NP); const nTop = this.pillar(NP, 2.4, 15, this.rockM);
    this.addShroom(W(ledge, 0, -1.6).setY(ledge.y), 0, { onLedge: true });
    // ----- the three glowcaps -----
    this.lamps = [eTop, wTop, nTop].map((p, i) => { const g = lv(new THREE.Group()); g.position.copy(p); const stalk = new THREE.Mesh(new THREE.CylinderGeometry(0.35, 0.5, 1.4, 8), this.stalkM); stalk.position.y = 0.7; g.add(stalk);
      const capM = new THREE.MeshLambertMaterial({ color: 0x4a5a6a, emissive: 0x0a0e14 }), cap = new THREE.Mesh(new THREE.SphereGeometry(1.2, 14, 8, 0, 6.283, 0, Math.PI / 2), capM); cap.position.y = 1.3; cap.scale.y = 0.6; g.add(cap);
      const glow = glowSprite(0x9affd0, 0.01, 0.95); glow.position.y = 1.8; g.add(glow); const beam = lightBeam(0x9affd0, 40, 1); beam.position.copy(p); beam.visible = false; lv(beam);
      G.platforms.push({ x: p.x, z: p.z, r: 1.2, top: p.y + 2, bottom: p.y + 1.6, solid: true });
      return { i, pos: p, top: p.clone().setY(p.y + 2), g, cap, capM, glow, beam, lit: false, radius: 0 }; });
    // ----- the heart, the blossom, scatter, foes -----
    this.heart = new Heart(P('cap', 0, 0), s, 1); this.heart.mat.color.setHex(0xd8a0ff);
    { const BP = P('cap', -16, 18), bTop = this.pillar(BP, 2, 11, this.rockM); this.addShroom(snap(W(BP, 3.6, 0)), 3); const Qs = G.quests; Qs.blossoms['cap-high'] = new Blossom('cap-high', 'cap', bTop.clone().setY(bTop.y + 1.3), s); Qs.summits.push(new Summit('cap-high', bTop, 1.6)); Qs.all = Object.values(Qs.blossoms); }
    const R = mulberry(2323), keep = [[30, 0], [-41, 0], [0, -32], [-16, 18], [25, 0]];
    for (let i = 0; i < 40; i++) { const a = R() * 6.283, dd = 9 + R() * 34, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 9) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('cap', lx, lz), h = 2 + R() * 5, sc = 1 + R() * 1.6, g = lv(new THREE.Group()); g.position.copy(p); const st2 = new THREE.Mesh(new THREE.CylinderGeometry(0.25 * sc, 0.35 * sc, h, 7), this.stalkM); st2.position.y = h / 2; g.add(st2);
      const cp = this.capOn(CAPCOL[i % 4], i); cp.position.y = h; cp.scale.set(1.15 * sc, 0.68 * sc, 1.15 * sc); cp.rotation.set(Math.sin(i * 2.1) * 0.12, i, Math.cos(i * 1.7) * 0.12); st2.castShadow = true; g.add(cp);
      colliders.push({ x: p.x, z: p.z, r: 0.35 * sc + 0.2, top: p.y + h }); }
    const foes = [[16, 22, 0], [-20, 10, 0], [20, -16, 1], [-24, -14, 1], [10, -10, 0], [36, 14, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('cap', x, z, 3), s, 'cap') : new Gloomling(P('cap', x, z), s, 'cap'); g.obj.userData.level = 'cap'; return g; });
    G.gloomlings.push(...foes);
  }
  pillar(p, r, h, mat) { const G = this.G, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.2, h + 3, 9), mat)); m.position.copy(p).setY(p.y + (h - 3) / 2); m.castShadow = true;
    G.platforms.push({ x: p.x, z: p.z, r, top: p.y + h, bottom: p.y - 3, solid: true }); colliders.push({ x: p.x, z: p.z, r, top: p.y + h, camOnly: true }); return p.clone().setY(p.y + h); }
  // the cap itself: a smooth dome that curls under at the rim, pale gills below, raised spots
  capOn(color, i) { const m = new THREE.Mesh(capGeo(), patchLit(new THREE.MeshLambertMaterial({ color, vertexColors: true }))); m.castShadow = true; this.gillM ??= patchLit(new THREE.MeshLambertMaterial({ color: 0xf0dcc4, vertexColors: true, side: THREE.DoubleSide })); m.add(new THREE.Mesh(gillGeo(), this.gillM));
    this.spotM ??= patchLit(new THREE.MeshLambertMaterial({ color: 0xf8eede, emissive: 0x2a2620 })); m.add(new THREE.Mesh(spotGeo(i % 6), this.spotM)); return m; }
  // a mushroom; the Capwood dungeon and the folk can add their own the same way (saved by index after these)
  addShroom(base, size, o = {}) {
    const G = this.G, S = G.state.cap, i = this.shrooms.length, g = this.lv(new THREE.Group()); g.position.copy(base);
    const stalk = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.42, 1, 8), this.stalkM); g.add(stalk);
    const cap = this.capOn(o.puff ? 0x8a8a90 : CAPCOL[i % 4], i); g.add(cap);
    const arrow = new THREE.Mesh(new THREE.ConeGeometry(0.3, 0.9, 4), new THREE.MeshBasicMaterial({ color: 0x9ae8ff })); arrow.visible = false; g.add(arrow);
    const col = { x: base.x, z: base.z, r: 0.5, top: base.y - 5, bottom: base.y - 1 }; colliders.push(col);
    const m = { i, base, g, stalk, cap, arrow, col, puff: !!o.puff, size: S.sizes[i] ?? size, dir: null, shown: -1, k: 0,
      plat: { x: base.x, z: base.z, r: 1, top: base.y, bottom: base.y - 0.4, solid: false, bounce: 0 } };
    if (S.dirs[i]) m.dir = new THREE.Vector3(S.dirs[i][0], 0, S.dirs[i][1]); G.platforms.push(m.plat); this.shrooms.push(m); this.shape(m, true); return m; }
  shape(m, now) { const s = m.size, G = this.G; m.shown = now ? s : m.shown; const tilt = m.dir && !m.puff;
    Object.assign(m.plat, { r: CR[s] * 0.92, top: m.base.y + H[s] + CR[s] * 0.35, solid: s > 0, bounce: m.puff ? 0 : B[s], fling: tilt && s > 0 ? { x: m.dir.x * (5 + 3.5 * s), z: m.dir.z * (5 + 3.5 * s), up: 0.6 } : null }); m.plat.bottom = m.plat.top - 0.4;
    m.col.r = m.puff ? CR[s] : 0.42; m.col.top = m.puff && s >= 2 ? m.plat.top - 0.2 : m.base.y + H[s] - 0.2;
    m.arrow.visible = !!tilt && s > 0; if (m.arrow.visible) { m.arrow.position.set(m.dir.x * (CR[s] + 0.6), H[s] + 0.5, m.dir.z * (CR[s] + 0.6)); m.arrow.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), m.dir); }
    G.state.cap.sizes[m.i] = s; G.state.cap.dirs[m.i] = m.dir ? [+m.dir.x.toFixed(3), +m.dir.z.toFixed(3)] : null; }
  grow(m, d) { const was = m.size; m.size = Math.max(0, Math.min(3, m.size + d)); if (m.size === was) return false; if (m.size === 0 && m.dir) { m.dir = null; if (this.G.state.sporeway) this.G.state.sporeway.straight = 1; } this.shape(m); const at = m.base.clone().setY(m.base.y + H[m.size]);
    sfx(d > 0 ? 'tide' : 'burn'); burst(at, { n: 26, color: d > 0 ? 0x9ad0ff : 0xff8a40, speed: 4, life: 0.6, size: 0.45, up: 2 });
    this.G.hintOnce(d > 0 ? 'cap-grow' : 'cap-shrink', d > 0 ? 'Water makes a cap grow: the bigger it is, the higher it throws you.' : 'Fire shrinks a cap.', 6); this.G.save(); return true; }
  capAt(m) { return m.base.clone().setY(m.base.y + H[m.size] + 0.4); }
  lights() { return this.lamps; }
  restore() { const S = this.G.state.cap; this.lamps.forEach((l, i) => { if (S.lamps[i]) this.lightLamp(l, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  lightLamp(l, quiet) { const G = this.G, S = G.state.cap; if (l.lit) return; l.lit = true; l.radius = 15; l.capM.color.setHex(0x9affd0); l.capM.emissive.setHex(0x2a8a60); l.beam.visible = true; S.lamps[l.i] = 1;
    if (quiet) return; const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.7, 300); burst(l.top, { n: 70, color: 0x9affd0, speed: 8, life: 1, size: 0.5, up: 3 });
    if (n < 3) { G.ui.banner('a glowcap shines', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three glowcaps of Capwood &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three shine', 'The Cap Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Cap Heart', 14); } G.save(); }
  // ----- hooks -----
  fireAt(pos, r) { if (this.G.level !== 'cap') return false; let hit = false; for (const m of this.shrooms) if (this.capAt(m).distanceTo(pos) < r + CR[m.size] + 0.6) { this.grow(m, -1); hit = true; }
    for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.4) { hit = true; this.G.hintOnce('cap-glow', 'A glowcap. It lights when you ground-pound it: jump on top and press dodge in the air.', 7); }
    return hit; }
  waterAt(pos, r) { if (this.G.level !== 'cap') return false; let hit = false; for (const m of this.shrooms) if (this.capAt(m).distanceTo(pos) < r + CR[m.size] + 0.6) { this.grow(m, 1); hit = true; } return hit; }
  gust(pl, f) { if (this.G.level !== 'cap') return; for (const m of this.shrooms) { if (m.puff || m.size === 0) continue; const q = this.capAt(m), dx = q.x - pl.pos.x, dz = q.z - pl.pos.z, d = Math.hypot(dx, dz);
    if (d < 9 && Math.abs(q.y - pl.pos.y - 1) < 4 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.6)) { m.dir = new THREE.Vector3(f.x, 0, f.z).normalize(); this.shape(m); sfx('gust'); burst(q, { n: 20, color: 0x9ae8ff, speed: 5, life: 0.5, size: 0.4 }); this.G.hintOnce('cap-tilt', 'The gust tilted the cap: now it throws you that way. The bigger the cap, the further it throws.', 6); this.G.save(); } } }
  pound(p) { if (this.G.level !== 'cap') return; for (const l of this.lamps) if (!l.lit && Math.hypot(p.x - l.pos.x, p.z - l.pos.z) < 2 && Math.abs(p.y - l.top.y) < 1.2) this.lightLamp(l); }
  targets(consider, wantFire, wantWater) { if (this.G.level !== 'cap') return; const p = this.G.player.pos;
    for (const m of this.shrooms) { const q = this.capAt(m); if (Math.abs(q.y - p.y) > 7) continue; if (wantWater && m.size < 3) consider(q, 0.12); if (wantFire && m.size > 0 && m.puff) consider(q, 0.15); } }
  solidHit() { return false; }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G);
    if (G.charms?.on('spore')) { const pl = G.player, p = pl.pos; if (pl.vel.y < -2 && !pl.grounded) for (const g of G.gloomlings) { if (g.dead || g.boss) continue; const dy = p.y - g.pos.y; if (Math.hypot(p.x - g.pos.x, p.z - g.pos.z) < 1.3 && dy > 0.4 && dy < 1.9) { // the Spore charm: a stomp
      g.damage(1, g.pos.clone(), G, 1); if (!g.dead) { g.stun = Math.max(g.stun || 0, 1.2); } pl.vel.y = 15; pl.launched = true; pl.airDodged = false; sfx('pop'); burst(p, { n: 16, color: 0xd8a0ff, speed: 4, life: 0.4, size: 0.4, flat: true }); break; } } }
    if (G.level !== 'cap') return;
    { const pl = G.player; for (const m of this.shrooms) { if (m.plat.bounceT > 0.3 && !m.counted) { m.counted = true; this.chain.add(m.i); } if (m.plat.bounceT > 0) m.plat.bounceT -= dt; else m.counted = false; }
      if (pl.grounded && !(pl.standingOn && this.shrooms.some((m) => m.plat === pl.standingOn))) this.chain.clear(); } // the feat: three different caps without touching the ground
    for (const m of this.shrooms) { // ease the look towards the size; the platform changes at once
      m.k += (m.size - m.k) * Math.min(1, dt * 6); const s = m.k, h = 0.5 + s * 1.033, cr = 0.5 + s * 0.6; m.stalk.scale.set(0.6 + s * 0.3, h, 0.6 + s * 0.3); m.stalk.position.y = h / 2; m.cap.scale.set(cr, cr * 0.55, cr); m.cap.position.y = h;
      const sq = m.plat.bounceT > 0 ? 0.8 : 1; m.cap.scale.y *= sq; }
    for (const l of this.lamps) { l.glow.scale.setScalar(l.lit ? 4 + Math.sin(this.t * 3 + l.i) * 0.4 : 0.01); }
    if (Math.random() < dt * 6) { const a = Math.random() * 6.283, d = Math.random() * 30, p = G.player.pos; spawn(v3.set(p.x + Math.cos(a) * d, p.y + 1 + Math.random() * 6, p.z + Math.sin(a) * d), { x: 0, y: 0.4, z: 0 }, { color: 0xc8a0ff, life: 2.5, size: 0.18 }); } // spores
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

// the pale spots of a cap, as one shape (six patterns, shared)
const SPOTS = []; function spotGeo(i) { if (SPOTS[i]) return SPOTS[i]; const o = new THREE.Object3D(), base = new THREE.SphereGeometry(1, 10, 6), pos = [], nor = [], idx = [];
  for (let k = 0; k < 9; k++) { const a = k * 2.4 + i, t = 0.16 + Math.sqrt(k / 9) * 0.68, y = Math.sqrt(Math.max(0, 1 - t * t * 0.99)) * 0.985, s = 0.07 + ((k * 7 + i) % 4) * 0.028, b = pos.length / 3; o.position.set(Math.cos(a) * t, y, Math.sin(a) * t); o.lookAt(Math.cos(a) * t * 2, y * 2, Math.sin(a) * t * 2); o.scale.set(s, s, 0.035); o.updateMatrix(); const g = base.clone().applyMatrix4(o.matrix); pos.push(...g.attributes.position.array); nor.push(...g.attributes.normal.array); for (const j of g.index.array) idx.push(b + j); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(nor, 3)); g.setIndex(idx); return SPOTS[i] = g; }
