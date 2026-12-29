// SON CEPHE – ince şerit ve halka: bomba atış çizgisi, düşme işareti (web: bombaat.js). Köşeler dünyadadır: a.xyz yer, a.w tür (0 çizgi, 1 halka); b = renk, saydamlık.
Shader "SonCephe/Serit"
{
    Properties
    {
        _Zaman("Zaman (sn)", Float) = 0
        [HideInInspector] _Hedef("Karışım hedefi (10: saydam, 1: ışık ekler)", Float) = 10
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+8" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha [_Hedef]
            ZWrite Off
            Cull Off
            Offset -1, -4
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Zaman, _Hedef;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; half4 c : TEXCOORD1; float t : TEXCOORD2; };
            Ara vert(EfGiris i) { Ara o; o.uv = i.uv; o.c = i.b; o.t = i.a.w; o.yer = TransformWorldToHClip(i.a.xyz); return o; }
            half4 frag(Ara i) : SV_Target
            {
                half a = i.c.a; half3 c = i.c.rgb;
                if (i.t > .5) { float r = length(i.uv * 2 - 1), e = max(fwidth(r), .002); a *= lerp(.62, .92, smoothstep(.839 - e, .839 + e, r)) * (1 - smoothstep(1 - e, 1, r)); }   // iç daire ve kalın çember
                clip(a - .004); return half4(c, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
