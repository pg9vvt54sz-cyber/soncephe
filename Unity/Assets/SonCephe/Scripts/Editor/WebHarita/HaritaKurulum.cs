using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Map;
using SonCephe.Web.Harita;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Haritaların kodla çizilen parçalarının malzemeleri: web'den dökülen Veri/harita_malzeme_&lt;ad&gt;.json → Art/Web/Harita/Malzeme/*.mat + Harita/malzemeler_&lt;ad&gt;.asset.
    /// Haritanın kendisi çalışırken HaritaDunyasi.Yukle ile kurulur; tek "Oyun" sahnesi bütün haritalara yeter, harita başına sahne gerekmez.
    /// </summary>
    public static class HaritaKurulum
    {
        const string Kok = SCPaths.Root + "/Art/Web/", Mal = Kok + "Harita/Malzeme/";
        public static readonly string[] Haritalar = { "ambar", "arena", "egitim", "canakkale", "ada" };

        [WebKurulum(120, "Harita malzemeleri")]
        static void Kur(StringBuilder gunluk)
        {
            if (!Directory.Exists(Mal)) { Directory.CreateDirectory(Mal); AssetDatabase.Refresh(); }
            foreach (string yol in Directory.GetFiles(Kok + "Veri", "harita_malzeme_*.json").OrderBy(x => x, System.StringComparer.Ordinal))
            {
                string ad = Path.GetFileNameWithoutExtension(yol).Substring("harita_malzeme_".Length); var j = SCJson.O(SCJson.Parse(File.ReadAllText(yol))); var adlar = new List<string>(); var L = new List<Material>();
                foreach (var kv in j) { adlar.Add(kv.Key); L.Add(Malzeme(ad + "_" + kv.Key, SCJson.O(kv.Value))); }
                string hedef = Kok + "Harita/malzemeler_" + ad + ".asset"; var v = AssetDatabase.LoadAssetAtPath<HaritaMalzemeleri>(hedef); bool yeni = v == null; if (yeni) v = ScriptableObject.CreateInstance<HaritaMalzemeleri>();
                if (yeni || !v.adlar.SequenceEqual(adlar) || !v.malzemeler.SequenceEqual(L)) { v.adlar = adlar.ToArray(); v.malzemeler = L.ToArray(); if (yeni) AssetDatabase.CreateAsset(v, hedef); else EditorUtility.SetDirty(v); }
                gunluk.AppendLine($"Harita malzemeleri: {ad}, {L.Count} malzeme");
            }
        }

        static readonly string[] Gecisler = { "ShadowCaster", "DepthOnly", "DepthNormals" };
        static Material Malzeme(string ad, Dictionary<string, object> o)
        {
            string g = SCJson.S(SCJson.Get(o, "g")), yol = Mal + ad + ".mat"; var sh = AssetDatabase.LoadAssetAtPath<Shader>(SCPaths.Root + "/Art/Shaders/Harita/SC_" + g + ".shader");
            if (sh == null) throw new FileNotFoundException("gölgelendirici yok: SC_" + g + ".shader (" + ad + ")");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol); if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, yol); } else if (m.shader != sh) m.shader = sh;
            m.enableInstancing = true; m.shaderKeywords = SCJson.L(SCJson.Get(o, "anahtar")).Select(x => SCJson.S(x)).ToArray();
            foreach (var kv in SCJson.O(SCJson.Get(o, "sayi")) ?? new Dictionary<string, object>()) m.SetFloat(kv.Key, SCJson.F(kv.Value));
            foreach (string k in new[] { "renk", "vek" }) foreach (var kv in SCJson.O(SCJson.Get(o, k)) ?? new Dictionary<string, object>()) { var d = HaritaPaketi.Dizi(kv.Value); var c = new Vector4((float)d[0], (float)d[1], (float)d[2], d.Length > 3 ? (float)d[3] : 1f); if (k == "renk") { Color q = c; m.SetColor(kv.Key, q.gamma); } else m.SetVector(kv.Key, c); } // renkler dosyada doğrusal
            foreach (var kv in SCJson.O(SCJson.Get(o, "doku")) ?? new Dictionary<string, object>()) m.SetTexture(kv.Key, Doku(SCJson.S(kv.Value), ad));
            foreach (string p in Gecisler) m.SetShaderPassEnabled(p, true); foreach (var p in SCJson.L(SCJson.Get(o, "gecisKapali"))) m.SetShaderPassEnabled(SCJson.S(p), false);
            if (SCJson.Get(o, "sira") != null) m.renderQueue = SCJson.I(SCJson.Get(o, "sira")); EditorUtility.SetDirty(m); return m;
        }
        static Texture Doku(string ad, string kim)
        {
            foreach (string f in new[] { "Dokular/" + ad + ".jpg", "Dokular/" + ad + ".png", ad + ".jpg", ad + ".png", ad + ".asset" }) { var t = AssetDatabase.LoadAssetAtPath<Texture>(Kok + f); if (t != null) return t; }
            throw new FileNotFoundException("harita dokusu yok: " + ad + " (" + kim + ")");
        }

        [WebDenetim]
        static void Denetle(List<string> sorunlar)
        {
            foreach (string a in Haritalar)
            {
                bool buyuk = a == "canakkale" || a == "ada";
                foreach (string f in new[] { "Veri/harita_" + a + ".bytes", "Harita/mini_" + a + ".jpg", "Harita/kart_" + a + ".jpg", buyuk ? "Harita/malzemeler_" + a + ".asset" : "Harita/" + a + ".glb" }) if (AssetDatabase.LoadMainAssetAtPath(Kok + f) == null) sorunlar.Add(Kok + f + ": harita dosyası yok (Tools/Aktarim/is_harita*.mjs)");
            }
            foreach (string f in new[] { "canakkale_nesne", "canakkale_bitki", "canakkale_yangin", "ada_nesne", "ada_bitki", "ada_uzak" }) if (AssetDatabase.LoadMainAssetAtPath(Kok + "Veri/harita_" + f + ".bytes") == null) sorunlar.Add(Kok + "Veri/harita_" + f + ".bytes: büyük haritanın akış paketi yok (is_canakkale.mjs, is_ada.mjs)");
            if (Directory.GetFiles(Kok + "Veri", "harita_ada_e*_*.bytes").Length == 0) sorunlar.Add("Karayel Adası'nın ev hücreleri yok (is_ada.mjs)");
            foreach (string f in new[] { "Veri/ortam_oda.bytes", "Veri/harita_kapi.bytes", "Veri/harita_katalog.json", "Harita/malzemeler_ortak.asset" }) if (AssetDatabase.LoadMainAssetAtPath(Kok + f) == null) sorunlar.Add(Kok + f + ": haritaların ortak dosyası yok");
            foreach (string id in AssetDatabase.FindAssets("t:HaritaMalzemeleri", new[] { SCPaths.Root + "/Art/Web/Harita" }))
            {
                string y = AssetDatabase.GUIDToAssetPath(id); var v = AssetDatabase.LoadAssetAtPath<HaritaMalzemeleri>(y);
                for (int i = 0; i < v.adlar.Length; i++) { var m = v.malzemeler[i]; if (m == null) sorunlar.Add(y + " → " + v.adlar[i] + ": malzeme yok"); else if (ShaderUtil.ShaderHasError(m.shader)) sorunlar.Add(y + " → " + v.adlar[i] + ": gölgelendirici derlenmiyor (" + m.shader.name + ")"); }
            }
        }
    }
}
