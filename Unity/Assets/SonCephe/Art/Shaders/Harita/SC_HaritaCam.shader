// SON CEPHE – pencere camı (cam89.js). _KIRIK: çerçevede kalan sivri parçalar ve dökülen kırıklar, düz renk.
Shader "SonCephe/HaritaCam"
{
    Properties { [MainTexture] _BaseMap("Doku", 2D) = "white" {} [MainColor] _BaseColor("Renk", Color) = (1,1,1,1) _OrnekRenk("", Vector) = (1,1,1,1) [Toggle(_KIRIK)] _Kirik("Kırık parça", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+3" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _KIRIK
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHarita.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor;
                #ifndef INSTANCING_ON
                float4 _OrnekRenk;
                #endif
            CBUFFER_END
            struct A { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 g : TEXCOORD1; half4 n : TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(Giris i) { A o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); float3 w = TransformObjectToWorld(i.yer.xyz); o.cs = TransformWorldToHClip(w); o.uv = i.uv; o.g = w - GetCameraPositionWS(); o.n = half4(TransformObjectToWorldNormal(i.normal), ComputeFogFactor(o.cs.z)); return o; }
            half4 frag(A i) : SV_Target
            {
                half4 c = _BaseColor;
                #ifndef _KIRIK
                    c *= SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); float3 b = normalize(i.g), n = normalize(i.n.xyz); float fr = pow(1 - abs(dot(b, n)), 2.2), y = reflect(b, n).y; half cit = smoothstep(.75, .95, c.a);
                    half3 gk = lerp(half3(.16, .19, .15), lerp(half3(.46, .55, .62), half3(.20, .34, .52), saturate(y * 1.5)), smoothstep(-.06, .08, y));
                    c.rgb = lerp(lerp(c.rgb * .5, gk, .72), c.rgb * .62, cit); c.a = lerp(clamp(c.a * .7 + .26 + fr * .55, 0, .88), 1, cit);
                #endif
                return half4(MixFog(c.rgb, i.n.w), c.a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
