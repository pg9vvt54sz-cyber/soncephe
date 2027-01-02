using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web.Harita;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Çanakkale 1915'in yapıları haritada (web buyuk.js HR15): evler kiremit, yıkıntılar gri, surlar taş rengi. Harita görüntüsünde zaten vardır; harita küçükken yapılar en az <see cref="EnAz"/> boyunda ve koyu çerçeveyle,
    /// çok yakınlaşınca keskin kenarla üstüne yeniden çizilir.
    /// </summary>
    public static class HaritaYapilari
    {
        /// <summary>boy 0: yuvarlak (en = yarıçap) · enK: çizildiği en küçük ölçek (birim/m) · buyur: uzaktan büyütülür (sur, köprü, rıhtım ve çadır büyütülmez).</summary>
        public readonly struct Tur { public readonly Renk renk; public readonly float en, boy, enK; public readonly bool buyur; public Tur(string r, float e, float b, float k, bool bu) { renk = r; en = e; boy = b; enK = k; buyur = bu; } }
        /// <summary>x, z: web · yon: web yönü (radyan).</summary>
        public struct Yapi { public float x, z, yon; public Tur tur; }
        /// <summary>Yapının haritadaki en küçük boyu ve en çok kaç kat büyüdüğü (web tuvalinde).</summary>
        public const float EnAz = 3.2f, EnKat = 2.6f;
        static readonly Dictionary<string, Tur> Turler = new Dictionary<string, Tur>
        {
            { "SaglamEv", new Tur("#a5533a", 9.6f, 8.4f, 0, true) }, { "BalkonluEv", new Tur("#a5533a", 9.6f, 8.4f, 0, true) }, { "CumbaliEv1", new Tur("#a5533a", 9.6f, 8.4f, 0, true) }, { "CumbaliEv2", new Tur("#a5533a", 9.6f, 8.4f, 0, true) },
            { "CumbaliEv3", new Tur("#a5533a", 9.6f, 8.4f, 0, true) }, { "Konak", new Tur("#a5533a", 13, 10, 0, true) }, { "Dukkan", new Tur("#a5533a", 13, 6.5f, 0, true) }, { "AynaliCarsi", new Tur("#cfc3a4", 12, 31, 0, true) },
            { "Cami", new Tur("#e4dcc6", 12, 12, 0, true) }, { "Ambar", new Tur("#a5533a", 11, 10.4f, 0, true) }, { "AmbarYuksek", new Tur("#a5533a", 11, 10.4f, 0, true) }, { "YikikEv", new Tur("#9c8f7d", 9, 8, 0, true) },
            { "HarabeEv", new Tur("#9c8f7d", 9, 8, 0, true) }, { "CumbaliEvYikik", new Tur("#9c8f7d", 9, 8, 0, true) }, { "YanikEv1", new Tur("#9c8f7d", 9, 8, 0, true) }, { "YanikEv2", new Tur("#9c8f7d", 9, 8, 0, true) },
            { "EvEnkaz", new Tur("#9c8f7d", 9, 8, 0, true) }, { "KonakYikik", new Tur("#9c8f7d", 13, 10, 0, true) }, { "Cephanelik", new Tur("#6d5238", 7, 5.6f, 0.1f, true) }, { "Cadir", new Tur("#b9ad84", 5.2f, 6.4f, 0.1f, false) },
            { "Hangar", new Tur("#7d6a4e", 17, 17, 0, true) }, { "Kule", new Tur("#6d5238", 6, 6, 0.1f, true) }, { "Degirmen", new Tur("#e4dcc6", 7, 0, 0, true) }, { "SaatKulesi", new Tur("#d8c7a0", 6.6f, 6.6f, 0, true) },
            { "Karakol", new Tur("#d8c7a0", 5, 5, 0.1f, true) }, { "DenizFeneri", new Tur("#e7e2d4", 5, 0, 0, true) }, { "SurDuvar", new Tur("#d8c7a0", 12.2f, 2.6f, 0, false) }, { "SurYikik", new Tur("#b9a884", 12.2f, 2.6f, 0, false) },
            { "SurKisa", new Tur("#d8c7a0", 3.2f, 2.6f, 0, false) }, { "KaraKapi", new Tur("#8a6b45", 13.2f, 4.6f, 0, true) }, { "Burc", new Tur("#d8c7a0", 10.4f, 0, 0, true) }, { "KaleKule", new Tur("#d8c7a0", 12.6f, 12.6f, 0, true) },
            { "KaleKule2", new Tur("#d8c7a0", 11.8f, 11.8f, 0, true) }, { "IcKale", new Tur("#c9a86a", 23, 18.6f, 0, true) }, { "BuyukTonoz", new Tur("#d8c7a0", 18, 16, 0, true) }, { "KemerliGecit", new Tur("#b9a884", 12, 5.6f, 0.1f, true) },
            { "DisDuvar", new Tur("#c2ae84", 12.2f, 1.8f, 0, false) }, { "DisDuvar2", new Tur("#c2ae84", 12.2f, 1.8f, 0, false) }, { "DisYikik", new Tur("#9f9070", 12.2f, 1.6f, 0, false) }, { "DisKapi", new Tur("#8a6b45", 12.2f, 2.4f, 0, false) },
            { "DisKule", new Tur("#c2ae84", 7.2f, 0, 0, false) }, { "TasKopru", new Tur("#d9cfae", 58, 6.4f, 0, false) }, { "KopruYikik", new Tur("#b9a884", 40, 5.2f, 0, false) }, { "Rihtim", new Tur("#c9c4b8", 12.2f, 11, 0, false) },
            { "RihtimIc", new Tur("#c9c4b8", 12.2f, 11, 0, false) }, { "TahtaIskele", new Tur("#8a6a48", 12.2f, 4.6f, 0, false) }, { "UcakEnkaz", new Tur("#5d6660", 10, 5, 0.1f, true) }, { "UcakEnkaz2", new Tur("#5d6660", 10, 5, 0.1f, true) },
            { "Ucak", new Tur("#5d6660", 11, 6, 0.1f, true) }
        };
        public static Yapi[] Oku(HaritaPaketi v)
        {
            var ad = v.L("PROPAD"); var P = v.L("PROP"); var t = new Tur?[ad.Count]; for (int i = 0; i < t.Length; i++) if (Turler.TryGetValue(SCJson.S(ad[i]), out var r)) t[i] = r; var L = new List<Yapi>();
            for (int i = 0; i < P.Count; i++) { var q = SCJson.L(P[i]); int a = (int)HaritaPaketi.Sayi(q[0]); if (a < 0 || a >= t.Length || !t[a].HasValue) continue; L.Add(new Yapi { tur = t[a].Value, x = SCJson.F(q[1]), z = SCJson.F(q[2]), yon = SCJson.F(q[3]) }); } return L.ToArray();
        }
        /// <summary>Yapının çizildiği büyütme. k: web tuvalinin ölçeği (piksel/m).</summary>
        public static float Kat(in Tur t, float k) { if (!t.buyur) return 1; float e = EnAz / (Mathf.Min(t.en, t.boy > 0 ? t.boy : t.en) * k); return e > 1 ? Mathf.Min(e, EnKat) : 1; }
    }
}
