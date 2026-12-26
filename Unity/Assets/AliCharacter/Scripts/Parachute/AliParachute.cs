using UnityEngine;

namespace AliCharacter
{
    /// <summary>Uçak → serbest düşüş → paraşüt → iniş. Hız hesapları ParachuteRules'tadır; yere yakın ve açılmamışsa kendiliğinden açılır.</summary>
    public class AliParachute : AliModule
    {
        public GameObject canopyPrefab; public AliPlane Plane { get; private set; } public Vector2 Blend { get; private set; } /// <summary>Zemine (ya da suya) yükseklik.</summary>
        public float Height { get; private set; } public bool Opened { get; private set; } public bool CanOpen => C.S.Mode == MoveMode.Freefall && C.T.parachute.CanOpen(Height); AliCanopy m_Canopy; Vector3 m_V;

        public void Board(AliPlane p) { if (p == null || p.seat == null || !C.S.Able) return; Plane = p; p.Begin(); C.S.Stance = Stance.Stand; C.Body.enabled = false; C.Root.SetParent(p.seat, false); C.Root.localPosition = Vector3.zero; C.Root.localRotation = Quaternion.identity; C.Yaw = p.transform.eulerAngles.y; C.S.Grounded = false; C.S.Speed = 0f; C.Owner.SetMode(MoveMode.Plane); if (C.Camera != null) C.Camera.Snap(); }
        /// <summary>Test: verilen noktadan doğrudan serbest düşüş.</summary>
        public void StartFreefall(Vector3 from, Vector3 v) { Plane = null; C.Root.SetParent(null, true); C.Root.position = from; C.Root.rotation = C.YawRotation; Physics.SyncTransforms(); C.Body.enabled = true; m_V = v; Opened = false; C.S.Grounded = false; C.S.Stance = Stance.Stand; C.Owner.SetMode(MoveMode.Freefall); C.Anim.PlayOnce(AliAnim.Plane_Jump, 1.2f); }

        void Measure() { Vector3 p = C.Root.position; float g = Physics.Raycast(p + Vector3.up * 0.5f, Vector3.down, out RaycastHit h, 1500f, AliLayers.Solid, QueryTriggerInteraction.Ignore) ? h.distance - 0.5f : 1500f; foreach (var w in AliWaterVolume.All) { Bounds b = w.GetComponent<BoxCollider>().bounds; if (p.x > b.min.x && p.x < b.max.x && p.z > b.min.z && p.z < b.max.z) g = Mathf.Min(g, Mathf.Max(0f, p.y - b.max.y)); } Height = g; }

        public override void TickMode(float dt)
        {
            var i = C.Input; if (C.S.Mode == MoveMode.Plane) { C.Velocity = Plane.Velocity; Height = 999f; if (Plane.MustJump || (i != null && Plane.DoorOpen && (i.Down(AliButton.Parachute) || i.Down(AliButton.Jump)))) StartFreefall(Plane.door != null ? Plane.door.position : C.Root.position + Vector3.down * 3f, Plane.Velocity * 0.7f); return; }
            Measure(); var r = C.T.parachute; if (C.S.Life == LifeState.Dead && Height < 1f) { Drop(); C.Owner.SetMode(MoveMode.Ground); return; } float x = C.Wish.x, y = C.Wish.y, down, fwd;
            if (C.S.Mode == MoveMode.Freefall)
            {
                float push = y > 0.1f ? 1f : 0f, pitch = Mathf.Clamp(-C.Pitch / 45f, -1f, 1f); r.Freefall(pitch, push, out down, out fwd); Vector3 want = C.YawRotation * new Vector3(x * r.forwardNormal * 0.7f, 0f, y < -0.2f ? -6f : fwd) + Vector3.down * down; m_V = Vector3.Lerp(m_V, want, AliMath.Damp(0.9f, dt)); C.Body.Move(m_V * dt); Turn(3f, dt); Blend = new Vector2(x, push * pitch);
                if (C.ModeTime > 0.7f && (r.ShouldAutoOpen(Height) || (i != null && i.Down(AliButton.Parachute) && CanOpen))) Open(); if (Height < 0.4f) Touch(-m_V.y);
            }
            else
            {
                r.Canopy(y, Height, out down, out fwd); C.Yaw += x * r.turnRate * dt; Vector3 want = C.Root.forward * fwd + Vector3.down * down; m_V = Vector3.Lerp(m_V, want, AliMath.Damp(C.ModeTime < 1.4f ? 2.2f : 1.6f, dt)); CollisionFlags hit = C.Body.Move(m_V * dt); Turn(2.4f, dt); Blend = new Vector2(x, y); if (m_Canopy != null) m_Canopy.Steer(-x * 24f, y * 9f, dt); if (Height < 0.25f || (hit & CollisionFlags.Below) != 0) Touch(-m_V.y);
            }
            C.Velocity = m_V; C.S.Speed = m_V.Flat().magnitude; C.S.VerticalSpeed = m_V.y;
        }
        void Turn(float k, float dt) => C.Root.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(C.Root.eulerAngles.y, C.Yaw, AliMath.Damp(k, dt)), 0f);
        void Open()
        {
            Opened = true; C.Owner.SetMode(MoveMode.Parachute); C.Anim.PlayOnce(AliAnim.Para_Open, 1f, true); if (m_Canopy == null && canopyPrefab != null) m_Canopy = Instantiate(canopyPrefab).GetComponent<AliCanopy>(); if (m_Canopy != null) m_Canopy.Attach(C.Model, C.Rig != null ? C.Rig.leftHand : C.Root, C.Rig != null ? C.Rig.rightHand : C.Root);
        }
        void Touch(float speed)
        {
            Drop(); if (C.S.Mode == MoveMode.Freefall && speed > 14f) { C.Owner.SetMode(MoveMode.Air); C.Motor.SetVelocity(m_V); C.Health.Damage(C.T.fall.Damage(speed * speed / (2f * C.T.gravity)), HitDirection.Front, true); C.S.Grounded = true; C.Owner.SetMode(MoveMode.Ground); return; }
            C.S.Grounded = true; C.S.VerticalSpeed = 0f; C.Owner.SetMode(MoveMode.Ground); C.Motor.ResetFall(); C.Motor.SetVelocity(m_V.Flat() * 0.5f); C.Anim.PlayOnce(AliAnim.Para_Land, 1.2f);
        }
        public void Drop() { if (m_Canopy != null && m_Canopy.gameObject.activeSelf) m_Canopy.Detach(m_V.Flat() * 0.4f); Opened = false; if (C.S.Mode == MoveMode.Plane) { C.Root.SetParent(null, true); C.Body.enabled = true; } }
    }
}
