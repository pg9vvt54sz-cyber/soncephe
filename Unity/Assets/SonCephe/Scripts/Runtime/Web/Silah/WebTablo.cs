using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web
{
    /// <summary>Art/Web/Veri tablolarının okunması ve web eksenindeki değerlerin Unity'ye çevrilmesi (SilahVeri, AracVeri, EsyaVeri, SesVeri kullanır).</summary>
    public static class WebTablo
    {
        /// <summary>Tabloyu yükler, metnini döner; bulunamazsa null (hata Icerik'te yazılır).</summary>
        public static async Task<string> Metin(string adres)
        {
            var t = await Icerik.Al<TextAsset>(adres);
            if (t == null) return null;
            string s = t.text;
            Icerik.Birak<TextAsset>(adres);
            return s;
        }

        public static Dictionary<string, object> Coz(string json) => SCJson.O(SCJson.Parse(json)) ?? new Dictionary<string, object>();
        static readonly Dictionary<string, object> s_Bos = new Dictionary<string, object>();
        public static Dictionary<string, object> Alt(Dictionary<string, object> d, string k) => SCJson.O(SCJson.Get(d, k)) ?? s_Bos;
        public static float F(Dictionary<string, object> d, string k, float yok = 0f) => SCJson.F(SCJson.Get(d, k), yok);
        public static int I(Dictionary<string, object> d, string k, int yok = 0) => SCJson.I(SCJson.Get(d, k), yok);
        public static bool B(Dictionary<string, object> d, string k) => SCJson.B(SCJson.Get(d, k));
        public static string S(Dictionary<string, object> d, string k) => SCJson.S(SCJson.Get(d, k));
        /// <summary>Web noktası → Unity (x işareti değişir). Değer yoksa sıfır.</summary>
        public static Vector3 Nokta(object o) => SCJson.L(o).Count >= 3 ? WebKoordinat.Nokta(SCJson.V3(o)) : Vector3.zero;
        public static Vector3 Nokta(Dictionary<string, object> d, string k) => Nokta(SCJson.Get(d, k));
        public static bool Var(Dictionary<string, object> d, string k) => SCJson.Get(d, k) != null;

        public static float[] Sayilar(object o)
        {
            var l = SCJson.L(o);
            var r = new float[l.Count];
            for (int i = 0; i < r.Length; i++) r[i] = SCJson.F(l[i]);
            return r;
        }

        public static string[] Yazilar(object o)
        {
            var l = SCJson.L(o);
            var r = new string[l.Count];
            for (int i = 0; i < r.Length; i++) r[i] = SCJson.S(l[i]);
            return r;
        }

        /// <summary>"#rrggbb" → renk (sRGB).</summary>
        public static Color Renk(string s)
        {
            if (s == null || s.Length < 7) return Color.white;
            int v = System.Convert.ToInt32(s.Substring(1, 6), 16);
            return new Color((v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f);
        }

        /// <summary>Döndürülen nesnelerin altında adıyla düğüm arar (yalnız kurulumda çağrılır).</summary>
        public static Transform Bul(Transform kok, string ad)
        {
            if (kok.name == ad) return kok;
            for (int i = 0; i < kok.childCount; i++) { var t = Bul(kok.GetChild(i), ad); if (t != null) return t; }
            return null;
        }
    }
}
