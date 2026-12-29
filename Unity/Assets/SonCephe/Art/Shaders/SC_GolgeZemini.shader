// SON CEPHE – resimli zeminin üstünde yalnız gölgeyi gösteren saydam düzlem (three.js ShadowMaterial). _Temas doluysa yumuşak temas gölgesi çizer.
Shader "SonCephe/GolgeZemini"
{
    Properties
    {
        _BaseColor("Gölge rengi ve koyuluğu", Color) = (0,0,0,.5)
        _BaseMap("Temas gölgesi (alfa)", 2D) = "white" {}
        _Temas("Temas gölgesi", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-100" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Golge"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor; half _Temas;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; };
            Ara vert(float4 yer : POSITION, float2 uv : TEXCOORD0) { Ara o; o.ws = TransformObjectToWorld(yer.xyz); o.cs = TransformWorldToHClip(o.ws); o.uv = uv; return o; }
            half4 frag(Ara i) : SV_Target
            {
                half k = _Temas > .5 ? SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a : 1 - MainLightRealtimeShadow(TransformWorldToShadowCoord(i.ws));
                // web karışımı sRGB'de yapar, URP doğrusalda: aynı koyuluk için alfa çevrilir
                half a = saturate(_BaseColor.a * k); return half4(_BaseColor.rgb, 1 - pow(max(1e-4, 1 - a), 2.2));
            }
            ENDHLSL
        }
    }
    Fallback Off
}
