using SonCephe.AI;
using SonCephe.Map;
using SonCephe.UI.Hud;
using SonCephe.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 5 (terörist botlar, zombiler, füze saldırısı, gece-gündüz, hava durumu, el feneri) kurulumu.
    /// Bot ve zombi prefabları mevcut karakter prefablarının varyantıdır: aynı model, animasyon, hasar kutuları ve silahlar.
    /// </summary>
    public static class SCPhase5Integration
    {
        public const string BotPrefab = SCPrefabBuilder.CharDir + "/Bot_Tererist.prefab";
        public const string ZombiePrefab = SCPrefabBuilder.CharDir + "/Zombi_Gece.prefab";

        public static string BuildAssets()
        {
            bool a = MakeVariant(SCPrefabBuilder.CharPrefabPath("Tererist"), BotPrefab, go =>
            {
                go.AddComponent<AIMover>();
                // BotBrain ateş, şarjör ve bıçak için WeaponController ister; Karakter_* prefabında yoktur (yalnız oyuncuya eklenir)
                var wc = go.GetComponent<SonCephe.Combat.WeaponController>();
                if (wc == null) wc = go.AddComponent<SonCephe.Combat.WeaponController>();
                wc.stats = SCCombatSetup.BuildGunStats();
                var src = go.GetComponent<AudioSource>();
                if (src == null) src = go.AddComponent<AudioSource>();
                src.playOnAwake = false; src.spatialBlend = 1f; src.minDistance = 3f; src.maxDistance = 400f; src.rolloffMode = AudioRolloffMode.Logarithmic;
                wc.audioSource = src;
                go.AddComponent<BotBrain>();
            });
            bool b = MakeVariant(SCPrefabBuilder.CharPrefabPath("Zombi"), ZombiePrefab, go =>
            {
                go.AddComponent<AIMover>();
                var z = go.AddComponent<ZombieAI>();
                var src = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();
                src.spatialBlend = 1f; src.playOnAwake = false; src.maxDistance = 35f; src.rolloffMode = AudioRolloffMode.Linear;
                z.voice = src;
            });
            return "Yapay zekâ prefabları: " + (a ? "Bot_Tererist " : "") + (b ? "Zombi_Gece" : "");
        }

        static bool MakeVariant(string src, string dst, System.Action<GameObject> setup)
        {
            var baseP = AssetDatabase.LoadAssetAtPath<GameObject>(src);
            if (baseP == null) { Debug.LogWarning("[SonCephe] Temel prefab yok: " + src); return false; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(baseP);
            inst.name = System.IO.Path.GetFileNameWithoutExtension(dst);
            setup(inst);
            PrefabUtility.SaveAsPrefabAsset(inst, dst);
            Object.DestroyImmediate(inst);
            return true;
        }

        public static void InstallOnPlayer(GameObject player)
        {
            if (player != null && player.GetComponent<Flashlight>() == null) player.AddComponent<Flashlight>();
        }

        static T Root<T>(string name) where T : Component
        {
            var existing = Object.FindFirstObjectByType<T>();
            if (existing != null) return existing;
            return new GameObject(name).AddComponent<T>();
        }

        /// <summary>Test sahnesi: öğle, sabit açık hava, 4 bot ve az sayıda zombi (gece olunca).</summary>
        public static void InstallInTestScene()
        {
            var dn = Root<DayNightCycle>("GeceGunduz");
            dn.hour = 12f; dn.dayLengthMinutes = 8f;
            var w = Root<WeatherSystem>("HavaDurumu");
            w.randomize = false; w.current = WeatherKind.Acik;
            var bots = Root<BotDirector>("Teroristler");
            bots.botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BotPrefab);
            bots.botCount = 4; bots.fallbackCenter = new Vector3(-25f, 0f, 35f); bots.fallbackRadius = 8f; bots.missileShare = 0f;
            var zs = Root<ZombieSpawner>("Zombiler");
            zs.zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ZombiePrefab);
            zs.maxNight = 10; zs.maxDay = 0; zs.fallbackCenter = new Vector3(40f, 0f, 40f); zs.minPlayerDistance = 15f;
            Root<Phase5Hud>("Asama5HUD").bots = bots;
            EditorSceneManager.MarkSceneDirty(dn.gameObject.scene);
        }

        /// <summary>Harita: gün batımında başlar, 24 dakikalık gün, rastgele hava, 50 terörist, gece zombi sürüleri.</summary>
        public static void InstallInMapScene(MapInfoAsset info)
        {
            var dn = Root<DayNightCycle>("GeceGunduz");
            dn.hour = 17.5f; dn.dayLengthMinutes = 24f;
            var w = Root<WeatherSystem>("HavaDurumu");
            w.randomize = true;
            var bots = Root<BotDirector>("Teroristler");
            bots.botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BotPrefab);
            bots.mapInfo = info; bots.botCount = 50;
            var zs = Root<ZombieSpawner>("Zombiler");
            zs.zombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ZombiePrefab);
            zs.mapInfo = info;
            Root<Phase5Hud>("Asama5HUD").bots = bots;
            EditorSceneManager.MarkSceneDirty(dn.gameObject.scene);
        }
    }
}
