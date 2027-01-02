using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Engelden geçme ve tırmanma planı (web/aliTir.js tirPlan, tirYer, tirAn): ölçüden kalçanın yolunu ve süreyi çıkarır. Kök = kalça − 1 m; gövdenin gerçek yeri budur, ışınlanma yoktur.
    /// Oyuncuda ve ağdaki öteki oyuncularda aynı plan çalışır.
    /// </summary>
    public sealed class TirmanPlani
    {
        // aliTir.js H0, TIR
        public static double Uzak => HareketHizi.TirUzak; public static double EnUzak => HareketHizi.TirEnUzak; public static double Aci => HareketHizi.TirAci;
        public const double H0 = 1, UzakHiz = .12, GecisH = 1.4, AlcakH = .8, OrtaH = 1.15, TirAlcak = .95, TirOrta = 1.5;

        public Engel o; public EngelTipi tip;
        public double h, w, s, g, psi, nx, nz, lx, lz, x, z, U, yuz, hiz, e0, e1, sure, kalk;
        public bool kos, yuru, tek, dus, sag;
        /// <summary>Web'in ağ ve ses adı (Pencere_Gec, Kenar_Cik, Climb_1m).</summary>
        public string klip;
        /// <summary>Klip/tir.glb içindeki kayıt; t/süre ile oynatılır.</summary>
        public string kayit;
        /// <summary>El teması: [0] sol, [1] sağ. t0 değme, t1 bırakma, d duvar yüzünden uzaklık, r uzanma süresi; yükseklik üst yüzeydedir.</summary>
        public readonly ElTemasi[] EL = new ElTemasi[2];
        public struct ElTemasi { public bool var; public double t0, t1, d, r; public bool asil; }
        /// <summary>Klibin bu anahtardaki evresi (Tools/Animasyon/ali_hareket): gövde engele değişik uzaklıktan başlasa da el kenara klipteki anda değer. Boşsa klip süreyle düz oynar.</summary>
        double[] E;
        readonly List<double> T = new List<double>(10), D = new List<double>(10), Y = new List<double>(10);

        /// <summary>Hareketin başladığı uzaklık: gövdenin ortası duvarın ön yüzüne bu kadar kalınca.</summary>
        public static double Basla(Engel o) => o.tip == EngelTipi.Pencere && o.h <= GecisH ? .75 : o.h > (o.tip == EngelTipi.Tirman ? TirAlcak : GecisH) ? .55 : 9;
        void Ek(double t, double d, double y) { T.Add(t); D.Add(d); Y.Add(y); }

        public static TirmanPlani Yap(Engel o, Nokta P, double hiz, bool sag)
        {
            bool tirman = o.tip == EngelTipi.Tirman, pen = o.tip == EngelTipi.Pencere;
            double yuz = o.yuz, w = tirman ? 9 : Math.Max(.04, o.uc - yuz), h = o.h, psi = o.yaw + HM.PI, nx = Math.Sin(psi), nz = Math.Cos(psi), lx = nz, lz = -nx, D0 = Math.Max(.2, yuz), yb = H0 - h;
            bool kos = hiz > 2.6, yuru = !kos && hiz > .6;
            var T = new TirmanPlani
            {
                o = o, tip = o.tip, h = h, w = w, s = o.s, g = o.P3.y, psi = psi, nx = nx, nz = nz, lx = lx, lz = lz, x = P.x + nx * yuz, z = P.z + nz * yuz, U = (o.P3.x - P.x) * lx + (o.P3.z - P.z) * lz,
                yuz = yuz, kos = kos, yuru = yuru, hiz = hiz, e0 = hiz, sag = sag, klip = pen ? "Pencere_Gec" : tirman && h > TirAlcak || h > GecisH ? "Kenar_Cik" : "Climb_1m"
            };
            if (pen && h <= GecisH && !HareketHizi.Web)
            {   // pencere: 0,75 m kala başlar; bir el eşikte, bacaklar yandan geçer, duvarın öbür yüzünden 0,80 m ileride çömelerek iner
                double v = kos ? HM.Kis(hiz * .65, 2.6, 3.3) : yuru ? 2.4 : 2.1, yc = Math.Max(.36, yb + .05), db = -Math.Min(D0, .75), d2 = Math.Max(db * .8, -.30), y2 = Math.Max(yb + .04, yc - .34), y3 = Math.Max(.42, yc + .05), dus = o.s - o.P3.y, inis = double.IsNaN(o.inis) ? .42 : o.inis; bool yer = dus <= 1.25;
                double t1 = Math.Max(kos ? 0 : yuru ? .05 : .12, (D0 + db) / Math.Max(1.6, v)), t2 = t1 + Math.Max(Math.Max((d2 - db) / (v * .85), (y2 - yb) * (kos ? .3 : .4)), .1), t3 = t2 + Math.Max(Math.Max((w / 2 - d2) / v, (y3 - y2) * (kos ? .34 : .46)), .12), t4 = t3 + (w / 2 + .27) / (v * 1.1), d5 = w + inis - (yer ? .14 : 0), t5 = t4 + Math.Max((d5 - w - .27) / (v * 1.1), .1);
                T.Ek(0, -D0, yb); T.Ek(t1, db, yb - (kos ? 0 : yuru ? .04 : .1)); T.Ek(t2, d2, y2); T.Ek(t3, w / 2, y3); T.Ek(t4, w + .27, Math.Max(.3, yb)); T.Ek(t5, d5, yer ? H0 - dus : .26); if (yer) T.Ek(t5 + .14 / (v * .8), w + inis, H0 - dus);
                T.E = kos ? EPenKos : EPenDur; T.sure = T.T[T.T.Count - 1]; T.e1 = kos ? Math.Min(v * 1.05, hiz) : 1; T.dus = true; T.indi = yer; T.kalk = t2;
                T.EL[1] = new ElTemasi { var = true, t0 = t2, r = t2 - t1, t1 = t3 + .01, d = Math.Min(w * .5, .1) };
                T.kayit = kos ? "Pencere_Kos" : "Pencere_Dur";
            }
            else if (!tirman && h <= GecisH)
            {   // üstünden geçme
                bool tek = T.tek = !pen && kos && h < OrtaH;
                double vm = kos ? HM.Kis(hiz * .82, 2.9, pen ? 4 : 5) : yuru ? 2.5 : 2.2, yc = Math.Max(.36, yb + .05), yo = Math.Max(pen ? .4 : .44, yb + .07), ye = Math.Max(.26, yb), db = -Math.Min(D0, tek ? .62 : .52);
                double cok = kos ? 0 : yuru ? .05 : .13, t1 = Math.Max(cok, (D0 + db) / Math.Max(1.6, vm)), t2 = t1 + Math.Max(Math.Max((-db - .04) / vm, (yc - Math.Min(yb, 0)) * (kos ? .26 : .38)), .15), t3 = t2 + (w / 2 + .04) / vm, t4 = t3 + (w / 2 + .42) / vm;
                T.Ek(0, -D0, yb);
                if (!(t1 < .02)) T.Ek(t1, db, yb - (kos ? .02 : yuru ? .04 : .12));
                T.Ek(t2, -.04, yc); T.Ek(t3, w / 2, yo); T.Ek(t4, w + .42, ye);
                T.sure = t4; T.e1 = kos ? Math.Min(vm * 1.05, hiz) : 2.1; T.dus = true;
                int e = sag ? 1 : 0; double a = Math.Max(h > OrtaH ? .2 : .14, t1);
                T.EL[e] = new ElTemasi { var = true, t0 = a, r = a, t1 = t2 + .015, d = Math.Min(w * .5, .15) };
                if (!tek) T.EL[1 - e] = new ElTemasi { var = true, t0 = a + .02, r = a + .02, t1 = t2 + .035, d = Math.Min(w * .5, .15) };
                T.kalk = t1 + (t2 - t1) * .3;
                T.kayit = pen ? kos ? "Pencere_Kos" : "Pencere_Dur" : kos ? h >= OrtaH ? "Engel_KosYuksek" : sag ? "Engel_Kos_S" : "Engel_Kos_L" : yuru ? sag ? "Engel_Yuru_S" : "Engel_Yuru_L" : "Engel_Dur";
            }
            else if (tirman && h <= TirAlcak)
            {   // alçak: ayağını koyup çıkar
                double vm = kos ? HM.Kis(hiz * .7, 2.4, 4) : yuru ? 1.9 : 1.6, son = o.d2 - yuz, ug = o.P3.y - o.s, t1 = Math.Max(kos ? .02 : .12, (D0 - .42) / vm), t2 = t1 + (kos ? .2 : .27), t3 = t2 + (kos ? .22 : .32); int a = sag ? 1 : 0;
                T.Ek(0, -D0, yb); T.Ek(t1, -Math.Min(D0 - .001, .42), yb - .04); T.Ek(t2, -.1, Math.Max(yb + .12, .52)); T.Ek(t3, son, H0 + ug);
                T.sure = t3; T.e1 = kos ? 3 : .4; T.kalk = t1;
                double e = Math.Max(.13, t1 - .02);
                T.EL[1 - a] = new ElTemasi { var = true, t0 = e, r = e, t1 = t2 - .03, d = .1 };
                if (!kos) T.EL[a] = new ElTemasi { var = true, t0 = e + .02, r = e + .02, t1 = t2 - .03, d = .1 };
                T.kayit = kos ? "Tir_Alcak_Kos" : "Tir_Alcak_Dur";
            }
            else
            {   // orta ve yüksek: kenara tutunur, kendini çeker, dizini koyar, doğrulur (dar duvarsa öbür yana aşar)
                bool asil = h > TirOrta; double ya = Math.Max(asil ? -.86 : -.62, yb + .04), dA = asil ? -.42 : -.4, son = tirman ? o.d2 - yuz : 0, hz = kos ? .8 : 1;
                if (!HareketHizi.Web) { T.Tirmanis(D0, yb, ya, dA, son, hz, asil, tirman, kos); goto Bit; }
                double t1 = HM.Kis((D0 + dA) / 3, asil ? .22 : .17, .3), t2 = t1 + Math.Max(.12, Math.Sqrt(Math.Max(0, ya - yb)) * .36) * hz, t3 = t2 + (asil ? .14 : .03) * hz, t4 = t3 + Math.Max(kos ? .13 : .16, (.02 - ya) * (asil ? .52 : .42) * hz), t5 = t4 + .24 * hz;
                T.Ek(0, -D0, yb); T.Ek(t1, Math.Max(-D0 + .001, dA - .06), yb - (asil ? .13 : .08)); T.Ek(t2, dA, ya); T.Ek(t3 + .001, dA + .005, ya + .01); T.Ek(t4, -.31, .02); T.Ek(t5, .0, .4);
                double q = Math.Max(.17, t2 - (asil ? .01 : .05)), b = t5 + (tirman ? .04 : 0);
                T.EL[0] = new ElTemasi { var = true, t0 = q, r = q, t1 = b, d = .1, asil = true };
                T.EL[1] = new ElTemasi { var = true, t0 = q + .02, r = q + .02, t1 = b + .04, d = .1, asil = true };
                T.kalk = t1 + (t2 - t1) * .35;
                if (tirman)
                {
                    double t6 = t5 + .16 * hz, t7 = t6 + (kos ? .3 : .4);
                    T.Ek(t6, .2, .56); T.Ek(t7, son, H0 + o.P3.y - o.s); T.sure = t7; T.e1 = kos ? 2 : .2;
                    T.kayit = asil ? kos ? "Tir_Yuksek_Kos" : "Tir_Yuksek_Dur" : kos ? "Tir_Orta_Kos" : "Tir_Orta_Dur";
                }
                else
                {
                    double t6 = t5 + (w / 2 + .1) / 1.7, t7 = t6 + (w / 2 + .42) / 2.1;
                    T.Ek(t6, w / 2 + .02, .5); T.Ek(t7, w + .42, .2); T.sure = t7; T.e1 = 1.8; T.dus = true;
                    T.EL[0].t1 = t5 + .02; T.EL[1].t1 = t5 + .05;
                    T.kayit = kos ? "Duvar_Kos" : "Duvar_Dur";
                }
            }
            Bit:
            // çakışan anahtarlar atılır (karşılaştırma özgün listeyle yapılır)
            if (T.E != null) T._e.Add(T.E[0]); double once = T.T[0]; int n = T.T.Count, y = 1;
            for (int i = 1; i < n; i++) { double t = T.T[i]; if (t > once + 1e-4) { T.T[y] = t; T.D[y] = T.D[i]; T.Y[y] = T.Y[i]; if (T.E != null) T._e.Add(T.E[i]); y++; } once = t; }
            T.T.RemoveRange(y, n - y); T.D.RemoveRange(y, n - y); T.Y.RemoveRange(y, n - y);
            return T;
        }

        // kliplerin anahtar evreleri: hareketler.py'deki örnek engelin (pencere 0,90 m, duvar 1,80 / 1,25 / 1,60 m) plan süreleri
        static readonly double[] EPenKos = { 0, 0, 0.2872, 0.5178, 0.7127, 0.905, 1 }, EPenDur = { 0, 0.1203, 0.373, 0.5758, 0.7472, 0.9165, 1 }, EYukDur = { 0, 0.1066, 0.1812, 0.2669, 0.4991, 0.6377, 0.7656, 1 }, EYukKos = { 0, 0.1308, 0.204, 0.2883, 0.5162, 0.6522, 0.7777, 1 }, EOrtaDur = { 0, 0.1042, 0.2014, 0.2368, 0.3472, 0.5278, 0.6944, 1 }, EOrtaKos = { 0, 0.128, 0.2235, 0.2585, 0.3686, 0.5461, 0.7099, 1 }, EDuvDur = { 0, 0.1338, 0.2275, 0.3353, 0.552, 0.7259, 0.8263, 1 }, EDuvKos = { 0, 0.1518, 0.2368, 0.3348, 0.5312, 0.6891, 0.803, 1 };
        readonly List<double> _e = new List<double>(8);
        /// <summary>Pencereden sonra yere inerek biter (düşmez).</summary>
        public bool indi;

        // duvar: 0,55 m kala başlar; iki el kenarda asılır, kendini çeker, dizini koyar, çömelerek doğrulur (dar duvarsa öbür yana aşar)
        void Tirmanis(double D0, double yb, double ya, double dA, double son, double hz, bool asil, bool tirman, bool kos)
        {
            double t1 = HM.Kis((D0 - .55) / 3, asil ? .2 : .15, .3), t2 = t1 + Math.Max(.14, Math.Sqrt(Math.Max(0, ya - yb)) * .36) * hz, t3 = t2 + (asil ? .16 : .05) * hz, t4 = t3 + Math.Max(kos ? .13 : .16, (.02 - ya) * (asil ? .56 : .46) * hz), t5 = t4 + .26 * hz, t6, t7;
            Ek(0, -D0, yb); Ek(t1, Math.Max(-D0 + .001, -.55), yb - (asil ? .13 : .08)); Ek(t2, dA, ya); Ek(t3 + .001, dA + .005, ya + .01); Ek(t4, -.31, .02); Ek(t5, .0, .4);
            if (tirman) { t6 = t5 + .24 * hz; t7 = t6 + (kos ? .34 : .44); Ek(t6, .22, .56); Ek(t7, son, H0 + o.P3.y - o.s); e1 = kos ? 2 : .2; E = asil ? kos ? EYukKos : EYukDur : kos ? EOrtaKos : EOrtaDur; kayit = asil ? kos ? "Tir_Yuksek_Kos" : "Tir_Yuksek_Dur" : kos ? "Tir_Orta_Kos" : "Tir_Orta_Dur"; }
            else { t6 = t5 + (w / 2 + .1) / 1.5; t7 = t6 + (w / 2 + .42) / 2.1; Ek(t6, w / 2 + .04, .5); Ek(t7, w + .42, .2); e1 = 1.8; dus = true; E = kos ? EDuvKos : EDuvDur; kayit = kos ? "Duvar_Kos" : "Duvar_Dur"; }
            sure = t7; kalk = t1 + (t2 - t1) * .35; for (int i = 0; i < 2; i++) EL[i] = new ElTemasi { var = true, t0 = t2 - .01, r = (t2 - t1) * .8, t1 = t5 + .01, d = .1, asil = true };
        }

        /// <summary>Klibin t anındaki evresi (0–1).</summary>
        public double Evre(double t) => sure <= 0 ? 1 : _e.Count < 2 ? HM.Kis(t / sure, 0, 1) : Egri(T, _e, t, (_e[1] - _e[0]) / (T[1] - T[0]), (_e[_e.Count - 1] - _e[_e.Count - 2]) / (T[T.Count - 1] - T[T.Count - 2]));

        // taşmayan kübik eğri; e0/e1: uçlardaki hız
        static double Egri(List<double> T, List<double> V, double t, double e0, double e1)
        {
            int n = T.Count; if (t <= T[0]) return V[0]; if (t >= T[n - 1]) return V[n - 1];
            int i = 0; while (t > T[i + 1]) i++;
            double h = T[i + 1] - T[i], x = (t - T[i]) / h, x2 = x * x, x3 = x2 * x;
            return (2 * x3 - 3 * x2 + 1) * V[i] + (x3 - 2 * x2 + x) * h * Mey(T, V, i, n, e0, e1) + (3 * x2 - 2 * x3) * V[i + 1] + (x3 - x2) * h * Mey(T, V, i + 1, n, e0, e1);
        }

        static double Mey(List<double> T, List<double> V, int k, int n, double e0, double e1)
        {
            if (k == 0) return e0; if (k == n - 1) return e1;
            double a = (V[k] - V[k - 1]) / (T[k] - T[k - 1]), b = (V[k + 1] - V[k]) / (T[k + 1] - T[k]);
            if (a * b <= 0) return 0;
            double h0 = T[k] - T[k - 1], h1 = T[k + 1] - T[k], w1 = 2 * h1 + h0, w2 = h1 + 2 * h0;
            return (w1 + w2) / (w1 / a + w2 / b);
        }

        /// <summary>Kökün t anındaki yeri.</summary>
        public void Yer(double t, Nokta c)
        {
            double d = Egri(T, D, t, e0, e1), y = Egri(T, Y, t, 0, dus && !indi ? -.8 : 0), u = U * HM.Yum(0, sure * .55, t);
            c.x = x + nx * d + lx * u; c.z = z + nz * d + lz * u; c.y = s + y - H0;
        }

        /// <summary>Gerçek yere en yakın an (geri gitmez): başka oyuncunun gövdesi ağdan geldiği yerde çizilir, evre oradan okunur.</summary>
        public double An(Nokta P, double t0, double en, Nokta gecici)
        {
            double b = t0, m = 1e9;
            for (int i = 0; i <= 12; i++)
            {
                double t = Math.Min(sure, t0 + en * i / 12); Yer(t, gecici);
                double q = (P.x - gecici.x) * nx + (P.z - gecici.z) * nz, dy = P.y - gecici.y, e = q * q + dy * dy + i * 1e-5;
                if (e < m) { m = e; b = t; }
            }
            return b;
        }

        /// <summary>El temasının ağırlığı (0–1).</summary>
        public double ElPayi(int el, double t)
        {
            var e = EL[el]; if (!e.var || t < e.t0 - e.r || t > e.t1 + .1) return 0;
            return HM.Yum(e.t0 - e.r, e.t0, t) * (1 - HM.Yum(e.t1, e.t1 + .1, t));
        }
    }
}
