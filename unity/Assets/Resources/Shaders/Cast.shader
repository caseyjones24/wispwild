// People: cloth, skin, hair, leather and gold in one. The colour's fourth channel is how much gold (to .5) or, near 1, that it glows.
Shader "Wisp/Cast" {
  Properties { _Glow ("Glow", Vector) = (0.27,0.75,1,1) _Always ("Never grey", Float) = 0 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" } Pass {
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "Wisp.cginc"
    float4 _Glow; float _Always;
    struct A { float4 v : POSITION; float3 n : NORMAL; float4 c : COLOR; };
    struct V { float4 p : SV_POSITION; float4 tw : TEXCOORD0; float3 tn : TEXCOORD1; float4 c : TEXCOORD2; };
    V vert(A a) { V o; float3 uw = mul(unity_ObjectToWorld, float4(a.v.xyz, 1.0)).xyz; o.p = mul(UNITY_MATRIX_VP, float4(uw, 1.0)); o.tw = float4(ToT(uw), viewDepth(uw)); o.tn = ToT(UnityObjectToWorldNormal(a.n)); o.c = float4(a.c.rgb * a.c.rgb, a.c.a); return o; }
    // The soft light of a painted sky all round them, as in the browser version (skyEnv in cast.js), which is what keeps a back turned to
    // the sun from going black. skyAll: what a face turned that way gathers. skyOne: what a polished one mirrors.
    float3 sunSpot(float3 n) { return 0.4086 * float3(1.0, 0.761, 0.479) * saturate(dot(n, float3(0.5698, 0.6838, 0.4558))); }
    float3 skyAll(float3 n) { return 0.9 * (float3(0.4059, 0.4442, 0.5160) + n.y * float3(0.1340, 0.2049, 0.3900) - n.y * n.y * float3(0.0946, 0.0635, 0.0105) + sunSpot(n)); }
    float3 skyOne(float3 r) { float3 up = lerp(float3(0.95, 0.88, 0.80), float3(0.30, 0.50, 0.92), pow(max(r.y, 0.0001), 0.55)), down = lerp(float3(0.46, 0.42, 0.33), float3(0.10, 0.11, 0.06), sqrt(max(-r.y, 0.0001))); return 0.9 * (lerp(down, up, smoothstep(-0.2, 0.2, r.y)) + sunSpot(r)); }
    float4 frag(V i, bool front : SV_IsFrontFace) : SV_Target {
      float3 p = i.tw.xyz, n = normalize(i.tn), vd = normalize(_CamT - p), c = i.c.rgb; if (!front) n = -n; float glow = step(0.9, i.c.a), gold = glow > 0.5 ? 0.0 : min(1.0, i.c.a * 2.0), metal = gold * 0.55, rough = lerp(0.92, 0.40, gold);
      float nl = saturate(dot(n, _SunDir)), sh = nl > 0.0 ? sunShadow(p, normalize(i.tn)) : 0.0, nv = saturate(dot(n, vd)), up = 0.5 + 0.5 * n.y; float3 sun = _SunCol * nl * sh, hemi = hemiLight(n), alb = c * (1.0 - metal), f0 = lerp(0.04, c, metal);
      float a = rough * rough, a2 = a * a; float3 h = normalize(vd + _SunDir); float nh = saturate(dot(n, h)), vh = saturate(dot(vd, h)), d = nh * nh * (a2 - 1.0) + 1.0, D = a2 / (PI * d * d), gv = nl * sqrt(a2 + (1.0 - a2) * nv * nv), gl = nv * sqrt(a2 + (1.0 - a2) * nl * nl);
      float3 F = f0 + (1.0 - f0) * pow(1.0 - vh, 5.0), r = reflect(-vd, n), amb = hemi / PI + skyAll(n), env = lerp(skyAll(r), skyOne(r), gold);
      float3 col = alb * (sun / PI + amb) + sun * F * D * 0.5 / max(gv + gl, 0.0001) + env * (f0 + (1.0 - f0) * pow(1.0 - nv, 5.0) * (1.0 - rough));
      float day = saturate(dot(alb * amb, 0.8) / max(0.04, dot(c, 0.8))); // follows the light there is, so nobody shines at night
      col += c * float3(0.90, 0.84, 0.92) * 0.34 * (0.45 + 0.55 * up) * day; col += (c * 0.8 + 0.04) * float3(0.8, 0.9, 1.1) * pow(max(0.0001, 1.0 - nv), 2.6) * up * 0.5 * day;
      col = lerp(col, _Glow.rgb * (0.75 + 0.9 * nv), glow); col = lerp(applyAsleep(col, p), col, _Always); return float4(fogged(col, i.tw.w), i.tw.w); }
    ENDHLSL } } }
