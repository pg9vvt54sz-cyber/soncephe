using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Art/Web altındaki desen ve dürbün dokuları. Desen: aynalı sarma (desenin iki ucu birleşir), alfa ışımadır. Ses ayarları SCMobilIceAktarma.Ses'tedir.
    /// </summary>
    public class SCWebSilahIceAktarma : AssetPostprocessor
    {
        public const string Desen = SCPaths.Root + "/Art/Web/Desen/", Optik = SCPaths.Root + "/Art/Web/Silah/Optik/";
        public override int GetPostprocessOrder() => 40;
        public override uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
            var ti = assetImporter as TextureImporter; if (ti == null) return;
            if (assetPath.StartsWith(Desen))
            {
                string ad = Path.GetFileNameWithoutExtension(assetPath);
                if (ad.StartsWith("Efekt_Atlas")) { ti.sRGBTexture = false; ti.wrapMode = TextureWrapMode.Clamp; ti.alphaIsTransparency = false; }
                else if (ad == "Kelebek") { ti.wrapMode = TextureWrapMode.Clamp; ti.alphaIsTransparency = true; }
                else { ti.streamingMipmaps = false; ti.wrapMode = TextureWrapMode.Mirror; ti.anisoLevel = 4; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false; }
            }
            else if (assetPath.StartsWith(Optik)) { ti.wrapMode = TextureWrapMode.Clamp; ti.mipmapEnabled = false; ti.streamingMipmaps = false; ti.npotScale = TextureImporterNPOTScale.None; ti.alphaIsTransparency = true; ti.maxTextureSize = 4096; SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 4096); }
        }
    }
}
