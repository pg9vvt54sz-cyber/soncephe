// SON CEPHE – araç içi: deri, delikli deri, ahşap, karbon, kumaş, halı ve gösterge ekranı desenleri (web: kokpit.js kokMalz, kokpit51.js malz).
// _Kip 0: köşe rengi · UV2 = pürüz, metal, yüzey türü, kapanma · _BumpMap deri kabartması · _BaseMap gösterge ve yazı dokusu. _Kip 1: uçak ve helikopter, UV2 = pürüz, -, -, ışıma.
Shader "SonCephe/Kokpit"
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
        _Smoothness("Pürüzsüzlük", Range(0,1)) = 0.5
        [HDR] _EmissionColor("Işıma", Color) = (0,0,0,1)
        _Kip("0 kara aracı, 1 hava aracı", Float) = 0
        _Surface("", Float) = 0
        _Blend("", Float) = 0
        _AlphaClip("", Float) = 0
        _Cull("Yüz eleme", Float) = 2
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
            float _Kip;
        CBUFFER_END
        void SCKose(inout Giris i) { }
        void SCKes(Ara i, float uzak) { }
        half3 KDeri(float2 q) { half4 t = SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, q); return half3(t.rg, t.b); }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            if (_Kip > .5) { y.renk *= i.renk.rgb; y.puruz = clamp(i.uv2.x, .08, 1); y.metal = 0; y.isima += y.renk * i.uv2.w; return; }
            half3 c = i.renk.rgb, isi = 0; int p = (int)(i.uv2.z + .5); half pur = i.uv2.x, met = i.uv2.y, ao = i.uv2.w; float3 o = float3(-i.os.x, i.os.yz), eg = 0, an = abs(i.nO);
            bool yx = an.x > an.y && an.x > an.z, yy = !yx && an.y > an.z; float2 q = yx ? o.zy : yy ? o.xz : o.xy; float fw = fwidth(q.x);
            if (p == 1 || p == 5)
            {
                half3 d = KDeri(q * 17); float2 n = d.xy * 2 - 1; float3 e1 = yx ? float3(0, 0, 1) : float3(-1, 0, 0), e2 = yy ? float3(0, 0, 1) : float3(0, 1, 0);
                eg = (e1 * n.x + e2 * n.y) * .42; c *= .86 + .18 * d.z; pur += (1 - d.z) * .12;
                if (p == 5) { float2 g = frac(q * 118) - .5; c *= 1 - .8 * (1 - smoothstep(.17, .26, length(g))) * saturate(1.6 - fw * 160); }
            }
            else if (p == 2) { float w = sin(q.y * 210 + sin(q.x * 9) * 5 + sin(q.x * 41 + q.y * 30) * 1.3), g = sin(q.y * 1400 + q.x * 60) * .5 + .5; c *= .62 + .42 * (w * .5 + .5) + .10 * g; }
            else if (p == 3) { float2 g = q * 170; float a = frac((floor(g.x) + floor(g.y)) * .5) * 2, f = saturate(1.7 - fwidth(g.x) * 1.4); c *= lerp(1, lerp(.45, 1.7, a) * (.8 + .4 * abs(sin((a > .5 ? g.x : g.y) * 9.42))), f); }
            else if (p == 6) { float2 g = frac(q * 340); float f = saturate(1.5 - fw * 340); c *= 1 - .30 * f * (step(.5, g.x) == step(.5, g.y) ? 1 : 0); c *= .92 + .16 * KDeri(q * 5).z; }
            else if (p == 8) c *= .90 + .14 * sin(q.x * 2600) * saturate(1.4 - fw * 900);
            else if (p == 9)   // geri görüş ekranı: çizilmiş yol, tepe ve gökyüzü
            {
                float2 a = i.uv; float v = a.y, x = a.x, h = .50, w = .05 + max(h - v, 0) * .95, d = abs(x - .47);
                half3 g = lerp(half3(.50, .55, .60), half3(.20, .31, .47), smoothstep(h, 1, v)); float t = h + .055 + .035 * sin(x * 7 + 1) + .022 * sin(x * 19) + .012 * sin(x * 47);
                g = lerp(half3(.070, .092, .060), g, smoothstep(t - .012, t + .012, v));
                if (v < h) { g = lerp(half3(.150, .160, .095), half3(.085, .098, .050), (h - v) * 2); g = lerp(half3(.118, .120, .124), g, smoothstep(w - .012, w + .012, d)); g = lerp(.42, g, smoothstep(.010, .022, abs(d - w * .93) / (.4 + w))); }
                g *= .80 + .20 * smoothstep(0, .10, min(min(x, 1 - x), min(v, 1 - v))); isi = g * .85; c = .01; met = 0;
            }
            else if (p == 4 || p == 7) { half3 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb; if (p == 7) { c = t * .12; isi = t * .95; } else c *= t; }
            y.n = normalize(y.n + TransformObjectToWorldDir(eg, false) * saturate(1.5 - SCUzak(i.ws) * .55));
            y.renk = c * lerp(ao, 1, .45); y.puruz = clamp(pur, .05, 1); y.metal = met; y.kapanma = lerp(ao * ao, 1, .18); y.alfa = 1;
            y.isima += isi + (c * .16 + .0035) * ao * (1 - met);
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
