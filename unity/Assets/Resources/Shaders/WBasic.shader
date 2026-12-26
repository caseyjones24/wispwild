// Flat colour or a picture, with no light on it: flames, petals, lines, rings, far silhouettes; and sprites, which always face you.
Shader "Wisp/WBasic" {
  Properties { _Color ("Colour, and how solid", Vector) = (1,1,1,1) _Map ("Picture", 2D) = "white" {} _MapST ("Picture's scale and shift", Vector) = (1,1,0,0) _VC ("Colours in the shape", Float) = 0 _Raw ("Never grey", Float) = 1 _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Sprite ("Always faces you", Float) = 0 _Turn ("A sprite's turn and middle", Vector) = (0,0.5,0.5,0)
    _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_local _ MANY
    #include "W.cginc"
    float4 _Color, _MapST, _Turn; float _VC, _Raw, _Sprite; Texture2D _Map; SamplerState sampler_Map;
    struct A { float4 v : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0;
      #if MANY
        float copy : TEXCOORD7;
      #endif
    };
    struct V { float4 p : SV_POSITION; float4 q : TEXCOORD0; float4 c : TEXCOORD1; float2 uv : TEXCOORD2; };
    V vert(A a) { V o; float3 v = a.v.xyz, uw; o.c = float4(_VC > 0.5 ? a.c.rgb : 1.0, 1.0) * _Color;
      #if MANY
        v = T(copyPlace(copyOf(a.copy), T(v))); o.c.rgb *= manyTexel(a.copy, 3.0).rgb;
      #endif
      if (_Sprite > 0.5) { float2 s, e = (v.xy - (_Turn.yz - 0.5)) * float2(length(mul((float3x3)unity_ObjectToWorld, float3(1, 0, 0))), length(mul((float3x3)unity_ObjectToWorld, float3(0, 1, 0)))); sincos(_Turn.x, s.x, s.y); e = float2(s.y * e.x - s.x * e.y, s.x * e.x + s.y * e.y);
        uw = worldOf(0.0) + UNITY_MATRIX_V[0].xyz * e.x + UNITY_MATRIX_V[1].xyz * e.y; }
      else uw = worldOf(v);
      o.p = clipOf(uw); o.q = float4(T(uw), depthOf(uw)); o.uv = a.uv * _MapST.xy + _MapST.zw;
      #if MANY
        if (manyPast(a.copy)) o.p = NOWHERE;
      #endif
      return o; }
    float4 frag(V i) : SV_Target { float4 c = i.c * _Map.Sample(sampler_Map, i.uv); [branch] if (_Raw < 0.5) c.rgb = applyAsleep(c.rgb, i.q.xyz); return result(c.rgb, c.a, i.q.w); }
    ENDHLSL } } }
