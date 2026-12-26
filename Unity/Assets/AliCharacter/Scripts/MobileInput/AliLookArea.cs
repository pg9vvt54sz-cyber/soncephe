using UnityEngine;
using UnityEngine.EventSystems;

namespace AliCharacter
{
    /// <summary>Kamerayı çeviren sağ yarı. Joystick ile aynı anda kullanılır; tek parmağı izler.</summary>
    public class AliLookArea : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IPointerUpHandler, IDragHandler
    {
        public AliInputHub hub; int m_Finger = int.MinValue; Canvas m_Canvas;
        void Awake() => m_Canvas = GetComponentInParent<Canvas>();
        void OnEnable() { if (hub != null) hub.Cancelled += Forget; }
        void OnDisable() { if (hub != null) hub.Cancelled -= Forget; Forget(); }
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
        public void OnPointerDown(PointerEventData e) { if (m_Finger == int.MinValue) m_Finger = e.pointerId; }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId == m_Finger) Forget(); }
        public void OnDrag(PointerEventData e) { if (e.pointerId == m_Finger) hub.AddLook(e.delta / Mathf.Max(0.01f, m_Canvas.rootCanvas.scaleFactor)); }
        void Forget() => m_Finger = int.MinValue;
    }
}
