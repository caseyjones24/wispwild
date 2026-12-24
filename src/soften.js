// The last touch on every prop in every world. The worlds are built from plain boxes, cylinders and gem-cut rocks; this
// rebuilds each of those shapes with rounded edges, enough sides to look turned rather than cut, and boulders worn smooth,
// and gives them wood grain, stone speckle or a soft mottle (see SOFT in shaders.js, which reads the aSoft attribute).
// Only the drawn shape changes: colliders, platforms and layouts never see it. The new shapes are shared between props.
import * as THREE from 'three';
import { carve, columnKind } from './crag.js';

let Q = 1; const cache = new Map(), done = new WeakMap(), flat = new WeakMap(), v = new THREE.Vector3(), I = new THREE.Matrix4();
const TYPES = { LatheGeometry: 1, BoxGeometry: 1, CylinderGeometry: 1, ConeGeometry: 1, DodecahedronGeometry: 1, IcosahedronGeometry: 1, SphereGeometry: 1, TorusGeometry: 1, CapsuleGeometry: 1 };
const hash = (x, y, z) => { const s = Math.sin(x * 12.9898 + y * 78.233 + z * 37.719) * 43758.5453; return s - Math.floor(s); };
const geo = (pos, nor, idx) => { const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(nor, 3)); g.setIndex(idx); return g; };

// ---------- the shapes ----------
// A box with its edges taken off. Each corner is three points that keep their own face's direction, so the light rolls round the edge.
function softBox(w, h, d, b) {
  const pos = [], nor = [], idx = [], H = [w / 2, h / 2, d / 2], id = {}, key = (s, a) => s.join() + a;
  for (const x of [-1, 1]) for (const y of [-1, 1]) for (const z of [-1, 1]) for (let a = 0; a < 3; a++) { const s = [x, y, z]; id[key(s, a)] = pos.length / 3; for (let k = 0; k < 3; k++) { pos.push(s[k] * (k === a ? H[k] : H[k] - b[k])); nor.push(k === a ? s[k] : 0); } }
  const tri = (p, q, r) => { const A = pos.slice(p * 3, p * 3 + 3), B = pos.slice(q * 3, q * 3 + 3), C = pos.slice(r * 3, r * 3 + 3), n = [(B[1] - A[1]) * (C[2] - A[2]) - (B[2] - A[2]) * (C[1] - A[1]), (B[2] - A[2]) * (C[0] - A[0]) - (B[0] - A[0]) * (C[2] - A[2]), (B[0] - A[0]) * (C[1] - A[1]) - (B[1] - A[1]) * (C[0] - A[0])]; n[0] * (A[0] + B[0] + C[0]) + n[1] * (A[1] + B[1] + C[1]) + n[2] * (A[2] + B[2] + C[2]) > 0 ? idx.push(p, q, r) : idx.push(p, r, q); };
  const quad = (p, q, r, s) => { tri(p, q, r); tri(p, r, s); };
  for (let a = 0; a < 3; a++) { const u = (a + 1) % 3, t = (a + 2) % 3;
    for (const sa of [-1, 1]) { const c = (su, st) => { const s = [0, 0, 0]; s[a] = sa; s[u] = su; s[t] = st; return id[key(s, a)]; }; quad(c(-1, -1), c(1, -1), c(1, 1), c(-1, 1)); } // the faces
    for (const su of [-1, 1]) for (const st of [-1, 1]) { const c = (sa, f) => { const s = [0, 0, 0]; s[a] = sa; s[u] = su; s[t] = st; return id[key(s, f)]; }; quad(c(-1, u), c(1, u), c(1, t), c(-1, t)); } } // the edges
  for (const x of [-1, 1]) for (const y of [-1, 1]) for (const z of [-1, 1]) { const s = [x, y, z]; tri(id[key(s, 0)], id[key(s, 1)], id[key(s, 2)]); }
  return geo(pos, nor, idx);
}
// A turned post, drum or cone. With `cut` it keeps its few flat sides (a hexagon, a pyramid roof) and only loses its sharp corners.
function softCyl(rt, rb, h, N, start, cut, b, wob = 0) {
  const sec = []; if (cut) for (let i = 0; i < N; i++) for (const e of [-1, 1]) { // two points a corner, each facing its own side
    const a = start + (i + 0.5 + e * 0.5) / N * 6.283185, m = start + (i + 0.5) / N * 6.283185, k = 0.14; sec.push([Math.sin(a) * (1 - k) + Math.sin(m) * Math.cos(Math.PI / N) * k, Math.cos(a) * (1 - k) + Math.cos(m) * Math.cos(Math.PI / N) * k, Math.sin(m), Math.cos(m)]); }
  else for (let i = 0; i < N; i++) { const a = start + i / N * 6.283185; sec.push([Math.sin(a), Math.cos(a), Math.sin(a), Math.cos(a)]); }
  const M = sec.length, pos = [], nor = [], idx = [], sl = (rb - rt) / h, L = Math.hypot(1, sl), bb = Math.min(b, rb * 0.45), bt = Math.min(b, rt * 0.45), tip = rt < rb * 0.05, rows = [];
  const ring = (r, y, side) => { const o = pos.length / 3; rows.push(o); sec.forEach(([x, z, nx, nz], i) => { const q = wob ? 1 + (hash(Math.round(x * 9), Math.round(y / h * 7), Math.round(z * 9)) - 0.5) * wob + 0.5 * wob * Math.sin(Math.atan2(x, z) * 3 + y * 0.9) : 1; pos.push(x * r * q, y, z * r * q); side === 0 ? nor.push(nx / L, sl / L, nz / L) : nor.push(0, side, 0); }); };
  if (rb > 1e-4) ring(rb - bb, -h / 2, -1); ring(rb, -h / 2 + bb, 0);
  const mid = wob ? Math.min(8, Math.ceil(h / Math.max(rb, 0.3))) : 1; for (let i = 1; i < mid; i++) { const k = i / mid; ring(rb + (rt - rb) * k, -h / 2 + bb + (h - bb - bt) * k, 0); }
  if (tip) { const r = rb * 0.07; ring(r, h / 2 - r * h / Math.max(rb, 1e-4) * 0.9, 0); } else { ring(rt, h / 2 - bt, 0); ring(rt - bt, h / 2, 1); }
  for (let k = 0; k + 1 < rows.length; k++) for (let i = 0; i < M; i++) { const j = (i + 1) % M, a = rows[k], c = rows[k + 1]; idx.push(a + i, a + j, c + j, a + i, c + j, c + i); }
  if (rb > 1e-4) for (let i = 1; i + 1 < M; i++) idx.push(rows[0], rows[0] + i + 1, rows[0] + i);
  const T = rows[rows.length - 1]; if (tip) { const o = pos.length / 3; pos.push(0, h / 2 - rb * 0.07 * h / Math.max(rb, 1e-4) * 0.45, 0); nor.push(0, 1, 0); for (let i = 0; i < M; i++) idx.push(T + i, T + (i + 1) % M, o); } else for (let i = 1; i + 1 < M; i++) idx.push(T, T + i, T + i + 1);
  return geo(pos, nor, idx);
}
// A boulder: twelve broad faces worn into one another.
const PHI = (1 + Math.sqrt(5)) / 2, FACES = []; for (const a of [-1, 1]) for (const b of [-1, 1]) FACES.push([0, a, b * PHI], [a, b * PHI, 0], [b * PHI, 0, a]); for (const f of FACES) { const l = Math.hypot(...f); f[0] /= l; f[1] /= l; f[2] /= l; }
function ball(d) { const s = new THREE.IcosahedronGeometry(1, d).attributes.position, m = new Map(), pos = [], idx = []; for (let i = 0; i < s.count; i++) { const k = `${s.getX(i).toFixed(4)},${s.getY(i).toFixed(4)},${s.getZ(i).toFixed(4)}`; let j = m.get(k); if (j === undefined) { m.set(k, j = pos.length / 3); pos.push(s.getX(i), s.getY(i), s.getZ(i)); } idx.push(j); } return { pos, idx }; }
const balls = {};
export function softRock(r, d, seed, soft) {
  const { pos: P, idx } = (balls[d] ??= ball(d)), pos = new Float32Array(P.length), p = soft ? 5 : 13;
  for (let i = 0; i < P.length; i += 3) { const x = P[i], y = P[i + 1], z = P[i + 2]; let s = 0; FACES.forEach((f, k) => { const q = Math.max(0, x * f[0] + y * f[1] + z * f[2]) * (1 + (hash(k, seed, 1) - 0.5) * 0.22); s += q ** p; });
    const k = r * (soft ? 0.98 : 0.86) / s ** (1 / p) * (1 + 0.025 * Math.sin(x * 5 + seed) * Math.sin(y * 6 + seed * 2) + 0.02 * Math.sin(z * 9 + x * 4)); pos[i] = x * k; pos[i + 1] = y * k; pos[i + 2] = z * k; }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.BufferAttribute(pos, 3)); g.setIndex(idx); g.computeVertexNormals(); return g;
}

// ---------- which shape a prop gets ----------
// Props are often moved, turned or squashed after they are made: work out that change (null if the shape was bent out of true).
function change(g, P) {
  const f = new THREE[g.type](...Object.values(g.parameters)), a = f.attributes.position, b = g.attributes.position; f.dispose(); if (a.count !== b.count) return null;
  const X = new Array(16).fill(0), Y = new Array(16).fill(0), n = a.count, h = [0, 0, 0, 1], w = [0, 0, 0, 1]; let same = true;
  for (let i = 0; i < n; i++) { h[0] = a.getX(i); h[1] = a.getY(i); h[2] = a.getZ(i); w[0] = b.getX(i); w[1] = b.getY(i); w[2] = b.getZ(i); if (same && Math.abs(h[0] - w[0]) + Math.abs(h[1] - w[1]) + Math.abs(h[2] - w[2]) > 1e-4) same = false; for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) { X[c * 4 + r] += h[r] * h[c]; Y[c * 4 + r] += w[r] * h[c]; } }
  if (same) return I; const A = new THREE.Matrix4().fromArray(X); if (Math.abs(A.determinant()) < 1e-12) return null; A.invert().premultiply(new THREE.Matrix4().fromArray(Y));
  g.computeBoundingSphere(); const tol = g.boundingSphere.radius * 0.004; for (let i = 0; i < n; i++) { v.fromBufferAttribute(a, i).applyMatrix4(A); if (Math.abs(v.x - b.getX(i)) + Math.abs(v.y - b.getY(i)) + Math.abs(v.z - b.getZ(i)) > tol) return null; }
  return A;
}
function grain(g, sc, axis, laid) { // the prop's own coordinates in world units, with the grain running along y
  const p = g.attributes.position, N = g.attributes.normal, a = new Float32Array(p.count * 4), u = (axis + 1) % 3, t = (axis + 2) % 3, c = [0, 0, 0]; for (let i = 0; i < p.count; i++) { c[0] = p.getX(i) * sc.x; c[1] = p.getY(i) * sc.y; c[2] = p.getZ(i) * sc.z; a[i * 4] = c[t]; a[i * 4 + 1] = c[axis]; a[i * 4 + 2] = c[u]; a[i * 4 + 3] = !laid ? 2 : laid === 3 ? 5 : Math.abs(N.getY(i)) < 0.5 ? 3 : laid === 2 ? 4 : 2; }
  g.setAttribute('aSoft', new THREE.BufferAttribute(a, 4)); return g;
}
const round = (r) => (r < 0.12 ? 8 : r < 0.4 ? 12 : r < 1.4 ? 18 : r < 5 ? 28 : 40) >> (Q ? 0 : 1) || 4;
function remake(g, sc, isFlat, pale, laid) {
  const p = g.parameters, t = g.type, A = change(g), bent = !A, S = Math.max(sc.x, sc.y, sc.z), sk = [sc.x, sc.y, sc.z].map((x) => x.toPrecision(2)).join();
  const key = [t, t === 'LatheGeometry' ? g.uuid : '', Object.values(p).map((x) => (typeof x === 'number' ? +x.toFixed(4) : x)).join(), sk, isFlat, pale, laid, bent ? g.uuid : A.elements.map((e) => e.toFixed(3)).join()].join('|'); if (cache.has(key)) return cache.get(key);
  let o = null, axis = 1; const B = A || I;
  if (t === 'BoxGeometry') { if (bent || (p.widthSegments || 1) * (p.heightSegments || 1) * (p.depthSegments || 1) > 1) return null;
    const D = [p.width, p.height, p.depth], W = D.map((x, i) => x * [sc.x, sc.y, sc.z][i]), e = Math.min(0.2, Math.min(...W) * 0.2); o = softBox(...D, W.map((x, i) => e / Math.max(1e-6, [sc.x, sc.y, sc.z][i]))); axis = W.indexOf(Math.max(...W)); }
  else if (t === 'CylinderGeometry' || t === 'ConeGeometry') { if (p.openEnded || p.thetaLength < 6.28 || (!bent && p.heightSegments > 1 && 0)) return null;
    const rt = p.radiusTop ?? 0, rb = p.radiusBottom ?? p.radius, r = Math.max(rt, rb), R = r * Math.max(sc.x, sc.z), n = p.radialSegments, thin = Math.min(R, p.height * sc.y), cut = !bent && !laid && n <= 6 && R > 0.35 && (isFlat || n <= 4); if (rb < 1e-3) return null; // points down: leave it
    o = softCyl(rt, rb, p.height, cut ? n : Math.max(n, round(R)), p.thetaStart || 0, cut, Math.min(0.22, thin * 0.22) / S, bent || laid === 3 ? 0.09 : 0);
    if (bent) { g.computeBoundingBox(); const a = g.boundingBox; o.translate((a.min.x + a.max.x) / 2, (a.min.y + a.max.y) / 2, (a.min.z + a.max.z) / 2); } }
  else if (t === 'DodecahedronGeometry' || t === 'IcosahedronGeometry') { const R = p.radius * S; if (R < 0.05) return null; o = softRock(p.radius, (R < 0.4 ? 1 : R < 2 ? 3 : 5) - (Q ? 0 : 1), bent ? g.id % 7 : Math.round(p.radius * 31) % 7, pale || (p.detail || 0) > 0);
    if (bent) { g.computeBoundingBox(); o.computeBoundingBox(); const a = g.boundingBox, b = o.boundingBox, s = a.getSize(new THREE.Vector3()).divide(b.getSize(new THREE.Vector3())), c = a.getCenter(new THREE.Vector3()), m = b.getCenter(new THREE.Vector3()).multiply(s); o.scale(s.x, s.y, s.z); o.translate(c.x - m.x, c.y - m.y, c.z - m.z); } }
  else if (bent) return null;
  else if (t === 'LatheGeometry') { if (!laid) return null; o = new THREE.LatheGeometry(p.points, Math.max(p.segments, 44)); o.deleteAttribute('uv'); }
  else if (t === 'SphereGeometry') { const n = round(p.radius * S) + 4; if (p.widthSegments >= n || (p.widthSegments <= 5 && p.radius * S > 0.5)) return null; const part = p.thetaLength / Math.PI; o = new THREE.SphereGeometry(p.radius, n, Math.max(p.heightSegments, Math.round(n * 0.62 * part) + 1), p.phiStart, p.phiLength, p.thetaStart, p.thetaLength); o.deleteAttribute('uv'); }
  else if (t === 'TorusGeometry') { const R = p.radius * S, ts = R < 0.6 ? 20 : R < 3 ? 32 : 56, rs = p.tube * S < 0.12 ? 6 : 12; if (p.radialSegments <= 4 && p.tube * S > 0.3) return null; const f = p.arc / 6.283185; o = new THREE.TorusGeometry(p.radius, p.tube, Math.max(p.radialSegments, rs >> (Q ? 0 : 1)), Math.max(p.tubularSegments, Math.round(ts * f)), p.arc); o.deleteAttribute('uv'); }
  else if (t === 'CapsuleGeometry') { o = new THREE.CapsuleGeometry(p.radius, p.length, 6, Math.max(14, p.radialSegments)); o.deleteAttribute('uv'); }
  if (o && B !== I) o.applyMatrix4(B); if (o) grain(o, sc, axis, laid); cache.set(key, o); return o;
}

// Built stone: 1 laid in courses (towers, tall posts), 2 paved on top as well (the floors of the dungeons).
function laidKind(o, g, m, sc) { if (o.userData.look === 'brick') return 1; if (o.userData.look === 'straw') return 3; const p = g.parameters; if (g.type !== 'CylinderGeometry' || o.userData.look || !m.isMeshLambertMaterial || o.isInstancedMesh) return 0; m.color.getHSL(hsl); if (hsl.s > 0.5) return 0;
  const R = p.radiusBottom * sc.x, T = p.radiusTop * sc.x, H = p.height * sc.y; return T > 3.4 && H > 0.9 && H < 1.7 && R > T * 0.8 && R < T * 0.95 ? 2 : R > 0.6 && R < 1.35 && T > R * 0.7 && H > 7 && !(m.color.r > m.color.b * 3) ? 1 : 0; }
const hsl = {}; let levelAt = null; // levelAt(mesh): the level a prop stands on
// Soften everything under `roots` (one object or a list). Safe to call again on the same things.
export function soften(roots, quality, levels) {
  if (quality !== undefined) Q = quality; if (levels) levelAt = levels; const mats = new Set(), left = [];
  for (const root of [].concat(roots)) { root.updateWorldMatrix(false, true); root.traverse((o) => {
    if (!o.isMesh || o.isSkinnedMesh || o.userData.crisp || !o.geometry || done.has(o.geometry)) return; const m = o.material; if (Array.isArray(m) || !m || m.isShaderMaterial || m.map) return;
    let n = null; const g = o.geometry; if (g.type === 'CylinderGeometry') { const s3 = o.getWorldScale(new THREE.Vector3()), kind = columnKind(o, s3); if (window.__crag && kind) window.__crag.push([o, kind]); if (kind && carve(o, s3, kind, Q, levelAt?.(o))) { done.set(o.geometry, 1); return; } }
    if (m.flatShading && !flat.has(m)) flat.set(m, 1); const isFlat = flat.has(m); if (isFlat) mats.add(m);
    if (TYPES[g.type] && g.parameters && !g.attributes.color && !m.vertexColors && !(m.isMeshBasicMaterial && g.type === 'BoxGeometry')) { const sc = new THREE.Vector3(); o.getWorldScale(sc); if (o.isInstancedMesh && o.count) { const im = new THREE.Matrix4(); o.getMatrixAt(o.count >> 1, im); const s2 = new THREE.Vector3().setFromMatrixScale(im); if (s2.x > 0.01) sc.multiply(s2); } sc.x = Math.max(0.02, Math.abs(sc.x)); sc.y = Math.max(0.02, Math.abs(sc.y)); sc.z = Math.max(0.02, Math.abs(sc.z));
      m.color?.getHSL(hsl); n = remake(g, sc, isFlat, hsl.l > 0.8, laidKind(o, g, m, sc)); }
    if (n) { done.set(n, 1); if (o.isInstancedMesh && Object.keys(g.attributes).some((k) => g.attributes[k].isInstancedBufferAttribute)) { left.push(o); return; } o.geometry = n; } else if (isFlat) left.push(o);
  }); }
  // the shapes that stay cut (gems, hulls, bent sails) carry their flat faces in the shape itself, so one material can serve both
  const fl = new Map(); for (const o of left) { const g = o.geometry; if (done.has(g)) continue; let f = fl.get(g); if (!f) { f = g.index ? g.toNonIndexed() : g; if (f !== g) { f.computeVertexNormals(); f.userData = g.userData; } else f.computeVertexNormals(); done.set(f, 1); fl.set(g, f); } o.geometry = f; }
  for (const m of mats) if (m.flatShading) { m.flatShading = false; m.needsUpdate = true; }
}
