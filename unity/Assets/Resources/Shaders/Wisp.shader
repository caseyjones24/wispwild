// The body of a wisp (FL 0) and the little flame on a staff (FL 1): lit from inside, with a bright rim.
Shader "Wisp/Wisp" { Properties { _C ("Colour", Vector) = (1,1,1,1) _D ("Dark", Vector) = (1,1,1,1) _Hot ("Hot", Vector) = (1,1,1,1) _K ("Core", Float) = 0.6 _Wob ("Wobble", Float) = 0 _Op ("Opacity", Float) = 1 _Flash ("Flash", Float) = 0 _Fl ("Flame", Float) = 0 _Size ("Size", Float) = 1 _Al ("Alpha", Float) = 0.9 _Lean ("Lean", Vector) = (0,0,0,0) }
  SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent" "DisableBatching"="True" } Pass {
    Blend SrcAlpha OneMinusSrcAlpha ZWrite On ColorMask RGB
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float4 _C, _D, _Hot, _Lean; float _K, _Wob, _Op, _Flash, _Fl, _Size, _Al;
    struct A { float4 v : POSITION; float3 n : NORMAL; };
    struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 v : TEXCOORD1; float y : TEXCOORD2; };
    V vert(A a) { V o; float3 p = ToT(a.v.xyz); float t = _T;
      if (_Fl > 0.5) { p *= _Size; float h = saturate((a.v.y + 0.045) / 0.15); o.y = h; p.x += h * h * (0.020 * sin(h * 5.0 + t * 7.0) + _Lean.x); p.z += h * h * (0.014 * cos(h * 6.0 + t * 5.3) + _Lean.y); p.y *= 1.0 + 0.08 * sin(t * 11.0); }
      else { float h = max(0.0, p.y); p.x += sin(t * 7.0 + p.y * 7.0) * _Wob * h; p.z += cos(t * 5.6 + p.y * 6.0) * _Wob * h * 0.7; o.y = a.v.y; }
      float3 uw = mul(unity_ObjectToWorld, float4(ToT(p), 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.n = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(a.n)); o.v = -mul(UNITY_MATRIX_V, float4(uw, 1.0)).xyz; return o; }
    float4 frag(V i) : SV_Target { float3 n = normalize(i.n), v = normalize(i.v); float f = saturate(dot(n, v)); // both in the camera's own space
      if (_Fl > 0.5) return float4(_C.rgb, _Al * smoothstep(0.05, 0.55, f) * (1.0 - smoothstep(0.7, 1.0, i.y)));
      float up = n.y * 0.5 + 0.5; float3 c = lerp(_D.rgb, _C.rgb, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); c = lerp(c, _Hot.rgb, _K * smoothstep(0.35, 1.0, f) * (1.0 - smoothstep(-0.3, 0.35, i.y))); c += _Hot.rgb * pow(max(1.0 - f, 0.0001), 2.5) * 0.35; c += 0.85 * pow(max(0.0001, dot(n, normalize(float3(-0.35, 0.75, 0.55)))), 26.0) * 0.45; return float4(lerp(c, 1.0, _Flash * 0.45), _Op); }
    ENDHLSL } } }
