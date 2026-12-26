using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Kaldırılabilen arkadaş (eğitim alanındaki yaralı). Kaldırılınca ayağa kalkar, bir süre sonra yeniden düşer.</summary>
    public class AliRevivable : MonoBehaviour
    {
        public static readonly List<AliRevivable> All = new List<AliRevivable>(); public Animator animator; public float knockedAgainAfter = 12f; float m_Up;
        public bool NeedsHelp { get; private set; } = true;
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        void Start() => Play(AliAnim.Loco_Knocked);
        public void Revive() { if (!NeedsHelp) return; NeedsHelp = false; m_Up = 0f; Play(AliAnim.Knocked_GetUp); }
        void Update() { if (NeedsHelp) return; float b = m_Up; m_Up += Time.deltaTime; if (b < 2.6f && m_Up >= 2.6f) Play(AliAnim.Loco_Unarmed); if (m_Up > knockedAgainAfter) { NeedsHelp = true; Play(AliAnim.Loco_Knocked); } }
        void Play(AliAnim a) { if (animator == null || animator.runtimeAnimatorController == null) return; animator.SetFloat(AliHash.StrideRate, 1f); animator.SetFloat(AliHash.OnceSpeed, 1f); animator.CrossFadeInFixedTime(a.ToString(), 0.2f, 0, 0f); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => All.Clear();
    }
}
