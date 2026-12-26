// Grass. The mesh is one blade some number of times over (x across it, y up it); _ManyTex holds two texels a blade: its root and the way it
// faces, then its height and colour. Patches further off draw fewer blades, each a little wider.
Shader "Wisp/WGrass" {
  Properties { _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 0 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    float uW, uGold, uTone, _Take;
    struct A { float4 v : POSITION; float copy : TEXCOORD7; };
    struct V { float4 p : SV_POSITION; float4 q : TEXCOORD0; float4 c : TEXCOORD1; float3 sh : TEXCOORD2; };
    V vert(A a) { V o; float4 r = manyTexel(a.copy, 0.0), k = manyTexel(a.copy, 1.0); float3 p = r.xyz; float t = a.v.y, ang = r.w, h = k.x; float2 dir; sincos(ang, dir.y, dir.x);
      p.xz += dir * a.v.x * uW * (1.0 + 0.9 * smoothstep(22.0, 80.0, distance(p.xz, uPlayer.xz))) * (1.0 - t * 0.15); p.xz += float2(-dir.y, dir.x) * t * t * h * 0.38; p.y += t * h; // blades lean, each its own way
      float sway = sin(uTime * 1.8 + p.x * 0.35 + p.z * 0.28 + ang * 3.0) * 0.16 + sin(uTime * 0.7 + p.x * 0.07 - p.z * 0.05) * 0.22; p.xz += float2(0.85, 0.35) * sway * t * t * h;
      float2 d = p.xz - uPlayer.xz; float pd = length(d), push = (1.0 - smoothstep(0.2, 1.7, pd)) * t * step(abs(r.y - uPlayer.y), 1.5); p.xz += d / max(pd, 0.001) * push * 0.6; p.y -= push * 0.35 * h;
      float3 uw = T(p); o.p = clipOf(uw); o.q = float4(p, depthOf(uw)); o.c = float4(k.yzw * (0.88 + 0.24 * frac(ang * 7.31)), t); o.sh = shadowAt(p, float3(0.0, 1.0, 0.0)); if (manyPast(a.copy)) o.p = NOWHERE; return o; }
    float4 frag(V i) : SV_Target { float3 p = i.q.xyz; float t = i.c.a, sh = _Take > 0.5 ? sunShadow(i.sh) : 1.0; float3 c = seasonTint((i.c.rgb * lerp(0.5, 1.24, t) + float3(0.07, 0.06, 0.0) * t * t) * uLight, p);
      c = lerp(c, lerp(dot(c, float3(0.3, 0.59, 0.11)), c, 0.86) * float3(1.04, 0.95, 0.9), uTone); // a drier, less electric green
      c = lerp(c, c * float3(1.35, 0.95, 0.5), uGold * t * smoothstep(0.35, 0.8, sin(p.x * 0.21) * sin(p.z * 0.17 + 1.3) * 0.5 + 0.5)); // drifts of dry gold tips
      c *= lerp(float3(0.42, 0.47, 0.6), 1.0, sh); float s = max(0.0, dot(_SunDir, normalize(p - _CamT))); c += c * float3(1.0, 0.85, 0.3) * (s * s * s) * t * 0.7 * sh; // sun through the blades
      return result(applyAsleep(c, p), 1.0, i.q.w); }
    ENDHLSL } } }
