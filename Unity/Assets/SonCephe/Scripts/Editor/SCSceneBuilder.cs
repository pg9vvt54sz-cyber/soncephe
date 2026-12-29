using System.Collections.Generic;
using System.IO;
using SonCephe.Cameras;
using SonCephe.Core;
using SonCephe.DebugTools;
using SonCephe.Dog;
using SonCephe.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#if SC_AI_NAV
using Unity.AI.Navigation;
using UnityEngine.AI;
#endif

namespace SonCephe.EditorTools
{
    /// <summary>
    /// "Sahne_KarakterTest": karakter ve animasyon sisteminin test parkuru.
    /// Rampalar (yürünebilir/dik), merdiven + platform, çömelme ve yatma tünelleri, zıplama kutuları,
    /// kamera çarpışma duvarları, ölçek için proplar, yan yana 4 karakter (retarget karşılaştırması), köpek ve test paneli.
    /// </summary>
    public static class SCSceneBuilder
    {
        static int s_Env;
        static Material s_Concrete, s_Ground, s_Accent;

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            s_Env = SCLayers.Get(SCLayers.Environment);
            var grid = SCMaterialBuilder.GridTexture();
            s_Ground = SCMaterialBuilder.Solid("M_TestZemin", new Color(0.62f, 0.6f, 0.57f), 0.15f, grid);
            s_Ground.SetTextureScale("_BaseMap", new Vector2(60f, 60f));
            s_Concrete = SCMaterialBuilder.Solid("M_TestBeton", new Color(0.55f, 0.53f, 0.5f), 0.1f, grid);
            s_Accent = SCMaterialBuilder.Solid("M_TestSari", new Color(0.85f, 0.62f, 0.12f), 0.3f);

            Lighting();
            var env = new GameObject("Cevre").transform;
            Box(env, "Zemin", new Vector3(0, -0.1f, 0), new Vector3(120, 0.2f, 120), Quaternion.identity, s_Ground);
            Course(env);
            Props(env);

            // oyuncu
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath("Erkek"));
            var player = playerPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab) : null;
            if (player != null) player.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            // kamera
            var rigGo = new GameObject("KameraRig");
            var rig = rigGo.AddComponent<CameraRig>();
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(rigGo.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 1500f; cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();
            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            rig.cam = cam;
            if (player != null) rig.target = player.transform;
            camGo.transform.position = new Vector3(0.5f, 1.8f, -2.6f);

            // yan yana karakterler
            var puppets = new List<CharacterPuppet>();
            string[] names = SCPaths.Humans;
            for (int i = 0; i < names.Length; i++)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.CharPrefabPath(names[i]));
                if (prefab == null) continue;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.transform.SetPositionAndRotation(new Vector3(-3.6f + i * 2.4f, 0f, 6f), Quaternion.Euler(0f, 180f, 0f));
                var pp = go.AddComponent<CharacterPuppet>();
                puppets.Add(pp);
                Label(go.transform, CharacterLabel(names[i]));
            }

            // köpek
            DogCompanion dog = null;
            var dogPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.DogPrefabPath);
            if (dogPrefab != null)
            {
                var d = (GameObject)PrefabUtility.InstantiatePrefab(dogPrefab);
                d.transform.SetPositionAndRotation(new Vector3(1.2f, 0f, -0.8f), Quaternion.identity);
                dog = d.GetComponent<DogCompanion>();
                if (dog != null && player != null) dog.owner = player.transform;
            }

#if SC_AI_NAV
            var navGo = new GameObject("NavMesh");
            var surface = navGo.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1 << s_Env;
            navGo.AddComponent<RuntimeNavMeshBaker>().surface = surface;
#endif

            var panelGo = new GameObject("TestPaneli");
            var panel = panelGo.AddComponent<AnimationTestPanel>();
            panel.player = player != null ? player.GetComponent<PlayerController>() : null;
            panel.puppets = puppets;
            panel.dog = dog;
            panel.cameraRig = rig;

            // Aşama 3: savaş efektleri, yağma, envanter ekranı, maç yöneticisi ve HUD (oyuncu sahnede olduktan sonra)
            SCPhase3Integration.InstallInScene();
            // Aşama 4: araç HUD'u, araçlar ve (kapalı) uçaktan atlama yöneticisi
            SCPhase4Integration.InstallInTestScene();
            // Aşama 5: gece-gündüz, hava, düşman botlar
            SCPhase5Integration.InstallInTestScene();
            // Aşama 6-8: mobil kontroller, ayarlar, profil kaydı
            SCPhase6Integration.InstallInGameScene(null);

            Directory.CreateDirectory(SCPaths.Scenes);
            EditorSceneManager.SaveScene(scene, SCPaths.TestScene);
            AddToBuild(SCPaths.TestScene);
        }

        static string CharacterLabel(string n) => n == "Askim" ? "Aşkım" : "Asker (Erkek)";

        static void Label(Transform parent, string text)
        {
            var go = new GameObject("Etiket");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 2.15f, 0f);
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text; tm.characterSize = 0.06f; tm.fontSize = 48; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center;
            tm.color = new Color(1f, 0.8f, 0.25f);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) { tm.font = font; go.GetComponent<MeshRenderer>().sharedMaterial = font.material; }   // malzemesiz yazı pembe çizilir
        }

        public static void AddToBuild(string path)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (list.Exists(s => s.path == path)) return;
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Quaternion rot, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(pos, rot);
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = m;
            go.layer = s_Env;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            return go;
        }

        static void Ramp(Transform p, string name, Vector3 basePos, float angle, float length, float width, float yaw)
        {
            float h = Mathf.Sin(angle * Mathf.Deg2Rad) * length;
            float d = Mathf.Cos(angle * Mathf.Deg2Rad) * length;
            Quaternion r = Quaternion.Euler(-angle, yaw, 0f);
            Vector3 center = basePos + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, h * 0.5f - 0.05f, d * 0.5f);
            Box(p, name, center, new Vector3(width, 0.1f, length), r, s_Concrete);
        }

        static void Course(Transform env)
        {
            var c = new GameObject("TestParkuru").transform;
            c.SetParent(env, false);

            // rampalar: 15° ve 35° yürünebilir, 58° dik (kayar)
            Ramp(c, "Rampa_15", new Vector3(-14f, 0f, 4f), 15f, 8f, 3f, 0f);
            Ramp(c, "Rampa_35", new Vector3(-18.5f, 0f, 4f), 35f, 5f, 3f, 0f);
            Ramp(c, "Rampa_58_Dik", new Vector3(-23f, 0f, 4f), 58f, 4f, 3f, 0f);

            // merdiven (12 basamak × 0.18 m) + platform + korkuluk
            const int steps = 12; const float rise = 0.18f, run = 0.3f;
            var stairs = new GameObject("Merdiven").transform; stairs.SetParent(c, false);
            for (int i = 0; i < steps; i++)
            {
                float hh = rise * (i + 1);   // basamak zemine kadar dolu (altından geçilmez)
                Box(stairs, "Basamak_" + (i + 1), new Vector3(10f, hh * 0.5f, 4f + run * (i + 0.5f)), new Vector3(2f, hh, run), Quaternion.identity, s_Concrete);
            }
            float top = rise * steps;
            Box(c, "Platform", new Vector3(10f, top * 0.5f, 4f + run * steps + 2f), new Vector3(4f, top, 4f), Quaternion.identity, s_Concrete);
            Box(c, "Korkuluk_Sol", new Vector3(8.05f, top + 0.5f, 4f + run * steps + 2f), new Vector3(0.08f, 1f, 4f), Quaternion.identity, s_Accent);
            Box(c, "Korkuluk_Arka", new Vector3(10f, top + 0.5f, 4f + run * steps + 3.95f), new Vector3(4f, 1f, 0.08f), Quaternion.identity, s_Accent);

            // çömelme tüneli (tavan 1.35 m) ve yatma tüneli (tavan 0.75 m)
            Tunnel(c, "Tunel_Comelme", new Vector3(-4f, 0f, 16f), 1.35f, 6f, 1.6f);
            Tunnel(c, "Tunel_Yatma", new Vector3(-8f, 0f, 16f), 0.75f, 6f, 1.6f);

            // zıplama kutuları
            Box(c, "Kutu_50cm", new Vector3(4f, 0.25f, 14f), new Vector3(1.2f, 0.5f, 1.2f), Quaternion.identity, s_Accent);
            Box(c, "Kutu_100cm", new Vector3(6f, 0.5f, 14f), new Vector3(1.2f, 1f, 1.2f), Quaternion.identity, s_Accent);

            // kamera çarpışma köşesi ve kapı
            Box(c, "Duvar_A", new Vector3(0f, 1.5f, -8f), new Vector3(8f, 3f, 0.25f), Quaternion.identity, s_Concrete);
            Box(c, "Duvar_B", new Vector3(-4f, 1.5f, -5f), new Vector3(0.25f, 3f, 6f), Quaternion.identity, s_Concrete);
            Box(c, "Kapi_Sol", new Vector3(5.5f, 1.5f, -8f), new Vector3(3f, 3f, 0.25f), Quaternion.identity, s_Concrete);
            Box(c, "Kapi_Ust", new Vector3(4.5f, 2.55f, -8f), new Vector3(1.0f, 0.9f, 0.25f), Quaternion.identity, s_Concrete);
        }

        static void Tunnel(Transform p, string name, Vector3 pos, float height, float length, float width)
        {
            var t = new GameObject(name).transform; t.SetParent(p, false);
            Box(t, "Sol", pos + new Vector3(-width * 0.5f - 0.1f, height * 0.5f, length * 0.5f), new Vector3(0.2f, height, length), Quaternion.identity, s_Concrete);
            Box(t, "Sag", pos + new Vector3(width * 0.5f + 0.1f, height * 0.5f, length * 0.5f), new Vector3(0.2f, height, length), Quaternion.identity, s_Concrete);
            Box(t, "Tavan", pos + new Vector3(0f, height + 0.1f, length * 0.5f), new Vector3(width + 0.4f, 0.2f, length), Quaternion.identity, s_Accent);
        }

        static void Props(Transform env)
        {
            var p = new GameObject("Proplar").transform; p.SetParent(env, false);
            void Put(string n, Vector3 pos, float yaw)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PropPrefabPath(n));
                if (prefab == null) return;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, p);
                go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            }
            Put("YikikBina", new Vector3(-30f, 0f, 30f), 20f);
            Put("Araba", new Vector3(15f, 0f, -6f), 30f);
            Put("PatlamisAraba", new Vector3(-13f, 0f, -9f), -15f);
            Put("Helikopter", new Vector3(28f, 0f, 22f), -40f);
        }

        static void Lighting()
        {
            var sunGo = new GameObject("Gunes");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.8f, 0.6f);
            sun.intensity = 1.7f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.85f;
            sunGo.transform.rotation = Quaternion.Euler(18f, 235f, 0f);
            RenderSettings.sun = sun;

            var sky = AssetDatabase.LoadAssetAtPath<Material>(SCPaths.Materials + "/M_GokyuzuGunBatimi.mat");
            var skyShader = Shader.Find("Skybox/Procedural");
            if (sky == null && skyShader != null)
            {
                sky = new Material(skyShader) { name = "M_GokyuzuGunBatimi" };
                Directory.CreateDirectory(SCPaths.Materials);
                AssetDatabase.CreateAsset(sky, SCPaths.Materials + "/M_GokyuzuGunBatimi.mat");
            }
            if (sky != null)
            {
                sky.SetFloat("_SunSize", 0.05f);
                sky.SetFloat("_AtmosphereThickness", 1.6f);
                sky.SetColor("_SkyTint", new Color(0.65f, 0.5f, 0.45f));
                sky.SetColor("_GroundColor", new Color(0.3f, 0.26f, 0.22f));
                sky.SetFloat("_Exposure", 1.15f);
                RenderSettings.skybox = sky;
            }
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.006f;
            RenderSettings.fogColor = new Color(0.72f, 0.58f, 0.46f);

            // son işleme (post-processing)
            string profPath = SCPaths.Settings + "/SC_TestSahnesi_Volume.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profPath);
            if (profile == null)
            {
                Directory.CreateDirectory(SCPaths.Settings);
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profPath);
                var tm = profile.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.ACES);
                var bloom = profile.Add<Bloom>(true); bloom.intensity.Override(0.35f); bloom.threshold.Override(1.1f);
                var ca = profile.Add<ColorAdjustments>(true); ca.postExposure.Override(0.15f); ca.contrast.Override(12f); ca.saturation.Override(-8f);
                ca.colorFilter.Override(new Color(1f, 0.95f, 0.88f));
                var vig = profile.Add<Vignette>(true); vig.intensity.Override(0.22f);
                foreach (var comp in profile.components) AssetDatabase.AddObjectToAsset(comp, profile);
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            var vol = new GameObject("SonIsleme_Global").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }
    }
}
