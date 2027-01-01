using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Paletli siper tanklarının sürüşü (web/tank52.js K.sur, K.uzak, K.goruntu): olduğu yerde döner, yana kaymaz, yokuşta ve dönerken yavaşlar.</summary>
    public sealed class TankSurus
    {
        /// <summary>Palet ortasının x'i, bakla aralığı, ön ve yan teker yarıçapı (m).</summary>
        public const double IzX = 1.02, Adim = 10.88 / 64, OnTeker = .49, YanTeker = .38;
        readonly ISurusDunyasi d; readonly KaraSurus kara; readonly Nokta _n = new Nokta();
        public TankSurus(ISurusDunyasi dunya, KaraSurus k) { d = dunya; kara = k; }

        double Q(AracDurum v, double s, double c, double o, double l, double y) => d.Zemin(v.pos.x + s * o + c * l, v.pos.z + c * o - s * l, y);
        // gövdenin zemine oturması: dört palet ucu + orta
        double Otur(AracDurum v, double dt, double y, double k)
        {
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), b = 1.75, e = IzX, os = Q(v, s, c, b, e, y), og = Q(v, s, c, b, -e, y), as_ = Q(v, s, c, -b, e, y), ag = Q(v, s, c, -b, -e, y), yo = (os + og) / 2, ya = (as_ + ag) / 2, ys = (os + as_) / 2, yg = (og + ag) / 2;
            double h = Math.Max((yo + ya) / 2, Math.Min(Q(v, s, c, 0, 0, y), Math.Max(yo, ya)) - .15) + Math.Max(0, Math.Abs(yo - ya) / 2 - Math.Tan(GovdeYer.EgX) * b); GovdeYer.Egil(v, dt, Math.Atan2(ya - yo, b * 2), Math.Atan2(ys - yg, e * 2), k); return h;
        }

        public void Sur(AracDurum v, double dt, SurusGirdi i, bool tb, bool ben)
        {
            double r = v.olcu.wid * .48, uc = v.olcu.len / 2 - r, yaw0 = v.yaw; if (ben && kara.yardim.Kurtar(v, dt, v.can > 0 ? tb ? 1 : i.y : 0, r, uc, 0)) { v.guc = 0; v.pos.y += (Otur(v, dt, v.pos.y + .5, 7) - v.pos.y) * Math.Min(1, dt * 14); v.vy = 0; Goruntu(v, dt, true); return; }
            bool sag = v.can > 0; double gaz = sag ? tb ? 1 : HM.Kis(i.y, -1, 1) : 0, hed = sag ? HM.Kis(i.x, -1, 1) : 0, s0 = Math.Sin(v.yaw), c0 = Math.Cos(v.yaw), f = v.vx * s0 + v.vz * c0, l = v.vx * c0 - v.vz * s0, f0 = f, eg = v.zx; var olay = kara.olay; double simdi = kara.simdi, max = v.max;
            v.dir += (hed - v.dir) * HM.Pay(dt, 11); v.guc += (gaz - v.guc) * HM.Pay(dt, Math.Abs(gaz) < Math.Abs(v.guc) || gaz * v.guc < 0 ? 7 : 1.9); double g = v.guc;
            double EH = max * (tb ? KaraSurus.TurboHiz : 1) * (1 - .3 * Math.Abs(v.dir)) * (1 - HM.Kis(-eg * 1.3, 0, .55)); const double GH = 4.6; // yokuşta ve dönerken yavaşlar
            if (g > .04) f += (f < -.3 ? v.fren * g : v.ivme * (tb ? 1.6 : 1) * g * Math.Max(0, 1 - Math.Pow(Math.Max(0, f) / EH, 1.6))) * dt;
            else if (g < -.04) { if (f > .3) f = Math.Max(0, f + v.fren * g * dt); else f = Math.Min(f, Math.Max(-GH, f + v.ivme * .8 * g * (1 - Math.Min(1, -f / GH)) * dt)); }
            double su = (Math.Abs(gaz) < .05 ? 2.3 + Math.Abs(f) * .30 : 0) + (i.fren ? 6 : 0); if (su != 0) f = KaraSurus.Yavasla(f, su * dt); if (f > EH) f += (EH - f) * HM.Pay(dt, 1.4); if (Math.Abs(f) > .05 && !i.fren) f += 9.8 * Math.Sin(eg) * .22 * dt;
            double h = Math.Abs(f), w = -v.dir * (1.15 + (.72 - 1.15) * HM.Kis(h / max, 0, 1)); v.yawV += (w - v.yawV) * HM.Pay(dt, 6); if (Math.Abs(v.yawV) < .002 && hed == 0) v.yawV = 0; v.yaw = HM.Sar(v.yaw + v.yawV * dt); l *= Math.Exp(-dt * 9);
            double s2 = Math.Sin(v.yaw), c2 = Math.Cos(v.yaw); v.vx = s2 * f + c2 * l; v.vz = c2 * f - s2 * l; double vur = kara.yardim.Engel(v, dt), x = v.pos.x + v.vx * dt, z = v.pos.z + v.vz * dt, y = v.pos.y; // palet yana kaymaz: hız gövdeyle birlikte döner
            double ix = 0, iz = 0, don = 0;
            for (int q = 0; q < 3; q++) { double o = q == 0 ? uc : q == 1 ? 0 : -uc; _n.x = x + s2 * o; _n.y = y; _n.z = z + c2 * o; double ax = _n.x, az = _n.z; d.Carp(_n, r, y, v); double dx = _n.x - ax, dz = _n.z - az; if (dx * dx + dz * dz < 1e-6) continue; if (Math.Abs(dx) > Math.Abs(ix)) ix = dx; if (Math.Abs(dz) > Math.Abs(iz)) iz = dz; don += (dx * c2 - dz * s2) * HM.Isaret(o); }
            if (ix != 0 || iz != 0)
            {
                double L = HM.Boy(ix, iz), nx = ix / L, nz = iz / L, vn = v.vx * nx + v.vz * nz; double it = kara.yardim.Itme(v, dt); x += HM.Kis(ix, -it, it); z += HM.Kis(iz, -it, it); if (vn < 0) { vur = -vn; v.vx -= nx * vn * 1.02; v.vz -= nz * vn * 1.02; v.vx *= 1 - Math.Min(.4, vur * .04); v.vz *= 1 - Math.Min(.4, vur * .04); }
                v.yaw += HM.Kis(don, -.3, .3) * .3 * Math.Min(1, h / 3 + .25); kara.yardim.Sabitle(v, ref x, ref z, yaw0, r, uc, y);
            }
            v.pos.x = x; v.pos.z = z; f = v.vx * s2 + v.vz * c2; v.speed = f;
            if (vur > 5 && ben && !(v.crT > simdi)) { v.crT = simdi + 500; olay?.Ses("carpma", x, y, z, Math.Min(1, vur / 12), .8, 0); olay?.Sars(Math.Min(.45, .12 + vur * .025), .3); olay?.CarpmaHasari(v, (int)HM.Yuvarla((vur - 4) * 8)); }
            double hy = Otur(v, dt, y, 7);
            if (y > hy + .12) { v.vy -= 12 * dt; v.pos.y = Math.Max(hy, y + v.vy * dt); if (v.pos.y == hy) { if (v.vy < -4 && ben) { olay?.Ses("carpma", x, hy, z, .5, .75, 0); olay?.Sars(.28, .3); } v.egVx += v.vy * .05; v.vy = 0; } } else { v.vy = 0; v.pos.y += (hy - y) * Math.Min(1, dt * 14); }
            v.ivm = (f - f0) / Math.Max(dt, .001); Goruntu(v, dt, true); if (!ben) return;
            if (h > 5) { if (!kara.cevrimici) olay?.Ez(v, s2, c2); else if ((v.carT -= dt) <= 0) { v.carT = .15; olay?.Ez(v, s2, c2); } }
            if (h > 1 || Math.Abs(v.yawV) > .2) olay?.Sars(.012 + h * .0022, .1);
        }

        /// <summary>Ağdan gelen tank. yakin: en ayrıntılı iki düzeyden biri çiziliyor.</summary>
        public void Uzak(AracDurum v, double dt, bool yakin)
        {
            double dy = HM.Sar(v.yaw - (double.IsNaN(v.yaw0) ? v.yaw : v.yaw0)) / Math.Max(dt, .001); v.yaw0 = v.yaw; v.yawV += (HM.Kis(dy, -2, 2) - v.yawV) * Math.Min(1, dt * 7); double f = v.speed; v.dir += (HM.Kis(-v.yawV / .8, -1, 1) - v.dir) * Math.Min(1, dt * 6); v.ivm = (f - (double.IsNaN(v.f0) ? f : v.f0)) / Math.Max(dt, .001) * .3; v.f0 = f;
            if (Math.Abs(f) > .5 && (v.ezT -= dt) <= 0) { v.ezT = .25; _n.Al(v.pos); d.Carp(_n, 1.2, v.pos.y, v); } // başkasının tankı da teli ezer
            if (yakin) v.pos.y += (Otur(v, dt, v.pos.y + .4, 8) - v.pos.y) * Math.Min(1, dt * 10); Goruntu(v, dt, v.dolu);
        }

        /// <summary>Gövde yaylanması ve paletler. cal: motoru çalışıyor.</summary>
        public void Goruntu(AracDurum v, double dt, bool cal)
        {
            double f = v.speed, t = kara.simdi, h = Math.Abs(f), hx = HM.Kis(-v.ivm * .011, -.055, .055), hz = HM.Kis(v.yawV * f * .006, -.05, .05); v.egVz += ((hz - v.egZ) * 60 - v.egVz * 7) * dt; v.egZ += v.egVz * dt; v.egVx += ((hx - v.egX) * 60 - v.egVx * 7) * dt; v.egX += v.egVx * dt;
            double r = Math.Min(1, h / 7 + Math.Abs(v.yawV) * .5); v.yatRx = v.zx; v.yatRz = v.zz; v.kasaRx = HM.Kis(v.egX, -.09, .09) + Math.Sin(t * .0131) * .0035 * r; v.kasaRz = HM.Kis(v.egZ, -.09, .09) + Math.Sin(t * .0173 + 1) * .0045 * r; v.kasaY = Math.Sin(t * .031) * .0016 * (cal ? 1 : 0) + Math.Sin(t * .019) * .006 * r;
            double sl = f - v.yawV * IzX, sg = f + v.yawV * IzX; v.paletV[0] = sl; v.paletV[1] = sg; if (Math.Abs(sl) + Math.Abs(sg) > .01) { v.palet[0] += sl * dt; v.palet[1] += sg * dt; }
        }
    }
}
