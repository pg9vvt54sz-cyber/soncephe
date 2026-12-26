using UnityEngine;

namespace AliCharacter
{
    /// <summary>Üçüncü şahıs kamera: omuz değiştirme, serbest bakış, duruma göre uzaklık, nişan/dürbün, eğilme ve çarpışma. Kamera nesnesinin kendisinde durur.</summary>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class AliCamera : MonoBehaviour
    {
        public Camera Cam { get; private set; }
        /// <summary>Kameranın baktığı yön (serbest bakış dahil).</summary>
        public float LookYaw => m_C != null ? m_C.Yaw + m_FreeYaw : 0f;
        public Vector3 LookDirection => Quaternion.Euler(m_C.Pitch + m_FreePitch, LookYaw, 0f) * Vector3.forward;
        public bool RightShoulder { get; private set; } = true;
        /// <summary>Dürbün/nişangâhtan bakış 0..1.</summary>
        public float ScopeBlend { get; private set; }
        public bool Scoped => ScopeBlend > 0.6f;
        AliContext m_C; float m_FreeYaw, m_FreePitch, m_Dist = 2.7f, m_Clear = 2.7f, m_Height = 1.5f, m_Side = 0.45f, m_Fov = 62f, m_Kick, m_KickYaw; Vector3 m_Pivot; bool m_Snap = true; float m_BaseNear;

        void Awake() { Cam = GetComponent<Camera>(); m_BaseNear = Cam.nearClipPlane; }
        public void Attach(AliContext c) { m_C = c; Snap(); }
        public void Snap() => m_Snap = true;
        /// <summary>Geri tepme: nişan gerçekten yukarı çıkar, kısmen geri iner.</summary>
        public void Kick(float up, float side) { m_Kick += up; m_KickYaw += side; }

        public void ReadLook(float dt)
        {
            var c = m_C; if (c == null || c.Input == null) return; var t = c.T; Vector2 d = c.Input.Look * t.lookSpeed; bool free = c.Input.Held(AliButton.FreeLook) && c.S.Alive;
            float sens = t.generalSensitivity * (free ? t.freeLookSensitivity : 1f); if (c.S.Aiming) sens *= Scoped && c.Weapons.Current != null ? t.scopeSensitivity * t.perScope[(int)c.Weapons.Current.Scope] / Mathf.Max(1f, c.Weapons.Zoom) * 1.25f : t.aimSensitivity;
            d *= sens; if (c.Input.Down(AliButton.ShoulderSwap)) RightShoulder = !RightShoulder;
            if (free) { m_FreeYaw = Mathf.Clamp(m_FreeYaw + d.x, -170f, 170f); m_FreePitch = Mathf.Clamp(m_FreePitch - d.y, t.minPitch - c.Pitch, t.maxPitch - c.Pitch); }
            else
            {
                float k = AliMath.Damp(12f, dt); m_FreeYaw = Mathf.Lerp(m_FreeYaw, 0f, k); m_FreePitch = Mathf.Lerp(m_FreePitch, 0f, k);
                float up = m_Kick * AliMath.Damp(22f, dt), yw = m_KickYaw * AliMath.Damp(22f, dt); m_Kick -= up; m_KickYaw -= yw; c.Yaw = Mathf.Repeat(c.Yaw + d.x + yw, 360f); c.Pitch = Mathf.Clamp(c.Pitch - d.y - up, t.minPitch, t.maxPitch);
            }
        }

        CameraPose Pose()
        {
            var t = m_C.T; ref AliSnapshot s = ref m_C.S;
            switch (s.Mode) { case MoveMode.Swim: return t.camSwim; case MoveMode.Dive: return t.camDive; case MoveMode.Plane: case MoveMode.Freefall: return t.camAir; case MoveMode.Parachute: return t.camChute; case MoveMode.Vehicle: return !s.Driver && s.Aiming ? t.camAim : t.camVehicle; }
            if (s.Life == LifeState.Knocked || s.Life == LifeState.Dead) return t.camKnocked; return s.Stance == Stance.Prone ? t.camProne : s.Stance == Stance.Crouch ? t.camCrouch : t.camStand;
        }

        void LateUpdate()
        {
            var c = m_C; if (c == null || c.Root == null) return; float dt = Time.deltaTime; var t = c.T; CameraPose p = Pose(); float aim = c.Anim.AimBlend * (c.S.Aiming ? 1f : 0f);
            float dist = Mathf.Lerp(p.distance, t.camAim.distance, aim), side = Mathf.Lerp(p.shoulder, t.camAim.shoulder, aim) * (RightShoulder ? 1f : -1f), fov = Mathf.Lerp(p.fov, t.camAim.fov, aim) + (c.S.Gait == Gait.Sprint && c.S.Speed > 4.5f ? t.sprintFov : 0f), k = m_Snap ? 1f : AliMath.Damp(t.cameraDamp, dt);
            m_Height = Mathf.Lerp(m_Height, p.height, k); m_Side = Mathf.Lerp(m_Side, side, k); m_Dist = Mathf.Lerp(m_Dist, dist, k);
            bool scope = c.S.Aiming && c.Weapons.ScopeRequested && c.Weapons.Current != null && !c.S.Reloading; ScopeBlend = Mathf.MoveTowards(ScopeBlend, scope ? 1f : 0f, dt / 0.16f); float sb = AliMath.Smooth(ScopeBlend);
            m_Fov = Mathf.Lerp(m_Fov, fov, k); float zoomFov = 2f * Mathf.Atan(Mathf.Tan(t.camStand.fov * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1f, c.Weapons.Zoom)) * Mathf.Rad2Deg; Cam.fieldOfView = Mathf.Lerp(m_Fov, zoomFov, sb);

            float lean = c.Lean.Value; Quaternion rot = Quaternion.Euler(c.Pitch + m_FreePitch, LookYaw, 0f); Vector3 root = c.Root.position; Vector3 soft = m_Snap ? root : new Vector3(root.x, Mathf.Lerp(m_Pivot.y, root.y, c.S.Mode == MoveMode.Ground ? AliMath.Damp(16f, dt) : 1f), root.z); if (Mathf.Abs(soft.y - root.y) > 0.6f) soft.y = root.y + Mathf.Sign(soft.y - root.y) * 0.6f; m_Pivot = soft;
            Vector3 eye = soft + Vector3.up * m_Height, yawRight = Quaternion.Euler(0f, LookYaw, 0f) * Vector3.right; eye = Push(eye, yawRight * (lean * t.leanCamera)); Vector3 shoulder = Push(eye, rot * Vector3.right * m_Side), back = rot * Vector3.back;
            float free = Physics.SphereCast(shoulder, t.cameraRadius, back, out RaycastHit h, m_Dist, AliLayers.Solid & ~Ignored(c), QueryTriggerInteraction.Ignore) ? Mathf.Max(0.12f, h.distance) : m_Dist; m_Clear = m_Snap || free < m_Clear ? free : Mathf.Lerp(m_Clear, free, AliMath.Damp(6f, dt));      // duvara girmez, çıkınca yumuşak açılır
            Vector3 pos = shoulder + back * m_Clear; rot *= Quaternion.Euler(0f, 0f, -lean * t.leanCameraRoll);
            if (sb > 0.001f && c.Weapons.Current != null) { Transform s = c.Weapons.Current.Sight; Vector3 ads = s.position - rot * Vector3.forward * t.scopeRelief; pos = Vector3.Lerp(pos, ads, sb); }
            Cam.nearClipPlane = Mathf.Lerp(m_BaseNear, 0.05f, sb); transform.SetPositionAndRotation(pos, rot); m_Snap = false;
        }
        static int Ignored(AliContext c) => c.S.Mode == MoveMode.Vehicle ? LayerMask.GetMask(AliLayers.Vehicle) : 0;
        Vector3 Push(Vector3 from, Vector3 by) { float l = by.magnitude; if (l < 1e-4f) return from; return Physics.SphereCast(from, 0.12f, by / l, out RaycastHit h, l, AliLayers.Solid & ~Ignored(m_C), QueryTriggerInteraction.Ignore) ? from + by / l * Mathf.Max(0f, h.distance - 0.02f) : from + by; }
    }
}
