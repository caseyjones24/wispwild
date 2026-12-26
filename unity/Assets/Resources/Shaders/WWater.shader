// Ponds and lakes.
Shader "Wisp/WWater" {
  Properties { _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float uR;
    struct V { float4 p : SV_POSITION; float4 q : TEXCOORD0; float2 l : TEXCOORD1; };
    V vert(float4 v : POSITION) { V o; float3 uw = worldOf(v.xyz); o.p = clipOf(uw); o.q = float4(T(uw), depthOf(uw)); o.l = v.xz; return o; }
    float4 frag(V i) : SV_Target { float2 p = i.q.xz; float n = noise2(p * 0.9 + uTime * 0.35) + noise2(p * 2.1 - uTime * 0.5) * 0.5, lines = smoothstep(0.86, 0.93, frac(n * 2.2 + uTime * 0.08)), edge = smoothstep(uR * 0.72, uR * 0.98, length(i.l));
      float3 c = lerp(float3(0.07, 0.42, 0.55), float3(0.25, 0.78, 0.80), edge * 0.8 + n * 0.12) + float3(0.9, 1.0, 1.0) * (lines * 0.35 + smoothstep(0.9, 1.0, edge + n * 0.12) * 0.5);
      return result(applyAsleep(c, i.q.xyz), 0.88, i.q.w); }
    ENDHLSL } } }
