// SON CEPHE – yardım sandığından göğe yükselen kırmızı duman (web: drop.js DVS, DFS): 110 yumuşak bulut tek çizimdir. a = sandığın yeri, güç; d = bulutun rastgeleleri.
Shader "SonCephe/YardimDumani"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Bulut", 2D) = "white" {}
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
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; float3 v : TEXCOORD1; };
            Ara vert(EfGiris i)
            {
                Ara o; float3 R = i.d.xyz; float Z = _Zaman, y = frac(R.x + Z * (.034 + .006 * R.y)), a = R.y * 6.2832 + y * 5; o.uv = i.uv; o.v = float3(0, R.z, y); o.yer = EF_YOK; if (i.a.w <= .002) return o;
                float3 p = float3(cos(a), 0, sin(a)) * (.12 + y * 5) * (.3 + R.z); p.x += y * y * 16 + sin(y * 9 - Z * .35) * y * 1.6; p.z += cos(y * 7 - Z * .28) * y * 1.8; p.y = 1.05 + y * 78; p.x = -p.x; p += i.a.xyz;   // web x ekseni ters
                float d = -TransformWorldToView(p).z, b = (1.2 + pow(y, .8) * 15) * (.75 + .5 * R.z), q = R.x * 40 + Z * (.10 + R.z * .12) * (R.y > .5 ? 1 : -1), c = cos(q), s = sin(q);
                o.v.x = smoothstep(0, .03, y) * pow(1 - y, 1.1) * smoothstep(1.2, 9, d) * i.a.w; o.yer = efBak(p, float2(c * i.k.x - s * i.k.y, s * i.k.x + c * i.k.y) * b); return o;
            }
            half4 frag(Ara i) : SV_Target
            {
                half t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a, e = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv * .55 + float2(i.v.y * .4, .1 + i.v.z * .25)).a, a = smoothstep(.12, 1, t * (.45 + .75 * e)) * i.v.x * .62; clip(a - .006);
                half g = saturate(.5 + .32 * (i.uv.y * 2 - 1) + .5 * (e - .6) + (i.v.y - .5) * .5); half3 c = lerp(half3(.23, .004, .006), half3(.86, .055, .035), g); return half4(lerp(c, half3(.92, .22, .17), i.v.z * .45), a);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
