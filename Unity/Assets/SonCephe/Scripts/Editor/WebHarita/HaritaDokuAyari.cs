using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Harita dokularının içe aktarma ayrıcalıkları (Art/Web/Dokular): &lt;özet&gt;_Veri doğrusal sayı taşır (sRGB değil); &lt;özet&gt;_Dizi&lt;n&gt; alt alta n katmandır ve Texture2DArray olur;
    /// 2048'den büyük kaynak (havadan görünüş) küçültülmez. Öteki dokular SCImportPostprocessor kuralında kalır.
    /// </summary>
    public sealed class HaritaDokuAyari : AssetPostprocessor
    {
        const string Kok = SCPaths.Root + "/Art/Web/Dokular/";
        public override int GetPostprocessOrder() => 200;   // genel doku kuralından sonra

        static int Katman(string yol) { string f = Path.GetFileNameWithoutExtension(yol); int i = f.LastIndexOf("_Dizi", System.StringComparison.Ordinal); return i > 0 && int.TryParse(f.Substring(i + 5), out int n) ? n : 0; }
        /// <summary>Bu dokunun ayarını burası mı yönetiyor? (SCPerformansKurulumu genel kuralla üstüne yazmaz.)</summary>
        public static bool Ozel(string yol, TextureImporter ti)
        {
            if (!yol.StartsWith(Kok, System.StringComparison.Ordinal)) return false; if (Katman(yol) > 0 || Path.GetFileNameWithoutExtension(yol).EndsWith("_Veri", System.StringComparison.Ordinal)) return true;
            ti.GetSourceTextureWidthAndHeight(out int w, out int h); return Mathf.Max(w, h) > 2048;
        }

        void OnPreprocessTexture()
        {
            var ti = (TextureImporter)assetImporter; if (!Ozel(assetPath, ti)) return;
            string f = Path.GetFileNameWithoutExtension(assetPath); int n = Katman(assetPath); bool veri = f.EndsWith("_Veri", System.StringComparison.Ordinal); int en = n > 0 ? 8192 : 4096;
            ti.maxTextureSize = en; SCMobilIceAktarma.Doku(ti, veri ? SCMobilIceAktarma.Kalite.Yuksek : SCMobilIceAktarma.Kalite.Normal, en);
            if (veri) { ti.textureType = TextureImporterType.Default; ti.sRGBTexture = false; ti.alphaIsTransparency = false; ti.alphaSource = TextureImporterAlphaSource.FromInput; }
            if (n == 0) return;
            var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.textureShape = TextureImporterShape.Texture2DArray; s.flipbookColumns = 1; s.flipbookRows = n; s.alphaIsTransparency = false; s.wrapMode = TextureWrapMode.Repeat; s.streamingMipmaps = false; ti.SetTextureSettings(s); // doku dizisi akışa girmez
        }
    }
}
