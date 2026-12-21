using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Harita ışıkları: gece açık, gündüz kapalı (ateşler her zaman). Aynı anda en fazla maxActive gerçek zamanlı ışık
    /// (mobil). Gece/gündüz sistemi SetNight çağırır.
    /// </summary>
    public class MapLightManager : MonoBehaviour
    {
        public static MapLightManager Instance { get; private set; }

        public bool night;
        public int maxActive = 8;
        public float maxDistance = 70f;
        public float refreshInterval = 0.25f;
        public Transform viewer;

        float m_Next;
        readonly System.Collections.Generic.List<MapLight> m_Sorted = new System.Collections.Generic.List<MapLight>(256);

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }

        public static void SetNight(bool on)
        {
            if (Instance != null) Instance.night = on;
        }

        void Update()
        {
            float t = Time.time;
            if (t >= m_Next)
            {
                m_Next = t + refreshInterval;
                Refresh();
            }
            for (int i = 0; i < m_Sorted.Count; i++)
            {
                var l = m_Sorted[i];
                if (l != null && l.lightComp != null && l.lightComp.enabled) l.Tick(t);
            }
        }

        void Refresh()
        {
            Transform v = viewer;
            if (v == null && Camera.main != null) v = Camera.main.transform;
            if (v == null) return;
            Vector3 p = v.position;
            float md = maxDistance * maxDistance;
            m_Sorted.Clear();
            foreach (var l in MapLight.All)
            {
                if (l == null || l.lightComp == null) continue;
                l.sqrDist = (l.transform.position - p).sqrMagnitude;
                bool wanted = (night || l.alwaysOn) && l.sqrDist < md;
                if (wanted) m_Sorted.Add(l); else l.lightComp.enabled = false;
            }
            m_Sorted.Sort((a, b) => a.sqrDist.CompareTo(b.sqrDist));
            for (int i = 0; i < m_Sorted.Count; i++) m_Sorted[i].lightComp.enabled = i < maxActive;
        }
    }
}
