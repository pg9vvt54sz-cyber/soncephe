using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Haritanın aracı yayadan ayrı iten engelleri varsa (siper, dikenli tel) dünya bunu da uygular.</summary>
    public interface IAracDunyasi { void AracCarp(Nokta p, double r, double y, bool agir); }

    /// <summary>
    /// Sürüşün dünyası: hareket kolunun IHareketDunyasi'si (FizikDunyasi ya da haritanın çarpışması), kamera ışını ve öteki araçların gövde kutuları (game.js collide).
    /// Haritaya özel bilgiler (küçük taşlar, sınır, kıyı) temsilcilerle bağlanır; bağlanmazsa yalnız çarpıştırıcılar geçerlidir.
    /// </summary>
    public sealed class SurusDunyasi : ISurusDunyasi
    {
        public readonly IHareketDunyasi dunya; public readonly IKameraDunyasi kamera; public readonly List<AracDurum> araclar; readonly Nokta _o = new Nokta();
        /// <summary>Kutu üstleri Zemin'de yoksa (haritanın kendi çarpışması) ayrıca verilir.</summary>
        public Func<double, double, double, double> kutuUstu; public Action<double, double, double, List<SurusTasi>> taslar; public Func<double, double, double> disari; public Func<Nokta, bool> icte;
        public double SinirX { get; set; } = 1e6; public double SinirZ { get; set; } = 1e6;

        public SurusDunyasi(IHareketDunyasi d, IKameraDunyasi k, List<AracDurum> a) { dunya = d; kamera = k; araclar = a; }
        public double Zemin(double x, double z, double y) => dunya.Zemin(x, z, y);
        public double KutuUstu(double x, double z, double y) => kutuUstu != null ? kutuUstu(x, z, y) : -99; // çarpıştırıcılı dünyada Zemin kutuları da görür
        public void Carp(Nokta p, double r, double y, AracDurum haric) { AraclardanCik(araclar, p, r, y, haric); if (haric != null && dunya is IAracDunyasi a) a.AracCarp(p, r, y, haric.Agir); else dunya.Carp(p, r, y, 0); }
        public void Taslar(double x, double z, double r, List<SurusTasi> L) { if (taslar != null) taslar(x, z, r, L); }
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en) { _o.x = ox; _o.y = oy; _o.z = oz; return kamera.Isin(_o, dx, dy, dz, en); }
        public double Derin(double x, double z) => dunya.Derin(x, z);
        public double Disari(double x, double z) => disari != null ? disari(x, z) : Math.Max(Math.Abs(x) - SinirX, Math.Abs(z) - SinirZ);
        public bool Icte(Nokta p)
        {
            if (icte != null) return icte(p); double x = HM.Kis(p.x, -SinirX, SinirX), z = HM.Kis(p.z, -SinirZ, SinirZ); if (x == p.x && z == p.z) return false; p.x = x; p.z = z; return true;
        }

        /// <summary>Daireyi araç gövdelerinden çıkarır. Yaya gövdesi de bunu kullanır (AracYonetici.Kur, FizikDunyasi.kenar).</summary>
        public static void AraclardanCik(List<AracDurum> L, Nokta p, double r, double y, AracDurum haric)
        {
            for (int i = 0; i < L.Count; i++)
            {
                var v = L[i]; if (v == null || v == haric || !(v.olcu.hx > 0)) continue; double dx = p.x - v.pos.x, dz = p.z - v.pos.z, u = v.olcu.len * .6 + r + 1; if (dx * dx + dz * dz > u * u || y > v.pos.y + v.olcu.hgt - .3 || y < v.pos.y - 3) continue;
                double hx = v.olcu.hx, hz = v.olcu.hz, co = Math.Cos(v.yaw), si = Math.Sin(v.yaw), lx = dx * co - dz * si, lz = dx * si + dz * co, cx = HM.Kis(lx, -hx, hx), cz = HM.Kis(lz, -hz, hz), ex = lx - cx, ez = lz - cz, d2 = ex * ex + ez * ez; if (d2 >= r * r) continue;
                if (d2 > 1e-6) { double d = Math.Sqrt(d2); lx = cx + ex / d * r; lz = cz + ez / d * r; } else if (hx - Math.Abs(lx) < hz - Math.Abs(lz)) lx = (lx < 0 ? -1 : 1) * (hx + r); else lz = (lz < 0 ? -1 : 1) * (hz + r);
                p.x = v.pos.x + lx * co + lz * si; p.z = v.pos.z - lx * si + lz * co;
            }
        }
    }

    /// <summary>Işının araçlara değmesi (arac.js isin, lastikIsin; tarama83.js isin): gövde kutusu cam altına kadar, tekerler ayrı, taramalı tankta açık kapaktaki silah ve nişancı zırha değmiş sayılır.</summary>
    public static class AracIsini
    {
        const double LastikEn = .20;
        /// <summary>En yakın araç; yoksa null. t: uzaklık, lastik: vurulan teker (−1: gövde). kapak: taramalının kapağı 0–1.</summary>
        public static AracDurum Isin(List<AracDurum> A, double ox, double oy, double oz, double dx, double dy, double dz, double en, AracDurum haric, Func<AracDurum, double> kapak, out double t, out int lastik)
        {
            AracDurum bv = null; double bt = en; int bl = -1;
            for (int n = 0; n < A.Count; n++)
            {
                var v = A[n]; if (v == null || v == haric) continue; double X = ox - v.pos.x, Z = oz - v.pos.z; if (X * X + Z * Z > (en + 5) * (en + 5)) continue; double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), Lx = X * c - Z * s, Ly = oy - v.pos.y, Lz = X * s + Z * c, Dx = dx * c - dz * s, Dz = dx * s + dz * c;
                double H = v.olcu.isinY > 0 ? v.olcu.isinY : v.bil.kapali || v.Hava ? v.olcu.hgt - .15 : v.Motor ? .82 * v.olcu.olcek : (v.olcu.yb + v.KasaPay) * v.olcu.olcek, q = Kutu(Lx, Ly, Lz, Dx, dy, Dz, -v.olcu.hx, v.olcu.hx, .15, H, -v.olcu.hz, v.olcu.hz, bt); if (q >= 0) { bt = q; bv = v; bl = -1; }
                if (v.bil.makineli && kapak != null && kapak(v) > 0) { var g = v.olcu.kuleG; double k = Kutu(Lx, Ly, Lz, Dx, dy, Dz, g[0] - .62, g[0] + .62, 1.95, 2.95, g[2] - .62, g[2] + .62, bt); if (k >= 0) { bt = k; bv = v; bl = -1; } }
                int i = Lastik(v, Lx, Ly, Lz, Dx, dy, Dz, out double e); if (i >= 0 && e < (bv == v ? bt + 1.1 : bt)) { bt = e; bv = v; bl = i; } else if (bv == v) bl = -1;
            }
            t = bt; lastik = bl; return bv;
        }
        // dışarıdan giren ışının kutuya uzaklığı; değmiyorsa −1
        static double Kutu(double x, double y, double z, double dx, double dy, double dz, double x0, double x1, double y0, double y1, double z0, double z1, double en)
        {
            double t0 = 0, t1 = en; return Dilim(x, dx, x0, x1, ref t0, ref t1) && Dilim(y, dy, y0, y1, ref t0, ref t1) && Dilim(z, dz, z0, z1, ref t0, ref t1) && t0 > 0 && t0 < en ? t0 : -1;
        }
        static bool Dilim(double o, double d, double a, double b, ref double t0, ref double t1)
        {
            if (Math.Abs(d) < 1e-8) return o >= a && o <= b; double p = (a - o) / d, q = (b - o) / d; if (p > q) { double g = p; p = q; q = g; } t0 = Math.Max(t0, p); t1 = Math.Min(t1, q); return t0 <= t1;
        }
        // yatık silindir: iki yan yüz ve sırt
        static int Lastik(AracDurum v, double Lx, double Ly, double Lz, double Dx, double Dy, double Dz, out double en)
        {
            en = 1e9; int bi = -1; var T = v.olcu.tek; if (v.Siper) return -1; double k = v.olcu.olcek, E = (v.Motor ? .10 : LastikEn) * k;
            for (int i = 0; i < T.Length; i++)
            {
                var w = T[i]; double X = w[0] * k, Y = w[1] * k, Z = w[2] * k, R = w[3] + .03; if (Math.Abs(Dx) > 1e-6) { Bak((X - E - Lx) / Dx, ref en); Bak((X + E - Lx) / Dx, ref en); }
                double a = Dy * Dy + Dz * Dz, b = (Ly - Y) * Dy + (Lz - Z) * Dz, c = (Ly - Y) * (Ly - Y) + (Lz - Z) * (Lz - Z) - R * R, q = b * b - a * c; if (a > 1e-9 && q >= 0) Bak((-b - Math.Sqrt(q)) / a, ref en);
                void Bak(double t, ref double e) { if (!(t > .05) || t >= e) return; double x = Lx + Dx * t - X, y = Ly + Dy * t - Y, z = Lz + Dz * t - Z; if (Math.Abs(x) <= E + .001 && y * y + z * z <= R * R * 1.002) { e = t; bi = i; } }
            }
            return bi;
        }
    }

    /// <summary>
    /// Uçaktan bırakılan bombaya bakış (arac56.js K.bakis, hava51.js bombaKam): 0,9 sn sonra kamera bombaya döner, patladıktan 1,8 sn sonra ya da uçak yere yaklaşınca geri gelir.
    /// Yeni bomba bırakınca bakış uçağa döner, o bomba 0,9 sn düşünce yeniden bombaya.
    /// </summary>
    public sealed class BombaKamerasi
    {
        double _saat, _son = -9; public readonly Nokta x = new Nokta(); /// <summary>0 uçak, 1 bomba.</summary>
        public double k; public bool Acik => k > .3; /// <summary>Kameranın payı (yumuşatılmış).</summary>
        public double Pay => k * k * (3 - 2 * k);
        public void Sifirla() { k = 0; _son = -9; }
        /// <summary>Kendi bombam patladı: bakış orada kalır.</summary>
        public void Vurdu(double px, double py, double pz) { double a = px - x.x, b = py - x.y, c = pz - x.z; if (a * a + b * b + c * c < 3600) { x.x = px; x.y = py; x.z = pz; _son = _saat; } }
        /// <summary>bombalar: havadaki kendi bombalarım.</summary>
        public bool Kare(ISurusDunyasi d, AracDurum v, double dt, YayliMermi[] bombalar, bool ucuran)
        {
            _saat += dt; YayliMermi h = null; bool yeni = false; for (int i = 0; i < bombalar.Length; i++) { var m = bombalar[i]; if (m == null || !m.var_ || !m.ben) continue; if (m.t < .9) yeni = true; else if (h == null || m.t < h.t) h = m; }
            if (h != null) { double a = h.x.x - x.x, b = h.x.y - x.y, c = h.x.z - x.z, e = k < .05 || a * a + b * b + c * c < 1600 ? 1 : 1 - Math.Exp(-dt * 9); x.x += a * e; x.y += b * e; x.z += c * e; _son = _saat; }
            bool ac = false; if (!yeni && ucuran && _saat - _son < 1.8)
            {
                double X = v.pos.x, y = v.pos.y, Z = v.pos.z, vx = v.vx != 0 ? v.vx : Math.Sin(v.yaw) * v.speed, vz = v.vz != 0 ? v.vz : Math.Cos(v.yaw) * v.speed; ac = y - d.Zemin(X, Z, y) > 26 && y + v.vy * 2 - d.Zemin(X + vx * 2.5, Z + vz * 2.5, y + 200) > 14;
            }
            k += ((ac ? 1 : 0) - k) * (1 - Math.Exp(-dt * (ac ? 5 : 6))); if (k < .004) { k = 0; return false; } return true;
        }
    }
}
