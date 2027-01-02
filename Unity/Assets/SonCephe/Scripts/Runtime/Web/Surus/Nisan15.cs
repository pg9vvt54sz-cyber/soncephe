using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Kurulu silahların ortak nişan dürbünü (web/nisan15.js): gemi topu, sahra topu, siper havanı gözcüsü, tünel roketatarı ve kaptan köşkü dürbünü.
    /// Büyütme 1x / 3x / 6x düğmesiyle, iki parmakla ya da fare tekeriyle değişir (arası da olur, en çok 8x). Motordan bağımsızdır; camı DurbunEkrani çizer.
    /// </summary>
    public sealed class Nisan15
    {
        const double D2 = Math.PI / 180; static readonly double Tan = Math.Tan(27.5 * D2); static readonly double[] Basa = { 1, 3, 6 }; public const double En = 8;
        /// <summary>Silahın dürbünü var (düğme görünür); kamera şu an dürbünde.</summary>
        public bool Var { get; private set; } public bool Acik { get; private set; }
        /// <summary>Şu anki ve istenen büyütme.</summary>
        public double b = 3, hb = 3, en = En; bool _kis, _iz; double _izA, _izB;
        // camın çizeceği: gerçek yön ve kamera yükselişi (web radyanı), namlu yükselişi, mesafe tablosu
        public double yon, cp; public double? e; public double[][] tab; /// <summary>Çizilecek değerler bu karede yazıldı.</summary>
        public bool cizim; public event Action Degisti;

        /// <summary>Boş yerdeki iki parmağın arası (px); yoksa eksi. Dokunma kolu bağlar.</summary>
        public Func<double> parmak;
        void Bildir() { var d = Degisti; if (d != null) d(); }
        /// <summary>Silah kullanılmaya başlarken: ilk büyütme ve en büyüğü.</summary>
        public void Ac(double ilk = 3, double enCok = En) { Var = true; en = enCok; b = hb = ilk; _kis = _iz = false; cizim = false; Bildir(); }
        public void Kapat() { if (!Var) return; Var = false; Cam(false); _kis = _iz = false; Bildir(); }
        public void Cam(bool v) { if (Acik == v) return; Acik = v; cizim = false; Bildir(); }
        public void Sonraki() { double y = 1; for (int i = 0; i < Basa.Length; i++) if (Basa[i] > hb + .05 && Basa[i] <= en) { y = Basa[i]; break; } hb = y; Bildir(); }
        /// <summary>Fare tekeri: ileri (artı) yaklaştırır.</summary>
        public void Teker(double y) { if (!Var || y == 0) return; hb = HM.Kis(hb * Math.Exp(Math.Sign(y) * .22), 1, en); Bildir(); }
        /// <summary>İki parmağın arası (px); iki parmak yoksa eksi. Bu sırada nişan dönmez.</summary>
        public void IkiParmak(double a)
        {
            if (!Var || a < 0) { _iz = _kis = false; return; } if (!_iz) { _iz = true; _izA = a; _izB = hb; return; } if (!_kis && Math.Abs(a - _izA) <= 14) return; _kis = true; double y = HM.Kis(_izB * a / Math.Max(20, _izA), 1, en); if (y != hb) { hb = y; Bildir(); }
        }
        /// <summary>Düğmedeki yazı.</summary>
        public string Yazi { get { if (_yz == null || _yzB != hb) { _yzB = hb; _yz = Yaziya(hb); } return _yz; } } string _yz; double _yzB;
        static string Yaziya(double hb) => (hb >= 9.95 || Math.Abs(hb - HM.Yuvarla(hb)) < .06 ? ((int)HM.Yuvarla(hb)).ToString() : hb.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')) + "x";
        /// <summary>Büyütme istenene yaklaşır; görüş açısını (derece) döndürür.</summary>
        public double Kare(double dt) { if (parmak != null) IkiParmak(parmak()); b += (hb - b) * (1 - Math.Exp(-dt * 12)); if (Math.Abs(b - hb) < .004) b = hb; return Fov; }
        public double Fov => 2 * Math.Atan(Tan / b) / D2;
        /// <summary>Yaklaştıkça nişan yavaşlar.</summary>
        public double Duy => _kis ? 0 : Math.Pow(b, -.72);
        /// <summary>Kameranın yükselişi: namluyla aynı; dik atışta düşeceği yer görüşten çıkmaz. e namlu, a düşüş yerinin açısı.</summary>
        public double Egim(double e, double a) { double f = Fov * D2; return Math.Max(Math.Min(e, a + f * .245), a - f * .318); }
        public void Ciz(double yon, double cp, double? e, double[][] tab) { this.yon = yon; this.cp = cp; this.e = e; this.tab = tab; cizim = true; }
        /// <summary>Açı taksimatı: küçük çizgi (derece), kaçta bir orta, kaç ortada bir yazı.</summary>
        public static void Adim(double f, out double kucuk, out int orta, out int yazi) { if (f > 40) { kucuk = 5; orta = 2; yazi = 2; } else if (f > 14) { kucuk = 1; orta = 5; yazi = 2; } else { kucuk = .5; orta = 2; yazi = 2; } }

        /// <summary>Düz zeminde mesafe → yükseliş (alçak yörünge): [mesafe m, yükseliş rad]. y0: namlunun yerden yüksekliği.</summary>
        public static double[][] MesafeTablosu(double v, double g, double enCok, double adim = 50, double y0 = 0)
        {
            var L = new List<double[]>(); for (double m = 100; m <= enCok; m += adim)
            {
                double Y(double e) { double c = Math.Cos(e), t = m / (v * c); return y0 + Math.Sin(e) * v * t - g * t * t / 2; } double a = -.1, k = .76; if (Y(k) < 0) break; for (int i = 0; i < 22; i++) { double o = (a + k) / 2; if (Y(o) < 0) a = o; else k = o; } L.Add(new[] { m, (a + k) / 2 });
            }
            return L.ToArray();
        }
    }
}
