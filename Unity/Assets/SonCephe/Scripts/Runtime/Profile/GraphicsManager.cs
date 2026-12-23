using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Profile
{
    public enum GraphicsLevel { UltraAkici = 0, Akici = 1, Dengeli = 2, HD = 3, HDR = 4, UltraHD = 5 }

    /// <summary>
    /// Grafik ve FPS ayarları: Ultra Akıcı, Akıcı, Dengeli, HD, HDR, Ultra HD (gölge mesafesi ve çözünürlüğü, LOD, doku, çizim ölçeği, MSAA, yumuşak
    /// parçacık), yalnızca ekranın desteklediği FPS seçenekleri, cihaza göre otomatik ayar, pil/ısınma için arka planda düşük FPS.
    /// </summary>
    public static class GraphicsManager
    {
        const string KOld = "gfxLevel", KLevel = "gfxLevel6", KFps = "gfxFps", KAuto = "gfxAuto";
        public static GraphicsLevel Level { get => (GraphicsLevel)PlayerPrefs.GetInt(KLevel, (int)Recommended()); set { PlayerPrefs.SetInt(KLevel, (int)value); Apply(); } }
        public static int Fps { get => PlayerPrefs.GetInt(KFps, 60); set { PlayerPrefs.SetInt(KFps, value); Apply(); } }
        public static bool Auto { get => PlayerPrefs.GetInt(KAuto, 1) == 1; set { PlayerPrefs.SetInt(KAuto, value ? 1 : 0); Apply(); } }

        public static readonly string[] LevelNames = { "Ultra Akıcı", "Akıcı", "Dengeli", "HD", "HDR", "Ultra HD" };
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

        public static List<int> FpsOptions()
        {
#if UNITY_2022_2_OR_NEWER
            return FpsOptionsFor(Screen.currentResolution.refreshRateRatio.value);
#else
            return FpsOptionsFor(Screen.currentResolution.refreshRate);
#endif
        }

        /// <summary>Cihaz kapasitesine göre önerilen seviye (RAM, çekirdek, GPU belleği; iPhone modeli).</summary>
        public static GraphicsLevel Recommended() => RecommendedFor(SystemInfo.systemMemorySize, SystemInfo.processorCount, SystemInfo.graphicsMemorySize, SystemInfo.deviceModel);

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
            if (QualitySettings.names.Length > q) QualitySettings.SetQualityLevel(q, true);
            QualitySettings.shadowDistance = new[] { 25f, 35f, 60f, 90f, 110f, 130f }[q];
            QualitySettings.lodBias = new[] { 0.5f, 0.7f, 0.9f, 1.2f, 1.4f, 1.6f }[q];
#if UNITY_2022_2_OR_NEWER
            QualitySettings.globalTextureMipmapLimit = q <= 1 ? 1 : 0;
#else
            QualitySettings.masterTextureLimit = q <= 1 ? 1 : 0;
#endif
            QualitySettings.softParticles = q >= 3;
            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsMemoryBudget = new[] { 160f, 192f, 320f, 448f, 512f, 640f }[q];
            QualitySettings.vSyncCount = 0;
            s_Base = new[] { 0.6f, 0.7f, 0.85f, 1f, 1f, 1f }[q]; s_Adaptive = lvl != GraphicsLevel.UltraHD; s_Scale = 1f;
            SetRenderScale(s_Base);
            SetUrp("msaaSampleCount", q >= 5 ? 4 : q >= 3 ? 2 : 1);
            SetUrp("supportsHDR", q >= 4);
            SetUrp("shadowDistance", QualitySettings.shadowDistance);
            var opts = FpsOptions();
            int fps = Fps; if (!opts.Contains(fps)) fps = opts[opts.Count - 1] >= 60 ? 60 : opts[opts.Count - 1];
            Application.targetFrameRate = fps;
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

        /// <summary>İşletim sistemi bellek uyarısı: doku akış bütçesi yarıya iner, kullanılmayan varlıklar bırakılır.</summary>
        public static void LowMemory()
        {
            QualitySettings.streamingMipmapsMemoryBudget = Mathf.Max(96f, QualitySettings.streamingMipmapsMemoryBudget * 0.5f);
            Resources.UnloadUnusedAssets();
        }

        static void SetRenderScale(float s) => SetUrp("renderScale", s);

        // URP varlığının özellikleri yansıma ile (URP sürümünden bağımsız)
        static void SetUrp(string prop, object value)
        {
            var rp = GraphicsSettings.currentRenderPipeline;
            if (rp == null) return;
            var p = rp.GetType().GetProperty(prop);
            if (p != null && p.CanWrite)
                try { p.SetValue(rp, System.Convert.ChangeType(value, p.PropertyType)); } catch { }
        }
    }

    /// <summary>Uygulama genelinde: ayarları uygular, arka planda/odak dışında FPS'i düşürür (pil ve ısınma).</summary>
    public class AppBootstrap : MonoBehaviour
    {
        static bool s_Done;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (s_Done) return;
            s_Done = true;
            var go = new GameObject("Uygulama");
            DontDestroyOnLoad(go);
            go.AddComponent<AppBootstrap>();
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            GraphicsManager.Apply();
            Application.lowMemory += GraphicsManager.LowMemory;
            // yayın derlemesinde yalnız hatalar kayda geçer: metin üretimi ve yığın izi her karede bellek harcamasın
            if (!Debug.isDebugBuild) Debug.unityLogger.filterLogType = LogType.Error;
        }

        float m_T; int m_N;
        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0.5f) { m_T = 0f; m_N = 0; return; } // yükleme ya da arka plandan dönüş: ölçüme katılmaz
            m_T += dt; m_N++;
            if (m_T < 2f) return;
            GraphicsManager.Measured(m_N / m_T); m_T = 0f; m_N = 0;
        }

        void OnApplicationFocus(bool focus) { if (focus) GraphicsManager.Apply(); else Application.targetFrameRate = 15; }
        void OnApplicationPause(bool paused) { if (!paused) GraphicsManager.Apply(); }
    }

    /// <summary>Lobide seçilen karakteri (Erkek / Aşkım) sahnede etkinleştirir; kamera, köpek ve harita akışını ona bağlar.</summary>
    [DefaultExecutionOrder(-1000)]
    public class LocalPlayerSelector : MonoBehaviour
    {
        public GameObject erkek, askim;
        public SonCephe.Cameras.CameraRig rig;
        public Map.MapStreamer streamer;
        public Dog.DogCompanion dog;

        void Awake()
        {
            bool wantAskim = PlayerProfile.Current.character == "Askim" && askim != null;
            var chosen = wantAskim ? askim : erkek;
            var other = wantAskim ? erkek : askim;
            if (other != null) other.SetActive(false);
            if (chosen == null) return;
            if (other != null) chosen.transform.SetPositionAndRotation(other.transform.position, other.transform.rotation);
            chosen.SetActive(true);
            if (rig != null) rig.target = chosen.transform;
            if (streamer != null) streamer.target = chosen.transform;
            if (dog != null) dog.owner = chosen.transform;
            var di = chosen.GetComponent<Map.DoorInteractor>();
            if (di != null && rig != null && rig.cam != null) di.view = rig.cam.transform;
        }
    }
}
