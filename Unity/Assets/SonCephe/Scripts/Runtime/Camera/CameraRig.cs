using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Cameras
{
    public enum CameraMode { TPP = 0, FPP = 1 }

    /// <summary>
    /// FPP / TPP kamera. Update'te (animasyondan önce) hesaplanır; böylece FPP'de silah ve eller kamerayla aynı karede hizalanır.
    /// TPP: omuz üstü, küre çarpışması (duvar ve karakter içine girmez), omuz değiştirme, ayarlanabilir mesafe.
    /// FPP: göz noktası kafa kemiğinden süzülerek alınır (mide bulandıran sarsıntı yok), kafa gizlenir.
    /// Ortak: serbest bakış, sağ/sol eğilme, nişan/dürbün yakınlaştırması, koşarken dinamik görüş açısı, sarsıntı ve geri tepme.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public class CameraRig : MonoBehaviour
    {
        public Camera cam;
        public Transform target;
        public CharacterMotor motor;
        public Animator targetAnimator;
        public FirstPersonBodyHider bodyHider;
        public WeaponHolder weapons;
        public EquipmentSockets sockets;

        [Header("TPP")]
        public float distance = 2.6f;
        public float aimDistance = 1.25f;
        public float shoulderOffset = 0.45f;
        public float aimShoulderOffset = 0.55f;
        public float pivotStand = 1.62f, pivotCrouch = 1.15f, pivotProne = 0.55f;
        public float collisionRadius = 0.2f;
        public float minDistance = 0.3f;
        public float hideTargetDistance = 0.55f;

        [Header("FPP")]
        public Vector3 eyeOffset = new Vector3(0f, 0.07f, 0.10f);
        public float eyeSmooth = 14f;
        [Tooltip("Kafa kemiği eğilmeyi zaten taşır; bu ek yana kayma.")] public float leanOffset = 0.12f;

        [Header("Bakış")]
        public float degreesPerPixel = 0.12f;
        public float pitchMin = -75f, pitchMax = 80f;
        public float pronePitchMin = -20f, pronePitchMax = 45f;
        public float freeLookReturnSpeed = 540f;

        [Header("Görüş açısı")]
        public float sprintFovAdd = 6f;
        public float fovSmooth = 10f;

        [Header("Sarsıntı")]
        public float shakeMaxAngle = 3.5f;
        public float shakeMaxOffset = 0.06f;
        public float shakeFrequency = 20f;
        public float shakeDecay = 1.5f;

        public CameraMode Mode { get; private set; } = CameraMode.TPP;
        public float Yaw { get; set; }
        public float Pitch { get; set; }
        /// <summary>Karakterin bakması gereken yön (serbest bakışta sabit kalır).</summary>
        public float BodyYaw { get; private set; }
        public bool FreeLook { get; set; }
        public float Lean { get; set; }        // -1..1
        public bool Aiming { get; set; }
        public float ShoulderSide { get; private set; } = 1f;
        public Vector3 AimPoint { get; private set; }
        public bool AimHitValid { get; private set; }
        public RaycastHit AimHit => m_AimHit;
        public float CurrentDistance => m_Distance;

        float m_Zoom = 1f;                     // 1 = yakınlaştırma yok
        float m_Trauma;
        Vector2 m_RecoilKick;                  // geri dönecek kısım
        float m_Side = 1f, m_Distance, m_PivotH, m_AimW, m_Fov;
        Vector3 m_EyeLocal;
        bool m_EyeInit, m_TargetHidden;
        RaycastHit m_AimHit;
        Transform m_Head;
        Renderer[] m_TargetRenderers;
        int m_TargetLayerMaskExclude;

        // Aşama 4: araç takip kamerası (VehicleInteractor ayarlar). followOverride doluyken TPP kamera aracı izler.
        [System.NonSerialized] public Transform followOverride;
        [System.NonSerialized] public float followHeight = 3f, followDistance = 8f;
        /// <summary>Kamera çarpışması ve nişan ışınının yok saydığı ek katmanlar (araçtayken kendi aracı).</summary>
        [System.NonSerialized] public int extraIgnoreMask;
        float m_LastLookInput = -10f;
        Vector2 m_LookPending;                 // Ali: henüz uygulanmamış bakış girdisi
        float m_FollowY; bool m_FollowInit;

        void Awake()
        {
            if (cam == null) cam = GetComponentInChildren<Camera>();
            if (cam == null) cam = Camera.main;
        }

        void Start()
        {
            Bind(target);
            Mode = (CameraMode)Mathf.Clamp(SCSettings.CameraMode, 0, 1);
            ApplyMode();
        }

        /// <summary>Kamerayı bir karaktere bağla (oyuncu, izleme modunda takım arkadaşı).</summary>
        public void Bind(Transform t)
        {
            target = t;
            if (t == null) return;
            if (motor == null || motor.transform != t) motor = t.GetComponent<CharacterMotor>();
            weapons = t.GetComponent<WeaponHolder>();
            bodyHider = t.GetComponent<FirstPersonBodyHider>();
            sockets = t.GetComponent<EquipmentSockets>();
            targetAnimator = t.GetComponentInChildren<Animator>();
            m_Head = targetAnimator != null && targetAnimator.isHuman ? targetAnimator.GetBoneTransform(HumanBodyBones.Head) : null;
            Yaw = BodyYaw = t.eulerAngles.y;
            Pitch = 5f;
            m_Distance = distance * SCSettings.TppDistance;
            m_PivotH = pivotStand;
            m_EyeInit = false;
            m_LookPending = Vector2.zero; m_FollowInit = false;
            m_TargetRenderers = null;
            m_TargetLayerMaskExclude = 1 << t.gameObject.layer;
        }

        public void ToggleMode() => SetMode(Mode == CameraMode.TPP ? CameraMode.FPP : CameraMode.TPP);

        public void SetMode(CameraMode m)
        {
            Mode = m;
            SCSettings.CameraMode = (int)m;
            ApplyMode();
        }

        void ApplyMode()
        {
            if (bodyHider != null) bodyHider.Hidden = Mode == CameraMode.FPP;
            if (weapons != null) weapons.fppCamera = Mode == CameraMode.FPP && cam != null ? cam.transform : null;
            if (cam != null) cam.nearClipPlane = Mode == CameraMode.FPP ? 0.03f : 0.1f;
            SetTargetHidden(false);
        }

        public void SwapShoulder() => ShoulderSide = -ShoulderSide;
        /// <summary>Büyütme (1 = yok, 1.25 demir nişangâh, 2/3/4/6/8 dürbün).</summary>
        public void SetZoom(float magnification) => m_Zoom = Mathf.Max(1f, magnification);
        public void AddShake(float trauma) => m_Trauma = Mathf.Clamp01(m_Trauma + trauma);
        public void AddRecoil(float pitchUp, float yaw)
        {
            Pitch -= pitchUp; Yaw += yaw;
            m_RecoilKick += new Vector2(pitchUp, -yaw) * 0.55f; // bir kısmı kendiliğinden geri gelir
        }

        float Sensitivity()
        {
            float s = SCSettings.CameraSensitivity;
            if (m_Zoom > 1.6f) s = SCSettings.ScopeSensitivity(Mathf.RoundToInt(m_Zoom));
            else if (Aiming) s = SCSettings.AimSensitivity;
            return s * degreesPerPixel;
        }

        void Update()
        {
            if (target == null || cam == null) return;
            float dt = Time.deltaTime;
            ReadLook(dt);
            if (Mode == CameraMode.TPP) UpdateTpp(dt); else UpdateFpp(dt);
            UpdateFov(dt);
            UpdateAim();
            m_Trauma = Mathf.Max(0f, m_Trauma - shakeDecay * dt);
        }

        void ReadLook(float dt)
        {
            Vector2 d = SCInput.LookDelta * Sensitivity();
            if (d.sqrMagnitude > 0.01f) m_LastLookInput = Time.time;
            AliMovement ali = motor != null ? motor.ali : null;
            if (ali != null)
            {
                // girdi kaybolmaz: toplam dönüş aynı kalır, birkaç kareye yayılır (dokunmatikteki basamaklar görünmez)
                m_LookPending += d;
                d = m_LookPending * (1f - Mathf.Exp(-(Aiming ? ali.aimLookSharpness : ali.lookSharpness) * dt));
                m_LookPending -= d;
            }
            float inv = SCSettings.InvertY ? -1f : 1f;
            Yaw += d.x;
            Pitch -= d.y * SCSettings.VerticalMultiplier * inv;
            bool prone = motor != null && motor.Stance == Stance.Prone;
            float pmin = prone ? pronePitchMin : pitchMin, pmax = prone ? pronePitchMax : pitchMax;
            if (Pitch < pmin || Pitch > pmax) m_LookPending.y = 0f;   // sınırda birikmesin
            Pitch = Mathf.Clamp(Pitch, pmin, pmax);

            // geri tepme toparlanması
            if (m_RecoilKick.sqrMagnitude > 1e-6f)
            {
                Vector2 step = Vector2.Lerp(Vector2.zero, m_RecoilKick, 1f - Mathf.Exp(-6f * dt));
                Pitch += step.x; Yaw += step.y; m_RecoilKick -= step;
            }

            if (FreeLook) m_WasFreeLook = true;           // gövde yönü sabit kalır
            else if (m_WasFreeLook)
            {
                // serbest bakış bırakıldı: kamera gövde yönüne geri döner
                Yaw = Mathf.MoveTowardsAngle(Yaw, BodyYaw, freeLookReturnSpeed * dt);
                if (Mathf.Abs(Mathf.DeltaAngle(Yaw, BodyYaw)) < 0.5f) { Yaw = BodyYaw; m_WasFreeLook = false; }
            }
            else BodyYaw = Yaw;
            if (motor != null && motor.Mode == MoveMode.Seated) BodyYaw = target.eulerAngles.y;
        }
        bool m_WasFreeLook;

        float Scale => sockets != null ? sockets.Scale : 1f;

        void UpdateTpp(float dt)
        {
            if (followOverride != null) { UpdateFollow(dt); return; }
            float s = Scale;
            float targetH = pivotStand;
            if (motor != null)
            {
                if (motor.Stance == Stance.Crouch) targetH = pivotCrouch;
                else if (motor.Stance == Stance.Prone) targetH = pivotProne;
                if (motor.Mode == MoveMode.Seated) targetH = pivotCrouch + 0.2f;
            }
            m_PivotH = Mathf.Lerp(m_PivotH, targetH * s, 1f - Mathf.Exp(-8f * dt));
            m_AimW = Mathf.MoveTowards(m_AimW, Aiming ? 1f : 0f, dt * 6f);
            m_Side = Mathf.MoveTowards(m_Side, ShoulderSide, dt * 5f);

            Vector3 up = Vector3.up;
            Vector3 pivot = new Vector3(target.position.x, FollowHeight(dt), target.position.z) + up * m_PivotH;
            Quaternion rot = Quaternion.Euler(Pitch, Yaw, -Lean * 6f);
            Quaternion yawRot = Quaternion.Euler(0f, Yaw, 0f);
            float side = Mathf.Lerp(shoulderOffset, aimShoulderOffset, m_AimW) * m_Side + Lean * 0.35f;
            Vector3 shoulder = pivot + yawRot * Vector3.right * side;
            int mask = SCLayers.EnvironmentMask & ~m_TargetLayerMaskExclude & ~extraIgnoreMask;

            // omuz noktası duvarın arkasına geçmesin
            Vector3 toShoulder = shoulder - pivot;
            if (Physics.SphereCast(pivot, collisionRadius * 0.8f, toShoulder.normalized, out var sh, toShoulder.magnitude, mask, QueryTriggerInteraction.Ignore))
                shoulder = pivot + toShoulder.normalized * Mathf.Max(0f, sh.distance - 0.02f);

            float wanted = Mathf.Lerp(distance * SCSettings.TppDistance, aimDistance, m_AimW);
            Vector3 back = rot * Vector3.back;
            float allowed = wanted;
            if (Physics.SphereCast(shoulder, collisionRadius, back, out var hit, wanted, mask, QueryTriggerInteraction.Ignore))
                allowed = Mathf.Max(minDistance, hit.distance - 0.05f);
            // engele çarpınca anında yaklaş, açılınca yumuşak uzaklaş
            m_Distance = allowed < m_Distance ? allowed : Mathf.Lerp(m_Distance, allowed, 1f - Mathf.Exp(-4f * dt));

            Vector3 pos = shoulder + back * m_Distance;
            ApplyShake(ref pos, ref rot);
            cam.transform.SetPositionAndRotation(pos, rot);

            // kamera karaktere çok yaklaştıysa modeli gizle (yalnız gölge)
            float headDist = Vector3.Distance(pos, target.position + up * m_PivotH);
            SetTargetHidden(headDist < hideTargetDistance * s);
        }

        /// <summary>Ali: basamak ve engebede kamera yüksekliği yumuşak izler; ışınlanma ve düşüşte geride kalmaz.</summary>
        float FollowHeight(float dt)
        {
            float y = target.position.y;
            AliMovement ali = motor != null ? motor.ali : null;
            if (ali == null || !m_FollowInit || motor.Mode != MoveMode.Normal || Mathf.Abs(y - m_FollowY) > 1.5f) { m_FollowInit = true; return m_FollowY = y; }
            m_FollowY = Mathf.Lerp(m_FollowY, y, 1f - Mathf.Exp(-ali.cameraVerticalSharpness * dt));
            return m_FollowY = Mathf.Clamp(m_FollowY, y - 0.35f, y + 0.35f);
        }

        /// <summary>Araç takip kamerası: aracın üstünden, fareyle serbest; bir süre bakış girdisi yoksa aracın arkasına döner.</summary>
        void UpdateFollow(float dt)
        {
            Transform f = followOverride;
            m_PivotH = Mathf.Lerp(m_PivotH, followHeight, 1f - Mathf.Exp(-6f * dt));
            if (Time.time - m_LastLookInput > 1.5f)
            {
                Vector3 fw = Vector3.ProjectOnPlane(f.forward, Vector3.up);
                if (fw.sqrMagnitude > 0.01f) Yaw = Mathf.MoveTowardsAngle(Yaw, Mathf.Atan2(fw.x, fw.z) * Mathf.Rad2Deg, 90f * dt);
                Pitch = Mathf.MoveTowards(Pitch, 12f, 20f * dt);
            }
            Vector3 pivot = f.position + Vector3.up * m_PivotH;
            Quaternion rot = Quaternion.Euler(Pitch, Yaw, 0f);
            Vector3 back = rot * Vector3.back;
            int mask = SCLayers.EnvironmentMask & ~m_TargetLayerMaskExclude & ~extraIgnoreMask;
            float wanted = followDistance * SCSettings.TppDistance;
            float allowed = wanted;
            if (Physics.SphereCast(pivot, collisionRadius * 1.5f, back, out var hit, wanted, mask, QueryTriggerInteraction.Ignore))
                allowed = Mathf.Max(minDistance, hit.distance - 0.1f);
            m_Distance = allowed < m_Distance ? allowed : Mathf.Lerp(m_Distance, allowed, 1f - Mathf.Exp(-3f * dt));
            Vector3 pos = pivot + back * m_Distance;
            ApplyShake(ref pos, ref rot);
            cam.transform.SetPositionAndRotation(pos, rot);
            SetTargetHidden(false);
        }

        void UpdateFpp(float dt)
        {
            float s = Scale;
            Vector3 headLocal;
            if (m_Head != null) headLocal = target.InverseTransformPoint(m_Head.position);
            else headLocal = new Vector3(0f, (motor != null ? motor.CurrentHeight : 1.8f) - 0.15f, 0f);
            if (!m_EyeInit) { m_EyeLocal = headLocal; m_EyeInit = true; }
            // kafa sallantısını süz (alçak geçiren filtre), duruş değişimini takip et
            m_EyeLocal = Vector3.Lerp(m_EyeLocal, headLocal, 1f - Mathf.Exp(-eyeSmooth * dt));
            Quaternion rot = Quaternion.Euler(Pitch, Yaw, -Lean * 10f);
            Vector3 eye = target.TransformPoint(m_EyeLocal) + Quaternion.Euler(0f, Yaw, 0f) * (eyeOffset * s);
            eye += Quaternion.Euler(0f, Yaw, 0f) * new Vector3(Lean * leanOffset * s, -Mathf.Abs(Lean) * 0.06f * s, 0f);

            // göz duvarın içine girmesin (eğilirken)
            Vector3 safeFrom = target.position + Vector3.up * Mathf.Max(0.3f, m_EyeLocal.y);
            Vector3 dir = eye - safeFrom;
            int mask = SCLayers.EnvironmentMask & ~m_TargetLayerMaskExclude & ~extraIgnoreMask;
            if (dir.sqrMagnitude > 1e-4f && Physics.SphereCast(safeFrom, 0.12f, dir.normalized, out var hit, dir.magnitude, mask, QueryTriggerInteraction.Ignore))
                eye = safeFrom + dir.normalized * Mathf.Max(0f, hit.distance - 0.02f);

            m_AimW = Mathf.MoveTowards(m_AimW, Aiming ? 1f : 0f, dt * 7f);
            ApplyShake(ref eye, ref rot);
            cam.transform.SetPositionAndRotation(eye, rot);
        }

        void ApplyShake(ref Vector3 pos, ref Quaternion rot)
        {
            if (m_Trauma <= 0f) return;
            float t = Time.time * shakeFrequency;
            float k = m_Trauma * m_Trauma;
            float px = (Mathf.PerlinNoise(t, 0.1f) - 0.5f) * 2f, py = (Mathf.PerlinNoise(0.3f, t) - 0.5f) * 2f, pz = (Mathf.PerlinNoise(t, t * 0.5f) - 0.5f) * 2f;
            rot *= Quaternion.Euler(px * shakeMaxAngle * k, py * shakeMaxAngle * k, pz * shakeMaxAngle * 0.5f * k);
            pos += rot * new Vector3(px, py, 0f) * (shakeMaxOffset * k);
        }

        void UpdateFov(float dt)
        {
            float aspect = Mathf.Max(0.5f, cam.aspect);
            float hFov = SCSettings.FieldOfView;
            float vBase = 2f * Mathf.Atan(Mathf.Tan(hFov * 0.5f * Mathf.Deg2Rad) / aspect) * Mathf.Rad2Deg;
            float zoom = m_Zoom;
            if (Aiming && zoom <= 1f) zoom = weapons != null && weapons.CurrentWeapon != null && weapons.CurrentWeapon.pose != null ? weapons.CurrentWeapon.pose.adsZoom : 1.2f;
            if (Mode == CameraMode.TPP && Aiming && m_Zoom <= 1f) zoom = Mathf.Min(zoom, 1.15f);
            float v = 2f * Mathf.Atan(Mathf.Tan(vBase * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1f, zoom)) * Mathf.Rad2Deg;
            if (motor != null && motor.IsSprinting) v += sprintFovAdd;
            m_Fov = m_Fov <= 0f ? v : Mathf.Lerp(m_Fov, v, 1f - Mathf.Exp(-fovSmooth * dt));
            cam.fieldOfView = Mathf.Clamp(m_Fov, 4f, 120f);
        }

        void UpdateAim()
        {
            Transform ct = cam.transform;
            // TPP'de ışını karakter düzleminden başlat (kamera ile oyuncu arasındaki nesnelere çarpmasın)
            float startOffset = Mode == CameraMode.TPP ? Mathf.Max(0f, Vector3.Dot(target.position + Vector3.up * m_PivotH - ct.position, ct.forward)) : 0f;
            Vector3 origin = ct.position + ct.forward * startOffset;
            int mask = (SCLayers.EnvironmentMask | (1 << SCLayers.Get(SCLayers.Hitbox)) | (1 << SCLayers.Get(SCLayers.Character))) & ~m_TargetLayerMaskExclude & ~extraIgnoreMask;
            AimHitValid = Physics.Raycast(origin, ct.forward, out m_AimHit, 1500f, mask, QueryTriggerInteraction.Ignore);
            AimPoint = AimHitValid ? m_AimHit.point : origin + ct.forward * 1500f;
        }

        void SetTargetHidden(bool hide)
        {
            if (hide == m_TargetHidden) return;
            m_TargetHidden = hide;
            if (target == null) return;
            m_TargetRenderers = target.GetComponentsInChildren<Renderer>(true);
            foreach (var r in m_TargetRenderers)
                r.shadowCastingMode = hide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        }
    }
}
