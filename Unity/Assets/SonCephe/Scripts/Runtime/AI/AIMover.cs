using System;
using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Core;
using UnityEngine;
#if SC_AI_NAV
using UnityEngine.AI;
#endif

namespace SonCephe.AI
{
    /// <summary>
    /// Yapay zekâ hareketi: NavMesh yolu (merdiven, kapı, engeller) varsa onu kullanır, CharacterMotor ile yürür
    /// (oyuncunun animasyonlarıyla aynı). Yol yoksa doğrudan hedefe yürür ve engelde yan adım atar.
    /// </summary>
    [DisallowMultipleComponent]
    public class AIMover : MonoBehaviour
    {
        public CharacterMotor motor;
        public float arriveDistance = 0.8f;
        public float doorOpenDistance = 1.6f;

        Vector3 m_Dest; bool m_HasDest; float m_RepathTimer, m_ProbeTimer; bool m_Sprint, m_Walk, m_Sidestep;
        readonly List<Vector3> m_Corners = new List<Vector3>();
        int m_Corner;
#if SC_AI_NAV
        NavMeshPath m_Path;
        static readonly Vector3[] s_CornerBuffer = new Vector3[128];
#endif

        public bool HasDestination => m_HasDest;
        public Vector3 Destination => m_Dest;
        public float RemainingDistance { get; private set; }
        public bool Arrived => !m_HasDest || RemainingDistance <= arriveDistance;

        void Awake() { if (motor == null) motor = GetComponent<CharacterMotor>(); }

        public void SetDestination(Vector3 p, bool sprint, bool walk = false)
        {
            m_Sprint = sprint; m_Walk = walk;
            if (m_HasDest && (p - m_Dest).sqrMagnitude < 1f) return;
            m_Dest = p; m_HasDest = true; m_RepathTimer = 0f;
        }

        public void Stop()
        {
            m_HasDest = false; m_Corners.Clear();
            if (motor != null) motor.SetMoveInput(Vector3.zero, false, false);
        }

        void Repath()
        {
            m_Corners.Clear(); m_Corner = 0;
#if SC_AI_NAV
            m_Path ??= new NavMeshPath();
            if (NavMesh.SamplePosition(transform.position, out var a, 3f, NavMesh.AllAreas) &&
                NavMesh.SamplePosition(m_Dest, out var b, 6f, NavMesh.AllAreas) &&
                NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, m_Path) && m_Path.status != NavMeshPathStatus.PathInvalid)
            {
                int n = m_Path.GetCornersNonAlloc(s_CornerBuffer);   // corners özelliği her yolda yeni dizi ayırır
                for (int i = 0; i < n; i++) m_Corners.Add(s_CornerBuffer[i]);
                if (n == s_CornerBuffer.Length) m_Corners.Add(b.position);   // çok uzun yol: kalan köşeler sonraki yol hesabında
                if (m_Corners.Count > 1) m_Corner = 1;
                return;
            }
#endif
            m_Corners.Add(m_Dest);
        }

        /// <summary>Her karede (veya düşük ayrıntıda seyrek) çağrılır. faceTarget: yürürken bakılacak nokta (ateş ederken).</summary>
        public void Tick(float dt, Vector3? faceTarget = null)
        {
            if (motor == null || motor.Mode != MoveMode.Normal) return;
            if (!m_HasDest)
            {
                motor.SetMoveInput(Vector3.zero, false, false);
                if (faceTarget.HasValue) Face(faceTarget.Value);
                return;
            }
            m_RepathTimer -= dt;
            if (m_RepathTimer <= 0f || m_Corners.Count == 0) { Repath(); m_RepathTimer = 1.5f; }

            Vector3 pos = transform.position;
            while (m_Corner < m_Corners.Count - 1 && Flat(m_Corners[m_Corner] - pos).magnitude < 0.6f) m_Corner++;
            Vector3 next = m_Corners[Mathf.Clamp(m_Corner, 0, m_Corners.Count - 1)];
            RemainingDistance = Flat(m_Dest - pos).magnitude;
            if (RemainingDistance <= arriveDistance)
            {
                motor.SetMoveInput(Vector3.zero, false, false);
                if (faceTarget.HasValue) Face(faceTarget.Value);
                return;
            }
            Vector3 dir = Flat(next - pos);
            if (dir.sqrMagnitude < 0.0001f) dir = Flat(m_Dest - pos);
            dir.Normalize();

            // kapalı kapı: aç (botlar da binalara girer). Işın her karede değil saniyede 10 kez atılır; sonuç aradaki karelerde korunur
            m_ProbeTimer -= dt;
            if (m_ProbeTimer <= 0f)
            {
                m_ProbeTimer = 0.1f; m_Sidestep = false;
                if (Physics.Raycast(pos + Vector3.up, dir, out var hit, doorOpenDistance, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                {
                    var door = hit.collider.GetComponentInParent<Map.MapDoor>();
                    if (door != null && !door.IsOpen) door.OpenFor(transform);
                    else if (door == null && m_Corners.Count <= 1) m_Sidestep = true;   // yolsuz kaçınma
                }
            }
            if (m_Sidestep) dir = Quaternion.Euler(0f, 70f, 0f) * dir;

            motor.SetMoveInput(dir, m_Sprint && !faceTarget.HasValue, m_Walk);
            if (faceTarget.HasValue) Face(faceTarget.Value);
            else motor.FaceYaw(Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg);
        }

        public void Face(Vector3 p)
        {
            Vector3 d = Flat(p - transform.position);
            if (d.sqrMagnitude > 0.0001f) motor.FaceYaw(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        /// <summary>NavMesh üzerinde p çevresinde rastgele ulaşılabilir nokta.</summary>
        public static Vector3 RandomPointNear(Vector3 p, float radius)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector2 r = UnityEngine.Random.insideUnitCircle * radius;
                Vector3 c = p + new Vector3(r.x, 0f, r.y);
#if SC_AI_NAV
                if (NavMesh.SamplePosition(c, out var h, 4f, NavMesh.AllAreas)) return h.position;
#else
                if (Physics.Raycast(c + Vector3.up * 50f, Vector3.down, out var g, 100f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) return g.point;
#endif
            }
            return p;
        }
    }
}
