// SON CEPHE – sayfalardaki 3B önizleme: saydam zeminli HDR görüntüyü web'in ACES ton eşlemesi ve renk stiliyle ekran rengine çevirir (TonEgrisi.cs TonEsle + StilUygula). Çıktı düz alfadır, arayüze doku olarak konur.
Shader "SonCephe/OnizlemeTon"
{
    Properties { _MainTex("Görüntü", 2D) = "black" {} _Poz("Pozlama", Float) = 1.15 _S0("", Vector) = (1,0,0,0) _S1("", Vector) = (0,1,0,0) _S2("", Vector) = (0,0,1,0) _Ust("Üst sınır", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass
        {
            Name "Ton"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); float _Poz, _Ust; float4 _S0, _S1, _S2;
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; };
            Ara vert(float4 yer : POSITION, float2 uv : TEXCOORD0) { Ara o; o.cs = TransformObjectToHClip(yer.xyz); o.uv = uv; return o; }
            float3 Rrt(float3 v) { return (v * (v + .0245786) - .000090537) / (v * (.983729 * v + .4329510) + .238081); }
            half4 frag(Ara i) : SV_Target
            {
                float4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv); float a = saturate(c.a); if (a < .01) a = saturate(max(c.r, max(c.g, c.b))); if (a <= 0) return 0;
                float3 r = max(0, c.rgb) / a * _Poz / .6;
                r = Rrt(float3(dot(r, float3(.59719, .35458, .04823)), dot(r, float3(.07600, .90834, .01566)), dot(r, float3(.02840, .13383, .83777))));
                r = saturate(float3(dot(r, float3(1.60475, -.53108, -.07367)), dot(r, float3(-.10208, 1.10813, -.00605)), dot(r, float3(-.00327, -.07276, 1.07602))));
                float4 e = float4(LinearToSRGB(r), 1); r = clamp(float3(dot(_S0, e), dot(_S1, e), dot(_S2, e)), 0, _Ust); return half4(SRGBToLinear(r), a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
