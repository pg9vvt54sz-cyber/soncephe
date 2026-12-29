using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Arac;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Turbo alevi, renkli iz, kıvılcım ve hızda beliren rüzgâr çizgileri (web/turboiz.js). Her görünümün kendi rengi ve biçimi vardır (Veri/turboiz.json). Aynı anda en çok 6 araçta, 90 m'ye kadar.
    /// </summary>
    public sealed class TurboIzleri
    {
        sealed class Renk { public Color a, b, c; public int p, s; }
        sealed class Iz { public AracDurum v; public Transform kok; public string gor; public Renk T; public GameObject g; public Transform[] alev; public MeshRenderer[] am; public MeshRenderer serit; public float[] X; public float y, z, g0, r0, em; public bool on, motor, agir; }
        const int H = 9, R = 10, DIL = 14; static readonly int kIc = Shader.PropertyToID("_Ic"), kDis = Shader.PropertyToID("_Dis"), kGuc = Shader.PropertyToID("_Guc"), kSaat = Shader.PropertyToID("_Saat"), kKutu = Shader.PropertyToID("_Kutu"), kEg = Shader.PropertyToID("_Egzoz"), kAyar = Shader.PropertyToID("_Ayar");
        readonly Dictionary<string, Renk> _renk = new Dictionary<string, Renk>(); readonly List<Iz> _iz = new List<Iz>(6); Mesh _alev, _serit; Material _am, _sm; MaterialPropertyBlock _m; SurusEfekt _e; float _saat;

        internal void Kur(SurusEfekt e) { _e = e; _m = new MaterialPropertyBlock(); AglariKur(); _ = Yukle(); }
        async Task Yukle()
        {
            string t = await WebTablo.Metin("Veri/turboiz"); _am = await Icerik.Al<Material>("Malzeme/Surus_Alev"); _sm = await Icerik.Al<Material>("Malzeme/Surus_Serit"); if (t == null) return;
            foreach (var kv in WebTablo.Alt(WebTablo.Coz(t), "izler")) { var d = SCJson.O(kv.Value); _renk[kv.Key] = new Renk { a = C(d, "a"), b = C(d, "b"), c = C(d, "c"), p = Convert.ToInt32(SCJson.Get(d, "p")), s = Convert.ToInt32(SCJson.Get(d, "s")) }; }
        }
        static Color C(Dictionary<string, object> d, string k) => SurusEfekt.Hex(Convert.ToUInt32((string)SCJson.Get(d, k), 16));
        void AglariKur()
        {
            var p = new List<Vector3>(); var u = new List<Vector2>(); var ix = new List<int>(); // uca doğru incelen damla: z 0 → −1
            for (int i = 0; i <= H; i++) { float l = i / (float)H, r = Mathf.Pow(1f - l, .75f) * (.55f + 1.6f * l * Mathf.Exp(-3.2f * l)); for (int j = 0; j <= R; j++) { float a = j / (float)R * 6.28318f; p.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, -l)); u.Add(new Vector2(j / (float)R, l)); } }
            for (int i = 0; i < H; i++) for (int j = 0; j < R; j++) { int a = i * (R + 1) + j, b = a + R + 1; ix.Add(a); ix.Add(b); ix.Add(a + 1); ix.Add(a + 1); ix.Add(b); ix.Add(b + 1); } _alev = new Mesh { name = "TurboAlev" }; _alev.SetVertices(p); _alev.SetUVs(0, u); _alev.SetTriangles(ix, 0); _alev.UploadMeshData(true);
            var q = new List<Vector4>(); var s = new List<int>(); p.Clear(); for (int w = 0; w < 5; w++) for (int y = -1; y <= 1; y += 2) { int o = q.Count; for (int k = 0; k <= DIL; k++) { q.Add(new Vector4(k / (float)DIL, -1f, y, w)); q.Add(new Vector4(k / (float)DIL, 1f, y, w)); p.Add(Vector3.zero); p.Add(Vector3.zero); } for (int k = 0; k < DIL; k++) { int a = o + k * 2; s.Add(a); s.Add(a + 1); s.Add(a + 2); s.Add(a + 1); s.Add(a + 3); s.Add(a + 2); } }
            _serit = new Mesh { name = "TurboSerit" }; _serit.SetVertices(p); _serit.SetUVs(0, q); _serit.SetTriangles(s, 0); _serit.bounds = new Bounds(Vector3.zero, Vector3.one * 14f); _serit.UploadMeshData(true);
        }
        internal void Sil() { Temizle(); if (_alev != null) UnityEngine.Object.Destroy(_alev); if (_serit != null) UnityEngine.Object.Destroy(_serit); }
        public void Temizle() { for (int i = _iz.Count - 1; i >= 0; i--) Kaldir(i); }
        void Kaldir(int i) { var e = _iz[i]; if (e.g != null) UnityEngine.Object.Destroy(e.g); _iz.RemoveAt(i); }
        static float Ruzgar(AracDurum v) => v.can > 0 ? Mathf.Clamp01((float)(Math.Abs(v.speed) - 6) / 12f) : 0f;

        /// <summary>Aracın bu karedeki turbosu. kok: aracın yatan gövdesi (Yatma).</summary>
        public void Isaret(AracDurum v, Transform kok, bool on)
        {
            Iz e = null; for (int i = 0; i < _iz.Count; i++) if (ReferenceEquals(_iz[i].v, v)) { if (_iz[i].gor != v.gor || _iz[i].g == null) { Kaldir(i); break; } e = _iz[i]; break; }
            if (e == null) { if (!on && Ruzgar(v) < .02f || _iz.Count > 5 || _am == null || _sm == null || _renk.Count == 0 || (kok.position - SurusEfekt.KameraYeri).sqrMagnitude > 8100f) return; e = Ac(v, kok); } e.on = on;
        }
        Iz Ac(AracDurum v, Transform kok)
        {
            if (!_renk.TryGetValue(v.gor ?? "", out var T) && !_renk.TryGetValue(v.ad ?? "", out T)) T = _renk["Toros"]; bool mo = v.Motor, ag = v.Agir; float ol = Mathf.Max(.01f, kok.lossyScale.x), hx = (float)v.olcu.hx; // Yatma ölçekli köktedir, web'de iz ölçeğin içinde kalır
            var e = new Iz { v = v, kok = kok, gor = v.gor, T = T, motor = mo, agir = ag, X = mo ? new[] { .13f } : new[] { -.42f * hx, .42f * hx }, y = mo ? .42f : ag ? .75f : .34f, z = -(float)v.olcu.hz + .02f, g = new GameObject("TurboIzi") }; e.g.transform.SetParent(kok, false); e.alev = new Transform[e.X.Length]; e.am = new MeshRenderer[e.X.Length];
            for (int i = 0; i < e.X.Length; i++) { e.am[i] = Parca(e.g.transform, "Alev", _alev, _am); e.alev[i] = e.am[i].transform; e.alev[i].localPosition = new Vector3(-e.X[i], e.y, e.z); } e.serit = Parca(e.g.transform, "Serit", _serit, _sm);
            _m.Clear(); _m.SetColor(kIc, T.a); _m.SetColor(kDis, T.b); for (int i = 0; i < e.am.Length; i++) e.am[i].SetPropertyBlock(_m); _iz.Add(e); return e;
        }
        static MeshRenderer Parca(Transform u, string ad, Mesh m, Material k) { var g = new GameObject(ad); g.transform.SetParent(u, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = k; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.enabled = false; return r; }

        internal void Kare(float dt)
        {
            if (_iz.Count == 0) return; _saat = (_saat + dt) % 1000f; bool az = SurusEfekt.Az; Vector3 g = SurusEfekt.KameraYeri;
            for (int i = _iz.Count - 1; i >= 0; i--)
            {
                var e = _iz[i]; var v = e.v; if (e.kok == null || e.g == null || v.bozuk) { Kaldir(i); continue; } if (v.can <= 0) e.on = false; e.g0 += ((e.on ? 1f : 0f) - e.g0) * Mathf.Min(1f, dt * (e.on ? 9f : 7f)); e.r0 += (Ruzgar(v) * (e.on ? 1f : .62f) - e.r0) * Mathf.Min(1f, dt * 5f); float uz = (e.kok.position - g).sqrMagnitude; if (uz > 12100f || !e.on && e.g0 < .03f && e.r0 < .02f) { Kaldir(i); continue; }
                float b = (e.motor ? .7f : e.agir ? 1.5f : 1f) * e.g0; bool al = e.g0 > .03f; for (int k = 0; k < e.alev.Length; k++) { e.am[k].enabled = al; if (!al) continue; float r = (.17f + Random.value * .03f) * (e.agir ? 1.6f : e.motor ? .8f : 1f); e.alev[k].localScale = new Vector3(r, r, b * (1.05f + Random.value * .35f)); }
                if (al) { _m.Clear(); _m.SetColor(kIc, e.T.a); _m.SetColor(kDis, e.T.b); _m.SetFloat(kGuc, e.g0); _m.SetFloat(kSaat, _saat); for (int k = 0; k < e.am.Length; k++) e.am[k].SetPropertyBlock(_m); }
                bool sr = al || e.r0 > .02f; e.serit.enabled = sr; if (sr) { _m.Clear(); _m.SetColor(kIc, e.T.a); _m.SetColor(kDis, e.T.b); _m.SetVector(kKutu, new Vector4((float)v.olcu.hx, (float)v.olcu.hgt, (float)v.olcu.hz)); _m.SetVector(kEg, new Vector4(e.X[e.X.Length - 1], e.y, e.z, e.motor ? 1f : 0f)); _m.SetVector(kAyar, new Vector4(_saat, e.T.s, e.g0, e.r0)); e.serit.SetPropertyBlock(_m); }
                if (e.on && uz < 6400f) { e.em += dt * (az ? 26f : 60f) * (uz > 1600f ? .5f : 1f); while (e.em >= 1f) { e.em -= 1f; Kivilcim(e, e.X[Random.Range(0, e.X.Length)]); } }
            }
        }
        static float Q() => Random.value - .5f;
        void Kivilcim(Iz e, float x)
        {
            var v = e.v; float s = Mathf.Sin((float)v.yaw), c = Mathf.Cos((float)v.yaw), h = (float)v.speed * .80f; int p = e.T.p; float X = x + Q() * .16f, y = e.y + Q() * .12f, z = e.z - .15f - Random.value * .4f; var yer = new Vector3(-((float)v.pos.x + X * c + z * s), (float)v.pos.y + y, (float)v.pos.z - X * s + z * c); var hz = new Vector3(-(s * h + Q() * 1.8f), .4f + Random.value * 1.3f, c * h + Q() * 1.8f);
            _e.Kivilcim(p, yer, hz, .24f + Random.value * .22f, (p == 0 ? .52f : .20f + Random.value * .16f) * (e.agir ? 1.35f : 1f), p == 1 || p == 7 ? Q() * .9f : p == 4 ? Q() * .5f : Random.value * 6.28f, p == 1 || p == 4 ? Q() * 1.5f : Q() * 7f, Random.value < .45f ? e.T.b : Random.value < .6f ? e.T.a : e.T.c);
        }
    }
}
