using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Editor'ü elle açmadan bulutta hazırlık: üretilen sahne/prefab/malzeme/Animator'lar kurulur ve denetlenir.
    /// Eksik ya da bozuk bir şey varsa istisna atılır ve derleme DURUR; yarım kurulumdan paket çıkmaz.
    ///
    /// Unity Build Automation → Advanced Settings → "Pre-export method": SonCephe.EditorTools.SCBulut.OnExport
    /// Komut satırı → SCBuild.CI
    ///
    /// Ortam değişkenleri:
    ///   SC_HARITA=1        eski Yıkık Şehir haritası da kurulur (uzun sürer; ilk derlemelerde kapalı)
    ///   SC_SKIP_NAVMESH=1  haritada NavMesh fırınlanmaz
    ///   SC_YAPI_NO         paket yapı numarası (Android versionCode, iOS build number)
    /// </summary>
    public static class SCBulut
    {
        public const string RaporYolu = "Derleme/kurulum_raporu.txt";

        static bool Acik(string ad) => Environment.GetEnvironmentVariable(ad) == "1";

        /// <summary>Unity Build Automation, paketi kendisi derlemeden önce çağırır.</summary>
        public static void OnExport()
        {
            SCXcodeAktar.OnDenetim();   // yalnız iOS: anahtar eksikse sahne üretimine dakika harcanmaz
            Hazirla(true);
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android) SCPerformansKurulumu.AndroidPaket(EditorUserBuildSettings.buildAppBundle);
        }

        const string DamgaYolu = "Library/SonCephe/kurulum_damgasi.txt";

        /// <summary>
        /// Kurar, denetler, gerekirse BİR kez baştan kurup yeniden denetler. Üretilmiş dosyalar sağlam ve kaynakları değişmemişse
        /// kurulum tekrarlanmaz. Denetim ikinci turda da sorun bulursa istisna atılır ve derleme durur.
        /// </summary>
        public static void Hazirla(bool mobil)
        {
            var log = new StringBuilder();
            log.AppendLine("Unity " + Application.unityVersion + ", hedef " + EditorUserBuildSettings.activeBuildTarget);
            try
            {
                if (File.Exists(DamgaYolu)) File.Delete(DamgaYolu);   // yarıda kalan hazırlıktan kalan damga geçerli sayılmasın
                string imza = KaynakImzasi();
                EskileriSil(log);

                string neden = KurulumNedeni(imza);
                if (neden != null) { log.AppendLine("Kurulum: " + neden); SCSetup.RunAll(false); }
                else log.AppendLine("Kurulum: kaynaklar değişmemiş, üretilmiş dosyalar korunuyor.");
                Tamamla(log, mobil);

                var sonuc = SCDenetim.Calistir();
                if (!sonuc.Temiz && neden == null)
                {
                    log.AppendLine(sonuc.ToString()).AppendLine("Korunan dosyalarda sorun var: kurulum baştan yapılıyor.");
                    SCSetup.RunAll(false);
                    Tamamla(log, mobil);
                    sonuc = SCDenetim.Calistir();
                }
                log.Append(sonuc);
                if (!sonuc.Temiz) throw new InvalidOperationException("Kurulum denetimi başarısız (" + sonuc.sorun.Count + " sorun): " + string.Join(" | ", sonuc.sorun));

                log.AppendLine("Performans denetimi (bilgi, derlemeyi durdurmaz):");
                SCPerformansKurulumu.Denetle(log);

                // değişmiş açık sahne kalırsa Addressables "Unsaved scenes" ile durur; boş sahne belleği de boşaltır
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorUtility.UnloadUnusedAssetsImmediate();

                Directory.CreateDirectory(Path.GetDirectoryName(DamgaYolu));
                File.WriteAllText(DamgaYolu, imza);
                Directory.CreateDirectory(Path.GetDirectoryName(ImzaYolu));
                File.WriteAllText(ImzaYolu, imza);
            }
            catch (Exception e) { log.AppendLine("HATA: " + e); throw; }
            finally
            {
                Directory.CreateDirectory(Path.GetDirectoryName(RaporYolu));
                File.WriteAllText(RaporYolu, log.ToString());
                Debug.Log("[SonCephe] Bulut hazırlığı:\n" + log);
            }
        }

        /// <summary>Son başarılı kurulumun kaynak imzası. Damgadan farkı: damga yalnız o anki hazırlık tamamlandıysa vardır.</summary>
        const string ImzaYolu = "Library/SonCephe/kurulum_imzasi.txt";

        /// <summary>Bu hazırlık denetimden geçti mi? Derleme kapısı (SCBulutKapisi) bakar.</summary>
        public static bool Hazir => File.Exists(DamgaYolu);

        static string KurulumNedeni(string imza)
        {
            if (!File.Exists(SCPhase6Integration.LobbyScene) || !File.Exists(SCPaths.TestScene)) return "sahneler yok, sıfırdan kuruluyor";
            if (OyunSahneKurulumu.Eksik) return "oyun sahneleri yok, sıfırdan kuruluyor";
            if (!File.Exists(ImzaYolu)) return "önceki kurulumun kaydı yok, baştan kuruluyor";
            return File.ReadAllText(ImzaYolu).Trim() == imza ? null : "kaynak dosyalar değişmiş, üretilmiş dosyalar yenileniyor";
        }

        /// <summary>
        /// Üretimi etkileyen kaynakların özeti: betik, veri ve içe aktarma ayarlarının içeriği; büyük ikili dosyaların (FBX, doku, ses) yolu ve boyutu.
        /// Üretilen klasörler (Prefabs, Materials, Scenes, …) katılmaz, yoksa imza her kurulumda değişirdi.
        /// </summary>
        static string KaynakImzasi()
        {
            var b = new StringBuilder(Application.unityVersion);
            foreach (var kok in new[] { SCPaths.Root + "/Art", SCPaths.Root + "/Resources", SCPaths.Root + "/Scripts", SCPaths.Root + "/Data/Tutus" })
            {
                if (!Directory.Exists(kok)) continue;
                foreach (var f in Directory.GetFiles(kok, "*", SearchOption.AllDirectories).Select(x => x.Replace('\\', '/')).OrderBy(x => x, StringComparer.Ordinal))
                {
                    if (f.EndsWith(".meta") || f.Contains("/Resources/Performans")) continue;   // Unity içe aktarırken .meta'yı genişletir; ayarların kaynağı betiklerdir
                    b.Append('\n').Append(f).Append(' ');
                    if (f.EndsWith(".cs") || f.EndsWith(".json")) b.Append(Hash128.Compute(File.ReadAllText(f))); else b.Append(new FileInfo(f).Length);
                }
            }
            if (File.Exists("Packages/manifest.json")) b.Append('\n').Append(File.ReadAllText("Packages/manifest.json"));
            return Hash128.Compute(b.ToString()).ToString();
        }

        /// <summary>
        /// Oyundan kaldırılan karakterlerin önceki derlemelerden (bulut önbelleği) kalmış üretilmiş dosyaları. Kaynakları artık olmadığı için
        /// kalırlarsa "Missing Script" ve eksik model hatası verirler.
        /// </summary>
        static void EskileriSil(StringBuilder log)
        {
            string p = SCPaths.Prefabs + "/Karakterler/";
            var eski = new List<string>
            {
                p + "Bot_Tererist.prefab", p + "Zombi_Gece.prefab", p + "Karakter_Tererist.prefab", p + "Karakter_Zombi.prefab",
                SCPaths.Animation + "/SC_Zombi.controller", SCPaths.MaterialPath("Tererist"), SCPaths.MaterialPath("Zombi"),
                SCGripBuilder.MetricsPath("Tererist"),
            };
            foreach (var y in eski)
                if (File.Exists(y) && AssetDatabase.DeleteAsset(y)) log.AppendLine("Eski üretilmiş dosya silindi: " + y);
        }

        static void Tamamla(StringBuilder log, bool mobil)
        {
            if (Acik("SC_HARITA") && !File.Exists(SCMapBuilder.MasterScene) && File.Exists(SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json"))
            {
                SCMapBuilder.BuildAllAuto();
                if (!Acik("SC_SKIP_NAVMESH")) SCMapBuilder.BakeNavMeshAuto();
                SCPhase6Integration.BuildLobbyScene();   // lobi arka planı harita modelleriyle
            }
            SahneListesi();
            YapiNumarasi();
            SCPerformansKurulumu.Uygula(log, mobil);     // tekrar çalıştırılabilir: doğru olan varlık yeniden içe aktarılmaz
            AssetDatabase.SaveAssets();
            EditorUtility.UnloadUnusedAssetsImmediate();   // sırada denetim ve içerik paketi var: makinenin belleği dolmasın
        }

        /// <summary>Sıra ve hangi sahnelerin gireceği SCOyunAyar.YeniAkis'e bağlıdır.</summary>
        static void SahneListesi() => OyunSahneKurulumu.Listele();

        static void YapiNumarasi()
        {
            if (!int.TryParse(Environment.GetEnvironmentVariable("SC_YAPI_NO"), out int no) || no <= 0) return;
            PlayerSettings.Android.bundleVersionCode = no;
            PlayerSettings.iOS.buildNumber = no.ToString();
        }
    }

    /// <summary>
    /// Sahneler depoda durmaz, OnExport üretir. Buluttaki "Pre-export method" alanı boş kalırsa ya da hazırlık yarıda kesilirse
    /// boş veya bozuk bir uygulama "başarılı" görünmesin: denetimden geçmemiş proje nedeni yazılarak durdurulur.
    /// </summary>
    sealed class SCBulutKapisi : IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;
        public void OnPreprocessBuild(BuildReport report)
        {
            if (!Application.isBatchMode) return;
            if (!File.Exists(SCPhase6Integration.LobbyScene) || !File.Exists(SCPaths.TestScene) || OyunSahneKurulumu.Eksik)
                throw new BuildFailedException("[SonCephe] Sahneler üretilmemiş. Unity Build Automation'da Pre-export method alanına SonCephe.EditorTools.SCBulut.OnExport yazın.");
            if (!SCBulut.Hazir)
                throw new BuildFailedException("[SonCephe] Proje hazırlığı denetimden geçmedi; ayrıntı " + SCBulut.RaporYolu + " dosyasında ve günlükteki \"Bulut hazırlığı\" bölümünde.");
            var ilk = EditorBuildSettings.scenes.FirstOrDefault(s => s.enabled);
            if (ilk == null || ilk.path != OyunSahneKurulumu.IlkSahne)
                throw new BuildFailedException("[SonCephe] Derleme listesinin ilk sahnesi " + OyunSahneKurulumu.IlkSahne + " değil: " + (ilk != null ? ilk.path : "liste boş"));
        }
    }
}
