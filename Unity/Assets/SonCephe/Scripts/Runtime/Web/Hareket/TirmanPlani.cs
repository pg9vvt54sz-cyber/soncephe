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
        readonly List<double> T = new List<double>(10), D = new List<double>(10), Y = new List<double>(10);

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
            if (!tirman && h <= GecisH)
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
            // çakışan anahtarlar atılır (karşılaştırma özgün listeyle yapılır)
            double once = T.T[0]; int n = T.T.Count, y = 1;
            for (int i = 1; i < n; i++) { double t = T.T[i]; if (t > once + 1e-4) { T.T[y] = t; T.D[y] = T.D[i]; T.Y[y] = T.Y[i]; y++; } once = t; }
            T.T.RemoveRange(y, n - y); T.D.RemoveRange(y, n - y); T.Y.RemoveRange(y, n - y);
            return T;
        }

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
            double d = Egri(T, D, t, e0, e1), y = Egri(T, Y, t, 0, dus ? -.8 : 0), u = U * HM.Yum(0, sure * .55, t);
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
