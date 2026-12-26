using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>
    /// Ali'nin orkestra şefi. Kendisi hareket ettirmez, ateş etmez; yalnız sırayı kurar: girdi → sağlık → ortam modülü → silah/etkileşim → animasyon.
    /// Ortam değişimi yalnız SetMode üzerinden olur, bu yüzden iki ortam aynı anda etkin olamaz.
    /// </summary>
    [DefaultExecutionOrder(0)]
    [RequireComponent(typeof(CharacterController))]
    [DisallowMultipleComponent]
    public class AliCharacterController : MonoBehaviour
    {
        public AliTuning tuning; public AliInputHub input; public Transform model; public Animator animator;
        [Tooltip("Boşsa sahnedeki AliCamera kullanılır.")] public AliCamera cameraRig;

        public AliContext Context { get; private set; }
        public AliState State { get; private set; }
        public event Action<AliState> StateChanged;
        public event Action<MoveMode, MoveMode> ModeChanged;

        AliModule[] m_Modules;

        void Awake()
        {
            if (tuning == null) { tuning = ScriptableObject.CreateInstance<AliTuning>(); Debug.LogWarning("AliTuning atanmamış; varsayılan değerler kullanılıyor.", this); }
            else tuning = Instantiate(tuning);                         // oyun sırasında asıl varlık değişmesin
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (model == null && animator != null) model = animator.transform;
            if (input == null) input = GetComponent<AliInputHub>();
            var c = Context = new AliContext { Owner = this, Root = transform, Model = model, Animator = animator, Body = GetComponent<CharacterController>(), T = tuning, Input = input, Camera = cameraRig != null ? cameraRig : FindFirstObjectByType<AliCamera>(), Yaw = transform.eulerAngles.y };
            c.Motor = GetComponent<AliMotor>(); c.Stance = GetComponent<AliStance>(); c.Lean = GetComponent<AliLean>(); c.Parkour = GetComponent<AliParkour>(); c.Ladder = GetComponent<AliLadderClimb>(); c.Anim = GetComponent<AliAnimatorDriver>(); c.Rig = GetComponentInChildren<AliRigController>();
            c.Weapons = GetComponent<AliWeaponController>(); c.Interactor = GetComponent<AliInteractor>(); c.Health = GetComponent<AliHealth>(); c.Swim = GetComponent<AliSwim>(); c.Parachute = GetComponent<AliParachute>(); c.Vehicle = GetComponent<AliVehicleOccupant>();
            c.S.Grounded = true;
            m_Modules = GetComponents<AliModule>();
            foreach (var m in m_Modules) m.Init(c);
            if (c.Rig != null) c.Rig.Init(c);
            if (c.Camera != null) c.Camera.Attach(c);
        }

        void Update()
        {
            var c = Context; float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (dt <= 0f) return;
            c.ModeTime += dt;
            if (c.Camera != null) c.Camera.ReadLook(dt);
            c.Health.Tick(dt);
            ReadMove(c);
            switch (c.S.Mode)
            {
                case MoveMode.Ground: case MoveMode.Air: c.Motor.TickMode(dt); break;
                case MoveMode.Parkour: c.Parkour.TickMode(dt); break;
                case MoveMode.Ladder: c.Ladder.TickMode(dt); break;
                case MoveMode.Swim: case MoveMode.Dive: c.Swim.TickMode(dt); break;
                case MoveMode.Plane: case MoveMode.Freefall: case MoveMode.Parachute: c.Parachute.TickMode(dt); break;
                case MoveMode.Vehicle: c.Vehicle.TickMode(dt); break;
            }
            c.Swim.Watch(dt);
            c.Lean.Tick(dt);
            c.Interactor.Tick(dt);
            c.Weapons.Tick(dt);
            c.Anim.Tick(dt);
            AliState s = AliRules.Describe(c.S);
            if (s != State) { State = s; StateChanged?.Invoke(s); }
        }

        static void ReadMove(AliContext c)
        {
            Vector2 move = c.Input != null ? c.Input.Move : Vector2.zero; Gait g = c.Input != null ? c.Input.Gait : Gait.Idle;
            if (!AliRules.CanMove(c.S) || g == Gait.Idle || move.sqrMagnitude < 1e-6f) { c.Wish = Vector2.zero; c.WishGait = Gait.Idle; c.S.Gait = Gait.Idle; return; }
            c.Wish = move.normalized; c.S.DirX = c.Wish.x; c.S.DirY = c.Wish.y; c.WishGait = g;
            if (g == Gait.Sprint && !AliRules.CanSprint(c.S)) g = Gait.Run;      // duruş burada asla değişmez
            c.S.Gait = g;
        }

        public void SetMode(MoveMode to)
        {
            MoveMode from = Context.S.Mode;
            if (from == to) return;
            Context.S.Mode = to; Context.ModeTime = 0f;
            foreach (var m in m_Modules) m.OnModeChanged(from, to);
            ModeChanged?.Invoke(from, to);
        }

        /// <summary>Işınlama (doğma, test noktaları): çarpışma ve hız sıfırlanır.</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            var c = Context; if (c.Vehicle != null && c.Vehicle.Seat != null) c.Vehicle.ForceExit(); if (c.S.Mode == MoveMode.Ladder) c.Ladder.Release(true, Vector3.zero);
            bool on = c.Body.enabled; c.Body.enabled = false; transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f)); c.Body.enabled = on; c.Yaw = yaw; c.Velocity = Vector3.zero; c.Motor.ResetFall(); if (c.Camera != null) c.Camera.Snap(); Physics.SyncTransforms();
        }
    }
}
