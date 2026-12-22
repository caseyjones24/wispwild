// Bloomreach, the green world: a warm jungle isle of giant flowers. Its rule is growth.
// Water on a vine bud grows a vine straight up, leaf over leaf, that you can climb. Fire burns a vine back to its bud,
// and burns away the thorns that smother a bud. Wind carries seeds: gust a puffball and its seeds drift where the wind
// sends them; one that lands on bare soil becomes a new bud.
// Three stone mesas each hold a sunflower that will not open in the gloom. Climb each by its own vine and warm the
// flower with fire. North: a bud waits at the foot. West: the bud is under thorns. East: there is only soil, and a
// puffball on the rise across the path. Three open flowers ready the Bloom Heart (`heart13`).
// State key `bloom` ({ flowers: [0/1 x3], thorns: 0/1, planted: 0/1 }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, BMESAS } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Gloomling, Gloomshell } from './entities.js';
import { placeNew } from './levels.js';
import { Blossom, Summit } from './quests.js';

const v3 = new THREE.Vector3(), MESA_H = 13, MESA_R = 6.5, LEAF_DY = 1.6;
function rngf(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

export class Bloom {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.bloom = st.bloom || {}; const B = st.bloom; B.flowers = B.flowers || [0, 0, 0];
    const I = this.isl = ISLANDS.find((i) => i.id === 'bloom'); this.cy = I.cy;
    const lv = (o) => { o.userData.level = 'bloom'; s.add(o); return o; };
    const rock = patchLit(new THREE.MeshLambertMaterial({ color: 0x8a7a68, flatShading: true })), moss = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a8a3a, flatShading: true }));
    this.stem = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a7a2a, flatShading: true })); this.leafM = patchLit(new THREE.MeshLambertMaterial({ color: 0x5ab040, flatShading: true, side: THREE.DoubleSide }));
    this.leafGeo = new THREE.CircleGeometry(1.15, 7); this.leafGeo.rotateX(-Math.PI / 2); this.leafGeo.scale(1, 1, 0.75);
    // ----- the three mesas, each a solid stone column with a mossy cap and a closed sunflower on top -----
    this.mesas = BMESAS.map((m, k) => {
      const c = P('bloom', m.x, m.z), base = c.y, top = base + MESA_H, g = lv(new THREE.Group()); g.position.set(c.x, base, c.z);
      const col = new THREE.Mesh(new THREE.CylinderGeometry(MESA_R * 0.95, MESA_R * 1.1, MESA_H + 3, 12, 4), rock); col.position.y = (MESA_H - 3) / 2; col.castShadow = true; g.add(col);
      { const pa = col.geometry.attributes.position, R2 = rngf(k * 31 + 5); for (let i = 0; i < pa.count; i++) { const q = 1 + (R2() - 0.5) * 0.14; pa.setX(i, pa.getX(i) * q); pa.setZ(i, pa.getZ(i) * q); } col.geometry.computeVertexNormals(); }
      const cap = new THREE.Mesh(new THREE.CylinderGeometry(MESA_R * 1.02, MESA_R * 0.95, 0.6, 12), moss); cap.position.y = MESA_H - 0.25; g.add(cap);
      G.platforms.push({ x: c.x, z: c.z, r: MESA_R, top, bottom: base - 3, solid: true }); colliders.push({ x: c.x, z: c.z, r: MESA_R, top, camOnly: true });
      // the sunflower: a stalk, a green closed head that opens into gold petals
      const f = new THREE.Group(); f.position.set(0, MESA_H, 0); g.add(f); const stalk = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.2, 2.4, 6), this.stem); stalk.position.y = 1.2; f.add(stalk);
      const head = new THREE.Group(); head.position.y = 2.6; f.add(head); const disc = new THREE.Mesh(new THREE.SphereGeometry(0.55, 10, 8), new THREE.MeshLambertMaterial({ color: 0x5a3a1a })); disc.scale.z = 0.5; head.add(disc);
      const petals = []; for (let i = 0; i < 12; i++) { const p = new THREE.Mesh(new THREE.ConeGeometry(0.28, 1.3, 4), new THREE.MeshLambertMaterial({ color: 0x5a8a3a })); p.geometry.translate(0, 0.65, 0); const a = i / 12 * 6.283; const piv = new THREE.Group(); piv.rotation.z = a; head.add(piv); piv.add(p); petals.push(p); }
      const glow = glowSprite(0xffd040, 0.01, 0.9); head.add(glow);
      // where the vine grows: the bud at the foot, on the side facing the heart
      const dir = new THREE.Vector3(-c.x + I.cx, 0, -c.z + I.cz).normalize(), bp = c.clone().addScaledVector(dir, MESA_R + 1.4); bp.y = groundAt(bp.x, bp.z, base + 4);
      return { k, c, base, top, f, head, petals, glow, dir, bud: { p: bp, state: k === 2 ? 'soil' : 'bud', o: null, vine: null, grow: 0, leaves: [], plats: [] } };
    });
    this.mesas.forEach((m) => { m.bud.o = this.budMesh(m.bud.p); });
    // west: thorns over its bud
    { const m = this.mesas[1], g = lv(new THREE.Group()); g.position.copy(m.bud.p); const thornM = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a2a3a, flatShading: true }));
      for (let i = 0; i < 9; i++) { const t = new THREE.Mesh(new THREE.ConeGeometry(0.22, 2.2, 4), thornM); const a = i / 9 * 6.283; t.position.set(Math.cos(a) * 0.9, 0.9, Math.sin(a) * 0.9); t.rotation.set(Math.sin(a) * 0.6, 0, -Math.cos(a) * 0.6); g.add(t); }
      const tangle = new THREE.Mesh(new THREE.TorusGeometry(1, 0.22, 5, 10), thornM); tangle.rotation.x = Math.PI / 2; tangle.position.y = 0.6; g.add(tangle); this.thorns = g; }
    // east: a puffball on a rise, its seeds waiting for a wind
    { const m = this.mesas[2], p = m.bud.p.clone().addScaledVector(m.dir, 11); p.y = groundAt(p.x, p.z, p.y + 8); const g = lv(new THREE.Group()); g.position.copy(p);
      const st2 = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.18, 1.4, 6), this.stem); st2.position.y = 0.7; g.add(st2);
      const ball = new THREE.Mesh(new THREE.IcosahedronGeometry(0.75, 1), new THREE.MeshLambertMaterial({ color: 0xf4f0e0, flatShading: true })); ball.position.y = 1.8; g.add(ball); this.puff = { p: p.clone().setY(p.y + 1.8), ball, t: 0, seeds: [] }; colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + 2 }); }
    // ----- the heart on its little hill, giant flowers, ferns -----
    this.heart = new Heart(P('bloom', 0, 0), s, 1); this.heart.mat.color.setHex(0x6ad040);
    const R = rngf(1313), petalC = [0xff6a9a, 0xffc040, 0xb06aff, 0xff8a3a];
    for (let i = 0; i < 26; i++) { const a = R() * 6.283, d = 10 + R() * 34, lx = Math.cos(a) * d, lz = Math.sin(a) * d; if (BMESAS.some((m) => Math.hypot(lx - m.x, lz - m.z) < 9) || Math.abs(lx) < 4 && lz > 6) continue;
      const p = P('bloom', lx, lz), g = lv(new THREE.Group()); g.position.copy(p); const h = 3 + R() * 4; const st3 = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.3, h, 6), this.stem); st3.position.y = h / 2; g.add(st3);
      const col = petalC[i % 4], pm = patchLit(new THREE.MeshLambertMaterial({ color: col, flatShading: true, side: THREE.DoubleSide })); const head = new THREE.Group(); head.position.y = h; head.rotation.x = (R() - 0.5) * 0.6; g.add(head);
      for (let j = 0; j < 6; j++) { const pe = new THREE.Mesh(new THREE.SphereGeometry(0.9, 6, 4), pm); pe.scale.set(0.5, 0.15, 1); const aa = j / 6 * 6.283; pe.position.set(Math.cos(aa) * 0.8, 0, Math.sin(aa) * 0.8); pe.rotation.y = -aa; head.add(pe); }
      const c2 = new THREE.Mesh(new THREE.SphereGeometry(0.4, 8, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0xffe060 }))); head.add(c2); colliders.push({ x: p.x, z: p.z, r: 0.4, top: p.y + h }); }
    // a heart blossom on the west mesa, for whoever burns the thorns and climbs
    { const m = this.mesas[1], Q = G.quests, p = m.c.clone().addScaledVector(m.dir, -3.4); p.y = m.top; Q.blossoms['bloom-west'] = new Blossom('bloom-west', 'bloom', p.clone().setY(p.y + 1.3), s); Q.summits.push(new Summit('bloom-west', p, 1.8)); Q.all = Object.values(Q.blossoms); }
    // the gloom crawls through the jungle until the heart wakes
    const foes = [[-14, 20, 0], [16, 22, 0], [-30, -14, 0], [30, -16, 0], [10, -38, 0], [-20, 30, 1], [22, -2, 1]].map(([x, z, k]) => { const g = k ? new Gloomshell(P('bloom', x, z), s, 'bloom') : new Gloomling(P('bloom', x, z), s, 'bloom'); g.obj.userData.level = 'bloom'; return g; });
    G.gloomlings.push(...foes);
    this.t = 0;
  }
  budMesh(p) { const g = new THREE.Group(); g.position.copy(p); g.userData.level = 'bloom'; const b = new THREE.Mesh(new THREE.SphereGeometry(0.45, 8, 6), new THREE.MeshLambertMaterial({ color: 0x7ad04a, emissive: 0x1a3a0a })); b.scale.y = 1.3; b.position.y = 0.4; g.add(b);
    const soil = new THREE.Mesh(new THREE.CylinderGeometry(1, 1.1, 0.2, 10), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a3a24 }))); soil.position.y = 0.05; g.add(soil); this.G.scene.add(g); placeNew(g); return g; }
  restore() { const B = this.G.state.bloom; if (B.thorns) this.thorns.visible = false; if (B.planted) this.mesas[2].bud.state = 'bud'; this.mesas.forEach((m) => { m.bud.o.children[0].visible = m.bud.state !== 'soil'; if (B.flowers[m.k]) this.open(m, true); }); this.heart.setProgress(B.flowers.filter(Boolean).length); }
  // ----- vines -----
  growVine(m) { const b = m.bud; if (b.state !== 'bud') return; b.state = 'growing'; b.grow = 0; sfx('tide'); sfx('chime'); this.G.hintOnce('bloom-vine', 'The vine climbs. Its leaves hold your weight.', 5); }
  burnVine(m) { const b = m.bud; if (b.state !== 'growing' && b.state !== 'grown') return; for (const o of b.leaves) this.G.scene.remove(o); for (const p of b.plats) { const i = this.G.platforms.indexOf(p); if (i >= 0) this.G.platforms.splice(i, 1); } if (b.vine) this.G.scene.remove(b.vine); b.leaves = []; b.plats = []; b.vine = null; b.state = 'bud'; burst(b.p.clone().setY(b.p.y + 4), { n: 40, color: 0xff8030, speed: 5, life: 0.8, size: 0.5, up: 3 }); sfx('burn'); }
  addLeaf(m, i) { // one leaf, alternating sides of the stalk, each a little platform
    const b = m.bud, side = i % 2 ? 1 : -1, perp = new THREE.Vector3(-m.dir.z, 0, m.dir.x), y = b.p.y + 0.9 + i * LEAF_DY, top = m.top + 0.2;
    const last = y >= top - 0.3, p = b.p.clone().addScaledVector(perp, last ? 0 : side * 0.75).addScaledVector(m.dir, last ? -1.2 : 0); p.y = Math.min(y, top);
    const leaf = new THREE.Mesh(this.leafGeo, this.leafM); leaf.position.copy(p); leaf.rotation.y = Math.atan2(perp.x, perp.z) * side; leaf.userData.level = 'bloom'; this.G.scene.add(leaf); placeNew(leaf); b.leaves.push(leaf);
    const pl = { x: p.x, z: p.z, r: 1.15, top: p.y, bottom: p.y - 0.4, solid: true }; this.G.platforms.push(pl); b.plats.push(pl); return last;
  }
  open(m, quiet) { const G = this.G, B = G.state.bloom; B.flowers[m.k] = 1; m.petals.forEach((p) => p.material.color.setHex(0xffc030)); m.glow.scale.setScalar(4); m.opened = true;
    if (quiet) return; const n = B.flowers.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); sfx('chime'); rumble(0.7, 0.6, 300); burst(m.head.getWorldPosition(v3).clone(), { n: 70, color: 0xffd040, speed: 7, life: 1.1, size: 0.55 });
    if (n < 3) { G.ui.banner('a sunflower opens', `${n} of 3`, 'The jungle stirs'); G.ui.objective(`Open the three sunflowers of Bloomreach &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three open', 'The Bloom Heart stirs', 'Go to the heart on the hill'); G.ui.objective('Wake the Bloom Heart', 14); } G.save(); }
  // ----- hooks -----
  waterAt(pos, r) { if (this.G.level !== 'bloom') return false; let hit = false; for (const m of this.mesas) { if (m.bud.state === 'bud' && !(m.k === 1 && !this.G.state.bloom.thorns) && m.bud.p.distanceTo(pos) < r + 1.8) { this.growVine(m); hit = true; } } return hit; }
  fireAt(pos, r) {
    const G = this.G; if (G.level !== 'bloom') return false; let hit = false;
    if (!G.state.bloom.thorns && this.thorns.position.distanceTo(pos) < r + 2) { G.state.bloom.thorns = 1; this.thorns.visible = false; sfx('burn'); burst(this.thorns.position.clone().setY(this.thorns.position.y + 1), { n: 50, color: 0xff7020, speed: 5, life: 0.9, size: 0.5, up: 3 }); G.save(); hit = true; }
    for (const m of this.mesas) { const hp = m.head.getWorldPosition(v3); if (!m.opened && hp.distanceTo(pos) < r + 1.6) { this.open(m); hit = true; }
      else if (m.bud.leaves.some((l) => l.position.distanceTo(pos) < r + 0.8)) { this.burnVine(m); hit = true; } }
    return hit;
  }
  gust(pl, f) { const G = this.G; if (G.level !== 'bloom') return; const pf = this.puff, d = Math.hypot(pf.p.x - pl.pos.x, pf.p.z - pl.pos.z);
    if (d < 10 && pf.t <= 0) { pf.t = 3; sfx('gust'); for (let i = 0; i < 5; i++) { const o = new THREE.Mesh(new THREE.SphereGeometry(0.12, 5, 4), new THREE.MeshBasicMaterial({ color: 0xffffff })); o.add(glowSprite(0xfffff0, 0.8, 0.5)); o.userData.level = 'bloom'; G.scene.add(o); placeNew(o);
      pf.seeds.push({ o, p: pf.p.clone(), v: new THREE.Vector3(f.x * (5 + i * 0.6) + (Math.random() - 0.5), 1.2 + Math.random(), f.z * (5 + i * 0.6) + (Math.random() - 0.5)), life: 4 }); } } }
  targets(consider, wantFire, wantWater) { if (this.G.level !== 'bloom') return;
    for (const m of this.mesas) { if (wantWater && m.bud.state === 'bud' && !(m.k === 1 && !this.G.state.bloom.thorns)) consider(m.bud.p.clone().setY(m.bud.p.y + 0.5), 0.15); if (wantFire && !m.opened) consider(m.head.getWorldPosition(new THREE.Vector3()), 0.1); }
    if (wantFire && !this.G.state.bloom.thorns) consider(this.thorns.position.clone().setY(this.thorns.position.y + 0.8), 0.15); }
  solidHit(p) { return this.mesas.some((m) => !m.opened && m.head.getWorldPosition(v3).distanceTo(p) < 1.2); }
  interact() { return null; }
  update(dt) {
    const G = this.G; this.t += dt; if (G.level !== 'bloom') return;
    for (const m of this.mesas) { const b = m.bud; b.o.children[0].scale.setScalar(b.state === 'bud' ? 1 + Math.sin(this.t * 3) * 0.08 : 0.6); b.o.children[0].visible = b.state !== 'soil';
      if (b.state === 'growing') { b.grow += dt; const want = Math.floor(b.grow / 0.22); if (!b.vine) { b.vine = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.3, 1, 6), this.stem); b.vine.geometry.translate(0, 0.5, 0); b.vine.position.copy(b.p); b.vine.userData.level = 'bloom'; G.scene.add(b.vine); placeNew(b.vine); }
        while (b.leaves.length < want && b.state === 'growing') { if (this.addLeaf(m, b.leaves.length)) b.state = 'grown'; sfx('pop', 0.4); }
        b.vine.scale.y = Math.max(0.1, Math.min(m.top - b.p.y + 0.4, b.leaves.length * LEAF_DY + 0.6)); }
      if (!m.opened) { m.head.rotation.y += dt * 0.3; m.petals.forEach((p, i) => { p.parent.rotation.x = 0.9 + Math.sin(this.t * 1.5 + i) * 0.05; }); } else m.petals.forEach((p) => { p.parent.rotation.x += (0 - p.parent.rotation.x) * Math.min(1, dt * 3); }); }
    const pf = this.puff; pf.t -= dt; pf.ball.scale.setScalar(pf.t > 0 ? 0.6 + (3 - pf.t) * 0.13 : 1);
    for (const sd of pf.seeds) { sd.life -= dt; sd.v.y -= dt * 0.8; sd.p.addScaledVector(sd.v, dt); sd.o.position.copy(sd.p); const m = this.mesas[2];
      if (m.bud.state === 'soil' && Math.hypot(sd.p.x - m.bud.p.x, sd.p.z - m.bud.p.z) < 2.6) { m.bud.state = 'bud'; G.state.bloom.planted = 1; sd.life = 0; sfx('chime'); burst(m.bud.p, { n: 24, color: 0x9aff6a, speed: 3, life: 0.7, size: 0.4, up: 2 }); G.ui.hint('A seed takes root in the soil.', 4); G.save(); }
      if (sd.p.y < groundAt(sd.p.x, sd.p.z, sd.p.y + 2)) sd.life = 0; }
    for (const sd of pf.seeds) if (sd.life <= 0) G.scene.remove(sd.o); pf.seeds = pf.seeds.filter((sd) => sd.life > 0);
    if (Math.random() < dt * 2) spawn(v3.set(G.player.pos.x + (Math.random() - 0.5) * 30, G.player.pos.y + 2 + Math.random() * 6, G.player.pos.z + (Math.random() - 0.5) * 30), { x: 0.3, y: 0.2, z: 0 }, { color: Math.random() < 0.5 ? 0xff9ad0 : 0xfff0a0, life: 3, size: 0.25, drag: 0.1 });
  }
}
