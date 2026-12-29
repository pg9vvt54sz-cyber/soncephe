using System.Collections.Generic;
using SonCephe.Web.Arac;
using SonCephe.Web.Surus;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Paket öncesi denetim: sürüş, ağır silah ve atlayışın görselleri ile tabloları (SCDenetim çağırır).</summary>
    public static class SCWebSurusDenetim
    {
        const string KOK = SCPaths.Root + "/Art/Web/";
        static readonly (string dosya, string[] dugum)[] Modeller =
        {
            ("Agir/Havan", new[] { "Duran", "Namlu", "Ayak", "Sandik", "Uzak_Duran", "Uzak_Namlu" }), ("Agir/Obus", new[] { "Duran", "Namlu", "Kama", "Kundak", "Besik", "Uzak_Duran", "Uzak_Namlu" }), ("Agir/Obus_Kasa", new[] { "Kasa", "Uzak_Kasa" }),
            ("Agir/Havan_Mermi", new[] { "Mermi" }), ("Agir/Obus_Mermi", new[] { "Mermi" }), ("Agir/Tank_Mermi", new[] { "Mermi", "Iz" }), ("Agir/Hucum_Fuze", new[] { "Govde" }), ("Agir/Ucak_Bombasi", new[] { "Govde" }), ("Agir/Tank_Yarik", new[] { "Yarik" }), ("Agir/Tank_Kubbe", new[] { "Kubbe" }),
            ("Ucus/Bekleme", new[] { "Zemin", "Pist", "Cizgi", "Duvar", "Hedef", "Masa" }),
        };
        static readonly (string ad, string golge)[] Malzemeler = { ("Alev", "SurusAlev"), ("Asinma", "SurusAsinma"), ("FuzeIzi", "HucumIzi"), ("Iz", "SurusIz"), ("Nisan", "SurusNisan"), ("Parca", "SurusParca"), ("Serit", "SurusSerit"), ("TankKes", "TankKes"), ("Toprak", "HucumToprak") };

        [WebDenetim]
        static void Gorseller(List<string> sorunlar)
        {
            foreach (var (d, L) in Modeller) { var g = AssetDatabase.LoadAssetAtPath<GameObject>(KOK + d + ".glb"); if (g == null) { sorunlar.Add(KOK + d + ".glb: model yok"); continue; } foreach (var a in L) if (!Var(g.transform, a)) sorunlar.Add(KOK + d + ".glb: '" + a + "' parçası yok"); }
            foreach (var (a, s) in Malzemeler) { var m = AssetDatabase.LoadAssetAtPath<Material>(KOK + "Malzeme/Surus_" + a + ".mat"); if (m == null || m.shader == null || m.shader.name != "SonCephe/" + s) sorunlar.Add(KOK + "Malzeme/Surus_" + a + ".mat: gölgelendirici SonCephe/" + s + " değil"); }
        }
        static bool Var(Transform t, string ad) { if (t.name == ad) return true; for (int i = 0; i < t.childCount; i++) if (Var(t.GetChild(i), ad)) return true; return false; }

        [WebDenetim]
        static void Tablolar(List<string> sorunlar)
        {
            string Metin(string a) { var t = AssetDatabase.LoadAssetAtPath<TextAsset>(KOK + "Veri/" + a + ".json"); if (t == null) sorunlar.Add(KOK + "Veri/" + a + ".json yok"); return t != null ? t.text : null; }
            string ar = Metin("araclar"), su = Metin("surus"), be = Metin("bekleme"); if (ar == null || su == null || be == null) return; AracVeri.Kur(ar); SurusVeri.Kur(su); BeklemeVeri.Kur(be);
            foreach (var b in AracVeri.Hepsi) if (SurusVeri.Bul(b.id) == null) sorunlar.Add("Veri/surus.json: " + b.id + " ölçüsü yok"); if (BeklemeVeri.Kutular.Count < 50 || BeklemeVeri.Masalar.Count == 0) sorunlar.Add("Veri/bekleme.json: kutular ya da masalar eksik");
        }
    }
}
