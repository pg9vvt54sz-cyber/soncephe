using System;
using UnityEngine;

namespace SonCephe.Character
{
    public enum SocketId { Helmet, BackPrimary, BackSecondary, PistolHolster, KnifeSheath, GrenadeBelt, Backpack, Vest, RightHandItem, LeftHandItem }

    /// <summary>
    /// Ekipman yuvaları: kask (kafa), sırttaki iki tüfek, uyluktaki tabanca kılıfı, bıçak, bomba, çanta ve eller.
    /// Yuvalar Awake'te T-pozda (bind pose) karakter uzayındaki ofsetlerden kemiklere bağlanır; böylece animasyonla birlikte hareket eder.
    /// Ofsetler 1.80 m boy için yazılır ve karakterin kalça yüksekliğine göre ölçeklenir.
    /// </summary>
    [DefaultExecutionOrder(-80)]
    public class EquipmentSockets : MonoBehaviour
    {
        [Serializable]
        public struct SocketDef
        {
            public SocketId id;
            public HumanBodyBones bone;
            [Tooltip("Karakter uzayında kemiğe göre konum (m), sağ +X, yukarı +Y, ileri +Z.")]
            public Vector3 offset;
            [Tooltip("Yuva ileri (+Z) yönü, karakter uzayında.")]
            public Vector3 forward;
            [Tooltip("Yuva yukarı (+Y) yönü, karakter uzayında.")]
            public Vector3 up;
        }

        public Animator animator;
        public SocketDef[] sockets = DefaultSockets();
        public float referenceHipHeight = 0.96f;

        Transform[] m_Sockets;
        public float Scale { get; private set; } = 1f;
        public bool IsBuilt => m_Sockets != null;

        public static SocketDef[] DefaultSockets() => new[]
        {
            new SocketDef { id = SocketId.Helmet, bone = HumanBodyBones.Head, offset = new Vector3(0f, 0.075f, -0.012f), forward = Vector3.forward, up = Vector3.up },
            new SocketDef { id = SocketId.BackPrimary, bone = HumanBodyBones.UpperChest, offset = new Vector3(0.13f, -0.20f, -0.17f), forward = new Vector3(-0.45f, 0.89f, 0f), up = Vector3.back },
            new SocketDef { id = SocketId.BackSecondary, bone = HumanBodyBones.UpperChest, offset = new Vector3(-0.13f, -0.20f, -0.20f), forward = new Vector3(0.45f, 0.89f, 0f), up = Vector3.back },
            new SocketDef { id = SocketId.PistolHolster, bone = HumanBodyBones.RightUpperLeg, offset = new Vector3(0.09f, -0.10f, 0.0f), forward = Vector3.down, up = Vector3.forward },
            new SocketDef { id = SocketId.KnifeSheath, bone = HumanBodyBones.LeftUpperLeg, offset = new Vector3(-0.09f, -0.06f, -0.02f), forward = Vector3.down, up = Vector3.back },
            new SocketDef { id = SocketId.GrenadeBelt, bone = HumanBodyBones.Hips, offset = new Vector3(-0.15f, 0.02f, 0.08f), forward = Vector3.up, up = Vector3.forward },
            new SocketDef { id = SocketId.Backpack, bone = HumanBodyBones.UpperChest, offset = new Vector3(0f, -0.08f, -0.16f), forward = Vector3.back, up = Vector3.up },
            new SocketDef { id = SocketId.Vest, bone = HumanBodyBones.Chest, offset = Vector3.zero, forward = Vector3.forward, up = Vector3.up },
            new SocketDef { id = SocketId.RightHandItem, bone = HumanBodyBones.RightHand, offset = new Vector3(0.075f, -0.025f, 0.01f), forward = Vector3.forward, up = Vector3.right },
            new SocketDef { id = SocketId.LeftHandItem, bone = HumanBodyBones.LeftHand, offset = new Vector3(-0.075f, -0.025f, 0.01f), forward = Vector3.forward, up = Vector3.left },
        };

        void Awake() => Build();

        public void Build()
        {
            if (m_Sockets != null) return;
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null || !animator.isHuman) return;
            Transform root = transform;
            var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            float hipH = hips != null ? root.InverseTransformPoint(hips.position).y : referenceHipHeight;
            Scale = Mathf.Clamp(hipH / referenceHipHeight, 0.5f, 2f);

            m_Sockets = new Transform[Enum.GetValues(typeof(SocketId)).Length];
            foreach (var d in sockets)
            {
                Transform bone = animator.GetBoneTransform(d.bone);
                if (bone == null && d.bone == HumanBodyBones.UpperChest) bone = animator.GetBoneTransform(HumanBodyBones.Chest);
                if (bone == null) continue;
                var s = new GameObject("Yuva_" + d.id).transform;
                s.SetParent(bone, false);
                s.position = bone.position + root.TransformDirection(d.offset * Scale);
                Vector3 f = d.forward.sqrMagnitude > 0 ? d.forward : Vector3.forward;
                Vector3 u = d.up.sqrMagnitude > 0 ? d.up : Vector3.up;
                s.rotation = root.rotation * Quaternion.LookRotation(f.normalized, u.normalized);
                m_Sockets[(int)d.id] = s;
            }
        }

        public Transform Get(SocketId id)
        {
            if (m_Sockets == null) Build();
            return m_Sockets?[(int)id];
        }
    }
}
