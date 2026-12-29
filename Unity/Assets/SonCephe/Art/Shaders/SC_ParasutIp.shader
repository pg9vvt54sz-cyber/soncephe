// SON CEPHE – paraşüt ipleri: web'de çizgi (LineSegments); Unity'de aynı uçlardan kameraya dönük, ekranda en az bir piksel kalınlığında şerit.
Shader "SonCephe/ParasutIp"
{
    Properties
    {
        _BaseMap("Dikiş dokusu", 2D) = "white" {}
        [NoScaleOffset] _Desen("Kanat deseni", 2D) = "white" {}
        _Kenar("Kenar rengi", Vector) = (0,0,0,0)
        _IpRenk("İp rengi", Vector) = (0.017,0.019,0.023,0.5)
        _Ruf("Pürüz", Float) = 0.82
        [HideInInspector] _PT("Saat", Float) = 0
        [HideInInspector] _PAc("Açılma", Float) = 1
        [HideInInspector] _PSol("Sol fren", Float) = 0
        [HideInInspector] _PSag("Sağ fren", Float) = 0
        [HideInInspector] _PKap("Kapanma", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Ip"
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Assets/SonCephe/Art/Shaders/SC_ParasutOrtak.hlsl"
            struct Giris { float4 yer : POSITION; float4 kn : TEXCOORD1; float4 oteki : TEXCOORD2; float4 kno : TEXCOORD3; };
            struct Ara { float4 cs : SV_POSITION; half sis : TEXCOORD0; };
            Ara vert(Giris i)
            {
                Ara o; float4 a = TransformObjectToHClip(Ters(Bicim(Ters(i.yer.xyz), i.kn.xyz))), b = TransformObjectToHClip(Ters(Bicim(i.oteki.xyz, i.kno.xyz)));
                // uç kameranın arkasındaysa ip, yakın düzlemde kesilir
                float yk = 1e-3; if (a.w < yk && b.w > yk) a = lerp(a, b, (yk - a.w) / (b.w - a.w)); else if (b.w < yk && a.w > yk) b = lerp(b, a, (yk - b.w) / (a.w - b.w));
                float2 y = (b.xy / max(b.w, yk) - a.xy / max(a.w, yk)) * _ScreenParams.xy; y = dot(y, y) > 1e-8 ? normalize(y) : float2(1, 0); a.xy += float2(-y.y, y.x) * i.oteki.w * 1.4 / _ScreenParams.xy * a.w;
                o.cs = a; o.sis = ComputeFogFactor(a.z); return o;
            }
            half4 frag(Ara i) : SV_Target { return half4(MixFog(_IpRenk.rgb, i.sis), _IpRenk.a * (1 - saturate(_PKap))); }
            ENDHLSL
        }
    }
    FallBack Off
}
