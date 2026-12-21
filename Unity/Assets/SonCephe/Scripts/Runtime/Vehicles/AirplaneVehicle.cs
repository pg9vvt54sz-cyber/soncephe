using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>
    /// Uçak: gaz kolu, pistte hızlanma ve kalkış hızı, hücum açısına bağlı taşıma, perdövites (stall) uyarısı,
    /// hıza bağlı kumanda etkinliği (eğim/yatış/dönüş), yana kaymayı söndüren dikey kuyruk, iniş takımı tekerlekleri (varsa)
    /// ile yerde yönlendirme ve fren. Yükseklik göstergesi Vehicle.Altitude'dan.
    /// </summary>
    public class AirplaneVehicle : Vehicle
    {
        [Header("Uçuş")]
        [Tooltip("Kalkış hızı (km/s). 0 ise azami hızın %38'i")] public float takeoffSpeedKmh = 0f;
        [Tooltip("Tam gazda ivme (m/s²)")] public float thrustAccel = 5f;
        public float throttleRate = 0.45f;
        public float pitchAuthority = 1.3f, rollAuthority = 2.4f, yawAuthority = 0.7f;
        public float sideSlipDamping = 1.6f;
        public float ceiling = 1800f;

        public float Throttle01 { get; private set; }
        public bool IsStalled { get; private set; }
        public bool Grounded { get; private set; }
        public float TakeoffSpeedMs => VehicleMath.KmhToMs(takeoffSpeedKmh > 0f ? takeoffSpeedKmh : spec.maxSpeedKmh * 0.38f);
        public WheelSet Wheels { get; private set; }
        List<RotorVisual> m_Props;

        protected override void Awake()
        {
            base.Awake();
            RbCompat.SetDamping(Body, 0.02f, 2.2f);
            Wheels = new WheelSet(this, spec.wheels, 0.25f, 1.4f, 0.5f, 0.4f);
            m_Props = RotorVisual.Collect(this);
        }

        protected override void Simulate(in VehicleInput input, float dt)
        {
            float g = 9.81f;
            Vector3 vel = Velocity;
            float speed = vel.magnitude;
            float fwd = Vector3.Dot(vel, transform.forward);
            float vto = Mathf.Max(5f, TakeoffSpeedMs);
            bool hasInput = HasDriverInput && EngineOn;
            Grounded = (Wheels != null && Wheels.Count > 0 && Wheels.GroundedCount() > 0) || Altitude < 0.8f;

            // ---- gaz kolu
            if (!EngineOn || IsWrecked) Throttle01 = Mathf.MoveTowards(Throttle01, 0f, dt * 0.5f);
            else if (hasInput) Throttle01 = Mathf.Clamp01(Throttle01 + Mathf.Clamp(input.lift, -1f, 1f) * throttleRate * dt);
            Rpm01 = Mathf.MoveTowards(Rpm01, EngineOn ? 0.2f + 0.8f * Throttle01 : 0f, dt * 0.8f);

            // ---- itki ve sürükleme (tam gazda azami hızda dengelenir)
            float maxThrust = Body.mass * thrustAccel * Mathf.Max(0.1f, spec.enginePower);
            if (EngineOn) Body.AddForce(transform.forward * maxThrust * Throttle01, ForceMode.Force);
            if (speed > 0.1f)
            {
                float k = maxThrust / Mathf.Max(1f, MaxSpeedMs * MaxSpeedMs);
                Body.AddForce(-vel * speed * k, ForceMode.Force);
            }

            // ---- taşıma: hız² ve hücum açısı
            float aoa = speed > 1f ? -Mathf.Asin(Mathf.Clamp(Vector3.Dot(vel / speed, transform.up), -1f, 1f)) * Mathf.Rad2Deg : 0f;
            float q = fwd > 0f ? (fwd / vto) * (fwd / vto) : 0f;
            float cl = Mathf.Clamp(0.85f + aoa / 12f, -0.5f, 1.6f);
            IsStalled = !Grounded && fwd < vto * 0.8f;
            if (IsStalled) cl *= 0.35f;
            if (Altitude > ceiling) cl *= Mathf.Clamp01(1f - (Altitude - ceiling) / 300f);
            float lift = Mathf.Clamp(Body.mass * g * q * cl, -Body.mass * g, Body.mass * g * 2.5f);
            Body.AddForce(transform.up * lift, ForceMode.Force);

            // ---- dikey kuyruk: yana kaymayı söndür, gövdeyi hıza hizala
            float side = Vector3.Dot(vel, transform.right);
            Body.AddForce(-transform.right * side * Body.mass * sideSlipDamping * Mathf.Clamp01(speed / vto), ForceMode.Force);

            // ---- kumandalar (hızla etkinleşir)
            float auth = Mathf.Clamp(fwd / vto, Grounded ? 0f : 0.15f, 1.5f);
            if (hasInput && !IsWrecked)
            {
                float px = Mathf.Clamp(input.pitch, -1f, 1f) * pitchAuthority * auth;
                float rz = -Mathf.Clamp(input.roll, -1f, 1f) * rollAuthority * auth;
                float yy = Mathf.Clamp(input.yaw, -1f, 1f) * yawAuthority * Mathf.Max(auth, Grounded ? 0f : 0.2f);
                Body.AddRelativeTorque(new Vector3(px, yy, Grounded ? 0f : rz), ForceMode.Acceleration);
            }
            if (IsStalled)   // perdövites: burun düşer
                Body.AddRelativeTorque(new Vector3(0.6f, 0f, 0f), ForceMode.Acceleration);

            // ---- iniş takımı: yerde yönlendirme (dönüş+yatış girdisi) ve fren
            if (Wheels != null && Wheels.Count > 0)
            {
                float steer = hasInput ? Mathf.Clamp(input.yaw + input.roll, -1f, 1f) * Mathf.Lerp(35f, 4f, Mathf.Clamp01(fwd / vto)) : 0f;
                float brakeTq = Body.mass * g * 0.6f * Wheels.specs[0].radius / Wheels.Count;
                bool brake = input.handbrake || Driver == null || !EngineOn;
                Wheels.Drive(0f, brake ? brakeTq : 0f, steer, false, 0f);
            }
        }

        protected override void UpdateVisuals(float dt)
        {
            Wheels?.UpdateVisuals();
            if (m_Props != null) for (int i = 0; i < m_Props.Count; i++) m_Props[i].Spin(transform, Rpm01, dt);
        }

        protected override void OnWrecked()
        {
            Wheels?.Lock(Body.mass * 10f);
        }
    }
}
