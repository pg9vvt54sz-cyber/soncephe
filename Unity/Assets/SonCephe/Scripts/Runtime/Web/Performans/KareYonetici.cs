using System;
using SonCephe.Performance;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Web'den aktarılan sistemlerin ortak kare sürücüsü: kare bütçeli iş kuyruğu, aralıklı çağrı (Tikle), havuz süreleri, animatör eleme, görünürlük kapıları,
    /// ses kaynakları, renk geçişi ve lobide boşta kare hızı. Nesnelere ayrı Update yazmak yerine buraya kaydolunur. Kendiliğinden kurulur, sahneler arası kalır.
    /// </summary>
    [DefaultExecutionOrder(-880)]
    public class KareYonetici : MonoBehaviour
    {
        static KareYonetici s_Ben; static bool s_Savas, s_Kapaniyor; static float s_SonDokunus;
        static KareKuyrugu s_Kuyruk;
        static readonly System.Diagnostics.Stopwatch s_Saat = System.Diagnostics.Stopwatch.StartNew();
        Camera m_Kam; float m_SesT, m_BakimT;

        /// <summary>Lobide 3B görüntünün üstünü bir sayfa kaplıyor (mağaza, ayarlar): 3B kare hızı 4'e iner. Arayüz ayrı kamera kullanmıyorsa açmayın.</summary>
        public static bool LobiOrtulu;
        /// <summary>Lobide duran görüntü (garaj): boşta 15 kare yeter.</summary>
        public static bool LobiDuran;
        /// <summary>Yükleme ekranı açık: iş kuyruğuna karede 14 ms verilir.</summary>
        public static bool Yukleniyor;
        /// <summary>Oyuncunun dibindeki hendek ya da arazi henüz çizilmedi (ışınlanma, iniş, hızlı araç): o tamamlanana dek iş kuyruğuna karede en az 8 ms (bilgisayarda 10) verilir.</summary>
        public static bool Acil;
        /// <summary>Sesin ve ayrıntı kararlarının alındığı kamera; boşsa Camera.main.</summary>
        public static Camera Kamera;

        /// <summary>Maçta mıyız. RenkYonetici.Savas/Lobi de ayarlar.</summary>
        public static bool Savas
        {
            get => s_Savas || Map.MapRuntime.Instance != null;
            set => s_Savas = value;
        }

        static KareKuyrugu Kuyruk { get { if (s_Kuyruk == null) s_Kuyruk = new KareKuyrugu(() => s_Saat.Elapsed.TotalMilliseconds, Debug.LogException); return s_Kuyruk; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Ben = null; s_Savas = s_Kapaniyor = false; s_Kuyruk = null; s_SonDokunus = 0f; LobiOrtulu = LobiDuran = Yukleniyor = Acil = false; Kamera = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        internal static void Uyandir()
        {
            if (s_Ben != null || s_Kapaniyor || !Application.isPlaying) return;
            var go = new GameObject("KareYonetici"); DontDestroyOnLoad(go);
            s_Ben = go.AddComponent<KareYonetici>();
        }

        /// <summary>Kareye bölünmüş iş ekler. Bos öncelikli iş yalnız kare rahatken çalışır.</summary>
        public static void Ekle(IKareIsi x, IsOnceligi o = IsOnceligi.Normal) { Uyandir(); Kuyruk.Ekle(x, o); }
        /// <summary>Saniyede hz kez t.Tik(geçen süre) çağrılır. Aynı sistem yeniden eklenirse sıklığı değişir.</summary>
        public static void Tikle(ITik t, float hz) { Uyandir(); if (t != null) Kuyruk.TikEkle(t, hz); }
        public static void TikBirak(ITik t) { if (s_Kuyruk != null) s_Kuyruk.TikCikar(t); }
        public static int BekleyenIs => s_Kuyruk != null ? s_Kuyruk.Bekleyen : 0;

        internal static bool Kulak(out Vector3 konum)
        {
            konum = default;
            var k = s_Ben != null ? s_Ben.m_Kam : null;
            if (k == null) k = Kamera != null ? Kamera : Camera.main;
            if (k == null) return false;
            konum = k.transform.position; return true;
        }

        void Awake() { if (s_Ben != null && s_Ben != this) { Destroy(gameObject); return; } s_Ben = this; }
        void OnApplicationQuit() => s_Kapaniyor = true;
        void OnApplicationPause(bool durdu) { if (durdu) GolgelendiriciIsitma.Kaydet(); else s_SonDokunus = Time.unscaledTime; }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (dt > 0.5f) dt = 0.5f;
            m_Kam = Kamera != null ? Kamera : m_Kam != null && m_Kam.isActiveAndEnabled && m_Kam.CompareTag("MainCamera") ? m_Kam : Camera.main;

            Kuyruk.TikKare(dt);
            HavuzYonetici.Kare(Time.deltaTime);
            if ((m_SesT += dt) >= 0.05f) { SesHavuzu.Tik(m_SesT); m_SesT = 0f; }
            if ((m_BakimT += dt) >= 60f) { m_BakimT = 0f; HavuzYonetici.Bakim(); }
            AnimatorEleme.KameraKur(m_Kam); AnimatorEleme.Kare(Time.deltaTime);
            GorunurlukKapisi.Hepsi(m_Kam, dt);
            RenkYonetici.Kare(dt);
            Lobi();
            // çoğaltılmış harita parçalarının görünme uzaklığı: düzey, kalite basamağı, ısı ve dürbün
            var mp = PerfState.Mobile ? MobilePerformanceManager.Instance : null;
            OrnekYonetici.UzaklikCarpani = Mathf.Max(1f, PerfState.Zoom) * (mp != null ? AnimasyonKurali.MesafeOrani(mp.Quality.Level, AnimatorEleme.Yuk, (int)mp.Thermal.Level) : 1f);

            if (Kuyruk.Bekleyen == 0) return;
            var m = MobilePerformanceManager.Instance;
            float kare = 1000f / Mathf.Max(30, Application.targetFrameRate), is_ = m != null ? Mathf.Max(m.Monitor.CpuMs, m.Monitor.GpuMs) : 0f;
            Butce(kare, is_, Yukleniyor, out double ms, out bool bos); if (Acil) ms = Math.Max(ms, PerfState.Mobile ? 8 : 10);
            Kuyruk.Calistir(ms, bos);
        }

        /// <summary>Karede arka plan işine ayrılan süre (saf): boş kalan sürenin yarısı, 0,5-4 ms; iş süresi bilinmiyorsa 1,5 ms.</summary>
        public static void Butce(float kareMs, float isMs, bool yukleniyor, out double ms, out bool bos)
        {
            if (yukleniyor) { ms = 14; bos = true; return; }
            float yer = isMs > 0f ? kareMs - isMs : 3f;
            ms = Math.Max(0.5, Math.Min(4, yer * 0.5)); bos = isMs > 0f ? yer > kareMs * 0.3f : true;
        }

        void Lobi()
        {
            var m = MobilePerformanceManager.Instance; if (m == null) return;
            bool sv = Savas; m.MacDurumu(sv);
            if (sv || Yukleniyor || !PerfState.Mobile) { m.LobiSiniri(0); return; }
            if (Dokunuyor()) s_SonDokunus = Time.unscaledTime;
            int cap = Profile.GraphicsManager.UserFps(), h = Tempo.LobiHizi(cap, Time.unscaledTime - s_SonDokunus, LobiOrtulu, LobiDuran);
            m.LobiSiniri(h < cap ? h : 0);
        }

        static bool Dokunuyor()
        {
            var t = Touchscreen.current; if (t != null && t.primaryTouch.press.isPressed) return true;
            var f = Mouse.current; if (f != null && (f.leftButton.isPressed || f.scroll.ReadValue().sqrMagnitude > 0f)) return true;
            var k = Keyboard.current; return k != null && k.anyKey.isPressed;
        }
    }
}
