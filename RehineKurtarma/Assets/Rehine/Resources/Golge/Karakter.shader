Shader "Rehine/Karakter"
{
    // Askerler, silahlar, zırhlı araç
    Properties { _MainTex ("Renk", 2D) = "white" {} [Normal] _NormalMap ("Normal", 2D) = "bump" {} _MP ("Metal/Pürüz", 2D) = "black" {} _MPVar ("Metal haritası var", Float) = 0 _Isi ("Gece görüşü parlaması", Range(0,1)) = 0 _Renk ("Çarpan", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        HLSLINCLUDE
        #include "Ortak.hlsl"
        TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex); TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap); TEXTURE2D(_MP); SAMPLER(sampler_MP);
        CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; half4 _Renk; half _MPVar; half _Isi; CBUFFER_END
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
            struct G { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct A { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; half3 n : TEXCOORD2; };
            A V(G i) { A o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; return o; }
            half4 F(A i) : SV_Target
            {
                half3 al = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb * _Renk.rgb; half3 n = RNormal(normalize(i.n), i.w, i.uv, UnpackNormal(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, i.uv))); half2 mp = lerp(half2(0, 0.78h), SAMPLE_TEXTURE2D(_MP, sampler_MP, i.uv).rg, _MPVar);
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); half nl = saturate(dot(n, l.direction)); half3 v = normalize(_WorldSpaceCameraPos - i.w); half g = 1 - mp.y, us = exp2(1 + g * 8); half3 f0 = lerp(half3(0.04h, 0.04h, 0.04h), al, mp.x); half3 dif = al * (1 - mp.x * 0.75h);
                half3 s = f0 * (pow(saturate(dot(n, normalize(l.direction + v))), us) * (us * 0.08h + 0.2h)); half3 or_ = ROrtam(n, 1), yan = ROrtam(reflect(-v, n), 1) * (f0 + pow(1 - saturate(dot(n, v)), 4) * 0.18h * g);
                half3 c = dif * (or_ + l.color * (nl * l.shadowAttenuation) + REk(i.w, n)) + s * l.color * (nl * l.shadowAttenuation) + yan * (0.6h + g); c += _Isi * (0.10h + 0.22h * pow(1 - saturate(dot(n, v)), 2));
                return half4(RSisle(c, i.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode" = "ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0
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
