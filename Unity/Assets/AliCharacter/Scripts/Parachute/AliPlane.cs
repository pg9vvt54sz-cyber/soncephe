using UnityEngine;

namespace AliCharacter
{
    /// <summary>Düz uçan uçak. Yolcu binince başa döner; rotanın sonunda hâlâ içeride olan otomatik atlar.</summary>
    public class AliPlane : MonoBehaviour
    {
        public Transform seat, door; public Vector3 from = new Vector3(-600f, 480f, 0f), to = new Vector3(600f, 480f, 0f); public float speed = 60f; [Tooltip("Rotanın bu oranında zorla atlatır")] public float forceAt = 0.85f; float m_T; bool m_Fly; public Vector3 Velocity => m_Fly ? (to - from).normalized * speed : Vector3.zero; public bool Flying => m_Fly; public bool MustJump => m_T >= forceAt; public bool DoorOpen => m_T > 0.05f;
        public void Begin() { m_T = 0f; m_Fly = true; Place(); }
        void Update() { if (!m_Fly) return; m_T += speed * Time.deltaTime / Vector3.Distance(from, to); Place(); if (m_T >= 1f) m_Fly = false; }
        void Place() => transform.SetPositionAndRotation(Vector3.Lerp(from, to, m_T), Quaternion.LookRotation(to - from));
    }
}
