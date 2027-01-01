// Kötü hatta uzaktaki oyuncu ve araç nasıl görünür: gönderen → sunucu (80 ms adım, 40 ms ek görüntü) → bu telefon yolunu benzetir, ekrandaki yolu gerçek yolla karşılaştırır. Ağ ve Unity gerekmez.
//   mantik_calistir.py GecikmeTesti.cs            tablo: eski (web/ara.js = Ara) ve yeni (Oynatim)
// Hat TCP gibidir: paketler sırayla gelir, kaybolan paket yeniden yollanana kadar arkasındakiler de bekler. Ölçüler:
//   sıçrama: bir karede gerçek hızın 2,5 katından fazla yer değiştirme (en büyüğü m, sayısı /dk) · geri: gidilen yönün tersine toplam yol (m/dk)
//   titreme: kareler arası hız değişimi (m/sn, ortalama karekök; gerçek yolunki çıkarılmamıştır) · gecikme: ekrandaki yerin gerçek yoldan kaç ms geride olduğu (ortanca / %95) · donma: yürürken duran süre (sn/dk)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using SonCephe.Web.Ag;

static class GecikmeTesti
{
    sealed class Hat
    {
        readonly Random R; readonly double ms, oyna, kayip; readonly List<(double b, double s)> kesik; double son;
        public Hat(int tohum, double ms, double oyna, double kayip, List<(double, double)> kesik) { R = new Random(tohum); this.ms = ms; this.oyna = oyna; this.kayip = kayip; this.kesik = kesik; }
        /// <summary>t anında yollanan paketin varışı.</summary>
        public double Var(double t)
        {
            double v = t + ms + (R.NextDouble() * 2 - 1) * oyna; for (int i = 0; i < 3 && R.NextDouble() < kayip; i++) v += Math.Max(200, ms * 2 + 120); foreach (var (b, s) in kesik) if (t > b && t < b + s || v > b && v < b + s) v = Math.Max(v, b + s + ms); return son = Math.Max(son + .05, v);
        }
    }

    struct Nokta { public double x, z, r, v; }
    /// <summary>Gerçek yol: 4 ms adımla. kisi: koşar, yön değiştirir, durur, sağa sola oynar; arac: hızlanır, döner, fren yapar.</summary>
    static Nokta[] Yol(int tohum, double sure, bool arac)
    {
        var R = new Random(tohum); int N = (int)(sure / 4) + 1; var o = new Nokta[N]; double x = 0, z = 0, r = 0, v = 0, hv = 0, dr = 0, kal = 0, yan = 0, dt = .004;
        for (int i = 0; i < N; i++)
        {
            if ((kal -= dt) <= 0)
            {
                double q = R.NextDouble(); if (arac) { kal = 1.5 + R.NextDouble() * 3; hv = q < .2 ? 0 : 12 + R.NextDouble() * 22; dr = (R.NextDouble() - .5) * 1.1; }
                else if (q < .25) { hv = 0; kal = .6 + R.NextDouble() * 2.4; dr = 0; } else if (q < .5) { hv = 4; yan = yan > 0 ? -1 : 1; kal = .3 + R.NextDouble() * .5; dr = 0; } else { hv = 6.3; yan = 0; kal = 1 + R.NextDouble() * 3; dr = (R.NextDouble() - .5) * 2.4; }
            }
            double iv = arac ? (hv > v ? 7 : 11) : 40; v += Math.Max(-iv * dt, Math.Min(iv * dt, hv - v)); r += dr * dt * (arac ? Math.Min(1, v / 8) : 1); double a = r + yan * Math.PI / 2; x += Math.Sin(a) * v * dt; z += Math.Cos(a) * v * dt; o[i] = new Nokta { x = x, z = z, r = r, v = v };
        }
        return o;
    }
    static Nokta Al(Nokta[] L, double t) { double q = Math.Max(0, Math.Min(L.Length - 1.001, t / 4)); int i = (int)q; double k = q - i; var a = L[i]; var b = L[i + 1]; return new Nokta { x = a.x + (b.x - a.x) * k, z = a.z + (b.z - a.z) * k, r = a.r + (b.r - a.r) * k, v = a.v }; }

    sealed class Olcu { public double sic, sicN, geri, tit, gec, gec95, don, kalkis; }

    /// <param name="aralik">Gönderenin paket aralığı (ms).</param>
    /// <param name="arac">0 kişi · 1 araç, yalnız aracın kendi kaydı (160 ms'de bir, anı sunucunun adımı) · 2 araç, gerçek ikili paketlerle <see cref="Mac"/> üzerinden (sürücünün kaydı da içinde)</param>
    static Olcu Kos(int tohum, double ms, double oyna, double kayip, double kesSn, bool kesGonderen, double aralik, int arac, bool yeni, double sure = 60000)
    {
        var R = new Random(tohum * 31 + 7); var yol = Yol(tohum, sure, arac > 0); var kes = new List<(double, double)>(); if (kesSn > 0) for (double t = 9000; t < sure - 8000; t += 15000) kes.Add((t, kesSn * 1000)); var yok = new List<(double, double)>();
        var cik = new Hat(tohum * 3 + 1, ms, oyna, kayip, kesGonderen ? kes : yok); var ine = new Hat(tohum * 5 + 2, ms, oyna, kayip, kesGonderen ? yok : kes);
        // gönderen: 60 kare/sn
        var G = new List<(double var_, double x, double z, double r)>(); double sonG = -999; for (double t = 0; t < sure; t += 16 + R.NextDouble() * 1.4) if (t - sonG >= aralik) { var p = Al(yol, t); string k = Math.Round(p.x * 20) + "/" + Math.Round(p.z * 20) + "/" + Math.Round(p.r * 1e4); if (k == sonK && t - sonG < 330) continue; sonK = k; sonG = t; G.Add((cik.Var(t), Math.Round(p.x * 20) / 20, Math.Round(p.z * 20) / 20, p.r)); }
        sonK = null;
        // sunucu
        var P = new List<(double var_, double t, double x, double z, double r)>(); var PB = new List<byte[]>(); int gi = 0, tik = 0, ay = 0; double sx = 0, sz = 0, sr = 0, sonT = 0, bx = 1e9, bz = 0, br = 0, bt = 0; int no = 0, aNo = -1;
        for (double t = 3; t < sure; t += 40)
        {
            while (gi < G.Count && G[gi].var_ <= t) { (sonT, sx, sz, sr) = G[gi]; gi++; no++; } bool ek = (tik++ & 1) == 1; if (gi == 0) continue;
            if (arac == 1) { if (ek || (tik / 2) % 2 == 1 || aNo == no) continue; aNo = no; P.Add((ine.Var(t), Math.Floor(t), sx, sz, sr)); continue; }
            if (arac == 2)
            {
                bool kisi = true; /* yakın: her adımda ve ek görüntüde */ bool ay2 = bx == sx && bz == sz && br == sr; if (ay2) { if (ay >= 2 && t - bt < 900) kisi = false; else ay++; } else ay = 0; if (kisi) { bx = sx; bz = sz; br = sr; bt = t; } bool ar = !ek && (tik / 2) % 2 == 0 && aNo != no; if (ar) aNo = no; if (!kisi && !ar) continue;
                PB.Add(Paket(t, kisi, ar, sx, sz, sr, sonT)); P.Add((ine.Var(t), 0, 0, 0, 0)); continue;
            }
            bool ayni = bx == sx && bz == sz && br == sr; if (ayni) { if (ay >= 2 && t - bt < 900) continue; ay++; } else ay = 0; bx = sx; bz = sz; br = sr; bt = t; double yas = Math.Min(255, Math.Floor((t - sonT) / 4)) * 4; P.Add((ine.Var(t), Math.Floor(t) - yas, sx, sz, sr));
        }
        // bu telefon: 60 kare/sn, arada bir uzun kare
        var A = new Ara(); var O = new Oynatim(); int pi = 0; double onceT = 0; const double KAY = 51234; var m = new Olcu(); var gl = new List<double>(); double px = 0, pz = 0, pvx = 0, pvz = 0, tk = 0; int tn = 0, n = 0; bool var_ = false; double tahmin = 200; var kalk = new List<double>(); double kalkT = -1;
        var mc = arac == 2 ? new SahteMac() : null;
        for (double t = 0; t < sure - 200; )
        {
            double dt = 15.5 + R.NextDouble() * 2.3; if (R.NextDouble() < .004) dt = 45; t += dt; while (pi < P.Count && P[pi].var_ <= t) { var p = P[pi++]; if (mc != null) { mc.Ver(PB[pi - 1], p.var_ + KAY); continue; } if (yeni) O.Ekle(p.t, p.x, 0, p.z, p.r, p.var_ + KAY); else A.Ekle(p.t, p.x, 0, p.z, p.r, p.var_ + KAY); }
            double d = Math.Min(.05, dt / 1000); double x, z; if (mc != null) { if (!mc.Oku(t + KAY, d, out x, out z)) continue; } else { if (!(yeni ? O.Oku(t + KAY, d) : A.Oku(t + KAY, d))) continue; x = yeni ? O.X : A.X; z = yeni ? O.Z : A.Z; } if (!var_ || t < 4000) { var_ = true; px = x; pz = z; onceT = t; pvx = pvz = 0; continue; } n++;
            double gs = (t - onceT) / 1000, vx = (x - px) / gs, vz = (z - pz) / gs, yolK = Math.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz));
            // ekrandaki yerin gerçek yoldaki anı: son tahminin çevresinde en yakın nokta
            double en = 1e9, et = 0; for (double g = 0; g < 4600; g += g < 800 ? 8 : 24) { var q = Al(yol, t - g); double u = (q.x - x) * (q.x - x) + (q.z - z) * (q.z - z) + Math.Pow((g - tahmin) * .0016, 2); if (u < en) { en = u; et = g; } } tahmin += (et - tahmin) * .3; var gp = Al(yol, t - et); double gv = Math.Max(gp.v, Math.Max(Al(yol, t - et - 60).v, Al(yol, t - et + 60).v));
            if (gp.v > 2) gl.Add(et); double bek = Math.Max(1.2, gv) * gs; if (yolK > bek * 2.5 && yolK > .12) { m.sicN++; m.sic = Math.Max(m.sic, yolK); if (IZ != null && yeni && yolK > double.Parse(IZ)) Console.WriteLine($"   iz t={t:0} {yolK:0.00} m  gecikme {et:0}  son varış {(pi > 0 ? P[pi - 1].var_ : 0):0} (an {(pi > 0 ? P[pi - 1].t : 0):0})"); }
            double ya = gp.r; { var q1 = Al(yol, t - et - 30); var q2 = Al(yol, t - et + 30); double hx = q2.x - q1.x, hz = q2.z - q1.z, hl = Math.Sqrt(hx * hx + hz * hz); if (hl > .03) { double il = ((x - px) * hx + (z - pz) * hz) / hl; if (il < -.004) { m.geri -= il; if (GR != null && yeni && il < -.03) Console.WriteLine($"   geri t={t:0} {il:0.00} gec {et:0} hız {gp.v:0.0} adım {yolK:0.00}"); } if (yolK < gp.v * gs * .15 && gp.v > 2) m.don += gs; } }
            double ivx = vx - pvx, ivz = vz - pvz; tk += ivx * ivx + ivz * ivz; tn++; pvx = vx; pvz = vz; px = x; pz = z; onceT = t;
            // durup kalkma: gerçek hız 0 → >1 oldu, ekranda ne zaman 15 cm yürüdü
            if (kalkT < 0 && Al(yol, t).v > 1 && Al(yol, t - 30).v <= 1 && Al(yol, t - 450).v < .01) { kalkT = t; kx = x; kz = z; } if (kalkT >= 0 && (Math.Sqrt((x - kx) * (x - kx) + (z - kz) * (z - kz)) > .15 || t - kalkT > 3000)) { kalk.Add(t - kalkT); kalkT = -1; }
        }
        gl.Sort(); double dk = sure / 60000; m.sicN /= dk; m.geri /= dk; m.don /= dk; m.tit = Math.Sqrt(tk / Math.Max(1, tn)); m.gec = gl.Count > 0 ? gl[gl.Count / 2] : 0; m.gec95 = gl.Count > 0 ? gl[(int)(gl.Count * .95)] : 0; m.kalkis = kalk.Count > 0 ? kalk.Average() : 0; return m;
    }
    // ---- sunucu/mac.js anlik ve paketle: bir sürücü (kişi 7, koltuk 0) ve aracı (araç 3)
    const double KX = -.42, KZ = .18, BOY = 1.21;
    static byte[] Paket(double t, bool kisi, bool arac, double ax, double az, double yaw, double sonT)
    {
        var b = new byte[8 + (kisi ? 23 : 0) + (arac ? 10 : 0)]; uint an = (uint)Math.Floor(t); b[0] = 2; b[1] = (byte)an; b[2] = (byte)(an >> 8); b[3] = (byte)(an >> 16); b[4] = (byte)(an >> 24); b[5] = (byte)(kisi ? 1 : 0); b[7] = (byte)(arac ? 1 : 0); int p = 8;
        void S16(int o, int v) { b[o] = (byte)v; b[o + 1] = (byte)(v >> 8); } int Aci(double r) { r %= 6.28319; if (r < 0) r += 6.28319; return (int)Math.Round(r / 6.28319 * 65535); }
        if (kisi)
        {
            double s = Math.Sin(yaw), c = Math.Cos(yaw); int X = (int)Math.Floor((ax + (KX * c + KZ * s) * BOY) * 20 + .5), Z = (int)Math.Floor((az + (-KX * s + KZ * c) * BOY) * 20 + .5); b[p] = 7; b[p + 1] = (byte)Math.Min(255, (an - Math.Floor(sonT)) / 4); b[p + 2] = 1; b[p + 3] = 3; S16(p + 4, X); S16(p + 8, Z); b[p + 22] = (byte)(X >> 16 & 15 | (Z >> 16 & 15) << 4); S16(p + 10, Aci(yaw + Math.PI)); b[p + 15] = 255; b[p + 19] = 3; p += 23;
        }
        if (arac) { int X = (int)Math.Floor(ax * 20 + .5), Z = (int)Math.Floor(az * 20 + .5); b[p] = 3; S16(p + 1, X); S16(p + 3, Z); b[p + 9] = (byte)(X >> 16 & 15 | (Z >> 16 & 15) << 4); S16(p + 5, Aci(yaw)); b[p + 8] = 7; }
        return b;
    }
    /// <summary>Gerçek <see cref="Mac"/>: bağlantısız kurulur, paketler doğrudan okuyucusuna verilir.</summary>
    sealed class SahteMac
    {
        readonly MethodInfo oku; readonly Mac m; readonly MacAraci a; readonly object[] P = new object[3];
        public SahteMac()
        {
            const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; m = (Mac)Activator.CreateInstance(typeof(Mac), F, null, new object[] { new AgBaglanti(), null }, null); var b = (MacBaslangic)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(typeof(MacBaslangic)); b.Ben = 0;
            typeof(Mac).GetProperty("Baslangic").SetValue(m, b); typeof(Mac).GetProperty("Durum").SetValue(m, MacDurumu.Oyunda); var L = new MacAraci[4]; L[3] = a = new MacAraci { No = 3 }; typeof(Mac).GetField("araclar", F).SetValue(m, L); oku = typeof(Mac).GetMethod("Ikili", F);
        }
        public void Ver(byte[] b, double ms) { P[0] = b; P[1] = b.Length; P[2] = ms; oku.Invoke(m, P); }
        public bool Oku(double ms, double dt, out double x, out double z) { x = z = 0; if (a.SonPaket <= 0 || !a.Oku(ms, dt, out var y, out _)) return false; var w = SonCephe.Web.WebKoordinat.Nokta(y); x = w.x; z = w.z; return true; }
    }

    // ---- sunucunun yaya hız sınırı (sunucu/mac.js durumAl) ve 'duz': hat takılınca kendi karakterim
    /// <param name="kip">0: 'duz' yok sayılır (düzeltmeden önceki oyun) · 1: hemen uygulanır (web) · 2: <see cref="YerDuzeltme"/></param>
    static (double yanlisSn, int cekme, double enCekme, bool sonda) Duz(double kesSn, double hiz, int kip, double ping)
    {
        double ben = 0, sun = 0, hak = 60, sonT = 0, duzT = -1e9, yanlis = 0, en = 0; int cek = 0; double kb = 5000, ks = 5000 + kesSn * 1000; var yol = new Queue<(double v, double x)>(); var don = new Queue<(double v, double x)>(); double son = 0, son2 = 0, takilma = -1e9, sonG = -1e9; var D = new YerDuzeltme();
        double Var(double t, ref double s) { double v = t + ping / 2; if (t > kb && t < ks || v > kb && v < ks) v = Math.Max(v, ks + ping / 2); return s = Math.Max(s + .05, v); }
        for (double t = 0; t < 30000; t += 16)
        {
            if (t < 20000) ben += hiz * .016; if (t - sonG >= 78) { sonG = t; yol.Enqueue((Var(t, ref son), ben)); }
            while (yol.Count > 0 && yol.Peek().v <= t) { var (_, x) = yol.Dequeue(); double gec = Math.Min(2, (t - sonT) / 1000); sonT = t; hak = Math.Min(20, hak + 10 * gec); double dx = Math.Abs(x - sun); if (dx > hak + 1.5) { if (t - duzT > 400) { duzT = t; don.Enqueue((Var(t, ref son2), sun)); } } else { hak -= dx; sun = x; } }
            if (t >= ks && takilma < 0 && t < ks + 16 + ping / 2 + 16 && t >= ks + ping / 2) takilma = t;
            while (don.Count > 0 && don.Peek().v <= t) { var (_, x) = don.Dequeue(); double u = Math.Abs(ben - x); if (kip == 1 || kip == 2 && D.Uygula(t, u, 8, takilma, (int)ping)) { if (u > .5) cek++; en = Math.Max(en, u); ben = x; } }
            if (t > ks + 500 && Math.Abs(ben - sun) > 4) yanlis += .016;
        }
        return (yanlis, cek, en, Math.Abs(ben - sun) < 1);
    }

    static readonly string GR = Environment.GetEnvironmentVariable("GR"), IZ = Environment.GetEnvironmentVariable("IZ"); static string sonK; static double kx, kz;

    static int Main(string[] a)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; int kal = 0; int T = a.Length > 0 ? int.Parse(a[0]) : 4;
        var H = new (string ad, double ms, double oyna, double kayip, double kes, bool gonderen)[] { ("temiz 40 ms", 20, 3, 0, 0, false), ("80 ms ±15", 40, 8, .002, 0, false), ("120 ms ±40 %2", 60, 20, .02, 0, false), ("200 ms ±40 %5", 100, 20, .05, 0, false), ("80 ms, 1 sn kopma", 40, 8, 0, 1, false), ("80 ms, 3 sn kopma", 40, 8, 0, 3, false), ("80 ms, onun hattı 2 sn", 40, 8, 0, 2, true) };
        foreach (var (tur, aralik, arE, arY) in new[] { ("gerçek oyuncu (32 ms)", 32.0, 0, 0), ("uzak oyuncu (78 ms)", 78.0, 0, 0), ("araç (yakın, 32 ms)", 32.0, 1, 2), ("araç (78 ms)", 78.0, 1, 2) })
        {
            Console.WriteLine("\n" + tur + "\n" + "hat".PadRight(26) + "      en büyük sıçrama m · /dk    geri m/dk    titreme     gecikme ms (%95)     donma sn/dk   kalkış ms");
            foreach (var h in H)
            {
                foreach (bool yeni in new[] { false, true })
                {
                    var t = new Olcu(); for (int s = 1; s <= T; s++) { var o = Kos(s, h.ms, h.oyna, h.kayip, h.kes, h.gonderen, aralik, yeni ? arY : arE, yeni); t.sic = Math.Max(t.sic, o.sic); t.sicN += o.sicN / T; t.geri += o.geri / T; t.tit += o.tit / T; t.gec += o.gec / T; t.gec95 += o.gec95 / T; t.don += o.don / T; t.kalkis += o.kalkis / T; }
                    Console.WriteLine((yeni ? "" : h.ad).PadRight(26) + (yeni ? "yeni" : "eski") + $"{t.sic,10:0.00} {t.sicN,8:0.0} {t.geri,12:0.00} {t.tit,10:0.00} {t.gec,10:0} ({t.gec95,4:0}) {t.don,14:0.00} {t.kalkis,11:0}");
                    if (yeni) { bool yaya = arY == 0; if (t.sic > (yaya ? 1.6 : 7) || t.geri > (yaya ? 3.5 : 8)) { kal++; Console.WriteLine("   KALDI"); } }
                }
            }
        }
        Console.WriteLine("\nkendi karakterim: hat takılınca sunucunun bildiği yer (koşarken, 80 ms)\n" + "takılma".PadRight(12) + "  kip                 yanlış yerde sn   geri çekme   en büyük m   sonda yerinde");
        foreach (double k in new[] { 1.0, 2.0, 3.0, 4.0, 6.0 }) for (int kip = 0; kip < 3; kip++) { var o = Duz(k, 7.4, kip, 80); Console.WriteLine((kip == 0 ? k + " sn" : "").PadRight(12) + "  " + (kip == 0 ? "yok sayılır (eski)" : kip == 1 ? "hemen (web)       " : "yeni              ") + $"{o.yanlisSn,15:0.0} {o.cekme,12} {o.enCekme,12:0.0}   {(o.sonda ? "evet" : "HAYIR")}"); if (kip == 2 && (!o.sonda || o.cekme > 1)) kal++; }
        Console.WriteLine(kal == 0 ? "\nGEÇTİ" : "\nKALDI " + kal); return kal == 0 ? 0 : 1;
    }
}
