// Sparks: half added light, half cover, so they show against bright mist too. One mesh, rebuilt by Fx.cs each frame.
Shader "Wisp/Particle" { SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent+20" } Pass {
    Blend One OneMinusSrcAlpha ZWrite Off Cull Off ColorMask RGB
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    struct A { float4 v : POSITION; float4 c : COLOR; float4 d : TEXCOORD0; }; // d: corner, size
    struct V { float4 p : SV_POSITION; float4 c : TEXCOORD0; float2 q : TEXCOORD1; };
    V vert(A a) { V o; float3 uw = a.v.xyz + (UNITY_MATRIX_V[0].xyz * a.d.x + UNITY_MATRIX_V[1].xyz * a.d.y) * a.d.z; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.c = a.c; o.q = a.d.xy * 2.0; return o; }
    float4 frag(V i) : SV_Target { float r = length(i.q), t = r < 0.35 ? lerp(1.0, 0.35, r / 0.35) : lerp(0.35, 0.0, saturate((r - 0.35) / 0.65)), k = t * i.c.a; return float4(i.c.rgb * k * 1.15, k * 0.6); }
    ENDHLSL } } }
