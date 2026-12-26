// The Lantern Sea: water you sail on. The waves are the same sum boat.js works out (WAVES, Sea.height), so a hull sits where you see the water.
Shader "Wisp/WLantern" {
  Properties { _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float uR, uSeaT; float4 uSw[2], uSa;
    struct V { float4 p : SV_POSITION; float4 q : TEXCOORD0; float2 l : TEXCOORD1; float3 h : TEXCOORD2; }; // h: how deep, how high the wave is, how high the swell
    float swell(float3 p, float4 s, float a) { float2 d = p.xz - s.xy; float u = dot(d, s.zw), c = d.x * s.w - d.y * s.z; return a * exp(-u * u / 22.0 - c * c / 150.0); }
    V vert(float4 v : POSITION, float deep : TEXCOORD0) { V o; float3 p = T(v.xyz); float e = smoothstep(0.0, 5.0, deep), h = (sin(p.x * 0.17 + p.z * 0.11 - uSeaT * 1.3) + 0.6 * sin(p.x * -0.1 + p.z * 0.2 - uSeaT * 1.7)) * e, s = (swell(p, uSw[0], uSa.x) + swell(p, uSw[1], uSa.y)) * e;
      o.l = p.xz; o.h = float3(deep, h, s); p.y += h + s; float3 uw = worldOf(T(p)); o.p = clipOf(uw); o.q = float4(T(uw), depthOf(uw)); return o; }
    float4 frag(V i) : SV_Target { if (length(i.l) > uR) discard; float2 p = i.q.xz; float n = noise2(p * 0.45 + uTime * 0.3) + noise2(p * 1.1 - uTime * 0.4) * 0.5, lines = smoothstep(0.87, 0.94, frac(n * 2.0 + uTime * 0.07));
      float3 nn = normalize(cross(ddx(i.q.xyz - _CamT), ddy(i.q.xyz - _CamT))); if (nn.y < 0.0) nn = -nn; float lit = dot(nn, normalize(float3(-0.5, 0.75, 0.42)));
      float sh = 1.0 - smoothstep(0.0, 4.6, i.h.x); float3 c = lerp(float3(0.045, 0.33, 0.50), float3(0.26, 0.76, 0.76), saturate(sh * 0.85 + i.h.y * 0.13 + 0.12)); c *= 0.62 + 0.55 * lit;
      float foam = smoothstep(0.75, 1.5, i.h.y + n * 0.45 - 0.2) * 0.35 + smoothstep(0.55, 0.9, sh + n * 0.16) * 0.5 + smoothstep(1.2, 3.0, i.h.z + n) * 0.6;
      c += float3(0.8, 0.95, 1.0) * (lines * 0.22 + clamp(foam, 0.0, 0.85));
      return result(applyAsleep(c, i.q.xyz), 0.93, i.q.w); }
    ENDHLSL } } }
