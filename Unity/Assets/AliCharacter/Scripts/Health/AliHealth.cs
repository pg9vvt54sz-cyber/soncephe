using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Can, vurulma tepkisi, düşme, kaldırılma, ölüm, ragdoll. Ölünce girdi AliRules üzerinden kapanır.</summary>
    public class AliHealth : AliModule, IAliDamageable
    {
        public bool useRagdoll = true; public AliRagdoll ragdoll; public HealthLogic Logic => C.T.health;
        public event Action<float> Damaged; public event Action<LifeState> LifeChanged;
        HitDirection m_From; float m_Up, m_RagdollIn = -1f, m_FlinchWait; Vector3 m_Push;
        public override void Init(AliContext c) { base.Init(c); Logic.Reset(); c.T.oxygen.left = c.T.oxygen.capacity; }

        public void TakeHit(in AliHit h)
        {
            float a = Vector3.SignedAngle(C.Root.forward, -h.Direction.Flat(), Vector3.up); m_Push = h.Direction * (h.Explosion ? 5f : 2f); float top = h.Point.y - C.Root.position.y; Damage(h.Damage, Mathf.Abs(a) < 50f ? HitDirection.Front : Mathf.Abs(a) > 130f ? HitDirection.Back : a > 0f ? HitDirection.Right : HitDirection.Left, false, C.S.Stance == Stance.Stand && top > 1.52f);
        }

        public void Damage(float d, HitDirection from, bool silent = false, bool head = false)
        {
            if (d <= 0f || !C.S.Alive) return; LifeState before = Logic.state; m_From = from; Logic.canBeKnocked = C.S.Mode == MoveMode.Ground || C.S.Mode == MoveMode.Vehicle || C.S.Mode == MoveMode.Parkour || C.S.Mode == MoveMode.Ladder || C.S.Mode == MoveMode.Air; Logic.Damage(head ? d * 1.8f : d); Damaged?.Invoke(d);
            if (Logic.state == before || Logic.state == LifeState.Injured || Logic.state == LifeState.Healthy) { if (!silent && C.S.Able && m_FlinchWait <= 0f) { m_FlinchWait = 0.22f; if (d >= 45f && C.S.Mode == MoveMode.Ground && C.S.Stance == Stance.Stand && !C.S.Moving && C.S.Action == UpperAction.None) C.Anim.PlayOnce(AliAnim.Hit_Heavy, 1.2f); else C.Anim.Flinch(from, head); } } Sync(before);
        }
        public void Heal(float a) { LifeState b = Logic.state; Logic.Heal(a); Sync(b); }

        /// <summary>Takım arkadaşı ya da sağlık noktası yaralıyı kaldırır.</summary>
        public void GetRevived() { LifeState b = Logic.state; if (!Logic.Revive()) return; Sync(b); }

        public void Tick(float dt)
        {
            m_FlinchWait -= dt; LifeState b = Logic.state; Logic.Tick(dt, false); float drown = C.T.oxygen.Tick(C.S.Mode == MoveMode.Dive, dt); if (drown > 0f) Damage(drown, HitDirection.Front, true); Sync(b);
            if (m_Up > 0f && (m_Up -= dt) <= 0f) { C.S.Reviving = false; C.Weapons.Refresh(); } if (m_RagdollIn > 0f && (m_RagdollIn -= dt) <= 0f && useRagdoll && ragdoll != null) ragdoll.Activate(C.Velocity + m_Push);
        }

        void Sync(LifeState before)
        {
            LifeState now = Logic.state; C.S.Life = now; if (now == before) return;
            if (now == LifeState.Knocked)
            {
                Free(); C.S.Reviving = false; C.S.Stance = Stance.Stand; C.S.Climbing = false; C.Weapons.Refresh(); C.Anim.PlayOnce(AliAnim.Knock_Down, 1.2f, true);
            }
            else if (before == LifeState.Knocked && now != LifeState.Dead) { C.S.Reviving = true; float l = C.Anim.Length(AliAnim.Knocked_GetUp) / 1.2f; m_Up = l; C.S.Stance = C.Stance.HighestFit() == Stance.Stand ? Stance.Stand : Stance.Crouch; C.Anim.PlayOnce(AliAnim.Knocked_GetUp, 1.2f, true); }
            else if (now == LifeState.Dead)
            {
                bool prone = C.S.Stance == Stance.Prone; Free(); C.S.Reviving = false; C.Weapons.Refresh(); if (C.Input != null) C.Input.Stick.SetAutoRun(false);
                if (before == LifeState.Knocked || prone) m_RagdollIn = 0.02f; else { AliAnim a = AliAnimResolver.Death(m_From, false); C.Anim.PlayOnce(a, 1.1f, true, true); m_RagdollIn = C.S.Mode == MoveMode.Ground ? C.Anim.Length(a) * 0.45f : 0.02f; }
            }
            LifeChanged?.Invoke(now);
        }
        void Free() { if (C.S.Mode == MoveMode.Vehicle) C.Vehicle.ForceExit(); if (C.S.Mode == MoveMode.Parkour) C.Parkour.Abort(); if (C.S.Mode == MoveMode.Ladder) C.Ladder.Release(false, Vector3.zero); }

        public void Respawn(Vector3 p, float yaw)
        {
            if (ragdoll != null) ragdoll.Deactivate(); m_RagdollIn = -1f; m_Up = 0f; Logic.Reset(); C.T.oxygen.left = C.T.oxygen.capacity; C.S.Life = LifeState.Healthy; C.S.Reviving = C.S.Climbing = C.S.Hanging = C.S.Landing = false; C.S.Stance = Stance.Stand; C.Parachute.Drop(); C.Anim.StopOnce(); if (C.S.Mode != MoveMode.Vehicle) { C.Body.enabled = true; C.Owner.SetMode(MoveMode.Ground); } C.Owner.Teleport(p, yaw); if (C.S.Mode != MoveMode.Ground) C.Owner.SetMode(MoveMode.Ground); C.S.Grounded = true; C.Weapons.Refresh(); LifeChanged?.Invoke(LifeState.Healthy);
        }
    }
}
