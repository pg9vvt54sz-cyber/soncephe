using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Helikopter, küçük uçak ve savaş uçağının uçuşu (web/hava51.js, arac56.js JET). Bakış yönü hedef yöndür.</summary>
    public sealed class HavaSurus
    {
        public struct Sinir { public double en, kalk, stol, oto, yp, al; }
        // hava51.js HELI, UCAK; arac56.js JET
        const double HIleri = 46, HGeri = 14, HYan = 18, HCik = 11, HIn = 10, HDon = 1.35;
        static readonly Sinir s_Ucak = new Sinir { en = 70, kalk = 25, stol = 17, oto = 33, yp = .19, al = 28 }, s_Jet = new Sinir { en = 95, kalk = 34, stol = 24, oto = 50, yp = 0, al = 34 }; public const double JetArk = 175;
        public static Sinir Ucus(AracDurum v) => v.bil != null && v.bil.jet ? s_Jet : s_Ucak;
        // çarpma daireleri: {ileri, yarıçap, yan}; ağırlık merkezi, tavan
        static readonly double[][] s_CzH = { new[] { 5.6, 1.3, 0 }, new[] { 1.5, 1.8, 0 }, new[] { -3, 1.2, 0 }, new[] { -6.8, .7, 0 } }, s_CzU = { new[] { 3.4, .9, 0 }, new[] { 0, 1.1, 0 }, new[] { -3.6, .7, 0 }, new[] { .6, .6, 4.6 }, new[] { .6, .6, -4.6 } }, s_CzJ = { new[] { 6.2, 1, 0 }, new[] { 2.4, 1.3, 0 }, new[] { -2.4, 1.3, 0 }, new[] { -6, 1.1, 0 }, new[] { -1.4, .8, 4.2 }, new[] { -1.4, .8, -4.2 } };
        static readonly double[] s_Tk0 = { 1.42, 3.2, 0 }, s_Tk1 = { -1.42, 3.2, 0 }, s_Tk2 = { 0, -5.75, .1 }; static readonly double[][] s_Tek = { s_Tk0, s_Tk1, s_Tk2 };
        public static double AgirlikY(AracDurum v) => v.bil != null && v.bil.jet ? 1.9 : 1.7;
        public static double Tavan(AracDurum v) => v.bil != null && v.bil.jet ? 270 : v.bil != null && v.bil.hava == 1 ? 180 : 230;

        readonly ISurusDunyasi d; public ISurusOlay olay; public double simdi; double tvT, snT; readonly Nokta _a = new Nokta();
        readonly double[] na = new double[3], nb = new double[3], nq = new double[3]; double nm;
        public HavaSurus(ISurusDunyasi dunya, ISurusOlay o = null) { d = dunya; olay = o; }

        public double AltY(double x, double z, double y) => Math.Max(d.Zemin(x, z, y + .3), d.KutuUstu(x, z, y + .3));
        /// <summary>Yerden (ya da çatıdan) yükseklik (m).</summary>
        public double Yukseklik(AracDurum v) => v.pos.y - AltY(v.pos.x, v.pos.z, v.pos.y);

        // helikopter yere üç tekerle basar: ön ikisi ±1,42 / 3,2 m, kuyruk −5,75 m
        void Teker(AracDurum v, double x, double z, double y)
        {
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), tp = Math.Tan(v.zp), m = nm = AltY(x, z, y);
            for (int i = 0; i < 3; i++) { var T = s_Tek[i]; double a = T[0] * Math.Cos(v.zr) + 1.7 * Math.Sin(v.zr), b = T[1] * Math.Cos(v.zp) + 1.7 * Math.Sin(v.zp), q = y - m > 12 ? m : AltY(x + a * c + b * s, z - a * s + b * c, y + b * tp); na[i] = a; nb[i] = b; nq[i] = (q < m - 3.2 ? m : q) - T[2]; }
        }
        double HeliY(double p, double r) { double tp = Math.Tan(p), tr = Math.Tan(r); return Math.Max(Math.Max(nq[0] - nb[0] * tp - na[0] * tr, nq[1] - nb[1] * tp - na[1] * tr), Math.Max(nq[2] - nb[2] * tp - na[2] * tr, nm - .55)) + 1.7 * (1 / Math.Cos(p) - 1); }
        void Yatir(AracDurum v, double dt)
        {
            Teker(v, v.pos.x, v.pos.z, v.pos.y); double k = v.zk = HM.Kis(1 - (v.pos.y - HeliY(0, 0)) / 1.2, 0, 1), e = HM.Pay(dt, 8), p = HM.Kis(Math.Atan2((nq[0] + nq[1]) / 2 - nq[2], nb[0] - nb[2]), -.5, .5) * k, r = HM.Kis(Math.Atan2(nq[0] - nq[1], na[0] - na[1]), -.4, .4) * k; v.zp += (p - v.zp) * e; v.zr += (r - v.zr) * e;
        }
        double YerY(AracDurum v, double x, double z, double y)
        {
            if (v.bil.hava == 1) { Teker(v, x, z, y); return HeliY(v.zp, v.zr); }
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), en = AltY(x, z, y); en = Bas(en, x, z, y, s, c, 1.6, 1.4); en = Bas(en, x, z, y, s, c, -1.6, 1.4); return Bas(en, x, z, y, s, c, 0, -3.4);
        }
        double Bas(double en, double x, double z, double y, double s, double c, double a, double b) => Math.Max(en, Math.Min(en + 1.4, AltY(x + a * c + b * s, z - a * s + b * c, y)));

        double ix, iz;
        void Daire(AracDurum v, double s, double c, double o, double r, double e, double ust) { _a.x = v.pos.x + s * o + c * e; _a.y = v.pos.y; _a.z = v.pos.z + c * o - s * e; double ax = _a.x, az = _a.z; d.Carp(_a, r, v.pos.y + ust, v); double dx = _a.x - ax, dz = _a.z - az; if (Math.Abs(dx) > Math.Abs(ix)) ix = dx; if (Math.Abs(dz) > Math.Abs(iz)) iz = dz; }
        double Carpma(AracDurum v)
        {
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw); ix = iz = 0; var L = v.bil.jet ? s_CzJ : v.bil.hava == 1 ? s_CzH : s_CzU; for (int i = 0; i < L.Length; i++) Daire(v, s, c, L[i][0], L[i][1], L[i][2], .35); if (v.bil.hava == 1 && v.havada) Daire(v, s, c, 1.85, 5.6, 0, 3.1);
            double l = HM.Boy(ix, iz); if (l < .001) return 0; double nx = ix / l, nz = iz / l, vn = v.vx * nx + v.vz * nz; v.pos.x += HM.Kis(ix, -1.5, 1.5); v.pos.z += HM.Kis(iz, -1.5, 1.5); if (vn < 0) { v.vx -= nx * vn * 1.25; v.vz -= nz * vn * 1.25; return -vn; }
            return .01;
        }
        void Darbe(AracDurum v, double h, double k)
        {
            if (h < 3.5 || v.crT > simdi) return; v.crT = simdi + 350; olay?.Ses("carpma", v.pos.x, v.pos.y, v.pos.z, Math.Min(1, .3 + h / 18), 1, 0); olay?.Ses("carpma_metal", v.pos.x, v.pos.y, v.pos.z, .6, 1, 0); olay?.Sars(Math.Min(.7, .15 + h * .03), .4); olay?.CarpmaHasari(v, (int)HM.Yuvarla((h - 3) * k));
        }
        void Sinirla(AracDurum v)
        {
            bool u = false; double X0 = d.SinirX - 12, Z0 = d.SinirZ - 12; if (Math.Abs(v.pos.x) > X0) { v.pos.x = HM.Isaret(v.pos.x) * X0; v.vx = 0; u = true; } if (Math.Abs(v.pos.z) > Z0) { v.pos.z = HM.Isaret(v.pos.z) * Z0; v.vz = 0; u = true; }
            _a.Al(v.pos); if (!(v.bil.hava == 2 && v.havada) && d.Icte(_a))
            {   // harita sınırı: helikopter ve yerdeki uçak hasarsız durur, dışarıda kaldıysa içeri çekilir
                double x = _a.x - v.pos.x, z = _a.z - v.pos.z, l = HM.Boy(x, z), k = l < 4 ? 1 : 1.2 / l, n = Math.Min(0, (v.vx * x + v.vz * z) / l); v.pos.x += x * k; v.pos.z += z * k; v.vx -= x / l * n; v.vz -= z / l * n; if (v.bil.hava == 2) v.hizU = Math.Min(double.IsNaN(v.hizU) ? 0 : v.hizU, 3); u = true;
            }
            if (u && !(snT > simdi)) { snT = simdi + 3000; olay?.Yazi("Harita sınırı", 1.4); }
        }
        void TavanYaz() { if (!(tvT > simdi)) { tvT = simdi + 4000; olay?.Yazi("En yüksek uçuş sınırı", 1.3); } }

        void HeliAdim(AracDurum v, double dt, in SurusGirdi i, double by)
        {
            Yatir(v, dt); if (i.u > 0) v.kon = false; bool sg = v.can > 0; double yer = YerY(v, v.pos.x, v.pos.z, v.pos.y), alt = v.pos.y - yer, s = Math.Sin(v.yaw), c = Math.Cos(v.yaw); v.rot = HM.Kis(v.rot + (sg ? dt / 2.8 : -dt / 5), 0, 1); double kal = HM.Kis((v.rot - .78) / .2, 0, 1), f = v.vx * s + v.vz * c, l = v.vx * c - v.vz * s; v.havada = alt > (v.kon ? .9 : .12);
            if (v.havada || i.u > 0 && kal > .5)
            {   // bakış yönüne döner; hız arttıkça gövde öne yatar
                double dy = HM.Sar(by - v.yaw), hd = HM.Kis(dy * 2.2, -HDon, HDon) * kal; v.yawV += (hd - v.yawV) * HM.Pay(dt, 4); double hf = (i.y > 0 ? i.y * HIleri : i.y * HGeri) * kal, hl = -i.x * HYan * kal; f += (hf - f) * HM.Pay(dt, Math.Abs(hf) > Math.Abs(f) ? .62 : .85); l += (hl - l) * HM.Pay(dt, 1.1);
                double hv = i.u > 0 ? HCik * i.u : i.u < 0 ? HIn * i.u : 0; if (hv < 0) hv = -Math.Min(-hv, 1.3 + Math.Max(0, alt) * .75); if (alt > 180) { hv = Math.Min(hv, -.5); TavanYaz(); } hv = hv * kal - (1 - kal) * 7; v.vy += (hv - v.vy) * HM.Pay(dt, 1.9);
                double yk = 1 - v.zk; v.pi += (HM.Kis(-(hf - f) * .008 - f * .0042, -.34, .30) * yk + v.zp - v.pi) * HM.Pay(dt, 2.4 + v.zk * 4); v.ro += (HM.Kis(-l * .012 - v.yawV * f * .006, -.45, .45) * yk + v.zr - v.ro) * HM.Pay(dt, 2.6 + v.zk * 4);
            }
            else { f *= Math.Exp(-dt * 3); l *= Math.Exp(-dt * 5); v.yawV *= Math.Exp(-dt * 6); v.vy = 0; double e = HM.Pay(dt, 6); v.pi += (v.zp - v.pi) * e; v.ro += (v.zr - v.ro) * e; if (alt > 0) v.pos.y -= alt * e; } // tekerler yere tam oturur
            v.yaw = HM.Sar(v.yaw + v.yawV * dt); double s2 = Math.Sin(v.yaw), c2 = Math.Cos(v.yaw); v.vx = s * f + c * l; v.vz = c * f - s * l; v.pos.x += v.vx * dt; v.pos.z += v.vz * dt; double vur = Carpma(v); if (vur > 3.5) Darbe(v, vur, 62); Sinirla(v); v.pos.y += v.vy * dt; double y2 = YerY(v, v.pos.x, v.pos.z, Math.Max(v.pos.y, yer));
            if (v.pos.y <= y2)
            {
                double h = -v.vy; bool egr = Math.Abs(v.pi - v.zp) + Math.Abs(v.ro - v.zr) > .5; if (v.havada && h > 1) olay?.Ses("inis", v.pos.x, v.pos.y, v.pos.z, .4, 1, 0); if (!(i.u > 0)) v.kon = true; if (h > 6 || egr && h > 3) Darbe(v, h + (egr ? 6 : 0), 80);
                double yk = y2 - v.pos.y; if (yk > 1.2 && Math.Abs(f) > 6) Darbe(v, Math.Abs(f), 60); v.pos.y = y2; v.vy = Math.Max(0, v.vy);
            }
            v.speed = v.vx * s2 + v.vz * c2;
        }

        void UcakAdim(AracDurum v, double dt, in SurusGirdi i, double by)
        {
            bool sg = v.can > 0; var U = Ucus(v); v.gaz = HM.Kis(v.gaz + (Math.Abs(i.y) > .2 ? i.y * dt * .55 : 0), 0, 1); if (!sg) v.gaz = 0; v.rot = HM.Kis(v.rot + ((sg ? .35 + v.gaz * .65 : 0) - v.rot) * HM.Pay(dt, 1.2), 0, 1); double yer = YerY(v, v.pos.x, v.pos.z, v.pos.y), alt = v.pos.y - yer; if (double.IsNaN(v.hizU)) v.hizU = Math.Max(0, v.speed); double h = Math.Max(0, v.hizU), L = HM.Kis((h - U.stol) / (U.kalk - U.stol), 0, 1); v.alcak = alt < U.al && h < U.stol + 27; bool fren = i.y < -.3 && v.gaz < .02;
            h += (v.gaz * U.en - h) * (v.gaz * U.en > h ? .17 * HM.Kis(v.rot * 1.3 - .3, 0, 1) : v.havada ? .11 : .22) * dt; if (v.havada) h -= Math.Sin(v.pi) * 9.8 * .55 * dt; else if (fren) h = Math.Max(0, h - 9 * dt); h = Math.Max(0, h);
            double dy = HM.Sar(by - v.yaw), hd = HM.Kis(dy * 1.6, -1, 1);
            if (!v.havada) { v.yawV += (hd * .9 * HM.Kis(h / 5, 0, 1) - v.yawV) * HM.Pay(dt, 5); bool kalkis = h > U.kalk && (i.u > 0 || h > U.oto); v.vy = 0; v.pi += ((kalkis ? .16 : U.yp * HM.Kis(1 - (h - 8) / 9, 0, 1)) - v.pi) * HM.Pay(dt, 3); v.ro *= Math.Exp(-dt * 6); if (kalkis && v.pi > .10) { v.havada = true; v.vy = 2.5; } }
            else
            {
                v.yawV += (hd * (.35 + .5 * L) - v.yawV) * HM.Pay(dt, 2.6); double hp = i.u > 0 ? .42 * i.u : i.u < 0 ? (alt < 12 ? .16 : .42) * i.u : alt < 7 && h > U.kalk ? .10 : 0; if (alt > Tavan(v)) { hp = Math.Min(hp, -.05); TavanYaz(); } if (L < .6) hp = Math.Min(hp, -.10 * (1 - L));
                v.pi += (hp - v.pi) * HM.Pay(dt, 1.9); v.ro += (HM.Kis(-v.yawV * 1.15 * L, -.95, .95) - v.ro) * HM.Pay(dt, 3); double hv = h * Math.Sin(v.pi) - (1 - L) * 11; v.vy += (hv - v.vy) * HM.Pay(dt, 2.6);
            }
            v.yaw = HM.Sar(v.yaw + v.yawV * dt); double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), yt = v.havada ? Math.Max(.5, Math.Cos(v.pi)) : 1; v.vx = s * h * yt; v.vz = c * h * yt; v.pos.x += v.vx * dt; v.pos.z += v.vz * dt; double vur = Carpma(v); if (vur > .5) { h = Math.Max(0, h - vur * 1.3); if (vur > 3.5) Darbe(v, vur, 58); }
            Sinirla(v); if (v.havada) v.pos.y += v.vy * dt; double y2 = YerY(v, v.pos.x, v.pos.z, Math.Max(v.pos.y, yer));
            if (v.pos.y <= y2 || !v.havada)
            {
                if (v.havada && v.vy <= .5) { double q = -v.vy; bool sert = Math.Abs(v.ro) > .5 || v.pi < -.24; olay?.Ses("inis_sert", v.pos.x, v.pos.y, v.pos.z, .5, 1, 0); olay?.Sars(.12 + q * .02, .3); if (q > 5.5 || sert) Darbe(v, q + (sert ? h * .35 : 0), 75); v.havada = false; v.vy = 0; }
                double yk = y2 - v.pos.y; if (yk > 1.0 && h > 8) { Darbe(v, h * .7, 60); h *= .4; } if (!v.havada) { double dus = v.pos.y - y2; if (dus > .8 && h > U.stol) v.havada = true; else v.pos.y += HM.Kis(y2 - v.pos.y, -dt * 9, 99); } else v.pos.y = y2;
            }
            v.hizU = h; v.speed = h; if (d.Derin(v.pos.x, v.pos.z) > .6 && v.pos.y < .4) Su(v, dt);
        }
        void Su(AracDurum v, double dt) { if ((v.suT += dt) > .5) { v.suT = 0; olay?.CarpmaHasari(v, 260); olay?.Yazi("Araç suya battı", 1.4); } }

        /// <summary>Uçak harita kenarına gelince bakışı kendiliğinden içeri döner. yaw: oyuncunun bakış yönü (web q.yaw), düzeltilmiş hâli döner.</summary>
        double Kenar(AracDurum v, double yaw, double dt)
        {
            double X0 = d.SinirX, Z0 = d.SinirZ, x = v.pos.x, z = v.pos.z, s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), sd = d.Disari(x, z), on = Math.Max(sd, Math.Max(d.Disari(x + s * 60, z + c * 60), d.Disari(x + s * 130, z + c * 130))); // 130 m önden bakar: dönüş sınırda biter
            if (!v.havada || on <= 0 && Math.Abs(x) < X0 - JetArk && Math.Abs(z) < Z0 - JetArk) return yaw; bool dis = Math.Abs(x) > X0 - JetArk && x * s > 0 || Math.Abs(z) > Z0 - JetArk && z * c > 0 || on > 0 && on > sd - 12; if (!dis) return yaw;
            double f = HM.Sar(Math.Atan2(-x, -z) - (yaw + HM.PI)); if (!(snT > simdi)) { snT = simdi + 3000; olay?.Yazi("Harita sınırı · uçak içeri dönüyor", 1.6); } return yaw + HM.Kis(f, -1.4 * dt, 1.4 * dt);
        }

        /// <summary>Pilotun karesi. yaw: oyuncunun bakış yönü (web q.yaw); uçakta yana çubuk ve harita sınırı bakışı değiştirir, yenisi döner. i.u: yüksel +1, alçal −1.</summary>
        public double Pilot(AracDurum v, double dt, in SurusGirdi i, double yaw)
        {
            if (v.can > 0)
            {
                bool ucak = v.bil.hava == 2; if (ucak && Math.Abs(i.x) > .1) yaw -= i.x * dt * 1.1; if (ucak) yaw = Kenar(v, yaw, dt); double by = yaw + HM.PI; int n = (int)Math.Min(4, Math.Ceiling(dt / .034)); for (int j = 0; j < n; j++) if (ucak) UcakAdim(v, dt / n, i, by); else HeliAdim(v, dt / n, i, by);
                if (!ucak && d.Derin(v.pos.x, v.pos.z) > .6 && v.pos.y < .3 && !v.havada) Su(v, dt);
            }
            Gorunus(v, dt); return yaw;
        }
        /// <summary>Pilot koltuğuna geçince uçuş, sunucudan gelen son hâliyle sürer.</summary>
        public void Devral(AracDurum v) { v.havada = Yukseklik(v) > .6; v.hizU = Math.Max(0, v.speed); v.gaz = v.havada ? HM.Kis(v.hizU / Ucus(v).en, .3, 1) : 0; v.vy = 0; v.yawV = 0; v.crT = simdi + 800; }
        /// <summary>Başkasının uçurduğu araç: konum ve yön dışarıda yumuşatılır; eğim, rotor ve hız hedefe yaklaşır.</summary>
        public void Uzak(AracDurum v, double dt, double pi, double ro, double rot, double hiz, bool paketVar)
        {
            if (v.patladi) return;
            if (paketVar) { double e = HM.Pay(dt, 9); v.pi += (pi - v.pi) * e; v.ro += (ro - v.ro) * e; v.rot += (rot - v.rot) * HM.Pay(dt, 2.5); v.speed = hiz; v.gaz = rot; double alt = Yukseklik(v); v.havada = alt > .25; v.alcak = alt < 28 && Math.Abs(hiz) < 44; }
            else { v.speed = 0; v.rot = Math.Max(0, v.rot - dt * .2); if (v.bil.hava == 2 && !v.havada) v.pi += (Ucus(v).yp - v.pi) * HM.Pay(dt, 4); }
            Gorunus(v, dt);
        }
        /// <summary>Rotor, pervane ve iniş takımı.</summary>
        public void Gorunus(AracDurum v, double dt)
        {
            v.yzS += ((v.havada ? 1 : 0) - v.yzS) * HM.Pay(dt, 2.2); double r = v.rot; v.rotorAci = (v.rotorAci + r * r * 30 * dt) % (HM.PI * 2); v.kuyrukAci = (v.kuyrukAci + r * r * 46 * dt) % (HM.PI * 2); v.pervaneAci = (v.pervaneAci + r * 34 * dt) % (HM.PI * 2);
            if (v.bil.hava == 2) { bool c = false; if (v.yzS > .97) { v.tkT += dt; c = v.tkT > 1.2; } else v.tkT = 0; double hd = c && !v.alcak ? 1 : 0; v.tkS += HM.Kis(hd - v.tkS, -dt * .9, dt * .9); }
        }
        /// <summary>Gövdenin dönme merkezi (kök uzayı): y ağırlık merkezi, z yerdeyken küçük uçakta ana teker.</summary>
        public static void Merkez(AracDurum v, out double y, out double z) { double cg = AgirlikY(v); if (v.bil.hava == 2) { y = cg * v.yzS; z = v.bil.jet ? 0 : 1.45 * (1 - v.yzS); } else { y = cg; z = 0; } }
        /// <summary>Vurulan hava aracı yerde: burun ve yatış sabitlenir (hava51.js patla).</summary>
        public static void Patla(AracDurum v, double x, double y, double z, double yaw) { v.patladi = v.bozuk = true; v.can = 0; v.rot = 0; v.pos.x = x; v.pos.y = y; v.pos.z = z; v.yaw = yaw; v.havada = false; v.pi = v.bil.hava == 2 ? -.05 : -.08; v.ro = .16; }
        /// <summary>Sunucu düzeltmesi (k:'uDuz').</summary>
        public static void Duzelt(AracDurum v, double x, double y, double z) { v.pos.x = x; v.pos.y = y; v.pos.z = z; v.vx *= .3; v.vz *= .3; v.vy = 0; v.speed *= .3; if (!double.IsNaN(v.hizU)) v.hizU *= .5; }
    }
}
