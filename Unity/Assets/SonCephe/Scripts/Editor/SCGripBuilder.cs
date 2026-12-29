using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.Character;
using SonCephe.Weapons;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Silah tutuş sistemi kurucusu. Data/Tutus/tutus_unity.json içindeki hesaplanmış el bağlantılarını
    /// (Tools/Silah/tutus: her karakter × silah için bilek + 15 parmak, silah modelinin gerçek yüzeyine göre) Unity varlıklarına çevirir:
    ///  - silah türü başına WeaponGripProfile (8 profil),
    ///  - karakter başına CharacterGripMetrics (omuz cebi, göz, kol boyu, gövde ön yüzeyi),
    ///  - silah başına WeaponGripSet (parmak pozları) ve silah prefabı: model veriyle aynı uzaya oturtulur,
    ///    Kabza/NamluUcu/Dipcik/Tetik/Nisangah/Sarjor noktaları ve ElHedefleri/&lt;Karakter&gt;/SagEl·SolEl·SarjorEli hedefleri eklenir,
    ///  - karakter prefablarına HandGripPoser + WeaponAnimationEvents, kliplere Animation Event'ler.
    /// Menü: Son Cephe/Araçlar/Silah Tutuşlarını Kur.
    /// </summary>
    public static class SCGripBuilder
    {
        public const string Dir = SCPaths.Data + "/Tutus";
        public const string DataPath = Dir + "/tutus_unity.json";
        public const string ModelTablePath = Dir + "/silah_modelleri.json";
        public static readonly string[] Characters = { "Erkek", "Askim" };

        // ------------------------------------------------------------ veri (JsonUtility şeması)
        [Serializable] public class ElKaydi { public bool gecerli; public float[] p; public float[] r; public float[] x; public float[] d; }
        [Serializable] public class ElVeri { public string karakter; public string silah; public ElKaydi R; public ElKaydi L; public ElKaydi M; }
        [Serializable]
        public class SilahVeri
        {
            public string ad; public string tur; public string gorunenAd;
            public float[] namlu; public float[] kutuMin; public float[] kutuMax; public float[] dipcik; public float[] tetik; public float[] kovan; public float[] sarjorMin; public float[] sarjorMax;
            public float nisangahY;
            public bool dipcikVar; public bool tetikVar; public bool kovanVar; public bool sarjorVar;
        }
        [Serializable]
        public class KarakterVeri
        {
            public string ad;
            public float[] cep; public float[] goz;
            public float ustKol; public float onKol; public float omuz;
            public float onX0; public float onY0; public float onHucre;
            public int onSutun; public int onSatir;
            public float[] on; public float[] sagElKemik; public float[] solElKemik;
        }
        [Serializable] public class Veri { public SilahVeri[] silahlar; public KarakterVeri[] karakterler; public ElVeri[] eller; }
        [Serializable] public class ParcaVeri { public string nesne; public int ucgen; public string[] malzemeler; }
        [Serializable] public class ModelVeri { public string ad; public ParcaVeri[] parcalar; }
        [Serializable] public class ModelTablosu { public ModelVeri[] modeller; }

        static Veri s_Data;
        static ModelTablosu s_Models;

        public static bool Available => File.Exists(DataPath);

        public static Veri Load(bool reload = false)
        {
            if (s_Data != null && !reload) return s_Data;
            if (!File.Exists(DataPath)) return null;
            s_Data = JsonUtility.FromJson<Veri>(File.ReadAllText(DataPath));
            return s_Data;
        }

        static ModelVeri ModelTable(string weapon)
        {
            if (s_Models == null)
                s_Models = File.Exists(ModelTablePath) ? JsonUtility.FromJson<ModelTablosu>(File.ReadAllText(ModelTablePath)) : new ModelTablosu { modeller = new ModelVeri[0] };
            return s_Models.modeller.FirstOrDefault(m => m.ad == weapon);
        }

        public static string[] WeaponIds()
        {
            var v = Load();
            return v == null ? new string[0] : v.silahlar.Select(s => s.ad).ToArray();
        }

        static Vector3 V(float[] a, int o = 0) => a != null && a.Length >= o + 3 ? new Vector3(a[o], a[o + 1], a[o + 2]) : Vector3.zero;
        static Quaternion Q(float[] a, int o = 0) => a != null && a.Length >= o + 4 ? new Quaternion(a[o], a[o + 1], a[o + 2], a[o + 3]) : Quaternion.identity;

        static Quaternion[] Quats(float[] a)
        {
            if (a == null) return new Quaternion[0];
            var q = new Quaternion[a.Length / 4];
            for (int i = 0; i < q.Length; i++) q[i] = Q(a, i * 4);
            return q;
        }

        public static WeaponCategory Category(string tur)
        {
            switch (tur)
            {
                case "keskin": return WeaponCategory.Sniper;
                case "hafif": return WeaponCategory.SMG;
                case "pompali": return WeaponCategory.Shotgun;
                case "agir": return WeaponCategory.LMG;
                case "tabanca": return WeaponCategory.Pistol;
                case "bicak": return WeaponCategory.Knife;
                case "bomba": return WeaponCategory.Grenade;
                default: return WeaponCategory.AssaultRifle;
            }
        }

        // ------------------------------------------------------------ varlıklar
        public static string ProfilePath(GripType t) => Dir + "/Profil_" + t + ".asset";
        public static string MetricsPath(string character) => Dir + "/Olcu_" + character + ".asset";
        public static string GripSetPath(string weapon) => Dir + "/Kavrama_" + weapon + ".asset";

        static T LoadOrCreate<T>(string path, out bool created) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            created = a == null;
            if (created)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                a = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(a, path);
            }
            return a;
        }

        /// <summary>Tür profili. Var olan profilin değerlerine dokunmaz (elle ayar korunur); reset ile varsayılana döner.</summary>
        public static WeaponGripProfile Profile(GripType t, bool reset = false)
        {
            var p = LoadOrCreate<WeaponGripProfile>(ProfilePath(t), out bool created);
            if (created || reset) { p.ApplyDefaults(t); EditorUtility.SetDirty(p); }
            return p;
        }

        /// <summary>Karakter ölçüleri: ölçülmüş veridir, her kurulumda yeniden yazılır.</summary>
        public static CharacterGripMetrics Metrics(string character)
        {
            var v = Load();
            var k = v?.karakterler.FirstOrDefault(c => c.ad == character);
            if (k == null) return AssetDatabase.LoadAssetAtPath<CharacterGripMetrics>(MetricsPath(character));
            var m = LoadOrCreate<CharacterGripMetrics>(MetricsPath(character), out _);
            m.character = character;
            m.shoulderPocket = V(k.cep); m.eye = V(k.goz);
            m.upperArm = k.ustKol; m.foreArm = k.onKol; m.shoulderHalfWidth = k.omuz;
            m.frontX0 = k.onX0; m.frontY0 = k.onY0; m.frontCell = k.onHucre; m.frontCols = k.onSutun; m.frontRows = k.onSatir;
            m.front = k.on != null ? (float[])k.on.Clone() : new float[0];
            EditorUtility.SetDirty(m);
            return m;
        }

        static HandGrip ToGrip(ElKaydi e)
        {
            var g = new HandGrip();
            if (e == null || !e.gecerli) return g;
            g.valid = true; g.wrist = V(e.p); g.rotation = Q(e.r);
            g.fingers = Quats(e.x); g.indexOffTrigger = Quats(e.d);
            return g;
        }

        /// <summary>Silahın el bağlantıları: hesaplanmış veridir, her kurulumda yeniden yazılır.</summary>
        public static WeaponGripSet GripSet(string weapon)
        {
            var v = Load();
            if (v == null) return AssetDatabase.LoadAssetAtPath<WeaponGripSet>(GripSetPath(weapon));
            var set = LoadOrCreate<WeaponGripSet>(GripSetPath(weapon), out _);
            set.weaponId = weapon;
            var list = new List<CharacterGrip>();
            foreach (string c in Characters)
            {
                var e = v.eller.FirstOrDefault(x => x.silah == weapon && x.karakter == c);
                if (e == null) continue;
                list.Add(new CharacterGrip { character = c, right = ToGrip(e.R), left = ToGrip(e.L), magazine = ToGrip(e.M) });
            }
            set.characters = list.ToArray();
            EditorUtility.SetDirty(set);
            return set;
        }

        // ------------------------------------------------------------ silah prefabı
        static void AssignMaterials(GameObject model, string weapon)
        {
            ModelVeri mv = ModelTable(weapon);
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                ParcaVeri part = mv?.parcalar.FirstOrDefault(p => p.nesne == r.name);
                var mf = r.GetComponent<MeshFilter>();
                int n = Mathf.Max(r.sharedMaterials.Length, mf != null && mf.sharedMesh != null ? mf.sharedMesh.subMeshCount : 1);
                var mats = new Material[n];
                for (int i = 0; i < n; i++)
                {
                    string key = part != null && part.malzemeler != null && i < part.malzemeler.Length ? part.malzemeler[i] : weapon;
                    mats[i] = MaterialFor(key, weapon);
                }
                r.sharedMaterials = mats;
            }
        }

        static Material MaterialFor(string key, string weapon)
        {
            var m = SCMaterialBuilder.GetOrCreate(key);
            return m != null ? m : SCMaterialBuilder.GetOrCreate(weapon);
        }

        static bool ModelBounds(GameObject model, out Bounds b)
        {
            b = new Bounds(); bool any = false;
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name.EndsWith("_LOD1") || r.name.EndsWith("_LOD2")) continue;   // en ayrıntılı ağ ölçü alınır
                if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
            }
            return any;
        }

        static Transform FindPart(GameObject model, string contains)
        {
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
                if (t.name.IndexOf(contains, StringComparison.OrdinalIgnoreCase) >= 0 && !t.name.EndsWith("_LOD1") && !t.name.EndsWith("_LOD2")) return t;
            return null;
        }

        static void Target(Transform parent, string name, ElKaydi e)
        {
            if (e == null || !e.gecerli) return;
            Transform t = SCPrefabBuilder.Point(parent, name, V(e.p));
            t.localRotation = Q(e.r);
        }

        /// <summary>
        /// Silah prefabını kurar. Kök kabza noktasındadır (+Z namlu, +Y yukarı); model, tutuş verisinin hesaplandığı kutuya
        /// tek ölçekle oturtulur (X/Z ortalanır, Y tabandan), böylece el hedefleri modelin gerçek yüzeyine denk gelir.
        /// </summary>
        public static GameObject BuildWeaponPrefab(SilahVeri s, List<string> log)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(SCPaths.ModelPath(s.ad));
            if (fbx == null) { log.Add("EKSİK MODEL: " + SCPaths.ModelPath(s.ad)); return null; }
            Veri v = Load();
            var root = new GameObject(s.ad);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
            model.name = "Model";
            model.transform.localPosition = Vector3.zero;
            // dönüş sıfırlanmaz: tek kök düğümlü FBX'te (M1911) kök düğümün kendi dönüşü modelin yönüdür; silinirse model yan yatar
            AssignMaterials(model, s.ad);

            Vector3 kmin = V(s.kutuMin), kmax = V(s.kutuMax);
            if (ModelBounds(model, out Bounds b) && b.size.z > 1e-5f)
            {
                float sc = (kmax.z - kmin.z) / b.size.z;
                model.transform.localScale *= sc;
                model.transform.localPosition = new Vector3((kmin.x + kmax.x) * 0.5f - b.center.x * sc, kmin.y - b.min.y * sc, (kmin.z + kmax.z) * 0.5f - b.center.z * sc);
                float ex = b.size.x * sc / Mathf.Max(1e-4f, kmax.x - kmin.x), ey = b.size.y * sc / Mathf.Max(1e-4f, kmax.y - kmin.y);
                if (Mathf.Abs(ey - 1f) > 0.08f || Mathf.Abs(ex - 1f) > 0.15f)
                    log.Add($"UYARI {s.ad}: model kutusu tutuş verisiyle uyuşmuyor (x {ex:0.00}, y {ey:0.00}); modelin yönü ya da biçimi değişmiş olabilir.");
            }
            else log.Add("UYARI " + s.ad + ": modelde görünen ağ yok, ölçek ayarlanamadı.");
            SCPrefabBuilder.TuneLods(model, 0.08f, 0.03f, 0.008f);

            GripType type = WeaponGripProfile.FromCode(s.tur);
            var wm = root.AddComponent<WeaponModel>();
            wm.weaponId = s.ad;
            wm.displayName = string.IsNullOrEmpty(s.gorunenAd) ? s.ad : s.gorunenAd;
            wm.category = Category(s.tur);
            wm.pose = SCPrefabBuilder.PoseProfile(s.ad);
            wm.gripProfile = Profile(type);
            wm.grips = GripSet(s.ad);
            wm.icon = AssetDatabase.LoadAssetAtPath<Sprite>(SCPaths.UI + "/Icons/" + s.ad + ".png");
            wm.boundsMin = kmin; wm.boundsMax = kmax;
            wm.sightHeight = s.nisangahY;

            wm.grip = SCPrefabBuilder.Point(root.transform, "Kabza", Vector3.zero);
            wm.muzzle = SCPrefabBuilder.Point(root.transform, "NamluUcu", V(s.namlu));
            bool gun = type != GripType.Knife && type != GripType.Grenade;
            if (gun)
            {
                if (s.dipcikVar) wm.stock = SCPrefabBuilder.Point(root.transform, "Dipcik", V(s.dipcik));
                if (s.tetikVar) wm.trigger = SCPrefabBuilder.Point(root.transform, "Tetik", V(s.tetik));
                if (s.kovanVar) wm.ejection = SCPrefabBuilder.Point(root.transform, "KovanYuvasi", V(s.kovan));
                // eski tablo FBX orijini uzayındadır; model kutuya oturtulurken ölçeklenip kaydırıldı → aynı dönüşüm gez noktasına da uygulanır
                float sightZ = SCPaths.WeaponPointTable.TryGetValue(s.ad, out var old) ? old.sight.z * model.transform.localScale.z + model.transform.localPosition.z : 0f;
                wm.sight = SCPrefabBuilder.Point(root.transform, "Nisangah", new Vector3(0f, s.nisangahY, sightZ));
                if (s.sarjorVar)
                {
                    Vector3 a = V(s.sarjorMin), c = V(s.sarjorMax);
                    wm.magazine = SCPrefabBuilder.Point(root.transform, "Sarjor", new Vector3((a.x + c.x) * 0.5f, c.y, (a.z + c.z) * 0.5f));
                }
                Transform mag = FindPart(model, "Sarjor");
                if (mag != null) wm.magazineMesh = mag.gameObject;
                wm.pump = FindPart(model, "Pompa");
            }

            // karakter başına el hedefleri (Right Hand Target / Left Hand Target / şarjör eli)
            Transform targets = SCPrefabBuilder.Point(root.transform, "ElHedefleri", Vector3.zero);
            wm.handTargetRoot = targets;
            foreach (string c in Characters)
            {
                var e = v.eller.FirstOrDefault(x => x.silah == s.ad && x.karakter == c);
                if (e == null) { log.Add($"EKSİK TUTUŞ: {c} × {s.ad}"); continue; }
                Transform set = SCPrefabBuilder.Point(targets, c, Vector3.zero);
                Target(set, WeaponModel.TargetRight, e.R);
                Target(set, WeaponModel.TargetLeft, e.L);
                Target(set, WeaponModel.TargetMagazine, e.M);
                if (c == Characters[0] && e.L != null && e.L.gecerli) wm.foreGrip = SCPrefabBuilder.Point(root.transform, "OnTutamak", V(e.L.p));
            }

            // yerde dururken fizik için (eldeyken WeaponHolder kapatır)
            var col = root.AddComponent<BoxCollider>();
            col.center = (kmin + kmax) * 0.5f;
            col.size = Vector3.Max(kmax - kmin, Vector3.one * 0.03f);
            return SCPrefabBuilder.Save(root, SCPrefabBuilder.WeaponPrefabPath(s.ad));
        }

        // ------------------------------------------------------------ karakter
        /// <summary>Karakter prefabına tutuş bileşenlerini ekler (kök: WeaponHolder; model: Animator).</summary>
        public static void InstallOnCharacter(GameObject root, GameObject model, string character)
        {
            if (root == null || model == null || Array.IndexOf(Characters, character) < 0) return;
            var holder = root.GetComponent<WeaponHolder>();
            if (holder == null) return;
            holder.characterId = character;
            holder.metrics = Metrics(character);
            if (model.GetComponent<HandGripPoser>() == null) model.AddComponent<HandGripPoser>();
            if (model.GetComponent<WeaponAnimationEvents>() == null) model.AddComponent<WeaponAnimationEvents>();
        }

        /// <summary>Var olan karakter prefablarını günceller (tam kurulum yapılmadan tutuş sistemi eklenirken).</summary>
        public static int UpdateCharacterPrefabs(List<string> log)
        {
            int n = 0;
            foreach (string c in Characters)
                foreach (string prefix in new[] { "Oyuncu_", "Karakter_" })
                {
                    string path = SCPrefabBuilder.CharDir + "/" + prefix + c + ".prefab";
                    if (!File.Exists(path)) continue;
                    GameObject root = PrefabUtility.LoadPrefabContents(path);
                    try
                    {
                        var anim = root.GetComponentInChildren<Animator>(true);
                        if (anim == null || root.GetComponent<WeaponHolder>() == null) continue;
                        InstallOnCharacter(root, anim.gameObject, c);
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                        n++;
                    }
                    finally { PrefabUtility.UnloadPrefabContents(root); }
                }
            log.Add($"Karakter prefabları güncellendi: {n} (HandGripPoser, WeaponAnimationEvents, ölçüler)");
            return n;
        }

        // ------------------------------------------------------------ Animation Event'ler
        static AnimationEvent Ev(float normalizedTime, string function) =>
            new AnimationEvent { time = normalizedTime, functionName = function, messageOptions = SendMessageOptions.DontRequireReceiver };

        /// <summary>
        /// Klibe yazılacak olaylar (zaman 0..1, klibin normalize zamanı); yoksa null.
        /// Şarjör: çıkış/takılış kareleri. Tırmanma, yuvarlanma: iki el silahı bırakır (silah sırta gider), sonunda geri tutar.
        /// Bıçak ve bomba klipleri olay almaz: o sırada elde tüfek yoktur, eşya sağ ele bağlıdır.
        /// Eşya kullanma: yalnız sol el bırakır (sağ el silahta kalır).
        /// </summary>
        public static AnimationEvent[] EventsFor(string clip)
        {
            switch (clip)
            {
                case "Reload_Rifle":
                case "Pistol_Reload":
                    return new[] { Ev(0.18f, WeaponAnimationEvents.MagOut), Ev(0.75f, WeaponAnimationEvents.MagIn) };
                case "Climb_1m":
                case "Roll":
                    return new[] { Ev(0.02f, WeaponAnimationEvents.HandsOff), Ev(0.88f, WeaponAnimationEvents.HandsOn) };
                case "Pickup":
                case "Heal_Use":
                case "Loot_Open":
                case "Interact":
                    return new[] { Ev(0.05f, WeaponAnimationEvents.LeftOff), Ev(0.85f, WeaponAnimationEvents.LeftOn) };
                default:
                    return null;
            }
        }

        static bool SameEvents(AnimationEvent[] a, List<AnimationEvent> b)
        {
            if (a.Length != b.Count) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i].functionName != b[i].functionName || Mathf.Abs(a[i].time - b[i].time) > 1e-4f) return false;
            return true;
        }

        /// <summary>Klip içeren modellerin içe aktarma ayarlarına SC_ olaylarını yazar (başka olaylara dokunmaz).</summary>
        public static int ApplyClipEvents(List<string> log)
        {
            var paths = new List<string>();
            if (SCAnimLibrary.Exists) paths.Add(SCAnimLibrary.ModelPath);
            foreach (string n in SCPaths.AnimatedModels) if (SCPaths.IsHuman(n)) paths.Add(SCPaths.ModelPath(n));
            int clipsChanged = 0;
            foreach (string path in paths.Distinct())
            {
                if (!(AssetImporter.GetAtPath(path) is ModelImporter mi)) continue;
                ModelImporterClipAnimation[] clips = mi.clipAnimations;
                if (clips == null || clips.Length == 0) clips = mi.defaultClipAnimations;
                bool dirty = false;
                foreach (var c in clips)
                {
                    AnimationEvent[] want = EventsFor(c.name);
                    AnimationEvent[] cur = c.events ?? new AnimationEvent[0];
                    var next = cur.Where(e => e.functionName == null || !e.functionName.StartsWith("SC_")).ToList();
                    if (want != null) next.AddRange(want);
                    next = next.OrderBy(e => e.time).ToList();
                    if (SameEvents(cur.OrderBy(e => e.time).ToArray(), next)) continue;
                    c.events = next.ToArray();
                    dirty = true; clipsChanged++;
                }
                if (dirty) { mi.clipAnimations = clips; mi.SaveAndReimport(); }
            }
            log.Add($"Animation Event yazılan klip: {clipsChanged} (şarjör çıkar/tak, el bırak/tut)");
            return clipsChanged;
        }

        // ------------------------------------------------------------ hepsi
        /// <summary>Profiller, ölçüler, el bağlantıları ve bütün silah prefabları.</summary>
        public static List<string> BuildAll()
        {
            var log = new List<string>();
            Veri v = Load(true);
            s_Models = null;
            if (v == null) { log.Add("Tutuş verisi yok: " + DataPath + " (Tools/Silah/tutus/unity_aktar.py ile üretilir)"); return log; }
            foreach (GripType t in Enum.GetValues(typeof(GripType))) if (t != GripType.None) Profile(t);
            foreach (string c in Characters) Metrics(c);
            var built = new List<string>();
            foreach (SilahVeri s in v.silahlar)
                if (BuildWeaponPrefab(s, log) != null) built.Add(s.ad);
            AssetDatabase.SaveAssets();
            log.Add($"Tutuş sistemi: 8 tür profili, {Characters.Length} karakter ölçüsü, {built.Count} silah prefabı ({string.Join(", ", built)}), her silahta {Characters.Length} karakter için el hedefleri.");
            return log;
        }

        [MenuItem("Son Cephe/Araçlar/Silah Tutuşlarını Kur")]
        public static void BuildMenu()
        {
            var log = BuildAll();
            ApplyClipEvents(log);
            UpdateCharacterPrefabs(log);
            AssetDatabase.SaveAssets();
            string text = string.Join("\n", log);
            Debug.Log("[SonCephe] Silah tutuş sistemi:\n" + text);
            EditorUtility.DisplayDialog("Son Cephe – Silah Tutuşları", text, "Tamam");
        }

        [MenuItem("Son Cephe/Araçlar/Tutuş Profillerini Varsayılana Döndür")]
        public static void ResetProfilesMenu()
        {
            if (!EditorUtility.DisplayDialog("Son Cephe", "8 silah türü profilindeki elle yapılan ayarlar silinip varsayılan değerler yazılacak. Devam edilsin mi?", "Evet", "Vazgeç")) return;
            foreach (GripType t in Enum.GetValues(typeof(GripType))) if (t != GripType.None) Profile(t, true);
            AssetDatabase.SaveAssets();
        }
    }
}
