// Slipdale: the twenty-third world, a dale of clay pits and bottle kilns (SLIP in world.js, design units in SD).
// Its rule is clay. Columns of clay stand on clay beds:
//   - a gust leans a soft column away from you, an eighth of a turn at a time (the lean snaps to the eight compass ways), and
//     it stops as soon as it touches something: the ground, a cliff's rim, a Terra pillar, another column. A gust from the
//     side it leans to stands it back up a step. Leaned far enough (`WALK`) its top is a ramp you can walk up (world `ramps`).
//   - soft clay gives under your weight: stand on one for `SLUMP_T` and it slumps into a mound on its bed.
//   - Ember bakes a column hard: it holds you, and the wind cannot bend it. Baking one while it is still leaning over is the
//     feat. Tide softens baked clay again.
//   - Terra on a clay bed raises a new soft column there, straight up (and a Terra pillar anywhere is a prop to lean on).
// A column turns about the foot of its leaning side (`pivot`), so the underside is the line that meets things.
// East: a column 13 short of the mesa's cliff (a ring of posts all round): lean it onto the rim, bake it, walk up to the kiln.
// North: an empty bed at the edge: raise, lean it right over onto the islet `slipN`, bake, cross.
// West: a baked column leans the wrong way: soften it, stand it up, lean it onto the sea stack `slipS`, bake, climb; on the
//   stack an empty bed (raise, lean it out over `slipW`, bake, walk off its end); on `slipW` a column that leans back onto the
//   stack is the way home.
// Blossom `slip-high`: a column out in the open, with the blossom where its top is at exactly two steps (45 degrees) south.
// Ottilie the potter (folk.js) wants three jugs thrown and fired on her wheels by the landing (`ottSetup`).
// State key `slip` ({ lamps, ott }).
import * as THREE from 'three';
import { P, groundAt, colliders, ramps, ISLANDS, SD, SLIP } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const STEP = Math.PI / 8, LEAN_V = 0.9, WALK = 0.7, SLUMP_T = 1.0, RISE_T = 0.7, COL_R = 1.15, MOUND = 0.1;
const SOFT = 0x948f86, BAKED = 0xc0643a;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), q4 = new THREE.Quaternion(), ax = new THREE.Vector3();
// the eight compass ways, as unit vectors (0 east, 2 south, 4 west, 6 north)
const WAYS = [...Array(8)].map((_, k) => new THREE.Vector3(Math.cos(k * Math.PI / 4), 0, Math.sin(k * Math.PI / 4)));
const snap = (x, z) => { const k = ((Math.round(Math.atan2(z, x) / (Math.PI / 4)) % 8) + 8) % 8; return WAYS[k].clone(); };

export class Slip {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.slip = st.slip || {}; const S = st.slip; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.lamps = []; this.cols = []; this.decks = []; // decks: floors a column can rest on (the Bottle Kiln's)
    const isl = this.isl = ISLANDS.find((i) => i.id === 'slip'), Sc = isl.S, NI = ISLANDS.find((i) => i.id === 'slipN'), SI = this.stackI = ISLANDS.find((i) => i.id === 'slipS'), WI = ISLANDS.find((i) => i.id === 'slipW');
    const lv = this.lv = (o) => { o.userData.level = 'slip'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.brickM = L(0xa85a3a); this.darkM = L(0x4a3a32); this.woodM = L(0x7a5a3a); this.bedM = L(0x6a5a4c); this.clayM = L(0xb09a7e);
    const W = this.W = (dx, dz) => { const p = new THREE.Vector3(SLIP.x + dx, 0, SLIP.z + dz); p.y = groundAt(p.x, p.z, SLIP.y + 30); return p; };
    const Lp = this.Lp = (lx, lz) => W(lx * Sc, lz * Sc);
    const edge = (from, dx, dz, yRef) => { let last = from.clone(); for (let k = 0; k < 300; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5, y = groundAt(x, z, yRef); if (y === -Infinity || y < yRef - 12) break; last = new THREE.Vector3(x, y, z); } return last; };
    // a thrown-clay column: bulges and throwing rings, one unit tall and wide (scaled per column)
    { const pts = []; for (let k = 0; k <= 12; k++) { const y = k / 12; pts.push(new THREE.Vector2(1 + 0.06 * Math.sin(y * Math.PI * 5) - 0.05 * y + (k === 0 ? 0.08 : 0), y)); } pts.push(new THREE.Vector2(0.75, 1.0)); pts.push(new THREE.Vector2(0, 1.0));
      pts.unshift(new THREE.Vector2(0, 0)); this.colGeo = new THREE.LatheGeometry(pts, 12); this.colGeo.computeVertexNormals(); }
    this.moundGeo = new THREE.SphereGeometry(1, 12, 6, 0, Math.PI * 2, 0, Math.PI / 2);

    // ----- east: the mesa (posts all round its cliff) and a column 13 short of its west rim -----
    { const M = SD.mesa, c = this.mesa = Lp(M.x, M.z), R = M.r * Sc, top = SLIP.y + SD.base + M.h; this.mesaTop = top; c.y = top;
      const n = Math.ceil((R + 0.75) * 6.283 / 1.2); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.cos(a) * (R + 0.75), z: c.z + Math.sin(a) * (R + 0.75), r: 0.8, top: top - 0.5, cam: false }); }
      const b = W(c.x - SLIP.x - R - 13 - COL_R, c.z - SLIP.z); this.colE = this.column('E', b, 18, { dir: WAYS[0] }); }

    // ----- north: an empty bed at the edge; the islet beyond -----
    { const e = edge(W(0, 0), 0, -1, SLIP.y + SD.base + 3), b = W(e.x - SLIP.x, e.z - SLIP.z + 2.8), far = NI.cz + NI.R * 0.95;
      this.colN = this.column('N', b, Math.abs(b.z - far) + 3.5, { dir: WAYS[6], none: true }); }

    // ----- west: a baked column leaning back toward the dale; the stack; the islet -----
    { const e = edge(W(0, 0), -1, 0, SLIP.y + SD.base + 3), b = W(e.x - SLIP.x + 2.8, e.z - SLIP.z), face = SI.cx + SI.R * 0.95, top = SI.cy;
      const dh = Math.abs(b.x - COL_R - face), dv = top - b.y; this.colW = this.column('W', b, Math.hypot(dh, dv) + 3, { dir: WAYS[4], baked: true, lean: STEP, leanDir: WAYS[0] });
      const sb = new THREE.Vector3(SI.cx - SI.R * 0.55, 0, SI.cz + 2.4); sb.y = groundAt(sb.x, sb.z, top + 3); const wEdge = WI.cx + WI.R * 0.95;
      this.colS = this.column('S', sb, Math.abs(sb.x - COL_R - wEdge) + 4.5, { dir: WAYS[4], none: true });
      const wb = new THREE.Vector3(WI.cx + WI.R * 0.72, 0, WI.cz - 2.4); wb.y = groundAt(wb.x, wb.z, WI.cy + 3); const wf = SI.cx - SI.R * 0.95;
      this.colB = this.column('B', wb, Math.hypot(Math.abs(wb.x + COL_R - wf), top - wb.y) + 2.5, { dir: WAYS[0] }); }

    // ----- the blossom: out in the open, where a column's top is at two steps south -----
    { const b = Lp(12, 16), H = 16, c = this.colX = this.column('X', b, H, { dir: WAYS[2] }), th = STEP * 2, piv = b.clone().addScaledVector(WAYS[2], COL_R);
      const hx = -2 * COL_R * Math.cos(th) + H * Math.sin(th), hy = 2 * COL_R * Math.sin(th) + H * Math.cos(th), at = piv.clone().addScaledVector(WAYS[2], hx - 0.6); at.y = b.y + hy + 1.1;
      const Q = G.quests; Q.blossoms['slip-high'] = new Blossom('slip-high', 'slip', at, s); Q.blossoms['slip-high'].show(true); Q.all = Object.values(Q.blossoms); this.blossomAt = at; c.blossom = true; }

    // ----- kilns: bottle kilns with the beacon fire in their mouths; ember lights them -----
    const kiln = (i, p) => { const g = lv(new THREE.Group()); g.position.copy(p);
      const prof = [[2.3, 0], [2.5, 1.0], [2.3, 2.1], [1.5, 3.0], [0.85, 3.5], [0.85, 3.75], [0.7, 3.75]].map(([r, y]) => new THREE.Vector2(r, y)), m = new THREE.Mesh(new THREE.LatheGeometry(prof, 14), this.brickM); m.castShadow = m.receiveShadow = true; m.userData.look = 'brick'; g.add(m);
      const mouth = new THREE.Mesh(new THREE.CircleGeometry(0.55, 10), new THREE.MeshBasicMaterial({ color: 0x1a1010 })); mouth.position.set(0, 0.6, 2.45); g.add(mouth);
      colliders.push({ x: p.x, z: p.z, r: 2.5, top: p.y + 3.6 });
      const b = new Brazier('slip' + i, p.clone().setY(p.y + 3.6), s); b.obj.userData.level = 'slip'; this.lamps[i] = { i, pos: p.clone().setY(p.y + 3.6), lamp: b }; };
    kiln(0, W(this.mesa.x - SLIP.x + 3, this.mesa.z - SLIP.z).setY(this.mesaTop));
    { const p = new THREE.Vector3(NI.cx, 0, NI.cz - 2); p.y = groundAt(p.x, p.z, NI.cy + 6); kiln(1, p); }
    { const p = new THREE.Vector3(WI.cx - 2.5, 0, WI.cz + 2); p.y = groundAt(p.x, p.z, WI.cy + 6); kiln(2, p); }

    // ----- scatter: drying racks, pots, clay heaps; and a few low kilns for show -----
    { const R = mulberry(3831);
      for (let k = 0; k < 34; k++) { const a = R() * 6.283, d = (8 + R() * 30) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = groundAt(p.x, p.z, SLIP.y + 30); if (p.y === -Infinity || this.clear(p, 5)) continue;
        const kind = k % 4;
        if (kind === 0) { const g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = R() * 6; for (const sx of [-1, 1]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.16, 1.6, 0.16), this.woodM); post.position.set(sx * 1.2, 0.8, 0); g.add(post); }
          for (const y of [0.7, 1.3]) { const sh = new THREE.Mesh(new THREE.BoxGeometry(2.6, 0.08, 0.6), this.woodM); sh.position.y = y; g.add(sh); for (let j = -1; j <= 1; j++) { const pot = new THREE.Mesh(new THREE.CylinderGeometry(0.16, 0.2, 0.36, 8), R() < 0.5 ? this.clayM : this.brickM); pot.position.set(j * 0.75, y + 0.22, 0); g.add(pot); } } }
        else if (kind === 1) { const m = lv(new THREE.Mesh(new THREE.SphereGeometry(0.6 + R() * 0.6, 8, 5, 0, 6.283, 0, Math.PI / 2), this.clayM)); m.position.copy(p); m.scale.y = 0.6; }
        else if (kind === 2) { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.42, 0.9, 9), this.brickM)); m.position.copy(p).setY(p.y + 0.45); m.rotation.z = R() < 0.3 ? 1.4 : 0; m.castShadow = true; }
        else { const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(0.4 + R() * 0.5, 0), this.darkM)); m.position.copy(p).setY(p.y + 0.15); m.scale.y = 0.6; } } }

    // ----- the heart, foes -----
    { const hp = Lp(SD.heart.x, SD.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0xffb070); }
    const foes = [[-12, 4, 0], [6, -16, 0], [-2, 12, 1], [-34, 24, 0], [10, -30, 1], [32, 18, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('slip', x, z, 3), s, 'slip') : new Gloomling(P('slip', x, z), s, 'slip'); g.obj.userData.level = 'slip'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
  }

  // ----- columns -----
  // A column on a bed at `bed` (on the ground), H tall. o: { dir (its lean way), lean, baked, none (an empty bed), leanDir }
  column(key, bed, H, o = {}) {
    const mat = patchLit(new THREE.MeshLambertMaterial({ color: o.baked ? BAKED : SOFT, flatShading: true }));
    const c = { key, bed: bed.clone(), H, r: COL_R, mat, soft: !o.baked, lean: o.lean || 0, target: o.lean || 0, dir: (o.leanDir || o.dir || WAYS[0]).clone(), k: o.none ? 0 : 1, state: o.none ? 'none' : 'up', press: 0, rest: false, moving: false, riseT: 0,
      init: { soft: !o.baked, lean: o.lean || 0, dir: (o.leanDir || o.dir || WAYS[0]).clone(), none: !!o.none } };
    // the bed: a dark round of clay, a faint ring when Terra could raise a column there
    const bm = this.lv(new THREE.Mesh(new THREE.CircleGeometry(2.2, 18), this.bedM)); bm.rotation.x = -Math.PI / 2; bm.position.copy(bed).setY(bed.y + 0.05);
    c.ring = this.lv(new THREE.Mesh(new THREE.RingGeometry(2.0, 2.25, 24), new THREE.MeshBasicMaterial({ color: 0xffc080, transparent: true, opacity: 0.3, depthWrite: false }))); c.ring.rotation.x = -Math.PI / 2; c.ring.position.copy(bed).setY(bed.y + 0.08);
    c.g = this.lv(new THREE.Group()); c.body = new THREE.Mesh(this.colGeo, mat); c.body.castShadow = c.body.receiveShadow = true; c.g.add(c.body);
    c.mound = this.lv(new THREE.Mesh(this.moundGeo, mat)); c.mound.position.copy(bed); c.mound.scale.set(COL_R * 1.7, H * MOUND, COL_R * 1.7); c.mound.visible = false;
    c.pf = { x: bed.x, z: bed.z, r: COL_R, top: bed.y + H, bottom: bed.y + H - 0.45, solid: false, clay: c }; this.G.platforms.push(c.pf);
    c.ramp = { a: new THREE.Vector3(), b: new THREE.Vector3(1, 0, 0), w: -1 }; ramps.push(c.ramp);
    c.step = { a: new THREE.Vector3(), b: new THREE.Vector3(1, 0, 0), w: -1 }; ramps.push(c.step); // a short slope from the ground onto a column lying low
    c.col = { x: bed.x, z: bed.z, r: COL_R, top: -1e9 }; colliders.push(c.col);
    this.cols.push(c); this.place(c); return c;
  }
  // where the foot of the leaning side is, and the points of the column in its own lean plane: (a along dir, h up)
  pivot(c, out = v3) { return out.copy(c.bed).addScaledVector(c.dir, c.r); }
  at(c, a, h, th, out) { const co = Math.cos(th), si = Math.sin(th); return this.pivot(c, out).addScaledVector(c.dir, a * co + h * si).setY(c.bed.y - a * si + h * co); }
  axisEnds(c, A, B) { this.at(c, -c.r, 0, c.lean, A); this.at(c, -c.r, c.H * c.k, c.lean, B); }
  // the column touches something at this lean: its underside (the line through the pivot) meets ground, a pillar or another column
  contact(c, th) { const G = this.G, co = Math.cos(th), si = Math.sin(th), P0 = this.pivot(c, v4.clone());
    for (let h = 0.8; h <= c.H + 0.01; h += 0.5) { const x = P0.x + c.dir.x * h * si, z = P0.z + c.dir.z * h * si, y = c.bed.y + h * co;
      const g = groundAt(x, z, y + 40); if (g !== -Infinity && y < g + 0.05 && y > g - 14 && Math.hypot(x - c.bed.x, z - c.bed.z) > c.r + 0.6) return true;
      for (const q of G.spells?.pillars || []) if (q.life > 0 && Math.hypot(x - q.x, z - q.z) < q.r + 0.1 && y < q.top + 0.05 && y > q.base - 1) return true;
      for (const o of this.cols) if (o !== c && o.state === 'up' && o.k > 0.9 && this.axisDist(o, x, y, z) < o.r + 0.1) return true;
      for (const d of this.decks) if (Math.hypot(x - d.x, z - d.z) < d.r && y < d.top + 0.05 && y > d.top - 1.4) return true; }
    return false; }
  axisDist(c, x, y, z) { const A = this.at(c, -c.r, 0, c.lean, new THREE.Vector3()), B = this.at(c, -c.r, c.H * c.k, c.lean, new THREE.Vector3()); const dx = B.x - A.x, dy = B.y - A.y, dz = B.z - A.z, L2 = dx * dx + dy * dy + dz * dz;
    const t = L2 > 0 ? Math.max(0, Math.min(1, ((x - A.x) * dx + (y - A.y) * dy + (z - A.z) * dz) / L2)) : 0; return Math.hypot(x - A.x - dx * t, y - A.y - dy * t, z - A.z - dz * t); }
  // the top surface as a ramp from the ground (walkable once leaned past WALK), the end disc as a platform before that
  place(c) { const up = c.state === 'up' || c.state === 'rise', th = c.lean, k = c.k;
    c.g.visible = up && k > 0.01; c.mound.visible = c.state === 'mound'; c.ring.visible = c.state === 'none' || c.state === 'mound';
    if (c.g.visible) { this.pivot(c, c.g.position); ax.set(c.dir.z, 0, -c.dir.x); c.g.quaternion.setFromAxisAngle(ax, th); c.body.position.set(-c.dir.x * c.r, 0, -c.dir.z * c.r);
      // the body's own offset is in the group's frame, which the lean turns: the foot's centre sits r behind the pivot
      c.body.scale.set(c.r, c.H * k, c.r); }
    const walk = c.state === 'up' && th >= WALK && k > 0.99;
    if (walk) { const h0 = Math.max(-2 * c.r * Math.tan(Math.min(th, 1.5)), -2 * c.r); /* from the ground behind its foot, or (lying flat) from its foot's far edge */ this.at(c, -2 * c.r, h0, th, c.ramp.a); this.at(c, -2 * c.r, c.H, th, c.ramp.b); c.ramp.w = c.r * 1.05;
      const rise = c.ramp.a.y - c.bed.y; if (rise > 0.5) { const back = Math.max(2.5, rise * 1.7); c.step.b.copy(c.ramp.a); c.step.a.copy(c.ramp.a).addScaledVector(c.dir, -back); c.step.a.y = groundAt(c.step.a.x, c.step.a.z, c.ramp.a.y + 1); if (c.step.a.y === -Infinity) c.step.a.y = c.bed.y; c.step.w = c.r * 1.05; } else c.step.w = -1; }
    else { c.ramp.w = -1; c.step.w = -1; }
    if (c.state === 'up' && th < WALK && k > 0.99) { const T = this.at(c, -c.r, c.H, th, v4); c.pf.x = T.x; c.pf.z = T.z; c.pf.top = T.y; c.pf.bottom = T.y - 0.45; c.pf.r = c.r; c.pf.solid = true; }
    else if (c.state === 'mound') { c.pf.x = c.bed.x; c.pf.z = c.bed.z; c.pf.top = c.bed.y + c.H * MOUND * 0.8; c.pf.bottom = c.bed.y - 0.2; c.pf.r = COL_R * 1.4; c.pf.solid = true; }
    else c.pf.solid = false;
    c.col.top = (c.state === 'up' && th < WALK && k > 0.05) ? c.bed.y + c.H * k * Math.cos(th) - 0.35 : -1e9; } // a little under its top, so whoever stands on it is not pushed off
  // you are on this column: on its end disc, or on its ramp
  riding(c) { const pl = this.G.player, p = pl.pos; if (!pl.grounded) return false; if (pl.standingOn === c.pf && c.pf.solid) return true; return this.onRamp(c.ramp, p); }
  onRamp(r, p) { if (r.w < 0) return false;
    const dx = r.b.x - r.a.x, dz = r.b.z - r.a.z, L2 = dx * dx + dz * dz, t = ((p.x - r.a.x) * dx + (p.z - r.a.z) * dz) / L2; if (t < 0 || t > 1.02) return false;
    if (Math.hypot(p.x - r.a.x - dx * t, p.z - r.a.z - dz * t) > r.w) return false; return Math.abs(p.y - (r.a.y + (r.b.y - r.a.y) * Math.min(1, t))) < 0.4; }
  bake(c) { if (!c.soft) return; const G = this.G; c.soft = false; c.mat.color.setHex(BAKED); sfx('brazier'); const m = this.mid(c); burst(m, { n: 40, color: 0xff9a50, speed: 5, life: 0.8, size: 0.55, up: 2 }); rumble(0.4, 0.3, 160);
    if (c.moving) this.caughtAt = this.t; c.target = c.lean; c.moving = false; c.press = 0;
    G.hintOnce('slip-baked', 'Baked hard. It holds you now, and no wind will bend it. Tide softens it again.', 8); }
  soften(c) { if (c.soft) return; c.soft = true; c.mat.color.setHex(SOFT); sfx('splash'); burst(this.mid(c), { n: 30, color: 0xd8e8f0, speed: 4, life: 0.7, size: 0.5, up: 2 }); this.G.hintOnce('slip-soft', 'Soft again: the wind can bend it, and it will give under you.', 7); }
  slump(c) { const G = this.G; c.state = 'mound'; c.lean = c.target = 0; c.press = 0; c.rest = false; c.moving = false; sfx('thud'); G.shake?.(0.25); burst(c.bed.clone().setY(c.bed.y + 1), { n: 34, color: 0x8a8070, speed: 4, life: 0.8, size: 0.7 }); this.place(c);
    G.hintOnce('slip-slump', 'Soft clay gives under your weight. Bake it with Ember first, and it holds. Terra on its bed raises it again.', 10); }
  raise(c) { const G = this.G; c.state = 'rise'; c.riseT = 0; c.k = 0; c.lean = c.target = 0; c.soft = true; c.mat.color.setHex(SOFT); c.press = 0; c.rest = false; c.moving = false; c.dir.copy(c.init.dir); sfx('rumble'); burst(c.bed.clone().setY(c.bed.y + 0.5), { n: 30, color: 0xb09a7e, speed: 4, life: 0.7, size: 0.6 }); this.place(c); }
  mid(c) { return this.at(c, -c.r, c.H * c.k * 0.5, c.lean, new THREE.Vector3()); }
  // the point of a column's axis nearest you, kept a little in from its ends (where a bolt aims)
  aimPt(c) { const p = this.G.player.pos, A = this.at(c, -c.r, 1.2, c.lean, new THREE.Vector3()), B = this.at(c, -c.r, Math.max(1.3, c.H * c.k - 1), c.lean, new THREE.Vector3()), d = B.clone().sub(A), L2 = d.lengthSq();
    const t = L2 > 0 ? Math.max(0, Math.min(1, ((p.x - A.x) * d.x + (p.y + 1 - A.y) * d.y + (p.z - A.z) * d.z) / L2)) : 0; return A.addScaledVector(d, t); }
  hitCol(c, pos, r) { if (c.state === 'mound') return pos.distanceTo(v3.copy(c.bed).setY(c.bed.y + 0.6)) < COL_R * 1.7 + r; if (c.state !== 'up' && c.state !== 'rise') return false; return this.axisDist(c, pos.x, pos.y, pos.z) < c.r + r + 0.3; }

  // ----- Ottilie's wheels (from folk.js): three lumps of dry clay; wet, throw (a gust), fire -----
  ottSetup(at) { const G = this.G, side = new THREE.Vector3(1, 0, 0); this.ott = [];
    for (let i = 0; i < 3; i++) { const p = at.clone().addScaledVector(side, (i - 1) * 3.4); p.y = groundAt(p.x, p.z, p.y + 4); const g = this.lv(new THREE.Group()); g.position.copy(p);
      const leg = new THREE.Mesh(new THREE.CylinderGeometry(0.18, 0.24, 0.8, 8), this.woodM); leg.position.y = 0.4; g.add(leg); const wheel = new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.7, 0.12, 16), this.darkM); wheel.position.y = 0.86; g.add(wheel);
      const mat = patchLit(new THREE.MeshLambertMaterial({ color: 0xc8b898, flatShading: true })), lump = new THREE.Mesh(new THREE.SphereGeometry(0.42, 10, 7), mat); lump.position.y = 1.15; lump.scale.y = 0.7; g.add(lump);
      const jp = [[0, 0], [0.32, 0.02], [0.42, 0.3], [0.36, 0.6], [0.2, 0.8], [0.16, 1.0], [0.24, 1.08], [0.2, 1.1]].map(([r, y]) => new THREE.Vector2(r, y)), jug = new THREE.Mesh(new THREE.LatheGeometry(jp, 12), mat); jug.position.y = 0.92; jug.visible = false; g.add(jug);
      this.ott.push({ i, pos: p.clone().setY(p.y + 1.15), g, wheel, lump, jug, mat, st: G.state.slip.ott ? 'fired' : 'dry', spin: 0 }); }
    for (const w of this.ott) this.ottLook(w); }
  ottLook(w) { const s = w.st; w.lump.visible = s === 'dry' || s === 'soft' || s === 'lump'; w.jug.visible = s === 'jug' || s === 'fired'; w.mat.color.setHex(s === 'dry' ? 0xc8b898 : s === 'soft' || s === 'jug' ? 0x8a857c : BAKED); w.lump.scale.set(1, s === 'lump' ? 0.5 : 0.7, 1); }

  // ----- spells -----
  here() { return this.G.level === 'slip'; }
  fireAt(pos, r) { if (!this.here()) return false; const G = this.G, S = G.state.slip;
    for (const l of this.lamps) if (!S.lamps[l.i] && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    let wn = null, wd = 1e9; for (const w of this.ott || []) { const d = pos.distanceTo(w.pos); if (d < 1.0 + r && d < wd) { wd = d; wn = w; } } /* the nearest wheel takes the fire */
    if (wn) { const w = wn; if (w.st === 'jug') { w.st = 'fired'; sfx('brazier'); burst(w.pos.clone(), { n: 26, color: 0xff9a50, speed: 4, life: 0.7, size: 0.45 }); this.ottLook(w); }
      else if (w.st === 'soft') { w.st = 'lump'; sfx('brazier'); this.ottLook(w); G.hintOnce('slip-ott-lump', 'Fired as a lump. Wet it to start again: it has to be thrown on the wheel first.', 8); } return true; }
    let best = null, bd = 1e9; for (const c of this.cols) if (c.soft && this.hitCol(c, pos, r)) { const d = pos.distanceTo(this.mid(c)); if (d < bd) { bd = d; best = c; } }
    if (best) { this.bake(best); return true; }
    return false; }
  waterAt(pos, r) { if (!this.here()) return false; const G = this.G; let hit = false;
    for (const c of this.cols) if (!c.soft && this.hitCol(c, pos, r + 0.4)) { this.soften(c); hit = true; }
    for (const w of this.ott || []) if (pos.distanceTo(w.pos) < 1.4 + r && (w.st === 'dry' || w.st === 'lump')) { w.st = 'soft'; sfx('splash'); burst(w.pos.clone(), { n: 16, color: 0xd8e8f0, speed: 3, life: 0.5, size: 0.4 }); this.ottLook(w); hit = true; }
    return hit; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const G = this.G, p = pl.pos;
    // Ottilie's wheels: a soft lump in front is thrown into a jug
    { let w = null, wd = 1e9; for (const q of this.ott || []) { const dx = q.pos.x - p.x, dz = q.pos.z - p.z, d = Math.hypot(dx, dz); if (d < 10 && d < wd && Math.abs(q.pos.y - p.y) < 4 && (d < 2 || (dx * f.x + dz * f.z) / d > 0.5)) { wd = d; w = q; } }
      if (w && w.st === 'soft') { w.st = 'jug'; w.spin = 1.2; sfx('gust'); burst(w.pos.clone(), { n: 18, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.35, flat: true }); this.ottLook(w); return; }
      if (w && w.st === 'dry') { G.hintOnce('slip-ott-dry', 'Too dry to throw. Wet it first.', 6); return; } }
    let best = null, bd = 1e9;
    for (const c of this.cols) { if (c.state !== 'up' || c.k < 0.99) continue; const A = this.at(c, -c.r, 0, c.lean, v3), dx = A.x - p.x, dz = A.z - p.z, d = Math.hypot(dx, dz);
      if (d < 12 && d < bd && Math.abs(A.y - p.y) < 6 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.5)) { bd = d; best = c; } }
    const c = best; if (!c) return;
    burst(this.mid(c), { n: 14, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.45, flat: true });
    if (!c.soft) { G.hintOnce('slip-hard', 'Baked hard: the wind cannot bend it. Tide softens baked clay.', 7); sfx('clang'); return; }
    if (c.lean < 0.02 && c.target < 0.02) { c.dir.copy(snap(f.x, f.z)); c.target = STEP; c.rest = false; }
    else { const d = f.x * c.dir.x + f.z * c.dir.z;
      if (d > 0.35) { if (c.rest && this.contact(c, c.lean + 0.03)) G.hintOnce('slip-rest', 'It rests on something: it will lean no further that way.', 6); else { c.rest = false; } if (!c.rest) c.target = Math.min(Math.PI / 2, Math.round(c.target / STEP) * STEP + STEP); }
      else if (d < -0.35) { c.target = Math.max(0, Math.round(c.target / STEP) * STEP - STEP); c.rest = false; }
      else G.hintOnce('slip-side', 'From the side the wind only shakes it. Gust from behind to lean it further, or from in front to stand it up.', 8); }
    G.hintOnce('slip-lean', 'The wind leans soft clay, a step at a time, until it rests on something.', 7); }
  terraAt(t) { if (!this.here()) return false; const p = this.G.player.pos;
    for (const c of this.cols) if ((c.state === 'none' || c.state === 'mound') && Math.hypot(p.x - c.bed.x, p.z - c.bed.z) < 2.0 && Math.abs(p.y - c.bed.y) < 1.6) { this.raise(c); return true; } // the bed you stand on
    for (const c of this.cols) if (Math.hypot(t.x - c.bed.x, t.z - c.bed.z) < 2.4 && Math.abs(t.y - c.bed.y) < 3 && Math.abs(p.y - c.bed.y) < 6) { this.raise(c); return true; }
    return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.slip;
    const near = (q, r, dy = 9) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < dy;
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && near(l.lamp.top, 30, 12)) consider(l.lamp.top.clone(), 0.3);
      for (const c of this.cols) if (c.soft && c.state === 'up' && c.k > 0.99) { const a = this.aimPt(c); if (near(a, 26, 12)) consider(a, c.lean > 0.05 ? 0.35 : 0.15); }
      for (const w of this.ott || []) if (w.st === 'jug' && near(w.pos, 20)) consider(w.pos.clone(), 0.4); }
    if (k === 'tide' || k === 'water') { for (const c of this.cols) if (!c.soft && c.state === 'up') { const a = this.aimPt(c); if (near(a, 22, 12)) consider(a, 0.25); }
      for (const w of this.ott || []) if ((w.st === 'dry' || w.st === 'lump') && near(w.pos, 20)) consider(w.pos.clone(), 0.4); }
    if (k === 'gale') { for (const c of this.cols) if (c.soft && c.state === 'up' && c.k > 0.99) { const A = this.at(c, -c.r, 1.5, c.lean, new THREE.Vector3()); if (near(A, 12, 6)) consider(A, 0.3); }
      for (const w of this.ott || []) if (w.st === 'soft' && near(w.pos, 10)) consider(w.pos.clone(), 0.4); }
    if (k === 'terra') for (const c of this.cols) if ((c.state === 'none' || c.state === 'mound') && near(c.bed, 9, 4)) {
      if (Math.hypot(p.x - c.bed.x, p.z - c.bed.z) < 2.0 && Math.abs(p.y - c.bed.y) < 1.6) { const f = G.player.facing(); consider(new THREE.Vector3(p.x + f.x * 1.2, c.bed.y + 0.3, p.z + f.z * 1.2), 0.9); } /* the bed under your feet: aim just ahead, not straight down */
      else consider(c.bed.clone().setY(c.bed.y + 0.3), 0.6); } }
  solidHit(pos) { if (!this.here()) return false; for (const c of this.cols) if (c.state === 'up' && c.k > 0.5 && this.axisDist(c, pos.x, pos.y, pos.z) < c.r + 0.1) return true; return false; }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.slip, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffb070, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a kiln is fired', `${n} of 3`, 'Its glow finds the heart'); G.ui.objective(`Light the three kilns of Slipdale &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three are fired', 'The Kiln Heart stirs', 'Go to the heart'); G.ui.objective('The Kiln Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.slip; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  // true when p is too close to something laid out (scatter keeps off)
  clear(p, r) { for (const c of this.cols) { if (Math.hypot(p.x - c.bed.x, p.z - c.bed.z) < r + 3) return true; const e = this.at(c, -c.r, c.H, Math.PI / 2, v3); if (Math.hypot(p.x - (c.bed.x + e.x) / 2, p.z - (c.bed.z + e.z) / 2) < c.H / 2 + r) return true; }
    if (Math.hypot(p.x - this.mesa.x, p.z - this.mesa.z) < SD.mesa.r * this.isl.S + 3 + r) return true;
    const Gd = this.Lp(SD.guard.x, SD.guard.z); if (Math.hypot(p.x - Gd.x, p.z - Gd.z) < 18 + r) return true; const Hh = this.Lp(SD.heart.x, SD.heart.z); if (Math.hypot(p.x - Hh.x, p.z - Hh.z) < 6 + r) return true;
    return Math.hypot(p.x - this.isl.cx, p.z - (this.isl.cz + 38 * this.isl.S)) < 12 + r; }
  // columns caught baking while they lean over, and how many lean right now (the feat reads caughtAt)
  leaning() { return this.cols.filter((c) => c.moving).length; }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) return;
    const S = G.state.slip, pl = G.player, p = pl.pos;
    for (const c of this.cols) {
      if (c.state === 'rise') { c.riseT += dt; c.k = Math.min(1, c.riseT / RISE_T); if (Math.random() < dt * 20) spawn(v3.copy(c.bed).setY(c.bed.y + 0.3), { x: (Math.random() - 0.5) * 3, y: 2, z: (Math.random() - 0.5) * 3 }, { color: 0x8a7a68, life: 0.5, size: 0.5 });
        // a rising column lifts you if you stand on its bed
        if (Math.hypot(p.x - c.bed.x, p.z - c.bed.z) < c.r + 0.2 && p.y < c.bed.y + c.H * c.k + 0.02 && p.y > c.bed.y - 1) { p.y = c.bed.y + c.H * c.k + 0.02; pl.vel.y = Math.max(pl.vel.y, 0); }
        if (c.k >= 1) c.state = 'up'; this.place(c); continue; }
      if (c.state !== 'up') continue;
      // lean toward the target, stopping on contact while it leans further over
      const was = c.lean; c.moving = false;
      if (Math.abs(c.target - c.lean) > 1e-3) { const stepA = Math.sign(c.target - c.lean) * Math.min(Math.abs(c.target - c.lean), LEAN_V * dt), nl = c.lean + stepA;
        if (stepA > 0 && this.contact(c, nl)) { c.target = c.lean; c.rest = true; sfx('thud'); G.shake?.(0.15); burst(this.at(c, 0, c.H, c.lean, new THREE.Vector3()), { n: 18, color: 0x8a8070, speed: 3, life: 0.6, size: 0.5 }); }
        else { c.lean = nl; c.moving = true; } }
      if (c.lean !== was) this.place(c);
      // soft clay gives under you
      if (c.soft && this.riding(c)) { c.press += dt; c.body.position.y = Math.sin(this.t * 40) * 0.04; if (Math.random() < dt * 14) spawn(v3.copy(p).setY(p.y + 0.1), { x: (Math.random() - 0.5) * 2, y: 1, z: (Math.random() - 0.5) * 2 }, { color: 0x8a8070, life: 0.4, size: 0.4 });
        G.hintOnce('slip-give', 'It is giving under you!', 3); if (c.press > SLUMP_T) this.slump(c); }
      else { c.press = Math.max(0, c.press - dt * 2); c.body.position.y = 0; }
    }
    for (const w of this.ott || []) if (w.spin > 0) { w.spin -= dt; w.wheel.rotation.y += dt * 18; w.jug.rotation.y += dt * 18; }
    if (this.ott && !S.ott && this.ott.every((w) => w.st === 'fired')) { S.ott = 1; sfx('chime'); G.save(); }
    // words when you first come near each puzzle
    const near = (q, r, dy = 8) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.cols.some((c) => c.state === 'up' && near(c.bed, 9))) G.hintOnce('slip-col', 'A column of soft clay. A gust leans it away from you, a step at a time, until it rests on something. Leaned far enough, you could walk up it.', 12);
    if (!S.lamps[0] && near(this.colE.bed, 10)) G.hintOnce('slip-mesa', 'The kiln is up on the mesa, and nothing climbs its cliff. This column could lean onto the rim.', 10);
    if (!S.lamps[1] && near(this.colN.bed, 10)) G.hintOnce('slip-north', 'An empty clay bed at the edge. Terra raises a column on a bed.', 9);
    if (!S.lamps[2] && near(this.colW.bed, 10)) G.hintOnce('slip-west', 'Baked hard, and leaning the wrong way. Soften it, stand it up, and lean it toward the stack.', 10);
    if (near(this.colX.bed, 9)) G.hintOnce('slip-blossom', 'A blossom hangs in the air beside this column. Lean it just far enough.', 9);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
