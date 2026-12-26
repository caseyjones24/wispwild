// Shared by every shader: the light, the shadow, the fog, the noise, and the effect that gives the game its look: the world
// is grey while it sleeps and colour comes back where there is light. All of it is worked out in the browser game's own space
// (z the other way round from Unity's): "tw" is a place and "tn" a direction in that space.
#ifndef WISP_INC
#define WISP_INC
#include "UnityCG.cginc"
#define PI 3.14159265

float4 _Lit[10];          // spheres of colour: place and radius
float _Global, _T, _ULight, _SkyWarm, _SunK;
float3 _Player, _CamT, _SunDir, _SunCol, _HemiSky, _HemiGround, _FogCol; float2 _FogNF;
float4x4 _ShadowMat; float4 _ShadowTx;
UNITY_DECLARE_SHADOWMAP(_SunShadow);
Texture3D _Noise3; SamplerState sampler_Noise3;

float3 ToT(float3 p) { return float3(p.x, p.y, -p.z); }
float fmodp(float a, float b) { return a - b * floor(a / b); }

float asleepK(float3 tw) { float lit = _Global; [unroll] for (int i = 0; i < 10; i++) { float r = _Lit[i].w; lit = max(lit, 1.0 - smoothstep(r * 0.78, r + 0.0001, distance(tw, _Lit[i].xyz))); } return lit; }
float3 applyAsleep(float3 c, float3 tw) { float g = dot(c, float3(0.299, 0.587, 0.114)); float3 grey = g * float3(0.74, 0.84, 1.06) * 0.95 + float3(0.012, 0.016, 0.03); return lerp(grey, c, asleepK(tw)); }
float viewDepth(float3 uw) { return -mul(UNITY_MATRIX_V, float4(uw, 1.0)).z; }
float3 fogged(float3 c, float d) { return lerp(c, _FogCol, smoothstep(_FogNF.x, _FogNF.y, d)); }

// The sun's shadow map, drawn by a camera of our own. Five looks, each already softened by the hardware.
float sunShadow(float3 tw, float3 tn) {
  float3 uw = ToT(tw + tn * 0.06); float4 q = mul(_ShadowMat, float4(uw, 1.0)); float3 s = q.xyz;
  float2 e = abs(s.xy - 0.5); if (max(e.x, e.y) > 0.495 || s.z <= 0.0 || s.z >= 1.0) return 1.0;
  float2 t = _ShadowTx.xy * 1.1; float k = UNITY_SAMPLE_SHADOW(_SunShadow, s) * 2.0;
  k += UNITY_SAMPLE_SHADOW(_SunShadow, float3(s.xy + float2(t.x, t.y * 0.4), s.z)); k += UNITY_SAMPLE_SHADOW(_SunShadow, float3(s.xy + float2(-t.x * 0.4, t.y), s.z));
  k += UNITY_SAMPLE_SHADOW(_SunShadow, float3(s.xy - float2(t.x, t.y * 0.4), s.z)); k += UNITY_SAMPLE_SHADOW(_SunShadow, float3(s.xy + float2(t.x * 0.4, -t.y), s.z));
  return lerp(k / 6.0, 1.0, smoothstep(0.42, 0.495, max(e.x, e.y))); }
// Whatever stands between you and the hero (a crown of leaves, a rock, a stone pillar) thins out in a fine grain, so that he is never lost.
void seeThrough(float3 tw, float2 px) { float3 v = _Player + float3(0, 1, 0) - _CamT, q = tw - _CamT; float far = length(v), along = dot(q, v / far), off = length(q - v / far * along);
  float k = (1.0 - smoothstep(0.9, 2.0, off)) * (1.0 - smoothstep(far - 2.4, far - 1.3, along)) * smoothstep(_Player.y + 0.05, _Player.y + 0.4, tw.y); k = max(k, 1.0 - smoothstep(1.0, 2.6, length(q)));
  clip(frac(52.9829189 * frac(dot(floor(px), float2(0.06711056, 0.00583715)))) - k * 0.92); }
float3 hemiLight(float3 tn) { return lerp(_HemiGround, _HemiSky, tn.y * 0.5 + 0.5); }

float h31(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return frac((p.x + p.y) * p.z); }
float vn(float3 p) { float3 i = floor(p), f = p - i; return _Noise3.SampleLevel(sampler_Noise3, (i + f * f * (3.0 - 2.0 * f) + 0.5) / 32.0, 0).r; }
float fb(float3 p) { return vn(p) * 0.55 + vn(p * 2.1 + 7.0) * 0.28 + vn(p * 4.3 + 3.0) * 0.17; }
float hash2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
float noise2(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f); return lerp(lerp(hash2(i), hash2(i + float2(1, 0)), f.x), lerp(hash2(i + float2(0, 1)), hash2(i + float2(1, 1)), f.x), f.y); }
#endif
