// The Gyre: Ringwold's dungeon, a tower of three floors on an islet east of the moor. Its rings are Ringwold's own
// (Ring.addRing, link, the turntables, the crossings, `wanted`), so every rule holds: what goes in at a ring's open face
// comes out of its twin's, a gust turns a ring on a turntable, and a spell out of a ring finds what it is wanted for.
//   The ground: an oak and iron drawbridge stands up against the first floor, its rope tied behind it where nothing from
//   below can reach. An eye ring by the path has its twin up behind the bridge, facing the rope: ember in at the eye burns
//   the rope and the bridge falls into a ramp.
//   The first floor: a big ring takes you to the second floor, but its twin up there stands on a turntable facing off the
//   edge. An eye on the first floor has its twin on the second, facing that ring: a gust in at the eye turns the ring up
//   there a quarter turn. Two turns and it faces the floor.
//   The second floor: the top is out of reach. A ring stands out in the air on a lone column, facing the tower; its twin is
//   on the top. Light the brazier on the chimney below the gap and its hot air lifts you up to the ring: drift into it.
//   The top: the garrison, and a chest with the Gyre Band (one more jump in the air) and a sun shard.
// State key `gyre` ({ seen, bridge, bowl, done }); the turntable's turns are saved with Ringwold's (`state.ring.turns`).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, ramps, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn } from './fx.js';
import { rumble } from './input.js';
import { Brazier } from './entities.js';

const F1 = 6, F2 = 12, TOP = 17.5, RUN = 10, PLANK = Math.hypot(RUN, F1), FALL_T = 1.1, LIFT = 11;
const v3 = new THREE.Vector3();
const yawOf = (n) => Math.atan2(n.x, n.z);

export class Gyre extends Dungeon {
  constructor(G) {
    super(G, { key: 'gyre', isle: 'rgyre', home: 'ring', level: 'ring', world: 'ring', short: 'Gyre', title: 'The Gyre', where: 'east of Ringwold', tagline: 'Every door is a ring',
      mission: 'Reach the top of the Gyre', hint: 'Nothing climbs the Gyre but through its rings.', stone: 0x8a8aa0, prize: { name: 'The Gyre Band', desc: 'One more jump in the air, everywhere', color: 0xb8a8ff } });
    const R = this.R = G.ring, C = this.C, y0 = this.y0, dir = this.dir, side = this.side, at = (a, b, y) => C.clone().addScaledVector(dir, a).addScaledVector(side, b).setY(y0 + y);
    const wood = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4a30, flatShading: true })), iron = patchLit(new THREE.MeshLambertMaterial({ color: 0x3a3a44, flatShading: true }));
    const deck = (p, r) => { this.floor(p, p.y, r, 0xb8a8ff); const h = p.y - y0;
      const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.8, h, 10), this.stoneM)); col.position.copy(p).setY(y0 + h / 2 - 0.6); col.castShadow = true; colliders.push({ x: p.x, z: p.z, r: 1.6, top: p.y - 0.8 }); };
    const ground = (p) => { p.y = groundAt(p.x, p.z, y0 + 3); return p; };
    // the floors
    this.f1 = at(-2, -6, F1); deck(this.f1, 5); this.f2 = at(8, 6, F2); deck(this.f2, 5); this.T = at(-6, 10, TOP); deck(this.T, 6);
    this.beam(this.T, 0xb8a8ff);
    // ----- the ground: the drawbridge, its rope, the eye by the path and its twin behind the bridge -----
    const out = dir.clone().negate(); this.hinge = this.f1.clone().addScaledVector(out, 5); this.foot = ground(this.hinge.clone().addScaledVector(out, RUN));
    { const g = this.lv(new THREE.Group()); g.position.copy(this.hinge); g.rotation.y = yawOf(out); const p = new THREE.Group(); g.add(p); this.plank = p;
      const board = new THREE.Mesh(new THREE.BoxGeometry(4.2, PLANK, 0.4), wood); board.position.set(0, PLANK / 2, 0.2); board.castShadow = board.receiveShadow = true; p.add(board);
      for (let k = 1; k < 6; k++) { const band = new THREE.Mesh(new THREE.BoxGeometry(4.3, 0.18, 0.5), iron); band.position.set(0, PLANK * k / 6, 0.2); p.add(band); }
      for (const e of [-1, 1]) { const rail = new THREE.Mesh(new THREE.BoxGeometry(0.2, PLANK, 0.55), iron); rail.position.set(e * 2.05, PLANK / 2, 0.2); p.add(rail); }
      for (const e of [-1, 1]) { const hp = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.3, 0.6, 8), iron); hp.rotation.z = Math.PI / 2; hp.position.set(e * 1.6, 0, 0.2); g.add(hp); } }
    this.post = this.f1.clone().addScaledVector(out, 3.4).addScaledVector(side, 1.6);
    { const m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.28, 2.4, 6), wood)); m.position.copy(this.post).setY(F1 + y0 + 1.2); colliders.push({ x: this.post.x, z: this.post.z, r: 0.3, top: this.post.y + 2.4 }); }
    { const a = this.post.clone().setY(this.post.y + 2.2), b = this.hinge.clone().addScaledVector(dir, 0.3).addScaledVector(side, 1.2).setY(this.hinge.y + 3.2), L = a.distanceTo(b);
      const rope = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, L, 5), patchLit(new THREE.MeshLambertMaterial({ color: 0xc8b088 })))); rope.position.copy(a).add(b).multiplyScalar(0.5); rope.lookAt(b); rope.rotateX(Math.PI / 2); this.rope = rope; this.ropeP = a.clone().lerp(b, 0.5); }
    this.e1 = R.addRing(ground(at(-13, 3.5, 0)), yawOf(out), { eye: true });
    const e1b = this.f1.clone().addScaledVector(side, 2.6).addScaledVector(dir, 0.4); this.e1b = R.addRing(e1b, yawOf(this.ropeP.clone().sub(e1b).setY(0)), { eye: true }); R.link(this.e1, this.e1b, 0xff9a5a);
    R.wanted.push((kind, B) => kind === 'fire' && B === this.e1b && !this.S.bridge ? [this.ropeP] : []); // only out of the eye behind the bridge
    // ----- the first floor: the big ring up, the eye that turns its twin -----
    const q = this.f1.clone().sub(this.f2).setY(0).normalize(), qp = new THREE.Vector3(-q.z, 0, q.x); this.q = q;
    this.r1 = R.addRing(this.f1.clone().addScaledVector(dir, 2.4).addScaledVector(side, -0.6), yawOf(out));
    // its twin hangs off the rim of the second floor on two iron brackets, facing out over the drop; only its hub is floor
    this.r1b = R.addRing(this.f2.clone().addScaledVector(q, 5.4), yawOf(q), { turn: true, bare: true }); R.link(this.r1, this.r1b, 0xb8a8ff);
    { const hub = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.0, 1.1, 0.3, 14), iron)); hub.position.copy(this.f2).addScaledVector(q, 4.5).setY(this.f2.y + 0.05);
      G.platforms.push({ x: hub.position.x, z: hub.position.z, r: 0.95, top: this.f2.y, bottom: this.f2.y - 0.4, solid: true });
      for (const e of [-1, 1]) { const a = this.f2.clone().addScaledVector(q, 3.2).addScaledVector(qp, e * 1.6), b = this.f2.clone().addScaledVector(q, 5.6).addScaledVector(qp, e * 2.5), L = a.distanceTo(b), m = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.35, L), iron));
        m.position.copy(a).add(b).multiplyScalar(0.5).setY(this.f2.y - 0.4); m.lookAt(b.x, this.f2.y - 0.4, b.z); } }
    this.e2 = R.addRing(this.f1.clone().addScaledVector(out, 1.0).addScaledVector(side, -3.6), yawOf(side), { eye: true });
    const e2b = this.f2.clone().addScaledVector(q, -1.6).addScaledVector(qp, 2.6); this.e2b = R.addRing(e2b, yawOf(this.r1b.base.clone().sub(e2b).setY(0)), { eye: true }); R.link(this.e2, this.e2b, 0x9ae8ff);
    // ----- the second floor: the chimney, its brazier and hot air; the ring out in the air and its twin on the top -----
    const w = dir.clone().multiplyScalar(0.99).addScaledVector(side, 0.15).normalize(); this.w = w;
    this.chim = this.f2.clone().addScaledVector(w, 7.2).setY(y0);
    { const h = 9, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.5, h, 9), this.stoneM)); m.position.copy(this.chim).setY(y0 + h / 2 - 0.3); m.castShadow = true; colliders.push({ x: this.chim.x, z: this.chim.z, r: 1.3, top: y0 + h });
      this.bowl = new Brazier('gyre', this.chim.clone().setY(y0 + h), G.scene); this.bowl.obj.userData.level = 'ring'; this.bowlTop = y0 + h + 2.6; }
    const cp = this.f2.clone().addScaledVector(w, 11.5).setY(y0 + 15.2); this.colP = cp;
    { const h = 15.2 + 12, m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.9, 1.3, h, 8), this.stoneM)); m.position.copy(cp).setY(cp.y - h / 2); m.castShadow = true; colliders.push({ x: cp.x, z: cp.z, r: 1.0, top: cp.y, bottom: cp.y - h });
      G.platforms.push({ x: cp.x, z: cp.z, r: 1.0, top: cp.y, bottom: cp.y - 0.4, solid: true }); }
    this.r3 = R.addRing(cp, yawOf(w.clone().negate()));
    const q3 = this.f2.clone().sub(this.T).setY(0).normalize(), q3p = new THREE.Vector3(-q3.z, 0, q3.x);
    this.r3b = R.addRing(this.T.clone().addScaledVector(q3, 2.8), yawOf(q3.clone().negate())); R.link(this.r3, this.r3b, 0xffe08a);
    this.makeChest(this.T.clone().addScaledVector(q3p, 2.6).addScaledVector(q3, -1.2), 0x4a3a5a, 0xb8a8ff); this.top = this.T.clone();
    this.fallT = -1; this.t = 0;
  }
  prize() { this.G.hintOnce('gyre-band', 'The Gyre Band: you have one more jump in the air than before, everywhere.', 10); }
  restoreMore() { const G = this.G, S = this.S, R = this.R, n = G.state.ring.turns[this.r1b.i];
    if (n) { this.r1b.yaw += n * Math.PI / 2; R.place(this.r1b); }
    if (S.bridge) this.dropBridge(true); if (S.bowl) this.bowl.light(G, true); }
  dropBridge(quiet) { const G = this.G; this.S.bridge = 1; this.rope.visible = false;
    if (quiet) { this.plank.rotation.x = Math.PI / 2 + Math.atan2(F1, RUN); this.layRamp(); return; }
    burst(this.ropeP, { n: 40, color: 0xff9a4a, speed: 5, life: 0.7, size: 0.45, up: 2 }); sfx('burn'); sfx('ember'); this.fallT = 0;
    G.ui.banner('the rope burns through', 'The drawbridge falls', 'Up to the first floor'); G.save(); }
  layRamp() { if (this.ramp) return; this.ramp = { a: this.hinge.clone(), b: this.foot.clone(), w: 2.0 }; ramps.push(this.ramp); }
  // the raised bridge is oak and iron: it stops spells
  inPlank(pos) { if (this.S.bridge) return false; const d = v3.copy(pos).sub(this.hinge), u = d.x * this.dir.x + d.z * this.dir.z, s = d.x * this.side.x + d.z * this.side.z;
    return Math.abs(u) < 0.6 && Math.abs(s) < 2.3 && d.y > -0.3 && d.y < PLANK + 0.3; }
  fireAt(pos, r) { const G = this.G; if (!this.here()) return false;
    if (this.inPlank(pos)) { burst(pos, { n: 8, color: 0xffb070, speed: 3, life: 0.3, size: 0.3 }); G.hintOnce('gyre-plank', 'Oak and iron: the drawbridge will not burn. Its rope is tied behind it, out of reach from down here.', 8); return true; }
    if (!this.S.bridge && pos.distanceTo(this.ropeP) < r + 0.9) { this.dropBridge(); return true; }
    if (!this.S.bowl && pos.distanceTo(v3.copy(this.chim).setY(this.bowlTop)) < r + 1.4) { this.S.bowl = 1; this.bowl.light(G, true); sfx('brazier'); rumble(0.5, 0.4, 200); G.hintOnce('gyre-bowl', 'Hot air rises from the chimney. Ride it up and drift into the ring.', 8); G.save(); return true; }
    return false; }
  waterAt(pos) { if (!this.here()) return false; return this.inPlank(pos); }
  solidHit(pos) { return this.here() && this.inPlank(pos); }
  targets(consider, wantFire) { if (!this.here()) return; if (wantFire && !this.S.bowl) consider(v3.copy(this.chim).setY(this.bowlTop).clone(), 0.1); }
  tick(dt) { const G = this.G, pl = G.player, p = pl.pos;
    if (this.fallT >= 0) { this.fallT += dt; const k = Math.min(1, this.fallT / FALL_T), e = k * k; this.plank.rotation.x = e * (Math.PI / 2 + Math.atan2(F1, RUN));
      if (k >= 1) { this.fallT = -1; this.layRamp(); sfx('thud'); G.shake(0.5); rumble(0.9, 0.7, 400); burst(this.foot.clone().setY(this.foot.y + 0.3), { n: 40, color: 0xc8b8a0, speed: 6, life: 0.7, size: 0.5, flat: true }); } }
    if (this.S.bowl) { if (Math.random() < dt * 20) spawn(v3.set(this.chim.x + (Math.random() - 0.5) * 2.4, this.bowlTop + Math.random() * 4, this.chim.z + (Math.random() - 0.5) * 2.4), { x: 0, y: 6 + Math.random() * 4, z: 0 }, { color: 0xffc080, life: 0.9, size: 0.3 });
      if (Math.hypot(p.x - this.chim.x, p.z - this.chim.z) < 2.6 && p.y > this.bowlTop - 0.6 && p.y < this.colP.y + 1.6) pl.lift = Math.max(pl.lift, LIFT); }
    if (p.y > this.y0 + F2 - 1 && Math.hypot(p.x - this.f2.x, p.z - this.f2.z) < 6 && !this.S.bowl) G.hintOnce('gyre-up', 'The top is out of reach. The chimney below could send hot air up past the ring out there.', 8);
    if (p.y > this.y0 + F1 - 1 && Math.hypot(p.x - this.f1.x, p.z - this.f1.z) < 6 && !G.state.ring.turns[this.r1b.i]) G.hintOnce('gyre-turn', 'Its twin up there faces off the edge. The little eye ring here has a twin up there too.', 8); }
}
