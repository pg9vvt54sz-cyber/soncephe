// SON CEPHE – Karayel Adası'nın kodla modellenmiş yapıları (ada89.js katMalzeme): bütün yüzeyler tek doku dizisinde, katman uv1.x'te. Son katman tel örgüdür (alfa kesme).
Shader "SonCephe/HaritaKatman"
{
    Properties { [NoScaleOffset] _Dizi("Yüzeyler", 2DArray) = "" {} _Cutoff("Kesme", Float) = .35 _Cull("", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #pragma require 2darray
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D_ARRAY(_Dizi); SAMPLER(sampler_Dizi);
    CBUFFER_START(UnityPerMaterial)
        half _Cutoff;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y)
    {
        half4 k = SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, float2(i.uv.x, -i.uv.y), floor(i.uv.z + .5)); if (i.uv.z > 12.5) { k.a *= 1 + max(0, log2(max(length(fwidth(i.uv.xy)) * 256, 1e-6))) * .5; clip(k.a - _Cutoff); } y.renk = k.rgb * i.renk.rgb;
    }
    void HKes(float4 uv, half4 renk, float3 ws) { if (uv.z > 12.5) clip(SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, float2(uv.x, -uv.y), 13).a - _Cutoff); }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull [_Cull]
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
            Name "ShadowCaster" Tags { "LightMode" = "ShadowCaster" } Cull [_Cull] ColorMask 0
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
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } Cull [_Cull] ColorMask R
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinNormalFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
    }
}
