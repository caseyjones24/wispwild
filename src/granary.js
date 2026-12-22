// The Granary: Tinderfell's dungeon, an old timber granary on an islet east of the heath. Its straw is Tinderfell's own
// (Tind.addCell), so the one wind of the world drives every fire in it, and a gust anywhere turns it.
//   The ground: a field of dry grass round the granary's foot. The first floor is high: only a field fire's hot air
//   lifts you there (light the field upwind, so the wind brings the whole fire to the floor's edge).
//   The first floor: a fuse of tarred straw runs round the floor in a Z (west, north, east) to the kiln. It burns slowly
//   and only with the wind (or half across it), so you light its end and turn the wind at each bend as the fire comes
//   to it. A fuse that goes out grows back. Lit, the kiln is a chimney of hot air up to the second floor.
//   The second floor: a patch of straw under the top, and a hornets' nest hanging from the top's rim. The hornets sting
//   anyone who comes past; smoke from upwind drowses them. Turn the wind toward the nest, burn the straw: its smoke
//   calms the nest and its hot air carries you up.
//   The top: the garrison, and a chest with the Kiln Kite (glide over any lit lamp and its hot air lifts you) and a shard.
// State key `gran` ({ seen, kiln, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn, glowSprite } from './fx.js';
import { rumble } from './input.js';

const F1 = 16, F2 = 31, TOP = 41, CALM_T = 22, STING_R = 4.6, HORNETS = 26;
const v3 = new THREE.Vector3(), m4 = new THREE.Matrix4(), q4 = new THREE.Quaternion(), s3 = new THREE.Vector3();

export class Granary extends Dungeon {
  constructor(G) {
    super(G, { key: 'gran', isle: 'tgran', home: 'tind', level: 'tind', world: 'tind', short: 'Granary', title: 'The Granary', where: 'east of Tinderfell', tagline: 'Every floor its fire',
      mission: 'Reach the top of the Granary', hint: 'The Granary\'s straw burns like the heath, and the same wind drives it. A gust anywhere turns it.', stone: 0x8a7a68, prize: { name: 'The Kiln Kite', desc: 'Glide over any lit lamp and its hot air lifts you', color: 0xff8a30 } });
    const T = this.T = G.tind, C = this.C, y0 = this.y0, at = (x, z, y) => new THREE.Vector3(C.x + x, y0 + y, C.z + z), s = G.scene;
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    const woodM = this.woodM = L(0x6a4a2e), darkM = L(0x3a2c22), strawM = L(0xd8b860), fuseM = L(0x9a7a40), hiveM = L(0x9a8a70);
    // ----- floors: timber decks on posts (the world's axes: the fuse runs along them, because the wind does) -----
    const deck = (p, r, post = true) => { this.floor(p, p.y, r, 0xff9a40); if (!post) return; const h = p.y - y0;
      const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.0, 1.4, h, 8), woodM)); col.position.copy(p).setY(p.y - h / 2 - 0.6); col.castShadow = true; colliders.push({ x: p.x, z: p.z, r: 1.3, top: p.y - 0.8, bottom: y0 - 1 });
      for (let k = 0; k < 4; k++) { const a = k * Math.PI / 2 + 0.4, b = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.3, r * 0.9), woodM)); b.position.copy(p).setY(p.y - 1.6); b.position.x += Math.sin(a) * r * 0.45; b.position.z += Math.cos(a) * r * 0.45; b.rotation.y = a; b.rotation.x = 0.5; } };
    this.f1 = at(-2, 0, F1); deck(this.f1, 8.5); this.f2 = at(12, -3, F2); deck(this.f2, 6.5); this.topC = at(9.5, -14, TOP); deck(this.topC, 5); this.beam(this.topC, 0xff8a30);
    // ----- the ground field: dry grass on the near half, round the first floor (not under it, not on the landing) -----
    { const land = C.clone().addScaledVector(this.dir, -24), R = 22; let k = 0;
      for (let ix = -8; ix <= 8; ix++) for (let iz = -8; iz <= 8; iz++) { const x = C.x + ix * 3 + Math.sin(ix * 7.1 + iz * 3.3) * 0.7, z = C.z + iz * 3 + Math.cos(ix * 2.3 - iz * 5.9) * 0.7;
        if (Math.hypot(x - C.x, z - C.z) > R || x > C.x + 1 || Math.hypot(x - this.f1.x, z - this.f1.z) < 9 || Math.hypot(x - land.x, z - land.z) < 6) continue;
        const y = groundAt(x, z, y0 + 4); if (y === -Infinity || Math.abs(y - y0) > 2) continue; if (T.addCell('grass', x, y, z, { rnd: ((k++ * 0.618) % 1) })) this.nField = (this.nField || 0) + 1; } }
    // ----- the fuse: west along the south, north up the west, east along the north, to the kiln -----
    this.fuse = []; const fp = []; for (let i = 0; i <= 6; i++) fp.push([4.5 - i * 1.5, 3]); for (let i = 1; i <= 4; i++) fp.push([-4.5, 3 - i * 1.5]); for (let i = 1; i <= 6; i++) fp.push([-4.5 + i * 1.5, -3]);
    const trough = L(0x4a3a2e);
    fp.forEach(([x, z], i) => { const p = this.f1.clone().add(v3.set(x, 0, z)), g = this.lv(new THREE.Group()); g.position.copy(p);
      const cord = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.22, 1.6, 6), fuseM); cord.rotation.z = Math.PI / 2; if (i >= 7 && i <= 10) cord.rotation.set(Math.PI / 2, 0, 0); cord.position.y = 0.22; g.add(cord);
      const bed = new THREE.Mesh(new THREE.BoxGeometry(i >= 7 && i <= 10 ? 0.7 : 1.7, 0.1, i >= 7 && i <= 10 ? 1.7 : 0.7), trough); bed.position.y = 0.04; this.lv(bed); bed.position.copy(p).setY(p.y + 0.04);
      if (i === 0) { const tuft = new THREE.Mesh(new THREE.ConeGeometry(0.4, 0.9, 5), strawM); tuft.position.set(0.5, 0.45, 0); g.add(tuft); this.headGlow = glowSprite(0xffb040, 0.5, 1.2); this.headGlow.position.set(0.5, 1.2, 0); g.add(this.headGlow); }
      const c = T.addCell('fuse', p.x, p.y, p.z, { mesh: g, noLight: i > 0 }); if (c) { g.userData.m0 = fuseM; this.fuse.push(c); } });
    this.fuseHead = this.fuse[0];
    // ----- the kiln: a brick oven at the fuse's end; lit, its hot air rises to the second floor -----
    { const k = this.kilnAt = this.f1.clone().add(v3.set(6.7, 0, -3)), g = this.lv(new THREE.Group()); g.position.copy(k); const brick = L(0x8a4a32);
      const body = new THREE.Mesh(new THREE.BoxGeometry(2.8, 2.2, 2.8), brick); body.position.y = 1.1; g.add(body); const mouth = new THREE.Mesh(new THREE.BoxGeometry(0.2, 1.0, 1.3), new THREE.MeshBasicMaterial({ color: 0x1a0e08 })); mouth.position.set(-1.41, 0.7, 0); g.add(mouth); this.mouth = mouth;
      const grate = new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.1, 0.12, 10), darkM); grate.position.y = 2.26; g.add(grate);
      for (const sx of [-1, 1]) for (const sz of [-1, 1]) { const bar = new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.6, 0.3), brick); bar.position.set(sx * 1.2, 2.5, sz * 1.2); g.add(bar); }
      this.kilnGlow = glowSprite(0xff6a20, 0.01, 2.6); this.kilnGlow.position.y = 2.6; g.add(this.kilnGlow);
      colliders.push({ x: k.x, z: k.z, r: 1.6, top: k.y + 2.3 }); G.platforms.push({ x: k.x, z: k.z, r: 1.5, top: k.y + 2.32, bottom: k.y + 1.9, solid: true });
      T.lifts.push({ x: k.x, z: k.z, r: 2.4, y0: k.y + 1.5, top: y0 + F2 + 4, on: () => !!this.S.kiln });
      T.onBurn.push((c) => { if (c === this.fuse[this.fuse.length - 1] && !this.S.kiln) this.kilnT = 0.6; }); }
    // ----- the second floor: the straw patch, and the hornets' nest under the top's south rim -----
    { const pc = this.patchAt = at(9.5, -2, F2); this.patch = [];
      const spots = [[0, 0]]; for (let k = 0; k < 6; k++) spots.push([Math.cos(k * Math.PI / 3 + 0.3) * 2.0, Math.sin(k * Math.PI / 3 + 0.3) * 2.0]);
      spots.forEach(([x, z], i) => { const p = pc.clone().add(v3.set(x, 0, z)), g = this.lv(new THREE.Group()); g.position.copy(p);
        for (let j = 0; j < 3; j++) { const pile = new THREE.Mesh(new THREE.ConeGeometry(0.7 - j * 0.12, 0.8, 6), strawM); pile.position.set(Math.cos(j * 2.1 + i) * 0.35, 0.3 + j * 0.18, Math.sin(j * 2.1 + i) * 0.35); g.add(pile); }
        g.userData.m0 = strawM; const c = T.addCell('straw', p.x, p.y, p.z, { mesh: g }); if (c) this.patch.push(c); });
      const h = this.hiveAt = at(9.5, -9.5, F2 + 4.2), g = this.lv(new THREE.Group()); g.position.copy(h); this.hive = g;
      const body = new THREE.Mesh(new THREE.SphereGeometry(1.1, 9, 7), hiveM); body.scale.set(1, 1.35, 1); g.add(body);
      for (let k = 0; k < 4; k++) { const ring = new THREE.Mesh(new THREE.TorusGeometry(1.08 - Math.abs(k - 1.5) * 0.12, 0.09, 4, 14), darkM); ring.rotation.x = Math.PI / 2; ring.position.y = -0.9 + k * 0.6; g.add(ring); }
      const hole = new THREE.Mesh(new THREE.CircleGeometry(0.28, 8), new THREE.MeshBasicMaterial({ color: 0x120a06 })); hole.position.set(0, -0.5, 1.05); g.add(hole);
      const stem = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.08, TOP - F2 - 5.3, 4), darkM)); stem.position.copy(h).setY((h.y + y0 + TOP) / 2);
      // the swarm: one instanced mesh of little bodies
      const bg = new THREE.BoxGeometry(0.16, 0.12, 0.26); this.swarm = new THREE.InstancedMesh(bg, new THREE.MeshBasicMaterial({ color: 0x2a2010 }), HORNETS); this.swarm.userData.level = 'tind'; this.swarm.frustumCulled = false; s.add(this.swarm);
      this.bees = Array.from({ length: HORNETS }, (_, i) => ({ a: i * 2.4, r: 1.6 + (i % 5) * 0.5, h: (i % 7) * 0.5 - 1.5, sp: 1.4 + (i % 4) * 0.4, p: h.clone() })); this.calmT = 0; this.stingT = 0; this.buzzT = 0; }
    // ----- dressing: the granary barn at the second floor's foot, hay bales, grain sacks -----
    { const b = at(12, -3, 0), g = this.lv(new THREE.Group()); g.position.copy(b); g.rotation.y = 0.12; const plank = L(0x8a5a36), thatch = L(0xc8a050), trim = L(0x4a3424);
      const body = new THREE.Mesh(new THREE.BoxGeometry(11, 6, 8), plank); body.position.y = 3; body.castShadow = body.receiveShadow = true; g.add(body);
      const roof = new THREE.Mesh(new THREE.CylinderGeometry(0.01, 6.6, 12.6, 4, 1), thatch); roof.scale.set(1, 0.36, 0.9); roof.rotation.set(0, Math.PI / 4, Math.PI / 2); roof.position.y = 6; g.add(roof);
      const ridge = new THREE.Mesh(new THREE.BoxGeometry(12.6, 0.4, 0.5), trim); ridge.position.y = 8.35; g.add(ridge);
      const door = new THREE.Mesh(new THREE.BoxGeometry(0.2, 4, 3.4), trim); door.position.set(-5.55, 2, 0); g.add(door); for (const e of [-1, 1]) { const x = new THREE.Mesh(new THREE.BoxGeometry(0.22, 0.25, 4.6), plank); x.position.set(-5.6, 2, 0); x.rotation.x = e * 0.86; g.add(x); }
      for (let k = 0; k < 3; k++) { const w = new THREE.Mesh(new THREE.BoxGeometry(0.2, 1.1, 1.1), new THREE.MeshBasicMaterial({ color: 0x1a1008 })); w.position.set(-5.55, 4.6, -2.6 + k * 2.6); if (k !== 1) g.add(w); }
      for (const [dx, dz] of [[-4.6, -3.1], [-4.6, 3.1], [4.6, -3.1], [4.6, 3.1]]) colliders.push({ x: b.x + dx * 0.99 - dz * 0.12, z: b.z + dz * 0.99 + dx * 0.12, r: 2.0, top: b.y + 6 });
      for (const [dx, dz] of [[-2, 0], [2, 0]]) colliders.push({ x: b.x + dx, z: b.z + dz, r: 3.6, top: b.y + 6.5 }); }
    { const bale = new THREE.BoxGeometry(1.6, 1.1, 1.1), bm = strawM, bands = L(0x8a6a3a); const R = [[-6, 10, 0.3], [-4.6, 11.2, 1.1], [-12, -9, 0.9], [-13, -10.4, 0.2], [3, 13, 1.4], [16, 9, 0.5], [18, -12, 1.2]];
      for (const [x, z, a] of R) { const p = at(x, z, 0); p.y = groundAt(p.x, p.z, this.y0 + 3); const m = this.lv(new THREE.Mesh(bale, bm)); m.position.copy(p).setY(p.y + 0.55); m.rotation.y = a; m.castShadow = true; for (const e of [-0.45, 0.45]) { const bd = new THREE.Mesh(new THREE.BoxGeometry(0.08, 1.14, 1.14), bands); bd.position.x = e; m.add(bd); } colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 1.1 }); }
      const sack = new THREE.SphereGeometry(0.55, 7, 5), sm = L(0xc8b898); for (const [q, dx, dz] of [[this.f1, -6.5, 5.2], [this.f1, -7.3, 4.2], [this.f2, 4.6, 3.2], [this.f2, 5.2, 2.1]]) { const m = this.lv(new THREE.Mesh(sack, sm)); m.scale.set(1, 1.3, 0.9); m.position.copy(q).add(v3.set(dx, 0.6, dz)); } }
    this.makeChest(this.topC.clone().add(v3.set(0, 0, -1.5)), 0x6a4a2e, 0xff9a40);
    T.relink();
  }
  get S() { return this.G.state.gran; }
  lightKiln(quiet) { const G = this.G; if (this.S.kiln && !quiet) return; this.S.kiln = 1; this.kilnGlow.scale.setScalar(5); this.mouth.material = new THREE.MeshBasicMaterial({ color: 0xff7a20 }); if (quiet) return;
    sfx('brazier'); sfx('chime'); rumble(0.6, 0.6, 300); burst(this.kilnAt.clone().setY(this.kilnAt.y + 2.6), { n: 60, color: 0xff8a30, speed: 6, life: 1.2, size: 0.6, up: 6 });
    G.ui.banner('the Granary', 'The kiln roars', 'Its hot air rises to the second floor'); G.save(); }
  restoreMore() { if (this.S.kiln) this.lightKiln(true); }
  stung() { return this.calmT <= 0 && !this.S.done; }
  targets(consider, wantFire) { if (!this.here()) return; const G = this.G, pl = G.player, kind = wantFire ? 'fire' : G.spells.kind; if (kind !== 'fire' && kind !== 'ember') return;
    const h = this.fuseHead; if (h && h.st === 0 && Math.hypot(h.x - pl.pos.x, h.z - pl.pos.z) < 10 && Math.abs(h.y - pl.pos.y) < 2.5) consider(v3.set(h.x, h.y + 0.2, h.z).clone(), 0.25);
    const f = pl.facing(); let best = null, bd = 9; for (const c of this.patch) { if (c.st !== 0 || Math.abs(c.y - pl.pos.y) > 2.5) continue; const dx = c.x - pl.pos.x, dz = c.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < bd && d > 0.8 && (dx * f.x + dz * f.z) / d > 0.3) { bd = d; best = c; } } if (best) consider(v3.set(best.x, best.y + 0.2, best.z).clone(), 0.1); }
  fireAt(pos, r) { if (!this.here()) return false; // ember on the kiln's door: it is shut
    if (!this.S.kiln && Math.hypot(pos.x - this.kilnAt.x, pos.z - this.kilnAt.z) < 2.2 && Math.abs(pos.y - this.kilnAt.y - 1) < 2) { this.G.hintOnce('gran-shut', 'The kiln\'s door is shut fast. Only the fuse reaches its fire.', 6); return true; }
    if (this.hiveAt.distanceTo(pos) < 1.6 + r) { this.calmT = 0; this.stingT = 0; this.G.hintOnce('gran-hive', 'Fire only angers the hornets. Smoke drowses them: a fire upwind of the nest.', 7); return true; }
    return false; }
  update(dt) {
    const G = this.G, pl = G.player;
    // the Kiln Kite, everywhere: gliding over a lit lamp, its hot air lifts you
    if (G.kite && pl.gliding && !pl.grounded && !G.ray?.riding) for (const b of G.allLamps) { if (!b.lit || !b.pos || Math.abs(b.pos.x - pl.pos.x) > 2.8 || Math.abs(b.pos.z - pl.pos.z) > 2.8) continue;
      if (Math.hypot(b.pos.x - pl.pos.x, b.pos.z - pl.pos.z) < 2.8 && pl.pos.y > b.pos.y + 0.5 && pl.pos.y < b.pos.y + 14) { pl.lift = Math.max(pl.lift, 11); G.hintOnce('kite', 'The Kiln Kite catches the lamp\'s hot air.', 5); break; } }
    super.update(dt);
  }
  tick(dt) {
    const G = this.G, pl = G.player, p = pl.pos, S = this.S, T = this.T;
    // words on each floor
    const near = (q, r, dy = 3) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.f1, 13, 20) && p.y < this.f1.y - 3) G.hintOnce('gran-field', 'The first floor is high: a little fire will not lift you there. Turn the wind toward the Granary and light the field far upwind, then wait at the floor\'s edge for the blaze.', 10);
    if (near(this.f1, 9)) G.hintOnce('gran-fuse', 'A fuse runs round this floor to the kiln. It burns slowly, and only with the wind. Light its end by the bundle, then turn the wind at each bend as the fire comes to it.', 11);
    if (near(this.f2, 8)) G.hintOnce('gran-nest', 'Hornets guard the way to the top, and fire only angers them. Smoke drowses them: turn the wind toward the nest, then burn the straw.', 10);
    if (this.kilnT > 0 && (this.kilnT -= dt) <= 0) this.lightKiln();
    if (this.headGlow) this.headGlow.scale.setScalar(this.fuseHead.st === 0 && !S.kiln ? 1.2 + Math.sin(this.t * 4) * 0.3 : 0.01);
    if (S.kiln) { this.kilnGlow.scale.setScalar(4.5 + Math.sin(this.t * 9) * 0.6); if (Math.random() < dt * 20) spawn(v3.set(this.kilnAt.x + (Math.random() - 0.5) * 1.6, this.kilnAt.y + 2.6, this.kilnAt.z + (Math.random() - 0.5) * 1.6), { x: 0, y: 7 + Math.random() * 4, z: 0 }, { color: Math.random() < 0.5 ? 0xffa040 : 0xff6a20, life: 1.6, size: 0.45 }); }
    // the nest: smoke drowses it; awake, it stings anyone who comes past
    if (T.smokes(this.hiveAt, 9.5)) { if (this.calmT <= 0) { sfx('chime', 0.5); G.ui.hint('The smoke drifts over the nest. The hornets drowse.', 3); } this.calmT = CALM_T; } else this.calmT -= dt;
    const onTop = pl.grounded && Math.hypot(p.x - this.topC.x, p.z - this.topC.z) < 5.2 && Math.abs(p.y - this.topC.y) < 0.8; this.stingT -= dt;
    const zone = Math.hypot(p.x - this.hiveAt.x, p.z - this.hiveAt.z) < STING_R && p.y > this.y0 + F2 + 0.5 && p.y < this.y0 + TOP + 10;
    if (this.stung() && zone && !onTop && this.stingT <= 0 && !G.cut) { this.stingT = 1.0; this.stings = (this.stings || 0) + 1; pl.hurt?.(this.hiveAt.clone(), G); v3.set(p.x - this.hiveAt.x, 0, p.z - this.hiveAt.z).normalize(); pl.vel.x = v3.x * 10; pl.vel.z = v3.z * 10; pl.vel.y = Math.min(pl.vel.y, -4); pl.gliding = false;
      G.hintOnce('gran-sting', 'The hornets drive you off. Drowse them with smoke first: a fire upwind of the nest.', 8); }
    // the swarm: angry it boils out toward you, drowsy it clings to the nest
    const awake = this.stung(), h = this.hiveAt, tgt = awake && zone ? p : null;
    for (let i = 0; i < HORNETS; i++) { const b = this.bees[i]; b.a += dt * b.sp * (awake ? 2.2 : 0.5); const r = awake ? b.r : 1.25, want = v3.set(h.x + Math.cos(b.a) * r, h.y + (awake ? b.h + Math.sin(b.a * 1.7) * 0.6 : -0.6 + (i % 5) * 0.35), h.z + Math.sin(b.a) * r);
      if (tgt && i % 3 === 0) want.lerp(tgt, 0.6); b.p.lerp(want, Math.min(1, dt * (awake ? 6 : 2))); q4.setFromAxisAngle(s3.set(0, 1, 0), -b.a); s3.set(1, 1, 1); m4.compose(b.p, q4, s3); this.swarm.setMatrixAt(i, m4); }
    this.swarm.instanceMatrix.needsUpdate = true;
    if (awake && near(h, 9, 8) && (this.buzzT -= dt) <= 0) { this.buzzT = 1.4; sfx('pop', 0.2); }
  }
}
