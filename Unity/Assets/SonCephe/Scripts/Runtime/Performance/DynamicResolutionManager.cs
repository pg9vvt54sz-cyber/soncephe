using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Dinamik çözünürlüğün Unity tarafı: ResolutionController kararını URP renderScale'e yazar. Arayüz (Screen Space - Overlay)
    /// etkilenmez, yazı ve nişangâh net kalır. Aralık grafik seviyesinden, üst sınır indirimi ısı durumundan gelir.
    /// </summary>
    public sealed class DynamicResolutionManager
    {
        public readonly ResolutionController Controller = new ResolutionController();
        float m_Min = 0.75f, m_Max = 1f, m_Cut;
        bool m_Enabled = true;

        public float Scale => Controller.Scale;
        public bool AtMax => Controller.Scale >= Controller.Max - 0.001f;
        public bool Exhausted => !m_Enabled || Controller.Exhausted || Controller.Max - Controller.Min < 0.001f;

        public void SetLevel(PerformanceProfile p, QualityRow r)
        {
            m_Enabled = p.dynamicResolution;
            m_Min = r.scaleMin; m_Max = r.scaleMax;
            Controller.settings = p.resolution;
            Controller.SetRange(r.scaleStart, r.scaleStart, true);   // başlangıç ölçeği
            Controller.SetRange(m_Min, Mathf.Max(m_Min, m_Max - m_Cut));
            Write();
        }

        public void SetThermalCut(float cut)
        {
            if (Mathf.Approximately(cut, m_Cut)) return;
            m_Cut = cut;
            float max = Mathf.Max(0.5f, m_Max - cut);
            Controller.SetRange(Mathf.Min(m_Min, max), max);
            Write();
        }

        public bool Evaluate(in FrameSample s, float budgetMs)
        {
            if (!m_Enabled) return false;
            if (!Controller.Evaluate(s, budgetMs)) return false;
            Write();
            return true;
        }

        void Write() => UrpAccess.RenderScale = Controller.Scale;
    }
}
