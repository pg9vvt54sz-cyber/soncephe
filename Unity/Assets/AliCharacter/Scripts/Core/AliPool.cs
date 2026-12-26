using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Küçük nesne havuzu (mermi izi, isabet, bomba). Yeni nesne yalnız havuz boşken üretilir.</summary>
    public static class AliPool
    {
        static readonly Dictionary<GameObject, Stack<GameObject>> s_Free = new Dictionary<GameObject, Stack<GameObject>>();
        public static GameObject Get(GameObject prefab, Vector3 p, Quaternion q)
        {
            if (prefab == null) return null;
            if (s_Free.TryGetValue(prefab, out var st)) while (st.Count > 0) { var g = st.Pop(); if (g == null) continue; g.transform.SetPositionAndRotation(p, q); g.SetActive(true); return g; }
            var n = Object.Instantiate(prefab, p, q); if (!n.TryGetComponent(out AliPooled tag)) tag = n.AddComponent<AliPooled>(); tag.source = prefab; if (!n.activeSelf) n.SetActive(true); return n;
        }
        public static void Release(GameObject g)
        {
            if (g == null) return; var p = g.GetComponent<AliPooled>();
            if (p == null || p.source == null) { Object.Destroy(g); return; }
            if (!g.activeSelf) return; g.SetActive(false);
            if (!s_Free.TryGetValue(p.source, out var st)) s_Free[p.source] = st = new Stack<GameObject>(); st.Push(g);
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => s_Free.Clear();
    }
}
