using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Throwables
{
    /// <summary>
    /// Sis bombası bulutu: 18 sn yoğun gri duman. Botlar görüş kontrolünde SmokeVolume.Blocks(göz, hedef) kullanır.
    /// Bulut ilk 2 sn içinde tam yarıçapa büyür, son 3 sn'de incelir. Merkezi havuzdan gelir.
    /// Parçacık yoğunluğu grafik ayarına BAĞLI DEĞİLDİR: düşük grafik kullanan oyuncu sisin arkasını görmemelidir.
    /// </summary>
    public class SmokeVolume : MonoBehaviour
    {
        static readonly List<SmokeVolume> s_All = new List<SmokeVolume>();
        public static IReadOnlyList<SmokeVolume> All => s_All;

        public float duration = 18f;
        public float maxRadius = 6.5f;
        public float Age { get; private set; }

        ParticleSystem m_Ps;
        SphereCollider m_Trigger;

        /// <summary>Şu anki etkili yarıçap (görüşü kesen kısım).</summary>
        public float Radius
        {
            get
            {
                float grow = Mathf.Clamp01(Age / 2f);
                float fade = Mathf.Clamp01((duration - Age) / 3f);
                return maxRadius * Mathf.Sqrt(grow) * fade;
            }
        }

        /// <summary>a ile b arasındaki görüş hattı herhangi bir sis bulutundan geçiyor mu?</summary>
        public static bool Blocks(Vector3 a, Vector3 b)
        {
            for (int i = 0; i < s_All.Count; i++)
            {
                var s = s_All[i];
                if (s == null) continue;
                float r = s.Radius * 0.85f;
                if (r <= 0.2f) continue;
                if (SegmentSphere(a, b, s.transform.position + Vector3.up * 1.2f, r)) return true;
            }
            return false;
        }

        /// <summary>Nokta sisin içinde mi (içerideki karakter de görünmez sayılır)?</summary>
        public static bool Inside(Vector3 p)
        {
            foreach (var s in s_All)
                if (s != null && (p - (s.transform.position + Vector3.up * 1.2f)).sqrMagnitude < s.Radius * s.Radius * 0.7f) return true;
            return false;
        }

        public static bool SegmentSphere(Vector3 a, Vector3 b, Vector3 c, float r)
        {
            Vector3 ab = b - a;
            float len2 = ab.sqrMagnitude;
            float t = len2 > 1e-6f ? Mathf.Clamp01(Vector3.Dot(c - a, ab) / len2) : 0f;
            return (a + ab * t - c).sqrMagnitude <= r * r;
        }

        public static SmokeVolume Spawn(Vector3 pos)
        {
            var s = Pool.Get();
            s.transform.position = pos;
            s.Age = 0f;
            s.m_Trigger.radius = 0.1f;
            s.m_Ps.Play();
            return s;
        }

        static BoundedPool<SmokeVolume> s_Pool;
        static BoundedPool<SmokeVolume> Pool => s_Pool ??= ObjectPoolManager.Create("SisBulutu", 24, Create, null, x => x.m_Ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear));
        /// <summary>Maç başında hazırlanır: ilk sis bombasında takılma olmaz.</summary>
        public static void Warm(int total, int reserve) { Pool.Reserve = reserve; Pool.Prewarm(total); }

        static SmokeVolume Create()
        {
            var go = new GameObject("SisBulutu");
            go.transform.SetParent(ObjectPoolManager.Root, false);
            var s = go.AddComponent<SmokeVolume>();
            go.SetActive(false);
            return s;
        }

        void Awake()
        {
            m_Ps = FxUtil.System(transform, "Sis", FxUtil.Alpha, 7f, 10f, 3.5f, 6f, 0.4f, 1.4f,
                FxUtil.Fade(new Color(0.7f, 0.71f, 0.72f), new Color(0.8f, 0.8f, 0.8f), 0.92f, 0.15f), -0.01f, 1.6f);
            var main = m_Ps.main;
            main.loop = true;
            main.duration = duration;
            main.maxParticles = 220;
            var sh = m_Ps.shape; sh.radius = 1.2f; sh.shapeType = ParticleSystemShapeType.Hemisphere;
            m_Ps.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var em = m_Ps.emission; em.rateOverTime = 22f;
            var vel = m_Ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f); vel.y = new ParticleSystem.MinMaxCurve(0.05f, 0.25f); vel.z = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
            m_Trigger = gameObject.AddComponent<SphereCollider>();
            m_Trigger.isTrigger = true;
            m_Trigger.center = Vector3.up * 1.2f;
            m_Trigger.radius = 0.1f;
        }

        void OnEnable() { s_All.Add(this); }
        void OnDisable() { s_All.Remove(this); }

        void Update()
        {
            Age += Time.deltaTime;
            m_Trigger.radius = Mathf.Max(0.1f, Radius);
            if (Age > duration - 4f && m_Ps.isEmitting) m_Ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (Age > duration + 6f) s_Pool.Release(this);
        }
    }
}
