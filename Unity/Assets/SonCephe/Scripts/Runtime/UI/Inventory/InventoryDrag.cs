using SonCephe.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.InventoryUI
{
    public enum SourceKind { Ground = 0, Bag = 1, Slot = 2 }
    public enum SlotKind { Primary = 0, Secondary = 1, Pistol = 2, Knife = 3, Throwable = 4, Helmet = 5, Armor = 6, Backpack = 7 }

    /// <summary>Sürüklenen şeyin kaynağı.</summary>
    public class DragPayload
    {
        public SourceKind source;
        public WorldItem world;
        public ItemStack stack;
        public SlotKind slot;
        public ItemDefinition def;
    }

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

    /// <summary>Bırakma alanı: Yakındakiler (yere bırak), Çanta, ya da bir ekipman yuvası.</summary>
    public class InvDropZone : MonoBehaviour, IDropHandler
    {
        public SourceKind target;
        public SlotKind slot;
        public InventoryScreen screen;

        public void OnDrop(PointerEventData e)
        {
            if (screen != null) screen.HandleDrop(target, slot);
        }
    }

    /// <summary>Ekran çentiği ve yuvarlak köşeler için güvenli alan (Screen.safeArea).</summary>
    public class SafeAreaFitter : MonoBehaviour
    {
        Rect m_Last;
        RectTransform m_Rt;

        void Awake() { m_Rt = GetComponent<RectTransform>(); Apply(); }
        void Update() { if (Screen.safeArea != m_Last) Apply(); }

        void Apply()
        {
            if (m_Rt == null || Screen.width <= 0 || Screen.height <= 0) return;
            var sa = Screen.safeArea;
            m_Last = sa;
            m_Rt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            m_Rt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
            m_Rt.offsetMin = Vector2.zero;
            m_Rt.offsetMax = Vector2.zero;
        }
    }
}
