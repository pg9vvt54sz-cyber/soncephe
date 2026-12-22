using System;
using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Items
{
    /// <summary>
    /// Oyuncunun (veya botun) envanteri: çanta, kask/zırh/çanta yuvaları ve WeaponHolder üzerindeki silah yuvaları.
    /// Mermi kaynağı, tüketilebilir eşya kaynağı ve zırh sağlayıcıdır (savaş ve iyileştirme sistemleri bunları kullanır).
    /// </summary>
    [DefaultExecutionOrder(50)]   // WeaponHolder.Start'tan sonra
    public class Inventory : MonoBehaviour, IAmmoSource, IConsumableSource, IArmorProvider
    {
        public ItemDatabase database;
        public WeaponHolder weapons;
        public EquipmentVisuals visuals;

        [Tooltip("Battle royale başlangıcı: silahsız ve ekipmansız başla. Kapalıysa prefabın başlangıç silahları envantere işlenir.")]
        public bool startEmpty;
        [Tooltip("startEmpty kapalıyken her taşınan silah için verilen başlangıç mermisi")]
        public int startAmmoPerWeapon = 90;
        public int startGrenades = 2;

        [Tooltip("Takılı bomba türü (bomba yuvasında görünen)")]
        public string selectedThrowable = ItemIds.ElBombasi;

        public readonly InventoryModel Model = new InventoryModel();

        /// <summary>Envanter ya da silah yuvaları değişti.</summary>
        public event Action Changed;

        static readonly WeaponSlot[] s_WeaponSlots = { WeaponSlot.Primary, WeaponSlot.Secondary, WeaponSlot.Pistol, WeaponSlot.Knife };

        void Awake()
        {
            if (database != null && ItemDatabase.Instance == null) ItemDatabase.Instance = database;
            if (database == null) database = ItemDatabase.Instance;
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            if (visuals == null) visuals = GetComponent<EquipmentVisuals>();
            Model.Changed += OnModelChanged;
        }

        void OnDestroy() => Model.Changed -= OnModelChanged;

        void Start()
        {
            if (startEmpty)
            {
                if (weapons != null)
                    for (int i = 0; i <= (int)WeaponSlot.Grenade; i++)
                    {
                        var w = weapons.Take((WeaponSlot)i);
                        if (w != null) Destroy(w.gameObject);
                    }
                if (visuals != null) { visuals.SetHelmet(null, 0); visuals.SetVest(null, 0); visuals.SetBackpack(null, 0); }
            }
            else
            {
                // prefabın başlangıç ekipmanını envantere işle
                if (visuals != null && visuals.helmetLevel > 0)
                {
                    var h = Def(visuals.helmetLevel >= 3 ? ItemIds.Kask3 : visuals.helmetLevel == 2 ? ItemIds.Kask2 : ItemIds.Kask1);
                    if (h != null) Model.Equip(new ItemStack(h, 1), out _);
                }
                var ammo = new HashSet<string>();
                foreach (var s in s_WeaponSlots)
                {
                    var a = ItemIds.AmmoFor(WeaponIdIn(s));
                    if (a != null && ammo.Add(a) && Def(a) != null) Model.AddToBag(Def(a), startAmmoPerWeapon, false);
                }
                if (weapons != null && weapons.GetSlot(WeaponSlot.Grenade) != null && Def(ItemIds.ElBombasi) != null)
                    Model.AddToBag(Def(ItemIds.ElBombasi), Mathf.Max(1, startGrenades), false);
            }
            Model.NotifyChanged();
        }

        ItemDefinition Def(string id) => database != null ? database.Get(id) : ItemDatabase.Find(id);

        void OnModelChanged()
        {
            SyncThrowableSlot();
            Changed?.Invoke();
        }

        // ------------------------------------------------------------ silah yuvaları
        public string WeaponIdIn(WeaponSlot slot)
        {
            var w = weapons != null ? weapons.GetSlot(slot) : null;
            return w != null ? w.weaponId : null;
        }

        public ItemDefinition WeaponDefIn(WeaponSlot slot) => Def(WeaponIdIn(slot));

        /// <summary>Taşınan silahların mermi kimlikleri (otomatik toplama için).</summary>
        public HashSet<string> CarriedAmmoIds()
        {
            var set = new HashSet<string>();
            foreach (var s in s_WeaponSlots) { var a = ItemIds.AmmoFor(WeaponIdIn(s)); if (a != null) set.Add(a); }
            return set;
        }

        /// <summary>Bu silah için hangi yuva kullanılır (ana silahta: boş olan; ikisi de doluysa eldeki ya da ana).</summary>
        public WeaponSlot TargetSlotFor(ItemDefinition def)
        {
            if (def.weaponSlot == WeaponSlot.Primary || def.weaponSlot == WeaponSlot.Secondary)
            {
                if (weapons.GetSlot(WeaponSlot.Primary) == null) return WeaponSlot.Primary;
                if (weapons.GetSlot(WeaponSlot.Secondary) == null) return WeaponSlot.Secondary;
                int cur = weapons.CurrentSlotIndex;
                return cur == (int)WeaponSlot.Secondary ? WeaponSlot.Secondary : WeaponSlot.Primary;
            }
            return def.weaponSlot;
        }

        public bool WeaponSlotFreeFor(ItemDefinition def)
        {
            if (weapons == null || def == null || !def.IsWeapon) return false;
            if (def.weaponSlot == WeaponSlot.Primary || def.weaponSlot == WeaponSlot.Secondary)
                return weapons.GetSlot(WeaponSlot.Primary) == null || weapons.GetSlot(WeaponSlot.Secondary) == null;
            return weapons.GetSlot(def.weaponSlot) == null;
        }

        /// <summary>Silahı yuvaya koyar; yuvadaki eski silah yere bırakılır.</summary>
        public bool EquipWeapon(ItemDefinition def, WeaponSlot slot) => EquipWeapon(def, slot, -1);

        /// <param name="magazine">Yerden alınan silahın şarjöründeki mermi (-1 = dolu şarjör).</param>
        public bool EquipWeapon(ItemDefinition def, WeaponSlot slot, int magazine)
        {
            if (weapons == null || def == null || def.weaponPrefab == null) return false;
            bool hadNothingInHand = weapons.CurrentWeapon == null;
            bool wasCurrent = weapons.CurrentSlotIndex == (int)slot;
            DropWeapon(slot, false);
            weapons.Give(def.weaponPrefab, slot);
            // yere bırakılırken şarjörde kalan mermi geri yazılır (kuşanmadan önce: WeaponController dolu şarjör yazmasın)
            var inst = weapons.GetSlot(slot);
            if (magazine >= 0 && inst != null)
            {
                var wc = GetComponent<WeaponController>();
                if (wc != null) wc.SetMagazine(inst, magazine);
            }
            if (hadNothingInHand || wasCurrent) weapons.EquipImmediate((int)slot);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Yuvadaki silahı yere bırakır.</summary>
        public bool DropWeapon(WeaponSlot slot, bool notify = true)
        {
            if (weapons == null) return false;
            var w = weapons.Take(slot);
            if (w == null) return false;
            var def = Def(w.weaponId);
            // şarjördeki mermi yerdeki eşyaya yazılır: boş silahı bırakıp almak dolu şarjör vermez
            var wc = GetComponent<WeaponController>();
            int mag = wc != null && wc.HasMagazine(w) ? wc.GetMagazine(w) : -1;
            Destroy(w.gameObject);
            if (def != null)
            {
                var wi = WorldItem.Spawn(def, 1, DropPoint(), Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 90f));
                if (wi != null) wi.magazine = mag;
            }
            if (notify) Changed?.Invoke();
            return true;
        }

        /// <summary>Ana ve ikinci silahın yerini değiştirir.</summary>
        public void SwapWeaponSlots(WeaponSlot a, WeaponSlot b)
        {
            if (weapons == null || a == b) return;
            if (!IsLongGunSlot(a) || !IsLongGunSlot(b)) return;
            int cur = weapons.CurrentSlotIndex;
            var wa = weapons.Take(a); var wb = weapons.Take(b);
            if (wa != null) weapons.Put(wa, b);
            if (wb != null) weapons.Put(wb, a);
            if (cur == (int)a && wa != null) weapons.EquipImmediate((int)b);
            else if (cur == (int)b && wb != null) weapons.EquipImmediate((int)a);
            Changed?.Invoke();
        }

        static bool IsLongGunSlot(WeaponSlot s) => s == WeaponSlot.Primary || s == WeaponSlot.Secondary;

        // ------------------------------------------------------------ bomba yuvası
        public void SelectThrowable(string id)
        {
            if (Def(id) == null || Def(id).kind != ItemKind.Throwable) return;
            selectedThrowable = id;
            if (weapons != null) { var w = weapons.Take(WeaponSlot.Grenade); if (w != null) Destroy(w.gameObject); }
            SyncThrowableSlot();
            Changed?.Invoke();
        }

        void SyncThrowableSlot()
        {
            if (weapons == null) return;
            if (Model.Count(selectedThrowable) <= 0)
            {
                // seçili bomba bittiyse diğer bomba türüne geç
                foreach (var s in Model.Bag)
                    if (s.def != null && s.def.kind == ItemKind.Throwable) { selectedThrowable = s.def.id; break; }
            }
            var def = Def(selectedThrowable);
            int n = Model.Count(selectedThrowable);
            var cur = weapons.GetSlot(WeaponSlot.Grenade);
            if (n > 0 && cur == null && def != null && def.weaponPrefab != null)
                weapons.Give(def.weaponPrefab, WeaponSlot.Grenade);
            else if (n <= 0 && cur != null)
            {
                bool inHand = weapons.CurrentWeapon == cur;
                var w = weapons.Take(WeaponSlot.Grenade);
                if (w != null) Destroy(w.gameObject);
                if (inHand)
                {
                    foreach (var s in s_WeaponSlots)
                        if (weapons.GetSlot(s) != null) { weapons.EquipImmediate((int)s); break; }
                }
            }
        }

        // ------------------------------------------------------------ toplama / bırakma
        /// <summary>Yerdeki eşyayı alır (silah → yuva, ekipman → takılır, diğerleri → çanta). Alınan sayı.</summary>
        public int PickUp(WorldItem wi) => PickUp(wi, null);

        public int PickUp(WorldItem wi, WeaponSlot? forcedSlot)
        {
            if (wi == null || wi.def == null || !wi.gameObject.activeInHierarchy) return 0;
            var def = wi.def;
            int taken = 0;
            if (def.IsWeapon)
            {
                // zorlanan yuva yalnız silahın kendi yuvasıysa ya da ikisi de uzun silah yuvasıysa geçerlidir (tabanca bıçak yuvasına girmez)
                var slot = forcedSlot.HasValue && (forcedSlot.Value == def.weaponSlot || (IsLongGunSlot(forcedSlot.Value) && IsLongGunSlot(def.weaponSlot)))
                    ? forcedSlot.Value : TargetSlotFor(def);
                if (EquipWeapon(def, slot, wi.magazine)) taken = 1;
            }
            else if (def.IsEquipment)
            {
                var old = Model.Equip(new ItemStack(def, 1, wi.durability), out bool ok);
                if (ok)
                {
                    taken = 1;
                    if (old != null) WorldItem.Spawn(old.def, 1, DropPoint(), Quaternion.identity, null, old.durability);
                    RefreshVisuals();
                }
            }
            else
            {
                taken = Model.AddToBag(def, wi.count);
            }
            if (taken <= 0) return 0;
            ItemPickup.MarkLootTaken(wi.lootKey);
            wi.count -= taken;
            if (wi.count <= 0) wi.Despawn();
            return taken;
        }

        /// <summary>Çantadaki yığını (ya da bir kısmını) yere bırakır.</summary>
        public bool DropFromBag(ItemStack s, int n = -1)
        {
            if (s == null || s.def == null || !Model.Bag.Contains(s)) return false;
            if (n < 0 || n > s.count) n = s.count;
            int removed = Model.Remove(s.def.id, n);
            if (removed <= 0) return false;
            WorldItem.Spawn(s.def, removed, DropPoint(), Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f));
            return true;
        }

        /// <summary>Kask/zırh/çantayı çıkarıp yere bırakır.</summary>
        public bool DropEquipment(ItemKind kind)
        {
            var old = Model.Unequip(kind);
            if (old == null) return false;
            WorldItem.Spawn(old.def, 1, DropPoint(), Quaternion.identity, null, old.durability);
            RefreshVisuals();
            return true;
        }

        /// <summary>Çantadaki ekipmanı takar (ekipman çantada tutulmaz; bu yalnızca yerden alma içindir).</summary>
        public void RefreshVisuals()
        {
            if (visuals == null) return;
            var h = Model.Helmet; var a = Model.Armor; var b = Model.Backpack;
            visuals.SetHelmet(h != null ? (h.def.equipPrefab != null ? h.def.equipPrefab : visuals.helmetPrefab) : null, h != null ? h.def.level : 0);
            visuals.SetVest(a != null ? a.def.equipPrefab : null, a != null ? a.def.level : 0);
            visuals.SetBackpack(b != null ? b.def.equipPrefab : null, b != null ? b.def.level : 0);
        }

        Vector3 DropPoint()
        {
            var p = transform.position + transform.forward * 0.8f + UnityEngine.Random.insideUnitSphere * 0.25f;
            p.y = transform.position.y;
            return p;
        }

        // ------------------------------------------------------------ sözleşmeler
        public int CountAmmo(string ammoId) => string.IsNullOrEmpty(ammoId) ? 0 : Model.Count(ammoId);
        public int TakeAmmo(string ammoId, int want) => string.IsNullOrEmpty(ammoId) || want <= 0 ? 0 : Model.Remove(ammoId, want);
        public int Count(string itemId) => Model.Count(itemId);
        public bool Consume(string itemId, int n = 1)
        {
            if (Model.Count(itemId) < n) return false;
            return Model.Remove(itemId, n) == n;
        }
        public float Absorb(HitZone zone, DamageType type, float damage) => Model.Absorb(zone, type, damage);
    }
}
