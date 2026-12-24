using System;

namespace SonCephe.Performance
{
    /// <summary>
    /// Kare süresi istatistiği: ortalama, en yavaş %1 ve %0,1 karenin FPS karşılığı, sıçrama sayısı.
    /// Halka tampon baştan ayrılır; kare başına bellek ayırmaz. Sıralama yalnızca Summarize çağrılınca, hazır tamponda yapılır.
    /// </summary>
    public sealed class FrameStats
    {
        public struct Summary
        {
            public int frames;
            public float avgMs, avgFps, minMs, maxMs, low1Fps, low01Fps, p95Ms;
            public int spikes;
        }

        readonly float[] m_Ring, m_Sort;
        int m_Head, m_Count;
        float m_Ema;
        int m_Spikes;

        /// <summary>Sıçrama: kare hem hareketli ortalamanın bu katını hem de SpikeMinMs'yi aşar.</summary>
        public float spikeRatio = 2f;
        public float spikeMinMs = 25f;

        public FrameStats(int capacity)
        {
            capacity = Math.Max(16, capacity);
            m_Ring = new float[capacity];
            m_Sort = new float[capacity];
        }

        public int Count => m_Count;
        public int Capacity => m_Ring.Length;
        public int Spikes => m_Spikes;
        /// <summary>Hareketli ortalama kare süresi (ms).</summary>
        public float SmoothMs => m_Ema;

        /// <summary>Bir kareyi ekler; kare sıçrama ise true döner.</summary>
        public bool Add(float ms)
        {
            if (!(ms > 0f) || float.IsInfinity(ms)) return false;
            bool spike = m_Count >= 8 && ms > spikeMinMs && ms > m_Ema * spikeRatio;
            if (spike) m_Spikes++;
            m_Ring[m_Head] = ms;
            m_Head = (m_Head + 1) % m_Ring.Length;
            if (m_Count < m_Ring.Length) m_Count++;
            // sıçrama ortalamayı tek başına kaldırmasın
            float v = spike ? Math.Min(ms, m_Ema * spikeRatio) : ms;
            m_Ema = m_Ema <= 0f ? v : m_Ema + (v - m_Ema) * 0.05f;
            return spike;
        }

        public void Clear() { m_Head = 0; m_Count = 0; m_Ema = 0f; m_Spikes = 0; }

        /// <summary>
        /// "%1 low": en yavaş karelerin yüzde birinin ortalama süresinin FPS karşılığı (en az bir kare).
        /// Yeterli kare yoksa (%0,1 için 1000'in altı) eldeki en yavaş kare kullanılır.
        /// </summary>
        public Summary Summarize()
        {
            var s = new Summary { frames = m_Count, spikes = m_Spikes };
            if (m_Count == 0) return s;
            int start = (m_Head - m_Count + m_Ring.Length) % m_Ring.Length;
            double sum = 0d;
            for (int i = 0; i < m_Count; i++) { float v = m_Ring[(start + i) % m_Ring.Length]; m_Sort[i] = v; sum += v; }
            Array.Sort(m_Sort, 0, m_Count);
            s.avgMs = (float)(sum / m_Count);
            s.avgFps = 1000f / s.avgMs;
            s.minMs = m_Sort[0];
            s.maxMs = m_Sort[m_Count - 1];
            s.p95Ms = m_Sort[Math.Min(m_Count - 1, (int)(m_Count * 0.95f))];
            s.low1Fps = LowFps(0.01f);
            s.low01Fps = LowFps(0.001f);
            return s;
        }

        float LowFps(float share)
        {
            int n = Math.Max(1, (int)Math.Round(m_Count * share));
            double sum = 0d;
            for (int i = 0; i < n; i++) sum += m_Sort[m_Count - 1 - i];
            return (float)(1000d / (sum / n));
        }
    }

    /// <summary>Kısa pencerelerde CPU / GPU / kare süresi ortalaması (kapalı döngü kararları için).</summary>
    public struct TimingWindow
    {
        double m_Frame, m_Cpu, m_Gpu; int m_N, m_NT; float m_Time;
        public void Add(float frameMs, float cpuMs, float gpuMs, bool timing)
        {
            m_Frame += frameMs; m_N++; m_Time += frameMs * 0.001f;
            if (timing) { m_Cpu += cpuMs; m_Gpu += gpuMs; m_NT++; }
        }
        public float Seconds => m_Time;
        public int Frames => m_N;
        public FrameSample Take()
        {
            var s = new FrameSample { frames = m_N, seconds = m_Time };
            if (m_N > 0) s.frameMs = (float)(m_Frame / m_N);
            // ölçüm karelerin en az yarısında varsa geçerli say
            if (m_NT * 2 >= m_N && m_NT > 0) { s.cpuMs = (float)(m_Cpu / m_NT); s.gpuMs = (float)(m_Gpu / m_NT); s.hasCpu = s.cpuMs > 0.01f; s.hasGpu = s.gpuMs > 0.01f; }
            this = default;
            return s;
        }
    }

    /// <summary>Bir değerlendirme penceresinin sonucu.</summary>
    public struct FrameSample
    {
        public int frames;
        public float seconds, frameMs, cpuMs, gpuMs;
        public bool hasCpu, hasGpu;
    }
}
