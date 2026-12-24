using System;
using System.Collections.Generic;

namespace SonCephe.Performance
{
    /// <summary>Cihaz performans sınıfı (beş sınıf).</summary>
    public enum DeviceTier { CokDusuk = 0, Dusuk = 1, Orta = 2, Yuksek = 3, CokYuksek = 4 }

    public enum DeviceOs { Other = 0, Android = 1, IOS = 2 }
    public enum DeviceGfxApi { Other = 0, GLES3 = 1, Vulkan = 2, Metal = 3 }

    /// <summary>Sınıflandırmanın okuduğu donanım bilgileri. UnityEngine'e bağlı değildir (testlerde elle doldurulur).</summary>
    [Serializable]
    public struct DeviceInfo
    {
        public DeviceOs os;
        public int osMajor;            // Android: API düzeyi (26 = 8.0), iOS: ana sürüm (15)
        public string model, cpu, gpu;
        public int cores, cpuMhz;
        public int ramMb, availableRamMb; // availableRamMb 0 = bilinmiyor
        public int vramMb;
        public DeviceGfxApi api;
        public bool computeShaders;
        public int width, height;
        public float refreshHz;
    }

    /// <summary>
    /// Saf sınıflandırıcı: GPU ailesi, işlemci, bellek, çizim arabirimi ve ekran çözünürlüğü tek bir puanda birleşir;
    /// kısa gerçek kare süresi ölçümü sonucu en çok bir sınıf düzeltir. RAM ya da model adı tek başına karar vermez.
    /// GPU puanları kaba bir sıralamadır (0-100); amaç doğru başlangıç noktasıdır, son sözü ölçüm söyler.
    /// </summary>
    public static class DeviceClassifier
    {
        public const float WeightGpu = 0.55f, WeightCpu = 0.25f, WeightRam = 0.20f;
        /// <summary>Sınıf alt eşikleri (Dusuk, Orta, Yuksek, CokYuksek).</summary>
        public static readonly float[] Thresholds = { 18f, 38f, 62f, 82f };

        public struct Result
        {
            public DeviceTier tier;
            public float score, gpuScore, cpuScore, ramScore, pixelFactor;
            public bool gpuKnown;
        }

        public static Result Classify(in DeviceInfo d)
        {
            var r = new Result();
            float gpu = GpuScore(d);
            r.gpuKnown = gpu >= 0f;
            r.cpuScore = CpuScore(d);
            r.ramScore = RamScore(d.ramMb, d.os);
            // tanınmayan GPU: işlemci ve bellekten temkinli tahmin, ölçüm yapılana kadar en çok Orta
            r.gpuScore = r.gpuKnown ? gpu : Math.Min(50f, (r.cpuScore + r.ramScore) * 0.5f);
            r.pixelFactor = PixelFactor(d.width, d.height);
            float gpuEff = r.gpuScore * r.pixelFactor;
            if (d.api == DeviceGfxApi.GLES3 && !d.computeShaders) gpuEff *= 0.9f;   // eski sürücü sınıfı
            r.score = WeightGpu * gpuEff + WeightCpu * r.cpuScore + WeightRam * r.ramScore;

            int t = 0;
            while (t < Thresholds.Length && r.score >= Thresholds[t]) t++;
            // darboğaz sınırları: zincirin en zayıf halkası sınıfı aşağı çeker
            if (d.ramMb > 0 && d.ramMb < 2000) t = Math.Min(t, (int)DeviceTier.CokDusuk);
            else if (d.ramMb > 0 && d.ramMb < 3300 && d.os != DeviceOs.IOS) t = Math.Min(t, (int)DeviceTier.Dusuk);
            if (r.gpuKnown && gpuEff < 14f) t = Math.Min(t, (int)DeviceTier.CokDusuk);
            else if (r.gpuKnown && gpuEff < 24f) t = Math.Min(t, (int)DeviceTier.Dusuk);
            if (!r.gpuKnown) t = Math.Min(t, (int)DeviceTier.Orta);
            r.tier = (DeviceTier)t;
            return r;
        }

        // ------------------------------------------------------------ puanlar
        public static float CpuScore(in DeviceInfo d)
        {
            if (d.os == DeviceOs.IOS) { float a = AppleScore(d); if (a >= 0f) return a; }
            int cores = Math.Max(1, d.cores);
            float c = cores >= 8 ? 45f : cores >= 6 ? 32f : cores >= 4 ? 16f : 6f;
            // frekans bilinmiyorsa (0) çekirdek sayısına göre ortalama kabul
            float mhz = d.cpuMhz > 0 ? d.cpuMhz : cores >= 8 ? 2200f : 1800f;
            float f = Clamp((mhz - 1300f) / (3200f - 1300f), 0f, 1f) * 55f;
            return Clamp(c + f, 0f, 100f);
        }

        public static float RamScore(int mb, DeviceOs os)
        {
            if (mb <= 0) return 30f;
            float gb = mb / 1024f;
            // iOS aynı RAM ile daha az arka plan yükü taşır: 3 GB iPhone, 4-5 GB Android'e yakın
            if (os == DeviceOs.IOS) gb *= 1.45f;
            return Clamp((gb - 1.5f) / (10f - 1.5f), 0f, 1f) * 100f;
        }

        /// <summary>Yerel çözünürlük yükü: FHD+ (1080x2340) = 1; daha yüksek ekran aynı GPU'yu zorlar.</summary>
        public static float PixelFactor(int w, int h)
        {
            if (w <= 0 || h <= 0) return 1f;
            float mp = (float)w * h / (1080f * 2340f);
            return Clamp(1f - 0.18f * (mp - 1f), 0.75f, 1.1f);
        }

        /// <summary>GPU adından kaba güç puanı (0-100); tanınmıyorsa -1.</summary>
        public static float GpuScore(in DeviceInfo d)
        {
            if (d.os == DeviceOs.IOS) { float a = AppleScore(d); if (a >= 0f) return a; }
            string g = d.gpu;
            if (string.IsNullOrEmpty(g)) return -1f;
            string s = g.ToLowerInvariant();
            int n;
            if (s.Contains("adreno")) { n = NumberAfter(s, "adreno"); return n < 0 ? -1f : Adreno(n); }
            if (s.Contains("immortalis")) { n = NumberAfter(s, "immortalis"); return n >= 900 ? 100f : n >= 720 ? 97f : 92f; }
            if (s.Contains("mali"))
            {
                float b = Mali(s);
                if (b < 0f) return -1f;
                int mc = Math.Max(NumberAfter(s, "mc"), NumberAfter(s, "mp"));
                if (mc > 0) b *= mc <= 1 ? 0.7f : mc <= 2 ? 0.85f : mc >= 14 ? 1.2f : mc >= 10 ? 1.1f : 1f;
                return Math.Min(100f, b);
            }
            if (s.Contains("xclipse")) { n = NumberAfter(s, "xclipse"); return n >= 940 ? 95f : n >= 920 ? 84f : n >= 530 ? 48f : 60f; }
            if (s.Contains("maleoon")) return 74f;
            if (s.Contains("powervr"))
            {
                if (s.Contains("b-series") || s.Contains("bxm")) return 24f;
                if (s.Contains("gm9446")) return 30f;
                if (s.Contains("gt7600") || s.Contains("gt 7600")) return 28f;
                if (s.Contains("ge8") || s.Contains("rogue")) return 10f;
                return 12f;
            }
            if (s.Contains("apple")) { n = NumberAfter(s, "apple a"); return n > 0 ? AppleChip(n) : 90f; } // M serisi iPad
            if (s.Contains("tegra")) return 32f;
            return -1f;
        }

        static float Adreno(int n)
        {
            if (n >= 800) return 100f;
            if (n >= 750) return 100f; if (n >= 740) return 95f; if (n >= 735) return 86f; if (n >= 730) return 88f;
            if (n >= 725) return 78f; if (n >= 720) return 58f; if (n >= 710) return 44f; if (n >= 700) return 16f;
            if (n >= 680) return 80f; if (n >= 660) return 80f; if (n >= 650) return 72f; if (n >= 642) return 44f;
            if (n >= 640) return 62f; if (n >= 630) return 52f; if (n >= 620) return 36f; if (n >= 615) return 28f; if (n >= 600) return 18f;
            if (n >= 540) return 48f; if (n >= 530) return 38f; if (n >= 512) return 24f; if (n >= 508) return 18f; if (n >= 500) return 13f;
            if (n >= 430) return 26f; if (n >= 418) return 20f; if (n >= 400) return 8f;
            if (n >= 330) return 14f;
            return 6f;
        }

        static float Mali(string s)
        {
            int g = NumberAfter(s, "-g"); if (g < 0) g = NumberAfter(s, "mali g");
            if (g > 0)
            {
                switch (g)
                {
                    case 31: return 10f; case 51: return 16f; case 52: return 24f; case 57: return 30f; case 68: return 40f;
                    case 71: return 36f; case 72: return 38f; case 76: return 54f; case 77: return 66f; case 78: return 74f;
                    case 310: return 26f; case 510: return 44f; case 610: return 74f; case 615: return 80f; case 620: return 82f;
                    case 710: return 86f; case 715: return 92f; case 720: return 95f; case 725: return 96f; case 925: return 100f;
                }
                return g >= 700 ? 90f : g >= 600 ? 74f : g >= 300 ? 30f : g >= 70 ? 45f : 14f;
            }
            int t = NumberAfter(s, "-t");
            if (t < 0) return s.Contains("mali-4") ? 3f : -1f;
            if (t >= 880) return 28f; if (t >= 860) return 16f; if (t >= 830) return 9f; if (t >= 760) return 22f; if (t >= 720) return 7f;
            return 8f;
        }

        /// <summary>iPhone/iPad: model numarasından yonga kuşağı, olmazsa GPU adındaki "Apple A.." numarası.</summary>
        static float AppleScore(in DeviceInfo d)
        {
            int major = ModelMajor(d.model, "iPhone");
            if (major > 0)
            {
                // iPhone10,x = 8/8 Plus/X (A11), 11 = XS/XR (A12), 12 = 11 (A13), 13 = 12 (A14), 14 = 13/14 (A15), 15 = 14 Pro/15 (A16), 16+ = 15 Pro ve sonrası
                switch (major)
                {
                    case 8: return 26f; case 9: return 32f; case 10: return 38f; case 11: return 48f; case 12: return 56f;
                    case 13: return 62f; case 14: return 78f; case 15: return 84f;
                }
                return major >= 16 ? 96f : 14f;
            }
            if (!string.IsNullOrEmpty(d.gpu))
            {
                string s = d.gpu.ToLowerInvariant();
                int n = NumberAfter(s, "apple a");
                if (n > 0) return AppleChip(n);
                if (s.Contains("apple m")) return 96f;
            }
            return -1f;
        }

        static float AppleChip(int n)
        {
            switch (n)
            {
                case 8: return 18f; case 9: return 26f; case 10: return 32f; case 11: return 38f; case 12: return 48f; case 13: return 56f;
                case 14: return 62f; case 15: return 78f; case 16: return 84f;
            }
            return n >= 17 ? 96f : 12f;
        }

        /// <summary>"iPhone12,1" → 12; uymuyorsa -1.</summary>
        public static int ModelMajor(string model, string prefix)
        {
            if (string.IsNullOrEmpty(model) || !model.StartsWith(prefix, StringComparison.Ordinal)) return -1;
            int v = 0, i = prefix.Length, k = 0;
            for (; i < model.Length && model[i] >= '0' && model[i] <= '9'; i++, k++) v = v * 10 + (model[i] - '0');
            return k > 0 ? v : -1;
        }

        /// <summary>key'den sonraki ilk sayı (aradaki boşluk, "(tm)" ve harf olmayan işaretler atlanır); yoksa -1.</summary>
        public static int NumberAfter(string s, string key)
        {
            int at = s.IndexOf(key, StringComparison.Ordinal);
            while (at >= 0)
            {
                int i = at + key.Length;
                if (i + 4 <= s.Length && string.CompareOrdinal(s, i, " (tm", 0, 4) == 0) { i = s.IndexOf(')', i); if (i < 0) return -1; i++; }
                while (i < s.Length && (s[i] == ' ' || s[i] == '-' || s[i] == 'g')) i++;
                int v = 0, k = 0;
                for (; i < s.Length && s[i] >= '0' && s[i] <= '9'; i++, k++) v = v * 10 + (s[i] - '0');
                if (k > 0) return v;
                at = s.IndexOf(key, at + 1, StringComparison.Ordinal);
            }
            return -1;
        }

        // ------------------------------------------------------------ gerçek ölçümle düzeltme
        /// <summary>
        /// Kısa ölçümün önerdiği düzeltme: -1, 0, +1. budgetMs hedef karenin süresi; workMs gerçek iş süresi
        /// (CPU ve GPU'nun büyüğü). hasWork false ise yalnızca kare aralığı bilinir: kare sınırı yüzünden "rahat" kararı verilemez.
        /// </summary>
        public static int MeasuredAdjust(float workMs, float budgetMs, bool hasWork, bool gpuKnown)
        {
            if (workMs <= 0f || budgetMs <= 0f) return 0;
            float k = workMs / budgetMs;
            if (k > 1.25f) return -1;
            // yalnızca GPU'su tanınmayan ve gerçekten ölçülebilen cihaz yukarı alınır
            if (hasWork && !gpuKnown && k < 0.45f) return 1;
            return 0;
        }

        public static DeviceTier Adjust(DeviceTier t, int delta) => (DeviceTier)Math.Max(0, Math.Min(4, (int)t + Math.Max(-1, Math.Min(1, delta))));

        // ------------------------------------------------------------ minimum gereksinim
        /// <summary>Karşılanmayan minimum gereksinimler (boşsa cihaz uygun). Android 8.0 (API 26) + 3 GB, iOS 15 + iPhone 8 Plus sınıfı.</summary>
        public static List<string> MinimumProblems(in DeviceInfo d)
        {
            var l = new List<string>();
            if (d.os == DeviceOs.Android)
            {
                if (d.osMajor > 0 && d.osMajor < 26) l.Add("Android sürümü 8.0'dan eski (API " + d.osMajor + ")");
                // 3 GB telefonlar sisteme ayrılan pay yüzünden 2,6-2,9 GB bildirir
                if (d.ramMb > 0 && d.ramMb < 2600) l.Add("RAM 3 GB'ın altında (" + d.ramMb + " MB)");
                if (d.api == DeviceGfxApi.Other) l.Add("Vulkan ya da OpenGL ES 3 yok");
            }
            else if (d.os == DeviceOs.IOS)
            {
                if (d.osMajor > 0 && d.osMajor < 15) l.Add("iOS sürümü 15'ten eski (" + d.osMajor + ")");
                int m = ModelMajor(d.model, "iPhone");
                if (m > 0 && m < 10) l.Add("iPhone 8 Plus'tan eski model (" + d.model + ")");
            }
            return l;
        }

        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
    }
}
