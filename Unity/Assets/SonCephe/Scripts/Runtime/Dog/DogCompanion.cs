using SonCephe.Character;
using SonCephe.Core;
using UnityEngine;
using UnityEngine.AI;

namespace SonCephe.Dog
{
    public enum DogState { Follow, Wait, Sit, Alert, VehicleFollow, Lobby }

    /// <summary>
    /// Köpek yoldaş: oyuncuyu yanından takip eder, durunca yanında bekler/oturur, koşunca koşar,
    /// tehlikeye havlar, araçtayken aracı uzaktan takip eder. NavMesh varsa NavMeshAgent (merdiven ve engeller dahil),
    /// yoksa CharacterController + basit engelden kaçınma kullanır. Oyuncunun içinden geçmez.
    /// </summary>
    public class DogCompanion : MonoBehaviour
    {
        public Transform owner;
        public Animator animator;
        public AudioSource audioSource;
        public AudioClip[] barkClips;

        [Header("Takip")]
        public float sideOffset = 0.95f;
        public float backOffset = 0.7f;
        public float minOwnerDistance = 1.05f;
        public float startRunDistance = 3.5f;
        public float catchUpDistance = 9f;
        public float warpDistance = 45f;

        [Header("Hızlar (m/sn)")]
        public float walkSpeed = 1.3f;
        public float runSpeed = 4.8f;
        public float sprintSpeed = 7f;
        public float acceleration = 9f;
        public float turnSpeed = 400f;
        [Tooltip("Blend tree'deki koşu pozisyonu; üstünde animasyon hızlanır.")]
        public float runAnimSpeed = 4.5f;

        [Header("Davranış")]
        public float sitAfterSeconds = 6f;
        public Vector2 lookAroundInterval = new Vector2(7f, 14f);
        public float barkCooldown = 2.5f;

        [Header("Lobi")]
        public bool lobbyMode;

        public DogState State { get; private set; } = DogState.Follow;
        public float Speed => m_Speed;
        /// <summary>DogProcedural için: bakılacak nokta ve kuyruk sallama şiddeti (0..1).</summary>
        public Vector3 LookPoint { get; private set; }
        public bool HasLookPoint { get; private set; }
        public float Happiness { get; private set; } = 0.7f;

        NavMeshAgent m_Agent;
        CharacterController m_CC;
        CharacterMotor m_OwnerMotor;
        AnimatorParams m_P;
        Vector3 m_Velocity;
        float m_Speed, m_WaitTimer, m_LookTimer, m_BarkTimer, m_RepathTimer, m_VerticalVel;
        float m_Side = 1f;
        Vector3 m_LastOwnerPos, m_OwnerVel;
        Vector3 m_AlertPoint; float m_AlertTimer;

        void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            animator.applyRootMotion = false;
            m_P = new AnimatorParams(animator);
            m_Agent = GetComponent<NavMeshAgent>();
            m_CC = GetComponent<CharacterController>();
            if (m_Agent != null) { m_Agent.updateRotation = false; m_Agent.autoBraking = true; m_Agent.acceleration = acceleration * 2f; }
            m_LookTimer = Random.Range(lookAroundInterval.x, lookAroundInterval.y);
        }

        void Start()
        {
            SetOwner(owner);
            if (lobbyMode) State = DogState.Lobby;
            EnsureOnNavMesh();
        }

        float m_NavRetry;
        /// <summary>NavMesh ajandan sonra oluşturulduysa ajanı yeniden bağla.</summary>
        void EnsureOnNavMesh()
        {
            if (m_Agent == null || !m_Agent.enabled || m_Agent.isOnNavMesh) return;
            if (NavMesh.SamplePosition(transform.position, out var hit, 2f, NavMesh.AllAreas))
            {
                m_Agent.enabled = false;
                transform.position = hit.position;
                m_Agent.enabled = true;
            }
        }

        public void SetOwner(Transform o)
        {
            owner = o;
            m_OwnerMotor = o != null ? o.GetComponent<CharacterMotor>() : null;
            if (o != null) m_LastOwnerPos = o.position;
        }

        /// <summary>Tehlike (düşman, zombi, patlama) bildir: köpek o yöne döner ve havlar.</summary>
        public void Alert(Vector3 worldPoint, float duration = 3f)
        {
            if (lobbyMode) return;
            m_AlertPoint = worldPoint;
            m_AlertTimer = duration;
            State = DogState.Alert;
            Bark();
        }

        public void Bark()
        {
            if (m_BarkTimer > 0f) return;
            m_BarkTimer = barkCooldown;
            m_P.Trigger(SCAnim.Bark);
            if (audioSource != null && barkClips != null && barkClips.Length > 0)
                audioSource.PlayOneShot(barkClips[Random.Range(0, barkClips.Length)]);
        }

        public void SitCommand() { State = DogState.Sit; m_WaitTimer = 999f; }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            m_BarkTimer -= dt;
            m_NavRetry -= dt;
            if (m_NavRetry <= 0f) { m_NavRetry = 2f; EnsureOnNavMesh(); }
            if (owner != null)
            {
                m_OwnerVel = Vector3.Lerp(m_OwnerVel, (owner.position - m_LastOwnerPos) / dt, 1f - Mathf.Exp(-8f * dt));
                m_LastOwnerPos = owner.position;
            }

            if (State == DogState.Lobby) { UpdateLobby(dt); return; }
            if (owner == null) { Move(Vector3.zero, 0f, dt); return; }

            float ownerSpeed = new Vector2(m_OwnerVel.x, m_OwnerVel.z).magnitude;
            bool inVehicle = m_OwnerMotor != null && m_OwnerMotor.Mode == MoveMode.Seated;
            bool ownerAirborne = m_OwnerMotor != null && (m_OwnerMotor.Mode == MoveMode.Freefall || m_OwnerMotor.Mode == MoveMode.Parachute);

            Vector3 toOwner = owner.position - transform.position; toOwner.y = 0f;
            float ownerDist = toOwner.magnitude;

            // ışınlama: çok uzakta kaldıysa ve sahip durduysa yanına gel
            if (ownerDist > warpDistance && ownerSpeed < 1.5f && !ownerAirborne) { WarpNearOwner(); return; }

            if (m_AlertTimer > 0f) { m_AlertTimer -= dt; if (m_AlertTimer <= 0f && State == DogState.Alert) State = DogState.Wait; }

            if (inVehicle) State = DogState.VehicleFollow;
            else if (State == DogState.VehicleFollow) State = DogState.Follow;

            // yan seçimi: köpek hangi taraftaysa orada kalsın (önünden geçmesin)
            float sideDot = Vector3.Dot(-toOwner, owner.right);
            if (Mathf.Abs(sideDot) > 0.4f) m_Side = Mathf.Sign(sideDot);
            Vector3 slot = owner.position + owner.right * (sideOffset * m_Side) - owner.forward * backOffset;
            if (ownerSpeed > 2.5f) slot -= owner.forward * 0.8f;   // koşarken biraz geride
            Vector3 toSlot = slot - transform.position; toSlot.y = 0f;
            float slotDist = toSlot.magnitude;

            switch (State)
            {
                case DogState.VehicleFollow:
                {
                    Vector3 behind = owner.position - owner.forward * 7f;
                    float d = Vector3.Distance(transform.position, behind);
                    float spd = d > 6f ? sprintSpeed : Mathf.Min(runSpeed, ownerSpeed + d);
                    Navigate(behind, spd, dt);
                    HasLookPoint = true; LookPoint = owner.position + Vector3.up;
                    Happiness = 0.3f;
                    break;
                }
                case DogState.Alert:
                {
                    Move(Vector3.zero, 0f, dt);
                    Face(m_AlertPoint - transform.position, dt);
                    HasLookPoint = true; LookPoint = m_AlertPoint;
                    Happiness = 0.1f;
                    if (m_BarkTimer <= 0f && Random.value < dt * 0.8f) Bark();
                    break;
                }
                default:
                {
                    bool ownerMoving = ownerSpeed > 0.35f;
                    if (ownerMoving || slotDist > 1.6f)
                    {
                        if (State == DogState.Sit) m_P.Bool(SCAnim.Sit, false);
                        State = DogState.Follow;
                        m_WaitTimer = 0f;
                        float spd;
                        if (slotDist > catchUpDistance) spd = sprintSpeed;
                        else if (slotDist > startRunDistance || ownerSpeed > 3f) spd = Mathf.Clamp(ownerSpeed + slotDist * 0.6f, runSpeed * 0.8f, sprintSpeed);
                        else spd = Mathf.Clamp(ownerSpeed + slotDist * 0.9f, 0.4f, Mathf.Max(walkSpeed, ownerSpeed * 1.15f));
                        Navigate(slot, spd, dt);
                        HasLookPoint = false;
                        Happiness = ownerSpeed > 3f ? 0.35f : 0.6f;
                    }
                    else
                    {
                        if (State == DogState.Follow) State = DogState.Wait;
                        Move(Vector3.zero, 0f, dt);
                        Face(toOwner.sqrMagnitude > 0.01f ? Vector3.Lerp(owner.forward, toOwner.normalized, 0.4f) : owner.forward, dt);
                        m_WaitTimer += dt;
                        if (State == DogState.Wait && m_WaitTimer > sitAfterSeconds) { State = DogState.Sit; m_P.Bool(SCAnim.Sit, true); }
                        m_LookTimer -= dt;
                        if (m_LookTimer <= 0f)
                        {
                            m_LookTimer = Random.Range(lookAroundInterval.x, lookAroundInterval.y);
                            if (State != DogState.Sit) m_P.Trigger(SCAnim.LookAround);
                        }
                        HasLookPoint = true;
                        LookPoint = owner.position + Vector3.up * 1.5f;
                        Happiness = 0.9f;
                    }
                    break;
                }
            }
            KeepOutOfOwner();
            UpdateAnimator(dt);
        }

        void UpdateLobby(float dt)
        {
            m_Speed = 0f;
            m_WaitTimer += dt;
            if (m_WaitTimer > sitAfterSeconds && m_WaitTimer < sitAfterSeconds + 0.1f) m_P.Bool(SCAnim.Sit, true);
            if (m_WaitTimer > sitAfterSeconds * 4f) { m_P.Bool(SCAnim.Sit, false); m_WaitTimer = 0f; }
            m_LookTimer -= dt;
            if (m_LookTimer <= 0f)
            {
                m_LookTimer = Random.Range(lookAroundInterval.x, lookAroundInterval.y);
                if (Random.value < 0.25f) Bark(); else m_P.Trigger(SCAnim.LookAround);
            }
            var cam = Camera.main;
            HasLookPoint = cam != null && Random.value > 0f;
            if (cam != null) LookPoint = cam.transform.position;
            Happiness = 0.85f;
            UpdateAnimator(dt);
        }

        void Navigate(Vector3 dest, float speed, float dt)
        {
            if (m_Agent != null && m_Agent.enabled && m_Agent.isOnNavMesh)
            {
                m_RepathTimer -= dt;
                if (m_RepathTimer <= 0f) { m_Agent.SetDestination(dest); m_RepathTimer = 0.2f; }
                m_Agent.speed = speed;
                m_Agent.stoppingDistance = 0.25f;
                Vector3 v = m_Agent.velocity; v.y = 0f;
                m_Speed = v.magnitude;
                if (m_Speed > 0.1f) Face(v, dt);
                else if (m_Agent.hasPath) Face(m_Agent.steeringTarget - transform.position, dt);
                return;
            }
            Vector3 to = dest - transform.position; to.y = 0f;
            float d = to.magnitude;
            Vector3 dir = d > 0.05f ? to / d : Vector3.zero;
            dir = Avoid(dir);
            float target = d < 0.3f ? 0f : Mathf.Min(speed, d * 3f);
            Move(dir, target, dt);
            if (m_Speed > 0.1f) Face(m_Velocity, dt);
        }

        Vector3 Avoid(Vector3 dir)
        {
            if (dir == Vector3.zero) return dir;
            Vector3 o = transform.position + Vector3.up * 0.35f;
            int mask = SCLayers.EnvironmentMask;
            if (!Physics.SphereCast(o, 0.18f, dir, out _, 1.2f, mask, QueryTriggerInteraction.Ignore)) return dir;
            for (int a = 30; a <= 120; a += 30)
                foreach (int s in new[] { 1, -1 })
                {
                    Vector3 d2 = Quaternion.Euler(0f, a * s, 0f) * dir;
                    if (!Physics.SphereCast(o, 0.18f, d2, out _, 1.2f, mask, QueryTriggerInteraction.Ignore)) return d2;
                }
            return Vector3.zero;
        }

        void Move(Vector3 dir, float speed, float dt)
        {
            if (m_Agent != null && m_Agent.enabled && m_Agent.isOnNavMesh)
            {
                if (speed <= 0f && m_Agent.hasPath) m_Agent.ResetPath();
                m_Speed = Mathf.MoveTowards(m_Speed, m_Agent.velocity.magnitude, acceleration * dt);
                return;
            }
            Vector3 targetV = dir * speed;
            m_Velocity = Vector3.MoveTowards(m_Velocity, targetV, acceleration * dt);
            m_Speed = m_Velocity.magnitude;
            if (m_CC != null && m_CC.enabled)
            {
                m_VerticalVel = m_CC.isGrounded ? -2f : m_VerticalVel - 19.6f * dt;
                m_CC.Move((m_Velocity + Vector3.up * m_VerticalVel) * dt);
            }
            else transform.position += m_Velocity * dt;
        }

        void Face(Vector3 dir, float dt)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-4f) return;
            Quaternion q = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, q, turnSpeed * dt);
        }

        void KeepOutOfOwner()
        {
            Vector3 d = transform.position - owner.position; d.y = 0f;
            float m = d.magnitude;
            if (m >= minOwnerDistance * 0.85f || m < 1e-3f) return;
            Vector3 push = d / m * (minOwnerDistance * 0.85f - m);
            if (m_Agent != null && m_Agent.enabled && m_Agent.isOnNavMesh) m_Agent.Move(push);
            else if (m_CC != null && m_CC.enabled) m_CC.Move(push);
            else transform.position += push;
        }

        void WarpNearOwner()
        {
            Vector3 p = owner.position - owner.forward * 1.5f + owner.right * sideOffset;
            if (NavMesh.SamplePosition(p, out var hit, 4f, NavMesh.AllAreas)) p = hit.position;
            if (m_Agent != null && m_Agent.enabled) m_Agent.Warp(p);
            else
            {
                bool cc = m_CC != null && m_CC.enabled;
                if (cc) m_CC.enabled = false;
                transform.position = p;
                if (cc) m_CC.enabled = true;
            }
            m_Velocity = Vector3.zero;
        }

        void UpdateAnimator(float dt)
        {
            m_P.Float(SCAnim.Speed, m_Speed, 0.12f, dt);
            animator.speed = m_Speed > runAnimSpeed ? Mathf.Clamp(m_Speed / runAnimSpeed, 1f, 1.6f) : 1f;
        }
    }
}
