// SON CEPHE – yardım sandığının göğe yükselen kırmızı dumanı (drop.js DVS/DFS): 110 bulut, tek çizim; uv köşe, uv1 aR
Shader "SonCephe/SurusDuman"
{
    Properties
    {
        _Atlas("Atlas (11. göz bulut)", 2D) = "white" {}
        _Saat("Saat", Float) = 0
        _Guc("Güç", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Atlas_ST; float _Saat, _Guc;
            CBUFFER_END
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            struct G { float3 p : POSITION; float2 uv : TEXCOORD0; float3 r : TEXCOORD1; };
            struct A { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; float3 k : TEXCOORD1; };
            A vert(G i)
            {
                A o; float3 R = i.r; float Z = _Saat, y = frac(R.x + Z * (.034 + .006 * R.y)), a = R.y * 6.2832 + y * 5; float3 p = float3(cos(a), 0, sin(a)) * (.12 + y * 5) * (.3 + R.z);
                p.x += y * y * 16 + sin(y * 9 - Z * .35) * y * 1.6; p.z += cos(y * 7 - Z * .28) * y * 1.8; p.y = 1.05 + y * 78; p.x = -p.x; // web x'i Unity'de ters
                float3 m = TransformWorldToView(TransformObjectToWorld(p)); float d = -m.z, b = (1.2 + pow(y, .8) * 15) * (.75 + .5 * R.z), q = R.x * 40 + Z * (.10 + R.z * .12) * (R.y > .5 ? 1 : -1), s = sin(q), c = cos(q); float2 e = i.uv - .5;
                m.xy += float2(e.x * c - e.y * s, e.x * s + e.y * c) * b; o.k = float3(smoothstep(0, .03, y) * pow(1 - y, 1.1) * smoothstep(1.2, 9, d) * _Guc, R.z, y); o.uv = i.uv; o.cs = TransformWViewToHClip(m); return o;
            }
            half Bulut(float2 u) { return SAMPLE_TEXTURE2D_LOD(_Atlas, sampler_Atlas, (float2(3, 1) + .02 + frac(u) * .96) * .25, 0).a; }
            half4 frag(A i) : SV_Target
            {
                float t = Bulut(i.uv), e = Bulut(i.uv * .55 + float2(i.k.y * .4, .1 + i.k.z * .25)), a = smoothstep(.12, 1, t * (.45 + .75 * e)) * i.k.x * .62; clip(a - .006); float2 q = i.uv * 2 - 1;
                float g = saturate(.5 + .32 * q.y + .5 * (e - .6) + (i.k.y - .5) * .5); half3 c = lerp(half3(.23, .004, .006), half3(.86, .055, .035), g); c = lerp(c, half3(.92, .22, .17), i.k.z * .45); return half4(c, a);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
