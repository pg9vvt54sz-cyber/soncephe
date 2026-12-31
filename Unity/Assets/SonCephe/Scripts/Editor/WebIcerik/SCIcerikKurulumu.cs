using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Web.Guncelleme;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Addressables ayarlarını ve gruplarını koddan kurar. Yeniden çalıştırılabilir: doğru olan kayda dokunmaz, artık olmayanı kaldırır.
    /// Paketler oyuncu derlemesinin içinde üretilir (BuildAddressablesWithPlayerBuild); Unity Build Automation'da ayrıca bir şey açmak gerekmez.
    ///
    /// Ortam değişkenleri:
    ///   SC_ICERIK_ADRES   içeriğin yayımlandığı klasör (https://…). Boş: bütün içerik uygulamanın içinde, güncelleme kapalı.
    ///   SC_ICERIK_HEPSI=1 adres verilse de her şey uygulamanın içine konur (paketleri APK/IPA içinden çıkarıp yayımlamak için)
    ///   SC_ICERIK_AD      sürümün görünen adı; verilmezse bundleVersion
    /// </summary>
    public static class SCIcerikKurulumu
    {
        public const string Kok = SCPaths.Root + "/Art/Web/";
        const string ProfilAdi = "Son Cephe";
        /// <summary>Paketleme planından gelen uzak birim bağları; liste üretilirken okunur.</summary>
        const string BagYolu = "Library/SonCephe/icerik_bag.txt";

        public static string Adres => PaketListesi.Taban(Environment.GetEnvironmentVariable("SC_ICERIK_ADRES") ?? "");
        static bool HepsiIcte => Adres.Length == 0 || Environment.GetEnvironmentVariable("SC_ICERIK_HEPSI") == "1";
        /// <summary>Birim uygulamanın dışında mı kalacak.</summary>
        public static bool Uzakta(string birim) => !HepsiIcte && IcerikTablosu.Uzak(birim);

        [WebKurulum(900, "Addressables grupları")]
        static void Kurulum(StringBuilder gunluk)
        {
            string ham = Environment.GetEnvironmentVariable("SC_ICERIK_ADRES");
            if (!string.IsNullOrEmpty(ham) && Adres.Length == 0) throw new InvalidOperationException("SC_ICERIK_ADRES geçersiz: yalnız https:// adresi olabilir, kullanıcı adı ya da soru işareti içeremez");
            var plan = Planla();
            foreach (var n in plan.notlar) gunluk.AppendLine("Addressables: " + n);
            var s = Ayarla();
            Gruplar(s, plan, gunluk);
            Directory.CreateDirectory(Path.GetDirectoryName(BagYolu));
            File.WriteAllLines(BagYolu, plan.bag.Select(x => x.Key + "=" + string.Join(",", x.Value)));
            EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
        }

        static List<string> Varliklar()
        {
            var l = new List<string>();
            if (!AssetDatabase.IsValidFolder(Kok.TrimEnd('/'))) return l;
            foreach (var g in AssetDatabase.FindAssets("", new[] { Kok.TrimEnd('/') }))
            {
                string y = AssetDatabase.GUIDToAssetPath(g);
                if (y.Length == 0 || AssetDatabase.IsValidFolder(y) || y.EndsWith(".cs") || y.EndsWith(".asmdef") || y.EndsWith(".md") || y.Contains("/Editor/") || y.Contains("/Resources/")) continue;   // .md: lisans notları, oyuna girmez
                l.Add(y);
            }
            return l.Distinct().ToList();   // alt varlıkları olan dosya birden çok kez döner
        }

        static PaketPlani.Sonuc Planla()
        {
            var onbellek = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
            IReadOnlyList<string> Bagimli(string y)
            {
                if (onbellek.TryGetValue(y, out var l)) return l;
                var k = new List<string>();
                foreach (var d in AssetDatabase.GetDependencies(y, false))
                    if (d != y && !d.EndsWith(".cs") && !d.EndsWith(".dll") && !d.EndsWith(".asmdef") && !d.EndsWith(".hlsl") && !d.EndsWith(".cginc") && !d.Contains("/Editor/") && !d.Contains("/Resources/") && (d.StartsWith("Assets/") || d.EndsWith(".shader") || d.EndsWith(".shadergraph"))) k.Add(d);
                return onbellek[y] = k;
            }
            return PaketPlani.Kur(Kok, Varliklar(), y => { var t = AssetDatabase.GetMainAssetTypeAtPath(y); return t != null ? t.Name : ""; }, Bagimli);
        }

        static AddressableAssetSettings Ayarla()
        {
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null)
            {
                s = AddressableAssetSettings.Create(AddressableAssetSettingsDefaultObject.kDefaultConfigFolder, AddressableAssetSettingsDefaultObject.kDefaultConfigAssetName, true, true);
                AddressableAssetSettingsDefaultObject.Settings = s;
            }
            var p = s.profileSettings; string id = p.GetProfileId(ProfilAdi);
            if (string.IsNullOrEmpty(id)) id = p.AddProfile(ProfilAdi, p.GetProfileId("Default"));
            // [BuildTarget] Android / iOS olarak açılır: iki platformun paketi karışmaz
            p.SetValue(id, AddressableAssetSettings.kLocalBuildPath, AddressableAssetSettings.kLocalBuildPathValue);
            p.SetValue(id, AddressableAssetSettings.kLocalLoadPath, AddressableAssetSettings.kLocalLoadPathValue);
            p.SetValue(id, AddressableAssetSettings.kRemoteBuildPath, "Derleme/IcerikPaketleri/[BuildTarget]");
            p.SetValue(id, AddressableAssetSettings.kRemoteLoadPath, Adres.Length > 0 ? Adres + "[BuildTarget]" : AddressableAssetSettings.kLocalLoadPathValue);
            s.activeProfileId = id;

            s.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer;
            s.BuildRemoteCatalog = Adres.Length > 0;
            s.RemoteCatalogBuildPath.SetVariableByName(s, AddressableAssetSettings.kRemoteBuildPath);
            s.RemoteCatalogLoadPath.SetVariableByName(s, AddressableAssetSettings.kRemoteLoadPath);
            s.DisableCatalogUpdateOnStartup = true;       // sürüme IcerikGuncelleyici karar verir: katalog ancak dosyaları inince değişir
            s.OverridePlayerVersion = "sc";               // katalog adı sabit: catalog_sc.bin
            s.EnableJsonCatalog = false;
            s.UniqueBundleIds = false;
            s.ContiguousBundles = true;
            s.NonRecursiveBuilding = true;
            s.MaxConcurrentWebRequests = 4;
            s.IgnoreUnsupportedFilesInBuild = false;
            return s;
        }

        static void Gruplar(AddressableAssetSettings s, PaketPlani.Sonuc plan, StringBuilder gunluk)
        {
            var birimler = new SortedSet<string>(plan.girisler.Select(g => g.birim), StringComparer.Ordinal) { IcerikTablosu.Ortak };
            var G = new Dictionary<string, AddressableAssetGroup>();
            foreach (var b in birimler)
            {
                var g = s.FindGroup(IcerikTablosu.GrupAdi(b));
                if (g == null) g = s.CreateGroup(IcerikTablosu.GrupAdi(b), false, false, false, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
                Sema(s, g, Uzakta(b)); G[b] = g;
            }
            s.DefaultGroup = G[IcerikTablosu.Ortak];      // yerleşik shader ve betik paketleri uygulamayla gelen ortak gruba girer

            var etiketler = new HashSet<string>(plan.girisler.Select(x => x.paket), StringComparer.Ordinal);
            var eldeki = new HashSet<string>(s.GetLabels(), StringComparer.Ordinal);
            foreach (var e in etiketler) if (!eldeki.Contains(e)) s.AddLabel(e, false);

            var kalan = new HashSet<string>(StringComparer.Ordinal); int yeni = 0;
            foreach (var x in plan.girisler)
            {
                string guid = AssetDatabase.AssetPathToGUID(x.yol); if (string.IsNullOrEmpty(guid)) throw new InvalidOperationException("GUID yok: " + x.yol);
                kalan.Add(guid);
                var hedef = G[x.birim]; var e = s.FindAssetEntry(guid);
                if (e == null || e.parentGroup != hedef) { e = s.CreateOrMoveEntry(guid, hedef, false, false); yeni++; }
                if (e == null) throw new InvalidOperationException("Addressables bu dosyayı kabul etmedi: " + x.yol);
                string adres = x.adres.Length > 0 ? x.adres : guid;
                if (e.address != adres) e.SetAddress(adres, false);
                if (e.labels.Count == 1 && e.labels.Contains(x.paket)) continue;
                foreach (var l in e.labels.ToArray()) e.SetLabel(l, false, false, false);
                e.SetLabel(x.paket, true, false, false);
            }
            int silinen = 0;
            foreach (var g in s.groups.Where(x => x != null).ToArray())
            {
                foreach (var e in g.entries.ToArray()) if (!kalan.Contains(e.guid)) { s.RemoveAssetEntry(e.guid, false); silinen++; }
                if (!G.ContainsValue(g) && g.entries.Count == 0) s.RemoveGroup(g);
            }
            foreach (var e in eldeki) if (!etiketler.Contains(e)) s.RemoveLabel(e, false);
            s.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            gunluk.AppendLine($"Addressables: {plan.girisler.Count} varlık, {birimler.Count} grup, {etiketler.Count} paket; {yeni} eklendi/taşındı, {silinen} çıkarıldı; " +
                (Adres.Length == 0 ? "bütün içerik uygulamanın içinde" : HepsiIcte ? "adres var, bütün içerik uygulamanın içinde" : "sonradan inen: " + string.Join(", ", birimler.Where(Uzakta))));
        }

        static void Sema(AddressableAssetSettings s, AddressableAssetGroup g, bool uzak)
        {
            var b = g.GetSchema<BundledAssetGroupSchema>(); if (b == null) b = g.AddSchema<BundledAssetGroupSchema>(false);
            var c = g.GetSchema<ContentUpdateGroupSchema>(); if (c == null) c = g.AddSchema<ContentUpdateGroupSchema>(false);
            b.BuildPath.SetVariableByName(s, uzak ? AddressableAssetSettings.kRemoteBuildPath : AddressableAssetSettings.kLocalBuildPath);
            b.LoadPath.SetVariableByName(s, uzak ? AddressableAssetSettings.kRemoteLoadPath : AddressableAssetSettings.kLocalLoadPath);
            b.IncludeInBuild = true;
            b.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogetherByLabel;     // paket = etiket (PaketPlani)
            b.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.AppendHash;            // ad içeriğe bağlı: değişmeyen paketin adı ve özeti de değişmez
            // İnen paket de LZ4: dosya telefonda indiği gibi durur ve doğrudan açılır. LZMA daha küçük iner ama her açılışta bütünü açılır ya da yeniden sıkıştırılıp ikinci kez saklanır.
            b.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
            b.UseAssetBundleCrc = true; b.UseAssetBundleCrcForCachedBundles = true; b.UseAssetBundleCache = true;
            b.UseUnityWebRequestForLocalBundles = false;
            b.IncludeAddressInCatalog = true; b.IncludeGUIDInCatalog = false; b.IncludeLabelsInCatalog = false;
            b.InternalIdNamingMode = BundledAssetGroupSchema.AssetNamingMode.Dynamic;         // kısa iç adlar: katalog küçülür
            b.RetryCount = 3; b.Timeout = 20;
            c.StaticContent = false;                       // yerel paketteki değişiklik de indirilebilir (dosyayı IcerikGuncelleyici yerine koyar)
        }

        [WebDenetim]
        static void Denetle(List<string> sorunlar)
        {
            var plan = Planla(); sorunlar.AddRange(plan.sorunlar); if (!HepsiIcte) sorunlar.AddRange(plan.uzakSorun);
            if (plan.girisler.Count == 0) return;
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null) { sorunlar.Add("Addressables: ayarlar yok, SCIcerikKurulumu çalışmamış"); return; }
            if (s.BuildAddressablesWithPlayerBuild != AddressableAssetSettings.PlayerBuildOption.BuildWithPlayer) sorunlar.Add("Addressables: paketler oyuncu derlemesinde üretilmiyor");
            if (s.ActivePlayerDataBuilder == null) sorunlar.Add("Addressables: paket üretici (DataBuilder) yok");
            int eksik = 0; string ilk = "";
            foreach (var x in plan.girisler)   // açılamayan dosya Addressables'ı "Cannot recognize file type" ile durdurur: nedeni burada söylenir
            {
                var t = AssetDatabase.GetMainAssetTypeAtPath(x.yol);
                if (t == null || t == typeof(DefaultAsset) || t.FullName == "UnityEditor.ShaderInclude") sorunlar.Add(x.yol + ": içe aktarılamadı (türü " + (t == null ? "yok" : t.Name) + "), içerik paketi üretilemez");
            }
            foreach (var x in plan.girisler)
            {
                var e = s.FindAssetEntry(AssetDatabase.AssetPathToGUID(x.yol));
                if (e != null && e.parentGroup.Name == IcerikTablosu.GrupAdi(x.birim) && e.labels.Contains(x.paket)) continue;
                if (eksik++ == 0) ilk = x.yol;
            }
            if (eksik > 0) sorunlar.Add(ilk + ": Addressables'da yok ya da yanlış grupta (toplam " + eksik + ")");
        }

        // ---- paket üretimi
        [InitializeOnLoadMethod]
        static void Bagla() { BuildScript.buildCompleted -= Uretildi; BuildScript.buildCompleted += Uretildi; }

        static void Uretildi(AddressableAssetBuildResult r)
        {
            if (r is AddressablesPlayerBuildResult o && string.IsNullOrEmpty(o.Error) && o.AssetBundleBuildResults.Count > 0) IcerikListesiUretici.Yaz(o, Adres, BagOku());
        }

        /// <summary>
        /// Oyuncu paketine giren liste yerinde mi; değilse üretilen paketlerden kurar. Listenin yolunu döndürür (paket yoksa null).
        /// Unity Cloud derlemesinde (iOS, 31.12.2026) buildCompleted çağrılmadı ve uygulama listesiz çıktı: güncelleme sessizce kapalı kaldı.
        /// </summary>
        public static string ListeHazirla(DateTime baslangic)
        {
            string y = Path.Combine(UnityEngine.AddressableAssets.Addressables.BuildPath, PaketListesi.DosyaAdi);
            if (File.Exists(y)) return y;
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null || !File.Exists(Path.Combine(UnityEngine.AddressableAssets.Addressables.BuildPath, "catalog.bin"))) return null;
            var k = new List<string> { UnityEngine.AddressableAssets.Addressables.BuildPath };
            if (!HepsiIcte) k.Add(s.RemoteCatalogBuildPath.GetValue(s));
            var l = IcerikListesiUretici.Bul(k, s.groups.Where(g => g != null).Select(g => g.Name));
            // uzak klasör önceki derlemeden kalmış olabilir: eskisi listeye girmez
            if (!HepsiIcte) { string ic = Path.GetFullPath(k[0]); l.RemoveAll(p => !Path.GetFullPath(p.yol).StartsWith(ic, StringComparison.OrdinalIgnoreCase) && File.GetLastWriteTimeUtc(p.yol) < baslangic); }
            if (l.Count == 0) return null;
            Debug.LogWarning("[SonCephe] İçerik listesi Addressables kancasından gelmedi; " + l.Count + " paketten kuruluyor");
            IcerikListesiUretici.Yaz(l, null, Adres, BagOku());
            return File.Exists(y) ? y : null;
        }

        static Dictionary<string, List<string>> BagOku()
        {
            var d = new Dictionary<string, List<string>>();
            if (File.Exists(BagYolu)) foreach (var x in File.ReadAllLines(BagYolu)) { int i = x.IndexOf('='); if (i > 0) d[x.Substring(0, i)] = x.Substring(i + 1).Split(',').ToList(); }
            return d;
        }

        /// <summary>Yalnız içerik: oyuncu derlemeden paketleri ve listeyi üretir. Komut satırı: -executeMethod SonCephe.EditorTools.SCIcerikKurulumu.Paketle</summary>
        [MenuItem("Son Cephe/İçerik/Paketleri üret")]
        public static void Paketle()
        {
            Kurulum(new StringBuilder());
            AddressableAssetSettings.BuildPlayerContent(out var r);
            Bitir(r);
        }

        /// <summary>
        /// Content update: önceki yayının addressables_content_state.bin kaydıyla (SC_ICERIK_DURUM ya da ayar klasöründeki) üretir.
        /// -executeMethod SonCephe.EditorTools.SCIcerikKurulumu.GuncellemePaketle
        /// </summary>
        [MenuItem("Son Cephe/İçerik/Güncelleme paketlerini üret")]
        public static void GuncellemePaketle()
        {
            Kurulum(new StringBuilder());
            var s = AddressableAssetSettingsDefaultObject.Settings;
            string d = Environment.GetEnvironmentVariable("SC_ICERIK_DURUM"); if (string.IsNullOrEmpty(d)) d = ContentUpdateScript.GetContentStateDataPath(false, s);
            if (string.IsNullOrEmpty(d) || !File.Exists(d)) throw new FileNotFoundException("Önceki yayının addressables_content_state.bin dosyası yok (SC_ICERIK_DURUM): " + d);
            if (Adres.Length == 0) throw new InvalidOperationException("SC_ICERIK_ADRES boş: güncelleme paketi adressiz üretilemez");
            var r = ContentUpdateScript.BuildContentUpdate(s, d);
            if (r != null && string.IsNullOrEmpty(r.Error)) Uretildi(r);      // bu yol buildCompleted'i çağırmaz
            Bitir(r);
        }

        static void Bitir(AddressablesPlayerBuildResult r)
        {
            if (r != null && string.IsNullOrEmpty(r.Error)) return;
            string h = r == null ? "paketler üretilemedi" : r.Error;
            Debug.LogError("[SonCephe] İçerik: " + h);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
