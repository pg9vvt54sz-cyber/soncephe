using UnityEngine;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Sunucu adresi ayarı (Resources/SCAgAyar). Yayın adresi depoya YAZILMAZ: alan boş bırakılır, geliştirme adresi yalnız geliştirme yapılarında kullanılır.
    /// Oyuncu sürümü için adres, dağıtımdan önce bu varlığa elle girilir.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Ağ Ayarı", fileName = "SCAgAyar")]
    public sealed class AgAyar : ScriptableObject
    {
        public const string Kaynak = "SCAgAyar";
        const string YerelAdi = "sc_ag_sunucu";

        [Tooltip("Yayın sunucusu, örnek: https://alan.adi (boş: ağ kapalı)")]
        public string sunucu = "";
        [Tooltip("Yalnız geliştirme yapısında ve Editor'da, yukarısı boşken kullanılır")]
        public string gelistirmeSunucusu = "http://127.0.0.1:8790";
        [Tooltip("Oyun açılınca kasadaki oturumla kendiliğinden bağlan")]
        public bool acilistaBaglan = true;

        /// <summary>Şifresiz adres (ws, http) yalnız burada kabul edilir.</summary>
        public static bool Gelistirme
        {
            get
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                return true;
#else
                return false;
#endif
            }
        }

        public static AgAyar Yukle()
        {
            var a = Resources.Load<AgAyar>(Kaynak);
            if (a == null) a = CreateInstance<AgAyar>();
            return a;
        }

        /// <summary>Geliştirme ekranından girilen adres; yalnız geliştirme yapısında geçerlidir. Boş metin ayarı kaldırır.</summary>
        public static string YerelAdres
        {
            get => Gelistirme ? PlayerPrefs.GetString(YerelAdi, "") : "";
            set
            {
                if (!Gelistirme) return;
                if (string.IsNullOrWhiteSpace(value)) PlayerPrefs.DeleteKey(YerelAdi); else PlayerPrefs.SetString(YerelAdi, value.Trim());
                PlayerPrefs.Save();
            }
        }

        /// <summary>Kullanılacak adres: geliştirme ekranı, yayın adresi, geliştirme adresi.</summary>
        public string Gecerli
        {
            get
            {
                string y = YerelAdres;
                if (y.Length > 0) return y;
                if (!string.IsNullOrWhiteSpace(sunucu)) return sunucu.Trim();
                return Gelistirme ? gelistirmeSunucusu : "";
            }
        }
    }
}
