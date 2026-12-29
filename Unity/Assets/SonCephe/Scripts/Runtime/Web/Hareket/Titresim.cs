using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>Kısa dokunuş titreşimi (web: navigator.vibrate(12)). Android'de sistemin titreşim hizmeti; iPhone'da web'de de yoktur.</summary>
    public static class Titresim
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject s_V; static bool s_Yok;
#endif
        public static void Kisa(int ms = 12)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (s_Yok) return;
            try
            {
                if (s_V == null) using (var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var a = u.GetStatic<AndroidJavaObject>("currentActivity")) s_V = a.Call<AndroidJavaObject>("getSystemService", "vibrator");
                using (var e = new AndroidJavaClass("android.os.VibrationEffect")) using (var b = e.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, 90)) s_V.Call("vibrate", b);
            }
            catch (System.Exception h) { s_Yok = true; Debug.LogWarning("[SonCephe] titreşim yok: " + h.Message); }
#endif
        }
    }
}
