using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Parmak pozları: el IK'si (Animation Rigging / OnAnimatorIK) bittikten sonra parmak kemiklerini silah için
    /// hesaplanmış kavrama pozuna getirir. Pozlar ele göredir, böylece el hedefe tam ulaşamasa bile parmaklar elden kopmaz.
    /// Ayrıca ellerin ve parmakların dinlenme (bind) dönüşlerini saklar: WeaponGripSet değerleri bu dönüşlere göre "fark"tır.
    /// Animator ile aynı GameObject'te (Model) olmalıdır.
    /// </summary>
    [DefaultExecutionOrder(300)]
    [RequireComponent(typeof(Animator))]
    public class HandGripPoser : MonoBehaviour
    {
        [Tooltip("Kameradan bu kadar uzaktaki karakterlerde parmak pozu hesaplanmaz (mobil performans).")]
        public float maxFingerDistance = 28f;
        /// <summary>Uzaklık ayrıntısı (LODOptimizationManager yazar): false iken parmak pozu hesaplanmaz.</summary>
        [System.NonSerialized] public bool lodFingers = true;

        public static readonly HumanBodyBones[] RightFingers =
        {
            HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal,
            HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal,
            HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal,
            HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal,
            HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal,
        };
        public static readonly HumanBodyBones[] LeftFingers =
        {
            HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal,
            HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal,
            HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.LeftMiddleDistal,
            HumanBodyBones.LeftRingProximal, HumanBodyBones.LeftRingIntermediate, HumanBodyBones.LeftRingDistal,
            HumanBodyBones.LeftLittleProximal, HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.LeftLittleDistal,
        };

        class Hand
        {
            public Transform hand;
            public Quaternion restHand = Quaternion.identity;
            public readonly Transform[] bones = new Transform[WeaponGripSet.FingerCount];
            public readonly Quaternion[] rest = new Quaternion[WeaponGripSet.FingerCount];
            public readonly Quaternion[] rel = new Quaternion[WeaponGripSet.FingerCount];
            public readonly Quaternion[] relOff = new Quaternion[3];
            public HandGrip cached;
            public bool hasOff;
        }

        readonly Hand m_R = new Hand(), m_L = new Hand();
        Animator m_Animator;
        WeaponHolder m_Weapons;
        Transform m_Root;
        Camera m_Cam;

        public bool IsReady { get; private set; }
        /// <summary>Parmak kemiği sayısı (iki el toplam); 0 ise modelde parmak kemiği yok.</summary>
        public int FingerBoneCount { get; private set; }

        void Awake() => Capture();

        /// <summary>Dinlenme pozunu yakalar. Karakter o anda bind pozunda (prefabdaki poz) olmalıdır.</summary>
        public void Capture()
        {
            m_Animator = GetComponent<Animator>();
            m_Weapons = GetComponentInParent<WeaponHolder>();
            m_Root = m_Weapons != null ? m_Weapons.transform : transform;
            IsReady = false; FingerBoneCount = 0;
            if (m_Animator == null || !m_Animator.isHuman) return;
            Quaternion inv = Quaternion.Inverse(m_Root.rotation);
            Fill(m_R, HumanBodyBones.RightHand, RightFingers, inv);
            Fill(m_L, HumanBodyBones.LeftHand, LeftFingers, inv);
            IsReady = m_R.hand != null && m_L.hand != null;
        }

        void Fill(Hand h, HumanBodyBones handBone, HumanBodyBones[] fingers, Quaternion inv)
        {
            h.hand = m_Animator.GetBoneTransform(handBone);
            h.cached = null;
            if (h.hand == null) return;
            h.restHand = inv * h.hand.rotation;
            for (int i = 0; i < fingers.Length; i++)
            {
                h.bones[i] = m_Animator.GetBoneTransform(fingers[i]);
                h.rest[i] = h.bones[i] != null ? inv * h.bones[i].rotation : Quaternion.identity;
                if (h.bones[i] != null) FingerBoneCount++;
            }
        }

        /// <summary>Elin dinlenme dönüşü (karakter kökü uzayında).</summary>
        public Quaternion RestHand(bool right) => right ? m_R.restHand : m_L.restHand;

        void LateUpdate()
        {
            if (!lodFingers || !IsReady || m_Weapons == null || FingerBoneCount == 0) return;
            if (maxFingerDistance > 0f)
            {
                if (m_Cam == null) m_Cam = Camera.main;
                if (m_Cam != null && (m_Cam.transform.position - m_Root.position).sqrMagnitude > maxFingerDistance * maxFingerDistance) return;
            }
            Apply(m_R, m_Weapons.RightFingerGrip, null, 0f, m_Weapons.RightFingerWeight, m_Weapons.TriggerFinger);
            // sol el: şarjör değiştirirken ön tutamak pozu ile şarjör tutuşu bilek hedefiyle aynı oranda karışır (tek karede sıçramaz)
            Apply(m_L, m_Weapons.LeftFingerGrip, m_Weapons.LeftFingerGripB, m_Weapons.LeftFingerBlend, m_Weapons.LeftFingerWeight, 1f);
        }

        void Apply(Hand h, HandGrip g, HandGrip gB, float blend, float weight, float trigger)
        {
            if (g == null || !g.valid || !g.HasFingers || weight <= 0.001f) return;
            if (!ReferenceEquals(g, h.cached)) Cache(h, g);
            Quaternion handRot = h.hand.rotation;
            bool mix = gB != null && gB.HasFingers && blend > 0.001f;
            Quaternion restInv = mix ? Quaternion.Inverse(h.restHand) : Quaternion.identity, chain = Quaternion.identity;
            for (int i = 0; i < WeaponGripSet.FingerCount; i++)
            {
                // iki poz eklem farklarında karıştırılır, sonra zincirlenir (ele göre birikmiş dönüşler karıştırılırsa uç boğumlar savrulur)
                if (mix)
                {
                    if (i % 3 == 0) chain = Quaternion.identity;
                    chain = chain * Quaternion.Slerp(g.fingers[i], gB.fingers[i], blend);
                }
                Transform b = h.bones[i];
                if (b == null) continue;
                Quaternion target = handRot * (mix ? restInv * chain * h.rest[i] : h.rel[i]);
                // işaret parmağı (3..5): ateş etmiyor/nişan almıyorken tetiğin dışında, düz
                if (h.hasOff && i >= 3 && i <= 5 && trigger < 0.999f) target = Quaternion.Slerp(handRot * h.relOff[i - 3], target, trigger);
                b.rotation = weight >= 0.999f ? target : Quaternion.Slerp(b.rotation, target, weight);
            }
        }

        /// <summary>
        /// Kavrama pozunu ele göre dönüşlere çevirir. Verideki parmak dönüşleri üst kemiğe göre zincirlenen farklardır:
        /// kök = el × x0, orta = kök × x1, uç = orta × x2 (hepsi dinlenme eksenlerinde). Ele göre dönüş:
        /// rel = dinlenmeEl⁻¹ × (x0·x1·…) × dinlenmeParmak. Elin kendi farkı sadeleşir, yani el hedefe tam varamasa da parmak pozu bozulmaz.
        /// </summary>
        static void Cache(Hand h, HandGrip g)
        {
            h.cached = g;
            Quaternion restInv = Quaternion.Inverse(h.restHand);
            for (int f = 0; f < 5; f++)
            {
                Quaternion chain = Quaternion.identity;
                for (int j = 0; j < 3; j++)
                {
                    int i = f * 3 + j;
                    chain = chain * g.fingers[i];
                    h.rel[i] = restInv * chain * h.rest[i];
                }
            }
            h.hasOff = g.indexOffTrigger != null && g.indexOffTrigger.Length >= 3;
            if (h.hasOff)
            {
                Quaternion chain = Quaternion.identity;
                for (int j = 0; j < 3; j++)
                {
                    chain = chain * g.indexOffTrigger[j];
                    h.relOff[j] = restInv * chain * h.rest[3 + j];
                }
            }
        }

        /// <summary>Test/araçlar: kavrama pozunda parmak kemiğinin ele göre dönüşü.</summary>
        public Quaternion RelativeFinger(bool right, HandGrip g, int index)
        {
            Hand h = right ? m_R : m_L;
            if (g == null || !g.HasFingers) return Quaternion.identity;
            if (!ReferenceEquals(g, h.cached)) Cache(h, g);
            return h.rel[index];
        }
    }
}
