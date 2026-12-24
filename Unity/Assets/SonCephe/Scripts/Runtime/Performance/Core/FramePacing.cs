using System;
using System.Collections.Generic;

namespace SonCephe.Performance
{
    public enum Bottleneck { None = 0, Gpu = 1, Cpu = 2, Unknown = 3 }

    /// <summary>Kare bütçesi, darboğaz ayrımı ve ekrana uyan alt kare hızları (saf).</summary>
    public static class FramePacing
    {
        public static float BudgetMs(int fps) => fps > 0 ? 1000f / fps : 16.667f;

        /// <summary>
        /// Darboğaz: iş süresi bütçenin overRatio katını aşan taraf. İki taraf da aşıyorsa büyük olan.
        /// GPU süresi okunamıyorsa: kare geç kalıyor ve CPU süresi biliniyorsa CPU bütçe içindeyse GPU, yoksa bilinmiyor.
        /// </summary>
        public static Bottleneck Find(in FrameSample s, float budgetMs, float overRatio = 0.97f, float lateRatio = 1.06f)
        {
            float lim = budgetMs * overRatio;
            bool late = s.frameMs > budgetMs * lateRatio;
            if (s.hasGpu && s.hasCpu)
            {
                bool g = s.gpuMs > lim, c = s.cpuMs > lim;
                if (g && c) return s.gpuMs >= s.cpuMs ? Bottleneck.Gpu : Bottleneck.Cpu;
                if (g) return Bottleneck.Gpu;
                if (c) return Bottleneck.Cpu;
                return Bottleneck.None;   // iş bütçede; geç kalma varsa kare aralığı/işletim sistemi kaynaklı
            }
            if (!late) return Bottleneck.None;
            if (s.hasCpu) return s.cpuMs > lim ? Bottleneck.Cpu : Bottleneck.Gpu;
            return Bottleneck.Unknown;
        }

        /// <summary>
        /// Ekran yenilemesinin tam böleni olan bir alt kare hızı (düzgün kare aralığı): 60 Hz'de 60→30, 120 Hz'de 120→60→40→30, 90 Hz'de 90→45→30.
        /// En az minFps.
        /// </summary>
        public static int LowerCadence(int fps, float refreshHz, int minFps = 30)
        {
            if (fps <= minFps) return fps;
            int hz = Math.Max(minFps, (int)Math.Round(refreshHz));
            for (int d = 1; d <= 8; d++)
            {
                int f = hz / d;
                if (f < minFps) break;
                if (f <= fps * 0.8f) return f;
            }
            return minFps;
        }

        /// <summary>İstenen kare hızı seçeneklerde yoksa: istenenden küçük en büyük seçenek, o da yoksa ilk seçenek.</summary>
        public static int Supported(IList<int> options, int wanted)
        {
            if (options == null || options.Count == 0) return wanted;
            int best = -1;
            for (int i = 0; i < options.Count; i++) if (options[i] <= wanted && options[i] > best) best = options[i];
            return best > 0 ? best : options[0];
        }
    }
}
