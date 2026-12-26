using UnityEngine;
using UnityEngine.EventSystems;

namespace AliCharacter
{
    /// <summary>
    /// Ekran düğmesi. Her düğme kendi parmağını izler; aynı anda beş parmak ayrı ayrı çalışır. Ateş ve nişan düğmelerinden parmak kaydırılınca bakış da döner.
    /// </summary>
    public class AliTouchButton : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IPointerUpHandler, IDragHandler
    {
        public AliInputHub hub; public AliButton button; public bool dragLooks; public CanvasGroup group; public RectTransform visual;
        int m_Finger = int.MinValue; Canvas m_Canvas;
        void Awake() => m_Canvas = GetComponentInParent<Canvas>();
        void OnEnable() { if (hub != null) hub.Cancelled += Forget; }
        void OnDisable() { if (hub == null) return; hub.Cancelled -= Forget; if (m_Finger != int.MinValue) { Forget(); hub.Release(button); } }
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
        public void OnPointerDown(PointerEventData e) { if (m_Finger != int.MinValue) return; m_Finger = e.pointerId; hub.Press(button); if (visual != null) visual.localScale = Vector3.one * 0.9f; }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != m_Finger) return; Forget(); hub.Release(button); }
        public void OnDrag(PointerEventData e) { if (dragLooks && e.pointerId == m_Finger) hub.AddLook(e.delta / Mathf.Max(0.01f, m_Canvas.rootCanvas.scaleFactor)); }
        void Forget() { m_Finger = int.MinValue; if (visual != null) visual.localScale = Vector3.one; }
    }
}
