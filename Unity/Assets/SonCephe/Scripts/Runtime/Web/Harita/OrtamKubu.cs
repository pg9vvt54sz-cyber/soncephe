using System;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>Web'in ortam yansıması (three.js RoomEnvironment, her pürüzlülük için bulanıklaştırılmış) → Cubemap. Veri: is_ortam.mjs, 'SCH1' paketi: boy, kademe, renk (yarım kayan RGBA; kademe → yüz sırasıyla).</summary>
    public static class OrtamKubu
    {
        public static Cubemap Kur(byte[] b)
        {
            var p = new HaritaPaketi(b); int n = (int)p.S("boy"), k = (int)p.S("kademe"); var d = p.U2("renk"); var c = new Cubemap(n, TextureFormat.RGBAHalf, k) { name = "ortam_oda", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp }; int o = 0;
            for (int m = 0; m < k; m++) { int s = Mathf.Max(1, n >> m) * Mathf.Max(1, n >> m) * 4; for (int f = 0; f < 6; f++) { c.SetPixelData(d, m, (CubemapFace)f, o); o += s; } }
            c.Apply(false, true); return c;
        }

        /// <summary>En bulanık kademenin altı yüzü (+x −x +y −y +z −z) → aynı dağınık ışığı veren küresel uyum katsayıları (Unity sırası, 9 sayı). Eksen terimleri birebirdir; n·|n| yerine en yakın doğru (¾·n) geçer.</summary>
        public static double[] Dagin(double[] y) { double x = (y[0] + y[1]) / 2, u = (y[2] + y[3]) / 2, z = (y[4] + y[5]) / 2, h = (x + u) / 2, k = (z - h) / 3; return new[] { h + k, .375 * (y[2] - y[3]), .375 * (y[4] - y[5]), .375 * (y[0] - y[1]), 0, 0, k, 0, (x - u) / 2 }; }

        /// <summary>Oda ortamının dağınık ışığı. Küçük haritaların malzemelerinin neredeyse hepsi web'de Standard'dır ve bu ışığı alır.</summary>
        public static double[] Dagin(byte[] b)
        {
            var p = new HaritaPaketi(b); int n = (int)p.S("boy"), k = (int)p.S("kademe"); var d = p.U2("renk"); int o = 0; for (int m = 0; m < k - 1; m++) { int s = Mathf.Max(1, n >> m); o += s * s * 24; }
            var y = new double[6]; int e = Mathf.Max(1, n >> (k - 1)), t = e * e; for (int f = 0; f < 6; f++) for (int i = 0; i < t; i++) y[f] += Mathf.HalfToFloat(d[o + (f * t + i) * 4 + 1]) / (double)t; return Dagin(y);
        }
    }
}
