using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>Tırmanma türü. Onto: kutu, kaya, orta duvar. Wall: yüksek duvar. Vault: alçak ince engel ve pencere.</summary>
    public enum ClimbKind { Onto = 0, Wall = 1, Vault = 2 }

    /// <summary>
    /// Ali'nin üç tırmanma kaydında (SC_AliTirman.fbx) kökün yolu ve ellerin değdiği yerler. Yol kayıttan gelir, engelin
    /// yüksekliğine ve başlangıç uzaklığına uydurulur: eller kenarda, ayaklar yüzeyde kalır. Unity nesnesine bağlı değildir, testte çalışır.
    /// </summary>
    public static partial class AliClimbPath
    {
        public const float Fps = 30f, VaultMax = 1.3f, WallMin = 1.7f;

        /// <summary>Elin engelde durduğu kareler ve yeri. right: yüzün sağına (m), up: üst yüzden (m), depth: yüzden içeri (m).</summary>
        public readonly struct Contact
        {
            public readonly bool left; public readonly float from, to, right, up, depth;
            public Contact(bool left, float from, float to, float right, float up, float depth) { this.left = left; this.from = from; this.to = to; this.right = right; this.up = up; this.depth = depth; }
        }

        public sealed class Table
        {
            public readonly float top; public readonly float[] z, y; public readonly Contact[] contacts;
            public Table(float top, float[] z, float[] y, Contact[] contacts) { this.top = top; this.z = z; this.y = y; this.contacts = contacts; }
            public int Last => z.Length - 1;
            public static float At(float[] a, float f)
            {
                f = Mathf.Clamp(f, 0f, a.Length - 1); int i = Mathf.Min((int)f, a.Length - 2);
                return Mathf.Lerp(a[i], a[i + 1], f - i);
            }
        }

        public static Table Get(ClimbKind k) => k == ClimbKind.Vault ? Vault : k == ClimbKind.Wall ? Wall : Onto;

        /// <summary>Bir engel için hesaplanmış hareket. startZ/endZ: engelin yüzüne göre başlangıç ve bitiş (m, içeri +).</summary>
        public struct Plan
        {
            public ClimbKind kind;
            public float height, startZ, endZ, landY, firstFrame, lastFrame, duration;
            /// <summary>Engelin arkasında derin boşluk var: hareket havada biter, düşüşü fizik yapar.</summary>
            public bool drop;

            public float Frame(float t) => Mathf.Lerp(firstFrame, lastFrame, Mathf.Clamp01(t));
            /// <summary>Kaydın oynatılacak yeri (0..1).</summary>
            public float ClipTime(float t) => Frame(t) / Get(kind).Last;

            /// <summary>Kökün yeri: x = yüzden içeri uzaklık, y = başlangıç zemininden yükseklik.</summary>
            public Vector2 Root(float t)
            {
                var T = Get(kind); float f = Frame(t), k = Mathf.Clamp01(t);
                float z = Table.At(T.z, f) + (startZ - Table.At(T.z, firstFrame)) * (1f - Smooth(0f, 0.3f, k)) + (endZ - Table.At(T.z, lastFrame)) * Smooth(0.45f, 1f, k);
                float y = Table.At(T.y, f);
                if (kind == ClimbKind.Onto) { float y0 = Table.At(T.y, firstFrame); y = (y - y0) * height / (T.top - y0); }
                else if (kind == ClimbKind.Wall) y += (height - T.top) * Smooth(18f, 56f, f);
                else y += (height - T.top) * Smooth(13.5f, 20.5f, f) * (1f - Smooth(36f, 43f, f)) + (drop ? 0f : landY * Smooth(36f, 43f, f));
                return new Vector2(z, y);
            }

            /// <summary>Bu karede elin ağırlığı ve yeri (yüzün sağı, üst yüzden yükseklik, içeri).</summary>
            public float Hand(bool left, float t, out Vector3 local)
            {
                float f = Frame(t); local = default;
                foreach (var c in Get(kind).contacts)
                {
                    if (c.left != left) continue;
                    float a = Mathf.Max(c.from, firstFrame), w = Smooth(a - 1f, a + 3.5f, f) * (1f - Smooth(c.to - 1f, c.to + 3.5f, f));
                    if (w < 0.004f) continue;
                    local = new Vector3(c.right, c.up, c.depth); return w;
                }
                return 0f;
            }
        }

        public static Plan Make(ClimbKind kind, float height, float startZ, float endZ, float landY, bool drop)
        {
            var T = Get(kind); float a = 0f, b = T.Last, rate = 1.05f;
            if (kind == ClimbKind.Onto) { a = 17f; while (a > 0f && T.top - Table.At(T.y, a) < height) a -= 0.5f; }
            else if (kind == ClimbKind.Wall) { a = 17f; while (a > 0f && Table.At(T.z, a) > startZ + 0.02f) a -= 0.5f; rate = 1.5f; }
            else { a = 9f; while (a > 0f && Table.At(T.z, a) > startZ + 0.02f) a -= 0.5f; b = drop ? 40f : 46f; rate = 1.15f; }
            return new Plan { kind = kind, height = height, startZ = startZ, endZ = endZ, landY = landY, drop = drop, firstFrame = a, lastFrame = b, duration = (b - a) / (Fps * rate) };
        }

        static float Smooth(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
    }
}
