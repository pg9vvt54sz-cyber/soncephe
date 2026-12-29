using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Profile
{
    public enum GraphicsLevel { UltraAkici = 0, Akici = 1, Dengeli = 2, HD = 3, HDR = 4, UltraHD = 5 }

    /// <summary>
    /// Grafik ve FPS ayarları: Akıcı (zayıf telefonda daha hafif satır), Dengeli, HD, HDR, Ultra HD (gölge mesafesi ve çözünürlüğü, LOD, doku, çizim ölçeği, MSAA, yumuşak
    /// parçacık), yalnızca ekranın desteklediği FPS seçenekleri, cihaza göre otomatik ayar, pil/ısınma için arka planda düşük FPS.
    ///
    /// Bu sınıf oyuncunun KAYITLI tercihinin tek sahibidir. Mobilde seviyenin değerleri PerformanceProfile'dan gelir ve
    /// MobilePerformanceManager uygular (dinamik çözünürlük, geçici kalite basamağı, ısınma sınırı kayıtlı tercihi değiştirmez).
    /// Masaüstünde değerler aşağıdaki tablodan, önceki sürümdeki gibi uygulanır.
    /// </summary>
    public static class GraphicsManager
    {
        const string KOld = "gfxLevel", KLevel = "gfxLevel6", KFps = "gfxFps", KAuto = "gfxAuto", KNet = "gfxNet";
        public static GraphicsLevel Level { get => (GraphicsLevel)PlayerPrefs.GetInt(KLevel, (int)Recommended()); set { PlayerPrefs.SetInt(KLevel, (int)value); Apply(); } }
        public static int Fps { get => PlayerPrefs.GetInt(KFps, DefaultFps()); set { PlayerPrefs.SetInt(KFps, value); Apply(); } }
        public static bool Auto { get => PlayerPrefs.GetInt(KAuto, 1) == 1; set { PlayerPrefs.SetInt(KAuto, value ? 1 : 0); Apply(); } }

        /// <summary>Açık: çizim çözünürlüğü ısınmada ve kritik durumda bile düşmez (önce kare hızı ve süsler kısılır).</summary>
        public static bool NetGoruntu { get => PlayerPrefs.GetInt(KNet, 0) == 1; set => PlayerPrefs.SetInt(KNet, value ? 1 : 0); }

        /// <summary>Oyuncu FPS seçmemişse: telefonda cihaz sınıfına göre (düşük sınıfta kararlı 30), bilgisayarda 60.</summary>
        static int DefaultFps() => PerfState.Mobile ? PerformanceProfile.Current.defaultFps[(int)DevicePerformanceDetector.Tier] : 60;

        public static readonly string[] LevelNames = { "Akıcı", "Akıcı", "Dengeli", "HD", "HDR", "Ultra HD" };   // duzey.js DUZEY
        /// <summary>Menüdeki beş seçenek. "Akıcı" zayıf cihazda ilk (en hafif) satırdır.</summary>
        public static readonly string[] Secenekler = { "Akıcı", "Dengeli", "HD", "HDR", "Ultra HD" };
        public static int SecenekNo => Mathf.Max(0, (int)Level - 1);
        public static GraphicsLevel SecenekDuzeyi(int no, GraphicsLevel onerilen) => no > 0 ? (GraphicsLevel)Mathf.Min(no + 1, 5) : onerilen == GraphicsLevel.UltraAkici ? GraphicsLevel.UltraAkici : GraphicsLevel.Akici;
        public static void SecenekSec(int no) => Level = SecenekDuzeyi(no, Recommended());

        /// <summary>O kare hızında kullanılabilecek en yüksek düzey (duzey.js duzeySinir): 120 FPS → Dengeli, 90 FPS → HD. Kayıtlı seçim değişmez.</summary>
        public static int DuzeySinir(int fps) => fps >= 120 ? 2 : fps >= 90 ? 3 : 5;
        public static string LevelName(GraphicsLevel l) => LevelNames[Mathf.Clamp((int)l, 0, LevelNames.Length - 1)];

        /// <summary>Eski dört düzeyin (düşük, orta, yüksek, ultra) yeni karşılığı (saf).</summary>
        public static GraphicsLevel FromOld(int v) => v <= 0 ? GraphicsLevel.Akici : v == 1 ? GraphicsLevel.Dengeli : v == 2 ? GraphicsLevel.HD : GraphicsLevel.UltraHD;

        static void Migrate()
        {
            if (!PlayerPrefs.HasKey(KOld)) return;
            if (!PlayerPrefs.HasKey(KLevel)) PlayerPrefs.SetInt(KLevel, (int)FromOld(PlayerPrefs.GetInt(KOld)));
            PlayerPrefs.DeleteKey(KOld);
        }

        /// <summary>Ekran yenileme hızına göre sunulabilecek FPS seçenekleri (saf).</summary>
        public static List<int> FpsOptionsFor(double refreshHz)
        {
            var l = new List<int>();
            foreach (int f in new[] { 30, 45, 60, 90, 120 }) if (f <= refreshHz + 1.0) l.Add(f);
            if (l.Count == 0) l.Add(30);
            return l;
        }

        public static List<int> FpsOptions() => FpsOptionsFor(UnityApi.RefreshHz);

        /// <summary>
        /// Cihaz kapasitesine göre önerilen seviye. Telefonda beş sınıflı cihaz tespiti (GPU, işlemci, bellek, arabirim, ekran + kısa gerçek ölçüm),
        /// bilgisayarda önceki RAM/çekirdek kuralı.
        /// </summary>
        public static GraphicsLevel Recommended() => PerfState.Mobile
            ? (GraphicsLevel)Mathf.Clamp(PerformanceProfile.Current.recommendedLevel[(int)DevicePerformanceDetector.Tier], 0, LevelNames.Length - 1)
            : RecommendedFor(SystemInfo.systemMemorySize, SystemInfo.processorCount, SystemInfo.graphicsMemorySize, SystemInfo.deviceModel);

        public static GraphicsLevel RecommendedFor(int ramMb, int cores, int vramMb, string model)
        {
            if (!string.IsNullOrEmpty(model) && model.StartsWith("iPhone"))
            {
                // "iPhone12,1" = iPhone 11 → Dengeli; 14+ (iPhone 13 ve sonrası) → HD; 16+ (15 Pro ve sonrası) → HDR
                int major = 0;
                var digits = model.Substring(6).Split(',');
                if (digits.Length > 0) int.TryParse(digits[0], out major);
                if (major >= 16) return GraphicsLevel.HDR;
                if (major >= 14) return GraphicsLevel.HD;
                if (major >= 12) return GraphicsLevel.Dengeli;
                return GraphicsLevel.Akici;
            }
            if (ramMb >= 8000 && cores >= 8) return GraphicsLevel.HD;
            if (ramMb >= 4500 && cores >= 6) return GraphicsLevel.Dengeli;
            if (ramMb >= 2800) return GraphicsLevel.Akici;
            return GraphicsLevel.UltraAkici;
        }

        public static void Apply()
        {
            Migrate();
            var lvl = Auto && !PlayerPrefs.HasKey(KLevel) ? Recommended() : Level;
            int q = Mathf.Clamp((int)lvl, 0, LevelNames.Length - 1);
            if (PerfState.Mobile) q = Mathf.Min(q, DuzeySinir(UserFps()));
            // aynı düzeyi yeniden kurmak boşuna doku/gölge tamponu kurulumudur
            if (QualitySettings.names.Length > q && QualitySettings.GetQualityLevel() != q) QualitySettings.SetQualityLevel(q, true);
            if (PerfState.Mobile && MobilePerformanceManager.Instance != null)
            {
                MobilePerformanceManager.Instance.ApplyLevel(q, PlayerPrefs.HasKey(KLevel));
                ApplyFps();
                return;
            }
            QualitySettings.shadowDistance = new[] { 25f, 35f, 60f, 90f, 110f, 130f }[q];
            QualitySettings.lodBias = new[] { 0.5f, 0.7f, 0.9f, 1.2f, 1.4f, 1.6f }[q];
            UnityApi.TextureMipLimit = q <= 1 ? 1 : 0;
            QualitySettings.softParticles = q >= 3;
            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsMemoryBudget = new[] { 160f, 192f, 320f, 448f, 512f, 640f }[q];
            QualitySettings.vSyncCount = 0;
            s_Base = 1f; s_Adaptive = lvl != GraphicsLevel.UltraHD && !NetGoruntu; s_Scale = 1f;
            SetRenderScale(s_Base);
            UrpAccess.SetMsaa(q >= 5 ? 4 : q >= 3 ? 2 : 1);
            UrpAccess.SetHdr(true);
            Web.Performans.RenkYonetici.DuzeyDegisti(q, q >= 4);
            UrpAccess.SetShadowDistance(QualitySettings.shadowDistance);
            ApplyFps();
        }

        /// <summary>Oyuncunun seçtiği kare hızı; ekran desteklemiyorsa desteklenen en yakın alt seçenek (kayıt değişmez).</summary>
        public static int UserFps()
        {
            var opts = FpsOptions();
            int fps = Fps; if (!opts.Contains(fps)) fps = opts[opts.Count - 1] >= 60 ? 60 : opts[opts.Count - 1];
            return fps;
        }

        /// <summary>Yalnızca kare hızı sınırını yazar: tercih; varsa ısınma, yarı hız (Tempo) ve lobi sınırıyla kısılır.</summary>
        public static void ApplyFps()
        {
            int fps = UserFps();
            var m = MobilePerformanceManager.Instance;
            if (m != null) fps = m.LimitFps(fps);
            if (Application.targetFrameRate != fps) Application.targetFrameRate = fps;
        }

        // ---- dinamik çözünürlük: kare hızı hedefin altında kalırsa çizim ölçeği küçük adımlarla iner, rahatlayınca geri çıkar (Ultra HD'de kapalı)
        static float s_Base = 1f, s_Scale = 1f; static bool s_Adaptive = true;
        public const float MinScale = 0.75f;

        /// <summary>Bir ölçüm penceresinden sonra yeni ölçek (saf). oran: ölçülen FPS / hedef FPS.</summary>
        public static float NextScale(float scale, float oran) => oran < 0.88f ? Mathf.Max(MinScale, scale - 0.08f) : oran > 0.97f ? Mathf.Min(1f, scale + 0.03f) : scale;

        public static void Measured(float fps)
        {
            if (!s_Adaptive || Application.targetFrameRate <= 0) return;
            float n = NextScale(s_Scale, fps / Application.targetFrameRate);
            if (Mathf.Abs(n - s_Scale) < 0.001f) return;
            s_Scale = n; SetRenderScale(s_Base * s_Scale);
        }

        static void SetRenderScale(float s) => UrpAccess.RenderScale = s;
    }
}
