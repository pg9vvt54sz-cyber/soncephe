// SON CEPHE – karargâhın Türk bayrağı (kaleciz56.js mF): 6 × 4 m kumaş köşede dalgalanır, ışığı biraz geçirir.
Shader "SonCephe/HaritaBayrak"
{
    Properties { [NoScaleOffset] _BaseMap("Bayrak", 2D) = "red" {} _Isima("Geçen ışık", Float) = .42 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
    CBUFFER_START(UnityPerMaterial)
        half _Isima;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    float dl(float2 p, float t) { float a = p.x / 6; return (sin(p.x * 1.55 - t * 5.2 + p.y * .45) * .30 + sin(p.x * 2.9 - t * 7.9 - p.y * .8) * .11) * smoothstep(0, .45, a) * (.55 + .6 * a); }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float3 p = HWeb(i.yer.xyz); float t = _HaritaZaman, d0 = dl(p.xy, t), dx = (dl(p.xy + float2(.05, 0), t) - d0) / .05, dy = (dl(p.xy + float2(0, .05), t) - d0) / .05;
        n = TransformObjectToWorldNormal(HWeb(normalize(float3(-dx, -dy, 1)))); ws = TransformObjectToWorld(HWeb(float3(p.x * .985, p.y - pow(max(0, p.x / 6), 1.6) * .42 + sin(t * 1.3) * .05 * p.x / 6, d0)));
    }
    void HYuzey(Ara i, inout Yuzey y) { y.renk = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb; y.isima = y.renk * _Isima; }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex HVert
            #pragma fragment HFrag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode" = "ShadowCaster" } Cull Off ColorMask 0
            HLSLPROGRAM
            #define HGOLGE
            #pragma vertex HDerinVert
            #pragma fragment HGolgeFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } Cull Off ColorMask R
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } Cull Off
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinNormalFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
    }
}
