using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web.Harita;
using SonCephe.Web.Savas;

namespace SonCephe.Web.Oyun
{
    /// <summary>Maçın yerdeki eşyaları: sunucu aynı listeyi aynı tohumla çıkarır (sunucu/mac.js, web/game.js macGanimet çağrısı). Motora bağlı değildir.</summary>
    public static class GanimetKurucu
    {
        public static List<GanimetEsyasi> Al(HaritaPaketi veri, HaritaCarpisma c, uint tohum)
        {
            var N = new List<double[]>(); foreach (var o in veri.L("ganimet")) N.Add(HaritaPaketi.Dizi(o)); bool cnk = c.Ad == "canakkale"; List<TunelObegi> T = null;
            if (cnk) { T = new List<TunelObegi>(); foreach (var o in veri.L("TGAN")) { var q = HaritaPaketi.Dizi(o); T.Add(new TunelObegi { X = q[0], Y = q[1], Z = q[2], Ux = q[3], Uz = q[4], Tur = q.Length > 5 ? (int)q[5] : 0 }); } }
            var L = Ganimet.Mac(tohum, new GanimetHaritasi { Nokta = N, X = c.X, Z = c.Z, Dis = 0, Cnk = cnk, Tunel = T, Dolu = c.AsilEngel });
            if (c.Ad == "ada") for (int i = 0; i < L.Count; i++) { var e = L[i]; e.Y = c.Zemin(e.X, e.Z, e.Y - .34); L[i] = e; } return L;
        }
    }
}
