using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Firavun Selamı'nın yer halkası ve yükselen kumu (Aksesuar/firavun_isik). Kare işi yoktur; KarakterGorunum.FiravunSelami sürer.</summary>
    public sealed class FiravunIsik : MonoBehaviour
    {
        const string Adres = "Aksesuar/firavun_isik"; static readonly int Isik = Shader.PropertyToID("_Isik");
        Transform _halka; Renderer[] _r; MaterialPropertyBlock _b; bool _alindi;

        public static FiravunIsik Kur(Transform kok) { var o = new GameObject("FiravunIsik"); o.transform.SetParent(kok, false); var f = o.AddComponent<FiravunIsik>(); _ = f.Yukle(); return f; }

        async Task Yukle()
        {
            var g = await Icerik.Al<GameObject>(Adres); if (g == null) return; if (this == null) { Icerik.Birak<GameObject>(Adres); return; }
            _alindi = true; var o = Instantiate(g, transform, false); _r = o.GetComponentsInChildren<Renderer>(true); _b = new MaterialPropertyBlock();
            foreach (var r in _r) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.enabled = false; if (r.name == "Halka") _halka = r.transform; }
        }

        internal void Ayarla(float t, float guc, float olcek)
        {
            if (_r == null) return; _b.SetVector(Isik, new Vector4(t, guc, 0f, 0f)); foreach (var r in _r) { r.enabled = guc > 0f; r.SetPropertyBlock(_b); }
            if (_halka != null) { _halka.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(t * 1.15f), 0f); _halka.localScale = Vector3.one * olcek; }
        }
        void OnDestroy() { if (_alindi) Icerik.Birak<GameObject>(Adres); }
    }
}
