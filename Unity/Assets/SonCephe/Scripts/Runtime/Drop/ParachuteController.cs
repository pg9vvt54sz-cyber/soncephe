using System;
using SonCephe.Cameras;
using SonCephe.Character;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>
    /// Karakterin paraşüt durumu: serbest düşüşte yere yüksekliği ölçer, yere <see cref="autoOpenHeight"/> m kala paraşütü
    /// kendiliğinden açar; paraşüt moduna her geçişte (Boşluk, PARAŞÜT AÇ butonu, yapay zekâ) kanadı oluşturur, inişte
    /// kanadı karakterden ayırır. Hareketin kendisi CharacterMotor'un Freefall/Parachute modlarındadır.
    /// </summary>
    [DefaultExecutionOrder(20)]
    [RequireComponent(typeof(CharacterMotor))]
    public class ParachuteController : MonoBehaviour
    {
        public CharacterMotor motor;
        public Animator animator;

        [Header("Paraşüt")]
        [Tooltip("Serbest düşüşte yere bu kadar kala paraşüt kendiliğinden açılır (m)")]
        public float autoOpenHeight = ParachuteRules.DefaultAutoOpenHeight;
        public CanopyStyle style = CanopyStyle.Kamuflaj;
        public Material canopyMaterial;
        public Material ropeMaterial;

        [Header("Hız ayarı (hareket profilinin bu karaktere özel kopyasına uygulanır)")]
        public bool applyTuning = true;
        public DropTuning tuning = new DropTuning();

        [Header("Kamera (yalnız kameranın bağlı olduğu karakterde)")]
        public float freefallCameraDistance = 4.5f;
        public float parachuteCameraDistance = 7f;

        public float HeightAboveGround { get; private set; } = float.PositiveInfinity;
        public float FallSpeedKmh => motor != null ? ParachuteRules.ToKmh(Mathf.Max(0f, -motor.Velocity.y)) : 0f;
        public float HorizontalSpeedKmh => motor != null ? ParachuteRules.ToKmh(new Vector2(motor.Velocity.x, motor.Velocity.z).magnitude) : 0f;
        public bool InAir => motor != null && (motor.Mode == MoveMode.Freefall || motor.Mode == MoveMode.Parachute);
        public bool AutoOpened { get; private set; }
        public ParachuteCanopy Canopy { get; private set; }

        /// <summary>Paraşüt açıldı (otomatik mi).</summary>
        public event Action<bool> Opened;
        /// <summary>Serbest düşüş veya paraşütten yere inildi.</summary>
        public event Action Landed;
        /// <summary>Mod değişti (önceki, yeni).</summary>
        public event Action<MoveMode, MoveMode> ModeChanged;

        MoveMode m_Last;
        CameraRig m_Rig;
        float m_RigDistance = -1f;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (applyTuning && motor != null && motor.profile != null)
            {
                // ortak profil varlığını değiştirmemek için karaktere özel kopya
                motor.profile = Instantiate(motor.profile);
                motor.profile.name += " (Atlama)";
                tuning.ApplyTo(motor.profile);
            }
        }

        void Start() { if (motor != null) m_Last = motor.Mode; m_Local = GetComponent<Player.PlayerController>() != null; }

        bool m_Local; float m_HeightT, m_HeightY;

        /// <summary>
        /// Yerden yükseklik. Yerel oyuncuda her kare ölçülür; diğer karakterlerde otomatik açılma yüksekliğine kalan süreye göre seyrek
        /// (en çok 0,25 sn'de bir), aradaki karelerde inilen mesafe düşülür. 50 kişi düşerken karede 50 uzun ışın atılmaz.
        /// </summary>
        void MeasureHeight(MoveMode m)
        {
            float y = transform.position.y;
            m_HeightT -= Time.deltaTime;
            if (m_Local || m_HeightT <= 0f || float.IsInfinity(HeightAboveGround))
            {
                HeightAboveGround = DropGround.HeightAboveGround(transform.position);
                float spare = m == MoveMode.Freefall ? HeightAboveGround - autoOpenHeight : HeightAboveGround;
                m_HeightT = Mathf.Clamp(spare / 160f, 0f, 0.25f);
            }
            else HeightAboveGround = Mathf.Max(0f, HeightAboveGround + (y - m_HeightY));
            m_HeightY = y;
        }

        /// <summary>Paraşütü elle aç (yalnız serbest düşüşte).</summary>
        public bool Open()
        {
            if (motor == null) return false;
            float h = DropGround.HeightAboveGround(transform.position);
            if (!ParachuteRules.CanOpenManually(motor.Mode, h)) return false;
            motor.SetMode(MoveMode.Parachute);
            return true;
        }

        void Update()
        {
            if (motor == null) return;
            var m = motor.Mode;
            if (m == MoveMode.Freefall || m == MoveMode.Parachute)
            {
                MeasureHeight(m);
                if (ParachuteRules.ShouldAutoOpen(m, HeightAboveGround, autoOpenHeight))
                {
                    AutoOpened = true;
                    motor.SetMode(MoveMode.Parachute);
                    m = MoveMode.Parachute;
                }
            }
            if (m != m_Last)
            {
                var prev = m_Last;
                m_Last = m;
                OnModeChanged(prev, m);
            }
        }

        void OnModeChanged(MoveMode prev, MoveMode cur)
        {
            if (cur == MoveMode.Freefall) { AutoOpened = false; SetRigDistance(freefallCameraDistance); }
            if (cur == MoveMode.Parachute)
            {
                if (Canopy == null) Canopy = ParachuteCanopy.Create(transform, animator, style, canopyMaterial, ropeMaterial);
                SetRigDistance(parachuteCameraDistance);
                Opened?.Invoke(AutoOpened);
            }
            if (prev == MoveMode.Parachute && cur != MoveMode.Parachute && Canopy != null)
            {
                Canopy.Detach(motor.Velocity);
                Canopy = null;
            }
            bool wasAir = prev == MoveMode.Freefall || prev == MoveMode.Parachute;
            bool nowAir = cur == MoveMode.Freefall || cur == MoveMode.Parachute;
            if (wasAir && !nowAir)
            {
                HeightAboveGround = float.PositiveInfinity;
                RestoreRigDistance();
                if (cur == MoveMode.Normal) Landed?.Invoke();
            }
            ModeChanged?.Invoke(prev, cur);
        }

        CameraRig BoundRig()
        {
            if (m_Rig == null) m_Rig = FindFirstObjectByType<CameraRig>();
            return m_Rig != null && m_Rig.target == transform ? m_Rig : null;
        }

        void SetRigDistance(float d)
        {
            var rig = BoundRig();
            if (rig == null) return;
            if (m_RigDistance < 0f) m_RigDistance = rig.distance;
            rig.distance = Mathf.Max(m_RigDistance, d);
        }

        void RestoreRigDistance()
        {
            if (m_RigDistance < 0f) return;
            if (m_Rig != null) m_Rig.distance = m_RigDistance;
            m_RigDistance = -1f;
        }

        void OnDisable()
        {
            if (Canopy != null) { Canopy.Detach(Vector3.zero); Canopy = null; }
        }
    }
}
