using UnityEngine;

namespace AliCharacter
{
    /// <summary>
    /// Akıllı tırmanma. Önündeki engelin yüksekliğini, kalınlığını, üst boşluğunu ve arka zeminini ölçer; ParkourRules hareketi seçer.
    /// Kök, engelin ölçüsüne göre çizilen yolda gider (hedef eşleme); eller kenara IK ile oturur. Bitince silah ve duruş geri gelir.
    /// </summary>
    public class AliParkour : AliModule
    {
        public ParkourKind Kind { get; private set; }
        /// <summary>Ellerin kenardaki yeri ve ağırlığı (el IK).</summary>
        public Vector3 LeftHand { get; private set; }
        public Vector3 RightHand { get; private set; }
        public Quaternion HandRotation { get; private set; } = Quaternion.identity;
        public float HandWeight { get; private set; }
        /// <summary>Son ölçüm (test sahnesi ve düğme göstermek için).</summary>
        public ParkourKind Preview { get; private set; }

        bool m_FromWater; struct Probe { public Vector3 Top, Normal, Forward; public float Height, Depth, Above, Drop; public ParkourKind Kind; }
        const float Reach = 1.98f, WallGap = 0.34f, HangGap = 0.52f;
        Vector3 m_P0, m_Edge, m_End; Quaternion m_R0, m_R1; float m_T, m_Len; Probe m_P; Vector3 m_KeepSpeed; float m_NextLook; Stance m_EndStance;

        void Update() { if (C == null || Time.time < m_NextLook || C.S.Mode == MoveMode.Parkour) return; m_NextLook = Time.time + 0.15f; Preview = AliRules.CanParkour(C.S) && Measure(out Probe p) ? p.Kind : ParkourKind.None; }

        public bool TryStart(bool forced)
        {
            if (!Measure(out Probe p) || p.Kind == ParkourKind.None) return false;
            if (!forced && p.Kind == ParkourKind.ClimbLow && p.Height < C.T.jumpHeight * 0.75f && C.S.Speed < 1f) return false;      // alçak basamakta zıplama düğmesi normal zıplar
            Begin(p); return true;
        }

        bool Measure(out Probe p)
        {
            p = default; var r = C.T.parkour; Vector3 feet = transform.position, fwd = C.Wish != Vector2.zero ? C.WishWorld : transform.forward; float dist = 0.62f + C.S.Speed * 0.1f;
            if (!Physics.CapsuleCast(feet + Vector3.up * (r.stepHeight + 0.2f), feet + Vector3.up * 1.7f, 0.18f, fwd, out RaycastHit wall, dist + 0.2f, AliLayers.Solid, QueryTriggerInteraction.Ignore) || wall.normal.y > 0.5f || wall.normal.y < -0.4f || wall.rigidbody != null) return false;
            Vector3 n = wall.normal.Flat().normalized; if (Vector3.Dot(-n, fwd) < 0.45f) return false;
            p.Normal = n; p.Forward = -n; bool found = false;
            foreach (float inset in s_Insets) foreach (float up in s_Starts)          // alçaktan yukarı: pencere, duvarın tepesinden önce görülür; dar içeri payı ince çit içindir
            {
                if (found) break; Vector3 at = wall.point - n * inset;
                float y = up <= 0f ? r.hangMax + 0.35f : up; Vector3 from = new Vector3(feet.x, feet.y + y, feet.z), to = new Vector3(at.x, feet.y + y, at.z);
                if (Physics.Raycast(feet + Vector3.up * 0.5f, Vector3.up, y - 0.5f, AliLayers.Solid, QueryTriggerInteraction.Ignore) || Physics.Linecast(from, to, AliLayers.Solid, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.SphereCast(to, 0.07f, Vector3.down, out RaycastHit top, y - r.stepHeight, AliLayers.Solid, QueryTriggerInteraction.Ignore) || top.normal.y < 0.7f || top.distance <= 0f) continue;
                p.Top = new Vector3(wall.point.x, top.point.y, wall.point.z); found = true;
            }
            if (!found) return false;
            p.Height = p.Top.y - feet.y; Vector3 e = p.Top + p.Forward * 0.14f + Vector3.up * 0.04f;
            p.Above = Physics.SphereCast(e + Vector3.up * 0.12f, 0.1f, Vector3.up, out RaycastHit roof, 2.2f, AliLayers.Solid, QueryTriggerInteraction.Ignore) ? roof.distance + 0.26f : 9f;
            p.Depth = 9f; p.Drop = -1f;
            for (float d = 0.2f; d < 1.6f; d += 0.2f)
            {
                Vector3 q = p.Top + p.Forward * d + Vector3.up * 0.3f; if (Physics.Raycast(q, Vector3.down, 0.5f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) continue;
                p.Depth = d; if (Physics.Raycast(q + p.Forward * 0.35f, Vector3.down, out RaycastHit far, 6f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) p.Drop = far.distance - 0.3f; break;
            }
            p.Kind = r.Choose(p.Height, p.Depth, p.Above, p.Drop, C.S.Speed > 3f);
            if (p.Kind == ParkourKind.None) return false;
            if (p.Kind == ParkourKind.Vault || p.Kind == ParkourKind.Window) return C.Stance.Fits(End(p), p.Kind == ParkourKind.Window ? C.T.crouchHeight : C.T.standHeight);
            return p.Kind == ParkourKind.LedgeHang || C.Stance.Fits(End(p), p.Above < C.T.standHeight ? C.T.crouchHeight : C.T.standHeight);
        }
        static readonly float[] s_Starts = { 1.45f, 1.95f, 0f }, s_Insets = { 0.14f, 0.05f };

        Vector3 End(in Probe p) => p.Kind == ParkourKind.Vault || p.Kind == ParkourKind.Window ? p.Top + p.Forward * (p.Depth + 0.5f) + Vector3.down * Mathf.Min(p.Drop, 1.4f) : p.Top + p.Forward * Inner(p) + Vector3.up * 0.02f;
        static float Inner(in Probe p) => p.Depth > 8f ? 0.5f : Mathf.Clamp(p.Depth * 0.5f, 0.1f, 0.5f);      // dar tepede kenardan aşırılmaz

        /// <summary>Merdivenin tepesinden zemine çıkış.</summary>
        public bool FromLadder(Vector3 edge, Vector3 forward)
        {
            var p = new Probe { Top = edge, Normal = -forward, Forward = forward, Height = edge.y - transform.position.y, Depth = 9f, Above = 9f, Drop = -1f, Kind = ParkourKind.ClimbOnto }; if (!C.Stance.Fits(End(p), C.T.standHeight)) return false; Begin(p); return true;
        }

        void Begin(in Probe p)
        {
            m_P = p; Kind = p.Kind; m_T = 0f; m_P0 = transform.position; m_R0 = transform.rotation; m_R1 = Quaternion.LookRotation(p.Forward); m_Edge = p.Top; m_End = End(p); m_KeepSpeed = C.Velocity.Flat(); m_EndStance = p.Above < C.T.standHeight || Kind == ParkourKind.Window && !C.Stance.Fits(m_End, C.T.standHeight) ? Stance.Crouch : Stance.Stand;
            C.S.Stance = Stance.Stand; C.S.Climbing = Kind != ParkourKind.Vault && Kind != ParkourKind.Window; C.S.Hanging = false; C.Body.enabled = false; m_FromWater = C.S.Mode == MoveMode.Swim; C.Owner.SetMode(MoveMode.Parkour);
            Vector3 side = Vector3.Cross(Vector3.up, p.Forward); LeftHand = m_Edge - side * 0.21f + p.Forward * 0.05f; RightHand = m_Edge + side * 0.21f + p.Forward * 0.05f; HandRotation = m_R1;
            AliAnim a; float speed;
            switch (Kind)
            {
                case ParkourKind.Vault: a = AliAnim.Vault; speed = 1.75f; break;
                case ParkourKind.Window: a = AliAnim.Window; speed = 0.95f; break;
                case ParkourKind.ClimbLow: a = AliAnim.Climb_Low; speed = 0.95f; break;
                case ParkourKind.ClimbOnto: a = AliAnim.Climb_Onto; speed = 1.1f; break;
                case ParkourKind.ClimbWall: a = AliAnim.Climb_Wall; speed = 1.55f; break;
                default: a = AliAnim.Hang_Idle; speed = 1f; m_Len = 0.32f; C.Anim.PlayLoop(a); return;
            }
            if (m_FromWater && (Kind == ParkourKind.ClimbLow || Kind == ParkourKind.ClimbOnto)) { a = AliAnim.Water_Exit; speed = 1.15f; }
            m_Len = C.Anim.Length(a) / speed; C.Anim.PlayOnce(a, speed, true);
        }

        public override void TickMode(float dt)
        {
            C.S.Speed = 0f; C.S.VerticalSpeed = 0f; m_T += dt; float t = Mathf.Clamp01(m_T / m_Len); transform.rotation = Quaternion.Slerp(m_R0, m_R1, AliMath.Smooth(t * 4f)); C.Yaw = Mathf.LerpAngle(C.Yaw, m_R1.eulerAngles.y, C.S.Hanging ? 0f : AliMath.Damp(3f, dt));
            if (Kind == ParkourKind.LedgeHang) { Hang(t, dt); return; }
            Vector3 stand = m_Edge - m_P.Forward * WallGap; stand.y = m_P0.y; Vector3 p;
            if (Kind == ParkourKind.Vault || Kind == ParkourKind.Window)
            {
                float over = m_Edge.y - (Kind == ParkourKind.Window ? 0.3f : 0.5f); float x = Mathf.InverseLerp(0.05f, 0.92f, t); Vector3 flat = Vector3.Lerp(m_P0, m_End, x); float mid = AliMath.Smooth(t / 0.38f), down = AliMath.Smooth((t - 0.55f) / 0.4f);
                p = new Vector3(flat.x, Mathf.Lerp(Mathf.Lerp(m_P0.y, over, mid), m_End.y, down), flat.z); HandWeight = Window(t, 0.12f, 0.24f, 0.45f, 0.6f);
            }
            else
            {
                bool high = Kind == ParkourKind.ClimbWall; float a = high ? 0.22f : 0.08f, b = high ? 0.66f : 0.6f, rise = AliMath.Smooth((t - a) / (b - a)), fwd = AliMath.Smooth((t - (b - 0.2f)) / 0.38f);
                Vector3 near = Vector3.Lerp(m_P0, stand, AliMath.Smooth(t / 0.18f)), flat = Vector3.Lerp(near, m_End, fwd); p = new Vector3(flat.x, Mathf.Lerp(m_P0.y, m_End.y, rise), flat.z); HandWeight = Window(t, a * 0.6f, a + 0.1f, b - 0.12f, b + 0.05f);
            }
            transform.position = p;
            if (t >= 1f) Finish(Kind == ParkourKind.Vault ? m_P.Forward * Mathf.Min(m_KeepSpeed.magnitude, 4f) : Vector3.zero);
        }

        void Hang(float t, float dt)
        {
            Vector3 hang = m_Edge - m_P.Forward * HangGap; hang.y = m_Edge.y - Reach; C.S.Hanging = t >= 1f; HandWeight = AliMath.Smooth(t);
            transform.position = t < 1f ? Vector3.Lerp(m_P0, hang, AliMath.Smooth(t)) : hang; if (t < 1f || C.Input == null) return;
            bool up = C.Input.Down(AliButton.Jump) || C.Input.Down(AliButton.Climb) || C.Input.Move.y > 0.75f, down = C.Input.Down(AliButton.Crouch) || C.Input.Down(AliButton.Prone) || C.Input.Move.y < -0.75f; float x = C.Input.Move.x;
            if (down) { Finish(Vector3.zero, false); return; }
            if (up && C.Stance.Fits(m_Edge + m_P.Forward * Inner(m_P) + Vector3.up * 0.02f, C.T.crouchHeight)) { m_P0 = hang; m_R0 = m_R1; m_T = 0f; Kind = ParkourKind.ClimbWall; m_End = m_Edge + m_P.Forward * Inner(m_P) + Vector3.up * 0.02f; m_Len = C.Anim.Length(AliAnim.Ledge_Up) / 1.15f; C.S.Hanging = false; C.Anim.PlayOnce(AliAnim.Ledge_Up, 1.15f, true); return; }
            if (Mathf.Abs(x) > 0.4f)
            {
                Vector3 s = Vector3.Cross(Vector3.up, m_P.Forward) * (Mathf.Sign(x) * 0.75f * dt), e = m_Edge + s, probe = e + Vector3.Cross(Vector3.up, m_P.Forward) * (Mathf.Sign(x) * 0.3f) + m_P.Forward * 0.14f + Vector3.up * 0.3f;       // kenar sürüyorsa yana kay
                if (Physics.Raycast(probe, Vector3.down, out RaycastHit h, 0.6f, AliLayers.Solid, QueryTriggerInteraction.Ignore) && Mathf.Abs(h.point.y - m_Edge.y) < 0.12f && !Physics.CheckSphere(hang + s * 12f + Vector3.up, 0.2f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) { m_Edge = e; LeftHand += s; RightHand += s; }
            }
        }

        static float Window(float t, float a, float b, float c, float d) => AliMath.Smooth((t - a) / (b - a)) * (1f - AliMath.Smooth((t - c) / (d - c)));

        void Finish(Vector3 v, bool ground = true)
        {
            HandWeight = 0f; Kind = ParkourKind.None; C.S.Climbing = C.S.Hanging = false; C.Body.enabled = true; Physics.SyncTransforms(); C.S.Stance = m_EndStance; C.Owner.SetMode(ground ? MoveMode.Ground : MoveMode.Air); C.S.Grounded = ground; C.Motor.ResetFall(); C.Motor.SetVelocity(v);
        }
        /// <summary>Vurulup düşünce tırmanma yarıda kesilir.</summary>
        public void Abort() { if (C.S.Mode == MoveMode.Parkour) { m_EndStance = Stance.Stand; Finish(Vector3.zero, false); } }
    }
}
