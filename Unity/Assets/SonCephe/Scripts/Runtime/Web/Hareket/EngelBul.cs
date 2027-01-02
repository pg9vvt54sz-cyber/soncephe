using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    public enum EngelTipi { Atla, Pencere, Tirman }

    /// <summary>Oyuncunun önündeki geçilebilir engel (web/tirman.js bul + game.js aliEngel sonucu). Uzaklıklar duvarın ön yüzünden değil gövdeden ölçülür.</summary>
    public sealed class Engel
    {
        public EngelTipi tip;
        /// <summary>h: gövdeye göre yükseklik, s: üst yüzey, u: yana kayma, uc: duvarın arka yüzü, g: ardındaki yer, yuz: ön yüz, yaw: engele bakış, puan.</summary>
        public double h, s, u, uc = double.NaN, g, yuz, yaw, puan;
        public bool dus;
        public double d0, d1, d2;
        public readonly Nokta P0 = new Nokta(), P1 = new Nokta(), P2 = new Nokta(), P3 = new Nokta();
        /// <summary>Kayanın üst yüzündeki basamak: uzaklığı ve yüksekliği.</summary>
        public double bas = double.NaN, basY;
        /// <summary>Pencereden sonra inilen yerin duvarın dış yüzünden uzaklığı.</summary>
        public double inis = double.NaN;
    }

    /// <summary>Kutulardan önce denenen engeller (siper kenarı, dikenli tel): dünya bunu da uyguluyorsa sorulur. yok: burada hiçbir engele tırmanılmaz (siperin içi).</summary>
    public interface IEngelDunyasi { Engel EkEngel(Nokta p, double yaw, double r, double hiz, out bool yok); }

    /// <summary>
    /// Engel ölçümü (web/tirman.js). Çarpışma kutuları duvarın yönüne göre kesit olarak okunur: eşik, tavan, kalınlık ve ardındaki boş yer.
    /// Geçişin sonunda ayakta duracak boş yer yoksa hareket hiç başlamaz.
    /// </summary>
    public sealed class EngelBul
    {
        // tirman.js YUK
        public static double Cok => HareketHizi.TirCok;
        public const double Az = .5, Gecis = 1.06, Ayakta = 1.62, Kalin = .95, Yari = .26;
        const double Uzak = 1e9;
        struct K { public double d0, d1, u0, u1, a, h; }

        readonly IHareketDunyasi C;
        readonly Nokta _t = new Nokta();
        readonly List<HareketKutu> _kutu = new List<HareketKutu>(64);
        readonly List<K> _k = new List<K>(64), _s = new List<K>(64);
        readonly List<double> _es = new List<double>(16);
        readonly Engel[] _al = new Engel[23]; readonly bool[] _alVar = new bool[23];
        // eksen boyunca geçerli değerler
        double px, py, pz, R, n0, n1, lx, lz, bas; 

        public EngelBul(IHareketDunyasi c) { C = c; }

        bool Bos(double x, double y, double z, double r) { _t.x = x; _t.y = y; _t.z = z; C.Carp(_t, r, y, 0); return HM.Boy(_t.x - x, _t.z - z) < .03; }
        double Zemin(double x, double z, double y) => C.Zemin(x, z, y - .43); // y'den yüksek olmayan en üst yüzey
        double Dx(double d, double u) => px + n0 * d + lx * u;
        double Dz(double d, double u) => pz + n1 * d + lz * u;

        double Ust(double s, double altPay, double pay) // s'nin üstünde ve (s + pay)'ın altında kalan ilk engelin uzaklığı
        {
            double d = Uzak;
            for (int i = 0; i < _s.Count; i++) { var k = _s[i]; if (k.h > s + altPay && k.a < s + pay && k.d1 > -.1 && k.d0 < d) d = k.d0; }
            return d;
        }

        Engel Dene(double u, double erisim)
        {
            double y = py; _s.Clear();
            for (int i = 0; i < _k.Count; i++) { var k = _k[i]; if (k.u1 > u - Yari && k.u0 < u + Yari) _s.Add(k); }
            double yuz = Uzak;
            for (int i = 0; i < _s.Count; i++) { var k = _s[i]; if (k.h > y + Az - .02 && k.a < y + 1.3 && k.d1 > .1 && k.d0 < yuz) yuz = k.d0; }
            if (yuz - R > erisim || yuz < -.2) return null;
            _es.Clear();
            for (int i = 0; i < _s.Count; i++) { var k = _s[i]; if (k.d0 < yuz + .3 && k.d1 > .1 && k.h >= y + Az && k.h <= y + Cok && !_es.Contains(k.h)) _es.Add(k.h); }
            _es.Sort();
            for (int e = 0; e < _es.Count; e++)
            {
                double s = _es[e], Dg = Ust(s, .05, Gecis);
                if (Dg <= yuz + .1) continue; // eşiğin üstü duvar
                double ilk = yuz;
                for (int i = 0; i < _s.Count; i++) { var k = _s[i]; if (k.d0 <= yuz + .06 && k.h >= s - .3 && k.h <= s + .05 && k.a < s - .3) ilk = Math.Max(ilk, k.d1); }
                double son = ilk; bool d = true;
                while (d) { d = false; for (int i = 0; i < _s.Count; i++) { var k = _s[i]; if (k.d0 <= son + .06 && k.d1 > son + .001 && k.h >= s - .3 && k.h <= s + .05) { son = k.d1; d = true; } } }
                double h = s - y, bd = Math.Max(0, yuz - .3);
                if (!(Math.Abs(u) < .03 || Bos(Dx(bd, u), y, Dz(bd, u), Math.Min(R, Math.Max(.2, yuz - bd - .02))))) continue;
                double acik = Ust(s, .05, Ayakta), cAcik = bas > 0 ? Ust(s, bas, Ayakta + bas) : acik; if (!HareketHizi.Web) cAcik = Math.Max(cAcik, acik); // alçak tavanlı odada masaya, dolaba da çıkılır // bas: üstündeki bu kadarlık basamak engel sayılmaz (kaya)
                for (int q = son > ilk ? 0 : 1; q < 2; q++)
                {
                    double uc = q == 0 ? ilk : son;
                    if (uc - yuz > Kalin) continue;
                    for (int j = 0; j < 6; j++)
                    {
                        double dl = uc + R + .07 + j * .13, x = Dx(dl, u), z = Dz(dl, u);
                        if (Dg < dl + .22) break;
                        double g = Zemin(x, z, s);
                        if (g > s - .22 && acik > dl + .1) continue; // üstü açık ve arkası aynı yükseklikte: üstüne çıkılır
                        if (!Bos(x, g, z, R)) continue;
                        bool ok = true;
                        for (double w = g + .7; w < s && ok; w += .7) ok = Bos(x, w, z, R);
                        if (!ok) continue;
                        return new Engel { tip = Ust(s, .05, 1.55) > dl + .1 ? EngelTipi.Atla : EngelTipi.Pencere, h = h, s = s, u = u, d0 = bd, d1 = (yuz + uc) / 2, d2 = dl, uc = uc, g = g, dus = s - g > 1.45 };
                    }
                }
                // üstüne çık
                for (int q = 0; q < 3; q++)
                {
                    double dl = yuz + (q == 0 ? .42 : q == 1 ? .6 : .3), x = Dx(dl, u), z = Dz(dl, u), pay = bas > 0 ? bas : .3;
                    if (cAcik < dl + .3) continue;
                    double g = Zemin(x, z, s + pay);
                    if (Math.Abs(g - s) > pay || !Bos(x, g, z, R)) continue;
                    return new Engel { tip = EngelTipi.Tirman, h = h, s = s, u = u, d0 = bd, d1 = yuz + .1, d2 = dl, g = g };
                }
            }
            return null;
        }

        Engel Al(int i, double erisim)
        {
            int k = i + 11;
            if (!_alVar[k]) { _alVar[k] = true; _al[k] = Dene(i * .075, erisim); }
            return _al[k];
        }

        Engel Eksen(double yaw, double a0, double a1, double erisim)
        {
            n0 = a0; n1 = a1;
            double fx = -Math.Sin(yaw), fz = -Math.Cos(yaw), bak = fx * n0 + fz * n1;
            if (bak < .5) return null;
            lx = n1 != 0 ? 1 : 0; lz = n1 != 0 ? 0 : 1;
            double yana = (fx * lx + fz * lz) / bak;
            _k.Clear(); _kutu.Clear(); C.Kutular(px + n0 * 1.6, pz + n1 * 1.6, 3.2, _kutu);
            for (int i = 0; i < _kutu.Count; i++)
            {
                var b = _kutu[i];
                if (b.isin || b.kapi || b.h <= py + .3 || b.Asili && b.y0 > py + Cok + 2.2) continue;
                double ax = b.x0 - px, bx = b.x1 - px, az = b.z0 - pz, bz = b.z1 - pz;
                double d0 = n0 != 0 ? (n0 > 0 ? ax : -bx) : (n1 > 0 ? az : -bz), d1 = n0 != 0 ? (n0 > 0 ? bx : -ax) : (n1 > 0 ? bz : -az), u0 = lx != 0 ? ax : az, u1 = lx != 0 ? bx : bz;
                if (d1 < -.15 || d0 > 4 || u1 < -1.4 || u0 > 1.4) continue;
                _k.Add(new K { d0 = d0, d1 = d1, u0 = u0, u1 = u1, a = b.Asili ? b.y0 : -99, h = b.h });
            }
            if (_k.Count == 0) return null;
            Array.Clear(_alVar, 0, _alVar.Length);
            Engel en = null; double ep = Uzak;
            for (int i = -10; i <= 10; i++)
            {
                var o = Al(i, erisim); if (o == null) continue;
                double hedef = HM.Kis(yana * Math.Max(.2, o.d1), -.6, .6), kenar = (Al(i - 1, erisim) != null ? 0 : .12) + (Al(i + 1, erisim) != null ? 0 : .12), q = Math.Abs(o.u - hedef) + kenar + (1 - bak) * .8 + o.d0 * .25;
                if (q < ep) { ep = q; en = o; }
            }
            if (en == null) return null;
            en.puan = ep; en.yaw = Math.Atan2(-n0, -n1);
            Koy(en.P0, px, py, pz); Koy(en.P1, Dx(en.d0, en.u), py, Dz(en.d0, en.u)); Koy(en.P2, Dx(en.d1, en.u), en.s, Dz(en.d1, en.u)); Koy(en.P3, Dx(en.d2, en.u), en.g, Dz(en.d2, en.u));
            return en;
        }

        static void Koy(Nokta p, double x, double y, double z) { p.x = x; p.y = y; p.z = z; }

        /// <summary>tirman.js bul: önce bakışın baskın ekseni, sonra öteki denenir.</summary>
        public Engel Bul(Nokta p, double yaw, double r, double hiz, double basamak)
        {
            px = p.x; py = p.y; pz = p.z; R = r; bas = basamak;
            double e = .72 + Math.Min(.75, hiz * .11), s = Math.Sin(yaw), c = Math.Cos(yaw); bool x = Math.Abs(s) > Math.Abs(c);
            return (x ? Eksen(yaw, -HM.Isaret(s), 0, e) : Eksen(yaw, 0, -HM.Isaret(c), e)) ?? (x ? Eksen(yaw, 0, -HM.Isaret(c), e) : Eksen(yaw, -HM.Isaret(s), 0, e));
        }

        /// <summary>game.js aliEngel: ölçüyü tamamlar; yolun üstü (tavan, balkon) açık değilse null.</summary>
        public Engel Ali(Nokta P, double yaw, double hiz, double r)
        {
            Engel o = null; if (C is IEngelDunyasi ek) { o = ek.EkEngel(P, yaw, r, Math.Max(hiz, 3), out bool yok); if (yok) return null; } if (o == null) o = Bul(P, yaw, r, Math.Max(hiz, 3), .42);
            if (o == null) return null;
            double nx = -Math.Sin(o.yaw), nz = -Math.Cos(o.yaw);
            o.yuz = o.tip == EngelTipi.Tirman ? o.d1 - .1 : 2 * o.d1 - o.uc;
            if (!(o.yuz >= 0)) o.yuz = (o.P2.x - P.x) * nx + (o.P2.z - P.z) * nz - .1;
            if (o.tip == EngelTipi.Tirman)
                for (double d = .1; d < 1; d += .05)
                {
                    double k = o.yuz + d, yb = C.Zemin(P.x + nx * k, P.z + nz * k, o.s + .5);
                    if (!(yb > o.s + .06)) continue;
                    o.bas = d; o.basY = yb - o.s;
                    if (Math.Abs(d - (o.d2 - o.yuz)) < .3)
                    {
                        double e = o.yuz + d + .4, x = P.x + nx * e, z = P.z + nz * e, y = C.Zemin(x, z, o.s + .5);
                        if (o.basY < .42 && Math.Abs(y - yb) < .06 && Bos(x, y, z, r)) { Koy(o.P3, x, y, z); o.d2 = e; }
                    }
                    break; // kayanın basamağı
                }
            if (!HareketHizi.Web && o.tip == EngelTipi.Pencere) // ardı boşsa 0,80 m ileriye inilir
                for (double d = .80; d > o.d2 - o.uc + .05; d -= .1)
                {
                    double q = o.uc + d - o.d2, x = o.P3.x + nx * q, z = o.P3.z + nz * q, y = C.Zemin(x, z, o.s); if (Math.Abs(y - o.P3.y) > .25 || !Bos(x, y, z, r) || !Bos(o.P3.x + nx * q * .5, Math.Max(y, o.P3.y), o.P3.z + nz * q * .5, r)) continue;
                    o.inis = d; o.P3.y = y; break;
                }
            if (!HareketHizi.Web && o.tip == EngelTipi.Tirman && o.h > 1.5 && o.d2 - o.yuz < .55)
            {   // yüksek duvarda üstü en az 0,90 m derinse ayaklar kenardan içeride doğrulur
                double q = o.yuz + .6 - o.d2, x = o.P3.x + nx * q, z = o.P3.z + nz * q; if (Math.Abs(C.Zemin(x, z, o.s + .3) - o.P3.y) < .05 && Math.Abs(C.Zemin(x + nx * .3, z + nz * .3, o.s + .3) - o.P3.y) < .05 && Bos(x, o.P3.y, z, r)) { o.P3.x = x; o.P3.z = z; o.d2 += q; }
            }
            double ux = o.P3.x - P.x - nx * o.d2, uz = o.P3.z - P.z - nz * o.d2, ust = o.s + (o.tip == EngelTipi.Pencere ? .95 : o.tip == EngelTipi.Atla ? 1.2 : 1.3);
            for (int i = 0; i < 3; i++)
            {
                double d = i == 0 ? 0 : i == 1 ? o.yuz * .6 : o.yuz + .1;
                if (C.Tavan(P.x + nx * d + ux * (d / o.d2), P.z + nz * d + uz * (d / o.d2), Math.Max(P.y, o.s - 1.1)) < ust) return null;
            }
            return o;
        }
    }
}
