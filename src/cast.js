// The cast: the hero and every friendly face, dressed from one wardrobe of sculpted parts (assets/cast/cast.bin, made by
// tools/hero/build/charm/sculpt.py). A look is a list of parts and a palette; a person's parts are merged into one skinned
// mesh on the stock rig, so all its animations play, plus a second small one for the eyes, which are drawn by a shader:
// they blink, glance about and are sharp at any distance.
import * as THREE from 'three';
import { clone as cloneSkinned } from 'three/addons/utils/SkeletonUtils.js';
import { patchLit } from './shaders.js';

let BOOK = null, FULL = null, LITE = null, RIG = null, ENV = null, BIND = null;
const tmp = new THREE.Vector3(), q1 = new THREE.Quaternion(), e1 = new THREE.Euler();

// A small sky for gold to reflect: warm sun, blue above, meadow below.
function skyEnv(renderer) {
  const s = new THREE.Scene(), g = new THREE.SphereGeometry(10, 32, 24), p = g.attributes.position, c = [], a = new THREE.Color();
  for (let i = 0; i < p.count; i++) { const y = p.getY(i) / 10; if (y > 0) a.setRGB(0.95, 0.88, 0.80).lerp(new THREE.Color(0.30, 0.50, 0.92), Math.pow(y, 0.55)); else a.setRGB(0.46, 0.42, 0.33).lerp(new THREE.Color(0.10, 0.11, 0.06), Math.pow(-y, 0.5)); c.push(a.r, a.g, a.b); }
  g.setAttribute('color', new THREE.Float32BufferAttribute(c, 3)); s.add(new THREE.Mesh(g, new THREE.MeshBasicMaterial({ vertexColors: true, side: THREE.BackSide })));
  const m = new THREE.Mesh(new THREE.SphereGeometry(1.1, 16, 12), new THREE.MeshBasicMaterial({ color: new THREE.Color(0xffe2b8).multiplyScalar(26) })); m.position.set(5, 6, 4); s.add(m);
  const pm = new THREE.PMREMGenerator(renderer), t = pm.fromScene(s, 0.02, 0.1, 50).texture; pm.dispose(); return t;
}
// Two wardrobes with the same parts: cast.bin in full, and cast-lite.bin with under a third of the triangles. Low wears lite;
// Medium dresses the hero in full and everyone else in lite; High is all full. Shadows are always cast by a lite body.
const book = async (name) => { const buf = await (await fetch(new URL('../assets/cast/' + name, import.meta.url))).arrayBuffer(), n = new DataView(buf).getUint32(0, true); return { ...JSON.parse(new TextDecoder().decode(new Uint8Array(buf, 4, n))), buf, at: 4 + n }; };
export async function loadCast(rigGltf, renderer, quality = 2) {
  const [lite, full] = await Promise.all([book('cast-lite.bin'), quality > 0 ? book('cast.bin') : null]); LITE = lite; FULL = full || lite; BOOK = quality > 1 ? FULL : LITE; RIG = { scene: cloneSkinned(rigGltf.scene), animations: rigGltf.animations }; ENV = quality > 0 ? skyEnv(renderer) : null; // Low has no reflections, only a warm edge on the gold
}

// ---------- materials ----------
// One material for cloth, skin, hair, leather and gold: the vertex colour's fourth channel says how metallic it is
// (0 to 1) or, above that, that it glows. Light wraps softly round and a thin rim of sky lifts the shape.
const bodyMats = new Map();
function bodyMaterial(lit) {
  if (bodyMats.has(lit)) return bodyMats.get(lit);
  const m = ENV ? new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.92, metalness: 1, envMap: ENV, envMapIntensity: 0.9 }) : new THREE.MeshLambertMaterial({ vertexColors: true }); patchLit(m); const prev = m.onBeforeCompile;
  m.onBeforeCompile = (s, r) => {
    prev.call(m, s, r); if (!lit) s.uniforms.uGlobal = { value: 1 }; // the hero is never grey; the program is the villagers' own
    s.uniforms.uGlow = m.userData.glow = m.userData.glow || { value: new THREE.Color(0x8fe0ff) };
    s.vertexShader = s.vertexShader.replace('#include <color_vertex>', '#include <color_vertex>\nvColor.rgb *= vColor.rgb;'); // stored as square roots, so dark blues keep their steps
    s.fragmentShader = s.fragmentShader.replace('#include <common>', '#include <common>\nuniform vec3 uGlow;\nfloat cGold, cGlow;')
      .replace('#include <color_fragment>', 'cGlow = step(0.9, vColor.a); cGold = cGlow > 0.5 ? 0.0 : min(1.0, vColor.a * 2.0); diffuseColor.rgb *= vColor.rgb;')
      .replace('#include <roughnessmap_fragment>', 'float roughnessFactor = mix(roughness, 0.40, cGold);').replace('#include <metalnessmap_fragment>', 'float metalnessFactor = cGold * 0.55;')
      .replace('#include <opaque_fragment>', /* glsl */`{
        float nv = saturate(dot(normal, normalize(vViewPosition))), up = 0.5 + 0.5 * inverseTransformDirection(normal, viewMatrix).y; vec3 alb = diffuseColor.rgb;
        float day = saturate(dot(reflectedLight.indirectDiffuse, vec3(0.8)) / max(0.04, dot(alb, vec3(0.8)))); // follows the sky's light, so nobody shines at night
        outgoingLight += alb * vec3(0.90, 0.84, 0.92) * 0.34 * (0.45 + 0.55 * up) * day; outgoingLight += (alb * 0.8 + 0.04) * vec3(0.8, 0.9, 1.1) * pow(max(0.0001, 1.0 - nv), 2.6) * up * 0.5 * day;
        ${ENV ? '' : 'outgoingLight += alb * cGold * (0.25 + 1.1 * pow(nv, 6.0)) * day;'}
        outgoingLight = mix(outgoingLight, uGlow * (0.75 + 0.9 * nv), cGlow); }
      #include <opaque_fragment>`);
  };
  m.customProgramCacheKey = () => 'cast'; bodyMats.set(lit, m); return m;
}
const EYE = /* glsl */`{
  vec2 uv = (vColor.rg - 0.5) * 2.0; float sd = vColor.b * 2.0 - 1.0; // sd: 1 his left eye, -1 his right
  float px = max(fwidth(uv.x), fwidth(uv.y)) * 1.2 + 0.006; vec2 p = uv - vec2(0.0, -0.03);
  float ball = length(p / vec2(0.66, 0.74)), top = 0.74 * sqrt(max(0.0, 1.0 - p.x * p.x / 0.4356));
  float lidY = mix(-0.30 - 0.18 * (1.0 - p.x * p.x), min(top, uLid.x + 0.10 * (1.0 - 2.2 * p.x * p.x) + uLid.z * p.x * sd), uOpen), lowY = max(-top, -uLid.y - 0.14 * (1.0 - 2.4 * p.x * p.x)  * -1.0 - 0.14);
  lowY = min(lowY, lidY); float inB = 1.0 - smoothstep(1.0 - px, 1.0 + px, ball);
  vec2 q = p - vec2(0.02, 0.05) - uGaze; float ir = length(q / vec2(0.46, 0.57));
  vec3 c = vec3(1.0, 0.975, 0.94) * mix(1.0, 0.70, smoothstep(lidY - 0.42, lidY + 0.02, p.y)); vec3 iris = mix(uIris * 0.72, uIris * 1.9 + 0.06, smoothstep(0.25, -0.5, q.y) * (1.0 - ir * 0.5));
  c = mix(c, uIris * 0.22, 1.0 - smoothstep(1.0 - px * 2.0, 1.0 + px * 2.0, ir)); c = mix(c, iris, 1.0 - smoothstep(0.86 - px * 2.0, 0.86 + px * 2.0, ir));
  c = mix(c, vec3(0.012, 0.006, 0.005), 1.0 - smoothstep(0.50 - px * 2.0, 0.50 + px * 2.0, ir));
  c = mix(c, vec3(1.0), 1.0 - smoothstep(1.0 - px * 6.0, 1.0 + px * 6.0, length((q - vec2(0.15, 0.25)) / vec2(0.155, 0.185)))); c = mix(c, vec3(1.0, 0.95, 0.85), 0.85 * (1.0 - smoothstep(1.0 - px * 9.0, 1.0 + px * 9.0, length((q - vec2(-0.13, -0.25)) / vec2(0.075, 0.09)))));
  float lid = smoothstep(lidY - px, lidY + px, p.y), low = 1.0 - smoothstep(lowY - px, lowY + px, p.y); c = mix(c, uSkin * 0.86, max(lid, low));
  float wd = (0.030 + 0.050 * pow(max(0.0001, 1.0 - p.x * p.x / 0.49), 0.7)), line = (1.0 - smoothstep(wd - px, wd + px, abs(p.y - lidY - 0.02))) * (1.0 - smoothstep(0.66, 0.70, abs(p.x)));
  float under = (1.0 - smoothstep(0.012, 0.012 + px * 1.5, abs(p.y - lowY))) * inB * 0.55; float a = inB; c = mix(c, uSkin * vec3(0.52, 0.32, 0.30), under);
  if (uLash > 0.5) { vec2 o = vec2(p.x * sd, p.y - lidY); for (int i = 0; i < 2; i++) { float k = float(i); vec2 a0 = vec2(0.50 + 0.10 * k, -0.02 - 0.10 * k), b0 = a0 + vec2(0.20, 0.17 - 0.07 * k); vec2 pa = o - a0, ba = b0 - a0; float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0); line = max(line, 1.0 - smoothstep(0.034 * (1.0 - h) - px * 0.5, 0.034 * (1.0 - h) + px, length(pa - ba * h))); } }
  c = mix(c, vec3(0.034, 0.012, 0.007), line); a = max(a, line); if (a < 0.02) discard; diffuseColor = vec4(c, a); }`;
function eyeMaterial(look, lit) {
  const m = new THREE.MeshLambertMaterial({ vertexColors: true, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2 }); patchLit(m); const prev = m.onBeforeCompile;
  const U = m.userData.u = { uOpen: { value: 1 }, uGaze: { value: new THREE.Vector2() }, uIris: { value: new THREE.Color(look.iris || 0x7a4e1e) }, uSkin: { value: new THREE.Color(look.pal.skin) }, uLash: { value: look.lash ? 1 : 0 }, uLid: { value: new THREE.Vector3(...(look.lid || [0.56, 0.52, 0])) } }; // lid: how high the upper, how low the lower, and its tilt
  m.onBeforeCompile = (s, r) => { prev.call(m, s, r); if (!lit) s.uniforms.uGlobal = { value: 1 }; Object.assign(s.uniforms, U); s.fragmentShader = s.fragmentShader.replace('#include <common>', '#include <common>\nuniform float uOpen, uLash; uniform vec2 uGaze; uniform vec3 uIris, uSkin, uLid;').replace('#include <color_fragment>', EYE).replace('#include <opaque_fragment>', 'outgoingLight = outgoingLight * 1.05 + diffuseColor.rgb * 0.10;\n#include <opaque_fragment>'); };
  m.customProgramCacheKey = () => 'casteye'; return m;
}

// ---------- dressing ----------
const MATK = { cloth: 0, skin: 0, hair: 0, leather: 0.06, metal: 0.5, glow: 1 };
const BASE = { t: 0xd9a441, l: 0x6b3f22, l2: 0x9c6233, l3: 0xc0a070, b: 0x8a5530, b2: 0xb07a46, sole: 0x3f2616, p: 0x6a4a33, s: 0xecdcb8, g: 0x8f5a30, book: 0x8c2f2a, pages: 0xf0e2bf, skin: 0xf2bd94, hair: 0x74401d, lip: 0xb8604e, mouth: 0x4a1a18, d: 0x8a7250, d2: 0x7a5a48, h: 0xd8b878, h2: 0x8a4a3a, t2: 0xe8dcc0, lens: 0x9ad8e8, glow: 0xffffff, a: 0x2c62a6, c: 0x14386a };
function merge(names, pal, gold, BOOK) {
  const P = names.map((n) => { const p = BOOK.parts[n]; if (!p) throw new Error('no cast part ' + n); return p; }); let nv = 0, nt = 0; for (const p of P) { nv += p[0]; nt += p[1]; }
  const pos = new Float32Array(nv * 3), nor = new Int8Array(nv * 4), col = new Uint8Array(nv * 4), jo = new Uint8Array(nv * 4), we = new Uint8Array(nv * 4), idx = new (nv > 65535 ? Uint32Array : Uint16Array)(nt * 3), c = new THREE.Color(); let v = 0, t = 0;
  for (const [n, k, oP, oN, oC, oJ, oW, oT, slot, mat] of P) {
    const at = BOOK.at, ps = new Int16Array(BOOK.buf.slice(at + oP, at + oP + n * 6)), ns = new Int8Array(BOOK.buf, at + oN, n * 3), cs = new Uint8Array(BOOK.buf, at + oC, n * 3), ts = new Uint16Array(BOOK.buf.slice(at + oT, at + oT + k * 6)), eye = mat === 'eye', plain = slot === 't' && !gold;
    c.set(pal[slot] ?? BASE[slot]); const f = [c.r, c.g, c.b].map((x) => Math.sqrt(x * 2)), mk = Math.round((plain ? 0 : MATK[mat] || 0) * 255);
    for (let i = 0; i < n; i++) { for (let j = 0; j < 3; j++) { pos[(v + i) * 3 + j] = ps[i * 3 + j] / 10000; nor[(v + i) * 4 + j] = ns[i * 3 + j]; col[(v + i) * 4 + j] = eye ? cs[i * 3 + j] : Math.min(255, cs[i * 3 + j] * f[j]); } col[(v + i) * 4 + 3] = eye ? 255 : mk; }
    jo.set(new Uint8Array(BOOK.buf, at + oJ, n * 4), v * 4); we.set(new Uint8Array(BOOK.buf, at + oW, n * 4), v * 4); for (let i = 0; i < k * 3; i++) idx[t + i] = ts[i] + v; v += n; t += k * 3;
  }
  const g = new THREE.BufferGeometry(), A = THREE.BufferAttribute; g.setAttribute('position', new A(pos, 3)); g.setAttribute('normal', new A(nor, 4, true)); g.setAttribute('color', new A(col, 4, true)); g.setAttribute('skinIndex', new A(jo, 4)); g.setAttribute('skinWeight', new A(we, 4, true)); g.setIndex(new A(idx, 1));
  for (const k in g.attributes) g.attributes[k].onUpload(function () { this.array = null; }); g.index.onUpload(function () { this.array = null; }); // the graphics card has it now: give the memory back
  g.boundingSphere = new THREE.Sphere(new THREE.Vector3(0, 1.1, 0), 1.9); g.boundingBox = new THREE.Box3(new THREE.Vector3(-1.1, 0, -1), new THREE.Vector3(1.1, 2.6, 1)); g.userData.tris = nt; return g;
}

// A person: `scene` is a rig ready for an AnimationMixer; `wear(look)` changes their clothes.
export class Person {
  constructor(look, { lit = true, rig = null } = {}) {
    this.lit = lit; this.scene = rig || cloneSkinned(RIG.scene); this.b = {}; const kill = []; let src = null;
    this.scene.traverse((o) => { if (o.isBone) this.b[o.name] = o; if (o.isSkinnedMesh && !src) src = o; if (o.isMesh) kill.push(o); });
    if (!BIND) BIND = src.skeleton.boneInverses.map((m) => m.clone());
    const bones = src.skeleton.bones.slice(), inv = BIND.map((m) => m.clone()), par = src.parent, add = (name, p, x, y, z) => { const b = new THREE.Bone(); b.name = name; const w = new THREE.Vector3(x, y, z), pi = p.userData.inv; b.position.copy(w).applyMatrix4(pi); const pq = new THREE.Quaternion().setFromRotationMatrix(pi); b.quaternion.copy(pq); b.userData.rest = pq.clone(); b.userData.inv = new THREE.Matrix4().makeTranslation(-x, -y, -z); p.add(b); bones.push(b); inv.push(b.userData.inv); this.b[name] = b; return b; };
    bones.forEach((b, i) => { b.userData.inv = inv[i]; }); add('cape', this.b.chest, 0, 1.06, -0.24); add('cape2', this.b.cape, 0, 0.62, -0.42); add('tip', this.b.head, 0.02, 2.02, -0.34);
    for (const o of kill) o.parent.remove(o); // the stock body goes; its bones stay
    this.skel = new THREE.Skeleton(bones, inv); this.par = par; this.t = Math.random() * 9; this.blinkT = 1 + Math.random() * 3; this.gz = new THREE.Vector2(); this.gzT = 0; this.sw = { a: 0, v: 0, s: 0, sv: 0 }; this.joy = 0; this.wear(look);
  }
  wear(look) {
    if (this.look === look) return; this.look = look; for (const m of [this.body, this.eyes, this.shade]) if (m) { this.par.remove(m); m.geometry.dispose(); } this.eyes?.material.dispose();
    const own = this.lit ? BOOK : FULL, eye = look.parts.filter((n) => BOOK.parts[n]?.[9] === 'eye'), rest = look.parts.filter((n) => !eye.includes(n)), mk = (g, m) => { const o = new THREE.SkinnedMesh(g, m); o.bind(this.skel, new THREE.Matrix4()); o.boundingSphere = g.boundingSphere; o.boundingBox = g.boundingBox; /* known already: working it out needs the shape, which is gone from memory once drawn, and that stopped the game when a new place was entered */ o.frustumCulled = false; o.receiveShadow = true; this.par.add(o); if (this.layer) o.layers.set(this.layer); return o; };
    this.body = mk(merge(rest, look.pal, look.gold !== false, own), bodyMaterial(this.lit)); this.eyes = mk(merge(eye, look.pal, true, own), eyeMaterial(look, this.lit)); this.eyes.renderOrder = 1; this.body.name = 'cast_body'; this.eyes.name = 'cast_eyes';
    if (own === LITE) { this.shade = null; this.body.castShadow = true; return; } // else a lite body that only the shadow map ever draws
    const g = merge(rest, look.pal, false, LITE), sh = this.shade = mk(g, bodyMaterial(this.lit)); sh.name = 'cast_shade'; sh.castShadow = true; sh.receiveShadow = false; g.setDrawRange(0, 0);
    sh.onBeforeShadow = () => { g.drawRange.count = Infinity; }; sh.onAfterShadow = () => { g.drawRange.count = 0; };
  }
  // Call after the mixer. fwd and up: how fast they move, for the cloak and the tip of the hood.
  update(dt, fwd = 0, up = 0) {
    this.t += dt; const U = this.eyes.material.userData.u, t = this.t; this.blinkT -= dt; if (this.blinkT < -0.15) this.blinkT = Math.random() < 0.15 ? 0.12 : 2 + Math.random() * 3.5;
    const b = this.blinkT < 0 ? Math.abs(this.blinkT + 0.075) / 0.075 : 1; U.uOpen.value = b; U.uLid.value.y = (this.look.lid || [0.56, 0.52, 0])[1] - this.joy * 0.2; // joy: the lower lids come up in a grin
    if ((this.gzT -= dt) < 0) { this.gzT = 0.8 + Math.random() * 2.6; if (Math.random() < 0.55) this.gz.set(0, 0); else this.gz.set((Math.random() - 0.5) * 0.24, (Math.random() - 0.5) * 0.10); } U.uGaze.value.lerp(this.gz, Math.min(1, dt * 16));
    const S = this.sw, h = Math.min(dt, 1 / 30), want = Math.min(1.05, Math.max(0, fwd) * 0.062 + Math.max(0, -up) * 0.05) - Math.min(0.12, Math.max(0, up) * 0.012); // a spring for the cloak: it lifts as he runs or falls, and swings back
    S.v += ((want - S.a) * 60 - S.v * 9) * h; S.a += S.v * h; S.sv += ((-Math.min(0.5, fwd * 0.03) - up * 0.018 - S.s) * 130 - S.sv * 8) * h; S.s = Math.max(-0.8, Math.min(0.6, S.s + S.sv * h));
    const fl = Math.min(1, fwd / 8), set = (o, x, y, z) => o && o.quaternion.copy(o.userData.rest).multiply(q1.setFromEuler(e1.set(x, y, z)));
    set(this.b.cape, S.a * 0.72 + Math.sin(t * 1.3) * 0.018, 0, Math.sin(t * 7) * 0.035 * fl); set(this.b.cape2, S.a * 0.45 + Math.sin(t * 1.3 - 0.8) * 0.03 + Math.sin(t * 9) * 0.07 * fl, 0, Math.sin(t * 7 - 1) * 0.05 * fl); set(this.b.tip, S.s + Math.sin(t * 1.7) * 0.02, 0, Math.sin(t * 1.1) * 0.03);
  }
  setGlow(c) { this.body.material.userData.glow?.value.copy(c); }
}
export const animations = () => RIG.animations;
export const goldEnv = () => ENV;
export const hasPart = (n) => !!BOOK.parts[n];

// ---------- the people ----------
const face = (k, ...o) => [`face_${k}`, `eyes_${k}`, ...o], bodyOf = (k, ...o) => [`robe_${k}`, `belt_${k}`, `buckle_${k}`, 'sleeve', 'shirt', 'glove', 'boot', 'sole', 'cuff', ...(k === 'gown' ? [] : ['legs']), ...o.map((n) => (BOOK_K.has(n) ? `${n}_${k}` : n))], BOOK_K = new Set(['hem', 'placket', 'apron', 'pocket', 'vest', 'strap']);
const SK = [0xf6c8a2, 0xf2bd94, 0xd9996a, 0xb87446, 0x8a5230, 0x6a3c24]; // skins, pale to deep
const P = (k, f, parts, pal, o = {}) => ({ parts: [...bodyOf(k, ...(o.body || [])), ...face(f), ...(parts.includes('hood') ? [] : ['ears']), ...(parts.some((n) => /beard|walrus|moustache/.test(n)) ? (parts.includes('beard') ? ['lip', 'mouth'] : [`smile_${f}`]) : [`smile_${f}`]), ...(parts.includes('brow') ? [] : f === 'f' ? ['browthin'] : ['brow']), ...parts], pal: { g: pal.skin, ...pal }, gold: false, ...o });
const NAVY = 0x14386a;
export function looks(id) { return (LOOKS[id] || LOOKS[id.replace('v-', '')] || LOOKS.pip)(); }
const LOOKS = {
  sable: () => ({ parts: ['robe', 'hem', 'placket', 'belt', 'buckle', 'pouch', 'flap', 'stud', 'boot', 'sole', 'sleeve', 'sleeveband', 'shirt', 'glove', 'glovecuff', 'mantle', 'mantleband', 'cloak', 'cloakband', 'face', 'brow', 'moustache', 'beard', 'lip', 'mouth', 'hood', 'hoodrim', 'eyes'].map((n) => 's.' + n), pal: { a: 0xb48a4c, c: 0x2f6b46, g: 0x6f4a30, skin: 0xeab18a, hair: 0xe6e0d2 }, iris: 0x7a5a2a, lid: [0.40, 0.30, -0.10], scale: 0.93, staff: 0x6d4a30 }),
  keeper: () => P('gown', 'o', ['beard', 'moustache', 'hair_ring', 'mantle', 'mantleband', 'cloak', 'cloakband'], { a: 0xd8cfc0, c: 0xece4d4, t: 0xc8b48a, d: 0xb8ac98, skin: SK[1], hair: 0xf4f0ea }, { iris: 0x8a7ab0, lid: [0.40, 0.34, -0.14], scale: 0.86, body: ['hem'] }),
  orrin: () => P('mid', 'l', ['moustache', 'beard', 'fringe', 'hood', 'hoodrim', 'mantle', 'mantleband', 'cloak', 'cloakband', 'pack', 'packflap', 'roll'], { a: 0x8a5a3a, c: 0xa8552a, t: 0xe0b050, d: 0x5a7a8a, skin: SK[2], hair: 0x5a5048, g: 0x5a3a24 }, { gold: true, iris: 0x3a6a5a, lid: [0.46, 0.44, -0.06], scale: 0.90 }),
  pip: () => P('slim', 'm', ['hair_short', 'goggles', 'lens', 'strapg', 'pouch', 'flap'], { a: 0xe0a040, d: 0x7a4a2a, d2: 0x9a6238, skin: SK[1], hair: 0xc87a34, g: 0x7a4a2a, p: 0x4a5a7a }, { gold: true, iris: 0x3a7a4a, scale: 0.76, body: ['apron', 'pocket'] }),
  // Lantern Rest
  'v-bram': () => P('big', 'm', ['walrus', 'hair_short_u', 'hat_straw', 'hatband'], { a: 0x7aa04a, d: 0x8a6a42, d2: 0x6a4e30, h: 0xe2c078, h2: 0x4a7a3a, skin: SK[2], hair: 0x9a5a2a, p: 0x5a4a34 }, { iris: 0x4a6a2a, lid: [0.46, 0.42, 0], scale: 0.86, body: ['apron', 'pocket'] }),
  'v-wren': () => P('slim', 'f', ['hair_pony', 'bag', 'bagflap', 'scarf', 'scarftail'], { a: 0x3f86c8, d: 0xe8a03a, c: 0x24548a, t: 0xf0d8a0, l2: 0xa86a38, skin: SK[3], hair: 0x3a2018, p: 0x3a4a6a }, { iris: 0x5a3a18, lash: 1, scale: 0.80, body: ['vest', 'strap'] }),
  'v-nell': () => P('gown', 'f', ['hair_bun', 'kerchief', 'mantle', 'mantleband', 'scarf'], { a: 0xb8483a, c: 0xf0e4c8, d: 0xe8b84a, d2: 0xf0e4c8, h: 0x3f6a8a, t: 0x3f6a8a, skin: SK[3], hair: 0xe4e0da }, { iris: 0x4a3420, lash: 1, lid: [0.42, 0.40, -0.10], scale: 0.74, body: ['apron', 'pocket'] }),
  'v-moss': () => P('gown', 'o', ['hair_ring', 'beard', 'moustache', 'specs', 'mantle', 'mantleband', 'book'].filter((n) => n !== 'book'), { a: 0x7a62b0, c: 0x54408a, t: 0xc8b8e8, skin: SK[0], hair: 0xd0ccc8 }, { gold: true, iris: 0x4a5a7a, lid: [0.44, 0.40, -0.08], scale: 0.84, body: ['hem', 'placket'] }),
  // on the road
  'v-lark': () => P('gown', 'f', ['hair_bob', 'cloak', 'cloakband', 'mantle', 'mantleband', 'scarf'], { a: 0x6e7480, c: 0x565c6a, t: 0x8a8f9c, d: 0xb8bcc8, d2: 0x9aa0b0, skin: SK[1], hair: 0x4a3a34 }, { iris: 0x5a7a8a, lash: 1, lid: [0.46, 0.42, 0.02], scale: 0.92, body: ['hem'], staff: 0x4a4650 }),
  // Highwick
  'v-ferro': () => LOOKS.ferro(), 'v-orrin': () => LOOKS.orrin(), 'v-nan': () => P('gown', 'f', ['hair_bun', 'mantle', 'mantleband', 'scarf'], { a: 0x7a5a6a, c: 0x4a6a7a, d: 0xe8e0d0, t: 0xc8a878, d2: 0xb8a48a, skin: SK[3], hair: 0xe8e8ea }, { iris: 0x5a4a3a, lash: 1, lid: [0.5, 0.46, 0.04], scale: 0.8, body: ['apron', 'pocket'] }),
  'v-agnes': () => P('gown', 'f', ['hair_bun', 'mantle', 'mantleband', 'scarf'], { a: 0x5a6a4a, c: 0xc8563a, d: 0xe8d8b8, t: 0xe0b050, d2: 0xc8b48a, skin: SK[1], hair: 0xc8ccd0 }, { iris: 0x4a6a7a, lash: 1, lid: [0.48, 0.42, 0.06], scale: 0.86, body: ['apron', 'pocket'] }),
  'v-tully': () => P('big', 'm', ['moustache', 'hair_short_u', 'kerchief'], { a: 0xf0e8d8, h: 0xd8583a, d: 0xd8583a, d2: 0xb8482a, skin: SK[4], hair: 0x2c1e1a, p: 0x6a5a4a }, { iris: 0x4a3018, lid: [0.42, 0.40, -0.04], scale: 0.90, body: ['apron', 'pocket'] }),
  'v-fitch': () => P('slim', 'm', ['hair_curly', 'scarf', 'scarftail'], { a: 0xd8862a, d: 0x3f72a8, c: 0x7a5434, skin: SK[2], hair: 0xb8602a, p: 0x5a6a4a }, { iris: 0x4a7a3a, scale: 0.58, body: ['strap'] }),
  'v-gus': () => P('big', 'l', ['hat_straw', 'hatband', 'goatee', 'hair_short_u'], { a: 0x8a9ab0, d: 0x7a5a3a, d2: 0x5a4430, h: 0xe0c070, h2: 0xc8563a, skin: SK[3], hair: 0x5a4a3a, p: 0x4a5a6a }, { iris: 0x5a4a2a, lid: [0.40, 0.36, -0.12], scale: 0.88, body: ['strap'] }),
  'v-dot': () => P('gown', 'f', ['hair_ring', 'specs', 'mantle', 'scarf'], { a: 0x9a5a7a, c: 0xe8c8b0, d: 0x6a8a8a, d2: 0xf0e0c8, skin: SK[0], hair: 0xf0ece8 }, { iris: 0x5a7a6a, lash: 1, lid: [0.42, 0.38, -0.12], scale: 0.74, body: ['apron'] }),
  // the Lantern Sea
  'v-hesper': () => P('mid', 'f', ['hair_bun', 'scarf', 'cloak'], { a: 0x3f5a7a, c: 0x2f4460, d: 0xf0c050, d2: 0xc8a040, skin: SK[4], hair: 0x9a9298 }, { iris: 0x4a6a6a, lash: 1, lid: [0.46, 0.42, 0.04], scale: 0.9, body: ['pocket'] }),
  'v-cobb': () => P('big', 'l', ['beard', 'moustache', 'kerchief', 'hair_short_u'], { a: 0xd8c8a0, h: 0x2f7a80, d: 0x7a5434, d2: 0x5a4030, skin: SK[2], hair: 0xc8642a, p: 0x4a4a5a }, { iris: 0x4a7a5a, lid: [0.42, 0.38, -0.08], scale: 0.92, body: ['apron', 'pocket'] }),
  'v-linnet': () => P('slim', 'f', ['hair_curly', 'kerchief', 'scarf'], { a: 0xe0b03a, h: 0xc85a3a, d: 0x5a8aa8, c: 0xf0e8d8, skin: SK[4], hair: 0x2a1c18, p: 0x4a6a7a }, { iris: 0x5a3a20, lash: 1, scale: 0.6, body: ['strap'] }),
  // the Long Downs
  'v-marl': () => P('gown', 'o', ['hair_ring', 'beard', 'moustache', 'mantle', 'mantleband', 'scarf'], { a: 0x8a7a4a, c: 0x5a6a3a, d: 0xd8c890, t: 0xe8d8a0, skin: SK[2], hair: 0xe8e4dc }, { iris: 0x6a7a4a, lid: [0.5, 0.46, 0.02], scale: 0.84, body: ['hem'] }),
  'v-perrin': () => P('slim', 'm', ['hair_short_u', 'scarf', 'scarftail'], { a: 0x5a9ad0, d: 0xe8583a, c: 0x7a5434, skin: SK[3], hair: 0x3a241c, p: 0x8a6a4a }, { iris: 0x5a3a20, scale: 0.6, body: ['strap'] }),
  'v-sedge': () => P('mid', 'f', ['hat_straw', 'hatband', 'hair_bun', 'scarf'], { a: 0x5a7a4a, c: 0xc8a858, d: 0xb85a7a, h: 0xd8c078, h2: 0x5a7a4a, skin: SK[4], hair: 0x5a3a2a }, { iris: 0x4a7a4a, lash: 1, lid: [0.42, 0.38, -0.08], scale: 0.88, body: ['apron', 'pocket'] }),
  // Hollin End
  'v-tibbs': () => P('mid', 'm', ['moustache', 'specs', 'hair_short_u', 'scarf'], { a: 0x3a4a8a, d: 0xc8a040, d2: 0x8a6a2a, c: 0x2a3460, skin: SK[1], hair: 0x8a8088, p: 0x3a3a4a }, { gold: true, iris: 0x4a5a6a, lid: [0.42, 0.38, -0.1], scale: 0.86, body: ['strap', 'pocket'] }),
  'v-nettie': () => P('gown', 'f', ['hair_ring', 'kerchief', 'mantle', 'mantleband'], { a: 0x6a4a7a, c: 0xd8b8c8, h: 0xe8c860, d: 0x8a5a9a, t: 0xe8c860, skin: SK[4], hair: 0xd8d4d8 }, { iris: 0x4a3a2a, lash: 1, lid: [0.46, 0.4, -0.04], scale: 0.76, body: ['apron'] }),
  'v-juniper': () => P('slim', 'f', ['hair_curly', 'scarf', 'scarftail', 'cloak'], { a: 0x5a7a5a, c: 0xc8563a, d: 0xe0b050, d2: 0xb88a3a, skin: SK[1], hair: 0xa8482a, p: 0x6a5a4a }, { iris: 0x4a6a7a, lash: 1, lid: [0.44, 0.4, 0.02], scale: 0.8, body: ['strap'] }),
  // one by the landing of each world
  ferro: () => P('mid', 'f', ['hair_bun', 'goggles', 'lens', 'strapg'], { a: 0xc85a34, d: 0x6a4030, d2: 0x54301f, lens: 0xf0b060, skin: SK[3], hair: 0x2a1c1c, g: 0x5a3a28 }, { gold: true, iris: 0x7a4818, lash: 1, scale: 0.84, body: ['apron', 'pocket'] }),
  brannoch: () => P('big', 'o', ['beard', 'moustache', 'hat_fur', 'furband', 'scarf', 'cloak'], { a: 0x5a7a98, c: 0x6a5240, d: 0xa84a3a, h: 0x7a5a44, h2: 0xd8c8b0, skin: SK[0], hair: 0x8a4a28, g: 0x7a5a40 }, { iris: 0x3a6a8a, lid: [0.46, 0.44, 0.04], scale: 0.92 }),
  pell: () => P('slim', 'l', ['hair_ring', 'moustache', 'specs', 'pouch', 'flap'], { a: 0xb08a3a, c: 0x5a6a4a, d: 0x7a3a34, skin: SK[1], hair: 0xc8bcae, p: 0x5a4a3a }, { gold: true, iris: 0x5a6a3a, lid: [0.50, 0.44, -0.06], scale: 0.80, body: ['vest'] }),
  marrow: () => P('mid', 'o', ['hair_short_u', 'goatee', 'kerchief', 'scarf', 'bag', 'bagflap'], { a: 0x3f9090, h: 0xd86a4a, d: 0xf0e0c0, skin: SK[3], hair: 0xc8c0b4, l2: 0x8a6a48 }, { iris: 0x4a7a7a, lid: [0.44, 0.40, -0.04], scale: 0.86, body: ['strap'] }),
  tamsin: () => P('gown', 'f', ['hair_braids_u', 'braidties', 'hat_straw', 'hatband'], { a: 0x5aa04a, d: 0xf0e4c4, d2: 0xe08aa0, h: 0xe8c880, h2: 0xe08aa0, t2: 0xe08aa0, skin: SK[0], hair: 0xc8602a, g: 0xf0e4c4 }, { iris: 0x3a7a3a, lash: 1, scale: 0.80, body: ['apron', 'pocket'] }),
  luma: () => P('gown', 'f', ['hair_bob', 'mantle', 'mantleband', 'cloak', 'cloakband', 'collar_'].filter((n) => n !== 'collar_'), { a: 0x7a84cc, c: 0x3a4488, t: 0xf0e8c0, skin: SK[0], hair: 0xd0d4ea }, { gold: true, iris: 0x5a6ac0, lash: 1, scale: 0.82, body: ['hem'] }),
  sef: () => P('gown', 'l', ['moustache', 'goatee', 'turban', 'mantle', 'mantleband'], { a: 0xe6d2a4, c: 0xb8653a, h: 0xf0e2c0, t: 0x3a8a8a, skin: SK[4], hair: 0x2a1c16, g: SK[4] }, { iris: 0x4a2c12, lid: [0.48, 0.46, 0.02], scale: 0.88, body: ['hem'] }),
  corra: () => P('gown', 'f', ['hair_bob', 'hood', 'hoodrim', 'mantle', 'cloak'], { a: 0x8aa4bc, c: 0xe8b83a, t: 0xc8922a, skin: SK[2], hair: 0x4a3430, g: 0xe8b83a }, { iris: 0x4a6a8a, lash: 1, scale: 0.82 }),
  quill: () => P('mid', 'o', ['hair_ring', 'specs', 'walrus', 'ruff'], { a: 0x8a6a3a, c: 0x4a3a5a, d: 0xf4ecd8, skin: SK[1], hair: 0xa89a8c, t: 0xd9a441 }, { gold: true, iris: 0x5a4a2a, lid: [0.42, 0.42, 0], scale: 0.82, body: ['vest', 'placket'] }),
  wenna: () => P('gown', 'f', ['hair_bun', 'mantle', 'mantleband'], { a: 0x8a74b8, c: 0xe8dcec, d: 0xf0e8f0, d2: 0xb8a4d0, t: 0x9ac8a0, skin: SK[4], hair: 0x5a4a44 }, { iris: 0x4a3420, lash: 1, scale: 0.82, body: ['apron'] }),
  wendel: () => P('gown', 'o', ['hair_ring', 'beard', 'moustache', 'hat_straw', 'hatband', 'mantle'], { a: 0x9a8864, c: 0xf0e8d8, h: 0xc8a868, h2: 0x6a4a34, skin: SK[1], hair: 0xf0ece4 }, { iris: 0x5a7a8a, lid: [0.40, 0.36, -0.10], scale: 0.86 }),
  ivo: () => P('big', 'm', ['hat_fur', 'furband', 'moustache', 'scarf', 'scarftail'], { a: 0x3f72c8, d: 0xe8ecf4, h: 0x3a4a7a, h2: 0xf0ece4, skin: SK[0], hair: 0xd8a858, g: 0x6a4a34 }, { iris: 0x3a7ab0, lid: [0.54, 0.46, 0], scale: 0.90, body: ['vest'] }),
  marlo: () => P('mid', 'l', ['hair_short_u', 'moustache', 'goatee', 'hat_top', 'topband', 'feather', 'ruff', 'cloak', 'cloakband'], { a: 0xc83a44, c: 0x4a2050, d: 0xf6ecd8, h: 0x3a1c40, h2: 0xc83a44, t2: 0xf0c040, skin: SK[2], hair: 0x241618 }, { gold: true, iris: 0x6a3a1a, lid: [0.50, 0.50, 0.10], scale: 0.88, body: ['vest', 'hem'] }),
  posy: () => P('slim', 'f', ['hair_braids_u', 'braidties', 'hat_cap', 'capband', 'badge', 'bag', 'bagflap'], { a: 0xd8604a, h: 0x3a5a8a, h2: 0x243c60, t2: 0xf0d060, l2: 0xb87a40, skin: SK[1], hair: 0xe0a848, p: 0x3a5a8a }, { gold: true, iris: 0x3a7ab0, lash: 1, scale: 0.74, body: ['strap'] }),
  pim: () => P('slim', 'm', ['hair_curly', 'pouch', 'flap'], { a: 0x5a9a54, d: 0x8a5a34, d2: 0x6a4428, skin: SK[4], hair: 0x2c1c18, p: 0x6a5a44, c: 0xb87a3a }, { iris: 0x5a3414, scale: 0.78, body: ['vest', 'strap'] }),
  ottilie: () => P('gown', 'f', ['hair_up_u', 'kerchief', 'scarf'], { a: 0xb86a54, h: 0xf0dcc0, d: 0xe8d8c0, d2: 0xc89a78, skin: SK[1], hair: 0xa8a09c }, { iris: 0x5a4a3a, lash: 1, lid: [0.46, 0.38, -0.08], scale: 0.84, body: ['apron', 'pocket'] }),
  hobb: () => P('big', 'm', ['beard', 'moustache', 'hair_short', 'strapg', 'goggles', 'lens'], { a: 0x5a6a8a, d: 0x5a3a26, d2: 0x44281a, lens: 0x4a5a6a, skin: SK[3], hair: 0x2c2422, g: 0x4a3020 }, { gold: true, iris: 0x4a3018, lid: [0.48, 0.46, 0.06], scale: 0.94, body: ['apron', 'pocket'] }),
  bram: () => P('mid', 'm', ['hat_cap', 'capband', 'badge', 'moustache', 'hair_short_u'], { a: 0x4a5a6a, c: 0x7a2f34, h: 0x7a2f34, h2: 0x2c2430, skin: SK[4], hair: 0x3a2a24, t: 0xe0b050 }, { gold: true, iris: 0x4a2c14, scale: 0.84, body: ['vest', 'placket'] }),
  brook: () => P('slim', 'f', ['hair_curly', 'mantle', 'bag', 'bagflap'], { a: 0x6a9464, c: 0xd8c8a4, skin: SK[5], hair: 0x2a1c1a, p: 0x7a6248, l2: 0x9a6a40 }, { iris: 0x4a2c14, lash: 1, scale: 0.80, body: ['strap'] }),
  hollis: () => P('mid', 'm', ['hat_straw', 'hatband', 'veil', 'goatee', 'hair_short_u'], { a: 0xf0dca0, d: 0xf6eed8, h: 0xe0b85a, h2: 0x3a2c24, skin: SK[1], hair: 0x8a5a30, g: 0xf0e4c4 }, { iris: 0x7a5a1a, lid: [0.44, 0.44, 0], scale: 0.84 }),
  aldo: () => P('mid', 'o', ['hair_ring', 'walrus', 'scarf', 'scarftail', 'hat_cap'], { a: 0x8a5a38, c: 0x5a7a44, d: 0xc8443a, h: 0x6a7a4a, skin: SK[1], hair: 0xf0ece2 }, { iris: 0x5a6a3a, lid: [0.38, 0.36, -0.12], scale: 0.80, body: ['vest'] }),
  tobin: () => P('big', 'l', ['hair_ring', 'walrus'], { a: 0xd8c090, c: 0x7a5a3a, skin: SK[2], hair: 0xb87a3c, p: 0x5a6a4a }, { iris: 0x4a5a2a, lid: [0.48, 0.40, -0.04], scale: 0.86, body: ['vest', 'strap'] }),
  coral: () => P('gown', 'f', ['hair_pony_u', 'kerchief', 'scarf'], { a: 0x2f9aa8, h: 0xf08a6a, d: 0xf6d8c0, skin: SK[3], hair: 0x5a2c24, t: 0xf6d8c0 }, { iris: 0x2a7a7a, lash: 1, scale: 0.80, body: ['hem', 'placket'] }),
  fennel: () => P('gown', 'f', ['hair_bob', 'hat_cap2', 'spots', 'mantle'], { a: 0x8a5aa0, c: 0xe8d8c0, h: 0xd84a44, h2: 0xfaf0e0, d: 0xe8d8c0, skin: SK[1], hair: 0x7a4a30 }, { iris: 0x6a4a8a, lash: 1, scale: 0.76, body: ['apron', 'pocket'] }),
  wynn: () => P('mid', 'l', ['hood', 'hoodrim', 'fringe', 'mantle', 'mantleband', 'goatee'], { a: 0x8ab0a0, c: 0x3f7a68, t: 0xe0c070, skin: SK[4], hair: 0x3a2a26 }, { gold: true, iris: 0x4a3018, scale: 0.84, body: ['hem'] }),
  iris: () => P('gown', 'f', ['hair_up', 'goggles', 'lens', 'strapg', 'scarf'], { a: 0x9a78d0, d: 0xf0c0d8, d2: 0xc8f0e8, lens: 0xe8a0e0, skin: SK[2], hair: 0x4a2c50 }, { gold: true, iris: 0x7a4ab0, lash: 1, scale: 0.80, body: ['apron', 'pocket'] }),
};
export const EVERYONE = Object.keys(LOOKS);

// ---------- the hero, stage by stage ----------
// From a patched robe tied with rope to the mage who relights the sun. The face never changes: it is always him.
const H = (...n) => n.map((x) => 'h.' + x), HEAD = H('face', 'brow', 'moustache', 'beard', 'lip', 'mouth', 'eyes'), DRESS = H('robe', 'legs', 'boot', 'sole', 'cuff', 'sleeve', 'shirt', 'glove', 'mantle');
const GOLD = H('hem', 'sleeveband', 'mantleband', 'placket'), KIT = H('belt', 'buckle', 'pouch', 'flap', 'stud', 'book', 'pages', 'bookg'), man = { skin: 0xf2bd94, hair: 0x74401d }, eye = { iris: 0x76501e, lid: [0.60, 0.56, 0], staff: 0x8a5a34 };
export const HERO_STAGES = [
  { name: 'Hedge Mage', text: '', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...H('rope', 'patch1', 'patch2', 'pouch', 'flap')], pal: { ...man, a: 0x5f7486, c: 0x46586c, d: 0x9a7a50, d2: 0x7a5a48, g: 0x8a6440 }, gold: false, flame: 0.75, ...eye },
  { name: 'Road Mage', text: 'A robe with no patches, a spell book, and a pack for the road', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...H('hem', 'sleeveband', 'mantleband', 'belt', 'buckle', 'pouch', 'flap', 'book', 'pages'), 'pack', 'packflap', 'roll'], pal: { ...man, a: 0x3a7ab0, c: 0x245a86, t: 0xe6d2a4, d: 0xc8643a, l2: 0xa8703c, l: 0x7a4a28 }, gold: false, flame: 0.95, tier: 1, ...eye },
  { name: 'Wisp Mage', text: 'Midnight blue, gold trim, and a flame on your cloak', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...GOLD, ...KIT, ...H('cloak', 'cloakband', 'signF', 'glovecuff')], pal: { ...man, a: 0x2c62a6, c: NAVY }, flame: 1.15, tier: 2, ...eye },
  { name: 'Isle Mage', text: 'A cloak cut like the sea, golden bracers, and a gem that burns with your wisp', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...GOLD, ...KIT, ...H('cloakW', 'bandW', 'signW', 'gemset', 'gem', 'bracer')], pal: { ...man, a: 0x2a5ab0, c: 0x0f5a72, c2: 0x0f5a72 }, flame: 1.35, tier: 3, ...eye },
  { name: 'Star Mage', text: 'The night sky on your back, and gold on your shoulders', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...GOLD, ...KIT, ...H('cloakT', 'bandT', 'signM', 'stars', 'gemset', 'gem', 'bracer', 'pauldron', 'pauldrim')], pal: { ...man, a: 0x4a4ab8, c: 0x2a1f6a, c2: 0x2a1f6a, t: 0xe8b548 }, flame: 1.6, tier: 4, ...eye },
  { name: 'Sun Mage', text: 'You lit it again', parts: [...HEAD, 'hair_short', 'ears', ...DRESS, ...GOLD, ...KIT, ...H('cloakU', 'bandU', 'signS', 'collar', 'collarband', 'gemset', 'gem', 'bracer', 'pauldron', 'pauldrim')], pal: { ...man, a: 0x24509c, c: 0xf6ead0, c2: 0xf6ead0, t: 0xf4bf4a, g: 0xf0e0bc, b: 0xb07a46 }, flame: 1.9, tier: 5, ...eye },
];
