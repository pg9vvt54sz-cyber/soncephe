using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>Tepme (tepme56.js): derece ve oran çarpanları.</summary>
    public struct SilahTepme { public float dikey, yatay, geri, surukle, ilk; }

    /// <summary>Silahın üst rayı (durbunray.js). Yükseklikler silah uzayında metre.</summary>
    public sealed class SilahRay { public float y, z0, z1, zc; public bool sabit; public float gozY, gozZ, onY, onZ, gozUzak; }

    /// <summary>Bir silahın bütün değerleri. Noktalar silah uzayındadır (Unity ekseni: +Z namlu, +Y yukarı, metre).</summary>
    public sealed class SilahBilgi
    {
        public string id, ad, tur, turAd, atis, dolumSesi, ses, sesUzak, kalibre;
        public int no, sarjor, yedek, parca, cesit, isabetTavani;
        public float hasar, botHasar, aralik, sacilma, geriTepme, menzil, dolum, kurma, alev, aracHasar;
        public bool fuze, keskin, ustenDolum;
        public string[] yuvalar;
        public SilahTepme tepme;
        public SilahRay ray;
        public Vector3 namlu, dipcik, kabza, tetik, kovan, surgu;
        public bool dipcikVar, kovanVar, surguVar;
        /// <summary>Nişangâh çizgisinin yüksekliği.</summary>
        public float gez;
        public Bounds kutu, sarjorKutu;
        /// <summary>Sunucunun kullandığı değerler [hasar, aralık, menzil, parça]; sunucuda yoksa null.</summary>
        public float[] sunucu;
        public string Model => "Silah/" + id;
        public bool Tabanca => tur == "tabanca";
    }

    /// <summary>Dürbün ölçüsü (durbun.js DURBUN): h merceğin raydan yüksekliği, a göz merceğinin z'si, r yarıçap, d gözün uzaklığı, yz yan nişangâh payı.</summary>
    public sealed class DurbunBilgi { public string id, ad, kisaAd; public float buyutme, h, a, b, r, d, yz, egik; public string Model => "Silah/Durbun_" + id; }

    /// <summary>Eklentinin çarpanları (canta.js): 1 = etkisiz.</summary>
    public sealed class EklentiBilgi { public string id, yuva; public float tepme, dagilma, sarjor, dolum; public string Model => "Silah/Ek_" + id; }

    /// <summary>İsabet kapsülü (isabet.js PARCA). kemik ve uc web kemik adlarıdır.</summary>
    public struct IsabetParca { public string kemik, uc; public float r, uzat; public bool bas; }

    /// <summary>Bıçak vuruşu (bicakvur.js): süre, isabet anı ve erişim.</summary>
    public struct BicakVurus { public string klip; public float sure, an, erim; public bool agir; }

    /// <summary>Hasar ve saçılma kuralları (game.js, sunucu/mac.js).</summary>
    public sealed class SilahKural
    {
        public float kafa, menzilKayip, kaskAsinma, zirhPay, yaraliCarpan; public float[] kaskKes; public float keskinAlt, keskinUst;
        public float bicakHafif, bicakAgir, bicakMenzil, bicakMenzilAgir, bicakAra, bicakAraAgir, yumrukHasar, yumrukMenzil, yumrukAra;
        public float bombaYaricap, bombaHasar, bombaUs, bombaFitil, bombaHiz, bombaYukari, bombaYercekimi;
        public float sacNisanDurbun, sacNisan, sacFpp, sacHareket, sacComelik, sacHavada, sacIlkEsik, sacIlk, sacNormal, sesSusturucu, sesNormal;
    }

    /// <summary>Güdümlü füze (fuzeatar52.js): hız m/sn, dönüş rad/sn, kilit süresi, patlama yarıçapı.</summary>
    public struct FuzeKural { public float hiz, don, omur, menzil, kilit, yaricap, enAz, koni, koniDurbun; }

    /// <summary>
    /// Veri/silahlar.json: bütün silah, dürbün, eklenti ve hasar değerleri. Önce Yukle(), sonra Bul("M416").
    /// Tablo web ve sunucu kaynağından otomatik dökülür (Tools/Aktarim/is_tablo.mjs); elle değiştirilmez.
    /// </summary>
    public static class SilahVeri
    {
        static readonly Dictionary<string, SilahBilgi> s_S = new Dictionary<string, SilahBilgi>();
        static readonly Dictionary<string, DurbunBilgi> s_D = new Dictionary<string, DurbunBilgi>();
        static readonly Dictionary<string, EklentiBilgi> s_E = new Dictionary<string, EklentiBilgi>();
        static readonly Dictionary<string, BicakVurus> s_B = new Dictionary<string, BicakVurus>();
        static Task s_Is;

        public static bool Hazir { get; private set; }
        /// <summary>Profil ve sunucu sırasıyla silahlar.</summary>
        public static readonly List<SilahBilgi> Hepsi = new List<SilahBilgi>();
        public static readonly List<DurbunBilgi> Durbunler = new List<DurbunBilgi>();
        public static readonly List<EklentiBilgi> Eklentiler = new List<EklentiBilgi>();
        public static IsabetParca[] Isabet { get; private set; } = new IsabetParca[0];
        public static SilahKural Kural { get; private set; }
        public static FuzeKural Fuze { get; private set; }
        /// <summary>Beş bıçak modeli: "Silah/Bicak_&lt;tür&gt;".</summary>
        public static readonly string[] Bicaklar = { "komando", "karambit", "avci", "kelebek", "pala" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }

        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc()
        {
            string t = await WebTablo.Metin("Veri/silahlar");
            if (t != null) Kur(t); else s_Is = null;   // ağ gelince yeniden denenebilsin
        }

        public static SilahBilgi Bul(string id) => id != null && s_S.TryGetValue(id, out var s) ? s : null;
        public static DurbunBilgi Durbun(string id) => id != null && s_D.TryGetValue(id, out var s) ? s : null;
        public static EklentiBilgi Eklenti(string id) => id != null && s_E.TryGetValue(id, out var s) ? s : null;
        /// <summary>vurus: "sag", "sol", "agir", "cek", "bak".</summary>
        public static BicakVurus Bicak(string vurus) => s_B.TryGetValue(vurus, out var b) ? b : default;

        // ---- atış hızı
        /// <summary>Oyunun atış hızı ve tepmesi kullanılır. Web tablosuyla karşılaştıran sınamalar kapatır.</summary>
        public static bool GercekHiz = true;
        // İki mermi arası web tablosundakinin 1,2'de biridir (M416: 0,125 sn). Sunucu vuruş payını kendi hızının 1,15 katıyla doldurur (sunucu/mac.js atisHak): bu hızda dolu şarjörün her vuruşu sayılır.
        // 0,086 sn (gerçek M416) denendi: kullanıcı çok hızlı buldu, sunucu da uzun serilerin bir bölümünü saymıyordu.
        static readonly HashSet<string> s_Seri = new HashSet<string> { "M416", "M16", "AUG", "AKM", "Groza", "M249", "Uzi", "UMP", "M1911" };
        // Kurmalı keskin nişancıda bekleme kısadır: basınca geç ateş etme duygusunu sürgü beklemesi veriyordu (web: 1,25 / 1,05 / 1,4 sn). Sunucunun vuruş payı beş fişeklik şarjörün hepsine yeter (AtisGezTesti).
        static readonly Dictionary<string, float> s_Kurmali = new Dictionary<string, float> { { "Kar98", .9f }, { "M24", .8f }, { "AWM", 1f } };
        const float HizOrani = 1.2f, Tirmanma = 1.25f, Savrulma = 1.35f, Itme = 1.2f;
        /// <summary>Tırmanma dürbüne bakılırken aşağı çekilerek karşılanır; kabza, kompansatör ve dipçik üçte birinden çoğunu alır.</summary>
        static void HizKoy(SilahBilgi s)
        {
            if (s_Kurmali.TryGetValue(s.id, out float k)) { s.aralik = Mathf.Min(s.aralik, k); return; }
            if (!s_Seri.Contains(s.id) || s.aralik <= 0f) return; s.aralik /= HizOrani;
            var t = s.tepme; t.dikey *= Tirmanma; t.yatay *= Savrulma; t.surukle *= Savrulma; t.geri *= Itme; s.tepme = t;
        }

        public static void Kur(string json)
        {
            s_S.Clear(); s_D.Clear(); s_E.Clear(); s_B.Clear(); Hepsi.Clear(); Durbunler.Clear(); Eklentiler.Clear();
            var j = WebTablo.Coz(json);
            var sun = WebTablo.Alt(WebTablo.Alt(j, "sunucu"), "SIL"); var arac = WebTablo.Alt(WebTablo.Alt(j, "sunucu"), "SIL_ARAC");
            foreach (var kv in WebTablo.Alt(j, "silahlar"))
            {
                var d = SCJson.O(kv.Value); var n = WebTablo.Alt(d, "nokta"); var t = WebTablo.Alt(d, "tepme");
                var s = new SilahBilgi
                {
                    id = kv.Key, ad = WebTablo.S(d, "ad"), tur = WebTablo.S(d, "tur"), turAd = WebTablo.S(d, "turAd"), atis = WebTablo.S(d, "atis"), dolumSesi = WebTablo.S(d, "dolumSesi"),
                    ses = WebTablo.S(d, "ses"), sesUzak = WebTablo.S(d, "sesUzak"), kalibre = WebTablo.S(d, "kalibre"),
                    no = WebTablo.I(d, "no"), sarjor = WebTablo.I(d, "sarjor"), yedek = WebTablo.I(d, "yedek"), parca = WebTablo.I(d, "parca", 1), cesit = WebTablo.I(d, "cesit", 1), isabetTavani = WebTablo.I(d, "isabetTavani"),
                    hasar = WebTablo.F(d, "hasar"), botHasar = WebTablo.F(d, "botHasar"), aralik = WebTablo.F(d, "aralik"), sacilma = WebTablo.F(d, "sacilma"), geriTepme = WebTablo.F(d, "geriTepme"),
                    menzil = WebTablo.F(d, "menzil"), dolum = WebTablo.F(d, "dolum"), kurma = WebTablo.F(d, "kurma"), alev = WebTablo.F(d, "alev", 1f), aracHasar = WebTablo.F(arac, kv.Key),
                    fuze = WebTablo.B(d, "fuze"), keskin = WebTablo.B(d, "keskin"), ustenDolum = WebTablo.B(d, "ustenDolum"), yuvalar = WebTablo.Yazilar(SCJson.Get(d, "yuvalar")),
                    tepme = new SilahTepme { dikey = WebTablo.F(t, "dikey"), yatay = WebTablo.F(t, "yatay"), geri = WebTablo.F(t, "geri"), surukle = WebTablo.F(t, "surukle"), ilk = WebTablo.F(t, "ilk", 1f) },
                    namlu = WebTablo.Nokta(n, "namlu"), dipcik = WebTablo.Nokta(n, "dipcik"), kabza = WebTablo.Nokta(n, "kabza"), tetik = WebTablo.Nokta(n, "tetik"), kovan = WebTablo.Nokta(n, "kovan"), surgu = WebTablo.Nokta(n, "surgu"),
                    dipcikVar = WebTablo.Var(n, "dipcik"), kovanVar = WebTablo.Var(n, "kovan"), surguVar = WebTablo.Var(n, "surgu"), gez = WebTablo.F(n, "gez"),
                    kutu = Kutu(SCJson.Get(n, "kutu")), sarjorKutu = Kutu(SCJson.Get(n, "sarjorKutu")), sunucu = WebTablo.Var(sun, kv.Key) ? WebTablo.Sayilar(sun[kv.Key]) : null,
                };
                if (GercekHiz) HizKoy(s);
                var r = SCJson.O(SCJson.Get(d, "ray"));
                if (r != null)
                {
                    var g = WebTablo.Sayilar(SCJson.Get(r, "goz"));
                    s.ray = new SilahRay { y = WebTablo.F(r, "y"), z0 = WebTablo.F(r, "z0"), z1 = WebTablo.F(r, "z1"), zc = WebTablo.F(r, "zc"), sabit = WebTablo.B(r, "sabit"), gozY = g[0], gozZ = g[1], onY = g[2], onZ = g[3], gozUzak = g[4] };
                }
                s_S[s.id] = s; Hepsi.Add(s);
            }
            Hepsi.Sort((a, b) => a.no.CompareTo(b.no));
            var nis = WebTablo.Alt(j, "nisangah");
            foreach (var kv in WebTablo.Alt(j, "durbunler"))
            {
                var d = SCJson.O(kv.Value); var a = WebTablo.Alt(nis, kv.Key);
                var x = new DurbunBilgi { id = kv.Key, ad = WebTablo.S(a, "ad"), kisaAd = WebTablo.S(a, "kisa"), buyutme = WebTablo.F(a, "buyutme", 1f), h = WebTablo.F(d, "h"), a = WebTablo.F(d, "a"), b = WebTablo.F(d, "b"), r = WebTablo.F(d, "r"), d = WebTablo.F(d, "d"), yz = WebTablo.F(d, "yz"), egik = WebTablo.F(d, "egik") };
                s_D[x.id] = x; Durbunler.Add(x);
            }
            foreach (var kv in WebTablo.Alt(j, "eklentiler"))
            {
                var d = SCJson.O(kv.Value);
                var x = new EklentiBilgi { id = kv.Key, yuva = WebTablo.S(d, "yuva"), tepme = WebTablo.F(d, "tepme", 1f), dagilma = WebTablo.F(d, "dagilma", 1f), sarjor = WebTablo.F(d, "sarjor", 1f), dolum = WebTablo.F(d, "dolum", 1f) };
                s_E[x.id] = x; Eklentiler.Add(x);
            }
            var klip = WebTablo.Alt(j, "bicakKlip");
            foreach (var kv in WebTablo.Alt(j, "bicakVurus"))
            {
                var d = SCJson.O(kv.Value);
                s_B[kv.Key] = new BicakVurus { klip = WebTablo.S(klip, kv.Key), sure = WebTablo.F(d, "T"), an = WebTablo.F(d, "an"), erim = WebTablo.F(d, "erim"), agir = WebTablo.I(d, "ag") == 1 };
            }
            var pl = SCJson.L(SCJson.Get(j, "isabetParca"));
            Isabet = new IsabetParca[pl.Count];
            for (int i = 0; i < Isabet.Length; i++)
            {
                var d = SCJson.O(pl[i]);
                Isabet[i] = new IsabetParca { kemik = WebTablo.S(d, "kemik"), uc = WebTablo.S(d, "uc"), r = WebTablo.F(d, "r"), uzat = WebTablo.F(d, "uz"), bas = WebTablo.I(d, "bas") == 1 };
            }
            var k = WebTablo.Alt(j, "kurallar"); var b = WebTablo.Alt(k, "bicak"); var y = WebTablo.Alt(k, "yumruk"); var m = WebTablo.Alt(k, "bomba"); var c = WebTablo.Alt(k, "sacilma"); var ku = WebTablo.Sayilar(SCJson.Get(k, "keskinAltUst"));
            Kural = new SilahKural
            {
                kafa = WebTablo.F(k, "kafa"), menzilKayip = WebTablo.F(k, "menzilKayip"), kaskAsinma = WebTablo.F(k, "kaskAsinma"), zirhPay = WebTablo.F(k, "zirhPay"), yaraliCarpan = WebTablo.F(k, "yaraliCarpan"), kaskKes = WebTablo.Sayilar(SCJson.Get(k, "kaskKes")),
                keskinAlt = ku[0], keskinUst = ku[1],
                bicakHafif = WebTablo.F(b, "hafif"), bicakAgir = WebTablo.F(b, "agir"), bicakMenzil = WebTablo.F(b, "menzil"), bicakMenzilAgir = WebTablo.F(b, "menzilAgir"), bicakAra = WebTablo.F(b, "ara"), bicakAraAgir = WebTablo.F(b, "araAgir"),
                yumrukHasar = WebTablo.F(y, "hasar"), yumrukMenzil = WebTablo.F(y, "menzil"), yumrukAra = WebTablo.F(y, "ara"),
                bombaYaricap = WebTablo.F(m, "yaricap"), bombaHasar = WebTablo.F(m, "hasar"), bombaUs = WebTablo.F(m, "us"), bombaFitil = WebTablo.F(m, "fitil"), bombaHiz = WebTablo.F(m, "hiz"), bombaYukari = WebTablo.F(m, "yukari"), bombaYercekimi = WebTablo.F(m, "g"),
                sacNisanDurbun = WebTablo.F(c, "nisanDurbun"), sacNisan = WebTablo.F(c, "nisan"), sacFpp = WebTablo.F(c, "fpp"), sacHareket = WebTablo.F(c, "hareket"), sacComelik = WebTablo.F(c, "comelik"), sacHavada = WebTablo.F(c, "havada"),
                sacIlkEsik = WebTablo.F(c, "ilkMermiEsik"), sacIlk = WebTablo.F(c, "ilkMermi"), sacNormal = WebTablo.F(c, "normal"), sesSusturucu = WebTablo.F(WebTablo.Alt(k, "ses"), "susturucu"), sesNormal = WebTablo.F(WebTablo.Alt(k, "ses"), "normal"),
            };
            var f = WebTablo.Alt(j, "fuze");
            Fuze = new FuzeKural { hiz = WebTablo.F(f, "hiz"), don = WebTablo.F(f, "don"), omur = WebTablo.F(f, "omur"), menzil = WebTablo.F(f, "menzil"), kilit = WebTablo.F(f, "kilit"), yaricap = WebTablo.F(f, "R"), enAz = WebTablo.F(f, "en"), koni = WebTablo.F(f, "koni"), koniDurbun = WebTablo.F(f, "koniD") };
            Hazir = true;
        }

        static Bounds Kutu(object o)
        {
            var l = SCJson.L(o);
            if (l.Count < 2) return default;
            Vector3 a = WebTablo.Nokta(l[0]), b = WebTablo.Nokta(l[1]);
            return new Bounds((a + b) * .5f, new Vector3(Mathf.Abs(b.x - a.x), b.y - a.y, b.z - a.z));
        }

        /// <summary>
        /// Nişan hattı (durbun.js hat()): gözün hizalanacağı arka nokta, hattın eğimi (derece, + öndeki nokta yukarıda), silahın yatışı (derece) ve gözün uzaklığı. Işınsız silahta false.
        /// </summary>
        public static bool Hat(string silah, string ana, bool yan, out Vector3 nokta, out float egim, out float yatis, out float uzak)
        {
            nokta = default; egim = yatis = uzak = 0f;
            var s = Bul(silah);
            if (s == null || s.ray == null) return false;
            var r = s.ray; const float gom = .0003f;
            if (yan)
            {
                var D = Durbun("yan"); var A = Durbun(ana); float k = .70710678f * D.h, y = r.y - gom, z = A != null ? r.zc + A.yz : r.zc;
                nokta = new Vector3(k, y + k, z + D.a); yatis = -D.egik * Mathf.Rad2Deg; uzak = D.d; return true;
            }
            var a = Durbun(ana);
            if (a != null) { nokta = new Vector3(0f, r.y - gom + a.h, r.zc + a.a); uzak = a.d; return true; }
            nokta = new Vector3(0f, r.gozY, r.gozZ); egim = Mathf.Atan2(r.onY - r.gozY, r.onZ - r.gozZ) * Mathf.Rad2Deg; uzak = r.gozUzak;
            return true;
        }
    }
}
