// SON CEPHE – kendi yükselen duman ve alev (varsayılan: yıkıntı yangını, harabeciz126.js; _ENKAZ: tank enkazı, siperciz52.js dumanKur) ve gece lambasının ışık halkası (_HALE, siperciz52.js M.hale).
// Kare hep kameraya döner; kopya verisi _OrnekRenk'tedir. Renk önceden çarpılmıştır (alev toplanır, duman örter).
Shader "SonCephe/HaritaDuman"
{
    Properties { [NoScaleOffset] _BaseMap("Duman lekesi", 2D) = "white" {} _OrnekRenk("", Vector) = (0,0,1,1) }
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
            #pragma shader_feature_local _ _ENKAZ _HALE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float3 _HaritaGok;
            #ifdef INSTANCING_ON
                UNITY_INSTANCING_BUFFER_START(Ornek)
                    UNITY_DEFINE_INSTANCED_PROP(float4, _OrnekRenk)
                UNITY_INSTANCING_BUFFER_END(Ornek)
                #define ORNEK UNITY_ACCESS_INSTANCED_PROP(Ornek, _OrnekRenk)
            #else
                float4 _OrnekRenk;
                #define ORNEK _OrnekRenk
            #endif
            struct G { float4 yer : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float2 u : TEXCOORD0; float4 b : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            float2 Don(float2 p, float a) { float c = cos(a), s = sin(a); return float2(c * p.x + s * p.y, -s * p.x + c * p.y); }
            A vert(G i)
            {
                A o = (A)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); float4 q = ORNEK; float3 y = GetObjectToWorldMatrix()._m03_m13_m23; float2 p = i.yer.xy; float t = _HaritaZaman; o.u = p;
                #if defined(_HALE)
                    float3 v = mul(UNITY_MATRIX_V, float4(y, 1)).xyz; v.xy += p * q.x; v.z += .12; o.b.x = (.88 + .12 * sin(t * 7 - y.x * 3) * sin(t * 3.3 + y.z)) * smoothstep(75, 40, -v.z);
                #elif defined(_ENKAZ)
                    float kz = step(.5, q.z), f = lerp(frac(t * .045 + q.x), 0, kz), r7 = frac(q.y * 7) - .5; float3 d = lerp(float3(f * f * 7.5 + sin(t * .6 + q.x * 20 + f * 5) * .35 * f + (q.y - .5) * .4, .1 + f * 10.5, -f * f * 2.6 + r7 * .7), float3((q.y - .5) * .7, -.25 + q.x * .3, r7 * .7), kz);
                    float3 v = mul(UNITY_MATRIX_V, float4(y + HWeb(d), 1)).xyz; float b = lerp(1.1 + f * 4.4, 1.1, kz) * q.w; v.xy += Don(p * .5, q.y * 6.28 + f * 1.4 * (q.y - .5)) * b; o.b = float4(f, kz, (.6 + .4 * sin(t * (2 + q.y * 3) + q.x * 30)) * smoothstep(260, 120, -v.z), smoothstep(480, 330, -v.z));
                #else
                    float al = step(.5, q.y), f = frac(t * (al > .5 ? .95 : .052) + q.x), s = q.z, b; float3 d = 0;
                    if (al > .5) { d.y = f * 2.3 * s; d.x = sin(q.x * 40 + t * 3) * .22 * s + (frac(q.x * 17) - .5) * 1.5 * s; d.z = (frac(q.x * 31) - .5) * 1.5 * s; b = s * (.95 - .62 * f); }
                    else { d.y = .8 + f * 26 * (.6 + .4 * s); d.xz = float2(1, .35) * (f * f * 15 + f * 3) + float2(sin(q.x * 50 + f * 5), cos(q.x * 37 + f * 4)) * (.5 + f * 2.2); b = s * (1.1 + f * 8.5); }
                    float3 v = mul(UNITY_MATRIX_V, float4(y + HWeb(d), 1)).xyz; v.xy += (al > .5 ? p * float2(.75, 1.35) : Don(p, q.x * 60 + f * 1.6)) * b; o.b = float4(f, al, q.x, -v.z);
                #endif
                o.cs = mul(UNITY_MATRIX_P, float4(v, 1)); return o;
            }
            float h(float2 p) { return frac(sin(dot(p, float2(41.3, 289.1))) * 4758.5); }
            float n(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h(i), h(i + float2(1, 0)), f.x), lerp(h(i + float2(0, 1)), h(i + 1), f.x), f.y); }
            half4 frag(A i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float r = length(i.u); clip(1 - r);
                #if defined(_HALE)
                    float a = (exp(-r * r * 26) * .55 + exp(-r * 4) * .20) * smoothstep(1, .55, r) * i.b.x; return half4(half3(1, .4508, .1119) * a, 0); // #ffb35e
                #elif defined(_ENKAZ)
                    half4 x = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, float2(i.u.x, -i.u.y) * .5 + .5); float da = x.a * .62 * smoothstep(0, .10, i.b.x) * pow(max(0, 1 - i.b.x), 1.15) * i.b.w; float3 dr = lerp(.010, lerp(dot(_HaritaGok, .33), _HaritaGok, .35) * float3(.27, .26, .25), saturate(i.b.x * .75 + x.r * .2 - .06));
                    return lerp(half4(dr * da, da), half4(float3(1, .25, .05) * .42 * exp(-r * r * 5) * i.b.z * smoothstep(1, .6, r), 0), i.b.y);
                #else
                    float f = i.b.x; float2 k = i.u * 2.1 + i.b.z * 19;
                    if (i.b.y > .5) { float q = n(float2(k.x * 1.4, k.y - _HaritaZaman * 3.4)) * .65 + n(float2(k.x * 3.1, k.y * 2 - _HaritaZaman * 5)) * .35, a = (1 - smoothstep(.15, .95, r + (q - .5) * .9)) * (1 - f) * smoothstep(0, .12, f); return half4(lerp(float3(1.5, .34, .05), float3(2.2, 1.25, .38), smoothstep(.35, .9, a)) * a * .8, a * .25); }
                    float q = n(k) * .6 + n(k * 2.3 + f * 2) * .4, a = (1 - smoothstep(.25, 1, r + (q - .5) * .75)) * smoothstep(0, .07, f) * (1 - smoothstep(.45, 1, f)) * .52; float3 c = lerp(float3(.030, .027, .025), min(unity_FogColor.rgb, 1) * float3(.36, .33, .30), smoothstep(.05, .8, f)) * (.75 + .5 * q) + float3(.7, .22, .04) * (1 - smoothstep(0, .07, f)) * .6; return half4(c * a, a);
                #endif
            }
            ENDHLSL
        }
    }
}
