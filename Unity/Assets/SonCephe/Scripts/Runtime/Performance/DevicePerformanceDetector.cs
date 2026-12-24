using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Performance
{
    /// <summary>
    /// Cihazı bir kez okur (model, işlemci, çekirdek, GPU, arabirim, bellek, ekran), sınıflandırır ve ilk açılışta yapılan
    /// kısa gerçek kare süresi ölçümünün düzeltmesini uygular. Sonuç cihaz imzasıyla saklanır; işletim sistemi/uygulama sürümü değişince yenilenir.
    /// </summary>
    public static class DevicePerformanceDetector
    {
        const string KeySig = "perfCihaz", KeyAdj = "perfDuzeltme", KeyDone = "perfOlculdu";
        static bool s_Read;
        static DeviceInfo s_Info;
        static DeviceClassifier.Result s_Result;
        static int s_Adjust;
        static bool s_Measured;

        public static DeviceInfo Info { get { Ensure(); return s_Info; } }
        public static DeviceClassifier.Result Result { get { Ensure(); return s_Result; } }
        /// <summary>Ölçüm düzeltmesi dahil cihaz sınıfı.</summary>
        public static DeviceTier Tier { get { Ensure(); return DeviceClassifier.Adjust(s_Result.tier, s_Adjust); } }
        /// <summary>Bu cihazda kısa ölçüm tamamlandı mı.</summary>
        public static bool Measured { get { Ensure(); return s_Measured; } }

        static void Ensure()
        {
            if (s_Read) return;
            s_Read = true;
            s_Info = ReadDevice();
            s_Result = DeviceClassifier.Classify(s_Info);
            string sig = SystemInfo.deviceModel + "|" + s_Info.osMajor + "|" + Application.version;
            if (PlayerPrefs.GetString(KeySig, "") != sig)
            {
                PlayerPrefs.SetString(KeySig, sig);
                PlayerPrefs.DeleteKey(KeyAdj); PlayerPrefs.DeleteKey(KeyDone);
            }
            s_Adjust = Mathf.Clamp(PlayerPrefs.GetInt(KeyAdj, 0), -1, 1);
            s_Measured = PlayerPrefs.GetInt(KeyDone, 0) == 1;
        }

        /// <summary>Kısa ölçümün sonucu: sınıfı en çok bir basamak düzeltir. Sınıf değiştiyse true.</summary>
        public static bool ApplyMeasurement(float workMs, float budgetMs, bool hasWork)
        {
            Ensure();
            var before = Tier;
            s_Adjust = DeviceClassifier.MeasuredAdjust(workMs, budgetMs, hasWork, s_Result.gpuKnown);
            s_Measured = true;
            PlayerPrefs.SetInt(KeyAdj, s_Adjust); PlayerPrefs.SetInt(KeyDone, 1);
            return Tier != before;
        }

        /// <summary>Ölçümü ve düzeltmeyi unut (Editor menüsü ve testler).</summary>
        public static void Forget() { PlayerPrefs.DeleteKey(KeySig); PlayerPrefs.DeleteKey(KeyAdj); PlayerPrefs.DeleteKey(KeyDone); s_Read = false; }

        static DeviceInfo ReadDevice()
        {
            var d = new DeviceInfo
            {
                os = Application.platform == RuntimePlatform.Android ? DeviceOs.Android : Application.platform == RuntimePlatform.IPhonePlayer ? DeviceOs.IOS : DeviceOs.Other,
                osMajor = PlatformBridge.OsMajor(),
                model = SystemInfo.deviceModel, cpu = SystemInfo.processorType, gpu = SystemInfo.graphicsDeviceName,
                cores = SystemInfo.processorCount, cpuMhz = SystemInfo.processorFrequency,
                ramMb = SystemInfo.systemMemorySize, vramMb = SystemInfo.graphicsMemorySize,
                computeShaders = SystemInfo.supportsComputeShaders,
                width = Screen.width, height = Screen.height,
                refreshHz = UnityApi.RefreshHz,
            };
            d.availableRamMb = PlatformBridge.AvailableMemoryMb(out _);
            var api = SystemInfo.graphicsDeviceType;
            d.api = api == GraphicsDeviceType.Vulkan ? DeviceGfxApi.Vulkan : api == GraphicsDeviceType.Metal ? DeviceGfxApi.Metal : api == GraphicsDeviceType.OpenGLES3 ? DeviceGfxApi.GLES3 : DeviceGfxApi.Other;
            return d;
        }

        public static string TierName(DeviceTier t)
        {
            switch (t) { case DeviceTier.CokDusuk: return "Çok düşük"; case DeviceTier.Dusuk: return "Düşük"; case DeviceTier.Orta: return "Orta"; case DeviceTier.Yuksek: return "Yüksek"; default: return "Çok yüksek"; }
        }

        /// <summary>Kayıt ve hata ayıklama için tek satırlık cihaz özeti (minimum gereksinim uyarılarıyla). Seri no gibi kimlik bilgisi içermez.</summary>
        public static string Summary()
        {
            Ensure();
            var sb = new StringBuilder(256);
            sb.Append(s_Info.model).Append("; ").Append(s_Info.os).Append(' ').Append(s_Info.osMajor).Append("; ").Append(s_Info.gpu).Append(" (").Append(s_Info.api).Append("); ")
              .Append(s_Info.cores).Append(" çekirdek ").Append(s_Info.cpuMhz).Append(" MHz; RAM ").Append(s_Info.ramMb).Append(" MB (boş ").Append(s_Info.availableRamMb).Append("); ")
              .Append(s_Info.width).Append('x').Append(s_Info.height).Append(" @").Append(Mathf.RoundToInt(s_Info.refreshHz)).Append(" Hz; puan ").Append(s_Result.score.ToString("0")).Append("; sınıf ").Append(TierName(Tier));
            if (s_Adjust != 0) sb.Append(" (ölçüm düzeltmesi ").Append(s_Adjust > 0 ? "+1" : "-1").Append(')');
            var p = DeviceClassifier.MinimumProblems(s_Info);
            if (p.Count > 0) sb.Append("; MİNİMUM GEREKSİNİM KARŞILANMIYOR: ").Append(string.Join(", ", p));
            return sb.ToString();
        }
    }
}
