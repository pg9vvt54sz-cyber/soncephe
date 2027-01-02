using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Kutulardan ve döşemelerden oluşan dünya: web oyununun çarpışma kuralları (web/game.js groundAt, boxTopAt, collide, ustEngel) aynen.
    /// Karşılaştırma testleri, eğitim alanı ve Unity fiziği olmayan yerler bunu kullanır.
    /// </summary>
    public sealed class KutuDunyasi : IHareketDunyasi, IKameraDunyasi, IDosemeKaynagi
    {
        /// <summary>Yatay ya da eğimli döşeme. eksen 0: düz (y0), 1: x boyunca, 2: z boyunca y0→y1. mer: yanından düşülmeyen merdiven · yan: yanında döşeme varsa oradan çıkılır · bas: görünen basamak sayısı (0: düz rampa).</summary>
        public struct Doseme
        {
            public double x0, x1, z0, z1, y0, y1; public int eksen, bas; public bool mer, yan;
            public double Ust(double x, double z) => eksen == 0 ? y0 : y0 + (y1 - y0) * HM.Kis(eksen == 1 ? (x - x0) / (x1 - x0) : (z - z0) / (z1 - z0), 0, 1); public bool Icinde(double x, double z) => x >= x0 && x <= x1 && z >= z0 && z <= z1;
        }
        // web'deki 40 m'lik ızgara (bgrid): çok hücreye taşan kutu birden çok kez itilebilir, sıra da ızgaradan gelir; sonuç kare kare aynı kalsın diye korunur
        const double BG = 40; readonly List<HareketKutu> _hep = new List<HareketKutu>(); readonly Dictionary<long, List<int>> _iz = new Dictionary<long, List<int>>(); readonly List<int> _y = new List<int>(64);
        public IReadOnlyList<HareketKutu> kutular => _hep; public readonly List<Doseme> dosemeler = new List<Doseme>();
        static long Hucre(int x, int z) => (long)x << 32 ^ (uint)z;
        public void Ekle(HareketKutu b)
        {
            int no = _hep.Count; _hep.Add(b);
            for (int x = (int)Math.Floor(b.x0 / BG); x <= (int)Math.Floor(b.x1 / BG); x++) for (int z = (int)Math.Floor(b.z0 / BG); z <= (int)Math.Floor(b.z1 / BG); z++) { long h = Hucre(x, z); if (!_iz.TryGetValue(h, out var l)) _iz[h] = l = new List<int>(); l.Add(no); }
        }
        void Yakin(double x, double z, double r)
        {
            _y.Clear();
            for (int a = (int)Math.Floor((x - r) / BG); a <= (int)Math.Floor((x + r) / BG); a++) for (int c = (int)Math.Floor((z - r) / BG); c <= (int)Math.Floor((z + r) / BG); c++) if (_iz.TryGetValue(Hucre(a, c), out var l)) for (int i = 0; i < l.Count; i++) _y.Add(l[i]);
        }
        /// <summary>Su: x0 &lt; x &lt; x1 arasında derinlik (m); boşsa su yok.</summary>
        public Func<double, double, double> derin, taban; public Action<Nokta, Nokta, double> kenar; public Action<Nokta, double, Nokta> alti;
        public double sinirX = 1e9, sinirZ = 1e9;

        double Doseme1(double x, double z, double y)
        {
            double g = taban != null ? taban(x, z) : 0;
            for (int i = 0; i < dosemeler.Count; i++)
            {
                var f = dosemeler[i]; if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue;
                double t = f.eksen == 0 ? f.y0 : f.y0 + (f.y1 - f.y0) * HM.Kis(f.eksen == 1 ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1);
                if (t <= y + .45 && t > g) g = t;
            }
            return g;
        }

        public double Zemin(double x, double z, double y)
        {
            double g = -1; Yakin(x, z, 0);
            for (int i = 0; i < _y.Count; i++) { var b = _hep[_y[i]]; if (b.isin || x < b.x0 || x > b.x1 || z < b.z0 || z > b.z1) continue; if (b.h <= y + .45 && b.h > g && (!b.Asili || b.y0 < b.h - .05)) g = b.h; }
            return Math.Max(Doseme1(x, z, y), g);
        }

        public void Carp(Nokta p, double r, double y, double boy)
        {
            if (!(boy > 0)) boy = 1.6;
            Yakin(p.x, p.z, r);
            for (int i = 0; i < _y.Count; i++)
            {
                var b = _hep[_y[i]]; if (b.isin || y > b.h - .3 || b.Asili && y + boy < b.y0) continue;
                double cx = HM.Kis(p.x, b.x0, b.x1), cz = HM.Kis(p.z, b.z0, b.z1), dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz; if (d2 >= r * r) continue;
                if (d2 > 1e-6) { double d = Math.Sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; }
                else
                {
                    double l = p.x - b.x0, s = b.x1 - p.x, t = p.z - b.z0, u = b.z1 - p.z, m = Math.Min(Math.Min(l, s), Math.Min(t, u));
                    if (m == l) p.x = b.x0 - r; else if (m == s) p.x = b.x1 + r; else if (m == t) p.z = b.z0 - r; else p.z = b.z1 + r;
                }
            }
            p.x = HM.Kis(p.x, -sinirX + 1, sinirX - 1); p.z = HM.Kis(p.z, -sinirZ + 1, sinirZ - 1);
        }

        public double Tavan(double x, double z, double y)
        {
            double t = 1e9; const double r = .2; Yakin(x, z, r);
            for (int i = 0; i < _y.Count; i++) { var b = _hep[_y[i]]; if (!b.isin && b.Asili && b.y0 > y + 1.2 && b.y0 < t && x > b.x0 - r && x < b.x1 + r && z > b.z0 - r && z < b.z1 + r) t = b.y0; }
            for (int i = 0; i < dosemeler.Count; i++)
            {
                var f = dosemeler[i]; if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue;
                double a = (f.eksen == 0 ? f.y0 : f.y0 + (f.y1 - f.y0) * HM.Kis(f.eksen == 1 ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1)) - .12;
                if (a > y + 1.6 && a < t) t = a;
            }
            return t;
        }

        public double ZiplaTavan(double x, double z, double y) => Math.Min(y + 9, Tavan(x, z, y) - 1.93);
        public double Derin(double x, double z) => derin != null ? derin(x, z) : 0;
        public void Kenar(Nokta p, Nokta once, double dt) { if (kenar != null) kenar(p, once, dt); }
        public void Alti(Nokta p, double boy, Nokta once) { if (alti != null) alti(p, boy, once); }
        public bool AltiDar(double x, double y, double z, double boy) => false; public Action<Nokta, double, double> siper; public void Siper(Nokta p, double r, double y) { if (siper != null) siper(p, r, y); }
        public void Kutular(double x, double z, double r, List<HareketKutu> L)
        {
            Yakin(x, z, r); for (int i = 0; i < _y.Count; i++) L.Add(_hep[_y[i]]);
        }

        // ---- kamera (game.js rayBoxes, kamIt, katKes, katYer)
        KameraCevresi _cev; public KameraCevresi Cevre => _cev ?? (_cev = new KameraCevresi(this, this, this)); public Func<double, double, double> toprak;
        public double Isin(Nokta o, double dx, double dy, double dz, double en)
        {
            double t = en; for (int i = 0; i < _hep.Count; i++) { var b = _hep[i]; double a = 0, c = t; if (Dilim(o.x, dx, b.x0, b.x1, ref a, ref c) && Dilim(o.y, dy, b.Asili ? b.y0 : -1, b.h, ref a, ref c) && Dilim(o.z, dz, b.z0, b.z1, ref a, ref c) && a < t) t = a; }
            if (dy < 0 && taban == null) t = Math.Min(t, Math.Max(0, -o.y / dy)); return t;
        }
        static bool Dilim(double q, double v, double n, double m, ref double a, ref double c) { if (Math.Abs(v) < 1e-8) return !(q < n || q > m); double i = (n - q) / v, j = (m - q) / v; if (i > j) { var w = i; i = j; j = w; } a = Math.Max(a, i); c = Math.Min(c, j); return a <= c; }
        double IKameraDunyasi.Kat(Nokta a, Nokta b, double pay) => Cevre.Kat(a, b, pay); bool IKameraDunyasi.KatYer(Nokta a, Nokta b, double h, out double kay) => Cevre.KatYer(a, b, h, out kay); void IKameraDunyasi.It(Nokta p, double r) => Cevre.It(p, r); double IKameraDunyasi.BasEgik(Nokta c, double ayak) => Cevre.BasEgik(c, ayak);
        double IKameraDunyasi.Zemin(double x, double z, double y) => Doseme1(x, z, y - .3);
        public void Dosemeler(double x0, double z0, double x1, double z1, List<Doseme> L) { for (int i = 0; i < dosemeler.Count; i++) { var f = dosemeler[i]; if (f.x1 >= x0 && f.x0 <= x1 && f.z1 >= z0 && f.z0 <= z1) L.Add(f); } }
        public double Toprak(double x, double z) => toprak != null ? toprak(x, z) : double.NaN;
    }
}
