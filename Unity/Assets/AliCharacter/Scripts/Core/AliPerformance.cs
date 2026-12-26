using UnityEngine;

namespace AliCharacter
{
    /// <summary>30/60 FPS seçimi. Hareket kodu FPS'ten bağımsızdır; bu yalnız çizim sıklığını seçer.</summary>
    public class AliPerformance : MonoBehaviour
    {
        const string Key = "ali.fps";
        [Tooltip("Kayıtlı seçim yoksa kullanılacak değer")] public int defaultFps = 60;
        public static int Fps => Application.targetFrameRate;
        void Awake() => Apply(PlayerPrefs.GetInt(Key, defaultFps));
        public static void Apply(int fps) { fps = fps <= 30 ? 30 : 60; QualitySettings.vSyncCount = 0; Application.targetFrameRate = fps; PlayerPrefs.SetInt(Key, fps); }
        public void Toggle() => Apply(Fps <= 30 ? 60 : 30);
    }
}
