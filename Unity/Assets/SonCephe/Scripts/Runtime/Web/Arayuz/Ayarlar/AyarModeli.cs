using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Ayarların varsayılanları ve kuralları (web/game.js settings, duzey.js): ekran da oyun da değerleri buradan okur. Web'de herkeste sabit olanlar (parlaklık, görüş açısı, düğme saydamlığı…) burada yer almaz.
    /// </summary>
    public sealed class AyarModeli
    {
        static readonly Dictionary<string, object> bas = new Dictionary<string, object>
        {
            { "aimAssist", true }, { "duvarE", true }, { "leanAds", true }, { "dikiz", true }, { "egKam", true }, { "nisKam", true }, { "gozB", true }, { "tirman", true }, { "otoKapi", true }, { "autoPick", true }, { "autoHelmet", true }, { "hideHelmet", false }, { "rotMap", false }, { "vibrate", true }, { "bellek", false },
            { "kurAtes", "dokun" }, { "pomAtes", "dokun" }, { "nisIsr", "nokta" }, { "aimMode", "dokun" }, { "gyroMode", "kapali" }, { "stil", "renkli" }, { "sesKal", "yuksek" }, { "gtab", "savas" }, { "startCam", "tpp" }, { "tppUz", 1.0 }, { "vertMul", 1.0 }, { "bright", 1.15 }, { "gfxS", -1.0 }, { "gfxL", -1.0 }, { "fpsS", 60.0 }, { "fpsL", 60.0 }, { "fpsSO", false }, { "fpsLO", false }, { "fpsElle", false },
            { "vol", .8 }, { "efVol", 1.0 }, { "sfxVol", 1.0 }, { "aracVol", .9 }, { "adimVol", .9 }, { "ambVol", .8 }, { "uiVol", .7 }, { "muzikVol", .5 }, { "sesDuzey", 1.0 }, { "mikDuzey", 1.0 }, { "aVol", true }, { "aEf", true }, { "aSilah", true }, { "aArac", true }, { "aAdim", true }, { "aCevre", true }, { "aUi", true }, { "aMz", true }, { "aKs", true }
        };
        readonly AyarKaydi K; readonly IUygulama u;
        public AyarModeli(AyarKaydi k, IUygulama u) { K = k; this.u = u; }

        public bool Acik(string k) => K.Acik(k, bas.TryGetValue(k, out var v) && v is bool b && b);
        public double Sayi(string k) => K.Sayi(k, bas.TryGetValue(k, out var v) && v is double d ? d : 0);
        public string Secim(string k)
        {
            string s = K.Metin(k); if (k == "egMod") return s == "dokun" || s == "tut" || s == "karma" ? s : Acik("leanAds") ? "tut" : "dokun"; if (k == "stil") return Array.IndexOf(Stiller, s) >= 0 ? s : "renkli"; return s.Length > 0 ? s : bas.TryGetValue(k, out var v) ? v as string ?? "" : "";
        }
        /// <summary>Ses grubunun duyulan düzeyi; kutusu kapalıysa 0.</summary>
        public double Ses(string duzey, string kutu) => kutu.Length > 0 && !Acik(kutu) ? 0 : Math.Max(0, Math.Min(1, Sayi(duzey)));

        // ---------------------------------------------------------------- grafik
        public static readonly string[] Stiller = { "klasik", "renkli", "gercekci", "yumusak", "sinematik" }, StilAdlari = { "Klasik", "Renkli", "Gerçekçi", "Yumuşak", "Sinematik" }, DuzeyAdlari = { "Akıcı", "Akıcı", "Dengeli", "HD", "HDR", "Ultra HD" };
        static readonly int[] fps = { 30, 45, 60, 90, 120 };
        /// <summary>O kare hızında seçilebilen en yüksek düzey.</summary>
        public static int Sinir(int f) => f >= 120 ? 2 : f >= 90 ? 3 : 5;
        public List<int> FpsListesi() { var L = new List<int>(); foreach (int f in fps) if (f <= u.EnFps) L.Add(f); return L; }
        /// <param name="lobi">Lobi ya da savaş ayarı.</param>
        public int Fps(bool lobi)
        {
            int en = u.EnFps, s = Yakin(Sayi(lobi ? "fpsL" : "fpsS")); if (Acik(lobi ? "fpsLO" : "fpsSO")) s = en; s = Math.Min(s, en);
            return !lobi && !u.Bilgisayar && u.UygunDuzey <= 1 && !Acik("fpsElle") && (Acik("fpsSO") || Yakin(Sayi("fpsS")) == 60) && Ham(false) < 0 ? Math.Min(30, s) : s; // zayıf telefon, oyuncu seçmedi: 30
        }
        static int Yakin(double v) { int y = fps[0]; foreach (int f in fps) if (Math.Abs(f - v) < Math.Abs(y - v)) y = f; return y; }
        int Ham(bool lobi) { double v = Sayi(lobi ? "gfxL" : "gfxS"); return v == Math.Floor(v) && v >= 0 && v <= 5 ? (int)v : -1; }
        /// <summary>Oyuncu seçmediyse cihaza uygun düzey.</summary>
        public int Duzey(bool lobi) { int h = Ham(lobi); return Math.Min(h < 0 ? u.Bilgisayar ? u.UygunDuzey : Math.Min(4, u.UygunDuzey) : h, Sinir(Fps(lobi))); }
        public void DuzeySec(bool lobi, int d) => K.Yaz(lobi ? "gfxL" : "gfxS", (double)d);
        public void FpsSec(bool lobi, int f) { K.Ham[lobi ? "fpsLO" : "fpsSO"] = f == u.EnFps; if (!lobi) K.Ham["fpsElle"] = true; K.Yaz(lobi ? "fpsL" : "fpsS", (double)f); }

        /// <summary>Parlaklık (web settings.bright): 1,15 oyunun kendi görünümüdür ve ekranda %100 yazar. Oran 0,6-1,8.</summary>
        public const double ParlakBas = 1.15, ParlakAz = .6, ParlakCok = 1.8;
        public double ParlakOran() => Math.Max(ParlakAz, Math.Min(ParlakCok, Math.Round(Sayi("bright") / ParlakBas, 2)));
        public void ParlakYaz(double oran, bool bitti) { double v = Math.Round(Math.Max(ParlakAz, Math.Min(ParlakCok, oran)) * ParlakBas, 4); if (bitti) K.Yaz("bright", v); else K.Gecici("bright", v); }

        // ---------------------------------------------------------------- hassasiyet (sx, gx, vertMul)
        public Hassasiyet Hassas() { var k = new KontrolAyari(); k.Oku(K.Ham); return k.hassas; }
        void Koy(Hassasiyet h, bool dondur)
        {
            var sx = new Dictionary<string, object>(); for (int i = 0; i < 12; i++) sx[AyarKodu.SX[i]] = i < 4 ? (object)h.sx[i, 0] : new List<object> { h.sx[i, 0], h.sx[i, 1] }; var gx = new Dictionary<string, object>(); for (int i = 0; i < 10; i++) gx[AyarKodu.GX[i]] = h.gx[i];
            K.Ham["sx"] = sx; K.Ham["gx"] = gx; if (dondur) K.Kaydet(); else K.Gecici("vertMul", h.dikey);
        }
        /// <param name="j">Dürbünlerde 0 dürbün modu, 1 ateş.</param>
        public void HassasYaz(bool jiro, int i, int j, double v, bool bitti) { var h = Hassas(); v = Math.Max(1, Math.Min(jiro ? 400 : 300, Math.Round(v))); if (jiro) h.gx[i] = v; else { h.sx[i, j] = v; if (i < 4) h.sx[i, 1 - j] = v; } Koy(h, bitti); }
        public string Kod() => AyarKodu.HassasKodu(Hassas());
        void Yedekle() => K.Ham["hasYedek"] = Kod();
        public bool YedekVar => K.Metin("hasYedek").Length > 0;
        public void Varsayilan(bool jiro) { Yedekle(); var h = Hassas(); var y = new Hassasiyet(); if (jiro) Array.Copy(y.gx, h.gx, y.gx.Length); else { Array.Copy(y.sx, h.sx, y.sx.Length); K.Ham["joyTur"] = "serbest"; } Koy(h, true); }
        /// <summary>SCH1 kodunu yükler; eski ayar yedeğe geçer. Geçersizse false, hiçbir şey değişmez.</summary>
        public bool KodYukle(string kod) { var h = AyarKodu.HassasOku(kod); if (h == null) return false; Yedekle(); K.Ham["vertMul"] = h.dikey; Koy(h, true); return true; }
        public bool YedekYukle() => KodYukle(K.Metin("hasYedek"));
    }

    public sealed partial class Oturum
    {
        AyarModeli model; internal string ayarSekme = "genel", ayarAlt = "grafik";
        public AyarModeli Ayarlar => model ??= new AyarModeli(Ayar, Uygulama);
    }
}
