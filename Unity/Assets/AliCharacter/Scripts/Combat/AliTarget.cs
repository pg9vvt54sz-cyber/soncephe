using System.Collections;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Atış hedefi: vurulunca devrilir, sonra kalkar.</summary>
    public class AliTarget : MonoBehaviour, IAliDamageable
    {
        public float hp = 100f, resetAfter = 2.5f; public Transform pivot; float m_Hp; bool m_Down; public int Hits { get; private set; }
        void Awake() => m_Hp = hp;
        public void TakeHit(in AliHit h) { Hits++; if (m_Down) return; m_Hp -= h.Damage; if (m_Hp <= 0f) StartCoroutine(Fall()); }
        IEnumerator Fall()
        {
            m_Down = true; Quaternion a = pivot.localRotation, b = a * Quaternion.Euler(-88f, 0f, 0f); for (float t = 0f; t < 1f; t += Time.deltaTime * 5f) { pivot.localRotation = Quaternion.Slerp(a, b, t); yield return null; } pivot.localRotation = b; yield return new WaitForSeconds(resetAfter);
            for (float t = 0f; t < 1f; t += Time.deltaTime * 2f) { pivot.localRotation = Quaternion.Slerp(b, a, t); yield return null; } pivot.localRotation = a; m_Hp = hp; m_Down = false;
        }
    }
}
