using System;

namespace SonCephe.Web.Ses
{
    /// <summary>Sürekli sesler, ayak sesi ve motor katmanlarının kuralları (sesler.js, motorses.js), saf. Tek atımlık seslerinki SesKurali'dadır.</summary>
    public static class SesKurallari
    {
        public const float ACIK = 20000f, SUZGEC_ESIK = 16000f;
        /// <summary>Sürekli seslerin azalması (Web Audio "inverse", rolloffFactor 1).</summary>
        public static float DonguAzalma(float m, float yakin) => yakin / Math.Max(m, yakin);
        /// <summary>Grubun uygulanan düzeyi: silah, adım, araç, ortam ayrıca "efekt sesi" ile çarpılır (sesler.js grup kazancı).</summary>
        public static float GrupSes(int grup, float duzey, float ana, float efekt, bool sessiz) => sessiz ? 0f : ana * duzey * (grup <= 3 ? efekt : 1f);

        /// <summary>Üstel yaklaşma (Web Audio setTargetAtTime).</summary>
        public static float Yaklas(float a, float b, float dt, float tau) => b + (a - b) * (float)Math.Exp(-dt / tau);

        /// <summary>Ayak sesi: tur 0 eğilerek, 1 yürüme, 2 koşu, 3 depar. ben: oyuncunun kendi adımı. rastgele 0..1.</summary>
        public static void Adim(int tur, bool ben, float rastgele, out float vol, out float hiz, out float uzak)
        {
            vol = tur <= 0 ? .13f : tur == 1 ? .3f : tur == 2 ? .5f : .72f; uzak = tur <= 0 ? 9f : tur == 1 ? 22f : tur == 2 ? 36f : 48f;
            if (ben) vol *= .62f;
            hiz = (tur <= 0 ? .92f : 1f) * (.94f + .12f * rastgele);
        }

        /// <summary>Aynı ailede her aracın perdesi biraz ayrıdır (±%8, motorses.js perde).</summary>
        public static float Perde(string gorunus) { uint h = 7; foreach (char c in gorunus ?? "") h = h * 31 + c; return .92f + h % 17 / 100f; }

        /// <summary>Devir (0 rölanti … 1 en yüksek) → her kaydın payı ve hızı. Komşu iki kayıt eşit güçle karışır. Dönüş: ateşleme sıklığı (Hz).</summary>
        public static float Karisim(float[] F, float dAz, float dCok, float devir, float perde, float[] pay, float[] hiz)
        {
            int n = F.Length, i = 0; double f = dAz * Math.Pow(dCok / dAz, devir) * perde;
            while (i < n - 2 && f > F[i + 1]) i++;
            double t = Math.Min(1, Math.Max(0, Math.Log(f / F[i]) / Math.Log(F[i + 1] / F[i]))), u = Math.Min(1, Math.Max(0, (t - .2) / .6));
            for (int k = 0; k < n; k++) { pay[k] = k == i ? (float)Math.Cos(u * Math.PI / 2) : k == i + 1 ? (float)Math.Sin(u * Math.PI / 2) : 0f; hiz[k] = (float)Math.Min(2.2, Math.Max(.45, f / F[k])); }
            return (float)f;
        }
        /// <summary>Motorun sesi: rölantiden tam yüke.</summary>
        public static float MotorSes(float az, float cok, float devir, float yuk) => az + (cok - az) * (.45f * devir + .55f * yuk);
        /// <summary>Motorun süzgeci: gaz açıldıkça parlar (Hz).</summary>
        public static float MotorKesim(float az, float cok, float devir, float yuk) => Math.Max(2600f, az * 1.6f) * (float)Math.Pow(cok * 1.15f / Math.Max(2600f, az * 1.6f), Math.Min(1f, .45f * devir + .55f * yuk));
    }

    /// <summary>
    /// Ana çıkıştaki sıkıştırıcı (sesler.js: eşik −9 dB, diz 8, oran 8, 2 ms / 160 ms): aynı anda çok ateş edilince çatlama olmaz. Ses iş parçacığında çalışır, bellek ayırmaz.
    /// </summary>
    public sealed class Sikistirici
    {
        const float ESIK = -9f, DIZ = 8f, ORAN = 8f;
        float _zarf;   // uygulanan azaltma, dB (≥ 0)
        /// <summary>Verilen düzeyde (dB) uygulanacak azaltma (dB).</summary>
        public static float Azalt(float db)
        {
            float u = db - ESIK;
            if (u <= 0f) return 0f;
            float e = 1f - 1f / ORAN;
            return u < DIZ ? e * u * u / (2f * DIZ) : e * (u - DIZ * .5f);
        }
        public void Isle(float[] d, int kanal, int ornekHizi)
        {
            float at = (float)Math.Exp(-1.0 / (.002 * ornekHizi)), bi = (float)Math.Exp(-1.0 / (.16 * ornekHizi)), z = _zarf;
            for (int i = 0; i + kanal <= d.Length; i += kanal)
            {
                float t = 0f;
                for (int k = 0; k < kanal; k++) { float a = d[i + k]; if (a < 0f) a = -a; if (a > t) t = a; }
                float h = t > .35f ? Azalt(20f * (float)Math.Log10(t)) : 0f;   // eşik −9 dB = 0,355
                z = h + (z - h) * (h > z ? at : bi);
                if (z < 1e-4f) { z = 0f; continue; }
                float g = (float)Math.Pow(10.0, -z / 20.0);
                for (int k = 0; k < kanal; k++) d[i + k] *= g;
            }
            _zarf = z;
        }
    }
}
