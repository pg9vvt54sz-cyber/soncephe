// Ekranda istenen renk → sahneye yazılacak doğrusal renk: web'in ACES ton eşlemesinin tersi (Runtime/Web/Performans/TonEgrisi.cs EkranTers ile aynı sayılar).
// Hazır çizilmiş arka plan resimleri 3B sahnenin arkasında kendi renginde görünsün diye kullanılır; renk stili resme de uygulanır.
#ifndef SC_TON_TERS
#define SC_TON_TERS
static const float3x3 SC_BT = float3x3(.643038, .311187, .045775, .059269, .931436, .009295, .005962, .063929, .930118);
static const float3x3 SC_AT = float3x3(1.764741, -.675778, -.088963, -.147028, 1.160252, -.013224, -.036337, -.162436, 1.198773);
float3 SC_EkranTers(float3 lin, float poz)
{
    float3 y = saturate(mul(SC_BT, min(lin, .9886))), a = .983729 * y - 1, b = .432951 * y - .0245786, c = .238081 * y + .000090537;
    float3 x = max(0, (-b - sqrt(max(0, b * b - 4 * a * c))) / (2 * a)); return max(0, mul(SC_AT, x) * .6 / max(1e-3, poz));
}
#endif
