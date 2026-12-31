using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.Web.Guncelleme;
using UnityEditor;
using UnityEditor.AddressableAssets.Build;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Paketler üretilince: paket_listesi.json (dosya, boyut, sha256, grup) uygulamanın içine girer; adres verilmişse yayımlanacak klasör
    /// Derleme/Icerik/&lt;Platform&gt; altında hazırlanır (Tools/Aktarim/icerik_paketle.mjs doğrular ve yüklenmeye hazır eder; yükleme yapmaz).
    /// </summary>
    public static class IcerikListesiUretici
    {
        public const string Cikis = "Derleme/Icerik";

        /// <summary>Üretilen paket ve grubu (SC_ öneki olmadan).</summary>
        public struct Paket { public string yol, grup; }

        public static PaketListesi Yaz(AddressablesPlayerBuildResult r, string adres, Dictionary<string, List<string>> bag)
        {
            return Yaz(r.AssetBundleBuildResults.Select(b => new Paket { yol = b.FilePath, grup = GrupKisa(b.SourceAssetGroup != null ? b.SourceAssetGroup.Name : IcerikTablosu.GrupAdi(IcerikTablosu.Ortak)) }).ToList(), r.ContentStateFilePath, adres, bag);
        }

        static string GrupKisa(string g) => g.StartsWith("SC_") ? g.Substring(3) : g;

        /// <summary>
        /// Paketleri klasörlerden bulur (Addressables sonucu elimize geçmediğinde). Grup, dosya adının başındadır: "sc_silah_assets_…".
        /// Grup adıyla başlamayan paketler (betikler, yerleşik shader'lar) ortak gruptadır.
        /// </summary>
        public static List<Paket> Bul(IEnumerable<string> klasorler, IEnumerable<string> gruplar)
        {
            var g = gruplar.Select(x => new KeyValuePair<string, string>(x.Replace(" ", "").ToLowerInvariant() + "_", GrupKisa(x))).OrderByDescending(x => x.Key.Length).ToList();
            var l = new List<Paket>(); var gorulen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var k in klasorler)
            {
                if (string.IsNullOrEmpty(k) || !Directory.Exists(k) || !gorulen.Add(Path.GetFullPath(k))) continue;
                foreach (var f in Directory.GetFiles(k, "*.bundle", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.Ordinal))
                {
                    string n = Path.GetFileName(f), b = IcerikTablosu.Ortak;
                    foreach (var x in g) if (n.StartsWith(x.Key, StringComparison.Ordinal)) { b = x.Value; break; }
                    l.Add(new Paket { yol = f, grup = b });
                }
            }
            return l;
        }

        public static PaketListesi Yaz(List<Paket> paketler, string durumKaydi, string adres, Dictionary<string, List<string>> bag)
        {
            string platform = EditorUserBuildSettings.activeBuildTarget.ToString(), ic = Path.GetFullPath(Addressables.BuildPath).Replace('\\', '/') + "/";
            string ad = Environment.GetEnvironmentVariable("SC_ICERIK_AD"); if (string.IsNullOrEmpty(ad)) ad = PlayerSettings.bundleVersion;
            var l = new PaketListesi { ad = ad, unity = Application.unityVersion, platform = platform, adres = adres, katalog = "catalog.bin" };
            var yol = new Dictionary<string, string>();
            void Ekle(string f, string grup)
            {
                if (!File.Exists(f)) throw new FileNotFoundException("Üretilen paket bulunamadı: " + f);
                string n = Path.GetFileName(f), t = Path.GetFullPath(f).Replace('\\', '/'); if (yol.ContainsKey(n)) return;
                bool yerel = t.StartsWith(ic, StringComparison.OrdinalIgnoreCase);
                l.dosyalar.Add(n, new PaketListesi.Dosya { ad = n, boyut = new FileInfo(f).Length, sha = PaketListesi.Ozet(f), grup = grup, yerel = yerel, yol = yerel ? t.Substring(ic.Length) : "" });
                yol[n] = f;
            }
            foreach (var b in paketler) Ekle(b.yol, b.grup);
            Ekle(Path.Combine(Addressables.BuildPath, "catalog.bin"), "Katalog");
            foreach (var g in l.dosyalar.Values.Select(d => d.grup).Distinct()) if (IcerikTablosu.Uzak(g)) l.istege.Add(g);
            foreach (var x in bag) if (l.istege.Contains(x.Key)) l.bag[x.Key] = x.Value.Where(l.istege.Contains).ToList();
            l.surum = l.Kimlik();
            string metin = l.Yaz();
            PaketListesi.Oku(metin);    // telefonun kabul etmeyeceği liste pakete girmesin
            File.WriteAllText(Path.Combine(Addressables.BuildPath, PaketListesi.DosyaAdi), metin);
            Debug.Log($"[SonCephe] İçerik {l.surum}: {l.dosyalar.Count} dosya, {l.dosyalar.Values.Sum(d => d.boyut) / 1048576f:0.0} MB; uygulamada {l.dosyalar.Values.Where(d => d.yerel).Sum(d => d.boyut) / 1048576f:0.0} MB\n" +
                string.Join("\n", l.dosyalar.Values.GroupBy(d => d.grup).OrderByDescending(g => g.Sum(d => d.boyut)).Select(g => $"  {g.Key}: {g.Count()} paket, {g.Sum(d => d.boyut) / 1048576f:0.0} MB")));

            if (adres.Length > 0)
            {
                string k = Cikis + "/" + platform, dk = k + "/dosya"; Directory.CreateDirectory(dk);
                foreach (var d in l.dosyalar.Values) { string h = dk + "/" + d.DepoAdi; if (!File.Exists(h) || new FileInfo(h).Length != d.boyut) File.Copy(yol[d.ad], h, true); }
                if (!string.IsNullOrEmpty(durumKaydi) && File.Exists(durumKaydi)) File.Copy(durumKaydi, Cikis + "/" + platform + "_addressables_content_state.bin", true);
                File.WriteAllText(k + "/" + PaketListesi.DosyaAdi, metin);   // liste en son: yarım klasör yeni sürüm gibi görünmez
            }
            return l;
        }
    }
}
