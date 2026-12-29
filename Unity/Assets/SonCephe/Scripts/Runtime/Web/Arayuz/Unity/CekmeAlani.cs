using UnityEngine;
using UnityEngine.EventSystems;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Sürgü, 3B önizleme ve taşınan düğme gibi parmağı izleyen düğüm.</summary>
    public sealed class CekmeAlani : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
    {
        internal Dugum d; int parmak = int.MinValue; bool surukluyor; GameObject liste;

        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = d == null || d.tikla != null || d.cekYatay;
        public void OnPointerDown(PointerEventData e) { if (parmak != int.MinValue || d == null || !d.etkin) return; parmak = e.pointerId; surukluyor = false; liste = null; if (d.tikla == null && !d.cekYatay) Yolla(e, true, false); }
        public void OnBeginDrag(PointerEventData e)
        {
            if (e.pointerId != parmak) return; surukluyor = true; if (d == null) return;
            if (d.cekYatay) { var f = e.position - e.pressPosition; if (Mathf.Abs(f.x) < Mathf.Abs(f.y) * .7f) { liste = ExecuteEvents.GetEventHandler<IBeginDragHandler>(transform.parent.gameObject); if (liste != null) { ExecuteEvents.Execute(liste, e, ExecuteEvents.initializePotentialDrag); ExecuteEvents.Execute(liste, e, ExecuteEvents.beginDragHandler); return; } } }
            if (d.tikla != null || d.cekYatay) Yolla(e, true, false);
        }
        public void OnDrag(PointerEventData e) { if (e.pointerId != parmak) return; if (liste != null) ExecuteEvents.Execute(liste, e, ExecuteEvents.dragHandler); else Yolla(e, false, false); }
        public void OnEndDrag(PointerEventData e) { if (e.pointerId == parmak) Bitir(e); }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != parmak) return; if (!surukluyor && d != null && d.tikla != null) { parmak = int.MinValue; return; } Bitir(e); }
        void OnDisable() { parmak = int.MinValue; }
        void Bitir(PointerEventData e) { if (parmak == int.MinValue) return; if (liste != null) { ExecuteEvents.Execute(liste, e, ExecuteEvents.endDragHandler); liste = null; } else if (d == null || !d.cekYatay || surukluyor) Yolla(e, false, true); parmak = int.MinValue; }

        bool Yer(PointerEventData e, out Vector2 p)
        {
            var rt = (RectTransform)transform; if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out p)) return false;
            var r = rt.rect; p = new Vector2(p.x - r.xMin, r.yMax - p.y); return true;
        }
        void Yolla(PointerEventData e, bool basladi, bool bitti)
        {
            if (d == null || d.cek == null || !Yer(e, out var p)) return; float k = KutuGrafik.Piksel(GetComponent<UnityEngine.UI.Graphic>()); var f = basladi || bitti ? Vector2.zero : e.delta * k;
            d.cek(new Cekme { x = p.x, y = p.y, dx = f.x, dy = -f.y, en = d.w, boy = d.h, basladi = basladi, bitti = bitti, ex = e.position.x * k, ey = (Screen.height - e.position.y) * k });
        }
    }
}
