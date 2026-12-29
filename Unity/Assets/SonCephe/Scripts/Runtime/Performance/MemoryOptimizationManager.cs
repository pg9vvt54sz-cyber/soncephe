using System;
using UnityEngine;
using UnityEngine.Profiling;

namespace SonCephe.Performance
{
    /// <summary>
    /// Bellek yönetimi: doku akış bütçesini cihaz RAM'ine göre sınırlar, işletim sistemi uyarısında (Application.lowMemory) ya da
    /// kullanılabilir bellek azalınca bütçeyi kısar ve havuzları küçültür. Ağır temizlik (UnloadUnusedAssets + GC) oyun sırasında değil
    /// yükleme ekranında yapılır; yalnızca kısa sürede ikinci uyarı gelirse (uygulamanın kapatılma tehlikesi) hemen çalışır.
    /// </summary>
    public sealed class MemoryOptimizationManager
    {
        public static MemoryOptimizationManager Instance { get; private set; }
        /// <summary>Bellek azaldı: yeniden yüklenebilecek önbellekler bırakılsın. true: işletim sistemi uyardı (uygulama kapatılabilir).</summary>
        public static event Action<bool> Azalt;
        const float MinBudget = 96f;

        float m_Budget = 320f, m_Timer, m_LastWarning = -999f, m_RestoreAt;
        int m_LowMb = 350;
        bool m_CleanPending, m_CleanRunning;
        int m_CellsUnloaded; float m_LastClean;

        public int Warnings { get; private set; }
        public int AvailableMb { get; private set; }
        public float Budget => m_Budget;
        /// <summary>Uygulamanın Unity tarafında ayrılmış belleği (MB).</summary>
        public static float AllocatedMb => Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
        public static float ManagedMb => GC.GetTotalMemory(false) / (1024f * 1024f);

        public MemoryOptimizationManager() { Instance = this; }

        public void SetLevel(PerformanceProfile p, QualityRow r)
        {
            float cap = SystemInfo.systemMemorySize > 0 ? SystemInfo.systemMemorySize * p.textureBudgetRamShare : r.textureBudgetMb;
            m_Budget = Mathf.Max(MinBudget, Mathf.Min(r.textureBudgetMb, cap));
            m_LowMb = p.lowAvailableMb;
            QualitySettings.streamingMipmapsMemoryBudget = m_Budget;
        }

        /// <summary>İşletim sistemi bellek uyarısı.</summary>
        public void OnLowMemory()
        {
            float now = Time.realtimeSinceStartup;
            bool again = now - m_LastWarning < 60f;
            m_LastWarning = now; Warnings++;
            Squeeze(true);
            if (again) RunCleanup(); else m_CleanPending = true;
        }

        void Squeeze(bool uyari)
        {
            var o = Azalt; if (o != null) o(uyari);
            QualitySettings.streamingMipmapsMemoryBudget = Mathf.Max(MinBudget, QualitySettings.streamingMipmapsMemoryBudget * 0.5f);
            ObjectPoolManager.TrimAll(0);
            m_RestoreAt = Time.realtimeSinceStartup + 90f;
        }

        /// <summary>Saniyede bir çağrılır.</summary>
        public void Tick(float dt)
        {
            m_Timer += dt;
            if (m_Timer < 5f) return;
            m_Timer = 0f;
            AvailableMb = PlatformBridge.AvailableMemoryMb(out bool low);
            float now = Time.realtimeSinceStartup;
            if (AvailableMb > 0 && (low || AvailableMb < m_LowMb) && now - m_LastWarning > 30f) { m_LastWarning = now; Squeeze(low); m_CleanPending = true; }
            else if (m_RestoreAt > 0f && now > m_RestoreAt)
            {
                // baskı geçtiyse bütçe bir kerede değil dörtte birlik adımlarla geri verilir
                float b = Mathf.Min(m_Budget, QualitySettings.streamingMipmapsMemoryBudget + m_Budget * 0.25f);
                QualitySettings.streamingMipmapsMemoryBudget = b;
                m_RestoreAt = b >= m_Budget - 0.5f ? 0f : now + 30f;
            }
            // bekleyen temizlik: çatışma yokken ve en çok iki dakikada bir
            if ((m_CleanPending || m_CellsUnloaded >= 4) && now - m_LastClean > 120f && Calm()) RunCleanup();
        }

        /// <summary>Yükleme ekranında (oyuncu takılmayı görmezken): boşta havuz nesneleri, kullanılmayan varlıklar ve çöp toplanır.</summary>
        public void OnLoadingScreen()
        {
            m_CleanPending = false;
            ObjectPoolManager.TrimAll(0);
            RunCleanup();
            GC.Collect();
        }

        /// <summary>Bir harita hücresi boşaltıldı (MapStreamer, mobil): birkaç hücre birikince sakin anda temizlenir.</summary>
        public void CellUnloaded() => m_CellsUnloaded++;

        /// <summary>Yakında 10 saniyedir atış/patlama duyulmadı mı.</summary>
        static bool Calm()
        {
            var cam = Camera.main;
            return cam == null || !AI.AINoise.Hear(cam.transform.position, 1f, 10f, null, out _);
        }

        void RunCleanup()
        {
            if (m_CleanRunning) return;
            var op = Resources.UnloadUnusedAssets();
            if (op == null) return;
            m_CleanRunning = true; m_CleanPending = false; m_CellsUnloaded = 0; m_LastClean = Time.realtimeSinceStartup;
            op.completed += _ => m_CleanRunning = false;
        }
    }
}
