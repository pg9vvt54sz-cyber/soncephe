using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Karakter;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Surus
{
    public enum UcusFazi { Bekleme, Ucak, Savas }

    /// <summary>
    /// Maçın girişi (giris.js, ucakui.js, rota.js, takip.js, can55.js uc55): bekleme alanı → nakliye uçağı → atlama → düşüş → paraşüt → iniş. Süreler sunucunun saatine bağlıdır.
    /// Düşüşün ve süzülmenin hesabı Hareket'tedir (HavaHareketi); burada uçak, kamera, atlama, takip, harita kenarı, paraşüt görünümü ve gösterge yürür.
    /// OyunDurumu.atlayis'i bu sınıf yazar; IOyunIslem.Atla ve ParasutAc buraya bağlanır.
    /// </summary>
    [DefaultExecutionOrder(-45), DisallowMultipleComponent]
    public sealed class UcakAtlayis : MonoBehaviour, IUcusKurali
    {
        public static UcakAtlayis Aktif { get; private set; }
        public Mac mac { get; private set; } public OyuncuHareket oyuncu { get; private set; } public OyunDurumu durum { get; private set; } public UcusFazi Faz { get; private set; } = UcusFazi.Savas; public UcusHesap ucus { get; private set; } public BeklemeAlani alan { get; private set; }
        /// <summary>Haritanın kenarı (AracYonetici.dunya verilir); null: çekme yok.</summary>
        public SurusDunyasi sinir; /// <summary>Takılı paraşüt deseni; boşsa karakterin "parasut" yuvası.</summary>
        public Func<string> parasutDeseni; /// <summary>Uzak kişinin paraşüt deseni (kişi numarası).</summary>
        public Func<int, string> uzakDesen; /// <summary>Uçağın boyası 0–5; verilmezse maçtan.</summary>
        public Func<int> boya; /// <summary>Sunucusuz oyunda uçaktaki bot sayısı.</summary>
        public Func<int> kalanBot;
        /// <summary>Ekran kararmışken: çanta ve silahlar maçın başlangıcına döner, bekleme alanının eşyası kalkar (giris.js birak).</summary>
        public event Action UcagaBindi; public event Action Atladi, ParasutAcildi; /// <summary>Yere indi: yatay hız.</summary>
        public event Action<double> Indi; public event Action<UcusFazi> FazDegisti;
        bool _iste, _atildi, _ucakta, _kisisel, _bagli, _sonTakipte; double _t0, _uyariT; float _takT, _gizT; int _sonSn = -1, _boya, _sonLider = -1, _yuklenen; NakliyeUcagi _ucak; Transform _uk; float _boy = 36f; SesDongu _ses; readonly Nokta _P = new Nokta(), _A = new Nokta(), _B = new Nokta(), _q = new Nokta();
        ParasutGorunum _kanat; string _kanatDesen; bool _kanatKuruluyor; readonly List<Renderer> _r = new List<Renderer>(); CanvasGroup _perde; Func<float, HareketDurumu, HareketDurumu> _tut; readonly List<int> _izleyen = new List<int>();
        sealed class Uzak { public int no; public Transform kok; public ParasutGorunum k; public bool acik, kuruluyor; } readonly List<Uzak> _uzak = new List<Uzak>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Baslat() => Aktif = null;
        public static Task Hazirla() => BeklemeVeri.Yukle();

        /// <summary>Maça bağlar; önce Hazirla beklenir. Maç bilgisi gelmişse hemen başlar. m null: sunucusuz, BaslaYerel çağrılır.</summary>
        public static UcakAtlayis Kur(Mac m, OyuncuHareket o, OyunDurumu D)
        {
            if (Aktif != null) Destroy(Aktif.gameObject); var u = new GameObject("UcakAtlayis").AddComponent<UcakAtlayis>(); Aktif = u; u.mac = m; u.oyuncu = o; u.durum = D; u._tut = u.UcaktaTut; if (AracYonetici.Aktif != null) u.sinir = AracYonetici.Aktif.dunya; u.Bagla(); if (m != null && m.Baslangic != null) u.Basladi(m.Baslangic); return u;
        }
        void Bagla()
        {
            _bagli = true; oyuncu.Mantik.ucusKurali = this; oyuncu.Mantik.KanatAcildi += KanatAcildi; oyuncu.Mantik.Indi += YereIndi; if (mac == null) return; mac.Basladi += Basladi; mac.KisiselUcagaBindim += Kisisel; mac.Kapandi += Kapandi; mac.Takip.Degisti += TakipDegisti;
        }
        void OnDestroy()
        {
            if (ReferenceEquals(Aktif, this)) Aktif = null; if (!_bagli) return; if (oyuncu != null && oyuncu.Mantik != null) { if (ReferenceEquals(oyuncu.Mantik.ucusKurali, this)) oyuncu.Mantik.ucusKurali = null; oyuncu.Mantik.KanatAcildi -= KanatAcildi; oyuncu.Mantik.Indi -= YereIndi; }
            if (mac != null) { mac.Basladi -= Basladi; mac.KisiselUcagaBindim -= Kisisel; mac.Kapandi -= Kapandi; mac.Takip.Degisti -= TakipDegisti; }
            UcaktanCik(); UcakSil(); if (alan != null) alan.Sil(); if (_kanat != null) Destroy(_kanat); foreach (var k in _uzak) if (k.k != null) Destroy(k.k); if (durum != null) durum.atlayis = new AtlayisGostergesi { takipEdilen = -1, acilSn = -1 };
        }
        void Kapandi(MacKapanisi k) => Bitir();
        /// <summary>Maç bitti ya da lobiye dönüldü (giris.js kapat).</summary>
        public void Bitir() { UcaktanCik(); UcakSil(); if (alan != null) { alan.Sil(); alan = null; } FazYaz(UcusFazi.Savas); Karart(0f); }

        // ---- başlangıç
        void Basladi(MacBaslangic b)
        {
            _kisisel = false; if (b.Arena || b.YerdeDogma || b.Giris.Yol.Length < 4) { if (Faz != UcusFazi.Savas) Bitir(); if (b.Donus != null && b.Donus.Ucak != null) Kisisel(b.Donus.KalanCan, b.Donus.Ucak); return; }
            ucus = new UcusHesap(b.Giris.Yol, BeklemeVeri.UcakHizi(b.Harita)); _boya = BoyaNo(b); if (b.Donus != null && b.Donus.Ucak != null) { Kisisel(b.Donus.KalanCan, b.Donus.Ucak); return; }
            if (b.Donus != null && b.Donus.Yer >= MacYeri.Hava) { if (Faz != UcusFazi.Savas) Bitir(); return; } if (Faz != UcusFazi.Savas) return; // aynı maça yeniden bağlandı: saat zaten sunucunun
            Bekle(b.Donus != null ? (Vector3?)null : b.Yerim);
        }
        int BoyaNo(MacBaslangic b) { if (boya != null) return Mathf.Clamp(boya(), 0, UcusHesap.Askeri); return b != null ? UcusHesap.Desen(b.Harita, b.Giris.Ham.Var ? b.Giris.Ham["ds"].Tam(-1) : -1, b.MacNo) : UnityEngine.Random.Range(0, UcusHesap.DesenSayisi); }
        /// <summary>Haritanın herkese taktığı paraşüt (parasut.js askeri): Çanakkale'de kuşanılan yerine askerî kanat. Yoksa null.</summary>
        string HaritaParasutu => mac != null && mac.Baslangic != null && mac.Baslangic.Harita == "canakkale" ? "askeri" : null;
        /// <summary>Sunucusuz oyun: haritanın yarı ölçüleri (m) ve uçak hızı.</summary>
        public void BaslaYerel(double X, double Z, double hiz = UcusHesap.OlaganHiz) { ucus = new UcusHesap(UcusHesap.Rota(X, Z, () => UnityEngine.Random.value), hiz); _boya = BoyaNo(null); _t0 = Time.realtimeSinceStartupAsDouble + BeklemeVeri.Sure; Bekle(null); }

        double BekleSn => mac != null && mac.Baslangic != null ? mac.Baslangic.BeklemeSn : BeklemeVeri.Sure;
        /// <summary>Uçağa binildiğinden beri geçen saniye; bekleme alanında eksi.</summary>
        public double Sure => _kisisel || mac == null ? Time.realtimeSinceStartupAsDouble - _t0 : mac.SavasSn;
        void Bekle(Vector3? yer) { alan ??= new BeklemeAlani(transform); _sonSn = -1; oyuncu.Isinlan(yer ?? new Vector3(-(float)(BeklemeVeri.X - 4.5), 0f, (float)(BeklemeVeri.Z + 6)), 180f); oyuncu.Govde.pitch = -.04; FazYaz(UcusFazi.Bekleme); }
        void FazYaz(UcusFazi f) { if (Faz == f) return; Faz = f; var e = FazDegisti; if (e != null) e(f); }

        /// <summary>Kişisel uçak: revirden dönen oyuncuyu alır, daha alçaktan uçar (can55.js uc55).</summary>
        void Kisisel(int kalan, KisiselUcak u) { if (u == null || u.Yol.Length < 4) return; UcaktanCik(); UcakSil(); if (alan != null) { alan.Sil(); alan = null; } _kisisel = true; ucus = new UcusHesap(u.Yol, u.Hiz, u.Irtifa); _t0 = Time.realtimeSinceStartupAsDouble - u.GecenSn; if (mac != null && mac.Baslangic != null) _boya = BoyaNo(mac.Baslangic); Bin(); }

        void Bin()
        {
            _iste = _atildi = false; _ucakta = true; UcakHazirla(); Yerlestir(Sure); oyuncu.Isinlan(new Vector3(-(float)_P.x, (float)_P.y - 3f, (float)_P.z), 0f); oyuncu.Govde.yaw = ucus.bakis0; oyuncu.Govde.pitch = -.04; oyuncu.tutulu = _tut; oyuncu.kilitli = true; if (oyuncu.kamera != null) oyuncu.kamera.disKamera = true; Gizle(true); _gizT = 0f; FazYaz(UcusFazi.Ucak);
        }
        /// <summary>Uçaktaki gövde yürümez; yeri uçağın 3 m altıdır, bakış serbesttir.</summary>
        HareketDurumu UcaktaTut(float dt, HareketDurumu d) { var p = oyuncu.Govde; p.pos.x = _P.x; p.pos.y = _P.y - 3; p.pos.z = _P.z; p.hiz = p.vy = 0; p.yerde = true; p.durus = 0; oyuncu.Mantik.yuruyus.S.Sifirla(); oyuncu.Mantik.yuruyus.S.Tasindi(p.pos); return d; }
        void UcaktanCik() { if (!_ucakta) return; _ucakta = false; if (oyuncu == null) return; if (oyuncu.tutulu == _tut) oyuncu.tutulu = null; oyuncu.kilitli = false; Gizle(false); if (oyuncu.kamera != null) { oyuncu.kamera.disKamera = false; oyuncu.kamera.Sifirla(); } }
        void Gizle(bool g) { var a = oyuncu.animator; if (a == null) return; a.GetComponentsInChildren(true, _r); for (int i = 0; i < _r.Count; i++) if (_r[i].forceRenderingOff != g) _r[i].forceRenderingOff = g; _r.Clear(); }

        // ---- uçak
        async void UcakHazirla()
        {
            if (_uk != null) return; int s = ++_yuklenen; _uk = new GameObject("MacUcagi").transform; _uk.SetParent(transform, false); if (_ses == null) _ses = SesCalar.Dongu("ucak_motor", 0f); try
            {
                var u = await NakliyeUcagi.Olustur(_uk, _boya); if (u == null) return; if (s != _yuklenen || _uk == null) { Destroy(u.gameObject); return; } _ucak = u; var d = _uk.rotation; _uk.rotation = Quaternion.identity; var b = new Bounds(); bool ilk = true; foreach (var r in u.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); } _uk.rotation = d; if (!ilk && b.size.z > 1f) _boy = b.size.z;
            }
            catch (Exception e) { Debug.LogException(e); }
        }
        void UcakSil() { _yuklenen++; if (_uk != null) Destroy(_uk.gameObject); _uk = null; _ucak = null; if (_ses != null) _ses.Dur(); _ses = null; }
        void Yerlestir(double t) { ucus.Konum(t, _P); if (_uk == null) return; UcusHesap.Salinim(t, out double x, out double z); _uk.SetPositionAndRotation(new Vector3(-(float)_P.x, (float)_P.y, (float)_P.z), Quaternion.Euler((float)x * Mathf.Rad2Deg, WebKoordinat.Yon((float)ucus.r[2]), -(float)z * Mathf.Rad2Deg)); if (_ses != null) _ses.Ayarla(_uk.position, _ucakta ? .75f : 1f); }

        /// <summary>IOyunIslem.Atla: atlama kapısı açılınca atlar; erken basılırsa kapı açılır açılmaz.</summary>
        public void Atla() { if (!_ucakta || _atildi) return; _iste = true; AtlaDene(); }
        void AtlaDene()
        {
            double t = Sure; if (_atildi || t < UcusHesap.Atla) return; _atildi = true; _iste = false; UcaktanCik(); var p = oyuncu.Govde; var m = oyuncu.Mantik; if (t > ucus.oto) ucus.Konum(ucus.oto, _P); p.pos.x = _P.x; p.pos.y = _P.y - 3; p.pos.z = _P.z; p.yaw = ucus.AtlamaBakisi(p.yaw); p.pitch = -.35; double h = UcusHesap.OlaganHiz * .35; m.HavayaBirak(ucus.yonX * h, -6, ucus.yonZ * h); oyuncu.KameraM.Sifirla(); KanatHazirla(); var e = Atladi; if (e != null) e();
        }
        /// <summary>IOyunIslem.ParasutAc: uçakta atlar, düşerken paraşütü açar.</summary>
        public void ParasutAc() { if (_ucakta) Atla(); else oyuncu.Mantik.KanatAc(); }

        // ---- düşüş (OyuncuMantigi.HavaKare sorar)
        bool IUcusKurali.Takip(double dt, out UcusHedefi h)
        {
            h = default; _sonTakipte = false; if (mac == null || mac.Takip.Lider < 0) return false; var p = oyuncu.Govde.pos; bool v = mac.Takip.UcusAl(new Vector3(-(float)p.x, (float)p.y, (float)p.z), (float)dt, out var u, out bool indi); if (indi) Yaz("Arkadaşın indi · inişi sen yönlendir", 2f); if (!v) return false;
            _sonTakipte = true; h = new UcusHedefi { vx = -u.Hiz.x, vz = u.Hiz.z, dy = u.YukseklikFarki, yaw = WebKoordinat.WebYon(u.Yon) - HM.PI, parasut = u.ParasutAc }; return true;
        }
        void IUcusKurali.TakipBirak() { if (mac != null) mac.Takip.Birak(); }
        void IUcusKurali.Sinir(OyuncuMantigi m, double alt, double dt)
        {
            if (sinir == null) return; var P = m.p.pos; double d = sinir.Disari(P.x, P.z); if (d + 8 <= 0) return; _q.x = P.x; _q.y = P.y; _q.z = P.z; if (!sinir.Icte(_q)) { _q.x -= m.avX * .5; _q.z -= m.avZ * .5; }
            if (UcusHesap.SinirCek(P, m.avX, m.avZ, m.dusus, d, _q.x, _q.z, alt, dt) && Time.unscaledTimeAsDouble > _uyariT) { _uyariT = Time.unscaledTimeAsDouble + 4; Yaz("Harita sınırı", 1.4f); }
        }
        void KanatAcildi() { if (_kanat == null) KanatHazirla(); else _kanat.Acil(); var e = ParasutAcildi; if (e != null) e(); }
        void YereIndi(double hiz) { if (_kanat != null) _kanat.Kapan(); Yaz("İniş başarılı. Bütün düşmanları etkisiz hale getir!", 3.5f); var e = Indi; if (e != null) e(hiz); }

        // ---- paraşüt görünümü
        async void KanatHazirla()
        {
            var a = oyuncu.animator; if (a == null || _kanatKuruluyor) return; string d = HaritaParasutu; if (d == null && parasutDeseni != null) d = parasutDeseni(); if (string.IsNullOrEmpty(d)) { var g = a.GetComponentInParent<KarakterGorunum>(); if (g == null) g = a.GetComponentInChildren<KarakterGorunum>(); if (g != null && g.Eq != null) d = g.Eq["parasut"]; } if (_kanat != null && _kanatDesen == d) return;
            _kanatKuruluyor = true; try { if (_kanat == null) _kanat = a.gameObject.AddComponent<ParasutGorunum>(); _kanatDesen = d; await _kanat.Kur(d); if (_kanat != null && oyuncu != null && oyuncu.Mantik.hal == HareketHali.Hava && oyuncu.Mantik.parasut && _kanat.Durum == ParasutHesap.Hal.Kapali) _kanat.Acil(); } catch (Exception e) { Debug.LogException(e); } _kanatKuruluyor = false;
        }
        void KanatKare(float dt)
        {
            var m = oyuncu.Mantik; bool hv = m.hal == HareketHali.Hava; if (_kanat != null && _kanat.Durum != ParasutHesap.Hal.Kapali)
            {
                if (!hv && _kanat.Durum == ParasutHesap.Hal.Acik) _kanat.Kapan(); double yon = !hv || !m.parasut ? 0 : _sonTakipte ? oyuncu.Girdi.cubukX : m.hava.yon, fren = hv ? Math.Max(m.hava.fren, m.parasut && durum.atlayis.irtifa < 5f ? .8 : 0) : 0; if (_kanat.Guncelle(dt, (float)yon, (float)fren) && hv) { double v = HM.Boy(m.avX, m.avZ); _kanat.Egim((float)(HM.Kis((v - 5) / 9, -.3, 1) * .2), (float)(yon * .3), dt); }
            }
            for (int i = 0; i < _uzak.Count; i++)
            {
                var u = _uzak[i]; if (u.kok == null) continue; var k = mac != null ? mac.AnlikKisi(u.no) : null; bool ac = k != null && k.Sag && k.Yer == MacYeri.Hava && k.Parasut; if (ac && !u.acik) { u.acik = true; if (u.k != null) u.k.Acil(); else UzakKur(u); } else if (!ac && u.acik) { u.acik = false; if (u.k != null) u.k.Kapan(); }
                if (u.k != null && !u.k.Guncelle(dt) && !u.acik && !u.kuruluyor) { Destroy(u.k); u.k = null; }
            }
        }
        async void UzakKur(Uzak u) { if (u.kuruluyor) return; u.kuruluyor = true; try { u.k = u.kok.gameObject.AddComponent<ParasutGorunum>(); if (u.acik) u.k.Acil(); await u.k.Kur(HaritaParasutu ?? (uzakDesen != null ? uzakDesen(u.no) : null)); } catch (Exception e) { Debug.LogException(e); } u.kuruluyor = false; }
        /// <summary>Uzak oyuncunun gövdesi: paraşütü ağdaki hâline göre açılıp kapanır.</summary>
        public void GovdeKaydet(int kisi, Transform kok) { GovdeSil(kisi); _uzak.Add(new Uzak { no = kisi, kok = kok }); }
        public void GovdeSil(int kisi) { for (int i = _uzak.Count - 1; i >= 0; i--) if (_uzak[i].no == kisi) { if (_uzak[i].k != null) Destroy(_uzak[i].k); _uzak.RemoveAt(i); } }

        // ---- ağa giden durum ve kare
        /// <summary>Sunucuya bildirilen yer: bekleme, uçak, hava, yer.</summary>
        public MacYeri Yer => Faz == UcusFazi.Bekleme ? MacYeri.Bekleme : _ucakta ? MacYeri.Ucak : oyuncu.Mantik.hal == HareketHali.Hava ? MacYeri.Hava : MacYeri.Yer;
        public void DurumDoldur(ref YerelDurum q) { q.Yer = Yer; q.Parasut = Yer == MacYeri.Hava && oyuncu.Mantik.parasut; }

        void Update()
        {
            if (oyuncu == null || !_bagli) return; float dt = Mathf.Min(Time.deltaTime, .05f); double t = ucus != null ? Sure : 0; if (oyuncu.Mantik.ucusKurali == null) oyuncu.Mantik.ucusKurali = this;
            if (Faz == UcusFazi.Bekleme)
            {
                double b = BekleSn, k = -t; int sn = Mathf.CeilToInt((float)Math.Max(0, k)); if (sn != _sonSn) { _sonSn = sn; if (sn > 0) Yaz(sn + " saniye sonra uçağa bineceksiniz", 1.1f); if (sn <= 5 && sn > 0) SesCalar.Cal("bos_tetik", .7f, 1.6f); if (sn == 4) UcakHazirla(); }
                Karart((float)UcusHesap.BeklemeKarart(t + b, b)); if (k <= 0) { if (alan != null) { alan.Sil(); alan = null; } var e = UcagaBindi; if (e != null) e(); Bin(); }
            }
            else if (Faz == UcusFazi.Ucak)
            {
                Yerlestir(t); Karart((float)UcusHesap.UcakKarart(t));
                if (_ucakta) { if ((_gizT -= dt) <= 0f) { _gizT = .5f; Gizle(true); } if ((_takT -= dt) <= 0f) { _takT = .15f; if (mac != null && mac.Takip.Lider >= 0 && mac.Takip.AtlamaZamani()) _iste = true; } if (t >= ucus.oto || t > UcusHesap.Atla && _iste) AtlaDene(); }
                else if (t > ucus.oto + UcusHesap.Kalkis) { UcakSil(); FazYaz(UcusFazi.Savas); }
            }
            KanatKare(dt); Gosterge(t);
        }
        void LateUpdate()
        {
            if (!_ucakta || oyuncu == null || oyuncu.kamera == null) return; double k = ucus.Kamera(Sure, _P, oyuncu.Govde.yaw, oyuncu.Govde.pitch, _boy, _A, _B); var y = new Vector3(-(float)_A.x, (float)_A.y, (float)_A.z); var b = new Vector3(-(float)_B.x, (float)_B.y, (float)_B.z) - y; if (b.sqrMagnitude < 1e-4f) return; oyuncu.kamera.Fov = 62f; oyuncu.kamera.DisaridanYaz(y, Quaternion.LookRotation(b, Vector3.up), y, b.normalized, false, 0f); _kartHazir = k > .97;
        }
        bool _kartHazir;

        void Gosterge(double t)
        {
            if (durum == null) return; var m = oyuncu.Mantik; var p = oyuncu.Govde; bool hv = m.hal == HareketHali.Hava; var a = new AtlayisGostergesi { takipEdilen = mac != null ? mac.Takip.Lider : -1, acilSn = -1, enCokIrtifa = (float)UcusHesap.Irtifa, ucakDeseni = _boya, ucaktakiler = -1 };
            if (hv) { double alt = p.pos.y - oyuncu.Fizik.Zemin(p.pos.x, p.pos.z, p.pos.y); a.irtifa = (float)Math.Max(0, alt); a.dususHizi = (float)-m.dusus; a.hizKmS = (float)(Math.Abs(m.dusus) * 3.6); a.dususte = !m.parasut; a.parasutte = m.parasut; a.acilabilir = !m.parasut; if (!m.parasut) a.acilSn = (float)(Math.Max(0, alt - 88) / Math.Max(1, -m.dusus)); }
            if (Faz == UcusFazi.Bekleme) a.beklemeSn = (float)Math.Max(0, -t);
            if (ucus != null && Faz != UcusFazi.Savas)
            {
                var r = ucus.r; a.rotaVar = true; a.rotaBas = new Vector2(-(float)r[0], (float)r[1]); a.rotaSon = new Vector2(-(float)(r[0] + ucus.yonX * r[3]), (float)(r[1] + ucus.yonZ * r[3])); a.ucakYon = WebKoordinat.Yon((float)r[2]); a.ucak = Faz == UcusFazi.Ucak ? new Vector2(-(float)_P.x, (float)_P.z) : a.rotaBas;
                if (_ucakta) { a.ucakta = true; a.atlayabilir = t >= UcusHesap.Atla; a.kapiSn = (float)Math.Max(0, UcusHesap.Atla - t); a.otoSn = (float)Math.Max(0, ucus.oto - t); a.irtifa = (float)_P.y; a.ucaktakiler = mac != null ? mac.Ucakta : 1 + (kalanBot != null ? kalanBot() : 0); a.ucakKarti = _kartHazir; var P = new Vector3(-(float)_P.x, (float)_P.y, (float)_P.z); var y = new Vector3(-(float)ucus.yonX, 0f, (float)ucus.yonZ); a.kartYeri = P - y * (_boy * .44f) + Vector3.up * (_boy * .22f); a.numaraYeri = P - y * (_boy * .4f) + Vector3.up * (_boy * .06f); }
            }
            durum.atlayis = a;
        }

        // ---- takip iletileri (takip.js gelen)
        void TakipDegisti()
        {
            var T = mac.Takip; bool uygun = Yer != MacYeri.Yer; if (T.Lider != _sonLider) { if (T.Lider >= 0) Yaz(Ad(T.Lider) + " takip ediliyor · uçaktan birlikte atlayacaksınız", 2.4f); else if (_sonLider >= 0 && uygun) Yaz(T.Izleyenler.Length > 0 ? "Takip lideri sensin" : "Takip bırakıldı", 1.6f); }
            foreach (int i in T.Izleyenler) if (!_izleyen.Contains(i) && i != _sonLider) Yaz(Ad(i) + " seni takip ediyor", 2f); _sonLider = T.Lider; _izleyen.Clear(); _izleyen.AddRange(T.Izleyenler);
        }
        string Ad(int i) { var k = mac.Kisi(i); return k != null && !string.IsNullOrEmpty(k.Ad) ? k.Ad : "Oyuncu"; }
        void Yaz(string s, float sn) { if (durum != null) durum.DuyuruYaz(s, sn); }

        // ---- ekran karartısı (index.html #karart)
        void Karart(float a)
        {
            if (_perde == null) { if (a <= 0f) return; var g = new GameObject("Karart"); g.transform.SetParent(transform, false); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 900; _perde = g.AddComponent<CanvasGroup>(); _perde.blocksRaycasts = _perde.interactable = false; var i = new GameObject("Siyah").AddComponent<Image>(); i.color = Color.black; i.raycastTarget = false; var t = i.rectTransform; t.SetParent(g.transform, false); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero; }
            if (_perde.alpha != a) _perde.alpha = a; bool ac = a > .001f; if (_perde.gameObject.activeSelf != ac) _perde.gameObject.SetActive(ac);
        }
    }
}
