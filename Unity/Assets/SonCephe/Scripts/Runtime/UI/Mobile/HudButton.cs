using System;
using System.Collections.Generic;
using SonCephe.AI;
using SonCephe.Cameras;
using SonCephe.Core;
using SonCephe.Match;
using SonCephe.UI.Hud;
using SonCephe.Vehicles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.Mobile
{
    /// <summary>Basılı tutulan veya dokunulan eylem butonu. Ateş butonu basılıyken kaydırma bakış verir.</summary>
    public class HudButton : HudControl
    {
        public SCAction action;
        public bool hold;
        public bool lookWhileHeld;
        public Action onTap;
        Image m_Bg; Text m_Label; int m_Pointer = int.MinValue;

        public void Build(RectTransform parent, string label, SCAction a, bool isHold, float size)
        {
            InitRect(parent, size);
            action = a; hold = isHold;
            m_Bg = gameObject.AddComponent<Image>();
            m_Bg.sprite = MiniMap.CircleSprite; m_Bg.color = new Color(0.08f, 0.09f, 0.1f, 0.55f);
            var ring = UIKit.Img(m_Rt, "Halka", new Color(UIKit.Gold.r, UIKit.Gold.g, UIKit.Gold.b, 0.5f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            ring.sprite = MiniMap.RingSprite; ring.rectTransform.offsetMin = ring.rectTransform.offsetMax = Vector2.zero;
            m_Label = UIKit.Txt(m_Rt, "Yazi", label, Mathf.RoundToInt(size * 0.2f), TextAnchor.MiddleCenter, UIKit.TextCol, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            m_Label.rectTransform.offsetMin = m_Label.rectTransform.offsetMax = Vector2.zero;
        }

        public void SetLabel(string s) { if (m_Label != null) m_Label.text = s; }
        public void SetActiveLook(bool on) { if (m_Bg != null) m_Bg.color = on ? new Color(0.6f, 0.45f, 0.1f, 0.75f) : new Color(0.08f, 0.09f, 0.1f, 0.55f); }

        protected override void Down(PointerEventData e)
        {
            if (m_Pointer != int.MinValue) return;
            m_Pointer = e.pointerId;
            m_Bg.color = new Color(0.45f, 0.35f, 0.1f, 0.75f);
            if (onTap != null) { onTap(); return; }
            if (hold) SCInput.PressVirtual(action); else SCInput.TapVirtual(action);
            if (SCSettings.Vibration && Application.isMobilePlatform && action == SCAction.Fire) { /* ateşte titreşim yok: pil */ }
        }

        protected override void Up(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            ReleaseAll();
        }

        protected override void Drag(PointerEventData e)
        {
            if (!lookWhileHeld || e.pointerId != m_Pointer) return;
            float ratio = SCSettings.FireSensitivity / Mathf.Max(0.05f, SCSettings.CameraSensitivity);
            SCInput.AddVirtualLook(e.delta * ratio);
        }

        public override void ReleaseAll()
        {
            if (m_Pointer == int.MinValue) return;
            m_Pointer = int.MinValue;
            if (m_Bg != null) m_Bg.color = new Color(0.08f, 0.09f, 0.1f, 0.55f);
            if (hold && onTap == null) SCInput.ReleaseVirtual(action);
        }

        void OnDisable() => ReleaseAll();
    }
}
