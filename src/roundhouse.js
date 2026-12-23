// The Roundhouse: Trundlewick's dungeon, an engine shed of timber floors round a brick stack on an islet east of the quarry,
// with a water tower beside it. Its carts and rails are Trundlewick's own (`Trun.mkRail`, `cart`, `drawRails`), so they keep
// the quarry's rules: gravity, steam, a gust's shove, a Terra pillar on a line is a buffer, carts that meet knock together.
//   The ground: the hoist. A cart waits at the top of a steep chute, its brake held by a cord pegged to a stake on the
//   ground; the cage beside the stack hangs from the same rope. Burn the cord: the cart runs down the chute and the cage
//   goes up to the first floor. (Steam the cart back up the chute and the cage comes down; the cord ties itself.)
//   The first floor: a cart on a line that spirals up round the stack, past the second floor and on to a broken end in
//   mid-air. Steam it up and, as you come round beside the second floor, raise Terra on the stone corbel under the rails:
//   the pillar is a buffer and you stop beside the floor.
//   The second floor: a wagon with no kettle at the foot of a ramp to a catapult lip, too steep for a gust to push it up.
//   The cart behind it has a kettle: ride the wagon and steam that cart into it. The knock passes the speed on, the wagon
//   climbs the ramp and the lip throws you onto the water tower. The top: the garrison, and the Engineer's Goggles.
// State key `round` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders } from './world.js';
import { sfx } from './audio.js';
import { burst, glowSprite, spawn } from './fx.js';
import { RAIL } from './trun.js';

const F1 = 9, F2 = 18, TOP = 27, R1 = 7, R2 = 7.8, HR = 9.6, CAGE_R = 8.3, CHUTE_R = 10.6, STACK_R = 2.2;
const HOIST_A = 4, HOIST_V = 5.5;   // the loaded rope slows the cart running down the chute
const KICK = { up: 24, h: 9, fixed: true };
const v3 = new THREE.Vector3();
const UP = new THREE.Vector3(0, 1, 0);

export class Roundhouse extends Dungeon {
  constructor(G) {
    super(G, { key: 'round', isle: 'tround', home: 'trun', level: 'trun', world: 'trun', short: 'Roundhouse', title: 'The Roundhouse', where: 'east of Trundlewick', tagline: 'Every line leads up',
      mission: 'Reach the top of the Roundhouse', hint: 'The Roundhouse keeps the quarry\'s rules. And a rope that holds one thing down can pull another up.', stone: 0x8a7a6a,
      prize: { name: 'The Engineer\'s Goggles', desc: 'Your spells find their mark a quarter further off', color: 0xd0a050 } });
    const Tr = this.Tr = G.trun, O = this.C, y0 = this.y0, H = RAIL.RAIL_H;
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    const woodM = L(0x6a4a32), brickM = L(0x8a4a3a), ironM = L(0x4a4a52), tankM = L(0x7a5a3a), hoopM = L(0x3a3a40), ropeM = L(0xc8b088);
    const lv = this.lv, col = (c) => { colliders.push(c); return c; };
    const pol = (a, r, y) => new THREE.Vector3(O.x + Math.cos(a) * r, y, O.z + Math.sin(a) * r);
    const stretch = (m, a, b) => { m.position.copy(a).add(b).multiplyScalar(0.5); const d = v3.copy(b).sub(a), l = d.length(); m.scale.set(1, Math.max(0.01, l), 1); if (l > 1e-4) m.quaternion.setFromUnitVectors(UP, d.multiplyScalar(1 / l)); };
    this.stretch = stretch;
    // where things stand round the stack: the cage faces the stepping stones, the water tower is a third of the way round
    const aIn = Math.atan2(-this.dir.z, -this.dir.x), aC = this.aC = aIn + 0.5, aW = aC + 1.2;
    // ----- the shed: two floors round the brick stack -----
    this.floor(O.clone().setY(y0 + F1), y0 + F1, R1, 0xffc080); this.floor(O.clone().setY(y0 + F2), y0 + F2, R2, 0xffc080);
    { const st = lv(new THREE.Mesh(new THREE.CylinderGeometry(STACK_R * 0.85, STACK_R, F2 + 10, 10), brickM)); st.position.set(O.x, y0 + (F2 + 10) / 2 - 1, O.z); st.castShadow = st.receiveShadow = true; st.userData.look = 'brick';
      col({ x: O.x, z: O.z, r: STACK_R + 0.1, top: y0 + F2 + 9, bottom: y0 - 2 }); this.stackTop = new THREE.Vector3(O.x, y0 + F2 + 9, O.z);
      for (const [hy, rr] of [[F2 + 8.6, STACK_R * 0.95], [F2 + 4, STACK_R * 0.93], [F1 + 4, STACK_R * 0.97]]) { const b = lv(new THREE.Mesh(new THREE.CylinderGeometry(rr, rr, 0.45, 10), hy > F2 + 8 ? ironM : L(0x6a3a2e))); b.position.set(O.x, y0 + hy, O.z); } // bands, and an iron cap
      for (let k = 0; k < 6; k++) { const a = aC + Math.PI / 6 + k * Math.PI / 3; // posts under each floor
        for (const [yb, yt, r] of [[y0 - 0.5, y0 + F1 - 1.2, 5.2], [y0 + F1, y0 + F2 - 1.2, 5.4]]) { const p = pol(a, r, 0), m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.7, yt - yb, 0.7), woodM)); m.position.set(p.x, (yb + yt) / 2, p.z); m.castShadow = true; col({ x: p.x, z: p.z, r: 0.5, top: yt, bottom: yb }); } } }
    // ----- the hoist: the cage, the chute and its cart, the cord to the stake -----
    { const tg = new THREE.Vector3(Math.sin(aC), 0, -Math.cos(aC)), A0 = pol(aC, CHUTE_R, y0 + F1 + H), at = (d, y) => A0.clone().addScaledVector(tg, d).setY(y);
      const ch = this.chute = Tr.mkRail('round-chute', [A0, at(2, A0.y), at(14, NaN), at(17, NaN)]); Tr.drawRails([ch]); Tr.buffer(ch, 'a'); Tr.buffer(ch, 'b');
      const c = this.hoist = Tr.cart('round-hoist', ch, 1.2); this.s0 = 1.2; this.s1 = ch.len - 1.3; this.tied = true;
      c.drive = (q, dt) => { if (this.tied || q.steamT > 0) return false; q.v = Math.min(HOIST_V, q.v + HOIST_A * dt); return true; };
      const cg = this.cageAt = pol(aC, CAGE_R, y0); const g = this.cage = lv(new THREE.Group()); g.position.copy(cg);
      const plate = new THREE.Mesh(new THREE.BoxGeometry(2.5, 0.22, 2.5), ironM); plate.position.y = -0.11; plate.rotation.y = -aC; g.add(plate);
      for (const [x, z] of [[-1.15, -1.15], [1.15, -1.15], [-1.15, 1.15], [1.15, 1.15]]) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.14, 2.6, 0.14), ironM); b.position.set(x, 1.3, z); b.position.applyAxisAngle(UP, -aC); g.add(b); }
      const roof = new THREE.Mesh(new THREE.BoxGeometry(2.5, 0.16, 2.5), ironM); roof.position.y = 2.6; roof.rotation.y = -aC; g.add(roof);
      this.cagePf = { x: cg.x, z: cg.z, r: 1.35, top: y0 + 0.25, bottom: y0 - 0.2, solid: true, vy: 0 }; G.platforms.push(this.cagePf);
      // the gantry from the stack over the cage to the chute's head, with a pulley over each
      const gy = y0 + F1 + 3.6, ga = pol(aC, STACK_R, gy), gb = pol(aC, CHUTE_R + 0.6, gy), beam = lv(new THREE.Mesh(new THREE.BoxGeometry(0.5, 1, 0.5), woodM)); stretch(beam, ga, gb); beam.castShadow = true;
      this.pul1 = pol(aC, CAGE_R, gy - 0.5); this.pul2 = pol(aC, CHUTE_R, gy - 0.5);
      for (const p of [this.pul1, this.pul2]) { const w = lv(new THREE.Mesh(new THREE.TorusGeometry(0.45, 0.12, 6, 12), ironM)); w.position.copy(p); w.rotation.y = -aC; }
      const rg = new THREE.CylinderGeometry(0.06, 0.06, 1, 5); this.rope1 = lv(new THREE.Mesh(rg, ropeM)); this.rope2 = lv(new THREE.Mesh(rg, ropeM)); this.cord = lv(new THREE.Mesh(rg, ropeM));
      // the stake the brake cord is pegged to, out on the ground beside the chute
      const sk = this.stake = at(6, 0).addScaledVector(v3.set(Math.cos(aC), 0, Math.sin(aC)), 3); sk.y = Tr.gy(sk.x, sk.z); const stm = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.2, 1.2, 6), woodM)); stm.position.copy(sk).setY(sk.y + 0.6);
      this.stakeTop = sk.clone().setY(sk.y + 1.0); this.stakeGlow = glowSprite(0xffd080, 0.8, 0.7); this.stakeGlow.position.copy(this.stakeTop); lv(this.stakeGlow); }
    // ----- the spiral: from the first floor up round the stack, past the second floor to a broken end -----
    { const s0 = aC - 3.15, s1 = s0 + 0.75, s2 = s1 + 4.3, s3 = s2 + 0.8, yA = y0 + F1 + H, yB = y0 + F2 - 0.65, pts = [pol(s0, 3.6, yA), pol(s0 + 0.12, 6.0, yA), pol(s0 + 0.42, 8.6, yA)];
      for (let a = s1; a < s2 - 1e-6; a += 0.25) pts.push(pol(a, HR, yA + (a - s1) / (s2 - s1) * (yB - yA)));
      for (let a = s2; a <= s3 + 1e-6; a += 0.2) pts.push(pol(a, HR, yB));
      pts.push(pol(s3 + 0.2, HR + 1.0, yB), pol(s3 + 0.38, HR + 2.6, yB), pol(s3 + 0.5, HR + 4.2, yB));
      const sp = this.spiral = Tr.mkRail('round-spiral', pts); sp.b = { broken: true, hint: ['round-broken', 'The line runs out in mid-air. Stop the cart beside the floor: Terra on the stone corbel under the rails, as you come round.'] };
      Tr.drawRails([sp], { noPosts: true }); Tr.buffer(sp, 'a');
      // posts from the ground (none by the cage or over the chute), and the snapped rails at the end
      for (let a = s1 + 0.3; a < s3 + 0.1; a += 0.55) { const da = Math.atan2(Math.sin(a - aC), Math.cos(a - aC)); if (da > -0.75 && da < 0.5) continue; const top = yA + Math.min(1, (a - s1) / (s2 - s1)) * (yB - yA) - 0.25;
        for (const r of [HR - 0.85, HR + 0.85]) { const p = pol(a, r, 0), m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.35, top - y0 + 0.5, 0.35), woodM)); m.position.set(p.x, (top + y0 - 0.5) / 2, p.z); m.castShadow = true; col({ x: p.x, z: p.z, r: 0.3, top, bottom: y0 - 1 }); } }
      { const e = Tr.at(sp, sp.len, new THREE.Vector3()), t = Tr.tan(sp, sp.len, new THREE.Vector3()); for (const s of [-0.62, 0.62]) { const m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.13, 0.14, 1.4), this.Tr.steelM)); m.position.copy(e).add(v3.set(-t.z * s, -0.35, t.x * s)).addScaledVector(t, 0.5); m.rotation.y = Math.atan2(t.x, t.z); m.rotation.x = 0.7 + s; } }
      // the corbel near the end of the level stretch: a pillar raised on it is a buffer
      let best = 0, bd = 1e9; const cp = pol(s3 - 0.06, HR, yB); for (let i = 0; i < sp.pts.length; i++) { const d = sp.pts[i].distanceTo(cp); if (d < bd) { bd = d; best = sp.cum[i]; } } this.corbelS = best;
      const q = Tr.at(sp, best, new THREE.Vector3()); this.corbel = q.clone().setY(q.y - 0.3);
      const cb = lv(new THREE.Mesh(new THREE.BoxGeometry(1.6, 1.0, 1.6), this.stoneM)); cb.position.copy(this.corbel).setY(this.corbel.y - 0.75); cb.rotation.y = -(s3 - 0.06); cb.castShadow = true;
      const kn = lv(new THREE.Mesh(new THREE.ConeGeometry(0.8, 1.6, 4), this.stoneM)); kn.position.copy(this.corbel).setY(this.corbel.y - 2.0); kn.rotation.x = Math.PI; kn.rotation.y = -(s3 - 0.06) + 0.785;
      this.corbelGlow = glowSprite(0xc0e070, 0.9, 0.6); this.corbelGlow.position.copy(this.corbel).setY(this.corbel.y - 0.2).addScaledVector(v3.set(Math.cos(s3), 0, Math.sin(s3)), 0.9); lv(this.corbelGlow);
      this.lift = Tr.cart('round-lift', sp, 1.2); { const a = pol(s2, HR, yB); let bs = 0, bd2 = 1e9; for (let i = 0; i < sp.pts.length; i++) { const d = sp.pts[i].distanceTo(a); if (d < bd2) { bd2 = d; bs = sp.cum[i]; } } this.levelS = bs; } }
    // ----- the second floor: the kettle cart, the wagon, the ramp and the lip, toward the water tower -----
    { const u = new THREE.Vector3(Math.cos(aW), 0, Math.sin(aW)), n = new THREE.Vector3(-u.z, 0, u.x), Q = (x, y) => O.clone().addScaledVector(u, x).addScaledVector(n, -3.4).setY(y), yF = y0 + F2 + H;
      const k2 = this.knock = Tr.mkRail('round-knock', [Q(-6.4, yF), Q(1.2, yF), Q(6.6, yF + 1.8)]); k2.b = { kick: KICK }; Tr.drawRails([k2], { noPosts: true }); Tr.buffer(k2, 'a'); Tr.buffer(k2, 'b');
      for (const x of [2.6, 4.2, 5.8]) { // the ramp stands on trestles
        const h = (x - 1.2) / 5.4 * 1.8; for (const e of [-0.8, 0.8]) { const p = Q(x, 0).addScaledVector(n, e), m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, h + 0.3, 0.3), woodM)); m.position.set(p.x, y0 + F2 + h / 2, p.z); } }
      this.kettleCart = Tr.cart('round-kettle', k2, 1.2); this.wagon = Tr.cart('round-wagon', k2, 7.0, { flat: true }); this.u = u; this.n = n;
      // the kettle cart rolls back to its buffer when it is not under steam (the floor slopes to the stack), and a catch keeps the wagon from rolling back past its place
      this.kettleCart.drive = (q, dt) => { if (q.steamT > 0) return false; if (q.s > q.home.s + 0.02) q.v = Math.max(-2.5, Math.min(q.v, 0) - 3 * dt); else { q.v = 0; q.s = q.home.s; q.held = true; } return true; };
      { const hp = Tr.at(k2, 7.0 - 1.3, new THREE.Vector3()), t = Tr.tan(k2, 5.7, new THREE.Vector3()); for (const e of [-0.95, 0.95]) { const m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.22, 0.5, 0.22), L(0xd0a040))); m.position.copy(hp).add(v3.set(-t.z * e, 0.1, t.x * e)); } }
      // the water tower: a tank on four legs, its lid the top
      const W = this.W = O.clone().addScaledVector(u, 16.8).addScaledVector(n, -3.4); W.y = y0 + TOP; const tr = 5.6;
      const tank = lv(new THREE.Mesh(new THREE.CylinderGeometry(tr - 0.1, tr - 0.1, 4.4, 20), tankM)); tank.position.set(W.x, y0 + TOP - 1.2 - 2.2, W.z); tank.castShadow = tank.receiveShadow = true;
      for (const hy of [-1.6, 0, 1.6]) { const h = new THREE.Mesh(new THREE.TorusGeometry(tr, 0.1, 4, 28), hoopM); h.rotation.x = Math.PI / 2; h.position.y = hy; tank.add(h); }
      const bot = y0 + TOP - 1.2 - 4.4; for (let k = 0; k < 4; k++) { const a = aW + Math.PI / 4 + k * Math.PI / 2, x = W.x + Math.cos(a) * 3.8, z = W.z + Math.sin(a) * 3.8, m = lv(new THREE.Mesh(new THREE.BoxGeometry(0.8, bot - y0 + 1, 0.8), woodM)); m.position.set(x, (bot + y0 - 1) / 2, z); m.castShadow = true; col({ x, z, r: 0.55, top: bot, bottom: y0 - 1 }); }
      const spout = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.25, 0.25, 4, 6), ironM)); spout.position.copy(W).addScaledVector(u, -tr - 0.4).setY(bot + 0.6); spout.rotation.z = 0.0;
      col({ x: W.x, z: W.z, r: tr, top: y0 + TOP - 1.3, bottom: bot }); this.floor(W, y0 + TOP, tr + 0.1, 0xffd080);
      this.makeChest(W.clone().addScaledVector(u, 1.6), 0x6a4a32, 0xd0a050); this.beam(W.clone(), 0xffc070); }
    this.resets = [this.lift, this.kettleCart, this.wagon]; this.decks = [{ x: this.C.x, z: this.C.z, r: R1, top: y0 + F1 }, { x: this.C.x, z: this.C.z, r: R2, top: y0 + F2 }, { x: this.W.x, z: this.W.z, r: 5.7, top: y0 + TOP }];
  }
  // ----- the spells -----
  fireAt(pos, r) { if (!this.here() || !this.tied) return false; if (pos.distanceTo(this.stakeTop) > 1.4 + r) return false; this.release(); return true; }
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; } // a splash lands on a floor, not through it
  release() { const G = this.G, c = this.hoist; this.tied = false; this.relAt = this.t; c.held = false; c.v = Math.max(c.v, 0.6); sfx('burn'); this.cord.visible = false;
    burst(this.stakeTop.clone(), { n: 20, color: 0xffa040, speed: 3, life: 0.6, size: 0.4 }); for (let k = 1; k < 6; k++) burst(this.stakeTop.clone().lerp(this.Tr.kettleAt(c), k / 6), { n: 4, color: 0xffa040, speed: 1, life: 0.5, size: 0.35 });
    G.hintOnce('round-cord', 'The cord burns through, and the cart runs. The rope it hangs from lifts the cage.', 7); }
  terraAt(t) { if (!this.here()) return false; const c = this.corbel; if (Math.hypot(t.x - c.x, t.z - c.z) > 1.6 || Math.abs(t.y - c.y) > 2.2) return false;
    this.G.spells.stone(c.x, c.y, c.z); this.G.hintOnce('round-corbel', 'A stone on the line: the cart stops at it, beside the floor.', 6); return true; }
  targets(consider, wantFire) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : G.spells.kind;
    if ((k === 'ember' || k === 'fire') && this.tied && p.distanceTo(this.stakeTop) < 26) consider(this.stakeTop.clone(), 0.5);
    if (k === 'terra' && Math.hypot(this.corbel.x - p.x, this.corbel.z - p.z) < 9 && Math.abs(this.corbel.y - p.y) < 4) consider(this.corbel.clone().setY(this.corbel.y + 0.3), this.Tr.riding(this.lift) ? 2 : 0.6); }
  tick(dt) {
    const G = this.G, Tr = this.Tr, p = G.player.pos, c = this.hoist, y0 = this.y0;
    // the hoist: the cord ties itself when the cart is back at the head of the chute; the cage hangs from the cart's rope
    if (this.tied) { c.s = this.s0; c.v = 0; c.held = true; Tr.place(c); } else if (!c.off && c.s < this.s0 + 0.3 && (c.v < 0 || this.t - (this.relAt ?? -9) > 1.5)) { this.tied = true; c.s = this.s0; c.v = 0; c.held = true; c.steamT = 0; Tr.place(c); sfx('clang'); this.cord.visible = true; }
    const k = Math.max(0, Math.min(1, (c.s - this.s0) / (this.s1 - this.s0))), top = y0 + 0.25 + (F1 - 0.25) * k, pf = this.cagePf; pf.vy = dt > 0 ? (top - pf.top) / dt : 0; pf.top = top; pf.bottom = top - 0.45; this.cage.position.y = top;
    if (Math.abs(pf.vy) < 0.01) pf.vy = 0;
    this.stretch(this.rope1, v3.copy(this.cage.position).setY(top + 2.6), this.pul1); const kt = Tr.kettleAt(c).clone(); this.stretch(this.rope2, this.pul2, kt.setY(c.pos.y + 1.2));
    if (this.tied) this.stretch(this.cord, c.pos.clone().setY(c.pos.y + 0.7), this.stakeTop); this.stakeGlow.scale.setScalar(this.tied ? 0.8 + Math.sin(this.t * 4) * 0.15 : 0.01);
    this.corbelGlow.scale.setScalar(0.7 + Math.sin(this.t * 3) * 0.12);
    if (Math.random() < dt * 5) spawn(this.stackTop, { x: (Math.random() - 0.5) * 0.8, y: 2.5 + Math.random(), z: (Math.random() - 0.5) * 0.8 }, { color: 0xc8c0b8, life: 2.4, size: 1.5 }); // the stack smokes
    { const w = this.wagon; if (!w.off && w.v < 0 && w.s < w.home.s) { w.s = w.home.s; w.v = 0; w.held = true; Tr.place(w); if (w.v < -2) sfx('clang'); } } // the catch
    // carts left standing away from home go back after a while, once you are away from them
    for (const q of this.resets) { const away = q.rail !== q.home.rail || Math.abs(q.s - q.home.s) > 1.5, idle = !q.off && away && Math.abs(q.v) < 0.1 && !(q.steamT > 0) && !Tr.riding(q) && p.distanceTo(q.pos) > 9;
      q.idleT = idle ? (q.idleT || 0) + dt : 0; if (q.idleT > 3) { q.idleT = 0; q.rail = q.home.rail; q.s = q.home.s; q.v = 0; q.held = true; q.water = 0; q.fireT = 0; Tr.place(q); burst(q.pos.clone().setY(q.pos.y + 1), { n: 16, color: 0xffd8a0, speed: 3, life: 0.5, size: 0.45 }); } }
    // words for each floor
    const near = (q, r, dy = 4) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.cageAt, 6, 5)) G.hintOnce('round-cage', 'The cage hangs from the same rope as the cart up on the chute, and the cart\'s brake is pegged to a stake. Stand in the cage and burn the cord.', 11);
    if (!this.tied && k > 0.95 && p.y < y0 + 3 && !near(this.cage.position, 2, 12)) G.hintOnce('round-empty', 'The cage went up without you. Steam the cart back up the chute and the cage comes down.', 9);
    if (near(this.lift.pos, 6, 3) && p.y > y0 + F1 - 1) G.hintOnce('round-spiral', 'The line spirals up past the floor above to a broken end. Coming round beside that floor, raise Terra on the stone corbel under the rails: a stone on the line stops a cart.', 12);
    if (p.y > y0 + F2 - 1 && near(this.wagon.pos, 7, 3)) G.hintOnce('round-wagon', 'This wagon has no kettle, and the ramp is too steep for a gust. But the cart behind it has one, and carts that meet pass their speed on.', 12);
  }
  prize() { this.G.ui.hint('Your spells find their mark a quarter further off.', 6); }
}
