using UnityEngine;

namespace AliCharacter
{
    [RequireComponent(typeof(LineRenderer))]
    public class AliTracer : MonoBehaviour
    {
        public float speed = 420f, length = 7f; LineRenderer m_Line; Vector3 m_From, m_Dir; float m_Dist, m_At;
        public void Show(Vector3 from, Vector3 to) { if (m_Line == null) m_Line = GetComponent<LineRenderer>(); m_From = from; m_Dir = to - from; m_Dist = m_Dir.magnitude; m_Dir /= Mathf.Max(0.001f, m_Dist); m_At = 0f; Draw(); }
        void Update() { m_At += speed * Time.deltaTime; if (m_At - length > m_Dist) { AliPool.Release(gameObject); return; } Draw(); }
        void Draw() { m_Line.SetPosition(0, m_From + m_Dir * Mathf.Clamp(m_At - length, 0f, m_Dist)); m_Line.SetPosition(1, m_From + m_Dir * Mathf.Min(m_At, m_Dist)); }
    }
}
