using System.Collections.Generic;
using NUnit.Framework;
using SonCephe.Combat;
using SonCephe.Items;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>
    /// Aşama 3 envanter mantığı (sahne gerektirmez): kapasite, istifleme, mermi, kask/zırh azaltması,
    /// dayanıklılık, patlama, otomatik toplama ve çanta değişimi kuralları.
    /// Window > General > Test Runner > EditMode > Run All.
    /// </summary>
    public class Asama3EnvanterTestleri
    {
        readonly List<Object> m_Created = new List<Object>();

        [TearDown]
        public void Temizle()
        {
            foreach (var o in m_Created) if (o != null) Object.DestroyImmediate(o);
            m_Created.Clear();
        }

        ItemDefinition D(string id, ItemKind kind, int level = 0, int stack = 1, float weight = 1f,
                         float durability = 0f, float reduction = 0f, float capacity = 0f)
        {
            var d = ScriptableObject.CreateInstance<ItemDefinition>();
            d.id = id; d.displayName = id; d.kind = kind; d.level = level; d.maxStack = stack; d.unitWeight = weight;
            d.durability = durability; d.damageReduction = reduction; d.capacity = capacity;
            m_Created.Add(d);
            return d;
        }

        ItemDefinition Mermi556() => D(ItemIds.Mermi556, ItemKind.Ammo, 0, 60, 0.5f);
        ItemDefinition Kask(int lv) => D("Kask_" + lv, ItemKind.Helmet, lv, 1, 0f, 80f, InventoryModel.ReductionForLevel(lv));
        ItemDefinition Zirh(int lv) => D("Zirh_" + lv, ItemKind.Armor, lv, 1, 0f, 200f, InventoryModel.ReductionForLevel(lv));
        ItemDefinition Canta(int lv) => D("Canta_" + lv, ItemKind.Backpack, lv, 1, 0f, 0f, 0f, InventoryModel.CapacityForBackpackLevel(lv));

        [Test]
        public void Kapasite_CantaSeviyesineGore()
        {
            Assert.AreEqual(50f, InventoryModel.CapacityForBackpackLevel(0));
            Assert.AreEqual(150f, InventoryModel.CapacityForBackpackLevel(1));
            Assert.AreEqual(200f, InventoryModel.CapacityForBackpackLevel(2));
            Assert.AreEqual(250f, InventoryModel.CapacityForBackpackLevel(3));

            var m = new InventoryModel();
            Assert.AreEqual(50f, m.Capacity);
            m.Equip(new ItemStack(Canta(2), 1), out bool ok);
            Assert.IsTrue(ok);
            Assert.AreEqual(200f, m.Capacity);
        }

        [Test]
        public void Azaltma_SeviyeOranlari()
        {
            Assert.AreEqual(0.30f, InventoryModel.ReductionForLevel(1), 1e-4f);
            Assert.AreEqual(0.40f, InventoryModel.ReductionForLevel(2), 1e-4f);
            Assert.AreEqual(0.55f, InventoryModel.ReductionForLevel(3), 1e-4f);
        }

        [Test]
        public void Istifleme_VeSigma()
        {
            var m = new InventoryModel();             // 50 birim
            var ammo = Mermi556();                    // 0.5 birim, istif 60
            Assert.AreEqual(100, m.CanFit(ammo, 500));
            Assert.AreEqual(70, m.AddToBag(ammo, 70));
            Assert.AreEqual(2, m.Bag.Count, "60 + 10 iki istif olmalı");
            Assert.AreEqual(70, m.Count(ammo.id));
            Assert.AreEqual(30, m.AddToBag(ammo, 100), "yalnız kalan 15 birim (30 mermi) sığar");
            Assert.AreEqual(100, m.Count(ammo.id));
            Assert.AreEqual(0f, m.FreeWeight, 1e-4f);
            Assert.AreEqual(0, m.CanFit(ammo, 1));
        }

        [Test]
        public void Mermi_AlmaVeSayma()
        {
            var m = new InventoryModel();
            var ammo = Mermi556();
            m.AddToBag(ammo, 90);
            Assert.AreEqual(30, m.Remove(ammo.id, 30));
            Assert.AreEqual(60, m.Count(ammo.id));
            Assert.AreEqual(60, m.Remove(ammo.id, 999), "olandan fazlası alınamaz");
            Assert.AreEqual(0, m.Count(ammo.id));
            Assert.AreEqual(0, m.Bag.Count, "boş istif kalmamalı");
        }

        [Test]
        public void Mermi_HerSilahinMermisiEslenmis()
        {
            // başlangıç mermisi, otomatik toplama ve yağma bu eşlemeyi kullanır: silah tablosundaki mermiyle aynı olmalı
            foreach (string id in GunStats.DefaultIds)
            {
                if (id == "Tabanca") continue;   // eski genel tabanca kaydı: eşya olarak yok
                var s = GunStats.CreateDefault(id); m_Created.Add(s);
                Assert.AreEqual(s.ammoId, ItemIds.AmmoFor(id), id + ": mermi eşlemesi");
            }
            Assert.IsNull(ItemIds.AmmoFor(ItemIds.Bicak));
        }

        [Test]
        public void Kask_YalnizKafayiKorur_DayaniklilikDuser()
        {
            var m = new InventoryModel();
            m.Equip(new ItemStack(Kask(2), 1), out _);
            Assert.AreEqual(60f, m.Absorb(HitZone.Head, DamageType.Bullet, 100f), 1e-3f);
            Assert.AreEqual(0f, m.Helmet.durability, 1e-3f, "80 dayanıklılık 100 hasarla sıfırlanır");
            Assert.IsTrue(m.Helmet.Broken);
            Assert.AreEqual(100f, m.Absorb(HitZone.Head, DamageType.Bullet, 100f), 1e-3f, "kırık kask korumaz");
            Assert.AreEqual(40f, m.Absorb(HitZone.Body, DamageType.Bullet, 40f), 1e-3f, "kask gövdeyi korumaz");
        }

        [Test]
        public void Zirh_GovdeyiKorur_PatlamadaYariEtkili()
        {
            var m = new InventoryModel();
            m.Equip(new ItemStack(Zirh(3), 1), out _);
            Assert.AreEqual(45f, m.Absorb(HitZone.Body, DamageType.Bullet, 100f), 1e-3f);
            Assert.AreEqual(100f, m.Armor.durability, 1e-3f);
            Assert.AreEqual(20f, m.Absorb(HitZone.Arm, DamageType.Bullet, 20f), 1e-3f, "kol korunmaz");
            // patlama: %55 * 0.5 = %27.5
            Assert.AreEqual(72.5f, m.Absorb(HitZone.Body, DamageType.Explosion, 100f), 1e-3f);
            Assert.AreEqual(0f, m.Armor.durability, 1e-3f);
        }

        [Test]
        public void Dusme_Bolge_Yangin_Azaltilmaz()
        {
            var m = new InventoryModel();
            m.Equip(new ItemStack(Zirh(3), 1), out _);
            m.Equip(new ItemStack(Kask(3), 1), out _);
            Assert.AreEqual(50f, m.Absorb(HitZone.Body, DamageType.Fall, 50f), 1e-3f);
            Assert.AreEqual(50f, m.Absorb(HitZone.Head, DamageType.Zone, 50f), 1e-3f);
            Assert.AreEqual(50f, m.Absorb(HitZone.Body, DamageType.Fire, 50f), 1e-3f);
            Assert.AreEqual(200f, m.Armor.durability, 1e-3f, "bu hasarlar dayanıklılığı düşürmez");
        }

        [Test]
        public void OtomatikToplama_Kurallari()
        {
            var m = new InventoryModel();
            var ammo = Mermi556();
            var bandaj = D(ItemIds.Bandaj, ItemKind.Heal, 0, 20, 2f);
            var tasinan = new HashSet<string> { ItemIds.Mermi556 };

            Assert.IsTrue(m.ShouldAutoPickup(ammo, 30, tasinan, false));
            Assert.IsFalse(m.ShouldAutoPickup(ammo, 30, new HashSet<string> { ItemIds.Mermi762 }, false), "uymayan mermi alınmaz");
            Assert.IsTrue(m.ShouldAutoPickup(bandaj, 5, tasinan, false));

            m.Equip(new ItemStack(Kask(2), 1), out _);
            Assert.IsFalse(m.ShouldAutoPickup(Kask(1), 1, tasinan, false), "daha kötü kask alınmaz");
            Assert.IsTrue(m.ShouldAutoPickup(Kask(3), 1, tasinan, false), "daha iyi kask alınır");

            var silah = D(ItemIds.M416, ItemKind.Weapon);
            Assert.IsTrue(m.ShouldAutoPickup(silah, 1, tasinan, true));
            Assert.IsFalse(m.ShouldAutoPickup(silah, 1, tasinan, false), "dolu yuvaya silah otomatik alınmaz");

            m.AddToBag(bandaj, 25);                   // 50 birim dolu
            Assert.IsFalse(m.ShouldAutoPickup(bandaj, 1, tasinan, false), "çanta doluysa alınmaz");
        }

        [Test]
        public void Canta_KucukCantayaGecisReddedilir()
        {
            var m = new InventoryModel();
            m.Equip(new ItemStack(Canta(3), 1), out _);
            var agir = D("Agir", ItemKind.Misc, 0, 100, 1f);
            Assert.AreEqual(180, m.AddToBag(agir, 180));

            var eski = m.Equip(new ItemStack(Canta(1), 1), out bool ok);
            Assert.IsFalse(ok, "180 birim 150'lik çantaya sığmaz");
            Assert.IsNull(eski);
            Assert.AreEqual(3, m.Backpack.def.level);

            Assert.IsNull(m.Unequip(ItemKind.Backpack), "eşyalar 50 birime sığmıyorsa çanta çıkarılamaz");
            m.Remove("Agir", 140);
            Assert.IsNotNull(m.Unequip(ItemKind.Backpack));
            Assert.AreEqual(50f, m.Capacity);
        }

        [Test]
        public void Degisiklik_OlayiTetiklenir()
        {
            var m = new InventoryModel();
            int n = 0;
            m.Changed += () => n++;
            m.AddToBag(Mermi556(), 10);
            m.Remove(ItemIds.Mermi556, 5);
            m.Equip(new ItemStack(Kask(1), 1), out _);
            Assert.GreaterOrEqual(n, 3);
        }

        [Test]
        public void LootAnahtari_Kararli()
        {
            Assert.AreEqual(LootSpawner.StableHash("abc"), LootSpawner.StableHash("abc"));
            Assert.AreNotEqual(LootSpawner.StableHash("abc"), LootSpawner.StableHash("abd"));
            Assert.AreEqual(LootSpawner.KeyFor(new Vector3(1.01f, 0f, 2f)), LootSpawner.KeyFor(new Vector3(1.02f, 0f, 2f)));
        }
    }
}
