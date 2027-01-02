// SON CEPHE – Çanakkale 1915 yapıları (cnk1915.js katiMat): on altı yüzey iki doku dizisindedir (renk; normal xy + pürüz), köşe hangisi olduğunu taşır. Köşe alfası pişmiş fener ışığıdır. Bayrak dalgalanır, ıslak taş göğü ve feneri yansıtır.
// _UZAK: normal dokusu ve yansıma yok. _KALDIRIM: köyün araziye oturan taş döşemesi (düz köşe düzeni, hep ıslak taş).
Shader "SonCephe/Harita1915"
{
    Properties { [NoScaleOffset] _Dizi("Yüzeyler", 2DArray) = "" {} [NoScaleOffset] _DiziN("Normal (xy) + pürüz", 2DArray) = "" {} _Cull("", Float) = 2 _KayF("Derinlik eğimi", Float) = 0 _KayU("Derinlik birimi", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #pragma require 2darray
    #define HFENER
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SC1915.hlsl"
    TEXTURE2D_ARRAY(_Dizi); SAMPLER(sampler_Dizi); TEXTURE2D_ARRAY(_DiziN); SAMPLER(sampler_DiziN);
    CBUFFER_START(UnityPerMaterial)
        float _KayF, _KayU;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local _ _UZAK _KALDIRIM
    #ifdef _KALDIRIM
        #define HUV(i) float4((i).uv, 7, 0)
    #else
        #define HUV(i) float4((i).uv * ORNEK_RENK.w, KATMAN(i), 0)
    #endif
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        #ifndef _KALDIRIM
            float3 u = HUV(i).xyz; if (u.z > 14.5 && u.z < 15.5 && u.x < .655 && u.y > .563) { float3 m = HWeb(HYER); float t = _HaritaZaman, bx = saturate((u.x - .002) / .652), f = m.x * .37 + m.z * .21; ws += n * ((.16 * sin(bx * 9 - t * 5.2 + f) + .07 * sin(bx * 17 - t * 8.3 + u.y * 9 + f)) * bx); ws.y += bx * .06 * sin(t * 3.1 + f + bx * 4); }
        #endif
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 u = i.uv.xy; float kn = floor(i.uv.z + .5); half3 v = i.renk.rgb * 1.59375, kd = SAMPLE_TEXTURE2D_ARRAY(_Dizi, sampler_Dizi, u, kn).rgb; kd = lerp(dot(kd, half3(.3, .59, .11)).xxx, kd, .92); if (kn > 9.5 && kn < 10.5) kd *= .8; if (kn > 2.5 && kn < 3.5) kd = lerp(dot(kd, half3(.3, .59, .11)).xxx, kd, .62) * half3(.94, .92, .88); kd *= v;
        // ıslak taş: iri lekeler hâlinde su birikintisi (gBk). Doku adımı daldan önce alınır
        float gBk = 0; float2 bx = ddx(u), by = ddy(u); UNITY_BRANCH if (kn > 6.5 && kn < 7.5) { float ac = smoothstep(.26, .42, v.g); gBk = ac * smoothstep(.45, .53, SAMPLE_TEXTURE2D_ARRAY_GRAD(_Dizi, sampler_Dizi, u * .173 + .31, 12, bx * .173, by * .173).g * .62 + SAMPLE_TEXTURE2D_ARRAY_GRAD(_Dizi, sampler_Dizi, u.yx * .067 + .17, 12, bx.yx * .067, by.yx * .067).g * .62); kd *= lerp(1, lerp(.74, .42, gBk), ac); }
        bool cam = kn > 14.5 && u.x > .292 && u.x < .392 && u.y > .421 && u.y < .520; half3 fn = i.fener; y.renk = kd; y.isima = kd * (_FenerRenk * pow(abs(i.renk.a), 1.25) * 1.9 + fn);
        #ifndef _UZAK
            half3 g = SAMPLE_TEXTURE2D_ARRAY(_DiziN, sampler_DiziN, u, kn).xyz; half3 nk = HNormal(i.ws, y.normal, u, half3((g.xy * 2 - 1) * (1.15 * (1 - .85 * gBk)), 1)); y.normal = kn < 14.5 ? nk : y.normal;
            half3 V = GetWorldSpaceNormalizeViewDir(i.ws); float fr = pow(1 - saturate(dot(y.normal, V)), 4), up = saturate(reflect(-V, y.normal).y * .5 + .5), isl = kn > 6.5 && kn < 7.5 ? 1 : 0;
            y.isima += _Gok15 * (up * (1 - g.z * (1 - .9 * gBk)) * (.035 + .45 * fr) * dot(v, half3(.36, .36, .36)) * (1 + 1.6 * isl - 1.5 * gBk)) + fn * (isl * (.10 + 2.2 * fr) * (g.x + gBk));
        #endif
        if (cam) { y.ham = 1; y.renk = half3(1, .66, .30) * (.55 + 1.5 * min(1, _FenerRenk.r)); }
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull [_Cull] Offset [_KayF], [_KayU]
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
