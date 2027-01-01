using System;
using System.Collections.Generic;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Rütbe tabloları (web/kademe.js, sunucu/kademe.js ile aynı). Yalnız gösterim içindir: puanı ve rütbeyi sunucu belirler.
    /// Numara: 0-29 Tunç Çapa…Gece Avcısı (I…V), 30-34 Kızıl Anka, 35-39 Fırtına Tacı, 40-89 Boğazın Hâkimi (yıldız), 100 Geçilmez. Kodlar ve puanlar sunucudakiyle aynıdır, yalnız görünen adlar yenidir.
    /// </summary>
    public static class Kademe
    {
        public const int Fatih = 100;
        public static readonly string[] GrupAdi = { "Tunç Çapa", "Gümüş Pençe", "Altın Kanat", "Kutup Yıldızı", "Zümrüt Hisar", "Gece Avcısı", "Kızıl Anka", "Fırtına Tacı", "Boğazın Hâkimi", "Geçilmez" };
        /// <summary>Resim ve çerçeve adları (web/kademe.js AD).</summary>
        public static readonly string[] GrupKodu = { "bronz", "gumus", "altin", "platin", "elmas", "tac", "as", "asusta", "ashakim", "fatih" };
        public static readonly uint[] GrupRengi = { 0xd98a4e, 0xd3dbe6, 0xffc84a, 0x6fd8ff, 0x3fd878, 0xb877ff, 0xff5a3c, 0x4f9dff, 0xffb02e, 0xff4a4a };
        static readonly int[] Genislik = { 80, 100, 120, 150, 180, 200, 120, 140 };
        static readonly string[] Roma = { "I", "II", "III", "IV", "V" };
        static readonly int[] Esik = new int[41];
        /// <summary>Boğazın Hâkimi'nin başladığı puan.</summary>
        public static int Hakim => Esik[40];

        static Kademe()
        {
            int t = 0;
            for (int g = 0; g < 8; g++) for (int i = 0; i < 5; i++) { Esik[g * 5 + i] = t; t += Genislik[g]; }
            Esik[40] = t;
        }

        public static int No(int kp)
        {
            if (kp >= Hakim) return 40 + Math.Min(49, (kp - Hakim) / 150);
            int i = 39;
            while (i > 0 && kp < Esik[i]) i--;
            return i;
        }
        public static int Duz(double v) => v == Math.Floor(v) && (v >= 0 && v < 90 || v == Fatih) ? (int)v : 0;
        public static int Grup(int k) => k >= Fatih ? 9 : k >= 40 ? 8 : Math.Max(0, k / 5);
        public static string AltNo(int k) => k >= Fatih ? "" : k >= 40 ? "★" + (k - 39) : k >= 30 ? "★" + (k % 5 + 1) : Roma[Math.Max(0, k) % 5];
        public static string Ad(int k) => k >= Fatih ? GrupAdi[9] : GrupAdi[Grup(k)] + " " + AltNo(k);
        public static int Taban(int k) => k >= Fatih ? Hakim : k >= 40 ? Hakim + (k - 40) * 150 : Esik[Math.Max(0, k)];

        /// <summary>Kademe içindeki oran (0-1) ve sonrakine kalan puan.</summary>
        public static (double oran, int kalan) Ilerleme(int kp, int k)
        {
            if (k >= 89) return (1, 0);
            int a = Taban(k), b = Taban(k + 1);
            return (Math.Min(1, Math.Max(0, (double)(kp - a) / (b - a))), Math.Max(0, b - kp));
        }

        public static string ModAdi(string m)
        {
            string s;
            switch (m == null ? "" : m.TrimEnd('1'))
            {
                case "tekli": s = "Tekli"; break;
                case "ikili": s = "İkili"; break;
                case "manga": s = "4’lü"; break;
                default: s = "Genel"; break;
            }
            return m != null && m.EndsWith("1", StringComparison.Ordinal) ? s + " · 1. Şahıs" : s;
        }

        /// <summary>Rütbe puanı kısılma nedenleri (maç sonu 'kis').</summary>
        public static readonly Dictionary<string, string> Kisitlar = new Dictionary<string, string>
        {
            ["tekrar"] = "aynı oyuncuya tekrarlı eleme sayılmadı", ["az"] = "az oyunculu maç", ["bot"] = "gerçek rakip azdı", ["kisa"] = "çok kısa maç",
            ["seri"] = "arka arkaya kısa maç", ["gunluk"] = "günlük kazanç sınırı", ["terk"] = "maçtan erken ayrıldın"
        };

        // ---- profil çerçeveleri: '' otomatik ('yok': web'deki çerçevesiz; burada otomatik sayılır), 'tac' rütbe çerçevesi, 'tac.2' 2. sezonun damgalı çerçevesi
        static int CerceveGrubu(string a)
        {
            switch (a)
            {
                case "bronz": return 0;
                case "gumus": return 1;
                case "altin": return 2;
                case "platin": return 3;
                case "elmas": return 4;
                case "tac": return 5;
                case "as": return 6;
                case "asusta": return 7;
                case "ashakim": return 8;
                case "fatih": return 9;
                case "kelebek": case "ractac": case "sezon1": return 99; // yalnız RP ödülüyle
                default: return -1;
            }
        }
        static string OtomatikCerceve(int grup) => GrupKodu[grup]; // her rütbenin kendi çerçevesi vardır
        /// <summary>Başın üstünde ünvan kartı olan rütbeler: Fırtına Tacı, Boğazın Hâkimi, Geçilmez.</summary>
        public static bool UnvanVar(int k) => Grup(k) >= 7;

        public static bool CerceveCoz(string c, out string ad, out int grup, out int sezon)
        {
            ad = ""; grup = -1; sezon = 0;
            if (string.IsNullOrEmpty(c)) return false;
            int n = c.IndexOf('.');
            // sunucu, web sürümü de tanısın diye bu iki çerçeveyi sezonsuz "tac" gibi yollar (sunucu/kademe.js, CER_YOL)
            if (c.Length == 4 && c.StartsWith("oto", StringComparison.Ordinal) && c[3] >= '0' && c[3] <= '9') { grup = c[3] - '0'; ad = GrupKodu[grup]; return true; } // web'de "çerçevesiz" seçmiş oyuncu: orada boş, burada rütbesinin çerçevesi
            if (c == "tac.0") { ad = "as"; grup = 6; return true; } if (c == "tac.00") { ad = "asusta"; grup = 7; return true; }
            ad = n < 0 ? c : c.Substring(0, n);
            grup = CerceveGrubu(ad);
            if (grup < 0) return false;
            if (n >= 0 && (!int.TryParse(c.Substring(n + 1), out sezon) || sezon < 1 || sezon > 9999)) return false;
            if (grup == 99) sezon = 0;
            return true;
        }

        public static bool CerceveAcik(string c, Profil p)
        {
            if (string.IsNullOrEmpty(c) || c == "yok") return true;
            if (!CerceveCoz(c, out _, out int g, out int s)) return false;
            if (s > 0) return p.SezonCerceveleri.Contains(c);
            return Math.Max(Grup(p.KademeEn), Grup(No(p.KademePuaniEn))) >= g || p.HakVar("c." + c);
        }

        /// <summary>Başkalarının gördüğü çerçeve.</summary>
        public static string CerceveGor(Profil p)
        {
            var c = p.Cerceve;
            return c.Length > 0 && c != "yok" && CerceveAcik(c, p) ? c : OtomatikCerceve(Grup(p.Kademe));
        }

        public static string CerceveAdi(string c)
        {
            if (!CerceveCoz(c, out var a, out int g, out int s)) return "Otomatik";
            switch (a) { case "kelebek": return "Kristal Kelebek"; case "ractac": return "Rose Gold Taç"; case "sezon1": return "RP 1. Sezon"; }
            return GrupAdi[g] + (s > 0 ? " · " + s + ". Sezon" : "");
        }
    }
}
