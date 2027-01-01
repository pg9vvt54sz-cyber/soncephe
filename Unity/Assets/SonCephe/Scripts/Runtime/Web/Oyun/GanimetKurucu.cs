using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web.Harita;
using SonCephe.Web.Savas;

namespace SonCephe.Web.Oyun
{
    /// <summary>Maçın yerdeki eşyaları: sunucu aynı listeyi aynı tohumla çıkarır (sunucu/mac.js, web/game.js macGanimet çağrısı). Motora bağlı değildir.</summary>
    public static class GanimetKurucu
    {
        public static List<GanimetEsyasi> Al(HaritaPaketi veri, HaritaCarpisma c, uint tohum, bool duzelt = true)
        {
            var N = new List<double[]>(); foreach (var o in veri.L("ganimet")) N.Add(HaritaPaketi.Dizi(o)); bool cnk = c.Ad == "canakkale"; List<TunelObegi> T = null;
            if (cnk) { T = new List<TunelObegi>(); foreach (var o in veri.L("TGAN")) { var q = HaritaPaketi.Dizi(o); T.Add(new TunelObegi { X = q[0], Y = q[1], Z = q[2], Ux = q[3], Uz = q[4], Tur = q.Length > 5 ? (int)q[5] : 0 }); } }
            var L = Ganimet.Mac(tohum, new GanimetHaritasi { Nokta = N, X = c.X, Z = c.Z, Dis = 0, Cnk = cnk, Tunel = T, Dolu = c.AsilEngel });
            if (c.Ad == "ada") for (int i = 0; i < L.Count; i++) { var e = L[i]; e.Y = c.Zemin(e.X, e.Z, e.Y - .34); L[i] = e; }
            if (duzelt && c.Buyuk) { var h = new HashSet<int>(); var H = new HaritaCarpismaKoprusu(c, veri); for (int i = 0; i < L.Count; i++) { var e = L[i]; Duzelt(c, H, h, ref e); L[i] = e; } }
            return L;
        }

        // Sunucunun verdiği yer yamaçta toprağın altında ya da havada, duvarın ya da enkazın içinde kalabiliyor. Eşya yere indirilir, en yakın açık yere çekilir; alma isteği numarayladır, kayma sunucunun uzaklık payından (6 m, dikeyde 3,5 m) küçüktür.
        const double DikeyPay = 3.2;
        static void Duzelt(HaritaCarpisma c, HaritaCarpismaKoprusu H, HashSet<int> h, ref GanimetEsyasi e)
        {
            double y = H.Zemin(e.X, e.Z, e.Y + .1); if (System.Math.Abs(y - e.Y) > .1 && System.Math.Abs(y - e.Y) < DikeyPay) e.Y = y; if (!Gomulu(c, h, e.X, e.Y, e.Z)) return;
            for (double r = .3; r < 2.5; r += .3) for (int i = 0; i < 12; i++)
                {
                    double a = i * System.Math.PI / 6, x = e.X + System.Math.Cos(a) * r, z = e.Z + System.Math.Sin(a) * r, g = H.Zemin(x, z, e.Y + .1);
                    if (System.Math.Abs(g - e.Y) < .7 && !H.Derinde(x, z) && !Gomulu(c, h, x, g, z) && H.Sigar(x, g, z)) { e.X = x; e.Y = g; e.Z = z; return; }
                }
        }
        static bool Gomulu(HaritaCarpisma c, HashSet<int> h, double x, double y, double z)
        {
            h.Clear(); c.KutulariAl(x, z, x, z, h); y += .12; foreach (int i in h) { int j = i * 6; if (c.Ray[i] == 0 && x > c.B[j] - .05 && x < c.B[j + 1] + .05 && z > c.B[j + 2] - .05 && z < c.B[j + 3] + .05 && y > c.B[j + 4] && y < c.B[j + 5]) return true; }
            return false;
        }
    }
}
