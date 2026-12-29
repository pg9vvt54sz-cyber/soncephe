using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Editor'ü elle açmadan bulutta hazırlık: üretilen sahne/prefab/malzeme/Animator'lar kurulur ve denetlenir.
    /// Eksik ya da bozuk bir şey varsa istisna atılır ve derleme DURUR; yarım kurulumdan paket çıkmaz.
    ///
    /// Unity Build Automation → Advanced Settings → "Pre-export method": SonCephe.EditorTools.SCBulut.OnExport
    /// Komut satırı → SCBuild.CI
    ///
    /// Ortam değişkenleri:
    ///   SC_HARITA=1        eski Yıkık Şehir haritası da kurulur (uzun sürer; ilk derlemelerde kapalı)
    ///   SC_SKIP_NAVMESH=1  haritada NavMesh fırınlanmaz
    ///   SC_YAPI_NO         paket yapı numarası (Android versionCode, iOS build number)
    /// </summary>
    public static class SCBulut
    {
        public const string RaporYolu = "Derleme/kurulum_raporu.txt";

        static bool Acik(string ad) => Environment.GetEnvironmentVariable(ad) == "1";

        /// <summary>Unity Build Automation, paketi kendisi derlemeden önce çağırır.</summary>
        public static void OnExport()
        {
            Hazirla(true);
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android) SCPerformansKurulumu.AndroidPaket(EditorUserBuildSettings.buildAppBundle);
        }

        public static void Hazirla(bool mobil)
        {
            var log = new StringBuilder();
            log.AppendLine("Unity " + Application.unityVersion + ", hedef " + EditorUserBuildSettings.activeBuildTarget);
            try
            {
                if (!File.Exists(SCPaths.TestScene) || !File.Exists(SCPhase6Integration.LobbyScene)) SCSetup.RunAll(false);
                if (Acik("SC_HARITA") && !File.Exists(SCMapBuilder.MasterScene) && File.Exists(SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json"))
                {
                    SCMapBuilder.BuildAllAuto();
                    if (!Acik("SC_SKIP_NAVMESH")) SCMapBuilder.BakeNavMeshAuto();
                    SCPhase6Integration.BuildLobbyScene();   // lobi arka planı harita modelleriyle
                }
                SahneListesi();
                YapiNumarasi();
                SCPerformansKurulumu.Uygula(log, mobil);     // tekrar çalıştırılabilir: doğru olan varlık yeniden içe aktarılmaz
                AssetDatabase.SaveAssets();

                var sorun = Denetle();
                log.AppendLine(sorun.Count == 0 ? "DENETİM: temiz" : "DENETİM: " + sorun.Count + " sorun");
                foreach (var s in sorun) log.AppendLine("  ✘ " + s);
                if (sorun.Count > 0) throw new InvalidOperationException("Kurulum denetimi başarısız: " + string.Join(" | ", sorun));
            }
            catch (Exception e) { log.AppendLine("HATA: " + e); throw; }
            finally
            {
                Directory.CreateDirectory(Path.GetDirectoryName(RaporYolu));
                File.WriteAllText(RaporYolu, log.ToString());
                Debug.Log("[SonCephe] Bulut hazırlığı:\n" + log);
            }
        }

        /// <summary>Lobi ilk, test sahnesi ikinci; dosyası olmayan kayıtlar çıkarılır.</summary>
        static void SahneListesi()
        {
            var yollar = new List<string> { SCPhase6Integration.LobbyScene, SCPaths.TestScene };
            foreach (var s in EditorBuildSettings.scenes) if (s.enabled && !yollar.Contains(s.path)) yollar.Add(s.path);
            EditorBuildSettings.scenes = yollar.Where(File.Exists).Select(y => new EditorBuildSettingsScene(y, true)).ToArray();
        }

        static void YapiNumarasi()
        {
            if (!int.TryParse(Environment.GetEnvironmentVariable("SC_YAPI_NO"), out int no) || no <= 0) return;
            PlayerSettings.Android.bundleVersionCode = no;
            PlayerSettings.iOS.buildNumber = no.ToString();
        }

        /// <summary>Yalnızca okur. Oyunun açılması için şart olan üretilmiş varlıkları sayar.</summary>
        public static List<string> Denetle()
        {
            var s = new List<string>();
            void Olmali<T>(string yol) where T : UnityEngine.Object { if (AssetDatabase.LoadAssetAtPath<T>(yol) == null) s.Add("yok: " + yol); }

            if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset)) s.Add("URP varlığı atanmamış");
            foreach (var ad in Core.SCLayers.All) if (LayerMask.NameToLayer(ad) < 0) s.Add("katman yok: " + ad);
            if (PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS) == "com.soncephe.oyun") s.Add("paket kimliği yayındaki uygulamayla aynı");

            Olmali<SceneAsset>(SCPhase6Integration.LobbyScene);
            Olmali<SceneAsset>(SCPaths.TestScene);
            foreach (var n in new[] { "Erkek", "Askim" }) PrefabDenetle(SCPrefabBuilder.PlayerPrefabPath(n), s);
            foreach (var n in SCPaths.Humans)
            {
                PrefabDenetle(SCPrefabBuilder.CharPrefabPath(n), s);
                var a = SCAvatarTools.LoadAvatar(SCPaths.ModelPath(n));
                if (a == null || !a.isValid || !a.isHuman) s.Add("Humanoid avatar geçersiz: " + n);
            }
            PrefabDenetle(SCPrefabBuilder.DogPrefabPath, s);
            foreach (var n in SCPaths.Weapons) PrefabDenetle(SCPrefabBuilder.WeaponPrefabPath(n), s);
            if (EditorBuildSettings.scenes.Length < 2) s.Add("derleme listesinde " + EditorBuildSettings.scenes.Length + " sahne var, en az 2 olmalı");
            return s;
        }

        static void PrefabDenetle(string yol, List<string> s)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (go == null) { s.Add("yok: " + yol); return; }
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) s.Add("eksik betik: " + yol + " → " + t.name);
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                foreach (var m in r.sharedMaterials)
                    if (m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader") { s.Add("malzeme eksik ya da bozuk: " + yol + " → " + r.name); break; }
            }
            var an = go.GetComponentInChildren<Animator>(true);
            if (an != null && an.runtimeAnimatorController == null) s.Add("Animator denetleyicisi yok: " + yol);
        }
    }

    /// <summary>
    /// Sahneler depoda durmaz, OnExport üretir. Buluttaki "Pre-export method" alanı boş kalırsa boş bir uygulama "başarılı" görünmesin:
    /// sahneler yoksa derleme nedeni yazarak durur.
    /// </summary>
    sealed class SCBulutKapisi : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;
        public void OnPreprocessBuild(BuildReport report)
        {
            if (!Application.isBatchMode || (File.Exists(SCPhase6Integration.LobbyScene) && File.Exists(SCPaths.TestScene))) return;
            throw new BuildFailedException("[SonCephe] Sahneler üretilmemiş. Unity Build Automation'da Pre-export method alanına SonCephe.EditorTools.SCBulut.OnExport yazın.");
        }
    }
}
