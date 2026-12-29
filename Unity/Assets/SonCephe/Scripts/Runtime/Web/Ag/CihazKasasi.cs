using System;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Oturum anahtarının güvenli deposu: iOS'ta Anahtar Zinciri (Keychain), Android'de Keystore'daki AES anahtarıyla şifrelenmiş kayıt. Şifre burada da saklanmaz.
    /// Editor'da ve masaüstünde yalnız geliştirme için PlayerPrefs kullanılır. Kasa çalışmazsa Yaz false döner: oturum yalnız uygulama açıkken sürer.
    /// </summary>
    public sealed class CihazKasasi : IDepo
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern int SCKasaYaz(string ad, string deger);
        [DllImport("__Internal")] static extern string SCKasaOku(string ad);
        [DllImport("__Internal")] static extern void SCKasaSil(string ad);

        public string Oku(string ad) => SCKasaOku(ad);
        public bool Yaz(string ad, string deger) => SCKasaYaz(ad, deger) != 0;
        public void Sil(string ad) => SCKasaSil(ad);
#elif UNITY_ANDROID && !UNITY_EDITOR
        const string Takma = "soncephe_oturum", Dosya = "soncephe_kasa", Donusum = "AES/GCM/NoPadding";
        const int Sifrele = 1, Coz = 2, Amac = 3; // Cipher.ENCRYPT_MODE, DECRYPT_MODE; KeyProperties.PURPOSE_ENCRYPT | PURPOSE_DECRYPT

        static AndroidJavaObject Anahtar()
        {
            using var depoSinifi = new AndroidJavaClass("java.security.KeyStore");
            using var depo = depoSinifi.CallStatic<AndroidJavaObject>("getInstance", "AndroidKeyStore");
            depo.Call("load", new object[] { null });
            if (depo.Call<bool>("containsAlias", Takma)) return depo.Call<AndroidJavaObject>("getKey", Takma, null);
            using var kurucu = new AndroidJavaObject("android.security.keystore.KeyGenParameterSpec$Builder", Takma, Amac);
            kurucu.Call<AndroidJavaObject>("setBlockModes", new object[] { new[] { "GCM" } }).Dispose();
            kurucu.Call<AndroidJavaObject>("setEncryptionPaddings", new object[] { new[] { "NoPadding" } }).Dispose();
            using var tarif = kurucu.Call<AndroidJavaObject>("build");
            using var ureticiSinifi = new AndroidJavaClass("javax.crypto.KeyGenerator");
            using var uretici = ureticiSinifi.CallStatic<AndroidJavaObject>("getInstance", "AES", "AndroidKeyStore");
            uretici.Call("init", tarif);
            return uretici.Call<AndroidJavaObject>("generateKey");
        }

        static AndroidJavaObject Kayit()
        {
            using var oynatici = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var etkinlik = oynatici.GetStatic<AndroidJavaObject>("currentActivity");
            return etkinlik.Call<AndroidJavaObject>("getSharedPreferences", Dosya, 0);
        }

        static sbyte[] Isaretli(byte[] b) { var s = new sbyte[b.Length]; Buffer.BlockCopy(b, 0, s, 0, b.Length); return s; }
        static byte[] Isaretsiz(sbyte[] s) { var b = new byte[s.Length]; Buffer.BlockCopy(s, 0, b, 0, s.Length); return b; }

        public string Oku(string ad)
        {
            try
            {
                using var kayit = Kayit();
                string v = kayit.Call<string>("getString", ad, "");
                if (string.IsNullOrEmpty(v)) return null;
                var p = v.Split('.');
                if (p.Length != 2) return null;
                using var anahtar = Anahtar();
                using var sinif = new AndroidJavaClass("javax.crypto.Cipher");
                using var cipher = sinif.CallStatic<AndroidJavaObject>("getInstance", Donusum);
                using var iv = new AndroidJavaObject("javax.crypto.spec.GCMParameterSpec", 128, Isaretli(Convert.FromBase64String(p[0])));
                cipher.Call("init", Coz, anahtar, iv);
                return System.Text.Encoding.UTF8.GetString(Isaretsiz(cipher.Call<sbyte[]>("doFinal", Isaretli(Convert.FromBase64String(p[1])))));
            }
            catch (Exception e) { Debug.LogWarning("Kasa okunamadı: " + e.Message); return null; }
        }

        public bool Yaz(string ad, string deger)
        {
            try
            {
                using var anahtar = Anahtar();
                using var sinif = new AndroidJavaClass("javax.crypto.Cipher");
                using var cipher = sinif.CallStatic<AndroidJavaObject>("getInstance", Donusum);
                cipher.Call("init", Sifrele, anahtar);
                var veri = cipher.Call<sbyte[]>("doFinal", Isaretli(System.Text.Encoding.UTF8.GetBytes(deger)));
                var iv = cipher.Call<sbyte[]>("getIV");
                using var kayit = Kayit();
                using var yazar = kayit.Call<AndroidJavaObject>("edit");
                yazar.Call<AndroidJavaObject>("putString", ad, Convert.ToBase64String(Isaretsiz(iv)) + "." + Convert.ToBase64String(Isaretsiz(veri))).Dispose();
                return yazar.Call<bool>("commit");
            }
            catch (Exception e) { Debug.LogWarning("Kasa yazılamadı: " + e.Message); return false; }
        }

        public void Sil(string ad)
        {
            try
            {
                using var kayit = Kayit();
                using var yazar = kayit.Call<AndroidJavaObject>("edit");
                yazar.Call<AndroidJavaObject>("remove", ad).Dispose();
                yazar.Call<bool>("commit");
            }
            catch (Exception e) { Debug.LogWarning("Kasa silinemedi: " + e.Message); }
        }
#else
        public string Oku(string ad) => PlayerPrefs.HasKey(ad) ? PlayerPrefs.GetString(ad) : null;
        public bool Yaz(string ad, string deger) { PlayerPrefs.SetString(ad, deger); PlayerPrefs.Save(); return true; }
        public void Sil(string ad) { PlayerPrefs.DeleteKey(ad); PlayerPrefs.Save(); }
#endif
    }

    /// <summary>Gizli olmayan küçük kayıtlar (son hesap adı, son takım): PlayerPrefs.</summary>
    public sealed class YerelDepo : IDepo
    {
        public string Oku(string ad) => PlayerPrefs.HasKey(ad) ? PlayerPrefs.GetString(ad) : null;
        public bool Yaz(string ad, string deger) { PlayerPrefs.SetString(ad, deger); return true; }
        public void Sil(string ad) => PlayerPrefs.DeleteKey(ad);
    }
}
