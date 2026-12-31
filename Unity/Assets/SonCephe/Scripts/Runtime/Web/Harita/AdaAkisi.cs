using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Karayel Adası'na özel parçalar: 128 m hücreli evler (uzakta kabuk, yakında bütün iç ve dış ayrıntı), deniz ve göl yüzü, çimen ve yakın bitkiler (buyuk.js evler + cimKare, ada89.js otKare, deniz.js).
    /// Hücre paketleri uzaklık sırasıyla yüklenir, uzaklaşınca bırakılır; su yalnız ekranda görünürken güncellenir.
    /// </summary>
    internal sealed class AdaAkisi
    {
        const int Eh = 128, AcUz = 560, BirakUz = 740, EnCokAcilan = 3, Iz = 14, Derin = 1024; const float CimenR = 38, OtR = 34;
        static readonly int DerinNo = Shader.PropertyToID("_Derin"), ParlaNo = Shader.PropertyToID("_Parla"), IzNo = Shader.PropertyToID("_HaritaIz"), IzN = Shader.PropertyToID("_HaritaIzN"), AltNo = Shader.PropertyToID("_HaritaSuAlt");
        sealed class Hucre { internal int I, J; internal NesneAkisi N; internal Task Is; internal float U; }
        readonly HaritaDunyasi _d; readonly AraziVeri _a; readonly Transform _kok; readonly HaritaMalzemeleri _m; readonly int _katman; readonly List<Hucre> _h = new List<Hucre>(128), _acik = new List<Hucre>(32); bool _bitti, _hazir;
        // su
        Mesh _suAg; Material _suM; GameObject _su; Texture2D _derin; readonly Vector4[] _iz = new Vector4[Iz]; int _izSira; bool _izVar; float _olcek = 1; bool _altta;
        // çimen (0) ve yakın bitkiler (1–4)
        readonly Mesh[] _ag = new Mesh[5]; readonly Material[] _bm = new Material[5]; readonly OrnekListesi[] _l = new OrnekListesi[5]; readonly OrnekSecimi[] _s = new OrnekSecimi[5]; static readonly int[] EnCok = { 9000, 1500, 2200, 260, 420 };
        byte[] _cm, _ot; int[] _ob; int _cb, _cn, _ot0, _otn; readonly Dictionary<int, float[]> _kare = new Dictionary<int, float[]>(256); readonly List<double> _t = new List<double>(2048); double _bx = 1e9, _bz; float _bq; bool _eksik, _yeni, _bitkiVar;
        // uçaktan ve uzaktan görünen ev kabukları (ada_uzak.py)
        const float KabukHava = 260; NesneAkisi _uzak; readonly Dictionary<int, Hucre> _hn = new Dictionary<int, Hucre>(128);

        internal AdaAkisi(HaritaDunyasi d, Transform kok, HaritaMalzemeleri m) { _d = d; _a = d.Carpisma.Arazi; _kok = kok; _m = m; _katman = kok.gameObject.layer; for (int i = 0; i < Iz; i++) _iz[i] = new Vector4(0, 0, 9, 0); }

        internal async Task Yukle(IReadOnlyList<Vector2Int> hucreler)
        {
            foreach (var c in hucreler) _h.Add(new Hucre { I = c.x, J = c.y }); foreach (var h in _h) _hn[h.J * 64 + h.I] = h; var a = _a; _uzak = new NesneAkisi(_m, _katman) { HucreAcik = (i, j) => _hn.TryGetValue(j * 64 + i, out var h) && h.N != null && h.N.Hazir }; await _uzak.Yukle("Veri/harita_ada_uzak"); if (_bitti) return;
            // derinlik dokusu (deniz.js suVeri.kur): karekökle saklanır, sığ yer ince
            var v = await Task.Run(() => { var b = new byte[Derin * Derin]; double k = a.W / Derin; Parallel.For(0, Derin, j => { for (int i = 0; i < Derin; i++) { double h = -a.Al((i + .5) * k - a.Y, (j + .5) * k - a.Y); b[j * Derin + i] = h <= -1 ? (byte)0 : (byte)Math.Min(255, Math.Round(Math.Sqrt((h + 1) / 15) * 255)); } }); return b; }); if (_bitti) return;
            _derin = new Texture2D(Derin, Derin, TextureFormat.R8, false, true) { name = "su derinliği", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave }; _derin.LoadRawTextureData(v); _derin.Apply(false, true); SuKur();
            const string ad = "Veri/harita_ada_bitki"; var t = await Icerik.Al<TextAsset>(ad); if (t == null || _bitti) return; var bt = t.bytes; Icerik.Birak<TextAsset>(ad); HaritaPaketi p = null; var ap = await Task.Run(() => { p = new HaritaPaketi(bt); _cm = p.U1("cm"); _ot = p.U1("ot"); _ob = p.I4("ob"); return new AgPaketi(p); }); if (_bitti) return;
            _cb = (int)p.S("cb"); _cn = (int)p.S("cn"); _ot0 = (int)p.S("ot0"); _otn = (int)p.S("otn"); for (int i = 0; i < 5; i++) { _ag[i] = ap.Al(i == 0 ? "cimen" : "ot" + (i - 1)); _bm[i] = _m.Al(i == 0 ? "cimen" : "ada_ot"); _l[i] = new OrnekListesi(_ag[i], _bm[i], EnCok[i]); _s[i] = new OrnekSecimi(EnCok[i]); } _bitkiVar = true; _hazir = true;
        }

        void SuKur()
        {
            float b = (float)_a.W * 1.1f; _suAg = new Mesh { name = "su", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-b, 0, -b), new Vector3(-b, 0, b), new Vector3(b, 0, b), new Vector3(b, 0, -b) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; _suAg.RecalculateBounds(); _suAg.UploadMeshData(true);
            _suM = new Material(_m.Al("su")) { name = "su", hideFlags = HideFlags.DontSave }; _suM.SetTexture(DerinNo, _derin); _su = new GameObject("su"); _su.transform.SetParent(_kok, false); _su.AddComponent<MeshFilter>().sharedMesh = _suAg; var r = _su.AddComponent<MeshRenderer>(); r.sharedMaterial = _suM; r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var g = _su.AddComponent<GorunurlukKapisi>(); g.ad = "su"; g.yuzeyler = new Renderer[] { r }; Shader.SetGlobalVectorArray(IzNo, _iz); Shader.SetGlobalFloat(IzN, 0); Shader.SetGlobalFloat(AltNo, 0);
        }

        /// <summary>Suda hareket edenin bıraktığı halka (web koordinatı).</summary>
        internal void Birak(float x, float z, float guc) { _iz[_izSira] = new Vector4(x, z, 0, guc); _izSira = (_izSira + 1) % Iz; _izVar = true; }

        /// <summary>Web koordinatı. true: hedefin yakınındaki evler ve bitkiler hazır.</summary>
        internal bool Planla(double x, double y, double z, float hava, float gorus, float q)
        {
            if (!_hazir) return false; bool tam = true; float ac = Mathf.Min(AcUz, gorus + 60) * Mathf.Max(1, q * .9f); int aciliyor = 0; foreach (var h in _acik) if (h.Is != null && !h.Is.IsCompleted) aciliyor++;
            foreach (var h in _h) { double x0 = h.I * Eh, z0 = h.J * Eh, dx = Math.Max(Math.Max(x0 - x, 0), x - x0 - Eh), dz = Math.Max(Math.Max(z0 - z, 0), z - z0 - Eh); h.U = (float)Math.Sqrt(dx * dx + dz * dz + hava * hava * .25); }
            for (int i = _acik.Count - 1; i >= 0; i--) { var h = _acik[i]; if (h.U <= ac + BirakUz - AcUz) continue; h.N.Bosalt(); h.N = null; h.Is = null; _acik.RemoveAt(i); }
            while (aciliyor < EnCokAcilan) { Hucre e = null; foreach (var h in _h) if (h.N == null && h.U < ac && (e == null || h.U < e.U)) e = h; if (e == null) break; e.N = new NesneAkisi(_m, _katman) { KabukHava = KabukHava }; e.Is = e.N.Yukle(Adres(e)); _acik.Add(e); aciliyor++; }
            foreach (var h in _h) if (h.U < 200 && (h.N == null || !h.N.Hazir)) tam = false; _uzak.Planla((float)-x, (float)z, hava, gorus, q, false); foreach (var h in _acik) h.N.Planla((float)-x, (float)z, hava, gorus, q, false);
            // su: yüksekten bakınca yüzey ufka kadar uzar, güneş parıltısı denizi beyaza boyamaz (buyuk.js havadanBak)
            float s = hava > 60 ? Mathf.Max(1, 32000f / (float)(_a.W * 2.2)) : 1; if (s != _olcek) { _olcek = s; _su.transform.localScale = new Vector3(s, 1, s); } _suM.SetColor(ParlaNo, new Color(.5776f, .6724f, .7157f) * (hava > 300 ? .06f : 1)); bool alt = y < 0 && _a.Al(x, z) < 0; if (alt != _altta) { _altta = alt; Shader.SetGlobalFloat(AltNo, alt ? 1 : 0); }
            Bitki(x, z, hava, q); return tam && !_eksik;
        }
        static string Adres(Hucre h) => "Veri/harita_ada_e" + (h.I + 16) + "_" + (h.J + 16);

        static readonly Vector4[] Renkler = { R(0xd8, 0xc5, 0x94), R(0x8f, 0xbf, 0x52), R(0x93, 0xa2, 0x63), R(0x7f, 0x91, 0x52), R(0xb0, 0xaa, 0x78) }; static Vector4 R(int r, int g, int b) { Color c = new Color(r / 255f, g / 255f, b / 255f).linear; return c; }
        float[] CimenKare(int i, int j)
        {
            _t.Clear(); CimenUretici.Uret(i, j, _cb, _cn, _cm, _t); int n = _t.Count / 5; var o = new float[n * 7]; for (int k = 0; k < n; k++) { double x = _t[k * 5], z = _t[k * 5 + 1], v = WebSayi.Kar(x * 9, z * 9, 3); int t = (int)_t[k * 5 + 4]; int c = k * 7; o[c] = (float)x; o[c + 1] = (float)_a.Al(x, z) - .03f; o[c + 2] = (float)z; o[c + 3] = (float)_t[k * 5 + 2]; o[c + 4] = (float)_t[k * 5 + 3]; o[c + 5] = t == 2 ? 0 : t == 3 ? 1 : v < .46 ? 2 : v < .8 ? 3 : 4; o[c + 6] = (float)(1.05 + v * .3); } return o;
        }
        void Koy(int k, float x, float y, float z, float yaw, float s, Vector4 renk) { var l = _s[k]; if (l.N >= l.EnCok) return; l.Ekle(Matrix4x4.TRS(new Vector3(-x, y, z), Quaternion.Euler(0, -yaw * Mathf.Rad2Deg, 0), new Vector3(s, s, s)), renk, new Vector4(-x, y + .3f, z, .9f)); }
        void Bitki(double x, double z, float hava, float q)
        {
            if (!_bitkiVar) return; q = Mathf.Clamp(q, .7f, 1.6f); if (hava > 25) { if (_s[0].N + _s[1].N + _s[2].N > 0) { for (int k = 0; k < 5; k++) _s[k].Sifirla(); _yeni = true; } _bx = 1e9; _eksik = false; return; }
            if (Math.Abs(x - _bx) + Math.Abs(z - _bz) < 5 && q == _bq && !_eksik) return; _bx = x; _bz = z; _bq = q; _eksik = false; _yeni = true; for (int k = 0; k < 5; k++) _s[k].Sifirla(); const int B = CimenUretici.Boy; double r = CimenR * q; int hak = 14;
            for (int j = (int)Math.Floor((z - r) / B); j <= (int)Math.Floor((z + r) / B); j++) for (int i = (int)Math.Floor((x - r) / B); i <= (int)Math.Floor((x + r) / B); i++)
                { double dx = (i + .5) * B - x, dz = (j + .5) * B - z; if (dx * dx + dz * dz > r * r) continue; int k = (j + 4096) * 8192 + i + 4096; if (!_kare.TryGetValue(k, out var L)) { if (hak-- <= 0) { _eksik = true; continue; } if (_kare.Count > 300) _kare.Clear(); _kare[k] = L = CimenKare(i, j); } for (int c = 0; c < L.Length; c += 7) { var w = Renkler[(int)L[c + 5]] * L[c + 6]; w.w = 1; Koy(0, L[c], L[c + 1], L[c + 2], L[c + 3], L[c + 4], w); } _s[0].HucreBitti(); }
            r = OtR * q; for (int j = Math.Max(_ot0, (int)Math.Floor((z - r) / 16)); j <= Math.Min(_ot0 + _otn - 1, (int)Math.Floor((z + r) / 16)); j++) for (int i = Math.Max(_ot0, (int)Math.Floor((x - r) / 16)); i <= Math.Min(_ot0 + _otn - 1, (int)Math.Floor((x + r) / 16)); i++)
                { double dx = (i + .5) * 16 - x, dz = (j + .5) * 16 - z; if (dx * dx + dz * dz > (r + 6) * (r + 6)) continue; int h = (j - _ot0) * _otn + i - _ot0; for (int k = _ob[h] * 4; k < _ob[h + 1] * 4; k += 4) { float px = (i + _ot[k] / 255f) * 16, pz = (j + _ot[k + 1] / 255f) * 16; Koy(1 + (_ot[k + 3] >> 6), px, (float)_a.Al(px, pz) - .03f, pz, _ot[k + 2] / 255f * 6.2832f, (_ot[k + 3] & 63) / 60f + .3f, Vector4.one); } for (int k = 1; k < 5; k++) _s[k].HucreBitti(); }
        }

        internal void Ciz(KameraSuzgeci f, bool kamera)
        {
            _uzak.Ciz(f, kamera); for (int i = 0; i < _acik.Count; i++) _acik[i].N.Ciz(f, kamera); if (_bitkiVar) for (int k = 0; k < 5; k++) { if (kamera || _yeni) _s[k].Sec(f, _l[k]); _l[k].Ciz(f.Sinir, _katman, _ag[k], _bm[k], ShadowCastingMode.Off, k == 0); } _yeni = false;
            if (!_izVar || !GorunurlukKapisi.Acik("su")) return; bool var_ = false; for (int i = 0; i < Iz; i++) if (_iz[i].z < 3) { _iz[i].z += Time.deltaTime; var_ = true; } _izVar = var_; Shader.SetGlobalVectorArray(IzNo, _iz); Shader.SetGlobalFloat(IzN, var_ ? 1 : 0);
        }

        internal void Bosalt()
        {
            _bitti = true; _hazir = _bitkiVar = false; if (_uzak != null) _uzak.Bosalt(); foreach (var h in _acik) h.N.Bosalt(); _acik.Clear(); _h.Clear(); _kare.Clear(); for (int i = 0; i < 5; i++) if (_ag[i] != null) UnityEngine.Object.Destroy(_ag[i]); if (_suAg != null) UnityEngine.Object.Destroy(_suAg); if (_suM != null) UnityEngine.Object.Destroy(_suM); if (_derin != null) UnityEngine.Object.Destroy(_derin); if (_su != null) UnityEngine.Object.Destroy(_su); Shader.SetGlobalFloat(AltNo, 0); Shader.SetGlobalFloat(IzN, 0);
        }
    }
}
