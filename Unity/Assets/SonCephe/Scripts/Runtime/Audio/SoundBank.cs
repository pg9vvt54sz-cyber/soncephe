using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Audio
{
    /// <summary>
    /// Ses kütüphanesi: Resources/Ses altındaki kliplerini boş ses yuvalarına otomatik bağlar
    /// (silahlar, mermi çarpmaları, araçlar, nakliye uçağı, zombiler, köpek, kapılar, patlama) ve
    /// ortam seslerini (rüzgâr, yağmur, uzak çatışma) çalar. Sahneye elle bir şey eklemek gerekmez.
    /// Sesler bu projede sentezlenmiştir (kayıt değil); gerçek kayıtlarla değiştirmek için aynı adla dosyayı değiştirin.
    /// </summary>
    public class SoundBank : MonoBehaviour
    {
        public static AudioClip Get(string name) => Resources.Load<AudioClip>("Ses/" + name);
        static AudioClip[] Many(params string[] n) { var a = new AudioClip[n.Length]; for (int i = 0; i < n.Length; i++) a[i] = Get(n[i]); return a; }

        static SoundBank s_Instance;
        AudioSource m_Wind, m_Rain, m_War;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (s_Instance != null) return;
            var go = new GameObject("Sesler");
            DontDestroyOnLoad(go);
            s_Instance = go.AddComponent<SoundBank>();
        }

        void Awake()
        {
            m_Wind = Loop("ruzgar", 0.25f); m_Rain = Loop("yagmur", 0f); m_War = Loop("uzak_savas", 0.18f);
            SceneManager.sceneLoaded += OnSceneLoaded;
            AssignAll();
            StartCoroutine(Periodic());
        }

        // harita hücreleri eklemeli yüklenir: onlarda yalnızca yeni kapıların sesi bağlanır (bütün sahneyi taramak her hücrede takılma yapıyordu)
        static void OnSceneLoaded(Scene s, LoadSceneMode mode) { if (mode == LoadSceneMode.Additive) AssignDoors(); else AssignAll(); }

        static void AssignDoors()
        {
            var all = Map.MapDoor.All;
            for (int i = 0; i < all.Count; i++)
            {
                var d = all[i];
                if (d == null) continue;
                if (d.openClip == null) d.openClip = Get("kapi_ac");
                if (d.closeClip == null) d.closeClip = Get("kapi_ac");
            }
        }

        AudioSource Loop(string clip, float vol)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = Get(clip); a.loop = true; a.volume = vol; a.spatialBlend = 0f; a.playOnAwake = false;
            if (a.clip != null) a.Play();
            return a;
        }

        static void Quiet(AudioSource a)
        {
            if (a.clip == null) return;
            if (a.volume <= 0.001f) { if (a.isPlaying) a.Pause(); }
            else if (!a.isPlaying) a.Play();
        }

        IEnumerator Periodic()
        {
            var wait = new WaitForSeconds(2.5f); int tur = 0;
            while (true)
            {
                yield return wait;
                if (++tur % 4 == 0) AssignDynamic();
                var w = SonCephe.World.WeatherSystem.Instance;
                bool rain = w != null && (w.current == SonCephe.World.WeatherKind.Yagmur || w.current == SonCephe.World.WeatherKind.Firtina);
                bool storm = w != null && w.current == SonCephe.World.WeatherKind.Firtina;
                bool lobby = SceneManager.GetActiveScene().name == "Lobi";
                m_Rain.volume = Mathf.MoveTowards(m_Rain.volume, rain ? 0.35f : 0f, 0.1f);
                Quiet(m_Rain);   // yağmur yokken sessiz döngü çözülmesin
                m_Wind.volume = storm ? 0.45f : 0.22f;
                m_War.volume = lobby ? 0.12f : 0.18f;
            }
        }

        public static void AssignAll()
        {
            Throwables.ExplosionFx.DefaultClip = Get("patlama");
            foreach (var g in Resources.FindObjectsOfTypeAll<Combat.GunStats>())
            {
                if (g.fireSound == null) g.fireSound = Get(FireFor(g.weaponId));
                if (g.reloadSound == null) g.reloadSound = Get("sarjor_degistir");
                if (g.dryFireSound == null) g.dryFireSound = Get("bos_tetik");
            }
            var fx = Object.FindFirstObjectByType<Combat.CombatEffects>();
            if (fx != null)
            {
                if (Empty(fx.impactConcrete)) fx.impactConcrete = Many("carpma_beton");
                if (Empty(fx.impactWood)) fx.impactWood = Many("carpma_beton");
                if (Empty(fx.impactDirt)) fx.impactDirt = Many("adim_3");
                if (Empty(fx.impactMetal)) fx.impactMetal = Many("carpma_metal");
                if (Empty(fx.impactFlesh)) fx.impactFlesh = Many("carpma_et");
                if (Empty(fx.impactGlass)) fx.impactGlass = Many("carpma_metal");
                if (Empty(fx.impactWater)) fx.impactWater = Many("carpma_et");
            }
            foreach (var d in Object.FindObjectsByType<Map.MapDoor>(FindObjectsSortMode.None))
            { if (d.openClip == null) d.openClip = Get("kapi_ac"); if (d.closeClip == null) d.closeClip = Get("kapi_ac"); }
            foreach (var p in Object.FindObjectsByType<Drop.DropPlane>(FindObjectsSortMode.None))
                if (p.engineClip == null) p.engineClip = Get("ucak_motor");
            foreach (var dog in Object.FindObjectsByType<Dog.DogCompanion>(FindObjectsSortMode.None))
                if (Empty(dog.barkClips)) dog.barkClips = Many("kopek_havla_1", "kopek_havla_2");
            AssignDynamic();
        }

        /// <summary>Sonradan doğan araç ve zombiler: kendi kayıt listelerinden gezilir, sahne taranmaz (bombalar Assign ile kendisi bağlanır).</summary>
        static void AssignDynamic()
        {
            foreach (var v in Vehicles.Vehicle.All)
            {
                if (v == null) continue;
                if (v.engineClip == null) v.engineClip = Get(EngineFor(v.spec.kind));
                if (v.crashClip == null) v.crashClip = Get("carpma");
                if (v.explosionClip == null) v.explosionClip = Get("patlama");
                var vw = v.Weapon;
                if (vw == null) continue;
                if (vw.fireClip == null) vw.fireClip = Get("ates_makineli"); if (vw.rocketClip == null) vw.rocketClip = Get("fuze_islik");
            }
            foreach (var z in AI.ZombieAI.All)
                if (z != null && Empty(z.groans)) z.groans = Many("zombi_1", "zombi_2", "zombi_3");
        }

        /// <summary>Yeni oluşan bombanın sesi (sahne taramasını beklemeden).</summary>
        public static void Assign(Throwables.ThrowableProjectile t) { if (t.bounceClip == null) t.bounceClip = Get("bomba_sekme"); }

        static bool Empty(AudioClip[] a) => a == null || a.Length == 0 || a[0] == null;

        public static string FireFor(string id)
        {
            switch (id)
            {
                case Items.ItemIds.AKM: return "ates_akm";
                case Items.ItemIds.M416: return "ates_m416";
                case Items.ItemIds.M16: return "ates_m16";
                case Items.ItemIds.M1911: return "ates_tabanca";
                case Items.ItemIds.R870: return "ates_pompali";
                case Items.ItemIds.KSR29: return "ates_keskin";
                case Items.ItemIds.M60: return "ates_makineli";
                case Items.ItemIds.VZ61: return "ates_tabanca";
                default:
                    if (id != null && id.Contains("Tabanca")) return "ates_tabanca";
                    if (id != null && id.Contains("Pompali")) return "ates_pompali";
                    if (id != null && id.Contains("Keskin")) return "ates_keskin";
                    return "ates_m416";
            }
        }

        public static string EngineFor(Vehicles.VehicleKind k)
        {
            switch (k)
            {
                case Vehicles.VehicleKind.Truck: return "kamyon_motor";
                case Vehicles.VehicleKind.Armored: return "zirhli_motor";
                case Vehicles.VehicleKind.Helicopter: return "helikopter_motor";
                case Vehicles.VehicleKind.Airplane: return "ucak_motor";
                default: return "araba_motor";
            }
        }
    }
}
