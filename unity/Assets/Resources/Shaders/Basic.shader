// Flat colour with no light on it: flames, coals, petals, far silhouettes, beams. Also soft glows that always face you (GLOW).
Shader "Wisp/Basic" {
  Properties { _Color ("Colour", Vector) = (1,1,1,1) _Glow ("Soft disc", Float) = 0 _FogK ("Fog", Float) = 1 _Deep ("Depth", Float) = 0 _Fade ("Half length of a light beam", Float) = 0
    [Enum(UnityEngine.Rendering.BlendMode)] _Src ("Src", Float) = 1 [Enum(UnityEngine.Rendering.BlendMode)] _Dst ("Dst", Float) = 0 _ZW ("ZWrite", Float) = 1 [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 }
  SubShader { Tags { "RenderType"="Transparent" "Queue"="Transparent" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZW] Cull [_Cull] ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float4 _Color; float _Glow, _FogK, _Deep, _Fade;
    struct A { float4 v : POSITION; float4 c : COLOR; };
    struct V { float4 p : SV_POSITION; float d : TEXCOORD0; float4 c : TEXCOORD1; float2 q : TEXCOORD2; float3 l : TEXCOORD3; float3 e : TEXCOORD4; };
    V vert(A a) { V o; float3 uw;
      if (_Glow > 0.5) { float3 c = unity_ObjectToWorld._m03_m13_m23; float2 s = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21)); uw = c + UNITY_MATRIX_V[0].xyz * a.v.x * s.x + UNITY_MATRIX_V[1].xyz * a.v.y * s.y; }
      else uw = mul(unity_ObjectToWorld, float4(a.v.xyz, 1.0)).xyz;
      o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.d = viewDepth(uw); o.c = a.c * _Color; o.q = a.v.xy * 2.0; o.l = a.v.xyz; o.e = _CamT - ToT(uw); return o; }
    float ramp(float r, float mid, float at) { return r < at ? lerp(1.0, mid, r / at) : lerp(mid, 0.0, saturate((r - at) / (1.0 - at))); }
    float4 frag(V i) : SV_Target { float a = i.c.a; float3 c = i.c.rgb;
      if (_Glow > 0.5) { float r = length(i.q); if (_Glow < 1.5) a *= ramp(r, 0.35, 0.35); // the plain glow
        else if (_Glow < 2.5) a *= r < 0.25 ? lerp(1.0, 0.45, r / 0.25) : r < 0.6 ? lerp(0.45, 0.12, (r - 0.25) / 0.35) : lerp(0.12, 0.0, saturate((r - 0.6) / 0.4)); // the sun's corona
        else if (_Glow < 3.5) { a *= 1.0 - smoothstep(0.8, 0.86, r); c *= lerp(1.0, 0.7, smoothstep(0.5, 0.8, r)); } // the sun's disc
        else a *= 1.0 - smoothstep(0.7, 1.0, r); } // the dark before it
      if (_Fade > 0.5) { float3 n = ToT(mul((float3x3)unity_ObjectToWorld, float3(i.l.x, 0.0001, i.l.z))); // the lighthouse's beam: soft at its sides, gone before its end
        a *= 1.7 * pow(saturate((i.l.y + _Fade) / (2.0 * _Fade)), 1.3) * pow(abs(dot(normalize(n), normalize(i.e))), 1.6); }
      if (_FogK > 0.5) c = fogged(c, i.d); return float4(c, _Deep > 0.5 ? i.d : a); }
    ENDHLSL } } }
