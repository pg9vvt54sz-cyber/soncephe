using System;

namespace SonCephe.Performance
{
    /// <summary>
    /// Dinamik çözünürlük karar vericisi (saf). Ölçek yalnızca GPU darboğazında düşer; CPU darboğazında düşmez.
    /// Titreşim önlemleri: düşürme ve yükseltme için ayrı eşik + art arda pencere şartı, her değişiklikten sonra bekleme,
    /// yükseltmenin hemen ardından düşürme gerekirse sonraki yükseltme denemesi giderek gecikir.
    /// GPU süresi okunamayan cihazda deneme yapılır: bir adım düşür, kazanç yoksa geri al ve darboğazı CPU say.
    /// </summary>
    public sealed class ResolutionController
    {
        [Serializable]
        public struct Settings
        {
            public float stepDown, stepUp;
            public int windowsDown, windowsUp;      // art arda kaç pencere
            public float cooldownDown, cooldownUp;  // saniye
            public float gpuRaiseRatio;             // GPU süresi bütçenin bu payının altındaysa yükseltilebilir
            public float probeGain;                 // denemede beklenen en az kare süresi kazancı (0,03 = %3)
            public float cpuHold;                   // deneme "CPU" derse yeniden denemeden önce bekleme
            public static Settings Default => new Settings
            {
                stepDown = 0.05f, stepUp = 0.05f, windowsDown = 2, windowsUp = 6,
                cooldownDown = 1.5f, cooldownUp = 5f, gpuRaiseRatio = 0.78f, probeGain = 0.03f, cpuHold = 20f,
            };
        }

        public Settings settings = Settings.Default;
        public float Min { get; private set; } = 0.75f;
        public float Max { get; private set; } = 1f;
        public float Scale { get; private set; } = 1f;
        public Bottleneck Last { get; private set; }
        /// <summary>Ölçek en altta ve GPU hâlâ yetişemiyor: kalite yöneticisi devreye girmeli.</summary>
        public bool Exhausted { get; private set; }

        int m_Over, m_Under;
        float m_Cooldown, m_RaiseWait, m_RaisePenalty = 1f, m_SinceRaise = 999f, m_CpuHold;
        bool m_Probing; float m_ProbeMs, m_ProbeFrom;

        /// <summary>Aralığı ayarlar (profil ya da ısınma değişince). Ölçek aralığa çekilir; true: ölçek değişti.</summary>
        public bool SetRange(float min, float max, bool snapToMax = false)
        {
            if (min > max) min = max;
            Min = min; Max = max;
            float s = snapToMax ? max : Math.Max(min, Math.Min(max, Scale));
            bool ch = Math.Abs(s - Scale) > 0.0005f;
            Scale = s;
            if (snapToMax) Reset();
            return ch;
        }

        public void Reset()
        {
            m_Over = m_Under = 0; m_Cooldown = 0f; m_RaiseWait = 0f; m_RaisePenalty = 1f; m_SinceRaise = 999f; m_CpuHold = 0f; m_Probing = false; Exhausted = false;
        }

        /// <summary>Bir ölçüm penceresini değerlendirir; ölçek değiştiyse true.</summary>
        public bool Evaluate(in FrameSample s, float budgetMs)
        {
            if (s.frames < 5 || budgetMs <= 0f) return false;
            float dt = s.seconds;
            m_Cooldown -= dt; m_RaiseWait -= dt; m_CpuHold -= dt; m_SinceRaise += dt;

            var b = FramePacing.Find(s, budgetMs);
            // geçici deneme sonucu
            if (m_Probing)
            {
                if (m_Cooldown > 0f) return false;   // yeni ölçeğin oturması beklenir
                m_Probing = false;
                bool helped = s.frameMs < m_ProbeMs * (1f - settings.probeGain);
                if (!helped)
                {
                    Last = Bottleneck.Cpu;
                    m_CpuHold = settings.cpuHold;
                    m_Over = 0;
                    return Set(m_ProbeFrom, settings.cooldownDown);
                }
                Last = Bottleneck.Gpu;
            }
            if (b == Bottleneck.Unknown && m_CpuHold > 0f) b = Bottleneck.Cpu;
            Last = b;

            if (b == Bottleneck.Gpu || b == Bottleneck.Unknown)
            {
                m_Under = 0;
                if (++m_Over < settings.windowsDown || m_Cooldown > 0f) return false;
                if (Scale <= Min + 0.0005f) { Exhausted = true; return false; }
                m_Over = 0;
                // yükseltmenin hemen ardından düşüş: bir sonraki yükseltme iki kat geç denensin (en çok 8 kat)
                if (m_SinceRaise < 12f) m_RaisePenalty = Math.Min(8f, m_RaisePenalty * 2f);
                m_RaiseWait = settings.cooldownUp * m_RaisePenalty;
                if (b == Bottleneck.Unknown) { m_Probing = true; m_ProbeMs = s.frameMs; m_ProbeFrom = Scale; }
                // çok geride kalındıysa iki adım
                float over = (s.hasGpu ? s.gpuMs : s.frameMs) / budgetMs;
                return Set(Scale - settings.stepDown * (over > 1.35f && !m_Probing ? 2f : 1f), settings.cooldownDown);
            }

            m_Over = 0; Exhausted = false;
            if (b == Bottleneck.Cpu) { m_Under = 0; return false; }   // CPU darboğazı: çözünürlüğün faydası yok

            // rahat: GPU payı varsa (ölçülebiliyorsa) ya da kare zamanında bitiyorsa yavaşça geri çık
            bool room = s.hasGpu ? s.gpuMs < budgetMs * settings.gpuRaiseRatio : s.frameMs <= budgetMs * 1.03f;
            if (!room || Scale >= Max - 0.0005f) { m_Under = 0; if (Scale >= Max - 0.0005f && m_SinceRaise > 60f) m_RaisePenalty = 1f; return false; }
            int need = s.hasGpu ? settings.windowsUp : settings.windowsUp * 2;
            if (++m_Under < need || m_Cooldown > 0f || m_RaiseWait > 0f) return false;
            m_Under = 0; m_SinceRaise = 0f;
            return Set(Scale + settings.stepUp, settings.cooldownUp);
        }

        bool Set(float v, float cooldown)
        {
            v = Math.Max(Min, Math.Min(Max, v));
            m_Cooldown = cooldown;
            if (Math.Abs(v - Scale) < 0.0005f) return false;
            Scale = v;
            return true;
        }
    }
}
