// Things made of light or air, each drawn by a few sums of its own: beams, the veil, the northern lights, the bodies of wisps, flames, the night
// side of a world on the star map; and the one cage that is drawn as bare lines (six sides, each split in two).
Shader "Wisp/WAir" {
  Properties { _Color ("Colour", Vector) = (1,1,1,1) _FlameK ("Flame, size", Float) = 1 _FlameA ("Flame, strength", Float) = 0.9 _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1 _Take ("Takes shadows", Float) = 1 _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] Offset [_Offset], 0 ColorMask [_Mask]
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_local K_BEAM K_VEIL K_AURORA K_WISP K_FLAME K_NIGHT K_CAGE
    #include "W.cginc"
    #if K_BEAM
      float3 uCol; float uT, uA;
    #elif K_AURORA
      float uT, uK, uSeed;
    #elif K_WISP
      float3 c, d, hot; float k, op, flash, t, wob;
    #elif K_FLAME
      float3 c; float t; float2 l; float _FlameK, _FlameA; // these two are written into the browser's shader: 1.00 and 0.90, or 0.62 and 0.95
    #elif K_CAGE
      float4 _Color;
    #endif
    struct A { float4 v : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
    struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float4 e : TEXCOORD1; float3 uv : TEXCOORD2; }; // e: the way to the eye, and how deep in the picture
    V vert(A a) { V o; float3 v = T(a.v.xyz); o.uv = float3(a.uv, 0.0);
      #if K_AURORA
        v.z += sin(v.x * 0.012 + uT * 0.15 + uSeed) * 40.0 + sin(v.x * 0.031 - uT * 0.22 + uSeed * 2.0) * 14.0; v.y += sin(v.x * 0.02 + uT * 0.3 + uSeed) * 6.0;
      #elif K_WISP
        float y = v.y, h = max(0.0, y); o.uv.z = y; v.x += sin(t * 7.0 + y * 7.0) * wob * h; v.z += cos(t * 5.6 + y * 6.0) * wob * h * 0.7;
      #elif K_FLAME
        float h = clamp((v.y + 0.045) / 0.15, 0.0, 1.0); o.uv.z = h; v *= _FlameK; v.x += h * h * (0.020 * sin(h * 5.0 + t * 7.0) + l.x); v.z += h * h * (0.014 * cos(h * 6.0 + t * 5.3) + l.y); v.y *= 1.0 + 0.08 * sin(t * 11.0);
      #endif
      float3 uw = worldOf(T(v)); o.p = clipOf(uw); o.e = float4(normalize(_CamT - T(uw)), depthOf(uw)); o.n = T(UnityObjectToWorldNormal(a.n));
      #if K_NIGHT
        o.n = normalize(T(mul((float3x3)unity_ObjectToWorld, a.n))); o.e.xyz = T(uw);
      #endif
      return o; }
    #if K_VEIL
      float wave(float2 p) { return sin(p.x * 3.1 + uTime * 0.7) * sin(p.y * 2.3 - uTime * 0.5) + sin((p.x + p.y) * 4.7 + uTime * 0.9) * 0.5; }
    #endif
    float4 frag(V i) : SV_Target { float2 u = i.uv.xy;
      #if K_BEAM
        return float4(uCol * pow(max(abs(dot(i.n, i.e.xyz)), 1e-6), 1.5) * pow(max(1.0 - u.y, 1e-6), 1.4) * (0.75 + 0.25 * sin(uT * 2.0 - u.y * 9.0)) * 0.55 * uA, 1.0);
      #elif K_VEIL
        float edge = smoothstep(0.0, 0.18, u.x) * (1.0 - smoothstep(0.82, 1.0, u.x)) * smoothstep(0.0, 0.1, u.y) * (1.0 - smoothstep(0.75, 1.0, u.y));
        return float4(lerp(float3(0.55, 0.65, 0.85), float3(1.0, 0.92, 0.8), u.y) * (0.45 + 0.3 * wave(u * 3.0) + 0.15 * wave(u * 7.0 + 3.0)) * edge * 1.4, 1.0);
      #elif K_AURORA
        float edge = smoothstep(0.0, 0.18, u.x) * (1.0 - smoothstep(0.82, 1.0, u.x)), band = smoothstep(0.0, 0.25, u.y) * pow(max(1.0 - u.y, 1e-6), 1.6), flick = 0.65 + 0.35 * sin(u.x * 60.0 + uT * 1.3 + uSeed * 5.0) * sin(u.x * 23.0 - uT * 0.7);
        return float4(lerp(float3(0.35, 0.5, 0.48), lerp(float3(0.2, 1.0, 0.55), float3(0.65, 0.35, 1.0), u.y), uK) * edge * band * flick * (0.32 + 0.45 * uK), 1.0);
      #elif K_WISP
        float3 n = mul((float3x3)UNITY_MATRIX_V, T(normalize(i.n))), e = mul((float3x3)UNITY_MATRIX_V, T(i.e.xyz)); // its light goes by how it stands in the picture
        float up = n.y * 0.5 + 0.5, f = max(0.0, dot(n, e)); float3 col = lerp(d, c, smoothstep(0.05, 0.85, up * 0.7 + f * 0.35)); col = lerp(col, hot, k * smoothstep(0.35, 1.0, f) * (1.0 - smoothstep(-0.3, 0.35, i.uv.z)));
        col += hot * pow(max(1.0 - f, 1e-6), 2.5) * 0.35 + 0.85 * pow(max(dot(n, normalize(float3(-0.35, 0.75, 0.55))), 1e-6), 26.0) * 0.45; return float4(lerp(col, 1.0, flash * 0.45), op);
      #elif K_FLAME
        return float4(c, _FlameA * smoothstep(0.05, 0.55, saturate(dot(normalize(i.n), i.e.xyz))) * (1.0 - smoothstep(0.7, 1.0, i.uv.z)));
      #elif K_CAGE
        float3 g = float3(u.x * 6.0, u.y, u.x * 6.0 - u.y), w = max(fwidth(g), 1e-5), r = abs(g - floor(g + 0.5)) / w; clip(0.8 - min(r.x, min(r.y, r.z))); return result(_Color.rgb, 1.0, i.e.w);
      #else
        return float4(0.0, 0.0, 0.02, 0.85 * (1.0 - smoothstep(-0.35, 0.25, dot(i.n, normalize(-i.e.xyz)))));
      #endif
    }
    ENDHLSL } } }
