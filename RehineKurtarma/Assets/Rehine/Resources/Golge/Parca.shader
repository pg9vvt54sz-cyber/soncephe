Shader "Rehine/Parca"
{
    // Duman, alev, mermi izi, kan, kurtarma alanı
    Properties { _MainTex ("Doku", 2D) = "white" {} _Src ("Src", Float) = 5 _Dst ("Dst", Float) = 10 _Isikli ("Ortam ışığı alır", Float) = 0 _Sis ("Sis alır", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Ileri" Tags { "LightMode" = "UniversalForward" } Blend [_Src] [_Dst] ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            #include "Ortak.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; float _Src; float _Dst; half _Isikli; half _Sis; CBUFFER_END
            struct G { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct A { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; half4 c : COLOR; };
            A V(G i) { A o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.uv = i.uv; o.c = i.c; return o; }
            half4 F(A i) : SV_Target
            {
                half4 t = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.c; half3 k = _RGok.rgb * 0.8h + _MainLightColor.rgb * 0.35h + REk(i.w, half3(0, 1, 0)) * 0.8h; t.rgb *= lerp(half3(1, 1, 1), k, _Isikli);
                if (_Dst > 5) t.rgb = lerp(t.rgb, RSisle(t.rgb, i.w), _Sis); return t;
            }
            ENDHLSL
        }
    }
}
