using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Humanoid avatar doğrulama ve onarma. Tripo iskeletindeki kemik adları Unity'nin insan kemiği adlarıyla aynıdır
    /// (alt çizgiler hariç: "Left_UpperArm" → LeftUpperArm; tek istisna serçe parmak: "Pinky" → Unity'de "Little"). Otomatik eşleştirme başarısız olursa
    /// HumanDescription bu kurala göre ve modelin T-pozundan kurulur.
    /// </summary>
    public static class SCAvatarTools
    {
        [MenuItem("Son Cephe/Araçlar/Avatarları Doğrula ve Onar")]
        public static void ValidateAllMenu()
        {
            var report = ValidateAndFix(true);
            EditorUtility.DisplayDialog("Avatar doğrulama", report, "Tamam");
        }

        public static string ValidateAndFix(bool fix)
        {
            var sb = new StringBuilder();
            var paths = new List<(string name, string path)>();
            foreach (var n in SCPaths.Humans) paths.Add((n, SCPaths.ModelPath(n)));
            if (SCAnimLibrary.Exists) paths.Add(("Animasyon kütüphanesi", SCAnimLibrary.ModelPath));
            if (System.IO.File.Exists(SCAnimLibrary.SocialPath)) paths.Add(("Sosyal animasyonlar", SCAnimLibrary.SocialPath));
            if (System.IO.File.Exists(SCAnimLibrary.AliPath)) paths.Add(("Ali animasyonları", SCAnimLibrary.AliPath));
            foreach (var (n, path) in paths)
            {
                var avatar = LoadAvatar(path);
                bool ok = avatar != null && avatar.isValid && avatar.isHuman;
                if (!ok && fix)
                {
                    Fix(path);
                    avatar = LoadAvatar(path);
                    ok = avatar != null && avatar.isValid && avatar.isHuman;
                    sb.AppendLine($"{n}: {(ok ? "onarıldı ✔" : "ONARILAMADI ✘")}");
                }
                else sb.AppendLine($"{n}: {(ok ? "geçerli ✔" : "geçersiz ✘")}");
            }
            return sb.ToString();
        }

        public static Avatar LoadAvatar(string modelPath)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                if (o is Avatar a) return a;
            return null;
        }

        /// <summary>Kemik adından HumanBodyBones adı (alt çizgisiz), eşleşmiyorsa null.</summary>
        public static string HumanNameFor(string boneName)
        {
            string key = boneName.Replace("_", "");
            int colon = key.LastIndexOf(':');
            if (colon >= 0) key = key.Substring(colon + 1);
            // serçe parmak: iskelette "Left_PinkyProximal", Unity'de "Left Little Proximal"
            int pinky = key.IndexOf("Pinky", System.StringComparison.OrdinalIgnoreCase);
            if (pinky >= 0) key = key.Substring(0, pinky) + "Little" + key.Substring(pinky + 5);
            foreach (var hn in HumanTrait.BoneName)
                if (string.Equals(hn.Replace(" ", ""), key, System.StringComparison.OrdinalIgnoreCase)) return hn;
            return null;
        }

        public static void Fix(string modelPath)
        {
            var mi = AssetImporter.GetAtPath(modelPath) as ModelImporter;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (mi == null || model == null) return;
            var human = new List<HumanBone>();
            var skeleton = new List<SkeletonBone>();
            var used = new HashSet<string>();
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                skeleton.Add(new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale });
                string hn = HumanNameFor(t.name);
                if (hn != null && used.Add(hn))
                    human.Add(new HumanBone { boneName = t.name, humanName = hn, limit = new HumanLimit { useDefaultValues = true } });
            }
            var desc = mi.humanDescription;
            desc.human = human.ToArray();
            desc.skeleton = skeleton.ToArray();
            desc.upperArmTwist = 0.5f; desc.lowerArmTwist = 0.5f; desc.upperLegTwist = 0.5f; desc.lowerLegTwist = 0.5f;
            desc.armStretch = 0.05f; desc.legStretch = 0.05f; desc.feetSpacing = 0f;
            desc.hasTranslationDoF = false;
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.humanDescription = desc;
            mi.SaveAndReimport();
            Debug.Log($"[SonCephe] Avatar yeniden kuruldu: {modelPath} ({human.Count} insan kemiği)");
        }
    }
}
