// Shared by the W shaders, which draw the translated browser game: the same sums, on the same values under the same names (uLit, uTime ...).
// Shapes and places come in Unity's space, everything is worked out in the browser's, where z runs the other way: "T" is that turn.
// The light, the fog and the sun's shadow map are the ones Render.cs sets. How the C# side feeds all this stands in unity/LOOKS.md.
#ifndef W_INC
#define W_INC
#include "UnityCG.cginc"
#define PI 3.14159265

float4 uLit[10], uSeaFrom, uSeaTo; float3 uPlayer, uSeaWave; float uGlobal, uTime, uLight, uSeasonOn;
float3 _CamT, _SunDir, _SunCol, _HemiSky, _HemiGround, _FogCol; float2 _FogNF; float4x4 _ShadowMat; float4 _ShadowTx;
UNITY_DECLARE_SHADOWMAP(_SunShadow);
Texture3D uNoise; SamplerState sampleruNoise;
float _FogK, _Solid; // _Solid: nothing shows through, and the fourth channel is how far away it is (Post.shader reads that)

float3 T(float3 p) { return float3(p.x, p.y, -p.z); }
float modp(float a, float b) { return a - b * floor(a / b); }
float depthOf(float3 uw) { return -mul(UNITY_MATRIX_V, float4(uw, 1.0)).z; }
float4 clipOf(float3 uw) { return mul(UNITY_MATRIX_VP, float4(uw, 1.0)); }
float3 worldOf(float3 v) { return mul(unity_ObjectToWorld, float4(v, 1.0)).xyz; }

float awake(float3 p) { float lit = uGlobal; [unroll] for (int i = 0; i < 10; i++) { float r = uLit[i].w; lit = max(lit, 1.0 - smoothstep(r * 0.78, r + 1e-5, distance(p, uLit[i].xyz))); } return lit; }
float3 applyAsleep(float3 c, float3 p) { return lerp(dot(c, float3(0.299, 0.587, 0.114)) * float3(0.74, 0.84, 1.06) * 0.95 + float3(0.012, 0.016, 0.03), c, awake(p)); }
float3 fogged(float3 c, float d) { return lerp(c, _FogCol, smoothstep(_FogNF.x, _FogNF.y, d) * _FogK); }
float3 seasonTint(float3 c, float3 p) { if (uSeasonOn < 0.5) return c; float4 s = lerp(uSeaTo, uSeaFrom, smoothstep(uSeaWave.z - 10.0, uSeaWave.z, distance(p.xz, uSeaWave.xy))); return lerp(c, s.rgb * (0.62 + 0.9 * dot(c, float3(0.299, 0.587, 0.114))), s.a); }
float4 result(float3 c, float a, float d) { return float4(fogged(c, d), _Solid > 0.5 ? d : a); }

// Where a point looks in the sun's map: pushed off the surface a little, and a little towards the sun.
float3 shadowAt(float3 p, float3 n) { float3 s = mul(_ShadowMat, float4(T(p + n * 0.06), 1.0)).xyz;
  #if defined(UNITY_REVERSED_Z)
    s.z += 0.0006;
  #else
    s.z -= 0.0006;
  #endif
  return s; }
// The browser's soft edge is a square of nine smoothed looks. Four looks, placed between the map's points, weigh out to exactly the same.
float sunShadow(float3 s) { if (any(s <= 0.0) || any(s >= 1.0)) return 1.0;
  float2 q = s.xy / _ShadowTx.xy - 0.5, b = floor(q), f = q - b, g0 = 2.0 - f, g1 = 1.0 + f, u = (b - 0.5 + 1.0 / g0) * _ShadowTx.xy, v = (b + 1.5 + f / g1) * _ShadowTx.xy;
  return (UNITY_SAMPLE_SHADOW(_SunShadow, float3(u, s.z)) * g0.x * g0.y + UNITY_SAMPLE_SHADOW(_SunShadow, float3(v.x, u.y, s.z)) * g1.x * g0.y + UNITY_SAMPLE_SHADOW(_SunShadow, float3(u.x, v.y, s.z)) * g0.x * g1.y + UNITY_SAMPLE_SHADOW(_SunShadow, float3(v, s.z)) * g1.x * g1.y) / 9.0; }
float3 hemiLight(float3 n) { return lerp(_HemiGround, _HemiSky, n.y * 0.5 + 0.5); }

float h31(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return frac((p.x + p.y) * p.z); }
float vn(float3 p) { float3 i = floor(p), f = p - i; return uNoise.SampleLevel(sampleruNoise, (i + f * f * (3.0 - 2.0 * f) + 0.5) / 32.0, 0).r; }
float fb(float3 p) { return vn(p) * 0.55 + vn(p * 2.1 + 7.0) * 0.28 + vn(p * 4.3 + 3.0) * 0.17; }
float hash2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
float noise2(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f); return lerp(lerp(hash2(i), hash2(i + float2(1, 0)), f.x), lerp(hash2(i + float2(0, 1)), hash2(i + float2(1, 1)), f.x), f.y); }

// Many copies of one shape in one go. The mesh holds the shape some number of times over, TEXCOORD7.x says which of them a point belongs to,
// and what differs from copy to copy lies in _ManyTex, _ManyK texels each.
Texture2D<float4> _ManyTex; float _ManyW, _ManyK, _ManyAt, _ManyCount;
float4 manyTexel(float copy, float i) { float t = (floor(copy + 0.5) + _ManyAt) * _ManyK + i, y = floor((t + 0.5) / _ManyW); return _ManyTex.Load(int3((int)(t - y * _ManyW + 0.5), (int)y, 0)); }
bool manyPast(float copy) { return floor(copy + 0.5) + _ManyAt > _ManyCount - 0.5; }
#define NOWHERE float4(2, 2, 2, 1)
struct Copy { float4 x, y, z; };
Copy copyOf(float copy) { Copy c; c.x = manyTexel(copy, 0.0); c.y = manyTexel(copy, 1.0); c.z = manyTexel(copy, 2.0); return c; }
float3 copyPlace(Copy c, float3 p) { float4 q = float4(p, 1.0); return float3(dot(c.x, q), dot(c.y, q), dot(c.z, q)); }
float3 copyFacing(Copy c, float3 n) { n /= float3(dot(float3(c.x.x, c.y.x, c.z.x), float3(c.x.x, c.y.x, c.z.x)), dot(float3(c.x.y, c.y.y, c.z.y), float3(c.x.y, c.y.y, c.z.y)), dot(float3(c.x.z, c.y.z, c.z.z), float3(c.x.z, c.y.z, c.z.z))); return float3(dot(c.x.xyz, n), dot(c.y.xyz, n), dot(c.z.xyz, n)); }
#endif
