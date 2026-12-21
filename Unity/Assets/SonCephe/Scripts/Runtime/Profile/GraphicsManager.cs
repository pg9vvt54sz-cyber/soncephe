using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Profile
{
    public enum GraphicsLevel { Dusuk = 0, Orta = 1, Yuksek = 2, Ultra = 3 }

    /// <summary>
    /// Grafik ve FPS ayarları: düşük/orta/yüksek/ultra (gölge mesafesi ve çözünürlüğü, LOD, doku, çizim ölçeği, MSAA, yumuşak
    /// parçacık), yalnızca ekranın desteklediği FPS seçenekleri, cihaza göre otomatik ayar, pil/ısınma için arka planda düşük FPS.
    /// </summary>
    public static class GraphicsManager
    {
        const string KLevel = "gfxLevel", KFps = "gfxFps", KAuto = "gfxAuto";
        public static GraphicsLevel Level { get => (GraphicsLevel)PlayerPrefs.GetInt(KLevel, (int)Recommended()); set { PlayerPrefs.SetInt(KLevel, (int)value); Apply(); } }
        public static int Fps { get => PlayerPrefs.GetInt(KFps, 60); set { PlayerPrefs.SetInt(KFps, value); Apply(); } }
        public static bool Auto { get => PlayerPrefs.GetInt(KAuto, 1) == 1; set { PlayerPrefs.SetInt(KAuto, value ? 1 : 0); Apply(); } }

        public static string LevelName(GraphicsLevel l) => l switch { GraphicsLevel.Dusuk => "Düşük", GraphicsLevel.Orta => "Orta", GraphicsLevel.Yuksek => "Yüksek", _ => "Ultra" };

        /// <summary>Ekran yenileme hızına göre sunulabilecek FPS seçenekleri (saf).</summary>
        public static List<int> FpsOptionsFor(double refreshHz)
        {
            var l = new List<int>();
            foreach (int f in new[] { 30, 60, 90, 120 }) if (f <= refreshHz + 1.0) l.Add(f);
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
                // "iPhone12,1" = iPhone 11 → Orta; 14+ (iPhone 13 ve sonrası) → Yüksek; 16+ (15 Pro ve sonrası) → Ultra
                int major = 0;
                var digits = model.Substring(6).Split(',');
                if (digits.Length > 0) int.TryParse(digits[0], out major);
                if (major >= 16) return GraphicsLevel.Ultra;
                if (major >= 14) return GraphicsLevel.Yuksek;
                if (major >= 12) return GraphicsLevel.Orta;
                return GraphicsLevel.Dusuk;
            }
            if (ramMb >= 8000 && cores >= 8) return GraphicsLevel.Yuksek;
            if (ramMb >= 4500 && cores >= 6) return GraphicsLevel.Orta;
            return GraphicsLevel.Dusuk;
        }

        public static void Apply()
        {
            var lvl = Auto && !PlayerPrefs.HasKey(KLevel) ? Recommended() : Level;
            int q = (int)lvl;
            if (QualitySettings.names.Length > q) QualitySettings.SetQualityLevel(q, true);
            QualitySettings.shadowDistance = new[] { 35f, 60f, 90f, 130f }[q];
            QualitySettings.lodBias = new[] { 0.6f, 0.9f, 1.2f, 1.6f }[q];
#if UNITY_2022_2_OR_NEWER
            QualitySettings.globalTextureMipmapLimit = q == 0 ? 1 : 0;
#else
            QualitySettings.masterTextureLimit = q == 0 ? 1 : 0;
#endif
            QualitySettings.softParticles = q >= 2;
            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsMemoryBudget = new[] { 192f, 320f, 448f, 640f }[q];
            QualitySettings.vSyncCount = 0;
            SetRenderScale(new[] { 0.7f, 0.85f, 1f, 1f }[q]);
            SetUrp("msaaSampleCount", q >= 3 ? 4 : q >= 2 ? 2 : 1);
            SetUrp("shadowDistance", QualitySettings.shadowDistance);
            var opts = FpsOptions();
            int fps = Fps; if (!opts.Contains(fps)) fps = opts[opts.Count - 1] >= 60 ? 60 : opts[opts.Count - 1];
            Application.targetFrameRate = fps;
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
