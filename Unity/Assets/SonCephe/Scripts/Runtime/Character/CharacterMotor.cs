using System;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Character
{
    public enum Stance { Stand = 0, Crouch = 1, Prone = 2 }
    public enum MoveMode { Normal = 0, Freefall = 1, Parachute = 2, Seated = 3, Dead = 4, Climb = 5 }

    /// <summary>
    /// CharacterController tabanlı hareket. Kod sürüşlü (root motion yok): hız buradan gelir, animasyon hızı
    /// CharacterAnimatorDriver tarafından bu hıza eşlenir, böylece ayak kayması olmaz.
    /// Duvar/zemin içine girme CharacterController ve yatma gövde kontrolü ile engellenir.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        public LocomotionProfile profile;

        public Stance Stance { get; private set; }
        public MoveMode Mode { get; private set; }
        public Vector3 Velocity => m_Velocity;
        public Vector3 LocalVelocity => transform.InverseTransformDirection(new Vector3(m_Velocity.x, 0f, m_Velocity.z));
        public bool IsGrounded { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsAiming { get; set; }
        public Vector3 GroundNormal { get; private set; } = Vector3.up;
        public float AirTime { get; private set; }
        public float CurrentHeight => m_Controller.height;
        public CharacterController Controller => m_Controller;

        /// <summary>Yere iniş: düşülen yükseklik (m).</summary>
        public event Action<float> Landed;
        public event Action<Stance> StanceChanged;
        public event Action Jumped;
        /// <summary>Tırmanma başladı: engel yüksekliği (m).</summary>
        public event Action<float> ClimbStarted;

        [Header("Tırmanma / engel aşma")]
        [Tooltip("Bu yükseklikten alçak engeller normal zıplamayla aşılır.")]
        public float climbMinHeight = 0.5f;
        public float climbMaxHeight = 2.3f;
        [Tooltip("Gövde önündeki en fazla duvar mesafesi (kapsül yarıçapına ek).")]
        public float climbReach = 0.75f;
        public LayerMask climbMask = ~0;
        public bool IsClimbing => Mode == MoveMode.Climb;
        public float ClimbHeight { get; private set; }
        public float ClimbDuration { get; private set; } = 0.7f;
        public float ClimbProgress { get; private set; }
        Vector3 m_ClimbFrom, m_ClimbTo;
        float m_ClimbT;
        /// <summary>Ali'nin kendi tırmanma kayıtları (engel üstünden atlama, pencere, yüksek duvar). CharacterAnimatorDriver, denetleyicide ClimbType varsa açar.</summary>
        [NonSerialized] public bool aliClimb;
        /// <summary>Yalnız Ali'de dolu: akıcı hareket ayarları.</summary>
        [NonSerialized] public AliMovement ali;
        float m_LookYaw; int m_LookFrame = -10;
        /// <summary>Ali'nin gövdesi gidilen yöne döndüğü için yön çarpanları ve koşu koşulu gövdeye değil bakış yönüne göre hesaplanır.</summary>
        bool UsesLookYaw => ali != null && Time.frameCount - m_LookFrame <= 1;
        /// <summary>Kayıtlı tırmanma sürüyor (aliClimb).</summary>
        public bool IsAliClimb => Mode == MoveMode.Climb && m_AliActive;
        public AliClimbPath.Plan ClimbPlan => m_Plan;
        AliClimbPath.Plan m_Plan;
        bool m_AliActive;
        Vector3 m_ClimbEdge, m_ClimbDir;

        CharacterController m_Controller;
        Vector3 m_Velocity;
        Vector3 m_MoveInput;           // dünya uzayı, büyüklük 0..1
        bool m_SprintRequest, m_WalkRequest, m_JumpRequest, m_ArmedSprint;
        float m_TargetHeight;
        float m_FallStartY;
        float m_ParachuteYaw;
        bool m_WasGrounded;
        float m_JumpCooldown;
        static readonly Collider[] s_Overlap = new Collider[8];

        void Reset()
        {
            var cc = GetComponent<CharacterController>();
            if (profile != null) ApplyCapsule(cc, profile.standHeight);
        }

        void Awake()
        {
            m_Controller = GetComponent<CharacterController>();
            ali = GetComponent<AliMovement>();
            if (profile == null) profile = ScriptableObject.CreateInstance<LocomotionProfile>();
            m_Controller.radius = profile.radius;
            m_Controller.stepOffset = profile.stepOffset;
            m_Controller.slopeLimit = profile.slopeLimit;
            m_Controller.skinWidth = Mathf.Max(0.02f, profile.radius * 0.1f);
            m_Controller.minMoveDistance = 0f;
            m_TargetHeight = profile.standHeight;
            ApplyCapsule(m_Controller, m_TargetHeight);
            m_FallStartY = transform.position.y;
        }

        // uzaklık ayrıntısı kaydı (mobilde): bileşen araması yalnızca burada yapılır
        void OnEnable() => Performance.LODOptimizationManager.Register(this);
        void OnDisable() => Performance.LODOptimizationManager.Unregister(this);

        static void ApplyCapsule(CharacterController cc, float h)
        {
            cc.height = h;
            cc.center = new Vector3(0f, h * 0.5f + cc.skinWidth, 0f);
        }

        // ------------------------------------------------------------ giriş API'si
        /// <summary>Dünya uzayında istenen hareket yönü (büyüklük 0..1 = joystick ne kadar itildi).</summary>
        public void SetMoveInput(Vector3 worldMove, bool sprint, bool walk, bool armedSprint = false)
        {
            worldMove.y = 0f;
            m_MoveInput = Vector3.ClampMagnitude(worldMove, 1f);
            m_SprintRequest = sprint;
            m_ArmedSprint = armedSprint;
            m_WalkRequest = walk;
        }

        /// <summary>Gövdeyi verilen yöne döndürür (derece/sn sınırıyla). instant=true anında çevirir.</summary>
        public void FaceYaw(float yaw, bool instant = false)
        {
            if (Mode == MoveMode.Dead || Mode == MoveMode.Seated || IsAliClimb) return;
            float cur = transform.eulerAngles.y;
            float next = instant ? yaw : Mathf.MoveTowardsAngle(cur, yaw, profile.turnSpeed * Time.deltaTime);
            if (Stance == Stance.Prone && !instant && !ProneBodyClear(transform.position, next)) return;
            transform.rotation = Quaternion.Euler(0f, next, 0f);
        }

        /// <summary>Ali: gövdeyi üstel olarak yaklaştırır (küçük farkta yumuşak, büyük farkta hızlı). lookYaw: kameranın yönü.</summary>
        public void FaceYawSmooth(float yaw, float lookYaw, float sharpness, float maxRate)
        {
            m_LookYaw = lookYaw; m_LookFrame = Time.frameCount;
            if (Mode == MoveMode.Dead || Mode == MoveMode.Seated || IsAliClimb) return;
            float dt = Time.deltaTime, cur = transform.eulerAngles.y;
            float step = Mathf.DeltaAngle(cur, yaw) * (1f - Mathf.Exp(-sharpness * dt));
            float next = cur + Mathf.Clamp(step, -maxRate * dt, maxRate * dt);
            if (Stance == Stance.Prone && !ProneBodyClear(transform.position, next)) return;
            transform.rotation = Quaternion.Euler(0f, next, 0f);
        }

        public bool RequestJump()
        {
            if (Mode != MoveMode.Normal) return false;
            if (Stance == Stance.Prone) return TrySetStance(Stance.Crouch);
            if (Stance == Stance.Crouch) return TrySetStance(Stance.Stand);
            if (!IsGrounded || m_JumpCooldown > 0f) return false;
            // PUBG gibi: önünde tırmanılabilir engel varsa zıplama tuşu tırmanır / engeli aşar
            if (TryStartClimb()) return true;
            m_JumpRequest = true;
            return true;
        }

        public bool TrySetStance(Stance s)
        {
            if (Mode != MoveMode.Normal || s == Stance) return false;
            if (!IsGrounded && s != Stance.Stand) return false;
            float h = HeightFor(s);
            if (h > m_Controller.height + 0.01f && !HasHeadroom(h)) return false;
            if (s == Stance.Prone && !ProneBodyClear(transform.position, transform.eulerAngles.y)) return false;
            Stance = s;
            m_TargetHeight = h;
            StanceChanged?.Invoke(s);
            return true;
        }

        public void SetMode(MoveMode m)
        {
            if (Mode == m) return;
            Mode = m;
            switch (m)
            {
                case MoveMode.Normal:
                    m_Controller.enabled = true;
                    break;
                case MoveMode.Freefall:
                case MoveMode.Parachute:
                    m_Controller.enabled = true;
                    if (Stance != Stance.Stand) { Stance = Stance.Stand; m_TargetHeight = profile.standHeight; StanceChanged?.Invoke(Stance); }
                    m_ParachuteYaw = transform.eulerAngles.y;
                    if (m == MoveMode.Parachute) m_Velocity.y = Mathf.Max(m_Velocity.y, -profile.parachuteDiveFall);
                    break;
                case MoveMode.Seated:
                    m_Velocity = Vector3.zero;
                    m_Controller.enabled = false;
                    break;
                case MoveMode.Dead:
                    m_Velocity = new Vector3(0f, Mathf.Min(0f, m_Velocity.y), 0f);
                    break;
                case MoveMode.Climb:
                    m_Velocity = Vector3.zero;
                    m_Controller.enabled = false;
                    break;
            }
        }

        // ------------------------------------------------------------ tırmanma
        /// <summary>Önde tırmanılabilir bir kenar arar: duvar + üstünde düz, kapsülün sığdığı yüzey.</summary>
        public bool FindLedge(out Vector3 top, out float height)
        {
            top = default; height = 0f;
            Vector3 p = transform.position, fwd = transform.forward;
            float r = m_Controller.radius;
            RaycastHit wall = default;
            bool hitWall = false;
            for (float y = 0.3f; y <= climbMaxHeight - 0.05f && !hitWall; y += 0.3f)
                hitWall = Physics.Raycast(p + Vector3.up * y, fwd, out wall, r + climbReach, climbMask, QueryTriggerInteraction.Ignore)
                          && wall.normal.y < 0.5f && !wall.collider.transform.IsChildOf(transform);
            if (!hitWall) return false;
            Vector3 inward = -new Vector3(wall.normal.x, 0f, wall.normal.z).normalized;
            Vector3 probe = wall.point + inward * (r + 0.12f);
            probe.y = p.y + climbMaxHeight + 0.35f;
            if (!Physics.Raycast(probe, Vector3.down, out var topHit, climbMaxHeight + 0.35f, climbMask, QueryTriggerInteraction.Ignore)) return false;
            if (topHit.normal.y < 0.7f) return false;
            height = topHit.point.y - p.y;
            if (height < climbMinHeight || height > climbMaxHeight) return false;
            float h = profile.standHeight;
            Vector3 a = topHit.point + Vector3.up * (r + 0.06f), b = topHit.point + Vector3.up * Mathf.Max(r + 0.07f, h - r);
            if (Physics.CheckCapsule(a, b, r * 0.92f, climbMask, QueryTriggerInteraction.Ignore)) return false;
            // baş üstü boş mu (kenara kadar yükselirken tavana çarpmasın)
            if (Physics.Raycast(p + Vector3.up * (h - 0.1f), Vector3.up, height + 0.1f, climbMask, QueryTriggerInteraction.Ignore)) return false;
            top = topHit.point;
            return true;
        }

        public bool TryStartClimb()
        {
            if (Mode != MoveMode.Normal || Stance != Stance.Stand || !IsGrounded) return false;
            m_AliActive = false;
            if (aliClimb && TryStartVault()) return true;
            if (!FindLedge(out var top, out float h)) return false;
            m_ClimbFrom = transform.position;
            m_ClimbTo = top;
            ClimbHeight = h;
            // alçak engel hızlı aşılır, yüksek duvara tırmanmak daha uzun sürer (klip hızı buna göre ayarlanır)
            ClimbDuration = Mathf.Lerp(0.55f, 1.15f, Mathf.InverseLerp(climbMinHeight, climbMaxHeight, h));
            if (aliClimb && FindWall(out var wall))
            {
                Vector3 inward = Inward(wall);
                BeginAli(h < AliClimbPath.WallMin ? ClimbKind.Onto : ClimbKind.Wall, wall.point, inward, h, Vector3.Dot(top - wall.point, inward), h, false);
                return true;
            }
            m_ClimbT = 0f;
            ClimbProgress = 0f;
            SetMode(MoveMode.Climb);
            ClimbStarted?.Invoke(h);
            return true;
        }

        static Vector3 Inward(in RaycastHit wall) => -new Vector3(wall.normal.x, 0f, wall.normal.z).normalized;

        bool FindWall(out RaycastHit wall)
        {
            Vector3 p = transform.position; wall = default;
            for (float y = 0.3f; y <= climbMaxHeight - 0.05f; y += 0.3f)
                if (Physics.Raycast(p + Vector3.up * y, transform.forward, out wall, m_Controller.radius + climbReach, climbMask, QueryTriggerInteraction.Ignore)
                    && wall.normal.y < 0.5f && !wall.collider.transform.IsChildOf(transform)) return true;
            return false;
        }

        /// <summary>
        /// Alçak ve ince engel ya da açık pencere: yükseklik, kalınlık, üstteki boşluk ve arkadaki zemin ölçülür.
        /// Kapalı pencere (boşlukta çarpışma var), dar boşluk ve kalın engel reddedilir.
        /// </summary>
        bool TryStartVault()
        {
            if (!FindWall(out var wall)) return false;
            const QueryTriggerInteraction ig = QueryTriggerInteraction.Ignore;
            Vector3 p = transform.position, up = Vector3.up, dir = Inward(wall), face = new Vector3(wall.point.x, p.y, wall.point.z);
            float r = m_Controller.radius, limit = AliClimbPath.VaultMax + 0.05f;
            if (!Physics.Raycast(face + dir * 0.05f + up * limit, Vector3.down, out var topHit, limit, climbMask, ig)) return false;
            float h = topHit.point.y - p.y;
            if (h < climbMinHeight || h > AliClimbPath.VaultMax || topHit.normal.y < 0.7f) return false;
            // üstteki boşluk: gövde yatay geçer
            float thick = -1f;
            for (float d = 0.1f; d <= 1.05f; d += 0.1f)
                if (!Physics.Raycast(face + dir * d + up * (h + 0.1f), Vector3.down, 0.4f, climbMask, ig)) { thick = d; break; }
            if (thick < 0f) return false;
            Vector3 from = face - dir * (r + 0.05f) + up * (h + 0.48f);
            float reach = r + 0.05f + thick + r + 0.25f;
            if (Physics.CheckSphere(from, 0.3f, climbMask, ig) || Physics.SphereCast(from, 0.3f, dir, out _, reach, climbMask, ig)) return false;
            // arkadaki iniş yeri
            Vector3 land = face + dir * (thick + r + 0.2f);
            bool ground = Physics.Raycast(land + up * (h + 0.2f), Vector3.down, out var floor, h + 1.7f, climbMask, ig);
            float landY = ground ? floor.point.y - p.y : h - 1.5f;
            bool drop = !ground || h - landY > 1.45f;
            if (!drop && h - landY < 0.3f) return false;
            float foot = drop ? h - 0.7f : landY;
            Vector3 a = land + up * (foot + r + 0.06f), b = land + up * (foot + Mathf.Max(r + 0.07f, profile.standHeight - r));
            if (Physics.CheckCapsule(a, b, r * 0.92f, climbMask, ig)) return false;
            BeginAli(ClimbKind.Vault, wall.point, dir, h, thick + r + 0.2f, landY, drop);
            return true;
        }

        void BeginAli(ClimbKind kind, Vector3 facePoint, Vector3 dir, float h, float endZ, float landY, bool drop)
        {
            Vector3 p = transform.position;
            m_ClimbDir = dir;
            float startZ = Vector3.Dot(p - facePoint, dir);
            m_ClimbEdge = p - dir * startZ;   // yüzün, karakterin tam karşısındaki noktası (başlangıç zemininde)
            m_Plan = AliClimbPath.Make(kind, h, startZ, endZ, landY, drop);
            m_ClimbFrom = p;
            ClimbHeight = h;
            ClimbDuration = m_Plan.duration;
            m_ClimbT = 0f;
            ClimbProgress = 0f;
            m_AliActive = true;
            SetMode(MoveMode.Climb);
            ClimbStarted?.Invoke(h);
        }

        /// <summary>El teması (dünya). Ağırlık 0 ise el serbesttir.</summary>
        public float ClimbHand(bool left, out Vector3 world)
        {
            world = default;
            if (!IsAliClimb) return 0f;
            float w = m_Plan.Hand(left, ClimbProgress, out var l);
            world = m_ClimbEdge + Vector3.Cross(Vector3.up, m_ClimbDir) * l.x + Vector3.up * (ClimbHeight + l.y) + m_ClimbDir * l.z;
            return w;
        }

        void UpdateAliClimb()
        {
            Vector2 k = m_Plan.Root(ClimbProgress);
            transform.position = m_ClimbEdge + m_ClimbDir * k.x + Vector3.up * k.y;
            Quaternion look = Quaternion.LookRotation(m_ClimbDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-14f * Time.deltaTime));
            if (ClimbProgress < 1f) return;
            m_AliActive = false;
            SetMode(MoveMode.Normal);
            m_JumpCooldown = 0.2f;
            m_FallStartY = transform.position.y;
            IsGrounded = !m_Plan.drop;
            // boşluk: buradan sonrası düşüş kaydı ve yerçekimi; düşme hasarı Landed ile eskisi gibi hesaplanır
            m_WasGrounded = !m_Plan.drop;
            if (m_Plan.drop) { AirTime = 0.06f; m_Velocity = m_ClimbDir * 1.2f + Vector3.down * 1.5f; }
        }

        void UpdateClimb(float dt)
        {
            m_ClimbT += dt / Mathf.Max(0.1f, ClimbDuration);
            float t = Mathf.Clamp01(m_ClimbT);
            ClimbProgress = t;
            if (m_AliActive) { UpdateAliClimb(); return; }
            // önce kendini yukarı çek, kenarı geçince öne geç: duvarın içinden geçmez
            float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.7f));
            float fw = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - 0.55f) / 0.45f));
            transform.position = new Vector3(Mathf.Lerp(m_ClimbFrom.x, m_ClimbTo.x, fw), Mathf.Lerp(m_ClimbFrom.y, m_ClimbTo.y, up),
                                             Mathf.Lerp(m_ClimbFrom.z, m_ClimbTo.z, fw));
            if (t >= 1f)
            {
                SetMode(MoveMode.Normal);
                m_FallStartY = transform.position.y;
                IsGrounded = true;
                m_JumpCooldown = 0.2f;
            }
        }

        /// <summary>Işınlama (yeniden doğma, araçtan inme vb.). CharacterController çakışmasını önler.</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            bool was = m_Controller.enabled;
            m_Controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            m_Controller.enabled = was;
            m_Velocity = Vector3.zero;
            m_FallStartY = position.y;
        }

        public float HeightFor(Stance s) => s == Stance.Stand ? profile.standHeight : s == Stance.Crouch ? profile.crouchHeight : profile.proneHeight;

        // ------------------------------------------------------------ güncelleme
        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            m_JumpCooldown -= dt;

            if (Mode == MoveMode.Seated) return;

            UpdateCapsule(dt);
            switch (Mode)
            {
                case MoveMode.Normal: UpdateNormal(dt); break;
                case MoveMode.Freefall: UpdateFreefall(dt); break;
                case MoveMode.Parachute: UpdateParachute(dt); break;
                case MoveMode.Dead: UpdateDead(dt); break;
                case MoveMode.Climb: UpdateClimb(dt); break;
            }
        }

        void UpdateCapsule(float dt)
        {
            if (Mathf.Approximately(m_Controller.height, m_TargetHeight)) return;
            float h = Mathf.MoveTowards(m_Controller.height, m_TargetHeight, profile.stanceChangeSpeed * dt);
            ApplyCapsule(m_Controller, h);
        }

        float TargetSpeed(Vector3 localDir)
        {
            float s;
            IsSprinting = false;
            switch (Stance)
            {
                case Stance.Crouch:
                    // Ali (oyuncu): çömelerek de normal koşu hızında gider, KOŞ duruşu değiştirmez; bot ve öteki karakterler eskisi gibi
                    s = UsesLookYaw && !m_WalkRequest ? profile.runSpeed : profile.crouchSpeed;
                    break;
                case Stance.Prone:
                    // Ali: koşma tuşu ayağa kaldırmaz, yalnız sürünmeyi hızlandırır
                    s = profile.proneSpeed * (UsesLookYaw && m_SprintRequest && !IsAiming ? AliMovement.ProneSprintMul : 1f);
                    break;
                default:
                    bool canSprint = m_SprintRequest && !IsAiming && localDir.z > 0.6f;
                    if (canSprint) { s = profile.sprintSpeed * (m_ArmedSprint ? 0.97f : 1f); IsSprinting = true; }
                    else s = m_WalkRequest ? profile.walkSpeed : profile.runSpeed;
                    break;
            }
            if (!IsSprinting)
            {
                // yön çarpanları: yana ve geriye daha yavaş
                float side = Mathf.Abs(localDir.x);
                float back = Mathf.Max(0f, -localDir.z);
                float mul = Mathf.Lerp(1f, profile.strafeMultiplier, side);
                mul = Mathf.Lerp(mul, profile.backwardMultiplier, back);
                s *= mul;
                if (IsAiming) s *= profile.aimMultiplier;
            }
            return s;
        }

        void UpdateNormal(float dt)
        {
            GroundCheck();
            Vector3 input = m_MoveInput;
            bool look = UsesLookYaw;
            Vector3 localDir = input.sqrMagnitude <= 1e-4f ? Vector3.zero
                : look ? Quaternion.Euler(0f, -m_LookYaw, 0f) * input.normalized : transform.InverseTransformDirection(input.normalized);
            float speed = TargetSpeed(localDir) * input.magnitude;
            if (Stance == Stance.Prone && !look)
            {
                // yatarken yalnızca ileri/geri sürünme; yana giriş gövdeyi döndürür (PlayerController)
                Vector3 fwd = transform.forward;
                input = fwd * Vector3.Dot(input, fwd);
            }
            Vector3 targetH = input.sqrMagnitude > 1e-4f ? input.normalized * speed : Vector3.zero;
            Vector3 curH = new Vector3(m_Velocity.x, 0f, m_Velocity.z);
            float rate = targetH.sqrMagnitude > curH.sqrMagnitude ? profile.acceleration : profile.deceleration;
            if (!IsGrounded) rate *= profile.airControl;
            if (IsGrounded && GroundNormal.y > 0.2f)
            {
                // eğimde hızı yüzeye paralel yap (rampa çıkarken/inerken kopma olmasın)
                targetH = Vector3.ProjectOnPlane(targetH, GroundNormal);
                targetH = new Vector3(targetH.x, 0f, targetH.z).normalized * targetH.magnitude;
            }
            if (ali != null && IsGrounded)
            {
                // Ali: hız ve yön üstel yaklaşır; ani yön değişiminde köşeli dönüş ya da duraklama olmaz
                float k = targetH.sqrMagnitude >= curH.sqrMagnitude * 0.98f ? ali.accelSharpness : ali.stopSharpness;
                curH = Vector3.MoveTowards(Vector3.Lerp(curH, targetH, 1f - Mathf.Exp(-k * dt)), targetH, 0.8f * dt);
            }
            else curH = Vector3.MoveTowards(curH, targetH, rate * dt);

            if (IsGrounded)
            {
                if (m_JumpRequest && Stance == Stance.Stand)
                {
                    m_Velocity.y = Mathf.Sqrt(2f * -profile.gravity * profile.jumpHeight);
                    IsGrounded = false;
                    m_JumpCooldown = 0.35f;
                    Jumped?.Invoke();
                }
                else m_Velocity.y = Mathf.Min(m_Velocity.y, -2f); // zemine bastır
            }
            m_JumpRequest = false;
            if (!IsGrounded) m_Velocity.y = Mathf.Max(m_Velocity.y + profile.gravity * dt, -profile.maxFallSpeed);

            // çok dik eğimde kayma
            if (IsGrounded && Vector3.Angle(GroundNormal, Vector3.up) > m_Controller.slopeLimit + 2f)
            {
                Vector3 slide = Vector3.ProjectOnPlane(Vector3.down, GroundNormal).normalized * 4f;
                curH += new Vector3(slide.x, 0f, slide.z) * dt * 6f;
            }

            m_Velocity.x = curH.x; m_Velocity.z = curH.z;
            Vector3 startPos = transform.position;
            Vector3 delta = m_Velocity * dt;
            m_Controller.Move(delta);

            if (Stance == Stance.Prone && !ProneBodyClear(transform.position, transform.eulerAngles.y))
            {
                // gövde duvara girecekse hareketi geri al
                Teleport(startPos, transform.eulerAngles.y);
            }

            // merdiven/rampa inerken zemine yapış
            if (m_WasGrounded && m_Velocity.y <= 0f && m_JumpCooldown <= 0.2f && (m_Controller.collisionFlags & CollisionFlags.Below) == 0)
            {
                if (Physics.SphereCast(transform.position + Vector3.up * (m_Controller.radius + 0.05f), m_Controller.radius * 0.95f,
                        Vector3.down, out var hit, profile.groundSnapDistance + 0.05f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                {
                    m_Controller.Move(Vector3.down * Mathf.Max(0f, hit.distance - 0.05f + 0.01f));
                }
            }

            bool grounded = GroundCheck();
            HandleLanding(grounded);
            // tavana çarpınca dikey hızı kes
            if ((m_Controller.collisionFlags & CollisionFlags.Above) != 0 && m_Velocity.y > 0f) m_Velocity.y = 0f;
            // gerçek hız (duvara çarpınca animasyon da dursun)
            Vector3 real = (transform.position - startPos) / dt;
            m_Velocity.x = Mathf.Abs(real.x) < Mathf.Abs(m_Velocity.x) ? real.x : m_Velocity.x;
            m_Velocity.z = Mathf.Abs(real.z) < Mathf.Abs(m_Velocity.z) ? real.z : m_Velocity.z;
        }

        void HandleLanding(bool grounded)
        {
            if (!grounded)
            {
                AirTime += Time.deltaTime;
                if (m_WasGrounded) m_FallStartY = transform.position.y;
                m_FallStartY = Mathf.Max(m_FallStartY, transform.position.y);
            }
            else
            {
                if (!m_WasGrounded && AirTime > 0.05f)
                {
                    float h = m_FallStartY - transform.position.y;
                    Landed?.Invoke(Mathf.Max(0f, h));
                }
                AirTime = 0f;
                m_FallStartY = transform.position.y;
            }
            m_WasGrounded = grounded;
        }

        void UpdateFreefall(float dt)
        {
            Vector3 fwd = transform.forward, right = transform.right;
            float push = Vector3.Dot(m_MoveInput, fwd);
            float side = Vector3.Dot(m_MoveInput, right);
            // ileri itmek: dalış (daha hızlı düşüş + ileri süzülme); geri çekmek: frenleme
            float targetFall = push >= 0f
                ? Mathf.Lerp(profile.freefallSpeed, profile.freefallDiveSpeed, push)
                : Mathf.Lerp(profile.freefallSpeed, profile.freefallSpeed * 0.8f, -push);
            Vector3 targetH = fwd * (profile.freefallHorizontal * Mathf.Max(0f, push))
                              + right * (profile.freefallHorizontal * 0.5f * side)
                              - fwd * (profile.freefallHorizontal * 0.25f * Mathf.Max(0f, -push));
            Vector3 h = Vector3.MoveTowards(new Vector3(m_Velocity.x, 0, m_Velocity.z), targetH, 8f * dt);
            m_Velocity = new Vector3(h.x, Mathf.MoveTowards(m_Velocity.y, -targetFall, 20f * dt), h.z);
            m_Controller.Move(m_Velocity * dt);
            if (GroundCheck()) LandFromAir();
        }

        void UpdateParachute(float dt)
        {
            Vector3 fwd = Quaternion.Euler(0, m_ParachuteYaw, 0) * Vector3.forward;
            float push = Vector3.Dot(m_MoveInput, fwd);
            float side = Vector3.Dot(m_MoveInput, Quaternion.Euler(0, m_ParachuteYaw, 0) * Vector3.right);
            m_ParachuteYaw += side * profile.parachuteTurnSpeed * dt;
            transform.rotation = Quaternion.Euler(0, m_ParachuteYaw, 0);
            float fwdSpeed = push >= 0 ? Mathf.Lerp(profile.parachuteForward, profile.parachuteMaxForward, push) : Mathf.Lerp(profile.parachuteForward, 3f, -push);
            float fall = push > 0 ? Mathf.Lerp(profile.parachuteFallSpeed, profile.parachuteDiveFall, push) : Mathf.Lerp(profile.parachuteFallSpeed, profile.parachuteFallSpeed * 0.75f, -push);
            Vector3 targetH = transform.forward * fwdSpeed;
            Vector3 h = Vector3.MoveTowards(new Vector3(m_Velocity.x, 0, m_Velocity.z), targetH, 6f * dt);
            m_Velocity = new Vector3(h.x, Mathf.MoveTowards(m_Velocity.y, -fall, 25f * dt), h.z);
            m_Controller.Move(m_Velocity * dt);
            if (GroundCheck()) LandFromAir();
        }

        void LandFromAir()
        {
            float speed = -m_Velocity.y;
            Mode = MoveMode.Normal;
            m_Velocity = new Vector3(m_Velocity.x * 0.2f, -2f, m_Velocity.z * 0.2f);
            // serbest düşüşte paraşütsüz yere çarpma hesabı için eşdeğer yükseklik: v^2 / 2g
            Landed?.Invoke(speed * speed / (2f * -profile.gravity));
            m_FallStartY = transform.position.y;
            m_WasGrounded = true;
        }

        void UpdateDead(float dt)
        {
            if (!m_Controller.enabled) return;
            GroundCheck();
            m_Velocity.x = Mathf.MoveTowards(m_Velocity.x, 0, 10f * dt);
            m_Velocity.z = Mathf.MoveTowards(m_Velocity.z, 0, 10f * dt);
            m_Velocity.y = IsGrounded ? -2f : Mathf.Max(m_Velocity.y + profile.gravity * dt, -profile.maxFallSpeed);
            m_Controller.Move(m_Velocity * dt);
        }

        bool GroundCheck()
        {
            if (!m_Controller.enabled) { IsGrounded = false; return false; }
            float r = m_Controller.radius * 0.9f;
            Vector3 origin = transform.position + Vector3.up * (r + m_Controller.skinWidth + 0.05f);
            bool hit = Physics.SphereCast(origin, r, Vector3.down, out var info, 0.05f + m_Controller.skinWidth + 0.08f,
                SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            if (hit && m_Velocity.y <= 0.1f)
            {
                IsGrounded = true;
                GroundNormal = info.normal;
            }
            else
            {
                IsGrounded = (m_Controller.collisionFlags & CollisionFlags.Below) != 0 && m_Velocity.y <= 0.1f;
                GroundNormal = Vector3.up;
            }
            return IsGrounded;
        }

        bool HasHeadroom(float height)
        {
            float r = m_Controller.radius * 0.95f;
            Vector3 bottom = transform.position + Vector3.up * (r + m_Controller.skinWidth + 0.02f);
            Vector3 top = transform.position + Vector3.up * (height - r);
            int n = Physics.OverlapCapsuleNonAlloc(bottom, top, r, s_Overlap, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (s_Overlap[i] != m_Controller && !s_Overlap[i].transform.IsChildOf(transform)) return false;
            return true;
        }

        /// <summary>Yatar pozisyondaki gövde (yatay kapsül) duvara/engel içine giriyor mu?</summary>
        public bool ProneBodyClear(Vector3 pos, float yaw)
        {
            Vector3 fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float half = profile.proneBodyLength * 0.5f - 0.2f;
            const float r = 0.2f;
            Vector3 c = pos + Vector3.up * (r + 0.08f);
            int n = Physics.OverlapCapsuleNonAlloc(c + fwd * half, c - fwd * half, r, s_Overlap, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (s_Overlap[i] != m_Controller && !s_Overlap[i].transform.IsChildOf(transform)) return false;
            return true;
        }

        void OnDrawGizmosSelected()
        {
            if (profile == null || Stance != Stance.Prone) return;
            Gizmos.color = Color.yellow;
            Vector3 fwd = transform.forward * (profile.proneBodyLength * 0.5f - 0.2f);
            Vector3 c = transform.position + Vector3.up * 0.28f;
            Gizmos.DrawWireSphere(c + fwd, 0.2f);
            Gizmos.DrawWireSphere(c - fwd, 0.2f);
        }
    }
}
