using System;
using System.Collections.Generic;
using SonCephe.Map;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Çanakkale'nin siper, yeraltı tüneli, krater, siper köprüsü, dikenli tel ve siper merdiveni (siper52.mjs): yer yüksekliği, itme, ışın.
    /// Kaynaktaki hesabın aynısıdır (çift duyarlık, yalnız + − × ÷ ve karekök). Tek iş parçacığından kullanılır: son sorunun ayrıntısı R'dedir.
    /// </summary>
    public sealed class SiperSorgu
    {
        public const double Der = 2.1, Tor = .35, TorEn = .5, Bas = 1.15, BasEn = 1.45, BasRampa = .75, Cikis = 4.2, Tg = 1.5, Th = 3.2, Og = 2.8, Ol = 4, Kl = 2.1, Kg = .8, Kk = .1, Esik = .45,
            TelR = .3, TelH = 1, DemR = .6, DemH = 1.15, RuloL = 4, RuloR = .46, RuloH = .92, HalR = .6, HalH = 1.2, BlkG = .55, BlkD = .35, BlkH = 1.05;
        static readonly double[] SGen = { 1.5, .95, .95, 1.5 };
        const int Hc = 8; const double Pay = 4, Dip = -1.3;

        public sealed class Parca
        {
            public int I, Hat, No, Tip, Yan, TorYan; public double Ax, Az, Bx, Bz, Ux, Uz, L, W, Da, Db, Bas; public bool Mut, Ua, Ub;
        }
        public sealed class Oda { public int I, T; public double X, Z, Y, Ux, Uz, L, G; }
        public sealed class Krater { public int I; public double X, Z, R, D, R2, E, Kab; }
        public sealed class Blok { public int I, T, Tip; public double X, Z, Y, Ux, Uz; }
        public sealed class Tunel { public int N; public string Ad; public double L; public readonly List<Parca> P = new List<Parca>(); public readonly List<Oda> O = new List<Oda>(); public readonly List<Blok> B = new List<Blok>(); }
        public struct KopruT { public double X, Z, Ux, Uz, Y, Y0, Y1; }
        /// <summary>İnce engel: dikenli tel parçası (Tel), rulo, demir X ya da halka.</summary>
        public sealed class Engel { public int I, Hat; public bool Tel, Rulo, Halka; public double Ax, Az, Bx, Bz, Ux, Uz, L, R, H, Yon; }
        public sealed class Merdiven { public int I; public double X, Z, A, Nx, Nz, Y, Ust; }

        public readonly Parca[] S, T; public readonly Oda[] O; public readonly Krater[] K; public readonly Tunel[] Tuneller; public readonly KopruT[] Kopruler; public readonly Engel[] E; public readonly Merdiven[] Merdivenler;
        /// <summary>1: tel ezilmiş (tank geçti). TelAl ile değişir.</summary>
        public readonly byte[] TelEz;
        public event Action<int> Ezildi;

        readonly AraziVeri _a; readonly double _w, _y, _enY; readonly int _cn, _nS, _nT, _nO, _nK, _kn, _en;
        readonly Tablo _t, _kt, _et, _mt;

        sealed class Tablo { public int[] Bas, Lis; }
        delegate void Kutu(int i, out double x0, out double x1, out double z0, out double z1);

        // son yüzey sorusunun ayrıntısı. Tip: 0 arazi/krater, 1 siper içi, 2 kum torbası; Dis: siper kenarına uzaklık (içeride eksi)
        public int RTip { get; private set; } public double RDis { get; private set; } public double RH { get; private set; } Parca _rs; bool _rTun;
        double _qy, _qe, _qx, _qz; bool _qVar;

        static double Kok(double v) => Math.Sqrt(v);

        static Parca Yap(double ax, double az, double bx, double bz)
        {
            double l = Kok((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
            return new Parca { Ax = ax, Az = az, Bx = bx, Bz = bz, Ux = (bx - ax) / l, Uz = (bz - az) / l, L = l };
        }

        internal SiperSorgu(HaritaPaketi p, AraziVeri a)
        {
            _a = a; _w = a.W; _y = _w / 2; _enY = a.EnY; _cn = (int)Math.Ceiling(_w / Hc);
            var s = new List<Parca>(); int hn = 0;
            foreach (var o in p.L("SIP"))
            {
                var h = SCJson.O(o); var l = HaritaPaketi.Dizi(h["L"]); int m = l.Length / 3, tip = SCJson.I(h["t"]);
                for (int i = 0; i < m - 1; i++)
                {
                    int q = i * 3; var c = Yap(l[q], l[q + 1], l[q + 3], l[q + 4]);
                    c.I = s.Count; c.Hat = hn; c.No = i; c.Tip = tip; c.W = SGen[tip]; c.Da = l[q + 2]; c.Db = l[q + 5]; c.Yan = SCJson.I(SCJson.Get(h, "y")); c.TorYan = SCJson.I(SCJson.Get(h, "k"));
                    c.Mut = tip == 3; c.Ub = tip == 3 && i == m - 2; s.Add(c);
                }
                hn++;
            }
            S = s.ToArray();
            var t = new List<Parca>(); var od = new List<Oda>(); var tu = new List<Tunel>();
            foreach (var o in p.L("YTUN"))
            {
                var h = SCJson.O(o); var l = HaritaPaketi.Dizi(h["L"]); int m = l.Length / 3; var U = new Tunel { N = tu.Count, Ad = SCJson.S(SCJson.Get(h, "ad")) }; double bas = 0;
                for (int i = 0; i < m - 1; i++)
                {
                    int q = i * 3; var c = Yap(l[q], l[q + 1], l[q + 3], l[q + 4]);
                    c.I = t.Count; c.Hat = U.N; c.No = i; c.W = Tg; c.Da = l[q + 2]; c.Db = l[q + 5]; c.Bas = bas; c.Ua = i == 0; c.Ub = i == m - 2; bas += c.L; t.Add(c); U.P.Add(c);
                }
                foreach (var g in SCJson.L(SCJson.Get(h, "O"))) { var v = HaritaPaketi.Dizi(g); var c = new Oda { I = od.Count, T = U.N, X = v[0], Z = v[1], Y = v[2], Ux = v[3], Uz = v[4], L = Ol, G = Og }; od.Add(c); U.O.Add(c); }
                U.L = bas; tu.Add(U);
            }
            T = t.ToArray(); O = od.ToArray(); Tuneller = tu.ToArray();
            var ts = p.L("TSIP");
            for (int i = 0; i < ts.Count; i++) { var v = HaritaPaketi.Dizi(ts[i]); int n = (int)v[0]; Tuneller[n].B.Add(new Blok { I = i, T = n, X = v[1], Z = v[2], Y = v[3], Ux = Math.Sin(v[4]), Uz = Math.Cos(v[4]), Tip = (int)v[5] }); }
            var kr = p.L("KRATER"); K = new Krater[kr.Count];
            for (int i = 0; i < K.Length; i++) { var v = HaritaPaketi.Dizi(kr[i]); K[i] = new Krater { I = i, X = v[0], Z = v[1], R = v[2], D = v[3], R2 = v[2] * v[2], E = v[2] * 1.35, Kab = v[3] * .16 }; }
            _nS = S.Length; _nT = _nS + T.Length; _nO = _nT + O.Length; _nK = _nO + K.Length;
            _t = TabloYap(_nK, (int i, out double x0, out double x1, out double z0, out double z1) =>
            {
                if (i < _nS) Pk(S[i].Ax, S[i].Az, S[i].Bx, S[i].Bz, S[i].W + Pay, out x0, out x1, out z0, out z1);
                else if (i < _nT) { var q = T[i - _nS]; Pk(q.Ax, q.Az, q.Bx, q.Bz, Tg + 1.6, out x0, out x1, out z0, out z1); }
                else if (i < _nO) { var o = O[i - _nT]; x0 = o.X - 6.3; x1 = o.X + 6.3; z0 = o.Z - 6.3; z1 = o.Z + 6.3; }
                else { var k = K[i - _nO]; x0 = k.X - k.E; x1 = k.X + k.E; z0 = k.Z - k.E; z1 = k.Z + k.E; }
            }, Hc, _cn);
            var sk = p.L("SKOP"); Kopruler = new KopruT[sk.Count];
            for (int i = 0; i < sk.Count; i++) { var v = HaritaPaketi.Dizi(sk[i]); Kopruler[i] = new KopruT { X = v[0], Z = v[1], Ux = v[2], Uz = v[3], Y = a.Al(v[0], v[1]) + Tor, Y0 = a.Al(v[0] - v[2] * Kl, v[1] - v[3] * Kl) + Tor, Y1 = a.Al(v[0] + v[2] * Kl, v[1] + v[3] * Kl) + Tor }; }
            _kn = (int)Math.Ceiling(_w / 32);
            _kt = TabloYap(Kopruler.Length, (int i, out double x0, out double x1, out double z0, out double z1) => { var k = Kopruler[i]; x0 = k.X - 2.4; x1 = k.X + 2.4; z0 = k.Z - 2.4; z1 = k.Z + 2.4; }, 32, _kn);
            // dikenli tel, demir X, rulo, halka
            var e = new List<Engel>(); int tn = 0;
            Engel Pr(double ax, double az, double bx, double bz) { var c = Yap(ax, az, bx, bz); return new Engel { I = e.Count, Ax = ax, Az = az, Bx = bx, Bz = bz, Ux = c.Ux, Uz = c.Uz, L = c.L, Hat = -1 }; }
            foreach (var o in p.L("TEL")) { var l = HaritaPaketi.Dizi(o); for (int i = 0; i + 3 < l.Length; i += 2) { var c = Pr(l[i], l[i + 1], l[i + 2], l[i + 3]); c.Tel = true; c.Hat = tn; c.R = TelR; c.H = TelH; e.Add(c); } tn++; }
            foreach (var o in p.L("DEMIR")) { var v = HaritaPaketi.Dizi(o); e.Add(new Engel { I = e.Count, Yon = v.Length > 2 ? v[2] : 0, Hat = -1, Ax = v[0], Az = v[1], Bx = v[0], Bz = v[1], Ux = 1, R = DemR, H = DemH }); }
            foreach (var o in p.L("TELRULO")) { var v = HaritaPaketi.Dizi(o); double c = Math.Cos(v[2]) * RuloL / 2, q = -Math.Sin(v[2]) * RuloL / 2; var g = Pr(v[0] - c, v[1] - q, v[0] + c, v[1] + q); g.Tel = g.Rulo = true; g.R = RuloR; g.H = RuloH; g.Yon = v[2]; e.Add(g); }
            foreach (var o in p.L("HALKA")) { var v = HaritaPaketi.Dizi(o); e.Add(new Engel { I = e.Count, Halka = true, Hat = -1, Ax = v[0], Az = v[1], Bx = v[0], Bz = v[1], Ux = 1, R = HalR, H = HalH, Yon = v.Length > 2 ? v[2] : 0 }); }
            E = e.ToArray(); TelEz = new byte[E.Length]; _en = (int)Math.Ceiling(_w / 16);
            _et = TabloYap(E.Length, (int i, out double x0, out double x1, out double z0, out double z1) => Pk(E[i].Ax, E[i].Az, E[i].Bx, E[i].Bz, 2.6, out x0, out x1, out z0, out z1), 16, _en);
            var mr = p.L("MERD"); Merdivenler = new Merdiven[mr.Count];
            for (int i = 0; i < mr.Count; i++)
            {
                var v = HaritaPaketi.Dizi(mr[i]); double nx = Math.Sin(v[2]), nz = Math.Cos(v[2]), h = a.Al(v[0], v[1]);
                Merdivenler[i] = new Merdiven { I = i, X = v[0], Z = v[1], A = v[2], Nx = nx, Nz = nz, Y = Yuz(v[0] - nx * .5, v[1] - nz * .5), Ust = h + Tor };
            }
            _mt = TabloYap(Merdivenler.Length, (int i, out double x0, out double x1, out double z0, out double z1) => { var m = Merdivenler[i]; x0 = m.X - 2; x1 = m.X + 2; z0 = m.Z - 2; z1 = m.Z + 2; }, 16, _en);
        }

        static void Pk(double ax, double az, double bx, double bz, double e, out double x0, out double x1, out double z0, out double z1) { x0 = Math.Min(ax, bx) - e; x1 = Math.Max(ax, bx) + e; z0 = Math.Min(az, bz) - e; z1 = Math.Max(az, bz) + e; }

        Tablo TabloYap(int n, Kutu kutu, int hc, int cn)
        {
            var bas = new int[cn * cn + 1]; int[] lis = null, yer = null;
            for (int gec = 0; gec < 2; gec++)
            {
                for (int i = 0; i < n; i++)
                {
                    kutu(i, out var x0, out var x1, out var z0, out var z1);
                    int i0 = Math.Max(0, WebSayi.Tam((x0 + _y) / hc)), i1 = Math.Min(cn - 1, WebSayi.Tam((x1 + _y) / hc)), j0 = Math.Max(0, WebSayi.Tam((z0 + _y) / hc)), j1 = Math.Min(cn - 1, WebSayi.Tam((z1 + _y) / hc));
                    for (int j = j0; j <= j1; j++) for (int k = i0; k <= i1; k++) if (gec == 0) bas[j * cn + k + 1]++; else lis[yer[j * cn + k]++] = i;
                }
                if (gec > 0) break;
                for (int c = 0; c < cn * cn; c++) bas[c + 1] += bas[c];
                lis = new int[bas[cn * cn]]; yer = new int[cn * cn]; Array.Copy(bas, yer, cn * cn);
            }
            return new Tablo { Bas = bas, Lis = lis };
        }

        int Hucre(double x, double z) { double i = Math.Floor((x + _y) / Hc), j = Math.Floor((z + _y) / Hc); return !(i >= 0 && j >= 0 && i < _cn && j < _cn) ? -1 : (int)j * _cn + (int)i; }

        // ------------------------------------------------------------ yükseklik
        static double KraterY(Krater q, double d2)
        {
            if (d2 < q.R2) { double u = d2 / q.R2; return (q.D + q.Kab) * u - q.D; }
            return d2 < q.E * q.E ? q.Kab * (1 - (Kok(d2) / q.R - 1) / .35) : 0;
        }

        /// <summary>Yüzey: siper tabanı, basamak, torba üstü, krater ya da arazi.</summary>
        public double Yuz(double x, double z)
        {
            double h = _a.Al(x, z); int c = Hucre(x, z); RTip = 0; RDis = 9; _rs = null; RH = h; _rTun = false;
            if (c < 0) return h < Dip ? Dip : h;
            int b1 = _t.Bas[c + 1], k = _t.Bas[c]; if (k == b1) return h < Dip ? Dip : h;
            double ic = 1e9, kr = 0; bool tor = false;
            for (; k < b1; k++)
            {
                int i = _t.Lis[k];
                if (i >= _nS)
                {
                    if (i < _nO) { _rTun = true; continue; }
                    var q = K[i - _nO]; double kx = x - q.X, kz = z - q.Z; kr += KraterY(q, kx * kx + kz * kz); continue;
                }
                var s = S[i]; double px = x - s.Ax, pz = z - s.Az, t0 = px * s.Ux + pz * s.Uz, t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, dx = px - s.Ux * t, dz = pz - s.Uz * t, d = Kok(dx * dx + dz * dz), e = d - s.W;
                if (e < RDis) { RDis = e; _rs = s; }
                if (e >= TorEn || s.Ua && t0 < 0 || s.Ub && t0 > s.L) continue;
                double der = s.Da + (s.Db - s.Da) * t / s.L, v = pz * s.Ux - px * s.Uz;
                if (e < 0)
                {
                    double y = s.Mut ? der : h - der;
                    if (s.Yan != 0 && v * s.Yan > 0 && d > s.W - BasEn) { double u = (d - s.W + BasEn) / BasRampa; y += Bas * (u < 1 ? u : 1); }
                    if (y > h) y = h; if (y < ic) ic = y;
                }
                else if (s.TorYan != 0 && der > 1.2 && (s.TorYan & (v > 0 ? 2 : 1)) != 0) tor = true;
            }
            if (ic < 1e9) { RTip = 1; return ic; }
            if (tor) { RTip = 2; return h + Tor; }
            double g = h + kr; return g < Dip ? Dip : g;
        }

        /// <summary>Siperi saymadan arazi + krater (arazi ağının çizimi için).</summary>
        public double KrY(double x, double z)
        {
            double h = _a.Al(x, z); int c = Hucre(x, z); if (c < 0) return h; double kr = 0;
            for (int k = _t.Bas[c + 1] - 1; k >= _t.Bas[c]; k--) { int i = _t.Lis[k]; if (i < _nO) break; var q = K[i - _nO]; double dx = x - q.X, dz = z - q.Z; kr += KraterY(q, dx * dx + dz * dz); }
            return h + kr;
        }

        bool Bosluk(double x, double z, double y, double alt, double ust, bool kapak, double kis)
        {
            _qe = 9; _qVar = false; int c = Hucre(x, z); if (c < 0) return false;
            for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
            {
                int i = _t.Lis[k]; if (i < _nS) continue; if (i >= _nO) break;
                if (i < _nT)
                {
                    var s = T[i - _nS]; double px = x - s.Ax, pz = z - s.Az, t0 = px * s.Ux + pz * s.Uz; if (!kapak && (s.Ua && t0 < 0 || s.Ub && t0 > s.L)) continue;
                    double t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, f = s.Da + (s.Db - s.Da) * t / s.L; if (y < f - alt || y > f + ust) continue;
                    double cx = s.Ax + s.Ux * t, cz = s.Az + s.Uz * t, dx = x - cx, dz = z - cz, d = Kok(dx * dx + dz * dz), e = d - s.W;
                    if (e < _qe) { _qe = e; _qy = f; _qVar = true; if (kis >= 0) { double m = (s.W - kis) / (d == 0 ? 1 : d); _qx = cx + dx * m; _qz = cz + dz * m; } }
                }
                else
                {
                    var o = O[i - _nT]; if (y < o.Y - alt || y > o.Y + ust) continue;
                    double px = x - o.X, pz = z - o.Z, a = px * o.Ux + pz * o.Uz, v = pz * o.Ux - px * o.Uz, ea = (a < 0 ? -a : a) - o.L, ev = (v < 0 ? -v : v) - o.G, e = ea > ev ? ea : ev;
                    if (e < _qe) { _qe = e; _qy = o.Y; _qVar = true; if (kis >= 0) { double A = o.L - kis, G = o.G - kis, a1 = a < -A ? -A : a > A ? A : a, v1 = v < -G ? -G : v > G ? G : v; _qx = o.X + o.Ux * a1 - o.Uz * v1; _qz = o.Z + o.Uz * a1 + o.Ux * v1; } }
                }
            }
            return _qVar;
        }

        public double Kopru(double x, double z)
        {
            double i = Math.Floor((x + _y) / 32), j = Math.Floor((z + _y) / 32); if (!(i >= 0 && j >= 0 && i < _kn && j < _kn)) return -99; int c = (int)j * _kn + (int)i;
            for (int k = _kt.Bas[c]; k < _kt.Bas[c + 1]; k++) { ref readonly var q = ref Kopruler[_kt.Lis[k]]; double px = x - q.X, pz = z - q.Z, a = px * q.Ux + pz * q.Uz, v = pz * q.Ux - px * q.Uz; if (a >= -Kl && a <= Kl && v >= -Kg && v <= Kg) return q.Y0 + (q.Y1 - q.Y0) * (a + Kl) / (2 * Kl); }
            return -99;
        }

        public double YerY(double x, double z, double y)
        {
            double g = Yuz(x, z), h = RH, dis = RDis, r = g; int tip = RTip; var s = _rs; bool tun = _rTun;
            if (y < h - Esik)
            {
                if (tip != 1 && dis < .8 && s != null)
                {
                    double px = x - s.Ax, pz = z - s.Az, t = px * s.Ux + pz * s.Uz; t = t < 0 ? 0 : t > s.L ? s.L : t;
                    double der = s.Da + (s.Db - s.Da) * t / s.L, f = s.Mut ? der : h - der; if (y > f - 1 && y < h - Esik) r = f;
                }
                if (tun && Bosluk(x, z, y, 1.5, Th + .2, false, -1) && _qe < (tip == 1 ? 0 : .8)) return _qy;
            }
            if (Kopruler.Length > 0) { double k = Kopru(x, z); if (k > r && y >= k - .5) return k; }
            return r;
        }

        public double Yer(double x, double z) { double g = Yuz(x, z); if (Kopruler.Length > 0) { double k = Kopru(x, z); if (k > g) return k; } return g; }

        bool Bos(int c) => c < 0 || _t.Bas[c] == _t.Bas[c + 1];

        /// <summary>Ayağın üstündeki tünel tavanı; yoksa sonsuz.</summary>
        public double Tavan(double x, double z, double y) => Bos(Hucre(x, z)) || y > _a.Al(x, z) - Esik ? double.PositiveInfinity : Bosluk(x, z, y, 1.5, Th, false, -1) && _qe < .5 ? _qy + Th : double.PositiveInfinity;
        public bool Yeralti(double x, double z, double y) => !Bos(Hucre(x, z)) && y < _a.Al(x, z) - Esik && Bosluk(x, z, y, 1.5, Th, false, -1) && _qe < .3;
        public bool Siperde(double x, double z, double y) { if (Bos(Hucre(x, z))) return false; Yuz(x, z); return RTip == 1 && y < RH - Esik; }
        /// <summary>Siperin içindeyken ayağın çıkabileceği en yüksek yer: kenarı aşacak kadar zıplanamaz.</summary>
        public double ZiplaTavan(double x, double z, double y) => Siperde(x, z, y) ? RH - Esik - .25 : double.PositiveInfinity;

        // ------------------------------------------------------------ çarpışma
        /// <summary>Siperin ya da tünelin içindeyken gövdeyi boşlukta tutar; duvar boyunca kaydırır.</summary>
        public bool It(ref double x, ref double z, double r, double y) { bool v = It0(ref x, ref z, r, y); if (BlokIt(ref x, ref z, r, y)) { It0(ref x, ref z, r, y); v = true; } return v; }

        bool BlokIt(ref double x, ref double z, double r, double y)
        {
            int c = Hucre(x, z); if (Bos(c)) return false; bool vur = false; int sn = -1;
            for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
            {
                int i = _t.Lis[k]; if (i < _nS) continue; if (i >= _nO) break; int t = i < _nT ? T[i - _nS].Hat : O[i - _nT].T; if (t == sn) continue; sn = t; var B = Tuneller[t].B;
                for (int n = 0; n < B.Count; n++)
                {
                    var b = B[n]; double px = x - b.X, pz = z - b.Z; if (px > 2 || px < -2 || pz > 2 || pz < -2 || y < b.Y - 1 || y > b.Y + BlkH - .1) continue;
                    double a = px * b.Ux + pz * b.Uz, w = pz * b.Ux - px * b.Uz, ca = a < -BlkD ? -BlkD : a > BlkD ? BlkD : a, cw = w < -BlkG ? -BlkG : w > BlkG ? BlkG : w, da = a - ca, dw = w - cw, d2 = da * da + dw * dw; if (d2 >= r * r) continue;
                    double na = a, nw = w; if (d2 > 1e-8) { double d = Kok(d2); na = ca + da / d * r; nw = cw + dw / d * r; } else na = a < 0 ? -BlkD - r : BlkD + r;
                    x = b.X + b.Ux * na - b.Uz * nw; z = b.Z + b.Uz * na + b.Ux * nw; vur = true;
                }
            }
            return vur;
        }

        public bool Blokta(double x, double z, double r)
        {
            int c = Hucre(x, z); if (c < 0) return false; int sn = -1;
            for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
            {
                int i = _t.Lis[k]; if (i < _nS) continue; if (i >= _nO) break; int t = i < _nT ? T[i - _nS].Hat : O[i - _nT].T; if (t == sn) continue; sn = t; var B = Tuneller[t].B;
                for (int n = 0; n < B.Count; n++) { var b = B[n]; double px = x - b.X, pz = z - b.Z, a = px * b.Ux + pz * b.Uz, w = pz * b.Ux - px * b.Uz; if (Math.Abs(a) < BlkD + r && Math.Abs(w) < BlkG + r) return true; }
            }
            return false;
        }

        bool It0(ref double x, ref double z, double r, double y)
        {
            int c = Hucre(x, z); if (Bos(c)) return false; double h = _a.Al(x, z); if (y >= h - Esik) return false; double en = 1e9, hx = 0, hz = 0;
            for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
            {
                int i = _t.Lis[k]; if (i >= _nS) break; var s = S[i];
                double px = x - s.Ax, pz = z - s.Az, t0 = px * s.Ux + pz * s.Uz, t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, cx = s.Ax + s.Ux * t, cz = s.Az + s.Uz * t, dx = x - cx, dz = z - cz, d = Kok(dx * dx + dz * dz), m = s.W - r, e = d - m;
                if (e >= en || e > 1.3) continue; double der = s.Da + (s.Db - s.Da) * t / s.L, f = s.Mut ? der : h - der; if (y < f - 1 || f > h - Esik && e > 0) continue; if (e <= 0) return false;
                en = e; hx = cx + dx / d * m; hz = cz + dz / d * m;
            }
            if (Bosluk(x, z, y, 1.2, Th - .3, true, r) && _qe + r < en) { if (_qe + r <= 0) return false; en = _qe + r; hx = _qx; hz = _qz; }
            if (en > 1.3) return false; x = hx; z = hz; return true;
        }

        /// <summary>Araç tekerleği: siper hendektir, daire kenarda durur.</summary>
        public bool ItArac(ref double x, ref double z, double r, double y)
        {
            bool vur = false;
            for (int n = 0; n < 2; n++)
            {
                int c = Hucre(x, z); if (c < 0) return vur; double en = 0, nx = 0, nz = 0, h = _a.Al(x, z); if (y > h + 1.5) return vur;
                for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
                {
                    int i = _t.Lis[k]; if (i >= _nS) break; var s = S[i]; double px = x - s.Ax, pz = z - s.Az, t0 = px * s.Ux + pz * s.Uz; if (s.Ub && t0 > s.L) continue;
                    double t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, der = s.Da + (s.Db - s.Da) * t / s.L; if ((s.Mut ? h - der : der) < .5) continue;
                    double dx = px - s.Ux * t, dz = pz - s.Uz * t, d = Kok(dx * dx + dz * dz), e = s.W + r - d; if (e <= en) continue; en = e; if (d > 1e-4) { nx = dx / d; nz = dz / d; } else { nx = -s.Uz; nz = s.Ux; }
                }
                if (en <= 0) return vur; x += nx * en; z += nz * en; vur = true;
            }
            return vur;
        }

        int EHucre(double x, double z) { double i = Math.Floor((x + _y) / 16), j = Math.Floor((z + _y) / 16); return !(i >= 0 && j >= 0 && i < _en && j < _en) ? -1 : (int)j * _en + (int)i; }

        /// <summary>Tel, rulo, demir ve halka engellerinden iter. ez: ağır araç teli ezer.</summary>
        public bool EngelIt(ref double x, ref double z, double r, double y, bool ez = false)
        {
            int c = EHucre(x, z); if (c < 0) return false; bool vur = false;
            for (int k = _et.Bas[c]; k < _et.Bas[c + 1]; k++)
            {
                var e = E[_et.Lis[k]]; if (TelEz[e.I] != 0) continue; double t = (x - e.Ax) * e.Ux + (z - e.Az) * e.Uz; t = t < 0 ? 0 : t > e.L ? e.L : t;
                double cx = e.Ax + e.Ux * t, cz = e.Az + e.Uz * t, dx = x - cx, dz = z - cz, d = Kok(dx * dx + dz * dz), m = e.R + r; if (d >= m) continue; double g = _a.Al(cx, cz); if (y > g + e.H - .15 || y < g - 1) continue;
                if (ez && e.Tel) { TelEz[e.I] = 1; Ezildi?.Invoke(e.I); continue; }
                if (d < 1e-4) { x = cx - e.Uz * m; z = cz + e.Ux * m; } else { x = cx + dx / d * m; z = cz + dz / d * m; }
                vur = true;
            }
            return vur;
        }

        /// <summary>r yarıçaplı ağır aracın değdiği teller (işaretlemez; sunucuya bildirmek için).</summary>
        public void TelBul(double x, double z, double r, double y, List<int> L)
        {
            int c = EHucre(x, z); if (c < 0) return;
            for (int k = _et.Bas[c]; k < _et.Bas[c + 1]; k++)
            {
                var e = E[_et.Lis[k]]; if (!e.Tel) continue; double t = (x - e.Ax) * e.Ux + (z - e.Az) * e.Uz; t = t < 0 ? 0 : t > e.L ? e.L : t;
                double cx = e.Ax + e.Ux * t, cz = e.Az + e.Uz * t, dx = x - cx, dz = z - cz, m = e.R + r; if (dx * dx + dz * dz >= m * m) continue; double g = _a.Al(cx, cz); if (y > g + e.H - .15 || y < g - 1) continue; L.Add(e.I);
            }
        }

        /// <summary>Sunucunun listesindeki telleri ezilmiş yapar; tam: listede olmayan tel yeniden dikilir (yeni maç).</summary>
        public void TelAl(IReadOnlyList<int> L, bool tam)
        {
            if (tam) { var v = new HashSet<int>(); if (L != null) for (int i = 0; i < L.Count; i++) v.Add(L[i]); for (int i = 0; i < TelEz.Length; i++) if (TelEz[i] != 0 && !v.Contains(i)) { TelEz[i] = 0; Ezildi?.Invoke(i); } }
            if (L != null) for (int n = 0; n < L.Count; n++) { int i = L[n]; if (i >= 0 && i < E.Length && E[i].Tel && TelEz[i] == 0) { TelEz[i] = 1; Ezildi?.Invoke(i); } }
        }

        static bool Uz(double ax, double az, double ux, double uz, double l, double w, double x, double z, double r) { double px = x - ax, pz = z - az, t = px * ux + pz * uz; t = t < 0 ? 0 : t > l ? l : t; double dx = px - ux * t, dz = pz - uz * t; return dx * dx + dz * dz < (w + r) * (w + r); }

        /// <summary>r metre içinde siper, krater, tel ya da demir var mı.</summary>
        public bool Yakin(double x, double z, double r)
        {
            int i0 = (int)Math.Max(0, Math.Floor((x - r - Pay + _y) / Hc)), i1 = (int)Math.Min(_cn - 1, Math.Floor((x + r + Pay + _y) / Hc)), j0 = (int)Math.Max(0, Math.Floor((z - r - Pay + _y) / Hc)), j1 = (int)Math.Min(_cn - 1, Math.Floor((z + r + Pay + _y) / Hc));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { int c = j * _cn + i; for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++) { int n = _t.Lis[k]; if (n < _nS) { var s = S[n]; if (Uz(s.Ax, s.Az, s.Ux, s.Uz, s.L, s.W, x, z, r)) return true; } else if (n >= _nO) { var q = K[n - _nO]; double dx = x - q.X, dz = z - q.Z; if (dx * dx + dz * dz < (q.R + r) * (q.R + r)) return true; } } }
            int a0 = (int)Math.Max(0, Math.Floor((x - r + _y) / 16)), a1 = (int)Math.Min(_en - 1, Math.Floor((x + r + _y) / 16)), b0 = (int)Math.Max(0, Math.Floor((z - r + _y) / 16)), b1 = (int)Math.Min(_en - 1, Math.Floor((z + r + _y) / 16));
            for (int j = b0; j <= b1; j++) for (int i = a0; i <= a1; i++) { int c = j * _en + i; for (int k = _et.Bas[c]; k < _et.Bas[c + 1]; k++) { var e = E[_et.Lis[k]]; if (Uz(e.Ax, e.Az, e.Ux, e.Uz, e.L, e.R, x, z, r)) return true; } }
            return false;
        }

        // ------------------------------------------------------------ ışın
        double _adm = .5;
        static double Enb(double a, double b) => a > b ? a : b;
        static double Enk(double a, double b) => a < b ? a : b;

        // boşluk ölçüsü: artı hava, eksi katı. _adm: bir sonraki güvenli adım
        double Hava(double x, double y, double z)
        {
            double g = Yuz(x, z), f = y - g;
            if (f >= 0) { _adm = Enb(.5, f * .55); if (RDis < 9) _adm = Enk(_adm, RTip == 1 && y < RH + Tor ? Enb(.1, Enk(f, -RDis)) : Enb(.12, Enb((y - RH - Tor - .01) * .55, (RDis - TorEn) * .9))); return f; }
            if (!_rTun) return f; double en = -1e9; int tn = -1, c = Hucre(x, z);
            for (int k = _t.Bas[c]; k < _t.Bas[c + 1]; k++)
            {
                int i = _t.Lis[k]; if (i < _nS) continue; if (i >= _nO) break; double e, ty;
                if (i < _nT) { var s = T[i - _nS]; double px = x - s.Ax, pz = z - s.Az, t0 = px * s.Ux + pz * s.Uz; if (s.Ua && t0 < 0 || s.Ub && t0 > s.L) continue; double t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, dx = px - s.Ux * t, dz = pz - s.Uz * t; e = s.W - Kok(dx * dx + dz * dz); ty = s.Da + (s.Db - s.Da) * t / s.L; }
                else { var o = O[i - _nT]; double px = x - o.X, pz = z - o.Z, a = px * o.Ux + pz * o.Uz, v = pz * o.Ux - px * o.Uz; e = Enk(o.L - (a < 0 ? -a : a), o.G - (v < 0 ? -v : v)); ty = o.Y; }
                double u = Enk(e, Enk(y - ty, ty + Th - y)); if (u > en) { en = u; tn = i < _nT ? T[i - _nS].Hat : O[i - _nT].T; }
            }
            if (en > 0 && tn >= 0)
            {
                var B = Tuneller[tn].B;
                for (int n = 0; n < B.Count; n++) { var b = B[n]; double px = x - b.X, pz = z - b.Z; if (px > 3 || px < -3 || pz > 3 || pz < -3) continue; double a = px * b.Ux + pz * b.Uz, v = pz * b.Ux - px * b.Uz, e = Enb(Enb((a < 0 ? -a : a) - BlkD, (v < 0 ? -v : v) - BlkG), y - b.Y - BlkH); if (e < en) en = e == 0 ? -1e-6 : e; }
            }
            if (en > 0) { _adm = Enb(.1, en); return en; }
            return en > f || tn >= 0 && en > -.36 ? en : f;
        }

        static double KopBir(in KopruT q, double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            double px = ox - q.X, pz = oz - q.Z, a0 = px * q.Ux + pz * q.Uz, v0 = pz * q.Ux - px * q.Uz, da = dx * q.Ux + dz * q.Uz, dv = dz * q.Ux - dx * q.Uz, eg = (q.Y1 - q.Y0) / (2 * Kl), h0 = oy - q.Y0 - eg * (a0 + Kl), dh = dy - eg * da, t0 = 0, t1 = en;
            for (int i = 0; i < 3; i++)
            {
                double A = i == 0 ? a0 : i == 1 ? v0 : h0, D = i == 0 ? da : i == 1 ? dv : dh, lo = i == 0 ? -Kl : i == 1 ? -Kg : -Kk, hi = i == 0 ? Kl : i == 1 ? Kg : 0;
                if (D < 1e-9 && D > -1e-9) { if (A < lo || A > hi) return en; continue; }
                double a = (lo - A) / D, c = (hi - A) / D; if (a > c) { double w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) return en;
            }
            return t0;
        }

        double KopIsin(double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            int i = (int)Math.Floor((ox + _y) / 32), j = (int)Math.Floor((oz + _y) / 32), si = dx > 0 ? 1 : -1, sj = dz > 0 ? 1 : -1; double t = 0, ax = dx > 1e-9 || dx < -1e-9 ? 32 / (dx * si) : 1e9, az = dz > 1e-9 || dz < -1e-9 ? 32 / (dz * sj) : 1e9;
            double tx = ax > 1e8 ? 1e9 : ((i + (si > 0 ? 1 : 0)) * 32 - _y - ox) / dx, tz = az > 1e8 ? 1e9 : ((j + (sj > 0 ? 1 : 0)) * 32 - _y - oz) / dz;
            while (t < en)
            {
                if (i >= 0 && j >= 0 && i < _kn && j < _kn) { int c = j * _kn + i; for (int k = _kt.Bas[c]; k < _kt.Bas[c + 1]; k++) { double u = KopBir(Kopruler[_kt.Lis[k]], ox, oy, oz, dx, dy, dz, en); if (u < en) en = u; } }
                else if (si > 0 ? i >= _kn : i < 0) return en; else if (sj > 0 ? j >= _kn : j < 0) return en;
                if (tx < tz) { t = tx; tx += ax; i += si; } else { t = tz; tz += az; j += sj; }
            }
            return en;
        }

        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            if (Kopruler.Length > 0) en = KopIsin(ox, oy, oz, dx, dy, dz, en);
            double t = 0, on, f0 = Hava(ox, oy, oz); if (f0 < 0) return f0 > -.6 && RDis > 1 && !_rTun ? en : 0;
            while (t < en)
            {
                if (dy >= 0 && oy + dy * t > _enY) return en; on = t; t += _adm; if (t > en) t = en;
                if (Hava(ox + dx * t, oy + dy * t, oz + dz * t) < 0) { double a = on, b = t; for (int i = 0; i < 9; i++) { double m = (a + b) / 2; if (Hava(ox + dx * m, oy + dy * m, oz + dz * m) < 0) b = m; else a = m; } return b; }
            }
            return en;
        }

        // ------------------------------------------------------------ merdiven ve tırmanma
        /// <summary>(x, y, z)'deki kişinin tutunabileceği siper merdiveni; yonVar: yüzü (fx, fz) merdivene dönük olmalı.</summary>
        public Merdiven MerdivenBul(double x, double y, double z, bool yonVar = false, double fx = 0, double fz = 0, double en = .85)
        {
            int c = EHucre(x, z); if (c < 0) return null;
            for (int k = _mt.Bas[c]; k < _mt.Bas[c + 1]; k++) { var m = Merdivenler[_mt.Lis[k]]; double px = x - m.X, pz = z - m.Z, d = -(px * m.Nx + pz * m.Nz), v = pz * m.Nx - px * m.Nz; if (d < -.1 || d > en || v > .6 || v < -.6 || y > m.Ust - 1 || y < m.Y - .6 || yonVar && fx * m.Nx + fz * m.Nz < .7) continue; return m; }
            return null;
        }

        /// <summary>Tırmanma/atlama yolu: hareket kolunun izleyeceği dört nokta ve kesirleri (tirman.js biçimi).</summary>
        public sealed class Tirmanis { public string Tip; public bool Merdivenle, Duvar, Tel, UzunDusus; public double H, Ust, G, Yaw, Uc; public readonly double[] D = new double[3]; public readonly double[] P = new double[12]; }
        /// <summary>Orada ayakta durulur mu: (x, y, z, yarıçap).</summary>
        public delegate bool BosMu(double x, double y, double z, double r);
        static readonly double[] Dl = { .95, 1.2, 1.5, .75 };

        static void Koy(double[] P, int i, double x, double y, double z) { P[i * 3] = x; P[i * 3 + 1] = y; P[i * 3 + 2] = z; }

        Tirmanis DuvarTir(double x, double y, double z, double r, BosMu bos, double fx, double fz)
        {
            const double Uzak = 1.05, EnAz = .55, EnCok = 2.8; if (Yeralti(x, z, y) || !Siperde(x, z, y)) return null; Parca s = null; double wx = 0, wz = 0;
            for (double d = .1; d <= r + Uzak; d += .06) { wx = x + fx * d; wz = z + fz * d; Yuz(wx, wz); if (RTip != 1) { s = _rs; break; } }
            if (s == null) return null;
            double px = wx - s.Ax, pz = wz - s.Az, t0 = px * s.Ux + pz * s.Uz, t = t0 < 0 ? 0 : t0 > s.L ? s.L : t0, cx = s.Ax + s.Ux * t, cz = s.Az + s.Uz * t, dl0 = Kok((wx - cx) * (wx - cx) + (wz - cz) * (wz - cz)); if (dl0 == 0) dl0 = 1; double nx = (wx - cx) / dl0, nz = (wz - cz) / dl0; if (fx * nx + fz * nz < .55) return null;
            double bx = cx + nx * s.W, bz = cz + nz * s.W, a = (x - bx) * nx + (z - bz) * nz; if (a > .1 || a < -r - Uzak) return null; if (Yeralti(bx - nx * .3, bz - nz * .3, y) || Kopru(bx, bz) > -90 || Kopru(x, z) > y + 1) return null;
            double ust = Yuz(bx + nx * .25, bz + nz * .25); if (RTip == 1) return null; double h = ust - y; if (h < EnAz || h > EnCok) return null;
            for (int i = 0; i < 4; i++)
            {
                double dl = Dl[i], qx = bx + nx * dl, qz = bz + nz * dl, g = Yuz(qx, qz); if (RTip == 1 || g > ust + .4 || g < ust - 1.4 || !bos(qx, g, qz, r) || !bos(bx + nx * .3, ust, bz + nz * .3, .24)) continue;
                var o = new Tirmanis { Tip = "tirman", Duvar = true, H = h, Ust = ust, G = g, Yaw = Math.Atan2(-nx, -nz) }; o.D[0] = -r - .04; o.D[1] = .08; o.D[2] = dl;
                Koy(o.P, 0, x, y, z); Koy(o.P, 1, bx + nx * (-r - .04), y, bz + nz * (-r - .04)); Koy(o.P, 2, bx + nx * .08, ust, bz + nz * .08); Koy(o.P, 3, qx, g, qz); return o;
            }
            return null;
        }

        /// <summary>Siperden çıkış: önce merdiven, yoksa duvardan (tirman). yaw: web radyanı. kapali: siperde/tünelde olduğu için kutuya da tırmanılamaz.</summary>
        public Tirmanis Tirman(double x, double y, double z, double yaw, double r, BosMu bos, bool yalnizMerdiven, out bool kapali)
        {
            kapali = false; double fx = -Math.Sin(yaw), fz = -Math.Cos(yaw); var m = MerdivenBul(x, y, z, true, fx, fz, 1.1);
            if (m == null) { var d = yalnizMerdiven ? null : DuvarTir(x, y, z, r, bos, fx, fz); if (d == null) kapali = Siperde(x, z, y) || Yeralti(x, z, y); return d; }
            for (int i = 0; i < 4; i++)
            {
                double dl = Dl[i], qx = m.X + m.Nx * dl, qz = m.Z + m.Nz * dl, g = Yuz(qx, qz); if (RTip == 1 || g > m.Ust + .4 || !bos(qx, g, qz, r)) continue;
                var o = new Tirmanis { Tip = "tirman", Merdivenle = true, H = m.Ust - y, Ust = m.Ust, G = g, Yaw = Math.Atan2(-m.Nx, -m.Nz) }; o.D[0] = -.42; o.D[1] = -.36; o.D[2] = dl;
                Koy(o.P, 0, x, y, z); Koy(o.P, 1, m.X - m.Nx * .42, y, m.Z - m.Nz * .42); Koy(o.P, 2, m.X - m.Nx * .36, m.Ust, m.Z - m.Nz * .36); Koy(o.P, 3, qx, g, qz); return o;
            }
            return null;
        }

        readonly List<Engel> _el = new List<Engel>();
        double Tepe(Engel q, double x, double z) { double a = (x - q.Ax) * q.Ux + (z - q.Az) * q.Uz, k = a < 0 ? 0 : a > q.L ? q.L : a; return _a.Al(q.Ax + q.Ux * k, q.Az + q.Uz * k) + q.H; }
        static double Kare(Engel q, double x, double z) { double X = x - q.Ax, Z = z - q.Az, k = X * q.Ux + Z * q.Uz; k = k < 0 ? 0 : k > q.L ? q.L : k; double a = X - q.Ux * k, b = Z - q.Uz * k; return Kok(a * a + b * b); }

        /// <summary>Dikenli tel, rulo ve demir engelin üstünden atlama yolu (engelTir, sürüm 142). hiz: yatay hız (m/sn).</summary>
        public Tirmanis EngelTir(double x, double y, double z, double yaw, double r, double hiz, BosMu bos)
        {
            const double Uzak = .72, Kalin = 2.3, EnAz = .45, EnCok = 1.62; double fx = -Math.Sin(yaw), fz = -Math.Cos(yaw), er = Uzak + Math.Min(.75, hiz * .11); int c = EHucre(x, z); if (c < 0 || Yeralti(x, z, y)) return null;
            _el.Clear(); for (int k = _et.Bas[c]; k < _et.Bas[c + 1]; k++) { var q = E[_et.Lis[k]]; if (TelEz[q.I] == 0) _el.Add(q); }
            Engel e = null; double ip = 1e9, nx = 0, nz = 0, d = 0;
            foreach (var q in _el)
            {
                double px = x - q.Ax, pz = z - q.Az, ax, az, ad;
                if (q.L > .01) { double t = px * q.Ux + pz * q.Uz; if (t < -.1 || t > q.L + .1) continue; double v = pz * q.Ux - px * q.Uz, g = v > 0 ? 1 : -1; ax = q.Uz * g; az = -q.Ux * g; ad = v * g; } else { ad = Kok(px * px + pz * pz); if (ad < .05) continue; ax = -px / ad; az = -pz / ad; }
                double bak = fx * ax + fz * az, o1 = ad - q.R; if (bak < .72 || o1 < r - .12 || o1 - r > er) continue; double pn = o1 + (1 - bak) * .8; if (pn < ip) { ip = pn; e = q; nx = ax; nz = az; d = ad; }
            }
            if (e == null) return null; double dar = 0, X0 = x, Z0 = z, on = d - e.R; bool xDem = !e.Tel && !e.Halka;
            if (xDem) { double zx = Math.Sin(e.Yon), zz = Math.Cos(e.Yon); if (fx * zx + fz * zz < 0) { zx = -zx; zz = -zz; } double a = Math.Atan2(fz * zx - fx * zz, fx * zx + fz * zz), k = a > .6 ? .6 : a < -.6 ? -.6 : a, co = Math.Cos(k), q = Math.Sin(k); nx = fx * co + fz * q; nz = fz * co - fx * q; d = (e.Ax - x) * nx + (e.Az - z) * nz; if (d < .6) return null; X0 = e.Ax - nx * d; Z0 = e.Az - nz * d; dar = e.R - .35; }
            double yuzD = d - e.R + dar, ust = Tepe(e, x, z) + (xDem ? .1 : 0), uc = d + e.R; if (ust - y < EnAz || ust - y > EnCok) return null;
            for (double q = .2; q < on - .2; q += .2) if (!bos(x + nx * q, y, z + nz * q, .18)) return null;
            for (int tur = 0; tur < 3; tur++)
            {
                bool var_ = false; double sd = 0, sg = 0;
                for (int j = 0; j < 5; j++) { double dl = uc + r + .07 + j * .12, qx = X0 + nx * dl, qz = Z0 + nz * dl, g = Yuz(qx, qz); if (ust - g < .2 || ust - g > 3 || !bos(qx, g, qz, r) || !bos(qx, ust - .1, qz, .2)) continue; var_ = true; sd = dl; sg = g; break; }
                if (var_)
                {
                    double ort = (yuzD + uc) / 2, bas = Math.Max(0, yuzD - .3); if (!bos(X0 + nx * yuzD, ust, Z0 + nz * yuzD, .26) || !bos(X0 + nx * ort, ust, Z0 + nz * ort, .26) || !bos(X0 + nx * uc, ust, Z0 + nz * uc, .26)) return null;
                    var o = new Tirmanis { Tip = "atla", Tel = true, H = ust - y, Ust = ust, G = sg, Uc = uc, UzunDusus = ust - sg > 1.45, Yaw = Math.Atan2(-nx, -nz) }; o.D[0] = bas; o.D[1] = ort; o.D[2] = sd;
                    Koy(o.P, 0, x, y, z); Koy(o.P, 1, X0 + nx * bas, y, Z0 + nz * bas); Koy(o.P, 2, X0 + nx * ort, ust, Z0 + nz * ort); Koy(o.P, 3, X0 + nx * sd, sg, Z0 + nz * sd); return o;
                }
                Engel ek = null; double eu = 1e9;
                foreach (var q in _el) { if (q == e) continue; for (double a = uc - .3; a < yuzD + Kalin; a += .1) if (Kare(q, X0 + nx * a, Z0 + nz * a) < q.R + .1) { double b = a; while (b < a + 2) { if (Kare(q, X0 + nx * b, Z0 + nz * b) >= q.R) break; b += .05; } if (b > uc + .02 && b < eu) { eu = b; ek = q; } break; } }
                if (ek == null || eu - yuzD > Kalin) return null; uc = eu; ust = Math.Max(ust, _a.Al(X0 + nx * uc, Z0 + nz * uc) + ek.H); if (ust - y > EnCok) return null;
            }
            return null;
        }

        /// <summary>Kareye değen parçalar (parça parça çizim için). Sonuç parça sırasındadır.</summary>
        public void Parcalar(double x0, double z0, double x1, double z1, List<Parca> s, List<Parca> t, List<Oda> o, List<Krater> k)
        {
            var g = new SortedSet<int>(); int j0 = Math.Max(0, WebSayi.Tam((z0 + _y) / Hc)), j1 = Math.Min(_cn - 1, WebSayi.Tam((z1 + _y) / Hc)), i0 = Math.Max(0, WebSayi.Tam((x0 + _y) / Hc)), i1 = Math.Min(_cn - 1, WebSayi.Tam((x1 + _y) / Hc));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) for (int q = _t.Bas[j * _cn + i]; q < _t.Bas[j * _cn + i + 1]; q++) g.Add(_t.Lis[q]);
            foreach (int q in g) if (q < _nS) s?.Add(S[q]); else if (q < _nT) t?.Add(T[q - _nS]); else if (q < _nO) o?.Add(O[q - _nT]); else k?.Add(K[q - _nO]);
        }
    }
}
