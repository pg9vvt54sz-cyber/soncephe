using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Items
{
    /// <summary>
    /// Yağma dağıtıcı (sahnede tek). Harita hücreleri akışla yüklendikçe yeni MapLootPoint'leri bulur ve
    /// oda türü + nokta kalitesi + bölge kalitesine göre tohumlu (her maçta aynı tohumla aynı) eşya üretir.
    /// Eşyalar noktanın çocuğu olur: hücre boşaltılınca onlarla birlikte yok olur. Toplanan yağma yeniden doğmaz.
    /// Çok oyunculu aşamada bu bileşen yalnız sunucuda çalışacak; tohum sunucudan gelecek.
    /// </summary>
    public class LootSpawner : MonoBehaviour
    {
        public ItemDatabase database;
        public int seed = 20261221;
        public float scanInterval = 0.5f;
        [Range(0f, 1f)] public float baseChance = 0.55f;

        public static LootSpawner Instance { get; private set; }
        public int SpawnedCount { get; private set; }

        readonly HashSet<MapLootPoint> m_Done = new HashSet<MapLootPoint>();
        readonly List<MapLootPoint> m_Dead = new List<MapLootPoint>();
        readonly List<MapLootPoint> m_Queue = new List<MapLootPoint>();
        float m_Timer;

        public struct Entry
        {
            public string id; public int min, max; public float weight; public int minTier;
            public Entry(string id, int min, int max, float weight, int minTier = 1) { this.id = id; this.min = min; this.max = max; this.weight = weight; this.minTier = minTier; }
        }

        static readonly Entry[] Weapons =
        {
            new Entry(ItemIds.AKM, 1, 1, 3f), new Entry(ItemIds.M416, 1, 1, 3f), new Entry(ItemIds.M16, 1, 1, 2.5f),
            new Entry(ItemIds.Bicak, 1, 1, 1f),
            new Entry(ItemIds.M1911, 1, 1, 2.5f), new Entry(ItemIds.VZ61, 1, 1, 2f), new Entry(ItemIds.R870, 1, 1, 1.5f),
            new Entry(ItemIds.KSR29, 1, 1, 0.8f, 2), new Entry(ItemIds.M60, 1, 1, 0.5f, 3),
        };
        static readonly Entry[] Ammo =
        {
            new Entry(ItemIds.Mermi762, 20, 40, 3f), new Entry(ItemIds.Mermi556, 20, 40, 3f),
            new Entry(ItemIds.Mermi9mm, 20, 40, 2.5f), new Entry(ItemIds.Mermi12, 5, 10, 1.5f),
        };
        static readonly Entry[] Heal =
        {
            new Entry(ItemIds.Bandaj, 2, 5, 5f), new Entry(ItemIds.IlkYardim, 1, 1, 2.5f), new Entry(ItemIds.SaglikCantasi, 1, 1, 0.8f, 2),
        };
        static readonly Entry[] Gear =
        {
            new Entry(ItemIds.Kask1, 1, 1, 4f), new Entry(ItemIds.Kask2, 1, 1, 2f, 2), new Entry(ItemIds.Kask3, 1, 1, 0.6f, 3),
            new Entry(ItemIds.Zirh1, 1, 1, 4f), new Entry(ItemIds.Zirh2, 1, 1, 2f, 2), new Entry(ItemIds.Zirh3, 1, 1, 0.6f, 3),
            new Entry(ItemIds.Canta1, 1, 1, 4f), new Entry(ItemIds.Canta2, 1, 1, 2f, 2), new Entry(ItemIds.Canta3, 1, 1, 0.6f, 3),
        };
        static readonly Entry[] Throw = { new Entry(ItemIds.ElBombasi, 1, 2, 3f), new Entry(ItemIds.SisBombasi, 1, 2, 2f) };

        void Awake()
        {
            Instance = this;
            if (database != null) ItemDatabase.Instance = database;
            else database = ItemDatabase.Instance;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void Update()
        {
            if (database == null) return;
            // yeni açılan hücrenin bütün eşyaları tek karede üretilip takılma yapmasın: karede birkaç nokta.
            // Tohum noktanın konumundan gelir, üretim sırası sonucu değiştirmez.
            for (int n = Performance.PerformanceProfile.Current.lootPointsPerFrame; n > 0 && m_Queue.Count > 0; n--)
            {
                int last = m_Queue.Count - 1;
                var q = m_Queue[last]; m_Queue.RemoveAt(last);
                if (q != null) SpawnAt(q); else n++;
            }
            m_Timer -= Time.deltaTime;
            if (m_Timer > 0f) return;
            m_Timer = scanInterval;
            var pts = MapLootPoint.All;
            for (int i = 0; i < pts.Count; i++)
            {
                var p = pts[i];
                if (p == null || m_Done.Contains(p)) continue;
                m_Done.Add(p);
                m_Queue.Add(p);
            }
            // boşaltılan hücrelerin noktalarını unut
            m_Dead.Clear();
            foreach (var p in m_Done) if (p == null) m_Dead.Add(p);
            foreach (var p in m_Dead) m_Done.Remove(p);
        }

        /// <summary>Nokta için kalıcı anahtar (konuma göre; hücre yeniden yüklense de aynı).</summary>
        public static string KeyFor(Vector3 pos) => $"{Mathf.RoundToInt(pos.x * 4f)}_{Mathf.RoundToInt(pos.y * 4f)}_{Mathf.RoundToInt(pos.z * 4f)}";

        void SpawnAt(MapLootPoint p)
        {
            string key = KeyFor(p.transform.position);
            var rng = new System.Random(seed ^ StableHash(key));
            int zoneQ = 1;
            var info = MapRuntime.Instance != null ? MapRuntime.Instance.info : null;
            var zone = info != null ? info.ZoneAt(p.transform.position) : null;
            if (zone != null) zoneQ = zone.lootQuality;
            int tier = Mathf.Clamp(Mathf.Max(p.quality, zoneQ), 1, 3);
            float chance = Mathf.Clamp01(baseChance + 0.12f * (tier - 1) + (p.roomKind == "cephanelik" ? 0.3f : 0f));
            if (rng.NextDouble() > chance) return;

            var list = PickTables(p.roomKind, rng);
            var e = PickEntry(list, tier, rng);
            if (string.IsNullOrEmpty(e.id)) return;
            var def = database.Get(e.id);
            if (def == null) return;
            int n = e.min + rng.Next(Mathf.Max(1, e.max - e.min + 1));
            Spawn(p, def, n, key, Vector3.zero, rng);
            // silahın yanına uygun mermi
            if (def.IsWeapon)
            {
                var ammo = database.Get(ItemIds.AmmoFor(def.id));
                if (ammo != null) Spawn(p, ammo, 30 + rng.Next(31), key + "_m", new Vector3(0.35f, 0f, 0.2f), rng);
            }
            // kaliteli noktalarda ikinci eşya
            if (tier >= 2 && rng.NextDouble() < 0.35)
            {
                var e2 = PickEntry(PickTables(p.roomKind, rng), tier, rng);
                var d2 = database.Get(e2.id);
                if (d2 != null) Spawn(p, d2, e2.min + rng.Next(Mathf.Max(1, e2.max - e2.min + 1)), key + "_2", new Vector3(-0.35f, 0f, -0.2f), rng);
            }
        }

        void Spawn(MapLootPoint p, ItemDefinition def, int n, string key, Vector3 offset, System.Random rng)
        {
            if (ItemPickup.IsLootTaken(key)) return;
            var pos = p.transform.TransformPoint(offset);
            var wi = WorldItem.Spawn(def, n, pos, Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, def.IsWeapon ? 90f : 0f), p.transform);
            if (wi != null) { wi.lootKey = key; SpawnedCount++; }
        }

        /// <summary>Platformdan bağımsız sabit karma (FNV-1a): bütün cihazlarda aynı yağma.</summary>
        public static int StableHash(string s)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char c in s) { h ^= c; h *= 16777619; }
                return (int)h;
            }
        }

        static Entry[] PickTables(string room, System.Random rng)
        {
            // oda türüne göre kategori ağırlıkları: silah, mermi, sağlık, ekipman, bomba
            float[] w;
            switch (room)
            {
                case "cephanelik": w = new[] { 5f, 4f, 1f, 3f, 2f }; break;
                case "hastane": case "banyo": w = new[] { 0.5f, 1f, 6f, 1f, 0.3f }; break;
                case "mutfak": case "oturma": case "yatak": w = new[] { 1.5f, 2f, 2f, 1.5f, 0.6f }; break;
                case "ofis": case "sinif": w = new[] { 1.5f, 2f, 1.5f, 2f, 0.8f }; break;
                case "depo": case "dukkan": w = new[] { 2f, 3f, 1.5f, 2f, 1f }; break;
                case "cati": w = new[] { 2.5f, 2f, 1f, 2f, 1.5f }; break;
                default: w = new[] { 2f, 2.5f, 2f, 2f, 1f }; break;
            }
            var tables = new[] { Weapons, Ammo, Heal, Gear, Throw };
            float sum = 0f; foreach (var x in w) sum += x;
            float r = (float)rng.NextDouble() * sum;
            for (int i = 0; i < w.Length; i++) { r -= w[i]; if (r <= 0f) return tables[i]; }
            return Ammo;
        }

        static Entry PickEntry(Entry[] list, int tier, System.Random rng)
        {
            float sum = 0f;
            foreach (var e in list) if (e.minTier <= tier) sum += e.weight * (e.minTier > 1 ? 1f + 0.5f * (tier - e.minTier) : 1f);
            float r = (float)rng.NextDouble() * sum;
            foreach (var e in list)
            {
                if (e.minTier > tier) continue;
                r -= e.weight * (e.minTier > 1 ? 1f + 0.5f * (tier - e.minTier) : 1f);
                if (r <= 0f) return e;
            }
            return list[0];
        }
    }
}
