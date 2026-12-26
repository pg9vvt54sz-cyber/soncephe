using UnityEngine;
using UnityEngine.EventSystems;

namespace AliCharacter
{
    /// <summary>Joystick görünüşü ve dokunuşu. Hesap JoystickLogic'tedir; burada yalnız parmak olayları iletilir.</summary>
    public class AliJoystick : MonoBehaviour, IPointerDownHandler, IInitializePotentialDragHandler, IDragHandler, IPointerUpHandler
    {
        public AliInputHub hub; public JoystickKind kind = JoystickKind.Floating;
        public RectTransform ring, knob, sprintMark; public CanvasGroup group;
        [Tooltip("Yarıçap (referans çözünürlükte)")] public float radius = 118f;
        [Range(0f, 0.4f)] public float deadZone = 0.08f; [Range(0.5f, 2f)] public float sensitivity = 1f; [Range(1.2f, 2f)] public float sprintNotch = 1.45f; [Range(0.1f, 1f)] public float opacity = 0.85f;
        RectTransform m_Rect; Vector2 m_Home; Canvas m_Canvas; float m_Scale = 1f;

        void Awake() { m_Rect = (RectTransform)transform; m_Canvas = GetComponentInParent<Canvas>(); m_Home = ring.anchoredPosition; }
        void OnEnable() { if (hub != null) hub.Cancelled += Rest; Rest(); }
        void OnDisable() { if (hub == null) return; hub.Cancelled -= Rest; if (hub.Stick.Held) hub.Stick.Up(hub.Stick.Finger); }

        public void Configure()
        {
            var s = hub.Stick; m_Scale = m_Canvas != null ? m_Canvas.rootCanvas.scaleFactor : 1f; float size = ring.localScale.x;
            s.Kind = kind; s.Radius = radius * size * m_Scale; s.DeadZone = deadZone; s.Sensitivity = sensitivity; s.SprintNotch = sprintNotch;
        }
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
        public void OnPointerDown(PointerEventData e)
        {
            Configure(); Vector2 home = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, ring.position);
            if (kind != JoystickKind.Fixed) home = e.position;
            hub.Stick.Down(e.pointerId, e.position.x, e.position.y, home.x, home.y);
        }
        public void OnDrag(PointerEventData e) => hub.Stick.Drag(e.pointerId, e.position.x, e.position.y);
        public void OnPointerUp(PointerEventData e) { if (hub.Stick.Up(e.pointerId)) Rest(); }

        void LateUpdate()
        {
            var s = hub.Stick;
            if (s.Held)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)ring.parent, new Vector2(s.BaseX, s.BaseY), null, out Vector2 p); ring.localPosition = p;
                knob.anchoredPosition = new Vector2(s.KnobX, s.KnobY) / Mathf.Max(0.01f, m_Scale * ring.localScale.x);
            }
            else if (s.AutoRun) knob.anchoredPosition = new Vector2(0f, radius * sprintNotch);
            if (group != null) group.alpha = Mathf.MoveTowards(group.alpha, s.Held || s.AutoRun ? opacity : opacity * 0.6f, Time.unscaledDeltaTime * 5f);
            if (sprintMark != null) { sprintMark.gameObject.SetActive(s.Held || s.AutoRun); sprintMark.anchoredPosition = new Vector2(0f, radius * sprintNotch); sprintMark.localScale = Vector3.one * (s.InSprintZone || s.AutoRun ? 1.25f : 0.85f + 0.2f * s.SprintProgress); }
        }
        void Rest() { if (ring == null) return; ring.anchoredPosition = m_Home; knob.anchoredPosition = Vector2.zero; }
        /// <summary>Düzen ekranı yeni yer verdiğinde.</summary>
        public void SetHome(Vector2 p) { m_Home = p; Rest(); }
    }
}
