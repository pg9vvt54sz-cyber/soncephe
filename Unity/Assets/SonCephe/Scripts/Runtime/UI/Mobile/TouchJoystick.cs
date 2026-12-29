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
    /// <summary>Sol alt hareket joystick'i: dokunulan yerde belirir; yukarı sınırın ötesine itince otomatik koşu açılır.</summary>
    public class TouchJoystick : HudControl
    {
        RectTransform m_Base, m_Knob;
        int m_Pointer = int.MinValue;
        Vector2 m_Start;
        const float Radius = 110f;

        public TouchJoystick Build(RectTransform parent)
        {
            InitRect(parent, 300f);
            var hit = gameObject.AddComponent<Image>(); hit.color = new Color(0, 0, 0, 0);
            m_Base = UIKit.Img(m_Rt, "Taban", new Color(1f, 1f, 1f, 0.18f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Radius * 2f, Radius * 2f)).rectTransform;
            m_Base.GetComponent<Image>().sprite = MiniMap.RingSprite;
            m_Knob = UIKit.Img(m_Base, "Topuz", new Color(0.96f, 0.76f, 0.26f, 0.6f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f)).rectTransform;
            m_Knob.GetComponent<Image>().sprite = MiniMap.CircleSprite;
            return this;
        }

        protected override void Down(PointerEventData e)
        {
            if (m_Pointer != int.MinValue) return;
            m_Pointer = e.pointerId;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Rt, e.position, e.pressEventCamera, out m_Start);
            m_Base.anchoredPosition = m_Start;
            var pc = AliPlayer();
            // yeni dokunuş koşu kilidini bırakır (yatarken kilit yalnız sürünme hızıdır, kalır)
            if (pc != null && pc.AutoRun && pc.motor.Stance != Character.Stance.Prone) SCInput.TapVirtual(SCAction.AutoRun);
            Drag(e);
        }

        protected override void Drag(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Rt, e.position, e.pressEventCamera, out var p);
            Vector2 d = (p - m_Start) / Scale;
            Vector2 v = Vector2.ClampMagnitude(d / Radius, 1f);
            m_Knob.anchoredPosition = v * Radius;
            SCInput.SetVirtualMove(v);
            if (AliPlayer() != null)
            {
                // Ali: topuz yukarıdaki çentiğe itilince koşar; yarım itiş koşturmaz
                float edge = Radius * (m_Notch ? 1.2f : 1.35f);
                SetNotch(d.y > edge && Mathf.Abs(d.x) < d.y * 0.75f);
                return;
            }
            if (d.y > Radius * 1.6f && Mathf.Abs(d.x) < Radius)
            {
                var pc = (MobileHud.Instance != null ? MobileHud.Instance.Pc() : null);
                if (pc != null && !pc.AutoRun) SCInput.TapVirtual(SCAction.AutoRun);
            }
        }

        protected override void Up(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            // çentikte bırakılırsa hızlı koşu kilitlenir (sıyırıp geçme sayılmaz)
            var pc = AliPlayer();
            if (NotchHeld && pc != null && !pc.AutoRun && pc.motor.Stance != Character.Stance.Prone) SCInput.TapVirtual(SCAction.AutoRun);
            ReleaseAll();
        }

        bool m_Notch, m_NotchPressed;
        /// <summary>Çentikte kısa süre tutulunca koşar; değip geçmek koşturmaz.</summary>
        bool NotchHeld => m_Notch && Time.unscaledTime - m_NotchAt > 0.18f;
        float m_NotchAt;

        /// <summary>Yerel oyuncu Ali ise denetleyicisi, değilse null (öteki karakterlerde joystick eskisi gibi).</summary>
        static Player.PlayerController AliPlayer()
        {
            var pc = MobileHud.Instance != null ? MobileHud.Instance.Pc() : null;
            return pc != null && pc.motor != null && pc.motor.ali != null ? pc : null;
        }

        void SetNotch(bool on)
        {
            if (on == m_Notch) return;
            m_Notch = on;
            if (on) m_NotchAt = Time.unscaledTime;
            else if (m_NotchPressed) { m_NotchPressed = false; SCInput.ReleaseVirtual(SCAction.Sprint); }
        }

        void Update()
        {
            // başka bir düğme koşuyu zaten basılı tutuyorsa ona dokunulmaz
            if (m_NotchPressed || !NotchHeld || SCInput.Held(SCAction.Sprint)) return;
            m_NotchPressed = true;
            SCInput.PressVirtual(SCAction.Sprint);
        }

        public override void ReleaseAll()
        {
            m_Pointer = int.MinValue;
            SetNotch(false);
            if (m_Knob != null) m_Knob.anchoredPosition = Vector2.zero;
            if (m_Base != null) m_Base.anchoredPosition = Vector2.zero;
            SCInput.SetVirtualMove(Vector2.zero);
        }

        void OnDisable() => ReleaseAll();
    }
}
