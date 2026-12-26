using System;
using SonCephe.Character;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Weapons
{
    public enum WeaponSlot { Primary = 0, Secondary = 1, Pistol = 2, Knife = 3, Grenade = 4 }

    /// <summary>
    /// Silah yuvaları ve eldeki silahın pozu.
    /// - Tüfek/tabanca: omuz pivotuna (TPP) veya kameraya (FPP) göre yerleştirilir, namlu nişan noktasına çevrilir,
    ///   iki el IK ile kabza ve ön tutamağa oturur (Animation Rigging veya OnAnimatorIK).
    /// - Bıçak/bomba: sağ el yuvasına bağlanır, animasyon sürer.
    /// - Kullanılmayan silahlar sırtta / kılıfta görünür.
    /// Prosedürel: yürüme sallantısı, bakış gecikmesi (sway), geri tepme, şarjör değiştirme ve duvara yaklaşınca silahı indirme.
    /// </summary>
    [DefaultExecutionOrder(0)]
    public partial class WeaponHolder : MonoBehaviour
    {
        public CharacterMotor motor;
        public CharacterAnimatorDriver animDriver;
        public EquipmentSockets sockets;
        public Animator animator;

        [Header("Başlangıç ekipmanı (prefab)")]
        public WeaponModel startPrimary;
        public WeaponModel startSecondary;
        public WeaponModel startPistol;
        public WeaponModel startKnife;
        public WeaponModel startGrenade;
        public WeaponSlot startEquipped = WeaponSlot.Primary;
        public bool startArmed = true;

        [Header("Genel")]
        public float aimBlendSpeed = 7f;
        public float switchDuration = 1.0f;
        [Range(0f, 1f)] public float switchSwapPoint = 0.45f;
        public float wallCheckRadius = 0.06f;

        [Header("Tutuş sistemi (Weapon Grip Profile + hesaplanmış el bağlantıları)")]
        [Tooltip("Karakter kimliği: silahın el bağlantıları bu ada göre seçilir (Erkek, Askim, Tererist). Boşsa CharacterIdentity'den alınır.")]
        public string characterId = "";
        [Tooltip("Karakterin vücut ölçüleri: omuz cebi, göz hizası, kol boyu.")]
        public CharacterGripMetrics metrics;

        /// <summary>Nişan noktası (dünya). PlayerController/bot her kare yazar.</summary>
        [NonSerialized] public Vector3 aimPoint;
        /// <summary>FPP modunda kamera; null ise TPP.</summary>
        [NonSerialized] public Transform fppCamera;
        [NonSerialized] public bool wantsAim;

        public event Action<WeaponSlot, WeaponModel> Equipped;

        readonly WeaponModel[] m_Slots = new WeaponModel[5];
        WeaponModel m_Current;
        int m_CurrentSlot = -1;
        int m_PendingSlot = -2;           // -2 yok, -1 silahsız
        float m_SwitchTimer = -1f;
        bool m_Swapped;

        // IK hedefleri (karakter kökünün çocukları, animator hiyerarşisinin dışında)
        Transform m_IKRoot, m_RHand, m_LHand, m_RHandRig, m_LHandRig, m_RHint, m_LHint;
        Quaternion m_RestLocalR = Quaternion.identity, m_RestLocalL = Quaternion.identity;
        Transform m_ShoulderR, m_ShoulderL;
        Vector3 m_ShoulderRLocal, m_ShoulderLLocal;  // kök uzayında, düzleştirilmiş
        float m_ArmReach = 0.55f;
        bool m_HaveShoulders;

        // prosedürel durum
        float m_AimW, m_SprintW, m_ProneW, m_ReloadW, m_LowerW, m_SwitchW;
        Vector3 m_RecoilPos; Vector3 m_RecoilRot;
        Vector2 m_Sway; Quaternion m_LastPivotRot = Quaternion.identity;
        float m_BobPhase;
        float m_RightW, m_LeftW;

        // tutuş sistemi
        Transform m_Chest, m_Head, m_Neck, m_Hips, m_HandBoneR;
        Quaternion m_RestChest = Quaternion.identity, m_RestHead = Quaternion.identity;
        CharacterGrip m_Grip;
        Transform m_TR, m_TL, m_TM, m_Mag;
        Vector3 m_GripLocal, m_StockLocal, m_SightLocal, m_MagRestPos;
        Quaternion m_MagRestRot = Quaternion.identity;
        float m_Trigger, m_FireTimer, m_FingerR, m_FingerL;
        float m_EventR = 1f, m_EventL = 1f, m_EventRTarget = 1f, m_EventLTarget = 1f, m_EventIdle, m_EventHold = 0.25f;
        int m_EventLayer = -1, m_EventState;   // el bırakma olayını gönderen Animator katmanı ve durumu
        bool m_MagEvents, m_MagEventOut, m_LeftOnMagazine, m_WasReloading;

        public WeaponModel CurrentWeapon => m_Current;
        public int CurrentSlotIndex => m_CurrentSlot;
        public HoldType CurrentHold => m_Current != null ? m_Current.Hold : HoldType.None;
        public bool IsSwitching => m_SwitchTimer >= 0f;
        public float AimWeight => m_AimW;
        public WeaponModel GetSlot(WeaponSlot s) => m_Slots[(int)s];

        public Transform RightHandTarget => m_RHand;
        public Transform LeftHandTarget => m_LHand;
        public Transform RightHandRigTarget => m_RHandRig;
        public Transform LeftHandRigTarget => m_LHandRig;
        public Transform RightElbowHint => m_RHint;
        public Transform LeftElbowHint => m_LHint;
        public Quaternion RightGoalRotation { get; private set; } = Quaternion.identity;
        public Quaternion LeftGoalRotation { get; private set; } = Quaternion.identity;
        public float RightHandWeight => m_RightW;
        public float LeftHandWeight => m_LeftW;

        /// <summary>Eldeki silahın bu karakter için el bağlantıları (yoksa null).</summary>
        public CharacterGrip CharacterGrip => m_Grip;
        /// <summary>Eldeki silah yeni tutuş sistemini kullanıyor mu (profil + hesaplanmış bağlantılar).</summary>
        public bool UsesGripSystem => m_Current != null && m_Current.gripProfile != null && m_Grip != null && m_Grip.right.valid;
        public HandGrip RightFingerGrip => m_Grip != null ? m_Grip.right : null;
        /// <summary>Sol elin ön tutamaktaki parmak pozu. Şarjör değiştirirken LeftFingerGripB ile LeftFingerBlend oranında karışır.</summary>
        public HandGrip LeftFingerGrip => m_Grip != null ? m_Grip.left : null;
        /// <summary>Sol elin şarjör tutuşu (parmak verisi yoksa null).</summary>
        public HandGrip LeftFingerGripB => m_Grip != null && m_Grip.magazine.valid && m_Grip.magazine.HasFingers ? m_Grip.magazine : null;
        /// <summary>0 sol el ön tutamak pozunda, 1 şarjör tutuşunda (bilek hedefiyle aynı oranda ilerler).</summary>
        public float LeftFingerBlend => m_LeftMagBlend;
        public float RightFingerWeight => m_FingerR;
        public float LeftFingerWeight => m_FingerL;
        /// <summary>İşaret parmağı: 0 tetiğin dışında, 1 tetikte (nişan alırken / ateş ederken).</summary>
        public float TriggerFinger => m_Trigger;
        public float EventRightWeight => m_EventR;
        public float EventLeftWeight => m_EventL;
        /// <summary>Şarjör şu an silahtan ayrı ve sol elde mi.</summary>
        public bool MagazineDetached { get; private set; }

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
            if (sockets == null) sockets = GetComponent<EquipmentSockets>();
            if (animator == null) animator = GetComponentInChildren<Animator>();

            m_IKRoot = new GameObject("SC_IKHedefleri").transform;
            m_IKRoot.SetParent(transform, false);
            m_RHand = Child("SagEl"); m_LHand = Child("SolEl");
            m_RHandRig = Child("SagEl_Rig"); m_LHandRig = Child("SolEl_Rig");
            m_RHint = Child("SagDirsek"); m_LHint = Child("SolDirsek");

            if (animator != null && animator.isHuman)
            {
                // T-poz (bind pose) dönüşleri: Animation Rigging hedef dönüşü için
                var rh = animator.GetBoneTransform(HumanBodyBones.RightHand);
                var lh = animator.GetBoneTransform(HumanBodyBones.LeftHand);
                if (rh != null) m_RestLocalR = Quaternion.Inverse(transform.rotation) * rh.rotation;
                if (lh != null) m_RestLocalL = Quaternion.Inverse(transform.rotation) * lh.rotation;
                m_ShoulderR = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                m_ShoulderL = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                var le = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
                if (m_ShoulderL != null && le != null && lh != null)
                    m_ArmReach = (Vector3.Distance(m_ShoulderL.position, le.position) + Vector3.Distance(le.position, lh.position)) * 0.985f;
                if (m_ShoulderR != null && m_ShoulderL != null)
                {
                    m_ShoulderRLocal = transform.InverseTransformPoint(m_ShoulderR.position);
                    m_ShoulderLLocal = transform.InverseTransformPoint(m_ShoulderL.position);
                    m_HaveShoulders = true;
                }
                m_Chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
                if (m_Chest == null) m_Chest = animator.GetBoneTransform(HumanBodyBones.Chest);
                m_Head = animator.GetBoneTransform(HumanBodyBones.Head);
                m_Neck = animator.GetBoneTransform(HumanBodyBones.Neck);
                m_Hips = animator.GetBoneTransform(HumanBodyBones.Hips);
                m_HandBoneR = rh; m_HandBoneL = lh;
                Quaternion invRoot = Quaternion.Inverse(transform.rotation);
                if (m_Chest != null) m_RestChest = invRoot * m_Chest.rotation;
                if (m_Head != null) m_RestHead = invRoot * m_Head.rotation;
            }
            if (string.IsNullOrEmpty(characterId))
            {
                var id = GetComponent<CharacterIdentity>();
                characterId = id != null ? id.kind.ToString() : "Erkek";
            }
            aimPoint = transform.position + transform.forward * 50f + Vector3.up * 1.5f;
        }

        Transform Child(string n)
        {
            var t = new GameObject(n).transform;
            t.SetParent(m_IKRoot, false);
            return t;
        }

        void Start()
        {
            if (sockets != null) sockets.Build();
            Give(startPrimary, WeaponSlot.Primary);
            Give(startSecondary, WeaponSlot.Secondary);
            Give(startPistol, WeaponSlot.Pistol);
            Give(startKnife, WeaponSlot.Knife);
            Give(startGrenade, WeaponSlot.Grenade);
            if (startArmed && m_Slots[(int)startEquipped] != null) EquipImmediate((int)startEquipped);
        }

        // ------------------------------------------------------------ yuvalar
        /// <summary>Prefabdan silah oluşturup yuvaya koyar (eskisi varsa yok edilir).</summary>
        public WeaponModel Give(WeaponModel prefab, WeaponSlot slot)
        {
            if (prefab == null) return null;
            var inst = Instantiate(prefab);
            inst.name = prefab.name;
            return Put(inst, slot);
        }

        /// <summary>Var olan silah örneğini yuvaya koyar (yerden alma). Eski silah döndürülür (yere bırakmak için).</summary>
        public WeaponModel Put(WeaponModel inst, WeaponSlot slot)
        {
            int i = (int)slot;
            var old = m_Slots[i];
            if (old != null && old != inst)
            {
                if (m_Current == old) { m_Current = null; m_CurrentSlot = -1; }
                Destroy(old.gameObject);
            }
            m_Slots[i] = inst;
            int layer = gameObject.layer;
            inst.SetLayer(layer);
            foreach (var c in inst.GetComponentsInChildren<Collider>()) c.enabled = false;
            foreach (var rb in inst.GetComponentsInChildren<Rigidbody>()) rb.isKinematic = true;
            if (m_Current != inst) Holster(inst, slot);
            return old;
        }

        /// <summary>Silahı yuvadan çıkarır ve döndürür (yere bırakma). Eldeyse silahsız kalınır.</summary>
        public WeaponModel Take(WeaponSlot slot)
        {
            int i = (int)slot;
            var w = m_Slots[i];
            if (w == null) return null;
            m_Slots[i] = null;
            if (m_Current == w) { ReleaseMagazine(); m_Grip = null; m_Mag = null; m_Current = null; m_CurrentSlot = -1; }
            w.transform.SetParent(null, true);
            foreach (var c in w.GetComponentsInChildren<Collider>()) c.enabled = true;
            return w;
        }

        void Holster(WeaponModel w, WeaponSlot slot)
        {
            SocketId sid = SlotSocket(slot);
            Transform s = sockets != null ? sockets.Get(sid) : null;
            if (s == null) { w.gameObject.SetActive(false); return; }
            w.gameObject.SetActive(true);
            w.transform.SetParent(s, false);
            w.transform.localScale = Vector3.one;
            var p = w.pose;
            w.transform.localPosition = p != null ? p.holsterPosition : Vector3.zero;
            w.transform.localRotation = p != null ? Quaternion.Euler(p.holsterEuler) : Quaternion.identity;
            // bombalar kemerde küçük görünür, tek tane yeter
            w.SetShadowsOnly(false);
        }

        // ------------------------------------------------------------ kuşanma
        /// <summary>Yuvadaki silahı kuşan (silah değiştirme animasyonuyla). slot=-1 silahları indirir.</summary>
        public bool Equip(int slot)
        {
            if (slot == m_CurrentSlot || IsSwitching) return false;
            if (slot >= 0 && m_Slots[slot] == null) return false;
            if (motor != null && (motor.Mode == MoveMode.Dead || motor.Mode == MoveMode.Seated)) return false;
            m_PendingSlot = slot;
            m_SwitchTimer = 0f;
            m_Swapped = false;
            if (animDriver != null) animDriver.PlaySwitch();
            return true;
        }

        public void EquipImmediate(int slot)
        {
            ReleaseMagazine();
            if (m_Current != null) Holster(m_Current, (WeaponSlot)m_CurrentSlot);
            m_Current = slot >= 0 ? m_Slots[slot] : null;
            m_CurrentSlot = m_Current != null ? slot : -1;
            BindGrip();
            if (m_Current != null)
            {
                m_Current.gameObject.SetActive(true);
                m_Current.transform.SetParent(m_IKRoot, true);   // dünya uzayında pozlanır, karakterle birlikte yok olur
                if (m_Current.IsHandAttached) AttachToHand(m_Current);
            }
            m_SwitchTimer = -1f;
            Equipped?.Invoke((WeaponSlot)Mathf.Max(0, m_CurrentSlot), m_Current);
        }

        public void CycleNext()
        {
            for (int k = 1; k <= 5; k++)
            {
                int s = ((m_CurrentSlot < 0 ? -1 : m_CurrentSlot) + k + 5) % 5;
                if (m_Slots[s] != null && s != (int)WeaponSlot.Grenade) { Equip(s); return; }
            }
        }

        void AttachToHand(WeaponModel w)
        {
            var hand = sockets != null ? sockets.Get(SocketId.RightHandItem) : null;
            if (hand == null) return;
            // hesaplanmış kavrama varsa: bıçak/bomba avucun içine, parmakların sardığı yere oturur
            if (m_Grip != null && m_Grip.right.valid && m_HandBoneR != null)
            {
                Quaternion localRot = Quaternion.Inverse(m_Grip.right.rotation * m_RestLocalR);   // silahDönüşü = elDönüşü × localRot
                float ls = Mathf.Max(1e-4f, m_HandBoneR.lossyScale.x);
                w.transform.SetParent(m_HandBoneR, false);
                w.transform.localRotation = localRot;
                w.transform.localPosition = -(localRot * m_Grip.right.wrist) * (m_GripScale / ls);
                w.transform.localScale = Vector3.one * (m_GripScale / ls);
                return;
            }
            w.transform.SetParent(hand, false);
            w.transform.localPosition = Vector3.zero;
            w.transform.localRotation = Quaternion.identity;
        }

        public bool Reload() => Reload(0f);

        /// <param name="duration">Şarjör değiştirme süresi (sn, GunStats.reloadTime): klip bu süreye göre hızlanır/yavaşlar. 0 = klibin kendi hızı.</param>
        public bool Reload(float duration)
        {
            if (m_Current == null || IsSwitching || m_Current.IsHandAttached) return false;
            if (animDriver != null && animDriver.IsReloading) return false;
            animDriver?.PlayReload(duration);
            return true;
        }

        /// <summary>Görsel ateş: geri tepme + animasyon tetikleyicisi. Mermi/hasar oynanış aşamasında WeaponController'dadır.</summary>
        public void FireVisual()
        {
            if (m_Current == null || IsSwitching) return;
            var p = m_Current.pose; var gp = m_Current.gripProfile;
            if (p == null && gp == null) return;
            float back = gp != null ? gp.recoilBack : p.recoilBack, kick = gp != null ? gp.recoilPitch : p.recoilPitch, yawR = p != null ? p.recoilYawRandom : 1.2f;
            m_RecoilPos += new Vector3(0f, 0f, -back);
            m_RecoilRot += new Vector3(-kick, UnityEngine.Random.Range(-yawR, yawR), UnityEngine.Random.Range(-1f, 1f));
            m_FireTimer = 0.35f;
            if (motor != null && motor.ali != null) motor.ali.NotifyFire();
            if (gp != null && gp.gripType == GripType.Shotgun) m_PumpT = 0f;
            // Fire tetikleyicisini yalnız Tabanca_Ates tüketir; tüfekte kurulursa açık kalır ve tabancaya geçince kendiliğinden oynar
            if (m_Current.Hold == HoldType.Pistol) animDriver?.PlayFire();
        }

        // ------------------------------------------------------------ güncelleme
        /// <summary>Uzaklık ayrıntısı (LODOptimizationManager yazar): 1 = her kare. Silah köke bağlı olduğundan ara karelerde karakterle birlikte taşınır.</summary>
        [System.NonSerialized] public int lodPoseInterval = 1;
        int m_LodSkip; float m_LodDt;

        void Update()
        {
            float dt = Time.deltaTime;
            UpdateSwitch(dt);
            UpdateWeights(dt);
            if (m_Current == null || m_Current.IsHandAttached)
            {
                m_RightW = Mathf.MoveTowards(m_RightW, 0f, dt * 8f);
                m_LeftW = Mathf.MoveTowards(m_LeftW, 0f, dt * 8f);
                // elde bıçak/bomba: sağ el parmakları eşyayı kavrar
                m_FingerR = Mathf.MoveTowards(m_FingerR, m_Current != null && m_Grip != null && m_Grip.right.valid ? 1f : 0f, dt * 8f);
                m_FingerL = Mathf.MoveTowards(m_FingerL, 0f, dt * 8f);
                return;
            }
            // çok uzaktaki karakterde silah pozu her karede değil birkaç karede bir, birikmiş süreyle hesaplanır
            if (lodPoseInterval > 1 && m_PoseInit && ++m_LodSkip < lodPoseInterval) { m_LodDt += dt; return; }
            dt += m_LodDt; m_LodDt = 0f; m_LodSkip = 0;
            if (UsesGripSystem) PoseWithGrip(dt);
            else
            {
                m_FingerR = Mathf.MoveTowards(m_FingerR, 0f, dt * 8f);
                m_FingerL = Mathf.MoveTowards(m_FingerL, 0f, dt * 8f);
                PoseWeapon(dt);
            }
        }

        void UpdateSwitch(float dt)
        {
            if (m_SwitchTimer < 0f) return;
            m_SwitchTimer += dt;
            float t = m_SwitchTimer / switchDuration;
            if (!m_Swapped && t >= switchSwapPoint)
            {
                m_Swapped = true;
                EquipImmediate(m_PendingSlot);
                m_SwitchTimer = switchSwapPoint * switchDuration; // EquipImmediate sıfırladı, devam et
            }
            if (t >= 1f) { m_SwitchTimer = -1f; m_PendingSlot = -2; }
        }

        void UpdateWeights(float dt)
        {
            bool prone = motor != null && motor.Stance == Stance.Prone;
            bool sprint = motor != null && motor.IsSprinting && !prone;
            bool reloading = animDriver != null && animDriver.IsReloading;
            bool onBack = UsesGripSystem && m_BackW > 0.1f;   // silah sırtta/kılıfta (yuvarlanma, tırmanma): nişan alınmaz
            bool aim = wantsAim && !sprint && !reloading && !IsSwitching && !onBack && m_Current != null && !m_Current.IsHandAttached;
            if (motor != null) motor.IsAiming = aim;
            m_AimW = Mathf.MoveTowards(m_AimW, aim ? 1f : 0f, aimBlendSpeed * dt);
            m_SprintW = Mathf.MoveTowards(m_SprintW, sprint ? 1f : 0f, 5f * dt);
            m_ProneW = Mathf.MoveTowards(m_ProneW, prone ? 1f : 0f, 3f * dt);
            m_ReloadW = Mathf.MoveTowards(m_ReloadW, reloading ? 1f : 0f, 6f * dt);
            float sw = IsSwitching ? Mathf.Sin(Mathf.Clamp01(m_SwitchTimer / switchDuration) * Mathf.PI) : 0f;
            m_SwitchW = Mathf.MoveTowards(m_SwitchW, sw, 10f * dt);

            // Animation Event ile verilen el IK ağırlıkları: özel animasyon bitince kendiliğinden silaha döner
            bool busy = animDriver != null && animDriver.IsUpperBodyBusy;
            MoveMode em = animDriver != null ? animDriver.EffectiveMode : (motor != null ? motor.Mode : MoveMode.Normal);
            m_EventIdle = busy || em != MoveMode.Normal ? 0f : m_EventIdle + dt;
            if (m_EventIdle > m_EventHold) { m_EventRTarget = 1f; m_EventLTarget = 1f; m_MagEvents = false; m_MagEventOut = false; }
            // eli bırakan klip "tut" olayına varmadan kesildiyse (iyileşirken şarjör, isabet tepkisi…) el beklemeden silaha döner
            if (m_EventLayer >= 0 && (m_EventRTarget < 1f || m_EventLTarget < 1f))
            {
                int state = ActiveStateHash(m_EventLayer);
                if (state != 0 && m_EventState != 0 && state != m_EventState) { m_EventRTarget = 1f; m_EventLTarget = 1f; m_EventLayer = -1; }
            }
            // yeni şarjör değiştirme: yarıda kesilmiş bir öncekinden kalan "şarjör dışarıda" bilgisi taşınmaz
            if (reloading && !m_WasReloading) { m_MagEvents = false; m_MagEventOut = false; }
            m_WasReloading = reloading;
            float es = m_Current != null && m_Current.gripProfile != null ? m_Current.gripProfile.ikBlendSpeed : 8f;
            m_EventR = Mathf.MoveTowards(m_EventR, m_EventRTarget, es * dt);
            m_EventL = Mathf.MoveTowards(m_EventL, m_EventLTarget, es * dt);
            m_FireTimer = Mathf.Max(0f, m_FireTimer - dt);
        }

        void LateUpdate()
        {
            LateUpdateGrip();
            // omuz konumlarını (animasyon + IK sonrası) kök uzayında düzleştirerek sakla: sonraki karenin pivotu
            if (!m_HaveShoulders) return;
            float k = 1f - Mathf.Exp(-25f * TimeDeltaTimeSafe());
            m_ShoulderRLocal = Vector3.Lerp(m_ShoulderRLocal, transform.InverseTransformPoint(m_ShoulderR.position), k);
            m_ShoulderLLocal = Vector3.Lerp(m_ShoulderLLocal, transform.InverseTransformPoint(m_ShoulderL.position), k);
        }

        static float TimeDeltaTimeSafe() => Mathf.Max(Time.deltaTime, 1e-4f);

        /// <summary>Ali yana giderken silah da gövdeyle birlikte döner (nişan ve ateşte 1: silah nişana bakar).</summary>
        float AimYawShare => motor != null && motor.ali != null ? 1f - motor.ali.BodyFollow : 1f;

        void PoseWeapon(float dt)
        {
            var w = m_Current;
            var p = w.pose != null ? w.pose : (w.pose = ScriptableObject.CreateInstance<WeaponPoseProfile>());
            Transform wt = w.transform;
            Quaternion rootRot = transform.rotation;
            Vector3 up = transform.up;

            // geri tepme yay sönümü
            m_RecoilPos = Vector3.Lerp(m_RecoilPos, Vector3.zero, 1f - Mathf.Exp(-p.recoilReturn * dt));
            m_RecoilRot = Vector3.Lerp(m_RecoilRot, Vector3.zero, 1f - Mathf.Exp(-p.recoilReturn * 0.8f * dt));

            // yürüme sallantısı
            float speed = motor != null ? new Vector2(motor.Velocity.x, motor.Velocity.z).magnitude : 0f;
            m_BobPhase += dt * Mathf.Lerp(0f, 11f, Mathf.Clamp01(speed / 5f)) + dt * 1.2f;
            float calm = motor != null && motor.ali != null ? motor.ali.weaponSwayScale : 1f;
            float bobAmp = (p.bobAmount * Mathf.Clamp01(speed / 4f) * (1f - m_AimW * 0.8f) + 0.0015f) * calm;
            Vector3 bob = new Vector3(Mathf.Sin(m_BobPhase) * bobAmp, Mathf.Abs(Mathf.Cos(m_BobPhase)) * bobAmp * 1.4f, 0f);

            Vector3 posL; Quaternion rotL; Vector3 pivotPos; Quaternion pivotRot;
            bool fpp = fppCamera != null;
            if (fpp)
            {
                pivotPos = fppCamera.position;
                pivotRot = fppCamera.rotation;
                Vector3 hip = p.fppHipPosition;
                Vector3 hipE = p.fppHipEuler;
                Vector3 sprintPos = hip + (p.sprintPosition - p.hipPosition);
                Vector3 sprintE = hipE + p.sprintEuler;
                posL = Vector3.Lerp(hip, sprintPos, m_SprintW);
                rotL = Quaternion.Euler(Vector3.Lerp(hipE, sprintE, m_SprintW));
                // nişan: gez noktası kamera ekseni üzerinde
                Vector3 sightLocal = w.sight != null ? wt.InverseTransformPoint(w.sight.position) : new Vector3(0f, 0.12f, 0f);
                Vector3 adsPos = new Vector3(0f, 0f, p.fppAdsEyeDistance) - sightLocal;
                posL = Vector3.Lerp(posL, adsPos, m_AimW);
                rotL = Quaternion.Slerp(rotL, Quaternion.identity, m_AimW);
            }
            else
            {
                Vector3 shoulder = m_HaveShoulders ? transform.TransformPoint(m_ShoulderRLocal) : transform.position + up * 1.4f + transform.right * 0.17f;
                pivotPos = shoulder;
                Vector3 dir = aimPoint - shoulder;
                if (dir.sqrMagnitude < 4f) dir = rootRot * Vector3.forward;
                // yaw gövdeye bağlı kalsın, yalnızca yükseliş (pitch) nişandan
                Vector3 flatFwd = transform.forward;
                float pitch = -Mathf.Asin(Mathf.Clamp(dir.normalized.y, -0.95f, 0.95f)) * Mathf.Rad2Deg;
                float yawOff = Vector3.SignedAngle(flatFwd, new Vector3(dir.x, 0f, dir.z), up);
                yawOff = Mathf.Clamp(yawOff, -50f, 50f) * AimYawShare;
                pivotRot = rootRot * Quaternion.Euler(Mathf.Clamp(pitch, -70f, 70f), yawOff, 0f);
                Vector3 pos = Vector3.Lerp(p.hipPosition, p.aimPosition, m_AimW);
                Vector3 eul = Vector3.Lerp(p.hipEuler, p.aimEuler, m_AimW);
                pos = Vector3.Lerp(pos, p.sprintPosition, m_SprintW);
                eul = Vector3.Lerp(eul, p.sprintEuler, m_SprintW);
                pos = Vector3.Lerp(pos, p.pronePosition, m_ProneW * (1f - m_SprintW));
                eul = Vector3.Lerp(eul, p.proneEuler, m_ProneW * (1f - m_SprintW));
                float sc = sockets != null ? sockets.Scale : 1f;
                posL = pos * sc;
                rotL = Quaternion.Euler(eul);
            }

            // bakış gecikmesi (sway)
            Quaternion dq = pivotRot * Quaternion.Inverse(m_LastPivotRot);
            m_LastPivotRot = pivotRot;
            dq.ToAngleAxis(out float ang, out Vector3 axis);
            if (ang > 180f) ang -= 360f;
            Vector3 angVel = float.IsNaN(axis.x) ? Vector3.zero : Quaternion.Inverse(pivotRot) * axis * ang;
            Vector2 swayTarget = new Vector2(-angVel.y, angVel.x) * (p.swayAmount * calm * (1f - 0.7f * m_AimW));
            m_Sway = Vector2.Lerp(m_Sway, Vector2.ClampMagnitude(swayTarget, 0.05f), 1f - Mathf.Exp(-p.swaySmooth * dt));

            // şarjör değiştirme / silah değiştirme / duvar
            posL += p.reloadWeaponOffset * m_ReloadW + new Vector3(0f, -0.25f, -0.05f) * m_SwitchW;
            rotL *= Quaternion.Euler(p.reloadWeaponEuler * m_ReloadW + new Vector3(35f, 0f, 0f) * m_SwitchW);
            posL += new Vector3(m_Sway.x, m_Sway.y, 0f) + bob + m_RecoilPos;
            rotL *= Quaternion.Euler(m_RecoilRot.x, m_RecoilRot.y, m_RecoilRot.z);

            UpdateWallLower(pivotPos, pivotRot, posL, dt);
            posL += new Vector3(0f, -0.12f, -0.18f) * m_LowerW;
            rotL *= Quaternion.Euler(new Vector3(-55f, 25f, 0f) * m_LowerW);

            Vector3 wpos = pivotPos + pivotRot * posL;
            Quaternion wrot = pivotRot * rotL;

            // namluyu nişan noktasına çevir (TPP)
            if (!fpp && p.aimConvergence > 0f)
            {
                Vector3 to = aimPoint - wpos;
                if (to.sqrMagnitude > 4f)
                {
                    float c = p.aimConvergence * (1f - m_SprintW) * (1f - m_ReloadW) * (1f - m_LowerW) * (1f - m_SwitchW);
                    Quaternion look = Quaternion.LookRotation(to.normalized, wrot * Vector3.up);
                    wrot = Quaternion.Slerp(wrot, look * Quaternion.Euler(m_RecoilRot.x, m_RecoilRot.y, 0f), c);
                }
            }
            wt.SetPositionAndRotation(wpos, wrot);

            // ---------------- el IK hedefleri
            float sc2 = sockets != null ? sockets.Scale : 1f;
            Transform grip = w.grip != null ? w.grip : wt;
            Quaternion dR = HandDelta(p.rightFingerDir, p.rightPalmDir, Vector3.right);
            Quaternion goalR = wrot * dR;
            Vector3 wristR = grip.position + wrot * (p.rightHandOffset - p.rightFingerDir.normalized * 0.07f * sc2 - p.rightPalmDir.normalized * 0.03f * sc2);
            m_RHand.SetPositionAndRotation(wristR, goalR);
            m_RHandRig.SetPositionAndRotation(wristR, goalR * m_RestLocalR);
            RightGoalRotation = goalR;

            bool two = p.twoHanded && w.foreGrip != null;
            if (two)
            {
                Quaternion dL = HandDelta(p.leftFingerDir, p.leftPalmDir, Vector3.left);
                Quaternion goalL = wrot * dL;
                Vector3 wristL = w.foreGrip.position + wrot * (p.leftHandOffset - p.leftFingerDir.normalized * 0.07f * sc2 - p.leftPalmDir.normalized * 0.03f * sc2);
                // uzanamıyorsa tutamak boyunca kabzaya doğru kaydır
                if (m_HaveShoulders)
                {
                    Vector3 sh = m_ShoulderL.position;
                    Vector3 axisBack = -(wrot * Vector3.forward);
                    float maxSlide = Vector3.Distance(w.foreGrip.position, grip.position) * 0.6f;
                    float slid = 0f;
                    while (Vector3.Distance(sh, wristL) > m_ArmReach && slid < maxSlide) { wristL += axisBack * 0.01f; slid += 0.01f; }
                }
                m_LHand.SetPositionAndRotation(wristL, goalL);
                m_LHandRig.SetPositionAndRotation(wristL, goalL * m_RestLocalL);
                LeftGoalRotation = goalL;
            }

            // dirsek ipuçları
            if (m_HaveShoulders)
            {
                m_RHint.position = m_ShoulderR.position + rootRot * (p.rightElbowHint * sc2);
                m_LHint.position = m_ShoulderL.position + rootRot * (p.leftElbowHint * sc2);
            }

            // ağırlıklar
            float rTarget = 1f - m_SwitchW;
            float lTarget = two ? (1f - m_SwitchW) * (1f - ReloadLeftRelease(p)) * (1f - m_LowerW * 0.5f) : 0f;
            MoveMode mode = animDriver != null ? animDriver.EffectiveMode : (motor != null ? motor.Mode : MoveMode.Normal);
            bool allowed = mode == MoveMode.Normal || mode == MoveMode.Seated;
            if (!allowed) { rTarget = 0f; lTarget = 0f; }
            m_RightW = Mathf.MoveTowards(m_RightW, rTarget, dt * 8f);
            m_LeftW = Mathf.MoveTowards(m_LeftW, lTarget, dt * 8f);
        }

        float ReloadLeftRelease(WeaponPoseProfile p)
        {
            if (animDriver == null || !animDriver.IsReloading) return 0f;
            float t = animDriver.ReloadNormalizedTime;
            float a = Mathf.InverseLerp(p.reloadLeftHandRelease, p.reloadLeftHandRelease + 0.06f, t);
            float b = 1f - Mathf.InverseLerp(p.reloadLeftHandReturn - 0.06f, p.reloadLeftHandReturn, t);
            return Mathf.Min(a, b);
        }

        void UpdateWallLower(Vector3 pivotPos, Quaternion pivotRot, Vector3 posL, float dt)
        {
            // pivot'tan namlu ucuna doğru engel varsa silahı indir (duvara girmesin)
            float length = 0.6f;
            if (m_Current != null && m_Current.muzzle != null) length = Mathf.Max(0.2f, m_Current.muzzle.localPosition.z + 0.1f);
            Vector3 start = pivotPos + pivotRot * new Vector3(posL.x, posL.y, 0f);
            Vector3 dir = pivotRot * Vector3.forward;
            float reach = posL.z + length;
            bool blocked = Physics.SphereCast(start, wallCheckRadius, dir, out var hit, reach, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            float target = blocked ? Mathf.Clamp01(1f - (hit.distance - 0.15f) / Mathf.Max(0.05f, reach - 0.15f)) : 0f;
            m_LowerW = Mathf.MoveTowards(m_LowerW, target, dt * 5f);
        }

        /// <summary>T-poz el çerçevesinden (parmaklar ±X, avuç -Y) istenen çerçeveye dönüş.</summary>
        static Quaternion HandDelta(Vector3 fingerDir, Vector3 palmDir, Vector3 restFingerAxis)
        {
            Vector3 f = fingerDir.sqrMagnitude > 1e-6f ? fingerDir.normalized : Vector3.forward;
            Vector3 palmUp = -(palmDir.sqrMagnitude > 1e-6f ? palmDir.normalized : Vector3.down);
            palmUp = Vector3.ProjectOnPlane(palmUp, f);
            if (palmUp.sqrMagnitude < 1e-6f) palmUp = Vector3.up;
            Quaternion desired = Quaternion.LookRotation(f, palmUp.normalized);
            Quaternion rest = Quaternion.LookRotation(restFingerAxis, Vector3.up);
            return desired * Quaternion.Inverse(rest);
        }

        void OnDrawGizmosSelected()
        {
            if (m_RHand == null) return;
            Gizmos.color = Color.green; Gizmos.DrawWireSphere(m_RHand.position, 0.03f);
            Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(m_LHand.position, 0.03f);
            Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(m_RHint.position, 0.025f); Gizmos.DrawWireSphere(m_LHint.position, 0.025f);
            Gizmos.color = Color.red; Gizmos.DrawLine(transform.position + Vector3.up * 1.4f, aimPoint);
        }
    }
}
