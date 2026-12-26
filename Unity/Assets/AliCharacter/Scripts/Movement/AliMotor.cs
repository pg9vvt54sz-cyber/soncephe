using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Yerde ve havada hareket: hızlanma, eğim, zıplama, düşme, iniş ve gövdenin bakışa dönmesi. Hız hesabı AliSpeedTable'dadır.</summary>
    public class AliMotor : AliModule
    {
        public Vector3 GroundNormal { get; private set; } = Vector3.up;
        public Collider GroundCollider { get; private set; }
        /// <summary>Düşmenin başladığı en yüksek nokta.</summary>
        public float Apex { get; private set; }
        public bool Turning => m_TurnTime < m_TurnLength;
        /// <summary>Yatarken yerinde dönüş hızı (−1..1): sürünme klibi bununla oynar.</summary>
        public float ProneTurn { get; private set; }
        public event Action<LandKind, float> Landed;
        public event Action Jumped;

        Vector3 m_Planar; float m_Vy, m_Coyote, m_JumpWait, m_LandSlow, m_LandTime, m_TurnTime = 1f, m_TurnLength, m_TurnFrom, m_TurnBy, m_RunTime; bool m_JumpedAir; Vector2 m_LastWish;

        public void ResetFall() { Apex = transform.position.y; m_Vy = 0f; m_Planar = Vector3.zero; m_TurnTime = m_TurnLength; }
        /// <summary>Başka bir modülden (araçtan inme, tırmanma, paraşüt) hızla dönüş.</summary>
        public void SetVelocity(Vector3 v) { m_Planar = v.Flat(); m_Vy = v.y; Apex = Mathf.Max(Apex, transform.position.y); }

        public override void OnModeChanged(MoveMode from, MoveMode to)
        {
            if (to != MoveMode.Ground && to != MoveMode.Air) { m_TurnTime = m_TurnLength; m_Planar = Vector3.zero; C.S.Landing = false; return; }
            if (from != MoveMode.Ground && from != MoveMode.Air) { Apex = transform.position.y; if (from != MoveMode.Freefall && from != MoveMode.Parachute) m_Vy = 0f; m_JumpedAir = false; }
        }

        public override void TickMode(float dt)
        {
            C.Stance.Tick(dt);
            if (HandleJump(dt)) return;                                // tırmanma başladı
            Probe(out bool ground, out float gap);
            var t = C.T; bool air = C.S.Mode == MoveMode.Air;
            float speed = TargetSpeed(); Vector3 want = C.WishWorld * speed;

            if (!air)
            {
                float rate = want.sqrMagnitude > m_Planar.sqrMagnitude * 0.98f || Vector3.Dot(want, m_Planar) < 0f ? t.acceleration : t.deceleration;
                if (C.S.Stance == Stance.Prone) rate *= 0.35f;
                m_Planar = Vector3.MoveTowards(m_Planar, want, rate * dt);
                StartStopClips(speed);
            }
            else m_Planar = Vector3.MoveTowards(m_Planar, want.sqrMagnitude > 0.01f ? want.normalized * Mathf.Max(want.magnitude, m_Planar.magnitude) : m_Planar, t.airControl * dt);

            Vector3 move;
            if (!air)
            {
                m_Coyote = ground ? t.coyoteTime : m_Coyote - dt;
                float slope = Vector3.Angle(GroundNormal, Vector3.up);
                if (ground && slope > t.slopeLimit + 1f) { Vector3 down = Vector3.ProjectOnPlane(Vector3.down, GroundNormal).normalized; m_Planar = Vector3.MoveTowards(m_Planar, down.Flat() * 5f, 30f * dt); move = m_Planar + Vector3.down * 6f; }
                else
                {
                    move = ground ? Vector3.ProjectOnPlane(m_Planar, GroundNormal).normalized * m_Planar.magnitude : m_Planar;
                    move += Vector3.down * Mathf.Min(ground ? gap / dt + 1.5f : 3f, 12f);      // basamak ve yokuş aşağı inerken yere yapışır
                }
                m_Vy = 0f; Apex = transform.position.y;
                if (!ground && m_Coyote <= 0f) { C.Owner.SetMode(MoveMode.Air); C.S.Grounded = false; move = m_Planar; }
            }
            else
            {
                m_Vy = Mathf.Max(m_Vy - t.gravity * dt, -t.terminalSpeed); move = m_Planar + Vector3.up * m_Vy; Apex = Mathf.Max(Apex, transform.position.y);
            }

            Vector3 before = transform.position; CollisionFlags hit = C.Body.enabled ? C.Body.Move(move * dt) : CollisionFlags.None; Vector3 real = (transform.position - before) / dt;
            if (air && (hit & CollisionFlags.Above) != 0 && m_Vy > 0f) m_Vy = 0f;
            if (air && m_Vy <= 0.1f) { Probe(out bool land, out float g2); if (C.Body.isGrounded || (land && g2 < 0.06f)) Land(); }
            float flat = real.Flat().magnitude; if (flat < m_Planar.magnitude * 0.5f && !air) m_Planar = Vector3.ClampMagnitude(m_Planar, Mathf.Max(flat, 0.6f));     // duvara dayanınca koşu klibi durur
            C.Velocity = new Vector3(real.x, air ? m_Vy : real.y, real.z);
            C.S.Speed = speed > 0f || air ? Mathf.Min(flat, m_Planar.magnitude + 0.05f) : m_Planar.magnitude; C.S.VerticalSpeed = air ? m_Vy : 0f; C.S.Grounded = C.S.Mode == MoveMode.Ground;
            if (m_LandTime > 0f && (m_LandTime -= dt) <= 0f) C.S.Landing = false;
            m_LandSlow = Mathf.Max(0f, m_LandSlow - dt);
            Face(dt);
        }

        float TargetSpeed()
        {
            if (C.Wish == Vector2.zero) return 0f;
            float v = C.T.speeds.Ground(C.S.Stance, C.S.Gait, C.S.Armed, C.S.Aiming, C.S.Life, C.Wish.x, C.Wish.y);
            v *= C.T.water.WadeFactor(C.Swim.Depth);
            if (C.S.Action == UpperAction.Heal || C.S.Action == UpperAction.Pickup || C.S.Action == UpperAction.Open) v *= 0.45f;
            if (m_LandSlow > 0f) v *= 0.35f;
            if (C.S.Mode == MoveMode.Ground && C.Stance.Changing && (C.S.Stance == Stance.Prone || C.Stance.From == Stance.Prone)) v *= 0.15f;   // yatıp kalkarken kaymaz
            Vector3 dir = C.WishWorld; float up = -Vector3.Dot(dir, GroundNormal); if (up > 0f && C.S.Mode == MoveMode.Ground) v *= 1f - 0.45f * up;     // yokuş yukarı
            return v;
        }

        bool HandleJump(float dt)
        {
            var i = C.Input; m_JumpWait -= dt; if (i == null) return false;
            bool jump = i.Down(AliButton.Jump), climb = i.Down(AliButton.Climb);
            if ((climb || jump) && C.Ladder.TryStart()) return true;
            if (climb || jump) { if (AliRules.CanParkour(C.S) && C.Parkour.TryStart(climb)) return true; }
            if (jump)
            {
                if (C.S.Mode == MoveMode.Ground && C.S.Stance != Stance.Stand) { C.Stance.Press(AliButton.Jump); return false; }
                m_JumpWait = C.T.jumpBuffer;
            }
            if (m_JumpWait > 0f && ((C.S.Mode == MoveMode.Ground && AliRules.CanJump(C.S)) || (C.S.Mode == MoveMode.Air && !m_JumpedAir && m_Coyote > 0f && C.S.Able)) && !C.Stance.Changing) Jump();
            return false;
        }

        void Jump()
        {
            m_JumpWait = 0f; m_Coyote = 0f; m_JumpedAir = true; m_Vy = Mathf.Sqrt(2f * C.T.gravity * C.T.jumpHeight); Apex = transform.position.y;
            bool run = m_Planar.magnitude > 3f; C.Owner.SetMode(MoveMode.Air); C.S.Grounded = false; C.S.VerticalSpeed = m_Vy;
            AliAnim a = C.S.LongGun ? AliAnim.Rifle_Jump_Start : run && C.S.DirY > 0.5f ? AliAnim.Jump_Run : AliAnim.Jump_Start;
            C.Anim.PlayOnce(a, a == AliAnim.Jump_Run ? 1f : 1.6f); Jumped?.Invoke();
        }

        void Land()
        {
            float h = Mathf.Max(0f, Apex - transform.position.y); C.S.VerticalSpeed = 0f; m_Vy = 0f; m_JumpedAir = false; C.S.Grounded = true; C.Owner.SetMode(MoveMode.Ground);
            LandKind k = C.T.fall.Kind(h, m_Planar.magnitude); float d = C.T.fall.Damage(h);
            if (d > 0f) C.Health.Damage(d, HitDirection.Front, true);
            if (k != LandKind.None && C.S.Able)
            {
                bool runOn = k == LandKind.Light && C.Wish != Vector2.zero;            // hafif inişte koşu kesilmez
                if (!runOn) { AliAnim a = AliAnimResolver.Land(k, C.S.LongGun); C.Anim.PlayOnce(a, k == LandKind.Roll ? 1.25f : 1f, true); C.S.Landing = true; m_LandTime = k == LandKind.Light ? 0.25f : 0.55f; if (k == LandKind.Hard) m_LandSlow = 0.6f; }
            }
            Landed?.Invoke(k, h);
        }

        void StartStopClips(float speed)
        {
            bool stand = C.S.Stance == Stance.Stand && !C.S.Aiming && !C.S.Firing && C.S.Life == LifeState.Healthy; bool rifle = C.S.LongGun; float now = m_Planar.magnitude;
            if (speed > 3f) m_RunTime += Time.deltaTime;
            if (stand && speed > 3f && now < 0.8f && C.Wish.y > 0.7f && m_LastWish == Vector2.zero) C.Anim.PlayOnce(rifle ? AliAnim.Rifle_Run_Start : AliAnim.Run_Start, 1.5f);
            else if (stand && speed == 0f && m_LastWish != Vector2.zero && now > 3.4f && m_RunTime > 0.5f && m_LastWish.y > 0.7f) C.Anim.PlayOnce(rifle ? AliAnim.Rifle_Run_Stop : AliAnim.Run_Stop, 1.35f);
            else if (stand && speed > 3f && now > 3.4f && Vector2.Dot(C.Wish, m_LastWish) < -0.6f) C.Anim.PlayOnce(rifle ? AliAnim.Rifle_Run_Turn180 : AliAnim.Run_Turn180, 1.6f);
            if (speed == 0f) m_RunTime = 0f;
            m_LastWish = C.Wish;
        }

        void Probe(out bool ground, out float gap)
        {
            float r = C.Body.radius * 0.92f, reach = C.S.Mode == MoveMode.Air ? 0.08f : C.T.stepOffset + 0.05f; Vector3 o = transform.position + Vector3.up * (r + 0.12f);
            if (Physics.SphereCast(o, r, Vector3.down, out RaycastHit h, 0.12f + reach, AliLayers.Solid, QueryTriggerInteraction.Ignore))
            {
                ground = true; gap = Mathf.Max(0f, h.distance - 0.12f); GroundCollider = h.collider;
                // küre kenara değince normal yanıltır; tam alttan ışınla düzeltilir
                GroundNormal = Physics.Raycast(new Vector3(transform.position.x, o.y, transform.position.z), Vector3.down, out RaycastHit c, r + 0.2f + reach, AliLayers.Solid, QueryTriggerInteraction.Ignore) ? c.normal : h.normal;
            }
            else { ground = false; gap = 0f; GroundCollider = null; GroundNormal = Vector3.up; }
        }

        void Face(float dt)
        {
            float now = transform.eulerAngles.y, off = Mathf.DeltaAngle(now, C.Yaw); ProneTurn = 0f;
            if (C.S.Life == LifeState.Dead || C.S.Reviving) return;
            if (C.S.Stance == Stance.Prone || C.S.Life == LifeState.Knocked)
            {
                float step = Mathf.Clamp(off, -C.T.proneFaceSpeed * dt, C.T.proneFaceSpeed * dt); if (Mathf.Abs(off) > 2f) { ProneTurn = Mathf.Sign(off) * Mathf.InverseLerp(2f, 15f, Mathf.Abs(off)); Turn(now + step); }
                return;
            }
            if (C.S.Moving || C.S.Firing || C.S.Mode == MoveMode.Air || C.Lean.Side != 0) { m_TurnTime = m_TurnLength; Turn(now + off * AliMath.Damp(C.T.faceSpeed, dt)); return; }
            if (Turning)
            {
                m_TurnTime += dt * (Mathf.Abs(off) > 130f ? 1.7f : 1f); Turn(m_TurnFrom + m_TurnBy * AliMath.Smooth(m_TurnTime / m_TurnLength)); return;
            }
            float limit = C.S.Aiming ? C.T.aimTurnThreshold : C.T.turnThreshold;
            if (Mathf.Abs(off) < limit) return;
            AliAnim a = AliAnimResolver.Turn(C.S, off); float len = C.Anim.Length(a);      // klip ayakları tam 90/180° döndürür; kök aynı eğriyle dönünce ayak kaymaz
            m_TurnFrom = now; m_TurnBy = Mathf.Sign(off) * (Mathf.Abs(off) > 135f ? 180f : 90f); m_TurnTime = 0f; m_TurnLength = len / 1.35f; C.Anim.PlayOnce(a, 1.35f);
        }
        void Turn(float y) => transform.rotation = Quaternion.Euler(0f, y, 0f);
    }
}
