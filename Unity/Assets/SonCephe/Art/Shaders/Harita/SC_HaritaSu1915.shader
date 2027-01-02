// SON CEPHE – yağmur birikintisi ve dere (cnk1915.js suMat15): çamurlu duran ya da akan sığ su; göğü yansıtır. uv: akış yönü (web), uv1: x enine konum -1…1, y 1 akan.
Shader "SonCephe/HaritaSu1915"
{
    Properties { _En("", Float) = 1 }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #include "Assets/SonCephe/Art/Shaders/Harita/SCGok15.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    CBUFFER_START(UnityPerMaterial)
        float _En;
    CBUFFER_END
    #define HTEK_NORMAL true
    float h1(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
    float s1(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return (lerp(lerp(h1(i), h1(i + float2(1, 0)), f.x), lerp(h1(i + float2(0, 1)), h1(i + 1), f.x), f.y) - .5) * 3.2; }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float2 q = HWeb(i.ws).xz, yn = i.uv.xy; float ak = i.uv.w, t = _HaritaZaman; const float e = .06; float2 a = q * 1.1 - yn * t * 1.5 * ak, b = q * 2.7 - yn * t * 2.3 * ak, ex = float2(e, 0), ey = float2(0, e);
        float2 dn = float2(s1(a + ex + t * .2) - s1(a - ex + t * .2), s1(a + ey + t * .2) - s1(a - ey + t * .2)) / e * .5 * lerp(.006, .035, ak); dn += float2(s1(b + ex) - s1(b - ex), s1(b + ey) - s1(b - ey)) / e * .5 * lerp(.002, .022, ak);
        float3 wn = normalize(float3(-dn.x, 1, -dn.y)), V = HWeb(GetWorldSpaceNormalizeViewDir(i.ws)), R = reflect(-V, wn); float vn = saturate(dot(V, wn)), fr = lerp(.20 + .80 * pow(1 - vn, 2.3), .05 + .95 * pow(1 - vn, 5), ak), gy = pow(saturate(dot(normalize(R.xz + 1e-4), normalize(_Yon15.xz))), 5);
        float3 gok = lerp(_Tepe15, lerp(_Ufuk15, _Gun15, gy), pow(1 - saturate(R.y), lerp(5, 3, ak))); if (ak < .5) { float bl = s1(R.xz / (R.y + .25) * 1.6 + 4) * .22 + s1(R.xz / (R.y + .25) * 4.3 + 9) * .10 + .5; gok *= .42 + 1.5 * smoothstep(.34, .70, bl); }
        float v = abs(i.uv.z), kop = ak * smoothstep(.35, 1.3, s1(float2(.8 * q.x - .6 * q.y, .6 * q.x + .8 * q.y) * 1.3 - yn * t * 1.9) * s1(q * .47 + 3)) * smoothstep(.10, .9, v) * .8, ken = 1 - smoothstep(.80, 1, v), m = min(.82, fr * 1.1 + .05);
        y.normal = half3(0, 1, 0); y.renk = lerp(half3(.07, .105, .105), half3(.050, .125, .125), ak) * (1 - m); y.isima = gok * lerp(.72, .9, ak) * m + half3(.5, .52, .5) * kop * (_Ufuk15 + _Tepe15) * .8; y.alfa = ken * lerp(.9 * saturate(.55 + fr * 1.4), .88 * saturate(.78 + fr * 1.2), ak) + kop * ken;
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-20" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Offset -1, -1 Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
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
