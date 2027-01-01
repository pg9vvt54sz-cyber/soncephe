namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Kara araçlarının Unity'deki hız ve çekişi (PUBG Mobile'a yakın: otomobil 120, turboyla 133; jip 103/116; motosiklet 149; zırhlı 90/103; kamyon 77/87 km/sa). Web değerlerinden hızlıdır.
    /// Üst sınır sunucunun araç denetimidir (mac.js ARAC_T hv: otomobil 39, jip 38, motosiklet 44, zırhlı 32, kamyon 26 m/sn); en yüksek hız turboyla bile bunun en az 1,5 m/sn altında kalır.
    /// </summary>
    public static class SurusHizi
    {
        /// <summary>Yalnız sınama: web hızlarıyla sürülür.</summary>
        public static bool Web;
        public readonly struct Deger { public readonly double max, ivme, turbo, turboIvme; public Deger(double m, double i, double t, double ti) { max = m; ivme = i; turbo = t; turboIvme = ti; } }
        static readonly Deger Otomobil = new Deger(33.3, 6.6, 1.11, 1.35), Jip = new Deger(28.6, 6.0, 1.13, 1.5), Motor = new Deger(41.4, 9.2, 1, 1), Zirhli = new Deger(25, 5.0, 1.14, 1.6), Kamyon = new Deger(21.5, 4.4, 1.125, 1.6);
        /// <summary>false: bu araç web değeriyle sürülür (tank, hava aracı, web karşılaştırması).</summary>
        public static bool Al(AracDurum v, out Deger d)
        {
            d = default; if (Web || SurusYardim.Web || v.Hava || v.Siper || v.sur == null) return false;
            switch (v.ad) { case "ZirhliArac": d = Zirhli; return true; case "AskeriKamyon": d = Kamyon; return true; case "Uaz": d = Jip; return true; }
            if (v.Motor) { d = Motor; return true; } if (v.Araba) { d = Otomobil; return true; } return false;
        }
    }
}
