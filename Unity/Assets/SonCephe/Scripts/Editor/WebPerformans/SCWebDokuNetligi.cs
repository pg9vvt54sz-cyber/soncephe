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
        /// <summary>Karakter gövdesi ve üniforma dokuları: en alt düzeyde bile tam boy, akışa girmez, ASTC 4x4. Akış bellek daralınca askerin üstünü bulanık bırakıyordu.</summary>
        static readonly string[] s_Karakter = { "995431ed392f626f", "f0cb952ddaad6ba3", "8480999525322fbd", "03e5fd5bdb262721", "220b3c8182f37578", "5e1e26fae445ff7c", "066add21504df89b", "c7a7df2dedc05c20", "9825dd2bb8e9f2e6", "f5066efab62e5a0a", "b4c681cf3c09aaaf", "8bb5b7ba7e581322", "45ed1f1fd220e5ce", "b84010cba30a72b9" };
        public static bool Karakter(string yol)
        {
            if (!yol.StartsWith(SCPaths.Root + "/Art/Web/Dokular/")) return false;
            foreach (var k in s_Karakter) if (yol.IndexOf(k, System.StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        public override int GetPostprocessOrder() => 1000;
        public override uint GetVersion() => 2;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SCPaths.Root + "/Art/Web/") || !(assetImporter is TextureImporter ti)) return;
            if (Karakter(assetPath)) { ti.streamingMipmaps = false; ti.ignoreMipmapLimit = true; ti.anisoLevel = 4; }
            if (ti.textureType != TextureImporterType.Default || !ti.sRGBTexture || !ti.mipmapEnabled) return;
            if (ti.mipMapBias != Kayma) ti.mipMapBias = Kayma;
            if (ti.anisoLevel < 4 && ti.anisoLevel != 0) ti.anisoLevel = 4;   // yol ve zemin yatık bakışta bulanmasın; Akıcı düzeylerde QualitySettings kapatır
        }
    }
}
