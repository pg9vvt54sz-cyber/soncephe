using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Su kütlesi: kutunun üst yüzü su yüzüdür.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class AliWaterVolume : MonoBehaviour
    {
        public static readonly List<AliWaterVolume> All = new List<AliWaterVolume>(); BoxCollider m_Box;
        void OnEnable() { m_Box = GetComponent<BoxCollider>(); m_Box.isTrigger = true; All.Add(this); } void OnDisable() => All.Remove(this);
        public float Surface => m_Box.bounds.max.y;
        /// <summary>Noktanın bulunduğu suyun yüzü; su yoksa false.</summary>
        public static bool Find(Vector3 p, out float surface)
        {
            surface = float.NegativeInfinity; foreach (var w in All) { Bounds b = w.m_Box.bounds; if (p.x < b.min.x || p.x > b.max.x || p.z < b.min.z || p.z > b.max.z || p.y < b.min.y - 0.5f || p.y > b.max.y) continue; surface = Mathf.Max(surface, b.max.y); } return surface > float.NegativeInfinity;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => All.Clear();
    }
}
