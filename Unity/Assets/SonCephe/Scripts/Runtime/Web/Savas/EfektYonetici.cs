using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Performance;
using SonCephe.Web.Esya;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Bütün savaş efektlerinin tek girişi (game.js efektler): namlu alevi, mermi izi, yüzey isabeti, patlama, yangın, boş kovan, desen efektleri, kelebekler. Kendiliğinden kurulur;
    /// Hazirla() yükleme ekranında çağrılır. Hepsi havuzludur: maçta yeni nesne ve malzeme oluşmaz.
    /// </summary>
    [DefaultExecutionOrder(120)]
    public class EfektYonetici : MonoBehaviour
    {
        static EfektYonetici s_Ben; static Task s_Is; static bool s_Kapaniyor;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Ben = null; s_Is = null; s_Kapaniyor = false; Patladi = null; }

        /// <summary>Bir patlama çizildi (yer, yarıçap): kamera sarsıntısı ve bulanıklık bunu dinler.</summary>
        public static event Action<Vector3, float> Patladi;
        /// <summary>Kurulduysa yönetici; efekt çağrıları kurulmadan önce yok sayılır.</summary>
        public static EfektYonetici Ben => s_Ben;
        public static bool Hazir => s_Ben != null && s_Ben._duman != null;
        /// <summary>Sis yumaklarını SisYonetici yazar.</summary>
        internal static DumanHavuzu Duman => s_Ben != null ? s_Ben._duman : null;
        /// <summary>Düşük grafik: parça sayısı azalır.</summary>
        public static bool Az => PerfState.Particles < .75f;

        AtesGorseli _ates; DesenEfektCizici _desen; DumanHavuzu _duman; KelebekCizici _kelebek; YanginCizici _yangin; readonly KovanHavuzu _kovan = new KovanHavuzu();
        Light _isik; float _isikT; readonly Dictionary<int, float> _vurus = new Dictionary<int, float>(); Transform _kam;

        /// <summary>Yükleme ekranında: malzemeler, kovanlar ve verilen desenlerin 3B sahneleri. İkinci çağrı yalnız yeni silah ve desenleri ekler.</summary>
        public static async Task Hazirla(IEnumerable<string> silahlar = null, IEnumerable<string> desenler = null)
        {
            if (s_Kapaniyor) return;
            if (s_Ben == null) { var g = new GameObject("Efektler"); DontDestroyOnLoad(g); g.AddComponent<EfektYonetici>(); }
            var b = s_Ben; if (s_Is == null) s_Is = b.Kur(); await s_Is; if (b == null) return; if (b._duman == null) { s_Is = null; return; }
            if (silahlar != null) await b._kovan.Hazirla(silahlar);
            if (desenler != null) foreach (var d in desenler) await VitrinSahnesi.Hazirla(d);
        }
        void Awake() { if (s_Ben != null && s_Ben != this) { Destroy(gameObject); return; } s_Ben = this; }

        async Task Kur()
        {
            await Task.WhenAll(SilahVeri.Yukle(), EsyaVeri.Yukle(), DesenVeri.Yukle());
            Material alev = await EfektAgi.MalzemeAl("NamluAlevi"), iz = await EfektAgi.MalzemeAl("MermiIzi"), desen = await EfektAgi.MalzemeAl("DesenEfekti"), duman = await EfektAgi.MalzemeAl("Duman"), kel = await EfektAgi.MalzemeAl("Kelebek"), yan = await EfektAgi.MalzemeAl("Yangin");
            string at = await WebTablo.Metin("Veri/efekt_atlas");
            if (this == null || alev == null || iz == null || desen == null || duman == null || kel == null || yan == null || at == null) return;
            var goz = new Dictionary<string, int>(256); foreach (var kv in WebTablo.Alt(WebTablo.Coz(at), "goz")) { var l = SCJson.L(kv.Value); goz[kv.Key] = SCJson.I(l[0]) * 64 + SCJson.I(l[1]); }
            var e = transform; int enCok = DevicePerformanceDetector.Tier <= DeviceTier.Dusuk ? 70 : DevicePerformanceDetector.Tier <= DeviceTier.Yuksek ? 130 : 240;
            _ates = new AtesGorseli(alev, iz, e); _desen = new DesenEfektCizici(desen, goz, e); _kelebek = new KelebekCizici(kel, enCok <= 70, e); _yangin = new YanginCizici(yan, e); _duman = new DumanHavuzu(duman, enCok, e);
            var g = new GameObject("NamluIsigi"); g.transform.SetParent(e, false); _isik = g.AddComponent<Light>(); _isik.type = LightType.Point; _isik.shadows = LightShadows.None; _isik.enabled = false;
        }

        void LateUpdate()
        {
            if (_duman == null) return;
            var k = KareYonetici.Kamera != null ? KareYonetici.Kamera : Camera.main; _kam = k != null ? k.transform : null; float dt = Time.deltaTime;
            _ates.Kare(dt); _kovan.Kare(dt); _yangin.Kare(dt); _kelebek.Kare(dt); _desen.Kare(dt, _kam, Az); SisYonetici.Yaz(_duman, dt, Kamera); _duman.Kare(dt, _kam);
            if (_isikT > 0f && (_isikT -= dt) <= 0f) _isik.enabled = false;
        }
        void OnApplicationQuit() { s_Kapaniyor = true; }
        static Vector3 Kamera => s_Ben != null && s_Ben._kam != null ? s_Ben._kam.position : Vector3.zero;
        static float R(float a, float b) => UnityEngine.Random.Range(a, b);

        // web ışığı kandela, URP ışığı π kat parlaktır
        void Isik(Vector3 yer, Color r, float guc, float uzak, float sure) { _isik.transform.position = yer; _isik.color = r; _isik.intensity = guc / Mathf.PI; _isik.range = uzak; _isik.enabled = true; _isikT = sure; }

        // ------------------------------------------------------------------ ateş
        public static bool KelebekMi(string desenKodu, string silah) => silah == "M416" && DesenVeri.Silah(desenKodu, "M416") == "M416.6";
        /// <summary>Namlu alevi, ışığı ve boş kovan. kis: susturucu .3, alev gizleyen .6; kovan false ise kovanı çağıran atar (birinci şahıs).</summary>
        public static void NamluAtesi(Vector3 namlu, Vector3 yon, string silah, float kis = 1f, string desenKodu = null, bool kovan = true)
        {
            if (!Hazir) return; var b = s_Ben; var s = SilahVeri.Bul(silah); bool pem = KelebekMi(desenKodu, silah); yon.Normalize();
            float px = PikselBoy(namlu, .55f);   // uzaktaki alev en az ~5 nokta kalır: kim nereden ateş ediyor seçilir
            b._ates.AlevAt(namlu, yon, (s != null ? s.alev : 1f) * kis * (px >= 5f ? 1f : Mathf.Min(2.7f, 5f / Mathf.Max(px, .1f))), pem);
            if (kovan && s != null) b._kovan.At(namlu, yon, silah, Kamera); if (kis >= .5f) b.Isik(namlu, pem ? new Color32(0xff, 0x6f, 0xc0, 255) : new Color32(0xff, 0xaa, 0x55, 255), 6f, 14f, .05f);
        }
        /// <summary>Birinci şahıs silahının alevi (web/game.js vmUpdate, vmShot): alev gözün önündeki küçültülmüş silaha göre küçülür, dünyayı aydınlatan ışık küçülmez, kovan göz uzayında atılır.</summary>
        public static void NamluAtesiGoz(Vector3 namlu, Vector3 yon, string silah, float kis, float olcek, string desenKodu, Vector3 namluGoz, Transform gozUzayi)
        {
            if (!Hazir) return; var b = s_Ben; var s = SilahVeri.Bul(silah); bool pem = KelebekMi(desenKodu, silah); b._ates.AlevAt(namlu, yon.normalized, 1.05f * (s != null ? s.alev : 1f) * kis * olcek, pem); b._kovan.Gozde(namluGoz, silah, gozUzayi);
            b.Isik(namlu, pem ? new Color32(0xff, 0x6f, 0xc0, 255) : new Color32(0xff, 0xaa, 0x55, 255), 5f, 14f, .05f);
        }
        static float PikselBoy(Vector3 p, float boy) { var k = KareYonetici.Kamera != null ? KareYonetici.Kamera : Camera.main; if (k == null) return 99f; float u = Vector3.Distance(p, k.transform.position); return boy / Mathf.Max(.1f, u) * k.pixelHeight / (2f * Mathf.Tan(k.fieldOfView * .5f * Mathf.Deg2Rad)); }
        /// <summary>Yalnız kovan (susturuculu uzak atış).</summary>
        public static void Kovan(Vector3 namlu, Vector3 yon, string silah) { if (Hazir) s_Ben._kovan.At(namlu, yon.normalized, silah, Kamera); }
        /// <summary>Birinci şahısta kovan: n namlunun silah görünümü uzayındaki yeri.</summary>
        public static void KovanGozde(Vector3 n, string silah, Transform gozUzayi) { if (Hazir) s_Ben._kovan.Gozde(n, silah, gozUzayi); }
        /// <summary>Uçan mermi izi; rengi kalibrenindir.</summary>
        public static void MermiIzi(Vector3 a, Vector3 b, string silah) { if (!Hazir) return; var s = SilahVeri.Bul(silah); Color c = s != null ? EsyaVeri.KalibreRengi(s.kalibre) : new Color32(0xff, 0xe2, 0xa0, 255); s_Ben._ates.Mermi(a, b, Color.Lerp(c.linear, Color.white, .35f)); }
        /// <summary>Ağdaki kişinin atışı: alev, kovan ve duvarda biten iz (90 m içinde).</summary>
        public static void UzakAtis(Vector3 namlu, Vector3 yon, string silah, string desenKodu, bool susturucu)
        {
            if (!Hazir) return; if (susturucu) Kovan(namlu, yon, silah); else NamluAtesi(namlu, yon, silah, 1f, desenKodu);
            float L = (namlu - Kamera).sqrMagnitude < 8100f ? SavasDunyasi.Isin(namlu, yon, 70f) : 70f; MermiIzi(namlu, namlu + yon * L, silah);
        }

        // ------------------------------------------------------------------ isabet ve patlama
        static readonly Color s_Kan = new Color32(0x8a, 0x0b, 0x0b, 255), s_Toz = new Color32(0xb0, 0xa8, 0x98, 255), s_Kara = new Color32(0x4a, 0x45, 0x40, 255);
        /// <summary>Merminin değdiği yer: toz (ette kırmızı pus) ve yüzeyin sesi. malzeme: "et", "metal", "tahta", "toprak", "beton".</summary>
        public static void Carpma(Vector3 yer, string malzeme, bool ses = true)
        {
            bool et = malzeme == "et";
            if (Hazir) for (int i = 0; i < (et ? 3 : 2); i++) s_Ben._duman.Ekle(yer + new Vector3(R(-.1f, .1f), R(0f, .2f), R(-.1f, .1f)), et ? .5f : .7f, .5f, et ? s_Kan : s_Toz, 1.5f, .3f);
            if (!ses) return;
            SesCalar.Cal(et ? "carpma_et" : malzeme == "metal" ? "carpma_metal" : malzeme == "tahta" ? "carpma_tahta" : malzeme == "toprak" ? "carpma_toprak" : "carpma_beton", yer, .5f, R(.9f, 1.15f), 50f);
            if (!et && (malzeme == "metal" || malzeme == "beton") && UnityEngine.Random.value < .22f) SesCalar.Cal("sekme", yer, .35f, R(.9f, 1.15f), 40f);
        }
        /// <summary>El bombası, füze, tank mermisi ve araç patlaması. dumanSayisi 10; dumanBuyu sık patlayan Çanakkale'de .6.</summary>
        public static void Patlama(Vector3 yer, float yaricap = 8f, int dumanSayisi = 10, float dumanBuyu = 2f)
        {
            SesCalar.Cal("patlama", yer, 1.3f, R(.9f, 1.05f), 400f); Patladi?.Invoke(yer, yaricap); if (!Hazir) return; var d = s_Ben._duman;
            d.Ekle(yer + Vector3.up, 9f, .35f, Color.white, 6f, 0f, true);
            for (int i = 0; i < dumanSayisi; i++) d.Ekle(yer + new Vector3(R(-2f, 2f), R(.5f, 2.5f), R(-2f, 2f)), R(3f, 5f), R(1.5f, 3f), s_Kara, dumanBuyu, 1.2f);
            s_Ben.Isik(yer + Vector3.up * 2f, new Color32(0xff, 0xaa, 0x55, 255), 40f, 40f, .25f);
        }
        /// <summary>Uçak bombası: uzaktan da seçilen ateş topu ve yükselen kara duman; boyu kameraya uzaklıkla büyür.</summary>
        public static void BuyukPatlama(Vector3 yer, float yaricap = 13f, float dumanBuyu = 2f)
        {
            Patlama(yer, yaricap, Az ? 1 : 3, dumanBuyu); if (!Hazir) return; var d = s_Ben._duman; float k = Mathf.Clamp(Vector3.Distance(Kamera, yer) / 90f, 1f, 3f); int n = Az ? 3 : 5;
            d.Ekle(yer + Vector3.up * 3f, 15f * k, .32f, Color.white, 3f, 0f, true);
            for (int i = 0; i < n; i++) d.Ekle(yer + new Vector3(R(-4f, 4f), R(1f, 6f), R(-4f, 4f)) * (k * .8f), R(6f, 9f) * k, R(.5f, 1.05f), (i & 1) == 1 ? new Color32(0xff, 0x7a, 0x28, 255) : new Color32(0xff, 0xa6, 0x42, 255), 1.1f, 4f, true);
            for (int i = 0; i < n + 1; i++) d.Ekle(yer + new Vector3(R(-3f, 3f) * k, (2f + i * 2.6f) * k, R(-3f, 3f) * k), R(8f, 11f) * k, R(3.2f, 5f), i < 2 ? new Color32(0x2a, 0x26, 0x22, 255) : new Color32(0x4b, 0x44, 0x3c, 255), .28f, 2.6f);
        }
        /// <summary>Tek duman ya da toz öbeği (araç egzozu, lastik tozu, füze atışı).</summary>
        public static void DumanAt(Vector3 yer, float boy, float omur, Color renk, float buyu = 0f, float yuksel = 0f, float saydam = 1f) { if (Hazir) s_Ben._duman.Ekle(yer, boy, omur, renk, buyu, yuksel, false, saydam); }
        /// <summary>Tek ışık parlaması.</summary>
        public static void Parlama(Vector3 yer, float boy, float omur, float buyu = 0f) { if (Hazir) s_Ben._duman.Ekle(yer, boy, omur, Color.white, buyu, 0f, true); }
        /// <summary>Yanan enkaz: her kare çağrılır.</summary>
        public static void Yan(ref YanginDurumu s, Vector3 yer, float buyukluk = 1f) { if (Hazir) s_Ben._yangin.Yan(ref s, Time.deltaTime, yer, buyukluk, Vector3.Distance(yer, Kamera)); }
        /// <summary>Düşen uçağın ateşli kuyruğu: her kare çağrılır.</summary>
        public static void Kuyruk(ref YanginDurumu s, Vector3 simdi, Vector3 once) { if (Hazir) s_Ben._yangin.Kuyruk(ref s, Time.deltaTime, simdi, once); }

        // ------------------------------------------------------------------ desen efektleri
        /// <summary>Öldürme efekti: desen öldürenin aletinindir (DesenVeri.Olduren). yer: ölenin ayağı.</summary>
        public static void Oldurme(Vector3 yer, string desen) { if (!Hazir || string.IsNullOrEmpty(desen)) return; if (s_Ben._desen.Oldurme(yer, desen, Kamera) && EfektHareketi.Kelebekli(desen) && Vector3.Distance(yer, Kamera) < 160f) s_Ben._kelebek.Oldurme(yer, Kamera); }
        /// <summary>İsabet efekti: kişi başına en sık 190 ms'de bir. govde: kişinin ayağı.</summary>
        public static void Isabet(int kisi, Vector3 govde, bool yerde, string desen)
        {
            if (!Hazir || string.IsNullOrEmpty(desen)) return; float t = Time.time; if (s_Ben._vurus.TryGetValue(kisi, out float o) && t - o < .19f && t >= o) return; s_Ben._vurus[kisi] = t;
            s_Ben._desen.Isabet(govde + Vector3.up * (yerde ? .35f : 1.2f), desen, Kamera);
        }
        /// <summary>Kelebek savrulması (Kelebek Dansı: 12 ya da 7, .05, .62, 1.9, .16).</summary>
        public static void KelebekSac(Vector3 yer, int n, float boy = .045f, float hiz = .55f, float sure = 1.5f, float yay = .08f) { if (Hazir && (yer - Kamera).sqrMagnitude < 1600f) s_Ben._kelebek.Sac(yer, n, boy, hiz, sure, yay); }
        /// <summary>Kelebek Kraliçesi M416 dolumda ve incelemede kelebek saçar. namlu: o anki namlu yeri ve yönü; dolum &gt; 0 ise sonuna doğru ikinci öbek.</summary>
        public static void KelebekSilah(Func<(Vector3 yer, Vector3 yon, bool var_)> namlu, float dolum)
        {
            if (!Hazir || namlu == null) return;
            void At(int n, float boy, float hiz, float sure, float yay) { var (p, y, v) = namlu(); if (!v) return; y.y = 0f; KelebekSac(p - y.normalized * .42f - Vector3.up * .06f, n, boy, hiz, sure, yay); }
            At(5, .032f, .5f, 1.2f, .06f); if (dolum > 0f) s_Ben._kelebek.Sonra(dolum * .68f, () => At(9, .042f, .75f, 1.5f, .08f));
        }
        /// <summary>Nesnenin çevresinde dönen kelebekler (kelebekli sandık, lobide elinde kelebekli silah olan karakter: 6, .52, 1.02, .034).</summary>
        public static void KelebekHalkasi(Transform kok, int n, float r, float y, float boy) { if (Hazir) s_Ben._kelebek.Halka(kok, n, r, y, boy); }
        public static void KelebekHalkasiBirak(Transform kok) { if (Hazir) s_Ben._kelebek.HalkaBirak(kok); }

        /// <summary>Maç bitince ve ışınlanınca: bütün efektler söner.</summary>
        public static void Temizle() { if (!Hazir) return; var b = s_Ben; b._ates.Temizle(); b._desen.Temizle(); b._duman.Temizle(); b._kelebek.Temizle(); b._yangin.Temizle(); b._kovan.Temizle(); b._vurus.Clear(); b._isik.enabled = false; b._isikT = 0f; }
        /// <summary>Çalışan parça sayıları (sınama ve ölçüm).</summary>
        public static string Durum() => !Hazir ? "yok" : "desen " + s_Ben._desen.Sayi + " · duman " + s_Ben._duman.Sayi + " · kelebek " + s_Ben._kelebek.Sayi + " · kovan " + s_Ben._kovan.Sayi;
    }
}
