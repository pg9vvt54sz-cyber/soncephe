using System;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Savaş hesaplarının (tohumsuz) rastgele kaynağı; sınamada değiştirilir.</summary>
    public static class Zar
    {
        static readonly Random s_R = new Random();
        public static Func<double> Kaynak = s_R.NextDouble;
        public static double Al() => Kaynak();
        public static double Arasi(double a, double b) => a + Kaynak() * (b - a);
    }

    /// <summary>
    /// Silah tepmesi (web/tepme56.js). Her atış bakışı yukarı ve yana iter; oyuncu ekranı aşağı çekerek karşılar, ateş kesilince kalan kısım yumuşakça iner.
    /// Mermi her zaman nişangâhın gösterdiği yere gider. Açılar radyan ve web yönündedir (yaw sola artar, pitch yukarı artar).
    /// </summary>
    public sealed class TepmeMotoru
    {
        double _bp, _by, _yk, _rv, _faz, _son = double.NaN; int _n;
        /// <summary>Son atıştan beri geçen süre.</summary>
        public double T { get; private set; } = 9;
        /// <summary>Ekran yatması (rad) ve 3. şahıs kamerasının geri itilmesi (m).</summary>
        public double Roll { get; private set; }
        public double Geri { get; private set; }
        /// <summary>Atışta görüntünün yukarı sekmesi (rad): sonraki mermiden önce söner, merminin gittiği yeri değiştirmez.</summary>
        public double Sekme { get; private set; }
        double _sv;
        /// <summary>Geri inecek dikey tepme (web player.kick).</summary>
        public double Kick;

        public void Sifirla() { _bp = _by = _yk = _rv = _sv = Roll = Geri = Sekme = 0; _n = 0; T = 9; _son = double.NaN; }

        /// <param name="ek">Kabza, kompansatör ve dipçik çarpanı.</param>
        public void Atis(in SilahTepme t, double ek, bool nisan, double zoom, int durus, bool arac)
        {
            if (T > .4) { _n = 0; _faz = Zar.Al() * 6.28; }
            int n = _n++; double g = SilahDegeri.Tam(t.geri);
            double dik = n == 0 ? SilahDegeri.Tam(t.ilk) : n < 6 ? .92 + n * .05 : n < 12 ? 1.12 : 1.04, yan = n < 4 ? .45 : n < 10 ? 1 : 1.35;
            double c = ek * (nisan ? 1.2 / (1 + Math.Max(0, zoom - 1) * .055) : 1.24) * (durus == 2 ? .55 : durus == 1 ? .78 : 1) * (arac ? 1.25 : 1) * Math.PI / 180;
            _bp += SilahDegeri.Tam(t.dikey) * dik * c * (.93 + Zar.Al() * .14);
            _by -= (SilahDegeri.Tam(t.yatay) * yan * (Math.Sin(n * .62 + _faz) * .75 + (Zar.Al() - .5) * .9) + SilahDegeri.Tam(t.surukle) * yan * .5) * c;
            _rv += (Zar.Al() < .5 ? -1 : 1) * Math.Min(.34, .13 * g) * (nisan ? .55 : 1);
            Geri = Math.Min(.16, Geri + .035 * g); T = 0; _sv += Math.Min(1.7, .62 * g) * (durus == 2 ? .6 : 1) / (nisan ? 1 + Math.Max(0, zoom - 1) * .4 : 1);
        }

        /// <summary>Her karede, bakış girdisinden sonra. basili: seri ateş sürüyor.</summary>
        public void Kare(double dt, ref double yaw, ref double pitch, bool basili)
        {
            T += dt;
            if (!double.IsNaN(_son) && Kick > 0) { double d = pitch - _son; if (d < 0) Kick = Math.Max(0, Kick + d); }
            if (_bp != 0 || _by != 0)
            {
                double k = 1 - Math.Exp(-dt * 24), a = _bp * k, b = _by * k, e = pitch;
                pitch = Math.Min(1, e + a); Kick += pitch - e; yaw += b; _yk += b; _bp -= a; _by -= b;
                if (_bp < 1e-5) _bp = 0; if (Math.Abs(_by) < 1e-5) _by = 0;
            }
            if (!basili && T > .07)
            {
                double k = 1 - Math.Exp(-dt * 6);
                if (Kick > 0) { double r = Math.Min(Kick, Kick * k + dt * .01); pitch -= r; Kick -= r; }
                if (_yk != 0) { double r = _yk * k; yaw -= r * .5; _yk -= r; if (Math.Abs(_yk) < 1e-5) _yk = 0; }
            }
            _son = pitch;
            if (Roll != 0 || _rv != 0)
            {
                double n = Math.Min(4, Math.Ceiling(dt / .012)), d = dt / Math.Max(1, n);
                for (int i = 0; i < n; i++) { _rv += (-Roll * 460 - _rv * 27) * d; Roll += _rv * d; }
                if (Math.Abs(Roll) < 1e-5 && Math.Abs(_rv) < 1e-3) Roll = _rv = 0;
            }
            if (Sekme != 0 || _sv != 0)
            {
                double n = Math.Min(6, Math.Ceiling(dt / .008)), d = dt / Math.Max(1, n);
                for (int i = 0; i < n; i++) { _sv += (-Sekme * 1450 - _sv * 58) * d; Sekme += _sv * d; }
                if (Math.Abs(Sekme) < 1e-5 && Math.Abs(_sv) < 1e-3) Sekme = _sv = 0;
            }
            Geri *= Math.Exp(-dt * 14); if (Geri < .001) Geri = 0;
        }
    }
}
