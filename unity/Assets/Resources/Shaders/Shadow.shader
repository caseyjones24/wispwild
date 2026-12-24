// What the sun's camera draws everything with: depth only, and the sway of the leaves.
Shader "Wisp/Shadow" { SubShader { Tags { "RenderType"="Opaque" } Pass {
    Cull Off ColorMask 0 Offset 1.5, 1.5
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_instancing
    #include "UnityCG.cginc"
    struct A { float4 v : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
    float4 vert(A a) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(a); return mul(UNITY_MATRIX_VP, float4(mul(unity_ObjectToWorld, float4(a.v.xyz, 1.0)).xyz, 1.0)); }
    float4 frag() : SV_Target { return 0; }
    ENDHLSL } } }
