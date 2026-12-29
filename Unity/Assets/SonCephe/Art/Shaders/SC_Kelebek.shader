// SON CEPHE – kristal kelebek sürüsü (web: kelebek.js VS, FS): kanat çırpma gölgelendiricide. a = yer, boy (eksi: dik duran); b = yön, evre, çırpma hızı, saydamlık. k.z: -1 sol kanat, 1 sağ, 0 gövde.
Shader "SonCephe/Kelebek"
{
    Properties
    {
        [NoScaleOffset] _BaseMap("Kanat", 2D) = "white" {}
        _Zaman("Zaman (sn)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+7" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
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
            struct Ara { float4 yer : SV_POSITION; float2 uv : TEXCOORD0; half2 v : TEXCOORD1; };
            Ara vert(EfGiris i)
            {
                Ara o; float B = abs(i.a.w); o.uv = i.uv; o.v = half2(i.b.w, 1); o.yer = EF_YOK; if (B < .0005 || i.b.w < .01) return o;
                float k = .25 + 1.05 * (.5 + .5 * sin(_Zaman * i.b.z + i.b.y * 6.2832)), c = cos(k), s = sin(k); float3 p = float3(i.k.xy, 0); if (i.k.z != 0) p = float3(p.x * c, p.y, abs(p.x) * s); o.v.y = .82 + .4 * s;
                float e = i.a.w < 0 ? -.12 : -.95, ce = cos(e), se = sin(e); p = float3(p.x, p.y * ce - p.z * se, p.y * se + p.z * ce); float a = cos(i.b.x), b = sin(i.b.x); p = float3(p.x * a + p.z * b, p.y, -p.x * b + p.z * a);
                o.yer = TransformWorldToHClip(i.a.xyz + float3(-p.x, p.yz) * B); return o;
            }
            half4 frag(Ara i) : SV_Target { half4 d = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); clip(d.a - .3); return half4(d.rgb * i.v.y, d.a * i.v.x); }
            ENDHLSL
        }
    }
    Fallback Off
}
