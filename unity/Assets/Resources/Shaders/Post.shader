// The finish. The scene comes in with how far away each point is in its alpha. 0: contact shade. 1: what is bright enough to bloom.
// 2, 3: spread it (down, up). 4: put it together, grade it, and bring it to the screen the way the browser version does (ACES).
Shader "Wisp/Post" { Properties { _MainTex ("", 2D) = "black" {} } SubShader { ZWrite Off ZTest Always Cull Off
    HLSLINCLUDE
    #pragma target 4.0
    #include "UnityCG.cginc"
    Texture2D _MainTex, _Ao, _Bloom; SamplerState sampler_MainTex, sampler_Ao, sampler_Bloom; float4 _MainTex_TexelSize, _AoPx; float4 _Tan; float _BloomK, _AoK;
    struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
    V vert(float4 v : POSITION, float2 uv : TEXCOORD0) { V o; o.p = UnityObjectToClipPos(v); o.uv = uv; return o; }
    float zAt(float2 uv) { return _MainTex.SampleLevel(sampler_MainTex, uv, 0).a; }
    float3 pos(float2 uv) { float z = zAt(uv); return float3((uv * 2.0 - 1.0) * _Tan.xy * z, -z); }
    float3 T(float2 uv) { return _MainTex.SampleLevel(sampler_MainTex, uv, 0).rgb; }
    float fAo(V i) : SV_Target { float2 uv = i.uv, px = _AoPx.xy; float3 p = pos(uv); if (-p.z > 110.0) return 1.0;
      float3 r = pos(uv + float2(px.x, 0)) - p, l = p - pos(uv - float2(px.x, 0)), u = pos(uv + float2(0, px.y)) - p, d = p - pos(uv - float2(0, px.y)), n = normalize(cross(abs(r.z) < abs(l.z) ? r : l, abs(u.z) < abs(d.z) ? u : d));
      float R = 1.3, spread = clamp(R * _Tan.z / -p.z, 0.004, 0.16), a = frac(52.9829189 * frac(dot(i.p.xy, float2(0.06711056, 0.00583715)))) * 6.2832, occ = 0.0;
      [unroll] for (int k = 0; k < 8; k++) { float f = (k + 0.5) / 8.0, an = a + k * 2.39996; float2 o = float2(cos(an), sin(an)) * spread * sqrt(f); o.x *= px.x / px.y; float3 v = pos(uv + o) - p; float dd = dot(v, v), w = max(0.0, R * R - dd) / (R * R); occ += max(0.0, dot(v, n) - 0.04 + p.z * 0.0012) / (sqrt(dd) + 0.02) * w; }
      return saturate(1.0 - occ / 8.0 * 2.6); }
    float4 fBright(V i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 s = 0; float w = 0; [unroll] for (int k = 0; k < 4; k++) { float3 c = min(T(i.uv + t * float2(k & 1 ? 1 : -1, k & 2 ? 1 : -1)), 40.0); float q = 1.0 / (1.0 + max(c.r, max(c.g, c.b))); s += c * q; w += q; } s /= w; float l = dot(s, float3(0.299, 0.587, 0.114)); return float4(s * smoothstep(1.0, 1.06, l), 1); }
    float4 fDown(V i) : SV_Target { float2 t = _MainTex_TexelSize.xy; return float4(T(i.uv) * 0.25 + (T(i.uv + t * float2(1, 1)) + T(i.uv + t * float2(-1, 1)) + T(i.uv + t * float2(1, -1)) + T(i.uv - t)) * 0.125 + (T(i.uv + t * float2(2, 0)) + T(i.uv - t * float2(2, 0)) + T(i.uv + t * float2(0, 2)) + T(i.uv - t * float2(0, 2))) * 0.0625, 1); }
    float4 fUp(V i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 s = T(i.uv) * 4.0 + (T(i.uv + float2(t.x, 0)) + T(i.uv - float2(t.x, 0)) + T(i.uv + float2(0, t.y)) + T(i.uv - float2(0, t.y))) * 2.0 + T(i.uv + t) + T(i.uv - t) + T(i.uv + float2(t.x, -t.y)) + T(i.uv + float2(-t.x, t.y)); return float4(s / 16.0, 1); }
    float3 aces(float3 c) { c *= 0.98 / 0.6; c = float3(dot(c, float3(0.59719, 0.35458, 0.04823)), dot(c, float3(0.07600, 0.90834, 0.01566)), dot(c, float3(0.02840, 0.13383, 0.83777))); c = (c * (c + 0.0245786) - 0.000090537) / (c * (0.983729 * c + 0.4329510) + 0.238081);
      return saturate(float3(dot(c, float3(1.60475, -0.53108, -0.07367)), dot(c, float3(-0.10208, 1.10813, -0.00605)), dot(c, float3(-0.00327, -0.07276, 1.07602)))); }
    float4 fOut(V i) : SV_Target { float4 s = _MainTex.SampleLevel(sampler_MainTex, i.uv, 0); float z = s.a, a = 0.0, w = 0.0; [unroll] for (int y = -1; y <= 1; y++) [unroll] for (int x = -1; x <= 1; x++) { float2 q = i.uv + float2(x, y) * _AoPx.xy * 1.2; float k = 1.0 / (0.02 + abs(zAt(q) - z)); a += _Ao.SampleLevel(sampler_Ao, q, 0).r * k; w += k; }
      float ao = lerp(1.0, a / w, (1.0 - smoothstep(45.0, 110.0, z)) * _AoK); float3 c = max(s.rgb, 0.0) * lerp(float3(0.2, 0.2, 0.3), 1.0, ao); c = max(0.0, lerp(dot(c, float3(0.2126, 0.7152, 0.0722)), c, 1.05)); float2 e = i.uv - 0.5; c *= 1.0 - dot(e, e) * 0.28;
      c += _Bloom.SampleLevel(sampler_Bloom, i.uv, 0).rgb * _BloomK; c = aces(c); c += (frac(52.9829189 * frac(dot(i.p.xy, float2(0.06711056, 0.00583715)))) - 0.5) / 255.0; return float4(c, 1); }
    ENDHLSL
    Pass { HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment fAo
      ENDHLSL }
    Pass { HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment fBright
      ENDHLSL }
    Pass { HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment fDown
      ENDHLSL }
    Pass { Blend One One
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment fUp
      ENDHLSL }
    Pass { HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment fOut
      ENDHLSL }
} }
