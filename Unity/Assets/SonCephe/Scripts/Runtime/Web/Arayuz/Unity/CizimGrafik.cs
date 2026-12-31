using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Serbest çizim (Dugum.cizim): mini harita, pusula, daire ve çizgiler. Resimliyse u, v o resmin üstündedir.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CizimGrafik : ResimTabani
    {
        Dugum d; float saydam = 1; SekilAgi on;
        // Çizerken başka düğümlere (yazı havuzu) dokunan çizim, Unity ağları kurmaya başlamadan hesaplanır: o sırada gelen yazı değişikliğini motor reddeder ve yazı hiç çizilmez.
        internal void Yaz(Dugum dugum, float s) { d = dugum; saydam = s; if (d.onden && d.cizim != null) { if (on == null) on = new SekilAgi(); on.Temizle(); d.cizim(d, on, KutuGrafik.Piksel(this)); if (s < 1) for (int i = 0; i < on.nokta.Count; i++) { var n = on.nokta[i]; n.c = n.c.Alfa(s); on.nokta[i] = n; } } SetVerticesDirty(); }
        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper vh)
        {
            vh.Clear(); if (d == null || d.cizim == null || adres != null && doku == null) return; if (d.onden) { if (on != null) KutuGrafik.Dok(vh, rectTransform, on); return; } var ag = KutuGrafik.Ag; ag.Temizle(); d.cizim(d, ag, KutuGrafik.Piksel(this));
            if (saydam < 1) for (int i = 0; i < ag.nokta.Count; i++) { var n = ag.nokta[i]; n.c = n.c.Alfa(saydam); ag.nokta[i] = n; }
            KutuGrafik.Dok(vh, rectTransform);
        }
    }
}
