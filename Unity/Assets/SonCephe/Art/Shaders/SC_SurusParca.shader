// SON CEPHE – sürüş kolunun bütün parçacıkları (duman, toz, egzoz, alev, turbo kıvılcımı): tek ağ, tek çizim. uv: köşe (−1…1), boy, dönüş · uv1: atlas gözü (4×4), ekleme payı, sis payı, alttan karartma
Shader "SonCephe/SurusParca"
{
    Properties
    {
        _Atlas("Atlas", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Atlas_ST;
            CBUFFER_END
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            struct G { float3 p : POSITION; half4 c : COLOR; float4 k : TEXCOORD0; float4 e : TEXCOORD1; };
            struct A { float4 cs : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; half4 e : TEXCOORD1; };
            A vert(G i)
            {
                A o; float4 v = mul(UNITY_MATRIX_V, float4(i.p, 1)); float s = sin(i.k.w), c = cos(i.k.w); v.xy += float2(i.k.x * c - i.k.y * s, i.k.x * s + i.k.y * c) * i.k.z;
                o.cs = mul(UNITY_MATRIX_P, v); o.c = i.c; float g = floor(i.e.x + .5); float2 h = float2(fmod(g, 4), 3 - floor(g / 4)); o.uv = (h + i.k.xy * .49 + .5) * .25;
                o.c.a *= i.e.y > .5 ? 1 : smoothstep(.15, .8, -v.z); // kameranın içinden geçen duman ekranı kapatmasın
                o.e = half4(i.e.y, i.e.z, i.e.w * (i.k.y * .5 + .5), ComputeFogFactor(o.cs.z)); return o;
            }
            half4 frag(A i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_Atlas, sampler_Atlas, i.uv); half a = t.a * i.c.a; clip(a - .003); half3 r = t.rgb * i.c.rgb * (1 + i.e.z);
                r = lerp(r, MixFog(r, i.e.w), i.e.y); return half4(r * a, a * (1 - i.e.x));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
