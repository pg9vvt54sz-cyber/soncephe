using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Dürbünün göze gelişi, kademesiz yakınlaştırma ve gövde salınımı (web/optik.js). Büyütme kameranın görüş açısından gelir; çizgilerin merkezi ekranın ortasında sabittir, sarsılan yalnız gövde ve camdır.
    /// Değişken büyütmeli dürbünler (6x: 3–6, 8x: 4–8) kaydırıcıyla ayarlanır.
    /// </summary>
    public sealed class OptikMotoru
    {
        /// <summary>game.js SCOPES: ad ve en yüksek büyütme.</summary>
        public static double Buyutme(string k) => k == "kirmizi" ? 1.35 : k == "yan" ? 1.25 : k == "x3" || k == "fuze" ? 3 : k == "x4" ? 4 : k == "x6" ? 6 : k == "x8" ? 8 : 1.2;
        public static string Ad(string k) => k == "kirmizi" ? "Refleks nişangâh" : k == "yan" ? "Yan nişangâh" : k == "x3" ? "3x dürbün" : k == "x4" ? "4x dürbün" : k == "x6" ? "6x dürbün" : k == "x8" ? "8x dürbün" : k == "fuze" ? "Füzeatar dürbünü" : "Demir nişangâh";
        public static bool Buyuten(string k) => k == "x3" || k == "x4" || k == "x6" || k == "x8";
        public static bool Degisken(string k, out double a, out double b) { bool f = k == "x6" || k == "fuze"; /* füzeatar: açılışta 3x, istenirse 6x'e kadar */ a = f ? 3 : 4; b = f ? 6 : 8; return f || k == "x8"; }
        /// <summary>Dürbünün ekrandaki boyu: gövdenin halkası üstte ve altta ekrandan taşmaz.</summary>
        public static double Boyu(string k) => k == "x3" ? .71 : k == "x4" ? .73 : k == "x6" ? .76 : .78;

        /// <summary>0–1 göze geliş; Tp: üçüncü şahıstan geçiş.</summary>
        public double K { get; private set; } public double Tp { get; private set; } public bool Nisanda { get; private set; } public string Tur { get; private set; } = "demir";
        /// <summary>Gövdenin salınımı ve sarsıntısı (ekran yüksekliğinin oranı).</summary>
        public double Ox { get; private set; } public double Oy { get; private set; } public double Tx { get; private set; } public double Ty { get; private set; }
        double _vx, _vy; double _py = double.NaN, _pp; readonly double[] _hedef = { 6, 8, 3 }, _su = { 6, 8, 3 };
        /// <summary>Atışta camın kızarması ve vurulunca çatlak: kalan görünürlük 0–1.</summary>
        public double Isi { get; private set; } public double Catlak { get; private set; } double _isiT = 9, _catT = 9;
        static int Yer(string k) => k == "x6" ? 0 : k == "x8" ? 1 : k == "fuze" ? 2 : -1;
        /// <summary>O anki büyütme.</summary>
        public double BuyutmeSu(string k) { int i = Yer(k); return i < 0 ? Buyutme(k) : _su[i]; }
        public double Hedef(string k) { int i = Yer(k); return i < 0 ? Buyutme(k) : _hedef[i]; }
        public void Ayarla(string k, double v, bool hemen = false) { int i = Yer(k); if (i < 0) return; Degisken(k, out var a, out var b); v = Math.Floor(HM.Kis(v, a, b) * 100 + .5) / 100; _hedef[i] = v; if (hemen) _su[i] = v; }
        /// <summary>Kaydırıcının yeri 0–1: her yerinde aynı parmak yolu aynı oranda büyütür.</summary>
        public static double Oran(string k, double v) { Degisken(k, out var a, out var b); return Math.Log(v / a) / Math.Log(b / a); }
        public static double OrandanBuyutme(string k, double o) { Degisken(k, out var a, out var b); return a * Math.Pow(b / a, HM.Kis(o, 0, 1)); }
        public bool Adim(double y) { if (!Nisanda || Yer(Tur) < 0) return false; Ayarla(Tur, OrandanBuyutme(Tur, Oran(Tur, Hedef(Tur)) + y * .1)); return true; }

        /// <summary>Her karede, kamera hesabından önce. nisan: silah göze gelsin; yaw/pitch: bakış (radyan).</summary>
        public void Kare(double dt, bool nisan, string tur, double yaw, double pitch)
        {
            if (nisan) Tur = tur; Nisanda = nisan; K += ((nisan ? 1 : 0) - K) * (1 - Math.Exp(-dt * 12)); if (nisan && K > .998) K = 1; if (!nisan && K < .002) K = 0; Tp = HM.Kis(Tp + (nisan ? dt / .1 : -dt / .15), 0, 1);
            for (int i = 0; i < _su.Length; i++) { double h = _hedef[i], c = _su[i]; _su[i] = Math.Abs(Math.Log(h / c)) < .0004 ? h : c * Math.Pow(h / c, 1 - Math.Exp(-dt * 13)); }
            double dy = double.IsNaN(_py) ? 0 : (yaw - _py + 9.4248) % 6.2832 - 3.1416, dp = double.IsNaN(_py) ? 0 : pitch - _pp; _py = yaw; _pp = pitch;
            double z = Math.Min(8, BuyutmeSu(Tur)), q = 1 - Math.Exp(-dt * 10); Ox += (HM.Kis(dy / Math.Max(dt, .004) * z * .01, -.045, .045) - Ox) * q; Oy += (HM.Kis(dp / Math.Max(dt, .004) * z * .01, -.045, .045) - Oy) * q;
            int n = (int)Math.Min(4, Math.Ceiling(dt / .012)); double d = dt / Math.Max(1, n);
            for (int i = 0; i < n; i++) { _vx += (-Tx * 420 - _vx * 26) * d; _vy += (-Ty * 420 - _vy * 26) * d; Tx += _vx * d; Ty += _vy * d; }
            if (_isiT < .42) { _isiT += dt; double u = Cikis(Math.Min(1, _isiT / .42)); Isi = u < .35 ? .62 + (.34 - .62) * u / .35 : .34 * (1 - (u - .35) / .65); } else Isi = 0;
            if (_catT < 1.7) { _catT += dt; double u = _catT / 1.7; Catlak = u < .55 ? 1 : Math.Max(0, 1 - (u - .55) / .45); } else Catlak = 0;
        }
        /// <summary>CSS ease-out: cubic-bezier(0, 0, .58, 1).</summary>
        static double Cikis(double x) { double a = 0, b = 1; for (int i = 0; i < 16; i++) { double m = (a + b) * .5; if (3 * (1 - m) * m * m * .58 + m * m * m < x) a = m; else b = m; } double t = (a + b) * .5; return 3 * (1 - t) * t * t + t * t * t; }
        public void Atis(double tepme) { double q = HM.Kis(tepme, .5, 3); _vy += .34 * q; _vx += (Zar.Al() - .5) * .3 * q; if (Nisanda && Buyuten(Tur)) _isiT = 0; }
        /// <summary>Dürbündeyken vurulursan cam çatlar, 1,7 sn'de geçer.</summary>
        public bool Vuruldu() { if (!Nisanda || K < .6 || !Buyuten(Tur)) return false; _catT = 0; _vy += .3; _vx += (Zar.Al() - .5) * .4; return true; }
        /// <summary>Ekran katmanının görünürlüğü 0–1.</summary>
        public double Gorunur(bool fpp) => Buyuten(Tur) && (Nisanda || fpp) ? HM.Kis((K - .16) / .16, 0, 1) : (Tur == "kirmizi" || Tur == "yan") && Nisanda ? HM.Kis((K - .8) / .16, 0, 1) : 0;
        /// <summary>Birinci şahıs silahı çizilsin mi: büyütmeli dürbünde silah göze gelene kadar, açık nişangâhlarda hep.</summary>
        public bool SilahGorunur(bool fpp) => Nisanda ? (fpp || Tp >= .6) && !(Buyuten(Tur) && K >= .42) : fpp;
        /// <summary>Boru sağ alttan göze kalkar: kayma (ekran yüksekliği oranı), dönme (derece), ölçek; kararti: camın siyahlığı.</summary>
        public void Boru(out double x, out double y, out double don, out double olcek, out double kararti)
        {
            double e0 = HM.Kis((K - .16) / .8, 0, 1), e = 1 - (1 - e0) * (1 - e0); x = (1 - e) * .34 + Tx * .6 + Ox * .5; y = (1 - e) * .3 + Ty * .6 + Oy * .5; don = Tx * 22; olcek = .44 + .56 * e + Math.Min(.03, Math.Abs(Ty) * .6); kararti = 1 - HM.Kis((K - .55) / .36, 0, 1);
        }
        public void Sifirla() { K = Tp = Ox = Oy = Tx = Ty = _vx = _vy = Isi = Catlak = 0; _isiT = _catT = 9; _py = double.NaN; Nisanda = false; }
    }

    /// <summary>Çift gözlü el dürbünü (web/eldurbun.js): herkeste vardır, silahsızken de çalışır; yalnız büyütür. Ateş, nişan, koşu, zıplama, araç ve yaralanma indirir.</summary>
    public sealed class ElDurbunu
    {
        public static readonly int[] Kademe = { 4, 8, 16 }; public const int EnUzak = 500;
        public bool Acik { get; private set; } public double K { get; private set; } public int Sira { get; private set; } = 1; /// <summary>Bakılan yerin uzaklığı (m); 0: 500 m'den uzak.</summary>
        public int Metre { get; private set; } double _olc; public event Action<bool> Degisti;
        public int Buyut => Acik ? Kademe[Sira] : 1;
        public void Ayar(bool ac, bool olur) { if (ac == Acik || ac && !olur) return; Acik = ac; _olc = 0; if (Degisti != null) Degisti(ac); }
        public void Yakin(int d = 0) => Sira = d != 0 ? Math.Max(0, Math.Min(Kademe.Length - 1, Sira + d)) : (Sira + 1) % Kademe.Length;
        /// <summary>indir: ateş, nişan ya da hızlı koşu. Dönüş: ateş düğmesi yutuldu (dürbünü indiren dokunuş mermi atmaz).</summary>
        public bool Kare(double dt, bool olur, bool ates, bool indir, Func<int> olc)
        {
            bool yut = false; if (Acik) { if (!olur) Ayar(false, false); else if (ates) { yut = true; Ayar(false, true); } else if (indir) Ayar(false, true); }
            K += ((Acik ? 1 : 0) - K) * (1 - Math.Exp(-dt * 12)); if (K < .004) K = 0; if (Acik && (_olc -= dt) <= 0) { _olc = .2; Metre = olc != null ? olc() : 0; } return yut;
        }
    }

    /// <summary>Takımda "Düşman" işareti (web/dusman.js): düşmanın o andaki yerine konur, 8 sn durur, kişiyi izlemez. Oyuncu başına en çok 3.</summary>
    public sealed class DusmanIsaretleri
    {
        public const double Sure = 8, Ara = 3, Sonuk = 1.4; public const int EnCok = 3;
        public sealed class Isaret { public int kisi, goren; public UnityEngine.Vector3 yer; public double t; /// <summary>0–1; son 1,4 sn'de söner.</summary>
            public float Gorunur(double an) { double y = an - t; return y >= Sure ? 0 : y > Sure - Sonuk ? (float)((Sure - y) / Sonuk) : 1; } }
        public readonly List<Isaret> L = new List<Isaret>(); double _bil = -9e9; readonly Dictionary<int, double> _son = new Dictionary<int, double>();
        public void Ekle(int kisi, int goren, UnityEngine.Vector3 yer, double an) { Sil(kisi); int n = 0, ilk = -1; for (int i = 0; i < L.Count; i++) if (L[i].goren == goren) { if (ilk < 0) ilk = i; n++; } if (n >= EnCok) L.RemoveAt(ilk); L.Add(new Isaret { kisi = kisi, goren = goren, yer = yer, t = an }); }
        public void Sil(int kisi) { for (int i = L.Count - 1; i >= 0; i--) if (L[i].kisi == kisi) L.RemoveAt(i); }
        public void Kare(double an) { for (int i = L.Count - 1; i >= 0; i--) if (an - L[i].t >= Sure) L.RemoveAt(i); }
        /// <summary>Ateş anında nişangâh bu düşmanın üstündeydi: sunucuya sorulsun mu (saniyede en çok bir).</summary>
        public bool Bildir(int kisi, double an) { if (an - _bil < 1) return false; for (int i = 0; i < L.Count; i++) if (L[i].kisi == kisi && an - L[i].t < Ara) return false; _bil = an; return true; }
        public void Temizle() { L.Clear(); _son.Clear(); _bil = -9e9; }
        /// <summary>Işın bu kişinin üstünden geçiyor mu (eşik uzaklıkla açılır).</summary>
        public static bool Ustunde(UnityEngine.Vector3 konum, int durus, UnityEngine.Vector3 o, UnityEngine.Vector3 d, double enCok, out double t) { double s = IsabetHesabi.Yakinlik(konum, durus, o, d, out t); return t >= 2 && t <= enCok && s < .42 + t * .004; }
        /// <summary>Nişan yardımı: nişangâh görünen düşmanın üstündeyken bakış yavaşlar (web/isabet.js yavaslat).</summary>
        public static bool Yavasla(UnityEngine.Vector3 konum, int durus, UnityEngine.Vector3 o, UnityEngine.Vector3 d) { double s = IsabetHesabi.Yakinlik(konum, durus, o, d, out var t); return t >= 2 && t <= 130 && s < .38 + t * .004; }
    }
}
