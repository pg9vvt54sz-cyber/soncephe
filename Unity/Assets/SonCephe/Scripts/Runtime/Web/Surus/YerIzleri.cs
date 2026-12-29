using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Surus
{
    /// <summary>Yere yapışan palet ve lastik izi (tank52.js izBirak): 700 parça, 46 saniyede silinir, tek çizim. Yalnız yeni parça yazılınca ağ güncellenir.</summary>
    public sealed class YerIzleri
    {
        public const int EnCok = 700; public const float Adim = .45f, Boy = 10.88f / 64f, Omur = 46f;
        struct Kose { public Vector3 p; public Vector2 uv, z; }
        static readonly VertexAttributeDescriptor[] s_Bicim = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2) }; static readonly int kSaat = Shader.PropertyToID("_Saat");
        readonly Kose[] _k = new Kose[EnCok * 4]; int _n, _i, _az = int.MaxValue, _cok = -1; float _son = -99f; Mesh _ag; MeshRenderer _c; MaterialPropertyBlock _m;
        /// <summary>Bir tekerin ya da paletin bıraktığı izin son noktası.</summary>
        public sealed class Uc { public bool var_; public float x, z, d; public Vector3 a, b; }

        internal void Kur(Transform ust)
        {
            _ag = new Mesh { name = "YerIzi", bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f) }; _ag.MarkDynamic(); _ag.SetVertexBufferParams(EnCok * 4, s_Bicim); var I = new ushort[EnCok * 6]; for (int i = 0; i < EnCok; i++) { int q = i * 4, j = i * 6; I[j] = (ushort)q; I[j + 1] = (ushort)(q + 1); I[j + 2] = (ushort)(q + 2); I[j + 3] = (ushort)(q + 2); I[j + 4] = (ushort)(q + 1); I[j + 5] = (ushort)(q + 3); }
            _ag.SetIndexBufferParams(EnCok * 6, IndexFormat.UInt16); _ag.SetIndexBufferData(I, 0, 0, I.Length, (MeshUpdateFlags)15); _ag.subMeshCount = 1; var g = new GameObject("YerIzi"); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = _ag; _c = g.AddComponent<MeshRenderer>(); _c.shadowCastingMode = ShadowCastingMode.Off; _c.receiveShadows = false; _c.lightProbeUsage = LightProbeUsage.Off; _c.reflectionProbeUsage = ReflectionProbeUsage.Off; _c.enabled = false; _m = new MaterialPropertyBlock(); _ = Yukle();
        }
        async Task Yukle() { var m = await Icerik.Al<Material>("Malzeme/Surus_Iz"); if (_c != null) _c.sharedMaterial = m; }
        internal void Sil() { if (_ag != null) Object.Destroy(_ag); }
        public void Temizle() { _n = _i = 0; if (_c != null) _c.enabled = false; }

        /// <summary>İzi web konumuna (x, z) uzatır. sx, sz: ize dik yön (web); yari: yarım genişlik; koyu: 0–1.</summary>
        public void Uzat(Uc u, ISurusDunyasi d, double x, double y, double z, double sx, double sz, double yari, float koyu)
        {
            float X = (float)x, Z = (float)z, L = Mathf.Sqrt((X - u.x) * (X - u.x) + (Z - u.z) * (Z - u.z)); if (u.var_ && L > 3f) { u.var_ = false; return; } if (u.var_ && L < Adim) return;
            double ax = x + sx * yari, az = z + sz * yari, bx = x - sx * yari, bz = z - sz * yari; var a = new Vector3(-(float)ax, (float)d.Zemin(ax, az, y + 1) + .025f, (float)az); var b = new Vector3(-(float)bx, (float)d.Zemin(bx, bz, y + 1) + .025f, (float)bz); bool on = u.var_; float eskiD = u.d; Vector3 ea = u.a, eb = u.b; u.var_ = true; u.x = X; u.z = Z; u.d = on ? eskiD + L : 0f; u.a = a; u.b = b; if (!on || Mathf.Abs(a.y - ea.y) > .5f) return;
            float t = Time.time, v0 = eskiD / (Boy * 2f), v1 = u.d / (Boy * 2f), k0 = Mathf.Floor(v0); v0 -= k0; v1 -= k0; int q = _i * 4; Yaz(q, ea, 0f, v0, t, koyu); Yaz(q + 1, eb, 1f, v0, t, koyu); Yaz(q + 2, a, 0f, v1, t, koyu); Yaz(q + 3, b, 1f, v1, t, koyu); if (q < _az) _az = q; if (q + 4 > _cok) _cok = q + 4; _i = (_i + 1) % EnCok; if (_n < EnCok) _n++; _son = t;
        }
        void Yaz(int i, Vector3 p, float u, float v, float t, float k) { _k[i].p = p; _k[i].uv = new Vector2(u, v); _k[i].z = new Vector2(t, .46f * k); }
        internal void Kare()
        {
            if (_c == null || _c.sharedMaterial == null) return; if (Time.time - _son > Omur) { if (_c.enabled) Temizle(); return; }
            if (_cok > _az) { _ag.SetVertexBufferData(_k, _az, _az, _cok - _az, 0, (MeshUpdateFlags)15); _ag.SetSubMesh(0, new SubMeshDescriptor(0, _n * 6), (MeshUpdateFlags)15); _az = int.MaxValue; _cok = -1; } _m.SetFloat(kSaat, Time.time); _c.SetPropertyBlock(_m); _c.enabled = _n > 0;
        }
    }
}
