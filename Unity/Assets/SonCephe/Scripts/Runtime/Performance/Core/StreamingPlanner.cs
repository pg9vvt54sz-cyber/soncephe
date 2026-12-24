using System;

namespace SonCephe.Performance
{
    /// <summary>İzlenen noktanın hareket türü: yükleme yarıçapını ve öngörüyü belirler.</summary>
    public enum TravelMode { Yaya = 0, Arac = 1, Ucakta = 2, Havada = 3 }

    /// <summary>
    /// Harita hücresi yükleme/boşaltma kararı (saf). Hücre, oyuncuya ya da hareket yönünde öngörülen yola yakınsa yüklenir.
    /// Yükleme ve boşaltma yarıçapları ayrıdır (histerezis); yeni yüklenen hücre en az minDwell saniye tutulur;
    /// aynı anda ağır yükleme ile boşaltma yapılmaz; yüklü hücre sayısı sınırlıdır (oyuncunun bulunduğu hücre her zaman öncelikli).
    /// </summary>
    public static class StreamingPlanner
    {
        public const int Empty = 0, Loading = 1, Loaded = 2, Unloading = 3;

        public struct Cell
        {
            public float x, z;        // sol-alt köşe (m)
            public bool hasScene;
            public int state;
            public float since;       // bu duruma geçtiği an (s)
        }

        [Serializable]
        public struct Settings
        {
            public float cellSize, loadRadius, unloadRadius;
            public float lookAhead;      // saniye
            public float maxLookAhead;   // metre
            public float minDwell;       // saniye
            public int maxLoaded;        // 0 = sınırsız
        }

        public struct Decision
        {
            public int load, unload;     // hücre dizini, yoksa -1
            public int loaded, busy;
            public bool underReady;      // oyuncunun altındaki hücre hazır mı
        }

        /// <summary>Hareket türüne göre yarıçap ve öngörü (metre / saniye). Uçakta inilecek yer belli değildir: yalnız yakın çevre tutulur.</summary>
        public static Settings ForMode(Settings s, TravelMode m, float height)
        {
            switch (m)
            {
                case TravelMode.Arac: s.lookAhead *= 1.6f; break;
                case TravelMode.Ucakta:
                    s.loadRadius = Math.Min(s.loadRadius, s.cellSize * 0.25f);
                    s.unloadRadius = Math.Min(s.unloadRadius, s.cellSize * 0.9f);
                    s.lookAhead = 0f;
                    break;
                case TravelMode.Havada:
                    // yere inene kadar kalan süre kadar ileriye bak; yüksekten düşerken önce inilecek yer
                    s.lookAhead = Clamp(height / 25f, 1.5f, 12f);
                    if (height > 250f) s.loadRadius = Math.Min(s.loadRadius, s.cellSize * 0.8f);
                    break;
            }
            return s;
        }

        /// <summary>Noktanın hücre dikdörtgenine uzaklığı (içindeyse 0).</summary>
        public static float Distance(in Cell c, float size, float px, float pz)
        {
            float dx = Math.Max(0f, Math.Max(c.x - px, px - (c.x + size)));
            float dz = Math.Max(0f, Math.Max(c.z - pz, pz - (c.z + size)));
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        public static void Predict(float px, float pz, float vx, float vz, in Settings s, out float fx, out float fz)
        {
            float sp = (float)Math.Sqrt(vx * vx + vz * vz);
            float d = Math.Min(s.maxLookAhead, sp * s.lookAhead);
            if (sp < 1.5f || d <= 0f) { fx = px; fz = pz; return; }
            fx = px + vx / sp * d; fz = pz + vz / sp * d;
        }

        public static Decision Decide(Cell[] cells, int n, float px, float pz, float vx, float vz, float now, in Settings s, int maxOps)
        {
            var r = new Decision { load = -1, unload = -1, underReady = true };
            Predict(px, pz, vx, vz, s, out float fx, out float fz);
            float mx = (px + fx) * 0.5f, mz = (pz + fz) * 0.5f;
            float bestScore = float.MaxValue, worstD = 0f, farLoadedD = -1f, bestD = 0f; int farLoaded = -1;
            for (int i = 0; i < n; i++)
            {
                if (!cells[i].hasScene) continue;
                ref Cell c = ref cells[i];
                float here = Distance(c, s.cellSize, px, pz);
                float ahead = Math.Min(Distance(c, s.cellSize, fx, fz), Distance(c, s.cellSize, mx, mz));
                float d = Math.Min(here, ahead);
                if (c.state == Loaded) r.loaded++;
                else if (c.state != Empty) r.busy++;
                if (here <= 0f) r.underReady = c.state == Loaded;

                if (c.state == Empty && d < s.loadRadius)
                {
                    // önce ayak altındaki, sonra yol üstündeki, sonra yakındaki
                    float score = here <= 0f ? -1000f : ahead * 0.6f + here * 0.4f;
                    if (score < bestScore) { bestScore = score; bestD = d; r.load = i; }
                }
                else if (c.state == Loaded)
                {
                    bool rested = now - c.since >= s.minDwell;
                    if (rested && d > s.unloadRadius && d > worstD) { worstD = d; r.unload = i; }
                    if (here > 0f && d > farLoadedD) { farLoadedD = d; farLoaded = i; }
                }
            }
            if (r.busy >= Math.Max(1, maxOps)) { r.load = -1; r.unload = -1; return r; }
            if (r.load >= 0)
            {
                r.unload = -1;
                if (s.maxLoaded > 0 && r.loaded + r.busy >= s.maxLoaded)
                {
                    // sınır dolu: yalnızca gerçekten daha yakın bir hücre için en uzaktaki yüklü hücre bırakılır; bu turda yükleme yok
                    if (farLoaded >= 0 && farLoadedD > bestD + s.cellSize * 0.25f) r.unload = farLoaded;
                    r.load = -1;
                }
            }
            return r;
        }

        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
    }
}
