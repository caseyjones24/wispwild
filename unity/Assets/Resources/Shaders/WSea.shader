// The sea of clouds far below the islands.
Shader "Wisp/WSea" {
  Properties { _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] ColorMask [_Mask] Offset [_Offset], 0
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float uDim; float3 aCol, bCol, aSh, bSh;
    struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
    V vert(float4 v : POSITION) { V o; float3 uw = worldOf(v.xyz); o.p = clipOf(uw); o.w = T(uw); return o; }
    float fbm(float2 p) { float v = 0.0, a = 0.5; [unroll] for (int i = 0; i < 4; i++) { v += a * noise2(p); p = p * 2.03 + 7.1; a *= 0.5; } return v; }
    float4 frag(V i) : SV_Target { float2 p = i.w.xz * 0.012 + float2(uTime * 0.006, uTime * 0.003); float puff = smoothstep(0.32, 0.72, fbm(p) * 0.65 + fbm(p * 2.7 - uTime * 0.004) * 0.35);
      return float4(lerp(lerp(aSh, bSh, uGlobal), lerp(aCol, bCol, uGlobal), puff) * uDim, lerp(0.82, 1.0, puff) * (1.0 - smoothstep(500.0, 900.0, length(i.w.xz - _CamT.xz)))); }
    ENDHLSL } } }
