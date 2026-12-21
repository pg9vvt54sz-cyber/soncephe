using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Combat
{
    /// <summary>İsabet kutusu: kemiğe bağlı collider + bölge. Mermi ışınları bu kutulara çarpar.</summary>
    public class Hitbox : MonoBehaviour
    {
        public HitZone zone = HitZone.Body;
        public CharacterHealth owner;
        public Collider Collider { get; private set; }

        void Awake()
        {
            Collider = GetComponent<Collider>();
            if (owner == null) owner = GetComponentInParent<CharacterHealth>();
        }
    }

    /// <summary>
    /// Humanoid kemiklerine isabet kutularını çalışma zamanında kurar (Awake).
    /// Kutular "Hitbox" katmanında ve tetikleyici (trigger) olarak kurulur: böylece CharacterController'ı,
    /// köpeği ve diğer karakterleri fiziksel olarak itmezler; mermi ışınları QueryTriggerInteraction.Collide ile vurur.
    /// Patlama hasarı karakterin CharacterController kapsülü üzerinden gelir (Explosion.Apply).
    /// </summary>
    [DisallowMultipleComponent]
    public class HitboxRig : MonoBehaviour
    {
        public Animator animator;
        [Tooltip("Boy ölçeği: kapsül yarıçapları karakter boyuna göre ölçeklenir (1.8 m = 1).")]
        public float radiusScale = 1f;
        public bool buildOnAwake = true;

        public Hitbox[] Boxes { get; private set; } = new Hitbox[0];

        void Awake()
        {
            if (buildOnAwake) Build();
        }

        public void Build()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null || !animator.isHuman) return;
            if (Boxes.Length > 0) return;
            var health = GetComponent<CharacterHealth>();
            int layer = SCLayers.Get(SCLayers.Hitbox);
            var list = new System.Collections.Generic.List<Hitbox>(16);

            void Cap(HumanBodyBones a, HumanBodyBones b, float r, HitZone z)
            {
                var ta = animator.GetBoneTransform(a);
                var tb = b == HumanBodyBones.LastBone ? null : animator.GetBoneTransform(b);
                if (ta == null) return;
                // uç kemik (kafa): dünya yukarısı yönünde ~12 cm
                Vector3 local = tb != null ? ta.InverseTransformPoint(tb.position) : ta.InverseTransformVector(Vector3.up * 0.12f);
                var go = new GameObject("HB_" + a);
                go.layer = layer;
                go.transform.SetParent(ta, false);
                var cap = go.AddComponent<CapsuleCollider>();
                cap.isTrigger = true;
                Vector3 abs = new Vector3(Mathf.Abs(local.x), Mathf.Abs(local.y), Mathf.Abs(local.z));
                cap.direction = abs.x > abs.y && abs.x > abs.z ? 0 : abs.y > abs.z ? 1 : 2;
                // kemik ölçeği varsa yarıçapı yerel uzaya çevir
                float s = Mathf.Max(0.0001f, ta.lossyScale.x);
                float rad = r * radiusScale / s;
                cap.radius = rad;
                cap.height = local.magnitude + rad * 2f;
                cap.center = local * 0.5f;
                var hb = go.AddComponent<Hitbox>();
                hb.zone = z;
                hb.owner = health;
                list.Add(hb);
            }

            Cap(HumanBodyBones.Head, HumanBodyBones.LastBone, 0.115f, HitZone.Head);
            Cap(HumanBodyBones.Neck, HumanBodyBones.Head, 0.06f, HitZone.Body);
            Cap(HumanBodyBones.Hips, HumanBodyBones.Spine, 0.16f, HitZone.Body);
            Cap(HumanBodyBones.Spine, HumanBodyBones.Chest, 0.15f, HitZone.Body);
            Cap(HumanBodyBones.Chest, HumanBodyBones.Neck, 0.17f, HitZone.Body);
            Cap(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, 0.055f, HitZone.Arm);
            Cap(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, 0.045f, HitZone.Arm);
            Cap(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, 0.055f, HitZone.Arm);
            Cap(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, 0.045f, HitZone.Arm);
            Cap(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, 0.085f, HitZone.Leg);
            Cap(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, 0.065f, HitZone.Leg);
            Cap(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, 0.085f, HitZone.Leg);
            Cap(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, 0.065f, HitZone.Leg);
            Boxes = list.ToArray();
        }
    }
}
