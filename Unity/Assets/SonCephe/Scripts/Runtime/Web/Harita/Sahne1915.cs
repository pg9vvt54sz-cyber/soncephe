using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Çanakkale 1915'in yapı takımı dışındaki parçaları (cnk1915.js kur1915): deniz, fenerlerin ışığı ve halesi, duman, ateş ve denize düşen mermiler, kameranın çevresindeki ot, çiçek ve taşlar.
    /// Yapılar, ağaçlar ve gemiler NesneAkisi'ndedir. Duman, hale ve sallanma gölgelendiricide yürür; işlemci yalnız yakındaki fenerleri ve otları seçer.
    /// </summary>
    internal sealed class Sahne1915
    {
        const int Fener = 8, Tn = 12, OtTur = 6, IlkTas = 3, Kademe = 2, OtKare = 400; const float OtR = 34; static readonly string[] Adlar = { "Ot", "Gelincik", "SariCicek", "Tas1", "Tas2", "Tas3" }; static readonly int[] EnCok = { 5000, 1200, 800, 1200, 800, 1200 };
        static readonly int FenerNo = Shader.PropertyToID("_Fener"), FenerRenk = Shader.PropertyToID("_FenerRenk"), Yap = Shader.PropertyToID("_Yap15"), Gok = Shader.PropertyToID("_Gok15"), Ufuk = Shader.PropertyToID("_Ufuk15"), Tepe = Shader.PropertyToID("_Tepe15"), Gun = Shader.PropertyToID("_Gun15"), Yon = Shader.PropertyToID("_Yon15"), Pus = Shader.PropertyToID("_Pus15"), Duman = Shader.PropertyToID("_Duman15"), Sis = Shader.PropertyToID("_Sis15"), Kopuk = Shader.PropertyToID("_Kopuk15");
        readonly HaritaDunyasi _d; readonly AraziVeri _a; readonly Transform _kok; readonly HaritaMalzemeleri _m; readonly NesneAkisi _n; readonly int _katman; readonly SuYuzeyi _su = new SuYuzeyi(); bool _bitti, _hazir, _gizli; float _kip = 1;
        // fener ve duman
        Vector4[] _fener = Array.Empty<Vector4>(); readonly Vector4[] _yakin = new Vector4[Fener]; readonly List<Vector2> _sira = new List<Vector2>(96); static readonly Comparison<Vector2> Yakindan = (a, b) => a.x.CompareTo(b.x); Mesh _kare; OrnekListesi _dumanL, _haleL;
        // ot
        sealed class Tur { internal float S, Su, R; internal Mesh[] Ag = new Mesh[Kademe]; internal OrnekListesi[] L = new OrnekListesi[Kademe]; internal OrnekSecimi[] Sec = new OrnekSecimi[Kademe]; }
        readonly Tur[] _ot = new Tur[OtTur]; byte[] _om, _om8; int _b, _an, _an8; Material _otM, _tasM; readonly Dictionary<int, float[]> _otK = new Dictionary<int, float[]>(256); readonly List<double> _t = new List<double>(1200); double _ox = 1e9, _oz; float _oq; int _ilk; bool _eksik, _yeni;

        /// <summary>Gemi, roketatar, sandık ve havan parçaları; yükleme bitene kadar null.</summary>
        internal Parca1915 Parca { get; private set; }
        /// <summary>Tünel lambaları [x, y, z, menzil] (web).</summary>
        internal float[] TunelLamba { get; private set; } = Array.Empty<float>();
        internal Sahne1915(HaritaDunyasi d, Transform kok, HaritaMalzemeleri m, NesneAkisi n) { _d = d; _a = d.Carpisma.Arazi; _kok = kok; _m = m; _n = n; _katman = kok.gameObject.layer; }

        internal async Task Yukle()
        {
            await _su.Kur(_a, _kok, _m.Al("deniz15"), 9000); if (_bitti) return;
            const string ya = "Veri/harita_canakkale_yangin"; var t = await Icerik.Al<TextAsset>(ya); if (_bitti) return; if (t != null) { var p = new HaritaPaketi(t.bytes); Icerik.Birak<TextAsset>(ya); TunelLamba = p.F4("tunel"); FenerKur(p.F4("fener")); DumanKur(p.F4("duman")); if (p.Var("isildak")) IsildakKur(p.F4("isildak")); }
            const string ba = "Veri/harita_canakkale_bitki"; t = await Icerik.Al<TextAsset>(ba); if (_bitti) return; if (t != null) { var b = t.bytes; Icerik.Birak<TextAsset>(ba); var p = await Task.Run(() => { var q = new HaritaPaketi(b); _om = q.U1("om"); _om8 = q.U1("om8"); return q; }); if (_bitti) return; OtKur(p); }
            Isik(); _hazir = true;
        }

        void OtKur(HaritaPaketi p)
        {
            if (SCJson.Get(SCJson.O(SCJson.Get(p.Bilgi, "kit")), "Ucak") is Dictionary<string, object> u) { var L = SCJson.L(SCJson.Get(u, "ag")); string Ad(int i) { var g = L[Mathf.Min(i, L.Count - 1)]; return SCJson.S(g is List<object> q ? q[0] : g); } var a = new[] { _n.Ag(Ad(0)), _n.Ag(Ad(1)) }; if (a[0] != null && a[1] != null) _ucak = a; _ucakS = SCJson.F(u["s"]); _ucakSu = SCJson.F(u["su"]); }
            Parca = new Parca1915(SCJson.O(SCJson.Get(p.Bilgi, "kit")), _n.Ag, _m, _kare, _katman);
            _an = (int)p.S("n"); _an8 = (int)p.S("n8"); _b = (int)p.S("b"); _otM = _m.Al("kit15_ot"); _tasM = _m.Al("kit15"); var kit = SCJson.O(SCJson.Get(p.Bilgi, "kit"));
            for (int i = 0; i < OtTur; i++)
            {
                var k = SCJson.O(SCJson.Get(kit, Adlar[i])); var ag = SCJson.L(SCJson.Get(k, "ag")); var q = _ot[i] = new Tur { S = SCJson.F(k["s"]), Su = SCJson.F(k["su"]), R = SCJson.F(k["R"]) };
                for (int j = 0; j < Kademe; j++) { var g = ag[Mathf.Min(j, ag.Count - 1)]; q.Ag[j] = _n.Ag(SCJson.S(g is List<object> l ? l[0] : g)); if (q.Ag[j] == null) Debug.LogError("[SonCephe] ot ağı yok: " + Adlar[i]); q.L[j] = new OrnekListesi(q.Ag[j], i < IlkTas ? _otM : _tasM, EnCok[i]); q.Sec[j] = new OrnekSecimi(EnCok[i]); }
            }
        }

        /// <summary>Hava saldırısının çift kanatlısı (cnk1915.js tek): takımın ağı ve malzemesi ortaktır, yalnız iki ayrıntı düzeyi çizilir. false: harita henüz hazır değil.</summary>
        internal bool UcakKoy(Transform ata, float koyu)
        {
            if (_ucak == null) return false; var mb = new MaterialPropertyBlock(); mb.SetVector(OrnekRenk, new Vector4(koyu, koyu, koyu, _ucakSu)); var l = new LOD[2];
            for (int i = 0; i < 2; i++) { var g = new GameObject("ucak1915_" + i); g.layer = _katman; g.transform.SetParent(ata, false); g.transform.localScale = Vector3.one * _ucakS; g.AddComponent<MeshFilter>().sharedMesh = _ucak[i]; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = _m.Al("kit15"); r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.SetPropertyBlock(mb); l[i] = new LOD(i == 0 ? .12f : .002f, new Renderer[] { r }); }
            var q = ata.gameObject.AddComponent<LODGroup>(); q.SetLODs(l); q.RecalculateBounds(); return true;
        }
        Mesh[] _ucak; float _ucakS, _ucakSu; static readonly int OrnekRenk = Shader.PropertyToID("_OrnekRenk");

        static Mesh KareAg() { var m = new Mesh { name = "duman", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }, triangles = new[] { 0, 2, 1, 0, 3, 2 } }; m.UploadMeshData(true); return m; }
        void FenerKur(float[] f)
        {
            _kare = KareAg(); int n = f.Length / 4; _fener = new Vector4[n]; _haleL = new OrnekListesi(_kare, _m.Al("hale15"), Mathf.Max(1, n)); for (int i = 0; i < n; i++) { var v = _fener[i] = new Vector4(-f[i * 4], f[i * 4 + 1], f[i * 4 + 2], f[i * 4 + 3]); _haleL.Ekle(Matrix4x4.Translate(v), new Vector4(v.w, 0, 0, 0)); }
        }
        // kaynak başına alevde 8, dumanda 12 kare; sayı ve rastgelelik sabittir, liste bir kez yazılır
        void DumanKur(float[] e)
        {
            int n = 0; for (int i = 0; i < e.Length; i += 5) n += e[i + 3] == 1 ? 8 : Tn; _dumanL = new OrnekListesi(_kare, _m.Al("duman15"), Mathf.Max(1, n)); var z = new WebSayi.Zar(1915);
            for (int i = 0; i < e.Length; i += 5) { int k = e[i + 3] == 1 ? 8 : Tn; var x = Matrix4x4.TRS(new Vector3(-e[i], e[i + 1], e[i + 2]), Quaternion.identity, Vector3.one * e[i + 4]); for (int j = 0; j < k; j++) _dumanL.Ekle(x, new Vector4(e[i + 3], (float)((j + z.Sonraki() * .5) / k), (float)z.Sonraki(), (float)z.Sonraki())); }
        }

        // ışıldaklar (cnk1915.js iM): kaynak başına 8 dilimli şerit, hepsi tek ağdadır; yönü ve genişliği köşe gölgelendiricisi verir
        Mesh _isildak; Material _isildakM; MaterialPropertyBlock _isildakB;
        void IsildakKur(float[] e)
        {
            const int D = 8; int n = e.Length / 8; if (n == 0) return; var v = new List<Vector3>(); var a = new List<Vector4>(); var b = new List<Vector4>(); var t = new List<int>();
            for (int i = 0; i < n; i++) for (int j = 0; j <= D; j++) for (int k = -1; k <= 1; k += 2)
                    {
                        int o = i * 8, c = v.Count; v.Add(new Vector3(-e[o], e[o + 1], e[o + 2])); a.Add(new Vector4(k, j / (float)D, e[o + 6], e[o + 7])); b.Add(new Vector4(e[o + 3], e[o + 4], e[o + 5], 0));
                        if (j < D && k > 0) { t.Add(c - 1); t.Add(c); t.Add(c + 1); t.Add(c); t.Add(c + 2); t.Add(c + 1); }
                    }
            _isildak = new Mesh { name = "isildak", hideFlags = HideFlags.DontSave }; _isildak.SetVertices(v); _isildak.SetUVs(0, a); _isildak.SetUVs(1, b); _isildak.SetTriangles(t, 0); _isildak.UploadMeshData(true); _isildakM = _m.Al("isildak15"); _isildakB = new MaterialPropertyBlock();
        }

        internal void Birak(float x, float z, float guc) => _su.Birak(x, z, guc);

        /// <summary>Web koordinatı. true: yakındaki otlar hazır.</summary>
        internal bool Planla(double x, double y, double z, float hava, float q, bool gizli)
        {
            if (!_hazir) return false; bool bek = z > SonCephe.Web.Oyun.HaritaCarpismaKoprusu.BekZ; /* bekleme alanı haritanın dışında, uçak yolunun da ötesinde; deniz düzleminin üstündedir: deniz betonun üstünü örterdi */ _su.Gor(!bek); if (bek) gizli = true; _gizli = gizli; Isik(); _su.Altta(y < 0 && _a.Al(x, z) < 0);
            _sira.Clear(); for (int i = 0; i < _fener.Length; i++) { var f = _fener[i]; double dx = f.x + x, dy = f.y - y, dz = f.z - z, u = dx * dx + dy * dy + dz * dz; if (u < 4900) _sira.Add(new Vector2((float)u, i)); } _sira.Sort(Yakindan);
            for (int i = 0; i < Fener; i++) if (i < _sira.Count) { var f = _fener[(int)_sira[i].y]; f.w *= 1.25f * Mathf.Clamp01((4900 - _sira[i].x) / 1800); _yakin[i] = f; } else _yakin[i] = Vector4.zero; Shader.SetGlobalVectorArray(FenerNo, _yakin);
            Otlar(x, y, z, gizli ? 1e3f : hava, q); return !_eksik;
        }

        static Vector4 C(double[] a, double k) => new Vector4((float)(a[0] * k), (float)(a[1] * k), (float)(a[2] * k), 0);
        // buyuk.js guncelle (H15) + cnk1915.js guncelle
        void Isik()
        {
            var h = _d.Isik.Hesap; bool a = h.Kip > 0; _kip = a ? 1 : 0; double k = h.HemiG * .62; Shader.SetGlobalVector(Ufuk, C(h.Sis, k * (a ? .8 : 1.1))); Shader.SetGlobalVector(Tepe, C(h.Ust, k * (a ? .34 : .62))); Shader.SetGlobalVector(Gun, C(h.Gun, h.GunG * .34)); var y = new Vector3((float)h.Yon[0], (float)h.Yon[1] * (a ? .25f : 1f), (float)h.Yon[2]).normalized; Shader.SetGlobalVector(Yon, y);
            Shader.SetGlobalVector(Yap, C(h.Gun, h.GunG * .085)); Shader.SetGlobalVector(Gok, C(h.Ust, h.HemiG * .8)); Shader.SetGlobalVector(Pus, C(h.Sis, 1)); Shader.SetGlobalVector(Kopuk, C(h.Sis, h.HemiG * .30) + C(h.Ust, h.HemiG * .32)); /* gemi köpüğü (gemi1915.js uR) */ Shader.SetGlobalVector(Duman, C(h.Ust, h.HemiG * .75) + C(h.Gun, h.GunG * .18)); Shader.SetGlobalVector(Sis, new Vector4((float)h.SisYakin, (float)h.SisUzak, 0, 0));
        }

        float[] Kare(int i, int j)
        {
            _t.Clear(); bool sik = _ilk > _an8; Ot1915.Uret(i, j, _b, sik ? _an : _an8, sik ? 5 : 8, sik ? _om : _om8, _t); int n = _t.Count / Ot1915.Boy; var o = new float[n * 8]; for (int k = 0; k < n; k++) { int a = k * 8; double x = _t[a + 1], z = _t[a + 2]; o[a] = (float)_t[a]; o[a + 1] = (float)x; o[a + 2] = (float)_a.Al(x, z) - (_t[a] < IlkTas ? .04f : .03f); o[a + 3] = (float)z; o[a + 4] = (float)_t[a + 3]; o[a + 5] = (float)_t[a + 4]; o[a + 6] = (float)_t[a + 5]; o[a + 7] = (float)_t[a + 6]; } return o;
        }
        static Vector4 Renk(int t, float w, float su) { if (t >= IlkTas) return new Vector4(1, 1, 1, su); /* katı parça ton almaz */ float e = t == 0 ? .62f : 1; return new Vector4(w * e * (t == 0 ? .70f + (w - .98f) * .7f : 1 + (w - 1) * .3f), w * e * (t == 0 ? .88f : 1), w * e * (t == 0 ? 1.12f : .96f), su); }
        void Otlar(double x, double y, double z, float hava, float q)
        {
            if (_om == null) { _eksik = false; return; } q = Mathf.Clamp(q, .6f, 1.7f);
            if (hava > 22) { if (_ox < 1e8) { foreach (var o in _ot) foreach (var s in o.Sec) s.Sifirla(); _yeni = true; } _ox = 1e9; _eksik = false; return; }
            if (Math.Abs(x - _ox) + Math.Abs(z - _oz) < 4 && q == _oq && !_eksik) return; int ilk = q > 1.3f ? 260 : 150; if (ilk != _ilk) { _ilk = ilk; _otK.Clear(); } _ox = x; _oz = z; _oq = q; _eksik = false; _yeni = true; foreach (var o in _ot) foreach (var s in o.Sec) s.Sifirla();
            const int B = Ot1915.Kare; float r = OtR * q, ol = .8f * q; int hak = 10, kn = Mathf.CeilToInt(r / B), oi = (int)Math.Floor(x / B), oj = (int)Math.Floor(z / B);
            for (int hal = 0; hal <= kn; hal++) for (int j = -hal; j <= hal; j++) for (int i = -hal; i <= hal; i++) // yakından uzağa
                    {
                        if (Math.Max(Math.Abs(i), Math.Abs(j)) != hal) continue; double ax = (oi + i + .5) * B - x, az = (oj + j + .5) * B - z; if (ax * ax + az * az > (r + 8) * (r + 8)) continue; int k = (oj + j + 512) * 1024 + oi + i + 512;
                        if (!_otK.TryGetValue(k, out var L)) { if (hak-- <= 0) { _eksik = true; continue; } if (_otK.Count > OtKare) _otK.Clear(); _otK[k] = L = Kare(oi + i, oj + j); }
                        for (int c = 0; c < L.Length; c += 8)
                        {
                            int tr = (int)L[c]; var t = _ot[tr]; float px = L[c + 1], py = L[c + 2], pz = L[c + 3], s = L[c + 6], R = t.R * s, dx = px - (float)x, dz = pz - (float)z, dy = py - (float)y, d = Mathf.Max(0, Mathf.Sqrt(dx * dx + dy * dy + dz * dz) - R * .55f); if (d > r) continue;
                            float sc = s * t.S, cs = L[c + 4] * sc, sn = L[c + 5] * sc; var m = new Matrix4x4(new Vector4(cs, 0, sn, 0), new Vector4(0, sc, 0, 0), new Vector4(-sn, 0, cs, 0), new Vector4(-px, py, pz, 1)); t.Sec[d < (5 + R * 1.05f) * ol ? 0 : 1].Ekle(m, Renk(tr, L[c + 7], t.Su), new Vector4(-px, py + R * .4f, pz, R * 1.1f));
                        }
                        foreach (var o in _ot) foreach (var s in o.Sec) s.HucreBitti();
                    }
        }

        internal void Ciz(KameraSuzgeci f, bool kamera)
        {
            if (!_hazir) return; float t = HaritaIsik.Saat; Shader.SetGlobalVector(FenerRenk, new Vector4(1, .58f, .24f, 0) * ((.25f + .95f * _kip) * (1 + .045f * Mathf.Sin(t * 11) + .035f * Mathf.Sin(t * 17.3f + 1)))); _su.Kare(); if (_gizli) return;
            if (_om != null) for (int i = 0; i < OtTur; i++) for (int k = 0; k < Kademe; k++) { var o = _ot[i]; if (kamera || _yeni) o.Sec[k].Sec(f, o.L[k]); o.L[k].Ciz(f.Sinir, _katman, o.Ag[k], i < IlkTas ? _otM : _tasM, ShadowCastingMode.Off, true); } _yeni = false;
            if (_dumanL != null) _dumanL.Ciz(f.Sinir, _katman); if (_haleL != null) _haleL.Ciz(f.Sinir, _katman);
            if (_isildak != null && _isildakM != null && _kip > .3f) { _isildakB.SetVector(OrnekRenk, new Vector4(_kip, 0, 0, 0)); Graphics.RenderMesh(new RenderParams(_isildakM) { worldBounds = f.Sinir, matProps = _isildakB, layer = _katman, receiveShadows = false, shadowCastingMode = ShadowCastingMode.Off }, _isildak, 0, Matrix4x4.identity); }
        }

        internal void Bosalt() { _bitti = true; _hazir = false; _su.Bosalt(); if (_kare != null) UnityEngine.Object.Destroy(_kare); if (_isildak != null) UnityEngine.Object.Destroy(_isildak); _otK.Clear(); Shader.SetGlobalVectorArray(FenerNo, new Vector4[Fener]); }
    }
}
