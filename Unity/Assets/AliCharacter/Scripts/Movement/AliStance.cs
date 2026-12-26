using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Ayakta/çömelme/yatma. Yalnız kendi düğmeleri ve zıplama değiştirir; depar düğmesi buraya hiç gelmez. Kapsül ve tavan denetimi de buradadır.</summary>
    public class AliStance : AliModule
    {
        public Stance From { get; private set; }
        public bool Changing => m_Left > 0f;
        public event Action<Stance, Stance> Changed;
        static readonly Collider[] s_Hits = new Collider[8];
        float m_Left, m_Height, m_Bottom; Quaternion m_Tilt = Quaternion.identity;

        public override void Init(AliContext c) { base.Init(c); m_Height = c.T.standHeight; c.Body.radius = c.T.radius; c.Body.slopeLimit = c.T.slopeLimit; c.Body.stepOffset = c.T.stepOffset; c.Body.minMoveDistance = 0f; Fit(m_Height); }

        public void Tick(float dt)
        {
            m_Left -= dt;
            if (C.Input != null) { if (C.Input.Down(AliButton.Crouch)) Press(AliButton.Crouch); if (C.Input.Down(AliButton.Prone)) Press(AliButton.Prone); }
            if (C.S.Stance == Stance.Prone && C.Swim.Depth > 0.45f) Set(Stance.Crouch); if (C.S.Stance == Stance.Crouch && C.Swim.Depth > 0.95f) Set(Stance.Stand);
        }

        void LateUpdate() { if (C == null) return; Capsule(Time.deltaTime); Tilt(Time.deltaTime); }

        public void Press(AliButton b)
        {
            if (!AliRules.CanChangeStance(C.S) || (Changing && (C.S.Stance == Stance.Prone || From == Stance.Prone))) return;
            Set(AliRules.Press(C.S.Stance, b, HighestFit()));
        }

        public void Set(Stance to, bool animate = true)
        {
            Stance from = C.S.Stance; if (from == to) return;
            From = from; C.S.Stance = to; bool prone = from == Stance.Prone || to == Stance.Prone; AliAnim a = AliAnimResolver.StanceChange(from, to);
            m_Left = prone ? C.Anim.Length(a) / 1.25f : C.T.stanceTime;
            if (animate && C.S.Mode == MoveMode.Ground && (prone || !C.S.Moving)) C.Anim.PlayOnce(a, prone ? 1.25f : 1.3f, true);
            Changed?.Invoke(from, to);
        }

        /// <summary>Başın üstündeki boşluğa göre kalkılabilen en yüksek duruş.</summary>
        public Stance HighestFit() => Fits(C.T.standHeight) ? Stance.Stand : Fits(C.T.crouchHeight) ? Stance.Crouch : Stance.Prone;
        public bool Fits(float height) => Fits(transform.position, height);
        public bool Fits(Vector3 feet, float height)
        {
            float r = C.T.radius * 0.9f; int n = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * (r + 0.08f), feet + Vector3.up * Mathf.Max(r + 0.09f, height - r), r, s_Hits, AliLayers.Solid, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (s_Hits[i] != C.Body && !s_Hits[i].transform.IsChildOf(transform)) return false;
            return true;
        }

        void Capsule(float dt)
        {
            float want = C.S.Life == LifeState.Knocked || C.S.Life == LifeState.Dead || C.S.Stance == Stance.Prone ? C.T.proneHeight : C.S.Stance == Stance.Crouch ? C.T.crouchHeight : C.S.Mode == MoveMode.Swim || C.S.Mode == MoveMode.Dive ? 1.1f : C.T.standHeight;
            float bottom = C.S.Mode == MoveMode.Swim || C.S.Mode == MoveMode.Dive ? C.T.water.floatDepth - 0.85f : 0f;
            if (Mathf.Abs(want - m_Height) < 0.002f && bottom == m_Bottom) return; m_Bottom = bottom;
            m_Height = Mathf.MoveTowards(m_Height, want, dt * 5.5f); Fit(m_Height);
        }
        void Fit(float h) { C.Body.height = h; C.Body.center = new Vector3(0f, m_Bottom + h * 0.5f + 0.01f, 0f); }

        /// <summary>Yatarken gövde zemine yaslanır: öne ve arkaya birer ışın.</summary>
        void Tilt(float dt)
        {
            if (C.Model == null) return; Quaternion want = Quaternion.identity;
            if (C.S.Mode == MoveMode.Ground && (C.S.Stance == Stance.Prone || C.S.Life == LifeState.Knocked || C.S.Life == LifeState.Dead))
            {
                Vector3 p = transform.position + Vector3.up * 0.7f, f = transform.forward * 0.75f; float a = 0f, b = 0f; bool A = Physics.Raycast(p + f, Vector3.down, out RaycastHit h1, 1.6f, AliLayers.Solid, QueryTriggerInteraction.Ignore), B = Physics.Raycast(p - f, Vector3.down, out RaycastHit h2, 1.6f, AliLayers.Solid, QueryTriggerInteraction.Ignore);
                if (A) a = h1.point.y - transform.position.y; if (B) b = h2.point.y - transform.position.y;
                if (A && B) { float pitch = -Mathf.Atan2(a - b, 1.5f) * Mathf.Rad2Deg, roll = Vector3.SignedAngle(Vector3.up, Vector3.ProjectOnPlane(C.Motor.GroundNormal, transform.forward), transform.forward); want = Quaternion.Euler(Mathf.Clamp(pitch, -40f, 40f), 0f, 0f) * Quaternion.AngleAxis(Mathf.Clamp(roll, -30f, 30f), Vector3.forward); }
            }
            m_Tilt = Quaternion.Slerp(m_Tilt, want, AliMath.Damp(10f, dt)); C.Model.localRotation = m_Tilt;
        }
    }
}
