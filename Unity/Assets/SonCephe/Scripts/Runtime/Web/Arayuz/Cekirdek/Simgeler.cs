using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Simge atlasındaki bir resim: yer (px, sol üstten) ve boy. renkli: kendi renkleriyle çizilir, boyanmaz.</summary>
    public struct SimgeYeri { public short x, y, w, h; public bool renkli; /// <summary>0: ortak atlas, 1: maç içi atlası.</summary>
        public byte atlas; }

    /// <summary>Resources/Arayuz/simgeler atlası. Tablo SimgeVerisi'ndedir (is_simge.mjs üretir); kaynak çizimler Tools/Aktarim/simge/*.svg.</summary>
    public static class Simgeler
    {
        static Dictionary<string, SimgeYeri> T;
        public static bool Al(string ad, out SimgeYeri y)
        {
            if (T == null)
            {
                T = new Dictionary<string, SimgeYeri>(System.StringComparer.Ordinal); Oku(SimgeVerisi.Ad, SimgeVerisi.Yer, 0); Oku(MacSimgeVerisi.Ad, MacSimgeVerisi.Yer, 1);
            }
            return T.TryGetValue(ad, out y);
        }
        static void Oku(string[] A, short[] Y, byte atlas) { for (int i = 0; i < A.Length; i++) if (!T.ContainsKey(A[i])) T[A[i]] = new SimgeYeri { x = Y[i * 5], y = Y[i * 5 + 1], w = Y[i * 5 + 2], h = Y[i * 5 + 3], renkli = Y[i * 5 + 4] != 0, atlas = atlas }; }
        public static int En(int atlas) => atlas == 1 ? MacSimgeVerisi.En : SimgeVerisi.En;
        public static int Boy(int atlas) => atlas == 1 ? MacSimgeVerisi.Boy : SimgeVerisi.Boy;
        public static string Dosya(int atlas) => atlas == 1 ? "Arayuz/macsimge" : "Arayuz/simgeler";
        public const int AtlasEn = SimgeVerisi.En, AtlasBoy = SimgeVerisi.Boy;
    }
}
