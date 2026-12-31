using UnityEditor;
using UnityEngine;

namespace Rehine.EditorTools
{
    /// <summary>Doku ve ses içe aktarma ayarları. Hepsi yoldan belli olur; elle ayar gerekmez.</summary>
    public sealed class RehineIceAktar : AssetPostprocessor
    {
        const string KOK = "Assets/Rehine/Resources/"; public override uint GetVersion() => 3;
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(KOK)) return; var t = (TextureImporter)assetImporter; t.textureShape = TextureImporterShape.Texture2D; t.npotScale = TextureImporterNPOTScale.ToNearest; t.isReadable = false; bool ikon = assetPath.Contains("/Ikon/"), nor = assetPath.EndsWith("_Normal.jpg"), mp = assetPath.EndsWith("_MP.jpg"), gok = assetPath.EndsWith("/Gok.jpg"), har = assetPath.EndsWith("/Harita.jpg"), kar = assetPath.Contains("/Doku/K_"); int boy = 2048;
            t.textureType = nor ? TextureImporterType.NormalMap : TextureImporterType.Default; if (!nor) t.sRGBTexture = !mp; t.alphaIsTransparency = ikon; t.mipmapEnabled = !gok && !har; t.wrapMode = ikon || har ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; t.filterMode = FilterMode.Trilinear; t.anisoLevel = ikon || gok ? 1 : 4; if (ikon) t.npotScale = TextureImporterNPOTScale.None;
            foreach (var p in new[] { "Android", "iPhone" }) { var s = t.GetPlatformTextureSettings(p); s.overridden = true; s.maxTextureSize = boy; s.format = ikon || kar && !mp ? TextureImporterFormat.ASTC_4x4 : nor || gok ? TextureImporterFormat.ASTC_5x5 : TextureImporterFormat.ASTC_6x6; if (kar && !mp && !assetPath.Contains("Zirhli")) s.format = TextureImporterFormat.ASTC_5x5; s.compressionQuality = 60; t.SetPlatformTextureSettings(s); }
        }
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(KOK)) return; var a = (AudioImporter)assetImporter; a.forceToMono = true; bool uzun = assetPath.Contains("Helikopter") || assetPath.Contains("Ruzgar") || assetPath.Contains("/Ates") || assetPath.Contains("Motor"); var s = a.defaultSampleSettings; s.loadType = uzun ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = uzun ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM; s.quality = .6f; s.preloadAudioData = true; a.defaultSampleSettings = s;
        }
    }
}
