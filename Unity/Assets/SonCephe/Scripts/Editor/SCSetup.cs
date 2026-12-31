using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Tek tıkla kurulum: "Son Cephe/Kurulumu Çalıştır".
    /// Katmanlar → oyuncu ayarları (Android/iOS, yatay ekran, IL2CPP ARM64, Vulkan/Metal, mikrofon izni metni) →
    /// URP → model ayarları ve avatar doğrulama → malzemeler → Animator'lar → prefablar → test sahnesi.
    /// Proje ilk açıldığında (test sahnesi yoksa) otomatik çalışır.
    /// </summary>
    [InitializeOnLoad]
    public static class SCSetup
    {
        /// <summary>
        /// Unity test sürümünün kimliği. Yayındaki (web tabanlı) uygulama com.soncephe.oyun kullanır; aynı kimlik verilirse telefonda onun
        /// ÜSTÜNE kurulur. Unity sürümü canlı oyunun yerine geçirilene kadar ayrı kalmalıdır.
        /// </summary>
        public const string PaketKimligi = "com.soncephe.unity";
        const string AutoKey = "SonCephe.AutoSetupDone.";

        static SCSetup()
        {
            EditorApplication.delayCall += TryAutoRun;
        }

        static void TryAutoRun()
        {
            // bulut derlemesi kurulumu kendisi çağırır (SCBuild.CI / SCBulut); burada da başlarsa aynı iş iki kez yapılır
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += TryAutoRun; return; }
            string key = AutoKey + Application.dataPath.GetHashCode();
            if (!EditorPrefs.GetBool(key, false) && !File.Exists(SCPaths.TestScene) && File.Exists(SCPaths.ModelPath("Erkek")))
            {
                EditorPrefs.SetBool(key, true);
                Debug.Log("[SonCephe] İlk açılış: kurulum otomatik çalıştırılıyor…");
                RunAll(false);
            }
            // Aşama 2: harita bir kez otomatik kurulur (karakter kurulumundan sonra; araç prefabları gerekir)
            string mapKey = key + ".Harita";
            if (!EditorPrefs.GetBool(mapKey, false) && File.Exists(SCPaths.TestScene) && !File.Exists(SCMapBuilder.MasterScene)
                && File.Exists(SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json"))
            {
                EditorPrefs.SetBool(mapKey, true);
                Debug.Log("[SonCephe] Harita ilk kez kuruluyor (birkaç dakika sürebilir)…");
                SCMapBuilder.BuildAllAuto();
            }
            // Aşama 6: harita kurulduktan sonra lobi, haritanın gerçek modelleriyle bir kez yeniden kurulur
            string lobbyKey = key + ".Lobi2";
            if (!EditorPrefs.GetBool(lobbyKey, false) && File.Exists(SCMapBuilder.MasterScene))
            {
                EditorPrefs.SetBool(lobbyKey, true);
                SCPhase6Integration.BuildLobbyScene();
            }
        }

        [MenuItem("Son Cephe/Kurulumu Çalıştır", priority = 0)]
        public static void RunAllMenu() => RunAll(true);

        [MenuItem("Son Cephe/Test Sahnesini Aç", priority = 1)]
        public static void OpenTestScene()
        {
            if (!File.Exists(SCPaths.TestScene)) { RunAll(true); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(SCPaths.TestScene);
        }

        [MenuItem("Son Cephe/Araçlar/Animasyon Kütüphanesini Kur")]
        public static void SetupAnimationLibrary()
        {
            if (!SCAnimLibrary.Exists) { Debug.LogError("[SonCephe] Kütüphane yok: " + SCAnimLibrary.ModelPath + " (Tools/Animasyon/BENIOKU.md)"); return; }
            SCAnimLibrary.ClearCache();
            // klip listesi boşaltılır: içe aktarıcı (SCImportPostprocessor.OnPreprocessAnimation) klipleri dosyadaki take'lerden yeniden kurar.
            // Liste doluyken yeniden üretilen kütüphanedeki yeni ya da uzunluğu değişen klipler Unity'ye yansımaz.
            // Bedeli: kütüphane kliplerinde Inspector'dan elle yapılan ayarlar varsayılana döner.
            foreach (string path in SCAnimLibrary.ModelPaths)
            {
                if (!System.IO.File.Exists(path)) continue;
                if (AssetImporter.GetAtPath(path) is ModelImporter mi)
                {
                    mi.clipAnimations = new ModelImporterClipAnimation[0];
                    mi.SaveAndReimport();
                }
                else AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                SCAvatarTools.Fix(path);
            }
            RebuildAnimators();
            Debug.Log("[SonCephe] Animasyon kütüphanesi kuruldu.\n" + SCAnimLibrary.Validate());
        }

        [MenuItem("Son Cephe/Araçlar/Sadece Animator'ları Yeniden Kur")]
        public static void RebuildAnimators()
        {
            var r = SCAnimatorBuilder.BuildHuman();
            if (SCAnimatorBuilder.BuildAli(r.missing)) SCAliMovementSetup.AfterControllerBuilt(true);
            SCAnimatorBuilder.BuildDog(r.missing);
            AssetDatabase.SaveAssets();
            Debug.Log("[SonCephe] Animator'lar kuruldu. Eksik klip: " + (r.missing.Count == 0 ? "yok" : string.Join(", ", r.missing)));
        }

        public static void RunAll(bool interactive)
        {
            var log = new StringBuilder();
            try
            {
                Step("Katmanlar", 0.05f); EnsureLayers(log);
                Step("Oyuncu ayarları", 0.1f); PlayerSettingsSetup(log);
                Step("URP", 0.15f); EnsureURP(log);
                Step("Mobil performans", 0.2f); SCPerformansKurulumu.Uygula(log, false);
                Step("Modeller", 0.25f); EnsureModelImport(log);
                Step("Avatarlar", 0.35f); log.AppendLine("Avatarlar:\n" + SCAvatarTools.ValidateAndFix(true));
                Step("Malzemeler", 0.45f); SCMaterialBuilder.BuildAll(); log.AppendLine("Malzemeler: URP/Lit PBR oluşturuldu.");
                Step("Animasyon olayları", 0.5f);
                var gripLog = new System.Collections.Generic.List<string>();
                SCGripBuilder.ApplyClipEvents(gripLog);
                foreach (var l in gripLog) log.AppendLine(l);
                Step("Animator", 0.55f);
                var anim = SCAnimatorBuilder.BuildHuman();
                bool ali = SCAnimatorBuilder.BuildAli(anim.missing);
                SCAnimatorBuilder.BuildDog(anim.missing);
                log.AppendLine("Animator: SC_Insan, " + (ali ? "SC_Ali, " : "") + "SC_Kopek. Eksik klip: " + (anim.missing.Count == 0 ? "yok" : string.Join(", ", anim.missing)));
                log.AppendLine("Animasyon kütüphanesi (Quaternius CC0 + CMU mocap):\n" + SCAnimLibrary.Validate() +
                               $"Kütüphaneden kullanılan klip: {anim.fromLibrary.Count}");
                log.AppendLine($"Blend tree hızları (normalize): ayakta {anim.standMax:0.00}, çömelme {anim.crouchMax:0.00}, yatma {anim.proneMax:0.00}");
                Step("Prefablar", 0.7f);
                foreach (var l in SCPrefabBuilder.BuildAll(anim)) log.AppendLine(l);
                if (ali) SCAliMovementSetup.AfterControllerBuilt(false);
                Step("Web içeriği", 0.8f);
                SCWebKurulum.Hepsi(log);
                Step("Test sahnesi", 0.85f);
                SCSceneBuilder.Build();
                log.AppendLine("Test sahnesi: " + SCPaths.TestScene);
                Step("Lobi", 0.92f);
                SCPhase6Integration.BuildLobbyScene();
                log.AppendLine("Lobi sahnesi: " + SCPhase6Integration.LobbyScene);
                OyunSahneKurulumu.Listele();   // hangi sahneyle açılacağı: SCOyunAyar.YeniAkis
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e)
            {
                Debug.LogException(e);
                log.AppendLine("HATA: " + e.Message);
                // yarım kurulumla derlemeye devam edilmesin: bulutta hata yukarı iletilir ve derleme durur
                if (Application.isBatchMode) { Debug.Log("[SonCephe] Kurulum yarıda kaldı:\n" + log); throw; }
            }
            finally { EditorUtility.ClearProgressBar(); }
            Debug.Log("[SonCephe] Kurulum özeti:\n" + log);
            if (interactive) EditorUtility.DisplayDialog("Son Cephe – Kurulum", log.ToString(), "Tamam");
        }

        static void Step(string name, float p) => EditorUtility.DisplayProgressBar("Son Cephe – Kurulum", name + "…", p);

        // ------------------------------------------------------------ katmanlar
        public static void EnsureLayers(StringBuilder log)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var layers = so.FindProperty("layers");
            var added = new List<string>();
            foreach (var name in SCLayers.All)
            {
                bool exists = false;
                for (int i = 0; i < layers.arraySize; i++) if (layers.GetArrayElementAtIndex(i).stringValue == name) { exists = true; break; }
                if (exists) continue;
                for (int i = SCLayers.FirstLayerIndex; i < layers.arraySize; i++)
                {
                    var sp = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(sp.stringValue)) { sp.stringValue = name; added.Add(name + "=" + i); break; }
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine("Katmanlar: " + (added.Count == 0 ? "hazır" : string.Join(", ", added)));
        }

        // ------------------------------------------------------------ oyuncu ayarları
        public static void PlayerSettingsSetup(StringBuilder log)
        {
            PlayerSettings.companyName = "SonCephe";
            PlayerSettings.productName = "Son Cephe";   // kullanıcı kararı: ekranda "Unity" yazmasın; yayındaki uygulamadan paket kimliğiyle ayrılır
            PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.showUnityLogo = false;   // Unity 6: kişisel lisansta da kapatılabilir
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PaketKimligi);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, PaketKimligi);
            PlayerSettings.bundleVersion = "0.1.0";

            // yalnızca yatay ekran
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.iOS, new[] { GraphicsDeviceType.Metal });
            PlayerSettings.iOS.targetOSVersionString = "15.0";      // en düşük hedef: iPhone 8 Plus, iOS 15
            PlayerSettings.iOS.microphoneUsageDescription = "Takım arkadaşlarınla sesli konuşabilmen için mikrofon kullanılır. Mikrofon yalnızca sen açtığında çalışır.";
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS, ManagedStrippingLevel.Low);
            // Low bilerek: URP ve ayar kodu yansıma (reflection) kullanır, daha yüksek ayıklama Editor'de denenmeden açılmaz
            PlayerSettings.stripEngineCode = true;               // kullanılmayan motor modülleri pakete girmez
            PlayerSettings.stripUnusedMeshComponents = false;    // malzemesi oyunda değişen ağlar var (silah ve araç desenleri uv2/uv3 okur): ilk malzemeye bakıp atılan köşe verisi geri gelmez
            PlayerSettings.gcIncremental = true;                 // çöp toplama karelere bölünür (ani takılma azalır)
            PlayerSettings.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            PlayerSettings.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(SCPaths.UI + "/Ikon.png");
            if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            log.AppendLine("Oyuncu ayarları: Son Cephe, " + PaketKimligi + ", yatay ekran, Linear, IL2CPP ARM64, Vulkan/GLES3, Metal, iOS 15+, Android 8.0+.");
        }

        // ------------------------------------------------------------ URP
        public static void EnsureURP(StringBuilder log)
        {
            var current = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (current != null) { log.AppendLine("URP: mevcut varlık kullanılıyor (" + current.name + ")."); ApplyToQuality(current); return; }
            Directory.CreateDirectory(SCPaths.Settings);
            string rdPath = SCPaths.Settings + "/SC_URP_Renderer.asset";
            string assetPath = SCPaths.Settings + "/SC_URP_Mobil.asset";
            var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rdPath);
            if (rd == null)
            {
                rd = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rd, rdPath);
            }
            if (rd.postProcessData == null)
                rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            EditorUtility.SetDirty(rd);
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (asset == null)
            {
                asset = UniversalRenderPipelineAsset.Create(rd);
                AssetDatabase.CreateAsset(asset, assetPath);
            }
            asset.supportsHDR = true;
            asset.msaaSampleCount = 1;
            asset.renderScale = 1f;
            asset.shadowDistance = 60f;
            asset.shadowCascadeCount = 2;
            EditorUtility.SetDirty(asset);
            GraphicsSettings.defaultRenderPipeline = asset;
            ApplyToQuality(asset);
            AssetDatabase.SaveAssets();
            log.AppendLine("URP: SC_URP_Mobil oluşturuldu ve etkinleştirildi.");
        }

        static void ApplyToQuality(RenderPipelineAsset asset)
        {
            int cur = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                if (QualitySettings.renderPipeline == null) QualitySettings.renderPipeline = asset;
            }
            QualitySettings.SetQualityLevel(cur, false);
        }

        // ------------------------------------------------------------ modeller
        static void EnsureModelImport(StringBuilder log)
        {
            int re = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { SCPaths.Models }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is ModelImporter mi)) continue;
                if (mi.userData != null && mi.userData.Contains(SCImportPostprocessor.Marker)) continue;
                // proje SON CEPHE betikleri derlenmeden önce içe aktarılmış: ayarları yeniden uygula
                mi.userData = "";
                mi.clipAnimations = new ModelImporterClipAnimation[0];
                mi.SaveAndReimport();
                re++;
            }
            foreach (var n in SCPaths.Humans)
                if (!File.Exists(SCPaths.ModelPath(n))) log.AppendLine("EKSİK MODEL: " + n);
            log.AppendLine("Modeller: içe aktarma ayarları " + (re == 0 ? "doğru" : re + " model yeniden içe aktarıldı"));
        }
    }
}
