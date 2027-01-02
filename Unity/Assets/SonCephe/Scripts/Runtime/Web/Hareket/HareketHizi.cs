namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Yaya hareketinin çevikliği: hızlanma, duruş geçişi, ateş ederken ve çömelikken gidiş, zıplama hazırlığı, tırmanma payı.
    /// Web'den daha çabuktur (kullanıcı isteği). Web = true: web oyunuyla birebir değerler; yalnız karşılaştırma sınamaları (HareketTesti) açar. Tırmanma planı web 156'dan beri iki tarafta aynıdır.
    /// Üst sınır sunucunun yaya denetimidir (10 m/sn); buradaki hiçbir hız 7,4'ü geçmez.
    /// </summary>
    public static class HareketHizi
    {
        public static bool Web;
        static double S(double oyun, double web) => Web ? web : oyun;
        // gidiş (m/sn)
        public static double Ates => S(5.3, 4.1); public static double Nisan => S(3.4, 2.2);
        public static double Comel => S(3.1, 2.3); public static double ComelBos => S(3.3, 2.5); public static double ComelHizli => S(4.1, 3.1); public static double ComelHizliBos => S(4.3, 3.3);
        public static double ComelAtes => S(2.7, 1.9); public static double ComelNisan => S(2.1, 1.4); public static double Surun => S(1.3, 1);
        /// <summary>Eldeki silahın sınıfına göre ayakta koşu çarpanı: tabanca boş el kadar hızlıdır, pompalı biraz ağırdır. Nişan ve ateş hızını değiştirmez.</summary>
        public static double Silah(SilahSinifi s) => Web ? 1 : s == SilahSinifi.Tabanca ? 1.04 : s == SilahSinifi.Smg ? 1.02 : s == SilahSinifi.Pompali ? .985 : 1;
        // ivme (m/sn²) ve gövdenin dönüşü
        public static double Ivme => S(110, 36); public static double DonIvme => S(190, 58); public static double Fren => S(90, 42); public static double Don => S(48, 32); public static double EnDon => S(36, 24);
        // duruş geçişi (süre çarpanı), yerde dönüş (rad/sn), eğilme
        public static double Gecis => S(.62, 1); public static double YerDonus => S(3.6, 2.3); public static double Egil => S(17, 10); public static double EgilYay => S(24, 17);
        // zıplama: çöküş ve iki zıplama arası (sn)
        public static double ZipDur => S(.05, .1); public static double ZipYuru => S(.035, .07); public static double ZipKos => S(.025, .05); public static double ZipAra => S(.09, .18);
        // çubuk: yürümenin bittiği ve tam koşunun başladığı itiş; öne sonuna kadar itince depar
        public static double YuruSon => S(.22, .32); public static double KosTam => S(.40, .55); public static double DeparItis => S(1.12, 99); public static double KilitItis => S(2.1, 99); public const double DeparAci = .75;
        /// <summary>Bacakların koşuya, duruşa ve yeni yöne uyma hızı (1/sn, kritik sönümlü: geçiş 4,7/hız sn sürer): yerel ve uzak oyuncu; silahın omuza kalkma süresi (sn).</summary>
        public const double AnimBen = 26, AnimUzak = 22; public const float Omuzla = .065f;
        // tırmanma
        public static double TirCok => S(2.75, 2.3); public static double TirUzak => S(.85, .5); public static double TirEnUzak => S(1.45, 1.25); public static double TirAci => S(.95, .7);
    }
}
