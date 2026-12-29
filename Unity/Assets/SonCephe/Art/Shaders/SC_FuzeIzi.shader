// SON CEPHE – uçan füzenin duman izi (web: fuzeatar52.js IZV, IZF): kameraya dönük, büyüyen ve sönen şerit. a = yer, başlangıç (eksi: boş); b = uçuş yönü, kenar (-1, 1).
Shader "SonCephe/FuzeIzi"
{
    Properties
    {
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+4" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float4 v : TEXCOORD0; };
            Ara vert(EfGiris i)
            {
                Ara o; float y = _Zaman - i.a.w; float3 p = i.a.xyz, k = normalize(cross(i.b.xyz, _WorldSpaceCameraPos - p) + 1e-5); p += k * i.b.w * (.10 + .62 * (1 - exp(-y * 1.7))); p.y += y * .22;
                o.v = float4(i.a.x + i.a.y + i.a.z, i.b.w, y, (i.a.w < 0 ? 0 : 1 - smoothstep(.35, 2.3, y)) * smoothstep(2, 10, distance(_WorldSpaceCameraPos, p))); o.yer = TransformWorldToHClip(p); return o;
            }
            float h2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float gu(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + 1), f.x), f.y); }
            half4 frag(Ara i) : SV_Target
            {
                float4 v = i.v; float n = gu(float2(v.x * 1.1, v.y * 1.6 - v.z)) * .6 + gu(float2(v.x * 3.1, v.y * 3)) * .4, e = 1 - v.y * v.y, a = smoothstep(.12, .75, e * (.35 + n)) * v.w * .66; clip(a - .01);
                return half4(lerp(half3(.52, .50, .47), half3(.86, .84, .80), n) + half3(.9, .42, .1) * exp(-v.z * 16), a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
