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
        Vector3 _golgeYon; float _golgeUzak; bool _golgeVar;
        /// <summary>
        /// Gölge haritasına kimin gireceği. mesafe: URP gölge mesafesi (0: gölge kapalı, eksi: bilinmiyor → eleme yapılmaz). yon: ışığın gittiği yön.
        /// Uzaklık, gölge haritasının kapsadığı en uzak görünür noktadır: harita, görüş alanının mesafeye kadarki dilimini saran küreyi kaplar.
        /// </summary>
        internal void Golge(float mesafe, Vector3 yon, float yariDusey, float enBoy)
        {
            _golgeVar = mesafe >= 0f && yon.sqrMagnitude > .5f; if (!_golgeVar) return; _golgeYon = yon.normalized; if (mesafe == 0f) { _golgeUzak = -1f; return; }
            float t = Mathf.Tan(Mathf.Clamp(yariDusey, 1f, 80f) * Mathf.Deg2Rad), k2 = t * t * (1f + enBoy * enBoy); _golgeUzak = mesafe * (1f + (k2 < 1f ? k2 : Mathf.Sqrt(k2))) + 4f;
        }
        /// <summary>false: bu kürenin gölgesi, gölgenin görüldüğü hiçbir yere düşmez (gölge haritasına çizilmesi boşa gider).</summary>
        internal bool GolgeDuser(float x, float y, float z, float r)
        {
            if (!_golgeVar) return true; if (_golgeUzak < 0f) return false;
            x = Yer.x - x; y = Yer.y - y; z = Yer.z - z; float t = x * _golgeYon.x + y * _golgeYon.y + z * _golgeYon.z; if (t > 0f) { x -= _golgeYon.x * t; y -= _golgeYon.y * t; z -= _golgeYon.z * t; }
            r += _golgeUzak; return x * x + y * y + z * z <= r * r;
        }
        /// <summary>0 dışarıda, 1 kenarda, 2 tamamen içeride.</summary>
        internal int Kure(float x, float y, float z, float r)
        {
            int s = 2; for (int i = 0; i < 6; i++) { float u = _d[i].x * x + _d[i].y * y + _d[i].z * z + _d[i].w; if (u < -r) return 0; if (u < r) s = 1; } return s;
        }
    }
}
