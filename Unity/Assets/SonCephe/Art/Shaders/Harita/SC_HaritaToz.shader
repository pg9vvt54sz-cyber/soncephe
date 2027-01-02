// SON CEPHE – havadaki toz zerreleri ve yerde sürüklenen toz bulutları (gok52.js toz) ile çamurdaki ayak izi (_AYAK, ayakizi126.js çamur kipi): dibine su dolar, kenara itilen çamur ışık alır; karışım One, SrcAlpha.
Shader "SonCephe/HaritaToz"
{
    Properties { [NoScaleOffset] _BaseMap("Ayak kabartması", 2D) = "gray" {} _Kum("Toz rengi", Color) = (.8,.7,.57,1) [HideInInspector] _Kaynak("", Float) = 5 [HideInInspector] _Hedef("", Float) = 10 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Name "Toz" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend [_Kaynak] [_Hedef] Offset -2, -4
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _ _AYAK
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial) float4 _Kum; float _Kaynak, _Hedef; CBUFFER_END
            #ifdef INSTANCING_ON
                UNITY_INSTANCING_BUFFER_START(Ornek)
                    #if defined(_AYAK)
                        UNITY_DEFINE_INSTANCED_PROP(float4, _IzEgim)
                    #else
                        UNITY_DEFINE_INSTANCED_PROP(float4, _OrnekRenk)
                        UNITY_DEFINE_INSTANCED_PROP(float4, _Rast)
                    #endif
                UNITY_INSTANCING_BUFFER_END(Ornek)
                #define ORNEK(a) UNITY_ACCESS_INSTANCED_PROP(Ornek, a)
            #else
                float4 _IzEgim, _OrnekRenk, _Rast;
                #define ORNEK(a) a
            #endif
            struct G { float4 yer : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float4 u : TEXCOORD0; float2 b : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(G i)
            {
                A o = (A)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); float t = _HaritaZaman;
                #if defined(_AYAK)
                    float4 q = ORNEK(_IzEgim); float y = sign(q.w); float3x3 m = (float3x3)GetObjectToWorldMatrix(); float3 k = GetObjectToWorldMatrix()._m03_m13_m23, w = mul(m, float3(i.yer.x * .150, 0, i.yer.z * .262)), g = _MainLightPosition.xyz; g.xz /= max(1e-3, length(g.xz)); float2 L = float2(dot(g, m._m00_m10_m20), dot(g, m._m02_m12_m22));
                    k += float3(w.x, dot(w.xz, q.xy) + .022, w.z); o.u = float4(float2(-i.yer.x * y, i.yer.z) * .5 + .5, -L.x * y, L.y); float3 v = mul(UNITY_MATRIX_V, float4(k, 1)).xyz; float u = t - q.z; u += u < 0 ? 3600 : 0; o.b.x = abs(q.w) * (1 - smoothstep(140, 180, u)) * (1 - smoothstep(38, 70, -v.z)); o.cs = mul(UNITY_MATRIX_P, float4(v, 1));
                #else
                    float4 P = ORNEK(_OrnekRenk), R = ORNEK(_Rast); float2 b; float3 v; o.u.xy = i.yer.xy; o.b.y = R.w; float a;
                    if (R.w < .5) { float3 C = HWeb(_WorldSpaceCameraPos), p = P.xyz * 22 + float3(t * (.35 + R.x * .5), sin(t * .4 + R.y * 30) * .5 - t * .05 * R.z, t * .22 * (R.y - .3)); p -= C - 11; p = p - 22 * floor(p / 22) - 11 + C; v = mul(UNITY_MATRIX_V, float4(HWeb(p), 1)).xyz; float z = -v.z; b = (.006 + .010 * R.x) * (1 + z * .03); a = smoothstep(.6, 2, z) * smoothstep(11, 7, z) * (.35 + .65 * pow(.5 + .5 * sin(t * (1 + R.y * 2) + R.x * 40), 2)) * .75; }
                    else { float y = t - P.w, k = y / (9 + R.x * 5); if (k > 1 || k < 0 || P.w < 0) { o.cs = float4(2, 2, 2, 1); return o; } b.x = 2.6 + R.x * 2.4 + y * .55; b.y = b.x * .42; float3 p = P.xyz + float3(y * (1.7 + R.y), b.y * .62 + y * .04, y * (R.z - .4) * .8); v = mul(UNITY_MATRIX_V, float4(HWeb(p), 1)).xyz; a = smoothstep(0, .22, k) * smoothstep(1, .55, k) * .30 * smoothstep(3, 11, -v.z) * smoothstep(95, 60, -v.z); }
                    v.xy += i.yer.xy * b; o.b.x = a; o.cs = mul(UNITY_MATRIX_P, float4(v, 1));
                #endif
                return o;
            }
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + 1), f.x), f.y); }
            half4 frag(A i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float A0 = i.b.x; clip(A0 - .004);
                #if defined(_AYAK)
                    float2 u = i.u.xy, e = i.u.zw * float2(.055, .028); float h = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, u).r - .502, k = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, u + e).r - SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, u - e).r; float2 b = smoothstep(0, .07, u) * smoothstep(0, .07, 1 - u);
                    const float3 uS = float3(.15, .165, .21), uR = float3(.17, .10, .055), Z = float3(.27, .24, .20); // dipteki suda gök · ışık alan kenar · çamurun ekrandaki ortalama rengi
                    float d = A0 * b.x * b.y, su = smoothstep(.13, .24, -h) * d, r = smoothstep(.03, .17, h) * d, g = lerp(1, .16, smoothstep(0, .14, -h) * d); float3 c = uS * su * (.62 + .38 * u.y) + uR * r * clamp(.62 - k * 2.6, .25, 1.25); g *= 1 - .35 * r;
                    // web ekran (sRGB) değerleriyle karıştırır: c + g × zemin. Burada aynı sonucu ortalama çamur renginde (Z) veren doğrusal çarpan ve ek bulunur
                    float3 z = HTonTersi(HDogrusal(Z)), y = HTonTersi(HDogrusal(c + g * Z)); float gd = HTonTersi(HDogrusal(g * Z)).g / z.g; return half4(max(0, y - gd * z), gd);
                #else
                    float r = length(i.u.xy), a; if (i.b.y < .5) a = smoothstep(1, .2, r) * A0; else { float n = gu(i.u.xy * 2.3 + i.b.y * 19 + _HaritaZaman * .05) * .65 + gu(i.u.xy * 5.1 - i.b.y * 7) * .35; a = smoothstep(1, .15, r + (n - .5) * .5) * A0 * (.45 + .8 * n) * smoothstep(-.62, -.12, i.u.y); }
                    return half4(HTonTersi(i.b.y < .5 ? float3(1, .8796, .6445) : _Kum.rgb), a); // #fff1d2
                #endif
            }
            ENDHLSL
        }
    }
}
