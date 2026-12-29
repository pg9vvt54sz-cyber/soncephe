// SON CEPHE – Karayel Adası'nın arazisi (buyuk.js araziMat, ada yolu): karışım haritası (_Mac: r orman, g toprak, b ton, a tarla) ile çimen, toprak, orman ve kaya. Her katman iki ölçekte okunur (tekrar görünmez), payı sıfır olan katman okunmaz. _UZAK: yakın çimen ayrıntısı yoktur.
Shader "SonCephe/HaritaAraziAda"
{
    Properties
    {
        [NoScaleOffset] _Cim("Çimen", 2D) = "gray" {} [NoScaleOffset] _Top("Toprak", 2D) = "gray" {} [NoScaleOffset] _Orm("Orman", 2D) = "gray" {} [NoScaleOffset] _Kay("Kaya", 2D) = "gray" {} [NoScaleOffset] _Mac("Karışım", 2D) = "black" {} [NoScaleOffset] _Hav("Kuşbakışı", 2D) = "gray" {}
        _En("Harita boyu", Float) = 4000
    }
    HLSLINCLUDE
    #pragma target 3.5
    #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
    #define _OrnekRenk float4(1, 1, 1, 1)
    TEXTURE2D(_Cim); SAMPLER(sampler_Cim); TEXTURE2D(_Top); TEXTURE2D(_Orm); TEXTURE2D(_Kay); TEXTURE2D(_Mac); SAMPLER(sampler_Mac); TEXTURE2D(_Hav); float _HaritaHava;
    CBUFFER_START(UnityPerMaterial)
        float _En;
    CBUFFER_END
    #define HTEK_NORMAL true
    #define G3(t, k, tx, ty) SAMPLE_TEXTURE2D_GRAD(t, sampler_Cim, (k) * float2(1, -1), tx, ty).rgb
    #define ORT(c) dot(c, half3(.333, .333, .333))
    half3 Iki(TEXTURE2D_PARAM(t, s), float2 u, float2 x, float2 y) { half3 a = SAMPLE_TEXTURE2D_GRAD(t, s, float2(u.x, -u.y), x * .66, y * .66).rgb, b = SAMPLE_TEXTURE2D_GRAD(t, s, float2(u.y * .137 + .3, -(u.x * .137 + .3)), x.yx * .137, y.yx * .137).rgb; half l = ORT(b); return a * (b / max(.06, l) * .33 + l * .9 + .35); }
    void HKose(Giris i, inout float3 ws, inout float3 n, inout float4 ek) { ek.xyz = n; }
    void HYuzey(Ara i, inout Yuzey y)
    {
        float3 w = HWeb(i.ws); float2 mu = w.xz / _En + .5, u = w.xz * .27, ux = ddx(u), uy = ddy(u); half4 M = SAMPLE_TEXTURE2D(_Mac, sampler_Mac, float2(mu.x, 1 - mu.y)); half eg = 1 - normalize(i.ek.xyz).y;
        half3 cg = Iki(TEXTURE2D_ARGS(_Cim, sampler_Cim), u, ux, uy); half cl = ORT(cg); cg = lerp(cl * half3(1.02, 1.05, .74), cg * half3(1.12, 1.12, 1.1), .62); half ton = M.b * 2 - 1; cg *= lerp(half3(1, 1, 1), ton > 0 ? half3(1.18, 1.08, .86) : half3(.84, .94, .84), abs(ton) * .5); cg = lerp(dot(cg, half3(.35, .5, .15)).xxx, cg, .80) * half3(1.14, 1.12, .92);
        #ifndef _UZAK
            float yk = 1 - smoothstep(6, 26, distance(_WorldSpaceCameraPos, i.ws)); UNITY_BRANCH if (yk > .01) { float2 v = u * 3.1 + .37; half n1 = ORT(G3(_Cim, v, ux * 3.1, uy * 3.1)), n2 = ORT(G3(_Cim, v, ux * 49.6, uy * 49.6)); cg *= 1 + clamp((n1 - n2) * 4.5, -.45, .6) * yk; }
        #endif
        half hb = ORT(cg) * .5; half3 c = cg; half tp = smoothstep(.6, .98, M.g + (.18 - hb) * .9) * (.16 + .84 * smoothstep(.5, .78, M.b)); bool kiyi = w.y < 2.2;
        UNITY_BRANCH if (M.r > .08) c = lerp(cg, Iki(TEXTURE2D_ARGS(_Orm, sampler_Cim), u, ux, uy) * half3(.82, .92, .62), smoothstep(.45, .95, M.r + hb - .12) * .34);
        half3 ct = 0; UNITY_BRANCH if (tp > .003 || kiyi) { ct = Iki(TEXTURE2D_ARGS(_Top, sampler_Cim), u * 1.1, ux * 1.1, uy * 1.1) * half3(1.05, 1.03, .98); c = lerp(c, ct, tp); }
        if (M.a > .12) { half tt = M.a * 255; half3 f = tt < 130 ? half3(.55, .47, .27) : tt < 190 ? half3(.26, .4, .12) : half3(.36, .25, .15); half s = .5 + .5 * sin(w.x * 3.6 + w.z * .5); c = lerp(c, f * (.55 + .5 * s) * (.6 + cl * 1.6), smoothstep(.12, .3, M.a) * .9); }
        if (kiyi) c = lerp(c, ct * half3(1.35, 1.25, 1.02), smoothstep(2.2, 1, w.y)); if (w.y < .35) c *= .62;
        half ky = smoothstep(.13, .3, eg + (hb - .16) * .25); UNITY_BRANCH if (ky > 0) { float2 k = w.xz * .09 + w.y * .05, kx = ddx(w.xz) * .09, kz = ddy(w.xz) * .09; half3 ck = Iki(TEXTURE2D_ARGS(_Kay, sampler_Cim), k, kx, kz); ck = lerp(ORT(ck).xxx, ck, .35) * 1.25; c = lerp(c, ck, ky); }
        UNITY_BRANCH if (_HaritaHava > .004) { half3 h = SAMPLE_TEXTURE2D(_Hav, sampler_Mac, float2(mu.x, 1 - mu.y)).rgb; half g1 = ORT(G3(_Cim, w.xz * .021, ddx(w.xz) * .021, ddy(w.xz) * .021)), g2 = ORT(G3(_Orm, w.xz * .0063 + .37, ddx(w.xz) * .0063, ddy(w.xz) * .0063)); h *= .62 + g1 * 1.1 + g2 * .7; h = lerp(h, h * (.45 + g2 * 2.1) * half3(.8, 1, .72), smoothstep(.35, .9, M.r) * .75); h *= 1 - clamp(eg * 1.5, 0, .35); c = lerp(c, h, _HaritaHava); }
        y.renk = max(0, c);
    }
    void HKes(float4 uv, half4 renk, float3 ws) { }
    ENDHLSL
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+40" }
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
            #pragma shader_feature_local_fragment _UZAK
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
