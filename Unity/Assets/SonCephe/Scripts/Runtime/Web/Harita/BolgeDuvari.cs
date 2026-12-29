using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>Daralan bölgenin sahadaki yarı saydam duvarı (bolgeciz.js). Dairenin yerini maç kolu verir; burada yalnız çizilir.</summary>
    [DisallowMultipleComponent]
    public sealed class BolgeDuvari : MonoBehaviour
    {
        const int Dilim = 72; Mesh _ag; Material _m; Camera _kam; Vector3 _o; float _r; bool _acik, _buyuk; static readonly int Uz = Shader.PropertyToID("_Uz");

        internal void Kur(HaritaDunyasi d) { _buyuk = d.Bilgi.Buyuk; var m = d.Malzemeler != null ? d.Malzemeler.Al("bolge") : null; if (m == null) { enabled = false; return; } _m = new Material(m) { hideFlags = HideFlags.DontSave }; _ag = Silindir(); }
        /// <summary>Duvarı gösterir. merkez: Unity koordinatı, yaricap: metre.</summary>
        public void Goster(Vector3 merkez, float yaricap) { _o = merkez; _r = yaricap; _acik = yaricap > .5f; }
        public void Gizle() => _acik = false;

        void LateUpdate()
        {
            if (!_acik || _m == null) return; if (_kam == null) { _kam = Camera.main; if (_kam == null) return; } var p = _kam.transform.position;
            // kamera duvara görüş uzaklığından uzaksa hiç çizilmez
            float u = Mathf.Abs(Vector2.Distance(new Vector2(p.x, p.z), new Vector2(_o.x, _o.z)) - _r), uz = Mathf.Min(_kam.farClipPlane, _buyuk ? 1400f : 600f); if (u > uz) return; _m.SetFloat(Uz, uz);
            var m = Matrix4x4.TRS(new Vector3(_o.x, _buyuk ? Mathf.Max(0f, p.y) - 70f : -1f, _o.z), Quaternion.identity, new Vector3(_r, _buyuk ? 4f : 1f, _r));
            Graphics.RenderMesh(new RenderParams(_m) { worldBounds = new Bounds(p, Vector3.one * 3000f), layer = gameObject.layer, shadowCastingMode = ShadowCastingMode.Off }, _ag, 0, m);
        }
        static Mesh Silindir()
        {
            var v = new Vector3[(Dilim + 1) * 2]; var u = new Vector2[v.Length]; var t = new int[Dilim * 6]; for (int i = 0; i <= Dilim; i++) { float a = i * 2f * Mathf.PI / Dilim; v[i * 2] = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); v[i * 2 + 1] = v[i * 2] + Vector3.up * 60f; u[i * 2 + 1] = Vector2.up; }
            for (int i = 0; i < Dilim; i++) { int k = i * 6, a = i * 2; t[k] = a; t[k + 1] = a + 1; t[k + 2] = a + 2; t[k + 3] = a + 2; t[k + 4] = a + 1; t[k + 5] = a + 3; }
            var m = new Mesh { name = "bolge_duvari", hideFlags = HideFlags.DontSave, vertices = v, uv = u, triangles = t }; m.UploadMeshData(true); return m;
        }
        void OnDestroy() { if (_ag != null) Destroy(_ag); if (_m != null) Destroy(_m); }
    }
}
