// Tinderfell: the eighteenth world, a dry heath. Its grass is a grid of tufts (cells) that catch fire and spread it to
// their neighbours, fast with the wind, slowly across it, never against it. A gust anywhere on the isle turns the wind to
// the way you face. Water wets tufts (they will not burn for a while and a fire there goes out), a Terra pillar is a
// firebreak while it stands, burnt tufts grow back. Over burning grass the hot air lifts you: the more grass alight round
// you, the higher (`liftTop`). A gliding player is carried by the wind. Hayricks burn long and send up a tall column.
// Three beacons: the east mesa (ride a field fire), the north islet (a hayrick's column and a glide with the wind) and the
// west islet over a thatch bridge whose thorns must burn without the bridge (turn the wind, or wet the bridge).
import * as THREE from 'three';
import { P, groundAt, colliders, ISLANDS, TF } from './world.js';
import { patchLit } from './shaders.js';
import { burst, spawn, glowSprite } from './fx.js';
import { sfx } from './audio.js';
import { rumble } from './input.js';
import { Heart, Brazier, Gloomling, Gloomwing } from './entities.js';
import { Blossom, Summit } from './quests.js';

const CS = 3.0, TICK = 0.1, WET_T = 14, REGROW = 40, WINDV = 3.5, SURF_T = 10;
const DRY = 0, BURN = 1, ASH = 2, WET = 3;
// slow: a multiplier on the spread delay; reach: links only to its own kind, this close; noLift: its fire makes no hot air
const KIND = { grass: { burn: 3, regrow: REGROW }, thorn: { burn: 4.5, regrow: 70 }, thatch: { burn: 2.4, regrow: 18 }, rick: { burn: 12, regrow: 26 },
  fuse: { burn: 2.8, regrow: 6, slow: 2.5, reach: 1.9, noLift: true }, straw: { burn: 4, regrow: 15 } };
const SPARE = 300; // room for cells added later (the Granary's)
export const WIND_NAME = ['east', 'south-east', 'south', 'south-west', 'west', 'north-west', 'north', 'north-east'];
const windDir = (k) => new THREE.Vector3(Math.cos(k * Math.PI / 4), 0, Math.sin(k * Math.PI / 4));
const v3 = new THREE.Vector3(), m4 = new THREE.Matrix4(), q4 = new THREE.Quaternion(), s3 = new THREE.Vector3(), col = new THREE.Color();
const COL = { dry: new THREE.Color(0xd8b860), dry2: new THREE.Color(0xb89040), ash: new THREE.Color(0x3a3634), wet: new THREE.Color(0x5a7a40), thorn: new THREE.Color(0x6a4a3a) };

// the delay before a burning tuft lights a neighbour, by how well the way to it lines up with the wind (per cell of distance)
function delayFor(a) { return a >= 0.75 ? 0.32 : a >= 0.25 ? 0.55 : a >= -0.25 ? 1.6 : Infinity; }

export class Tind {
  constructor(G) {
    this.G = G; const s = G.scene, st = G.state; st.tind = st.tind || {}; const S = st.tind; S.lamps = S.lamps || [0, 0, 0]; if (S.wind === undefined) S.wind = 4;
    this.t = 0; this.acc = 0; this.nT = 0; this.lifts = []; this.cells = []; this.burning = []; this.timed = []; this.lamps = []; this.ricks = []; this.vanes = []; this.onBurn = []; this.pillars = [];
    this.isl = ISLANDS.find((i) => i.id === 'tind'); const isl = this.isl, Sc = isl.S;
    const lv = this.lv = (o) => { o.userData.level = 'tind'; s.add(o); return o; };
    const L = (c, o = {}) => patchLit(new THREE.MeshLambertMaterial({ color: c, flatShading: true, ...o }));
    this.stoneM = L(0x8a7a6a); this.darkM = L(0x4a3e34); this.woodM = L(0x7a5a3a); this.strawM = L(0xd8b860); this.thornM = L(0x5a3e30);
    const snap = this.snap = (p) => { p.y = groundAt(p.x, p.z, p.y + 8); return p; };
    // ----- where the grass does not grow: the landing path, round the heart, the mesa, the needle, the folk -----
    const D = (lx, lz) => P('tind', lx, lz), spawnP = D(0, 38), heartP = D(TF.heart.x, TF.heart.z);
    const pathA = D(0, 42), pathB = D(0, 9);
    this.keepOut = [{ c: spawnP, r: 7 }, { c: heartP, r: 8 }, { c: D(TF.mesa.x, TF.mesa.z), r: (TF.mesa.r + 1.3) * Sc }, { c: D(TF.needle.x, TF.needle.z), r: TF.needle.r * Sc + 0.6 }];
    const m = G.voyage?.moors?.tind; if (m) this.keepOut.push({ c: m.shore.clone(), r: 6 });
    const segD = (p, a, b) => { const abx = b.x - a.x, abz = b.z - a.z, t = Math.max(0, Math.min(1, ((p.x - a.x) * abx + (p.z - a.z) * abz) / (abx * abx + abz * abz))); return Math.hypot(p.x - a.x - abx * t, p.z - a.z - abz * t); };
    // ----- the grass: a jittered grid over the heath -----
    const R = mulberry(4091), half = Math.ceil(isl.R * Sc / CS) + 1;
    this.grid = new Map(); const key = (ix, iz) => ix * 1000 + iz;
    for (let ix = -half; ix <= half; ix++) for (let iz = -half; iz <= half; iz++) {
      const x = isl.cx + ix * CS + (R() - 0.5) * CS * 0.5, z = isl.cz + iz * CS + (R() - 0.5) * CS * 0.5, rnd = R();
      const lx = (x - isl.cx) / Sc, lz = (z - isl.cz) / Sc; if (Math.hypot(lx, lz) > isl.R - 2.5) continue;
      const y = groundAt(x, z, isl.cy + 30); if (y === -Infinity || y > isl.cy + TF.base + 3.5) continue; // not on the mesa
      v3.set(x, y, z); if (this.keepOut.some((k) => Math.hypot(x - k.c.x, z - k.c.z) < k.r) || segD(v3, pathA, pathB) < 2.6) continue;
      const c = this.cell('grass', x, y, z, rnd); this.grid.set(key(ix, iz), c.i); c.ix = ix; c.iz = iz; }
    this.nGrass = this.nT;
    // ----- the mesa (east): its cliff is a collider; the first beacon is on top -----
    { const mc = D(TF.mesa.x, TF.mesa.z); colliders.push({ x: mc.x, z: mc.z, r: (TF.mesa.r + 1.2) * Sc - 0.45, top: isl.cy + TF.base + TF.mesa.h - 0.3 });
      this.mesaTop = snap(D(TF.mesa.x, TF.mesa.z)); this.lamp(0, snap(D(TF.mesa.x + 1.5, TF.mesa.z + 1.5)), 'mesa'); }
    // ----- the needle: a stone spire with a heart blossom on top; only a big blaze lifts you that high -----
    { const nc = snap(D(TF.needle.x, TF.needle.z)), r = TF.needle.r * Sc, h = TF.needle.h, g = lv(new THREE.Group()); g.position.copy(nc);
      const body = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.8, r * 1.15, h, 7), this.stoneM); body.position.y = h / 2; g.add(body);
      const cap = new THREE.Mesh(new THREE.CylinderGeometry(r * 0.95, r * 0.8, 0.5, 7), this.darkM); cap.position.y = h; g.add(cap);
      colliders.push({ x: nc.x, z: nc.z, r: r * 1.05, top: nc.y + h - 0.3 }); G.platforms.push({ x: nc.x, z: nc.z, r: r * 0.95, top: nc.y + h + 0.25, bottom: nc.y + h - 0.3, solid: true });
      const bp = nc.clone().setY(nc.y + h + 0.25), Q = G.quests; this.needleTop = bp; Q.blossoms['tind-needle'] = new Blossom('tind-needle', 'tind', bp.clone().setY(bp.y + 1.3), s); Q.summits.push(new Summit('tind-needle', bp, 2.2)); Q.all = Object.values(Q.blossoms); }
    // ----- the north hayrick, and the islet beyond it (the second beacon, and a rick to ride home) -----
    this.rickN = this.rick(snap(D(0, -36)));
    { const ni = ISLANDS.find((i) => i.id === 'tindN'), c = this.nIslet = snap(new THREE.Vector3(ni.cx, ni.cy + 4, ni.cz));
      this.lamp(1, snap(c.clone().add(v3.set(2.5, 0, -2))), 'north'); this.rickHome = this.rick(snap(c.clone().add(v3.set(-2, 0, 2.5)))); }
    // ----- the west: a thatch bridge to the islet, its foot choked with thorns -----
    { const wi = ISLANDS.find((i) => i.id === 'tindW'), z = wi.cz; let ax = isl.cx - 40 * Sc, ay = 0;
      for (let x = ax; x > isl.cx - isl.R * Sc * 1.3; x -= 0.25) { const y = groundAt(x, z, isl.cy + 20); if (y === -Infinity) break; ax = x; ay = y; }
      let bx = wi.cx, by = 0; for (let x = wi.cx; x < wi.cx + wi.R * 1.4; x += 0.25) { const y = groundAt(x, z, wi.cy + 20); if (y === -Infinity) break; bx = x; by = y; }
      const edgeX = ax; ax += 0.3; bx -= 0.8; const n = Math.ceil((ax - bx) / 2.4); this.bridge = [];
      const bm = L(0xc8a050), rope = new THREE.MeshBasicMaterial({ color: 0x5a4028 });
      for (let k = 0; k <= n; k++) { const t = k / n, x = ax + (bx - ax) * t, y = ay + (by - ay) * t - 0.05, c = this.cell('thatch', x, y, z, R());
        const mesh = new THREE.Mesh(new THREE.BoxGeometry(2.6, 0.3, 3.2), bm); mesh.position.set(x, y - 0.15, z); mesh.rotation.y = (R() - 0.5) * 0.06; lv(mesh); c.mesh = mesh; mesh.userData.m0 = bm;
        for (const e of [-1, 1]) { const post = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.1, 1.1, 4), rope); post.position.set(0, 0.6, e * 1.5); mesh.add(post); }
        c.pf = { x, z, r: 1.75, top: y, bottom: y - 0.45, solid: true }; G.platforms.push(c.pf); this.bridge.push(c); }
      this.bridgeA = new THREE.Vector3(ax, ay, z); this.bridgeB = new THREE.Vector3(bx, by, z);
      // the thorns: a tall hedge across the bridge's foot (on land), solid until it burns
      this.thorns = [];
      for (const dz of [-4.8, -2.4, 0, 2.4, 4.8]) { const x = edgeX + 2.0, c = this.cell('thorn', x, groundAt(x, z + dz, ay + 4), z + dz, R()); const g = lv(new THREE.Group()); g.position.set(c.x, c.y, c.z);
        for (let k = 0; k < 7; k++) { const sp = new THREE.Mesh(new THREE.ConeGeometry(0.35, 3.2 + R() * 2.4, 5), this.thornM); sp.position.set((R() - 0.5) * 1.6, 1.6, (R() - 0.5) * 1.6); sp.rotation.set((R() - 0.5) * 0.9, 0, (R() - 0.5) * 0.9); g.add(sp); }
        c.mesh = g; c.col = { x: c.x, z: c.z, r: 1.6, top: c.y + 7 }; colliders.push(c.col); this.thorns.push(c); }
      // boulders along the cliff edge either side, so the thorns are the only way onto the bridge
      for (const e of [-1, 1]) for (let k = 0; k < 4; k++) { const zz = z + e * (8 + k * 2.6); let x = edgeX + 4; for (; x > edgeX - 10; x -= 0.25) if (groundAt(x - 0.25, zz, ay + 6) === -Infinity) break;
        const y = groundAt(x + 0.8, zz, ay + 6), b = new THREE.Mesh(new THREE.DodecahedronGeometry(1.5, 0), this.stoneM); b.position.set(x + 0.8, y + 0.9, zz); b.scale.set(1, 1.6, 1); b.rotation.set(R(), R() * 6, R()); lv(b); colliders.push({ x: x + 0.8, z: zz, r: 1.5, top: y + 4.2 }); }
      const wc = this.wIslet = snap(new THREE.Vector3(wi.cx, wi.cy + 4, wi.cz)); this.lamp(2, snap(wc.clone().add(v3.set(-2.5, 0, -1.5))), 'west'); }
    // ----- link every cell to its neighbours -----
    this.link();
    // ----- tufts and flames, drawn as instances -----
    { const geo = strawGeo(), mat = patchLit(new THREE.MeshLambertMaterial({ color: 0xffffff, vertexColors: true }));
      this.tufts = new THREE.InstancedMesh(geo, mat, this.nGrass + SPARE); this.tufts.count = this.nT; this.tufts.userData.level = 'tind'; this.tufts.frustumCulled = false; s.add(this.tufts);
      for (const c of this.cells) if (c.ti !== undefined) { c.base = (0.85 + c.rnd * 0.5); this.drawTuft(c); }
      const fg = new THREE.ConeGeometry(0.85, 2.4, 6, 1, true); fg.translate(0, 1.2, 0);
      // solid flames, not additive glows: a glow vanishes against a bright heath (the Mistmere lesson)
      this.flames = new THREE.InstancedMesh(fg, new THREE.MeshBasicMaterial({ color: 0xff5a14, transparent: true, opacity: 0.8, depthWrite: false }), this.cells.length + SPARE);
      const cg = new THREE.ConeGeometry(0.5, 1.9, 5); cg.translate(0, 0.95, 0); this.cap = this.cells.length + SPARE; this.cores = new THREE.InstancedMesh(cg, new THREE.MeshBasicMaterial({ color: 0xffd040 }), this.cap);
      for (const im of [this.flames, this.cores]) { im.userData.level = 'tind'; im.frustumCulled = false; s.add(im); m4.makeScale(0, 0, 0); for (let i = 0; i < this.cap; i++) im.setMatrixAt(i, m4); im.count = this.cells.length; } }
    // ----- weathervanes: by the landing and on the heart's knoll -----
    for (const at of [D(5, 33), D(-4, 9)]) { const b = snap(at), g = lv(new THREE.Group()); g.position.copy(b);
      const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.12, 3.6, 5), this.darkM); pole.position.y = 1.8; g.add(pole);
      const arm = new THREE.Group(); arm.position.y = 3.6; g.add(arm); const head = new THREE.Mesh(new THREE.ConeGeometry(0.3, 0.9, 4), new THREE.MeshBasicMaterial({ color: 0xff8a30 })); head.rotation.z = -Math.PI / 2; head.position.x = 0.9; arm.add(head);
      const tail = new THREE.Mesh(new THREE.BoxGeometry(0.7, 0.5, 0.06), this.strawM); tail.position.x = -0.8; arm.add(tail); const rod = new THREE.Mesh(new THREE.BoxGeometry(1.8, 0.06, 0.06), this.darkM); arm.add(rod);
      colliders.push({ x: b.x, z: b.z, r: 0.3, top: b.y + 3.6 }); this.vanes.push({ arm, yaw: -S.wind * Math.PI / 4 }); }
    // ----- the heart, foes -----
    this.heart = new Heart(heartP, s, 1); this.heart.mat.color.setHex(0xff9a50);
    const foes = [[14, 26, 0], [-12, 14, 0], [-16, -26, 1], [18, -24, 0], [-30, 4, 0], [22, 10, 1]].map(([x, z, k]) => { const g = k ? new Gloomwing(P('tind', x, z, 3), s, 'tind') : new Gloomling(P('tind', x, z), s, 'tind'); g.obj.userData.level = 'tind'; return g; });
    G.gloomlings.push(...foes); this.foes = foes;
    this.hud();
  }
  // ----- parts -----
  cell(kind, x, y, z, rnd) { const c = { i: this.cells.length, kind, x, y, z, rnd, st: DRY, t: 0, age: 0, nb: [] }; if (kind === 'grass') c.ti = this.nT++; this.cells.push(c); return c; }
  // a cell added after the isle was built (a dungeon's): grass joins the tufts and the grid; other kinds bring their own mesh
  // (o.mesh) and platform (o.pf). Call relink() once they are all in.
  addCell(kind, x, y, z, o = {}) { if (this.cells.length >= this.cap) return null; const c = this.cell(kind, x, y, z, o.rnd ?? Math.random()); Object.assign(c, o);
    if (kind === 'grass') { if (c.ti >= this.tufts.instanceMatrix.count) { this.nT--; this.cells.pop(); return null; } c.base = 0.85 + c.rnd * 0.5; this.tufts.count = this.nT; const isl = this.isl, k = Math.round((x - isl.cx) / CS) * 1000 + Math.round((z - isl.cz) / CS); if (!this.grid.has(k)) this.grid.set(k, c.i); }
    m4.makeScale(0, 0, 0); this.flames.setMatrixAt(c.i, m4); this.cores.setMatrixAt(c.i, m4); this.flames.count = this.cores.count = this.cells.length; this.drawCell(c); return c; }
  relink() { this.link(); }
  rick(base) { const g = this.lv(new THREE.Group()); g.position.copy(base);
    const body = new THREE.Mesh(new THREE.CylinderGeometry(2.0, 2.4, 3.2, 10), this.strawM); body.position.y = 1.6; g.add(body);
    const top = new THREE.Mesh(new THREE.ConeGeometry(2.2, 2.0, 10), this.strawM); top.position.y = 4.2; g.add(top);
    for (let k = 0; k < 3; k++) { const band = new THREE.Mesh(new THREE.TorusGeometry(2.15 + k * 0.08, 0.06, 4, 18), this.woodM); band.rotation.x = Math.PI / 2; band.position.y = 0.6 + k * 1.1; g.add(band); }
    const c = this.cell('rick', base.x, base.y, base.z, 0.5); c.mesh = g; c.col = { x: base.x, z: base.z, r: 2.3, top: base.y + 4.6 }; colliders.push(c.col); this.ricks.push(c); return c; }
  lamp(i, pos, how) { const b = new Brazier('tind' + i, pos, this.G.scene); b.obj.userData.level = 'tind'; this.lamps[i] = { i, pos: pos.clone(), how, lamp: b }; }
  link() { const C = this.cells, near = CS * 1.6;
    for (const a of C) { a.nb = []; }
    for (let i = 0; i < C.length; i++) { const a = C[i]; for (let j = i + 1; j < C.length; j++) { const b = C[j]; if (Math.abs(a.y - b.y) > 2.6) continue; const dx = b.x - a.x, dz = b.z - a.z; if (Math.abs(dx) > near + 3 || Math.abs(dz) > near + 3) continue;
      const ka = KIND[a.kind], kb = KIND[b.kind]; if ((ka.reach || kb.reach) && a.kind !== b.kind) continue;
      const d = Math.hypot(dx, dz), reach = ka.reach || (near + (a.kind === 'rick' || b.kind === 'rick' ? 2 : 0) - (a.kind === 'thatch' && b.kind === 'thatch' ? 0.4 : 0)); if (d > reach || d < 0.01) continue;
      a.nb.push({ j, x: dx / d, z: dz / d, d: Math.max(1, d / CS) }); b.nb.push({ j: i, x: -dx / d, z: -dz / d, d: Math.max(1, d / CS) }); } } }
  // the tuft nearest a point (grass only), or null
  nearest(x, z, r = CS) { const isl = this.isl, ix = Math.round((x - isl.cx) / CS), iz = Math.round((z - isl.cz) / CS); let best = null, bd = r;
    for (let a = -1; a <= 1; a++) for (let b = -1; b <= 1; b++) { const i = this.grid.get((ix + a) * 1000 + iz + b); if (i === undefined) continue; const c = this.cells[i], d = Math.hypot(c.x - x, c.z - z); if (d < bd) { bd = d; best = c; } }
    return best; }
  // ----- drawing -----
  drawTuft(c) { if (c.ti === undefined) return; const k = c.st === ASH ? Math.max(0.18, Math.min(1, c.t / REGROW)) : 1, sc = c.base;
    q4.setFromAxisAngle(v3.set(0, 1, 0), c.rnd * 6.283); s3.set(sc, sc * (c.st === ASH ? Math.min(0.22, k * 0.6) + (k >= 1 ? 1 : 0) : c.st === WET ? 0.9 : 1), sc); m4.compose(v3.set(c.x, c.y - 0.05, c.z), q4, s3); this.tufts.setMatrixAt(c.ti, m4);
    if (c.st === ASH) col.copy(COL.ash); else if (c.st === WET) col.copy(COL.wet); else if (c.st === BURN) col.setHex(0x8a3a18); else col.copy(COL.dry).lerp(COL.dry2, c.rnd);
    this.tufts.setColorAt(c.ti, col); this.dirty = true; }
  drawCell(c) { if (c.ti !== undefined) return this.drawTuft(c);
    if ((c.kind === 'thatch' || c.kind === 'fuse' || c.kind === 'straw') && c.mesh) { c.mesh.visible = c.st !== ASH; c.mesh.material = c.st === WET ? this.wetThatch || (this.wetThatch = patchLit(new THREE.MeshLambertMaterial({ color: 0x6a7a40, flatShading: true }))) : c.st === BURN ? this.burnThatch || (this.burnThatch = new THREE.MeshLambertMaterial({ color: 0x6a2a10, emissive: 0x401000 })) : c.mesh.userData.m0 || (c.mesh.userData.m0 = c.mesh.material); if (c.pf) c.pf.solid = c.st !== ASH; }
    if (c.kind === 'thorn') { c.mesh.visible = c.st !== ASH; c.col.top = c.st === ASH ? -1e9 : c.y + 7; }
    if (c.kind === 'rick') { c.mesh.visible = c.st !== ASH; c.col.top = c.st === ASH ? -1e9 : c.y + 4.6; } }
  // ----- the fire -----
  get wind() { return this.G.state.tind.wind; }
  windV() { return windDir(this.wind); }
  blocked(c) { for (const p of this.pillars) if (Math.hypot(c.x - p.x, c.z - p.z) < p.r + 1.1) return true; return false; }
  ignite(c, quiet) { if (c.st !== DRY || this.blocked(c)) return false; c.st = BURN; c.age = 0; this.burning.push(c); this.drawCell(c);
    if (!quiet && this.G.time - (this.crackT || 0) > 0.4) { this.crackT = this.G.time; sfx('brazier', 0.5); }
    for (const f of this.onBurn) f(c); return true; }
  wet(c) { if (c.st === ASH) return false; const was = c.st; if (was === BURN) this.burning.splice(this.burning.indexOf(c), 1); c.st = WET; c.t = WET_T; if (!this.timed.includes(c)) this.timed.push(c); this.drawCell(c); this.hideFlame(c); return was === BURN || was === DRY; }
  hideFlame(c) { m4.makeScale(0, 0, 0); this.flames.setMatrixAt(c.i, m4); this.cores.setMatrixAt(c.i, m4); this.flamesDirty = true; }
  step() { const w = this.windV(), out = [];
    this.pillars = (this.G.spells?.pillars || []).filter((p) => p.life > 0 && Math.abs(p.base - this.isl.cy - TF.base) < 30);
    for (let k = this.burning.length - 1; k >= 0; k--) { const c = this.burning[k]; c.age += TICK;
      if (this.blocked(c) || c.age >= KIND[c.kind].burn) { this.burning.splice(k, 1); c.st = ASH; c.t = 0; this.timed.push(c); this.drawCell(c); this.hideFlame(c); continue; }
      for (const n of c.nb) { const o = this.cells[n.j]; if (o.st !== DRY) continue; if (c.age >= delayFor(n.x * w.x + n.z * w.z) * n.d * (KIND[c.kind].slow || 1)) out.push(o); } }
    for (const o of out) this.ignite(o, true);
    for (let k = this.timed.length - 1; k >= 0; k--) { const c = this.timed[k];
      if (c.st === WET) { c.t -= TICK; if (c.t <= 0) { c.st = DRY; this.timed.splice(k, 1); this.drawCell(c); } }
      else if (c.st === ASH) { if (c.kind === 'thorn' && this.G.state.tind.lamps[2]) continue; c.t += TICK; const rg = KIND[c.kind].regrow; if (c.ti !== undefined && Math.floor(c.t / 4) !== Math.floor((c.t - TICK) / 4)) this.drawCell(c);
        if (c.t >= rg && !this.underPlayer(c)) { c.st = DRY; this.timed.splice(k, 1); this.drawCell(c); if (c.kind !== 'grass') burst(v3.set(c.x, c.y + 1, c.z), { n: 14, color: 0xd8b860, speed: 2, life: 0.6, size: 0.4 }); } }
      else this.timed.splice(k, 1); } }
  underPlayer(c) { const p = this.G.player.pos; return Math.hypot(p.x - c.x, p.z - c.z) < 2.6 && Math.abs(p.y - c.y) < 3; }
  // how high the hot air over a point reaches (or 0 if there is none): more fire round you, a taller column
  liftTop(x, z, y) { let n = 0, near = Infinity, rick = null, nc = null;
    for (const L of this.lifts) if (L.on() && Math.hypot(x - L.x, z - L.z) < L.r && y > L.y0 - 0.5 && y < L.top + 2) { this.fromRick = true; return L.top; } // a dungeon's chimney
    for (const c of this.burning) { if (Math.abs(c.y - y) > 40 || KIND[c.kind].noLift || c.y > y + 1.5) continue; const d = Math.hypot(c.x - x, c.z - z); if (c.kind === 'rick' && d < 3.4) rick = c; if (d < 7) n++; if (d < near) { near = d; nc = c; } }
    this.fromRick = !!rick; if (rick) return rick.y + 30;
    if (near > 3.0) return 0; return nc.y + Math.min(34, 5 + 1.8 * n); } // from the fire's own height (a fire up on a floor lifts from there)
  // is there fire upwind of a point, close enough for its smoke to reach it?
  smokes(pos, R = 9) { const w = this.windV(); for (const c of this.burning) { const dx = pos.x - c.x, dz = pos.z - c.z, d = Math.hypot(dx, dz); if (d < R && d > 0.5 && (dx * w.x + dz * w.z) / d > 0.6 && Math.abs(pos.y - c.y) < 5) return true; } return false; }
  burningAt(pos, r = 1.8) { for (const c of this.burning) if (Math.hypot(c.x - pos.x, c.z - pos.z) < r && Math.abs(c.y - pos.y) < 3) return c; return null; }
  igniteAt(pos, r) { let hit = false; for (const c of this.cells) if (c.st === DRY && Math.hypot(c.x - pos.x, c.z - pos.z) < r && Math.abs(c.y - pos.y) < 3) if (this.ignite(c)) hit = true; return hit; }
  setWind(k, quiet) { const G = this.G, S = G.state.tind; k = ((k % 8) + 8) % 8; if (S.wind === k && !quiet) { G.ui.hint(`The wind blows ${WIND_NAME[k]}`, 1.5); return; } S.wind = k;
    if (quiet) return; sfx('windmill'); G.ui.hint(`The wind turns: it blows ${WIND_NAME[k]} now`, 2.5); G.hintOnce('tind-wind', 'A gust turns the wind on Tinderfell to the way you face. Fire runs fast with the wind, slowly across it, and never against it. The weathervanes show it.', 9); G.save(); }
  // ----- the beacons -----
  lightLamp(i) { const G = this.G, S = G.state.tind, l = this.lamps[i]; if (!l || S.lamps[i]) return; S.lamps[i] = 1; l.lamp.light(G, true); sfx('brazier');
    burst(l.lamp.top, { n: 60, color: 0xffb060, speed: 8, life: 1.1, size: 0.5, up: 3 }); const n = S.lamps.filter(Boolean).length; this.heart.setProgress(n); sfx('heart'); rumble(0.8, 0.6, 300);
    if (n < 3) { G.ui.banner('a beacon burns', `${n} of 3`, 'Its light finds the heart'); G.ui.objective(`Light the three beacons of Tinderfell &nbsp; ${n} / 3`, 9); } else { G.ui.banner('all three burn', 'The Tinder Heart stirs', 'Go to the heart'); G.ui.objective('Wake the Tinder Heart', 14); }
    G.save(); }
  // ----- hooks -----
  here() { return this.G.level === 'tind'; }
  fireAt(pos, r) { if (!this.here()) return false; let hit = false;
    for (const l of this.lamps) if (!l.lamp.lit && l.lamp.top.distanceTo(pos) < r + 1.2) { this.lightLamp(l.i); return true; }
    for (const c of this.ricks) if (c.st === DRY && Math.hypot(c.x - pos.x, c.z - pos.z) < r + 2.6 && pos.y > c.y - 0.5 && pos.y < c.y + 5.5) { this.ignite(c); G_hint(this.G); return true; }
    for (const c of this.cells) { if (c.st !== DRY || c.kind === 'rick' || c.noLight) continue; const d = Math.hypot(c.x - pos.x, c.z - pos.z); const dy = pos.y - c.y; if (d < r + (c.kind === 'thorn' ? 2 : 1.6) && (c.kind === 'thorn' ? Math.abs(dy - 1.6) < 3 : dy < 0.3 && dy > -1.2)) { if (this.ignite(c)) hit = true; } } // a bolt lights grass only down at its roots, so one aimed past it flies on
    if (hit) this.G.hintOnce('tind-fire', 'The grass is alight, and the fire runs with the wind. Over burning grass the hot air lifts you: the more of it alight, the higher.', 9);
    return hit; }
  waterAt(pos, r) { if (!this.here()) return false; let hit = false;
    for (const c of this.cells) if (c.st !== ASH && c.kind !== 'thorn' && Math.hypot(c.x - pos.x, c.z - pos.z) < r + 2.6 && Math.abs(c.y - pos.y) < 3) { if (c.st === BURN) burst(v3.set(c.x, c.y + 1, c.z), { n: 10, color: 0xc8d8e8, speed: 3, life: 0.6, size: 0.45, up: 1 }); if (this.wet(c)) hit = true; }
    if (hit) { sfx('splash', 0.6); this.G.hintOnce('tind-wet', 'Wet grass will not burn for a while, and a fire that reaches it goes out.', 7); }
    return hit; }
  gust(pl, f) { if (!this.here() || this.G.ray?.riding) return; const a = Math.atan2(f.z, f.x); this.setWind(Math.round(a / (Math.PI / 4))); }
  targets(consider, wantFire, wantWater) { if (!this.here()) return; const G = this.G, pl = G.player, kind = wantFire ? 'fire' : wantWater ? 'water' : G.spells.kind;
    if (kind === 'fire' || kind === 'ember') { for (const l of this.lamps) if (!l.lamp.lit && Math.abs(l.lamp.top.y - pl.pos.y) < 6) consider(l.lamp.top.clone(), 0.3);
      for (const c of this.ricks) if (c.st === DRY && Math.abs(c.y - pl.pos.y) < 5) consider(v3.set(c.x, c.y + 1.6, c.z).clone(), 0.1);
      for (const c of this.thorns) if (c.st === DRY && Math.abs(c.y - pl.pos.y) < 5) consider(v3.set(c.x, c.y + 1.6, c.z).clone(), 0.05);
      const f = pl.facing(), c = this.nearest(pl.pos.x + f.x * 4.5, pl.pos.z + f.z * 4.5); if (c && c.st === DRY && Math.abs(c.y - pl.pos.y) < 2.5) consider(v3.set(c.x, c.y + 0.2, c.z).clone(), -0.45); }
    if (kind === 'water' || kind === 'tide') { const f = pl.facing(); let best = null, bd = 9; for (const c of this.burning) { const dx = c.x - pl.pos.x, dz = c.z - pl.pos.z, d = Math.hypot(dx, dz); if (d < bd && (dx * f.x + dz * f.z) / (d || 1) > 0.5) { bd = d; best = c; } } if (best) consider(v3.set(best.x, best.y + 0.3, best.z).clone(), -0.2);
      for (const c of this.bridge) if (c.st === DRY && Math.hypot(c.x - pl.pos.x, c.z - pl.pos.z) < 9 && Math.abs(c.y - pl.pos.y) < 3) { consider(v3.set(c.x, c.y + 0.2, c.z).clone(), -0.3); break; } } }
  solidHit(pos) { if (!this.here()) return false; for (const c of this.bridge) if (c.pf.solid && Math.abs(pos.x - c.x) < 1.4 && Math.abs(pos.z - c.z) < 1.7 && pos.y < c.y + 0.3 && pos.y > c.y - 0.8) return true; return false; } // a splash lands on the bridge
  pound() {}
  interact() { return null; }
  lights() { return this.lamps.map((l) => l.lamp); }
  restore() { const G = this.G, S = G.state.tind; this.lamps.forEach((l, i) => { if (S.lamps[i]) l.lamp.light(G, true); }); this.heart.setProgress(S.lamps.filter(Boolean).length);
    if (S.lamps[2]) for (const c of this.thorns) { c.st = ASH; c.t = 0; this.drawCell(c); } this.vanes.forEach((v) => v.yaw = -S.wind * Math.PI / 4); }
  // ----- the wind on the HUD: an arrow turned to the camera -----
  hud() { const bar = document.createElement('div'); bar.style.cssText = 'position:absolute;left:0;top:10.5vh;display:none;align-items:center;gap:1vh;font:2.2vh sans-serif;color:#ffe8c8;text-shadow:0 1px 3px #000';
    bar.innerHTML = '<span class="warr" style="display:inline-block;font-size:3.4vh;color:#ff9a40">&#10148;</span><span class="wlab"></span>';
    (document.getElementById('hud') || document.body).appendChild(bar); this.bar = bar; this.arr = bar.querySelector('.warr'); this.lab = bar.querySelector('.wlab'); }
  // ----- the frame -----
  update(dt) {
    const G = this.G; this.t += dt; this.heart.update(dt, G); for (const l of this.lamps) l.lamp.update?.(dt, G);
    const here = this.here(); this.bar.style.display = here && !G.cut && !G.mapView ? 'flex' : 'none'; if (!here) return;
    const S = G.state.tind, w = this.windV(), pl = G.player, p = pl.pos;
    this.acc += dt; let n = 0; while (this.acc >= TICK && n++ < 4) { this.acc -= TICK; this.step(); }
    // flames flicker; sparks rise and smoke drifts downwind
    for (const c of this.burning) { const k = Math.min(1, c.age / 0.4) * Math.min(1, (KIND[c.kind].burn - c.age) / 0.6), big = c.kind === 'rick' ? 2.6 : c.kind === 'thorn' ? 1.6 : 1, fl = (0.8 + Math.sin(this.t * 17 + c.i * 1.7) * 0.2) * k * big;
      q4.setFromAxisAngle(v3.set(0, 1, 0), c.rnd * 6.283); s3.set(fl, fl * (1.1 + Math.sin(this.t * 11 + c.i) * 0.25), fl); m4.compose(v3.set(c.x, c.y, c.z), q4, s3); this.flames.setMatrixAt(c.i, m4); s3.multiplyScalar(0.8); s3.y *= 1.2; m4.compose(v3, q4, s3); this.cores.setMatrixAt(c.i, m4); }
    if (this.burning.length || this.flamesDirty) { this.flames.instanceMatrix.needsUpdate = true; this.cores.instanceMatrix.needsUpdate = true; this.flamesDirty = false; }
    if (this.dirty) { this.tufts.instanceMatrix.needsUpdate = true; if (this.tufts.instanceColor) this.tufts.instanceColor.needsUpdate = true; this.dirty = false; }
    const nb = this.burning.length; for (let k = 0; k < Math.min(nb, 10); k++) { if (Math.random() > dt * 30) continue; const c = this.burning[Math.floor(Math.random() * nb)];
      spawn(v3.set(c.x + (Math.random() - 0.5) * 2, c.y + 1.2, c.z + (Math.random() - 0.5) * 2), { x: w.x * 2, y: 4 + Math.random() * 4, z: w.z * 2 }, { color: Math.random() < 0.5 ? 0xffb040 : 0xff6a20, life: 0.8, size: 0.4 });
      if (Math.random() < 0.5) spawn(v3.set(c.x, c.y + 2.5, c.z), { x: w.x * 4, y: 2.2, z: w.z * 4 }, { color: 0x9a9088, life: 2.4, size: 0.8, drag: 0.02 }); }
    // a word when you first come near each puzzle
    const near = (q, r) => q && Math.hypot(p.x - q.x, p.z - q.z) < r;
    if (!S.lamps[0] && near(this.mesaTop, 20)) G.hintOnce('tind-mesa', 'The beacon is up on the mesa. One burning tuft will not lift you that high: bring a whole field of fire to the cliff foot. Turn the wind toward the mesa and light the grass upwind.', 10);
    if (!S.lamps[2] && this.thorns[2].st !== ASH && near(this.thorns[2], 12)) G.hintOnce('tind-thorns', 'Thorns choke the thatch bridge. Burn them, but mind the wind: fire runs along thatch too. Turn the wind away from the bridge, or soak the bridge first.', 10);
    if (!S.lamps[1] && near(this.rickN, 10)) G.hintOnce('tind-rickn', 'A hayrick burns long, and its hot air goes very high. Turn the wind north first: a glider rides the wind all the way to the islet.', 10);
    if (near(this.needleTop, 12) && !G.state.blossoms?.['tind-needle']) G.hintOnce('tind-needle', 'Only a great blaze lifts you this high. Light the grass far upwind, so the wind builds the fire before it reaches the needle.', 10);
    // the hot air
    const top = G.ray?.riding ? 0 : this.liftTop(p.x, p.z, p.y); if (top && p.y < top) { pl.lift = Math.max(pl.lift, 17); if (pl.grounded) { pl.vel.y = 9; pl.grounded = false; pl.standingOn = null; } G.hintOnce('tind-lift', 'The hot air has you. The bigger the blaze under you, the higher it carries you.', 6); }
    // the feat: ride a grass fire's hot air (not a hayrick's) for ten seconds in one flight
    if (pl.grounded || G.ray?.riding) this.surfT = 0; else if (top && !this.fromRick) { this.surfT = (this.surfT || 0) + dt; if (this.surfT >= SURF_T) this.surfAt = G.time; }
    // the wind carries a glider
    if (pl.gliding && !pl.grounded && !G.cut) { p.x += w.x * WINDV * dt; p.z += w.z * WINDV * dt; }
    // gloomlings burn
    for (const g of this.foes) { if (g.dead || (g.burnT = (g.burnT || 0) - dt) > 0) continue; const c = this.burningAt(g.pos, 1.8); if (c) { g.burnT = 0.8; g.damage(1, v3.set(c.x, c.y, c.z).clone(), G, 6); } }
    // the weathervanes, and seed fluff on the wind round you
    const yaw = -S.wind * Math.PI / 4; for (const v of this.vanes) { let d = yaw - v.yaw; d = Math.atan2(Math.sin(d), Math.cos(d)); v.yaw += d * Math.min(1, dt * 3); v.arm.rotation.y = v.yaw + Math.sin(this.t * 3) * 0.05; }
    if (Math.random() < dt * 8) spawn(v3.set(p.x - w.x * 14 + (Math.random() - 0.5) * 20, p.y + 1 + Math.random() * 5, p.z - w.z * 14 + (Math.random() - 0.5) * 20), { x: w.x * 6, y: 0.3, z: w.z * 6 }, { color: 0xfff0d0, life: 4, size: 0.16, drag: 0 });
    const cam = G.cam; if (cam) { v3.set(-Math.sin(cam.yaw), 0, -Math.cos(cam.yaw)); const a = Math.atan2(w.x * v3.z - w.z * v3.x, w.x * v3.x + w.z * v3.z); this.arr.style.transform = `rotate(${(-a * 180 / Math.PI - 90).toFixed(0)}deg)`; } this.lab.textContent = `Wind: ${WIND_NAME[S.wind]}`;
  }
}
function G_hint(G) { G.hintOnce('tind-rick', 'A hayrick burns long and its hot air rises very high. Ride it up, then glide with the wind.', 8); }

function mergeAll(parts0) { const parts = parts0.map((g) => g.index ? g.toNonIndexed() : g); let n = 0; for (const g of parts) n += g.attributes.position.count; const pos = new Float32Array(n * 3), nor = new Float32Array(n * 3); let o = 0;
  for (const g of parts) { g.computeVertexNormals(); pos.set(g.attributes.position.array, o * 3); nor.set(g.attributes.normal.array, o * 3); o += g.attributes.position.count; }
  const geo = new THREE.BufferGeometry(); geo.setAttribute('position', new THREE.BufferAttribute(pos.slice(0, o * 3), 3)); geo.setAttribute('normal', new THREE.BufferAttribute(nor.slice(0, o * 3), 3)); return geo; }
function mulberry(seed) { let a = seed >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

// a tuft of dry grass: arching blades, darker at the foot, some with a seed head
function strawGeo() { const pos = [], nor = [], col = [], idx = []; for (let k = 0; k < 19; k++) { const a = k * 2.4, r = 0.16 + 0.24 * Math.sqrt(k) * 0.95, h = 0.95 + (k * 7 % 5) * 0.17, ln = 0.16 + (k % 3) * 0.13, f = a + 1.2 + k * 1.7, w = 0.062, bx = Math.cos(a) * r, bz = Math.sin(a) * r, dx = Math.cos(a * 1.3 + 0.6), dz = Math.sin(a * 1.3 + 0.6), sx = Math.cos(f) * w, sz = Math.sin(f) * w, b = pos.length / 3;
    for (const [t, ww, q] of [[0, 1, 0.5], [0.55, 0.85, 0.85], [k % 2 ? 0.8 : 1, k % 2 ? 1.5 : 0, 1.05], ...(k % 2 ? [[1.08, 0, 1.2]] : [])]) { const l = ln * t * t * 1.7; for (const s of ww ? [-1, 1] : [0]) { pos.push(bx + dx * l + sx * ww * s, h * t, bz + dz * l + sz * ww * s); nor.push(dx * 0.3, 0.92, dz * 0.3); col.push(q, q * 0.97, q * 0.86); } }
    idx.push(b, b + 1, b + 2, b + 1, b + 3, b + 2); if (k % 2) idx.push(b + 2, b + 3, b + 4, b + 3, b + 5, b + 4, b + 4, b + 5, b + 6); else idx.push(b + 2, b + 3, b + 4); }
  const g = new THREE.BufferGeometry(); for (const [n, d] of [['position', pos], ['normal', nor], ['color', col]]) g.setAttribute(n, new THREE.Float32BufferAttribute(d, 3)); g.setIndex([...idx, ...idx.slice().reverse()]); return g; } // both faces share one normal, so no blade goes dark from behind
