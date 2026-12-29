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
}
