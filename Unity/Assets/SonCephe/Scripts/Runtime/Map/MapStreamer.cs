using System.Collections;
using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Drop;
using SonCephe.Performance;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Map
{
    /// <summary>
    /// Harita hücrelerinin (256 m) dinamik yüklenmesi. Her hücre ayrı bir sahnedir (binalar, proplar, kapılar, yağma noktaları).
    /// Yakındaki hücreler eklemeli (additive) yüklenir, uzaktakiler boşaltılır; boşaltılan hücrelerin yerinde
    /// birleştirilmiş düşük detaylı "uzak görünüm" modeli gösterilir. Böylece haritanın tamamı aynı anda belleğe alınmaz.
    /// Arazi, yollar, köprüler ve nehir ana sahnede her zaman yüklüdür.
    ///
    /// Karar StreamingPlanner'dadır (saf, testli): hareket yönünde öngörülen yola göre erken yükleme, ayrı yükleme/boşaltma yarıçapı,
    /// en az tutma süresi, düşük bellekli cihazda yüklü hücre sınırı. Yükleme ile boşaltma aynı anda yapılmaz; paraşütle
    /// inerken alttaki hücre hazır değilse yükleme önceliği yükselir. Hücre oyuncunun üstüne açılırsa oyuncu yüzeye çıkarılır.
    /// </summary>
    public class MapStreamer : MonoBehaviour
    {
        [System.Serializable]
        public class Cell
        {
            public Vector2Int coord;
            public string sceneName;          // boşsa hücrede sahne yok
            public GameObject farView;        // uzak görünüm (yükleme sırasında gizlenir)
            [System.NonSerialized] public int state;   // 0 boş, 1 yükleniyor, 2 yüklü, 3 boşaltılıyor
        }

        public static MapStreamer Instance { get; private set; }

        public float cellSize = 256f;
        public float loadRadius = 420f;
        public float unloadRadius = 560f;
        public float checkInterval = 0.4f;
        [Tooltip("Takip edilen nokta; boşsa ana kamera")] public Transform target;
        public List<Cell> cells = new List<Cell>();
        [Tooltip("Aynı anda en fazla kaç yükleme/boşaltma (mobilde takılmayı azaltır)")] public int maxConcurrentOps = 1;
        [Tooltip("Masaüstünde her üç boşaltmada bir kullanılmayan varlıkları bırak. Mobilde bunu bellek yöneticisi sakin anda yapar.")] public bool unloadUnusedAssets = true;

        readonly Dictionary<Vector2Int, Cell> m_Map = new Dictionary<Vector2Int, Cell>();
        StreamingPlanner.Cell[] m_Plan = new StreamingPlanner.Cell[0];
        int m_Ops;
        float m_Next, m_OpStart, m_LastTime;
        int m_UnloadsSinceGC;
        Vector3 m_LastPos, m_Vel; bool m_HavePos;
        Transform m_MotorOf; CharacterMotor m_Motor;
        ThreadPriority m_DefaultPriority; bool m_Preloading;

        public int LoadedCount { get; private set; }
        /// <summary>Bir hücre yükleniyor/boşaltılıyor (ilk üç saniye): bu sıradaki kısa sıçrama kalite kararı doğurmasın.</summary>
        public bool Busy => m_Ops > 0 && Time.unscaledTime - m_OpStart < 3f;
        public TravelMode Travel { get; private set; }

        void Awake()
        {
            Instance = this;
            m_DefaultPriority = Application.backgroundLoadingPriority;
            m_Plan = new StreamingPlanner.Cell[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                var c = cells[i];
                m_Map[c.coord] = c;
                m_Plan[i] = new StreamingPlanner.Cell { x = c.coord.x * cellSize, z = c.coord.y * cellSize, hasScene = !string.IsNullOrEmpty(c.sceneName), since = -999f };
                if (!m_Plan[i].hasScene) continue;
                // Editörde hücre sahneleri elle açıksa durumlarını işaretle
                var s = SceneManager.GetSceneByName(c.sceneName);
                if (s.IsValid() && s.isLoaded) { c.state = 2; if (c.farView) c.farView.SetActive(false); }
            }
        }

        IEnumerator Start()
        {
            yield return null;   // yerel oyuncu seçimi ve uçak başlangıcı bitsin
            yield return null;
            var drop = DropDirector.Instance;
            // uçaksız başlangıç: oyuncunun çevresi yüksek öncelikle hemen yüklenir (binalar oyuncunun üstüne sonradan açılmasın)
            if (drop == null || (!drop.autoStart && !drop.Running)) yield return PreloadAround(Focus(), cellSize * 0.4f);
            // küçük harita: kalan hücreler de baştan yüklenir, çatışma sırasında yükleme olmaz
            var hp = GameOptimizationManager.Active;
            if (hp != null && hp.preloadWholeMap) yield return PreloadAround(Focus(), 100000f);
        }

        void OnDestroy()
        {
            if (Instance != this) return;
            Instance = null;
            Application.backgroundLoadingPriority = m_DefaultPriority;
        }

        Vector3 Focus()
        {
            if (target != null) return target.position;
            var cam = Camera.main;
            return cam != null ? cam.transform.position : Vector3.zero;
        }

        float DistToCell(Cell c, Vector3 p)
        {
            var k = new StreamingPlanner.Cell { x = c.coord.x * cellSize, z = c.coord.y * cellSize };
            return StreamingPlanner.Distance(k, cellSize, p.x, p.z);
        }

        TravelMode ReadTravel()
        {
            if (target != m_MotorOf) { m_MotorOf = target; m_Motor = target != null ? target.GetComponent<CharacterMotor>() : null; m_HavePos = false; }
            if (m_Motor == null) return TravelMode.Yaya;
            switch (m_Motor.Mode)
            {
                case MoveMode.Freefall:
                case MoveMode.Parachute: return TravelMode.Havada;
                case MoveMode.Seated:
                    var d = DropDirector.Instance;
                    return d != null && d.LocalEntry != null && d.LocalEntry.transform == target && d.LocalEntry.state == DropState.Aboard ? TravelMode.Ucakta : TravelMode.Arac;
                default: return TravelMode.Yaya;
            }
        }

        void Update()
        {
            float now = Time.unscaledTime;
            if (now < m_Next || m_Preloading) return;
            m_Next = now + checkInterval;
            Vector3 p = Focus();
            Travel = ReadTravel();
            float dt = now - m_LastTime;
            if (m_HavePos && dt > 0.01f && dt < 2f && (p - m_LastPos).sqrMagnitude < 200f * 200f) m_Vel = Vector3.Lerp(m_Vel, (p - m_LastPos) / dt, 0.5f);
            else m_Vel = Vector3.zero;
            m_LastPos = p; m_LastTime = now; m_HavePos = true;

            var map = MapRuntime.Instance;
            float height = map != null ? p.y - map.GroundHeight(p) : 0f;
            if (map != null && height < -40f) RescueFall(map, p);

            var prof = PerformanceProfile.Current;
            var s = new StreamingPlanner.Settings
            {
                cellSize = cellSize, loadRadius = loadRadius, unloadRadius = unloadRadius,
                lookAhead = prof.streamLookAheadSeconds, maxLookAhead = prof.streamMaxLookAhead, minDwell = prof.streamMinDwell,
                maxLoaded = PerfState.Mobile ? prof.maxLoadedCells[(int)DevicePerformanceDetector.Tier] : 0,
            };
            s = GameOptimizationManager.Streaming(s);   // haritanın kendi değerleri
            // uçakta ve yüksekten düşerken yarıçap küçülür: hızla geçilen hücreler boşuna yüklenip boşaltılmasın (yalnız mobil)
            if (PerfState.Mobile || Travel == TravelMode.Arac) s = StreamingPlanner.ForMode(s, Travel, Mathf.Max(0f, height));

            for (int i = 0; i < m_Plan.Length; i++) m_Plan[i].state = cells[i].state;
            var r = StreamingPlanner.Decide(m_Plan, m_Plan.Length, p.x, p.z, m_Vel.x, m_Vel.z, now, s, maxConcurrentOps);
            LoadedCount = r.loaded;

            // alttaki hücre hazır değil ve oyuncu yerde ya da yere yakın: yükleme hızlansın (kısa takılma, boş zemine inmekten iyidir)
            bool urgent = !r.underReady && (Travel != TravelMode.Ucakta) && height < 150f;
            if (PerfState.Mobile || urgent || Application.backgroundLoadingPriority != m_DefaultPriority)
            {
                var want = urgent ? ThreadPriority.Normal : PerfState.Mobile ? ThreadPriority.Low : m_DefaultPriority;
                if (Application.backgroundLoadingPriority != want) Application.backgroundLoadingPriority = want;
            }

            if (r.load >= 0) StartCoroutine(Load(r.load, urgent));
            else if (r.unload >= 0) StartCoroutine(Unload(r.unload));
        }

        IEnumerator Load(int index, bool urgent)
        {
            var c = cells[index];
            c.state = 1; m_Ops++; m_OpStart = Time.unscaledTime;
            var op = SceneManager.LoadSceneAsync(c.sceneName, LoadSceneMode.Additive);
            if (op == null) { Debug.LogError("[Harita] Hücre sahnesi derleme listesinde yok: " + c.sceneName); c.state = 0; c.sceneName = ""; m_Plan[index].hasScene = false; m_Ops--; yield break; }
            op.priority = urgent ? 10 : 0;   // düşük öncelik: oyunu takılmadan arka planda
            while (!op.isDone) yield return null;
            m_Ops--;
            Loaded(index);
        }

        void Loaded(int index)
        {
            var c = cells[index];
            c.state = 2; m_Plan[index].since = Time.unscaledTime;
            if (c.farView) c.farView.SetActive(false);
            if (target != null && DistToCell(c, target.position) <= 0f) StartCoroutine(ClearPlayer());
        }

        IEnumerator Unload(int index)
        {
            var c = cells[index];
            c.state = 3; m_Ops++; m_OpStart = Time.unscaledTime;
            if (c.farView) c.farView.SetActive(true);
            var op = SceneManager.UnloadSceneAsync(c.sceneName);
            if (op != null) while (!op.isDone) yield return null;
            c.state = 0; m_Plan[index].since = Time.unscaledTime; m_Ops--;
            if (PerfState.Mobile)
            {
                // kullanılmayan varlıkları bırakmak ana iş parçacığını durdurur: çatışma ortasında değil, bellek yöneticisinin seçtiği sakin anda
                if (MemoryOptimizationManager.Instance != null) MemoryOptimizationManager.Instance.CellUnloaded();
            }
            else if (unloadUnusedAssets && ++m_UnloadsSinceGC >= 3)
            {
                m_UnloadsSinceGC = 0;
                yield return Resources.UnloadUnusedAssets();
            }
        }

        // ------------------------------------------------------------ zemin güvenliği
        static readonly Collider[] s_Overlap = new Collider[4];

        /// <summary>Hücre oyuncunun üstüne açıldıysa ve oyuncu bir duvarın/çatının içinde kaldıysa en üst yüzeye çıkarılır.</summary>
        IEnumerator ClearPlayer()
        {
            yield return new WaitForFixedUpdate();   // yeni çarpıştırıcılar fizik sahnesine girsin
            if (m_Motor == null || m_Motor.transform != target || m_Motor.Mode != MoveMode.Normal) yield break;
            Vector3 p = target.position;
            int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * 0.6f, p + Vector3.up * 1.4f, 0.12f, s_Overlap, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
            if (n == 0) yield break;
            if (Physics.Raycast(p + Vector3.up * 150f, Vector3.down, out var hit, 160f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                m_Motor.Teleport(hit.point + Vector3.up * 0.1f, target.eulerAngles.y);
        }

        /// <summary>Oyuncu bir hata yüzünden arazinin çok altına düştüyse (haritada yer altı bölümü yoktur) araziye geri konur.</summary>
        void RescueFall(MapRuntime map, Vector3 p)
        {
            if (map.terrain == null || m_Motor == null || m_Motor.transform != target) return;
            if (m_Motor.Mode != MoveMode.Normal && m_Motor.Mode != MoveMode.Freefall) return;
            p.y = map.GroundHeight(p) + 0.5f;
            m_Motor.Teleport(p, target.eulerAngles.y);
            m_HavePos = false;
        }

        /// <summary>Bir noktanın hücresi yüklü mü (oyuncuyu/botu yere indirmeden önce).</summary>
        public bool IsReady(Vector3 p)
        {
            var k = new Vector2Int(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.z / cellSize));
            return !m_Map.TryGetValue(k, out var c) || string.IsNullOrEmpty(c.sceneName) || c.state == 2;
        }

        /// <summary>Doğma/iniş noktası çevresini hemen yükle (maç açılırken): yüksek öncelik, normal akış bitene kadar bekler.</summary>
        public IEnumerator PreloadAround(Vector3 p, float radius)
        {
            m_Preloading = true;
            Application.backgroundLoadingPriority = ThreadPriority.High;
            var ops = new List<AsyncOperation>();
            for (int i = 0; i < cells.Count; i++)
            {
                var c = cells[i];
                if (!m_Plan[i].hasScene || c.state != 0 || DistToCell(c, p) > radius) continue;
                var op = SceneManager.LoadSceneAsync(c.sceneName, LoadSceneMode.Additive);
                if (op == null) continue;
                c.state = 1;
                ops.Add(op);
                StartCoroutine(Finish(i, op));
            }
            foreach (var op in ops) while (!op.isDone) yield return null;
            Application.backgroundLoadingPriority = m_DefaultPriority;
            m_Preloading = false;
        }

        IEnumerator Finish(int index, AsyncOperation op)
        {
            while (!op.isDone) yield return null;
            Loaded(index);
        }
    }
}
