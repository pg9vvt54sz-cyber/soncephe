// SON CEPHE – Çanakkale'nin maki çalısı ve kuru otu (_OT): yesil56.js mal(). Kopya verisi (_OrnekRenk): x tür (dokunun satırı), y kuruluk, z ton. _Aralik: bu düzeyin çizildiği uzaklık aralığı; sonunda küçülerek kaybolur.
Shader "SonCephe/HaritaMaki"
{
    Properties { [NoScaleOffset] _BaseMap("Yaprak", 2D) = "white" {} _Cutoff("Kesme", Float) = .36 _Cull("", Float) = 0 _Aralik("Yakın, uzak (m)", Vector) = (0,30,0,0) _OrnekRenk("", Vector) = (0,0,0,0) }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float4 _BaseMap_TexelSize;
    CBUFFER_START(UnityPerMaterial)
        float4 _Aralik; half _Cutoff;
        #ifndef INSTANCING_ON
        float4 _OrnekRenk;
        #endif
    CBUFFER_END
    #define HTEK_NORMAL true
    #define HORNEK(c, o) half4((o).xyz, 1)
    #pragma multi_compile_instancing
    #pragma instancing_options assumeuniformscaling nolightprobe nolightmap
    #pragma shader_feature_local _OT
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float3 mr = HYER, p = i.yer.xyz; float sl = _HaritaZaman * 1.9 - mr.x * .31 + mr.z * .23, du = distance(_WorldSpaceCameraPos, mr); ek = float4(i.uv, p.y, 0);
        #ifdef _OT
            p.x -= sin(sl + p.y * 2) * .09 * p.y; n = float3(0, 1, 0);
        #else
            p.x -= sin(sl + p.y * 2) * .022 * p.y; n = normalize(lerp(float3(0, 1, 0), n, .6)); ek.y += floor(ORNEK_RENK.x + .5) * .25;
        #endif
        p *= saturate((_Aralik.y - du) / max(1, _Aralik.y * .14)) * step(_Aralik.x, du); ws = TransformObjectToWorld(p);
    }
    half4 Yaprak(float2 u)
    {
        half4 k = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, float2(u.x, 1 - u.y)); float2 d1 = ddx(u) * _BaseMap_TexelSize.zw, d2 = ddy(u) * _BaseMap_TexelSize.zw; k.a *= 1 + max(0, .5 * log2(max(max(dot(d1, d1), dot(d2, d2)), 1e-9))) * .22; return k; // uzakta yaprak incelip yok olmaz
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        half4 k = Yaprak(i.ek.xy); half vH = i.ek.z, pr = dot(k.rgb, half3(.3, .55, .15)), kuru = i.renk.y;
        #ifdef _OT
            k.a *= step(abs(frac(i.ek.x * 2) * 2 - 1), .42 + vH * 1.7); k.rgb = lerp(k.rgb * half3(.98, 1.04, .70), pr * half3(1.75, 1.36, .74), kuru); k.rgb *= .55 + .75 * smoothstep(0, .32, vH);
        #else
            k.rgb = lerp(k.rgb, pr * half3(1.36, 1.16, .74), .72 + kuru * .26) * (1.05 + i.renk.z * .35); k.rgb *= .34 + .78 * smoothstep(0, .62, vH);
        #endif
        clip(k.a - _Cutoff); y.renk = k.rgb;
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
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
    }
}
