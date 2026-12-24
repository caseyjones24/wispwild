Shader "Wisp/Water" { Properties { _R ("Radius", Float) = 9.5 } SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent-10" } Pass {
    Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ColorMask RGB
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float _R;
    struct V { float4 p : SV_POSITION; float4 tw : TEXCOORD0; float2 l : TEXCOORD1; };
    V vert(float4 v : POSITION) { V o; float3 uw = mul(unity_ObjectToWorld, float4(v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.tw = float4(ToT(uw), viewDepth(uw)); o.l = v.xz; return o; }
    float4 frag(V i) : SV_Target { float2 p = i.tw.xz; float n = noise2(p * 0.9 + _T * 0.35) + noise2(p * 2.1 - _T * 0.5) * 0.5, lines = smoothstep(0.86, 0.93, frac(n * 2.2 + _T * 0.08)), edge = smoothstep(_R * 0.72, _R * 0.98, length(i.l));
      float3 c = lerp(float3(0.07, 0.42, 0.55), float3(0.25, 0.78, 0.80), edge * 0.8 + n * 0.12); c += float3(0.9, 1.0, 1.0) * (lines * 0.35 + smoothstep(0.9, 1.0, edge + n * 0.12) * 0.5); return float4(fogged(applyAsleep(c, i.tw.xyz), i.tw.w), 0.88); }
    ENDHLSL } } }
