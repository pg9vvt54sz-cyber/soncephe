using UnityEditor;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Web'deki doku netliği (gece.js: texture2D(map, uv, -0.6)): Art/Web altındaki renk dokuları bir üst ayrıntı basamağına kaydırılır.
    /// Kendi içe aktarıcı kuralları bittikten sonra çalışır, yalnız mip kaymasını yazar; arayüz (mip'siz) ve veri dokularına dokunmaz.
    /// </summary>
    public class SCWebDokuNetligi : AssetPostprocessor
    {
        public const float Kayma = -0.6f;
        public override int GetPostprocessOrder() => 1000;
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SCPaths.Root + "/Art/Web/") || !(assetImporter is TextureImporter ti)) return;
            if (ti.textureType != TextureImporterType.Default || !ti.sRGBTexture || !ti.mipmapEnabled) return;
            if (ti.mipMapBias != Kayma) ti.mipMapBias = Kayma;
            if (ti.anisoLevel < 4 && ti.anisoLevel != 0) ti.anisoLevel = 4;   // yol ve zemin yatık bakışta bulanmasın; Akıcı düzeylerde QualitySettings kapatır
        }
    }
}
