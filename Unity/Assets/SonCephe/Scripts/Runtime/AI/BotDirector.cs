using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.World;
using UnityEngine;

namespace SonCephe.AI
{
    /// <summary>
    /// Düşman botları haritaya dağıtır (varsayılan 50). Devriye noktaları MapInfoAsset.botPatrol; zorluk karışımı ve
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
                go.name = "Dusman_" + (i + 1);
                var b = go.GetComponent<BotBrain>();
                if (b == null) continue;
                b.home = pos;
                b.ApplyDifficulty(PickDifficulty(difficultyMix, (float)rng.NextDouble()));
                b.canCallMissile = rng.NextDouble() < missileShare;
                Bots.Add(b);
                if ((i + 1) % perFrame == 0) yield return null;
            }
            Debug.Log("[SonCephe] " + Bots.Count + " düşman bot yerleştirildi.");
        }
    }
}
