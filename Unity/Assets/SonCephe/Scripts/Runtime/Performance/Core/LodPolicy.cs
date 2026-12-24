using System;

namespace SonCephe.Performance
{
    /// <summary>
    /// Uzaklığa bağlı karakter ayrıntısı (saf). Dürbün büyütmesi uzaklığı böler: 8x dürbünle bakılan 200 m'deki rakip yakın sayılır.
    /// Yalnızca görüntü işlerini (ayak/el IK, parmak pozu, deri kalitesi, gölge) etkiler; isabet kutuları ve oyun mantığı değişmez.
    /// </summary>
    public static class LodPolicy
    {
        /// <summary>0 tam, 1 yakın-orta (parmak/ayak IK kapalı), 2 uzak (silah eli IK seyrek, gölge yok), 3 çok uzak.</summary>
        public static int CharacterLevel(int current, float distance, float zoom, float near, float mid, float far)
        {
            float d = distance / Math.Max(1f, zoom);
            const float h = 1.12f;   // geri dönüş payı: sınırda gidip gelmesin
            int raw = d < near ? 0 : d < mid ? 1 : d < far ? 2 : 3;
            if (raw >= current) return raw;
            // yaklaşınca ancak sınırın içine belirgin girince ayrıntı artar
            float lim = current == 1 ? near : current == 2 ? mid : far;
            return d < lim / h ? raw : current;
        }

        /// <summary>Kameranın gerçek büyütmesi: temel ve anlık dikey görüş açısından.</summary>
        public static float Zoom(float baseFov, float fov)
        {
            if (fov <= 0f || baseFov <= 0f) return 1f;
            double a = Math.Tan(baseFov * Math.PI / 360.0), b = Math.Tan(fov * Math.PI / 360.0);
            return b <= 1e-6 ? 1f : (float)Math.Max(1.0, a / b);
        }

        /// <summary>
        /// Dürbünde LOD: LODGroup ekran boyutuna baktığı için görüş açısı daralınca zaten yakın sayılır; düşük profillerde
        /// (bias &lt; 1) dürbün merkezindeki hedefin kaba kalmaması için sapma 1'e doğru çekilir.
        /// </summary>
        public static float ScopedBias(float bias, float zoom)
        {
            if (zoom <= 1.2f || bias >= 1f) return bias;
            float k = Math.Min(1f, (zoom - 1.2f) / 2f);
            return bias + (1f - bias) * k;
        }
    }
}
