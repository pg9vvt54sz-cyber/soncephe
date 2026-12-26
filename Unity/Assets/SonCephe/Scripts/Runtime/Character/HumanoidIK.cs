using SonCephe.Core;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Humanoid IK (Animator'ın IK Pass'i): ayakların zemine tam basması (Foot IK + pelvis düzeltmesi),
    /// baş/gövde ile nişan noktasına bakma, sağa/sola eğilme ve Animation Rigging yoksa el IK.
    /// Animator ile aynı GameObject'te (Model) olmalıdır.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class HumanoidIK : MonoBehaviour
    {
        [Header("Ayak IK")]
        public bool footIK = true;
        public float footRayUp = 0.5f;
        public float footRayDown = 0.75f;
        [Tooltip("Ayak bu yükseklikten (m) fazla kalkınca IK ağırlığı azalır (adım atarken ayak serbest kalır).")]
        public float footLiftFade = 0.12f;
        public float pelvisSmooth = 12f;
        public float maxPelvisDrop = 0.45f;

        [Header("Bakış / Nişan")]
        [Range(0f, 1f)] public float lookBodyWeight = 0.35f;
        [Range(0f, 1f)] public float lookHeadWeight = 0.85f;
        [Range(0f, 1f)] public float lookClamp = 0.55f;
        public float leanAngle = 16f;

        /// <summary>Dünya uzayında bakılacak nokta ve ağırlık (PlayerController / bot yazar).</summary>
        [System.NonSerialized] public Vector3 lookTarget;
        [System.NonSerialized] public float lookWeight;
        [System.NonSerialized] public float lean;   // -1 sol, +1 sağ
        /// <summary>Uzaktaki karakterde ayak ışınları atılmaz (LODOptimizationManager yazar); ağırlık yumuşakça iner, poz sıçramaz.</summary>
        [System.NonSerialized] public bool lodFootIK = true;

        Animator m_Animator;
        CharacterMotor m_Motor;
        WeaponHolder m_Weapons;
        CharacterAnimatorDriver m_Driver;
        HandIKRig m_Rig;
        float m_PelvisOffset;
        float m_FootWeight;
        float m_LeanSmooth;

        public Animator Animator => m_Animator;

        void Awake()
        {
            m_Animator = GetComponent<Animator>();
            m_Motor = GetComponentInParent<CharacterMotor>();
            m_Weapons = GetComponentInParent<WeaponHolder>();
            m_Driver = GetComponentInParent<CharacterAnimatorDriver>();
            m_Rig = GetComponent<HandIKRig>();
        }

        bool FootIKAllowed()
        {
            if (!footIK || !lodFootIK || m_Motor == null) return false;
            MoveMode mode = m_Driver != null ? m_Driver.EffectiveMode : m_Motor.Mode;
            if (mode != MoveMode.Normal) return false;
            if (m_Motor.Stance == Stance.Prone) return false;
            return m_Motor.IsGrounded;
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (layerIndex != 0 || m_Animator == null || !m_Animator.isHuman) return;
            float dt = Time.deltaTime;
            Transform root = m_Motor != null ? m_Motor.transform : transform;

            // ---------------- ayaklar
            m_FootWeight = Mathf.MoveTowards(m_FootWeight, FootIKAllowed() ? 1f : 0f, dt * 6f);
            float targetPelvis = 0f;
            if (m_FootWeight > 0.001f)
            {
                float l = SolveFoot(AvatarIKGoal.LeftFoot, root, out bool hitL);
                float r = SolveFoot(AvatarIKGoal.RightFoot, root, out bool hitR);
                // gövdeyi alçaktaki ayağa göre indir (merdiven/eğim); yükseltme yapılmaz (kapsül zaten yerde)
                float lowest = Mathf.Min(hitL ? l : 0f, hitR ? r : 0f);
                targetPelvis = Mathf.Clamp(lowest, -maxPelvisDrop, 0f) * m_FootWeight;
            }
            else
            {
                m_Animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 0f);
                m_Animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, 0f);
                m_Animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 0f);
                m_Animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, 0f);
            }
            m_PelvisOffset = Mathf.Lerp(m_PelvisOffset, targetPelvis, 1f - Mathf.Exp(-pelvisSmooth * dt));
            if (Mathf.Abs(m_PelvisOffset) > 0.0005f)
                m_Animator.bodyPosition += root.up * m_PelvisOffset;

            // ---------------- eğilme (lean)
            m_LeanSmooth = Mathf.Lerp(m_LeanSmooth, lean, 1f - Mathf.Exp(-10f * dt));
            if (Mathf.Abs(m_LeanSmooth) > 0.01f)
                m_Animator.bodyRotation = Quaternion.AngleAxis(-m_LeanSmooth * leanAngle, root.forward) * m_Animator.bodyRotation;

            // ---------------- bakış
            if (lookWeight > 0.001f)
            {
                m_Animator.SetLookAtWeight(lookWeight, lookBodyWeight, lookHeadWeight, 0f, lookClamp);
                m_Animator.SetLookAtPosition(lookTarget);
            }
            else m_Animator.SetLookAtWeight(0f);

            // ---------------- eller (Animation Rigging yoksa)
            bool rigActive = m_Rig != null && m_Rig.IsBuilt;
            if (ClimbHands()) { }
            else if (!rigActive && m_Weapons != null)
            {
                ApplyHand(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, m_Weapons.RightHandTarget, m_Weapons.RightElbowHint, m_Weapons.RightHandWeight);
                ApplyHand(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, m_Weapons.LeftHandTarget, m_Weapons.LeftElbowHint, m_Weapons.LeftHandWeight);
            }
        }

        bool m_ClimbHands;

        /// <summary>Ali tırmanırken elleri engelin kenarına oturtur (yer CharacterMotor.ClimbHand'den). Dönüş kayıttan gelir.</summary>
        bool ClimbHands()
        {
            bool on = m_Motor != null && m_Motor.IsAliClimb;
            if (!on && !m_ClimbHands) return false;
            m_ClimbHands = on;
            for (int i = 0; i < 2; i++)
            {
                var goal = i == 0 ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
                Vector3 at = default;
                float w = on ? m_Motor.ClimbHand(i == 0, out at) : 0f;
                // kayıttaki el hedefe uzaksa kol gerilmez
                if (w > 0f) w *= 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.38f, 0.62f, Vector3.Distance(m_Animator.GetIKPosition(goal), at)));
                m_Animator.SetIKPositionWeight(goal, w);
                m_Animator.SetIKRotationWeight(goal, 0f);
                m_Animator.SetIKHintPositionWeight(i == 0 ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow, 0f);
                if (w > 0f) m_Animator.SetIKPosition(goal, at);
            }
            return on;
        }

        void ApplyHand(AvatarIKGoal goal, AvatarIKHint hint, Transform target, Transform hintT, float w)
        {
            if (target == null || w <= 0.001f)
            {
                m_Animator.SetIKPositionWeight(goal, 0f);
                m_Animator.SetIKRotationWeight(goal, 0f);
                m_Animator.SetIKHintPositionWeight(hint, 0f);
                return;
            }
            m_Animator.SetIKPositionWeight(goal, w);
            m_Animator.SetIKRotationWeight(goal, w);
            m_Animator.SetIKPosition(goal, target.position);
            // humanoid IK hedef dönüşü T-poza göre normalize: WeaponHolder 'IKGoalRotation' değerini verir
            m_Animator.SetIKRotation(goal, goal == AvatarIKGoal.RightHand ? m_Weapons.RightGoalRotation : m_Weapons.LeftGoalRotation);
            if (hintT != null)
            {
                m_Animator.SetIKHintPositionWeight(hint, w * 0.8f);
                m_Animator.SetIKHintPosition(hint, hintT.position);
            }
        }

        /// <summary>Ayağı zemine oturtur; zeminin kök düzlemine göre yüksekliğini döndürür.</summary>
        float SolveFoot(AvatarIKGoal goal, Transform root, out bool hitGround)
        {
            Vector3 animPos = m_Animator.GetIKPosition(goal);
            Quaternion animRot = m_Animator.GetIKRotation(goal);
            float footBottom = goal == AvatarIKGoal.LeftFoot ? m_Animator.leftFeetBottomHeight : m_Animator.rightFeetBottomHeight;
            Vector3 up = root.up;
            // animasyondaki ayak yüksekliği (kök düzlemine göre)
            float animHeight = Vector3.Dot(animPos - root.position, up) - footBottom;
            Vector3 flat = animPos - up * Vector3.Dot(animPos - root.position, up);
            Vector3 origin = flat + up * footRayUp;
            hitGround = Physics.Raycast(origin, -up, out var hit, footRayUp + footRayDown, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            float w = m_FootWeight * (1f - Mathf.Clamp01((animHeight - 0.02f) / Mathf.Max(0.01f, footLiftFade)));
            if (!hitGround)
            {
                m_Animator.SetIKPositionWeight(goal, 0f);
                m_Animator.SetIKRotationWeight(goal, 0f);
                return 0f;
            }
            float groundH = Vector3.Dot(hit.point - root.position, up);
            Vector3 target = hit.point + up * (footBottom + Mathf.Max(0f, animHeight));
            Quaternion slope = Quaternion.FromToRotation(up, hit.normal);
            m_Animator.SetIKPositionWeight(goal, w);
            m_Animator.SetIKRotationWeight(goal, w * 0.85f);
            m_Animator.SetIKPosition(goal, target);
            m_Animator.SetIKRotation(goal, slope * animRot);
            return groundH;
        }
    }
}
