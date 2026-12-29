using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Profile
{
    /// <summary>
    /// Uygulama genelinde: ayarları uygular, arka planda/odak dışında FPS'i düşürür (pil ve ısınma).
    /// Kare başına işi yoktur; performans sisteminin tek Update'i aynı nesnedeki MobilePerformanceManager'dadır (bellek uyarısı da orada).
    /// </summary>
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
            go.AddComponent<MobilePerformanceManager>();
            Core.SCLayers.ApplyCollisionMatrix();
            GraphicsManager.Apply();
            // yayın derlemesinde yalnız hatalar kayda geçer: metin üretimi ve yığın izi her karede bellek harcamasın
            if (!Debug.isDebugBuild) Debug.unityLogger.filterLogType = LogType.Error;
        }

        void OnApplicationFocus(bool focus) => SetActiveState(focus);
        void OnApplicationPause(bool paused) => SetActiveState(!paused);

        /// <summary>Odak değişiminde yalnızca kare hızı değişir: bütün grafik ayarlarını yeniden kurmak dönüşte takılma yapıyordu.</summary>
        static void SetActiveState(bool active)
        {
            if (active) GraphicsManager.ApplyFps(); else Application.targetFrameRate = 15;
            var m = MobilePerformanceManager.Instance;
            if (m != null) m.SetFocus(active);
        }
    }
}
