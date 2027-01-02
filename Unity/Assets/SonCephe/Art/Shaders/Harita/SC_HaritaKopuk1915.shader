// SON CEPHE – savaş gemilerinin dümen suyu, baş dalgası ve borda köpüğü (gemi1915.js kopukKur). uv0: x yandan −1…1, y yaş (0 yeni, 1 sönmüş), z yoğunluk, w > 0,5 ise orta çalkantı.
// Köşeler dünya koordinatındadır. Web gölgelendiricisi <colorspace_fragment> ile yazar (ton eşlemesi yok): HTonTersi(c).
Shader "SonCephe/HaritaKopuk1915"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Name "Kopuk" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Offset -2, -12 Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            float3 _Kopuk15;
            struct G { float4 yer : POSITION; float4 f : TEXCOORD0; }; struct A { float4 cs : SV_POSITION; float4 f : TEXCOORD0; float3 w : TEXCOORD1; };
            A vert(G i) { A o; o.f = i.f; o.w = HWeb(i.yer.xyz); o.cs = mul(UNITY_MATRIX_VP, float4(i.yer.xyz, 1)); return o; }
            float h(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float n(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h(i), h(i + float2(1, 0)), f.x), lerp(h(i + float2(0, 1)), h(i + 1), f.x), f.y); }
            half4 frag(A i) : SV_Target
            {
                float t = fmod(_HaritaZaman, 1000), d = length(HWeb(_WorldSpaceCameraPos) - i.w), k = n(i.w.xz * .55 + t * .10) * .5 + n(i.w.xz * 1.7 - t * .16) * .32 + n(i.w.xz * 4.3 + t * .2) * .18;
                float ke = 1 - abs(i.f.x) /* kenarda 0 */, e = smoothstep(0, .35, ke), yog = i.f.z * (1 - i.f.y), ic = i.f.w > .5 ? lerp(1, .55 + .45 * smoothstep(0, .6, abs(i.f.x)), .8) : 1, a = smoothstep(.72 - .55 * yog, .95 - .35 * yog, k + .18 * ke) * e * yog * ic;
                a *= 1 - smoothstep(260, 620, d); clip(a - .01); return half4(HTonTersi(_Kopuk15 * (.82 + .3 * k)), min(.92, a * 1.15));
            }
            ENDHLSL
        }
    }
}
