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
    }
}
