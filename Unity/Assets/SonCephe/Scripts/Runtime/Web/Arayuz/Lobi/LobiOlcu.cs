using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Lobinin yerleşimi: tasarım 1844 × 853 pikseldir, K bir tasarım pikselinin ekrandaki boyudur. Arayüz (LobiEkrani) ve 3B sahne (LobiSahnesi) aynı ölçüyü kullanır; kişiler ve araç düğmelerin altına girmez. Motor kullanmaz.
    /// </summary>
    public readonly struct LobiOlcu
    {
        public const float TasEn = 1844, TasBoy = 853, KartEn = 422, RpEn = 458;
        /// <summary>K: ölçek; Sol, Sag: düğmelerin ekran kenarına uzaklığı (çentik ve köşe payı içinde).</summary>
        public readonly float En, Boy, K, Sol, Sag, Ust;
        public LobiOlcu(ArayuzYonetici y) : this(y.En, y.Boy, y.GS, y.GR, y.CentikS, y.GU) { }
        public LobiOlcu(float en, float boy, float gs, float gr, float centikS, float gu = 0)
        {
            En = en; Boy = boy; Ust = gu; K = Math.Min(boy / TasBoy, en / 1640f);
            // iPhone iki yana da aynı payı verir: çentik yalnız bir yandadır, öteki yanda köşenin yuvarlağı kadar içeride durmak yeter
            bool ikiYan = gs > 0 && Math.Abs(gs - gr) < 1;
            Sol = gs <= 0 ? 12 : centikS > 0 ? Math.Min(centikS + 4, gs + 6) : ikiYan ? Math.Min(18, gs) : gs + 4;
            Sag = gr <= 0 ? 12 : ikiYan ? centikS > 0 ? Math.Min(18, gr) : gr * .84f + 4 : gr + 4;
        }
        /// <summary>Tek kişinin başının üstündeki ünvan kartının eni; kart üst çubuğun altına sığsın diye başın en yukarı çıkabileceği yer (px).</summary>
        public float UnvanEn => 310 * K; public float UnvanBas => Ust + 80 * K + UnvanEn * Oge.UnvanOran * Oge.UnvanAlt;
        /// <summary>Harita kartının sol kenarı ve RP kartının sağ kenarı.</summary>
        public float KartSol => En - Sag - KartEn * K;
        public float RpSag => Sol + RpEn * K;
        /// <summary>Karakter ve envanter sayfasında içeriğin sol kenarı (tasarımda x 118); karakterin yatay ortası, başı ve ayağı (px).</summary>
        public float SayfaSol => Math.Max(Sol + 12 * K, En * .05f);
        public float SayfaX => SayfaSol + 352 * K; public float SayfaAyak => Boy * .884f; public float SayfaBas => SayfaAyak - 651 * K;
        /// <summary>O sayfalarda karakterin solundaki araç.</summary>
        public float SayfaAracX => SayfaSol + 77 * K; public float SayfaAracY => Boy * .607f; public float SayfaAracEn => 352 * K; public float SayfaAracBoy => 132 * K;
        /// <summary>Lobideki araç: tekerlerinin bastığı yer, görünen eni ve en çok boyu (px).</summary>
        public float AracX => Sol + 236 * K; public float AracY => Boy * .686f; public float AracEn => 600 * K; public float AracBoy => 226 * K;
    }
}
