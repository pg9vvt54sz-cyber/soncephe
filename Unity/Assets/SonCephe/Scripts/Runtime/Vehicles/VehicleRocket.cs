using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Throwables;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>Araç roketi: düz uçar, çarptığı yerde alan hasarı ve patlama efekti.</summary>
    public class VehicleRocket : MonoBehaviour
    {
        Vector3 m_Dir;
        float m_Speed, m_Damage, m_Radius, m_Life;
        GameObject m_Instigator;
        Transform m_Ignore;

        public static VehicleRocket Launch(Vector3 pos, Vector3 dir, float speed, float damage, float radius, GameObject instigator, Transform ignoreRoot)
        {
            var r = Pool.Get();
            r.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f));
            r.m_Trail.Clear();   // eski konumdan namluya çizgi çekilmesin
            r.m_Dir = dir.normalized; r.m_Speed = speed; r.m_Damage = damage; r.m_Radius = radius;
            r.m_Instigator = instigator; r.m_Ignore = ignoreRoot; r.m_Life = 6f;
            return r;
        }

        static Performance.BoundedPool<VehicleRocket> s_Pool;
        static Performance.BoundedPool<VehicleRocket> Pool => s_Pool ??= Performance.ObjectPoolManager.Create("Roket", 48, Create, null, x => x.m_Trail.Clear());
        public static void Warm(int total, int reserve) { Pool.Reserve = reserve; Pool.Prewarm(total); }
        TrailRenderer m_Trail;

        static VehicleRocket Create()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Roket";
            go.transform.SetParent(Performance.ObjectPoolManager.Root, false);
            go.SetActive(false);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.localScale = new Vector3(0.12f, 0.45f, 0.12f);
            var tr = go.AddComponent<TrailRenderer>();
            tr.time = 0.6f; tr.startWidth = 0.35f; tr.endWidth = 0.05f;
            tr.sharedMaterial = FxUtil.Alpha;
            tr.startColor = new Color(0.85f, 0.82f, 0.78f, 0.7f); tr.endColor = new Color(0.5f, 0.5f, 0.5f, 0f);
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var r = go.AddComponent<VehicleRocket>();
            r.m_Trail = tr;
            return r;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            m_Life -= dt;
            Vector3 p = transform.position;
            float step = m_Speed * dt;
            if (Ballistics.RaycastClosest(p, m_Dir, step, m_Ignore, out var h)) { Detonate(h.point - m_Dir * 0.2f); return; }
            transform.position = p + m_Dir * step;
            if (m_Life <= 0f) Detonate(transform.position);
        }

        void Detonate(Vector3 at)
        {
            ExplosionFx.Play(at, 1.1f);
            Explosion.Apply(at, m_Radius, m_Damage, m_Instigator, "Roket", SCLayers.EnvironmentMask);
            m_Instigator = null; m_Ignore = null;
            s_Pool.Release(this);
        }
    }
}
