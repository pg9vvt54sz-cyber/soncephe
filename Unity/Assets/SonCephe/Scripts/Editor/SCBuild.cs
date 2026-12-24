using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Mobil derlemeler. Menü: Son Cephe → Derleme. Komut satırı (batchmode):
    ///   Unity -batchmode -quit -projectPath . -executeMethod SonCephe.EditorTools.SCBuild.IOS
    /// iOS çıktısı bir Xcode projesidir; IPA'yı macOS'ta Tools/Derleme/ipa_olustur.sh üretir.
    /// </summary>
    public static class SCBuild
    {
        const string OutDir = "Derleme";

        static string[] Scenes() => EditorBuildSettings.scenes.Where(s => s.enabled && File.Exists(s.path)).Select(s => s.path).ToArray();

        static bool Run(BuildTarget target, string path, BuildOptions opt = BuildOptions.None)
        {
            var scenes = Scenes();
            if (scenes.Length == 0) { Debug.LogError("[SonCephe] Derleme listesinde sahne yok: önce kurulumu çalıştırın."); return false; }
            var rep = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scenes, target = target, locationPathName = path, options = opt });
            bool ok = rep.summary.result == BuildResult.Succeeded;
            Debug.Log("[SonCephe] Derleme " + target + ": " + rep.summary.result + " → " + path + " (" + rep.summary.totalErrors + " hata)");
            if (Application.isBatchMode && !ok) EditorApplication.Exit(1);
            return ok;
        }

        [MenuItem("Son Cephe/Derleme/iOS Xcode Projesi")]
        public static void IOS()
        {
            PlayerSettings.iOS.appleEnableAutomaticSigning = false; // imzasız IPA için; App Store derlemesinde Xcode'da imzalayın
            Run(BuildTarget.iOS, OutDir + "/iOS");
        }

        [MenuItem("Son Cephe/Derleme/Android APK")]
        public static void AndroidApk()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            SCPerformansKurulumu.AndroidPaket(false);
            Run(BuildTarget.Android, OutDir + "/Android/SonCephe.apk", BuildOptions.CompressWithLz4HC);
        }

        [MenuItem("Son Cephe/Derleme/Tarayıcı (WebGL)")]
        public static void WebGL()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; // her sunucuda (GitHub Pages dahil) açılsın
            PlayerSettings.WebGL.dataCaching = true;
            Run(BuildTarget.WebGL, OutDir + "/WebGL");
        }

        /// <summary>
        /// Bulut derlemesi (GitHub Actions / GameCI). Proje ilk kez açıldığında kurulum, harita, NavMesh ve lobi
        /// burada soru sormadan üretilir, ardından istenen hedef derlenir.
        ///   -executeMethod SonCephe.EditorTools.SCBuild.CI -scTarget iOS|Android|AndroidAab|WebGL
        /// </summary>
        public static void CI()
        {
            string target = "Android";
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == "-scTarget") target = args[i + 1];
            Debug.Log("[SonCephe] Bulut derlemesi: " + target);
            try
            {
                if (!File.Exists(SCPaths.TestScene)) SCSetup.RunAll(false);
                if (!File.Exists(SCMapBuilder.MasterScene) && File.Exists(SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json"))
                {
                    SCMapBuilder.BuildAllAuto();
                    if (System.Environment.GetEnvironmentVariable("SC_SKIP_NAVMESH") != "1") SCMapBuilder.BakeNavMeshAuto();
                }
                SCPhase6Integration.BuildLobbyScene();
                // tekrar çalıştırılabilir: ayarı zaten doğru olan varlık yeniden içe aktarılmaz
                var perf = new System.Text.StringBuilder();
                SCPerformansKurulumu.Uygula(perf, target != "WebGL");
                Debug.Log("[SonCephe] Performans kurulumu:\n" + perf);
                AssetDatabase.SaveAssets();
            }
            catch (System.Exception e) { Debug.LogException(e); if (Application.isBatchMode) EditorApplication.Exit(1); return; }

            switch (target)
            {
                case "iOS": IOS(); break;
                case "AndroidAab": AndroidAab(); break;
                case "WebGL": WebGL(); break;
                default: AndroidApk(); break;
            }
        }

        [MenuItem("Son Cephe/Derleme/Android AAB")]
        public static void AndroidAab()
        {
            EditorUserBuildSettings.buildAppBundle = true;
            SCPerformansKurulumu.AndroidPaket(true);
            Run(BuildTarget.Android, OutDir + "/Android/SonCephe.aab", BuildOptions.CompressWithLz4HC);
        }
    }
}
