using System;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>Kontrol ayarlarının cihazdaki kaydı ve hesapla eşlemesi. Kayıt web'in ayar nesnesiyle aynı biçimdedir; hesaptan gelen "ay.s" doğrudan verilebilir.</summary>
    public static class KontrolAyarlari
    {
        const string Anahtar = "sc.web.kontrol"; static KontrolAyari s_A;
        public static event Action Degisti;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_A = null; Degisti = null; }

        public static KontrolAyari Ayar
        {
            get
            {
                if (s_A != null) return s_A; s_A = new KontrolAyari(); string s = PlayerPrefs.GetString(Anahtar, "");
                if (s.Length > 0) { try { s_A.Oku(s); } catch (Exception e) { Debug.LogWarning("[SonCephe] kontrol ayarları okunamadı, varsayılanlar kullanılıyor: " + e.Message); s_A = new KontrolAyari(); } }
                else EskiAl(s_A); return s_A;
            }
        }

        // Unity sürümünün eski ayar ekranındaki seçimler (SCSettings) bir kez taşınır; oyuncunun ayarı kaybolmaz
        static void EskiAl(KontrolAyari a)
        {
            if (PlayerPrefs.HasKey("sc.gyro")) a.gyroMode = SCSettings.Gyro == GyroMode.Always ? "her" : SCSettings.Gyro == GyroMode.AimOnly ? "nisan" : "kapali";
            if (PlayerPrefs.HasKey("sc.vertMul")) a.hassas.dikey = SCSettings.VerticalMultiplier; if (PlayerPrefs.HasKey("sc.tppDist")) a.tppUz = SCSettings.TppDistance;
            if (PlayerPrefs.HasKey("sc.vibration")) a.vibrate = SCSettings.Vibration; if (PlayerPrefs.HasKey("sc.camMode")) a.startCam = SCSettings.CameraMode == 1 ? "fpp" : "tpp";
        }

        /// <summary>Değişiklik bitince: kaydeder ve dinleyenlere bildirir.</summary>
        public static void Kaydet()
        {
            Ayar.ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); Yaz();
        }
        static void Yaz() { PlayerPrefs.SetString(Anahtar, s_A.Yaz()); PlayerPrefs.Save(); var d = Degisti; if (d != null) d(); }

        /// <summary>Hesaptaki ayar kaydı (ay.t, ay.s JSON'u). Cihazdaki daha yeniyse dokunulmaz (game.js ayarAl).</summary>
        public static bool HesaptanAl(double t, string json)
        {
            if (!(t > Ayar.ts)) return false; try { Ayar.Oku(json); } catch (Exception e) { Debug.LogWarning("[SonCephe] hesaptaki ayar okunamadı: " + e.Message); return false; } Ayar.ts = t; Yaz(); return true;
        }

        /// <summary>SCH1 ya da SCB1 paylaşım kodu; hangisi olduğunu kendisi anlar.</summary>
        public static bool KodYukle(string kod) { if (string.IsNullOrWhiteSpace(kod) || !Ayar.HassasKoduYukle(kod) && !Ayar.duzen.KodYukle(kod)) return false; Kaydet(); return true; }
    }
}
