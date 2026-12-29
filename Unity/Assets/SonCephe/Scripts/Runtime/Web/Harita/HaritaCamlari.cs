using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Pencere camları (cam89.js; yalnız Karayel Adası'nda vardır). Cam mermiyi ve kişiyi durdurmaz: içinden geçilince, vurulunca, yanında bomba patlayınca kırılır.
    /// Ağ: Kirildi olayındaki numaralar sunucuya {k:'cam', L} ile gider; sunucunun {k:'cm', L} listesi AgKirik'a verilir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HaritaCamlari : MonoBehaviour
    {
        struct Cam { public float x, z, y0, y1, w; public bool eks; } struct Parca { public Vector3 p, h; public float a, b, da, db, s, t, yer; public bool yatik; }
        const float H = 16f, SagUz = 62f, KirikUz = 45f, Omur = 5f; const int NP = 90;
        /// <summary>Kendi kırdığımız cam: numara. Ağ kolu 60 ms'de en çok altısını yollar.</summary>
        public event Action<int> Kirildi;
        /// <summary>Ses için: camın yeri.</summary>
        public event Action<Vector3> Ses;
        Cam[] _c = Array.Empty<Cam>(); bool[] _k = Array.Empty<bool>(); readonly Dictionary<int, List<int>> _iz = new Dictionary<int, List<int>>(); HaritaDunyasi _d; OrnekListesi _sag, _kir, _prc; Mesh _m0, _m1, _m2; Vector3 _son = new Vector3(1e9f, 0, 0); bool _kirli = true; Camera _kam; readonly Parca[] _p = new Parca[NP]; int _pn; Unity.Mathematics.Random _r = new Unity.Mathematics.Random(89);
        public int Sayi => _c.Length;
        public bool KirikMi(int i) => _k[i];

        internal void Kur(HaritaDunyasi d)
        {
            _d = d; var L = d.Veri.L("cam"); var m = d.Malzemeler; if (L.Count == 0 || m == null || m.Al("cam") == null) { enabled = false; return; } _c = new Cam[L.Count]; _k = new bool[L.Count];
            for (int i = 0; i < _c.Length; i++) { var r = HaritaPaketi.Dizi(L[i]); _c[i] = new Cam { x = (float)r[0], z = (float)r[1], y0 = (float)r[2], y1 = (float)r[3], w = (float)r[4], eks = r[5] > 0 }; int h = Hucre(_c[i].x, _c[i].z); if (!_iz.TryGetValue(h, out var q)) _iz[h] = q = new List<int>(); q.Add(i); }
            _m0 = Kare(); _m1 = Kirik(); _m2 = Ucgen(); _sag = new OrnekListesi(_m0, m.Al("cam"), 420); _kir = new OrnekListesi(_m1, m.Al("cam_kirik"), 160); _prc = new OrnekListesi(_m2, m.Al("cam_kirik"), NP);
        }
        static int Hucre(float x, float z) => ((int)Mathf.Floor(x / H) + 2048) * 4096 + (int)Mathf.Floor(z / H) + 2048;
        static Mesh Kare() { var m = new Mesh { name = "cam", hideFlags = HideFlags.DontSave }; m.vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(.5f, .5f), new Vector3(-.5f, .5f) }; m.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }; m.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward }; m.colors32 = Beyaz(4); m.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m.UploadMeshData(true); return m; }
        static Mesh Ucgen() { var m = new Mesh { name = "cam_parca", hideFlags = HideFlags.DontSave }; m.vertices = new[] { new Vector3(-.5f, -.4f), new Vector3(.5f, -.3f), new Vector3(.05f, .55f) }; m.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward }; m.uv = new Vector2[3]; m.colors32 = Beyaz(3); m.triangles = new[] { 0, 1, 2 }; m.UploadMeshData(true); return m; }
        static Color32[] Beyaz(int n) { var c = new Color32[n]; for (int i = 0; i < n; i++) c[i] = new Color32(255, 255, 255, 255); return c; }
        // çerçevede kalan sivri kenarlar (kirikGeo; aynı tohum, aynı parçalar)
        static Mesh Kirik()
        {
            int t = 5; double R() { t = unchecked((t ^ (int)((uint)t >> 15)) * 0x2c1b3c6d + 0x6D2B79F5); return (uint)(t ^ (int)((uint)t >> 13)) / 4294967296.0; } var P = new List<Vector3>();
            for (int k = 0; k < 4; k++) { double c = Math.Cos(k * Math.PI / 2), s = Math.Sin(k * Math.PI / 2); for (int i = 0; i < 7; i++) { double a = -.5 + i / 7.0, b = -.5 + (i + 1) / 7.0 + .02, h = (.05 + R() * (k == 0 ? .2 : .14)) * (R() < .22 ? .3 : 1), m = a + (b - a) * (.2 + R() * .6) + (R() - .5) * .06; void Q(double u, double v) => P.Add(new Vector3((float)-(u * c - v * s), (float)(u * s + v * c), 0)); Q(a, -.5); Q(b, -.5); Q(m, -.5 + h); } }
            var g = new Mesh { name = "cam_kirik", hideFlags = HideFlags.DontSave }; var I = new int[P.Count]; var N = new Vector3[P.Count]; for (int i = 0; i < I.Length; i++) { I[i] = i; N[i] = Vector3.forward; } g.SetVertices(P); g.normals = N; g.uv = new Vector2[P.Count]; g.colors32 = Beyaz(P.Count); g.triangles = I; g.UploadMeshData(true); return g;
        }

        // camveri89.js keser: a → b doğrusu camı keser mi (0..1; yoksa -1)
        static double Keser(in Cam c, double ax, double ay, double az, double bx, double by, double bz, double pay) { double p = c.eks ? ax - c.x : az - c.z, q = c.eks ? bx - c.x : bz - c.z; if (p * q > 0 || p == q) return -1; double t = p / (p - q), y = ay + (by - ay) * t, u = c.eks ? az + (bz - az) * t - c.z : ax + (bx - ax) * t - c.x; return Math.Abs(u) <= c.w / 2 + pay && y >= c.y0 - pay && y <= c.y1 + pay ? t : -1; }

        /// <summary>Camı kırar. yon: geliş yönü (Unity, yatay); bizim: sunucuya bildirilecek.</summary>
        public void Kir(int i, Vector3 yon, bool bizim, float sert = 1f)
        {
            if ((uint)i >= (uint)_k.Length || _k[i]) return; _k[i] = true; _kirli = true; ref var c = ref _c[i]; var o = WebKoordinat.Nokta(c.x, (c.y0 + c.y1) / 2, c.z); if (bizim) Kirildi?.Invoke(i); float u = _kam != null ? Vector3.Distance(o, _kam.transform.position) : 1e9f; if (u < 90f) Ses?.Invoke(o); if (u > 60f) return;
            int n = Mathf.RoundToInt((u < 25f ? 26 : 12) * .6f); float h = c.y1 - c.y0;
            for (int k = 0; k < n; k++) { if (_pn >= NP) { Array.Copy(_p, 1, _p, 0, NP - 1); _pn--; } float v = (_r.NextFloat() - .5f) * c.w, ic = (_r.NextFloat() - .3f) * 1.6f * sert; _p[_pn++] = new Parca { p = WebKoordinat.Nokta(c.x + (c.eks ? 0 : v), c.y0 + _r.NextFloat() * h, c.z + (c.eks ? v : 0)), h = new Vector3(yon.x * ic * 1.5f + (_r.NextFloat() - .5f) * .9f, _r.NextFloat() * 1.1f, yon.z * ic * 1.5f + (_r.NextFloat() - .5f) * .9f), a = _r.NextFloat() * 6, b = _r.NextFloat() * 6, da = (_r.NextFloat() - .5f) * 14, db = (_r.NextFloat() - .5f) * 14, s = .05f + _r.NextFloat() * .16f, yer = _d.Zemin(new Vector3(o.x, c.y0 - .2f, o.z)) + .012f }; }
        }
        /// <summary>Merminin a → b yolundaki sağlam camları kırar.</summary>
        public void Mermi(Vector3 a, Vector3 b, bool bizim) { if (_c.Length == 0) return; var y = b - a; y.y = 0; float U = y.magnitude; if (U < 1e-4f) return; y /= U; for (float s = 0; ; s += H * .5f) { float t = Mathf.Min(s, U); var p = a + (b - a) * (t / U); for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) if (_iz.TryGetValue(Hucre(-p.x + i * 2f, p.z + j * 2f), out var L)) foreach (int k in L) if (!_k[k] && Keser(_c[k], -a.x, a.y, a.z, -(b.x + y.x * .035f), b.y, b.z + y.z * .035f, .035) >= 0) Kir(k, y, bizim); if (t >= U) break; } }
        /// <summary>Patlama: r yarıçapındaki (en çok 9 m) camlar kırılır.</summary>
        public void Patla(Vector3 o, float r, bool bizim) { float R = Mathf.Min(9f, r * .85f); foreach (int i in Yakin(o, R)) { var c = _c[i]; var q = WebKoordinat.Nokta(c.x, (c.y0 + c.y1) / 2, c.z) - o; if (q.magnitude < R) Kir(i, q.normalized, bizim, 2.2f); } }
        /// <summary>Kişinin iki karedeki konumu arasında cam varsa kırılır. ileri: biraz öteye de bakar (oyuncuda .3, tırmanırken .42, başkalarında .1).</summary>
        public void Gecis(Vector3 once, Vector3 simdi, bool bizim, float ileri) { if (_c.Length == 0) return; var y = simdi - once; y.y = 0; float d = y.magnitude; if (d <= .004f || d >= 3f) return; y /= d; var b = simdi + y * ileri; foreach (int i in Yakin(simdi, 2.5f)) if (!_k[i]) for (int h = 0; h < 3; h++) { float e = h == 0 ? .5f : h == 1 ? 1.05f : 1.5f; if (Keser(_c[i], -once.x, once.y + e, once.z, -b.x, simdi.y + e, b.z, .14) >= 0) { Kir(i, y, bizim, 1.3f); break; } } }
        /// <summary>Pencereden tırmanma yolunda sağlam cam var mı (önce kırılmalı).</summary>
        public bool Kapali(Vector3 a, Vector3 m, Vector3 b) { foreach (int i in Yakin(m, 3f)) if (!_k[i] && Keser(_c[i], -a.x, m.y + .42, a.z, -b.x, m.y + .42, b.z, .16) >= 0) return true; return false; }
        /// <summary>Sunucudan gelen kırık camlar; sifirla: yeni maç.</summary>
        public void AgKirik(IReadOnlyList<int> L, bool sifirla = false) { if (sifirla) { Array.Clear(_k, 0, _k.Length); _kirli = true; } if (L != null) for (int i = 0; i < L.Count; i++) Kir(L[i], Vector3.zero, false); }

        readonly List<int> _y = new List<int>();
        List<int> Yakin(Vector3 p, float r) { _y.Clear(); if (_c.Length == 0) return _y; float x = -p.x, z = p.z; int R = Mathf.CeilToInt(r / H); for (int a = -R; a <= R; a++) for (int b = -R; b <= R; b++) if (_iz.TryGetValue(Hucre(x + a * H, z + b * H), out var L)) foreach (int i in L) if ((_c[i].x - x) * (_c[i].x - x) + (_c[i].z - z) * (_c[i].z - z) <= r * r) _y.Add(i); return _y; }

        void LateUpdate()
        {
            if (_kam == null) { _kam = Camera.main; if (_kam == null) return; } var g = _kam.transform.position; float dt = Time.deltaTime;
            if (_kirli || (g - _son).sqrMagnitude > 16f)
            {
                _son = g; _kirli = false; _sag.Sifirla(); _kir.Sifirla(); foreach (int i in Yakin(g, SagUz)) { ref var c = ref _c[i]; var m = Matrix4x4.TRS(WebKoordinat.Nokta(c.x, (c.y0 + c.y1) / 2, c.z), c.eks ? Quaternion.Euler(0, -90, 0) : Quaternion.identity, new Vector3(c.w - .06f, c.y1 - c.y0 - .05f, 1)); if (!_k[i]) _sag.Ekle(m, Vector4.one); else if ((new Vector2(-c.x, c.z) - new Vector2(g.x, g.z)).sqrMagnitude < KirikUz * KirikUz) _kir.Ekle(m, Vector4.one); }
            }
            _prc.Sifirla(); for (int i = _pn - 1; i >= 0; i--)
            {
                ref var q = ref _p[i]; q.t += dt; if (q.t > Omur) { _p[i] = _p[--_pn]; continue; } if (q.p.y > q.yer) { q.h.y -= 9.8f * dt; q.p += q.h * dt; q.a += q.da * dt; q.b += q.db * dt; if (q.p.y <= q.yer) { q.p.y = q.yer; q.a = Mathf.PI / 2; q.yatik = true; } }
                float k = q.s * Mathf.Min(1f, (Omur - q.t) * 2f); _prc.Ekle(Matrix4x4.TRS(q.p, Quaternion.Euler(q.a * Mathf.Rad2Deg, q.yatik ? 0 : q.b * Mathf.Rad2Deg, q.yatik ? q.b * Mathf.Rad2Deg : 0), new Vector3(k, k, k)), Vector4.one);
            }
            var s = new Bounds(g, Vector3.one * 2f * SagUz); _sag.Ciz(s, gameObject.layer); _kir.Ciz(s, gameObject.layer); _prc.Ciz(s, gameObject.layer);
        }
        void OnDestroy() { if (_m0 != null) Destroy(_m0); if (_m1 != null) Destroy(_m1); if (_m2 != null) Destroy(_m2); }
    }
}
