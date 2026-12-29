using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Ses
{
    /// <summary>onem 3: her zaman çalmaya çalışır (ateş, patlama, uyarı), 2 ayak ve motor, 1 ötekiler. onyuk: lobide bile bellekte durur.</summary>
    public sealed class SesBilgi { public string ad; public SesGrubu grup; public int onem; public float sn; public bool onyuk; public string Adres => "Ses/" + ad; }

    /// <summary>Kaynaktaki bir çalma çağrısı. Hesaplanan değerlerde ifade doludur, sayı kullanılmaz.</summary>
    public sealed class SesCalma { public string ses, kaynak, volIfade, hizIfade, uzakIfade; public bool dongu, yerde; public float vol, hiz, uzak; }

    /// <summary>Telsiz duyurusu ya da askerin haykırışı: çeşitler, öncelik, sırada bekleme, araya giren süre ve yineleme (sn).</summary>
    public sealed class SesDuyuru { public string id; public string[] sesler, metin; public float oncelik, bekleme, ara, yine; public bool baskasi; }

    /// <summary>Veri/sesler.json: her sesin grubu, önemi, çeşitleri; telsiz ve haykırış tabloları. Kaynak: sesler.js, telsiz56.js, haykir126.js, motorses.js.</summary>
    public static class SesVeri
    {
        static readonly Dictionary<string, SesBilgi> s_S = new Dictionary<string, SesBilgi>();
        static readonly Dictionary<string, SesBilgi[]> s_C = new Dictionary<string, SesBilgi[]>();
        static readonly Dictionary<string, SesDuyuru> s_T = new Dictionary<string, SesDuyuru>(), s_H = new Dictionary<string, SesDuyuru>();
        static Task s_Is;
        public static bool Hazir { get; private set; }
        public static IReadOnlyDictionary<string, SesBilgi> Sesler => s_S;
        public static IReadOnlyDictionary<string, SesBilgi[]> Cesitler => s_C;
        /// <summary>Çanakkale telsizi: dusman, kazandik, kalkan, kale_alindi, kale_aldik, kalkan60, alan, ortak, drop.</summary>
        public static IReadOnlyDictionary<string, SesDuyuru> Telsiz => s_T;
        public static IReadOnlyDictionary<string, SesDuyuru> Haykiris => s_H;
        public static readonly List<SesCalma> Calmalar = new List<SesCalma>();
        /// <summary>Telsizin yön sözleri (ön, sağ, arka, sol, alt, üst) ve arka plan konuşmaları.</summary>
        public static string[] TelsizYon { get; private set; } = new string[0];
        public static string[] TelsizArka { get; private set; } = new string[0];
        public static float TelsizSes { get; private set; }
        public static float TelsizArkaSes { get; private set; }
        public static float TelsizAra { get; private set; }
        public static string FonSes { get; private set; } = "";
        public static float FonVol { get; private set; }
        public static float HaykirisSes { get; private set; }
        static readonly float[] s_Duz = { 1f, 1f, 1f, 1f, 1f, 1f }; static float s_Ana = 1f, s_Efekt = 1f;
        /// <summary>Oyuncunun değiştirmediği ayarlar: grup düzeyleri, ana ses ve efekt sesi (game.js settings).</summary>
        public static float Varsayilan(SesGrubu g) => s_Duz[(int)g];
        public static float VarsayilanAna => s_Ana;
        public static float VarsayilanEfekt => s_Efekt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/sesler"); if (t != null) Kur(t); else s_Is = null; }
        public static SesBilgi Bul(string ad) => ad != null && s_S.TryGetValue(ad, out var s) ? s : null;

        static readonly Dictionary<string, SesCalma> s_O = new Dictionary<string, SesCalma>();
        /// <summary>Sesin web'deki sabit değerli ilk çağrısı (düzey, hız, uzaklık); hepsi hesaplanıyorsa null.</summary>
        public static SesCalma Olay(string ad) => ad != null && s_O.TryGetValue(ad, out var c) ? c : null;
        /// <summary>Çeşitli seste ("ad_toprak") rastgele biri, değilse kendisi. rastgele 0..1.</summary>
        public static SesBilgi Sec(string ad, float rastgele) { if (ad != null && s_C.TryGetValue(ad, out var c)) return c[Mathf.Min(c.Length - 1, (int)(rastgele * c.Length))]; return Bul(ad); }

        public static SesGrubu Grup(string s) { switch (s) { case "silah": return SesGrubu.Silah; case "adim": return SesGrubu.Adim; case "arac": return SesGrubu.Arac; case "muzik": return SesGrubu.Muzik; case "ui": return SesGrubu.Arayuz; default: return SesGrubu.Ortam; } }

        public static void Kur(string json)
        {
            s_S.Clear(); s_C.Clear(); s_T.Clear(); s_H.Clear(); s_O.Clear(); Calmalar.Clear();
            var j = WebTablo.Coz(json);
            foreach (var kv in WebTablo.Alt(j, "sesler")) { var d = SCJson.O(kv.Value); s_S[kv.Key] = new SesBilgi { ad = kv.Key, grup = Grup(WebTablo.S(d, "grup")), onem = WebTablo.I(d, "onem", 1), sn = WebTablo.F(d, "sn"), onyuk = WebTablo.B(d, "onyuk") }; }
            foreach (var kv in WebTablo.Alt(j, "cesitler")) { var L = new List<SesBilgi>(); for (int i = 1, n = SCJson.I(kv.Value); i <= n; i++) if (s_S.TryGetValue(kv.Key + "_" + i, out var b)) L.Add(b); if (L.Count > 0) s_C[kv.Key] = L.ToArray(); }
            var v = WebTablo.Alt(j, "grupVarsayilan");
            foreach (var kv in v) { float f = SCJson.F(kv.Value, 1f); if (kv.Key == "genel") s_Ana = f; else if (kv.Key == "efekt") s_Efekt = f; else s_Duz[(int)Grup(kv.Key)] = f; }
            var t = WebTablo.Alt(j, "telsiz"); var fon = WebTablo.Alt(t, "fon"); var ar = WebTablo.Alt(t, "arka"); float ara = WebTablo.F(t, "ara"), yine = WebTablo.F(t, "yine");
            FonSes = WebTablo.S(fon, "ses"); FonVol = WebTablo.F(fon, "vol"); TelsizSes = WebTablo.F(WebTablo.Alt(t, "soz"), "vol"); TelsizArkaSes = WebTablo.F(ar, "vol"); TelsizArka = WebTablo.Yazilar(SCJson.Get(ar, "sesler")); TelsizYon = WebTablo.Yazilar(SCJson.Get(t, "yonler")); TelsizAra = ara;
            foreach (var kv in WebTablo.Alt(t, "turler")) s_T[kv.Key] = Duyuru(kv.Key, SCJson.O(kv.Value), ara, yine);
            var h = WebTablo.Alt(j, "haykiris"); HaykirisSes = WebTablo.F(h, "vol");
            foreach (var kv in WebTablo.Alt(h, "turler")) s_H[kv.Key] = Duyuru(kv.Key, SCJson.O(kv.Value), 0f, 0f);
            foreach (var x in SCJson.L(SCJson.Get(j, "calmalar")))
            {
                var d = SCJson.O(x); var c = new SesCalma { ses = WebTablo.S(d, "ses"), kaynak = WebTablo.S(d, "kaynak"), dongu = WebTablo.B(d, "dongu"), yerde = WebTablo.B(d, "yerde") };
                c.vol = Sayi(d, "vol", 1f, out c.volIfade); c.hiz = Sayi(d, "hiz", 1f, out c.hizIfade); c.uzak = Sayi(d, "uzak", 120f, out c.uzakIfade); Calmalar.Add(c); if (c.volIfade.Length == 0 && !c.dongu && !s_O.ContainsKey(c.ses)) s_O[c.ses] = c;
            }
            Hazir = true;
        }

        static float Sayi(Dictionary<string, object> d, string k, float yok, out string ifade) { var o = SCJson.O(SCJson.Get(d, k)); ifade = o != null ? WebTablo.S(o, "ifade") : ""; return o != null ? yok : WebTablo.F(d, k, yok); }
        static SesDuyuru Duyuru(string id, Dictionary<string, object> d, float ara, float yine) => new SesDuyuru { id = id, sesler = WebTablo.Yazilar(SCJson.Get(d, "sesler")), metin = WebTablo.Yazilar(SCJson.Get(d, "metin")), oncelik = WebTablo.F(d, "oncelik"), bekleme = WebTablo.F(d, "bekleme"), ara = WebTablo.F(d, "ara", ara), yine = WebTablo.F(d, "yine", yine), baskasi = WebTablo.B(d, "baskasi") };
    }
}
