using UnityEngine;

namespace AliCharacter
{
    /// <summary>Suda yürüme derinliği, yüzme ve dalış. Kıyıda titremeyi WaterRules'ın iki ayrı eşiği önler.</summary>
    public class AliSwim : AliModule
    {
        /// <summary>Ayak tabanından su yüzüne yükseklik (karada 0).</summary>
        public float Depth { get; private set; }
        public float WaterDepth { get; private set; }
        public Vector2 Blend { get; private set; }
        public float Rate { get; private set; } = 1f;
        float m_Surface, m_Since = 9f, m_Lift; Vector3 m_V;
        /// <summary>Yatay yüzme kliplerinde gövde köke göre 22 cm'de, bekleme klibinde ~1 m'dedir; model bu kadar yükseltilir ki su yüzünde kalsın.</summary>
        public const float FlatLift = 1f;
        void LateUpdate()
        {
            if (C == null || C.Model == null) return; float want = C.S.Mode == MoveMode.Swim || C.S.Mode == MoveMode.Dive ? (C.Anim.PlayingOnce ? 1f : Mathf.Clamp01(Blend.magnitude)) : 0f; if (want == 0f && m_Lift == 0f) return;
            m_Lift = Mathf.MoveTowards(Mathf.Lerp(m_Lift, want, AliMath.Damp(6f, Time.deltaTime)), want, 0.1f * Time.deltaTime); C.Model.localPosition = Vector3.up * (m_Lift * FlatLift);
        }

        public void Watch(float dt)
        {
            m_Since += dt; MoveMode m = C.S.Mode; bool now = m == MoveMode.Swim || m == MoveMode.Dive; bool water = AliWaterVolume.Find(C.Root.position, out float s); if (now && !water && AliWaterVolume.Find(C.Root.position - Vector3.up * 0.4f, out s)) water = true; m_Surface = water ? s : m_Surface; Depth = water ? s - C.Root.position.y : 0f; if (m == MoveMode.Vehicle || m == MoveMode.Plane || m == MoveMode.Parkour || m == MoveMode.Ladder) return;
            bool want = C.T.water.Swimming(now, Depth, now ? 9f : m_Since);
            if (want && !now && C.S.Alive)
            {
                float fast = -C.S.VerticalSpeed; if (m == MoveMode.Parachute || m == MoveMode.Freefall) C.Parachute.Drop(); m_V = C.Velocity * 0.4f; C.S.Stance = Stance.Stand; C.S.Grounded = false; C.S.VerticalSpeed = 0f; m_Since = 0f; if (C.S.Life == LifeState.Knocked) { C.Health.Damage(9999f, HitDirection.Front, true); return; } C.Owner.SetMode(fast > 6f && C.T.water.CanDive(Depth) ? MoveMode.Dive : MoveMode.Swim); if (fast > 6f && C.S.Mode == MoveMode.Dive) C.Anim.PlayOnce(AliAnim.Water_Jump, 1.3f); if (fast > 6f) m_V = Vector3.down * Mathf.Min(fast * 0.35f, 6f);
            }
        }

        public override void TickMode(float dt)
        {
            if (C.S.Life == LifeState.Dead) { C.Body.Move(Vector3.down * 0.3f * dt); return; } var t = C.T; bool dive = C.S.Mode == MoveMode.Dive, fast = C.S.Gait == Gait.Sprint, move = C.Wish != Vector2.zero; float v = move ? t.speeds.Water(dive, fast, C.Wish.y) : 0f, vert = 0f; Vector3 want; var i = C.Input; float floatY = m_Surface - t.water.floatDepth;
            WaterDepth = Physics.Raycast(new Vector3(C.Root.position.x, m_Surface, C.Root.position.z), Vector3.down, out RaycastHit h, 40f, AliLayers.Solid, QueryTriggerInteraction.Ignore) ? h.distance : 40f;
            if (i != null && (i.Down(AliButton.Jump) || i.Down(AliButton.Climb)) && (C.Ladder.TryStart() || C.Parkour.TryStart(true))) return;
            if (dive)
            {
                if (i != null) vert = (i.Held(AliButton.Surface) || i.Held(AliButton.Jump) ? 1f : 0f) - (i.Held(AliButton.Dive) ? 1f : 0f); want = Quaternion.Euler(C.Wish.y > 0.2f ? C.Pitch : 0f, C.Yaw, 0f) * new Vector3(C.Wish.x, 0f, C.Wish.y) * v + Vector3.up * (vert * t.speeds.diveVertical);
                m_V = Vector3.Lerp(m_V, want, AliMath.Damp(3.2f, dt)); C.Body.Move(m_V * dt); if (C.Root.position.y >= floatY - 0.05f && m_V.y > -0.05f && C.ModeTime > 0.5f) { C.Owner.SetMode(MoveMode.Swim); return; } if (C.Root.position.y > floatY) C.Body.Move(Vector3.up * (floatY - C.Root.position.y));
                float up = Mathf.Clamp(m_V.y / 1.1f, -1f, 1f), fw = Mathf.Clamp01(m_V.Flat().magnitude / 1.4f); Blend = new Vector2(up, fw); Rate = Mathf.Clamp(m_V.magnitude / 1.5f, 0.7f, 1.6f); if (WaterDepth < t.water.swimExit) Leave();
            }
            else
            {
                want = C.WishWorld * v; m_V = Vector3.Lerp(m_V.Flat(), want, AliMath.Damp(4f, dt)); float dy = (floatY - C.Root.position.y) * AliMath.Damp(5f, dt); C.Body.Move(m_V * dt + Vector3.up * dy);
                Blend = move ? new Vector2(C.Wish.x, C.Wish.y) * (fast && C.Wish.y > 0.7f ? 2f : 1f) : Vector2.zero; Rate = move ? Mathf.Clamp(m_V.magnitude / Mathf.Max(0.1f, v), 0.6f, 1.2f) : 1f;
                if (i != null && i.Down(AliButton.Dive) && t.water.CanDive(WaterDepth)) { C.Owner.SetMode(MoveMode.Dive); C.Anim.PlayOnce(AliAnim.Dive_Start, 1.2f); m_V = m_V * 0.5f + Vector3.down * 2.2f; return; } if (!t.water.Swimming(true, WaterDepth, m_Since)) Leave();
            }
            C.Velocity = m_V; C.S.Speed = m_V.magnitude; C.S.VerticalSpeed = m_V.y; float y = Mathf.LerpAngle(C.Root.eulerAngles.y, C.Yaw, AliMath.Damp(move ? 6f : 2f, dt)); C.Root.rotation = Quaternion.Euler(0f, y, 0f);
        }
        void Leave() { m_Since = 0f; Vector3 p = C.Root.position; if (Physics.Raycast(p + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 2.5f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) p.y = h.point.y + 0.02f; C.Body.enabled = false; C.Root.position = p; C.Body.enabled = true; C.S.Grounded = true; C.Owner.SetMode(MoveMode.Ground); C.Motor.SetVelocity(m_V.Flat()); }
    }
}
