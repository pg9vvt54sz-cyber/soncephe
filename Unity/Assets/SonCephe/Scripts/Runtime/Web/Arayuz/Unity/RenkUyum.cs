using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Web saydamlığı sRGB'de, Unity (doğrusal renk uzayı) ışıkta karıştırır: aynı alfa koyu panoyu fazla açık, beyaz örtüyü fazla parlak gösterir.
    /// Alfa, web'deki sonucu verecek değere çevrilir (koyu renk orta tonun, açık renk koyu zeminin üstünde sayılır). Tam örten ve tam saydam renk değişmez.
    /// </summary>
    public static class RenkUyum
    {
        static byte[] s_T; static bool s_Dogrusal;
        static void Kur()
        {
            s_T = new byte[16 * 256]; s_Dogrusal = QualitySettings.activeColorSpace == ColorSpace.Linear;
            for (int l = 0; l < 16; l++)
            {
                float s = l / 15f, d = s < .35f ? .45f : .15f, S = Mathf.GammaToLinearSpace(s), D = Mathf.GammaToLinearSpace(d);
                for (int a = 0; a < 256; a++) { float k = a / 255f, T = Mathf.GammaToLinearSpace(k * s + (1 - k) * d); s_T[l * 256 + a] = (byte)Mathf.RoundToInt(Mathf.Clamp01((T - D) / (S - D)) * 255f); }
            }
        }
        public static Color32 Cevir(Renk c)
        {
            if (s_T == null) Kur();
            if (s_Dogrusal && c.a != 0 && c.a != 255) c.a = s_T[((c.r * 54 + c.g * 183 + c.b * 19) >> 8 >> 4) * 256 + c.a];
            return new Color32(c.r, c.g, c.b, c.a);
        }
    }
}
