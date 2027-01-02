using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Surus
{
    /// <summary>Havanın kırmızı atış yayı ve düşülecek yerin halkası (havan56.js cizgiYap, kurulu56.js halkaYap, halkaKoy). Yay cisimlerin arkasında kalır, halka her şeyin üstünde çizilir.</summary>
    internal sealed class AgirNisan
    {
        public const int N = 56; const int D = 48, HV = (D + 1) * 2 + (D + 2) * 2; readonly Vector3[] _yp = new Vector3[N * 2], _hp = new Vector3[HV]; readonly Color[] _hc = new Color[HV]; readonly Mesh _yay, _hal; readonly MeshRenderer _yr, _hr; readonly GameObject _g; Material _m; float _t; static readonly Color Kir = new Color(1f, .0176f, .007f); // 0xff2414, doğrusal

        public AgirNisan(Transform ust)
        {
            _g = new GameObject("AgirNisan"); _g.transform.SetParent(ust, false); _yay = Ag("Yay", out _yr); _hal = Ag("Halka", out _hr); var c = new Color[N * 2]; var I = new int[(N - 1) * 6]; for (int i = 0; i < N; i++) { float a = Mathf.Clamp01((i / (N - 1f) - .02f) / .1f) * .88f; c[i * 2] = c[i * 2 + 1] = new Color(1f, .09f, .07f, a); if (i < N - 1) { int q = i * 2, j = i * 6; I[j] = q; I[j + 1] = q + 1; I[j + 2] = q + 2; I[j + 3] = q + 1; I[j + 4] = q + 3; I[j + 5] = q + 2; } }
            _yay.vertices = _yp; _yay.colors = c; _yay.triangles = I; I = new int[D * 6 + D * 6]; int n = 0; for (int i = 0; i < D; i++) { int q = i * 2; I[n++] = q; I[n++] = q + 1; I[n++] = q + 2; I[n++] = q + 1; I[n++] = q + 3; I[n++] = q + 2; } for (int k = 0; k < 2; k++) { int b = (D + 1) * 2 + k * (D + 2); for (int i = 0; i < D; i++) { I[n++] = b; I[n++] = b + 1 + i; I[n++] = b + 2 + i; } }
            _hal.vertices = _hp; _hal.colors = _hc; _hal.triangles = I; _yay.bounds = _hal.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); Gizle(); _ = Yukle();
        }
        Mesh Ag(string ad, out MeshRenderer r) { var g = new GameObject(ad); g.transform.SetParent(_g.transform, false); var m = new Mesh { name = ad }; m.MarkDynamic(); g.AddComponent<MeshFilter>().sharedMesh = m; r = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return m; }
        async Task Yukle() { var m = await Icerik.Al<Material>("Malzeme/Surus_Nisan"); if (m == null || _yr == null) return; _hr.sharedMaterial = m; _m = new Material(m) { name = "Surus_NisanYay" }; _m.SetFloat("_ZTest", (float)CompareFunction.LessEqual); _yr.sharedMaterial = _m; }
        public void Sil() { if (_m != null) Object.Destroy(_m); Object.Destroy(_yay); Object.Destroy(_hal); Object.Destroy(_g); Icerik.Birak<Material>("Malzeme/Surus_Nisan"); }
        public void Gizle() { _yr.enabled = _hr.enabled = false; }
        public void HalkaGizle() => _hr.enabled = false; public void YayGizle() => _yr.enabled = false;

        /// <summary>Yayın i. noktası: p yer, t gidiş yönü, k kamera.</summary>
        public void Nokta(int i, Vector3 p, Vector3 t, Vector3 k) { float f = i / (N - 1f); var e = k - p; float uz = e.magnitude; var y = Vector3.Cross(t, e).normalized * (Mathf.Min(.55f, .014f + uz * .0042f) * (.42f + .58f * f)); _yp[i * 2] = p + y; _yp[i * 2 + 1] = p - y; }
        public void YayBitti() { _yay.vertices = _yp; _yay.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); _yr.enabled = _m != null; }

        /// <summary>Halkayı koyar; uzaktaki halka kameraya doğru yatar ve ekranda küçülmez. Kameraya uzaklığı döndürür.</summary>
        public float Halka(Vector3 p, Vector3 kam, float fov, float r, float dt)
        {
            var a = kam - p; float uz = a.magnitude; a.y = 0f; a.Normalize(); var q = Quaternion.FromToRotation(Vector3.forward, (Vector3.up + a * Mathf.Clamp((uz - 40f) / 160f, 0f, .75f)).normalized); float b = Mathf.Max(r * .8f, uz * .034f * Mathf.Tan(fov * Mathf.Deg2Rad * .5f) / .47f); _t += dt; float s = .24f + .10f * Mathf.Sin(_t * 6f); int n = 0;
            for (int i = 0; i <= D; i++) { var y = Yon(i); Koy(ref n, p + q * (y * (.86f * b)), .95f); Koy(ref n, p + q * (y * b), .95f); } for (int k = 0; k < 2; k++) { float c = k == 0 ? .86f : .09f, al = k == 0 ? s : .95f; Koy(ref n, p, al); for (int i = 0; i <= D; i++) Koy(ref n, p + q * (Yon(i) * (c * b)), al); }
            _hal.vertices = _hp; _hal.colors = _hc; _hal.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); _hr.enabled = _hr.sharedMaterial != null; return uz;
        }
        static Vector3 Yon(int i) { float a = i / (float)D * Mathf.PI * 2f; return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); }
        void Koy(ref int n, Vector3 p, float a) { _hp[n] = p; _hc[n++] = new Color(Kir.r, Kir.g, Kir.b, a); }
    }
}
