// Glissmere: the twenty-seventh world, a frozen mere (GLISS in world.js, the rinks in GL). Its rule is the ice block:
//   - On the mere's ice you slip: you speed up and slow down slowly (G.slipK, read in player.js). Snow holds your feet.
//   - A gust shoves the nearest ice block in front of you along its rink's grid, away from you (the way you face if you ride
//     it). It slides until something stops it: rock, another block, a stone stud, a pillar, the rink's edge. It stops ON snow
//     and on a plate.
//   - Open water: a block that slides in sinks and plugs the hole with ice (until you leave the world), and a new block forms
//     at its home. You fall in, and the cold sweeps you back to the last firm ice.
//   - Tide freezes the open water round where it lands (3 by 3 cells) for FREEZE_T seconds.
//   - Ember melts a snow drift into ice for MELT_T, cracked ice into open water for MELT_T, and an ice block back to its home.
//   - Terra on the mere raises a stone stud from the lake bed (STUD_H high): blocks stop against it.
//   - Plates are pressed only by blocks.
// East: the needle, too high to climb: stop a block beside it and climb the block (a stud stops a block in the needle's line).
// North: the beacon rock out in open water, caged until a block sits on the plate beside it: melt the drift, then freeze the
//   lane (or plug it, a block at a time).
// West: the causeway: ride a block out to the islet, freezing the gaps ahead; on the islet's plate it lifts the cage. Once that
//   lantern is lit the causeway freezes for good.
// The lead (the blossom): a floe stack in open water; freeze your way out to it.
// Ivo's ice-house (folk.js): three blocks into its three bays. The feat: a stud raised in a sliding block's path stops it.
// The Floe Tusker's arena (guardians.js) is the cracked rink in the west.
// State key `gliss` ({ lamps, ivo }).
import * as THREE from 'three';
import { groundAt, colliders, ramps, ISLANDS, GL, GLISS, glissOnIce } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const CS = GL.CS, BW = 2.7, BH = 2.4, SLIDE_V = 11, NH = 6.6, LH = 1.2, FLOE_H = 3.6, STUD_H = 1.4, STUD_T = 14, MAX_STUD = 2, STUD_V = 7;
const FREEZE_T = 20, MELT_T = 25, SINK_T = 1.2, BACK_T = 2, GUST_R = 15, SLIP = 0.2, CAGE_V = 1.6;
const v3 = new THREE.Vector3(), cf = new THREE.Vector3(), m4 = new THREE.Matrix4(), q0 = new THREE.Quaternion(), sc = new THREE.Vector3(), ps = new THREE.Vector3();
const ROCK = '#NLR', WATER = '~o';

export class Gliss {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.gliss = st.gliss || {}; const S = st.gliss; S.lamps = S.lamps || [0, 0, 0]; S.ivo = S.ivo || 0;
    this.t = 0; this.lamps = []; this.blocks = []; this.studs = []; this.plates = []; this.rinks = {}; this.feat = false; this.safe = null; this.cageK = [0, 0];
    const isl = this.isl = ISLANDS.find((i) => i.id === 'gliss'), WI = ISLANDS.find((i) => i.id === 'glissW');
    const lv = this.lv = (o) => { o.userData.level = 'gliss'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.iceM = L(0x86d2f2, { emissive: 0x0e3e58 }); this.rockM = L(0x7a8494); this.darkM = L(0x3e4656); this.snowM = L(0xeef2f8); this.woodM = L(0x7a5a3a); this.ironM = L(0x4a4e58);
    this.waterM = L(0x1e3e56, { emissive: 0x081a28 }); this.frostM = L(0xf2fbff, { emissive: 0x3a5464 }); this.plugM = L(0xa8d4ec, { emissive: 0x1a3444 }); this.crackM = L(0x5a7a92);
    const W = this.W = (dx, dz, yRef = GLISS.y + 30) => { const p = new THREE.Vector3(GLISS.x + dx, 0, GLISS.z + dz); p.y = groundAt(p.x, p.z, yRef); return p; };
    const box = this.box = (w, h, d, m, x, y, z, ry = 0) => { const b = lv(new THREE.Mesh(new THREE.BoxGeometry(w, h, d), m)); b.position.set(x, y, z); b.rotation.y = ry; b.castShadow = b.receiveShadow = true; return b; };
    const lvY = { ice: GLISS.y + GL.ice, base: GLISS.y + GL.base, deck: GLISS.y + GL.deck };

    // ----- the rinks: their cells, rocks, plates and blocks -----
    const waters = [], drifts = [], cracks = [];
    for (const k in GL.rinks) { const D = GL.rinks[k], R = { k, x0: GLISS.x + D.x0, z0: GLISS.z + D.z0, y: D.y !== undefined ? GLISS.y + D.y : lvY[D.lv], cols: D.rows[0].length, nr: D.rows.length, wall: !!D.wall, base: D.rows.map((r) => r.split('')) };
      const n = R.cols * R.nr; R.t = new Float32Array(n); R.plug = new Uint8Array(n); this.rinks[k] = R;
      for (let j = 0; j < R.nr; j++) for (let i = 0; i < R.cols; i++) { const c = R.base[j][i], p = this.cellPos(R, i, j);
        if (c === '~' || c === 'o' || c === 'c') waters.push([R, i, j]); if (c === 's') drifts.push([R, i, j]); if (c === 'c') cracks.push([R, i, j]);
        if (c === 'B') { R.base[j][i] = '.'; this.block(R, i, j); }
        if (c === 'P') this.plates.push({ R, i, j, pos: p, pressed: false, g: this.plateMesh(p) });
        if (c === '#') { const h = R.wall ? 3.6 : 1.7; if (R.wall) box(CS, h, CS, this.snowM, p.x, R.y + h / 2, p.z); else { const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(1.75, 0), this.rockM)); m.position.set(p.x, R.y + 0.6, p.z); m.rotation.set(i, j, i + j); m.scale.y = 0.75; m.castShadow = true; }
          colliders.push({ x: p.x, z: p.z, r: 1.6, top: R.y + h - 0.35, bottom: R.y - 1 }); G.platforms.push({ x: p.x, z: p.z, r: 1.3, top: R.y + h, bottom: R.y + h - 0.45, solid: true }); }
        if (c === 'L') { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.3, 1.6, LH + 0.6, 8), this.rockM)); m.position.set(p.x, R.y + (LH - 0.6) / 2, p.z); colliders.push({ x: p.x, z: p.z, r: 1.5, top: R.y + LH - 0.35, bottom: R.y - 1 }); G.platforms.push({ x: p.x, z: p.z, r: 1.55, top: R.y + LH, bottom: R.y + LH - 0.45, solid: true }); }
        if (c === 'N') { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.15, 1.6, NH, 7), this.rockM)); m.position.set(p.x, R.y + NH / 2, p.z); m.castShadow = true; // the needle, with a flat cap a little wider than its stem
          const cap = lv(new THREE.Mesh(new THREE.CylinderGeometry(2.2, 1.3, 0.9, 8), this.rockM)); cap.position.set(p.x, R.y + NH - 0.45, p.z); cap.castShadow = true; const sn = lv(new THREE.Mesh(new THREE.CylinderGeometry(2.15, 2.2, 0.12, 8), this.snowM)); sn.position.set(p.x, R.y + NH + 0.02, p.z);
          colliders.push({ x: p.x, z: p.z, r: 1.45, top: R.y + NH - 0.35, bottom: R.y - 1 }, { x: p.x, z: p.z, r: 2.1, top: R.y + NH - 0.35, bottom: R.y + NH - 0.9 }); G.platforms.push({ x: p.x, z: p.z, r: 2.15, top: R.y + NH, bottom: R.y + NH - 0.45, solid: true }); this.needle = p.clone().setY(R.y + NH); }
      }
      // the floe stack (the lead's 2 by 2 of R)
      const fr = []; for (let j = 0; j < R.nr; j++) for (let i = 0; i < R.cols; i++) if (R.base[j][i] === 'R') fr.push(this.cellPos(R, i, j));
      if (fr.length) { const c = fr.reduce((a, q) => a.add(q), new THREE.Vector3()).multiplyScalar(1 / fr.length); c.y = R.y; this.floe = c.clone().setY(R.y + FLOE_H);
        const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(2.6, 3.1, FLOE_H + 0.4, 9), this.snowM)); m.position.set(c.x, R.y + FLOE_H / 2 - 0.2, c.z); m.castShadow = true;
        colliders.push({ x: c.x, z: c.z, r: 3.0, top: R.y + FLOE_H - 0.35, bottom: R.y - 1 }); G.platforms.push({ x: c.x, z: c.z, r: 2.8, top: R.y + FLOE_H, bottom: R.y + FLOE_H - 0.45, solid: true }); }
      // a low snowbank round the rink (the causeway has its parapets instead, Ivo's house its walls)
      if (k !== 'cause' && !R.wall) { const w = R.cols * CS, h = R.nr * CS, cx = R.x0 + w / 2, cz = R.z0 + h / 2;
        box(w + 1.2, 0.45, 0.6, this.snowM, cx, R.y + 0.12, R.z0 - 0.3); box(w + 1.2, 0.45, 0.6, this.snowM, cx, R.y + 0.12, R.z0 + h + 0.3); box(0.6, 0.45, h, this.snowM, R.x0 - 0.3, R.y + 0.12, cz); box(0.6, 0.45, h, this.snowM, R.x0 + w + 0.3, R.y + 0.12, cz); } }

    // cell overlays: open water, new ice over it, a sunk block's plug, snow drifts, cracks (instanced, rewritten when a cell changes)
    const im = (geo, mat, list) => { const m = lv(new THREE.InstancedMesh(geo, mat, Math.max(1, list.length))); m.frustumCulled = false; m.receiveShadow = true; m.userData.cells = list; return m; };
    const flat = (h) => { const g = new THREE.BoxGeometry(CS - 0.06, h, CS - 0.06); g.translate(0, h / 2, 0); return g; };
    this.waterIM = im((() => { const g = new THREE.BoxGeometry(CS + 0.02, 0.05, CS + 0.02); g.translate(0, 0.025, 0); return g; })(), this.waterM, waters); this.frostIM = im(flat(0.12), this.frostM, waters); this.plugIM = im(flat(0.1), this.plugM, waters);
    { const g = new THREE.SphereGeometry(1.5, 8, 5, 0, 6.283, 0, Math.PI / 2); g.scale(1, 0.55, 1); this.driftIM = im(g, this.snowM, drifts); }
    { const parts = [[0, 0, 2.6, 0.4], [0.6, 0.5, 1.4, -0.9], [-0.7, -0.4, 1.2, 1.1], [0.2, -0.9, 1.0, 0.3]].map(([x, z, l, a]) => { const g = new THREE.BoxGeometry(l, 0.04, 0.09); g.rotateY(a); g.translate(x, 0.03, z); return g; });
      this.crackIM = im(mergeGeos(parts), this.crackM, cracks); }
    this.dirty = true;

    // ----- the causeway: a stone deck on piers out to the islet, parapets either side -----
    { const R = this.rinks.cause, zc = R.z0 + CS / 2, y = R.y, xa = R.x0 + CS * 1.5, xb = GLISS.x + GL.dock.x1 - 2;
      ramps.push({ a: new THREE.Vector3(xa, y, zc), b: new THREE.Vector3(xb, y, zc), w: CS / 2 + 0.05 });
      box(xb - xa, 1.4, CS + 1.6, this.rockM, (xa + xb) / 2, y - 0.72, zc); box(xb - xa, 0.04, CS, this.iceM, (xa + xb) / 2, y + 0.01, zc);
      for (const e of [-1, 1]) { box(xb - xa, 0.8, 0.5, this.darkM, (xa + xb) / 2, y + 0.4, zc + e * (CS / 2 + 0.4)); for (let x = xa; x <= xb; x += 1.6) colliders.push({ x, z: zc + e * (CS / 2 + 0.4), r: 0.5, top: y + 0.8, bottom: y - 1.5 }); }
      for (let x = xa + 8; x < xb - 4; x += 16) { const pier = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.1, 0.6, 9, 7), this.rockM)); pier.position.set(x, y - 5.8, zc); } }

    // ----- Ivo's ice-house: a roof on posts over the walled rink -----
    { const R = this.rinks.ivo, w = R.cols * CS, h = R.nr * CS, cx = R.x0 + w / 2, cz = R.z0 + h / 2;
        const hx = R.x0 + w + 4, hz = R.z0 + h - 3; box(4.4, 3.2, 4, this.woodM, hx, R.y + 1.6, hz); const rf = box(5.2, 0.3, 4.8, this.darkM, hx, R.y + 3.4, hz); rf.rotation.z = 0.12; colliders.push({ x: hx, z: hz, r: 2.4, top: R.y + 3.3 }); // Ivo's shed
      for (let k = 0; k < 3; k++) box(1.2, 0.9, 1.2, this.iceM, hx - 0.6 + k * 0.7, R.y + 0.45 + (k === 1 ? 0.9 : 0), hz + 2.8); this.ivoAt = W(GL.ivo.x, GL.ivo.z); }

    // ----- the lanterns: on the needle, on the beacon rock (caged), on the islet (caged) -----
    const lamp = (i, p) => { const b = new Brazier('gliss' + i, p, s); b.obj.userData.level = 'gliss'; colliders.push({ x: p.x, z: p.z, r: 0.6, top: p.y + 2.4, bottom: p.y - 0.2 }); this.lamps[i] = { i, pos: p.clone(), lamp: b }; };
    lamp(0, this.needle.clone());
    { const R = this.rinks.north; let at = null; for (let j = 0; j < R.nr; j++) for (let i = 0; i < R.cols; i++) if (R.base[j][i] === 'L') at = this.cellPos(R, i, j).setY(R.y + LH); lamp(1, at); }
    { const p = new THREE.Vector3(WI.cx - 4, 0, WI.cz); p.y = groundAt(p.x, p.z, WI.cy + 5); lamp(2, p); }
    this.cages = [1, 2].map((i) => { const cg = lv(new THREE.Group()), p = this.lamps[i].pos; cg.position.copy(p);
      for (let k = 0; k < 10; k++) { const a = k / 10 * 6.283, b = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 4.4, 4), this.ironM); b.position.set(Math.cos(a) * 1.6, 2.0, Math.sin(a) * 1.6); cg.add(b); }
      const lid = new THREE.Mesh(new THREE.ConeGeometry(1.9, 1.2, 10), this.ironM); lid.position.y = 4.7; cg.add(lid); const cc = { x: p.x, z: p.z, r: 1.85, top: p.y + 4.4, bottom: p.y - 1 }; colliders.push(cc); return { g: cg, at: p.clone(), cc }; });

    // ----- the blossom on the floe stack -----
    { const at = this.floe.clone().setY(this.floe.y + 1.1), Q = G.quests; Q.blossoms['gliss-floe'] = new Blossom('gliss-floe', 'gliss', at, s); Q.blossoms['gliss-floe'].show(true); Q.all = Object.values(Q.blossoms); }

    // ----- the shore: pines, ice spikes, snow mounds -----
    { const R = mulberry(4717), pineM = L(0x3e5a4e), trunkM = L(0x5a4636), spikeM = L(0xcfeaf8, { emissive: 0x18303e });
      for (let k = 0; k < 150; k++) { const a = R() * 6.283, d = 20 + R() * 56, p = W(Math.cos(a) * d, Math.sin(a) * d); if (p.y === -Infinity || this.clear(p, 2)) continue;
        if (k % 3 === 0) { const g = lv(new THREE.Group()); g.position.copy(p); const t = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.28, 1.4, 5), trunkM); t.position.y = 0.7; g.add(t);
          for (let j = 0; j < 3; j++) { const c = new THREE.Mesh(new THREE.ConeGeometry(1.5 - j * 0.38, 1.9, 7), j ? pineM : pineM); c.position.y = 1.6 + j * 1.1; c.castShadow = true; g.add(c); const cap = new THREE.Mesh(new THREE.ConeGeometry(1.0 - j * 0.28, 0.7, 7), this.snowM); cap.position.y = 2.15 + j * 1.1; g.add(cap); }
          colliders.push({ x: p.x, z: p.z, r: 0.45, top: p.y + 4 }); }
        else if (k % 3 === 1) { const m = lv(new THREE.Mesh(new THREE.ConeGeometry(0.35 + R() * 0.4, 1.4 + R() * 2.2, 5), spikeM)); m.position.copy(p).setY(p.y + 0.6); m.rotation.set((R() - 0.5) * 0.5, R() * 3, (R() - 0.5) * 0.5); }
        else { const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(0.8 + R() * 1.1, 0), this.rockM)); m.position.copy(p).setY(p.y + 0.2); m.rotation.set(R() * 3, R() * 3, R() * 3); m.scale.y = 0.55; colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 0.8 }); } } }

    // ----- the heart, foes -----
    { const hp = W(GL.heart.x, GL.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0xbfe4f6); }
    const foes = [[8, 30, 0], [44, -26, 1], [-12, 30, 0], [36, 18, 0], [-24, -40, 1], [58, 22, 0]].map(([x, z, k]) => { const p = W(x, z); if (k) p.y += 3; const g = k ? new Gloomwing(p, s, 'gliss') : new Gloomling(p, s, 'gliss'); g.obj.userData.level = 'gliss'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
  }

  // ----- building -----
  cellPos(R, i, j) { return new THREE.Vector3(R.x0 + (i + 0.5) * CS, R.y, R.z0 + (j + 0.5) * CS); }
  plateMesh(p) { const g = this.lv(new THREE.Group()); g.position.copy(p);
    const d = new THREE.Mesh(new THREE.CylinderGeometry(1.35, 1.45, 0.24, 14), this.rockM); d.position.y = 0.1; d.receiveShadow = true; g.add(d);
    const ring = new THREE.Mesh(new THREE.TorusGeometry(1.1, 0.07, 4, 18), new THREE.MeshBasicMaterial({ color: 0x6a8aa0 })); ring.rotation.x = Math.PI / 2; ring.position.y = 0.24; g.add(ring); g.userData.ring = ring; return g; }
  // an ice block at a cell of a rink (its home): a platform on top, a collider round it
  block(R, i, j) { const G = this.G, g = this.lv(new THREE.Group());
    const body = new THREE.Mesh(new THREE.BoxGeometry(BW, BH, BW), this.iceM); body.position.y = BH / 2; body.castShadow = true; g.add(body);
    const top = new THREE.Mesh(new THREE.BoxGeometry(BW - 0.5, 0.08, BW - 0.5), this.frostM); top.position.y = BH + 0.02; g.add(top);
    for (const e of [-1, 1]) { const st = new THREE.Mesh(new THREE.BoxGeometry(BW + 0.02, 0.1, 0.12), this.frostM); st.position.set(0, BH * (0.35 + e * 0.12), BW / 2 - 0.02); g.add(st); }
    const b = { R, home: [i, j], i, j, dir: null, t: 0, y: R.y, g, sinkT: 0, backT: 0, gone: false, meltT: 0 };
    b.pf = { x: 0, z: 0, r: 1.55, top: 0, bottom: 0, solid: true, vx: 0, vz: 0, iceBlock: b }; G.platforms.push(b.pf);
    b.cc = { x: 0, z: 0, r: 1.35, top: 0, bottom: 0, iceBlock: b }; colliders.push(b.cc);
    this.blocks.push(b); this.place(b); return b; }
  bpos(b) { const [di, dj] = b.dir || [0, 0], R = b.R; return v3.set(R.x0 + (b.i + 0.5 + di * b.t) * CS, b.y, R.z0 + (b.j + 0.5 + dj * b.t) * CS); }
  place(b) { const p = this.bpos(b); b.g.position.copy(p); b.g.visible = !b.gone;
    const pf = b.pf, c = b.cc, on = !b.gone && b.sinkT <= 0, mv = b.dir ? SLIDE_V : 0;
    pf.x = c.x = p.x; pf.z = c.z = p.z; pf.top = on ? p.y + BH : -1e9; pf.bottom = pf.top - 0.45; pf.vx = (b.dir?.[0] || 0) * mv; pf.vz = (b.dir?.[1] || 0) * mv;
    c.top = on ? p.y + BH - 0.35 : -1e9; c.bottom = p.y - 0.5; }

  // ----- the cells -----
  idx(R, i, j) { return j * R.cols + i; }
  // what a cell is now: '.' ice, '=' a plug, 'f' new ice over water, 's' snow, 'P' plate, '~' open water, 'o' a warm spring, 'c' cracked ice, '#' rock, ' ' outside
  kind(R, i, j) { if (i < 0 || j < 0 || i >= R.cols || j >= R.nr) return ' '; const c = R.base[j][i], n = this.idx(R, i, j);
    if (ROCK.includes(c)) return '#';
    if (c === '~' || c === 'o') { if (R.plug[n]) return '='; if (R.k === 'cause' && this.G.state.gliss.lamps[2]) return '='; return c === '~' && R.t[n] > 0 ? 'f' : c; }
    if (c === 'c') return R.t[n] > 0 ? (R.plug[n] ? '=' : '~') : 'c';
    if (c === 's') return R.t[n] > 0 ? '.' : 's';
    return c; }
  // the rink and cell under a world point (within 1.2 of the rink's floor), or null
  cellAt(x, z, y) { for (const k in this.rinks) { const R = this.rinks[k]; if (Math.abs(y - R.y) > 1.2) continue; const i = Math.floor((x - R.x0) / CS), j = Math.floor((z - R.z0) / CS);
      if (i >= 0 && j >= 0 && i < R.cols && j < R.nr) return { R, i, j }; } return null; }
  blockAt(R, i, j, not) { return this.blocks.find((b) => b !== not && !b.gone && b.sinkT <= 0 && b.R === R && ((b.i === i && b.j === j) || (b.dir && b.t > 0 && b.i + b.dir[0] === i && b.j + b.dir[1] === j))); }
  studAt(R, i, j) { return this.studs.find((u) => u.R === R && u.i === i && u.j === j && u.h > 0.3); }
  // a block may not go into this cell
  blocked(R, i, j, b) { const k = this.kind(R, i, j); if (k === '#' || k === ' ') return true; if (this.blockAt(R, i, j, b) || this.studAt(R, i, j)) return true;
    const p = this.cellPos(R, i, j); for (const q of this.G.spells.pillars) if (q.life > 0 && q.top > R.y + 0.6 && Math.hypot(q.x - p.x, q.z - p.z) < q.r + 1.1) return true; return false; }

  // ----- the rule -----
  push(b, d) { if (b.dir || b.sinkT > 0 || b.gone) return false; const [di, dj] = d;
    if (this.blocked(b.R, b.i + di, b.j + dj, b)) { sfx('thud'); burst(this.bpos(b).clone().setY(b.y + 1.2), { n: 10, color: 0xdff4ff, speed: 3, life: 0.4, size: 0.4 }); this.G.hintOnce('gliss-stuck', 'Something stops it that way. A block slides until it meets rock, another block or a stud.', 8); return false; }
    b.dir = d; b.t = 0; b.pushT = this.t; sfx('ice'); sfx('gust'); this.G.hintOnce('gliss-slide', 'It slides until something stops it. It stops on snow and on a plate, and it sinks in open water.', 9); return true; }
  stepBlock(b, dt) { const R = b.R;
    if (b.sinkT > 0) { b.sinkT -= dt; b.y = R.y - (1 - Math.max(0, b.sinkT) / SINK_T) * (BH + 0.4); if (b.sinkT <= 0) { b.gone = true; b.backT = BACK_T; } return; }
    if (b.gone) { if ((b.backT -= dt) <= 0 && !this.blockAt(R, b.home[0], b.home[1], b) && !this.studAt(R, b.home[0], b.home[1])) this.respawn(b); return; }
    if (!b.dir) return; const [di, dj] = b.dir;
    if (b.t > 0 && this.blocked(R, b.i + di, b.j + dj, b)) { this.caught(b); b.dir = null; b.t = 0; sfx('thud'); return; } // something rose in its way
    b.t += SLIDE_V * dt / CS;
    while (b.dir && b.t >= 1) { b.i += di; b.j += dj; b.t -= 1; const k = this.kind(R, b.i, b.j);
      if (k === '~' || k === 'o') { this.sink(b); return; }
      if (k === 's' || k === 'P') { b.dir = null; b.t = 0; sfx('thud'); burst(this.bpos(b).clone().setY(b.y + 0.4), { n: 12, color: 0xf4f8ff, speed: 3, life: 0.5, size: 0.45, flat: true }); return; }
      if (this.blocked(R, b.i + di, b.j + dj, b)) { this.caught(b); b.dir = null; b.t = 0; sfx('thud'); rumble(0.3, 0.2, 80); return; } } }
  caught(b) { const u = this.studAt(b.R, b.i + b.dir[0], b.j + b.dir[1]); if (u && u.born > b.pushT) this.feat = true; } // the feat: a stud raised in a sliding block's path stops it
  sink(b) { const R = b.R, n = this.idx(R, b.i, b.j); b.dir = null; b.t = 0; b.sinkT = SINK_T; R.plug[n] = 1; this.dirty = true; sfx('splash');
    burst(this.cellPos(R, b.i, b.j).setY(R.y + 0.3), { n: 40, color: 0xcfefff, speed: 6, life: 0.8, size: 0.55, up: 3 }); this.G.hintOnce('gliss-plug', 'It sank and plugged the hole with ice. A new block forms where it started.', 9); }
  respawn(b) { b.gone = false; b.sinkT = 0; b.dir = null; b.t = 0; b.i = b.home[0]; b.j = b.home[1]; b.y = b.R.y; sfx('ice'); burst(this.bpos(b).clone().setY(b.y + 1.2), { n: 24, color: 0xdff4ff, speed: 4, life: 0.6, size: 0.45 }); }
  melt(b) { if (b.gone || b.sinkT > 0) return; sfx('burn'); burst(this.bpos(b).clone().setY(b.y + 1.2), { n: 30, color: 0xcfefff, speed: 5, life: 0.7, size: 0.5, up: 2 }); b.gone = true; b.dir = null; b.t = 0; b.backT = 1.2;
    this.G.hintOnce('gliss-melt', 'Melted. A new block freezes where it started.', 7); }
  // a stone stud from the lake bed at a cell (or, off the rinks, under p on the mere's ice)
  stud(R, i, j, p) { const G = this.G; let x, z, y;
    if (R) { const k = this.kind(R, i, j); if (k === '~' || k === 'o') { G.hintOnce('gliss-deep', 'Open water: a stud cannot rise through it. Freeze it first.', 8); sfx('splash'); return true; }
      if (k === '#' || this.blockAt(R, i, j)) { burst(this.cellPos(R, i, j).setY(R.y + 0.4), { n: 10, color: 0xdfe8f0, speed: 3, life: 0.4, size: 0.4 }); return true; } const c = this.cellPos(R, i, j); x = c.x; z = c.z; y = R.y; const old = this.studAt(R, i, j); if (old) { old.life = STUD_T; return true; } }
    else { x = p.x; z = p.z; y = GLISS.y + GL.ice; }
    if (this.studs.length >= MAX_STUD) { const o = this.studs.reduce((a, u) => (u.life < a.life ? u : a)); o.life = Math.min(o.life, 0.01); }
    const m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.2, 1.45, STUD_H + 1, 7), this.rockM)); m.castShadow = true;
    const u = { R, i, j, x, z, y, h: 0, life: STUD_T, m, born: this.t }; u.pf = { x, z, r: 1.3, top: y, bottom: y - 0.45, solid: true, vy: 0 }; G.platforms.push(u.pf); u.cc = { x, z, r: 1.25, top: y, bottom: y - 1 }; colliders.push(u.cc);
    this.studs.push(u); sfx('terra'); G.shake(0.2); burst(v3.set(x, y + 0.3, z), { n: 26, color: 0xdfe8f0, speed: 5, life: 0.6, size: 0.5, flat: true });
    G.hintOnce('gliss-stud', 'On the ice, Terra raises only a stud from the lake bed: short, but a block stops against it.', 9); return true; }
  // Tide: freeze the open water round a cell
  freeze(R, i, j) { let n = 0; for (let b = -1; b <= 1; b++) for (let a = -1; a <= 1; a++) { const ii = i + a, jj = j + b; if (ii < 0 || jj < 0 || ii >= R.cols || jj >= R.nr) continue; const c = R.base[jj][ii], q = this.idx(R, ii, jj);
      if (c === '~' && !R.plug[q]) { R.t[q] = FREEZE_T; n++; } } if (n) { this.dirty = true; sfx('ice'); burst(this.cellPos(R, i, j).setY(R.y + 0.3), { n: 30, color: 0xe8f8ff, speed: 5, life: 0.6, size: 0.5, flat: true });
      this.G.hintOnce('gliss-freeze', 'The water froze where the splash landed, but new ice does not last. Hurry across.', 9); } return n; }
  // the lanterns: open when you stand on the needle, when the cage is up
  lampOpen(i) { const p = this.G.player.pos, l = this.lamps[i]; return i === 0 ? Math.hypot(p.x - l.pos.x, p.z - l.pos.z) < 4 && Math.abs(p.y - l.pos.y) < 1.6 : this.cageK[i - 1] > 0.8; }
  onPlate(b) { return !b.dir && this.plates.some((q) => q.R === b.R && q.i === b.i && q.j === b.j); }
  riding() { const on = this.G.player.standingOn; return on?.iceBlock || null; }

  // how squarely the camera looks at q (1 straight at it)
  look(q) { const G = this.G, p = G.player.pos; cf.set(-Math.sin(G.cam.yaw), 0, -Math.cos(G.cam.yaw)); const dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz) || 1; return (dx * cf.x + dz * cf.z) / d; }
  // ----- hooks -----
  here() { return this.G.level === 'gliss'; }
  fireAt(pos, r) { if (!this.here()) return false; const S = this.G.state.gliss;
    for (const l of this.lamps) if (!S.lamps[l.i] && this.lampOpen(l.i) && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    if (this.cageHit(pos)) return true;
    for (const b of this.blocks) if (!b.gone && b.sinkT <= 0 && pos.distanceTo(v3.copy(this.bpos(b)).setY(b.y + BH / 2)) < 1.7 + r) { if (this.riding() !== b && !this.onPlate(b)) this.melt(b); return true; } // a block on a plate is pressed down hard: fire only glances off it
    const c = this.cellAt(pos.x, pos.z, pos.y - 0.6); if (!c || pos.y > c.R.y + 1.2) return false; const { R } = c;
    for (let b = -1; b <= 1; b++) for (let a = -1; a <= 1; a++) { const i = c.i + a, j = c.j + b; if (i < 0 || j < 0 || i >= R.cols || j >= R.nr) continue; const q = this.cellPos(R, i, j); if (Math.hypot(q.x - pos.x, q.z - pos.z) > 1.6 + r) continue;
      const k = this.kind(R, i, j), n = this.idx(R, i, j);
      if (k === 's') { R.t[n] = MELT_T; this.dirty = true; sfx('burn'); burst(q.setY(R.y + 0.6), { n: 30, color: 0xffd8a0, speed: 4, life: 0.6, size: 0.5, up: 2 }); this.G.hintOnce('gliss-drift', 'The drift melted to ice: a block slides on over it now. The snow drifts back after a while.', 9); return true; }
      if (k === 'c') { R.t[n] = MELT_T; this.dirty = true; sfx('splash'); burst(q.setY(R.y + 0.3), { n: 30, color: 0xcfefff, speed: 4, life: 0.6, size: 0.5, up: 2 }); return true; }
      if (k === 'f') { R.t[n] = 0.001; this.dirty = true; sfx('splash'); return true; } }
    return false; }
  waterAt(pos, r) { if (!this.here()) return false; if (this.cageHit(pos)) return true; const c = this.cellAt(pos.x, pos.z, pos.y - 0.6); if (!c || pos.y > c.R.y + 1.4) return false;
    const k = this.kind(c.R, c.i, c.j); if (k === 'o') { this.G.hintOnce('gliss-spring', 'A warm spring: it never freezes. Only a sunk block fills it.', 8); return true; }
    return this.freeze(c.R, c.i, c.j) > 0 || k === '~'; }
  cageHit(pos) { for (let i = 0; i < 2; i++) { const C = this.cages[i]; if (this.cageK[i] < 0.8 && Math.abs(Math.hypot(pos.x - C.at.x, pos.z - C.at.z) - 1.6) < 0.5 && pos.y < C.at.y + 4.4 + this.cageK[i] * 5 && pos.y > C.at.y - 0.5) return true; } return false; }
  solidHit(pos) { if (!this.here()) return false; if (this.cageHit(pos)) return true; { const c = this.cellAt(pos.x, pos.z, pos.y); if (c && pos.y < c.R.y + 0.2) return true; } /* a rink floor, water too: the causeway gaps have nothing under them */ for (const b of this.blocks) if (!b.gone && b.sinkT <= 0 && pos.distanceTo(v3.copy(this.bpos(b)).setY(b.y + BH / 2)) < 1.5) return true; return false; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const on = this.riding();
    if (on) { this.push(on, Math.abs(f.x) > Math.abs(f.z) ? [Math.sign(f.x), 0] : [0, Math.sign(f.z)]); return; } // ride it the way you face
    const p = pl.pos; let best = null, bd = GUST_R;
    for (const b of this.blocks) { if (b.gone || b.sinkT > 0 || b.dir) continue; const q = this.bpos(b), dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz); if (d >= bd || Math.abs(b.y - p.y) > 4) continue;
      if (d > 2.4 && (dx * f.x + dz * f.z) / d < 0.6) continue; if (b.R.wall && !this.sight(b.R, p, q)) continue; bd = d; best = b; }
    if (!best) return; const q = this.bpos(best).clone(), dx = q.x - p.x, dz = q.z - p.z; this.push(best, Math.abs(dx) > Math.abs(dz) ? [Math.sign(dx), 0] : [0, Math.sign(dz)]); }
  // no wall cell between p and q (a gust does not go through the ice-house's walls)
  sight(R, p, q) { const n = Math.ceil(Math.hypot(q.x - p.x, q.z - p.z) / 0.8); for (let k = 1; k < n; k++) { const x = p.x + (q.x - p.x) * k / n, z = p.z + (q.z - p.z) * k / n, i = Math.floor((x - R.x0) / CS), j = Math.floor((z - R.z0) / CS);
      if (i >= 0 && j >= 0 && i < R.cols && j < R.nr && R.base[j][i] === '#') return false; } return true; }
  terraAt(t) { if (!this.here()) return false; const c = this.cellAt(t.x, t.z, t.y); if (c) return this.stud(c.R, c.i, c.j);
    if (glissOnIce(t.x, t.z) && Math.abs(t.y - (GLISS.y + GL.ice)) < 1.2) return this.stud(null, 0, 0, t); return false; }
  terraHere(p) { if (!this.here()) return false; const c = this.cellAt(p.x, p.z, p.y); if (c) return this.stud(c.R, c.i, c.j);
    if (glissOnIce(p.x, p.z) && Math.abs(p.y - (GLISS.y + GL.ice)) < 1.2) return this.stud(null, 0, 0, p); return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.gliss;
    const near = (q, r, dy = 6) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < dy, ride = this.riding(), fx = -Math.sin(G.cam.yaw), fz = -Math.cos(G.cam.yaw);
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && this.lampOpen(l.i) && near(l.lamp.top, 26, 12)) consider(l.lamp.top.clone(), 0.6);
      for (const b of this.blocks) if (b !== ride && !b.gone && b.sinkT <= 0 && !this.onPlate(b) && near(this.bpos(b), 22)) { const l = this.look(this.bpos(b)); if (l > 0.97) consider(this.bpos(b).clone().setY(b.y + BH / 2), 0.3 + (l - 0.97) * 10); } }
    for (const key in this.rinks) { const R = this.rinks[key]; if (Math.abs(R.y - p.y) > 6) continue;
      const i0 = Math.max(0, Math.floor((p.x - 26 - R.x0) / CS)), i1 = Math.min(R.cols - 1, Math.floor((p.x + 26 - R.x0) / CS)), j0 = Math.max(0, Math.floor((p.z - 26 - R.z0) / CS)), j1 = Math.min(R.nr - 1, Math.floor((p.z + 26 - R.z0) / CS));
      for (let j = j0; j <= j1; j++) for (let i = i0; i <= i1; i++) { const c = this.kind(R, i, j); if (!'s~cf'.includes(c)) continue; const q = this.cellPos(R, i, j), dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz); if (d < 1.5 || d > 26) continue;
        if ((k === 'ember' || k === 'fire') && (c === 's' || c === 'c') && d < 22) { const l = this.look(q); consider(q.setY(R.y + 0.3), (c === 's' ? 0.3 : 0.15) + (l > 0.97 ? 0.35 : 0)); }
        else if ((k === 'tide' || k === 'water') && (c === '~' || (c === 'f' && R.t[this.idx(R, i, j)] < 6))) { let bonus = 0.2;
          if (ride?.dir) { const al = dx * ride.dir[0] + dz * ride.dir[1], side = Math.abs(dx * ride.dir[1] - dz * ride.dir[0]); bonus = al > 7 && al < 24 && side < 2 ? 0.9 - Math.abs(al - 14) * 0.02 : -1; }
          else if ((dx * fx + dz * fz) / d < 0.5) continue; consider(q.setY(R.y + 0.1), bonus); } } } }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.gliss, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xbfe8ff, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (i === 2) { this.dirty = true; G.ui.hint('The causeway froze from end to end: you can walk home.', 9); }
    if (n < 3) { G.ui.banner('a frost lantern is lit', `${n} of 3`, 'Its glow finds the heart'); G.ui.objective(`Light the three frost lanterns of Glissmere &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three are lit', 'The Floe Heart stirs', 'Go to the heart'); G.ui.objective('The Floe Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.gliss; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  // every block home, every cell as it was (the playtest uses this; leaving the world does too)
  reset() { for (const b of this.blocks) { b.gone = false; b.sinkT = 0; b.dir = null; b.t = 0; b.i = b.home[0]; b.j = b.home[1]; b.y = b.R.y; this.place(b); }
    for (const k in this.rinks) { this.rinks[k].t.fill(0); this.rinks[k].plug.fill(0); } for (const u of this.studs) u.life = Math.min(u.life, 0.01); this.dirty = true; }
  // true when p is too close to something laid out (the scatter keeps off)
  clear(p, r) { const ox = p.x - GLISS.x, oz = p.z - GLISS.z; if (glissOnIce(p.x, p.z)) return true;
    for (const k in GL.rinks) { const D = GL.rinks[k], w = D.rows[0].length * CS, h = D.rows.length * CS; if (ox > D.x0 - 3 - r && ox < D.x0 + w + 3 + r && oz > D.z0 - 3 - r && oz < D.z0 + h + 3 + r) return true; }
    const D = GL.dock; if (ox > D.x0 - 3 && ox < D.x1 + 3 && oz > D.z0 - 3 && oz < D.z1 + 3) return true;
    return Math.hypot(ox - GL.heart.x, oz - GL.heart.z) < 7 + r || Math.hypot(ox, oz - 64) < 10 + r || Math.hypot(ox - GL.ivo.x, oz - GL.ivo.z) < 4 + r; }

  // the overlays, rewritten when a cell has changed
  draw() { const hide = (M, n) => { m4.compose(ps.set(0, -1e4, 0), q0, sc.set(0, 0, 0)); M.setMatrixAt(n, m4); };
    const put = (M, n, R, i, j, dy) => { const c = this.cellPos(R, i, j); m4.compose(ps.set(c.x, R.y + dy, c.z), q0, sc.set(1, 1, 1)); M.setMatrixAt(n, m4); };
    this.waterIM.userData.cells.forEach(([R, i, j], n) => { const k = this.kind(R, i, j), q = this.idx(R, i, j);
      if (k === '~' || k === 'o' || k === 'f') put(this.waterIM, n, R, i, j, 0.02); else hide(this.waterIM, n);
      if (k === 'f') { put(this.frostIM, n, R, i, j, 0.03); const f = Math.min(1, R.t[q] / 4); this.frostIM.setMatrixAt(n, m4.compose(ps.set(this.cellPos(R, i, j).x, R.y + 0.03, this.cellPos(R, i, j).z), q0, sc.set(0.5 + f * 0.5, 1, 0.5 + f * 0.5))); } else hide(this.frostIM, n);
      if (k === '=') put(this.plugIM, n, R, i, j, 0.03); else hide(this.plugIM, n); });
    this.driftIM.userData.cells.forEach(([R, i, j], n) => { if (this.kind(R, i, j) === 's') put(this.driftIM, n, R, i, j, 0); else hide(this.driftIM, n); });
    this.crackIM.userData.cells.forEach(([R, i, j], n) => { if (this.kind(R, i, j) === 'c') put(this.crackIM, n, R, i, j, 0); else hide(this.crackIM, n); });
    for (const M of [this.waterIM, this.frostIM, this.plugIM, this.driftIM, this.crackIM]) M.instanceMatrix.needsUpdate = true; }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G);
    if (!this.here()) { G.slipK = 1; if (this.wasHere) { this.wasHere = false; this.reset(); } return; } this.wasHere = true;
    const S = G.state.gliss, pl = G.player, p = pl.pos;
    // the cells' timers (new ice thaws, drifts and cracks freeze back); the overlays follow
    for (const k in this.rinks) { const R = this.rinks[k], T = R.t; for (let n = 0; n < T.length; n++) if (T[n] > 0) { const was = T[n]; T[n] = Math.max(0, was - dt); if (T[n] === 0 || (was > 4 && T[n] <= 4) || (T[n] < 4 && Math.floor(was * 4) !== Math.floor(T[n] * 4))) this.dirty = true;
        if (T[n] === 0) { const j = Math.floor(n / R.cols), i = n % R.cols, c = R.base[j][i]; if (c === 'c') R.plug[n] = 0;
          if (c === '~' || c === 'c') { const b = this.blocks.find((b) => !b.gone && b.sinkT <= 0 && b.R === R && b.i === i && b.j === j && !b.dir); if (b && !R.plug[n]) this.sink(b); } } } }
    if (this.dirty) { this.dirty = false; this.draw(); }
    // the blocks
    let sliding = 0; for (const b of this.blocks) { this.stepBlock(b, dt); this.place(b); if (b.dir) sliding++; }
    // Ivo's three bays (the snow in the ice-house's back wall)
    if (!S.ivo) { const R = this.rinks.ivo; if ([2, 4, 6].every((i) => this.blocks.some((b) => b.R === R && !b.dir && !b.gone && b.sinkT <= 0 && b.i === i && b.j === 0))) { S.ivo = 1; sfx('fanfare'); G.ui.banner('all three in their bays', 'Square and true', 'Tell Ivo'); G.save(); } }
    // the studs rise and sink
    for (const u of this.studs) { u.life -= dt; const want = u.life > 0 ? STUD_H : 0, d = want - u.h, mv = Math.sign(d) * Math.min(Math.abs(d), STUD_V * dt); u.h += mv;
      u.pf.top = u.y + u.h; u.pf.bottom = u.pf.top - 0.45; u.pf.vy = mv / dt; u.cc.top = u.y + u.h - 0.3; u.m.position.set(u.x, u.y + u.h - (STUD_H + 1) / 2, u.z); }
    this.studs = this.studs.filter((u) => { if (u.life <= 0 && u.h <= 0.001) { this.G.scene.remove(u.m); u.pf.solid = false; u.pf.top = -1e9; u.cc.top = -1e9; const i = G.platforms.indexOf(u.pf); if (i >= 0) G.platforms.splice(i, 1); const c = colliders.indexOf(u.cc); if (c >= 0) colliders.splice(c, 1); return false; } return true; });
    // the plates and the cages
    for (const q of this.plates) { const was = q.pressed; q.pressed = this.blocks.some((b) => !b.gone && b.sinkT <= 0 && !b.dir && b.R === q.R && b.i === q.i && b.j === q.j);
      if (q.pressed !== was) { sfx(q.pressed ? 'chime' : 'clang'); q.g.userData.ring.material.color.setHex(q.pressed ? 0xbfe8ff : 0x6a8aa0); q.g.position.y = q.pos.y - (q.pressed ? 0.1 : 0); } }
    this.cages.forEach((C, n) => { const q = this.plates.find((pl) => pl.R === (n ? this.rinks.cause : this.rinks.north)), want = q?.pressed || S.lamps[n + 1] ? 1 : 0;
      this.cageK[n] += Math.sign(want - this.cageK[n]) * Math.min(Math.abs(want - this.cageK[n]), CAGE_V * dt); C.g.position.y = C.at.y + this.cageK[n] * 5; C.cc.bottom = C.at.y - 1 + this.cageK[n] * 5; C.cc.top = C.at.y + 4.4 + this.cageK[n] * 5; });
    // the lanterns: reach one while it is open and it kindles
    for (const l of this.lamps) if (!S.lamps[l.i] && this.lampOpen(l.i) && Math.hypot(p.x - l.pos.x, p.z - l.pos.z) < 2.4 && Math.abs(p.y - l.pos.y) < 1.8) this.lightLamp(l.i);
    // ice under your feet: you slip; open water: you fall in and are swept back
    const busy = G.cut || G.voyage.travel || pl.frozen; let slick = false;
    if (pl.grounded && !pl.standingOn && !busy) { const c = this.cellAt(p.x, p.z, p.y);
      if (c) { const k = this.kind(c.R, c.i, c.j); if ((k === '~' || k === 'o') && p.y < c.R.y + 0.4) { this.sweep(); return; } slick = '.=fc'.includes(k); if (k !== 'f' && k !== '~' && k !== 'o') (this.safe = this.safe || new THREE.Vector3()).copy(p); }
      else { slick = glissOnIce(p.x, p.z) && p.y < GLISS.y + GL.ice + 0.3; (this.safe = this.safe || new THREE.Vector3()).copy(p); } }
    G.slipK = slick ? SLIP : 1;
    // words when you first come near each puzzle
    const near = (q, r, dy = 8) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.blocks.some((b) => !b.gone && near(this.bpos(b), 7))) G.hintOnce('gliss-first', 'An ice block. A gust shoves it away from you, and it slides until something stops it.', 10);
    if (slick) G.hintOnce('gliss-slip', 'Ice: you slip. Snow holds your feet.', 7);
    if (!S.lamps[0] && near(this.needle, 16, 10)) G.hintOnce('gliss-east', 'The needle is too high to climb. A block stopped beside it is a step. Terra raises a stud on the ice: a block stops against it.', 12);
    if (!S.lamps[1] && near(this.lamps[1].pos, 20)) G.hintOnce('gliss-north', 'The cage lifts while a block sits on the plate beside it. Ember melts a drift; Tide freezes open water for a while.', 12);
    if (!S.lamps[2] && near(this.W(-58, -38.5), 10)) G.hintOnce('gliss-west', 'The causeway runs out to the islet, gapped with open water. Stand on the block and gust the way you face to ride it; Tide freezes the gaps ahead.', 12);
    if (near(this.floe, 22, 10)) G.hintOnce('gliss-lead', 'A floe stack out in the open water. Tide freezes a path, a patch at a time, and new ice does not last.', 10);
  }
  sweep() { const G = this.G, pl = G.player; sfx('splash'); burst(v3.set(pl.pos.x, pl.pos.y + 0.3, pl.pos.z), { n: 36, color: 0xdff4ff, speed: 6, life: 0.9, size: 0.55, up: 3 });
    const dest = this.safe || this.W(0, 64); pl.teleport(dest.clone().setY(dest.y + 0.3)); pl.vel.set(0, 0, 0); pl.iframes = 1; G.ui.flash(0.4, '#cfefff'); G.snapCamera();
    G.hintOnce('gliss-cold', 'The cold water threw you back to firm ice.', 7); }
}
function mergeGeos(list) { const pos = [], nor = [], idx = []; let off = 0;
  for (const g of list) { const gi = g.toNonIndexed(); const a = gi.attributes.position.array, b = gi.attributes.normal.array; for (let k = 0; k < a.length; k++) { pos.push(a[k]); nor.push(b[k]); } off += a.length / 3; }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(nor, 3)); return g; }
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
