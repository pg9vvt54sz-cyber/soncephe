// SON CEPHE – turbo izi ve rüzgâr çizgileri (turboiz.js hazirla sm). uv: boy 0-1, kenar ±1, yan ±1, 0 turbo izi / 1-4 rüzgâr
Shader "SonCephe/SurusSerit"
{
    Properties
    {
        _Ic("İç renk", Color) = (1,.8,.4,1)
        _Dis("Dış renk", Color) = (1,.3,.05,1)
        _Kutu("Yarı en, boy, yarı uzunluk", Vector) = (.9,1.4,2,0)
        _Egzoz("Egzoz x, y, z, tek", Vector) = (.4,.34,-2,0)
        _Ayar("Saat, şerit, turbo, rüzgâr", Vector) = (0,0,0,0)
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
            half4 _Ic, _Dis; float4 _Kutu, _Egzoz, _Ayar;
            CBUFFER_END
            struct G { float3 p : POSITION; float4 iz : TEXCOORD0; };
            struct A { float4 cs : SV_POSITION; float4 iz : TEXCOORD0; float d : TEXCOORD1; };
            float3 Yol(float4 iz, float u)
            {
                float t = _Ayar.x, s = iz.z, k = iz.w - 1; float3 B = _Kutu.xyz; float4 e = _Egzoz;
                if (iz.w < .5) return float3((e.w > .5 ? 1 : s) * e.x, e.y + .08 * u + .02 * sin(u * 9 - t * 24), e.z - .10 - u * 2.4);
                return float3(s * (B.x * (1.02 + .16 * u * u) + .16 + .10 * sin(u * 3.1416) + .035 * sin(t * 5 + k * 2 + u * 7)), B.y * (.20 + .19 * k) + .06 * sin(u * 6 + k * 2.1 + s + t * 2.5) + .05 * k * u * u, lerp(B.z * 1.02, -B.z - 1.7, u));
            }
            A vert(G i)
            {
                A o; o.iz = i.iz; float3 p = TransformWorldToView(TransformObjectToWorld(Yol(i.iz, i.iz.x))), q = TransformWorldToView(TransformObjectToWorld(Yol(i.iz, i.iz.x + .03))), n = cross(q - p, p);
                p += n / max(1e-5, length(n)) * i.iz.y * (i.iz.w < .5 ? .13 + .07 * i.iz.x : .052 * (1 - .35 * i.iz.x)); o.d = -p.z; o.cs = TransformWViewToHClip(p); return o;
            }
            float h(float n) { return frac(sin(n) * 43758.5453); }
            half4 frag(A i) : SV_Target
            {
                float t = _Ayar.x, s = _Ayar.y, g = _Ayar.z, r = _Ayar.w, y = i.iz.x, k = abs(i.iz.y), yk = smoothstep(.5, 1.3, i.d); half3 c; float a, b = _Ic.a; half3 ic = _Ic.rgb, ds = _Dis.rgb;
                if (i.iz.w > .5)
                {
                    float f = frac(y * 1.7 - t * (1.9 + .3 * i.iz.w) + h(i.iz.w * 7 + i.iz.z * 3)); a = 1.25 * f * smoothstep(1, .93, f) * (1 - k * k) * smoothstep(0, .10, y) * smoothstep(1, .72, y) * r * yk; a = min(a, 1);
                    c = lerp(lerp(ds, ic, f), 1, .45 * smoothstep(.80, .95, f)); return half4(c * a, a * .72);
                }
                float w = y * 2.4 - t * 16; a = pow(saturate(1 - y), 1.1) * (1 - smoothstep(.25, 1, k)) * yk * g; float z = smoothstep(.42, 0, k); c = lerp(ic, ds, smoothstep(.05, .60, y + k * .25));
                if (s > .5 && s < 1.5) { float q = frac(w * .9); a *= .30 + .95 * smoothstep(0, .12, q) * smoothstep(.62, .46, q); }
                else if (s > 1.5 && s < 2.5) { float n = lerp(h(floor(w * 2.6)), h(floor(w * 2.6) + 1), frac(w * 2.6)); a *= .45 + .85 * n; c = lerp(c, ic, n * .5); }
                else if (s > 2.5 && s < 3.5) { float q = h(floor(y * 34) + floor(i.iz.y * 4) * 17 + floor(t * 14) * 3.1); a *= .72 + .9 * step(.88, q); c = lerp(c, 1, step(.88, q) * .8); }
                else if (s > 3.5) { float q = fmod(abs(floor(w * 3) + step(0, i.iz.y)), 2); c = lerp(.04, ds * 1.05, q); z = 0; }
                c = lerp(c, 1, z * .60 * (1 - y)); a = saturate(a); return half4(c * a, a * .62);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
