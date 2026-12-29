// SON CEPHE – kristal, buz, kutup ışığı, cam ve boyalı ek parçalar (web: desenek50.js ekMalzeme, vitrin50.js FS).
// UV2 = kenar uzaklığı.xyz, ışıma (−1: kendine bakan ışık tozu) · UV3 = salınım, evre, tohum, boy (kati'de w: altın payı). Değerler web eksenindedir.
Shader "SonCephe/Buz"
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
        _Tur("0 buz, 1 kutup, 2 cam, 3 boya", Float) = 0
        _Vitrin("Vuruş sahnesi görünümü", Float) = 0
        _Olcek("Çatlak ölçeği (silah 1, sandık 0.12)", Float) = 1
        _Acik("Işık tozları (0 kapalı)", Float) = 1
        _Alfa("Parçanın görünürlüğü", Range(0,1)) = 1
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
            float _Tur, _Vitrin, _Olcek, _Acik, _Alfa;
        CBUFFER_END
        float3 SCWebYer(float3 o) { return float3(-o.x, o.yz); }
        void SCKose(inout Giris i)
        {
            if (_Vitrin > .5) return;
            float z = _Time.y; float4 ek = i.uv3;
            if (i.uv2.w < -.5)
            {
                #ifdef GECIS_ILERI
                float f = frac(ek.z + z * (ek.w > .02 ? .20 : .34)), b = _Olcek > .5 ? 1 : 2.449;
                i.yer.xyz += float3(-sin(ek.z * 40 + z) * .5, ek.w > .02 ? -1.4 * f : .9 - 1.8 * f, cos(ek.z * 31 + z * .8) * .5) * .035 * b;
                float s = length(TransformObjectToWorldDir(float3(1, 0, 0), false)) * ek.w * _Acik * (ek.w > .02 ? .6 + f : 1);
                i.yer.xyz += TransformWorldToObjectDir((UNITY_MATRIX_V[0].xyz * ek.x + UNITY_MATRIX_V[1].xyz * ek.y) * s, false);
                i.uv3.z = f;
                #else
                i.yer.xyz = 0;   // ışık tozu gölge ve derinlik yazmaz
                #endif
            }
            else i.yer.xyz += float3(-sin(z * 3.1 + ek.y), .4 * cos(z * 2.3 + ek.y), cos(z * 2.6 + ek.y * 1.7)) * ek.x;
        }
        void SCKes(Ara i, float uzak) { if (_Tur > 2.5 && _Vitrin < .5 && _Olcek > .5) clip(uzak - .33); clip(_Alfa - .012); }
        void SCYuzey(Ara i, half3 V, inout Yuzey y)
        {
            float z = _Time.y; half3 c = i.renk.rgb; float isi = i.uv2.w; float3 os = SCWebYer(i.os);
            float e0 = min(i.uv2.x, min(i.uv2.y, i.uv2.z)), w0 = max(fwidth(e0), 1e-4);
            half ag = abs(dot(y.n, V));
            if (_Vitrin > .5)   // vuruş sahnesi: kendi ışığı vardır
            {
                half3 L = normalize(half3(-.45, .8, .35)); half d = .5 + .5 * dot(y.n, L), fr = pow(1 - saturate(ag), 2.2);
                half sp = pow(max(0, dot(y.n, normalize(L + V))), _Tur > 1.5 ? 34 : 70); half al = _Alfa; half3 r;
                if (_Tur < 1.5)
                {
                    half k = (1 - smoothstep(w0 * .6, w0 * 2.2, e0)) * smoothstep(.40, .05, w0); half3 Vw = half3(-V.x, V.yz); float3 q = os * 7 + Vw.zxy * .6;
                    half ca = smoothstep(.09, 0, abs(sin(q.x * 1.3 + q.y * 1.9 + 2.2 * sin(q.z * 1.7 - q.y)))) + smoothstep(.07, 0, abs(sin(q.z * 2.1 - q.y * 1.2 + 1.9 * sin(q.x * 1.6 + q.y * .8))));
                    half ku = _Tur > .5 ? .55 : 1; if (_Tur > .5) c = lerp(c, lerp(half3(.05, .95, .80), half3(.55, .20, 1), .5 + .5 * sin(z * 2.2 + os.y * 2.4 + os.x)), .45);
                    r = c * (.34 + .66 * d) + c * isi * .42 + half3(.55, .84, 1) * fr * .60 * ku + half3(.85, .97, 1) * (k * .60 + ca * .16) * ku + sp * .9;
                    al *= clamp(.66 + fr * .3 + k * .3 + ca * .1, 0, .96);
                }
                else r = c * (.34 + .82 * d) + c * isi * .5 + half3(1, .93, .8) * sp * .45 + c * fr * .25;
                y.duz = r; y.duzPay = 1; y.alfa = al; return;
            }
            if (isi < -.5)   // kendine bakan ışık tozu
            {
                float4 ek = i.uv3; float r2 = dot(ek.xy, ek.xy); clip(1 - r2); float g0 = 1 - r2;
                float ya = ek.w > .02 ? g0 * g0 * .13 : pow(g0, 3) * (.35 + .65 * pow(abs(sin(z * 3 + ek.z * 21)), 4));
                y.duz = c * (ek.w > .02 ? 1 : 1.5); y.duzPay = 1; y.alfa = ya * sin(ek.z * 3.14159); clip(y.alfa - .008); return;
            }
            if (_Tur > 2.5) { y.renk = c; y.metal = i.uv3.w * .85; y.puruz = lerp(.36, .20, i.uv3.w); y.isima += c * isi * (.8 + .2 * sin(z * 2.4)); y.alfa = 1; return; }
            half3 G = TransformWorldToViewDir(V);
            half fr = pow(1 - saturate(ag), 2.4), ke = (1 - smoothstep(w0 * .5, w0 * 1.9, e0)) * smoothstep(.60, .10, w0);
            float3 q = os * _Olcek + G.zxy * .004;
            half c1 = abs(sin(dot(q, float3(210, 330, 120)) + 2.2 * sin(dot(q, float3(150, -190, 260))))), c2 = abs(sin(dot(q, float3(-260, 140, 230)) + 1.8 * sin(dot(q, float3(120, 270, -90)))));
            half ca = smoothstep(.10, 0, c1) + .7 * smoothstep(.08, 0, c2), na = .72 + .28 * sin(z * 2.1 + os.z * _Olcek * 9);
            half3 ic = c * c; if (_Tur > .5 && _Tur < 1.5) ic = lerp(ic, lerp(half3(.05, .95, .80), half3(.55, .18, 1), .5 + .5 * sin(z * .9 + os.z * _Olcek * 13 + os.y * _Olcek * 20)), .55);
            y.renk = c; y.metal = 0; y.puruz = .10;
            y.isima += ic * isi * na * .85 + lerp(half3(.30, .66, 1), c, .25) * fr * .42 + half3(.70, .92, 1) * (ke * .42 + ca * .10);
            y.alfa = clamp((_Tur > 1.5 ? .26 : .70) + isi * .16 + fr * .26 + ke * .30 + ca * .10, 0, .97);
            if (_Olcek > .5) y.alfa *= smoothstep(.24, .42, SCUzak(i.ws));   // göze çok yakın kristal silinir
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
