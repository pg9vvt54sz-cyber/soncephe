using System;
using System.Collections.Generic;

namespace SonCephe.Web.Harita
{
    /// <summary>Çanakkale'de kameranın çevresine serpilen çakıllar (harabeciz126.js tasSer) ve kumdaki ayak izinin taban kabartması (ayakizi126.js taban): web'le aynı sayılar, motor bağımsız (mantik/OtTesti.cs karşılaştırır).</summary>
    public static class YakinUretici
    {
        public const int Hucre = 3, CakilEnCok = 170;
        /// <summary>Dikdörtgen alanlar: x0, x1, z0, z1. Yıkıntıların içi (0,5 m payla) ve karargâhın avlusu (2 m payla) boş kalır.</summary>
        public static bool Icinde(List<double[]> L, double x, double z, double pay) { for (int i = 0; i < L.Count; i++) { var r = L[i]; if (x > r[0] - pay && x < r[1] + pay && z > r[2] - pay && z < r[3] + pay) return true; } return false; }

        // harabeciz126.js gur: arazi.js'in karma sayısıyla (otlarınki maki56.js'in kendi karmasıdır)
        static double Gur(double x, double y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double a = x - i, b = y - j, u = a * a * (3 - 2 * a), v = b * b * (3 - 2 * b); return WebSayi.Kar(i, j, 101) * (1 - u) * (1 - v) + WebSayi.Kar(i + 1, j, 101) * u * (1 - v) + WebSayi.Kar(i, j + 1, 101) * (1 - u) * v + WebSayi.Kar(i + 1, j + 1, 101) * u * v; }

        /// <summary>Hücre (i, j)'nin çakılları: x, z, boy, tür, rx, ry, rz. Sipere, krater ve tele yakın olan, yıkıntı ve karargâhtaki elenir.</summary>
        public static void Cakil(int i, int j, SiperSorgu sp, List<double[]> harabe, double[] kale, List<double> o)
        {
            double y = Gur(i * .19, j * .19); int ad = y > .62 ? 4 : y > .46 ? 2 : WebSayi.Kar(i, j, 102) < .4 ? 1 : 0;
            for (int k = 0; k < ad; k++)
            {
                double R(int c) => WebSayi.Kar(i * 4 + k, j * 3 + c, 103); double x = (i + R(1)) * Hucre, z = (j + R(2)) * Hucre, b = R(3); b = .035 + b * b * b * .26;
                if (sp.Yakin(x, z, .7) || Icinde(harabe, x, z, .5) || x > kale[0] - 2 && x < kale[1] + 2 && z > kale[2] - 2 && z < kale[3] + 2) continue;
                o.Add(x); o.Add(z); o.Add(b); o.Add((int)(R(4) * 3)); o.Add((R(5) - .5) * .5); o.Add(R(6) * 6.28); o.Add((R(7) - .5) * .5);
            }
        }

        static readonly double[][] Gen = { new[] { 8, 0.0 }, new[] { 11, 9.0 }, new[] { 18, 15.5 }, new[] { 30, 19.5 }, new[] { 44, 20.2 }, new[] { 58, 17.5 }, new[] { 74, 13.4 }, new[] { 88, 13.2 }, new[] { 102, 14.6 }, new[] { 112, 12.2 }, new[] { 118, 6.5 }, new[] { 120, 0.0 } };
        static double Yari(int y) { for (int i = 1; i < Gen.Length; i++) if (y < Gen[i][0]) { double a = Gen[i - 1][0], p = Gen[i - 1][1], b = Gen[i][0], q = Gen[i][1]; return y < a ? 0 : p + (q - p) * (y - a) / (b - a); } return 0; }
        static double Yu(double a, double b, double v) { v = Math.Min(1, Math.Max(0, (v - a) / (b - a))); return v * v * (3 - 2 * v); }
        /// <summary>64×128 gri kabartma: 128 düz, koyu çukur, açık kenara yığılan kum.</summary>
        public static byte[] Taban()
        {
            const int W = 64, H = 128; var D = new byte[W * H];
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                double cx = 32 - 2.6 * Math.Sin((y - 8) / 112.0 * Math.PI) + (y < 40 ? (40 - y) * .07 : 0), u = Math.Abs(x - cx), d = -9; for (int k = -8; k <= 8; k++) { double w = Yari(y + k); if (w > 0) d = Math.Max(d, Math.Min(w - u, 9) - Math.Abs(k) * (w - u > 0 ? 0 : 1)); }
                double kn = 9; for (int k = 1; k <= 7; k++) if (Yari(y - k) < u || Yari(y + k) < u) { kn = k; break; }
                double ic = Math.Min(Yari(y) - u, kn), h; if (ic > 0) { h = -.62 * Yu(0, 5, ic); double tr = y < 72 ? (y + u * .45) % 9 : y > 90 ? y % 8 : 4; if (ic > 3) h += .2 * (1 - Yu(1.2, 2.6, Math.Abs(tr - 4.5) < 2.2 ? Math.Abs(tr - 4.5) : 3)); } else h = .42 * Math.Exp(-Math.Pow((-d - 2.2) / 2.4, 2));
                D[y * W + x] = (byte)Math.Max(0, Math.Min(255, Math.Round(128 + h * 127)));
            }
            return D;
        }
    }
}
