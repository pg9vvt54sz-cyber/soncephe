using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// 3B rütbe rozeti: on rozetin resmi (Arayuz/Rutbe/rozet4, 5×2) arkasında kalınlık katmanlarıyla ve dönüşe göre yüzeyinde kayan ışıkla döner.
    /// </summary>
    sealed class RozetModeli
    {
        Transform _don; Material _m; Mesh _ag; bool _donus, _bitti; float _t, _ek, _surdu; string _doku, _mal;

        public static async Task<RozetModeli> Kur(Transform ust, int grup, bool donus) { if (grup < 0 || grup > 9) return null; var r = new RozetModeli { _donus = donus, _don = new GameObject("Rozet").transform }; r._don.SetParent(ust, false); r._don.localScale = Vector3.one * (donus ? .35f : 1f); if (await r.Resimli(grup)) return r; r.Kapat(); return null; }
        async Task<bool> Resimli(int no)
        {
            var t = await Icerik.Al<Texture2D>("Arayuz/Rutbe/rozet4"); if (t == null) return false; _doku = "Arayuz/Rutbe/rozet4"; var m = await Icerik.Al<Material>("Malzeme/Rozet_Resim"); if (m == null) return false; _mal = "Malzeme/Rozet_Resim"; if (_bitti || _don == null) return false; _m = new Material(m) { hideFlags = HideFlags.DontSave }; _m.SetTexture("_BaseMap", t);
            var P = new Vector3[40]; var U = new Vector2[40]; var C = new Color[40]; var I = new int[60]; float u0 = no % 5 * .2f, v0 = no < 5 ? .5f : 0f; for (int k = 0; k < 10; k++) for (int j = 0; j < 4; j++) { int n = k * 4 + j; float x = j == 1 || j == 2 ? 1f : 0f, y = j > 1 ? 1f : 0f; P[n] = new Vector3(1f - 2f * x, 2f * y - 1f, -(9 - k) * .012f); U[n] = new Vector2(u0 + x * .2f, v0 + y * .5f); C[n] = k < 9 ? Color.red : Color.black; }
            for (int k = 0; k < 10; k++) { int a = k * 6, b = k * 4; I[a] = b; I[a + 1] = b + 1; I[a + 2] = b + 2; I[a + 3] = b; I[a + 4] = b + 2; I[a + 5] = b + 3; } _ag = new Mesh { name = "Rozet", hideFlags = HideFlags.DontSave, vertices = P, uv = U, colors = C, triangles = I }; _ag.RecalculateBounds(); var o = new GameObject("Resim"); o.transform.SetParent(_don, false); o.AddComponent<MeshFilter>().sharedMesh = _ag; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = _m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; return true;
        }

        public void Cevir(float dx) { _ek += dx * .012f; _surdu = 1.6f; }
        static float Yumusak(float t) => t <= 0f ? 0f : t >= 1f ? 1f : 1f - (1f - t) * (1f - t) * (1f - t);
        public void Kare(float dt)
        {
            _t += dt; _surdu = Mathf.Max(0f, _surdu - dt); if (_surdu <= 0f) _ek *= Mathf.Exp(-dt * 2.2f); float y = (_donus ? (1f - Yumusak(_t / 1.5f)) * -Mathf.PI * 4f : 0f) + Mathf.Sin(_t * .75f) * .5f + _ek; y -= Mathf.Round(y / Mathf.PI) * Mathf.PI;   // arka yüz görünmez
            _don.localRotation = Quaternion.AngleAxis(Mathf.Sin(_t * .5f) * .05f * Mathf.Rad2Deg, Vector3.right) * Quaternion.Euler(0f, WebKoordinat.Yon(y), 0f); _don.localScale = Vector3.one * (_donus ? .35f + .65f * Yumusak(_t / .7f) : 1f); if (_m != null) _m.SetFloat("_Don", y);
        }
        public void Kapat() { if (_bitti) return; _bitti = true; if (_don != null) Object.Destroy(_don.gameObject); if (_m != null) Object.Destroy(_m); if (_ag != null) Object.Destroy(_ag); if (_doku != null) Icerik.Birak<Texture2D>(_doku); if (_mal != null) Icerik.Birak<Material>(_mal); }
    }
}
