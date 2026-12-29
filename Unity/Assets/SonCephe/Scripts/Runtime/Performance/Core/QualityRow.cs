using System;

namespace SonCephe.Performance
{
    /// <summary>
    /// Bir grafik seviyesinin mobil değerleri. Oyuncunun menüde seçtiği altı seviyenin her biri için bir satır vardır;
    /// değerler ScriptableObject'te (PerformanceProfile) ayarlanabilir, buradakiler başlangıç değerleridir.
    /// </summary>
    [Serializable]
    public class QualityRow
    {
        public string name = "";
        // çizim ölçeği (yalnızca 3B dünya; arayüz tam çözünürlükte kalır). Her düzey tam çözünürlükte başlar ve orada kalır; scaleMin yalnız ısınmada ya da bütün
        // kalite basamakları tükenince inilebilecek en alt sınırdır (DynamicResolutionManager), oyuncu ayardan bunu da kapatabilir.
        public float scaleMin = 0.8f, scaleMax = 1f, scaleStart = 1f;
        // gölge
        public float shadowDistance = 45f;      // 0 = gerçek zamanlı gölge kapalı
        public int shadowCascades = 1, shadowResolution = 1024;
        // doku
        public int textureMipLimit = 0;         // 0 tam, 1 yarım, 2 çeyrek (mipmap'i olmayan arayüz dokuları etkilenmez)
        public int textureBudgetMb = 320;
        public int anisotropic = 1;             // 0 kapalı, 1 dokunun kendi ayarı, 2 zorla açık
        // LOD ve uzaklık
        public float lodBias = 0.9f;
        public int maximumLodLevel = 0;
        public float decorDistance = 200f;      // küçük dekor ve yerdeki eşyaların görünme uzaklığı
        public float treeDistance = 1f;         // sahnedeki ağaç uzaklığına oran
        public float terrainPixelError = 1f;    // sahnedeki arazi hata payına oran
        // çimen (sahnedeki yoğunluk ve uzaklığa oran)
        public float grassDensity = 0.5f, grassDistance = 0.8f;
        // karakter
        public float charNear = 22f, charMid = 60f, charFar = 130f;
        public int skinBones = 2;
        // efekt
        public float particles = 0.6f;
        public bool softParticles;
        public int additionalLights = 2;
        // kamera ve son işleme
        public int msaa = 1;
        public bool fxaa = true, bloom;
        public bool hdr;                        // zengin ışık görünümü (duzey.js hdr; RenkYonetici uygular). Renk tamponu her düzeyde HDR'dır, ton eşleme ister
        public bool reflections;
        // küçük harita kamerasının saniyedeki yenileme sayısı
        public float minimapHz = 8f;

        public QualityRow Clone() => (QualityRow)MemberwiseClone();

        /// <summary>İstek belgesinin 4. bölümündeki Düşük / Orta / Yüksek değerleri; aradaki seviyeler bunların ortasıdır.</summary>
        public static QualityRow[] Defaults() => new[]
        {
            new QualityRow   // Akıcı, zayıf telefon (duzey.js'de de ilk iki satır "Akıcı"dır) = Düşük profil
            {
                name = "Akıcı", scaleMin = 0.75f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 0f, shadowCascades = 1, shadowResolution = 512,
                textureMipLimit = 1, textureBudgetMb = 160, anisotropic = 0, lodBias = 0.5f, maximumLodLevel = 0, decorDistance = 100f, treeDistance = 0.55f, terrainPixelError = 2f,
                grassDensity = 0.15f, grassDistance = 0.6f, charNear = 14f, charMid = 35f, charFar = 80f, skinBones = 2, particles = 0.3f, softParticles = false,
                additionalLights = 1, msaa = 1, fxaa = false, hdr = false, bloom = false, reflections = false, minimapHz = 5f,
            },
            new QualityRow   // Akıcı: Düşük ile Orta arası
            {
                name = "Akıcı", scaleMin = 0.75f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 30f, shadowCascades = 1, shadowResolution = 1024,
                textureMipLimit = 1, textureBudgetMb = 192, anisotropic = 0, lodBias = 0.7f, decorDistance = 150f, treeDistance = 0.7f, terrainPixelError = 1.6f,
                grassDensity = 0.3f, grassDistance = 0.7f, charNear = 18f, charMid = 45f, charFar = 100f, skinBones = 2, particles = 0.45f,
                additionalLights = 1, msaa = 1, fxaa = false, hdr = false, bloom = false, reflections = false, minimapHz = 6f,
            },
            new QualityRow   // Dengeli = Orta profil
            {
                name = "Dengeli", scaleMin = 0.8f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 45f, shadowCascades = 1, shadowResolution = 1024,
                textureMipLimit = 0, textureBudgetMb = 320, anisotropic = 1, lodBias = 0.9f, decorDistance = 200f, treeDistance = 0.85f, terrainPixelError = 1.3f,
                grassDensity = 0.5f, grassDistance = 0.8f, charNear = 22f, charMid = 60f, charFar = 130f, skinBones = 2, particles = 0.6f,
                additionalLights = 2, msaa = 1, fxaa = true, hdr = false, bloom = false, reflections = false, minimapHz = 8f,
            },
            new QualityRow   // HD: Orta ile Yüksek arası
            {
                name = "HD", scaleMin = 0.85f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 70f, shadowCascades = 2, shadowResolution = 2048,
                textureMipLimit = 0, textureBudgetMb = 448, anisotropic = 1, lodBias = 1.2f, decorDistance = 300f, treeDistance = 1f, terrainPixelError = 1f,
                grassDensity = 0.75f, grassDistance = 0.9f, charNear = 28f, charMid = 80f, charFar = 170f, skinBones = 4, particles = 0.8f, softParticles = true,
                additionalLights = 3, msaa = 2, fxaa = true, hdr = false, bloom = true, reflections = true, minimapHz = 10f,
            },
            new QualityRow   // HDR = Yüksek profil
            {
                name = "HDR", scaleMin = 0.85f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 100f, shadowCascades = 2, shadowResolution = 2048,
                textureMipLimit = 0, textureBudgetMb = 512, anisotropic = 1, lodBias = 1.4f, decorDistance = 400f, treeDistance = 1f, terrainPixelError = 1f,
                grassDensity = 1f, grassDistance = 1f, charNear = 32f, charMid = 100f, charFar = 220f, skinBones = 4, particles = 1f, softParticles = true,
                additionalLights = 4, msaa = 2, fxaa = true, hdr = true, bloom = true, reflections = true, minimapHz = 12f,
            },
            new QualityRow   // Ultra HD: oyuncu en yüksek netliği seçti, dinamik çözünürlük kapalı (yalnızca ısınma sınırı uygulanır)
            {
                name = "Ultra HD", scaleMin = 1f, scaleMax = 1f, scaleStart = 1f, shadowDistance = 130f, shadowCascades = 4, shadowResolution = 4096,
                textureMipLimit = 0, textureBudgetMb = 640, anisotropic = 2, lodBias = 1.6f, decorDistance = 500f, treeDistance = 1f, terrainPixelError = 1f,
                grassDensity = 1f, grassDistance = 1f, charNear = 40f, charMid = 130f, charFar = 280f, skinBones = 4, particles = 1f, softParticles = true,
                additionalLights = 4, msaa = 4, fxaa = true, hdr = true, bloom = true, reflections = true, minimapHz = 15f,
            },
        };

        /// <summary>
        /// Geçici kalite basamağı uygulanmış kopya (kayıtlı seviye aynı kalır). Sıra: önce göze az çarpan ve GPU/CPU'ya pahalı olanlar.
        /// 1: parçacık, ek ışık, karakter ayrıntı mesafesi; 2: gölge mesafesi/kaskad, bloom; 3: LOD, çimen uzaklığı, ağaç; 4: gölge kapalı, en kısa mesafeler.
        /// Çimen YOĞUNLUĞU bilerek değiştirilmez: oyun sırasında bütün arazi parçalarının yeniden kurulmasına yol açar.
        /// </summary>
        public QualityRow Reduced(int drop)
        {
            var r = Clone();
            if (drop <= 0) return r;
            r.particles = Math.Min(r.particles, 1f - 0.2f * Math.Min(drop, 3)) * (drop >= 2 ? 0.8f : 1f);
            r.additionalLights = Math.Max(1, r.additionalLights - drop);
            r.charNear *= 0.8f; r.charMid *= 0.8f; r.charFar *= 0.8f;
            r.softParticles = false;
            r.minimapHz = Math.Max(4f, r.minimapHz * 0.75f);
            if (drop >= 2)
            {
                r.shadowDistance *= 0.7f; r.shadowCascades = Math.Min(r.shadowCascades, 1);
                r.bloom = false; r.msaa = 1; r.reflections = false;
            }
            if (drop >= 3)
            {
                r.lodBias = Math.Max(0.45f, r.lodBias * 0.75f);
                r.grassDistance *= 0.7f; r.treeDistance *= 0.75f; r.decorDistance = Math.Max(80f, r.decorDistance * 0.7f);
                r.charNear *= 0.8f; r.charMid *= 0.8f; r.charFar *= 0.8f;
                r.terrainPixelError *= 1.4f;
            }
            if (drop >= 4)
            {
                r.shadowDistance = r.shadowDistance > 40f ? 25f : 0f;
                r.lodBias = Math.Max(0.4f, r.lodBias * 0.8f);
                r.grassDistance *= 0.7f;
                r.fxaa = false;
            }
            return r;
        }
    }
}
