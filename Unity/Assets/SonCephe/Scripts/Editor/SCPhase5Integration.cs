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
    /// Aşama 5 (düşman botlar, füze saldırısı, gece-gündüz, hava durumu, el feneri) kurulumu.
    /// Bot prefabını SCPrefabBuilder.BuildBot kurar: aynı model, animasyon, hasar kutuları ve silahlar.
    /// </summary>
    public static class SCPhase5Integration
    {
        /// <summary>
        /// Botun yapay zekâ, silah ve ses bileşenleri. BotBrain ateş, şarjör ve bıçak için WeaponController ister; yan karakter
        /// prefabında yoktur. "GetComponent() ?? AddComponent()" bilerek kullanılmaz: Editor'de bulunamayan bileşen C# null'ı değildir,
        /// ekleme hiç çalışmaz ve ilk erişimde MissingComponentException atılır.
        /// </summary>
        public static void InstallOnBot(GameObject go)
        {
            GetOrAdd<AIMover>(go);
            var wc = GetOrAdd<SonCephe.Combat.WeaponController>(go);
            wc.stats = SCCombatSetup.BuildGunStats();
            var src = GetOrAdd<AudioSource>(go);
            src.playOnAwake = false; src.spatialBlend = 1f; src.minDistance = 3f; src.maxDistance = 400f; src.rolloffMode = AudioRolloffMode.Logarithmic;
            wc.audioSource = src;
            GetOrAdd<BotBrain>(go);
        }

        static T GetOrAdd<T>(GameObject go) where T : Component => go.TryGetComponent<T>(out var c) ? c : go.AddComponent<T>();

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

        /// <summary>Test sahnesi: öğle, sabit açık hava, 4 bot.</summary>
        public static void InstallInTestScene()
        {
            var dn = Root<DayNightCycle>("GeceGunduz");
            dn.hour = 12f; dn.dayLengthMinutes = 8f;
            var w = Root<WeatherSystem>("HavaDurumu");
            w.randomize = false; w.current = WeatherKind.Acik;
            var bots = Root<BotDirector>("DusmanBotlar");
            bots.botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.BotPrefabPath);
            bots.botCount = 4; bots.fallbackCenter = new Vector3(-25f, 0f, 35f); bots.fallbackRadius = 8f; bots.missileShare = 0f;
            Root<Phase5Hud>("Asama5HUD").bots = bots;
            EditorSceneManager.MarkSceneDirty(dn.gameObject.scene);
        }

        /// <summary>Harita: gün batımında başlar, 24 dakikalık gün, rastgele hava, 50 düşman bot.</summary>
        public static void InstallInMapScene(MapInfoAsset info)
        {
            var dn = Root<DayNightCycle>("GeceGunduz");
            dn.hour = 17.5f; dn.dayLengthMinutes = 24f;
            var w = Root<WeatherSystem>("HavaDurumu");
            w.randomize = true;
            var bots = Root<BotDirector>("DusmanBotlar");
            bots.botPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.BotPrefabPath);
            bots.mapInfo = info; bots.botCount = 50;
            Root<Phase5Hud>("Asama5HUD").bots = bots;
            EditorSceneManager.MarkSceneDirty(dn.gameObject.scene);
        }
    }
}
