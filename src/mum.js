// Mummerfold: the twenty-sixth world, a green hill where bronze mummers stand in their players' yards (MUM in world.js, design
// units in MF). Its rule is the mummer:
//   - Ember wakes a mummer (its eyes light). An awake mummer copies your every step: the same step, or (a silver mask) the
//     step mirrored, and turned by however many quarter turns it has been given. It keeps to its yard (`pen`), stops at
//     walls, at other mummers, at Terra pillars and at you, and never walks off a drop. You go on walking, so pushing it
//     against its yard's edge is how you line it up. Some copy you only while you stand somewhere (`zone`).
//   - Tide puts a mummer to sleep: it stands where it is, and it is a step you can stand on.
//   - A gust turns a mummer a quarter turn (to the left, seen from above), and the way it copies you turns with it.
//   - A Terra pillar is a wall to a mummer; one raised under a mummer lifts it.
//   - Plates are for mummers: you are too light to press one.
// East: the round court. Its portcullis lifts while the plate in the yard beside it is pressed; the yard's mummer mirrors you.
// North: the gallery and the maze. The maze's mummer copies you only while you walk the gallery, which runs east and west, so
//   it can only be walked east and west until a gust turns it. Its plate lifts the cage off the gallery's beacon.
// West: two mummers, two plates: one copies you, one mirrors you. Both plates pressed raise the stepping stones to the islet.
// The tor (the blossom): too high to climb, but a pillar raised under the old mummer at its foot makes a stair of it.
// Marlo's stage (folk.js): three mummers onto their three marks at once. The feat: three mummers walking with you at once.
// The Masquer's ring (guardians.js) is in the north-west field.
// State key `mum` ({ lamps, stage }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, MF, MUM } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const PEN_M = 1.25, SR = 0.95, SH = 3.0, COPY_R = 34, PLATE_R = 1.3, WALL_H = 14, GATE_V = 1.6, STONE_UP = 5, STONE_DOWN = 2, CAGE_V = 1.4, GUST_R = 24, FALL_G = 30;
const v3 = new THREE.Vector3(), cf = new THREE.Vector3();
const rect = (x0, x1, z0, z1) => ({ x0: Math.min(x0, x1), x1: Math.max(x0, x1), z0: Math.min(z0, z1), z1: Math.max(z0, z1) });

export class Mum {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.mum = st.mum || {}; const S = st.mum; S.lamps = S.lamps || [0, 0, 0]; S.stage = S.stage || 0;
    this.t = 0; this.lamps = []; this.mums = []; this.plates = []; this.decks = []; /* floors a mummer stands on: discs { x, z, r, top } (the Playhouse) */ this.feat = false; this.last = null; this.walking = 0;
    const isl = this.isl = ISLANDS.find((i) => i.id === 'mum'), Sc = isl.S, WI = ISLANDS.find((i) => i.id === 'mumW');
    const lv = this.lv = (o) => { o.userData.level = 'mum'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.bronzeM = L(0x8a6a3a); this.robeM = L(0x6a4a3a); this.goldM = L(0xe8c060); this.silverM = L(0xd8dce4); this.stoneM = L(0x9a8c78); this.darkM = L(0x48402e);
    this.woodM = L(0x7a5a3a); this.ironM = L(0x4a4a52); this.hedgeM = L(0x4e7a3a); this.ribbonM = [L(0xc84a4a), L(0x4a7ac8), L(0xe8c060), L(0x6ab04a)];
    const W = this.W = (dx, dz, yRef = MUM.y + 30) => { const p = new THREE.Vector3(MUM.x + dx, 0, MUM.z + dz); p.y = groundAt(p.x, p.z, yRef); return p; };
    const Lp = this.Lp = (lx, lz) => W(lx * Sc, lz * Sc);
    const edge = (from, dx, dz) => { let last = from.clone(); for (let k = 1; k < 400; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5, y = groundAt(x, z, last.y + 3); if (y === -Infinity || y < last.y - 6) break; last = new THREE.Vector3(x, y, z); } return last; };
    const on = (I, dx, dz) => { const p = new THREE.Vector3(I.cx + dx, 0, I.cz + dz); p.y = groundAt(p.x, p.z, I.cy + 8); return p; };
    const y0 = this.y0 = MUM.y + MF.base;
    const box = (w, h, d, m, x, y, z, ry = 0) => { const b = lv(new THREE.Mesh(new THREE.BoxGeometry(w, h, d), m)); b.position.set(x, y, z); b.rotation.y = ry; b.castShadow = b.receiveShadow = true; return b; };
    // a low wall between two points (hedge or kerb), visual only unless `col`
    const wall = this.wallSeg = (a, b, h, m, col) => { const dx = b.x - a.x, dz = b.z - a.z, len = Math.hypot(dx, dz); box(len + 0.5, h, 0.5, m, (a.x + b.x) / 2, y0 + h / 2 - 0.1, (a.z + b.z) / 2, Math.atan2(-dz, dx));
      if (col) for (let k = 0; k <= Math.ceil(len / 1.2); k++) { const u = k / Math.ceil(len / 1.2); colliders.push({ x: a.x + dx * u, z: a.z + dz * u, r: 0.45, top: y0 + h, pen: true }); } }; // `pen`: a yard's own edge, which the mummers know from its rect
    const fence = (R, m = this.woodM) => { const c = [[R.x0, R.z0], [R.x1, R.z0], [R.x1, R.z1], [R.x0, R.z1]].map(([x, z]) => new THREE.Vector3(x, y0, z)); for (let k = 0; k < 4; k++) wall(c[k], c[(k + 1) % 4], 1.1, m, true); };
    const wr = (x0, x1, z0, z1) => rect(MUM.x + x0, MUM.x + x1, MUM.z + z0, MUM.z + z1); // a rect in world offsets from the island's centre

    // ----- east: the round court; its portcullis on the west; the yard and its mummer beside it -----
    { const c = this.court = Lp(MF.court.x, MF.court.z), R = this.courtR = MF.court.r * Sc, n = 40; this.gapA = 2.4 / R;
      for (let k = 0; k < n; k++) { const a = (k + 0.5) / n * 6.283, d = Math.atan2(Math.sin(a - Math.PI), Math.cos(a - Math.PI)); if (Math.abs(d) < this.gapA + 0.06) continue;
        box(R * 6.283 / n + 0.15, WALL_H, 1.4, this.stoneM, c.x + Math.cos(a) * R, y0 + WALL_H / 2 - 0.5, c.z + Math.sin(a) * R, -a + Math.PI / 2);
        if (k % 2) box(1.0, 1.0, 1.6, this.stoneM, c.x + Math.cos(a) * R, y0 + WALL_H, c.z + Math.sin(a) * R, -a + Math.PI / 2); // crenels
        colliders.push({ x: c.x + Math.cos(a) * R, z: c.z + Math.sin(a) * R, r: 1.1, top: y0 + WALL_H }); }
      const gx = c.x - R, gz = c.z; this.gateAt = new THREE.Vector3(gx, y0, gz); this.gateK = 0;
      for (const e of [-1, 1]) box(1.6, WALL_H + 1.5, 1.8, this.darkM, gx, y0 + (WALL_H + 1.5) / 2 - 0.5, gz + e * 2.7);
      const pc = this.portcullis = lv(new THREE.Group()); pc.position.set(gx, y0, gz);
      for (let k = -2; k <= 2; k++) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.18, 5, 0.18), this.ironM); b.position.set(0, 2.5, k * 0.95); pc.add(b); }
      for (const y of [1, 2.6, 4.2]) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.16, 4.4), this.ironM); b.position.y = y; pc.add(b); }
      this.gateCols = [-1.4, 0, 1.4].map((dz) => { const cc = { x: gx, z: gz + dz, r: 0.8, top: y0 + 5, bottom: y0 - 1 }; colliders.push(cc); return cc; });
      const yr = this.yardE = wr(22, 38, 6, 20); fence(yr);
      this.mE = this.mummer('E', W(24, 8), { mirror: 'z', pen: [yr], yaw: Math.PI });
      this.plateE = this.plate('E', W(36.6, 18.6)); } // in the yard's far corner: walk it into the corner

    // ----- north: the gallery (an east-west walk of flagstones) and the maze north of it -----
    { const gz = -38, gx0 = -12, gx1 = 32; this.gallery = wr(gx0, gx1, gz - 1.3, gz + 1.3);
      for (let x = gx0; x < gx1; x += 2) box(1.9, 0.12, 2.5, this.stoneM, MUM.x + x + 1, y0 + 0.02, MUM.z + gz);
      for (const e of [-1, 1]) for (let x = gx0; x <= gx1; x += 4) { box(0.22, 1.1, 0.22, this.woodM, MUM.x + x, y0 + 0.55, MUM.z + gz + e * 1.5); if (x < gx1) box(4, 0.08, 0.08, this.ribbonM[(x / 4 & 3)], MUM.x + x + 2, y0 + 1.0, MUM.z + gz + e * 1.5); }
      const O = this.mazeO = W(-8, -46), ox = O.x, oz = O.z, at = (x, z) => new THREE.Vector3(ox + x, y0, oz + z);
      this.maze = [rect(ox - 1.5, ox + 15.5, oz - 1.5, oz + 1.5), rect(ox + 12.5, ox + 15.5, oz - 11.5, oz + 1.5), rect(ox - 1.5, ox + 15.5, oz - 11.5, oz - 8.5)];
      for (const [a, b] of [[[-1.5, 1.5], [15.5, 1.5]], [[-1.5, -1.5], [-1.5, 1.5]], [[-1.5, -1.5], [12.5, -1.5]], [[15.5, -11.5], [15.5, 1.5]], [[12.5, -8.5], [12.5, -1.5]], [[-1.5, -8.5], [12.5, -8.5]], [[-1.5, -11.5], [-1.5, -8.5]], [[-1.5, -11.5], [15.5, -11.5]]])
        wall(at(...a), at(...b), 1.2, this.hedgeM, true);
      box(13.6, 0.9, 6.6, this.hedgeM, ox + 5.5, y0 + 0.35, oz - 5); // the bed inside the bend
      this.mN = this.mummer('N', at(0, 0), { pen: this.maze, zone: this.gallery, yaw: Math.PI });
      this.plateN = this.plate('N', at(0, -10));
      const cp = this.cageAt = W(35, gz); this.cageK = 0; }

    // ----- west: the two-mummer yard; the stepping stones out to the islet -----
    { const yr = this.yardW = wr(-56, -32, -6, 14); fence(yr);
      this.mA = this.mummer('A', W(-52, 0), { pen: [yr], yaw: Math.PI / 2 });
      this.mB = this.mummer('B', W(-36, 8), { mirror: 'x', pen: [yr], yaw: -Math.PI / 2 });
      this.plateA = this.plate('A', W(-33.6, -4.6)); this.plateB = this.plate('B', W(-54.4, 12.6)); // opposite corners: one mummer has to sleep while the other goes on
      const e = this.edgeW = edge(W(-44, 4), -1, 0), iy = on(WI, WI.R - 2, 0).y, x1 = WI.cx + WI.R - 1.5, n = Math.max(2, Math.round((e.x - 2 - x1) / 3.6));
      this.stones = []; this.stonesK = 0; for (let k = 0; k <= n; k++) { const x = e.x - 2 - (e.x - 2 - x1) * k / n, z = e.z + (WI.cz - e.z) * k / n;
        const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.75, 1.4, 1.2, 8), this.stoneM)); m.castShadow = m.receiveShadow = true;
        const pf = { x, z, r: 1.75, top: y0 - 7, bottom: y0 - 7.4, solid: true }; G.platforms.push(pf); this.stones.push({ m, pf, x, z, k, hi: e.y + (iy - e.y) * k / n - 0.1 - (k % 2) * 0.12 }); } }

    // ----- the tor (the blossom): a rock needle; the old mummer at its foot -----
    { const T = MF.tor, c = this.tor = Lp(T.x, T.z), R = T.r * Sc, top = this.torTop = y0 + T.h, n = Math.ceil((R + 0.75) * 6.283 / 1.2);
      for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.cos(a) * (R + 0.75), z: c.z + Math.sin(a) * (R + 0.75), r: 0.8, top: top - 0.5 }); }
      this.mT = this.mummer('T', W(c.x - MUM.x - R - 3.6, c.z - MUM.z), { pen: [wr(c.x - MUM.x - 10, c.x - MUM.x + 10, c.z - MUM.z - 10, c.z - MUM.z + 10)], yaw: Math.PI / 2 });
      const at = this.blossomAt = c.clone().setY(top + 1.1), Q = G.quests; Q.blossoms['mum-tor'] = new Blossom('mum-tor', 'mum', at, s); Q.blossoms['mum-tor'].show(true); Q.all = Object.values(Q.blossoms); }

    // ----- Marlo's stage: three marks, three mummers in the wings -----
    { const c = this.stageAt = Lp(MF.stage.x, MF.stage.z), sx = c.x - MUM.x, sz = c.z - MUM.z;
      box(16, 0.24, 8, this.woodM, c.x, y0 + 0.02, c.z - 1); box(16.4, 4.5, 0.4, this.robeM, c.x, y0 + 2.2, c.z - 5.2); // the boards and the backcloth
      for (const e of [-1, 1]) box(0.4, 5, 0.4, this.woodM, c.x + e * 8, y0 + 2.4, c.z - 5);
      const pen = this.stagePen = wr(sx - 9, sx + 9, sz - 4.6, sz + 5); for (const [a, b] of [[[sx - 9, sz - 4.6], [sx - 9, sz + 5]], [[sx - 9, sz + 5], [sx + 9, sz + 5]], [[sx + 9, sz + 5], [sx + 9, sz - 4.6]]]) wall(W(...a), W(...b), 0.5, this.ribbonM[0], false); // a rope round the stage
      this.marks = [-4, 0, 4].map((dx, i) => this.plate('S' + i, W(sx + dx, sz - 3.4), { small: true })); // against the backcloth
      this.cast3 = [this.mummer('S0', W(sx - 6.5, sz + 2), { pen: [pen], yaw: 0 }), this.mummer('S1', W(sx, sz + 2.5), { mirror: 'z', pen: [pen], yaw: 0 }), this.mummer('S2', W(sx + 6.5, sz + 2), { pen: [pen], turn: 1, yaw: 0 })];
      this.marloAt = W(sx - 11, sz + 1); }

    // ----- beacons: a stage lantern on a plinth -----
    const beacon = (i, p) => { const g = lv(new THREE.Group()); g.position.copy(p);
      const b0 = new THREE.Mesh(new THREE.CylinderGeometry(1.0, 1.2, 1.4, 8), this.stoneM); b0.position.y = 0.7; b0.castShadow = true; g.add(b0);
      const b1 = new THREE.Mesh(new THREE.CylinderGeometry(0.4, 0.5, 1.6, 6), this.bronzeM); b1.position.y = 2.2; g.add(b1);
      colliders.push({ x: p.x, z: p.z, r: 1.0, top: p.y + 3 });
      const b = new Brazier('mum' + i, p.clone().setY(p.y + 3), s); b.obj.userData.level = 'mum'; this.lamps[i] = { i, pos: p.clone().setY(p.y + 3), lamp: b }; };
    beacon(0, this.court.clone().setY(y0)); beacon(1, this.cageAt.clone().setY(y0)); beacon(2, on(WI, -3, -2.5));
    { const cg = this.cage = lv(new THREE.Group()); cg.position.copy(this.cageAt).setY(y0);
      for (let k = 0; k < 10; k++) { const a = k / 10 * 6.283, b = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 4.4, 4), this.ironM); b.position.set(Math.cos(a) * 1.6, 2.2, Math.sin(a) * 1.6); cg.add(b); }
      const lid = new THREE.Mesh(new THREE.ConeGeometry(1.9, 1.2, 10), this.ironM); lid.position.y = 4.9; cg.add(lid);
      const chain = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, 6, 4), this.ironM); chain.position.y = 8.4; cg.add(chain); }

    // ----- the green: maypoles, masks on posts, flowers -----
    { const R = mulberry(4637);
      for (const [dx, dz] of [[-6, 22], [24, 34], [-40, 26], [44, 18]]) { const p = W(dx, dz); if (p.y === -Infinity) continue; box(0.3, 7, 0.3, this.woodM, p.x, p.y + 3.5, p.z);
        for (let k = 0; k < 4; k++) { const a = k / 4 * 6.283, r = new THREE.Mesh(new THREE.CylinderGeometry(0.04, 0.04, 6.6, 3), this.ribbonM[k]); r.position.set(p.x + Math.cos(a) * 1.4, p.y + 3.6, p.z + Math.sin(a) * 1.4); r.rotation.set(Math.sin(a) * 0.22, 0, -Math.cos(a) * 0.22); lv(r); }
        colliders.push({ x: p.x, z: p.z, r: 0.35, top: p.y + 7 }); }
      const flowerM = [L(0xe8d070), L(0xe890a8), L(0xf0f0e0)];
      for (let k = 0; k < 110; k++) { const a = R() * 6.283, d = (6 + R() * 36) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = groundAt(p.x, p.z, MUM.y + 30); if (p.y === -Infinity || this.clear(p, 1.5)) continue;
        if (k % 9 === 0) { const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(0.7 + R() * 0.9, 0), this.stoneM)); m.position.copy(p).setY(p.y + 0.25); m.rotation.set(R() * 3, R() * 3, R() * 3); m.scale.y = 0.6; colliders.push({ x: p.x, z: p.z, r: 0.8, top: p.y + 0.8 }); }
        else { const g = lv(new THREE.Group()); g.position.copy(p); const n = 3 + Math.floor(R() * 3); for (let j = 0; j < n; j++) { const f = new THREE.Mesh(new THREE.SphereGeometry(0.16, 5, 4), flowerM[(k + j) % 3]); const b = j / n * 6.283; f.position.set(Math.cos(b) * 0.35, 0.25, Math.sin(b) * 0.35); g.add(f); } } } }

    // ----- the heart, foes -----
    { const hp = Lp(MF.heart.x, MF.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0xe8c060); }
    const foes = [[-4, 8, 0], [16, -14, 1], [-30, -30, 0], [28, 22, 0], [-8, -20, 1], [36, -26, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('mum', x, z, 3), s, 'mum') : new Gloomling(P('mum', x, z), s, 'mum'); g.obj.userData.level = 'mum'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
    for (const m of this.mums) this.place(m);
  }

  // ----- building -----
  // a bronze mummer on its plinth: a robe, a masked head (gold: copies you; silver: mirrors you), a flat cap you can stand on
  mummer(key, at, o = {}) { const G = this.G, g = this.lv(new THREE.Group()), body = new THREE.Group(); g.add(body);
    const add = (geo, mat, x, y, z) => { const m = new THREE.Mesh(geo, mat); m.position.set(x, y, z); m.castShadow = true; body.add(m); return m; };
    add(new THREE.CylinderGeometry(SR, SR + 0.05, 0.35, 10), this.stoneM, 0, 0.17, 0);
    add(new THREE.CylinderGeometry(0.45, 0.85, 1.7, 9), this.robeM, 0, 1.2, 0);
    for (const e of [-1, 1]) { const arm = add(new THREE.CylinderGeometry(0.13, 0.17, 1.1, 6), this.bronzeM, e * 0.55, 1.65, 0.15); arm.rotation.set(-0.5, 0, e * 0.35); }
    add(new THREE.SphereGeometry(0.4, 10, 8), this.bronzeM, 0, 2.35, 0);
    const mask = add(new THREE.SphereGeometry(0.36, 10, 8, 0, 6.283, 0, 1.6), o.mirror ? this.silverM : this.goldM, 0, 2.38, 0.16); mask.rotation.x = Math.PI / 2; mask.scale.set(1, 0.5, 1.1);
    add(new THREE.CylinderGeometry(0.72, 0.72, 0.16, 12), this.bronzeM, 0, SH - 0.08, 0); add(new THREE.CylinderGeometry(0.3, 0.36, 0.35, 8), this.bronzeM, 0, SH - 0.32, 0); // the flat cap
    const rib = add(new THREE.BoxGeometry(0.1, 0.9, 0.04), this.ribbonM[this.mums.length & 3], 0.6, SH - 0.55, -0.3); rib.rotation.z = 0.2;
    const eyes = [-1, 1].map((e) => { const sp = glowSprite(0xffc860, 0.01, 0.9); sp.position.set(e * 0.13, 2.42, 0.5); body.add(sp); return sp; });
    const m = { key, g, body, eyes, home: at.clone(), pos: at.clone(), vy: 0, yaw0: o.yaw ?? 0, turn: o.turn ?? 0, turn0: o.turn ?? 0, vis: (o.yaw ?? 0) + (o.turn ?? 0) * Math.PI / 2, mirror: o.mirror || null, pen: o.pen || null, zone: o.zone || null, awake: false, moved: false, bob: 0, near: null };
    m.pf = { x: at.x, z: at.z, r: 0.85, top: at.y + SH, bottom: at.y + SH - 0.4, solid: true, mum: m }; G.platforms.push(m.pf);
    m.cc = { x: at.x, z: at.z, r: SR, top: at.y + SH - 0.35, bottom: at.y - 0.5, mum: m }; colliders.push(m.cc);
    this.mums.push(m); return m; }
  plate(key, at, o = {}) { const r = o.small ? 1.05 : PLATE_R, g = this.lv(new THREE.Group()); g.position.copy(at);
    const d = new THREE.Mesh(new THREE.CylinderGeometry(r, r + 0.1, 0.2, 14), this.stoneM); d.position.y = 0.08; d.receiveShadow = true; g.add(d);
    const ring = new THREE.Mesh(new THREE.TorusGeometry(r - 0.2, 0.07, 4, 18), new THREE.MeshBasicMaterial({ color: 0x8a7a5a })); ring.rotation.x = Math.PI / 2; ring.position.y = 0.2; g.add(ring);
    const pl = { key, pos: at.clone(), r, g, ring, pressed: false }; this.plates.push(pl); return pl; }
  place(m) { const p = m.pos; m.g.position.copy(p); m.g.rotation.y = m.vis; m.body.position.y = m.bob; m.body.rotation.z = m.awake ? Math.sin(this.t * 7 + p.x) * 0.04 * Math.min(1, this.walking) : 0;
    for (const e of m.eyes) e.scale.setScalar(m.awake ? 0.7 + Math.sin(this.t * 5) * 0.1 : 0.01);
    const pf = m.pf; pf.x = p.x; pf.z = p.z; pf.top = p.y + SH; pf.bottom = p.y + SH - 0.4; const c = m.cc; c.x = p.x; c.z = p.z; c.top = p.y + SH - 0.35; c.bottom = p.y - 0.5; }

  // ----- the rule -----
  // how a mummer copies a step of yours: mirrored if its mask is silver, then turned a quarter turn left for each turn it has had
  map(m, dx, dz) { let x = dx, z = dz; if (m.mirror === 'x') x = -x; else if (m.mirror === 'z') z = -z; for (let k = 0; k < (m.turn & 3); k++) { const t = x; x = z; z = -t; } return [x, z]; }
  under(x, z, yRef) { let y = groundAt(x, z, yRef + 1.2); for (const d of this.decks) if (d.top < yRef + 1.2 && Math.hypot(x - d.x, z - d.z) < d.r) y = Math.max(y, d.top); for (const p of this.G.spells.pillars) if (p.life > 0 && Math.hypot(x - p.x, z - p.z) < p.r - 0.2 && p.top < yRef + 1.6) y = Math.max(y, p.top); return y; }
  can(m, x, z) { const G = this.G, y = m.pos.y;
    if (m.pen && !m.pen.some((r) => r.r ? Math.hypot(x - r.x, z - r.z) <= r.r - PEN_M : x >= r.x0 + PEN_M && x <= r.x1 - PEN_M && z >= r.z0 + PEN_M && z <= r.z1 - PEN_M)) return false;
    const gy = this.under(x, z, y); if (gy === -Infinity || gy > y + 0.7 || gy < y - 1.2) return false;
    for (const c of m.near) if (c.top > y + 0.4 && (c.bottom ?? -1e9) < y + SH && Math.hypot(x - c.x, z - c.z) < c.r + SR) return false;
    for (const o of this.mums) { if (o === m || Math.abs(o.pos.y - y) > SH) continue; const d = Math.hypot(x - o.pos.x, z - o.pos.z); if (d < 2 * SR && d < Math.hypot(m.pos.x - o.pos.x, m.pos.z - o.pos.z)) return false; }
    for (const p of G.spells.pillars) if (p.life > 0 && p.top > y + 0.7 && Math.hypot(x - p.x, z - p.z) < p.r + SR - 0.2) return false;
    const pp = G.player.pos, dp = Math.hypot(x - pp.x, z - pp.z); if (dp < SR + 0.45 && pp.y < y + SH - 0.3 && pp.y > y - 1.5 && dp < Math.hypot(m.pos.x - pp.x, m.pos.z - pp.z)) return false;
    return true; }
  wake(m) { if (m.awake) return; m.awake = true; sfx('chime'); burst(m.pos.clone().setY(m.pos.y + 2.4), { n: 24, color: 0xffc860, speed: 4, life: 0.6, size: 0.4 }); this.G.hintOnce('mum-woke', 'Awake: it copies your every step now. Tide puts it back to sleep where it stands.', 9);
    if (m.mirror) this.G.hintOnce('mum-mirror', 'A silver mask copies you mirrored: step toward it and it steps toward you.', 9); }
  sleep(m) { if (!m.awake) return; m.awake = false; sfx('splash'); burst(m.pos.clone().setY(m.pos.y + 2), { n: 24, color: 0xcfe6ff, speed: 4, life: 0.6, size: 0.45 }); }
  turn(m) { m.turn = (m.turn + 1) & 3; sfx('dodge'); burst(m.pos.clone().setY(m.pos.y + 1.6), { n: 18, color: 0xcff6ff, speed: 5, life: 0.4, size: 0.4, flat: true }); this.G.hintOnce('mum-turn', 'A quarter turn: the way it copies you has turned with it.', 8); }
  // a zone is a rect, or a circle { x, z, r, y } you stand in (y: within 2 of that height)
  inZone(Z, p) { if (Z.y !== undefined && Math.abs(p.y - Z.y) > 2) return false; return Z.r ? Math.hypot(p.x - Z.x, p.z - Z.z) < Z.r : p.x >= Z.x0 && p.x <= Z.x1 && p.z >= Z.z0 && p.z <= Z.z1; }
  body(m) { return v3.set(m.pos.x, m.pos.y + 1.6, m.pos.z); }
  lampOpen(i) { return i === 0 ? this.gateK > 0.8 || this.inCourt(this.G.player.pos) : i === 1 ? this.cageK > 0.8 : true; }
  inCourt(p) { return Math.hypot(p.x - this.court.x, p.z - this.court.z) < this.courtR - 0.6; }
  // the court's wall (and its portcullis while down) and the cage stop bolts and splashes
  walls(pos) { const c = this.court, d = Math.hypot(pos.x - c.x, pos.z - c.z);
    if (Math.abs(d - this.courtR) < 0.9 && pos.y < this.y0 + WALL_H) { const a = Math.atan2(pos.z - c.z, pos.x - c.x), g = Math.abs(Math.atan2(Math.sin(a - Math.PI), Math.cos(a - Math.PI))) < this.gapA; if (!g || this.gateK < 0.8) return true; }
    if (this.cageK < 0.8 && Math.abs(Math.hypot(pos.x - this.cageAt.x, pos.z - this.cageAt.z) - 1.6) < 0.5 && pos.y < this.y0 + 4.6 + this.cageK * 5) return true;
    return false; }

  // how squarely the camera looks at q (1 straight at it): you aim at a mummer with the camera, without a step it would copy
  look(q) { const G = this.G, p = G.player.pos; cf.set(-Math.sin(G.cam.yaw), 0, -Math.cos(G.cam.yaw)); const l = 1, dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz) || 1; return (dx * cf.x + dz * cf.z) / (d * l); }
  // the camera looking squarely at a mummer wins the aim whichever way you face, the most squarely looked at first
  aimK(m) { const l = this.look(m.pos); return l > 0.9 ? 1.6 + (l - 0.9) * 6 : 0; }
  // ----- hooks -----
  here() { return this.G.level === 'mum'; }
  fireAt(pos, r) { if (!this.here()) return false; const S = this.G.state.mum;
    for (const l of this.lamps) if (!S.lamps[l.i] && this.lampOpen(l.i) && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    if (this.walls(pos)) return true;
    const m = this.nearest(pos, 1.4 + r, (m) => !m.awake); if (m) { this.wake(m); return true; } return !!this.nearest(pos, 1.4 + r); }
  waterAt(pos, r) { if (!this.here()) return false; const m = this.nearest(pos, 1.7 + r, (m) => m.awake && !m.dry); if (m) { this.sleep(m); return true; }
    const d = this.nearest(pos, 1.7 + r, (m) => m.dry); if (d) { this.G.hintOnce('mum-dry', 'The canopy keeps the rain off this one: it will not sleep.', 8); burst(this.body(d).clone(), { n: 14, color: 0xcfe6ff, speed: 3, life: 0.4, size: 0.3 }); return true; } return !!this.nearest(pos, 1.7 + r); }
  // the nearest mummer within r of pos (that `ok` allows)
  nearest(pos, r, ok) { let best = null, bd = r; for (const m of this.mums) { if (ok && !ok(m)) continue; const d = pos.distanceTo(this.body(m)); if (d < bd) { bd = d; best = m; } } return best; }
  solidHit(pos) { if (!this.here()) return false; if (this.walls(pos)) return true; for (const m of this.mums) if (pos.distanceTo(this.body(m)) < 1.3) return true; return false; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const p = pl.pos; let best = null, bd = GUST_R;
    for (const m of this.mums) { const dx = m.pos.x - p.x, dz = m.pos.z - p.z, d = Math.hypot(dx, dz); if (d < bd && Math.abs(m.pos.y - p.y) < 8 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.55 || this.look(m.pos) > 0.9)) { bd = d; best = m; } }
    if (best) this.turn(best); }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.mum;
    const near = (q, r, dy = 10) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < dy;
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && this.lampOpen(l.i) && near(l.lamp.top, 26, 12)) consider(l.lamp.top.clone(), 0.5);
      for (const m of this.mums) if (!m.awake && near(m.pos, 30)) consider(this.body(m).clone(), 0.3 + this.aimK(m)); }
    if (k === 'tide' || k === 'water') for (const m of this.mums) if (m.awake && !m.dry && near(m.pos, 26)) consider(this.body(m).clone(), 0.4 + this.aimK(m));
    if (k === 'gale') for (const m of this.mums) if (near(m.pos, GUST_R, 8) && this.look(m.pos) > 0.9) consider(this.body(m).clone(), 0.5);
    if (k === 'terra') for (const m of this.mums) if (!m.awake && near(m.pos, 12, 3) && Math.hypot(m.pos.x - p.x, m.pos.z - p.z) > 2.5) consider(m.pos.clone().setY(m.pos.y + 0.2), 0.35 + this.aimK(m)); } // a pillar under a sleeping mummer lifts it
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.mum, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffd070, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a stage lantern is lit', `${n} of 3`, 'Its glow finds the heart'); G.ui.objective(`Light the three stage lanterns of Mummerfold &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three are lit', 'The Mask Heart stirs', 'Go to the heart'); G.ui.objective('The Mask Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.mum; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  // every mummer back home and asleep (the playtest uses this)
  reset() { for (const m of this.mums) { m.pos.copy(m.home); m.awake = false; m.turn = m.turn0; m.vy = 0; this.place(m); } this.last = null; }
  // true when p is too close to something laid out (the scatter keeps off)
  clear(p, r) { const near = (q, d) => q && Math.hypot(p.x - q.x, p.z - q.z) < d + r; const inR = (R, m = 2) => p.x > R.x0 - m - r && p.x < R.x1 + m + r && p.z > R.z0 - m - r && p.z < R.z1 + m + r;
    if (near(this.court, this.courtR + 3) || near(this.tor, 12) || near(this.Lp(MF.heart.x, MF.heart.z), 6) || near(this.Lp(MF.guard.x, MF.guard.z), 18) || near(this.stageAt, 12)) return true;
    if (inR(this.yardE) || inR(this.yardW) || inR(this.gallery) || this.maze.some((R) => inR(R)) || near(this.cageAt, 3)) return true;
    if (p.x < this.edgeW.x + 6 && Math.abs(p.z - this.edgeW.z) < 4) return true;
    return Math.hypot(p.x - this.isl.cx, p.z - (this.isl.cz + 38 * this.isl.S)) < 10 + r; }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) { this.last = null; return; }
    const S = G.state.mum, pl = G.player, p = pl.pos;
    // your step this frame (a teleport, a throw or a ride on Loft is no step)
    let dx = 0, dz = 0; if (this.last && !G.ray?.riding && !(pl.cannonT > 0) && !G.cut) { dx = p.x - this.last.x; dz = p.z - this.last.z; if (Math.hypot(dx, dz) > 1.2) dx = dz = 0; }
    this.last = (this.last || new THREE.Vector3()).copy(p); const stepping = Math.hypot(dx, dz) > 1e-4;
    this.walking = stepping ? Math.min(1, this.walking + dt * 6) : Math.max(0, this.walking - dt * 4);
    // the mummers
    let moving = 0;
    for (const m of this.mums) { if (!m.near) { const b = (m.pen || [rect(m.home.x - 40, m.home.x + 40, m.home.z - 40, m.home.z + 40)]).map((r) => r.r ? rect(r.x - r.r, r.x + r.r, r.z - r.r, r.z + r.r) : r).reduce((a, r) => rect(Math.min(a.x0, r.x0), Math.max(a.x1, r.x1), Math.min(a.z0, r.z0), Math.max(a.z1, r.z1)));
        m.near = colliders.filter((c) => !c.mum && !c.pen && c.x > b.x0 - c.r - 2 && c.x < b.x1 + c.r + 2 && c.z > b.z0 - c.r - 2 && c.z < b.z1 + c.r + 2); }
      // up onto a pillar raised under it, or down
      const gy = this.under(m.pos.x, m.pos.z, m.pos.y); if (gy > m.pos.y - 0.01) { m.pos.y = gy; m.vy = 0; } else if (gy > -Infinity) { m.vy -= FALL_G * dt; m.pos.y = Math.max(gy, m.pos.y + m.vy * dt); if (m.pos.y === gy) m.vy = 0; }
      m.moved = false;
      if (m.awake && stepping && pl.standingOn !== m.pf && (m.zone ? this.inZone(m.zone, p) : Math.hypot(p.x - m.pos.x, p.z - m.pos.z) < COPY_R) && Math.abs(p.y - m.pos.y) < 12) {
        const [mx, mz] = this.map(m, dx, dz), x0 = m.pos.x, z0 = m.pos.z;
        if (this.can(m, m.pos.x + mx, m.pos.z)) m.pos.x += mx; if (this.can(m, m.pos.x, m.pos.z + mz)) m.pos.z += mz;
        m.moved = Math.hypot(m.pos.x - x0, m.pos.z - z0) > 1e-4; if (m.moved) { moving++; m.pos.y = Math.max(m.pos.y, this.under(m.pos.x, m.pos.z, m.pos.y)); } }
      const want = m.yaw0 + m.turn * Math.PI / 2; let d = want - m.vis; d = Math.atan2(Math.sin(d), Math.cos(d)); m.vis += Math.sign(d) * Math.min(Math.abs(d), dt * 6);
      m.bob = m.moved ? Math.abs(Math.sin(this.t * 9)) * 0.12 : m.bob * 0.8; this.place(m); }
    if (moving >= 3 && !this.feat) this.feat = true;
    // the plates
    for (const q of this.plates) { const was = q.pressed; q.pressed = this.mums.some((m) => Math.hypot(m.pos.x - q.pos.x, m.pos.z - q.pos.z) < q.r && Math.abs(m.pos.y - q.pos.y) < 0.8);
      if (q.pressed !== was && !q.pressed && this.mums.some((m) => m.awake && m.moved && Math.hypot(m.pos.x - q.pos.x, m.pos.z - q.pos.z) < q.r + 1.5)) G.hintOnce('mum-off', 'It followed you off its plate. Tide puts a mummer to sleep where it stands.', 9);
      if (q.pressed !== was) { sfx(q.pressed ? 'chime' : 'clang'); q.ring.material.color.setHex(q.pressed ? 0xffd070 : 0x8a7a5a); q.g.position.y = q.pos.y - (q.pressed ? 0.08 : 0); } }
    // east: the portcullis rises while its plate is pressed
    { const want = this.plateE.pressed ? 1 : 0; this.gateK += Math.sign(want - this.gateK) * Math.min(Math.abs(want - this.gateK), GATE_V * dt); this.portcullis.position.y = this.y0 + this.gateK * 4.6;
      for (const c of this.gateCols) { c.bottom = this.y0 - 1 + this.gateK * 4.6; c.top = c.bottom + 6; } }
    // north: the cage lifts off the beacon while the maze's plate is pressed (and stays up once it is lit)
    { const want = this.plateN.pressed || S.lamps[1] ? 1 : 0; this.cageK += Math.sign(want - this.cageK) * Math.min(Math.abs(want - this.cageK), CAGE_V * dt); this.cage.position.y = this.y0 + this.cageK * 5; }
    // west: the stepping stones rise while both plates are pressed (and while you stand on one; for good once the islet's beacon is lit)
    { const onSt = this.stones.some((t) => pl.standingOn === t.pf), up = S.lamps[2] || (this.plateA.pressed && this.plateB.pressed) || onSt;
      for (const t of this.stones) { const lo = this.y0 - 7, hi = t.hi, want = up ? hi : lo, d = want - t.pf.top, v = (up ? STONE_UP : STONE_DOWN) * dt, mv = Math.sign(d) * Math.min(Math.abs(d), v * (1 + t.k * 0.04));
        t.pf.top += mv; t.pf.bottom = t.pf.top - 0.4; t.pf.vy = mv / dt; t.m.position.set(t.x, t.pf.top - 0.6, t.z); t.m.visible = t.pf.top > lo + 0.3; }
      if (up && !this.wasUp) { sfx('terra'); G.shake(0.3); } this.wasUp = up; }
    // Marlo's three marks
    if (!S.stage && this.marks.every((q) => q.pressed)) { S.stage = 1; sfx('fanfare'); G.ui.banner('all three on their marks', 'Places, please!', 'Tell Marlo'); G.save(); }
    // words when you first come near each puzzle
    const near = (q, r, dy = 8) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.mums.some((m) => !m.awake && near(m.pos, 8))) G.hintOnce('mum-first', 'A bronze mummer, asleep. Ember wakes it, and then it copies your every step.', 10);
    if (this.plates.some((q) => near(q.pos, 5))) G.hintOnce('mum-plate', 'A plate for the mummers. You are too light to press one.', 8);
    if (!S.lamps[0] && near(this.gateAt, 12)) G.hintOnce('mum-east', 'The portcullis lifts while the plate in the yard is pressed. The yard\'s mummer wears a silver mask: it mirrors you.', 11);
    if (!S.lamps[1] && p.x > this.gallery.x0 && p.x < this.gallery.x1 && Math.abs(p.z - (this.gallery.z0 + this.gallery.z1) / 2) < 5) G.hintOnce('mum-north', 'The maze\'s mummer copies you only while you walk the gallery, and the gallery runs east and west. A gust turns a mummer a quarter turn.', 12);
    if (!S.lamps[2] && near(this.W(-44, 4), 22)) G.hintOnce('mum-west', 'Both plates pressed and the stepping stones rise. One mummer copies you, the other mirrors you.', 11);
    if (near(this.tor, 9)) G.hintOnce('mum-tor', 'The tor is too high to climb. A Terra pillar raised under the old mummer lifts it, and it makes a step.', 10);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
