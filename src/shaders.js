// Shared shader pieces: the "asleep world is grey, light brings colour back" effect, sky, grass, water, cloud sea.
import * as THREE from 'three';

export const MAX_LIT = 10;
// uLit[i] = (x, y, z, radius) of a sphere of restored colour. uGlobal = 0 asleep .. 1 fully awake.
export const U = {
  uLit: { value: Array.from({ length: MAX_LIT }, () => new THREE.Vector4(0, -9999, 0, 0)) },
  uGlobal: { value: 0 },
  uTime: { value: 0 },
  uPlayer: { value: new THREE.Vector3() },
  uLight: { value: 0.86 },
};

const LIT_PARS = /* glsl */`
uniform vec4 uLit[${MAX_LIT}];
uniform float uGlobal;
varying vec3 vWPos;
vec3 applyAsleep(vec3 c) {
  float lit = uGlobal;
  for (int i = 0; i < ${MAX_LIT}; i++) {
    float d = distance(vWPos, uLit[i].xyz);
    float r = uLit[i].w;
    lit = max(lit, 1.0 - smoothstep(r * 0.78, r, d));
  }
  float g = dot(c, vec3(0.299, 0.587, 0.114));
  vec3 grey = vec3(g) * vec3(0.74, 0.84, 1.06) * 0.95 + vec3(0.012, 0.016, 0.03);
  return mix(grey, c, lit);
}`;

// Yearwood's seasons: a tint the ground and grass of that isle take, spreading as a wave from the stone that turned the year.
// from/to = (r, g, b, how much); wave = (x, z, radius): inside the radius the new season shows. Only materials with uSeasonOn 1.
export const SEASON = { from: { value: new THREE.Vector4(1, 1, 1, 0) }, to: { value: new THREE.Vector4(1, 1, 1, 0) }, wave: { value: new THREE.Vector3(0, 0, 1e9) } };
const SEASON_PARS = /* glsl */`
uniform vec4 uSeaFrom, uSeaTo; uniform vec3 uSeaWave; uniform float uSeasonOn;
vec3 seasonTint(vec3 c) {
  if (uSeasonOn < 0.5) return c;
  float d = distance(vWPos.xz, uSeaWave.xy);
  vec4 s = mix(uSeaTo, uSeaFrom, smoothstep(uSeaWave.z - 10.0, uSeaWave.z, d));
  float l = dot(c, vec3(0.299, 0.587, 0.114));
  return mix(c, s.rgb * (0.62 + 0.9 * l), s.a);
}`;
export function patchSeason(mat) { // patchLit, plus the season tint (for Yearwood's ground)
  patchLit(mat); const base = mat.onBeforeCompile;
  mat.onBeforeCompile = (sh) => { base(sh); Object.assign(sh.uniforms, { uSeaFrom: SEASON.from, uSeaTo: SEASON.to, uSeaWave: SEASON.wave, uSeasonOn: { value: 1 } });
    sh.fragmentShader = sh.fragmentShader.replace('void main() {', SEASON_PARS + '\nvoid main() {').replace('#include <color_fragment>', '#include <color_fragment>\ndiffuseColor.rgb = seasonTint(diffuseColor.rgb);'); };
  mat.customProgramCacheKey = () => 'lit-season'; return mat; }

// Low quality leaves the surface detail out (main.js sets this before anything is compiled): plain, quick shaders for a machine that cannot take the rest.
export const DETAIL = { on: true };
// A shiny material. On Low it is a plain matt one: the shiny kind is the slowest of all to compile and to draw, and an Xbox
// takes about a quarter of a second for every different kind of surface.
export function shiny({ roughness = 1, metalness = 0, ...o } = {}) { return DETAIL.on ? new THREE.MeshStandardMaterial({ roughness, metalness, ...o }) : new THREE.MeshLambertMaterial(o); }
export function mattModel(root) { const as = new Map(); root.traverse((o) => { const m = o.material; if (!m?.isMeshStandardMaterial) return; if (!as.has(m)) as.set(m, new THREE.MeshLambertMaterial({ name: m.name, map: m.map, color: m.color, emissive: m.emissive, side: m.side, transparent: m.transparent, opacity: m.opacity, vertexColors: m.vertexColors })); o.material = as.get(m); }); }
// The noise all the surface detail is made of: one fetch from a small repeating block of random numbers. It used to be worked out
// from hashes in the shader, 8 a sample and some 40 samples a pixel, and compiling that kept the Xbox stuck at the loading bar.
let noiseTex = null;
function noise3() {
  if (noiseTex) return noiseTex; const N = 32, d = new Uint8Array(N * N * N); let s = 20261; for (let i = 0; i < d.length; i++) { s = (Math.imul(s, 1664525) + 1013904223) >>> 0; d[i] = s >>> 24; }
  const t = noiseTex = new THREE.Data3DTexture(d, N, N, N); t.format = THREE.RedFormat; t.type = THREE.UnsignedByteType; t.minFilter = t.magFilter = THREE.LinearFilter; t.wrapS = t.wrapT = t.wrapR = THREE.RepeatWrapping; t.unpackAlignment = 1; t.needsUpdate = true; return t; }
const NOISE3 = /* glsl */`
uniform sampler3D uNoise;
float h31(vec3 p) { p = fract(p * vec3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return fract((p.x + p.y) * p.z); }
float vn(vec3 p) { vec3 i = floor(p), f = p - i; return textureLod(uNoise, (i + f * f * (3.0 - 2.0 * f) + 0.5) / 32.0, 0.0).r; }
float fb(vec3 p) { return vn(p) * 0.55 + vn(p * 2.1 + 7.0) * 0.28 + vn(p * 4.3 + 3.0) * 0.17; }`;
// Props that went through soften.js carry aSoft: their own coordinates in world units (grain along y) and w = 2. Brown is wood,
// grey is stone, the rest gets a soft mottle; and all of it catches a little sky along its edges.
const SOFT = /* glsl */`
  if (vSoft.w > 1.5) { vec3 q = vSoft.xyz, c = diffuseColor.rgb; float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), sat = (mx - mn) / max(mx, 0.001);
    float wood = smoothstep(0.42, 0.62, sat) * step(c.b, c.g) * smoothstep(1.25, 1.55, c.r / max(c.g, 0.001)) * (1.0 - smoothstep(0.42, 0.6, mx)) * (1.0 - smoothstep(3.2, 5.0, c.r / max(c.g, 0.001))), stone = (1.0 - smoothstep(0.22, 0.45, sat)) * (1.0 - smoothstep(0.6, 0.85, mx));
    float g1 = vn(vec3(q.x * 7.0, q.y * 0.55, q.z * 7.0)), g2 = vn(vec3(q.x * 22.0, q.y * 1.3, q.z * 22.0)), far = 1.0 - smoothstep(18.0, 60.0, length(vWPos - cameraPosition));
    float w = 0.72 + 0.42 * g1 + (0.26 * g2 - 0.13) * far, a = fb(q * 0.9 + 5.0), sp = vn(q * 9.0);
    diffuseColor.rgb *= mix(mix(0.88 + 0.24 * a, 0.68 + 0.58 * a + (sp - 0.5) * 0.24 * far, stone), w, wood);
    if (vSoft.w > 4.5) { // stacked hay: thin straws lying every way, in sagging layers
      float y = q.y + (fb(q * 0.6) - 0.5) * 0.9, lay = fract(y / 1.5), t = atan(q.x, q.z) * length(q.xz), r1 = vn(vec3(t * 2.2, y * 24.0, 1.0)), r2 = vn(vec3(t * 5.0 + y * 7.0, y * 13.0 - t * 2.0, 6.0)); diffuseColor.rgb *= (0.5 + 0.55 * r1 + 0.4 * r2) * mix(0.6, 1.0, smoothstep(0.0, 0.14, min(lay, 1.0 - lay))) * (0.85 + 0.3 * a); }
    else if (vSoft.w > 3.5) { // paving: rings of flagstones
      float R = length(q.xz), rr = R / 1.35 + (vn(q * 1.7) - 0.5) * 0.1, ring = floor(rr), n = max(1.0, floor(ring * 4.6)), u = (atan(q.x, q.z) / 6.2832 + 0.5) * n + h31(vec3(ring, 2.0, 1.0)), f = fract(u), y = fract(rr), id = h31(vec3(mod(floor(u), n), ring, 7.0));
      float j = min(n > 1.5 ? min(f, 1.0 - f) * 6.2832 * R / n : 9.0, min(y, 1.0 - y) * 1.35); diffuseColor.rgb *= mix(0.45, 0.8 + 0.4 * id, smoothstep(0.025, 0.1, j)) * (0.9 + 0.2 * a); }
    else if (vSoft.w > 2.5) { // laid stone: courses of blocks, each its own shade, with dark joints between them
      float R = length(q.xz), n = max(6.0, floor(R * 1.2566) * 4.0), row = floor(q.y / 0.62), u = (atan(q.x, q.z) / 6.2832 + 0.5) * n + 0.5 * mod(row, 2.0) + (vn(q * 2.2) - 0.5) * 0.12, f = fract(u), y = fract(q.y / 0.62 + (vn(q * 2.0 + 9.0) - 0.5) * 0.12), id = h31(vec3(mod(floor(u), n), row, 4.0));
      float j = min(min(f, 1.0 - f) * 1.25, min(y, 1.0 - y) * 0.62), k = smoothstep(0.02, 0.075, j); diffuseColor.rgb *= mix(0.42, 0.82 + 0.38 * id + 0.1 * y, k); } }`;
const EDGE = /* glsl */`
  #if defined(LAMBERT) || defined(STANDARD)
    if (vSoft.w > 1.5) { vec3 vd = normalize(vViewPosition); float e = pow(1.0 - clamp(dot(normal, vd), 0.0, 1.0), 3.0) * (0.35 + 0.65 * clamp(dot(normal, (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz) + 0.4, 0.0, 1.0)); gl_FragColor.rgb += (gl_FragColor.rgb * 0.7 + 0.02) * e; }
  #endif
`;
// Patch any built-in material so it fades to cool grey outside the lit spheres.
export function patchLit(mat) {
  if (mat.userData.litPatched) return mat;
  mat.userData.litPatched = true;
  mat.onBeforeCompile = (sh) => {
    sh.uniforms.uLit = U.uLit; sh.uniforms.uGlobal = U.uGlobal; sh.uniforms.uNoise = { value: noise3() };
    sh.vertexShader = sh.vertexShader
      .replace('#include <common>', '#include <common>\nvarying vec3 vWPos; attribute vec4 aSoft; varying vec4 vSoft;')
      .replace('#include <begin_vertex>', '#include <begin_vertex>\nvSoft = aSoft;')
      .replace('#include <project_vertex>', `#include <project_vertex>
        { vec4 wp = vec4(transformed, 1.0);
          #ifdef USE_INSTANCING
            wp = instanceMatrix * wp;
          #endif
          vWPos = (modelMatrix * wp).xyz; }`);
    sh.fragmentShader = sh.fragmentShader
      .replace('#include <common>', '#include <common>\nvarying vec4 vSoft;\n' + LIT_PARS + NOISE3)
      .replace('#include <color_fragment>', '#include <color_fragment>\n' + (DETAIL.on ? SOFT : ''))
      .replace('#include <tonemapping_fragment>', EDGE + 'gl_FragColor.rgb = applyAsleep(gl_FragColor.rgb);\n#include <tonemapping_fragment>');
  };
  mat.customProgramCacheKey = () => 'lit';
  return mat;
}
// Surface detail for the ground and for rocks, worked out in the shader from the world position (no textures to load).
const detailed = (mat, key, pars, color, normal) => { patchLit(mat); const base = mat.onBeforeCompile;
  mat.onBeforeCompile = (sh) => { base(sh); if (!DETAIL.on) return; sh.fragmentShader = sh.fragmentShader.replace('void main() {', pars + '\nvoid main() {').replace('#include <color_fragment>', '#include <color_fragment>\n' + color).replace('#include <normal_fragment_maps>', '#include <normal_fragment_maps>\n' + normal); };
  const k0 = mat.customProgramCacheKey(); mat.customProgramCacheKey = () => DETAIL.on ? k0 + '-' + key : k0; return mat; }; // without detail they are all the same program
// The ground, by what it is made of. Everything is worked out from the world position.
const BUMP = /* glsl */`if (gFade > 0.01) { vec2 p = vWPos.xz; float e = 0.05, h0 = gh(p); vec2 g = vec2(gh(p + vec2(e, 0.0)) - h0, gh(p + vec2(0.0, e)) - h0) / e; normal = normalize(normal - (viewMatrix * vec4(g.x, 0.0, g.y, 0.0)).xyz * gFade); }`;
const CELL = '\nfloat gFade; vec3 cell(vec2 p) { vec2 i = floor(p), f = fract(p); float a = 9.0, b = 9.0, id = 0.0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { vec2 g = vec2(float(x), float(y)); vec2 o = vec2(h31(vec3(i + g, 3.0)), h31(vec3(i + g, 9.0))); float d = length(g + o - f); if (d < a) { b = a; a = d; id = o.x; } else if (d < b) b = d; } return vec3(a, b - a, id); }';
const GROUND = {
  // grass and earth: soft mottling everywhere; where it is bare earth, packed dirt with stones pressed into it
  turf: [/* glsl */`
  float gFade, gEarth;
  vec3 stones(vec2 p) { vec2 i = floor(p), f = fract(p); float best = 9.0, id = 0.0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { vec2 g = vec2(float(x), float(y)); float r = h31(vec3(i + g, 3.0)), q = h31(vec3(i + g, 9.0)); float d = length(g + vec2(r, q) - f) / (0.16 + 0.3 * h31(vec3(i + g, 5.0))); if (d < best) { best = d; id = r; } } return vec3(best, id, 0.0); }
  float gh(vec2 p) { vec3 s = stones(p * 1.5); float st = step(0.8, s.y) * (1.0 - smoothstep(0.35, 1.0, s.x)); return (fb(vec3(p * 2.6, 1.0)) * 0.12 + st * 0.13) * gEarth + fb(vec3(p * 1.3, 4.0)) * 0.05; }`,
  /* glsl */`{ vec2 p = vWPos.xz; float d = distance(vWPos, cameraPosition); gFade = 1.0 - smoothstep(25.0, 70.0, d);
    gEarth = smoothstep(1.02, 1.2, diffuseColor.r / max(0.001, diffuseColor.g));
    float a = fb(vec3(p * 0.35, 0.0)), b = fb(vec3(p * 1.9, 2.0)), c = vn(vec3(p * 9.0, 5.0));
    diffuseColor.rgb *= mix(1.0, 0.68 + a * 0.38 + (b - 0.5) * 0.4 + (c - 0.5) * 0.16 * gFade, 0.55 + 0.45 * gEarth);
    diffuseColor.rgb = mix(diffuseColor.rgb, diffuseColor.rgb * vec3(0.72, 0.6, 0.52), gEarth * smoothstep(0.5, 0.68, b) * 0.7);
    vec3 s = stones(p * 1.5); float st = step(0.8, s.y) * (1.0 - smoothstep(0.75, 0.95, s.x)) * gEarth * gFade; diffuseColor.rgb = mix(diffuseColor.rgb, vec3(0.42, 0.35, 0.28) * (0.35 + s.y * 0.7), st * 0.8); }`,
  /* glsl */`if (gFade > 0.01) { vec2 p = vWPos.xz; float e = 0.05, h0 = gh(p); vec2 g = vec2(gh(p + vec2(e, 0.0)) - h0, gh(p + vec2(0.0, e)) - h0) / e; normal = normalize(normal - (viewMatrix * vec4(g.x, 0.0, g.y, 0.0)).xyz * gFade); }`],
  // sand: wind ripples that wander and die out, and a glint of grains underfoot
  sand: [CELL + /* glsl */`
  float gh(vec2 p) { float w = fb(vec3(p * 0.22, 2.0)), m = smoothstep(0.38, 0.62, vn(vec3(p * 0.13, 6.0))); return (sin((p.x * 0.55 + p.y) * 5.0 + w * 26.0) * 0.5 + 0.5) * 0.045 * m + fb(vec3(p * 1.4, 4.0)) * 0.07; }`,
  /* glsl */`{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(22.0, 60.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.3, 0.0)), g = vn(vec3(p * 26.0, 5.0)), c = vn(vec3(p * 2.2, 8.0));
    diffuseColor.rgb *= 0.74 + a * 0.4 + (c - 0.5) * 0.1 + (g - 0.5) * 0.16 * gFade; diffuseColor.rgb = mix(diffuseColor.rgb, diffuseColor.rgb * vec3(0.86, 0.72, 0.62), smoothstep(0.55, 0.75, a) * 0.6);
    diffuseColor.rgb *= 0.9 + gh(p) * 1.9; }`, BUMP],
  // snow: drifts with blue in their hollows, and flakes that catch the light as you move
  snow: [CELL + /* glsl */`
  float gh(vec2 p) { return fb(vec3(p * 0.55, 1.0)) * 0.42 + fb(vec3(p * vec2(1.2, 3.4), 4.0)) * 0.055; }`,
  /* glsl */`{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(26.0, 75.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.55, 1.0)), l = dot(diffuseColor.rgb, vec3(0.333));
    diffuseColor.rgb *= mix(vec3(0.6, 0.72, 0.9), vec3(0.98, 0.98, 0.97), smoothstep(0.3, 0.68, a)); vec3 vd = normalize(vWPos - cameraPosition);
    float k = h31(vec3(floor(p * 11.0), 2.0)), s = step(0.975, k) * pow(0.5 + 0.5 * sin(k * 900.0 + dot(vd, vec3(31.0, 17.0, 23.0))), 6.0); vec2 q = fract(p * 11.0) - 0.5; diffuseColor.rgb += vec3(1.1) * s * smoothstep(0.16, 0.0, dot(q, q) * 3.0) * smoothstep(0.35, 0.7, l) * (1.0 - smoothstep(8.0, 24.0, distance(vWPos, cameraPosition))); }`, BUMP],
  // bare rock: broad worn slabs with cracks between them, grit on top
  rock: [CELL + /* glsl */`
  float gh(vec2 p) { vec2 w = p + (vec2(vn(vec3(p * 0.7, 1.0)), vn(vec3(p * 0.7, 7.0))) - 0.5) * 1.6; vec3 c = cell(w * 0.34); return smoothstep(0.0, 0.1, c.y) * 0.13 + fb(vec3(p * 1.5, 4.0)) * 0.16 + c.z * 0.05; }`,
  /* glsl */`{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(25.0, 70.0, distance(vWPos, cameraPosition)); vec2 w = p + (vec2(vn(vec3(p * 0.7, 1.0)), vn(vec3(p * 0.7, 7.0))) - 0.5) * 1.6; vec3 c = cell(w * 0.34); float a = fb(vec3(p * 0.5, 0.0)), g = vn(vec3(p * 13.0, 5.0));
    diffuseColor.rgb *= (0.68 + a * 0.5 + (c.z - 0.5) * 0.2 + (g - 0.5) * 0.2 * gFade) * mix(0.55, 1.0, smoothstep(0.0, 0.07 + 0.05 * a, c.y)); }`, BUMP],
  // dust: soft and pale, pocked with little craters
  dust: [CELL + /* glsl */`
  float pit(vec2 p) { vec3 c = cell(p); float r = 0.16 + 0.26 * c.z, d = c.x / r; return (smoothstep(1.25, 1.0, d) * smoothstep(0.6, 1.0, d) * 0.7 - (1.0 - smoothstep(0.0, 0.95, d))) * r; }
  float gh(vec2 p) { return pit(p * 0.42) * 0.8 + pit(p * 1.3 + 4.0) * 0.22 + fb(vec3(p * 1.2, 4.0)) * 0.1; }`,
  /* glsl */`{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(28.0, 80.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.4, 0.0)), g = vn(vec3(p * 19.0, 5.0)); diffuseColor.rgb *= 0.78 + a * 0.36 + (g - 0.5) * 0.14 * gFade + pit(p * 0.42) * 0.9; }`, BUMP],
};
// Wherever the ground is steep it is a cliff: the turf gives way to layered stone in the ground's own colour.
const CLIFF = { pars: '\nfloat gCliff; float ch(vec3 p) { return fb(p * 1.1) * 0.3 + smoothstep(0.25, 0.75, vn(vec3(p.x * 0.35, p.y * 2.2 + fb(p * 0.8) * 1.6, p.z * 0.35))) * 0.18; }',
  color: /* glsl */`{ vec3 p = vWPos;
    #ifdef FLAT_SHADED
      float ny = abs(normalize(cross(dFdx(p), dFdy(p))).y);
    #else
      float ny = abs(inverseTransformDirection(normalize(vNormal), viewMatrix).y);
    #endif
    gCliff = 0.0; if (ny < 0.82) { gCliff = smoothstep(0.78, 0.6, ny + (vn(p * 1.7) - 0.5) * 0.16); float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 2.8 + a * 2.5, p.z * 0.5)), l = dot(diffuseColor.rgb, vec3(0.3, 0.55, 0.15));
      vec3 stone = mix(vec3(l) * vec3(1.12, 1.0, 0.86), diffuseColor.rgb, 0.22) * mix(0.6, 1.35, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62); diffuseColor.rgb = mix(diffuseColor.rgb, stone, gCliff); } }`,
  normal: /* glsl */`if (gCliff > 0.02) { vec3 p = vWPos; float e = 0.05, h0 = ch(p); vec3 g = vec3(ch(p + vec3(e, 0.0, 0.0)) - h0, ch(p + vec3(0.0, e, 0.0)) - h0, ch(p + vec3(0.0, 0.0, e)) - h0) / e, gv = (viewMatrix * vec4(g, 0.0)).xyz; normal = normalize(normal - (gv - normal * dot(gv, normal)) * gCliff * (1.0 - smoothstep(30.0, 80.0, distance(p, cameraPosition)))); }` };
export const patchGround = (mat, kind = 'turf') => { const [a, b, c] = GROUND[kind]; return detailed(mat, 'ground-' + kind, a + CLIFF.pars, b + CLIFF.color, c + CLIFF.normal); };
// Rock: bands and grain in the stone, a rough surface, and moss where rain would settle. `tint` keeps the shape's own colours; `tall` has the grain run upward, for slender stacks.
export const patchRock = (mat, tint = false, tall = false) => detailed(mat, tall ? 'rockV' : tint ? 'rockT' : 'rock', (tall ? '\nfloat rh(vec3 p) { return fb(p * vec3(1.4, 0.4, 1.4)) * 0.3 + fb(p * 4.0) * 0.08 + smoothstep(0.3, 0.7, vn(vec3(p.x * 0.4, p.y * 1.7, p.z * 0.4))) * 0.12; }' : '\nfloat rh(vec3 p) { float w = fb(p * 0.8) * 1.6; return fb(p * 1.1) * 0.34 + fb(p * 4.0) * 0.07 + smoothstep(0.25, 0.75, vn(vec3(p.x * 0.35, p.y * 2.4 + w, p.z * 0.35))) * 0.16; }'),
  (tall ? /* glsl */`{ vec3 p = vWPos; float a = fb(p * vec3(1.3, 0.3, 1.3)), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 2.0 + a * 2.0, p.z * 0.5)); diffuseColor.rgb *= mix(0.78, 1.16, smoothstep(0.3, 0.7, a)) * mix(0.76, 1.14, smoothstep(0.32, 0.68, s)) * (0.7 + b * 0.6); }` : tint ? /* glsl */`{ vec3 p = vWPos; float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5)); diffuseColor.rgb *= mix(0.62, 1.32, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62); }` : /* glsl */`{ vec3 p = vWPos; float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5));
    vec3 stone = mix(vec3(0.27, 0.25, 0.27), vec3(0.52, 0.47, 0.42), smoothstep(0.3, 0.7, s)) * (0.72 + b * 0.55); float l = dot(diffuseColor.rgb, vec3(0.333)); diffuseColor.rgb = stone * mix(0.85, 1.15, smoothstep(0.05, 0.4, l)); }`),
  /* glsl */`{ vec3 p = vWPos; float e = 0.04, h0 = rh(p); vec3 g = vec3(rh(p + vec3(e, 0.0, 0.0)) - h0, rh(p + vec3(0.0, e, 0.0)) - h0, rh(p + vec3(0.0, 0.0, e)) - h0) / e;
    vec3 wn = inverseTransformDirection(normal, viewMatrix); float up = wn.y; wn = normalize(wn - (g - wn * dot(g, wn)) * (1.0 - smoothstep(30.0, 80.0, distance(p, cameraPosition)))); normal = normalize((viewMatrix * vec4(wn, 0.0)).xyz);
    ${tint ? '' : `float m = smoothstep(0.35, 0.62, up * 0.75 + (fb(p * 1.3) - 0.5) * 0.9); diffuseColor.rgb = mix(diffuseColor.rgb, vec3(0.24, 0.29, 0.09) * (0.6 + fb(p * 6.0) * 0.9), m * 0.85);`} }`);
// The surface of a creature, worked out in its own space so it moves with it. kind: 0 hide (soft mottling, pores), 1 clay (thumb
// marks, the rings of the wheel), 2 mushroom (fibres, small warts), 3 stone (grain, chips), 4 metal (brushed, tarnished in the hollows).
const HIDE = /* glsl */`
uniform float uKind, uGrain; uniform mat3 normalMatrix;
float hh(vec3 p) { if (uKind < 0.5) return fb(p * 2.2) * 0.05 + vn(p * 11.0) * 0.012; if (uKind < 1.5) return smoothstep(0.25, 0.75, vn(p * 2.3)) * 0.1 + sin(p.y * 24.0 + fb(p * 1.3) * 7.0) * 0.009 + fb(p * 7.0) * 0.03;
  if (uKind < 2.5) { float a = atan(p.x, p.z); return fb(vec3(sin(a) * 9.0, p.y * 1.1, cos(a) * 9.0)) * 0.05 + smoothstep(0.62, 0.85, vn(p * 5.5)) * 0.04; } if (uKind < 3.5) return fb(p * 2.0) * 0.13 + smoothstep(0.45, 0.55, vn(p * 3.2)) * 0.03 + vn(p * 13.0) * 0.012; return vn(vec3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) * 0.006 + fb(p * 1.6) * 0.03; }`;
export function patchHide(mat, kind = 0, grain = 1) { patchLit(mat); const base = mat.onBeforeCompile;
  mat.onBeforeCompile = (sh) => { base(sh); if (!DETAIL.on) return; sh.uniforms.uKind = { value: kind }; sh.uniforms.uGrain = { value: grain };
    sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vObj;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvObj = position;');
    sh.fragmentShader = sh.fragmentShader.replace('void main() {', 'varying vec3 vObj;' + HIDE + '\nvoid main() {')
      .replace('#include <color_fragment>', /* glsl */`#include <color_fragment>
      { vec3 p = vObj * uGrain; float a = fb(p * 1.1 + 3.0), b = fb(p * 4.0), c = vn(p * 15.0), far = 1.0 - smoothstep(12.0, 45.0, length(vWPos - cameraPosition)); float l = max(diffuseColor.r, max(diffuseColor.g, diffuseColor.b)), k;
        if (uKind < 0.5) k = 0.8 + 0.26 * a + (b - 0.5) * 0.3 + (c - 0.5) * 0.1 * far; else if (uKind < 1.5) k = 0.72 + 0.4 * a + (b - 0.5) * 0.42 + 0.05 * sin(p.y * 24.0 + fb(p * 1.3) * 7.0) + (c - 0.5) * 0.14 * far; else if (uKind < 2.5) { float t = atan(p.x, p.z); k = 0.74 + 0.36 * a + (fb(vec3(sin(t) * 9.0, p.y * 1.1, cos(t) * 9.0)) - 0.5) * 0.55 + (c - 0.5) * 0.08 * far; } else if (uKind < 3.5) k = 0.66 + 0.44 * a + (b - 0.5) * 0.5 + (c - 0.5) * 0.2 * far; else k = 0.7 + 0.42 * a + (vn(vec3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) - 0.5) * 0.16 * far;
        diffuseColor.rgb *= mix(1.0, k, smoothstep(0.02, 0.12, l)); }`)
      .replace('#include <normal_fragment_maps>', /* glsl */`#include <normal_fragment_maps>
      { float far = 1.0 - smoothstep(14.0, 40.0, length(vWPos - cameraPosition)); if (far > 0.01) { vec3 p = vObj * uGrain; float e = 0.02, h0 = hh(p); vec3 g = vec3(hh(p + vec3(e, 0.0, 0.0)) - h0, hh(p + vec3(0.0, e, 0.0)) - h0, hh(p + vec3(0.0, 0.0, e)) - h0) / e, gv = normalMatrix * g * (length(normalize(normalMatrix[0])) / max(length(normalMatrix[0]), 1e-4)); normal = normalize(normal - (gv - normal * dot(gv, normal)) * far); } }`)
      .replace('#include <tonemapping_fragment>', '#include <tonemapping_fragment>').replace('gl_FragColor.rgb = applyAsleep', '{ float e = pow(1.0 - clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0), 3.0) * (0.35 + 0.65 * clamp(dot(normal, (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz) + 0.4, 0.0, 1.0)); gl_FragColor.rgb += gl_FragColor.rgb * e * 0.8; }\ngl_FragColor.rgb = applyAsleep'); };
  mat.customProgramCacheKey = () => DETAIL.on ? 'lit-hide' : 'lit'; return mat; }
export function patchTree(root) {
  root.traverse((o) => { if (o.isMesh) { (Array.isArray(o.material) ? o.material : [o.material]).forEach(patchLit); } });
  return root;
}

// ---------- Sky ----------
export const SKY = {
  asleepTop: new THREE.Color(0x2a3350), asleepHor: new THREE.Color(0x7d8aa6),
  awakeTop: new THREE.Color(0x2f6fd6), awakeHor: new THREE.Color(0xffd9a8),
};
export function makeSky(sunDir) {
  const mat = new THREE.ShaderMaterial({
    side: THREE.BackSide, depthWrite: false, fog: false,
    uniforms: {
      uGlobal: U.uGlobal, uTime: U.uTime, uDim: { value: 1 }, uSunK: { value: 1 }, uSun: { value: sunDir.clone().normalize() },
      aTop: { value: SKY.asleepTop }, aHor: { value: SKY.asleepHor }, bTop: { value: SKY.awakeTop }, bHor: { value: SKY.awakeHor },
    },
    vertexShader: `varying vec3 vDir; void main(){ vDir = normalize(position); vec4 p = projectionMatrix * mat4(mat3(modelViewMatrix)) * vec4(position,1.0); gl_Position = p.xyww; }`,
    fragmentShader: /* glsl */`
      uniform float uGlobal, uTime, uDim, uSunK; uniform vec3 uSun, aTop, aHor, bTop, bHor; varying vec3 vDir;
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      void main(){
        vec3 d = normalize(vDir);
        float h = clamp(d.y, -0.25, 1.0);
        float t = pow(smoothstep(-0.12, 0.85, h), 0.55);
        vec3 a = mix(aHor, aTop, t), b = mix(bHor, bTop, t);
        // warm band near the horizon when awake
        b += vec3(1.0, 0.45, 0.25) * 0.35 * exp(-abs(h) * 7.0);
        vec3 c = mix(a, b, uGlobal);
        float s = max(dot(d, uSun), 0.0);
        vec3 sunC = mix(vec3(0.75,0.8,0.95), vec3(1.0,0.86,0.6), uGlobal);
        c += sunC * (pow(s, 600.0) * 1.2 * uSunK + pow(s, 14.0) * mix(0.18, 0.5, uGlobal) * (0.4 + 0.6 * uSunK)); // the sun's glow (the disc itself is drawn by backdrop.js)
        // thin, wind-drawn cloud high up
        if (d.y > 0.02) { vec2 q = d.xz / (d.y + 0.18) * vec2(1.1, 2.3) + uTime * 0.004; float f = 0.0, a2 = 0.5; for (int i = 0; i < 5; i++) { vec2 ii = floor(q), ff = fract(q); ff = ff * ff * (3.0 - 2.0 * ff);
            f += a2 * mix(mix(hash(ii), hash(ii + vec2(1, 0)), ff.x), mix(hash(ii + vec2(0, 1)), hash(ii + vec2(1, 1)), ff.x), ff.y); q = mat2(1.6, 1.2, -1.2, 1.6) * q + 3.1; a2 *= 0.5; }
          float cl = smoothstep(0.48, 0.78, f) * smoothstep(0.02, 0.25, d.y); c = mix(c, mix(aHor * 1.05, mix(bHor, vec3(1.0, 0.95, 0.9), 0.55) * 1.1, uGlobal), cl * mix(0.35, 0.7, uGlobal)); }
        // faint stars while the world sleeps
        vec2 sp = floor(d.xz / max(d.y, 0.05) * 60.0);
        float st = step(0.9965, hash(sp)) * smoothstep(0.1, 0.5, d.y) * (0.5 + 0.5 * sin(uTime * 2.0 + hash(sp + 3.0) * 20.0));
        c += vec3(st) * (1.0 - uGlobal) * 0.7;
        gl_FragColor = vec4(c * uDim, 1.0);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
      }`,
  });
  const m = new THREE.Mesh(new THREE.SphereGeometry(1, 32, 16), mat);
  m.frustumCulled = false; m.renderOrder = -10;
  return m;
}

// ---------- Sea of clouds far below the islands ----------
export function makeCloudSea() {
  const mat = new THREE.ShaderMaterial({
    transparent: true, depthWrite: false, fog: false,
    uniforms: { uGlobal: U.uGlobal, uTime: U.uTime, uDim: { value: 1 }, aCol: { value: new THREE.Color(0x8792ad) }, bCol: { value: new THREE.Color(0xfff0dc) },
      aSh: { value: new THREE.Color(0x3a4563) }, bSh: { value: new THREE.Color(0xe8a98c) } },
    vertexShader: `varying vec3 vW; void main(){ vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }`,
    fragmentShader: /* glsl */`
      uniform float uGlobal, uTime, uDim; uniform vec3 aCol, bCol, aSh, bSh; varying vec3 vW;
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
      float fbm(vec2 p){ float v = 0.0, a = 0.5; for(int i=0;i<4;i++){ v += a*noise(p); p = p*2.03 + 7.1; a *= 0.5; } return v; }
      void main(){
        vec2 p = vW.xz * 0.012 + vec2(uTime * 0.006, uTime * 0.003);
        float n = fbm(p) * 0.65 + fbm(p * 2.7 - uTime * 0.004) * 0.35;
        float puff = smoothstep(0.32, 0.72, n);
        vec3 c = mix(mix(aSh, bSh, uGlobal), mix(aCol, bCol, uGlobal), puff);
        float dist = length(vW.xz - cameraPosition.xz);
        float a = mix(0.82, 1.0, puff) * (1.0 - smoothstep(500.0, 900.0, dist));
        gl_FragColor = vec4(c * uDim, a);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
      }`,
  });
  const m = new THREE.Mesh(new THREE.PlaneGeometry(2000, 2000).rotateX(-Math.PI / 2), mat);
  m.position.y = -55; m.renderOrder = -5;
  return m;
}

// ---------- Grass ----------
// One merged mesh. Each blade is 5 vertices; the vertex shader builds the shape and wind sway.
// An island's grass is cut into square patches, so what is behind you is not drawn, and far patches draw only some of
// their blades (they are in random order, so the first part of a patch is an even thinning of it), each a little wider.
const PATCH = 26;
let bladeP = null, bladeI = null;
function patch(blades) { // blades: [{x,y,z,h,ang,r,g,b}]
  // Instanced: one five-vertex blade shared by all, and 8 floats per blade (root, angle, height, colour).
  // Seven times lighter than a copy of the blade per blade, which matters on consoles.
  const n = blades.length, inst = new Float32Array(n * 8);
  const lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
  for (let i = 0; i < n; i++) {
    const b = blades[i], o = i * 8; inst[o] = b.x; inst[o + 1] = b.y; inst[o + 2] = b.z; inst[o + 3] = b.ang; inst[o + 4] = b.h; inst[o + 5] = b.r; inst[o + 6] = b.g; inst[o + 7] = b.b;
    if (b.x < lo[0]) lo[0] = b.x; if (b.y < lo[1]) lo[1] = b.y; if (b.z < lo[2]) lo[2] = b.z; if (b.x > hi[0]) hi[0] = b.x; if (b.y + b.h > hi[1]) hi[1] = b.y + b.h; if (b.z > hi[2]) hi[2] = b.z;
  }
  const geo = new THREE.InstancedBufferGeometry();
  geo.setAttribute('position', bladeP ??= new THREE.BufferAttribute(new Float32Array([-1, 0, 0, 1, 0, 0, -0.7, 0.5, 0, 0.7, 0.5, 0, 0, 1, 0]), 3)); // x across the blade, y up it
  geo.setIndex(bladeI ??= new THREE.BufferAttribute(new Uint16Array([0, 1, 2, 1, 3, 2, 2, 3, 4]), 1));
  const buf = new THREE.InstancedInterleavedBuffer(inst, 8);
  geo.setAttribute('aRoot', new THREE.InterleavedBufferAttribute(buf, 3, 0)); geo.setAttribute('aAH', new THREE.InterleavedBufferAttribute(buf, 2, 3)); geo.setAttribute('aCol', new THREE.InterleavedBufferAttribute(buf, 3, 5));
  geo.instanceCount = n;
  // bounds are set by hand: the level system and culling read them, and the template blade alone says nothing about where the grass is
  geo.boundingBox = new THREE.Box3(new THREE.Vector3(...lo), new THREE.Vector3(...hi)); geo.boundingSphere = geo.boundingBox.getBoundingSphere(new THREE.Sphere()); geo.boundingSphere.radius += 0.6;
  buf.onUpload(function () { this.array = null; }); // once on the GPU the copy in memory is not needed
  return geo;
}
// Called every frame for the grass in view: how many blades each patch draws from here.
export function thinGrass(g, pos) { const [near, far, least] = g.userData.thin; for (const m of g.children) { const d = Math.hypot(pos.x - m.userData.x, pos.z - m.userData.z), k = Math.min(1, Math.max(0, (d - near) / (far - near))); m.geometry.instanceCount = Math.ceil(m.userData.n * (1 - (1 - least) * k)); } }
export function makeGrass(blades, quality = 1) {
  const mat = new THREE.ShaderMaterial({
    side: THREE.DoubleSide, fog: true, lights: true, // lights: so it can take the sun's shadows
    uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, THREE.UniformsLib.lights, { uW: { value: 0.066 }, uGold: { value: 0.3 }, uTone: { value: 1 } }]),
    vertexShader: /* glsl */`
      attribute vec3 aRoot; attribute vec2 aAH; attribute vec3 aCol;
      uniform float uTime, uW; uniform vec3 uPlayer;
      varying vec3 vWPos; varying vec3 vCol; varying float vT;
      #include <common>
      #include <shadowmap_pars_vertex>
      #include <fog_pars_vertex>
      void main(){
        float t = position.y, ang = aAH.x, h = aAH.y;
        vec3 p = aRoot;
        vec2 dir = vec2(cos(ang), sin(ang));
        p.xz += dir * position.x * uW * (1.0 + 0.9 * smoothstep(22.0, 80.0, distance(p.xz, uPlayer.xz))) * (1.0 - t * 0.15);
        p.xz += vec2(-dir.y, dir.x) * t * t * h * 0.38; // blades lean, each its own way
        p.y += t * h;
        float sway = sin(uTime * 1.8 + p.x * 0.35 + p.z * 0.28 + ang * 3.0) * 0.16 + sin(uTime * 0.7 + p.x * 0.07 - p.z * 0.05) * 0.22;
        p.xz += vec2(0.85, 0.35) * sway * t * t * h;
        vec2 d = p.xz - uPlayer.xz; float pd = length(d);
        float push = (1.0 - smoothstep(0.2, 1.7, pd)) * t * step(abs(aRoot.y - uPlayer.y), 1.5);
        p.xz += (d / max(pd, 0.001)) * push * 0.6; p.y -= push * 0.35 * h;
        vWPos = p; vCol = aCol * (0.88 + 0.24 * fract(ang * 7.31)); vT = t;
        vec4 mvPosition = viewMatrix * vec4(p, 1.0);
        gl_Position = projectionMatrix * mvPosition;
        vec3 transformedNormal = (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz; vec4 worldPosition = vec4(p, 1.0);
        #include <shadowmap_vertex>
        #include <fog_vertex>
      }`,
    fragmentShader: /* glsl */`
      #include <common>
      #include <packing>
      #include <lights_pars_begin>
      #include <shadowmap_pars_fragment>
      #include <shadowmask_pars_fragment>
      varying vec3 vCol; varying float vT; uniform float uLight, uGold, uTone;
      ${LIT_PARS}
      ${SEASON_PARS}
      #include <fog_pars_fragment>
      void main(){
        vec3 c = seasonTint((vCol * mix(0.5, 1.24, vT) + vec3(0.07, 0.06, 0.0) * vT * vT) * uLight);
        c = mix(c, mix(vec3(dot(c, vec3(0.3, 0.59, 0.11))), c, 0.86) * vec3(1.04, 0.95, 0.9), uTone); // a drier, less electric green
        c = mix(c, c * vec3(1.35, 0.95, 0.5), uGold * vT * smoothstep(0.35, 0.8, sin(vWPos.x * 0.21) * sin(vWPos.z * 0.17 + 1.3) * 0.5 + 0.5)); // drifts of dry gold tips
        c *= mix(vec3(0.42, 0.47, 0.6), vec3(1.0), getShadowMask());
        #if NUM_DIR_LIGHTS > 0
          vec3 sd = inverseTransformDirection(directionalLights[0].direction, viewMatrix), vd = normalize(vWPos - cameraPosition); c += c * vec3(1.0, 0.85, 0.3) * pow(max(0.0, dot(sd, vd)), 3.0) * vT * 0.7 * getShadowMask(); // sun through the blades
        #endif
        gl_FragColor = vec4(applyAsleep(c), 1.0);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }`,
  });
  mat.uniforms.uTime = U.uTime; mat.uniforms.uPlayer = U.uPlayer; mat.uniforms.uLit = U.uLit; mat.uniforms.uGlobal = U.uGlobal; mat.uniforms.uLight = U.uLight;
  Object.assign(mat.uniforms, { uSeaFrom: SEASON.from, uSeaTo: SEASON.to, uSeaWave: SEASON.wave, uSeasonOn: { value: 0 } }); // 1 on Yearwood's grass
  const g = new THREE.Group(), cells = new Map(); g.material = mat;
  for (const b of blades) { const k = Math.floor(b.x / PATCH) + '|' + Math.floor(b.z / PATCH); if (cells.has(k)) cells.get(k).push(b); else cells.set(k, [b]); }
  for (const list of cells.values()) { const geo = patch(list), m = new THREE.Mesh(geo, mat), c = geo.boundingSphere.center; m.receiveShadow = true; m.userData = { n: list.length, x: c.x, z: c.z }; g.add(m); }
  return g;
}

// ---------- Water ----------
export function makeWater(radius) {
  const mat = new THREE.ShaderMaterial({
    transparent: true, fog: true,
    uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, { uR: { value: radius } }]),
    vertexShader: `varying vec3 vWPos; varying vec2 vL;
      #include <fog_pars_vertex>
      void main(){ vL = position.xz; vec4 w = modelMatrix * vec4(position,1.0); vWPos = w.xyz; vec4 mvPosition = viewMatrix * w; gl_Position = projectionMatrix * mvPosition;
      #include <fog_vertex>
      }`,
    fragmentShader: /* glsl */`
      uniform float uTime, uR; varying vec2 vL;
      ${LIT_PARS}
      #include <fog_pars_fragment>
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);
        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
      void main(){
        vec2 p = vWPos.xz;
        float n = noise(p * 0.9 + uTime * 0.35) + noise(p * 2.1 - uTime * 0.5) * 0.5;
        float lines = smoothstep(0.86, 0.93, fract(n * 2.2 + uTime * 0.08));
        float edge = smoothstep(uR * 0.72, uR * 0.98, length(vL));
        vec3 c = mix(vec3(0.07, 0.42, 0.55), vec3(0.25, 0.78, 0.80), edge * 0.8 + n * 0.12);
        c += vec3(0.9, 1.0, 1.0) * (lines * 0.35 + smoothstep(0.9, 1.0, edge + n * 0.12) * 0.5);
        gl_FragColor = vec4(applyAsleep(c), 0.88);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }`,
  });
  mat.uniforms.uTime = U.uTime; mat.uniforms.uLit = U.uLit; mat.uniforms.uGlobal = U.uGlobal;
  return new THREE.Mesh(new THREE.CircleGeometry(radius, 40).rotateX(-Math.PI / 2), mat);
}

// ---------- the Lantern Sea: water you sail on. The same waves are worked out in boat.js (`Sea.height`), so keep the two alike. ----------
export const WAVES = [[0.17, 0.11, 1.3, 1.0], [-0.1, 0.2, 1.7, 0.6]]; // across x, across z, speed, height
export function makeSea(size, n, radius, depthAt) {
  const geo = new THREE.PlaneGeometry(size, size, n, n).rotateX(-Math.PI / 2), P = geo.attributes.position, D = new Float32Array(P.count); for (let i = 0; i < P.count; i++) D[i] = depthAt(P.getX(i), P.getZ(i)); geo.setAttribute('aD', new THREE.BufferAttribute(D, 1)); geo.deleteAttribute('normal'); geo.deleteAttribute('uv');
  const w = WAVES.map((q) => `${q[3].toFixed(3)} * sin(p.x * ${q[0].toFixed(3)} + p.z * ${q[1].toFixed(3)} - uSeaT * ${q[2].toFixed(3)})`).join(' + ');
  const mat = new THREE.ShaderMaterial({ transparent: true, fog: true, uniforms: THREE.UniformsUtils.merge([THREE.UniformsLib.fog, { uR: { value: radius }, uSeaT: { value: 0 }, uSw: { value: [new THREE.Vector4(), new THREE.Vector4()] }, uSa: { value: new THREE.Vector2() } }]),
    vertexShader: /* glsl */`attribute float aD; uniform float uSeaT; uniform vec4 uSw[2]; uniform vec2 uSa; varying vec3 vWPos; varying vec2 vL; varying float vD, vH, vF;
      #include <fog_pars_vertex>
      float swell(vec3 p, vec4 s, float a){ vec2 d = p.xz - s.xy; float u = dot(d, s.zw), c = d.x * s.w - d.y * s.z; return a * exp(-u * u / 22.0 - c * c / 150.0); }
      void main(){ vec3 p = position; float e = smoothstep(0.0, 5.0, aD), h = (${w}) * e, s = (swell(p, uSw[0], uSa.x) + swell(p, uSw[1], uSa.y)) * e; vL = p.xz; vD = aD; vH = h; vF = s; p.y += h + s;
      vec4 w = modelMatrix * vec4(p, 1.0); vWPos = w.xyz; vec4 mvPosition = viewMatrix * w; gl_Position = projectionMatrix * mvPosition;
      #include <fog_vertex>
      }`,
    fragmentShader: /* glsl */`uniform float uTime, uR; varying vec2 vL; varying float vD, vH, vF;
      ${LIT_PARS}
      #include <fog_pars_fragment>
      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }
      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f); return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }
      void main(){ if (length(vL) > uR) discard; vec2 p = vWPos.xz; float n = noise(p * 0.45 + uTime * 0.3) + noise(p * 1.1 - uTime * 0.4) * 0.5, lines = smoothstep(0.87, 0.94, fract(n * 2.0 + uTime * 0.07));
        vec3 dx = dFdx(vWPos), dy = dFdy(vWPos), nn = normalize(cross(dx, dy)); if (nn.y < 0.0) nn = -nn; float lit = dot(nn, normalize(vec3(-0.5, 0.75, 0.42)));
        float sh = 1.0 - smoothstep(0.0, 4.6, vD); vec3 c = mix(vec3(0.045, 0.33, 0.50), vec3(0.26, 0.76, 0.76), clamp(sh * 0.85 + vH * 0.13 + 0.12, 0.0, 1.0)); c *= 0.62 + 0.55 * lit;
        float foam = smoothstep(0.75, 1.5, vH + n * 0.45 - 0.2) * 0.35 + smoothstep(0.55, 0.9, sh + n * 0.16) * 0.5 + smoothstep(1.2, 3.0, vF + n) * 0.6;
        c += vec3(0.8, 0.95, 1.0) * (lines * 0.22 + clamp(foam, 0.0, 0.85)); gl_FragColor = vec4(applyAsleep(c), 0.93);
        #include <tonemapping_fragment>
        #include <colorspace_fragment>
        #include <fog_fragment>
      }` });
  mat.uniforms.uTime = U.uTime; mat.uniforms.uLit = U.uLit; mat.uniforms.uGlobal = U.uGlobal; const m = new THREE.Mesh(geo, mat); m.frustumCulled = false; return m;
}
