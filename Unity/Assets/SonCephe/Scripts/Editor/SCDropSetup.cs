using System.Collections.Generic;
using System.IO;
using SonCephe.Drop;
using SonCephe.Map;
using SonCephe.UI;
using SonCephe.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 4: uçaktan atlama ve paraşüt kurulumu.
    /// InstallInScene: AtlamaYonetimi (DropDirector + uçak kamerası), NakliyeUcagi (DropPlane) ve AtlamaHUD.
    /// InstallOnPlayer / InstallOnCharacter: ParachuteController (+ paraşüt malzemeleri).
    /// Nakliye uçağı modeli Art/Models/Araclar/NakliyeUcagi/NakliyeUcagi.fbx varsa o kullanılır,
    /// yoksa uçak çalışma zamanında kodla kurulan yedek modelle uçar.
    /// </summary>
    public static class SCDropSetup
    {
        public const string PlaneDir = SCPaths.Models + "/Araclar/NakliyeUcagi";
        public const string PlaneFbx = PlaneDir + "/NakliyeUcagi.fbx";
        public const string PlaneJson = PlaneDir + "/NakliyeUcagi.json";
        public const string DataDir = SCPaths.Data + "/Atlama";
        public const string CanopyMatPath = DataDir + "/M_Parasut.mat";
        public const string RopeMatPath = DataDir + "/M_ParasutIpi.mat";
        public const string PlaneMatPath = DataDir + "/M_NakliyeUcagi_Yedek.mat";

        // ------------------------------------------------------------ malzemeler
        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static Shader Find(string a, string b) { var s = Shader.Find(a); return s != null ? s : Shader.Find(b); }
        static Shader Lit() => Find("Universal Render Pipeline/Lit", "Standard");
        static Shader Unlit() => Find("Universal Render Pipeline/Unlit", "Unlit/Color");

        static Material EnsureMaterial(string path, Shader shader, System.Action<Material> setup)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            EnsureFolder(DataDir);
            m = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
            setup?.Invoke(m);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        public static void EnsureMaterials(out Material canopy, out Material rope, out Material planeBody)
        {
            canopy = EnsureMaterial(CanopyMatPath, Lit(), m =>
            {
                if (m.HasProperty("_Cull")) m.SetFloat("_Cull", 0f);   // çift yüzlü kumaş
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.22f);
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
                m.doubleSidedGI = true;
            });
            rope = EnsureMaterial(RopeMatPath, Unlit(), m =>
            {
                var c = new Color(0.13f, 0.13f, 0.11f, 1f);
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
                if (m.HasProperty("_Color")) m.SetColor("_Color", c);
            });
            planeBody = EnsureMaterial(PlaneMatPath, Lit(), m =>
            {
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.35f);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.38f);
            });
        }

        // ------------------------------------------------------------ karakter
        /// <summary>Oyuncuya paraşüt denetleyicisini ekler (varsa korur, malzemeleri bağlar).</summary>
        public static void InstallOnPlayer(GameObject player) => InstallOnCharacter(player);

        /// <summary>Herhangi bir insansı karaktere (takım arkadaşı, düşman) paraşüt denetleyicisi ekler.</summary>
        public static void InstallOnCharacter(GameObject character)
        {
            if (character == null || character.GetComponent<SonCephe.Character.CharacterMotor>() == null) return;
            EnsureMaterials(out var canopy, out var rope, out _);
            var pc = character.GetComponent<ParachuteController>();
            if (pc == null) pc = Undo.AddComponent<ParachuteController>(character);
            if (pc.canopyMaterial == null) pc.canopyMaterial = canopy;
            if (pc.ropeMaterial == null) pc.ropeMaterial = rope;
            if (pc.animator == null) pc.animator = character.GetComponentInChildren<Animator>();
            EditorUtility.SetDirty(pc);
        }

        // ------------------------------------------------------------ sahne
        /// <summary>
        /// Sahneye atlama sistemini kurar. autoStart=true: oyun başında herkes uçakta başlar (harita sahnesi);
        /// false: oyuncu yerde başlar, sistem hazır bekler (test sahnesi, DropDirector.Begin ile başlatılabilir).
        /// </summary>
        public static DropDirector InstallInScene(bool autoStart)
        {
            EnsureMaterials(out _, out _, out var planeBody);

            var dir = Object.FindFirstObjectByType<DropDirector>();
            if (dir == null)
            {
                var root = new GameObject("AtlamaYonetimi");
                Undo.RegisterCreatedObjectUndo(root, "Atlama sistemi");
                dir = root.AddComponent<DropDirector>();
                root.AddComponent<DropPlaneCamera>();
            }
            dir.autoStart = autoStart;

            var mr = Object.FindFirstObjectByType<MapRuntime>();
            if (mr != null && mr.info != null) dir.mapInfo = mr.info;
            if (dir.mapInfo == null)
            {
                foreach (var g in AssetDatabase.FindAssets("t:MapInfoAsset"))
                {
                    dir.mapInfo = AssetDatabase.LoadAssetAtPath<MapInfoAsset>(AssetDatabase.GUIDToAssetPath(g));
                    if (dir.mapInfo != null) break;
                }
            }

            if (dir.plane == null)
            {
                var pgo = new GameObject("NakliyeUcagi");
                pgo.transform.SetParent(dir.transform, false);
                pgo.transform.position = new Vector3(0f, -500f, 0f);   // başlayana kadar görünmez, haritadan uzak
                dir.plane = pgo.AddComponent<DropPlane>();
            }
            dir.plane.speed = dir.planeSpeed;
            if (dir.plane.bodyMaterial == null) dir.plane.bodyMaterial = planeBody;
            ConfigurePlaneModel(dir.plane);

            if (Object.FindFirstObjectByType<DropHud>() == null)
            {
                var hud = new GameObject("AtlamaHUD");
                Undo.RegisterCreatedObjectUndo(hud, "Atlama HUD");
                hud.AddComponent<DropHud>();
            }

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                Undo.RegisterCreatedObjectUndo(es, "EventSystem");
                es.AddComponent<EventSystem>();
#if SC_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }

            var player = Object.FindFirstObjectByType<SonCephe.Player.PlayerController>();
            if (player != null) InstallOnPlayer(player.gameObject);

            EditorUtility.SetDirty(dir);
            EditorUtility.SetDirty(dir.plane);
            var scene = dir.gameObject.scene;
            if (scene.IsValid()) EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Son Cephe] Atlama sistemi kuruldu (otomatik başlama: " + (autoStart ? "açık" : "kapalı") +
                      ", uçak modeli: " + (dir.plane.visualRoot != null ? "NakliyeUcagi.fbx" : "kodla kurulan yedek") + ").");
            return dir;
        }

        /// <summary>NakliyeUcagi.fbx varsa uçağın altına yerleştirir: LOD grubu, çarpışma/enkaz gizleme, pervaneler, çıkış noktası.</summary>
        public static bool ConfigurePlaneModel(DropPlane plane)
        {
            if (plane == null) return false;
            if (plane.visualRoot != null) return true;
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(PlaneFbx);
            if (fbx == null) return false;

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            inst.name = "Model";
            inst.transform.SetParent(plane.transform, false);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;

            // model malzemesiz içe aktarılır; araç prefabıyla aynı gövde/parça/enkaz malzemeleri kullanılır
            var malzeme = SCVehicleSetup.MalzemeSecici(Path.GetFileNameWithoutExtension(PlaneFbx));
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true)) SCPrefabBuilder.Boya(r, malzeme(r));

            VehicleSpec spec = null;
            var json = AssetDatabase.LoadAssetAtPath<TextAsset>(PlaneJson);
            if (json != null) { try { spec = VehicleSpec.FromJson(json.text); } catch (System.Exception e) { Debug.LogWarning("[Son Cephe] NakliyeUcagi.json okunamadı: " + e.Message); } }

            Renderer lod0 = null, lod1 = null, lod2 = null;
            var props = new List<Transform>();
            foreach (var t in inst.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                if (n.EndsWith("_COL") || n.EndsWith("_Enkaz")) { t.gameObject.SetActive(false); continue; }
                if (n.StartsWith("Pervane")) props.Add(t);
                var r = t.GetComponent<Renderer>();
                if (r == null) continue;
                if (n.EndsWith("_LOD0")) lod0 = r; else if (n.EndsWith("_LOD1")) lod1 = r; else if (n.EndsWith("_LOD2")) lod2 = r;
            }
            if (lod0 != null && (lod1 != null || lod2 != null))
            {
                var lg = inst.GetComponent<LODGroup>();
                if (lg == null) lg = inst.AddComponent<LODGroup>();
                var lods = new List<LOD> { new LOD(0.35f, LodRenderers(lod0, props)) };
                if (lod1 != null) lods.Add(new LOD(0.12f, new[] { lod1 }));
                if (lod2 != null) lods.Add(new LOD(0.01f, new[] { lod2 }));
                lg.SetLODs(lods.ToArray());
                lg.RecalculateBounds();
            }

            plane.visualRoot = inst.transform;
            plane.propellers = props.ToArray();
            if (spec != null && spec.rotors != null && spec.rotors.Count > 0)
            {
                plane.propellerAxis = spec.rotors[0].axis.sqrMagnitude > 0.01f ? spec.rotors[0].axis.normalized : Vector3.forward;
                if (spec.rotors[0].maxRpm > 0f) plane.propellerRpm = spec.rotors[0].maxRpm;
            }

            // çıkış noktası: gövdenin arkasında, altında
            var b = LocalBounds(inst.transform, plane.transform);
            if (b.size.sqrMagnitude > 1f)
            {
                plane.exitLocal = new Vector3(b.center.x, b.min.y + b.size.y * 0.25f, b.min.z - 2.5f);
                plane.cabinLocal = b.center;
            }
            return true;
        }

        static Renderer[] LodRenderers(Renderer main, List<Transform> props)
        {
            var list = new List<Renderer> { main };
            foreach (var p in props) foreach (var r in p.GetComponentsInChildren<Renderer>(true)) list.Add(r);
            return list.ToArray();
        }

        static Bounds LocalBounds(Transform root, Transform space)
        {
            bool any = false;
            var b = new Bounds();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.gameObject.activeInHierarchy) continue;
                var wb = r.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var c = wb.center + Vector3.Scale(wb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var lp = space.InverseTransformPoint(c);
                    if (!any) { b = new Bounds(lp, Vector3.zero); any = true; } else b.Encapsulate(lp);
                }
            }
            return b;
        }
    }
}
