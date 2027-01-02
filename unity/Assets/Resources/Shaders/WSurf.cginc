// Every surface that takes the sun: one way through for points and one for pixels, and a K_ name for what the thing is made of.
// K_PLAIN no detail (Low, and things the asleep world leaves alone); K_LIT props; K_LEAF; K_ROCK, K_ROCKT (keeps its own colours), K_ROCKV (tall);
// K_TURF K_SAND K_SNOW K_SLAB K_DUST the ground; K_HIDE K_GLOOM K_CRUST creatures; K_HEART the heartstone; K_CAST people; K_EYE.
// SHINY takes the browser's glossy light (its "Standard" material), without it the plain matt one. SKYENV adds the painted sky people and gold mirror.
#include "W.cginc"
float4 _Color, _Emissive, _MapST; float _Rough, _Metal, _EnvK, _VC, _Flat, _Take, _Raw;
Texture2D _Map; SamplerState sampler_Map;
#if K_ROCK || K_ROCKT || K_ROCKV
  #define ROCK 1
#endif
#if K_TURF || K_SAND || K_SNOW || K_SLAB || K_DUST
  #define GROUND 1
#endif
#if K_HIDE || K_CRUST
  #define OWNSPACE 1
#endif

struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : COLOR; float2 uv : TEXCOORD0; float4 s : TEXCOORD1;
  #if MANY
    float copy : TEXCOORD7;
  #endif
};
struct V { float4 p : SV_POSITION; float4 q : TEXCOORD0; float3 n : TEXCOORD1; float4 c : TEXCOORD2; float2 uv : TEXCOORD3; float4 s : TEXCOORD4; float3 sh : TEXCOORD5;
  #if K_LEAF
    float clear : SV_ClipDistance0; // leaves between the eye and the hero part, so a fight under the trees can be seen
  #endif
}; // q: the way from the eye to here, and how deep in the picture

V vert(A a) { V o; float3 v = T(a.v.xyz), n = T(a.n); float4 c = _VC > 0.5 ? a.c : 1.0; float2 root = float2(unity_ObjectToWorld._m03, -unity_ObjectToWorld._m23);
  #if K_CAST
    c.rgb *= c.rgb; // stored as square roots, so dark blues keep their steps
  #endif
  o.s = a.s;
  #if OWNSPACE
    o.s = float4(v, 1.0);
  #endif
  #if MANY
    Copy m = copyOf(a.copy); root = float2(m.x.w, m.z.w); c.rgb *= manyTexel(a.copy, 3.0).rgb;
  #endif
  #if K_LEAF
  { float hh = max(0.0, v.y - 0.2), ph = root.x * 0.7 + root.y * 0.4; float3 w = v; v.x += (sin(uTime * 1.1 + ph) * 0.03 + sin(uTime * 3.3 + ph + w.z * 20.0) * 0.007) * hh; v.z += (sin(uTime * 0.9 + ph * 1.3) * 0.02 + sin(uTime * 3.9 + w.x * 22.0) * 0.007) * hh; }
  #endif
  #if MANY
    v = copyPlace(m, v); n = copyFacing(m, n);
  #endif
  float3 uw = worldOf(T(v)); o.p = clipOf(uw); o.q = float4(T(uw) - _CamT, depthOf(uw)); o.n = T(UnityObjectToWorldNormal(T(n))); o.c = c * float4(_Color.rgb, 1.0); o.uv = a.uv * _MapST.xy + _MapST.zw; o.sh = shadowAt(T(uw), o.n);
  #if MANY
    if (manyPast(a.copy)) o.p = NOWHERE;
  #endif
  #if K_LEAF
  { float3 e = o.q.xyz, h = uPlayer + float3(0, 1.1, 0) - _CamT; float u = saturate(dot(e, h) / max(dot(h, h), 1e-3)); o.clear = length(e - h * u) - lerp(2.8, 1.7, u); }
  #endif
  return o; }

#if K_LIT
// Props carry their own coordinates (grain along y): brown is wood, grey is stone, the rest gets a soft mottle.
float3 soft(float3 c, float4 vs, float dist) { float3 q = vs.xyz; float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), sat = (mx - mn) / max(mx, 0.001), rg = c.r / max(c.g, 0.001);
  float wood = smoothstep(0.42, 0.62, sat) * step(c.b, c.g) * smoothstep(1.25, 1.55, rg) * (1.0 - smoothstep(0.42, 0.6, mx)) * (1.0 - smoothstep(3.2, 5.0, rg)), stone = (1.0 - smoothstep(0.22, 0.45, sat)) * (1.0 - smoothstep(0.6, 0.85, mx));
  float g1 = vn(float3(q.x * 7.0, q.y * 0.55, q.z * 7.0)), g2 = vn(float3(q.x * 22.0, q.y * 1.3, q.z * 22.0)), far = 1.0 - smoothstep(18.0, 60.0, dist);
  float w = 0.72 + 0.42 * g1 + (0.26 * g2 - 0.13) * far, a = fb(q * 0.9 + 5.0), sp = vn(q * 9.0);
  c *= lerp(lerp(0.88 + 0.24 * a, 0.68 + 0.58 * a + (sp - 0.5) * 0.24 * far, stone), w, wood);
  [branch] if (vs.w > 2.5) {
    if (vs.w > 4.5) { // stacked hay: thin straws lying every way, in sagging layers
      float y = q.y + (fb(q * 0.6) - 0.5) * 0.9, lay = frac(y / 1.5), t = atan2(q.x, q.z) * length(q.xz), r1 = vn(float3(t * 2.2, y * 24.0, 1.0)), r2 = vn(float3(t * 5.0 + y * 7.0, y * 13.0 - t * 2.0, 6.0)); c *= (0.5 + 0.55 * r1 + 0.4 * r2) * lerp(0.6, 1.0, smoothstep(0.0, 0.14, min(lay, 1.0 - lay))) * (0.85 + 0.3 * a); }
    else if (vs.w > 3.5) { // paving: rings of flagstones
      float R = length(q.xz), rr = R / 1.35 + (vn(q * 1.7) - 0.5) * 0.1, ring = floor(rr), n = max(1.0, floor(ring * 4.6)), u = (atan2(q.x, q.z) / 6.2832 + 0.5) * n + h31(float3(ring, 2.0, 1.0)), f = frac(u), y = frac(rr), id = h31(float3(modp(floor(u), n), ring, 7.0));
      float j = min(n > 1.5 ? min(f, 1.0 - f) * 6.2832 * R / n : 9.0, min(y, 1.0 - y) * 1.35); c *= lerp(0.45, 0.8 + 0.4 * id, smoothstep(0.025, 0.1, j)) * (0.9 + 0.2 * a); }
    else { // laid stone: courses of blocks, each its own shade, with dark joints between them
      float R = length(q.xz), n = max(6.0, floor(R * 1.2566) * 4.0), row = floor(q.y / 0.62), u = (atan2(q.x, q.z) / 6.2832 + 0.5) * n + 0.5 * modp(row, 2.0) + (vn(q * 2.2) - 0.5) * 0.12, f = frac(u), y = frac(q.y / 0.62 + (vn(q * 2.0 + 9.0) - 0.5) * 0.12), id = h31(float3(modp(floor(u), n), row, 4.0));
      float j = min(min(f, 1.0 - f) * 1.25, min(y, 1.0 - y) * 0.62), k = smoothstep(0.02, 0.075, j); c *= lerp(0.42, 0.82 + 0.38 * id + 0.1 * y, k); } }
  return c; }
#endif

#if GROUND
static float gFade, gEarth;
// Scattered points, one to a square: how near the nearest is, how much nearer than the next, and a number of its own.
float3 cell(float2 p) { float2 i = floor(p), f = frac(p); float a = 9.0, b = 9.0, id = 0.0; [unroll] for (int y = -1; y <= 1; y++) [unroll] for (int x = -1; x <= 1; x++) { float2 g = float2(x, y), o = float2(h31(float3(i + g, 3.0)), h31(float3(i + g, 9.0))); float d = length(g + o - f); id = d < a ? o.x : id; b = min(b, max(a, d)); a = min(a, d); } return float3(a, b - a, id); }
#if K_TURF
// grass and earth: soft mottling everywhere; where it is bare earth, packed dirt with stones pressed into it
float2 stones(float2 p) { float2 i = floor(p), f = frac(p); float best = 9.0, id = 0.0; [unroll] for (int y = -1; y <= 1; y++) [unroll] for (int x = -1; x <= 1; x++) { float2 g = float2(x, y); float r = h31(float3(i + g, 3.0)), q = h31(float3(i + g, 9.0)), d = length(g + float2(r, q) - f) / (0.16 + 0.3 * h31(float3(i + g, 5.0))); id = d < best ? r : id; best = min(best, d); } return float2(best, id); }
float gh(float2 p) { float e = 0.0; [branch] if (gEarth > 0.0) { float2 s = stones(p * 1.5); e = (fb(float3(p * 2.6, 1.0)) * 0.12 + step(0.8, s.y) * (1.0 - smoothstep(0.35, 1.0, s.x)) * 0.13) * gEarth; } return e + fb(float3(p * 1.3, 4.0)) * 0.05; }
float3 earth(float3 c, float2 p, float dist, float3 vd) { gFade = 1.0 - smoothstep(25.0, 70.0, dist); gEarth = smoothstep(1.02, 1.2, c.r / max(0.001, c.g));
  float a = fb(float3(p * 0.35, 0.0)), b = fb(float3(p * 1.9, 2.0)), e = vn(float3(p * 9.0, 5.0));
  c *= lerp(1.0, 0.68 + a * 0.38 + (b - 0.5) * 0.4 + (e - 0.5) * 0.16 * gFade, 0.55 + 0.45 * gEarth); c = lerp(c, c * float3(0.72, 0.6, 0.52), gEarth * smoothstep(0.5, 0.68, b) * 0.7);
  [branch] if (gEarth * gFade > 0.0) { float2 s = stones(p * 1.5); c = lerp(c, float3(0.42, 0.35, 0.28) * (0.35 + s.y * 0.7), step(0.8, s.y) * (1.0 - smoothstep(0.75, 0.95, s.x)) * gEarth * gFade * 0.8); } return c; }
#elif K_SAND
// sand: wind ripples that wander and die out, and a glint of grains underfoot
float gh(float2 p) { float w = fb(float3(p * 0.22, 2.0)), m = smoothstep(0.38, 0.62, vn(float3(p * 0.13, 6.0))); return (sin((p.x * 0.55 + p.y) * 5.0 + w * 26.0) * 0.5 + 0.5) * 0.045 * m + fb(float3(p * 1.4, 4.0)) * 0.07; }
float3 earth(float3 c, float2 p, float dist, float3 vd) { gFade = 1.0 - smoothstep(22.0, 60.0, dist); float a = fb(float3(p * 0.3, 0.0)), g = vn(float3(p * 26.0, 5.0)), e = vn(float3(p * 2.2, 8.0));
  c *= 0.74 + a * 0.4 + (e - 0.5) * 0.1 + (g - 0.5) * 0.16 * gFade; c = lerp(c, c * float3(0.86, 0.72, 0.62), smoothstep(0.55, 0.75, a) * 0.6); return c * (0.9 + gh(p) * 1.9); }
#elif K_SNOW
// snow: drifts with blue in their hollows, and flakes that catch the light as you move
float gh(float2 p) { return fb(float3(p * 0.55, 1.0)) * 0.42 + fb(float3(p * float2(1.2, 3.4), 4.0)) * 0.055; }
float3 earth(float3 c, float2 p, float dist, float3 vd) { gFade = 1.0 - smoothstep(26.0, 75.0, dist); float a = fb(float3(p * 0.55, 1.0)), l = dot(c, 0.333); c *= lerp(float3(0.6, 0.72, 0.9), float3(0.98, 0.98, 0.97), smoothstep(0.3, 0.68, a));
  float k = h31(float3(floor(p * 11.0), 2.0)), s = step(0.975, k) * pow(max(0.5 + 0.5 * sin(k * 900.0 - dot(vd, float3(31.0, 17.0, 23.0))), 0.0), 6.0); float2 q = frac(p * 11.0) - 0.5; return c + 1.1 * s * (1.0 - smoothstep(0.0, 0.16, dot(q, q) * 3.0)) * smoothstep(0.35, 0.7, l) * (1.0 - smoothstep(8.0, 24.0, dist)); }
#elif K_SLAB
// bare rock: broad worn slabs with cracks between them, grit on top
float2 bent(float2 p) { return p + (float2(vn(float3(p * 0.7, 1.0)), vn(float3(p * 0.7, 7.0))) - 0.5) * 1.6; }
float gh(float2 p) { float3 c = cell(bent(p) * 0.34); return smoothstep(0.0, 0.1, c.y) * 0.13 + fb(float3(p * 1.5, 4.0)) * 0.16 + c.z * 0.05; }
float3 earth(float3 c, float2 p, float dist, float3 vd) { gFade = 1.0 - smoothstep(25.0, 70.0, dist); float3 e = cell(bent(p) * 0.34); float a = fb(float3(p * 0.5, 0.0)), g = vn(float3(p * 13.0, 5.0)); return c * ((0.68 + a * 0.5 + (e.z - 0.5) * 0.2 + (g - 0.5) * 0.2 * gFade) * lerp(0.55, 1.0, smoothstep(0.0, 0.07 + 0.05 * a, e.y))); }
#else
// dust: soft and pale, pocked with little craters
float pit(float2 p) { float3 c = cell(p); float r = 0.16 + 0.26 * c.z, d = c.x / r; return ((1.0 - smoothstep(1.0, 1.25, d)) * smoothstep(0.6, 1.0, d) * 0.7 - (1.0 - smoothstep(0.0, 0.95, d))) * r; }
float gh(float2 p) { return pit(p * 0.42) * 0.8 + pit(p * 1.3 + 4.0) * 0.22 + fb(float3(p * 1.2, 4.0)) * 0.1; }
float3 earth(float3 c, float2 p, float dist, float3 vd) { gFade = 1.0 - smoothstep(28.0, 80.0, dist); float a = fb(float3(p * 0.4, 0.0)), g = vn(float3(p * 19.0, 5.0)); return c * (0.78 + a * 0.36 + (g - 0.5) * 0.14 * gFade + pit(p * 0.42) * 0.9); }
#endif
float ch(float3 p) { return fb(p * 1.1) * 0.3 + smoothstep(0.25, 0.75, vn(float3(p.x * 0.35, p.y * 2.2 + fb(p * 0.8) * 1.6, p.z * 0.35))) * 0.18; }
// The whole of the ground: its colour, the lie of it, and where it is steep a cliff, with layered stone in the ground's own colour.
void ground(inout float3 c, inout float3 n, float3 p, float dist, float3 vd) { float2 g2 = p.xz; float ny = abs(n.y), cliff = 0.0; c = earth(c, g2, dist, vd);
  [branch] if (ny < 0.82) { cliff = 1.0 - smoothstep(0.6, 0.78, ny + (vn(p * 1.7) - 0.5) * 0.16); float a = fb(p * 0.8), b = fb(p * 3.4), s = fb(float3(p.x * 0.5, p.y * 2.8 + a * 2.5, p.z * 0.5)), l = dot(c, float3(0.3, 0.55, 0.15));
    c = lerp(c, lerp(l * float3(1.12, 1.0, 0.86), c, 0.22) * lerp(0.6, 1.35, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62), cliff); }
  [branch] if (gFade > 0.01) { float e = 0.05, h0 = gh(g2); float2 g = float2(gh(g2 + float2(e, 0.0)) - h0, gh(g2 + float2(0.0, e)) - h0) / e; n = normalize(n - float3(g.x, 0.0, g.y) * gFade); }
  [branch] if (cliff > 0.02 && dist < 80.0) { float e = 0.05, h0 = ch(p); float3 g = float3(ch(p + float3(e, 0.0, 0.0)) - h0, ch(p + float3(0.0, e, 0.0)) - h0, ch(p + float3(0.0, 0.0, e)) - h0) / e; n = normalize(n - (g - n * dot(g, n)) * cliff * (1.0 - smoothstep(30.0, 80.0, dist))); } }
#endif

#if ROCK
// Rock: bands and grain in the stone, a rough surface, and moss where rain would settle.
#if K_ROCKV
float rh(float3 p) { return fb(p * float3(1.4, 0.4, 1.4)) * 0.3 + fb(p * 4.0) * 0.08 + smoothstep(0.3, 0.7, vn(float3(p.x * 0.4, p.y * 1.7, p.z * 0.4))) * 0.12; }
#else
float rh(float3 p) { float w = fb(p * 0.8) * 1.6; return fb(p * 1.1) * 0.34 + fb(p * 4.0) * 0.07 + smoothstep(0.25, 0.75, vn(float3(p.x * 0.35, p.y * 2.4 + w, p.z * 0.35))) * 0.16; }
#endif
void rock(inout float3 c, inout float3 n, float3 p, float dist) { float b = fb(p * 3.4), up = n.y;
  #if K_ROCKV
    float a = fb(p * float3(1.3, 0.3, 1.3)), s = fb(float3(p.x * 0.5, p.y * 2.0 + a * 2.0, p.z * 0.5)); c *= lerp(0.78, 1.16, smoothstep(0.3, 0.7, a)) * lerp(0.76, 1.14, smoothstep(0.32, 0.68, s)) * (0.7 + b * 0.6);
  #else
    float a = fb(p * 0.8), s = fb(float3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5));
    #if K_ROCKT
      c *= lerp(0.62, 1.32, smoothstep(0.3, 0.7, s)) * (0.68 + b * 0.62);
    #else
      c = lerp(float3(0.27, 0.25, 0.27), float3(0.52, 0.47, 0.42), smoothstep(0.3, 0.7, s)) * (0.72 + b * 0.55) * lerp(0.85, 1.15, smoothstep(0.05, 0.4, dot(c, 0.333)));
    #endif
  #endif
  [branch] if (dist < 80.0) { float e = 0.04, h0 = rh(p); float3 g = float3(rh(p + float3(e, 0.0, 0.0)) - h0, rh(p + float3(0.0, e, 0.0)) - h0, rh(p + float3(0.0, 0.0, e)) - h0) / e; n = normalize(n - (g - n * dot(g, n)) * (1.0 - smoothstep(30.0, 80.0, dist))); }
  #if K_ROCK
    float m = smoothstep(0.35, 0.62, up * 0.75 + (fb(p * 1.3) - 0.5) * 0.9); c = lerp(c, float3(0.24, 0.29, 0.09) * (0.6 + fb(p * 6.0) * 0.9), m * 0.85);
  #endif
}
#endif

#if K_HIDE
// The skin of a creature, in its own space so it moves with it. uKind: 0 hide (soft mottling, pores), 1 clay (thumb marks, the rings of
// the wheel), 2 mushroom (fibres, small warts), 3 stone (grain, chips), 4 metal (brushed, tarnished in the hollows).
float uKind, uGrain;
float hh(float3 p) { if (uKind < 0.5) return fb(p * 2.2) * 0.05 + vn(p * 11.0) * 0.012; if (uKind < 1.5) return smoothstep(0.25, 0.75, vn(p * 2.3)) * 0.1 + sin(p.y * 24.0 + fb(p * 1.3) * 7.0) * 0.009 + fb(p * 7.0) * 0.03;
  if (uKind < 2.5) { float a = atan2(p.x, p.z); return fb(float3(sin(a) * 9.0, p.y * 1.1, cos(a) * 9.0)) * 0.05 + smoothstep(0.62, 0.85, vn(p * 5.5)) * 0.04; } if (uKind < 3.5) return fb(p * 2.0) * 0.13 + smoothstep(0.45, 0.55, vn(p * 3.2)) * 0.03 + vn(p * 13.0) * 0.012; return vn(float3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) * 0.006 + fb(p * 1.6) * 0.03; }
void hide(inout float3 c, inout float3 n, float3 at, float dist) { float3 p = at * uGrain; float a = fb(p * 1.1 + 3.0), b = fb(p * 4.0), e = vn(p * 15.0), far = 1.0 - smoothstep(12.0, 45.0, dist), l = max(c.r, max(c.g, c.b)), k;
  if (uKind < 0.5) k = 0.8 + 0.26 * a + (b - 0.5) * 0.3 + (e - 0.5) * 0.1 * far; else if (uKind < 1.5) k = 0.72 + 0.4 * a + (b - 0.5) * 0.42 + 0.05 * sin(p.y * 24.0 + fb(p * 1.3) * 7.0) + (e - 0.5) * 0.14 * far;
  else if (uKind < 2.5) { float t = atan2(p.x, p.z); k = 0.74 + 0.36 * a + (fb(float3(sin(t) * 9.0, p.y * 1.1, cos(t) * 9.0)) - 0.5) * 0.55 + (e - 0.5) * 0.08 * far; } else if (uKind < 3.5) k = 0.66 + 0.44 * a + (b - 0.5) * 0.5 + (e - 0.5) * 0.2 * far; else k = 0.7 + 0.42 * a + (vn(float3(p.x * 3.0, p.y * 26.0, p.z * 3.0)) - 0.5) * 0.16 * far;
  c *= lerp(1.0, k, smoothstep(0.02, 0.12, l)); far = 1.0 - smoothstep(14.0, 40.0, dist);
  [branch] if (far > 0.01) { float s = 0.02, h0 = hh(p); float3 g = float3(hh(p + float3(s, 0.0, 0.0)) - h0, hh(p + float3(0.0, s, 0.0)) - h0, hh(p + float3(0.0, 0.0, s)) - h0) / s; g = T(mul(T(g), (float3x3)unity_WorldToObject)) / max(length(unity_WorldToObject[0].xyz), 1e-4); n = normalize(n - (g - n * dot(g, n)) * far); } }
#endif

#if K_CRUST
// Cooling slag: a dark crust split by glowing seams.
float3 h33(float3 p) { return frac(sin(float3(dot(p, float3(127.1, 311.7, 74.7)), dot(p, float3(269.5, 183.3, 246.1)), dot(p, float3(113.5, 271.9, 124.6)))) * 43758.5453); }
float seam(float3 x) { float3 n = floor(x), f = frac(x); float a = 8.0, b = 8.0; [unroll] for (int k = -1; k <= 1; k++) [unroll] for (int j = -1; j <= 1; j++) [unroll] for (int i = -1; i <= 1; i++) { float3 g = float3(i, j, k), r = g + h33(n + g) - f; float d = dot(r, r); b = min(b, max(a, d)); a = min(a, d); } return sqrt(b) - sqrt(a); }
#endif
#if K_GLOOM
float3 uRim;
#endif
#if K_HEART
float rimK;
#endif
#if K_CAST
float3 uGlow;
#endif
#if SKYENV
#include "WEnv.cginc"
#endif
#if SHINY
// The browser's glossy light. rough and metal as three.js takes them; nv, how squarely it faces you.
float3 glossy(float3 c, float rough, float metal, float3 n, float3 n0, float3 vd, float3 sun, float3 hemi, out float3 amb) {
  float3 e = max(abs(ddx(n0)), abs(ddy(n0))), alb = c * (1.0 - metal), f0 = lerp(0.04, c, metal); rough = min(max(rough, 0.0525) + max(max(e.x, e.y), e.z), 1.0);
  float nl = saturate(dot(n, _SunDir)), nv = saturate(dot(n, vd)), a = rough * rough, a2 = a * a; float3 h = normalize(_SunDir + vd); float nh = saturate(dot(n, h)), vh = saturate(dot(vd, h)), d = nh * nh * (a2 - 1.0) + 1.0;
  float3 F = lerp(f0, 1.0, exp2((-5.55473 * vh - 6.98316) * vh)), spec = sun * F * (0.5 / max(nl * sqrt(a2 + (1.0 - a2) * nv * nv) + nv * sqrt(a2 + (1.0 - a2) * nl * nl), 1e-6)) * (a2 / (PI * d * d));
  amb = alb / PI * hemi;
  #if SKYENV
    float4 r = rough * float4(-1.0, -0.0275, -0.572, 0.022) + float4(1.0, 0.0425, 1.04, -0.04); float a4 = min(r.x * r.x, exp2(-9.28 * nv)) * r.x + r.y; float2 fab = float2(-1.04, 1.04) * a4 + r.zw;
    float3 one = f0 * fab.x + fab.y, avg = f0 + (1.0 - f0) * 0.047619; float ems = 1.0 - fab.x - fab.y; float3 more = one * avg / (1.0 - ems * avg) * ems, all = one + more, around = skyEnv(n, 1.0) * _EnvK;
    spec += skyEnv(normalize(lerp(reflect(-vd, n), n, a)), rough) * _EnvK * one + more * around; amb += alb * (1.0 - max(max(all.r, all.g), all.b)) * around;
  #endif
  return alb / PI * sun + spec; }
#endif

float4 frag(V i, bool front : SV_IsFrontFace) : SV_Target {
  float3 p = i.q.xyz + _CamT, n = normalize(i.n), cut = cross(ddx(i.q.xyz), ddy(i.q.xyz)); float dist = length(i.q.xyz); float3 vd = -i.q.xyz / dist; float4 map = _Map.Sample(sampler_Map, i.uv);
  #if !K_LEAF
    if (_Flat > 0.5) n = cut * (dot(cut, vd) < 0.0 ? -1.0 : 1.0) / max(length(cut), 1e-20); else if (!front) n = -n; // a leaf takes the light of the crown on both its faces
  #endif
  float3 n0 = n, c = i.c.rgb * map.rgb, glow = _Emissive.rgb; float a = _Color.a * map.a;
  #if K_LIT
    [branch] if (i.s.w > 1.5) c = soft(c, i.s, dist);
  #elif GROUND
    ground(c, n, p, dist, vd);
    #if K_TURF
      c = seasonTint(c, p); // over the finished ground, so its stones turn with the year too
    #endif
  #elif K_PLAIN
    c = seasonTint(c, p);
  #elif ROCK
    rock(c, n, p, dist);
  #elif K_HIDE
    hide(c, n, i.s.xyz, dist);
  #elif K_CRUST
    float se = seam(i.s.xyz * 1.15); glow *= 0.12 + 2.6 * (1.0 - smoothstep(0.02, 0.17, se)) + 0.5 * (1.0 - smoothstep(0.1, 0.4, se)); c *= 0.55 + 0.9 * smoothstep(0.05, 0.3, se);
  #elif K_EYE
    { float4 e = eye(i.c.rgb); c = e.rgb; a = e.a; clip(a - 0.02); }
  #endif
  float nl = saturate(dot(n, _SunDir)), sh = nl > 0.0 && _Take > 0.5 ? sunShadow(i.sh) : 1.0; float3 sun = _SunCol * nl * sh, hemi = hemiLight(n), col, amb; float rough = _Rough, metal = _Metal;
  #if K_CAST
    float shine = step(0.9, i.c.a), gold = shine > 0.5 ? 0.0 : min(1.0, i.c.a * 2.0); rough = lerp(_Rough, 0.40, gold); metal = gold * 0.55;
  #endif
  #if SHINY
    col = glossy(c, rough, metal, n, n0, vd, sun, hemi, amb) + amb + glow;
  #else
    amb = c / PI * hemi; col = c / PI * sun + amb + glow;
  #endif
  float nv = saturate(dot(n, vd));
  #if K_GLOOM
  { float r = 1.0 - nv; col += uRim * (pow(max(r, 1e-6), 2.6) * 0.75 + pow(max(r, 1e-6), 9.0) * 0.6); }
  #elif K_HEART
    col += lerp(float3(0.30, 0.34, 0.62), float3(1.0, 0.62, 0.28), rimK) * ((1.0 - nv) * (1.0 - nv) * 0.55 + 0.10 * smoothstep(0.75, 1.0, nv));
  #elif K_EYE
    col = col * 1.05 + c * 0.10;
  #elif K_CAST
  { float up = 0.5 + 0.5 * n.y, day = saturate(dot(amb, 0.8) / max(0.04, dot(c, 0.8))); // follows the sky's light, so nobody shines at night
    col += c * float3(0.90, 0.84, 0.92) * 0.34 * (0.45 + 0.55 * up) * day + (c * 0.8 + 0.04) * float3(0.8, 0.9, 1.1) * pow(max(0.0001, 1.0 - nv), 2.6) * up * 0.5 * day;
    #if !SHINY
      col += c * gold * (0.25 + 1.1 * pow(max(nv, 1e-6), 6.0)) * day; // no reflections on Low, only a warm edge on the gold
    #endif
    col = lerp(col, uGlow * (0.75 + 0.9 * nv), shine); }
  #endif
  #if K_PLAIN || K_LIT || K_HIDE
    { float r = 1.0 - nv, e = r * r * r * (0.35 + 0.65 * saturate(n.y + 0.4));
      #if K_HIDE
        col += col * e * 0.8;
      #else
        if (i.s.w > 1.5 && _Raw < 0.5) col += (col * 0.7 + 0.02) * e; // a little sky along the edges
      #endif
    }
  #endif
  #if !K_GLOOM && !K_CRUST && !K_HEART
    [branch] if (_Raw < 0.5) col = applyAsleep(col, p);
  #endif
  return result(col, a, i.q.w); }
