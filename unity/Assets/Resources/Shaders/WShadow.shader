// What the sun's camera draws everything with (SetReplacementShader): depth only. It knows a thing made of many copies by its _ManyK, and goes by
// _ShCull for which faces count: the ones turned from the sun for a thing with an inside, as in the browser, so that no lit face shades itself.
Shader "Wisp/WShadow" { SubShader { Tags { "RenderType"="Opaque" "DisableBatching"="True" } Pass {
    Cull [_ShCull] ColorMask 0
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #include "W.cginc"
    struct A { float4 v : POSITION; float copy : TEXCOORD7; };
    float4 vert(A a) : SV_POSITION { float3 v = a.v.xyz; if (_ManyK > 0.5) v = T(copyPlace(copyOf(a.copy), T(v))); return _ManyK > 0.5 && manyPast(a.copy) ? NOWHERE : clipOf(worldOf(v)); }
    float4 frag() : SV_Target { return 0; }
    ENDHLSL } } }
