using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.World;
using UnityEngine;

namespace SonCephe.AI
{
    /// <summary>
    /// Terörist botları haritaya dağıtır (varsayılan 50). Devriye noktaları MapInfoAsset.botPatrol; zorluk karışımı ve
    /// füze çağırabilen botlar (varsayılan %12). Botlar maç başında oyuncunun atlama noktalarından bağımsız olarak yerdedir.
    /// </summary>
    public class BotDirector : MonoBehaviour
    {
        public GameObject botPrefab;
        public MapInfoAsset mapInfo;
        [Range(0, 80)] public int botCount = 50;
        [Range(0f, 1f)] public float missileShare = 0.12f;
        [Tooltip("Kolay / Orta / Zor oranları")] public Vector3 difficultyMix = new Vector3(0.35f, 0.45f, 0.2f);
        public int seed;
        [Tooltip("Harita yokken (test sahnesi) merkez ve yarıçap")] public Vector3 fallbackCenter;
        public float fallbackRadius = 30f;
        public bool spawnOnStart = true;

        public readonly List<BotBrain> Bots = new List<BotBrain>();
        public int AliveCount { get { int n = 0; foreach (var b in Bots) if (b != null && b.health != null && b.health.IsAlive) n++; return n; } }

        void Start() { if (spawnOnStart) StartCoroutine(SpawnRoutine(2)); }   // 50 bot tek karede oluşturulup uzun donma yapmasın

        /// <summary>Zorluk seçimi (saf: testlerde kullanılır). r 0..1.</summary>
        public static BotDifficulty PickDifficulty(Vector3 mix, float r)
        {
            float sum = Mathf.Max(0.0001f, mix.x + mix.y + mix.z);
            r *= sum;
            if (r < mix.x) return BotDifficulty.Kolay;
            if (r < mix.x + mix.y) return BotDifficulty.Orta;
            return BotDifficulty.Zor;
        }

        /// <summary>Hepsini hemen yerleştirir.</summary>
        public void SpawnAll() { var r = SpawnRoutine(int.MaxValue); while (r.MoveNext()) { } }

        System.Collections.IEnumerator SpawnRoutine(int perFrame)
        {
            if (botPrefab == null) { Debug.LogWarning("[SonCephe] Bot prefabı atanmadı."); yield break; }
            var rng = new System.Random(seed != 0 ? seed : System.Environment.TickCount);
            var points = new List<Vector3>();
            if (mapInfo != null && mapInfo.botPatrol.Count > 0) points.AddRange(mapInfo.botPatrol);
            else for (int i = 0; i < 8; i++) points.Add(fallbackCenter + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * fallbackRadius);

            for (int i = 0; i < botCount; i++)
            {
                Vector3 p = points[rng.Next(points.Count)];
                Vector3 pos = AIMover.RandomPointNear(p, mapInfo != null ? 25f : 6f);
                var go = Instantiate(botPrefab, pos, Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f), transform);
                go.name = "Terorist_" + (i + 1);
                var b = go.GetComponent<BotBrain>();
                if (b == null) continue;
                b.home = pos;
                b.ApplyDifficulty(PickDifficulty(difficultyMix, (float)rng.NextDouble()));
                b.canCallMissile = rng.NextDouble() < missileShare;
                Bots.Add(b);
                if ((i + 1) % perFrame == 0) yield return null;
            }
            Debug.Log("[SonCephe] " + Bots.Count + " terörist bot yerleştirildi.");
        }
    }

    /// <summary>
    /// Gece zombileri: belirli bölgelerde (MapInfoAsset.zombieZones) sürüler halinde doğar; geceleri hedef sayı artar,
    /// sabah azalır ve oyuncudan uzak olanlar çekilir. Nesne havuzu kullanır (Instantiate/Destroy yok).
    /// </summary>
    public class ZombieSpawner : MonoBehaviour
    {
        public GameObject zombiePrefab;
        public MapInfoAsset mapInfo;
        public int maxNight = 60;
        public int maxDay = 6;
        public Vector2Int hordeSize = new Vector2Int(3, 7);
        [Tooltip("Yavaş / koşan / güçlü oranları")] public Vector3 typeMix = new Vector3(0.6f, 0.3f, 0.1f);
        public float spawnInterval = 6f;
        public float minPlayerDistance = 35f, maxPlayerDistance = 160f;
        public Vector3 fallbackCenter;

        readonly Stack<ZombieAI> m_Pool = new Stack<ZombieAI>();
        readonly List<ZombieAI> m_Active = new List<ZombieAI>();
        float m_Timer;

        public int ActiveCount => m_Active.Count;

        /// <summary>Gecenin karanlığına göre hedef zombi sayısı (saf).</summary>
        public static int TargetCount(float darkness01, int maxDay, int maxNight) => Mathf.RoundToInt(Mathf.Lerp(maxDay, maxNight, Mathf.SmoothStep(0f, 1f, darkness01)));

        public static ZombieType PickType(Vector3 mix, float r)
        {
            float sum = Mathf.Max(0.0001f, mix.x + mix.y + mix.z);
            r *= sum;
            return r < mix.x ? ZombieType.Yavas : r < mix.x + mix.y ? ZombieType.Kosan : ZombieType.Guclu;
        }

        int m_HordeLeft; Vector3 m_HordeCenter; ZombieAI m_HordeLeader;

        void Update()
        {
            if (m_HordeLeft > 0) SpawnNext();
            m_Timer -= Time.deltaTime;
            if (m_Timer > 0f || zombiePrefab == null) return;
            m_Timer = spawnInterval;
            float dark = DayNightCycle.Instance != null ? DayNightCycle.Instance.Darkness : 0f;
            int target = TargetCount(dark, maxDay, maxNight);
            Vector3 viewer = AILod.ViewerPosition();

            // sabah: fazlalar ve uzaktakiler çekilir (oyuncunun görmediği yerde)
            if (m_Active.Count > target)
                for (int i = m_Active.Count - 1; i >= 0 && m_Active.Count > target; i--)
                {
                    var z = m_Active[i];
                    if (z == null) { m_Active.RemoveAt(i); continue; }
                    if ((z.transform.position - viewer).sqrMagnitude > minPlayerDistance * minPlayerDistance && z.Target == null)
                    { z.gameObject.SetActive(false); Return(z); }
                }
            if (m_Active.Count >= target) return;

            // yeni sürü: oyuncuya göre uygun uzaklıktaki bir zombi bölgesinde
            if (!PickSpawnPoint(viewer, out Vector3 center)) return;
            int n = Mathf.Min(target - m_Active.Count, Random.Range(hordeSize.x, hordeSize.y + 1));
            m_HordeLeft = n; m_HordeCenter = center; m_HordeLeader = null;
        }

        /// <summary>Sürü karede bir zombi olarak doğar: havuz boşken yedi karakter birden oluşturmak takılma yapıyordu.</summary>
        void SpawnNext()
        {
            m_HordeLeft--;
            var z = Get();
            if (z == null) { m_HordeLeft = 0; return; }
            z.Spawn(PickType(typeMix, Random.value), AIMover.RandomPointNear(m_HordeCenter, 6f), m_HordeLeader);
            if (m_HordeLeader == null) m_HordeLeader = z;
            m_Active.Add(z);
        }

        bool PickSpawnPoint(Vector3 viewer, out Vector3 p)
        {
            p = fallbackCenter;
            if (mapInfo == null || mapInfo.zombieZones.Count == 0) return Vector3.Distance(viewer, p) > 10f || viewer == Vector3.zero;
            for (int tries = 0; tries < 8; tries++)
            {
                var zone = mapInfo.zombieZones[Random.Range(0, mapInfo.zombieZones.Count)];
                Vector2 r = Random.insideUnitCircle * zone.radius;
                Vector3 c = zone.center + new Vector3(r.x, 0f, r.y);
                float d = Vector3.Distance(new Vector3(c.x, 0f, c.z), new Vector3(viewer.x, 0f, viewer.z));
                if (d < minPlayerDistance || d > maxPlayerDistance) continue;
                p = c; return true;
            }
            return false;
        }

        ZombieAI Get()
        {
            while (m_Pool.Count > 0) { var z = m_Pool.Pop(); if (z != null) return z; }
            var go = Instantiate(zombiePrefab, transform);
            go.SetActive(false);
            var ai = go.GetComponent<ZombieAI>();
            if (ai != null) ai.Returned = Return;
            return ai;
        }

        void Return(ZombieAI z)
        {
            m_Active.Remove(z);
            if (!m_Pool.Contains(z)) m_Pool.Push(z);
        }
    }
}
