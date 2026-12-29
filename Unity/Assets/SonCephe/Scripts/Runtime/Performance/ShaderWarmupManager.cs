using UnityEngine;
#if UNITY_6000_0_OR_NEWER
using UnityEngine.Experimental.Rendering;
#endif

namespace SonCephe.Performance
{
    /// <summary>
    /// İlk atış, ilk bomba, ilk kıyafet gibi anlarda gölgelendirici derlemesinden doğan donmayı önler: gerekli varyantlar maç başlarken karelere bölünerek hazırlanır.
    /// • Varyant listesi (OpenGL ES): Resources/Performans/GolgeVaryantlari. "Son Cephe/Performans/Gölgelendirici Listesini Topla" yalnızca projede gerçekten kullanılan malzemelerden üretir.
    /// • Çizim durumu kaydı (Vulkan/Metal): bu arabirimlerde varyant tek başına yetmez, çizim durumuyla birlikte derlenir. Geliştirme derlemesinde bir maç boyunca kaydedilir,
    ///   Resources/Performans/CizimDurumu_&lt;arabirim&gt; olarak projeye konur. Dosya yoksa bu adım atlanır.
    /// Dosyaların ikisi de yoksa hiçbir şey yapmaz, oyun eskisi gibi çalışır.
    /// </summary>
    public sealed class ShaderWarmupManager
    {
        const string ListPath = "Performans/GolgeVaryantlari", StatePrefix = "Performans/CizimDurumu_";
        ShaderVariantCollection m_List;
        bool m_Loaded;
#if UNITY_6000_0_OR_NEWER
        GraphicsStateCollection m_State, m_Trace;
        bool m_StateStarted;
#endif

        public int Total { get; private set; }
        public int Warmed { get; private set; }
        public bool Done { get; private set; }

        /// <summary>Etkin arabirime göre çizim durumu dosyasının adı.</summary>
        public static string StateName => StatePrefix + SystemInfo.graphicsDeviceType;

        /// <summary>Harita sahnesi açılınca: kaldığı yerden sürer; bir kez hazırlanan varyant yeniden hazırlanmaz.</summary>
        public void Begin()
        {
            if (!m_Loaded)
            {
                m_Loaded = true;
                m_List = Resources.Load<ShaderVariantCollection>(ListPath);
#if UNITY_6000_0_OR_NEWER
                m_State = Resources.Load<GraphicsStateCollection>(StateName);
#endif
            }
            Total = m_List != null ? m_List.variantCount : 0;
            Done = m_List == null || m_List.isWarmedUp;
#if UNITY_6000_0_OR_NEWER
            if (m_State != null && !m_StateStarted) { m_StateStarted = true; m_State.WarmUp(); }   // arka plan iş parçacıklarında sürer
#endif
        }

        /// <summary>Her kare en çok count varyant. true: iş bitti.</summary>
        public bool Step(int count)
        {
            if (Done) return true;
            Done = m_List.WarmUpProgressively(Mathf.Max(1, count));
            Warmed = m_List.warmedUpVariantCount;
            return Done;
        }

#if UNITY_6000_0_OR_NEWER
        public bool Tracing => m_Trace != null && m_Trace.isTracing;

        /// <summary>Geliştirici: bu andan sonra ekranda kullanılan her çizim durumu kaydedilir.</summary>
        public bool StartTrace()
        {
            if (!Debug.isDebugBuild || Tracing) return false;
            m_Trace = new GraphicsStateCollection();
            return m_Trace.BeginTrace();
        }

        /// <summary>Kaydı bitirir; dosya persistentDataPath altına yazılır, projedeki Resources/Performans klasörüne elle konur.</summary>
        public string StopTrace()
        {
            if (!Tracing) return null;
            m_Trace.EndTrace();
            string path = System.IO.Path.Combine(Application.persistentDataPath, "CizimDurumu_" + SystemInfo.graphicsDeviceType + ".graphicsstate");
            bool ok = m_Trace.SaveToFile(path);
            m_Trace = null;
            return ok ? path : null;
        }
#endif
    }
}
