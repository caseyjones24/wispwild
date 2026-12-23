// Cliffs, mesas, sea stacks and great trunks. The worlds are laid out with plain round columns; this gives each one the shape
// of the thing it stands for. The top keeps its height and its radius (you stand on it) and the sides stay close to the
// collider, so only the look changes. soften.js calls it for every big column; a mesh can say what it is with userData.look:
//   'crag' rock in broken layers with turf hanging over the rim, 'bark' a trunk with deep ridges, 'brick' laid stone, 'straw' stacked hay (both of those are drawn by soften.js), 'plain' leave it.
import * as THREE from 'three';
import { patchLit, patchRock } from './shaders.js';

const fr = (x) => x - Math.floor(x), h2 = (a, b) => fr(Math.sin(a * 127.1 + b * 311.7) * 43758.5453), sm = (t) => t * t * (3 - 2 * t), mix = (a, b, t) => a + (b - a) * t, clamp = (x) => Math.max(0, Math.min(1, x));
// Smooth noise round a circle: n bumps to the turn, so it meets itself.
const round = (a, n, s) => { const x = fr(a / 6.283185) * n, i = Math.floor(x), t = sm(x - i); return mix(h2(i % n, s), h2((i + 1) % n, s), t); };

// What grows on top of a cliff in each world (null: bare rock all the way up).
const LIP = { main: 0x55702e, mist: 0x4a6a4a, gale: 0x6a8040, dusk: 0x4a4a62, hush: null, cap: 0x46603c, echo: 0x8aa68e, prism: 0x6a5aa8, storm: 0x5e7a62, wool: 0x6e8c40, clock: 0x5a7040, tee: 0x8a8a4a, tind: 0xa88c48, bub: 0x4e8e78, tide: 0x5a8a62, rime: 0xe8f2fa, gliss: 0xeef4fb, bloom: 0x3f8a34, dune: null, ring: 0x6a7a58, year: 0x6e8040, weir: 0x5c7c40, trun: 0x7a7a48, lode: 0x5a6a50, slip: 0x9a7a4a, sway: 0x4a6a34, span: 0x6a8050, mum: 0x5c7c40, moon: null, cinder: null, sun: null };

// lip: a Color or null. Returns a shape with vertex colours: shade times `col`.
export function cragGeo(rt, rb, h, { seed = 1, col, lip = null, q = 1 } = {}) {
  const big = Math.max(rt, rb), N = Math.round(Math.min(64, Math.max(28, big * 9)) * [0.6, 1, 1.15][q]), M = Math.round(Math.min(26, Math.max(8, h * 1.5)) * [0.6, 1, 1.15][q]);
  const pos = [], cols = [], idx = [], c = new THREE.Color(), nb = Math.max(3, Math.round(h / 2.1)), nf = Math.max(5, Math.round(big * 1.7 + 3)), ledge = Math.min(0.55, big * 0.11), skin = (r, g, b) => cols.push(r, g, b);
  const drip = (a) => 0.25 + Math.min(1.5, h * 0.16) * round(a, nf * 2, seed + 3) ** 1.6;
  const slim = clamp((h / big - 2.8) / 1.2), nk = 6 + seed % 3, breaks = 3 + seed % 3;
  const post = (a, y) => { // a slender stack: a few tall faces side by side, each snapped off at its own height
    const up = y / h, t = fr(a / 6.283185 + seed * 0.137) * nk, i = Math.floor(t), f = t - i - 0.5, edge = Math.abs(f) * 2, wd = Math.cos(Math.PI / nk) / Math.cos(f * 6.283185 / nk), b = up * breaks + h2(i, seed) * 1.7, n = Math.floor(b), g = b - n, sag = 1 - sm(clamp((up - 0.86) / 0.14));
    const o = (n) => (h2(i + n * 13, seed + 5) - 0.55) * big * 0.17, step = mix(o(n), o(n + 1), sm(clamp((g - 0.9) / 0.1))), foot = sm(clamp(1 - up * 3.2)) * big * 0.13 * (0.3 + h2(i, seed + 8)), crack = clamp((edge - 0.86) / 0.14) * big * 0.05;
    return [mix(mix(rb, rt, up) * mix(1, wd * 1.05, 0.8), rt, 1 - sag) + (step + foot - crack) * sag, clamp(0.72 + step / big * 1.6 - crack / big * 5 + (h2(i, n + seed) - 0.5) * 0.3)]; };
  const at = (a, y) => { const p = layered(a, y); if (!slim) return p; const k = post(a, y); return [mix(p[0], k[0], slim), mix(p[1], k[1], slim)]; };
  const layered = (a, y) => { // how far out the rock stands at an angle and height, and how deep in shade it is
    const up = y / h, base = mix(rb, rt, up), b = up * nb + (round(a, 5, seed + 9) - 0.5) * 0.9, i = Math.floor(b), f = b - i, sag = 1 - sm(clamp((up - 0.8) / 0.2)); // broken layers, wandering up and down
    const layer = (round(a, nf, seed + i * 7) - 0.62) * ledge * 1.7, next = (round(a, nf, seed + (i + 1) * 7) - 0.62) * ledge * 1.7, s = mix(layer, next, sm(clamp((f - 0.72) / 0.28))) - 0.35 * ledge * Math.max(0, 1 - Math.abs(f - 0.86) / 0.14);
    const rib = round(a, nf, seed + 50), cleft = Math.max(0, 1 - Math.abs(rib - 0.42) / 0.12) * ledge * 1.1, foot = sm(clamp(1 - up * 4)) * ledge * (0.3 + round(a, nf + 2, seed + 70));
    return [base + (s - cleft) * (0.25 + 0.75 * sag) + foot, clamp(0.62 + (s - cleft) / ledge * 0.42 + 0.2)]; };
  for (let j = 0; j <= M; j++) for (let i = 0; i < N; i++) { const a = i / N * 6.283185, y = j / M * (h - 0.12), [r0, sh] = at(a, y), d = h - y, wet = lip ? clamp((drip(a) - d) / 0.18 + 0.5) : 0, r = lip && d < 0.7 ? Math.max(r0, rt) + 0.1 : r0;
    pos.push(Math.sin(a) * r, y, Math.cos(a) * r); const k = mix(0.7, 1.12, sh) * mix(0.72, 1, clamp(y / 1.6 + 0.2)); c.copy(col).multiplyScalar(k); if (wet) c.lerp(lip, wet).multiplyScalar(1 - 0.18 * wet * clamp(d)); skin(c.r, c.g, c.b); }
  const rows = M + 1, top = [[0.985, 0], [0.8, 0], [0.4, 0]]; for (const [k] of top) for (let i = 0; i < N; i++) { const a = i / N * 6.283185, t = 0.86 + 0.26 * round(a, nf, seed + k * 90); pos.push(Math.sin(a) * rt * k, h, Math.cos(a) * rt * k); c.copy(lip || col).multiplyScalar(lip ? t : t * 1.05); skin(c.r, c.g, c.b); }
  pos.push(0, h, 0); c.copy(lip || col); skin(c.r, c.g, c.b); const R = rows + top.length;
  for (let j = 0; j + 1 < R; j++) for (let i = 0; i < N; i++) { const p = j * N + i, n = j * N + (i + 1) % N; idx.push(p, n, n + N, p, n + N, p + N); }
  for (let i = 0; i < N; i++) idx.push((R - 1) * N + i, (R - 1) * N + (i + 1) % N, R * N);
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(cols, 3)); g.setIndex(idx); g.computeVertexNormals(); return g;
}

// A trunk: ridges that wander and split as they climb, and a foot that spreads into the ground.
export function barkGeo(rt, rb, h, { seed = 1, q = 1 } = {}) {
  const N = [22, 40, 48][q], M = Math.round(Math.min(18, Math.max(6, h * 0.8)) * [0.6, 1, 1][q]), pos = [], idx = [], n1 = 9 + seed % 4;
  for (let j = 0; j <= M; j++) for (let i = 0; i < N; i++) { const up = j / M, a = i / N * 6.283185, w = a + Math.sin(up * 5 + seed) * 0.16, r = mix(rb, rt, up), f = round(w, n1, seed) * 0.6 + round(w + up * 0.6, n1 * 2, seed + 5) * 0.4, foot = Math.max(0, 1 - up * h / (rb * 1.5)) ** 2, k = 1 + (f - 0.55) * 0.2 + foot * 0.28 * round(a, 5, seed + 2); pos.push(Math.sin(a) * r * k, up * h, Math.cos(a) * r * k); }
  pos.push(0, h, 0); for (let j = 0; j < M; j++) for (let i = 0; i < N; i++) { const p = j * N + i, n = j * N + (i + 1) % N; idx.push(p, n, n + N, p, n + N, p + N); } for (let i = 0; i < N; i++) idx.push(M * N + i, M * N + (i + 1) % N, (M + 1) * N);
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); g.computeVertexNormals(); return g;
}

const rockMat = {}; const cliffM = (m, tall) => (rockMat[tall + '|' + m.side + '|' + m.emissive.getHex()] ??= patchRock(new THREE.MeshLambertMaterial({ vertexColors: true, side: m.side, emissive: m.emissive, emissiveIntensity: m.emissiveIntensity }), true, tall)); // icy cliffs keep their faint glow
const cache = new Map(), hsl = {}, one = new THREE.Vector3();
const levelOf = (o) => { for (; o; o = o.parent) if (o.userData.level) return o.userData.level; return null; };

// The flat disc some columns carry as a cap, lying just at their top.
function lidOf(o, p, sc) { const e = o.matrixWorld.elements, top = e[13] + p.height * sc.y / 2; if (!o.parent || o.parent.children.length > 60) return null;
  return o.parent.children.find((c) => { const q = c.isMesh && c.geometry.parameters, w = c.matrixWorld.elements; if (c === o || !q || c.geometry.type !== 'CylinderGeometry' || q.height > 1 || !c.material.isMeshLambertMaterial || q.radiusTop < p.radiusTop * 0.9 || q.radiusTop > p.radiusTop * 1.25) return false; const y = w[13] + q.height * sc.y / 2; return Math.abs(w[12] - e[12]) + Math.abs(w[14] - e[14]) < 0.1 && y > top - 0.3 && y < top + 0.3; }) || null; }

// What a column should be, or null to leave it to soften.js.
export function columnKind(o, sc) {
  const g = o.geometry, p = g.parameters, m = o.material, look = o.userData.look; if (look === 'plain' || g.type !== 'CylinderGeometry' || !p || p.openEnded || p.thetaLength < 6.28 || o.isInstancedMesh || !m.isMeshLambertMaterial || m.transparent || Math.max(m.emissive.r, m.emissive.g, m.emissive.b) * m.emissiveIntensity > 0.2) return null;
  const R = Math.max(p.radiusTop, p.radiusBottom) * Math.max(sc.x, sc.z), H = p.height * sc.y; if (look) return look; if (p.radialSegments > 16) return null; if (R < 1.35 || H < (R < 1.7 ? 6 : 3.2) || H < R * 0.7 || p.radiusTop < p.radiusBottom * 0.3 || p.radiusTop > p.radiusBottom * 1.02) return null;
  m.color.getHSL(hsl); const c = m.color, wood = hsl.s > 0.24 && c.r > c.g && c.g > c.b && hsl.l < 0.12; if (wood) return R < 1.7 ? null : 'bark'; return hsl.s > 0.62 && hsl.l > 0.12 && c.b < c.r ? null : 'crag';
}
// Give one column its new shape. Returns true if it did.
export function carve(o, sc, kind, q, level) {
  const g = o.geometry, p = g.parameters; g.computeBoundingBox(); const b = g.boundingBox, cx = (b.min.x + b.max.x) / 2, cz = (b.min.z + b.max.z) / 2, h = b.max.y - b.min.y, lv = levelOf(o) || level; if (Math.abs(sc.x - sc.z) > 0.01 * sc.x || Math.max(b.max.x - b.min.x, b.max.z - b.min.z) > Math.max(p.radiusTop, p.radiusBottom) * 2.4) return false;
  if (kind !== 'crag' && kind !== 'bark') return false; const e = o.matrixWorld.elements, seed = 1 + Math.floor(h2(Math.round(e[12]), Math.round(e[14])) * 97), lid = lidOf(o, p, sc), hx = lid ? lid.material.color.getHex() : LIP[lv];
  if (lid && kind === 'crag') lid.visible = false; // its turf is part of the cliff now
  const k = [kind, p.radiusTop, p.radiusBottom, h, sc.x, sc.y, seed, o.material.color.getHex(), hx].join(); let n = cache.get(k);
  if (!n) { const S = sc.x, Y = sc.y; n = kind === 'bark' ? barkGeo(p.radiusTop * S, p.radiusBottom * S, h * Y, { seed, q }) : cragGeo(p.radiusTop * S, p.radiusBottom * S, h * Y, { seed, q, col: o.material.color, lip: hx ? new THREE.Color(hx) : null });
    if (kind === 'bark') { const P = n.attributes.position, a = new Float32Array(P.count * 4); for (let i = 0; i < P.count; i++) { a[i * 4] = P.getX(i); a[i * 4 + 1] = P.getY(i); a[i * 4 + 2] = P.getZ(i); a[i * 4 + 3] = 2; } n.setAttribute('aSoft', new THREE.BufferAttribute(a, 4)); }
    n.scale(1 / S, 1 / Y, 1 / S); n.translate(cx, b.min.y, cz); cache.set(k, n); }
  o.geometry = n; if (kind === 'crag') { o.material = cliffM(o.material, h * sc.y > Math.max(p.radiusTop, p.radiusBottom) * sc.x * 3.6); o.receiveShadow = true; } return true;
}
