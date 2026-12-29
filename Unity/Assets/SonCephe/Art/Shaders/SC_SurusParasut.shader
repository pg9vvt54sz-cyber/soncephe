// SON CEPHE – paraşüt kanadı (parasut.js): açılma, dalgalanma, fren ve yere serilme köşede; desen kanadın bütününe bir kez serilir. uv kumaş, uv2 kn, uv3 dk
Shader "SonCephe/SurusParasut"
{
    Properties
    {
        _BaseMap("Renk", 2D) = "white" {}
        _BaseColor("Renk çarpanı", Color) = (1,1,1,1)
        _Cutoff("Alfa eşiği", Range(0,1)) = 0.5
        _BumpMap("Normal", 2D) = "bump" {}
        _BumpScale("Normal gücü", Float) = 1
        _MetallicGlossMap("Metal/Kapanma/Pürüzsüzlük", 2D) = "white" {}
        _OcclusionMap("Kapanma (G)", 2D) = "white" {}
        _OcclusionStrength("Kapanma gücü", Range(0,1)) = 1
        _Metallic("Metal", Range(0,1)) = 0
        _Smoothness("Pürüzsüzlük", Range(0,1)) = 0.18
        [HDR] _EmissionColor("Işıma", Color) = (0,0,0,1)
        _Desen("Desen", 2D) = "gray" {}
        _Ac("Açılma, -, kapanma, saat", Vector) = (1,0,0,0)
        _Fren("Sol, sağ fren", Vector) = (0,0,0,0)
        _Kenar("Kenar rengi (a: var)", Color) = (0,0,0,0)
        _Surface("", Float) = 0
        _Blend("", Float) = 0
        _AlphaClip("", Float) = 0
        _Cull("Yüz eleme", Float) = 0
        _SrcBlend("", Float) = 1
        _DstBlend("", Float) = 0
        _SrcBlendAlpha("", Float) = 1
        _DstBlendAlpha("", Float) = 0
        _ZWrite("", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "UniversalMaterialType"="Lit" }
        LOD 300

        HLSLINCLUDE
        #include "Assets/SonCephe/Art/Shaders/SC_Pbr.hlsl"
        CBUFFER_START(UnityPerMaterial)
            SC_ORTAK_CB
            float4 _Ac, _Fren; half4 _Kenar;
        CBUFFER_END
        #include "Assets/SonCephe/Art/Shaders/SC_SurusBicim.hlsl"
        TEXTURE2D(_Desen); SAMPLER(sampler_Desen);
        void SCKose(inout Giris i) { i.yer.xyz = Bicim(i.yer.xyz, i.uv2.xyz); }
        void SCKes(Ara i, float uzak) { }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            float2 u = float2(i.uv2.z * .5 + .5, 1 - i.uv2.y); half3 d = SAMPLE_TEXTURE2D(_Desen, sampler_Desen, u).rgb; half3 kumas = y.renk; y.renk = kumas * d * i.uv3.y;
            if (_Kenar.a > .5)
            {   // RP kelebek: rose gold kenar, küçük kristaller
                half k = max(smoothstep(.985, .992, abs(u.x * 2 - 1)), max(smoothstep(.990, .996, u.y), smoothstep(.024, .014, u.y))); y.renk = lerp(d * lerp(1, i.uv3.y, .45), _Kenar.rgb, k);
                float r = frac(sin(dot(floor(u * float2(260, 90)), float2(12.9898, 78.233))) * 43758.5453); y.renk += step(.9955, r) * (.35 + .65 * pow(max(0, sin(_Ac.w * 2.6 + r * 900)), 6)) * half3(.75, .62, .80);
            }
            y.isima += y.renk * .34;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
            ZWrite [_ZWrite]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
            #pragma shader_feature_local_fragment _OCCLUSIONMAP
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _SURFACE_TYPE_TRANSPARENT
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #define GECIS_ILERI
            #include "Assets/SonCephe/Art/Shaders/SC_PbrGecis.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            #define GECIS_GOLGE
            #include "Assets/SonCephe/Art/Shaders/SC_PbrGecis.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #define GECIS_DERINLIK
            #include "Assets/SonCephe/Art/Shaders/SC_PbrGecis.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #define GECIS_NORMAL
            #include "Assets/SonCephe/Art/Shaders/SC_PbrGecis.hlsl"
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
