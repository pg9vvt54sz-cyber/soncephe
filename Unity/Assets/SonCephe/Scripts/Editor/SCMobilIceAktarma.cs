using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Mobil doku ve ses sıkıştırmasının tek kuralı. İçe aktarıcılar (SCImportPostprocessor, SCMapImportPostprocessor) ve
    /// performans kurulumu (SCPerformansKurulumu) aynı işlevleri kullanır; yalnızca Android ve iOS geçersiz kılmaları yazılır,
    /// bilgisayar ayarları değişmez.
    ///
    /// iOS: açık ASTC blok boyu. Android: biçim "Automatic" bırakılır; derleme hedefi ASTC iken kalite → ASTC blok boyu olur,
    /// AAB'de listede ETC2 de varsa Unity aynı dokunun ETC2 sürümünü de üretir (ASTC desteklemeyen eski GPU'lar için gerçek yedek).
    /// Biçim açıkça ASTC yazılırsa o doku her cihazda ASTC olur ve yedeği üretilmez.
    /// </summary>
    public static class SCMobilIceAktarma
    {
        /// <summary>İçe aktarma kuralının sürümü (AssetPostprocessor.GetVersion).</summary>
        public const uint Surum = 3;

        /// <summary>
        /// Projede küp doku yoktur. Yalnız GUID'li .meta'yı Unity eski sürümden yükseltirken şekli Cube yapabiliyor; o zaman model
        /// içe aktarması "Error assigning CUBE texture to 2D texture property" verir ve LoadAssetAtPath&lt;Texture2D&gt; boş döner.
        /// </summary>
        public static bool Duz2D(TextureImporter ti)
        {
            if (ti.textureShape == TextureImporterShape.Texture2D) return false;
            ti.textureShape = TextureImporterShape.Texture2D;
            return true;
        }

        /// <summary>Eski .meta yükseltmesinden kalabilecek model ayarları: malzeme prefabın içinde, birim dosyadan, kimlik ve kaynak temiz.</summary>
        public static void ModelTemel(ModelImporter mi)
        {
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            mi.useFileUnits = true;
            mi.preserveHierarchy = false;
            mi.swapUVChannels = false;
            mi.indexFormat = ModelImporterIndexFormat.Auto;
            mi.keepQuads = false;
        }

        /// <summary>Yüksek: 4x4 (yaprak, harita görseli), Normal: 6x6 (renk, normal, arayüz), Düşük: 8x8 (metal/pürüzsüzlük).</summary>
        public enum Kalite { Dusuk, Normal, Yuksek }

        static TextureImporterFormat Astc(Kalite k) => k == Kalite.Yuksek ? TextureImporterFormat.ASTC_4x4 : k == Kalite.Dusuk ? TextureImporterFormat.ASTC_8x8 : TextureImporterFormat.ASTC_6x6;
        static TextureImporterCompression Sikistirma(Kalite k) => k == Kalite.Yuksek ? TextureImporterCompression.CompressedHQ : k == Kalite.Dusuk ? TextureImporterCompression.CompressedLQ : TextureImporterCompression.Compressed;

        /// <summary>Android ve iOS doku ayarını yazar. Bir şey değiştiyse true (yeniden içe aktarma gerekir).</summary>
        public static bool Doku(TextureImporter ti, Kalite k, int enBuyuk)
        {
            bool d = Yaz(ti, "Android", TextureImporterFormat.Automatic, Sikistirma(k), enBuyuk);
            return Yaz(ti, "iPhone", Astc(k), Sikistirma(k), enBuyuk) || d;
        }

        static bool Yaz(TextureImporter ti, string platform, TextureImporterFormat f, TextureImporterCompression c, int enBuyuk)
        {
            var s = ti.GetPlatformTextureSettings(platform);
            if (s.overridden && s.format == f && s.textureCompression == c && s.maxTextureSize == enBuyuk && s.compressionQuality == 50 && !s.crunchedCompression) return false;
            s.overridden = true;
            s.format = f;
            s.textureCompression = c;
            s.maxTextureSize = enBuyuk;
            s.compressionQuality = 50;
            s.crunchedCompression = false;
            ti.SetPlatformTextureSettings(s);
            return true;
        }

        /// <summary>Uzun döngüler (motor, rüzgâr, yağmur, uzak savaş, füze): bellekte sıkışık durur, çalarken açılır.</summary>
        public static bool Dongu(string yol)
        {
            string ad = System.IO.Path.GetFileNameWithoutExtension(yol);
            return ad.EndsWith("_motor") || ad == "ruzgar" || ad == "yagmur" || ad == "uzak_savas" || ad == "fuze_islik";
        }

        /// <summary>Android ve iOS ses ayarı. Kısa efekt: ADPCM, yüklenirken açılır (çalma anında işlem yok). Değiştiyse true.</summary>
        public static bool Ses(AudioImporter ai)
        {
            var boy = new System.IO.FileInfo(ai.assetPath); long kb = boy.Exists ? boy.Length / 1024 : 0; bool wav = ai.assetPath.EndsWith(".wav", System.StringComparison.OrdinalIgnoreCase);
            // uzun ses açılınca belleği doldurur (sıkıştırılmış durur); müzik diskten akar (web'de lobi müziği de belleğe açılmaz)
            bool muzik = kb > (wav ? 5000 : 500), dongu = Dongu(ai.assetPath) || kb > (wav ? 900 : 45);
            var istenen = ai.defaultSampleSettings;   // ön yükleme gibi diğer alanlar varsayılandan gelir
            istenen.loadType = muzik ? AudioClipLoadType.Streaming : dongu ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            istenen.compressionFormat = dongu ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            istenen.quality = 0.6f;
            istenen.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            bool degisti = false;
            foreach (var p in new[] { "Android", "iOS" })
            {
                if (ai.ContainsSampleSettingsOverride(p))
                {
                    var s = ai.GetOverrideSampleSettings(p);
                    if (s.loadType == istenen.loadType && s.compressionFormat == istenen.compressionFormat && Mathf.Abs(s.quality - istenen.quality) < 0.01f && s.sampleRateSetting == istenen.sampleRateSetting) continue;
                }
                ai.SetOverrideSampleSettings(p, istenen);
                degisti = true;
            }
            return degisti;
        }
    }
}
