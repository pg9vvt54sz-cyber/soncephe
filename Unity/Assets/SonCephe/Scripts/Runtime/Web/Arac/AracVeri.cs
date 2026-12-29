using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Arac
{
    /// <summary>Koltuk: oturma noktası (kök uzayı) ve camdan sarkma yönü (web sark: 1 sol, −1 sağ, 4 motosiklet, 0 yok).</summary>
    public struct AracKoltuk { public Vector3 yer; public int sark; }

    /// <summary>Teker ölçüsü. on: direksiyonla döner.</summary>
    public struct AracTeker { public Vector3 yer; public float r; public bool on; }

    /// <summary>Direksiyon eğrisi (arac.js D50): durunca kırma açısı, son hızdaki açı, daralma eğrisi, kırma ve toplama hızı, yanal ivme, yanal tutunma.</summary>
    public struct AracDirek { public float dur, son, egri, kir, topla, yanIvme, yanTut; }

    /// <summary>Bir aracın bütün değerleri. Hızlar m/sn, ivmeler m/sn², uzunluklar metre.</summary>
    public sealed class AracBilgi
    {
        public string id, ad, tip, sinif, surus, model, boya, ses, motorAile;
        public bool ozel, ikiKisilik, yakitli, kapali, acik, tank, siper, jet, makineli, direksiyonVar, gidonVar;
        public int rp, hava, bomba; public float max, ivme, fren, tutunma, can;
        public float boy, en, yuk, yariEn, yariBoy, taban, olcek;
        public AracDirek direk; public AracKoltuk[] koltuk; public AracTeker[] teker; public Vector3 gidonEksen; public Vector3[] namluUclari;
        /// <summary>Hava aracının ağırlık merkezinin yüksekliği (hava51.js cg).</summary>
        public float agirlikY;
        public float kuleDinlenme; public Vector3[] kuleNamluUcu;
        /// <summary>Kapalı aracın iç kesiti (arac.js ic): yarı en, alt ve üst cam yüksekliği, ön ve arka sınır; ic yoksa hepsi 0.</summary>
        public float icYariEn, icAlt, icUst, icOn, icArka;
        /// <summary>Sunucunun can ve en yüksek hız değerleri; sunucuda yoksa 0.</summary>
        public float sunucuCan, sunucuHiz, sunucuYaricap;
        public bool Modeli => model.Length > 0;
        public bool Motosiklet => tip == "motor";
    }

    /// <summary>Motor sesi ailesi (motorses.js AILE): katman frekansları, devir aralığı, ses ve süzgeç aralığı, vites sayısı.</summary>
    public sealed class MotorAilesi { public string id; public float[] frekans; public float devirAz, devirCok, sesAz, sesCok, kesAz, kesCok; public int vites; }

    /// <summary>Uçuş sınırları (arac.js, hava51.js).</summary>
    public struct UcusBilgi { public float ileri, geri, yan, cik, in_, don, en, kalk, stol, oto, yp, al, ark; }

    /// <summary>Tank topu ve tarama silahı (tank52.js TOP, top51.js MGT). alt/ust: namlu açısı sınırı (radyan).</summary>
    public struct TopBilgi { public float hiz, yercekimi, ara, hak, yaricap, hasar, aracHasar, omur, don, kal, alt, ust, yuk; }

    /// <summary>Veri/araclar.json: bütün araçların değerleri. Önce Yukle(), sonra Bul("Toros"). Elle değiştirilmez (Tools/Aktarim/is_arac.mjs).</summary>
    public static class AracVeri
    {
        static readonly Dictionary<string, AracBilgi> s_A = new Dictionary<string, AracBilgi>();
        static readonly Dictionary<string, MotorAilesi> s_M = new Dictionary<string, MotorAilesi>();
        static readonly Dictionary<string, string[]> s_S = new Dictionary<string, string[]>();
        static Task s_Is;
        public static bool Hazir { get; private set; }
        public static readonly List<AracBilgi> Hepsi = new List<AracBilgi>();
        /// <summary>Garaj sınıfı → araçlar: sedan, taksi, jip, motor, zirh, heli, siper, sipermg.</summary>
        public static IReadOnlyDictionary<string, string[]> Siniflar => s_S;
        public static UcusBilgi Heli { get; private set; }
        public static UcusBilgi Ucak { get; private set; }
        public static UcusBilgi Jet { get; private set; }
        public static TopBilgi Top { get; private set; }
        public static TopBilgi Tarama { get; private set; }
        public static int TaramaSerit { get; private set; }
        public static float TaramaDolum { get; private set; }
        public static float TurboHiz { get; private set; } = 1f;
        public static float TurboIvme { get; private set; } = 1f;
        public static float Depo { get; private set; }
        public static float YakitMetre { get; private set; }
        public static float YakitTurbo { get; private set; }
        /// <summary>Nakliye uçağının beş boyası: ad ve doku adresi.</summary>
        public static readonly List<KeyValuePair<string, string>> UcakBoyalari = new List<KeyValuePair<string, string>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/araclar"); if (t != null) Kur(t); else s_Is = null; }
        public static AracBilgi Bul(string id) => id != null && s_A.TryGetValue(id, out var a) ? a : null;
        public static MotorAilesi Motor(string aile) => aile != null && s_M.TryGetValue(aile, out var a) ? a : null;

        public static void Kur(string json)
        {
            s_A.Clear(); s_M.Clear(); s_S.Clear(); Hepsi.Clear(); UcakBoyalari.Clear();
            var j = WebTablo.Coz(json);
            foreach (var kv in WebTablo.Alt(j, "araclar"))
            {
                var d = SCJson.O(kv.Value); var o = WebTablo.Alt(d, "olcu"); var s = WebTablo.Alt(d, "sunucu"); var c = WebTablo.Alt(d, "ic"); var q = WebTablo.Alt(o, "kule");
                var dr = WebTablo.Sayilar(SCJson.Get(d, "direk"));
                var a = new AracBilgi
                {
                    id = kv.Key, ad = WebTablo.S(d, "ad"), tip = WebTablo.S(d, "tip"), sinif = WebTablo.S(d, "sinif"), surus = WebTablo.S(d, "surus"), model = WebTablo.S(d, "model"), boya = WebTablo.S(d, "boya"), ses = WebTablo.S(d, "ses"), motorAile = WebTablo.S(d, "motorAile"),
                    ozel = WebTablo.B(d, "ozel"), ikiKisilik = WebTablo.B(d, "ikiKisilik"), yakitli = WebTablo.B(d, "yakitli"), kapali = WebTablo.B(d, "kapali"), acik = WebTablo.B(d, "acik"), tank = WebTablo.B(d, "tank"), siper = WebTablo.B(d, "siper"), jet = WebTablo.B(d, "jet"), makineli = WebTablo.B(d, "makineli"),
                    direksiyonVar = WebTablo.Var(o, "direksiyon"), gidonVar = WebTablo.Var(o, "gidonEksen"), rp = WebTablo.I(d, "rp"), hava = WebTablo.I(d, "hava"), bomba = WebTablo.I(d, "bomba"),
                    max = WebTablo.F(d, "max"), ivme = WebTablo.F(d, "ivme"), fren = WebTablo.F(d, "fren"), tutunma = WebTablo.F(d, "tutunma"), can = WebTablo.F(d, "can"),
                    boy = WebTablo.F(o, "boy"), en = WebTablo.F(o, "en"), yuk = WebTablo.F(o, "yuk"), yariEn = WebTablo.F(o, "hx"), yariBoy = WebTablo.F(o, "hz"), taban = WebTablo.F(o, "taban"), olcek = WebTablo.F(o, "olcek", 1f),
                    gidonEksen = WebTablo.Nokta(o, "gidonEksen"), namluUclari = Noktalar(SCJson.Get(o, "namluUclari")), kuleDinlenme = WebTablo.F(q, "dinlenme"), kuleNamluUcu = Noktalar(SCJson.Get(q, "namluUcu")),
                    icYariEn = WebTablo.F(c, "hw"), icAlt = WebTablo.F(c, "yb"), icUst = WebTablo.F(c, "yt"), icOn = WebTablo.F(c, "z0"), icArka = WebTablo.F(c, "za"),
                    sunucuCan = WebTablo.F(s, "can"), sunucuHiz = WebTablo.F(s, "enHiz"), sunucuYaricap = WebTablo.F(s, "r"),
                };
                if (a.hava > 0) a.agirlikY = WebTablo.F(WebTablo.Alt(WebTablo.Alt(j, "havaTip"), a.jet ? "jet" : a.hava.ToString()), "cg");
                if (dr.Length == 7) a.direk = new AracDirek { dur = dr[0], son = dr[1], egri = dr[2], kir = dr[3], topla = dr[4], yanIvme = dr[5], yanTut = dr[6] };
                var kl = SCJson.L(SCJson.Get(d, "koltuk")); a.koltuk = new AracKoltuk[kl.Count];
                for (int i = 0; i < kl.Count; i++) { var k = SCJson.O(kl[i]); a.koltuk[i] = new AracKoltuk { yer = WebKoordinat.Nokta(WebTablo.F(k, "x"), WebTablo.F(k, "y"), WebTablo.F(k, "z")), sark = WebTablo.I(k, "sark") }; }
                var tl = SCJson.L(SCJson.Get(o, "teker")); a.teker = new AracTeker[tl.Count];
                for (int i = 0; i < tl.Count; i++) { var k = SCJson.O(tl[i]); a.teker[i] = new AracTeker { yer = WebTablo.Nokta(k, "yer"), r = WebTablo.F(k, "r", .35f), on = WebTablo.B(k, "on") }; }
                s_A[a.id] = a; Hepsi.Add(a);
            }
            foreach (var kv in WebTablo.Alt(j, "siniflar")) s_S[kv.Key] = WebTablo.Yazilar(kv.Value);
            foreach (var kv in WebTablo.Alt(WebTablo.Alt(j, "motor"), "aileler"))
            {
                var d = SCJson.O(kv.Value); float[] v = WebTablo.Sayilar(SCJson.Get(d, "d")), s = WebTablo.Sayilar(SCJson.Get(d, "ses")), k = WebTablo.Sayilar(SCJson.Get(d, "kes"));
                s_M[kv.Key] = new MotorAilesi { id = kv.Key, frekans = WebTablo.Sayilar(SCJson.Get(d, "F")), devirAz = v[0], devirCok = v[1], sesAz = s[0], sesCok = s[1], kesAz = k[0], kesCok = k[1], vites = WebTablo.I(d, "vites", 1) };
            }
            Heli = Ucus(WebTablo.Alt(j, "heli")); Ucak = Ucus(WebTablo.Alt(j, "ucak")); Jet = Ucus(WebTablo.Alt(j, "jet"));
            Top = TopOku(WebTablo.Alt(j, "top"), WebTablo.Alt(j, "topSunucu")); var mg = WebTablo.Alt(j, "taramali"); Tarama = TopOku(mg, WebTablo.Alt(j, "taramaliSunucu"));
            TaramaSerit = WebTablo.I(mg, "serit"); TaramaDolum = WebTablo.F(mg, "dol") / 1000f;
            var t = WebTablo.Alt(j, "turbo"); TurboHiz = WebTablo.F(t, "hiz", 1f); TurboIvme = WebTablo.F(t, "ivme", 1f);
            var y = WebTablo.Alt(j, "yakit"); Depo = WebTablo.F(y, "depo"); YakitMetre = WebTablo.F(y, "metreBasi"); YakitTurbo = WebTablo.F(y, "turboMetreBasi");
            foreach (var x in SCJson.L(SCJson.Get(j, "ucakBoyalari"))) { var d = SCJson.O(x); UcakBoyalari.Add(new KeyValuePair<string, string>(WebTablo.S(d, "ad"), WebTablo.S(d, "doku"))); }
            Hazir = true;
        }

        static Vector3[] Noktalar(object o) { var l = SCJson.L(o); var r = new Vector3[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = WebTablo.Nokta(l[i]); return r; }
        static UcusBilgi Ucus(Dictionary<string, object> d) => new UcusBilgi { ileri = WebTablo.F(d, "ileri"), geri = WebTablo.F(d, "geri"), yan = WebTablo.F(d, "yan"), cik = WebTablo.F(d, "cik"), in_ = WebTablo.F(d, "in"), don = WebTablo.F(d, "don"), en = WebTablo.F(d, "en"), kalk = WebTablo.F(d, "kalk"), stol = WebTablo.F(d, "stol"), oto = WebTablo.F(d, "oto"), yp = WebTablo.F(d, "yp"), al = WebTablo.F(d, "al"), ark = WebTablo.F(d, "ark") };
        // ara: sunucuda top ms, tarama sn; ikisi de saniyeye çevrilir
        static TopBilgi TopOku(Dictionary<string, object> d, Dictionary<string, object> s) { float a = WebTablo.F(d, "ara"); return new TopBilgi { hiz = WebTablo.F(d, "hiz"), yercekimi = WebTablo.F(d, "g"), ara = a > 20f ? a / 1000f : a, hak = WebTablo.F(d, "hak"), yaricap = WebTablo.F(d, "r"), hasar = WebTablo.F(s, "hasar"), aracHasar = WebTablo.F(s, "arac"), omur = WebTablo.F(d, "omur"), don = WebTablo.F(d, "don"), kal = WebTablo.F(d, "kal"), alt = WebTablo.F(d, "alt"), ust = WebTablo.F(d, "ust"), yuk = WebTablo.F(d, "yuk") }; }
    }
}
