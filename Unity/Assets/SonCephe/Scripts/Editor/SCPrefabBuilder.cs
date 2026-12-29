using System.Collections.Generic;
using System.IO;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Dog;
using SonCephe.Player;
using SonCephe.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Prefabları oluşturur: karakterler (oyuncu + yan karakterler), köpek, silahlar, kask ve proplar.
    /// Modeller FBX'in iç içe (nested) prefab örneği olarak kalır; FBX güncellenirse prefablar da güncellenir.
    /// </summary>
    public static class SCPrefabBuilder
    {
        public const string CharDir = SCPaths.Prefabs + "/Karakterler";
        public const string WeaponDir = SCPaths.Prefabs + "/Silahlar";
        public const string PropDir = SCPaths.Prefabs + "/Proplar";
        public const string ProfilePath = SCPaths.Data + "/HareketProfili.asset";

        public static string PlayerPrefabPath(string n) => CharDir + "/Oyuncu_" + n + ".prefab";
        public static string CharPrefabPath(string n) => CharDir + "/Karakter_" + n + ".prefab";
        public static string WeaponPrefabPath(string n) => WeaponDir + "/Silah_" + n + ".prefab";
        public static string PropPrefabPath(string n) => PropDir + "/" + n + ".prefab";
        public const string DogPrefabPath = CharDir + "/Kopek.prefab";
        /// <summary>Düşman bot: Erkek modeli, ortak insan Animator'ı (SC_Insan), M16, kasksız.</summary>
        public const string BotPrefabPath = CharDir + "/Bot_Dusman.prefab";
        public const string BotModel = "Erkek";

        // ------------------------------------------------------------ veri varlıkları
        public static LocomotionProfile Profile()
        {
            var p = AssetDatabase.LoadAssetAtPath<LocomotionProfile>(ProfilePath);
            if (p != null) return p;
            Directory.CreateDirectory(SCPaths.Data);
            p = ScriptableObject.CreateInstance<LocomotionProfile>();
            AssetDatabase.CreateAsset(p, ProfilePath);
            return p;
        }

        public static WeaponPoseProfile PoseProfile(string weapon)
        {
            string path = SCPaths.Data + "/Tutus_" + weapon + ".asset";
            var p = AssetDatabase.LoadAssetAtPath<WeaponPoseProfile>(path);
            if (p != null) return p;
            Directory.CreateDirectory(SCPaths.Data);
            p = ScriptableObject.CreateInstance<WeaponPoseProfile>();
            switch (weapon)
            {
                case "Bicak":
                    p.holdType = HoldType.Knife; p.twoHanded = false;
                    p.holsterEuler = Vector3.zero;
                    break;
                case "ElBombasi":
                    p.holdType = HoldType.Grenade; p.twoHanded = false;
                    break;
                case "M416":
                    p.hipPosition = new Vector3(0.02f, -0.11f, 0.22f);
                    p.adsZoom = 1.3f;
                    break;
                case "M16":
                    p.hipPosition = new Vector3(0.02f, -0.10f, 0.22f);
                    p.recoilPitch = 3.2f; p.cameraRecoilPitch = 0.8f;
                    break;
                case "KSR29":
                    p.adsZoom = 6f; p.recoilPitch = 5.5f; p.cameraRecoilPitch = 2.2f; p.fppHipPosition = new Vector3(0.13f, -0.16f, 0.26f);
                    break;
                case "R870":
                    p.recoilPitch = 6f; p.cameraRecoilPitch = 2.6f;
                    break;
                case "M60":
                    p.recoilPitch = 2.4f; p.fppHipPosition = new Vector3(0.14f, -0.20f, 0.28f);
                    break;
                case "VZ61":
                    p.recoilPitch = 1.8f; p.cameraRecoilPitch = 0.4f; p.fppHipPosition = new Vector3(0.12f, -0.15f, 0.36f);
                    break;
                case "M1911":
                    p.holdType = HoldType.Pistol; p.recoilPitch = 5f; p.cameraRecoilPitch = 1.2f;
                    p.fppHipPosition = new Vector3(0.09f, -0.13f, 0.44f); p.fppAdsEyeDistance = 0.34f;
                    break;
            }
            AssetDatabase.CreateAsset(p, path);
            return p;
        }

        // ------------------------------------------------------------ yardımcılar
        static GameObject InstModel(string name, Transform parent)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(SCPaths.ModelPath(name));
            if (fbx == null) { Debug.LogError("[SonCephe] Model bulunamadı: " + SCPaths.ModelPath(name)); return null; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(fbx, parent);
            go.name = "Model";
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            var mat = SCMaterialBuilder.GetOrCreate(name);
            if (mat != null)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) Boya(r, mat);
            return go;
        }

        /// <summary>
        /// Çizicinin BÜTÜN malzeme yuvalarını doldurur. sharedMaterial yalnız ilkini değiştirir; modeller malzemesiz içe aktarıldığı için
        /// kalan yuvalarda Unity'nin yerleşik "Default-Material"i (URP'de pembe) kalırdı.
        /// </summary>
        internal static void Boya(Renderer r, Material mat)
        {
            var m = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
            for (int i = 0; i < m.Length; i++) m[i] = mat;
            r.sharedMaterials = m;
        }

        internal static void TuneLods(GameObject model, float l0, float l1, float l2)
        {
            var lg = model.GetComponentInChildren<LODGroup>();
            if (lg == null) return;
            var lods = lg.GetLODs();
            if (lods.Length >= 3)
            {
                lods[0].screenRelativeTransitionHeight = l0;
                lods[1].screenRelativeTransitionHeight = l1;
                lods[2].screenRelativeTransitionHeight = l2;
                lg.SetLODs(lods);
            }
        }

        internal static GameObject Save(GameObject root, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        internal static Transform Point(Transform parent, string name, Vector3 local)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = local;
            return t;
        }

        // ------------------------------------------------------------ silahlar
        public static void BuildWeapons()
        {
            // tutuş verisi varsa silahlar yeni sistemle kurulur (10 silah, el hedefleri ve tür profilleriyle)
            var gripLog = new List<string>();
            var withGrips = new HashSet<string>();
            if (SCGripBuilder.Available)
            {
                gripLog = SCGripBuilder.BuildAll();
                foreach (string id in SCGripBuilder.WeaponIds())
                    if (File.Exists(WeaponPrefabPath(id))) withGrips.Add(id);
                foreach (string l in gripLog) Debug.Log("[SonCephe] " + l);
            }
            foreach (var n in SCPaths.Weapons)
            {
                if (withGrips.Contains(n)) continue;
                var root = new GameObject(n);
                var model = InstModel(n, root.transform);
                if (model == null) { Object.DestroyImmediate(root); continue; }
                TuneLods(model, 0.08f, 0.03f, 0.008f);
                var wm = root.AddComponent<WeaponModel>();
                wm.weaponId = n;
                wm.displayName = n switch { "Bicak" => "Bıçak", "ElBombasi" => "El Bombası", _ => n };
                wm.category = n switch { "Bicak" => WeaponCategory.Knife, "ElBombasi" => WeaponCategory.Grenade, _ => WeaponCategory.AssaultRifle };
                wm.pose = PoseProfile(n);
                wm.icon = AssetDatabase.LoadAssetAtPath<Sprite>(SCPaths.UI + "/Icons/" + n + ".png");
                if (!SCPaths.WeaponPointTable.TryGetValue(n, out var pts)) { Debug.LogWarning("[SonCephe] " + n + ": tutuş verisi de nokta tablosu da yok, silah prefabı kurulmadı."); Object.DestroyImmediate(root); continue; }
                wm.grip = Point(root.transform, "Kabza", Vector3.zero);
                wm.muzzle = Point(root.transform, "NamluUcu", pts.muzzle);
                if (wm.category == WeaponCategory.AssaultRifle)
                {
                    wm.foreGrip = Point(root.transform, "OnTutamak", pts.fore);
                    wm.magazine = Point(root.transform, "Sarjor", pts.mag);
                    wm.sight = Point(root.transform, "Nisangah", pts.sight);
                }
                // yerde dururken fizik için (eldeyken WeaponHolder kapatır)
                var col = root.AddComponent<BoxCollider>();
                var rends = model.GetComponentsInChildren<MeshRenderer>();
                var b = rends.Length > 0 ? rends[0].bounds : new Bounds(Vector3.zero, Vector3.one * 0.1f);
                foreach (var r in rends) b.Encapsulate(r.bounds);   // kök dünyada orijinde: dünya sınırı = yerel sınır
                col.center = b.center; col.size = Vector3.Max(b.size, Vector3.one * 0.03f);
                Save(root, WeaponPrefabPath(n));
            }
        }

        // ------------------------------------------------------------ proplar
        public static void BuildProps()
        {
            foreach (var n in SCPaths.Props)
            {
                var root = new GameObject(n);
                var model = InstModel(n, root.transform);
                if (model == null) { Object.DestroyImmediate(root); continue; }
                bool small = n == "Kask";
                TuneLods(model, small ? 0.06f : 0.45f, small ? 0.02f : 0.18f, small ? 0.005f : 0.03f);
                if (!small)
                {
                    // çarpışma: orta detay (LOD1) ağı ile — görünmez duvar olmasın diye görselle aynı şekil
                    foreach (var mf in model.GetComponentsInChildren<MeshFilter>())
                    {
                        if (mf.sharedMesh == null || !mf.name.EndsWith("_LOD1")) continue;
                        var mc = mf.gameObject.AddComponent<MeshCollider>();
                        mc.sharedMesh = mf.sharedMesh;
                    }
                    SCLayers.SetLayerRecursive(root, SCLayers.Get(SCLayers.Environment));
                    GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic);
                }
                Save(root, PropPrefabPath(n));
            }
        }

        // ------------------------------------------------------------ karakterler
        public static GameObject BuildCharacter(string n, bool player, SCAnimatorBuilder.Result anim) =>
            BuildCharacter(n, player, false, player ? PlayerPrefabPath(n) : CharPrefabPath(n), anim);

        /// <summary>Düşman bot prefabı. Ayrı bir modeli yoktur; bileşenler tek seferde, eksiksiz kurulur (varyant değil).</summary>
        public static GameObject BuildBot(SCAnimatorBuilder.Result anim) => BuildCharacter(BotModel, false, true, BotPrefabPath, anim);

        static GameObject BuildCharacter(string n, bool player, bool bot, string prefabPath, SCAnimatorBuilder.Result anim)
        {
            var root = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
            int layer = SCLayers.Get(player ? SCLayers.Player : SCLayers.Character);
            var model = InstModel(n, root.transform);
            if (model == null) { Object.DestroyImmediate(root); return null; }
            TuneLods(model, 0.3f, 0.1f, 0.012f);

            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.avatar = SCAvatarTools.LoadAvatar(SCPaths.ModelPath(n));
            string ctrl = bot ? SCAnimatorBuilder.HumanControllerPath : SCAnimatorBuilder.ControllerFor(n);
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrl);
            animator.applyRootMotion = false;
            animator.cullingMode = player ? AnimatorCullingMode.AlwaysAnimate : AnimatorCullingMode.CullUpdateTransforms;
            model.AddComponent<HumanoidIK>();
            model.AddComponent<HandIKRig>();

            var cc = root.AddComponent<CharacterController>();
            cc.radius = 0.3f; cc.height = 1.8f; cc.center = new Vector3(0f, 0.92f, 0f); cc.stepOffset = 0.38f; cc.slopeLimit = 48f; cc.skinWidth = 0.03f;
            var motor = root.AddComponent<CharacterMotor>();
            motor.profile = Profile();
            var sockets = root.AddComponent<EquipmentSockets>();
            sockets.animator = animator;
            var driver = root.AddComponent<CharacterAnimatorDriver>();
            driver.animator = animator;
            driver.motor = motor;
            if (n == SCAnimatorBuilder.AliModel && ctrl == SCAnimatorBuilder.AliControllerPath)
            {
                root.AddComponent<AliMovement>();
                if (SCAnimatorBuilder.AliResult.standMax > 0f) anim = SCAnimatorBuilder.AliResult;   // Ali'nin kendi ağaç hızları
            }
            if (anim.standMax > 0f) { driver.standMaxTreeSpeed = anim.standMax; driver.crouchMaxTreeSpeed = anim.crouchMax; driver.proneMaxTreeSpeed = anim.proneMax; }

            var holder = root.AddComponent<WeaponHolder>();
            holder.startPistol = AssetDatabase.LoadAssetAtPath<WeaponModel>(WeaponPrefabPath("M1911"));
            holder.motor = motor; holder.animDriver = driver; holder.sockets = sockets; holder.animator = animator;
            driver.weapons = holder;
            holder.startPrimary = AssetDatabase.LoadAssetAtPath<WeaponModel>(WeaponPrefabPath(bot ? "M16" : "AKM"));
            holder.startSecondary = bot ? null : AssetDatabase.LoadAssetAtPath<WeaponModel>(WeaponPrefabPath("M416"));
            holder.startKnife = AssetDatabase.LoadAssetAtPath<WeaponModel>(WeaponPrefabPath("Bicak"));
            holder.startGrenade = AssetDatabase.LoadAssetAtPath<WeaponModel>(WeaponPrefabPath("ElBombasi"));
            var vis = root.AddComponent<EquipmentVisuals>();
            vis.sockets = sockets;
            vis.helmetPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PropPrefabPath("Kask"));
            vis.helmetLevel = bot ? 0 : 1;
            SCGripBuilder.InstallOnCharacter(root, model, n);
            root.AddComponent<FirstPersonBodyHider>().animator = animator;
            var id = root.AddComponent<CharacterIdentity>();
            id.kind = n == "Askim" ? CharacterKind.Askim : CharacterKind.Erkek;
            id.displayName = bot ? "Düşman" : CharacterIdentity.DefaultName(id.kind);
            id.portrait = AssetDatabase.LoadAssetAtPath<Sprite>(SCPaths.UI + "/Portraits/" + n + ".png");
            if (player)
            {
                var pc = root.AddComponent<PlayerController>();
                pc.motor = motor; pc.animDriver = driver; pc.weapons = root.GetComponent<WeaponHolder>(); pc.ik = model.GetComponent<HumanoidIK>();
            }
            // Aşama 3: can, isabet kutuları, silah (oyuncu), envanter ve maç bileşenleri
            SCCombatSetup.InstallOnCharacter(root, player);
            if (player) SCPhase3Integration.InstallOnPlayer(root);
            if (player) SCPhase5Integration.InstallOnPlayer(root);
            if (player) SCPhase4Integration.InstallOnPlayer(root); else SCPhase4Integration.InstallOnCharacter(root);
            if (bot) SCPhase5Integration.InstallOnBot(root);
            SCLayers.SetLayerRecursive(root, layer);
            return Save(root, prefabPath);
        }

        public static void BuildDog()
        {
            var root = new GameObject("Kopek");
            var model = InstModel(SCPaths.Dog, root.transform);
            if (model == null) { Object.DestroyImmediate(root); return; }
            TuneLods(model, 0.25f, 0.08f, 0.01f);
            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.avatar = SCAvatarTools.LoadAvatar(SCPaths.ModelPath(SCPaths.Dog));
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.DogControllerPath);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            var cc = root.AddComponent<CharacterController>();
            cc.radius = 0.2f; cc.height = 0.6f; cc.center = new Vector3(0f, 0.32f, 0f); cc.stepOffset = 0.25f; cc.slopeLimit = 50f;
            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = 0.25f; agent.height = 0.6f; agent.speed = 4.8f; agent.angularSpeed = 400f; agent.acceleration = 18f;
            agent.stoppingDistance = 0.25f; agent.autoTraverseOffMeshLink = true; agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            var dog = root.AddComponent<DogCompanion>();
            dog.animator = animator;
            var audio = root.AddComponent<AudioSource>();
            audio.spatialBlend = 1f; audio.playOnAwake = false; audio.rolloffMode = AudioRolloffMode.Linear; audio.maxDistance = 40f;
            dog.audioSource = audio;
            var bark = AssetDatabase.LoadAssetAtPath<AudioClip>(SCPaths.Root + "/Audio/Kopek_Havlama.wav");
            if (bark != null) dog.barkClips = new[] { bark };
            var proc = root.AddComponent<DogProcedural>();
            proc.dog = dog; proc.model = model.transform;
            SCLayers.SetLayerRecursive(root, SCLayers.Get(SCLayers.Companion));
            Save(root, DogPrefabPath);
        }

        public static List<string> BuildAll(SCAnimatorBuilder.Result anim)
        {
            var log = new List<string>();
            Profile();
            BuildWeapons(); log.Add("Silah prefabları: " + string.Join(", ", SCPaths.Weapons));
            BuildProps(); log.Add("Prop prefabları: " + string.Join(", ", SCPaths.Props));
            SCCombatSetup.BuildGunStats(); log.Add("Silah değerleri: Data/Silahlar");
            log.Add(SCPhase3Integration.BuildItemAssets());
            log.Add(SCPhase4Integration.BuildAssets());
            foreach (var n in new[] { "Erkek", "Askim" }) BuildCharacter(n, true, anim);
            foreach (var n in SCPaths.Humans) BuildCharacter(n, false, anim);
            log.Add("Karakter prefabları: Oyuncu_Erkek, Oyuncu_Askim, Karakter_Erkek, Karakter_Askim");
            BuildDog(); log.Add("Köpek prefabı");
            if (BuildBot(anim) != null) log.Add("Bot prefabı: " + BotPrefabPath);
            AssetDatabase.SaveAssets();
            return log;
        }
    }
}
