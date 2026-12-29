using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Paraşütün açılma, fren ve kapanma sayıları (parasut.js › Parasut, dususEgim). Motor nesnesi kullanmaz. Açılar web'deki radyandır.</summary>
    public sealed class ParasutHesap
    {
        public enum Hal { Kapali, Aciliyor, Acik, Kapaniyor }
        public Hal Durum { get; private set; } = Hal.Kapali;
        public float Saat, Ac, Kap, Sol, Sag, EgimX, EgimZ;

        public void Acil() { Durum = Hal.Aciliyor; Ac = 0f; Kap = 0f; }
        public void Kapan() { if (Durum != Hal.Kapali) { Durum = Hal.Kapaniyor; Kap = 0f; } }

        /// <param name="yon">-1 sol … 1 sağ</param><param name="fren">0…1</param>
        public bool Adim(float dt, float yon, float fren)
        {
            if (Durum == Hal.Kapali) return false; Saat += dt;
            if (Durum == Hal.Aciliyor) { Ac = Mathf.Min(1f, Ac + dt / 1.25f); if (Ac >= 1f) Durum = Hal.Acik; }
            if (Durum == Hal.Kapaniyor) { Kap += dt / 1.5f; if (Kap >= 1.5f) Durum = Hal.Kapali; }
            float k = Mathf.Min(1f, dt * 5f); Sol += (Mathf.Max(0f, -yon) + fren * .8f - Sol) * k; Sag += (Mathf.Max(0f, yon) + fren * .8f - Sag) * k; return true;
        }
        /// <summary>Kanat gidişe göre eğilir: ileri giderken öne, dönerken içe.</summary>
        public void Egim(float x, float z, float dt) { float e = 1f - Mathf.Exp(-dt * 3f); EgimX += (x - EgimX) * e; EgimZ += (z - EgimZ) * e; }

        // ---- serbest düşüşte gövdenin öne eğimi (kendisi ve uzaktakiler için aynı hesap)
        public struct Dusus { public bool basladi; public float y, v, egim; }
        const float E0 = 0f, E1 = .22f, E2 = 1.05f;   // parasut.js › EGIM
        public static float DususEgim(ref Dusus o, float yatay, float y, float dt)
        {
            float vy = !o.basladi ? 0f : (o.y - y) / Mathf.Max(dt, .001f), v = o.basladi ? o.v : 34f; o.y = y; o.v = v + (Mathf.Min(80f, Mathf.Max(0f, vy)) - v) * Mathf.Min(1f, dt * 4f);
            float d = Mathf.Min(1f, Mathf.Max(0f, (o.v - 31f) / 28f)), g = Mathf.Min(1f, yatay / 22f) * (1f - d), h = E0 + g * E1 + d * E2, e = o.basladi ? o.egim : h; o.basladi = true; return o.egim = e + (h - e) * Mathf.Min(1f, dt * 4f);
        }
    }
}
