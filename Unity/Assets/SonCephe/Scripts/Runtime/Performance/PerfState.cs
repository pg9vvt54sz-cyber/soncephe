using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Oyun sistemlerinin okuduğu etkin performans değerleri. Yazan tek yer AdaptiveQualityManager / LODOptimizationManager'dır.
    /// Masaüstünde (Mobile false) bütün çarpanlar 1'dir: bilgisayar sürümünün görüntüsü değişmez.
    /// </summary>
    public static class PerfState
    {
        const string SimKey = "perfMobilDene";
        static int s_Mobile = -1;

        /// <summary>Mobil ayarlar geçerli mi (telefon/tablet; Editor'de "Mobil ayarları dene" menüsü açıksa da).</summary>
        public static bool Mobile
        {
            get
            {
                if (s_Mobile < 0) s_Mobile = Application.isMobilePlatform || (Application.isEditor && PlayerPrefs.GetInt(SimKey, 0) == 1) ? 1 : 0;
                return s_Mobile == 1;
            }
        }
        public static bool SimulateInEditor { get => PlayerPrefs.GetInt(SimKey, 0) == 1; set { PlayerPrefs.SetInt(SimKey, value ? 1 : 0); s_Mobile = -1; } }

        /// <summary>Süs parçacıklarının oranı (0..1). Sis bombası gibi oyunu etkileyen duman bu orana bağlı değildir.</summary>
        public static float Particles = 1f;
        public static float MinimapHz = 0f;            // 0 = eski davranış (3 karede bir)
        public static bool MinimapTexture = false;
        /// <summary>Kameranın dürbün büyütmesi (1 = dürbünsüz).</summary>
        public static float Zoom = 1f;
        public static float CharNear = 28f, CharMid = 90f, CharFar = 200f;
        public static int SkinBones = 4;
        /// <summary>Çizen kameranın yeri (LODOptimizationManager her kare yazar; yalnız mobil).</summary>
        public static Vector3 Eye;
        /// <summary>Bu uzaklıktan sonra araç tekerlek görselleri iki karede bir işlenir (harita profilinden).</summary>
        public static float VehicleVisualDistance = float.MaxValue;

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_Mobile = -1; Particles = 1f; MinimapHz = 0f; MinimapTexture = false; Zoom = 1f;
            CharNear = 28f; CharMid = 90f; CharFar = 200f; SkinBones = 4; VehicleVisualDistance = float.MaxValue;
        }
#endif
    }
}
