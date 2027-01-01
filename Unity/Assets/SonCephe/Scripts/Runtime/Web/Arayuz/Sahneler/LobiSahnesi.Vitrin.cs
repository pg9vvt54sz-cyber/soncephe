using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Karakter;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Lobi sahnesinin vitrin yüzü (web/game.js gorunum, kutuGoster, bicakGoster; sayfalar.js BAKIS): envanterde denenen kıyafet, silah, desen, bıçak, bomba, sandık ve araç. Denemeler hesaba yazılmaz.</summary>
    public sealed partial class LobiSahnesi
    {
        string _bolum, _dSilah, _dDesenAd, _dDesen, _dBicak, _kutuId = "", _aracAd, _buyukAd; Dictionary<string, object> _dEq; OyuncuProfili _oyuncu; bool _yalniz, _bomba, _sis; KutuGorunum _kutu; Transform _buyuk; AracGorunum _arac; int _kutuS, _buyukS, _aracS; float _efT, _kistirma = -1f; bool _efHazir;

        /// <summary>Kendi karakterim: kuşanılan + denenen.</summary>
        void BenYaz()
        {
            var a = Is; if (a == null || KarakterKatalog.Hazir == null) { if (a != null) _ = KarakterKatalog.Yukle(); return; } string kar, silah, kod, eldiven, desen, tur; KarakterEq eq;
            if (_oyuncu != null)
            {
                OyuncuCoz(_oyuncu, out kar, out eq, out silah, out desen, out eldiven); tur = Ham(_oyuncu, "bm");
            }
            else
            {
                var s = a.Lobi.Secim; if (s == null) return; kar = s.Karakter; kod = s.Desen ?? ""; eq = KarakterEq.Coz(s.Kusam ?? "", KarakterKatalog.Hazir);
                if (_dEq != null) foreach (var y in KarakterEq.Sira) { string v = _dEq.TryGetValue(y, out var o) ? o as string ?? "" : "", e = a.Profil.Kusam.TryGetValue(y, out var k) ? k as string ?? "" : ""; if (v != e) eq[y] = v; } if (_dEq != null && _dEq.TryGetValue("kopek", out var kv) && kv is bool kb) eq.kopek = kb;
                silah = _dSilah ?? s.Silah; bool h = DesenVeri.Hazir; eldiven = _dDesenAd == "eldiven" ? _dDesen : h ? DesenVeri.Eldiven(kod) : ""; desen = _dDesenAd == silah ? _dDesen : h ? DesenVeri.Silah(kod, silah) : ""; tur = _dBicak;
            }
            KelebekHalka(silah == "M416" && desen == "M416.6"); _ben.Yaz(kar, eq, silah, desen, eldiven); _ben.Goster(_aracAd == null && !_yalniz); bool bc = _dBicak != null; _ben.Bicak(bc ? tur : null, bc ? _dDesenAd == "Bicak" ? _dDesen : DesenVeri.Hazir ? DesenVeri.BicakDeseni(a.Lobi.Secim.Desen ?? "") : "" : "");
            if (KarakterKatalog.Hazir.kisiler.TryGetValue(KarakterKatalog.Hazir.KarTemiz(kar), out var ks) && ks.boy > .5f && Math.Abs(_d.Boy - ks.boy) > .001) { _d.Boy = ks.boy; Duzen(true); _kipir = .2f; }
        }
        // elinde kelebekli silah olan karakterin çevresinde birkaç küçük kelebek (kelebek.js lobi)
        bool _halka; async void KelebekHalka(bool v) { if (_halka == v) return; _halka = v; if (!v) { EfektYonetici.KelebekHalkasiBirak(_ben.Yer); return; } await EfektYonetici.Hazirla(); if (this != null && _halka) EfektYonetici.KelebekHalkasi(_ben.Yer, EfektYonetici.Az ? 3 : 6, .52f, 1.02f, .034f); }
        /// <summary>Başka oyuncunun profilinden görünüşü.</summary>
        internal static void OyuncuCoz(OyuncuProfili p, out string kar, out KarakterEq eq, out string silah, out string desen, out string eldiven)
        {
            kar = p.Karakter; silah = string.IsNullOrEmpty(p.Silah) ? "M416" : p.Silah; eq = new KarakterEq(); if (p.Kusam != null) { foreach (var y in KarakterEq.Sira) if (p.Kusam.TryGetValue(y, out var v)) eq[y] = v as string; if (p.Kusam.TryGetValue("kopek", out var kp)) eq.kopek = !(kp is bool b) || b; }
            eldiven = Ham(p, "ed"); desen = p.Desenler != null && p.Desenler.TryGetValue(silah, out var ds) ? ds as string ?? "" : "";
        }
        static string Ham(OyuncuProfili p, string k) => p.Ham != null && p.Ham.TryGetValue(k, out var v) ? v as string ?? "" : "";

        // ---------------------------------------------------------------- IVitrinSahne
        public void Bakis(string bolum, bool sirt)
        {
            bool ac = bolum != null && _bolum == null; _bolum = bolum; _kistirma = -1f; if (ac && _arkaS == null) _arkaS = new SahneArkasi(kamera, "Arayuz/Lobi/tas_hangar");
            if (bolum == null) { VitrinBirak(); _oyuncu = null; _dEq = null; _dSilah = _dDesenAd = _dDesen = _dBicak = null; _yalniz = false; _rot = 0f; _rotH = float.NaN; Duzen(true); foreach (var e in _es.Values) { e.k.Goster(true); e.k.Uyut(!_gor); } LobiAracGoster(); _yenile = true; _kipir = .3f; return; }
            _hv = _d.Sayfa(bolum, sirt, out double yon); _rotH = (float)yon; if (ac) { _ben.Dur(0f); foreach (var e in _es.Values) e.k.Goster(false); foreach (var f in _fatih) f.Kapat(); LobiAracGoster(); } _yenile = true;
        }
        public void Cevir(float dx) { if (dx == 0f) return; _rotH = float.NaN; _rot += dx * .012f; }
        public void Yakin(float kat) { if (_bolum == null) return; if (kat <= 0f) { _hv.z = 1; _hv.odak = .5; _rotH = 0f; return; } _hv.z = Math.Max(.8, Math.Min(3.6, _hv.z * kat)); }
        public void Giy(Dictionary<string, object> eq) { _dEq = eq != null ? new Dictionary<string, object>(eq) : null; BenYaz(); }
        public void Silah(string ad) { _dSilah = ad; if (ad != null) { _dBicak = null; } BenYaz(); }
        public void Desen(string ad, string id)
        {
            _dDesenAd = ad; _dDesen = id ?? ""; _bomba = ad == "Bomba" || ad == "Sis"; _sis = ad == "Sis"; BenYaz(); Buyuk();
        }
        public void Bicak(string tur) { _dBicak = tur; BenYaz(); Buyuk(); }
        public void Oyuncu(OyuncuProfili p) { _oyuncu = p; BenYaz(); }

        /// <summary>Karakterin yanında yavaşça dönen büyük bıçak ya da bomba.</summary>
        async void Buyuk()
        {
            string ad = _bomba ? _sis ? "Sis" : "Bomba" : _dBicak != null ? "b:" + _dBicak : null, des = _bomba || _dDesenAd == "Bicak" ? _dDesen : "", kim = ad == null ? null : ad + ":" + des; if (kim == _buyukAd) return; _buyukAd = kim; int s = ++_buyukS; if (_buyuk != null) Destroy(_buyuk.gameObject); _buyuk = null; if (ad == null) return;
            var g = _bomba ? await EldeGorunum.Bomba(_sis, null, des) : await EldeGorunum.Bicak(_dBicak, null, des); if (g == null) return; if (this == null || s != _buyukS) { Destroy(g.gameObject); return; }
            var w = new GameObject("Buyuk").transform; var t = g.transform; t.SetParent(w, false); if (!ad.StartsWith("b:")) t.localRotation = Quaternion.identity; else t.localRotation = Quaternion.AngleAxis(-90f, Vector3.right); if (Sinir(g.gameObject, out var b)) t.position -= b.center; w.SetParent(_ben.Yer, false); w.localScale = Vector3.one * (ad.StartsWith("b:") ? 2.7f : 3.9f); w.localPosition = WebKoordinat.Nokta(-.55f, 1.25f, .3f); _buyuk = w;
        }
        internal static bool Sinir(GameObject g, out Bounds b) { b = default; bool v = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (r is ParticleSystemRenderer || r is TrailRenderer) continue; if (!v) { b = r.bounds; v = true; } else b.Encapsulate(r.bounds); } return v; }

        public async void Arac(string ad)
        {
            if (string.IsNullOrEmpty(ad)) ad = null; if (ad == _aracAd) return; _aracAd = ad; LobiAracGoster(); int s = ++_aracS; if (_arac != null) Destroy(_arac.gameObject); _arac = null; BenYaz(); if (ad == null) return; var a = await AracGorunum.Olustur(ad, null); if (a == null) { if (this != null && s == _aracS) { _aracAd = null; LobiAracGoster(); BenYaz(); } return; }   // modeli bu cihazda yok: karakter görünür kalır
            if (this == null || s != _aracS) { Destroy(a.gameObject); return; } _arac = a; a.Vitrin(); var t = a.transform; t.SetParent(_ben.Yer, false); t.localPosition = Vector3.zero; t.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(-.62f), 0f); t.localScale = Vector3.one * (a.Bilgi.tip == "motor" ? .82f : .5f);
        }

        public async void Kutu(string id, bool yalnizKutu)
        {
            id = id ?? ""; if (_yalniz != yalnizKutu) { _yalniz = yalnizKutu; _ben.Goster(_aracAd == null && !yalnizKutu); } if (id == _kutuId) return; _kutuId = id; int s = ++_kutuS; if (_kutu != null) Destroy(_kutu.gameObject); _kutu = null; if (id.Length == 0) return; if (!yalnizKutu) { _efHazir = false; EfektHazirla(id, s); }
            var k = await KutuGorunum.Olustur(id, null); if (k == null) return; if (this == null || s != _kutuS) { Destroy(k.gameObject); return; } _kutu = k; k.Vitrin = true; var t = k.transform; t.SetParent(_ben.Yer, false); t.localScale = Vector3.one * .6f; t.localPosition = WebKoordinat.Nokta(.74f, 0f, .3f); t.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(-.25f), 0f);
        }
        async void EfektHazirla(string id, int s) { await EfektYonetici.Hazirla(null, new[] { id }); if (this != null && s == _kutuS) { _efHazir = true; _efT = .4f; } }

        /// <summary>İki parmakla yakınlaştırma.</summary>
        void Kistir()
        {
#if ENABLE_INPUT_SYSTEM
            var t = UnityEngine.InputSystem.Touchscreen.current; if (_bolum == null || t == null) { _kistirma = -1f; return; } int n = 0; Vector2 a = default, b = default; foreach (var p in t.touches) if (p.press.isPressed) { if (n == 0) a = p.position.ReadValue(); else if (n == 1) b = p.position.ReadValue(); n++; }
            if (n != 2 || Mathf.Max(a.x, b.x) > Screen.width * .5f) { _kistirma = -1f; return; } float u = (a - b).magnitude; if (_kistirma > 1f && u > 1f) Yakin(Mathf.Clamp(u / _kistirma, .8f, 1.25f)); _kistirma = u;
#endif
        }
        void VitrinKare(float dt)
        {
            Kistir();
            if (_buyuk != null) _buyuk.localRotation *= Quaternion.AngleAxis(WebKoordinat.Yon(.9f * dt), Vector3.up);
            // seçili desenin öldürme efekti sandığın önünde yinelenir
            if (_efHazir && _kutuId.Length > 0 && !_yalniz && (_efT -= dt) <= 0f) { _efT = 3.2f; EfektYonetici.Oldurme(_ben.Yer.TransformPoint(WebKoordinat.Nokta(-.95f, .05f, .2f)), _kutuId); }
        }
        void VitrinBirak()
        {
            _kutuS++; _buyukS++; _aracS++; if (_kutu != null) Destroy(_kutu.gameObject); if (_buyuk != null) Destroy(_buyuk.gameObject); if (_arac != null) Destroy(_arac.gameObject); _kutu = null; _buyuk = null; _arac = null; _kutuId = ""; _buyukAd = _aracAd = null; _bomba = _sis = _efHazir = false; _halka = false; EfektYonetici.Temizle();
        }
    }
}
