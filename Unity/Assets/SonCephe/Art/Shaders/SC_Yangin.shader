// SON CEPHE – yangın ve kara duman (web: ates55.js VS, FS): düşen uçağın kuyruğu, yanan enkaz, patlayan tank. a = yer, başlangıç; b = hız, ömür; c = yarıçap, büyüme, tür (1 alev), rastgele.
Shader "SonCephe/Yangin"
{
    Properties
    {
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+5" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; float4 v : TEXCOORD1; };
            Ara vert(EfGiris i)
            {
                Ara o; float y = _Zaman - i.a.w, k = y / i.b.w, vT = i.c.z; o.uv = i.k.xy * 2; o.v = float4(0, vT, i.c.w, k); o.yer = EF_YOK; if (k < 0 || k >= 1) return o;
                float s = (1 - exp(-y * 1.1)) / 1.1; float3 p = i.a.xyz + i.b.xyz * (vT > .5 ? y : s); if (vT < .5) { p.x -= y * .9; p.y += i.b.y * y * .75; }   // rüzgâr web'in +x yönüne
                float b = i.c.x + i.c.y * sqrt(k), q = i.c.w * 6.28 + y * (i.c.w - .5) * (vT > .5 ? 3 : 1), c = cos(q), n = sin(q); float2 e = float2(c * o.uv.x - n * o.uv.y, n * o.uv.x + c * o.uv.y);
                float uz = -TransformWorldToView(p).z; o.v.x = smoothstep(0, .06, k) * (vT > .5 ? 1 - k * k : pow(1 - k, .8)) * smoothstep(.4, 3, uz); o.yer = efBak(p, e * b * float2(1, vT > .5 ? 1.35 : 1)); return o;
            }
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + 1), f.x), f.y); }
            half4 frag(Ara i) : SV_Target
            {
                float2 u = i.uv; float r = length(u), nk = 1.3, vA = i.v.x; float2 g0 = u * 2.1 + i.v.z * 37 + i.v.w * nk; float n = gu(g0) * .55 + gu(g0 * 2.1 + 7.3) * .3 + gu(g0 * 4.3 + 1.7) * .15;
                if (i.v.y > .5) { float q = (1 - smoothstep(.12, 1, r + (n - .5) * 1.3)) * vA; clip(q - .01); return half4(lerp(half3(.85, .13, .01), half3(1, .72, .26), q * q) * q * 1.45, q * .45); }
                float a = (1 - smoothstep(.15, 1, r + (n - .5))) * vA * .92; clip(a - .006); float g = saturate(.35 + .3 * u.y + (n - .5) * 1.1); return half4((lerp(half3(.012, .011, .010), half3(.10, .092, .085), g) + .10 * i.v.w) * a, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
