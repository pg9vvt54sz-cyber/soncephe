using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Merdiven: nesne en altta, basamak düzleminde durur; +Z duvara (tırmanırken bakılan yöne) bakar. Basamak aralığı 28 cm'dir.</summary>
    public class AliLadder : MonoBehaviour
    {
        public static readonly List<AliLadder> All = new List<AliLadder>();
        [Tooltip("Dipten üst zemine yükseklik")] public float height = 5.6f; public float width = 0.5f; [Tooltip("Basamaktan duvara uzaklık")] public float gap = 0.2f; [Tooltip("Tepede üstüne çıkılacak zemin var")] public bool topExit = true;
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        public Vector3 Forward => transform.forward;
        public Vector3 At(float h, float back) => transform.position + Vector3.up * h - transform.forward * back;
        public Vector3 Edge => At(height, -gap);
        /// <summary>Karakter dipten (ya da gövdesi boyunca bir yerden) ya da tepeden tutunabilir mi?</summary>
        public bool CanGrab(Vector3 feet, Vector3 face, float top, out bool fromTop)
        {
            Vector3 l = Quaternion.Inverse(transform.rotation) * (feet - transform.position); fromTop = false; if (Mathf.Abs(l.x) > width * 0.5f + 0.4f) return false;
            if (topExit && Mathf.Abs(l.y - height) < 0.5f && l.z > gap - 0.15f && l.z < gap + 1.3f) { fromTop = true; return true; }
            return l.y > -0.5f && l.y < top + 0.6f && l.z < 0.25f && l.z > -1.15f && Vector3.Dot(face, transform.forward) > 0.35f;
        }
        void OnDrawGizmos() { Gizmos.color = Color.yellow; Vector3 r = transform.right * width * 0.5f; for (float y = LadderRules.Rung; y <= height + 0.01f; y += LadderRules.Rung) Gizmos.DrawLine(At(y, 0f) - r, At(y, 0f) + r); Gizmos.color = Color.cyan; Gizmos.DrawLine(At(height, 0f), Edge); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => All.Clear();
    }
}
