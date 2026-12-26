using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Character;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Ali'nin hareket sistemini daha önce kurulmuş projeye ekler. Proje açılınca sürüm etiketi eskiyse bir kez kendiliğinden çalışır:
    /// yalnız SC_Ali denetleyicisi (GUID'i değişmeden) yeniden kurulur, var olan Ali prefablarına AliMovement bileşeni ve kendi
    /// ağaç hızları yazılır. Prefablar baştan üretilmez; elle yapılan ayarlar, sahneler ve öteki karakterler değişmez.
    /// </summary>
    [InitializeOnLoad]
    public static class SCAliMovementSetup
    {
        /// <summary>Denetleyicinin yapısı değişince artırılır: açık projeler bir kez yeniden kurulur.</summary>
        public const string VersionLabel = "SC-Ali-Hareket-1";
        const string LabelPrefix = "SC-Ali-Hareket-";
        const string TriedKey = "SonCephe.AliHareket.Denendi";

        static SCAliMovementSetup() { EditorApplication.delayCall += TryUpgrade; }

        static void TryUpgrade()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += TryUpgrade; return; }
            // ilk kurulum yapılmamışsa SCSetup zaten güncel hâlini kurar
            if (!File.Exists(SCAnimatorBuilder.AliControllerPath) || IsCurrent() || SessionState.GetBool(TriedKey, false)) return;
            SessionState.SetBool(TriedKey, true);
            Install(false);
        }

        public static bool IsCurrent()
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            return c != null && System.Array.IndexOf(AssetDatabase.GetLabels(c), VersionLabel) >= 0;
        }

        [MenuItem("Son Cephe/Ali/Hareket Sistemini Kur", priority = 40)]
        public static void InstallMenu() => Install(true);

        static void Install(bool interactive)
        {
            var missing = new List<string>();
            bool ok;
            try
            {
                ok = SCAnimatorBuilder.BuildAli(missing);
                if (ok) AfterControllerBuilt(true);
            }
            catch (System.Exception e) { Debug.LogException(e); ok = false; }
            string text = ok ? Report() : "Ali'nin hareket sistemi kurulamadı. Eksik klip: " + (missing.Count == 0 ? "yok (Console'daki hataya bakın)" : string.Join(", ", missing)) +
                "\nSon Cephe/Araçlar/Animasyon Kütüphanesini Kur menüsünü çalıştırıp yeniden deneyin.";
            if (ok) Debug.Log("[SonCephe] " + text); else Debug.LogError("[SonCephe] " + text);
            if (interactive) EditorUtility.DisplayDialog("Son Cephe – Ali", text, "Tamam");
        }

        /// <summary>SC_Ali kurulduktan sonra: sürüm etiketi ve (istenirse) var olan prefabların bağlanması.</summary>
        public static void AfterControllerBuilt(bool patchPrefabs)
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            if (c == null) return;
            if (patchPrefabs)
                foreach (string path in PrefabPaths()) Patch(path, c, SCAnimatorBuilder.AliResult);
            var labels = new List<string>(AssetDatabase.GetLabels(c));
            labels.RemoveAll(l => l.StartsWith(LabelPrefix));
            labels.Add(VersionLabel);
            AssetDatabase.SetLabels(c, labels.ToArray());
            AssetDatabase.SaveAssets();
        }

        static IEnumerable<string> PrefabPaths()
        {
            foreach (string p in new[] { SCPrefabBuilder.PlayerPrefabPath(SCAnimatorBuilder.AliModel), SCPrefabBuilder.CharPrefabPath(SCAnimatorBuilder.AliModel) })
                if (File.Exists(p)) yield return p;
        }

        static void Patch(string path, AnimatorController controller, SCAnimatorBuilder.Result speeds)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var driver = root.GetComponent<CharacterAnimatorDriver>();
                if (driver == null) { Debug.LogWarning("[SonCephe] " + path + ": CharacterAnimatorDriver yok, atlandı."); return; }
                if (root.GetComponent<AliMovement>() == null) root.AddComponent<AliMovement>();
                var animator = driver.animator != null ? driver.animator : root.GetComponentInChildren<Animator>(true);
                if (animator != null) { animator.runtimeAnimatorController = controller; animator.applyRootMotion = false; driver.animator = animator; }
                if (driver.motor == null) driver.motor = root.GetComponent<CharacterMotor>();
                if (speeds.standMax > 0f) { driver.standMaxTreeSpeed = speeds.standMax; driver.crouchMaxTreeSpeed = speeds.crouchMax; driver.proneMaxTreeSpeed = speeds.proneMax; }
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        [MenuItem("Son Cephe/Ali/Hareket Sistemini Denetle", priority = 41)]
        public static void ValidateMenu()
        {
            string t = Report();
            Debug.Log("[SonCephe] " + t);
            EditorUtility.DisplayDialog("Son Cephe – Ali", t, "Tamam");
        }

        /// <summary>Kurulumdaki sorunlar (boşsa her şey bağlı).</summary>
        public static List<string> Validate()
        {
            var e = new List<string>();
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            if (c == null) { e.Add("SC_Ali denetleyicisi yok"); return e; }
            if (!IsCurrent()) e.Add("SC_Ali eski sürüm");
            if (c.layers.Length <= SCAnim.AliTorsoLayer) e.Add("AliGovde katmanı yok");
            else if (c.layers[SCAnim.AliTorsoLayer].avatarMask == null) e.Add("AliGovde maskesi bağlı değil");
            if (!c.layers[0].iKPass) e.Add("Temel katmanda IK Pass kapalı");
            foreach (string ad in new[] { "Ayakta", "Comelme", "Yatma" })
            {
                var s = System.Array.Find(c.layers[0].stateMachine.states, x => x.state.name == ad).state;
                if (s == null || !(s.motion is BlendTree t)) { e.Add(ad + " blend tree yok"); continue; }
                if (t.blendType != BlendTreeType.FreeformDirectional2D) e.Add(ad + " 2D değil");
                foreach (var ch in t.children) if (ch.motion == null) { e.Add(ad + " ağacında boş düğüm"); break; }
            }
            int n = 0;
            foreach (string path in PrefabPaths())
            {
                n++;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                string ad = Path.GetFileNameWithoutExtension(path);
                var an = go != null ? go.GetComponentInChildren<Animator>(true) : null;
                if (go == null || go.GetComponent<AliMovement>() == null) e.Add(ad + ": AliMovement yok");
                if (an == null || an.runtimeAnimatorController != c) e.Add(ad + ": SC_Ali bağlı değil");
                else if (an.avatar == null || !an.avatar.isValid || !an.avatar.isHuman) e.Add(ad + ": Humanoid avatar geçersiz");
                if (go != null && go.GetComponentInChildren<HumanoidIK>(true) == null) e.Add(ad + ": HumanoidIK yok");
            }
            if (n == 0) e.Add("Ali prefabı yok (Son Cephe/Kurulumu Çalıştır)");
            return e;
        }

        static string Report()
        {
            var sb = new StringBuilder();
            var e = Validate();
            sb.AppendLine(e.Count == 0 ? "Ali'nin hareket sistemi kurulu, bağlantılar tamam." : "Sorunlar:\n- " + string.Join("\n- ", e));
            sb.AppendLine("\nKaydı olmayan hareketler (yerine oynayan):");
            foreach (var (ad, yerine) in SCAnimatorBuilder.AliMissingMoves) sb.AppendLine("- " + ad + ": " + yerine);
            return sb.ToString();
        }
    }
}
