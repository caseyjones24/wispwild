// The Playhouse: Mummerfold's dungeon, a round timber theatre on an islet east of the green, its floors hung round a painted drum.
// Its mummers and plates are Mummerfold's own (`Mum.mummer`, `Mum.plate`, floors in `Mum.decks`), so they keep the green's rules:
// ember wakes a mummer and it copies your steps, Tide puts it to sleep, a gust turns it a quarter turn, only a mummer presses a plate.
//   The ground: a mummer on a track that runs to the first floor's rim, and a little round stage. It copies you only while you stand
//   on the stage, so you walk it a stage's width at a time: step off, go round, step on again (or turn it twice and walk back).
//   At the track's end, put it to sleep, get on its cap and raise a pillar under it: from its cap, the first floor is a jump.
//   The first floor: a mummer under a canopy that keeps the rain off, so it cannot be put to sleep. Its plate, in a corner of its
//   pen, works the lift to the second floor while it is pressed, and the walk to the lift would carry the mummer away from it.
//   Turn it with a gust, so that the walk to the lift drives it into its corner instead.
//   The second floor: the counterweight. The lift to the top rises as the mummer on its track walks south, and the mummer copies
//   you only while you stand on the lift, which is small. Walk one side of a square on the lift, gust, walk the next side.
//   The top: the garrison, the chest and the Dancer's Slippers (`G.slippers`: a jump just as you land from one goes higher).
// State key `play` ({ seen, done }).
import * as THREE from 'three';
import { Dungeon } from './dungeon.js';
import { patchLit } from './shaders.js';
import { colliders } from './world.js';
import { sfx } from './audio.js';

const F1 = 10, F2 = 19, TOP = 27, R1 = 8, R2 = 9.5, RT = 6.5, DRUM = 4, LIFT1_V = 3.2, LIFT2_V = 6, BACK_T = 3;
const rect = (x0, x1, z0, z1) => ({ x0: Math.min(x0, x1), x1: Math.max(x0, x1), z0: Math.min(z0, z1), z1: Math.max(z0, z1) });

export class Playhouse extends Dungeon {
  constructor(G) {
    super(G, { key: 'play', isle: 'mplay', home: 'mum', level: 'mum', world: 'mum', short: 'Playhouse', title: 'The Playhouse', where: 'east of Mummerfold', tagline: 'The troupe\'s old theatre',
      mission: 'Reach the gallery atop the Playhouse', hint: 'The Playhouse keeps the green\'s rules: ember wakes a mummer, Tide puts it to sleep, a gust turns it, and only a mummer presses a plate.', stone: 0x9a8c78,
      prize: { name: 'The Dancer\'s Slippers', desc: 'Jump again just as you land, and you leap higher', color: 0xe8c060 } });
    const Mu = this.Mu = G.mum, C = this.C, y0 = this.y0, lv = this.lv;
    const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    const woodM = L(0x7a5a3a), darkM = L(0x4a3a2a), redM = L(0xa84040), goldM = L(0xe8c060), clothM = L(0x7a3a4a), creamM = L(0xe8dcc0);
    const w = this.w = (dx, dz, y = y0) => new THREE.Vector3(C.x + dx, y, C.z + dz);
    const R = (x0, x1, z0, z1) => rect(C.x + x0, C.x + x1, C.z + z0, C.z + z1);
    this.decks = [];
    const deck = (p, y, r) => { const f = this.floor(p, y, r, 0xe8c060); const d = { x: p.x, z: p.z, r, top: y }; this.decks.push(d); Mu.decks.push(d); return f; };
    const box = (sx, sy, sz, m, p, ry = 0) => { const b = lv(new THREE.Mesh(new THREE.BoxGeometry(sx, sy, sz), m)); b.position.copy(p); b.rotation.y = ry; b.castShadow = b.receiveShadow = true; return b; };
    const post = (p, h, r = 0.3, m = woodM) => { const c = lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r, h, 6), m)); c.position.set(p.x, p.y + h / 2, p.z); c.castShadow = true; return c; };
    const sides = (Q) => [[[Q.x0, Q.z0], [Q.x1, Q.z0]], [[Q.x1, Q.z0], [Q.x1, Q.z1]], [[Q.x1, Q.z1], [Q.x0, Q.z1]], [[Q.x0, Q.z1], [Q.x0, Q.z0]]];
    const rails = (Q, y, m = redM) => { for (const [a, b] of sides(Q)) { const len = Math.hypot(b[0] - a[0], b[1] - a[1]); box(len + 0.2, 0.16, 0.16, m, new THREE.Vector3((a[0] + b[0]) / 2, y + 0.55, (a[1] + b[1]) / 2), Math.atan2(-(b[1] - a[1]), b[0] - a[0])); }
      for (const x of [Q.x0, Q.x1]) for (const z of [Q.z0, Q.z1]) post(new THREE.Vector3(x, y, z), 0.75, 0.12, m); };
    const disc = (p, r, y, m = woodM) => { const g = lv(new THREE.Group()); g.position.copy(p).setY(y); const d = new THREE.Mesh(new THREE.CylinderGeometry(r, r * 0.94, 0.36, 24), m); d.position.y = -0.18; d.castShadow = d.receiveShadow = true; g.add(d);
      const rg = new THREE.Mesh(new THREE.TorusGeometry(r - 0.08, 0.09, 4, 28), new THREE.MeshBasicMaterial({ color: 0xe8c060 })); rg.rotation.x = Math.PI / 2; rg.position.y = 0.04; g.add(rg); return g; };

    // ----- the drum: painted timber from the ground to the top, the gallery round its crown -----
    { const g = lv(new THREE.Mesh(new THREE.CylinderGeometry(DRUM, DRUM + 0.3, TOP, 20), darkM)); g.position.copy(w(0, 0, y0 + TOP / 2 - 0.4)); g.castShadow = true;
      for (let y = 3; y < TOP; y += 5) { const b = lv(new THREE.Mesh(new THREE.TorusGeometry(DRUM + 0.12, 0.14, 4, 28), (y / 5 | 0) % 2 ? redM : goldM)); b.rotation.x = Math.PI / 2; b.position.copy(w(0, 0, y0 + y)); }
      for (let k = 0; k < 6; k++) { const a = k / 6 * 6.283 + 0.3, m = lv(new THREE.Mesh(new THREE.SphereGeometry(0.7, 10, 8, 0, 6.283, 0, 1.6), k % 2 ? goldM : creamM)); // painted masks round the drum
        m.position.copy(w(Math.cos(a) * (DRUM + 0.15), Math.sin(a) * (DRUM + 0.15), y0 + 6.5)); m.lookAt(w(Math.cos(a) * 9, Math.sin(a) * 9, y0 + 6.5)); m.rotateX(Math.PI / 2); m.scale.set(1, 0.5, 1.1); }
      colliders.push({ x: C.x, z: C.z, r: DRUM, top: y0 + TOP - 0.5 }); }
    const T = this.topAt = w(0, 0, y0 + TOP); deck(T, y0 + TOP, RT);
    for (let k = 0; k < 10; k++) { const a = k / 10 * 6.283; post(w(Math.cos(a) * (RT - 0.3), Math.sin(a) * (RT - 0.3), y0 + TOP), 2.6, 0.12, goldM); }
    { const rim = lv(new THREE.Mesh(new THREE.TorusGeometry(RT - 0.3, 0.1, 4, 40), redM)); rim.rotation.x = Math.PI / 2; rim.position.copy(T).setY(y0 + TOP + 2.6);
      for (let k = 0; k < 10; k++) { const a = (k + 0.5) / 10 * 6.283, f = lv(new THREE.Mesh(new THREE.ConeGeometry(0.5, 1, 3), k % 2 ? redM : goldM)); f.position.copy(w(Math.cos(a) * (RT - 0.3), Math.sin(a) * (RT - 0.3), y0 + TOP + 2.1)); f.rotation.x = Math.PI; } }

    // ----- the ground: the little stage, and the track that runs to the first floor's rim -----
    { const sp = this.stageAt = w(-12, 6, y0); disc(sp, 3.2, y0 + 0.3);
      G.platforms.push({ x: sp.x, z: sp.z, r: 3.2, top: y0 + 0.3, bottom: y0 - 0.2, solid: true });
      this.stageZone = { x: sp.x, z: sp.z, r: 3.0, y: y0 + 0.3 };
      for (const e of [-1, 1]) post(w(-12 + e * 2.6, 3.4, y0), 3.4, 0.14, redM); box(5.6, 0.9, 0.1, clothM, w(-12, 3.4, y0 + 3.0)); // a little proscenium behind the stage
      const tr = this.track0 = R(-7.5, 6.5, -10.3, -7.7); rails(tr, y0);
      this.m0 = Mu.mummer('P0', w(-6.25, -9, y0), { pen: [tr], zone: this.stageZone, yaw: Math.PI / 2 }); Mu.place(this.m0);
      const mk = lv(new THREE.Mesh(new THREE.RingGeometry(0.85, 1.1, 20), new THREE.MeshBasicMaterial({ color: 0xe8c060, side: THREE.DoubleSide }))); mk.rotation.x = -Math.PI / 2; mk.position.copy(w(5.25, -9, y0 + 0.07)); }

    // ----- the first floor: the canopied pen, its corner plate, the lift up to the second floor -----
    const f1 = this.f1 = w(14, -9, y0 + F1); deck(f1, y0 + F1, R1); this.columns(f1, 5, R1 - 1.2, F1, 0);
    { const yF = y0 + F1, pen = this.pen1 = R(13, 18.5, -14.5, -9); rails(pen, yF);
      for (const x of [pen.x0, pen.x1]) for (const z of [pen.z0, pen.z1]) post(new THREE.Vector3(x, yF, z), 4.4, 0.16);
      box(pen.x1 - pen.x0 + 0.8, 0.25, pen.z1 - pen.z0 + 0.8, clothM, new THREE.Vector3((pen.x0 + pen.x1) / 2, yF + 4.5, (pen.z0 + pen.z1) / 2));
      for (const [a, b] of sides(pen)) { const len = Math.hypot(b[0] - a[0], b[1] - a[1]); box(len + 0.4, 1.2, 0.08, Math.abs(a[1] - b[1]) < 0.01 ? redM : clothM, new THREE.Vector3((a[0] + b[0]) / 2, yF + 3.85, (a[1] + b[1]) / 2), Math.atan2(-(b[1] - a[1]), b[0] - a[0])); } // the valance
      this.m1 = Mu.mummer('P1', w(14.5, -10.5, yF), { pen: [pen], yaw: Math.PI }); this.m1.dry = true; Mu.place(this.m1);
      this.plate1 = Mu.plate('P1', w(17, -13, yF));
      const lp = this.lift1At = w(15.45, 0.2, yF); /* just off the rims of both floors, so whoever stands on it stands on the lift */ this.lift1 = { x: lp.x, z: lp.z, r: 1.6, top: yF, bottom: yF - 0.4, solid: true, vy: 0 }; G.platforms.push(this.lift1);
      this.lift1M = disc(lp, 1.6, yF); for (const e of [-1, 1]) { const rope = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.04, 0.04, F2 + 5 - F1, 4), woodM)); rope.position.set(lp.x + e * 1.35, yF + (F2 + 5 - F1) / 2, lp.z); }
      box(3.4, 0.3, 0.3, darkM, new THREE.Vector3(lp.x, y0 + F2 + 5, lp.z)); }

    // ----- the second floor: the counterweight's track, and the lift it works -----
    const f2 = this.f2 = w(8, 8, y0 + F2); deck(f2, y0 + F2, R2); this.columns(f2, 4, R2 - 1.2, F2, 1.6);
    { const yF = y0 + F2, tr = this.track2 = R(11.7, 14.3, 2.5, 15); rails(tr, yF, goldM);
      this.z2a = C.z + 3.75; this.z2b = C.z + 13.75;
      const lp = this.lift2At = w(7.5, 5.5, yF); this.lift2 = { x: lp.x, z: lp.z, r: 3, top: yF, bottom: yF - 0.4, solid: true, vy: 0 }; G.platforms.push(this.lift2);
      this.liftZone = { x: lp.x, z: lp.z, r: 2.8, y: yF };
      this.m2 = Mu.mummer('P2', new THREE.Vector3(C.x + 13, yF, this.z2a), { pen: [tr], zone: this.liftZone, yaw: 0 }); Mu.place(this.m2);
      this.lift2M = disc(lp, 3, yF);
      // a pulley on a post between the lift and the track: you can see the one works the other
      const pul = this.pulley = lv(new THREE.Mesh(new THREE.TorusGeometry(0.8, 0.16, 6, 16), darkM)); pul.position.copy(w(10.6, 4, y0 + TOP + 1.5)); pul.rotation.y = Math.PI / 2;
      post(w(10.6, 4, yF), TOP + 0.7 - F2, 0.2, darkM);
      for (let k = 0; k < 4; k++) { const sp = new THREE.Mesh(new THREE.BoxGeometry(0.08, 1.5, 0.08), darkM); sp.rotation.z = k / 4 * Math.PI; pul.add(sp); } }

    this.makeChest(T.clone(), 0x6a3a3a, 0xe8c060); this.beam(T.clone().setY(y0 + TOP + 8), 0xe8c060);
  }

  // ----- hooks: the mummers are Mummerfold's; the floors stop a splash -----
  solidHit(pos) { if (!this.here()) return false; for (const d of this.decks) if (Math.hypot(pos.x - d.x, pos.z - d.z) < d.r && pos.y < d.top + 0.25 && pos.y > d.top - 0.9) return true; return false; }
  tick(dt) {
    const G = this.G, p = G.player.pos, y0 = this.y0, pl = G.player, Mu = this.Mu;
    // the first floor's lift: up while the plate is pressed and you are on it, down when it is not
    { const L = this.lift1, on = pl.standingOn === L; this.offT = on ? 0 : (this.offT || 0) + dt; // it waits for you: up while the plate is pressed and you ride it, down a moment after you step off
      const want = this.plate1.pressed && (on || this.offT < 1.5) && (on || L.top > y0 + F1 + 0.05) ? y0 + F2 : y0 + F1, d = want - L.top, mv = Math.sign(d) * Math.min(Math.abs(d), (d > 0 ? LIFT1_V : LIFT1_V * 0.8) * dt);
      L.top += mv; L.bottom = L.top - 0.4; L.vy = mv / Math.max(dt, 1e-4); this.lift1M.position.y = L.top;
      const moving = Math.abs(mv) > 1e-4; if (moving && !this.l1Moving) sfx('terra'); this.l1Moving = moving; }
    // the second floor's lift: as high as the counterweight has walked along its track
    { const m = this.m2, L = this.lift2, on = pl.standingOn === L;
      // off the lift and back on the second floor for a while: the counterweight walks home and the lift comes down for you
      if (!on && L.top > y0 + F2 + 0.3 && Math.abs(p.y - (y0 + F2)) < 1 && Math.hypot(p.x - this.f2.x, p.z - this.f2.z) < R2 + 1) this.backT = (this.backT || 0) + dt; else this.backT = 0;
      if (this.backT > BACK_T) { m.pos.z = Math.max(this.z2a, m.pos.z - 4 * dt); m.turn = m.turn0; Mu.place(m); }
      const k = Math.min(1, Math.max(0, (m.pos.z - this.z2a) / (this.z2b - this.z2a))), want = y0 + F2 + k * (TOP - F2), d = want - L.top, mv = Math.sign(d) * Math.min(Math.abs(d), LIFT2_V * dt);
      L.top += mv; L.bottom = L.top - 0.4; L.vy = mv / Math.max(dt, 1e-4); this.lift2M.position.y = L.top; this.liftZone.y = L.top; this.pulley.rotation.x = k * 9; }
    const near = (q, r, dy = 3) => Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (near(this.stageAt, 9)) G.hintOnce('play-g', 'The track\'s mummer copies you only while you stand on the little stage. Step off, go round, step on again.', 11);
    if (near(this.f1, R1 + 1)) G.hintOnce('play-f1', 'The canopy keeps the rain off this one: it will not sleep. Its plate works the lift. Turn it, so the walk to the lift drives it into its corner.', 13);
    if (near(this.f2, R2 + 1)) G.hintOnce('play-f2', 'The lift rises as the mummer walks its track, and it copies you only while you stand on the lift. One side of a square, a gust, the next side.', 13);
  }
  prize() { this.G.ui.hint('Jump again just as you land, and you leap higher.', 8); }
}
