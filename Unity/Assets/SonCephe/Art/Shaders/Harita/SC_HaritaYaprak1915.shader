// SON CEPHE – Çanakkale 1915 ağaç, çalı, ot ve çiçek yaprağı (cnk1915.js yaprakMat15): sıkışık köşe düzeni; rüzgârda yükseldikçe daha çok sallanır, ışığı biraz geçirir, yakındaki fenerle aydınlanır.
Shader "SonCephe/HaritaYaprak1915"
{
    Properties { [NoScaleOffset] _BaseMap("Yaprak", 2D) = "white" {} _Cutoff("Kesme", Float) = .42 _Sal("Sallanma", Float) = .011 _Cull("", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #define HFENER
    #define HYESIL
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SC1915.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
    CBUFFER_START(UnityPerMaterial)
        half _Cutoff; float _Sal;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL true
    #define HUV(i) float4((i).uv * ORNEK_RENK.w, 0, 0)
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float3 ip = HWeb(HYER), p = HWeb(i.yer.xyz) * length(GetObjectToWorldMatrix()._m00_m10_m20); float t = _HaritaZaman, h = p.y, f = min(.22, max(0, h) * _Sal);
        float2 d = float2(sin(t * 1.4 + ip.x * .3 + h * .5) + .4 * sin(t * 3.7 + p.x * 1.9 + ip.z), cos(t * 1.2 + ip.z * .3 + h * .4) + .4 * cos(t * 3.1 + p.z * 2.1 + ip.x)) * f; ws += float3(-d.x, 0, d.y);
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 u = i.uv.xy; half4 d = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, u); clip(d.a * (1 + max(0, log2(max(length(fwidth(u)) * 1024, 1e-6))) * .32) - _Cutoff); // uzakta yaprak incelip yok olmaz
        half3 kd = d.rgb; if (kd.g * 1.12 > kd.r) kd = lerp(dot(kd, half3(.3, .59, .11)).xxx, kd, .52) * half3(.90, .84, .66);
        y.renk = kd * i.renk.rgb * 1.59375; y.isima = y.renk * (_Yap15 + i.fener); y.yesil = kd.g * 1.12 > kd.r;
    }
    void HKes(float4 uv, half4 renk, float3 ws) { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv.xy).a - .45); }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "Queue" = "AlphaTest" }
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
