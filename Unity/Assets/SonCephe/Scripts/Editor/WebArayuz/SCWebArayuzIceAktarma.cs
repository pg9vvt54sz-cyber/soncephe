using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Arayüz resimleri (Art/Web/Arayuz, Resources/Arayuz): kenarı sarmaz, boyu 2'nin katına yuvarlanmaz, mip yalnız simge atlasında. Telefonda ASTC 4x4 (yazı ve ince çizgi bozulmasın).</summary>
    public class SCWebArayuzIceAktarma : AssetPostprocessor
    {
        public const string Kok = SCPaths.Root + "/Art/Web/Arayuz/", Yerel = SCPaths.Root + "/Resources/Arayuz/";
        public override int GetPostprocessOrder() => 60;
        public override uint GetVersion() => 3;

        const string Harita = SCPaths.Root + "/Art/Web/Harita/mini_";
        /// <summary>Haritanın kuşbakışı resmi: tam çözünürlüğünde kalır (varsayılan ayar 2048'e küçültür ve 2'nin katına yuvarlardı). Uzaktan bakışta titremesin diye mip'i vardır, akışa girmez.</summary>
        static void HaritaResmi(TextureImporter ti)
        {
            ti.textureType = TextureImporterType.Default; ti.textureShape = TextureImporterShape.Texture2D; ti.sRGBTexture = true; ti.alphaSource = TextureImporterAlphaSource.None; ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = FilterMode.Trilinear; ti.npotScale = TextureImporterNPOTScale.None;
            ti.mipmapEnabled = true; ti.mipMapBias = -.4f; ti.streamingMipmaps = false; ti.isReadable = false; ti.anisoLevel = 1; ti.maxTextureSize = 4096; ti.textureCompression = TextureImporterCompression.CompressedHQ;
            foreach (var p in new[] { "Android", "iPhone" }) { var a = ti.GetPlatformTextureSettings(p); a.overridden = true; a.maxTextureSize = 4096; a.format = TextureImporterFormat.ASTC_5x5; a.compressionQuality = 100; ti.SetPlatformTextureSettings(a); }
        }

        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith(Harita) && assetImporter is TextureImporter hr) { HaritaResmi(hr); return; }
            if (!assetPath.StartsWith(Kok) && !assetPath.StartsWith(Yerel) || !(assetImporter is TextureImporter ti)) return;
            bool atlas = assetPath.EndsWith("/simgeler.png") || assetPath.EndsWith("/macsimge.png");
            ti.textureType = TextureImporterType.Default; ti.textureShape = TextureImporterShape.Texture2D; ti.sRGBTexture = true; ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp; ti.filterMode = atlas ? FilterMode.Trilinear : FilterMode.Bilinear;
            ti.npotScale = TextureImporterNPOTScale.None; ti.mipmapEnabled = atlas; ti.streamingMipmaps = false; ti.isReadable = false; ti.anisoLevel = 1; ti.maxTextureSize = 8192;   // y_serit 4590 satır: küçültülürse desen küçük resimleri bulanır
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            foreach (var p in new[] { "Android", "iPhone" })
            {
                var a = ti.GetPlatformTextureSettings(p); a.overridden = true; a.maxTextureSize = 8192; a.format = assetPath.EndsWith(".jpg") ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4; a.compressionQuality = 100; ti.SetPlatformTextureSettings(a);
            }
        }
    }
}
