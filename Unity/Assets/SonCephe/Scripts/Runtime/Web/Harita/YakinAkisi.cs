using System;
using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>Çanakkale'nin yakın ayrıntısı: kameranın çevresindeki çakıllar (harabeciz126.js), çamurda üç dakika kalan ayak izleri (ayakizi126.js), havadaki toz zerreleri ve sürüklenen toz bulutları (gok52.js). Hepsi havuzludur; duran veri yeniden yazılmaz.</summary>
    internal sealed class YakinAkisi
    {
        const int IzN = 420, N0 = 84, N1 = 20; const float CakilR = 30, Omur = 180;
        static readonly int Aq = Shader.PropertyToID("_IzEgim"), RenkNo = Shader.PropertyToID("_OrnekRenk"), RastNo = Shader.PropertyToID("_Rast"), RenkR = Shader.PropertyToID("_Kum"), TabanNo = Shader.PropertyToID("_BaseMap");
        readonly HaritaDunyasi _d; readonly AraziVeri _a; readonly int _katman; readonly Mesh[] _ag; readonly Material _tas, _izM, _tozM; readonly double[][] _harabe; readonly double[] _avlu, _bina; readonly OrnekListesi[] _c = new OrnekListesi[3]; readonly List<double> _t = new List<double>(64); readonly List<double[]> _yk = new List<double[]>(16); double _tx = 1e9, _tz; float _tq;
        // ayak izi
        readonly Mesh _kare, _yer; readonly Texture2D _taban; readonly Matrix4x4[] _izX = new Matrix4x4[IzN]; readonly Vector4[] _izQ = new Vector4[IzN]; readonly MaterialPropertyBlock _izB = new MaterialPropertyBlock(); int _iz; bool _izYeni; struct Adim { internal double X, Z, A; internal float T; internal int Y; } readonly List<Adim> _adim = new List<Adim>(64);
        // toz
        readonly Matrix4x4[] _tozX = new Matrix4x4[N0 + N1]; readonly Vector4[] _tozP = new Vector4[N0 + N1], _tozR = new Vector4[N0 + N1]; readonly MaterialPropertyBlock _tozB = new MaterialPropertyBlock(); int _sira; float _tozT, _hava = 1e3f; bool _ic, _gizli; readonly bool _cakil;

        internal YakinAkisi(HaritaDunyasi d, HaritaMalzemeleri m, NesneAkisi n, double[][] harabe, double[] bina, int katman)
        {
            _d = d; _a = d.Carpisma.Arazi; _katman = katman; _harabe = harabe; _bina = bina; double x = 1e9, z = 1e9, y = 0; if (SCJson.Get(d.Veri.Bilgi, "kale") is Dictionary<string, object> k) { x = HaritaPaketi.Sayi(k["x"]); z = HaritaPaketi.Sayi(k["z"]); y = HaritaPaketi.Sayi(k["yari"]); } _avlu = new[] { x - y, x + y, z - y, z + y }; _tas = m.Al("harabe"); _izM = new Material(m.Al("ayakizi")) { hideFlags = HideFlags.DontSave }; _tozM = m.Al("toz");
            _ag = new[] { n.Ag("cakil0"), n.Ag("cakil1"), n.Ag("cakil2") }; _cakil = _ag[0] != null && _tas != null; for (int i = 0; i < 3; i++) _c[i] = new OrnekListesi(_ag[i], _tas, _cakil ? YakinUretici.CakilEnCok : 1);
            _kare = new Mesh { name = "toz", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; _yer = new Mesh { name = "ayakizi", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 1), new Vector3(-1, 0, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            _taban = new Texture2D(64, 128, TextureFormat.R8, true, true) { name = "ayak tabanı", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; _taban.SetPixelData(YakinUretici.Taban(), 0); _taban.Apply(true, true); _izM.SetTexture(TabanNo, _taban);
            var r = new System.Random(52); float R() => (float)r.NextDouble(); for (int i = 0; i < IzN; i++) _izX[i] = Matrix4x4.zero; for (int i = 0; i < N0 + N1; i++) { _tozX[i] = Matrix4x4.identity; _tozP[i] = new Vector4(R(), R(), R(), -1); _tozR[i] = new Vector4(R(), R(), R(), i < N0 ? 0 : 1); }
        }

        /// <summary>Bir ayak yere bastı (Unity koordinatı). tur: 0 çömelme, 1 yürüme, 2 koşu, 3 depar. Yönü aynı kişinin önceki adımından bulunur; siper köprüsünde ve binada iz kalmaz.</summary>
        internal void Bas(Vector3 p, int tur)
        {
            double x = -p.x, z = p.z, y = _a.Yer(x, z); if (Math.Abs(p.y - y) > .3 || _bina.Length > 3 && x > _bina[0] - .3 && x < _bina[1] + .3 && z > _bina[2] - .3 && z < _bina[3] + .3 || _a.Siper != null && _a.Siper.Kopru(x, z) > -90) return; float t = HaritaIsik.Saat; int k = -1; double ku = 2.6;
            for (int i = 0; i < _adim.Count; i++) if (t - _adim[i].T < 1.4f) { double dx = _adim[i].X - x, dz = _adim[i].Z - z, u = Math.Sqrt(dx * dx + dz * dz); if (u < ku) { ku = u; k = i; } } if (k < 0) { _adim.Add(new Adim { X = x, Z = z, T = t, Y = 1 }); if (_adim.Count > 60) _adim.RemoveAt(0); return; } if (ku < .22) return;
            var q = _adim[k]; q.A = Math.Atan2(x - q.X, z - q.Z); q.Y = -q.Y; if (ku > 1.5) { IzYaz((x + q.X) / 2, (z + q.Z) / 2, q, tur, t); q.Y = -q.Y; } /* koşuda uzun adım: arada öbür ayak */ q.X = x; q.Z = z; q.T = t; _adim[k] = q; IzYaz(x, z, q, tur, t);
        }
        void IzYaz(double x, double z, in Adim q, int tur, float t)
        {
            double s = Math.Sin(q.A), c = Math.Cos(q.A), d = q.Y * (tur > 2 ? .07 : .1), ix = x + c * d, iz = z - s * d, h = _a.Yer(ix, iz); const double e = .12; double gx = (_a.Yer(ix + e, iz) - _a.Yer(ix - e, iz)) / (2 * e), gz = (_a.Yer(ix, iz + e) - _a.Yer(ix, iz - e)) / (2 * e); if (Math.Abs(h - _a.Yer(x, z)) > .2 || gx * gx + gz * gz > 1.44) return;
            int n = _iz++ % IzN; float a = (float)(q.A + q.Y * .1 + Math.PI); _izX[n] = Matrix4x4.TRS(new Vector3((float)-ix, (float)h, (float)iz), Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0), Vector3.one); _izQ[n] = new Vector4((float)-gx, (float)gz, t, q.Y); _izYeni = true;
        }

        /// <summary>Web koordinatı.</summary>
        internal void Planla(double x, double z, float hava, float q, bool gizli, bool ic)
        {
            _hava = hava; _ic = ic; _gizli = gizli; if (!_cakil) return; if (gizli || hava > 60) { _tx = 1e9; for (int i = 0; i < 3; i++) if (_c[i].Sayi > 0) _c[i].Sifirla(); return; } if (Math.Abs(x - _tx) + Math.Abs(z - _tz) < 4 && q == _tq) return; _tx = x; _tz = z; _tq = q; for (int i = 0; i < 3; i++) _c[i].Sifirla(); const int C = YakinUretici.Hucre; double R = CakilR * Mathf.Clamp(q, .6f, 1.4f); _yk.Clear(); foreach (var r in _harabe) if (r[0] < x + R + 5 && r[1] > x - R - 5 && r[2] < z + R + 5 && r[3] > z - R - 5) _yk.Add(r);
            for (int j = (int)Math.Floor((z - R) / C); j <= (z + R) / C; j++) for (int i = (int)Math.Floor((x - R) / C); i <= (x + R) / C; i++) { _t.Clear(); YakinUretici.Cakil(i, j, _a.Siper, _yk, _avlu, _t); for (int k = 0; k < _t.Count; k += 7) { double dx = _t[k] - x, dz = _t[k + 1] - z, u = Math.Sqrt(dx * dx + dz * dz), b = _t[k + 2]; if (u > R || b < .06 && u > R * .55) continue; float s = (float)(b * (u > R - 6 ? (R - u) / 6 : 1)); _c[(int)_t[k + 3]].Ekle(Matrix4x4.TRS(new Vector3((float)-_t[k], (float)(_a.Al(_t[k], _t[k + 1]) + b * .12), (float)_t[k + 1]), Donus((float)_t[k + 4], (float)_t[k + 5], (float)_t[k + 6]), new Vector3(s, s, s)), Vector4.one); } }
        }
        // three.js 'XYZ' Euler → dörtlü, x ekseni ters
        static Quaternion Donus(float x, float y, float z) { float a = Mathf.Cos(x / 2), b = Mathf.Cos(y / 2), c = Mathf.Cos(z / 2), d = Mathf.Sin(x / 2), e = Mathf.Sin(y / 2), f = Mathf.Sin(z / 2); return new Quaternion(d * b * c + a * e * f, -(a * e * c - d * b * f), -(a * b * f + d * e * c), a * b * c - d * e * f); }

        internal void Ciz(KameraSuzgeci f)
        {
            for (int i = 0; i < 3; i++) _c[i].Ciz(f.Sinir, _katman); if (_gizli) return;
            if (_iz > 0 && _adim.Count > 0 && HaritaIsik.Saat - Son < Omur) { if (_izYeni) { _izB.SetVectorArray(Aq, _izQ); _izYeni = false; } Graphics.RenderMeshInstanced(new RenderParams(_izM) { worldBounds = f.Sinir, matProps = _izB, layer = _katman, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false }, _yer, 0, _izX, Mathf.Min(_iz, IzN)); }
            if (_hava >= 60) return; bool y = false; if ((_tozT -= Time.deltaTime) <= 0 && !_ic) { _tozT = .5f; int i = N0 + _sira; _sira = (_sira + 1) % N1; float a = UnityEngine.Random.value * 6.283f, m = 9 + UnityEngine.Random.value * 52, x = -f.Yer.x + Mathf.Sin(a) * m - 9, z = f.Yer.z + Mathf.Cos(a) * m; float h = (float)_a.Yer(x, z); _tozP[i] = new Vector4(x, h, z, h < .2f ? -1 : HaritaIsik.Saat); /* denizin üstünde toz bulutu olmaz */ y = true; }
            if (y || !_tozVar) { _tozVar = true; _tozB.SetVectorArray(RenkNo, _tozP); _tozB.SetVectorArray(RastNo, _tozR); _tozB.SetColor(RenkR, Kum()); } Graphics.RenderMeshInstanced(new RenderParams(_tozM) { worldBounds = f.Sinir, matProps = _tozB, layer = _katman, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false }, _kare, 0, _tozX, _ic ? N0 / 2 : N0 + N1);
        }
        bool _tozVar; float Son => _izQ[(_iz - 1) % IzN].z;
        // '#cdb491' → pus %35, güneş %15 (gok52.js saat)
        Color Kum() { var c = new Color(.8039f, .7059f, .5686f).linear; var g = _d.Isik.Gunes; c = Color.Lerp(c, RenderSettings.fogColor.linear, .35f); if (g != null) c = Color.Lerp(c, g.color.linear, .15f); return c; }

        internal void Bosalt() { UnityEngine.Object.Destroy(_kare); UnityEngine.Object.Destroy(_yer); UnityEngine.Object.Destroy(_taban); UnityEngine.Object.Destroy(_izM); }
    }
}
