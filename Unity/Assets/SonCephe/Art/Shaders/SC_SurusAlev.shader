// SON CEPHE – turbo alevi (turboiz.js hazirla am): uca doğru incelen damla, uv.y boy
Shader "SonCephe/SurusAlev"
{
    Properties
    {
        _Ic("İç renk", Color) = (1,.8,.4,1)
        _Dis("Dış renk", Color) = (1,.3,.05,1)
        _Guc("Güç", Float) = 1
        _Saat("Saat", Float) = 0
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
            half4 _Ic, _Dis; float _Guc, _Saat;
            CBUFFER_END
            struct G { float3 p : POSITION; float2 uv : TEXCOORD0; };
            struct A { float4 cs : SV_POSITION; float2 k : TEXCOORD0; };
            A vert(G i)
            {
                A o; float l = i.uv.y, t = _Saat; float3 p = i.p; p.xy *= 1 + .16 * sin(l * 14 - t * 46) * l; p.x += sin(t * 31 + l * 5) * .10 * l; p.y += sin(t * 37 + l * 6) * .10 * l;
                float3 w = TransformObjectToWorld(p), n = TransformObjectToWorldNormal(float3(i.p.xy, .25)); o.cs = TransformWorldToHClip(w); o.k = float2(l, abs(dot(n, normalize(_WorldSpaceCameraPos - w)))); return o;
            }
            half4 frag(A i) : SV_Target
            {
                float l = i.k.x; half3 c = lerp(lerp(half3(1, 1, 1), _Ic.rgb, smoothstep(0, .28, l)), _Dis.rgb, smoothstep(.22, .80, l)); half k = (1 - smoothstep(.45, 1, l)) * (.30 + .70 * i.k.y) * _Guc; return half4(c * k, k * .55);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
