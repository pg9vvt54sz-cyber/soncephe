using System.Collections.Generic;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Items
{
    public enum ItemKind { Weapon = 0, Ammo = 1, Helmet = 2, Armor = 3, Backpack = 4, Heal = 5, Throwable = 6, Misc = 7 }

    /// <summary>Bir eşya türünün değişmeyen verisi (silah, mermi, kask, zırh, çanta, sağlık, bomba).</summary>
    [CreateAssetMenu(menuName = "Son Cephe/Eşya Tanımı", fileName = "Esya")]
    public class ItemDefinition : ScriptableObject
    {
        [Header("Kimlik")]
        public string id;
        public string displayName;
        [TextArea] public string description;
        public ItemKind kind = ItemKind.Misc;
        public Sprite icon;
        [Range(0, 3)] public int level;

        [Header("Çanta")]
        [Min(1)] public int maxStack = 1;
        [Tooltip("Çantada kapladığı yer (birim başına). Silahlar ve takılı ekipman çantada yer kaplamaz.")]
        [Min(0)] public float unitWeight = 1f;

        [Header("Silah")]
        public WeaponModel weaponPrefab;
        public WeaponSlot weaponSlot = WeaponSlot.Primary;
        public string ammoId;
        [Min(0)] public int magazineSize;

        [Header("İyileştirme")]
        [Min(0)] public float healAmount;
        [Min(0)] public float healTime;
        [Range(0, 100)] public float healCap = 100f;

        [Header("Koruma / Çanta")]
        [Min(0)] public float durability;
        [Range(0f, 0.9f)] public float damageReduction;
        [Min(0)] public float capacity;

        [Header("Görsel")]
        [Tooltip("Yerde duran model (WorldItem bunu oluşturur).")]
        public GameObject worldPrefab;
        [Tooltip("Karakterin üstünde görünen model (kask, çanta, yelek).")]
        public GameObject equipPrefab;

        public bool IsEquipment => kind == ItemKind.Helmet || kind == ItemKind.Armor || kind == ItemKind.Backpack;
        public bool IsWeapon => kind == ItemKind.Weapon;
        public bool GoesInBag => kind == ItemKind.Ammo || kind == ItemKind.Heal || kind == ItemKind.Throwable || kind == ItemKind.Misc;

        public string LevelText => level > 0 ? $" (Sv.{level})" : "";
        public string FullName => (string.IsNullOrEmpty(displayName) ? id : displayName) + (IsEquipment ? LevelText : "");
    }
}
