using UnityEngine;

namespace AliCharacter
{
    /// <summary>Sağa/sola eğilme (peek): gövde katmanı ve kamera birlikte gider, duvara giremez. Joystick'in sağ-sol yürüyüşünden ayrıdır.</summary>
    public class AliLean : AliModule
    {
        readonly LeanLogic m_Logic = new LeanLogic();
        public float Value => m_Logic.Value;
        public int Side => m_Logic.Side;
        public bool Toggle { get => C.T.leanToggle; set => C.T.leanToggle = value; }

        public void Tick(float dt)
        {
            var i = C.Input; m_Logic.Toggle = C.T.leanToggle; m_Logic.Time = C.T.leanTime; if (i == null) return;
            bool l = i.Held(AliButton.LeanLeft), r = i.Held(AliButton.LeanRight), ok = AliRules.CanLean(C.S); float rl = 1f, rr = 1f;
            if (ok && (l || m_Logic.Side < 0)) rl = Room(-1f); if (ok && (r || m_Logic.Side > 0)) rr = Room(1f);
            m_Logic.Tick(i.Down(AliButton.LeanLeft), i.Down(AliButton.LeanRight), l, r, ok, rl, rr, dt);
        }
        float Room(float side)
        {
            float reach = C.T.leanCamera + 0.12f; Vector3 o = transform.position + Vector3.up * (C.S.Stance == Stance.Crouch ? 1.05f : 1.5f), d = C.YawRotation * Vector3.right * side;
            return Physics.SphereCast(o, 0.13f, d, out RaycastHit h, reach, AliLayers.Solid, QueryTriggerInteraction.Ignore) ? Mathf.Clamp01((h.distance - 0.05f) / reach) : 1f;
        }
    }
}
