using System;

namespace SonCephe.Performance
{
    /// <summary>
    /// Uyarlamalı kalite (saf): çözünürlük yetmediğinde ya da CPU darboğazında geçici kalite basamağı (0 = oyuncunun seçtiği kalite).
    /// Kayıtlı ayarı değiştirmez. İniş hızlı (art arda pencere + bekleme), çıkış yavaş; çıktıktan hemen sonra yine düşerse
    /// bir sonraki çıkış denemesi gecikir. Böylece kalite gidip gelmez.
    /// </summary>
    public sealed class QualityGovernor
    {
        [Serializable]
        public struct Settings
        {
            public int maxDrop;
            public int windowsDown, windowsUp;
            public float cooldownDown, cooldownUp;
            public float roomRatio;       // iş süresi bütçenin bu payının altındaysa yer var
            public static Settings Default => new Settings { maxDrop = 4, windowsDown = 4, windowsUp = 12, cooldownDown = 6f, cooldownUp = 20f, roomRatio = 0.75f };
        }

        public Settings settings = Settings.Default;
        public int Drop { get; private set; }
        /// <summary>Isınma sürerken inilen en az basamak: rahatlansa da bunun üstüne çıkılmaz.</summary>
        public int Floor { get; private set; }
        int m_Over, m_Under;
        float m_Cooldown, m_SinceUp = 999f, m_Penalty = 1f;

        public void Reset() { Drop = 0; Floor = 0; m_Over = m_Under = 0; m_Cooldown = 0f; m_SinceUp = 999f; m_Penalty = 1f; }

        /// <summary>resolutionExhausted: dinamik çözünürlük en altta; resolutionAtMax: en üstte (kaliteyi geri vermeden önce ölçek toparlansın).</summary>
        public bool Evaluate(in FrameSample s, float budgetMs, Bottleneck b, bool resolutionExhausted, bool resolutionAtMax)
        {
            if (s.frames < 5 || budgetMs <= 0f) return false;
            m_Cooldown -= s.seconds; m_SinceUp += s.seconds;
            bool need = b == Bottleneck.Cpu || (b != Bottleneck.None && resolutionExhausted);
            if (need)
            {
                m_Under = 0;
                if (++m_Over < settings.windowsDown || m_Cooldown > 0f || Drop >= settings.maxDrop) return false;
                m_Over = 0; m_Cooldown = settings.cooldownDown;
                if (m_SinceUp < 30f) m_Penalty = Math.Min(8f, m_Penalty * 2f);
                Drop++;
                return true;
            }
            m_Over = 0;
            if (Drop <= Floor) { m_Under = 0; return false; }
            float work = Math.Max(s.hasCpu ? s.cpuMs : 0f, s.hasGpu ? s.gpuMs : 0f);
            bool room = b == Bottleneck.None && resolutionAtMax && (work > 0f ? work < budgetMs * settings.roomRatio : s.frameMs <= budgetMs * 1.03f);
            if (!room) { m_Under = 0; return false; }
            if (++m_Under < settings.windowsUp || m_Cooldown > 0f) return false;
            m_Under = 0; m_Cooldown = settings.cooldownUp * m_Penalty; m_SinceUp = 0f;
            Drop--;
            return true;
        }

        /// <summary>Isınma gibi dış sebeplerle en az bu basamağa in. Taban kalkınca yükselme yine Evaluate ile yavaş olur. Basamak değiştiyse true.</summary>
        public bool SetFloor(int drop)
        {
            Floor = Math.Max(0, Math.Min(drop, settings.maxDrop));
            if (Drop >= Floor) return false;
            Drop = Floor; m_Cooldown = settings.cooldownUp; m_Under = 0;
            return true;
        }
    }
}
