// SON CEPHE – hava saldırısı füzelerinin duman izi ve ucundaki alev (hucum52.js IZV/IZF): uv.xyz şerit köşesi, uv1 atıldığı yer ve an, uv2 değdiği yer ve uçuş süresi
Shader "SonCephe/HucumIzi"
{
    Properties
    {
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
            float _Saat;
            CBUFFER_END
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + float2(1, 1)), f.x), f.y); }
            float bu(float2 p) { return gu(p) * .55 + gu(p * 2.1 + 7.3) * .3 + gu(p * 4.3 + 1.7) * .15; }
            struct G { float3 p : POSITION; float3 q : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; };
            struct A { float4 cs : SV_POSITION; float2 u : TEXCOORD0; float4 v : TEXCOORD1; };
            A vert(G i)
            {
                A o; o.cs = float4(0, 0, 0, -1); o.u = 0; o.v = 0; float y0 = _Saat - i.a.w, u0 = saturate(y0 / i.b.w), bas = u0 * (.7 + .3 * u0); float3 d = i.b.xyz - i.a.xyz; float L = length(d), K = i.q.z;
                if (y0 < 0 || y0 > i.b.w + 6.5 || (K > .5 && y0 > i.b.w)) return o;
                float s = K > .5 ? bas : i.q.x * bas, u = (sqrt(.49 + 1.2 * s) - .7) / .6, yas = max(0, y0 - u * i.b.w); float3 p = i.a.xyz + d * s, k = _WorldSpaceCameraPos - p;
                if (K > .5) { float3 m = TransformWorldToView(p); m.xy += i.q.xy * (1.5 + .35 * sin(_Saat * 71 + i.a.x)); o.u = i.q.xy; o.v = float4(yas, 1, K, 1); o.cs = TransformWViewToHClip(m); return o; }
                float m = s * L + i.a.x; float3 y = normalize(cross(d, k)); float w = (.10 + 1.25 * (1 - exp(-yas * .9))) * (.82 + .30 * sin(m * .37) + .18 * sin(m * .91 + 2)), t = min(yas, 4) * .5; p += y * i.q.y * w; p.y += yas * .30 + sin(m * .052) * t * .7; p.x += yas * .7 + sin(m * .071 + i.a.y) * t; p.z += sin(m * .043 + 1.3) * t;
                o.u = float2(m, i.q.y * w); o.v = float4(yas, 1 - smoothstep(.5, 5.2, yas), K, max(w, .05)); o.cs = TransformWorldToHClip(p); return o;
            }
            half4 frag(A i) : SV_Target
            {
                half3 C = 0, E = 0; float a = 0, S = i.v.x;
                if (i.v.z > .5) { float r = length(i.u), g = pow(max(0, 1 - r), 7); E = half3(1, .46, .12) * pow(max(0, 1 - r), 2.2) * 1.5 + half3(1, .93, .75) * g * 2.4; }
                else
                {
                    float e = i.u.y / i.v.w, n = bu(float2(i.u.x * .55, i.u.y * .9 - S * .35)), b = bu(float2(i.u.x * .13 + 5, S * .2)), k = 1 - e * e, h = exp(-S * 14); a = smoothstep(.16, .72, k * (.25 + n) * (.55 + .8 * b) + .10 * exp(-S * 3)) * i.v.y * .62;
                    C = lerp(half3(.13, .125, .12), half3(.42, .41, .39), saturate(.42 + .75 * (n - .5) - .38 * e)); if (a < .004 && h < .02) discard; E = half3(1, .42, .10) * h * k * i.v.y * 1.3; a *= 1 - h;
                }
                return half4(C * a + E, a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
