using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Serbest düşüş ve paraşüt (web/havaSur.js, hareket.js havaDurum). Süzülme, dalış, yana dönüş, frenleme ve kanadın dönüşü burada hesaplanır.</summary>
    public sealed class HavaHareketi
    {
        // HAVA
        public const double Bos = 10, Ileri = 31, Dalis = 13, Yan = 15, Dus = 38, Suzul = 35, Dal = 65, PBos = 5.5, PIleri = 14, PFren = 1.2, PIn = 6.2, PInIleri = 8.2, PInDik = 13.5, PInFren = 4.2, PDon = 1.7, PYum = 2.6, DalB = .8; // DalB: çubuk boşken dimdik aşağı bakışın dalış payı

        // kalıcı durum: gövdenin yönü, dönüş hızı, dalış payı · çıktı: hedef hız (vy aşağı +), ivmeler (1/sn), fren, ip çekme −1…1
        public double y = double.NaN, w, dal, vx, vz, vy, k, kd, fren, yon;

        public void Sur(double mx, double my, double yaw, double pitch, double alt, bool par, double dt)
        {
            double L = Math.Min(1, HM.Boy(mx, my)), sx = -Math.Sin(yaw), sz = -Math.Cos(yaw), rx = -sz, rz = sx;
            if (double.IsNaN(y)) { y = yaw; w = 0; dal = 0; }
            double il = HM.Kis(my, 0, 1); bool geri = my < -.25 && -my > Math.Abs(mx) * .8;
            if (!par)
            {
                double bos = my < -.1 ? 0 : HM.Kis((-pitch - .62) / .55, 0, 1) * DalB * (1 - .6 * Math.Min(1, Math.Abs(mx))), d = my < .1 ? bos : Math.Max(bos, HM.Kis((-pitch - .28) / .72, 0, 1) * Math.Min(1, my * 1.3)); /* çubuksuz da aşağı bakınca dalınır */ dal += (d - dal) * HM.Pay(dt, 2.6);
                double hd = yaw - (L > .12 && !geri ? Math.Atan2(mx, Math.Max(0, my) + .55) : 0), f = HM.Sar(hd - y), hw = HM.Kis(f * 3.2, -2.6, 2.6); w += (hw - w) * HM.Pay(dt, 7); y = HM.Sar(y + w * dt);
                double v = my > .1 ? Bos + (Ileri - Bos - (Ileri - Dalis) * d) * il : my < -.1 ? Bos * (1 + .9 * Math.Max(-1, my)) : Bos + (Dalis - Bos) * d, yn = mx * (Yan - 7 * d);
                vx = sx * v + rx * yn; vz = sz * v + rz * yn; vy = my > .1 ? Dus - (Dus - Suzul) * il * (1 - d) + (Dal - Dus) * d : Dus + 3 * HM.Kis(my, -1, 0) + (Dal - Dus) * d;
                k = 1.7; kd = 1.3 + .9 * dal; fren = 0; yon = 0; return;
            }
            {
                dal *= Math.Exp(-dt * 4);
                double hd = L > .15 && !geri ? yaw - HM.Kis(Math.Atan2(mx, Math.Max(my, 0) + 1e-3), -.84, .84) : yaw, f = HM.Sar(hd - y), en = PDon * (L > .15 ? .45 + .55 * L : .55), hw = HM.Kis(f * 2.4, -en, en); // kanat en çok 48° döner
                w += (hw - w) * HM.Pay(dt, 4); y = HM.Sar(y + w * dt);
                double git = geri ? 0 : HM.Kis(L * 1.05, 0, 1), dik = HM.Kis((-pitch - .45) / .6, 0, 1) * git, fr = geri ? HM.Kis(-my, 0, 1) : 0, v = PBos + (PIleri - PBos) * git - 3.5 * dik - (PBos - PFren) * fr;
                double ac = HM.Sar(y - yaw), yn = L > .15 && !geri ? y + (Math.Abs(ac) < .84 ? ac * .6 : HM.Isaret(ac) * .504) : y;
                vx = -Math.Sin(yn) * v; vz = -Math.Cos(yn) * v; vy = alt < 5 ? 2.6 : PIn + (PInIleri - PIn) * git + (PInDik - PInIleri) * dik - (PIn - PInFren) * fr;
                k = 2.2; kd = PYum; fren = fr; yon = HM.Kis(-w / 1.1, -1, 1);
            }
        }
    }

    /// <summary>Uçan gövdenin duruşu (web/hareket.js havaDurum): dalış, süzülme, fren, yana yatış, paraşüt ipleri ve kökün eğimi.</summary>
    public sealed class HavaDurusu
    {
        public double dal = .1, il, fr, yan, par, ac, t, x = .5, z, vy, vh, ys, cl, cr; public bool var;
        static double Ss(double a, double b, double v) { v = HM.Kis((v - a) / (b - a), 0, 1); return v * v * (3 - 2 * v); }
        public void Basla(bool p, double hizY, double hizX) { dal = .1; il = fr = yan = ys = cl = cr = z = 0; x = .5; par = p ? 1 : 0; ac = p ? 9 : 0; vy = hizY; vh = hizX; t = 0; var = true; }
        /// <summary>vh yatay hız, dy düşme hızı (+ aşağı), sagHiz sağa hız, p paraşüt, f fren 0–1, ip −1…1 (NaN: yatıştan).</summary>
        public void Kare(double hizX, double dy, double sagHiz, bool p, double f, double ip, double dt)
        {
            if (!var) Basla(p, dy, hizX);
            t += dt; vy += (HM.Kis(dy, 0, 80) - vy) * HM.Pay(dt, 7); vh += (HM.Kis(hizX, 0, 45) - vh) * HM.Pay(dt, 6); ys += (HM.Kis(sagHiz, -20, 20) - ys) * HM.Pay(dt, 6);
            double d = p ? 0 : Ss(39, 60, vy), i = p ? 0 : Ss(12, 26, vh) * (1 - d), fh = p ? f : Ss(9, 3, vh) * Ss(37.5, 35.5, vy) * (1 - d);
            dal += (d - dal) * HM.Pay(dt, 5); il += (i - il) * HM.Pay(dt, 4.5); fr += (fh - fr) * HM.Pay(dt, 4.5); yan += (HM.Kis(ys / 13, -1, 1) - yan) * HM.Pay(dt, 4);
            if (p) { ac += dt; par += (1 - par) * HM.Pay(dt, 6.5); } else { par += (0 - par) * HM.Pay(dt, 6); ac = 0; }
            double q = double.IsNaN(ip) ? yan : ip; cl += (HM.Kis(-q, 0, 1) + fr * .9 - cl) * HM.Pay(dt, 6); cr += (HM.Kis(q, 0, 1) + fr * .9 - cr) * HM.Pay(dt, 6);
            double sal = Math.Exp(-ac * 1.15) * Math.Sin(ac * 4.6), ses = 1 + dal * .6; // açılış darbesi: gövde öne savrulup sönümlenerek sallanır
            double hx = .03 + .06 * il + 1.34 * dal - .34 * fr + Math.Sin(t * 1.7) * .03 * (1 - dal), px = -.62 * sal + Math.Sin(t * 1.1) * .03 + Math.Min(.2, vh * .0145) * (1 - fr) - fr * .1;
            x = hx + (px - hx) * par; z = yan * (.52 - .22 * dal) * (1 - par) + (yan * .22 + Math.Sin(t * 1.35) * .035) * par + Math.Sin(t * 2.3 * ses) * .018 * (1 - par);
        }
    }
}
