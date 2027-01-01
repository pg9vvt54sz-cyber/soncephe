using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Web sürüşünde olmayan düzeltmeler (kara araçları ve tanklar): dik yamaç ve derin su, iki engel arasında titreme, sıkışan aracın kurtulması.
    /// Web = true: yalnız web ile karşılaştırma sınamasında (SurusTesti) kapatılır.
    /// </summary>
    public sealed class SurusYardim
    {
        public static bool Web;
        /// <summary>Bu eğimden (yükseklik / yol) dik yamaç duvardır; GucBas'tan sonra motor güç veremez.</summary>
        const double Duvar = 1.19, GucBas = .62, GucSon = 1.0, Bak = 2.2;
        /// <summary>Su bu derinlikte aracı ağırlaştırmaya başlar; SuSon'dan derine gidilmez (m).</summary>
        const double SuBas = .45, SuSon = 1.15;
        readonly ISurusDunyasi d; readonly Nokta _n = new Nokta(); double _egim;
        public SurusYardim(ISurusDunyasi dunya) { d = dunya; }

        /// <summary>Motorun ve ağırlığın yokuştaki payı: gaz ivmesinin çarpanı ve yamacın hıza kattığı (m/sn²). f: ileri hız.</summary>
        public double Yokus(AracDurum v, double f, double gaz, out double cek)
        {
            cek = 0; _egim = 0; if (Web || v.havaT > 0 || v.vy != 0) return 1; double y = f < -.3 || f < .3 && gaz < -.05 ? -1 : 1, s = Math.Sin(v.yaw) * y, c = Math.Cos(v.yaw) * y, b = Math.Max(.8, v.olcu.taban / 2), x = v.pos.x, z = v.pos.z;
            double e = (d.Zemin(x + s * b, z + c * b, v.pos.y) - d.Zemin(x - s * b, z - c * b, v.pos.y)) / (2 * b); _egim = e; double a = Math.Abs(e); if (a < .12) return 1; // düz sayılır
            double si = e / Math.Sqrt(1 + e * e); if (Math.Abs(f) > .3 || Math.Abs(gaz) > .05 || a > GucBas) cek = -9.8 * si * HM.Kis(.35 + (a - .12) * 1.1, 0, 1) * y; return e > 0 ? 1 - HM.Kis((e - GucBas) / (GucSon - GucBas), 0, 1) : 1;
        }
        /// <summary>Son ölçülen eğimle yükselme payı (m/m): dik yerde gövde yere gömülmez.</summary>
        public double Egim => Web ? 0 : HM.Kis(_egim, 0, 1.3);

        /// <summary>Hızı düzeltir: çok dik yamaca ve derin suya doğru olan kısmı silinir, sığ suda ağırlaşır. Dönen: yamaca çarpma hızı.</summary>
        public double Engel(AracDurum v, double dt)
        {
            if (Web) return 0; double h = HM.Boy(v.vx, v.vz), vur = 0; if (h < .05) return 0; double ux = v.vx / h, uz = v.vz / h, x = v.pos.x, z = v.pos.z, y = v.pos.y;
            double y0 = d.Zemin(x, z, y); if ((v.vy == 0 && v.havaT == 0 || y < y0 + 1.2) /* tekeri yerdeyken gövdenin ortası dik yamaçta yerden yüksek kalır */ && d.Zemin(x + ux * Bak, z + uz * Bak, y) - y0 > Duvar * Bak)
            {
                double ox = x + ux * Bak * .5, oz = z + uz * Bak * .5, gx = d.Zemin(ox + 1, oz, y) - d.Zemin(ox - 1, oz, y), gz = d.Zemin(ox, oz + 1, y) - d.Zemin(ox, oz - 1, y), g = HM.Boy(gx, gz);
                if (g > 1.2) { gx /= g; gz /= g; double n = v.vx * gx + v.vz * gz; if (n > 0) { vur = n * .8; v.vx -= gx * n; v.vz -= gz * n; } } else { vur = h * .8; v.vx = v.vz = 0; }
            }
            double su = Math.Min(-y, d.Derin(x, z)); if (su > SuBas)
            {
                double k = HM.Kis((su - SuBas) / (SuSon - SuBas), 0, 1), en = 9 - 6.5 * k; h = HM.Boy(v.vx, v.vz); if (h > en) { double q = 1 - Math.Min(1, dt * (1.5 + 4 * k)) * (1 - en / h); v.vx *= q; v.vz *= q; }
                if (su > SuSon) { double gx = d.Derin(x + 1, z) - d.Derin(x - 1, z), gz = d.Derin(x, z + 1) - d.Derin(x, z - 1), g = HM.Boy(gx, gz), n = g > .01 ? (v.vx * gx + v.vz * gz) / g : 0; if (n > 0) { v.vx -= gx / g * n; v.vz -= gz / g * n; } }
            }
            return vur;
        }

        /// <summary>Engelin aracı bir karede itebileceği en uzun yol (m): içine girilen kadar, sıçratmadan.</summary>
        public double Itme(AracDurum v, double dt) => Web ? .5 : Math.Min(.5, .12 + HM.Boy(v.vx, v.vz) * dt * 1.3);

        // gövde dairelerinin engele ne kadar girdiği
        double Girinti(AracDurum v, double x, double z, double y, double yaw, double r, double uc, double yT)
        {
            double s = Math.Sin(yaw), c = Math.Cos(yaw), t = 0; for (int q = 0; q < 3; q++) { if (v.Motor && q == 1) continue; double of = q == 0 ? uc : q == 1 ? 0 : -uc; _n.x = x + s * of; _n.y = y; _n.z = z + c * of; double ax = _n.x, az = _n.z; d.Carp(_n, r, yT, v); t += HM.Boy(_n.x - ax, _n.z - az); } return t;
        }
        /// <summary>İtilen araç hâlâ engelin içindeyse (iki duvar arası): önce eski yönüyle, olmazsa önceki yerinde tutar. Yoksa iki engel aracı her karede bir o yana bir bu yana atar.</summary>
        public void Sabitle(AracDurum v, ref double x, ref double z, double yaw0, double r, double uc, double yT)
        {
            if (Web) return; double y = v.pos.y, g1 = Girinti(v, x, z, y, v.yaw, r, uc, yT); if (g1 < .06) return; double g2 = Girinti(v, x, z, y, yaw0, r, uc, yT); if (g2 < .06) { v.yaw = yaw0; return; }
            double g0 = Girinti(v, v.pos.x, v.pos.z, y, yaw0, r, uc, yT); if (Math.Min(g1, g2) < g0 - .01) { if (g2 < g1) v.yaw = yaw0; return; } x = v.pos.x; z = v.pos.z; v.yaw = yaw0; v.vx = v.vz = v.yawV = 0;
        }

        /// <summary>Hem ileri hem geri denenip kımıldamayan araç en yakın boş yere kayar. true: bu karede kayıyor, sürüş işlenmez.</summary>
        public bool Kurtar(AracDurum v, double dt, double gaz, double r, double uc, double tirman)
        {
            if (Web) return false; var k = v.sik; if (k.t > 0)
            {
                double q = Math.Min(1, dt / k.t); k.t -= dt; v.pos.x += (k.hx - v.pos.x) * q; v.pos.z += (k.hz - v.pos.z) * q; v.pos.y += (k.hy - v.pos.y) * q; v.yaw = HM.Sar(v.yaw + HM.Sar(k.hyaw - v.yaw) * q); v.vx = v.vz = v.yawV = v.speed = 0; if (k.t <= 0) k.Sifirla(v.pos.x, v.pos.z); return true;
            }
            if (HM.Boy(v.pos.x - k.ux, v.pos.z - k.uz) > 3.5) { k.ux = v.pos.x; k.uz = v.pos.z; k.uI = k.uG = 0; } if (gaz > .3) k.uI += dt; else if (gaz < -.3) k.uG += dt; bool uzun = k.uI > 4 && k.uG > 4; // bir iki metrelik çukurda gidip geliyor
            if (!uzun && HM.Boy(v.pos.x - k.x, v.pos.z - k.z) > .8) { k.Sifirla(v.pos.x, v.pos.z); return false; } if (gaz > .3) k.ileri += dt; else if (gaz < -.3) k.geri += dt; if (!uzun && (k.ileri < .9 || k.geri < .9 || k.ileri + k.geri < 2.6)) return false; k.ileri = k.geri = k.uI = k.uG = 0;
            k.tekrar = HM.Boy(v.pos.x - k.sx, v.pos.z - k.sz) < 4.5 ? Math.Min(6, k.tekrar + 1) : 0; if (uzun && k.tekrar < 2) k.tekrar = 2; // aynı yerde yine sıkıştıysa daha uzağa bakılır
            double y = v.pos.y, acik = k.tekrar > 0 ? 4 : 2.4; for (double u = .4 + Math.Min(3, k.tekrar) * 1.3; u < 4.3 + k.tekrar * 1.3; u += .35) for (int i = 0; i < 16; i++) for (int j = 0; j < 5; j++)
                    {
                        double a = v.yaw + i * Math.PI / 8, x = v.pos.x + Math.Sin(a) * u, z = v.pos.z + Math.Cos(a) * u, w = v.yaw + (j == 0 ? 0 : j == 1 ? .4 : j == 2 ? -.4 : j == 3 ? .9 : -.9), g = d.Zemin(x, z, y); if (Math.Abs(g - y) > 1.3 + k.tekrar * .4 || d.Derin(x, z) > .8 && g < 0) continue;
                        if (Girinti(v, x, z, g, w, r + .06, uc, g + tirman) > .001) continue; double s = Math.Sin(w), c = Math.Cos(w); bool yol = false; // önü ya da arkası da açık olmalı
                        for (int m = -1; m < 2 && !yol; m += 2) { yol = true; for (double q = acik * .5; q <= acik && yol; q += acik * .5) { double X = x + s * q * m, Z = z + c * q * m, G = d.Zemin(X, Z, g); yol = G - g < q * .7 && Girinti(v, X, Z, G, w, r, uc, G + tirman) < .001; } } if (!yol) continue;
                        k.hx = k.sx = x; k.hz = k.sz = z; k.hy = g; k.hyaw = w; k.t = Math.Max(.25, u / 7); return true;
                    }
            k.sx = v.pos.x; k.sz = v.pos.z; return false; // bulunamadı: sonraki denemede daha uzağa bakılır
        }
    }

    /// <summary>Aracın sıkışma sayacı ve kurtulurken gideceği yer.</summary>
    public sealed class SikismaDurumu { public double x, z, ileri, geri, hx, hy, hz, hyaw, t, sx = 1e9, sz = 1e9, ux, uz, uI, uG; public int tekrar; public void Sifirla(double X, double Z) { x = X; z = Z; ileri = geri = t = 0; } }
}
