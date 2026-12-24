// Five corners a blade. The mesh holds where a blade stands; its shape, lean and sway are made here.
Shader "Wisp/Grass" { SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry+1" } Pass {
    Cull Off
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    struct A { float4 v : POSITION; float4 c : COLOR; float4 d : TEXCOORD0; }; // d: turn, height, up the blade, across it
    struct V { float4 p : SV_POSITION; float4 tw : TEXCOORD0; float4 c : TEXCOORD1; float3 k : TEXCOORD2; };
    V vert(A a) { V o; float3 root = ToT(a.v.xyz), p = root; float ang = a.d.x, h = a.d.y, t = a.d.z; float2 dir = float2(cos(ang), sin(ang));
      p.xz += dir * a.d.w * 0.066 * (1.0 + 1.3 * smoothstep(18.0, 70.0, distance(p.xz, _Player.xz))) * (1.0 - t * 0.15); p.xz += float2(-dir.y, dir.x) * t * t * h * 0.38; p.y += t * h;
      float sway = sin(_T * 1.8 + p.x * 0.35 + p.z * 0.28 + ang * 3.0) * 0.16 + sin(_T * 0.7 + p.x * 0.07 - p.z * 0.05) * 0.22; p.xz += float2(0.85, 0.35) * sway * t * t * h;
      float2 d = p.xz - _Player.xz; float pd = length(d), push = (1.0 - smoothstep(0.2, 1.7, pd)) * t * step(abs(root.y - _Player.y), 1.5); p.xz += d / max(pd, 0.001) * push * 0.6; p.y -= push * 0.35 * h;
      float3 uw = ToT(p); o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.tw = float4(p, viewDepth(uw)); o.c = float4(a.c.rgb * a.c.rgb * (0.88 + 0.24 * frac(ang * 7.31)), t); o.k = float3(sunShadow(root + float3(0, 0.25, 0), float3(0, 1, 0)), asleepK(p), 0); return o; }
    float4 frag(V i) : SV_Target { float t = i.c.a, sh = i.k.x; float3 p = i.tw.xyz, c = (i.c.rgb * lerp(0.5, 1.24, t) + float3(0.07, 0.06, 0.0) * t * t) * _ULight;
      c = lerp(dot(c, float3(0.3, 0.59, 0.11)), c, 0.86) * float3(1.04, 0.95, 0.9); c = lerp(c, c * float3(1.35, 0.95, 0.5), 0.3 * t * smoothstep(0.35, 0.8, sin(p.x * 0.21) * sin(p.z * 0.17 + 1.3) * 0.5 + 0.5));
      c *= lerp(float3(0.42, 0.47, 0.6), 1.0, sh); c += c * float3(1.0, 0.85, 0.3) * pow(max(0.0001, dot(_SunDir, normalize(p - _CamT))), 3.0) * t * 0.7 * sh;
      float3 grey = dot(c, float3(0.299, 0.587, 0.114)) * float3(0.74, 0.84, 1.06) * 0.95 + float3(0.012, 0.016, 0.03); return float4(fogged(lerp(grey, c, i.k.y), i.tw.w), i.tw.w); }
    ENDHLSL } } }
