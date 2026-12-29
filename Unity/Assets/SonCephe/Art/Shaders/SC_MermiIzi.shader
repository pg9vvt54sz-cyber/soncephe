// SON CEPHE – uçan mermi izi (web: ates.js IV, IF): parlak çekirdek 520 m/sn gider, arkasında sönen ince iz. a = başlangıç yeri ve anı; b = bitiş, uzunluk; c = renk.
Shader "SonCephe/MermiIzi"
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
            struct Ara { float4 yer : SV_POSITION; float4 v : TEXCOORD0; half3 c : TEXCOORD1; };
            Ara vert(EfGiris i)
            {
                Ara o; float t = _Zaman - i.a.w, L = i.b.w; o.v = float4(i.k.x * 2, i.uv.y * L, L, t); o.c = i.c.rgb; o.yer = EF_YOK; if (t < 0 || t > L / 520.0 + .10) return o;
                float3 p = lerp(i.a.xyz, i.b.xyz, i.uv.y), d = normalize(i.b.xyz - i.a.xyz), g = p - _WorldSpaceCameraPos; float u = length(g); float3 s = cross(d, g); float sl = length(s); s = sl > 1e-4 ? s / sl : 0;
                o.yer = TransformWorldToHClip(p + s * i.k.x * 2 * clamp(u * .0021, .012, .16)); return o;
            }
            half4 frag(Ara i) : SV_Target
            {
                float vL = i.v.z, h = i.v.w * 520.0, b = min(11, vL * .5), g = h - i.v.y; clip(g); float k = 1 - abs(i.v.x), oo = h > vL ? max(0, 1 - (h - vL) / b) : 1, m = (1 - smoothstep(0, b, g)) * oo, iz = .34 * k * max(0, 1 - g / 52.0) * smoothstep(0, 2, i.v.y), a = m * pow(max(k, 1e-4), .8) + iz; clip(a - .008);
                half3 c = lerp(i.c, half3(1, .97, .88), smoothstep(.45, 1, k) * m * .85); return half4(lerp(half3(.86, .84, .80), c, saturate(m * 1.6)), min(1, a));
            }
            ENDHLSL
        }
    }
    Fallback Off
}
