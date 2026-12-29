using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Dokusu ArayuzDokulari'ndan gelen görsel.</summary>
    public abstract class ResimTabani : MaskableGraphic
    {
        protected Texture doku; protected float en, boy; internal string adres;
        public override Texture mainTexture => doku != null ? doku : s_WhiteTexture;
        internal void Doku(Texture t, float w, float h) { if (ReferenceEquals(doku, t) && en == w && boy == h) return; doku = t; en = w; boy = h; SetMaterialDirty(); SetVerticesDirty(); }
    }
}
