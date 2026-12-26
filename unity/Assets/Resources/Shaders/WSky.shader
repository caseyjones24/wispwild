// The sky: two skies, asleep and awake, thin cloud blown across it, and faint stars while the world sleeps. It lies behind everything.
Shader "Wisp/WSky" {
  Properties { _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float uDim, uSunK; float3 uSun, aTop, aHor, bTop, bHor;
    struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
    V vert(float4 v : POSITION) { V o; o.p = mul(UNITY_MATRIX_VP, float4(mul((float3x3)unity_ObjectToWorld, v.xyz), 0.0));
      #if defined(UNITY_REVERSED_Z)
        o.p.z = 0.0;
      #else
        o.p.z = o.p.w;
      #endif
      o.d = T(normalize(v.xyz)); return o; }
    float4 frag(V i) : SV_Target { float3 d = normalize(i.d); float h = clamp(d.y, -0.25, 1.0), t = pow(max(smoothstep(-0.12, 0.85, h), 1e-7), 0.55); float3 a = lerp(aHor, aTop, t), b = lerp(bHor, bTop, t);
      b += float3(1.0, 0.45, 0.25) * 0.35 * exp(-abs(h) * 7.0); // a warm band near the horizon when awake
      float3 c = lerp(a, b, uGlobal); float s = max(dot(d, uSun), 1e-6);
      c += lerp(float3(0.75, 0.8, 0.95), float3(1.0, 0.86, 0.6), uGlobal) * (pow(s, 600.0) * 1.2 * uSunK + pow(s, 14.0) * lerp(0.18, 0.5, uGlobal) * (0.4 + 0.6 * uSunK));
      [branch] if (d.y > 0.02) { float2 q = d.xz / (d.y + 0.18) * float2(1.1, 2.3) + uTime * 0.004; float f = 0.0, k = 0.5; [unroll] for (int n = 0; n < 5; n++) { f += k * noise2(q); q = float2(1.6 * q.x - 1.2 * q.y, 1.2 * q.x + 1.6 * q.y) + 3.1; k *= 0.5; }
        c = lerp(c, lerp(aHor * 1.05, lerp(bHor, float3(1.0, 0.95, 0.9), 0.55) * 1.1, uGlobal), smoothstep(0.48, 0.78, f) * smoothstep(0.02, 0.25, d.y) * lerp(0.35, 0.7, uGlobal)); }
      float2 sp = floor(d.xz / max(d.y, 0.05) * 60.0); c += step(0.9965, hash2(sp)) * smoothstep(0.1, 0.5, d.y) * (0.5 + 0.5 * sin(uTime * 2.0 + hash2(sp + 3.0) * 20.0)) * (1.0 - uGlobal) * 0.7;
      return float4(c * uDim, 1400.0); }
    ENDHLSL } } }
