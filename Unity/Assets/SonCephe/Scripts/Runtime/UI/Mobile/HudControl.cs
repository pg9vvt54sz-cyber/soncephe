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
    /// <summary>Düzenlenebilir HUD öğesi (konum/boyut/şeffaflık; düzenleme modunda sürüklenir).</summary>
    public abstract class HudControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [NonSerialized] public string id;
        [NonSerialized] public HudGroup group;
        [NonSerialized] public MobileHud hud;
        [NonSerialized] public bool present;
        protected RectTransform m_Rt;
        protected CanvasGroup m_Cg;
        public float Scale { get; private set; } = 1f;
        public float Alpha => m_Cg != null ? m_Cg.alpha : 1f;

        protected void InitRect(RectTransform parent, float size)
        {
            m_Rt = (RectTransform)transform;
            m_Rt.SetParent(parent, false);
            m_Rt.anchorMin = m_Rt.anchorMax = Vector2.zero;
            m_Rt.pivot = new Vector2(0.5f, 0.5f);
            m_Rt.sizeDelta = new Vector2(size, size);
            m_Cg = gameObject.AddComponent<CanvasGroup>();
        }

        public void SetLayout(HudItemLayout l)
        {
            var parent = (RectTransform)m_Rt.parent;
            Vector2 ps = parent.rect.size;
            m_Rt.anchorMin = m_Rt.anchorMax = new Vector2(l.x, l.y);
            m_Rt.anchoredPosition = Vector2.zero;
            SetScale(l.scale <= 0f ? 1f : l.scale);
            SetAlpha(l.alpha <= 0f ? 0.8f : l.alpha);
        }

        public HudItemLayout GetLayout()
        {
            var parent = (RectTransform)m_Rt.parent;
            Vector2 ps = parent.rect.size;
            Vector2 a = m_Rt.anchorMin + new Vector2(ps.x > 0 ? m_Rt.anchoredPosition.x / ps.x : 0f, ps.y > 0 ? m_Rt.anchoredPosition.y / ps.y : 0f);
            return new HudItemLayout { id = id, x = Mathf.Clamp01(a.x), y = Mathf.Clamp01(a.y), scale = Scale, alpha = Alpha };
        }

        public void SetScale(float s) { Scale = s; m_Rt.localScale = Vector3.one * s; }
        public void SetAlpha(float a) { if (m_Cg != null) m_Cg.alpha = a; }
        public virtual void ReleaseAll() { }

        public void OnPointerDown(PointerEventData e) { if (hud != null && hud.Editing) { hud.Select(this); return; } Down(e); }
        public void OnPointerUp(PointerEventData e) { if (hud != null && hud.Editing) return; Up(e); }
        public void OnDrag(PointerEventData e)
        {
            if (hud != null && hud.Editing)
            {
                var canvas = GetComponentInParent<Canvas>();
                m_Rt.anchoredPosition += e.delta / (canvas != null ? canvas.scaleFactor : 1f);
                return;
            }
            Drag(e);
        }
        protected abstract void Down(PointerEventData e);
        protected abstract void Up(PointerEventData e);
        protected virtual void Drag(PointerEventData e) { }
    }
}
