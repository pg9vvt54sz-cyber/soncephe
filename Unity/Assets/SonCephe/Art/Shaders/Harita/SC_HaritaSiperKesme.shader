// SON CEPHE – siperin alfa kesmeli yüzeyleri: ot, dal, ağ, bez (siperciz52.js kesme()). Uzakta mip ortalaması ince teli yok etmesin diye alfa kademeyle büyür. _IC: tünel içi. _BAYRAK: dalgalanan bayrak
Shader "SonCephe/HaritaSiperKesme"
{
    Properties { [NoScaleOffset] _Kes("Doku", 2D) = "white" {} _Cutoff("Kesme", Float) = .4 _Cull("", Float) = 0 _OrnekRenk("", Vector) = (1,1,1,1) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_Kes); SAMPLER(sampler_Kes); float4 _Kes_TexelSize;
    CBUFFER_START(UnityPerMaterial)
        half _Cutoff;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    float4 _HaritaAgiz[6]; float3 _HaritaGun;
    #define HTEK_NORMAL false
    #pragma shader_feature_local _IC
    #pragma shader_feature_local _BAYRAK
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        #ifdef _IC
            for (int k = 0; k < 6; k++) ek.w += _HaritaAgiz[k].w * exp(-length(_HaritaAgiz[k].xyz - ws) / 3.6) * .6;
        #endif
        #ifdef _BAYRAK // M.bayrak: bez uçta dalgalanır, dar açıdan bakılınca kameraya doğru açılır
            float3 k0 = HWeb(HYER), p = HWeb(i.yer.xyz); float t = _HaritaZaman, bx = saturate(p.x / 1.42), fz = k0.x * .37 + k0.z * .21; float3 d = p; d.z = p.z * .35 + bx * (.13 * sin(p.x * 4.6 - t * 5.2 + fz) + .05 * sin(p.x * 9 - t * 8.3 + p.y * 2 + fz)); d.y += bx * .05 * sin(t * 3.1 + fz + p.x * 2);
            float2 bv = normalize(HWeb(_WorldSpaceCameraPos).xz - k0.xz), ba = float2(.878, -.479), bp = float2(-bv.y, bv.x); bp *= dot(bp, ba) < 0 ? -1 : 1; float bs = abs(dot(bp, ba)); ba = normalize(lerp(ba, bp, (1 - smoothstep(.55, .95, bs)) * .8)); d.xz = float2(d.x * ba.x - d.z * ba.y, d.x * ba.y + d.z * ba.x);
            ws = TransformObjectToWorld(HWeb(d));
        #endif
    }
    half4 KesDoku(float2 u)
    {
        half4 dk = SAMPLE_TEXTURE2D(_Kes, sampler_Kes, float2(u.x, 1 - u.y)); float2 d1 = ddx(u) * _Kes_TexelSize.zw, d2 = ddy(u) * _Kes_TexelSize.zw; dk.a *= 1 + max(0, .5 * log2(max(max(dot(d1, d1), dot(d2, d2)), 1e-9))) * .1; return dk;
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        half4 dk = KesDoku(i.uv.xy); clip(dk.a - _Cutoff);
        #ifndef _BAYRAK
            if (i.renk.a < .7) dk.rgb = lerp(dot(dk.rgb, half3(.3, .59, .11)).xxx, dk.rgb, .30) * half3(.62, .57, .52);
        #endif
        #ifdef _IC
            y.ham = 1; y.renk = dk.rgb * (i.renk.rgb * 2 + _HaritaGun * i.ek.w);
        #else
            y.renk = dk.rgb * i.renk.rgb;
            #ifndef _BAYRAK
                y.isima = y.renk * _HaritaSek * 2;
            #endif
        #endif
    }
    void HKes(float4 uv, half4 renk, float3 ws) { clip(KesDoku(uv.xy).a - _Cutoff); }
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
