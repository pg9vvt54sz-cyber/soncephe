using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Esya;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using SonCephe.Web.Surus;
using UnityEngine;
using Nokta = SonCephe.Web.Hareket.Nokta;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Oynanan sahne: harita, yerel oyuncu, çatışma, araçlar, uçak, uzaktaki oyuncular ve ağa giden durum burada kurulur, birbirine bağlanır ve bırakılır (web/game.js startMatch).
    /// Maç da sunucusuz Eğitim de bunu kullanır: mac null ise Eğitim'dir ve hiçbir şey ağdan beklenmez. Kare içi akış MacSahnesi.Akis.cs'dedir.
    /// </summary>
    [DefaultExecutionOrder(20), DisallowMultipleComponent]
    public sealed partial class MacSahnesi : MonoBehaviour
    {
        public const string EgitimHaritasi = "egitim", Vazgecildi = "";
        public static MacSahnesi Aktif { get; private set; }
        /// <summary>Sahnedeki oyun kamerası; boşsa kurulur.</summary>
        public Camera kamera;

        public Mac mac { get; private set; } public AgIstemci istemci { get; private set; } public OyunDurumu durum { get; private set; } public HaritaDunyasi harita { get; private set; } public YerelOyuncu oyuncu { get; private set; } public SavasYonetici savas { get; private set; } public AracYonetici arac { get; private set; } public UcakAtlayis ucak { get; private set; } public UzakOyuncular uzak { get; private set; }
        public MacIslem islem { get; private set; } public HaritaBaglari baglar { get; private set; } public EgitimSahnesi egitim { get; private set; }
        /// <summary>Kurulum bitti, oynanıyor.</summary>
        public bool Hazir { get; private set; }
        public bool Egitimde => mac == null; /// <summary>Başkasının maçı seyrediliyor.</summary>
        public bool Seyirci { get; private set; }
        /// <summary>Lobiye dönülsün (gerekçe yazısı ya da null).</summary>
        public event Action<string> Bitti;
        HaritaCarpismaKoprusu _kopru; IzleyiciUcagi _izUcak; BeklemeAlani _izAlan; AskerSesleri _asker; KaleKalkani _kalkan; bool _kapandi = true, _haritaIsi; int _is; readonly Nokta _n = new Nokta();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Baslat() => Aktif = null;
        void Awake() { Aktif = this; }

        /// <summary>
        /// Sahneyi kurar. egitim: sunucusuz Eğitim (a null olabilir). Dönen: null oldu, <see cref="Vazgecildi"/> bırakıldı, ötekiler oyuncuya gösterilecek hata yazısı. ilerle(yazı, aşamanın çubuktaki başı ve sonu, aşamanın biten payı 0–1) yükleme ekranı içindir; paylar web ile aynı sıradadır: veri ve harita 60'a, karakter ve silahlar 76'ya, kurulum 82'ye, ısınma 95'e, perde 99,6'ya kadar.
        /// Kurulum yarıda kalırsa kurulanlar Kapat ile kaldırılır; yeniden denenebilir.
        /// </summary>
        public async Task<string> Kur(AgIstemci a, bool egitimMi, KisiSecimi secim, Action<string, float, float, float> ilerle)
        {
            Kapat(); _kapandi = false; int is_ = ++_is; bool Iptal() => _kapandi || is_ != _is || this == null; void Yaz(string s, float bas, float son, float k = 0f) { if (!Iptal() && ilerle != null) ilerle(s, bas, son, k); }
            KareYonetici.Yukleniyor = true; string adi = "Harita"; try
            {
                istemci = a; mac = a != null && !egitimMi ? a.Mac : null; var b = mac != null ? mac.Baslangic : null; if (b == null && !egitimMi) return "Maç bilgisi gelmedi. Lobiye dönüp tekrar dene."; string ad = b != null ? b.Harita : EgitimHaritasi; Seyirci = b != null && !string.IsNullOrEmpty(b.Izlenen); KameraKur();
                await HaritaKatalog.Yukle(); if (Iptal()) return Vazgecildi; var bilgi = HaritaKatalog.Al(ad); if (bilgi == null) return "Bu harita oyunun bu sürümünde yok: " + ad; adi = bilgi.Ad; string yaz = adi + " yükleniyor…"; Yaz(yaz, 4, 10); RenkYonetici.Savas(bilgi.Buyuk, bilgi.Gunduz ? 1f : 0f);
                var ses = SesCalar.Hazirla(); var veri = new Task[] { KarakterKatalog.Yukle(), SilahVeri.Yukle(), EsyaVeri.Yukle(), DesenVeri.Yukle(), TutusVeri.Yukle(), AracYonetici.Hazirla(), UcakAtlayis.Hazirla() }; var hepsi = Task.WhenAll(veri); while (!hepsi.IsCompleted) { Yaz(yaz, 4, 10, Biten(veri)); await Task.Yield(); } await hepsi; if (Iptal()) return Vazgecildi; if (KarakterKatalog.Hazir == null || !SilahVeri.Hazir || !EsyaVeri.Hazir) return "Oyun verisi açılamadı. Uygulamayı kapatıp yeniden aç."; Yaz(yaz, 10, 60);

                Vector3? merkez = null; if (b != null) merkez = b.Donus != null ? b.Donus.Konum : b.Arena || b.YerdeDogma ? b.Yerim : (Vector3?)null; _haritaIsi = true; harita = await HaritaDunyasi.Yukle(ad, new Ilerleme(o => Yaz(yaz, 10, 60, o)), merkez); if (Iptal()) return Vazgecildi; if (harita == null) return adi + " yüklenemedi. İnternetini ve boş yerini denetleyip tekrar dene."; harita.Isik.KameraAyarla(kamera);
                _kopru = new HaritaCarpismaKoprusu(harita.Carpisma, harita.Veri); Basamaklar.Aktif = _kopru.Cevre; if (BeklemeVeri.Hazir) _kopru.bekleme = new BeklemeDunyasi(_kopru); SavasDunyasi.Aktif = new HaritaSavasKoprusu(harita, _kopru);

                Yaz("Karakterin hazırlanıyor…", 60, 66); BaslangicYeri(b, out var yer, out float yon); var g = MacGiyimi.Ben(mac, secim, KarakterKatalog.Hazir, MacAyarlari.Acik("hideHelmet")); oyuncu = await YerelOyuncu.Olustur(harita, _kopru, kamera, g, yer, yon, transform, Iptal); if (Iptal()) return Vazgecildi; if (oyuncu == null) return "Karakterin yüklenemedi. Tekrar dene.";
                durum = new OyunDurumu { harita = ad, mod = b != null ? b.Mod : "egitim", cevrimici = mac != null, izliyor = Seyirci }; OyunDurumu.Aktif = durum; oyuncu.hareket.kilitli = true;

                Yaz("Silahlar hazırlanıyor…", 66, 76); SavasAyari.Oku(MacAyarlari.Sozluk()); IsabetHesabi.Pay = IsabetHesabi.HesapPayi(a != null && a.Hesap.Bilgi != null ? a.Hesap.Bilgi.OzelKarakter : ""); savas = SavasYonetici.Olustur(oyuncu.hareket, mac, durum, ad); savas.DugmeAl = false; savas.desenKodu = secim != null ? secim.Desen ?? "" : ""; await savas.Hazirla(MacDesenleri(b, savas.desenKodu)); if (Iptal()) return Vazgecildi; if (!savas.Hazir) return "Silahlar yüklenemedi. Tekrar dene."; Yaz("Silahlar hazırlanıyor…", 66, 76, .7f); await oyuncu.SavasBagla(savas); if (Iptal()) return Vazgecildi; Yaz("Silahlar hazırlanıyor…", 76, 82);
                Baglantilar(b); savas.Basla(b != null && !b.Arena ? GanimetKurucu.Al(harita.Veri, harita.Carpisma, b.Tohum) : null, a != null && a.Profil.Silah.Length > 0 ? a.Profil.Silah : "M416", a != null && a.Profil.Silah2.Length > 0 ? a.Profil.Silah2 : null); IlkDurum(b);
                if (mac == null) egitim = new EgitimSahnesi(this); else uzak = new UzakOyuncular(savas, arac, ucak, mac, KarakterKatalog.Hazir, transform);

                const string gor = "Görüntü hazırlanıyor…"; Yaz(gor, 82, 88); if (harita.Akis != null) { harita.Akis.OncedenHazirla(oyuncu.Yer.z < HaritaCarpismaKoprusu.BekZ ? oyuncu.Yer : harita.Inis.Length > 0 ? harita.Inis[0].nokta : Vector3.zero); int enCok = 0; await Bekle(() => { if (harita == null || harita.Akis.Hazir) return true; int b = harita.Akis.Bekleyen; enCok = Mathf.Max(enCok, b); if (enCok > 0) Yaz(gor, 82, 88, 1f - b / (float)enCok); return false; }, 25f, Iptal); if (Iptal()) return Vazgecildi; harita.Akis.KamerayiIzle(); }
                float vs = Time.realtimeSinceStartup + VaryantSn; await GolgelendiriciIsitma.Varyantlar(o => Yaz(gor, 88, 92, o), () => !Iptal() && Time.realtimeSinceStartup < vs); if (Iptal()) return Vazgecildi; await Enfazla(ses, 5f, Iptal); if (Iptal()) return Vazgecildi; await CevreyiIsit(o => Yaz(gor, 92, 95, o), Iptal); if (Iptal()) return Vazgecildi; Yaz("Hazır", 95, 99.6f);
                HudKur(); if (mac != null) mac.SahneHazir(); if (Iptal()) return Vazgecildi; Hazir = true; if (egitim != null) egitim.Basla(); if (uzak != null) await Bekle(() => { if (uzak == null || uzak.Sayi > 0 && uzak.Bekleyen == 0) return true; if (uzak.Sayi > 0) Yaz("Hazır", 95, 99.6f, 1f - uzak.Bekleyen / (float)uzak.Sayi); return false; }, 2.5f, Iptal); if (Iptal()) return Vazgecildi;
                oyuncu.hareket.kilitli = ucak != null && ucak.Faz == UcusFazi.Ucak; Yaz("Hazır", 95, 99.6f, 1f); IlkMesaj(b); return null;
            }
            catch (Exception e) { Debug.LogException(e, this); return Iptal() ? Vazgecildi : adi + " açılırken bir sorun oldu. Tekrar dene. (" + e.GetType().Name + ")"; }
            finally { if (is_ == _is) KareYonetici.Yukleniyor = false; }
        }

        /// <summary>Gölgelendirici listesine yükleme ekranında verilen en uzun süre (sn). Yalnız ilk maçta gerekir; sonrakilerde liste zaten hazırdır.</summary>
        const float VaryantSn = 20f; static bool s_Isindi;
        /// <summary>
        /// Uygulamanın ilk maçında, yükleme ekranının arkasında: oyun kamerası çevresine bir kez döner ve önüne bir araç konur. Ekran kartının ilk görünüşte yaptığı iş (çizim durumu, doku ve ağ aktarımı) oyuna değil yüklemeye düşer.
        /// Kamera başkasındaysa (izleme, uçak) yapılmaz.
        /// </summary>
        async Task CevreyiIsit(Action<float> ilerle, Func<bool> iptal)
        {
            var k = oyuncu != null ? oyuncu.kamera : null; if (s_Isindi || k == null || k.disKamera || kamera == null) return; s_Isindi = true; AracGorunum a = null;
            try
            {
                string id = null; if (arac != null) for (int i = 0; i < arac.araclar.Count && id == null; i++) if (arac.araclar[i] != null) id = arac.araclar[i].istenen; if (id != null) { var t = AracGorunum.Olustur(id, transform); await Enfazla(t, 8f, iptal); if (t.Status == TaskStatus.RanToCompletion) a = t.Result; else Birakilan(t); } if (iptal() || k == null) return;
                k.disKamera = true; var g = kamera.transform; var yer = oyuncu.Yer + Vector3.up * 1.6f; const int N = 12;
                for (int i = 0; i < N * 2; i++) { var d = Quaternion.Euler(i < N ? 4f : 14f, i * (360f / N), 0f); g.SetPositionAndRotation(yer, d); if (a != null) a.transform.SetPositionAndRotation(yer + d * new Vector3(0f, -1f, 9f), Quaternion.Euler(0f, i * 50f, 0f)); ilerle((i + 1f) / (N * 2)); await Task.Yield(); if (iptal() || k == null || oyuncu == null) return; }
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] çevre ısıtılamadı: " + e.Message); }
            finally { if (k != null) { k.disKamera = false; k.Sifirla(); } if (a != null) Destroy(a.gameObject); }
        }
        static async void Birakilan(Task<AracGorunum> t) { try { var a = await t; if (a != null) Destroy(a.gameObject); } catch (Exception e) { Debug.LogWarning("[SonCephe] araç modeli: " + e.Message); } }

        sealed class Ilerleme : IProgress<float> { readonly Action<float> f; public Ilerleme(Action<float> f) { this.f = f; } public void Report(float v) => f(v); }
        static async Task Bekle(Func<bool> oldu, float sn, Func<bool> iptal) { float t = Time.realtimeSinceStartup + sn; while (!iptal() && !oldu() && Time.realtimeSinceStartup < t) await Task.Yield(); }
        static float Biten(Task[] L) { int n = 0; foreach (var t in L) if (t.IsCompleted) n++; return n / (float)L.Length; }
        static Task Enfazla(Task t, float sn, Func<bool> iptal) => Bekle(() => t.IsCompleted, sn, iptal);

        void KameraKur()
        {
            if (kamera == null) { var o = new GameObject("OyunKamerasi"); o.transform.SetParent(transform, false); o.tag = "MainCamera"; kamera = o.AddComponent<Camera>(); } if (kamera.GetComponent<AudioListener>() == null) kamera.gameObject.AddComponent<AudioListener>(); kamera.nearClipPlane = .05f; kamera.enabled = true; RenkYonetici.KameraHazirla(kamera); KareYonetici.Kamera = kamera;
        }

        /// <summary>Oyuncunun ilk yeri. Sunucu yükseklik yollamaz (y = 0): zeminden bulunur, yoksa oyuncu yamacın altında sayılır.</summary>
        void BaslangicYeri(MacBaslangic b, out Vector3 yer, out float yon)
        {
            var ilk = harita.Inis.Length > 0 ? harita.Inis[0] : new HaritaDunyasi.Yer { yon = 180f }; yer = ilk.nokta; yon = ilk.yon; if (b == null || Seyirci) { yer.y = harita.Yukseklik(yer.x, yer.z); return; }
            if (b.Donus != null) { yer = b.Donus.Konum; yon = b.Donus.Yon; if (b.Donus.Yer >= MacYeri.Yer) yer = Yerde(yer); return; } if (b.Arena || b.YerdeDogma || b.Faz == "savas") { yer = Yerde(b.Yerim); yon = Quaternion.LookRotation(-new Vector3(yer.x, 0f, yer.z == 0f && yer.x == 0f ? 1f : yer.z)).eulerAngles.y; }
        }
        /// <summary>Bildirilen yükseklik zeminin altındaysa (ya da hiç yoksa) yüzeye çıkarır; katın içindeki yükseklik korunur.</summary>
        internal Vector3 Yerde(Vector3 p) { if (p.z > HaritaCarpismaKoprusu.BekZ) return p; float z = p.y != 0f ? harita.Zemin(p + Vector3.up * .5f) : harita.Yukseklik(p.x, p.z); if (p.y < z || p.y == 0f) p.y = z; return p; }

        static IEnumerable<string> MacDesenleri(MacBaslangic b, string benim)
        {
            var s = new HashSet<string>(); void Ek(string kod) { if (string.IsNullOrEmpty(kod)) return; foreach (var d in DesenVeri.Desenler.Values) if (d.efektVar && s.Count < 24 && DesenVeri.Silah(kod, d.esya) == d.id) s.Add(d.id); } Ek(benim); if (b != null) for (int i = 0; i < b.Kisiler.Count; i++) if (b.Kisiler[i].Takim == b.Takim) Ek(b.Kisiler[i].Desen); return s;
        }

        // ------------------------------------------------------------ kolların birbirine bağlanması
        void Baglantilar(MacBaslangic b)
        {
            var h = oyuncu.hareket; arac = AracYonetici.Kur(mac, h, durum, _kopru, _kopru); SavasAraclari.Aktif = new AracSavasKoprusu(arac); savas.Koltuk = Koltuk; savas.Zirhta = Zirhta; var o = savas.oyuncuSavas;
            arac.oyuncuHasar = (n, tur) => o.HasarAl(n, tur); arac.ezilen = Ezilen; arac.silahGorunsun = (no, v) => { if (no < 0) { o.silahGizli = !v; return; } var u = savas.Kisi(no); if (u != null) u.tasiyici.Gizle(!v); }; arac.iyiles = Iyiles; arac.surucu.silahElde = () => o.El == ElIsi.Silah; arac.surucu.doldurmada = () => o.atis.Dolduruyor;
            if (arac.agir != null) { arac.agir.yalnizFpp = b != null && b.Fpp; arac.agir.sirtta = () => o.Sirtta; arac.agir.sirtla = s => o.Kina(s); var K = harita.Veri.L("OBUS_KASA"); if (K.Count > 0) arac.agir.kasaYeri = i => i < K.Count ? HaritaPaketi.Dizi(K[i]) : null;
                var B = harita.Veri.L("BOMBA15"); arac.roket.sandikYeri = i => i < B.Count ? HaritaPaketi.Dizi(B[i]) : null; arac.roket.SandikKur(); arac.roket.bombaSayisi = () => o.canta.Esya.Al("nade"); arac.roket.bombaGeldi = n => { var e = o.canta.Esya; e.Koy("nade", e.Al("nade") + n); savas.CantaDegisti(); }; _kopru.gemiler = arac.gemi.L; arac.nisan.parmak = () => h.Dokunmatik != null ? h.Dokunmatik.motor.IkiParmak() : -1; }
            if (mac != null && !Seyirci) { ucak = UcakAtlayis.Kur(mac, h, durum); ucak.FazDegisti += FazDegisti; ucak.UcagaBindi += UcagaBindi; if (ucak.Faz == UcusFazi.Bekleme) DenemeEkle(); } if (Seyirci) IzleyiciKur(b);
            SurusBaglari.Kur(arac, ucak, harita, savas);
            baglar = new HaritaBaglari(harita, _kopru, savas, oyuncu, arac, mac, durum) { AracYakin = () => arac.binilir != null, Saat = IsikSaati }; islem = new MacIslem(savas, arac, ucak, baglar, oyuncu, mac) { EgitimdenCik = () => Bit(null) };
            savas.OyuncuOldu += Oldum; if (mac != null) { if (b.Harita == "canakkale") _asker = new AskerSesleri(this); _kalkan = KaleKalkani.Kur(harita, mac, durum); if (_kalkan != null) _kopru.kalkan = _kalkan.hesap; var t = o.toplama; var sor = t.Sor; t.Sor = (l, elle) => { if (_deneme.Contains(l.id)) o.Verildi(l, l.adet, elle); else sor(l, elle); }; MacOlaylari(true); }
        }
        bool Koltuk(int no, int koltuk, out Vector3 yer, out float yon) { yer = default; yon = 0f; var v = arac != null ? arac.Bul(no) : null; if (v == null) return false; AracUzay.Konum(v.d, koltuk, 0, _n); yer = new Vector3(-(float)_n.x, (float)_n.y, (float)_n.z); yon = v.Donus.eulerAngles.y; return true; }
        // taramalı siper tankında şoför ile kapaktaki dışındakiler zırhın içindedir (tarama83.js)
        bool Zirhta(int no, int koltuk) { var v = arac != null ? arac.Bul(no) : null; return v != null && v.d.bil != null && v.d.bil.siper && v.d.bil.makineli && koltuk >= 2; }
        void Iyiles() { var o = savas.oyuncuSavas; var e = o.canta.Esya; string k = o.can < 75f && e.Al("bandaj") > 0 ? "bandaj" : e.Al("med") > 0 && o.can < 100f ? "med" : e.Al("bandaj") > 0 ? "bandaj" : "enerji"; o.Kullan(k); }
        // çevrim dışında aracın önündeki kişiler: Eğitim'de yalnız ölmeyen hedef askerler var, onlara değmez
        void Ezilen(Vector3 yer, Vector3 ileri, float yarimEn, float yarimBoy, float hasar) { }

        /// <summary>Kurulanların hepsini kaldırır; harita da boşaltılır. Yarım kurulumda da güvenlidir.</summary>
        public void Kapat()
        {
            _is++; _kapandi = true; Hazir = false; HudBirak(); _durdu = false; if (kamera != null) kamera.enabled = true; if (mac != null) MacOlaylari(false); if (_asker != null) { _asker.Kapat(); _asker = null; } if (_kalkan != null) { _kalkan.Kapat(); _kalkan = null; } if (egitim != null) { egitim.Kapat(); egitim = null; } if (uzak != null) { uzak.Kapat(); uzak = null; } if (islem != null) { islem.Kapat(); islem = null; } if (baglar != null) { baglar.Kapat(); baglar = null; } IzleyiciBirak();
            if (ucak != null) { ucak.FazDegisti -= FazDegisti; ucak.UcagaBindi -= UcagaBindi; ucak.Bitir(); Destroy(ucak.gameObject); ucak = null; } if (savas != null) { savas.OyuncuOldu -= Oldum; savas.Kapat(); savas = null; } if (arac != null) { Destroy(arac.gameObject); arac = null; } if (oyuncu != null) { oyuncu.Kapat(); oyuncu = null; }
            SavasDunyasi.Aktif = null; SavasAraclari.Aktif = null; if (ReferenceEquals(OyunDurumu.Aktif, durum)) OyunDurumu.Aktif = null; durum = null; _kopru = null; Basamaklar.Aktif = null; _deneme.Clear(); if (_haritaIsi) { _haritaIsi = false; HaritaDunyasi.Bosalt(); } /* yarıda kalan yükleme de durur; yoksa harita lobide belirirdi */ harita = null; mac = null; istemci = null; Seyirci = false; AkisSifirla();
        }
        void OnDestroy() { if (!_kapandi) Kapat(); if (Aktif == this) Aktif = null; if (KareYonetici.Kamera == kamera) KareYonetici.Kamera = null; }
        internal void Bit(string neden) { var e = Bitti; if (e != null) e(neden); }
    }
}
