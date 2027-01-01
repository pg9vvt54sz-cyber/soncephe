using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Lobinin 3B sahnesi (web/game.js buildLobby, lobbyMates, lobbyCam): kendi karakterim, takım arkadaşları, köpek, arka plan, gölge, Fatih girişi. Envanter ve karakter sayfaları aynı sahneyi vitrin olarak kullanır (LobiSahnesi.Vitrin.cs).
    /// Veri yalnız Web/Ag'dan okunur. Kamerası sahnenin ana kamerasıdır. Sahnede elle konmamışsa Web_Lobi / WebLobi açılınca kendisi kurulur.
    /// </summary>
    [DefaultExecutionOrder(900)]
    public sealed partial class LobiSahnesi : MonoBehaviour, ILobiSahne, ILobiDokunus, ILobiArac, IVitrinSahne
    {
        public Camera kamera;
        sealed class Es { public LobiKisi k; public int jest; public bool ilk, duyuruldu, arka; public float yon; }
        readonly Dictionary<string, Es> _es = new Dictionary<string, Es>(4); readonly List<TakimUyesi> _uye = new List<TakimUyesi>(4); readonly List<string> _sil = new List<string>(4); readonly LobiDuzen _d = new LobiDuzen(); readonly FatihKurali _fk = new FatihKurali(); readonly List<FatihGirisi> _fatih = new List<FatihGirisi>(2);
        ArayuzYonetici _y; Oturum _o; SahneOrtami _ortam; SahneArkasi _arka, _arkaS; Transform _kok; LobiKisi _ben; KopekGorunum _kopek; GameObject _kopekO; Material _golge; Mesh _zeminAg; LobiDuzen.Bakis _v, _hv; LobiDuzen.Kamera _k; bool _ilk = true, _gor, _gosterme = true, _yenile = true, _basladi; float _rot, _rotH, _bos, _bak, _kipir; int _w, _h; string _kopekPoz; EsikliYer _son; System.Random _r = new System.Random();
        struct EsikliYer { public float x, y; }
        public event Action Degisti;

        // ---------------------------------------------------------------- kurulum
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bagla() { SceneManager.sceneLoaded -= Yuklendi; SceneManager.sceneLoaded += Yuklendi; Yuklendi(SceneManager.GetActiveScene(), LoadSceneMode.Single); }
        static void Yuklendi(Scene s, LoadSceneMode m)
        {
            if (s.name != "Web_Lobi") return; foreach (var o in s.GetRootGameObjects()) if (o.GetComponentInChildren<LobiSahnesi>(true) != null) return;
            var g = new GameObject("LobiSahnesi"); SceneManager.MoveGameObjectToScene(g, s); g.AddComponent<LobiSahnesi>();
        }

        void Awake()
        {
            if (GetComponent<GarajSahnesi>() == null) gameObject.AddComponent<GarajSahnesi>(); if (GetComponent<OnizlemeSahnesi>() == null) gameObject.AddComponent<OnizlemeSahnesi>();
            if (kamera == null) kamera = Camera.main; if (kamera == null) { var o = new GameObject("LobiKamerasi") { tag = "MainCamera" }; o.transform.SetParent(transform, false); kamera = o.AddComponent<Camera>(); if (FindAnyObjectByType<AudioListener>() == null) o.AddComponent<AudioListener>(); }
            kamera.fieldOfView = (float)LobiDuzen.Gorus; kamera.nearClipPlane = .05f; kamera.farClipPlane = 30f; kamera.clearFlags = CameraClearFlags.SolidColor; kamera.backgroundColor = new Color(.02f, .03f, .035f); RenkYonetici.KameraHazirla(kamera);
            _kok = new GameObject("Sahne").transform; _kok.SetParent(transform, false); _ortam = new SahneOrtami(kamera, transform).Yarimkure(Rk(0xc9dcf5), Rk(0x5b5140), 1.45f).OdaIsigi().Dolgu(Rk(0xd8e6ff), .9f, new Vector3(-6f, 2.5f, 6f), new Vector3(1f, .9f, -1f));
            _ortam.Yon(Rk(0xfff0dc), 3.5f, new Vector3(5.6f, 5.2f, 6.9f), new Vector3(1f, .6f, -1.2f), true); _ortam.Yon(Rk(0xffa564), 3.4f, new Vector3(4.2f, 3.2f, -8f), new Vector3(0f, .9f, 0f));   // batan güneş arkadan, sağdan vurur
            _arka = new SahneArkasi(kamera, "Arayuz/Lobi/lobi_hangar"); Zemin(); _ben = new LobiKisi(_kok, "Ben"); _ben.Degisti += () => { _yenile = true; Duyur(); };
        }
        internal static Color Rk(int h) => new Color32((byte)(h >> 16), (byte)(h >> 8), (byte)h, 255);
        async void Zemin()
        {
            var m = await Icerik.Al<Material>("Malzeme/Lobi_Golge"); if (m == null) return; if (this == null) { Icerik.Birak<Material>("Malzeme/Lobi_Golge"); return; } _golge = m; var o = new GameObject("GolgeZemini"); o.transform.SetParent(_kok, false);
            _zeminAg = new Mesh { name = "Zemin", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-9f, 0f, -9f), new Vector3(-9f, 0f, 6f), new Vector3(9f, 0f, 6f), new Vector3(9f, 0f, -9f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, uv = new Vector2[4] }; _zeminAg.RecalculateBounds(); o.AddComponent<MeshFilter>().sharedMesh = _zeminAg; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
        }
        void OnEnable() { SahneBaglari.Lobi = this; SahneBaglari.Vitrin = this; RenkYonetici.Lobi(); KarakterYonetici.Mac = false; }
        void OnDisable() { if (ReferenceEquals(SahneBaglari.Lobi, this)) SahneBaglari.Lobi = null; if (ReferenceEquals(SahneBaglari.Vitrin, this)) SahneBaglari.Vitrin = null; KareYonetici.LobiOrtulu = false; }
        void OnDestroy()
        {
            LobiGolgeBirak();
            foreach (var f in _fatih) f.Kapat(); _fatih.Clear(); foreach (var e in _es.Values) e.k.Kapat(); _es.Clear(); VitrinBirak(); LobiAracBirak(); _ben?.Kapat(); _arka?.Kapat(); _arkaS?.Kapat(); _ortam?.Kapat(); if (_golge != null) Icerik.Birak<Material>("Malzeme/Lobi_Golge"); if (_zeminAg != null) Destroy(_zeminAg); KarakterYonetici.Mac = true;
        }

        // ---------------------------------------------------------------- kim, nerede
        AgIstemci Is => _o != null ? _o.Istemci : null;
        void Duyur() { Degisti?.Invoke(); }
        /// <summary>Takım listesini sahneye uygular; değişmeyen kişi yeniden kurulmaz.</summary>
        void Kisiler()
        {
            var a = Is; if (a == null || a.Hesap.Bilgi == null) return; BenYaz(); _uye.Clear(); foreach (var u in a.Lobi.Uyeler) if (_uye.Count < 3) _uye.Add(u); foreach (var u in a.Lobi.KopukUyeler) if (_uye.Count < 3 && !_uye.Exists(x => x.Gid == u.Gid)) _uye.Add(u);
            _fk.Liste(a.Lobi.TakimKodu, a.Lobi.BenLider, a.Profil.Kademe, g => _uye.Exists(x => x.Gid == g), Time.unscaledTimeAsDouble); bool degis = _d.Kisi != _uye.Count + 1; _d.Kisi = _uye.Count + 1;
            _sil.Clear(); foreach (var g in _es.Keys) if (!_uye.Exists(x => x.Gid == g)) _sil.Add(g); foreach (var g in _sil) { var e = _es[g]; _fatih.RemoveAll(f => { if (f.Kisi != e.k) return false; f.Kapat(); return true; }); e.k.Kapat(); _es.Remove(g); degis = true; }
            for (int i = 0; i < _uye.Count; i++)
            {
                var u = _uye[i]; if (!_es.TryGetValue(u.Gid, out var e)) { e = new Es { k = new LobiKisi(_kok, "Es_" + i), ilk = true }; e.k.Degisti += () => { _yenile = true; Duyur(); }; _es[u.Gid] = e; degis = true; } var y = _d.Diz(i + 1); e.arka = y.arka; e.yon = (float)y.yon; if (!Giriste(e.k)) Koy(e.k.Yer, y);
                e.k.Yaz(u.Karakter, u.Kusam, u.Silah, DesenVeri.Hazir ? DesenVeri.Silah(u.Desen, u.Silah) : "", DesenVeri.Hazir ? DesenVeri.Eldiven(u.Desen) : "");
                if (u.Jest != null && u.Jest.Length > 1 && u.Jest[1] != e.jest) { bool oynat = !e.ilk || u.Jest[1] <= 1; e.jest = u.Jest[1]; if (oynat && !Ortulu) JestYap(e.k, u.Jest[0]); } e.ilk = false;
                if (e.k.Hazir && !e.duyuruldu) { e.duyuruldu = true; if (_fk.Geldi(u.Gid, u.Kademe, u.Koptu, a.Lobi.BenLider, Time.unscaledTimeAsDouble) && !Ortulu) FatihBasla(e.k, false, u.Ad); }
            }
            if (degis) { Duzen(true); Duyur(); }
        }
        static void Koy(Transform t, in LobiDuzen.Yer y) { t.localPosition = WebKoordinat.Nokta((float)y.x, 0f, (float)y.z); t.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon((float)y.yon), 0f); }
        bool Giriste(LobiKisi k) { for (int i = 0; i < _fatih.Count; i++) if (_fatih[i].Kisi == k) return true; return false; }
        bool Ortulu => _bolum != null || !_gor;

        /// <summary>Ekran boyu ya da kişi sayısı değişti: hedef görünüm yeniden hesaplanır; hemen: kamera beklemeden oturur.</summary>
        void Duzen(bool hemen) { var y = _y; if (y != null) _d.Ekran(new LobiOlcu(y)); if (_bolum == null) { _hv = _d.Lobi; if (hemen) _v = _hv; LobiAracYer(); } else { double z = _hv.z, od = _hv.odak; _hv = _d.Sayfa(_bolum, false, out _); _hv.z = z; _hv.odak = od; if (hemen) _v = _hv; } }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); if (_y == null) { _y = ArayuzCizici.Al().Yonetici; if (_y == null) return; } if (_o != _y.Baglam as Oturum) { _o = _y.Baglam as Oturum; _yenile = true; } Gorunurluk();
            if (_w != Screen.width || _h != Screen.height || (float)_d.W != _y.En || (float)_d.H != _y.Boy) { _w = Screen.width; _h = Screen.height; Duzen(true); _kipir = .3f; _yenile = true; } if (_ilk && _o != null) { _ilk = false; Duzen(true); if (!DesenVeri.Hazir) DesenVeri.Yukle().ContinueWith(_ => _yenile = true); }
            if ((_bak -= dt) <= 0f || _yenile) { _bak = .12f; _yenile = false; Kisiler(); LobiAracBak(); } if (!_gor) return;
            _bos += dt; if (_bolum == null) { if (_bos > 3f && Mathf.Abs(_rot) > .001f) { _rot += (0f - _rot) * (1f - Mathf.Exp(-1.5f * dt)); } } else if (!float.IsNaN(_rotH)) _rot += (_rotH - _rot) * (1f - Mathf.Exp(-5f * dt));
            if (_v.Yaklas(_hv, 1 - Math.Exp(-7 * dt)) > .0008) _kipir = .1f; var y = _bolum == null ? _d.Diz(0) : default; if (!Giriste(_ben)) { y.yon += _rot; Koy(_ben.Yer, y); }
            KendiGirisim(); for (int i = _fatih.Count - 1; i >= 0; i--) { var f = _fatih[i]; _kipir = .1f; if (Ortulu) f.Kapat(); var h = _d.Diz(f.Ben ? 0 : _uye.FindIndex(u => _es.TryGetValue(u.Gid, out var e) && e.k == f.Kisi) + 1); if (!f.Kare(dt, (float)h.x, (float)h.z, (float)h.yon, kamera.transform)) { Koy(f.Kisi.Yer, h); _fatih.RemoveAt(i); } }
            _ben.Kare(dt); if (_bolum == null) foreach (var e in _es.Values) e.k.Kare(dt); VitrinKare(dt); Kopek();
        }
        void LateUpdate()
        {
            if (_y == null) return; KareYonetici.LobiOrtulu = !_gor && !SahneBaglari.BaskaSahne; if (!_gor) return; float dt = Mathf.Min(Time.deltaTime, .1f);
            _k = _d.KameraYeri(_v); kamera.transform.SetPositionAndRotation(_kok.TransformPoint(WebKoordinat.Nokta((float)_k.x, (float)_k.y, (float)_k.z)), _kok.rotation * Quaternion.Euler(0f, 180f, 0f)); kamera.farClipPlane = (float)_k.z + 9f; if (_bolum != null) LobiAracYer();   // gölge haritası da bu uzaklıkla sınırlanır: yakın sahnede keskin kalır
            bool sayfa = _bolum != null && _arkaS != null && _arkaS.Hazir; _arka.Goster(!sayfa); if (_arkaS != null) _arkaS.Goster(sayfa); (sayfa ? _arkaS : _arka).Yerlestir(kamera); _ben.SonKare(dt); if (_bolum == null) foreach (var e in _es.Values) e.k.SonKare(dt); if (_kipir > 0f) { _kipir -= dt; if (_bolum == null) Duyur(); }
        }

        // ---------------------------------------------------------------- görünürlük
        /// <summary>En üstteki tam ekran lobi ya da vitrin sayfası değilse sahne çizilmez ve karakterler oynatılmaz.</summary>
        void Gorunurluk()
        {
            bool g = false; var L = _y.Yigin; for (int i = L.Count - 1; i >= 0; i--) if (L[i].Kaplar) { g = L[i] is LobiEkrani || _bolum != null && (L[i] is EnvanterEkrani || L[i] is KarakterEkrani); break; } g &= _gosterme; if (g == _gor && _basladi) return; _basladi = true; _gor = g; Uyut(!g);
        }
        void Uyut(bool u)
        {
            kamera.cullingMask = u ? 0 : ~0; _ben.Uyut(u); foreach (var e in _es.Values) e.k.Uyut(u || _bolum != null); LobiAracGoster(); if (_kopekO != null) _kopekO.SetActive(!u && KopekVar); _kipir = .2f;
        }
        public void Goster(bool gorunur) { _gosterme = gorunur; }

        bool KopekVar => _ben.Hazir && _ben.G.Eq != null && _ben.G.Eq.kopek && _arac == null && (_bolum == null || _bolum == "inv:aksesuar");
        void Kopek()
        {
            bool v = KopekVar; if (_kopekO == null) { if (!v) return; _kopekO = new GameObject("Kopek"); _kopekO.transform.SetParent(_ben.Yer, false); _kopek = _kopekO.AddComponent<KopekGorunum>(); _kopek.Yakin = true; _ = _kopek.Kur(); } if (_kopekO.activeSelf != v) _kopekO.SetActive(v); if (!v) return;
            bool tak = _bolum == null && _d.Kisi > 1; _kopekO.transform.localPosition = tak ? WebKoordinat.Nokta(-.85f, 0f, -1.3f) : WebKoordinat.Nokta(.84f, 0f, -.15f); _kopekO.transform.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(tak ? .5f : -.45f), 0f); if (_kopek.Hazir && _kopek.Klip != "Dog_Sit") _kopek.Oyna("Dog_Sit", 0f);
        }

        // ---------------------------------------------------------------- ILobiSahne
        public bool Yer(string gid, bool bas, out float x, out float y)
        {
            x = y = 0f; if (_bolum != null || !_gor || _o == null) return false; Transform t; bool arka = false; if (gid == _o.Ben) t = _ben.Yer; else if (_es.TryGetValue(gid, out var e)) { t = e.k.Yer; arka = e.arka; } else return false;
            var p = t.localPosition; _k = _d.KameraYeri(_v); _d.Yansit(_k, -p.x, _d.Boy * (bas ? 1.017 : arka ? .57 : .285), p.z, out x, out y); return true;
        }
        public void Tazele() { _yenile = true; }
        public void Dondur(float dx) { if (dx == 0f || Giriste(_ben)) return; _rot += dx * .012f; _bos = 0f; }
        public void Jest(string gid, int hareket) { LobiKisi k = null; if (_o != null && gid == _o.Ben) k = _ben; else if (_es.TryGetValue(gid ?? "", out var e)) k = e.k; if (k != null) JestYap(k, hareket); }
        void JestYap(LobiKisi k, int no) { if (Giriste(k) || !LobiKlipleri.Jest(no, out var ad, out float sure)) return; if (LobiKlipleri.Uygun(no, Kostum(k))) _ = k.Oyna(ad, sure); }
        static string Kostum(LobiKisi k) => k.G.Eq != null ? k.G.Eq[KarakterEq.Kostum] : "";
        /// <summary>Karaktere dokunma: o an hareket yoksa rastgele biri; Firavun ve Mumya kendi selamını verir.</summary>
        public void Dokun() { if (_bolum != null || _ben.Hareket != null || Giriste(_ben)) return; string ks = Kostum(_ben); if (LobiKlipleri.Uygun(LobiKlipleri.Firavun, ks)) JestYap(_ben, LobiKlipleri.Firavun); else if (LobiKlipleri.Uygun(LobiKlipleri.Mumya, ks)) JestYap(_ben, LobiKlipleri.Mumya); else { var d = LobiKlipleri.Dokunus[_r.Next(LobiKlipleri.Dokunus.Length)]; _ = _ben.Oyna(d.ad, d.sure); } }

        // ---------------------------------------------------------------- Fatih girişi
        void KendiGirisim() { var a = Is; if (a == null || !_ben.Hazir || a.Profil.Kademe != 100) return; var u = _y.Ust; if (_fk.Kendim(100, u is LobiEkrani && _bolum == null && _y.Yigin[_y.Yigin.Count - 1] is LobiEkrani)) { _rot = 0f; FatihBasla(_ben, true, a.Profil.Ad); } }
        void FatihBasla(LobiKisi k, bool ben, string ad) { if (Giriste(k)) return; _fatih.Add(new FatihGirisi(k, ben, _kok)); FatihSeridi.Goster(_y, ad); }
    }
}
