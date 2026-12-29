using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Telefonun kendi paylaşma penceresi. iOS: Plugins/iOS/SCPaylas.mm. Android 10 ve üstü: resim galeriye (Pictures/Son Cephe) izin istemeden yazılır ve paylaşılır; daha eskisinde ve bilgisayarda yoktur (false).</summary>
    public static class Paylasim
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int SCPaylasResim(string yol);
#endif
        public static bool Resim(byte[] jpg, string dosyaAdi)
        {
            if (jpg == null || jpg.Length == 0) return false;
            try
            {
#if UNITY_IOS && !UNITY_EDITOR
                string y = Path.Combine(Application.temporaryCachePath, dosyaAdi); File.WriteAllBytes(y, jpg); return SCPaylasResim(y) != 0;
#elif UNITY_ANDROID && !UNITY_EDITOR
                return Android(jpg, dosyaAdi);
#else
                return false;
#endif
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] paylaşılamadı: " + e.Message); return false; }
        }
        /// <summary>Düz yazı (hata kaydı). iOS'ta .txt dosyası olarak, Android'de ileti metni olarak verilir.</summary>
        public static bool Metin(string metin, string dosyaAdi)
        {
            if (string.IsNullOrEmpty(metin)) return false;
            try
            {
#if UNITY_IOS && !UNITY_EDITOR
                string y = Path.Combine(Application.temporaryCachePath, dosyaAdi); File.WriteAllText(y, metin); return SCPaylasResim(y) != 0;
#elif UNITY_ANDROID && !UNITY_EDITOR
                using (var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var act = u.GetStatic<AndroidJavaObject>("currentActivity")) using (var IC = new AndroidJavaClass("android.content.Intent")) using (var i = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND"))
                {
                    i.Call<AndroidJavaObject>("setType", "text/plain")?.Dispose(); i.Call<AndroidJavaObject>("putExtra", "android.intent.extra.SUBJECT", dosyaAdi)?.Dispose(); i.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", metin)?.Dispose(); using (var sec = IC.CallStatic<AndroidJavaObject>("createChooser", i, "Paylaş")) act.Call("startActivity", sec);
                }
                return true;
#else
                return false;
#endif
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] paylaşılamadı: " + e.Message); return false; }
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        static bool Android(byte[] jpg, string ad)
        {
            using (var v = new AndroidJavaClass("android.os.Build$VERSION")) if (v.GetStatic<int>("SDK_INT") < 29) return false;
            using (var u = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var act = u.GetStatic<AndroidJavaObject>("currentActivity")) using (var c = act.Call<AndroidJavaObject>("getContentResolver")) using (var d = new AndroidJavaObject("android.content.ContentValues"))
            using (var m = new AndroidJavaClass("android.provider.MediaStore$Images$Media")) using (var kok = m.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"))
            {
                d.Call("put", "_display_name", ad); d.Call("put", "mime_type", "image/jpeg"); d.Call("put", "relative_path", "Pictures/Son Cephe"); using (var uri = c.Call<AndroidJavaObject>("insert", kok, d))
                {
                    if (uri == null) return false; using (var o = c.Call<AndroidJavaObject>("openOutputStream", uri)) { if (o == null) return false; var s = new sbyte[jpg.Length]; Buffer.BlockCopy(jpg, 0, s, 0, jpg.Length); o.Call("write", s); o.Call("flush"); o.Call("close"); }
                    using (var IC = new AndroidJavaClass("android.content.Intent")) using (var i = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND"))
                    {
                        i.Call<AndroidJavaObject>("setType", "image/jpeg")?.Dispose(); i.Call<AndroidJavaObject>("putExtra", "android.intent.extra.STREAM", uri)?.Dispose(); i.Call<AndroidJavaObject>("addFlags", 1)?.Dispose(); using (var sec = IC.CallStatic<AndroidJavaObject>("createChooser", i, "Paylaş")) act.Call("startActivity", sec);
                    }
                }
            }
            return true;
        }
#endif
    }
}
