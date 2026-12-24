using System;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Unity sürümüne göre değişen birkaç arayüz tek yerde toplanır (Unity 6000.0 ve eski sürüm yedekleri).
    /// Geri kalan performans kodu sürüm koşulu taşımaz.
    /// </summary>
    public static class UnityApi
    {
        static readonly FrameTiming[] s_Timing = new FrameTiming[1];

        /// <summary>Ekranın yenileme hızı (Hz); bilinmiyorsa 60.</summary>
        public static float RefreshHz
        {
            get
            {
#if UNITY_2022_2_OR_NEWER
                float hz = (float)Screen.currentResolution.refreshRateRatio.value;
#else
                float hz = Screen.currentResolution.refreshRate;
#endif
                return hz > 1f && !float.IsNaN(hz) && !float.IsInfinity(hz) ? hz : 60f;
            }
        }

        /// <summary>Doku mipmap sınırı (0 tam, 1 yarım, 2 çeyrek çözünürlük).</summary>
        public static int TextureMipLimit
        {
#if UNITY_2022_2_OR_NEWER
            get => QualitySettings.globalTextureMipmapLimit;
            set => QualitySettings.globalTextureMipmapLimit = value;
#else
            get => QualitySettings.masterTextureLimit;
            set => QualitySettings.masterTextureLimit = value;
#endif
        }

        /// <summary>
        /// Son karenin işlemci ve GPU süresi (ms). CPU: ana ve çizim iş parçacığının etkin süresinin büyüğü (beklemeler hariç).
        /// Yayın derlemesinde Player Settings → Frame Timing Stats açık olmalıdır (performans kurulumu açar). Bellek ayırmaz.
        /// </summary>
        public static bool ReadFrameTiming(out float cpuMs, out float gpuMs)
        {
            cpuMs = gpuMs = 0f;
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, s_Timing) == 0) return false;
#if UNITY_2022_2_OR_NEWER
            cpuMs = (float)Math.Max(s_Timing[0].cpuMainThreadFrameTime, s_Timing[0].cpuRenderThreadFrameTime);
#endif
            gpuMs = (float)s_Timing[0].gpuFrameTime;
            // sürücü desteklemiyorsa 0, bozuk sayaçta çok büyük değer döner
            if (!(cpuMs >= 0f) || cpuMs > 1000f) cpuMs = 0f;
            if (!(gpuMs >= 0f) || gpuMs > 1000f) gpuMs = 0f;
            return cpuMs > 0f || gpuMs > 0f;
        }
    }
}
