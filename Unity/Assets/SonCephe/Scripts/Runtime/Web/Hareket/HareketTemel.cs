using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>Hareketin ortak sayıları. Bütün motor web'in sağ el koordinatında ve çift duyarlıkta çalışır; Unity'ye yalnız OyuncuHareket çevirir.</summary>
    public static class HM
    {
        public const double PI = Math.PI;
        public static double Sar(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));
        public static double Kis(double v, double a, double b) => v < a ? a : v > b ? b : v;
        public static double Yum(double a, double b, double x) { x = Kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
        public static double Boy(double x, double z) => Math.Sqrt(x * x + z * z);
        public static double Isaret(double v) => v > 0 ? 1 : v < 0 ? -1 : 0;
        /// <summary>JS Math.round: yarım sayılar yukarı yuvarlanır.</summary>
        public static double Yuvarla(double v) => Math.Floor(v + .5);
        /// <summary>Kareden bağımsız yaklaşma payı: 1 − e^(−dt·h).</summary>
        public static double Pay(double dt, double h) => 1 - Math.Exp(-dt * h);
    }

    /// <summary>Değiştirilebilir nokta (m, web koordinatı).</summary>
    public sealed class Nokta
    {
        public double x, y, z;
        public Nokta() { }
        public Nokta(double x, double y, double z) { this.x = x; this.y = y; this.z = z; }
        public void Al(Nokta p) { x = p.x; y = p.y; z = p.z; }
    }

    /// <summary>Eksene paralel çarpışma kutusu. y0: alt yüz; double.NaN → yere kadar iner (web'de y0 == null).</summary>
    public struct HareketKutu
    {
        public double x0, x1, z0, z1, y0, h;
        /// <summary>Yalnız ışına kapalı (camlı pencere) · kapı kanadı: gövdeyi tırmanmaya çağırmaz.</summary>
        public bool isin, kapi;
        public bool Asili => !double.IsNaN(y0);
    }

    /// <summary>
    /// Motorun dünyaya sorduğu her şey (web: game.js groundAt, boxTopAt, collide, ustEngel, suDerin; merdiven56.js).
    /// FizikDunyasi Unity çarpıştırıcılarından, KutuDunyasi web'in kutu listesinden yanıtlar.
    /// </summary>
    public interface IHareketDunyasi
    {
        /// <summary>y + 0,45'ten yüksek olmayan en üst yüzey.</summary>
        double Zemin(double x, double z, double y);
        /// <summary>r yarıçaplı gövdeyi engelden çıkarır. boy 0: ayakta (1,6 m).</summary>
        void Carp(Nokta p, double r, double y, double boy);
        /// <summary>Baş üstündeki en alçak yüzey; yoksa çok büyük sayı.</summary>
        double Tavan(double x, double z, double y);
        /// <summary>Zıplayan gövdenin ayağının çıkabileceği en yüksek yer.</summary>
        double ZiplaTavan(double x, double z, double y);
        /// <summary>Su derinliği (m); suda değilse 0.</summary>
        double Derin(double x, double z);
        /// <summary>Haritaya özel sınır: merdiven korkuluğu, harita kenarı.</summary>
        void Kenar(Nokta p, Nokta once, double dt);
        /// <summary>Merdiven altı: gövde boyundan alçak yere girilmez.</summary>
        void Alti(Nokta p, double boy, Nokta once);
        /// <summary>Orada boy yüksekliğindeki gövde merdivenin altına sığmıyor mu (ayağa kalkma denetimi).</summary>
        bool AltiDar(double x, double y, double z, double boy);
        /// <summary>Yalnız siper ve tünel duvarı: gövdeyi toprağın dışına iter (buyuk.js siperYer). Başka haritada bir şey yapmaz.</summary>
        void Siper(Nokta p, double r, double y);
        /// <summary>Çevredeki kutuları listeye ekler (engel ölçümü; liste temizlenmiş gelir).</summary>
        void Kutular(double x, double z, double r, List<HareketKutu> L);
    }
}
