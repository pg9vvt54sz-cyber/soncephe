using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Harita dokularının içe aktarma ayrıcalıkları (Art/Web/Dokular): &lt;özet&gt;_Veri doğrusal sayı taşır (sRGB değil); adında _Dizi&lt;n&gt; geçen doku alt alta n katmandır (_Dizi&lt;n&gt;k&lt;s&gt;: s sütunlu döşeme, soldan sağa ve yukarıdan aşağıya) ve Texture2DArray olur;
    /// 2048'den büyük kaynak (havadan görünüş) küçültülmez. Öteki dokular SCImportPostprocessor kuralında kalır.
    /// </summary>
    public sealed class HaritaDokuAyari : AssetPostprocessor
    {
        const string Kok = SCPaths.Root + "/Art/Web/Dokular/";
        public override int GetPostprocessOrder() => 200;   // genel doku kuralından sonra
        public override uint GetVersion() => 2;             // kural değişince artır: buluttaki eski Library yeniden içe aktarılsın

        static int Katman(string yol) => Katman(yol, out _);
        static int Katman(string yol, out int sutun)
        {
            sutun = 1; string f = Path.GetFileNameWithoutExtension(yol); int i = f.LastIndexOf("_Dizi", System.StringComparison.Ordinal); if (i <= 0) return 0; var p = f.Substring(i + 5).Split('k'); if (p.Length > 2 || !int.TryParse(p[0], out int n)) return 0; if (p.Length == 2 && !int.TryParse(p[1], out sutun)) return 0; return n;
        }
        static bool VeriMi(string yol) { string f = Path.GetFileNameWithoutExtension(yol); return f.EndsWith("_Veri", System.StringComparison.Ordinal) || f.Contains("_Veri_Dizi"); }
        /// <summary>Bu dokunun ayarını burası mı yönetiyor? (SCPerformansKurulumu genel kuralla üstüne yazmaz.)</summary>
        public static bool Ozel(string yol, TextureImporter ti)
        {
            if (!yol.StartsWith(Kok, System.StringComparison.Ordinal)) return false; if (Katman(yol) > 0 || VeriMi(yol)) return true;
            ti.GetSourceTextureWidthAndHeight(out int w, out int h); return Mathf.Max(w, h) > 2048;
        }

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter; if (!Ozel(assetPath, ti)) return;
            int n = Katman(assetPath, out int sutun); bool veri = VeriMi(assetPath); int en = n > 0 ? 8192 : 4096;
            ti.npotScale = TextureImporterNPOTScale.None;   // en yakın ikinin kuvvetine çekilirse dizinin katmanları kayar, sayı dokuları bozulur
            ti.maxTextureSize = en; SCMobilIceAktarma.Doku(ti, veri ? SCMobilIceAktarma.Kalite.Yuksek : SCMobilIceAktarma.Kalite.Normal, en);
            if (veri) { ti.textureType = TextureImporterType.Default; ti.sRGBTexture = false; ti.alphaIsTransparency = false; ti.alphaSource = TextureImporterAlphaSource.FromInput; }
            if (n == 0) return;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.textureShape = TextureImporterShape.Texture2DArray; s.flipbookColumns = sutun; s.flipbookRows = n / sutun; s.alphaIsTransparency = false; s.wrapMode = TextureWrapMode.Repeat; s.streamingMipmaps = false; ti.SetTextureSettings(s); // doku dizisi akışa girmez
        }

        /// <summary>Dizinin katmanı ve sayı dokusu kaynağındaki boyda mı? Ölçeklenirse zemin katmanları birbirine karışır.</summary>
        [WebDenetim]
        static void Denetle(System.Collections.Generic.List<string> sorunlar)
        {
            foreach (var g in AssetDatabase.FindAssets("", new[] { Kok.TrimEnd('/') }))
            {
                string y = AssetDatabase.GUIDToAssetPath(g); if (!(AssetImporter.GetAtPath(y) is TextureImporter ti) || !Ozel(y, ti)) continue;
                ti.GetSourceTextureWidthAndHeight(out int w, out int h); int n = Katman(y, out int su); var t = AssetDatabase.LoadAssetAtPath<Texture>(y);
                if (n > 0 && (!(t is Texture2DArray a) || a.depth != n || n % su != 0 || w % su != 0 || h % (n / su) != 0 || a.width != w / su || a.height != h / (n / su))) sorunlar.Add(y + ": " + n + " katmanlı doku dizisi olmadı ya da ölçeklendi");
                else if (n == 0 && (t == null || t.width != w || t.height != h)) sorunlar.Add(y + ": kaynağındaki boyda değil (" + w + "x" + h + " olmalı)");
            }
        }
    }
}
