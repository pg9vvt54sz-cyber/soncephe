using System;
using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Yeri, boyu ve saydamlığı oyuncunun değiştirebildiği arayüz öğesi.</summary>
    public class AliHudItem : MonoBehaviour
    {
        public string id; public CanvasGroup group; public AliJoystick joystick; [NonSerialized] public Vector2 Home; [NonSerialized] public float HomeScale = 1f, Scale = 1f, Alpha = 1f; public RectTransform Target => joystick != null ? joystick.ring : (RectTransform)transform; bool m_Read;
        public void Remember() { if (m_Read) return; m_Read = true; Home = Target.anchoredPosition; HomeScale = Target.localScale.x; }
        public void Apply(Vector2 p, float scale, float alpha) { Remember(); Scale = Mathf.Clamp(scale, 0.6f, 1.8f); Alpha = Mathf.Clamp(alpha, 0.15f, 1f); Target.localScale = Vector3.one * (HomeScale * Scale); if (joystick != null) { joystick.SetHome(p); joystick.opacity = Alpha; } else { Target.anchoredPosition = p; if (group != null) group.alpha = Alpha; } }
        public void Default() { Remember(); Apply(Home, 1f, joystick != null ? 0.85f : 0.8f); }
    }
}
