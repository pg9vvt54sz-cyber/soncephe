using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Yüzen gövdenin görünüm durumu (web/aliYuz.js yuzDurum): kulaç evresi, gidiş ve dalış payı, eğim ve yatış. Ağdaki oyuncuda hız konum farkından gelir.</summary>
    public sealed class YuzmeDurumu
    {
        public double w, t, f = .06, git, dal, eg, ro, yon, hz; public bool bit = true, var;
        public void Kare(double hiz, double vy, double dalD, double kokYon, double dt)
        {
            if (!var || bit) { var = true; bit = false; t = 0; f = .06; git = 0; dal = dalD > .5 ? 1 : 0; eg = ro = 0; yon = kokYon; hz = hiz; }
            t += dt; hz += (hiz - hz) * HM.Pay(dt, 9); double v = HM.Boy(hz, vy);
            git += (HM.Yum(.35, 1.5, Math.Max(hz, Math.Abs(vy) * .8)) - git) * HM.Pay(dt, 5); dal += (HM.Yum(.25, .75, dalD) - dal) * HM.Pay(dt, 5.5);
            f += dt * (dal > .5 ? .52 + .075 * v : .42 + .10 * v) * Math.Max(.35, git); // kulaç sıklığı hızla artar
            double e = HM.Kis(Math.Atan2(vy, Math.Max(hz, .9)), -1.25, 1.1) * Math.Max(dal, vy < -.4 ? .8 : 0); eg += (e - eg) * HM.Pay(dt, 4.5);
            double dn = HM.Kis(HM.Sar(kokYon - yon) / Math.Max(dt, .004), -5, 5); yon = kokYon; ro += (HM.Kis(-dn * .16, -.5, .5) * git - ro) * HM.Pay(dt, 5);
        }
        public void Bitti() { bit = true; }
    }

    /// <summary>Nefes ve dikey yüzme (web/dalis97.js dalisKur): EĞİL/YAT basılıyken dalar, ZIPLA basılıyken çıkar; su altında bakış yukarı/aşağı da yön verir.</summary>
    public sealed class DalisMotoru
    {
        // DALIS
        public const double En = 4.3, InHiz = 1.35, CikHiz = 1.7, Sure = 30, Dol = 4, Zarar = 10, Bas = .45;
        public double nefes = 1; public bool altta; internal double asagi, yukari, suT; double z; bool _uyari;
        readonly IHareketOlay O;
        /// <summary>Nefes azaldı uyarısı ve su altına giriş/çıkış arayüz ve ses için.</summary>
        public event Action NefesAz; public event Action<bool> SuAlti;
        public DalisMotoru(IHareketOlay o) { O = o; }
        public void Asagi() { asagi = .5; yukari = 0; }
        public void Yukari() { yukari = .5; asagi = 0; }
        public void Birak(HareketGovde p) { p.dalD = p.dalV = 0; asagi = yukari = suT = 0; }
        public void Sifirla(HareketGovde p) { Birak(p); nefes = 1; z = 0; }

        public void Kare(HareketGovde p, double dt, bool git, double my, double hiz, double derin, bool inTus, bool cikTus)
        {
            if (!p.suda) { if (p.dalD != 0 || suT != 0) Birak(p); if (nefes < 1) nefes = Math.Min(1, nefes + dt / Dol); return; }
            suT += dt; asagi -= dt; yukari -= dt; double en = Math.Min(En, derin - (git ? .75 : 1.5)); bool ina = asagi > 0 || inTus, cika = yukari > 0 || cikTus;
            double v = 0;
            if (cika) v = CikHiz; else if (ina && en > .6 && suT > 1.2) v = -InHiz; else if (p.dalD > .6 && git && my > .3 && Math.Abs(p.pitch) > .14) v = Math.Sin(p.pitch) * hiz; else if (p.dalD > 0 && p.dalD < .6) v = .5;
            p.dalV += (v - p.dalV) * HM.Pay(dt, 6); double d = p.dalD - p.dalV * dt;
            if (d > en) { d = Math.Max(en, p.dalD - dt * 3); if (!(d > en + .02)) p.dalV = Math.Max(0, p.dalV); }
            if (d <= 0) { d = 0; p.dalV = 0; }
            p.dalD = Math.Max(0, d);
            bool alt = p.dalD > (altta ? Bas - .1 : Bas); if (alt != altta) { altta = alt; O.Ses("su_sicrama", alt ? .22 : .3); if (SuAlti != null) SuAlti(alt); }
            if (alt)
            {
                nefes = Math.Max(0, nefes - dt / Sure);
                if (nefes <= 0) { z += dt; if (z >= 1) { z -= 1; O.Hasar(Zarar); } } else z = 0;
                if (nefes < .25 && !_uyari) { _uyari = true; if (NefesAz != null) NefesAz(); }
            }
            else { z = 0; _uyari = false; nefes = Math.Min(1, nefes + dt / Dol); }
        }

        /// <summary>Su altında kameranın kökten yüksekliği (dalis97.js goz) ve en yüksek yeri (kamera).</summary>
        public static double Goz(HareketGovde p) => .75 - p.dalD - 1.05 * HM.Yum(0, .9, p.dalD);
        public static double KameraUst(HareketGovde p) => p.dalD > .3 ? .75 - 1.1 * HM.Yum(.3, .8, p.dalD) : 1e9;
    }

    /// <summary>Oyuncunun yüzmesi (web/aliYuz.js yuzKur): su yüzünde kulaç, dalma, suya giriş ve sığda ayağa kalkış. Hız karadaki koşuyla aynıdır.</summary>
    public sealed class YuzmeHareketi
    {
        // YUZ
        public const double Hiz = 24 / 3.6, Hizli = 25.5 / 3.6, Ivme = 15, Fren = 9, Don = 7, Kok = 1.15, GirDerin = 1.34, CikDerin = 1.16;
        readonly IHareketDunyasi C; readonly IHareketOlay O; public readonly DalisMotoru dalis; public readonly YuzmeDurumu durum = new YuzmeDurumu();
        public bool acik; public double vx, vz, yon, hiz; double _bat; int _kf; bool _don; HareketGovde _p; readonly Nokta o = new Nokta();
        /// <summary>Suya giriş (düşüş hızı) ve çıkış: silah sırta gider / ele döner. Kulaç: sağ kol mu.</summary>
        public event Action<double> Girdi; public event Action Cikti; public event Action<bool> Kulac;

        public YuzmeHareketi(IHareketDunyasi c, IHareketOlay olay) { C = c; O = olay; dalis = new DalisMotoru(olay); }

        public void Birak(HareketGovde p) { if (!acik) return; acik = false; p.suda = false; durum.Bitti(); }

        /// <summary>true: bu karede oyuncu yüzüyor. Hız suya girişte ve çıkışta sürer.</summary>
        public bool Kare(HareketGovde p, double dt, double simdi, double my, double mx, YuruyusHareketi S, bool hizli, bool inTus, bool cikTus, bool uygun)
        {
            var P = p.pos; double d = C.Derin(P.x, P.z);
            if (acik && (_p != p || !p.suda)) { acik = false; durum.Bitti(); }
            _p = p; // yeni can, araçtan iniş: baştan
            if (!uygun || (acik ? d < CikDerin && !(p.dalD > .4) : d < GirDerin || P.y > -Kok + .55))
            {
                if (acik) { acik = false; p.suda = false; p.dalD = p.dalV = 0; durum.Bitti(); S.Devral(p, vx, vz, yon, simdi); if (Cikti != null) Cikti(); }
                dalis.Kare(p, dt, false, 0, 0, 0, false, false); return false; // karada nefes dolar (web: DAL.kare ayrıca çağrılır)
            }
            if (!acik)
            {
                acik = true; p.suda = true; vx = S.S.vx; vz = S.S.vz; yon = S.S.BakVar ? S.S.bak : p.yaw + HM.PI; p.suY = P.y; p.dalD = 0;
                double w = Math.Min(S.S.vy, -S.S.inis); _bat = w < -4 ? 2.6 : 0; p.dalV = w < -4 ? Math.Max(-9, w * .75) : 0; // yüksekten atlayan suya dalar
                _kf = (int)Math.Floor((durum.var && !durum.bit ? durum.f : 0) * 2); p.durus = 0; if (Girdi != null) Girdi(w);
            }
            double hb = HM.Boy(mx, my), L = Math.Min(1, hb), si = Math.Sin(p.yaw), co = Math.Cos(p.yaw); bool git = L > .05;
            double h = git ? L * (hizli ? Hizli : Hiz) : 0, gx = git ? (-si * my + co * mx) / hb : 0, gz = git ? (-co * my - si * mx) / hb : 0;
            if (_bat > 0) { _bat -= dt; if (dalis.asagi > 0 || p.dalD <= 0 && _bat < 1.8) _bat = 0; else if (_bat < 1.9) dalis.yukari = .2; } // atlayınca kısa süre batar, kendiliğinden yüzeye çıkar
            double dalO = p.dalD; dalis.Kare(p, dt, git, my, h, d, inTus, cikTus);
            double dv = Math.Max(-9, Math.Min(6, (dalO - p.dalD) / Math.Max(dt, 1e-3))), q0 = dv / Math.Max(h, .1), yh = git ? Math.Sqrt(Math.Max(.12, 1 - Math.Min(1, q0 * q0))) : 1; // dalarken ve çıkarken toplam hız sabittir
            double ax = gx * h * yh - vx, az = gz * h * yh - vz, am = HM.Boy(ax, az), k = am > 0 ? Math.Min(1, (git ? Ivme : Fren) * dt / am) : 0; vx += ax * k; vz += az * k;
            o.Al(P); int n = (int)Math.Max(1, Math.Ceiling(HM.Boy(vx, vz) * dt / .2)); p.suY += (-Kok - p.suY) * HM.Pay(dt, 6); P.y = p.suY - p.dalD;
            for (int i = 0; i < n; i++)
            {
                P.x += vx * dt / n; P.z += vz * dt / n; double x = P.x, z = P.z; C.Carp(P, p.radius, Math.Max(P.y, -Kok), 0);
                double ix = P.x - x, iz = P.z - z, il = HM.Boy(ix, iz); if (il > 1e-5) { double q = (vx * ix + vz * iz) / il; if (q < 0) { vx -= q * ix / il; vz -= q * iz / il; } }
            }
            C.Kenar(P, o, dt);
            double en = Math.Max(0, C.Derin(P.x, P.z) - .62); if (p.dalD > en) { p.dalD += Math.Max(en - p.dalD, -dt * 7); P.y = p.suY - p.dalD; } // dip yükseliyorsa gövde dibin üstünde kalır
            hiz = HM.Boy(vx, vz);
            if (git && hiz > .3) { double f = HM.Sar(Math.Atan2(gx, gz) - yon); yon = HM.Sar(yon + HM.Isaret(f) * Math.Min(Math.Abs(f) * HM.Pay(dt, Don), dt * 8)); }
            else if (!git && hiz < .5) { double f = HM.Sar(p.yaw + HM.PI - yon); if (Math.Abs(f) > .9 || _don) { _don = Math.Abs(f) > .05; yon = HM.Sar(yon + f * HM.Pay(dt, 3)); } } // dururken bakışa yavaşça döner
            p.hiz = hiz; p.kosu = false; p.yerde = true; p.vy = 0; if (hiz > .05) { p.yonY = (-vx * si - vz * co) / hiz; p.yonX = (vx * co - vz * si) / hiz; }
            p.legYaw = HM.Sar(p.yaw + HM.PI - yon); p.kok = yon; S.Yerlestir(p, simdi); S.durus.Kare(dt, 0);
            durum.Kare(hiz, Math.Abs(dv) < .15 ? 0 : dv, p.dalD, yon, dt);
            int kq = (int)Math.Floor(durum.f * 2); if (kq != _kf) { _kf = kq; if (durum.git > .5) { O.Ses("su_kulac", durum.dal > .5 ? .14 : .3); if (Kulac != null) Kulac((kq & 1) == 1); } }
            return true;
        }

        public string Durum(HareketGovde p) => hiz > .4 || Math.Abs(p.dalV) > .35 ? "Swim_F" : "Swim_Idle";
    }
}
