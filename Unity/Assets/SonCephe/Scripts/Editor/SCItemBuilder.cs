using System.Collections.Generic;
using System.IO;
using SonCephe.Character;
using SonCephe.Items;
using SonCephe.UI.InventoryUI;
using SonCephe.Weapons;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 3 – eşya verilerini, yerde duran eşya prefablarını ve eşya veritabanını oluşturur;
    /// oyuncuya envanteri, sahneye yağma sistemini ve envanter arayüzünü ekler.
    /// Tekrar çalıştırılabilir: var olan varlıklar güncellenir, kopyası oluşturulmaz.
    /// </summary>
    public static class SCItemBuilder
    {
        public const string DataDir = SCPaths.Data + "/Esyalar";
        public const string PrefabDir = SCPaths.Prefabs + "/Esyalar";
        public const string DatabasePath = DataDir + "/EsyaVeritabani.asset";

        public static string DefPath(string id) => DataDir + "/" + id + ".asset";
        public static string WorldPrefabPath(string id) => PrefabDir + "/Esya_" + id + ".prefab";
        public static string EquipPrefabPath(string id) => PrefabDir + "/Takili_" + id + ".prefab";

        enum Shape { Box, Cylinder }

        // ------------------------------------------------------------ ana giriş

        [MenuItem("Son Cephe/Eşyalar/Eşyaları Oluştur")]
        static void MenuBuild() { var db = BuildItems(); Debug.Log($"[SonCephe] {db.items.Count} eşya tanımı oluşturuldu: {DatabasePath}"); }

        public static ItemDatabase BuildItems()
        {
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(PrefabDir);
            var list = new List<ItemDefinition>();

            // Silahlar
            list.Add(Weapon(ItemIds.AKM, "AKM", "7.62 mm saldırı tüfeği. Yüksek hasar, belirgin geri tepme.", WeaponSlot.Primary, ItemIds.Mermi762, 30));
            list.Add(Weapon(ItemIds.M416, "M416", "5.56 mm saldırı tüfeği. Dengeli ve kontrol edilebilir.", WeaponSlot.Primary, ItemIds.Mermi556, 30));
            list.Add(Weapon(ItemIds.M16, "M16", "5.56 mm tüfek. Uzak mesafede isabetli.", WeaponSlot.Primary, ItemIds.Mermi556, 30));
            list.Add(Weapon(ItemIds.KSR29, "KSR-29", "Sürgülü keskin nişancı tüfeği. Tek atış, x6 dürbün.", WeaponSlot.Primary, ItemIds.Mermi762, 5));
            list.Add(Weapon(ItemIds.R870, "R870", "Pompalı tüfek. Yakın mesafede çok güçlü.", WeaponSlot.Primary, ItemIds.Mermi12, 5));
            list.Add(Weapon(ItemIds.M60, "M60", "Ağır makineli tüfek. 100 mermilik şerit.", WeaponSlot.Primary, ItemIds.Mermi762, 100));
            list.Add(Weapon(ItemIds.VZ61, "Skorpion", "Hafif makineli tabanca. Çok hızlı atış.", WeaponSlot.Primary, ItemIds.Mermi9mm, 20));
            list.Add(Weapon(ItemIds.M1911, "M1911", "Yarı otomatik tabanca. Yedek silah.", WeaponSlot.Pistol, ItemIds.Mermi9mm, 7));
            list.Add(Weapon(ItemIds.Bicak, "Bıçak", "Yakın dövüş bıçağı.", WeaponSlot.Knife, null, 0));

            // Atılabilir (çantada durur, bomba yuvasında elde görünür)
            list.Add(Throwable(ItemIds.ElBombasi, "El Bombası", "Fırlatılır, sekebilir; patlayınca alan hasarı verir.", 18f, 10, null));
            list.Add(Throwable(ItemIds.SisBombasi, "Sis Bombası", "Hasar vermez; görüşü kapatan sis bulutu çıkarır.", 16f, 10, new Color(0.55f, 0.57f, 0.6f)));

            // Mermi
            list.Add(Simple(ItemIds.Mermi762, "7.62 mm Mermi", "AKM, M60 ve KSR-29 için mermi.", ItemKind.Ammo, 0, 60, 0.7f, Shape.Box, new Vector3(0.22f, 0.12f, 0.14f), new Color(0.55f, 0.42f, 0.18f)));
            list.Add(Simple(ItemIds.Mermi556, "5.56 mm Mermi", "M416 ve M16 için mermi.", ItemKind.Ammo, 0, 60, 0.5f, Shape.Box, new Vector3(0.22f, 0.12f, 0.14f), new Color(0.3f, 0.42f, 0.25f)));
            list.Add(Simple(ItemIds.Mermi9mm, "9 mm Mermi", "Tabanca ve hafif makineli için mermi.", ItemKind.Ammo, 0, 60, 0.35f, Shape.Box, new Vector3(0.18f, 0.10f, 0.12f), new Color(0.62f, 0.55f, 0.3f)));
            list.Add(Simple(ItemIds.Mermi12, "12 Kalibre Fişek", "Pompalı tüfek için av fişeği.", ItemKind.Ammo, 0, 30, 1.2f, Shape.Box, new Vector3(0.2f, 0.12f, 0.14f), new Color(0.62f, 0.16f, 0.12f)));

            // Kask / zırh / çanta
            float[] helmDur = { 80f, 150f, 230f };
            float[] vestDur = { 200f, 220f, 250f };
            float[] bagCap = { 150f, 200f, 250f };
            string[] helmIds = { ItemIds.Kask1, ItemIds.Kask2, ItemIds.Kask3 };
            string[] vestIds = { ItemIds.Zirh1, ItemIds.Zirh2, ItemIds.Zirh3 };
            string[] bagIds = { ItemIds.Canta1, ItemIds.Canta2, ItemIds.Canta3 };
            for (int i = 0; i < 3; i++)
            {
                int lv = i + 1;
                float red = InventoryModel.ReductionForLevel(lv);
                list.Add(Helmet(helmIds[i], lv, helmDur[i], red));
                list.Add(Vest(vestIds[i], lv, vestDur[i], red));
                list.Add(Backpack(bagIds[i], lv, bagCap[i]));
            }

            // Sağlık
            list.Add(Heal(ItemIds.Bandaj, "Bandaj", "Canı yavaşça 10 artırır (en fazla 75'e kadar).", 10f, 4f, 75f, 2f, 20, new Vector3(0.12f, 0.08f, 0.12f), new Color(0.92f, 0.9f, 0.84f)));
            list.Add(Heal(ItemIds.IlkYardim, "İlk Yardım Kiti", "Canı 75'e kadar doldurur.", 75f, 6f, 75f, 10f, 5, new Vector3(0.26f, 0.12f, 0.18f), new Color(0.85f, 0.85f, 0.82f)));
            list.Add(Heal(ItemIds.SaglikCantasi, "Sağlık Çantası", "Canı tamamen doldurur.", 100f, 8f, 100f, 20f, 3, new Vector3(0.36f, 0.22f, 0.24f), new Color(0.75f, 0.12f, 0.1f)));

            var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
            if (db == null)
            {
                db = ScriptableObject.CreateInstance<ItemDatabase>();
                AssetDatabase.CreateAsset(db, DatabasePath);
            }
            db.items = list;
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            ItemDatabase.Instance = db;
            return db;
        }

        /// <summary>Oyuncu nesnesine (sahne nesnesi veya prefab kökü) Inventory + ItemPickup ekler.</summary>
        public static void InstallOnPlayer(GameObject player)
        {
            if (player == null) return;
            var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DatabasePath);
            if (db == null) db = BuildItems();

            var inv = player.GetComponent<Inventory>();
            if (inv == null) inv = player.AddComponent<Inventory>();
            inv.database = db;
            if (inv.weapons == null) inv.weapons = player.GetComponentInChildren<WeaponHolder>(true);
            if (inv.visuals == null) inv.visuals = player.GetComponentInChildren<EquipmentVisuals>(true);

            if (player.GetComponent<ItemPickup>() == null) player.AddComponent<ItemPickup>();
            EditorUtility.SetDirty(player);
        }

        /// <summary>Açık sahneye yağma oluşturucu ("Yagma") ve envanter arayüzü ("EnvanterArayuzu") ekler.</summary>
        public static void InstallInScene(ItemDatabase db)
        {
            if (db == null) db = BuildItems();

            var spawner = Object.FindFirstObjectByType<LootSpawner>();
            if (spawner == null)
            {
                var go = new GameObject("Yagma");
                Undo.RegisterCreatedObjectUndo(go, "Yağma");
                spawner = go.AddComponent<LootSpawner>();
            }
            spawner.database = db;
            EditorUtility.SetDirty(spawner);

            var screen = Object.FindFirstObjectByType<InventoryScreen>();
            if (screen == null)
            {
                var go = new GameObject("EnvanterArayuzu");
                Undo.RegisterCreatedObjectUndo(go, "Envanter");
                screen = go.AddComponent<InventoryScreen>();
            }
            screen.database = db;
            EditorUtility.SetDirty(screen);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(screen.gameObject.scene);
        }

        // ------------------------------------------------------------ tanımlar

        static ItemDefinition Def(string id, string name, string desc, ItemKind kind, int level, int stack, float weight)
        {
            string path = DefPath(id);
            var d = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (d == null)
            {
                d = ScriptableObject.CreateInstance<ItemDefinition>();
                AssetDatabase.CreateAsset(d, path);
            }
            d.id = id; d.displayName = name; d.description = desc; d.kind = kind; d.level = level;
            d.maxStack = Mathf.Max(1, stack); d.unitWeight = weight;
            d.weaponPrefab = null; d.ammoId = null; d.magazineSize = 0;
            d.healAmount = 0; d.healTime = 0; d.healCap = 100f;
            d.durability = 0; d.damageReduction = 0; d.capacity = 0;
            d.equipPrefab = null;
            d.icon = Icon(id);
            EditorUtility.SetDirty(d);
            return d;
        }

        static ItemDefinition Weapon(string id, string name, string desc, WeaponSlot slot, string ammo, int mag)
        {
            var d = Def(id, name, desc, ItemKind.Weapon, 0, 1, 0f);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.WeaponPrefabPath(id));
            d.weaponPrefab = prefab != null ? prefab.GetComponent<WeaponModel>() : null;
            d.weaponSlot = slot; d.ammoId = ammo; d.magazineSize = mag;
            d.worldPrefab = WorldFromModel(id, prefab, Shape.Box, new Vector3(0.9f, 0.08f, 0.2f), new Color(0.2f, 0.2f, 0.2f));
            if (d.weaponPrefab == null) Debug.LogWarning($"[SonCephe] {id} silah prefabı yok ({SCPrefabBuilder.WeaponPrefabPath(id)}). Önce karakter kurulumunu çalıştırın.");
            return d;
        }

        static ItemDefinition Throwable(string id, string name, string desc, float weight, int stack, Color? tint)
        {
            var d = Def(id, name, desc, ItemKind.Throwable, 0, stack, weight);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.WeaponPrefabPath(ItemIds.ElBombasi));
            d.weaponPrefab = prefab != null ? prefab.GetComponent<WeaponModel>() : null;
            d.weaponSlot = WeaponSlot.Grenade;
            d.worldPrefab = WorldFromModel(id, prefab, Shape.Cylinder, new Vector3(0.07f, 0.06f, 0.07f), new Color(0.25f, 0.3f, 0.2f), tint);
            return d;
        }

        static ItemDefinition Simple(string id, string name, string desc, ItemKind kind, int level, int stack, float weight, Shape shape, Vector3 size, Color c)
        {
            var d = Def(id, name, desc, kind, level, stack, weight);
            d.worldPrefab = Primitive(WorldPrefabPath(id), "Esya_" + id, shape, size, c);
            return d;
        }

        static ItemDefinition Helmet(string id, int lv, float dur, float red)
        {
            var d = Def(id, "Kask", $"Başa gelen hasarı %{Mathf.RoundToInt(red * 100)} azaltır. Dayanıklılık: {dur}.", ItemKind.Helmet, lv, 1, 0f);
            d.durability = dur; d.damageReduction = red;
            var prop = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PropPrefabPath("Kask"));
            d.equipPrefab = prop; // karakterde EquipmentVisuals kask yuvası kullanılır
            d.worldPrefab = WorldFromModel(id, prop, Shape.Cylinder, new Vector3(0.25f, 0.09f, 0.25f), LevelColor(lv));
            if (d.icon == null) d.icon = Icon("Kask");
            return d;
        }

        static ItemDefinition Vest(string id, int lv, float dur, float red)
        {
            var d = Def(id, "Zırh", $"Gövdeye gelen hasarı %{Mathf.RoundToInt(red * 100)} azaltır (patlamada yarı etkili). Dayanıklılık: {dur}.", ItemKind.Armor, lv, 1, 0f);
            d.durability = dur; d.damageReduction = red;
            var c = Color.Lerp(new Color(0.28f, 0.3f, 0.22f), LevelColor(lv), 0.35f);
            d.worldPrefab = Primitive(WorldPrefabPath(id), "Esya_" + id, Shape.Box, new Vector3(0.45f, 0.08f, 0.55f), c);
            d.equipPrefab = Primitive(EquipPrefabPath(id), "Takili_" + id, Shape.Box, new Vector3(0.38f, 0.5f, 0.26f), c, false);
            return d;
        }

        static ItemDefinition Backpack(string id, int lv, float cap)
        {
            var d = Def(id, "Çanta", $"Taşıma kapasitesi: {cap}.", ItemKind.Backpack, lv, 1, 0f);
            d.capacity = cap;
            var c = Color.Lerp(new Color(0.35f, 0.3f, 0.2f), LevelColor(lv), 0.3f);
            var size = new Vector3(0.32f + 0.03f * lv, 0.4f + 0.06f * lv, 0.18f + 0.03f * lv);
            d.worldPrefab = Primitive(WorldPrefabPath(id), "Esya_" + id, Shape.Box, new Vector3(size.x, size.z, size.y), c);
            d.equipPrefab = Primitive(EquipPrefabPath(id), "Takili_" + id, Shape.Box, size, c, false);
            return d;
        }

        static ItemDefinition Heal(string id, string name, string desc, float amount, float time, float cap, float weight, int stack, Vector3 size, Color c)
        {
            var d = Def(id, name, desc, ItemKind.Heal, 0, stack, weight);
            d.healAmount = amount; d.healTime = time; d.healCap = cap;
            d.worldPrefab = Primitive(WorldPrefabPath(id), "Esya_" + id, id == ItemIds.Bandaj ? Shape.Cylinder : Shape.Box, size, c);
            return d;
        }

        // ------------------------------------------------------------ görseller

        static Color LevelColor(int lv)
        {
            switch (lv)
            {
                case 1: return new Color(0.55f, 0.55f, 0.52f);
                case 2: return new Color(0.25f, 0.42f, 0.7f);
                default: return new Color(0.5f, 0.28f, 0.62f);
            }
        }

        static Sprite Icon(string id)
        {
            string p = SCPaths.UI + "/Icons/" + id + ".png";
            if (!File.Exists(p)) return null;
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (s == null)
            {
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p)) if (o is Sprite sp) return sp;
            }
            return s;
        }

        /// <summary>Var olan modelden (silah/kask) yerde duran eşya prefabı: davranış bileşenleri ve fizik kaldırılır.</summary>
        static GameObject WorldFromModel(string id, GameObject model, Shape fallback, Vector3 size, Color c, Color? tint = null)
        {
            string path = WorldPrefabPath(id);
            if (model == null) return Primitive(path, "Esya_" + id, fallback, size, tint ?? c);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "Esya_" + id;
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity;
            foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(mb);
            foreach (var rb in go.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
            foreach (var col in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col);
            if (tint.HasValue)
            {
                var mat = SCMaterialBuilder.Solid("M_Esya_" + id, tint.Value, 0.3f);
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                {
                    var mats = r.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                    r.sharedMaterials = mats;
                }
            }
            var saved = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return saved;
        }

        /// <summary>Modeli olmayan eşyalar için basit, renkli kutu/silindir prefabı (URP Lit, GPU instancing açık).</summary>
        static GameObject Primitive(string path, string name, Shape shape, Vector3 size, Color c, bool pivotOnGround = true)
        {
            var root = new GameObject(name);
            var child = GameObject.CreatePrimitive(shape == Shape.Box ? PrimitiveType.Cube : PrimitiveType.Cylinder);
            child.name = "Gorsel";
            Object.DestroyImmediate(child.GetComponent<Collider>());
            child.transform.SetParent(root.transform, false);
            // Silindirin yüksekliği ölçek.y * 2'dir.
            var scale = shape == Shape.Box ? size : new Vector3(size.x, size.y * 0.5f, size.z);
            child.transform.localScale = scale;
            child.transform.localPosition = pivotOnGround ? new Vector3(0f, size.y * 0.5f, 0f) : Vector3.zero;
            var mat = SCMaterialBuilder.Solid("M_Esya_" + name.Replace("Esya_", "").Replace("Takili_", ""), c, 0.25f);
            child.GetComponent<MeshRenderer>().sharedMaterial = mat;
            var saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return saved;
        }
    }
}
