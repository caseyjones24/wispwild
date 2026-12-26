// Eyes.
Shader "Wisp/WEye" {
  Properties { _Color ("Colour, and how solid", Vector) = (1,1,1,1) _Emissive ("Glow", Vector) = (0,0,0,0) _Map ("Picture", 2D) = "white" {} _MapST ("Picture's scale and shift", Vector) = (1,1,0,0) _Rough ("Rough", Float) = 1 _Metal ("Metal", Float) = 0 _EnvK ("Mirrored sky", Float) = 0
    _VC ("Colours in the shape", Float) = 0 _Flat ("Flat faces", Float) = 0 _Take ("Takes shadows", Float) = 1 _Raw ("Never grey", Float) = 0 _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1
    _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] ColorMask [_Mask] Offset [_Offset], 0
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #define K_EYE 1
    #include "W.cginc"
    // Worked out on a small patch of the face, whose colour says where on it a point is: the ball, the iris that looks about, the lids that blink, the lashes.
    float uOpen, uLash; float2 uGaze; float3 uIris, uSkin, uLid;
    float ring(float at, float soft, float r) { return 1.0 - smoothstep(at - soft, at + soft, r); }
    float4 eye(float3 vc) {
      float2 uv = (vc.rg - 0.5) * 2.0; float sd = vc.b * 2.0 - 1.0, px = max(fwidth(uv.x), fwidth(uv.y)) * 1.2 + 0.006; float2 p = uv - float2(0.0, -0.03); // sd: 1 the left eye, -1 the right
      float ball = length(p / float2(0.66, 0.74)), top = 0.74 * sqrt(max(0.0, 1.0 - p.x * p.x / 0.4356));
      float lidY = lerp(-0.30 - 0.18 * (1.0 - p.x * p.x), min(top, uLid.x + 0.10 * (1.0 - 2.2 * p.x * p.x) + uLid.z * p.x * sd), uOpen), lowY = min(max(-top, -uLid.y + 0.14 * (1.0 - 2.4 * p.x * p.x) - 0.14), lidY);
      float a = ring(1.0, px, ball); float2 q = p - float2(0.02, 0.05) - uGaze; float ir = length(q / float2(0.46, 0.57));
      float3 c = float3(1.0, 0.975, 0.94) * lerp(1.0, 0.70, smoothstep(lidY - 0.42, lidY + 0.02, p.y)), iris = lerp(uIris * 0.72, uIris * 1.9 + 0.06, (1.0 - smoothstep(-0.5, 0.25, q.y)) * (1.0 - ir * 0.5));
      c = lerp(c, uIris * 0.22, ring(1.0, px * 2.0, ir)); c = lerp(c, iris, ring(0.86, px * 2.0, ir)); c = lerp(c, float3(0.012, 0.006, 0.005), ring(0.50, px * 2.0, ir));
      c = lerp(c, 1.0, ring(1.0, px * 6.0, length((q - float2(0.15, 0.25)) / float2(0.155, 0.185)))); c = lerp(c, float3(1.0, 0.95, 0.85), 0.85 * ring(1.0, px * 9.0, length((q - float2(-0.13, -0.25)) / float2(0.075, 0.09))));
      c = lerp(c, uSkin * 0.86, max(smoothstep(lidY - px, lidY + px, p.y), ring(lowY, px, p.y)));
      float wd = 0.030 + 0.050 * pow(max(0.0001, 1.0 - p.x * p.x / 0.49), 0.7), ink = ring(wd, px, abs(p.y - lidY - 0.02)) * (1.0 - smoothstep(0.66, 0.70, abs(p.x)));
      c = lerp(c, uSkin * float3(0.52, 0.32, 0.30), (1.0 - smoothstep(0.012, 0.012 + px * 1.5, abs(p.y - lowY))) * a * 0.55);
      if (uLash > 0.5) { float2 o = float2(p.x * sd, p.y - lidY); [unroll] for (int i = 0; i < 2; i++) { float k = i; float2 ba = float2(0.20, 0.17 - 0.07 * k), pa = o - float2(0.50 + 0.10 * k, -0.02 - 0.10 * k); float h = saturate(dot(pa, ba) / dot(ba, ba)), w = 0.034 * (1.0 - h); ink = max(ink, 1.0 - smoothstep(w - px * 0.5, w + px, length(pa - ba * h))); } }
      return float4(lerp(c, float3(0.034, 0.012, 0.007), ink), max(a, ink)); }
    #include "WSurf.cginc"
    ENDHLSL } } }
