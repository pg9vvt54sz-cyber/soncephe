using System.Collections.Generic;
using System.IO;
using SonCephe.Cameras;
using SonCephe.Map;
using SonCephe.Profile;
using SonCephe.UI.Lobby;
using SonCephe.UI.Mobile;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 6-9 bağlantıları: lobi sahnesi (derleme listesinde ilk sahne), mobil HUD ve ayarlar, profil kaydı,
    /// lobide seçilen karakterin haritada kullanılması, grafik kalite seviyeleri.
    /// </summary>
    public static class SCPhase6Integration
    {
        public const string LobbyScene = SCPaths.Scenes + "/Lobi.unity";

        [MenuItem("Son Cephe/Lobi/Lobi Sahnesini Kur")]
        public static void BuildLobbyMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildLobbyScene();
            EditorSceneManager.OpenScene(LobbyScene);
        }

        [MenuItem("Son Cephe/Lobi/Lobiyi Aç")]
        public static void OpenLobby()
        {
            if (!File.Exists(LobbyScene)) { BuildLobbyMenu(); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(LobbyScene);
        }

        // ------------------------------------------------------------ oyun sahneleri
        /// <summary>Oyun sahnelerine: mobil HUD, maç sonucu kaydı.</summary>
        public static void InstallInGameScene(MapInfoAsset info)
        {
            if (Object.FindFirstObjectByType<MobileHud>() == null)
            {
                var hud = new GameObject("MobilKontroller").AddComponent<MobileHud>();
                hud.mapInfo = info;
            }
            if (Object.FindFirstObjectByType<MatchProfileRecorder>() == null)
                new GameObject("ProfilKaydi").AddComponent<MatchProfileRecorder>();
        }

        /// <summary>Harita sahnesi: Aşkım oyuncusu da (kapalı) yerleştirilir, seçiciye bağlanır.</summary>
        public static void InstallCharacterSelector(GameObject erkek, CameraRig rig, MapStreamer streamer, Dog.DogCompanion dog, System.Action<GameObject> configure)
        {
            if (erkek == null) return;
            var askimPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath("Askim"));
            GameObject askim = null;
            if (askimPrefab != null)
            {
                askim = (GameObject)PrefabUtility.InstantiatePrefab(askimPrefab);
                askim.transform.SetPositionAndRotation(erkek.transform.position, erkek.transform.rotation);
                configure?.Invoke(askim);
                askim.SetActive(false);
            }
            // Erkek açık kalır (diğer kurucular onu bulur); seçici (çalışma sırası -1000) Awake'te seçilmeyeni, onun Awake'i çalışmadan kapatır.
            var sel = new GameObject("KarakterSecici").AddComponent<LocalPlayerSelector>();
            sel.erkek = erkek; sel.askim = askim; sel.rig = rig; sel.streamer = streamer; sel.dog = dog;
        }

        // ------------------------------------------------------------ lobi
        public static void BuildLobbyScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ışık: gün batımı
            var sunGo = new GameObject("Gunes");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional; sun.color = new Color(1f, 0.62f, 0.36f); sun.intensity = 1.6f; sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(9f, 200f, 0f);   // kameraya karşı alçak güneş (ters ışık)
            RenderSettings.sun = sun;
            var fill = new GameObject("DolguIsik").AddComponent<Light>();
            fill.type = LightType.Directional; fill.color = new Color(0.45f, 0.55f, 0.75f); fill.intensity = 0.45f; fill.shadows = LightShadows.None;
            fill.transform.rotation = Quaternion.Euler(25f, 20f, 0f);
            var sky = AssetDatabase.LoadAssetAtPath<Material>(SCMapBuilder.MatDir + "/M_Harita_Gokyuzu.mat");
            if (sky != null)
            {
                var s = new Material(sky) { name = "M_Lobi_Gokyuzu" };
                if (s.HasProperty("_SunSize")) s.SetFloat("_SunSize", 0.06f);
                if (s.HasProperty("_AtmosphereThickness")) s.SetFloat("_AtmosphereThickness", 1.7f);
                if (s.HasProperty("_Exposure")) s.SetFloat("_Exposure", 0.9f);
                AssetDatabase.CreateAsset(s, SCPaths.Root + "/Data/M_Lobi_Gokyuzu.mat");
                RenderSettings.skybox = s;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.45f, 0.42f); RenderSettings.ambientEquatorColor = new Color(0.4f, 0.3f, 0.25f); RenderSettings.ambientGroundColor = new Color(0.12f, 0.1f, 0.09f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.012f; RenderSettings.fogColor = new Color(0.55f, 0.36f, 0.26f);

            // zemin: ıslak, yansımalı asfalt
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Zemin"; ground.transform.localScale = new Vector3(20f, 1f, 20f);
            var gm = new Material(SCMaterialBuilder.LitShader()) { name = "M_Lobi_Zemin" };
            gm.SetColor("_BaseColor", new Color(0.13f, 0.12f, 0.11f)); gm.SetFloat("_Smoothness", 0.82f); gm.SetFloat("_Metallic", 0.05f);
            AssetDatabase.CreateAsset(gm, SCPaths.Root + "/Data/M_Lobi_Zemin.mat");
            ground.GetComponent<Renderer>().sharedMaterial = gm;
            SCLayersEditor(ground);

            // arka plan: haritanın gerçek Tripo/prop modelleri
            var bgRoot = new GameObject("ArkaPlan").transform;
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Harabe_Apt_1"), new Vector3(-24f, 0f, 38f), 15f);
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Harabe_Apt_2"), new Vector3(26f, 0f, 44f), -20f);
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Harabe_Apt_3"), new Vector3(-6f, 0f, 70f), 0f);
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Ucak_Enkaz_1"), new Vector3(16f, 0f, 20f), -35f);
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Harabe_Ev_1"), new Vector3(-16f, 0f, 18f), 30f);
            Put(bgRoot, SCMapBuilder.PrefabPath("tripo", "Tank_Enkaz_1"), new Vector3(34f, 0f, 28f), 60f);
            Put(bgRoot, SCPrefabBuilder.PropPrefabPath("PatlamisAraba"), new Vector3(-6.5f, 0f, 7f), 35f);
            Put(bgRoot, SCMapBuilder.PrefabPath("prop", "Moloz_Yigini_Buyuk"), new Vector3(-10f, 0f, 11f), 0f);
            Put(bgRoot, SCMapBuilder.PrefabPath("prop", "Moloz_Yigini_Kucuk"), new Vector3(7f, 0f, 9f), 40f);
            Put(bgRoot, SCMapBuilder.PrefabPath("prop", "Varil_Yanan"), new Vector3(5f, 0f, 12f), 0f);
            for (int i = 0; i < 3; i++) Smoke(bgRoot, new Vector3(-20f + i * 22f, 2f, 40f + i * 8f));

            // sahne: karakterler ve köpek
            var stage = new GameObject("Sahne").transform;
            stage.position = Vector3.zero;
            GameObject Char(string n)
            {
                var p = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.CharPrefabPath(n));
                if (p == null) return null;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(p);
                go.transform.SetParent(stage, false);
                go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                return go;
            }
            var erkek = Char("Erkek");
            var askim = Char("Askim");
            var dogPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.DogPrefabPath);
            if (dogPrefab != null)
            {
                var d = (GameObject)PrefabUtility.InstantiatePrefab(dogPrefab);
                d.transform.SetPositionAndRotation(new Vector3(1.1f, 0f, -0.5f), Quaternion.Euler(0f, 200f, 0f));
                var dc = d.GetComponent<Dog.DogCompanion>();
                if (dc != null && erkek != null) dc.owner = erkek.transform;
            }

            // kamera ve son işleme
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 38f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 400f;
            camGo.transform.position = new Vector3(0.35f, 1.35f, -4.6f);
            camGo.transform.LookAt(new Vector3(0.35f, 1.05f, 0f));
            camGo.AddComponent<AudioListener>();
            var cd = camGo.AddComponent<UniversalAdditionalCameraData>();
            cd.renderPostProcessing = true; cd.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(SCMapBuilder.DataDir + "/Harita_SonIsleme.asset");
            if (profile != null) { var v = new GameObject("SonIsleme").AddComponent<Volume>(); v.isGlobal = true; v.sharedProfile = profile; }

            var lobby = new GameObject("Lobi").AddComponent<LobbyController>();
            lobby.erkek = erkek; lobby.askim = askim; lobby.stage = stage;
            lobby.mapScene = Path.GetFileNameWithoutExtension(SCMapBuilder.MasterScene);
            lobby.testScene = Path.GetFileNameWithoutExtension(SCPaths.TestScene);

            Directory.CreateDirectory(SCPaths.Scenes);
            EditorSceneManager.SaveScene(scene, LobbyScene);
            // lobi derleme listesinde ilk sahne
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path == LobbyScene);
            list.Insert(0, new EditorBuildSettingsScene(LobbyScene, true));
            EditorBuildSettings.scenes = list.ToArray();
            SetupQualityLevels();
            Debug.Log("[SonCephe] Lobi sahnesi kuruldu: " + LobbyScene);
        }

        static void SCLayersEditor(GameObject go) { go.layer = Core.SCLayers.Get(Core.SCLayers.Environment); }

        static void Put(Transform parent, string path, Vector3 pos, float yaw)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (p == null) { Debug.Log("[SonCephe] Lobi arka planı: " + path + " yok (önce haritayı kurun); atlandı."); return; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(p, parent);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
        }

        static void Smoke(Transform parent, Vector3 pos)
        {
            var go = new GameObject("Duman");
            go.transform.SetParent(parent, false); go.transform.position = pos;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 14f; main.startSpeed = 1.6f; main.startSize = new ParticleSystem.MinMaxCurve(6f, 12f);
            main.startColor = new Color(0.16f, 0.15f, 0.15f, 0.55f); main.maxParticles = 60; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 3f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 8f; sh.radius = 1.5f;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.x = new ParticleSystem.MinMaxCurve(1.2f); vel.space = ParticleSystemSimulationSpace.World;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(0.2f, 0.18f, 0.17f), 0f), new GradientColorKey(new Color(0.35f, 0.3f, 0.28f), 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.15f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SCPaths.Root + "/Data/M_Lobi_Duman.mat");
            if (mat == null)
            {
                var golge = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                if (golge == null) golge = Shader.Find("Sprites/Default");
                mat = new Material(golge) { name = "M_Lobi_Duman" };
                AssetDatabase.CreateAsset(mat, SCPaths.Root + "/Data/M_Lobi_Duman.mat");
            }
            r.sharedMaterial = mat;
        }

        /// <summary>Düşük/Orta/Yüksek/Ultra kalite seviyeleri yoksa adlarını ve temel değerlerini ayarlar (GraphicsManager çalışma zamanında uygular).</summary>
        static void SetupQualityLevels()
        {
            // QualitySettings seviyelerini editörden eklemek proje ayarlarını değiştirir; seviyeler yoksa GraphicsManager doğrudan
            // gölge/LOD/çizim ölçeği değerlerini uygular. Burada yalnızca varsayılan kaliteyi Orta'ya çekeriz.
            if (QualitySettings.names.Length >= 2) QualitySettings.SetQualityLevel(1, false);
        }
    }
}
