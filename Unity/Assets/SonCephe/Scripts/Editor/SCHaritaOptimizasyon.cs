using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using SonCephe.Performance;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// "Son Cephe/Performans" altındaki harita araçları: harita profilleri, gölgelendirici listesi, harita çözümlemesi ve kapalı haritada görünürlük fırınlama.
    /// Çözümleme hiçbir şeyi değiştirmez; modele, malzemeye, sahneye dokunmaz, yalnızca rapor yazar. Düzeltme kararı insana bırakılır.
    /// </summary>
    public static class SCHaritaOptimizasyon
    {
        const string Menu0 = "Son Cephe/Performans/";
        const string Kaynak = SCPaths.Root + "/Resources/";
        const string Liste = Kaynak + "Performans/GolgeVaryantlari.shadervariants";
        const string RaporYolu = "Belgeler/HARITA_COZUMLEMESI.md";

        // ------------------------------------------------------------ harita profilleri
        [MenuItem(Menu0 + "Harita Profillerini Oluştur", priority = 60)]
        public static void ProfilMenu() { var log = new StringBuilder(); Profiller(log); AssetDatabase.SaveAssets(); Debug.Log("[Performans] " + log); }

        /// <summary>Eksik harita profillerini koddaki değerlerle yazar; var olan dosyanın değerlerine dokunmaz. Kurulum da çağırır.</summary>
        public static void Profiller(StringBuilder log)
        {
            Directory.CreateDirectory(Kaynak + MapOptimizationProfile.ResourceFolder);
            int yeni = 0, var_ = 0;
            foreach (GameMap m in Enum.GetValues(typeof(GameMap)))
            {
                if (m == GameMap.Bilinmiyor) continue;
                string yol = Kaynak + MapOptimizationProfile.ResourceFolder + m + ".asset";
                if (AssetDatabase.LoadAssetAtPath<MapOptimizationProfile>(yol) != null) { var_++; continue; }
                // dosya yazılamazsa oyun aynı değerleri koddan alır: bulut derlemesi bu yüzden durmaz
                try { AssetDatabase.CreateAsset(MapOptimizationProfile.Default(m), yol); yeni++; }
                catch (Exception e) { log.AppendLine("UYARI: harita profili yazılamadı (" + m + "): " + e.Message); }
            }
            log.AppendLine($"Harita profilleri: {var_} mevcut, {yeni} oluşturuldu ({Kaynak + MapOptimizationProfile.ResourceFolder}).");
        }

        // ------------------------------------------------------------ gölgelendirici listesi
        /// <summary>
        /// Editor, açıldığından beri çizilen varyantları izler. Önce Play'de her silah, araç, bomba, kıyafet ve su bir kez kullanılır, sonra bu komut listeyi yazar.
        /// Böylece listeye bütün varyantlar değil, yalnızca oyunda gerçekten görülenler girer. (Graphics Settings → "Save to asset" düğmesinin aynısıdır.)
        /// </summary>
        [MenuItem(Menu0 + "Gölgelendirici Listesini Topla", priority = 61)]
        public static void ListeMenu()
        {
            const BindingFlags F = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            var kaydet = typeof(ShaderUtil).GetMethod("SaveCurrentShaderVariantCollection", F, null, new[] { typeof(string) }, null);
            var say = typeof(ShaderUtil).GetMethod("GetCurrentShaderVariantCollectionVariantCount", F, null, Type.EmptyTypes, null);
            if (kaydet == null) { Debug.LogError("[Performans] Bu Unity sürümünde varyant listesi koddan yazılamıyor. Elle: Project Settings > Graphics > Shader Preloading > Save to asset → " + Liste); return; }
            int n = say != null ? Convert.ToInt32(say.Invoke(null, null)) : -1;
            if (n == 0) { Debug.LogWarning("[Performans] Henüz varyant görülmedi. Önce Play'de oynayın."); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(Liste));
            kaydet.Invoke(null, new object[] { Liste });
            AssetDatabase.ImportAsset(Liste);
            Debug.Log("[Performans] Gölgelendirici listesi yazıldı: " + Liste + " (" + n + " varyant). Geri almak için dosyayı silin.");
        }

        // ------------------------------------------------------------ kapalı harita: görünürlük verisi
        [MenuItem(Menu0 + "Açık Sahneye Occlusion Culling Fırınla (kapalı haritalar)", priority = 62)]
        public static void KapaliMenu()
        {
            var s = SceneManager.GetActiveScene();
            var m = MapCatalog.Detect(s.name);
            // açık arazide kazanç kesin değildir, veri dosyası büyür: yalnızca yapı içi haritalarda önerilir, diğerlerinde sorulur
            if (m != GameMap.Ambar && !EditorUtility.DisplayDialog("Occlusion Culling", "Etkin sahne (" + s.name + ") kapalı bir harita olarak tanınmadı. Açık arazide kazancı ölçmeden kullanmayın. Yine de fırınlansın mı?", "Fırınla", "Vazgeç")) return;
            StaticOcclusionCulling.smallestOccluder = 2f; StaticOcclusionCulling.smallestHole = 0.25f; StaticOcclusionCulling.backfaceThreshold = 100f;
            bool ok = StaticOcclusionCulling.Compute();
            Debug.Log("[Performans] Occlusion: " + (ok ? (StaticOcclusionCulling.umbraDataSize / 1024) + " KB. Sahneyi kaydedin; geri almak için Occlusion penceresinde Clear." : "BAŞARISIZ"));
        }

        // ------------------------------------------------------------ çözümleme
        [MenuItem(Menu0 + "Haritaları Çözümle (rapor yazar, değiştirmez)", priority = 63)]
        public static void CozumleMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string yol = Cozumle();
            Debug.Log("[Performans] Rapor: " + yol);
            EditorUtility.RevealInFinder(yol);
        }

        sealed class Grup { public Mesh ag; public Material malzeme; public int adet; public bool duragan; }

        /// <summary>Derleme listesindeki bütün sahneleri tek tek açıp sayar. Batch modunda da çalışır: -executeMethod SonCephe.EditorTools.SCHaritaOptimizasyon.Cozumle</summary>
        public static string Cozumle()
        {
            var b = new StringBuilder("# Unity harita çözümlemesi\n\nBu dosyayı \"Son Cephe/Performans/Haritaları Çözümle\" yazar. Sayılar sahne içeriğidir; FPS, CPU ve GPU ölçümü değildir.\n\n");
            var onceki = SceneManager.GetActiveScene().path;
            var sahneler = EditorBuildSettings.scenes.Where(s => File.Exists(s.path)).Select(s => s.path).ToList();
            b.AppendLine("| Sahne | Harita | Çizici | Üçgen | Köşe | Malzeme | Gölgelendirici | Işık (gölgeli) | Çarpıştırıcı (içbükey ağ) | Rigidbody | Parçacık | Occlusion | Eksik betik | Boş malzeme |");
            b.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            var tekrar = new Dictionary<(int, int), Grup>();
            try
            {
                for (int i = 0; i < sahneler.Count; i++)
                {
                    EditorUtility.DisplayProgressBar("Harita çözümlemesi", sahneler[i], i / (float)Mathf.Max(1, sahneler.Count));
                    Sahne(EditorSceneManager.OpenScene(sahneler[i], OpenSceneMode.Single), b, tekrar);
                }
                if (sahneler.Count == 0) b.AppendLine("| Derleme listesinde sahne yok | | | | | | | | | | | | | |");
                Tekrarlar(b, tekrar);
                EditorUtility.DisplayProgressBar("Harita çözümlemesi", "Aynı dosyalar", 0.95f);
                Kopyalar(b);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                if (!string.IsNullOrEmpty(onceki) && File.Exists(onceki)) EditorSceneManager.OpenScene(onceki);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(RaporYolu));
            File.WriteAllText(RaporYolu, b.ToString(), new UTF8Encoding(false));
            return RaporYolu;
        }

        static void Sahne(Scene s, StringBuilder b, Dictionary<(int, int), Grup> tekrar)
        {
            int cizici = 0, isik = 0, golgeli = 0, carp = 0, icbukey = 0, rb = 0, ps = 0, eksik = 0, bos = 0; long ucgen = 0, kose = 0;
            var malzeme = new HashSet<Material>(); var golg = new HashSet<Shader>();
            var ust = new HashSet<Renderer>();   // LOD1+ sayılmaz: aynı anda çizilmezler
            foreach (var kok in s.GetRootGameObjects())
            {
                foreach (var lg in kok.GetComponentsInChildren<LODGroup>(true)) { var l = lg.GetLODs(); for (int i = 1; i < l.Length; i++) foreach (var r in l[i].renderers) if (r != null) ust.Add(r); }
                foreach (var t in kok.GetComponentsInChildren<Transform>(true)) eksik += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                foreach (var l in kok.GetComponentsInChildren<Light>(true)) if (l.lightmapBakeType != LightmapBakeType.Baked) { isik++; if (l.shadows != LightShadows.None) golgeli++; }
                foreach (var c in kok.GetComponentsInChildren<Collider>(true)) { carp++; if (c is MeshCollider mc && !mc.convex) icbukey++; }
                rb += kok.GetComponentsInChildren<Rigidbody>(true).Length; ps += kok.GetComponentsInChildren<ParticleSystem>(true).Length;
                foreach (var r in kok.GetComponentsInChildren<Renderer>(true))
                {
                    if (ust.Contains(r)) continue;
                    var ag = r is SkinnedMeshRenderer sk ? sk.sharedMesh : r.TryGetComponent<MeshFilter>(out var mf) ? mf.sharedMesh : null;
                    cizici++;
                    foreach (var m in r.sharedMaterials) { if (m == null) { if (!(r is ParticleSystemRenderer)) bos++; continue; } malzeme.Add(m); if (m.shader != null) golg.Add(m.shader); }
                    if (ag == null) continue;
                    ucgen += Ucgen(ag); kose += ag.vertexCount;
                    if (r is SkinnedMeshRenderer || r.sharedMaterial == null) continue;
                    var k = (ag.GetInstanceID(), r.sharedMaterial.GetInstanceID());
                    if (!tekrar.TryGetValue(k, out var g)) tekrar[k] = g = new Grup { ag = ag, malzeme = r.sharedMaterial, duragan = true };
                    g.adet++; g.duragan &= GameObjectUtility.GetStaticEditorFlags(r.gameObject) != 0;
                }
            }
            b.AppendLine($"| {s.name} | {MapCatalog.Detect(s.name)} | {cizici} | {ucgen} | {kose} | {malzeme.Count} | {golg.Count} | {isik} ({golgeli}) | {carp} ({icbukey}) | {rb} | {ps} | {(StaticOcclusionCulling.umbraDataSize > 0 ? StaticOcclusionCulling.umbraDataSize / 1024 + " KB" : "yok")} | {eksik} | {bos} |");
        }

        static long Ucgen(Mesh m) { long n = 0; for (int i = 0; i < m.subMeshCount; i++) n += m.GetIndexCount(i) / 3; return n; }

        /// <summary>En çok tekrarlanan ağ + malzeme çiftleri ve her biri için uygun toplama yöntemi.</summary>
        static void Tekrarlar(StringBuilder b, Dictionary<(int, int), Grup> tekrar)
        {
            bool srp = GraphicsSettings.useScriptableRenderPipelineBatching;
            b.AppendLine().AppendLine("## Tekrarlanan nesneler").AppendLine();
            b.AppendLine("SRP Batcher " + (srp ? "açık" : "kapalı") + ". Açıkken URP uyumlu malzemede kendisi toplar, GPU instancing işareti yalnızca SRP Batcher'ın alamadığı çizimlerde (ör. MaterialPropertyBlock, arazi ağacı) işe yarar. " +
                         "Statik toplama her kopyanın köşesini belleğe yeniden yazar; \"ek bellek\" sütunu bunun bedelidir.").AppendLine();
            b.AppendLine("| Ağ | Malzeme | Adet | Üçgen (biri) | Instancing | Durağan | Statik toplamanın ek belleği | Öneri |").AppendLine("|---|---|---|---|---|---|---|---|");
            foreach (var g in tekrar.Values.Where(x => x.adet >= 10).OrderByDescending(x => x.adet).Take(80))
            {
                long uc = Ucgen(g.ag); int adim = 0; for (int i = 0; i < g.ag.vertexBufferCount; i++) adim += g.ag.GetVertexBufferStride(i);
                float mb = (float)g.adet * (g.ag.vertexCount * adim + uc * 3 * 4) / 1048576f;
                b.AppendLine($"| {g.ag.name} | {g.malzeme.name} | {g.adet} | {uc} | {(g.malzeme.enableInstancing ? "açık" : "KAPALI")} | {(g.duragan ? "evet" : "hayır")} | {mb:0.0} MB | {Oner(g.adet, uc, mb, g.duragan, g.malzeme.enableInstancing, srp)} |");
            }
            if (!tekrar.Values.Any(x => x.adet >= 10)) b.AppendLine("| – | – | – | – | – | – | – | – |");
        }

        /// <summary>Tek gruba yöntem önerisi (saf). Çakışan iki yöntem birlikte önerilmez.</summary>
        public static string Oner(int adet, long ucgen, float statikMb, bool duragan, bool instancing, bool srpBatcher)
        {
            if (duragan && ucgen <= 300 && statikMb <= 4f) return "statik toplama denenebilir (küçük ağ, bellek bedeli düşük)";
            if (srpBatcher) return "SRP Batcher yeterli, değişiklik gerekmez";
            return instancing ? "GPU instancing açık, değişiklik gerekmez" : "GPU instancing açılabilir (" + adet + " kopya)";
        }

        /// <summary>İçeriği birebir aynı doku/model/ses dosyaları ve özellikleri birebir aynı malzemeler.</summary>
        static void Kopyalar(StringBuilder b)
        {
            b.AppendLine().AppendLine("## Aynı içerikli dosyalar").AppendLine();
            int n = 0;
            using (var md5 = MD5.Create())
            {
                var ozet = new Dictionary<string, List<string>>();
                foreach (var filtre in new[] { "t:Texture2D", "t:Model", "t:AudioClip" })
                    foreach (var p in AssetDatabase.FindAssets(filtre, new[] { SCPaths.Root }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
                    {
                        if (!File.Exists(p)) continue;
                        using (var f = File.OpenRead(p)) Ekle(ozet, BitConverter.ToString(md5.ComputeHash(f)), p);
                    }
                foreach (var p in AssetDatabase.FindAssets("t:Material", new[] { SCPaths.Root }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
                {
                    var m = AssetDatabase.LoadAssetAtPath<Material>(p);
                    if (m == null) continue;
                    string ad = m.name, j = EditorJsonUtility.ToJson(m);
                    Ekle(ozet, "M" + BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(j.Replace("\"" + ad + "\"", "\"\"")))), p);
                }
                foreach (var l in ozet.Values.Where(x => x.Count > 1)) { n++; b.AppendLine("- " + string.Join(" = ", l)); }
            }
            if (n == 0) b.AppendLine("Bulunmadı.");
        }

        static void Ekle(Dictionary<string, List<string>> d, string k, string p) { if (!d.TryGetValue(k, out var l)) d[k] = l = new List<string>(); l.Add(p); }
    }
}
