// Addressables paketleme planı: ortak kaynak kopyalanmaz, uzak birimlerin kaynağı uygulamaya girmez, yeni dosya eklenince öbür paketler değişmez.
// İsteğe bağlı değişken: Art/Web klasörü (gerçek dosya listesi; bağımlılık olarak GLB'nin doku yolları okunur).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.EditorTools;
using SonCephe.Web;

static class PaketPlaniTesti
{
    static int s_Kotu, s_N;
    static void Bak(bool ok, string ad) { s_N++; if (!ok) { s_Kotu++; Console.WriteLine("  KALDI: " + ad); } }
    const string K = "Assets/SonCephe/Art/Web/";
    static string Tur(string y) => y.EndsWith(".glb") || y.EndsWith(".prefab") ? "GameObject" : y.EndsWith(".unity") ? "SceneAsset" : y.EndsWith(".png") || y.EndsWith(".jpg") ? "Texture2D" : y.EndsWith(".json") || y.EndsWith(".bytes") ? "TextAsset" : Path.GetExtension(y);

    static int Main(string[] a)
    {
        var B = new Dictionary<string, string[]>
        {
            [K + "Karakter/Ali.prefab"] = new[] { K + "Karakter/Ali.glb", "Assets/M/ortak.mat" }, [K + "Karakter/Ali.glb"] = new[] { K + "Dokular/ali.png", K + "Dokular/deri.png" },
            [K + "Karakter/Ahu.glb"] = new[] { K + "Dokular/deri.png" }, [K + "Silah/AKM.glb"] = new[] { K + "Dokular/metal.png", "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader" },
            [K + "Arac/jip.glb"] = new[] { K + "Dokular/metal.png", K + "Dokular/lastik.png" }, [K + "Harita/canakkale.unity"] = new[] { K + "Harita/canakkale.glb", K + "Dokular/lastik.png", K + "Arac/jip.glb" },
            [K + "Harita/canakkale.glb"] = new[] { K + "Dokular/kaya.png" }, [K + "Harita/ada.glb"] = new[] { K + "Dokular/kaya.png" }, [K + "Harita/arena.glb"] = new string[0], ["Assets/M/ortak.mat"] = new string[0],
            [K + "Klip/ali.glb"] = new string[0], [K + "Veri/harita_canakkale.bytes"] = new string[0], [K + "Veri/silahlar.json"] = new string[0], [K + "Harita/mini_canakkale.jpg"] = new string[0],
            [K + "Dokular/ali.png"] = new string[0], [K + "Dokular/deri.png"] = new string[0], [K + "Dokular/metal.png"] = new string[0], [K + "Dokular/lastik.png"] = new string[0], [K + "Dokular/kaya.png"] = new string[0], [K + "Dokular/desen_adla.png"] = new string[0],
            ["Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader"] = new string[0], [K + "Yeni Klasör/Işık.png"] = new string[0],
        };
        IReadOnlyList<string> Bag(string y) => B.TryGetValue(y, out var l) ? l : Array.Empty<string>();
        var s = PaketPlani.Kur(K, B.Keys.Where(x => x.StartsWith(K)), Tur, Bag); var g = s.girisler.ToDictionary(x => x.yol);
        string Y(string y) => g.TryGetValue(y, out var x) ? x.birim + ":" + x.paket + ":" + x.adres : "yok";
        Bak(s.sorunlar.Count == 0 && s.uzakSorun.Count == 0, "sorunsuz: " + string.Join("|", s.sorunlar));
        Bak(Y(K + "Karakter/Ali.prefab") == "Karakter:karakter_ali:Karakter/Ali" && Y(K + "Karakter/Ali.glb") == "yok", "prefab modelin adresini alır");
        Bak(Y(K + "Klip/ali.glb") == "Klip:klip_ali:Klip/ali", "klip adresi"); Bak(Y(K + "Dokular/ali.png") == "Karakter:karakter_ali:Dokular/ali", "tek kullananın dokusu onun paketinde");
        Bak(g[K + "Dokular/deri.png"].birim == "Karakter" && g[K + "Dokular/deri.png"].paket.StartsWith("karakter_ortak_"), "aynı birimde ortak: " + Y(K + "Dokular/deri.png"));
        Bak(g[K + "Dokular/metal.png"].birim == "Ortak", "uygulama + uzak ortak: uygulamada"); Bak(g[K + "Dokular/lastik.png"].birim == "UzakOrtak" && g[K + "Dokular/kaya.png"].birim == "UzakOrtak", "yalnız uzakların ortağı uygulamaya girmez");
        Bak(g[K + "Veri/harita_canakkale.bytes"].birim == "Harita_Canakkale" && g[K + "Harita/mini_canakkale.jpg"].birim == "Harita" && g[K + "Harita/arena.glb"].birim == "Harita_Arena", "harita birimleri");
        Bak(g[K + "Dokular/desen_adla.png"].birim == "Doku", "adla yüklenen sahipsiz doku"); Bak(g["Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader"].paket == "ortak_golge", "shader tek pakette");
        Bak(!g.ContainsKey("Assets/M/ortak.mat"), "tek paketin malzemesi ayrıca yazılmaz"); Bak(Y(K + "Yeni Klasör/Işık.png") == "Yeni_klasor:yeni_klasor:Yeni Klasör/Işık" && s.notlar.Count == 1, "bilinmeyen klasör " + Y(K + "Yeni Klasör/Işık.png"));
        Bak(s.bag["Harita_Canakkale"].SetEquals(new[] { "Arac", "UzakOrtak" }) && s.bag["Harita_Ada"].SetEquals(new[] { "Arac", "UzakOrtak" }) && s.bag["Arac"].SetEquals(new[] { "UzakOrtak" }), "birimler arası bağ");
        foreach (var x in s.girisler) Bak(x.paket.All(c => c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '_'), "paket adı " + x.paket);
        var B2 = new Dictionary<string, string[]>(B) { [K + "Karakter/Can.glb"] = new[] { K + "Dokular/deri.png" }, [K + "Dokular/yeni.png"] = new string[0] }; IReadOnlyList<string> Bag2(string y) => B2.TryGetValue(y, out var l) ? l : Array.Empty<string>();
        var s2 = PaketPlani.Kur(K, B2.Keys.Where(x => x.StartsWith(K)).Reverse(), Tur, Bag2).girisler.ToDictionary(x => x.yol); Bak(s.girisler.All(x => s2[x.yol].paket == x.paket && s2[x.yol].birim == x.birim), "yeni dosya ve sıra öbürlerini değiştirmez");
        B[K + "Veri/silahlar.bytes"] = new string[0]; Bak(PaketPlani.Kur(K, B.Keys.Where(x => x.StartsWith(K)), Tur, Bag).sorunlar.Count == 1, "aynı ad aynı tür bildirilir");
        B[K + "Karakter/Ahu.glb"] = new[] { K + "Arac/jip.glb" }; Bak(PaketPlani.Kur(K, B.Keys.Where(x => x.StartsWith(K)), Tur, Bag).uzakSorun.Count == 1, "yerel içerik uzağa bağlanamaz");

        if (a.Length > 0 && Directory.Exists(a[0]))
        {
            string kok = Path.GetFullPath(a[0]).TrimEnd('/') + "/"; var L = Directory.GetFiles(kok, "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")).ToList();
            IReadOnlyList<string> Glb(string y) => y.EndsWith(".glb") ? new GlbBelge(File.ReadAllBytes(y)).DokuYollari().Select(u => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(y), u))).Distinct().ToList() : (IReadOnlyList<string>)Array.Empty<string>();
            var t = PaketPlani.Kur(kok, L, Tur, Glb); foreach (var x in t.sorunlar) { Bak(false, x); }
            Console.WriteLine("gerçek içerik: " + L.Count + " dosya, " + t.girisler.Select(x => x.paket).Distinct().Count() + " paket; " + string.Join(", ", t.girisler.GroupBy(x => x.birim).Select(x => x.Key + " " + x.Count() + " (" + x.Sum(q => new FileInfo(q.yol).Length) / 1048576 + " MB)")));
            foreach (var n in t.notlar) Console.WriteLine("  not: " + n);
        }
        Console.WriteLine("Paket planı: " + s_N + " denetim, " + s_Kotu + " hatalı"); return s_Kotu == 0 ? 0 : 1;
    }
}
