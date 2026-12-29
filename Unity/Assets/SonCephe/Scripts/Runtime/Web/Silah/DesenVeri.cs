using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>Bir desen (desen.js DESEN): görünüm değerleri ve satış bilgisi. esya boşsa bütün silahlarda kullanılır.</summary>
    public sealed class DesenBilgi
    {
        public string id, ad, esya, hak, harf; public int nadir, rp, hareket; public Color[] renk;
        public float metal, puruz, isima, supurme, nabiz, akis; public bool sade;
        /// <summary>Öldürme ve isabet efekti, vuruş sahnesi olan desen.</summary>
        public bool efektVar;
        public string Doku => "Desen/" + id;
    }

    public sealed class SandikBilgi { public string id, ad, desen, hak, harf; public int nadir, rp; }
    public sealed class EldivenBilgi { public string id, ad, desen, hak, harf; public int nadir, rp; }
    public sealed class BicakBilgi { public string id, ad, hak, harf; public int nadir, rp; public string Model => "Silah/Bicak_" + id; }

    /// <summary>Öldürme ve isabet efekti (efekt50veri.js). parca/amblem adları Veri/efekt_atlas.json'daki gözlerdir.</summary>
    public sealed class EfektBilgi { public string id, ad, amblem, parca, hareket, amblemHareket, yer, isabetParca, isabetHareket, kutu, kutuHareket; public Color[] renk; string _yg; public string YerGoz => _yg ??= "." + yer; }

    /// <summary>
    /// Desen kataloğu (Veri/desenler.json, Veri/desen_sinir.json) ve 23 harflik desen kodunun çözümü (desen.js dsId).
    /// Kod yerleri: silahlar, 8 ölüm sandığı, 9 çerçeve, 10 bıçak türü, 11 bıçak deseni, 12 eldiven, 21 bomba, 22 sis.
    /// </summary>
    public static class DesenVeri
    {
        static readonly Dictionary<string, DesenBilgi> s_D = new Dictionary<string, DesenBilgi>();
        static readonly Dictionary<string, SandikBilgi> s_S = new Dictionary<string, SandikBilgi>();
        static readonly Dictionary<string, EldivenBilgi> s_E = new Dictionary<string, EldivenBilgi>();
        static readonly Dictionary<string, BicakBilgi> s_B = new Dictionary<string, BicakBilgi>();
        static readonly Dictionary<string, EfektBilgi> s_F = new Dictionary<string, EfektBilgi>();
        static readonly Dictionary<string, string[]> s_O = new Dictionary<string, string[]>();
        static readonly Dictionary<string, int> s_Yer = new Dictionary<string, int>();
        static readonly Dictionary<string, Vector4> s_K = new Dictionary<string, Vector4>();
        static readonly Dictionary<char, string> s_DH = new Dictionary<char, string>(), s_KH = new Dictionary<char, string>(), s_EH = new Dictionary<char, string>(), s_BH = new Dictionary<char, string>();
        static Task s_Is;
        public static bool Hazir { get; private set; }
        public static IReadOnlyDictionary<string, DesenBilgi> Desenler => s_D;
        public static IReadOnlyDictionary<string, SandikBilgi> Sandiklar => s_S;
        public static IReadOnlyDictionary<string, EldivenBilgi> Eldivenler => s_E;
        public static IReadOnlyDictionary<string, BicakBilgi> Bicaklar => s_B;
        public static IReadOnlyDictionary<string, EfektBilgi> Efektler => s_F;
        public static string[] Nadirlik { get; private set; } = new string[0];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc()
        {
            string a = await WebTablo.Metin("Veri/desenler"), b = await WebTablo.Metin("Veri/desen_sinir");
            if (a != null && b != null) Kur(a, b); else s_Is = null;
        }

        public static DesenBilgi Bul(string id) => id != null && s_D.TryGetValue(id, out var d) ? d : null;
        public static EfektBilgi Efekt(string id) => id != null && s_F.TryGetValue(id, out var d) ? d : null;
        /// <summary>Silahın kendi desenleri (vitrin sırasıyla): "M416" → "M416.1"…; ayrıca bütün silahlarda geçen desenler Desenler'de esya'sı boş olanlardır.</summary>
        public static string[] Ozel(string esya) => s_O.TryGetValue(esya, out var d) ? d : new string[0];
        /// <summary>Desen koordinatının sınırı. ad: silah adı, "Bicak_&lt;tür&gt;", "ElBombasi", "SisBombasi" ya da "Kutu".</summary>
        public static bool Sinir(string ad, out Vector4 k) => s_K.TryGetValue(ad, out k);

        static char Harf(string kod, int i) => kod != null && i >= 0 && i < kod.Length ? kod[i] : '-';
        static string HarfId(char h, string esya)
        {
            if (h >= '1' && h <= '9') { string a = esya + "." + h; return s_D.ContainsKey(a) ? a : ""; }
            return s_DH.TryGetValue(h, out var d) ? d : "";
        }
        /// <summary>Tek harften desen (yere bırakılan silah; desen.js harfDesen); desensizse "".</summary>
        public static string HarfDeseni(string harf, string esya) => HarfId(Harf(harf, 0), esya);
        /// <summary>Koda göre silahın deseni; desensizse "".</summary>
        public static string Silah(string kod, string silah) => s_Yer.TryGetValue(silah, out int y) ? HarfId(Harf(kod, y), silah) : "";
        public static string BicakDeseni(string kod) => HarfId(Harf(kod, 11), "Bicak");
        public static string BicakTuru(string kod) => s_BH.TryGetValue(Harf(kod, 10), out var d) ? d : "komando";
        public static string Bomba(string kod, bool sis) => HarfId(Harf(kod, sis ? 22 : 21), sis ? "Sis" : "Bomba");
        /// <summary>Koda göre ölüm sandığının kimliği ("" = standart); deseni Sandiklar[id].desen'dir.</summary>
        public static string Sandik(string kod) => s_KH.TryGetValue(Harf(kod, 8), out var d) ? d : "";
        public static string Eldiven(string kod) => s_EH.TryGetValue(Harf(kod, 12), out var d) ? d : "";

        static string Efektli(string id) => s_D.TryGetValue(id, out var d) && d.sade ? "" : id;
        /// <summary>Öldürenin aletinin deseni: öldürme efekti ve ölüm sandığı ondan gelir (desen.js oldurenDesen). kod: öldürenin desen kodu; tur: mermi, bicak, yumruk, bomba, patlama, arac. "" = efekt yok.</summary>
        public static string Olduren(string kod, string silah, string tur, string arac)
        {
            switch (tur)
            {
                case "arac": return s_F.ContainsKey("a." + arac) ? "a." + arac : "";
                case "yumruk": return Efektli(Eldiven(kod));
                case "bicak": return BicakDeseni(kod);
                case "patlama": case "bomba": return Bomba(kod, false);
                case "mermi": case "": case null: return Efektli(Silah(kod, silah));
                default: return "";
            }
        }
        /// <summary>Ölüm sandığının deseni: önce öldürenin aleti, sonra ölenin silahı, sonra ölenin ve öldürenin seçtiği sandık; "-" = düz sandık.</summary>
        public static string OlumSandigi(string kod, string silah, string oldurenKod, string oldurenSilah, string tur, string arac)
        {
            string d = Olduren(oldurenKod, oldurenSilah, tur, arac); if (d.Length > 0) return d;
            d = Olduren(kod, silah, "", ""); if (d.Length > 0) return d;
            foreach (var k in new[] { kod, oldurenKod }) if (s_S.TryGetValue(Sandik(k), out var b) && b.desen.Length > 0) return b.desen;
            return "-";
        }

        public static void Kur(string desenler, string sinir)
        {
            s_D.Clear(); s_S.Clear(); s_E.Clear(); s_B.Clear(); s_F.Clear(); s_O.Clear(); s_Yer.Clear(); s_K.Clear(); s_DH.Clear(); s_KH.Clear(); s_EH.Clear(); s_BH.Clear();
            var j = WebTablo.Coz(desenler);
            var ef = WebTablo.Alt(j, "efektler");
            foreach (var kv in WebTablo.Alt(j, "desenler"))
            {
                var d = SCJson.O(kv.Value); var i = WebTablo.Sayilar(SCJson.Get(d, "isilti"));
                var b = new DesenBilgi
                {
                    id = kv.Key, harf = WebTablo.S(d, "harf"), ad = WebTablo.S(d, "ad"), esya = WebTablo.S(d, "esya"), hak = WebTablo.S(d, "hak"), nadir = WebTablo.I(d, "nadir"), rp = WebTablo.I(d, "rp"), hareket = WebTablo.I(d, "hareket"), renk = Renkler(d),
                    metal = WebTablo.F(d, "metal"), puruz = WebTablo.F(d, "puruz"), isima = WebTablo.F(d, "isima"), supurme = i.Length > 0 ? i[0] : 0f, nabiz = i.Length > 1 ? i[1] : 0f, akis = i.Length > 2 ? i[2] : 0f, sade = WebTablo.B(d, "sade"), efektVar = ef.ContainsKey(kv.Key),
                };
                s_D[b.id] = b;
                if (b.esya.Length == 0 && b.harf.Length == 1) s_DH[b.harf[0]] = b.id;
            }
            foreach (var kv in WebTablo.Alt(j, "sandiklar")) { var d = SCJson.O(kv.Value); var b = new SandikBilgi { id = kv.Key, ad = WebTablo.S(d, "ad"), desen = WebTablo.S(d, "desen"), hak = WebTablo.S(d, "hak"), harf = WebTablo.S(d, "harf"), nadir = WebTablo.I(d, "nadir"), rp = WebTablo.I(d, "rp") }; s_S[b.id] = b; if (b.harf.Length == 1) s_KH[b.harf[0]] = b.id; }
            foreach (var kv in WebTablo.Alt(j, "eldivenler")) { var d = SCJson.O(kv.Value); var b = new EldivenBilgi { id = kv.Key, ad = WebTablo.S(d, "ad"), desen = WebTablo.S(d, "desen"), hak = WebTablo.S(d, "hak"), harf = WebTablo.S(d, "harf"), nadir = WebTablo.I(d, "nadir"), rp = WebTablo.I(d, "rp") }; s_E[b.id] = b; if (b.harf.Length == 1) s_EH[b.harf[0]] = b.id; }
            foreach (var kv in WebTablo.Alt(j, "bicaklar")) { var d = SCJson.O(kv.Value); var b = new BicakBilgi { id = kv.Key, ad = WebTablo.S(d, "ad"), hak = WebTablo.S(d, "hak"), harf = WebTablo.S(d, "harf"), nadir = WebTablo.I(d, "nadir"), rp = WebTablo.I(d, "rp") }; s_B[b.id] = b; if (b.harf.Length == 1) s_BH[b.harf[0]] = b.id; }
            foreach (var kv in ef)
            {
                var d = SCJson.O(kv.Value);
                s_F[kv.Key] = new EfektBilgi { id = kv.Key, ad = WebTablo.S(d, "ad"), renk = Renkler(d), amblem = WebTablo.S(d, "amblem"), parca = WebTablo.S(d, "parca"), hareket = WebTablo.S(d, "hareket"), amblemHareket = WebTablo.S(d, "amblemHareket"), yer = WebTablo.S(d, "yer"), isabetParca = WebTablo.S(d, "isabetParca"), isabetHareket = WebTablo.S(d, "isabetHareket"), kutu = WebTablo.S(d, "kutu"), kutuHareket = WebTablo.S(d, "kutuHareket") };
            }
            foreach (var kv in WebTablo.Alt(j, "ozel")) s_O[kv.Key] = WebTablo.Yazilar(kv.Value);
            foreach (var kv in WebTablo.Alt(j, "kodYeri")) s_Yer[kv.Key] = SCJson.I(kv.Value);
            Nadirlik = WebTablo.Yazilar(SCJson.Get(j, "nadirlik"));
            foreach (var kv in WebTablo.Coz(sinir)) { var f = WebTablo.Sayilar(kv.Value); if (f.Length == 4) s_K[kv.Key] = new Vector4(f[0], f[1], f[2], f[3]); }
            Hazir = true;
        }

        static Color[] Renkler(Dictionary<string, object> d) { var l = WebTablo.Yazilar(SCJson.Get(d, "renk")); var r = new Color[l.Length]; for (int i = 0; i < r.Length; i++) r[i] = WebTablo.Renk(l[i]); return r; }
    }
}
