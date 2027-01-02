// SON CEPHE – Çanakkale 1915'in dumanı, ateşi ve düşen mermileri (cnk1915.js DV/DF): her kare kameraya döner, kendi yükselir. _OrnekRenk: x tür (0 koyu duman, 1 ateş, 2 açık duman, 3 denizde su sütunu, 4 karada toprak), y faz, z ve w rastgele; kopyanın ölçeği boydur.
// _HALE: fenerin ışık halkası, _OrnekRenk.x menzil. _HUZME: kale burçlarından göğü tarayan ışıldak (cnk1915.js iM); köşe: yer = burç, uv = yan, boy oranı, boy, evre, uv1 = orta yön, salınım, yükseliş; _OrnekRenk.x parlaklık. Renkler web'de ekran rengidir; ton eşlemenin tersi alınır.
Shader "SonCephe/HaritaDuman1915"
{
    Properties { _OrnekRenk("", Vector) = (0,0,.5,.5) }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Name "Duman" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ _HALE _HUZME
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            float3 _FenerRenk, _Pus15, _Duman15; float4 _Sis15; // pus ve dumanın aldığı ışık; sis: başlangıç, bitiş (Sahne1915.cs)
            #ifdef INSTANCING_ON
                UNITY_INSTANCING_BUFFER_START(Ornek)
                    UNITY_DEFINE_INSTANCED_PROP(float4, _OrnekRenk)
                UNITY_INSTANCING_BUFFER_END(Ornek)
                #define ORNEK UNITY_ACCESS_INSTANCED_PROP(Ornek, _OrnekRenk)
            #else
                float4 _OrnekRenk;
                #define ORNEK _OrnekRenk
            #endif
            struct G { float4 yer : POSITION;
            #if defined(_HUZME)
                float4 aA : TEXCOORD0; float4 aB : TEXCOORD1;
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float4 u : TEXCOORD0; /* w: su sütunu deniz yüzünde yumuşak biter */ float4 b : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(G i)
            {
                A o = (A)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); float4 q = ORNEK, M = float4(GetObjectToWorldMatrix()._m03_m13_m23, GetObjectToWorldMatrix()._m00); float3 y = HWeb(M.xyz); float2 p = i.yer.xy; float t = _HaritaZaman; o.u.xy = p;
                #if defined(_HUZME)
                    float px = i.aA.x, py = i.aA.y, a = i.aB.x + i.aB.y * sin(t * .16 + i.aA.w), e = i.aB.z + .1 * sin(t * .11 + i.aA.w * 2);
                    float3 d = float3(sin(a) * cos(e), sin(e), cos(a) * cos(e)), w = HWeb(i.yer.xyz), n = normalize(cross(d, HWeb(_WorldSpaceCameraPos) - w)); o.u.xy = float2(px, py); o.b.x = q.x;
                    o.cs = mul(UNITY_MATRIX_VP, float4(HWeb(w + d * py * i.aA.z + n * px * (.5 + py * 11)), 1));
                #elif defined(_HALE)
                    float3 v = mul(UNITY_MATRIX_V, float4(M.xyz, 1)).xyz; float d = -v.z, e = (.42 + q.x * .05) * (1 + .05 * sin(t * 9 + y.x * 7)); v.z += .25; v.xy += p * e; o.b.x = smoothstep(.5, 2.5, d) * (1 - smoothstep(150, 260, d)); o.cs = o.b.x > 0 ? mul(UNITY_MATRIX_P, float4(v, 1)) : float4(0, 0, -2, 1);
                #else
                    float b = length(GetObjectToWorldMatrix()._m00_m10_m20), tur = q.x, r = q.z, k = frac(t / (tur > .5 && tur < 1.5 ? .9 : tur > 1.5 ? 9 : 15) + q.y), en, a = r * 6.28 + k * (r - .5) * 2.5;
                    if (tur > .5 && tur < 1.5) { y += float3((r - .5) * b * 1.1, k * b * (1.1 + r * .8), (q.w - .5) * b * 1.1); en = b * (.62 - .42 * k) * (.7 + .6 * r); o.b = float4(1, k, r, smoothstep(0, .12, k) * (1 - smoothstep(.55, 1, k))); a = (r - .5) * .5; }
                    else if (tur > 2.5) { float g = frac(t / 13 + frac(y.x * .371 + y.z * .173)) * 5.2, h = .45 + .75 * q.y; y += float3((r - .5) * b * (.25 + .9 * g), b * h * (4.4 * g - 3.9 * g * g), (q.w - .5) * b * (.25 + .9 * g)); en = b * (.22 + .75 * g) * (.7 + .6 * r); o.b = float4(tur, g, r, smoothstep(0, .06, g) * (1 - smoothstep(.45, 1, g)) * .9); }
                    else { float c = k * b * (tur < .5 ? 9 : 6); y += float3(c * .34 + sin(k * 7 + r * 6) * b * .35 + (r - .5) * b * .8, c * (1 - k * .18), c * -.10 + (q.w - .5) * b * .8); en = b * (.65 + k * (tur < .5 ? 3.4 : 2.6)); o.b = float4(tur, k, r, smoothstep(0, .10, k) * (1 - smoothstep(.45, 1, k)) * (tur < .5 ? .78 : .34)); }
                    float3 v = mul(UNITY_MATRIX_V, float4(HWeb(y), 1)).xyz; o.u.z = -v.z; float ca = cos(a), sa = sin(a); float2 of = float2(ca * p.x - sa * p.y, sa * p.x + ca * p.y); o.u.w = tur > 2.5 && tur < 3.5 ? y.y / max(en, 1e-4) + of.y : 1; v.xy += of * en; o.cs = mul(UNITY_MATRIX_P, float4(v, 1));
                    if (o.b.w <= 0) o.cs = float4(0, 0, -2, 1); else if (o.u.z > 300) { float4 n = mul(UNITY_MATRIX_P, float4(v * (1 - min(.05, 14 / max(1, -v.z))), 1)); o.cs.z = n.z / n.w * o.cs.w; } // gemideki ateş güvertenin önünde kalır
                #endif
                return o;
            }
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + 1), f.x), f.y); }
            half4 frag(A i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float r = length(i.u.xy);
                #if defined(_HUZME)
                    float k = 1 - abs(i.u.x); return half4(HTonTersi(HDogrusal(float3(.80, .88, 1) * (k * k * (3 - 2 * k) * pow(saturate(1 - i.u.y), 1.5) * .34 * i.b.x))), 0);
                #elif defined(_HALE)
                    clip(.999 - r);
                    float a = pow(1 - r, 2.6) * .55, m = max(0, 1 - r * 3); return half4(HTonTersi(HDogrusal(saturate(_FenerRenk * (a + m * m * .5) * i.b.x))), 0);
                #else
                    clip(.999 - r); float2 u = i.u.xy; float ke = 1 - smoothstep(.62, 1, r), n = gu(u * 2.1 + i.b.z * 19 + float2(0, -_HaritaZaman * .15)) * .6 + gu(u * 4.7 - i.b.z * 7) * .3 + gu(u * 9.3 + i.b.z * 3) * .1, a; float3 c;
                    if (i.b.x > .5 && i.b.x < 1.5) { float2 q = u; q.y += .25; float e = 1 - smoothstep(.1, .75 + .25 * n, length(q * float2(1.25 + q.y * .5, .9)) + (n - .5) * .9); a = e * i.b.w * ke * .85; c = lerp(float3(1, .22, .03), float3(1, .78, .30), smoothstep(.25, .9, e * (1.1 - i.b.y) + n * .25)) * 1.5; }
                    else
                    {
                        float w = 1 - saturate((r + (n - .5) * .95 - .1) / .9); a = w * w * (3 - 2 * w) * i.b.w * ke * smoothstep(0, .45, i.u.w); c = (i.b.x < .5 ? float3(.05, .045, .045) : float3(.42, .40, .38)) * _Duman15 * (.55 + .9 * n + .25 * u.y); if (i.b.x > 2.5) c = (i.b.x < 3.5 ? float3(.80, .84, .86) : float3(.15, .11, .08)) * _Duman15 * (.6 + .7 * n);
                        if (i.b.x < .5) c += float3(1, .36, .10) * _FenerRenk * .55 * (1 - smoothstep(0, .22, i.b.y)); float s = smoothstep(_Sis15.x, _Sis15.y, i.u.z); c = lerp(c, _Pus15, s * .75); a *= 1 - s * .3;
                    }
                    clip(a - .004); return half4(HTonTersi(saturate(c)) * a, a);
                #endif
            }
            ENDHLSL
        }
    }
}
