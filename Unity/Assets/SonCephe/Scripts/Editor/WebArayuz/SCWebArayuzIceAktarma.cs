using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Arayüz resimleri (Art/Web/Arayuz, Resources/Arayuz): kenarı sarmaz, boyu 2'nin katına yuvarlanmaz, mip yalnız simge atlasında. Telefonda ASTC 4x4 (yazı ve ince çizgi bozulmasın).</summary>
    public class SCWebArayuzIceAktarma : AssetPostprocessor
    {
        public const string Kok = SCPaths.Root + "/Art/Web/Arayuz/", Yerel = SCPaths.Root + "/Resources/Arayuz/";
        public override int GetPostprocessOrder() => 60;
        public override uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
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
