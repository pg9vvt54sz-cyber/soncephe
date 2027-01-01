using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>Kısa dokunuş titreşimi (web: navigator.vibrate(12)). Android'de sistemin titreşim hizmeti; iPhone'da dokunuş motoru (Plugins/iOS/SCTitresim.mm): kısa süre hafif, uzun süre sert vuruş.</summary>
    public static class Titresim
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject s_V; static AndroidJavaClass s_E; static bool s_Yok;
#elif UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SCTitret(int guc);
        static float s_Son = -1; static int s_Guc;
#endif
        public static void Kisa(int ms = 12)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (s_Yok) return;
            try
            {
                if (s_V == null) using (var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var a = u.GetStatic<AndroidJavaObject>("currentActivity")) s_V = a.Call<AndroidJavaObject>("getSystemService", "vibrator");
                if (s_E == null) s_E = new AndroidJavaClass("android.os.VibrationEffect"); using (var b = s_E.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, 90)) s_V.Call("vibrate", b);
            }
            catch (System.Exception h) { s_Yok = true; Debug.LogWarning("[SonCephe] titreşim yok: " + h.Message); }
#elif UNITY_IOS && !UNITY_EDITOR
            int g = ms < 18 ? 0 : ms < 40 ? 1 : 2; float t = Time.unscaledTime; if (t >= s_Son && t - s_Son < .05f && g <= s_Guc) return; s_Son = t; s_Guc = g; SCTitret(g);   // üst üste binmesin; daha sert vuruş beklemez
#endif
        }
    }
}
