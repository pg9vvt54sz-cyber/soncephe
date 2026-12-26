using UnityEngine;

namespace AliCharacter
{
    /// <summary>Eğim ve basamakta ayaklar zemine oturur, kalça alçalır (Unity'nin yerleşik ayak IK'sı). Animator ile aynı nesnede durur. Uzaktaki karakterde ışın atılmaz.</summary>
    [RequireComponent(typeof(Animator))]
    public class AliFootIK : MonoBehaviour
    {
        [Range(0f, 1f)] public float weight = 1f; public float maxStep = 0.42f, damp = 14f;
        AliCharacterController m_Ali; Animator m_Animator; float m_W, m_L, m_R, m_Pelvis; Vector3 m_NL = Vector3.up, m_NR = Vector3.up; Transform m_Cam;
        void Awake() { m_Animator = GetComponent<Animator>(); m_Ali = GetComponentInParent<AliCharacterController>(); }

        void OnAnimatorIK(int layer)
        {
            if (layer != 0 || m_Ali == null || m_Ali.Context == null) return; var c = m_Ali.Context; float dt = Time.deltaTime;
            if (m_Cam == null && Camera.main != null) m_Cam = Camera.main.transform;
            bool near = m_Cam == null || (m_Cam.position - transform.position).sqrMagnitude < c.T.ikDistance * c.T.ikDistance;
            bool on = near && c.S.Mode == MoveMode.Ground && c.S.Able && c.S.Stance != Stance.Prone && !c.S.Reviving && c.Anim.Current != AliAnim.Land_Roll; m_W = Mathf.MoveTowards(m_W, on ? weight : 0f, dt * 6f);
            if (m_W <= 0.001f) { m_L = m_R = m_Pelvis = 0f; return; }
            float k = AliMath.Damp(damp, dt), y = c.Root.position.y; Vector3 l = m_Animator.GetIKPosition(AvatarIKGoal.LeftFoot), r = m_Animator.GetIKPosition(AvatarIKGoal.RightFoot);
            float wl = Cast(l, y, ref m_NL, k), wr = Cast(r, y, ref m_NR, k); m_L = Mathf.Lerp(m_L, wl, k); m_R = Mathf.Lerp(m_R, wr, k); m_Pelvis = Mathf.Lerp(m_Pelvis, Mathf.Min(0f, Mathf.Min(m_L, m_R)), k);
            m_Animator.bodyPosition += Vector3.up * (m_Pelvis * m_W); Set(AvatarIKGoal.LeftFoot, l, m_L, m_NL, y); Set(AvatarIKGoal.RightFoot, r, m_R, m_NR, y);
        }
        /// <summary>Ayağın altındaki zeminin köke göre yüksekliği.</summary>
        float Cast(Vector3 foot, float rootY, ref Vector3 n, float k)
        {
            if (Physics.Raycast(new Vector3(foot.x, rootY + maxStep + 0.1f, foot.z), Vector3.down, out RaycastHit h, maxStep * 2f + 0.2f, AliLayers.Solid, QueryTriggerInteraction.Ignore) && h.normal.y > 0.5f) { n = Vector3.Slerp(n, h.normal, k); return Mathf.Clamp(h.point.y - rootY, -maxStep, maxStep); }
            n = Vector3.Slerp(n, Vector3.up, k); return 0f;
        }
        void Set(AvatarIKGoal g, Vector3 p, float off, Vector3 n, float rootY)
        {
            float lift = Mathf.Clamp01((p.y - rootY - 0.12f) / 0.18f), plant = m_W * (1f - 0.35f * lift);           // havadaki ayak yalnız ötelenir, eğime yatmaz
            m_Animator.SetIKPositionWeight(g, m_W); m_Animator.SetIKPosition(g, p + Vector3.up * off); m_Animator.SetIKRotationWeight(g, plant);
            m_Animator.SetIKRotation(g, Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n), 1f - lift) * m_Animator.GetIKRotation(g));
        }
    }
}
