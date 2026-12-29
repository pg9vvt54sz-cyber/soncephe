// SON CEPHE – ölüm sandığının ışığı (web: sandik.js IVS, IFS): huzme, yer halkası ve uçuşan parıltılar tek çizimdir. k = şeklin noktası; a = sandığın yeri, saydamlık; b = renk, efekt türü (−1 desensiz); c = ikinci renk, uzakta büyüme; d = parça türü, rastgeleler.
Shader "SonCephe/SandikIsigi"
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
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; float4 t : TEXCOORD1; nointerpolation float4 A : TEXCOORD2; nointerpolation float3 B : TEXCOORD3; nointerpolation float2 v : TEXCOORD4; };
            Ara vert(EfGiris i)
            {
                Ara o; o.uv = i.uv; o.t = i.d; o.A = i.b; o.B = i.c.xyz; o.v = float2(1 - smoothstep(30, 45, distance(_WorldSpaceCameraPos, i.a.xyz)), i.a.w); o.yer = EF_YOK; if (i.a.w <= .002) return o;
                if (i.d.x > 1.5)
                {
                    if (o.v.x <= 0) return o; float a = i.d.y * 6.2832 + _Zaman * (.5 + i.d.z), y = frac(i.d.w + _Zaman * (.22 + i.d.y * .16)), r = .62 + .22 * sin(_Zaman * .9 + i.d.z * 9); o.t.w = y;
                    o.yer = efBak(i.a.xyz + float3(cos(a) * r, .1 + y * 1.5, sin(a) * r), i.k.xy * (.08 + .08 * i.d.z) * (1 - y * .6)); return o;
                }
                float e = i.c.w; o.yer = TransformWorldToHClip(i.a.xyz + i.k * float3(e, 1 + (e - 1) * .5, e)); return o;
            }
            float4 frag(Ara i) : SV_Target
            {
                float Z = _Zaman, E = i.A.w, vY = i.v.x, a; float3 A = i.A.rgb, c = A; float2 q = i.uv * 2 - 1;
                if (i.t.x < .5)
                {
                    float u = abs(q.x), v = i.uv.y; a = pow(max(0, 1 - u), 2.2) * pow(max(0, 1 - v), 1.3) * min(1, v * 30) * (.82 + .14 * sin(Z * 3)); c = lerp(A, 1, pow(max(0, 1 - u), 8) * .5); a *= lerp(1, smoothstep(.07, .24, v), .9 * vY);   // yakında huzme sandığın üstünden başlar
                    if (vY > 0 && E > -.5) { float f = E > .5 && E < 1.5 ? efYum(float2(i.uv.x * 5, v * 14 - Z * 2.6)) : E > 2.5 && E < 3.5 ? smoothstep(.45, .75, efYum(float2(i.uv.x * 4 + floor(Z * 9) * .37, v * 26 - Z * 6))) : .5 + .5 * sin(v * 46 - Z * 4 + i.uv.x * 3); a *= 1 + vY * (f - .4) * .9; c = lerp(c, i.B, vY * .25 * f); }
                }
                else if (i.t.x < 1.5)
                {
                    float r = length(q), k = atan2(q.y, q.x + 1e-6), h = 1 - smoothstep(0, .05, abs(r - .60));
                    if (E < -.5) a = h * .75;
                    else { float d = smoothstep(.30, .55, abs(frac(k * .9549 + Z * .22) - .5) + .12), e = (1 - smoothstep(0, .028, abs(r - .74))) * smoothstep(.35, .5, abs(frac(k * .4775 - Z * .15) - .5)), n = (1 - smoothstep(0, .035, abs(r - frac(Z * .45) * .95))) * (1 - frac(Z * .45)); a = h * (.35 + .65 * d) + e * .9 + n * .5 + (1 - smoothstep(0, 1, r)) * .16; c = lerp(A, 1, h * d * .35); }
                    a *= .8 + .2 * sin(Z * 3);
                }
                else
                {
                    float r = length(q), y = i.t.w; if (E > 1.5 && E < 2.5 || E > 3.5 && E < 4.5) a = 1 - smoothstep(.2, 1, abs(q.x) * 1.5 + abs(q.y)); else if (E > 5.5 && E < 6.5) a = (1 - smoothstep(.9, 1, r)) * smoothstep(.5, .95, r); else if (E > 6.5) a = max(0, 1 - abs(q.x) * abs(q.y) * 22 - r) * 1.6; else a = pow(max(0, 1 - r), 1.6) * 1.4;
                    a *= smoothstep(0, .12, y) * (1 - y) * vY; if (E < -.5) a *= .5; c = lerp(A, 1, .35 + .3 * sin(Z * 9 + i.t.y * 40));
                }
                a *= i.v.y; clip(a - .004); return float4(c, a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
