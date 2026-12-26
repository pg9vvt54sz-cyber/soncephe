using System;
using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    [Serializable] public struct AliWheel { public WheelCollider collider; public Transform visual; public bool steer, drive; }

    /// <summary>WheelCollider'lı test aracı. Girdi sürücüden gelir; sürücü yoksa el freni çekilidir.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AliVehicle : MonoBehaviour
    {
        public static readonly List<AliVehicle> All = new List<AliVehicle>(); public AliVehicleSeat[] seats = new AliVehicleSeat[0]; public AliWheel[] wheels = new AliWheel[0]; public Transform steeringWheel; public Vector3 centerOfMass = new Vector3(0f, 0.35f, 0f);
        public float torque = 900f, brake = 2600f, maxSteer = 34f, highSpeedSteer = 9f, maxSpeed = 26f, reverseSpeed = 8f, downforce = 28f, steerRate = 130f; public Rigidbody Body { get; private set; } public float Speed => Vector3.Dot(Body.linearVelocity, transform.forward);
        public float Throttle => m_Throttle;
        float m_Throttle, m_Steer, m_Angle; bool m_Brake; Quaternion m_Wheel0 = Quaternion.identity;

        void Awake() { Body = GetComponent<Rigidbody>(); Body.centerOfMass = centerOfMass; Body.interpolation = RigidbodyInterpolation.Interpolate; if (steeringWheel != null) m_Wheel0 = steeringWheel.localRotation; }
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        public void Drive(float throttle, float steer, bool handbrake) { m_Throttle = Mathf.Clamp(throttle, -1f, 1f); m_Steer = Mathf.Clamp(steer, -1f, 1f); m_Brake = handbrake; }
        public AliVehicleSeat Driver { get { foreach (var s in seats) if (s.driver) return s; return null; } }

        void FixedUpdate()
        {
            float v = Speed, t = Driver == null || Driver.Free ? 0f : m_Throttle; bool park = Driver == null || Driver.Free; float limit = Mathf.Lerp(maxSteer, highSpeedSteer, Mathf.InverseLerp(4f, maxSpeed, Mathf.Abs(v))); m_Angle = Mathf.MoveTowards(m_Angle, (park ? 0f : m_Steer) * limit, steerRate * Time.fixedDeltaTime);
            bool against = t != 0f && Mathf.Abs(v) > 1.2f && Mathf.Sign(t) != Mathf.Sign(v); bool over = v > maxSpeed && t > 0f || v < -reverseSpeed && t < 0f;
            foreach (var w in wheels) { if (w.collider == null) continue; if (w.steer) w.collider.steerAngle = m_Angle; w.collider.motorTorque = w.drive && !against && !over && !park && !m_Brake ? t * torque : 0f; w.collider.brakeTorque = park || against ? brake : m_Brake && !w.steer ? brake * 1.5f : t == 0f ? brake * 0.08f : 0f; }
            Body.AddForce(-transform.up * (downforce * Mathf.Abs(v)), ForceMode.Force);
        }
        void Update() { foreach (var w in wheels) if (w.collider != null && w.visual != null) { w.collider.GetWorldPose(out Vector3 p, out Quaternion q); w.visual.SetPositionAndRotation(p, q); } if (steeringWheel != null) steeringWheel.localRotation = m_Wheel0 * Quaternion.Euler(0f, 0f, -m_Angle * 2.4f); }

        public float EntryDistance(Vector3 p) { float b = float.MaxValue; foreach (var s in seats) if (s.Free) foreach (var e in s.entries) if (e != null) b = Mathf.Min(b, Vector3.Distance(p, e.position)); return b; }
        /// <summary>En yakın boş koltuk; sürücü koltuğu küçük bir öncelik alır.</summary>
        public AliVehicleSeat BestSeat(Vector3 p, out Transform entry) { AliVehicleSeat r = null; entry = null; float b = float.MaxValue; foreach (var s in seats) if (s.Free) foreach (var e in s.entries) { if (e == null) continue; float d = Vector3.Distance(p, e.position) - (s.driver ? 1f : 0f); if (d < b) { b = d; r = s; entry = e; } } return r; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => All.Clear();
    }
}
