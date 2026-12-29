using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Serbest çizim (Dugum.cizim): mini harita, pusula, daire ve çizgiler. Resimliyse u, v o resmin üstündedir.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CizimGrafik : ResimTabani
    {
        Dugum d; float saydam = 1;
        internal void Yaz(Dugum dugum, float s) { d = dugum; saydam = s; SetVerticesDirty(); }
        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
        {
            vh.Clear(); if (d == null || d.cizim == null || adres != null && doku == null) return; var ag = KutuGrafik.Ag; ag.Temizle(); d.cizim(d, ag, KutuGrafik.Piksel(this));
            if (saydam < 1) for (int i = 0; i < ag.nokta.Count; i++) { var n = ag.nokta[i]; n.c = n.c.Alfa(saydam); ag.nokta[i] = n; }
            KutuGrafik.Dok(vh, rectTransform);
        }
    }
}
