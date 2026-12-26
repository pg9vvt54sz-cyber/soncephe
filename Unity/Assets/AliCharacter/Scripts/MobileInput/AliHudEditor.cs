using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AliCharacter
{
    /// <summary>Düzen ekranı: düğmeyi sürükle; seçilenin boyunu ve saydamlığını kaydırıcıyla değiştir. Açıkken oyun girdisi alınmaz.</summary>
    public class AliHudEditor : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        public AliHudLayout layout; public AliMobileHud hud; public AliInputHub hub; public GameObject panel; public UnityEngine.UI.Text title; public UnityEngine.UI.Slider size, alpha, deadZone, stickSens, lookSens, aimSens, scopeSens, volume; public UnityEngine.UI.Text stickKind, fps; AliHudItem m_Sel; bool m_Fill; UnityEngine.UI.Image m_Catch;
        public bool Open { get; private set; }
        void Start()
        {
            m_Catch = GetComponent<UnityEngine.UI.Image>(); size.onValueChanged.AddListener(v => Change()); alpha.onValueChanged.AddListener(v => Change()); deadZone.onValueChanged.AddListener(v => { if (!m_Fill) layout.joystick.deadZone = v; }); stickSens.onValueChanged.AddListener(v => { if (!m_Fill) layout.joystick.sensitivity = v; }); lookSens.onValueChanged.AddListener(v => { if (!m_Fill) layout.ali.Context.T.generalSensitivity = v; }); aimSens.onValueChanged.AddListener(v => { if (!m_Fill) layout.ali.Context.T.aimSensitivity = v; }); scopeSens.onValueChanged.AddListener(v => { if (!m_Fill) layout.ali.Context.T.scopeSensitivity = v; }); if (volume != null) volume.onValueChanged.AddListener(v => { if (!m_Fill) AudioListener.volume = v; }); Set(false);
        }
        public void Toggle() => Set(!Open);
        public void Close() { layout.Save(); Set(false); }
        public void Defaults() { layout.Defaults(); Fill(); }
        public void NextStick() { layout.joystick.kind = (JoystickKind)(((int)layout.joystick.kind + 1) % 3); Fill(); }
        public void NextFps() { AliPerformance.Apply(AliPerformance.Fps <= 30 ? 60 : 30); Fill(); }
        void Set(bool on) { Open = on; panel.SetActive(on); m_Catch.enabled = on; m_Catch.raycastTarget = on; hub.CancelAll(); hud.ShowAll = on; m_Sel = null; if (on) Fill(); }
        void Fill() { m_Fill = true; var j = layout.joystick; var t = layout.ali.Context.T; deadZone.value = j.deadZone; stickSens.value = j.sensitivity; lookSens.value = t.generalSensitivity; aimSens.value = t.aimSensitivity; scopeSens.value = t.scopeSensitivity; if (volume != null) volume.value = AudioListener.volume; stickKind.text = j.kind == JoystickKind.Fixed ? "Çubuk: Sabit" : j.kind == JoystickKind.Floating ? "Çubuk: Yüzen" : "Çubuk: Dinamik"; fps.text = AliPerformance.Fps + " FPS"; if (m_Sel != null) { size.value = m_Sel.Scale; alpha.value = m_Sel.Alpha; } title.text = m_Sel != null ? m_Sel.id : "Bir düğmeye dokun"; m_Fill = false; }
        void Change() { if (m_Fill || m_Sel == null) return; m_Sel.Apply(m_Sel.Target.anchoredPosition, size.value, alpha.value); }
        public void OnPointerDown(PointerEventData e) { m_Sel = null; float best = float.MaxValue; foreach (var i in layout.Items) { if (!RectTransformUtility.RectangleContainsScreenPoint(i.Target, e.position, null)) continue; float d = ((Vector2)i.Target.position - e.position).sqrMagnitude; if (d < best) { best = d; m_Sel = i; } } Fill(); }
        public void OnDrag(PointerEventData e) { if (m_Sel == null) return; var c = GetComponentInParent<Canvas>().rootCanvas; m_Sel.Apply(m_Sel.Target.anchoredPosition + e.delta / Mathf.Max(0.01f, c.scaleFactor), m_Sel.Scale, m_Sel.Alpha); }
    }
}
