using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Paket öncesi denetim: silah, araç, eşya ve ses katalogları ile içe aktarma ayarları (SCDenetim çağırır).</summary>
    public static class SCWebSilahDenetim
    {
        const string KOK = SCPaths.Root + "/Art/Web";

        [WebDenetim]
        static void Katalog(List<string> sorunlar) => WebKatalogKontrol.Hepsi(KOK, sorunlar);

        [WebDenetim]
        static void Sesler(List<string> sorunlar)
        {
            foreach (var g in AssetDatabase.FindAssets("t:AudioClip", new[] { KOK + "/Ses" }))
            {
                string y = AssetDatabase.GUIDToAssetPath(g); var ai = AssetImporter.GetAtPath(y) as AudioImporter; if (ai == null) continue;
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(y); if (c == null || c.length <= 0f) { sorunlar.Add(y + ": ses açılmadı"); continue; }
                foreach (var p in new[] { "Android", "iOS" })
                {
                    var s = ai.GetOverrideSampleSettings(p);   // kural: SCMobilIceAktarma.Ses (kısa ADPCM, uzun Vorbis, müzik diskten akar)
                    if (!ai.ContainsSampleSettingsOverride(p) || c.length > 9f && s.loadType == AudioClipLoadType.DecompressOnLoad || s.loadType == AudioClipLoadType.DecompressOnLoad && s.compressionFormat != AudioCompressionFormat.ADPCM)
                        sorunlar.Add(y + " → " + p + ": ses ayarı uygun değil (" + s.loadType + "/" + s.compressionFormat + ", " + c.length.ToString("0") + " sn)");
                }
            }
        }

        [WebDenetim]
        static void Desenler(List<string> sorunlar)
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { KOK + "/Desen" }))
            {
                string y = AssetDatabase.GUIDToAssetPath(g), ad = Path.GetFileNameWithoutExtension(y); if (!y.EndsWith(".png") || ad.StartsWith("Efekt_Atlas") || ad == "Kelebek") continue;
                if (AssetImporter.GetAtPath(y) is TextureImporter ti && (ti.wrapMode != TextureWrapMode.Mirror || ti.alphaIsTransparency)) sorunlar.Add(y + ": desen dokusu aynalı sarmıyor");
            }
            foreach (var (ad, sh) in new[] { ("Silah_Desen", "SonCephe/Desen"), ("Silah_Desen_N", "SonCephe/Desen"), ("Silah_Desen_M", "SonCephe/Desen"), ("Silah_Desen_NM", "SonCephe/Desen"), ("Arac_Kul", "Universal Render Pipeline/Lit") })
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(KOK + "/Malzeme/" + ad + ".mat");
                if (m == null || m.shader == null || m.shader.name != sh) sorunlar.Add(KOK + "/Malzeme/" + ad + ".mat: gölgelendirici " + sh + " değil");
            }
        }
    }
}
