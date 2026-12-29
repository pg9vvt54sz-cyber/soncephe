// SON CEPHE – web'den gelen, köşe rengi ya da kopya rengi taşıyan ağlar için URP PBR gölgelendiricisi.
// Özellik adları URP/Lit ile aynıdır; farkı: renk = _BaseMap × _BaseColor × köşe rengi × _OrnekRenk (OrnekCizici'nin kopya başına rengi).
// _MetallicGlossMap: R metal, G kapanma, A pürüzsüzlük (aktarıcının tek "mos" dokusu).
Shader "SonCephe/WebLit"
{
    Properties
    {
        _BaseMap("Renk", 2D) = "white" {}
        _BaseColor("Renk çarpanı", Color) = (1,1,1,1)
        _OrnekRenk("Kopya rengi", Vector) = (1,1,1,1)
        _Cutoff("Alfa eşiği", Range(0,1)) = 0.5
        _BumpMap("Normal", 2D) = "bump" {}
        _BumpScale("Normal gücü", Float) = 1
        _MetallicGlossMap("Metal/Kapanma/Pürüzsüzlük", 2D) = "white" {}
        _OcclusionMap("Kapanma (G)", 2D) = "white" {}
        _OcclusionStrength("Kapanma gücü", Range(0,1)) = 1
        _Metallic("Metal", Range(0,1)) = 0
        _Smoothness("Pürüzsüzlük", Range(0,1)) = 0.3
        [HDR] _EmissionColor("Işıma", Color) = (0,0,0,1)
        _EmissionMap("Işıma dokusu", 2D) = "white" {}
        _Isiksiz("Işıksız", Float) = 0
        _Surface("", Float) = 0
        _Blend("", Float) = 0
        _AlphaClip("", Float) = 0
        _Cull("Yüz eleme", Float) = 2
        _SrcBlend("", Float) = 1
        _DstBlend("", Float) = 0
        _SrcBlendAlpha("", Float) = 1
        _DstBlendAlpha("", Float) = 0
        _ZWrite("", Float) = 1
        [Toggle] _TekNormal("Arka yüz normali çevrilmez", Float) = 0
        _KayF("Derinlik kayması (eğim)", Float) = 0
        _KayU("Derinlik kayması (birim)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "UniversalMaterialType"="Lit" }
        LOD 300

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            #ifndef INSTANCING_ON
            float4 _OrnekRenk;
            #endif
            half4 _EmissionColor;
            half _Cutoff, _BumpScale, _OcclusionStrength, _Metallic, _Smoothness, _Isiksiz, _Surface, _Blend, _AlphaClip, _Cull, _SrcBlend, _DstBlend, _SrcBlendAlpha, _DstBlendAlpha, _ZWrite, _KayF, _KayU, _TekNormal;
        CBUFFER_END
        #ifdef INSTANCING_ON
        UNITY_INSTANCING_BUFFER_START(Ornek)
            UNITY_DEFINE_INSTANCED_PROP(float4, _OrnekRenk)
        UNITY_INSTANCING_BUFFER_END(Ornek)
        #define ORNEK_RENK UNITY_ACCESS_INSTANCED_PROP(Ornek, _OrnekRenk)
        #else
        #define ORNEK_RENK _OrnekRenk
        #endif
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_MetallicGlossMap); SAMPLER(sampler_MetallicGlossMap);
        TEXTURE2D(_EmissionMap); SAMPLER(sampler_EmissionMap);

        struct Giris { float4 yer : POSITION; float3 normal : NORMAL; float4 egim : TANGENT; float2 uv : TEXCOORD0; half4 renk : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
        half4 Taban(float2 uv, half4 renk) { return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor * renk; }
        void Kes(half a)
        {
            #ifdef _ALPHATEST_ON
            clip(a - _Cutoff);
            #endif
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
            ZWrite [_ZWrite]
            Offset [_KayF], [_KayU]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
            #pragma shader_feature_local_fragment _OCCLUSIONMAP
            #pragma shader_feature_local_fragment _EMISSION
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma shader_feature_local_fragment _SURFACE_TYPE_TRANSPARENT
            #pragma shader_feature_local_fragment _ISIKSIZ
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            struct Ara
            {
                float4 cs : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 ws : TEXCOORD1;
                half4 nW : TEXCOORD2;    // w: sis
                half4 tW : TEXCOORD3;
                half3 sh : TEXCOORD4;
                half3 isik : TEXCOORD5;  // köşede hesaplanan ek ışıklar
                half4 renk : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Ara vert(Giris i)
            {
                Ara o = (Ara)0;
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_TRANSFER_INSTANCE_ID(i, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                VertexPositionInputs p = GetVertexPositionInputs(i.yer.xyz);
                VertexNormalInputs n = GetVertexNormalInputs(i.normal, i.egim);
                o.cs = p.positionCS;
                o.ws = p.positionWS;
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.nW = half4(n.normalWS, ComputeFogFactor(p.positionCS.z));
                o.tW = half4(n.tangentWS, i.egim.w * GetOddNegativeScale());
                o.sh = SampleSHVertex(n.normalWS);
                o.isik = VertexLighting(p.positionWS, n.normalWS);
                o.renk = i.renk * half4(ORNEK_RENK.rgb, 1);
                return o;
            }

            half4 frag(Ara i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 c = Taban(i.uv, i.renk);
                Kes(c.a);
                #ifdef _ISIKSIZ
                    half4 d = half4(MixFog(c.rgb, i.nW.w), c.a);
                #else
                    half3 n = normalize(i.nW.xyz) * (_TekNormal > .5 ? 1.0 : IS_FRONT_VFACE(yuz, 1.0, -1.0));
                    #ifdef _NORMALMAP
                        half3 nt = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _BumpScale);
                        half3 b = i.tW.w * cross(n, i.tW.xyz);
                        n = normalize(mul(nt, half3x3(i.tW.xyz, b, n)));
                    #endif
                    SurfaceData s = (SurfaceData)0;
                    s.albedo = c.rgb;
                    s.alpha = c.a;
                    s.metallic = _Metallic;
                    s.smoothness = _Smoothness;
                    s.occlusion = 1;
                    s.normalTS = half3(0, 0, 1);
                    #if defined(_METALLICSPECGLOSSMAP) || defined(_OCCLUSIONMAP)
                        half4 mos = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, i.uv);
                        #ifdef _METALLICSPECGLOSSMAP
                            s.metallic = mos.r; s.smoothness = mos.a * _Smoothness;
                        #endif
                        #ifdef _OCCLUSIONMAP
                            s.occlusion = LerpWhiteTo(mos.g, _OcclusionStrength);
                        #endif
                    #endif
                    #ifdef _EMISSION
                        s.emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                    #endif
                    InputData g = (InputData)0;
                    g.positionWS = i.ws;
                    g.positionCS = i.cs;
                    g.normalWS = n;
                    g.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                    g.shadowCoord = TransformWorldToShadowCoord(i.ws);
                    g.fogCoord = i.nW.w;
                    g.vertexLighting = i.isik;
                    g.bakedGI = SampleSHPixel(i.sh, n);
                    g.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                    g.shadowMask = half4(1, 1, 1, 1);
                    half4 d = UniversalFragmentPBR(g, s);
                    d.rgb = MixFog(d.rgb, i.nW.w);
                #endif
                #ifndef _SURFACE_TYPE_TRANSPARENT
                    d.a = 1;
                #endif
                return d;
            }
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
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma multi_compile_instancing
            float3 _LightDirection, _LightPosition;
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };
            Ara vert(Giris i)
            {
                Ara o;
                UNITY_SETUP_INSTANCE_ID(i);
                float3 w = TransformObjectToWorld(i.yer.xyz), n = TransformObjectToWorldNormal(i.normal);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 l = normalize(_LightPosition - w);
                #else
                    float3 l = _LightDirection;
                #endif
                o.cs = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, n, l)));
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                o.renk = i.renk;
                return o;
            }
            half4 frag(Ara i) : SV_Target { Kes(Taban(i.uv, i.renk).a); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R Cull [_Cull] Offset [_KayF], [_KayU]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile_instancing
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };
            Ara vert(Giris i) { Ara o; UNITY_SETUP_INSTANCE_ID(i); o.cs = TransformObjectToHClip(i.yer.xyz); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.renk = i.renk; return o; }
            half frag(Ara i) : SV_Target { Kes(Taban(i.uv, i.renk).a); return i.cs.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On Cull [_Cull] Offset [_KayF], [_KayU]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile_instancing
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half3 n : TEXCOORD1; half4 renk : COLOR; };
            Ara vert(Giris i) { Ara o; UNITY_SETUP_INSTANCE_ID(i); o.cs = TransformObjectToHClip(i.yer.xyz); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.n = TransformObjectToWorldNormal(i.normal); o.renk = i.renk; return o; }
            half4 frag(Ara i) : SV_Target { Kes(Taban(i.uv, i.renk).a); return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
