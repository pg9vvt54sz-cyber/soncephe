using System;
using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Yanan yıkıntı ve enkazların ateşi, dumanı ve gece lambalarının ışık halkası (siperciz52.js dumanKur, cogSec; harabeciz126.js dumanSec): parçacıklar gölgelendiricide kendi yükselir, işlemci yalnız hangi yangının yakında olduğunu seçer.
    /// </summary>
    internal sealed class DumanAkisi
    {
        const int Nd = 9, Na = 7, Enk = 15; readonly int _katman; readonly Mesh _kare; readonly OrnekListesi _harabe, _enkaz, _hale; readonly Material _mh, _me, _ml; readonly Vector4[] _ates, _enkazYer; readonly int[] _enkazTip; readonly Vector4[] _lamba, _tunelLamba; readonly List<Vector2> _sira = new List<Vector2>(); float _gorus;
        static readonly float[][] Nokta = { new[] { 0, 1.5f, .1f, .62f, 1.4f, -1.55f }, new[] { -.35f, 1.45f, -1.7f }, new[] { 0, .9f, -1.6f } };
        /// <param name="v">harita_*_nesne paketi: ates [x,y,z,s], enkaz [tip,x,z,yön,y], lamba [x,y,z] (web).</param>
        internal DumanAkisi(HaritaMalzemeleri m, float[] ates, float[] enkaz, float[] lamba, float[] tunelLamba, int katman)
        {
            _katman = katman; _kare = new Mesh { name = "duman", hideFlags = HideFlags.DontSave }; _kare.vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }; _kare.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) }; _kare.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }; _kare.triangles = new[] { 0, 2, 1, 0, 3, 2 }; _kare.UploadMeshData(true);
            _mh = m.Al("duman_harabe"); _me = m.Al("duman_enkaz"); _ml = m.Al("hale"); _ates = Dort(ates); _enkazYer = new Vector4[enkaz.Length / 5]; _enkazTip = new int[_enkazYer.Length]; for (int i = 0; i < _enkazYer.Length; i++) { _enkazTip[i] = (int)enkaz[i * 5]; _enkazYer[i] = new Vector4(enkaz[i * 5 + 1], enkaz[i * 5 + 4], enkaz[i * 5 + 2], enkaz[i * 5 + 3]); }
            _lamba = Dort(lamba); _tunelLamba = Dort(tunelLamba); _harabe = new OrnekListesi(_kare, _mh, 8 * (Nd + Na)); _enkaz = new OrnekListesi(_kare, _me, Mathf.Max(1, _enkazYer.Length * Enk)); _hale = new OrnekListesi(_kare, _ml, 48);
        }
        static Vector4[] Dort(float[] a) { var o = new Vector4[a.Length / 4]; for (int i = 0; i < o.Length; i++) o[i] = new Vector4(a[i * 4], a[i * 4 + 1], a[i * 4 + 2], a[i * 4 + 3]); return o; }

        /// <summary>Kamera web koordinatında; saniyede birkaç kez.</summary>
        internal void Planla(float x, float z, float gorus, bool gizli, bool icerde)
        {
            _harabe.Sifirla(); _enkaz.Sifirla(); _hale.Sifirla();
            if (!gizli)
            {
                Sirala(_ates, x, z, Mathf.Min(gorus, 620)); for (int k = Mathf.Min(8, _sira.Count) - 1; k >= 0; k--) { int i = (int)_sira[k].y; var a = _ates[i]; var y = Matrix4x4.Translate(new Vector3(-a.x, a.y, a.z)); for (int j = 0; j < Nd + Na; j++) { bool al = j >= Nd; if (al && _sira[k].x > 260) continue; _harabe.Ekle(y, new Vector4(al ? (j - Nd) / (float)Na + i * .037f : j / (float)Nd + i * .071f, al ? 1 : 0, a.w, 0)); } }
                for (int k = 0; k < _enkazYer.Length; k++) { var e = _enkazYer[k]; if (Hip(e.x - x, e.z - z) > Mathf.Min(gorus, 480)) continue; float c = Mathf.Cos(e.w), s = Mathf.Sin(e.w); var N = Nokta[Mathf.Clamp(_enkazTip[k], 0, 2)]; for (int i = 0; i < Enk; i++) { bool kz = i >= 12; int q = i % (N.Length / 3) * 3; _enkaz.Ekle(Matrix4x4.Translate(new Vector3(-(e.x + N[q] * c + N[q + 2] * s), e.y + N[q + 1], e.z - N[q] * s + N[q + 2] * c)), new Vector4((float)(kz ? WebSayi.Kar(k, i, 71) : (i + WebSayi.Kar(k, i, 72) * .5) / 12), (float)WebSayi.Kar(k, i, 73), kz ? 1 : 0, (float)(.85 + .4 * WebSayi.Kar(k, i, 74)))); } }
            }
            var L = icerde ? _tunelLamba : _lamba; Sirala(L, x, z, 70); for (int k = 0; k < Mathf.Min(48, _sira.Count); k++) { var l = L[(int)_sira[k].y]; _hale.Ekle(Matrix4x4.Translate(new Vector3(-l.x, l.y, l.z)), new Vector4(l.w, 0, 0, 0)); }
        }
        static float Hip(float a, float b) => Mathf.Sqrt(a * a + b * b);
        static readonly Comparison<Vector2> Yakindan = (a, b) => a.x.CompareTo(b.x);
        void Sirala(Vector4[] a, float x, float z, float en) { _sira.Clear(); for (int i = 0; i < a.Length; i++) { float u = Hip(a[i].x - x, a[i].z - z); if (u < en) _sira.Add(new Vector2(u, i)); } _sira.Sort(Yakindan); }

        internal void Ciz(KameraSuzgeci f) { _harabe.Ciz(f.Sinir, _katman, _kare, _mh, ShadowCastingMode.Off, false); _enkaz.Ciz(f.Sinir, _katman, _kare, _me, ShadowCastingMode.Off, false); _hale.Ciz(f.Sinir, _katman, _kare, _ml, ShadowCastingMode.Off, false); }
        internal void Bosalt() { UnityEngine.Object.Destroy(_kare); }
    }
}
