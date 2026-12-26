using UnityEngine;

namespace AliCharacter
{
    /// <summary>Araca binme, oturma, koltuk değiştirme ve güvenli inme. Oturunca kök koltuğa bağlanır; araç sallanınca karakter titremez.</summary>
    public class AliVehicleOccupant : AliModule
    {
        enum Phase { None, Enter, Seated, Switch, Exit } public AliVehicleSeat Seat { get; private set; } public bool Busy => m_Phase != Phase.Seated && m_Phase != Phase.None; public float exitSpeed = 9f; Phase m_Phase; float m_T, m_Len, m_CarYaw; Vector3 m_P0; Quaternion m_R0; Transform m_To; AliVehicle m_From;

        public bool Enter(AliVehicle v)
        {
            if (v == null || C.S.Mode != MoveMode.Ground || !C.S.Able || C.S.Reviving) return false; var s = v.BestSeat(C.Root.position, out Transform e); if (s == null) return false; Seat = s; s.occupant = this; C.S.Driver = s.driver; C.S.Stance = Stance.Stand; C.S.Speed = 0f; C.Velocity = Vector3.zero; C.Body.enabled = false; C.Root.SetParent(v.transform, true); m_CarYaw = v.transform.eulerAngles.y; C.Owner.SetMode(MoveMode.Vehicle); C.Anim.PlayOnce(AliAnim.Seat_Enter, 1.25f, true); Go(Phase.Enter, s.seat, C.Anim.Length(AliAnim.Seat_Enter) / 1.25f); return true;
        }
        void Go(Phase p, Transform to, float len) { m_Phase = p; m_To = to; m_Len = Mathf.Max(0.05f, len); m_T = 0f; m_P0 = C.Root.localPosition; m_R0 = C.Root.localRotation; }

        public override void TickMode(float dt)
        {
            if (Seat == null) { Release(C.Root.position); return; } var v = Seat.vehicle; float y = v.transform.eulerAngles.y; C.Yaw += Mathf.DeltaAngle(m_CarYaw, y); m_CarYaw = y; C.Velocity = v.Body.linearVelocity; C.S.Speed = 0f; C.S.Grounded = true;
            if (m_Phase != Phase.Seated)
            {
                m_T += dt / m_Len; float k = AliMath.Smooth(m_Phase == Phase.Enter ? (m_T - 0.25f) / 0.6f : m_T / 0.7f); Transform p = v.transform; C.Root.localPosition = Vector3.Lerp(m_P0, p.InverseTransformPoint(m_To.position), k); C.Root.localRotation = Quaternion.Slerp(m_R0, Quaternion.Inverse(p.rotation) * m_To.rotation, k);
                if (m_T >= 1f) { if (m_Phase == Phase.Exit) { Release(m_To.position); return; } m_Phase = Phase.Seated; C.Root.SetParent(Seat.seat, false); C.Root.localPosition = Vector3.zero; C.Root.localRotation = Quaternion.identity; }
            }
            if (Seat.driver && m_Phase == Phase.Seated && C.Input != null) { Vector2 m = C.Input.Move * (C.Input.Gait == Gait.Walk ? 0.55f : 1f); v.Drive(m.y, m.x, C.Input.Held(AliButton.Jump)); } else if (Seat.driver) v.Drive(0f, 0f, true);
        }

        /// <summary>Boş ve yere yakın bir iniş noktası varsa iner; yoksa araçta kalır.</summary>
        public bool Exit()
        {
            if (Seat == null || m_Phase != Phase.Seated || Seat.vehicle.Body.linearVelocity.magnitude > exitSpeed) return false; Transform e = SafeExit(); if (e == null) return false; if (Seat.driver) Seat.vehicle.Drive(0f, 0f, true); C.Root.SetParent(Seat.vehicle.transform, true); C.Anim.PlayOnce(AliAnim.Seat_Exit, 1.25f, true); Go(Phase.Exit, e, C.Anim.Length(AliAnim.Seat_Exit) / 1.25f); return true;
        }
        Transform SafeExit() { foreach (var s in Order()) foreach (var e in s.exits) if (e != null && C.Stance.Fits(e.position + Vector3.up * 0.1f, C.T.standHeight) && Physics.Raycast(e.position + Vector3.up * 0.8f, Vector3.down, 3f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) return e; return null; }
        System.Collections.Generic.IEnumerable<AliVehicleSeat> Order() { yield return Seat; foreach (var s in Seat.vehicle.seats) if (s != Seat) yield return s; }

        public void NextSeat()
        {
            if (Seat == null || m_Phase != Phase.Seated) return; var all = Seat.vehicle.seats; int at = System.Array.IndexOf(all, Seat); for (int k = 1; k < all.Length; k++) { var s = all[(at + k) % all.Length]; if (!s.Free) continue; Seat.occupant = null; if (Seat.driver) Seat.vehicle.Drive(0f, 0f, false); Seat = s; s.occupant = this; C.S.Driver = s.driver; C.Weapons.Refresh(); C.Root.SetParent(s.vehicle.transform, true); C.Anim.PlayOnce(AliAnim.Seat_Switch, 1.3f, true); Go(Phase.Switch, s.seat, C.Anim.Length(AliAnim.Seat_Switch) / 1.3f); return; }
        }
        public void ForceExit() { if (Seat == null) return; Transform e = SafeExit(); Release(e != null ? e.position : Seat.vehicle.transform.position + Vector3.up * 2.4f); }
        void Release(Vector3 p)
        {
            Vector3 v = Vector3.zero; if (Seat != null) { v = Seat.vehicle.Body.linearVelocity; if (Seat.driver) Seat.vehicle.Drive(0f, 0f, false); Seat.occupant = null; } Seat = null; m_Phase = Phase.None; C.S.Driver = false; float y = C.Root.eulerAngles.y; C.Root.SetParent(null, true); C.Root.localScale = Vector3.one; C.Root.SetPositionAndRotation(p, Quaternion.Euler(0f, y, 0f)); Physics.SyncTransforms(); C.Body.enabled = true; C.S.Grounded = true; C.Owner.SetMode(MoveMode.Ground); C.Motor.ResetFall(); C.Motor.SetVelocity(v.Flat() * 0.6f);
        }
        void OnDestroy() { if (Seat != null) Seat.occupant = null; }
    }
}
