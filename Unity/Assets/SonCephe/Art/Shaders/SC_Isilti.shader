// SON CEPHE – maç dışı sahnelerin toplamalı ışıltıları (Fatih girişi, garaj halesi): köşe rengi × doku, ışıksız.
Shader "SonCephe/Isilti"
{
    Properties { _BaseMap("Doku", 2D) = "white" {} _BaseColor("Renk", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+5" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Isilti"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST; half4 _BaseColor;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half4 r : COLOR; };
            Ara vert(float4 yer : POSITION, float2 uv : TEXCOORD0, half4 r : COLOR) { Ara o; o.cs = TransformObjectToHClip(yer.xyz); o.uv = uv; o.r = r * _BaseColor; return o; }
            half4 frag(Ara i) : SV_Target { return SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * i.r; }
            ENDHLSL
        }
    }
    Fallback Off
}
