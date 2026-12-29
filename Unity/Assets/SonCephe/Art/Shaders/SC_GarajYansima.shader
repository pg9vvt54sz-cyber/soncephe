// SON CEPHE – garajın parlak zemini (web/profilsalon.js yan): karakterin, öndeki aracın ve silahların zemin altından çekilen küçük görüntüsü dikey yayılarak okunur.
Shader "SonCephe/GarajYansima"
{
    Properties { _BaseMap("Ayna görüntüsü", 2D) = "black" {} _Pencere("x, y, en, ufkun altı (tasarım pikseli)", Vector) = (0,0,1815,608) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-90" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Yansima"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST, _Pencere;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Ara { float4 cs : SV_POSITION; float3 p : TEXCOORD0; };
            // ağın köşeleri garajın kendi uzayındadır (Unity ekseni); web x'i ters işaretlidir
            Ara vert(float4 yer : POSITION) { Ara o; o.p = float3(-yer.x, yer.yz); o.cs = TransformObjectToHClip(yer.xyz); return o; }
            half4 frag(Ara i) : SV_Target
            {
                float D = -i.p.z; float2 u = float2((907.5 + 1510 * i.p.x / D - _Pencere.x) / _Pencere.z, 1510 * 1.36 / D / _Pencere.w); u.x += sin(i.p.z * 61 + sin(i.p.x * 9) * 2) * .0012; half4 c = 0; half t = 0;
                [unroll] for (int k = -4; k <= 4; k++) { float f = k; half w = exp(-f * f * .10); float2 q = u + float2(f * .0007, f * .017); c += SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, clamp(q, .004, .996), 0) * w * step(0, q.y); t += w; }
                c /= t; half g = lerp(.20, .46, smoothstep(2.8, 7.6, D)) * (1 - smoothstep(.9, 1, u.y)) * smoothstep(0, .01, u.x) * (1 - smoothstep(.99, 1, u.x)); return half4(c.rgb * g, c.a * g * .75);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
