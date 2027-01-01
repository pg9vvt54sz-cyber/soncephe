using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Web.Arayuz.Sahneler;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Yeni lobinin prefabı: 3B lobi, garaj ve önizlemeler. İçerik çalışırken Addressables'tan gelir. Prefabı tek lobi sahnesine (Web_Lobi) OyunSahneKurulumu koyar.
    /// </summary>
    public static class LobiKurulumu
    {
        const string Prefab = "Assets/SonCephe/Prefabs/Web/WebLobi.prefab", Web = "Assets/SonCephe/Art/Web/";
        static readonly string[] Malzemeler = { "Lobi_Arka", "Lobi_Golge", "Lobi_Isilti", "Garaj_Hale", "Garaj_Yansima", "Onizleme_Ton", "Rozet_Resim" };
        static readonly string[] Resimler = { "Arayuz/Lobi/lobi_hangar", "Arayuz/Lobi/tas_hangar", "Arayuz/Lobi/profil_hangar", "Arayuz/Lobi/profil_dolap", "Arayuz/Lobi/profil_kaide", "Arayuz/Rutbe/rozet4" };
        static readonly string[] Modeller = { "Rozet_bronz", "Rozet_gumus", "Rozet_altin", "Rozet_platin", "Rozet_asusta", "Rozet_ashakim", "Rozet_kanat" };

        [WebKurulum(800, "Lobi prefabı")]
        static void Kur(StringBuilder gunluk)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Prefab));
            var o = new GameObject("LobiSahnesi"); GameObject p; try { o.AddComponent<LobiSahnesi>(); o.AddComponent<GarajSahnesi>(); o.AddComponent<OnizlemeSahnesi>(); p = PrefabUtility.SaveAsPrefabAsset(o, Prefab); } finally { UnityEngine.Object.DestroyImmediate(o); }
            if (p == null) throw new InvalidOperationException("prefab yazılamadı: " + Prefab);
            gunluk.AppendLine("Lobi: " + Prefab);
        }

        [WebDenetim]
        static void Denetle(List<string> sorunlar)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab); if (p == null) sorunlar.Add(Prefab + ": prefab üretilmemiş"); else if (p.GetComponent<LobiSahnesi>() == null || p.GetComponent<GarajSahnesi>() == null || p.GetComponent<OnizlemeSahnesi>() == null) sorunlar.Add(Prefab + ": sahne bileşeni eksik");
            foreach (var a in Malzemeler) { var m = AssetDatabase.LoadAssetAtPath<Material>(Web + "Malzeme/" + a + ".mat"); if (m == null) sorunlar.Add(Web + "Malzeme/" + a + ".mat: yok"); else if (m.shader == null || m.shader.name.IndexOf("Error", StringComparison.Ordinal) >= 0 || !m.shader.isSupported) sorunlar.Add(Web + "Malzeme/" + a + ".mat: gölgelendirici çalışmıyor"); }
            foreach (var a in Resimler) if (AssetDatabase.LoadAssetAtPath<Texture2D>(Web + a + ".png") == null && AssetDatabase.LoadAssetAtPath<Texture2D>(Web + a + ".jpg") == null) sorunlar.Add(Web + a + ": resim yok");
            foreach (var a in Modeller) if (AssetDatabase.LoadAssetAtPath<GameObject>(Web + "Esya/" + a + ".glb") == null) sorunlar.Add(Web + "Esya/" + a + ".glb: model yok");
            // lobideki duruş ve hareketlerin klipleri: {ad, dosya, klip}
            foreach (var d in LobiKlipleri.Durumlar) { bool v = false; foreach (var x in AssetDatabase.LoadAllAssetsAtPath(Web + "Klip/" + d[1] + ".glb")) if (x is AnimationClip c && c.name == d[2]) v = true; if (!v) sorunlar.Add(Web + "Klip/" + d[1] + ".glb: " + d[2] + " klibi yok"); }
        }
    }
}
