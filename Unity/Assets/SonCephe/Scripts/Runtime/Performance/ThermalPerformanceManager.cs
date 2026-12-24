using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Isı yönetimi: işletim sisteminin ısı durumunu okur, okunamıyorsa kare süresindeki uzun süreli kötüleşmeden tahmin eder.
    /// Sonuç geçici sınırlardır (FPS, çözünürlük üst sınırı, en az kalite basamağı); soğuyunca kademeli kalkar.
    /// </summary>
    public sealed class ThermalPerformanceManager
    {
        public readonly ThermalPolicy Policy = new ThermalPolicy();
        readonly ThermalEstimator m_Estimator = new ThermalEstimator();
        float m_Timer;

        /// <summary>Isı bilgisi işletim sisteminden mi geliyor (false: tahmin).</summary>
        public bool FromSystem { get; private set; }
        public ThermalLevel Level => Policy.Level;

        public void SetSettings(ThermalPolicy.Settings s) => Policy.settings = s;

        /// <summary>Kare penceresi: tahmin için iş süresi biriktirilir.</summary>
        public void AddWindow(in FrameSample s, int stateKey)
        {
            if (FromSystem) return;
            float work = Mathf.Max(s.hasCpu ? s.cpuMs : 0f, s.hasGpu ? s.gpuMs : 0f);
            m_Estimator.Add(work > 0f ? work : s.frameMs, s.seconds, stateKey);
        }

        /// <summary>Saniyede bir çağrılır; iki saniyede bir okur. Isı düzeyi değiştiyse true.</summary>
        public bool Tick(float dt)
        {
            m_Timer += dt;
            if (m_Timer < 2f) return false;
            float step = m_Timer; m_Timer = 0f;
            FromSystem = PlatformBridge.TryThermal(out var raw);
            if (!FromSystem) raw = m_Estimator.Level;
            return Policy.Read(raw, step);
        }

        public void OnSceneChanged() => m_Estimator.Clear();
    }
}
