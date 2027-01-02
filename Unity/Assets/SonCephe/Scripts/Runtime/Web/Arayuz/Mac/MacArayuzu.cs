using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Ses;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Maç sahnesinin arayüze verdikleri. oyuncu, durum ve islem zorunludur; çevrim dışı eğitimde istemci ve mac boş kalabilir.</summary>
    public sealed class MacArayuzBagi
    {
        public AgIstemci istemci; public Mac mac; public OyunDurumu durum; public IOyunIslem islem; public OyuncuHareket oyuncu; public HaritaDunyasi harita; public AracKontrol surus;
        /// <summary>Eğitim Alanı'nın sayacı.</summary>
        public Poligon poligon;
        /// <summary>Kişinin çizilen yeri ve yönü (UzakOyuncular.Yer); boşsa ağdan gelen son yer kullanılır.</summary>
        public KisiYeriBul kisiYeri;
        /// <summary>Lobiye dönülmek istendi (maçtan çık, sonuç sayfası, izlemeyi bırak).</summary>
        public Action lobi;
        /// <summary>Kazanan için zafer töreni oynatılacak (MacHud.TorenSn sn); boşsa doğrudan sonuç sayfası gelir.</summary>
        public Action zaferToreni;
    }

    /// <summary>
    /// Maç içi arayüzün tek yöneticisi: MacHud'u ArayuzCizici'ye kurar, karede bir kez kamerayı, girişi ve durumu MacHud'a taşır; düğmeleri isteğe çevirir. Göstergelerin ayrı Update'i yoktur.
    /// Kullanımı: MacArayuzu.Al().Basla(bag) … Bitir(). Bağlayan sahne SavasIslem.DugmeAl'ı kapalı tutar (düğmeler buradan geçer).
    /// </summary>
    [DefaultExecutionOrder(1100), DisallowMultipleComponent]
    public sealed class MacArayuzu : MonoBehaviour
    {
        static MacArayuzu s_Ben; public static MacArayuzu Aktif => s_Ben;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { s_Ben = null; }
        public static MacArayuzu Al() { if (s_Ben == null) { var g = new GameObject("MacArayuzu"); DontDestroyOnLoad(g); s_Ben = g.AddComponent<MacArayuzu>(); } return s_Ben; }

        public MacHud Hud { get; private set; } public MacArayuzBagi Bag { get; private set; } public bool Acik => Bag != null;
        /// <summary>Görüntüyü veren kamera (izlemede sahnenin izleme kamerası). Boşsa oyuncunun kamerası, o da yoksa KareYonetici.Kamera.</summary>
        public Camera Kamera;
        // görünürlüğü oyunun belirlediği düğmeler: DokunmatikGiris'te kapalı başlar
        static readonly string[] Oyunun = { "zmK", "bDur", "bUse", "bAct", "bChute", "pick", "aGor", "compass" };
        readonly bool[] _gor = new bool[8]; Func<string, bool> _izin; DokunmaMotoru _motor; KontrolMantigi _kontrol; float _kisAcik = -1; bool _bos; int _bakan, _sonBak;

        static bool s_Ayar;
        /// <summary>Cihazdaki ayarları okur, grafik ve ses düzeylerini uygular. Uygulama açılışında ve maç başında çağrılır; ikinci çağrı iş yapmaz.</summary>
        public static void AyarlariBagla()
        {
            if (s_Ayar) return; s_Ayar = true; MacAyarlari.Bagla(ArayuzCizici.Al()); if (MacAyarlari.Grafik == null) MacAyarlari.Grafik = new GrafikAyarBagi(); MacAyarlari.Degisti += AyarDegisti; SesleriYaz();
        }
        /// <summary>Kapı ve köpek sesi. Ayarda "Çevre" satırı yoktur: çevre sesleri kaldırıldı.</summary>
        const float OrtamDuzeyi = .8f;
        static void SesleriYaz()
        {
            // web/sesler.js duzey: grup düzeyi, efekt grubu ve ana ses çarpılır; kutusu kapalı olan 0'dır
            SesCalar.Genel(MacAyarlari.Ses("vol", "aVol"), MacAyarlari.Ses("efVol", "aEf"), false); SesCalar.Duzey(SesGrubu.Silah, MacAyarlari.Ses("sfxVol", "aSilah")); SesCalar.Duzey(SesGrubu.Adim, MacAyarlari.Ses("adimVol", "aAdim")); SesCalar.Duzey(SesGrubu.Arac, MacAyarlari.Ses("aracVol", "aArac"));
            SesCalar.Duzey(SesGrubu.Ortam, OrtamDuzeyi); SesCalar.Duzey(SesGrubu.Arayuz, MacAyarlari.Ses("uiVol", "aUi")); SesCalar.Duzey(SesGrubu.Muzik, MacAyarlari.Ses("muzikVol", "aMz"));
        }
        static void AyarDegisti(string ad)
        {
            switch (ad) { case "autoPick": case "autoHelmet": case "duvarE": case "kurAtes": case "pomAtes": case "nisIsr": SavasAyari.Oku(MacAyarlari.Sozluk()); break; case "sesDuzey": case "aKs": case "mikDuzey": if (s_Ben != null) s_Ben.KonusmaYaz(); break; default: if (ad.EndsWith("Vol", StringComparison.Ordinal) || ad == "vol" || ad[0] == 'a' && ad.Length > 1 && char.IsUpper(ad[1])) SesleriYaz(); break; }
        }
        void KonusmaYaz() { var s = Bag != null && Bag.istemci != null ? Bag.istemci.Ses : null; if (s == null) return; s.Duzey = MacAyarlari.Ses("sesDuzey", "aKs"); s.MikrofonDuzeyi = MacAyarlari.Sayi("mikDuzey"); }

        /// <summary>Maçın (ya da eğitimin) arayüzünü açar. Oyuncu ve savaş kurulduktan sonra, sahne görünmeden çağrılır.</summary>
        public void Basla(MacArayuzBagi b)
        {
            Bitir(); if (b == null || b.oyuncu == null || b.oyuncu.Kontrol == null || b.durum == null || b.islem == null) { Debug.LogError("[SonCephe] MacArayuzu.Basla: eksik bağ"); return; }
            AyarlariBagla(); SavasAyari.Oku(MacAyarlari.Sozluk()); Bag = b; _kontrol = b.oyuncu.Kontrol; _motor = _kontrol.dokunma; var g = b.oyuncu.Dokunmatik; var ayar = KontrolAyarlari.Ayar;
            var h = Hud = new MacHud(ArayuzCizici.Al().Yonetici, ayar.duzen) { Istemci = b.istemci, Ayar = ayar, AyarKaydet = KontrolAyarlari.Kaydet, Ek = b.islem as IMacEkIslem, Poligon = b.poligon, Surus = b.surus, YerSaglayici = b.kisiYeri, LobiyeDon = b.lobi, Ekrana = Ekrana, Gorur = SonCephe.Web.Savas.SavasDunyasi.Gorur, BakilanYer = BakilanYer, YerY = YerY, Tehlike = Tehlike };
            if (b.zaferToreni != null) h.ZaferToreni += b.zaferToreni; h.K.basili = _motor.Dokunulan; h.DuzenBasla = g.DuzenlemeAc; h.DuzenArac = v => g.AracDuzenleme = v; h.DuzenBitti = g.DuzenlemeKapat; if (b.harita != null) HaritaKoy(b.harita); KonusmaYaz(); KameraOku();
            h.Basla(b.durum, b.mac, b.islem); _izin = h.Gorunur; g.izin = _izin; for (int i = 0; i < Oyunun.Length; i++) { _gor[i] = h.Gorunur(Oyunun[i]); g.Goster(Oyunun[i], _gor[i]); }
            _kontrol.Dugme += h.Dugme; _kontrol.DugmeBirak += h.DugmeBirak; _motor.Titre += Titre;
        }
        /// <summary>Arayüzü kapatır; lobi ekranlarına dokunmaz.</summary>
        public void Bitir()
        {
            if (Bag == null) return; var o = Bag.oyuncu; if (_kontrol != null) { _kontrol.Dugme -= Hud.Dugme; _kontrol.DugmeBirak -= Hud.DugmeBirak; } if (_motor != null) _motor.Titre -= Titre;
            if (o != null && o.Dokunmatik != null) { if (Hud.Duzenleniyor) o.Dokunmatik.DuzenlemeKapat(false); if (o.Dokunmatik.izin == _izin) o.Dokunmatik.izin = null; } Hud.Bitir(); Hud = null; Bag = null; _kontrol = null; _motor = null; _izin = null; Kamera = null; _kisAcik = -1;
        }
        void OnDestroy() { Bitir(); if (s_Ben == this) s_Ben = null; }
        static void Titre() => ArayuzCizici.Al().Titret(12);

        /// <summary>Mini harita ve büyük harita: kuşbakışı doku, boyutlar, yer adları, bölge dairelerinin kara denetimi.</summary>
        public void HaritaKoy(HaritaDunyasi d)
        {
            var y = d.Bolgeler; var ob = ObusAdlari(d.Veri); var a = new HaritaBilgisi.Ad[y.Length + ob.Count]; for (int i = 0; i < y.Length; i++) a[i] = new HaritaBilgisi.Ad { ad = y[i].ad, x = -y[i].nokta.x, z = y[i].nokta.z };
            for (int i = 0; i < ob.Count; i++) { var q = ob[i]; a[y.Length + i] = new HaritaBilgisi.Ad { ad = "TOPÇU MEVZİSİ", x = (float)q[0], z = (float)q[1], uzak = true }; } // buyuk.js ETIKET
            Hud.HD.harita = new HaritaBilgisi { resim = d.MiniHarita, dunya = d.Bilgi.Dunya, yariZ = d.Bilgi.YariZ, zemin = HaritaBilgisi.Zemin(d.Bilgi.Anahtar), adlar = a, yapilar = d.Bilgi.Anahtar == "canakkale" ? HaritaYapilari.Oku(d.Veri) : Array.Empty<HaritaYapilari.Yapi>() }; EvlerOku(d.Bilgi.Anahtar, Hud.HD.harita); if (d.Bilgi.Buyuk && d.Carpisma.Arazi != null) Hud.Kara = d.Carpisma.Arazi.Karada;
        }

        /// <summary>Adı yazılacak topçu mevzileri: ortadaki kalenin 110 m yakınındakiler yazılmaz, kalenin adını kapatır (buyuk.js ETIKET).</summary>
        public static System.Collections.Generic.List<double[]> ObusAdlari(HaritaPaketi v)
        {
            var L = new System.Collections.Generic.List<double[]>(); var kale = SonCephe.Map.SCJson.Get(v.Bilgi, "KALE15"); var k = kale == null ? null : SonCephe.Map.SCJson.O(kale); float kx = 0, kz = 0; if (k != null) { kx = SonCephe.Map.SCJson.F(SonCephe.Map.SCJson.Get(k, "x")); kz = SonCephe.Map.SCJson.F(SonCephe.Map.SCJson.Get(k, "z")); }
            foreach (var o in v.L("OBUS")) { var q = HaritaPaketi.Dizi(o); if (k == null || Math.Sqrt((q[0] - kx) * (q[0] - kx) + (q[1] - kz) * (q[1] - kz)) > 110) L.Add(q); } return L;
        }
        static async void EvlerOku(string ad, HaritaBilgisi h)
        {
            if (ad != "ada") return; string adres = "Veri/harita_" + ad + "_ev"; try { var t = await Icerik.Al<TextAsset>(adres); if (t == null) return; var L = SonCephe.Map.SCJson.L(SonCephe.Map.SCJson.Get(SonCephe.Map.SCJson.O(SonCephe.Map.SCJson.Parse(t.text)), "kutu")); Icerik.Birak<TextAsset>(adres); var e = new float[L.Count]; for (int i = 0; i < e.Length; i++) e[i] = SonCephe.Map.SCJson.F(L[i]); h.evler = e; } catch (System.Exception x) { Debug.LogException(x); }
        }

        Camera Kam() { if (Kamera != null && Kamera.isActiveAndEnabled) return Kamera; var k = Bag.oyuncu.kamera; if (k != null && k.Kamera != null && k.Kamera.isActiveAndEnabled) return k.Kamera; return KareYonetici.Kamera; }
        Camera _k; Matrix4x4 _m;
        void KameraOku() { _k = Kam(); if (_k == null) return; var t = _k.transform; Hud.KameraYer = t.position; Hud.KameraYon = t.eulerAngles.y; Hud.KameraFov = _k.fieldOfView; _m = _k.projectionMatrix * _k.worldToCameraMatrix; }
        bool Ekrana(Vector3 v, out float x, out float y)
        {
            x = y = 0; if (_k == null) return false; float w = _m.m30 * v.x + _m.m31 * v.y + _m.m32 * v.z + _m.m33; if (w <= .05f) return false; float X = (_m.m00 * v.x + _m.m01 * v.y + _m.m02 * v.z + _m.m03) / w, Y = (_m.m10 * v.x + _m.m11 * v.y + _m.m12 * v.z + _m.m13) / w;
            x = (X * .5f + .5f) * Hud.Y.En; y = (.5f - Y * .5f) * Hud.Y.Boy; return true;
        }

        /// <summary>İşaret düğmesi: nişanın değdiği yer. Araçta kamera aracın arkasındadır, ışın aracın önünden başlar.</summary>
        Vector3? BakilanYer()
        {
            var k = Bag.oyuncu.kamera; Vector3 o, d; if (!Hud.Aracta && k != null && k.NisanYeri != Vector3.zero) { o = k.NisanYeri; d = k.NisanYonu; } else { if (_k == null) return null; o = _k.transform.position; d = _k.transform.forward; if (Hud.Aracta) o += d * (Vector3.Distance(o, Bag.oyuncu.transform.position) + 3f); }
            return SavasDunyasi.Aktif.Isin(o, d, 500f, out var v) ? v.nokta : (Vector3?)null;
        }
        bool Tehlike(out Vector3 yer, out float kalan) { var s = SavasYonetici.Aktif; if (s == null || s.bomba == null) { yer = default; kalan = 0; return false; } return s.bomba.YakinTehlike(Bag.oyuncu.transform.position + Vector3.up, out yer, out kalan); }
        static float YerY(Vector3 v) { float y = SavasDunyasi.Aktif.Zemin(v.x, v.z, 300f); return y > -40f && y < 299f ? Mathf.Max(0f, y) : 0f; }

        void GirisOku()
        {
            var K = Hud.K; var k = _kontrol; var m = _motor; var c = m.cubuk; K.nisan = k.Nisan; K.kos = c.kos; K.fpp = !k.UcuncuSahis; K.goz = k.goz.tut || k.kamera.tut; K.ates = m.Basili("fire"); K.durus = k.oyuncu.p.durus; K.egil = k.oyuncu.egil;
            K.tutuk = m.CubukTutuk; K.depar = c.depar; K.kilit = c.kilit; K.topuzX = (float)m.TopuzX; K.topuzY = (float)m.TopuzY; K.merkezX = K.tutuk ? (float)(m.cx - m.jx) : 0; K.merkezY = K.tutuk ? (float)(m.cy - m.jy) : 0; K.yaricapOran = K.tutuk && m.jw > 0 ? (float)(m.R / m.jw) : (float)CubukMotoru.Yaricap;
            var g = Bag.oyuncu.Dokunmatik; for (int i = 0; i < Oyunun.Length; i++) { bool v = Hud.Gorunur(Oyunun[i]); if (v != _gor[i]) { _gor[i] = v; g.Goster(Oyunun[i], v); } }
        }

        /// <summary>Büyük harita: iki parmakla yakınlaştırma, bilgisayarda teker. Boş yere dokunuş küçük seçimleri kapatır.</summary>
        void DokunusOku()
        {
            var Y = Hud.Y; var h = Y.Bul<BuyukHaritaEkrani>(); bool bas = false;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var L = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches; int n = L.Count; for (int i = 0; i < n; i++) if (L[i].phase == UnityEngine.InputSystem.TouchPhase.Began) bas = true;
            if (h != null && n >= 2) Kistir(h, L[0].screenPosition, L[1].screenPosition); else _kisAcik = -1;
            var fare = UnityEngine.InputSystem.Mouse.current; if (fare != null) { if (fare.leftButton.wasPressedThisFrame) bas = true; float t = fare.scroll.ReadValue().y; if (h != null && t != 0) h.Teker(Mathf.Sign(t)); }
#elif ENABLE_LEGACY_INPUT_MANAGER
            int n = Input.touchCount; for (int i = 0; i < n; i++) if (Input.GetTouch(i).phase == TouchPhase.Began) bas = true;
            if (h != null && n >= 2) Kistir(h, Input.GetTouch(0).position, Input.GetTouch(1).position); else _kisAcik = -1;
            if (Input.GetMouseButtonDown(0)) bas = true; float t = Input.mouseScrollDelta.y; if (h != null && t != 0) h.Teker(Mathf.Sign(t));
#endif
            // dokunuşu önce DokunmatikGiris çözer: bakışa dönen yeni parmak boş yere basmıştır; dokunuştan önce de bakan parmak sayılmaz
            int bak = _motor.BakanParmak; if (bas && !_bos) _bakan = _sonBak; if (_bos && bak > _bakan) Hud.BosDokunus(); _bos = bas; _sonBak = bak;
        }
        void Kistir(BuyukHaritaEkrani h, Vector2 a, Vector2 b)
        {
            float o = Screen.width / Hud.Y.En; var A = h.HaritaAlani; Vector2 P(Vector2 p) => new Vector2(p.x / o, (Screen.height - p.y) / o); a = P(a); b = P(b); if (_kisAcik < 0 && !(A.Contains(a) && A.Contains(b))) return;
            float u = Mathf.Max(8f, Vector2.Distance(a, b)); var or = (a + b) / 2; bool ilk = _kisAcik < 0; if (ilk) _kisAcik = u; h.IkiParmak(or.x, or.y, u / _kisAcik, ilk);
        }

        void LateUpdate()
        {
            if (Bag == null) return; if (Bag.oyuncu == null) { Bitir(); return; }
            GirisOku(); KameraOku(); DokunusOku(); if (Bag != null) Hud.Guncelle(Time.unscaledDeltaTime);
        }
    }
}
