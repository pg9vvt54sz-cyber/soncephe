using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Kask / yelek / çanta görselleri. Kask gizlenebilir (ayarlar: "Kaskı gizle"); gizlenince yalnızca görsel kapanır,
    /// koruma değeri hasar sisteminde (oynanış aşaması) değişmeden kalır.
    /// </summary>
    public class EquipmentVisuals : MonoBehaviour
    {
        public EquipmentSockets sockets;
        public GameObject helmetPrefab;
        public GameObject backpackPrefab;
        public GameObject vestPrefab;
        [Range(0, 3)] public int helmetLevel = 1;
        [Range(0, 3)] public int backpackLevel;
        [Range(0, 3)] public int vestLevel;

        GameObject m_Helmet, m_Backpack, m_Vest;

        public bool HelmetHidden
        {
            get => SCSettings.HideHelmet;
            set { SCSettings.HideHelmet = value; Refresh(); }
        }

        void Start()
        {
            if (sockets == null) sockets = GetComponent<EquipmentSockets>();
            SetHelmet(helmetLevel > 0 ? helmetPrefab : null, helmetLevel);
            SetBackpack(backpackLevel > 0 ? backpackPrefab : null, backpackLevel);
            SetVest(vestLevel > 0 ? vestPrefab : null, vestLevel);
            SCSettings.Changed += Refresh;
        }

        void OnDestroy() => SCSettings.Changed -= Refresh;

        public void SetHelmet(GameObject prefab, int level) { helmetLevel = level; Swap(ref m_Helmet, prefab, SocketId.Helmet); Refresh(); }
        public void SetBackpack(GameObject prefab, int level) { backpackLevel = level; Swap(ref m_Backpack, prefab, SocketId.Backpack); }
        public void SetVest(GameObject prefab, int level) { vestLevel = level; Swap(ref m_Vest, prefab, SocketId.Vest); }

        void Swap(ref GameObject slot, GameObject prefab, SocketId socket)
        {
            if (slot != null) Destroy(slot);
            slot = null;
            if (prefab == null || sockets == null) return;
            var parent = sockets.Get(socket);
            if (parent == null) return;
            slot = Instantiate(prefab, parent, false);
            slot.transform.localScale = Vector3.one * sockets.Scale;
            SCLayers.SetLayerRecursive(slot, gameObject.layer);
            foreach (var c in slot.GetComponentsInChildren<Collider>()) c.enabled = false;
        }

        void Refresh()
        {
            if (m_Helmet != null) m_Helmet.SetActive(!SCSettings.HideHelmet);
        }
    }
}
