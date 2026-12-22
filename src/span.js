// Spanfell: the twenty-fifth world, a high moor of crags where the old ropeways still run (SPAN in world.js, design units in SP).
// Its rule is the line:
//   - a line runs between two towers (or a tower and a post). Jump into one and your hands catch a pulley on it (`GRAB_R`);
//     you run along it under your own weight (`GL` times its slope, less `DRAG`), so a line carries you downhill. A sagging
//     line has a dip, and you come to rest in it. A lets go with a little lift, B drops.
//   - at a tower's end the stop sets you down on its deck. An open end (`o.throwB`) has no stop: arrive fast enough (`need`)
//     and it throws you on, on a fixed arc to `to` (`pl.cannonT`); too slow and you are set down at the post.
//   - Terra on a tower's socket raises it a step (`RAISE`), and you with it if you stand on its deck; past its top step it
//     sinks back down. So Terra turns a line round, or steepens it.
//   - Ember shrinks a hemp line a step tighter (less sag), Tide lets it sag a step lower. A slack hemp line drags as well.
//   - a gust pushes you along a slow line (or a parcel), the way you face.
// East: the line from the tower by the landing up to the mesa: raise the tower three steps (you on it) and it runs down to the mesa.
// North: a long hemp line out to a pylon rock; a sea stack lies under it. Let it sag twice and its dip comes to rest over the
//   stack. The stack's own tower (raise it) runs a line home. The pylon (the blossom) has one too.
// West: the hill's hemp line runs down to an open end at the cliff: tighten it, raise the hill tower, and it throws you to the islet.
// Feat: thrown off the hill line at `FEAT_V` or more (its tower raised all the way, the line taut).
// The Hornback's field (guardians.js): four towers round its crag, a line from each up to it (`kingTowers`, `kingLines`).
// Posy's parcels (folk.js): three lines from her post house to three cottages; send a parcel down each with a gust.
// State key `span` ({ lamps, posy }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, SP, SPAN } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const GL = 40, AIR = 0.005, LIN = 0.05, CLIMB = 0.5, PARCEL_V = 6, HANDS = 1.85, GRAB_R = 1.5, REGRAB_T = 0.6, RAISE = 6, RAISE_V = 5, SINK_V = 12, GUST_V = 11.5, REL_UP = 4.5, FEAT_V = 37, TOW_R = 1.8, END_UP = 3.4, SAG_V = 4, SEGS = 28;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), v5 = new THREE.Vector3(), UP = new THREE.Vector3(0, 1, 0);

export class Span {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.span = st.span || {}; const S = st.span; S.lamps = S.lamps || [0, 0, 0]; S.posy = S.posy || [0, 0, 0];
    this.t = 0; this.lamps = []; this.towers = []; this.lines = []; this.cargo = []; this.cur = null; this.kingTowers = []; this.kingLines = []; this.feat = false; this.rides = 0;
    const isl = this.isl = ISLANDS.find((i) => i.id === 'span'), Sc = isl.S, NI = ISLANDS.find((i) => i.id === 'spanN'), PI = ISLANDS.find((i) => i.id === 'spanP'), WI = ISLANDS.find((i) => i.id === 'spanW');
    const lv = this.lv = (o) => { o.userData.level = 'span'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.stoneM = L(0x8a8478); this.darkM = L(0x4a4640); this.woodM = L(0x7a5e40); this.ironM = L(0x4a4e56); this.hempM = L(0xb09a6a); this.steelM = L(0x5a5e66); this.heathM = L(0x8a5a7a); this.turfM = L(0x6a8050); this.roofM = L(0x5a4a44);
    this.runeM = new THREE.MeshBasicMaterial({ color: 0xb6e36a, transparent: true, opacity: 0.55, depthWrite: false });
    const W = this.W = (dx, dz, yRef = SPAN.y + 30) => { const p = new THREE.Vector3(SPAN.x + dx, 0, SPAN.z + dz); p.y = groundAt(p.x, p.z, yRef); return p; };
    const Lp = this.Lp = (lx, lz) => W(lx * Sc, lz * Sc);
    const edge = (from, dx, dz) => { let last = from.clone(); for (let k = 1; k < 400; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5, y = groundAt(x, z, last.y + 3); if (y === -Infinity || y < last.y - 6) break; last = new THREE.Vector3(x, y, z); } return last; }; // walks over the ground to the island's edge
    const on = (I, dx, dz) => { const p = new THREE.Vector3(I.cx + dx, 0, I.cz + dz); p.y = groundAt(p.x, p.z, I.cy + 8); return p; };
    const y0 = this.y0 = SPAN.y + SP.base;
    this.wheelGeo = new THREE.TorusGeometry(0.34, 0.09, 6, 12);

    // ----- east: the tower by the landing and the mesa (posts all round its cliff); the line between -----
    { const M = SP.mesa, c = this.mesa = Lp(M.x, M.z), R = M.r * Sc, top = y0 + M.h; this.mesaTop = top; c.y = top;
      const n = Math.ceil((R + 0.75) * 6.283 / 1.2); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.cos(a) * (R + 0.75), z: c.z + Math.sin(a) * (R + 0.75), r: 0.8, top: top - 0.5, cam: false }); }
      this.tE0 = this.tower('E0', Lp(4, 6), { raise: true });
      this.tE1 = this.tower('E1', Lp(22.5, -1.5).setY(top));
      this.lineE = this.line('E', this.tE0, this.tE1, { sag: 0.5 }); }

    // ----- north: the edge tower, the long hemp line out to the pylon rock, the sea stack under it; lines home from both -----
    { const e = this.eN = edge(W(0, 0), 0, -1), back = (dx, k) => W(e.x - SPAN.x + dx, e.z - SPAN.z + k);
      this.tN = this.tower('N', back(0, 5)); this.tRN = this.tower('RN', back(9, 5)); this.tRP = this.tower('RP', back(-9, 5));
      this.tP = this.tower('P', on(PI, 1.8, 1)); this.tPR = this.tower('PR', on(PI, -2.2, -0.6), { raise: true });
      this.tS = this.tower('S', on(NI, 4, -1), { raise: true });
      this.lineN = this.line('N', this.tN, this.tP, { sag: 1, hemp: true, step: 3, min: 1, max: 7 });
      this.lineS = this.line('S', this.tS, this.tRN, { sag: 0.5 }); this.lineP = this.line('PR', this.tPR, this.tRP, { sag: 0.5 });
      { const at = on(PI, 0.2, -3).setY(PI.cy + 1.1), Q = G.quests; Q.blossoms['span-pylon'] = new Blossom('span-pylon', 'span', at, s); Q.blossoms['span-pylon'].show(true); Q.all = Object.values(Q.blossoms); this.blossomAt = at; } }

    // ----- west: the hill tower and its hemp line down to the open end at the cliff; the islet, its tower home -----
    { const H = SP.hill, top = Lp(H.x, H.z), e = this.eW = edge(top, -1, 0);
      this.tW = this.tower('W', top, { raise: true });
      this.tW1 = this.tower('W1', W(e.x - SPAN.x + 3, e.z - SPAN.z));
      const to = on(WI, 1.5, 0).setY(WI.cy + 0.25); this.throwTo = to;
      this.lineW = this.line('W', this.tW, this.tW1, { sag: 4, hemp: true, step: 2, min: 0, max: 8, throwB: { to, need: 27 } });
      this.tWR = this.tower('WR', on(WI, 3.5, 4), { raise: true }); this.tWE = this.tower('WE', W(e.x - SPAN.x + 3, e.z - SPAN.z + 7));
      this.lineWR = this.line('WR', this.tWR, this.tWE, { sag: 0.5 }); }

    // ----- the Hornback's field: its crag (posts all round), four towers, a line from each up to a post on the crag -----
    { const Cg = SP.crag, c = this.crag = Lp(Cg.x, Cg.z), R = Cg.r * Sc, top = y0 + Cg.h; c.y = top; this.cragTop = top;
      const n = Math.ceil((R + 0.75) * 6.283 / 1.2); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: c.x + Math.cos(a) * (R + 0.75), z: c.z + Math.sin(a) * (R + 0.75), r: 0.8, top: top - 0.5, cam: false }); }
      for (let k = 0; k < 4; k++) { const a = Math.PI / 4 + k * Math.PI / 2, ux = Math.cos(a), uz = Math.sin(a);
        const t = this.tower('K' + k, W(c.x - SPAN.x + ux * 24, c.z - SPAN.z + uz * 24), { raise: true, max: 3 }), post = this.tower('KC' + k, new THREE.Vector3(c.x + ux * 3, top, c.z + uz * 3), { post: true });
        this.kingTowers.push(t); this.kingLines.push(this.line('K' + k, t, post, { sag: 0.5, crag: true })); } }

    // ----- beacons: a cairn with a fire bowl on top -----
    const beacon = (i, p) => { const g = lv(new THREE.Group()); g.position.copy(p);
      for (let k = 0; k < 3; k++) { const m = new THREE.Mesh(new THREE.CylinderGeometry(1.1 - k * 0.25, 1.25 - k * 0.25, 1.1, 7), this.stoneM); m.position.y = 0.55 + k * 1.05; m.rotation.y = k * 0.7; m.castShadow = true; g.add(m); }
      colliders.push({ x: p.x, z: p.z, r: 1.0, top: p.y + 3.2 });
      const b = new Brazier('span' + i, p.clone().setY(p.y + 3.2), s); b.obj.userData.level = 'span'; this.lamps[i] = { i, pos: p.clone().setY(p.y + 3.2), lamp: b }; };
    beacon(0, Lp(31, -5).setY(this.mesaTop)); beacon(1, on(NI, -5, 2.5)); beacon(2, on(WI, -3, -2.5));

    // ----- Posy's post house and three cottages, a line to each; a parcel waits at the post house end of each -----
    { const pc = this.postAt = Lp(SP.post.x, SP.post.z); this.house(pc, 3.6, 2.8, 0xa8907a, true);
      const cots = [[-22, -4], [-4, 20], [16, 14]], kinds = [{ sag: 0.3, endUp: 10 }, { sag: 4, hemp: true, step: 2, min: 0, max: 8, endUp: 6.5 }, { sag: 2.5, hemp: true, step: 2.5, min: 0, max: 8, endUp: 10 }];
      this.posy = cots.map(([dx, dz], i) => { const cp = W(pc.x - SPAN.x + dx, pc.z - SPAN.z + dz), u = new THREE.Vector3(cp.x - pc.x, 0, cp.z - pc.z).normalize();
        this.house(cp.clone().addScaledVector(u, 3.2), 2.6, 2.2, [0xc8b090, 0xb8a888, 0xc0a080][i], false, Math.atan2(-u.x, -u.z));
        const m0 = this.tower('PM' + i, pc.clone().addScaledVector(u, 3.4), { mast: true, raise: true, max: 1, step: 4, endUp: 8 }), m1 = this.tower('PC' + i, cp, { mast: true, endUp: kinds[i].endUp });
        const l = this.line('PL' + i, m0, m1, { ...kinds[i], parcel: true }); const box = lv(new THREE.Mesh(new THREE.BoxGeometry(0.8, 0.6, 0.8), this.woodM)); box.castShadow = true;
        const c = { l, u: 0, v: 0, mesh: box, i, done: !!S.posy[i] }; this.cargo.push(c); return c; }); }

    // ----- the moor: heather, boulders, old winding wheels -----
    { const R = mulberry(4493);
      for (let k = 0; k < 90; k++) { const a = R() * 6.283, d = (6 + R() * 36) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = groundAt(p.x, p.z, SPAN.y + 30); if (p.y === -Infinity || this.clear(p, 2)) continue;
        if (k % 6 === 0) { const m = lv(new THREE.Mesh(new THREE.DodecahedronGeometry(0.8 + R() * 1.2, 0), this.stoneM)); m.position.copy(p).setY(p.y + 0.3); m.rotation.set(R() * 3, R() * 3, R() * 3); m.scale.y = 0.6; m.castShadow = true; colliders.push({ x: p.x, z: p.z, r: 0.9, top: p.y + 0.9 }); }
        else { const g = lv(new THREE.Group()); g.position.copy(p); const n = 4 + Math.floor(R() * 3);
          for (let j = 0; j < n; j++) { const f = new THREE.Mesh(new THREE.ConeGeometry(0.32, 0.7 + R() * 0.5, 4), j % 3 ? this.heathM : this.turfM); const b = j / n * 6.283; f.position.set(Math.cos(b) * 0.4, 0.3, Math.sin(b) * 0.4); g.add(f); } } }
      for (const [dx, dz] of [[-30, 50], [52, 30]]) { const p = W(dx, dz); if (p.y === -Infinity) continue; const w = lv(new THREE.Mesh(new THREE.TorusGeometry(1.6, 0.22, 6, 14), this.ironM)); w.position.copy(p).setY(p.y + 1.6); w.rotation.y = R() * 3;
        for (const sd of [-1, 1]) { const st2 = lv(new THREE.Mesh(new THREE.BoxGeometry(0.3, 2, 0.3), this.woodM)); st2.position.copy(p).add(new THREE.Vector3(sd * 0.5, 1, 0)); } } }

    // ----- the heart, foes -----
    { const hp = Lp(SP.heart.x, SP.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0xd8c08a); }
    const foes = [[-4, 10, 0], [14, -18, 1], [-30, 16, 0], [24, 28, 1], [6, -32, 0], [34, 12, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('span', x, z, 3), s, 'span') : new Gloomling(P('span', x, z), s, 'span'); g.obj.userData.level = 'span'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
    this.pulley = lv(new THREE.Group()); { const w = new THREE.Mesh(this.wheelGeo, this.ironM); w.rotation.y = Math.PI / 2; this.pulley.add(w); const bar = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.06, 1.2, 5), this.ironM); bar.position.y = -0.7; this.pulley.add(bar); const h = new THREE.Mesh(new THREE.CylinderGeometry(0.07, 0.07, 1.0, 5), this.woodM); h.rotation.z = Math.PI / 2; h.position.y = -1.3; this.pulley.add(h); } this.pulley.visible = false;
    for (const l of this.lines) this.shape(l, true);
    for (const c of this.cargo) this.placeCargo(c);
  }

  // ----- building -----
  // a tower on a stone socket: a deck you stand on, an A-frame over it with the pulley the line runs from. `raise`: Terra lifts it.
  // `post`: a short post with no deck (an end on a crag). `mast`: a slim pole (Posy's lines).
  tower(key, base, o = {}) { const G = this.G, g = this.lv(new THREE.Group()), t = { key, base: base.clone(), k: 0, max: o.max ?? 3, step: o.step ?? RAISE, raise: !!o.raise, mast: !!o.mast, post: !!o.post, endUp: o.endUp ?? END_UP, h0: o.mast || o.post ? 0 : 0.5, g, lines: [] };
    t.y = t.want = base.y + t.h0;
    if (!t.mast && !t.post) { t.col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(1.25, 1.45, 1, 8), this.stoneM)); t.col.castShadow = t.col.receiveShadow = true;
      const deck = new THREE.Mesh(new THREE.CylinderGeometry(TOW_R, TOW_R * 0.92, 0.4, 12), this.woodM); deck.position.y = -0.2; deck.castShadow = deck.receiveShadow = true; g.add(deck);
      t.frame = new THREE.Group(); g.add(t.frame); for (const sd of [-1, 1]) { const p = new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.13, t.endUp + 0.6, 5), this.woodM); p.position.set(sd * 1.35, (t.endUp + 0.6) / 2, 0); p.castShadow = true; t.frame.add(p); }
      const bar = new THREE.Mesh(new THREE.BoxGeometry(2.9, 0.18, 0.18), this.woodM); bar.position.y = t.endUp + 0.55; t.frame.add(bar);
      t.pf = { x: base.x, z: base.z, r: TOW_R, top: t.y, bottom: t.y - 0.42, solid: true, span: t }; G.platforms.push(t.pf);
      t.cc = { x: base.x, z: base.z, r: 1.3, top: t.y - 0.5, bottom: base.y - 1.5 }; colliders.push(t.cc);
      if (t.raise) { const ring = new THREE.Mesh(new THREE.RingGeometry(1.6, 2.0, 16), this.runeM); ring.rotation.x = -Math.PI / 2; ring.position.copy(base).setY(base.y + 0.06); this.lv(ring); t.rune = ring; } }
    else { const H = t.endUp + 0.3, p = new THREE.Mesh(new THREE.CylinderGeometry(t.mast ? 0.12 : 0.22, t.mast ? 0.16 : 0.3, H, 6), t.post ? this.darkM : this.woodM); p.position.y = H / 2; p.castShadow = true; g.add(p); t.pc = { x: base.x, z: base.z, r: t.mast ? 0.25 : 0.35, top: base.y + H, bottom: base.y - 1.5, H }; colliders.push(t.pc);
      if (t.raise) { t.col = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.6, 1, 6), this.stoneM)); const ring = new THREE.Mesh(new THREE.RingGeometry(0.7, 1.0, 12), this.runeM); ring.rotation.x = -Math.PI / 2; ring.position.copy(base).setY(base.y + 0.06); this.lv(ring); t.rune = ring; } }
    this.towers.push(t); this.placeTower(t); return t; }
  placeTower(t) { t.g.position.set(t.base.x, t.y, t.base.z); if (t.col) { const h = Math.max(0.2, t.y - t.base.y + 0.6); t.col.scale.y = h; t.col.position.set(t.base.x, t.base.y - 0.6 + h / 2, t.base.z); }
    if (t.pf) { t.pf.top = t.y; t.pf.bottom = t.y - 0.42; t.cc.top = t.y - 0.5; } if (t.pc) t.pc.top = t.y + t.pc.H; }
  end(t, out = new THREE.Vector3()) { return out.set(t.base.x, t.y + t.endUp, t.base.z); }
  house(p, w, h, col, big, yaw = 0) { const g = this.lv(new THREE.Group()); g.position.copy(p); g.rotation.y = yaw; const m = new THREE.Mesh(new THREE.BoxGeometry(w, h, w * 0.85), patchLit(new THREE.MeshLambertMaterial({ color: col, flatShading: true }))); m.position.y = h / 2; m.castShadow = m.receiveShadow = true; g.add(m);
    const r = new THREE.Mesh(new THREE.ConeGeometry(w * 0.85, h * 0.7, 4), this.roofM); r.position.y = h + h * 0.35; r.rotation.y = Math.PI / 4; r.castShadow = true; g.add(r);
    const d = new THREE.Mesh(new THREE.PlaneGeometry(0.8, 1.3), new THREE.MeshBasicMaterial({ color: 0x2a1e16 })); d.position.set(0, 0.65, w * 0.43); g.add(d);
    if (big) { const sign = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.6, 0.1), this.woodM); sign.position.set(0, h + 0.1, w * 0.45); g.add(sign); }
    colliders.push({ x: p.x, z: p.z, r: w * 0.55, top: p.y + h }); }

  // a line from tower a to tower b. `sag`: how far its middle hangs below the straight chord; `hemp`: fire and water change it.
  line(key, a, b, o = {}) { const l = { key, a, b, sag: o.sag ?? 0.5, s: o.sag ?? 0.5, hemp: !!o.hemp, step: o.step ?? 2, min: o.min ?? 0, max: o.max ?? 10, throwB: o.throwB || null, parcel: !!o.parcel, crag: !!o.crag, A: new THREE.Vector3(), B: new THREE.Vector3(), cool: 0, dirty: true };
    l.sag0 = l.sag; const n = (SEGS + 1) * 5, pos = new Float32Array(n * 3), idx = [];
    for (let i = 0; i < SEGS; i++) for (let j = 0; j < 5; j++) { const a0 = i * 5 + j, a1 = i * 5 + (j + 1) % 5, b0 = a0 + 5, b1 = a1 + 5; idx.push(a0, b0, a1, a1, b0, b1); }
    const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(pos, 3)); geo.setIndex(idx);
    l.mesh = this.lv(new THREE.Mesh(geo, l.hemp ? this.hempM : this.steelM)); l.mesh.frustumCulled = false; l.mesh.castShadow = true; l.r = l.hemp ? 0.11 : 0.07;
    a.lines.push(l); b.lines.push(l); if (a.frame && !a.frame.userData.aimed) { a.frame.userData.aimed = 1; a.frame.rotation.y = Math.atan2(b.base.x - a.base.x, b.base.z - a.base.z); } if (b.frame && !b.frame.userData.aimed) { b.frame.userData.aimed = 1; b.frame.rotation.y = Math.atan2(a.base.x - b.base.x, a.base.z - b.base.z); }
    this.lines.push(l); return l; }
  // the curve: the chord from A to B, hanging 4 s u (1 - u) below it
  at(l, u, out = v3) { return out.set(l.A.x + (l.B.x - l.A.x) * u, l.A.y + (l.B.y - l.A.y) * u - 4 * l.s * u * (1 - u), l.A.z + (l.B.z - l.A.z) * u); }
  dir(l, u, out = v4) { return out.set(l.B.x - l.A.x, l.B.y - l.A.y - 4 * l.s * (1 - 2 * u), l.B.z - l.A.z); } // d(at)/du
  shape(l, force) { const A0 = this.end(l.a, v5), moved = force || l.A.distanceToSquared(A0) > 1e-6 || l.B.distanceToSquared(this.end(l.b, new THREE.Vector3())) > 1e-6 || Math.abs(l.s - l.sag) > 1e-4;
    if (!moved && !l.dirty) return; l.dirty = false; this.end(l.a, l.A); this.end(l.b, l.B);
    const pos = l.mesh.geometry.attributes.position.array, T = new THREE.Vector3(), N = new THREE.Vector3(), Bn = new THREE.Vector3(), q = new THREE.Vector3();
    for (let i = 0; i <= SEGS; i++) { const u = i / SEGS; this.at(l, u, q); this.dir(l, u, T).normalize(); N.crossVectors(T, UP); if (N.lengthSq() < 1e-6) N.set(1, 0, 0); N.normalize(); Bn.crossVectors(N, T);
      for (let j = 0; j < 5; j++) { const a = j / 5 * 6.283, c = Math.cos(a) * l.r, sn = Math.sin(a) * l.r, k = (i * 5 + j) * 3; pos[k] = q.x + N.x * c + Bn.x * sn; pos[k + 1] = q.y + N.y * c + Bn.y * sn; pos[k + 2] = q.z + N.z * c + Bn.z * sn; } }
    l.mesh.geometry.attributes.position.needsUpdate = true; l.mesh.geometry.computeVertexNormals(); l.mesh.geometry.computeBoundingSphere(); }
  // the nearest point of a line to q: its parameter and distance
  nearest(l, q) { let bu = 0, bd = 1e9; for (let i = 0; i <= 24; i++) { const u = i / 24, d = this.at(l, u, v5).distanceToSquared(q); if (d < bd) { bd = d; bu = u; } }
    let lo = Math.max(0, bu - 1 / 24), hi = Math.min(1, bu + 1 / 24); for (let k = 0; k < 12; k++) { const m1 = lo + (hi - lo) / 3, m2 = hi - (hi - lo) / 3; if (this.at(l, m1, v5).distanceToSquared(q) < this.at(l, m2, v4).distanceToSquared(q)) hi = m2; else lo = m1; }
    const u = (lo + hi) / 2; return { u, d: this.at(l, u, v5).distanceTo(q) }; }
  // the lowest point between the ends, if the line has one (where a rider comes to rest)
  dip(l) { const D = l.A.y - l.B.y; if (l.s < 1e-3) return null; const u = 0.5 + D / (8 * l.s); return u > 0.02 && u < 0.98 ? u : null; }

  // ----- riding: shared by you and Posy's parcels -----
  air(l) { return AIR * (l.hemp ? 1.6 + l.s * 0.6 : 1); } // air drag; a slack hemp line drags more
  run(r, dt) { const l = r.l, d = this.dir(l, r.u, v4), len = d.length() || 1, sl = d.y / len, v = r.v;
    r.v += (-GL * sl - this.air(l) * v * Math.abs(v) - LIN * v - (v * sl > 0 ? CLIMB * v : 0)) * dt; // climbing costs more, so a rider settles in a dip
    if (Math.abs(r.v) < 0.8 && Math.abs(sl) < 0.02) r.v *= Math.exp(-3 * dt);
    r.u += r.v * dt / len; if (r.u <= 0) { r.u = 0; return 'a'; } if (r.u >= 1) { r.u = 1; return 'b'; } return null; }
  grab(l, u) { const G = this.G, pl = G.player, d = this.dir(l, u, v4).normalize(); this.cur = { l, u, v: pl.vel.x * d.x + pl.vel.z * d.z }; /* the jump's rise does not count */ G.hang = this; this.last = pl.pos.clone(); this.left = null;
    pl.gliding = false; pl.grounded = false; pl.standingOn = null; pl.longJ = false; pl.pound = 0; this.rides++; this.chainT = 0; sfx('dodge'); rumble(0.25, 0.2, 60); this.pulley.visible = true;
    burst(this.at(l, u).clone(), { n: 10, color: 0xe0d0a0, speed: 3, life: 0.4, size: 0.35 }); G.hintOnce('span-grab', 'You hang from a pulley and run downhill along the line. A lets go, B drops.', 10); }
  letGo(boost) { const G = this.G, pl = G.player, r = this.cur; if (!r) return; this.cur = null; if (G.hang === this) G.hang = null; r.l.cool = REGRAB_T; this.pulley.visible = false; this.left = { l: r.l, t: G.time };
    const d = this.dir(r.l, r.u, v4).normalize(); pl.vel.copy(d).multiplyScalar(r.v); if (boost) { pl.vel.y = Math.max(pl.vel.y, -3) + REL_UP; sfx('jump'); }
    pl.flingV = Math.hypot(pl.vel.x, pl.vel.z); pl.model.rotation.set(0, 0, 0);
    Object.assign(pl, { grounded: false, standingOn: null, launched: true, jumpsUsed: 0, doubled: false, airDodges: 0, airDodged: false, gustJumped: false, airT: 0.2, coyote: 0, jumpBuf: 0, longJ: false }); }
  setDown(q) { const G = this.G, pl = G.player, r = this.cur; this.cur = null; if (G.hang === this) G.hang = null; if (r) r.l.cool = REGRAB_T; this.pulley.visible = false; this.left = r ? { l: r.l, t: G.time } : null;
    pl.pos.copy(q); pl.vel.set(0, 0, 0); pl.model.rotation.set(0, 0, 0); Object.assign(pl, { grounded: false, launched: false, airT: 0, jumpsUsed: 0, airDodges: 0, gustJumped: false, longJ: false }); }
  // an open end: fast enough and it throws you on a fixed arc to `to`
  throwOn(l, v) { const G = this.G, pl = G.player, th = l.throwB, to = th.to, gk = G.gravK || 1; this.cur = null; G.hang = null; l.cool = REGRAB_T; this.pulley.visible = false; this.left = { l, t: G.time, thrown: true };
    const p = pl.pos, dx = to.x - p.x, dz = to.z - p.z, dist = Math.hypot(dx, dz), T = Math.min(2.6, Math.max(1.2, dist / 30));
    let lo = 0, hi = 80; for (let k = 0; k < 30; k++) { const vy = (lo + hi) / 2, t1 = vy / (31 * gk), h = p.y + vy * vy / (62 * gk) - to.y, t = t1 + (h > 0 ? Math.sqrt(2 * h / (44 * gk)) : 0); if (t < T) lo = vy; else hi = vy; }
    pl.vel.set(dx / T, (lo + hi) / 2, dz / T); pl.cannonT = T + 0.4; pl.yaw = Math.atan2(dx, dz); pl.model.rotation.set(0, 0, 0);
    Object.assign(pl, { grounded: false, standingOn: null, launched: true, gliding: false, jumpsUsed: 0, airDodges: 0, gustJumped: false, airT: 0.2, longJ: false });
    if (v >= FEAT_V) this.feat = true;
    sfx('jump'); sfx('dodge'); rumble(0.7, 0.5, 200); G.shake(0.3); burst(p.clone().setY(p.y + 1.6), { n: 30, color: 0xe0d0a0, speed: 6, life: 0.6, size: 0.45 });
    G.hintOnce('span-thrown', 'No stop at this end: fast enough, and the line throws you on.', 8); }
  // the frame you ride: stands in for the player's own update
  swing(dt, input, cam) {
    const G = this.G, pl = G.player, r = this.cur;
    if (!r || !this.here() || (this.last && pl.pos.distanceTo(this.last) > 4)) { this.cur = null; G.hang = null; this.pulley.visible = false; if (r) { r.l.cool = REGRAB_T; pl.model.rotation.set(0, 0, 0); } pl.update(dt, input, cam.yaw, G); return; } // moved away (a respawn, a teleport)
    if (input.pressed.jump) { this.letGo(true); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    if (input.pressed.dodge) { this.letGo(false); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    const l = r.l, hit = this.run(r, dt), away = hit && (hit === 'a' ? this.dir(l, 0, v5).y < 0 : this.dir(l, 1, v5).y > 0); // the line runs downhill away from this end
    if (hit && away && Math.abs(r.v) < 3) r.v = 0;
    else if (hit) { const t = hit === 'a' ? l.a : l.b, v = Math.abs(r.v), q = this.end(t, new THREE.Vector3()), o = this.end(hit === 'a' ? l.b : l.a, new THREE.Vector3()), od = Math.hypot(o.x - q.x, o.z - q.z) || 1, back = t.pf ? 0.9 : 1.6; q.x += (o.x - q.x) / od * back; q.z += (o.z - q.z) / od * back;
      if (hit === 'b' && l.throwB && v >= l.throwB.need) { pl.pos.set(q.x, q.y - HANDS, q.z); this.throwOn(l, v); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
      if (l.crag && hit === 'b' && G.guardians?.by.span?.rammed?.(v, l)) { /* it knocked the Hornback off its crag */ }
      if (hit === 'b' && l.throwB && v > 2) G.hintOnce('span-short', 'Not fast enough to throw you across. A steeper, tauter line would be.', 9);
      const { gy } = pl.floorAt(q.x, q.z, q.y, G); if (gy > q.y - HANDS - 3.5) { this.setDown(v5.set(q.x, gy, q.z)); if (v > 6) { sfx('clang'); rumble(0.4, 0.3, 100); } pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
      r.v = 0; G.hintOnce('span-dead-end', 'The end of the line, and nothing under it. B lets go.', 8); }
    const q = this.at(l, r.u, new THREE.Vector3()), feet = v5.set(q.x, q.y - HANDS, q.z);
    const byEnd = [l.a, l.b].some((t) => Math.hypot(feet.x - t.base.x, feet.z - t.base.z) < TOW_R + 0.5), { gy } = byEnd ? { gy: -Infinity } : pl.floorAt(feet.x, feet.z, feet.y + 0.3, G); if (gy > feet.y - 0.05) { this.setDown(feet.setY(gy)); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; } // the line carries your feet onto ground: you step off
    pl.pos.copy(feet); const d = this.dir(l, r.u, v4).normalize(); pl.vel.copy(d).multiplyScalar(r.v); this.last = pl.pos.clone();
    if (Math.abs(r.v) > 0.5) { const s = Math.sign(r.v); let dd = Math.atan2(d.x * s, d.z * s) - pl.yaw; dd = Math.atan2(Math.sin(dd), Math.cos(dd)); pl.yaw += dd * Math.min(1, dt * 8); }
    if (Math.abs(r.v) < 0.3 && this.dip(l) !== null) { r.restT = (r.restT || 0) + dt; if (r.restT > 1) G.hintOnce('span-rest', 'At rest in the dip. B drops you; A lets go with a hop.', 8); } else r.restT = 0;
    pl.hangPose(dt, G, Math.max(-0.5, Math.min(0.5, -r.v * 0.02)), 0); this.pulley.position.copy(q); this.pulley.rotation.y = Math.atan2(d.x, d.z) + Math.PI / 2; this.pulley.children[0].rotation.x += r.v * dt * 3;
    if (Math.abs(r.v) > 8 && Math.random() < dt * 20) spawn(q, { x: 0, y: 0.5, z: 0 }, { color: 0xffe0a0, life: 0.3, size: 0.2 });
  }

  // ----- hooks -----
  here() { return this.G.level === 'span'; }
  tighten(l) { const G = this.G; if (l.sag - l.step < l.min - 1e-3) { G.hintOnce('span-taut', 'Taut as it will go.', 5); sfx('clang'); return; } l.sag = Math.max(l.min, l.sag - l.step); sfx('brazier'); burst(this.at(l, 0.5).clone(), { n: 24, color: 0xff8a3a, speed: 4, life: 0.6, size: 0.4 });
    G.hintOnce('span-burn', 'Fire shrinks a hemp line tighter. Water lets it sag.', 7); }
  slacken(l) { const G = this.G; if (l.sag + l.step > l.max + 1e-3) { G.hintOnce('span-slack', 'It will sag no lower.', 5); return; } l.sag += l.step; sfx('splash'); burst(this.at(l, 0.5).clone(), { n: 24, color: 0x9ad8ff, speed: 4, life: 0.6, size: 0.4 });
    G.hintOnce('span-wet', 'Water lets a hemp line sag; its dip hangs lower.', 7); }
  raise(t) { const G = this.G; if (t.k < t.max) { t.k++; t.want = t.base.y + t.h0 + t.step * t.k; sfx('terra'); G.hintOnce('span-raise', 'Terra raises the tower a step, and whatever stands on it.', 7); }
    else { t.k = 0; t.want = t.base.y + t.h0; sfx('thud'); G.hintOnce('span-sink', 'Past its top step a tower sinks back down.', 7); }
    burst(t.base.clone().setY(t.base.y + 0.4), { n: 24, color: 0xb6e36a, speed: 4, life: 0.6, size: 0.45, flat: true }); }
  sink(list) { for (const t of list) if (t.k > 0) { t.k = 0; t.want = t.base.y + t.h0; } }
  hemps(pos, r) { if (pos.y < groundAt(pos.x, pos.z, pos.y + 2) + 1.4) return null; /* a line lying on the ground is out of reach of spells there */ const me = this.G.player.pos; if (Math.hypot(pos.x - me.x, pos.y - me.y - 1.5, pos.z - me.z) < 2) return null; /* nor does a spell catch a line as it leaves your hand */ let best = null, bd = 1e9; const mine = this.cur?.l, A = this.G.spells.lastAim; for (const l of this.lines) { if (!l.hemp || l === mine || (A && this.nearest(l, A).d > 1.5)) continue; /* aimed at something else: it passes */ const { d } = this.nearest(l, pos); if (d < 0.6 + r && d < bd) { bd = d; best = l; } } return best; }
  fireAt(pos, r) { if (!this.here()) return false; const S = this.G.state.span;
    for (const l of this.lamps) if (!S.lamps[l.i] && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    const l = this.hemps(pos, r); if (l) { this.tighten(l); return true; } return false; }
  waterAt(pos, r) { if (!this.here()) return false; const l = this.hemps(pos, r + 0.3); if (l) { this.slacken(l); return true; } return false; }
  terraAt(t) { if (!this.here()) return false; const p = this.G.player.pos;
    for (const tw of this.towers) if (tw.raise && tw.pf && Math.hypot(p.x - tw.base.x, p.z - tw.base.z) < TOW_R + 0.3 && Math.abs(p.y - tw.y) < 1.2) { this.raise(tw); return true; } // the deck you stand on
    for (const tw of this.towers) if (tw.raise && Math.hypot(t.x - tw.base.x, t.z - tw.base.z) < 2.6 && Math.abs(t.y - tw.y) < 4) { this.raise(tw); return true; }
    return false; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const G = this.G, p = pl.pos;
    if (this.cur) { const r = this.cur, d = this.dir(r.l, r.u, v4); const dl = Math.hypot(d.x, d.z) || 1, s = (d.x * f.x + d.z * f.z) / dl; const sg = Math.abs(s) > 0.2 ? Math.sign(s) : Math.sign(r.v) || 1;
      if (Math.abs(r.v) < GUST_V) r.v = sg * GUST_V; burst(p.clone().setY(p.y + 1.5), { n: 14, color: 0xcff6ff, speed: 5, life: 0.4, size: 0.4, flat: true }); G.hintOnce('span-gust', 'A gust pushes you along a slow line, the way you face.', 7); return; }
    let best = null, bd = 9; for (const c of this.cargo) { if (c.done) continue; const q = this.at(c.l, c.u, new THREE.Vector3()), dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz); if (d < bd && q.y - p.y < 14 && q.y > p.y - 3 && (d < 2 || (dx * f.x + dz * f.z) / d > 0.4)) { bd = d; best = c; } }
    if (best) { const d = this.dir(best.l, best.u, v4), dl = Math.hypot(d.x, d.z) || 1, s = (d.x * f.x + d.z * f.z) / dl; best.v = (Math.abs(s) > 0.2 ? Math.sign(s) : best.u < 0.5 ? 1 : -1) * PARCEL_V; best.moving = true; sfx('dodge'); G.hintOnce('span-parcel', 'The gust sends the parcel along its line.', 6); } }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.span;
    const near = (q, r, dy = 14) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < dy;
    const up = (q) => Math.max(0, Math.atan2(Math.abs(q.y - p.y - 1), Math.hypot(q.x - p.x, q.z - p.z)) - 0.45) * 1.4; // a line hangs high: its steepness is not held against it
    const own = (l) => [l.a, l.b].some((t) => t?.base && Math.hypot(p.x - t.base.x, p.z - t.base.z) < TOW_R + 0.5 && Math.abs(p.y - t.y) < 4) ? 0.35 : 0; // the line from the tower you stand on
    const mid = (l) => { const f = G.player.facing(), q = new THREE.Vector3(p.x + f.x * 6, p.y + 3, p.z + f.z * 6), { u } = this.nearest(l, q); return this.at(l, u, new THREE.Vector3()); }; // the part of a line in front of you
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && near(l.lamp.top, 30, 16)) consider(l.lamp.top.clone(), 0.5 + up(l.lamp.top));
      for (const l of this.lines) if (l.hemp && l !== this.cur?.l && l.sag - l.step >= l.min - 1e-3) { const a = mid(l); if (near(a, 22)) consider(a, 0.15 + up(a) + own(l)); } }
    if (k === 'tide' || k === 'water') for (const l of this.lines) if (l.hemp && l !== this.cur?.l && l.sag + l.step <= l.max + 1e-3) { const a = mid(l); if (near(a, 20)) consider(a, 0.15 + up(a) + own(l)); }
    if (k === 'terra') for (const tw of this.towers) if (tw.raise && near(new THREE.Vector3(tw.base.x, tw.y, tw.base.z), 12, 6)) {
      if (tw.pf && Math.hypot(p.x - tw.base.x, p.z - tw.base.z) < TOW_R + 0.3 && Math.abs(p.y - tw.y) < 1.2) { const f = G.player.facing(); consider(new THREE.Vector3(p.x + f.x * 1.2, tw.y + 0.3, p.z + f.z * 1.2), 0.9); } /* the deck under your feet: aim just ahead, not straight down */
      else if (Math.abs(p.y - tw.y) < 4) consider(new THREE.Vector3(tw.base.x, tw.y + 0.3, tw.base.z), 0.5); } }
  // a splash stops at a hemp line it meets (and then wets it)
  solidHit(pos) { if (!this.here() || pos.y < groundAt(pos.x, pos.z, pos.y + 2) + 1.4) return false; const mine = this.cur?.l, A = this.G.spells.lastAim; for (const l of this.lines) if (l.hemp && l !== mine && (!A || this.nearest(l, A).d < 1.5) && this.nearest(l, pos).d < 0.7) return true; return false; }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.span, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffd08a, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon is lit', `${n} of 3`, 'Its glow finds the heart'); G.ui.objective(`Light the three beacons of Spanfell &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three are lit', 'The Span Heart stirs', 'Go to the heart'); G.ui.objective('The Span Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.span; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length);
    for (const c of this.cargo) { c.done = !!S.posy[c.i]; c.u = c.done ? 1 : 0; c.v = 0; this.placeCargo(c); } }
  // every tower and line back as it was laid out (the playtest uses this)
  reset() { if (this.cur) this.letGo(false); for (const t of this.towers) { t.k = 0; t.y = t.want = t.base.y + t.h0; this.placeTower(t); } for (const l of this.lines) { l.sag = l.s = l.sag0; this.shape(l, true); } for (const c of this.cargo) if (!c.done) { c.u = 0; c.v = 0; this.placeCargo(c); } }
  // true when p is too close to something laid out (the scatter keeps off)
  clear(p, r) { const near = (q, d) => q && Math.hypot(p.x - q.x, p.z - q.z) < d + r;
    if (near(this.mesa, SP.mesa.r * this.isl.S + 2) || near(this.crag, 30) || near(this.Lp(SP.heart.x, SP.heart.z), 6) || near(this.Lp(SP.post.x, SP.post.z), 30)) return true;
    for (const t of this.towers) if (near(t.base, 3.5)) return true;
    for (const l of this.lines) { const a = l.a.base, b = l.b.base, dx = b.x - a.x, dz = b.z - a.z, L2 = dx * dx + dz * dz || 1, k = Math.max(0, Math.min(1, ((p.x - a.x) * dx + (p.z - a.z) * dz) / L2)); if (Math.hypot(p.x - a.x - dx * k, p.z - a.z - dz * k) < 2.5 + r) return true; }
    return Math.hypot(p.x - this.isl.cx, p.z - (this.isl.cz + 38 * this.isl.S)) < 12 + r; }
  placeCargo(c) { const q = this.at(c.l, c.u, new THREE.Vector3()); if (c.done) { const e = c.l.b.base; c.mesh.position.set(e.x + 0.9, e.y + 0.3, e.z + 0.9); c.mesh.rotation.set(0, 0.6, 0); } else { c.mesh.position.set(q.x, q.y - 0.75, q.z); c.mesh.rotation.y = Math.atan2(c.l.B.x - c.l.A.x, c.l.B.z - c.l.A.z); } }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) { if (this.cur) this.letGo(false); return; }
    const S = G.state.span, pl = G.player, p = pl.pos;
    // towers rise and sink toward their step; the deck carries whoever stands on it
    for (const t of this.towers) { if (Math.abs(t.want - t.y) > 1e-4) { const up = t.want > t.y, d = Math.min(Math.abs(t.want - t.y), (up ? RAISE_V : SINK_V) * dt) * (up ? 1 : -1); t.y += d; if (t.pf) t.pf.vy = d / dt;
        if (Math.random() < dt * 14) spawn(t.base.clone().setY(t.base.y + 0.3), { x: (Math.random() - 0.5) * 3, y: 1.5, z: (Math.random() - 0.5) * 3 }, { color: 0x9a9080, life: 0.6, size: 0.5 }); this.placeTower(t); }
      else if (t.pf) t.pf.vy = 0;
      if (t.rune) t.rune.material.opacity = 0.35 + Math.sin(this.t * 3) * 0.15; }
    for (const l of this.lines) { l.cool -= dt; if (Math.abs(l.s - l.sag) > 1e-4) l.s += Math.sign(l.sag - l.s) * Math.min(Math.abs(l.sag - l.s), SAG_V * dt); this.shape(l); }
    // Posy's parcels run on their lines like you do
    for (const c of this.cargo) { if (c.done) continue; if (c.moving) { const hit = this.run(c, dt); if (hit === 'b') { c.done = true; S.posy[c.i] = 1; sfx('chime'); burst(c.l.B.clone(), { n: 30, color: 0xffe0a0, speed: 5, life: 0.7, size: 0.45 }); G.ui.hint(`A parcel reaches its cottage (${S.posy.filter(Boolean).length} of 3).`, 4); G.save(); } else if (hit === 'a') { c.v = 0; c.moving = false; } } this.placeCargo(c); }
    // catching hold: your hands come within GRAB_R of a line
    if (!this.cur && !pl.grounded && !G.ray?.riding && (pl.airT || 0) > 0.1 && !(pl.cannonT > 0)) { const H = v3.set(p.x, p.y + HANDS - 0.25, p.z).clone(); let best = null, bd = GRAB_R, bu = 0;
      for (const l of this.lines) { if (l.cool > 0 || l.parcel) continue; const { u, d } = this.nearest(l, H); if (d < bd) { bd = d; best = l; bu = u; } }
      if (best) this.grab(best, Math.min(0.995, Math.max(0.005, bu))); }
    // words when you first come near each puzzle
    const near = (q, r, dy = 10) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.towers.some((t) => t.raise && t.pf && near(t.base, 6, 4))) G.hintOnce('span-tower', 'A tower on a stone socket. Terra raises it a step; stand on its deck and it raises you too.', 10);
    if (!S.lamps[0] && near(this.tE0.base, 10, 6)) G.hintOnce('span-east', 'This line runs up to the mesa, so it would carry you down, not up. Make this end the high one.', 10);
    if (!S.lamps[1] && near(this.tN.base, 10, 6)) G.hintOnce('span-north', 'A hemp line out to the pylon rock, over a sea stack. You come to rest in a line\'s dip; water lets it sag.', 10);
    if (!S.lamps[2] && near(this.tW.base, 10, 6)) G.hintOnce('span-west', 'Its far end is open: arrive fast and it throws you on, out to the islet. Slack hemp runs slow.', 10);
    if (S.posy.some((x) => !x) && near(this.postAt, 9)) G.hintOnce('span-posy', 'Posy\'s parcels wait on their lines. A gust sends one along; the line must carry it all the way.', 9);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
