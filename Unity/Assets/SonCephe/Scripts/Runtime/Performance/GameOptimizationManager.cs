using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Throwables;
using SonCephe.Vehicles;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Merkezi optimizasyon yöneticisi: etkin haritayı tanır, haritanın profilini yükler ve maç başındaki hazırlığı (gölgelendirici, havuzlar) karelere bölerek yürütür.
    /// Ayrı bir Update'i yoktur; MobilePerformanceManager çağırır. Alt sistemlerin yeri:
    ///   harita akışı MapStreamer · havuzlar ObjectPoolManager · çizim, uzaklık ve animasyon LODOptimizationManager · bellek MemoryOptimizationManager ·
    ///   ısı ThermalPerformanceManager · ölçüm PerformanceMonitor · eşya WorldItem ızgarası ve LootSpawner · araç Vehicle (uyku, uzak tekerlek, duyulmayan motor) · efekt CombatEffects ·
    ///   ses SoundBank ve ObjectPoolManager.PlaySound · gölgelendirici Web/Performans/GolgelendiriciIsitma.
    /// Su için yönetici yoktur: yansıma kamerası ya da dalga hesabı yapan su kodu bulunmaz (nehir tek malzemedir). Ağ yükünü Web/Ag istemcisi kendisi yönetir (ikili paketler, web ile aynı sıklık).
    /// Grafik kalitesini değiştiren hiçbir şey yapmaz.
    /// </summary>
    public sealed class GameOptimizationManager
    {
        public static GameOptimizationManager Instance { get; private set; }

        /// <summary>Etkin harita; lobide ve tanınmayan sahnede Bilinmiyor.</summary>
        public GameMap Map { get; private set; }
        /// <summary>Etkin haritanın profili; harita yoksa null.</summary>
        public MapOptimizationProfile Profile { get; private set; }
        /// <summary>Maç başı hazırlığı sürüyor mu.</summary>
        public bool Preparing => m_Step >= 0;

        int m_Step = -1, m_N;
        Task m_Variants;   // paketle gelen varyant listesi: bir kez hazırlanır

        public GameOptimizationManager() { Instance = this; }

        /// <summary>Etkin profil (harita yoksa null). Sahnedeki sistemler buradan okur.</summary>
        public static MapOptimizationProfile Active => Instance != null ? Instance.Profile : null;

        /// <summary>Tekil sahne açıldı.</summary>
        public void OnScene(string sceneName)
        {
            Map = MapCatalog.Detect(sceneName);
            Profile = Map == GameMap.Bilinmiyor ? null : MapOptimizationProfile.Load(Map);
            PerfState.VehicleVisualDistance = Profile != null ? Profile.vehicleVisualDistance : float.MaxValue;
            m_Step = Profile != null ? 0 : -1; m_N = 0;
            if (Debug.isDebugBuild) Debug.Log("[Performans] Harita: " + Map + (Profile != null ? " (profil yüklendi)" : " (profil yok)"));
        }

        /// <summary>Her kare: hazırlık bitene kadar kare başına bir küçük iş.</summary>
        public void Tick()
        {
            if (m_Step < 0) return;
            var p = Profile; m_N++;
            switch (m_Step)
            {
                case 0: if (VariantsReady()) Next(); break;
                case 1: if (m_N <= p.warmExplosions) ExplosionFx.Warm(m_N, p.warmExplosions); else Next(); break;
                case 2: if (m_N <= p.warmSmokes) SmokeVolume.Warm(m_N, p.warmSmokes); else Next(); break;
                case 3: if (m_N <= p.warmRockets) VehicleRocket.Warm(m_N, p.warmRockets); else Next(); break;
                case 4: if (m_N <= p.warmSounds) ObjectPoolManager.WarmSounds(m_N, p.warmSounds); else Next(); break;
                default: m_Step = -1; break;
            }
        }

        void Next() { m_Step++; m_N = 0; }

        /// <summary>Gölgelendirici listesini karelere bölerek hazırlatır (işi GolgelendiriciIsitma yapar). Hata oyunu durdurmaz, hazırlık listesiz sürer.</summary>
        bool VariantsReady()
        {
            if (m_Variants == null) m_Variants = GolgelendiriciIsitma.Varyantlar();
            if (!m_Variants.IsCompleted) return false;
            if (m_Variants.IsFaulted) { Debug.LogWarning("[Performans] Gölgelendirici listesi hazırlanamadı: " + m_Variants.Exception.GetBaseException().Message); m_Variants = Task.CompletedTask; }
            return true;
        }

        /// <summary>Harita akışı ayarına haritanın kendi değerlerini uygular (0 bırakılan değer değişmez).</summary>
        public static StreamingPlanner.Settings Streaming(StreamingPlanner.Settings s)
        {
            var p = Active;
            if (p == null) return s;
            if (p.preloadWholeMap) { s.loadRadius = 100000f; s.unloadRadius = 200000f; s.maxLoaded = 0; return s; }
            if (p.loadRadius > 0f) s.loadRadius = p.loadRadius;
            if (p.unloadRadius > 0f) s.unloadRadius = p.unloadRadius;
            s.unloadRadius = Mathf.Max(s.unloadRadius, s.loadRadius + 60f);   // sınırda aç-kapa olmasın
            if (p.lookAheadSeconds > 0f) s.lookAhead = p.lookAheadSeconds;
            if (p.maxLookAhead > 0f) s.maxLookAhead = p.maxLookAhead;
            if (p.minDwell > 0f) s.minDwell = p.minDwell;
            return s;
        }
    }
}
