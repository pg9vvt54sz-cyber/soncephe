Shader "Rehine/Yuzey"
{
    // Harita ve helikopter: döşeme dokusu x köşe rengi (is, toz) x köşeye pişmiş gölge (alfa)
    Properties { _MainTex ("Renk", 2D) = "white" {} [Normal] _NormalMap ("Normal", 2D) = "bump" {} _Parlak ("Parlaklık", Range(0,1)) = 0.12 _Guc ("Normal gücü", Range(0,2)) = 1 }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        HLSLINCLUDE
        #include "Ortak.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
        CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; half _Parlak; half _Guc; CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            struct G { float4 p : POSITION; float3 n : NORMAL; half4 c : COLOR; float2 uv : TEXCOORD0; };
            struct A { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; half3 n : TEXCOORD2; half4 c : COLOR; };
            A V(G i) { A o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; o.c = half4(i.c.rgb * 2, i.c.a); return o; }
            half4 F(A i) : SV_Target
            {
                half3 al = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb * i.c.rgb; half3 t = UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, i.uv)); t.xy *= _Guc; half3 n0 = normalize(i.n), n = RNormal(n0, i.w, i.uv, t);
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half nl = saturate(dot(n, l.direction)) * step(0, dot(n0, l.direction)); half3 v = normalize(_WorldSpaceCameraPos - i.w); half s = pow(saturate(dot(n, normalize(l.direction + v))), 24) * _Parlak;
                half ao = 0.52h + 0.48h * i.c.a; half3 c = al * (ROrtam(n, ao) + l.color * (nl * l.shadowAttenuation) + REk(i.w, n) * (0.5h + 0.5h * i.c.a)) + l.color * (s * nl * l.shadowAttenuation);
                return half4(RSisle(c, i.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode" = "ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            struct G { float4 p : POSITION; float3 n : NORMAL; };
            GolgeV V(G i) { GolgeV o; o.p = GolgeYer(i.p.xyz, i.n); return o; }
            half4 F(GolgeV i) : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "Derinlik" Tags { "LightMode" = "DepthOnly" } ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            float4 V(float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 F(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
