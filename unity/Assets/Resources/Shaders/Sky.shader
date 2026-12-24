Shader "Wisp/Sky" { SubShader { Tags { "RenderType"="Background" "Queue"="Background" } Pass {
    ZWrite Off Cull Off ZTest LEqual
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float3 _ATop, _AHor, _BTop, _BHor, _SkySun;
    struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
    V vert(float4 v : POSITION) { V o; float3 uw = mul(unity_ObjectToWorld, float4(v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.d = ToT(v.xyz); return o; }
    float4 frag(V i) : SV_Target { float3 d = normalize(i.d); float G = _SkyWarm, h = clamp(d.y, -0.25, 1.0), t = pow(max(smoothstep(-0.12, 0.85, h), 0.0001), 0.55); float3 a = lerp(_AHor, _ATop, t), b = lerp(_BHor, _BTop, t);
      b += float3(1.0, 0.45, 0.25) * 0.35 * exp(-abs(h) * 7.0); float3 c = lerp(a, b, G); float s = max(dot(d, _SkySun), 0.0001); float3 sc = lerp(float3(0.75, 0.8, 0.95), float3(1.0, 0.86, 0.6), G);
      c += sc * (pow(s, 600.0) * 1.2 * _SunK + pow(s, 14.0) * lerp(0.18, 0.5, G) * (0.4 + 0.6 * _SunK));
      if (d.y > 0.02) { float2 q = d.xz / (d.y + 0.18) * float2(1.1, 2.3) + _T * 0.004; float f = 0.0, w = 0.5; [unroll] for (int k = 0; k < 5; k++) { f += w * noise2(q); q = float2(1.6 * q.x - 1.2 * q.y, 1.2 * q.x + 1.6 * q.y) + 3.1; w *= 0.5; }
        float cl = smoothstep(0.48, 0.78, f) * smoothstep(0.02, 0.25, d.y); c = lerp(c, lerp(_AHor * 1.05, lerp(_BHor, float3(1.0, 0.95, 0.9), 0.55) * 1.1, G), cl * lerp(0.35, 0.7, G)); }
      float2 sp = floor(d.xz / max(d.y, 0.05) * 60.0); float st = step(0.9965, hash2(sp)) * smoothstep(0.1, 0.5, d.y) * (0.5 + 0.5 * sin(_T * 2.0 + hash2(sp + 3.0) * 20.0)); c += st * (1.0 - G) * 0.7;
      return float4(c, 2000.0); }
    ENDHLSL } } }
