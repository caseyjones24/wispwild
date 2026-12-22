// The Thornkeep: a dungeon on an islet south of Bloomreach, built on its rules: water on a bud grows a vine of leaf
// platforms, fire burns thorns (and vines), a gust on a puffball blows seeds that take root in soil.
//   The ground floor: the bud at the foot of the keep is choked by thorns. Burn them, then water the bud: the vine
//     climbs to the first floor.
//   The first floor: across a gap stands a pillar with an empty pot of soil. Gust the puffball towards it; a seed takes
//     root. Water it and its vine climbs to the top.
//   The top: the garrison, and a chest with the Heartwood Seed (one more heart) and a sun shard.
// State key `thornkeep` ({ seen, thorns, planted, done }).
import * as THREE from 'three';
import { groundAt, colliders } from './world.js';
import { patchLit } from './shaders.js';
import { burst, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { placeNew } from './levels.js';
import { Dungeon } from './dungeon.js';

const F1 = 12, F2 = 24, LEAF_DY = 1.6;

export class Thornkeep extends Dungeon {
  constructor(G) {
    super(G, { key: 'thornkeep', isle: 'bkeep', home: 'bloom', level: 'bloom', world: 'bloom', short: 'keep', title: 'The Thornkeep', where: 'south of Bloomreach', tagline: 'Burn, water, blow, climb',
      mission: 'Climb the Thornkeep', hint: 'Thorns choke the bud. Burn them, then water it.', stone: 0x6a7a5a, prize: { name: 'The Heartwood Seed', desc: 'One more heart, grown from the oldest tree', color: 0x9aff6a } });
    const C = this.C, y0 = this.y0, dir = this.dir, lv = this.lv, s = G.scene;
    this.stem = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a7a2a, flatShading: true })); this.leafM = patchLit(new THREE.MeshLambertMaterial({ color: 0x5ab040, flatShading: true, side: THREE.DoubleSide }));
    this.leafGeo = new THREE.CircleGeometry(1.15, 7); this.leafGeo.rotateX(-Math.PI / 2); this.leafGeo.scale(1, 1, 0.75);
    // floor 1, the pillar across the gap, the top floor beyond it
    const pdir = this.dir.clone(); this.floor(C, y0 + F1, 7.5, 0x9aff6a);
    const P = this.pillar = C.clone().addScaledVector(pdir, 13.2); P.y = y0 + F1; { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(2, 2.3, F1 + 6, 8), this.stoneM)); m.position.set(P.x, P.y - (F1 + 6) / 2, P.z); m.castShadow = true;
      G.platforms.push({ x: P.x, z: P.z, r: 2, top: P.y, bottom: P.y - F1 - 6, solid: true }); colliders.push({ x: P.x, z: P.z, r: 2, top: P.y, camOnly: true }); }
    const T = C.clone().addScaledVector(pdir, 5.2); T.y = y0 + F2; this.floor(T, T.y, 6, 0x9aff6a); this.columns(C, 5, 9.2, F2 - 1, 0.9);
    this.beam(T, 0x9aff6a); this.makeChest(T.clone().addScaledVector(pdir, -1.5), 0x4a3a2a, 0x9aff6a);
    // the two buds: one on the ground under floor 1's edge (thorny), one in the pot on the pillar (empty until a seed lands)
    const b1 = C.clone().addScaledVector(pdir, -9); b1.y = groundAt(b1.x, b1.z, y0 + 3);
    const b2 = P.clone().addScaledVector(pdir, -1); b2.y = P.y;
    this.buds = [{ p: b1, top: y0 + F1, inward: pdir.clone(), state: 'bud', leaves: [], plats: [] }, { p: b2, top: y0 + F2, inward: pdir.clone().negate(), state: 'soil', leaves: [], plats: [] }];
    for (const b of this.buds) { b.o = lv(new THREE.Group()); b.o.position.copy(b.p); const bud = new THREE.Mesh(new THREE.SphereGeometry(0.45, 8, 6), new THREE.MeshLambertMaterial({ color: 0x7ac050, emissive: 0x1a3a0a })); bud.scale.y = 1.4; bud.position.y = 0.5; b.o.add(bud); b.bud = bud; }
    { const pot = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 0.7, 0.8, 10), patchLit(new THREE.MeshLambertMaterial({ color: 0xa05a3a, flatShading: true })))); pot.position.copy(b2).setY(b2.y + 0.2); }
    // the thorns round the first bud
    this.thorns = lv(new THREE.Group()); this.thorns.position.copy(b1); const tm = patchLit(new THREE.MeshLambertMaterial({ color: 0x4a2a3a, flatShading: true }));
    for (let i = 0; i < 9; i++) { const sp = new THREE.Mesh(new THREE.ConeGeometry(0.25, 1.6, 4), tm), a = i / 9 * 6.283; sp.position.set(Math.cos(a) * 1.1, 0.8, Math.sin(a) * 1.1); sp.rotation.set(Math.sin(a) * 0.6, 0, -Math.cos(a) * 0.6); this.thorns.add(sp); }
    { const bush = new THREE.Mesh(new THREE.DodecahedronGeometry(1.3, 0), tm); bush.position.y = 0.9; bush.scale.y = 0.8; this.thorns.add(bush); }
    this.thornCol = { x: b1.x, z: b1.z, r: 1.6, top: b1.y + 2, bottom: b1.y - 1 }; colliders.push(this.thornCol); this.thornHp = 2;
    // the puffball on floor 1, facing the pillar
    { const pp = C.clone().addScaledVector(this.side, 2.6).addScaledVector(pdir, 2.5); pp.y = y0 + F1; const ball = lv(new THREE.Mesh(new THREE.SphereGeometry(0.9, 10, 8), new THREE.MeshLambertMaterial({ color: 0xf4f0e0, emissive: 0x2a2a20 }))); ball.position.copy(pp).setY(pp.y + 1.2);
      const st = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.16, 0.7, 6), this.stem)); st.position.copy(pp).setY(pp.y + 0.35); this.puff = { p: pp, ball, t: 0, seeds: [] }; colliders.push({ x: pp.x, z: pp.z, r: 0.8, top: pp.y + 2, bottom: pp.y - 1 }); }
  }
  prize() { const G = this.G; G.state.maxHp += 1; G.player.maxHp = G.state.maxHp; G.player.hp = G.player.maxHp; }
  restoreMore() { const S = this.S; if (S.thorns) this.burnThorns(true); if (S.planted) this.buds[1].state = 'bud'; }
  burnThorns(quiet) { this.S.thorns = 1; this.thorns.visible = false; const i = colliders.indexOf(this.thornCol); if (i >= 0) colliders.splice(i, 1); if (quiet) return; sfx('burn'); burst(this.buds[0].p.clone().setY(this.buds[0].p.y + 1), { n: 50, color: 0xff8030, speed: 5, life: 0.9, size: 0.5, up: 3 }); this.G.hintOnce('keep-bud', 'The bud is free. Water it.', 6); this.G.save(); }
  grow(b) { if (b.state !== 'bud') return; b.state = 'growing'; b.grow = 0; sfx('tide'); sfx('chime'); }
  burnVine(b) { if (b.state !== 'growing' && b.state !== 'grown') return; for (const o of b.leaves) this.G.scene.remove(o); for (const p of b.plats) { const i = this.G.platforms.indexOf(p); if (i >= 0) this.G.platforms.splice(i, 1); } if (b.vine) this.G.scene.remove(b.vine); b.leaves = []; b.plats = []; b.vine = null; b.state = 'bud'; sfx('burn'); burst(b.p.clone().setY(b.p.y + 4), { n: 40, color: 0xff8030, speed: 5, life: 0.8, size: 0.5, up: 3 }); }
  addLeaf(b, i) { const perp = new THREE.Vector3(-b.inward.z, 0, b.inward.x), side = i % 2 ? 1 : -1, y = b.p.y + 0.9 + i * LEAF_DY, last = y >= b.top - 0.3;
    const p = b.p.clone().addScaledVector(perp, last ? 0 : side * 0.8).addScaledVector(b.inward, last ? 1.3 : -0.6); p.y = Math.min(y, b.top + 0.2);
    const leaf = new THREE.Mesh(this.leafGeo, this.leafM); leaf.position.copy(p); leaf.rotation.y = Math.atan2(perp.x, perp.z) * side; leaf.userData.level = 'bloom'; this.G.scene.add(leaf); placeNew(leaf); b.leaves.push(leaf);
    const pl = { x: p.x, z: p.z, r: 1.15, top: p.y, bottom: p.y - 0.4, solid: true }; this.G.platforms.push(pl); b.plats.push(pl); return last; }
  fireAt(pos, r) { if (!this.here()) return false; let hit = false; const b0 = this.buds[0];
    if (!this.S.thorns && Math.hypot(pos.x - b0.p.x, pos.z - b0.p.z) < r + 1.9 && Math.abs(pos.y - b0.p.y - 1) < 2.5) { hit = true; if (--this.thornHp <= 0) this.burnThorns(); else { sfx('burn'); burst(pos, { n: 16, color: 0xff8030, speed: 4, life: 0.6, size: 0.4 }); } }
    for (const b of this.buds) for (const p of b.plats) if (Math.hypot(pos.x - p.x, pos.z - p.z) < r + 1.2 && Math.abs(pos.y - p.top) < 1.5) { this.burnVine(b); hit = true; break; }
    return hit; }
  waterAt(pos, r) { if (!this.here()) return false; let hit = false;
    for (const [k, b] of this.buds.entries()) { if (b.state !== 'bud' || (k === 0 && !this.S.thorns)) continue; if (Math.hypot(pos.x - b.p.x, pos.z - b.p.z) < r + 1.6 && Math.abs(pos.y - b.p.y - 0.5) < 2.5) { this.grow(b); hit = true; } }
    if (!hit && !this.S.thorns && pos.distanceTo(this.buds[0].p) < r + 2) this.G.hintOnce('keep-thorny', 'The thorns drink it all. Burn them first.', 5);
    return hit; }
  gust(pl, f) { if (!this.here()) return; const pf = this.puff, d = Math.hypot(pf.p.x - pl.pos.x, pf.p.z - pl.pos.z); if (d > 9 || Math.abs(pf.p.y - pl.pos.y) > 3.5 || pf.t > 0) return;
    sfx('gust'); pf.t = 3; const fx = f.x, fz = f.z, n = Math.hypot(fx, fz) || 1; for (let i = -2; i <= 2; i++) { const a = Math.atan2(fx / n, fz / n) + i * 0.12, v = new THREE.Vector3(Math.sin(a) * 8, 3.2, Math.cos(a) * 8);
      const o = glowSprite(0xfff8e0, 0.6, 0.9); o.position.copy(pf.ball.position); o.userData.level = 'bloom'; this.G.scene.add(o); placeNew(o); pf.seeds.push({ o, p: pf.ball.position.clone(), v, life: 4 }); } }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const p = this.G.player.pos; if (Math.hypot(p.x - this.C.x, p.z - this.C.z) > 30) return; const b0 = this.buds[0];
    if (wantFire && !this.S.thorns) consider(b0.p.clone().setY(b0.p.y + 1), 0.3);
    if (wantWater) for (const [k, b] of this.buds.entries()) if (b.state === 'bud' && (k || this.S.thorns) && Math.abs(b.p.y - p.y) < 4) consider(b.p.clone().setY(b.p.y + 0.6), 0.3);
    if (!wantFire && !wantWater && this.S.planted !== 1 && Math.abs(this.puff.p.y - p.y) < 3.5) consider(this.puff.ball.position, 0.2); }
  tick(dt) {
    const G = this.G;
    for (const b of this.buds) { b.bud.visible = b.state !== 'soil'; b.bud.scale.setScalar(b.state === 'bud' ? 1 + Math.sin(this.t * 3) * 0.08 : 0.6);
      if (b.state === 'growing') { b.grow += dt; const want = Math.floor(b.grow / 0.22);
        if (!b.vine) { b.vine = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.3, 1, 6), this.stem); b.vine.geometry.translate(0, 0.5, 0); b.vine.position.copy(b.p); b.vine.userData.level = 'bloom'; G.scene.add(b.vine); placeNew(b.vine); }
        while (b.leaves.length < want && b.state === 'growing') { if (this.addLeaf(b, b.leaves.length)) b.state = 'grown'; sfx('pop', 0.4); }
        b.vine.scale.y = Math.max(0.1, Math.min(b.top - b.p.y + 0.4, b.leaves.length * LEAF_DY + 0.6)); } }
    const pf = this.puff; pf.t -= dt; pf.ball.scale.setScalar(pf.t > 0 ? 0.6 + (3 - pf.t) * 0.13 : 1); const b2 = this.buds[1];
    for (const sd of pf.seeds) { sd.life -= dt; sd.v.y -= dt * 5; sd.p.addScaledVector(sd.v, dt); sd.o.position.copy(sd.p);
      if (b2.state === 'soil' && Math.hypot(sd.p.x - b2.p.x, sd.p.z - b2.p.z) < 2.2 && Math.abs(sd.p.y - b2.p.y) < 3) { b2.state = 'bud'; this.S.planted = 1; sd.life = 0; sfx('chime'); burst(b2.p, { n: 24, color: 0x9aff6a, speed: 3, life: 0.7, size: 0.4, up: 2 }); G.ui.hint('A seed takes root in the pot. Water it.', 5); G.save(); } }
    for (const sd of pf.seeds) if (sd.life <= 0) G.scene.remove(sd.o); pf.seeds = pf.seeds.filter((sd) => sd.life > 0);
  }
}
