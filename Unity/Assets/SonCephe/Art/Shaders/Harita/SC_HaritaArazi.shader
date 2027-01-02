// SON CEPHE – Çanakkale arazisi (zemin52.js araziMat). _UZAK: 100 m'den uzaktaki parçalar; yakın ayrıntı katmanları hiç okunmaz.
Shader "SonCephe/HaritaArazi"
{
    Properties
    {
        [NoScaleOffset] _B1("Hazır renk (karekök) + kaya payı", 2D) = "gray" {} [NoScaleOffset] _B2("n1, n2, kayalık yama, ton", 2D) = "gray" {} [NoScaleOffset] _B3("Üç toprağın ayrıntısı + yükseklik", 2D) = "gray" {} [NoScaleOffset] _Kir("Kireçtaşı", 2D) = "gray" {} [NoScaleOffset] _Mac("Kazılmış toprak (R)", 2D) = "black" {} [NoScaleOffset] _Hav("Kuşbakışı", 2D) = "gray" {} [NoScaleOffset] _Cim("Çimen", 2D) = "gray" {} [NoScaleOffset] _CamurD("Islak çamur", 2D) = "gray" {} [NoScaleOffset] _CamurN("Çamurun eğimi (RG) ve yüksekliği (B)", 2D) = "gray" {}
        _En("Harita boyu", Float) = 4000 _Cull("", Float) = 2
    }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SCGok15.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    CBUFFER_START(UnityPerMaterial)
        float _En;
    CBUFFER_END
    #include "Assets/SonCephe/Art/Shaders/Harita/SCZemin.hlsl"
    #define HTEK_NORMAL true
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { ek.xyz = n; }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float3 w = HWeb(i.ws); half zH; Camur m; y.renk = HZemin(w, HWeb(normalize(i.ek.xyz)), _En, 0, ddx(w), ddy(w), zH, m); y.normal = HKabar15(y.normal, m);
        #ifndef _UZAK
            float f = (1 - smoothstep(8, 46, distance(_WorldSpaceCameraPos, i.ws))) * .016 * (1 - m.pay); half3 k = HKabart(i.ws, y.normal, zH, f, .42); y.normal = f > .0005 ? k : y.normal;
        #endif
        HIslak15(i.ws, y.normal, m, y.renk, y.isima);
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+40" }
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
            #pragma shader_feature_local_fragment _UZAK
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
