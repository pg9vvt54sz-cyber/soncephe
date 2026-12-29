// SON CEPHE – ağaç, çalı, çimen ve uzak ağaç resmi (buyuk.js yaprakMat): alfa kesmeli yaprak, rüzgârda _Kok yüksekliğinin üstü _Sal oranında sallanır. Yaprağın arkası da aynı yönden aydınlanır, ışığı biraz geçirir.
Shader "SonCephe/HaritaYaprak"
{
    Properties { [NoScaleOffset] _BaseMap("Yaprak", 2D) = "white" {} _Cutoff("Kesme", Float) = .42 _Kok("Sallanmanın başladığı yükseklik", Float) = 1.2 _Sal("Sallanma", Float) = .012 _Cull("", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float4 _BaseMap_TexelSize;
    CBUFFER_START(UnityPerMaterial)
        half _Cutoff; float _Kok, _Sal;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL true
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local_fragment _DUZ
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float3 ip = HYER, p = i.yer.xyz; float f = max(0, p.y - _Kok) * _Sal, t = _HaritaZaman; p.x -= sin(t * 1.3 - ip.x * .3 + p.y * .7 + p.z) * f; p.z += cos(t * 1.1 + ip.z * .3 - p.x) * f; ws = TransformObjectToWorld(p);
    }
    half Alfa(float2 u)
    {
        half a = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, u).a;
        #ifndef _DUZ // uzakta yaprak incelip yok olmaz
            a *= 1 + max(0, log2(max(length(fwidth(u)) * 2048, 1e-6))) * .28;
        #endif
        return a;
    }
    void HYuzey(Ara i, inout Yuzey y) { clip(Alfa(i.uv.xy) - _Cutoff); y.renk = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb * i.renk.rgb; y.isima = y.renk * half3(.2, .25, .12); }
    void HKes(float4 uv, half4 renk, float3 ws) { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv.xy).a - _Cutoff); }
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
