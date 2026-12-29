using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Çanakkale'nin maki çalıları (üç ayrıntı düzeyi) ve kuru ot öbekleri: yesil56.js + maki56.js. Çalılar listededir; otların yeri web'le aynı karma sayılarla hesaplanır,
    /// hangi adayın yola, sipere ya da yapıya denk geldiği için elendiği tek bitlik haritadan okunur. Seçim 6 m'de bir, eleme kamera kıpırdayınca yapılır.
    /// </summary>
    internal sealed class OtAkisi
    {
        const int Y = 1000, Ob = 64, Obn = 32, On = 250; static readonly int[] Say = { 130, 700, 3200, 2200 }; static readonly int Aralik = Shader.PropertyToID("_Aralik");
        float[] _c; int[] _cb; byte[] _om; int[] _ob; readonly AraziVeri _a; readonly int _katman; readonly Mesh[] _ag = new Mesh[4]; readonly Material[] _m = new Material[4]; readonly OrnekListesi[] _l = new OrnekListesi[4]; readonly Matrix4x4[][] _x = new Matrix4x4[4][]; readonly Vector4[][] _r = new Vector4[4][]; readonly int[] _n = new int[4]; readonly Dictionary<int, float[]> _ot = new Dictionary<int, float[]>(256); double _ex = 1e9, _ez; float _eq; bool _hazir, _bitti, _yeni, _gor, _eksik;
        internal OtAkisi(AraziVeri a, int katman) { _a = a; _katman = katman; }
        internal bool Hazir => _hazir && !_eksik;

        internal async Task Yukle(string adres, HaritaMalzemeleri m)
        {
            var t = await Icerik.Al<TextAsset>(adres); if (t == null || _bitti) return; var b = t.bytes; Icerik.Birak<TextAsset>(adres);
            var ap = await Task.Run(() => { var p = new HaritaPaketi(b); _c = p.F4("cali"); _cb = p.I4("cb"); _om = p.U1("om"); _ob = new int[On * On + 1]; for (int j = 0, o = 0; j < On; j++) for (int i = 0; i < On; i++) { _ob[j * On + i] = o; o += OtUretici.OtSayi(i, j, out _); _ob[j * On + i + 1] = o; } return new AgPaketi(p); }); if (_bitti) return;
            for (int i = 0; i < 4; i++) { _ag[i] = ap.Al("yesil" + i); var k = m.Al(i == 3 ? "ot" : "cali"); _m[i] = new Material(k) { name = k.name + i, hideFlags = HideFlags.DontSave }; int n = Say[i] * 2; _l[i] = new OrnekListesi(_ag[i], _m[i], n); _x[i] = new Matrix4x4[n]; _r[i] = new Vector4[n]; }
            _hazir = true;
        }

        readonly List<double> _t = new List<double>(256);
        float[] Otlar(int i, int j)
        {
            _t.Clear(); OtUretici.OtUret(i, j, _ob[j * On + i], _om, _t); int n = _t.Count / 6; var o = new float[n * 7]; for (int k = 0; k < n; k++) { for (int q = 0; q < 6; q++) o[k * 7 + q] = (float)_t[k * 6 + q]; o[k * 7 + 6] = (float)_a.Al(_t[k * 6], _t[k * 6 + 1]); } return o;
        }

        void Koy(int k, float x, float y, float z, float yaw, float en, float boy, float tur, float kuru, float ton) { int i = _n[k]; if (i >= _x[k].Length) return; _n[k]++; _x[k][i] = Matrix4x4.TRS(new Vector3(-x, y, z), Quaternion.Euler(0, -yaw * Mathf.Rad2Deg, 0), new Vector3(en, boy, en)); _r[k][i] = new Vector4(tur, kuru, ton, 0); }

        /// <summary>Web koordinatı. q: ayrıntı payı.</summary>
        internal void Planla(double x, double z, float y, float hava, float q, bool gizli)
        {
            if (!_hazir) return; _gor = !gizli && hava < 260 && y > _a.Al(x, z) - 2.8; if (!_gor || Math.Abs(x - _ex) + Math.Abs(z - _ez) < 6 && q == _eq && !_eksik) return; _ex = x; _ez = z; _eq = q; _yeni = true; _eksik = false; q = Mathf.Clamp(q, .6f, 2f);
            float r0 = 30 * q, r1 = 130 * q, r2 = 300 * Mathf.Max(.85f, q), ro = 42 * q; const float P = 8; for (int i = 0; i < 4; i++) { _n[i] = 0; _m[i].SetVector(Aralik, i == 0 ? new Vector4(0, r0 + 2) : i == 1 ? new Vector4(r0, r1 + 4) : i == 2 ? new Vector4(r1, r2) : new Vector4(0, ro)); }
            for (int j = Math.Max(0, (int)Math.Floor((z - r2 + Y) / Ob)); j <= Math.Min(Obn - 1, (int)Math.Floor((z + r2 + Y) / Ob)); j++) for (int i = Math.Max(0, (int)Math.Floor((x - r2 + Y) / Ob)); i <= Math.Min(Obn - 1, (int)Math.Floor((x + r2 + Y) / Ob)); i++)
                    for (int k = _cb[j * Obn + i]; k < _cb[j * Obn + i + 1]; k++)
                    {
                        int c = k * 8; double dx = _c[c] - x, dz = _c[c + 1] - z; float u = (float)Math.Sqrt(dx * dx + dz * dz); if (u > r2 + P) continue;
                        if (u < r0 + P) Cali(0, c); if (u >= r0 - P && u < r1 + P) Cali(1, c); if (u >= r1 - P) Cali(2, c);
                    }
            int hak = 60; for (int j = Math.Max(0, (int)Math.Floor((z - ro + Y) / 8)); j <= Math.Min(On - 1, (int)Math.Floor((z + ro + Y) / 8)); j++) for (int i = Math.Max(0, (int)Math.Floor((x - ro + Y) / 8)); i <= Math.Min(On - 1, (int)Math.Floor((x + ro + Y) / 8)); i++)
                { int k = j * On + i; if (!_ot.TryGetValue(k, out var L)) { if (hak-- <= 0) { _eksik = true; continue; } if (_ot.Count > 1500) _ot.Clear(); _ot[k] = L = Otlar(i, j); } for (int c = 0; c < L.Length; c += 7) Koy(3, L[c], L[c + 6] - .03f, L[c + 1], L[c + 4], L[c + 2], L[c + 3], 0, L[c + 5], 0); }
        }
        void Cali(int k, int c) => Koy(k, _c[c], _c[c + 7] - .06f, _c[c + 1], _c[c + 5], _c[c + 2], _c[c + 3], _c[c + 4], _c[c + 6], 1 - _c[c + 6]);

        internal void Ciz(KameraSuzgeci f, bool kamera)
        {
            if (!_hazir || !_gor) return; for (int k = 0; k < 4; k++)
            {
                if (kamera || _yeni) { _l[k].Sifirla(); for (int i = 0; i < _n[k]; i++) { ref var m = ref _x[k][i]; if (f.Kure(m.m03, m.m13 + .5f * m.m11, m.m23, 1.2f * m.m11 + m.m22 * .5f) != 0) _l[k].Ekle(m, _r[k][i]); } }
                _l[k].Ciz(f.Sinir, _katman, _ag[k], _m[k], ShadowCastingMode.Off, k == 0 || k == 3);
            }
            _yeni = false;
        }
        internal void Bosalt() { _bitti = true; _hazir = false; for (int i = 0; i < 4; i++) { if (_ag[i] != null) UnityEngine.Object.Destroy(_ag[i]); if (_m[i] != null) UnityEngine.Object.Destroy(_m[i]); } }
    }
}
