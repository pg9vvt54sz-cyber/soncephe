// SON CEPHE – paraşüt ipleri (parasut.js): çizgi ağı, kanatla aynı biçimde bozulur; uv1 kn
Shader "SonCephe/SurusIp"
{
    Properties
    {
        _Renk("Renk", Color) = (.017,.02,.023,.5)
        _Ac("Açılma, -, kapanma, saat", Vector) = (1,0,0,0)
        _Fren("Sol, sağ fren", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Renk; float4 _Ac, _Fren;
            CBUFFER_END
            #include "Assets/SonCephe/Art/Shaders/SC_SurusBicim.hlsl"
            struct G { float3 p : POSITION; float3 kn : TEXCOORD1; };
            struct A { float4 cs : SV_POSITION; float f : TEXCOORD0; };
            A vert(G i) { A o; o.cs = TransformObjectToHClip(Bicim(i.p, i.kn)); o.f = ComputeFogFactor(o.cs.z); return o; }
            half4 frag(A i) : SV_Target { return half4(MixFog(_Renk.rgb, i.f), _Renk.a); }
            ENDHLSL
        }
    }
    FallBack Off
}
