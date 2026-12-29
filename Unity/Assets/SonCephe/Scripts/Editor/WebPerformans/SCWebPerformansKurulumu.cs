using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Web.Performans;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.EditorTools
{
    /// <summary>Web performans katmanının varlıkları: renk hacmi profili ve ısıtılacak varyant listesi. Tekrar çalıştırılabilir; içerik paketlenmeden önce (sıra 850) çalışır.</summary>
    public static class SCWebPerformansKurulumu
    {
        const string Hacim = SCPaths.Root + "/Resources/" + RenkYonetici.ProfilYolu + ".asset";
        const string Liste = SCPaths.Root + "/Art/Web/Performans/Varyantlar.shadervariants";   // adresi "Performans/Varyantlar": gölgelendiricisi modellerle aynı pakettendir

        [WebKurulum(850, "Performans: renk hacmi ve varyant listesi")]
        public static void Kur(StringBuilder log) { HacimKur(log); VaryantKur(log); }

        static void HacimKur(StringBuilder log)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Hacim));
            var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(Hacim); bool yeni = p == null;
            if (yeni) { p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, Hacim); }
            RenkYonetici.ProfilKur(p, out _, out _);
            foreach (var c in p.components) if (!AssetDatabase.Contains(c)) { c.name = c.GetType().Name; AssetDatabase.AddObjectToAsset(c, p); }
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssetIfDirty(p);
            log.AppendLine("Renk hacmi: " + Hacim + (yeni ? " oluşturuldu." : " güncel."));
        }

        // sahnede birlikte açılan genel anahtarlar: gölgesiz / tek kaskad / kaskadlı, ek ışıklı, sisli
        static readonly string[][] s_Genel =
        {
            new[] { "_MAIN_LIGHT_SHADOWS" }, new[] { "_MAIN_LIGHT_SHADOWS_CASCADE" }, new[] { "_MAIN_LIGHT_SHADOWS", "_ADDITIONAL_LIGHTS" }, new[] { "_MAIN_LIGHT_SHADOWS_CASCADE", "_ADDITIONAL_LIGHTS" },
            new[] { "_MAIN_LIGHT_SHADOWS_CASCADE", "_ADDITIONAL_LIGHTS", "_SHADOWS_SOFT" },
        };
        static readonly string[] s_Sis = { null, "FOG_LINEAR" };   // oyunda yalnız doğrusal sis var (HaritaIsik); pakette de yalnız o kalır (GraphicsSettings)

        static void VaryantKur(StringBuilder log)
        {
            var kok = new List<string>(); foreach (var k in new[] { SCPaths.Root + "/Art/Web", SCPaths.Root + "/Resources" }) if (AssetDatabase.IsValidFolder(k)) kok.Add(k);
            if (kok.Count == 0) return;
            var gorulen = new HashSet<string>(); var liste = new ShaderVariantCollection { hideFlags = HideFlags.DontUnloadUnusedAsset }; int yok = 0, sayac = 0;   // bellek boşaltılırken liste silinmesin
            foreach (var g in AssetDatabase.FindAssets("t:Material", kok.ToArray()))
            {
                if ((++sayac & 63) == 0) EditorUtility.UnloadUnusedAssetsImmediate();   // bütün modeller açılıyor: derleme makinesinin belleği dolmasın
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(g)))   // GLB'nin içindeki malzemeler de
                {
                    if (!(o is Material m) || m.shader == null || m.shader.name.StartsWith("Hidden/")) continue;
                    var ad = new List<string>(m.shaderKeywords); ad.Sort(System.StringComparer.Ordinal);
                    if (!gorulen.Add(m.shader.name + (m.enableInstancing && AssetDatabase.GetAssetPath(m).Contains("/Harita/Malzeme/") ? "|o|" : "|") + string.Join(" ", ad))) continue;
                    // kodla çizilen harita parçaları örneklemeli çizilir (Graphics.RenderMeshInstanced): ayrı varyanttır
                    bool ornekli = m.enableInstancing && AssetDatabase.GetAssetPath(m).Contains("/Harita/Malzeme/"); foreach (bool orn in ornekli ? new[] { false, true } : new[] { false }) foreach (var genel in s_Genel) foreach (var sis in s_Sis)
                    {
                        var L = new List<string>(ad); L.AddRange(genel); if (sis != null) L.Add(sis); if (orn) L.Add("INSTANCING_ON");
                        if (!Ekle(liste, m.shader, PassType.ScriptableRenderPipeline, L)) yok++;
                    }
                    if (!Ekle(liste, m.shader, PassType.ShadowCaster, ad)) yok++; if (ornekli && !Ekle(liste, m.shader, PassType.ShadowCaster, new List<string>(ad) { "INSTANCING_ON" })) yok++;
                }
            }
            EditorUtility.UnloadUnusedAssetsImmediate(); liste.hideFlags = HideFlags.None;
            if (liste.variantCount == 0) { Object.DestroyImmediate(liste); log.AppendLine("Varyant listesi: malzeme yok, üretilmedi."); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(Liste));
            var eski = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Liste);
            if (eski == null) AssetDatabase.CreateAsset(liste, Liste);
            else { int v = liste.variantCount; liste.name = eski.name; EditorUtility.CopySerialized(liste, eski); Object.DestroyImmediate(liste); EditorUtility.SetDirty(eski); AssetDatabase.SaveAssetIfDirty(eski); liste = eski; if (eski.variantCount != v) log.AppendLine("  uyarı: varyant sayısı beklenenden farklı"); }
            log.AppendLine($"Varyant listesi: {gorulen.Count} malzeme türü, {liste.variantCount} varyant ({yok} birleşim o gölgelendiricide yok).");
        }

        /// <summary>Gölgelendiricide bulunmayan birleşimde Unity ArgumentException atar: o birleşim listeye girmez.</summary>
        static bool Ekle(ShaderVariantCollection l, Shader s, PassType g, List<string> k)
        {
            try { l.Add(new ShaderVariantCollection.ShaderVariant(s, g, k.ToArray())); return true; }
            catch (System.ArgumentException) { return false; }
        }

        [WebDenetim]
        public static void Denetle(List<string> sorun)
        {
            var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(Hacim);
            if (p == null || !p.Has<Tonemapping>() || !p.Has<ColorLookup>()) sorun.Add(Hacim + " → renk hacmi eksik: ton eşleme varyantı pakete girmez, renkler web'den farklı olur");
            var gorulen = new HashSet<Object>(); int cur = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                var a = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
                if (a == null) sorun.Add("ProjectSettings/QualitySettings → " + QualitySettings.names[i] + " düzeyinin URP varlığı yok");
                else if (!gorulen.Add(a)) sorun.Add("ProjectSettings/QualitySettings → " + a.name + " birden çok düzeyde: MSAA ve gölge varyantları eksik kalır");
            }
            QualitySettings.SetQualityLevel(cur, false);
        }
    }
}
