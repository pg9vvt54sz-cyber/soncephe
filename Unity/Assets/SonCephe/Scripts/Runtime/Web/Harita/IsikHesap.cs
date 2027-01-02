using System;

namespace SonCephe.Web.Harita
{
    /// <summary>Maçın saati, güneş, gök, yarım küre ışığı ve sis: game.js updateSky + gok52.js saat + buyuk.js M.isik ile aynı sayılar. Motordan bağımsız; renkler doğrusal (web ile aynı uzay).</summary>
    public sealed class IsikHesap
    {
        public enum Kubbe { Kucuk, Canakkale, Foto }

        // sonuç: yön WEB koordinatında
        public readonly double[] Yon = new double[3], GunesYon = new double[3];
        public readonly double[] Gun = new double[3], Ust = new double[3], Alt = new double[3], Sis = new double[3], GokUst = new double[3], GokOrta = new double[3], GokAlt = new double[3], GunesRenk = new double[3];
        public double GunG, HemiG, SisYakin, SisUzak, KameraUzak, KameraYakin, Pozlama, Gunduz, Karanlik, Yildiz, Saat;
        public Kubbe Tur { get; private set; }
        // Çanakkale kubbesi (gok52.js U)
        public double Aksam, GunesGor, GunesRes, HuzmeG; public readonly double[] Dag = new double[3], Dag2 = new double[3], Huzme = new double[3], Br = new double[3], Bk = new double[3], Ton = new double[3]; public const double CanakkaleYon = 62 * Math.PI / 180;
        /// <summary>Çanakkale 1915'in ışığı: 1 gün batımından sonraki alacakaranlık, 0 gündüz. Maç başında sunucu seçer, maç boyunca değişmez.</summary>
        public int Kip = 1;

        readonly string _ad; readonly double _sis, _gorus; readonly bool _gunduz;
        public IsikHesap(string ad, double sis, double gorus, bool gunduz) { _ad = ad; _sis = sis; _gorus = gorus > 0 ? gorus : 480; _gunduz = gunduz; Tur = ad == "canakkale" ? Kubbe.Canakkale : ad == "ada" ? Kubbe.Foto : Kubbe.Kucuk; }

        public struct Durum { public double MacSn, OyuncuY, Buyut, Gorus, Yagmur, TunelKoyu; public bool Havada; } // Buyut: dürbün büyütmesi (1), Gorus: görüş ayarı (1)

        static double K(double v, double a, double b) => v < a ? a : v > b ? b : v;
        static double L(double a, double b, double t) => a + (b - a) * t;
        public static double Dogrusal(double c) => c < .04045 ? c * .0773993808 : Math.Pow(c * .9478672986 + .0521327014, 2.4);
        static void Hex(double[] o, int h) { o[0] = Dogrusal((h >> 16 & 255) / 255.0); o[1] = Dogrusal((h >> 8 & 255) / 255.0); o[2] = Dogrusal((h & 255) / 255.0); }
        readonly double[] _t = new double[3];
        void Karis(double[] o, int h, double t) { Hex(_t, h); for (int i = 0; i < 3; i++) o[i] = L(o[i], _t[i], t); }
        static double Yum(double a, double b, double x) { x = K((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }

        /// <summary>Gündüz haritalarının saati (game.js GUNDUZ).</summary>
        public static double GunduzSaat(double t) => 9.6 + 4.6 * K(t / 900, 0, 1);
        /// <summary>Ortak maç saati (gece.js macSaat).</summary>
        public static double MacSaat(double t) => 9.6 + 5 * Math.Min(1, Math.Max(0, t) / 1500);

        public void Hesapla(in Durum d)
        {
            Saat = _gunduz ? GunduzSaat(d.MacSn) : MacSaat(d.MacSn);
            double ang = (Saat - 6) / 24 * Math.PI * 2, e = Math.Sin(ang), dx = Math.Cos(ang) * .8, dz = .45, l = Math.Sqrt(dx * dx + e * e + dz * dz);
            Yon[0] = dx / l; Yon[1] = e / l; Yon[2] = dz / l;
            double day = K((e + .05) / .35, 0, 1), dusk = K(1 - Math.Abs(e - .05) / .22, 0, 1), night = K(1 - (e + .08) / .25, 0, 1);
            Gunduz = day; Karanlik = night; Yildiz = night;
            Hex(GokUst, 0x0a1020); Karis(GokUst, 0x2d5fa8, day); Hex(GokOrta, 0x141a28); Karis(GokOrta, 0x9fc0e0, day); Karis(GokOrta, 0xff8a3c, dusk * .85); Hex(GokAlt, 0x0d0f14); Karis(GokAlt, 0xa9b9c6, day);
            for (int i = 0; i < 3; i++) GunesYon[i] = Yon[i];
            Hex(GunesRenk, 0xffd9a0); Karis(GunesRenk, 0xff6a20, dusk); double gk = K(e * 6 + .3, 0, 1); for (int i = 0; i < 3; i++) GunesRenk[i] *= gk;
            if (_gunduz) { Hex(GokUst, 0x4c8fdc); Hex(GokOrta, 0xb4d6f2); Hex(GokAlt, 0xb9cddb); }
            if (e > -.02) { Hex(Gun, 0xfff3e0); Karis(Gun, 0xff9a4a, dusk); GunG = 2.6 * K(e * 5, 0, 1); } else { Yon[0] = -Yon[0]; Yon[1] = -Yon[1]; Hex(Gun, 0x8fa6d8); GunG = .35; }
            HemiG = .4 + .9 * day; Hex(Ust, 0x6c7fa8); Karis(Ust, 0xffe0c0, day); Hex(Alt, 0x3a3128);
            Hex(Sis, 0x0c0f16); Karis(Sis, 0xb4c2cc, day); Karis(Sis, 0xc98a5a, dusk * .5); if (d.Yagmur > 0) Karis(Sis, 0x5a5f66, .5);
            bool foto = Tur != Kubbe.Kucuk, yerde = !d.Havada; double buyut = d.Buyut <= 0 ? 1 : d.Buyut, gorus = d.Gorus <= 0 ? 1 : d.Gorus;
            if (Tur == Kubbe.Foto) { Yon[0] = .52; Yon[1] = .62; Yon[2] = .42; double n = Math.Sqrt(.52 * .52 + .62 * .62 + .42 * .42); for (int i = 0; i < 3; i++) Yon[i] /= n; Hex(Gun, 0xfff0d2); GunG = 2.85; HemiG = 1.7; Hex(Ust, 0xd3e2f2); Hex(Alt, 0x8a8566); Hex(Sis, 0xb9d0e2); }
            else if (Tur == Kubbe.Canakkale) Canakkale(d.MacSn);
            if (foto && d.TunelKoyu > 0) { HemiG *= 1 - .72 * d.TunelKoyu; GunG *= 1 - d.TunelKoyu; }
            double uz = _sis * (d.Yagmur > 0 ? 170 : 330) * (.62 + .38 * day) * gorus * (1 + Math.Min(.62, (buyut - 1) * .14));
            if (!yerde) uz += Math.Max(0, d.OyuncuY - 60) * (foto || _gunduz ? 4.4 + 7.6 * K((d.OyuncuY - 340) / 700, 0, 1) : .6);
            if (yerde && uz > _gorus) uz = _gorus;
            KameraUzak = yerde ? Math.Min(_gorus + 20, uz + 90) : uz + 90; KameraYakin = yerde ? .1 : K((d.OyuncuY - 60) / 260, .1, 1.2);
            double yk = d.Yagmur > 0 ? 20 : Math.Min(190, uz * .34); if (yerde && buyut > 1.6) yk += (uz * .86 - yk) * Math.Min(1, (buyut - 1.6) / 1.4);
            if (foto) yk = yerde ? Math.Min(120, uz * .22) : Math.Min(120, uz * .22) + K((d.OyuncuY - 200) / 900, 0, 1) * 1500;
            if (Tur == Kubbe.Canakkale) { double y = yerde ? 0 : Math.Max(0, d.OyuncuY - 40); yk = (Kip > 0 ? 40 : 60) + y * 1.2; uz = (Kip > 0 ? 1500 : 2100) + y * 14; if (yerde && buyut > 1.6) uz *= 1 + Math.Min(1, (buyut - 1.6) / 1.4) * 1.2; }
            SisYakin = yk; SisUzak = uz; Pozlama = 1 + .3 * day;
        }

        // gok52.js gokKur(kip): güneş 9. dakikadan 25. dakikaya çok yavaş iner, 30 sn'lik adımlarla
        void Canakkale(double sn)
        {
            bool a = Kip > 0; double s = Math.Floor(sn / 30), k = Yum(540, 1500, s * 30), e = (a ? 17 : L(36, 28, k)) * Math.PI / 180; Aksam = a ? 1 : 0; GunesGor = a ? L(2.2, .9, k) : L(24, 17, k); GunesRes = a ? 3.0 : 11.9; HuzmeG = a ? .30 : .10;
            void A(double[] o, int g, int h) { Hex(o, g); Karis(o, h, k); }
            if (a) { A(Sis, 0x7b7f8c, 0x6b6e80); A(Gun, 0xffd6a6, 0xffc096); A(Ust, 0xbcc6d4, 0xbcc6d4); A(Alt, 0x857c70, 0x857c70); A(Dag, 0x39435a, 0x39435a); A(Dag2, 0x3a3f49, 0x3a3f49); A(Huzme, 0xffb060, 0xffb060); A(Ton, 0x7388a8, 0x6b7da2); Hex(Br, 0xffb868); Hex(Bk, 0x2b3340); GunG = L(2.3, 1.5, k); HemiG = 1.66; }
            else { A(Sis, 0xcfd6da, 0xdacdb8); A(Gun, 0xfff0d8, 0xffe3bd); A(Ust, 0xc6d8ee, 0xc6d8ee); A(Alt, 0x8c8264, 0x8c8264); A(Dag, 0x7f93aa, 0x7f93aa); A(Dag2, 0x8f9a90, 0x8f9a90); A(Huzme, 0x8a7a60, 0x8a7a60); Hex(Ton, 0xffffff); Hex(Br, 0xeef0f2); Hex(Bk, 0xa9b6c8); GunG = L(2.9, 2.8, k); HemiG = 1.12; }
            Yon[0] = Math.Sin(CanakkaleYon) * Math.Cos(e); Yon[1] = Math.Sin(e); Yon[2] = Math.Cos(CanakkaleYon) * Math.Cos(e);
        }
    }
}
