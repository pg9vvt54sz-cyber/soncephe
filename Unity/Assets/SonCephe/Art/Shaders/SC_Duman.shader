// SON CEPHE – duman, toz ve parlama (web: game.js smokeTex, flashTex ve sprite; sis.js bulut). a = yer, boy; b = renk (doğrusal), saydamlık; c.x tür: 0 duman, 1 parlama (toplamalı), 2 sis yumağı; c.y dönüş, c.z rastgele.
Shader "SonCephe/Duman"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Sis bulutu", 2D) = "white" {}
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+3" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; half4 c : TEXCOORD1; nointerpolation half t : TEXCOORD2; };
            Ara vert(EfGiris i) { Ara o; float c = cos(i.c.y), s = sin(i.c.y); o.uv = i.uv; o.c = i.b; o.t = i.c.x; o.yer = i.b.w <= .001 ? EF_YOK : efBak(i.a.xyz, float2(c * i.k.x - s * i.k.y, s * i.k.x + c * i.k.y) * i.a.w); return o; }
            half4 frag(Ara i) : SV_Target
            {
                if (i.t > 1.5) { half4 d = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); half a = d.a * i.c.a; clip(a - .004); return half4(d.rgb * i.c.rgb * a, a); }
                float r = length(i.uv * 2 - 1); clip(1 - r);
                if (i.t > .5) { half3 c = r < .3 ? lerp(half3(1, .941, .784), half3(1, .667, .235), r / .3) : lerp(half3(1, .667, .235), half3(1, .47, 0), (r - .3) / .7); half a = r < .3 ? lerp(1, .8, r / .3) : lerp(.8, 0, (r - .3) / .7); return half4(efDog(c) * i.c.rgb * a * i.c.a, 0); }
                half a = .7 * (1 - r) * i.c.a; return half4(efDog(half3(.4706, .451, .4314)) * i.c.rgb * a, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
