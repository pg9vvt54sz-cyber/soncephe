using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Harita bilgisi (editörde _harita_duzeni.json'dan üretilir): boyut, mini/tam harita dokuları, bölgeler,
    /// bot devriye noktaları, zombi bölgeleri, araç doğma noktaları, yağma bölgeleri, helikopter pisti.
    /// Oynanış sistemleri (botlar, zombiler, araçlar, yağma, HUD haritası) bu varlığı okur.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Harita Bilgisi")]
    public class MapInfoAsset : ScriptableObject
    {
        [Serializable] public class Zone { public string name; public string label; public Rect rect; public int lootQuality = 1; }
        [Serializable] public class ZombieZone { public string name; public Vector3 center; public float radius; }
        [Serializable] public class VehicleSpawn { public string type; public Vector3 position; public float yaw; }

        public float worldSize = 2048f;
        public float groundHeight = 20f;
        public float waterLevel = 15f;
        public int cellSize = 256;
        public Texture2D mapTexture;          // 1 px = 1 m, üst = kuzey
        public Texture2D mapTextureLabeled;
        public List<Zone> zones = new List<Zone>();
        public List<Vector3> botPatrol = new List<Vector3>();
        public List<ZombieZone> zombieZones = new List<ZombieZone>();
        public List<VehicleSpawn> vehicleSpawns = new List<VehicleSpawn>();
        public Vector3 helipad;
        public List<Vector2> riverCenter = new List<Vector2>();
        public float riverWidth = 46f;

        /// <summary>Dünya konumu → harita dokusu UV (0..1, sol alt = güneybatı).</summary>
        public Vector2 WorldToUV(Vector3 p) => new Vector2(p.x / worldSize, p.z / worldSize);
        public Vector3 UVToWorld(Vector2 uv, float y = 0f) => new Vector3(uv.x * worldSize, y, uv.y * worldSize);

        public Zone ZoneAt(Vector3 p)
        {
            var q = new Vector2(p.x, p.z);
            foreach (var z in zones) if (z.rect.Contains(q)) return z;
            return null;
        }

        /// <summary>Nehir merkez çizgisine yatay uzaklık (su içinde mi kontrolü için).</summary>
        public float RiverDistance(Vector3 p)
        {
            if (riverCenter.Count < 2) return float.MaxValue;
            for (int i = 0; i < riverCenter.Count - 1; i++)
            {
                var a = riverCenter[i]; var b = riverCenter[i + 1];
                if (p.x >= a.x && p.x <= b.x)
                {
                    float t = (p.x - a.x) / Mathf.Max(1e-3f, b.x - a.x);
                    return Mathf.Abs(p.z - Mathf.Lerp(a.y, b.y, t));
                }
            }
            return float.MaxValue;
        }
    }
}
