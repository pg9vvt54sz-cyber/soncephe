using SonCephe.Map;
using SonCephe.Profile;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Performance
{
    /// <summary>
    /// Performans sisteminin tek sürücüsü. AppBootstrap'ın kalıcı "Uygulama" nesnesine eklenir ve yalnızca bu bileşenin Update'i vardır;
    /// kalite, çözünürlük, ısı, bellek, LOD, havuz ve izleme sınıfları MonoBehaviour değildir, sırayla buradan çağrılır.
    ///
    /// Karar sırası: yarım saniyelik ölçüm penceresi → darboğaz → geçici kalite basamağı → basamaklar tükendiyse ya da telefon ciddi ısındıysa
    /// sınırlı çözünürlük → yine yetmiyorsa eşit aralıklı yarı hız (Tempo). Görüntü bu yüzden normalde hep tam çözünürlüktedir.
    /// Masaüstünde yalnızca eski davranış (GraphicsManager.Measured) ve izleme çalışır; mobil ayarların hiçbiri uygulanmaz.
    /// </summary>
    [DefaultExecutionOrder(-900)]
    public class MobilePerformanceManager : MonoBehaviour
    {
        const float WindowSeconds = 0.5f, SettleSeconds = 4f, StallSeconds = 0.5f;

        public static MobilePerformanceManager Instance { get; private set; }

        public readonly PerformanceMonitor Monitor = new PerformanceMonitor();
        public readonly AdaptiveQualityManager Quality = new AdaptiveQualityManager();
        public readonly DynamicResolutionManager Resolution = new DynamicResolutionManager();
        public readonly ThermalPerformanceManager Thermal = new ThermalPerformanceManager();
        public readonly MemoryOptimizationManager Memory = new MemoryOptimizationManager();
        public readonly LODOptimizationManager Lod = new LODOptimizationManager();
        /// <summary>Harita tanıma, harita profili ve maç başı hazırlığı.</summary>
        public readonly GameOptimizationManager Game = new GameOptimizationManager();

        /// <summary>Uzun süreli dakika dakika ölçüm (paylaşılabilir metin).</summary>
        public readonly OlcumKaydi Olcum = new OlcumKaydi();
        readonly Tempo m_Tempo = new Tempo();
        static bool s_YariBitti;
        int m_LobiSinir; bool m_Mac;

        PerformanceProfile m_Profile;
        TimingWindow m_Window;
        ShortBenchmark m_Bench;
        float m_Slow, m_Settle = SettleSeconds, m_DeskT; int m_DeskN;
        bool m_Focused = true, m_LevelSet;
        string m_Scene = "";
        Bottleneck m_Last;

        /// <summary>Isı yüzünden geçici FPS sınırı (0 = yok).</summary>
        public int ThermalFpsCap { get; private set; }
        public Bottleneck LastBottleneck => m_Last;
        /// <summary>1 tam hız, 2 yarı hız ve keskin görüntü, 3 yarı hıza da yetişemiyor (kalite.js Tempo).</summary>
        public int TempoHali => m_Tempo.Hal;

        /// <summary>Oyuncunun seçtiği hıza geçici sınırlar: ısı, yarı hız, lobi.</summary>
        public int LimitFps(int fps)
        {
            if (ThermalFpsCap > 0) fps = Mathf.Min(fps, ThermalFpsCap);
            if (m_Tempo.Bolen == 2 && fps >= 55) fps /= 2;
            return m_LobiSinir > 0 ? Mathf.Min(fps, m_LobiSinir) : fps;
        }

        /// <summary>Lobide boşta kalma sınırı (KareYonetici hesaplar; 0: yok).</summary>
        public void LobiSiniri(int fps)
        {
            if (fps == m_LobiSinir) return;
            m_LobiSinir = fps; m_Window = default; m_Settle = Mathf.Max(m_Settle, 0.5f);
            if (m_Focused) GraphicsManager.ApplyFps();
        }

        /// <summary>Maç başladı/bitti: yarı hız kararı maça özeldir; son maç yarı hızda bittiyse yenisi öyle başlar.</summary>
        public void MacDurumu(bool mac)
        {
            if (mac == m_Mac) return;
            if (m_Mac) s_YariBitti = m_Tempo.Bolen == 2;
            m_Mac = mac;
            if (mac) m_Tempo.Hazirla(s_YariBitti); else m_Tempo.Sifirla();
            Olcum.MacDurumu(mac);
            if (!mac) GolgelendiriciIsitma.Kaydet();
            if (m_Focused) GraphicsManager.ApplyFps();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            m_Profile = PerformanceProfile.Current;
            Thermal.SetSettings(m_Profile.thermalSettings);
            Monitor.Start(m_Profile);
            m_Scene = SceneManager.GetActiveScene().name;
            Game.OnScene(m_Scene);
            SceneManager.sceneLoaded += OnSceneLoaded;
            Application.lowMemory += OnLowMemory;
            if (PerfState.Mobile)
            {
                // takılmadan sonra fizik "yetişmek" için art arda çok adım atmasın (takılmayı büyütür)
                Time.maximumDeltaTime = Mathf.Min(Time.maximumDeltaTime, 0.1f);
                if (!DevicePerformanceDetector.Measured) m_Bench = new ShortBenchmark(4f, 5f);
                if (Debug.isDebugBuild) Debug.Log("[Performans] " + DevicePerformanceDetector.Summary());
            }
        }

        void OnDestroy()
        {
            if (Instance != this) return;
            Monitor.Flush(); Olcum.Yaz();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Application.lowMemory -= OnLowMemory;
            Instance = null;
        }

        // ------------------------------------------------------------ dışarıdan
        /// <summary>GraphicsManager.Apply (mobil): seçili ya da önerilen seviye uygulanır. chosen: oyuncu menüden seçmiş.</summary>
        public void ApplyLevel(int level, bool chosen)
        {
            m_LevelSet = true;
            Quality.SetLevel(m_Profile, level, chosen);
            Resolution.SetLevel(m_Profile, Quality.Base);
            Memory.SetLevel(m_Profile, Quality.Base);
            if (Thermal.Level != ThermalLevel.Normal) ApplyThermal();
            Lod.Refresh();
            m_Window = default; m_Settle = Mathf.Max(m_Settle, 1.5f);
        }

        /// <summary>Yükleme ekranı başladı: oyuncu takılmayı görmezken bellek temizliği.</summary>
        public static void LoadingScreen() { if (Instance != null) Instance.Memory.OnLoadingScreen(); }

        /// <summary>Oyuncu odaktan çıktı/döndü (AppBootstrap).</summary>
        public void SetFocus(bool focused)
        {
            m_Focused = focused;
            m_Window = default; m_Settle = Mathf.Max(m_Settle, 2f);
            Olcum.Ara();
            if (!focused) { Monitor.Flush(); Olcum.Yaz(); }
        }

        void OnLowMemory() => Memory.OnLowMemory();

        void OnSceneLoaded(Scene s, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;   // harita hücreleri: tekil sahne değil
            m_Scene = s.name;
            ObjectPoolManager.ReleaseAll();
            Game.OnScene(s.name);
            Monitor.Stats.Clear();
            m_Window = default; m_Settle = SettleSeconds;
            Thermal.OnSceneChanged();
            Olcum.Ara();
            if (!PerfState.Mobile || !m_LevelSet) return;
            // önerilen seviye ilk ölçümden sonra değişmiş olabilir: maç ortasında değil, sahne geçişinde uygulanır
            GraphicsManager.Apply();
        }

        // ------------------------------------------------------------ tek Update
        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            Monitor.Frame(dt, m_Focused, out bool timing);
            Game.Tick();
            if (dt > StallSeconds) { m_Window = default; m_DeskT = 0f; m_DeskN = 0; return; }   // yükleme/arka plan dönüşü ölçüme katılmaz

            if (!PerfState.Mobile) DesktopScale(dt);
            else
            {
                Lod.Tick(Quality.Now);
                if (m_Focused)
                {
                    float ms = dt * 1000f;
                    if (m_Mac && m_Settle <= 0f) TempoKare(dt);
                    if (m_Bench != null) Benchmark(ms);
                    if (m_Settle > 0f) m_Settle -= dt;
                    else
                    {
                        m_Window.Add(ms, Monitor.CpuMs, Monitor.GpuMs, timing);
                        if (m_Window.Seconds >= WindowSeconds) Evaluate(m_Window.Take());
                    }
                }
            }

            if (m_Focused) Olcum.Kare(dt * 1000f, Mathf.Max(Monitor.CpuMs, Monitor.GpuMs), (int)Thermal.Level, Quality.Governor.Drop, UrpAccess.RenderScale);
            m_Slow += dt;
            if (m_Slow < 1f) return;
            float step = m_Slow; m_Slow = 0f;
            SlowTick(step);
        }

        void TempoKare(float dt)
        {
            int hedef = GraphicsManager.UserFps(); if (ThermalFpsCap > 0) hedef = Mathf.Min(hedef, ThermalFpsCap);
            int once = m_Tempo.Bolen;
            bool sonda = Quality.Governor.Drop >= Quality.Governor.settings.maxDrop || !m_Profile.adaptiveQuality;
            if (m_Tempo.Kare(dt, hedef, Mathf.Max(Monitor.CpuMs, Monitor.GpuMs), Thermal.Level >= ThermalLevel.Ciddi ? 1 : 0, sonda) == once) return;
            m_Window = default; m_Settle = Mathf.Max(m_Settle, 1f);
            GraphicsManager.ApplyFps();
        }

        void Evaluate(in FrameSample s)
        {
            Resolution.SetIzin(GraphicsManager.NetGoruntu, DynamicResolutionManager.Inebilir(GraphicsManager.NetGoruntu, Quality.Governor.Drop, Quality.Governor.settings.maxDrop, Thermal.Level));
            float budget = FramePacing.BudgetMs(Application.targetFrameRate);
            int drop = Quality.Governor.Drop;
            Thermal.AddWindow(s, drop * 10000 + Mathf.RoundToInt(Resolution.Scale * 100f) * 10 + Application.targetFrameRate * 100000);

            // hücre yüklenirken görülen kısa sıçrama kalite kararı doğurmasın; uzun sürerse yine değerlendirilir
            bool scaled = Resolution.Evaluate(s, budget);
            m_Last = Resolution.Controller.Last;
            if (Resolution.Exhausted) m_Last = FramePacing.Find(s, budget);
            var ms = MapStreamer.Instance;
            if (scaled || !m_Profile.adaptiveQuality || (ms != null && ms.Busy)) return;
            if (Quality.Governor.Evaluate(s, budget, m_Last, Resolution.Exhausted, Resolution.AtMax)) { Quality.ApplyDrop(); Lod.Refresh(); }
        }

        void SlowTick(float dt)
        {
            ObjectPoolManager.Tick(dt);
            Memory.Tick(dt);
            if (PerfState.Mobile && m_Profile.thermal && Thermal.Tick(dt)) ApplyThermal();
            var st = MapStreamer.Instance;
            var row = new PerfReport.Row
            {
                scene = m_Scene, level = PerfState.Mobile ? Quality.Level : (int)GraphicsManager.Level, drop = Quality.Governor.Drop, scale = UrpAccess.RenderScale,
                targetFps = Application.targetFrameRate, thermal = (int)Thermal.Level, thermalFromSystem = Thermal.FromSystem, availableMb = Memory.AvailableMb,
                poolActive = ObjectPoolManager.TotalActive, poolIdle = ObjectPoolManager.TotalIdle, characters = LODOptimizationManager.CharacterCount,
                cells = st != null ? st.LoadedCount : 0, bottleneck = m_Last,
            };
            Monitor.Tick(dt, ref row);
        }

        void ApplyThermal()
        {
            ThermalFpsCap = Thermal.Policy.FpsCap(GraphicsManager.UserFps(), UnityApi.RefreshHz);
            GraphicsManager.ApplyFps();
            Resolution.SetThermalCut(Thermal.Policy.ScaleCut);
            if (Quality.Governor.SetFloor(Thermal.Policy.MinDrop)) { Quality.ApplyDrop(); Lod.Refresh(); }
            if (Debug.isDebugBuild) Debug.Log("[Performans] Isı durumu: " + Thermal.Level + (Thermal.FromSystem ? " (sistem)" : " (tahmin)") + ", geçici FPS sınırı: " + (ThermalFpsCap == 0 ? "yok" : ThermalFpsCap.ToString()));
        }

        /// <summary>İlk açılışta birkaç saniyelik gerçek ölçüm: cihaz sınıfı en çok bir basamak düzeltilir (kayıtlı seçim varsa ona dokunulmaz).</summary>
        void Benchmark(float ms)
        {
            if (!m_Bench.Add(ms, Monitor.CpuMs, Monitor.GpuMs)) return;
            float budget = FramePacing.BudgetMs(Application.targetFrameRate);
            bool changed = DevicePerformanceDetector.ApplyMeasurement(m_Bench.MedianMs, budget, m_Bench.HasWork);
            m_Bench = null;
            if (Debug.isDebugBuild) Debug.Log("[Performans] İlk ölçüm bitti: " + DevicePerformanceDetector.Summary());
            // lobide hemen uygula; maç içindeyse sonraki sahne geçişi bekler
            if (changed && MapRuntime.Instance == null) GraphicsManager.Apply();
        }

        /// <summary>Masaüstü: önceki sürümün 2 saniyelik basit çizim ölçeği ayarı aynen korunur.</summary>
        void DesktopScale(float dt)
        {
            m_DeskT += dt; m_DeskN++;
            if (m_DeskT < 2f) return;
            GraphicsManager.Measured(m_DeskN / m_DeskT); m_DeskT = 0f; m_DeskN = 0;
        }
    }
}
