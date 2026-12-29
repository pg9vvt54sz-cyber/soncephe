using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Esya
{
    public sealed class EsyaBilgi { public string id, ad, gorsel, aciklama; public float agirlik; }
    /// <summary>Yerdeki eşyanın modeli: ölçek ve kaydırma web'deki boyuna göredir.</summary>
    public sealed class EsyaYeri { public string model, kutu, kovan; public float olcek; public Vector3 kay; }
    /// <summary>Can veren eşya: kullanma süresi, verdiği can, çıkabildiği en yüksek can.</summary>
    public struct Iyilestirme { public float sure, can, tavan; }
    /// <summary>Enerji barının kademesi (enerji.js): bar bu değerin üstündeyken saniyede dolan can ve hız çarpanı.</summary>
    public struct EnerjiKademe { public float en, can, hiz; }
    public struct KaskBilgi { public float kes, dayaniklilik; }
    public struct SisBilgi { public float ac, yay, dur, sol, yaricap; }

    /// <summary>Veri/esyalar.json ve Veri/esya_yer.json: çantadaki ve yerdeki eşyalar. Kaynak: canta.js, enerji.js, esya3d.js, sunucu/mac.js.</summary>
    public static class EsyaVeri
    {
        static readonly Dictionary<string, EsyaBilgi> s_E = new Dictionary<string, EsyaBilgi>();
        static readonly Dictionary<string, EsyaYeri> s_Y = new Dictionary<string, EsyaYeri>();
        static readonly Dictionary<string, Iyilestirme> s_I = new Dictionary<string, Iyilestirme>();
        static readonly Dictionary<string, float> s_K = new Dictionary<string, float>(), s_M = new Dictionary<string, float>();
        static readonly Dictionary<string, int> s_T = new Dictionary<string, int>(), s_O = new Dictionary<string, int>(), s_B = new Dictionary<string, int>();
        static readonly Dictionary<string, Color> s_R = new Dictionary<string, Color>();
        static Task s_Is; static KaskBilgi[] s_Kask = new KaskBilgi[0];
        public static bool Hazir { get; private set; }
        public static IReadOnlyDictionary<string, EsyaBilgi> Esyalar => s_E;
        public static IReadOnlyDictionary<string, EsyaYeri> Yerler => s_Y;
        /// <summary>Oyuna girerken çantada olanlar.</summary>
        public static IReadOnlyDictionary<string, int> Baslangic => s_B;
        public static EnerjiKademe[] Enerji { get; private set; } = new EnerjiKademe[0];
        /// <summary>Enerji barının saniyede azalması.</summary>
        public static float EnerjiAzal { get; private set; }
        /// <summary>Yeleğin karşıladığı hasar payı.</summary>
        public static float YelekPay { get; private set; }
        public static SisBilgi Sis { get; private set; }
        public static int ElleTavan { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string a = await WebTablo.Metin("Veri/esyalar"), b = await WebTablo.Metin("Veri/esya_yer"); if (a != null && b != null) Kur(a, b); else s_Is = null; }

        public static EsyaBilgi Bul(string id) => id != null && s_E.TryGetValue(id, out var e) ? e : null;
        /// <summary>Yerdeki eşya. tur: "med", "armor3", "x4", "susturucu"… ya da "mermi:5.56 mm".</summary>
        public static EsyaYeri Yer(string tur) => tur != null && s_Y.TryGetValue(tur, out var e) ? e : null;
        public static bool Iyilestir(string id, out Iyilestirme i) => s_I.TryGetValue(id, out i);
        /// <summary>Çantanın taşıyabildiği ağırlık; "" çantasız.</summary>
        public static float Kapasite(string canta) => s_K.TryGetValue(canta ?? "", out float k) ? k : s_K.TryGetValue("", out k) ? k : 0f;
        /// <summary>Bir merminin ağırlığı (silaha göre).</summary>
        public static float MermiAgirligi(string silah) => silah != null && s_M.TryGetValue(silah, out float a) ? a : s_M.TryGetValue("diger", out a) ? a : 0f;
        /// <summary>Kendiliğinden toplamanın durduğu adet; sınırsızda 0.</summary>
        public static int ToplamaSiniri(string id) => s_T.TryGetValue(id, out int a) ? a : 0;
        /// <summary>Üstüne basınca kendiliğinden alınan adet; yoksa 0.</summary>
        public static int Kendiliginden(string id) => s_O.TryGetValue(id, out int a) ? a : 0;
        public static KaskBilgi Kask(int seviye) => seviye >= 0 && seviye < s_Kask.Length ? s_Kask[seviye] : default;
        /// <summary>Yeleğin dayanıklılığı: seviye 2 → 50, 3 → 100.</summary>
        public static float Yelek(int seviye) => seviye >= 3 ? _y3 : seviye == 2 ? _y2 : 0f;
        static float _y2, _y3;
        /// <summary>Kalibrenin rengi: "5.56 mm" yeşil…</summary>
        public static Color KalibreRengi(string kalibre) => s_R.TryGetValue(kalibre, out var c) ? c : Color.white;
        /// <summary>Dolmuş enerjinin saniyede verdiği can ve hız çarpanı.</summary>
        public static EnerjiKademe EnerjiSeviye(float bar) { var k = new EnerjiKademe { hiz = 1f }; for (int i = 0; i < Enerji.Length; i++) if (bar >= Enerji[i].en) k = Enerji[i]; return k; }

        public static void Kur(string esyalar, string yerler)
        {
            s_E.Clear(); s_Y.Clear(); s_I.Clear(); s_K.Clear(); s_M.Clear(); s_T.Clear(); s_O.Clear(); s_B.Clear(); s_R.Clear();
            var j = WebTablo.Coz(esyalar);
            foreach (var kv in WebTablo.Alt(j, "esyalar")) { var d = SCJson.O(kv.Value); s_E[kv.Key] = new EsyaBilgi { id = kv.Key, ad = WebTablo.S(d, "ad"), gorsel = WebTablo.S(d, "gorsel"), aciklama = WebTablo.S(d, "aciklama"), agirlik = WebTablo.F(d, "agirlik") }; }
            foreach (var kv in WebTablo.Alt(j, "iyilestirme")) { var d = SCJson.O(kv.Value); s_I[kv.Key] = new Iyilestirme { sure = WebTablo.F(d, "sure"), can = WebTablo.F(d, "can"), tavan = WebTablo.F(d, "tavan") }; }
            foreach (var kv in WebTablo.Alt(j, "kapasite")) s_K[kv.Key] = SCJson.F(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "mermiAgirlik")) s_M[kv.Key] = SCJson.F(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "toplamaSiniri")) s_T[kv.Key] = SCJson.I(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "kendiliginden")) s_O[kv.Key] = SCJson.I(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "baslangic")) s_B[kv.Key] = SCJson.I(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "kalibre")) s_R[kv.Key] = WebTablo.Renk(WebTablo.S(SCJson.O(kv.Value), "renk"));
            var e = WebTablo.Alt(j, "enerji"); EnerjiAzal = WebTablo.F(e, "azal"); var l = SCJson.L(SCJson.Get(e, "kademe")); Enerji = new EnerjiKademe[l.Count];
            for (int i = 0; i < l.Count; i++) { var d = SCJson.O(l[i]); Enerji[i] = new EnerjiKademe { en = WebTablo.F(d, "en"), can = WebTablo.F(d, "can"), hiz = WebTablo.F(d, "hiz", 1f) }; }
            l = SCJson.L(SCJson.Get(j, "kask")); s_Kask = new KaskBilgi[l.Count];
            for (int i = 0; i < l.Count; i++) { var d = SCJson.O(l[i]); s_Kask[i] = new KaskBilgi { kes = WebTablo.F(d, "kes"), dayaniklilik = WebTablo.F(d, "dayaniklilik") }; }
            var y = WebTablo.Alt(j, "yelek"); _y2 = WebTablo.F(y, "2"); _y3 = WebTablo.F(y, "3"); YelekPay = WebTablo.F(y, "pay");
            var s = WebTablo.Alt(j, "sis"); Sis = new SisBilgi { ac = WebTablo.F(s, "ac"), yay = WebTablo.F(s, "yay"), dur = WebTablo.F(s, "dur"), sol = WebTablo.F(s, "sol"), yaricap = WebTablo.F(s, "r") };
            ElleTavan = WebTablo.I(j, "elleTavan", 99);
            foreach (var kv in WebTablo.Coz(yerler)) { var d = SCJson.O(kv.Value); if (d == null) continue; s_Y[kv.Key] = new EsyaYeri { model = WebTablo.S(d, "model"), kutu = WebTablo.S(d, "kutu"), kovan = WebTablo.S(d, "kovan"), olcek = WebTablo.F(d, "olcek", 1f), kay = WebTablo.Nokta(d, "kay") }; }
            Hazir = true;
        }
    }
}
