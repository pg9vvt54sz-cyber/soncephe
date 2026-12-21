using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>
    /// WheelCollider takımı: spec'teki her tekerlek için çarpıştırıcı, süspansiyon (yay/sönüm, viraj denge çubuğu),
    /// sürtünme, tekerlek görsellerinin (Teker_i) dönmesi ve direksiyonla yönelmesi. Kara araçları ve uçak iniş takımı kullanır.
    /// Görseli olmayan tekerlekler (ZIP Araba modelinde tekerlekler gövdeyle tek parça) görünmez çalışır.
    /// </summary>
    public sealed class WheelSet
    {
        public readonly List<WheelCollider> colliders = new List<WheelCollider>();
        public readonly List<WheelSpec> specs = new List<WheelSpec>();
        readonly List<Transform> m_Visuals = new List<Transform>();
        readonly List<Quaternion> m_VisualBase = new List<Quaternion>();
        readonly List<Vector3> m_VisualOffset = new List<Vector3>();
        readonly List<(int a, int b)> m_Pairs = new List<(int, int)>();
        readonly Transform m_Root;
        readonly Rigidbody m_Body;
        float m_AntiRoll;
        public int DriveCount { get; private set; }
        public int VisualCount { get; private set; }

        public WheelSet(Vehicle v, List<WheelSpec> wheels, float suspension, float springHz, float dampingRatio, float antiRollFactor)
        {
            m_Root = v.transform;
            m_Body = v.Body;
            if (wheels == null || wheels.Count == 0) return;
            var holder = new GameObject("Tekerlekler").transform;
            holder.SetParent(m_Root, false);
            float sprung = Mathf.Max(100f, m_Body.mass / wheels.Count);
            float k = sprung * Mathf.Pow(2f * Mathf.PI * springHz, 2f);
            float c = 2f * dampingRatio * Mathf.Sqrt(k * sprung);
            for (int i = 0; i < wheels.Count; i++)
            {
                var ws = wheels[i];
                var go = new GameObject("WC_" + i);
                go.layer = v.gameObject.layer;
                go.transform.SetParent(holder, false);
                go.transform.localPosition = ws.pos + Vector3.up * (suspension * 0.5f);
                var wc = go.AddComponent<WheelCollider>();
                wc.radius = Mathf.Max(0.1f, ws.radius);
                wc.mass = Mathf.Max(20f, m_Body.mass * 0.012f);
                wc.suspensionDistance = suspension;
                wc.forceAppPointDistance = Mathf.Min(0.3f, ws.radius);
                wc.wheelDampingRate = 0.5f;
                var sp = wc.suspensionSpring; sp.spring = k; sp.damper = c; sp.targetPosition = 0.5f; wc.suspensionSpring = sp;
                var ff = wc.forwardFriction; ff.extremumSlip = 0.4f; ff.extremumValue = 1f; ff.asymptoteSlip = 0.8f; ff.asymptoteValue = 0.5f; ff.stiffness = 1.6f; wc.forwardFriction = ff;
                var sf = wc.sidewaysFriction; sf.extremumSlip = 0.25f; sf.extremumValue = 1f; sf.asymptoteSlip = 0.5f; sf.asymptoteValue = 0.75f; sf.stiffness = 1.8f; wc.sidewaysFriction = sf;
                colliders.Add(wc);
                specs.Add(ws);
                if (ws.drive) DriveCount++;

                var vis = v.FindPart(ws.name);
                m_Visuals.Add(vis);
                m_VisualBase.Add(vis != null ? Quaternion.Inverse(m_Root.rotation) * vis.rotation : Quaternion.identity);
                // görselin pivotu tekerlek merkezinde değilse aradaki fark korunur
                m_VisualOffset.Add(vis != null ? Quaternion.Inverse(vis.rotation) * (vis.position - m_Root.TransformPoint(ws.pos)) : Vector3.zero);
                if (vis != null) VisualCount++;
            }
            colliders[0].ConfigureVehicleSubsteps(5f, 12, 15);

            // viraj denge çubuğu: aynı akstaki sol/sağ tekerlek çiftleri
            for (int i = 0; i < specs.Count; i++)
                for (int j = i + 1; j < specs.Count; j++)
                    if (Mathf.Abs(specs[i].pos.z - specs[j].pos.z) < 0.25f && Mathf.Sign(specs[i].pos.x) != Mathf.Sign(specs[j].pos.x))
                        m_Pairs.Add((i, j));
            m_AntiRoll = k * antiRollFactor;
        }

        public int Count => colliders.Count;

        public int GroundedCount()
        {
            int n = 0;
            for (int i = 0; i < colliders.Count; i++) if (colliders[i].isGrounded) n++;
            return n;
        }

        /// <summary>Tork ve fren uygular. motorTorque çekiş tekerlerine bölünür. handbrake arka (yönlenmeyen) tekerleri kilitler.</summary>
        public void Drive(float motorTorque, float brakeTorque, float steerAngle, bool handbrake, float handbrakeTorque)
        {
            int nd = Mathf.Max(1, DriveCount);
            for (int i = 0; i < colliders.Count; i++)
            {
                var wc = colliders[i];
                var s = specs[i];
                wc.motorTorque = s.drive ? motorTorque / nd : 0f;
                float b = brakeTorque;
                if (handbrake && !s.steer) b = Mathf.Max(b, handbrakeTorque);
                wc.brakeTorque = b;
                if (s.steer) wc.steerAngle = steerAngle;
                var sf = wc.sidewaysFriction;
                float target = handbrake && !s.steer ? 0.9f : 1.8f;
                if (!Mathf.Approximately(sf.stiffness, target)) { sf.stiffness = target; wc.sidewaysFriction = sf; }
            }
        }

        public void ApplyAntiRoll()
        {
            if (m_AntiRoll <= 0f) return;
            for (int p = 0; p < m_Pairs.Count; p++)
            {
                var a = colliders[m_Pairs[p].a]; var b = colliders[m_Pairs[p].b];
                float ta = Travel(a), tb = Travel(b);
                float f = (ta - tb) * m_AntiRoll;
                if (a.isGrounded) m_Body.AddForceAtPosition(a.transform.up * -f, a.transform.position);
                if (b.isGrounded) m_Body.AddForceAtPosition(b.transform.up * f, b.transform.position);
            }
        }

        static float Travel(WheelCollider wc)
        {
            if (!wc.GetGroundHit(out var hit)) return 1f;
            return (-wc.transform.InverseTransformPoint(hit.point).y - wc.radius) / Mathf.Max(0.01f, wc.suspensionDistance);
        }

        public void UpdateVisuals()
        {
            for (int i = 0; i < colliders.Count; i++)
            {
                var vis = m_Visuals[i];
                if (vis == null) continue;
                colliders[i].GetWorldPose(out var pos, out var rot);
                var r = rot * m_VisualBase[i];
                vis.SetPositionAndRotation(pos + r * m_VisualOffset[i], r);
            }
        }

        /// <summary>Bütün tekerlekleri kilitler (enkaz, park).</summary>
        public void Lock(float torque)
        {
            for (int i = 0; i < colliders.Count; i++) { colliders[i].motorTorque = 0f; colliders[i].brakeTorque = torque; }
        }
    }

    /// <summary>
    /// Tekerlekli araç (askerî araç, zırhlı araç, kamyon): gaz, fren, geri vites, el freni, turbo, hıza göre daralan direksiyon,
    /// süspansiyon, aşağı bastırma kuvveti, devrilince düzeltme. Sürücü yoksa araç yavaşlayıp durur.
    /// </summary>
    public class WheeledVehicle : Vehicle
    {
        [Header("Süspansiyon")]
        public float suspensionDistance = 0.28f;
        public float springFrequency = 1.6f;
        [Range(0.1f, 1f)] public float dampingRatio = 0.4f;
        [Tooltip("Viraj denge çubuğu (yay sertliğine oran)")] public float antiRoll = 0.6f;

        [Header("Sürüş")]
        [Tooltip("Düşük hızda ivme (m/s²)")] public float acceleration = 5.5f;
        [Tooltip("Fren yavaşlaması (g)")] public float brakeG = 0.9f;
        public float reverseMaxKmh = 25f;
        public float boostMultiplier = 1.3f;
        public float steerSpeed = 110f;   // derece/sn
        public float downforce = 0.02f;

        public WheelSet Wheels { get; private set; }
        public float SteerAngleNow { get; private set; }
        public int Gear { get; private set; } = 1;   // -1 geri, 0 boş, 1 ileri

        protected override void Awake()
        {
            base.Awake();
            Body.mass = Mathf.Max(200f, spec.mass);
            RbCompat.SetDamping(Body, 0.02f, 0.4f);
            Wheels = new WheelSet(this, spec.wheels, suspensionDistance, springFrequency, dampingRatio, antiRoll);
            if (Wheels.Count == 0) Debug.LogWarning("[SonCephe] " + spec.id + ": tekerlek tanımı yok, araç sürülemez.");
        }

        public override bool IsFlipped => Vector3.Dot(transform.up, Vector3.up) < 0.45f;

        protected override void Simulate(in VehicleInput input, float dt)
        {
            if (Wheels == null || Wheels.Count == 0) return;
            float r = Wheels.Count > 0 ? Wheels.specs[0].radius : 0.4f;
            float fwd = ForwardSpeedMs;
            float vmax = MaxSpeedMs * (input.boost ? 1.1f : 1f);
            float maxForce = Body.mass * acceleration * Mathf.Max(0.1f, spec.enginePower) * (input.boost ? boostMultiplier : 1f);
            float brakePerWheel = Body.mass * 9.81f * brakeG * r / Mathf.Max(1, Wheels.Count);
            float motor = 0f, brake = 0f;
            float thr = Mathf.Clamp(input.throttle, -1f, 1f);

            if (IsWrecked) { Wheels.Lock(brakePerWheel * 2f); return; }
            if (Driver == null)
            {
                // sürücü yok: boşta yavaşla, durunca park freni
                brake = SpeedMs < 1f ? brakePerWheel * 2f : brakePerWheel * 0.25f;
                Gear = 0;
            }
            else if (!EngineOn)
            {
                brake = brakePerWheel * 0.1f;
                Gear = 0;
            }
            else if (thr > 0.05f)
            {
                if (fwd < -1f) brake = brakePerWheel * thr;
                else { motor = VehicleMath.DriveForce(maxForce, fwd, vmax) * r * thr; Gear = 1; }
            }
            else if (thr < -0.05f)
            {
                if (fwd > 1f) brake = brakePerWheel * -thr;
                else { motor = -VehicleMath.DriveForce(maxForce * 0.6f, -fwd, VehicleMath.KmhToMs(reverseMaxKmh)) * r * -thr; Gear = -1; }
            }
            else brake = brakePerWheel * 0.06f;   // motor freni

            float maxSteer = VehicleMath.SteerAngle(fwd, MaxSpeedMs);
            SteerAngleNow = Mathf.MoveTowards(SteerAngleNow, Mathf.Clamp(input.steer, -1f, 1f) * maxSteer, steerSpeed * dt);
            Wheels.Drive(motor, brake, SteerAngleNow, input.handbrake && Driver != null, brakePerWheel * 3f);
            Wheels.ApplyAntiRoll();

            int grounded = Wheels.GroundedCount();
            if (grounded > 0) Body.AddForce(-transform.up * SpeedMs * Body.mass * downforce, ForceMode.Force);
            else
            {
                // havada: yavaşça düzleş (rampa atlayışlarında takla atmasın)
                Vector3 axis = Vector3.Cross(transform.up, Vector3.up);
                Body.AddTorque(axis * 2.5f - Body.angularVelocity * 0.6f, ForceMode.Acceleration);
            }
            float rpmTarget = EngineOn ? Mathf.Clamp01(0.15f + Mathf.Abs(fwd) / Mathf.Max(1f, MaxSpeedMs) * 0.7f + Mathf.Abs(thr) * 0.25f) : 0f;
            Rpm01 = Mathf.MoveTowards(Rpm01, rpmTarget, dt * 1.5f);
        }

        protected override void UpdateVisuals(float dt)
        {
            Wheels?.UpdateVisuals();
        }

        protected override void OnWrecked()
        {
            Wheels?.Lock(Body.mass * 20f);
        }
    }
}
