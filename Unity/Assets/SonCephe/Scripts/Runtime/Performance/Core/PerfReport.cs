using System;
using System.Globalization;
using System.Text;

namespace SonCephe.Performance
{
    /// <summary>CSV performans kaydının biçimi (saf). Ölçülemeyen değer 0 değil "yok" yazılır; uydurma değer olmaz.</summary>
    public static class PerfReport
    {
        public const string Header = "sure_s,sahne,seviye,basamak,olcek,hedef_fps,ort_fps,yuzde1_fps,binde1_fps,ort_ms,p95_ms,maks_ms,sicrama,cpu_ms,gpu_ms,darbogaz,isi,isi_kaynak,yonetilen_mb,ayrilmis_mb,bos_ram_mb,gc_sayisi,gc_kb_sn,etkin_havuz,bos_havuz,karakter,yuklu_hucre";

        public struct Row
        {
            public float time, scale, cpuMs, gpuMs, managedMb, allocatedMb, gcKbPerSec;
            public string scene;
            public int level, drop, targetFps, thermal, availableMb, gcCount, poolActive, poolIdle, characters, cells;
            public bool hasCpu, hasGpu, thermalFromSystem;
            public Bottleneck bottleneck;
            public FrameStats.Summary stats;
        }

        public static void Append(StringBuilder sb, in Row r)
        {
            F(sb, r.time, "0"); sb.Append(Clean(r.scene)).Append(','); I(sb, r.level); I(sb, r.drop); F(sb, r.scale, "0.00"); I(sb, r.targetFps);
            F(sb, r.stats.avgFps, "0.0"); F(sb, r.stats.low1Fps, "0.0"); F(sb, r.stats.low01Fps, "0.0"); F(sb, r.stats.avgMs, "0.00"); F(sb, r.stats.p95Ms, "0.00"); F(sb, r.stats.maxMs, "0.0"); I(sb, r.stats.spikes);
            if (r.hasCpu) F(sb, r.cpuMs, "0.00"); else sb.Append("yok,");
            if (r.hasGpu) F(sb, r.gpuMs, "0.00"); else sb.Append("yok,");
            sb.Append(r.bottleneck == Bottleneck.None ? "-" : r.bottleneck == Bottleneck.Gpu ? "GPU" : r.bottleneck == Bottleneck.Cpu ? "CPU" : "?").Append(',');
            I(sb, r.thermal); sb.Append(r.thermalFromSystem ? "sistem," : "tahmin,");
            F(sb, r.managedMb, "0.0"); F(sb, r.allocatedMb, "0");
            if (r.availableMb > 0) I(sb, r.availableMb); else sb.Append("yok,");
            I(sb, r.gcCount); F(sb, r.gcKbPerSec, "0"); I(sb, r.poolActive); I(sb, r.poolIdle); I(sb, r.characters);
            sb.Append(r.cells).Append('\n');
        }

        static string Clean(string s) => string.IsNullOrEmpty(s) ? "-" : s.Replace(',', ' ').Replace('\n', ' ');
        static void I(StringBuilder sb, int v) => sb.Append(v).Append(',');
        static void F(StringBuilder sb, float v, string f) => sb.Append(v.ToString(f, CultureInfo.InvariantCulture)).Append(',');
    }

    /// <summary>
    /// İlk açılıştaki kısa ölçüm (saf): ısınma süresinden sonra belirli süre kare biriktirir; sıçramalar ortalamaya katılmaz (medyan).
    /// </summary>
    public sealed class ShortBenchmark
    {
        readonly float m_Skip, m_Length; readonly float[] m_Work;
        int m_N; float m_T; bool m_AnyWork;
        public bool Done { get; private set; }
        public bool HasWork => m_AnyWork;
        public float MedianMs { get; private set; }
        public float Elapsed => m_T;

        public ShortBenchmark(float skipSeconds, float seconds, int maxFrames = 900) { m_Skip = skipSeconds; m_Length = seconds; m_Work = new float[Math.Max(30, maxFrames)]; }

        /// <summary>Kare ekler; ölçüm bu karede bittiyse true.</summary>
        public bool Add(float frameMs, float cpuMs, float gpuMs)
        {
            if (Done) return false;
            m_T += frameMs * 0.001f;
            if (m_T < m_Skip) return false;
            float work = Math.Max(cpuMs, gpuMs);
            if (work > 0.01f && !m_AnyWork) { m_AnyWork = true; m_N = 0; }   // zamanlama gelince yalnız gerçek iş süreleri kullanılır
            if (m_AnyWork) { if (work > 0.01f && m_N < m_Work.Length) m_Work[m_N++] = work; }
            else if (m_N < m_Work.Length) m_Work[m_N++] = frameMs;
            if (m_T < m_Skip + m_Length || m_N < 30) return false;
            Array.Sort(m_Work, 0, m_N);
            MedianMs = m_Work[m_N / 2];
            Done = true;
            return true;
        }

        public void Restart() { m_N = 0; m_T = 0f; m_AnyWork = false; Done = false; MedianMs = 0f; }
    }
}
