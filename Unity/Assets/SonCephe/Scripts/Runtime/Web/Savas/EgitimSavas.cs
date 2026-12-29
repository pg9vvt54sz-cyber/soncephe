using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Hareket;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Eğitim Alanı'nın savaş kısmı (web/egitimui.js): hedef modelleri, mermi delikleri, ölmeyen hedef askerler, masalardaki silah ve malzeme, bitmeyen mermi, YENİLE. Hesap <see cref="Poligon"/>'dadır.
    /// Araçları sürüş kolu kurar; Yenile olayında onları da yerine koyar.
    /// </summary>
    public sealed class EgitimSavas
    {
        const int IZ = 90, IzK = 8; readonly SavasYonetici S; public readonly Poligon poligon = new Poligon(); Transform _kok; Material _demir, _kagit; readonly List<Mesh> _ag = new List<Mesh>(); readonly List<(Poligon.Hedef h, Transform kok, Transform ust)> _h = new List<(Poligon.Hedef, Transform, Transform)>();
        Mesh _iz; readonly Vector3[] _izV = new Vector3[IZ * (IzK + 1)]; int _izN; float _sn; bool _kapandi;
        public sealed class Kukla { public int sira; public SavasHedefi hedef; public Vector3 yer; public float yon; public UzakGovde govde; public readonly SilahTasiyici tasiyici = new SilahTasiyici(); }
        public readonly List<Kukla> Kuklalar = new List<Kukla>();
        /// <summary>YENİLE'ye basıldı: araçlar yerine döner (sürüş kolu dinler).</summary>
        public event Action Yenilendi;

        internal EgitimSavas(SavasYonetici s)
        {
            S = s; s.poligon = poligon; s.mermi.poligon = poligon; for (int i = 0; i < Poligon.Kuklalar.Length; i++) { var (y, a) = Poligon.Kuklalar[i]; var h = new SavasHedefi { no = 200 + i, ad = "Hedef asker", kukla = true, konum = y, yon = a }; SavasHedefi.Hepsi.Add(h); Kuklalar.Add(new Kukla { sira = i, hedef = h, yer = y, yon = a }); }
        }
        /// <summary>Kuklanın gövdesi (karakteri maç akışı kurar): AKM'li, ayakta, yönü sabit.</summary>
        public void KuklaBagla(int sira, UzakGovde g, Transform kok, Func<string, Transform> kemik, string karakter)
        {
            var k = Kuklalar[sira]; k.govde = g; k.tasiyici.Kur(karakter, kemik, g.animator != null ? g.animator.ik : null); k.tasiyici.Yaz(0, "AKM", "", "kirmizi"); k.tasiyici.Ele(0, true); k.hedef.Kur(kok, g.animator != null ? g.animator.Anim : null); k.hedef.gorunur = true; k.hedef.olcek = kok.lossyScale.y; g.el = ElHali.Silah; g.sinif = SilahSinifi.Taarruz;
        }

        internal async Task Hazirla()
        {
            _demir = await EfektAgi.MalzemeAl("HedefDemir"); _kagit = await EfektAgi.MalzemeAl("HedefKagit"); if (_kapandi) { MalzemeBirak(); return; } _kok = new GameObject("Hedefler").transform; _kok.SetParent(S.transform, false); if (_demir == null || _kagit == null) return;
            const int Tahta = 0x7a5a3a, Demir = 0x4a5258, Celik = 0xd9d4c4, Kirmizi = 0xc9352a; foreach (var h in poligon.Hedefler)
            {
                var k = new GameObject(h.tur).transform; k.SetParent(_kok, false); k.position = h.Yer; Transform ust = null; float e = (float)h.r, cy = (float)h.cy; if (h.tur == "daire")
                {
                    var g = new Kurucu(); g.Kutu(Tahta, 0f, cy, -.05f, e * 2.12f, e * 2.12f, .05f); foreach (int s in new[] { -1, 1 }) g.Kutu(Tahta, s * e * .8f, cy / 2f - .1f, -.11f, .07f, cy + e * .6f, .06f); Koy(g, k, _demir, true); var d = new Kurucu(); d.Daire(new Vector3(0f, cy, 0f), e, 40); Koy(d, k, _kagit, false);
                }
                else
                {
                    ust = new GameObject("ust").transform; ust.SetParent(k, false); var g = new Kurucu(); g.Kutu(Celik, 0f, 1.12f, 0f, .5f, .72f, .05f); g.Kutu(Kirmizi, 0f, 1.18f, .028f, .2f, .26f, .012f); g.Kure(Celik, new Vector3(0f, 1.64f, 0f), new Vector3(.14f, .14f, .056f)); g.Kutu(Celik, 0f, .62f, 0f, .34f, .3f, .05f); g.Kutu(Demir, 0f, .3f, 0f, .06f, .5f, .06f); Koy(g, ust, _demir, true);
                    var t = new Kurucu(); t.Kutu(Demir, 0f, .05f, 0f, .6f, .1f, .4f); Koy(t, k, _demir, true); if (h.tur == "kayan") { var r = new Kurucu(); r.Kutu(Demir, 0f, .03f, 0f, ((float)h.yari + .5f) * 2f, .05f, .12f); var rk = new GameObject("ray").transform; rk.SetParent(_kok, false); rk.position = new Vector3(-(float)h.x0, 0f, (float)h.z); Koy(r, rk, _demir, false); }
                }
                _h.Add((h, k, ust));
            }
            var U = new int[IZ * IzK * 3]; for (int i = 0, n = 0; i < IZ; i++) for (int j = 0; j < IzK; j++) { int o = i * (IzK + 1); U[n++] = o; U[n++] = o + 1 + (j + 1) % IzK; U[n++] = o + 1 + j; } var C = new Color[_izV.Length]; var N = new Vector3[_izV.Length]; for (int i = 0; i < C.Length; i++) { C[i] = new Color(.0037f, .0037f, .0037f); N[i] = Vector3.forward; }
            _iz = new Mesh { name = "MermiDelikleri", hideFlags = HideFlags.HideAndDontSave }; _iz.MarkDynamic(); _iz.vertices = _izV; _iz.normals = N; _iz.colors = C; _iz.triangles = U; _iz.bounds = new Bounds(new Vector3(0f, 1.5f, -60f), new Vector3(200f, 10f, 260f)); _ag.Add(_iz); Cizici("Delikler", _kok, _iz, _demir, false);
        }
        void Koy(Kurucu g, Transform k, Material m, bool golge) { var a = g.Ag(); _ag.Add(a); Cizici("g", k, a, m, golge); }
        static void Cizici(string ad, Transform k, Mesh a, Material m, bool golge) { var o = new GameObject(ad); o.transform.SetParent(k, false); o.AddComponent<MeshFilter>().sharedMesh = a; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = golge ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }

        /// <summary>Masalardaki silah, eklenti, koruma, ilaç ve mermi: alınca bitmez.</summary>
        internal void Masalar() { var L = Poligon.Masalar(); for (int i = 0; i < L.Count; i++) { var m = L[i]; bool mermi = SavasCantasi.MermiMi(m.tur); S.yer.Ekle("e" + i, m.tur, mermi ? m.tur == "m_Fuzeatar" ? 2 : 130 : 1, m.yer, "", true, m.yon); } }

        internal void Vuruldu(in Poligon.Vurus v, in Poligon.Sonuc r)
        {
            var h = v.h; if (h.tur != "daire") { SesCalar.Cal("carpma_metal", h.Yer, .5f, 1.6f, 120f); return; } if (_iz == null) return; int o = _izN++ % IZ * (IzK + 1); float q = .018f * (1f + (float)h.r * .5f); var c = new Vector3(-(float)(h.x + v.x), (float)v.y, (float)h.z + .006f); _izV[o] = c; for (int j = 0; j < IzK; j++) { float a = j * Mathf.PI * 2f / IzK; _izV[o + 1 + j] = c + new Vector3(-Mathf.Cos(a) * q, Mathf.Sin(a) * q, 0f); } _iz.vertices = _izV;
        }

        internal void Kare(float dt)
        {
            poligon.Kare(dt); for (int i = 0; i < _h.Count; i++) { var (h, k, u) = _h[i]; if (u == null) continue; if (h.tur == "kayan") k.position = h.Yer; if (h.yat > 0 || u.localRotation != Quaternion.identity) u.localRotation = Quaternion.Euler(-h.Aci, 0f, 0f); }
            for (int i = 0; i < Kuklalar.Count; i++) { var k = Kuklalar[i]; if (k.govde == null) continue; k.govde.Yaz(k.yer, k.yon, k.yon, 0f, "Rifle_Hold"); k.tasiyici.Kare(dt, -1f, 9f); }
            if ((_sn -= dt) > 0f) return; _sn = .5f; var o = S.oyuncuSavas; if (!o.sag) return; bool y = false; var M = o.canta.Mermi; for (int i = 0; i < M.Sayi; i++) { int n = Poligon.Yedek(M.Ad[i]); if (M.Deger[i].Yedek < n / 2f) { M.Deger[i].Yedek = n; y = true; } } if (y) S.CantaDegisti();
        }
        /// <summary>YENİLE: sayaç, delikler ve can sıfırlanır; araçlar yerine döner.</summary>
        public void Yenile() { poligon.Sifirla(); Array.Clear(_izV, 0, _izV.Length); if (_iz != null) _iz.vertices = _izV; _izN = 0; S.oyuncuSavas.can = 100f; if (Yenilendi != null) Yenilendi(); S.PoligonYaz(); S.Duyur("Sayaçlar sıfırlandı, araçlar yerine döndü", 1.6f); }
        internal void Kapat() { _kapandi = true; S.mermi.poligon = null; foreach (var k in Kuklalar) { k.tasiyici.Kapat(); SavasHedefi.Hepsi.Remove(k.hedef); } Kuklalar.Clear(); _h.Clear(); foreach (var a in _ag) if (a != null) UnityEngine.Object.Destroy(a); _ag.Clear(); MalzemeBirak(); if (_kok != null) UnityEngine.Object.Destroy(_kok.gameObject); }
        void MalzemeBirak() { if (_demir != null) Icerik.Birak<Material>("Efekt/HedefDemir"); if (_kagit != null) Icerik.Birak<Material>("Efekt/HedefKagit"); _demir = _kagit = null; }

        /// <summary>Köşe renkli küçük ağlar: kutu, küre, daire (web'in BoxGeometry, SphereGeometry, CircleGeometry karşılıkları).</summary>
        sealed class Kurucu
        {
            readonly List<Vector3> V = new List<Vector3>(), N = new List<Vector3>(); readonly List<Color> C = new List<Color>(); readonly List<Vector2> T = new List<Vector2>(); readonly List<int> U = new List<int>();
            static Color Renk(int r) => ((Color)new Color32((byte)(r >> 16), (byte)(r >> 8), (byte)r, 255)).linear;
            public void Kutu(int renk, float x, float y, float z, float w, float h, float d)
            {
                var c = Renk(renk); var y2 = new Vector3(w, h, d) * .5f; var o0 = new Vector3(x, y, z); for (int e = 0; e < 3; e++) for (int s = -1; s < 2; s += 2)
                    {
                        Vector3 n = default, a = default, b = default; n[e] = s; a[(e + 1) % 3] = 1f; b[(e + 2) % 3] = 1f; int o = V.Count; for (int j = 0; j < 4; j++) { V.Add(o0 + Vector3.Scale(n + a * (j == 1 || j == 2 ? 1f : -1f) + b * (j > 1 ? 1f : -1f), y2)); N.Add(n); C.Add(c); T.Add(default); }
                        if (s > 0) { U.Add(o); U.Add(o + 1); U.Add(o + 2); U.Add(o); U.Add(o + 2); U.Add(o + 3); } else { U.Add(o); U.Add(o + 2); U.Add(o + 1); U.Add(o); U.Add(o + 3); U.Add(o + 2); }
                    }
            }
            public void Kure(int renk, Vector3 m, Vector3 r)
            {
                const int A = 16, B = 12; var c = Renk(renk); int o = V.Count; for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { float t = Mathf.PI * j / B, p = Mathf.PI * 2f * i / A; var d = new Vector3(Mathf.Sin(t) * Mathf.Cos(p), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(p)); V.Add(m + Vector3.Scale(d, r)); N.Add(new Vector3(d.x / r.x, d.y / r.y, d.z / r.z).normalized); C.Add(c); T.Add(default); }
                for (int j = 0; j < B; j++) for (int i = 0; i < A; i++) { int q = o + j * (A + 1) + i; U.Add(q); U.Add(q + 1); U.Add(q + A + 2); U.Add(q); U.Add(q + A + 2); U.Add(q + A + 1); }
            }
            /// <summary>+Z'ye bakan daire; doku ortalı.</summary>
            public void Daire(Vector3 m, float r, int k)
            {
                int o = V.Count; V.Add(m); N.Add(Vector3.forward); C.Add(Color.white); T.Add(new Vector2(.5f, .5f)); for (int i = 0; i <= k; i++) { float a = Mathf.PI * 2f * i / k, x = Mathf.Cos(a), y = Mathf.Sin(a); V.Add(m + new Vector3(-x * r, y * r, 0f)); N.Add(Vector3.forward); C.Add(Color.white); T.Add(new Vector2(.5f + x * .5f, .5f + y * .5f)); if (i > 0) { U.Add(o); U.Add(o + i + 1); U.Add(o + i); } }
            }
            public Mesh Ag() { var m = new Mesh { name = "EgitimHedef", hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(V); m.SetNormals(N); m.SetColors(C); m.SetUVs(0, T); m.SetTriangles(U, 0); m.RecalculateBounds(); m.UploadMeshData(true); return m; }
        }
    }
}
