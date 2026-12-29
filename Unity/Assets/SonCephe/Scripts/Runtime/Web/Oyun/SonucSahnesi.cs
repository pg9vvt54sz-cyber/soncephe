using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Arayuz.Sahneler;
using SonCephe.Web.Performans;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.Rendering;
using LobiKisi = SonCephe.Web.Arayuz.Sahneler.LobiKisi;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Maç sonu sayfasının 3B karakterleri (web/sonuc57.js sahneKur, yerles): SonucEkrani'nın "sonuc:" + gid kutuları. Her kart kendi saydam dokusuna çizilir; sayfa açıkken maçın sahnesi çizilmez.
    /// </summary>
    public sealed class SonucSahnesi : ISahneSaglayici
    {
        const string On = "sonuc:", Golge = "Malzeme/Lobi_Golge", Halka = "Malzeme/Surus_Nisan"; const float Boy = 1.8f, Goz = 2.3f, Gorus = 17f, KareSn = 1f / 31f, TumKare = 40f;
        sealed class Kart { public string kimlik; public int sira; public Transform kok; public Camera k; public SahneOrtami ortam; public LobiKisi kisi; public RenderTexture d; public Action yenile; public int en, boy, no, sayi; public bool ben; public Transform zemin, halka; public Mesh halkaAg; }
        readonly MacSahnesi S; readonly Dictionary<string, Kart> _l = new Dictionary<string, Kart>(4); Material _golge, _halka; Mesh _zemin; bool _bitti, _golgeAl, _halkaAl; float _t, _son; int _sira;
        /// <summary>Sayfa açık: maçın sahnesi durur.</summary>
        public bool Acik => _l.Count > 0;

        public SonucSahnesi(MacSahnesi s) { S = s; }

        public Texture Ac(string kimlik, int en, int boy, Action yenidenIste)
        {
            if (_bitti || kimlik == null || !kimlik.StartsWith(On, StringComparison.Ordinal) || en < 8 || boy < 8) return null; if (!_l.TryGetValue(kimlik, out var c)) { if (_l.Count == 0) { S.SahneDurdur(true); _t = 0f; Malzemeler(); } c = Kur(kimlik); if (c == null) return null; _l[kimlik] = c; }
            c.yenile = yenidenIste; if (c.d == null || c.en != en || c.boy != boy) { if (c.d != null) { c.k.targetTexture = null; c.d.Release(); UnityEngine.Object.Destroy(c.d); } c.en = en; c.boy = boy; c.d = new RenderTexture(en, boy, 24, RenderTextureFormat.ARGBHalf) { name = kimlik, hideFlags = HideFlags.DontSave, useMipMap = false }; c.k.targetTexture = c.d; Cerceve(c); c.k.enabled = true; } return c.d;
        }
        public void Kapat(string kimlik) { if (kimlik == null || !_l.TryGetValue(kimlik, out var c)) return; _l.Remove(kimlik); Sil(c); if (_l.Count == 0) { _sira = 0; if (!_bitti) S.SahneDurdur(false); } }

        async void Malzemeler()
        {
            try
            {
                if (!_golgeAl) { _golgeAl = true; var m = await Icerik.Al<Material>(Golge); if (m == null) _golgeAl = false; else if (_bitti) { Icerik.Birak<Material>(Golge); return; } else _golge = m; } if (!_halkaAl) { _halkaAl = true; var m = await Icerik.Al<Material>(Halka); if (m == null) _halkaAl = false; else if (_bitti) { Icerik.Birak<Material>(Halka); return; } else { _halka = new Material(m) { hideFlags = HideFlags.DontSave, renderQueue = 3050 }; _halka.SetFloat("_ZTest", (float)CompareFunction.LessEqual); } }
                if (_bitti) return; foreach (var c in _l.Values) Yer(c);
            }
            catch (Exception e) { Debug.LogException(e); }
        }

        Kart Kur(string kimlik)
        {
            var M = S.mac; var A = S.istemci; if (M == null || A == null) return null; string gid = kimlik.Substring(On.Length), kar, kusam, silah, desen; int no; bool ben = A.Hesap.Bilgi == null || gid.Length == 0 || gid == A.Hesap.Bilgi.Gid;
            if (ben) { var q = A.Lobi.Secim; var e = S.savas != null ? S.savas.oyuncuSavas.canta.Elde : null; kar = q.Karakter; kusam = q.Kusam; silah = !string.IsNullOrEmpty(e) && SilahVeri.Bul(e) != null ? e : q.Silah; desen = q.Desen; no = S.durum != null ? BenimNo(M) : 1; }
            else { var u = M.Uyeler.Find(x => x.Gid == gid); if (u == null) return null; kar = u.Karakter; kusam = u.Kusam; silah = u.Silah; desen = u.Desen; no = u.TakimNo; }
            if (SilahVeri.Bul(silah ?? "") == null) silah = "M416"; int i = _sira++; var kok = new GameObject("Sonuc_" + i).transform; kok.position = new Vector3(i * 40f, -900f, 0f); var ko = new GameObject("Kamera"); ko.transform.SetParent(kok, false); var k = ko.AddComponent<Camera>(); k.clearFlags = CameraClearFlags.SolidColor; k.backgroundColor = new Color(.06f, .07f, .075f, 0f); k.enabled = false; RenkYonetici.KameraHazirla(k);
            bool kaz = M.Sonuc != null && M.Sonuc.Kazandi; var h = new Vector3(0f, .9f, 0f); var o = new SahneOrtami(k, kok).Yarimkure(Rk(0xd6e0ec), Rk(0x4a4640), .85f).OdaIsigi().Dolgu(Rk(0xd8e6ff), .8f, new Vector3(-6f, 2.5f, 6f), h); o.Yon(Rk(0xfff6ea), 2.5f, new Vector3(3.4f, 5.4f, 7.2f), h, true); o.Yon(Rk(kaz ? 0xffc878 : 0xffc58a), kaz ? 2.6f : 2f, new Vector3(4.5f, 3.4f, -5.5f), h); o.Yon(Rk(kaz ? 0xe8ecf4 : 0x9fc0ea), 1.9f, new Vector3(-4.5f, 3.6f, -5.5f), h);
            var c = new Kart { kimlik = kimlik, sira = i, kok = kok, k = k, ortam = o, kisi = new LobiKisi(kok, "Kisi") }; c.kisi.Yaz(kar, kusam, silah, DesenVeri.Hazir ? DesenVeri.Silah(desen ?? "", silah) : "", DesenVeri.Hazir ? DesenVeri.Eldiven(desen ?? "") : ""); c.no = no; c.ben = ben; Yer(c); return c;
        }
        static int BenimNo(Mac m) { int s = 0; for (int no = 1; no <= 4; no++) { bool v = false; foreach (var u in m.Uyeler) if (u.No != m.Ben && u.TakimNo == no) v = true; if (!v) { s = no; break; } } foreach (var u in m.Uyeler) if (u.No == m.Ben && u.TakimNo > 0) return u.TakimNo; return Mathf.Max(1, s); }
        static Color Rk(int h) => new Color32((byte)(h >> 16), (byte)(h >> 8), (byte)h, 255);

        // yer gölgesi ve numara renginde halka
        void Yer(Kart c)
        {
            if (_golge != null && c.zemin == null)
            {
                if (_zemin == null) { _zemin = new Mesh { name = "SonucZemini", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-6f, 0f, -8f), new Vector3(-6f, 0f, 5f), new Vector3(6f, 0f, 5f), new Vector3(6f, 0f, -8f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, uv = new Vector2[4] }; _zemin.RecalculateBounds(); }
                c.zemin = Nesne(c, "Zemin", _zemin, _golge, true);
            }
            if (_halka == null || c.halka != null) return; const int N = 56; var v = new Vector3[N * 2]; var r = new Color[N * 2]; var t = new int[N * 6]; var tr = _l.Count > 1 || c.sira > 0 ? HaritaCizimi.TakimRengi(c.no) : new Renk(255, 206, 92, 255); var d = ((Color)new Color32(tr.r, tr.g, tr.b, 255)).linear; d.a = c.ben ? .95f : .6f;
            for (int i = 0; i < N; i++) { float a = i * 2f * Mathf.PI / N; var y = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); v[i * 2] = y * .47f; v[i * 2 + 1] = y * .53f; r[i * 2] = r[i * 2 + 1] = d; int j = (i + 1) % N, k = i * 6; t[k] = i * 2; t[k + 1] = i * 2 + 1; t[k + 2] = j * 2; t[k + 3] = j * 2; t[k + 4] = i * 2 + 1; t[k + 5] = j * 2 + 1; }
            c.halkaAg = new Mesh { name = "Halka", hideFlags = HideFlags.DontSave, vertices = v, colors = r, triangles = t }; c.halka = Nesne(c, "Halka", c.halkaAg, _halka, false); c.halka.localPosition = new Vector3(0f, .012f, 0f);
        }
        static Transform Nesne(Kart c, string ad, Mesh m, Material mt, bool golge) { var o = new GameObject(ad); o.transform.SetParent(c.kok, false); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = mt; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = golge; r.lightProbeUsage = LightProbeUsage.Off; return o.transform; }

        /// <summary>Düz bakan kamera; ayaklar kartın 15 birim üstünde kalsın diye görüntü kaydırılır (zemin yukarıdan görünür).</summary>
        void Cerceve(Kart c)
        {
            var y = ArayuzCizici.Al().Yonetici; float br = y != null && y.Boy > 1f ? Screen.height / y.Boy : 1f, H = Screen.height; int n = Mathf.Max(1, _l.Count); float pm = Mathf.Max(90f * br, Mathf.Min(c.boy - 19f * br, c.en * (n > 1 ? 2.05f : 3f))) / Boy, D = H / (2f * pm * Mathf.Tan(Gorus * .5f * Mathf.Deg2Rad)), yk = Mathf.Max(.3f, D - 6f), uz = D + 14f, alt = -15f * br / pm;
            c.k.transform.localPosition = new Vector3(0f, Goz, D); c.k.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); c.k.nearClipPlane = yk; c.k.farClipPlane = uz; c.k.fieldOfView = Gorus; c.k.aspect = (float)c.en / c.boy; float o = yk / D, x = c.en / (2f * pm); c.k.projectionMatrix = Matrix4x4.Frustum(-x * o, x * o, (alt - Goz) * o, (alt + c.boy / pm - Goz) * o, yk, uz);
            c.kisi.Yer.localRotation = Quaternion.Euler(0f, n > 1 ? (c.sira - (n - 1) / 2f) * .07f * Mathf.Rad2Deg : 0f, 0f);
        }

        /// <summary>Update'te: canlandırma. İlk 40 sn 31, sonra 15 kare/sn çizilir.</summary>
        public void Kare(float dt)
        {
            if (_l.Count == 0) return; _t += dt; _son += dt; bool ciz = _son >= (_t > TumKare ? .066f : KareSn) - .004f; if (ciz) _son = 0f; foreach (var c in _l.Values) { c.kisi.Kare(dt); c.k.enabled = ciz && c.d != null; if (c.sayi != _l.Count && c.d != null) { c.sayi = _l.Count; Cerceve(c); } if (c.d != null && !c.d.IsCreated()) c.d.Create(); }
        }
        public void SonKare(float dt) { foreach (var c in _l.Values) c.kisi.SonKare(dt); }

        void Sil(Kart c) { c.kisi.Kapat(); c.ortam.Kapat(); c.k.targetTexture = null; if (c.d != null) { c.d.Release(); UnityEngine.Object.Destroy(c.d); } if (c.halkaAg != null) UnityEngine.Object.Destroy(c.halkaAg); if (c.kok != null) UnityEngine.Object.Destroy(c.kok.gameObject); }
        public void Birak()
        {
            if (_bitti) return; _bitti = true; foreach (var c in _l.Values) Sil(c); _l.Clear(); if (_golge != null) Icerik.Birak<Material>(Golge); if (_halka != null) { UnityEngine.Object.Destroy(_halka); Icerik.Birak<Material>(Halka); } if (_zemin != null) UnityEngine.Object.Destroy(_zemin);
        }
    }
}
