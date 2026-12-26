// Written by unity/tools/translate from src/shaders.js. Do not edit: change the browser game and run the tool again.
#pragma warning disable
using System;
using Unity.IL2CPP.CompilerServices;

namespace Wisp.Js {
[Il2CppSetOption(Option.NullChecks, false), Il2CppSetOption(Option.ArrayBoundsChecks, false)]
public static class M_shaders {
static readonly Site[] S = new Site[239];
static readonly Lit L0 = new Lit(N.uLit, N.uGlobal, N.uTime, N.uPlayer, N.uLight);
static readonly Lit L1 = new Lit(N.value);
static readonly Lit L2 = new Lit(N.length);
static readonly Lit L3 = new Lit(N.from, N.to, N.wave);
static readonly Lit L4 = new Lit(N.on);
static readonly Lit L5 = new Lit(N.turf, N.sand, N.snow, N.rock, N.dust);
static readonly Lit L6 = new Lit(N.pars, N.color, N.normal);
static readonly Lit L7 = new Lit(N.asleepTop, N.asleepHor, N.awakeTop, N.awakeHor);
static readonly Lit L8 = new Lit(N.uSeaFrom, N.uSeaTo, N.uSeaWave, N.uSeasonOn);
static readonly Lit L9 = new Lit(N.name, N.map, N.color, N.emissive, N.side, N.transparent, N.opacity, N.vertexColors);
static readonly Lit L10 = new Lit(N.side, N.depthWrite, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L11 = new Lit(N.uGlobal, N.uTime, N.uDim, N.uSunK, N.uSun, N.aTop, N.aHor, N.bTop, N.bHor);
static readonly Lit L12 = new Lit(N.transparent, N.depthWrite, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L13 = new Lit(N.uGlobal, N.uTime, N.uDim, N.aCol, N.bCol, N.aSh, N.bSh);
static readonly Lit L14 = new Lit(N.side, N.fog, N.lights, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L15 = new Lit(N.uW, N.uGold, N.uTone);
static readonly Lit L16 = new Lit(N.n, N.x, N.z);
static readonly Lit L17 = new Lit(N.transparent, N.fog, N.uniforms, N.vertexShader, N.fragmentShader);
static readonly Lit L18 = new Lit(N.uR);
static readonly Lit L19 = new Lit(N.uR, N.uSeaT, N.uSw, N.uSa);
public static double MAX_LIT_2;
public static Val U_3;
public static string LIT_PARS_4;
public static Val SEASON_5;
public static string SEASON_PARS_6;
public static Val DETAIL_8;
public static Val noiseTex_11;
public static string NOISE3_13;
public static string SOFT_14;
public static string EDGE_15;
public static string BUMP_18;
public static string CELL_19;
public static Val GROUND_20;
public static Val CLIFF_21;
public static string HIDE_24;
public static Val SKY_27;
public static double PATCH_30;
public static Val bladeP_31;
public static Val bladeI_32;
public static Val WAVES_37;
static Val patchLit_16_c; public static Val patchLit_16_v { get { if (!J.NN(patchLit_16_c)) patchLit_16_c = J.F1((_, a0) => patchLit_16(a0)); return patchLit_16_c; } }
internal static bool begun;
// As before the first start: nothing of the last one is held on to.
public static void Again() { begun = false; MAX_LIT_2 = default(double); U_3 = default(Val); LIT_PARS_4 = default(string); SEASON_5 = default(Val); SEASON_PARS_6 = default(string); DETAIL_8 = default(Val); noiseTex_11 = default(Val); NOISE3_13 = default(string); SOFT_14 = default(string); EDGE_15 = default(string); BUMP_18 = default(string); CELL_19 = default(string); GROUND_20 = default(Val); CLIFF_21 = default(Val); HIDE_24 = default(string); SKY_27 = default(Val); PATCH_30 = default(double); bladeP_31 = default(Val); bladeI_32 = default(Val); WAVES_37 = default(Val); }
public static void Init() { if (begun) return; begun = true;
Main();
}
static Val Main() { Val self = default(Val);
MAX_LIT_2 = 10d;
U_3 = J.O(L0, J.O(L1, Lib.Array_from(J.O(L2, MAX_LIT_2), J.F0((_1) => (Val)new Three.Vector4(0d, (-9999d), 0d, 0d)))), J.O(L1, 0d), J.O(L1, 0d), J.O(L1, (Val)new Three.Vector3()), J.O(L1, 0.86d));
LIT_PARS_4 = string.Concat(new string[] { "\nuniform vec4 uLit[", J.S(MAX_LIT_2), "];\nuniform float uGlobal;\nvarying vec3 vWPos;\nvec3 applyAsleep(vec3 c) {\n  float lit = uGlobal;\n  for (int i = 0; i < ", J.S(MAX_LIT_2), "; i++) {\n    float d = distance(vWPos, uLit[i].xyz);\n    float r = uLit[i].w;\n    lit = max(lit, 1.0 - smoothstep(r * 0.78, r, d));\n  }\n  float g = dot(c, vec3(0.299, 0.587, 0.114));\n  vec3 grey = vec3(g) * vec3(0.74, 0.84, 1.06) * 0.95 + vec3(0.012, 0.016, 0.03);\n  return mix(grey, c, lit);\n}" });
SEASON_5 = J.O(L3, J.O(L1, (Val)new Three.Vector4(1d, 1d, 1d, 0d)), J.O(L1, (Val)new Three.Vector4(1d, 1d, 1d, 0d)), J.O(L1, (Val)new Three.Vector3(0d, 0d, 1000000000d)));
SEASON_PARS_6 = "\nuniform vec4 uSeaFrom, uSeaTo; uniform vec3 uSeaWave; uniform float uSeasonOn;\nvec3 seasonTint(vec3 c) {\n  if (uSeasonOn < 0.5) return c;\n  float d = distance(vWPos.xz, uSeaWave.xy);\n  vec4 s = mix(uSeaTo, uSeaFrom, smoothstep(uSeaWave.z - 10.0, uSeaWave.z, d));\n  float l = dot(c, vec3(0.299, 0.587, 0.114));\n  return mix(c, s.rgb * (0.62 + 0.9 * l), s.a);\n}";
DETAIL_8 = J.O(L4, true);
noiseTex_11 = Val.Null;
NOISE3_13 = "\nuniform sampler3D uNoise;\nfloat h31(vec3 p) { p = fract(p * vec3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return fract((p.x + p.y) * p.z); }\nfloat vn(vec3 p) { vec3 i = floor(p), f = p - i; return textureLod(uNoise, (i + f * f * (3.0 - 2.0 * f) + 0.5) / 32.0, 0.0).r; }\nfloat fb(vec3 p) { return vn(p) * 0.55 + vn(p * 2.1 + 7.0) * 0.28 + vn(p * 4.3 + 3.0) * 0.17; }";
SOFT_14 = "\n  if (vSoft.w > 1.5) { vec3 q = vSoft.xyz, c = diffuseColor.rgb; float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), sat = (mx - mn) / max(mx, 0.001);\n    float wood = smoothstep(0.42, 0.62, sat) * step(c.b, c.g) * smoothstep(1.25, 1.55, c.r / max(c.g, 0.001)) * (1.0 - smoothstep(0.42, 0.6, mx)) * (1.0 - smoothstep(3.2, 5.0, c.r / max(c.g, 0.001))), stone = (1.0 - smoothstep(0.22, 0.45, sat)) * (1.0 - smoothstep(0.6, 0.85, mx));\n    float g1 = vn(vec3(q.x * 7.0, q.y * 0.55, q.z * 7.0)), g2 = vn(vec3(q.x * 22.0, q.y * 1.3, q.z * 22.0)), far = 1.0 - smoothstep(18.0, 60.0, length(vWPos - cameraPosition));\n    float w = 0.72 + 0.42 * g1 + (0.26 * g2 - 0.13) * far, a = fb(q * 0.9 + 5.0), sp = vn(q * 9.0);\n    diffuseColor.rgb *= mix(mix(0.88 + 0.24 * a, 0.68 + 0.58 * a + (sp - 0.5) * 0.24 * far, stone), w, wood);\n    if (vSoft.w > 4.5) { // stacked hay: thin straws lying every way, in sagging layers\n      float y = q.y + (fb(q * 0.6) - 0.5) * 0.9, lay = fract(y / 1.5), t = atan(q.x, q.z) * length(q.xz), r1 = vn(vec3(t * 2.2, y * 24.0, 1.0)), r2 = vn(vec3(t * 5.0 + y * 7.0, y * 13.0 - t * 2.0, 6.0)); diffuseColor.rgb *= (0.5 + 0.55 * r1 + 0.4 * r2) * mix(0.6, 1.0, smoothstep(0.0, 0.14, min(lay, 1.0 - lay))) * (0.85 + 0.3 * a); }\n    else if (vSoft.w > 3.5) { // paving: rings of flagstones\n      float R = length(q.xz), rr = R / 1.35 + (vn(q * 1.7) - 0.5) * 0.1, ring = floor(rr), n = max(1.0, floor(ring * 4.6)), u = (atan(q.x, q.z) / 6.2832 + 0.5) * n + h31(vec3(ring, 2.0, 1.0)), f = fract(u), y = fract(rr), id = h31(vec3(mod(floor(u), n), ring, 7.0));\n      float j = min(n > 1.5 ? min(f, 1.0 - f) * 6.2832 * R / n : 9.0, min(y, 1.0 - y) * 1.35); diffuseColor.rgb *= mix(0.45, 0.8 + 0.4 * id, smoothstep(0.025, 0.1, j)) * (0.9 + 0.2 * a); }\n    else if (vSoft.w > 2.5) { // laid stone: courses of blocks, each its own shade, with dark joints between them\n      float R = length(q.xz), n = max(6.0, floor(R * 1.2566) * 4.0), row = floor(q.y / 0.62), u = (atan(q.x, q.z) / 6.2832 + 0.5) * n + 0.5 * mod(row, 2.0) + (vn(q * 2.2) - 0.5) * 0.12, f = fract(u), y = fract(q.y / 0.62 + (vn(q * 2.0 + 9.0) - 0.5) * 0.12), id = h31(vec3(mod(floor(u), n), row, 4.0));\n      float j = min(min(f, 1.0 - f) * 1.25, min(y, 1.0 - y) * 0.62), k = smoothstep(0.02, 0.075, j); diffuseColor.rgb *= mix(0.42, 0.82 + 0.38 * id + 0.1 * y, k); } }";
EDGE_15 = "\n  #if defined(LAMBERT) || defined(STANDARD)\n    if (vSoft.w > 1.5) { vec3 vd = normalize(vViewPosition); float e = pow(1.0 - clamp(dot(normal, vd), 0.0, 1.0), 3.0) * (0.35 + 0.65 * clamp(dot(normal, (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz) + 0.4, 0.0, 1.0)); gl_FragColor.rgb += (gl_FragColor.rgb * 0.7 + 0.02) * e; }\n  #endif\n";
BUMP_18 = "if (gFade > 0.01) { vec2 p = vWPos.xz; float e = 0.05, h0 = gh(p); vec2 g = vec2(gh(p + vec2(e, 0.0)) - h0, gh(p + vec2(0.0, e)) - h0) / e; normal = normalize(normal - (viewMatrix * vec4(g.x, 0.0, g.y, 0.0)).xyz * gFade); }";
CELL_19 = "\nfloat gFade; vec3 cell(vec2 p) { vec2 i = floor(p), f = fract(p); float a = 9.0, b = 9.0, id = 0.0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { vec2 g = vec2(float(x), float(y)); vec2 o = vec2(h31(vec3(i + g, 3.0)), h31(vec3(i + g, 9.0))); float d = length(g + o - f); if (d < a) { b = a; a = d; id = o.x; } else if (d < b) b = d; } return vec3(a, b - a, id); }";
GROUND_20 = J.O(L5, J.A("\n  float gFade, gEarth;\n  vec3 stones(vec2 p) { vec2 i = floor(p), f = fract(p); float best = 9.0, id = 0.0; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { vec2 g = vec2(float(x), float(y)); float r = h31(vec3(i + g, 3.0)), q = h31(vec3(i + g, 9.0)); float d = length(g + vec2(r, q) - f) / (0.16 + 0.3 * h31(vec3(i + g, 5.0))); if (d < best) { best = d; id = r; } } return vec3(best, id, 0.0); }\n  float gh(vec2 p) { vec3 s = stones(p * 1.5); float st = step(0.8, s.y) * (1.0 - smoothstep(0.35, 1.0, s.x)); return (fb(vec3(p * 2.6, 1.0)) * 0.12 + st * 0.13) * gEarth + fb(vec3(p * 1.3, 4.0)) * 0.05; }", "{ vec2 p = vWPos.xz; float d = distance(vWPos, cameraPosition); gFade = 1.0 - smoothstep(25.0, 70.0, d);\n    gEarth = smoothstep(1.02, 1.2, diffuseColor.r / max(0.001, diffuseColor.g));\n    float a = fb(vec3(p * 0.35, 0.0)), b = fb(vec3(p * 1.9, 2.0)), c = vn(vec3(p * 9.0, 5.0));\n    diffuseColor.rgb *= mix(1.0, 0.68 + a * 0.38 + (b - 0.5) * 0.4 + (c - 0.5) * 0.16 * gFade, 0.55 + 0.45 * gEarth);\n    diffuseColor.rgb = mix(diffuseColor.rgb, diffuseColor.rgb * vec3(0.72, 0.6, 0.52), gEarth * smoothstep(0.5, 0.68, b) * 0.7);\n    vec3 s = stones(p * 1.5); float st = step(0.8, s.y) * (1.0 - smoothstep(0.75, 0.95, s.x)) * gEarth * gFade; diffuseColor.rgb = mix(diffuseColor.rgb, vec3(0.42, 0.35, 0.28) * (0.35 + s.y * 0.7), st * 0.8); }", "if (gFade > 0.01) { vec2 p = vWPos.xz; float e = 0.05, h0 = gh(p); vec2 g = vec2(gh(p + vec2(e, 0.0)) - h0, gh(p + vec2(0.0, e)) - h0) / e; normal = normalize(normal - (viewMatrix * vec4(g.x, 0.0, g.y, 0.0)).xyz * gFade); }"), J.A((CELL_19 + "\n  float gh(vec2 p) { float w = fb(vec3(p * 0.22, 2.0)), m = smoothstep(0.38, 0.62, vn(vec3(p * 0.13, 6.0))); return (sin((p.x * 0.55 + p.y) * 5.0 + w * 26.0) * 0.5 + 0.5) * 0.045 * m + fb(vec3(p * 1.4, 4.0)) * 0.07; }"), "{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(22.0, 60.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.3, 0.0)), g = vn(vec3(p * 26.0, 5.0)), c = vn(vec3(p * 2.2, 8.0));\n    diffuseColor.rgb *= 0.74 + a * 0.4 + (c - 0.5) * 0.1 + (g - 0.5) * 0.16 * gFade; diffuseColor.rgb = mix(diffuseColor.rgb, diffuseColor.rgb * vec3(0.86, 0.72, 0.62), smoothstep(0.55, 0.75, a) * 0.6);\n    diffuseColor.rgb *= 0.9 + gh(p) * 1.9; }", BUMP_18), J.A((CELL_19 + "\n  float gh(vec2 p) { return fb(vec3(p * 0.55, 1.0)) * 0.42 + fb(vec3(p * vec2(1.2, 3.4), 4.0)) * 0.055; }"), "{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(26.0, 75.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.55, 1.0)), l = dot(diffuseColor.rgb, vec3(0.333));\n    diffuseColor.rgb *= mix(vec3(0.6, 0.72, 0.9), vec3(0.98, 0.98, 0.97), smoothstep(0.3, 0.68, a)); vec3 vd = normalize(vWPos - cameraPosition);\n    float k = h31(vec3(floor(p * 11.0), 2.0)), s = step(0.975, k) * pow(0.5 + 0.5 * sin(k * 900.0 + dot(vd, vec3(31.0, 17.0, 23.0))), 6.0); vec2 q = fract(p * 11.0) - 0.5; diffuseColor.rgb += vec3(1.1) * s * smoothstep(0.16, 0.0, dot(q, q) * 3.0) * smoothstep(0.35, 0.7, l) * (1.0 - smoothstep(8.0, 24.0, distance(vWPos, cameraPosition))); }", BUMP_18), J.A((CELL_19 + "\n  float gh(vec2 p) { vec2 w = p + (vec2(vn(vec3(p * 0.7, 1.0)), vn(vec3(p * 0.7, 7.0))) - 0.5) * 1.6; vec3 c = cell(w * 0.34); return smoothstep(0.0, 0.1, c.y) * 0.13 + fb(vec3(p * 1.5, 4.0)) * 0.16 + c.z * 0.05; }"), "{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(25.0, 70.0, distance(vWPos, cameraPosition)); vec2 w = p + (vec2(vn(vec3(p * 0.7, 1.0)), vn(vec3(p * 0.7, 7.0))) - 0.5) * 1.6; vec3 c = cell(w * 0.34); float a = fb(vec3(p * 0.5, 0.0)), g = vn(vec3(p * 13.0, 5.0));\n    diffuseColor.rgb *= (0.68 + a * 0.5 + (c.z - 0.5) * 0.2 + (g - 0.5) * 0.2 * gFade) * mix(0.55, 1.0, smoothstep(0.0, 0.07 + 0.05 * a, c.y)); }", BUMP_18), J.A((CELL_19 + "\n  float pit(vec2 p) { vec3 c = cell(p); float r = 0.16 + 0.26 * c.z, d = c.x / r; return (smoothstep(1.25, 1.0, d) * smoothstep(0.6, 1.0, d) * 0.7 - (1.0 - smoothstep(0.0, 0.95, d))) * r; }\n  float gh(vec2 p) { return pit(p * 0.42) * 0.8 + pit(p * 1.3 + 4.0) * 0.22 + fb(vec3(p * 1.2, 4.0)) * 0.1; }"), "{ vec2 p = vWPos.xz; gFade = 1.0 - smoothstep(28.0, 80.0, distance(vWPos, cameraPosition)); float a = fb(vec3(p * 0.4, 0.0)), g = vn(vec3(p * 19.0, 5.0)); diffuseColor.rgb *= 0.78 + a * 0.36 + (g - 0.5) * 0.14 * gFade + pit(p * 0.42) * 0.9; }", BUMP_18));
CLIFF_21 = J.O(L6, "\nfloat gCliff; float ch(vec3 p) { return fb(p * 1.1) * 0.3 + smoothstep(0.25, 0.75, vn(vec3(p.x * 0.35, p.y * 2.2 + fb(p * 0.8) * 1.6, p.z * 0.35))) * 0.18; }", "{ vec3 p = vWPos;\n    #ifdef FLAT_SHADED\n      float ny = abs(normalize(cross(dFdx(p), dFdy(p))).y);\n    #else\n      float ny = abs(inverseTransformDirection(normalize(vNormal), viewMatrix).y);\n    #endif\n    gCliff = 0.0; if (ny < 0.82) { gCliff = smoothstep(0.78, 0.6, ny + (vn(p * 1.7) - 0.5) * 0.16); float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 2.8 + a * 2.5, p.z * 0.5)), l = dot(diffuseColor.rgb, vec3(0.3, 0.55, 0.15));\n      vec3 stone = mix(vec3(l) * vec3(1.12, 1.0, 0.86), diffuseColor.rgb, 0.22) * mix(0.6, 1.35, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62); diffuseColor.rgb = mix(diffuseColor.rgb, stone, gCliff); } }", "if (gCliff > 0.02) { vec3 p = vWPos; float e = 0.05, h0 = ch(p); vec3 g = vec3(ch(p + vec3(e, 0.0, 0.0)) - h0, ch(p + vec3(0.0, e, 0.0)) - h0, ch(p + vec3(0.0, 0.0, e)) - h0) / e, gv = (viewMatrix * vec4(g, 0.0)).xyz; normal = normalize(normal - (gv - normal * dot(gv, normal)) * gCliff * (1.0 - smoothstep(30.0, 80.0, distance(p, cameraPosition)))); }");
HIDE_24 = "\nuniform float uKind, uGrain; uniform mat3 normalMatrix;\nfloat hh(vec3 p) { if (uKind < 0.5) return fb(p * 2.2) * 0.05 + vn(p * 11.0) * 0.012; if (uKind < 1.5) return smoothstep(0.25, 0.75, vn(p * 2.3)) * 0.1 + sin(p.y * 24.0 + fb(p * 1.3) * 7.0) * 0.009 + fb(p * 7.0) * 0.03;\n  if (uKind < 2.5) { float a = atan(p.x, p.z); return fb(vec3(sin(a) * 9.0, p.y * 1.1, cos(a) * 9.0)) * 0.05 + smoothstep(0.62, 0.85, vn(p * 5.5)) * 0.04; } if (uKind < 3.5) return fb(p * 2.0) * 0.13 + smoothstep(0.45, 0.55, vn(p * 3.2)) * 0.03 + vn(p * 13.0) * 0.012; return vn(vec3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) * 0.006 + fb(p * 1.6) * 0.03; }";
SKY_27 = J.O(L7, (Val)new Three.Color(2765648d), (Val)new Three.Color(8227494d), (Val)new Three.Color(3108822d), (Val)new Three.Color(16767400d));
PATCH_30 = 26d;
bladeP_31 = Val.Null;
bladeI_32 = Val.Null;
WAVES_37 = J.A(J.A(0.17d, 0.11d, 1.3d, 1d), J.A((-0.1d), 0.2d, 1.7d, 0.6d));
return default(Val);
}
public static Val patchSeason_7(Val mat_39) { Val base_40 = default(Val);
_ = patchLit_16(mat_39);
base_40 = J.Get(mat_39, N.onBeforeCompile, ref S[0]);
_ = J.Set(mat_39, N.onBeforeCompile, ref S[9], J.F1((_3, sh_41) => { _ = J.C(base_40, sh_41);
_ = Lib.Object_assign(J.Get(sh_41, N.uniforms, ref S[1]), J.O(L8, J.Get(SEASON_5, N.from, ref S[2]), J.Get(SEASON_5, N.to, ref S[3]), J.Get(SEASON_5, N.wave, ref S[4]), J.O(L1, 1d)));
_ = J.Set(sh_41, N.fragmentShader, ref S[8], J.M(J.M(J.Get(sh_41, N.fragmentShader, ref S[5]), N.replace, ref S[6], "void main() {", (SEASON_PARS_6 + "\nvoid main() {")), N.replace, ref S[7], "#include <color_fragment>", "#include <color_fragment>\ndiffuseColor.rgb = seasonTint(diffuseColor.rgb);"));
return default(Val);
}));
_ = J.Set(mat_39, N.customProgramCacheKey, ref S[10], J.F0((_4) => (Val)("lit-season")));
return mat_39;
}
public static Val shiny_9(Val p5_0) { Val t1 = J.Def(p5_0) ? p5_0 : (Val)J.O0();
Val t2 = J.Get(t1, N.roughness, ref S[11]);
if (!J.Def(t2)) t2 = (Val)(1d);
Val roughness_42 = t2;
Val t3 = J.Get(t1, N.metalness, ref S[12]);
if (!J.Def(t3)) t3 = (Val)(0d);
Val metalness_43 = t3;
Val o_44 = J.Without(t1, N.roughness, N.metalness);
return (J.T(J.Get(DETAIL_8, N.on, ref S[13])) ? (Val)new Three.MeshStandardMaterial((Val)J.O0().Put(N.roughness, roughness_42).Put(N.metalness, metalness_43).Spread(o_44)) : (Val)new Three.MeshLambertMaterial(o_44));
}
public static Val mattModel_10(Val root_45) { Val as_46 = default(Val);
as_46 = Lib.New_Map();
_ = J.M(root_45, N.traverse, ref S[14], J.F1((_7, o_47) => { Val m_48 = J.Get(o_47, N.material, ref S[15]);
if (!J.T((J.NN(out Val t4, m_48) ? J.Get(t4, N.isMeshStandardMaterial, ref S[16]) : default(Val)))) { return default(Val);
}
if (!J.T(J.M(as_46, N.has, ref S[17], m_48))) { _ = J.M(as_46, N.set, ref S[18], m_48, (Val)new Three.MeshLambertMaterial(J.O(L9, J.Get(m_48, N.name, ref S[19]), J.Get(m_48, N.map, ref S[20]), J.Get(m_48, N.color, ref S[21]), J.Get(m_48, N.emissive, ref S[22]), J.Get(m_48, N.side, ref S[23]), J.Get(m_48, N.transparent, ref S[24]), J.Get(m_48, N.opacity, ref S[25]), J.Get(m_48, N.vertexColors, ref S[26]))));
}
_ = J.Set(o_47, N.material, ref S[28], J.M(as_46, N.get, ref S[27], m_48));
return default(Val);
}));
return default(Val);
}
public static Val noise3_12() { if (J.T(noiseTex_11)) { return noiseTex_11;
}
double N_49 = 32d;
Val d_50 = Lib.New_Uint8Array(((N_49 * N_49) * N_49));
double s_51 = 20261d;
{ double i_53 = 0d;
for (; (i_53 < J.Len(d_50)); i_53++) { { _ = (s_51 = (double)((uint)J.I((Lib.Imul(s_51, 1664525d) + 1013904223d)) >> (J.I(0d) & 31)));
_ = J.SetK(d_50, i_53, (double)((uint)J.I(s_51) >> (J.I(24d) & 31)));
} } }
Val t_52 = (noiseTex_11 = (Val)new Three.Data3DTexture(d_50, N_49, N_49, N_49));
_ = J.Set(t_52, N.format, ref S[29], Three.RedFormat);
_ = J.Set(t_52, N.type, ref S[30], Three.UnsignedByteType);
_ = J.Set(t_52, N.minFilter, ref S[32], J.Set(t_52, N.magFilter, ref S[31], Three.LinearFilter));
_ = J.Set(t_52, N.wrapS, ref S[35], J.Set(t_52, N.wrapT, ref S[34], J.Set(t_52, N.wrapR, ref S[33], Three.RepeatWrapping)));
_ = J.Set(t_52, N.unpackAlignment, ref S[36], 1d);
_ = J.Set(t_52, N.needsUpdate, ref S[37], true);
return t_52;
}
public static Val patchLit_16(Val mat_54) { if (J.T(J.Get(J.Get(mat_54, N.userData, ref S[38]), N.litPatched, ref S[39]))) { return mat_54;
}
_ = J.Set(J.Get(mat_54, N.userData, ref S[41]), N.litPatched, ref S[42], true);
_ = J.Set(mat_54, N.onBeforeCompile, ref S[65], J.F1((_10, sh_55) => { _ = J.Set(J.Get(sh_55, N.uniforms, ref S[45]), N.uLit, ref S[46], J.Get(U_3, N.uLit, ref S[44]));
_ = J.Set(J.Get(sh_55, N.uniforms, ref S[49]), N.uGlobal, ref S[50], J.Get(U_3, N.uGlobal, ref S[48]));
_ = J.Set(J.Get(sh_55, N.uniforms, ref S[52]), N.uNoise, ref S[53], J.O(L1, noise3_12()));
_ = J.Set(sh_55, N.vertexShader, ref S[58], J.M(J.M(J.M(J.Get(sh_55, N.vertexShader, ref S[54]), N.replace, ref S[55], "#include <common>", "#include <common>\nvarying vec3 vWPos; attribute vec4 aSoft; varying vec4 vSoft;"), N.replace, ref S[56], "#include <begin_vertex>", "#include <begin_vertex>\nvSoft = aSoft;"), N.replace, ref S[57], "#include <project_vertex>", "#include <project_vertex>\n        { vec4 wp = vec4(transformed, 1.0);\n          #ifdef USE_INSTANCING\n            wp = instanceMatrix * wp;\n          #endif\n          vWPos = (modelMatrix * wp).xyz; }"));
_ = J.Set(sh_55, N.fragmentShader, ref S[64], J.M(J.M(J.M(J.Get(sh_55, N.fragmentShader, ref S[59]), N.replace, ref S[60], "#include <common>", (("#include <common>\nvarying vec4 vSoft;\n" + LIT_PARS_4) + NOISE3_13)), N.replace, ref S[61], "#include <color_fragment>", ("#include <color_fragment>\n" + (J.T(J.Get(DETAIL_8, N.on, ref S[62])) ? SOFT_14 : ""))), N.replace, ref S[63], "#include <tonemapping_fragment>", (EDGE_15 + "gl_FragColor.rgb = applyAsleep(gl_FragColor.rgb);\n#include <tonemapping_fragment>")));
return default(Val);
}));
_ = J.Set(mat_54, N.customProgramCacheKey, ref S[66], J.F0((_11) => (Val)("lit")));
return mat_54;
}
public static Val detailed_17(Val mat_56, string key_57, Val pars_58, Val color_59, Val normal_60) { Val base_61 = default(Val);
Val k0_62 = default(Val);
_ = patchLit_16(mat_56);
base_61 = J.Get(mat_56, N.onBeforeCompile, ref S[67]);
_ = J.Set(mat_56, N.onBeforeCompile, ref S[74], J.F1((_13, sh_63) => { _ = J.C(base_61, sh_63);
if (!J.T(J.Get(DETAIL_8, N.on, ref S[68]))) { return default(Val);
}
_ = J.Set(sh_63, N.fragmentShader, ref S[73], J.M(J.M(J.M(J.Get(sh_63, N.fragmentShader, ref S[69]), N.replace, ref S[70], "void main() {", (J.S(pars_58) + "\nvoid main() {")), N.replace, ref S[71], "#include <color_fragment>", ("#include <color_fragment>\n" + J.S(color_59))), N.replace, ref S[72], "#include <normal_fragment_maps>", ("#include <normal_fragment_maps>\n" + J.S(normal_60))));
return default(Val);
}));
k0_62 = J.M(mat_56, N.customProgramCacheKey, ref S[75]);
_ = J.Set(mat_56, N.customProgramCacheKey, ref S[77], J.F0((_14) => (J.T(J.Get(DETAIL_8, N.on, ref S[76])) ? (Val)(((J.S(k0_62) + "-") + key_57)) : k0_62)));
return mat_56;
}
public static Val patchGround_22(Val mat_64, Val p15_1) { Val kind_65 = J.Def(p15_1) ? p15_1 : (Val)("turf");
Val t9 = J.GetK(GROUND_20, kind_65);
Val a_66 = J.At(t9, 0d);
Val b_67 = J.At(t9, 1d);
Val c_68 = J.At(t9, 2d);
return detailed_17(mat_64, ("ground-" + J.S(kind_65)), J.Add(a_66, J.Get(CLIFF_21, N.pars, ref S[78])), J.Add(b_67, J.Get(CLIFF_21, N.color, ref S[79])), J.Add(c_68, J.Get(CLIFF_21, N.normal, ref S[80])));
}
public static Val patchRock_23(Val mat_69, bool tint_70, bool tall_71) => detailed_17(mat_69, (tall_71 ? "rockV" : (tint_70 ? "rockT" : "rock")), (Val)((tall_71 ? "\nfloat rh(vec3 p) { return fb(p * vec3(1.4, 0.4, 1.4)) * 0.3 + fb(p * 4.0) * 0.08 + smoothstep(0.3, 0.7, vn(vec3(p.x * 0.4, p.y * 1.7, p.z * 0.4))) * 0.12; }" : "\nfloat rh(vec3 p) { float w = fb(p * 0.8) * 1.6; return fb(p * 1.1) * 0.34 + fb(p * 4.0) * 0.07 + smoothstep(0.25, 0.75, vn(vec3(p.x * 0.35, p.y * 2.4 + w, p.z * 0.35))) * 0.16; }")), (Val)((tall_71 ? "{ vec3 p = vWPos; float a = fb(p * vec3(1.3, 0.3, 1.3)), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 2.0 + a * 2.0, p.z * 0.5)); diffuseColor.rgb *= mix(0.78, 1.16, smoothstep(0.3, 0.7, a)) * mix(0.76, 1.14, smoothstep(0.32, 0.68, s)) * (0.7 + b * 0.6); }" : (tint_70 ? "{ vec3 p = vWPos; float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5)); diffuseColor.rgb *= mix(0.62, 1.32, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62); }" : "{ vec3 p = vWPos; float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(vec3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5));\n    vec3 stone = mix(vec3(0.27, 0.25, 0.27), vec3(0.52, 0.47, 0.42), smoothstep(0.3, 0.7, s)) * (0.72 + b * 0.55); float l = dot(diffuseColor.rgb, vec3(0.333)); diffuseColor.rgb = stone * mix(0.85, 1.15, smoothstep(0.05, 0.4, l)); }"))), (Val)(string.Concat("{ vec3 p = vWPos; float e = 0.04, h0 = rh(p); vec3 g = vec3(rh(p + vec3(e, 0.0, 0.0)) - h0, rh(p + vec3(0.0, e, 0.0)) - h0, rh(p + vec3(0.0, 0.0, e)) - h0) / e;\n    vec3 wn = inverseTransformDirection(normal, viewMatrix); float up = wn.y; wn = normalize(wn - (g - wn * dot(g, wn)) * (1.0 - smoothstep(30.0, 80.0, distance(p, cameraPosition)))); normal = normalize((viewMatrix * vec4(wn, 0.0)).xyz);\n    ", (tint_70 ? "" : "float m = smoothstep(0.35, 0.62, up * 0.75 + (fb(p * 1.3) - 0.5) * 0.9); diffuseColor.rgb = mix(diffuseColor.rgb, vec3(0.24, 0.29, 0.09) * (0.6 + fb(p * 6.0) * 0.9), m * 0.85);"), " }")));
public static Val patchHide_25(Val mat_72, Val p17_1, Val p17_2) { Val kind_73 = J.Def(p17_1) ? p17_1 : (Val)(0d);
Val grain_74 = J.Def(p17_2) ? p17_2 : (Val)(1d);
Val base_75 = default(Val);
_ = patchLit_16(mat_72);
base_75 = J.Get(mat_72, N.onBeforeCompile, ref S[81]);
_ = J.Set(mat_72, N.onBeforeCompile, ref S[100], J.F1((_18, sh_76) => { _ = J.C(base_75, sh_76);
if (!J.T(J.Get(DETAIL_8, N.on, ref S[82]))) { return default(Val);
}
_ = J.Set(J.Get(sh_76, N.uniforms, ref S[84]), N.uKind, ref S[85], J.O(L1, kind_73));
_ = J.Set(J.Get(sh_76, N.uniforms, ref S[87]), N.uGrain, ref S[88], J.O(L1, grain_74));
_ = J.Set(sh_76, N.vertexShader, ref S[92], J.M(J.M(J.Get(sh_76, N.vertexShader, ref S[89]), N.replace, ref S[90], "#include <common>", "#include <common>\nvarying vec3 vObj;"), N.replace, ref S[91], "#include <begin_vertex>", "#include <begin_vertex>\nvObj = position;"));
_ = J.Set(sh_76, N.fragmentShader, ref S[99], J.M(J.M(J.M(J.M(J.M(J.Get(sh_76, N.fragmentShader, ref S[93]), N.replace, ref S[94], "void main() {", (("varying vec3 vObj;" + HIDE_24) + "\nvoid main() {")), N.replace, ref S[95], "#include <color_fragment>", "#include <color_fragment>\n      { vec3 p = vObj * uGrain; float a = fb(p * 1.1 + 3.0), b = fb(p * 4.0), c = vn(p * 15.0), far = 1.0 - smoothstep(12.0, 45.0, length(vWPos - cameraPosition)); float l = max(diffuseColor.r, max(diffuseColor.g, diffuseColor.b)), k;\n        if (uKind < 0.5) k = 0.8 + 0.26 * a + (b - 0.5) * 0.3 + (c - 0.5) * 0.1 * far; else if (uKind < 1.5) k = 0.72 + 0.4 * a + (b - 0.5) * 0.42 + 0.05 * sin(p.y * 24.0 + fb(p * 1.3) * 7.0) + (c - 0.5) * 0.14 * far; else if (uKind < 2.5) { float t = atan(p.x, p.z); k = 0.74 + 0.36 * a + (fb(vec3(sin(t) * 9.0, p.y * 1.1, cos(t) * 9.0)) - 0.5) * 0.55 + (c - 0.5) * 0.08 * far; } else if (uKind < 3.5) k = 0.66 + 0.44 * a + (b - 0.5) * 0.5 + (c - 0.5) * 0.2 * far; else k = 0.7 + 0.42 * a + (vn(vec3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) - 0.5) * 0.16 * far;\n        diffuseColor.rgb *= mix(1.0, k, smoothstep(0.02, 0.12, l)); }"), N.replace, ref S[96], "#include <normal_fragment_maps>", "#include <normal_fragment_maps>\n      { float far = 1.0 - smoothstep(14.0, 40.0, length(vWPos - cameraPosition)); if (far > 0.01) { vec3 p = vObj * uGrain; float e = 0.02, h0 = hh(p); vec3 g = vec3(hh(p + vec3(e, 0.0, 0.0)) - h0, hh(p + vec3(0.0, e, 0.0)) - h0, hh(p + vec3(0.0, 0.0, e)) - h0) / e, gv = normalMatrix * g * (length(normalize(normalMatrix[0])) / max(length(normalMatrix[0]), 1e-4)); normal = normalize(normal - (gv - normal * dot(gv, normal)) * far); } }"), N.replace, ref S[97], "#include <tonemapping_fragment>", "#include <tonemapping_fragment>"), N.replace, ref S[98], "gl_FragColor.rgb = applyAsleep", "{ float e = pow(1.0 - clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0), 3.0) * (0.35 + 0.65 * clamp(dot(normal, (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz) + 0.4, 0.0, 1.0)); gl_FragColor.rgb += gl_FragColor.rgb * e * 0.8; }\ngl_FragColor.rgb = applyAsleep"));
return default(Val);
}));
_ = J.Set(mat_72, N.customProgramCacheKey, ref S[102], J.F0((_19) => (Val)((J.T(J.Get(DETAIL_8, N.on, ref S[101])) ? "lit-hide" : "lit"))));
return mat_72;
}
public static Val patchTree_26(Val root_77) { _ = J.M(root_77, N.traverse, ref S[103], J.F1((_21, o_78) => { if (J.T(J.Get(o_78, N.isMesh, ref S[104]))) { _ = J.M((J.T(Lib.Array_isArray(J.Get(o_78, N.material, ref S[105]))) ? J.Get(o_78, N.material, ref S[106]) : J.A(J.Get(o_78, N.material, ref S[107]))), N.forEach, ref S[108], patchLit_16_v);
}
return default(Val);
}));
return root_77;
}
public static Val makeSky_28(Val sunDir_79) { Val mat_80 = (Val)new Three.ShaderMaterial(J.O(L10, Three.BackSide, false, false, J.O(L11, J.Get(U_3, N.uGlobal, ref S[109]), J.Get(U_3, N.uTime, ref S[110]), J.O(L1, 1d), J.O(L1, 1d), J.O(L1, J.M(J.M(sunDir_79, N.clone, ref S[111]), N.normalize, ref S[112])), J.O(L1, J.Get(SKY_27, N.asleepTop, ref S[113])), J.O(L1, J.Get(SKY_27, N.asleepHor, ref S[114])), J.O(L1, J.Get(SKY_27, N.awakeTop, ref S[115])), J.O(L1, J.Get(SKY_27, N.awakeHor, ref S[116]))), "varying vec3 vDir; void main(){ vDir = normalize(position); vec4 p = projectionMatrix * mat4(mat3(modelViewMatrix)) * vec4(position,1.0); gl_Position = p.xyww; }", "\n      uniform float uGlobal, uTime, uDim, uSunK; uniform vec3 uSun, aTop, aHor, bTop, bHor; varying vec3 vDir;\n      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }\n      void main(){\n        vec3 d = normalize(vDir);\n        float h = clamp(d.y, -0.25, 1.0);\n        float t = pow(smoothstep(-0.12, 0.85, h), 0.55);\n        vec3 a = mix(aHor, aTop, t), b = mix(bHor, bTop, t);\n        // warm band near the horizon when awake\n        b += vec3(1.0, 0.45, 0.25) * 0.35 * exp(-abs(h) * 7.0);\n        vec3 c = mix(a, b, uGlobal);\n        float s = max(dot(d, uSun), 0.0);\n        vec3 sunC = mix(vec3(0.75,0.8,0.95), vec3(1.0,0.86,0.6), uGlobal);\n        c += sunC * (pow(s, 600.0) * 1.2 * uSunK + pow(s, 14.0) * mix(0.18, 0.5, uGlobal) * (0.4 + 0.6 * uSunK)); // the sun's glow (the disc itself is drawn by backdrop.js)\n        // thin, wind-drawn cloud high up\n        if (d.y > 0.02) { vec2 q = d.xz / (d.y + 0.18) * vec2(1.1, 2.3) + uTime * 0.004; float f = 0.0, a2 = 0.5; for (int i = 0; i < 5; i++) { vec2 ii = floor(q), ff = fract(q); ff = ff * ff * (3.0 - 2.0 * ff);\n            f += a2 * mix(mix(hash(ii), hash(ii + vec2(1, 0)), ff.x), mix(hash(ii + vec2(0, 1)), hash(ii + vec2(1, 1)), ff.x), ff.y); q = mat2(1.6, 1.2, -1.2, 1.6) * q + 3.1; a2 *= 0.5; }\n          float cl = smoothstep(0.48, 0.78, f) * smoothstep(0.02, 0.25, d.y); c = mix(c, mix(aHor * 1.05, mix(bHor, vec3(1.0, 0.95, 0.9), 0.55) * 1.1, uGlobal), cl * mix(0.35, 0.7, uGlobal)); }\n        // faint stars while the world sleeps\n        vec2 sp = floor(d.xz / max(d.y, 0.05) * 60.0);\n        float st = step(0.9965, hash(sp)) * smoothstep(0.1, 0.5, d.y) * (0.5 + 0.5 * sin(uTime * 2.0 + hash(sp + 3.0) * 20.0));\n        c += vec3(st) * (1.0 - uGlobal) * 0.7;\n        gl_FragColor = vec4(c * uDim, 1.0);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n      }"));
Val m_81 = (Val)new Three.Mesh((Val)new Three.SphereGeometry(1d, 32d, 16d), mat_80);
_ = J.Set(m_81, N.frustumCulled, ref S[117], false);
_ = J.Set(m_81, N.renderOrder, ref S[118], (-10d));
return m_81;
}
public static Val makeCloudSea_29() { Val mat_82 = (Val)new Three.ShaderMaterial(J.O(L12, true, false, false, J.O(L13, J.Get(U_3, N.uGlobal, ref S[119]), J.Get(U_3, N.uTime, ref S[120]), J.O(L1, 1d), J.O(L1, (Val)new Three.Color(8884909d)), J.O(L1, (Val)new Three.Color(16773340d)), J.O(L1, (Val)new Three.Color(3818851d)), J.O(L1, (Val)new Three.Color(15247756d))), "varying vec3 vW; void main(){ vec4 w = modelMatrix * vec4(position,1.0); vW = w.xyz; gl_Position = projectionMatrix * viewMatrix * w; }", "\n      uniform float uGlobal, uTime, uDim; uniform vec3 aCol, bCol, aSh, bSh; varying vec3 vW;\n      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }\n      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);\n        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }\n      float fbm(vec2 p){ float v = 0.0, a = 0.5; for(int i=0;i<4;i++){ v += a*noise(p); p = p*2.03 + 7.1; a *= 0.5; } return v; }\n      void main(){\n        vec2 p = vW.xz * 0.012 + vec2(uTime * 0.006, uTime * 0.003);\n        float n = fbm(p) * 0.65 + fbm(p * 2.7 - uTime * 0.004) * 0.35;\n        float puff = smoothstep(0.32, 0.72, n);\n        vec3 c = mix(mix(aSh, bSh, uGlobal), mix(aCol, bCol, uGlobal), puff);\n        float dist = length(vW.xz - cameraPosition.xz);\n        float a = mix(0.82, 1.0, puff) * (1.0 - smoothstep(500.0, 900.0, dist));\n        gl_FragColor = vec4(c * uDim, a);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n      }"));
Val m_83 = (Val)new Three.Mesh(J.M((Val)new Three.PlaneGeometry(2000d, 2000d), N.rotateX, ref S[121], ((-Math.PI) / 2d)), mat_82);
_ = J.Set(J.Get(m_83, N.position, ref S[123]), N.y, ref S[124], (-55d));
_ = J.Set(m_83, N.renderOrder, ref S[125], (-5d));
return m_83;
}
public static Val patch_33(Val blades_84) { Val t13 = blades_84;
Val n_85 = J.Get(t13, N.n, ref S[126]);
Val inst_86 = J.Get(t13, N.inst, ref S[127]);
Val lo_87 = J.Get(t13, N.lo, ref S[128]);
Val hi_88 = J.Get(t13, N.hi, ref S[129]);
Val geo_89 = (Val)new Three.InstancedBufferGeometry();
_ = J.M(geo_89, N.setAttribute, ref S[130], "position", (J.NN(bladeP_31) ? bladeP_31 : (bladeP_31 = (Val)new Three.BufferAttribute(Lib.New_Float32Array(J.A((-1d), 0d, 0d, 1d, 0d, 0d, (-0.7d), 0.5d, 0d, 0.7d, 0.5d, 0d, 0d, 1d, 0d)), 3d))));
_ = J.M(geo_89, N.setIndex, ref S[131], (J.NN(bladeI_32) ? bladeI_32 : (bladeI_32 = (Val)new Three.BufferAttribute(Lib.New_Uint16Array(J.A(0d, 1d, 2d, 1d, 3d, 2d, 2d, 3d, 4d)), 1d))));
Val buf_90 = (Val)new Three.InstancedInterleavedBuffer(inst_86, 8d);
_ = J.M(geo_89, N.setAttribute, ref S[132], "aRoot", (Val)new Three.InterleavedBufferAttribute(buf_90, 3d, 0d));
_ = J.M(geo_89, N.setAttribute, ref S[133], "aAH", (Val)new Three.InterleavedBufferAttribute(buf_90, 2d, 3d));
_ = J.M(geo_89, N.setAttribute, ref S[134], "aCol", (Val)new Three.InterleavedBufferAttribute(buf_90, 3d, 5d));
_ = J.Set(geo_89, N.instanceCount, ref S[135], n_85);
_ = J.Set(geo_89, N.boundingBox, ref S[136], (Val)new Three.Box3((Val)new Three.Vector3(J.A0().AddAll(lo_87)), (Val)new Three.Vector3(J.A0().AddAll(hi_88))));
_ = J.Set(geo_89, N.boundingSphere, ref S[139], J.M(J.Get(geo_89, N.boundingBox, ref S[137]), N.getBoundingSphere, ref S[138], (Val)new Three.Sphere()));
_ = J.Set(J.Tmp(out Val t14, J.Get(geo_89, N.boundingSphere, ref S[140])), N.radius, ref S[142], J.Add(J.Get(t14, N.radius, ref S[141]), (Val)(0.6d)));
_ = J.M(buf_90, N.onUpload, ref S[143], J.F0((self25) => { _ = J.Set(self25, N.array, ref S[144], Val.Null);
return default(Val);
}));
return geo_89;
}
public static Val thinGrass_34(Val g_91, Val pos_92) { Val t15 = J.Get(J.Get(g_91, N.userData, ref S[145]), N.thin, ref S[146]);
Val near_93 = J.At(t15, 0d);
Val far_94 = J.At(t15, 1d);
Val least_95 = J.At(t15, 2d);
{ Arr t16 = J.It(J.Get(g_91, N.children, ref S[147])); for (int it16 = 0; it16 < t16.n; it16++) { Val m_96 = t16.a[it16];
{ double d_97 = Lib.Hypot((J.Xn(pos_92, ref S[148]) - J.Xn(J.Get(m_96, N.userData, ref S[149]), ref S[150])), (J.Zn(pos_92, ref S[151]) - J.Zn(J.Get(m_96, N.userData, ref S[152]), ref S[153])));
double k_98 = Lib.Min(1d, Lib.Max(0d, ((d_97 - J.N(near_93)) / (J.N(far_94) - J.N(near_93)))));
_ = J.Set(J.Get(m_96, N.geometry, ref S[157]), N.instanceCount, ref S[158], Math.Ceiling((J.N(J.Get(J.Get(m_96, N.userData, ref S[155]), N.n, ref S[156])) * (1d - ((1d - J.N(least_95)) * k_98)))));
} } }
return default(Val);
}
public static Val makeGrass_35(Val blades_99, Val p27_1) { Val quality_100 = J.Def(p27_1) ? p27_1 : (Val)(1d);
Val mat_101 = (Val)new Three.ShaderMaterial(J.O(L14, Three.DoubleSide, true, true, Three.UniformsUtils.merge(J.A(J.Get(Three.UniformsLib, N.fog, ref S[159]), J.Get(Three.UniformsLib, N.lights, ref S[160]), J.O(L15, J.O(L1, 0.066d), J.O(L1, 0.3d), J.O(L1, 1d)))), "\n      attribute vec3 aRoot; attribute vec2 aAH; attribute vec3 aCol;\n      uniform float uTime, uW; uniform vec3 uPlayer;\n      varying vec3 vWPos; varying vec3 vCol; varying float vT;\n      #include <common>\n      #include <shadowmap_pars_vertex>\n      #include <fog_pars_vertex>\n      void main(){\n        float t = position.y, ang = aAH.x, h = aAH.y;\n        vec3 p = aRoot;\n        vec2 dir = vec2(cos(ang), sin(ang));\n        p.xz += dir * position.x * uW * (1.0 + 0.9 * smoothstep(22.0, 80.0, distance(p.xz, uPlayer.xz))) * (1.0 - t * 0.15);\n        p.xz += vec2(-dir.y, dir.x) * t * t * h * 0.38; // blades lean, each its own way\n        p.y += t * h;\n        float sway = sin(uTime * 1.8 + p.x * 0.35 + p.z * 0.28 + ang * 3.0) * 0.16 + sin(uTime * 0.7 + p.x * 0.07 - p.z * 0.05) * 0.22;\n        p.xz += vec2(0.85, 0.35) * sway * t * t * h;\n        vec2 d = p.xz - uPlayer.xz; float pd = length(d);\n        float push = (1.0 - smoothstep(0.2, 1.7, pd)) * t * step(abs(aRoot.y - uPlayer.y), 1.5);\n        p.xz += (d / max(pd, 0.001)) * push * 0.6; p.y -= push * 0.35 * h;\n        vWPos = p; vCol = aCol * (0.88 + 0.24 * fract(ang * 7.31)); vT = t;\n        vec4 mvPosition = viewMatrix * vec4(p, 1.0);\n        gl_Position = projectionMatrix * mvPosition;\n        vec3 transformedNormal = (viewMatrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz; vec4 worldPosition = vec4(p, 1.0);\n        #include <shadowmap_vertex>\n        #include <fog_vertex>\n      }", string.Concat(new string[] { "\n      #include <common>\n      #include <packing>\n      #include <lights_pars_begin>\n      #include <shadowmap_pars_fragment>\n      #include <shadowmask_pars_fragment>\n      varying vec3 vCol; varying float vT; uniform float uLight, uGold, uTone;\n      ", LIT_PARS_4, "\n      ", SEASON_PARS_6, "\n      #include <fog_pars_fragment>\n      void main(){\n        vec3 c = seasonTint((vCol * mix(0.5, 1.24, vT) + vec3(0.07, 0.06, 0.0) * vT * vT) * uLight);\n        c = mix(c, mix(vec3(dot(c, vec3(0.3, 0.59, 0.11))), c, 0.86) * vec3(1.04, 0.95, 0.9), uTone); // a drier, less electric green\n        c = mix(c, c * vec3(1.35, 0.95, 0.5), uGold * vT * smoothstep(0.35, 0.8, sin(vWPos.x * 0.21) * sin(vWPos.z * 0.17 + 1.3) * 0.5 + 0.5)); // drifts of dry gold tips\n        c *= mix(vec3(0.42, 0.47, 0.6), vec3(1.0), getShadowMask());\n        #if NUM_DIR_LIGHTS > 0\n          vec3 sd = inverseTransformDirection(directionalLights[0].direction, viewMatrix), vd = normalize(vWPos - cameraPosition); c += c * vec3(1.0, 0.85, 0.3) * pow(max(0.0, dot(sd, vd)), 3.0) * vT * 0.7 * getShadowMask(); // sun through the blades\n        #endif\n        gl_FragColor = vec4(applyAsleep(c), 1.0);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n        #include <fog_fragment>\n      }" })));
_ = J.Set(J.Get(mat_101, N.uniforms, ref S[163]), N.uTime, ref S[164], J.Get(U_3, N.uTime, ref S[162]));
_ = J.Set(J.Get(mat_101, N.uniforms, ref S[167]), N.uPlayer, ref S[168], J.Get(U_3, N.uPlayer, ref S[166]));
_ = J.Set(J.Get(mat_101, N.uniforms, ref S[171]), N.uLit, ref S[172], J.Get(U_3, N.uLit, ref S[170]));
_ = J.Set(J.Get(mat_101, N.uniforms, ref S[175]), N.uGlobal, ref S[176], J.Get(U_3, N.uGlobal, ref S[174]));
_ = J.Set(J.Get(mat_101, N.uniforms, ref S[179]), N.uLight, ref S[180], J.Get(U_3, N.uLight, ref S[178]));
_ = Lib.Object_assign(J.Get(mat_101, N.uniforms, ref S[181]), J.O(L8, J.Get(SEASON_5, N.from, ref S[182]), J.Get(SEASON_5, N.to, ref S[183]), J.Get(SEASON_5, N.wave, ref S[184]), J.O(L1, 0d)));
Val g_102 = (Val)new Three.Group();
Val cells_103 = Lib.New_Map();
_ = J.Set(g_102, N.material, ref S[185], mat_101);
{ Arr t23 = J.It(blades_99); for (int it23 = 0; it23 < t23.n; it23++) { Val list_104 = t23.a[it23];
{ Val geo_105 = patch_33(list_104);
Val m_106 = (Val)new Three.Mesh(geo_105, mat_101);
Val c_107 = J.Get(J.Get(geo_105, N.boundingSphere, ref S[186]), N.center, ref S[187]);
_ = J.Set(m_106, N.receiveShadow, ref S[188], true);
_ = J.Set(m_106, N.userData, ref S[192], J.O(L16, J.Get(list_104, N.n, ref S[189]), J.X(c_107, ref S[190]), J.Z(c_107, ref S[191])));
_ = J.M(g_102, N.add, ref S[193], m_106);
} } }
return g_102;
}
public static Val makeWater_36(double radius_108) { Val mat_109 = (Val)new Three.ShaderMaterial(J.O(L17, true, true, Three.UniformsUtils.merge(J.A(J.Get(Three.UniformsLib, N.fog, ref S[194]), J.O(L18, J.O(L1, radius_108)))), "varying vec3 vWPos; varying vec2 vL;\n      #include <fog_pars_vertex>\n      void main(){ vL = position.xz; vec4 w = modelMatrix * vec4(position,1.0); vWPos = w.xyz; vec4 mvPosition = viewMatrix * w; gl_Position = projectionMatrix * mvPosition;\n      #include <fog_vertex>\n      }", string.Concat("\n      uniform float uTime, uR; varying vec2 vL;\n      ", LIT_PARS_4, "\n      #include <fog_pars_fragment>\n      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }\n      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f);\n        return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }\n      void main(){\n        vec2 p = vWPos.xz;\n        float n = noise(p * 0.9 + uTime * 0.35) + noise(p * 2.1 - uTime * 0.5) * 0.5;\n        float lines = smoothstep(0.86, 0.93, fract(n * 2.2 + uTime * 0.08));\n        float edge = smoothstep(uR * 0.72, uR * 0.98, length(vL));\n        vec3 c = mix(vec3(0.07, 0.42, 0.55), vec3(0.25, 0.78, 0.80), edge * 0.8 + n * 0.12);\n        c += vec3(0.9, 1.0, 1.0) * (lines * 0.35 + smoothstep(0.9, 1.0, edge + n * 0.12) * 0.5);\n        gl_FragColor = vec4(applyAsleep(c), 0.88);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n        #include <fog_fragment>\n      }")));
_ = J.Set(J.Get(mat_109, N.uniforms, ref S[197]), N.uTime, ref S[198], J.Get(U_3, N.uTime, ref S[196]));
_ = J.Set(J.Get(mat_109, N.uniforms, ref S[201]), N.uLit, ref S[202], J.Get(U_3, N.uLit, ref S[200]));
_ = J.Set(J.Get(mat_109, N.uniforms, ref S[205]), N.uGlobal, ref S[206], J.Get(U_3, N.uGlobal, ref S[204]));
return (Val)new Three.Mesh(J.M((Val)new Three.CircleGeometry(radius_108, 40d), N.rotateX, ref S[207], ((-Math.PI) / 2d)), mat_109);
}
public static Val makeSea_38(double size_110, Val n_111, Val radius_112, Val depthAt_113) { Val geo_114 = J.M((Val)new Three.PlaneGeometry(size_110, size_110, n_111, n_111), N.rotateX, ref S[208], ((-Math.PI) / 2d));
Val P_115 = J.Get(J.Get(geo_114, N.attributes, ref S[209]), N.position, ref S[210]);
Val D_116 = Lib.New_Float32Array(J.Get(P_115, N.count, ref S[211]));
{ double i_120 = 0d;
for (; (i_120 < J.N(J.Get(P_115, N.count, ref S[213]))); i_120++) { { _ = J.SetK(D_116, i_120, J.C(depthAt_113, J.M(P_115, N.getX, ref S[214], i_120), J.M(P_115, N.getZ, ref S[215], i_120)));
} } }
_ = J.M(geo_114, N.setAttribute, ref S[216], "aD", (Val)new Three.BufferAttribute(D_116, 1d));
_ = J.M(geo_114, N.deleteAttribute, ref S[217], "normal");
_ = J.M(geo_114, N.deleteAttribute, ref S[218], "uv");
Val w_117 = J.M(J.M(WAVES_37, N.map, ref S[219], J.F1((_30, q_121) => (Val)(string.Concat(new string[] { J.S(J.M(J.At(q_121, 3d), N.toFixed, ref S[220], 3d)), " * sin(p.x * ", J.S(J.M(J.At(q_121, 0d), N.toFixed, ref S[221], 3d)), " + p.z * ", J.S(J.M(J.At(q_121, 1d), N.toFixed, ref S[222], 3d)), " - uSeaT * ", J.S(J.M(J.At(q_121, 2d), N.toFixed, ref S[223], 3d)), ")" })))), N.join, ref S[224], " + ");
Val mat_118 = (Val)new Three.ShaderMaterial(J.O(L17, true, true, Three.UniformsUtils.merge(J.A(J.Get(Three.UniformsLib, N.fog, ref S[225]), J.O(L19, J.O(L1, radius_112), J.O(L1, 0d), J.O(L1, J.A((Val)new Three.Vector4(), (Val)new Three.Vector4())), J.O(L1, (Val)new Three.Vector2())))), string.Concat("attribute float aD; uniform float uSeaT; uniform vec4 uSw[2]; uniform vec2 uSa; varying vec3 vWPos; varying vec2 vL; varying float vD, vH, vF;\n      #include <fog_pars_vertex>\n      float swell(vec3 p, vec4 s, float a){ vec2 d = p.xz - s.xy; float u = dot(d, s.zw), c = d.x * s.w - d.y * s.z; return a * exp(-u * u / 22.0 - c * c / 150.0); }\n      void main(){ vec3 p = position; float e = smoothstep(0.0, 5.0, aD), h = (", J.S(w_117), ") * e, s = (swell(p, uSw[0], uSa.x) + swell(p, uSw[1], uSa.y)) * e; vL = p.xz; vD = aD; vH = h; vF = s; p.y += h + s;\n      vec4 w = modelMatrix * vec4(p, 1.0); vWPos = w.xyz; vec4 mvPosition = viewMatrix * w; gl_Position = projectionMatrix * mvPosition;\n      #include <fog_vertex>\n      }"), string.Concat("uniform float uTime, uR; varying vec2 vL; varying float vD, vH, vF;\n      ", LIT_PARS_4, "\n      #include <fog_pars_fragment>\n      float hash(vec2 p){ return fract(sin(dot(p, vec2(127.1,311.7))) * 43758.5453); }\n      float noise(vec2 p){ vec2 i = floor(p), f = fract(p); f = f*f*(3.0-2.0*f); return mix(mix(hash(i), hash(i+vec2(1,0)), f.x), mix(hash(i+vec2(0,1)), hash(i+vec2(1,1)), f.x), f.y); }\n      void main(){ if (length(vL) > uR) discard; vec2 p = vWPos.xz; float n = noise(p * 0.45 + uTime * 0.3) + noise(p * 1.1 - uTime * 0.4) * 0.5, lines = smoothstep(0.87, 0.94, fract(n * 2.0 + uTime * 0.07));\n        vec3 dx = dFdx(vWPos), dy = dFdy(vWPos), nn = normalize(cross(dx, dy)); if (nn.y < 0.0) nn = -nn; float lit = dot(nn, normalize(vec3(-0.5, 0.75, 0.42)));\n        float sh = 1.0 - smoothstep(0.0, 4.6, vD); vec3 c = mix(vec3(0.045, 0.33, 0.50), vec3(0.26, 0.76, 0.76), clamp(sh * 0.85 + vH * 0.13 + 0.12, 0.0, 1.0)); c *= 0.62 + 0.55 * lit;\n        float foam = smoothstep(0.75, 1.5, vH + n * 0.45 - 0.2) * 0.35 + smoothstep(0.55, 0.9, sh + n * 0.16) * 0.5 + smoothstep(1.2, 3.0, vF + n) * 0.6;\n        c += vec3(0.8, 0.95, 1.0) * (lines * 0.22 + clamp(foam, 0.0, 0.85)); gl_FragColor = vec4(applyAsleep(c), 0.93);\n        #include <tonemapping_fragment>\n        #include <colorspace_fragment>\n        #include <fog_fragment>\n      }")));
_ = J.Set(J.Get(mat_118, N.uniforms, ref S[228]), N.uTime, ref S[229], J.Get(U_3, N.uTime, ref S[227]));
_ = J.Set(J.Get(mat_118, N.uniforms, ref S[232]), N.uLit, ref S[233], J.Get(U_3, N.uLit, ref S[231]));
_ = J.Set(J.Get(mat_118, N.uniforms, ref S[236]), N.uGlobal, ref S[237], J.Get(U_3, N.uGlobal, ref S[235]));
Val m_119 = (Val)new Three.Mesh(geo_114, mat_118);
_ = J.Set(m_119, N.frustumCulled, ref S[238], false);
return m_119;
}
}
}
