// SON CEPHE – namlu alevi (web: ates.js AV, AF): namlu doğrultusunda uzayan iki dik dil ve bir yıldız. a = yer, başlangıç; b = yön, büyüklük; c = rastgele (2+ pembe), uzunluk.
Shader "SonCephe/NamluAlevi"
{
    Properties
    {
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+6" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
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
                Ara o; float t = (_Zaman - i.a.w) / .062, aK = i.k.z; o.uv = i.uv; o.v = float4(aK, t, i.c.x, 1); o.yer = EF_YOK; if (t < 0 || t >= 1) return o;
                float3 d = i.b.xyz, y = abs(d.y) > .95 ? float3(1, 0, 0) : float3(0, 1, 0), a = normalize(cross(d, y)), b = cross(a, d); float r = i.c.x * 6.2832, k = i.b.w, ac = .72 + .5 * sqrt(t);
                if (aK < 1.5)
                {
                    float q = r + aK * 1.5708; float3 n = a * cos(q) + b * sin(q); o.v.w = smoothstep(.12, .8, abs(dot(normalize(cross(d, n)), normalize(_WorldSpaceCameraPos - i.a.xyz))));
                    o.yer = TransformWorldToHClip(i.a.xyz + d * (i.uv.y * .52 * k * ac * i.c.y - .015) + n * i.k.x * .20 * k); return o;
                }
                float c = cos(r), s = sin(r); o.yer = efBak(i.a.xyz + d * .05 * k, float2(c * i.k.x - s * i.k.y, s * i.k.x + c * i.k.y) * .30 * k * ac); return o;
            }
            half4 frag(Ara i) : SV_Target
            {
                float a, isi, vK = i.v.x, vY = i.v.y, vS = i.v.z;
                if (vK < 1.5) { float y = i.uv.y, x = abs(i.uv.x * 2 - 1), n = efYum(float2(i.uv.x * 5 + vS * 40, y * 7 - vS * 23)), g = lerp(.20, .62, smoothstep(0, .28, y)) * (1 - smoothstep(.30, 1, y)) + .03, e = x / max(.02, g * (.62 + .75 * n)); a = (1 - smoothstep(.25, 1, e)) * (1 - smoothstep(.55, 1, y + n * .22)) * smoothstep(0, .04, y); isi = (1 - e * .7) * (1 - y * 1.05) + .08; }
                else { float2 q = i.uv * 2 - 1; float r = length(q), k = atan2(q.y, q.x), n = efYum(float2(k * 2.6 + vS * 31, vS * 17)), u = .26 + .62 * pow(abs(cos(k * 2.5 + vS * 9)), 7) * (.45 + .8 * n); a = (1 - smoothstep(u * .25, u, r)) * .9; isi = 1 - r * 1.5; }
                a *= (1 - vY * vY * .8) * i.v.w; clip(a - .01);
                half3 c = lerp(half3(.62, .10, .01), half3(1, .36, .04), smoothstep(-.1, .4, isi)); c = lerp(c, half3(1, .68, .26), smoothstep(.35, .72, isi)); c = lerp(c, half3(1, .93, .72), smoothstep(.72, 1, isi));
                if (vS > 1.5) { c = lerp(half3(.55, .05, .30), half3(1, .20, .58), smoothstep(-.1, .4, isi)); c = lerp(c, half3(1, .52, .80), smoothstep(.35, .72, isi)); c = lerp(c, half3(1, .90, .97), smoothstep(.72, 1, isi)); }   // kelebekli silah: pembe alev
                return half4(c * a, a * .62);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
