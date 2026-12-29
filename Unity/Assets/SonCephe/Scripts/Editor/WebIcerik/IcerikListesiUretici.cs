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

        public static PaketListesi Yaz(AddressablesPlayerBuildResult r, string adres, Dictionary<string, List<string>> bag)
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
            foreach (var b in r.AssetBundleBuildResults)
            {
                string g = b.SourceAssetGroup != null ? b.SourceAssetGroup.Name : IcerikTablosu.GrupAdi(IcerikTablosu.Ortak);
                Ekle(b.FilePath, g.StartsWith("SC_") ? g.Substring(3) : g);
            }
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
                if (!string.IsNullOrEmpty(r.ContentStateFilePath) && File.Exists(r.ContentStateFilePath)) File.Copy(r.ContentStateFilePath, Cikis + "/" + platform + "_addressables_content_state.bin", true);
                File.WriteAllText(k + "/" + PaketListesi.DosyaAdi, metin);   // liste en son: yarım klasör yeni sürüm gibi görünmez
            }
            return l;
        }
    }
}
