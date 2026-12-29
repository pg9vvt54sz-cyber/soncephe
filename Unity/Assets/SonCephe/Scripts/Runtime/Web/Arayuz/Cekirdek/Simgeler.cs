using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Simge atlasındaki bir resim: yer (px, sol üstten) ve boy. renkli: kendi renkleriyle çizilir, boyanmaz.</summary>
    public struct SimgeYeri { public short x, y, w, h; public bool renkli; }

    /// <summary>Resources/Arayuz/simgeler atlası. Tablo SimgeVerisi'ndedir (is_simge.mjs üretir); kaynak çizimler Tools/Aktarim/simge/*.svg.</summary>
    public static class Simgeler
    {
        static Dictionary<string, SimgeYeri> T;
        public static bool Al(string ad, out SimgeYeri y)
        {
            if (T == null)
            {
                T = new Dictionary<string, SimgeYeri>(System.StringComparer.Ordinal); var A = SimgeVerisi.Ad; var Y = SimgeVerisi.Yer;
                for (int i = 0; i < A.Length; i++) T[A[i]] = new SimgeYeri { x = Y[i * 5], y = Y[i * 5 + 1], w = Y[i * 5 + 2], h = Y[i * 5 + 3], renkli = Y[i * 5 + 4] != 0 };
            }
            return T.TryGetValue(ad, out y);
        }
        public const int AtlasEn = SimgeVerisi.En, AtlasBoy = SimgeVerisi.Boy;
    }
}
