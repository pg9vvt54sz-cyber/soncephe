using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Otomobil, motosiklet, zırhlı ve kamyon sürüşü (web/arac.js A.sur, A.uzak, A.goruntu; lastik, yakıt, çarpma hasarı). Paletli tanklar TankSurus'tadır.
    /// Motor nesnesi kullanmaz; kare kare web ile aynı sonucu verir (Tools/Derleme/mantik/SurusTesti.cs).
    /// </summary>
    public sealed class KaraSurus
    {
        public const double TurboHiz = 1.28, TurboIvme = 2.1;
        readonly ISurusDunyasi d; public readonly GovdeYer yer; public readonly TankSurus tank; public readonly SurusYardim yardim; public ISurusOlay olay; readonly Nokta _n = new Nokta();
        /// <summary>Saat (ms; web performance.now) ve maçın sunucuda oynanıp oynanmadığı. Çevrim içinde yakıtı ve hasarı yalnız sunucu yazar.</summary>
        public double simdi; public bool cevrimici;
        /// <summary>Yerel sürücünün turbosu: ac çalışıyor, tut düğme basılı.</summary>
        public bool turboAc, turboTut;
        public KaraSurus(ISurusDunyasi dunya, ISurusOlay o = null) { d = dunya; olay = o; yer = new GovdeYer(dunya); yardim = new SurusYardim(dunya); tank = new TankSurus(dunya, this); }

        // ---- turbo: düğme basılı tutulduğu sürece gaza gerek kalmadan hızlı gider; frende ve geri çekerken kesilir
        public void TurboTut(AracDurum v, bool ac) { if (turboTut == ac) return; turboTut = ac; Turbo(v, ac); }
        public void Turbo(AracDurum v, bool ac)
        {
            if (ac && (v == null || v.can <= 0 || v.yakit == 0 || turboAc || v.Hava || v.Motor || v.olcu.tek.Length > 0 && LastikSay(v.las) >= 2)) return;
            if (turboAc == ac) return; turboAc = ac; if (v != null) { v.tur = ac; olay?.Turbo(v, ac); } if (ac) olay?.Sars(.12, .25);
        }
        bool TurboAdim(AracDurum v, in SurusGirdi i, bool ben) { if (!ben) return false; bool ist = !v.Motor && turboTut && !(i.y < -.4 || i.fren || v.can <= 0); if (turboAc != ist) Turbo(v, ist); v.tur = turboAc; return turboAc; }

        // ---- çarpma: her çarpmada canın %1'i (yavaş) ile %9'u (tam hız); motosiklette biraz çok
        public static int CarpHasar(AracDurum v, double vur) => (int)Math.Max(1, HM.Yuvarla(v.canM * Math.Min(.09, .01 + Math.Max(0, vur - 5.5) * .0036) * (v.Motor ? 1.3 : 1)));

        // ---- lastikler
        public static int LastikSay(int m) { int n = 0; for (; m != 0; m &= m - 1) n++; return n; }
        struct Etki { public double hiz, cek, tut; }
        Etki LastikEtki(AracDurum v)
        {
            var L = v.olcu.tek; int n = LastikSay(v.las); double cek = 0; if (n > 0) for (int i = 0; i < L.Length; i++) if ((v.las >> i & 1) != 0) cek += HM.Isaret(L[i][0]) * (L[i][2] > 0 ? 1 : .55);
            double o = (double)n / L.Length; return new Etki { hiz = 1 - (v.Motor ? .62 : .55) * Math.Pow(o, .8), cek = v.Motor ? Math.Sin(simdi * .007) * .16 * o : HM.Kis(cek, -1.6, 1.6) * .11, tut = 1 - .5 * o };
        }
        /// <summary>Lastik patlar: biti yazar, gövde o köşeye çöker. sessiz: maça sonradan girerken.</summary>
        public bool LastikPatla(AracDurum v, int i, bool sessiz, bool ben)
        {
            var L = v.olcu.tek; if (i < 0 || i >= L.Length || (v.las >> i & 1) != 0) return false; v.las |= 1 << i; LastikGor(v); if (sessiz) return true;
            var w = L[i]; double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), k = v.olcu.olcek, x = v.pos.x + (w[0] * c + w[2] * s) * k, y = v.pos.y + w[1] * k, z = v.pos.z + (-w[0] * s + w[2] * c) * k;
            olay?.Ses("patlama", x, y, z, .42, 2.3, 120); olay?.Ses("sis_bomba", x, y, z, .35, 2.1, 45);
            if (ben) { v.egVz += (w[0] > 0 ? 1 : -1) * .5; olay?.Sars(.14, .25); olay?.Yazi("Lastik patladı · " + LastikAdi(v, i) + (LastikSay(v.las) >= 2 ? " · araç artık gitmez" : ""), 1.8); }
            return true;
        }
        static string LastikAdi(AracDurum v, int i) { var w = v.olcu.tek[i]; return v.Motor ? w[2] > 0 ? "ön" : "arka" : (w[2] > .3 ? "ön" : "arka") + " " + (w[0] > 0 ? "sol" : "sağ"); }
        public static void LastikGor(AracDurum v)
        {
            var L = v.olcu.tek; double k = v.olcu.olcek, sx = 0, sz = 0, sy = 0; for (int i = 0; i < L.Length; i++) if ((v.las >> i & 1) != 0) { double c = L[i][3] / k * .24 / L.Length; sy += c; sx += HM.Isaret(L[i][2]) * c; sz += HM.Isaret(L[i][0]) * c; }
            v.lasY = sy; v.lasX = sx * 2 / Math.Max(1, v.olcu.taban / k); v.lasZ = -sz * 2 / Math.Max(.8, v.olcu.wid * .8 / k);
        }

        // ---- yakıt
        /// <summary>Depoyu yazar. Boşalınca araç durur; ben: sürücüsü yerel oyuncu.</summary>
        public void Yakit(AracDurum v, double miktar, bool ben)
        {
            if (v.yakit < 0) return; double eski = v.yakit; v.yakit = HM.Kis(miktar, 0, 100); if (v.yakit != 0 || eski == 0) return;
            v.speed = v.vx = v.vz = v.yawV = 0; v.turU = v.tur = false; if (ben) { TurboTut(v, false); olay?.Yazi("Benzin yok", 2); }
        }

        double _ex, _ez;
        // kurtulurken: gövde yere oturur
        void Otur(AracDurum v, double dt) { double x = v.pos.x, z = v.pos.z, y = v.pos.y, hy; if (v.Motor) hy = MotorY(x, z, y + .5); else { yer.Zemin(v, x, z, y + .5); hy = yer.hy; GovdeYer.Egil(v, dt, yer.eg, yer.yan, 11); yer.Teker(v, dt, true); } v.vy = 0; v.havaT = 0; v.pos.y += (hy - y) * Math.Min(1, dt * 20); v.speed = 0; Goruntu(v, dt, true); }
        double MotorY(double x, double z, double y) => Math.Max(d.Zemin(x, z, y), d.KutuUstu(x, z, y + .2));

        /// <summary>Bir kare sürüş. ben: sürücü yerel oyuncu (ses, sarsıntı, hasar ve yakıt yalnız onda işlenir).</summary>
        public void Sur(AracDurum v, double dt, SurusGirdi i, bool ben)
        {
            // hızlı giderken kare ikiye üçe bölünür: bir adımda yarım metreden çok yol alınmaz, ince duvar ve direk atlanmaz
            int n = SurusYardim.Web || v.Siper ? 1 : (int)HM.Kis(Math.Ceiling(HM.Boy(v.vx, v.vz) * dt / .5), 1, 4); double ivm = 0; for (int q = 0; q < n && !v.bozuk; q++) { Adim(v, dt / n, i, ben); ivm += v.ivm; } if (n > 1) v.ivm = ivm / n;
        }
        void Adim(AracDurum v, double dt, SurusGirdi i, bool ben)
        {
            if (v.bozuk || v.yakit == 0) return; var o = v.olcu; bool motor = v.Motor; double T0max = v.max;
            int las = o.tek.Length > 0 ? v.las : 0; bool yolda = LastikSay(las) >= 2; if (yolda && v.tur) { if (ben) Turbo(v, false); v.tur = false; } // iki lastik patlaksa araç gitmez
            double gaz = v.can > 0 && !yolda ? i.y : 0; bool tb = !yolda && TurboAdim(v, i, ben); if (v.Siper) { tank.Sur(v, dt, i, tb, ben); return; } if (tb) gaz = 1; bool LEv = las != 0; var LE = LEv ? LastikEtki(v) : default;
            double r = Math.Max(.32, o.wid * .48), uc = Math.Max(0, o.len / 2 - r), yaw0 = v.yaw; if (ben && yardim.Kurtar(v, dt, gaz, r, uc, GovdeYer.Tirman)) { Otur(v, dt); return; }
            double EN = (LEv ? LE.hiz : 1) * T0max * (tb ? v.turboHiz : 1), sn = Math.Sin(v.yaw), cs = Math.Cos(v.yaw), f = v.vx * sn + v.vz * cs, l = v.vx * cs - v.vz * sn, f0 = f; bool hb = i.fren; var D = v.direk; double guc = yardim.Yokus(v, f, gaz, out double cek);
            if (gaz > .05) f += (f < -.4 ? v.fren : v.ivme * (tb ? v.turboIvme : 1) * guc * gaz * Math.Max(0, 1 - Math.Pow(Math.Max(0, f) / EN, 1.7))) * dt;
            else if (gaz < -.05) { if (f > .4) f = Math.Max(0, f + v.fren * gaz * dt); else f = Math.Max(-7 * (motor ? .4 : 1), f + v.ivme * .55 * guc * gaz * dt); }
            else f = Yavasla(f, (.7 + Math.Abs(f) * .11) * dt);
            f += cek * dt; if (hb) f = Yavasla(f, 6.5 * dt); if (f > EN) f += (EN - f) * Math.Min(1, dt * .9);
            if (yolda) { f = Yavasla(f, (2.6 + Math.Abs(f) * .3) * dt); if (ben && Math.Abs(i.y) > .3 && f == 0 && !(v.lasU > simdi)) { v.lasU = simdi + 4000; olay?.Yazi("İki lastik patlak · araç gitmiyor", 1.8); } }
            double h = Math.Abs(f), hed = HM.Kis(i.x - (LEv ? LE.cek * Math.Min(1, h / 5) * (f == 0 ? 1 : HM.Isaret(f)) : 0), -1, 1);
            { double k = h / T0max, hz = Math.Abs(hed) < Math.Abs(v.dir) || hed * v.dir < 0 ? D[4] : D[3] * (1 - .15 * Math.Min(1, k)); v.dir += (hed - v.dir) * (1 - Math.Exp(-dt * hz)); }
            if (Math.Abs(v.dir) < .002) v.dir = 0; // direksiyon: bırakınca çabuk toplar, hızlıyken yavaş kırar
            double ac = D[0] + (D[1] - D[0]) * Math.Pow(HM.Kis(h / T0max, 0, 1), D[2]); v.aci = v.dir * ac; double w = -f / o.taban * Math.Tan(v.aci) * (hb ? 1.35 : 1), en = D[5] / Math.Max(1, h); w = HM.Kis(w, -en, en); v.yawV += (w - v.yawV) * (1 - Math.Exp(-dt * 16)); v.yaw = HM.Sar(v.yaw + v.yawV * dt);
            l *= Math.Exp(-dt * (hb ? 1.9 : D[6]) * (LEv ? LE.tut : 1)); double s2 = Math.Sin(v.yaw), c2 = Math.Cos(v.yaw); // hız dünyada kalır, yanal kısmı tutunmayla söner
            v.vx = sn * f + cs * l; v.vz = cs * f - sn * l; double vur = yardim.Engel(v, dt), x = v.pos.x + v.vx * dt, z = v.pos.z + v.vz * dt, y = v.pos.y;
            // çarpışma: boy boyunca üç daire (motosiklette iki). Küçük taş ve alçak engel durdurmaz, üstünden geçilir
            double ix = 0, iz = 0, don = 0, yT = y + GovdeYer.Tirman;
            for (int q = 0; q < 3; q++)
            {
                if (motor && q == 1) continue; double of = q == 0 ? uc : q == 1 ? 0 : -uc; _n.x = x + s2 * of; _n.y = y; _n.z = z + c2 * of; double ax = _n.x, az = _n.z; d.Carp(_n, r, yT, v); double dx = _n.x - ax, dz = _n.z - az; if (dx * dx + dz * dz < 1e-6) continue;
                if (Math.Abs(dx) > Math.Abs(ix)) ix = dx; if (Math.Abs(dz) > Math.Abs(iz)) iz = dz; don += (dx * c2 - dz * s2) * HM.Isaret(of);
            }
            if (ix != 0 || iz != 0)
            {
                double L = HM.Boy(ix, iz), nx = ix / L, nz = iz / L, vn = v.vx * nx + v.vz * nz; double it = yardim.Itme(v, dt); x += HM.Kis(ix, -it, it); z += HM.Kis(iz, -it, it);
                if (vn < 0) { vur = -vn; double g = vur > 5 ? 1.22 : 1.02; v.vx -= nx * vn * g; v.vz -= nz * vn * g; v.vx *= 1 - Math.Min(.5, vur * .03); v.vz *= 1 - Math.Min(.5, vur * .03); }
                v.yaw += HM.Kis(don, -.3, .3) * .35 * Math.Min(1, h / 3 + .2); yardim.Sabitle(v, ref x, ref z, yaw0, r, uc, yT);
            }
            // tam depo 5 km. Çevrim içi miktarı yalnız sunucu bildirir
            if (ben && v.yakit >= 0 && !cevrimici) { Yakit(v, v.yakit - HM.Boy(x - v.pos.x, z - v.pos.z) * (tb ? .03 : .02), ben); if (v.yakit == 0) { olay?.YakitBitti(v); return; } }
            _ex = v.pos.x; _ez = v.pos.z; v.pos.x = x; v.pos.z = z; f = v.vx * s2 + v.vz * c2; v.speed = f;
            if (vur > 5.5 && ben && !(v.crT > simdi)) { v.crT = simdi + 450; olay?.Ses(vur > 11 ? "carpma_arac" : "carpma", v.pos.x, v.pos.y, v.pos.z, Math.Min(1, vur / 16), 1, 0); olay?.Sars(Math.Min(.5, .1 + vur * .02), .3); olay?.CarpmaHasari(v, CarpHasar(v, vur)); if (v.bozuk) return; }
            // zemin: dört teker ayrı basar, gövdenin altı değmez; yokuşun ucunda dikey hız korunur, araç düz durarak uçar
            double hy, hzx, hzz; if (!motor) { yer.Zemin(v, x, z, y); hy = yer.hy; hzx = yer.eg; hzz = yer.yan; }
            else { double b = o.taban / 2, yo = MotorY(x + s2 * b, z + c2 * b, y), ya = MotorY(x - s2 * b, z - c2 * b, y); hy = Math.Max((yo + ya) / 2, MotorY(x, z, y) - .12); hzx = Math.Atan2(ya - yo, o.taban); hzz = 0; }
            double yIlk = y; if (y < hy) y = Math.Min(hy, y + yardim.Egim * HM.Boy(x - _ex, z - _ez)); // dik yokuşta gövde yerin gerisinde kalmaz
            double yHv = HM.Kis(v.yH, -9, 7) - 12 * dt; bool ucar = Math.Abs(f) > 5 && y + yHv * dt > hy + .16;
            if (y > hy + .30 || ucar)
            {
                if (v.vy == 0) { double m = Math.Min(0, yHv); v.vy = m != 0 ? m : ucar ? yHv : 0; } v.vy -= 12 * dt; v.havaT += dt; v.pos.y = Math.Max(hy, y + v.vy * dt);
                if (v.pos.y == hy) { if (v.vy < -5 && ben && !(v.crT > simdi)) { v.crT = simdi + 650; olay?.Ses("carpma", v.pos.x, v.pos.y, v.pos.z, .4, 1, 0); olay?.Sars(.2, .25); } v.egVx += v.vy * .05; v.vy = 0; v.havaT = 0; }
            }
            else { v.vy = 0; v.havaT = 0; v.pos.y = y + (hy - y) * Math.Min(1, dt * (hy > y ? 26 : 16)); }
            v.yH += ((v.pos.y - yIlk) / Math.Max(dt, .001) - v.yH) * Math.Min(1, dt * 12);
            GovdeYer.Egil(v, dt, hzx, hzz, 11); if (!motor) yer.Teker(v, dt, true);
            v.ivm = (f - f0) / Math.Max(dt, .001); Goruntu(v, dt, ben);
            if (!ben) return;
            if (Math.Abs(f) > 6) { if (!cevrimici) olay?.Ez(v, s2, c2); else if ((v.carT -= dt) <= 0) { v.carT = .15; olay?.Ez(v, s2, c2); } }
            if (hb && Math.Abs(f) > 6 && !(v.frT > simdi)) { v.frT = simdi + 1300; olay?.Ses("fren", v.pos.x, v.pos.y, v.pos.z, .55, 1, 60); }
        }
        public static double Yavasla(double f, double y) => Math.Abs(f) <= y ? 0 : f - HM.Isaret(f) * y;

        /// <summary>Gövde yatması, direksiyon ve teker dönüşü (kendi aracım ve başkalarınınki). dolu: içinde biri var.</summary>
        public void Goruntu(AracDurum v, double dt, bool dolu)
        {
            double f = v.speed, yan = v.yawV * f;
            if (v.Motor) { double h = HM.Kis(-Math.Atan2(yan, 9.8) * .95, -.72, .72); v.egZ += (h - v.egZ) * Math.Min(1, dt * 6); v.egX += (HM.Kis(-v.ivm * .006, -.09, .09) - v.egX) * Math.Min(1, dt * 7); v.yatRx = v.zx + v.egX; v.yatRz = dolu || v.dolu ? v.egZ : .16; v.gidonAci = -v.aci * .8; v.kasaRx = v.kasaRz = 0; v.kasaY = 0; }
            else
            {
                double k = v.Agir ? .006 : .0035, hz = HM.Kis(yan * k, -.10, .10), hx = HM.Kis(-v.ivm * k * .85, -.06, .06); v.egVz += ((hz - v.egZ) * 90 - v.egVz * 9) * dt; v.egZ += v.egVz * dt; v.egVx += ((hx - v.egX) * 90 - v.egVx * 9) * dt; v.egX += v.egVx * dt;
                v.yatRx = v.zx; v.yatRz = v.zz; v.kasaRx = HM.Kis(v.egX, -.1, .1); v.kasaRz = v.Araba ? HM.Kis(v.egZ, -.045, .045) : HM.Kis(v.egZ, -.13, .13); v.kasaY = v.Araba ? .085 : Math.Sin(simdi * .011) * .0025 * Math.Min(1, Math.Abs(f) / 8 + (v.dolu || dolu ? .3 : 0));
            }
            if (v.las != 0) { if (v.Motor) v.kasaY = -v.lasY; else { v.kasaY -= v.lasY; v.kasaRx += v.lasX; v.kasaRz += v.lasZ; } }
            var T = v.olcu.tek; for (int i = 0; i < T.Length; i++) v.tekDon[i] += f / T[i][3] * dt; v.simit += (v.dir * 1.9 - v.simit) * Math.Min(1, dt * 10);
        }

        /// <summary>Ağdan gelen araç: konum ve yön dışarıda yumuşatılır; hız ve dönüşten görünüş, zeminden yükseklik ve eğim çıkarılır. yakin: kameraya 90 m'den yakın.</summary>
        public void Uzak(AracDurum v, double dt, bool yakin)
        {
            if (v.Siper) { tank.Uzak(v, dt, yakin); return; }
            double dy = HM.Sar(v.yaw - (double.IsNaN(v.yaw0) ? v.yaw : v.yaw0)) / Math.Max(dt, .001); v.yaw0 = v.yaw; v.yawV += (HM.Kis(dy, -4, 4) - v.yawV) * Math.Min(1, dt * 9); double f = v.speed; var o = v.olcu;
            v.aci = Math.Abs(f) > 1.5 ? HM.Kis(Math.Atan(-v.yawV * o.taban / f), -.6, .6) : v.aci * .95; v.dir += (HM.Kis(v.aci / .35, -1, 1) - v.dir) * Math.Min(1, dt * 6); v.ivm = (f - (double.IsNaN(v.f0) ? f : v.f0)) / Math.Max(dt, .001) * .3; v.f0 = f;
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), x = v.pos.x, z = v.pos.z, y = v.pos.y, kat, zx, zz = 0;
            if (!v.Motor && yakin) { yer.Zemin(v, x, z, y + .2); kat = yer.hy; zx = yer.eg; zz = yer.yan; yer.Teker(v, dt, true); }
            else
            {
                double b = o.taban / 2, yo = d.Zemin(x + s * b, z + c * b, y + .4), ya = d.Zemin(x - s * b, z - c * b, y + .4); kat = Math.Max((yo + ya) / 2, d.Zemin(x, z, y) - .1); zx = Math.Atan2(ya - yo, o.taban);
                if (!v.Motor) { double e = o.wid * .4, sol = d.Zemin(x + c * e, z - s * e, y), sag = d.Zemin(x - c * e, z + s * e, y); kat = Math.Max(kat, (sol + sag) / 2); zz = Math.Atan2(sol - sag, e * 2); }
            }
            v.pos.y += (kat - y) * Math.Min(1, dt * (kat > y ? 26 : 10)); GovdeYer.Egil(v, dt, zx, zz, 9); Goruntu(v, dt, false);
        }
    }
}
