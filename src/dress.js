// The undergrowth: small things that grow or lie on the ground of each world, so no meadow, beach or moor is bare.
// Only decoration: nothing here can be bumped into, and it keeps clear of paths, water and everything the puzzles use.
// It also tells the grass which spots are taken, so blades do not poke through a plate or a stone floor.
import * as THREE from 'three';
import { ISLANDS, LEVEL_OF, colliders, distToPaths, edgeR, groundAt, localH, rng, surface, world } from './world.js';
import { patchLit } from './shaders.js';
import { clump, capGeo, flowerGeo, leafMat, plant } from './flora.js';
import { softRock } from './soften.js';

const CELL = 0.5, taken = new Set(), key = (x, z) => Math.round(x / CELL) * 100003 + Math.round(z / CELL);
const mark = (x0, x1, z0, z1) => { for (let x = x0; x <= x1 + CELL * 0.5; x += CELL) for (let z = z0; z <= z1 + CELL * 0.5; z += CELL) taken.add(key(x, z)); };
const near = (x, z, r) => { for (let i = -r; i <= r; i += CELL) for (let j = -r; j <= r; j += CELL) if (taken.has(key(x + i, z + j))) return true; return false; };

// ---------- the plants ----------
const build = () => ({ pos: [], nor: [], col: [], idx: [] });
const geo = (o) => { const g = new THREE.BufferGeometry(); for (const [n, a] of [['position', o.pos], ['normal', o.nor], ['color', o.col]]) g.setAttribute(n, new THREE.Float32BufferAttribute(a, 3)); g.setIndex(o.idx); return g; };
const put = (o, p, n, c) => { o.pos.push(...p); o.nor.push(...n); o.col.push(...(c.length ? c : [c, c, c])); return o.pos.length / 3 - 1; };
function strips(n, len, w, rise, droop, seg, leafy, seed) { // n arching blades round a middle
  const o = build(); for (let i = 0; i < n; i++) { const a = i / n * 6.283 + Math.sin(i * 7 + seed) * 0.4, l = len * (0.75 + 0.35 * Math.abs(Math.sin(i * 3.3 + seed))), c = Math.cos(a), s = Math.sin(a);
    for (let k = 0; k <= seg; k++) { const t = k / seg, r = l * t, y = rise * l * (t - droop * t * t), ww = w * (leafy ? Math.sin(Math.PI * Math.min(0.96, 0.12 + t * 0.88)) * (k % 2 ? 1 : 0.55) : 1 - t * 0.92), q = 0.45 + 0.65 * t, b = o.pos.length / 3; for (const sd of [-1, 1]) put(o, [c * r - s * ww * sd, y + 0.02, s * r + c * ww * sd], [c * 0.25, 0.95, s * 0.25], q); if (k) o.idx.push(b - 2, b - 1, b, b - 1, b + 1, b); } }
  return geo(o); }
function join(...list) { const o = build(); for (const [g, c, m] of list) { const h = g.clone(); if (m) h.applyMatrix4(m); const p = h.attributes.position, n = h.attributes.normal, k = h.attributes.color, b = o.pos.length / 3; for (let i = 0; i < p.count; i++) put(o, [p.getX(i), p.getY(i), p.getZ(i)], [n.getX(i), n.getY(i), n.getZ(i)], [0, 1, 2].map((j) => c[j] * (k ? k.getX(i) : 1))); for (let i = 0; i < (h.index ? h.index.count : p.count); i++) o.idx.push(b + (h.index ? h.index.getX(i) : i)); } return geo(o); }
const M = (x, y, z, sx, sy = sx, sz = sx, rx = 0, ry = 0, rz = 0) => new THREE.Matrix4().compose(new THREE.Vector3(x, y, z), new THREE.Quaternion().setFromEuler(new THREE.Euler(rx, ry, rz)), new THREE.Vector3(sx, sy, sz));
const W = [1, 1, 1];
const KINDS = {
  pebble: () => join([softRock(1, 1, 3), W, M(0, 0.1, 0, 0.34, 0.22, 0.28)], [softRock(1, 1, 5), [0.85, 0.85, 0.85], M(0.42, 0.05, 0.18, 0.17, 0.12, 0.15)]),
  fern: () => strips(9, 0.95, 0.16, 1.05, 0.72, 6, true, 1),
  tuft: () => strips(11, 0.62, 0.045, 1.7, 0.42, 3, false, 2),
  bush: () => clump(90, 0.3),
  flower: () => flowerGeo().clone().scale(1.35, 1.05, 1.35).translate(0, 0.66, 0),
  shroom: () => join([new THREE.CylinderGeometry(0.05, 0.08, 0.3, 7), [1.5, 1.4, 1.3], M(0, 0.13, 0, 1)], [capGeo(), W, M(0, 0.27, 0, 0.19, 0.15)], [new THREE.CylinderGeometry(0.03, 0.05, 0.18, 6), [1.5, 1.4, 1.3], M(0.2, 0.07, 0.08, 1)], [capGeo(), W, M(0.2, 0.15, 0.08, 0.11, 0.1)]),
  coral: () => join(...[0, 1, 2, 3, 4].flatMap((i) => { const a = i * 1.256, h = 0.5 + (i % 3) * 0.18; return [[new THREE.CylinderGeometry(0.045, 0.08, h, 7), W, M(Math.cos(a) * 0.13, h * 0.45, Math.sin(a) * 0.13, 1, 1, 1, Math.sin(a) * 0.45, 0, -Math.cos(a) * 0.45)], [new THREE.SphereGeometry(0.075, 8, 6), [1.35, 1.3, 1.3], M(Math.cos(a) * (0.13 + h * 0.22), h * 0.9, Math.sin(a) * (0.13 + h * 0.22), 1)]]; })),
  star: () => join(...[0, 1, 2, 3, 4].map((i) => [new THREE.ConeGeometry(0.1, 0.36, 6), W, M(Math.cos(i * 1.2566) * 0.15, 0.05, Math.sin(i * 1.2566) * 0.15, 1, 1, 0.5, Math.PI / 2, -i * 1.2566 + Math.PI / 2, 0, 'YXZ')]), [new THREE.SphereGeometry(0.12, 8, 5), W, M(0, 0.05, 0, 1, 0.5, 1)]),
  lump: () => new THREE.SphereGeometry(1, 14, 7, 0, 6.2832, 0, 1.7).translate(0, -0.25, 0).scale(0.8, 0.42, 0.65),
};
const LEAFY = { fern: 1, tuft: 1, bush: 1, flower: 1 };
// what grows where: [kind, how many on a big isle, colours, smallest, largest]
const GREEN = [0x6f9a3e, 0x82a848, 0x5c8a3c], PET = [0xfff2a8, 0xff9ec4, 0xffffff, 0xb9a2ff, 0xffb86b];
const GROWS = {
  home: [['fern', 30, GREEN, 0.7, 1.2], ['bush', 16, GREEN, 0.5, 0.9]], main: [['fern', 90, [0xa88a34, 0xb8742c, 0x8a9a3a], 0.7, 1.3], ['bush', 60, [0xc8772a, 0xb89a34, 0x8a9a3a], 0.5, 1], ['shroom', 60, [0xc8502c, 0xd89a4a], 0.8, 1.5]],
  mist: [['fern', 150, [0x4f9468, 0x5fa678, 0x3f8060], 0.8, 1.6], ['bush', 50, [0x4f9468, 0x6fb08a], 0.5, 1.1], ['pebble', 60, [0x8a9298], 0.7, 1.5]],
  gale: [['tuft', 160, [0xc8b860, 0xa8b850], 0.9, 1.7], ['flower', 120, [0xffffff, 0xfff2a8, 0xa8d0ff], 0.9, 1.2], ['pebble', 60, [0x9a968e], 0.7, 1.6]],
  dusk: [['flower', 170, [0xc89aff, 0xff9ec4, 0xffd0e8], 0.9, 1.3], ['bush', 60, [0xa868a8, 0xc880a8, 0x7a68b0], 0.5, 1.1], ['fern', 60, [0x7a8a5a, 0x8a7a8a], 0.8, 1.3]],
  hush: [['flower', 140, [0xffffff, 0xf0d0f0], 0.9, 1.2], ['tuft', 100, [0xb0b890, 0xc0b0c0], 0.9, 1.5], ['pebble', 60, [0x8a8494], 0.7, 1.6]],
  cinder: [['pebble', 170, [0x7a6466, 0x8a6e68, 0x5e4e54], 0.7, 2.2], ['tuft', 40, [0xb85a30, 0x8a4a3a], 0.7, 1.2]],
  rime: [['lump', 90, [0xf0f6fc, 0xdce8f4], 0.6, 1.7], ['tuft', 90, [0xb8a888, 0x9aa8a8], 0.8, 1.3], ['pebble', 70, [0x8494ac], 0.7, 1.7]],
  gliss: [['lump', 90, [0xf4f8fc, 0xdce8f2], 0.6, 1.7], ['tuft', 90, [0xb0a488, 0x9aa8b0], 0.8, 1.3], ['pebble', 60, [0x8a96a8], 0.7, 1.6]],
  clock: [['fern', 170, [0x7a9a34, 0x5c8a30, 0x8aa040], 0.8, 1.8], ['shroom', 70, [0xd0553a, 0xe0a040], 0.9, 1.8], ['bush', 40, [0x6a9030, 0x88a03c], 0.5, 1]],
  tide: [['pebble', 150, [0xa8a49a, 0x8a9498, 0xd8c8a8], 0.6, 1.8], ['star', 60, [0xe87a4a, 0xe8a05a, 0xd8608a], 0.8, 1.5], ['tuft', 70, [0x6aa060, 0x9ab070], 0.9, 1.5]],
  bub: [['coral', 130, [0xff8aa0, 0xffa878, 0xc890e0, 0x7ad0c8], 0.8, 1.9], ['star', 60, [0xf0905a, 0xe870a0], 0.9, 1.6], ['pebble', 90, [0xd8ccc0, 0x9ac0c0], 0.6, 1.4], ['tuft', 70, [0x4aa890, 0x60b888], 1, 1.8]],
  dune: [['tuft', 130, [0xb8a050, 0x9a9a4a, 0xc8a868], 0.9, 1.7], ['pebble', 130, [0xc89a60, 0xa87a50], 0.6, 1.9], ['flower', 40, [0xff8a6a, 0xffe08a], 0.9, 1.2]],
  moon: [['pebble', 150, [0x8a90b0, 0x6a6e90], 0.6, 2]], prism: [['tuft', 150, [0x8a6ad8, 0x5ab8c8, 0xc08ae0], 0.9, 1.7], ['pebble', 90, [0x7a5aa8, 0x5a4a88], 0.7, 1.7], ['flower', 60, [0xa8f0f0, 0xffc0ff], 0.9, 1.3]],
  bloom: [['fern', 150, [0x3f8a34, 0x57a03a, 0x2f7a3a], 1, 2], ['flower', 150, [0xff6a8a, 0xffc04a, 0xff9ad8, 0xffffff], 1, 1.6], ['bush', 60, [0x3f8a34, 0x68a838], 0.6, 1.3]],
  storm: [['tuft', 150, [0x7a9080, 0x8a9a70], 0.9, 1.7], ['bush', 50, [0x4a6a5a, 0x6a5a80], 0.4, 0.9], ['pebble', 100, [0x5a6478, 0x707a8a], 0.7, 1.9], ['flower', 60, [0xb8c8ff, 0xffffff], 0.9, 1.1]],
  echo: [['flower', 160, [0xffffff, 0xd8f0ff, 0xf0e8c0], 0.9, 1.2], ['fern', 70, [0x7aa088, 0x90b094], 0.8, 1.4], ['pebble', 80, [0xc0ccc0, 0xa0b0a8], 0.6, 1.6]],
  cap: [['shroom', 170, [0xd86a9a, 0x9a6ae0, 0xe8a04a, 0x6ad0c8], 1, 2.4], ['fern', 130, [0x4a7a58, 0x6a5a90, 0x3f7060], 0.8, 1.7], ['pebble', 40, [0x5a5068], 0.7, 1.4]],
  tee: [['flower', 304, PET, 0.9, 1.3], ['bush', 60, [0x8aa040, 0xb0a040], 0.4, 1.35], ['pebble', 50, [0xb09a78], 0.6, 1.4]],
  roll: [['tuft', 90, [0xa8a070, 0x8a9a5a], 0.9, 1.5], ['bush', 75, [0x8a6a90, 0x7a8a50], 0.35, 1.05], ['pebble', 120, [0x9a968c, 0x7a7870], 0.7, 2]],
  ring: [['flower', 247, [0xc8a8ff, 0xffffff, 0x9ad8e0], 0.9, 1.3], ['fern', 60, [0x4a7a68, 0x6a8a60], 0.8, 1.3], ['pebble', 70, [0x9088a0], 0.7, 1.7]],
  year: [['pebble', 90, [0xa8a090], 0.7, 1.6]],
  tind: [['pebble', 60, [0xa8865a], 0.7, 1.5]],
  weir: [['fern', 110, [0x4a9a4a, 0x5faa54], 0.8, 1.5], ['flower', 247, [0xffffff, 0xffe070, 0x9ac8ff], 0.9, 1.3], ['pebble', 70, [0xa0a49c], 0.7, 1.6]],
  wool: [['flower', 361, PET, 0.9, 1.3], ['tuft', 70, [0xb8c070, 0xa088b0], 0.9, 1.4], ['pebble', 50, [0xc8c0b0], 0.7, 1.7]],
  trun: [['tuft', 140, [0xc0a858, 0xa89a50], 0.9, 1.5], ['pebble', 130, [0xb87a50, 0x9a8070], 0.7, 2], ['bush', 45, [0x9a9040, 0xa87a40], 0.4, 1.2]],
  lode: [['tuft', 110, [0x7a8a88, 0x8a8a6a], 0.9, 1.5], ['pebble', 130, [0x5a6070, 0x7a5a50], 0.7, 2], ['flower', 114, [0xa8b8ff, 0xffb088], 0.9, 1.1]],
  slip: [['tuft', 130, [0xc8a050, 0xb09048], 0.9, 1.5], ['pebble', 110, [0xc88a5a, 0xa86a48], 0.7, 1.8], ['flower', 95, [0xffd080, 0xff9a7a], 0.9, 1.1]],
  sway: [['fern', 220, [0x3f7a34, 0x569040, 0x6a9a3a], 1, 2.2], ['shroom', 60, [0xe0b060, 0xc86a4a], 0.9, 2], ['bush', 75, [0x3f7a34, 0x5a8a3a], 0.5, 1.8]],
  span: [['bush', 105, [0x8a6a8a, 0x7a8a58], 0.35, 1.2], ['tuft', 120, [0xa8a880, 0x98a068], 0.9, 1.5], ['pebble', 110, [0xa09a90, 0x807a74], 0.7, 2]],
  mum: [['flower', 323, [0xff8a6a, 0xffd870, 0xffffff], 0.9, 1.3], ['fern', 40, [0x7a9a50, 0x8aa858], 0.7, 1.2], ['pebble', 60, [0xb0a088], 0.6, 1.5]],
};

// Small groves in the quiet corners (never due north, east, south or west, where the puzzles are): [broad crowns, evergreens or null]
const GROVES = { tee: [[0xa8b040, 0xc8a840, 0x8fa844]], roll: [[0x8a9a50, 0xa88a58], [0x5a7258, 0x667a5a]], ring: [[0x6a9a88, 0x8a80b0, 0x7aa890]], wool: [[0x8ab858, 0xa0c060, 0xf0c0d0]], trun: [[0xc89a3c, 0xb8803a, 0xa8a048]], lode: [[0x7a8a98, 0x8890a8], [0x4a5a66, 0x566674]],
  slip: [[0xd09a48, 0xc87a3c, 0xb8a050]], span: [[0x8a9a60, 0xa08a78], [0x5a7058, 0x647a60]], mum: [[0x90b058, 0xd8a050, 0xa8b860]], echo: [[0x9ac0a8, 0xb8d0c0, 0xd8e4d0]], clock: [[0x8aa83c, 0xa8a03c, 0x6f9434]], bloom: [[0x4a9a3c, 0x6ab044, 0x3a8a40]], weir: [[0x5fa050, 0x74ac54]], storm: [null, [0x3f6a5c, 0x4a7466]] };

export function dress(G, scene, quality) {
  // everything that stands on the ground, as the cells it covers
  const box = new THREE.Box3(), b2 = new THREE.Box3(), im = new THREE.Matrix4();
  const spot = (b) => { const w = b.max.x - b.min.x, d = b.max.z - b.min.z; if (!(w < 44 && d < 44)) return; const x = (b.min.x + b.max.x) / 2, z = (b.min.z + b.max.z) / 2, y = groundAt(x, z, b.max.y + 3); if (y === -Infinity || b.min.y > y + 1.4 || b.max.y < y - 0.5) return; mark(b.min.x, b.max.x, b.min.z, b.max.z); };
  scene.updateMatrixWorld(); scene.traverse((o) => { if (!o.isMesh || o.isSkinnedMesh || !o.geometry?.attributes.position || o.userData.top || o.parent?.userData.isle || o.material?.blending === THREE.AdditiveBlending) return;
    if (!o.geometry.boundingBox) o.geometry.computeBoundingBox(); box.copy(o.geometry.boundingBox); if (box.isEmpty()) return;
    if (o.isInstancedMesh) { for (let i = 0; i < o.count; i++) { o.getMatrixAt(i, im); im.premultiply(o.matrixWorld); spot(b2.copy(box).applyMatrix4(im)); } } else spot(b2.copy(box).applyMatrix4(o.matrixWorld)); });
  world.taken = (x, z) => taken.has(key(x, z));

  const geos = {}, mats = {}, m = new THREE.Matrix4(), q = new THREE.Quaternion(), e = new THREE.Euler(), s = new THREE.Vector3(), p = new THREE.Vector3(), c = new THREE.Color(), by = {}, keepOut = G.gliss?.clear && ((x, z) => G.gliss.clear(p.set(x, 0, z), 0.5));
  for (const isl of ISLANDS) {
    const pal = isl.pal || (GROWS[isl.id] ? isl.id : null), list = GROWS[pal]; if (!list || isl.R < 7) continue;
    const S = isl.S || 1, lv = LEVEL_OF(isl.id), R = rng(isl.seed * 131 + 9), area = (isl.R * S / 70) ** 2;
    for (const [kind, count, cols, lo, hi] of list) {
      const want = Math.round(count * [0.4, 1, 1.5][quality] * Math.max(area, 0.04)); let n = 0;
      for (let t = 0; t < want * 5 && n < want;) { // little groups, not an even sprinkle
        const a = R() * 6.283, r = Math.sqrt(R()) * edgeR(isl, a) * 0.95, gx = Math.cos(a) * r, gz = Math.sin(a) * r, crowd = 1 + Math.floor(R() * R() * 7);
        for (let k = 0; k < crowd; k++) { t++; const lx = gx + (R() - 0.5) * 3.4 * Math.sqrt(crowd) / S, lz = gz + (R() - 0.5) * 3.4 * Math.sqrt(crowd) / S, z0 = lo + R() * R() * (hi - lo), ry = R() * 6.283, pick = Math.floor(R() * cols.length), tone = R();
          if (Math.hypot(lx, lz) > edgeR(isl, Math.atan2(lz, lx)) * 0.96 || isl.wet?.(lx, lz) || (isl.paths.length && distToPaths(isl, lx, lz) < 1.5)) continue;
          const x = isl.cx + lx * S, z = isl.cz + lz * S, h = localH(isl, lx, lz), slope = Math.max(Math.abs(localH(isl, lx + 0.5, lz) - h), Math.abs(localH(isl, lx, lz + 0.5) - h)) * 2; if (slope > 0.75 || near(x, z, 0.5)) continue;
          if (isl.lakeR && Math.hypot(lx, lz) < isl.lakeR + 1) continue; if (pal === 'tide' && kind !== 'star' && kind !== 'pebble' && h < 1.4) continue; if (pal === 'gliss' && isl.id === 'gliss' && keepOut && (h < 0.4 || keepOut(x, z))) continue;
          if (LEAFY[kind] && isl.grass && surface(isl, lx, lz).grow < 0.45) continue;
          const id = lv + '|' + kind; (by[id] ??= { lv, kind, at: [] }).at.push([x, isl.cy + h, z, z0, ry, cols[pick], tone]); n++; }
      } }
  }
  for (const isl of ISLANDS) { const g = isl.id === isl.pal && GROVES[isl.pal]; if (!g) continue; const S = isl.S || 1, R = rng(isl.seed * 57 + 3), sets = [[], []];
    for (let q4 = 0; q4 < 8; q4++) { const a0 = 0.7854 + (q4 >> 1) * 1.5708 + (R() - 0.5) * 0.6, r0 = 0.66 + R() * 0.24, n = 3 + Math.floor(R() * 3);
      for (let k = 0, t = 0; k < n && t < 14; t++) { const a = a0 + (R() - 0.5) * 0.3, r = r0 * edgeR(isl, a) + (R() - 0.5) * 7, lx = Math.cos(a) * r, lz = Math.sin(a) * r, z0 = 4.6 + R() * 2.6, ry = R() * 6.283, w = g[0] && (!g[1] || R() < 0.55) ? 0 : 1, x = isl.cx + lx * S, z = isl.cz + lz * S, h = localH(isl, lx, lz);
        if (r > edgeR(isl, a) * 0.93 || near(x, z, 3.5) || (isl.paths.length && distToPaths(isl, lx, lz) < 3) || Math.abs(localH(isl, lx + 1, lz) - h) + Math.abs(localH(isl, lx, lz + 1) - h) > 0.9 || colliders.some((c) => c.top > isl.cy + h && Math.hypot(c.x - x, c.z - z) < c.r + 3.5) || G.platforms.some((c) => Math.hypot(c.x - x, c.z - z) < c.r + 4)) continue;
        sets[w].push(new THREE.Matrix4().compose(p.set(x, isl.cy + h - 0.15, z), q.setFromEuler(e.set(0, ry, 0)), s.set(z0, z0, z0)).clone()); colliders.push({ x, z, r: 0.5, top: isl.cy + h + z0, cr: z0 * 0.27 }); mark(x - 0.5, x + 0.5, z - 0.5, z + 0.5); k++; } }
    for (const w of [0, 1]) if (sets[w].length) for (const o of plant(scene, w ? 'pine' : 'broad', sets[w], g[w], R, quality)) o.userData.level = LEVEL_OF(isl.id); }

  for (const { lv, kind, at } of Object.values(by)) {
    const g = geos[kind] ??= KINDS[kind](), mt = mats[kind] ??= kind === 'flower' ? patchLit(new THREE.MeshLambertMaterial({ emissive: 0x1c1c1c, vertexColors: true, side: THREE.DoubleSide })) : LEAFY[kind] ? leafMat() : patchLit(new THREE.MeshLambertMaterial({ vertexColors: !!g.attributes.color })), o = new THREE.InstancedMesh(g, mt, at.length);
    at.forEach(([x, y, z, k, ry, col, tone], i) => { o.setMatrixAt(i, m.compose(p.set(x, y + (kind === 'bush' ? k * 0.35 : -0.03), z), q.setFromEuler(e.set((tone - 0.5) * 0.3, ry, (ry % 1 - 0.5) * 0.3)), s.set(k, kind === 'bush' ? k * 0.8 : k, k))); o.setColorAt(i, c.set(col).offsetHSL((tone - 0.5) * 0.03, 0, (tone - 0.5) * 0.08)); });
    o.receiveShadow = true; o.castShadow = kind === 'bush' || kind === 'coral'; o.frustumCulled = false; o.userData.level = lv; scene.add(o);
  }
}
