// SON CEPHE – öldürme ve isabet efekti (web: efekt50.js VS, FS). a = yer, dönüş; b = en, boy, duruş, atlas gözü; c = iç renk, saydamlık; d = kenar rengi, yarım çizim. Dört atlas sayfası tek çizimdedir.
Shader "SonCephe/DesenEfekti"
{
    Properties
    {
        [NoScaleOffset] _A0("Sayfa 0", 2D) = "black" {}
        [NoScaleOffset] _A1("Sayfa 1", 2D) = "black" {}
        [NoScaleOffset] _A2("Sayfa 2", 2D) = "black" {}
        [NoScaleOffset] _A3("Sayfa 3", 2D) = "black" {}
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+7" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Name "Efekt"
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Assets/SonCephe/Art/Shaders/SC_Efekt.hlsl"
            TEXTURE2D(_A0); TEXTURE2D(_A1); TEXTURE2D(_A2); TEXTURE2D(_A3); SAMPLER(sampler_A0);
            CBUFFER_START(UnityPerMaterial)
                float _Zaman;
            CBUFFER_END
            struct Ara { float4 yer : SV_POSITION; float4 uv : TEXCOORD0; half4 a : TEXCOORD1; half4 b : TEXCOORD2; };
            Ara vert(EfGiris i)
            {
                Ara o; float2 q = i.k.xy; float g = fmod(i.b.w, 64), sy = floor(i.b.w / 64 + .001), c = cos(i.a.w), s = sin(i.a.w);
                float2 u = (float2(fmod(g, 8), floor(g / 8 + .001)) + float2(q.x + .5, .5 - q.y) * .98 + .01) / 8; o.uv = float4(u.x, 1 - u.y, sy, q.x); o.a = i.c; o.b = i.d;
                q *= i.b.xy; q = float2(q.x * c + q.y * s, q.y * c - q.x * s);
                if (i.b.z > 1.5) o.yer = TransformWorldToHClip(i.a.xyz + normalize(float3(EF_SAG.x, 1e-5, EF_SAG.z)) * q.x + float3(0, q.y, 0));   // dik duran
                else if (i.b.z > .5) o.yer = TransformWorldToHClip(i.a.xyz + float3(-q.x, 0, -q.y));   // yerde yatan (web x'i ters)
                else o.yer = efBak(i.a.xyz, q);
                return o;
            }
            half4 frag(Ara i) : SV_Target
            {
                if (i.b.w > .5) clip(i.b.w > 1.5 ? i.uv.w : -i.uv.w);
                float2 dx = ddx(i.uv.xy), dy = ddy(i.uv.xy); half v;
                if (i.uv.z < .5) v = SAMPLE_TEXTURE2D_GRAD(_A0, sampler_A0, i.uv.xy, dx, dy).r; else if (i.uv.z < 1.5) v = SAMPLE_TEXTURE2D_GRAD(_A1, sampler_A0, i.uv.xy, dx, dy).r;
                else if (i.uv.z < 2.5) v = SAMPLE_TEXTURE2D_GRAD(_A2, sampler_A0, i.uv.xy, dx, dy).r; else v = SAMPLE_TEXTURE2D_GRAD(_A3, sampler_A0, i.uv.xy, dx, dy).r;
                half a = smoothstep(.03, .50, v) * i.a.a; clip(a - .01); half3 c = lerp(i.b.rgb, i.a.rgb, smoothstep(.55, .92, v)); c += i.a.rgb * smoothstep(.75, 1, v) * .35; return half4(c * a, a * .86);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
