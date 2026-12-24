// A tall soft column of light that shows where to go (V 0), and the mist in the bridge gate (V 1).
Shader "Wisp/Beam" { Properties { _Color ("Colour", Vector) = (1,1,1,1) _A ("Strength", Float) = 1 _Veil ("Veil", Float) = 0 } SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent+18" "DisableBatching"="True" } Pass {
    Blend One One ZWrite Off Cull Off ColorMask RGB
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float4 _Color; float _A, _Veil;
    struct A { float4 v : POSITION; float3 n : NORMAL; float4 u : TEXCOORD0; };
    struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 v : TEXCOORD2; };
    V vert(A a) { V o; float3 uw = mul(unity_ObjectToWorld, float4(a.v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.uv = a.u.xy; o.n = ToT(UnityObjectToWorldNormal(a.n)); o.v = _CamT - ToT(uw); return o; }
    float nn(float2 p) { return sin(p.x * 3.1 + _T * 0.7) * sin(p.y * 2.3 - _T * 0.5) + sin((p.x + p.y) * 4.7 + _T * 0.9) * 0.5; }
    float4 frag(V i) : SV_Target { if (_Veil > 0.5) { float2 u = i.uv; float e = smoothstep(0.0, 0.18, u.x) * (1.0 - smoothstep(0.82, 1.0, u.x)) * smoothstep(0.0, 0.1, u.y) * (1.0 - smoothstep(0.75, 1.0, u.y)), m = 0.45 + 0.3 * nn(u * 3.0) + 0.15 * nn(u * 7.0 + 3.0); return float4(max(0.0, lerp(float3(0.55, 0.65, 0.85), float3(1.0, 0.92, 0.8), u.y) * m * e * 1.4 * _A), 1.0); }
      float edge = pow(max(abs(dot(normalize(i.n), normalize(i.v))), 0.0001), 1.5), up = pow(max(1.0 - i.uv.y, 0.0001), 1.4), wave = 0.75 + 0.25 * sin(_T * 2.0 - i.uv.y * 9.0); return float4(_Color.rgb * edge * up * wave * 0.55 * _A, 1.0); }
    ENDHLSL } } }
