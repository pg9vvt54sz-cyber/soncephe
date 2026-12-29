using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Web karakterlerinin iskeletinden Humanoid avatar. Kemik adları bütün karakterlerde aynıdır (Left_UpperArm, Right_IndexProximal…).</summary>
    public static class SCWebAvatar
    {
        static readonly Dictionary<string, string> Ad = Esle();

        static Dictionary<string, string> Esle()
        {
            var d = new Dictionary<string, string> { { "Hips", "Hips" }, { "Spine", "Spine" }, { "Chest", "Chest" }, { "UpperChest", "UpperChest" }, { "Neck", "Neck" }, { "Head", "Head" } };
            foreach (var s in new[] { "Left", "Right" })
            {
                foreach (var k in new[] { "Shoulder", "UpperArm", "LowerArm", "Hand", "UpperLeg", "LowerLeg", "Foot", "Toes", "Eye" }) d[s + "_" + k] = s + k;
                foreach (var p in new[] { "Thumb", "Index", "Middle", "Ring", "Pinky" })
                    foreach (var e in new[] { "Proximal", "Intermediate", "Distal" }) d[s + "_" + p + e] = s + " " + (p == "Pinky" ? "Little" : p) + " " + e;
            }
            return d;
        }

        public static Avatar Kur(GameObject kok, out string hata)
        {
            var hepsi = kok.GetComponentsInChildren<Transform>(true);
            var ad = new Dictionary<string, Transform>();
            foreach (var t in hepsi) ad[t.name] = t;
            var insan = new List<HumanBone>();
            foreach (var k in Ad)
                if (ad.ContainsKey(k.Key)) insan.Add(new HumanBone { boneName = k.Key, humanName = k.Value, limit = new HumanLimit { useDefaultValues = true } });
            // kas uzayının sıfırı T duruşudur: kollar tam yana, bacaklar tam aşağı alınmış hâliyle tarif edilir; sonra model kendi duruşuna döner
            var eski = new Quaternion[hepsi.Length];
            for (int i = 0; i < hepsi.Length; i++) eski[i] = hepsi[i].localRotation;
            foreach (var s in new[] { "Left_", "Right_" })
            {
                var yan = s == "Left_" ? Vector3.left : Vector3.right;   // +Z'ye bakan karakterin solu: Unity'de −X
                Dogrult(ad, s + "UpperArm", s + "LowerArm", yan); Dogrult(ad, s + "LowerArm", s + "Hand", yan); Dogrult(ad, s + "Hand", s + "MiddleProximal", yan);
                Dogrult(ad, s + "UpperLeg", s + "LowerLeg", Vector3.down); Dogrult(ad, s + "LowerLeg", s + "Foot", Vector3.down);
            }
            var isk = new SkeletonBone[hepsi.Length];
            for (int i = 0; i < hepsi.Length; i++) isk[i] = new SkeletonBone { name = hepsi[i].name, position = hepsi[i].localPosition, rotation = hepsi[i].localRotation, scale = hepsi[i].localScale };
            var a = AvatarBuilder.BuildHumanAvatar(kok, new HumanDescription
            {
                human = insan.ToArray(), skeleton = isk, upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f,
                armStretch = .05f, legStretch = .05f, feetSpacing = 0f, hasTranslationDoF = false,
            });
            for (int i = 0; i < hepsi.Length; i++) hepsi[i].localRotation = eski[i];
            hata = a == null ? "BuildHumanAvatar boş döndü" : !a.isValid ? "geçersiz (" + insan.Count + " kemik eşlendi)" : !a.isHuman ? "insan değil" : "";
            return a;
        }

        static void Dogrult(Dictionary<string, Transform> ad, string ust, string alt, Vector3 yon)
        {
            if (!ad.TryGetValue(ust, out var u) || !ad.TryGetValue(alt, out var a)) return;
            var v = a.position - u.position;
            if (v.sqrMagnitude > 1e-10f) u.rotation = Quaternion.FromToRotation(v, yon) * u.rotation;
        }
    }
}
