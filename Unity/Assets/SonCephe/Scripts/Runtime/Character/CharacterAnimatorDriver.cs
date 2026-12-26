using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// CharacterMotor ve WeaponHolder durumunu Animator parametrelerine çevirir.
    /// Hareket parametreleri humanScale'e bölünür: blend tree pozisyonları klip hızlarıdır (AnimationClip.averageSpeed),
    /// böylece Erkek, Aşkım ve Terörist aynı hızda yürürken ayakları kaymaz.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public class CharacterAnimatorDriver : MonoBehaviour
    {
        public Animator animator;
        public CharacterMotor motor;
        public WeaponHolder weapons;

        [Tooltip("Blend tree'nin en yüksek hızları (normalize). Editör oluşturucu yazar; aşılırsa oynatma hızı artırılır.")]
        public float standMaxTreeSpeed = 5.6f, crouchMaxTreeSpeed = 0.7f, proneMaxTreeSpeed = 0.3f;
        public float moveDamp = 0.08f;
        public float upperLayerBlendSpeed = 6f;
        public Vector2 idleLookInterval = new Vector2(9f, 16f);

        /// <summary>Hareket etmeden animasyon önizleme (test sırasındaki karakterler).</summary>
        [System.NonSerialized] public bool previewMode;
        [System.NonSerialized] public Vector3 previewLocalVelocity;
        [System.NonSerialized] public float lean;   // -1..1
        [System.NonSerialized] public int seat;     // 0 sürücü, 1 yolcu
        /// <summary>Nişan yüksekliği (derece, yukarı +). Oyuncuda kamera, botta hedef açısı yazar.</summary>
        [System.NonSerialized] public float aimPitch;
        /// <summary>Takım arkadaşını kaldırıyor (diz çökme animasyonu).</summary>
        [System.NonSerialized] public bool reviving;
        [Tooltip("Bu yükseklikten (m) sert düşüşte iniş yuvarlanması oynar.")]
        public float rollFallHeight = 4.5f;
        /// <summary>Önizlemede mod zorlama (-1 kapalı): serbest düşüş/paraşüt/koltuk pozlarını yerinde göstermek için.</summary>
        [System.NonSerialized] public int previewModeOverride = -1;

        public MoveMode EffectiveMode => previewMode && previewModeOverride >= 0 ? (MoveMode)previewModeOverride : motor.Mode;

        AnimatorParams m_P;
        float m_HumanScale = 1f;
        float m_UpperWeight;
        float m_IdleTimer;
        bool m_WasDead;
        float m_ReloadDuration;
        int m_ReloadSpeedState;
        bool m_HasTorso;
        float m_TorsoWeight, m_TorsoWritten = -1f, m_LastYaw, m_TurnRate;

        public bool IsUpperBodyBusy { get; private set; }
        public bool IsReloading { get; private set; }
        public float ReloadNormalizedTime { get; private set; }

        void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            animator.applyRootMotion = false;
            m_P = new AnimatorParams(animator);
            m_HumanScale = animator.isHuman && animator.humanScale > 0.01f ? animator.humanScale : 1f;
            m_IdleTimer = Random.Range(idleLookInterval.x, idleLookInterval.y);
            if (m_P.Has(SCAnim.LocoMul)) animator.SetFloat(SCAnim.LocoMul, 1f);
            bool ali = m_P.Has(SCAnim.ClimbType);
            if (motor != null)
            {
                motor.aliClimb = ali;
                // eski kurulumdan kalan Ali prefabında bileşen yoksa çalışırken eklenir; Ali dışındaki karakterde kullanılmaz
                motor.ali = ali ? (TryGetComponent<AliMovement>(out var am) ? am : gameObject.AddComponent<AliMovement>()) : null;
            }
            m_HasTorso = ali && animator.layerCount > SCAnim.AliTorsoLayer;
            m_LastYaw = transform.eulerAngles.y;
        }

        void OnEnable() { if (motor != null) motor.Landed += OnLanded; }
        void OnDisable() { if (motor != null) motor.Landed -= OnLanded; }

        void OnLanded(float fallHeight)
        {
            if (fallHeight >= rollFallHeight && motor.Stance == Stance.Stand) m_P.Trigger(SCAnim.Roll);
        }

        void Update()
        {
            if (animator == null || motor == null) return;
            float dt = Time.deltaTime;

            Vector3 lv = previewMode ? previewLocalVelocity : motor.LocalVelocity;
            Vector3 n = lv / m_HumanScale;
            float speed = n.magnitude;
            float treeMax = motor.Stance == Stance.Crouch ? crouchMaxTreeSpeed : motor.Stance == Stance.Prone ? proneMaxTreeSpeed : standMaxTreeSpeed;
            float mul = 1f;
            if (speed > treeMax && treeMax > 0.01f)
            {
                // ağacın üstündeki hız: yönü koru, büyüklüğü sınırla, oynatmayı hızlandır
                mul = Mathf.Min(speed / treeMax, 2.5f);
                n = n / speed * treeMax;
            }
            if (motor.ali != null) n.x += TurnShuffle(speed, dt);
            m_P.Float(SCAnim.MoveX, n.x, moveDamp, dt);
            m_P.Float(SCAnim.MoveZ, n.z, moveDamp, dt);
            if (motor.ali != null) AliCrouchBlend(motor.ali);
            m_P.Float(SCAnim.Speed, speed, moveDamp, dt);
            HoldType hold = weapons != null ? weapons.CurrentHold : HoldType.None;
            if (motor.ali != null && motor.IsSprinting && motor.Stance == Stance.Stand &&
                motor.Mode == MoveMode.Normal && motor.IsGrounded && lv.z > 3f &&
                (hold == HoldType.Rifle || hold == HoldType.Pistol))
                mul *= 1.08f;
            m_P.Float(SCAnim.LocoMul, mul, 0.15f, dt);

            m_P.Int(SCAnim.StanceP, (int)motor.Stance);
            m_P.Bool(SCAnim.Grounded, previewMode || motor.IsGrounded || motor.Mode != MoveMode.Normal);
            MoveMode mode = EffectiveMode;
            m_P.Float(SCAnim.VertSpeed, previewMode ? 0f : motor.Velocity.y);
            m_P.Int(SCAnim.ModeP, (int)mode);
            m_P.Int(SCAnim.Seat, seat);
            m_P.Bool(SCAnim.Sprint, motor.IsSprinting && motor.Stance == Stance.Stand);
            m_P.Float(SCAnim.Lean, lean, 0.1f, dt);

            m_P.Int(SCAnim.WeaponType, (int)hold);
            m_P.Int(SCAnim.GripType, weapons != null ? (int)weapons.CurrentGrip : 0);
            m_P.Bool(SCAnim.Aim, motor.IsAiming);
            m_P.Float(SCAnim.AimPitch, Mathf.Clamp(aimPitch / 80f, -1f, 1f), 0.05f, dt);
            m_P.Bool(SCAnim.Reviving, reviving && mode == MoveMode.Normal);
            if (mode == MoveMode.Climb)
                m_P.Float(SCAnim.ClimbSpeed, SCAnim.ClimbClipLength / Mathf.Max(0.1f, motor.ClimbDuration));

            bool aliClimb = motor.IsAliClimb;
            if (aliClimb)
            {
                m_P.Int(SCAnim.ClimbType, (int)motor.ClimbPlan.kind);
                m_P.Float(SCAnim.ClimbTime, motor.ClimbPlan.ClipTime(motor.ClimbProgress));
            }
            StowForClimb(aliClimb);

            bool dead = mode == MoveMode.Dead;
            if (dead != m_WasDead)
            {
                if (!dead) m_P.Trigger(SCAnim.Revive);
                m_WasDead = dead;
            }

            UpdateUpperLayer(hold, mode, dt);
            if (m_HasTorso) UpdateAliTorso(hold, mode, dt);
            UpdateIdle(speed, dt);
        }

        int m_StowedSlot = -1;
        bool m_Stowed;

        /// <summary>Tırmanırken silah sırta alınır, bitince aynı yuva yeniden ele gelir. Silah zaten indirilmişse öyle kalır.</summary>
        void StowForClimb(bool climbing)
        {
            if (climbing == m_Stowed || weapons == null) return;
            m_Stowed = climbing;
            if (climbing)
            {
                m_StowedSlot = weapons.CurrentSlotIndex;
                if (m_StowedSlot >= 0) weapons.EquipImmediate(-1);
            }
            else
            {
                if (m_StowedSlot >= 0 && weapons.CurrentSlotIndex < 0 && motor.Mode == MoveMode.Normal) weapons.EquipImmediate(m_StowedSlot);
                m_StowedSlot = -1;
            }
        }

        void UpdateUpperLayer(HoldType hold, MoveMode mode, float dt)
        {
            if (animator.layerCount <= SCAnim.UpperLayer) return;
            var st = animator.GetCurrentAnimatorStateInfo(SCAnim.UpperLayer);
            bool inTransition = animator.IsInTransition(SCAnim.UpperLayer);
            var next = animator.GetNextAnimatorStateInfo(SCAnim.UpperLayer);
            bool reload = st.tagHash == SCAnim.TagReloadHash || (inTransition && next.tagHash == SCAnim.TagReloadHash);
            bool action = reload || st.tagHash == SCAnim.TagSwitchHash || st.tagHash == SCAnim.TagActionHash ||
                          (inTransition && (next.tagHash == SCAnim.TagSwitchHash || next.tagHash == SCAnim.TagActionHash));
            IsReloading = reload;
            ReloadNormalizedTime = st.tagHash == SCAnim.TagReloadHash ? Mathf.Repeat(st.normalizedTime, 1f) : 0f;
            IsUpperBodyBusy = action;
            UpdateReloadSpeed(reload, st, next);

            bool modeAllows = mode == MoveMode.Normal && motor.Stance != Stance.Prone;
            float target = modeAllows && (hold != HoldType.None || action) ? 1f : 0f;
            if (mode == MoveMode.Normal && action) target = 1f;
            // Ali'nin çömelme kaydı elleri tüfek tutar gibi yüze kaldırır: silahsızken kollar rahat duruştan gelir
            if (m_HasTorso && modeAllows && motor.Stance == Stance.Crouch) target = Mathf.Max(target, 1f - motor.ali.crouchRun);
            m_UpperWeight = Mathf.MoveTowards(m_UpperWeight, target, upperLayerBlendSpeed * dt);
            animator.SetLayerWeight(SCAnim.UpperLayer, m_UpperWeight);
        }

        /// <summary>Ali dururken hızla dönüyorsa küçük adım atar (yerinde dönüş kaydı yok): ayaklar yerde kaymaz.</summary>
        float TurnShuffle(float speed, float dt)
        {
            float yaw = transform.eulerAngles.y;
            if (dt <= 0f) return 0f;
            float rate = Mathf.Clamp(Mathf.DeltaAngle(m_LastYaw, yaw) / dt, -720f, 720f);
            m_LastYaw = yaw;
            m_TurnRate = Mathf.Lerp(m_TurnRate, rate, 1f - Mathf.Exp(-10f * dt));
            if (speed > 0.15f || motor.Stance == Stance.Prone || !motor.IsGrounded || previewMode) return 0f;
            return Mathf.Sign(m_TurnRate) * 0.5f * Mathf.InverseLerp(50f, 260f, Mathf.Abs(m_TurnRate));
        }

        /// <summary>Çömelme ağacındaki koşu payını, ağacın o karede kullandığı (yumuşatılmış) konumdan hesaplar.</summary>
        void AliCrouchBlend(AliMovement a)
        {
            if (motor.Stance != Stance.Crouch) return;   // ayağa kalkarken son değer kalır, IK ağırlığı onu sıfıra indirir
            var p = new Vector2(animator.GetFloat(SCAnim.MoveX), animator.GetFloat(SCAnim.MoveZ)) * m_HumanScale;
            float v = p.magnitude;
            if (v < 0.05f) { a.crouchRun = a.crouchBack = 0f; return; }
            LocomotionProfile f = motor.profile;
            a.crouchBack = Mathf.Clamp01(-p.y / v);
            float top = f.runSpeed * Mathf.Lerp(p.y < 0f ? Mathf.Lerp(1f, f.backwardMultiplier, a.crouchBack) : 1f, f.strafeMultiplier, Mathf.Abs(p.x) / v);
            a.crouchRun = Mathf.InverseLerp(AliMovement.CrouchClipMax, top, v);
        }

        /// <summary>
        /// Ali'nin gövde katmanı: yürüme ve koşu kaydındaki omurga salınımını bekleme pozunun dik omurgasıyla bastırır.
        /// Çömelme kaydı omurgayı öne ve sağa büker; orada ağırlık en yüksektir. Zıplama, tırmanma, ölüm, dans gibi durumlarda kapalıdır.
        /// </summary>
        void UpdateAliTorso(HoldType hold, MoveMode mode, float dt)
        {
            AliMovement a = motor.ali;
            var st = animator.IsInTransition(SCAnim.BaseLayer) ? animator.GetNextAnimatorStateInfo(SCAnim.BaseLayer) : animator.GetCurrentAnimatorStateInfo(SCAnim.BaseLayer);
            float target = 0f;
            if (a != null && !a.lodFar && mode == MoveMode.Normal && st.tagHash == SCAnim.TagLocomotionHash)
                target = motor.Stance == Stance.Crouch ? a.torsoCrouch : motor.Stance == Stance.Prone ? a.torsoProne
                    : hold == HoldType.None ? a.torsoUnarmed : motor.IsSprinting ? a.torsoSprint : a.torsoArmed;
            m_TorsoWeight = Mathf.MoveTowards(m_TorsoWeight, target, 4f * dt);
            if (Mathf.Abs(m_TorsoWeight - m_TorsoWritten) < 0.001f) return;
            m_TorsoWritten = m_TorsoWeight;
            animator.SetLayerWeight(SCAnim.AliTorsoLayer, m_TorsoWeight);
        }

        /// <summary>
        /// Şarjör klibinin hızı silahın şarjör süresine eşlenir: mermi aktarımı durumun %90'ında yapıldığı için
        /// çarpan = 0,9 × klip süresi / (şarjör süresi × durumun kendi hızı). Süre verilmemişse (0) klip kendi hızında oynar.
        /// </summary>
        void UpdateReloadSpeed(bool reload, AnimatorStateInfo st, AnimatorStateInfo next)
        {
            if (!reload) { m_ReloadSpeedState = 0; return; }
            if (m_ReloadDuration < 0.05f || !m_P.Has(SCAnim.ReloadSpeed)) return;
            bool current = st.tagHash == SCAnim.TagReloadHash;
            AnimatorStateInfo info = current ? st : next;
            if (info.fullPathHash == m_ReloadSpeedState || info.speed < 0.01f) return;
            var clips = current ? animator.GetCurrentAnimatorClipInfo(SCAnim.UpperLayer) : animator.GetNextAnimatorClipInfo(SCAnim.UpperLayer);
            if (clips == null || clips.Length == 0 || clips[0].clip == null) return;
            m_ReloadSpeedState = info.fullPathHash;
            animator.SetFloat(SCAnim.ReloadSpeed, Mathf.Clamp(0.9f * clips[0].clip.length / (m_ReloadDuration * info.speed), 0.3f, 3f));
        }

        void UpdateIdle(float speed, float dt)
        {
            bool idle = speed < 0.05f && EffectiveMode == MoveMode.Normal && !motor.IsAiming && !IsUpperBodyBusy;
            if (!idle) { m_IdleTimer = Mathf.Max(m_IdleTimer, 3f); return; }
            m_IdleTimer -= dt;
            if (m_IdleTimer <= 0f)
            {
                m_P.Trigger(SCAnim.LookAround);
                m_IdleTimer = Random.Range(idleLookInterval.x, idleLookInterval.y);
            }
        }

        // ---------------------------------------------------------------- tetikleyiciler
        public void PlayReload() => PlayReload(0f);

        /// <param name="duration">Şarjör değiştirme süresi (sn); klip hızı buna eşlenir. 0 = klibin kendi hızı.</param>
        public void PlayReload(float duration)
        {
            m_ReloadDuration = duration;
            m_ReloadSpeedState = 0;
            m_P.Float(SCAnim.ReloadSpeed, 1f);
            m_P.Trigger(SCAnim.Reload);
        }
        public void PlaySwitch() => m_P.Trigger(SCAnim.Switch);
        public void PlayKnifeAttack() { m_P.Int(SCAnim.Variant, Random.Range(0, 2)); m_P.Trigger(SCAnim.Knife); }
        public void PlayThrow() => m_P.Trigger(SCAnim.Throw);
        public void PlayHit() { m_P.Int(SCAnim.Variant, SCAnim.HitFront); m_P.Trigger(SCAnim.Hit); }

        /// <summary>Hasarın geldiği yöne uygun tepki. worldDirection: kaynaktan kurbana doğru yön.</summary>
        public void PlayHit(Vector3 worldDirection, bool head)
        {
            m_P.Int(SCAnim.Variant, head ? SCAnim.HitHead : HitVariant(transform.InverseTransformDirection(worldDirection)));
            m_P.Trigger(SCAnim.Hit);
        }

        /// <summary>Yerel yön (kaynaktan kurbana) → tepki çeşidi. Yön yoksa ön.</summary>
        public static int HitVariant(Vector3 localDirection)
        {
            float x = localDirection.x, z = localDirection.z;
            if (x * x + z * z < 1e-4f) return SCAnim.HitFront;
            if (Mathf.Abs(z) >= Mathf.Abs(x)) return z < 0f ? SCAnim.HitFront : SCAnim.HitBack;
            return x > 0f ? SCAnim.HitLeft : SCAnim.HitRight;
        }
        /// <summary>Üst gövde eylemi: SCAnim.UsePickup / UseHeal / UseLoot / UseDoor.</summary>
        public void PlayUse(int useType) { m_P.Int(SCAnim.UseType, useType); m_P.Trigger(SCAnim.Use); }
        /// <summary>Lobi/maç içi hareket: SCAnim.EmoteDance / EmoteYes / EmoteFoldArms.</summary>
        public void PlayEmote(int id) { m_P.Int(SCAnim.EmoteId, id); m_P.Trigger(SCAnim.Emote); }
        public void PlayRoll() => m_P.Trigger(SCAnim.Roll);
        public void PlayFire() => m_P.Trigger(SCAnim.Fire);
        public void PlayJump() => m_P.Trigger(SCAnim.Jump);
        public void PlayLookAround() => m_P.Trigger(SCAnim.LookAround);
        public void SetDeathType(int t) => m_P.Int(SCAnim.DeathType, t);
    }
}
