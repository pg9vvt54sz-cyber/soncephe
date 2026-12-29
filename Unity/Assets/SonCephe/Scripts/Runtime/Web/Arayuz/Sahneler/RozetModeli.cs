using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// 3B rütbe rozeti (web/rozet3b.js). Elmas, Taç, As ve Fatih resimden kurulur: resmin arkasında kalınlık katmanları, yüzeyinde dönüşe göre kayan ışık. Ötekiler metal modeldir; As Hakim'in kanatları ayrı parçadır ve çırpar.
    /// </summary>
    sealed class RozetModeli
    {
        static readonly string[] Ad = { "bronz", "gumus", "altin", "platin", "elmas", "tac", "as", "asusta", "ashakim", "fatih" }; static readonly int[] Resim = { -1, -1, -1, -1, 0, 1, 2, -1, -1, 3 };
        Transform _don; readonly Transform[] _kanat = new Transform[2]; Material _m; Mesh _ag; bool _donus, _bitti; float _t, _ek, _surdu; readonly List<string> _model = new List<string>(); string _doku, _mal;
        public Cubemap Kup; public SphericalHarmonicsL2 Isik;

        public static async Task<RozetModeli> Kur(Transform ust, int grup, bool donus) { if (grup < 0 || grup > 9) return null; var r = new RozetModeli { _donus = donus, _don = new GameObject("Rozet").transform }; r._don.SetParent(ust, false); r._don.localScale = Vector3.one * (donus ? .35f : 1f); if (await r.Yukle(grup)) return r; r.Kapat(); return null; }
        async Task<bool> Yukle(int g)
        {
            if (Resim[g] >= 0) return await Resimli(Resim[g]); Studyo(); if (!await Koy("Esya/Rozet_" + Ad[g], _don)) return false; if (g != 8) return true;
            for (int i = 0; i < 2; i++) { float y = i == 0 ? 1f : -1f; var d = new GameObject("Kanat").transform; d.SetParent(_don, false); d.localPosition = WebKoordinat.Nokta(-.27f * y, -.02f, -.11f); d.localScale = new Vector3(.9f * y, .9f, .9f); var e = new GameObject("Mil").transform; e.SetParent(d, false); _kanat[i] = e; if (!await Koy("Esya/Rozet_kanat", e)) return false; e.GetChild(0).localScale *= .5f; } return true;
        }
        async Task<bool> Koy(string ad, Transform ust) { var p = await Icerik.Al<GameObject>(ad); if (p == null) return false; _model.Add(ad); if (_bitti || ust == null) return false; var o = Object.Instantiate(p, ust, false); foreach (var r in o.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; } return true; }

        async Task<bool> Resimli(int no)
        {
            var t = await Icerik.Al<Texture2D>("Arayuz/Rutbe/rozet4"); if (t == null) return false; _doku = "Arayuz/Rutbe/rozet4"; var m = await Icerik.Al<Material>("Malzeme/Rozet_Resim"); if (m == null) return false; _mal = "Malzeme/Rozet_Resim"; if (_bitti || _don == null) return false; _m = new Material(m) { hideFlags = HideFlags.DontSave }; _m.SetTexture("_BaseMap", t);
            var P = new Vector3[40]; var U = new Vector2[40]; var C = new Color[40]; var I = new int[60]; float u0 = no % 2 * .5f, v0 = (1 - (no >> 1)) * .5f; for (int k = 0; k < 10; k++) for (int j = 0; j < 4; j++) { int n = k * 4 + j; float x = j == 1 || j == 2 ? 1f : 0f, y = j > 1 ? 1f : 0f; P[n] = new Vector3(1f - 2f * x, 2f * y - 1f, -(9 - k) * .012f); U[n] = new Vector2(u0 + x * .5f, v0 + y * .5f); C[n] = k < 9 ? Color.red : Color.black; }
            for (int k = 0; k < 10; k++) { int a = k * 6, b = k * 4; I[a] = b; I[a + 1] = b + 1; I[a + 2] = b + 2; I[a + 3] = b; I[a + 4] = b + 2; I[a + 5] = b + 3; } _ag = new Mesh { name = "Rozet", hideFlags = HideFlags.DontSave, vertices = P, uv = U, colors = C, triangles = I }; _ag.RecalculateBounds(); var o = new GameObject("Resim"); o.transform.SetParent(_don, false); o.AddComponent<MeshFilter>().sharedMesh = _ag; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = _m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; return true;
        }

        public void Cevir(float dx) { _ek += dx * .012f; _surdu = 1.6f; }
        static float Yumusak(float t) => t <= 0f ? 0f : t >= 1f ? 1f : 1f - (1f - t) * (1f - t) * (1f - t);
        public void Kare(float dt)
        {
            _t += dt; _surdu = Mathf.Max(0f, _surdu - dt); if (_surdu <= 0f) _ek *= Mathf.Exp(-dt * 2.2f); float y = (_donus ? (1f - Yumusak(_t / 1.5f)) * -Mathf.PI * 4f : 0f) + Mathf.Sin(_t * .75f) * .5f + _ek; y -= Mathf.Round(y / Mathf.PI) * Mathf.PI;   // arka yüz görünmez
            _don.localRotation = Quaternion.AngleAxis(Mathf.Sin(_t * .5f) * .05f * Mathf.Rad2Deg, Vector3.right) * Quaternion.Euler(0f, WebKoordinat.Yon(y), 0f); _don.localScale = Vector3.one * (_donus ? .35f + .65f * Yumusak(_t / .7f) : 1f); if (_m != null) _m.SetFloat("_Don", y);
            for (int i = 0; i < 2; i++) if (_kanat[i] != null) _kanat[i].localRotation = Quaternion.Euler(0f, 0f, -(.02f + Mathf.Sin(_t * 1.7f) * .05f) * Mathf.Rad2Deg);
        }
        public void Kapat() { if (_bitti) return; _bitti = true; if (_don != null) Object.Destroy(_don.gameObject); if (_m != null) Object.Destroy(_m); if (_ag != null) Object.Destroy(_ag); if (Kup != null) Object.Destroy(Kup); foreach (var a in _model) Icerik.Birak<GameObject>(a); if (_doku != null) Icerik.Birak<Texture2D>(_doku); if (_mal != null) Icerik.Birak<Material>(_mal); }

        // ---------------------------------------------------------------- stüdyo ışığı: metalin yansıttığı parlak paneller (rozet3b.js studyo)
        static readonly float[][] Panel = { new[] { 0f, 9f, 5f, 12f, 5f, 9f }, new[] { -9f, 3f, 5f, 3f, 11f, 7f }, new[] { 9f, 2f, 4f, 3f, 11f, 6f }, new[] { 0f, -8f, 5f, 10f, 2.5f, 1.6f }, new[] { 0f, 2f, 12f, 5f, 3f, 2.2f }, new[] { -4f, 6f, -9f, 8f, 3f, 5f } }; static readonly int[] PanelRenk = { 0xffffff, 0xfff0dc, 0xdfeaff, 0xffd9a8, 0xffffff, 0xbcd4ff };
        void Studyo()
        {
            const int B = 64; int n = Panel.Length; var M = new Vector3[n]; var N = new Vector3[n]; var X = new Vector3[n]; var Y = new Vector3[n]; var R = new Color[n]; for (int i = 0; i < n; i++) { var p = Panel[i]; M[i] = WebKoordinat.Nokta(p[0], p[1], p[2]); N[i] = -M[i].normalized; X[i] = Vector3.Cross(Vector3.up, N[i]).normalized; Y[i] = Vector3.Cross(N[i], X[i]); R[i] = LobiSahnesi.Rk(PanelRenk[i]).linear * p[5]; }
            Kup = new Cubemap(B, TextureFormat.RGBAHalf, true) { name = "RozetStudyosu", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Trilinear }; var gri = LobiSahnesi.Rk(0x565d68).linear; var c = new Color[B * B]; float top = 0f; var sh = new SphericalHarmonicsL2();
            for (int f = 0; f < 6; f++)
            {
                for (int j = 0; j < B; j++) for (int i = 0; i < B; i++)
                {
                    float a = (i + .5f) / B * 2f - 1f, b = (j + .5f) / B * 2f - 1f; var d = f == 0 ? new Vector3(1f, -b, -a) : f == 1 ? new Vector3(-1f, -b, a) : f == 2 ? new Vector3(a, 1f, b) : f == 3 ? new Vector3(a, -1f, -b) : f == 4 ? new Vector3(a, -b, 1f) : new Vector3(-a, -b, -1f); float u = d.magnitude, w = 1f / (u * u * u); d /= u; var r = gri; float en = 1e9f;
                    for (int k = 0; k < n; k++) { float q = Vector3.Dot(d, N[k]); if (Mathf.Abs(q) < 1e-4f) continue; float s = Vector3.Dot(M[k], N[k]) / q; if (s <= 0f || s >= en) continue; var h = d * s - M[k]; if (Mathf.Abs(Vector3.Dot(h, X[k])) > Panel[k][3] / 2f || Mathf.Abs(Vector3.Dot(h, Y[k])) > Panel[k][4] / 2f) continue; en = s; r = R[k]; }
                    r.a = 1f; c[j * B + i] = r; top += w; SahneOrtami.Yayili(ref sh, d, r * w);
                }
                Kup.SetPixels(c, (CubemapFace)f, 0);
            }
            Kup.Apply(true, true); Isik = sh * (4f / top);   // tek renkli ortamda sonuç o renk: Σ w·¼ = top/4
        }
    }
}
