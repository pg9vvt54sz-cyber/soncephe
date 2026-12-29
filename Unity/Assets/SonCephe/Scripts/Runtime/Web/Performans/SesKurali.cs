using System;

namespace SonCephe.Web.Performans
{
    /// <summary>Aynı anda çalan ses sınırı, öncelik, uzaklık gecikmesi ve boğukluk (saf). Değerler web oyununun sesler.js dosyasından.</summary>
    public static class SesKurali
    {
        static readonly string[] Cok = { "ates_", "canakkale_", "patlama", "uyari", "fuze", "havan", "obus", "ilk_yardim", "yardim_et", "bos_tetik", "sarjor", "mermi" };
        static readonly string[] Orta = { "ad_", "motor", "carpma" };

        /// <summary>sesler.js ONEM: 3 hep çalar, 2 ayak sesi ve motor, 1 önemsiz.</summary>
        public static int Onem(string ad)
        {
            foreach (var k in Cok) if (ad.StartsWith(k, StringComparison.Ordinal)) return 3;
            foreach (var k in Orta) if (ad.StartsWith(k, StringComparison.Ordinal)) return 2;
            return 1;
        }

        /// <summary>sesler.js SINIR: ses kalitesi 0 düşük, 1 normal, 2 en yüksek.</summary>
        public static int Sinir(int kalite, bool telefon) => kalite <= 0 ? 14 : kalite >= 2 ? 40 : telefon ? 22 : 40;

        /// <summary>Ses çalınsın mı: menzil dışı ve sınır dolduysa önemsiz sesler atlanır; önemliye 12 yer daha vardır.</summary>
        public static bool Calinir(int onem, float uzaklik, float menzil, int calan, int sinir) => uzaklik <= menzil && !(calan >= sinir && onem < 3) && calan < sinir + 12;

        /// <summary>40 m'den uzaktaki ses, ses hızıyla gecikir (en çok 1,2 sn).</summary>
        public static float Gecikme(float m) => m > 40f ? Math.Min(1.2f, m / 343f) : 0f;

        /// <summary>Alçak geçiren kesim (Hz): duvar arkası 1100, 60 m'den sonra uzaklıkla azalır. 16000 ve üstünde süzgeç gerekmez.</summary>
        public static float Kesim(float m, bool duvar) => Math.Max(500f, Math.Min(duvar ? 1100f : 20000f, m > 60f ? 20000f / (1f + (m - 60f) / 34f) : 20000f));
    }
}
