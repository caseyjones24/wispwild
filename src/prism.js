// Prismhold, the tenth world: an isle of violet stone and standing crystals. Its rule: a crystal keeps the last spell that
// touched it and gives that element off, until another spell changes it.
//   Ember: hot air rises off it and carries you up (and glides you higher).
//   Gale: it blows a steady wind the way you gusted it, which carries you through the air (and glides you far).
//   Tide: a spout of water rises and falls on it, and you can ride the top.
//   Terra (a pillar raised next to it): it grows a stone column of its own and rides up on it.
// Three prism lamps: east on a high mesa (an ember crystal at its foot), west on an islet across the sky (a gale crystal
// at the edge), north on a spire (a spout up to a ledge, then a stone crystal on the ledge). Lit with fire, three wake the
// Prism Heart (`heart17`). State key `prism` ({ lamps: [..], kinds: [..], dirs: [..] }).
import * as THREE from 'three';
import { P, PW, groundAt, colliders, ISLANDS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite, lightBeam } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), LIFT = 17, STREAM = 70, SPOUT = 8.6, COLUMN = 6.2;
export const KIND_COL = { none: 0x8a84a8, fire: 0xff7a30, wind: 0x9ae8ff, water: 0x3a8ad8, stone: 0xc8a878 };
const KIND_NAME = { fire: 'ember', wind: 'gale', water: 'tide', stone: 'stone' };

export class Prism {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.prism = st.prism || {}; const S = st.prism; S.lamps = S.lamps || [0, 0, 0];
    const I = this.isl = ISLANDS.find((i) => i.id === 'prism'); this.cy = I.cy; this.C = P('prism', 0, 0);
    const lv = (o) => { o.userData.level = 'prism'; s.add(o); return o; };
    const stone = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a5a8a, flatShading: true })), stoneD = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a3e66, flatShading: true }));
    this.colM = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8a878, flatShading: true }));
    // ----- the east mesa, the north spire and its ledge, the blossom pillar -----
    const pillar = (p, r, h, mat) => { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * 1.2, h + 3, 9), mat)); m.position.copy(p).setY(p.y + (h - 3) / 2); m.castShadow = true;
      const pl = { x: p.x, z: p.z, r, top: p.y + h, bottom: p.y - 3, solid: true }; G.platforms.push(pl); colliders.push({ x: p.x, z: p.z, r, top: p.y + h, camOnly: true }); return p.clone().setY(p.y + h); };
    const E = P('prism', 30, -4), N = P('prism', 0, -32), B = P('prism', -14, 20);
    const eTop = pillar(E, 6, 14, stoneD), nTop = pillar(N, 3.5, 15, stoneD), bTop = pillar(B, 2.2, 9.5, stone);
    const ledge = PW('prism', N.x - this.C.x - 4.6, N.z - this.C.z + 2.6); ledge.y = N.y + 8; { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.9, 1.2, 1, 8), stone)); m.position.copy(ledge).setY(ledge.y - 0.5); G.platforms.push({ x: ledge.x, z: ledge.z, r: 1.9, top: ledge.y, bottom: ledge.y - 0.4, solid: true }); }
    const W = ISLANDS.find((i) => i.id === 'prismW'), wTop = new THREE.Vector3(W.cx, 0, W.cz); wTop.y = groundAt(wTop.x, wTop.z, W.cy + 10);
    // ----- the three prism lamps -----
    this.lamps = [eTop, wTop, nTop].map((p, i) => { const g = lv(new THREE.Group()); g.position.copy(p); const ped = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.7, 1.4, 6), stone); ped.position.y = 0.7; g.add(ped);
      const gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.6, 0), new THREE.MeshLambertMaterial({ color: 0x6a6088, emissive: 0x100818 })); gem.position.y = 2; gem.scale.y = 1.5; g.add(gem); const glow = glowSprite(0xe0c8ff, 0.01, 0.95); glow.position.y = 2; g.add(glow);
      colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + 2.8, bottom: p.y - 1 }); const beam = lightBeam(0xe0c8ff, 40, 1); beam.position.copy(p); beam.visible = false; lv(beam);
      return { i, pos: p, top: p.clone().setY(p.y + 2), g, gem, glow, beam, lit: false, radius: 0 }; });
    // ----- the crystals -----
    const specs = [
      { p: P('prism', 21, -4), kind: 'water' }, // at the mesa's foot: its spout is too short; ember makes hot air
      { p: P('prism', -41.5, 1), kind: 'none' }, // at the west edge: gust it towards the islet
      { p: PW('prism', N.x - this.C.x - 8.5, N.z - this.C.z + 5.2), kind: 'none' }, // at the spire's foot: a spout up to the ledge
      { p: ledge.clone(), kind: 'none', onLedge: true }, // on the ledge: a stone column up to the spire's top
      { p: P('prism', -14, 24.2), kind: 'none' }, // by the blossom pillar
      { p: P('prism', 5, 27), kind: 'fire' }, // by the landing, to show what they do
    ];
    S.kinds = S.kinds || []; S.dirs = S.dirs || []; this.lv = lv; this.crystals = []; specs.forEach((q) => this.addCrystal(q));
    // ----- the heart, the blossom, rocks and shards, the gloom -----
    this.heart = new Heart(P('prism', 0, 0), s, 1); this.heart.mat.color.setHex(0xc8a8ff);
    { const Q = G.quests; Q.blossoms['prism-high'] = new Blossom('prism-high', 'prism', bTop.clone().setY(bTop.y + 1.3), s); Q.summits.push(new Summit('prism-high', bTop, 1.6)); Q.all = Object.values(Q.blossoms); }
    const R = mulberry(1717); for (let i = 0; i < 40; i++) { const a = R() * 6.283, dd = 9 + R() * 34, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd;
      if ([[30, -4], [0, -32], [-14, 20], [21, -4], [-41.5, 1], [5, 27]].some(([x, z]) => Math.hypot(lx - x, lz - z) < 8) || Math.abs(lx) < 4 && lz > 4) continue;
      const p = P('prism', lx, lz), h = 1.2 + R() * 3.4, m = lv(new THREE.Mesh(new THREE.OctahedronGeometry(1, 0), new THREE.MeshLambertMaterial({ color: i % 3 ? 0x8a7ab8 : 0x6ac8c8, emissive: 0x0a0814, flatShading: true })));
      m.scale.set(0.6 + R() * 0.4, h, 0.6 + R() * 0.4); m.position.set(p.x, p.y + h * 0.7, p.z); m.rotation.set((R() - 0.5) * 0.5, R() * 6, (R() - 0.5) * 0.5); colliders.push({ x: p.x, z: p.z, r: 0.7, top: p.y + h * 1.4 }); }
    const foes = [[16, 26, 0], [-18, 14, 0], [20, -22, 1], [-22, -16, 1], [8, -12, 0], [34, 10, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('prism', x, z, 3), s, 'prism') : new Gloomling(P('prism', x, z), s, 'prism'); g.obj.userData.level = 'prism'; return g; });
    G.gloomlings.push(...foes); this.t = 0;
  }
  // a crystal; the Kaleidoscope adds its own the same way (they follow the same rule, saved by index after these)
  addCrystal(q) { const G = this.G, S = G.state.prism, lv = this.lv, i = this.crystals.length; const base = q.p.clone(); if (!q.onLedge) base.y = groundAt(base.x, base.z, base.y + 3); const g = lv(new THREE.Group()); g.position.copy(base);
      const gem = new THREE.Mesh(new THREE.OctahedronGeometry(0.75, 0), new THREE.MeshLambertMaterial({ color: KIND_COL.none, emissive: 0x100818, flatShading: true })); gem.scale.set(0.9, 2, 0.9); gem.position.y = 1.6; g.add(gem);
      for (let k = 0; k < 3; k++) { const sh = new THREE.Mesh(new THREE.OctahedronGeometry(0.35, 0), gem.material); sh.scale.set(0.8, 1.8, 0.8); const a = k * 2.1; sh.position.set(Math.cos(a) * 0.7, 0.6, Math.sin(a) * 0.7); sh.rotation.z = Math.cos(a) * 0.4; sh.rotation.x = Math.sin(a) * 0.4; g.add(sh); }
      const glow = glowSprite(0xffffff, 1.8, 0.7); glow.position.y = 1.6; g.add(glow); const arrow = new THREE.Mesh(new THREE.ConeGeometry(0.3, 1, 4), new THREE.MeshBasicMaterial({ color: KIND_COL.wind })); arrow.rotation.x = Math.PI / 2; arrow.position.y = 3.4; arrow.visible = false; g.add(arrow);
      const spout = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.9, 1.5, 1, 12, 1, true), new THREE.MeshLambertMaterial({ color: 0x6ab8ff, transparent: true, opacity: 0.6, emissive: 0x0a2a4a }))); spout.visible = false;
      const col = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.25, 1.45, 1, 8), this.colM)); col.visible = false;
      colliders.push({ x: base.x, z: base.z, r: 0.55, top: base.y + 2.6, bottom: base.y - 1 });
      const c = { i, len: q.len || STREAM, onLedge: !!q.onLedge, base, g, gem, glow, arrow, spout, col, kind: 'none', dir: new THREE.Vector3(1, 0, 0), h: 0, sp: 0, spT: 0, colH: 0,
        spoutP: { x: base.x, z: base.z, r: 2.1, top: base.y, bottom: base.y - 0.4, solid: true }, colP: { x: base.x, z: base.z, r: 1.3, top: base.y, bottom: base.y - 1, solid: true } };
      G.platforms.push(c.spoutP, c.colP); const dd = S.dirs[i] || [1, 0]; this.setKind(c, S.kinds[i] ?? q.kind, new THREE.Vector3(dd[0], 0, dd[1]), true); this.crystals.push(c); return c; }
  lights() { return this.lamps; }
  restore() { const S = this.G.state.prism; this.lamps.forEach((l, i) => { if (S.lamps[i]) this.lightLamp(l, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  setKind(c, kind, dir, quiet) { const S = this.G.state.prism; if (c.kind === kind && kind !== 'wind') return; c.kind = kind; S.kinds[c.i] = kind; if (dir) { c.dir.copy(dir).setY(0).normalize(); S.dirs[c.i] = [+c.dir.x.toFixed(3), +c.dir.z.toFixed(3)]; }
    const col = KIND_COL[kind]; c.gem.material.color.setHex(col); c.gem.material.emissive.setHex(kind === 'none' ? 0x100818 : new THREE.Color(col).multiplyScalar(0.35).getHex()); c.glow.material.color.setHex(col);
    c.arrow.visible = kind === 'wind';
    if (kind === 'wind') { c.arrow.position.set(0, 3.4, 0); c.arrow.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), c.dir); }
    if (quiet) return; sfx({ fire: 'brazier', wind: 'gust', water: 'splash', stone: 'terra' }[kind] || 'chime'); burst(c.g.position.clone().setY(c.g.position.y + 1.6), { n: 40, color: col, speed: 6, life: 0.8, size: 0.5, up: 3 });
    this.G.hintOnce('prism-' + kind, { fire: 'An ember crystal: its hot air carries you up.', wind: 'A gale crystal blows the way you gusted it. Glide on its wind.', water: 'A tide crystal: ride its spout.', stone: 'A stone crystal grows a column and rides up on it.' }[kind], 7); this.G.save(); }
  lightLamp(l, quiet) { const G = this.G, S = G.state.prism; l.lit = true; l.radius = 15; l.gem.material = new THREE.MeshBasicMaterial({ color: 0xf0e0ff }); l.beam.visible = true; S.lamps[l.i] = 1;
    if (quiet) return; const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.7, 300); burst(l.top, { n: 70, color: 0xe0c8ff, speed: 8, life: 1, size: 0.5, up: 3 });
    if (n < 3) { G.ui.banner('a prism lamp shines', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three prism lamps of Prismhold &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three shine', 'The Prism Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Prism Heart', 14); } G.save(); }
  gemAt(c) { return c.g.position.clone().setY(c.g.position.y + 1.6); }
  // ----- hooks -----
  fireAt(pos, r) { if (this.G.level !== 'prism') return false; let hit = false;
    for (const l of this.lamps) if (!l.lit && l.top.distanceTo(pos) < r + 1.7) { this.lightLamp(l); hit = true; }
    for (const c of this.crystals) if (this.gemAt(c).distanceTo(pos) < r + 1.4) { this.setKind(c, 'fire'); hit = true; }
    return hit; }
  waterAt(pos, r) { if (this.G.level !== 'prism') return false; let hit = false; for (const c of this.crystals) if (this.gemAt(c).distanceTo(pos) < r + 1.4) { this.setKind(c, 'water'); hit = true; } return hit; }
  gust(pl, f) { if (this.G.level !== 'prism') return; for (const c of this.crystals) { const q = this.gemAt(c), dx = q.x - pl.pos.x, dz = q.z - pl.pos.z, d = Math.hypot(dx, dz);
    if (d < 9 && Math.abs(q.y - pl.pos.y - 1) < 4 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.6)) this.setKind(c, 'wind', new THREE.Vector3(f.x, 0, f.z)); } }
  targets(consider, wantFire, wantWater) { if (this.G.level !== 'prism') return; const p = this.G.player.pos;
    if (wantFire) for (const l of this.lamps) if (!l.lit) consider(l.top, 0.3);
    for (const c of this.crystals) { const q = this.gemAt(c); if (Math.abs(q.y - p.y) > 6) continue; if (wantFire && c.kind !== 'fire') consider(q, 0.12); if (wantWater && c.kind !== 'water') consider(q, 0.12); if (!wantFire && !wantWater && G_KIND(this.G) === 'terra' && c.kind !== 'stone' && !c.onLedge) consider(c.base, 0.15); } }
  solidHit(p) { return this.G.level === 'prism' && this.crystals.some((c) => this.gemAt(c).distanceTo(p) < 1); }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); if (G.level !== 'prism') return; const pl = G.player, p = pl.pos;
    for (const l of this.lamps) { l.glow.scale.setScalar(l.lit ? 4 + Math.sin(this.t * 3 + l.i) * 0.4 : 0.01); l.gem.rotation.y += dt * (l.lit ? 1.4 : 0.2); }
    // a Terra pillar raised beside a crystal makes it a stone crystal
    for (const q of G.spells.pillars) if (q.life > 0 && !q.prismSeen) { q.prismSeen = true; for (const c of this.crystals) if (Math.hypot(q.x - c.base.x, q.z - c.base.z) < q.r + 2.2 && q.target > c.base.y - 3) this.setKind(c, 'stone'); }
    for (const c of this.crystals) {
      // the stone column under the crystal
      const wantCol = c.kind === 'stone' ? COLUMN : 0, before = c.colH; c.colH += Math.sign(wantCol - c.colH) * Math.min(Math.abs(wantCol - c.colH), dt * 3.2);
      c.col.visible = c.colH > 0.05; if (c.col.visible) { c.col.scale.y = c.colH; c.col.position.set(c.base.x, c.base.y + c.colH / 2, c.base.z); }
      Object.assign(c.colP, { top: c.base.y + c.colH, vy: (c.colH - before) / Math.max(dt, 1e-3), solid: c.colH > 0.3 }); c.g.position.y = c.base.y + c.colH;
      // the spout: rises, holds, falls, rests
      if (c.kind === 'water') { c.spT += dt; const u = c.spT % 8; const k = u < 3 ? u / 3 : u < 6 ? 1 : u < 7.5 ? 1 - (u - 6) / 1.5 : 0; const h = 0.05 + (SPOUT - 0.05) * k * k * (3 - 2 * k), was = c.sp; c.sp = h;
        c.spout.visible = true; c.spout.scale.y = h; c.spout.position.set(c.base.x, c.base.y + h / 2, c.base.z); Object.assign(c.spoutP, { top: c.base.y + h + c.colH, vy: (h - was) / Math.max(dt, 1e-3), solid: true });
        if (Math.random() < dt * 20) spawn(v3.set(c.base.x + (Math.random() - 0.5) * 2, c.base.y + h, c.base.z + (Math.random() - 0.5) * 2), { x: (Math.random() - 0.5) * 3, y: 3, z: (Math.random() - 0.5) * 3 }, { color: 0x9ad0ff, life: 0.6, size: 0.3 }); }
      else { c.spout.visible = false; c.spoutP.solid = false; c.spoutP.top = c.base.y - 5; c.spT = 0; }
      const q = this.gemAt(c);
      // ember: hot air straight up
      if (c.kind === 'fire') { if (Math.random() < dt * 14) spawn(v3.set(q.x + (Math.random() - 0.5) * 2.4, q.y + Math.random() * 3, q.z + (Math.random() - 0.5) * 2.4), { x: 0, y: 7 + Math.random() * 4, z: 0 }, { color: 0xffa050, life: 1.4, size: 0.35 });
        if (Math.hypot(p.x - q.x, p.z - q.z) < 2.6 && p.y > q.y - 1.5 && p.y < q.y + LIFT) { pl.lift = Math.max(pl.lift || 0, 11); G.hintOnce('prism-rise', 'Hold jump to glide in the hot air: it carries you up.', 6); } }
      // gale: a steady wind the way it was gusted
      if (c.kind === 'wind') { const dx = p.x - q.x, dz = p.z - q.z, along = dx * c.dir.x + dz * c.dir.z, across = Math.abs(dx * c.dir.z - dz * c.dir.x);
        if (Math.random() < dt * 24) { const a = Math.random() * c.len; spawn(v3.set(q.x + c.dir.x * a + (Math.random() - 0.5) * 2.4, q.y + (Math.random() - 0.3) * 2.4, q.z + c.dir.z * a + (Math.random() - 0.5) * 2.4), { x: c.dir.x * 12, y: 0.3, z: c.dir.z * 12 }, { color: 0xd8f6ff, life: 0.9, size: 0.18, drag: 0 }); }
        if (along > -1 && along < c.len && across < 3.4 && p.y > q.y - 5 && p.y < q.y + 10) { const v = pl.vel, push = pl.grounded ? 3 : 10, cur = v.x * c.dir.x + v.z * c.dir.z;
          if (cur < push) { const k = Math.min(1, dt * (pl.grounded ? 2 : 4)); v.x += c.dir.x * (push - cur) * k; v.z += c.dir.z * (push - cur) * k; }
          if (!pl.grounded && pl.gliding) pl.lift = Math.max(pl.lift || 0, 7.6); } }
    }
  }
}
function G_KIND(G) { return G.spells?.kind; }
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
