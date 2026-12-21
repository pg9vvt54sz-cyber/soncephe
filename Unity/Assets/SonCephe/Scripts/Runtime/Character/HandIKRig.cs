using SonCephe.Weapons;
using UnityEngine;
#if SC_ANIM_RIGGING
using UnityEngine.Animations.Rigging;
#endif

namespace SonCephe.Character
{
    /// <summary>
    /// Animation Rigging ile el IK: çalışma anında iki TwoBoneIKConstraint (sol/sağ kol) kurar,
    /// hedefleri WeaponHolder'ın el hedefleridir. Paket yoksa HumanoidIK'nin OnAnimatorIK yedeği çalışır.
    /// Animator ile aynı GameObject'te (Model) olmalıdır.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class HandIKRig : MonoBehaviour
    {
        public bool useAnimationRigging = true;

        public bool IsBuilt { get; private set; }

#if SC_ANIM_RIGGING
        Rig m_Rig;
        TwoBoneIKConstraint m_Left, m_Right;
        RigBuilder m_Builder;
#endif
        WeaponHolder m_Weapons;

        void Start()
        {
            m_Weapons = GetComponentInParent<WeaponHolder>();
#if SC_ANIM_RIGGING
            if (useAnimationRigging && m_Weapons != null) Build();
#endif
        }

#if SC_ANIM_RIGGING
        void Build()
        {
            var anim = GetComponent<Animator>();
            if (!anim.isHuman) return;
            Transform la = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm), ll = anim.GetBoneTransform(HumanBodyBones.LeftLowerArm), lh = anim.GetBoneTransform(HumanBodyBones.LeftHand);
            Transform ra = anim.GetBoneTransform(HumanBodyBones.RightUpperArm), rl = anim.GetBoneTransform(HumanBodyBones.RightLowerArm), rh = anim.GetBoneTransform(HumanBodyBones.RightHand);
            if (la == null || ll == null || lh == null || ra == null || rl == null || rh == null) return;

            var rigGo = new GameObject("SC_ElIK_Rig");
            rigGo.transform.SetParent(transform, false);
            m_Rig = rigGo.AddComponent<Rig>();
            m_Right = MakeConstraint(rigGo.transform, "SagKol_IK", ra, rl, rh, m_Weapons.RightHandRigTarget, m_Weapons.RightElbowHint);
            m_Left = MakeConstraint(rigGo.transform, "SolKol_IK", la, ll, lh, m_Weapons.LeftHandRigTarget, m_Weapons.LeftElbowHint);

            m_Builder = GetComponent<RigBuilder>();
            if (m_Builder == null) m_Builder = gameObject.AddComponent<RigBuilder>();
            m_Builder.layers.Add(new RigLayer(m_Rig, true));
            IsBuilt = m_Builder.Build();
            if (!IsBuilt) Debug.LogWarning("[SonCephe] Animation Rigging kurulamadı, OnAnimatorIK yedeği kullanılacak.", this);
        }

        static TwoBoneIKConstraint MakeConstraint(Transform parent, string name, Transform root, Transform mid, Transform tip, Transform target, Transform hint)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var c = go.AddComponent<TwoBoneIKConstraint>();
            c.data.root = root;
            c.data.mid = mid;
            c.data.tip = tip;
            c.data.target = target;
            c.data.hint = hint;
            c.data.targetPositionWeight = 1f;
            c.data.targetRotationWeight = 1f;
            c.data.hintWeight = 0.8f;
            c.data.maintainTargetPositionOffset = false;
            c.data.maintainTargetRotationOffset = false;
            c.weight = 0f;
            return c;
        }

        void Update()
        {
            if (!IsBuilt || m_Weapons == null) return;
            m_Rig.weight = 1f;
            m_Right.weight = m_Weapons.RightHandWeight;
            m_Left.weight = m_Weapons.LeftHandWeight;
        }
#endif
    }
}
