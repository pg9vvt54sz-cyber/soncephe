using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>Görüş alanı elemesi: küre altı düzleme bakar. Kamera kıpırdamadıysa Yenile false döner, eski seçim çizilir.</summary>
    internal sealed class KameraSuzgeci
    {
        readonly Plane[] _p = new Plane[6]; readonly Vector4[] _d = new Vector4[6]; Matrix4x4 _son; bool _var; internal Vector3 Yer; internal Bounds Sinir;
        /// <summary>true: kamera kıpırdadı.</summary>
        internal bool Yenile(Camera k)
        {
            var m = k.projectionMatrix * k.worldToCameraMatrix; if (_var && m == _son) return false; _son = m; _var = true; Yer = k.transform.position; GeometryUtility.CalculateFrustumPlanes(m, _p); for (int i = 0; i < 6; i++) { var n = _p[i].normal; _d[i] = new Vector4(n.x, n.y, n.z, _p[i].distance); }
            Sinir = new Bounds(Yer, Vector3.one * (k.farClipPlane * 2 + 200)); return true;
        }
        /// <summary>0 dışarıda, 1 kenarda, 2 tamamen içeride.</summary>
        internal int Kure(float x, float y, float z, float r)
        {
            int s = 2; for (int i = 0; i < 6; i++) { float u = _d[i].x * x + _d[i].y * y + _d[i].z * z + _d[i].w; if (u < -r) return 0; if (u < r) s = 1; } return s;
        }
    }
}
