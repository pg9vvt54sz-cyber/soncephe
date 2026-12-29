using System.Collections.Generic;
using System.IO;
using SonCephe.Core;
using SonCephe.Map;
using SonCephe.UI;
using SonCephe.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 4 araç kurulumu:
    /// - ZIP modellerinden (Araba → Askerî Araç, Helikopter) ve Aşama 4 araç modellerinden (Art/Models/Araclar/&lt;Ad&gt;/&lt;Ad&gt;.fbx + .json)
    ///   sürülebilir araç prefabları (Prefabs/Araclar/Arac_&lt;id&gt;.prefab): gövde + LOD, çarpışma, Rigidbody, araç bileşeni, silah, engel.
    /// - Harita sahnesine (MapInfoAsset.vehicleSpawns) ve test sahnesine yerleştirme.
    /// - Oyuncuya VehicleInteractor, sahneye araç HUD'u.
    /// </summary>
    public static class SCVehicleSetup
    {
        public const string ModelDir = SCPaths.Models + "/Araclar";
        public const string PrefabDir = SCPaths.Prefabs + "/Araclar";
        public const string MatDir = SCPaths.Materials + "/Araclar";
        public const string RootName = "Araclar";

        public static string PrefabPath(string id) => PrefabDir + "/Arac_" + id + ".prefab";

        [MenuItem("Son Cephe/Araçlar/1 - Araç Prefablarını Kur")]
        public static void BuildMenu()
        {
            var list = BuildVehiclePrefabs();
            EditorUtility.DisplayDialog("Son Cephe", list.Count + " araç prefabı kuruldu.\nAyrıntılar Console'da.", "Tamam");
        }

        [MenuItem("Son Cephe/Araçlar/2 - Araçları Açık Harita Sahnesine Yerleştir")]
        public static void PlaceMenu() => PlaceVehiclesInMap();

        // ------------------------------------------------------------ prefablar
        public static List<GameObject> BuildVehiclePrefabs()
        {
            var made = new List<GameObject>();
            var ids = new HashSet<string>();
            Directory.CreateDirectory(PrefabDir);

            // 1) ZIP modelleri (kullanıcının kendi modelleri önceliklidir)
            foreach (var (model, yaw, spec) in VehicleCatalog.ZipVehicles())
            {
                string path = SCPaths.ModelPath(model);
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) { Debug.LogWarning("[SonCephe] Araç modeli yok, atlandı: " + path); continue; }
                var mat = SCMaterialBuilder.GetOrCreate(model);
                var go = BuildPrefab(spec, path, model, yaw, r => mat, true);
                if (go != null) { made.Add(go); ids.Add(spec.id); }
            }

            // 2) Aşama 4 modelleri
            if (Directory.Exists(ModelDir))
            {
                foreach (var dir in Directory.GetDirectories(ModelDir))
                {
                    string ad = Path.GetFileName(dir);
                    string fbx = ModelDir + "/" + ad + "/" + ad + ".fbx";
                    string json = ModelDir + "/" + ad + "/" + ad + ".json";
                    if (!File.Exists(fbx) || !File.Exists(json)) { Debug.LogWarning("[SonCephe] " + ad + ": FBX veya JSON eksik, atlandı (model üretimi sürüyor olabilir)."); continue; }
                    VehicleSpec spec;
                    try { spec = VehicleSpec.FromJson(File.ReadAllText(json)); }
                    catch (System.Exception e) { Debug.LogError("[SonCephe] " + json + " okunamadı: " + e.Message); continue; }
                    if (spec == null) continue;
                    if (string.IsNullOrEmpty(spec.id)) spec.id = ad;
                    if (string.IsNullOrEmpty(spec.displayName)) spec.displayName = ad;
                    if (ids.Contains(spec.id)) { Debug.LogWarning("[SonCephe] " + spec.id + " zaten ZIP modelinden kuruldu; " + ad + " atlandı."); continue; }
                    // yalnız henüz tanınmayan dosya içe aktarılır; hazır model her kurulumda yeniden işlenmez
                    if (AssetDatabase.LoadAssetAtPath<GameObject>(fbx) == null) AssetDatabase.ImportAsset(fbx);
                    if (AssetDatabase.LoadAssetAtPath<GameObject>(fbx) == null) { Debug.LogWarning("[SonCephe] " + fbx + " içe aktarılamadı."); continue; }
                    // malzemeler (model üreticisi): gövde/kule/namlu → <Ad>_Govde, tekerlek/pervane → <Ad>_Parca, enkaz → <Ad>_Enkaz
                    var govde = ModelMaterial(ad, "", ad);
                    var parca = ModelMaterial(ad, "_Parca", ad + "_Parca");
                    var enkaz = ModelMaterial(ad, "_Enkaz", ad + "_Enkaz");
                    string enkazName = ad + "_Enkaz";
                    var go = BuildPrefab(spec, fbx, ad, 0f, r =>
                    {
                        string n = r.name;
                        if (n == enkazName) return enkaz;
                        if (n.StartsWith("Teker_") || n.StartsWith("Pervane_")) return parca;
                        return govde;
                    }, false);
                    if (go != null) { made.Add(go); ids.Add(spec.id); }
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[SonCephe] Araç prefabları: " + string.Join(", ", ids));
            return made;
        }

        /// <summary>
        /// Aşama 4 modelinin URP Lit malzemesi: dokular &lt;Ad&gt;&lt;ek&gt;_BaseColor / _Normal / _MetallicSmoothness (png/jpg).
        /// ek: "" gövde, "_Parca" tekerlek-silah-pervane atlası, "_Enkaz" yanık enkaz (yalnız renk).
        /// </summary>
        static Material ModelMaterial(string ad, string suffix, string matName)
        {
            Directory.CreateDirectory(MatDir);
            string path = MatDir + "/M_" + matName + ".mat";
            var shader = SCMaterialBuilder.LitShader();
            if (shader == null) return null;
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(shader) { name = "M_" + matName }; AssetDatabase.CreateAsset(mat, path); }
            else if (mat.shader != shader) mat.shader = shader;
            string dir = ModelDir + "/" + ad + "/" + ad + suffix;
            var baseTex = Tex(dir + "_BaseColor", false, true);
            var normal = Tex(dir + "_Normal", true, false);
            var ms = Tex(dir + "_MetallicSmoothness", false, false);
            mat.SetColor("_BaseColor", Color.white);
            if (baseTex != null) { mat.SetTexture("_BaseMap", baseTex); mat.mainTexture = baseTex; }
            if (normal != null) { mat.SetTexture("_BumpMap", normal); mat.SetFloat("_BumpScale", 1f); mat.EnableKeyword("_NORMALMAP"); }
            else mat.DisableKeyword("_NORMALMAP");
            if (ms != null)
            {
                mat.SetTexture("_MetallicGlossMap", ms);
                mat.SetFloat("_Smoothness", 1f);
                mat.SetFloat("_SmoothnessTextureChannel", 0f);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else
            {
                mat.DisableKeyword("_METALLICSPECGLOSSMAP");
                mat.SetFloat("_Metallic", suffix == "_Enkaz" ? 0.15f : 0.3f);
                mat.SetFloat("_Smoothness", suffix == "_Enkaz" ? 0.1f : 0.35f);
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Texture2D Tex(string pathNoExt, bool normal, bool srgb)
        {
            foreach (var ext in new[] { ".png", ".jpg", ".tga" })
            {
                string p = pathNoExt + ext;
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                bool dirty = false;
                if (normal && imp.textureType != TextureImporterType.NormalMap) { imp.textureType = TextureImporterType.NormalMap; dirty = true; }
                if (!normal && imp.sRGBTexture != srgb) { imp.sRGBTexture = srgb; dirty = true; }
                if (!imp.streamingMipmaps) { imp.streamingMipmaps = true; dirty = true; }
                if (dirty) imp.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            return null;
        }

        static GameObject BuildPrefab(VehicleSpec spec, string modelPath, string modelName, float modelYaw, System.Func<Renderer, Material> materialFor, bool zip)
        {
            var root = new GameObject("Arac_" + spec.id);
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
            model.name = "Model";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(0f, modelYaw, 0f);

            Transform col = FindDeep(model.transform, modelName + "_COL");
            Transform wreck = FindDeep(model.transform, modelName + "_Enkaz");
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                var m = materialFor(r);
                if (m != null)
                {
                    var arr = r.sharedMaterials;
                    for (int i = 0; i < arr.Length; i++) arr[i] = m;
                    r.sharedMaterials = arr.Length > 0 ? arr : new[] { m };
                }
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            TuneLods(model);

            // ---- çarpışma
            if (col != null)
            {
                var mc = col.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = col.GetComponent<MeshFilter>() != null ? col.GetComponent<MeshFilter>().sharedMesh : null;
                mc.convex = true;
                var r = col.GetComponent<Renderer>();
                if (r != null) r.enabled = false;
            }
            else if (zip && spec.kind == VehicleKind.Helicopter)
            {
                // gövde LOD2 ağının dışbükey kabuğu (pervaneler hariç; iniş takımı dahil)
                var lod2 = FindDeep(model.transform, modelName + "_LOD2");
                var mf = lod2 != null ? lod2.GetComponent<MeshFilter>() : null;
                if (mf != null) { var mc = lod2.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; mc.convex = true; }
                else BoxBody(root.transform, spec, 0.2f);
            }
            else
            {
                // tekerlekler gövdeyle birleşikse kabuk tekerleği de içerir: gövde kutusu tekerlek yüksekliğinin üstünde
                float clearance = 0.2f;
                foreach (var w in spec.wheels) clearance = Mathf.Max(clearance, w.pos.y + w.radius * 0.45f);
                BoxBody(root.transform, spec, clearance);
                if (spec.turretPivot.sqrMagnitude > 0.01f)
                {
                    var t = new GameObject("Carpisma_Kule");
                    t.transform.SetParent(root.transform, false);
                    var b = t.AddComponent<BoxCollider>();
                    b.center = spec.turretPivot; b.size = new Vector3(0.9f, 0.5f, 1.0f);
                }
            }
            if (wreck != null) wreck.gameObject.SetActive(false);

            // ---- fizik ve araç bileşeni
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = Mathf.Max(50f, spec.mass);
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            Vehicle v;
            switch (spec.kind)
            {
                case VehicleKind.Helicopter: v = root.AddComponent<HelicopterVehicle>(); break;
                case VehicleKind.Airplane: v = root.AddComponent<AirplaneVehicle>(); break;
                default:
                    var wv = root.AddComponent<WheeledVehicle>();
                    if (spec.kind == VehicleKind.Truck) { wv.suspensionDistance = 0.32f; wv.acceleration = 3.6f; wv.springFrequency = 1.4f; }
                    if (spec.kind == VehicleKind.Armored) { wv.suspensionDistance = 0.3f; wv.acceleration = 4.2f; wv.antiRoll = 0.8f; }
                    v = wv;
                    break;
            }
            v.spec = spec;
            v.modelRoot = model.transform;
            v.wreckModel = wreck != null ? wreck.gameObject : null;
            if (spec.kind == VehicleKind.Truck || spec.kind == VehicleKind.Airplane) { v.explosionDamage = 160f; v.explosionRadius = 11f; }

            if (!string.IsNullOrEmpty(spec.weaponId))
            {
                var w = root.AddComponent<VehicleWeapon>();
                w.vehicle = v;
                w.ApplyPreset(VehicleCatalog.Weapon(spec.weaponId));
                w.turret = FindDeep(model.transform, "Kule");
                w.barrel = FindDeep(model.transform, "Namlu");   // Kule'nin çocuğu olabilir: özyinelemeli arama
            }

            // ---- bot/köpek yol bulma: duran araç NavMesh'i oyar
            var obs = root.AddComponent<NavMeshObstacle>();
            obs.shape = NavMeshObstacleShape.Box;
            obs.center = new Vector3(0f, spec.size.y * 0.5f, 0f);
            obs.size = spec.size;
            obs.carving = true;
            obs.carveOnlyStationary = true;

            SCLayers.SetLayerRecursive(root, SCLayers.Get(SCLayers.Vehicle));
            string path = PrefabPath(spec.id);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            Debug.Log("[SonCephe] Araç prefabı: " + path + " (" + spec.kind + ", " + spec.seats.Count + " koltuk, " + spec.wheels.Count + " teker" +
                      (zip && spec.wheels.Count > 0 ? ", tekerlek görseli gövdeyle tek parça" : "") + ")");
            return prefab;
        }

        static void BoxBody(Transform root, VehicleSpec spec, float bottom)
        {
            var t = new GameObject("Carpisma_Govde");
            t.transform.SetParent(root, false);
            var b = t.AddComponent<BoxCollider>();
            float top = Mathf.Max(bottom + 0.5f, spec.size.y * 0.82f);
            b.center = new Vector3(0f, (bottom + top) * 0.5f, 0f);
            b.size = new Vector3(Mathf.Max(0.5f, spec.size.x * 0.96f), top - bottom, Mathf.Max(0.5f, spec.size.z * 0.97f));
        }

        static void TuneLods(GameObject model)
        {
            var lg = model.GetComponentInChildren<LODGroup>();
            if (lg == null) return;
            var lods = lg.GetLODs();
            if (lods.Length >= 3)
            {
                lods[0].screenRelativeTransitionHeight = 0.4f;
                lods[1].screenRelativeTransitionHeight = 0.12f;
                lods[2].screenRelativeTransitionHeight = 0.015f;
                lg.SetLODs(lods);
            }
        }

        static Transform FindDeep(Transform t, string n)
        {
            if (t.name == n) return t;
            for (int i = 0; i < t.childCount; i++)
            {
                var r = FindDeep(t.GetChild(i), n);
                if (r != null) return r;
            }
            return null;
        }

        // ------------------------------------------------------------ yerleştirme
        /// <summary>Açık sahnedeki (harita ana sahnesi) araç doğma noktalarına prefabları yerleştirir. Tekrar çalıştırılabilir.</summary>
        public static void PlaceVehiclesInMap()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.path.Replace('\\', '/').EndsWith(Path.GetFileName(SCMapBuilder.MasterScene)))
                Debug.LogWarning("[SonCephe] Açık sahne harita ana sahnesi değil (" + scene.path + "); araçlar yine de bu sahneye yerleştiriliyor.");
            var info = AssetDatabase.LoadAssetAtPath<MapInfoAsset>(SCMapBuilder.DataDir + "/HaritaBilgisi.asset");
            if (info == null) { Debug.LogError("[SonCephe] Harita bilgisi yok: önce haritayı kurun."); return; }

            var root = ResetRoot(scene);
            int placed = 0;
            var missing = new HashSet<string>();
            foreach (var s in info.vehicleSpawns)
            {
                var prefab = ResolvePrefab(s.type);
                if (prefab == null) { missing.Add(s.type); continue; }
                Place(prefab, root, s.position, s.yaw, info.groundHeight);
                placed++;
            }

            // uçak: haritada uçak noktası yoksa askerî üsteki en yakın açık ve düz alana
            foreach (var plane in AirplanePrefabs())
            {
                bool hasSpawn = false;
                foreach (var s in info.vehicleSpawns) if (ResolvePrefab(s.type) == plane) hasSpawn = true;
                if (hasSpawn) continue;
                var v = plane.GetComponent<Vehicle>();
                if (FindOpenSpot(info, v.spec.size, out Vector3 pos, out float yaw))
                {
                    Place(plane, root, pos, yaw, info.groundHeight);
                    placed++;
                }
                else Debug.LogWarning("[SonCephe] " + plane.name + " için açık düz alan bulunamadı; haritaya konmadı.");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[SonCephe] Haritaya " + placed + " araç yerleştirildi." + (missing.Count > 0 ? " Prefabı olmayan türler: " + string.Join(", ", missing) : ""));
        }

        /// <summary>Harita doğma türü → araç kimliği (harita düzeni ile model üreticisi adları farklı olabilir).</summary>
        static readonly Dictionary<string, string[]> Aliases = new Dictionary<string, string[]>
        {
            { "Kamyon", new[] { "AskeriKamyon" } },
            { "Ucak", new[] { "NakliyeUcagi" } },
            { "Zirhli", new[] { "ZirhliArac" } },
        };

        static GameObject ResolvePrefab(string type)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(type));
            if (p != null) return p;
            if (Aliases.TryGetValue(type, out var ids))
                foreach (var id in ids)
                {
                    p = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(id));
                    if (p != null) return p;
                }
            return null;
        }

        /// <summary>Test sahnesi: bütün araç prefabları origin'den başlayarak yan yana dizilir.</summary>
        public static void PlaceVehiclesInTestScene(Vector3 origin)
        {
            var scene = SceneManager.GetActiveScene();
            var root = ResetRoot(scene);
            if (!Directory.Exists(PrefabDir)) return;
            float x = 0f;
            foreach (var f in Directory.GetFiles(PrefabDir, "Arac_*.prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(f.Replace('\\', '/'));
                var v = prefab != null ? prefab.GetComponent<Vehicle>() : null;
                if (v == null) continue;
                float w = Mathf.Max(3f, v.spec.size.x, v.spec.kind == VehicleKind.Helicopter ? 12f : 0f);
                x += w * 0.5f;
                Place(prefab, root, origin + new Vector3(x, 0f, 0f), 0f, origin.y);
                x += w * 0.5f + 4f;
            }
            EditorSceneManager.MarkSceneDirty(scene);
        }

        static Transform ResetRoot(Scene scene)
        {
            foreach (var go in scene.GetRootGameObjects())
                if (go.name == RootName) Object.DestroyImmediate(go);
            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            return root.transform;
        }

        static void Place(GameObject prefab, Transform parent, Vector3 p, float yaw, float fallbackY)
        {
            float y = GroundY(p, fallbackY);
            var v = prefab.GetComponent<Vehicle>();
            float lift = v != null && VehicleMath.IsWheeled(v.spec.kind) ? 0.35f : 0.15f;
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            go.transform.SetPositionAndRotation(new Vector3(p.x, y + lift, p.z), Quaternion.Euler(0f, yaw, 0f));
        }

        /// <summary>Zemin yüksekliği: arazi örneği ve sahnede yüklü çarpıştırıcılar (yol, köprü) içinden en yükseği.</summary>
        static float GroundY(Vector3 p, float fallback)
        {
            float y = float.NegativeInfinity;
            foreach (var t in Terrain.activeTerrains)
            {
                if (t == null || t.terrainData == null) continue;
                Vector3 tp = t.transform.position, sz = t.terrainData.size;
                if (p.x < tp.x || p.z < tp.z || p.x > tp.x + sz.x || p.z > tp.z + sz.z) continue;
                y = Mathf.Max(y, t.SampleHeight(p) + tp.y);
            }
            if (Physics.Raycast(new Vector3(p.x, p.y + 300f, p.z), Vector3.down, out var h, 700f, SCLayers.EnvironmentMask & ~(1 << SCLayers.Get(SCLayers.Vehicle)), QueryTriggerInteraction.Ignore))
                y = Mathf.Max(y, h.point.y);
            return float.IsInfinity(y) ? fallback : y;
        }

        static IEnumerable<GameObject> AirplanePrefabs()
        {
            if (!Directory.Exists(PrefabDir)) yield break;
            foreach (var f in Directory.GetFiles(PrefabDir, "Arac_*.prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(f.Replace('\\', '/'));
                var v = prefab != null ? prefab.GetComponent<Vehicle>() : null;
                if (v != null && v.spec.kind == VehicleKind.Airplane) yield return prefab;
            }
        }

        /// <summary>
        /// Uçak için açık alan: harita düzenindeki yerleşimlerden (bina, prop) uzak, nehir dışında ve arazisi düz bir nokta.
        /// Önce askerî üs, sonra düşüş alanı, en son bütün harita taranır.
        /// </summary>
        static bool FindOpenSpot(MapInfoAsset info, Vector3 size, out Vector3 pos, out float yaw)
        {
            pos = default; yaw = 0f;
            string layPath = SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json";
            if (!File.Exists(layPath)) return false;
            var lay = SCJson.O(SCJson.Parse(File.ReadAllText(layPath)));
            var pts = new List<Vector2>();
            foreach (var o in SCJson.L(SCJson.Get(lay, "yerlesimler")))
            {
                var d = SCJson.O(o);
                if (d == null) continue;
                pts.Add(new Vector2(SCJson.F(SCJson.Get(d, "x")), SCJson.F(SCJson.Get(d, "y"))));
            }
            foreach (var s in info.vehicleSpawns) pts.Add(new Vector2(s.position.x, s.position.z));
            float clear = Mathf.Max(size.x, size.z) * 0.5f + 18f;
            var zones = new List<Rect>();
            foreach (var name in new[] { "Askeri_Us", "Dusus_Alani" })
                foreach (var z in info.zones) if (z.name == name) zones.Add(z.rect);
            zones.Add(new Rect(60f, 60f, info.worldSize - 120f, info.worldSize - 120f));
            foreach (var r in zones)
            {
                Vector2 c = r.center;
                float best = float.MaxValue; Vector2 bestP = default;
                for (float x = r.xMin + clear; x <= r.xMax - clear; x += 12f)
                    for (float z = r.yMin + clear; z <= r.yMax - clear; z += 12f)
                    {
                        var q = new Vector2(x, z);
                        if (info.RiverDistance(new Vector3(x, 0f, z)) < info.riverWidth * 0.5f + clear) continue;
                        bool blocked = false;
                        for (int i = 0; i < pts.Count && !blocked; i++) if ((pts[i] - q).sqrMagnitude < clear * clear) blocked = true;
                        if (blocked || !Flat(new Vector3(x, 0f, z), size, info.groundHeight)) continue;
                        float d = (q - c).sqrMagnitude;
                        if (d < best) { best = d; bestP = q; }
                    }
                if (best < float.MaxValue) { pos = new Vector3(bestP.x, info.groundHeight, bestP.y); return true; }
            }
            return false;
        }

        static bool Flat(Vector3 p, Vector3 size, float fallback)
        {
            float mn = float.MaxValue, mx = float.MinValue;
            float hx = size.x * 0.5f, hz = size.z * 0.5f;
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++)
                {
                    float y = GroundY(p + new Vector3(hx * i * 0.5f, 0f, hz * j * 0.5f), fallback);
                    mn = Mathf.Min(mn, y); mx = Mathf.Max(mx, y);
                }
            return mx - mn < 1.2f;
        }

        // ------------------------------------------------------------ oyuncu ve sahne
        public static void InstallOnPlayer(GameObject player)
        {
            if (player == null) return;
            var vi = player.GetComponent<VehicleInteractor>();
            if (vi == null) vi = player.AddComponent<VehicleInteractor>();
            vi.motor = player.GetComponent<Character.CharacterMotor>();
            EditorUtility.SetDirty(player);
        }

        /// <summary>Araç HUD'u ve istem zinciri (sahnede bir kez).</summary>
        public static void InstallInScene()
        {
            if (Object.FindFirstObjectByType<VehicleHud>() != null) return;
            var go = new GameObject("AracHUD");
            go.AddComponent<VehicleHud>();
            go.AddComponent<VehicleHudBinder>();
            EditorSceneManager.MarkSceneDirty(go.scene);
        }
    }
}
