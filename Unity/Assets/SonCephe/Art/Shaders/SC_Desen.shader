// SON CEPHE – silah, bıçak, bomba, eldiven ve sandık deseni (web: desen.js ekle()).
// Desen dokusu bütün silahlarda ortaktır; koordinat silah uzayındadır: _Uv2 = 0 iken köşe konumu (Unity x'i = −web x), 1 iken UV2.xyz (web değeri).
// _Kip 1: köşe renkli sandık parçası, UV2.w kadar parlar.
Shader "SonCephe/Desen"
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
        _Desen("Desen (RGB renk, A ışıma)", 2D) = "gray" {}
        _DesenK("Başlangıç z, 1/boy, orta y, 2/boy", Vector) = (0,1,0,2)
        _DesenT("Süpürme, nabız, akış", Vector) = (0,0,0,0)
        _DesenM("Metal, pürüz, ışıma", Vector) = (0,0.5,0,0)
        _Efekt("Efekt 0-15", Float) = 0
        _Kasa("Sandık görünümü", Float) = 0
        _Uv2("Koordinat UV2'de", Float) = 0
        _Harita("Asıl dokunun ayrıntısı korunur", Float) = 0
        _Kip("0 desen, 1 ışıyan renk", Float) = 0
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
            float4 _DesenK, _DesenT, _DesenM; float _Efekt, _Kasa, _Uv2, _Harita, _Kip;
        CBUFFER_END
        TEXTURE2D(_Desen); SAMPLER(sampler_Desen);
        void SCKose(inout Giris i) { }
        void SCKes(Ara i, float uzak) { }
        float dsK(float2 p) { return frac(sin(dot(floor(p), float2(12.99, 78.23))) * 43758.5); }
        half3 dsD(half3 c, half a) { const half3 k = .57735; half s, o; sincos(a, s, o); return c * o + cross(k, c) * s + k * dot(k, c) * (1 - o); }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            if (_Kip > .5) { y.renk *= i.renk.rgb; y.isima += i.renk.rgb * i.uv2.w; return; }
            float3 d = _Uv2 > .5 ? i.uv2.xyz : float3(-i.os.x, i.os.yz);
            float z = _Time.y, h = _Efekt;
            float2 k = float2((d.z - _DesenK.x) * _DesenK.y, (d.y - _DesenK.z + d.x * .75) * _DesenK.w + .5);
            if (_Kasa > .5) k += float2(z * .045, .06 * sin(z * .6));
            if (h > 5.5 && h < 6.5) k += float2(sin(k.y * 11 + z * 1.7) * .006, sin(k.x * 17 - z * 1.3) * .016);   // sıvı
            half4 r = SAMPLE_TEXTURE2D(_Desen, sampler_Desen, k);
            if (h > 7.5 && h < 8.5) r.rgb = max(0, dsD(r.rgb, sin(z * .8 + k.x * 3) * .8));   // tonlar gezer
            half a = 1;
            if (_Harita > .5)
            {
                half l = SCParlak(y.renk), o = SCParlak(SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, i.uv, 5).rgb);
                a = clamp(pow(abs((l + .012) / (o + .012)), .8), .28, 1.9) * lerp(.42, 1.08, smoothstep(0, .11, o));
            }
            y.renk = lerp(y.renk, r.rgb * a, .95);
            y.puruz = clamp(lerp(y.puruz, _DesenM.y, .78), .08, 1);
            y.metal = lerp(y.metal, _DesenM.x, .85);
            float u = (d.z - _DesenK.x) * _DesenK.y, v = (d.y - _DesenK.z) * _DesenK.w;
            float ak = .55 + .45 * sin(u * 26 - z * 4.2 + sin(v * 17 + z * 1.7) * 1.4), na = .5 + .5 * sin(z * 2.1 + u * 5);
            float su = frac(u * .5 + v * .22 - z * .16), pa = smoothstep(0, .05, su) * smoothstep(.12, .05, su);
            half3 e = r.rgb * r.a * _DesenM.z * (1 - .55 * _DesenT.y * na) * lerp(1, .35 + 1.1 * ak, _DesenT.z) + (r.rgb * .75 + .12) * pa * _DesenT.x * .7;
            if (h > .5)
            {
                float g = 0; float2 q = float2(u, v);
                if (h < 1.5) g = r.a * .9 * pow(.5 + .5 * sin(z * 1.6), 2);
                else if (h < 2.5) { float b = frac(z * .32) * 1.5 - .25; g = smoothstep(.05, 0, abs(u - b)) * .55 + r.a * smoothstep(.22, 0, b - u) * step(u, b) * 1.2; }
                else if (h < 3.5) { float R = length((q - float2(.46, .02)) * float2(2, .9)); g = pow(max(0, sin(R * 22 - z * 3.4)), 10) * (.28 + r.a) * smoothstep(1.1, .1, R); }
                else if (h < 4.5) { float n = dsK(float2(u * 34 + 7, v * 9 - z * 2.2)) * .5 + .5 * sin(u * 40 + sin(v * 9 - z * 5) * 2); g = r.a * max(0, n) * 1.1; }
                else if (h < 5.5) { float2 p = q * float2(34, 15); float c = dsK(p); g = pow(max(0, sin(z * 2.4 + c * 60)), 14) * smoothstep(.45, 0, length(frac(p) - .5)) * step(.55, c) * 1.5; }
                else if (h < 6.5) g = r.a * .5 * (.5 + .5 * sin(v * 20 + z * 1.9 + sin(u * 14) * 2));
                else if (h < 7.5) { float c = dsK(float2(floor(z * 7), 3)); g = r.a * (step(.8, c) * 1.9 * frac(c * 17) - .25); }
                else if (h < 8.5) g = r.a * .4;
                else if (h < 9.5) { float c = dsK(float2(floor(u * 22), floor(v * 9) + floor(z * 2.6) * 13)); g = step(.82, c) * (.22 + r.a * .9); }
                else if (h < 10.5) { float2 p = (q - float2(.46, .02)) * float2(2.2, .9); g = pow(max(0, sin(atan2(p.y, p.x) * 4 + z * 1.1)), 6) * .3 * smoothstep(0, .25, length(p)); }
                else if (h < 11.5) { float b = frac(z * .5), c = pow(max(0, 1 - abs(frac(u * .8 - z * .5) - .5) * 6), 2); g = r.a * (c * 1.5 + .35 * step(b, .12)); }
                else if (h > 12.5)
                {
                    float3 G = TransformWorldToViewDir(V); float fr = pow(1 - saturate(abs(dot(y.n, V))), 2.6);
                    if (h < 13.5)   // buzun altından gelen mavi damarlar
                    {
                        float2 p = q * float2(30, 13) + G.xy * 1.1; float c1 = abs(sin(p.x * 1.7 + 2.1 * sin(p.y * 1.3 + p.x * .6))), c2 = abs(sin(p.y * 2.1 + 1.7 * sin(p.x * 1.1 - p.y * .7))), nb = .55 + .45 * sin(z * 1.9 + u * 7);
                        e += half3(.06, .34, 1) * (.12 + .34 * nb) * (smoothstep(.16, 0, c1) + smoothstep(.13, 0, c2)) + half3(.25, .62, 1) * fr * .45; g = .05 * nb;
                    }
                    else if (h < 14.5)   // kutup ışığı perdeleri
                    {
                        float b1 = sin(u * 8 - z * .8 + 1.4 * sin(v * 5 + z * .6)), b2 = sin(u * 13 + z * .55 + 1.7 * sin(v * 4 - z * .4));
                        e += half3(.02, .85, .66) * pow(max(0, b1), 5) * .55 + half3(.46, .12, 1) * pow(max(0, b2), 5) * .62 + half3(.22, .75, 1) * fr * .5; g = .06;
                    }
                    else   // baklavalar sahne ışığı gibi sırayla yanar
                    {
                        float2 p = float2(u * 1024 / 60, (v + .5) * 512 / 84), c = floor(float2(p.x + p.y, p.x - p.y)); float s = dsK(c + 3), t = frac(z * .45 + s);
                        g = step(.55, dsK(c + floor(z * .45 + s) * 7)) * smoothstep(0, .15, t) * smoothstep(.7, .2, t) * .75; e += half3(1, .72, .25) * fr * .22;
                    }
                }
                else g = (smoothstep(.06, 0, abs(frac(u * .7 + v * .5 - z * .21) - .5)) + smoothstep(.06, 0, abs(frac(u * .7 - v * .5 + z * .21) - .5))) * .32;
                e += (r.rgb * .85 + .1) * max(g, -.2);
            }
            if (_Kasa > .5)   // ölüm sandığı: nabız ve gezen ışıltılar
            {
                float kn = .5 + .5 * sin(z * 2.6); float2 kq = float2(u * 30, (v + d.x * 1.5) * 13); float kh = dsK(kq);
                e += r.rgb * (.10 + .26 * kn) + (r.rgb * .5 + .55) * pow(max(0, sin(z * 2.2 + kh * 60)), 18) * smoothstep(.42, 0, length(frac(kq) - .5)) * step(.66, kh) * 1.7;
            }
            y.isima += max(0, e);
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
