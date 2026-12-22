// Bubblemere, the thirteenth world: a shallow sea of sand bars and coral. Its rule: tide on an anemone blows a bubble
// you can stand on. A bubble rises to the height of its anemone (`h`), hovers there, and pops after LIFE seconds.
// A gust pushes a bubble the way you gust (from on top it sails the one you ride), fire pops it, kelp pops it.
// Three pearl lamps (ember lights them) ready the Bubble Heart (`heart20`):
//   East, on a sea stack: ride a bubble up and step off.
//   West, on the islet `bubW` across open water: ride a bubble up, then gust it across from on top.
//   North, on a pillar: a kelp canopy over the anemone pops every bubble; burn the kelp first.
// State key `bub` ({ lamps: [..], kelp }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const RISE = 4.5, LIFE = 18, BR = 1.7, PUSH = 6, DRAG = 0.45;
const v3 = new THREE.Vector3();

export class Bub {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.bub = st.bub || {}; const S = st.bub; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.wells = []; this.bubbles = [];
    const lv = this.lv = (o) => { o.userData.level = 'bub'; s.add(o); return o; };
    this.rockM = patchLit(new THREE.MeshLambertMaterial({ color: 0x5a8a8e, flatShading: true })); this.coralM = patchLit(new THREE.MeshLambertMaterial({ color: 0xe07a8a, flatShading: true }));
    this.bubM = new THREE.MeshLambertMaterial({ color: 0xc8f4ff, emissive: 0x2a6a80, transparent: true, opacity: 0.38, depthWrite: false });
    const W = (a, dx, dz) => a.clone().add(new THREE.Vector3(dx, 0, dz)), snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; };
    // ----- east: a sea stack -----
    const E = P('bub', 30, 4), eTop = this.pillar(E, 3.2, 15);
    this.addWell(snap(W(E, -6.5, 0)), 17);
    // ----- west: the islet and the edge anemone -----
    const isl = ISLANDS.find((i) => i.id === 'bubW'), wTop = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz));
    this.addWell(snap(P('bub', -38, 0)), isl.cy - BUB_Y(this) + 2.4);
    // ----- north: the pillar, its anemone and the kelp canopy over it -----
    const NP = P('bub', 0, -32), nTop = this.pillar(NP, 2.4, 22), nw = this.addWell(snap(W(NP, 4.2, 0)), 24);
    this.kelp = this.makeKelp(W(nw.pos, 0, 0).setY(nw.pos.y + 8));
    // ----- a second stack with the heart blossom -----
    { const BP = P('bub', -14, 22), bTop = this.pillar(BP, 2, 19); this.addWell(snap(W(BP, 4, 0)), 21); const Qs = G.quests; Qs.blossoms['bub-high'] = new Blossom('bub-high', 'bub', bTop.clone().setY(bTop.y + 1.3), s); Qs.summits.push(new Summit('bub-high', bTop, 1.6)); Qs.all = Object.values(Qs.blossoms); }
    // ----- the three pearl lamps -----
    this.lamps = [eTop, wTop, nTop].map((p, i) => { const b = new Brazier('bub' + i, p, s); b.pearl = i; b.obj.userData.level = 'bub'; return b; });
    this.lampIx = new Map(this.lamps.map((b, i) => [b, i]));
    // ----- the heart, scatter, foes -----
    this.heart = new Heart(P('bub', 0, 0), s, 1); this.heart.mat.color.setHex(0x9ae8ff);
    const R = mulberry(2501), keep = [[30, 4], [-38, 0], [0, -32], [-14, 22], [0, 0]];
    for (let i = 0; i < 36; i++) { const a = R() * 6.283, dd = 8 + R() * 34, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd; if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 8) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('bub', lx, lz), g = lv(new THREE.Group()); g.position.copy(p); const n = 3 + Math.floor(R() * 4), sc = 0.6 + R() * 0.9;
      for (let k = 0; k < n; k++) { const h = (1 + R() * 2.4) * sc, c = new THREE.Mesh(new THREE.CylinderGeometry(0.08 * sc, 0.22 * sc, h, 5), this.coralM); const an = R() * 6.283; c.position.set(Math.cos(an) * 0.4 * sc, h / 2, Math.sin(an) * 0.4 * sc); c.rotation.set(R() * 0.6 - 0.3, 0, R() * 0.6 - 0.3); g.add(c); } }
    const foes = [[16, 22, 0], [-22, 10, 0], [20, -16, 1], [-24, -16, 1], [10, -12, 0], [36, 16, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('bub', x, z, 3), s, 'bub') : new Gloomling(P('bub', x, z), s, 'bub'); g.obj.userData.level = 'bub'; return g; });
    G.gloomlings.push(...foes);
  }
  pillar(p, r, h) { const G = this.G, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r * 0.85, r * 1.2, h + 3, 9), this.rockM)); m.position.copy(p).setY(p.y + (h - 3) / 2); m.castShadow = true;
    G.platforms.push({ x: p.x, z: p.z, r, top: p.y + h, bottom: p.y - 3, solid: true }); colliders.push({ x: p.x, z: p.z, r, top: p.y + h, camOnly: true }); return p.clone().setY(p.y + h); }
  // an anemone: tide makes it blow a bubble that rises `h` above it. The Bubblemere dungeon adds its own the same way.
  addWell(pos, h) { const g = this.lv(new THREE.Group()); g.position.copy(pos); const base = new THREE.Mesh(new THREE.CylinderGeometry(0.7, 1, 0.8, 10), this.coralM); base.position.y = 0.4; g.add(base);
    const arms = []; for (let k = 0; k < 9; k++) { const a = k / 9 * 6.283, c = new THREE.Mesh(new THREE.ConeGeometry(0.14, 1.1, 5), new THREE.MeshLambertMaterial({ color: 0xffa8c0, emissive: 0x3a1020 })); c.position.set(Math.cos(a) * 0.55, 1.2, Math.sin(a) * 0.55); c.rotation.set(Math.sin(a) * 0.5, 0, -Math.cos(a) * 0.5); g.add(c); arms.push(c); }
    colliders.push({ x: pos.x, z: pos.z, r: 0.8, top: pos.y + 0.8 }); const w = { pos, h, g, arms, bubble: null, puff: 0 }; this.wells.push(w); return w; }
  makeKelp(at) { const G = this.G, g = this.lv(new THREE.Group()); g.position.copy(at); const km = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a8a4a, flatShading: true }));
    const d = new THREE.Mesh(new THREE.CylinderGeometry(3.4, 3, 0.5, 12), km); g.add(d); for (let k = 0; k < 14; k++) { const a = k * 2.4, r = 0.6 + (k % 4) * 0.8, c = new THREE.Mesh(new THREE.ConeGeometry(0.25, 2.4, 5), km); c.position.set(Math.cos(a) * r, -1.3, Math.sin(a) * r); c.rotation.x = Math.PI; g.add(c); }
    const k = { pos: at.clone(), g, burnt: !!G.state.bub.kelp }; g.visible = !k.burnt; return k; }
  // ----- bubbles -----
  blow(w) { if (w.bubble) this.pop(w.bubble, true); const G = this.G, pos = w.pos.clone().setY(w.pos.y + 1.6 + BR), mesh = this.lv(new THREE.Mesh(new THREE.SphereGeometry(BR, 20, 14), this.bubM)); mesh.position.copy(pos);
    const glow = glowSprite(0x9ae8ff, 2.4, 0.35); mesh.add(glow); const b = { w, pos, vel: new THREE.Vector3(), life: LIFE, mesh, plat: { x: pos.x, z: pos.z, r: BR * 0.8, top: pos.y + BR * 0.8, bottom: pos.y + BR * 0.4, solid: true } };
    G.platforms.push(b.plat); this.bubbles.push(b); w.bubble = b; w.puff = 0.4; sfx('pop'); burst(pos, { n: 16, color: 0xc8f4ff, speed: 3, life: 0.5, size: 0.35 }); G.hintOnce('bub-ride', 'A bubble! Stand on it and it carries you up. A gust pushes it, even from on top.', 7); return b; }
  pop(b, quiet) { const G = this.G, i = this.bubbles.indexOf(b); if (i < 0) return; this.bubbles.splice(i, 1); b.w.bubble = null; G.scene.remove(b.mesh); b.mesh.geometry.dispose(); const k = G.platforms.indexOf(b.plat); if (k >= 0) G.platforms.splice(k, 1);
    if (!quiet) { sfx('pop'); burst(b.pos, { n: 30, color: 0xc8f4ff, speed: 5, life: 0.5, size: 0.4 }); } }
  lights() { return this.lamps; }
  restore() { const S = this.G.state.bub; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.light(this.G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  lit(l) { const G = this.G, S = G.state.bub, i = this.lampIx.get(l); if (S.lamps[i]) return; S.lamps[i] = 1; const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.7, 300);
    if (n < 3) { G.ui.banner('a pearl lamp shines', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three pearl lamps of Bubblemere &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three shine', 'The Bubble Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Bubble Heart', 14); } G.save(); }
  // ----- hooks -----
  fireAt(pos, r) { if (this.G.level !== 'bub') return false; let hit = false;
    for (const b of [...this.bubbles]) if (b.pos.distanceTo(pos) < r + BR + 0.3) { this.pop(b); hit = true; }
    if (!this.kelp.burnt && Math.hypot(pos.x - this.kelp.pos.x, pos.z - this.kelp.pos.z) < 3.4 + r && Math.abs(pos.y - this.kelp.pos.y) < 3 + r) { this.kelp.burnt = true; this.kelp.g.visible = false; this.G.state.bub.kelp = 1; sfx('burn'); burst(this.kelp.pos, { n: 60, color: 0xff8a40, speed: 6, life: 0.8, size: 0.5, up: 2 }); this.G.save(); hit = true; }
    for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.6) { l.light(this.G, true); l.grow = 0; sfx('brazier'); burst(l.top, { n: 50, color: 0xffb060, speed: 8, life: 1.2, size: 0.5, up: 3 }); this.lit(l); hit = true; }
    return hit; }
  waterAt(pos, r) { if (this.G.level !== 'bub') return false; for (const w of this.wells) if (w.pos.distanceTo(pos) < r + 1.8) { this.blow(w); return true; } return false; }
  gust(pl, f) { if (this.G.level !== 'bub') return; for (const b of this.bubbles) { const riding = pl.standingOn === b.plat, dx = b.pos.x - pl.pos.x, dz = b.pos.z - pl.pos.z, d = Math.hypot(dx, dz);
    if (riding || (d < 11 && Math.abs(b.pos.y - pl.pos.y) < 6 && (dx * f.x + dz * f.z) / Math.max(d, 0.01) > 0.6)) { b.vel.x = f.x * PUSH; b.vel.z = f.z * PUSH; burst(b.pos, { n: 14, color: 0x9ae8ff, speed: 4, life: 0.4, size: 0.35 }); if (riding) this.G.hintOnce('bub-sail', 'Gust from on top to sail the bubble you ride.', 6); } } }
  targets(consider, wantFire, wantWater) { if (this.G.level !== 'bub') return; const p = this.G.player.pos;
    if (wantWater) for (const w of this.wells) if (!w.bubble && Math.abs(w.pos.y - p.y) < 6) consider(w.pos.clone().setY(w.pos.y + 1), 0.15);
    if (wantFire) { for (const l of this.lamps) if (!l.lit) consider(l.top, 0.2); if (!this.kelp.burnt) consider(this.kelp.pos, 0.1); } }
  solidHit() { return false; }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.update?.(dt, G); if (G.player.grounded) G.player.bubbleHop = false;
    for (const w of this.wells) { w.puff = Math.max(0, w.puff - dt); const sq = 1 + w.puff * 0.8; for (const a of w.arms) a.scale.set(1, sq, 1); }
    for (const b of [...this.bubbles]) {
      if (b.held) { b.life = LIFE; b.vel.set(0, 0, 0); b.pos.copy(b.held); Object.assign(b.plat, { x: b.pos.x, z: b.pos.z, top: b.pos.y + BR * 0.8, bottom: b.pos.y + BR * 0.4, vx: 0, vz: 0, vy: 0 }); b.mesh.position.copy(b.pos); continue; } // a cradle holds it
      const top = b.w.pos.y + b.w.h; if (b.pos.y < top) b.pos.y = Math.min(top, b.pos.y + RISE * dt); const vy = b.pos.y < top ? RISE : 0;
      b.pos.x += b.vel.x * dt; b.pos.z += b.vel.z * dt; const k = Math.exp(-DRAG * dt); b.vel.x *= k; b.vel.z *= k; b.life -= dt;
      const gy = groundAt(b.pos.x, b.pos.z, b.pos.y); if (b.pos.y - BR < gy) b.pos.y = gy + BR;
      const kelpHit = !this.kelp.burnt && Math.hypot(b.pos.x - this.kelp.pos.x, b.pos.z - this.kelp.pos.z) < 3.4 && b.pos.y + BR > this.kelp.pos.y - 2.4;
      if (b.life <= 0 || kelpHit) { if (kelpHit) G.hintOnce('bub-kelp', 'The kelp pops every bubble. Kelp burns.', 7); this.pop(b); continue; }
      Object.assign(b.plat, { x: b.pos.x, z: b.pos.z, top: b.pos.y + BR * 0.8, bottom: b.pos.y + BR * 0.4, vx: b.vel.x, vz: b.vel.z, vy });
      const wob = 1 + Math.sin(this.t * 5 + b.w.h) * 0.04; b.mesh.position.copy(b.pos); b.mesh.scale.set(wob, 2 - wob, wob); b.mesh.visible = b.life > 3 || Math.sin(b.life * 18) > -0.3;
    }
    if (G.level !== 'bub') return;
    if (Math.random() < dt * 5) { const a = Math.random() * 6.283, d = Math.random() * 30, p = G.player.pos; spawn(v3.set(p.x + Math.cos(a) * d, p.y + Math.random() * 3, p.z + Math.sin(a) * d), { x: 0, y: 1.2, z: 0 }, { color: 0xc8f4ff, life: 2.5, size: 0.2 }); }
  }
}
const BUB_Y = (b) => ISLANDS.find((i) => i.id === 'bub').cy;
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
