using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Dinamik çözünürlüğün Unity tarafı: ResolutionController kararını URP renderScale'e yazar. Arayüz (Screen Space - Overlay)
    /// etkilenmez, yazı ve nişangâh net kalır. Aralık grafik seviyesinden, üst sınır indirimi ısı durumundan gelir.
    /// Görüntü net kalsın diye ölçek keyfi düşmez: ancak Izin verilince (telefon ciddi ısındı ya da bütün kalite basamakları tükendi) inebilir;
    /// izin kalkınca yalnız yükselir. Ayarlar'daki "Çözünürlük hiç düşmesin" (Net) ısınmada bile inmeyi kapatır.
    /// </summary>
    public sealed class DynamicResolutionManager
    {
        public readonly ResolutionController Controller = new ResolutionController();
        float m_Min = 0.75f, m_Max = 1f, m_Cut;
        bool m_Enabled = true, m_Izin, m_Net;

        public float Scale => Controller.Scale;
        public bool AtMax => Controller.Scale >= Controller.Max - 0.001f;
        /// <summary>Çözünürlükten kazanılacak bir şey yok (ya da izin yok): sıra kalite basamağında.</summary>
        public bool Exhausted => !m_Enabled || m_Net || !m_Izin || Controller.Exhausted || Controller.Max - Controller.Min < 0.001f;

        /// <summary>Ölçek inebilir mi (saf).</summary>
        public static bool Inebilir(bool net, int basamak, int enCokBasamak, ThermalLevel isi) => !net && (isi >= ThermalLevel.Ciddi || basamak >= enCokBasamak);

        /// <summary>Her değerlendirmeden önce: izin değişince aralık yeniden kurulur. İzin yoksa ölçek bulunduğu yerden aşağı inemez.</summary>
        public void SetIzin(bool net, bool izin)
        {
            if (net == m_Net && izin == m_Izin) return;
            m_Net = net; m_Izin = izin;
            Aralik();
        }

        void Aralik()
        {
            float max = Mathf.Max(0.5f, m_Net ? 1f : m_Max - m_Cut), min = m_Net ? max : Mathf.Min(m_Min, max);
            if (!m_Izin && !m_Net) min = Mathf.Clamp(Controller.Scale, min, max);
            Controller.SetRange(min, max);
            Write();
        }

        public void SetLevel(PerformanceProfile p, QualityRow r)
        {
            m_Enabled = p.dynamicResolution;
            m_Min = r.scaleMin; m_Max = r.scaleMax;
            Controller.settings = p.resolution;
            Controller.SetRange(r.scaleStart, r.scaleStart, true);   // başlangıç ölçeği
            Aralik();
        }

        public void SetThermalCut(float cut)
        {
            if (Mathf.Approximately(cut, m_Cut)) return;
            m_Cut = cut;
            Aralik();
        }

        public bool Evaluate(in FrameSample s, float budgetMs)
        {
            if (!m_Enabled || (Exhausted && AtMax)) return false;   // inemez, zaten en üstte
            if (!Controller.Evaluate(s, budgetMs)) return false;
            Write();
            return true;
        }

        void Write() => UrpAccess.RenderScale = Controller.Scale;
    }
}
