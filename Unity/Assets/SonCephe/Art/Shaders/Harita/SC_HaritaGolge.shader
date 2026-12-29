// SON CEPHE – yalnız gölge düşüren yüzey: siperin gölge ağı (siperciz52.js: gölge haritasına sade parçalar çizilir, görünen ağ çizilmez).
Shader "SonCephe/HaritaGolge"
{
    Properties { _Cull("", Float) = 2 }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    CBUFFER_START(UnityPerMaterial)
        float _Bos;
    CBUFFER_END
    #define HTEK_NORMAL true
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y) { }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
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
    }
}
