// SON CEPHE – zafer töreninde dikilen bayrak (zafer55.js bayrakMalzeme): 1,84 × 1,2 m kumaş köşede dalgalanır.
Shader "SonCephe/ZaferBayragi"
{
    Properties { [NoScaleOffset] _BaseMap("Bayrak", 2D) = "red" {} _Isima("Geçen ışık", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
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
    // u: web'in doku noktası (y aşağı doğru artar)
    float3 dalga(float2 u) { float k = smoothstep(0, .35, u.x), f = u.x * 6.4 - _HaritaZaman * 5.2 + u.y * .9; return float3(-.045 * k * (.5 + .5 * sin(f)), -.10 * u.x * u.x + .025 * k * sin(f * .7 + 1), (.17 * sin(f) + .06 * sin(f * 1.9 + u.y * 3)) * (.12 + .88 * u.x) * k); }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float2 u = float2(i.uv.x, 1 - i.uv.y); float3 d = dalga(u), du = (dalga(u + float2(.01, 0)) - d) / .01 + float3(1.84, 0, 0), dv = (dalga(u + float2(0, .01)) - d) / .01 + float3(0, -1.2, 0);
        n = TransformObjectToWorldNormal(HWeb(normalize(cross(dv, du)))); ws = TransformObjectToWorld(i.yer.xyz + HWeb(d));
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
