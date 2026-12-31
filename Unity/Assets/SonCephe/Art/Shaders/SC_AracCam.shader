// SON CEPHE – araç camları (web: arabacam.js ve arac.js CAM_YANSIMA).
// _Duz 0: ön ve arka cam; UV2.x = 0 ön, 1 arka (ısıtıcı telleri), 2 rüzgârlık. _Icten: oyuncu aracın içindeyken 0, dışarıdan 1. _Duz 1: gövdenin kendi camı.
Shader "SonCephe/AracCam"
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
        _Duz("Gövde camı", Float) = 0
        _Dis("Dışarıdan bakılıyor", Float) = 1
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
            float _Duz, _Dis;
        CBUFFER_END
        void SCKose(inout Giris i) { }
        void SCKes(Ara i, float uzak) { }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            half k = abs(dot(V, y.n)); half3 r = reflect(-V, y.n); half fr = .04 + .96 * pow(1 - k, 4);
            half3 g = r.y > 0 ? lerp(half3(.86, .92, .96), half3(.20, .38, .60), pow(abs(r.y), .55)) : lerp(half3(.80, .84, .86), half3(.16, .13, .10), smoothstep(0, -.10, r.y));
            y.duzPay = 1;
            if (_Duz > .5) { half s = saturate(fr + .09) * lerp(.10, 1, _Dis), t0 = y.alfa * lerp(.30, 1, _Dis), a = t0 + s * (1 - t0); y.duz = (y.renk * t0 + g * s) / max(a, .02); y.alfa = a; return; }
            float2 u = float2(i.uv.x, 1 - i.uv.y), e = min(u, 1 - u); float t = i.uv2.x, dy = max(fwidth(u.y), .0006); half3 c = half3(.05, .075, .08); half a = lerp(.02, .20, _Dis);   // içeriden bakınca neredeyse saydam
            if (t < .5) { half b = smoothstep(.86, 1, u.y); c = lerp(c, half3(.03, .10, .14), b); a = lerp(a, max(a, lerp(.16, .42, _Dis)), b); }   // güneş bandı
            half q = clamp((fr + .09 * _Dis) * lerp(.08, 1, _Dis), 0, .85), A = a + q * (1 - a); c = (c * a + g * q) / max(A, .02); a = A;
            if (t > .5 && t < 1.5) { float s = u.y * 13; half h = 1 - smoothstep(.4, 1.3, abs(frac(s) - .5) / max(fwidth(s), .012)); h *= smoothstep(.05, .06, e.x) * step(.10, u.y) * step(u.y, .90); a = lerp(a, max(a, .42), h * lerp(.55, .25, _Dis)); c = lerp(c, half3(.10, .06, .04), h * .6); }   // ısıtıcı telleri
            if (t < 1.5)   // siyah emaye çerçeve ve noktaları
            {
                float w = min(e.x * 1.9, e.y), m = (w - .026) / .040; half s = 1 - smoothstep(.026 - dy, .026 + dy, w); float2 n = float2(u.x * 190, u.y * 74);
                half nk = m > 0 && m < 1 ? 1 - smoothstep(0, .22, length(frac(n) - .5) - .46 * (1 - m)) : 0; nk *= 1 - smoothstep(.25, .6, max(fwidth(n.x), fwidth(n.y))); s = max(s, nk); c = lerp(c, .010, s); a = lerp(a, .97, s);
            }
            y.duz = c; y.alfa = a;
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
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
