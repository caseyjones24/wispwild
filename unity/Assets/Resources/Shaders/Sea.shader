Shader "Wisp/Sea" { SubShader { Tags { "RenderType"="Background" "Queue"="Background+20" } Pass {
    ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha ColorMask RGB
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float3 _SeaA, _SeaB, _SeaAS, _SeaBS;
    struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
    V vert(float4 v : POSITION) { V o; float3 uw = mul(unity_ObjectToWorld, float4(v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.w = ToT(uw); return o; }
    float fbm(float2 p) { float v = 0.0, a = 0.5; [unroll] for (int i = 0; i < 4; i++) { v += a * noise2(p); p = p * 2.03 + 7.1; a *= 0.5; } return v; }
    float4 frag(V i) : SV_Target { float2 p = i.w.xz * 0.012 + float2(_T * 0.006, _T * 0.003); float n = fbm(p) * 0.65 + fbm(p * 2.7 - _T * 0.004) * 0.35, puff = smoothstep(0.32, 0.72, n);
      float3 c = lerp(lerp(_SeaAS, _SeaBS, _SkyWarm), lerp(_SeaA, _SeaB, _SkyWarm), puff); return float4(c, lerp(0.82, 1.0, puff) * (1.0 - smoothstep(500.0, 900.0, length(i.w.xz - _CamT.xz)))); }
    ENDHLSL } } }
