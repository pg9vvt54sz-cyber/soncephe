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
        float m_LeanSmooth, m_ArmedRun;

        float m_AliCrouch, m_AliUpright;                     // Ali: çömelme düzeltmesi ve gövde dikliği ağırlıkları
        readonly float[] m_AliToe = new float[2];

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
            AliMovement ali = m_Motor != null ? m_Motor.ali : null;
            if (ali != null) AliWeights(ali, dt);
            if (footIK && lodFootIK && m_Motor != null && m_Motor.IsAliClimb)
            {
                // Kök yolunu değiştirmeden yalnızca yüzeye giren tabanı kaldır.
                ClimbFoot(AvatarIKGoal.LeftFoot, root.up, m_Animator.leftFeetBottomHeight);
                ClimbFoot(AvatarIKGoal.RightFoot, root.up, m_Animator.rightFeetBottomHeight);
            }
            else if (m_FootWeight > 0.001f)
            {
                float l = SolveFoot(AvatarIKGoal.LeftFoot, root, ali, dt, out bool hitL);
                float r = SolveFoot(AvatarIKGoal.RightFoot, root, ali, dt, out bool hitR);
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
            if (ali != null && m_AliCrouch > 0.001f && ali.crouchRun > 0.001f)
            {
                // çömelerek hızlı gidişte bacaklar koşu kaydından: kalça çömelme yüksekliğine iner, ayaklar IK ile yerinde kalır
                float drop = Mathf.Lerp(AliMovement.CrouchHipDrop, AliMovement.CrouchHipDropBack, ali.crouchBack) * m_Animator.humanScale;
                m_Animator.bodyPosition -= root.up * (drop * ali.crouchRun * m_AliCrouch * m_FootWeight);
            }

            if (ali != null)
            {
                AliUpright(ali, root);
                var hold = m_Weapons != null ? m_Weapons.CurrentHold : HoldType.None;
                bool run = m_Motor.Mode == MoveMode.Normal && m_Motor.IsGrounded &&
                    m_Motor.Stance == Stance.Stand && !m_Motor.IsAiming && m_Motor.LocalVelocity.z > 3f &&
                    (hold == HoldType.Rifle || hold == HoldType.Pistol);
                m_ArmedRun = Mathf.Lerp(m_ArmedRun, run ? 1f : 0f, 1f - Mathf.Exp(-12f * dt));
                if (m_ArmedRun > 0.001f)
                {
                    PitchBone(HumanBodyBones.Spine, root.right, 4f * m_ArmedRun);
                    PitchBone(HumanBodyBones.Neck, root.right, 2f * m_ArmedRun);
                }
            }

            // ---------------- eğilme (lean)
            m_LeanSmooth = Mathf.Lerp(m_LeanSmooth, lean, 1f - Mathf.Exp(-10f * dt));
            if (Mathf.Abs(m_LeanSmooth) > 0.01f)
                m_Animator.bodyRotation = Quaternion.AngleAxis(-m_LeanSmooth * leanAngle, root.forward) * m_Animator.bodyRotation;

            // ---------------- bakış
            if (lookWeight > 0.001f)
            {
                // Ali: gövde tek parça döner; nişan ve ateş dışında bakış yalnız başı çevirir
                float bodyLook = ali != null ? Mathf.Lerp(ali.lookBodyRelaxed, lookBodyWeight, m_Motor.IsAiming ? 1f : ali.Combat) : lookBodyWeight;
                m_Animator.SetLookAtWeight(lookWeight, bodyLook, lookHeadWeight, 0f, lookClamp);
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

        void PitchBone(HumanBodyBones id, Vector3 axis, float degrees)
        {
            Transform bone = m_Animator.GetBoneTransform(id);
            if (bone == null || bone.parent == null) return;
            var pitch = Quaternion.AngleAxis(degrees, bone.parent.InverseTransformDirection(axis));
            m_Animator.SetBoneLocalRotation(id, pitch * bone.localRotation);
        }

        void AliWeights(AliMovement ali, float dt)
        {
            MoveMode mode = m_Driver != null ? m_Driver.EffectiveMode : m_Motor.Mode;
            bool ground = mode == MoveMode.Normal && m_Motor.IsGrounded && m_Motor.Stance != Stance.Prone;
            bool crouch = ground && m_Motor.Stance == Stance.Crouch;
            m_AliCrouch = Mathf.MoveTowards(m_AliCrouch, crouch ? 1f : 0f, dt * 4f);
            float up = !ground ? 0f : crouch ? ali.uprightCrouch : m_Weapons != null && m_Weapons.CurrentHold != HoldType.None ? ali.uprightArmed : ali.uprightUnarmed;
            m_AliUpright = Mathf.MoveTowards(m_AliUpright, up, dt * 4f);
        }

        /// <summary>
        /// Çömelme kaydında kalça sağa dönük, gövde o yöne eğiktir: gövde karşıya çevrilir ve yana yatıklığı giderilir.
        /// Ayak hedefleri önceden verildiği için adımlar yerinden oynamaz. Q/E eğilmesi bundan sonra uygulanır, etkilenmez.
        /// </summary>
        void AliUpright(AliMovement ali, Transform root)
        {
            float yaw = ali.crouchHipYaw * m_AliCrouch * (1f - ali.crouchRun) * m_FootWeight;
            if (yaw < 0.05f && m_AliUpright < 0.001f) return;
            Quaternion body = Quaternion.AngleAxis(-yaw, root.up) * m_Animator.bodyRotation;
            Vector3 u = Quaternion.Inverse(root.rotation) * (body * Vector3.up);
            if (u.y > 0.2f)
            {
                float roll = Mathf.Clamp(Mathf.Atan2(u.x, u.y) * Mathf.Rad2Deg, -30f, 30f);
                body = Quaternion.AngleAxis(roll * m_AliUpright, root.forward) * body;
            }
            m_Animator.bodyRotation = body;
        }

        /// <summary>Ali çömelirken ayak ucunu kalçanın yönüne yaklaştırır (kayıtta sağ ayak 60° dışa bakar). Derece döndürür.</summary>
        float AliToe(int foot, Quaternion animRot, Transform root, AliMovement ali, float dt)
        {
            float target = 0f;
            if (m_AliCrouch > 0.001f)
            {
                Quaternion inv = Quaternion.Inverse(root.rotation);
                Vector3 f = inv * (animRot * Vector3.forward), b = inv * (m_Animator.bodyRotation * Vector3.forward);
                float hip = Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg - ali.crouchHipYaw;
                float rel = Mathf.DeltaAngle(hip, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg);
                target = Mathf.Clamp(rel, -ali.crouchToeOut, ali.crouchToeOut) - rel;
            }
            m_AliToe[foot] = Mathf.LerpAngle(m_AliToe[foot], target, 1f - Mathf.Exp(-12f * dt));
            return m_AliToe[foot] * m_AliCrouch * (1f - ali.crouchRun);
        }

        void ClimbFoot(AvatarIKGoal goal, Vector3 up, float sole)
        {
            Vector3 foot = m_Animator.GetIKPosition(goal);
            Vector3 bottom = foot - up * sole;
            float weight = 0f;
            if (Physics.Raycast(bottom + up * 0.22f, -up, out var hit, 0.24f,
                SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore) && Vector3.Dot(up, hit.normal) > 0.65f)
            {
                float lift = Mathf.Clamp(Vector3.Dot(hit.point - bottom, up), 0f, 0.16f);
                m_Animator.SetIKPosition(goal, foot + up * lift);
                weight = Mathf.SmoothStep(0f, 1f, lift / 0.025f);
            }
            m_Animator.SetIKPositionWeight(goal, weight);
            m_Animator.SetIKRotationWeight(goal, 0f);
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
        float SolveFoot(AvatarIKGoal goal, Transform root, AliMovement ali, float dt, out bool hitGround)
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
            float free = 1f - Mathf.Clamp01((animHeight - 0.02f) / Mathf.Max(0.01f, footLiftFade));
            // Ali çömelirken gövde düzeltildiği için havadaki ayak da kaydındaki yolda tutulur
            float w = m_FootWeight * (ali != null ? Mathf.Max(free, m_AliCrouch) : free);
            if (!hitGround)
            {
                m_Animator.SetIKPositionWeight(goal, 0f);
                m_Animator.SetIKRotationWeight(goal, 0f);
                return 0f;
            }
            float groundH = Vector3.Dot(hit.point - root.position, up);
            // çömelerek koşarken kalça alçaktır: koşu kaydının yüksek ayak kaldırışı kısaltılır
            float lift = ali != null ? 1f - 0.45f * ali.crouchRun * m_AliCrouch : 1f;
            Vector3 target = hit.point + up * (footBottom + Mathf.Max(0f, animHeight) * lift);
            Quaternion slope = Quaternion.FromToRotation(up, hit.normal);
            if (ali != null)
            {
                float toe = AliToe(goal == AvatarIKGoal.LeftFoot ? 0 : 1, animRot, root, ali, dt);
                if (Mathf.Abs(toe) > 0.05f) slope *= Quaternion.AngleAxis(toe, up);
            }
            m_Animator.SetIKPositionWeight(goal, w);
            m_Animator.SetIKRotationWeight(goal, w * 0.85f);
            m_Animator.SetIKPosition(goal, target);
            m_Animator.SetIKRotation(goal, slope * animRot);
            return groundH;
        }
    }
}
