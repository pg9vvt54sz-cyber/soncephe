// SON CEPHE – garajdaki silahın çevresinde dönen iz halkası (web/profilsalon.js haleM): üç yay ve kıvılcımlar, toplamalı. Köşe: _p1 (açı, yan, yer, tür), _p2 (yarıçap, kalınlık, hız, evre).
Shader "SonCephe/GarajHale"
{
    Properties { _Renk("Renk (sRGB)", Vector) = (1,.8,.5,1) _Boy("x en, y boy, z kalınlık, w güç", Vector) = (1,.3,.1,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+20" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Hale"
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Renk, _Boy;
            CBUFFER_END
            struct Ara { float4 cs : SV_POSITION; float4 q : TEXCOORD0; };
            Ara vert(float4 yer : POSITION, float4 p1 : TEXCOORD0, float4 p2 : TEXCOORD1)
            {
                Ara o; float t = fmod(_Time.y, 3600); float3 p; float s = t * .16 * p2.z;
                if (p1.w < .5)
                {
                    float a = p1.x + sin(t * .55 * p2.z + p1.x * .3) * .16, k = sin(3.14159 * p1.z); p = float3(cos(a) * _Boy.x * p2.x, sin(a) * _Boy.y * p2.x, sin(a) * _Boy.x * .30);
                    p.xy += normalize(float2(cos(a) / _Boy.x, sin(a) / _Boy.y)) * p1.y * _Boy.z * p2.y * (.25 + .75 * k); o.q = float4(p1.y, k, 0, 1);
                }
                else
                {
                    float a = p1.x + s, h = frac(t * .11 + p2.w); p = float3(cos(a) * _Boy.x * p2.x, sin(a) * _Boy.y * p2.x * 1.15 + (h - .5) * _Boy.y * .35, sin(a) * _Boy.x * .30);
                    p.xy += p1.yz * _Boy.z * .62 * p2.y; o.q = float4(p1.yz, sin(3.14159 * h) * (.55 + .45 * sin(t * 2.1 + p2.w * 40)), 2);
                }
                p.x = -p.x; o.cs = TransformObjectToHClip(p); return o;   // web ekseni → Unity
            }
            half4 frag(Ara i) : SV_Target
            {
                float g, c;
                if (i.q.w < 1.5) { float q = abs(i.q.x), k = pow(max(i.q.y, 1e-4), 1.6); c = (1 - smoothstep(0, .22, q)) * k; g = exp(-q * q * 9) * k * .62; }
                else { float r = length(i.q.xy); c = (1 - smoothstep(0, .32, r)) * i.q.z; g = max(0, 1 - r) * i.q.z * .5; g += (1 - smoothstep(0, .09, min(abs(i.q.x), abs(i.q.y)))) * max(0, 1 - r) * .35 * i.q.z; }
                float3 v = max(0, (_Renk.rgb * (g * 1.35 + c) + c * .72) * _Boy.w); return half4(pow(v, 2.2), 1);   // web ekrana doğrudan sRGB sayı ekler
            }
            ENDHLSL
        }
    }
    Fallback Off
}
