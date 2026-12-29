using SonCephe.Items;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.InventoryUI
{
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
}
