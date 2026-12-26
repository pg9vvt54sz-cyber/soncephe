using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>
    /// Tools > Ali Character > Setup All: bütün kurulum tek düğme. Yinelenebilir; dosyaların GUID'leri korunur.
    /// Bilgisayarı olmayanlar için bulutta: -executeMethod AliCharacter.EditorTools.AliProjectSetup.CI
    /// </summary>
    [InitializeOnLoad]
    public static class AliProjectSetup
    {
        const string AutoKey = "AliCharacter.Auto.";
        public const string Report = "AliKurulumRaporu.txt";
        static AliProjectSetup() { if (!Application.isBatchMode) EditorApplication.delayCall += Auto; }
        static void Auto()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(AliEd.Scene)) return; if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += Auto; return; } string k = AutoKey + Application.dataPath.GetHashCode(); if (EditorPrefs.GetBool(k, false)) return; EditorPrefs.SetBool(k, true); Debug.Log("[Ali] İlk açılış: kurulum kendiliğinden çalışıyor…"); Run(false, false);
        }

        [MenuItem("Tools/Ali Character/Setup All", priority = 0)] public static void SetupAll() { if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Run(true, true); }
        [MenuItem("Tools/Ali Character/Open Test Scene", priority = 1)] public static void OpenScene() { if (!File.Exists(AliEd.Scene)) SetupAll(); else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(AliEd.Scene); }
        [MenuItem("Tools/Ali Character/Steps/Import Animations", priority = 20)] static void A() => Step1(l => AliAnimationImporter.Run(l, true));
        [MenuItem("Tools/Ali Character/Steps/Animator Controller", priority = 21)] static void B() => Step1(l => { AliAvatarMaskBuilder.Run(l); AliBlendTreeBuilder.FillTuning(l); AliAnimatorBuilder.Run(l); });
        [MenuItem("Tools/Ali Character/Steps/Weapons", priority = 22)] static void W() => Step1(AliWeaponBuilder.Run);
        [MenuItem("Tools/Ali Character/Steps/Audio", priority = 22)] static void AU() => Step1(AliAudioBuilder.Run);
        [MenuItem("Tools/Ali Character/Steps/Ali Prefab", priority = 23)] static void P() => Step1(l => AliPrefabBuilder.Run(l));
        [MenuItem("Tools/Ali Character/Steps/Test Scene", priority = 24)] static void S() { if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Step1(AliTestSceneBuilder.Run); }
        static void Step1(Action<List<string>> f) { var l = new List<string>(); f(l); AssetDatabase.SaveAssets(); Debug.Log("[Ali] " + string.Join("\n", l)); }

        /// <summary>Kurulumun tamamı. true: denetimler sorunsuz.</summary>
        public static bool Run(bool interactive, bool force)
        {
            var log = new List<string>(); bool ok = true; string prev = null; if (!interactive && !Application.isBatchMode && EditorSceneManager.GetActiveScene().path != "") prev = EditorSceneManager.GetActiveScene().path; int n = 0;
            void Do(string name, Action a) { n++; if (!Application.isBatchMode) EditorUtility.DisplayProgressBar("Ali Character", $"{n}/16 {name}", n / 16f); try { a(); log.Add($"[{n}/16] {name}: tamam"); } catch (Exception x) { ok = false; log.Add($"[{n}/16] {name}: HATA {x.Message}"); Debug.LogException(x); } }
            try
            {
                Do("Katmanlar", Layers); Do("Oyuncu ayarları", PlayerSetup); Do("URP", () => { var b = new StringBuilder(); SCSetup.EnsureURP(b); log.Add(b.ToString().Trim()); }); Do("Model ve klipler", () => AliAnimationImporter.Run(log, force)); Do("Malzeme", () => AliPrefabBuilder.AliMaterial()); Do("Avatar maskeleri", () => AliAvatarMaskBuilder.Run(log)); Do("Adım hızları", () => AliBlendTreeBuilder.FillTuning(log));
                Do("Animator ve Blend Tree", () => AliAnimatorBuilder.Run(log)); Do("Silahlar ve sesler", () => { AliAudioBuilder.Run(log); AliWeaponBuilder.Run(log); }); Do("Kayıt", AssetDatabase.SaveAssets); Do("Ali prefabı, rig, ragdoll", () => { if (AliPrefabBuilder.Run(log) == null) throw new Exception("prefab kurulamadı"); }); Do("Test sahnesi ve arayüz", () => AliTestSceneBuilder.Run(log)); Do("Derleme listesi", () => { var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); if (!list.Exists(s => s.path == AliEd.Scene)) { list.Add(new EditorBuildSettingsScene(AliEd.Scene, false)); EditorBuildSettings.scenes = list.ToArray(); } log.Add("Test sahnesi listeye kapalı eklendi; asıl oyunun sahneleri değişmedi."); }); Do("Kaydet", () => { AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); });
                Do("Denetim", () => { AliEd.Forget(); var e = AliProjectValidator.Check(); if (e.Count > 0) { ok = false; log.Add(e.Count + " sorun:"); log.AddRange(e); } else log.Add("Bütün denetimler geçti."); }); Do("Rapor", () => File.WriteAllText(Report, DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "  Unity " + Application.unityVersion + "\nSonuç: " + (ok ? "BAŞARILI" : "SORUN VAR") + "\n\n" + string.Join("\n", log)));
            }
            finally { EditorUtility.ClearProgressBar(); }
            if (prev != null && File.Exists(prev)) EditorSceneManager.OpenScene(prev); string all = string.Join("\n", log); if (ok) Debug.Log("[Ali] Kurulum tamam.\n" + all); else Debug.LogError("[Ali] Kurulumda sorun var.\n" + all); if (interactive) EditorUtility.DisplayDialog("Ali Character", (ok ? "Kurulum tamam." : "Kurulumda sorun var; Console ve " + Report + " dosyasına bak.") + "\n\nTools > Ali Character > Open Test Scene", "Tamam"); return ok;
        }

        static void Layers()
        {
            SCSetup.EnsureLayers(new StringBuilder()); var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var p = so.FindProperty("layers"); foreach (string n in AliLayers.Needed) { int free = -1; bool has = false; for (int i = 0; i < p.arraySize; i++) { string v = p.GetArrayElementAtIndex(i).stringValue; if (v == n) has = true; else if (i >= 8 && free < 0 && string.IsNullOrEmpty(v)) free = i; } if (has) continue; if (free < 0) throw new Exception("Boş katman yok: " + n); p.GetArrayElementAtIndex(free).stringValue = n; so.ApplyModifiedPropertiesWithoutUndo(); so.Update(); } AssetDatabase.SaveAssets();
            int c = LayerMask.NameToLayer(AliLayers.Character), h = LayerMask.NameToLayer(AliLayers.Hurt), k = LayerMask.NameToLayer(AliLayers.Pickup); Physics.IgnoreLayerCollision(c, h, true); Physics.IgnoreLayerCollision(k, h, true);
        }
        static void PlayerSetup()
        {
            SCSetup.PlayerSettingsSetup(new StringBuilder()); var o = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset"); if (o.Length == 0) return; var so = new SerializedObject(o[0]); var p = so.FindProperty("activeInputHandler"); if (p != null && p.intValue == 0) { p.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); Debug.Log("[Ali] Yeni Input System açıldı (eski giriş de açık). Editor bir kez yeniden başlatılınca etkin olur."); }
        }

        // ---------------- bulut ----------------
        /// <summary>Kurar ve denetler; sorun varsa 1 ile çıkar. -aliBuild Android|iOS verilirse yalnız test sahnesini derler.</summary>
        public static void CI()
        {
            bool ok = Run(false, true); string[] a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-aliBuild"); if (ok && i >= 0 && i + 1 < a.Length) ok = Build(a[i + 1] == "iOS" ? BuildTarget.iOS : BuildTarget.Android); if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
        [MenuItem("Tools/Ali Character/Build/Android Test APK", priority = 80)] static void BA() => Build(BuildTarget.Android);
        [MenuItem("Tools/Ali Character/Build/iOS Test Xcode Project", priority = 81)] static void BI() => Build(BuildTarget.iOS);
        static bool Build(BuildTarget t)
        {
            string path = t == BuildTarget.iOS ? "Derleme/AliTest_iOS" : "Derleme/AliTest.apk"; Directory.CreateDirectory("Derleme"); if (t == BuildTarget.Android) EditorUserBuildSettings.buildAppBundle = false; var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { AliEd.Scene }, target = t, locationPathName = path, options = BuildOptions.Development }); bool ok = r.summary.result == BuildResult.Succeeded; Debug.Log($"[Ali] Derleme {t}: {r.summary.result} → {path}"); return ok;
        }
    }
}
