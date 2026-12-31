using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Motor sesinin devri ve yükü (web/arac.js A.ses, tank52.js K.ses, hava51.js H.ses). Sesi çalan taraf devir ve yük değerlerini okur.</summary>
    public static class MotorDevri
    {
        /// <summary>Vites oranları gerçek kutudaki gibi sıklaşır: büyürken devir üçte bir düşer, motor boğulmaz. %94 devirde büyür, alt vites %74'ün altında kalacaksa küçülür; geçişte gaz kısacık gevşer. ben: gaz pedalı bilinir; başkasında hızlanmadan çıkarılır.</summary>
        public static void Kara(AracDurum v, double dt, double gaz, int vites, bool ben)
        {
            double hv = Math.Abs(v.speed), en = v.enHiz > 0 ? v.enHiz : 20, h = Math.Min(1.12, hv / en); int n = vites, g = Math.Min(n - 1, v.vites); double vk = Math.Max(0, v.vitesT - dt); double Pay(int q) => h / Oran(q, n);
            if (v.speed < -.3) g = 0; else if (Pay(g) > .94 && g < n - 1) { g++; vk = .13; } else while (g > 0 && Pay(g - 1) < .74) { g--; vk = .06; } v.vites = g; v.vitesT = vk;
            if (!ben) { double iv = (v.speed - (double.IsNaN(v.sh) ? v.speed : v.sh)) / Math.Max(dt, .008); v.gz += (HM.Kis(iv / 3.2 + (hv > 1.5 ? .22 + h * .4 : 0), 0, 1) - v.gz) * Math.Min(1, dt * 4); gaz = v.gz; } v.sh = v.speed;
            bool bos = v.havaT > .15; double hed = HM.Kis(Math.Max(Pay(g) * .94, gaz * (bos ? .92 : hv < 3 ? .42 : .30)) + (v.tur ? .06 : 0), 0, 1.06), d0 = v.devir; v.devir = d0 + (hed - d0) * Math.Min(1, dt * (vk > 0 ? 11 : hed > d0 ? 8 : 3.2)); double yuk = HM.Kis((gaz > .05 ? .55 + .45 * gaz : .12 + .22 * h) + (v.tur ? .2 : 0), 0, 1); if (vk > 0) yuk *= .72;   // çubuk yarım basılıyken de motor çeker
            v.yuk += (yuk - v.yuk) * Math.Min(1, dt * 12);
        }
        /// <summary>Vitesin en yüksek hızı (aracın en yüksek hızına oranı).</summary>
        static double Oran(int q, int n) => Math.Pow(.70, n - 1 - q);
        /// <summary>Tank: ses ve palet sesinin şiddeti ve perdesi.</summary>
        public static void Tank(AracDurum v, double dt, double gaz, bool ben, bool iceride, out double ses, out double perde, out double paletPerde, out double paletSes)
        {
            double m = (Math.Abs(v.paletV[0]) + Math.Abs(v.paletV[1])) / 2, h = Math.Min(1.3, m / v.max), g = ben ? gaz : HM.Kis(h * .8 + v.ivm * .1, 0, 1), ic = ben && iceride ? 1.15 : 1; if (v.devir == 0) v.devir = .7; v.devir += (.74 + h * .46 + g * .20 - v.devir) * HM.Pay(dt, 2.6); ses = (.34 + g * .26 + h * .10) * ic; perde = v.devir; paletPerde = .62 + h * .62; paletSes = Math.Min(.62, m * .13) * ic;
        }
        /// <summary>Rotor ve jet motoru. Rotor neredeyse duruyorsa ses 0'dır.</summary>
        public static void Hava(AracDurum v, bool ben, out double ses, out double perde) { double r = v.rot; if (r < .03) { ses = 0; perde = .5; return; } double yuk = v.bil.hava == 1 ? HM.Boy(v.speed, v.vy * 2) / 60 : v.gaz * .6 + Math.Abs(v.speed) / 160; ses = r * (ben ? .5 : .85) * (.75 + yuk * .35); perde = .5 + r * .45 + yuk * .14; }
    }
}
