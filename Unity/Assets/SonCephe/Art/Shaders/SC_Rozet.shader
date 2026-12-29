// SON CEPHE – resimden kurulan 3B rütbe rozeti (web/rozet3b.js resimli): arkada kalınlık katmanları (köşe rengi r = 1), önde dönüşe göre yüzeyde kayan ışık.
Shader "SonCephe/Rozet"
{
    Properties { _BaseMap("Rozetler", 2D) = "white" {} _Don("Dönüş (radyan)", Float) = 0 _Poz("Pozlama", Float) = 1.05 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Rozet"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite On Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/SC_TonTers.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; float _Don, _Poz;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half r : TEXCOORD1; };
            Ara vert(float4 yer : POSITION, float2 uv : TEXCOORD0, half4 r : COLOR) { Ara o; o.cs = TransformObjectToHClip(yer.xyz); o.uv = uv; o.r = r.r; return o; }
            half4 frag(Ara i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); float2 e = float2(.004, .002);
                float d = dot(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv + e).rgb - SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv - e).rgb, float3(.3, .5, .2));
                if (i.r > .5) { clip(c.a - .5); return half4(SC_EkranTers(c.rgb * .22, _Poz), 1); }
                clip(c.a - .02); float b = i.uv.x + i.uv.y * .45, m = frac(b * 1.6 - _Don * 1.5 + .2), s = smoothstep(0, .5, m) * smoothstep(1, .5, m); float3 r = c.rgb * (1 + d * sin(_Don) * 1.6); r += r * pow(s, 7) * .55;
                return half4(SC_EkranTers(saturate(r), _Poz) * c.a, c.a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
