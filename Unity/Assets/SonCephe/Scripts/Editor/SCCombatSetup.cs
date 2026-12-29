using System.IO;
using SonCephe.Combat;
using SonCephe.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 3 savaş kurulumu: silah istatistik varlıkları, efekt malzemeleri, karakterlere can/isabet kutusu/silah denetleyicisi.
    /// Prefab ve sahne kurucuları (SCPrefabBuilder, SCSceneBuilder, SCMapBuilder) bu yöntemleri çağırır.
    /// </summary>
    public static class SCCombatSetup
    {
        public const string StatsDir = "Assets/SonCephe/Data/Silahlar";
        public const string FxDir = "Assets/SonCephe/Materials/Efektler";

        static void EnsureDir(string d)
        {
            if (AssetDatabase.IsValidFolder(d)) return;
            Directory.CreateDirectory(d);
            AssetDatabase.ImportAsset(d);   // yalnız yeni klasör; bütün projeyi tarayan Refresh gerekmez
        }

        static T GetOrAdd<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            return c != null ? c : go.AddComponent<T>();
        }

        /// <summary>Silah istatistik varlıklarını oluşturur. Var olanların değerlerine dokunmaz (elle ayar korunur).</summary>
        public static GunStats[] BuildGunStats()
        {
            EnsureDir(StatsDir);
            var list = new GunStats[GunStats.DefaultIds.Length];
            for (int i = 0; i < GunStats.DefaultIds.Length; i++)
            {
                string id = GunStats.DefaultIds[i];
                string p = $"{StatsDir}/Silah_{id}.asset";
                var s = AssetDatabase.LoadAssetAtPath<GunStats>(p);
                if (s == null)
                {
                    s = GunStats.CreateDefault(id);
                    AssetDatabase.CreateAsset(s, p);
                }
                list[i] = s;
            }
            AssetDatabase.SaveAssets();
            return list;
        }

        /// <summary>
        /// Karaktere savaş bileşenlerini ekler: CharacterHealth, HitboxRig ve (oyuncuysa) WeaponController + ses kaynağı.
        /// Prefab içeriği (PrefabUtility.LoadPrefabContents) veya sahne nesnesi üzerinde çalışır; kaydetmek çağıranın işidir.
        /// </summary>
        public static void InstallOnCharacter(GameObject root, bool isPlayer)
        {
            if (root == null) return;
            GetOrAdd<CharacterHealth>(root);
            var rig = GetOrAdd<HitboxRig>(root);
            if (rig.animator == null) rig.animator = root.GetComponentInChildren<Animator>();
            if (!isPlayer) return;
            var wc = GetOrAdd<WeaponController>(root);
            wc.stats = BuildGunStats();
            var src = GetOrAdd<AudioSource>(root);
            src.playOnAwake = false;
            src.spatialBlend = 0.85f;
            src.minDistance = 3f;
            src.maxDistance = 400f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            wc.audioSource = src;
            var pc = root.GetComponent<PlayerController>();
            if (pc != null) pc.weaponController = wc;
        }

        /// <summary>Efekt malzemelerini (PNG doku + URP parçacık malzemesi) oluşturur; mobil derlemeye shader'ları dahil eder.</summary>
        public static void BuildEffectMaterials(out Material tracer, out Material particle, out Material decal)
        {
            EnsureDir(FxDir);
            Texture2D Tex(string name, bool hole)
            {
                string p = $"{FxDir}/{name}.png";
                if (!File.Exists(p))
                {
                    var t = CombatEffects.SoftDot(hole);
                    File.WriteAllBytes(p, t.EncodeToPNG());
                    Object.DestroyImmediate(t);
                    AssetDatabase.ImportAsset(p);
                    var ti = (TextureImporter)AssetImporter.GetAtPath(p);
                    ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.mipmapEnabled = true;
                    ti.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            Material Mat(string name, Texture2D tex, bool additive)
            {
                string p = $"{FxDir}/{name}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(p);
                if (m != null) return m;
                m = CombatEffects.MakeMat(tex, additive, Color.white);
                m.name = name;
                AssetDatabase.CreateAsset(m, p);
                return m;
            }
            var dot = Tex("Efekt_Nokta", false);
            var hole = Tex("Efekt_MermiDeligi", true);
            tracer = Mat("M_Efekt_MermiIzi", dot, true);
            particle = Mat("M_Efekt_Parcacik", dot, false);
            decal = Mat("M_Efekt_MermiDeligi", hole, false);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Etkin sahneye malzemeleri atanmış "SavasEfektleri" nesnesini ekler (zaten varsa günceller).</summary>
        public static CombatEffects InstallEffectsInScene()
        {
            CombatEffects fx = null;
            foreach (var r in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                fx = r.GetComponentInChildren<CombatEffects>(true);
                if (fx != null) break;
            }
            if (fx == null) fx = new GameObject("SavasEfektleri").AddComponent<CombatEffects>();
            BuildEffectMaterials(out var t, out var p, out var d);
            fx.tracerMaterial = t; fx.particleMaterial = p; fx.decalMaterial = d;
            EditorUtility.SetDirty(fx);
            return fx;
        }

        [MenuItem("Son Cephe/Savaş/Silah İstatistiklerini ve Efekt Malzemelerini Oluştur", priority = 60)]
        public static void BuildAssetsMenu()
        {
            var s = BuildGunStats();
            BuildEffectMaterials(out _, out _, out _);
            Debug.Log($"[Savaş] {s.Length} silah istatistiği ({StatsDir}) ve efekt malzemeleri ({FxDir}) hazır.");
        }

        [MenuItem("Son Cephe/Savaş/Seçili Karaktere Savaş Bileşenlerini Ekle", priority = 61)]
        public static void InstallOnSelectionMenu()
        {
            foreach (var go in Selection.gameObjects)
            {
                Undo.RegisterFullObjectHierarchyUndo(go, "Savaş bileşenleri");
                InstallOnCharacter(go, go.GetComponent<PlayerController>() != null);
                EditorUtility.SetDirty(go);
            }
        }
    }
}
