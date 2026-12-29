// SON CEPHE – karargâhın enerji kubbesi (kale56ui.js kubbeKur). Altıgenler küreden düzleme açı koruyan izdüşümle çizilir. Renk web'de ton eşlemeden geçmez: tersiyle yazılır.
Shader "SonCephe/Kalkan"
{
    Properties { _Uz("Görüş uzaklığı", Float) = 300 _K("Kalkış 0-1", Float) = 0 _Uy("Uyarı", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+6" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "Forward" Tags { "LightMode" = "UniversalForward" } Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Uz, _K, _Uy;
            CBUFFER_END
            struct G { float4 yer : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(G i) { A o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.n = i.yer.xyz; o.w = TransformObjectToWorld(i.yer.xyz); o.cs = TransformWorldToHClip(o.w); return o; }
            half4 frag(A i) : SV_Target
            {
                float t = _HaritaZaman; float3 N = normalize(i.n), b = GetCameraPositionWS() - i.w; float d = length(b), f = 1 - abs(dot(N, b / d)); float2 p = N.xz / (1 + N.y) * 16; const float2 s = float2(1, 1.7320508);
                float4 h = float4(floor(p / s) + .5, floor((p - float2(.5, 1)) / s) + .5), g = float4(p - h.xy * s, p - (h.zw + .5) * s); float2 q = dot(g.xy, g.xy) < dot(g.zw, g.zw) ? g.xy : g.zw, c = p - q, aq = abs(q); float e = .5 - max(dot(aq, s * .5), aq.x);
                float r = frac(sin(dot(c, float2(12.9898, 78.233))) * 43758.5453), kal = smoothstep(_K * 1.25 - .22, _K * 1.25 + 1e-4, r * .55 + (1 - N.y) * .45 + .02); if (_K > .001) clip(kal - .01);
                float y = saturate(d / _Uz), ka = .035 + y * .05, cz = 1 - smoothstep(0, ka, e), don = .5 + .5 * sin(t * 1.3 + r * 6.283), dal = exp(-22 * abs(frac(N.y * .8 - t * .07) - .5)), yer = exp(-max(0, N.y) * 26);
                float a = .045 + .10 * pow(f, 2) + .30 * pow(f, 6) + cz * (.21 + .16 * don) * (1 - .5 * y) + dal * .12 + yer * .32; a *= lerp(1, .62 + .38 * sin(t * 9), _Uy) * (1 - smoothstep(.72, .98, y)) * smoothstep(1.2, 5, d);
                float3 col = lerp(float3(.20, .58, 1), float3(.70, .93, 1), saturate(cz * .55 + yer * .5 + dal * .3 + pow(f, 5) * .4)); col = lerp(col, float3(1, .62, .25), _Uy * .55);
                if (_K > .001) { float kn = 1 - smoothstep(0, .5, kal); col = lerp(col, 1, kn); a = min(1, a * (1 + 2.2 * kn)) * kal; }
                return half4(HTonTersi(HDogrusal(col)), min(a, .85));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
