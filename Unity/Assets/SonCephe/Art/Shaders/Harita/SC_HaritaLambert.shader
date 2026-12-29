// SON CEPHE – haritaların kodla çizilen duran parçaları: web'in MeshLambertMaterial'ı (doku × köşe rengi × kopya rengi), isteğe bağlı normal haritası, alfa kesme, seken ışık.
// _BOYA: köşe alfası 1 olan yer kopyanın rengini alır, 0 olan (kapı kolu, menteşe) kendi renginde kalır (kapi50.js). _SUTUN: doku üç sütundur, sütunu kopya renginin alfası seçer (uzak kapı).
Shader "SonCephe/HaritaLambert"
{
    Properties
    {
        [MainTexture] _BaseMap("Doku", 2D) = "white" {} [Normal] _BumpMap("Normal", 2D) = "bump" {} [MainColor] _BaseColor("Renk", Color) = (1,1,1,1) _OrnekRenk("Kopya rengi", Vector) = (1,1,1,1)
        _BumpScale("Normal gücü", Float) = 1 _Cutoff("Kesme", Range(0,1)) = .5 _Isima("Kendi ışıması (doku ile çarpılır)", Vector) = (0,0,0,0) _Sek("Seken ışık payı", Float) = 0 _Kose("Köşe rengi tabanı, çarpanı", Vector) = (0,1,0,0)
        [Toggle(_ALPHATEST_ON)] _AlphaClip("Alfa kesme", Float) = 0 [Toggle(_NORMALMAP)] _NormalVar("Normal haritası", Float) = 0 [Toggle(_BOYA)] _Boya("Boya maskesi", Float) = 0 [Toggle(_SUTUN)] _Sutun("Üç sütun", Float) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Yüz", Float) = 2 _SrcBlend("", Float) = 1 _DstBlend("", Float) = 0 _ZWrite("", Float) = 1 _Kay("Derinlik kayması", Float) = 0
    }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
    CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor; half4 _Isima; float4 _Kose; half _BumpScale; half _Cutoff; half _Sek;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #ifdef _BOYA
        #define HORNEK(c, o) half4((c).rgb * lerp(half3(1, 1, 1), (o).rgb, (c).a), 1)
    #endif
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        ek.xy = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw;
        #ifdef _SUTUN
            ek.x = (ek.x + ORNEK_RENK.w) / 3.0;
        #endif
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.ek.xy) * _BaseColor;
        #ifdef _ALPHATEST_ON
            clip(c.a - _Cutoff);
        #endif
        c.rgb *= _Kose.x + _Kose.y * i.renk.rgb; y.renk = c.rgb; y.alfa = c.a; y.isima = c.rgb * _Isima.rgb + c.rgb * _HaritaSek * _Sek;
        #ifdef _NORMALMAP
            y.normal = HNormal(i.ws, y.normal, i.ek.xy, UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.ek.xy), _BumpScale));
        #endif
    }
    void HKes(float4 uv, half4 renk, float3 ws)
    {
        #ifdef _ALPHATEST_ON
            clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv.xy * _BaseMap_ST.xy + _BaseMap_ST.zw).a * _BaseColor.a - _Cutoff);
        #endif
    }
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local _ALPHATEST_ON
    #pragma shader_feature_local _BOYA
    #pragma shader_feature_local _SUTUN
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull [_Cull] Blend [_SrcBlend] [_DstBlend] ZWrite [_ZWrite] Offset [_Kay], [_Kay]
            HLSLPROGRAM
            #pragma vertex HVert
            #pragma fragment HFrag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma shader_feature_local_fragment _NORMALMAP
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
    FallBack Off
}
