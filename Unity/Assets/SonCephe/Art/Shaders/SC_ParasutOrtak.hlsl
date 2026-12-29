// SON CEPHE – paraşüt biçim bozması (parasut.js › BICIM): kn.x uçtaki pay (0 omuz, 1 kanat), y kiriş oranı, z açıklık. Web ekseninde hesaplanır.
#ifndef SC_PARASUT_ORTAK
#define SC_PARASUT_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST, _Kenar, _IpRenk;
    float _Ruf, _PT, _PAc, _PSol, _PSag, _PKap;
CBUFFER_END
float3 Bicim(float3 p, float3 kn)
{
    float k = kn.x, u = kn.y, a = kn.z, e = smoothstep(0.0, 1.0, _PAc), dar = lerp(.05, 1.0, e * e);
    p.y += k * (sin(_PT * 3.1 + a * 5.0) * .045 + sin(_PT * 7.3 + a * 13.0 + u * 4.0) * .022 * (1.0 + 5.0 * (1.0 - e)));
    float fr = a < 0.0 ? _PSol : _PSag; p.y -= k * fr * smoothstep(.45, 1.0, u) * smoothstep(.1, .8, abs(a)) * .85; p.z += k * fr * smoothstep(.6, 1.0, u) * .25;
    p.x = lerp(p.x, p.x * dar, k); p.z = lerp(p.z, p.z * lerp(.12, 1.0, e), k); p.y = lerp(p.y, lerp(p.y * .62 + 2.0 + u * 1.6, p.y, e), k);
    if (_PKap > 0.0) { float q = _PKap * _PKap; p.y = lerp(p.y, .06 + .35 * abs(sin(a * 9.0 + u * 3.0)) * k, min(1.0, q * 1.15) * k); p.z -= k * q * (3.2 + u * 1.6); p.x *= 1.0 - .45 * q * k; }
    return p;
}
float3 Ters(float3 v) { return float3(-v.x, v.y, v.z); }
#endif
