using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>haritalar.js'teki bir harita: ad, boy, kişi yazısı, sis ve görüş, uçak hızı, iniş süresi. İniş yerleri gibi oyun verisi HaritaDunyasi'ndadır.</summary>
    public sealed class HaritaBilgi
    {
        public string Anahtar, Ad, Boy, Kisa, Acik, Kart, YukleYazi; public string[] EkModeller;
        /// <summary>Kenar uzunluğu ve Z yarısı (m).</summary>
        public float Dunya, YariZ;
        public float Sis, Gorus, UcakHizi, InisSonu;
        public bool Gunduz, Bolge, Hucum, Arena, Yerel, Buyuk;
        public Color Zemin;
    }

    /// <summary>Oyundaki bütün haritalar (Veri/harita_katalog; web'in haritalar.js'inden dökülür).</summary>
    public static class HaritaKatalog
    {
        public const string Adres = "Veri/harita_katalog";
        static readonly Dictionary<string, HaritaBilgi> K = new Dictionary<string, HaritaBilgi>();
        static readonly List<HaritaBilgi> L = new List<HaritaBilgi>();
        public static IReadOnlyList<HaritaBilgi> Hepsi => L;
        public static bool Hazir => L.Count > 0;

        public static async Task Yukle()
        {
            if (Hazir) return; var t = await Icerik.Al<TextAsset>(Adres); if (t == null) return; if (!Hazir) Oku(t.text); Icerik.Birak<TextAsset>(Adres);
        }

        public static HaritaBilgi Al(string ad) => ad != null && K.TryGetValue(ad, out var b) ? b : null;

        public static void Oku(string json)
        {
            K.Clear(); L.Clear();
            foreach (var kv in SCJson.O(SCJson.Parse(json)))
            {
                var o = SCJson.O(kv.Value); object G(string a) => SCJson.Get(o, a); var ek = SCJson.L(G("ek")); var em = new string[ek.Count]; for (int i = 0; i < em.Length; i++) em[i] = SCJson.S(ek[i]);
                bool Var(string a) { var v = G(a); return v != null && !(v is bool b && !b) && !(v is double d && d == 0) && !(v is string s && s.Length == 0); }
                var h = new HaritaBilgi
                {
                    Anahtar = kv.Key, Ad = SCJson.S(G("ad")), Boy = SCJson.S(G("boy")), Kisa = SCJson.S(G("kisa")), Acik = SCJson.S(G("acik")), Kart = SCJson.S(G("img")), YukleYazi = SCJson.S(G("yukle")), EkModeller = em,
                    Dunya = SCJson.F(G("WORLD")), YariZ = SCJson.F(G("HALFZ")), Sis = SCJson.F(G("sis"), 1), Gorus = SCJson.F(G("gorus"), 480), UcakHizi = SCJson.F(G("ucak")), InisSonu = SCJson.F(G("dropSon")),
                    Gunduz = Var("gunduz"), Bolge = Var("bolge"), Hucum = Var("hucum"), Arena = Var("arena"), Yerel = Var("yerel"), Buyuk = G("bolge") is string,
                    Zemin = ColorUtility.TryParseHtmlString(SCJson.S(G("zemin")), out var c) ? c : Color.black
                };
                K[kv.Key] = h; L.Add(h);
            }
        }
    }
}
