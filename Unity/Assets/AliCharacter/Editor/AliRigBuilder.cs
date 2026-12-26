using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace AliCharacter.EditorTools
{
    /// <summary>Animation Rigging bağlantıları, silah yuvaları, parmak ölçüleri ve ragdoll. Ali.fbx örneğinin üstüne kurulur.</summary>
    public static class AliRigBuilder
    {
        static readonly string[] Fingers = { "Thumb", "Index", "Middle", "Ring", "Pinky" }, Joints = { "Proximal", "Intermediate", "Distal" };

        public static AliRigController Build(GameObject model, List<string> log)
        {
            Transform m = model.transform, rh = Need(m, "Right_Hand", log), lh = Need(m, "Left_Hand", log), head = Need(m, "Head", log); if (rh == null || lh == null || head == null) return null;
            var c = model.AddComponent<AliRigController>(); c.rightHand = rh; c.leftHand = lh; c.head = head; c.spine = new[] { Need(m, "Spine", log), Need(m, "Chest", log), Need(m, "UpperChest", log) }; Quaternion inv = Quaternion.Inverse(m.rotation); c.restRight = inv * rh.rotation; c.restLeft = inv * lh.rotation; c.fingersRight = Hand(m, "Right_", log); c.fingersLeft = Hand(m, "Left_", log); c.restFingersRight = Rest(c.fingersRight, inv); c.restFingersLeft = Rest(c.fingersLeft, inv);
            c.socket = Slot(rh, "WeaponSocket", Vector3.zero, Quaternion.identity); c.leftGrip = AliEd.Child(c.socket, "LeftHandGrip");
            Transform back = Need(m, "UpperChest", log), hips = Need(m, "Hips", log); c.backA = Slot(back, "BackSlotA", m.position + Offset(back, m, new Vector3(0.09f, -0.05f, -0.2f)), m.rotation * Quaternion.Euler(0f, 0f, 24f) * Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, 0f, 90f), true); c.backB = Slot(back, "BackSlotB", m.position + Offset(back, m, new Vector3(-0.09f, -0.05f, -0.25f)), m.rotation * Quaternion.Euler(0f, 0f, -24f) * Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, 0f, 90f), true); c.hip = Slot(hips, "HipSlot", m.position + Offset(hips, m, new Vector3(0.2f, -0.06f, 0.02f)), m.rotation * Quaternion.Euler(90f, 0f, 0f), true);

            var hand = AliEd.Child(m, "HandRig"); c.handRig = hand.gameObject.AddComponent<Rig>(); c.rightTarget = AliEd.Child(hand, "RightHandTarget"); c.leftFreeTarget = AliEd.Child(hand, "LeftHandFreeTarget");
            c.rightArm = Arm(hand, "RightArmIK", m, "Right_", c.rightTarget, false, log); c.leftWorldArm = Arm(hand, "LeftArmFreeIK", m, "Left_", c.leftFreeTarget, false, log); c.leftArm = Arm(hand, "LeftArmWeaponIK", m, "Left_", c.leftGrip, true, log);
            var look = AliEd.Child(m, "HeadRig"); c.headRig = look.gameObject.AddComponent<Rig>(); c.headRig.weight = 0f; c.headTarget = AliEd.Child(look, "HeadLookTarget", new Vector3(0f, 1.6f, 6f)); var h = AliEd.Child(look, "HeadLook").gameObject.AddComponent<MultiAimConstraint>(); var d = h.data; d.constrainedObject = head; var src = new WeightedTransformArray(0); src.Add(new WeightedTransform(c.headTarget, 1f)); d.sourceObjects = src; d.aimAxis = Axis(head, m.forward); d.upAxis = Axis(head, m.up); d.worldUpType = MultiAimConstraintData.WorldUpType.None; d.constrainedXAxis = d.constrainedYAxis = d.constrainedZAxis = true; d.limits = new Vector2(-65f, 65f); d.maintainOffset = false; d.offset = Vector3.zero; h.data = d; h.weight = 1f; c.headAim = h;
            var rb = model.AddComponent<RigBuilder>(); rb.layers.Clear(); rb.layers.Add(new RigLayer(c.handRig)); rb.layers.Add(new RigLayer(c.headRig)); log.Add("Rig: 3 kol IK, baş IK, silah/sırt/bel yuvaları, 30 parmak kemiği."); return c;
        }

        static TwoBoneIKConstraint Arm(Transform rig, string name, Transform m, string side, Transform target, bool rotate, List<string> log)
        {
            var k = AliEd.Child(rig, name).gameObject.AddComponent<TwoBoneIKConstraint>(); k.Reset(); var d = k.data; d.root = Need(m, side + "UpperArm", log); d.mid = Need(m, side + "LowerArm", log); d.tip = Need(m, side + "Hand", log); d.target = target; d.targetPositionWeight = 1f; d.targetRotationWeight = rotate ? 1f : 0f; d.hintWeight = 0f; d.maintainTargetPositionOffset = d.maintainTargetRotationOffset = false; k.data = d; k.weight = 0f; return k;
        }
        static Transform Need(Transform m, string n, List<string> log) { var t = AliEd.Find(m, n); if (t == null) log.Add("KEMİK YOK: " + n); return t; }
        static Transform[] Hand(Transform m, string side, List<string> log) { var r = new Transform[15]; for (int f = 0; f < 5; f++) for (int j = 0; j < 3; j++) r[f * 3 + j] = Need(m, side + Fingers[f] + Joints[j], log); return r; }
        static Quaternion[] Rest(Transform[] b, Quaternion inv) { var r = new Quaternion[b.Length]; for (int i = 0; i < b.Length; i++) r[i] = b[i] != null ? inv * b[i].rotation : Quaternion.identity; return r; }
        static Vector3 Offset(Transform bone, Transform m, Vector3 o) => bone.position - m.position + m.rotation * o;
        static Transform Slot(Transform bone, string n, Vector3 p, Quaternion q, bool world = false) { var t = AliEd.Child(bone, n); t.localScale = AliEd.Inverse(bone.lossyScale); if (world) t.SetPositionAndRotation(p, q); return t; }
        /// <summary>Kemiğin, verilen dünya yönüne en yakın yerel ekseni.</summary>
        static MultiAimConstraintData.Axis Axis(Transform b, Vector3 dir) { Vector3 l = Quaternion.Inverse(b.rotation) * dir; float x = Mathf.Abs(l.x), y = Mathf.Abs(l.y), z = Mathf.Abs(l.z); return x >= y && x >= z ? (l.x > 0f ? MultiAimConstraintData.Axis.X : MultiAimConstraintData.Axis.X_NEG) : y >= z ? (l.y > 0f ? MultiAimConstraintData.Axis.Y : MultiAimConstraintData.Axis.Y_NEG) : l.z > 0f ? MultiAimConstraintData.Axis.Z : MultiAimConstraintData.Axis.Z_NEG; }

        // ---------------- ragdoll ----------------
        public static AliRagdoll Ragdoll(GameObject model, List<string> log)
        {
            Transform m = model.transform; var bodies = new List<Rigidbody>(); var cols = new List<Collider>(); int layer = LayerMask.NameToLayer(AliLayers.Hurt); var map = new Dictionary<string, Rigidbody>();
            void Part(string bone, string to, string parent, float r, float mass, float extend = 0f)
            {
                Transform b = Need(m, bone, log), e = to != null ? Need(m, to, log) : null; if (b == null) return; var rb = b.gameObject.AddComponent<Rigidbody>(); rb.mass = mass; rb.isKinematic = true; rb.linearDamping = 0.05f; rb.angularDamping = 0.4f; Vector3 end = e != null ? e.position : b.position + m.up * extend; float len = Vector3.Distance(b.position, end) + (e == null ? 0f : extend); Vector3 dir = (end - b.position).normalized;
                var g = AliEd.Child(b, "Hitbox"); g.localScale = AliEd.Inverse(b.lossyScale); g.SetPositionAndRotation(b.position + dir * len * 0.5f, Quaternion.FromToRotation(Vector3.up, dir)); if (layer >= 0) g.gameObject.layer = layer; var c = g.gameObject.AddComponent<CapsuleCollider>(); c.radius = r; c.height = Mathf.Max(len, r * 2f); c.enabled = false; bodies.Add(rb); cols.Add(c); map[bone] = rb;
                if (parent != null && map.TryGetValue(parent, out var p)) { var j = b.gameObject.AddComponent<CharacterJoint>(); j.connectedBody = p; j.enableProjection = true; j.enablePreprocessing = false; bool hinge = bone.Contains("Lower"); Vector3 local = Quaternion.Inverse(b.rotation) * m.right; j.axis = local; j.swingAxis = Quaternion.Inverse(b.rotation) * m.forward; j.lowTwistLimit = new SoftJointLimit { limit = hinge ? -5f : -35f }; j.highTwistLimit = new SoftJointLimit { limit = hinge ? 110f : 55f }; j.swing1Limit = new SoftJointLimit { limit = hinge ? 5f : 30f }; j.swing2Limit = new SoftJointLimit { limit = hinge ? 5f : 25f }; }
            }
            Part("Hips", "Spine", null, 0.14f, 14f, 0.06f); Part("Chest", "Neck", "Hips", 0.15f, 16f); Part("Head", null, "Chest", 0.1f, 5f, 0.24f);
            foreach (string s in new[] { "Left_", "Right_" }) { Part(s + "UpperArm", s + "LowerArm", "Chest", 0.055f, 2.6f); Part(s + "LowerArm", s + "Hand", s + "UpperArm", 0.045f, 1.8f, 0.08f); Part(s + "UpperLeg", s + "LowerLeg", "Hips", 0.08f, 7f); Part(s + "LowerLeg", s + "Foot", s + "UpperLeg", 0.06f, 4f, 0.04f); }
            var d = model.AddComponent<AliRagdoll>(); d.animator = model.GetComponent<Animator>(); d.bodies = bodies.ToArray(); d.colliders = cols.ToArray(); log.Add($"Ragdoll: {bodies.Count} parça."); return d;
        }
    }
}
