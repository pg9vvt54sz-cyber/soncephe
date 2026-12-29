using SonCephe.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.InventoryUI
{
    /// <summary>Envanterde bir satır ya da yuva: dokununca seçilir/alınır, sürüklenebilir (fare ve dokunmatik).</summary>
    public class InvItemView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public DragPayload payload;
        public InventoryScreen screen;
        CanvasGroup m_Group;

        public void OnPointerClick(PointerEventData e)
        {
            if (screen != null && payload != null) screen.OnItemClicked(payload);
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (screen == null || payload == null || payload.def == null) return;
            if (m_Group == null) { m_Group = gameObject.GetComponent<CanvasGroup>(); if (m_Group == null) m_Group = gameObject.AddComponent<CanvasGroup>(); }
            m_Group.blocksRaycasts = false;
            m_Group.alpha = 0.5f;
            screen.BeginDrag(payload, e.position);
        }

        public void OnDrag(PointerEventData e)
        {
            if (screen != null) screen.MoveDrag(e.position);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (m_Group != null) { m_Group.blocksRaycasts = true; m_Group.alpha = 1f; }
            if (screen != null) screen.EndDrag();
        }
    }
}
