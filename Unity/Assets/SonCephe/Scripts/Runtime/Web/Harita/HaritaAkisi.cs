using System;
using System.Threading.Tasks;
using SonCephe.Web.Performans;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Büyük haritaların görüntüsü (buyuk.js plan + guncelle): kameranın çevresi önceden hazırlanır, ağır hesap iş parçacığında, yükleme kare bütçesiyle yapılır, uzaklaşan bırakılır.
    /// Seçim saniyede üç kez, çizim listeleri yalnız kamera kıpırdayınca yenilenir.
    /// </summary>
    [DefaultExecutionOrder(500), DisallowMultipleComponent]
    public sealed class HaritaAkisi : MonoBehaviour
    {
        HaritaDunyasi _d; AkisKuyrugu _k; AraziAkisi _arazi; SiperAkisi _siper; TunelAkisi _tunel; NesneAkisi _nesne; Sahne1915 _s15; DumanAkisi _duman; AdaAkisi _ada; YakinAkisi _yakin; readonly KameraSuzgeci _suz = new KameraSuzgeci(); GameObject _disKok, _siperKok, _tunelKok; Camera _kam; float _t, _kamT; bool _hazir, _bitti, _tam; Vector3 _merkez;
        static readonly int HavaNo = Shader.PropertyToID("_HaritaHava"), GunNo = Shader.PropertyToID("_HaritaGun"), GokNo = Shader.PropertyToID("_HaritaGok"), SekNo = Shader.PropertyToID("_HaritaSek"), AzNo = Shader.PropertyToID("_HaritaAz");

        /// <summary>Hedefin çevresindeki her parça hazır (iniş ekranı bunu bekler).</summary>
        public bool Hazir => _hazir && _tam;
        /// <summary>Kamera yeraltı tünelinde mi.</summary>
        public bool Tunelde => _tunel != null && _tunel.Icerde;
        /// <summary>Bekleyen parça sayısı ve çizilen kopya sayısı (ölçüm).</summary>
        public int Bekleyen => _k != null ? _k.Bekleyen : 0; public int CizilenKopya => _nesne != null ? _nesne.Cizilen : 0;

        internal async Task<bool> Kur(HaritaDunyasi d, Vector3 merkez, IProgress<float> ilerleme)
        {
            _d = d; _merkez = merkez + Vector3.up * 1.7f; var m = d.Malzemeler; var a = d.Carpisma.Arazi; string ad = d.Bilgi.Anahtar; bool cnk = ad == "canakkale"; bool once = KareYonetici.Yukleniyor; KareYonetici.Yukleniyor = true;
            try
            {
                _disKok = Kok("dis"); _siperKok = Kok("siper"); _tunelKok = Kok("tunel"); SiperParcalari q = null;
                if (cnk) { const string pa = "Veri/harita_canakkale_parca"; var t = await Icerik.Al<TextAsset>(pa); if (t == null) return false; var b = t.bytes; Icerik.Birak<TextAsset>(pa); q = await Task.Run(() => new SiperParcalari(new HaritaPaketi(b))); if (_bitti) return false; }
                _k = new AkisKuyrugu(() => new AkisTezgahi { Arazi = new AraziOrucu(a), Siper = q != null ? new SiperOrucu(q, a) : null });
                if (cnk) { _siper = new SiperAkisi(_k, _siperKok.transform, m); _tunel = new TunelAkisi(a.Siper, _tunelKok.transform, m); a.Siper.Ezildi += TelEzildi; }
                _arazi = new AraziAkisi(_k, _disKok.transform, m.Al("arazi"), m.Al("arazi_uzak"), a, cnk ? new[] { 1000f, 170f, 30f } : new[] { 900f, 170f }, cnk ? (x, z) => _siper.Bolge(x, z) : (Func<double, double, SiperBolgesi>)null);
                _nesne = new NesneAkisi(m, gameObject.layer); string na = "Veri/harita_" + ad + "_nesne"; await _nesne.Yukle(na); if (_bitti) return false; ilerleme?.Report(.45f);
                if (cnk)
                {
                    _s15 = new Sahne1915(d, _disKok.transform, m, _nesne); await _s15.Yukle(); if (_bitti) return false; _duman = new DumanAkisi(m, Array.Empty<float>(), Array.Empty<float>(), Array.Empty<float>(), _s15.TunelLamba, gameObject.layer);
                    _yakin = new YakinAkisi(d, m, _nesne, Array.Empty<double[]>(), Array.Empty<double>(), gameObject.layer);
                    await _siper.UzakKur(q, a); if (_bitti) return false;
                }
                else { _ada = new AdaAkisi(d, _disKok.transform, m); await _ada.Yukle(_nesne.Hucreler); if (_bitti) return false; }
                _hazir = true; ilerleme?.Report(.55f); float bas = Time.realtimeSinceStartup; int ilk = 0;
                while (!_bitti && (!_tam || !_nesne.Hazir) && Time.realtimeSinceStartup - bas < 60f) { ilk = Mathf.Max(ilk, Bekleyen); if (ilk > 0) ilerleme?.Report(.55f + .4f * (1f - Bekleyen / (float)ilk)); _t = Mathf.Min(_t, .05f); await Task.Yield(); }
                return !_bitti;
            }
            finally { KareYonetici.Yukleniyor = once; }
        }
        GameObject Kok(string ad) { var g = new GameObject(ad); g.transform.SetParent(transform, false); return g; }
        void TelEzildi(int i) { var e = _d.Carpisma.Arazi.Siper.E[i]; _siper.Ezildi((e.Ax + e.Bx) / 2, (e.Az + e.Bz) / 2); }

        static double Yum(double a, double b, double v) { double t = WebSayi.Kis((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }
        Vector3 Bakis() { _kamT -= Time.unscaledDeltaTime; if (_kam == null || !_kam.isActiveAndEnabled || _kamT <= 0) { _kamT = 1f; _kam = KareYonetici.Kamera != null ? KareYonetici.Kamera : Camera.main; } return _hazir && _kam != null && !_yukleme ? _kam.transform.position : _merkez; }
        bool _yukleme = true;
        /// <summary>Yükleme bitti: artık kamera izlenir (HaritaDunyasi çağırır).</summary>
        internal void Basla() { _yukleme = false; _t = 0; _faz = 0; }
        /// <summary>Uzak bir noktayı önceden hazırlar (iniş yeri, izlenen kişi değişirken). Hazir true olunca kamera oraya taşınabilir.</summary>
        public void OncedenHazirla(Vector3 nokta) { _merkez = nokta; _yukleme = true; _tam = false; _t = 0; _faz = 0; /* yarım seçim eski yere aittir */ }
        /// <summary>Önceden hazırlama biter, kamera yeniden izlenir.</summary>
        public void KamerayiIzle() => Basla();

        /// <summary>Bir ayak yere bastı: kumda iz bırakır (Çanakkale). tur: 0 çömelme, 1 yürüme, 2 koşu, 3 depar.</summary>
        public void AyakIzi(Vector3 p, int tur) { if (_yakin != null) _yakin.Bas(p, tur); }
        /// <summary>Yüzen, koşan ya da suya düşenin su yüzünde bıraktığı halka (deniz.js birak).</summary>
        public void SuIzi(Vector3 p, float guc = 1f) { if (_ada != null) _ada.Birak(-p.x, p.z, guc); if (_s15 != null) _s15.Birak(-p.x, p.z, guc); }

        /// <summary>Çanakkale 1915'in çift kanatlı uçağını verilen köke kurar; başka haritada ya da yükleme bitmeden false.</summary>
        public bool UcakKoy(Transform ata, float koyu = 1f) => _s15 != null && !_bitti && _s15.UcakKoy(ata, koyu);

        // ---- hareketli parçalar (web/parca15.js): her karede LateUpdate'ten önce yeniden konur, bu sınıfın LateUpdate'inde çizilir
        Parca1915 Parcalar => _hazir && !_bitti && _s15 != null ? _s15.Parca : null;
        /// <summary>Takımda bu parça var ve çizilmeye hazır.</summary>
        public bool ParcaVar(string ad) { var P = Parcalar; return P != null && P.Var(ad); }
        /// <summary>Parçayı bu kare için koyar. d: ayrıntı düzeyi; m: metre ölçekli dönüşüm; uzak: düz ışıklı uzak malzeme.</summary>
        public void ParcaKoy(string ad, int d, Matrix4x4 m, bool uzak = false) { var P = Parcalar; if (P != null) P.Koy(ad, d, m, uzak); }
        /// <summary>Ateş (1), duman (0) ya da su sütunu (3) kaynağını bu kare için koyar.</summary>
        public void AtesKoy(Vector3 p, int tur, float boy, int tohum) { var P = Parcalar; if (P != null) P.Ates(p, tur, boy, tohum); }
        /// <summary>Gemilerin köpüğü: dünya koordinatlı ağ, bu kare için.</summary>
        public void KopukKoy(Mesh m) { var P = Parcalar; if (P != null) P.Kopuk(m); }

        void LateUpdate()
        {
            if (!_hazir || _bitti) return; _k.Kare(); var p = Bakis(); double x = -p.x, y = p.y, z = p.z; var a = _d.Carpisma.Arazi;
            _t -= Time.unscaledDeltaTime; if (_faz > 0) PlanlaSonra(); else if (_t <= 0) { _t = .3f; Planla(p, x, y, z, a); }
            if (_tunel != null) { var f = _kam != null ? _kam.transform.forward : Vector3.forward; double l = Math.Max(1e-6, Math.Sqrt(f.x * f.x + f.z * f.z)); _tunel.Kare(x, y, z, -f.x / l, f.z / l); bool g = !_tunel.Kapali; if (_disKok.activeSelf != g) { _disKok.SetActive(g); _siperKok.SetActive(g); } _d.Isik.TunelKoyu = (float)_tunel.Losluk(x, y - .2, z); }
            if (_kam == null) return; bool k = _suz.Yenile(_kam); GolgeSinir(); bool dis = _tunel == null || !_tunel.Kapali; if (dis) { _nesne.Ciz(_suz, k); if (_s15 != null) _s15.Ciz(_suz, k); } if (_duman != null) _duman.Ciz(_suz); if (_ada != null) _ada.Ciz(_suz, k); if (_yakin != null && dis) _yakin.Ciz(_suz); var P = Parcalar; if (P != null) P.Ciz(_suz.Sinir); /* sandıklar ve roketatarlar tünel ağzındadır: tünelde de çizilir */
        }
        // Güneş ve gölge mesafesi yavaş değişir; seçim en geç bir sonraki planlamada (0,3 sn) yenilenir
        void GolgeSinir()
        {
            var g = _d.Isik.Gunes; bool tek = g != null && g.type == LightType.Directional && !_kam.orthographic; _suz.Golge(tek ? Performance.UrpAccess.ShadowDistance : -1f, tek ? g.transform.forward : Vector3.zero, _kam.fieldOfView * .5f, _kam.aspect);
        }
        // Seçim üç kareye bölünür (arazi ve siper · nesneler · ot, duman, yakın ayrıntı): saniyede üç kez tek karede toplanan yük takılma yapmasın. Üçü de aynı kamera yerinden hesaplanır.
        const float InisH = 150f; int _faz; bool _fTam, _fGizli; Vector3 _fP; double _fY; float _fHava, _fGorus, _fQ;
        void Planla(Vector3 p, double x, double y, double z, AraziVeri a)
        {
            float hava = (float)Math.Max(0, y - a.Zem(x, z)), gorus = _d.Isik.CizimUzak + 60f, q = Mathf.Clamp(QualitySettings.lodBias, .6f, 6f); bool tam = true, gizli = false;
            if (_tunel != null) { tam &= _tunel.Planla(x, y, z, hava); gizli = _tunel.Icerde && _tunel.Derinde(x, z); }
            float yh = _siper != null && hava < InisH ? 0f : hava; /* paraşütle inilirken ineceğin yer önceden hazırlanır (buyuk.js INIS_H) */ tam &= _arazi.Planla(x, z, yh); if (_siper != null) tam &= _siper.Planla(x, z, yh, gorus, gizli);
            _fTam = tam; _fGizli = gizli; _fP = p; _fY = y; _fHava = hava; _fGorus = gorus; _fQ = q; _faz = 1; Shader.SetGlobalFloat(AzNo, QualitySettings.lodBias < .8f ? 1f : 0f); Shader.SetGlobalFloat(HavaNo, (float)Yum(130, 420, hava)); var h = _d.Isik.Hesap; Shader.SetGlobalVector(GokNo, Renk(h.Ust, h.HemiG * .34, h.Gun, 0)); Shader.SetGlobalVector(GunNo, Renk(h.Ust, h.HemiG * .42, h.Gun, h.GunG * .16)); Shader.SetGlobalVector(SekNo, Renk(h.Ust, h.HemiG * .10, h.Gun, h.GunG * .085));
        }
        void PlanlaSonra()
        {
            double x = -_fP.x, y = _fY, z = _fP.z; if (_faz == 1) { _faz = 2; _nesne.Planla(_fP.x, _fP.z, _fHava, _fGorus, _fQ, _fGizli); return; } _faz = 0; bool ic = _tunel != null && _tunel.Icerde;
            if (_s15 != null) _fTam &= _s15.Planla(x, y, z, _fHava, _fQ, _fGizli); if (_duman != null) _duman.Planla((float)x, (float)z, _fGorus, _fGizli, ic); if (_yakin != null) _yakin.Planla(x, z, _fHava, _fQ, _fGizli, ic); if (_ada != null) _fTam &= _ada.Planla(x, y, z, _fHava, _fGorus, _fQ); _tam = _fTam;
        }
        static Vector4 Renk(double[] a, double ka, double[] b, double kb) => new Vector4((float)(a[0] * ka + b[0] * kb), (float)(a[1] * ka + b[1] * kb), (float)(a[2] * ka + b[2] * kb), 0); // siperciz52.js guncelle

        internal void Bosalt()
        {
            if (_bitti) return; _bitti = true; if (_k != null) _k.Kapat(); if (_arazi != null) _arazi.Bosalt(); if (_siper != null) { _siper.Bosalt(); _d.Carpisma.Arazi.Siper.Ezildi -= TelEzildi; } if (_tunel != null) _tunel.Bosalt(); if (_nesne != null) _nesne.Bosalt(); if (_s15 != null) _s15.Bosalt(); if (_duman != null) _duman.Bosalt(); if (_ada != null) _ada.Bosalt(); if (_yakin != null) _yakin.Bosalt(); Shader.SetGlobalVector(SekNo, Vector4.zero); Shader.SetGlobalFloat(HavaNo, 0);
        }
    }
}
