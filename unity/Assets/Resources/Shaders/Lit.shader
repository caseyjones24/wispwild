// Everything solid: props, ground, rock, leaves, gloom, the heartstone. K_ names the kind of surface.
Shader "Wisp/Lit" {
  Properties { _Color ("Colour", Vector) = (1,1,1,1) _Emissive ("Glow", Vector) = (0,0,0,0) _Rough ("Rough", Float) = 1 _Metal ("Metal", Float) = 0 _K ("K", Float) = 0 [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" } Pass {
    Cull [_Cull]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_instancing
    #pragma multi_compile_local K_LIT K_GROUND K_ROCK K_ROCKV K_LEAF K_GLOOM K_HEART K_SHINY K_MATT
    #include "Wisp.cginc"
    float4 _Emissive; float _Rough, _Metal, _K;
    UNITY_INSTANCING_BUFFER_START(P) UNITY_DEFINE_INSTANCED_PROP(float4, _Color) UNITY_INSTANCING_BUFFER_END(P)
    struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 s : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
    struct V { float4 p : SV_POSITION; float4 tw : TEXCOORD0; float3 tn : TEXCOORD1; float3 c : TEXCOORD2; float4 s : TEXCOORD3; };
    V vert(A a) { V o; UNITY_SETUP_INSTANCE_ID(a); float3 q = a.v.xyz;
      #if K_LEAF
        { float hh = a.s.x, ph = a.s.y + unity_ObjectToWorld._m03 * 0.7 - unity_ObjectToWorld._m23 * 0.4; q.x += (sin(_T * 1.1 + ph) * 0.03 + sin(_T * 3.3 + ph + a.v.z * 20.0) * 0.007) * hh; q.z += (sin(_T * 0.9 + ph * 1.3) * 0.02 + sin(_T * 3.9 + a.v.x * 22.0) * 0.007) * hh; }
      #endif
      float3 uw = mul(unity_ObjectToWorld, float4(q, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.tw = float4(ToT(uw), viewDepth(uw)); o.tn = ToT(UnityObjectToWorldNormal(a.n)); o.c = a.c.rgb * UNITY_ACCESS_INSTANCED_PROP(P, _Color).rgb; o.s = a.s; return o; }

    #if K_LIT
    // Props carry their own coordinates (grain along y): brown is wood, grey is stone, the rest gets a soft mottle.
    float3 soft(float3 c, float4 vs, float3 tw) { float3 q = vs.xyz; float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), sat = (mx - mn) / max(mx, 0.001), rg = c.r / max(c.g, 0.001);
      float wood = smoothstep(0.42, 0.62, sat) * step(c.b, c.g) * smoothstep(1.25, 1.55, rg) * (1.0 - smoothstep(0.42, 0.6, mx)) * (1.0 - smoothstep(3.2, 5.0, rg)), stone = (1.0 - smoothstep(0.22, 0.45, sat)) * (1.0 - smoothstep(0.6, 0.85, mx));
      float g1 = vn(float3(q.x * 7.0, q.y * 0.55, q.z * 7.0)), g2 = vn(float3(q.x * 22.0, q.y * 1.3, q.z * 22.0)), far = 1.0 - smoothstep(18.0, 60.0, length(tw - _CamT));
      float w = 0.72 + 0.42 * g1 + (0.26 * g2 - 0.13) * far, a = fb(q * 0.9 + 5.0), sp = vn(q * 9.0);
      c *= lerp(lerp(0.88 + 0.24 * a, 0.68 + 0.58 * a + (sp - 0.5) * 0.24 * far, stone), w, wood);
      if (vs.w > 4.5) { float y = q.y + (fb(q * 0.6) - 0.5) * 0.9, lay = frac(y / 1.5), t = atan2(q.x, q.z) * length(q.xz), r1 = vn(float3(t * 2.2, y * 24.0, 1.0)), r2 = vn(float3(t * 5.0 + y * 7.0, y * 13.0 - t * 2.0, 6.0)); c *= (0.5 + 0.55 * r1 + 0.4 * r2) * lerp(0.6, 1.0, smoothstep(0.0, 0.14, min(lay, 1.0 - lay))) * (0.85 + 0.3 * a); }
      else if (vs.w > 3.5) { float R = length(q.xz), rr = R / 1.35 + (vn(q * 1.7) - 0.5) * 0.1, ring = floor(rr), n = max(1.0, floor(ring * 4.6)), u = (atan2(q.x, q.z) / 6.2832 + 0.5) * n + h31(float3(ring, 2.0, 1.0)), f = frac(u), y = frac(rr), id = h31(float3(fmodp(floor(u), n), ring, 7.0));
        float j = min(n > 1.5 ? min(f, 1.0 - f) * 6.2832 * R / n : 9.0, min(y, 1.0 - y) * 1.35); c *= lerp(0.45, 0.8 + 0.4 * id, smoothstep(0.025, 0.1, j)) * (0.9 + 0.2 * a); }
      else if (vs.w > 2.5) { float R = length(q.xz), n = max(6.0, floor(R * 1.2566) * 4.0), row = floor(q.y / 0.62), u = (atan2(q.x, q.z) / 6.2832 + 0.5) * n + 0.5 * fmodp(row, 2.0) + (vn(q * 2.2) - 0.5) * 0.12, f = frac(u), y = frac(q.y / 0.62 + (vn(q * 2.0 + 9.0) - 0.5) * 0.12), id = h31(float3(fmodp(floor(u), n), row, 4.0));
        float j = min(min(f, 1.0 - f) * 1.25, min(y, 1.0 - y) * 0.62), k = smoothstep(0.02, 0.075, j); c *= lerp(0.42, 0.82 + 0.38 * id + 0.1 * y, k); }
      return c; }
    #endif
    #if K_GROUND
    static float gEarth, gFade;
    float2 stones(float2 p) { float2 i = floor(p), f = frac(p); float best = 9.0, id = 0.0; [unroll] for (int y = -1; y <= 1; y++) [unroll] for (int x = -1; x <= 1; x++) { float2 g = float2(x, y); float r = h31(float3(i + g, 3.0)), q = h31(float3(i + g, 9.0)), d = length(g + float2(r, q) - f) / (0.16 + 0.3 * h31(float3(i + g, 5.0))); if (d < best) { best = d; id = r; } } return float2(best, id); }
    float gh(float2 p) { float st = 0.0; if (gEarth > 0.01) { float2 s = stones(p * 1.5); st = step(0.8, s.y) * (1.0 - smoothstep(0.35, 1.0, s.x)); } return (fb(float3(p * 2.6, 1.0)) * 0.12 + st * 0.13) * gEarth + fb(float3(p * 1.3, 4.0)) * 0.05; }
    float ch(float3 p) { return fb(p * 1.1) * 0.3 + smoothstep(0.25, 0.75, vn(float3(p.x * 0.35, p.y * 2.2 + fb(p * 0.8) * 1.6, p.z * 0.35))) * 0.18; }
    #endif
    #if K_ROCK
    float rh(float3 p) { float w = fb(p * 0.8) * 1.6; return fb(p * 1.1) * 0.34 + fb(p * 4.0) * 0.07 + smoothstep(0.25, 0.75, vn(float3(p.x * 0.35, p.y * 2.4 + w, p.z * 0.35))) * 0.16; }
    #endif
    #if K_ROCKV
    float rh(float3 p) { return fb(p * float3(1.4, 0.4, 1.4)) * 0.3 + fb(p * 4.0) * 0.08 + smoothstep(0.3, 0.7, vn(float3(p.x * 0.4, p.y * 1.7, p.z * 0.4))) * 0.12; }
    #endif

    float4 frag(V i, bool front : SV_IsFrontFace) : SV_Target {
      float3 p = i.tw.xyz, n = normalize(i.tn), c = i.c, vd = normalize(_CamT - p); float dist = distance(p, _CamT);
      #if K_LEAF || K_ROCK || K_ROCKV
        seeThrough(p, i.p.xy);
      #endif
      #if !K_LEAF
        if (!front) n = -n;
      #endif
      #if K_LIT
        if (i.s.w > 1.5) c = soft(c, i.s, p);
      #endif
      #if K_GROUND
      { float2 g2 = p.xz; gFade = 1.0 - smoothstep(25.0, 70.0, dist); gEarth = smoothstep(1.02, 1.2, c.r / max(0.001, c.g)); float ny = abs(n.y);
        float a = fb(float3(g2 * 0.35, 0.0)), b = fb(float3(g2 * 1.9, 2.0)), e1 = vn(float3(g2 * 9.0, 5.0));
        c *= lerp(1.0, 0.68 + a * 0.38 + (b - 0.5) * 0.4 + (e1 - 0.5) * 0.16 * gFade, 0.55 + 0.45 * gEarth); c = lerp(c, c * float3(0.72, 0.6, 0.52), gEarth * smoothstep(0.5, 0.68, b) * 0.7);
        if (gEarth * gFade > 0.01) { float2 s = stones(g2 * 1.5); float st = step(0.8, s.y) * (1.0 - smoothstep(0.75, 0.95, s.x)) * gEarth * gFade; c = lerp(c, float3(0.42, 0.35, 0.28) * (0.35 + s.y * 0.7), st * 0.8); }
        float cliff = 0.0; if (ny < 0.82) { cliff = smoothstep(0.78, 0.6, ny + (vn(p * 1.7) - 0.5) * 0.16); float a3 = fb(p * 0.8), b3 = fb(p * 3.4), s3 = fb(float3(p.x * 0.5, p.y * 2.8 + a3 * 2.5, p.z * 0.5)), l = dot(c, float3(0.3, 0.55, 0.15));
          float3 stone = lerp(l * float3(1.12, 1.0, 0.86), c, 0.22) * lerp(0.6, 1.35, smoothstep(0.3, 0.7, s3)) * (0.68 + b3 * 0.62); c = lerp(c, stone, cliff); }
        if (gFade > 0.01) { float e = 0.05, h0 = gh(g2); float2 g = float2(gh(g2 + float2(e, 0)) - h0, gh(g2 + float2(0, e)) - h0) / e; n = normalize(n - float3(g.x, 0, g.y) * gFade); }
        if (cliff > 0.02 && dist < 80.0) { float e = 0.05, h0 = ch(p); float3 g = float3(ch(p + float3(e, 0, 0)) - h0, ch(p + float3(0, e, 0)) - h0, ch(p + float3(0, 0, e)) - h0) / e; n = normalize(n - (g - n * dot(g, n)) * cliff * (1.0 - smoothstep(30.0, 80.0, dist))); } }
      #endif
      #if K_ROCK || K_ROCKV
      { float b = fb(p * 3.4);
        #if K_ROCKV
          float a = fb(p * float3(1.3, 0.3, 1.3)), s = fb(float3(p.x * 0.5, p.y * 2.0 + a * 2.0, p.z * 0.5)); c *= lerp(0.78, 1.16, smoothstep(0.3, 0.7, a)) * lerp(0.76, 1.14, smoothstep(0.32, 0.68, s)) * (0.7 + b * 0.6);
        #else
          float a = fb(p * 0.8), s = fb(float3(p.x * 0.5, p.y * 3.2 + a * 2.5, p.z * 0.5)); float3 stone = lerp(float3(0.27, 0.25, 0.27), float3(0.52, 0.47, 0.42), smoothstep(0.3, 0.7, s)) * (0.72 + b * 0.55); c = stone * lerp(0.85, 1.15, smoothstep(0.05, 0.4, dot(c, 0.333)));
        #endif
        float up = n.y; if (dist < 80.0) { float e = 0.04, h0 = rh(p); float3 g = float3(rh(p + float3(e, 0, 0)) - h0, rh(p + float3(0, e, 0)) - h0, rh(p + float3(0, 0, e)) - h0) / e; n = normalize(n - (g - n * dot(g, n)) * (1.0 - smoothstep(30.0, 80.0, dist))); }
        #if K_ROCK
          float m = smoothstep(0.35, 0.62, up * 0.75 + (fb(p * 1.3) - 0.5) * 0.9); c = lerp(c, float3(0.24, 0.29, 0.09) * (0.6 + fb(p * 6.0) * 0.9), m * 0.85);
        #endif
      }
      #endif
      float nl = saturate(dot(n, _SunDir)), sh = nl > 0.0 ? sunShadow(p, normalize(i.tn)) : 0.0; float3 sun = _SunCol * nl * sh, hemi = hemiLight(n), col;
      #if K_SHINY || K_HEART
      { float3 alb = c * (1.0 - _Metal), f0 = lerp(0.04, c, _Metal); float a = max(_Rough * _Rough, 0.02), a2 = a * a, nv = max(dot(n, vd), 0.001); float3 h = normalize(vd + _SunDir); float nh = saturate(dot(n, h)), vh = saturate(dot(vd, h)), d = nh * nh * (a2 - 1.0) + 1.0;
        float D = a2 / (PI * d * d), gv = nl * sqrt(a2 + (1.0 - a2) * nv * nv), gl = nv * sqrt(a2 + (1.0 - a2) * nl * nl); float3 F = f0 + (1.0 - f0) * pow(1.0 - vh, 5.0);
        float3 r = reflect(-vd, n); col = alb / PI * (sun + hemi) + sun * F * D * 0.5 / max(gv + gl, 0.0001) + hemiLight(r) / PI * (f0 + (1.0 - f0) * pow(1.0 - nv, 5.0) * (1.0 - _Rough)) * (1.0 - 0.5 * _Rough); }
      #else
        col = c / PI * (sun + hemi);
      #endif
      col += _Emissive.rgb;
      #if K_GLOOM
      { float r = 1.0 - saturate(dot(n, vd)); col += float3(0.2747, 0.1500, 1.0) * (pow(max(r, 0.0001), 2.6) * 0.75 + pow(max(r, 0.0001), 9.0) * 0.6); }
      #endif
      #if K_HEART
      { float g = saturate(dot(n, vd)); col += lerp(float3(0.30, 0.34, 0.62), float3(1.0, 0.62, 0.28), _K) * (pow(1.0 - g, 2.0) * 0.55 + 0.10 * smoothstep(0.75, 1.0, g)); }
      #endif
      #if K_LIT
        if (i.s.w > 1.5) { float e = pow(1.0 - saturate(dot(n, vd)), 3.0) * (0.35 + 0.65 * saturate(n.y + 0.4)); col += (col * 0.7 + 0.02) * e; }
      #endif
      #if K_LIT || K_GROUND || K_ROCK || K_ROCKV || K_LEAF
        col = applyAsleep(col, p);
      #endif
      return float4(fogged(max(col, 0.0), i.tw.w), i.tw.w);
    }
    ENDHLSL } } }
