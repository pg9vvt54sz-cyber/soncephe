using System;

namespace SonCephe.Web.Savas
{
    /// <summary>Vurulunca ya da yakına bomba düşünce gözün bulanıklaşması (web/bulanik133.js). Yalnız sayı üretir; görüntüyü BulaniklikGorunum çizer.</summary>
    public sealed class BulaniklikMotoru
    {
        public bool Telefon = true;
        /// <summary>0–1 anlık bulanıklık (1 = en yüksek şiddet), kararan kenar 0–0,85, büyütme.</summary>
        public double Bulanik { get; private set; } public double Perde { get; private set; } public double Buyutme { get; private set; } = 1;
        double _t = 1e9, _s, _g, _px, _son = -1e9, _an; bool _suz;
        /// <summary>Bu karede iş var mı.</summary>
        public bool Suruyor => _t < _s * (Telefon ? 1.6 : 1);
        double Kalan { get { double k = _s - _t; return k > 0 ? _g * Math.Min(1, k / (.5 + _g * 1.6)) : 0; } }
        /// <summary>g: 0–1 şiddet. Süren bulanıklıktan zayıfı onu kesmez. Telefonda yalnız belirgin isabette, en çok 6 sn'de bir ve en az 40 karede bulanıklaşır; arada yalnız kenarlar kararır.</summary>
        public bool Vur(double g, double kareHizi)
        {
            if (!(g > .04)) return false; double k = Kalan; g = Math.Min(1, Math.Max(g, k + g * .35)); if (g < k + .03) return false;
            _g = g; _t = 0; _suz = !Telefon || (g >= .3 && _an - _son > 6 && (kareHizi <= 0 || kareHizi >= 40)); if (_suz) _son = _an; _s = Telefon ? .35 + g * .3 : .5 + g * 1.6; _px = Telefon ? 1.5 + g * 3.5 : 1.5 + g * 6.5; return true;
        }
        public bool Patlama(double uzaklik, double kareHizi) => uzaklik < 22 && Vur(Math.Pow(1 - uzaklik / 22, .8), kareHizi);
        public bool Isabet(double gidenCan, double kareHizi) => Vur(Math.Min(1, .16 + gidenCan / 75), kareHizi);
        public void Sil() { _t = 1e9; Bulanik = Perde = 0; Buyutme = 1; }
        static readonly double[] _k = { 0, .07, .4, .52, 1 }, _p = { .55, 1, .5, .62, 0 }, _b = { 1.01, 1.03, 1.018, 1.022, 1 };
        /// <summary>Bulanıklığın yarıçapı, 420 satırlık ekranda nokta.</summary>
        public double Yaricap => Bulanik * _px;
        public void Kare(double dt)
        {
            _an += dt; if (_t > 1e8) return; _t += dt; if (!Suruyor) { Sil(); return; }
            double k = _t / _s; if (!_suz || k >= 1) { Bulanik = 0; Buyutme = 1; }
            else { k = Yumusak(k); int i = 0; while (i < 3 && k > _k[i + 1]) i++; double u = (k - _k[i]) / (_k[i + 1] - _k[i]); Bulanik = _p[i] + (_p[i + 1] - _p[i]) * u; Buyutme = _b[i] + (_b[i + 1] - _b[i]) * u; }
            double q = _t / (_s * (Telefon ? 1.6 : 1)), en = .25 + _g * .6; Perde = q >= 1 ? 0 : q < .08 ? en * q / .08 : en * (1 - (q - .08) / .92);
        }
        /// <summary>CSS ease-out: cubic-bezier(0, 0, .58, 1).</summary>
        static double Yumusak(double x) { double a = 0, b = 1; for (int i = 0; i < 18; i++) { double m = (a + b) * .5, v = 3 * (1 - m) * m * m * .58 + m * m * m; if (v < x) a = m; else b = m; } double t = (a + b) * .5; return 3 * (1 - t) * t * t + t * t * t; }
    }
}
