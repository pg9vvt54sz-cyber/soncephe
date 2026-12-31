Shader "Rehine/Gok"
{
    // Gündüz bulutlu gök dokusu, gece ay ve yıldızlar; _Gunduz ikisi arasında geçer
    Properties { _MainTex ("Gök", 2D) = "gray" {} _Gunduz ("Gündüz", Range(0,1)) = 1 _Ay ("Ay yönü", Vector) = (0.3,0.5,0.8,0) }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Pass
        {
            Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex V
            #pragma fragment F
            #include "Ortak.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST; float4 _Ay; half _Gunduz; CBUFFER_END
            struct A { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            A V(float4 p : POSITION) { A o; o.p = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            float R(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            half4 F(A i) : SV_Target
            {
                float3 d = normalize(i.d); float2 uv = float2(atan2(d.x, d.z) * 0.15915494 + 0.5, asin(clamp(d.y, -1, 1)) * 0.31830989 + 0.5); half3 t = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).rgb; half g = dot(t, half3(0.3h, 0.6h, 0.1h));
                half3 gun = t * half3(1.0h, 0.95h, 0.86h); half3 gece = half3(0.006h, 0.010h, 0.020h) + half3(0.030h, 0.040h, 0.062h) * g * g;
                float3 h = d * 190; float3 c = floor(h); float y = R(c); half yil = step(0.9972, y) * saturate(1 - length(frac(h) - 0.5) * 2.2) * saturate(d.y * 4) * (1 - smoothstep(0.35, 0.7, g)); gece += yil * half3(0.8h, 0.85h, 1.0h) * (0.4h + 0.6h * R(c + 7));
                float m = dot(d, normalize(_Ay.xyz)); gece += smoothstep(0.99955, 0.99972, m) * half3(0.75h, 0.80h, 0.85h) + pow(saturate(m), 180) * half3(0.05h, 0.06h, 0.08h);
                half3 r = lerp(gece, gun, _Gunduz); half u = saturate(1 - abs(d.y) * 5); return half4(lerp(r, _RSis.rgb, u * u * 0.85h + step(d.y, 0) * 0.15h), 1);
            }
            ENDHLSL
        }
    }
}
