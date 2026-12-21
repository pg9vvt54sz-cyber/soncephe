using System;
using UnityEngine;

namespace SonCephe.Core
{
    public enum GyroMode { Off = 0, AimOnly = 1, Always = 2 }

    /// <summary>
    /// Kalıcı oyuncu ayarları (PlayerPrefs). Oyun kapatılınca silinmez.
    /// Tam ayarlar ekranı HUD aşamasında bu sınıfın üzerine kurulur.
    /// </summary>
    public static class SCSettings
    {
        const string Prefix = "sc.";
        public static event Action Changed;

        static float F(string k, float d) => PlayerPrefs.GetFloat(Prefix + k, d);
        static int I(string k, int d) => PlayerPrefs.GetInt(Prefix + k, d);
        static void SetF(string k, float v) { PlayerPrefs.SetFloat(Prefix + k, v); Changed?.Invoke(); }
        static void SetI(string k, int v) { PlayerPrefs.SetInt(Prefix + k, v); Changed?.Invoke(); }

        // Kamera / nişan hassasiyetleri (1 = varsayılan)
        public static float CameraSensitivity { get => F("camSens", 1f); set => SetF("camSens", Mathf.Clamp(value, 0.05f, 5f)); }
        public static float AimSensitivity { get => F("aimSens", 0.7f); set => SetF("aimSens", Mathf.Clamp(value, 0.05f, 5f)); }
        public static float FireSensitivity { get => F("fireSens", 1f); set => SetF("fireSens", Mathf.Clamp(value, 0.05f, 5f)); }
        public static float VerticalMultiplier { get => F("vertMul", 1f); set => SetF("vertMul", Mathf.Clamp(value, 0.2f, 3f)); }
        public static float GyroSensitivity { get => F("gyroSens", 1f); set => SetF("gyroSens", Mathf.Clamp(value, 0.05f, 5f)); }
        public static GyroMode Gyro { get => (GyroMode)I("gyro", 0); set => SetI("gyro", (int)value); }
        public static bool InvertY { get => I("invY", 0) == 1; set => SetI("invY", value ? 1 : 0); }

        /// <summary>Dürbün başına hassasiyet (1x, 2x, 3x, 4x, 6x, 8x).</summary>
        public static float ScopeSensitivity(int zoom) => F("scope" + zoom, zoom <= 1 ? 0.6f : 0.5f / Mathf.Sqrt(zoom * 0.5f));
        public static void SetScopeSensitivity(int zoom, float v) => SetF("scope" + zoom, Mathf.Clamp(v, 0.05f, 5f));

        // Kamera
        /// <summary>Yatay görüş açısı (derece). Dikey FOV ekran oranına göre hesaplanır.</summary>
        public static float FieldOfView { get => F("fov", 90f); set => SetF("fov", Mathf.Clamp(value, 70f, 103f)); }
        public static float TppDistance { get => F("tppDist", 1f); set => SetF("tppDist", Mathf.Clamp(value, 0.7f, 1.6f)); }
        public static int CameraMode { get => I("camMode", 0); set => SetI("camMode", value); } // 0 TPP, 1 FPP
        public static bool AimHold { get => I("aimHold", 1) == 1; set => SetI("aimHold", value ? 1 : 0); }

        // Oynanış
        public static bool AutoPickup { get => I("autoPickup", 1) == 1; set => SetI("autoPickup", value ? 1 : 0); }
        public static bool AutoDoor { get => I("autoDoor", 0) == 1; set => SetI("autoDoor", value ? 1 : 0); }
        public static bool Vibration { get => I("vibration", 1) == 1; set => SetI("vibration", value ? 1 : 0); }
        public static bool HideHelmet { get => I("hideHelmet", 0) == 1; set => SetI("hideHelmet", value ? 1 : 0); }

        public static void Save() => PlayerPrefs.Save();
    }
}
