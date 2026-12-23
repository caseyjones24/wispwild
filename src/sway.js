// Swaybough: the twenty-fourth world, a forest of great trees whose boughs let down lianas (SWAY in world.js, design units in SW).
// Its rule is the liana:
//   - jump into a hanging liana and you catch hold (`GRAB_R` of your hands); you hang where you caught it and swing. Push the
//     stick the way you want to swing (`PUMP`). A lets go with the swing's speed and a little lift (`REL_UP`) and gives your
//     air jumps back; B lets go and drops. The one you let go of cannot be caught again for `REGRAB_T`; others can: chain them.
//     A swing that carries you onto ground or a platform sets you down there.
//   - a gust swings a liana away from you (`GUST_V` at its tip), or the one you hang on, or the basket you stand in, the way
//     you face. A liana whose tip is caught in thorns (`snag`) hangs taut and will not swing: burn its tip free.
//   - Tide grows a liana longer by its `step`, up to its `max`; Ember burns it shorter, down to its `min`. The length eases
//     to its new value (`LEN_V`), so a basket on the end is a lift: Ember raises it, Tide lowers it.
// When you let go with A the swing aims a little (`assist`): a liana or a landing within `ASSIST` of the way you fly.
// East: the Old Ash. A liana burnt short (grow it twice), swing east and up onto the lantern bough (`deck`).
// North: the basket by the edge (burn it up), jump to the liana out over the gap, swing onto the sea stack `swayN`.
// West: the Bough Bridge, two great trees whose boughs meet over the gap to `swayW`. Three lianas hang from it: the first
//   snagged in thorns at the edge (burn it free), the second burnt short (grow it twice), the third near the islet.
// Blossom `sway-nest`: a nest high in the Old Ash; a full swing on the crown liana from the lantern bough reaches it.
// The Canopy King's clearing (guardians.js): its tree, four boughs, a vine on each (`kingVines`, they grow back when burnt).
// Pim the bridgewright (folk.js): the three planks of his bridge to `swayP` hang on lianas at the wrong heights; level them.
// Feat: five lianas in one flight (`chain`).
// State key `sway` ({ lamps, pim }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, SW, SWAY } from './world.js';
import { clump, leafMat } from './flora.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const GRAV = 30, GRAB_R = 1.6, PUMP = 9, REL_UP = 4.5, REGRAB_T = 0.6, MAXA = 1.32, DAMP = 0.45, DAMP_R = 0.025, GUST_V = 11.5, HANDS = 1.85, LEN_V = 7, ASSIST = 0.5, DROP_B = 1.35;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), v5 = new THREE.Vector3(), DOWN = new THREE.Vector3(0, -1, 0), q4 = new THREE.Quaternion(), m4 = new THREE.Matrix4(), s3 = new THREE.Vector3(1, 1, 1);
const LEAVES = 6;

export class Sway {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.sway = st.sway || {}; const S = st.sway; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.lamps = []; this.lianas = []; this.marks = []; this.cur = null; this.chain = 0; this.chainMax = 0; this.kingVines = [];
    const isl = this.isl = ISLANDS.find((i) => i.id === 'sway'), Sc = isl.S, NI = ISLANDS.find((i) => i.id === 'swayN'), WI = ISLANDS.find((i) => i.id === 'swayW'), PI = ISLANDS.find((i) => i.id === 'swayP');
    const lv = this.lv = (o) => { o.userData.level = 'sway'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.barkM = L(0x5a4632); this.darkM = L(0x3a2e22); this.leafM = L(0x3e6a3a); this.leaf2M = L(0x4e7a3a); this.woodM = L(0x7a5a3a); this.crownMs = [0x5f9a48, 0x4c8646, 0x76a64e].map((c) => leafMat({ color: c })); this.wickerM = L(0x9a7a4a, { side: THREE.DoubleSide }); this.vineM = L(0x4a6a2e); this.thornM = L(0x4a3a2a);
    this.knotM = L(0x5a8a3a); this.burntM = L(0x2a2218); this.freshM = L(0x8ad05a);
    const W = this.W = (dx, dz, yRef = SWAY.y + 30) => { const p = new THREE.Vector3(SWAY.x + dx, 0, SWAY.z + dz); p.y = groundAt(p.x, p.z, yRef); return p; };
    const Lp = this.Lp = (lx, lz) => W(lx * Sc, lz * Sc);
    const edge = (from, dx, dz, yRef) => { let last = from.clone(); for (let k = 0; k < 400; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5, y = groundAt(x, z, yRef); if (y === -Infinity || y < yRef - 12) break; last = new THREE.Vector3(x, y, z); } return last; };
    this.ropeGeo = new THREE.CylinderGeometry(0.1, 0.12, 1, 6); this.ropeGeo.translate(0, -0.5, 0); // from its origin straight down, one unit long
    this.knotGeo = new THREE.DodecahedronGeometry(0.34, 0);
    this.leafI = lv(new THREE.InstancedMesh(new THREE.PlaneGeometry(0.42, 0.24), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a8a3a, side: THREE.DoubleSide })), 64 * LEAVES)); this.leafI.count = 0; this.leafI.frustumCulled = false;
    const y0 = this.y0 = SWAY.y + SW.base;

    // ----- east: the Old Ash, the lantern bough and a liana burnt short; the crown liana and the nest -----
    { const c = this.ash = Lp(SW.ash.x, SW.ash.z), w = new THREE.Vector3(-1, 0, 0); this.tree(c, 3.2, 36, { crown: 34 });
      const deck = this.deck = c.clone().addScaledVector(w, 11).setY(c.y + 8); this.limb(c.clone().addScaledVector(w, 2).setY(deck.y - 0.6), deck.clone().addScaledVector(w, -2.5).setY(deck.y - 0.6), 1.1);
      this.floorDisc(deck, 3.6); this.marks.push({ pos: deck.clone(), r: 3.6 });
      const A1 = c.clone().addScaledVector(w, 24).setY(c.y + 21); this.limb(c.clone().addScaledVector(w, 2).setY(c.y + 19.5), A1, 0.8);
      this.lianaE = this.liana('E', A1, 12, { step: 3, max: 18 });
      const A2 = c.clone().addScaledVector(w, 18).setY(c.y + 26); this.limb(c.clone().addScaledVector(w, 2).setY(c.y + 25), A2, 0.7);
      this.lianaC = this.liana('C', A2, 15, { step: 3 });
      const nest = this.nest = c.clone().addScaledVector(w, 26).add(new THREE.Vector3(0, 0, -5)).setY(c.y + 16); this.limb(c.clone().add(new THREE.Vector3(-2, 0, -0.5)).setY(nest.y - 0.8), nest.clone().setY(nest.y - 0.5), 0.6);
      this.floorDisc(nest, 2.0, true); this.marks.push({ pos: nest.clone(), r: 2.0 });
      const at = nest.clone().setY(nest.y + 1.1), Q = G.quests; Q.blossoms['sway-nest'] = new Blossom('sway-nest', 'sway', at, s); Q.blossoms['sway-nest'].show(true); Q.all = Object.values(Q.blossoms); this.blossomAt = at; }

    // ----- north: a great tree by the edge, a bough out over the gap; the basket and the gap liana; the stack -----
    { const e = this.eN = edge(W(0, 0), 0, -1, y0 + 3), n = new THREE.Vector3(0, 0, -1), base = W(e.x - SWAY.x, e.z - SWAY.z + 7); this.tree(base, 2.3, 30, { crown: 26 });
      const near = NI.cz + NI.R * 0.95, gap = Math.abs(e.z - near), A = (k) => e.clone().addScaledVector(n, k).setY(e.y + 20);
      this.limb(base.clone().setY(e.y + 19.4), A(Math.min(14, gap - 2)), 0.8);
      this.basket = this.liana('B', A(3), 20 - DROP_B + 0.6, { step: 3, min: 7.25, basket: true });
      this.lianaN = this.liana('N', A(Math.min(10, gap * 0.58)), 9, { step: 3 });
      this.marks.push({ pos: new THREE.Vector3(NI.cx, NI.cy, NI.cz), r: NI.R * 0.8 }); this.gapN = gap; }

    // ----- west: the Bough Bridge over the gap to the islet; three lianas hang from it -----
    { const e = this.eW = edge(W(0, 0), -1, 0, y0 + 3), w = new THREE.Vector3(-1, 0, 0), far = WI.cx + WI.R * 0.95, gap = Math.abs(e.x - far);
      const t1 = W(e.x - SWAY.x + 10, e.z - SWAY.z) /* room to run at the first liana */, t2 = new THREE.Vector3(WI.cx + WI.R * 0.45, 0, WI.cz); t2.y = groundAt(t2.x, t2.z, WI.cy + 6);
      this.tree(t1, 2.6, 30, { crown: 27 }); this.tree(t2, 2.4, 28, { crown: 25 });
      // the bridge of boughs: from one trunk to the other, rising in the middle
      const arch = (k) => { const x = t1.x + (t2.x - t1.x) * k; return new THREE.Vector3(x, e.y + 22 + 4 * Math.sin(Math.PI * k), e.z); }; this.arch = arch;
      const pts = []; for (let k = 0; k <= 16; k++) pts.push(arch(k / 16)); const curve = new THREE.CatmullRomCurve3(pts);
      for (const [rr, off] of [[0.9, 0], [0.55, 0.9], [0.5, -0.8]]) { const m = lv(new THREE.Mesh(new THREE.TubeGeometry(curve, 40, rr, 7), this.barkM)); m.position.z = off; m.castShadow = true; }
      const kAt = (dx) => ((e.x - dx) - t1.x) / (t2.x - t1.x), anchor = (dx) => { const a = arch(kAt(dx)); a.y -= 0.8; return a; };
      // W1: its tip caught in a thorn bush at the edge; burn it free
      const snag = e.clone().addScaledVector(w, -1.2).setY(e.y + 0.6), A1 = anchor(4), d1 = A1.distanceTo(snag), L1 = A1.y - (e.y + 3) + 4;
      this.thorns(snag); this.lianaW1 = this.liana('W1', A1, Math.max(L1, d1 + 0.05), { step: 4, snag });
      this.lianaW2 = this.liana('W2', anchor(gap * 0.45), anchor(gap * 0.45).y - (e.y + 15), { step: 4, max: 22 });
      const A3 = anchor(gap * 0.8); this.lianaW3 = this.liana('W3', A3, A3.y - (e.y + 4), { step: 3 });
      this.marks.push({ pos: new THREE.Vector3(WI.cx, WI.cy, WI.cz), r: WI.R * 0.8 }); this.gapW = gap; }

    // ----- the Canopy King's clearing: its tree, four boughs, a vine on each -----
    { const c = this.kingAt = Lp(SW.guard.x, SW.guard.z); this.tree(c, 3.0, 32, { crown: 28, roots: 7 });
      for (let k = 0; k < 4; k++) { const a = Math.PI / 4 + k * Math.PI / 2, A = c.clone().add(new THREE.Vector3(Math.cos(a) * 9, 17, Math.sin(a) * 9));
        this.limb(c.clone().add(new THREE.Vector3(Math.cos(a) * 2.4, 16.4, Math.sin(a) * 2.4)), A.clone().setY(A.y + 0.3), 0.6);
        this.kingVines.push(this.liana('K' + k, A, 13, { step: 6, min: 4, regrow: 8 })); } }

    // ----- lanterns: a post with a little roof; the beacon fire under it -----
    const lantern = (i, p) => { const g = lv(new THREE.Group()); g.position.copy(p);
      const post = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.3, 3.2, 7), this.woodM); post.position.y = 1.6; post.castShadow = true; g.add(post);
      const roof = new THREE.Mesh(new THREE.ConeGeometry(1.1, 0.8, 6), this.darkM); roof.position.y = 4.6; g.add(roof);
      for (const k of [0, 1, 2]) { const a = k * 2.094, r = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, 1.3, 4), this.woodM); r.position.set(Math.cos(a) * 0.55, 3.85, Math.sin(a) * 0.55); g.add(r); }
      colliders.push({ x: p.x, z: p.z, r: 0.5, top: p.y + 3.3 });
      const b = new Brazier('sway' + i, p.clone().setY(p.y + 3.3), s); b.obj.userData.level = 'sway'; this.lamps[i] = { i, pos: p.clone().setY(p.y + 3.3), lamp: b }; };
    lantern(0, this.deck.clone().add(new THREE.Vector3(-0.8, 0, 1.2)));
    { const p = new THREE.Vector3(NI.cx, 0, NI.cz - 1.5); p.y = groundAt(p.x, p.z, NI.cy + 6); lantern(1, p); }
    { const p = new THREE.Vector3(WI.cx - 2.5, 0, WI.cz + 2); p.y = groundAt(p.x, p.z, WI.cy + 6); lantern(2, p); }

    // ----- Pim's bridge to his islet: a gantry over the gap, three planks hanging on lianas -----
    { const pc = new THREE.Vector3(PI.cx, PI.cy, PI.cz), dir = new THREE.Vector3(isl.cx - pc.x, 0, isl.cz - pc.z).normalize();
      const e1 = edge(W(pc.x - SWAY.x + dir.x * 40, pc.z - SWAY.z + dir.z * 40), -dir.x, -dir.z, y0 + 3), e2 = edge(pc.clone().setY(groundAt(pc.x, pc.z, PI.cy + 6)), dir.x, dir.z, PI.cy + 3);
      const deckY = this.pimY = e1.y, len = Math.hypot(e2.x - e1.x, e2.z - e1.z), u = new THREE.Vector3(e2.x - e1.x, 0, e2.z - e1.z).normalize(), side = new THREE.Vector3(-u.z, 0, u.x);
      for (const [p, k] of [[e1, -1], [e2, 1]]) for (const sd of [-1, 1]) { const q = p.clone().addScaledVector(u, k * 0.8).addScaledVector(side, sd * 1.6); q.y = groundAt(q.x, q.z, q.y + 4);
        const post = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.26, 6.6, 6), this.woodM)); post.position.copy(q).setY(q.y + 3.3); post.castShadow = true; colliders.push({ x: q.x, z: q.z, r: 0.35, top: q.y + 6.6 }); }
      const beamA = e1.clone().addScaledVector(u, -0.8).setY(deckY + 6), beamB = e2.clone().addScaledVector(u, 0.8).setY(deckY + 6); this.limb(beamA, beamB, 0.22, this.woodM);
      this.planks = [1, -1, -2].map((off, i) => { const at = e1.clone().addScaledVector(u, len * (i + 1) / 4).setY(deckY + 6);
        return this.liana('P' + i, at, 5.65 - off, { step: 1, min: 3.65, max: 9.65, plank: { u }, fixed: true }); });
      this.pimHut = pc; { const h = lv(new THREE.Group()); h.position.copy(pc).setY(groundAt(pc.x, pc.z, PI.cy + 6)); const box = new THREE.Mesh(new THREE.BoxGeometry(3.2, 2.4, 2.8), this.woodM); box.position.y = 1.2; box.castShadow = true; h.add(box);
        const roof = new THREE.Mesh(new THREE.ConeGeometry(2.8, 1.8, 4), this.leafM); roof.position.y = 3.3; roof.rotation.y = Math.PI / 4; h.add(roof); h.lookAt(e2.x, h.position.y, e2.z); colliders.push({ x: pc.x, z: pc.z, r: 2.0, top: h.position.y + 2.4 }); } }

    // ----- the forest: great trees all round, some with a liana of their own; ferns and logs -----
    { const R = mulberry(4191); this.trees = 0;
      for (let k = 0; k < 60 && this.trees < 26; k++) { const a = R() * 6.283, d = (10 + R() * 30) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = groundAt(p.x, p.z, SWAY.y + 30); if (p.y === -Infinity || this.clear(p, 7)) continue;
        const r = 1.4 + R() * 1.2, H = 20 + R() * 10; this.tree(p, r, H, { crown: H - 2 - R() * 3 }); this.trees = (this.trees || 0) + 1;
        if (R() < 0.45) { const b = R() * 6.283, A = p.clone().add(new THREE.Vector3(Math.cos(b) * (6 + R() * 3), H * 0.55, Math.sin(b) * (6 + R() * 3))); if (this.clear(A.clone().setY(p.y), 3)) continue;
          this.limb(p.clone().add(new THREE.Vector3(Math.cos(b) * r * 0.8, A.y - p.y - 0.5, Math.sin(b) * r * 0.8)), A.clone().setY(A.y + 0.3), 0.45); this.liana('F' + k, A, A.y - p.y - 3, { step: 3 }); } }
      for (let k = 0; k < 70; k++) { const a = R() * 6.283, d = (6 + R() * 34) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = groundAt(p.x, p.z, SWAY.y + 30); if (p.y === -Infinity || this.clear(p, 2.5)) continue;
        if (k % 5 === 0) { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.6, 4 + R() * 3, 7), this.barkM)); m.position.copy(p).setY(p.y + 0.45); m.rotation.set(0, R() * 6, Math.PI / 2); m.castShadow = true; }
        else { const g = lv(new THREE.Group()); g.position.copy(p); g.rotation.y = R() * 6; const n = 5 + Math.floor(R() * 3);
          for (let j = 0; j < n; j++) { const f = new THREE.Mesh(new THREE.ConeGeometry(0.28, 1.6 + R() * 0.8, 3), j % 2 ? this.leafM : this.leaf2M); const b = j / n * 6.283; f.position.set(Math.cos(b) * 0.45, 0.6, Math.sin(b) * 0.45); f.rotation.set(Math.cos(b) * 0.9, 0, -Math.sin(b) * 0.9); f.scale.z = 0.4; g.add(f); } } } }

    // ----- the heart, foes -----
    { const hp = Lp(SW.heart.x, SW.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0x8ad07a); }
    const foes = [[-4, 6, 0], [10, -20, 1], [-30, 10, 0], [20, 26, 1], [-8, -34, 0], [34, 12, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('sway', x, z, 3), s, 'sway') : new Gloomling(P('sway', x, z), s, 'sway'); g.obj.userData.level = 'sway'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
    for (const l of this.lianas) this.look(l);
  }

  // ----- building -----
  tree(p, r, H, o = {}) { const g = this.lv(new THREE.Group()); g.position.copy(p);
    const trunk = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.62, r, H, 10), this.barkM); trunk.position.y = H / 2; trunk.castShadow = trunk.receiveShadow = true; g.add(trunk);
    const nr = o.roots || 5; for (let k = 0; k < nr; k++) { const a = k / nr * 6.283 + r, root = new THREE.Mesh(new THREE.ConeGeometry(r * 0.55, r * 2.4, 4), this.barkM); root.position.set(Math.cos(a) * r * 0.95, r * 0.7, Math.sin(a) * r * 0.95); root.rotation.set(Math.sin(a) * 0.7, 0, -Math.cos(a) * 0.7); root.scale.set(0.5, 1, 1.4); g.add(root); }
    const cy = o.crown ?? H - 2, big = [320, 620, 900][this.G.quality ?? 1]; for (let k = 0; k < 4; k++) { const a = k * 1.9 + r, m = new THREE.Mesh(clump(big, 1.95 / Math.sqrt(big)), this.crownMs[(k + Math.round(p.x)) % 3 & 3] || this.crownMs[0]); m.scale.setScalar(r * 2.6 + 2.9 - k * 0.4); m.position.set(Math.cos(a) * r * 1.4 * (k ? 1 : 0), cy + k * 1.6, Math.sin(a) * r * 1.4 * (k ? 1 : 0)); m.scale.y *= 0.58; m.castShadow = true; g.add(m); }
    colliders.push({ x: p.x, z: p.z, r: r * 0.9, top: p.y + H }); return g; }
  limb(a, b, r, mat = this.barkM) { const d = v3.subVectors(b, a), len = d.length(), m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r * 0.75, r, len, 7), mat)); m.position.copy(a).addScaledVector(d, 0.5); m.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), d.normalize()); m.castShadow = true; return m; }
  floorDisc(p, r, nest) { const m = this.lv(new THREE.Mesh(new THREE.CylinderGeometry(r, r * (nest ? 0.7 : 0.92), nest ? 0.8 : 0.5, 16), nest ? this.wickerM : this.woodM)); m.position.copy(p).setY(p.y - (nest ? 0.4 : 0.25)); m.castShadow = m.receiveShadow = true;
    this.G.platforms.push({ x: p.x, z: p.z, r, top: p.y, bottom: p.y - 0.45, solid: true }); }
  thorns(p) { const g = this.lv(new THREE.Group()); g.position.copy(p); for (let k = 0; k < 9; k++) { const a = k * 2.4, m = new THREE.Mesh(new THREE.ConeGeometry(0.12, 0.9, 4), this.thornM); m.position.set(Math.cos(a) * 0.6, 0.2 + (k % 3) * 0.25, Math.sin(a) * 0.6); m.rotation.set(Math.sin(a) * 1.2, 0, -Math.cos(a) * 1.2); g.add(m); }
    const b = new THREE.Mesh(new THREE.DodecahedronGeometry(0.9, 0), this.thornM); b.position.y = 0.3; b.scale.y = 0.6; g.add(b); this.thornBush = g; }

  // ----- lianas -----
  // A liana hanging from `A`, L long. o: { step, min, max, snag (its tip held there), basket, plank, fixed (never swings), regrow (seconds) }
  liana(key, A, L, o = {}) {
    const l = { key, A: A.clone(), L, Lc: L, L0: L, min: o.min ?? 2.5, max: o.max ?? L + 12, step: o.step ?? 3, T: A.clone().setY(A.y - L), V: new THREE.Vector3(), snag: o.snag ? o.snag.clone() : null, basket: !!o.basket, plank: o.plank || null, fixed: !!o.fixed, regrow: o.regrow || 0, regT: 0, cool: 0, hangD: L, lit: 0 };
    l.init = { L, snag: l.snag ? l.snag.clone() : null };
    l.rope = this.lv(new THREE.Mesh(this.ropeGeo, this.vineM)); l.rope.castShadow = true; l.tail = this.lv(new THREE.Mesh(this.ropeGeo, this.vineM)); l.tail.visible = false;
    l.knot = this.lv(new THREE.Mesh(this.knotGeo, this.knotM)); l.glow = glowSprite(0xffa050, 0.01, 0.8); l.knot.add(l.glow);
    if (l.basket) { const g = l.body = this.lv(new THREE.Group()); const wall = new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.3, 1.1, 14, 1, true), this.wickerM); wall.position.y = -DROP_B + 0.55; g.add(wall);
      const fl = new THREE.Mesh(new THREE.CircleGeometry(1.3, 14), this.woodM); fl.rotation.x = -Math.PI / 2; fl.position.y = -DROP_B + 0.04; g.add(fl);
      for (let k = 0; k < 3; k++) { const a = k * 2.094, from = new THREE.Vector3(Math.cos(a) * 1.55, -DROP_B + 1.1, Math.sin(a) * 1.55), d = from.clone().negate(), m = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, d.length(), 4), this.vineM); m.position.copy(from).addScaledVector(d, 0.5); m.quaternion.setFromUnitVectors(new THREE.Vector3(0, 1, 0), d.normalize()); g.add(m); }
      l.pf = { x: 0, z: 0, r: 1.35, top: 0, bottom: 0, solid: true, sway: l }; this.G.platforms.push(l.pf); }
    if (l.plank) { const g = l.body = this.lv(new THREE.Group()), u = l.plank.u, m = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.22, 3.0), this.woodM); m.position.y = -0.46; m.castShadow = m.receiveShadow = true; g.add(m); g.rotation.y = Math.atan2(u.x, u.z);
      for (const sd of [-1, 1]) { const r = new THREE.Mesh(new THREE.CylinderGeometry(0.04, 0.04, 1.2, 4), this.vineM); r.position.set(0, -0.2, sd * 1.0); r.rotation.x = sd * 0.9; g.add(r); }
      l.pf = { x: 0, z: 0, r: 1.5, top: 0, bottom: 0, solid: true, sway: l }; this.G.platforms.push(l.pf); }
    this.lianas.push(l); this.place(l); return l;
  }
  // how long the rope to the tip is right now (to the hands while you hang on it)
  reach(l) { return this.cur === l ? l.hangD : l.Lc; }
  // one step of the swing: gravity, a damped pendulum about A, no higher than MAXA from straight down
  step(l, dt) {
    if (Math.abs(l.Lc - l.L) > 1e-3) l.Lc += Math.sign(l.L - l.Lc) * Math.min(Math.abs(l.L - l.Lc), LEN_V * dt);
    if (this.cur === l && l.hangD > l.Lc) { this.letGo(false); return; } // burnt above your hands
    const r = this.reach(l);
    if (l.snag) { l.T.copy(l.snag); l.V.set(0, 0, 0); return; }
    if (l.fixed) { l.T.set(l.A.x, l.A.y - r, l.A.z); l.V.set(0, 0, 0); return; }
    l.V.y -= GRAV * dt; l.V.multiplyScalar(Math.exp(-(this.cur === l ? DAMP_R : l.basket ? 0.03 : DAMP) * dt)); l.T.addScaledVector(l.V, dt);
    const u = v3.subVectors(l.T, l.A); let d = u.length(); if (d < 1e-4) { u.set(0, -1, 0); d = 1; } u.divideScalar(d);
    let capped = false; if (-u.y < Math.cos(MAXA)) { const h = Math.hypot(u.x, u.z) || 1; u.set(u.x / h * Math.sin(MAXA), -Math.cos(MAXA), u.z / h * Math.sin(MAXA)); capped = true; }
    l.T.copy(l.A).addScaledVector(u, r); l.V.addScaledVector(u, -l.V.dot(u));
    if (capped) { const h = Math.hypot(u.x, u.z) || 1, e = v4.set(u.x / h * Math.cos(MAXA), Math.sin(MAXA), u.z / h * Math.cos(MAXA)), vo = l.V.dot(e); if (vo > 0) l.V.addScaledVector(e, -vo); }
  }
  // the rope, its tail (while you hang on it), the knot at its end, a basket or a plank
  place(l) { const tip = l.T, u = v3.subVectors(tip, l.A), d = u.length(); u.divideScalar(d || 1);
    l.rope.position.copy(l.A); l.rope.quaternion.setFromUnitVectors(DOWN, u); l.rope.scale.set(1, d, 1);
    const tailL = this.cur === l ? l.Lc - l.hangD : 0; l.tail.visible = tailL > 0.3; if (l.tail.visible) { l.tail.position.copy(tip); l.tail.quaternion.setFromUnitVectors(DOWN, v4.set(-l.V.x * 0.03, -1, -l.V.z * 0.03).normalize()); l.tail.scale.set(1, tailL, 1); }
    const end = l.tail.visible ? v5.copy(tip).addScaledVector(v4, tailL) : tip; l.knot.position.copy(end); l.knot.visible = !l.basket && !l.plank;
    if (l.body) { l.body.position.copy(tip); if (l.basket) l.body.quaternion.setFromUnitVectors(DOWN, u); }
    if (l.pf) { const top = l.basket ? tip.y - DROP_B + 0.05 : tip.y - 0.35, dt = this.G.dtLast || 1 / 60; l.pf.vy = l.pf.top ? (top - l.pf.top) / dt : 0; l.pf.x = tip.x; l.pf.z = tip.z; l.pf.top = top; l.pf.bottom = top - 0.45; l.pf.vx = l.V.x; l.pf.vz = l.V.z; } }
  look(l) { l.knot.material = l.L < l.init.L - 0.1 || (l.snag && false) ? this.burntM : l.L > l.init.L + 0.1 ? this.freshM : this.knotM; }
  // leaves along every rope, one instanced mesh
  leaves() { let n = 0; for (const l of this.lianas) { if (l.basket || l.plank) continue; const u = v3.subVectors(l.T, l.A), d = u.length(); u.divideScalar(d || 1);
    for (let k = 1; k <= LEAVES; k++) { const f = k / (LEAVES + 1), y = d * f; v4.copy(l.A).addScaledVector(u, y); q4.setFromAxisAngle(DOWN, k * 2.1 + l.A.x); m4.compose(v4, q4, s3); this.leafI.setMatrixAt(n++, m4); } }
    this.leafI.count = n; this.leafI.instanceMatrix.needsUpdate = true; }
  // the nearest point of a liana's rope (and tail) to q, and how far
  near(l, q, out = v5) { const A = l.A, T = l.T, dx = T.x - A.x, dy = T.y - A.y, dz = T.z - A.z, L2 = dx * dx + dy * dy + dz * dz;
    const t = L2 > 0 ? Math.max(0, Math.min(1, ((q.x - A.x) * dx + (q.y - A.y) * dy + (q.z - A.z) * dz) / L2)) : 0; out.set(A.x + dx * t, A.y + dy * t, A.z + dz * t); return out.distanceTo(q); }
  hit(l, pos, r) { if (this.near(l, pos, new THREE.Vector3()) < 0.75 + r) return true; return !!l.body && pos.distanceTo(v4.copy(l.T).setY(l.T.y - (l.basket ? 0.8 : 0.4))) < (l.basket ? 1.9 : 1.6) + r; }

  // ----- the swing -----
  grab(l, d) { const G = this.G, pl = G.player; this.cur = l; G.hang = this; l.hangD = Math.max(2.2, Math.min(l.Lc, d));
    const H = v4.set(pl.pos.x, pl.pos.y + HANDS, pl.pos.z), u = v3.subVectors(H, l.A).normalize(); l.T.copy(l.A).addScaledVector(u, l.hangD); l.V.copy(pl.vel); l.V.addScaledVector(u, -l.V.dot(u)); this.prevT = l.T.clone();
    pl.gliding = false; pl.grounded = false; pl.standingOn = null; pl.longJ = false; pl.pound = 0; this.last = pl.pos.clone();
    this.chain++; this.chainMax = Math.max(this.chainMax, this.chain); sfx('dodge'); rumble(0.25, 0.2, 60); burst(l.T.clone(), { n: 10, color: 0x9ad07a, speed: 3, life: 0.4, size: 0.35 });
    G.hintOnce('sway-grab', 'Push the stick the way you want to swing. Let go with A at the top of a swing; B drops.', 10); }
  letGo(boost) { const G = this.G, pl = G.player, l = this.cur; if (!l) return; this.cur = null; if (G.hang === this) G.hang = null; l.cool = REGRAB_T;
    const w = l.V.clone(), u = v3.subVectors(l.T, l.A).normalize(), k = l.hangD / Math.max(l.Lc, 0.1); l.T.copy(l.A).addScaledVector(u, l.Lc); l.V.copy(w).multiplyScalar(0.5 / Math.max(k, 0.3)); l.V.addScaledVector(u, -l.V.dot(u));
    pl.vel.copy(w); if (boost) { pl.vel.y = Math.max(pl.vel.y, -3) + REL_UP; this.assist(pl); sfx('jump'); }
    pl.flingV = Math.hypot(pl.vel.x, pl.vel.z);
    Object.assign(pl, { grounded: false, standingOn: null, launched: true, jumpsUsed: 0, doubled: false, airDodges: 0, airDodged: false, gustJumped: false, airT: 0.2, coyote: 0, jumpBuf: 0, longJ: false });
    pl.model.rotation.set(0, 0, 0); this.place(l); }
  // a let-go aims a little: the nearest liana or landing within ASSIST of the way you fly
  assist(pl) { const v = pl.vel, sp = Math.hypot(v.x, v.z); if (sp < 3) return; const p = pl.pos, a0 = Math.atan2(v.x, v.z); let best = null, bd = ASSIST;
    const try_ = (x, z) => { const dx = x - p.x, dz = z - p.z, d = Math.hypot(dx, dz); if (d < 3 || d > 32) return; let da = Math.atan2(dx, dz) - a0; da = Math.abs(Math.atan2(Math.sin(da), Math.cos(da))); if (da < bd) { bd = da; best = Math.atan2(dx, dz); } };
    for (const l of this.lianas) if (l !== this.cur && !l.snag && !l.basket && !l.fixed && l.cool <= 0) { const y = Math.max(l.T.y, Math.min(l.A.y - 2, p.y + HANDS)), k = (l.A.y - y) / Math.max(l.A.y - l.T.y, 0.1); try_(l.A.x + (l.T.x - l.A.x) * k, l.A.z + (l.T.z - l.A.z) * k); }
    for (const m of this.marks) if (m.pos.y < p.y + 4) try_(m.pos.x, m.pos.z);
    if (best !== null) { v.x = Math.sin(best) * sp; v.z = Math.cos(best) * sp; } }
  swing(dt, input, cam) {
    const G = this.G, pl = G.player, l = this.cur;
    if (!l || !this.here() || (this.last && pl.pos.distanceTo(this.last) > 3)) { if (l) { this.cur = null; G.hang = null; l.cool = REGRAB_T; pl.model.rotation.set(0, 0, 0); } else G.hang = null; pl.update(dt, input, cam.yaw, G); return; } // moved away (a respawn, a teleport)
    if (input.pressed.jump) { this.letGo(true); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    if (input.pressed.dodge) { this.letGo(false); pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    const mx = input.moveX, my = input.moveY, mag = Math.min(1, Math.hypot(mx, my)), yaw = cam.yaw; let away = false;
    if (mag > 0.1) { const fx = -Math.sin(yaw), fz = -Math.cos(yaw), rx = Math.cos(yaw), rz = -Math.sin(yaw); let wx = fx * -my + rx * mx, wz = fz * -my + rz * mx; const wl = Math.hypot(wx, wz) || 1;
      const k = PUMP * mag * (G.charms?.on('crown') ? 1.25 : 1), sx = wx / wl, sz = wz / wl, vh = Math.hypot(l.V.x, l.V.z); away = sx * (l.T.x - l.A.x) + sz * (l.T.z - l.A.z) < -0.5; /* pushing back the other way */
      if (vh < 1.5) { l.V.x += sx * k * dt; l.V.z += sz * k * dt; } // from still: a push the way you lean
      else { const ux = l.V.x / vh, uz = l.V.z / vh, along = sx * ux + sz * uz, sp = l.V.length() || 1; // like a swing: speed only while you move the way you push
        if (along > 0) l.V.multiplyScalar(1 + k * 0.7 * along * dt / sp);
        l.V.x += (sx - along * ux) * k * 0.45 * dt; l.V.z += (sz - along * uz) * k * 0.45 * dt; } }
    this.step(l, dt); if (!this.cur) { pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    const u = v3.subVectors(l.T, l.A).normalize(), feet = v4.copy(l.T).addScaledVector(u, HANDS);
    // a swing that carries you onto ground or a platform sets you down there
    const { gy, on } = pl.floorAt(feet.x, feet.z, feet.y + 0.3, G); if (gy > feet.y - 0.05 && away && on) { /* a platform you push away from: swing past it */ }
    else if (gy > feet.y - 0.05 && away) { l.T.copy(this.prevT ?? l.T); l.V.multiplyScalar(-0.3); feet.copy(l.T).addScaledVector(u.subVectors(l.T, l.A).normalize(), HANDS); } /* pushing away: you bump off it */
    else if (gy > feet.y - 0.05 && l.V.y < 1) { pl.pos.set(feet.x, gy, feet.z); this.letGo(false); pl.vel.y = 0; pl.update(dt, { ...input, pressed: {} }, cam.yaw, G); return; }
    pl.pos.copy(feet); pl.vel.copy(l.V); this.last = pl.pos.clone(); this.prevT = (this.prevT || new THREE.Vector3()).copy(l.T);
    const hs = Math.hypot(l.V.x, l.V.z); if (hs > 1) { let d = Math.atan2(l.V.x, l.V.z) - pl.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); pl.yaw += d * Math.min(1, dt * 6); }
    const fwd = -(u.x * Math.sin(pl.yaw) + u.z * Math.cos(pl.yaw)), side = -(u.x * Math.cos(pl.yaw) - u.z * Math.sin(pl.yaw)), up = -u.y;
    pl.hangPose(dt, G, Math.atan2(fwd, up), -Math.atan2(side, up)); this.place(l);
  }

  // ----- hooks -----
  here() { return this.G.level === 'sway'; }
  burn(l) { const G = this.G;
    if (l.snag) { l.snag = null; l.L = Math.max(l.min, l.L - l.step); l.V.set(0, 0, 0); sfx('brazier'); burst(l.T.clone(), { n: 30, color: 0xff8a3a, speed: 5, life: 0.7, size: 0.45 }); G.hintOnce('sway-free', 'Burnt free of the thorns: it swings now.', 6); if (this.thornBush) this.thornBush.scale.setScalar(0.6); this.look(l); return; }
    if (l.L - l.step < l.min - 1e-3) { G.hintOnce('sway-min', 'Burnt as short as it will go.', 5); sfx('clang'); return; }
    l.L -= l.step; l.lit = 1.2; l.regT = 0; sfx('brazier'); burst(l.T.clone(), { n: 24, color: 0xff8a3a, speed: 4, life: 0.6, size: 0.4 }); this.look(l);
    G.hintOnce('sway-burn', 'Fire burns a liana shorter, from its tip.', 6); }
  grow(l) { const G = this.G; if (l.snag) { G.hintOnce('sway-snag-wet', 'Water only soaks the thorns. Its tip is caught: burn it free.', 6); return; }
    if (l.L + l.step > l.max + 1e-3) { G.hintOnce('sway-max', 'It will grow no longer.', 5); return; }
    l.L += l.step; sfx('splash'); burst(l.T.clone(), { n: 24, color: 0x8ad05a, speed: 3, life: 0.6, size: 0.4 }); this.look(l); G.hintOnce('sway-grow', 'Water grows a liana longer.', 6); }
  fireAt(pos, r) { if (!this.here()) return false; const G = this.G, S = G.state.sway;
    for (const l of this.lamps) if (!S.lamps[l.i] && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    const on = G.player.standingOn?.sway, mine = (l) => l === on && !l.basket; /* not the plank under your feet (a spell starts right by it); a basket's ropes, yes */
    let best = null, bd = 1e9; for (const l of this.lianas) if (l !== this.cur && !mine(l) && this.hit(l, pos, r)) { const d = this.near(l, pos, new THREE.Vector3()); if (d < bd) { bd = d; best = l; } }
    if (best) { this.burn(best); return true; } return false; }
  waterAt(pos, r) { if (!this.here()) return false; let best = null, bd = 1e9; const on = this.G.player.standingOn?.sway;
    for (const l of this.lianas) if (l !== this.cur && !(l === on && !l.basket) && this.hit(l, pos, r + 0.3)) { const d = this.near(l, pos, new THREE.Vector3()); if (d < bd) { bd = d; best = l; } }
    if (best) { this.grow(best); return true; } return false; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const G = this.G, p = pl.pos;
    if (this.cur) { this.cur.V.x += f.x * GUST_V * 0.8; this.cur.V.z += f.z * GUST_V * 0.8; return; }
    const on = pl.standingOn?.sway; if (on && on.basket) { on.V.x += f.x * GUST_V; on.V.z += f.z * GUST_V; burst(on.T.clone(), { n: 14, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.4 }); G.hintOnce('sway-basket-gust', 'The wind swings the basket the way you face.', 6); return; }
    let best = null, bd = 1e9; const chest = new THREE.Vector3(p.x, p.y + 1, p.z);
    for (const l of this.lianas) { if (l.fixed) continue; const q = new THREE.Vector3(); this.near(l, chest, q); const dx = q.x - p.x, dz = q.z - p.z, d = Math.hypot(dx, dz);
      if (d < 11 && d < bd && Math.abs(q.y - chest.y) < 5 && (d < 2 || (dx * f.x + dz * f.z) / d > 0.5)) { bd = d; best = l; } }
    const l = best; if (!l) return; if (l.snag) { G.hintOnce('sway-snag', 'Its tip is caught in the thorns, so it cannot swing. Burn it free.', 7); return; }
    l.V.x += f.x * GUST_V; l.V.z += f.z * GUST_V; burst(l.T.clone(), { n: 14, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.4, flat: true }); G.hintOnce('sway-gust', 'The wind swings a liana away from you; it swings back.', 6); }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.sway;
    const near = (q, r, dy = 20) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < dy, on = G.player.standingOn?.sway;
    const up = (q) => Math.max(0, Math.atan2(Math.abs(q.y - p.y - 1), Math.hypot(q.x - p.x, q.z - p.z)) - 0.45) * 1.4; // a liana hangs high: its steepness is not held against it
    const mine = () => { const f = G.player.facing(); return new THREE.Vector3(p.x + f.x * 0.9, p.y + 2.6, p.z + f.z * 0.9); }; // the basket you stand in: its ropes over your head
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && near(l.lamp.top, 30, 16)) consider(l.lamp.top.clone(), 0.5 + up(l.lamp.top));
      if (on && on.basket && on.L - on.step >= on.min - 1e-3) consider(mine(), 0.7);
      for (const l of this.lianas) { if (l === this.cur || l === on) continue; const a = l.snag ? l.snag.clone().setY(l.snag.y + 0.4) : l.body ? l.T.clone().setY(l.T.y - 0.3) : l.T.clone(); if (near(a, 24) && (l.snag || l.L - l.step >= l.min - 1e-3)) consider(a, (l.mark ? 0.6 : l.snag ? 0.3 : 0.02) + up(a)); } } /* a plain liana loses to a foe in front */
    if (k === 'tide' || k === 'water') { if (on && on.basket && on.L + on.step <= on.max + 1e-3) consider(mine(), 0.7);
      for (const l of this.lianas) { if (l === this.cur || l === on || l.snag || l.L + l.step > l.max + 1e-3) continue; const a = l.body ? l.T.clone().setY(l.T.y - 0.3) : l.T.clone(); if (near(a, 22)) consider(a, 0.02 + up(a)); } } }
  // a splash stops at a rope, a basket or a plank (and then waters it)
  solidHit(pos) { if (!this.here()) return false; for (const l of this.lianas) { if (l === this.cur) continue; const q = new THREE.Vector3(); if (this.near(l, pos, q) < 0.6 && q.distanceTo(l.T) < 3) return true; /* near its tip only: a splash flies past the rest of a rope */ if (l.body && pos.distanceTo(v4.copy(l.T).setY(l.T.y - (l.basket ? 0.8 : 0.4))) < (l.basket ? 1.7 : 1.4)) return true; } return false; }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.sway, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xa8f08a, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a lantern is lit', `${n} of 3`, 'Its glow finds the heart'); G.ui.objective(`Light the three canopy lanterns of Swaybough &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three are lit', 'The Bough Heart stirs', 'Go to the heart'); G.ui.objective('The Bough Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.sway; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  // every liana back as it was laid out (the playtest uses this)
  reset() { if (this.cur) this.letGo(false); for (const l of this.lianas) { l.L = l.Lc = l.init.L; l.snag = l.init.snag ? l.init.snag.clone() : null; l.T.copy(l.A).setY(l.A.y - l.L); l.V.set(0, 0, 0); this.look(l); this.place(l); } if (this.thornBush) this.thornBush.scale.setScalar(1); }
  // true when p is too close to something laid out (the scatter keeps off)
  clear(p, r) { const near = (q, d) => q && Math.hypot(p.x - q.x, p.z - q.z) < d + r;
    if (near(this.ash, 30) || near(this.kingAt, 14) || near(this.Lp(SW.heart.x, SW.heart.z), 6) || near(this.pimHut, 18)) return true;
    if (this.eN && Math.abs(p.x - this.eN.x) < 9 + r && p.z < this.eN.z + 12 + r) return true;
    if (this.eW && Math.abs(p.z - this.eW.z) < 8 + r && p.x < this.eW.x + 10 + r) return true;
    return Math.hypot(p.x - this.isl.cx, p.z - (this.isl.cz + 38 * this.isl.S)) < 12 + r; }
  // Pim's planks all level with his bridge
  pimLevel() { return this.planks.every((l) => Math.abs(l.pf.top - this.pimY) < 0.15 && Math.abs(l.Lc - l.L) < 0.01); }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); if (!this.here()) { if (this.cur) this.letGo(false); return; }
    const S = G.state.sway, pl = G.player, p = pl.pos;
    if (pl.grounded) this.chain = 0;
    for (const l of this.lianas) { l.cool -= dt;
      if (l !== this.cur) this.step(l, dt);
      if (l.regrow && l.L < l.L0 - 0.01 && (l.regT += dt) > l.regrow) { l.L = l.L0; l.regT = 0; burst(l.T.clone(), { n: 20, color: 0x8ad05a, speed: 3, life: 0.6, size: 0.4 }); this.look(l); }
      if (l.lit > 0) { l.lit -= dt; l.glow.scale.setScalar(Math.max(0.01, l.lit * 2)); if (Math.random() < dt * 12) spawn(l.T, { x: 0, y: 1.5, z: 0 }, { color: 0xff8a3a, life: 0.5, size: 0.35 }); } else l.glow.scale.setScalar(l.mark ? 1.6 + Math.sin(this.t * 12) * 0.5 : 0.01);
      if (l !== this.cur) this.place(l); }
    this.leaves();
    // catching hold: your hands come within GRAB_R of a free liana's rope, below its bough
    if (!this.cur && !pl.grounded && !G.ray?.riding && (pl.airT || 0) > 0.1) { const H = v5.set(p.x, p.y + HANDS - 0.25, p.z), hy = H.y, hx = H.x, hz = H.z; let best = null, bd = GRAB_R, bdA = 0;
      for (const l of this.lianas) { if (l.snag || l.basket || l.fixed || l.cool > 0) continue; const q = new THREE.Vector3(), d = this.near(l, v4.set(hx, hy, hz), q), dA = q.distanceTo(l.A); if (d < bd && dA > 2.0) { bd = d; best = l; bdA = dA; } }
      if (best) this.grab(best, bdA); }
    if (!S.pim && this.planks && this.pimLevel()) { S.pim = 1; sfx('chime'); burst(this.planks[1].T.clone(), { n: 40, color: 0xffe0a0, speed: 5, life: 0.8, size: 0.45 }); G.save(); }
    // words when you first come near each puzzle
    const near = (q, r, dy = 10) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.lianas.some((l) => !l.fixed && !l.basket && near(l.T, 7))) G.hintOnce('sway-vine', 'A liana. Jump into it to catch hold, then swing.', 9);
    if (!S.lamps[0] && near(this.lianaE.T, 12, 14)) G.hintOnce('sway-east', 'Burnt short: its tip is out of reach. Water grows a liana.', 10);
    if (!S.lamps[1] && near(this.basket.T, 9)) G.hintOnce('sway-north', 'A basket on a liana. Fire burns a liana shorter and lifts it; water lowers it.', 10);
    if (!S.lamps[2] && near(this.eW, 9)) G.hintOnce('sway-west', 'Three lianas under the Bough Bridge. The first is caught in the thorns; the second is burnt short.', 10);
    if (!S.pim && this.planks && near(this.planks[1].T, 8)) G.hintOnce('sway-pim', 'Pim\'s planks hang at the wrong heights. Water lowers a plank, fire raises it.', 9);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
