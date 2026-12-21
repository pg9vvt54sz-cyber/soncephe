using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>Uçaktayken kamera: uçağın çevresinde serbestçe döndürülebilen yörünge kamerası (fare/dokunmatik bakış).</summary>
    public class DropPlaneCamera : MonoBehaviour
    {
        public float distance = 46f;
        public float height = 7f;
        public float degreesPerPixel = 0.15f;
        public float pitchMin = -10f, pitchMax = 60f;
        public float smooth = 6f;

        public bool Active { get; private set; }
        Camera m_Cam;
        Transform m_Target;
        float m_Yaw, m_Pitch = 14f;
        Vector3 m_Pos;

        public void Activate(Camera cam, Transform target, float initialYaw)
        {
            m_Cam = cam; m_Target = target;
            if (m_Cam == null || m_Target == null) { Active = false; return; }
            m_Yaw = initialYaw + 35f;   // arka-yan görünüm
            m_Pitch = 14f;
            Active = true;
            m_Pos = Desired();
            m_Cam.transform.position = m_Pos;
            m_Cam.transform.LookAt(m_Target.position + Vector3.up * 2f);
        }

        public void Deactivate() { Active = false; }

        Vector3 Desired()
        {
            var rot = Quaternion.Euler(m_Pitch, m_Yaw, 0f);
            return m_Target.position + rot * new Vector3(0f, 0f, -distance) + Vector3.up * height;
        }

        void LateUpdate()
        {
            if (!Active || m_Cam == null || m_Target == null) return;
            float dt = Time.deltaTime;
            Vector2 d = SCInput.LookDelta * degreesPerPixel;
            m_Yaw += d.x;
            m_Pitch = Mathf.Clamp(m_Pitch - d.y, pitchMin, pitchMax);
            // uçak hızla ilerlerken gecikmesiz takip (yalnız yörünge açısı yumuşar)
            m_Pos = Desired();
            var ct = m_Cam.transform;
            ct.position = m_Pos;
            var look = Quaternion.LookRotation((m_Target.position + Vector3.up * 2f) - m_Pos, Vector3.up);
            ct.rotation = Quaternion.Slerp(ct.rotation, look, 1f - Mathf.Exp(-smooth * 4f * dt));
        }
    }
}
