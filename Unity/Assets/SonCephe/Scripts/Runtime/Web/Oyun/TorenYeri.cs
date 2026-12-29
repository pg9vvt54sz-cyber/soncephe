using System;
using System.Collections.Generic;
using SonCephe.Web.Harita;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Zafer töreninin yeri (web/zafer55.js yerBul, yay): oyuncunun çevresinde düz, açık, kuru zemin ve kameranın engelsiz dönebildiği yay. Web koordinatı; motor bağımsız.
    /// Arama uzun sürebilir: <see cref="Ara"/> halka halka ilerler, çağıran kare bütçesiyle çevirir. Web çalı kümelerini de eler; çarpışma verisinde çalı olmadığından burada bakılmaz.
    /// </summary>
    public sealed class TorenYeri
    {
        const int DIL = 36; const double DA = 6.2832 / DIL;
        /// <summary>Kameranın yayı: uzaklık, dilim sayısı, ilk dilim, puan.</summary>
        public sealed class Yay { public double d, q; public int n, k; }
        public sealed class Yer { public double x, y, z; public Yay yay; }
        readonly HaritaCarpisma C; readonly Func<double, double, double, double> _zemin; readonly double _px, _py, _pz, _u0; readonly bool _kapali; readonly HashSet<int> _f = new HashSet<int>();
        public Yer Sonuc { get; private set; }

        /// <param name="zemin">(x, z, y): y + 0,45'ten yüksek olmayan en üst yüzey</param><param name="kapali">küçük harita: tavan olabilir</param>
        public TorenYeri(HaritaCarpisma c, Func<double, double, double, double> zemin, double px, double py, double pz, bool kapali) { C = c; _zemin = zemin; _px = px; _py = py; _pz = pz; _kapali = kapali; _u0 = kapali ? py + 2 : 400; }

        bool Islak(double x, double z) { if (!C.Buyuk) return false; bool B(double a, double b) => C.Suda(x + a, z + b) || _zemin(x + a, z + b, 400) < .25; return B(0, 0) || B(5, 0) || B(-5, 0) || B(0, 5) || B(0, -5); }
        bool Disarda(double x, double z) => C.Buyuk && C.Arazi.Sinir(x, z) > 0 || Math.Abs(x) > C.X - 1.5 || Math.Abs(z) > C.Z - 1.5;
        bool Engel(double x, double z, double y) { _f.Clear(); C.KutulariAl(x - .5, z - .5, x + .5, z + .5, _f); foreach (int i in _f) if ((C.Buyuk ? C.Ray[i] != 1 : C.Ray[i] == 0) && C.B[i * 6 + 5] > y + .3 && C.B[i * 6 + 4] < y + 7) return true; return false; } // web Ambar'ın çatısını da engel sayar ve hep oyuncunun durduğu yeri seçer; burada baş üstündeki çatı sayılmaz

        Yay YayBul(double ox, double oy, double oz)
        {
            var D = new double[DIL]; for (int k = 0; k < DIL; k++)
            {
                double dx = Math.Sin(k * DA), dz = Math.Cos(k * DA), m = 12.2; for (int j = 0; j < 2; j++) { double ax = ox + dx * .12, ay = oy + (j == 0 ? 1.2 : 6.5), az = oz + dz * .12, bx = ox + dx * 12.2 - ax, by = oy + 1.9 - ay, bz = oz + dz * 12.2 - az, l = Math.Sqrt(bx * bx + by * by + bz * bz); m = Math.Min(m, C.Isin(ax, ay, az, bx / l, by / l, bz / l, l) / l * 12.2); } D[k] = m - .7;
            }
            var F = new double[DIL]; for (int k = 0; k < DIL; k++) F[k] = Math.Min(D[k], Math.Min(D[(k + 1) % DIL], D[(k + DIL - 1) % DIL])); Yay son = null; double[] U = { 11.5, 10, 8.6, 7.4, 6.4, 5.4, 4.4, 3.4 };
            foreach (double d in U) { int n = 0, en = 0, ek = 0; for (int k = 0; k < DIL * 2 && en < DIL; k++) { if (F[k % DIL] >= d) { if (++n > en) { en = n; ek = k - n + 1; } } else n = 0; } if (en < 7) continue; var y = new Yay { d = d, n = en, k = ek % DIL, q = d + Math.Min(en, 18) / 6.0 }; if (son == null || y.q > son.q) son = y; } return son;
        }

        static readonly double[] R = { 1.4, 2.8, 5, 8 }, W = { 2, 1.4, .5, .22 };
        /// <summary>Her adımda bir aday bakılır; bitince Sonuc doludur.</summary>
        public IEnumerable<bool> Ara()
        {
            Yer iyi = null, yed = null; double ek = -1e9, ey = 1e9; int bak = 0; bool kucuk = _kapali; for (int h = 0; h < 60 && !(h > 13 && (iyi != null && ek > 4 || kucuk)); h++)
            {
                int n = h == 0 ? 1 : h < 14 ? 10 : 20; for (int i = 0; i < n; i++)
                {
                    yield return true; double r = h < 14 ? h * 2.6 : 36 + (h - 13) * 14, a = (double)i / n * 6.2832 + h * .4, x = _px + Math.Sin(a) * r, z = _pz + Math.Cos(a) * r; if (Disarda(x, z)) continue; double y = _zemin(x, z, _u0); if (!kucuk && Islak(x, z) || Engel(x, z, y) || C.Isin(x, y + .4, z, 0, 1, 0, 7) < 6.9) continue;
                    double e = 0, mx = 0; for (int j = 0; j < 4; j++) for (int k = 0; k < 8; k++) { double b = k * .7854, X = x + Math.Sin(b) * R[j], Y = z + Math.Cos(b) * R[j], d = Math.Abs(_zemin(X, Y, _u0) - y); e += Math.Min(4, d) * W[j]; if (R[j] < 3) mx = Math.Max(mx, d); if (R[j] < 6 && Engel(X, Y, y)) e += R[j] < 3 ? 2 : .4; }
                    e += r * .10 + (mx > .45 ? 12 : 0); if (e < ey) { ey = e; yed = new Yer { x = x, y = y, z = z }; } if (!(e < 5 + r * .1) || bak++ >= (kucuk ? 150 : 60)) continue; var g = YayBul(x, y, z); if (g == null) continue; double s = g.q - e * .8; var o = new Yer { x = x, y = y, z = z, yay = g }; if (s > ek) { ek = s; iyi = o; } if (g.d > 9 && g.n > 13 && e < 1.6 + r * .1) { Sonuc = o; yield break; }
                }
            }
            if (iyi != null) { Sonuc = iyi; yield break; } if (yed == null) yed = new Yer { x = _px, y = _zemin(_px, _pz, _u0), z = _pz }; yed.yay = YayBul(yed.x, yed.y, yed.z); Sonuc = yed;
        }

        /// <summary>Törenin yönü, direğin boyu ve kameranın yayı (zafer55.js Z.son).</summary>
        public static void Yerlesim(Yer y, double yon, bool kapali, out double yaw, out double boy, out bool tam, out double orta, out double gen)
        {
            yaw = yon; boy = 7.1; orta = gen = 0; tam = y.yay == null || y.yay.n >= DIL; if (kapali && y.yay != null) boy = Math.Min(7.1, Math.Max(4, 1.236 * y.yay.d - 1)); if (tam) return; gen = (y.yay.n - 1.4) * DA / 2; orta = (y.yay.k + (y.yay.n - 1) / 2.0) * DA; yaw = orta - gen - 1.85;
        }
    }
}
