using System;
using System.Collections.Generic;

namespace SonCephe.Web.Harita
{
    /// <summary>Çanakkale 1915'in otu, gelinciği, sarı çiçeği ve yerdeki taşları: cnk1915.js otKare ile aynı sayılardan aynı yerler (motor bağımsız; mantik/OtTesti.cs web çıktısıyla karşılaştırır). Hangi adayın yola, suya, sipere ya da taşa denk geldiği için elendiği tek bitlik haritadan okunur.</summary>
    public static class Ot1915
    {
        public const int Kare = 16, Boy = 8; // kare kenarı (m) · kayıt: tür (0 ot, 1 gelincik, 2 sarı çiçek, 3-5 taş 1-3), x, z, cos, sin, ölçek, ton, aday sırası
        static double Gu(double x, double z, int s) { double a = Math.Floor(x), b = Math.Floor(z), u = x - a, v = z - b; return (WebSayi.Kar(a, b, s) * (1 - u) + WebSayi.Kar(a + 1, b, s) * u) * (1 - v) + (WebSayi.Kar(a, b + 1, s) * (1 - u) + WebSayi.Kar(a + 1, b + 1, s) * u) * v; }
        /// <summary>b: karelerin başı (-b…b-1), n: paketteki aday sayısı (telefon 150, yüksek ayrıntı 260), tas: kaçıncı adayların taş olduğu (telefon 8, yüksek ayrıntı 5). om: o aday sayısının ve taş sıklığının biti.</summary>
        public static void Uret(int i, int j, int b, int n, int tas, byte[] om, List<double> o)
        {
            if (i < -b || j < -b || i >= b || j >= b) return; long bas = ((long)(j + b) * (2 * b) + i + b) * n; double x0 = i * (double)Kare, z0 = j * (double)Kare; var r = new WebSayi.Zar((uint)(WebSayi.Kar(i, j, 1915) * 4e9));
            for (int q = 0; q < n; q++)
            {
                double x = x0 + r.Sonraki() * Kare, z = z0 + r.Sonraki() * Kare, a = r.Sonraki(), c = r.Sonraki(), d = r.Sonraki(); long k = bas + q; if ((om[k >> 3] >> (int)(k & 7) & 1) == 0) continue;
                if (q % tas == 0) { o.Add(c < .22 ? 4 : c < .6 ? 3 : 5); o.Add(x); o.Add(z); o.Add(Math.Cos(d * 6.28)); o.Add(Math.Sin(d * 6.28)); o.Add(.5 + a * a * .9); o.Add(.62 + c * .3); o.Add(q); continue; }
                double cg = Gu(x / 21, z / 21, 9); int t = cg > .60 && c < .30 ? 1 : cg < .33 && c < .16 ? 2 : 0; o.Add(t); o.Add(x); o.Add(z); o.Add(Math.Cos(d * 6.28)); o.Add(Math.Sin(d * 6.28)); o.Add((t == 0 ? .62 : t == 2 ? .42 : .55) + a * (t == 0 ? .55 : .35)); o.Add(.78 + c * .4); o.Add(q);
            }
        }
    }
}
