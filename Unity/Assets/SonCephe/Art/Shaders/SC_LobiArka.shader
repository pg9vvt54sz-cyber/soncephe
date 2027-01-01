// SON CEPHE – maç dışı sahnelerin hazır çizilmiş arka planı (lobi, garaj): ekranı kaplar, en arkada durur, ışık almaz.
Shader "SonCephe/LobiArka"
{
    Properties
    {
        _BaseMap("Resim", 2D) = "black" {}
        _Dik("Görünen dikdörtgen: x, y, en, boy (resim oranı, alttan)", Vector) = (0,0,1,1)
        _Poz("Pozlama", Float) = 1.3225
        [HideInInspector] _Kay("Karışım (kaynak)", Float) = 1
        [HideInInspector] _Hed("Karışım (hedef)", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Background" "Queue"="Background" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Arka"
            Tags { "LightMode"="UniversalForward" }
            Blend [_Kay] [_Hed] ZWrite Off ZTest LEqual Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/SonCephe/Art/Shaders/SC_TonTers.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST, _Dik; float _Poz, _Kay, _Hed;
            CBUFFER_END
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            struct Ara { float4 cs : SV_POSITION; float2 uv : TEXCOORD0; };
            // ağ: köşeleri (0,0)-(1,1) olan tek kare; betik kameranın önünde ekranı kaplayacak boyda tutar, derinliği hep en arkadır
            Ara vert(float4 yer : POSITION)
            {
                Ara o; o.cs = TransformObjectToHClip(yer.xyz); o.cs.z = UNITY_RAW_FAR_CLIP_VALUE * o.cs.w; o.uv = _Dik.xy + yer.xy * _Dik.zw; return o;
            }
            // saydam resimler (profildeki dolap ve kaide) aynı malzemenin karışımlı kopyasıyla çizilir
            half4 frag(Ara i) : SV_Target { half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv); return half4(SC_EkranTers(c.rgb, _Poz), c.a); }
            ENDHLSL
        }
    }
    Fallback Off
}
