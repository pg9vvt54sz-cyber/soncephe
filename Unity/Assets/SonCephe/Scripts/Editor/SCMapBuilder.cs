using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Cameras;
using SonCephe.Core;
using SonCephe.Map;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
#if SC_AI_NAV
using Unity.AI.Navigation;
using UnityEngine.AI;
#endif
using static SonCephe.Map.SCJson;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 2 harita kurulumu. "Son Cephe/Harita/Haritayı Kur" menüsü:
    ///  1) Malzemeler (_malzemeler.json + doku kayıtları, Tripo malzemeleri, arazi katmanları) ve FBX malzeme eşleme
    ///  2) Prefablar: LODGroup (LOD0+detay+iç mekân / LOD1 / LOD2), collider (COL ağı, kapsül veya yok),
    ///     menteşeli kapılar, yağma noktaları, ışıklar, ateş efektleri, otopark araçları
    ///  3) Arazi (yükseklik, splat, ağaçlar, çimen), uzak görünüm modelleri, 256 m hücre sahneleri, ana harita sahnesi,
    ///     harita bilgisi varlığı, derleme listesi
    /// Ayrı menüler: NavMesh fırınlama, Occlusion Culling fırınlama (uzun sürer).
    /// </summary>
    public static class SCMapBuilder
    {
        public const string ArtMap = "Assets/SonCephe/Art/Map";
        public const string MatDir = "Assets/SonCephe/Materials/Harita";
        public const string PrefabDir = "Assets/SonCephe/Prefabs/Harita";
        public const string DataDir = "Assets/SonCephe/Data/Harita";
        public const string SceneDir = "Assets/SonCephe/Scenes/Harita";
        public const string CellSceneDir = SceneDir + "/Hucreler";
        public const string MasterScene = SceneDir + "/Harita_SonCephe.unity";
        public const string CellPrefix = "Harita_Hucre_";
        const string Duzen = ArtMap + "/Duzen";

        static readonly StringBuilder s_Log = new StringBuilder();
        static int s_Env;
        static readonly Dictionary<string, Material> s_Mats = new Dictionary<string, Material>();

        // ------------------------------------------------------------------ menüler
        [MenuItem("Son Cephe/Harita/Haritayı Kur (tamamı)", priority = 20)]
        public static void BuildAllMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run(() => { BuildMaterials(); BuildPrefabs(); BuildWorld(); });
        }

        /// <summary>İlk açılışta SCSetup tarafından çağrılır (soru sormadan).</summary>
        public static void BuildAllAuto() => Run(() => { BuildMaterials(); BuildPrefabs(); BuildWorld(); });

        [MenuItem("Son Cephe/Harita/1 - Malzemeler", priority = 31)]
        public static void MaterialsMenu() => Run(BuildMaterials);

        [MenuItem("Son Cephe/Harita/2 - Prefablar", priority = 32)]
        public static void PrefabsMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run(() => { LoadMats(); BuildPrefabs(); });
        }

        [MenuItem("Son Cephe/Harita/3 - Arazi ve Sahneler", priority = 33)]
        public static void WorldMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run(() => { LoadMats(); BuildWorld(); });
        }

        [MenuItem("Son Cephe/Harita/4 - NavMesh Fırınla (uzun sürer)", priority = 34)]
        public static void NavMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run(BakeNavMesh);
        }

        /// <summary>Soru sormadan NavMesh fırınlar (bulut derlemesi).</summary>
        public static void BakeNavMeshAuto() => Run(BakeNavMesh);

        [MenuItem("Son Cephe/Harita/5 - Occlusion Culling Fırınla (uzun sürer)", priority = 35)]
        public static void OcclusionMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Run(BakeOcclusion);
        }

        [MenuItem("Son Cephe/Harita/Harita Sahnesini Aç", priority = 50)]
        public static void OpenMap()
        {
            if (!File.Exists(MasterScene)) { Debug.LogWarning("[Harita] Önce 'Haritayı Kur' çalıştırın."); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(MasterScene);
        }

        static void Run(Action a)
        {
            s_Log.Clear();
            s_Log.AppendLine("SON CEPHE harita kurulumu " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            s_Env = SCLayers.Get(SCLayers.Environment);
            try { a(); }
            catch (Exception e) { s_Log.AppendLine("HATA: " + e); Debug.LogException(e); }
            finally
            {
                EditorUtility.ClearProgressBar();
                Directory.CreateDirectory(DataDir);
                File.WriteAllText(DataDir + "/Kurulum_Raporu.txt", s_Log.ToString());
                AssetDatabase.Refresh();
                Debug.Log("[Harita] Bitti. Rapor: " + DataDir + "/Kurulum_Raporu.txt\n" + s_Log);
            }
        }

        static void Progress(string t, float p) => EditorUtility.DisplayProgressBar("Son Cephe - Harita", t, p);

        static Dictionary<string, object> Json(string path) => O(Parse(File.ReadAllText(path)));

        static void EnsureDir(string d) { if (!AssetDatabase.IsValidFolder(d)) { Directory.CreateDirectory(d); AssetDatabase.Refresh(); } }

        // ------------------------------------------------------------------ 1) malzemeler
        public static void BuildMaterials()
        {
            EnsureDir(MatDir);
            var reg = Json(ArtMap + "/Textures/_map_materials.json");
            var defs = Json(ArtMap + "/_malzemeler.json");
            int i = 0;
            foreach (var kv in defs)
            {
                Progress("Malzeme " + kv.Key, 0.02f + 0.2f * i++ / defs.Count);
                var m = MatAsset(kv.Key);
                ConfigureMaterial(m, O(kv.Value), reg);
                EditorUtility.SetDirty(m);
            }
            // Tripo modelleri: her model kendi doku setiyle
            foreach (var dir in Directory.GetDirectories(ArtMap + "/Tripo"))
            {
                string n = Path.GetFileName(dir);
                var m = MatAsset("T_" + n);
                SetupLit(m, Tex($"{dir}/{n}_BaseColor.png"), Color.white, Tex($"{dir}/{n}_Normal.png"), Tex($"{dir}/{n}_MetallicSmoothness.png"), 0.4f, 0f);
                EditorUtility.SetDirty(m);
            }
            // arazi katmanları
            foreach (var t in TerrainLayerNames)
            {
                string p = DataDir + "/TL_" + t + ".terrainlayer";
                EnsureDir(DataDir);
                var tl = AssetDatabase.LoadAssetAtPath<TerrainLayer>(p);
                if (tl == null) { tl = new TerrainLayer(); AssetDatabase.CreateAsset(tl, p); }
                var e = O(Get(reg, t));
                tl.diffuseTexture = Tex(ArtMap + "/Textures/" + S(Get(e, "baseColor")));
                tl.normalMapTexture = Tex(ArtMap + "/Textures/" + S(Get(e, "normal")));
                float tile = F(Get(e, "tile_m"), 5f);
                tl.tileSize = new Vector2(tile, tile);
                tl.metallic = 0f; tl.smoothness = 0.1f; tl.normalScale = 1f;
                EditorUtility.SetDirty(tl);
            }
            AssetDatabase.SaveAssets();
            LoadMats();
            s_Log.AppendLine($"Malzemeler: {defs.Count} harita + {Directory.GetDirectories(ArtMap + "/Tripo").Length} Tripo + {TerrainLayerNames.Length} arazi katmanı");
            RemapAllModels();
        }

        static readonly string[] TerrainLayerNames = { "Cim", "Toprak", "Orman_Zemini", "Moloz" };

        static Material MatAsset(string name)
        {
            string p = MatDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null)
            {
                m = new Material(SCMaterialBuilder.LitShader()) { name = name };
                AssetDatabase.CreateAsset(m, p);
            }
            return m;
        }

        static void LoadMats()
        {
            s_Mats.Clear();
            if (!AssetDatabase.IsValidFolder(MatDir)) return;
            foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { MatDir }))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
                if (m != null) s_Mats[m.name] = m;
            }
        }

        static Texture2D Tex(string p) => string.IsNullOrEmpty(p) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(p);

        static Color Col(object o, Color def)
        {
            var l = L(o);
            if (l.Count < 3) return def;
            return new Color(F(l[0]), F(l[1]), F(l[2]), l.Count > 3 ? F(l[3]) : 1f);
        }

        static void ConfigureMaterial(Material m, Dictionary<string, object> d, Dictionary<string, object> reg)
        {
            string kind = S(Get(d, "kind"), "opaque");
            float smooth = F(Get(d, "smooth"), 0.3f), metal = F(Get(d, "metallic"), 0f);
            if (Get(d, "tex") != null)
            {
                var e = O(Get(reg, S(Get(d, "tex"))));
                string dir = ArtMap + "/Textures/";
                var tint = Col(Get(d, "tint"), Color.white);
                tint.r = Mathf.Min(tint.r, 1.5f); tint.g = Mathf.Min(tint.g, 1.5f); tint.b = Mathf.Min(tint.b, 1.5f);
                SetupLit(m, Tex(dir + S(Get(e, "baseColor"))), tint, Tex(dir + S(Get(e, "normal"))), Tex(dir + S(Get(e, "ms"))), smooth, metal);
            }
            else
            {
                var c = Col(Get(d, "color"), new Color(0.5f, 0.5f, 0.5f, 1f));
                SetupLit(m, null, c, null, null, smooth, metal);
            }
            switch (kind)
            {
                case "cutout": Cutout(m); break;
                case "transparent": Transparent(m, new Color(0.55f, 0.62f, 0.62f, 0.28f), 0.92f); break;
                case "water": Transparent(m, Col(Get(d, "color"), new Color(0.14f, 0.22f, 0.24f, 0.85f)), 0.95f); break;
                case "emissive":
                    var ec = Col(Get(d, "color"), Color.white);
                    m.SetColor("_BaseColor", ec * 0.3f);
                    m.SetColor("_EmissionColor", ec * 2.2f);
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    break;
                case "collider": m.SetColor("_BaseColor", new Color(1f, 0f, 1f, 1f)); break;
            }
        }

        static void SetupLit(Material m, Texture2D baseTex, Color baseCol, Texture2D nrm, Texture2D ms, float smooth, float metal)
        {
            var lit = SCMaterialBuilder.LitShader();
            if (lit != null && m.shader != lit) m.shader = lit;
            m.SetTexture("_BaseMap", baseTex);
            m.mainTexture = baseTex;
            m.SetColor("_BaseColor", baseCol);
            if (nrm != null) { m.SetTexture("_BumpMap", nrm); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP"); }
            else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
            if (ms != null)
            {
                m.SetTexture("_MetallicGlossMap", ms);
                m.SetFloat("_Smoothness", 1f);
                m.SetFloat("_SmoothnessTextureChannel", 0f);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else
            {
                m.SetTexture("_MetallicGlossMap", null);
                m.DisableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_Smoothness", smooth);
                m.SetFloat("_Metallic", metal);
            }
            m.enableInstancing = true;
        }

        static void Cutout(Material m)
        {
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.45f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Cull", 0f);              // çift yüzlü (yaprak kartları)
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = (int)RenderQueue.AlphaTest;
        }

        static void Transparent(Material m, Color c, float smooth)
        {
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Smoothness", smooth);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("ShadowCaster", false);
        }

        static IEnumerable<string> MapModels()
        {
            foreach (var sub in new[] { "Binalar", "Proplar", "Yollar" })
                if (Directory.Exists(ArtMap + "/" + sub))
                    foreach (var f in Directory.GetFiles(ArtMap + "/" + sub, "*.fbx")) yield return f.Replace('\\', '/');
            foreach (var dir in Directory.GetDirectories(ArtMap + "/Tripo"))
                foreach (var f in Directory.GetFiles(dir, "*.fbx")) yield return f.Replace('\\', '/');
        }

        /// <summary>FBX'lerin gömülü malzemelerini isimle Materials/Harita'daki URP malzemelerine bağlar.</summary>
        static void RemapAllModels()
        {
            var files = MapModels().ToList();
            int done = 0, remapped = 0;
            var missing = new HashSet<string>();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var f in files)
                {
                    Progress("Malzeme eşleme " + Path.GetFileName(f), 0.25f + 0.1f * done++ / files.Count);
                    var imp = AssetImporter.GetAtPath(f) as ModelImporter;
                    if (imp == null) continue;
                    bool tripo = f.Contains("/Tripo/");
                    string tname = tripo ? "T_" + Path.GetFileNameWithoutExtension(f) : null;
                    bool changed = false;
                    foreach (var o in AssetDatabase.LoadAllAssetsAtPath(f))
                    {
                        if (!(o is Material em)) continue;
                        Material target = null;
                        if (tripo) s_Mats.TryGetValue(tname, out target);
                        else if (!s_Mats.TryGetValue(em.name, out target))
                        {
                            // Blender ".001" ekleri
                            string bn = em.name.Split('.')[0];
                            s_Mats.TryGetValue(bn, out target);
                        }
                        if (target == null) { missing.Add(em.name); continue; }
                        imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), em.name), target);
                        changed = true; remapped++;
                    }
                    if (changed) AssetDatabase.WriteImportSettingsIfDirty(f);
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            foreach (var f in files) AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate);
            s_Log.AppendLine($"Malzeme eşleme: {files.Count} FBX, {remapped} bağlantı" + (missing.Count > 0 ? ", eşleşmeyen: " + string.Join(", ", missing) : ""));
        }

        // ------------------------------------------------------------------ 2) prefablar
        enum Kind { Building, Tripo, Prop, Road, Bridge }

        public static string PrefabPath(string kind, string name)
        {
            switch (kind)
            {
                case "bina": return PrefabDir + "/Binalar/" + name + ".prefab";
                case "tripo": return PrefabDir + "/Tripo/" + name + ".prefab";
                case "prop": return PrefabDir + "/Proplar/" + name + ".prefab";
                case "zip": return SCPrefabBuilder.PropPrefabPath(name);
                case "yol": return PrefabDir + "/Yollar/" + name + ".prefab";
            }
            return null;
        }

        public static void BuildPrefabs()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            foreach (var d in new[] { "Binalar", "Tripo", "Proplar", "Yollar" }) EnsureDir(PrefabDir + "/" + d);
            int ok = 0, fail = 0;
            var bin = Json(ArtMap + "/Binalar/_binalar.json");
            int i = 0;
            foreach (var kv in bin)
            {
                Progress("Bina " + kv.Key, 0.4f + 0.1f * i++ / bin.Count);
                if (MakePrefab($"{ArtMap}/Binalar/{kv.Key}.fbx", PrefabPath("bina", kv.Key), O(kv.Value), Kind.Building)) ok++; else fail++;
            }
            var props = Json(ArtMap + "/Proplar/_proplar.json");
            i = 0;
            foreach (var kv in props)
            {
                Progress("Prop " + kv.Key, 0.5f + 0.1f * i++ / props.Count);
                if (MakePrefab($"{ArtMap}/Proplar/{kv.Key}.fbx", PrefabPath("prop", kv.Key), O(kv.Value), Kind.Prop)) ok++; else fail++;
            }
            foreach (var dir in Directory.GetDirectories(ArtMap + "/Tripo"))
            {
                string n = Path.GetFileName(dir);
                Progress("Tripo " + n, 0.6f);
                var meta = File.Exists($"{dir}/{n}.json") ? Json($"{dir}/{n}.json") : new Dictionary<string, object>();
                if (MakePrefab($"{dir}/{n}.fbx".Replace('\\', '/'), PrefabPath("tripo", n), meta, Kind.Tripo)) ok++; else fail++;
            }
            if (File.Exists(ArtMap + "/Yollar/_yollar.json"))
            {
                var yol = Json(ArtMap + "/Yollar/_yollar.json");
                foreach (var c in L(Get(yol, "hucreler")))
                {
                    string f = S(Get(O(c), "dosya")); string n = Path.GetFileNameWithoutExtension(f);
                    if (MakePrefab($"{ArtMap}/Yollar/{f}", PrefabPath("yol", n), O(c), Kind.Road)) ok++; else fail++;
                }
                foreach (var c in L(Get(yol, "kopruler")))
                {
                    string f = S(Get(O(c), "dosya")); string n = Path.GetFileNameWithoutExtension(f);
                    if (MakePrefab($"{ArtMap}/Yollar/{f}", PrefabPath("yol", n), O(c), Kind.Bridge)) ok++; else fail++;
                }
            }
            AssetDatabase.SaveAssets();
            s_Log.AppendLine($"Prefablar: {ok} oluşturuldu, {fail} başarısız");
        }

        static bool MakePrefab(string fbx, string outPath, Dictionary<string, object> meta, Kind kind)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            if (model == null) { s_Log.AppendLine("  EKSİK model: " + fbx); return false; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = Path.GetFileNameWithoutExtension(outPath);
            SCLayers.SetLayerRecursive(inst, s_Env);

            var lod0 = new List<Renderer>(); var lod1 = new List<Renderer>(); var lod2 = new List<Renderer>();
            var children = new List<Transform>();
            foreach (Transform ch in inst.transform) children.Add(ch);
            var doorsMeta = new Dictionary<string, Dictionary<string, object>>();
            foreach (var d in L(Get(meta, "doors"))) doorsMeta[S(Get(O(d), "name"))] = O(d);
            string colKind = S(Get(meta, "col"), "mesh");
            int doors = 0;

            foreach (var ch in children)
            {
                string n = ch.name;
                var r = ch.GetComponent<MeshRenderer>();
                if (n.EndsWith("_COL"))
                {
                    var mf = ch.GetComponent<MeshFilter>();
                    var mesh = mf != null ? mf.sharedMesh : null;
                    if (r != null) UnityEngine.Object.DestroyImmediate(r);
                    if (mf != null) UnityEngine.Object.DestroyImmediate(mf);
                    if (mesh == null || colKind == "none") { UnityEngine.Object.DestroyImmediate(ch.gameObject); continue; }
                    if (colKind == "capsule")
                    {
                        var b = mesh.bounds;
                        var cc = inst.AddComponent<CapsuleCollider>();
                        cc.center = ch.localPosition + b.center;
                        cc.height = b.size.y;
                        cc.radius = Mathf.Max(0.05f, Mathf.Max(b.size.x, b.size.z) * 0.5f);
                        UnityEngine.Object.DestroyImmediate(ch.gameObject);
                        continue;
                    }
                    var mc = ch.gameObject.AddComponent<MeshCollider>();
                    mc.sharedMesh = mesh;
                    continue;
                }
                if (r == null) continue;
                if (n.StartsWith("Kapi_"))
                {
                    MakeDoor(ch, doorsMeta.TryGetValue(n, out var dm) ? dm : null);
                    lod0.Add(r); doors++;
                    continue;
                }
                if (n.EndsWith("_LOD1")) lod1.Add(r);
                else if (n.EndsWith("_LOD2")) lod2.Add(r);
                else lod0.Add(r);
                if (n.StartsWith("Nehir_")) { r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = true; }
                if (n.EndsWith("_Ic")) r.shadowCastingMode = ShadowCastingMode.On;
                r.lightProbeUsage = LightProbeUsage.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }

            // LOD: [LOD0 eşiği, LOD1 eşiği, kırpma]
            float[] t;
            switch (kind)
            {
                case Kind.Building: t = new[] { 0.22f, 0.05f, 0.006f }; break;
                case Kind.Tripo: t = new[] { 0.28f, 0.07f, 0.008f }; break;
                case Kind.Prop:
                    string cat = S(Get(meta, "cat"));
                    t = cat == "bitki" ? new[] { 0.3f, 0.08f, 0.01f } : new[] { 0.12f, 0.04f, 0.006f };
                    break;
                default: t = null; break;   // yol ve köprü: her zaman görünür
            }
            if (t != null && lod0.Count > 0)
            {
                var levels = new List<Renderer[]> { lod0.ToArray() };
                if (lod1.Count > 0) levels.Add(lod1.ToArray());
                if (lod2.Count > 0) levels.Add(lod2.ToArray());
                var lods = new LOD[levels.Count];
                for (int k = 0; k < levels.Count; k++)
                {
                    float h = k == levels.Count - 1 ? t[2] : t[k];
                    lods[k] = new LOD(h, levels[k]);
                }
                var lg = inst.AddComponent<LODGroup>();
                lg.fadeMode = LODFadeMode.None;
                lg.SetLODs(lods);
                lg.RecalculateBounds();
            }
            else
            {
                foreach (var r in lod1.Concat(lod2)) UnityEngine.Object.DestroyImmediate(r.gameObject);
            }

            AddLoot(inst, meta);
            AddLights(inst, meta, kind);
            AddVfx(inst, meta);
            AddSlotVehicles(inst, meta);

            var flags = kind == Kind.Prop ? StaticEditorFlags.OccludeeStatic : (StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
            foreach (var tr in inst.GetComponentsInChildren<Transform>(true))
            {
                if (tr.GetComponentInParent<MapDoor>() != null || tr.GetComponent<Light>() != null || tr.GetComponent<ParticleSystem>() != null) continue;
                if (PrefabUtility.IsPartOfAnyPrefab(tr.gameObject) && tr.gameObject != inst) continue;
                GameObjectUtility.SetStaticEditorFlags(tr.gameObject, flags);
            }
            PrefabUtility.SaveAsPrefabAsset(inst, outPath);
            UnityEngine.Object.DestroyImmediate(inst);
            return true;
        }

        static void MakeDoor(Transform ch, Dictionary<string, object> meta)
        {
            var mf = ch.GetComponent<MeshFilter>();
            var box = ch.gameObject.AddComponent<BoxCollider>();
            if (mf != null && mf.sharedMesh != null) { box.center = mf.sharedMesh.bounds.center; box.size = Vector3.Max(mf.sharedMesh.bounds.size, new Vector3(0.05f, 0.05f, 0.05f)); }
            var door = ch.gameObject.AddComponent<MapDoor>();
            if (meta != null)
            {
                door.openDirection = V3(Get(meta, "open"));
                door.kind = S(Get(meta, "kind"), "ic");
                door.level = I(Get(meta, "level"));
            }
            // dış kapıların bir kısmı açık başlar (terk edilmiş şehir), iç kapılar karışık
            int h = Mathf.Abs((ch.parent.name + ch.name).GetHashCode());
            door.startOpen = door.kind == "dis" ? h % 3 == 0 : h % 2 == 0;
#if SC_AI_NAV
            var mod = ch.gameObject.AddComponent<NavMeshModifier>();
            mod.ignoreFromBuild = true;
#endif
            GameObjectUtility.SetStaticEditorFlags(ch.gameObject, 0);
        }

        static void AddLoot(GameObject root, Dictionary<string, object> meta)
        {
            var list = L(Get(meta, "loot"));
            if (list.Count == 0) return;
            var parent = new GameObject("YagmaNoktalari").transform;
            parent.SetParent(root.transform, false);
            int i = 0;
            foreach (var o in list)
            {
                var l = L(o);
                if (l.Count < 3) continue;
                var go = new GameObject($"Yagma_{i++:00}");
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(F(l[0]), F(l[1]), F(l[2]));
                var lp = go.AddComponent<MapLootPoint>();
                lp.roomKind = l.Count > 3 ? S(l[3]) : "genel";
                lp.floor = Mathf.RoundToInt(F(l[1]) / 3f);
                lp.quality = lp.roomKind == "cephanelik" ? 3 : (lp.roomKind == "hastane" || lp.roomKind == "ofis" || lp.roomKind == "cati") ? 2 : 1;
            }
        }

        static void AddLights(GameObject root, Dictionary<string, object> meta, Kind kind)
        {
            var list = L(Get(meta, "lights"));
            int i = 0;
            foreach (var o in list)
            {
                Vector3 pos; string lk = "ic"; float range = 7f, inten = 1.2f; bool flick = false;
                if (o is List<object>) { pos = V3(o); flick = i % 3 == 0; }
                else
                {
                    var d = O(o);
                    pos = V3(Get(d, "pos")); lk = S(Get(d, "kind"), "sokak");
                    range = F(Get(d, "range"), 15f); inten = F(Get(d, "intensity"), 1f) * 2f; flick = B(Get(d, "flicker"));
                }
                var go = new GameObject($"Isik_{i++:00}");
                go.transform.SetParent(root.transform, false);
                go.transform.localPosition = pos;
                var lt = go.AddComponent<Light>();
                lt.shadows = LightShadows.None;
                lt.range = range;
                if (lk == "sokak")
                {
                    lt.type = LightType.Spot; lt.spotAngle = 115f; lt.innerSpotAngle = 60f;
                    go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    lt.color = new Color(1f, 0.82f, 0.55f);
                }
                else if (lk == "ates") { lt.type = LightType.Point; lt.color = new Color(1f, 0.55f, 0.2f); }
                else { lt.type = LightType.Point; lt.color = new Color(1f, 0.86f, 0.68f); }
                lt.intensity = inten;
                lt.enabled = false;
                var ml = go.AddComponent<MapLight>();
                ml.kind = lk; ml.flicker = flick; ml.baseIntensity = inten; ml.alwaysOn = lk == "ates";
            }
        }

        static Material s_FireMat, s_SmokeMat;

        static void AddVfx(GameObject root, Dictionary<string, object> meta)
        {
            var v = O(Get(meta, "vfx"));
            if (v == null) return;
            var pos = V3(Get(v, "pos"));
            if (s_FireMat == null) s_FireMat = ParticleMat("M_Efekt_Ates", new Color(1f, 0.55f, 0.15f, 1f), true);
            if (s_SmokeMat == null) s_SmokeMat = ParticleMat("M_Efekt_Duman", new Color(0.2f, 0.2f, 0.2f, 0.5f), false);
            var fire = Particles(root.transform, "Efekt_Ates", pos, s_FireMat, 0.6f, 0.9f, 0.35f, 18f, new Color(1f, 0.7f, 0.3f, 1f), new Color(1f, 0.2f, 0.05f, 0f), 0.15f);
            var smoke = Particles(root.transform, "Efekt_Duman", pos + Vector3.up * 0.4f, s_SmokeMat, 3.5f, 1.2f, 0.5f, 5f, new Color(0.25f, 0.24f, 0.23f, 0.45f), new Color(0.4f, 0.4f, 0.4f, 0f), 0.25f);
        }

        static Material ParticleMat(string name, Color c, bool additive)
        {
            EnsureDir(MatDir);
            string p = MatDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (m == null) { m = new Material(sh != null ? sh : SCMaterialBuilder.LitShader()) { name = name }; AssetDatabase.CreateAsset(m, p); }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", additive ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetTexture("_BaseMap", SoftDot());
            EditorUtility.SetDirty(m);
            return m;
        }

        static Texture2D s_Dot;

        static Texture2D SoftDot()
        {
            if (s_Dot != null) return s_Dot;
            string p = DataDir + "/Efekt_YumusakNokta.png";
            s_Dot = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            if (s_Dot != null) return s_Dot;
            EnsureDir(DataDir);
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32f, 32f)) / 32f;
                    float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            File.WriteAllBytes(p, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(p);
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.SaveAndReimport();
            s_Dot = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            return s_Dot;
        }

        static ParticleSystem Particles(Transform parent, string name, Vector3 pos, Material mat, float life, float size, float speed, float rate, Color c0, Color c1, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.maxParticles = Mathf.CeilToInt(rate * life * 1.2f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = -0.05f;
            var em = ps.emission; em.rateOverTime = rate;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 12f; sh.radius = radius;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(c0, 0f), new GradientColorKey(c1, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(c0.a, 0.15f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.4f));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        static void AddSlotVehicles(GameObject root, Dictionary<string, object> meta)
        {
            int i = 0;
            foreach (var o in L(Get(meta, "props")))
            {
                var d = O(o);
                string k = S(Get(d, "kind"));
                if (!k.StartsWith("arac")) continue;
                string n = k == "arac_yanik" ? "PatlamisAraba" : (i % 2 == 0 ? "Araba" : null);
                i++;
                if (n == null) continue;
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PropPrefabPath(n));
                if (pf == null) continue;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, root.transform);
                go.transform.localPosition = V3(Get(d, "pos"));
                go.transform.localRotation = Quaternion.Euler(0f, F(Get(d, "yaw")) + 90f, 0f);
            }
        }

        // ------------------------------------------------------------------ 3) dünya: arazi, uzak görünüm, hücreler, ana sahne
        public static void BuildWorld()
        {
            var lay = Json(Duzen + "/_harita_duzeni.json");
            EnsureDir(SceneDir); EnsureDir(CellSceneDir); EnsureDir(DataDir);
            float size = F(Get(lay, "harita_m"), 2048f);
            int cell = I(Get(lay, "hucre_m"), 256);
            int n = Mathf.CeilToInt(size / cell);

            // yerleşimleri hücrelere ayır (ağaç ve çalılar araziye)
            var perCell = new Dictionary<Vector2Int, List<Dictionary<string, object>>>();
            var treeLike = new List<Dictionary<string, object>>();
            foreach (var o in L(Get(lay, "yerlesimler")))
            {
                var p = O(o);
                string a = S(Get(p, "asset"));
                if (a.StartsWith("Agac_") || a.StartsWith("Cali_")) { treeLike.Add(p); continue; }
                var c = L(Get(p, "cell"));
                var key = new Vector2Int(I(c[0]), I(c[1]));
                if (!perCell.TryGetValue(key, out var lst)) perCell[key] = lst = new List<Dictionary<string, object>>();
                lst.Add(p);
            }

            // uzak görünüm (ağ verisi geçici okunabilir)
            Progress("Uzak görünüm modelleri", 0.72f);
            var far = BuildFarMeshes(perCell, n);

            // hücre sahneleri
            var cellScenes = new Dictionary<Vector2Int, string>();
            int ci = 0, placed = 0, missing = 0;
            var missingNames = new HashSet<string>();
            foreach (var kv in perCell)
            {
                Progress($"Hücre {kv.Key.x},{kv.Key.y}", 0.75f + 0.15f * ci++ / Mathf.Max(1, perCell.Count));
                var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject($"Hucre_{kv.Key.x}_{kv.Key.y}");
                var cr = root.AddComponent<MapCellRoot>();
                cr.coord = kv.Key;
                var cache = new Dictionary<string, GameObject>();
                foreach (var p in kv.Value)
                {
                    var pf = LoadPlacementPrefab(p, cache);
                    if (pf == null) { missing++; missingNames.Add(S(Get(p, "asset"))); continue; }
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, root.transform);
                    go.transform.SetPositionAndRotation(new Vector3(F(Get(p, "x")), F(Get(p, "z")), F(Get(p, "y"))), Quaternion.Euler(0f, F(Get(p, "yaw")), 0f));
                    placed++;
                }
                cr.placements = root.transform.childCount;
                string path = $"{CellSceneDir}/{CellPrefix}{kv.Key.x}_{kv.Key.y}.unity";
                EditorSceneManager.SaveScene(sc, path);
                cellScenes[kv.Key] = path;
            }
            s_Log.AppendLine($"Hücre sahneleri: {cellScenes.Count}, yerleşim: {placed}" + (missing > 0 ? $", prefabı olmayan: {missing} ({string.Join(", ", missingNames)})" : ""));

            // ana sahne
            Progress("Ana harita sahnesi", 0.92f);
            var master = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var terrain = BuildTerrain(lay, treeLike);
            Lighting();

            var roads = new GameObject("Yollar_Kopruler_Nehir").transform;
            if (File.Exists(ArtMap + "/Yollar/_yollar.json"))
            {
                var yol = Json(ArtMap + "/Yollar/_yollar.json");
                foreach (var c in L(Get(yol, "hucreler")))
                {
                    var d = O(c);
                    var pf = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath("yol", Path.GetFileNameWithoutExtension(S(Get(d, "dosya")))));
                    if (pf == null) continue;
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, roads);
                    go.transform.position = V3(Get(d, "koken"));
                }
                foreach (var c in L(Get(yol, "kopruler")))
                {
                    var d = O(c);
                    var pf = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath("yol", Path.GetFileNameWithoutExtension(S(Get(d, "dosya")))));
                    if (pf == null) continue;
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, roads);
                    go.transform.position = V3(Get(d, "konum"));
                }
            }

            var farRoot = new GameObject("UzakGorunum").transform;
            var mgr = new GameObject("HaritaYonetimi");
            var rt = mgr.AddComponent<MapRuntime>();
            var streamer = mgr.AddComponent<MapStreamer>();
            var lights = mgr.AddComponent<MapLightManager>();
            rt.streamer = streamer; rt.lights = lights; rt.terrain = terrain;
            streamer.cellSize = cell;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var k = new Vector2Int(x, y);
                    GameObject fv = null;
                    if (far.TryGetValue(k, out var fm))
                    {
                        fv = new GameObject($"Uzak_{x}_{y}");
                        fv.transform.SetParent(farRoot, false);
                        fv.AddComponent<MeshFilter>().sharedMesh = fm.mesh;
                        var mr = fv.AddComponent<MeshRenderer>();
                        mr.sharedMaterials = fm.mats;
                        mr.shadowCastingMode = ShadowCastingMode.Off;
                        mr.lightProbeUsage = LightProbeUsage.Off;
                        var lg = fv.AddComponent<LODGroup>();
                        lg.SetLODs(new[] { new LOD(0.004f, new Renderer[] { mr }) });
                        lg.RecalculateBounds();
                        fv.layer = s_Env;
                    }
                    if (cellScenes.TryGetValue(k, out var sp) || fv != null)
                        streamer.cells.Add(new MapStreamer.Cell { coord = k, sceneName = cellScenes.TryGetValue(k, out sp) ? Path.GetFileNameWithoutExtension(sp) : "", farView = fv });
                }
            rt.info = BuildInfoAsset(lay);

#if SC_AI_NAV
            var navGo = new GameObject("NavMesh");
            var surface = navGo.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = (1 << s_Env) | 1;
            var navData = AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(DataDir + "/Harita_NavMesh.asset");
            if (navData != null) surface.navMeshData = navData;
#endif
            SpawnTestPlayer(lay, rt);
            SCPhase3Integration.InstallInScene();
            SCPhase5Integration.InstallInMapScene(AssetDatabase.LoadAssetAtPath<MapInfoAsset>(DataDir + "/HaritaBilgisi.asset"));
            SCPhase6Integration.InstallInGameScene(rt.info);

            EditorSceneManager.SaveScene(master, MasterScene);
            // Aşama 4: araçlar ve maç başında nakliye uçağından atlama (kayıtlı sahne gerekir)
            SceneManager.SetActiveScene(master);
            SCPhase4Integration.InstallInMapScene();
            // derleme listesi: ana sahne + hücreler
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path.StartsWith(CellSceneDir) || s.path == MasterScene);
            list.Add(new EditorBuildSettingsScene(MasterScene, true));
            foreach (var sp in cellScenes.Values.OrderBy(v => v)) list.Add(new EditorBuildSettingsScene(sp, true));
            EditorBuildSettings.scenes = list.ToArray();

            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsMemoryBudget = 384f;
            s_Log.AppendLine($"Ana sahne: {MasterScene}; hücre ızgarası {n}x{n} ({cell} m); uzak görünüm hücresi: {far.Count}");
            s_Log.AppendLine("NavMesh: '4 - NavMesh Fırınla' menüsüyle fırınlanır (bütün hücreler açılır).");
        }

        static GameObject LoadPlacementPrefab(Dictionary<string, object> p, Dictionary<string, GameObject> cache)
        {
            string a = S(Get(p, "asset")), k = S(Get(p, "kind"));
            string key = k + "/" + a;
            if (cache.TryGetValue(key, out var g)) return g;
            g = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(k, a));
            cache[key] = g;
            return g;
        }

        // ---- arazi
        static Terrain BuildTerrain(Dictionary<string, object> lay, List<Dictionary<string, object>> extraTrees)
        {
            var ar = O(Get(lay, "arazi"));
            int res = I(Get(ar, "cozunurluk"), 1025);
            float hs = F(Get(ar, "yukseklik_olcegi"), 120f), size = F(Get(lay, "harita_m"), 2048f);
            string tdPath = DataDir + "/Harita_Arazi.asset";
            var td = AssetDatabase.LoadAssetAtPath<TerrainData>(tdPath);
            if (td == null) { td = new TerrainData(); AssetDatabase.CreateAsset(td, tdPath); }
            td.heightmapResolution = res;
            td.size = new Vector3(size, hs, size);
            byte[] raw = File.ReadAllBytes(Duzen + "/" + S(Get(ar, "yukseklik_raw")));
            var h = new float[res, res];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    int i = 2 * (z * res + x);
                    h[z, x] = (raw[i] | (raw[i + 1] << 8)) / 65535f;
                }
            td.SetHeights(0, 0, h);

            var layers = TerrainLayerNames.Select(t => AssetDatabase.LoadAssetAtPath<TerrainLayer>(DataDir + "/TL_" + t + ".terrainlayer")).ToArray();
            td.terrainLayers = layers;
            var splatTex = new Texture2D(2, 2);
            splatTex.LoadImage(File.ReadAllBytes(Duzen + "/" + S(Get(ar, "splat"))));
            int sr = splatTex.width;
            td.alphamapResolution = sr;
            var px = splatTex.GetPixels32();
            var a = new float[sr, sr, 4];
            var cim = new float[sr, sr];
            for (int y = 0; y < sr; y++)
                for (int x = 0; x < sr; x++)
                {
                    var c = px[y * sr + x];
                    float s = Mathf.Max(1, c.r + c.g + c.b + c.a);
                    a[y, x, 0] = c.r / s; a[y, x, 1] = c.g / s; a[y, x, 2] = c.b / s; a[y, x, 3] = c.a / s;
                    cim[y, x] = c.r / 255f;
                }
            UnityEngine.Object.DestroyImmediate(splatTex);
            td.SetAlphamaps(0, 0, a);

            // ağaçlar: arazi ağacı (GPU instancing, LODGroup prefab, kapsül collider)
            string[] treeNames = { "Agac_1", "Agac_2", "Agac_3", "Agac_Kuru", "Cali_1", "Cali_2" };
            var protos = new List<TreePrototype>(); var idx = new Dictionary<string, int>();
            foreach (var t in treeNames)
            {
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath("prop", t));
                if (pf == null) continue;
                idx[t] = protos.Count;
                protos.Add(new TreePrototype { prefab = pf, bendFactor = 0.3f });
            }
            td.treePrototypes = protos.ToArray();
            var trees = new List<TreeInstance>();
            void AddTree(string asset, float x, float y, float yawDeg, float s)
            {
                if (!idx.TryGetValue(asset, out int pi)) return;
                var ti = new TreeInstance
                {
                    prototypeIndex = pi,
                    position = new Vector3(x / size, 0f, y / size),
                    widthScale = s, heightScale = s,
                    rotation = yawDeg * Mathf.Deg2Rad,
                    color = Color.white, lightmapColor = Color.white,
                };
                trees.Add(ti);
            }
            foreach (var o in L(Get(lay, "agaclar")))
            {
                var t = O(o);
                AddTree(S(Get(t, "asset")), F(Get(t, "x")), F(Get(t, "y")), F(Get(t, "yaw")), F(Get(t, "s"), 1f));
            }
            foreach (var t in extraTrees) AddTree(S(Get(t, "asset")), F(Get(t, "x")), F(Get(t, "y")), F(Get(t, "yaw")), 1f);
            td.SetTreeInstances(trees.ToArray(), true);

            // çimen (detay): çim ağırlığı yüksek yerlerde
            var grassTex = Tex(ArtMap + "/Textures/Cim_Detay.png");
            if (grassTex != null)
            {
                td.detailPrototypes = new[]
                {
                    new DetailPrototype
                    {
                        prototypeTexture = grassTex, renderMode = DetailRenderMode.GrassBillboard, usePrototypeMesh = false,
                        minWidth = 0.5f, maxWidth = 0.9f, minHeight = 0.35f, maxHeight = 0.75f, noiseSpread = 0.4f,
                        healthyColor = new Color(0.62f, 0.7f, 0.42f), dryColor = new Color(0.72f, 0.64f, 0.4f),
                    }
                };
                int dr = 1024;
                td.SetDetailResolution(dr, 16);
                var dens = new int[dr, dr];
                for (int y = 0; y < dr; y++)
                    for (int x = 0; x < dr; x++)
                    {
                        float c = cim[y * sr / dr, x * sr / dr];
                        dens[y, x] = c > 0.6f ? 4 : c > 0.4f ? 2 : 0;
                    }
                td.SetDetailLayer(0, 0, 0, dens);
            }
            EditorUtility.SetDirty(td);
            AssetDatabase.SaveAssets();

            var go = Terrain.CreateTerrainGameObject(td);
            go.name = "Arazi";
            go.layer = s_Env;
            var terrain = go.GetComponent<Terrain>();
            terrain.heightmapPixelError = 6f;
            terrain.basemapDistance = 250f;
            terrain.treeDistance = 700f;
            terrain.treeBillboardDistance = 160f;
            terrain.treeMaximumFullLODCount = 150;
            terrain.detailObjectDistance = 70f;
            terrain.detailObjectDensity = 0.7f;
            terrain.drawInstanced = true;
            var tsh = Shader.Find("Universal Render Pipeline/Terrain/Lit");
            if (tsh != null)
            {
                string mp = MatDir + "/M_Arazi.mat";
                var tm = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (tm == null) { tm = new Material(tsh) { name = "M_Arazi" }; AssetDatabase.CreateAsset(tm, mp); }
                tm.enableInstancing = true;
                terrain.materialTemplate = tm;
            }
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.OccludeeStatic | StaticEditorFlags.OccluderStatic);
            s_Log.AppendLine($"Arazi: {res}x{res} yükseklik, {sr}x{sr} splat, {protos.Count} ağaç türü, {trees.Count} ağaç");
            return terrain;
        }

        static void Lighting()
        {
            var sun = new GameObject("Gunes");
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1f, 0.9f, 0.78f);
            l.intensity = 1.35f;
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.85f;
            sun.transform.rotation = Quaternion.Euler(38f, -35f, 0f);
            RenderSettings.sun = l;

            // gündüz gökyüzü (gece/gündüz döngüsü sonraki aşamada bu malzemeyi ve güneşi sürer)
            string skyPath = MatDir + "/M_Harita_Gokyuzu.mat";
            var sky = AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            var skyShader = Shader.Find("Skybox/Procedural");
            if (sky == null && skyShader != null) { sky = new Material(skyShader) { name = "M_Harita_Gokyuzu" }; AssetDatabase.CreateAsset(sky, skyPath); }
            if (sky != null)
            {
                sky.SetFloat("_SunSize", 0.04f);
                sky.SetFloat("_AtmosphereThickness", 1.25f);
                sky.SetColor("_SkyTint", new Color(0.55f, 0.55f, 0.55f));
                sky.SetColor("_GroundColor", new Color(0.36f, 0.33f, 0.3f));
                sky.SetFloat("_Exposure", 1.1f);
                RenderSettings.skybox = sky;
            }
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.64f, 0.63f, 0.6f);
            RenderSettings.fogStartDistance = 160f;
            RenderSettings.fogEndDistance = 1300f;

            // son işleme: savaş sonrası soluk, sıcak gri renk düzeni
            string profPath = DataDir + "/Harita_SonIsleme.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profPath);
                var tm = profile.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.ACES);
                var bloom = profile.Add<Bloom>(true); bloom.intensity.Override(0.25f); bloom.threshold.Override(1.15f);
                var ca = profile.Add<ColorAdjustments>(true); ca.postExposure.Override(0.2f); ca.contrast.Override(14f); ca.saturation.Override(-14f);
                ca.colorFilter.Override(new Color(1f, 0.97f, 0.92f));
                var wb = profile.Add<WhiteBalance>(true); wb.temperature.Override(6f);
                var vig = profile.Add<Vignette>(true); vig.intensity.Override(0.2f);
                foreach (var comp in profile.components) AssetDatabase.AddObjectToAsset(comp, profile);
                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
            }
            var vol = new GameObject("SonIsleme_Global").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        // ---- uzak görünüm: hücre başına binaların LOD1 / Tripo LOD2 ağlarının malzemeye göre birleşimi
        struct FarMesh { public Mesh mesh; public Material[] mats; }

        static Dictionary<Vector2Int, FarMesh> BuildFarMeshes(Dictionary<Vector2Int, List<Dictionary<string, object>>> perCell, int n)
        {
            var result = new Dictionary<Vector2Int, FarMesh>();
            string dir = DataDir + "/Uzak";
            EnsureDir(dir);
            var models = MapModels().Where(f => f.Contains("/Binalar/") || f.Contains("/Tripo/")).ToList();
            SetReadable(models, true);
            try
            {
                var srcCache = new Dictionary<string, List<(Mesh mesh, Material[] mats, Matrix4x4 local)>>();
                foreach (var kv in perCell)
                {
                    var groups = new Dictionary<Material, List<CombineInstance>>();
                    foreach (var p in kv.Value)
                    {
                        string k = S(Get(p, "kind")), a = S(Get(p, "asset"));
                        if (k != "bina" && k != "tripo") continue;
                        if (!srcCache.TryGetValue(a, out var parts))
                        {
                            parts = new List<(Mesh, Material[], Matrix4x4)>();
                            string fbx = k == "bina" ? $"{ArtMap}/Binalar/{a}.fbx" : $"{ArtMap}/Tripo/{a}/{a}.fbx";
                            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
                            string want = k == "bina" ? "_LOD1" : "_LOD2";
                            if (model != null)
                                foreach (var mf in model.GetComponentsInChildren<MeshFilter>(true))
                                {
                                    if (!mf.name.EndsWith(want) || mf.sharedMesh == null) continue;
                                    var mr = mf.GetComponent<MeshRenderer>();
                                    parts.Add((mf.sharedMesh, mr != null ? mr.sharedMaterials : new Material[0], model.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix));
                                }
                            srcCache[a] = parts;
                        }
                        var m = Matrix4x4.TRS(new Vector3(F(Get(p, "x")), F(Get(p, "z")), F(Get(p, "y"))), Quaternion.Euler(0f, F(Get(p, "yaw")), 0f), Vector3.one);
                        foreach (var part in parts)
                        {
                            if (!part.mesh.isReadable) continue;
                            for (int s = 0; s < part.mesh.subMeshCount && s < part.mats.Length; s++)
                            {
                                var mat = part.mats[s];
                                if (mat == null) continue;
                                if (!groups.TryGetValue(mat, out var lst)) groups[mat] = lst = new List<CombineInstance>();
                                lst.Add(new CombineInstance { mesh = part.mesh, subMeshIndex = s, transform = m * part.local });
                            }
                        }
                    }
                    if (groups.Count == 0) continue;
                    var subs = new List<CombineInstance>(); var mats = new List<Material>();
                    var temps = new List<Mesh>();
                    foreach (var g in groups)
                    {
                        var sm = new Mesh { indexFormat = IndexFormat.UInt32 };
                        sm.CombineMeshes(g.Value.ToArray(), true, true);
                        temps.Add(sm);
                        subs.Add(new CombineInstance { mesh = sm, transform = Matrix4x4.identity });
                        mats.Add(g.Key);
                    }
                    var final = new Mesh { name = $"Uzak_{kv.Key.x}_{kv.Key.y}", indexFormat = IndexFormat.UInt32 };
                    final.CombineMeshes(subs.ToArray(), false, false);
                    final.RecalculateBounds();
                    foreach (var t in temps) UnityEngine.Object.DestroyImmediate(t);
                    string path = $"{dir}/Uzak_{kv.Key.x}_{kv.Key.y}.asset";
                    var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                    if (old != null) { EditorUtility.CopySerialized(final, old); UnityEngine.Object.DestroyImmediate(final); final = old; }
                    else AssetDatabase.CreateAsset(final, path);
                    result[kv.Key] = new FarMesh { mesh = final, mats = mats.ToArray() };
                }
                AssetDatabase.SaveAssets();
            }
            finally { SetReadable(models, false); }
            long tris = result.Values.Sum(f => (long)f.mesh.triangles.Length / 3);
            s_Log.AppendLine($"Uzak görünüm: {result.Count} hücre, toplam {tris} üçgen");
            return result;
        }

        static void SetReadable(List<string> models, bool on)
        {
            EditorPrefs.SetBool(SCMapImportPostprocessor.ReadablePref, on);
            AssetDatabase.StartAssetEditing();
            try { foreach (var f in models) AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate); }
            finally { AssetDatabase.StopAssetEditing(); }
        }

        // ---- harita bilgisi
        static MapInfoAsset BuildInfoAsset(Dictionary<string, object> lay)
        {
            string p = DataDir + "/HaritaBilgisi.asset";
            var info = AssetDatabase.LoadAssetAtPath<MapInfoAsset>(p);
            if (info == null) { info = ScriptableObject.CreateInstance<MapInfoAsset>(); AssetDatabase.CreateAsset(info, p); }
            float h0 = F(Get(lay, "zemin_yuksekligi"), 20f);
            info.worldSize = F(Get(lay, "harita_m"), 2048f);
            info.groundHeight = h0;
            info.waterLevel = F(Get(lay, "su_seviyesi"), 15f);
            info.cellSize = I(Get(lay, "hucre_m"), 256);
            info.mapTexture = Tex("Assets/SonCephe/Art/UI/Harita/Harita_Tam_2048.png");
            info.mapTextureLabeled = Tex("Assets/SonCephe/Art/UI/Harita/Harita_Tam_Etiketli_2048.png");
            var labels = new Dictionary<string, string> { { "Merkez", "Merkez" }, { "Sanayi", "Sanayi" }, { "Askeri_Us", "Askerî Üs" }, { "Banliyo", "Banliyö" }, { "Koy", "Köy" }, { "Dusus_Alani", "Düşüş Alanı" } };
            info.zones.Clear();
            var nk = O(Get(lay, "noktalar"));
            var quality = new Dictionary<string, int>();
            foreach (var o in L(Get(nk, "yagma_bolge"))) { var d = O(o); quality[S(Get(d, "ad"))] = I(Get(d, "kalite"), 1); }
            foreach (var kv in O(Get(lay, "bolgeler")))
            {
                var r = L(kv.Value);
                info.zones.Add(new MapInfoAsset.Zone
                {
                    name = kv.Key, label = labels.TryGetValue(kv.Key, out var lb) ? lb : kv.Key,
                    rect = Rect.MinMaxRect(F(r[0]), F(r[1]), F(r[2]), F(r[3])),
                    lootQuality = quality.TryGetValue(kv.Key, out var q) ? q : 1,
                });
            }
            info.botPatrol.Clear();
            foreach (var o in L(Get(nk, "bot_devriye"))) { var v = V2(o); info.botPatrol.Add(new Vector3(v.x, h0, v.y)); }
            info.zombieZones.Clear();
            foreach (var o in L(Get(nk, "zombi_bolge")))
            {
                var d = O(o); var v = V2(Get(d, "pos"));
                info.zombieZones.Add(new MapInfoAsset.ZombieZone { name = S(Get(d, "ad")), center = new Vector3(v.x, h0, v.y), radius = F(Get(d, "yaricap"), 60f) });
            }
            info.vehicleSpawns.Clear();
            foreach (var o in L(Get(nk, "arac")))
            {
                var d = O(o); var v = V2(Get(d, "pos"));
                info.vehicleSpawns.Add(new MapInfoAsset.VehicleSpawn { type = S(Get(d, "tur")), position = new Vector3(v.x, h0, v.y), yaw = F(Get(d, "yaw")) });
            }
            var hp = V2(Get(nk, "helikopter_pisti"));
            info.helipad = new Vector3(hp.x, h0, hp.y);
            var riv = O(Get(lay, "nehir"));
            info.riverWidth = F(Get(riv, "genislik"), 46f);
            info.riverCenter.Clear();
            foreach (var o in L(Get(riv, "merkez"))) info.riverCenter.Add(V2(o));
            EditorUtility.SetDirty(info);
            AssetDatabase.SaveAssets();
            s_Log.AppendLine($"Harita bilgisi: {info.zones.Count} bölge, {info.botPatrol.Count} devriye noktası, {info.zombieZones.Count} zombi bölgesi, {info.vehicleSpawns.Count} araç noktası");
            return info;
        }

        // ---- test oyuncusu: ana caddenin güney girişi
        static void SpawnTestPlayer(Dictionary<string, object> lay, MapRuntime rt)
        {
            float h0 = F(Get(lay, "zemin_yuksekligi"), 20f);
            var pos = new Vector3(1024f + 4.5f, h0 + 0.3f, 262f);
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath("Erkek"));
            GameObject player = null;
            if (playerPrefab != null)
            {
                player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                player.transform.SetPositionAndRotation(pos, Quaternion.identity);
                if (player.GetComponent<DoorInteractor>() == null) player.AddComponent<DoorInteractor>();
                SCPhase3Integration.ConfigureForBattleRoyale(player);
            }
            var rigGo = new GameObject("KameraRig");
            var rig = rigGo.AddComponent<CameraRig>();
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(rigGo.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f; cam.farClipPlane = 1600f; cam.fieldOfView = 60f;
            camGo.AddComponent<AudioListener>();
            var camData = camGo.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            rig.cam = cam;
            if (player != null)
            {
                rig.target = player.transform;
                var di = player.GetComponent<DoorInteractor>();
                if (di != null) di.view = camGo.transform;
                rt.streamer.target = player.transform;
            }
            camGo.transform.position = pos + new Vector3(0.5f, 1.8f, -2.6f);
            var dogPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.DogPrefabPath);
            if (dogPrefab != null && player != null)
            {
                var d = (GameObject)PrefabUtility.InstantiatePrefab(dogPrefab);
                d.transform.SetPositionAndRotation(pos + new Vector3(1.2f, 0f, -0.8f), Quaternion.identity);
                var dc = d.GetComponent<SonCephe.Dog.DogCompanion>();
                if (dc != null) dc.owner = player.transform;
                SCPhase6Integration.InstallCharacterSelector(player, rig, rt.streamer, dc, ConfigurePlayer);
            }
            else if (player != null) SCPhase6Integration.InstallCharacterSelector(player, rig, rt.streamer, null, ConfigurePlayer);
        }

        static void ConfigurePlayer(GameObject p)
        {
            if (p.GetComponent<DoorInteractor>() == null) p.AddComponent<DoorInteractor>();
            var cam = Camera.main;
            var di = p.GetComponent<DoorInteractor>();
            if (di != null && cam != null) di.view = cam.transform;
            SCPhase3Integration.ConfigureForBattleRoyale(p);
        }

        // ------------------------------------------------------------------ NavMesh ve Occlusion (bütün hücreler açık)
        static List<Scene> OpenAll()
        {
            var opened = new List<Scene>();
            var master = EditorSceneManager.OpenScene(MasterScene, OpenSceneMode.Single);
            opened.Add(master);
            var files = Directory.GetFiles(CellSceneDir, "*.unity");
            for (int i = 0; i < files.Length; i++)
            {
                Progress("Hücre açılıyor " + Path.GetFileName(files[i]), 0.3f * i / files.Length);
                opened.Add(EditorSceneManager.OpenScene(files[i].Replace('\\', '/'), OpenSceneMode.Additive));
            }
            SceneManager.SetActiveScene(master);
            return opened;
        }

        static void BakeNavMesh()
        {
#if SC_AI_NAV
            if (!File.Exists(MasterScene)) { s_Log.AppendLine("Önce haritayı kurun."); return; }
            var scenes = OpenAll();
            var surface = UnityEngine.Object.FindFirstObjectByType<NavMeshSurface>();
            if (surface == null) { s_Log.AppendLine("NavMeshSurface bulunamadı."); return; }
            surface.overrideVoxelSize = true; surface.voxelSize = 0.2f;
            surface.overrideTileSize = true; surface.tileSize = 256;
            Progress("NavMesh fırınlanıyor (birkaç dakika sürebilir)", 0.5f);
            var t0 = DateTime.Now;
            surface.BuildNavMesh();
            var data = surface.navMeshData;
            if (data != null)
            {
                string p = DataDir + "/Harita_NavMesh.asset";
                if (AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(p) != null) AssetDatabase.DeleteAsset(p);
                AssetDatabase.CreateAsset(data, p);
                surface.navMeshData = AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(p);
                EditorSceneManager.MarkSceneDirty(scenes[0]);
                EditorSceneManager.SaveScene(scenes[0]);
            }
            for (int i = scenes.Count - 1; i >= 1; i--) EditorSceneManager.CloseScene(scenes[i], true);
            s_Log.AppendLine($"NavMesh: {(data != null ? "fırınlandı" : "BAŞARISIZ")} ({(DateTime.Now - t0).TotalSeconds:0} sn)");
#else
            s_Log.AppendLine("AI Navigation paketi yok; NavMesh fırınlanamadı.");
#endif
        }

        static void BakeOcclusion()
        {
            if (!File.Exists(MasterScene)) { s_Log.AppendLine("Önce haritayı kurun."); return; }
            var scenes = OpenAll();
            StaticOcclusionCulling.smallestOccluder = 6f;
            StaticOcclusionCulling.smallestHole = 0.3f;
            StaticOcclusionCulling.backfaceThreshold = 100f;
            Progress("Occlusion Culling fırınlanıyor", 0.5f);
            bool ok = StaticOcclusionCulling.Compute();
            foreach (var s in scenes) EditorSceneManager.SaveScene(s);
            for (int i = scenes.Count - 1; i >= 1; i--) EditorSceneManager.CloseScene(scenes[i], true);
            s_Log.AppendLine("Occlusion Culling: " + (ok ? "fırınlandı" : "BAŞARISIZ"));
        }
    }
}
