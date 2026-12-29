// SON CEPHE – karargâh (kaleciz56.js malz()): tek malzeme, köşe türüne göre doku (uv1.x: 0 sıva, 1 taş, 2 tahta, 3 beton, 4 ışıklı). uv1.y yıpranma: sıvanın dökülen yerinden tuğla çıkar. _IC: bina içi, güneş girmez.
Shader "SonCephe/HaritaKale"
{
    Properties { [NoScaleOffset] _Siva("Sıva", 2D) = "gray" {} [NoScaleOffset] _Tas("Taş", 2D) = "gray" {} [NoScaleOffset] _Tah("Tahta", 2D) = "gray" {} [NoScaleOffset] _Tug("Tuğla", 2D) = "gray" {} [NoScaleOffset] _Bet("Beton", 2D) = "gray" {} _IcK("İç ışık: taban, y, x, z", Vector) = (.528,.0792,.0792,.033) _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_Siva); SAMPLER(sampler_Siva); TEXTURE2D(_Tas); TEXTURE2D(_Tah); TEXTURE2D(_Tug); TEXTURE2D(_Bet);
    CBUFFER_START(UnityPerMaterial)
        half4 _IcK;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL false
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local_fragment _IC
    #define KD(t, k) SAMPLE_TEXTURE2D_GRAD(t, sampler_Siva, u * float2(k, -(k)), ux * float2(k, -(k)), uy * float2(k, -(k))).rgb
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 u = i.uv.xy, ux = ddx(u), uy = ddy(u); half tur = i.uv.z, yip = i.uv.w; half3 k; half gn = 0, n1 = dot(KD(_Bet, .047), half3(.333, .333, .333)), n2 = dot(KD(_Tas, .13), half3(.333, .333, .333));
        UNITY_BRANCH if (tur < .5)
        {
            k = KD(_Siva, .30); k = lerp(dot(k, half3(.333, .333, .333)).xxx, k, .5) * 1.32; half p = smoothstep(.50, .56, (n1 - .42) * 1.25 + (n2 - .4) * .65 + yip + .27); half3 t = KD(_Tug, .42); t = lerp(dot(t, half3(.333, .333, .333)).xxx, t, .52) * half3(1.02, .84, .72) * 1.1;
            half kn = smoothstep(0, .4, p) * (1 - smoothstep(.6, 1, p)); k = lerp(k, t, p); k *= 1 - kn * .45;
        }
        else if (tur < 1.5) { k = KD(_Tas, .34); k = lerp(dot(k, half3(.333, .333, .333)).xxx, k, .62) * 1.4; k *= 1 - .5 * smoothstep(.2, .7, yip) * n2; }
        else if (tur < 2.5) k = KD(_Tah, .5) * 1.35;
        else if (tur < 3.5) k = dot(KD(_Bet, .27), half3(.333, .333, .333)).xxx * 1.35;
        else { k = 1; gn = 1; }
        k *= .86 + .32 * n1; y.renk = k * i.renk.rgb;
        #ifdef _IC
            half3 wn = HWeb(y.normal); y.ham = 1; y.renk = lerp(y.renk * (_IcK.x + _IcK.y * wn.y + _IcK.z * wn.x + _IcK.w * wn.z), i.renk.rgb, gn);
        #else
            y.renk = lerp(y.renk, i.renk.rgb, gn); y.ham = gn;
        #endif
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Back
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
            Name "ShadowCaster" Tags { "LightMode" = "ShadowCaster" } Cull Back ColorMask 0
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
            Name "DepthOnly" Tags { "LightMode" = "DepthOnly" } Cull Back ColorMask R
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode" = "DepthNormals" } Cull Back
            HLSLPROGRAM
            #pragma vertex HDerinVert
            #pragma fragment HDerinNormalFrag
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaGecis.hlsl"
            ENDHLSL
        }
    }
}
