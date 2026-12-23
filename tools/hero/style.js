// The style test: one painting rule for everything (hero, keeper, wisp, rock, house), staged in the running game.
// Loaded into the page by styleshot.js; the game itself does not use any of this yet.
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { HeroLook, heroEnv, heroMaterials, loadHeroTextures } from '/src/hero.js';
import { glowSprite } from '/src/fx.js';
import { groundAt } from '/src/world.js';
import { broadleaf } from '/src/flora.js';

const NOISE = /* glsl */`
float ph(vec3 p){ return fract(sin(dot(p, vec3(127.1, 311.7, 74.7))) * 43758.5453); }
float pn(vec3 p){ vec3 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f); return mix(mix(mix(ph(i), ph(i+vec3(1,0,0)), f.x), mix(ph(i+vec3(0,1,0)), ph(i+vec3(1,1,0)), f.x), f.y), mix(mix(ph(i+vec3(0,0,1)), ph(i+vec3(1,0,1)), f.x), mix(ph(i+vec3(0,1,1)), ph(i+vec3(1,1,1)), f.x), f.y), f.z); }`;
// Paint: light falls in three soft steps with a brushed edge, shadows turn cool (or warm, for skin), and a thin sky-coloured rim lifts the shape.
export function paint(mat, o = {}) {
  const { scale = 14, tint = [0.62, 0.70, 1.02], rim = 0.35, amb = 1, brush = 0.16, spec = 0.5, soft = 0.1, stroke = 0.12, gain = 1 } = o, f = (x) => Number(x).toFixed(4);
  mat.onBeforeCompile = (s) => {
    s.vertexShader = s.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vPt;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvPt = position;');
    s.fragmentShader = s.fragmentShader.replace('#include <common>', '#include <common>\nvarying vec3 vPt;' + NOISE).replace('#include <opaque_fragment>', /* glsl */`{
      vec3 alb = max(diffuseColor.rgb * (1.0 - metalnessFactor), vec3(0.004)), dd = reflectedLight.directDiffuse; float L = max(max(dd.r / alb.r, dd.g / alb.g), dd.b / alb.b);
      vec3 q = vPt * ${f(scale)}; float br = pn(vec3(q.x, q.y * 0.45, q.z)) * 0.65 + pn(q * 2.3) * 0.35 - 0.5, l = L + br * ${f(brush)};
      float a = smoothstep(${f(0.16 - soft)}, ${f(0.16 + soft)}, l), b = smoothstep(${f(0.58 - soft)}, ${f(0.58 + soft)}, l), t = a * 0.52 + b * 0.48;
      vec3 key = L > 1e-4 ? dd / (alb * L) : vec3(1.0); vec3 col = alb * ${f(gain)} * (1.0 + br * ${f(stroke)} * 2.0);
      vec3 sh = reflectedLight.indirectDiffuse / alb; sh = mix(vec3(dot(sh, vec3(0.333))), sh, 0.6) * vec3(${tint.map(f).join(',')}) * ${f(amb)};
      vec3 lit = col * (sh * mix(1.0, 0.8, t) + key * t * 0.92); float sp = dot(reflectedLight.directSpecular, vec3(0.333)); 
      lit += key * smoothstep(0.10, 0.34, sp) * ${f(spec)} * 0.35 + reflectedLight.indirectSpecular * ${f(spec)};
      float nv = saturate(dot(normal, normalize(vViewPosition))), up = 0.5 + 0.5 * inverseTransformDirection(normal, viewMatrix).y; float r = smoothstep(0.62, 0.90, 1.0 - nv + br * 0.12);
      lit += (col * 0.7 + 0.12) * vec3(0.75, 0.88, 1.1) * r * up * ${f(rim)}; 
      outgoingLight = mix(lit, outgoingLight * 1.05, metalnessFactor) + totalEmissiveRadiance; }
    #include <opaque_fragment>`);
  };
  mat.customProgramCacheKey = () => 'paint' + JSON.stringify(o); mat.needsUpdate = true; return mat;
}

function paintPeople(m, c) {
  const S = (k, o, n = 0.35) => { const x = m[k]; x.normalScale?.setScalar(n); x.envMapIntensity = 0.25; if (x.sheen !== undefined) x.sheen = 0; paint(x, { ...o }); if (c[k] !== undefined) x.color.set(c[k]); };
  S('skin', { scale: 22, tint: [1.0, 0.86, 0.88], rim: 0.3, spec: 0.05, soft: 0.34, brush: 0.02, stroke: 0.02, amb: 1.05, gain: 0.74 }, 0);
  for (const k of ['tunic', 'cloak', 'cowl', 'trousers', 'linen']) { S(k, { scale: 16, spec: 0, soft: 0.16, brush: 0.10, stroke: 0.07, amb: 1.35, gain: 1.45 }, 0.3); m[k].roughness = 1; }
  for (const k of ['leather', 'leather_dark', 'wood']) S(k, { scale: 26, spec: 0.7, brush: 0.14, soft: 0.1, stroke: 0.12, amb: 1.25, gain: 1.5 }, 0.6);
  S('hair', { scale: 26, spec: 0.8, soft: 0.14, brush: 0.1, rim: 0.7, amb: 1.4, gain: 1.7 }, 0.5); S('trim', { scale: 30 }); S('metal', { scale: 30 }); m.metal.roughness = 0.42; m.metal.roughnessMap = null; m.metal.envMapIntensity = 1.1;
  m.eye.envMapIntensity = 0.7; return m;
}

// ---- rock: a boulder is the space inside a handful of planes, their edges worn soft and catching the light
const rand = (s) => () => { s = Math.imul(s ^ (s >>> 15), 2246822519) + 0x9e3779b9 | 0; return ((s ^ (s >>> 13)) >>> 0) / 4294967296; };
export function boulder(seed, { n = 15, sx = 1, sy = 0.8, sz = 1, det = 34, wear = 0.055, base = [0.235, 0.225, 0.215], moss = 0.6 } = {}) {
  const R = rand(seed * 7919 + 13), pl = []; for (let i = 0; i < n; i++) { const y = 1 - 2 * (i + 0.5) / n, a = i * 2.39996 + R() * 0.9, r = Math.sqrt(1 - y * y), v = new THREE.Vector3(Math.cos(a) * r, y + (R() - 0.5) * 0.4, Math.sin(a) * r).normalize(); pl.push([v, 0.74 + R() * 0.28, 0.86 + R() * 0.28]); }
  const g = new THREE.IcosahedronGeometry(1, det), p = g.attributes.position, c = new Float32Array(p.count * 3), d = new THREE.Vector3(), up = [];
  for (let i = 0; i < p.count; i++) {
    d.fromBufferAttribute(p, i).normalize(); let m = 1e9, m2 = 1e9, tone = 1, ny = 0; for (const [v, h, t] of pl) { const k = d.dot(v); if (k < 0.08) continue; const r = h / k; if (r < m) { m2 = m; m = r; tone = t; ny = v.y; } else if (r < m2) m2 = r; }
    const e = Math.max(0, 1 - (m2 - m) / (wear * 1.6)), r = m - e * e * wear * 0.5, w = 1 + Math.sin(d.x * 9 + d.y * 13 + seed) * Math.sin(d.z * 11 - d.y * 7) * 0.010; p.setXYZ(i, d.x * r * w * sx, d.y * r * w * sy, d.z * r * w * sz);
    const lo = Math.min(1, Math.max(0, (d.y + 0.75) / 0.9)), k = tone * (0.72 + 0.28 * lo) + e * e * 0.42; const ms = THREE.MathUtils.smoothstep(ny * 0.8 + d.y * 0.35 + Math.sin(d.x * 8 + seed) * Math.cos(d.z * 7) * 0.16 - e * 0.12, 0.62, 0.72) * moss;
    const C = [base[0] * k, base[1] * k, base[2] * (k * 0.98 + (1 - lo) * 0.06)], M = [0.17, 0.25, 0.055]; for (let j = 0; j < 3; j++) c[i * 3 + j] = C[j] * (1 - ms) + M[j] * ms * (0.8 + tone * 0.35);
  }
  g.setAttribute('color', new THREE.BufferAttribute(c, 3)); g.deleteAttribute('uv'); const q = weld(g); q.computeVertexNormals(); return q;
}
function weld(g) { const p = g.attributes.position, c = g.attributes.color, m = new Map(), P = [], C = [], I = []; for (let i = 0; i < p.count; i++) { const k = `${Math.round(p.getX(i) * 2e4)},${Math.round(p.getY(i) * 2e4)},${Math.round(p.getZ(i) * 2e4)}`; let j = m.get(k); if (j === undefined) { j = P.length / 3; m.set(k, j); P.push(p.getX(i), p.getY(i), p.getZ(i)); C.push(c.getX(i), c.getY(i), c.getZ(i)); } I.push(j); } const g2 = new THREE.BufferGeometry(); g2.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g2.setAttribute('color', new THREE.Float32BufferAttribute(C, 3)); g2.setIndex(I); return g2; }
const std = (o) => new THREE.MeshStandardMaterial({ roughness: 1, vertexColors: true, ...o });
const add = (G, g, m, x = 0, y = 0, z = 0) => { const o = new THREE.Mesh(g, m); o.position.set(x, y, z); o.castShadow = o.receiveShadow = true; G.add(o); return o; };

// a hewn timber: worn corners, a slight bow, light along its edges
function timber(w, h, l, seed, col) { // length along y
  const R = rand(seed + 5), nx = 6, ny = 22, g = new THREE.BoxGeometry(w, l, h, nx, ny, nx), p = g.attributes.position, c = [], b1 = (R() - 0.5) * 0.05, b2 = (R() - 0.5) * 0.05, ph = R() * 9, T = 0.9 + R() * 0.25;
  for (let i = 0; i < p.count; i++) { let x = p.getX(i) / (w / 2), y = p.getY(i) / (l / 2), z = p.getZ(i) / (h / 2); const ex = Math.abs(x), ez = Math.abs(z), ey = Math.abs(y), e = ex * ez, k = 1 - 0.10 * Math.pow(e, 6) - 0.05 * Math.max(0, ey - 0.96) * 25 * 0.5; const wv = 1 + 0.035 * Math.sin(y * 9 + ph) + 0.02 * Math.sin(y * 21 + x * 3 + ph);
    p.setXYZ(i, x * w / 2 * k * wv + b1 * (1 - y * y) * l * 0.3, y * l / 2, z * h / 2 * k * wv + b2 * (1 - y * y) * l * 0.3); const gr = 0.90 + 0.13 * Math.sin((x + z * 1.7) * 11 + Math.sin(y * 5 + ph) * 1.4), t = T * gr + Math.pow(Math.max(e, ey > 0.985 ? 0.8 : 0), 10) * 0.55; c.push(col[0] * t, col[1] * t, col[2] * t); }
  g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); g.computeVertexNormals(); return g;
}
export function cottage(G) { // local: front faces +z, ground at 0
  const H = new THREE.Group(), stone = paint(std(), { scale: 9, spec: 0, soft: 0.09 }), wood = paint(std(), { scale: 10, spec: 0.1 }), wall = paint(std(), { scale: 5, spec: 0, brush: 0.2, stroke: 0.10 }), W = 5.4, D = 4.2, Hh = 2.7, BR = [0.30, 0.185, 0.105], R = rand(77);
  // plaster, warmer and darker toward its foot
  const box = new THREE.BoxGeometry(W, Hh, D, 24, 14, 24), bp = box.attributes.position, bc = []; for (let i = 0; i < bp.count; i++) { const y = bp.getY(i) / Hh + 0.5, k = 0.80 + 0.2 * y + 0.04 * Math.sin(bp.getX(i) * 3 + bp.getY(i) * 5); bc.push(0.62 * k, 0.52 * k, 0.36 * k); } box.setAttribute('color', new THREE.Float32BufferAttribute(bc, 3)); add(H, box, wall, 0, Hh / 2 + 0.3, 0);
  const gab = new THREE.Shape([new THREE.Vector2(-W / 2, 0), new THREE.Vector2(W / 2, 0), new THREE.Vector2(0, 2.75)]), gg = new THREE.ExtrudeGeometry(gab, { depth: D, bevelEnabled: false }); gg.setAttribute('color', new THREE.Float32BufferAttribute(new Array(gg.attributes.position.count).fill([0.60, 0.50, 0.345]).flat(), 3)); add(H, gg, wall, 0, Hh + 0.3, -D / 2);
  // foundation stones, course by course
  let sd = 1; for (const [ax, len, z0, ry] of [[0, W, D / 2, 0], [1, D, W / 2, 1], [2, D, -W / 2, 1]]) for (let row = 0; row < 2; row++) { let x = -len / 2 - 0.15; while (x < len / 2 + 0.05) { const w = 0.42 + R() * 0.4, h = row ? 0.34 : 0.46, tn = 0.9 + R() * 0.3; if (ax === 0 && Math.abs(x + w / 2 - 0.75) < 0.72) { x += w; continue; } const o = add(H, boulder(sd++, { n: 11, det: 11, wear: 0.1, base: [0.30 * tn, 0.275 * tn, 0.255 * tn], moss: row ? 0.7 : 0.3 }), stone); o.scale.set(w * 0.64, h * 0.82, 0.24); const y = row ? 0.60 : 0.2; if (ry) { o.position.set(z0, y, x + w / 2); o.rotation.y = Math.PI / 2; } else o.position.set(x + w / 2, y, z0); x += w; } }
  // frame
  const beam = (x1, y1, x2, y2, z, w = 0.24, side = 0) => { const l = Math.hypot(x2 - x1, y2 - y1), o = add(H, timber(w, 0.2, l, sd++, BR), wood); const a = Math.atan2(y2 - y1, x2 - x1) - Math.PI / 2; if (side) { o.rotation.set(0, Math.PI / 2, 0); o.rotateZ(-a * 0 + a); o.position.set(z, (y1 + y2) / 2, -(x1 + x2) / 2); } else { o.rotation.z = a; o.position.set((x1 + x2) / 2, (y1 + y2) / 2, z); } };
  const f = D / 2 + 0.03, t = Hh + 0.3; for (const x of [-W / 2 + 0.1, -0.15, 1.65, W / 2 - 0.1]) beam(x, 0.72, x, t, f, 0.28); beam(-W / 2 - 0.2, t, W / 2 + 0.2, t, f + 0.06, 0.32); beam(-W / 2, 0.86, -0.1, 0.86, f, 0.2); beam(-W / 2 + 0.2, 1.0, -1.95, t - 0.1, f, 0.18); beam(0, t, 0, t + 2.5, f, 0.24); beam(-1.5, t, -0.1, t + 1.45, f, 0.18); beam(1.5, t, 0.1, t + 1.45, f, 0.18);
  for (const x of [-D / 2 + 0.1, 0, D / 2 - 0.1]) { beam(x, 0.7, x, t, W / 2 + 0.03, 0.26, 1); beam(x, 0.7, x, t, -W / 2 - 0.03, 0.26, 1); }
  // door: planks, iron, a round handle; window with a warm light behind it
  for (let i = 0; i < 4; i++) { add(H, timber(0.30, 0.1, 2.05, sd++, [0.20, 0.27, 0.30]), wood, 0.28 + i * 0.315, 1.22, f + 0.02); } const iron = paint(new THREE.MeshStandardMaterial({ color: 0x3a3634, roughness: 0.5 }), { scale: 20 }); for (const y of [0.72, 1.72]) add(H, new THREE.BoxGeometry(1.15, 0.07, 0.05), iron, 0.73, y, f + 0.09); const h = add(H, new THREE.TorusGeometry(0.07, 0.016, 8, 20), iron, 1.12, 1.2, f + 0.11); add(H, boulder(301, { det: 14, n: 13, moss: 0.2, wear: 0.09 }), stone, 0.75, 0.06, f + 0.45).scale.set(0.85, 0.16, 0.45);
  const glass = new THREE.MeshBasicMaterial({ color: new THREE.Color(1.5, 0.92, 0.38) }); add(H, new THREE.PlaneGeometry(0.95, 0.9), glass, -1.05, 1.85, f - 0.01).castShadow = false; for (const [x, y, x2, y2, w] of [[-1.6, 1.38, -0.5, 1.38, 0.13], [-1.6, 2.32, -0.5, 2.32, 0.13], [-1.55, 1.38, -1.55, 2.32, 0.12], [-0.55, 1.38, -0.55, 2.32, 0.12], [-1.05, 1.38, -1.05, 2.32, 0.06], [-1.55, 1.85, -0.55, 1.85, 0.06]]) beam(x, y, x2, y2, f + 0.05, w);
  // roof: rows of hand-split shingles, each its own tone
  const sl = Math.hypot(W / 2 + 0.55, 3.31), an = Math.atan2(3.31, W / 2 + 0.55), sh = []; const slate = paint(std(), { scale: 10, spec: 0.1, soft: 0.08 }); const proto = [0, 1, 2, 3].map((i) => { const g = new THREE.BoxGeometry(0.44, 0.075, 0.62, 4, 1, 5), p = g.attributes.position, c = [], r = rand(900 + i); const cut = [r(), r(), r(), r(), r()].map((v) => v * 0.07); for (let j = 0; j < p.count; j++) { const x = p.getX(j), z = p.getZ(j); const k = Math.round((x / 0.44 + 0.5) * 4), end = z > 0.3 ? 1 : 0; p.setZ(j, z - end * (cut[k] + Math.pow(Math.abs(x / 0.22), 3) * 0.07)); p.setY(j, p.getY(j) + Math.sin(x * 8 + i) * 0.008 - end * 0.01); const t = end ? 1.42 : 0.82 + z * 0.35; c.push(t, t, t); } g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); g.computeVertexNormals(); return g; });
  const rows = 11, cols = 13, lists = [[], [], [], []]; for (const s of [-1, 1]) for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) { const u = (r + 0.4) / rows * sl, z = -D / 2 - 0.42 + (c + (r % 2 ? 0.5 : 0)) * 0.40 + (R() - 0.5) * 0.03, x = s * (Math.cos(an) * u), y = t + 2.86 - Math.sin(an) * u + 0.10; lists[(R() * 4) | 0].push([s, x, y, z, R(), R()]); }
  const M = new THREE.Matrix4(), q = new THREE.Quaternion(), E = new THREE.Euler(), col = new THREE.Color(); lists.forEach((L, i) => { const im = new THREE.InstancedMesh(proto[i], slate, L.length); L.forEach(([s, x, y, z, a, b], j) => { E.set(an + 0.10 + (a - 0.5) * 0.06, s * Math.PI / 2, (b - 0.5) * 0.09, 'YXZ'); q.setFromEuler(E); M.compose(new THREE.Vector3(x, y, z), q, new THREE.Vector3(1, 1.1, 1)); im.setMatrixAt(j, M); col.setHSL(0.035 + b * 0.03 + (a > 0.9 ? 0.16 : 0), 0.42, 0.17 + a * 0.10); im.setColorAt(j, col); }); im.castShadow = im.receiveShadow = true; H.add(im); });
  for (const s of [-1, 1]) for (const z of [D / 2 + 0.40]) { const o = add(H, timber(0.26, 0.16, sl + 0.25, sd++, BR), wood, s * Math.cos(an) * sl / 2, t + 2.80 - Math.sin(an) * sl / 2, z); o.rotation.z = s * (Math.PI / 2 - an); }
  const rg = add(H, timber(0.3, 0.3, D + 1.0, sd++, BR), wood, 0, t + 2.95, 0); rg.rotation.x = Math.PI / 2; 
  // chimney of the same stone
  for (let k = 0; k < 7; k++) for (let j = 0; j < 4; j++) { const a = (j + (k % 2) * 0.5) * Math.PI / 2, o = add(H, boulder(sd++, { n: 11, det: 10, wear: 0.1, moss: 0.2, base: [0.30, 0.275, 0.255] }), stone, -1.6 + Math.cos(a) * 0.27, t + 1.0 + k * 0.33, -0.8 + Math.sin(a) * 0.27); o.scale.set(0.36, 0.22, 0.36); o.rotation.y = a; }
  return H;
}

// ---- the wisp: a small living flame. No cartoon face: a bright heart, two quiet eyes and a body that pours upward.
export function wisp(color) {
  const g = new THREE.Group(), C = new THREE.Color(color), prof = []; for (let i = 0; i <= 40; i++) { const t = i / 40; prof.push(new THREE.Vector2(Math.max(0.001, Math.pow(Math.sin(Math.min(1, Math.pow(t, 0.62)) * Math.PI), 1.15) * 0.34 * (1 - t * 0.25)), t * 1.25 - 0.36)); }
  const u = { t: { value: 0 }, c: { value: C } }, body = (s, inner) => new THREE.Mesh(new THREE.LatheGeometry(prof, 40), new THREE.ShaderMaterial({ uniforms: { ...u, inner: { value: inner } }, transparent: true, depthWrite: false, side: THREE.FrontSide,
    vertexShader: `uniform float t, inner; varying vec3 vN, vV; varying float vH; void main(){ vec3 p = position; float h = clamp((p.y + 0.36) / 1.25, 0.0, 1.0); vH = h; float a = atan(p.z, p.x); p.xz *= 1.0 + 0.20 * h * sin(a * 3.0 + h * 9.0 - t * 5.0) ; p.x += h * h * 0.26 * sin(t * 2.3 - h * 4.2 + inner); p.z += h * h * 0.2 * cos(t * 1.9 - h * 3.6); p *= ${s.toFixed(2)}; vec4 m = modelViewMatrix * vec4(p, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-m.xyz); gl_Position = projectionMatrix * m; }`,
    fragmentShader: `uniform vec3 c; uniform float inner; varying vec3 vN, vV; varying float vH; void main(){ float f = clamp(dot(normalize(vN), vV), 0.0, 1.0); float step1 = smoothstep(0.42, 0.55, f), step2 = smoothstep(0.50, 1.0, f - vH * 0.9) * 0.75; vec3 col = mix(c * vec3(0.85, 0.42, 0.38) * 1.25, c * 1.35, step1); col = mix(col, mix(c, vec3(1.0, 0.93, 0.74), 0.8) * 1.55, step2); float a = mix(0.62, 0.97, step1) * smoothstep(1.02, 0.62, vH) * smoothstep(0.0, 0.18, f); gl_FragColor = vec4(col, a); #include <colorspace_fragment>\n }`.replace(' #include <colorspace_fragment>', '') }));
  g.add(body(1, 0)); const dark = new THREE.MeshBasicMaterial({ color: 0x3a1408 }), lite = new THREE.MeshBasicMaterial({ color: new THREE.Color(1.4, 1.2, 0.9) }); const eyes = new THREE.Group(); for (const s of [-1, 1]) { const e = new THREE.Mesh(new THREE.SphereGeometry(0.036, 16, 12), dark); e.scale.set(0.62, 1.5, 0.4); e.position.set(s * 0.088, -0.045, 0.325); e.rotation.z = s * -0.12; const l = new THREE.Mesh(new THREE.SphereGeometry(0.008, 8, 6), lite); l.position.set(s * 0.088 + 0.007, -0.018, 0.342); for (const m of [e, l]) { m.renderOrder = 5; eyes.add(m); } } dark.transparent = lite.transparent = true; g.add(eyes);
  g.add(glowSprite(C, 2.6, 0.5)); const R = rand(5); for (let i = 0; i < 9; i++) { const a = R() * 6.28, r = 0.2 + R() * 0.45, m = new THREE.Mesh(new THREE.OctahedronGeometry(0.012 + R() * 0.018), new THREE.MeshBasicMaterial({ color: C.clone().multiplyScalar(1.6) })); m.position.set(Math.cos(a) * r, 0.1 + R() * 1.1, Math.sin(a) * r); m.scale.y = 1.8; g.add(m); }
  const li = new THREE.PointLight(C, 7, 6, 1.8); g.add(li); g.userData.t = u.t; return g;
}

// the fire that floats in the head of his staff
export function flame(color, s = 1) {
  const g = new THREE.Group(), C = new THREE.Color(color), prof = []; for (let i = 0; i <= 30; i++) { const t = i / 30; prof.push(new THREE.Vector2(Math.max(0.0005, Math.pow(Math.sin(Math.min(1, Math.pow(t, 0.55)) * Math.PI), 1.1) * 0.036), t * 0.15 - 0.045)); }
  const m = (k, c, a, o) => { const x = new THREE.Mesh(new THREE.LatheGeometry(prof, 24), new THREE.ShaderMaterial({ transparent: true, depthWrite: false, uniforms: { c: { value: c } }, vertexShader: `varying vec3 vN, vV; varying float vH; void main(){ vec3 p = position * ${k.toFixed(2)}; float h = clamp((position.y + 0.045) / 0.15, 0.0, 1.0); vH = h; p.x += h * h * 0.022 * sin(h * 5.0 + 1.0); p.z += h * h * 0.012 * cos(h * 6.0); vec4 q = modelViewMatrix * vec4(p, 1.0); vN = normalize(normalMatrix * normal); vV = normalize(-q.xyz); gl_Position = projectionMatrix * q; }`, fragmentShader: `uniform vec3 c; varying vec3 vN, vV; varying float vH; void main(){ float f = clamp(dot(normalize(vN), vV), 0.0, 1.0); gl_FragColor = vec4(c, ${a.toFixed(2)} * smoothstep(0.05, 0.55, f) * smoothstep(1.0, 0.7, vH)); }` })); x.renderOrder = o; g.add(x); };
  m(1, C.clone().multiplyScalar(1.5), 0.9, 6); m(0.62, C.clone().lerp(new THREE.Color(1, 0.95, 0.7), 0.75).multiplyScalar(1.7), 0.95, 7); g.scale.setScalar(s); const l = new THREE.PointLight(C, 1.6, 3.5, 1.8); g.add(l); return g;
}

// the artist's head: its own painted sheet, lit softly so the painting does the work
async function headMaterials(url) {
  const L = new THREE.TextureLoader(), get = async (n) => { const t = await L.loadAsync(url + n); t.colorSpace = THREE.SRGBColorSpace; t.flipY = false; t.anisotropy = 8; return t; }, [f, h] = await Promise.all([get('face.png'), get('hairv.png')]); h.wrapS = h.wrapT = THREE.RepeatWrapping;
  const S = (o) => new THREE.MeshStandardMaterial({ roughness: 1, vertexColors: true, ...o }), soft = { scale: 22, tint: [1.0, 0.84, 0.86], rim: 0.12, spec: 0, soft: 0.40, brush: 0.02, stroke: 0.01, amb: 1.15, gain: 0.80 };
  return { face: paint(S({ map: f }), soft), faceA: paint(S({ map: f, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2 }), { ...soft, rim: 0 }), hairv: paint(S({ map: h, alphaTest: 0.35, side: THREE.DoubleSide, roughness: 0.6 }), { scale: 26, spec: 0.1, soft: 0.22, brush: 0.06, rim: 0.3, amb: 1.25, gain: 1.0 }) };
}

export async function stage(o) { // o: at [x, z], dir (which way the camera looks, radians)
  const G = window.__G, scene = G.scene, L = new GLTFLoader(), load = (u) => L.loadAsync(u), S = new THREE.Group(); S.userData.global = true; scene.add(S);
  const [h, k, m1, m2, T] = await Promise.all([load('/T/hero.glb'), load('/T/keeper.glb'), load('/assets/models/chars/Mage.glb'), load('/assets/models/chars/Mage.glb'), loadHeroTextures('/T/')]); T.eye_k = await new THREE.TextureLoader().loadAsync('/T/eye_k.png'); T.eye_k.colorSpace = THREE.SRGBColorSpace; T.eye_k.flipY = false; for (const k of ['brow', 'lash', 'eye']) T[k].generateMipmaps = true; const env = heroEnv(window.__renderer || o.renderer);
  // camera space on the ground: r to the right, f away from the camera
  const f = [Math.sin(o.dir), Math.cos(o.dir)], r = [-f[1], f[0]], at = (a, b, up = 0) => { const x = o.at[0] + r[0] * a + f[0] * b, z = o.at[1] + r[1] * a + f[1] * b; return new THREE.Vector3(x, groundAt(x, z) + up, z); }, face = (deg) => o.dir + Math.PI + deg * Math.PI / 180; // 0 faces the camera
  const man = (mage, glb, cols, p, yaw, t) => { const root = new THREE.Group(); root.position.copy(p); root.rotation.y = yaw; mage.scene.scale.setScalar(0.78); root.add(mage.scene); S.add(root); const mats = Object.assign(paintPeople(heroMaterials(cols.eyeTex ? { ...T, eye: T.eye_k } : T, env), cols), cols.head); mats.skin.map = null; mats.skin.normalMap = null; mats.eye.envMapIntensity = 0.12; mats.eye.roughness = 0.35; mats.eye.clearcoat = 0; mats.lash.color.set(0x24130c); if (cols.eyes) mats.eye.color.set(cols.eyes); mats.hair.color.set(cols.hair); mats.brow.color.set(cols.brow); if (cols.scalp) mats.scalp.color.set(cols.scalp); const pl = { root, model: mage.scene, vel: new THREE.Vector3(0.6 * r[0], 0, 0.6 * r[1]), pos: root.position, grounded: true, gliding: false, curName: 'Idle' }, mix = new THREE.AnimationMixer(mage.scene), look = new HeroLook(pl, glb, mats); mix.clipAction(mage.animations.find((a) => a.name === 'Idle')).play(); mix.setTime(t); look.obj.scale.multiply(new THREE.Vector3(0.90, 1.07, 0.94)); look.fresh = true; for (let i = 0; i < 90; i++) look.update(1 / 60, { scene: S, time: i / 60, state: {}, wisps: {} }); return { root, look, mats }; };
  const hero = man(m1, h, { head: await headMaterials('/T/'), tunic: 0x38557f, cloak: 0x253658, cowl: 0x2a3d63, trousers: 0x5d4836, linen: 0xe0cfa8, leather: 0xb06a38, leather_dark: 0x633a22, wood: 0xa07850, hair: 0xb8773f, brow: 0x5a3820, skin: 0xffffff }, at(...o.hero), face(o.heroYaw), 0.4);
  const keep = man(m2, k, { tunic: 0x9a8450, cloak: 0x3f6b3c, cowl: 0x4a7a44, trousers: 0x4a3c2c, linen: 0xd9c9a0, leather: 0x8a5a34, leather_dark: 0x55331e, wood: 0x86684a, eyeTex: 1, hair: new THREE.Color(1.5, 1.38, 1.2), brow: 0xc9bfae, skin: 0xffffff, scalp: 0x8d857a }, at(...o.keeper), face(o.keeperYaw), 1.1); keep.look.orb.visible = false; keep.mats.crystal.emissive.set(0xffb450); keep.mats.crystal.color.set(0xffc870); keep.mats.crystal.emissiveIntensity = 0.9;
  const lamp = new THREE.Vector3(0.191, 0.965, 0.058); keep.look.staff.localToWorld(lamp); const gl = glowSprite(0xffb050, 0.9, 0.38); gl.position.copy(lamp); const pt = new THREE.PointLight(0xffa040, 2.2, 4, 1.8); pt.position.copy(lamp); S.add(gl, pt);
  hero.look.col.set(0xffa050); hero.mats.crystal.emissive.set(0xff9a40); hero.mats.crystal.color.set(0xffc080); hero.look.orb.material.color.set(0xff9a40);
  const fire = flame(0xff9030); hero.look.staff.localToWorld(fire.position.copy(hero.look.top)); S.add(fire); hero.mats.trim.color.setRGB(2.6, 2.1, 1.25); hero.look.orb.material.opacity = 0.3; hero.look.orb.scale.setScalar(0.5);
  const w = wisp(0xff8a2e); w.position.copy(at(...o.wisp)); w.rotation.y = face(o.wispYaw || 0); w.scale.setScalar(o.wispS || 0.8); w.userData.t.value = 1.3; S.add(w);
  const rock = paint(std(), { scale: 5, spec: 0, soft: 0.08, brush: 0.14 }); for (const [a, b, s, sy, seed, up] of o.rocks) { const q = add(S, boulder(seed, { sy, moss: 0.85 }), rock); q.position.copy(at(a, b, up)); q.scale.setScalar(s); q.rotation.y = seed; }
  if (o.house) { const H = cottage(); H.position.copy(at(...o.house)); H.rotation.y = face(o.houseYaw); H.scale.setScalar(1.12); S.add(H); }
  // clear the old things from the frame
  G.player.root.visible = false; G.player.look.orb.visible = false; for (const x of Object.values(G.wisps || {})) x.obj && x.obj.scale.setScalar(0.0001); if (G.keeper) G.keeper.model.visible = false;
  const bx = new THREE.Box3(), sz = new THREE.Vector3(), ce = new THREE.Vector3(), gone = []; for (const x of scene.children) { if (x === S || x === G.player.root || x.isLight || !x.visible) continue; if (x.position.lengthSq() < 0.01) continue; const near = Math.hypot(x.position.x - o.at[0], x.position.z - o.at[1]); bx.setFromObject(x).getSize(sz); if ((near < 17 && Math.max(sz.x, sz.y, sz.z) < 9) || (x.isMesh && x.material.transparent && x.material.depthWrite === false && near < 90 && !x.userData.global)) { x.visible = false; x.scale.setScalar(1e-5); gone.push(x.name || x.type); } }
  for (const x of [...scene.children]) if (x.isInstancedMesh && x.visible) { const h = new THREE.Box3().setFromBufferAttribute(x.geometry.attributes.position); if (h.max.y < 1.2 && x.count > 20 && x.geometry.attributes.color) x.visible = false; }
  // finer trees of the same kind, and grass a man can walk through: thinner, shorter, thicker set
  for (const x of [...scene.children]) if (x.isInstancedMesh && x.geometry.attributes.color && x.count < 60 && x.visible) { const M = new THREE.Matrix4(); x.getMatrixAt(0, M); if (Math.hypot(M.elements[12] - o.at[0], M.elements[14] - o.at[1]) < 60 && x.geometry.boundingBox === null | 1) { const h = new THREE.Box3().setFromBufferAttribute(x.geometry.attributes.position).max.y; if (h > 0.4 && h < 1.2) x.visible = false; } }
  const bark = paint(std({ color: 0x6d5040 }), { scale: 30, spec: 0 }), leaf = paint(std({ color: 0xffffff, side: THREE.DoubleSide }), { scale: 6, spec: 0, soft: 0.16, brush: 0.12, amb: 1.2, rim: 0.2, leaf: 1 });
  for (const [a, b, h, seed, c] of o.trees) { const t = broadleaf(rand(seed), 9000), W = add(S, t.wood, bark), l = add(S, t.leaf, leaf.clone()); paint(l.material, { scale: 6, spec: 0, soft: 0.16, brush: 0.12, amb: 1.2, rim: 0.2 }); const old = l.material.onBeforeCompile; l.material.onBeforeCompile = (s) => { old(s); s.fragmentShader = s.fragmentShader.replace('#include <normal_fragment_begin>', 'float faceDirection = 1.0; vec3 normal = normalize(vNormal); vec3 nonPerturbedNormal = normal;'); }; l.material.customProgramCacheKey = () => 'paint-leaf'; l.material.color.set(c); for (const q of [W, l]) { q.position.copy(at(a, b)); q.scale.setScalar(h); } }
  for (const x of [...scene.children]) if (x.isMesh && x.geometry.attributes.aRoot && x.visible) { const m = x.material; m.uniforms.uW.value = 0.042; const src = m.vertexShader.replace('h = aAH.y;', 'h = aAH.y * 0.62;'); m.vertexShader = src; m.needsUpdate = true; for (const [i, dx, dz] of [[1, 0.17, 0.09], [2, -0.11, 0.18], [3, 0.06, -0.19], [4, -0.2, -0.07]]) { const m2 = m.clone(); for (const k in m.uniforms) m2.uniforms[k] = m.uniforms[k]; m2.vertexShader = src.replace('ang = aAH.x', `ang = aAH.x + ${i}.7`).replace('vec3 p = aRoot;', `vec3 p = aRoot + vec3(${dx}, 0.0, ${dz});`); const y = new THREE.Mesh(x.geometry, m2); y.frustumCulled = false; y.receiveShadow = true; S.add(y); } }
  const c = at(...o.cam); c.y = at(0, 0).y + o.cam[2]; const l = at(...o.look); l.y = at(0, 0).y + o.look[2]; G.camView = { pos: c, at: l }; const cam = window.__camera; if (cam && o.fov) { cam.fov = o.fov; cam.updateProjectionMatrix(); }
  return { S, at };
}
