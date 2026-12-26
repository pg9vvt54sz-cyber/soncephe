using UnityEngine;

namespace AliCharacter
{
    /// <summary>Yakındaki eşya, araç ve yaralı arkadaş. Saniyede ~7 kez bakar; düğmeler bundan görünür.</summary>
    public class AliInteractor : AliModule
    {
        public float reach = 1.9f, vehicleReach = 3.2f; static readonly Collider[] s_Hits = new Collider[24];
        public AliPickup Pickup { get; private set; }
        public AliVehicle NearVehicle { get; private set; }
        public AliRevivable Patient { get; private set; }
        public Vector3? HandTarget { get; private set; }
        public float ReviveProgress { get; private set; }
        float m_Next, m_Revive; AliRevivable m_Helping;

        public void Tick(float dt)
        {
            if (Time.time >= m_Next) { m_Next = Time.time + 0.14f; Scan(); }
            if (C.S.Action != UpperAction.Pickup) HandTarget = null; if (m_Helping != null) { Help(dt); return; } ReviveProgress = 0f; var i = C.Input; if (i == null) return;
            if (i.Down(AliButton.PickUp) && Pickup != null && AliRules.CanPickUp(C.S))
            {
                var p = Pickup; bool low = p.HandPoint.y - C.Root.position.y < 0.75f; AliUpper clip = C.S.Stance == Stance.Prone ? AliUpper.Prone_Pickup : C.S.Stance == Stance.Crouch ? AliUpper.Crouch_Pickup : AliUpper.Pickup; HandTarget = p.HandPoint;
                if (!low) HandTarget = p.HandPoint; C.Weapons.Begin(UpperAction.Pickup, C.Anim.Length(clip) / 1.35f, 0.45f, () => { if (p != null && p.Available && (p.transform.position - C.Root.position).sqrMagnitude < 9f) p.Take(C); }, true);
            }
            if (i.Down(AliButton.Revive) && Patient != null && AliRules.CanRevive(C.S)) { m_Helping = Patient; m_Revive = 0f; C.S.Reviving = true; C.Weapons.Refresh(); C.Yaw = Quaternion.LookRotation((m_Helping.transform.position - C.Root.position).Flat()).eulerAngles.y; C.Root.rotation = C.YawRotation; C.Anim.PlayOnce(AliAnim.Revive, C.Anim.Length(AliAnim.Revive) / C.T.reviveTime, true); }
            if (i.Down(AliButton.Vehicle)) { if (C.S.Mode == MoveMode.Vehicle) C.Vehicle.Exit(); else if (NearVehicle != null) C.Vehicle.Enter(NearVehicle); } if (i.Down(AliButton.ChangeSeat) && C.S.Mode == MoveMode.Vehicle) C.Vehicle.NextSeat();
        }

        void Help(float dt)
        {
            m_Revive += dt; ReviveProgress = m_Revive / C.T.reviveTime; bool cancel = C.Input != null && (C.Input.Gait != Gait.Idle || C.Input.Down(AliButton.Jump)); bool gone = m_Helping == null || !m_Helping.NeedsHelp || !C.S.Able || C.S.Mode != MoveMode.Ground;
            if (ReviveProgress >= 1f && !gone) m_Helping.Revive(); if (ReviveProgress >= 1f || cancel || gone) { m_Helping = null; ReviveProgress = 0f; C.S.Reviving = false; C.Anim.StopOnce(); }
        }

        void Scan()
        {
            Pickup = null; NearVehicle = null; Patient = null; if (!C.S.Able || C.S.Mode != MoveMode.Ground) return; Vector3 o = C.Root.position + Vector3.up * 0.6f; int n = Physics.OverlapSphereNonAlloc(o, reach, s_Hits, AliLayers.Pickups, QueryTriggerInteraction.Collide); float best = float.MaxValue;
            for (int i = 0; i < n; i++) { var p = s_Hits[i].GetComponentInParent<AliPickup>(); if (p == null || !p.Available) continue; Vector3 d = p.transform.position - o; float k = d.magnitude - 0.8f * Vector3.Dot(d.normalized, C.YawRotation * Vector3.forward); if (k < best) { best = k; Pickup = p; } }
            best = vehicleReach; foreach (var v in AliVehicle.All) { float d = v.EntryDistance(C.Root.position); if (d < best) { best = d; NearVehicle = v; } } best = 1.9f; foreach (var r in AliRevivable.All) { float d = Vector3.Distance(r.transform.position, C.Root.position); if (r.NeedsHelp && d < best) { best = d; Patient = r; } }
        }
    }
}
