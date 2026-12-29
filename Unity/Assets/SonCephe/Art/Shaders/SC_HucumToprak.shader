// SON CEPHE – patlamada fışkıran toprak, yere yayılan toz halkası ve kısa alev (hucum52.js TPV/TPF): uv köşe, uv1 yer ve an, uv2 tür ve rastgele değerler
Shader "SonCephe/HucumToprak"
{
    Properties
    {
        _Saat("Saat", Float) = 0
        _T1("Toprak", Color) = (.353,.239,.149,1)
        _T2("Toz", Color) = (.663,.545,.4,1)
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
            float _Saat; half4 _T1, _T2;
            CBUFFER_END
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + float2(1, 1)), f.x), f.y); }
            float bu(float2 p) { return gu(p) * .55 + gu(p * 2.1 + 7.3) * .3 + gu(p * 4.3 + 1.7) * .15; }
            struct G { float3 p : POSITION; float2 q : TEXCOORD0; float4 a : TEXCOORD1; float4 r : TEXCOORD2; };
            struct A { float4 cs : SV_POSITION; float2 u : TEXCOORD0; float4 v : TEXCOORD1; };
            A vert(G i)
            {
                A o; o.cs = float4(0, 0, 0, -1); o.u = i.q; o.v = 0; float4 R = i.r; float y = _Saat - i.a.w, t = R.x, sur = t < .5 ? 2.6 : t < 1.5 ? 5.5 : .42; if (y < 0 || y > sur) return o;
                float a = R.y * 6.2832, k = y / sur, b, b2, al; float3 p = i.a.xyz;
                if (t < .5) { float v = 9 + R.z * 13, yn = (.10 + R.w * .34) * v * .8; p += float3(cos(a) * yn * y, v * y - 4.9 * y * y, sin(a) * yn * y); b = 1.3 + y * 2.6 + R.w; b2 = b * (1.5 - .6 * k); al = (1 - smoothstep(.45, 1, k)) * smoothstep(-1.4, .6, p.y - i.a.y); }
                else if (t < 1.5) { float r = (1 - exp(-y * 1.7)) * (4.5 + R.z * 6.5); p += float3(cos(a) * r + y * .6, .7 + R.w * 2.2 + y * (.35 + R.z * .9), sin(a) * r); b = b2 = 2.2 + (1 - exp(-y * 1.2)) * (3.2 + R.w * 2.4); al = smoothstep(0, .07, k) * pow(1 - k, 1.5) * .72; }
                else { p += float3(cos(a) * R.z * 2.2, .8 + R.w * 3 + y * 5, sin(a) * R.z * 2.2); b = b2 = 1.8 + y * 13; al = pow(1 - k, 1.4); }
                float q = R.w * 6.28 + y * (R.z - .5) * 1.6, s = sin(q), c = cos(q); float2 e = i.q; if (t >= .5) e = float2(e.x * c - e.y * s, e.x * s + e.y * c); float3 m = TransformWorldToView(p); m.xy += e * float2(b, b2); al *= smoothstep(1, 7, -m.z); o.v = float4(al, t, R.y, y); o.cs = TransformWViewToHClip(m); return o;
            }
            half4 frag(A i) : SV_Target
            {
                half3 C = 0, E = 0; float a, T = i.v.y, r = length(i.u), n = bu(i.u * (T < .5 ? 3.4 : 1.7) + i.v.z * 37);
                if (T > 1.5) { float q = smoothstep(.95, .1, r + (n - .5) * .7) * i.v.x; E = lerp(half3(1, .30, .05), half3(1, .86, .52), q) * q * 1.7; a = q * .25; }
                else { a = smoothstep(.98, T < .5 ? .35 : .05, r + (n - .5) * (T < .5 ? 1.15 : .75)) * i.v.x; clip(a - .006); float g = saturate(.42 + .36 * i.u.y + (n - .5) * .9); C = T < .5 ? lerp(_T1.rgb * .55, _T1.rgb * 1.35, g) : lerp(_T2.rgb * .72, _T2.rgb * 1.12, g); C += half3(1, .42, .1) * exp(-i.v.w * 6) * (T < .5 ? .8 : .25) * (1 - r); }
                return half4(C * a + E, a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
