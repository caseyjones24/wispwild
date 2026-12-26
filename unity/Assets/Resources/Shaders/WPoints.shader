// Points: sparks (_Spark) and stars, each a small square that faces you. The shape holds four corners a point, all in the same place, and TEXCOORD7.x
// says which corner. With _Spark at 2 they are the lights of Duskmoor, each with its colour (aC, TEXCOORD1) and size (aS, TEXCOORD2). aDat (TEXCOORD2) is a spark's size and strength; a star's size is _Size, in dots of the picture, or if _Atten smaller further off.
Shader "Wisp/WPoints" {
  Properties { _Color ("Colour, and how solid", Vector) = (1,1,1,1) _Map ("Picture", 2D) = "white" {} uTex ("Spark", 2D) = "white" {} uT ("Light", 2D) = "white" {} _Spark ("Sparks", Float) = 0 _Size ("Size", Float) = 1 _Atten ("Smaller far off", Float) = 1 _VC ("Colours in the shape", Float) = 0 _FogK ("Fog", Float) = 0 _Solid ("Solid", Float) = 0
    _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float4 _Color; float _Spark, _Size, _Atten, _VC; Texture2D _Map; SamplerState sampler_Map; Texture2D uTex; SamplerState sampleruTex; Texture2D uT; SamplerState sampleruT;
    struct A { float4 v : POSITION; float4 c : COLOR; float3 light : TEXCOORD1; float2 d : TEXCOORD2; float corner : TEXCOORD7; };
    struct V { float4 p : SV_POSITION; float d : TEXCOORD0; float4 c : TEXCOORD1; float2 uv : TEXCOORD2; };
    V vert(A a) { V o; float3 uw = worldOf(a.v.xyz); float z = depthOf(uw), H = _ScreenParams.y, dots = _Spark > 1.5 ? a.d.x * H * 0.9 / max(z, 1.0) : _Spark > 0.5 ? a.d.x * H * 0.9 / max(z, 0.1) : _Size * (_Atten > 0.5 ? H * 0.5 / z : 1.0); float2 e = float2(a.corner > 0.5 && a.corner < 2.5 ? 1.0 : 0.0, a.corner > 1.5 ? 1.0 : 0.0);
      e -= 0.5; o.uv = e + 0.5; e *= dots / H * 2.0 * z / abs(UNITY_MATRIX_P._m11); uw += UNITY_MATRIX_V[0].xyz * e.x + UNITY_MATRIX_V[1].xyz * e.y; o.p = clipOf(uw); o.d = z; o.c = float4(_Spark > 1.5 ? a.light : _Spark > 0.5 || _VC > 0.5 ? a.c.rgb : 1.0, a.d.y); return o; }
    float4 frag(V i) : SV_Target {
      if (_Spark > 1.5) { float a = uT.SampleLevel(sampleruT, i.uv, 0).a, k = 1.0 - smoothstep(0.05, 0.35, length(i.uv - 0.5)); return float4(lerp(i.c.rgb, float3(1.0, 0.96, 0.8), k * 0.8) * (a * 0.7 + k * 0.9), 1.0); }
      if (_Spark > 0.5) { float k = uTex.SampleLevel(sampleruTex, i.uv, 0).a * i.c.a; return float4(i.c.rgb * k * 1.15, k * 0.6); } float4 c = float4(i.c.rgb, 1.0) * _Color * _Map.SampleLevel(sampler_Map, i.uv, 0); return result(c.rgb, c.a, i.d); }
    ENDHLSL } } }
