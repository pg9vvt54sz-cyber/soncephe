using UnityEngine;

namespace AliCharacter
{
    /// <summary>Paraşüt kubbesi ve ipleri: açılırken şişer, dönüşte yatar, inişte bırakılır.</summary>
    public class AliCanopy : MonoBehaviour
    {
        public Transform dome; public LineRenderer[] lines = new LineRenderer[0]; public Transform[] lineTops = new Transform[0]; float m_Open, m_Roll, m_Pitch, m_Loose = -1f; Transform m_Left, m_Right; Vector3 m_Drift;
        public void Attach(Transform parent, Transform l, Transform r) { m_Left = l; m_Right = r; m_Open = 0f; m_Roll = m_Pitch = 0f; m_Loose = -1f; transform.SetParent(parent, false); transform.localPosition = Vector3.zero; transform.localRotation = Quaternion.identity; gameObject.SetActive(true); Pose(); }
        public void Steer(float roll, float pitch, float dt) { float k = AliMath.Damp(3f, dt); m_Roll = Mathf.Lerp(m_Roll, roll, k); m_Pitch = Mathf.Lerp(m_Pitch, pitch, k); }
        public void Detach(Vector3 drift) { if (m_Loose >= 0f) return; transform.SetParent(null, true); m_Loose = 0f; m_Drift = drift; }
        void LateUpdate()
        {
            float dt = Time.deltaTime; m_Open = Mathf.MoveTowards(m_Open, 1f, dt / 0.9f); if (m_Loose >= 0f) { m_Loose += dt; transform.position += (m_Drift + Vector3.down * 1.2f) * dt; if (m_Loose > 3f) { gameObject.SetActive(false); return; } } Pose();
        }
        void Pose()
        {
            float o = AliMath.Smooth(m_Open), fall = m_Loose >= 0f ? Mathf.Clamp01(1f - m_Loose / 3f) : 1f; dome.localScale = new Vector3(Mathf.Lerp(0.12f, 1f, o), Mathf.Lerp(0.5f, 1f, o) * Mathf.Max(0.05f, fall), Mathf.Lerp(0.12f, 1f, o)); if (m_Loose < 0f) transform.localRotation = Quaternion.Euler(m_Pitch, 0f, m_Roll);
            for (int i = 0; i < lines.Length && i < lineTops.Length; i++) { bool on = m_Loose < 0f && m_Left != null; if (lines[i].enabled != on) lines[i].enabled = on; if (!on) continue; lines[i].SetPosition(0, (i % 2 == 0 ? m_Left : m_Right).position); lines[i].SetPosition(1, lineTops[i].position); }
        }
    }
}
