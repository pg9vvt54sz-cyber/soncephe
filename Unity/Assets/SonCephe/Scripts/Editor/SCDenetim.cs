using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Combat;
using SonCephe.UI.Lobby;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Derlemeden önceki kapsamlı denetim. Projeyi DEĞİŞTİRMEZ; bulduğu her sorunu "dosya → nesne: neden" biçiminde yazar.
    /// Sorun: paket bozuk çıkar, derleme durur. Uyarı: rapora yazılır, derlemeyi durdurmaz.
    /// Onarım SCBulut.Hazirla'dadır: denetim sorun bulursa üretilmiş dosyalar bir kez baştan kurulur ve yeniden denetlenir.
    /// Menü: Son Cephe/Denetim/Projeyi Denetle
    /// </summary>
    public static class SCDenetim
    {
        public sealed class Sonuc
        {
            public readonly List<string> sorun = new List<string>();
            public readonly List<string> uyari = new List<string>();
            public int betik, prefab, malzeme, doku, model, sahne;
            public bool Temiz => sorun.Count == 0;

            internal void S(string dosya, string nesne, string neden) => Ekle(sorun, dosya, nesne, neden);
            internal void U(string dosya, string nesne, string neden) => Ekle(uyari, dosya, nesne, neden);
            static void Ekle(List<string> l, string dosya, string nesne, string neden)
            {
                string s = dosya + (string.IsNullOrEmpty(nesne) ? "" : " → " + nesne) + ": " + neden;
                if (!l.Contains(s)) l.Add(s);
            }

            public override string ToString()
            {
                var b = new StringBuilder();
                b.AppendLine($"DENETİM: {betik} betik, {prefab} prefab, {malzeme} malzeme, {doku} doku, {model} model, {sahne} sahne → {sorun.Count} sorun, {uyari.Count} uyarı");
                foreach (var s in sorun) b.AppendLine("  ✘ " + s);
                foreach (var s in uyari) b.AppendLine("  • " + s);
                return b.ToString();
            }
        }

        [MenuItem("Son Cephe/Denetim/Projeyi Denetle", priority = 30)]
        static void Menu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string acik = SceneManager.GetActiveScene().path;
            var r = Calistir();
            if (!string.IsNullOrEmpty(acik)) EditorSceneManager.OpenScene(acik);
            if (r.Temiz) Debug.Log("[SonCephe] " + r); else Debug.LogError("[SonCephe] " + r);
            EditorUtility.DisplayDialog("Son Cephe – Denetim", r.Temiz ? "Sorun yok (" + r.uyari.Count + " uyarı, ayrıntı Console'da)." : r.sorun.Count + " sorun bulundu, ayrıntı Console'da.", "Tamam");
        }

        /// <summary>Bütün denetimler. Sahneleri sırayla açar; açık sahnede kaydedilmemiş değişiklik varsa önce kaydedilmelidir.</summary>
        public static Sonuc Calistir()
        {
            var r = new Sonuc();
            Ayarlar(r);
            Betikler(r);
            Dokular(r);
            Modeller(r);
            Malzemeler(r);
            Prefablar(r);
            Karakterler(r);
            Sahneler(r);
            EditorUtility.UnloadUnusedAssetsImmediate();
            var web = new List<string>();
            SCWebKurulum.Denetle(web);
            foreach (var x in web) r.sorun.Add(x);
            EditorUtility.UnloadUnusedAssetsImmediate();
            return r;
        }

        static IEnumerable<string> Yollar(string filtre) =>
            AssetDatabase.FindAssets(filtre, new[] { SCPaths.Root }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p, StringComparer.Ordinal);

        // ------------------------------------------------------------ proje ayarları
        static void Ayarlar(Sonuc r)
        {
            const string PS = "ProjectSettings";
            if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset)) r.S(PS + "/GraphicsSettings.asset", null, "URP varlığı atanmamış");
            foreach (var s in new[] { "Universal Render Pipeline/Lit", "Universal Render Pipeline/Unlit", "Universal Render Pipeline/Particles/Unlit" })
                if (Shader.Find(s) == null) r.S(PS + "/GraphicsSettings.asset", s, "gölgelendirici bulunamadı (URP paketi eksik)");
            foreach (var ad in Core.SCLayers.All) if (LayerMask.NameToLayer(ad) < 0) r.S(PS + "/TagManager.asset", ad, "katman yok");
            foreach (var h in new[] { UnityEditor.Build.NamedBuildTarget.Android, UnityEditor.Build.NamedBuildTarget.iOS })
            {
                if (PlayerSettings.GetApplicationIdentifier(h) == "com.soncephe.oyun") r.S(PS + "/ProjectSettings.asset", h.TargetName, "paket kimliği yayındaki uygulamayla aynı");
                if (PlayerSettings.GetScriptingBackend(h) != ScriptingImplementation.IL2CPP) r.S(PS + "/ProjectSettings.asset", h.TargetName, "IL2CPP değil");
            }
            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64) r.S(PS + "/ProjectSettings.asset", "Android", "hedef mimari ARM64 değil");
            if (!PlayerSettings.GetGraphicsAPIs(BuildTarget.Android).Contains(GraphicsDeviceType.Vulkan)) r.S(PS + "/ProjectSettings.asset", "Android", "Vulkan listede yok");
            if (!PlayerSettings.GetGraphicsAPIs(BuildTarget.iOS).Contains(GraphicsDeviceType.Metal)) r.S(PS + "/ProjectSettings.asset", "iOS", "Metal listede yok");

            if (PlayerSettings.stripUnusedMeshComponents) r.S(PS + "/ProjectSettings.asset", null, "Optimize Mesh Data açık: malzemesi oyunda değişen silah ve araçların desen verisi atılır");
            // içerik paketlerinde sahne yoktur: Automatic'te sis varyantları paketten atılır
            var gs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath(PS + "/GraphicsSettings.asset")[0]); var sis = gs.FindProperty("m_FogStripping"); var dogrusal = gs.FindProperty("m_FogKeepLinear");
            if (sis == null || dogrusal == null || sis.intValue != 1 || !dogrusal.boolValue) r.S(PS + "/GraphicsSettings.asset", null, "sis varyantları Custom + Linear değil: haritada sis görünmez");

            const string BS = PS + "/EditorBuildSettings.asset";
            var sahneler = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (sahneler.Length < 2) r.S(BS, null, "derleme listesinde " + sahneler.Length + " sahne var, en az 2 olmalı");
            if (sahneler.Length > 0 && sahneler[0].path != OyunSahneKurulumu.IlkSahne) r.S(BS, sahneler[0].path, "ilk sahne " + OyunSahneKurulumu.IlkSahne + " değil");
            foreach (var s in sahneler) if (!File.Exists(s.path)) r.S(BS, s.path, "listedeki sahne dosyası yok");
        }

        // ------------------------------------------------------------ betikler
        /// <summary>
        /// Prefab ya da sahneye konan her sınıf kendi adını taşıyan dosyada olmalıdır; yoksa Unity betiği bağlayamaz ve
        /// kaydedilen prefabda "Missing Script" kalır.
        /// </summary>
        static void Betikler(Sonuc r)
        {
            var bagli = new HashSet<Type>();
            foreach (var y in Yollar("t:MonoScript"))
            {
                r.betik++;
                var t = AssetDatabase.LoadAssetAtPath<MonoScript>(y)?.GetClass();
                if (t != null) bagli.Add(t);
            }
            var turler = TypeCache.GetTypesDerivedFrom<MonoBehaviour>().Concat(TypeCache.GetTypesDerivedFrom<ScriptableObject>());
            foreach (var t in turler)
            {
                if (t.IsAbstract || t.IsGenericTypeDefinition || t.Assembly.GetName().Name != "SonCephe.Runtime") continue;
                if (!bagli.Contains(t)) r.S(SCPaths.Root + "/Scripts/Runtime", t.FullName, "sınıf kendi adını taşıyan dosyada değil (" + t.Name + ".cs olmalı)");
            }
        }

        // ------------------------------------------------------------ dokular ve modeller
        static void Dokular(Sonuc r)
        {
            foreach (var y in Yollar("t:Texture2D t:Cubemap"))
            {
                if (!(AssetImporter.GetAtPath(y) is TextureImporter ti)) continue;
                r.doku++;
                if (ti.textureShape != TextureImporterShape.Texture2D) r.S(y, null, "küp doku olarak içe aktarılmış, 2B olmalı");
                bool normal = Path.GetFileNameWithoutExtension(y).EndsWith("_Normal", StringComparison.Ordinal);
                if (normal && ti.textureType != TextureImporterType.NormalMap) r.S(y, null, "normal haritası \"Normal map\" türünde değil (" + ti.textureType + ")");
                if (!normal && ti.textureType == TextureImporterType.NormalMap) r.S(y, null, "renk dokusu normal haritası olarak içe aktarılmış");
            }
        }

        static void Modeller(Sonuc r)
        {
            foreach (var y in Yollar("t:Model"))
            {
                r.model++;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(y);
                if (go == null) { r.S(y, null, "model içe aktarılamadı"); continue; }
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(y))
                    if (o is Material m) DokuBoyutu(r, y, m);
            }
            foreach (var n in SCPaths.Humans.Concat(new[] { SCPaths.Dog }).Concat(SCPaths.Weapons).Concat(SCPaths.Props))
                if (AssetDatabase.LoadAssetAtPath<GameObject>(SCPaths.ModelPath(n)) == null) r.S(SCPaths.ModelPath(n), null, "model yok");
            foreach (var n in SCPaths.Humans)
            {
                var a = SCAvatarTools.LoadAvatar(SCPaths.ModelPath(n));
                if (a == null || !a.isValid || !a.isHuman) r.S(SCPaths.ModelPath(n), "Avatar", "Humanoid avatar geçersiz");
            }
            foreach (var y in SCAnimLibrary.ModelPaths)
                if (File.Exists(y) && SCAnimatorBuilder.LoadClips(y).Count == 0) r.S(y, null, "animasyon dosyasından hiç klip gelmedi");
        }

        // ------------------------------------------------------------ malzemeler
        static bool KotuGolgelendirici(Shader s) => s == null || s.name == "Hidden/InternalErrorShader" || s.name == "Standard" || s.name == "Standard (Specular setup)" || s.name.StartsWith("Legacy Shaders/", StringComparison.Ordinal);

        static void DokuBoyutu(Sonuc r, string yol, Material m)
        {
            if (m.shader == null) return;
            for (int i = 0; i < m.shader.GetPropertyCount(); i++)
            {
                if (m.shader.GetPropertyType(i) != ShaderPropertyType.Texture) continue;
                string ad = m.shader.GetPropertyName(i);
                var t = m.GetTexture(ad);
                var beklenen = m.shader.GetPropertyTextureDimension(i);
                if (t != null && beklenen != TextureDimension.Any && beklenen != TextureDimension.Unknown && t.dimension != beklenen)
                    r.S(yol, m.name + "." + ad, "doku türü uyuşmuyor: " + t.name + " " + t.dimension + ", beklenen " + beklenen);
            }
        }

        static void Malzemeler(Sonuc r)
        {
            foreach (var y in Yollar("t:Material"))
            {
                if (!y.EndsWith(".mat", StringComparison.OrdinalIgnoreCase)) continue;
                r.malzeme++;
                var m = AssetDatabase.LoadAssetAtPath<Material>(y);
                if (m == null) { r.S(y, null, "malzeme açılamadı"); continue; }
                if (KotuGolgelendirici(m.shader)) { r.S(y, m.shader != null ? m.shader.name : null, "gölgelendirici eksik ya da URP ile uyumsuz (pembe görünür)"); continue; }
                DokuBoyutu(r, y, m);
            }
            // kaynak kaplaması olan her model malzemesinde o kaplama bağlı olmalı: bağlanamayan doku sessizce düz renge dönüşür
            var sart = new HashSet<string>(SCPaths.Humans.Concat(new[] { SCPaths.Dog }).Concat(SCPaths.Weapons).Concat(SCPaths.Props));
            // çok malzemeli silahların kaplama klasörleri (KSR29_celik, R870_ahsap, …) malzeme adıyla aynıdır
            foreach (var n in sart.Concat(Directory.GetDirectories(SCPaths.Textures).Select(Path.GetFileName)).Distinct().OrderBy(x => x, StringComparer.Ordinal))
            {
                string y = SCPaths.MaterialPath(n), d = SCPaths.Textures + "/" + n + "/" + n;
                var m = AssetDatabase.LoadAssetAtPath<Material>(y);
                if (m == null)
                {
                    if (sart.Contains(n)) r.S(y, null, "malzeme yok"); else r.U(y, null, "kaplamaları var ama malzemesi üretilmemiş");
                    continue;
                }
                Kaplama(r, y, m, "_BaseMap", d + "_BaseColor.jpg");
                Kaplama(r, y, m, "_BumpMap", d + "_Normal.jpg");
                Kaplama(r, y, m, "_MetallicGlossMap", d + "_MetallicSmoothness.png");
            }
        }

        static void Kaplama(Sonuc r, string yol, Material m, string ozellik, string kaynak)
        {
            if (File.Exists(kaynak) && (!m.HasProperty(ozellik) || m.GetTexture(ozellik) == null)) r.S(yol, ozellik, "kaplama bağlı değil: " + kaynak);
        }

        // ------------------------------------------------------------ prefablar
        static void Prefablar(Sonuc r)
        {
            foreach (var y in Yollar("t:Prefab"))
            {
                if (!y.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                r.prefab++;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(y);
                if (go == null) { r.S(y, null, "prefab açılamadı"); continue; }
                NesneDenetle(r, y, go);
            }
        }

        static string Ad(Transform t, Transform kok) => t == kok ? t.name : AnimationUtility.CalculateTransformPath(t, kok);

        /// <summary>Bir prefabın ya da sahne kökünün bütün bileşenleri. yol yalnız rapora yazılır.</summary>
        public static void NesneDenetle(Sonuc r, string yol, GameObject kok)
        {
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                var go = t.gameObject;
                string ad = Ad(t, kok.transform);
                if (PrefabUtility.IsPrefabAssetMissing(go)) r.S(yol, ad, "bağlı olduğu prefab ya da model dosyası yok");
                var sayi = new Dictionary<Type, int>();
                foreach (var c in go.GetComponents<Component>())
                {
                    if (c == null) { r.S(yol, ad, "eksik betik (Missing Script)"); continue; }
                    var tur = c.GetType();
                    sayi[tur] = sayi.TryGetValue(tur, out int n) ? n + 1 : 1;
                    Bilesen(r, yol, ad, c);
                }
                foreach (var kv in sayi)
                    if (kv.Value > 1 && typeof(MonoBehaviour).IsAssignableFrom(kv.Key)) r.U(yol, ad, kv.Key.Name + " bileşeni " + kv.Value + " kez eklenmiş");
            }
        }

        static void Bilesen(Sonuc r, string yol, string ad, Component c)
        {
            switch (c)
            {
                case ParticleSystemRenderer _: case LineRenderer _: case TrailRenderer _: return;   // malzemesi çalışırken atanabilir
                case Renderer rd:
                    if (rd.sharedMaterials.Length == 0) r.U(yol, ad, "çizicide malzeme yok");
                    foreach (var m in rd.sharedMaterials) if (m == null || KotuGolgelendirici(m.shader)) { r.S(yol, ad, "malzeme eksik ya da URP ile uyumsuz" + (m != null ? ": " + m.name : "")); break; }
                    if (rd is SkinnedMeshRenderer sk && sk.sharedMesh == null) r.S(yol, ad, "SkinnedMeshRenderer ağı yok");
                    return;
                case MeshFilter mf: if (mf.sharedMesh == null) r.U(yol, ad, "MeshFilter ağı yok (çalışırken atanmıyorsa görünmez)"); return;
                case MeshCollider mc:
                    if (mc.sharedMesh == null) r.S(yol, ad, "MeshCollider ağı yok");
                    var rb = mc.GetComponentInParent<Rigidbody>(true);
                    if (!mc.convex && rb != null && !rb.isKinematic) r.S(yol, ad, "hareketli Rigidbody altında dışbükey olmayan MeshCollider");
                    return;
                case BoxCollider b: if (b.size.x <= 0f || b.size.y <= 0f || b.size.z <= 0f) r.S(yol, ad, "BoxCollider boyutu geçersiz: " + b.size); return;
                case Animator an:
                    if (an.runtimeAnimatorController == null) r.S(yol, ad, "Animator denetleyicisi yok");
                    else if (an.runtimeAnimatorController is AnimatorController ac) Denetleyici(r, ac);
                    if (an.avatar == null || !an.avatar.isValid)
                    {
                        // insansı klipler avatarsız oynamaz; genel (Generic) iskelet kemik yollarıyla da oynar
                        if (an.TryGetComponent<Character.HumanoidIK>(out _)) r.S(yol, ad, "Animator avatarı eksik ya da geçersiz"); else r.U(yol, ad, "Animator avatarı yok");
                    }
                    return;
                case MonoBehaviour mb: Betik(r, yol, ad, mb); return;
            }
        }

        static void Betik(Sonuc r, string yol, string ad, MonoBehaviour mb)
        {
            foreach (RequireComponent q in mb.GetType().GetCustomAttributes(typeof(RequireComponent), true))
                foreach (var t in new[] { q.m_Type0, q.m_Type1, q.m_Type2 })
                    if (t != null && !mb.TryGetComponent(t, out _)) r.S(yol, ad, mb.GetType().Name + " için gereken " + t.Name + " yok");
            if (mb is WeaponController w)
            {
                if (w.audioSource == null) r.S(yol, ad, "WeaponController.audioSource bağlı değil");
                if (w.stats == null) r.S(yol, ad, "WeaponController.stats bağlı değil");
            }
        }

        static void Denetleyici(Sonuc r, AnimatorController ac)
        {
            string yol = AssetDatabase.GetAssetPath(ac);
            if (ac.layers.Length == 0) { r.S(yol, null, "Animator denetleyicisinde katman yok"); return; }
            foreach (var k in ac.layers)
            {
                if (k.stateMachine == null) { r.S(yol, k.name, "katmanın durum makinesi yok"); continue; }
                if (k.syncedLayerIndex < 0 && k.stateMachine.states.Length > 0 && k.stateMachine.defaultState == null) r.S(yol, k.name, "varsayılan durum yok");
            }
            foreach (var s in ac.layers[0].stateMachine != null ? ac.layers[0].stateMachine.states : new ChildAnimatorState[0])
            {
                if (s.state.motion == null) r.U(yol, s.state.name, "durumun animasyonu yok");
                else if (s.state.motion is BlendTree bt && bt.children.Length == 0) r.S(yol, s.state.name, "karışım ağacı boş");
            }
        }

        // ------------------------------------------------------------ karakterler ve üretilmesi şart olan prefablar
        static void Gerekli(Sonuc r, string yol, params Type[] bilesenler)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (go == null) { r.S(yol, null, "prefab üretilmemiş"); return; }
            foreach (var t in bilesenler) if (go.GetComponentInChildren(t, true) == null) r.S(yol, go.name, t.Name + " bileşeni yok");
        }

        static void Karakterler(Sonuc r)
        {
            var ortak = new[] { typeof(Animator), typeof(CharacterController), typeof(Character.CharacterMotor), typeof(Character.CharacterAnimatorDriver), typeof(CharacterHealth), typeof(HitboxRig) };
            foreach (var n in SCPaths.Humans)
            {
                Gerekli(r, SCPrefabBuilder.PlayerPrefabPath(n), ortak.Concat(new[] { typeof(Player.PlayerController), typeof(WeaponController), typeof(AudioSource), typeof(Items.Inventory), typeof(Match.MatchParticipant) }).ToArray());
                Gerekli(r, SCPrefabBuilder.CharPrefabPath(n), ortak);
            }
            Gerekli(r, SCPrefabBuilder.BotPrefabPath, ortak.Concat(new[] { typeof(AI.AIMover), typeof(AI.BotBrain), typeof(WeaponController), typeof(AudioSource) }).ToArray());
            Gerekli(r, SCPrefabBuilder.DogPrefabPath, typeof(Animator), typeof(Dog.DogCompanion), typeof(AudioSource), typeof(UnityEngine.AI.NavMeshAgent));
            foreach (var n in SCPaths.Weapons) Gerekli(r, SCPrefabBuilder.WeaponPrefabPath(n), typeof(Weapons.WeaponModel), typeof(MeshRenderer));
            foreach (var n in SCPaths.Props) Gerekli(r, SCPrefabBuilder.PropPrefabPath(n), typeof(MeshRenderer));
            foreach (var n in SCPaths.Humans)
            {
                string y = SCAnimatorBuilder.ControllerFor(n);
                if (AssetDatabase.LoadAssetAtPath<AnimatorController>(y) == null) r.S(y, null, "Animator denetleyicisi üretilmemiş");
            }
            if (!File.Exists(SCAnimLibrary.AliPath)) return;
            if (!File.Exists(SCAnimatorBuilder.AliControllerPath)) r.S(SCAnimatorBuilder.AliControllerPath, null, "kendi animasyonları projede olduğu hâlde denetleyici kurulmamış");
            else foreach (var e in SCAliMovementSetup.Validate()) r.S(SCAnimatorBuilder.AliControllerPath, null, e);
        }

        // ------------------------------------------------------------ sahneler
        static void Sahneler(Sonuc r)
        {
            if (Sahne(r, SCPhase6Integration.LobbyScene))
            {
                string y = SCPhase6Integration.LobbyScene;
                var l = UnityEngine.Object.FindFirstObjectByType<LobbyController>(FindObjectsInactive.Include);
                if (l == null) r.S(y, null, "LobbyController yok");
                else
                {
                    if (l.erkek == null) r.S(y, l.name, "LobbyController.erkek bağlı değil");
                    if (l.askim == null) r.S(y, l.name, "LobbyController.askim bağlı değil");
                    if (l.stage == null) r.S(y, l.name, "LobbyController.stage bağlı değil");
                    if (!Web.Oyun.SCOyunAyar.YeniAkis && !EditorBuildSettings.scenes.Any(s => s.enabled && Path.GetFileNameWithoutExtension(s.path) == l.testScene)) r.S(y, l.name, "lobinin açacağı test sahnesi derleme listesinde yok: " + l.testScene);
                }
            }
            if (Sahne(r, SCPaths.TestScene))
            {
                string y = SCPaths.TestScene;
                Olmali<Player.PlayerController>(r, y);
                Olmali<Match.MatchManager>(r, y);
                Olmali<EventSystem>(r, y);
                Olmali<UI.Mobile.MobileHud>(r, y);
                var rig = Olmali<Cameras.CameraRig>(r, y);
                if (rig != null && rig.cam == null) r.S(y, rig.name, "CameraRig.cam bağlı değil");
                if (rig != null && rig.target == null) r.S(y, rig.name, "CameraRig.target bağlı değil");
                var bots = Olmali<AI.BotDirector>(r, y);
                if (bots != null && bots.botPrefab == null) r.S(y, bots.name, "BotDirector.botPrefab bağlı değil");
                var fx = Olmali<CombatEffects>(r, y);
                if (fx != null)
                {
                    Efekt(r, y, fx, "tracerMaterial", fx.tracerMaterial);
                    Efekt(r, y, fx, "particleMaterial", fx.particleMaterial);
                    Efekt(r, y, fx, "decalMaterial", fx.decalMaterial);
                }
            }
        }

        /// <summary>Mermi izi, parçacık ve mermi deliği malzemeleri diskte olmalı, dokuları bağlı ve telefonda ikinci kopya tutmayacak biçimde ayarlı olmalı.</summary>
        static void Efekt(Sonuc r, string yol, CombatEffects fx, string alan, Material m)
        {
            string ad = fx.name + "." + alan;
            if (m == null) { r.S(yol, ad, "efekt malzemesi bağlı değil"); return; }
            var t = m.GetTexture("_BaseMap");
            if (t == null) r.S(AssetDatabase.GetAssetPath(m), ad, "efektin dokusu yok");
            else if (t.isReadable) r.U(AssetDatabase.GetAssetPath(t), ad, "Read/Write açık (gereksiz bellek)");
        }

        static T Olmali<T>(Sonuc r, string yol) where T : Component
        {
            var c = UnityEngine.Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
            if (c == null) r.S(yol, null, typeof(T).Name + " yok");
            return c;
        }

        static bool Sahne(Sonuc r, string yol)
        {
            if (!File.Exists(yol)) { r.S(yol, null, "sahne üretilmemiş"); return false; }
            var s = EditorSceneManager.OpenScene(yol, OpenSceneMode.Single);
            r.sahne++;
            var kokler = s.GetRootGameObjects();
            if (kokler.Length == 0) { r.S(yol, null, "sahne boş"); return false; }
            foreach (var k in kokler) NesneDenetle(r, yol, k);

            var kameralar = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (kameralar.Length == 0) r.S(yol, null, "etkin kamera yok");
            else if (!kameralar.Any(c => c.CompareTag("MainCamera"))) r.S(yol, kameralar[0].name, "MainCamera etiketli kamera yok");
            int kulak = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
            if (kulak != 1) r.S(yol, null, "etkin AudioListener sayısı " + kulak + ", 1 olmalı");
            if (!UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Any(l => l.type == LightType.Directional)) r.S(yol, null, "yön ışığı yok");
            if (RenderSettings.skybox != null && KotuGolgelendirici(RenderSettings.skybox.shader)) r.S(yol, RenderSettings.skybox.name, "gökyüzü malzemesi bozuk");
            return true;
        }
    }
}
