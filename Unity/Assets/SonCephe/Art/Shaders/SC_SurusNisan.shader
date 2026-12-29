// SON CEPHE – havan ve obüsün nişan yayı ile düşme halkası (kurulu56.js HM): köşe renkli, ışıksız, sissiz
Shader "SonCephe/SurusNisan"
{
    Properties
    {
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest("Derinlik sınaması", Float) = 8
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+100" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off ZTest [_ZTest]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _ZTest;
            CBUFFER_END
            struct G { float3 p : POSITION; half4 c : COLOR; };
            struct A { float4 cs : SV_POSITION; half4 c : COLOR; };
            A vert(G i) { A o; o.cs = TransformObjectToHClip(i.p); o.c = i.c; return o; }
            half4 frag(A i) : SV_Target { return i.c; }
            ENDHLSL
        }
    }
    FallBack Off
}
