// SON CEPHE – yere yapışan palet ve lastik izi (tank52.js izKurM): uv1.x izin bırakıldığı an, uv1.y koyuluk; 46 saniyede silinir
Shader "SonCephe/SurusIz"
{
    Properties
    {
        _Doku("İz dokusu", 2D) = "white" {}
        _Saat("Saat", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-50" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off Offset -3, -6
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Doku_ST; float _Saat;
            CBUFFER_END
            TEXTURE2D(_Doku); SAMPLER(sampler_Doku);
            struct G { float3 p : POSITION; float2 uv : TEXCOORD0; float2 z : TEXCOORD1; };
            struct A { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 z : TEXCOORD1; };
            A vert(G i) { A o; o.cs = TransformWorldToHClip(i.p); o.uv = i.uv; o.z = float3(i.z, ComputeFogFactor(o.cs.z)); return o; }
            half4 frag(A i) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_Doku, sampler_Doku, i.uv).a * i.z.y * saturate((46 - (_Saat - i.z.x)) / 14); clip(a - .01); return half4(MixFog(half3(.105, .070, .043), i.z.z), a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
