using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Harita varlıklarının içe aktarma ayarları (Art/Map ve Art/UI/Harita):
    /// FBX'ler gerçek ölçüde (1 birim = 1 m), animasyon/kamera/ışık yok, normaller dosyadan, teğetler MikkTSpace;
    /// dokular mobil için SCMobilIceAktarma'daki ortak kuralla sıkıştırılır (iOS ASTC; Android ASTC, AAB'de ETC2 yedeği); normal haritaları "Normal map", metal/pürüzsüzlük doğrusal (sRGB kapalı);
    /// arazi splat ve harita dokuları ayrı ayar.
    /// </summary>
    public class SCMapImportPostprocessor : AssetPostprocessor
    {
        public const string MapRoot = "Assets/SonCephe/Art/Map/";
        public const string MapUI = "Assets/SonCephe/Art/UI/Harita/";
        /// <summary>Uzak görünüm modelleri birleştirilirken ağ verisi geçici olarak okunabilir yapılır.</summary>
        public const string ReadablePref = "SonCephe.HaritaAglariOkunabilir";

        public override uint GetVersion() => SCMobilIceAktarma.Surum;   // kural değişince eski Library içeriği yeniden üretilir

        static bool IsMap(string p) => p.StartsWith(MapRoot);

        void OnPreprocessModel()
        {
            if (!IsMap(assetPath)) return;
            var mi = (ModelImporter)assetImporter;
            SCMobilIceAktarma.ModelTemel(mi);
            mi.globalScale = 1f;
            mi.useFileScale = true;
            mi.importAnimation = false;
            mi.animationType = ModelImporterAnimationType.None;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importBlendShapes = false;
            mi.importVisibility = false;
            // URP'nin kendi FBX malzeme çeviricisi çalışır (URP/Lit, _BaseMap/_BumpMap); eski "Standard" yolu _MainTex yazar ve pembe malzeme bırakabilir
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.importNormals = ModelImporterNormals.Import;
            mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.meshCompression = ModelImporterMeshCompression.Off;
            mi.optimizeMeshPolygons = true;
            mi.optimizeMeshVertices = true;
            mi.weldVertices = true;
            mi.addCollider = false;
            mi.generateSecondaryUV = false;
            mi.isReadable = EditorPrefs.GetBool(ReadablePref, false);
        }

        void OnPreprocessTexture()
        {
            bool map = IsMap(assetPath), ui = assetPath.StartsWith(MapUI);
            if (!map && !ui) return;
            var ti = (TextureImporter)assetImporter;
            SCMobilIceAktarma.Duz2D(ti);
            string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            int max = 1024;
            var kalite = SCMobilIceAktarma.Kalite.Normal;

            if (ui)
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.maxTextureSize = 2048;
                max = 2048; kalite = SCMobilIceAktarma.Kalite.Yuksek;
            }
            else if (assetPath.Contains("/Duzen/"))
            {
                // arazi splat: editör okur, oyunda kullanılmaz
                ti.textureType = TextureImporterType.Default;
                ti.isReadable = true;
                ti.sRGBTexture = false;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.maxTextureSize = 2048;
                return;
            }
            else if (file.EndsWith("_Normal"))
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.sRGBTexture = false;
            }
            else if (file.EndsWith("_MetallicSmoothness"))
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = false;
                kalite = SCMobilIceAktarma.Kalite.Dusuk;
            }
            else
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                if (file.StartsWith("Yaprak") || file.StartsWith("Cim_Detay")) { ti.alphaIsTransparency = true; kalite = SCMobilIceAktarma.Kalite.Yuksek; }
            }
            if (map)
            {
                ti.mipmapEnabled = true;
                ti.streamingMipmaps = true;           // doku akışı (Texture Streaming)
                ti.wrapMode = assetPath.Contains("/Tripo/") ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                ti.anisoLevel = 4;
                ti.maxTextureSize = 2048;
            }
            ti.isReadable = false;   // CPU kopyası bellekte iki kat yer tutar (editör splat'ı yukarıda ayrıldı)
            SCMobilIceAktarma.Doku(ti, kalite, max);
        }
    }
}
