using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace AliCharacter
{
    /// <summary>
    /// Animation Rigging ağırlıkları, silah yuvası, nişan düzeltmesi ve parmaklar. Animator nesnesinde durur.
    /// Sıra: klip → Animation Rigging (el, baş) → LateUpdate'te omurga nişanı → parmaklar. Omurga dönerken iki el ve silah birlikte döner.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class AliRigController : MonoBehaviour
    {
        [Header("Kemikler")] public Transform rightHand, leftHand, head; public Transform[] spine = new Transform[0];
        [Header("Rig")] public Rig handRig, headRig; public TwoBoneIKConstraint leftArm, rightArm; public MultiAimConstraint headAim; public Transform rightTarget, leftFreeTarget, headTarget;
        [Tooltip("Sağ el kemiğinin altındaki silah yuvası (dünya ölçeği 1)")] public Transform socket; [Tooltip("Yuvanın altındaki sol el hedefi: silahla birlikte gider")] public Transform leftGrip; public TwoBoneIKConstraint leftWorldArm;
        [Header("Sırt ve bel yuvaları")] public Transform backA, backB, hip;
        [Header("Dinlenme dönüşleri (köke göre; kurulum doldurur)")] public Quaternion restRight = Quaternion.identity, restLeft = Quaternion.identity; public Transform[] fingersRight = new Transform[0], fingersLeft = new Transform[0]; public Quaternion[] restFingersRight = new Quaternion[0], restFingersLeft = new Quaternion[0];
        public float maxCorrection = 38f;

        AliContext C; AliWeapon m_Weapon; Quaternion[] m_RelR, m_RelL, m_RelOff; float m_Left, m_Free, m_Right, m_Head, m_Solve;

        public void Init(AliContext c) => C = c;

        /// <summary>Silahı ölçülmüş tutuşa göre sağ ele oturtur; sol el hedefi silah üstündeki yerine geçer.</summary>
        public void Hold(AliWeapon w)
        {
            m_Weapon = w; if (w == null) { m_RelR = m_RelL = null; return; }
            var d = w.definition; Quaternion q = Quaternion.Inverse(restRight) * Quaternion.Inverse(d.right.rotation); Vector3 p = -(q * d.right.wrist); w.transform.SetParent(socket, false); w.transform.localPosition = p; w.transform.localRotation = q; w.transform.localScale = Vector3.one;
            if (d.left.valid) { leftGrip.localPosition = p + q * d.left.wrist; leftGrip.localRotation = q * d.left.rotation * restLeft; }
            m_RelR = Fingers(d.right.fingers, restRight, restFingersRight, 0); m_RelL = Fingers(d.left.fingers, restLeft, restFingersLeft, 0); m_RelOff = d.right.indexOff != null && d.right.indexOff.Length == 3 ? Fingers(d.right.indexOff, restRight, restFingersRight, 3) : null;
        }
        public static void Stow(AliWeapon w, Transform slot) { if (w == null || slot == null) return; w.transform.SetParent(slot, false); w.transform.localPosition = w.definition.stowOffset; w.transform.localRotation = Quaternion.Euler(w.definition.stowEuler); w.transform.localScale = Vector3.one; }

        static Quaternion[] Fingers(Quaternion[] x, Quaternion hand, Quaternion[] rest, int first)
        {
            if (x == null || x.Length == 0 || rest == null || rest.Length < first + x.Length) return null; var r = new Quaternion[x.Length]; Quaternion inv = Quaternion.Inverse(hand), chain = Quaternion.identity;
            for (int i = 0; i < x.Length; i++) { if (i % 3 == 0) chain = Quaternion.identity; chain *= x[i]; r[i] = inv * chain * rest[first + i]; }
            return r;
        }

        /// <summary>Animator'dan önce: hedef yerleri ve ağırlıklar.</summary>
        public void Tick(float dt)
        {
            ref AliSnapshot s = ref C.S; float left = m_Weapon != null && m_Weapon.definition.left.valid ? AliAnimResolver.LeftHandWeight(s) * m_Weapon.definition.leftHandWeight : 0f, right = 0f, free = 0f;
            if (C.Anim.PlayingOnce && C.Anim.Current >= AliAnim.Stand_To_Prone && C.Anim.Current <= AliAnim.Prone_To_Crouch) left = 0f;
            if (s.Mode == MoveMode.Parkour && C.Parkour.HandWeight > 0f) { right = free = C.Parkour.HandWeight; Place(rightTarget, C.Parkour.RightHand, null); Place(leftFreeTarget, C.Parkour.LeftHand, null); left = 0f; }
            else if (s.Mode == MoveMode.Ladder && C.Ladder.HandWeight > 0f) { right = free = C.Ladder.HandWeight; Place(rightTarget, C.Ladder.RightHand, null); Place(leftFreeTarget, C.Ladder.LeftHand, null); left = 0f; }
            else if (s.Mode == MoveMode.Vehicle && s.Driver && C.Vehicle.Seat != null && C.Vehicle.Seat.rightHand != null && !C.Anim.PlayingOnce) { right = free = 1f; Place(rightTarget, C.Vehicle.Seat.rightHand.position, null); Place(leftFreeTarget, C.Vehicle.Seat.leftHand.position, null); left = 0f; }
            else if (s.Action == UpperAction.Pickup && C.Interactor.HandTarget.HasValue) { float t = C.Weapons.ActionProgress; right = AliMath.Smooth(t / 0.4f) * (1f - AliMath.Smooth((t - 0.5f) / 0.35f)); Place(rightTarget, C.Interactor.HandTarget.Value, null); }
            float k = AliMath.Damp(18f, dt); m_Left = Mathf.Lerp(m_Left, left, k); m_Right = Mathf.Lerp(m_Right, right, k); m_Free = Mathf.Lerp(m_Free, free, k);
            if (leftArm != null) leftArm.weight = m_Left; if (rightArm != null) rightArm.weight = m_Right; if (leftWorldArm != null) leftWorldArm.weight = m_Free;
            bool look = s.Able && !s.Reviving && (s.Mode == MoveMode.Ground || s.Mode == MoveMode.Vehicle) && s.Stance != Stance.Prone && Mathf.Abs(Mathf.DeltaAngle(C.Root.eulerAngles.y, C.Camera != null ? C.Camera.LookYaw : C.Yaw)) < 80f; m_Head = Mathf.MoveTowards(m_Head, look ? 0.65f * (1f - C.Anim.AimBlend) : 0f, dt * 3f);
            if (headTarget != null) headTarget.position = head.position + (C.Camera != null ? C.Camera.LookDirection : C.AimDirection) * 6f; if (headRig != null) headRig.weight = m_Head;
        }
        static void Place(Transform t, Vector3 p, Quaternion? q) { if (t == null) return; t.position = p; if (q.HasValue) t.rotation = q.Value; }

        void LateUpdate()
        {
            if (C == null || m_Weapon == null || !C.S.Able) return;
            m_Solve = C.Anim.AimBlend * (C.S.Action == UpperAction.None ? 1f : 0f);
            if (m_Solve > 0.001f) AimSpine(m_Solve);
            Apply(rightHand, fingersRight, m_RelR, 1f); Apply(leftHand, fingersLeft, m_RelL, m_Left);
            if (m_RelOff != null && !C.S.Firing) for (int i = 0; i < 3; i++) if (fingersRight[3 + i] != null) fingersRight[3 + i].rotation = rightHand.rotation * m_RelOff[i];
            m_Weapon.UpdateMagazine(leftHand, restLeft, C.Weapons.MagazineInHand);
        }

        /// <summary>Namlu tam nişan noktasına bakana dek kalan açı omurgaya paylaştırılır.</summary>
        void AimSpine(float w)
        {
            Vector3 want = (C.Weapons.AimPoint - m_Weapon.Sight.position); want = want.sqrMagnitude > 9f ? want.normalized : C.AimDirection;
            for (int i = 0; i < spine.Length; i++)
            {
                if (spine[i] == null) continue; Quaternion full = Quaternion.FromToRotation(m_Weapon.transform.forward, want); full.ToAngleAxis(out float a, out Vector3 ax); if (a > 180f) a -= 360f; if (Mathf.Abs(a) < 0.01f || float.IsNaN(ax.x) || float.IsInfinity(ax.x)) return;
                a = Mathf.Clamp(a, -maxCorrection, maxCorrection) / (spine.Length - i); spine[i].rotation = Quaternion.AngleAxis(a * w, ax) * spine[i].rotation;
            }
        }
        static void Apply(Transform hand, Transform[] f, Quaternion[] rel, float w) { if (rel == null || w < 0.02f || hand == null) return; Quaternion h = hand.rotation; for (int i = 0; i < rel.Length && i < f.Length; i++) if (f[i] != null) f[i].rotation = w > 0.98f ? h * rel[i] : Quaternion.Slerp(f[i].rotation, h * rel[i], w); }
    }
}
