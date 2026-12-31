using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rehine.EditorTools
{
    /// <summary>
    /// Unity Cloud → Advanced Settings → "Pre-export method": Rehine.EditorTools.RehineKurulum.OnExport
    /// Sahneyi, çizim ayarını ve dosyaları denetler; eksik varsa tamamlar, tamamlanamıyorsa derlemeyi durdurur.
    /// </summary>
    public sealed class RehineKurulum : IPreprocessBuildWithReport
    {
        const string URP = "Assets/Rehine/Ayar/Rehine_URP.asset", CIZICI = "Assets/Rehine/Ayar/Rehine_URP_Cizici.asset", SAHNE = "Assets/Rehine/Sahne/Oyun.unity"; public int callbackOrder => -50;
        const string KIMLIK = "com.soncephe.rehine";
        public static void OnExport() { RehineXcode.OnDenetim(); Kimlik(); Hazirla(); }
        public void OnPreprocessBuild(BuildReport r) { Kimlik(); Denetle(); }
        // Unity Cloud, yapılandırmadaki kimliği yazar; iOS yapılandırması imza kaydı yüzünden SON CEPHE'nin kimliğini taşır. Oyun yine kendi kimliğiyle çıkar.
        static void Kimlik() { foreach (var h in new[] { UnityEditor.Build.NamedBuildTarget.iOS, UnityEditor.Build.NamedBuildTarget.Android }) if (PlayerSettings.GetApplicationIdentifier(h) != KIMLIK) { PlayerSettings.SetApplicationIdentifier(h, KIMLIK); Debug.Log("[Rehine] Paket kimliği " + KIMLIK + " yapıldı: " + h.TargetName); } }
        [MenuItem("Rehine/Hazırla")] static void Hazirla()
        {
            var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(CIZICI); if (rd == null) { AssetDatabase.DeleteAsset(CIZICI); rd = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(rd, CIZICI); } if (rd.postProcessData == null) { rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset"); EditorUtility.SetDirty(rd); }
            var u = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(URP); if (u == null) { AssetDatabase.DeleteAsset(URP); u = UniversalRenderPipelineAsset.Create(rd); AssetDatabase.CreateAsset(u, URP); } u.supportsHDR = true; u.shadowDistance = 55; u.shadowCascadeCount = 2; EditorUtility.SetDirty(u); GraphicsSettings.defaultRenderPipeline = u; for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = u; }
            bool sahneTamam = false; if (File.Exists(SAHNE)) { var s = EditorSceneManager.OpenScene(SAHNE, OpenSceneMode.Single); foreach (var g in s.GetRootGameObjects()) if (g.GetComponent<Baslat>() != null) sahneTamam = true; } if (!sahneTamam) { var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); new GameObject("Baslat").AddComponent<Baslat>(); EditorSceneManager.SaveScene(s, SAHNE); }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SAHNE, true) }; AssetDatabase.SaveAssets(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Denetle(); Debug.Log("[Rehine] Hazır.");
        }
        static void Denetle()
        {
            var h = new List<string>(); void Var<T>(string y) where T : UnityEngine.Object { if (Resources.Load<T>(y) == null) h.Add(y); }
            foreach (var m in new[] { "Ali", "Gurbet", "Terorist", "Tufek", "Tabanca", "Bicak", "Zirhli", "Iskelet", "Hareket", "Sehir", "Esya" }) Var<TextAsset>("Model/" + m); Var<TextAsset>("Carpisma"); Var<Font>("Yazi/Barlow"); foreach (var g in new[] { "Yuzey", "Karakter", "Parca", "Gok" }) { var s = Resources.Load<Shader>("Golge/" + g); if (s == null) h.Add("Golge/" + g); else if (ShaderUtil.ShaderHasError(s)) { foreach (var x in ShaderUtil.GetShaderMessages(s)) h.Add("Golge/" + g + " satır " + x.line + ": " + x.message); } }
            foreach (var d in new[] { "Gok", "Harita", "K_Ali_Renk", "K_Gurbet_Renk", "K_Terorist1_Renk", "K_Terorist2_Renk", "K_Rehine1_Renk", "K_Rehine2_Renk" }) Var<Texture2D>("Doku/" + d); if (GraphicsSettings.defaultRenderPipeline == null) h.Add("URP ayarı yok"); if (h.Count > 0) throw new BuildFailedException("Rehine denetimi: " + string.Join(" | ", h));
        }
    }
}
