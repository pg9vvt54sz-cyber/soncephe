using System;
using System.Threading.Tasks;
using SonCephe.Web.Savas;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Bir kişinin Fatih girişi (web/fatihgir.js): yolu, klipleri ve ışıkları (iki halka, ışık sütunu, 110 kıvılcım; tek ağ). Bitince kendini siler.</summary>
    public sealed class FatihGirisi
    {
        const int N = 110; const string Mal = "Malzeme/Lobi_Isilti"; static Texture2D s_Doku;
        public readonly LobiKisi Kisi; public readonly bool Ben; public bool Bitti { get; private set; }
        float _t; int _faz = -1; float _indi = -1f, _iz; readonly Transform _ust; GameObject _o; Mesh _ag; Material _m; bool _al; readonly Vector3[] _p = new Vector3[N], _v = new Vector3[N]; readonly float[] _om = new float[N]; int _i; readonly System.Random _r = new System.Random();
        readonly Vector3[] _yer = new Vector3[(N + 3) * 4]; readonly Color[] _renk = new Color[(N + 3) * 4];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() => s_Doku = null;
        public FatihGirisi(LobiKisi k, bool ben, Transform ust) { Kisi = k; Ben = ben; _ust = ust; if (!EfektYonetici.Az) _ = Kur(); }

        // tek doku: solda halka, ortada nokta, sağda ışık sütunu (tuval çizimleriyle aynı eğriler)
        static Texture2D Doku()
        {
            if (s_Doku != null) return s_Doku; const int B = 128; var c = new Color32[B * 3 * B]; float[][] H = { new[] { 0f, 190, 60, .1f }, new[] { .62f, 190, 60, .16f }, new[] { .8f, 236, 170, 1f }, new[] { .88f, 170, 40, .6f }, new[] { 1f, 140, 0, 0f } }, K = { new[] { 0f, 250, 225, 1f }, new[] { .35f, 200, 80, .9f }, new[] { 1f, 140, 0, 0f } };
            for (int y = 0; y < B; y++) for (int x = 0; x < B; x++)
                {
                    float u = (x + .5f) / B * 2f - 1f, w = (y + .5f) / B * 2f - 1f, r = Mathf.Sqrt(u * u + w * w); c[y * B * 3 + x] = Gec(H, r); c[y * B * 3 + B + x] = Gec(K, r); float v = (y + .5f) / B, a = Mathf.Exp(-u * u * 7f) * (1f - u * u) * Mathf.Pow(1f - v, 1.5f) * Mathf.Min(1f, v * 14f) * (.72f + .28f * Mathf.Sin(u * 19f) * Mathf.Cos(u * 7f)); a = Mathf.Max(0f, a);
                    c[y * B * 3 + B * 2 + x] = new Color32(255, (byte)Mathf.Min(255f, 196f + 50f * a), (byte)Mathf.Min(255f, 90f + 130f * a * a), (byte)(255f * Mathf.Min(1f, a * 1.15f)));
                }
            s_Doku = new Texture2D(B * 3, B, TextureFormat.RGBA32, false, false) { name = "FatihIsigi", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp }; s_Doku.SetPixels32(c); s_Doku.Apply(false, true); return s_Doku;
        }
        static Color32 Gec(float[][] d, float r) { if (r >= 1f) return new Color32(255, 140, 0, 0); int i = 1; while (i < d.Length - 1 && r > d[i][0]) i++; float k = Mathf.InverseLerp(d[i - 1][0], d[i][0], r); return new Color32(255, (byte)Mathf.Lerp(d[i - 1][1], d[i][1], k), (byte)Mathf.Lerp(d[i - 1][2], d[i][2], k), (byte)(255f * Mathf.Lerp(d[i - 1][3], d[i][3], k))); }

        async Task Kur()
        {
            var m = await Icerik.Al<Material>(Mal); if (m == null) return; if (Bitti) { Icerik.Birak<Material>(Mal); return; } _al = true; _m = new Material(m) { hideFlags = HideFlags.DontSave }; _m.SetTexture("_BaseMap", Doku()); _o = new GameObject("FatihIsigi"); _o.transform.SetParent(_ust, false); _ag = new Mesh { name = "FatihIsigi", hideFlags = HideFlags.DontSave }; _ag.MarkDynamic();
            int n = N + 3; var uv = new Vector2[n * 4]; var u3 = new int[n * 6]; for (int i = 0; i < n; i++) { float a = i < 2 ? 0f : i == 2 ? 2f : 1f, k = .004f; uv[i * 4] = new Vector2((a + k) / 3f, 0f); uv[i * 4 + 1] = new Vector2((a + k) / 3f, 1f); uv[i * 4 + 2] = new Vector2((a + 1f - k) / 3f, 1f); uv[i * 4 + 3] = new Vector2((a + 1f - k) / 3f, 0f); int t = i * 6, v = i * 4; u3[t] = v; u3[t + 1] = v + 1; u3[t + 2] = v + 2; u3[t + 3] = v; u3[t + 4] = v + 2; u3[t + 5] = v + 3; }
            _ag.vertices = _yer; _ag.uv = uv; _ag.colors = _renk; _ag.triangles = u3; _ag.bounds = new Bounds(Vector3.zero, Vector3.one * 40f); _o.AddComponent<MeshFilter>().sharedMesh = _ag; var r = _o.AddComponent<MeshRenderer>(); r.sharedMaterial = _m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
        }

        void Kiv(Vector3 p, Vector3 v, float o) { int i = _i++ % N; _p[i] = p; _v[i] = v; _om[i] = o; }
        float R => (float)_r.NextDouble();

        /// <summary>x, z, yon: kişinin duracağı yer (web ekseni). false: bitti.</summary>
        public bool Kare(float dt, float x, float z, float yon, Transform kamera)
        {
            if (Bitti) return false; if (_t >= FatihYolu.Son) { Kapat(); return false; } if (!Kisi.Hazir) return true;
            int faz = FatihYolu.Faz(_t); if (faz != _faz) { bool ilk = _faz < 0; _faz = faz; _ = Kisi.Oyna(FatihYolu.Klip[faz], faz == 2 ? FatihYolu.Selam : 9f, ilk ? 0f : .14f); if (faz == 2) { _indi = _t; for (int i = 0; i < 64; i++) { float a = i / 64f * 6.283f, h = 1.1f + R * 2.2f; Kiv(new Vector3(x + Mathf.Cos(a) * .3f, .06f, z + Mathf.Sin(a) * .3f), new Vector3(Mathf.Cos(a) * h, 1.2f + R * 3.4f, Mathf.Sin(a) * h), .7f + R * .6f); } } }
            _t += dt; FatihYolu.Yer(_t, x, z, yon, out float px, out float pz, out float y); Kisi.Yer.localPosition = WebKoordinat.Nokta(px, 0f, pz); Kisi.Yer.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(y), 0f); if (_o == null) return true;
            if (_t < FatihYolu.Kos + FatihYolu.Tak * .6f && (_iz += dt) > .022f) { _iz = 0f; for (int i = 0; i < 2; i++) Kiv(new Vector3(px + (R - .5f) * .3f, .1f + R * 1.3f, pz - .15f), new Vector3((R - .5f) * .3f, .25f + R * .4f, -.4f), .45f + R * .3f); }
            float q = _indi >= 0f ? _t - _indi : -1f; Array.Clear(_renk, 0, _renk.Length);
            for (int i = 0; i < 2; i++) { float u = (q - i * .16f) / (i == 1 ? 1.1f : .75f); if (q < 0f || u <= 0f || u >= 1f) continue; float s = (.4f + (1f - (1f - u) * (1f - u) * (1f - u)) * (i == 1 ? 3.4f : 2.5f)) / 2f; Dort(i, new Vector3(x, .02f, z), new Vector3(s, 0f, 0f), new Vector3(0f, 0f, s), (1f - u) * .95f); }
            var sag = kamera.right; var ust = kamera.up; sag.x = -sag.x; ust.x = -ust.x;   // web ekseni
            if (q >= 0f && q < 1.7f) { float en = (1.7f + q * .5f) / 2f, h = 3.6f * Mathf.Min(1f, .25f + q * 5f) / 2f; Dort(2, new Vector3(x, h - .05f, z - .25f), sag * en, new Vector3(0f, h, 0f), Mathf.Min(1f, 1.25f * (1f - q / 1.7f))); }
            for (int i = 0; i < N; i++) { if (_om[i] <= 0f) continue; _om[i] -= dt; if (_om[i] <= 0f) continue; _v[i].y -= (_indi > 0f ? 5.2f : .2f) * dt; _p[i] += _v[i] * dt; if (_p[i].y < .02f) { _p[i].y = .02f; _v[i].y *= -.35f; } Dort(3 + i, _p[i], sag * .065f, ust * .065f, 1f); }
            _ag.vertices = _yer; _ag.colors = _renk; return true;
        }
        void Dort(int i, Vector3 o, Vector3 a, Vector3 b, float alfa) { int k = i * 4; _yer[k] = WebKoordinat.Nokta(o - a - b); _yer[k + 1] = WebKoordinat.Nokta(o - a + b); _yer[k + 2] = WebKoordinat.Nokta(o + a + b); _yer[k + 3] = WebKoordinat.Nokta(o + a - b); var c = new Color(1f, 1f, 1f, alfa); _renk[k] = _renk[k + 1] = _renk[k + 2] = _renk[k + 3] = c; }

        public void Kapat() { if (Bitti) return; Bitti = true; Kisi.Dur(.4f); if (_o != null) UnityEngine.Object.Destroy(_o); if (_ag != null) UnityEngine.Object.Destroy(_ag); if (_m != null) UnityEngine.Object.Destroy(_m); if (_al) Icerik.Birak<Material>(Mal); _al = false; }
    }
}
