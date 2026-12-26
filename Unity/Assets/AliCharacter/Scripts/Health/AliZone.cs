using UnityEngine;

namespace AliCharacter
{
    public enum AliZoneKind { Hurt, Heal, Revive, Plane, Respawn }

    /// <summary>Test alanı bölgeleri: hasar, can, kaldırma, uçağa binme.</summary>
    [RequireComponent(typeof(Collider))]
    public class AliZone : MonoBehaviour
    {
        public AliZoneKind kind; public float perHit = 18f, every = 0.8f; public AliPlane plane; public Transform respawn; float m_Next;
        void OnTriggerStay(Collider o)
        {
            if (Time.time < m_Next) return; var a = o.GetComponentInParent<AliCharacterController>(); if (a == null || a.Context == null) return; m_Next = Time.time + every; var h = a.Context.Health;
            switch (kind)
            {
                case AliZoneKind.Hurt: h.TakeHit(new AliHit { Damage = perHit, Direction = (a.transform.position - transform.position).Flat().normalized, Point = a.transform.position + Vector3.up * 1.2f }); break;
                case AliZoneKind.Heal: h.Heal(perHit); break; case AliZoneKind.Revive: if (a.Context.S.Life == LifeState.Knocked) h.GetRevived(); break;
                case AliZoneKind.Plane: if (plane != null && a.Context.S.Mode == MoveMode.Ground && a.Context.S.Able) a.Context.Parachute.Board(plane); m_Next = Time.time + 2f; break; case AliZoneKind.Respawn: if (respawn != null) h.Respawn(respawn.position, respawn.eulerAngles.y); break;
            }
        }
    }
}
