// Paraşüt kanadının ve iplerinin ortak biçim bozması. Gerekir: float4 _Ac (açılma, −, kapanma, saat), float4 _Fren (sol, sağ)
#ifndef SC_SURUS_BICIM
#define SC_SURUS_BICIM
// parasut.js BICIM: k uçtaki pay (0 omuz, 1 kanat), u kiriş oranı, a açıklık (−1…1; web'in solu +)
float3 Bicim(float3 p, float3 kn)
{
    float k = kn.x, u = kn.y, a = kn.z, T = _Ac.w, ac = _Ac.x, kap = _Ac.z, e = smoothstep(0, 1, ac), dar = lerp(.05, 1, e * e);
    p.y += k * (sin(T * 3.1 + a * 5) * .045 + sin(T * 7.3 + a * 13 + u * 4) * .022 * (1 + 5 * (1 - e)));
    float fr = a < 0 ? _Fren.x : _Fren.y; p.y -= k * fr * smoothstep(.45, 1, u) * smoothstep(.1, .8, abs(a)) * .85; p.z += k * fr * smoothstep(.6, 1, u) * .25;
    p.x = lerp(p.x, p.x * dar, k); p.z = lerp(p.z, p.z * lerp(.12, 1, e), k); p.y = lerp(p.y, lerp(p.y * .62 + 2 + u * 1.6, p.y, e), k);
    if (kap > 0) { float q = kap * kap; p.y = lerp(p.y, .06 + .35 * abs(sin(a * 9 + u * 3)) * k, min(1, q * 1.15) * k); p.z -= k * q * (3.2 + u * 1.6); p.x *= 1 - .45 * q * k; }
    return p;
}
#endif
