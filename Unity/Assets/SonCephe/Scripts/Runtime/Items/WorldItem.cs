using System.Collections.Generic;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Items
{
    /// <summary>
    /// Yerde duran eşya. Oyuncu yaklaşınca ItemPickup adını, ikonunu ve miktarını gösterir.
    /// Bırakılan eşyalar havuzdan gelir; yağma eşyaları hücre sahnesiyle birlikte yok olur.
    /// </summary>
    public class WorldItem : MonoBehaviour, IIndexed, IGridItem
    {
        public static readonly List<WorldItem> All = new List<WorldItem>();
        // yakındaki eşya sorusu bölgesel yanıtlanır: her karakterin her taraması haritadaki bütün eşyaları gezmez
        static readonly SpatialGrid<WorldItem> s_Grid = new SpatialGrid<WorldItem>(8f);

        /// <summary>Yatay uzaklığı radius'u aşmayan eşyaları listeye ekler (sırasız).</summary>
        public static void Near(Vector3 p, float radius, List<WorldItem> result) => s_Grid.Query(p.x, p.z, radius, result);

        public ItemDefinition def;
        [Min(1)] public int count = 1;
        [Tooltip("Kask/zırh için kalan dayanıklılık (-1 = tam)")] public float durability = -1f;
        [Tooltip("Yağma noktası anahtarı (toplanınca bir daha doğmasın diye)")] public string lootKey;
        [Tooltip("Silah için şarjörde kalan mermi (-1 = bilinmiyor: dolu şarjör)")] public int magazine = -1;

        GameObject m_Visual;
        bool m_Pooled;

        static readonly Dictionary<ItemDefinition, Stack<WorldItem>> s_Pool = new Dictionary<ItemDefinition, Stack<WorldItem>>();
        static Transform s_PoolRoot;

        public string Label => def == null ? "?" : count > 1 ? $"{def.FullName} x{count}" : def.FullName;
        public Sprite Icon => def != null ? def.icon : null;

        int IIndexed.ListIndex { get; set; } = -1;
        long IGridItem.GridCell { get; set; }
        int IGridItem.GridSlot { get; set; } = -1;
        void OnEnable() { All.AddIndexed(this); Placed(); }
        void OnDisable() { All.RemoveIndexed(this); s_Grid.Remove(this); }
        /// <summary>Eşyanın yeri değişti: ızgaradaki gözü güncellenir.</summary>
        public void Placed() { var p = transform.position; s_Grid.Put(this, p.x, p.z); }

        /// <summary>Eşya oluşturur (havuzdan veya yeni). Zemine oturtmak için yukarıdan aşağı ışın atar.</summary>
        public static WorldItem Spawn(ItemDefinition def, int count, Vector3 pos, Quaternion rot, Transform parent = null, float durability = -1f, bool snapToGround = true)
        {
            if (def == null || count <= 0) return null;
            WorldItem wi = null;
            if (parent == null && s_Pool.TryGetValue(def, out var st))
                while (st.Count > 0 && wi == null) wi = st.Pop();
            if (wi == null)
            {
                var go = new GameObject("Esya_" + def.id);
                wi = go.AddComponent<WorldItem>();
                wi.def = def;
                wi.BuildVisual();
            }
            wi.m_Pooled = parent == null;
            wi.transform.SetParent(parent, false);
            if (snapToGround && Physics.Raycast(pos + Vector3.up * 0.8f, Vector3.down, out var hit, 3f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                pos = hit.point + Vector3.up * 0.02f;
            wi.transform.SetPositionAndRotation(pos, rot);
            wi.count = count;
            wi.durability = durability;
            wi.lootKey = null;
            wi.magazine = -1;   // havuzdan gelen eşyada eski değer kalmasın
            wi.gameObject.SetActive(true);
            wi.Placed();   // yeni nesne açılırken henüz yerinde değildi
            return wi;
        }

        void BuildVisual()
        {
            if (def.worldPrefab != null)
            {
                m_Visual = Instantiate(def.worldPrefab, transform, false);
                m_Visual.transform.localPosition = Vector3.zero;
                m_Visual.transform.localRotation = Quaternion.identity;
                // yerdeki eşyalar fizik ve mermiyi engellemesin: görsel collider'ları kapat, tek tetik collider ekle
                foreach (var c in m_Visual.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                foreach (var rb in m_Visual.GetComponentsInChildren<Rigidbody>(true)) rb.isKinematic = true;
                foreach (var mb in m_Visual.GetComponentsInChildren<MonoBehaviour>(true)) mb.enabled = false;
            }
            else
            {
                m_Visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                m_Visual.transform.SetParent(transform, false);
                m_Visual.transform.localScale = new Vector3(0.3f, 0.2f, 0.3f);
                m_Visual.transform.localPosition = new Vector3(0f, 0.1f, 0f);
                var c = m_Visual.GetComponent<Collider>(); if (c != null) Destroy(c);
            }
            var b = new Bounds(transform.position, Vector3.zero);
            bool any = false;
            foreach (var r in m_Visual.GetComponentsInChildren<Renderer>())
            {
                if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = any ? transform.InverseTransformPoint(b.center) : new Vector3(0f, 0.1f, 0f);
            box.size = any ? Vector3.Max(b.size + Vector3.one * 0.1f, Vector3.one * 0.25f) : Vector3.one * 0.35f;
            SCLayers.SetLayerRecursive(gameObject, SCLayers.Get(SCLayers.Pickup));
        }

        /// <summary>Toplandı / yok edildi: havuza döner (yağma eşyaları yok edilir).</summary>
        public void Despawn()
        {
            if (!m_Pooled)
            {
                Destroy(gameObject);
                return;
            }
            gameObject.SetActive(false);
            if (s_PoolRoot == null) { s_PoolRoot = new GameObject("EsyaHavuzu").transform; DontDestroyOnLoad(s_PoolRoot.gameObject); }
            transform.SetParent(s_PoolRoot, false);
            if (!s_Pool.TryGetValue(def, out var st)) s_Pool[def] = st = new Stack<WorldItem>();
            st.Push(this);
        }
    }
}
