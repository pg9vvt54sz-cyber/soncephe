#ifndef SC_HARITA_TON
#define SC_HARITA_TON
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
// SON CEPHE – web'de gök, sis ve ışıksız efektler ton eşlemeden geçmez; Unity'de bütün görüntü geçer. Burada istenen ekran renginin ton eşlemeden önceki değeri bulunur (TonEgrisi.EkranTers ile aynı sayılar).
float _HaritaPoz;   // geçerli pozlama (HaritaIsik yazar)
float _HaritaZaman; // saniye, 3600'de başa döner (HaritaIsik yazar)
float3 HDogrusal(float3 c) { return SRGBToLinear(max(c, 0)); }
float3 HEgri(float3 y) { y = clamp(y, 0, .985); float3 a = 1 - .983729 * y, b = .0245786 - .4329510 * y, c = -.000090537 - .238081 * y; return max(0, (-b + sqrt(max(0, b * b - 4 * a * c))) / (2 * a)); }
// c: ekranda görünecek DOĞRUSAL renk
float3 HTonTersi(float3 c)
{
    float3 r = HEgri(float3(dot(c, float3(.643038, .311187, .045775)), dot(c, float3(.059269, .931436, .009295)), dot(c, float3(.005962, .063929, .930118))));
    return max(0, float3(dot(r, float3(1.764741, -.675778, -.088963)), dot(r, float3(-.147028, 1.160252, -.013224)), dot(r, float3(-.036337, -.162436, 1.198773)))) * (.6 / max(.01, _HaritaPoz));
}
// Yarı saydam yüzey: c ekranda görünecek sRGB renk, a payı. Doygun bir rengin ton öncesi değeri çok büyüktür (mavi 4,1); düz karıştırılınca %10'u bile neon mor-mavi görünür. Karışım ekran renginde yapılmış gibi olsun diye rengin değeri, orta parlaklıkta bir arka plana (gri gök, toprak) göre geri hesaplanır; a = 1'de rengin kendisidir.
float3 HSaydam(float3 c, float a)
{
    const float3 z = float3(.34, .36, .40); a = max(a, .02); return max(0, (HTonTersi(HDogrusal(lerp(z, c, a))) - HTonTersi(HDogrusal(z)) * (1 - a)) / a);
}
// web dünyasında yön/nokta (x ters)
float3 HWeb(float3 u) { return float3(-u.x, u.y, u.z); }
#endif
