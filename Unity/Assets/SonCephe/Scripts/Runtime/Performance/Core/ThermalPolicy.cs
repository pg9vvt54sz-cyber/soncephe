using System;

namespace SonCephe.Performance
{
    /// <summary>Isı durumu (Android ThermalStatus ve iOS ProcessInfo.thermalState bu dört duruma indirgenir).</summary>
    public enum ThermalLevel { Normal = 0, Isiniyor = 1, Ciddi = 2, Kritik = 3 }

    /// <summary>
    /// Isınma kararı (saf): yükselişte iki okumada geçer, inişte her basamak için uzun süre sakin kalması beklenir (kademeli dönüş).
    /// Yalnızca geçici üst sınırlar üretir; oyuncunun kayıtlı FPS ve grafik tercihine dokunmaz.
    /// </summary>
    public sealed class ThermalPolicy
    {
        [Serializable]
        public struct Settings
        {
            public int riseReadings;          // art arda okuma
            public float recoverSeconds;      // her iniş basamağı için sakin süre
            public float warmScaleCut, seriousScaleCut, criticalScaleCut;   // çözünürlük üst sınırından indirim
            public int warmDrop, seriousDrop, criticalDrop;                 // en az kalite basamağı
            public static Settings Default => new Settings
            {
                riseReadings = 2, recoverSeconds = 45f,
                warmScaleCut = 0.05f, seriousScaleCut = 0.1f, criticalScaleCut = 0.2f,
                warmDrop = 0, seriousDrop = 1, criticalDrop = 3,
            };
        }

        public Settings settings = Settings.Default;
        public ThermalLevel Level { get; private set; }
        int m_Rise; float m_Calm;

        /// <summary>Yeni okuma. dt: önceki okumadan beri geçen süre (s). Durum değiştiyse true.</summary>
        public bool Read(ThermalLevel raw, float dt)
        {
            if (raw > Level)
            {
                m_Calm = 0f;
                // kritik uyarı beklemez
                if (raw < ThermalLevel.Kritik && ++m_Rise < settings.riseReadings) return false;
                m_Rise = 0; Level = raw;
                return true;
            }
            m_Rise = 0;
            if (raw == Level) { m_Calm = 0f; return false; }
            m_Calm += dt;
            if (m_Calm < settings.recoverSeconds) return false;
            m_Calm = 0f; Level = (ThermalLevel)((int)Level - 1);   // tek basamak: 30 → 45 → 60 gibi kademeli
            return true;
        }

        /// <summary>Isı durumunda geçici FPS sınırı (0 = sınır yok). Ekran yenilemesinin böleni seçilir.</summary>
        public int FpsCap(int userFps, float refreshHz)
        {
            if (Level < ThermalLevel.Ciddi) return 0;
            int f = FramePacing.LowerCadence(userFps, refreshHz);
            if (Level == ThermalLevel.Kritik) f = 30;
            return f < userFps ? f : 0;
        }

        public float ScaleCut => Level == ThermalLevel.Kritik ? settings.criticalScaleCut : Level == ThermalLevel.Ciddi ? settings.seriousScaleCut : Level == ThermalLevel.Isiniyor ? settings.warmScaleCut : 0f;
        public int MinDrop => Level == ThermalLevel.Kritik ? settings.criticalDrop : Level == ThermalLevel.Ciddi ? settings.seriousDrop : Level == ThermalLevel.Isiniyor ? settings.warmDrop : 0;

        // ------------------------------------------------------------ dönüştürme
        /// <summary>Android PowerManager.getCurrentThermalStatus (0 yok … 6 kapanma).</summary>
        public static ThermalLevel FromAndroidStatus(int s) => s <= 0 ? ThermalLevel.Normal : s <= 2 ? ThermalLevel.Isiniyor : s == 3 ? ThermalLevel.Ciddi : ThermalLevel.Kritik;

        /// <summary>Android getThermalHeadroom: 1,0 = "ciddi" eşiği. NaN = desteklenmiyor.</summary>
        public static ThermalLevel FromHeadroom(float h) => float.IsNaN(h) || h <= 0f ? ThermalLevel.Normal : h >= 1.1f ? ThermalLevel.Kritik : h >= 0.97f ? ThermalLevel.Ciddi : h >= 0.85f ? ThermalLevel.Isiniyor : ThermalLevel.Normal;

        /// <summary>iOS ProcessInfo.thermalState (0 nominal, 1 fair, 2 serious, 3 critical).</summary>
        public static ThermalLevel FromIos(int s) => s <= 0 ? ThermalLevel.Normal : s == 1 ? ThermalLevel.Isiniyor : s == 2 ? ThermalLevel.Ciddi : ThermalLevel.Kritik;
    }

    /// <summary>
    /// İşletim sistemi ısı bilgisi vermediğinde kare süresinden tahmin: aynı kalite ve ölçekte uzun süreli ortalama,
    /// oyunun başındaki en iyi ortalamadan belirgin biçimde kötüleştiyse cihaz saat hızını düşürmüş sayılır.
    /// Kesin bilgi olmadığından en çok "Ciddi" döner.
    /// </summary>
    public sealed class ThermalEstimator
    {
        public float warmUpSeconds = 180f, windowSeconds = 30f, warmRatio = 1.2f, seriousRatio = 1.45f;
        double m_Sum; float m_Time, m_Total, m_Best; int m_Key = int.MinValue, m_BadWindows;
        public ThermalLevel Level { get; private set; }

        /// <summary>workMs: CPU/GPU iş süresinin büyüğü (yoksa kare süresi). stateKey: kalite+ölçek+hedef FPS anahtarı; değişirse karşılaştırma tabanı sıfırlanır.</summary>
        public ThermalLevel Add(float workMs, float seconds, int stateKey)
        {
            m_Total += seconds;
            if (stateKey != m_Key) { m_Key = stateKey; m_Sum = 0d; m_Time = 0f; m_Best = 0f; m_BadWindows = 0; }
            m_Sum += workMs * seconds; m_Time += seconds;
            if (m_Time < windowSeconds) return Level;
            float avg = (float)(m_Sum / m_Time);
            m_Sum = 0d; m_Time = 0f;
            if (m_Best <= 0f || avg < m_Best) { m_Best = avg; m_BadWindows = 0; Level = ThermalLevel.Normal; return Level; }
            float k = avg / m_Best;
            if (m_Total < warmUpSeconds || k < warmRatio) { m_BadWindows = 0; Level = ThermalLevel.Normal; return Level; }
            if (++m_BadWindows >= 2) Level = k >= seriousRatio ? ThermalLevel.Ciddi : ThermalLevel.Isiniyor;
            return Level;
        }

        public void Clear() { m_Sum = 0d; m_Time = m_Total = m_Best = 0f; m_Key = int.MinValue; m_BadWindows = 0; Level = ThermalLevel.Normal; }
    }
}
