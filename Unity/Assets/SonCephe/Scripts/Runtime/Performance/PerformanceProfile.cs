using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Mobil performans ayarlarının tamamı tek varlıkta: altı grafik seviyesinin değerleri, dinamik çözünürlük, uyarlamalı kalite,
    /// ısınma, harita akışı, bellek ve ölçüm ayarları. Dosya: Resources/Performans/PerformansProfili (performans kurulumu oluşturur).
    /// Dosya yoksa aynı başlangıç değerleri koddan gelir; oyun yine çalışır.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Performans Profili", fileName = "PerformansProfili")]
    public class PerformanceProfile : ScriptableObject
    {
        public const string ResourcePath = "Performans/PerformansProfili";

        /// <summary>Koddaki başlangıç değerleri değişince artar; eski sürümle üretilmiş varlık yok sayılır, kurulum onu yeniler.</summary>
        public const int Surum = 2;
        [HideInInspector] public int surum;

        [Header("Grafik seviyeleri (menüdeki sırayla altı satır)")]
        public QualityRow[] levels = QualityRow.Defaults();
        [Tooltip("Cihaz sınıfı → önerilen grafik seviyesi (Çok düşük, Düşük, Orta, Yüksek, Çok yüksek)")]
        public int[] recommendedLevel = { 0, 1, 2, 3, 4 };
        [Tooltip("Oyuncu FPS seçmediyse cihaz sınıfının başlangıç FPS'i")]
        public int[] defaultFps = { 30, 30, 60, 60, 60 };
        [Tooltip("Bu seviyeye kadar küçük harita ikinci kamera yerine hazır harita görselini kullanır. -1: her zaman kamera (küçük haritanın görünümü değişmez)")]
        public int minimapTextureUpToLevel = -1;

        [Header("Dinamik çözünürlük")]
        public bool dynamicResolution = true;
        public ResolutionController.Settings resolution = ResolutionController.Settings.Default;

        [Header("Uyarlamalı kalite")]
        public bool adaptiveQuality = true;
        public QualityGovernor.Settings quality = QualityGovernor.Settings.Default;
        [Tooltip("Oyuncu seviyeyi elle seçtiyse izin verilen en çok geçici basamak")] public int maxDropWhenChosen = 2;

        [Header("Isınma")]
        public bool thermal = true;
        public ThermalPolicy.Settings thermalSettings = ThermalPolicy.Settings.Default;

        [Header("Harita akışı")]
        public float streamLookAheadSeconds = 3f;
        public float streamMaxLookAhead = 220f;
        public float streamMinDwell = 12f;
        [Tooltip("Aynı anda yüklü en çok hücre (Çok düşük … Çok yüksek; 0 = sınırsız)")] public int[] maxLoadedCells = { 12, 16, 0, 0, 0 };
        [Tooltip("Yağma eşyası üretimi: bir karede en çok kaç nokta")] public int lootPointsPerFrame = 4;

        [Header("Bellek")]
        [Tooltip("Doku akış bütçesi cihaz RAM'inin bu payını aşmaz")] public float textureBudgetRamShare = 0.12f;
        [Tooltip("Bu kadar MB'tan az kullanılabilir bellek kalınca önlem alınır")] public int lowAvailableMb = 350;

        [Header("Ölçüm")]
        [Tooltip("Geliştirme derlemesinde performans kaydı (CSV) tut")] public bool csvInDevelopment = true;
        public float csvInterval = 1f;

        static PerformanceProfile s_Current;
        public static PerformanceProfile Current
        {
            get
            {
                if (s_Current != null) return s_Current;
                s_Current = Resources.Load<PerformanceProfile>(ResourcePath);
                if (s_Current == null || s_Current.surum != Surum) { s_Current = CreateInstance<PerformanceProfile>(); s_Current.name = "PerformansProfili (kod)"; s_Current.surum = Surum; }
                s_Current.Validate();
                return s_Current;
            }
        }

        /// <summary>Eksik/yanlış uzunluktaki dizileri başlangıç değerleriyle tamamlar.</summary>
        public void Validate()
        {
            var def = QualityRow.Defaults();
            if (levels == null || levels.Length != def.Length)
            {
                var l = new QualityRow[def.Length];
                for (int i = 0; i < l.Length; i++) l[i] = levels != null && i < levels.Length && levels[i] != null ? levels[i] : def[i];
                levels = l;
            }
            for (int i = 0; i < levels.Length; i++)
            {
                var r = levels[i];
                r.scaleMin = Mathf.Clamp(r.scaleMin, 0.4f, 1f); r.scaleMax = Mathf.Clamp(r.scaleMax, r.scaleMin, 1f); r.scaleStart = Mathf.Clamp(r.scaleStart, r.scaleMin, r.scaleMax);
            }
            recommendedLevel = Fix(recommendedLevel, new[] { 0, 1, 2, 3, 4 });
            defaultFps = Fix(defaultFps, new[] { 30, 30, 60, 60, 60 });
            maxLoadedCells = Fix(maxLoadedCells, new[] { 12, 16, 0, 0, 0 });
        }

        static int[] Fix(int[] a, int[] def) => a != null && a.Length == def.Length ? a : def;
        void OnValidate() => Validate();

        public QualityRow Row(int level) => levels[Mathf.Clamp(level, 0, levels.Length - 1)];
    }
}
