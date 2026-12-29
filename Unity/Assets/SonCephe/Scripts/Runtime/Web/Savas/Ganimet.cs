using System;
using System.Collections.Generic;

namespace SonCephe.Web.Savas
{
    /// <summary>Yerdeki ya da sandıktaki bir eşya. Konum web eksenindedir.</summary>
    public struct GanimetEsyasi { public string Id, Tur; public int Adet; public double X, Y, Z; }

    /// <summary>Tünel ya da sığınak öbeği (Çanakkale): yer, dizilme yönü, tür (0 can, 1 silah, 2 bomba ve sis).</summary>
    public struct TunelObegi { public double X, Y, Z, Ux, Uz; public int Tur; }

    /// <summary>Dağıtımın haritadan istedikleri (web/ganimet.js macGanimet).</summary>
    public sealed class GanimetHaritasi
    {
        /// <summary>Oda ortaları: x, y, z.</summary>
        public IReadOnlyList<double[]> Nokta = Array.Empty<double[]>();
        /// <summary>dolu(x, z, r, y): o yükseklikte engel var mı.</summary>
        public Func<double, double, double, double, bool> Dolu;
        public double X, Z;
        /// <summary>Açık alandaki eşya sayısı; null: alana göre hesaplanır.</summary>
        public int? Dis;
        /// <summary>Çanakkale kuralları (silah listesi, dürbün dönüşümü).</summary>
        public bool Cnk;
        public IReadOnlyList<TunelObegi> Tunel;
    }

    /// <summary>Yağma dağılımı ve sandık içeriği (web/ganimet.js; sunucu/ganimet.js ile aynı dosya). Rastgele sayıların çekilme sırası değiştirilmez.</summary>
    public static class Ganimet
    {
        /// <summary>Eklentiler, tanım sırasıyla (EK_YUVA).</summary>
        public static readonly string[] Ekler = { "susturucu", "telafi", "alev", "dikey", "acili", "genis", "hizli", "dipcik" };
        static readonly string[] EkYuvasi = { "namlu", "namlu", "namlu", "kabza", "kabza", "sarjor", "sarjor", "dipcik" };
        /// <summary>Eklentinin silahtaki yuvası; eklenti değilse null.</summary>
        public static string EkYuva(string ek) { int i = Array.IndexOf(Ekler, ek); return i < 0 ? null : EkYuvasi[i]; }

        static readonly string[] LootRnd = { "med", "bandaj", "bandaj", "enerji", "m_M416", "m_M416", "m_AKM", "m_AKM", "m_Uzi", "m_UMP", "m_R870", "nade", "sis", "armor", "helmet2", "helmet3", "x3", "x4", "x6", "x8",
            "susturucu", "telafi", "alev", "dikey", "acili", "genis", "hizli", "dipcik" };
        static readonly string[] Silahlar = { "M416", "M416", "M416", "M416", "AKM", "AKM", "AKM", "AKM", "M16", "M16", "M16", "Uzi", "Uzi", "Uzi", "UMP", "UMP", "UMP", "R870", "R870", "Kar98", "Kar98", "M24", "M249", "AUG", "Groza", "M1911", "M1911" };
        /// <summary>Çanakkale'de yerde, tünelde ve botlarda bulunan silahlar.</summary>
        public static readonly string[] CnkSilah = { "M416", "M416", "M416", "M416", "AKM", "AKM", "AKM", "AKM", "M16", "M16", "M16", "Groza", "Groza", "AUG", "AUG", "Uzi", "Uzi", "UMP", "UMP", "M249", "M249", "R870", "R870", "Kar98", "Kar98", "M24", "M24", "M1911" };
        static readonly string[] Can = { "bandaj", "bandaj", "bandaj", "med", "med", "enerji", "enerji" };
        static readonly string[] Zirh = { "armor", "armor", "helmet2", "helmet2", "helmet3" };
        static readonly string[] Canta = { "canta2", "canta2", "canta3" };
        static readonly string[] Bomba = { "nade", "nade", "sis" };
        static readonly string[] EkSec = { "susturucu", "telafi", "alev", "dikey", "acili", "genis", "hizli", "dipcik", "x3", "x3", "x4", "x4", "x6", "x8" };

        /// <summary>Yerdeki mermi kutusunda kaç mermi var; mermi değilse 1.</summary>
        public static int MermiSay(string tur)
        {
            switch (tur)
            {
                case "m_M416": case "m_AKM": case "m_Uzi": return 60;
                case "m_AWM": return 15;
                case "m_UMP": return 50;
                case "m_R870": return 14;
                case "m_M1911": return 30;
                default: return 1;
            }
        }
        /// <summary>Silahın mermi kutusu: aynı kalibre tek türde toplanır.</summary>
        public static string Mermisi(string silah)
        {
            switch (silah)
            {
                case "M16": case "AUG": case "M249": return "m_M416";
                case "Groza": case "Kar98": case "M24": return "m_AKM";
                case "M1911": return "m_UMP";
                default: return "m_" + silah;
            }
        }
        /// <summary>Çanakkale'de yalnız lazer nişangâh ve 6x çıkar; ötekilerin yerine geniş şarjör.</summary>
        public static string CnkDurbun(string k) => k == "yan" || k == "x3" ? "genis" : k == "x4" || k == "x8" ? "x6" : k;

        static string Al(string[] l, double r) => l[(int)(r * l.Length)];

        public static List<GanimetEsyasi> Mac(uint tohum, GanimetHaritasi h)
        {
            var silah = h.Cnk ? CnkSilah : Silahlar; var R = new WebRastgele(tohum); var L = new List<GanimetEsyasi>(h.Nokta.Count * 4); var dolu = h.Dolu;
            double yog = Math.Min(.92, Math.Max(.6, 2900.0 / Math.Max(1, h.Nokta.Count)));
            void Ek(string id, string tur, double x, double z, double y) => L.Add(new GanimetEsyasi { Id = "g" + id, Tur = tur, X = x, Y = y, Z = z, Adet = MermiSay(tur) });
            var r = new double[16];
            for (int i = 0; i < h.Nokta.Count; i++)
            {
                for (int k = 0; k < 16; k++) r[k] = R.Al();
                if (r[0] > yog) continue;
                double x = h.Nokta[i][0], y = h.Nokta[i][1], z = h.Nokta[i][2], bas = r[1] * 6.283; int no = 0, yon = 0;
                void Koy(string tur)
                {
                    double px = x, pz = z;
                    if (no > 0) while (yon < 8) { double a = bas + yon++ * .785 * 3, qx = x + Math.Cos(a) * .62, qz = z + Math.Sin(a) * .62; if (!dolu(qx, qz, .2, y)) { px = qx; pz = qz; break; } }
                    Ek(i + "_" + no++, tur, px, pz, y);
                }
                if (r[2] < .5) { string w = Al(silah, r[3]); Koy("w_" + w); Koy(Mermisi(w)); if (r[4] < .45) Koy(Mermisi(w)); }
                int n = 1 + (r[5] < .6 ? 1 : 0) + (r[6] < .22 ? 1 : 0);
                for (int k = 0; k < n; k++)
                {
                    double t = r[7 + k * 2], q = r[8 + k * 2];
                    Koy(t < .32 ? Al(Can, q) : t < .47 ? Mermisi(Al(silah, q)) : t < .68 ? Al(Zirh, q) : t < .77 ? Al(Canta, q) : t < .87 ? Al(Bomba, q) : Al(EkSec, q));
                }
            }
            int dis = h.Dis ?? (int)Math.Floor(h.X * h.Z * 4 / 9000 + .5);
            for (int i = 0; i < dis; i++)
            {
                double x = -h.X + 10 + R.Al() * (2 * h.X - 20), z = -h.Z + 10 + R.Al() * (2 * h.Z - 20), a = R.Al(), b = R.Al();
                if (dolu(x, z, .8, 0)) continue;
                if (a < .3) { string w = Al(silah, b); Ek("y" + i, "w_" + w, x, z, 0); Ek("z" + i, Mermisi(w), x + .6, z + .2, 0); } else Ek("y" + i, Al(LootRnd, b), x, z, 0);
            }
            var N = new WebRastgele(tohum ^ 0x5d1e);
            for (int i = 0; i < h.Nokta.Count; i++)
            {
                double x = h.Nokta[i][0], y = h.Nokta[i][1], z = h.Nokta[i][2], a = N.Al(), b = N.Al(), c = N.Al() * 6.283;
                if (a > .2) continue;
                double px = x, pz = z;
                for (int k = 0; k < 6; k++) { double q = c + k * 1.047, qx = x + Math.Cos(q) * 1.05, qz = z + Math.Sin(q) * 1.05; if (!dolu(qx, qz, .2, y)) { px = qx; pz = qz; break; } }
                Ek("n" + i, b < .2 ? "genis" : b < .38 ? "dikey" : b < .56 ? "yan" : b < .86 ? "x3" : "x4", px, pz, y);
            }
            if (h.Cnk && h.Tunel != null)
            {
                var T = new WebRastgele(tohum ^ 0x7c15);
                for (int i = 0; i < h.Tunel.Count; i++)
                {
                    var o = h.Tunel[i]; double a = T.Al(), b = T.Al(), c = T.Al(); string w = Al(CnkSilah, a);
                    var O = o.Tur == 0 ? new[] { "med", "bandaj", b < .7 ? "enerji" : "bandaj", Mermisi(w) } : o.Tur == 1 ? new[] { "w_" + w, Mermisi(w), c < .6 ? Mermisi(w) : "bandaj" }
                        : new[] { b < .75 ? "nade" : "sis", c < .2 ? "m_AWM" : c < .6 ? "m_M416" : "m_AKM", "sis", b < .5 ? "bandaj" : "enerji" };
                    for (int j = 0; j < O.Length; j++) { double s = (j - (O.Length - 1) / 2.0) * .52; Ek("t" + i + "_" + j, O[j], o.X + o.Ux * s, o.Z + o.Uz * s, o.Y); }
                }
            }
            for (int i = 0, n = L.Count; i < n; i++) if (L[i].Tur == "w_Kar98" || L[i].Tur == "w_M24") { var l = L[i]; L.Add(new GanimetEsyasi { Tur = "x8", X = l.X + .5, Z = l.Z - .35, Y = l.Y, Adet = 1, Id = "gk" + l.Id.Substring(1) }); }
            if (h.Cnk) for (int i = 0; i < L.Count; i++) { var l = L[i]; l.Tur = CnkDurbun(l.Tur); L[i] = l; }
            return L;
        }

        /// <summary>Düşmanın silahındaki dürbün: numarasından belli olur, elenince sandığından çıkar; yoksa null.</summary>
        public static string BotDurbun(int no, string silah, bool cnk)
        {
            double r = new WebRastgele(no * 7919L + 13).Al(); string k = r < .78 || silah == "Uzi" || silah == "R870" || silah == "M1911" ? null : r < .93 ? "x3" : "x4";
            return cnk ? (k == "x4" || r > .87 && k != null ? "x6" : null) : k;
        }

        /// <summary>Yardım sandığı: ilk iniş arası, son çağrı (maç sn), uçağın hızı, yüksekliği, geliş ve iniş süreleri (DROP).</summary>
        public const double YardimAra = 300, YardimSon = 1360, YardimHiz = 82, YardimY = 130, YardimGel = 12, YardimIn = 13;

        /// <param name="ozel">Çanakkale sandığı: omuz füzesi ve AWM yalnız buradan çıkar.</param>
        public static List<(string tur, int adet)> YardimIcerik(WebRastgele R, bool ozel)
        {
            if (ozel) return new List<(string, int)> { ("w_Fuzeatar", 1), ("fuze", 10), ("w_AWM", 1), ("m_AWM", 15), ("helmet3", 1), ("armor3", 1), ("kamo_t", 1), ("kamo_y", 1), ("med", 2), ("enerji", 3) };
            string w = new[] { "Groza", "AUG", "AWM" }[Math.Min(2, (int)(R.Al() * 3))]; bool k = w == "AWM";
            return new List<(string, int)> { ("w_" + w, 1), (Mermisi(w), k ? 25 : 120), (k ? "x8" : R.Al() < .5 ? "x4" : "x6", 1), ("helmet3", 1), ("armor3", 1), ("med", 2), ("enerji", 3) };
        }

        /// <summary>Düşman sandığının içi. silah boşsa silahsız elenmiştir. Dürbünü (<see cref="BotDurbun"/>) çağıran ekler.</summary>
        public static List<(string tur, int adet)> BotIcerik(string silah, WebRastgele R, bool cnk)
        {
            int a = 30, b = 90;
            switch (silah) { case "R870": a = 8; b = 22; break; case "Kar98": case "M24": a = 10; b = 30; break; case "AWM": a = 5; b = 15; break; case "M249": a = 50; b = 110; break; case "M1911": a = 14; b = 35; break; }
            int mr = R.Arasi(a, b), bn = R.Arasi(1, 3); var L = new List<(string tur, int adet)>();
            if (!string.IsNullOrEmpty(silah)) { L.Add(("w_" + silah, 1)); L.Add(("m_" + silah, mr)); }
            L.Add(("bandaj", bn));
            if (R.Al() < .55) L.Add(("med", 1));
            if (R.Al() < .4) L.Add(("enerji", R.Arasi(1, 2)));
            if (R.Al() < .35) L.Add(("nade", 1));
            if (R.Al() < .25) L.Add(("sis", 1));
            if (R.Al() < .4) L.Add((R.Sec(Ekler), 1));
            if (R.Al() < .22) L.Add((R.Sec(s_BotDurbun), 1));
            if (R.Al() < .3) L.Add(("armor", 1));
            if (R.Al() < .25) L.Add((R.Al() < .7 ? "helmet2" : "helmet3", 1));
            if (cnk) for (int i = 0; i < L.Count; i++) L[i] = (CnkDurbun(L[i].tur), L[i].adet);
            return L;
        }
        static readonly string[] s_BotDurbun = { "x3", "x3", "x4", "x6" };
    }
}
