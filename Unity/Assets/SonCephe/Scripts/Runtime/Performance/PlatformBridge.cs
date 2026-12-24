using System;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace SonCephe.Performance
{
    /// <summary>
    /// İşletim sisteminden okunan bilgiler: ısı durumu, kullanılabilir bellek, sürüm.
    /// Android: PowerManager (durum API 29+, tahmini pay API 30+) ve ActivityManager; iOS: Plugins/iOS/SCPerformans.mm.
    /// Desteklenmeyen yerde "bilinmiyor" döner; çağıran taraf kare süresinden tahmine geçer. Çağrılar saniyede birden sık yapılmaz.
    /// </summary>
    public static class PlatformBridge
    {
        /// <summary>Isı durumu okunabiliyorsa true (durum verisi level'da).</summary>
        public static bool TryThermal(out ThermalLevel level)
        {
            level = ThermalLevel.Normal;
#if UNITY_ANDROID && !UNITY_EDITOR
            return AndroidThermal(out level);
#elif UNITY_IOS && !UNITY_EDITOR
            try
            {
                level = ThermalPolicy.FromIos(SC_ThermalState());
                // düşük güç modunda sistem zaten saat hızını düşürür: en az "ısınıyor" say
                if (level == ThermalLevel.Normal && SC_LowPowerMode() != 0) level = ThermalLevel.Isiniyor;
                return true;
            }
            catch (Exception) { return false; }   // köprü pakete girmemişse
#else
            return false;
#endif
        }

        /// <summary>Kullanılabilir bellek (MB); bilinmiyorsa 0.</summary>
        public static int AvailableMemoryMb(out bool systemLow)
        {
            systemLow = false;
#if UNITY_ANDROID && !UNITY_EDITOR
            return AndroidMemory(out systemLow);
#elif UNITY_IOS && !UNITY_EDITOR
            try { return (int)(SC_AvailableMemory() / (1024 * 1024)); }
            catch (Exception) { return 0; }
#else
            return 0;
#endif
        }

        /// <summary>Android API düzeyi ya da iOS ana sürümü; bilinmiyorsa 0.</summary>
        public static int OsMajor()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return AndroidApi;
#elif UNITY_IOS && !UNITY_EDITOR
            string v = UnityEngine.iOS.Device.systemVersion;
            int dot = v != null ? v.IndexOf('.') : -1;
            return int.TryParse(dot > 0 ? v.Substring(0, dot) : v, out int n) ? n : 0;
#else
            return 0;
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int SC_ThermalState();
        [DllImport("__Internal")] static extern int SC_LowPowerMode();
        [DllImport("__Internal")] static extern long SC_AvailableMemory();
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        static int s_Api = -1;
        static AndroidJavaObject s_Power, s_Activity, s_MemInfo;
        static bool s_PowerFailed, s_MemFailed;
        static float s_NextHeadroom; static ThermalLevel s_Headroom;

        static int AndroidApi
        {
            get
            {
                if (s_Api >= 0) return s_Api;
                try { using (var v = new AndroidJavaClass("android.os.Build$VERSION")) s_Api = v.GetStatic<int>("SDK_INT"); }
                catch (Exception) { s_Api = 0; }
                return s_Api;
            }
        }

        static AndroidJavaObject Service(string name)
        {
            using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                return act != null ? act.Call<AndroidJavaObject>("getSystemService", name) : null;
        }

        static bool AndroidThermal(out ThermalLevel level)
        {
            level = ThermalLevel.Normal;
            if (s_PowerFailed || AndroidApi < 29) return false;
            try
            {
                if (s_Power == null) s_Power = Service("power");
                if (s_Power == null) { s_PowerFailed = true; return false; }
                level = ThermalPolicy.FromAndroidStatus(s_Power.Call<int>("getCurrentThermalStatus"));
                // tahmini pay: kısılma başlamadan önce uyarır. Sık çağrılırsa NaN döner; 10 saniyede bir okunur
                if (AndroidApi >= 30 && Time.realtimeSinceStartup >= s_NextHeadroom)
                {
                    s_NextHeadroom = Time.realtimeSinceStartup + 10f;
                    s_Headroom = ThermalPolicy.FromHeadroom(s_Power.Call<float>("getThermalHeadroom", 10));
                }
                // tahmin tek başına en çok "ciddi" sayılır; "kritik" kararını sistemin gerçek durumu verir
                var h = s_Headroom > ThermalLevel.Ciddi ? ThermalLevel.Ciddi : s_Headroom;
                if (h > level) level = h;
                return true;
            }
            catch (Exception) { s_PowerFailed = true; return false; }
        }

        static int AndroidMemory(out bool low)
        {
            low = false;
            if (s_MemFailed) return 0;
            try
            {
                if (s_Activity == null) s_Activity = Service("activity");
                if (s_MemInfo == null) s_MemInfo = new AndroidJavaObject("android.app.ActivityManager$MemoryInfo");
                s_Activity.Call("getMemoryInfo", s_MemInfo);
                low = s_MemInfo.Get<bool>("lowMemory");
                return (int)(s_MemInfo.Get<long>("availMem") / (1024 * 1024));
            }
            catch (Exception) { s_MemFailed = true; return 0; }
        }
#endif
    }
}
