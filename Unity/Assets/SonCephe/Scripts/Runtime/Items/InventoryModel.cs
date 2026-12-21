using System;
using System.Collections.Generic;
using SonCephe.Combat;
using UnityEngine;

namespace SonCephe.Items
{
    [Serializable]
    public class ItemStack
    {
        public ItemDefinition def;
        public int count;
        /// <summary>Kask/zırh için kalan dayanıklılık.</summary>
        public float durability;

        public ItemStack(ItemDefinition def, int count, float durability = -1f)
        {
            this.def = def;
            this.count = count;
            this.durability = durability < 0f && def != null ? def.durability : durability;
        }

        public float Weight => def != null ? def.unitWeight * count : 0f;
        public bool Broken => def != null && def.durability > 0f && durability <= 0f;
    }

    /// <summary>
    /// Envanterin MonoBehaviour'dan bağımsız mantığı (test edilebilir): çanta kapasitesi, yığınlar,
    /// kask/zırh/çanta yuvaları, hasar azaltma ve dayanıklılık, otomatik toplama kuralı.
    /// Silah yuvaları WeaponHolder'da durur (Inventory bileşeni yönetir).
    /// </summary>
    public class InventoryModel
    {
        public readonly List<ItemStack> Bag = new List<ItemStack>();
        public ItemStack Helmet, Armor, Backpack;

        public event Action Changed;

        public static float CapacityForBackpackLevel(int level)
        {
            switch (level)
            {
                case 1: return 150f;
                case 2: return 200f;
                case 3: return 250f;
                default: return 50f;
            }
        }

        public static float ReductionForLevel(int level)
        {
            switch (level)
            {
                case 1: return 0.30f;
                case 2: return 0.40f;
                case 3: return 0.55f;
                default: return 0f;
            }
        }

        public float Capacity => Backpack != null && Backpack.def != null
            ? (Backpack.def.capacity > 0f ? Backpack.def.capacity : CapacityForBackpackLevel(Backpack.def.level))
            : CapacityForBackpackLevel(0);

        public float UsedWeight
        {
            get { float w = 0f; foreach (var s in Bag) w += s.Weight; return w; }
        }

        public float FreeWeight => Mathf.Max(0f, Capacity - UsedWeight);

        public void NotifyChanged() => Changed?.Invoke();

        // ------------------------------------------------------------ çanta
        /// <summary>Çantaya kaç tane sığar.</summary>
        public int CanFit(ItemDefinition def, int n)
        {
            if (def == null || n <= 0) return 0;
            if (def.unitWeight <= 0f) return n;
            int fit = Mathf.FloorToInt((FreeWeight + 1e-4f) / def.unitWeight);
            return Mathf.Clamp(fit, 0, n);
        }

        /// <summary>Çantaya ekler (önce var olan yığınları doldurur). Eklenen sayıyı döndürür.</summary>
        public int AddToBag(ItemDefinition def, int n, bool notify = true)
        {
            n = CanFit(def, n);
            if (n <= 0) return 0;
            int left = n;
            int max = Mathf.Max(1, def.maxStack);
            foreach (var s in Bag)
            {
                if (left <= 0) break;
                if (s.def != def || s.count >= max) continue;
                int add = Mathf.Min(left, max - s.count);
                s.count += add; left -= add;
            }
            while (left > 0)
            {
                int add = Mathf.Min(left, max);
                Bag.Add(new ItemStack(def, add));
                left -= add;
            }
            if (notify) NotifyChanged();
            return n;
        }

        public int Count(string id)
        {
            int c = 0;
            foreach (var s in Bag) if (s.def != null && s.def.id == id) c += s.count;
            return c;
        }

        /// <summary>Çantadan çıkarır (son yığınlardan başlayarak). Çıkarılan sayıyı döndürür.</summary>
        public int Remove(string id, int n, bool notify = true)
        {
            int left = n;
            for (int i = Bag.Count - 1; i >= 0 && left > 0; i--)
            {
                var s = Bag[i];
                if (s.def == null || s.def.id != id) continue;
                int take = Mathf.Min(left, s.count);
                s.count -= take; left -= take;
                if (s.count <= 0) Bag.RemoveAt(i);
            }
            int removed = n - left;
            if (removed > 0 && notify) NotifyChanged();
            return removed;
        }

        public bool RemoveStack(ItemStack s)
        {
            bool ok = Bag.Remove(s);
            if (ok) NotifyChanged();
            return ok;
        }

        // ------------------------------------------------------------ ekipman
        public ItemStack GetEquipment(ItemKind kind)
        {
            switch (kind)
            {
                case ItemKind.Helmet: return Helmet;
                case ItemKind.Armor: return Armor;
                case ItemKind.Backpack: return Backpack;
                default: return null;
            }
        }

        /// <summary>Ekipmanı takar, eskisini döndürür (yere bırakılır). Küçük çantaya geçişte eşyalar sığmıyorsa başarısız (null, ok=false).</summary>
        public ItemStack Equip(ItemStack s, out bool ok)
        {
            ok = false;
            if (s == null || s.def == null || !s.def.IsEquipment) return null;
            ItemStack old;
            switch (s.def.kind)
            {
                case ItemKind.Helmet: old = Helmet; Helmet = s; break;
                case ItemKind.Armor: old = Armor; Armor = s; break;
                default:
                    old = Backpack;
                    float newCap = s.def.capacity > 0f ? s.def.capacity : CapacityForBackpackLevel(s.def.level);
                    if (UsedWeight > newCap + 1e-4f) return null;   // eşyalar yeni çantaya sığmıyor
                    Backpack = s;
                    break;
            }
            s.count = 1;
            ok = true;
            NotifyChanged();
            return old;
        }

        /// <summary>Ekipmanı çıkarır. Çanta çıkarılırken eşyalar 50 birime sığmıyorsa çıkarılamaz.</summary>
        public ItemStack Unequip(ItemKind kind)
        {
            ItemStack old = null;
            switch (kind)
            {
                case ItemKind.Helmet: old = Helmet; Helmet = null; break;
                case ItemKind.Armor: old = Armor; Armor = null; break;
                case ItemKind.Backpack:
                    if (Backpack == null || UsedWeight > CapacityForBackpackLevel(0) + 1e-4f) return null;
                    old = Backpack; Backpack = null; break;
            }
            if (old != null) NotifyChanged();
            return old;
        }

        /// <summary>Yeni ekipman mevcut olandan daha iyi mi (seviye yüksek ya da mevcut kırık/yok).</summary>
        public bool IsBetter(ItemDefinition def)
        {
            if (def == null || !def.IsEquipment) return false;
            var cur = GetEquipment(def.kind);
            if (cur == null || cur.def == null) return true;
            if (cur.Broken) return true;
            return def.level > cur.def.level;
        }

        // ------------------------------------------------------------ hasar azaltma
        /// <summary>Kask yalnız kafayı, zırh gövdeyi korur; patlamada zırh yarı etkili, kask etkisiz.
        /// Düşme, bölge ve yangın hasarını hiçbiri azaltmaz. Dayanıklılık ham hasar kadar düşer.</summary>
        public float Absorb(HitZone zone, DamageType type, float damage)
        {
            if (damage <= 0f) return 0f;
            if (type == DamageType.Fall || type == DamageType.Zone || type == DamageType.Fire || type == DamageType.Vehicle) return damage;
            ItemStack piece = null;
            float eff = 1f;
            if (type == DamageType.Explosion) { piece = Armor; eff = 0.5f; }
            else if (zone == HitZone.Head) piece = Helmet;
            else if (zone == HitZone.Body) piece = Armor;
            if (piece == null || piece.def == null || piece.Broken) return damage;
            float red = piece.def.damageReduction > 0f ? piece.def.damageReduction : ReductionForLevel(piece.def.level);
            float result = damage * (1f - red * eff);
            if (piece.def.durability > 0f)
            {
                piece.durability = Mathf.Max(0f, piece.durability - damage);
                NotifyChanged();
            }
            return result;
        }

        // ------------------------------------------------------------ otomatik toplama
        /// <summary>
        /// Otomatik toplama kuralı: mermi (yalnız taşınan silahlara uyan), iyileştirme ve bomba çantaya sığıyorsa;
        /// kask/zırh/çanta yalnız daha iyiyse; silah yalnız uygun yuva boşsa. Kapasite aşılmaz.
        /// </summary>
        public bool ShouldAutoPickup(ItemDefinition def, int count, ICollection<string> carriedAmmo, bool weaponSlotFree)
        {
            if (def == null || count <= 0) return false;
            switch (def.kind)
            {
                case ItemKind.Ammo: return carriedAmmo != null && carriedAmmo.Contains(def.id) && CanFit(def, count) > 0;
                case ItemKind.Heal:
                case ItemKind.Throwable: return CanFit(def, count) > 0;
                case ItemKind.Helmet:
                case ItemKind.Armor: return IsBetter(def);
                case ItemKind.Backpack:
                    if (!IsBetter(def)) return false;
                    float cap = def.capacity > 0f ? def.capacity : CapacityForBackpackLevel(def.level);
                    return UsedWeight <= cap;
                case ItemKind.Weapon: return weaponSlotFree;
                default: return false;
            }
        }
    }
}
