using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Resim, atlas simgesi ya da 3B görüntü (RenderTexture). Doku gelene kadar hiçbir şey çizmez.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ResimGrafik : MaskableGraphic
    {
        Dugum d; float saydam = 1, en, boy; Texture doku; float[] kesit; Sigdir sigdir;
        internal string adres;

        public override Texture mainTexture => doku != null ? doku : s_WhiteTexture;

        internal void Yaz(Dugum dugum, float s, float[] k, Sigdir sd) { d = dugum; saydam = s; kesit = k; sigdir = sd; SetVerticesDirty(); }
        internal void Degis(Dugum dugum) => d = dugum;
        internal void Doku(Texture t, float w, float h) { if (ReferenceEquals(doku, t) && en == w && boy == h) return; doku = t; en = w; boy = h; SetMaterialDirty(); SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (d == null || doku == null) return; var ag = KutuGrafik.Ag; ag.Temizle();
            var k0 = d.kesit; var s0 = d.sigdir; d.kesit = kesit; d.sigdir = sigdir; Sekil.Resim(d, ag, kesit != null ? en * kesit[2] : en, kesit != null ? boy * kesit[3] : boy, KutuGrafik.Piksel(this), saydam); d.kesit = k0; d.sigdir = s0;
            KutuGrafik.Dok(vh, rectTransform);
        }
    }
}
