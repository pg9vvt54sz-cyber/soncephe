using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Bir haritaya özel performans değerleri. Dosya: Resources/Performans/Haritalar/&lt;GameMap adı&gt; ("Son Cephe/Performans/Harita Profillerini Oluştur").
    /// Dosya yoksa Default(map) aynı değerleri koddan verir. Grafik kalitesine (doku, çözünürlük, gölge, görüş uzaklığı) ait alan bilerek yoktur:
    /// harita profili yalnızca ne zaman yükleneceğini, neyin önceden hazırlanacağını ve duyulmayan/görünmeyen işin nasıl seyreleceğini belirler.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Harita Performans Profili", fileName = "Harita")]
    public class MapOptimizationProfile : ScriptableObject
    {
        public const string ResourceFolder = "Performans/Haritalar/";

        public GameMap map;
        [Tooltip("Haritada aynı anda en çok kaç savaşçı olur (havuz büyüklüğü buna göre)")] public int maxPlayers = 100;

        [Header("Yükleme")]
        [Tooltip("Küçük harita: bütün hücreler maç başlamadan yüklenir, oyun sırasında yükleme olmaz")] public bool preloadWholeMap;
        [Tooltip("Yükleme / boşaltma yarıçapı (m). 0: sahnedeki değer. Boşaltma her zaman yüklemeden büyüktür")] public float loadRadius, unloadRadius;
        [Tooltip("Hareket yönünde öngörü (sn / m). 0: genel profil")] public float lookAheadSeconds, maxLookAhead;
        [Tooltip("Yüklenen hücre en az bu kadar tutulur (sn). 0: genel profil")] public float minDwell;

        [Header("Maç başında hazırlanan havuzlar")]
        public int warmExplosions = 2;
        public int warmSmokes = 2;
        public int warmRockets = 2;
        public int warmSounds = 6;

        [Header("Gölgelendirici hazırlığı")]
        [Tooltip("Bir karede en çok kaç varyant derlenir (yükleme ekranı akıcı kalsın)")] public int shaderVariantsPerFrame = 8;

        [Header("Araçlar")]
        [Tooltip("Bu uzaklıktan sonra (dürbün büyütmesine bölünür) tekerlek görselleri iki karede bir işlenir")] public float vehicleVisualDistance = 180f;

        public static MapOptimizationProfile Default(GameMap map)
        {
            var p = CreateInstance<MapOptimizationProfile>();
            p.name = map.ToString(); p.map = map;
            switch (map)
            {
                case GameMap.Canakkale:      // 2×2 km, siperler, yoğun topçu ateşi ve duman
                    p.maxPlayers = 52; p.lookAheadSeconds = 3f; p.maxLookAhead = 180f; p.warmExplosions = 6; p.warmSmokes = 6; p.warmRockets = 0; p.warmSounds = 12; break;
                case GameMap.Ambar:          // tek kapalı yapı, 4'e 4
                    p.maxPlayers = 8; p.preloadWholeMap = true; p.warmExplosions = 4; p.warmSmokes = 4; p.warmRockets = 0; p.warmSounds = 10; break;
                case GameMap.KarayelAdasi:   // 4×4 km, orman, deniz, araç, uçak
                    p.maxPlayers = 100; p.lookAheadSeconds = 4f; p.maxLookAhead = 300f; p.minDwell = 15f; p.warmExplosions = 4; p.warmSmokes = 4; p.warmRockets = 4; p.warmSounds = 12; break;
                case GameMap.KumKale8v8:     // küçük arena, 16 kişi sürekli çatışır
                    p.maxPlayers = 16; p.preloadWholeMap = true; p.warmExplosions = 6; p.warmSmokes = 6; p.warmRockets = 0; p.warmSounds = 12; break;
                case GameMap.Sehir:          // projedeki şimdiki harita: 2×2 km, 256 m hücreler
                    p.maxPlayers = 100; p.warmExplosions = 3; p.warmSmokes = 3; p.warmRockets = 4; p.warmSounds = 10; break;
            }
            return p;
        }

        /// <summary>Varlık varsa onu, yoksa koddaki değerleri döndürür.</summary>
        public static MapOptimizationProfile Load(GameMap map)
        {
            var p = Resources.Load<MapOptimizationProfile>(ResourceFolder + map);
            return p != null ? p : Default(map);
        }

        void OnValidate()
        {
            maxPlayers = Mathf.Max(1, maxPlayers); shaderVariantsPerFrame = Mathf.Max(1, shaderVariantsPerFrame);
            if (loadRadius > 0f && unloadRadius > 0f) unloadRadius = Mathf.Max(unloadRadius, loadRadius + 60f);
        }
    }
}
