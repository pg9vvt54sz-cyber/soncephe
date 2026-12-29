using System.Collections.Generic;
using SonCephe.Core;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Items
{
    /// <summary>
    /// Oyuncunun eşya toplaması: yakındaki yerdeki eşyaları tarar, en yakınını Focus yapar (HUD adını, ikonunu,
    /// miktarını gösterir), Etkileşim (F / mobil buton) ile toplar. Otomatik toplama ayarı açıksa uygun eşyaları
    /// kendisi alır. Envanter arayüzü Nearby listesini "Yakındakiler" bölümünde gösterir.
    /// </summary>
    [RequireComponent(typeof(Inventory))]
    public class ItemPickup : MonoBehaviour
    {
        public float reach = 2.2f;
        public float nearbyRadius = 3.5f;
        public float autoPickupRadius = 1.6f;
        public float scanInterval = 0.15f;
        public Transform view;

        public static WorldItem Focus { get; private set; }
        public static string FocusText
        {
            get
            {
                if (Focus == null) return null;
                // gösterge bunu her karede sorar: metin yalnızca odak ya da adet değişince kurulur
                if (!ReferenceEquals(s_TextOf, Focus) || s_TextCount != Focus.count || !ReferenceEquals(s_TextDef, Focus.def)) { s_TextOf = Focus; s_TextCount = Focus.count; s_TextDef = Focus.def; s_Text = "AL: " + Focus.Label; }
                return s_Text;
            }
        }
        static WorldItem s_TextOf; static ItemDefinition s_TextDef; static int s_TextCount; static string s_Text;
        public static ItemPickup Local { get; private set; }

        /// <summary>Yakındaki (görüş hattındaki) eşyalar, yakından uzağa.</summary>
        public readonly List<WorldItem> Nearby = new List<WorldItem>();

        static readonly HashSet<string> s_TakenLoot = new HashSet<string>();
        public static bool IsLootTaken(string key) => !string.IsNullOrEmpty(key) && s_TakenLoot.Contains(key);
        public static void MarkLootTaken(string key) { if (!string.IsNullOrEmpty(key)) s_TakenLoot.Add(key); }
        public static void ResetLootMemory() => s_TakenLoot.Clear();

        Inventory m_Inv;
        float m_Scan, m_AutoCooldown;
        float m_FocusDist;

        void Awake()
        {
            m_Inv = GetComponent<Inventory>();
            if (GetComponent<Player.PlayerController>() != null || Local == null) Local = this;
        }

        void OnDisable() { if (Local == this) Focus = null; }
        void OnDestroy() { if (Local == this) Local = null; }

        void Update()
        {
            m_Scan -= Time.deltaTime;
            m_AutoCooldown -= Time.deltaTime;
            if (m_Scan <= 0f) { m_Scan = scanInterval; Scan(); }
            if (Local != this) return;

            if (Focus != null && SCInput.Down(SCAction.Interact))
            {
                // kapı daha yakınsa F kapıya aittir
                var door = DoorInteractor.Focus;
                bool doorFirst = door != null && Vector3.Distance(transform.position, door.transform.position) < m_FocusDist;
                if (!doorFirst) { m_Inv.PickUp(Focus); Scan(); }
            }
            if (SCSettings.AutoPickup && m_AutoCooldown <= 0f) AutoPickup();
        }

        static readonly List<WorldItem> s_Near = new List<WorldItem>(32);

        void Scan()
        {
            Nearby.Clear();
            s_Near.Clear();
            WorldItem.Near(transform.position, nearbyRadius, s_Near);
            if (s_Near.Count == 0) { if (Local == this) { Focus = null; m_FocusDist = 0f; } return; }
            Vector3 eye = transform.position + Vector3.up * 1.2f;
            Vector3 fwd = view != null ? Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized : transform.forward;
            WorldItem best = null; float bestScore = float.MaxValue; float bestDist = 0f;
            for (int i = 0; i < s_Near.Count; i++)
            {
                var wi = s_Near[i];
                if (wi == null || wi.def == null) continue;
                Vector3 p = wi.transform.position;
                float d = Vector3.Distance(transform.position, p);
                if (d > nearbyRadius) continue;
                if (Mathf.Abs(p.y - transform.position.y) > 2.2f) continue;   // başka kat
                Vector3 to = p + Vector3.up * 0.1f - eye;
                if (Physics.Raycast(eye, to.normalized, to.magnitude - 0.1f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) continue;   // duvarın arkası
                Nearby.Add(wi);
                if (d > reach) continue;
                float score = d - Vector3.Dot(fwd, (p - transform.position).normalized) * 0.6f;
                if (score < bestScore) { bestScore = score; best = wi; bestDist = d; }
            }
            // yakından uzağa: birkaç öğe için yerinde sıralama (yakalayan lambda her taramada bellek ayırıyordu)
            Vector3 me = transform.position;
            for (int i = 1; i < Nearby.Count; i++)
            {
                var x = Nearby[i]; float dx = (x.transform.position - me).sqrMagnitude; int j = i - 1;
                while (j >= 0 && (Nearby[j].transform.position - me).sqrMagnitude > dx) { Nearby[j + 1] = Nearby[j]; j--; }
                Nearby[j + 1] = x;
            }
            if (Local == this) { Focus = best; m_FocusDist = bestDist; }
        }

        void AutoPickup()
        {
            var ammo = m_Inv.CarriedAmmoIds();
            foreach (var wi in Nearby)
            {
                if (wi == null || !wi.gameObject.activeInHierarchy) continue;
                if (Vector3.Distance(wi.transform.position, transform.position) > autoPickupRadius) break;
                bool slotFree = m_Inv.WeaponSlotFreeFor(wi.def);
                if (!m_Inv.Model.ShouldAutoPickup(wi.def, wi.count, ammo, slotFree)) continue;
                if (m_Inv.PickUp(wi) > 0)
                {
                    m_AutoCooldown = 0.25f;
                    Scan();
                    return;
                }
            }
        }
    }
}
