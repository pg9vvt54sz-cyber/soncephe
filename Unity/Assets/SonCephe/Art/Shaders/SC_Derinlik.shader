// SON CEPHE – resimde çizili nesnelerin (garaj rampaları) yalnız derinliği: arkalarında kalan gölge ve model kesilir, renk yazılmaz.
Shader "SonCephe/Derinlik"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry-10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Derinlik"
            Tags { "LightMode"="UniversalForward" }
            ColorMask 0 ZWrite On Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert(float4 yer : POSITION) : SV_POSITION { return TransformObjectToHClip(yer.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
    Fallback Off
}
