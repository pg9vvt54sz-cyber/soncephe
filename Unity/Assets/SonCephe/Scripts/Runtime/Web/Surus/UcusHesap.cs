using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Nakliye uçağının yolu, saati ve kamerası (web/giris.js, ucakui.js). Web ekseni; saat uçağa binildiği andan başlar.
    /// Sunucu aynı sayılarla yürür (sunucu/mac.js ATLA, IRTIFA; buyukharita.js hiz).
    /// </summary>
    public sealed class UcusHesap
    {
        public const double Bekle = 40, Atla = 6, OlaganHiz = 58, Irtifa = 1500, Kalkis = 14; /// <summary>Rastgele seçilen boya sayısı; askerî boya bunların dışındadır.</summary>
        public const int DesenSayisi = 5, Askeri = 5;
        /// <summary>Uçağın boyası (giris.js desen): Çanakkale'de hep askerî, ötekilerde sunucunun seçtiği; yoksa maç numarasından.</summary>
        public static int Desen(string harita, int sunucu, long macNo) => harita == "canakkale" ? Askeri : sunucu >= 0 && sunucu < DesenSayisi ? sunucu : (int)(Math.Abs(macNo) % DesenSayisi);
        /// <summary>r: giriş x, giriş z, yön, uzunluk · oto: atlamayanın atıldığı saniye · bakis0: uçaktaki ilk bakış yönü.</summary>
        public readonly double[] r; public readonly double hiz, irtifa, oto, yonX, yonZ, bakis0;

        public UcusHesap(double[] yol, double hizi, double irt = 0)
        {
            r = yol; hiz = hizi > 0 ? hizi : OlaganHiz; irtifa = irt > 0 ? irt : Irtifa; oto = Atla + r[3] / hiz; yonX = Math.Sin(r[2]); yonZ = Math.Cos(r[2]); bakis0 = Math.Atan2(-yonX, -yonZ) - 2.05;
        }

        public static double Kar(double a, double b, double t) { t = Math.Min(1, Math.Max(0, (t - a) / (b - a))); return t * t * (3 - 2 * t); }

        /// <summary>Rastgele uçuş çizgisi (sunucusuz oyun): haritayı baştan sona geçer. R: 0–1 rastgele.</summary>
        public static double[] Rota(double X, double Z, Func<double> R)
        {
            double[] en = null; double enaz = HM.Boy(X, Z);
            for (int i = 0; i < 40; i++)
            {
                double px = (-.45 + R() * .9) * X, pz = (-.35 + R() * .7) * Z, a = R() * 6.283, sx = Math.Sin(a), sz = Math.Cos(a);
                double ileri = Math.Min(Kenara(sx, px, X), Kenara(sz, pz, Z)), geri = Math.Min(Kenara(-sx, px, X), Kenara(-sz, pz, Z)), L = ileri + geri;
                if (en == null || L > en[3]) en = new[] { px - sx * geri, pz - sz * geri, a, L }; if (en[3] >= enaz) break;
            }
            return en;
        }
        static double Kenara(double s, double p, double E) => Math.Abs(s) < 1e-6 ? 1e9 : (E - (s < 0 ? -1 : 1) * p) / Math.Abs(s);

        public void Konum(double t, Nokta o) { double d = (t - Atla) * hiz; o.x = r[0] + yonX * d; o.y = irtifa; o.z = r[1] + yonZ * d; }
        /// <summary>Uçağın salınımı (radyan).</summary>
        public static void Salinim(double t, out double x, out double z) { x = Math.Sin(t * .7) * .008; z = Math.Sin(t * .5) * .018; }
        /// <summary>Ekran karartısı 0–1: bekleme biterken kararır, uçakta açılır.</summary>
        public static double BeklemeKarart(double t, double bekle) => Kar(bekle - .7, bekle, t);
        public static double UcakKarart(double t) => 1 - Kar(.55, 1.45, t);
        /// <summary>Uçağın çevresindeki kamera: önce önden geçiş, sonra parmakla çevrilen serbest bakış. L: uçağın boyu. Dönen: serbest bakışın payı.</summary>
        public double Kamera(double t, Nokta P, double yaw, double pitch, double L, Nokta yer, Nokta hedef)
        {
            double k = Kar(2.6, 4.4, t), e = Math.Max(-1.15, Math.Min(.35, pitch)), a = L * (1.1 - t * .12), s = L * (.6 + t * .05), bx = -Math.Sin(yaw) * Math.Cos(e), by = Math.Sin(e), bz = -Math.Cos(yaw) * Math.Cos(e);
            double ax = P.x + yonX * a + yonZ * s, ay = P.y + L * .16, az = P.z + yonZ * a - yonX * s, cx = P.x - bx * L * 1.08, cy = P.y - by * L * 1.08 + L * .05, cz = P.z - bz * L * 1.08;
            yer.x = ax + (cx - ax) * k; yer.y = ay + (cy - ay) * k; yer.z = az + (cz - az) * k; double h = L * 1.2 * k; hedef.x = P.x + bx * h; hedef.y = P.y + by * h; hedef.z = P.z + bz * h; return k;
        }
        /// <summary>Atlayanın bakışı: uçakta hiç çevirmediyse uçuş yönü.</summary>
        public double AtlamaBakisi(double yaw) => Math.Abs(yaw - bakis0) < .12 ? Math.Atan2(-yonX, -yonZ) : yaw;
        /// <summary>Sunucusuz oyunda (x, z)'ye inecek botun uçaktan henüz atlamadığı (ucakui.js say).</summary>
        public bool Ucakta(double x, double z, double t) => (x - r[0]) * yonX + (z - r[1]) * yonZ > (t - Atla) * hiz;

        /// <summary>
        /// Uçarken haritanın kenarına yaklaşan oyuncu içeri çekilir (game.js sinirCek). disari: kenarın dışına uzaklık (içeride −); (ix, iz): çekildiği yer. Dönen true: "sınır" uyarısı.
        /// </summary>
        public static bool SinirCek(Nokta p, double avX, double avZ, double dusus, double disari, double ix, double iz, double alt, double dt)
        {
            double d = disari + 8; if (d <= 0) return false; double x = ix - p.x, z = iz - p.z, l = HM.Boy(x, z); if (l == 0) l = 1;
            double sn = Math.Max(.6, alt / Math.Max(4, -dusus) * .65), dis = Math.Max(0, -(avX * x + avZ * z) / l), y = Math.Min(d, (d / sn + dis) * dt); p.x += x / l * y; p.z += z / l * y; return dis > 3 && d < 60;
        }
    }
}
