// The game's page. 0: its marks and boxes, drawn into a picture of their own whenever something on it changed; colours are kept as the style
// sheet has them (not made linear) and already multiplied with how much they cover. 1: that picture over the finished scene, mixed the way
// a browser mixes. 2: the same over whatever is on the screen already, as near as fixed blending comes to it.
Shader "Wisp/Page" { Properties { _MainTex ("", 2D) = "black" {} _Marks ("", 2D) = "black" {} _Ramp ("", 2D) = "black" {} _Pic ("", 2D) = "black" {} _PageTex ("", 2D) = "black" {} } SubShader { ZWrite Off ZTest Always Cull Off
    HLSLINCLUDE
    #pragma target 4.0
    #include "UnityCG.cginc"
    Texture2D _MainTex, _Marks, _Ramp, _Pic, _PageTex; SamplerState sampler_MainTex, sampler_Marks, sampler_Ramp, sampler_Pic, sampler_PageTex; float4 _Page; // _Page: the screen in pixels, the side of the marks' picture, how many ramps
    struct I { float3 p : POSITION; float4 fill : COLOR; float4 rim : TEXCOORD0; float4 at : TEXCOORD1; float4 r : TEXCOORD2; float3 e : TEXCOORD3; }; // p.z: how wide its rim is; e: what it is, which ramp, which way the ramp runs
    struct V { float4 p : SV_POSITION; float4 fill : COLOR0; float4 rim : COLOR1; float4 at : TEXCOORD0; nointerpolation float4 r : TEXCOORD1; nointerpolation float3 e : TEXCOORD2; float2 g : TEXCOORD3; };
    V vPage(I i) {
      V o; o.p = float4(i.p.x / _Page.x * 2.0 - 1.0, 1.0 - i.p.y / _Page.y * 2.0, 0.0, 1.0); o.fill = i.fill; o.rim = i.rim; o.at = i.at; o.r = i.r; o.e = float3(i.p.z, i.e.x, i.e.y); float2 h = max(i.at.zw, 0.01), d = float2(sin(i.e.z), -cos(i.e.z));
      if (i.e.x < 0.5) o.at.xy = i.at.xy / _Page.z; o.g = i.at.xy; if (abs(i.e.x - 2.0) < 0.5) o.g = float2(dot(i.at.xy, d) / (2.0 * dot(abs(d), h)) + 0.5, 0.0); else if (abs(i.e.x - 3.0) < 0.5) o.g = i.at.xy / (h * 1.41421356); return o; }
    float4 fPage(V i) : SV_Target {
      if (i.e.y < 0.5) { float a = _Marks.SampleLevel(sampler_Marks, i.at.xy, 0).r * i.fill.a; return float4(i.fill.rgb * a, a); }
      if (i.e.y > 4.5) { float4 c = _Pic.SampleLevel(sampler_Pic, i.at.xy, 0); c.a *= i.fill.a; return float4(c.rgb * c.a, c.a); }
      float2 p = i.at.xy, h = i.at.zw; float r = p.x < 0.0 ? (p.y < 0.0 ? i.r.x : i.r.w) : (p.y < 0.0 ? i.r.y : i.r.z); float2 q = abs(p) - h + r; float d = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r; // how far outside the box
      float w = max(1e-4, length(float2(ddx(d), ddy(d)))), cover = saturate(0.5 - d / w), rim = i.e.x > 0.0 ? 1.0 - saturate(0.5 - (d + i.e.x) / w) : 0.0; float4 c = float4(i.fill.rgb * i.fill.a, i.fill.a);
      if (i.e.y > 1.5) { float t = i.e.y < 2.5 ? i.g.x : i.e.y < 3.5 ? length(i.g) : frac(atan2(i.g.x, -i.g.y) / 6.2831853); c = _Ramp.SampleLevel(sampler_Ramp, float2((saturate(t) * 255.0 + 0.5) / 256.0, (i.e.z + 0.5) / _Page.w), 0) * i.fill.a; }
      float a = i.rim.a * rim; c = float4(i.rim.rgb * a, a) + c * (1.0 - a); return c * cover; }

    struct S { float4 p : SV_POSITION; float2 uv : TEXCOORD0, on : TEXCOORD1; };
    S vOver(float4 v : POSITION, float2 uv : TEXCOORD0) { S o; o.p = UnityObjectToClipPos(v); o.uv = uv; o.on = uv;
      #if UNITY_UV_STARTS_AT_TOP
      o.on.y = 1.0 - uv.y; // the page was drawn straight into its picture, top row first
      #endif
      return o; }
    float3 curved(float3 c) {
      #ifndef UNITY_COLORSPACE_GAMMA
      c = max(c, 0.0); c = c <= 0.0031308 ? c * 12.92 : 1.055 * pow(max(c, 0.0031308), 0.416666667) - 0.055;
      #endif
      return c; }
    float3 straight(float3 c) {
      #ifndef UNITY_COLORSPACE_GAMMA
      c = c <= 0.04045 ? c / 12.92 : pow(max(c + 0.055, 0.0) / 1.055, 2.4); // not the usual short cut: that is a good deal too dark for the menus
      #endif
      return c; }
    float4 fOver(S i) : SV_Target { float4 c = _MainTex.SampleLevel(sampler_MainTex, i.uv, 0), p = _PageTex.SampleLevel(sampler_PageTex, i.on, 0); if (p.a > 0.0) c.rgb = straight(saturate(p.rgb + curved(c.rgb) * (1.0 - p.a))); return float4(c.rgb, 1.0); }
    // What is underneath cannot be read here. Its share is chosen so that the mix is right over a dark ground and over a light one, and close in between.
    float4 fLay(S i) : SV_Target { float4 p = _PageTex.SampleLevel(sampler_PageTex, i.on, 0); if (p.a <= 0.0) return float4(0.0, 0.0, 0.0, 0.0); float t = 1.0 - p.a;
      #ifndef UNITY_COLORSPACE_GAMMA
      float3 lo = straight(saturate(p.rgb + t * 0.15)), hi = straight(saturate(p.rgb + t * 0.75)); float a = straight(0.15).x, b = straight(0.75).x, k = saturate(dot(hi - lo, 0.33333) / (b - a)); return float4(max(lo - k * a, 0.0), 1.0 - k);
      #else
      return p;
      #endif
    }
    ENDHLSL
    Pass { Blend One OneMinusSrcAlpha
      HLSLPROGRAM
      #pragma vertex vPage
      #pragma fragment fPage
      ENDHLSL }
    Pass { HLSLPROGRAM
      #pragma vertex vOver
      #pragma fragment fOver
      ENDHLSL }
    Pass { Blend One OneMinusSrcAlpha
      HLSLPROGRAM
      #pragma vertex vOver
      #pragma fragment fLay
      ENDHLSL }
} }
