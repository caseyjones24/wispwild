// The Waterstair: Weirholm's dungeon, a stone tower of springs on an islet east of the hill. Each floor has a spring of its own
// that splits its water evenly among the channels that are open, like the hill's; a Terra stone in a channel's mouth dams it
// (on a floor too: `terraAt` raises the stone on the floor) and stands while the water presses on it.
//   The ground: the spring runs three ways, to the lock, to a spill off the edge and to a pond. Only all of the water fills
//   the lock to the first floor (stand on its float: your weight seals the drain).
//   The first floor: the spring runs to two spouts off the floor's edge and, behind a shut sluice gate, to a stone pool. Open
//   the gate (gust), dam both spouts, and the pool fills; fire on it makes steam that carries you up through the second floor.
//   The second floor: the spring runs to two spills and to a wheel; while it gets most of the water, the wheel winds a lift
//   up to the top (with you on it). The top: the garrison, and a chest with the Rain Gourd (Tide is ready again twice as fast) and a shard.
// State key `wstair` ({ seen, gate, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders, groundAt } from './world.js';
import { sfx } from './audio.js';
import { burst, spawn, glowSprite } from './fx.js';
import { rumble } from './input.js';

const F1 = 14, F2 = 27, TOP = 38, LOCK_H = F1, STEAM_T = 7, LIFT_Q = 0.6, EASE = 1.4;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3();

export class Waterstair extends Dungeon {
  constructor(G) {
    super(G, { key: 'wstair', isle: 'wstair', home: 'weir', level: 'weir', world: 'weir', short: 'Waterstair', title: 'The Waterstair', where: 'east of Weirholm', tagline: 'Every floor its own spring',
      mission: 'Reach the top of the Waterstair', hint: 'Each floor of the Waterstair has a spring that splits its water like the hill\'s. Dam a channel with Terra, even up on a floor.', stone: 0x8a9298, prize: { name: 'The Rain Gourd', desc: 'Tide is ready again twice as fast', color: 0x5ab0e8 } });
    const C = this.C, y0 = this.y0, at = (x, z, y = 0) => new THREE.Vector3(C.x + x, y0 + y, C.z + z), gat = (x, z, edge) => { const p = at(x, z), y = groundAt(p.x, p.z, y0 + 4); p.y = y === -Infinity || edge ? y0 + 0.2 : y; return p; }, s = G.scene;
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    const woodM = this.woodM = L(0x6a4a2e), stoneM = this.stoneM, darkM = L(0x4a5048);
    this.waterM = new THREE.MeshLambertMaterial({ color: 0x4a9ad8, emissive: 0x123a5a, transparent: true, opacity: 0.88 }); this.fallM = new THREE.MeshLambertMaterial({ color: 0xa8d8f8, emissive: 0x2a5a7a, transparent: true, opacity: 0.8, side: THREE.DoubleSide });
    const mossM = L(0x4a7a4a); const deck = (p, r) => { this.floor(p, p.y, r, 0x7ad0ff); const h = p.y - y0; const col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.5, h, 8), stoneM)); col.position.copy(p).setY(p.y - h / 2 - 0.6); col.castShadow = true;
      for (const t of [0.12, 0.5]) { const band = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.5 - t * 0.4 + 0.06, 1.5 - t * 0.4 + 0.1, 1.2, 8), mossM)); band.position.copy(p).setY(y0 + h * t); } colliders.push({ x: p.x, z: p.z, r: 1.4, top: p.y - 0.8, bottom: y0 - 1 }); };
    this.f1 = at(10, -4, F1); deck(this.f1, 7); this.f2 = at(2, -12.5, F2); deck(this.f2, 6); this.topC = at(-9.5, -15, TOP); deck(this.topC, 5); this.beam(this.topC, 0x5ab0e8);
    // ----- the springs and their channels -----
    this.springs = []; this.edges = [];
    const spring = (id, p) => { const sp = { id, p, outs: [] }; this.springs.push(sp); const g = this.lv(new THREE.Group()); g.position.copy(p);
      const rim = new THREE.Mesh(new THREE.TorusGeometry(1.2, 0.3, 6, 14), stoneM); rim.rotation.x = Math.PI / 2; rim.position.y = 0.3; g.add(rim); const w = new THREE.Mesh(new THREE.CircleGeometry(1.1, 14), this.waterM); w.rotation.x = -Math.PI / 2; w.position.y = 0.3; g.add(w);
      colliders.push({ x: p.x, z: p.z, r: 1.3, top: p.y + 0.5, bottom: p.y - 1 }); return sp; };
    const chan = (sp, id, pts, o = {}) => { const ps = pts.map((q) => q.clone()), e = { id, sp, pts: ps, q: 0, want: 0, ...o }; const a = ps[0], b = ps[1], d = v3.copy(b).sub(a).setY(0).normalize(); e.dam = a.clone().addScaledVector(d, 1.5);
      e.water = []; for (let k = 0; k < ps.length - 1; k++) { const A = ps[k], B = ps[k + 1], len = Math.hypot(B.x - A.x, B.z - A.z), yaw = Math.atan2(B.x - A.x, B.z - A.z), mid = A.clone().lerp(B, 0.5);
        for (const [sx, h, y] of [[2.0, 0.3, -0.1], [0.3, 0.62, 0.25]]) for (const off of (sx < 1 ? [-0.84, 0.84] : [0])) { const m = this.lv(new THREE.Mesh(new THREE.BoxGeometry(sx, h, len + 0.05), stoneM)); m.position.copy(mid).add(v4.set(Math.cos(yaw) * off, y, -Math.sin(yaw) * off)); m.rotation.y = yaw; }
        const w = this.lv(new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.16, len + 0.05), this.waterM)); w.position.copy(mid).setY(mid.y + 0.12); w.rotation.y = yaw; e.water.push(w); }
      if (o.fall) { const end = ps[ps.length - 1], f = this.lv(new THREE.Mesh(new THREE.PlaneGeometry(1.4, 1), this.fallM)); f.geometry.translate(0, -0.5, 0); f.position.copy(end).setY(end.y + 0.15); f.rotation.y = Math.atan2(end.x - ps[ps.length - 2].x, end.z - ps[ps.length - 2].z); f.scale.y = o.fall; e.fallM = f; }
      if (o.fall) { const end = ps[ps.length - 1], gy = groundAt(end.x, end.z, end.y - 1); if (gy > end.y - o.fall - 2) { const fm = this.lv(new THREE.Mesh(new THREE.CircleGeometry(1.5, 12), new THREE.MeshBasicMaterial({ color: 0xe8f6ff, transparent: true, opacity: 0.75 }))); fm.rotation.x = -Math.PI / 2; fm.position.set(end.x, gy + 0.08, end.z); e.foam = fm; } }
      sp.outs.push(e); this.edges.push(e); return e; };
    // the ground: to the lock, a spill off the north-west edge, a pond
    const s0 = spring('s0', gat(-6, 2)); const lk = this.lockC = at(6, 8); lk.y = groundAt(lk.x, lk.z, y0 + 4);
    chan(s0, 'lock', [gat(-4.8, 2.6), gat(2.6, 7.4)]); chan(s0, 'spill', [gat(-6, 0.8), gat(-6, -14), gat(-11, -24.5, true)], { fall: 16 }); /* out past the edge, into the cloud sea */ this.pond = gat(-14, 10); chan(s0, 'pond', [gat(-7.2, 2.6), gat(-12.4, 8.8)]);
    { const g = this.lv(new THREE.Group()); g.position.copy(this.pond); const r = new THREE.Mesh(new THREE.TorusGeometry(2.2, 0.3, 6, 16), stoneM); r.rotation.x = Math.PI / 2; r.position.y = 0.2; g.add(r); const w = new THREE.Mesh(new THREE.CircleGeometry(2.1, 16), this.waterM); w.rotation.x = -Math.PI / 2; w.position.y = 0.15; g.add(w); }
    // the lock: a hollow tower of posts; its float rises with your weight on it, to its share of the water
    { const R = 3.4, H = LOCK_H, top = lk.y + H + 0.3, g = this.lv(new THREE.Group()); g.position.copy(lk); const n = 14;
      for (let k = 0; k < n; k++) { const a = k / n * Math.PI * 2; if (Math.abs(Math.atan2(Math.sin(a - Math.PI), Math.cos(a - Math.PI))) < 0.3) continue; // the door faces west, to the spring
        const x = Math.cos(a) * R, z = Math.sin(a) * R, c = new THREE.Mesh(new THREE.BoxGeometry(1.7, H + 1, 0.8), stoneM); c.position.set(x, (H + 1) / 2, z); c.rotation.y = -a + Math.PI / 2; c.castShadow = true; g.add(c); colliders.push({ x: lk.x + x, z: lk.z + z, r: 0.85, top: top - 0.3 }); }
      const lin = new THREE.Mesh(new THREE.BoxGeometry(1.0, 1.0, 2.2), darkM); lin.position.set(-R, 3.2, 0); g.add(lin);
      this.lockWater = new THREE.Mesh(new THREE.CylinderGeometry(R - 0.5, R - 0.5, 1, 18), this.waterM); g.add(this.lockWater);
      const fl = this.float = new THREE.Group(); g.add(fl); fl.add(new THREE.Mesh(new THREE.CylinderGeometry(2.3, 2.3, 0.5, 12), woodM));
      this.floatPf = { x: lk.x, z: lk.z, r: 2.3, top: lk.y + 0.3, bottom: lk.y - 0.15, solid: true, vy: 0 }; G.platforms.push(this.floatPf); this.lockLevel = 0;
      const to = v3.copy(this.f1).sub(lk).setY(0).normalize(), bp = lk.clone().addScaledVector(to, R + 2.2); bp.y = top; const bal = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(2.4, 1.9, 0.6, 12), stoneM)); bal.position.copy(bp).setY(top - 0.3);
      G.platforms.push({ x: bp.x, z: bp.z, r: 2.4, top, bottom: top - 0.5, solid: true }); }
    // the first floor: two spouts off the edge, and the gated channel to the pool
    const f1 = this.f1, s1 = spring('s1', f1.clone().add(v3.set(1, 0, 0.5))); this.poolC = f1.clone().add(v3.set(-3.6, 0, -3.4));
    chan(s1, 'south', [f1.clone().add(v3.set(1, 0, 1.7)), f1.clone().add(v3.set(1, 0, 7.4))], { fall: F1 }); chan(s1, 'east', [f1.clone().add(v3.set(2.2, 0, 0.5)), f1.clone().add(v3.set(7.4, 0, 0.5))], { fall: F1 });
    const toPool = chan(s1, 'pool', [f1.clone().add(v3.set(-0.2, 0, -0.2)), this.poolC.clone().add(v3.set(1.6, 0, 1.4))], { gated: true });
    { const p = toPool.pts[0].clone().lerp(toPool.pts[1], 0.55), yaw = Math.atan2(toPool.pts[1].x - toPool.pts[0].x, toPool.pts[1].z - toPool.pts[0].z), g = this.lv(new THREE.Group()); g.position.copy(p); g.rotation.y = yaw; this.gateAt = p;
      for (const sd of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.35, 2.2, 0.35), woodM); post.position.set(sd * 1.1, 1.1, 0); g.add(post); }
      const hinge = new THREE.Group(); hinge.position.set(-1.0, 0, 0); g.add(hinge); const leaf = new THREE.Mesh(new THREE.BoxGeometry(2.0, 1.5, 0.22), woodM); leaf.position.set(1.0, 0.8, 0); hinge.add(leaf); this.gateLeaf = hinge; this.gateA = 0; }
    { const g = this.lv(new THREE.Group()); g.position.copy(this.poolC); const r = new THREE.Mesh(new THREE.TorusGeometry(2.0, 0.35, 6, 16), stoneM); r.rotation.x = Math.PI / 2; r.position.y = 0.35; g.add(r);
      this.poolW = new THREE.Mesh(new THREE.CircleGeometry(1.9, 16), this.waterM); this.poolW.rotation.x = -Math.PI / 2; g.add(this.poolW); this.poolLevel = 0; this.steamT = 0; }
    // the second floor: two spills, and the channel to the wheel that winds the lift
    const f2 = this.f2, s2 = spring('s2', f2.clone().add(v3.set(0, 0, -1.5))); // away from the steam, which rises past the floor's south-east rim
    chan(s2, 'north', [f2.clone().add(v3.set(0, 0, -2.9)), f2.clone().add(v3.set(0, 0, -6.4))], { fall: F2 }); chan(s2, 'eastF2', [f2.clone().add(v3.set(1.4, 0, -1.5)), f2.clone().add(v3.set(6.4, 0, -1.5))], { fall: F2 });
    this.wheelAt = f2.clone().add(v3.set(-3.4, 0, 2.6)); chan(s2, 'wheel', [f2.clone().add(v3.set(-1.1, 0, -0.6)), this.wheelAt.clone().add(v3.set(1.2, 0, -0.6))]);
    { const g = this.lv(new THREE.Group()); g.position.copy(this.wheelAt); this.wheel = new THREE.Group(); this.wheel.position.set(0, 1.9, 0); g.add(this.wheel);
      this.wheel.add(new THREE.Mesh(new THREE.TorusGeometry(1.7, 0.14, 5, 16), woodM)); for (let k = 0; k < 8; k++) { const a = k / 8 * Math.PI * 2, pad = new THREE.Mesh(new THREE.BoxGeometry(0.7, 0.1, 1.0), woodM); pad.position.set(Math.cos(a) * 1.75, Math.sin(a) * 1.75, 0); pad.rotation.z = a; this.wheel.add(pad); }
      for (const sd of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.3, 2.2, 0.3), darkM); post.position.set(0, 1.1, sd * 0.7); g.add(post); } colliders.push({ x: this.wheelAt.x, z: this.wheelAt.z, r: 1.4, top: this.wheelAt.y + 3.6, bottom: this.wheelAt.y - 1 }); this.wheelA = 0; }
    // the lift: a wooden cage floor on a chain, from the second floor's west rim up to the top's edge
    { const lp = this.liftAt = f2.clone().add(v3.set(-5.6, 0, -2.4)); this.liftK = 0; const g = this.liftG = this.lv(new THREE.Group()); g.position.copy(lp);
      g.add(new THREE.Mesh(new THREE.CylinderGeometry(1.7, 1.7, 0.35, 10), woodM)); for (let k = 0; k < 4; k++) { const a = k / 4 * Math.PI * 2 + 0.4, rail = new THREE.Mesh(new THREE.BoxGeometry(0.12, 1.0, 0.12), darkM); rail.position.set(Math.cos(a) * 1.6, 0.5, Math.sin(a) * 1.6); g.add(rail); }
      this.chain = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, 1, 4), darkM)); this.liftPf = { x: lp.x, z: lp.z, r: 1.7, top: lp.y + 0.18, bottom: lp.y - 0.3, solid: true, vy: 0 }; G.platforms.push(this.liftPf);
      const arm = this.lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, 0.3, 3.2), darkM)); arm.position.copy(lp).setY(y0 + TOP + 4); }
    this.makeChest(this.topC.clone().add(v3.set(0, 0, -1.5)), 0x5a4a3a, 0x5ab0e8);
  }
  get gateOpen() { return !!this.S.gate; }
  dammed(e) { const ps = this.G.spells?.pillars || []; return ps.find((p) => p.life > 0 && Math.hypot(p.x - e.dam.x, p.z - e.dam.z) < p.r + 0.4 && Math.abs(p.base - e.dam.y) < 2) || null; }
  open(e) { return !this.dammed(e) && !(e.gated && !this.gateOpen); }
  flow(dt) { for (const sp of this.springs) { const op = sp.outs.filter((e) => this.open(e));
    for (const e of sp.outs) { e.want = op.includes(e) ? 1 / op.length : 0; const p = this.dammed(e); if (p && p.life > 0.5) p.life = Math.max(p.life, 1.5); e.q += Math.max(-EASE * dt, Math.min(EASE * dt, e.want - e.q)); if (e.q < 0.004) e.q = 0;
      const k = e.q < 0.01 ? 0 : 0.35 + 0.65 * e.q; for (const w of e.water) { w.visible = k > 0; w.scale.set(k, 0.6 + e.q * 1.6, 1); } if (e.fallM) e.fallM.visible = k > 0; if (e.foam) e.foam.visible = k > 0; } } }
  q(id) { return this.edges.find((e) => e.id === id).q; }
  restoreMore() { this.gateA = this.S.gate ? 1 : 0; }
  prize() { this.G.ui.hint('The Rain Gourd: Tide is ready again twice as fast.', 6); }
  // a Terra stone on a dam spot of a floor stands on the floor (the plain cast would raise it from the ground below)
  terraAt(t) { if (!this.here()) return false; for (const e of this.edges) if (!this.dammed(e) && Math.hypot(t.x - e.dam.x, t.z - e.dam.z) < 0.6 && Math.abs(t.y - e.dam.y) < 1.5 && e.dam.y > this.y0 + 4) { this.G.spells.stone(e.dam.x, e.dam.y, e.dam.z); return true; } return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, pl = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind;
    if (k === 'terra') for (const e of this.edges) { if (this.dammed(e)) continue; const d = Math.hypot(e.dam.x - pl.x, e.dam.z - pl.z); if (d > 1.2 && d < 8 && Math.abs(e.dam.y - pl.y) < 2.5) consider(e.dam.clone(), 0.3); }
    if ((k === 'ember' || k === 'fire') && this.poolLevel > 0.6 && this.steamT <= 0 && Math.abs(this.poolC.y - pl.y) < 3) { const c = this.poolC, d = Math.hypot(pl.x - c.x, pl.z - c.z); consider(d < 2.2 ? c.clone().add(v4.set(Math.sin(G.player.yaw) * 1.6, 0.4, Math.cos(G.player.yaw) * 1.6)) : c.clone().setY(c.y + 0.4), 0.2); } }
  fireAt(pos, r) { if (!this.here()) return false; const c = this.poolC;
    if (this.poolLevel > 0.6 && this.steamT <= 0 && Math.hypot(pos.x - c.x, pos.z - c.z) < 2.2 + r && Math.abs(pos.y - c.y) < 2.5) { this.steamT = STEAM_T; this.poolLevel = 0.4; sfx('burn'); sfx('splash', 0.5); burst(c.clone().setY(c.y + 1), { n: 60, color: 0xf0f4f8, speed: 6, life: 1.4, size: 0.9, up: 6 }); this.G.hintOnce('wstair-steam', 'Steam! Ride it up.', 5); return true; }
    return false; }
  gust(pl, f) { if (!this.here()) return; const g = this.gateAt, dx = g.x - pl.pos.x, dz = g.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < 8 && Math.abs(g.y - pl.pos.y) < 4 && (dx * f.x + dz * f.z) / (d || 1) > 0.5) { this.S.gate = this.S.gate ? 0 : 1; sfx('clang'); this.G.ui.hint(this.S.gate ? 'The sluice gate swings open' : 'The sluice gate swings shut', 2.5); this.G.save(); } }
  tick(dt) {
    const G = this.G, S = this.S, pl = G.player, p = pl.pos; this.flow(dt);
    this.gateA += ((S.gate ? 1 : 0) - this.gateA) * Math.min(1, dt * 4); this.gateLeaf.rotation.y = -this.gateA * 1.5;
    // the lock
    { const aboard = pl.standingOn === this.floatPf, want = aboard ? LOCK_H * Math.min(1, this.q('lock') / 0.98) : 0, was = this.lockLevel; this.lockLevel += Math.max(-(aboard ? 0.6 : 2.5) * dt, Math.min(2.4 * dt, want - this.lockLevel)); const y = this.lockC.y + 0.3 + this.lockLevel;
      this.floatPf.vy = (this.lockLevel - was) / Math.max(dt, 1e-4); this.floatPf.top = y; this.floatPf.bottom = y - 0.45; this.float.position.y = y - this.lockC.y - 0.25; this.lockWater.scale.y = Math.max(0.01, this.lockLevel + 0.2); this.lockWater.position.y = (this.lockLevel + 0.2) / 2;
      if (aboard) G.hintOnce('wstair-lock', 'The lock fills only as high as its share of the spring. Send it all the water.', 8); }
    // the pool and its steam
    { const q = this.q('pool'); if (q >= 0.45) this.poolLevel = Math.min(1, this.poolLevel + dt * 0.4 * q); this.poolW.position.y = 0.05 + this.poolLevel * 0.45; this.poolW.visible = this.poolLevel > 0.02;
      if (this.steamT > 0) { this.steamT -= dt; const c = this.poolC; if (Math.random() < dt * 30) spawn(v3.set(c.x + (Math.random() - 0.5) * 3, c.y + 0.6, c.z + (Math.random() - 0.5) * 3), { x: 0, y: 8 + Math.random() * 6, z: 0 }, { color: 0xf0f4f8, life: 2.0, size: 1.0 });
        if (Math.hypot(p.x - c.x, p.z - c.z) < 3.6 && p.y > c.y - 0.5 && p.y < this.y0 + F2 + 4 && !G.ray?.riding) { pl.lift = Math.max(pl.lift, 15); pl.vel.x += (c.x - p.x) * dt * 2; pl.vel.z += (c.z - p.z) * dt * 2; if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; } } } }
    // the wheel winds the lift
    { const q = this.q('wheel'), was = this.liftK; this.wheelA += dt * q * 2.4; this.wheel.rotation.z = this.wheelA; const aboard = pl.standingOn === this.liftPf; if (aboard && q >= LIFT_Q) this.liftK = Math.min(1, this.liftK + dt * 0.11); else if (!aboard || q < LIFT_Q) this.liftK = Math.max(0, this.liftK - dt * (aboard ? 0.05 : 0.12)); // it winds up only with you on it
      const y = this.liftAt.y + this.liftK * (TOP - F2); this.liftPf.vy = (this.liftK - was) * (TOP - F2) / Math.max(dt, 1e-4); this.liftPf.top = y + 0.18; this.liftPf.bottom = y - 0.3; this.liftG.position.y = y;
      const ty = this.y0 + TOP + 4; this.chain.position.set(this.liftAt.x, (y + ty) / 2, this.liftAt.z); this.chain.scale.y = Math.max(0.1, ty - y);
      if (q < LIFT_Q && pl.standingOn === this.liftPf) G.hintOnce('wstair-lift', 'The wheel turns, but too weakly to wind the lift. Send it more of the spring.', 6); }
    // spray where water falls off a floor
    for (const e of this.edges) if (e.fallM && e.q > 0.05 && Math.random() < dt * 4) { const end = e.pts[e.pts.length - 1]; spawn(v3.copy(end).setY(end.y - 1), { x: (Math.random() - 0.5) * 2, y: -2, z: (Math.random() - 0.5) * 2 }, { color: 0xe8f4ff, life: 0.6, size: 0.35 }); }
  }
}
