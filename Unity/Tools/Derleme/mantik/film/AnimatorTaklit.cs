// Motorsuz film: Unity'nin Animator'ı (karışım ağaçları, geçişler, maskeli katmanlar) ve denetleyiciyi kuran Editor sınıflarının küçük taklidi. HareketKurulumu.cs ve HareketAnimator.cs olduğu gibi derlenir. Unity projesine girmez.
using System; using System.Collections.Generic; using System.Linq;
namespace UnityEngine
{
    public enum HideFlags { None, HideInHierarchy } public enum AnimatorControllerParameterType { Float } public enum QueryTriggerInteraction { Ignore }
    [AttributeUsage(AttributeTargets.Class)] public sealed class DisallowMultipleComponentAttribute : Attribute { } [AttributeUsage(AttributeTargets.Field)] public sealed class SerializeFieldAttribute : Attribute { } [AttributeUsage(AttributeTargets.Class)] public sealed class DefaultExecutionOrderAttribute : Attribute { public DefaultExecutionOrderAttribute(int i) { } }
    public class Component : Object { public Transform transform; } public class MonoBehaviour : Component { }
    public static class Time { public static float timeScale = 1f, deltaTime = 1 / 60f; } public static class Debug { public static void LogException(Exception e, object o = null) => Console.WriteLine(e); public static void LogWarning(object o) { } }
    public struct RaycastHit { public Vector3 point, normal; public float distance; }
    public static class Physics { public static Func<Vector3, Vector3, float, (bool, RaycastHit)> Isin; public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float uz, int maske, QueryTriggerInteraction q) { var r = Isin(o, d, uz); h = r.Item2; return r.Item1; } }
    public enum HumanBodyBones { Hips, Spine, Chest, UpperChest, Neck, Head, LeftUpperArm, LeftLowerArm, LeftHand, RightUpperArm, RightLowerArm, RightHand, LeftUpperLeg, LeftLowerLeg, LeftFoot, RightUpperLeg, RightLowerLeg, RightFoot, LeftShoulder, RightShoulder, LeftToes, RightToes, LeftThumbProximal, LeftThumbIntermediate, LeftThumbDistal, LeftIndexProximal, LeftIndexIntermediate, LeftIndexDistal, LeftMiddleProximal, LeftMiddleIntermediate, LeftMiddleDistal, LeftRingProximal, LeftRingIntermediate, LeftRingDistal, LeftPinkyProximal, LeftPinkyIntermediate, LeftPinkyDistal, RightThumbProximal, RightThumbIntermediate, RightThumbDistal, RightIndexProximal, RightIndexIntermediate, RightIndexDistal, RightMiddleProximal, RightMiddleIntermediate, RightMiddleDistal, RightRingProximal, RightRingIntermediate, RightRingDistal, RightPinkyProximal, RightPinkyIntermediate, RightPinkyDistal }
    public struct SkeletonBone { public string name; public Vector3 position, scale; public Quaternion rotation; } public sealed class Avatar { public struct Insan { public SkeletonBone[] skeleton; } public Insan humanDescription; }
    public class Motion : Object { } public sealed class AnimationClip : Motion { public bool humanMotion = true; public float length; public int n, of, aile; public bool hip, dongu; public bool[] var; public string dosya; }
    public class AnimatorControllerParameter { public string name; } public enum AvatarMaskBodyPart { Root, Body, Head, LeftLeg, RightLeg, LeftArm, RightArm, LeftFingers, RightFingers, LeftFootIK, RightFootIK, LeftHandIK, RightHandIK, LastBodyPart }
    public sealed class AvatarMask : Object { public readonly bool[] acik = new bool[13]; public void SetHumanoidBodyPartActive(AvatarMaskBodyPart p, bool v) => acik[(int)p] = v; }
    public struct Hash128 { public static string Compute(string s) => s.Length.ToString(); } public class RuntimeAnimatorController : Object { }
    public struct AnimatorStateInfo { public int shortNameHash; public bool loop; public float normalizedTime; }

    /// <summary>Poz: Ali iskeletinde yerel dönüşler (web ekseni) ve kalça yeri.</summary>
    public sealed class Poz { public Vector3 hip; public readonly Quaternion[] q; public Poz(int n) { q = new Quaternion[n]; } public void Al(Poz p) { hip = p.hip; Array.Copy(p.q, q, q.Length); } }
    public sealed class Animator : Component
    {
        public static Dictionary<int, string> Adlar = new Dictionary<int, string>(); public static int StringToHash(string s) { int h = 17; foreach (char c in s) h = h * 31 + c; Adlar[h] = s; return h; }
        public Avatar avatar; public bool isHuman = true, applyRootMotion; public float leftFeetBottomHeight; public RuntimeAnimatorController runtimeAnimatorController; public Dictionary<HumanBodyBones, Transform> kemikler = new Dictionary<HumanBodyBones, Transform>(); public Transform GetBoneTransform(HumanBodyBones b) => kemikler.TryGetValue(b, out var t) ? t : null;
        public UnityEditor.Animations.AnimatorController c; public float[] veri; public Poz bag; public int N; public bool[] ust; public readonly Dictionary<string, float> par = new Dictionary<string, float>();
        sealed class Oyna { public UnityEditor.Animations.AnimatorState s; public float t; } sealed class Kat { public Oyna a, b; public float gT, gS, w; public Poz donuk; public Poz p, p2; } Kat[] _k;
        public void Baslat() { _k = c.layers.Select((l, i) => new Kat { a = new Oyna { s = l.stateMachine.defaultState }, w = i == 0 ? 1 : 0, p = new Poz(N), p2 = new Poz(N) }).ToArray(); foreach (var p in c.parameters) par[p.name] = 0; }
        public void SetFloat(int h, float v) => par[Adlar[h]] = v; public void SetLayerWeight(int i, float w) => _k[i].w = w;
        UnityEditor.Animations.AnimatorState Bul(int k, int h) { string a = Adlar[h]; foreach (var s in c.layers[k].stateMachine.states) if (s.state.name == a) return s.state; throw new Exception("denetleyicide yok: " + a); }
        public void Play(int h, int k, float t) { var K = _k[k]; K.a = new Oyna { s = Bul(k, h), t = t }; K.b = null; K.donuk = null; }
        public void CrossFadeInFixedTime(int h, float sure, int k, float t)
        {
            var K = _k[k]; var s = Bul(k, h); if (sure <= 0) { Play(h, k, t); return; }
            if (K.b != null) { var d = new Poz(N); Hesap(K, d); K.donuk = d; } else K.donuk = null; // süren geçiş kesilirse Unity o anki pozdan başlar
            if (K.b != null) K.a = K.b; K.b = new Oyna { s = s, t = t }; K.gT = 0; K.gS = sure;
        }
        public AnimatorStateInfo GetCurrentAnimatorStateInfo(int k) { var o = _k[k].a; return new AnimatorStateInfo { shortNameHash = StringToHash(o.s.name), loop = Dongu(o.s.motion), normalizedTime = o.t }; }
        public string Durum(int k) => _k[k].b != null ? _k[k].a.s.name + ">" + _k[k].b.s.name + $" {_k[k].gT / _k[k].gS:0.0}" : _k[k].a.s.name; static bool Dongu(Motion m) => m is AnimationClip c ? c.dongu : m is UnityEditor.Animations.BlendTree;
        float Sure(Motion m) { if (m is AnimationClip c) return c.length; if (m is UnityEditor.Animations.BlendTree t) { var w = Pay(t); float s = 0; for (int i = 0; i < w.Length; i++) if (w[i] > 0) s += w[i] * Sure(t.children[i].motion); return s; } return 1; }
        public void Update(float dt)
        {
            foreach (var K in _k) { Ilerle(K.a, dt); if (K.b != null) { Ilerle(K.b, dt); if ((K.gT += dt) >= K.gS) { K.a = K.b; K.b = null; K.donuk = null; } } }
            var P = _k[0].p; Hesap(_k[0], P); for (int i = 1; i < _k.Length; i++) { var K = _k[i]; if (K.w <= 0 || K.a.s.motion == null && K.b == null) continue; Hesap(K, K.p); for (int j = 0; j < N; j++) if (ust[j]) P.q[j] = Kar(P.q[j], K.p.q[j], K.w); }
        }
        public Poz Son => _k[0].p;
        void Ilerle(Oyna o, float dt) { if (o.s.timeParameterActive) { o.t = par[o.s.timeParameter]; return; } o.t += dt * o.s.speed / Math.Max(.01f, Sure(o.s.motion)); }
        void Hesap(Kat K, Poz d) { Ornek(K.a.s.motion, K.a.t, d); if (K.b == null) return; if (K.donuk != null) d.Al(K.donuk); Ornek(K.b.s.motion, K.b.t, K.p2); float w = Mathf.Clamp01(K.gT / K.gS); d.hip = Vector3.Lerp(d.hip, K.p2.hip, w); for (int i = 0; i < N; i++) d.q[i] = Kar(d.q[i], K.p2.q[i], w); }
        static Quaternion Kar(Quaternion a, Quaternion b, float w) => Quaternion.Slerp(a, b, w);
        void Ornek(Motion m, float t, Poz d)
        {
            if (m == null) { d.Al(bag); return; }
            if (m is AnimationClip c) { Klip(c, t, d); return; } var T = (UnityEditor.Animations.BlendTree)m; var w = Pay(T); var top = new float[N][]; var h = Vector3.zero; for (int i = 0; i < N; i++) top[i] = new float[4]; var x = new Poz(N);
            for (int k = 0; k < w.Length; k++) { if (w[k] <= 0) continue; Ornek(T.children[k].motion, t, x); h += x.hip * w[k]; for (int i = 0; i < N; i++) { var q = x.q[i]; var o = top[i]; float s = o[0] * q.x + o[1] * q.y + o[2] * q.z + o[3] * q.w < 0 ? -w[k] : w[k]; o[0] += q.x * s; o[1] += q.y * s; o[2] += q.z * s; o[3] += q.w * s; } }
            d.hip = h; for (int i = 0; i < N; i++) { var o = top[i]; float n = Mathf.Sqrt(o[0] * o[0] + o[1] * o[1] + o[2] * o[2] + o[3] * o[3]); d.q[i] = new Quaternion(o[0] / n, o[1] / n, o[2] / n, o[3] / n); }
        }
        void Klip(AnimationClip c, float t, Poz d)
        {
            t = c.dongu ? t - Mathf.Floor(t) : Mathf.Clamp01(t); float f = t * (c.n - 1); int i = Math.Min((int)f, c.n - 1), j = Math.Min(i + 1, c.n - 1); f -= i; int A = c.of + i * (3 + N * 4), B = c.of + j * (3 + N * 4); var v = veri;
            d.hip = c.hip ? new Vector3(v[A] + (v[B] - v[A]) * f, v[A + 1] + (v[B + 1] - v[A + 1]) * f, v[A + 2] + (v[B + 2] - v[A + 2]) * f) : bag.hip; A += 3; B += 3; for (int k = 0; k < N; k++, A += 4, B += 4) d.q[k] = Quaternion.Slerp(new Quaternion(v[A], v[A + 1], v[A + 2], v[A + 3]), new Quaternion(v[B], v[B + 1], v[B + 2], v[B + 3]), f);
        }
        // Unity'nin karışım ağırlıkları: 1 boyutta doğrusal, 2 boyutta eğim bandı (Cartesian) ve yönlü (Directional)
        float[] Pay(UnityEditor.Animations.BlendTree T)
        {
            var C = T.children; int n = C.Length; var w = new float[n]; float x = par[T.blendParameter]; if (n == 1) { w[0] = 1; return w; }
            if (T.blendType == UnityEditor.Animations.BlendTreeType.Simple1D) { if (x <= C[0].threshold) { w[0] = 1; return w; } for (int i = 0; i + 1 < n; i++) if (x <= C[i + 1].threshold) { float f = (x - C[i].threshold) / (C[i + 1].threshold - C[i].threshold); w[i] = 1 - f; w[i + 1] = f; return w; } w[n - 1] = 1; return w; }
            float y = par[T.blendParameterY], top = 0; bool yon = T.blendType == UnityEditor.Animations.BlendTreeType.FreeformDirectional2D; float pm = Mathf.Sqrt(x * x + y * y);
            for (int i = 0; i < n; i++)
            {
                var a = C[i].position; float en = 1, am = Mathf.Sqrt(a.x * a.x + a.y * a.y);
                for (int j = 0; j < n; j++)
                {
                    if (j == i) continue; var b = C[j].position; float h; if (!yon) { float ex = b.x - a.x, ey = b.y - a.y; h = 1 - ((x - a.x) * ex + (y - a.y) * ey) / (ex * ex + ey * ey); }
                    else { float bm = Mathf.Sqrt(b.x * b.x + b.y * b.y), or = (am + bm) * .5f; float A(Vector2 p, float pl, Vector2 q, float ql) => pl < 1e-5f || ql < 1e-5f ? 0 : Mathf.Atan2(p.x * q.y - p.y * q.x, p.x * q.x + p.y * q.y); var P = new Vector2(x, y); float vx = (bm - am) / or, vy = A(a, am, b, bm) * 2f, px = (pm - am) / or, py = A(a, am, P, pm) * 2f; if (bm < 1e-5f || am < 1e-5f) { vy = 0; py = 0; } h = 1 - (px * vx + py * vy) / (vx * vx + vy * vy); }
                    en = Math.Min(en, Mathf.Clamp01(h));
                }
                w[i] = en; top += en;
            }
            for (int i = 0; i < n; i++) w[i] /= top; return w;
        }
    }
}
namespace UnityEditor
{
    using UnityEngine;
    public static class AssetDatabase
    {
        public static List<AnimationClip> Klipler = new List<AnimationClip>(); public static UnityEditor.Animations.AnimatorController Denet; static AvatarMask s_M; public static void Refresh() { } public static void SaveAssets() { } public static string GetAssetDependencyHash(string s) => s; public static void CreateAsset(Object o, string y) => s_M = o as AvatarMask; public static void AddObjectToAsset(Object o, Object k) { } public static void WriteImportSettingsIfDirty(string s) { }
        public static T LoadAssetAtPath<T>(string y) where T : class => typeof(T) == typeof(AvatarMask) ? s_M as T : Denet as T; public static Object[] LoadAllAssetsAtPath(string y) { string d = System.IO.Path.GetFileNameWithoutExtension(y); return Klipler.Where(k => k.dosya == d).ToArray(); }
    }
    public class AssetImporter : Object { public string userData; public static AssetImporter GetAtPath(string s) => null; } public static class EditorUtility { public static void SetDirty(Object o) { } }
}
namespace UnityEditor.Animations
{
    using UnityEngine;
    public enum AnimatorLayerBlendingMode { Override } public enum BlendTreeType { Simple1D, FreeformCartesian2D, FreeformDirectional2D } public struct ChildMotion { public Motion motion; public float threshold; public Vector2 position; } public struct ChildAnimatorState { public AnimatorState state; }
    public sealed class BlendTree : Motion { public BlendTreeType blendType; public string blendParameter, blendParameterY; public bool useAutomaticThresholds; public HideFlags hideFlags; readonly List<ChildMotion> _c = new List<ChildMotion>(); ChildMotion[] _d; public ChildMotion[] children => _d ?? (_d = _c.ToArray()); public void AddChild(Motion m, float e) { _c.Add(new ChildMotion { motion = m, threshold = e }); _d = null; } public void AddChild(Motion m, Vector2 p) { _c.Add(new ChildMotion { motion = m, position = p }); _d = null; } }
    public sealed class AnimatorState : Object { public Motion motion; public bool writeDefaultValues, iKOnFeet, timeParameterActive; public float speed = 1; public string timeParameter; }
    public sealed class AnimatorStateMachine : Object { public HideFlags hideFlags; public AnimatorState defaultState; readonly List<ChildAnimatorState> _s = new List<ChildAnimatorState>(); public ChildAnimatorState[] states => _s.ToArray(); public AnimatorState AddState(string a) { var s = new AnimatorState { name = a }; _s.Add(new ChildAnimatorState { state = s }); return s; } }
    public sealed class AnimatorControllerLayer { public string name; public AnimatorStateMachine stateMachine; public AvatarMask avatarMask; public float defaultWeight; public AnimatorLayerBlendingMode blendingMode; }
    public sealed class AnimatorController : RuntimeAnimatorController
    {
        readonly List<AnimatorControllerLayer> _l = new List<AnimatorControllerLayer>(); public AnimatorControllerLayer[] layers => _l.ToArray(); public AnimatorControllerParameter[] parameters = new AnimatorControllerParameter[0]; public void RemoveLayer(int i) => _l.RemoveAt(i); public void AddLayer(AnimatorControllerLayer l) => _l.Add(l); public void AddLayer(string a) => _l.Add(new AnimatorControllerLayer { name = a, stateMachine = new AnimatorStateMachine { name = a } });
        public void AddParameter(string a, AnimatorControllerParameterType t) => parameters = parameters.Append(new AnimatorControllerParameter { name = a }).ToArray(); public static AnimatorController CreateAnimatorControllerAtPath(string y) { var c = new AnimatorController(); c.AddLayer("Base Layer"); return AssetDatabase.Denet = c; }
    }
}
namespace SonCephe.EditorTools { [AttributeUsage(AttributeTargets.Method)] public sealed class WebKurulumAttribute : Attribute { public WebKurulumAttribute(int a, string b) { } } [AttributeUsage(AttributeTargets.Method)] public sealed class WebDenetimAttribute : Attribute { } }
namespace SonCephe.Core { public static class SCLayers { public const int EnvironmentMask = 1; } }
namespace SonCephe.Web.Hareket
{
    using UnityEngine;
    static class HareketYonetici { public static void Ekle(HareketIK u) { } public static void Cikar(HareketIK u) { } }
    public static class OyuncuHareket { public static Vector3 Yon(double yaw, double pitch) { double c = Math.Cos(pitch); return new Vector3((float)(Math.Sin(yaw) * c), (float)Math.Sin(pitch), (float)(-Math.Cos(yaw) * c)); } }
}
