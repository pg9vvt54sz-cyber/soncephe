using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>Pervane görseli: spec'teki pivot ve eksen etrafında döner (nesnenin kendi pivotu nerede olursa olsun).</summary>
    public sealed class RotorVisual
    {
        public Transform t;
        public Vector3 pivot, axis;
        public float maxRpm;

        public static List<RotorVisual> Collect(Vehicle v)
        {
            var list = new List<RotorVisual>();
            foreach (var rs in v.spec.rotors)
            {
                var t = v.FindPart(rs.name);
                if (t == null) { Debug.LogWarning("[SonCephe] " + v.spec.id + ": pervane bulunamadı: " + rs.name); continue; }
                list.Add(new RotorVisual { t = t, pivot = rs.pivot, axis = rs.axis.sqrMagnitude > 1e-4f ? rs.axis.normalized : Vector3.up, maxRpm = rs.maxRpm });
            }
            return list;
        }

        public void Spin(Transform root, float speed01, float dt)
        {
            if (t == null || speed01 <= 0f) return;
            float deg = maxRpm * 6f * speed01 * dt;   // rpm → derece/sn
            t.RotateAround(root.TransformPoint(pivot), root.TransformDirection(axis), deg);
        }
    }

    /// <summary>
    /// Helikopter: rotor hızlanması, kolektif (yüksel/alçal), ileri/yan hareket için gövde eğimi, kuyruk dönüşü,
    /// eğilince yüksekliği koruyan itki, hava direnciyle sınırlı azami hız, motor durunca otorotasyonla yavaş alçalma.
    /// Sürücü inince rotor yavaşlar ve helikopter yavaşça yere iner.
    /// </summary>
    public class HelicopterVehicle : Vehicle
    {
        [Header("Uçuş")]
        [Tooltip("Rotorun tam hıza çıkma süresi (sn)")] public float spoolUpTime = 4f;
        public float spoolDownTime = 14f;
        [Tooltip("Kolektifle en fazla ek itki (ağırlığın katı)")] public float liftRange = 0.6f;
        public float maxTilt = 28f;
        public float yawRate = 65f;
        public float attitudeGain = 6f, attitudeDamping = 3.5f, yawGain = 3f;
        public float ceiling = 550f;
        [Tooltip("Otorotasyonda dengelenen düşüş hızı (m/s)")] public float autorotationSink = 5.5f;

        public float Rotor01 { get; private set; }
        public bool Grounded { get; private set; }
        List<RotorVisual> m_Rotors;
        float m_DragK;

        protected override void Awake()
        {
            base.Awake();
            RbCompat.SetDamping(Body, 0.05f, 1.2f);
            m_Rotors = RotorVisual.Collect(this);
            // azami eğimde azami hıza ulaşacak hava direnci katsayısı
            float vmax = MaxSpeedMs;
            m_DragK = Body.mass * 9.81f * Mathf.Tan(maxTilt * Mathf.Deg2Rad) / Mathf.Max(1f, vmax * vmax);
        }

        protected override bool WantsEngine => Driver != null && Fuel > 0f && !IsWrecked;

        protected override void Simulate(in VehicleInput input, float dt)
        {
            float g = 9.81f;
            Rotor01 = EngineOn ? Mathf.MoveTowards(Rotor01, 1f, dt / Mathf.Max(0.1f, spoolUpTime))
                               : Mathf.MoveTowards(Rotor01, 0f, dt / Mathf.Max(0.1f, spoolDownTime));
            if (IsWrecked) Rotor01 = Mathf.MoveTowards(Rotor01, 0f, dt * 0.5f);
            Rpm01 = Rotor01;
            Grounded = Altitude < 0.6f;
            Vector3 vel = Velocity;

            // ---- itki
            float thrust;
            if (EngineOn && !IsWrecked)
            {
                float hover = Body.mass * g * Rotor01 * Rotor01;
                float lift = Mathf.Clamp(input.lift, -1f, 1f);
                thrust = hover * (1f + liftRange * lift);
                // eğimdeyken yüksekliği koru (yatay hareket için itki artar)
                thrust /= Mathf.Max(0.8f, Vector3.Dot(transform.up, Vector3.up));
                if (Altitude > ceiling) thrust *= Mathf.Clamp01(1f - (Altitude - ceiling) / 100f);
                // yerdeyken girdi yoksa havalanma (motor ısınırken yerinde dursun)
                if (Grounded && lift <= 0f && Rotor01 < 0.98f) thrust = Mathf.Min(thrust, Body.mass * g * 0.9f);
            }
            else
            {
                // otorotasyon: dönen rotor düşüşü frenler
                float sink = -vel.y;
                thrust = Rotor01 > 0.1f && !IsWrecked ? Body.mass * g * Mathf.Clamp01(sink / Mathf.Max(0.5f, autorotationSink)) * Mathf.Clamp01(Rotor01 * 3f) : 0f;
            }
            Body.AddForce(transform.up * thrust, ForceMode.Force);

            // ---- hava direnci (azami hız)
            Body.AddForce(-vel * vel.magnitude * m_DragK, ForceMode.Force);

            // ---- yönelim (eğim/yatış PD, dönüş hız kontrolü)
            float ctrl = Mathf.Clamp01((Rotor01 - 0.3f) / 0.7f);
            if (Grounded && thrust < Body.mass * g * 0.95f) ctrl *= 0.2f;   // yerde devrilmesin
            if (ctrl > 0f && !IsWrecked)
            {
                bool hasInput = HasDriverInput && EngineOn;
                float tp = hasInput ? Mathf.Clamp(input.pitch, -1f, 1f) * maxTilt : 0f;
                float tr = hasInput ? Mathf.Clamp(input.roll, -1f, 1f) * maxTilt : 0f;
                float pitch = -Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;   // burun aşağı +
                float roll = -Mathf.Asin(Mathf.Clamp(transform.right.y, -1f, 1f)) * Mathf.Rad2Deg;     // sağ aşağı +
                Vector3 w = transform.InverseTransformDirection(Body.angularVelocity);
                float tx = attitudeGain * (tp - pitch) * Mathf.Deg2Rad - attitudeDamping * w.x;
                float tz = -(attitudeGain * (tr - roll) * Mathf.Deg2Rad - attitudeDamping * -w.z);
                float yawTarget = (hasInput ? Mathf.Clamp(input.yaw, -1f, 1f) * yawRate : 0f) * Mathf.Deg2Rad;
                // yatışla koordineli dönüş
                if (hasInput) yawTarget += roll * 0.03f * Mathf.Clamp01(SpeedMs / 15f);
                float ty = yawGain * (yawTarget - w.y);
                Body.AddRelativeTorque(new Vector3(tx, ty, tz) * ctrl, ForceMode.Acceleration);
            }
        }

        protected override void UpdateVisuals(float dt)
        {
            if (m_Rotors == null) return;
            for (int i = 0; i < m_Rotors.Count; i++) m_Rotors[i].Spin(transform, Rotor01, dt);
        }
    }
}
