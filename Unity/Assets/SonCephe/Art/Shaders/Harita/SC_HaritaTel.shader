// SON CEPHE – dikenli tel ve telgraf teli (siperciz52.js telMal()): alfa kesme yerine önceden çarpılmış saydamlık, uzakta söner. Köşe alfası 1 olan yüzler telgraf telidir: şerit kameraya döner, uzakta genişler ve saydamlaşır.
Shader "SonCephe/HaritaTel"
{
    Properties { [NoScaleOffset] _Kes("Doku", 2D) = "white" {} }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    TEXTURE2D(_Kes); SAMPLER(sampler_Kes);
    CBUFFER_START(UnityPerMaterial)
        float _Bos;
    CBUFFER_END
    #define HTEK_NORMAL false
    #define HONCARP
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek)
    {
        float3 k = _WorldSpaceCameraPos - ws; float l = length(k); ek.x = l; ek.y = 0;
        if (i.renk.a > .5) { float g = .006 + l * .00075 * min(1, 2.1 / abs(UNITY_MATRIX_P._m11)); float3 yon = cross(n, k / l); ws += yon * rsqrt(max(dot(yon, yon), 1e-10)) * i.uv.x * g; ek.y = saturate(sqrt(.006 / g)); }
    }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float l = i.ek.x; half4 c;
        if (i.ek.y > 0) c = half4(.030, .028, .026, i.ek.y * (1 - smoothstep(130, 176, l)));
        else
        {
            half4 dk = SAMPLE_TEXTURE2D(_Kes, sampler_Kes, float2(i.uv.x, 1 - i.uv.y)); half tp = clamp(dot(dk.rgb, half3(.3, .59, .11)) / .075, .55, 1.5);
            c.rgb = lerp(dk.rgb, half3(.108, .056, .030) * tp, lerp(.55, 1, smoothstep(6, 20, l))) * i.renk.rgb; c.a = min(1, dk.a * 1.8) * lerp(1, .86, smoothstep(8, 45, l)) * (1 - smoothstep(65, 122, l));
        }
        clip(c.a - .004); y.renk = c.rgb; y.alfa = c.a; y.isima = y.renk * _HaritaSek;
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-10" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend One OneMinusSrcAlpha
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
