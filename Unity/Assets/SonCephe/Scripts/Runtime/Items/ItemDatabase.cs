using System.Collections.Generic;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Items
{
    /// <summary>Bütün eşya tanımları. Kimlikle arama yapar.</summary>
    [CreateAssetMenu(menuName = "Son Cephe/Eşya Veritabanı", fileName = "EsyaVeritabani")]
    public class ItemDatabase : ScriptableObject
    {
        public List<ItemDefinition> items = new List<ItemDefinition>();

        static ItemDatabase s_Instance;
        Dictionary<string, ItemDefinition> m_Map;

        /// <summary>Etkin veritabanı. Sahnedeki Inventory / LootSpawner / arayüz atar.</summary>
        public static ItemDatabase Instance
        {
            get => s_Instance;
            set { s_Instance = value; if (value != null) value.m_Map = null; }
        }

        public ItemDefinition Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (m_Map == null || m_Map.Count != items.Count)
            {
                m_Map = new Dictionary<string, ItemDefinition>();
                foreach (var it in items) if (it != null && !string.IsNullOrEmpty(it.id)) m_Map[it.id] = it;
            }
            return m_Map.TryGetValue(id, out var d) ? d : null;
        }

        public static ItemDefinition Find(string id) => s_Instance != null ? s_Instance.Get(id) : null;
    }
}
