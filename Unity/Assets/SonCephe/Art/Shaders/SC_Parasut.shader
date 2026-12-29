// SON CEPHE – paraşüt kanadı (parasut.js): açılma, dalgalanma, fren ve kapanma köşede; desen kanadın bütününe bir kez serilir.
Shader "SonCephe/Parasut"
{
    Properties
    {
        _BaseMap("Dikiş dokusu", 2D) = "white" {}
        [NoScaleOffset] _Desen("Kanat deseni", 2D) = "white" {}
        _Kenar("Kenar rengi", Vector) = (0,0,0,0)
        _IpRenk("İp rengi", Vector) = (0.017,0.019,0.023,0.5)
        _Ruf("Pürüz", Float) = 0.82
        [HideInInspector] _PT("Saat", Float) = 0
        [HideInInspector] _PAc("Açılma", Float) = 1
        [HideInInspector] _PSol("Sol fren", Float) = 0
        [HideInInspector] _PSag("Sağ fren", Float) = 0
        [HideInInspector] _PKap("Kapanma", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "UniversalMaterialType"="Lit" }
        Cull Off
        HLSLINCLUDE
        #include "Assets/SonCephe/Art/Shaders/SC_ParasutOrtak.hlsl"
        struct Giris { float4 yer : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float4 kn : TEXCOORD1; float4 dk : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 Yer(Giris i) { return TransformObjectToWorld(Ters(Bicim(Ters(i.yer.xyz), i.kn.xyz))); }
        ENDHLSL
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_Desen); SAMPLER(sampler_Desen);
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 ws : TEXCOORD1; half4 n : TEXCOORD2; float2 ds : TEXCOORD3; half dk : TEXCOORD4; half3 sh : TEXCOORD5; half3 isik : TEXCOORD6; };
            Ara vert(Giris i)
            {
                Ara o; UNITY_SETUP_INSTANCE_ID(i); o.ws = Yer(i); o.cs = TransformWorldToHClip(o.ws); o.uv = i.uv; o.n = half4(TransformObjectToWorldNormal(i.normal), ComputeFogFactor(o.cs.z));
                o.ds = float2(i.kn.z * .5 + .5, 1.0 - i.kn.y); o.dk = i.dk.y; o.sh = SampleSHVertex(o.n.xyz); o.isik = VertexLighting(o.ws, o.n.xyz); return o;
            }
            half4 frag(Ara i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 d = SAMPLE_TEXTURE2D(_Desen, sampler_Desen, float2(i.ds.x, 1.0 - i.ds.y)).rgb, c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * d * i.dk;
                if (_Kenar.w > .5)
                {   // kelebek deseni: rose gold kenar ve küçük kristaller
                    float k = max(smoothstep(.985, .992, abs(i.ds.x * 2.0 - 1.0)), max(smoothstep(.990, .996, i.ds.y), 1.0 - smoothstep(.014, .024, i.ds.y))); c = lerp(d * lerp(1.0, i.dk, .45), _Kenar.rgb, k);
                    float2 h = floor(i.ds * float2(260.0, 90.0)); float r = frac(sin(dot(h, float2(12.9898, 78.233))) * 43758.5453); c += step(.9955, r) * (.35 + .65 * pow(max(1e-4, sin(_PT * 2.6 + r * 900.0)), 6.0)) * half3(.75, .62, .80);
                }
                half3 n = normalize(i.n.xyz) * IS_FRONT_VFACE(yuz, 1.0, -1.0);
                SurfaceData s = (SurfaceData)0; s.albedo = c; s.alpha = 1; s.smoothness = 1 - _Ruf; s.occlusion = 1; s.normalTS = half3(0, 0, 1); s.emission = c * .34;
                InputData g = (InputData)0; g.positionWS = i.ws; g.positionCS = i.cs; g.normalWS = n; g.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws); g.shadowCoord = TransformWorldToShadowCoord(i.ws); g.fogCoord = i.n.w; g.vertexLighting = i.isik;
                g.bakedGI = SampleSHPixel(i.sh, n); g.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs); g.shadowMask = half4(1, 1, 1, 1);
                half4 o = UniversalFragmentPBR(g, s); return half4(MixFog(o.rgb, i.n.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            float4 vert(Giris i) : SV_POSITION
            {
                float3 w = Yer(i);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 l = normalize(_LightPosition - w);
                #else
                    float3 l = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(i.normal), l)));
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(Giris i) : SV_POSITION { return TransformWorldToHClip(Yer(i)); }
            half frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
