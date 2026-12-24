using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Performans izleme: ortalama FPS, %1 ve %0,1 düşük FPS, sıçrama, CPU/GPU süresi, çöp toplama, bellek, ısı.
    /// Ölçüm her derlemede ucuz biçimde çalışır (kararlar için); dosyaya yazma yalnızca geliştirme derlemesinde ya da
    /// PerformanceMonitor.Record açıkken yapılır. Dosya: persistentDataPath/performans/*.csv (en çok beş dosya tutulur).
    /// </summary>
    public sealed class PerformanceMonitor
    {
        const string RecordKey = "perfKayit";
        /// <summary>CSV kaydı (geliştirme derlemesinde profil ayarıyla kendiliğinden açılır).</summary>
        public static bool Record { get => PlayerPrefs.GetInt(RecordKey, 0) == 1; set => PlayerPrefs.SetInt(RecordKey, value ? 1 : 0); }

        public readonly FrameStats Stats = new FrameStats(4096);   // 60 FPS'te yaklaşık 68 saniye
        public float CpuMs { get; private set; }
        public float GpuMs { get; private set; }
        public bool HasCpu => CpuMs > 0f;
        public bool HasGpu => GpuMs > 0f;
        public string FilePath { get; private set; }

        StringBuilder m_Buf; bool m_Recording; float m_FlushTimer, m_RowTimer, m_Interval = 1f, m_Time;
        int m_GcLast; long m_ManagedLast; float m_GcKb;

        /// <summary>Her kare: yalnızca sayısal iş, bellek ayırmaz.</summary>
        public void Frame(float dt, bool focused, out bool timing)
        {
            timing = UnityApi.ReadFrameTiming(out float c, out float g);
            CpuMs = c; GpuMs = g;
            if (focused && dt < 0.5f) Stats.Add(dt * 1000f);
        }

        public void Start(PerformanceProfile p)
        {
            m_Interval = Mathf.Max(0.25f, p.csvInterval);
            m_GcLast = GC.CollectionCount(0); m_ManagedLast = GC.GetTotalMemory(false);
            m_Recording = Record || (Debug.isDebugBuild && p.csvInDevelopment && !Application.isEditor);
            if (!m_Recording) return;
            try
            {
                string dir = Path.Combine(Application.persistentDataPath, "performans");
                Directory.CreateDirectory(dir);
                var old = Directory.GetFiles(dir, "*.csv"); Array.Sort(old, StringComparer.Ordinal);
                for (int i = 0; i <= old.Length - 5; i++) File.Delete(old[i]);   // yalnız bu klasördeki eski kayıtlar
                FilePath = Path.Combine(dir, "perf_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");
                m_Buf = new StringBuilder(8192);
                m_Buf.Append("# ").Append(DevicePerformanceDetector.Summary()).Append('\n').Append(PerfReport.Header).Append('\n');
                Flush();
            }
            catch (Exception e) { m_Recording = false; Debug.LogWarning("[Performans] Kayıt açılamadı: " + e.Message); }
        }

        /// <summary>Saniyede bir: çöp toplama hızı ve (kayıt açıksa) CSV satırı.</summary>
        public void Tick(float dt, ref PerfReport.Row row)
        {
            m_Time += dt;
            long now = GC.GetTotalMemory(false);
            int gc = GC.CollectionCount(0);
            // toplama olan aralıkta fark eksiye düşer: son bilinen hız korunur
            if (gc == m_GcLast && now >= m_ManagedLast && dt > 0f) m_GcKb = (now - m_ManagedLast) / 1024f / dt;
            m_ManagedLast = now; m_GcLast = gc;
            if (!m_Recording) return;
            m_RowTimer += dt; m_FlushTimer += dt;
            if (m_RowTimer >= m_Interval)
            {
                m_RowTimer = 0f;
                row.time = m_Time; row.cpuMs = CpuMs; row.gpuMs = GpuMs; row.hasCpu = HasCpu; row.hasGpu = HasGpu;
                row.managedMb = now / (1024f * 1024f); row.allocatedMb = MemoryOptimizationManager.AllocatedMb;
                row.gcCount = gc; row.gcKbPerSec = m_GcKb; row.stats = Stats.Summarize();
                PerfReport.Append(m_Buf, row);
            }
            if (m_FlushTimer >= 10f) { m_FlushTimer = 0f; Flush(); }
        }

        public float GcKbPerSecond => m_GcKb;

        /// <summary>Tampondaki satırları dosyaya ekler (10 saniyede bir, arka plana geçerken, kapanırken).</summary>
        public void Flush()
        {
            if (!m_Recording || m_Buf == null || m_Buf.Length == 0) return;
            try { File.AppendAllText(FilePath, m_Buf.ToString()); }
            catch (Exception) { m_Recording = false; }
            m_Buf.Clear();
        }
    }
}
