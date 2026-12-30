using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Karakter ve kıyafet kataloğu: Veri/kiyafet.json (üretici: is_karakter.mjs, web kaynaklarından). Renkler doğrusaldır (sRGB değil).</summary>
    public sealed class KarakterKatalog
    {
        public sealed class Esya { public string kat, id, ad, hak, tur, gizle, yuva; public int sn, rp; public bool sivil, destan, uzun, cizgi, etek; public Vector3 renk; public string[] dosya, kar; /// <summary>Kamuflajın ikinci ve üçüncü rengi (web/sivil61.js › kamo); düz renkte null.</summary>
            public Vector3[] kam; }
        public sealed class Takim { public string ad; public bool boyali; public Vector3 r1, r2; }
        public sealed class KostumB { public string id, ad, eld; public bool kask, rp, sal, etek; public Vector3 bac; /// <summary>Ağı ortak olan asıl kıyafet (kendisi: id) · onun yerine takılan renk dokusu (KarakterDoku; boş: kendi dokusu).</summary>
            public string asil, renk; }
        public sealed class Kisi { public string id, ad, acik; public float boy, boyOran, birim, sirtZ; public Vector3 kalca; public bool ozel, sivil, etek; }
        public struct Yer { public Vector3 yer; public Quaternion don; public float olcek; }
        public sealed class Takma { public string yuva; public Dictionary<string, Yer> kar = new Dictionary<string, Yer>(); }
        public sealed class EldivenB { public string id, ad, doku, hak; public float metal, puruz, isi; public bool kiz; public Vector3 avuc; }
        public sealed class ParasutB { public string id, ad, doku; public Vector4 kenar, ip; }
        public sealed class Aski { public float b, e; public Vector4[][] y; }

        public readonly KarakterEq eq0 = new KarakterEq();
        public readonly bool[] bosGecer = new bool[KarakterEq.Sira.Length];
        public readonly List<Esya> esyalar = new List<Esya>();
        public readonly List<(string id, string ad)> kategoriler = new List<(string, string)>();
        public readonly Dictionary<string, Kisi> kisiler = new Dictionary<string, Kisi>();
        public readonly Dictionary<string, Takim> takimlar = new Dictionary<string, Takim>();
        public readonly Dictionary<string, KostumB> kostumler = new Dictionary<string, KostumB>();
        public readonly Dictionary<string, Takma> takmalar = new Dictionary<string, Takma>();
        public readonly Dictionary<string, EldivenB> eldivenler = new Dictionary<string, EldivenB>();
        public readonly Dictionary<string, ParasutB> parasutler = new Dictionary<string, ParasutB>();
        /// <summary>Gece görüş gözlüğünün menteşesi (gece.js; web ekseni, radyan, sn).</summary>
        public readonly Vector3 nvgEksen, nvgKay; public readonly float nvgAci, nvgSure;
        public readonly Dictionary<string, Vector3> kaskRenk = new Dictionary<string, Vector3>();
        public readonly Dictionary<string, string> askiKume = new Dictionary<string, string>(), cantaRenk = new Dictionary<string, string>();
        /// <summary>Çantanın sırttaki kalınlığı (m): sırt silahı buna göre dışarı kayar (kavrama.js › sirtEk).</summary>
        public readonly Dictionary<string, float> cantaEn = new Dictionary<string, float>();
        /// <summary>Ayı çantası gövde ölçeği.</summary>
        public readonly Dictionary<string, float> ayiOl = new Dictionary<string, float>();
        public readonly Vector3[] sivilBos = new Vector3[3];
        public readonly Vector3[] uniformaTon;
        public readonly float boyu, kafa; public readonly Vector3 goz;
        public readonly float[] lodEsik, lodKucuk, kopekLod; public readonly float lodPay;
        public readonly Vector3 altinRenk; public readonly float altinMetal, altinPuruz;
        public readonly Yer bere, doktorBand; public readonly Quaternion doktorBandDon;
        public readonly Dictionary<int, KarakterEq> forma = new Dictionary<int, KarakterEq>(); public readonly int bereliTakim = -1;
        public readonly string[] botUst; public readonly string botPantolon, botAyakkabi;
        readonly Dictionary<string, Esya> _bul = new Dictionary<string, Esya>();
        readonly Dictionary<string, Aski> _aski = new Dictionary<string, Aski>();

        static Dictionary<string, object> O(object o) => SCJson.O(o) ?? new Dictionary<string, object>();
        static object G(object o, string k) => SCJson.Get(SCJson.O(o), k);
        static Vector3 V3(object o) { var l = SCJson.L(o); return l.Count < 3 ? Vector3.zero : new Vector3(SCJson.F(l[0]), SCJson.F(l[1]), SCJson.F(l[2])); }
        static Vector4 V4(object o, float w = 0f) { var l = SCJson.L(o); return l.Count < 3 ? Vector4.zero : new Vector4(SCJson.F(l[0]), SCJson.F(l[1]), SCJson.F(l[2]), l.Count > 3 ? SCJson.F(l[3]) : w); }
        static Vector3[] KamOku(object o) { var l = SCJson.L(o); return l.Count < 2 ? null : new[] { V3(l[0]), V3(l[1]) }; }
        static string[] S(object o) { var l = SCJson.L(o); var y = new string[l.Count]; for (int i = 0; i < y.Length; i++) y[i] = SCJson.S(l[i]); return y; }
        static float[] F(object o) { var l = SCJson.L(o); var y = new float[l.Count]; for (int i = 0; i < y.Length; i++) y[i] = SCJson.F(l[i]); return y; }
        static bool Var(object o) => o is bool b ? b : o != null && SCJson.F(o) != 0f;
        static Yer YerOku(object o)
        {
            var q = SCJson.L(G(o, "don"));
            return new Yer { yer = WebKoordinat.Nokta(V3(G(o, "yer"))), don = q.Count == 4 ? WebKoordinat.Donus(SCJson.F(q[0]), SCJson.F(q[1]), SCJson.F(q[2]), SCJson.F(q[3])) : new Quaternion(0, 0, 0, 1), olcek = SCJson.F(G(o, "olcek"), 1f) };
        }

        public KarakterKatalog(string json, string aski = null)
        {
            var J = SCJson.O(SCJson.Parse(json));
            foreach (var y in KarakterEq.Sira) eq0[y] = SCJson.S(G(J["eq0"], y));
            eq0.kopek = Var(G(J["eq0"], "kopek"));
            foreach (var y in S(J["bosGecer"])) bosGecer[Array.IndexOf(KarakterEq.Sira, y)] = true;
            foreach (var o in SCJson.L(J["katalog"]))
            {
                var e = new Esya
                {
                    kat = SCJson.S(G(o, "kat")), id = SCJson.S(G(o, "id")), ad = SCJson.S(G(o, "ad")), hak = SCJson.S(G(o, "hak")), tur = SCJson.S(G(o, "tur")), gizle = SCJson.S(G(o, "gizle")), yuva = SCJson.S(G(o, "yuva")),
                    sn = SCJson.I(G(o, "sn")), rp = SCJson.I(G(o, "rp")), sivil = Var(G(o, "sivil")), destan = Var(G(o, "destan")), uzun = Var(G(o, "uzun")), cizgi = Var(G(o, "cizgi")), etek = Var(G(o, "etek")),
                    renk = V3(G(o, "renk")), kam = KamOku(G(o, "kam")), dosya = S(G(o, "dosya")), kar = S(G(o, "kar")),
                };
                esyalar.Add(e); _bul[e.kat + "." + e.id] = e;
            }
            foreach (var o in SCJson.L(J["kategori"])) { var l = SCJson.L(o); kategoriler.Add((SCJson.S(l[0]), SCJson.S(l[1]))); }
            foreach (var k in O(J["karakter"])) { var o = k.Value; kisiler[k.Key] = new Kisi { id = k.Key, ad = SCJson.S(G(o, "ad")), acik = SCJson.S(G(o, "acik")), boy = SCJson.F(G(o, "boy")), boyOran = SCJson.F(G(o, "boyOran")), birim = SCJson.F(G(o, "birim")), sirtZ = SCJson.F(G(o, "sirtZ")), kalca = WebKoordinat.Nokta(V3(G(o, "kalca"))), ozel = Var(G(o, "ozel")), sivil = Var(G(o, "sivil")), etek = Var(G(o, "etek")) }; }
            foreach (var k in O(J["renk"])) { var o = k.Value; takimlar[k.Key] = new Takim { ad = SCJson.S(G(o, "ad")), boyali = G(o, "r1") != null, r1 = V3(G(o, "r1")), r2 = V3(G(o, "r2")) }; }
            foreach (var k in O(J["kostum"])) { var o = k.Value; kostumler[k.Key] = new KostumB { id = k.Key, asil = SCJson.S(G(o, "asil"), k.Key), renk = SCJson.S(G(o, "renk")), ad = SCJson.S(G(o, "ad")), eld = SCJson.S(G(o, "eld")), kask = Var(G(o, "kask")), rp = Var(G(o, "rp")), sal = Var(G(o, "sal")), etek = Var(G(o, "etek")), bac = V3(G(J["bac"], k.Key)) }; }
            foreach (var k in O(J["takma"])) { var t = new Takma { yuva = SCJson.S(G(k.Value, "yuva")) }; foreach (var q in O(G(k.Value, "kar"))) t.kar[q.Key] = YerOku(q.Value); takmalar[k.Key] = t; }
            foreach (var k in O(J["eldiven"])) { var o = k.Value; eldivenler[k.Key] = new EldivenB { id = k.Key, ad = SCJson.S(G(o, "ad")), doku = SCJson.S(G(o, "doku")), hak = SCJson.S(G(o, "hak")), metal = SCJson.F(G(o, "metal")), puruz = SCJson.F(G(o, "puruz")), isi = SCJson.F(G(o, "isi")), kiz = Var(G(o, "kiz")), avuc = V3(G(o, "avuc")) }; }
            foreach (var k in O(J["parasutDesen"])) { var o = k.Value; parasutler[k.Key] = new ParasutB { id = k.Key, ad = SCJson.S(G(G(J["parasut"], k.Key), "ad")), doku = SCJson.S(G(o, "doku")), kenar = V4(G(o, "kenar")), ip = V4(G(o, "ip"), SCJson.F(G(o, "ipAlfa"), .5f)) }; }
            foreach (var k in O(J["kaskRenk"])) kaskRenk[k.Key] = V3(k.Value);
            { var g = J["nvg"]; nvgEksen = V3(G(g, "e")); nvgKay = V3(G(g, "k")); nvgAci = SCJson.F(G(g, "aci")); nvgSure = SCJson.F(G(g, "sure")); }
            foreach (var k in O(J["askiKume"])) askiKume[k.Key] = SCJson.S(k.Value);
            foreach (var k in O(J["cantaRenk"])) cantaRenk[k.Key] = SCJson.S(k.Value);
            foreach (var k in O(J["fcanta"])) cantaEn[k.Key] = SCJson.F(G(k.Value, "en"));
            foreach (var k in O(J["ayi"])) { cantaEn[k.Key] = SCJson.F(G(k.Value, "en")); ayiOl[k.Key] = SCJson.F(G(k.Value, "ol")); }
            cantaEn["turk"] = SCJson.F(G(J["cantaEn"], "turk"));
            foreach (var r in cantaRenk.Keys) { cantaEn["kucuk_" + r] = SCJson.F(G(J["cantaEn"], "k")); cantaEn["buyuk_" + r] = SCJson.F(G(J["cantaEn"], "b")); }
            sivilBos[0] = V3(G(J["sivilBos"], "ust")); sivilBos[1] = V3(G(J["sivilBos"], "pantolon")); sivilBos[2] = V3(G(J["sivilBos"], "ayakkabi"));
            var ton = SCJson.L(J["uniformaTon"]); uniformaTon = new Vector3[ton.Count]; for (int i = 0; i < ton.Count; i++) uniformaTon[i] = V3(ton[i]);
            boyu = SCJson.F(J["boyu"]); kafa = SCJson.F(J["kafa"]); goz = V3(J["goz"]);
            lodEsik = F(G(J["lod"], "esik")); lodKucuk = F(G(J["lod"], "kucuk")); kopekLod = F(G(J["lod"], "kopek")); lodPay = SCJson.F(G(J["lod"], "pay"));
            altinRenk = V3(G(J["gozlukAltin"], "renk")); altinMetal = SCJson.F(G(J["gozlukAltin"], "metal")); altinPuruz = SCJson.F(G(J["gozlukAltin"], "puruz"));
            doktorBand = YerOku(G(J["doktor"], "band")); { var q = SCJson.L(G(J["doktor"], "bandDon")); doktorBandDon = WebKoordinat.Donus(SCJson.F(q[0]), SCJson.F(q[1]), SCJson.F(q[2]), SCJson.F(q[3])); }
            if (SCJson.O(SCJson.Get(J, "bere")) != null)
            {
                bere = YerOku(G(J["bere"], "yer")); bereliTakim = SCJson.I(G(J["bere"], "bereli"));
                foreach (var k in O(G(J["bere"], "forma"))) { var e = new KarakterEq(eq0); foreach (var q in O(k.Value)) if (Array.IndexOf(KarakterEq.Sira, q.Key) >= 0) e[q.Key] = SCJson.S(q.Value); forma[SCJson.I(k.Key)] = e; }
            }
            botUst = S(G(J["bot"], "ust")); botPantolon = SCJson.S(G(J["bot"], "pantolon")); botAyakkabi = SCJson.S(G(J["bot"], "ayakkabi"));
            if (aski == null) return;
            foreach (var k in O(SCJson.Parse(aski)))
                foreach (var q in O(k.Value))
                {
                    var a = new Aski { b = SCJson.F(G(q.Value, "b")), e = SCJson.F(G(q.Value, "e")) }; var y = SCJson.L(G(q.Value, "y")); a.y = new Vector4[y.Count][];
                    for (int i = 0; i < y.Count; i++) { var l = SCJson.L(y[i]); a.y[i] = new Vector4[l.Count]; for (int j = 0; j < l.Count; j++) a.y[i][j] = V4(l[j]); }
                    _aski[k.Key + "|" + q.Key] = a;
                }
        }

        public Esya Bul(string kat, string id) => _bul.TryGetValue(kat + "." + id, out var e) ? e : null;
        public Aski AskiOlcu(string kar, string kostum) => _aski.TryGetValue(kar + "|" + kostum, out var a) ? a : null;
        /// <summary>karakterler.js › karTemiz: eski adlar ve bilinmeyenler.</summary>
        public string KarTemiz(string k) => k == "Erkek" ? "Ali" : k == "Esma" ? "Askim" : k != null && kisiler.ContainsKey(k) ? k : "Can";
        public bool Giyer(Esya e, string kar) => !e.etek || kisiler[kar].etek;
        /// <summary>game.js › botGiy: tek kişilik maçtaki botların sade giysisi.</summary>
        public KarakterEq BotEq(int no) { var e = new KarakterEq(eq0); e[KarakterEq.Ust] = botUst[no % botUst.Length]; e[KarakterEq.Pantolon] = botPantolon; e[KarakterEq.Ayakkabi] = botAyakkabi; return e; }

        // ------------------------------------------------------------ yükleme
        static Task<KarakterKatalog> _is;
        public static KarakterKatalog Hazir { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { _is = null; Hazir = null; }

        /// <summary>Kataloğu bir kez yükler (oyun boyunca bellekte kalır).</summary>
        public static Task<KarakterKatalog> Yukle() { if (_is != null && (_is.IsFaulted || _is.IsCanceled)) _is = null; return _is ??= Ac(); }
        static async Task<KarakterKatalog> Ac()
        {
            var a = await Icerik.Al<TextAsset>("Veri/kiyafet"); var b = await Icerik.Al<TextAsset>("Veri/aski");
            if (a == null || b == null) { _is = null; return null; }
            Hazir = new KarakterKatalog(a.text, b.text);
            Icerik.Birak<TextAsset>("Veri/kiyafet"); Icerik.Birak<TextAsset>("Veri/aski");
            return Hazir;
        }
    }
}
