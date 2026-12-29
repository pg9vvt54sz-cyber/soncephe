using System;
using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Match;
using SonCephe.Performance;
using SonCephe.Throwables;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>
    /// Bütün araçların ortak temeli: VehicleSpec'ten kurulum, can (IDamageable), yakıt, hasar dumanı/ateşi, patlama ve enkaz,
    /// koltuklar (bin/in/koltuk değiştir), oturan karakterin koltuğa oturtulması, yayaya çarpma ve çarpışma hasarı, motor sesi.
    /// Sürüş fiziği alt sınıflarda (WheeledVehicle, HelicopterVehicle, AirplaneVehicle).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public abstract class Vehicle : MonoBehaviour, IDamageable
    {
        /// <summary>Sahnedeki bütün araçlar (yakındaki aracı bulmak için).</summary>
        public static readonly List<Vehicle> All = new List<Vehicle>();
        /// <summary>Bir araç patlayıp enkaza dönüştüğünde.</summary>
        public static event Action<Vehicle> Wrecked;

        [Header("Tanım")]
        public VehicleSpec spec = new VehicleSpec();
        [Tooltip("Doluysa Awake'te spec bu JSON'dan okunur.")] public TextAsset specJson;
        [Tooltip("Görsel model kökü (tekerlek/pervane/kule nesneleri bunun altında aranır).")] public Transform modelRoot;
        [Tooltip("Varsa enkaz modeli (<Ad>_Enkaz). Yoksa gövde yanmış koyu malzemeyle gösterilir.")] public GameObject wreckModel;
        [Range(0f, 1f)] public float startFuelMin = 0.35f;
        [Range(0f, 1f)] public float startFuelMax = 0.9f;

        [Header("Patlama")]
        public float explosionRadius = 9f;
        public float explosionDamage = 140f;
        [Tooltip("Patlamada içindekilere verilen ham hasar (zırh azaltır).")] public float occupantExplosionDamage = 160f;
        public float wreckFireSeconds = 25f;

        [Header("Ses (ZIP'te ses dosyası yok — klip eklendiğinde çalar)")]
        public AudioClip engineClip;
        public AudioClip crashClip;
        public AudioClip explosionClip;

        // ------------------------------------------------------------ durum
        public float Health { get; private set; }
        public float MaxHealth => Mathf.Max(1f, spec.maxHealth);
        public float Fuel { get; private set; }
        public float FuelCapacity => Mathf.Max(0.01f, spec.fuelCapacity);
        public bool IsWrecked { get; private set; }
        public bool IsAlive => !IsWrecked;
        public VehicleCondition Condition => VehicleMath.Condition(Health, MaxHealth);
        public bool EngineOn { get; protected set; }
        public Rigidbody Body { get; private set; }
        public Vector3 Velocity => Body != null ? RbCompat.Velocity(Body) : Vector3.zero;
        public float SpeedMs => Velocity.magnitude;
        public float SpeedKmh => VehicleMath.MsToKmh(SpeedMs);
        public float ForwardSpeedMs => Vector3.Dot(Velocity, transform.forward);
        public float MaxSpeedMs => VehicleMath.KmhToMs(Mathf.Max(1f, spec.maxSpeedKmh));
        /// <summary>Motor devri / rotor hızı 0..1 (ses ve gösterge).</summary>
        public float Rpm01 { get; protected set; }
        /// <summary>Yerden yükseklik (m), 0.2 sn'de bir ölçülür.</summary>
        public float Altitude { get; private set; }
        public bool IsAircraft => VehicleMath.IsAircraft(spec.kind);
        public GameObject LastInstigator { get; private set; }
        public string LastMessage { get; protected set; }
        public SeatTable<CharacterMotor> Seats { get; private set; }
        public int SeatCount => Seats != null ? Seats.Count : 0;
        public CharacterMotor Driver => Seats != null ? Seats.Driver : null;
        public VehicleWeapon Weapon { get; private set; }
        /// <summary>Devrik (tekerlekli araç ters/yan yatmış): yavaşken etkileşimle düzeltilebilir.</summary>
        public virtual bool IsFlipped => false;
        public bool CanFlipUpright => IsFlipped && !IsWrecked && SpeedMs < 2f;

        public event Action OccupantsChanged;
        public event Action<float, float> HealthChanged;

        // ------------------------------------------------------------ iç
        sealed class Occupant
        {
            public CharacterMotor motor;
            public CharacterAnimatorDriver anim;
            public Transform hips;
            public IDamageable damageable;
            public CharacterHealth health;
            public WeaponHolder weapons;
            public MatchParticipant participant;
            public int seat;
            public int savedSlot = -1;
            public readonly List<Behaviour> disabled = new List<Behaviour>();
        }

        readonly Dictionary<CharacterMotor, Occupant> m_Occ = new Dictionary<CharacterMotor, Occupant>();
        readonly List<Occupant> m_OccList = new List<Occupant>();
        Transform[] m_SeatPoints = new Transform[0];
        VehicleInput m_Input;
        float m_InputTime = -10f;
        Vector3 m_LastPos;
        Vector3 m_Inertia; Quaternion m_InertiaRot; bool m_InertiaSaved;
        float m_AltTimer, m_CrashCooldown, m_WreckTime = -1f;
        int m_HitTick;
        ParticleSystem m_Smoke, m_Fire;
        AudioSource m_Audio;
        readonly Dictionary<IDamageable, float> m_HitCooldown = new Dictionary<IDamageable, float>();
        static readonly Collider[] s_Overlap = new Collider[16];
        static readonly List<IDamageable> s_Expired = new List<IDamageable>();
        static int s_PedMask = int.MinValue;

        // ------------------------------------------------------------ yaşam döngüsü
        protected virtual void Awake()
        {
            if (specJson != null)
            {
                var s = VehicleSpec.FromJson(specJson.text);
                if (s != null) spec = s;
            }
            if (spec == null) spec = new VehicleSpec();
            if (modelRoot == null) modelRoot = transform.Find("Model");
            Body = GetComponent<Rigidbody>();
            Body.mass = Mathf.Max(50f, spec.mass);
            Body.interpolation = RigidbodyInterpolation.Interpolate;
            Body.collisionDetectionMode = IsAircraft ? CollisionDetectionMode.ContinuousDynamic : CollisionDetectionMode.Continuous;
            Health = MaxHealth;
            Fuel = FuelCapacity * UnityEngine.Random.Range(Mathf.Min(startFuelMin, startFuelMax), Mathf.Max(startFuelMin, startFuelMax));

            var roles = new List<SeatRole>();
            foreach (var st in spec.seats) roles.Add(st.role);
            Seats = new SeatTable<CharacterMotor>(roles);
            var seatRoot = new GameObject("Koltuklar").transform;
            seatRoot.SetParent(transform, false);
            m_SeatPoints = new Transform[spec.seats.Count];
            for (int i = 0; i < spec.seats.Count; i++)
            {
                var t = new GameObject("Koltuk_" + i).transform;
                t.SetParent(seatRoot, false);
                t.localPosition = spec.seats[i].pos;
                t.localRotation = Quaternion.Euler(0f, spec.seats[i].yaw, 0f);
                m_SeatPoints[i] = t;
            }
            Weapon = GetComponent<VehicleWeapon>();
            if (Weapon != null) Weapon.vehicle = this;

            m_Audio = gameObject.AddComponent<AudioSource>();
            m_Audio.spatialBlend = 1f; m_Audio.loop = true; m_Audio.playOnAwake = false;
            m_Audio.minDistance = 6f; m_Audio.maxDistance = 140f; m_Audio.rolloffMode = AudioRolloffMode.Linear;
            if (wreckModel != null) wreckModel.SetActive(false);
            m_LastPos = transform.position;
        }

        protected virtual void Start()
        {
            ApplyMassProperties();
        }

        protected virtual void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        protected virtual void OnDisable() { All.Remove(this); }

        /// <summary>Kütle merkezi ve eylemsizlik: oturan karakterlerin tetik kutuları hesaba girmesin diye ilk değer saklanır.</summary>
        protected void ApplyMassProperties()
        {
            if (Body == null) return;
            if (!m_InertiaSaved)
            {
                Body.ResetCenterOfMass();
                Body.ResetInertiaTensor();
                m_Inertia = Body.inertiaTensor;
                m_InertiaRot = Body.inertiaTensorRotation;
                m_InertiaSaved = m_Inertia.sqrMagnitude > 1e-6f;
            }
            Body.centerOfMass = spec.centerOfMass;
            if (m_InertiaSaved) { Body.inertiaTensor = m_Inertia; Body.inertiaTensorRotation = m_InertiaRot; }
        }

        // ------------------------------------------------------------ sürüş girişi
        /// <summary>Sürücü (oyuncu/bot) her kare çağırır. 0.25 sn gelmezse araç boşta kabul edilir.</summary>
        public void SetDriverInput(in VehicleInput input)
        {
            m_Input = input;
            m_InputTime = Time.time;
        }

        protected VehicleInput CurrentInput()
        {
            if (Driver == null || !EngineOn || Time.time - m_InputTime > 0.25f) return default;
            return m_Input;
        }

        protected bool HasDriverInput => Driver != null && Time.time - m_InputTime <= 0.25f;
        public VehicleInput LastInput => m_Input;

        /// <summary>Alt sınıfın fizik adımı.</summary>
        protected abstract void Simulate(in VehicleInput input, float dt);
        /// <summary>Tekerlek, pervane görselleri (her kare).</summary>
        protected virtual void UpdateVisuals(float dt) { }
        /// <summary>Motorun çalışma koşulu (helikopterde rotor dönüşü ayrıca yönetilir).</summary>
        protected virtual bool WantsEngine => Driver != null && Fuel > 0f && !IsWrecked;

        protected virtual void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            bool busy = Seats.OccupiedCount > 0 || EngineOn || Rpm01 > 0.01f || !Body.IsSleeping();
            if (!busy) return;
            EngineOn = WantsEngine;
            Simulate(CurrentInput(), dt);

            // yakıt: gidilen yol + rölanti
            Vector3 p = transform.position;
            if (EngineOn)
            {
                float mul = m_Input.boost && HasDriverInput ? 1.5f : 1f;
                Fuel -= VehicleMath.FuelForDistance((p - m_LastPos).magnitude, spec.fuelPerKm * mul) + VehicleMath.IdleFuelPerSecond(spec.kind, spec.fuelPerKm) * dt;
                if (Fuel <= 0f) { Fuel = 0f; LastMessage = "Yakıt bitti"; }
            }
            m_LastPos = p;

            if (!IsWrecked && (++m_HitTick & 1) == 0 && SpeedMs > VehicleMath.PedestrianSafeSpeed) CheckPedestrianHits();
        }

        protected virtual void Update()
        {
            float dt = Time.deltaTime;
            m_CrashCooldown -= dt;

            // yanan araç kendiliğinden can kaybeder (içindekilere inme fırsatı verir, sonra patlar)
            if (!IsWrecked && Condition == VehicleCondition.Burning)
            {
                ApplyRaw(MaxHealth * VehicleMath.BurnPerSecond * dt, DamageType.Fire, null, transform.position, Vector3.up, "Yangin", false);
            }

            // ölü yolcular araçtan düşer
            for (int i = m_OccList.Count - 1; i >= 0; i--)
            {
                var o = m_OccList[i];
                if (o.motor == null) { RemoveOccupantRecord(o); continue; }
                if (o.motor.Mode == MoveMode.Dead || (o.damageable != null && !o.damageable.IsAlive)) Exit(o.motor, true);
            }

            m_AltTimer -= dt;
            // park hâlinde uyuyan araçta yükseklik değişmez: uzun ışın atılmaz
            if (m_AltTimer <= 0f && (!m_AltKnown || Seats.OccupiedCount > 0 || !Body.IsSleeping())) { m_AltTimer = 0.2f; m_AltKnown = true; MeasureAltitude(); }

            if (Seats.OccupiedCount > 0 || Rpm01 > 0.01f || !Body.IsSleeping()) Visuals(dt);
            UpdateDamageFx();
            UpdateAudio();
        }

        float m_VisualDt; bool m_VisualSkip;
        /// <summary>Uzak araçta (tekerlek bir iki piksel) görseller iki karede bir işlenir; atlanan süre sonrakine eklenir. Fizik, konum ve sürüş her karedekiyle aynıdır.</summary>
        void Visuals(float dt)
        {
            m_VisualDt += dt;
            float far = PerfState.VehicleVisualDistance * PerfState.Zoom;
            m_VisualSkip = !m_VisualSkip && PerfState.Mobile && far < 1e6f && (transform.position - PerfState.Eye).sqrMagnitude > far * far;
            if (m_VisualSkip) return;
            UpdateVisuals(m_VisualDt); m_VisualDt = 0f;
        }

        /// <summary>Motor sesi duyulur mu: azami uzaklığın dışında ses zaten sıfırdır, çözümü durdurulur.</summary>
        bool EngineAudible() { if (!PerfState.Mobile) return true; float r = m_Audio.maxDistance + 15f; return (transform.position - PerfState.Eye).sqrMagnitude < r * r; }

        protected virtual void LateUpdate()
        {
            // oturan karakterin kalçası koltuk noktasına otursun (oturma klibi ne olursa olsun)
            float k = 1f - Mathf.Exp(-20f * Time.deltaTime);
            for (int i = 0; i < m_OccList.Count; i++)
            {
                var o = m_OccList[i];
                if (o.hips == null || o.motor == null) continue;
                Transform seat = m_SeatPoints[o.seat];
                Vector3 err = seat.InverseTransformVector(seat.position - o.hips.position);
                Vector3 lp = o.motor.transform.localPosition + err * k;
                o.motor.transform.localPosition = Vector3.ClampMagnitude(lp, 1.2f);
            }
        }

        bool m_AltKnown;
        void MeasureAltitude()
        {
            int mask = SCLayers.EnvironmentMask & ~(1 << gameObject.layer);
            Vector3 o = transform.position + Vector3.up * 0.5f;
            Altitude = Physics.Raycast(o, Vector3.down, out var h, 3000f, mask, QueryTriggerInteraction.Ignore) ? Mathf.Max(0f, h.distance - 0.5f) : 3000f;
        }

        // ------------------------------------------------------------ koltuklar
        public Transform SeatPoint(int i) => i >= 0 && i < m_SeatPoints.Length ? m_SeatPoints[i] : null;
        public SeatRole SeatRoleOf(int i) => spec.seats[i].role;
        public bool Contains(CharacterMotor m) => m != null && m_Occ.ContainsKey(m);
        public int SeatOf(CharacterMotor m) => Seats.IndexOf(m);
        public CharacterMotor OccupantAt(int seat) => Seats[seat];

        public static string RoleName(SeatRole r) => r == SeatRole.Driver ? "Sürücü" : r == SeatRole.Gunner ? "Nişancı" : "Yolcu";

        /// <summary>Koltukta oturan kişinin görünen adı (boşsa "boş").</summary>
        public string OccupantName(int seat)
        {
            var m = Seats[seat];
            if (m == null) return "boş";
            var p = m.GetComponent<MatchParticipant>();
            return p != null && !string.IsNullOrEmpty(p.displayName) ? p.displayName : m.gameObject.name;
        }

        public virtual bool CanEnter(CharacterMotor m, out string reason)
        {
            reason = null;
            if (m == null) { reason = "Binilemez"; return false; }
            if (IsWrecked) { reason = "Araç kullanılamaz"; return false; }
            if (Contains(m)) { reason = "Zaten araçtasın"; return false; }
            if (m.Mode != MoveMode.Normal) { reason = "Şu an binilemez"; return false; }
            var dmg = m.GetComponent<IDamageable>();
            if (dmg != null && !dmg.IsAlive) { reason = "Binilemez"; return false; }
            if (IsFlipped) { reason = "Araç devrik"; return false; }
            if (SpeedMs > 4f) { reason = "Araç hareket halinde"; return false; }
            if (Seats.FirstFree(true) < 0) { reason = "Araç dolu"; return false; }
            var me = m.GetComponent<MatchParticipant>();
            if (me != null)
            {
                for (int i = 0; i < m_OccList.Count; i++)
                {
                    var p = m_OccList[i].participant;
                    if (p != null && p.team != me.team && (m_OccList[i].damageable == null || m_OccList[i].damageable.IsAlive))
                    { reason = "Araçta düşman var"; return false; }
                }
            }
            return true;
        }

        /// <summary>Karakteri araca bindirir. seat &lt; 0: sürücü boşsa sürücü, değilse ilk boş koltuk.</summary>
        public bool Enter(CharacterMotor m, int seat = -1)
        {
            if (!CanEnter(m, out var reason)) { LastMessage = reason; return false; }
            if (seat < 0) seat = Seats.FirstFree(true);
            if (!Seats.IsFree(seat)) { LastMessage = "Koltuk dolu"; return false; }
            if (!Seats.Assign(m, seat)) return false;

            var o = new Occupant
            {
                motor = m, seat = seat,
                anim = m.GetComponent<CharacterAnimatorDriver>(),
                damageable = m.GetComponent<IDamageable>(),
                health = m.GetComponent<CharacterHealth>(),
                weapons = m.GetComponent<WeaponHolder>(),
                participant = m.GetComponent<MatchParticipant>(),
            };
            var animator = o.anim != null && o.anim.animator != null ? o.anim.animator : m.GetComponentInChildren<Animator>();
            if (animator != null && animator.isHuman) o.hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            m_Occ[m] = o;
            m_OccList.Add(o);

            if (o.weapons != null) { o.savedSlot = o.weapons.CurrentSlotIndex; o.weapons.EquipImmediate(-1); }
            m.SetMode(MoveMode.Seated);
            DisableWhileSeated(o);
            m.transform.SetParent(m_SeatPoints[seat], false);
            m.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            m.transform.localRotation = Quaternion.identity;
            ApplySeatPose(o);
            ApplyMassProperties();
            if (Body.IsSleeping()) Body.WakeUp();
            LastMessage = null;
            OccupantsChanged?.Invoke();
            return true;
        }

        /// <summary>Başka boş koltuğa geçer.</summary>
        public bool SwitchSeat(CharacterMotor m, int seat)
        {
            if (!m_Occ.TryGetValue(m, out var o)) return false;
            if (seat < 0 || seat >= Seats.Count) return false;
            if (!Seats.IsFree(seat)) { LastMessage = "Koltuk dolu"; return false; }
            if (!Seats.Move(m, seat)) return false;
            o.seat = seat;
            m.transform.SetParent(m_SeatPoints[seat], false);
            m.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            m.transform.localRotation = Quaternion.identity;
            ApplySeatPose(o);
            OccupantsChanged?.Invoke();
            return true;
        }

        /// <summary>Araçtan indirir. force: çıkış kapalıysa aracın üstüne bırakır (patlama, ölüm).</summary>
        public bool Exit(CharacterMotor m, bool force = false)
        {
            if (m == null || !m_Occ.TryGetValue(m, out var o)) return false;
            bool found = FindExit(o.seat, out Vector3 pos, out bool airborne);
            if (!found && !force) { LastMessage = "Çıkış kapalı"; return false; }

            float speedKmh = SpeedKmh;
            bool dead = m.Mode == MoveMode.Dead || (o.damageable != null && !o.damageable.IsAlive);
            float yaw = transform.eulerAngles.y + spec.seats[o.seat].yaw;
            m.transform.SetParent(null, true);
            RestoreDisabled(o);
            Seats.Release(m);
            RemoveOccupantRecord(o);

            if (dead)
            {
                if (m.Controller != null) m.Controller.enabled = true;
                m.Teleport(pos, yaw);
            }
            else
            {
                // yüksekten inen (helikopter/uçak) serbest düşüşe geçer; paraşüt sistemi devralır
                m.SetMode(airborne ? MoveMode.Freefall : MoveMode.Normal);
                m.Teleport(pos, yaw);
                if (o.weapons != null && o.savedSlot >= 0) o.weapons.EquipImmediate(o.savedSlot);
                float exitDmg = airborne ? 0f : VehicleMath.ExitDamage(speedKmh);
                if (exitDmg > 0f && o.damageable != null)
                    o.damageable.ApplyDamage(new DamageInfo { amount = exitDmg, type = DamageType.Fall, zone = HitZone.Body, point = pos, direction = Vector3.down, weaponId = "AractanAtlama" });
            }
            ApplyMassProperties();
            LastMessage = null;
            OccupantsChanged?.Invoke();
            return true;
        }

        void RemoveOccupantRecord(Occupant o)
        {
            m_OccList.Remove(o);
            if (o.motor != null) m_Occ.Remove(o.motor);
            else
            {
                // yok edilmiş karakter: anahtarı bul ve temizle
                CharacterMotor dead = null;
                foreach (var kv in m_Occ) if (kv.Value == o) { dead = kv.Key; break; }
                if (!ReferenceEquals(dead, null)) m_Occ.Remove(dead);
                for (int i = 0; i < Seats.Count; i++) if (Seats[i] == null && !Seats.IsFree(i)) Seats.Release(Seats[i]);
            }
        }

        void ApplySeatPose(Occupant o)
        {
            if (o.anim != null) o.anim.seat = spec.seats[o.seat].role == SeatRole.Driver ? 0 : 1;
        }

        void DisableWhileSeated(Occupant o)
        {
            // araçtayken yerden eşya alma, kapı açma, bomba atma ve yol bulma kapalı (F araçtan iner)
            foreach (var b in o.motor.GetComponents<Behaviour>())
            {
                if (b == null || !b.enabled) continue;
                if (b is Items.ItemPickup || b is Map.DoorInteractor || b is ThrowController || b is UnityEngine.AI.NavMeshAgent)
                {
                    b.enabled = false;
                    o.disabled.Add(b);
                }
            }
        }

        void RestoreDisabled(Occupant o)
        {
            foreach (var b in o.disabled) if (b != null) b.enabled = true;
            o.disabled.Clear();
        }

        /// <summary>İniş noktası: tanımlı çıkış, karşı taraf, arka, ön, son olarak aracın üstü. Engel ve zemin kontrolü yapılır.</summary>
        bool FindExit(int seat, out Vector3 pos, out bool airborne)
        {
            Vector3 e = spec.seats[seat].exit;
            float hz = Mathf.Max(1f, spec.size.z * 0.5f + 1.2f);
            var cands = new[]
            {
                e, new Vector3(-e.x, e.y, e.z), new Vector3(0f, 0f, -hz), new Vector3(0f, 0f, hz),
                new Vector3(0f, Mathf.Max(1f, spec.size.y) + 0.05f, 0f),
            };
            int env = SCLayers.EnvironmentMask;
            airborne = false;
            for (int i = 0; i < cands.Length; i++)
            {
                bool top = i == cands.Length - 1;
                Vector3 w = transform.TransformPoint(cands[i]);
                if (!top) w.y = transform.position.y + 0.1f;   // yan çıkışlar aracın taban yüksekliğinden
                Vector3 p = w;
                if (Physics.Raycast(w + Vector3.up * 2f, Vector3.down, out var h, 6f, env, QueryTriggerInteraction.Ignore))
                {
                    if (!top && h.collider.transform.IsChildOf(transform)) continue;   // kanat/gövde üstüne değil
                    p = h.point + Vector3.up * 0.05f;
                }
                else if (Altitude > 6f)
                {
                    airborne = Altitude > 25f;
                    if (!top) { pos = w; return true; }   // havada: kapıdan boşluğa
                }
                if (Physics.CheckCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.5f, 0.3f, env, QueryTriggerInteraction.Ignore)) continue;
                pos = p;
                return true;
            }
            pos = transform.TransformPoint(cands[cands.Length - 1]);
            return false;
        }

        // ------------------------------------------------------------ yakıt / düzeltme
        public void Refuel(float liters)
        {
            if (IsWrecked || liters <= 0f) return;
            Fuel = Mathf.Min(FuelCapacity, Fuel + liters);
        }

        /// <summary>Devrik aracı yeniden tekerlekleri üstüne oturtur.</summary>
        public bool FlipUpright()
        {
            if (!CanFlipUpright) return false;
            float yaw = transform.eulerAngles.y;
            Body.position = Body.position + Vector3.up * 1.2f;
            Body.rotation = Quaternion.Euler(0f, yaw, 0f);
            RbCompat.SetVelocity(Body, Vector3.zero);
            Body.angularVelocity = Vector3.zero;
            return true;
        }

        // ------------------------------------------------------------ hasar
        public float ApplyDamage(in DamageInfo d)
        {
            if (IsWrecked || d.amount <= 0f) return 0f;
            if (d.type == DamageType.Explosion) DamageOccupants(d, 0.6f, 0.15f, DamageType.Explosion);
            return ApplyRaw(d.amount * VehicleMath.DamageMultiplier(spec.kind, d.type), d.type, d.instigator, d.point, d.direction, d.weaponId, true);
        }

        float ApplyRaw(float amount, DamageType type, GameObject instigator, Vector3 point, Vector3 dir, string weaponId, bool notify)
        {
            if (IsWrecked || amount <= 0f) return 0f;
            float before = Health;
            Health = Mathf.Max(0f, Health - amount);
            if (instigator != null) LastInstigator = instigator;
            HealthChanged?.Invoke(Health, MaxHealth);
            if (Health <= 0f) Wreck(instigator != null ? instigator : LastInstigator, weaponId);
            return before - Health;
        }

        void DamageOccupants(in DamageInfo d, float exposedShare, float coveredShare, DamageType type)
        {
            for (int i = m_OccList.Count - 1; i >= 0; i--)
            {
                var o = m_OccList[i];
                if (o.damageable == null || !o.damageable.IsAlive) continue;
                float share = spec.seats[o.seat].exposed ? exposedShare : coveredShare;
                if (share <= 0f) continue;
                o.damageable.ApplyDamage(new DamageInfo
                {
                    amount = d.amount * share, type = type, zone = HitZone.Body, point = o.motor.transform.position + Vector3.up,
                    direction = d.direction, instigator = d.instigator, weaponId = d.weaponId,
                });
            }
        }

        void OnCollisionEnter(Collision c)
        {
            if (IsWrecked || m_CrashCooldown > 0f || c.contactCount == 0) return;
            int l = c.collider != null ? c.collider.gameObject.layer : 0;
            if (((1 << l) & PedestrianMask) != 0) return;   // yayalar ayrıca işlenir
            var ct = c.GetContact(0);
            float impact = Mathf.Abs(Vector3.Dot(c.relativeVelocity, ct.normal));
            float dmg = VehicleMath.CollisionDamage(impact);
            if (dmg <= 0f) return;
            m_CrashCooldown = 0.35f;
            if (crashClip != null) Performance.ObjectPoolManager.PlaySound(crashClip, ct.point, Mathf.Clamp01(impact / 20f));
            var info = new DamageInfo { amount = dmg, type = DamageType.Vehicle, point = ct.point, direction = -c.relativeVelocity.normalized, weaponId = "Carpisma" };
            DamageOccupants(info, VehicleMath.OccupantCrashShare, VehicleMath.OccupantCrashShare, DamageType.Vehicle);
            ApplyRaw(dmg, DamageType.Vehicle, null, ct.point, info.direction, "Carpisma", true);
            // karşı taraf da araçsa o da kendi OnCollisionEnter'ında hasar alır
        }

        static int PedestrianMask
        {
            get
            {
                if (s_PedMask != int.MinValue) return s_PedMask;
                int m = 0;
                foreach (var n in new[] { SCLayers.Player, SCLayers.Character, SCLayers.Companion })
                {
                    int l = LayerMask.NameToLayer(n);
                    if (l >= 0) m |= 1 << l;
                }
                s_PedMask = m;
                return m;
            }
        }

        /// <summary>Hareket eden araç önündeki/yanındaki yayalara (oyuncu, bot, zombi, köpek) hızına göre hasar verir.</summary>
        void CheckPedestrianHits()
        {
            Vector3 half = new Vector3(Mathf.Max(0.5f, spec.size.x * 0.5f) + 0.3f, Mathf.Max(0.5f, spec.size.y * 0.5f), Mathf.Max(0.5f, spec.size.z * 0.5f) + 0.5f);
            Vector3 center = transform.TransformPoint(new Vector3(0f, half.y, 0f));
            int n = Physics.OverlapBoxNonAlloc(center, half, s_Overlap, transform.rotation, PedestrianMask, QueryTriggerInteraction.Ignore);
            float now = Time.time;
            Vector3 vel = Velocity;
            GameObject driverGo = Driver != null ? Driver.gameObject : null;
            for (int i = 0; i < n; i++)
            {
                var c = s_Overlap[i];
                if (c == null || c.transform.IsChildOf(transform)) continue;
                var dmg = CombatEvents.FindDamageable(c);
                if (dmg == null || !dmg.IsAlive) continue;
                if (m_HitCooldown.TryGetValue(dmg, out float until) && now < until) continue;
                Vector3 to = c.bounds.center - transform.position; to.y = 0f;
                if (to.sqrMagnitude < 1e-4f) continue;
                float toward = Vector3.Dot(vel, to.normalized);
                float amount = VehicleMath.PedestrianDamage(toward);
                if (amount <= 0f) continue;
                m_HitCooldown[dmg] = now + 1f;
                dmg.ApplyDamage(new DamageInfo
                {
                    amount = amount, type = DamageType.Vehicle, zone = HitZone.Body, point = c.bounds.center,
                    direction = vel.normalized, instigator = driverGo != null ? driverGo : gameObject, weaponId = spec.id,
                });
            }
            if (m_HitCooldown.Count > 32)
            {
                s_Expired.Clear();
                foreach (var kv in m_HitCooldown) if (kv.Value < now) s_Expired.Add(kv.Key);
                foreach (var k in s_Expired) m_HitCooldown.Remove(k);
            }
        }

        // ------------------------------------------------------------ patlama ve enkaz
        void Wreck(GameObject instigator, string weaponId)
        {
            if (IsWrecked) return;
            IsWrecked = true;
            EngineOn = false;
            m_WreckTime = Time.time;
            Vector3 center = transform.TransformPoint(new Vector3(0f, Mathf.Max(0.5f, spec.size.y * 0.5f), 0f));

            // içindekiler: ağır patlama hasarı, sağ kalanlar dışarı atılır
            DamageOccupants(new DamageInfo { amount = occupantExplosionDamage, direction = Vector3.up, instigator = instigator, weaponId = "AracPatlamasi" },
                1f, 1f, DamageType.Explosion);
            for (int i = m_OccList.Count - 1; i >= 0; i--) if (m_OccList[i].motor != null) Exit(m_OccList[i].motor, true);

            ExplosionFx.Play(center, 1.8f);
            if (explosionClip == null) explosionClip = Resources.Load<AudioClip>("Ses/patlama");
            if (explosionClip != null) Performance.ObjectPoolManager.PlaySound(explosionClip, center, 1f);
            Explosion.Apply(center, explosionRadius, explosionDamage, instigator, "AracPatlamasi", SCLayers.EnvironmentMask);
            Body.AddForce(Vector3.up * Body.mass * 4f, ForceMode.Impulse);
            Body.AddTorque(UnityEngine.Random.onUnitSphere * Body.mass * 1.5f, ForceMode.Impulse);

            ShowWreck();
            OnWrecked();
            OccupantsChanged?.Invoke();
            HealthChanged?.Invoke(0f, MaxHealth);
            Wrecked?.Invoke(this);
        }

        /// <summary>Alt sınıf: tekerlek freni, rotor durması vb.</summary>
        protected virtual void OnWrecked() { }

        void ShowWreck()
        {
            if (wreckModel != null)
            {
                wreckModel.SetActive(true);
                if (modelRoot != null)
                    foreach (var r in modelRoot.GetComponentsInChildren<Renderer>())
                        if (!r.transform.IsChildOf(wreckModel.transform)) r.enabled = false;
                return;
            }
            if (modelRoot == null) return;
            // enkaz modeli yok: gövde yanmış koyu malzemeyle
            var burnt = new Dictionary<Material, Material>();
            foreach (var r in modelRoot.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var src = mats[i];
                    if (src == null) continue;
                    if (!burnt.TryGetValue(src, out var b))
                    {
                        b = new Material(src) { name = src.name + "_Yanik" };
                        var dark = new Color(0.11f, 0.1f, 0.09f, 1f);
                        if (b.HasProperty("_BaseColor")) b.SetColor("_BaseColor", dark);
                        if (b.HasProperty("_Color")) b.SetColor("_Color", dark);
                        if (b.HasProperty("_Smoothness")) b.SetFloat("_Smoothness", 0.05f);
                        if (b.HasProperty("_Metallic")) b.SetFloat("_Metallic", 0.2f);
                        burnt[src] = b;
                    }
                    mats[i] = b;
                }
                r.sharedMaterials = mats;
            }
        }

        // ------------------------------------------------------------ efektler ve ses
        void UpdateDamageFx()
        {
            var c = Condition;
            bool smoke = c != VehicleCondition.Intact;
            bool fire = c == VehicleCondition.Burning || (IsWrecked && Time.time - m_WreckTime < wreckFireSeconds);
            if (smoke && m_Smoke == null) m_Smoke = MakeSmoke();
            if (fire && m_Fire == null) m_Fire = MakeFire();
            if (m_Smoke != null)
            {
                var em = m_Smoke.emission;
                float rate = !smoke ? 0f : c == VehicleCondition.Damaged ? 7f : IsWrecked ? (Time.time - m_WreckTime < wreckFireSeconds * 2f ? 14f : 3f) : 16f;
                em.rateOverTime = rate;
                if (rate > 0f && !m_Smoke.isPlaying) m_Smoke.Play();
            }
            if (m_Fire != null)
            {
                var em = m_Fire.emission;
                em.rateOverTime = fire ? 24f : 0f;
                if (fire && !m_Fire.isPlaying) m_Fire.Play();
            }
        }

        Vector3 SmokeLocal => spec.smokePoint.sqrMagnitude > 0.001f ? spec.smokePoint : new Vector3(0f, Mathf.Max(0.5f, spec.size.y * 0.7f), spec.size.z * 0.3f);

        ParticleSystem MakeSmoke()
        {
            var ps = FxUtil.System(transform, "HasarDumani", FxUtil.Alpha, 2.5f, 4.5f, 0.8f, 1.6f, 1.2f, 2.4f,
                FxUtil.Fade(new Color(0.22f, 0.21f, 0.2f), new Color(0.12f, 0.12f, 0.12f), 0.6f, 0.15f), -0.08f, 4f);
            ps.transform.localPosition = SmokeLocal;
            ps.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var main = ps.main; main.loop = true; main.maxParticles = 120;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = 0.35f;
            return ps;
        }

        ParticleSystem MakeFire()
        {
            var ps = FxUtil.System(transform, "Yangin", FxUtil.Additive, 0.5f, 0.9f, 0.6f, 1.3f, 1.5f, 3f,
                FxUtil.Fade(new Color(1f, 0.7f, 0.25f), new Color(0.8f, 0.15f, 0.05f), 0.9f, 0.1f), -0.15f, 0.3f);
            ps.transform.localPosition = SmokeLocal - new Vector3(0f, 0.3f, 0f);
            ps.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var main = ps.main; main.loop = true; main.maxParticles = 80;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 8f; sh.radius = 0.5f;
            return ps;
        }

        void UpdateAudio()
        {
            if (m_Audio == null) return;
            bool run = (EngineOn || Rpm01 > 0.05f) && !IsWrecked && engineClip != null && EngineAudible();
            if (run)
            {
                if (m_Audio.clip != engineClip) m_Audio.clip = engineClip;
                m_Audio.pitch = 0.6f + Rpm01 * 1.2f;
                m_Audio.volume = 0.35f + Rpm01 * 0.65f;
                if (!m_Audio.isPlaying) m_Audio.Play();
            }
            else if (m_Audio.isPlaying) m_Audio.Stop();
        }

        /// <summary>Model altında ada göre nesne arar (tekerlek, pervane, kule).</summary>
        public Transform FindPart(string partName)
        {
            if (string.IsNullOrEmpty(partName)) return null;
            Transform root = modelRoot != null ? modelRoot : transform;
            return FindDeep(root, partName);
        }

        static Transform FindDeep(Transform t, string n)
        {
            if (t.name == n) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = FindDeep(t.GetChild(i), n);
                if (r != null) return r;
            }
            return null;
        }
    }
}
