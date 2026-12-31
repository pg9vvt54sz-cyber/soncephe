using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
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
    /// <summary>
    /// Profil garajı (web/profilsalon.js): önceden çizilmiş garaj resminin içinde gerçek 3B dört silah, üç araç ve oyuncunun karakteri. Kamera resmin kamerasıyla aynıdır; ölçüler GarajDuzen'dedir.
    /// Sayfa kapanınca bütün modeller ve dokular bırakılır. Lobiden uzakta durur, kendi kamerası ve ışığı vardır.
    /// </summary>
    [DefaultExecutionOrder(905)]
    public sealed class GarajSahnesi : MonoBehaviour, IGarajSahne
    {
        const float F = GarajDuzen.Odak; const int Ayna = 4;   // yansıyan nesnelerin katmanı (Unity'nin hazır "Water" katmanı)
        sealed class SY { public string r = "", ad = ""; public bool yok; public Transform t, d; public SilahGorunum w; public EldeGorunum b; public Transform golge; public Material hm; public float en, boy, y0, guc = .4f; public Vector4 hBoy; public string des = ""; public int s; }
        sealed class AY { public string ad = ""; public bool yok; public AracGorunum v; public Transform golge; public int s; }
        readonly SY[] _s = { new SY(), new SY(), new SY(), new SY() }; readonly AY[] _a = { new AY(), new AY(), new AY() }; readonly List<UnityEngine.Object> _at = new List<UnityEngine.Object>(); readonly List<string> _mal = new List<string>();
        Transform _kok; Camera _kam, _aynaKam; RenderTexture _aynaDoku; SahneOrtami _ortam; SahneArkasi _arka; LobiKisi _kisi; GarajDuzen _g; ArayuzYonetici _y; Oturum _o; OyuncuProfili _kim; Material _temasM, _silahM, _haleM, _yanM; bool _acik; int _no, _kirli; float _kartX, _kay, _ist, _rot, _rotOnce = 9f, _t, _sonK, _bak; string _sec = "", _bicak = ""; string[] _raf = new string[0], _arac = new string[0]; Texture2D _foto;
        static readonly int Renk = Shader.PropertyToID("_Renk"), Boy = Shader.PropertyToID("_Boy"), Pencere = Shader.PropertyToID("_Pencere"), Doku = Shader.PropertyToID("_BaseMap"), Taban = Shader.PropertyToID("_BaseColor"), Temas = Shader.PropertyToID("_Temas");

        void OnEnable() { SahneBaglari.Garaj = this; }
        void OnDisable() { if (ReferenceEquals(SahneBaglari.Garaj, this)) SahneBaglari.Garaj = null; }
        void OnDestroy() { Kapat(); if (_foto != null) Destroy(_foto); OnizlemeSahnesi.Sabit(FotoKimlik, null); }

        // tasarım noktasının h yüksekliğindeki yeri · bilinen uzaklıktaki yeri (web ekseni, kamera x=z=0)
        static Vector3 Yer(float X, float Y, float h = 0f) { float D = F * (GarajDuzen.Goz - h) / (Y - GarajDuzen.Cy); return new Vector3((X - GarajDuzen.Cx) / F * D, h, -D); }
        static Vector3 Nokta(float X, float Y, float D) => new Vector3((X - GarajDuzen.Cx) / F * D, GarajDuzen.Goz - (Y - GarajDuzen.Cy) / F * D, -D);

        // ---------------------------------------------------------------- aç, kapat
        public bool Hazir => _acik && _arka != null && _arka.Hazir && _kisi.Hazir; public string FotoKimlik => "garajfoto";

        public void Diz(string[] raf, string[] arac, string bicak, OyuncuProfili kim, float kartX)
        {
            _raf = raf ?? new string[0]; _arac = arac ?? new string[0]; _bicak = string.IsNullOrEmpty(bicak) ? "komando" : bicak; _kim = kim; _kartX = kartX; if (!_acik) Ac(); Olcul(); KisiYaz(); for (int i = 0; i < 4; i++) SilahKoy(i, i < _raf.Length ? _raf[i] ?? "" : ""); for (int i = 0; i < 3; i++) AracKoy(i, i < _arac.Length ? _arac[i] ?? "" : "");
        }

        void Ac()
        {
            _acik = true; _no++; _y = ArayuzCizici.Al().Yonetici; _o = _y.Baglam as Oturum; _kay = _ist = _rot = 0f; _sec = ""; _kirli = 20; SahneBaglari.BaskaSayisi++; _kok = new GameObject("Garaj").transform; _kok.SetParent(transform, false); _kok.position = new Vector3(500f, 0f, 0f);
            _kam = Kamera("GarajKamerasi", ~0); _kam.depth = 5f; RenkYonetici.KameraHazirla(_kam); _ortam = new SahneOrtami(_kam, _kok).Yarimkure(LobiSahnesi.Rk(0xdcebff), LobiSahnesi.Rk(0x7d756c), .9f).OdaIsigi().Dolgu(LobiSahnesi.Rk(0xd8e6ff), .8f, new Vector3(-5f, 2.2f, 4.5f), new Vector3(.8f, .8f, -1f));
            var h = new Vector3(1.5f, .5f, -1.9f); _ortam.Yon(LobiSahnesi.Rk(0xffe2b8), 3.6f, new Vector3(.8f, .5f, -.34f).normalized * 13f + h, h, true); _ortam.Yon(LobiSahnesi.Rk(0xfff6ea), 1.25f, new Vector3(2.6f, 3.4f, 6.5f), new Vector3(.4f, .8f, -1f)); _arka = new SahneArkasi(_kam, "Arayuz/Kart/garaj66"); _kisi = new LobiKisi(_kok, "Kisi"); _kisi.Degisti += () => { if (_kisi.G != null) Katman(_kisi.G.transform); Kir(14); }; _ = Zemin(_no);
        }
        Camera Kamera(string ad, int maske) { var o = new GameObject(ad); o.transform.SetParent(_kok, false); o.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); var k = o.AddComponent<Camera>(); k.nearClipPlane = .1f; k.farClipPlane = 14f; k.clearFlags = CameraClearFlags.SolidColor; k.backgroundColor = Color.clear; k.cullingMask = maske; return k; }
        async Task<Material> Mal(string ad) { var m = await Icerik.Al<Material>(ad); if (m != null) _mal.Add(ad); return m; }

        async Task Zemin(int no)
        {
            var der = await Mal("Malzeme/Garaj_Derinlik"); var gol = await Mal("Malzeme/Lobi_Golge"); _haleM = await Mal("Malzeme/Garaj_Hale"); var yan = EfektYonetici.Az ? null : await Mal("Malzeme/Garaj_Yansima"); if (no != _no || this == null || der == null || gol == null) { if (no != _no) foreach (var m in _mal) Icerik.Birak<Material>(m); if (no != _no) _mal.Clear(); return; }
            float cx = GarajDuzen.Cx, z1 = GarajDuzen.Rampa1, z2 = GarajDuzen.Rampa2, xa = (1005f - cx) / F * 8.85f, xc = (828f - cx) / F * 8.85f, xs = 3.32f, x4 = (1372f - cx) / F * 7.84f; var P = new List<Vector3>(); var I = new List<int>();
            void Dort(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { int n = P.Count; P.Add(WebKoordinat.Nokta(a)); P.Add(WebKoordinat.Nokta(b)); P.Add(WebKoordinat.Nokta(c)); P.Add(WebKoordinat.Nokta(d)); I.Add(n); I.Add(n + 2); I.Add(n + 1); I.Add(n); I.Add(n + 3); I.Add(n + 2); }
            void On(float x0, float x1, float z, float y0, float y1) => Dort(new Vector3(x0, y0, z), new Vector3(x1, y0, z), new Vector3(x1, y1, z), new Vector3(x0, y1, z)); void Ta(float x0, float x1, float za, float zb, float y) => Dort(new Vector3(x0, y, za), new Vector3(x1, y, za), new Vector3(x1, y, zb), new Vector3(x0, y, zb));
            Mesh Ag(string ad) { var m = new Mesh { name = ad, hideFlags = HideFlags.DontSave }; m.SetVertices(P); m.SetTriangles(I, 0); m.RecalculateNormals(); m.RecalculateBounds(); _at.Add(m); P.Clear(); I.Clear(); return m; }
            On(xa, xs, -8.85f, 0f, z2); On(xc, xa, -8.85f, 0f, .5f); On(x4, 9f, -7.84f, 0f, z1); Dort(new Vector3(x4, 0f, -7.84f), new Vector3(x4, 0f, -11.4f), new Vector3(x4, z1, -11.4f), new Vector3(x4, z1, -7.84f)); Ta(xa, xs, -8.85f, -11.4f, z2); Ta(x4, 9f, -7.84f, -11.4f, z1); Nesne("Rampa", Ag("Rampa"), der);
            Ta(-9f, 9f, -1.6f, -9.8f, 0f); Ta(xa, xs, -8.86f, -11.4f, z2 + .004f); Ta(x4, 9f, -7.85f, -11.4f, z1 + .004f); var gm = Kopya(gol); gm.SetColor(Taban, new Color(.0196f, .0275f, .047f, .54f)); Nesne("Golge", Ag("Golge"), gm).GetComponent<Renderer>().receiveShadows = true;
            var d = TemasDoku(); _temasM = Kopya(gol); _temasM.SetFloat(Temas, 1f); _temasM.SetColor(Taban, new Color(0f, 0f, 0f, .86f)); _temasM.SetTexture(Doku, d); _temasM.renderQueue = 2910; _silahM = Kopya(_temasM); _silahM.SetColor(Taban, new Color(0f, 0f, 0f, .5f));
            if (yan != null)
            {
                _aynaDoku = new RenderTexture(512, 164, 24, RenderTextureFormat.ARGB32) { name = "GarajYansima", useMipMap = false }; _aynaKam = Kamera("AynaKamerasi", 1 << Ayna); _aynaKam.targetTexture = _aynaDoku; _aynaKam.allowHDR = false; _aynaKam.allowMSAA = false; _aynaKam.enabled = false; var u = _aynaKam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = false; u.renderShadows = false; _ortam.EkKamera = _aynaKam; _aynaKam.transform.localPosition = new Vector3(0f, -GarajDuzen.Goz, 0f);
                Ta(-9f, 9f, -1.6f, -9.8f, .002f); _yanM = Kopya(yan); _yanM.SetTexture(Doku, _aynaDoku); Nesne("Yansima", Ag("Yansima"), _yanM);
            }
            for (int i = 0; i < 4; i++) { HaleKoy(i); SilahGolge(i); Yerles(i); } for (int i = 0; i < 3; i++) AracGolge(i); Olcul(); Kir(20);
        }
        Material Kopya(Material m) { var k = new Material(m) { hideFlags = HideFlags.DontSave }; _at.Add(k); return k; }
        GameObject Nesne(string ad, Mesh m, Material mal, Transform ust = null) { var o = new GameObject(ad); o.transform.SetParent(ust != null ? ust : _kok, false); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = mal; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return o; }
        Texture2D TemasDoku() { var c = new Color32[4096]; for (int i = 0; i < 4096; i++) { float a = Mathf.Abs((i % 64 - 31.5f) / 32f), b = Mathf.Abs(((i >> 6) - 31.5f) / 32f); c[i] = new Color32(0, 0, 0, (byte)(240f * K(a) * K(b))); } float K(float v) => Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Clamp01((v - .42f) / .56f), 1.3f)); var t = new Texture2D(64, 64, TextureFormat.RGBA32, true, true) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(c); t.Apply(true, true); _at.Add(t); return t; }

        public void Kapat()
        {
            if (!_acik) return; _acik = false; _no++; SahneBaglari.BaskaSayisi--; KareYonetici.LobiDuran = false; foreach (var s in _s) { SilahBirak(s); s.r = s.ad = ""; } foreach (var a in _a) { AracBirak(a); a.ad = ""; } _kisi.Kapat(); _arka.Kapat(); _ortam.Kapat(); if (_aynaDoku != null) { _aynaKam.targetTexture = null; _aynaDoku.Release(); Destroy(_aynaDoku); } _aynaDoku = null;
            foreach (var x in _at) if (x != null) Destroy(x); _at.Clear(); foreach (var m in _mal) Icerik.Birak<Material>(m); _mal.Clear(); _temasM = _silahM = _haleM = _yanM = null; Destroy(_kok.gameObject); _kok = null; _kim = null;
        }

        // ---------------------------------------------------------------- yerleşim ve kamera
        void Kir(int n = 6) { if (n > _kirli) _kirli = n; }
        void Olcul() { if (!_acik) return; _g = new GarajDuzen(_y.En, _y.Boy).Kart(_kartX); for (int i = 0; i < 4; i++) Yerles(i); var k = Yer(_g.KarakterX, GarajDuzen.KarY); _kisi.Yer.localPosition = WebKoordinat.Nokta(k); Kam(); Kir(8); }
        /// <summary>Resmin kamerası: görünen tasarım dikdörtgeni kadar kesilmiş, merkezden kayık görüş.</summary>
        void Kam()
        {
            float y = _g.YKaydir(_kay), n = _kam.nearClipPlane, q = n / F, l = (_g.X - GarajDuzen.Cx) * q, r = (_g.X + _g.En - GarajDuzen.Cx) * q, u = (GarajDuzen.Cy - y) * q, a = (GarajDuzen.Cy - y - _g.Boy) * q; _kam.transform.localPosition = new Vector3(0f, GarajDuzen.Goz, 0f); _kam.projectionMatrix = Matrix4x4.Frustum(l, r, a, u, n, _kam.farClipPlane);
            _arka.Kesim = new Vector4((_g.X - GarajDuzen.ResX) / GarajDuzen.ResEn, 1f - (y + _g.Boy - GarajDuzen.ResY) / GarajDuzen.ResBoy, _g.En / GarajDuzen.ResEn, _g.Boy / GarajDuzen.ResBoy); if (_aynaKam == null) return;
            float alt = y + _g.Boy - GarajDuzen.Cy; bool v = alt >= 60f; _yanAcik = v; if (!v) return; _aynaKam.projectionMatrix = Matrix4x4.Frustum(l, r, 0f, alt * q, n, _aynaKam.farClipPlane); _yanM.SetVector(Pencere, new Vector4(_g.X, y, _g.En, alt));
        }
        bool _yanAcik;
        void Yerles(int i)
        {
            var a = _s[i]; if (a.t == null || _g == null) return; var Y = GarajDuzen.Silahlar[i]; float k = _g.SilahKat; var p = Nokta(_g.SilahX(i, a.en), Y.Y, Y.Uzak); a.y0 = p.y; a.t.localPosition = WebKoordinat.Nokta(p); a.t.localScale = Vector3.one * k; if (a.golge == null) return;
            var g = Yer(Y.Gx + Y.Kay * _g.T, Y.Gy); float e = Mathf.Min(Y.Gen, a.en * 1.05f) * -g.z / F * k; g.y = .006f; a.golge.localPosition = WebKoordinat.Nokta(g); a.golge.localRotation = Quaternion.Euler(90f, 180f + WebKoordinat.Yon(.10f), 0f); a.golge.localScale = new Vector3(e, e * .17f, 1f);
        }

        void Update()
        {
            if (!_acik) return; float dt = Mathf.Min(Time.deltaTime, .1f); _t += dt; if (_g == null || (_bak -= dt) <= 0f) { _bak = .5f; var e = new GarajDuzen(_y.En, _y.Boy); if (_g == null || e.En != _g.En || e.Boy != _g.Boy || e.U != _g.U) Olcul(); if (_kim == null) KisiYaz(); }
            if (Mathf.Abs(_ist - _kay) > .3f) { _kay += (_ist - _kay) * Mathf.Min(1f, dt * 9f); Kam(); Kir(2); }
            for (int i = 0; i < 4; i++)
            {
                var a = _s[i]; if (a.t == null) continue; var Y = GarajDuzen.Silahlar[i]; var p = a.t.localPosition; p.y = a.y0 + Mathf.Sin(_t * .9f + i * 1.7f) * .0034f * Y.Uzak; a.t.localPosition = p; a.d.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(Y.Yon * (Mathf.PI / 2f - .2f) + Mathf.Sin(_t * .5f + i * 2.1f) * .05f), 0f);
                if (a.hm == null) continue; float h = _sec == "s" + i ? 1.7f : a.r.EndsWith("|") || a.r.IndexOf('|') < 0 ? .4f : .85f; if (Mathf.Abs(h - a.guc) > .004f) { a.guc += (h - a.guc) * Mathf.Min(1f, dt * 6f); var b = a.hm.GetVector(Boy); b.w = a.guc; a.hm.SetVector(Boy, b); }
            }
            _kisi.Yer.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(_rot), 0f); _kisi.Kare(dt); if (Mathf.Abs(_rot - _rotOnce) > 1e-3f) { _rotOnce = _rot; Kir(2); } if ((_sonK += dt) > 2.5f) { _sonK = 0f; Kir(1); }
        }
        void LateUpdate()
        {
            if (!_acik) return; float dt = Mathf.Min(Time.deltaTime, .1f); _kisi.SonKare(dt); _arka.Yerlestir(_kam); KareYonetici.LobiDuran = _kirli <= 0;
            // yansıma yalnız sahne değişince, iki karede bir yenilenir
            if (_aynaKam != null) _aynaKam.enabled = _yanAcik && _kirli > 0 && (_kirli == 1 || (Time.frameCount & 1) == 0); if (_kirli > 0) _kirli--;
        }

        static void Katman(Transform t) { t.gameObject.layer = Ayna; for (int i = 0; i < t.childCount; i++) Katman(t.GetChild(i)); }

        // ---------------------------------------------------------------- karakter
        void KisiYaz()
        {
            var k = KarakterKatalog.Hazir; if (k == null || !DesenVeri.Hazir) { _ = KarakterKatalog.Yukle(); _ = DesenVeri.Yukle(); return; }
            if (_kim != null) { LobiSahnesi.OyuncuCoz(_kim, out var kar, out var eq, out var sil, out var des, out var eld); _kisi.Yaz(kar, eq, sil, des, eld); return; }
            var a = _o != null ? _o.Istemci : null; var s = a != null ? a.Lobi.Secim : null; if (s != null) _kisi.Yaz(s.Karakter, s.Kusam, s.Silah, DesenVeri.Silah(s.Desen, s.Silah), DesenVeri.Eldiven(s.Desen));
        }

        // ---------------------------------------------------------------- silahlar
        void SilahBirak(SY a) { a.s++; if (a.t != null) Destroy(a.t.gameObject); if (a.golge != null) Destroy(a.golge.gameObject); if (a.hm != null) Destroy(a.hm); a.t = a.d = a.golge = null; a.w = null; a.b = null; a.hm = null; a.yok = false; a.en = a.boy = 0f; }
        async void SilahKoy(int i, string r)
        {
            var a = _s[i]; string k = r.Length == 0 ? "" : r.StartsWith("Bicak") ? r + "|" + _bicak : r; if (a.r == k) return; int n = r.IndexOf('|'); string ad = n < 0 ? r : r.Substring(0, n), des = n < 0 ? "" : r.Substring(n + 1); bool bic = ad == "Bicak"; if (a.w != null && a.ad == ad && !bic) { a.r = k; _ = a.w.DesenKoy(des); HaleRenk(a, des); Kir(14); return; }
            SilahBirak(a); a.r = k; a.ad = ad; Kir(); if (ad.Length == 0) return; int s = a.s; await SilahVeri.Yukle(); await DesenVeri.Yukle(); if (s != a.s) return; if (!bic && SilahVeri.Bul(ad) == null) { a.r = a.ad = ""; return; }
            SilahGorunum w = null; EldeGorunum b = null; if (bic) b = await EldeGorunum.Bicak(_bicak, null, des); else w = await SilahGorunum.Olustur(ad, null, des); var o = bic ? b != null ? b.gameObject : null : w != null ? w.gameObject : null; if (o == null) { if (s == a.s) a.yok = true; return; } if (s != a.s || this == null) { Destroy(o); return; }
            Bounds q; if (bic) { if (!LobiSahnesi.Sinir(o, out q)) { Destroy(o); return; } } else q = w.Bilgi.kutu; var Y = GarajDuzen.Silahlar[i]; float L = q.size.z, H = q.size.y, en = Mathf.Min(Y.En * Mathf.Clamp(L / .9f, .84f, 1.12f) * 1.06f, Y.En * L * 2.05f), ol = Mathf.Min(en * Y.Uzak / (F * L), Y.En * .42f * Y.Uzak / (F * H));
            a.w = w; a.b = b; a.t = new GameObject("Silah" + i).transform; a.t.SetParent(_kok, false); a.t.localRotation = Quaternion.Euler(0f, 0f, -Y.Egim); a.d = new GameObject("Don").transform; a.d.SetParent(a.t, false); a.d.localScale = Vector3.one * ol; o.transform.SetParent(a.d, false); o.transform.localPosition = -q.center; foreach (var x in o.GetComponentsInChildren<Renderer>(true)) { x.shadowCastingMode = ShadowCastingMode.Off; x.receiveShadows = false; } Katman(a.t);
            a.en = L * ol * F / Y.Uzak; a.boy = H * ol * F / Y.Uzak + a.en * Mathf.Abs(Mathf.Sin(Y.Egim * Mathf.Deg2Rad)) * .8f; a.hBoy = new Vector4(L * ol * .57f, Mathf.Max(H * ol * .6f, L * ol * .16f), .026f * Y.Uzak / 4f, des.Length > 0 ? .85f : .4f); a.des = des; a.guc = a.hBoy.w; HaleKoy(i); SilahGolge(i); Yerles(i); Kir(14);
        }
        void SilahGolge(int i) { var a = _s[i]; if (a.t == null || a.golge != null || _silahM == null || GarajDuzen.Silahlar[i].Gen <= 0f) return; a.golge = Nesne("SilahGolge", Yassi, _silahM).transform; }
        void HaleKoy(int i) { var a = _s[i]; if (a.t == null || a.hm != null || _haleM == null) return; a.hm = new Material(_haleM) { hideFlags = HideFlags.DontSave }; a.hm.SetVector(Boy, a.hBoy); HaleRenk(a, a.des); Nesne("Hale", HaleAgi, a.hm, a.t); }
        // desenin en canlı rengi; standart silahta sönük altın
        static void HaleRenk(SY a, string des)
        {
            a.des = des; if (a.hm == null) return; var c = new Color(.91f, .788f, .541f); var d = DesenVeri.Bul(des); float en = -1f; if (d != null && d.renk != null) foreach (var x in d.renk) { Hsl(x, out _, out float s, out float l); float v = s * (1f - Mathf.Abs(l - .55f)); if (v > en) { en = v; c = x; } } Hsl(c, out float h0, out float s0, out float l0); a.hm.SetVector(Renk, HslRenk(h0, Mathf.Min(1f, s0 * 1.15f), Mathf.Clamp(l0, .5f, .66f)));
        }
        static void Hsl(Color c, out float h, out float s, out float l) { float a = Mathf.Max(c.r, c.g, c.b), b = Mathf.Min(c.r, c.g, c.b), d = a - b; l = (a + b) / 2f; h = s = 0f; if (d < 1e-5f) return; s = l <= .5f ? d / (a + b) : d / (2f - a - b); h = a == c.r ? (c.g - c.b) / d + (c.g < c.b ? 6f : 0f) : a == c.g ? (c.b - c.r) / d + 2f : (c.r - c.g) / d + 4f; h /= 6f; }
        static Color HslRenk(float h, float s, float l) { float q = l <= .5f ? l * (1f + s) : l + s - l * s, p = 2f * l - q; float K(float t) { t = Mathf.Repeat(t, 1f); return t < 1f / 6f ? p + (q - p) * 6f * t : t < .5f ? q : t < 2f / 3f ? p + (q - p) * 6f * (2f / 3f - t) : p; } return new Color(K(h + 1f / 3f), K(h), K(h - 1f / 3f)); }

        Mesh _yassi, _haleAg;
        /// <summary>Ortası sıfırda 1×1 kare (−z'ye bakar).</summary>
        Mesh Yassi { get { if (_yassi != null) return _yassi; _yassi = new Mesh { name = "Yassi", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; _yassi.RecalculateBounds(); _at.Add(_yassi); return _yassi; } }
        Mesh HaleAgi
        {
            get
            {
                if (_haleAg != null) return _haleAg; const int N = 26; var P = new List<Vector4>(); var Q = new List<Vector4>(); var I = new List<int>(); void Yay(float a0, float a1, float r, float kal, float hiz) { int b = P.Count; for (int i = 0; i <= N; i++) for (int s = -1; s < 2; s += 2) { P.Add(new Vector4(a0 + (a1 - a0) * i / N, s, (float)i / N, 0f)); Q.Add(new Vector4(r, kal, hiz, 0f)); } for (int i = 0; i < N; i++) { int k = b + i * 2; I.AddRange(new[] { k, k + 1, k + 2, k + 2, k + 1, k + 3 }); } }
                Yay(2.35f, 3.95f, 1f, .85f, .5f); Yay(4.95f, 6f, .98f, .85f, .62f); Yay(3.95f, 4.75f, .8f, .5f, .8f); Yay(.75f, 1.35f, .95f, .4f, .45f); long t = 7; float Rs() { t = t * 16807 % 2147483647; return t / 2147483647f; }
                for (int i = 0; i < 16; i++) { int b = P.Count; float ac = Rs() * 6.283f, r = .72f + Rs() * .5f, f = Rs(), w = .5f + Rs(); for (int k = 0; k < 4; k++) { P.Add(new Vector4(ac, k == 0 || k == 3 ? -1f : 1f, k < 2 ? -1f : 1f, 1f)); Q.Add(new Vector4(r, w, .15f + f * .3f, f)); } I.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 }); }
                _haleAg = new Mesh { name = "Hale", hideFlags = HideFlags.DontSave }; _haleAg.SetVertices(new Vector3[P.Count]); _haleAg.SetUVs(0, P); _haleAg.SetUVs(1, Q); _haleAg.SetTriangles(I, 0); _haleAg.bounds = new Bounds(Vector3.zero, Vector3.one * 4f); _at.Add(_haleAg); return _haleAg;
            }
        }

        // ---------------------------------------------------------------- araçlar
        void AracBirak(AY a) { a.s++; if (a.v != null) Destroy(a.v.gameObject); if (a.golge != null) Destroy(a.golge.gameObject); a.v = null; a.golge = null; a.yok = false; }
        async void AracKoy(int i, string ad)
        {
            var a = _a[i]; if (a.ad == ad) return; AracBirak(a); a.ad = ad; Kir(); if (ad.Length == 0) return; int s = a.s; var v = await AracGorunum.Olustur(ad, null); if (v == null) { if (s == a.s) a.yok = true; return; } if (s != a.s || this == null) { Destroy(v.gameObject); return; }
            a.v = v; v.Vitrin(); var Y = GarajDuzen.Araclar[i]; var b = v.Bilgi; var p = Yer(Y.X, Y.Y, Y.H); float D = -p.z, en = b.boy * Mathf.Abs(Mathf.Sin(Y.Don)) + b.en * Mathf.Abs(Mathf.Cos(Y.Don)), ol = Mathf.Min(Mathf.Min(Y.En * D / (F * en), Y.Boy * D / (F * b.yuk)), b.tip == "motor" ? Y.Motor : 9f); var t = v.transform; t.SetParent(_kok, false); t.localScale = Vector3.one * ol; t.localPosition = WebKoordinat.Nokta(p); t.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(Y.Don), 0f);
            foreach (var r in v.GetComponentsInChildren<Renderer>(true)) r.receiveShadows = false; if (i == 0) Katman(t); AracGolge(i); Kir(14);
        }
        void AracGolge(int i) { var a = _a[i]; if (a.v == null || a.golge != null || _temasM == null) return; var Y = GarajDuzen.Araclar[i]; var p = Yer(Y.X, Y.Y, Y.H); p.y += .008f; float ol = a.v.transform.localScale.x; a.golge = Nesne("AracGolge", Yassi, _temasM).transform; a.golge.localPosition = WebKoordinat.Nokta(p); a.golge.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(Y.Don), 0f) * Quaternion.Euler(90f, 0f, 0f); a.golge.localScale = new Vector3(a.v.Bilgi.en * ol * 1.42f, a.v.Bilgi.boy * ol * 1.2f, 1f); }

        // ---------------------------------------------------------------- dokunma
        public void Sec(char tur, int i) { if (!_acik) return; _sec = tur == '\0' ? "" : tur.ToString() + i; _ist = GarajDuzen.SecimKaymasi(tur, i); }
        public void Cevir(float dx) { _rot += dx * .012f; }
        bool Alan(char t, int i, out Rect r, out bool yok)
        {
            r = default; yok = false; if (_g == null) return false; if (t == 's')
            {
                var a = _s[i]; if (a.r.Length == 0) return false; yok = a.yok; var Y = GarajDuzen.Silahlar[i]; float k = _g.SilahKat, w = (a.en > 0f ? a.en : Y.En * .8f) * k * _g.U, h = Mathf.Max(44f, (a.boy > 0f ? a.boy : 90f) * k * _g.U), x = (_g.SilahX(i, a.en) - _g.X) * _g.U, y = (Y.Y - _g.YKaydir(_kay)) * _g.U; r = new Rect(x - w / 2f, y - h / 2f, w, h); return true;
            }
            var c = _a[i]; if (c.ad.Length == 0) return false; yok = c.yok; var A = GarajDuzen.Araclar[i]; if (c.v == null || !LobiSahnesi.Sinir(c.v.gameObject, out var b)) { r = new Rect((A.X - A.En / 2f - _g.X) * _g.U, (A.Y - A.Boy - _g.YKaydir(_kay)) * _g.U, A.En * _g.U, A.Boy * _g.U); return true; }
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f; for (int n = 0; n < 8; n++) { var p = _kam.WorldToViewportPoint(new Vector3((n & 1) > 0 ? b.max.x : b.min.x, (n & 2) > 0 ? b.max.y : b.min.y, (n & 4) > 0 ? b.max.z : b.min.z)); float x = p.x * _y.En, y = (1f - p.y) * _y.Boy; x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
            float px = (x1 - x0) * .07f, py = (y1 - y0) * .08f; r = new Rect(x0 + px, y0 + py, x1 - x0 - 2f * px, y1 - y0 - 2f * py); return true;
        }
        public bool Dokun(float x, float y, out char tur, out int i, out bool yok)
        {
            tur = '\0'; i = 0; yok = false; if (!_acik) return false; float en = 1e9f; for (int j = 0; j < 7; j++) { char t = j < 4 ? 's' : 'a'; int n = j < 4 ? j : j - 4; if (!Alan(t, n, out var r, out bool k) || x < r.x - 6f || x > r.xMax + 6f || y < r.y - 6f || y > r.yMax + 6f) continue; float m = new Vector2((x - r.center.x) / r.width, (y - r.center.y) / r.height).magnitude + (t == 'a' ? .15f : 0f); if (m < en) { en = m; tur = t; i = n; yok = k; } } return tur != '\0';
        }
        public bool Kafa(out float x, out float y) { x = y = 0f; if (!Hazir || _g == null) return false; float h = 1.8f; if (KarakterKatalog.Hazir.kisiler.TryGetValue(_kisi.G.Karakter, out var k) && k.boy > .5f) h = k.boy; _g.Kafa(h, _kay, out x, out y); return true; }

        // ---------------------------------------------------------------- fotoğraf
        public async Task<byte[]> Foto(string ad, string alt)
        {
            if (!Hazir) return null; int w = Screen.width, h = Screen.height; float k = Mathf.Min(1f, 1920f / Mathf.Max(w, h)); w = Mathf.RoundToInt(w * k); h = Mathf.RoundToInt(h * k); var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32); Texture2D t = null; byte[] b;
            try
            {
                var pr = _kam.projectionMatrix; _kam.targetTexture = rt; _kam.projectionMatrix = pr; try { _kam.Render(); } finally { _kam.targetTexture = null; _kam.projectionMatrix = pr; }
                FotoYazi.Ciz(rt, ad, alt); var e = RenderTexture.active; RenderTexture.active = rt; t = new Texture2D(w, h, TextureFormat.RGB24, false) { name = "GarajFoto", hideFlags = HideFlags.DontSave }; t.ReadPixels(new Rect(0, 0, w, h), 0, 0); b = ImageConversion.EncodeArrayToJPG(t.GetRawTextureData(), t.graphicsFormat, (uint)w, (uint)h, 0, 92); t.Apply(false, true); RenderTexture.active = e;
            }
            finally { RenderTexture.ReleaseTemporary(rt); }
            if (_foto != null) Destroy(_foto); _foto = t; OnizlemeSahnesi.Sabit(FotoKimlik, t); await Task.Yield(); return b;
        }
        public bool Paylas(byte[] jpg, string dosyaAdi) => Paylasim.Resim(jpg, dosyaAdi);
    }
}
