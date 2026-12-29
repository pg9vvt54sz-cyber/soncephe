using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Savas
{
    /// <summary>İç içe halkalar arasında renk geçişi: dürbünün karanlık çevresi, bulanıklık ve sis perdesi, camın kararması. Yarıçaplar birim dairededir; boyu localScale verir. Ağ bir kez kurulur.</summary>
    [RequireComponent(typeof(CanvasRenderer)), DisallowMultipleComponent]
    public sealed class HalkaGrafik : MaskableGraphic
    {
        const int N = 72; float[] _r = { 0f, 1f }; Color[] _c = { Color.white, Color.white };
        /// <summary>r: artan yarıçaplar; ilki 0'dan büyükse ortası boş kalır.</summary>
        public void Kur(float[] r, Color[] c) { _r = r; _c = c; SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper v)
        {
            v.Clear(); for (int i = 0; i < _r.Length; i++) for (int j = 0; j <= N; j++) { float a = j * Mathf.PI * 2f / N; v.AddVert(new Vector3(Mathf.Cos(a) * _r[i], Mathf.Sin(a) * _r[i]), _c[i], Vector2.zero); }
            for (int i = 0; i + 1 < _r.Length; i++) for (int j = 0; j < N; j++) { int o = i * (N + 1) + j, u = o + N + 1; v.AddTriangle(o, u, u + 1); v.AddTriangle(o, u + 1, o + 1); }
        }
    }
}
