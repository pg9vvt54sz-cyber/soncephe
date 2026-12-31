#ifndef REHINE_ORTAK
#define REHINE_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
// Oyunun kendi ışıkları (yangın, namlu alevi, patlama): Sahne.cs her kare yazar. Nesne başına ışık sınırına takılmaz.
#define R_ISIK 8
float4 _RIsikP[R_ISIK];   // xyz yer, w 1/menzil^2
half4 _RIsikC[R_ISIK];
float4 _RFenerP;          // gece görüşünün kızılötesi feneri: yer, w güç
float4 _RFenerD;          // yön, w cos(açı)
half4 _RGok, _RZemin;     // ortam ışığı: yukarıdan, aşağıdan
half4 _RSis; float4 _RSisA; // sis rengi; x yoğunluk, y yer sisi

half3 REk(float3 p, half3 n)
{
    half3 c = 0;
    [unroll] for (int i = 0; i < R_ISIK; i++) { float3 d = _RIsikP[i].xyz - p; float k = dot(d, d); half a = saturate(1 - k * _RIsikP[i].w); c += _RIsikC[i].rgb * (a * a * (0.25h + 0.75h * saturate(dot(n, d * rsqrt(max(k, 1e-4)))))); }
    if (_RFenerP.w > 0) { float3 d = _RFenerP.xyz - p; float l = length(d); float3 u = d / max(l, 1e-3); half k = smoothstep(_RFenerD.w, _RFenerD.w + 0.25, dot(-u, _RFenerD.xyz)); c += _RFenerP.w * k * (0.35h + 0.65h * saturate(dot(n, u))) * (l * l / (l * l + 14)) / (1 + l * l * 0.008); }
    return c;
}
// teğet gerektirmeyen normal haritası
half3 RNormal(half3 n, float3 p, float2 uv, half3 t)
{
    float3 dx = ddx(p), dy = ddy(p); float2 ux = ddx(uv), uy = ddy(uv); float3 a = cross(dy, n), b = cross(n, dx); float3 T = a * ux.x + b * uy.x, B = a * ux.y + b * uy.y; float m = rsqrt(max(max(dot(T, T), dot(B, B)), 1e-12));
    return normalize(T * (m * t.x) + B * (m * t.y) + n * t.z);
}
half3 RSisle(half3 c, float3 p)
{
    float3 d = p - _WorldSpaceCameraPos; float l = length(d); float y = max(0, (p.y + _WorldSpaceCameraPos.y) * 0.5); half f = 1 - exp(-l * _RSisA.x * (1 + _RSisA.y * exp(-y * 0.12))); return lerp(c, _RSis.rgb, f);
}
half3 ROrtam(half3 n, half ao) { return lerp(_RZemin.rgb, _RGok.rgb, n.y * 0.5h + 0.5h) * ao; }

struct GolgeV { float4 p : SV_POSITION; };
float3 _LightDirection; float3 _LightPosition;
float4 GolgeYer(float3 os, float3 on)
{
    float3 p = TransformObjectToWorld(os), n = TransformObjectToWorldNormal(on); float4 c = TransformWorldToHClip(ApplyShadowBias(p, n, _LightDirection));
#if UNITY_REVERSED_Z
    c.z = min(c.z, UNITY_NEAR_CLIP_VALUE);
#else
    c.z = max(c.z, UNITY_NEAR_CLIP_VALUE);
#endif
    return c;
}
#endif
