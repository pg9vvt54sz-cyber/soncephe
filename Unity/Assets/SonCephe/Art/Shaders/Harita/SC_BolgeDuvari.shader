// SON CEPHE – daralan bölgenin yarı saydam duvarı (bolgeciz.js). Renk web'de ton eşlemeden geçmez: tersiyle yazılır.
Shader "SonCephe/BolgeDuvari"
{
    Properties { _Uz("Görüş uzaklığı", Float) = 300 }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+5" "RenderPipeline" = "UniversalPipeline" }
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
                float _Uz;
            CBUFFER_END
            struct G { float4 yer : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID }; struct A { float4 cs : SV_POSITION; float3 w : TEXCOORD0; float y : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            A vert(G i) { A o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.w = TransformObjectToWorld(i.yer.xyz); o.cs = TransformWorldToHClip(o.w); o.y = i.uv.y; return o; }
            half4 frag(A i) : SV_Target
            {
                float d = distance(i.w, GetCameraPositionWS()), s = .5 + .5 * sin(i.w.y * .9 - _HaritaZaman * 1.6), a = (.34 - .22 * i.y) * (.75 + .25 * s) * (1 - smoothstep(_Uz * .45, _Uz * .95, d)) * (1 - smoothstep(.72, 1, i.y));
                a += .35 * exp(-i.w.y * 1.4) * (1 - smoothstep(_Uz * .4, _Uz * .9, d)); return half4(HTonTersi(HDogrusal(float3(.24, .62, 1))), saturate(a));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
