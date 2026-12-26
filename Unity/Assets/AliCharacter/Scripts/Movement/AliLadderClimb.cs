using UnityEngine;

namespace AliCharacter
{
    /// <summary>
    /// Merdiven: tırman düğmesiyle dipten, tepeden ya da sudan tutunur. Çubuk yukarı/aşağı çıkar iner, tam ileri hızlı çıkar, zıpla geri atlar, çömel bırakır.
    /// Tepede var olan üstüne çıkma hareketi oynar. Silah sırta gider, inince geri gelir.
    /// </summary>
    public class AliLadderClimb : AliModule
    {
        public AliLadder Current { get; private set; }
        public AliLadder Near { get; private set; }
        /// <summary>Ayakların merdiven dibine göre yüksekliği.</summary>
        public float Height { get; private set; }
        public float Speed { get; private set; }
        public Vector3 LeftHand { get; private set; }
        public Vector3 RightHand { get; private set; }
        public float HandWeight { get; private set; }
        public bool Entering => m_T < 1f;
        float m_T = 1f, m_Len, m_Next; bool m_FromTop, m_NearTop; Vector3 m_P0; Quaternion m_R0;

        void Update() { if (C == null || Time.time < m_Next) return; m_Next = Time.time + 0.15f; Near = AliRules.CanLadder(C.S) ? Find(out m_NearTop) : null; }

        AliLadder Find(out bool top)
        {
            top = false; AliLadder best = null; float d = float.MaxValue; Vector3 p = C.Root.position, face = C.YawRotation * Vector3.forward;
            foreach (var l in AliLadder.All) { if (!l.CanGrab(p, face, C.T.ladder.Top(l.height), out bool t)) continue; float k = (l.At(t ? l.height : 0f, 0f) - p).Flat().sqrMagnitude; if (k < d) { d = k; best = l; top = t; } } return best;
        }

        public bool TryStart()
        {
            if (!AliRules.CanLadder(C.S)) return false; var l = Find(out bool top); if (l == null) return false; var r = C.T.ladder; float h = top ? r.Top(l.height) : Mathf.Clamp(C.Root.position.y - l.transform.position.y, 0f, r.Top(l.height));
            Vector3 to = l.At(h, r.stand); float rad = C.T.radius * 0.8f; if (Physics.CheckCapsule(to + Vector3.up * (rad + 0.1f), to + Vector3.up * 1.5f, rad, AliLayers.Solid, QueryTriggerInteraction.Ignore)) return false;      // önünde engel var
            Current = l; Height = h; Speed = 0f; m_FromTop = top; m_T = 0f; m_Len = top ? 0.8f : 0.28f; m_P0 = C.Root.position; m_R0 = C.Root.rotation; HandWeight = 0f; C.S.Stance = Stance.Stand; C.S.Landing = false; C.S.Grounded = false; C.S.VerticalSpeed = 0f; C.Body.enabled = false; C.Owner.SetMode(MoveMode.Ladder); Hands(); return true;
        }

        public override void TickMode(float dt)
        {
            if (Current == null || !Current.isActiveAndEnabled) { Release(false, Vector3.zero); return; } var l = Current; var r = C.T.ladder; var i = C.Input; Quaternion face = Quaternion.LookRotation(l.Forward.Flat()); C.Velocity = Vector3.up * Speed; C.S.Grounded = false;
            if (Entering)
            {
                m_T = Mathf.Min(1f, m_T + dt / m_Len); C.Yaw = Mathf.LerpAngle(C.Yaw, face.eulerAngles.y, AliMath.Damp(6f, dt)); C.Root.rotation = Quaternion.Slerp(m_R0, face, AliMath.Smooth(m_T * (m_FromTop ? 1.6f : 1f))); Vector3 to = l.At(Height, r.stand);
                if (m_FromTop) { Vector3 over = l.At(l.height + 0.05f, r.stand); float a = AliMath.Smooth(m_T / 0.55f), b = AliMath.Smooth((m_T - 0.5f) / 0.5f); Vector3 p = Vector3.Lerp(m_P0, over, a); p.y = Mathf.Lerp(p.y, to.y, b); C.Root.position = p; HandWeight = b; }       // önce kenardan dışarı, sonra aşağı: zeminin içinden geçmez
                else { C.Root.position = Vector3.Lerp(m_P0, to, AliMath.Smooth(m_T)); HandWeight = AliMath.Smooth(m_T); } Hands(); return;
            }
            float y = i != null ? i.Move.y : 0f, want = r.Speed(y, i != null && i.Gait == Gait.Sprint), top = r.Top(l.height);
            if (want > 0f && Physics.Raycast(C.Root.position + Vector3.up * 1.5f, Vector3.up, 0.45f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) want = 0f;       // başının üstü kapalı
            Speed = Mathf.MoveTowards(Speed, want, 7f * dt); Height += Speed * dt;
            if (i != null && i.Down(AliButton.Jump)) { C.Yaw = Mathf.Repeat(face.eulerAngles.y + 180f, 360f); Release(false, -l.Forward * 2.8f + Vector3.up * 2.2f); return; } if (i != null && (i.Down(AliButton.Crouch) || i.Down(AliButton.Climb))) { Release(false, Vector3.zero); return; }
            if (Height >= top) { Height = top; Speed = Mathf.Min(0f, Speed); C.Root.position = l.At(top, r.stand); if (want > 0f && l.topExit && C.Parkour.FromLadder(l.Edge, l.Forward.Flat().normalized)) return; }
            if (Height <= 0f) { Height = 0f; if (want < 0f) { C.Root.position = l.At(0.02f, r.stand); Release(true, Vector3.zero); return; } Speed = Mathf.Max(0f, Speed); }
            C.Root.SetPositionAndRotation(l.At(Height, r.stand), face); C.S.Speed = Mathf.Abs(Speed); if (want < 0f && C.Swim.Depth > C.T.water.floatDepth) { Leave(MoveMode.Swim); return; } Hands();      // inerken su derinleşince yüzer
        }

        void Hands()
        {
            var l = Current; Vector3 side = l.transform.right * Mathf.Min(0.18f, l.width * 0.4f); float a = LadderRules.Hand(Height, true, out float sa), b = LadderRules.Hand(Height, false, out float sb);
            LeftHand = l.At(Mathf.Min(a, l.height), 0.06f + 0.09f * sa) - side; RightHand = l.At(Mathf.Min(b, l.height), 0.06f + 0.09f * sb) + side;      // hedef bilektir, basamağın biraz önünde
        }

        public void Release(bool ground, Vector3 v) { if (C.S.Mode != MoveMode.Ladder) return; C.S.Grounded = ground; Leave(ground ? MoveMode.Ground : MoveMode.Air); C.Motor.ResetFall(); C.Motor.SetVelocity(v); }
        void Leave(MoveMode to) { C.Body.enabled = true; Physics.SyncTransforms(); C.Owner.SetMode(to); }
        public override void OnModeChanged(MoveMode from, MoveMode to) { if (from != MoveMode.Ladder) return; Current = null; HandWeight = 0f; Speed = 0f; m_T = 1f; C.S.Speed = 0f; m_Next = Time.time + 0.4f; }
    }
}
