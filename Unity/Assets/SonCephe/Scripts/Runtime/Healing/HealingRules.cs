using SonCephe.Items;
using UnityEngine;

namespace SonCephe.Healing
{
    /// <summary>İyileştirme eşyası tanımı (saf veri; Unity bileşeni değil, test edilebilir).</summary>
    public struct HealItemSpec
    {
        public string id;
        public string displayName;  // Türkçe ad
        public float amount;        // eklenen can (cap'e kadar)
        public float cap;           // bu eşya canı en fazla buraya kadar çıkarır
        public float duration;      // kullanım süresi (sn)

        public bool IsValid => !string.IsNullOrEmpty(id);
    }

    public static class HealingRules
    {
        public static readonly HealItemSpec Bandaj = new HealItemSpec { id = ItemIds.Bandaj, displayName = "Bandaj", amount = 10f, cap = 75f, duration = 4f };
        public static readonly HealItemSpec IlkYardim = new HealItemSpec { id = ItemIds.IlkYardim, displayName = "İlk Yardım Kiti", amount = 75f, cap = 75f, duration = 6f };
        public static readonly HealItemSpec SaglikCantasi = new HealItemSpec { id = ItemIds.SaglikCantasi, displayName = "Sağlık Çantası", amount = 100f, cap = 100f, duration = 8f };

        public static readonly HealItemSpec[] All = { Bandaj, IlkYardim, SaglikCantasi };

        public static HealItemSpec Get(string id)
        {
            foreach (var s in All) if (s.id == id) return s;
            return default;
        }

        /// <summary>Eşya şu an bir işe yarar mı (can sınırın altında mı)?</summary>
        public static bool CanUse(float health, float maxHealth, in HealItemSpec s)
        {
            if (!s.IsValid || health <= 0f) return false;
            return health < Mathf.Min(s.cap, maxHealth) - 0.01f;
        }

        /// <summary>İyileştirme sonrası can. Hiçbir zaman cap'i ve maxHealth'i geçmez, mevcut canı düşürmez.</summary>
        public static float Apply(float health, float maxHealth, in HealItemSpec s)
        {
            if (!CanUse(health, maxHealth, s)) return health;
            float limit = Mathf.Min(s.cap, maxHealth);
            return Mathf.Max(health, Mathf.Min(limit, health + s.amount));
        }
    }
}
