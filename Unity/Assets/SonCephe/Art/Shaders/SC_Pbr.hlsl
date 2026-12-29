// SON CEPHE – web'in gölgelendirici görünümlerinin (desen, buz, RP, kokpit, cam, palet) ortak URP gövdesi.
// Gölgelendirici şunları tanımlar: void SCKose(inout Giris i)  ·  void SCYuzey(Ara i, half3 V, inout Yuzey y)  ·  void SCKes(Ara i, float uzak)
// Sonra her geçişte GECIS_ILERI / GECIS_GOLGE / GECIS_DERINLIK / GECIS_NORMAL tanımlanıp SC_PbrGecis.hlsl eklenir.
#ifndef SC_PBR_ICINDE
#define SC_PBR_ICINDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

#define SC_ORTAK_CB float4 _BaseMap_ST; half4 _BaseColor, _EmissionColor; half _Cutoff, _BumpScale, _OcclusionStrength, _Metallic, _Smoothness, _Surface, _Blend, _AlphaClip, _Cull, _SrcBlend, _DstBlend, _SrcBlendAlpha, _DstBlendAlpha, _ZWrite;

TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
TEXTURE2D(_MetallicGlossMap); SAMPLER(sampler_MetallicGlossMap);

struct Giris { float4 yer : POSITION; float3 normal : NORMAL; float4 egim : TANGENT; float2 uv : TEXCOORD0; half4 renk : COLOR; float4 uv2 : TEXCOORD2; float4 uv3 : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Ara
{
    float4 cs : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 ws : TEXCOORD1;
    half4 nW : TEXCOORD2;      // w: sis
    half4 tW : TEXCOORD3;
    half3 sh : TEXCOORD4;
    half3 isik : TEXCOORD5;
    float4 uv2 : TEXCOORD6;
    float4 uv3 : TEXCOORD7;
    float3 os : TEXCOORD8;     // nesne uzayı
    half3 nO : TEXCOORD9;      // nesne uzayında normal
    half4 renk : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};
struct Yuzey { half3 renk; half alfa; half metal; half puruz; half kapanma; half3 isima; half3 n; half3 duz; /* 1: ışıksız renk payı alfa ile */ half duzPay; };

// three.js'in kamera uzayındaki uzaklığı
float SCUzak(float3 ws) { return -TransformWorldToView(ws).z; }
half SCParlak(half3 c) { return dot(c, half3(.3, .59, .11)); }
#define SCTaban(uv) (SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv) * _BaseColor)
#endif
