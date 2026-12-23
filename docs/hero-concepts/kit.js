// Small modelling kit for the hero concepts: soft shapes, tapered tubes, folded cloth, tufts, and painted surfaces.
import * as T from './three.js';
export { T };
let seed = 7; export const reseed = (n) => { seed = n; }; export const R = () => { seed = (seed * 16807) % 2147483647; return seed / 2147483647; };
export const V = (x, y, z) => new T.Vector3(x, y, z);

// painted surfaces: each is a grey canvas used both as bump and as gentle colour variation
const tex = {}; function surf(kind) {
  if (tex[kind]) return tex[kind]; const c = document.createElement('canvas'); c.width = c.height = 256; const x = c.getContext('2d'); x.fillStyle = '#ddd'; x.fillRect(0, 0, 256, 256); let s = 99; const r = () => { s = (s * 16807) % 2147483647; return s / 2147483647; };
  const blot = (n, a, rad) => { for (let i = 0; i < n; i++) { const g = r() > 0.5 ? 255 : 90, px = r() * 256, py = r() * 256, q = rad * (0.4 + r()); for (const dx of [-256, 0, 256]) for (const dy of [-256, 0, 256]) { const gr = x.createRadialGradient(px + dx, py + dy, 0, px + dx, py + dy, q); gr.addColorStop(0, `rgba(${g},${g},${g},${a})`); gr.addColorStop(1, `rgba(${g},${g},${g},0)`); x.fillStyle = gr; x.fillRect(px + dx - q, py + dy - q, q * 2, q * 2); } } };
  if (kind === 'cloth') { blot(40, 0.14, 50); for (let i = 0; i < 256; i += 4) { x.fillStyle = 'rgba(60,60,60,.22)'; x.fillRect(i, 0, 1.6, 256); x.fillRect(0, i, 256, 1.6); } }
  if (kind === 'knit') for (let i = 0; i < 256; i += 16) for (let j = 0; j < 256; j += 10) { x.strokeStyle = 'rgba(50,50,50,.55)'; x.lineWidth = 3; x.beginPath(); x.moveTo(i, j); x.lineTo(i + 8, j + 9); x.lineTo(i + 16, j); x.stroke(); }
  if (kind === 'clay') { blot(130, 0.16, 26); for (let i = 0; i < 26; i++) { x.fillStyle = `rgba(70,70,70,${0.05 + r() * 0.12})`; x.fillRect(0, r() * 256, 256, 1 + r() * 4); } for (let i = 0; i < 260; i++) { x.fillStyle = 'rgba(50,50,50,.5)'; x.fillRect(r() * 256, r() * 256, 1.5, 1.5); } }
  if (kind === 'metal') { blot(70, 0.12, 40); for (let i = 0; i < 90; i++) { x.strokeStyle = `rgba(${r() > 0.5 ? 255 : 60},${120},${120},.25)`; x.beginPath(); const a = r() * 256, b = r() * 256; x.moveTo(a, b); x.lineTo(a + r() * 40 - 20, b + r() * 14 - 7); x.stroke(); } }
  if (kind === 'leather') { blot(260, 0.2, 9); blot(30, 0.12, 50); }
  if (kind === 'wood') for (let i = 0; i < 90; i++) { x.strokeStyle = `rgba(60,60,60,${0.1 + r() * 0.3})`; x.lineWidth = 0.6 + r() * 2; const a = r() * 256; x.beginPath(); x.moveTo(a, 0); x.bezierCurveTo(a + 9, 80, a - 9, 170, a, 256); x.stroke(); }
  if (kind === 'skin') blot(60, 0.05, 40);
  const t = new T.CanvasTexture(c); t.wrapS = t.wrapT = T.RepeatWrapping; t.colorSpace = T.SRGBColorSpace; t.anisotropy = 4; return (tex[kind] = t);
}
export const mat = (color, kind = 'cloth', rep = 3, o = {}) => { const t = surf(kind).clone(); t.repeat.set(rep, rep); t.needsUpdate = true; return new T.MeshStandardMaterial({ color, map: t, bumpMap: t, bumpScale: { cloth: 1.2, knit: 5, clay: 3, metal: 0.8, leather: 1.6, wood: 3, skin: 0.2 }[kind], roughness: { metal: 0.36, leather: 0.55, clay: 0.82, skin: 0.6 }[kind] ?? 0.92, metalness: kind === 'metal' ? 0.9 : 0, side: T.DoubleSide, ...o }); };
export const plain = (color, o = {}) => new T.MeshStandardMaterial({ color, roughness: 0.5, ...o });
export const INK = plain(0x14110f, { roughness: 0.18 }), WHITE = plain(0xffffff, { roughness: 0.3, emissive: 0xffffff, emissiveIntensity: 0.25 });

export class Fig extends T.Group {
  constructor() { super(); this.glows = []; this.ticks = []; }
  put(geo, m, p = [0, 0, 0], r = [0, 0, 0], s = [1, 1, 1], to = this) { const o = new T.Mesh(geo, m); o.position.set(...p); o.rotation.set(...r); o.scale.set(...(s.length ? s : [s, s, s])); o.castShadow = o.receiveShadow = true; to.add(o); return o; }
  ball(m, p, s, r, to) { return this.put(BALL, m, p, r, typeof s === 'number' ? [s, s, s] : s, to); }
  block(m, p, s, r, to, pw = 0.35) { return this.put(sq(pw), m, p, r, s, to); } // a soft-edged box
  tube(m, pts, rad, to = this, o = {}) { return this.put(tube(pts.map((p) => V(...p)), rad, o), m, undefined, undefined, undefined, to); }
  cloth(m, prof, o = {}, p, r, s, to) { return this.put(lathe(prof, o), m, p, r, s, to); }
  ring(m, p, rad, th, r = [Math.PI / 2, 0, 0], s, to) { return this.put(new T.TorusGeometry(rad, th, 10, 40), m, p, r, s, to); }
  plate(m, pts, depth, p, r, s, to, holes) { const sh = new T.Shape(); pts.forEach((q, i) => (i ? (q.length > 2 ? sh.quadraticCurveTo(q[0], q[1], q[2], q[3]) : sh.lineTo(q[0], q[1])) : sh.moveTo(q[0], q[1]))); if (holes) sh.holes = holes; return this.put(new T.ExtrudeGeometry(sh, { depth, bevelSize: depth * 0.4, bevelThickness: depth * 0.4, bevelSegments: 2, curveSegments: 14 }), m, p, r, s, to); }
  // tufts: many tapering blades. at(i, n) gives { p, d, len } : root, direction, length
  tufts(m, n, at, w = 0.02, to = this, cols) {
    const g = tuftGeo(), im = new T.InstancedMesh(g, m, n), q = new T.Quaternion(), M = new T.Matrix4(), c = new T.Color(), up = V(0, 1, 0), tw = new T.Quaternion();
    for (let i = 0; i < n; i++) { const a = at(i, n); q.setFromUnitVectors(up, a.d.normalize()); tw.setFromAxisAngle(up, R() * 6.28); q.multiply(tw); const k = w * (0.7 + R() * 0.6); im.setMatrixAt(i, M.compose(a.p, q, V(k, a.len, k))); if (cols) im.setColorAt(i, c.set(cols[Math.floor(R() * cols.length)]).multiplyScalar(0.8 + R() * 0.35)); }
    im.castShadow = true; im.receiveShadow = n > 400 && !cols?.includes(0xffffff); im.frustumCulled = false; to.add(im); return im; }
  // his wisp: a small flame-bodied creature with a face, in whichever element is chosen
  wisp(p, r = 0.09, to = this) { const g = new T.Group(); g.position.set(...p); to.add(g); const m = new T.MeshStandardMaterial({ color: 0xffffff, emissive: 0xff8a2a, emissiveIntensity: 0.62, roughness: 0.6 }); const b = this.put(lathe([[0, -1], [0.75, -0.75], [1, -0.1], [0.72, 0.6], [0.28, 1.15], [0, 1.75]], {}), m, [0, 0, 0], [0, 0, 0], [r, r, r], g); b.castShadow = false; for (const x of [-1, 1]) this.put(BALL, INK, [x * r * 0.36, -r * 0.05, r * 0.88], [0, 0, 0], [r * 0.13, r * 0.22, r * 0.1], g).castShadow = false; const l = new T.PointLight(0xff8a2a, r * 7, 2.2, 1.6); g.add(l); this.glows.push(m, l); const y = p[1]; this.ticks.push((t) => { g.position.y = y + Math.sin(t * 2.4) * r * 0.16; g.rotation.y = Math.sin(t * 0.8) * 0.35; b.scale.y = r * (1 + Math.sin(t * 7) * 0.05); }); return g; }
  eyes(y, z, dx, r, to = this, o = {}) { for (const s of [-1, 1]) { this.ball(o.m || INK, [s * dx, y, z], [r, r * (o.tall || 1.25), r * 0.6], [0, s * (o.turn || 0.25), 0], to); this.ball(WHITE, [s * dx + r * 0.3, y + r * 0.45, z + r * 0.5], r * 0.24, undefined, to); } }
  setWisp(c) { for (const g of this.glows) { if (g.isLight) g.color.set(c); else { g.emissive.set(c); g.color.set(c); } } }
  tick(t) { for (const f of this.ticks) f(t); }
}
const BALL = new T.SphereGeometry(1, 40, 28);
const sqs = {}; function sq(p) { if (sqs[p]) return sqs[p]; const g = new T.SphereGeometry(1, 40, 28), a = g.attributes.position, f = (v) => Math.sign(v) * Math.pow(Math.abs(v), p); for (let i = 0; i < a.count; i++) { const x = f(a.getX(i)), y = f(a.getY(i)), z = f(a.getZ(i)); a.setXYZ(i, x, y, z); } g.computeVertexNormals(); return (sqs[p] = g); }
function tube(pts, rad, o) { // rad: a list spread along the curve; o.flat squashes it
  const N = o.seg || Math.max(12, pts.length * 8), S = 16, c = new T.CatmullRomCurve3(pts), fr = c.computeFrenetFrames(N), pos = [], uv = [], idx = [], P = V(0, 0, 0);
  for (let i = 0; i <= N; i++) { const t = i / N, k = t * (rad.length - 1), a = Math.min(rad.length - 2, Math.floor(k)), f = k - a, sf = f * f * (3 - 2 * f), r = rad.length > 1 ? rad[a] + (rad[a + 1] - rad[a]) * sf : rad[0]; c.getPointAt(t, P); for (let j = 0; j <= S; j++) { const an = j / S * 6.2832, x = Math.cos(an) * r, y = Math.sin(an) * r * (o.flat || 1), n = fr.normals[i], b = fr.binormals[i]; pos.push(P.x + n.x * x + b.x * y, P.y + n.y * x + b.y * y, P.z + n.z * x + b.z * y); uv.push(j / S, t * 2); } }
  for (let i = 0; i < N; i++) for (let j = 0; j < S; j++) { const e = i * (S + 1) + j; idx.push(e, e + 1, e + S + 1, e + 1, e + S + 2, e + S + 1); }
  for (const [ring, flip] of [[0, 0], [N, 1]]) { const k = pos.length / 3, q = c.getPointAt(flip ? 1 : 0); pos.push(q.x, q.y, q.z); uv.push(0.5, 0.5); for (let j = 0; j < S; j++) { const e = ring * (S + 1) + j; idx.push(...(flip ? [k, e, e + 1] : [k, e + 1, e])); } }
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.Float32BufferAttribute(pos, 3)); g.setAttribute('uv', new T.Float32BufferAttribute(uv, 2)); g.setIndex(idx); g.computeVertexNormals(); return g; }
// a turned shape through [radius, height] points. o.folds: number of pleats, o.deep: how deep at the bottom, o.gap: open at the front (radians), o.hem: raggedness, o.oval: depth/width
export function lathe(prof, o = {}) {
  const c = new T.CatmullRomCurve3(prof.map(([r, y]) => V(r, y, 0)), false, 'catmullrom', o.tight ?? 0.4), N = 40, S = 96, pos = [], uv = [], idx = [], gap = o.gap || 0; const y0 = prof[0][1], y1 = prof[prof.length - 1][1];
  for (let i = 0; i <= N; i++) { const p = c.getPoint(i / N), low = 1 - Math.min(1, Math.max(0, (p.y - Math.min(y0, y1)) / Math.abs(y1 - y0 || 1))); for (let j = 0; j <= S; j++) { const u = j / S, an = Math.PI / 2 + gap / 2 + u * (6.2832 - gap), f = o.folds ? 1 + (Math.sin(an * o.folds + Math.sin(an * 3) * 0.8) * 0.5 + Math.sin(an * o.folds * 0.5 + 1) * 0.5) * (o.deep || 0.08) * low * low * 1.4 : 1, r = Math.max(0, p.x) * f, hem = o.hem ? Math.pow(low, 6) * o.hem * (Math.sin(an * 17) * 0.5 + Math.sin(an * 7 + 2)) : 0; pos.push(Math.cos(an) * r, p.y + hem, Math.sin(an) * r * (o.oval || 1)); uv.push(u * 2, i / N); } }
  for (let i = 0; i < N; i++) for (let j = 0; j < S; j++) { const e = i * (S + 1) + j; idx.push(e, e + S + 1, e + 1, e + 1, e + S + 1, e + S + 2); }
  const g = new T.BufferGeometry(); g.setAttribute('position', new T.Float32BufferAttribute(pos, 3)); g.setAttribute('uv', new T.Float32BufferAttribute(uv, 2)); g.setIndex(idx); g.computeVertexNormals();
  if (!gap) { const n = g.attributes.normal; for (let i = 0; i <= N; i++) { const a = i * (S + 1), b = a + S, q = V(n.getX(a) + n.getX(b), n.getY(a) + n.getY(b), n.getZ(a) + n.getZ(b)).normalize(); n.setXYZ(a, q.x, q.y, q.z); n.setXYZ(b, q.x, q.y, q.z); } } return g; }
let tg; function tuftGeo() { if (tg) return tg; const pos = [], nor = [], idx = []; for (let i = 0; i <= 4; i++) { const t = i / 4, w = (1 - t * t) * (0.7 + 0.6 * Math.sin(t * 3)); for (const [x, z] of [[-1, 0], [0, 0.6], [1, 0], [0, -0.6]]) { pos.push(x * w, t, z * w); nor.push(x * 0.35, 1, z * 0.5); } } for (let i = 0; i < 4; i++) for (let j = 0; j < 4; j++) { const e = i * 4 + j, f = i * 4 + (j + 1) % 4; idx.push(e, e + 4, f, f, e + 4, f + 4); } tg = new T.BufferGeometry(); tg.setAttribute('position', new T.Float32BufferAttribute(pos, 3)); tg.setAttribute('normal', new T.Float32BufferAttribute(nor, 3)); tg.setIndex(idx); return tg; }
// a point on an ellipsoid shell, for tufts
export const shell = (c, s, f = () => true) => { for (;;) { const y = R() * 2 - 1, a = R() * 6.2832, h = Math.sqrt(1 - y * y), n = V(Math.cos(a) * h, y, Math.sin(a) * h); if (f(n)) return { p: V(c[0] + n.x * s[0], c[1] + n.y * s[1], c[2] + n.z * s[2]), n: V(n.x / s[0], n.y / s[1], n.z / s[2]).normalize() }; } };
