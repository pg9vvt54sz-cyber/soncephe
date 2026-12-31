using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Silah sınıfı (web/aliUst.js TEPKI anahtarları; klip ailesi silah_*).</summary>
    public enum SilahSinifi { Taarruz, Keskin, Smg, Hafif, Pompali, Agir, Fuze, Tabanca }

    /// <summary>Vurulma yönü: kurşunun geldiği yan.</summary>
    public enum VurusYonu { On, Arka, Sol, Sag }

    /// <summary>
    /// Üst gövde durumları (web/aliUst.js): nişan eğimi, dürbüne eğilme, sağa sola eğilme, geri tepme, vurulma sarsıntısı. Yalnız sayı üretir; iskelete HareketIK uygular.
    /// Tepme ve sarsıntı görseldir: nişan noktasını, saçılmayı ve hasarı etkilemez.
    /// </summary>
    public sealed class UstGovde
    {
        struct Yay
        {
            public double y, v;
            // kritik sönümlü yay, kesin çözüm: kare hızından bağımsız
            public void Kare(double w, double dt, double h = 0) { double x = y - h, c = v + w * x, e = Math.Exp(-w * dt); y = h + (x + c * dt) * e; v = (v - w * c * dt) * e; }
            public void It(double tepe, double w) { v += tepe * w * Math.E; }
        }

        // geri (m), namlu yukarı, yana, gövde (rad), toparlanma (1/sn), üst üste binince en çok (kat)
        static readonly double[,] TEPKI =
        {
            { .017, .020, .006, .016, 26, 1.7 }, { .042, .060, .010, .050, 13, 1.2 }, { .011, .014, .006, .010, 30, 1.7 }, { .013, .026, .008, .010, 28, 1.7 },
            { .046, .070, .012, .058, 12, 1.2 }, { .015, .012, .008, .018, 27, 1.8 }, { .050, .040, .010, .070, 9, 1.1 }, { .014, .085, .010, .012, 21, 1.4 }
        };
        // aliUst.js NISAN
        public const double Yukari = 1, Asagi = -1.15, YatYukari = .46, YatAsagi = -.16;

        /// <summary>Yana giderken gövdenin o yöne yatması (rad): çubuk sağa sola gidince karakter hemen tepki verir.</summary>
        public const double YanSalin = .075;
        /// <summary>w: silah katmanı (nis: nişan payı, el: elde silah payı), yat: yerde oluş 0–1, dep: depar payı, com: çömelik payı, sag: yana gidiş hızı (m/sn, sağ +).</summary>
        public struct Girdi { public double pitch, egil, nis, el, yat, dep, com, sag; public bool ads, kapali, ben, atis; public SilahSinifi sinif; }

        Yay salin, egil, tg, tp, ty, tv, vp, vr, vy; double pit, ads, eh; int yanTaraf = -1; bool on; uint rast = 0x9E3779B9;
        bool vurVar; VurusYonu vurYon; double vurN;
        /// <summary>Çıktılar (rad, m; web işaretleri): gövde ve baş eğimi, silahın eğimi, yana eğilme, dönüş, öne, silah geri/yukarı/yana, silah eğriliği, kalça payı.</summary>
        public double gov, sil, bas, yan, donus, oneri, geri, kalk, yana, egri, kalca, Ads;

        public void Sifirla() { salin = egil = tg = tp = ty = tv = vp = vr = vy = default; pit = ads = 0; on = vurVar = false; gov = sil = bas = yan = donus = oneri = geri = kalk = yana = egri = kalca = Ads = 0; }
        /// <summary>Vurulma sarsıntısı; sıradaki karede işlenir. Aynı karede birden çok kurşun gelirse en ağırı.</summary>
        public void Vurul(VurusYonu yon, double n) { if (vurVar && vurN >= n) return; vurVar = true; vurYon = yon; vurN = n; }
        double Rastgele() { rast ^= rast << 13; rast ^= rast >> 17; rast ^= rast << 5; return rast / 4294967296.0; }
        static void Art(ref Yay y, double t, double b, double w) { if (y.y < t * b) y.It(t * (1 - .55 * HM.Kis(y.y / (t * b), 0, 1)), w); }

        public void Kare(double dt, in Girdi g)
        {
            dt = HM.Kis(dt, 1e-4, .1); double K(double t) => on ? 1 - Math.Exp(-dt / t) : 1;
            double ym = g.yat, dep = g.kapali ? 0 : g.dep * (1 - ym), p = g.kapali ? 0 : HM.Kis(g.pitch, Asagi, Yukari); p += (HM.Kis(p, YatAsagi, YatYukari) - p) * ym;
            pit += (p - pit) * K(g.kapali ? .12 : g.ben ? .022 : .055); ads += ((g.ads && !g.kapali && g.el > 0 ? 1 : 0) - ads) * K(g.ads ? .055 : .08); Ads = ads;
            eh = g.kapali ? 0 : g.egil * (1 - .9 * dep); if (on) egil.Kare(HareketHizi.EgilYay, dt, eh); else { egil.y = eh; egil.v = 0; }
            double yh = g.kapali ? 0 : HM.Kis(g.sag / 5, -1, 1) * YanSalin * (1 - ym); if (on) salin.Kare(16, dt, yh); else { salin.y = yh; salin.v = 0; }
            int s = (int)g.sinif; double w = TEPKI[s, 4], b = TEPKI[s, 5];
            if (g.atis && !g.kapali) { double c = 1 - .25 * ym; Art(ref tg, TEPKI[s, 0] * c, b, w); Art(ref tp, TEPKI[s, 1] * c, b, w); Art(ref tv, TEPKI[s, 3] * c, b, w); yanTaraf = -yanTaraf; ty.It(TEPKI[s, 2] * yanTaraf * (.6 + .4 * Rastgele()), w); }
            tg.Kare(w, dt); tp.Kare(w * .8, dt); ty.Kare(w * .7, dt); tv.Kare(w * .75, dt);
            if (vurVar)
            {
                vurVar = false; double q = HM.Kis(.45 + vurN / 70, .5, 1.15) * (1 - .35 * g.com) * (1 - .6 * ym);
                if (!g.kapali) switch (vurYon)
                {
                    case VurusYonu.On: vp.It(-.17 * q, 15); vy.It(.07 * q, 13); break;
                    case VurusYonu.Arka: vp.It(.20 * q, 15); break;
                    default: double t = vurYon == VurusYonu.Sol ? 1 : -1; vr.It(.15 * t * q, 15); vy.It(-.10 * t * q, 13); vp.It(.05 * q, 15); break;
                }
            }
            vp.Kare(14, dt); vr.Kare(14, dt); vy.Kare(13, dt); on = true;
            // dağılım: silah bakışa tam uyar; gövde açının bir payını alır, kalanını omuz ve boyun
            double n = g.nis, e = g.el, d = 1 - .75 * dep, x = pit; sil = x * (n + (1 - n) * .32) * e * d; double gp = (e * (n * .40 + (1 - n) * .16) + (1 - e) * .10) * d;
            gov = x * (gp + (.62 - gp) * ym * (x > 0 ? 1 : .3)); bas = x * (e * (n * .86 + (1 - n) * .55) + (1 - e) * .55) * (1 - .4 * dep);
            double L = egil.y; yan = L * (.40 - .14 * ym) + vr.y + salin.y; kalca = L * (1 - ym); donus = vy.y - tv.y * .6; oneri = vp.y - tv.y * .55; geri = tg.y; kalk = tp.y; yana = ty.y; egri = L * .30 * n;
        }
    }
}
