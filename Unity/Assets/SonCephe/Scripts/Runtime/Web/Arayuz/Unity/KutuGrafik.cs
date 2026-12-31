using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Bir düğümün kutusu: zemin, geçiş, kenarlık, köşe, gölge. Hepsi tek ağ, doku yok; bütün kutular aynı malzemeyi paylaşır.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class KutuGrafik : MaskableGraphic
    {
        internal static readonly SekilAgi Ag = new SekilAgi();
        Dugum d; float saydam = 1;

        internal void Yaz(Dugum dugum, float s) { d = dugum; saydam = s; SetVerticesDirty(); }
        /// <summary>Ağ yenilenmeden kaynağı değiştirir (görünüş aynı).</summary>
        internal void Degis(Dugum dugum) => d = dugum;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (d == null) return; Ag.Temizle(); Sekil.Kutu(d, Ag, Piksel(this), saydam); Dok(vh, rectTransform);
        }
        internal static float Piksel(Graphic g) { var c = g.canvas; float s = c != null ? c.rootCanvas.scaleFactor : 1; return s > .01f ? 1 / s : 1; }
        /// <summary>Ortak ağı sol üst köşeli, y aşağı düzenden RectTransform'un düzenine döker.</summary>
        internal static void Dok(VertexHelper vh, RectTransform rt) => Dok(vh, rt, Ag);
        internal static void Dok(VertexHelper vh, RectTransform rt, SekilAgi ag)
        {
            var r = rt.rect; var N = ag.nokta; var U = ag.ucgen; if (N.Count > 64000) return; var v = UIVertex.simpleVert;
            for (int i = 0; i < N.Count; i++) { var p = N[i]; v.position = new Vector3(r.xMin + p.x, r.yMax - p.y); v.color = RenkUyum.Cevir(p.c); v.uv0 = new Vector4(p.u, 1 - p.v); vh.AddVert(v); }
            for (int i = 0; i < U.Count; i += 3) vh.AddTriangle(U[i], U[i + 1], U[i + 2]);
        }
    }
}
