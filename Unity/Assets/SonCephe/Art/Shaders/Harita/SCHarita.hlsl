#ifndef SC_HARITA
#define SC_HARITA
// SON CEPHE – harita gölgelendiricilerinin ortak geçişleri. Kullanan dosya önce UnityPerMaterial'ı, dokularını, HKose ve HYuzey işlevlerini yazar, sonra SCHaritaGecis.hlsl'i ekler.
// Işık web'in MeshLambertMaterial'ı ile aynıdır: renk × (güneş × N·L × gölge + yarım küre + ek ışıklar); aynasal yansıma yoktur.
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Assets/SonCephe/Art/Shaders/Harita/SCHaritaTon.hlsl"
struct Giris { float4 yer : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float2 uv1 : TEXCOORD1; half4 renk : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Ara
{
    float4 cs : SV_POSITION;
    float3 ws : TEXCOORD0;
    half4 nW : TEXCOORD1;    // w: sis
    float4 uv : TEXCOORD2;   // xy: uv, zw: ikinci uv
    float4 ek : TEXCOORD3;   // gölgelendiriciye özel
    half3 isik : TEXCOORD4;  // köşede hesaplanan ek ışıklar
    half4 renk : COLOR;
    #ifdef HFENER
    half3 fener : TEXCOORD5; // Çanakkale 1915: en yakın sekiz fenerin ışığı
    #endif
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};
struct Yuzey { half3 renk; half alfa; half3 isima; half3 normal; half ham; half yesil; }; // ham 1: ışık hesabı yapılmaz, renk ton eşlemeden önceki hazır değerdir
#ifdef INSTANCING_ON
UNITY_INSTANCING_BUFFER_START(Ornek)
    UNITY_DEFINE_INSTANCED_PROP(float4, _OrnekRenk)
UNITY_INSTANCING_BUFFER_END(Ornek)
#define ORNEK_RENK UNITY_ACCESS_INSTANCED_PROP(Ornek, _OrnekRenk)
#else
#define ORNEK_RENK _OrnekRenk
#endif
#define HYER GetObjectToWorldMatrix()._m03_m13_m23
float3 _HaritaSek; // Çanakkale: yerden seken ışık (siperciz52.js SEK; HaritaIsik yazar)
// normal haritası, köşe teğeti olmadan (three.js perturbNormal2Arb): teğet ekran türevlerinden bulunur; ekranın yönünden ve aynalamadan bağımsızdır
half3 HNormal(float3 ws, half3 n, float2 uv, half3 t)
{
    float3 a = ddx(ws), b = ddy(ws); float2 u = ddx(uv), v = ddy(uv); float3 bn = cross(b, n), na = cross(n, a);
    float3 T = bn * u.x + na * v.x, B = bn * u.y + na * v.y; float d = max(dot(T, T), dot(B, B)); float s = d > 0 ? rsqrt(d) * (dot(cross(a, b), n) < 0 ? -1 : 1) : 0;
    return normalize(T * (t.x * s) + B * (t.y * s) + n * t.z);
}
#endif
