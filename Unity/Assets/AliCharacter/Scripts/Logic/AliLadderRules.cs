using System;

namespace AliCharacter
{
    /// <summary>
    /// Merdiven ölçüleri. Ali_Ladder klibi bir turda iki basamak çıkar; ayakların basamakta sabit kaldığı aralık klipten ölçüldü (28 cm).
    /// Klibin evresi ve ellerin tuttuğu basamak yalnız yükseklikten hesaplanır; bu yüzden yavaş, hızlı, duran ve inen karakterde de el basamaktan kaymaz.
    /// </summary>
    [Serializable]
    public sealed class LadderRules
    {
        public const float Rung = 0.28f, Cycle = Rung * 2f;
        const float Release = 0.78f; const int FirstRung = 5;
        public float up = 1.05f, upFast = 1.6f, down = 1.2f, downFast = 2f, deadZone = 0.25f;
        /// <summary>Kökün basamak düzlemine uzaklığı; kökün en üstte tepeden ne kadar aşağıda durduğu.</summary>
        public float stand = 0.36f, topGap = 1.4f;

        public float Speed(float stickY, bool fast) => Math.Abs(stickY) < deadZone ? 0f : stickY > 0f ? (fast ? upFast : up) : -(fast ? downFast : down);
        public float Top(float height) => Math.Max(0f, height - topGap);
        public static float Phase(float h) { float q = h / Cycle; return q - (float)Math.Floor(q); }
        /// <summary>Kaçıncı el tutuşunda (ses için): her basamakta bir artar.</summary>
        public static int Grab(float h) => (int)Math.Floor(h / Rung);

        /// <summary>Elin merdiven dibine göre yüksekliği. swing: basamağı bırakıp ötekine uzanırken 0..1..0.</summary>
        public static float Hand(float h, bool left, out float swing)
        {
            if (!left) h -= Rung; float q = h / Cycle, n = (float)Math.Floor(q), f = q - n, t = f <= Release ? 0f : (f - Release) / (1f - Release);
            swing = t <= 0f ? 0f : (float)Math.Sin(t * Math.PI); t = t * t * (3f - 2f * t); return (FirstRung + 2f * (n + t) + (left ? 0f : 1f)) * Rung;
        }
        /// <summary>Oynatma hızı: klip evresi yüksekliğin evresine kilitlenir (kalan fark yumuşak kapanır). İnişte eksidir.</summary>
        public static float Rate(float v, float clipLength, float wantPhase, float clipPhase, float dt) { float e = wantPhase - clipPhase; e -= (float)Math.Round(e); return (v / Cycle + 5f * (e - v / Cycle * dt)) * clipLength; }       // clipPhase önceki karenindir: bu karede gidilecek yol hata sayılmaz
    }

    /// <summary>
    /// Adım anı: iki ayağın gidiş yönündeki farkı en uca varıp dönünce öndeki ayak basmıştır. Yere uzaklığa bakmadığı için yokuşta, merdivende, çömelirken ve yana giderken de çalışır.
    /// </summary>
    public sealed class StepDetector
    {
        public float Back = 0.03f, MinGap = 0.15f; int m_Side = 1; float m_Edge, m_Since = 9f; bool m_On;
        public void Reset() { m_On = false; m_Since = 9f; }
        /// <summary>separation: (sol − sağ ayak) · gidiş yönü, metre. −1 sol bastı, +1 sağ bastı, 0 yok.</summary>
        public int Tick(float separation, float dt)
        {
            m_Since += dt; if (!m_On) { m_On = true; m_Edge = separation; m_Side = separation >= 0f ? 1 : -1; return 0; }
            if ((separation - m_Edge) * m_Side > 0f) { m_Edge = separation; return 0; } if ((m_Edge - separation) * m_Side < Back) return 0;
            int foot = m_Side > 0 ? -1 : 1; m_Side = -m_Side; m_Edge = separation; if (m_Since < MinGap) return 0; m_Since = 0f; return foot;
        }
    }
}
