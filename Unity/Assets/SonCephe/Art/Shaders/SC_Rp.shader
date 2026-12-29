// SON CEPHE – RP modellerinin yüzeyi (web: rpmodel.js rpMalzeme): saç, peluş, kumaş, tüy, deri, kadife, sedefli araba boyası, taş ve metal.
// Renk = köşe rengi (doğrusal) ya da doku · UV2 = metal, pürüz, ışıma, taş · UV3 = yüzey türü 0-8, doku payı, salınım, evre.
// Web'deki stüdyo ışığı ekran eğrisinin tersiyle yazılır; burada aynı renk ve parıltı URP'nin kendi ışığıyla kurulur.
Shader "SonCephe/Rp"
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
        _Kip("0 takı, 1 silah, 2 araç, 3 kanat", Float) = 0
        _Salla("Salınım (m, web ekseni), titreşim", Vector) = (0,0,0,0.004)
        _Kanat("Kanat açısı, uç açısı, menteşe x, z", Vector) = (0.35,0.25,0,0)
        _Lamba("Far, fren", Vector) = (0,0,0,0)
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
            float4 _Salla, _Kanat, _Lamba; float _Kip;
        CBUFFER_END
        void SCKose(inout Giris i)
        {
            float z = _Time.y; float s = i.uv3.z, ev = i.uv3.w;
            if (_Kip > 2.5)   // kanat menteşesinden döner, ucu kıvrılır
            {
                float yn = i.yer.x > 0 ? -1 : 1, a = _Kanat.x * s * 1.5708, c = cos(a), n = sin(a) * yn; float3 p = float3(-i.yer.x, i.yer.yz), m = float3(-i.normal.x, i.normal.yz);
                m = float3(m.x * c + m.z * n, m.y, -m.x * n + m.z * c); p -= float3(yn * _Kanat.z, 0, _Kanat.w); p = float3(p.x * c + p.z * n, p.y, -p.x * n + p.z * c);
                float ku = _Kanat.y * ev; p.y -= ku * abs(p.x) * .55; p.x *= 1 - ku * .42; p += float3(yn * _Kanat.z, 0, _Kanat.w); p.z += sin(z * 1.3 + i.yer.y * 3) * .006 * ev;
                i.yer.xyz = float3(-p.x, p.yz); i.normal = float3(-m.x, m.yz);
            }
            else if (s > .002)
            {
                float3 k = _Salla.xyz * s + float3(sin(z * 1.7 + ev * 6.2832), 0, cos(z * 1.31 + ev * 9)) * _Salla.w * s;
                i.yer.xyz += float3(-k.x, k.y + dot(_Salla.xz, _Salla.xz) * s * .8, k.z);
            }
        }
        void SCKes(Ara i, float uzak) { if (_Kip > .5 && _Kip < 1.5 && i.uv3.z > .06) clip(uzak - .36); }   // 1. şahısta dipçikteki kanat görüşü kapatmaz
        float rH(float2 p) { return frac(sin(dot(p, float2(41.3, 289.1))) * 43758.5453); }
        float rN(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(rH(i), rH(i + float2(1, 0)), f.x), lerp(rH(i + float2(0, 1)), rH(i + float2(1, 1)), f.x), f.y); }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            float z = _Time.y, uz = SCUzak(i.ws), tr = floor(i.uv3.x + .5); float3 p = float3(-i.os.x, i.os.yz); float2 u = float2(i.uv.x, 1 - i.uv.y);
            half pay = i.uv3.y, ya = 1 - smoothstep(3, 14, uz), tel = 0; half4 mal = i.uv2;
            half3 c = lerp(i.renk.rgb, SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb, pay);
            if (pay > .5 && tr > .5 && tr < 1.5) { half a = smoothstep(.35, .8, abs(i.nO.z)) * ya; float t = rN(float2(p.x * 620, p.y * 9)) * .6 + rN(float2(p.x * 1500, p.y * 14)) * .4; tel = (t - .5) * a; c *= 1 + tel * .8; }
            if (tr > 7.5 && mal.x < .6) { float3 q = floor(p * 260); float t = rH(q.xy + q.z * 7.3), n = rN(p.xz * 90 + p.y * 70); c *= 1 + ((n - .5) * .10 + step(.978, t) * .60) * ya; }   // sedef taneleri
            if (tr > .5 && ya > .01 && pay < .5)
            {
                if (tr < 1.5) { float t = rN(float2(u.x * 90, u.y * 3)) * .6 + rN(float2(u.x * 260, u.y * 5)) * .4; tel = t - .5; c *= 1 + tel * .95 * ya; }
                else if (tr < 2.5) { float2 q = u * float2(150, 95); float t = rN(q + rN(q * .21) * 5) * .55 + rN(u * float2(340, 180)) * .45; tel = t - .5; c *= 1 + tel * .55 * ya; }
                else if (tr < 3.5) { float2 q = u * 420; float t = sin(q.x) * sin(q.y); c *= 1 + t * .07 * ya; tel = t * .12; }
                else if (tr < 4.5) { float d = abs(u.x - .5) * 2, t = sin(u.y * 70 + d * 26) * .5 + rN(float2(u.y * 60 + d * 22, d * 3)) - .5; c *= 1 + t * .13 * ya * smoothstep(.03, .12, d) - .18 * (1 - smoothstep(.03, .09, d)) * ya; tel = t * .3; }
                else if (tr > 5.5 && tr < 6.5) { float3 q = floor(p * 1400); float t = rH(q.xy + q.z * 7.3), n = rN(p.xy * 260 + p.z * 190); c *= 1 + ((t - .5) * .13 + (n - .5) * .10) * ya; tel = (n - .5) * .3; }
                else if (tr < 7.5) { float t = rN(u * 210); c *= 1 + (t - .5) * .16 * ya; tel = (t - .5) * .3; }
            }
            half nv = saturate(abs(dot(y.n, V))), fr = pow(1 - nv, 3), uk = smoothstep(6, 55, uz);
            if (tr > .5 && tr < 1.5) y.n = normalize(y.n + TransformViewToWorldDir(half3(tel * .55 * ya, 0, 0)));
            y.renk = c; y.puruz = clamp(mal.y + tel * .25, .05, 1); y.metal = mal.x * lerp(.92, .30, pay); y.alfa = 1;
            half3 e = 0;
            if (mal.w > .1)   // taşın içinde kırılan ışık
            {
                half3 nV = TransformWorldToViewDir(y.n), vV = TransformWorldToViewDir(V), q = normalize(nV * 1.35 + vV.zxy * .9 + vV * .25);
                half a = abs(dot(q, half3(.53, .62, .58))), b = abs(dot(q, half3(-.71, .35, .61))), k = pow(abs(sin(a * 9 + b * 5)), 3);
                e += mal.w * lerp(1, .42, pay) * (c * (.10 + .75 * a * a + .55 * k) + lerp(c, half3(1, .86, .97), .55) * (pow(b, 14) * .9 + fr * .55)); y.renk *= 1 - .45 * mal.w * (1 - pay);
            }
            if (_Kip > 1.5 && _Kip < 2.5 && mal.z > .2 && mal.z < .4) e += p.z > .95 ? c * _Lamba.x * .9 : p.z < -1.2 ? half3(1, .05, .07) * (.10 * _Lamba.x + 1.5 * _Lamba.y) : 0;
            e += c * mal.z * (1 + .25 * sin(z * 1.6 + p.y * 20));
            if (tr > 1.5 && tr < 2.5) e += c * fr * .55;   // peluş kenarı
            e += (c * (.13 + .17 * uk) + (.005 + .008 * uk)) * (1 - .55 * mal.x) * .5 + half3(1, .89, .93) * (.06 * (1 + 2.2 * uk)) * fr;
            y.isima += e;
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
