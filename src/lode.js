// Lodemoor, the twenty-second world: a slate moor of standing lodestones. The rule is the pull.
//   A lodestone pulls iron within PULL_R (a faint ring on the ground shows how far). Iron crates slide over the ground to it;
//   iron slabs and skiffs float to it through the air, up as well as across. Iron goes to the nearest stone that pulls and
//   stops against it. A stone with a socket (`dock`) holds one piece of iron, in that place, and pulls no other.
//   Ember heats a stone: a hot stone glows and lets its iron go, and stays hot until Tide quenches it. A fire burning beside a
//   stone is what keeps it hot; Tide on the stone douses that too.
//   A gust pushes the nearest iron in front of you, or the slab you ride the way you face; iron a stone holds goes back to it.
//   A Terra pillar on the moor is a lodestone while it stands (it holds any number of pieces); Ember heats a pillar too.
// East: two plates before the court's portcullis want a crate each; a crate held on the moor, a stone kept hot by a fire bowl,
//   and a crate out of every stone's reach. North: the skiff at the cliff edge crosses to the islet `lodeN` from stone to stone
//   on two sea stacks (Ember the stone you are held by, Tide a hot one ahead). West: the crag has a cliff all round and three
//   sockets in its east face; three slabs pulled into them make a stair to the beacon on top (two held by keeper stones, the
//   middle socket hot, the third slab out of reach). The heart blossom `lode-arch` is on the arch: bring the slab near the
//   landing within reach of the lintel's stone and ride it up. Three beacons ready the Lode Heart (`heart29`).
// State key `lode` ({ lamps, hobb }).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, LD, LODE } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom } from './quests.js';

const PULL_R = 16, PULL_A = 16, VMAX = 9, BRAKE = 7, FRIC = 7, DRAG = 0.45, PUSH = 7.5, REST = 0.5, GATE_H = 6.2, WALL_H = 7;
export const LODE_R = { PULL_R, PUSH };
const v3 = new THREE.Vector3(), v4 = new THREE.Vector3(), v5 = new THREE.Vector3();

export class Lode {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.lode = st.lode || {}; const S = st.lode; S.lamps = S.lamps || [0, 0, 0];
    this.t = 0; this.lamps = []; this.mags = []; this.irons = []; this.rings = []; this.decks = []; // decks: floors iron and fire bowls rest on (the Lodestar's)
    const isl = this.isl = ISLANDS.find((i) => i.id === 'lode'), Sc = isl.S, NI = ISLANDS.find((i) => i.id === 'lodeN');
    const lv = this.lv = (o) => { o.userData.level = 'lode'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.slateM = L(0x4a5262); this.darkM = L(0x2e3340); this.ironM = L(0x666c78); this.rustM = L(0x8a5e4c); this.brassM = L(0xc8a050); this.woodM = L(0x6a4a32); this.stoneM = L(0x8a8a90);
    const gy = this.gy = (x, z, y = LODE.y + 30) => { let g = groundAt(x, z, y); for (const d of this.decks) if (d.top <= y + 0.5 && d.top > g && Math.hypot(x - d.x, z - d.z) < d.r) g = d.top; return g; };
    const W = this.W = (dx, dz) => { const p = new THREE.Vector3(LODE.x + dx, 0, LODE.z + dz); p.y = gy(p.x, p.z); return p; }; // a point at a world offset, on the ground
    const Lp = (lx, lz) => W(lx * Sc, lz * Sc);
    const edge = (from, dx, dz, yRef) => { let last = from.clone(); for (let k = 0; k < 200; k++) { const x = from.x + dx * k * 0.5, z = from.z + dz * k * 0.5, y = groundAt(x, z, yRef); if (y === -Infinity || y < yRef - 12) break; last = new THREE.Vector3(x, y, z); } return last; };
    this.stoneGeo = new THREE.CylinderGeometry(0.62, 0.85, 1, 6); this.veinGeo = new THREE.BoxGeometry(0.16, 1, 0.16);
    this.ringGeo = new THREE.RingGeometry(PULL_R - 0.22, PULL_R, 72).rotateX(-Math.PI / 2);
    this.ringM = new THREE.MeshBasicMaterial({ color: 0x7ab4ff, transparent: true, opacity: 0, depthWrite: false, blending: THREE.AdditiveBlending });

    // ----- east: the court, its portcullis, the two plates and their stones -----
    { const K = this.court = Lp(LD.court.x, LD.court.z), h = LD.court.half * Sc, y0 = K.y; this.courtH = h;
      const wallM = L(0x5a6070), capM = L(0x3e4452);
      const wall = (x0, z0, x1, z1) => { const len = Math.hypot(x1 - x0, z1 - z0), m = lv(new THREE.Mesh(new THREE.BoxGeometry(len, WALL_H, 1.3), wallM)); m.position.set((x0 + x1) / 2, y0 + WALL_H / 2 - 0.4, (z0 + z1) / 2); m.rotation.y = -Math.atan2(z1 - z0, x1 - x0); m.castShadow = m.receiveShadow = true;
        const c = lv(new THREE.Mesh(new THREE.BoxGeometry(len + 0.4, 0.4, 1.7), capM)); c.position.set(m.position.x, y0 + WALL_H - 0.2, m.position.z); c.rotation.y = m.rotation.y;
        const n = Math.ceil(len / 1.1); for (let k = 0; k <= n; k++) { const t = k / n; colliders.push({ x: x0 + (x1 - x0) * t, z: z0 + (z1 - z0) * t, r: 0.75, top: y0 + WALL_H }); } };
      const xw = K.x - h, xe = K.x + h, zn = K.z - h, zs = K.z + h, gw = 3.2; // the gate: 6.4 wide in the middle of the west wall
      wall(xw, zn, xe, zn); wall(xe, zn, xe, zs); wall(xe, zs, xw, zs); wall(xw, zs, xw, K.z + gw); wall(xw, K.z - gw, xw, zn);
      // gate towers and the portcullis
      for (const sz of [-1, 1]) { const t = lv(new THREE.Mesh(new THREE.BoxGeometry(2.4, WALL_H + 2, 2.4), capM)); t.position.set(xw, y0 + (WALL_H + 2) / 2 - 0.4, K.z + sz * (gw + 0.6)); t.castShadow = true; colliders.push({ x: xw, z: K.z + sz * (gw + 0.6), r: 1.4, top: y0 + WALL_H + 2 }); }
      const lin = lv(new THREE.Mesh(new THREE.BoxGeometry(1.8, 1.4, gw * 2 + 3), capM)); lin.position.set(xw, y0 + WALL_H + 0.6, K.z);
      const pc = this.portcullis = lv(new THREE.Group()); pc.position.set(xw, y0, K.z);
      for (let k = -3; k <= 3; k++) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.22, GATE_H, 0.22), this.ironM); b.position.set(0, GATE_H / 2, k * 0.95); pc.add(b); const sp = new THREE.Mesh(new THREE.ConeGeometry(0.16, 0.5, 4), this.ironM); sp.position.set(0, -0.2, k * 0.95); sp.rotation.x = Math.PI; pc.add(sp); }
      for (const y of [1.2, 3.0, 4.8]) { const b = new THREE.Mesh(new THREE.BoxGeometry(0.2, 0.2, gw * 2), this.ironM); b.position.y = y; pc.add(b); }
      this.gateCols = []; for (let k = -3; k <= 3; k++) { const c = { x: xw, z: K.z + k * 0.95, r: 0.6, top: y0 + GATE_H }; colliders.push(c); this.gateCols.push(c); }
      this.gateK = 0; this.gate = { x: xw, z: K.z };
      // the plates, and a stone behind each with its socket over the plate
      this.plates = [-1, 1].map((sz, i) => { const p = W(K.x - h - 4.4 - LODE.x, K.z + sz * 6 - LODE.z), g = lv(new THREE.Group()); g.position.copy(p);
        const ring = new THREE.Mesh(new THREE.CylinderGeometry(1.9, 2.0, 0.2, 16), capM); ring.position.y = 0.05; g.add(ring); const top = new THREE.Mesh(new THREE.CylinderGeometry(1.6, 1.6, 0.18, 16), this.ironM); top.position.y = 0.2; g.add(top);
        const mark = new THREE.Mesh(new THREE.RingGeometry(0.6, 0.9, 16).rotateX(-Math.PI / 2), new THREE.MeshBasicMaterial({ color: 0x7ab4ff, transparent: true, opacity: 0.6 })); mark.position.y = 0.3; g.add(mark);
        return { i, pos: p, top, mark, r: 1.7, down: false }; });
      const B = this.mag('B', W(K.x - h - 4.4 - LODE.x, K.z - 9.6 - LODE.z), { h: 3.2, dock: this.plates[0].pos.clone(), hot: true, bowl: true });
      const C = this.mag('C', W(K.x - h - 4.4 - LODE.x, K.z + 9.6 - LODE.z), { h: 3.2, dock: this.plates[1].pos.clone() });
      const A = this.mag('A', W(K.x - 30 - LODE.x, K.z - 14 - LODE.z), { h: 3.4 }); A.dock = A.pos.clone().addScaledVector(v3.copy(B.pos).sub(A.pos).setY(0).normalize(), 2.5); A.dock.y = gy(A.dock.x, A.dock.z);
      this.courtStones = { A, B, C };
      this.iron('crate1', 'crate', A.dock.clone(), { held: A });
      this.iron('crate2', 'crate', W(K.x - 34 - LODE.x, K.z + 14 - LODE.z)); }

    // ----- north: the skiff and the stones on the sea stacks to the islet -----
    { const nE = this.nEdge = edge(Lp(0, -36), 0, -1, LODE.y + 6), NC = new THREE.Vector3(NI.cx, NI.cy, NI.cz), sE = this.sEdge = edge(NC, 0, 1, NI.cy + 4), g = nE.z - sE.z;
      const D0 = this.mag('D0', new THREE.Vector3(nE.x, nE.y, nE.z + 2.8).setY(gy(nE.x, nE.z + 2.8)), { h: 3.2 }); D0.dock = new THREE.Vector3(nE.x, nE.y + 0.3, nE.z - 2.4);
      const stack = (x, z, top) => { const m = lv(new THREE.Mesh(new THREE.CylinderGeometry(1.5, 2.6, 34, 7), this.slateM)); m.position.set(x, top - 17, z); m.castShadow = true;
        this.G.platforms.push({ x, z, r: 1.5, top, bottom: top - 0.45, solid: true }); colliders.push({ x, z, r: 1.5, top: top - 0.5 }); return new THREE.Vector3(x, top, z); };
      const yA = nE.y + 0.3, yB = sE.y + 0.3, ys = (k) => yA + (yB - yA) * k;
      const s1 = stack(nE.x - 3.4, nE.z - g / 3, ys(1 / 3) + 0.4), s2 = stack(nE.x + 3.4, nE.z - g * 2 / 3, ys(2 / 3) + 0.4);
      const B1 = this.mag('B1', s1, { h: 3 }); B1.dock = new THREE.Vector3(nE.x - 0.3, ys(1 / 3), s1.z);
      const B2 = this.mag('B2', s2, { h: 3, hot: true, bowl: new THREE.Vector3(1.15, 0, 0) }); B2.dock = new THREE.Vector3(nE.x + 0.3, ys(2 / 3), s2.z);
      const N = this.mag('N', new THREE.Vector3(sE.x, gy(sE.x, sE.z - 0.4, NI.cy + 6), sE.z - 0.4), { h: 3.2 }); N.dock = new THREE.Vector3(sE.x, yB, sE.z + 2.4);
      this.ferry = { D0, B1, B2, N }; for (const m of [D0, B1, B2, N]) m.dock.y -= 0.25; // a skiff's centre sits a little under its deck
      this.iron('skiff', 'skiff', D0.dock.clone(), { held: D0 }); }

    // ----- west: the crag, its three sockets, two keeper stones and a slab out of reach -----
    { const Kc = this.crag = Lp(LD.crag.x, LD.crag.z), R = LD.crag.r * Sc, base = LODE.y + LD.base, top = base + LD.crag.h; this.cragTop = top; Kc.y = top;
      { const n = Math.ceil((R + 0.4) * 6.283 / 1.1); for (let k = 0; k < n; k++) { const a = k / n * 6.283; colliders.push({ x: Kc.x + Math.cos(a) * (R + 0.4), z: Kc.z + Math.sin(a) * (R + 0.4), r: 0.6, top: top - 0.4 }); } }
      const at = (a, r, y) => new THREE.Vector3(Kc.x + Math.cos(a) * r, y, Kc.z + Math.sin(a) * r);
      this.sockets = [[-0.32, 2.2], [0, 4.4, true], [0.32, 6.6]].map(([a, h, hot], i) => { const m = this.mag('S' + i, at(a, R + 0.1, base + h - 1.25), { socket: a, h: 0.9, hot: !!hot, bowl: !!hot }); m.dock = at(a, R + 1.65, base + h - 0.22); return m; });
      this.keepers = [-0.62, 0.62].map((a, i) => { const p = at(a, R + 9.5, 0); p.y = gy(p.x, p.z); const m = this.mag('K' + i, p, { h: 3 }); m.dock = at(a, R + 7.2, 0); m.dock.y = gy(m.dock.x, m.dock.z) + REST - 0.22; return m; });
      this.keepers.forEach((m, i) => this.iron('slab' + i, 'slab', m.dock.clone(), { held: m }));
      { const p = at(0, R + 16.8, 0); p.y = gy(p.x, p.z) + REST - 0.22; this.iron('slab2', 'slab', p); } }

    // ----- the arch: its lintel holds a stone with a socket beside the top; the heart blossom on top -----
    { const A = this.arch = Lp(LD.arch.x, LD.arch.z), y0 = A.y, H = 9, archM = L(0x5c6474);
      for (const sx of [-1, 1]) { const leg = lv(new THREE.Mesh(new THREE.BoxGeometry(1.8, H, 2.0), archM)); leg.position.set(A.x + sx * 4.2, y0 + H / 2 - 0.5, A.z); leg.castShadow = true; colliders.push({ x: A.x + sx * 4.2, z: A.z, r: 1.3, top: y0 + H - 0.4 }); }
      const lin = lv(new THREE.Mesh(new THREE.BoxGeometry(10.6, 1.6, 2.2), archM)); lin.position.set(A.x, y0 + H - 0.8, A.z); lin.castShadow = true;
      this.G.platforms.push({ x: A.x - 2.6, z: A.z, r: 1.15, top: y0 + H, bottom: y0 + H - 0.45, solid: true }, { x: A.x, z: A.z, r: 1.15, top: y0 + H, bottom: y0 + H - 0.45, solid: true }, { x: A.x + 2.6, z: A.z, r: 1.15, top: y0 + H, bottom: y0 + H - 0.45, solid: true });
      const m = this.mag('L', new THREE.Vector3(A.x, y0 + H - 1.3, A.z + 1.1), { socket: Math.PI / 2, h: 0.9 }); m.dock = new THREE.Vector3(A.x, y0 + H - 0.22, A.z + 2.45); this.lintel = m;
      const Q = G.quests; Q.blossoms['lode-arch'] = new Blossom('lode-arch', 'lode', new THREE.Vector3(A.x, y0 + H + 1.1, A.z), s); Q.blossoms['lode-arch'].show(true); Q.all = Object.values(Q.blossoms);
      const p = Lp(LD.arch.x - 9, LD.arch.z + 12.5); p.y += REST - 0.22; this.iron('slabA', 'slab', p); }

    // ----- the guardian's field: four stones round it, hot until Tide cools one (the Iron Ram is in guardians.js) -----
    { const h = this.ramHome = Lp(LD.guard.x, LD.guard.z); this.ramStones = [0, 1, 2, 3].map((k) => { const a = k * Math.PI / 2 + Math.PI / 4, m = this.mag('R' + k, W(h.x - LODE.x + Math.cos(a) * 11, h.z - LODE.z + Math.sin(a) * 11), { h: 3.4, hot: true }); m.ram = true; return m; }); }

    // ----- beacons: ember lights them -----
    const beacon = (i, p) => { const b = new Brazier('lode' + i, p, s); b.obj.userData.level = 'lode'; this.lamps[i] = { i, pos: p, lamp: b }; };
    beacon(0, W(this.court.x + 3 - LODE.x, this.court.z - LODE.z));
    { const p = new THREE.Vector3(NI.cx, 0, NI.cz - 3); p.y = groundAt(p.x, p.z, NI.cy + 6); beacon(1, p); }
    beacon(2, new THREE.Vector3(this.crag.x - 3, this.cragTop, this.crag.z));

    // ----- scatter: low slate stones, rusty scrap, heather -----
    { const R = mulberry(3711), sm = this.slateM, rm = this.rustM;
      for (let k = 0; k < 40; k++) { const a = R() * 6.283, d = (8 + R() * 32) * Sc, p = new THREE.Vector3(isl.cx + Math.cos(a) * d, 0, isl.cz + Math.sin(a) * d); p.y = gy(p.x, p.z); if (p.y === -Infinity) continue;
        if (this.clear(p, 5)) continue;
        const tall = k % 4 === 0, m = lv(new THREE.Mesh(tall ? new THREE.CylinderGeometry(0.3, 0.5, 1.6 + R() * 1.4, 5) : new THREE.DodecahedronGeometry(0.4 + R() * 0.7, 0), k % 5 === 0 ? rm : sm)); m.position.copy(p).setY(p.y + (tall ? 0.6 : 0.1)); m.rotation.set((R() - 0.5) * 0.3, R() * 6, (R() - 0.5) * 0.3); if (!tall) m.scale.y = 0.6; m.castShadow = true; } }

    // ----- the heart, foes -----
    { const hp = Lp(LD.heart.x, LD.heart.z); this.heart = new Heart(hp, s, 1); this.heart.mat.color.setHex(0x9ac0ff); }
    const foes = [[-12, 2, 0], [8, -14, 0], [4, 14, 1], [-32, 26, 0], [-4, -30, 1], [30, 14, 0]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('lode', x, z, 3), s, 'lode') : new Gloomling(P('lode', x, z), s, 'lode'); g.obj.userData.level = 'lode'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
  }

  // Hobb's barrow (from folk.js, once the folk stand by the landing): a little stone in an iron tub, kept hot by his forge, and
  // three tool chests out on the moor, just beyond its reach
  hobbSetup(at) { const G = this.G, g = this.lv(new THREE.Group()); g.position.copy(at);
    const tub = new THREE.Mesh(new THREE.CylinderGeometry(1.5, 1.1, 0.8, 10, 1, true), this.ironM); tub.position.y = 0.6; tub.material.side = THREE.DoubleSide; g.add(tub); const bot = new THREE.Mesh(new THREE.CylinderGeometry(1.1, 1.1, 0.12, 10), this.darkM); bot.position.y = 0.22; g.add(bot);
    for (const sx of [-1, 1]) { const h = new THREE.Mesh(new THREE.BoxGeometry(0.12, 0.12, 2.2), this.woodM); h.position.set(sx * 0.7, 0.7, -1.9); g.add(h); } const wh = new THREE.Mesh(new THREE.CylinderGeometry(0.4, 0.4, 0.16, 10), this.darkM); wh.rotation.z = Math.PI / 2; wh.position.set(0, 0.4, 1.5); g.add(wh);
    const H = this.mag('H', at.clone().setY(at.y + 0.3), { h: 1.0, hot: true, bowl: new THREE.Vector3(-2.4, 0, 0.6) });
    const chests = [-2.2, -1.57, -0.9].map((a, i) => this.iron('chest' + i, 'chest', new THREE.Vector3(at.x + Math.cos(a) * 18.5, at.y, at.z + Math.sin(a) * 18.5)));
    this.hobb = { H, chests, at: at.clone() }; }

  // true when p is too close to something laid out (scatter keeps off)
  clear(p, r) { for (const m of this.mags) if (Math.hypot(p.x - m.pos.x, p.z - m.pos.z) < r + 1) return true; for (const it of this.irons) if (Math.hypot(p.x - it.pos.x, p.z - it.pos.z) < r + 1) return true;
    const K = this.court, h = this.courtH; if (Math.abs(p.x - K.x) < h + 7 && Math.abs(p.z - K.z) < h + 7) return true; if (Math.hypot(p.x - this.crag.x, p.z - this.crag.z) < LD.crag.r * this.isl.S + 4) return true;
    if (Math.hypot(p.x - this.arch.x, p.z - this.arch.z) < 8) return true; if (Math.hypot(p.x - this.ramHome.x, p.z - this.ramHome.z) < 15) return true; return false; }

  // ----- a lodestone: `pos` is its foot; it pulls from its axis (a socket stone set in a face is a short boss) -----
  mag(key, pos, o = {}) { const G = this.G, g = this.lv(new THREE.Group()), h = o.h ?? 3; g.position.copy(pos);
    const m = { key, pos: pos.clone(), y0: pos.y, y1: pos.y + h, r: o.socket !== undefined ? 0.7 : 0.8, dock: o.dock || null, hot: !!o.hot, init: !!o.hot, held: null, g, socket: o.socket };
    const veinM = new THREE.MeshBasicMaterial({ color: 0x7ab4ff }); m.veinM = veinM;
    if (o.socket !== undefined) { // a round boss in a cliff or a lintel, facing out along `socket`
      const b = new THREE.Mesh(new THREE.CylinderGeometry(0.75, 0.9, 0.7, 10), this.darkM); b.rotation.z = Math.PI / 2; b.rotation.y = -o.socket; b.position.y = h / 2; g.add(b);
      const v = new THREE.Mesh(new THREE.TorusGeometry(0.5, 0.09, 6, 14), veinM); v.position.set(Math.cos(o.socket) * 0.38, h / 2, Math.sin(o.socket) * 0.38); v.rotation.y = Math.PI / 2 - o.socket; g.add(v);
      m.glow = glowSprite(0x7ab4ff, 1.6, 0.8); m.glow.position.set(Math.cos(o.socket) * 0.6, h / 2, Math.sin(o.socket) * 0.6); g.add(m.glow);
    } else { // a standing stone with a blue vein down its face
      const st = new THREE.Mesh(this.stoneGeo, this.slateM); st.scale.set(1, h, 1); st.position.y = h / 2; st.rotation.y = pos.x * 0.37; st.castShadow = true; g.add(st);
      for (const a of [0, 2.1, 4.2]) { const v = new THREE.Mesh(this.veinGeo, veinM); v.scale.y = h * 0.78; v.position.set(Math.cos(a + st.rotation.y) * 0.66, h * 0.45, Math.sin(a + st.rotation.y) * 0.66); g.add(v); }
      const cap = new THREE.Mesh(new THREE.DodecahedronGeometry(0.55, 0), this.darkM); cap.position.y = h + 0.1; g.add(cap);
      m.glow = glowSprite(0x7ab4ff, 2.2, 0.8); m.glow.position.y = h + 0.3; g.add(m.glow);
      colliders.push({ x: pos.x, z: pos.z, r: 0.9, top: pos.y + h }); m.top = pos.y + h + 0.3;
      G.platforms.push({ x: pos.x, z: pos.z, r: 0.8, top: pos.y + h + 0.3, bottom: pos.y + h - 0.15, solid: true });
      const ring = this.lv(new THREE.Mesh(this.ringGeo, this.ringM.clone())); ring.position.set(pos.x, pos.y + 0.15, pos.z); ring.renderOrder = 2; m.ring = ring; this.rings.push(m); }
    if (o.bowl) { // the fire that keeps it hot: beside a standing stone, or on the ground under a socket
      const off = o.bowl.isVector3 ? o.bowl : o.socket !== undefined ? new THREE.Vector3(Math.cos(o.socket) * 3, 0, Math.sin(o.socket) * 3) : new THREE.Vector3(0.6, 0, -1.7), bp = pos.clone().add(off);
      const g0 = this.gy(bp.x, bp.z, pos.y + 2); bp.y = g0 === -Infinity || g0 < pos.y - 8 ? pos.y : g0;
      const b = new Brazier('lodebowl-' + key, bp, this.G.scene); b.obj.userData.level = 'lode'; b.obj.scale.setScalar(0.6); b.top.copy(bp).setY(bp.y + 1.3); b.light(this.G, true); m.bowl = b; }
    this.mags.push(m); this.look(m); return m; }
  look(m) { m.veinM.color.setHex(m.hot ? 0xff7a30 : 0x7ab4ff); m.glow.material.color.setHex(m.hot ? 0xff7a30 : 0x7ab4ff); }
  // where a stone or pillar pulls from, for a piece of iron at q
  pullPt(m, q, out) { return out.set(m.pos.x, Math.max(m.y0, Math.min(m.y1, q.y)), m.pos.z); }
  aimPt(m) { return new THREE.Vector3(m.pos.x, m.socket !== undefined ? m.pos.y + 0.45 : m.y0 + (m.y1 - m.y0) * 0.6, m.pos.z); }

  // ----- a piece of iron: a crate slides on the ground; a slab or the skiff floats -----
  iron(key, kind, pos, o = {}) { const g = this.lv(new THREE.Group()), crate = kind === 'crate' || kind === 'chest';
    const half = kind === 'skiff' ? 1.75 : kind === 'slab' ? 1.2 : kind === 'chest' ? 0.55 : 0.9, hh = kind === 'skiff' ? 0.28 : kind === 'slab' ? 0.22 : half;
    if (crate) { const b = new THREE.Mesh(new THREE.BoxGeometry(half * 2, hh * 2, half * 2), kind === 'chest' ? this.woodM : this.rustM); b.castShadow = true; g.add(b);
      for (const y of [-0.7, 0, 0.7]) { const band = new THREE.Mesh(new THREE.BoxGeometry(half * 2 + 0.08, 0.16, half * 2 + 0.08), kind === 'chest' ? this.brassM : this.ironM); band.position.y = y * hh; g.add(band); }
    } else { const w = half * 2, d = kind === 'skiff' ? 2.5 : w, b = new THREE.Mesh(new THREE.BoxGeometry(w, hh * 2, d), this.ironM); b.castShadow = true; g.add(b);
      for (const [x, z] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) { const r = new THREE.Mesh(new THREE.CylinderGeometry(0.1, 0.1, 0.06, 6), this.brassM); r.position.set(x * (w / 2 - 0.25), hh + 0.02, z * (d / 2 - 0.25)); g.add(r); }
      if (kind === 'skiff') { for (const sz of [-1, 1]) { const rail = new THREE.Mesh(new THREE.BoxGeometry(w, 0.12, 0.12), this.brassM); rail.position.set(0, hh + 0.5, sz * (d / 2 - 0.1)); g.add(rail); for (const x of [-1.4, 0, 1.4]) { const post = new THREE.Mesh(new THREE.BoxGeometry(0.1, 0.5, 0.1), this.brassM); post.position.set(x, hh + 0.25, sz * (d / 2 - 0.1)); g.add(post); } } }
      const glow = glowSprite(0x7ab4ff, w * 1.3, 0.5); glow.position.y = -hh - 0.25; g.add(glow); }
    if (kind === 'skiff') g.rotation.y = Math.PI / 2; // its length along the crossing
    const it = { key, kind, crate, pos: pos.clone(), vel: new THREE.Vector3(), half, hh, g, held: o.held || null, home: pos.clone(), homeMag: o.held || null, moving: false, idleT: 0, only: o.only || null };
    if (crate) { it.pos.y = this.gy(pos.x, pos.z, pos.y + 2) + hh; it.home.copy(it.pos); }
    if (it.held?.dock) it.held.held = it;
    it.pf = { x: it.pos.x, z: it.pos.z, r: half * (kind === 'skiff' ? 1.05 : 1.12), top: it.pos.y + hh, bottom: it.pos.y + hh - 0.42, solid: true, iron: it };
    this.G.platforms.push(it.pf); this.irons.push(it); this.place(it); return it; }
  place(it) { it.g.position.copy(it.pos); const pf = it.pf; pf.x = it.pos.x; pf.z = it.pos.z; pf.top = it.pos.y + it.hh; pf.bottom = pf.top - 0.42; pf.vx = it.vel.x; pf.vz = it.vel.z; pf.vy = Math.abs(it.vel.y) > 0.05 ? it.vel.y : 0; }
  rider() { const on = this.G.player.standingOn; return on?.iron || null; }

  // the magnets that pull right now: stones that are not hot, and the Terra pillars that stand on the moor
  actives() { const out = []; for (const m of this.mags) if (!m.hot) out.push(m);
    for (const p of this.G.spells?.pillars || []) { if (!(p.life > 0) || p.lodeHot || Math.hypot(p.x - LODE.x, p.z - LODE.z) > 200) continue;
      const m = p.lodeMag || (p.lodeMag = { key: 'pillar', pillar: p, pos: new THREE.Vector3(p.x, p.base, p.z), y0: p.base, y1: p.top, r: p.r, dock: null }); m.y1 = Math.max(p.base + 0.5, p.top - 0.3); out.push(m); }
    return out; }
  // the magnet a piece of iron goes to: the nearest that pulls, within reach, whose socket is free (or its own)
  targetFor(it, act) { let best = null, bd = PULL_R; for (const m of act) { if (m.dock && m.held && m.held !== it) continue; if (it.crate && m.socket !== undefined) continue; if (it.only && !it.only(m)) continue; // crates cannot rise to a socket in a face; some iron answers only to certain stones
      const d = this.pullPt(m, it.pos, v5).distanceTo(it.pos); if (d < bd) { bd = d; best = m; } } return best; }
  goalFor(it, m, out) { if (m.dock) { out.copy(m.dock); if (it.crate) out.y = this.gy(out.x, out.z, out.y + 2) + it.hh; return out; }
    const pp = this.pullPt(m, it.pos, out), dx = it.pos.x - pp.x, dz = it.pos.z - pp.z, d = Math.hypot(dx, dz) || 1, rr = m.r + it.half + 0.15;
    out.set(pp.x + dx / d * rr, it.crate ? 0 : pp.y, pp.z + dz / d * rr); if (it.crate) out.y = this.gy(out.x, out.z, it.pos.y + 2) + it.hh; return out; }

  stepIron(it, dt, act) { const G = this.G;
    const m = this.targetFor(it, act); if (it.held && it.held !== m) { if (it.held.held === it) it.held.held = null; it.held = null; } if (m) { it.held = m; if (m.dock) m.held = it; }
    it.moving = false;
    if (m) { const goal = this.goalFor(it, m, v3), d = goal.sub(it.pos); if (it.crate) d.y = 0; const Ld = d.length();
      if (Ld < 0.05) { if (!it.crate) it.pos.add(d); it.vel.set(0, 0, 0); }
      else { const want = Math.min(VMAX, Math.sqrt(2 * BRAKE * Ld)); d.multiplyScalar(want / Ld); const dv = d.sub(it.vel), dl = dv.length(), mx = PULL_A * dt * 1.6; if (dl > mx) dv.multiplyScalar(mx / dl); it.vel.add(dv); it.moving = it.vel.length() > 0.6;
        if (it.vel.length() * dt >= Ld) { it.pos.add(v5.copy(it.vel).normalize().multiplyScalar(Ld)); it.vel.set(0, 0, 0); } else it.pos.addScaledVector(it.vel, dt);
        if (it.moving && Math.random() < dt * 14) { const pp = this.pullPt(m, it.pos, v5); spawn(it.pos.clone().lerp(pp, Math.random()), { x: 0, y: 0.6, z: 0 }, { color: 0x9ac8ff, life: 0.35, size: 0.35 }); } } }
    else { if (it.crate) { const sp = Math.hypot(it.vel.x, it.vel.z); if (sp > 0) { const k = Math.max(0, sp - FRIC * dt) / sp; it.vel.x *= k; it.vel.z *= k; } } else it.vel.multiplyScalar(Math.exp(-DRAG * dt)); it.pos.addScaledVector(it.vel, dt); }
    // the ground: a crate sits on it (and falls off an edge); a slab keeps above it
    if (it.crate) { const g = this.gy(it.pos.x, it.pos.z, it.pos.y + 1.2); if (g === -Infinity || g < it.pos.y - it.hh - 1.5) { it.fallV = (it.fallV || 0) + 30 * dt; it.pos.y -= it.fallV * dt; if (it.pos.y < LODE.y - 20) this.home(it); }
      else { it.fallV = 0; it.pos.y = g + it.hh; }
      for (const c of this.cols) { if (c.top < it.pos.y - it.hh + 0.3) continue; const dx = it.pos.x - c.x, dz = it.pos.z - c.z, rr = c.r + it.half * 0.95, d2 = dx * dx + dz * dz; if (d2 < rr * rr && d2 > 1e-6) { const d = Math.sqrt(d2), nx = dx / d, nz = dz / d; it.pos.x = c.x + nx * rr; it.pos.z = c.z + nz * rr; const vn = it.vel.x * nx + it.vel.z * nz; if (vn < 0) { it.vel.x -= vn * nx; it.vel.z -= vn * nz; } } }
    } else { const g = groundAt(it.pos.x, it.pos.z, it.pos.y + 1); if (g !== -Infinity && it.pos.y - it.hh < g + 0.05) { it.pos.y = g + it.hh + 0.05; if (it.vel.y < 0) it.vel.y = 0; } }
    if (it.crate) it.vel.y = 0;
    this.place(it); }
  home(it) { if (it.held?.held === it) it.held.held = null; it.held = null; it.pos.copy(it.home); it.vel.set(0, 0, 0); it.fallV = 0; if (it.homeMag) { it.homeMag.hot = false; this.look(it.homeMag); }
    if (it.crate) it.pos.y = this.gy(it.home.x, it.home.z, it.home.y + 2) + it.hh; burst(it.pos.clone(), { n: 20, color: 0x9ac8ff, speed: 4, life: 0.6, size: 0.5 }); this.place(it); }

  // ----- spells -----
  here() { return this.G.level === 'lode'; }
  heat(m) { if (m.hot) return; m.hot = true; this.look(m); sfx('brazier'); burst(this.aimPt(m), { n: 22, color: 0xff8a40, speed: 4, life: 0.6, size: 0.45 }); this.G.hintOnce('lode-heat', 'The stone is hot: it lets its iron go, and pulls nothing until Tide cools it.', 8); }
  quench(m) { if (!m.hot) return; m.hot = false; this.look(m); if (m.bowl?.lit) m.bowl.snuff(); sfx('splash'); burst(this.aimPt(m), { n: 26, color: 0xe8f4ff, speed: 4, life: 0.8, size: 0.6, up: 2 }); this.G.hintOnce('lode-quench', 'Quenched: the stone pulls again.', 6); }
  hitMag(m, pos, r) { if (m.socket !== undefined) return pos.distanceTo(v3.set(m.pos.x, m.pos.y + 0.45, m.pos.z)) < 1.1 + r; return Math.hypot(pos.x - m.pos.x, pos.z - m.pos.z) < 0.95 + r && pos.y > m.y0 - 0.5 && pos.y < m.y1 + 0.9; }
  pillarHit(p, pos, r) { return Math.hypot(pos.x - p.x, pos.z - p.z) < p.r + r + 0.3 && pos.y > p.base - 0.5 && pos.y < p.top + 0.6; }
  fireAt(pos, r) { if (!this.here()) return false; const G = this.G, S = G.state.lode;
    for (const l of this.lamps) if (!S.lamps[l.i] && pos.distanceTo(l.lamp.top) < 1.6 + r) { this.lightLamp(l.i); return true; }
    for (const m of this.mags) if (!m.hot && this.hitMag(m, pos, r)) { this.heat(m); return true; }
    for (const p of G.spells?.pillars || []) if (p.life > 0 && !p.lodeHot && this.pillarHit(p, pos, r)) { p.lodeHot = true; sfx('brazier'); burst(pos.clone(), { n: 18, color: 0xff8a40, speed: 4, life: 0.6, size: 0.45 }); G.hintOnce('lode-pillar-hot', 'The pillar is hot now: it lets its iron go.', 7); return true; }
    return false; }
  waterAt(pos, r) { if (!this.here()) return false; const G = this.G; let hit = false;
    for (const m of this.mags) if (m.hot && (this.hitMag(m, pos, r + 0.6) || (m.bowl && pos.distanceTo(m.bowl.top) < 1.6 + r))) { this.quench(m); hit = true; }
    for (const p of G.spells?.pillars || []) if (p.life > 0 && p.lodeHot && this.pillarHit(p, pos, r + 0.4)) { p.lodeHot = false; hit = true; burst(pos.clone(), { n: 16, color: 0xe8f4ff, speed: 3, life: 0.6, size: 0.5 }); }
    return hit; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const G = this.G, p = pl.pos;
    let it = this.rider(), push = 1; if (!it) { let bd = 1e9; for (const o of this.irons) { const dx = o.pos.x - p.x, dz = o.pos.z - p.z, d = Math.hypot(dx, dz); if (d < 11 && d < bd && Math.abs(o.pos.y - p.y) < 5 && (d < 2.2 || (dx * f.x + dz * f.z) / d > 0.5)) { bd = d; it = o; } } }
    if (!it) return; it.vel.x += f.x * PUSH * push; it.vel.z += f.z * PUSH * push; if (it.crate) { const sp = Math.hypot(it.vel.x, it.vel.z); if (sp > 10) { it.vel.x *= 10 / sp; it.vel.z *= 10 / sp; } }
    burst(it.pos.clone().setY(it.pos.y + it.hh + 0.3), { n: 10, color: 0xcff6ff, speed: 4, life: 0.4, size: 0.4, flat: true });
    if (it.held && this.actives().includes(it.held)) G.hintOnce('lode-held', 'The stone pulls it straight back. Heat the stone with Ember to make it let go.', 8); }
  terraAt() { return false; }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, p = G.player.pos, k = wantFire ? 'ember' : wantWater ? 'tide' : G.spells.kind, S = G.state.lode, ride = this.rider();
    const near = (q, r) => Math.hypot(q.x - p.x, q.z - p.z) < r && Math.abs(q.y - p.y) < 9;
    if (k === 'ember' || k === 'fire') { for (const l of this.lamps) if (!S.lamps[l.i] && near(l.lamp.top, 16)) consider(l.lamp.top.clone(), 0.3);
      for (const m of this.mags) if (!m.hot && near(m.pos, 18)) { const mine = ride && ride.held === m, holds = this.irons.some((o) => o.held === m); if (mine || holds) consider(this.aimPt(m), mine ? 2.2 : 0.25); } /* the stone holding the iron you ride wins the aim, even behind you */
      for (const q of G.spells?.pillars || []) if (q.life > 0 && !q.lodeHot && near(q, 14) && this.irons.some((o) => o.held?.pillar === q)) consider(new THREE.Vector3(q.x, q.top - 1, q.z), ride?.held?.pillar === q ? 2.2 : 0.25); }
    if (k === 'tide' || k === 'water') { for (const m of this.mags) if (m.hot && near(m.pos, 24)) consider(this.aimPt(m), 0.35); for (const m of this.mags) if (m.hot && m.bowl?.lit && near(m.bowl.top, 24)) consider(m.bowl.top.clone(), 0.3); /* or the fire that keeps it hot */ for (const q of G.spells?.pillars || []) if (q.life > 0 && q.lodeHot && near(q, 14)) consider(new THREE.Vector3(q.x, q.top - 1, q.z), 0.3); }
    if (k === 'gale' && !ride) for (const o of this.irons) if (near(o.pos, 10) && !(o.held && !o.held.hot && !o.held.pillar && o.held.dock)) consider(o.pos.clone().setY(o.pos.y + o.hh), 0.15); }
  solidHit(pos) { if (!this.here()) return false; for (const m of this.mags) if (m.socket === undefined && this.hitMag(m, pos, 0)) return true; return false; }
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  lightLamp(i) { const G = this.G, S = G.state.lode, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0x9ac0ff, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Lodemoor &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Lode Heart stirs', 'Go to the heart'); G.ui.objective('The Lode Heart is ready: go to it', 12); }
    G.save(); }
  restore() { const G = this.G, S = G.state.lode; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length); }
  // pieces of iron moving under a pull right now, and how many one pillar draws at once (the feat)
  inFlight() { return this.irons.filter((o) => o.moving).length; }
  pillarPull() { let best = 0; const n = new Map(); for (const o of this.irons) if (o.held?.pillar && (o.moving || o.vel.lengthSq() < 0.01)) n.set(o.held, (n.get(o.held) || 0) + 1); for (const v of n.values()) best = Math.max(best, v); return best; }
  platePressed(pl) { const G = this.G, p = G.player.pos; if (G.player.grounded && Math.hypot(p.x - pl.pos.x, p.z - pl.pos.z) < pl.r && Math.abs(p.y - pl.pos.y) < 1) return true;
    return this.irons.some((o) => o.crate && Math.hypot(o.pos.x - pl.pos.x, o.pos.z - pl.pos.z) < pl.r && Math.abs(o.pos.y - o.hh - pl.pos.y) < 1); }
  inCourt(p) { const K = this.court, h = this.courtH; return Math.abs(p.x - K.x) < h && Math.abs(p.z - K.z) < h; }

  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G); for (const m of this.mags) m.bowl?.update?.(dt, G); if (!this.here()) return;
    const S = G.state.lode, pl = G.player, p = pl.pos;
    if (!this.cols) this.cols = colliders.filter((c) => Math.hypot(c.x - LODE.x, c.z - LODE.z) < 130 && !c.camOnly);
    const act = this.actives(); for (const it of this.irons) this.stepIron(it, dt, act);
    // crates keep apart, and push you out of their sides
    for (let a = 0; a < this.irons.length; a++) { const A = this.irons[a]; if (!A.crate) continue;
      for (let b = a + 1; b < this.irons.length; b++) { const B = this.irons[b]; if (!B.crate) continue; const dx = B.pos.x - A.pos.x, dz = B.pos.z - A.pos.z, rr = (A.half + B.half) * 1.05, d2 = dx * dx + dz * dz; if (d2 < rr * rr && d2 > 1e-6) { const d = Math.sqrt(d2), k = (rr - d) / 2 / d; A.pos.x -= dx * k; A.pos.z -= dz * k; B.pos.x += dx * k; B.pos.z += dz * k; this.place(A); this.place(B); } }
      if (p.y < A.pf.top - 0.35 && p.y > A.pos.y - A.hh - 1.6) { const dx = p.x - A.pos.x, dz = p.z - A.pos.z, rr = A.half * 1.15 + 0.4, d2 = dx * dx + dz * dz; if (d2 < rr * rr && d2 > 1e-6) { const d = Math.sqrt(d2); p.x = A.pos.x + dx / d * rr; p.z = A.pos.z + dz / d * rr; } } }
    // pull rings: shown near you, for stones that pull
    for (const m of this.rings) { const d = Math.hypot(p.x - m.pos.x, p.z - m.pos.z), want = m.hot ? 0 : 0.32 * (1 - Math.min(1, Math.max(0, (d - 18) / 14))); m.ring.material.opacity += (want - m.ring.material.opacity) * Math.min(1, dt * 4); m.ring.visible = m.ring.material.opacity > 0.01; }
    for (const m of this.mags) { const k = m.hot ? 0.9 + Math.sin(this.t * 6 + m.pos.x) * 0.15 : 0.6 + (this.irons.some((o) => o.held === m && o.moving) ? 0.5 : 0) + Math.sin(this.t * 2 + m.pos.z) * 0.1; m.glow.material.opacity = k; }
    // the court gate: up while both plates are held (or once its beacon burns, or while you are inside)
    { let both = true; for (const q of this.plates) { const d = this.platePressed(q); q.down = d; q.top.position.y = d ? 0.08 : 0.2; q.mark.material.color.setHex(d ? 0xffd060 : 0x7ab4ff); if (!d) both = false; }
      const open = both || S.lamps[0] || this.inCourt(p), was = this.gateK; this.gateK = Math.max(0, Math.min(1, this.gateK + (open ? dt : -dt) * 0.9)); this.portcullis.position.y = this.court.y + this.gateK * (GATE_H - 0.3);
      for (const c of this.gateCols) c.top = this.gateK > 0.75 ? -1e9 : this.court.y + GATE_H; if (was === 0 && this.gateK > 0) { sfx('clang'); G.hintOnce('lode-gate', 'Both plates are held: the portcullis rises.', 7); } }
    // the skiff: stranded with no one aboard and you far away on land, it comes home
    { const sk = this.irons.find((o) => o.key === 'skiff'), atHome = sk.held === this.ferry.D0 && sk.pos.distanceTo(sk.home) < 0.3; if (!atHome && this.rider() !== sk && pl.grounded && sk.pos.distanceTo(p) > 26) { sk.idleT += dt; if (sk.idleT > 4) { sk.idleT = 0; this.home(sk); } } else sk.idleT = 0; }
    // a slab or crate left far from home with nothing holding it, while you are far: home again (so nothing is lost)
    for (const it of this.irons) if (it.key !== 'skiff' && !it.held && !it.moving && it.vel.lengthSq() < 0.01 && it.pos.distanceTo(it.home) > 3 && it.pos.distanceTo(p) > 40) { it.idleT += dt; if (it.idleT > 8) { it.idleT = 0; this.home(it); } } else if (it.key !== 'skiff') it.idleT = 0;
    // Hobb's chests: all three resting at his barrow
    if (this.hobb && !S.hobb && this.hobb.chests.every((c) => c.held === this.hobb.H && !c.moving && c.pos.distanceTo(this.hobb.H.pos) < 2.8)) { S.hobb = 1; sfx('chime'); G.save(); }
    // the feat: one pillar drawing three pieces of iron at once
    if (this.pillarPull() >= 3) this.drawAt = this.t;
    // words when you first come near each puzzle
    const near = (q, r, dy = 8) => q && Math.hypot(p.x - q.x, p.z - q.z) < r && Math.abs(p.y - q.y) < dy;
    if (this.mags.some((m) => m.ring && near(m.pos, 10))) G.hintOnce('lode-stone', 'A lodestone. It pulls iron within its ring: crates slide to it, slabs float to it. Ember heats a stone and it lets go; Tide cools it again. A gust pushes iron.', 14);
    if (!S.lamps[0] && near(this.plates[0].pos, 9)) G.hintOnce('lode-plates', 'Two plates before the portcullis. A crate on each would hold them down. The fire beside that stone keeps it hot.', 10);
    if (!S.lamps[1] && near(this.ferry.D0.pos, 9)) G.hintOnce('lode-ferry', 'An iron skiff, held by the stone at the edge. Stand on it and heat the stone that holds you: the next stone pulls you on.', 11);
    if (!S.lamps[2] && near(this.crag, LD.crag.r * this.isl.S + 10, 12)) G.hintOnce('lode-crag', 'No way up the crag, but three sockets in its face. Iron slabs pulled into them would make a stair.', 10);
    if (this.hobb && !S.hobb && near(this.hobb.at, 8)) G.hintOnce('lode-hobb', 'Hobb\'s barrow stone is hot from his forge. Cool it, then bring his chests within its reach.', 9);
    if (near(this.arch, 12)) G.hintOnce('lode-arch', 'A stone in the lintel, with a socket beside the top. A slab would carry you up, if it were near enough to be pulled.', 10);
  }
}
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
