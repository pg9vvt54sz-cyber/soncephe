using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web;
using SonCephe.Web.Hareket;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// GLB klibi → AnimationClip. Avatar varsa klip kare kare iskelete uygulanır ve Humanoid kas eğrilerine çevrilir (HumanPoseHandler);
    /// yoksa kemik eğrisi (Generic) olarak yazılır. Klip ayarları belgeden gelir: extras.sc = { dongu, kare (sn⁻¹), hiz (m/sn), olaylar: [[sn, ad]] }.
    /// </summary>
    public static class SCWebKlip
    {
        sealed class Kanal { public Transform t; public int tur; public float[] s, v; }

        public static AnimationClip Yap(GlbBelge g, Dictionary<string, object> d, Transform[] T, GameObject kok, Avatar avatar)
        {
            var ornek = SCJson.L(SCJson.Get(d, "samplers"));
            var L = new List<Kanal>();
            float sure = 0f;
            foreach (var o in SCJson.L(SCJson.Get(d, "channels")))
            {
                var k = SCJson.O(o); var h = SCJson.O(SCJson.Get(k, "target")); var s = SCJson.O(ornek[SCJson.I(SCJson.Get(k, "sampler"))]);
                string yol = SCJson.S(SCJson.Get(h, "path"));
                var c = new Kanal { t = T[SCJson.I(SCJson.Get(h, "node"))], tur = yol == "rotation" ? 0 : yol == "translation" ? 1 : 2, s = g.Ondalik(SCJson.I(SCJson.Get(s, "input")), out _), v = g.Ondalik(SCJson.I(SCJson.Get(s, "output")), out _) };
                if (c.s.Length == 0) continue;
                sure = Mathf.Max(sure, c.s[c.s.Length - 1]);
                L.Add(c);
            }
            if (L.Count == 0) return null;
            var bilgi = GlbBelge.Sc(d);
            float kare = SCJson.F(SCJson.Get(bilgi, "kare"), 30f);
            var clip = new AnimationClip { name = SCJson.S(SCJson.Get(d, "name")), frameRate = kare, legacy = false };
            int n = Mathf.Max(2, Mathf.RoundToInt(sure * kare) + 1);
            bool dongu = SCJson.B(SCJson.Get(bilgi, "dongu"));
            if (avatar != null) Insan(clip, L, kok, avatar, n, sure, dongu); else Genel(clip, L, kok, n, sure, dongu);
            var ay = AnimationUtility.GetAnimationClipSettings(clip);
            ay.loopTime = dongu; ay.loopBlend = false; ay.startTime = 0f; ay.stopTime = sure;
            // hareketi CharacterMotor yapar: klibin kök hareketi duruşa fırınlanır, karakter ikinci kez taşınmaz
            ay.loopBlendOrientation = ay.loopBlendPositionY = ay.loopBlendPositionXZ = true;
            ay.keepOriginalOrientation = ay.keepOriginalPositionY = ay.keepOriginalPositionXZ = true;
            ay.heightFromFeet = false;
            AnimationUtility.SetAnimationClipSettings(clip, ay);
            var ol = new List<AnimationEvent>();
            foreach (var o in SCJson.L(SCJson.Get(bilgi, "olaylar"))) { var e = SCJson.L(o); ol.Add(new AnimationEvent { time = SCJson.F(e[0]), functionName = SCJson.S(e[1]), messageOptions = SendMessageOptions.DontRequireReceiver }); }
            if (ol.Count > 0) AnimationUtility.SetAnimationEvents(clip, ol.ToArray());
            return clip;
        }

        static void Uygula(Kanal c, float t)
        {
            int i = System.Array.BinarySearch(c.s, t);
            if (i < 0) i = ~i - 1;
            i = Mathf.Clamp(i, 0, c.s.Length - 1);
            int j = Mathf.Min(i + 1, c.s.Length - 1);
            float f = j == i ? 0f : Mathf.Clamp01((t - c.s[i]) / Mathf.Max(1e-6f, c.s[j] - c.s[i]));
            if (c.tur == 0) { c.t.localRotation = Quaternion.Slerp(Q(c.v, i), Q(c.v, j), f); return; }
            var a = new Vector3(c.v[i * 3], c.v[i * 3 + 1], c.v[i * 3 + 2]); var b = new Vector3(c.v[j * 3], c.v[j * 3 + 1], c.v[j * 3 + 2]);
            var v = Vector3.Lerp(a, b, f);
            if (c.tur == 1) c.t.localPosition = WebKoordinat.Nokta(v); else c.t.localScale = v;
        }

        static Quaternion Q(float[] v, int i) => WebKoordinat.Donus(v[i * 4], v[i * 4 + 1], v[i * 4 + 2], v[i * 4 + 3]).normalized;

        static void Insan(AnimationClip clip, List<Kanal> L, GameObject kok, Avatar avatar, int n, float sure, bool dongu)
        {
            var hepsi = kok.GetComponentsInChildren<Transform>(true);
            var p0 = new Vector3[hepsi.Length]; var r0 = new Quaternion[hepsi.Length]; var s0 = new Vector3[hepsi.Length];
            for (int i = 0; i < hepsi.Length; i++) { p0[i] = hepsi[i].localPosition; r0[i] = hepsi[i].localRotation; s0[i] = hepsi[i].localScale; }
            int kas = HumanTrait.MuscleCount;
            var E = new float[kas + 7][];
            for (int i = 0; i < E.Length; i++) E[i] = new float[n];
            var poz = new HumanPose();
            var eski = Quaternion.identity;
            using (var h = new HumanPoseHandler(avatar, kok.transform))
                for (int f = 0; f < n; f++)
                {
                    float t = sure * f / (n - 1);
                    foreach (var c in L) Uygula(c, t);
                    h.GetHumanPose(ref poz);
                    for (int i = 0; i < kas; i++) E[i][f] = poz.muscles[i];
                    var q = poz.bodyRotation;
                    if (f > 0 && Quaternion.Dot(q, eski) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    eski = q;
                    E[kas][f] = poz.bodyPosition.x; E[kas + 1][f] = poz.bodyPosition.y; E[kas + 2][f] = poz.bodyPosition.z;
                    E[kas + 3][f] = q.x; E[kas + 4][f] = q.y; E[kas + 5][f] = q.z; E[kas + 6][f] = q.w;
                }
            string[] kad = { "RootT.x", "RootT.y", "RootT.z", "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };
            for (int i = 0; i < E.Length; i++) clip.SetCurve("", typeof(Animator), i < kas ? KasAdi(HumanTrait.MuscleName[i]) : kad[i - kas], Egri(E[i], sure, dongu, i < kas ? KasHata : KokHata));
            for (int i = 0; i < hepsi.Length; i++) { hepsi[i].localPosition = p0[i]; hepsi[i].localRotation = r0[i]; hepsi[i].localScale = s0[i]; }
        }

        /// <summary>Parmak kaslarının klipteki adı farklıdır: "Left Thumb 1 Stretched" → "LeftHand.Thumb.1 Stretched".</summary>
        public static string KasAdi(string ad)
        {
            foreach (var y in new[] { "Left", "Right" })
                foreach (var p in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
                {
                    string b = y + " " + p + " ";
                    if (ad.StartsWith(b)) return y + "Hand." + p + "." + ad.Substring(b.Length);
                }
            return ad;
        }

        /// <summary>Gözle ayırt edilmeyen sapma payı: kasta 0,002 (en geniş eklemde ~0,2°), kök konum/dönüşte 0,0004.</summary>
        const float KasHata = .002f, KokHata = .0004f;

        static AnimationCurve Egri(float[] v, float sure, bool dongu, float hata)
        {
            float dt = sure / (v.Length - 1);
            var m = EgriAzalt.Egim(v, dt, dongu);
            // değişmeyen eğri iki anahtara iner
            bool sabit = true;
            for (int i = 1; i < v.Length; i++) if (Mathf.Abs(v[i] - v[0]) > 1e-5f) { sabit = false; break; }
            if (sabit) return new AnimationCurve(new Keyframe(0f, v[0], 0f, 0f), new Keyframe(sure, v[0], 0f, 0f));
            var S = EgriAzalt.Sec(v, m, dt, hata);
            var k = new Keyframe[S.Count];
            for (int i = 0; i < k.Length; i++) k[i] = new Keyframe(S[i] == v.Length - 1 ? sure : S[i] * dt, v[S[i]], m[S[i]], m[S[i]]);
            return new AnimationCurve(k);
        }

        static void Genel(AnimationClip clip, List<Kanal> L, GameObject kok, int n, float sure, bool dongu)
        {
            string[][] ek = { new[] { "localRotation.x", "localRotation.y", "localRotation.z", "localRotation.w" }, new[] { "localPosition.x", "localPosition.y", "localPosition.z" }, new[] { "localScale.x", "localScale.y", "localScale.z" } };
            foreach (var c in L)
            {
                var p0 = c.t.localPosition; var r0 = c.t.localRotation; var s0 = c.t.localScale;
                var E = new float[ek[c.tur].Length][];
                for (int i = 0; i < E.Length; i++) E[i] = new float[n];
                var eski = Quaternion.identity;
                for (int f = 0; f < n; f++)
                {
                    float t = sure * f / (n - 1);
                    Uygula(c, t);
                    var q = c.t.localRotation;
                    if (f > 0 && Quaternion.Dot(q, eski) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    eski = q;
                    var v = c.tur == 1 ? c.t.localPosition : c.t.localScale;
                    for (int i = 0; i < E.Length; i++) E[i][f] = c.tur == 0 ? q[i] : v[i];
                }
                string yol = AnimationUtility.CalculateTransformPath(c.t, kok.transform);
                for (int i = 0; i < E.Length; i++) clip.SetCurve(yol, typeof(Transform), ek[c.tur][i], Egri(E[i], sure, dongu, KokHata));
                c.t.localPosition = p0; c.t.localRotation = r0; c.t.localScale = s0;
            }
        }
    }
}
