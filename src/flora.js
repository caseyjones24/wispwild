// Emberfall's own trees, flowers and fallen leaves. The crowns are made of many small leaves whose light comes from the
// shape of the whole crown, so a tree reads as soft foliage from afar and as leaves up close.
import * as THREE from 'three';
import { U, patchLit } from './shaders.js';

const v = new THREE.Vector3(), n = new THREE.Vector3(), a = new THREE.Vector3(), b = new THREE.Vector3(), UP = new THREE.Vector3(0, 1, 0);
const geoOf = (pos, nor, col, idx) => { const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(nor, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); g.setIndex(idx); return g; };

// one tapering, slightly crooked limb from p to q
function limb(o, p, q, r0, r1, R, seg = 4, sides = 7) {
  const d = q.clone().sub(p).normalize(), s = new THREE.Vector3().crossVectors(d, Math.abs(d.y) > 0.9 ? new THREE.Vector3(1, 0, 0) : UP).normalize(), t = new THREE.Vector3().crossVectors(d, s), base = o.pos.length / 3, wob = p.distanceTo(q) * 0.05;
  for (let i = 0; i <= seg; i++) { const k = i / seg, c = p.clone().lerp(q, k); if (i && i < seg) c.addScaledVector(s, (R() - 0.5) * wob * 2).addScaledVector(t, (R() - 0.5) * wob * 2);
    for (let j = 0; j < sides; j++) { const an = j / sides * 6.2832, rr = (r0 + (r1 - r0) * k) * (0.88 + R() * 0.24); n.copy(s).multiplyScalar(Math.cos(an)).addScaledVector(t, Math.sin(an)); o.pos.push(c.x + n.x * rr, c.y + n.y * rr, c.z + n.z * rr); o.nor.push(n.x, n.y, n.z); const w = 0.75 + R() * 0.35; o.col.push(w, w, w); } }
  for (let i = 0; i < seg; i++) for (let j = 0; j < sides; j++) { const e = base + i * sides + j, f = base + i * sides + (j + 1) % sides; o.idx.push(e, f, e + sides, f, f + sides, e + sides); }
}
// leaves over a puff (an ellipsoid): each a small folded diamond facing roughly outward
function puff(o, c, rx, ry, count, size, R, mid) {
  for (let i = 0; i < count; i++) {
    const y = 1 - 2 * (i + R()) / count, an = R() * 6.2832, h = Math.sqrt(Math.max(0, 1 - y * y)), dep = 0.72 + 0.34 * Math.pow(R(), 0.6);
    n.set(Math.cos(an) * h, y, Math.sin(an) * h); v.set(c.x + n.x * rx * dep, c.y + n.y * ry * dep, c.z + n.z * rx * dep);
    const f = n.clone().add(a.set(R() - 0.5, R() - 0.5, R() - 0.5).multiplyScalar(1.3)).normalize();
    a.crossVectors(f, UP).normalize(); b.crossVectors(a, f); const ro = R() * 6.2832, ca = Math.cos(ro), sa = Math.sin(ro), ax = a.clone().multiplyScalar(ca).addScaledVector(b, sa), bx = b.clone().multiplyScalar(ca).addScaledVector(a, -sa), s = size * (0.7 + R() * 0.6), k = o.pos.length / 3;
    // light as the crown takes it: outward from the puff, and a little outward from the whole tree
    const ln = n.clone().add(v.clone().sub(mid).normalize().multiplyScalar(0.7)).add(a.set(0, 0.25, 0)).normalize(), sh = (0.62 + 0.42 * (y * 0.5 + 0.5)) * (0.45 + 0.6 * (dep - 0.6) / 0.46) * (0.86 + R() * 0.28);
    for (const [x, y2] of [[0, -1], [0.62, 0], [0, 1], [-0.62, 0]]) { o.pos.push(v.x + (ax.x * x + bx.x * y2) * s, v.y + (ax.y * x + bx.y * y2) * s, v.z + (ax.z * x + bx.z * y2) * s); o.nor.push(ln.x, ln.y, ln.z); o.col.push(sh, sh * (0.92 + R() * 0.12), sh); }
    o.idx.push(k, k + 1, k + 2, k, k + 2, k + 3);
  }
}
const o2 = (o) => o.pos.length / 3;
const part = () => ({ pos: [], nor: [], col: [], idx: [] }), done = (o) => geoOf(o.pos, o.nor, o.col, o.idx);

// Trees are one unit tall, like the models they replace, so the layout and colliders stay as they were.
// `far` cuts the wood with fewer sides. The puffs are chosen first, so near and far versions of a tree (same seed) match.
export function broadleaf(R, leaves, far) {
  const w = part(), l = part(), top = new THREE.Vector3((R() - 0.5) * 0.08, 0.46, (R() - 0.5) * 0.08), mid = new THREE.Vector3(top.x, 0.62, top.z);
  const ps = [[top.x, 0.8, top.z, 0.2, 0.17]]; for (let i = 0; i < 6; i++) { const an = i / 6 * 6.28 + R() * 0.7, d = 0.17 + R() * 0.07; ps.push([Math.cos(an) * d, 0.53 + R() * 0.16, Math.sin(an) * d, 0.145 + R() * 0.05, 0.115 + R() * 0.035]); }
  limb(w, new THREE.Vector3(0, -0.04, 0), top, 0.05, 0.028, R, far ? 2 : 5, far ? 5 : 9); if (!far) for (let i = 0; i < 5; i++) { const an = i / 5 * 6.28 + R(); limb(w, new THREE.Vector3(0, 0.03, 0), new THREE.Vector3(Math.cos(an) * 0.095, -0.035, Math.sin(an) * 0.095), 0.03, 0.008, R, 2, 5); }
  const area = ps.reduce((s, p) => s + p[3] * p[3], 0);
  for (const p of ps) { const c = new THREE.Vector3(p[0], p[1], p[2]); limb(w, new THREE.Vector3(top.x * 0.7, 0.3 + R() * 0.12, top.z * 0.7), c, 0.02, 0.006, R, far ? 1 : 3, far ? 3 : 5); puff(l, c, p[3], p[4], Math.round(leaves * p[3] * p[3] / area), 0.026 * Math.sqrt(900 / leaves), R, mid); }
  return { wood: done(w), leaf: done(l) };
}
// `snow` lays white along the tops and tips of the boughs; its colours are then the tree's own, not the instance's.
export function conifer(R, leaves, snow, far) {
  const w = part(), l = part();
  limb(w, new THREE.Vector3(0, -0.04, 0), new THREE.Vector3(0, 0.95, 0), 0.036, 0.005, R, far ? 1 : 6, far ? 4 : 7);
  const T = 8; for (let i = 0; i < T; i++) { // tiers of drooping boughs, each a flat fan of needles
    const k = i / (T - 1), y = 0.2 + k * 0.68, rr = 0.27 * (1 - k * 0.84), cnt = Math.round(leaves * 2.2 / T * (1.45 - k * 0.9)); for (let j = 0; j < cnt; j++) {
      const an = R() * 6.2832, q = Math.sqrt(0.06 + R() * 0.94), rag = 1 + 0.16 * Math.sin(an * 7 + i * 2), r = rr * q * rag, s = 0.024 * Math.sqrt(900 / leaves) * (0.8 + R() * 0.5), c = Math.cos(an), sn = Math.sin(an), yy = y + rr * 0.45 * (1 - q) - q * q * rr * 0.25 + (R() - 0.5) * 0.02, e = o2(l);
      const sh = (0.4 + 0.65 * q) * (0.85 + R() * 0.3); for (const [f, w2] of [[-0.5, 0], [0.4, 0.5], [1.9, 0], [0.4, -0.5]]) { l.pos.push(c * (r + f * s) - sn * w2 * s, yy - f * s * 0.45, sn * (r + f * s) + c * w2 * s); const nn = n.set(c * 0.75, 0.75, sn * 0.75).normalize(); l.nor.push(nn.x, nn.y, nn.z); const wh = snow ? Math.min(1, Math.max(0, (q - 0.42) * 2.6 - Math.max(0, f) * 0.35 + (k > 0.8 ? 0.4 : 0))) : 0, gr = snow ? [0.16, 0.3, 0.25] : [1, 1, 1]; for (let m = 0; m < 3; m++) l.col.push(sh * (gr[m] * (1 - wh) + [0.9, 0.96, 1.05][m] * wh)); } l.idx.push(e, e + 1, e + 2, e, e + 2, e + 3); } }
  return { wood: done(w), leaf: done(l) };
}

export function leafMat(o = {}) {
  const m = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide, ...o })), base = m.onBeforeCompile;
  m.onBeforeCompile = (sh) => { base(sh); sh.uniforms.uTime = U.uTime;
    sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nuniform float uTime;').replace('#include <begin_vertex>', `#include <begin_vertex>
      { float hh = max(0.0, position.y - 0.2);
        #ifdef USE_INSTANCING
        float ph = instanceMatrix[3].x * 0.7 + instanceMatrix[3].z * 0.4;
        #else
        float ph = modelMatrix[3].x * 0.7 + modelMatrix[3].z * 0.4;
        #endif
        transformed.x += (sin(uTime * 1.1 + ph) * 0.03 + sin(uTime * 3.3 + ph + position.z * 20.0) * 0.007) * hh; transformed.z += (sin(uTime * 0.9 + ph * 1.3) * 0.02 + sin(uTime * 3.9 + position.x * 22.0) * 0.007) * hh; }`);
    // both faces of a leaf take the light of the crown, not of the leaf
    sh.fragmentShader = sh.fragmentShader.replace('#include <normal_fragment_begin>', 'float faceDirection = 1.0; vec3 normal = normalize(vNormal); vec3 nonPerturbedNormal = normal;'); };
  m.customProgramCacheKey = () => 'lit-leaf'; return m;
}

// Plant every tree of one level. mats: placement matrices; cols: the crown colours to draw from. Trees stand in square
// patches of one shape each, so patches out of sight are skipped, and patches far from you wear a lighter tree (thinTrees).
const PATCH = 34, woods = [], seeded = (a) => () => { a = (a * 16807) % 2147483647; return a / 2147483647; };
const LEAVES = [[200, 70, 34], [460, 150, 46], [1000, 420, 70]]; // by quality: leaves near, leaves far, and where far begins
export function plant(scene, kind, mats, cols, R, quality, snow = false) {
  if (!mats.length) return []; const out = [], [near, few, reach] = LEAVES[quality], cells = new Map(), seed = 1 + Math.floor(R() * 1e6), shapes = [];
  for (const m of mats) { const i = Math.floor(m.elements[12] / PATCH), j = Math.floor(m.elements[14] / PATCH), k = i + '|' + j; if (!cells.has(k)) cells.set(k, { v: (((i * 2 + j) % 3) + 3) % 3, at: [] }); cells.get(k).at.push(m); }
  const tree = (sd, n, far) => (kind === 'broad' ? broadleaf(seeded(sd), n, far) : conifer(seeded(sd), n, snow, far));
  const lm = leafMat(), wm = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, color: kind === 'broad' ? 0x7a5a44 : 0x5e4334 })), c = new THREE.Color();
  for (const { v: k, at } of cells.values()) { const t = shapes[k] ??= [tree(seed + k * 77, near, false), tree(seed + k * 77, few, true)];
    const w = new THREE.InstancedMesh(t[0].wood, wm, at.length), l = new THREE.InstancedMesh(t[0].leaf, lm, at.length); let x = 0, z = 0;
    at.forEach((m, i) => { w.setMatrixAt(i, m); l.setMatrixAt(i, m); x += m.elements[12] / at.length; z += m.elements[14] / at.length; c.set(cols[Math.floor(R() * cols.length)]).offsetHSL((R() - 0.5) * 0.02, 0, (R() - 0.5) * 0.05); l.setColorAt(i, c); });
    for (const o of [w, l]) { o.castShadow = o.receiveShadow = true; o.computeBoundingSphere(); o.boundingSphere.radius += 1.5; scene.add(o); out.push(o); }
    woods.push({ x, z, reach, w, l, t, far: false }); }
  return out;
}
export function thinTrees(pos) { for (const p of woods) { const d = Math.hypot(pos.x - p.x, pos.z - p.z), far = d > p.reach + (p.far ? 0 : 5); if (far === p.far) continue; p.far = far; const t = p.t[far ? 1 : 0]; p.w.geometry = t.wood; p.l.geometry = t.leaf; } }
export const AUTUMN = [0xe8912c, 0xe8912c, 0xd9622a, 0xf0b23c, 0xf0b23c, 0xc2452c, 0xb9a63a], EVERGREEN = [0x4f7a4a, 0x47704c, 0x5f8450], SUMMER = [0x7fae48, 0x8fb84a, 0xb9b344];

// A flower on a stem: five petals round a gold eye. The instance colour is the petals'.
export function flowerGeo() {
  const o = part(), put = (x, y, z, nx, ny, nz, r, g, bl) => { o.pos.push(x, y, z); o.nor.push(nx, ny, nz); o.col.push(r, g, bl); return o.pos.length / 3 - 1; };
  for (let i = 0; i < 5; i++) { const an = i / 5 * 6.2832, c = Math.cos(an), s = Math.sin(an), w = 0.075; const A = put(0, 0, 0, 0, 1, 0, 0.8, 0.75, 0.7), B = put(c * 0.1 - s * w, 0.035, s * 0.1 + c * w, 0, 1, 0, 1, 1, 1), C = put(c * 0.19, 0.02, s * 0.19, 0, 1, 0, 1, 1, 1), D = put(c * 0.1 + s * w, 0.035, s * 0.1 - c * w, 0, 1, 0, 1, 1, 1); o.idx.push(A, B, C, A, C, D); }
  const e = []; for (let i = 0; i < 6; i++) { const an = i / 6 * 6.2832; e.push(put(Math.cos(an) * 0.045, 0.045, Math.sin(an) * 0.045, 0, 1, 0, 1, 0.7, 0.1)); } const top = put(0, 0.07, 0, 0, 1, 0, 1, 0.75, 0.15); for (let i = 0; i < 6; i++) o.idx.push(e[i], top, e[(i + 1) % 6]);
  for (const [x, z] of [[0.012, 0], [0, 0.012]]) { const k = put(-x, 0, -z, 0, 1, 0, 0.3, 0.55, 0.15); put(x, 0, z, 0, 1, 0, 0.3, 0.55, 0.15); put(x, -0.75, z, 0, 1, 0, 0.2, 0.4, 0.1); put(-x, -0.75, -z, 0, 1, 0, 0.2, 0.4, 0.1); o.idx.push(k, k + 1, k + 2, k, k + 2, k + 3); }
  return done(o);
}
// Leaves lying where they fell. spots: [{p, s}] places on the ground.
export function litter(scene, spots, cols, R) {
  const o = part(); for (const [x, z, y] of [[0, -0.16, 0], [0.09, 0, 0.03], [0, 0.16, 0.01], [-0.09, 0, 0.04]]) { o.pos.push(x, y, z); o.nor.push(0, 1, 0); o.col.push(1, 1, 1); } o.idx.push(0, 2, 1, 0, 3, 2);
  const m = new THREE.InstancedMesh(done(o), patchLit(new THREE.MeshLambertMaterial({ side: THREE.DoubleSide })), spots.length), M = new THREE.Matrix4(), q = new THREE.Quaternion(), e = new THREE.Euler(), c = new THREE.Color();
  spots.forEach((p, i) => { e.set((R() - 0.5) * 0.5, R() * 6.28, (R() - 0.5) * 0.5); M.compose(p, q.setFromEuler(e), v.setScalar(0.7 + R() * 0.7)); m.setMatrixAt(i, M); m.setColorAt(i, c.set(cols[Math.floor(R() * cols.length)])); });
  m.receiveShadow = true; m.frustumCulled = false; scene.add(m); return m;
}
// One great crown built from puffs [{x, y, z, rx, ry, c}] in world space (the Ember Tree). Each puff keeps its own colour.
export function crown(scene, puffs, leaves, size, R) {
  const o = part(), mid = new THREE.Vector3(); for (const p of puffs) mid.add(v.set(p.x, p.y, p.z)); mid.divideScalar(puffs.length); mid.y -= 2;
  const c = new THREE.Color(), org = mid.clone(); for (const p of puffs) { const s = o.col.length; puff(o, new THREE.Vector3(p.x, p.y, p.z), p.rx, p.ry, leaves, size, R, mid); c.set(p.c); for (let i = s; i < o.col.length; i += 3) { o.col[i] *= c.r; o.col[i + 1] *= c.g; o.col[i + 2] *= c.b; } }
  for (let i = 0; i < o.pos.length; i += 3) { o.pos[i] -= org.x; o.pos[i + 1] -= org.y; o.pos[i + 2] -= org.z; }
  const g = done(o); g.computeBoundingSphere(); const m = new THREE.InstancedMesh(g, leafMat(), 1); m.setMatrixAt(0, new THREE.Matrix4()); m.position.copy(org); m.castShadow = m.receiveShadow = true; m.frustumCulled = false; scene.add(m); return m;
}

// A round clump of leaves one unit in radius, over a dark heart so no sky shows through. For crowns that change colour or size
// (Yearwood's seasons) or sit on trees built by hand: give it a leafMat({ color }).
const clumps = {};
export function clump(leaves = 200, size = 0.2) {
  const k = leaves + '|' + size; if (clumps[k]) return clumps[k]; let a = 77; const R = () => { a = (a * 16807) % 2147483647; return a / 2147483647; };
  const o = part(); puff(o, new THREE.Vector3(), 1, 1, leaves, size, R, new THREE.Vector3(0, -0.5, 0));
  const c = new THREE.SphereGeometry(0.8, 10, 7), p = c.attributes.position, b0 = o.pos.length / 3; for (let i = 0; i < p.count; i++) { o.pos.push(p.getX(i), p.getY(i), p.getZ(i)); o.nor.push(p.getX(i) / 0.8, p.getY(i) / 0.8, p.getZ(i) / 0.8); const q = 0.42 + 0.2 * p.getY(i); o.col.push(q, q, q); } for (const i of c.index.array) o.idx.push(b0 + i);
  return clumps[k] = done(o);
}
// A palm frond along +y, drooping toward +z, with leaflets down both sides.
let frond; export function frondGeo() {
  if (frond) return frond; const o = part(), N = 13, L = 3.3, at = (t) => [L * t * (1 - 0.18 * t), 1.5 * t * t];
  for (let i = 0; i < N; i++) for (const sd of [-1, 1]) { const t = 0.08 + i / N * 0.92, [y, z] = at(t), [y2, z2] = at(Math.min(1, t + 0.1)), w = 0.85 * Math.sin(Math.PI * Math.min(0.97, 0.16 + t * 0.82)), k = o.pos.length / 3, sh = 0.7 + 0.35 * t;
    o.pos.push(0, y, z, 0, y2, z2, sd * w, y2 + 0.32, z2 + 0.28 + 0.2 * w, sd * w * 0.55, y + 0.1, z + 0.1); for (const [c] of [[0.62], [0.7], [1.15], [0.9]]) { o.nor.push(sd * 0.35, 0.3, -0.9); o.col.push(c * sh, c * sh, c * sh * 0.8); } o.idx.push(k, k + 1, k + 3, k + 1, k + 2, k + 3); }
  return frond = done(o);
}
// A mushroom's cap (one unit in radius) and the gills under it.
const lathe = (pts, n, col) => { const g = new THREE.LatheGeometry(pts.map(([x, y]) => new THREE.Vector2(x, y)), n), p = g.attributes.position, c = new Float32Array(p.count * 3); for (let i = 0; i < p.count; i++) { const q = col(Math.hypot(p.getX(i), p.getZ(i)), p.getY(i), Math.atan2(p.getZ(i), p.getX(i))); c[i * 3] = c[i * 3 + 1] = c[i * 3 + 2] = q; } g.setAttribute('color', new THREE.BufferAttribute(c, 3)); g.deleteAttribute('uv'); return g; };
export const capGeo = (() => { const g = {}; return (n = 36) => g[n] ??= lathe([[1.0, -0.13], [1.035, -0.05], [1.02, 0.06], [0.95, 0.28], [0.82, 0.52], [0.63, 0.74], [0.4, 0.89], [0.18, 0.97], [0.001, 1]].filter((_, i) => n > 20 || i % 2 === 0), n, (r, y) => 0.62 + 0.42 * Math.max(0, y) ** 0.6 + (y > 0.9 ? 0.06 : 0)); })();
export const gillGeo = (() => { let g; return () => g ??= lathe([[0.12, 0.22], [0.3, 0.14], [0.65, 0.02], [0.92, -0.08], [1.0, -0.13]], 72, (r, y, a) => (Math.round((a + 4) / 6.2832 * 72) % 2 ? 0.95 : 0.6) * (0.45 + 0.6 * r)); })();
