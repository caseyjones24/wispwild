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
export function broadleaf(R, leaves) {
  const w = part(), l = part(), top = new THREE.Vector3((R() - 0.5) * 0.08, 0.46, (R() - 0.5) * 0.08), mid = new THREE.Vector3(top.x, 0.62, top.z);
  limb(w, new THREE.Vector3(0, -0.04, 0), top, 0.05, 0.028, R, 5, 9); for (let i = 0; i < 5; i++) { const an = i / 5 * 6.28 + R(); limb(w, new THREE.Vector3(0, 0.03, 0), new THREE.Vector3(Math.cos(an) * 0.095, -0.035, Math.sin(an) * 0.095), 0.03, 0.008, R, 2, 5); }
  const ps = [[top.x, 0.8, top.z, 0.2, 0.17]]; for (let i = 0; i < 6; i++) { const an = i / 6 * 6.28 + R() * 0.7, d = 0.17 + R() * 0.07; ps.push([Math.cos(an) * d, 0.53 + R() * 0.16, Math.sin(an) * d, 0.145 + R() * 0.05, 0.115 + R() * 0.035]); }
  const area = ps.reduce((s, p) => s + p[3] * p[3], 0);
  for (const p of ps) { const c = new THREE.Vector3(p[0], p[1], p[2]); limb(w, new THREE.Vector3(top.x * 0.7, 0.3 + R() * 0.12, top.z * 0.7), c, 0.02, 0.006, R, 3, 5); puff(l, c, p[3], p[4], Math.round(leaves * p[3] * p[3] / area), 0.026 * Math.sqrt(900 / leaves), R, mid); }
  return { wood: done(w), leaf: done(l) };
}
export function conifer(R, leaves) {
  const w = part(), l = part();
  limb(w, new THREE.Vector3(0, -0.04, 0), new THREE.Vector3(0, 0.95, 0), 0.036, 0.005, R, 6, 7);
  const T = 8; for (let i = 0; i < T; i++) { // tiers of drooping boughs, each a flat fan of needles
    const k = i / (T - 1), y = 0.2 + k * 0.68, rr = 0.27 * (1 - k * 0.84), cnt = Math.round(leaves * 2.2 / T * (1.45 - k * 0.9)); for (let j = 0; j < cnt; j++) {
      const an = R() * 6.2832, q = Math.sqrt(0.06 + R() * 0.94), rag = 1 + 0.16 * Math.sin(an * 7 + i * 2), r = rr * q * rag, s = 0.024 * Math.sqrt(900 / leaves) * (0.8 + R() * 0.5), c = Math.cos(an), sn = Math.sin(an), yy = y + rr * 0.45 * (1 - q) - q * q * rr * 0.25 + (R() - 0.5) * 0.02, e = o2(l);
      const sh = (0.4 + 0.65 * q) * (0.85 + R() * 0.3); for (const [f, w2] of [[-0.5, 0], [0.4, 0.5], [1.9, 0], [0.4, -0.5]]) { l.pos.push(c * (r + f * s) - sn * w2 * s, yy - f * s * 0.45, sn * (r + f * s) + c * w2 * s); const nn = n.set(c * 0.75, 0.75, sn * 0.75).normalize(); l.nor.push(nn.x, nn.y, nn.z); l.col.push(sh, sh, sh); } l.idx.push(e, e + 1, e + 2, e, e + 2, e + 3); } }
  return { wood: done(w), leaf: done(l) };
}

function leafMat() {
  const m = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, side: THREE.DoubleSide })), base = m.onBeforeCompile;
  m.onBeforeCompile = (sh) => { base(sh); sh.uniforms.uTime = U.uTime;
    sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nuniform float uTime;').replace('#include <begin_vertex>', `#include <begin_vertex>
      { float ph = instanceMatrix[3].x * 0.7 + instanceMatrix[3].z * 0.4, hh = max(0.0, position.y - 0.2);
        transformed.x += (sin(uTime * 1.1 + ph) * 0.03 + sin(uTime * 3.3 + ph + position.z * 20.0) * 0.007) * hh; transformed.z += (sin(uTime * 0.9 + ph * 1.3) * 0.02 + sin(uTime * 3.9 + position.x * 22.0) * 0.007) * hh; }`);
    // both faces of a leaf take the light of the crown, not of the leaf
    sh.fragmentShader = sh.fragmentShader.replace('#include <normal_fragment_begin>', 'float faceDirection = 1.0; vec3 normal = normalize(vNormal); vec3 nonPerturbedNormal = normal;'); };
  m.customProgramCacheKey = () => 'lit-leaf'; return m;
}

// Plant every tree of one level. mats: placement matrices; cols: the crown colours to draw from.
export function plant(scene, kind, mats, cols, R, quality) {
  if (!mats.length) return []; const out = [], VAR = 3, leaves = [320, 620, 1000][quality], groups = Array.from({ length: VAR }, () => []); mats.forEach((m, i) => groups[i % VAR].push(m));
  const lm = leafMat(), wm = patchLit(new THREE.MeshLambertMaterial({ vertexColors: true, color: kind === 'broad' ? 0x7a5a44 : 0x5e4334 })), c = new THREE.Color();
  for (const g of groups) { if (!g.length) continue; const t = (kind === 'broad' ? broadleaf : conifer)(R, leaves);
    const w = new THREE.InstancedMesh(t.wood, wm, g.length), l = new THREE.InstancedMesh(t.leaf, lm, g.length);
    g.forEach((m, i) => { w.setMatrixAt(i, m); l.setMatrixAt(i, m); c.set(cols[Math.floor(R() * cols.length)]).offsetHSL((R() - 0.5) * 0.02, 0, (R() - 0.5) * 0.05); l.setColorAt(i, c); });
    for (const o of [w, l]) { o.castShadow = o.receiveShadow = true; o.frustumCulled = false; scene.add(o); out.push(o); } }
  return out;
}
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
