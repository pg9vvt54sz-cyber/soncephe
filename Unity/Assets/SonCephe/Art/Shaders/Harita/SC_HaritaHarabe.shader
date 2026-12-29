// SON CEPHE – yıkık köyler, kışla, çukur ve çakıllar (harabeciz126.js mal()): on dört yüzey tek doku dizisindedir, köşe hangisi olduğunu taşır (uv1.x). Köşe alfası 1'den küçükse yüzey dokunun yüksekliğine göre dağılır.
Shader "SonCephe/HaritaHarabe"
{
    Properties { [NoScaleOffset] _Dizi("Yüzeyler (alfa: yükseklik)", 2DArray) = "" {} _Cull("", Float) = 2 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #pragma require 2darray
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D_ARRAY(_Dizi); SAMPLER(sampler_Dizi);
    CBUFFER_START(UnityPerMaterial)
        float _En;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    half3 Kabart(float3 ws, half3 n, float h, float f, float egim)
    {
        float3 sx = ddx(ws), sy = ddy(ws), r1 = cross(sy, n), r2 = cross(n, sx); float dt = dot(sx, r1); float3 gr = sign(dt) * (ddx(h) * r1 + ddy(h) * r2) * f; gr *= min(1, egim * abs(dt) / max(length(gr), 1e-9)); float3 o = abs(dt) * n - gr; return dot(o, o) > 1e-20 ? normalize(o) : n;
    }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 u = i.uv.xy; float kt = floor(i.uv.z + .5); half4 d = SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, float2(u.x, -u.y), kt), d2 = SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, float2(u.y * .23 + .37, -(u.x * .23 + .37)), kt);
        half h = d.a; if (i.renk.a < .99) clip(i.renk.a - (h * .55 + .22)); if (kt < 4) d.rgb *= .72 + dot(d2.rgb, half3(.9, .9, .9)); // büyük lekeler: aynı doku, iri ölçek
        y.renk = d.rgb * i.renk.rgb * 2; float f = (1 - smoothstep(10, 60, distance(_WorldSpaceCameraPos, i.ws))) * .03; half3 nk = Kabart(i.ws, y.normal, h, f, .6); y.normal = f > .0006 ? nk : y.normal; y.isima = y.renk * SampleSH(y.normal) * .75; // web: dolaylı ışık × 1,75
    }
    void HKes(float4 uv, half4 renk, float3 ws) { if (renk.a < .99) clip(renk.a - (SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, float2(uv.x, -uv.y), floor(uv.z + .5)).a * .55 + .22)); }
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
