using System;
using System.Collections.Generic;

namespace SonCephe.Web.Harita
{
    /// <summary>Çanakkale'nin kuru otları: maki56.js otlar() ile aynı karma sayılardan aynı yerler (motor bağımsız; mantik/OtTesti.cs web çıktısıyla karşılaştırır).</summary>
    public static class OtUretici
    {
        const int Y = 1000;
        public static double Gur(double x, double y, int s) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double a = x - i, b = y - j, u = a * a * (3 - 2 * a), v = b * b * (3 - 2 * b); return (WebSayi.KarMaki(i, j, s) * (1 - u) + WebSayi.KarMaki(i + 1, j, s) * u) * (1 - v) + (WebSayi.KarMaki(i, j + 1, s) * (1 - u) + WebSayi.KarMaki(i + 1, j + 1, s) * u) * v; }
        /// <summary>8 m'lik hücredeki ot adayı sayısı ve kuruluk (maki56.js otlar).</summary>
        public static int OtSayi(int i, int j, out double ku) { double k = Gur(i / 7.1, j / 7.1, 571) * .55 + Gur(i / 2.3, j / 2.3, 572) * .45; ku = .74 + Gur(i / 11.0 + 3, j / 11.0, 574) * .3; return k > .6 ? 21 : k > .52 ? 13 : k > .42 ? 6 : (int)(WebSayi.KarMaki(i, j, 573) * 4); }
        /// <summary>Aday otlar: x, z, en, boy, yön, kuruluk (web). var: elenmemiş mi.</summary>
        public static void OtUret(int i, int j, int bas, byte[] om, List<double> o)
        {
            double x0 = i * 8 - Y, z0 = j * 8 - Y, mx = 0, mz = 0; int n = OtSayi(i, j, out double ku);
            for (int m = 0; m < n; m++)
            {
                double r(int q) => WebSayi.KarMaki(i * 5 + m, j * 3 + q, 575); if (m % 3 == 0) { mx = r(1) * 8; mz = r(2) * 8; } if ((om[(bas + m) >> 3] >> ((bas + m) & 7) & 1) == 0) continue;
                double x = x0 + (m % 3 != 0 ? mx + (r(3) - .5) * 3.6 : mx), z = z0 + (m % 3 != 0 ? mz + (r(4) - .5) * 3.6 : mz), s = .8 + r(5) * .9; o.Add(x); o.Add(z); o.Add(s); o.Add(s * (.8 + r(6) * .5)); o.Add(r(7) * 6.283); o.Add(Math.Min(1, Math.Max(0, ku * 1.5 - .3 + (r(9) - .5) * .4)));
            }
        }
    }
}
