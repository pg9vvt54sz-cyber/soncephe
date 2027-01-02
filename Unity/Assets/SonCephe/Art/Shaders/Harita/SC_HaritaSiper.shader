// SON CEPHE – siperin katı yüzeyleri (siperciz52.js kati()): köşe alfası dokuyu seçer – ahşap/torba atlası, siper toprağı, metal, lamba ışığı ya da arazinin aynı toprağı (ıslaklık 0…1).
// _IC: tünel içi, ışık köşelere pişmiştir ve ağızlardan gün ışığı sızar. _YAKIN: normal haritaları.
Shader "SonCephe/HaritaSiper"
{
    Properties
    {
        [NoScaleOffset] _Kit("Atlas", 2D) = "gray" {} [NoScaleOffset][Normal] _KitN("Atlas normali", 2D) = "bump" {} [NoScaleOffset] _Kt("Siper toprağı", 2D) = "gray" {} [NoScaleOffset][Normal] _KtN("Toprak normali", 2D) = "bump" {} [NoScaleOffset] _Met("Metal", 2D) = "gray" {} [NoScaleOffset] _Top("Kahverengi toprak", 2D) = "gray" {} [NoScaleOffset] _Okr("Okra toprak", 2D) = "gray" {}
        [NoScaleOffset] _B1("", 2D) = "gray" {} [NoScaleOffset] _B2("", 2D) = "gray" {} [NoScaleOffset] _B3("", 2D) = "gray" {} [NoScaleOffset] _Kir("", 2D) = "gray" {} [NoScaleOffset] _Mac("", 2D) = "black" {} [NoScaleOffset] _Cim("", 2D) = "gray" {} [NoScaleOffset] _CamurD("", 2D) = "gray" {} [NoScaleOffset] _CamurN("", 2D) = "gray" {}
        _En("Harita boyu", Float) = 4000 _Cull("", Float) = 2 _KayF("Derinlik eğimi", Float) = 0 _KayU("Derinlik birimi", Float) = 0
    }
    HLSLINCLUDE
    #pragma target 3.5
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #ifndef INSTANCING_ON
    #define _OrnekRenk float4(1, 1, 1, 1)
    #endif
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SCGok15.hlsl"
    TEXTURE2D(_Kit); SAMPLER(sampler_Kit); TEXTURE2D(_KitN); TEXTURE2D(_Kt); SAMPLER(sampler_Kt); TEXTURE2D(_KtN); TEXTURE2D(_Met); TEXTURE2D(_Top); TEXTURE2D(_Okr);
    CBUFFER_START(UnityPerMaterial)
        float _En;
    CBUFFER_END
    #define HZEMIN_YAKIN
    #include "Assets/SonCephe/Art/Shaders/Harita/SCZemin.hlsl"
    float4 _HaritaAgiz[6]; float3 _HaritaGun, _HaritaGok; // en yakın altı tünel ağzı (Unity dünyası, w: açık), gün ve gök payı (siperciz52.js GUN, GOK)
    #define HTEK_NORMAL true
    #pragma shader_feature_local _IC
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        #ifdef _IC
            for (int k = 0; k < 6; k++) { float3 d = _HaritaAgiz[k].xyz - ws; float l = length(d); ek.w += _HaritaAgiz[k].w * exp(-l / 3.6) * (.30 + .85 * max(0, dot(n, d) / max(l, .01))); }
        #endif
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 u = i.uv.xy, ux = ddx(u), uy = ddy(u); float3 w = HWeb(i.ws), wx = ddx(w), wy = ddy(w); half a = i.renk.a, ms = a * 3, su = 0, zH = 0; half3 dk, isik = 0; Camur m = (Camur)0;
        UNITY_BRANCH if (ms < .5) { dk = ZGRAD(_Kit, sampler_Kit, u, ux, uy).rgb * 1.06; if (u.y > .959 && u.y < .983) dk = lerp(dot(dk, half3(.3, .59, .11)).xxx, dk, .30) * half3(.62, .57, .52); }
        else if (ms < 1.25)
        {
            dk = ZGRAD(_Kt, sampler_Kt, u, ux, uy).rgb; half4 p = ZGRAD(_Top, sampler_Kt, u * .72, ux * .72, uy * .72), q = ZGRAD(_Okr, sampler_Kt, u.yx * .66 + .3, ux.yx * .66, uy.yx * .66);
            dk = lerp(dk, lerp(p.rgb * 1.15, q.rgb, smoothstep(.35, .7, q.a - p.a + .5)) * (.45 + dot(dk, half3(1.5, 1.5, 1.5))), .55); dk = lerp(dot(dk, half3(.3, .5, .2)).xxx, dk, .62) * 1.04;
        }
        else if (ms < 1.75) dk = ZGRAD(_Met, sampler_Kit, u, ux, uy).rgb;
        else if (ms < 2.3) { dk = half3(1, .74, .40); isik = dk * 2.6; }
        else { float3 yx = cross(wx, wy); gDz = smoothstep(.90, .985, abs(yx.y) / max(length(yx), 1e-9)); half r = saturate((ms - 2.553) / .447) * gDz; dk = HZemin(w, float3(0, 1, 0), _En, ms < 2.48 ? .45 : 0, wx, wy, zH, m); su = smoothstep(.06, .30, r * 1.15 - zH * .55); dk *= lerp(1, .58, smoothstep(0, .5, r)) * lerp(1, .40, su) * lerp(1.7, 1, gDz); }
        half3 v = i.renk.rgb;
        #ifdef _IC
            y.ham = 1; y.renk = dk * (v * 2 + _HaritaGun * i.ek.w) + isik + (v + _HaritaGun * i.ek.w * .5) * su * pow(1 - saturate(GetWorldSpaceNormalizeViewDir(i.ws).y), 2.5) * .20;
        #else
            y.renk = dk * v;
            #ifdef _YAKIN
                half3 t = half3(0, 0, 1); UNITY_BRANCH if (a < .16) t = UnpackNormalScale(ZGRAD(_KitN, sampler_Kit, u, ux, uy), 1.1); else if (a < .42) t = UnpackNormalScale(ZGRAD(_KtN, sampler_Kt, u, ux, uy), 1.1);
                half3 nk = HNormal(i.ws, y.normal, u, t), nz = HKabart(i.ws, HKabar15(y.normal, m), zH, (1 - smoothstep(5, 26, distance(_WorldSpaceCameraPos, i.ws))) * .026 * (1 - m.pay) * (1 - su), .75); y.normal = a > .78 ? nz : a < .42 ? nk : y.normal;
            #endif
            y.isima = isik + (ms < 2.3 ? y.renk * _HaritaSek : 0) + _HaritaGok * su * (.05 + .62 * pow(1 - saturate(dot(y.normal, GetWorldSpaceNormalizeViewDir(i.ws))), 3)) * min(1, dot(v, half3(.45, .45, .45)));
            UNITY_BRANCH if (ms > 2.3 && su < .5) HIslak15(i.ws, y.normal, m, y.renk, y.isima);
        #endif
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
            #pragma shader_feature_local_fragment _YAKIN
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
