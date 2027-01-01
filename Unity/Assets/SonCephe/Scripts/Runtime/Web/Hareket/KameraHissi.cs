using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Kameranın gövdeyi hissettirmesi: inişte çöküp kalkar, vurulunca geldiği yana irkilir, koşu başlarken geride kalır, dururken yetişir. Yalnız görüntüdür: bakış yönünü ve merminin gideceği yönü değiştirmez.
    /// Yaylar sabit küçük adımla ilerler, kare hızından etkilenmez.
    /// </summary>
    public sealed class KameraHissi
    {
        struct Yay { public double x, v; public void Kare(double dt, double k, double c) { v += (-x * k - v * c) * dt; x += v * dt; } public void Dur() { if (Math.Abs(x) < 1e-5 && Math.Abs(v) < 1e-3) x = v = 0; } }
        Yay _cok, _it, _yat; double _geri, _vy; bool _yer = true, _sol;
        /// <summary>Kameranın inmesi (m, ≤0), yatması (rad, + sola) ve geride kalışı (m; eksi: öne gelir). Bakış ekseni oynamaz: nişangâh hep merminin gittiği yeri gösterir.</summary>
        public double Y => _cok.x; public double Yatis => _yat.x; public double Geri => _geri + _it.x;
        public const double GeriEn = .24, OnEn = .12, CokEn = .17;

        public void Sifirla() { _cok = _it = _yat = default; _geri = 0; _vy = 0; _yer = true; }

        /// <summary>yon: merminin geldiği yön, bakışa göre (rad; 0 ön, + sağ); NaN: bilinmiyor.</summary>
        public void Vuruldu(double hasar, double yon)
        {
            double g = Math.Min(1, .35 + hasar / 60); double s = double.IsNaN(yon) ? 0 : Math.Sin(yon), c = double.IsNaN(yon) ? 1 : Math.Cos(yon);
            _it.v += 2.6 * g * c; if (Math.Abs(s) < .35) s = (_sol = !_sol) ? .5 : -.5; _yat.v += .75 * g * s; // önden vurulunca kamera geriye itilir, sağdan vurulunca sola yatar
        }

        /// <summary>ileri: bakılan yöne hız (m/sn) · yerde, vy: dikey hareket · izle: üçüncü şahıs, nişan yok.</summary>
        public void Kare(double dt, double ileri, bool yerde, double vy, bool izle)
        {
            if (yerde && !_yer && _vy < -1.5) _cok.v -= Math.Min(2.9, .30 * -_vy); _yer = yerde; if (!yerde) _vy = vy;
            double h = izle ? ileri > 0 ? GeriEn * Math.Min(1, ileri / 7) : OnEn * Math.Max(-1, ileri / 5.7) : 0; _geri += (h - _geri) * HM.Pay(dt, izle ? 4.5 : 14); if (h == 0 && Math.Abs(_geri) < .001) _geri = 0;
            int n = (int)Math.Min(12, Math.Ceiling(dt / .006)); double d = dt / Math.Max(1, n);
            for (int i = 0; i < n; i++) { _cok.Kare(d, 190, 21); _it.Kare(d, 420, 30); _yat.Kare(d, 420, 30); if (_cok.x < -CokEn) { _cok.x = -CokEn; if (_cok.v < 0) _cok.v = 0; } }
            _cok.Dur(); _it.Dur(); _yat.Dur();
        }
    }
}
