// SON CEPHE – Firavun Selamı (kostum50.js › kostumKare): yerdeki güneş halkası ve yükselen kum taneleri. Toplamalı, ışıksız.
Shader "SonCephe/FiravunIsik"
{
    Properties
    {
        _BaseMap("Halka", 2D) = "white" {}
        _Kum("Kum", Float) = 0
        _Isik("x zaman, y güç", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+3" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Isik"
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off Offset -2, -2
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST, _Isik; float _Kum;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Giris { float4 yer : POSITION; float2 uv : TEXCOORD0; float4 s : TEXCOORD1; float4 kose : TEXCOORD2; };
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; half a : TEXCOORD1; };
            Ara vert(Giris i)
            {
                Ara o; o.uv = i.uv; o.a = 1;
                if (_Kum < .5) { o.cs = TransformObjectToHClip(i.yer.xyz); return o; }
                float3 s = i.s.xyz; float h = frac(s.y + _Isik.x * (.28 + .22 * s.z)), r = .46 + .30 * s.z - .12 * h, a = s.x + _Isik.x * (1.5 + s.z) + h * 2.4;
                o.cs = TransformObjectToHClip(float3(-cos(a) * r, .04 + h * h * 2.0, sin(a) * r)); o.a = sin(h * 3.14159); o.uv = i.kose.xy * .5;
                float b = clamp(_ScreenParams.y * (.008 + .012 * s.y) / o.cs.w, 1.0, 22.0); o.cs.xy += i.kose.xy * b / _ScreenParams.xy * o.cs.w; return o;
            }
            half4 frag(Ara i) : SV_Target
            {
                if (_Kum > .5) return half4(half3(1, .76, .32) * (1 - smoothstep(.05, .5, length(i.uv))) * i.a * _Isik.y, 1);
                half4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); return half4(t.rgb * t.a * _Isik.y * .9, 1);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
