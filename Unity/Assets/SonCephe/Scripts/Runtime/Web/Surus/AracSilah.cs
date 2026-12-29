using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Nişan alan kişinin bu karedeki bakışı: hedef nokta (crossPoint), bakış yönü, nişan basılı mı.</summary>
    public struct NisanGirdi { public double hx, hy, hz, yaw, pitch; public bool ates, nisan; }

    /// <summary>
    /// Araç silahlarının nişanı (web/top51.js, tarama83.js): tank topunun kule ve namlu dönüşü ile balistik açısı, hava makinelisi, dönen kapaklı tarama.
    /// Ateşi, mermi sayısını ve hasarı sunucu denetler; Ates() yalnız ne gönderileceğini söyler.
    /// </summary>
    public sealed class AracSilah
    {
        // top51.js TOP, MG, MGT (süreler ms)
        public const double TopHiz = 120, TopG = 12, TopAra = 4200, TopYaricap = 8, TopDon = 1.1, TopKal = .55, TopAlt = -.14, TopUst = .42, TopYuk = 2.25, TopOmur = 6, MgAra = .1, MgMenzil = 340, MgtAra = .09, MgtDol = 4500, MgtDon = 4.2, MgtKal = 3, MgtAlt = -.22, MgtUst = .55; public const int TopHak = 20, MgtSerit = 300;
        /// <summary>Son nişan: namlu ucu, yön, hedefe uzaklık, kulenin hedeften sapması, bu yöne ateş edilemez.</summary>
        public readonly Nokta o = new Nokta(), yon = new Nokta(0, 0, 1); public double uzak, sapma; public bool disarida; readonly Nokta _d = new Nokta();
        double ate; AracDurum son; bool bekle;

        public static int Hak(AracDurum v) { if (v.mermi < 0) v.mermi = v.olcu.kuleTop ? TopHak : v.bil.makineli ? MgtSerit : v.sur != null && v.sur.id == "Helikopter" ? 500 : v.bil.jet ? 600 : 400; return v.mermi; }
        /// <summary>Bu koltuktaki oyuncu aracın silahını kullanır mı? topcuVar: nişancı koltuğunda başkası oturuyor.</summary>
        public static bool Kullanir(AracDurum v, int koltuk, bool topcuVar)
        {
            if (v == null || v.bozuk || !(v.olcu.kuleTop || v.bil.makineli || v.olcu.ucu.Length > 0)) return false;
            return v.bil.makineli ? koltuk == 1 : v.Siper ? koltuk < 2 : v.bil.hava == 2 ? koltuk == 0 : koltuk == 1 || koltuk == 0 && !topcuVar;
        }
        /// <summary>Hedefe düşen mermi yolu: gereken namlu eğimi.</summary>
        public static double Balistik(double dx, double dy) { double v2 = TopHiz * TopHiz, k = v2 * v2 - TopG * (TopG * dx * dx + 2 * dy * v2); return k < 0 ? .5 : Math.Atan2(v2 - Math.Sqrt(k), TopG * Math.Max(.5, dx)); }

        void Bakis(in NisanGirdi g, Nokta q) { double cp = Math.Cos(g.pitch); q.x = -Math.Sin(g.yaw) * cp; q.y = Math.Sin(g.pitch); q.z = -Math.Cos(g.yaw) * cp; }
        /// <summary>Kuleyi ya da silahı hedefe döndürür ve namlu ucunu, yönünü hesaplar.</summary>
        public void Nisan(AracDurum v, double dt, in NisanGirdi g)
        {
            if (son != v) { son = v; ate = 0; bekle = g.ates; } if (!g.ates) bekle = false;
            if (v.bil.makineli) Tarama(v, dt, g); else if (v.olcu.kuleTop) Top(v, dt, g); else Hava(v, g);
        }
        void Top(AracDurum v, double dt, in NisanGirdi g)
        {
            o.Al(v.pos); o.y += v.olcu.yuk > 0 ? v.olcu.yuk : TopYuk; double dx = g.hx - o.x, dz = g.hz - o.z, hz = HM.Boy(dx, dz); uzak = hz; double yw = Math.Atan2(dx, dz), pt = Balistik(hz, g.hy - o.y); if (hz < 5) { yw = g.yaw + HM.PI; pt = 0; }
            var m = AracUzay.Kasa(v, false); m.TersYon(Math.Sin(yw) * Math.Cos(pt), Math.Sin(pt), Math.Cos(yw) * Math.Cos(pt), _d); double hy = Math.Atan2(_d.x, _d.z), hp = HM.Kis(Math.Asin(HM.Kis(_d.y, -1, 1)), TopAlt, TopUst), f = HM.Sar(hy - v.ky), f2 = hp - v.kp, en = TopDon * dt;
            v.ky = HM.Sar(v.ky + HM.Kis(f, -en, en)); v.kp += HM.Kis(f2, -TopKal * dt, TopKal * dt); sapma = Math.Abs(f) + Math.Abs(f2); disarida = false; m.Yon(Math.Sin(v.ky) * Math.Cos(v.kp), Math.Sin(v.kp), Math.Cos(v.ky) * Math.Cos(v.kp), yon);
        }
        void Hava(AracDurum v, in NisanGirdi g)
        {
            var L = v.olcu.ucu; int k = v.namlu = (v.namlu + (L.Length > 1 ? 1 : 0)) % L.Length; var m = AracUzay.Kasa(v); m.Nokta(L[k][0], L[k][1], L[k][2], o); double dx = g.hx - o.x, dy = g.hy - o.y, dz = g.hz - o.z, u = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (u < 12) { Bakis(g, _d); dx = _d.x; dy = _d.y; dz = _d.z; }
            double l = Math.Sqrt(dx * dx + dy * dy + dz * dz); yon.x = dx / l; yon.y = dy / l; yon.z = dz / l; uzak = Math.Min(MgMenzil, u); m.TersYon(yon.x, yon.y, yon.z, _d); double y = Math.Atan2(_d.x, _d.z), pt = Math.Asin(HM.Kis(_d.y, -1, 1)); sapma = 0;
            if (v.bil.hava == 2) { disarida = false; if (Math.Abs(y) > .30 || Math.Abs(pt) > .30) { m.Yon(0, 0, 1, yon); uzak = 260; } } else { disarida = Math.Abs(y) > 2.05 || pt > .28 || pt < -1.18; v.ky = y; v.kp = HM.Kis(pt, -1.2, .3); }
        }
        void Tarama(AracDurum v, double dt, in NisanGirdi g)
        {
            var HK = v.olcu.kuleG; var PV = v.olcu.kuleP; var m = AracUzay.Kasa(v); double hy, hp;
            if (g.nisan) { Bakis(g, _d); m.TersYon(_d.x, _d.y, _d.z, _d); hy = Math.Atan2(_d.x, _d.z); hp = Math.Asin(HM.Kis(_d.y, -1, 1)); }
            else { m.TersNokta(g.hx, g.hy, g.hz, 1, _d); double x = _d.x - HK[0], z = _d.z - HK[2], r = HM.Boy(x, z); if (r < 3.5) { m.TersYon(-Math.Sin(g.yaw), 0, -Math.Cos(g.yaw), _d); hy = Math.Atan2(_d.x, _d.z); hp = g.pitch; } else { hy = Math.Atan2(x, z); hp = Math.Atan2(_d.y - HK[1] - PV[1] - .064, r - PV[2]); } }
            hp = HM.Kis(hp, MgtAlt, MgtUst); double f = HM.Sar(hy - v.ky), q = hp - v.kp; v.ky = HM.Sar(v.ky + HM.Kis(f, -MgtDon * dt, MgtDon * dt)); v.kp += HM.Kis(q, -MgtKal * dt, MgtKal * dt); sapma = Math.Abs(f) + Math.Abs(q); disarida = false;
            var n = AracUzay.Namlu(v).Otele(0, .03, -.36); n.Nokta(0, .034, 1.0, o); n.Yon(0, 0, 1, yon); double dx = g.hx - o.x, dy = g.hy - o.y, dz = g.hz - o.z, u = Math.Sqrt(dx * dx + dy * dy + dz * dz); uzak = Math.Min(MgMenzil, u); if (u > 6 && (dx * yon.x + dy * yon.y + dz * yon.z) / u > .985) { yon.x = dx / u; yon.y = dy / u; yon.z = dz / u; }
        }

        /// <summary>Top bu karede ateşlenir mi? Ateşlenirse mermi düşer, doldurma başlar; uc: namlu ucu (dünya).</summary>
        public bool TopAt(AracDurum v, double simdi, Nokta uc, double sureKati = 1)
        {
            if (bekle || v.dolum > simdi || Hak(v) <= 0) return false; v.mermi--; v.dolum = simdi + TopAra * sureKati; v.geri = 1; v.kT = simdi; var u = v.olcu.kuleUc; AracUzay.Namlu(v).Nokta(u[0], u[1], u[2], uc); Tepme(v); return true;
        }
        /// <summary>Topun geri tepmesi gövdeyi sallar.</summary>
        public static void Tepme(AracDurum v) { v.egVx -= Math.Cos(v.ky) * .55; v.egVz -= Math.Sin(v.ky) * .35; }
        /// <summary>Makineli: bu karede kaç mermi çıkar (saniyede 10–11). Mermi yoksa 0.</summary>
        public int MakineliAt(AracDurum v, double dt, double simdi, bool ates)
        {
            double ara = v.bil.makineli ? MgtAra : MgAra; ate = Math.Min(ate + dt, .2); if (!ates || bekle) { ate = Math.Min(ate, ara); return 0; } int n = 0;
            while (ate >= ara) { ate -= ara; if (disarida || v.bil.makineli && v.dolum > simdi) continue; if (Hak(v) <= 0) { if (!v.bil.makineli) continue; v.mermi = MgtSerit; } v.mermi--; if (v.bil.makineli && v.mermi <= 0) v.dolum = simdi + MgtDol; n++; }
            return n;
        }
        public bool Bos(AracDurum v) => Hak(v) <= 0 && !v.bil.makineli;
        /// <summary>Doldurma göstergesi 0–1.</summary>
        public double Dolum(AracDurum v, double simdi) { double kal = Math.Max(0, v.dolum - simdi); return v.olcu.kuleTop ? 1 - kal / TopAra : v.bil.makineli ? kal > 0 ? 1 - kal / MgtDol : (double)Hak(v) / MgtSerit : (double)Hak(v) / (v.sur.id == "Helikopter" ? 500 : v.bil.jet ? 600 : 400); }
        /// <summary>Merminin gerçekten düşeceği yer (göstergedeki halka).</summary>
        public void Dusus(AracDurum v, Nokta q) { double u = Math.Max(8, uzak); if (!v.olcu.kuleTop) { q.x = o.x + yon.x * u; q.y = o.y + yon.y * u; q.z = o.z + yon.z * u; return; } double s = u / (TopHiz * Math.Max(.3, HM.Boy(yon.x, yon.z))); q.x = o.x + yon.x * TopHiz * s; q.y = o.y + yon.y * TopHiz * s - .5 * TopG * s * s; q.z = o.z + yon.z * TopHiz * s; }
        /// <summary>Kullanılmayan araçlarda geri tepme söner, uzaktakinin kulesi pakete yaklaşır.</summary>
        public static void Dinlen(AracDurum v, double dt, bool ben) { if (v.geri > 0) v.geri = Math.Max(0, v.geri - dt * 1.7); if (ben || double.IsNaN(v.kyH)) return; double e = HM.Pay(dt, 9); v.ky = HM.Sar(v.ky + HM.Sar(v.kyH - v.ky) * e); v.kp += (v.kpH - v.kp) * e; }
    }

    /// <summary>Havada giden tank ya da uçak mermisi: yay çizer, engelde durur (top51.js mermiler, arac56.js bombalar).</summary>
    public sealed class YayliMermi
    {
        public readonly Nokta x = new Nokta(), v = new Nokta(); public double t, g, omur; /// <summary>ben: yerel oyuncunun mermisi.</summary>
        public bool var_, vurdu, ben;
        public void At(double px, double py, double pz, double vx, double vy, double vz, double yercekimi, double sure) { x.x = px; x.y = py; x.z = pz; v.x = vx; v.y = vy; v.z = vz; g = yercekimi; omur = sure; t = 0; var_ = true; vurdu = false; }
        /// <summary>Tank topu: tek adımda ilerler. Çarptığı karede vurdu olur.</summary>
        public void TopAdim(ISurusDunyasi d, double dt)
        {
            if (!var_) return; t += dt; v.y -= g * dt; double h = Math.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z), L = h * dt, dx = v.x / h, dy = v.y / h, dz = v.z / h, q = d.Isin(x.x, x.y, x.z, dx, dy, dz, L), n = Math.Min(q, L); x.x += dx * n; x.y += dy * n; x.z += dz * n; double y = d.Zemin(x.x, x.z, x.y + 1.5); vurdu = q < L || x.y < y; if (x.y < y) x.y = y + .1; if (vurdu || t > omur) var_ = false;
        }
        /// <summary>Uçak bombası: 0,05 sn'lik alt adımlarla düşer.</summary>
        public void BombaAdim(ISurusDunyasi d, double dt)
        {
            if (!var_) return; t += dt; int n = (int)Math.Max(1, Math.Ceiling(dt / .05)); double k = dt / n; bool bit = false;
            for (int i = 0; i < n && !bit; i++) { v.y -= g * k; double h = Math.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z), L = h * k, dx = v.x / h, dy = v.y / h, dz = v.z / h, q = d.Isin(x.x, x.y, x.z, dx, dy, dz, L), m = Math.Min(q, L); x.x += dx * m; x.y += dy * m; x.z += dz * m; if (q < L || x.y < Math.Max(-.2, d.Zemin(x.x, x.z, x.y + 1.5))) bit = true; }
            if (bit || t > 14) { var_ = false; vurdu = bit; }
        }
    }
}
