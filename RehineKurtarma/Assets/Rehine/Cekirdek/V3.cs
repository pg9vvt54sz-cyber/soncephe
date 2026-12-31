using System;

namespace Rehine
{
    /// <summary>Motordan bağımsız vektör: aynı kod telefonda ve sunucuda çalışır. x doğu, y yukarı, z kuzey.</summary>
    public struct V3
    {
        public float x, y, z;
        public V3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static V3 operator +(V3 a, V3 b) => new V3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static V3 operator -(V3 a, V3 b) => new V3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static V3 operator *(V3 a, float k) => new V3(a.x * k, a.y * k, a.z * k);
        public float Kare => x * x + y * y + z * z;
        public float Boy => (float)Math.Sqrt(x * x + y * y + z * z);
        public float YatayBoy => (float)Math.Sqrt(x * x + z * z);
        public V3 Birim { get { float b = Boy; return b < 1e-6f ? new V3(0, 0, 1) : this * (1f / b); } }
        public static float Nokta(V3 a, V3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static float Uzaklik(V3 a, V3 b) => (a - b).Boy;
        public static float YatayUzaklik(V3 a, V3 b) => (a - b).YatayBoy;
        public static V3 Ara(V3 a, V3 b, float t) => a + (b - a) * t;
        public override string ToString() => $"({x:0.00}, {y:0.00}, {z:0.00})";
    }

    public static class Mat
    {
        public const float PI = (float)Math.PI, DER = PI / 180f;
        public static float Kis(float v, float a, float b) => v < a ? a : v > b ? b : v;
        public static float Sin(float a) => (float)Math.Sin(a);
        public static float Cos(float a) => (float)Math.Cos(a);
        /// <summary>Derece farkı, -180..180.</summary>
        public static float AciFark(float a, float b) { float d = (b - a) % 360f; if (d > 180f) d -= 360f; if (d < -180f) d += 360f; return d; }
        public static float Yaklas(float v, float hedef, float adim) => Math.Abs(hedef - v) <= adim ? hedef : v + Math.Sign(hedef - v) * adim;
        public static float AciYaklas(float v, float hedef, float adim) { float d = AciFark(v, hedef); return Math.Abs(d) <= adim ? hedef : v + Math.Sign(d) * adim; }
        /// <summary>Derece: yaw 0 kuzey (+z), artınca doğuya döner; pitch yukarı artı.</summary>
        public static V3 Yon(float yaw, float pitch) { float c = Cos(pitch * DER); return new V3(Sin(yaw * DER) * c, Sin(pitch * DER), Cos(yaw * DER) * c); }
        public static float YawBul(V3 d) => (float)Math.Atan2(d.x, d.z) / DER;
        public static float PitchBul(V3 d) => (float)Math.Atan2(d.y, d.YatayBoy) / DER;
        /// <summary>Aynı tohumla telefonda ve sunucuda aynı sonucu veren 0..1 sayı.</summary>
        public static float Karma(uint a, uint b)
        {
            unchecked { uint h = a * 374761393u + b * 668265263u; h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; }
        }
    }
}
