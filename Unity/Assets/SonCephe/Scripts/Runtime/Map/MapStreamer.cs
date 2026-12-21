using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Map
{
    /// <summary>
    /// Harita hücrelerinin (256 m) dinamik yüklenmesi. Her hücre ayrı bir sahnedir (binalar, proplar, kapılar, yağma noktaları).
    /// Yakındaki hücreler eklemeli (additive) yüklenir, uzaktakiler boşaltılır; boşaltılan hücrelerin yerinde
    /// birleştirilmiş düşük detaylı "uzak görünüm" modeli gösterilir. Böylece haritanın tamamı aynı anda belleğe alınmaz.
    /// Arazi, yollar, köprüler ve nehir ana sahnede her zaman yüklüdür.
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
        public bool unloadUnusedAssets = true;

        readonly Dictionary<Vector2Int, Cell> m_Map = new Dictionary<Vector2Int, Cell>();
        int m_Ops;
        float m_Next;
        int m_UnloadsSinceGC;

        public int LoadedCount { get; private set; }

        void Awake()
        {
            Instance = this;
            foreach (var c in cells) m_Map[c.coord] = c;
            // Editörde hücre sahneleri elle açıksa durumlarını işaretle
            foreach (var c in cells)
            {
                if (string.IsNullOrEmpty(c.sceneName)) continue;
                var s = SceneManager.GetSceneByName(c.sceneName);
                if (s.IsValid() && s.isLoaded) { c.state = 2; if (c.farView) c.farView.SetActive(false); }
            }
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        Vector3 Focus()
        {
            if (target != null) return target.position;
            var cam = Camera.main;
            return cam != null ? cam.transform.position : Vector3.zero;
        }

        float DistToCell(Cell c, Vector3 p)
        {
            float x0 = c.coord.x * cellSize, z0 = c.coord.y * cellSize;
            float dx = Mathf.Max(0f, Mathf.Max(x0 - p.x, p.x - (x0 + cellSize)));
            float dz = Mathf.Max(0f, Mathf.Max(z0 - p.z, p.z - (z0 + cellSize)));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        void Update()
        {
            if (Time.unscaledTime < m_Next) return;
            m_Next = Time.unscaledTime + checkInterval;
            Vector3 p = Focus();
            // önce en yakın yüklenecek hücre
            Cell bestLoad = null; float bestD = float.MaxValue;
            Cell worstUnload = null; float worstD = 0f;
            int loaded = 0;
            foreach (var c in cells)
            {
                if (string.IsNullOrEmpty(c.sceneName)) continue;
                float d = DistToCell(c, p);
                if (c.state == 2) loaded++;
                if (c.state == 0 && d < loadRadius && d < bestD) { bestD = d; bestLoad = c; }
                if (c.state == 2 && d > unloadRadius && d > worstD) { worstD = d; worstUnload = c; }
            }
            LoadedCount = loaded;
            if (m_Ops >= maxConcurrentOps) return;
            if (bestLoad != null) StartCoroutine(Load(bestLoad));
            else if (worstUnload != null) StartCoroutine(Unload(worstUnload));
        }

        IEnumerator Load(Cell c)
        {
            c.state = 1; m_Ops++;
            var op = SceneManager.LoadSceneAsync(c.sceneName, LoadSceneMode.Additive);
            if (op == null) { Debug.LogError("[Harita] Hücre sahnesi derleme listesinde yok: " + c.sceneName); c.state = 0; m_Ops--; yield break; }
            op.priority = 0;   // düşük öncelik: oyunu takılmadan arka planda
            while (!op.isDone) yield return null;
            c.state = 2; m_Ops--;
            if (c.farView) c.farView.SetActive(false);
        }

        IEnumerator Unload(Cell c)
        {
            c.state = 3; m_Ops++;
            if (c.farView) c.farView.SetActive(true);
            var op = SceneManager.UnloadSceneAsync(c.sceneName);
            if (op != null) while (!op.isDone) yield return null;
            c.state = 0; m_Ops--;
            if (unloadUnusedAssets && ++m_UnloadsSinceGC >= 3)
            {
                m_UnloadsSinceGC = 0;
                yield return Resources.UnloadUnusedAssets();
            }
        }

        /// <summary>Bir noktanın hücresi yüklü mü (oyuncuyu/botu yere indirmeden önce).</summary>
        public bool IsReady(Vector3 p)
        {
            var k = new Vector2Int(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.z / cellSize));
            return !m_Map.TryGetValue(k, out var c) || string.IsNullOrEmpty(c.sceneName) || c.state == 2;
        }

        /// <summary>Doğma/iniş noktası çevresini hemen yükle (yükleme ekranı sırasında).</summary>
        public IEnumerator PreloadAround(Vector3 p, float radius)
        {
            var ops = new List<AsyncOperation>();
            foreach (var c in cells)
            {
                if (string.IsNullOrEmpty(c.sceneName) || c.state != 0 || DistToCell(c, p) > radius) continue;
                c.state = 1;
                var op = SceneManager.LoadSceneAsync(c.sceneName, LoadSceneMode.Additive);
                if (op == null) { c.state = 0; continue; }
                ops.Add(op);
                StartCoroutine(Finish(c, op));
            }
            foreach (var op in ops) while (!op.isDone) yield return null;
        }

        IEnumerator Finish(Cell c, AsyncOperation op)
        {
            while (!op.isDone) yield return null;
            c.state = 2;
            if (c.farView) c.farView.SetActive(false);
        }
    }
}
