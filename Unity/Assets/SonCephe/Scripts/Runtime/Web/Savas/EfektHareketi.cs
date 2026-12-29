using System;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Desen efektinin bir karedeki tek parçası (efekt50.js O). Yer ölen kişinin ayağına göre, web ekseninde.</summary>
    public struct EfektParcasi
    {
        public double x, y, z, r, s, e, u, a;
        /// <summary>1: x kameranın sağına doğrudur (karşıdan görünen çizim).</summary>
        public int k;
        /// <summary>0 kameraya dönük, 1 yerde yatan, 2 dik duran.</summary>
        public int m;
        /// <summary>Yarım çizim: 1 sol, 2 sağ yarı.</summary>
        public int q;
        /// <summary>Renk sırası: 0, 1, 2.</summary>
        public int c;
        /// <summary>Amblem: kişinin 12 cm arkasında durur.</summary>
        public bool on;
        internal int w;
        public string goz;
        internal static EfektParcasi Yeni => new EfektParcasi { s = 1, e = 1, u = 1, a = 1 };
    }

    /// <summary>Parçayı alan taraf (çizici ya da sınama).</summary>
    public interface IEfektYazici { void Yaz(in EfektParcasi o); }

    /// <summary>
    /// Desen efektlerinin hareketleri (efekt50.js HAREKET, AMBLEM, kare, kareIs): amblem 17, parça bulutu 34 hareket. Bellek ayırmaz; sayılar web ile aynıdır.
    /// </summary>
    public static class EfektHareketi
    {
        public const double Sure = 1.7, IsabetSuresi = .42;
        const double PI = Math.PI, TAU = PI * 2;
        static readonly string[] Ad = { "pat", "sar", "fis", "yag", "hal", "ice", "yor", "kas", "kan", "isn", "sut", "dal", "zik", "tac", "cap", "yel", "kur", "kub", "dna", "gul", "yil", "sek", "cek", "yan", "sal", "kup", "ok", "cic", "yay", "tipi", "girdap", "gosteri", "zin" };
        static readonly int[] Tane = { 22, 24, 26, 24, 18, 26, 20, 30, 22, 14, 11, 22, 24, 12, 5, 9, 22, 27, 26, 22, 25, 16, 28, 20, 6, 16, 15, 16, 17, 46, 54, 58, 27 };
        static readonly string[] AmblemAd = { "don", "cars", "pop", "sal", "tit", "zum", "ikz", "yir", "nab", "gec", "dal", "kat", "dev", "buy", "spi", "gli" };
        static readonly int[] AmblemTane = { 1, 1, 1, 1, 1, 2, 2, 2, 1, 2, 2, 4, 1, 1, 1, 3 };
        public static string[] Adlar => Ad;
        public static string[] AmblemAdlari => AmblemAd;

        static double Kis(double x) => x < 0 ? 0 : x > 1 ? 1 : x;
        static double Cik(double x) => 1 - Math.Pow(1 - Kis(x), 3);
        static double Git(double x) { x = Kis(x); return x * x * (3 - 2 * x); }
        static double Yay(double x) { x = Kis(x); return x == 0 || x == 1 ? x : Math.Pow(2, -9 * x) * Math.Sin((x * 9 - .75) * TAU / 3) + 1; }
        static double Asi(double x) { x = Kis(x) - 1; return 1 + 2.7 * x * x * x + 1.7 * x * x; }
        static double Kes(double x) => x - Math.Floor(x);
        static double Has(double i, double k) => Kes(Math.Sin(i * 127.1 + k * 311.7) * 43758.5453);
        static double Son(double t, double b = .72) => t > b ? 1 - (t - b) / (1 - b) : 1;
        static double Sin(double x) => Math.Sin(x);
        static double Cos(double x) => Math.Cos(x);
        static double Min(double a, double b) => Math.Min(a, b);
        static double Max(double a, double b) => Math.Max(a, b);
        static double Abs(double x) => Math.Abs(x);
        static double Pow(double a, double b) => Math.Pow(a, b);

        /// <summary>i. parçanın t (0–1) anındaki yeri. h: Adlar'daki sıra.</summary>
        public static void Hareket(int h, int i, int n, double t, ref EfektParcasi o)
        {
            double S1 = Has(i, 1), S2 = Has(i, 2), S3 = Has(i, 3);
            switch (h)
            {
                case 0: { double a = S1 * TAU, y = S2 * 1.5 - .35, d = (.8 + S3 * 1.5) * Cik(t), k = Math.Sqrt(Max(0, 1 - y * y * .4)); o.x = Cos(a) * d * k; o.z = Sin(a) * d * k; o.y = Max(.08, 1 + y * d - 1.9 * t * t); o.s = .17 + Has(i + 9, 1) * .20; o.r = S2 * 6 + t * (S1 - .5) * 14; o.a = Son(t); break; }
                case 1: { double u = Kes((double)i / n + t * .8), a = i * .55 + t * 8, r = .95 - .35 * u; o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = u * 2.7; o.s = .27; o.r = -a * .2; o.a = Min(1, u * 7) * Min(1, (1 - u) * 3) * Son(t); break; }
                case 2: { double b = (double)i / n * .42, u = Kis((t - b) / .58), a = i * 2.4; o.x = Cos(a) * u * (.5 + S1); o.z = Sin(a) * u * (.5 + S1); o.y = .2 + (6.4 + S2 * 2) * u * (1 - u) + .1 * u; o.s = .16 + .16 * S3; o.r = a + u * 6; o.a = t < b ? 0 : Min(1, (1 - u) * 4); break; }
                case 3: { double b = S1 * .55, u = Kis((t - b) / .4), a = S2 * TAU, r = Math.Sqrt(S3) * 1.5; o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = 3.5 * (1 - u * u) + .1; o.s = .26; o.u = 1.25; o.e = .9; o.a = t < b ? 0 : u >= 1 ? Max(0, 1 - (t - b - .4) * 12) : 1; break; }
                case 4: { double a = (double)i / n * TAU + t * .7, r = .25 + 2.1 * Cik(t); o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = .28 + .75 * Sin(PI * t); o.s = .34 * (1 + .3 * Sin(PI * t)); o.r = t * 5 + i; o.a = Son(t, .6); break; }
                case 5: { double a = S1 * TAU, y = S2 * 2 - 1, k = Math.Sqrt(1 - y * y), d = t < .42 ? 2.3 * (1 - Git(t / .42)) : 2.6 * Cik((t - .42) / .58); o.x = Cos(a) * k * d; o.z = Sin(a) * k * d; o.y = Max(.05, 1.1 + y * d * .8); o.s = .30 - .1 * t; o.r = a + (t < .42 ? -t * 9 : t * 6); o.a = Min(1, t * 9) * Son(t, .7); break; }
                case 6: { int k = i & 1; double a = (i >> 1) / (n / 2.0) * TAU + t * (k == 1 ? 7 : -7), r = 1.2 * Asi(t * 3), e = k == 1 ? .75 : -.75; o.x = Cos(a) * r; double q = Sin(a) * r; o.y = 1.15 + q * Sin(e); o.z = q * Cos(e); o.s = .27; o.r = a; o.a = Min(1, t * 8) * Son(t); break; }
                case 7: { double u = (double)i / n, a = u * 10 + t * 13, r = (.12 + 1.05 * u) * Min(1, t * 4); o.x = Cos(a) * r + .15 * Sin(t * 9 + u * 3); o.z = Sin(a) * r; o.y = .05 + u * 2.7 * Cik(t * 2.4); o.s = .20 + .16 * u; o.r = -a * .3; o.a = Son(t, .7); break; }
                case 8: { int y = (i & 1) == 1 ? 1 : -1; double k = ((i >> 1) + .5) / (n / 2.0), ac = Asi(t * 3.2), c = Sin(t * 15) * .32 * k; o.k = 1; o.x = y * (.22 + 1.75 * k * ac); o.y = 1.15 + Sin(k * 2.3) * .85 * ac + c - (1 - ac) * .5 + t * .4; o.z = 0; o.s = .40 * (1 - k * .35); o.u = 1.25; o.r = y * (.35 + k * 1.15 + c * .4); o.a = Son(t, .68); break; }
                case 9: { double a = (double)i / n * TAU + .2, d = .35 + 1.75 * Cik(t * 1.3); o.k = 1; o.x = Cos(a) * d; o.y = 1.1 + Sin(a) * d; o.z = 0; o.s = .42; o.u = 1.7 - t * .7; o.e = .8; o.r = PI / 2 - a; o.a = Son(t, .45); break; }
                case 10: { double a = (double)i / n * TAU, u = Asi(Kis(t * 3.2 - i * .06)), g = 1 - Git((t - .74) * 4); o.x = Cos(a) * 1.15; o.z = Sin(a) * 1.15; o.s = .60; o.u = 1.2; o.m = 2; o.y = -.75 + 1.35 * u * g; o.a = Min(1, u * 4) * g; break; }
                case 11: { double u = Kes(S1 + t * .75), a = S2 * TAU, r = .3 + S3 * 1.25; o.x = Cos(a) * r + Sin(u * 9 + i) * .28; o.z = Sin(a) * r; o.y = 2.9 * (1 - u); o.s = .24 + .1 * S3; o.r = Sin(u * 8 + i * 2) * 1.2; o.a = Min(1, u * 6) * Min(1, (1 - u) * 6) * Min(1, t * 6) * Son(t); break; }
                case 12:
                    {
                        int k = i / 8, j = i % 8; double f = Math.Floor(t * 9 + k), a = Zikzak(j, k, f), b = 3.9 * (1 - j / 8.0), c = Zikzak(j + 1, k, f), d = 3.9 * (1 - (j + 1) / 8.0);
                        o.k = 1; o.x = (a + c) / 2; o.y = (b + d) / 2; o.z = 0; double L = Math.Sqrt((c - a) * (c - a) + (d - b) * (d - b)); o.s = .30; o.u = L / .52; o.e = .8; o.r = Math.Atan2(c - a, d - b); o.a = Kes(t * 4.5 + k * .37) < .62 ? Son(t, .6) : 0; break;
                    }
                case 13: { double a = (double)i / n * TAU + t * 2.6, u = Asi(Kis(t * 3.4 - i * .05)); o.x = Cos(a) * .85 * u; o.z = Sin(a) * .85 * u; o.y = 1.75 + .1 * Sin(t * 9 + i) + .35 * t; o.s = .42 * u; o.m = 2; o.a = Son(t); break; }
                case 14: { double b = i * .13, u = Kis((t - b) / .16); int y = (i & 1) == 1 ? 1 : -1; o.k = 1; double d = (1 - Cik(u)) * 1.1; o.x = y * d + (i - 2) * .12; o.y = 1.15 + d * .8 + (i % 3 - 1) * .16; o.z = 0; o.s = 1.15; o.u = 1.05; o.r = y * (.75 + .12 * i); o.a = u <= 0 ? 0 : Kis(1 - (t - b - .16) * 2.3); break; }
                case 15: { double e = Asi(t * 2.6), a = ((double)i / (n - 1) - .5) * 2.5 * e; o.k = 1; o.x = Sin(a) * 1.35; o.y = .55 + Cos(a) * 1.35; o.z = i * .012; o.s = .72; o.r = a; o.a = Min(1, t * 9) * Son(t, .7); break; }
                case 16: { double s = t * 1.7, k = Git((t - .5) * 2), p = i * 1.7; o.x = Sin(s * 5 + p) * (.55 + S1 * .6) * (1 + k * .8); o.z = Cos(s * 4.3 + p * 1.3) * (.55 + S2 * .6); o.y = 1.1 + Sin(s * 6.1 + p * 2) * .65 + k * (1.4 + S3 * 1.6); o.s = .25 + S3 * .1; o.r = Sin(s * 14 + p) * .7; o.a = Min(1, t * 8) * Son(t, .7); break; }
                case 17: { int a = i % 3 - 1, b = i / 3 % 3 - 1, c = i / 9 - 1; double g = .46 * Cik(t * 3) * (1 + 3.4 * Pow(Kis((t - .55) / .45), 2)), d = t * 3, x = a * g, z = c * g; o.x = x * Cos(d) + z * Sin(d); o.z = z * Cos(d) - x * Sin(d); o.y = 1.15 + b * g; o.s = .27; o.r = t > .55 ? (t - .55) * 12 * (a != 0 ? a : 1) : 0; o.a = Min(1, t * 9) * Son(t, .65); break; }
                case 18: { double u = (i >> 1) / (n / 2.0), a = u * 7 + t * 7 + (i & 1) * PI; o.x = Cos(a) * .62; o.z = Sin(a) * .62; o.y = u * 2.7 * Cik(t * 2.2); o.s = .28; o.r = Sin(a) * .5; o.a = Min(1, t * 8) * Son(t); break; }
                case 19: { double a = (double)i / n * TAU, k = .078 * Asi(t * 2.8) * (1 + .13 * Pow(Abs(Sin(t * 11)), 4)) * (1 + .5 * Git((t - .7) * 3.3)); o.k = 1; o.x = 16 * Pow(Sin(a), 3) * k; o.y = 1.3 + (13 * Cos(a) - 5 * Cos(2 * a) - 2 * Cos(3 * a) - Cos(4 * a)) * k; o.z = 0; o.s = .27; o.r = 0; o.a = Son(t, .75); break; }
                case 20: { int j = i / 5; double f = i % 5 / 5.0, q0 = j * 2 * TAU / 5 - PI / 2 + t * .6, q1 = (j + 1) * 2 * TAU / 5 - PI / 2 + t * .6, a = Cos(q0), b = -Sin(q0), c = Cos(q1), d = -Sin(q1), r = 1.25 * Asi(t * 2.8) * (1 + .5 * Git((t - .7) * 3.3)); o.k = 1; o.x = (a + (c - a) * f) * r; o.y = 1.2 + (b + (d - b) * f) * r; o.z = 0; o.s = .25; o.r = Math.Atan2(c - a, d - b); o.a = Son(t, .75); break; }
                case 21: { double a = i * 2.4, d = (.5 + S1 * 1.3) * Cik(t), q = t * (2.4 + S2); o.x = Cos(a) * d; o.z = Sin(a) * d; o.s = .28 + .12 * S3; o.y = o.s * .5 + Abs(Cos(q * PI)) * 1.5 * Pow(1 - t, 1.3); o.r = t * 9 * ((i & 1) == 1 ? 1 : -1); o.a = Son(t, .75); break; }
                case 22: { double u = Kis(t * 1.25 - S1 * .25), a = i * 2.4 + u * u * 13, r = 2.1 * Pow(1 - u, .8); o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = .12 + r * .75; o.s = .32 * (1 - u * .6); o.r = -a * .5; o.a = Min(1, t * 8) * (u >= 1 ? 0 : 1); break; }
                case 23: { int y = i % 5, k = i / 5; double u = Git(t * 1.15 - y * .03); o.k = 1; o.x = -3 + 6 * u - k * .5 - (y & 1) * .22; o.y = .35 + y * .43 + Sin(o.x * 2 + y) * .1; o.z = 0; o.s = .36; o.e = 1; o.r = Sin(o.x * 3 + i) * .18; o.a = Max(0, Min(1, (3.1 - Abs(o.x)) * 1.6) * Son(t, .85)); break; }
                case 24: { double a = 1.15 * Cos(t * 9 + i * .55) * (1 - t * .25), L = 1.05 + i * .24; o.k = 1; o.x = Sin(a) * L; o.y = 2.75 - Cos(a) * L; o.z = i * .03; o.s = .74 - i * .03; o.r = -a; o.a = (1 - i * .15) * Min(1, t * 8) * Son(t); break; }
                case 25: { int k = i % 4, s = i / 4; double b = (s * 4 + k * 3 % 4) * .035, u = Kis((t - b) / .16), g = t > .78 ? Kes(t * 22 + s * .25) < .5 ? 0 : 1 : 1; o.k = 1; o.x = (k - 1.5) * .47; o.y = .27 + s * .47 + 3 * (1 - u * u) + (u >= 1 ? .05 * Abs(Sin((t - b) * 40)) * Max(0, 1 - (t - b - .16) * 8) : 0); o.z = 0; o.s = .46; o.r = 0; o.a = u <= 0 ? 0 : g * Son(t, .92); break; }
                case 26: { double u = Kis((t - S1 * .4) / .6); o.k = 1; o.x = ((double)i / (n - 1) - .5) * 2.8; o.y = -.2 + 3.6 * u * u + .6 * u; o.z = 0; o.s = .42; o.u = 1.35; o.r = 0; o.a = Min(1, u * 6) * Min(1, (1 - u) * 3); break; }
                case 27: { int k = i < 8 ? 0 : 1; double a = (i % 8 + k * .5) / 8 * TAU + t * .5, u = Asi(Kis(t * 2.6 - k * .25)), r = (k == 1 ? .62 : 1.12) * u; o.k = 1; o.x = Sin(a) * r; o.y = 1.15 + Cos(a) * r; o.z = -k * .02; o.s = (k == 1 ? .5 : .66) * u; o.r = a; o.a = Son(t, .7); break; }
                case 28: { double u = (double)i / (n - 1), a = u * PI, g = Kis(t * 3 - u * 1.1); o.k = 1; o.x = -Cos(a) * 1.65; o.y = .25 + Sin(a) * 1.9; o.z = 0; o.s = .36 * Asi(g); o.r = a - PI / 2; o.a = g * Kis((1.35 - t * 1.05 - (1 - u) * .35) * 4); break; }
                case 29: { double u = S1, a = S2 * TAU + t * (2.2 + 3 * (1 - u)), r = (.35 + 1.9 * S3) * Cik(t * 1.7), b = Kes(u - t * .55); o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = .1 + b * 2.7; o.s = .085 + .11 * Has(i, 7); o.r = t * 6 + i; o.a = Min(1, t * 7) * Min(1, b * 8) * Min(1, (1 - b) * 5) * Son(t, .75); break; }
                case 30: { int k = i % 3; double u = Kes(i / 3 / (n / 3.0) + t * 1.15), a = u * 7.5 + k * TAU / 3 + t * 11, r = (.35 + 1.35 * u + (S1 - .5) * .5) * Min(1, t * 3.4) * (1 + 1.2 * Git((t - .68) * 3)); o.x = Cos(a) * r; o.z = Sin(a) * r; o.y = .05 + u * 2.9 + (S2 - .5) * .35; o.s = .10 + .13 * S3; o.u = 1.5; o.r = -1.1 + (Has(i + 5, 1) - .5); o.a = Min(1, t * 6) * Min(1, u * 6) * Min(1, (1 - u) * 4) * Son(t, .74); break; }
                case 31: { bool ilk = i < 20; double a = i * 2.4, b = ilk ? .10 : .62, u = Kis((t - b) / (ilk ? .5 : .38)), d = (.5 + S1 * 1.7) * Cik(u); o.x = Cos(a) * d; o.z = Sin(a) * d; o.y = Max(.06, (ilk ? .2 : 1.5) + (ilk ? 2.4 : 1.2) * Cik(u * 1.4) * (.5 + S2 * .6) - 2.3 * u * u); o.s = .15 + .13 * S3; o.e = .35 + .65 * Abs(Cos(t * 23 + i)); o.r = a + u * (S1 - .5) * 16; o.a = t < b ? 0 : 1 - Git((u - .8) * 5); break; }
                case 32: { int k = i / 9, j = i % 9; double g = Kis(t * 4 - k * .35 - j * .06), d = Pow(Kis((t - .58) / .42), 2); o.k = 1; o.x = (j / 8.0 - .5) * 3.4 * ((k & 1) == 1 ? 1 : -1); o.y = .75 + k * .5 + (k - 1) * o.x * .35 - d * 2.2 * (.5 + S1); o.z = 0; o.s = .28 * g; o.r = d * 6 * (S2 - .5); o.a = g * (1 - d); break; }
            }
        }
        static double Zikzak(int q, int k, double f) => (k - 1) * .75 * (1 - q / 8.0) * .8 + (q != 0 ? (Has(q + k * 9, f) - .5) * .7 : 0);

        /// <summary>Amblemin j. kopyası. h: AmblemAdlari'ndaki sıra.</summary>
        public static void Amblem(int h, int j, double t, ref EfektParcasi o)
        {
            switch (h)
            {
                case 0: { double c = Cos(t * 13); o.y = 1.05 + 1.05 * Cik(t); o.s = 1.15 * Asi(t * 4); o.e = Max(.06, Abs(c)); o.a = Son(t); break; }
                case 1: { double u = Kis(t / .15), z = Kis((t - .15) / .14); o.y = 4 - 2.75 * u * u - .28 * Sin(z * PI); o.s = 1.35; o.u = u < 1 ? 1.25 : 1 - .42 * Sin(z * PI); o.e = u < 1 ? .85 : 1 + .4 * Sin(z * PI); o.a = Son(t, .6); break; }
                case 2: o.y = 1.35; o.s = 1.45 * Yay(t * 1.8) * (1 - Git((t - .75) * 4)); o.a = 1; break;
                case 3: { double a = Sin(t * 13) * .7 * (1 - t); o.x = -Sin(a) * .9; o.y = 2.5 - Cos(a) * .95 + t * .2; o.r = a; o.s = 1.2 * Asi(t * 5); o.a = Son(t); break; }
                case 4: { int k = t < .6 ? 1 : 0; o.x = k * Sin(t * 97) * .11; o.y = 1.2 + k * Sin(t * 83) * .08 + Pow(Max(0, t - .6), 1.4) * 5; o.r = k * Sin(t * 71) * .12; o.s = 1.3; o.a = Min(1, t * 9) * Son(t, .65); break; }
                case 5: { double q = t - j * .12; o.y = 1.25 + t * .3; o.s = .55 + 2.5 * Cik(q); o.a = q < 0 ? 0 : Pow(1 - Kis(q), 1.4) * (j != 0 ? .5 : 1); break; }
                case 6: { int y = j != 0 ? 1 : -1; double u = 1 - Cik(t / .32); o.x = y * u * 2.1; o.y = 1.3; o.r = y * u * 1.6; o.e = 1; o.s = 1.25 * (1 + .35 * Sin(PI * Kis((t - .3) / .2))); o.a = (j != 0 && t > .32 ? 0 : Min(1, t * 9)) * Son(t, .65); break; }
                case 7: { int y = j != 0 ? 1 : -1; double u = Git((t - .34) / .55); o.x = y * u * .85; o.y = 1.35 - u * .3; o.r = y * u * 1.1; o.s = 1.35 * Asi(t * 5); o.q = j + 1; o.a = Son(t, .6); break; }
                case 8: { double k = Pow(Abs(Sin(t * PI * 3)), 5); o.y = 1.3; o.s = (1.05 + .55 * k) * Asi(t * 6); o.a = (.7 + .3 * k) * Son(t, .8); break; }
                case 9: { double q = Kis(t - j * .05), x = q < .5 ? -3 + 3 * Cik(q * 2) : 3 * Pow(q * 2 - 1, 3); o.x = x; o.y = 1.35 + .12 * Sin(q * 9); o.r = -x * .12; o.s = 1.25; o.a = (j != 0 ? .35 : 1) * Kis((3 - Abs(x)) * 1.5); break; }
                case 10: { double q = Kis(t * 1.05 - j * .07); o.x = -1.5 + 3 * q; o.y = -.4 + 9.4 * q * (1 - q); o.r = -1 + 2 * q; o.s = 1.15; o.a = (j != 0 ? .35 : 1) * Min(1, q * 7) * Min(1, (1 - q) * 7); break; }
                case 11: o.y = .9 + Cik(t) * (.35 + j * .42); o.s = 1.2 - j * .14; o.a = (1 - j * .24) * Min(1, t * 7) * Son(t, .6); break;
                case 12: { double u = Kis(t / .62); o.y = 1 + 5.2 * u * (1 - u) + .3; o.u = Max(.06, Abs(Cos(u * PI * 3))); o.s = 1.2; o.a = Son(t); break; }
                case 13: { double u = Yay(t * 1.6), g = 1 - Git((t - .78) * 4.5); o.s = 1.5; o.u = Max(.02, u * g); o.y = .75 * u * g; o.a = 1; break; }
                case 14: { double u = Cik(t * 2.1); o.y = 1.3; o.s = 3.4 - 2.15 * u; o.r = (1 - u) * 8; o.a = Min(1, t * 3.5) * Son(t, .7); break; }
                case 15: { double f = Math.Floor(t * 16), k = Has(f, j + 3) - .5; o.x = j != 0 ? k * .5 : Has(f, 8) > .8 ? k : 0; o.y = 1.3 + (j != 0 ? (Has(f, j + 6) - .5) * .16 : 0); o.s = 1.25 * Min(1, t * 9); o.w = j; o.a = (j != 0 ? .6 : Has(f, 11) > .16 ? 1 : .2) * Son(t, .75); break; }
            }
        }

        /// <summary>Düz amblem yerine 3B sahnesi olan desen (vitrin50.js VITRIN; M416.6 kelebek sahnesidir).</summary>
        public static bool Vitrin(string id) => Kelebekli(id) || Array.IndexOf(SilahGorunum.Vitrin, id) >= 0;
        /// <summary>Sahnesi kelebek sürüsü olan desen (Kelebek Kraliçesi M416 ve Pembe Cabrio).</summary>
        public static bool Kelebekli(string id) => id == "M416.6" || id == "a.PembeCabrio";
        /// <summary>Öldürme efektinin süresi (sn): vitrin sahnelerinde kendi süresi.</summary>
        public static double SureBul(string id) { switch (id) { case "M416.1": case "M416.5": return 2.3; case "AKM.5": return 2.4; case "M416.6": case "a.PembeCabrio": return 2.6; default: return Sure; } }
        /// <summary>Öldürme efektinin bir karesi. az: parça oranı (uzakta yarısı, düşük grafikte .6).</summary>
        public static void Kare<T>(EfektBilgi E, double t, T f, double az = 1) where T : IEfektYazici
        {
            int h = Math.Max(0, Array.IndexOf(Ad, E.hareket)), H = Tane[h], n = Math.Max(3, (int)(H * az));
            var o = EfektParcasi.Yeni; double b = Cik(t * 2.6); o.y = .06; o.m = 1; o.s = 3.1 * b; o.r = t * (E.yer == "pen" || E.yer == "las" || E.yer == "cat" ? 0 : 1.6); o.a = .95 * Min(1, t * 9) * Son(t, .6); o.goz = E.YerGoz; o.c = 1; f.Yaz(o);
            if (t < .22) { o = EfektParcasi.Yeni; o.y = 1.05; o.s = 1.2 + t * 9; o.a = .85 * (1 - t / .22); o.goz = "par"; f.Yaz(o); }
            for (int i = 0; i < n; i++)
            {
                o = EfektParcasi.Yeni; Hareket(h, (int)(i * (az < 1 ? (double)H / n : 1)), az < 1 ? H : n, t, ref o); if (o.a <= .01 || o.s <= .01) continue;
                o.goz = E.parca; o.c = i % 3 == 2 ? 2 : 0; f.Yaz(o);
            }
            if (Vitrin(E.id)) return;   // vitrin desenlerinde düz amblemin yerine 3B sahne geçer
            int am = Math.Max(0, Array.IndexOf(AmblemAd, E.amblemHareket));
            for (int j = AmblemTane[am] - 1; j >= 0; j--) { o = EfektParcasi.Yeni; Amblem(am, j, t, ref o); if (o.a <= .01) continue; o.k = 1; o.on = true; o.goz = E.amblem; o.c = o.w; f.Yaz(o); }
        }

        static int IsabetPayi(string h) { switch (h) { case "hal": case "isn": case "sar": case "yag": case "yan": case "fis": case "kur": return 7; case "cap": return 3; default: return 6; } }
        /// <summary>İsabet efektinin bir karesi: aynı hareketin küçük, kısa hâli; merkez vurulan noktadır.</summary>
        public static void Isabet<T>(EfektBilgi E, double t, T f) where T : IEfektYazici
        {
            int h = Math.Max(0, Array.IndexOf(Ad, E.isabetHareket)); bool vt = Vitrin(E.id), cap = E.isabetHareket == "cap"; int n = vt ? 12 : IsabetPayi(E.isabetHareket), N = cap ? 5 : Tane[h]; EfektParcasi o;
            if (t < .5) { o = EfektParcasi.Yeni; o.s = .16 + t * .7; o.a = .75 * (1 - t * 2); o.goz = "par"; o.c = 1; f.Yaz(o); }
            for (int i = 0; i < n; i++)
            {
                o = EfektParcasi.Yeni; Hareket(h, cap ? i : i * N / n, N, .06 + t * .9, ref o); if (o.a <= .01) continue;
                o.x *= .27; o.z *= .27; o.y = (o.y - 1.1) * .27; o.s *= .44; o.goz = vt && i % 2 == 1 ? E.parca : E.isabetParca; o.c = i % 3 == 2 ? 2 : 0; f.Yaz(o);
            }
        }
    }
}
