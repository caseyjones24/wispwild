// Props, trees, rocks: whatever there can be many of. PLAIN leaves the detail out, as Low does. K_ROCKS: the glossy boulders with a picture on them.
Shader "Wisp/WLit" {
  Properties { _Color ("Colour, and how solid", Vector) = (1,1,1,1) _Emissive ("Glow", Vector) = (0,0,0,0) _Map ("Picture", 2D) = "white" {} _MapST ("Picture's scale and shift", Vector) = (1,1,0,0) _Rough ("Rough", Float) = 1 _Metal ("Metal", Float) = 0 _EnvK ("Mirrored sky", Float) = 0
    _VC ("Colours in the shape", Float) = 0 _Flat ("Flat faces", Float) = 0 _Take ("Takes shadows", Float) = 1 _Raw ("Never grey", Float) = 0 _FogK ("Fog", Float) = 1 _Solid ("Solid", Float) = 1
    _Src ("Src", Float) = 1 _Dst ("Dst", Float) = 0 _ZWrite ("Writes depth", Float) = 1 _ZTest ("Depth test", Float) = 4 _Cull ("Cull", Float) = 2 _Mask ("Mask", Float) = 15 _Offset ("Offset", Float) = 0 _ShCull ("Cull in the sun's map", Float) = 1 }
  SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" } Pass {
    Blend [_Src] [_Dst] ZWrite [_ZWrite] ZTest [_ZTest] Cull [_Cull] ColorMask [_Mask] Offset [_Offset], 0
    HLSLPROGRAM
    #pragma target 4.0
    #pragma vertex vert
    #pragma fragment frag
    #pragma multi_compile_local PLAIN K_LIT K_LEAF K_ROCK K_ROCKT K_ROCKS
    #pragma multi_compile_local _ MANY
    #if PLAIN
      #define K_PLAIN 1
    #endif
    #if K_ROCKS
      #define K_ROCK 1
      #define SHINY 1
    #endif
    #include "WSurf.cginc"
    ENDHLSL } } }
