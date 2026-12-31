using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>Elin silah uzayındaki yeri, dönüşü ve 15 parmak kemiğinin yerel dönüşü (baş, işaret, orta, yüzük, serçe × 3 boğum). tetikDisi: işaret parmağı tetiğin dışındayken 3 dönüş.</summary>
    public sealed class ElTutus { public Vector3 yer; public Quaternion donus; public Quaternion[] parmak, tetikDisi; }

    /// <summary>Bir karakterin bir silahı tutuşu. sol: kundak eli, sarjor: şarjörü tutan sol el (yoksa null).</summary>
    public sealed class SilahTutus { public ElTutus sag, sol, sarjor; }

    /// <summary>
    /// Silahın gövdeye göre duruşu: omuz cebine göre sola, yukarı, ileri (metre) ve namlu aşağı, sola dönüş, sola yatış (radyan). Web tanımı olduğu gibi durur;
    /// Unity'ye çevirme Konum() ve Donus() ile yapılır.
    /// </summary>
    public struct SilahPoz
    {
        public float x, y, z, egim, yon, yatis;
        public SilahPoz(float[] d) { x = d[0]; y = d[1]; z = d[2]; egim = d[3]; yon = d[4]; yatis = d[5]; }
        public Vector3 Konum => WebKoordinat.Nokta(x, y, z);
    }

    /// <summary>Tutuş profili (kavrama.js PROFIL): silah türüne göre pozlar. omuz: omuz hattının dönmesi, one: öne eğilme.</summary>
    public sealed class TutusProfili
    {
        public string id, sarjor; public float capraz, omuz, one, tepmeYer, tepmeDonus;
        public readonly Dictionary<string, SilahPoz> pozlar = new Dictionary<string, SilahPoz>();
        /// <summary>poz: hazir, nisan, kos, depar, yat, lobi, tekel.</summary>
        public bool Poz(string ad, out SilahPoz p) => pozlar.TryGetValue(ad, out p);
    }

    /// <summary>Karakterin silah ölçüleri (tutus.js KAR): omuz cebi, göz, sırt ve kalça yerleri kemikten uzaklık olarak bağlama duruşunun kök eksenlerinde; cepDonus (UpperChest), basDonus (Head), kalcaDonus (Right_UpperLeg) kemiklerin bağlama dönüşleri; kol boyları metre.</summary>
    public sealed class KarakterOlcu { public Vector3 cep, goz, sirt, kalca; public Quaternion cepDonus, kalcaDonus, basDonus; public float ustKol, onKol, omuz; }

    /// <summary>Ali'nin elle ayarlı duruşu (aliSilah.js): konum, açı (radyan), son iki sayı el ve baş payı.</summary>
    public struct AliDurus { public SilahPoz poz; public float el, bas; }

    /// <summary>Veri/tutus.json: karakter × silah tutuşları, duruş profilleri, bıçak tutuşu. Web kaynağı: tutus.js, kavrama.js, bicaktut.js, aliSilah.js.</summary>
    public static class TutusVeri
    {
        static readonly Dictionary<string, SilahTutus> s_T = new Dictionary<string, SilahTutus>();
        static readonly Dictionary<string, ElTutus> s_B = new Dictionary<string, ElTutus>();
        static readonly Dictionary<string, TutusProfili> s_P = new Dictionary<string, TutusProfili>();
        static readonly Dictionary<string, KarakterOlcu> s_K = new Dictionary<string, KarakterOlcu>();
        static readonly Dictionary<string, Dictionary<string, AliDurus>> s_A = new Dictionary<string, Dictionary<string, AliDurus>>();
        static Task s_Is;
        public static bool Hazir { get; private set; }
        /// <summary>Silahın sırta gittiği (iki el dolu) ve sağ elde kaldığı klipler (web klip adları).</summary>
        public static readonly HashSet<string> SirtKlip = new HashSet<string>(), SagElKlip = new HashSet<string>();
        /// <summary>Klip oynarken elde görünen eşya: "Bicak" ya da "ElBombasi".</summary>
        public static readonly Dictionary<string, string> ElEsya = new Dictionary<string, string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/tutus"); if (t != null) Kur(t); else s_Is = null; }

        /// <summary>karakter: Erkek, Askim, Can, Elif, Ahu, Aysun, Kumru… Karaktere özel tutuş; yoksa (Ali dahil) web'deki gibi ortak ("Erkek") tutuş (kavrama.js elVeri).</summary>
        public static SilahTutus Bul(string karakter, string silah) => s_T.TryGetValue(karakter + "|" + silah, out var t) || s_T.TryGetValue("Erkek|" + silah, out t) ? t : null;
        public static ElTutus Bicak(string karakter, string tur) => s_B.TryGetValue(karakter + "|" + tur, out var t) ? t : null;
        /// <summary>tur: SilahBilgi.tur ("taarruz", "keskin", "smg"…), "bicak" ya da "bomba".</summary>
        public static TutusProfili Profil(string tur) => s_P.TryGetValue(tur, out var t) ? t : null;
        public static KarakterOlcu Olcu(string karakter) => s_K.TryGetValue(karakter, out var t) ? t : null;
        /// <summary>durum: bekle, yuru, kos, depar, comel, hava, nisan, yat, surun.</summary>
        public static bool Ali(string tur, string durum, out AliDurus d) { d = default; return s_A.TryGetValue(tur, out var t) && t.TryGetValue(durum, out d); }

        /// <summary>Şarjör değiştirirken silahın duruşu (aliSilah.js DOLDUR); türün kendi duruşu yoksa ortak olan.</summary>
        public static bool AliDoldur(string tur, out AliDurus d) => s_D.TryGetValue(tur, out d) || s_D.TryGetValue("hep", out d);
        static readonly Dictionary<string, AliDurus> s_D = new Dictionary<string, AliDurus>();
        static AliDurus AliOku(object o) { var f = WebTablo.Sayilar(o); return new AliDurus { poz = new SilahPoz(f), el = f.Length > 6 ? f[6] : 0f, bas = f.Length > 7 ? f[7] : 0f }; }

        static Quaternion Q(object o) { var d = WebTablo.Sayilar(o); return d.Length == 4 ? WebKoordinat.Donus(d[0], d[1], d[2], d[3]) : Quaternion.identity; }
        static Quaternion[] QL(object o) { var l = SCJson.L(o); if (l.Count == 0) return null; var r = new Quaternion[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = Q(l[i]); return r; }
        static ElTutus El(object o)
        {
            var d = SCJson.O(o);
            return d == null ? null : new ElTutus { yer = WebTablo.Nokta(d, "p"), donus = Q(SCJson.Get(d, "q")), parmak = QL(SCJson.Get(d, "f")), tetikDisi = QL(SCJson.Get(d, "d")) };
        }

        public static void Kur(string json)
        {
            s_T.Clear(); s_B.Clear(); s_P.Clear(); s_K.Clear(); s_A.Clear(); SirtKlip.Clear(); SagElKlip.Clear(); ElEsya.Clear();
            var j = WebTablo.Coz(json);
            foreach (var kv in WebTablo.Alt(j, "el")) { var d = SCJson.O(kv.Value); s_T[kv.Key] = new SilahTutus { sag = El(SCJson.Get(d, "R")), sol = El(SCJson.Get(d, "L")), sarjor = El(SCJson.Get(d, "M")) }; }
            foreach (var kv in WebTablo.Alt(j, "bicak")) s_B[kv.Key] = El(SCJson.Get(SCJson.O(kv.Value), "R"));
            foreach (var kv in WebTablo.Alt(j, "profil"))
            {
                var d = SCJson.O(kv.Value); var t = WebTablo.Sayilar(SCJson.Get(d, "tepme"));
                var p = new TutusProfili { id = kv.Key, sarjor = WebTablo.S(d, "sarjor"), capraz = WebTablo.F(d, "capraz"), omuz = WebTablo.F(d, "omuz"), one = WebTablo.F(d, "one"), tepmeYer = t.Length > 0 ? t[0] : 0f, tepmeDonus = t.Length > 1 ? t[1] : 0f };
                foreach (var x in d) if (x.Value is List<object> l && l.Count == 6) p.pozlar[x.Key] = new SilahPoz(WebTablo.Sayilar(l));
                s_P[p.id] = p;
            }
            foreach (var kv in WebTablo.Alt(j, "karakter"))
            {
                var d = SCJson.O(kv.Value); var k = WebTablo.Sayilar(SCJson.Get(d, "kol"));
                s_K[kv.Key] = new KarakterOlcu { cep = WebTablo.Nokta(d, "cep"), goz = WebTablo.Nokta(d, "goz"), sirt = WebTablo.Nokta(d, "sirt"), kalca = WebTablo.Nokta(d, "kalca"), cepDonus = Q(SCJson.Get(d, "qC")), basDonus = Q(SCJson.Get(d, "qH")), kalcaDonus = Q(SCJson.Get(d, "qB")), ustKol = k.Length > 0 ? k[0] : 0f, onKol = k.Length > 1 ? k[1] : 0f, omuz = WebTablo.F(d, "omuz") };
            }
            foreach (var kv in WebTablo.Alt(WebTablo.Alt(j, "ali"), "durus"))
            {
                var t = s_A[kv.Key] = new Dictionary<string, AliDurus>();
                foreach (var x in SCJson.O(kv.Value)) t[x.Key] = AliOku(x.Value);
            }
            s_D.Clear(); foreach (var kv in WebTablo.Alt(WebTablo.Alt(j, "ali"), "doldur")) s_D[kv.Key] = AliOku(kv.Value);
            foreach (var s in WebTablo.Yazilar(SCJson.Get(j, "sirtKlip"))) SirtKlip.Add(s);
            foreach (var s in WebTablo.Yazilar(SCJson.Get(j, "sagElKlip"))) SagElKlip.Add(s);
            foreach (var kv in WebTablo.Alt(j, "elEsya")) ElEsya[kv.Key] = SCJson.S(kv.Value);
            Hazir = true;
        }
    }
}
