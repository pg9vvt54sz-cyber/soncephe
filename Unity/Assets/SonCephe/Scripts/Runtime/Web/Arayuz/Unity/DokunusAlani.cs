using UnityEngine;
using UnityEngine.EventSystems;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Dokunulan düğüm: tıklama, basılı tutma, bırakma. Sürüklemeyi yakalamaz; liste kaydırma alttaki ScrollRect'e geçer.</summary>
    public sealed class DokunusAlani : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        internal Dugum d; internal ArayuzCizici ciz; bool basili, uzunOldu; float basma;

        public void OnPointerDown(PointerEventData e)
        {
            if (d == null || !d.etkin) return; basili = true; uzunOldu = false; basma = Time.unscaledTime; if (d.tikla != null) transform.localScale = new Vector3(d.olcek * .97f, d.olcek * .97f, 1);
            if (d.uzunBas != null) ciz.UzunIzle(this); if (d.basili != null) d.basili();
        }
        public void OnPointerUp(PointerEventData e) => Birak();
        public void OnPointerExit(PointerEventData e) => Birak();
        void OnDisable() => Birak();
        void Birak() { if (!basili) return; basili = false; if (d != null) { transform.localScale = new Vector3(d.olcek, d.olcek, 1); if (d.birakildi != null) d.birakildi(); } }

        public void OnPointerClick(PointerEventData e)
        {
            if (d == null || !d.etkin || d.tikla == null || uzunOldu || e.dragging) return;
            if (!d.sessiz) ciz.Tik(); d.tikla();
        }
        /// <summary>false: artık izlenmesin.</summary>
        internal bool UzunBak() { if (!basili || d == null) return false; if (Time.unscaledTime - basma < .5f) return true; uzunOldu = true; if (d.uzunBas != null) d.uzunBas(); return false; }
    }
}
