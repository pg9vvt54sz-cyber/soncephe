// Motorsuz sınama için UnityEngine'in küçük, yönetilen taklidi: yalnız LobiTutus/TutusVeri'nin kullandığı kadarı. Unity projesine girmez.
using System; using System.Collections.Generic;
namespace UnityEngine
{
    public class Object { public string name = ""; public static void DestroyImmediate(Object o, bool b) { } public static implicit operator bool(Object o) => o is object; }
    public enum RuntimeInitializeLoadType { SubsystemRegistration }
    [AttributeUsage(AttributeTargets.Method)] public sealed class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public static class Mathf
    {
        public const float PI = 3.14159274f, Rad2Deg = 57.29578f, Deg2Rad = .0174532924f;
        public static float PingPong(float t, float l) { t -= Mathf.Floor(t / (2 * l)) * 2 * l; return l - Mathf.Abs(t - l); }
        public static float Sin(float a) => (float)Math.Sin(a); public static float Cos(float a) => (float)Math.Cos(a); public static float Tan(float a) => (float)Math.Tan(a); public static float Atan2(float a, float b) => (float)Math.Atan2(a, b); public static float Asin(float a) => (float)Math.Asin(a); public static float Acos(float a) => (float)Math.Acos(a);
        public static float Exp(float a) => (float)Math.Exp(a); public static float Sqrt(float a) => (float)Math.Sqrt(a); public static float Abs(float a) => Math.Abs(a); public static float Pow(float a, float b) => (float)Math.Pow(a, b); public static float Max(float a, float b) => a > b ? a : b; public static float Min(float a, float b) => a < b ? a : b; public static float Sign(float a) => a >= 0 ? 1 : -1;
        public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v; public static float Clamp01(float v) => Clamp(v, 0, 1); public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v; public static float Floor(float a) => (float)Math.Floor(a);
        public static float MoveTowards(float a, float b, float d) => Math.Abs(b - a) <= d ? b : a + Math.Sign(b - a) * d; public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); return a + (b - a) * t * t * (3 - 2 * t); } public static float InverseLerp(float a, float b, float v) => Clamp01((v - a) / (b - a));
    }
    public struct Vector2 { public static Vector2 zero => default; public static Vector2 up => new Vector2(0, 1); public static Vector2 down => new Vector2(0, -1); public static Vector2 right => new Vector2(1, 0); public static Vector2 left => new Vector2(-1, 0); public float x, y; public Vector2(float a, float b) { x = a; y = b; } }
    public struct Vector4 { public float x, y, z, w; }
    public struct Color { public float r, g, b, a; public Color(float x, float y, float z) { r = x; g = y; b = z; a = 1; } public static Color white => new Color(1, 1, 1); }
    public struct Matrix4x4 { public float m01, m02, m03, m10, m20, m30; }
    public struct Vector3
    { public static Vector3 ClampMagnitude(Vector3 v, float e) { float m = v.magnitude; return m > e ? v * (e / m) : v; }
        public float x, y, z; public Vector3(float a, float b, float c = 0) { x = a; y = b; z = c; }
        public static Vector3 one => new Vector3(1, 1, 1); public static Vector3 Scale(Vector3 a, Vector3 b) => new Vector3(a.x * b.x, a.y * b.y, a.z * b.z); public static Vector3 ProjectOnPlane(Vector3 v, Vector3 n) => v - n * (Dot(v, n) / Mathf.Max(1e-12f, n.sqrMagnitude));
        public static Vector3 RotateTowards(Vector3 a, Vector3 b, float r, float m) { float c = Mathf.Acos(Mathf.Clamp(Dot(a.normalized, b.normalized), -1, 1)); if (c < 1e-5f) return a; return Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(a, b), Mathf.Min(1, r / c)) * a; }
        public static Vector3 zero => default; public static Vector3 up => new Vector3(0, 1, 0); public static Vector3 right => new Vector3(1, 0, 0); public static Vector3 forward => new Vector3(0, 0, 1); public static Vector3 down => new Vector3(0, -1, 0); public void Normalize() { this = normalized; } public static Vector3 Slerp(Vector3 a, Vector3 b, float t) => Lerp(a, b, t).normalized;
        public float sqrMagnitude => x * x + y * y + z * z; public float magnitude => Mathf.Sqrt(sqrMagnitude); public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); public static Vector3 operator -(Vector3 a) => new Vector3(-a.x, -a.y, -a.z); public static Vector3 operator *(Vector3 a, float k) => new Vector3(a.x * k, a.y * k, a.z * k); public static Vector3 operator *(float k, Vector3 a) => a * k; public static Vector3 operator /(Vector3 a, float k) => a * (1 / k);
        public static bool operator ==(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1e-10f; public static bool operator !=(Vector3 a, Vector3 b) => !(a == b); public override bool Equals(object o) => o is Vector3 v && v == this; public override int GetHashCode() => 0;
        public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z; public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude; public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * Mathf.Clamp01(t);
        public static float SignedAngle(Vector3 a, Vector3 b, Vector3 e) { float c = Mathf.Acos(Mathf.Clamp(Dot(a.normalized, b.normalized), -1, 1)) * Mathf.Rad2Deg; return Dot(e, Cross(a, b)) < 0 ? -c : c; }
    }
    public struct Quaternion
    {
        public float x, y, z, w; public Quaternion(float a, float b, float c, float d) { x = a; y = b; z = c; w = d; } public static Quaternion identity => new Quaternion(0, 0, 0, 1);
        public static Quaternion AngleAxis(float d, Vector3 e) { e = e.normalized; float h = d * Mathf.Deg2Rad / 2, s = Mathf.Sin(h); return new Quaternion(e.x * s, e.y * s, e.z * s, Mathf.Cos(h)); }
        public static Quaternion Euler(float a, float b, float c) => AngleAxis(b, Vector3.up) * AngleAxis(a, Vector3.right) * AngleAxis(c, Vector3.forward);
        public static Quaternion FromToRotation(Vector3 a, Vector3 b) { a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b); if (d > .999999f) return identity; if (d < -.999999f) { var e = Vector3.Cross(Vector3.right, a); if (e.sqrMagnitude < 1e-6f) e = Vector3.Cross(Vector3.up, a); return AngleAxis(180, e); } var c = Vector3.Cross(a, b); var q = new Quaternion(c.x, c.y, c.z, 1 + d); float n = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / n, q.y / n, q.z / n, q.w / n); }
        /// <summary>z ekseni f'ye, y ekseni u'ya en yakın.</summary>
        public static Quaternion LookRotation(Vector3 f, Vector3 u) { var z = f.normalized; var q = FromToRotation(Vector3.forward, z); var y = q * Vector3.up; var h = u - z * Vector3.Dot(u, z); if (h.sqrMagnitude < 1e-10f) return q; h = h.normalized; float a = Mathf.Atan2(Vector3.Dot(Vector3.Cross(y, h), z), Vector3.Dot(y, h)); return AngleAxis(a * Mathf.Rad2Deg, z) * q; }
        public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);
        public static Quaternion operator *(Quaternion a, Quaternion b) => new Quaternion(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z, a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public static Vector3 operator *(Quaternion q, Vector3 v) { var u = new Vector3(q.x, q.y, q.z); var t = 2 * Vector3.Cross(u, v); return v + q.w * t + Vector3.Cross(u, t); }
        public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { t = Mathf.Clamp01(t); float d = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w; if (d < 0) { b = new Quaternion(-b.x, -b.y, -b.z, -b.w); d = -d; } float p, q; if (d > .9995f) { p = 1 - t; q = t; } else { float o = Mathf.Acos(d), s = Mathf.Sin(o); p = Mathf.Sin((1 - t) * o) / s; q = Mathf.Sin(t * o) / s; } var r = new Quaternion(a.x * p + b.x * q, a.y * p + b.y * q, a.z * p + b.z * q, a.w * p + b.w * q); float n = Mathf.Sqrt(r.x * r.x + r.y * r.y + r.z * r.z + r.w * r.w); return new Quaternion(r.x / n, r.y / n, r.z / n, r.w / n); }
    }
    public struct Bounds { public Vector3 center, size; public Bounds(Vector3 c, Vector3 s) { center = c; size = s; } public Vector3 extents => size * .5f; public Vector3 min => center - size * .5f; public Vector3 max => center + size * .5f; }
    /// <summary>Ölçeksiz dönüşüm ağacı.</summary>
    public class Transform : Object
    {
        public float olcek = 1; public Vector3 localScale = new Vector3(1, 1, 1); public Vector3 TransformPoint(Vector3 p) => position + rotation * (p * (olcek * Olc)); public T[] GetComponentsInChildren<T>(bool b) => Array.Empty<T>(); public void SetPositionAndRotation(Vector3 p, Quaternion q) { position = p; rotation = q; }
        public Transform parent; public Transform Find(string a) { foreach (var c in cocuk) if (c.name == a) return c; return null; } public readonly List<Transform> cocuk = new List<Transform>(); public Vector3 localPosition; public Quaternion localRotation = Quaternion.identity; public float Olc => parent != null ? parent.Olc * localScale.y : localScale.y; public Vector3 lossyScale => new Vector3(Olc, Olc, Olc); public int childCount => 0; public Transform GetChild(int i) => null;
        public Quaternion rotation { get => parent != null ? parent.rotation * localRotation : localRotation; set => localRotation = parent != null ? Quaternion.Inverse(parent.rotation) * value : value; }
        public Vector3 position { get => parent != null ? parent.position + parent.rotation * (localPosition * parent.Olc) : localPosition; set => localPosition = parent != null ? Quaternion.Inverse(parent.rotation) * (value - parent.position) * (1f / parent.Olc) : value; }
        public Vector3 forward => rotation * Vector3.forward; public Vector3 up => rotation * Vector3.up; public Vector3 right => rotation * Vector3.right;
    }
    public class TextAsset : Object { public string text; }
}
namespace SonCephe.Web
{
    using UnityEngine; using System.Threading.Tasks;
    public static class Icerik { public static string Kok; public static Task<T> Al<T>(string ad) where T : class => Task.FromResult(new TextAsset { text = System.IO.File.ReadAllText(Kok + "/" + ad + ".json") } as T); public static void Birak<T>(string ad) { } }
}
namespace SonCephe.Web.Karakter { using UnityEngine; public class KarakterGorunum { public string Karakter = ""; public Transform Kok; public Func<string, Transform> Bul; public Transform Kemik(string a) => Bul(a); } }
