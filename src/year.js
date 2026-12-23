// Yearwood, the seventeenth world: a wood where every spell is a season. Cast at a season stone and the year turns for the
// whole isle, in a wave out from that stone: Tide brings spring (rain; the river and pond run high; lily pads cross the river),
// Ember summer (river and pond run dry; the sunflowers stand tall, their heads are steps), Gale autumn (the water runs, leaves
// fall, and a wind stone sends a wind the way it faces, which carries a glider), Terra winter (snow; river, pond and falls
// freeze: the ice is ground, the frozen falls are ledges up the mesa). Fire does not catch in spring rain or winter snow.
// Deep water sweeps you back to the bank. Three beacons wake the Year Heart: north at the bottom of the pond (dry it), east on
// the falls mesa (climb the frozen falls, then summer at the stone up top), west on the islet yearW (climb the summer
// sunflowers to the top of the wall, set autumn at its wind stone and ride the wind across; the islet's own stone blows home).
// The old oak's hollow holds a heart blossom: only the autumn leaf pile at its foot throws you up there.
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, YR } from './world.js';
import { clump, leafMat } from './flora.js';
import { patchLit, SEASON } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';
import { LOOK } from './levels.js';

const WAVE_V = 70, WIND = 11, FEAT_T = 15, BOUNCE = 23;
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3();
// what each season looks like: the ground and grass tint, the sky (asleep, awake) and the weather
export const SEA = {
  spring: { name: 'Spring', spell: 'Tide', col: 0x8ae070, tint: [0x86d068, 0.25], weather: 'rain', canopy: [0x9ae070], scale: 0.8, line: 'Spring. Rain, and the river runs high. Lily pads float on it.',
    top: [0x1a2420, 0x5aa0e0], hor: [0x3a4440, 0xe0f0e0], fog: [0x343c38, 0xc8dcd0], sun: [0x8a9088, 0xfff4e0], hemi: [0x404a44, 0xd8f0dc], sea: [0x26302c, 0x78b8a8] },
  summer: { name: 'Summer', spell: 'Ember', col: 0xffd040, tint: [0xd8c060, 0.4], weather: 'pollen', canopy: [0x4a9a3a], scale: 1, line: 'Summer. The river and the pond run dry, and the sunflowers stand tall.',
    top: [0x1c2028, 0x3a8ae8], hor: [0x40403a, 0xfff0c8], fog: [0x3a3a34, 0xf0e8c8], sun: [0x9a9488, 0xfff0c0], hemi: [0x48483e, 0xfff4d8], sea: [0x2a2e2c, 0x88c8d8] },
  autumn: { name: 'Autumn', spell: 'Gale', col: 0xff8a3a, tint: [0xd07a38, 0.55], weather: 'leaves', canopy: [0xe07a2a, 0xd8a030, 0xc84a2a], scale: 0.95, line: 'Autumn. The leaves fall, and a stone with an arrow sends its wind the way it faces.',
    top: [0x201c20, 0x6a78c0], hor: [0x403a34, 0xf8d0a0], fog: [0x3a3430, 0xe8c8a8], sun: [0x9a8a80, 0xffd8a0], hemi: [0x4a4038, 0xf0dcc0], sea: [0x2c2a28, 0xa89878] },
  winter: { name: 'Winter', spell: 'Terra', col: 0xbfe4ff, tint: [0xf0f4fa, 0.78], weather: 'snow', canopy: [0xe8f0f8], scale: 0.01, line: 'Winter. River, pond and falls freeze hard enough to walk on.',
    top: [0x1a1e28, 0x6a8ac8], hor: [0x3a3e48, 0xe8eef8], fog: [0x383c46, 0xdce4f0], sun: [0x8a8e98, 0xf0f4ff], hemi: [0x40444e, 0xe8f0ff], sea: [0x282c34, 0xa0b0c8] },
};
const SPELL_SEA = { fire: 'summer', ember: 'summer', water: 'spring', tide: 'spring', gale: 'autumn', wind: 'autumn', terra: 'winter' };
const ORDER = ['spring', 'summer', 'autumn', 'winter'];
const wet = (s) => s === 'spring' || s === 'autumn';

export class Year {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.year = st.year || {}; const S = st.year; S.lamps = S.lamps || [0, 0, 0]; if (!SEA[S.season]) { S.season = 'winter'; S.from = -1; }
    this.t = 0; this.stones = []; this.lamps = []; this.flowers = []; this.lilies = []; this.trees = []; this.segs = []; this.ledges = []; this.objs = []; this.onSeason = []; this.seenAt = {}; this.wave = null; this.rings = [];
    this.isl = ISLANDS.find((i) => i.id === 'year'); this.safe = P('year', 0, 30);
    const lv = this.lv = (o) => { o.userData.level = 'year'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.stoneM = L(0x9a9488); this.darkM = L(0x5a5048); this.barkM = L(0x6a4a30); this.woodM = L(0x7a5a3a); this.mossM = L(0x6a8a4a);
    this.waterM = L(0x4a8ab8, { transparent: true, opacity: 0.78, flatShading: false }); this.iceM = L(0xd8ecff, { transparent: true, opacity: 0.86 }); this.lilyM = L(0x5aa040);
    const snap = this.snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; }, cy = this.isl.cy, W = (lx, lz, y) => { const p = P('year', lx, lz); p.y = cy + y; return p; };
    // ----- the river: segments of 10 from x0, each with water and ice; it pours off the west edge -----
    for (let i = 0; i < 8; i++) { const xa = Math.max(-40, YR.x0 + i * 10), xb = Math.min(YR.x1 + 0.6, YR.x0 + i * 10 + 10); if (xb <= xa) continue;
      const a = W(xa, YR.z - 3.95, YR.water), b = W(xb, YR.z + 3.95, YR.water), w = new THREE.Mesh(new THREE.PlaneGeometry(b.x - a.x + 0.2, b.z - a.z), this.waterM); w.rotation.x = -Math.PI / 2; w.position.set((a.x + b.x) / 2, a.y, (a.z + b.z) / 2); lv(w);
      const ia = W(xa, YR.z - 4.05, YR.iceY), ib = W(xb, YR.z + 4.05, YR.iceY), ice = new THREE.Mesh(new THREE.BoxGeometry(ib.x - ia.x + 0.2, 0.3, ib.z - ia.z), this.iceM); ice.position.set((ia.x + ib.x) / 2, ia.y - 0.15, (ia.z + ib.z) / 2); lv(ice);
      const g = { kind: 'seg', i, pos: w.position.clone(), water: w, ice, wk: 1, ik: 0, bed: cy + YR.base - YR.deep + 0.15 }; this.segs.push(g); this.objs.push(g); }
    this.mouth = W(-41.5, YR.z, YR.water);
    // ----- the pond: water, ice and a beacon on the bottom -----
    { const c = W(YR.pond.x, YR.pond.z, YR.water), rw = (YR.pond.r + 1.66) * this.isl.S, ri = (YR.pond.r + 1.76) * this.isl.S;
      const w = new THREE.Mesh(new THREE.CircleGeometry(rw, 32), this.waterM); w.rotation.x = -Math.PI / 2; w.position.copy(c); lv(w);
      const ice = new THREE.Mesh(new THREE.CylinderGeometry(ri, ri, 0.3, 32), this.iceM); ice.position.copy(c).setY(cy + YR.iceY - 0.15); lv(ice);
      this.pond = { kind: 'pond', pos: c.clone(), water: w, ice, wk: 1, ik: 0, bed: cy + YR.base - YR.pond.deep + 0.15 }; this.objs.push(this.pond);
      this.lamp(0, W(YR.pond.x, YR.pond.z, YR.base - YR.pond.deep), 'pond'); }
    // ----- the falls: off the mesa's west face into the head of the river; frozen, they are ledges up the cliff -----
    { const top = YR.base + YR.mesa.h, foot = YR.water, h = top - foot, x = YR.mesa.x - YR.mesa.r - 0.6, c = W(x, YR.z, foot + h / 2);
      const cv = document.createElement('canvas'); cv.width = 32; cv.height = 128; const cx = cv.getContext('2d'); cx.fillStyle = '#5a9ad0'; cx.fillRect(0, 0, 32, 128);
      for (let k = 0; k < 40; k++) { cx.fillStyle = `rgba(230,245,255,${0.25 + Math.random() * 0.4})`; cx.fillRect(Math.random() * 32, Math.random() * 128, 1 + Math.random() * 2, 8 + Math.random() * 24); }
      const tex = new THREE.CanvasTexture(cv); tex.wrapS = tex.wrapT = THREE.RepeatWrapping; tex.repeat.set(1, 2); tex.colorSpace = THREE.SRGBColorSpace;
      const fm = patchLit(new THREE.MeshLambertMaterial({ map: tex, transparent: true, opacity: 0.85, side: THREE.DoubleSide, emissive: 0x16324a })); this.fallTex = tex;
      const sheet = new THREE.Mesh(new THREE.PlaneGeometry(3.2 * this.isl.S, h), fm); sheet.position.copy(c); sheet.rotation.y = Math.PI / 2; lv(sheet);
      const frozen = lv(new THREE.Group()); frozen.position.set(c.x - 0.3, cy + top, c.z); for (let k = 0; k < 6; k++) { const ch = h * (0.6 + Math.random() * 0.4), m = new THREE.Mesh(new THREE.CylinderGeometry(0.7, 0.3, ch, 5), this.iceM); m.position.set(0, -ch / 2, -2 + k * 0.8); frozen.add(m); } // icicles grow down from the lip
      const pool = W(YR.mesa.x, YR.mesa.z, top + 0.05), spring = new THREE.Mesh(new THREE.CircleGeometry(2.6, 18), this.waterM); spring.rotation.x = -Math.PI / 2; spring.position.copy(pool); lv(spring);
      this.falls = { kind: 'falls', pos: c.clone(), sheet, frozen, spring, k: 1, fk: 0, top: cy + top, foot: cy + foot }; this.objs.push(this.falls);
      [[-0.9, 4.15], [0.9, 6.55], [-0.9, 8.95], [0.9, 11.35], [-0.9, 13.75]].forEach(([z, y], i) => { const p = W(YR.mesa.x - YR.mesa.r - 2.3, YR.z + z, y), m = new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.0, 0.45, 7), this.iceM); m.position.copy(p).setY(p.y - 0.22); lv(m);
        const pf = { x: p.x, z: p.z, r: 1.4, top: p.y, bottom: p.y - 0.4, solid: false }; G.platforms.push(pf); this.ledges.push({ m, pf, i }); });
      this.lamp(1, snap(P('year', YR.mesa.x + 2, YR.mesa.z + 4)), 'fire');
      const mc = P('year', YR.mesa.x, YR.mesa.z), wc = P('year', YR.wall.x, YR.wall.z); colliders.push({ x: mc.x, z: mc.z, r: (YR.mesa.r + 1.2) * this.isl.S - 0.45, top: cy + top - 0.3 }, { x: wc.x, z: wc.z, r: (YR.wall.r + 1.2) * this.isl.S - 0.45, top: cy + YR.base + YR.wall.h - 0.3 }); } // the cliffs
    // ----- the season stones -----
    this.stone(snap(P('year', 6, 26)), 0); // the meadow, by the landing
    this.stone(snap(P('year', 10, -22)), 0); // the pond
    this.stone(snap(P('year', YR.mesa.x, YR.mesa.z - 4)), -Math.PI / 2); // on the falls mesa
    this.stone(snap(P('year', YR.wall.x, YR.wall.z)), -Math.PI / 2, { wind: true }); // on top of the sunflower wall: its wind blows west
    { const isl = ISLANDS.find((i) => i.id === 'yearW'), Wc = this.wIslet = snap(new THREE.Vector3(isl.cx, isl.cy + 4, isl.cz));
      this.stone(snap(Wc.clone().add(v3.set(-1, 0, -3.5))), Math.PI / 2, { wind: true }); // the islet's: blows east, home
      this.lamp(2, snap(Wc.clone().add(v3.set(-3, 0, 3))), 'fire'); }
    this.stone(snap(P('year', 22, 24)), 0); // by the Frostbark's glade
    // ----- the sunflowers up the east face of the wall: tall in summer, their heads are steps -----
    { const wx = YR.wall.x, wz = YR.wall.z; [[-0.45, 9.2, 2.4], [-0.15, 8.8, 4.8], [0.15, 8.4, 7.2], [0.45, 7.9, 9.6]].forEach(([a, r, h]) => this.flower(snap(P('year', wx + Math.cos(a) * r, wz + Math.sin(a) * r)), h)); }
    // ----- lily pads across the river in spring -----
    for (const x of [-14, 8]) for (const dz of [-2.4, 0, 2.4]) this.lily(W(x + dz * 0.3, YR.z + dz, YR.water + 0.12));
    // ----- the old oak: its hollow holds a heart blossom, and only the autumn leaf pile throws you up there -----
    { const O = snap(P('year', -16, 26)), H = 7.5; this.oakC = O.clone(); const g = lv(new THREE.Group()); g.position.copy(O);
      const low = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 2.1, H - 0.2, 9), this.barkM); low.position.y = (H - 0.2) / 2; g.add(low);
      for (let k = 0; k < 3; k++) { const a = k / 3 * 6.283 + 0.5, p = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.3, 2.6, 5), this.barkM); p.position.set(Math.cos(a) * 1.25, H + 1.1, Math.sin(a) * 1.25); g.add(p); }
      const up = new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.45, 4, 9), this.barkM); up.position.y = H + 4.3; g.add(up);
      const floor = new THREE.Mesh(new THREE.CylinderGeometry(1.4, 1.4, 0.25, 9), this.darkM); floor.position.y = H - 0.1; g.add(floor);
      const om = leafMat({ color: 0x4a9a3a }), crown = new THREE.Group(); crown.position.y = H + 6.5; g.add(crown); for (let k = 0; k < 5; k++) { const m = new THREE.Mesh(clump(420, 0.13), om); m.scale.setScalar(3 + (k % 3) * 0.4); m.castShadow = true; const a = k / 5 * 6.283; m.position.set(Math.cos(a) * 2.4, k % 2, Math.sin(a) * 2.4); crown.add(m); }
      const ob = new THREE.Group(); crown.add(ob); this.objs.push({ kind: 'tree', pos: O.clone(), crown, mat: om, bloom: ob, k: 1, pick: 0.4, col: new THREE.Color(0x4a9a3a) });
      colliders.push({ x: O.x, z: O.z, r: 1.7, top: O.y + H - 0.4 }, { x: O.x, z: O.z, r: 1.5, bottom: O.y + H + 2.4, top: O.y + H + 6.4 });
      G.platforms.push({ x: O.x, z: O.z, r: 1.6, top: O.y + H, bottom: O.y + H - 0.4, solid: true });
      this.pile = this.pileAt(snap(P('year', -16, 26 + 2.4)));
      const Q = G.quests, bp = O.clone().setY(O.y + H); Q.blossoms['year-oak'] = new Blossom('year-oak', 'year', bp.clone().setY(bp.y + 1.3), s); Q.summits.push(new Summit('year-oak', bp, 1.6)); Q.all = Object.values(Q.blossoms); }
    // ----- the heart, the wood, foes -----
    this.heart = new Heart(P('year', 0, 4), s, 1); this.heart.mat.color.setHex(0xe0c070);
    const R = mulberry(3079), keep = [[0, 40], [0, 4], [6, 26], [10, -22], [-16, 26], [22, 24], [18, 16], [-4, 38], [4, 38], [-8, 36], [8, 36]];
    for (let i = 0; i < 160 && this.trees.length < 42; i++) { const a = R() * 6.283, dd = 8 + R() * 28, lx = Math.cos(a) * dd, lz = Math.sin(a) * dd;
      if (keep.some(([x, z]) => Math.hypot(lx - x, lz - z) < 7) || Math.abs(lz - YR.z) < 7 || Math.hypot(lx - YR.pond.x, lz - YR.pond.z) < 13 || Math.hypot(lx - YR.mesa.x, lz - YR.mesa.z) < 11 || Math.hypot(lx - YR.wall.x, lz - YR.wall.z) < 12 || Math.hypot(lx - 18, lz - 16) < 10) continue;
      this.tree(snap(P('year', lx, lz)), R); }
    const foes = [[14, 30, 0], [-10, 12, 0], [-20, -22, 1], [16, -22, 0], [-26, 26, 0], [20, 2, 1]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('year', x, z, 3), s, 'year') : new Gloomling(P('year', x, z), s, 'year'); g.obj.userData.level = 'year'; return g; });
    G.gloomlings.push(...foes);
  }
  // ----- parts -----
  // a season stone, its face toward yaw; o.wind: it carries an arrow, and in autumn its wind blows that way
  stone(base, yaw, o = {}) { const g = this.lv(new THREE.Group()); g.position.copy(base); g.rotation.y = yaw; const i = this.stones.length;
    const body = new THREE.Mesh(new THREE.BoxGeometry(1.5, 3.0, 0.9), this.stoneM); body.position.y = 1.4; g.add(body);
    const cap = new THREE.Mesh(new THREE.CylinderGeometry(0.2, 0.95, 0.7, 4), this.darkM); cap.position.y = 3.2; cap.rotation.y = Math.PI / 4; g.add(cap);
    const glyphs = ORDER.map((k, j) => { const m = new THREE.Mesh(new THREE.CircleGeometry(0.2, 10), new THREE.MeshBasicMaterial({ color: SEA[k].col })); const a = j * Math.PI / 2 + Math.PI / 2; m.position.set(Math.cos(a) * 0.38, 2.1 + Math.sin(a) * 0.38, 0.46); g.add(m); return m; });
    if (o.wind) { const ar = new THREE.Mesh(new THREE.ConeGeometry(0.28, 0.8, 4), new THREE.MeshBasicMaterial({ color: SEA.autumn.col })); ar.rotation.x = Math.PI / 2; ar.position.set(0, 0.9, 0.5); g.add(ar); }
    const gem = glowSprite(0xffffff, 1.6, 0.7); gem.position.y = 3.8; g.add(gem);
    colliders.push({ x: base.x, z: base.z, r: 0.95, top: base.y + 3.4 });
    this.stones.push({ i, pos: base.clone(), c: base.clone().setY(base.y + 1.8), dir: new THREE.Vector3(Math.sin(yaw), 0, Math.cos(yaw)), wind: !!o.wind, g, glyphs, gem }); }
  lamp(i, pos, how) { const b = new Brazier('year' + i, pos, this.G.scene); b.obj.userData.level = 'year'; this.lamps[i] = { i, pos: pos.clone(), how, lamp: b }; }
  flower(base, h, keep = true) { const g = this.lv(new THREE.Group()); g.position.copy(base); // keep: one of the wall's (the dungeon's are not)
    const stem = new THREE.Mesh(new THREE.CylinderGeometry(0.14, 0.22, 1, 6), patchLit(new THREE.MeshLambertMaterial({ color: 0x5a8a3a, flatShading: true }))); stem.position.y = 0.5; g.add(stem);
    const head = new THREE.Group(); g.add(head); const petals = patchLit(new THREE.MeshLambertMaterial({ color: 0xffc830, flatShading: true, side: THREE.DoubleSide }));
    const disc = new THREE.Mesh(new THREE.CylinderGeometry(0.75, 0.6, 0.3, 12), patchLit(new THREE.MeshLambertMaterial({ color: 0x6a4020, flatShading: true }))); head.add(disc);
    for (let k = 0; k < 12; k++) { const a = k / 12 * 6.283, p = new THREE.Mesh(new THREE.BoxGeometry(0.55, 0.06, 0.3), petals); p.position.set(Math.cos(a) * 1.0, 0.05, Math.sin(a) * 1.0); p.rotation.y = -a; head.add(p); }
    const leaf = new THREE.Mesh(new THREE.SphereGeometry(0.5, 6, 4), stem.material); leaf.scale.set(1.4, 0.15, 0.6); leaf.position.set(0.5, 0.4, 0); g.add(leaf);
    const pf = { x: base.x, z: base.z, r: 1.5, top: base.y + h, bottom: base.y + h - 0.4, solid: false }; this.G.platforms.push(pf);
    const f = { kind: 'flower', pos: base.clone(), g, stem, head, petals, leaf, h, k: 0.4, pf }; if (keep) this.flowers.push(f); this.objs.push(f); return f; }
  // an autumn leaf pile: in autumn it throws you up
  pileAt(pos) { const pm = this.lv(new THREE.Group()); pm.position.copy(pos); const L = (c) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true }));
    for (let k = 0; k < 14; k++) { const m = new THREE.Mesh(new THREE.IcosahedronGeometry(0.5 + Math.random() * 0.3, 0), L([0xe07a2a, 0xd8a030, 0xc84a2a][k % 3])); m.position.set((Math.random() - 0.5) * 2.4, 0.25 + Math.random() * 0.3, (Math.random() - 0.5) * 2.4); m.scale.y = 0.55; pm.add(m); }
    const o = { kind: 'pile', pos: pos.clone(), m: pm, k: 0, pf: { x: pos.x, z: pos.z, r: 1.7, top: pos.y + 0.35, bottom: pos.y - 0.05, solid: false, bounce: BOUNCE } }; this.G.platforms.push(o.pf); this.objs.push(o); return o; }
  lily(at) { const m = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.5, 0.12, 12, 1, false, 0.3, 5.8), this.lilyM); m.position.copy(at); this.lv(m);
    const fl = new THREE.Mesh(new THREE.IcosahedronGeometry(0.28, 0), new THREE.MeshBasicMaterial({ color: 0xffb0d0 })); fl.position.set(0.5, 0.2, 0.3); m.add(fl);
    const pf = { x: at.x, z: at.z, r: 1.5, top: at.y + 0.06, bottom: at.y - 0.34, solid: false }; this.G.platforms.push(pf);
    const l = { kind: 'lily', pos: at.clone(), m, k: 0, pf }; this.lilies.push(l); this.objs.push(l); }
  tree(base, R) { const g = this.lv(new THREE.Group()); g.position.copy(base); g.rotation.y = R() * 6.283; const h = 3.4 + R() * 2;
    const tr = new THREE.Mesh(new THREE.CylinderGeometry(0.28, 0.45, h, 6), this.barkM); tr.position.y = h / 2; g.add(tr);
    for (let k = 0; k < 3; k++) { const b = new THREE.Mesh(new THREE.CylinderGeometry(0.06, 0.12, 1.8, 4), this.barkM), a = k / 3 * 6.283; b.position.set(Math.cos(a) * 0.5, h - 0.2, Math.sin(a) * 0.5); b.rotation.set(Math.sin(a) * 0.7, 0, -Math.cos(a) * 0.7); g.add(b); }
    const mat = leafMat({ color: 0x4a9a3a }), crown = new THREE.Group(); crown.position.y = h + 0.6; g.add(crown);
    for (let k = 0; k < 3; k++) { const m = new THREE.Mesh(clump(170, 0.21), mat); m.scale.setScalar(1.45 + R() * 0.6); m.castShadow = true; m.position.set((R() - 0.5) * 1.6, R() * 0.8, (R() - 0.5) * 1.6); crown.add(m); }
    const bloom = new THREE.Group(); crown.add(bloom); const pink = new THREE.MeshBasicMaterial({ color: 0xffc0d8 }); for (let k = 0; k < 7; k++) { const m = new THREE.Mesh(new THREE.IcosahedronGeometry(0.16, 0), pink); m.position.set((R() - 0.5) * 2.6, (R() - 0.2) * 1.4, (R() - 0.5) * 2.6); bloom.add(m); }
    colliders.push({ x: base.x, z: base.z, r: 0.55 });
    const t = { kind: 'tree', pos: base.clone(), crown, mat, bloom, k: 1, pick: R(), col: new THREE.Color(0x4a9a3a) }; this.trees.push(t); this.objs.push(t); }
  // ----- the year -----
  get season() { return this.G.state.year.season; }
  stoneOf(i) { return this.stones[i] || null; }
  // the wind of autumn blows from the stone that brought it, if that stone has an arrow
  windStone() { const S = this.G.state.year, st = this.stones[S.from]; return S.season === 'autumn' && st?.wind ? st : null; }
  canBurn(l) { const s = this.season; if (s === 'spring' || s === 'winter') return false; if (l.how === 'pond' && wet(this.pond.sea)) return false; return true; }
  tintOf(sea) { const d = SEA[sea], c = new THREE.Color(d.tint[0]); return new THREE.Vector4(c.r, c.g, c.b, d.tint[1]); }
  look(sea) { const d = SEA[sea]; Object.assign(LOOK.year, { top: d.top, hor: d.hor, fog: d.fog, sun: d.sun, hemi: d.hemi, sea: d.sea, weather: d.weather }); }
  // turn the year: `from` is a stone, or a point (the Frostbark), or nothing (quiet, on load)
  setSeason(sea, from, quiet) { const G = this.G, S = G.state.year, prev = S.season; S.season = sea; S.from = from?.i ?? -1; this.look(sea);
    const c = from ? (from.pos || from).clone() : P('year', 0, 0); SEASON.from.value.copy(quiet ? this.tintOf(sea) : SEASON.to.value); SEASON.to.value.copy(this.tintOf(sea));
    if (quiet) { this.wave = null; SEASON.wave.value.set(c.x, c.z, 1e9); for (const o of this.objs) { o.sea = sea; this.snapObj(o); } this.flags(); return; }
    this.wave = { c, r: 0 }; SEASON.wave.value.set(c.x, c.z, 0); const d = SEA[sea];
    sfx({ spring: 'splash', summer: 'brazier', autumn: 'windmill', winter: 'ice' }[sea]); sfx('chime'); rumble(0.4, 0.4, 200); G.shake?.(0.15);
    burst(c.clone().setY(c.y + 2), { n: 50, color: d.col, speed: 9, life: 1.0, size: 0.5, up: 2 });
    const ring = new THREE.Mesh(new THREE.RingGeometry(0.85, 1, 48), new THREE.MeshBasicMaterial({ color: d.col, transparent: true, opacity: 0.8, side: THREE.DoubleSide, depthWrite: false })); ring.rotation.x = -Math.PI / 2; ring.position.copy(c).setY(c.y + 0.3); ring.userData.level = 'year'; G.scene.add(ring); this.rings.push(ring);
    if (G.level === 'year') { if (!G.state.seen['year-' + sea]) G.hintOnce('year-' + sea, d.line, 7); else G.ui.hint(d.name, 1.5); }
    this.seenAt[sea] = G.time; const ts = ORDER.map((k) => this.seenAt[k]); if (ts.every((x) => x !== undefined) && Math.max(...ts) - Math.min(...ts) <= FEAT_T) this.fourAt = G.time;
    for (const f of this.onSeason) f(sea, prev, c); G.save(); }
  reached(p) { const w = this.wave; return !w || Math.hypot(p.x - w.c.x, p.z - w.c.z) <= w.r; }
  flags() { for (const g of this.segs) YR.ice[g.i] = g.sea === 'winter'; YR.pondIce = this.pond.sea === 'winter'; }
  // where each thing should end up in its season
  goal(o) { const s = o.sea; switch (o.kind) {
    case 'seg': case 'pond': return { wk: wet(s) ? 1 : 0, ik: s === 'winter' ? 1 : 0 };
    case 'falls': return { k: wet(s) ? 1 : s === 'summer' ? 0.15 : 0, fk: s === 'winter' ? 1 : 0 };
    case 'flower': return { k: o.choked ? 0.12 : { spring: 0.25, summer: 1, autumn: 0.7, winter: 0.3 }[s] }; // a flower under thorns cannot grow
    case 'lily': case 'pile': return { k: (o.kind === 'lily' ? s === 'spring' : s === 'autumn') ? 1 : 0 };
    case 'tree': return { k: SEA[s].scale }; } }
  snapObj(o) { Object.assign(o, this.goal(o)); if (o.kind === 'tree') { const d = SEA[o.sea]; o.col.setHex(d.canopy[Math.floor(o.pick * d.canopy.length)]); o.mat.color.copy(o.col); } this.pose(o, 0); }
  // move each thing toward its season, and show it
  pose(o, dt) { const g = this.goal(o), r = dt ? Math.min(1, dt * 1.6) : 1, ease = (a, b) => a + (b - a) * r; const G = this.G;
    if (o.kind === 'seg' || o.kind === 'pond') { o.wk = ease(o.wk, g.wk); o.ik = ease(o.ik, g.ik); const wy = o.bed + (o.pos.y - o.bed) * o.wk; o.water.position.y = wy; o.water.visible = o.wk > 0.03; o.ice.visible = o.ik > 0.03; o.ice.scale.set(1, Math.max(0.05, o.ik), 1); }
    else if (o.kind === 'falls') { o.k = ease(o.k, g.k); o.fk = ease(o.fk, g.fk); o.sheet.visible = o.k > 0.03; o.sheet.scale.set(Math.max(0.05, o.k), 1, 1); o.spring.visible = o.sea !== 'summer'; o.frozen.visible = o.fk > 0.03; o.frozen.scale.set(1, Math.max(0.02, o.fk), 1);
      for (const L of this.ledges) { L.m.visible = o.fk > 0.03; L.m.scale.setScalar(Math.max(0.02, o.fk)); L.pf.solid = o.fk > 0.9; } }
    else if (o.kind === 'flower') { o.k = ease(o.k, g.k); const hh = o.h * o.k; o.stem.scale.y = hh; o.stem.position.y = hh / 2; o.head.position.y = hh + 0.1; o.leaf.position.y = hh * 0.35;
      const droop = o.sea === 'autumn' ? 1.1 : o.sea === 'winter' ? 1.5 : 0; o.head.rotation.z += (droop - o.head.rotation.z) * r; o.head.scale.setScalar(o.sea === 'spring' ? 0.35 : o.sea === 'winter' ? 0.5 : 1);
      o.petals.color.setHex({ spring: 0x8ad060, summer: 0xffc830, autumn: 0xb07a30, winter: 0x8a7a60 }[o.sea]); o.pf.top = o.pos.y + hh; o.pf.bottom = o.pf.top - 0.4; o.pf.solid = o.sea === 'summer' && o.k > 0.95 && !o.choked; }
    else if (o.kind === 'lily' || o.kind === 'pile') { o.k = ease(o.k, g.k); o.m.visible = o.k > 0.03; o.m.scale.setScalar(Math.max(0.03, o.k)); o.pf.solid = o.k > 0.9; }
    else if (o.kind === 'tree') { o.k = ease(o.k, g.k); o.crown.scale.setScalar(Math.max(0.01, o.k)); o.crown.visible = o.k > 0.03; o.bloom.visible = o.sea === 'spring'; const d = SEA[o.sea]; o.mat.color.lerp(v3c.setHex(d.canopy[Math.floor(o.pick * d.canopy.length)]), r); } }
  // ----- the beacons -----
  lightLamp(i) { const G = this.G, S = G.state.year, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffd080, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Yearwood &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Year Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Year Heart', 14); }
    G.save(); }
  fizzle(l) { const G = this.G; burst(l.lamp.top, { n: 14, color: 0xc8d8e8, speed: 3, life: 0.6, size: 0.4, up: 1 }); sfx('splash', 0.5);
    G.hintOnce('year-fizzle-' + (l.how === 'pond' && this.season !== 'spring' && this.season !== 'winter' ? 'pond' : this.season), l.how === 'pond' && wet(this.pond.sea) && this.season === 'autumn' ? 'The beacon is at the bottom of the pond, under the water. Dry the pond first.' : this.season === 'spring' ? 'The rain puts out every spark. Fire only catches in summer or autumn.' : 'It is too cold for anything to catch. Fire only catches in summer or autumn.', 7); }
  // ----- hooks -----
  fireAt(pos, r) { const G = this.G; if (G.level !== 'year') return false;
    for (const l of this.lamps) if (!l.lamp.lit && l.lamp.top.distanceTo(pos) < r + 1.2) { if (this.canBurn(l)) this.lightLamp(l.i); else this.fizzle(l); return true; }
    for (const st of this.stones) if (st.c.distanceTo(pos) < r + 1.4) { this.setSeason('summer', st); return true; }
    return false; }
  waterAt(pos, r) { const G = this.G; if (G.level !== 'year') return false;
    for (const st of this.stones) if (st.c.distanceTo(pos) < r + 1.4) { this.setSeason('spring', st); return true; }
    return false; }
  gust(pl, f) { const G = this.G; if (G.level !== 'year') return; const reach = G.state.evo?.gale ? 15 : 11; let best = null, bd = reach;
    for (const st of this.stones) { const dx = st.c.x - pl.pos.x, dz = st.c.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < bd && Math.abs(st.c.y - pl.pos.y - 1) < 5 && (d < 2.5 || (dx * f.x + dz * f.z) / d > 0.55)) { bd = d; best = st; } }
    if (best) this.setSeason('autumn', best); }
  terraAt(t) { const G = this.G; if (G.level !== 'year') return false;
    for (const st of this.stones) if (Math.hypot(t.x - st.c.x, t.z - st.c.z) < 2.6 && Math.abs(t.y - st.c.y) < 4) { this.setSeason('winter', st); return true; }
    return false; }
  targets(consider, wantFire, wantWater) { const G = this.G; if (G.level !== 'year') return; const pl = G.player, S = G.state.year, kind = wantFire ? 'fire' : wantWater ? 'water' : G.spells.kind, want = SPELL_SEA[kind];
    if (kind === 'fire' || kind === 'ember') for (const l of this.lamps) if (!l.lamp.lit && this.canBurn(l) && Math.abs(l.lamp.top.y - pl.pos.y) < 6) consider(l.lamp.top.clone(), 0.3);
    if (want) for (const st of this.stones) { if (want === S.season && !(want === 'autumn' && st.wind && S.from !== st.i)) continue; if (Math.abs(st.c.y - pl.pos.y - 1) < 6) consider(st.c.clone(), 0); } }
  solidHit(pos) { if (this.G.level !== 'year') return false; for (const st of this.stones) if (Math.hypot(pos.x - st.pos.x, pos.z - st.pos.z) < 1.2 && pos.y > st.pos.y - 0.2 && pos.y < st.pos.y + 3.6) return true; return false; } // a splash stops at a stone (one on a floor, too)
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  restore() { const G = this.G, S = G.state.year; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); this.setSeason(S.season, this.stones[S.from], true); }
  // ----- the frame -----
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G);
    if (this.wave) { this.wave.r += WAVE_V * dt; SEASON.wave.value.z = this.wave.r; if (this.wave.r > 420) { this.wave = null; SEASON.from.value.copy(SEASON.to.value); SEASON.wave.value.z = 1e9; } }
    for (let i = this.rings.length - 1; i >= 0; i--) { const m = this.rings[i], r = this.wave ? this.wave.r : 999; m.scale.setScalar(Math.max(1, r)); m.material.opacity = Math.max(0, 0.8 * (1 - r / 90)); if (r > 90) { G.scene.remove(m); this.rings.splice(i, 1); } }
    if (G.level !== 'year') return;
    const S = G.state.year; let changed = false;
    for (const o of this.objs) { if (o.sea !== S.season && this.reached(o.pos)) { o.sea = S.season; changed = true; } this.pose(o, dt); }
    if (changed) this.flags();
    this.fallTex.offset.y -= dt * 1.6;
    const sea = SEA[S.season]; for (const st of this.stones) { st.gem.material.color.setHex(sea.col); st.gem.scale.setScalar(1.4 + Math.sin(this.t * 2 + st.i) * 0.2); st.glyphs.forEach((m, j) => m.scale.setScalar(ORDER[j] === S.season ? 1.5 : 0.8)); }
    const pl = G.player, p = pl.pos, isl = this.isl, lx = (p.x - isl.cx) / isl.S, lz = (p.z - isl.cz) / isl.S;
    // deep water sweeps you back to the bank; dry ground (not river or pond) is where you go back to
    const inRiver = lx > YR.x0 && lx < YR.x1 + 0.6 && Math.abs(lz - YR.z) < YR.edge - 0.1, inPond = Math.hypot(lx - YR.pond.x, lz - YR.pond.z) < YR.pond.r + 1.5;
    if (pl.grounded && !inRiver && !inPond && !G.ray?.riding && Math.abs(lx) < 60) this.safe.copy(p);
    const seg = inRiver ? this.segs.find((g) => g.i === Math.floor((lx - YR.x0) / 10)) : null, body = seg || (inPond ? this.pond : null);
    if (body && body.wk > 0.6 && p.y < isl.cy + YR.water - 0.9 && !G.cut) { burst(v3.set(p.x, isl.cy + YR.water, p.z), { n: 24, color: 0xbfe0ff, speed: 6, life: 0.6, size: 0.45, up: 2 }); sfx('splash');
      p.copy(this.safe); pl.vel.set(0, 0, 0); G.hintOnce('year-swept', inPond ? 'The pond is far too deep. Dry it, or freeze it.' : 'The river runs too high and too fast to swim. Freeze it, dry it, or cross on the lily pads in spring.', 8); }
    // the wind of autumn: it carries you along the way its stone faces, and holds a glider up
    const ws = this.windStone(); if (ws) { const rx = p.x - ws.pos.x, rz = p.z - ws.pos.z, along = rx * ws.dir.x + rz * ws.dir.z, side = Math.abs(rx * ws.dir.z - rz * ws.dir.x);
      if (along > -3 && along < 140 && side < 8 && p.y > ws.pos.y - 16 && p.y < ws.pos.y + 8) { if (!pl.grounded) { const k = pl.gliding ? 1 : 0.4; p.x += ws.dir.x * WIND * k * dt; p.z += ws.dir.z * WIND * k * dt; if (pl.gliding && pl.vel.y < -1) pl.vel.y = -1; if (pl.gliding) G.hintOnce('year-wind', 'The autumn wind has you. Hold the glide.', 5); } else G.hintOnce('year-wind-g', 'This stone\'s wind blows the way its arrow points. Jump into it and glide.', 7); }
      if (Math.random() < dt * 22) { const a = 2 + Math.random() * 70, sd = (Math.random() - 0.5) * 12; spawn(v3.set(ws.pos.x + ws.dir.x * a - ws.dir.z * sd, ws.pos.y - 4 + Math.random() * 10, ws.pos.z + ws.dir.z * a + ws.dir.x * sd), { x: ws.dir.x * 14, y: (Math.random() - 0.5), z: ws.dir.z * 14 }, { color: [0xe07a2a, 0xd8a030, 0xc84a2a][Math.floor(Math.random() * 3)], life: 1.6, size: 0.26, drag: 0 }); } }
    // the falls and the river mouth
    const fl = this.falls; if (fl.k > 0.1 && Math.random() < dt * 20 * fl.k) spawn(v3.set(fl.pos.x - 0.6, fl.foot + 0.3, fl.pos.z + (Math.random() - 0.5) * 4), { x: -1.5 - Math.random() * 2, y: 2 + Math.random() * 3, z: (Math.random() - 0.5) * 2 }, { color: 0xdff2ff, life: 0.7, size: 0.35 });
    if (this.segs[1]?.wk > 0.5 && Math.random() < dt * 14) spawn(v3.set(this.mouth.x, this.mouth.y, this.mouth.z + (Math.random() - 0.5) * 9), { x: -2, y: -6 - Math.random() * 4, z: 0 }, { color: 0xdff2ff, life: 1.2, size: 0.35 });
    if (S.season === 'autumn' && Math.random() < dt * 6) for (const t of this.trees) if (Math.random() < 0.08 && t.pos.distanceToSquared(p) < 900) spawn(v3.set(t.pos.x + (Math.random() - 0.5) * 3, t.pos.y + 4.5, t.pos.z + (Math.random() - 0.5) * 3), { x: 0.6, y: -1.2, z: 0.3 }, { color: [0xe07a2a, 0xd8a030, 0xc84a2a][Math.floor(Math.random() * 3)], life: 3, size: 0.24, drag: 0.05 });
  }
}
const v3c = new THREE.Color();

function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
