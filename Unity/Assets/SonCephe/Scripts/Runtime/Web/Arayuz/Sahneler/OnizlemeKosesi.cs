using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Tek bir 3B önizleme (web/rpsahne.js, rozet3b.js): kendi köşesi, kamerası, ışığı ve dokusu. Uzunluklar ve açılar web ölçüsündedir.</summary>
    sealed class OnizlemeKosesi
    {
        /// <summary>Gösterilen model: kamera orta yüksekliği, görünen boy ve en, başlangıç dönüşü, eğim, kendiliğinden dönme hızı.</summary>
        sealed class Model { public Transform don; public float cy, boy = 1f, en = 1f, ox, yaw, p = .05f, otom; public bool yer; public Action<float> kare, son; public Action birak; }
        const float Fov = 20f; static readonly float Tg = Mathf.Tan(Fov * Mathf.Deg2Rad / 2f);
        // giysi önizlemesinde bakılan yer: orta yükseklik, görünen boy, yön
        static readonly Dictionary<string, Vector3> Bak = new Dictionary<string, Vector3> { ["tac"] = new Vector3(1.66f, .62f, .35f), ["kask"] = new Vector3(1.62f, .72f, .4f), ["maske"] = new Vector3(1.60f, .62f, .2f), ["gozluk"] = new Vector3(1.62f, .55f, .2f), ["canta"] = new Vector3(1.22f, 1.15f, 2.75f), ["kanat"] = new Vector3(1.22f, 1.62f, 2.75f), ["aksesuar"] = new Vector3(.95f, .8f, .6f), ["eldiven"] = new Vector3(1.15f, 1f, -.35f), ["tum"] = new Vector3(.94f, 1.98f, .25f) };
        static readonly string[] Bos = { "kostum", "tac", "kask", "maske", "gozluk", "canta", "aksesuar", "kanat" };

        public int KapanmaKare = -1; readonly Transform _kok; readonly Camera _kam; readonly SahneOrtami _ortam; readonly bool _rozet; readonly Action _olmadi; readonly Oturum _o; readonly Transform _kelebek; readonly List<UnityEngine.Object> _at = new List<UnityEngine.Object>(); readonly List<string> _mal = new List<string>();
        RenderTexture _hdr, _cik; Material _ton; Model _n; RozetModeli _r; GameObject _yer; bool _bitti, _cizildi, _kbVar; int _w, _h; float _y, _p, _z = 1f, _zh = 1f, _bos = 9f, _son = 1f, _t;

        public OnizlemeKosesi(Transform ust, string kimlik, Vector3 yer, Action olmadi, Oturum o)
        {
            _olmadi = olmadi; _o = o; _rozet = kimlik.StartsWith("rutbe:", StringComparison.Ordinal); _kok = new GameObject("Onizleme_" + kimlik).transform; _kok.SetParent(ust, false); _kok.position = yer; var k = new GameObject("Kamera"); k.transform.SetParent(_kok, false); _kam = k.AddComponent<Camera>(); _kam.enabled = false; _kam.clearFlags = CameraClearFlags.SolidColor; _kam.backgroundColor = Color.clear; _kam.allowHDR = true; _kam.fieldOfView = _rozet ? 24f : Fov;
            var u = _kam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = false; u.renderShadows = !_rozet; _ortam = new SahneOrtami(_kam, _kok); _kelebek = new GameObject("KelebekYeri").transform; _kelebek.SetParent(_kok, false);
            if (_rozet) { _ortam.Yon(LobiSahnesi.Rk(0xfff3df), 1.6f, new Vector3(-3f, 5f, 6f), Vector3.zero); _kam.transform.localPosition = new Vector3(0f, 0f, 6.1f); _kam.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); _kam.nearClipPlane = .1f; _kam.farClipPlane = 40f; }
            else
            {
                bool sade = kimlik.StartsWith("sade:", StringComparison.Ordinal); // mağaza: pembe yerine doğal ışık
                _ortam.Yarimkure(LobiSahnesi.Rk(sade ? 0xf4f9ff : 0xfff0fa), LobiSahnesi.Rk(sade ? 0x4a5a70 : 0x6a4a78), .95f).OdaIsigi().Dolgu(LobiSahnesi.Rk(sade ? 0xe6f2ff : 0xffe3f2), .8f, new Vector3(-5f, 1.5f, 5f), Vector3.zero); _ortam.Yon(LobiSahnesi.Rk(0xfff1ea), 3.1f, new Vector3(3.2f, 5f, 6f), Vector3.zero, true); _ortam.Yon(LobiSahnesi.Rk(sade ? 0x8fd0ff : 0xff9fd6), 2.2f, new Vector3(-5f, 3.4f, -4f), Vector3.zero); _ortam.Yon(LobiSahnesi.Rk(sade ? 0xbfe0ff : 0xc9b6ff), 1.9f, new Vector3(5f, 3f, -4.5f), Vector3.zero);
            }
            _ = Hazirla(kimlik);
        }

        async Task<Material> Mal(string ad) { var m = await Icerik.Al<Material>(ad); if (m != null) { if (_bitti) { Icerik.Birak<Material>(ad); return null; } _mal.Add(ad); } return m; }
        async Task Hazirla(string kimlik)
        {
            bool ol = false, sade = kimlik.StartsWith("sade:", StringComparison.Ordinal); try
            {
                var tm = await Mal("Malzeme/Onizleme_Ton"); if (_bitti) return; if (tm != null)
                {
                    _ton = new Material(tm) { hideFlags = HideFlags.DontSave }; _at.Add(_ton);
                    if (_rozet) { var P = kimlik.Split(':'); int.TryParse(P[1], out int g); _r = await RozetModeli.Kur(_kok, g, P.Length > 2 && P[2] == "giris"); if (_bitti) { if (_r != null) _r.Kapat(); return; } if (_r != null) { _ortam.Studyo(null, default); ol = true; } }
                    else
                    {
                        _n = kimlik.StartsWith("odul:", StringComparison.Ordinal) || sade ? await Odul(kimlik.Substring(5)) : await Kahraman(); if (_bitti) { ModelBirak(); return; } if (_n != null) { ol = true; _y = _n.yaw; _p = _n.p; if (_n.yer) await YerKoy(); await EfektYonetici.Hazirla(); if (_bitti) return; if (!sade) Kelebekler(); }
                    }
                }
            }
            catch (Exception e) { Debug.LogError("[SonCephe] önizleme " + kimlik + ": " + e); }
            if (!ol && !_bitti) _olmadi();
        }

        // ---------------------------------------------------------------- modeller
        Oturum O => _o; static Vector3 W(float x, float y, float z) => WebKoordinat.Nokta(x, y, z);
        KarakterEq BenEq(KarakterKatalog k) { var s = O != null && O.Istemci != null ? O.Istemci.Lobi.Secim : null; var e = new KarakterEq(KarakterEq.Coz(s != null ? s.Kusam ?? "" : "", k)); e["kostum"] = e["tac"] = e["kanat"] = ""; return e; }
        static void Set(KarakterEq e) { foreach (var y in Bos) e[y] = ""; e["kostum"] = "kralice"; e["tac"] = "kelebek"; }
        LobiKisi Kisi(Transform ust, Model n) { var k = new LobiKisi(ust, "Kisi"); n.kare += k.Kare; n.son += k.SonKare; n.birak += k.Kapat; return k; }
        async Task<bool> Veri() { var k = await KarakterKatalog.Yukle(); await SilahVeri.Yukle(); await DesenVeri.Yukle(); return k != null && !_bitti; }
        Transform Kap(string ad = "Model") { var t = new GameObject(ad).transform; t.SetParent(_kok, false); return t; }

        // karşılama: Pembe Kraliçe setini giyen karakter, elinde M416; arkada araba (düşük grafikte araba yoktur)
        async Task<Model> Kahraman()
        {
            if (!await Veri()) return null; var n = new Model { cy = 1f, boy = 2.42f, p = .1f, yer = true, yaw = .16f, ox = -.62f }; var e = new KarakterEq(); Set(e); var k = Kisi(_kok, n); k.Yaz("Elif", e, "M416", "M416.6", ""); n.don = k.Yer; float t = 0f;
            n.kare += d => { t += d; float g = Mathf.Sin(t * .8f); k.Yer.localPosition = W(-.62f + .012f * g, 0f, 1.75f); k.Yer.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(_y), 0f) * Quaternion.Euler(0f, 0f, -.006f * g * Mathf.Rad2Deg); };
            if (EfektYonetici.Az) return n; var v = await AracGorunum.Olustur("PembeCabrio", _kok); if (v == null) return n; if (_bitti) { UnityEngine.Object.Destroy(v.gameObject); return n; } v.Vitrin(); v.transform.localPosition = W(1.35f, 0f, -2.3f); v.transform.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(-.92f), 0f); n.ox = .62f; return n;
        }

        // hazır bir nesneyi ortalar, boyunu ölçer
        Model Nesne(Transform kap, GameObject o, float yaw, float p, float otom)
        {
            if (!LobiSahnesi.Sinir(o, out var b)) return null; o.transform.position -= b.center - kap.position; return new Model { don = kap, boy = b.size.y * 1.12f, en = Mathf.Max(b.size.x, b.size.z) * 1.12f, yaw = yaw, p = p, otom = otom };
        }
        async Task<Model> Odul(string haklar)
        {
            if (!await Veri()) return null; string k = haklar.Substring(haklar.LastIndexOf(',') + 1); var L = k.Split('.'); if (L.Length < 2) return null; string a = L[1], b = L.Length > 2 ? L[2] : "", ds = k.Substring(2); switch (L[0])
            {
                case "o": case "d": { var t = Kap(); var g = await SilahGorunum.Olustur(L[0] == "o" ? a : "M416", t, L[0] == "o" ? ds : a); return g == null || _bitti ? null : Nesne(t, g.gameObject, Mathf.PI / 2f, .04f, .35f); }
                case "k": { var t = Kap(); var g = await KutuGorunum.Olustur(ds, t); if (g != null) g.Vitrin = true; return g == null || _bitti ? null : Nesne(t, g.gameObject, .5f, .22f, .3f); }
                case "b": { var t = Kap(); var g = await EldeGorunum.Bicak(a, t, ""); return g == null || _bitti ? null : Nesne(t, g.gameObject, .4f, .05f, .5f); }
                case "a": { var t = Kap(); var g = await AracGorunum.Olustur(a, t); if (g == null || _bitti) return null; g.Vitrin(); return new Model { don = t, cy = g.Bilgi.yuk * .46f, boy = g.Bilgi.yuk * 1.25f, en = g.Bilgi.boy * .92f, yaw = -.75f, p = .16f, yer = true, otom = .18f }; }
                case "y" when a == "parasut":
                {
                    var t = Kap(); var o = new GameObject("Parasut"); o.transform.SetParent(t, false); var g = o.AddComponent<ParasutGorunum>(); if (!await g.Kur(b) || _bitti) return null; g.Acil(); for (int i = 0; i < 60; i++) g.Guncelle(1f / 30f); if (!LobiSahnesi.Sinir(o, out var q)) return null;
                    return new Model { don = t, cy = q.center.y - _kok.position.y, boy = q.size.y * 1.1f, en = q.size.x * 1.08f, yaw = .3f, p = -.22f, otom = .2f, kare = d => g.Guncelle(d) };
                }
                case "y": case "e": case "j": return Giysi(L[0], a, b);
                default: return null;
            }
        }
        // giysi, eldiven ya da dans: oyuncunun karakterinde denenir; kostüm ve dans Elif'te gösterilir
        Model Giysi(string h, string a, string b)
        {
            bool dans = h == "j", eld = h == "e"; var e = BenEq(KarakterKatalog.Hazir); if (dans) Set(e); else if (!eld) { if (a == "set") foreach (var y in new[] { "ust", "pantolon", "ayakkabi", "eldiven" }) e[y] = b; else e[a] = b; if (a == "tac" || a == "kostum") e["kask"] = e["maske"] = e["gozluk"] = ""; if (a == "kostum") e["canta"] = e["aksesuar"] = ""; if (a == "kanat") e["canta"] = ""; }
            var s = O != null && O.Istemci != null ? O.Istemci.Lobi.Secim : null; string kod = s != null ? s.Desen : ""; var B = Bak[eld ? "eldiven" : Bak.ContainsKey(a) && !dans ? a : "tum"]; var n = new Model { cy = B.x, boy = B.y, en = B.y * .6f, yaw = B.z, yer = true, p = .04f }; var k = Kisi(_kok, n); n.don = k.Yer;
            k.Yaz(dans || a == "kostum" || s == null || string.IsNullOrEmpty(s.Karakter) ? "Elif" : s.Karakter, e, eld ? "M416" : null, eld ? DesenVeri.Silah(kod, "M416") : "", eld ? a : DesenVeri.Eldiven(kod)); if (!dans) return n;
            n.boy = 2.3f; n.en = 1.9f; n.yaw = 0f; float bek = .8f; bool ist = false; n.kare += d => { if (!k.Hazir || k.Hareket != null || ist || (bek += d) <= .8f) return; bek = 0f; ist = true; Dans(); }; async void Dans() { await k.Oyna("Dans_Kelebek"); ist = false; } return n;
        }

        async Task YerKoy()
        {
            var m = await Mal("Malzeme/Lobi_Golge"); if (m == null || _bitti) return; var k = new Material(m) { hideFlags = HideFlags.DontSave }; k.SetColor("_BaseColor", new Color(0f, 0f, 0f, .42f)); _at.Add(k); _yer = new GameObject("Zemin"); _yer.transform.SetParent(_kok, false); _yer.transform.localPosition = new Vector3(-9f, 0f, -6f); _yer.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); _yer.transform.localScale = new Vector3(18f, 12f, 1f); _yer.AddComponent<MeshFilter>().sharedMesh = SahneArkasi.Kare; var r = _yer.AddComponent<MeshRenderer>(); r.sharedMaterial = k; r.shadowCastingMode = ShadowCastingMode.Off;
        }
        void Kelebekler() { float g = _n.yer ? _n.boy * .42f : Mathf.Max(_n.boy, _n.en) * .5f; _kelebek.localPosition = W(_n.ox * .4f, _n.yer ? _n.cy - _n.boy * .12f : -g * .15f, 0f); EfektYonetici.KelebekHalkasi(_kelebek, EfektYonetici.Az ? 4 : 9, g, 0f, g * .085f); _kbVar = true; }

        // ---------------------------------------------------------------- görüntü
        public Texture Boyut(int en, int boy)
        {
            float k = Mathf.Min(1f, (EfektYonetici.Az ? 800f : 1440f) / Mathf.Max(en, boy)); en = Mathf.Max(8, Mathf.RoundToInt(en * k)); boy = Mathf.Max(8, Mathf.RoundToInt(boy * k)); if (_cik != null && en == _w && boy == _h) return _cik; DokuBirak(); _w = en; _h = boy; var u = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            _hdr = new RenderTexture(en, boy, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "OnizlemeHdr", antiAliasing = u != null ? Mathf.Max(1, u.msaaSampleCount) : 1, hideFlags = HideFlags.DontSave }; _cik = new RenderTexture(en, boy, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "Onizleme", hideFlags = HideFlags.DontSave }; _cik.Create(); var e = RenderTexture.active; RenderTexture.active = _cik; GL.Clear(false, true, Color.clear); RenderTexture.active = e; _kam.targetTexture = _hdr; _kam.aspect = (float)en / boy; _cizildi = false; _son = 1f; return _cik;
        }
        void DokuBirak() { _kam.targetTexture = null; if (_hdr != null) { _hdr.Release(); UnityEngine.Object.Destroy(_hdr); } if (_cik != null) { _cik.Release(); UnityEngine.Object.Destroy(_cik); } _hdr = _cik = null; }

        public void Cevir(float dx, float dy) { _bos = 0f; if (_r != null) { _r.Cevir(dx); return; } _y += dx * .011f; _p = Mathf.Clamp(_p + dy * .006f, -.45f, 1.15f); }
        public void Yakin(float f) { _zh = Mathf.Clamp(_zh * f, .7f, 4f); _bos = 0f; }

        public void Kare(float dt)
        {
            _t += dt; _bos += dt; _z += (_zh - _z) * Mathf.Min(1f, dt * 10f); if (_r != null) { _r.Kare(dt); return; } if (_n == null) return;
            if (_n.otom != 0f && _bos > 2.5f) _y += _n.otom * dt; if (_n.don != null) _n.don.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(_y), 0f); _n.kare?.Invoke(dt);
        }
        public void SonKare(float dt)
        {
            if (_cizildi && _ton != null && _hdr != null && _hdr.IsCreated()) { Ton(); _cizildi = false; }
            _kam.enabled = false; if (_hdr == null || _ton == null || _n == null && _r == null) return; if (_n != null) { _n.son?.Invoke(dt); KameraKur(); }
            // boştayken saniyede 31 kare; dokunurken ve yakınlaşırken her kare
            _son += dt; bool hiz = _bos < 1.2f || Mathf.Abs(_z - _zh) > .004f; if (_r != null ? EfektYonetici.Az && _son < 1f / 32f : !hiz && _son < 1f / 31f - .004f) return; _son = 0f; _kam.enabled = _cizildi = true;
        }
        void Ton()
        {
            float[] S = null; float poz = 1.05f, ust = 1f; if (!_rozet) { poz = 1.15f * RenkYonetici.Parlaklik; RenkYonetici.Sec(RenkYonetici.RenkStili, true, false, 5, out var st, out _); var m = TonEgrisi.M[(int)st]; if (m != null) { S = new float[12]; for (int i = 0; i < 12; i++) S[i] = (float)m[i]; ust = (float)m[12]; } }
            _ton.SetFloat("_Poz", poz); _ton.SetFloat("_Ust", ust); for (int i = 0; i < 3; i++) _ton.SetVector(i == 0 ? "_S0" : i == 1 ? "_S1" : "_S2", S == null ? new Vector4(i == 0 ? 1f : 0f, i == 1 ? 1f : 0f, i == 2 ? 1f : 0f, 0f) : new Vector4(S[i], S[3 + i], S[6 + i], S[9 + i])); var e = RenderTexture.active; Graphics.Blit(_hdr, _cik, _ton, 0); RenderTexture.active = e;
        }
        void KameraKur()
        {
            float o = (float)_w / _h, D = Mathf.Max(_n.boy, _n.en / o) / (_z * 2f * Tg); var m = new Vector3(_n.ox * (1f - Mathf.Clamp01(_z - 1f)), _n.cy, 0f); var t = _kam.transform; t.localPosition = WebKoordinat.Nokta(m + new Vector3(0f, Mathf.Sin(_p) * D, Mathf.Cos(_p) * D)); t.localRotation = Quaternion.LookRotation(WebKoordinat.Nokta(m) - t.localPosition, Vector3.up); _kam.nearClipPlane = Mathf.Max(.02f, D * .12f); _kam.farClipPlane = D * 3f + 16f;
        }

        void ModelBirak() { if (_kbVar) EfektYonetici.KelebekHalkasiBirak(_kelebek); _kbVar = false; if (_n != null) _n.birak?.Invoke(); _n = null; if (_r != null) _r.Kapat(); _r = null; }
        public void Kapat() { if (_bitti) return; _bitti = true; ModelBirak(); _kam.enabled = false; DokuBirak(); _ortam.Kapat(); foreach (var x in _at) if (x != null) UnityEngine.Object.Destroy(x); foreach (var m in _mal) Icerik.Birak<Material>(m); _mal.Clear(); UnityEngine.Object.Destroy(_kok.gameObject); }
    }
}
