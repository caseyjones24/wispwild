// Eyes, drawn on a small patch of the face: the ball, the iris that looks about, the lids that blink, the lashes.
Shader "Wisp/Eye" {
  Properties { _Iris ("Iris", Vector) = (0.2,0.08,0.01,1) _Skin ("Skin", Vector) = (0.8,0.5,0.4,1) _Lid ("Lids", Vector) = (0.56,0.52,0,0) _Open ("Open", Float) = 1 _Lash ("Lash", Float) = 0 _Gaze ("Gaze", Vector) = (0,0,0,0) _Always ("Never grey", Float) = 0 }
  SubShader { Tags { "RenderType"="Transparent" "Queue"="Geometry+10" } Pass {
    Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ColorMask RGB Offset -2, -1
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float4 _Iris, _Skin, _Lid, _Gaze; float _Open, _Lash, _Always;
    struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : COLOR; };
    struct V { float4 p : SV_POSITION; float4 tw : TEXCOORD0; float3 tn : TEXCOORD1; float3 c : TEXCOORD2; };
    V vert(A a) { V o; float3 uw = mul(unity_ObjectToWorld, float4(a.v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.tw = float4(ToT(uw), viewDepth(uw)); o.tn = ToT(UnityObjectToWorldNormal(a.n)); o.c = a.c.rgb; return o; }
    float4 frag(V i) : SV_Target {
      float2 uv = (i.c.rg - 0.5) * 2.0; float sd = i.c.b * 2.0 - 1.0, px = max(fwidth(uv.x), fwidth(uv.y)) * 1.2 + 0.006; float2 p = uv - float2(0.0, -0.03); float3 I = _Iris.rgb, S = _Skin.rgb;
      float ball = length(p / float2(0.66, 0.74)), top = 0.74 * sqrt(max(0.0, 1.0 - p.x * p.x / 0.4356));
      float lidY = lerp(-0.30 - 0.18 * (1.0 - p.x * p.x), min(top, _Lid.x + 0.10 * (1.0 - 2.2 * p.x * p.x) + _Lid.z * p.x * sd), _Open), lowY = max(-top, -_Lid.y + 0.14 * (1.0 - 2.4 * p.x * p.x) - 0.14);
      lowY = min(lowY, lidY); float inB = 1.0 - smoothstep(1.0 - px, 1.0 + px, ball); float2 q = p - float2(0.02, 0.05) - _Gaze.xy; float ir = length(q / float2(0.46, 0.57));
      float3 c = float3(1.0, 0.975, 0.94) * lerp(1.0, 0.70, smoothstep(lidY - 0.42, lidY + 0.02, p.y)), iris = lerp(I * 0.72, I * 1.9 + 0.06, (1.0 - smoothstep(-0.5, 0.25, q.y)) * (1.0 - ir * 0.5));
      c = lerp(c, I * 0.22, 1.0 - smoothstep(1.0 - px * 2.0, 1.0 + px * 2.0, ir)); c = lerp(c, iris, 1.0 - smoothstep(0.86 - px * 2.0, 0.86 + px * 2.0, ir)); c = lerp(c, float3(0.012, 0.006, 0.005), 1.0 - smoothstep(0.50 - px * 2.0, 0.50 + px * 2.0, ir));
      c = lerp(c, 1.0, 1.0 - smoothstep(1.0 - px * 6.0, 1.0 + px * 6.0, length((q - float2(0.15, 0.25)) / float2(0.155, 0.185)))); c = lerp(c, float3(1.0, 0.95, 0.85), 0.85 * (1.0 - smoothstep(1.0 - px * 9.0, 1.0 + px * 9.0, length((q - float2(-0.13, -0.25)) / float2(0.075, 0.09)))));
      float lid = smoothstep(lidY - px, lidY + px, p.y), low = 1.0 - smoothstep(lowY - px, lowY + px, p.y); c = lerp(c, S * 0.86, max(lid, low));
      float wd = 0.030 + 0.050 * pow(max(0.0001, 1.0 - p.x * p.x / 0.49), 0.7), lineK = (1.0 - smoothstep(wd - px, wd + px, abs(p.y - lidY - 0.02))) * (1.0 - smoothstep(0.66, 0.70, abs(p.x)));
      float under = (1.0 - smoothstep(0.012, 0.012 + px * 1.5, abs(p.y - lowY))) * inB * 0.55, a = inB; c = lerp(c, S * float3(0.52, 0.32, 0.30), under);
      if (_Lash > 0.5) { float2 o = float2(p.x * sd, p.y - lidY); [unroll] for (int j = 0; j < 2; j++) { float k = j; float2 a0 = float2(0.50 + 0.10 * k, -0.02 - 0.10 * k), ba = float2(0.20, 0.17 - 0.07 * k), pa = o - a0; float h = saturate(dot(pa, ba) / dot(ba, ba)); lineK = max(lineK, 1.0 - smoothstep(0.034 * (1.0 - h) - px * 0.5, 0.034 * (1.0 - h) + px, length(pa - ba * h))); } }
      c = lerp(c, float3(0.034, 0.012, 0.007), lineK); a = max(a, lineK); clip(a - 0.02);
      float3 n = normalize(i.tn), tw = i.tw.xyz; float nl = saturate(dot(n, _SunDir)), sh = nl > 0.0 ? sunShadow(tw, n) : 0.0; float3 col = c / PI * (_SunCol * nl * sh + hemiLight(n)) * 1.05 + c * 0.10;
      col = lerp(applyAsleep(col, tw), col, _Always); return float4(fogged(col, i.tw.w), a); }
    ENDHLSL } } }
