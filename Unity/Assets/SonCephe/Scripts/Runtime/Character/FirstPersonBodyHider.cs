using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Birinci şahıs modunda kafa kemiğini küçülterek kafa, saç ve kaskı kameradan gizler;
    /// gövde, kollar, eller ve silah görünmeye devam eder (gerçek FPS gövdesi).
    /// Animasyon ve IK bittikten sonra (LateUpdate) uygulanır.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class FirstPersonBodyHider : MonoBehaviour
    {
        public Animator animator;
        public bool hideNeck = false;

        bool m_Hidden;
        Transform m_Head, m_Neck;
        Vector3 m_HeadScale = Vector3.one, m_NeckScale = Vector3.one;
        static readonly Vector3 Tiny = Vector3.one * 0.0001f;

        public bool Hidden
        {
            get => m_Hidden;
            set
            {
                if (m_Hidden == value) return;
                m_Hidden = value;
                if (!value) Restore();
            }
        }

        void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman)
            {
                m_Head = animator.GetBoneTransform(HumanBodyBones.Head);
                m_Neck = animator.GetBoneTransform(HumanBodyBones.Neck);
                if (m_Head != null) m_HeadScale = m_Head.localScale;
                if (m_Neck != null) m_NeckScale = m_Neck.localScale;
            }
        }

        void LateUpdate()
        {
            if (!m_Hidden) return;
            if (m_Head != null) m_Head.localScale = Tiny;
            if (hideNeck && m_Neck != null) m_Neck.localScale = Tiny;
        }

        void Restore()
        {
            if (m_Head != null) m_Head.localScale = m_HeadScale;
            if (m_Neck != null) m_Neck.localScale = m_NeckScale;
        }

        void OnDisable() => Restore();
    }
}
