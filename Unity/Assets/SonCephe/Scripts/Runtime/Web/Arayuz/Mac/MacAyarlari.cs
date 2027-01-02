using System;
using System.Collections.Generic;
using System.Globalization;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Grafik seçenekleri: oyunun grafik yöneticisi uygular (Unity: AyarBagi).</summary>
    public interface IGrafikAyari
    {
        string[] Duzeyler { get; } int Duzey { get; set; } int DuzeySiniri { get; } IReadOnlyList<int> FpsSecenekleri { get; } int Fps { get; set; }
    }

    /// <summary>
    /// Kontrol dışındaki oyuncu ayarları (web/game.js settings: autoPick, duvarE, kurAtes, ses düzeyleri…). Adlar ve başlangıç değerleri web'dekiyle aynıdır, cihazda saklanır.
    /// Çatışma, ses ve kamera <see cref="Degisti"/> ile öğrenir; Sozluk() web'in ayar nesnesidir (ör. SavasAyari.Oku).
    /// </summary>
    public static class MacAyarlari
    {
        static readonly Dictionary<string, object> bas = new Dictionary<string, object> { { "duvarE", true }, { "kurAtes", "dokun" }, { "pomAtes", "dokun" }, { "nisIsr", "nokta" }, { "otoKapi", true }, { "autoPick", true }, { "autoHelmet", true }, { "hideHelmet", false }, { "rotMap", false }, { "sesKal", "yuksek" }, { "vol", .8f }, { "efVol", 1f }, { "sfxVol", 1f }, { "aracVol", .9f }, { "adimVol", .9f }, { "ambVol", .8f }, { "uiVol", .7f }, { "muzikVol", .5f }, { "sesDuzey", 1f }, { "mikDuzey", 1f }, { "aVol", true }, { "aEf", true }, { "aSilah", true }, { "aArac", true }, { "aAdim", true }, { "aCevre", true }, { "aUi", true }, { "aMz", true }, { "aKs", true } };
        static readonly Dictionary<string, object> v = new Dictionary<string, object>(); static IArayuzCihaz c;
        /// <summary>Değişen ayarın adı.</summary>
        public static event Action<string> Degisti; public static IGrafikAyari Grafik;
        /// <summary>Cihazdaki kayıtları okur. Sınamalar her seferinde yeniden çağırır.</summary>
        public static void Bagla(IArayuzCihaz cihaz)
        {
            c = cihaz; v.Clear(); foreach (var k in bas) { string s = c.Oku("ayar." + k.Key, null); object o = k.Value; if (s != null) { if (o is bool) o = s == "1"; else if (o is float) { if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) o = f; } else o = s; } v[k.Key] = o; }
        }
        static object Al(string k) => v.TryGetValue(k, out var o) ? o : bas[k];
        public static bool Acik(string k) => (bool)Al(k); public static string Secim(string k) => (string)Al(k); public static float Sayi(string k) => (float)Al(k);
        public static void Yaz(string k, object o) { if (Equals(Al(k), o)) return; v[k] = o; if (c != null) c.Yaz("ayar." + k, o is bool b ? b ? "1" : "0" : o is float f ? f.ToString("R", CultureInfo.InvariantCulture) : (string)o); if (Degisti != null) Degisti(k); }
        /// <summary>Ses grubunun duyulan düzeyi: kapalıysa 0.</summary>
        public static float Ses(string duzey, string kutu) => kutu.Length > 0 && !Acik(kutu) ? 0 : Sayi(duzey);
        public static Dictionary<string, object> Sozluk() { var d = new Dictionary<string, object>(); foreach (var k in bas.Keys) d[k] = Al(k); return d; }
    }
}
