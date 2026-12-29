using System;

namespace SonCephe.Web.Performans
{
    /// <summary>Kareye bölünmüş iş. Adim her çağrıda küçük bir parça yapar; true: bitti.</summary>
    public interface IKareIsi { bool Adim(); }

    /// <summary>Aralıklı güncellenen sistem. Tik saniyede istenen sayıda, geçen süreyle çağrılır.</summary>
    public interface ITik { void Tik(float dt); }

    public enum IsOnceligi { Yuksek = 0, Normal = 1, Bos = 2 }

    /// <summary>
    /// Kare bütçeli iş kuyruğu ve aralıklı çağrı listesi (saf; saat dışarıdan). Kare başına bellek ayırmaz.
    /// Her karede en az bir iş adımı çalışır (açlık olmaz), bütçe dolunca kalan sonraki kareye kalır. Hata veren iş kuyruktan düşer, öbürleri sürer.
    /// </summary>
    public sealed class KareKuyrugu
    {
        sealed class Halka
        {
            IKareIsi[] _d = new IKareIsi[16]; int _bas;
            public int Sayi { get; private set; }
            public void Ekle(IKareIsi x)
            {
                if (Sayi == _d.Length) { var y = new IKareIsi[_d.Length * 2]; for (int i = 0; i < Sayi; i++) y[i] = _d[(_bas + i) % _d.Length]; _d = y; _bas = 0; }
                _d[(_bas + Sayi++) % _d.Length] = x;
            }
            public IKareIsi Bas => _d[_bas];
            public void Dus() { _d[_bas] = null; _bas = (_bas + 1) % _d.Length; Sayi--; }
            public void Temizle() { while (Sayi > 0) Dus(); }
        }

        struct Kayit { public ITik t; public float ara, son; }

        readonly Halka[] _k = { new Halka(), new Halka(), new Halka() };
        Kayit[] _tik = new Kayit[32]; int _tikN;
        float _saat, _faz;
        readonly Func<double> _ms;
        readonly Action<Exception> _hata;

        /// <param name="saatMs">Artan saat (ms).</param>
        public KareKuyrugu(Func<double> saatMs, Action<Exception> hata) { _ms = saatMs; _hata = hata; }

        public int Bekleyen => _k[0].Sayi + _k[1].Sayi + _k[2].Sayi;
        public int TikSayisi => _tikN;

        public void Ekle(IKareIsi x, IsOnceligi o = IsOnceligi.Normal) { if (x != null) _k[(int)o].Ekle(x); }
        public void Bosalt() { foreach (var h in _k) h.Temizle(); }

        /// <summary>Bütçe kadar iş adımı çalıştırır. bos: kare rahat (Bos öncelikli işler de çalışabilir). Çalışan adım sayısını döner.</summary>
        public int Calistir(double butceMs, bool bos)
        {
            double t0 = _ms(); int n = 0;
            for (int o = 0; o < 3; o++)
            {
                if (o == 2 && !bos) break;
                var h = _k[o];
                while (h.Sayi > 0)
                {
                    if (n > 0 && _ms() - t0 >= butceMs) return n;
                    bool bitti;
                    try { bitti = h.Bas.Adim(); } catch (Exception e) { bitti = true; _hata(e); }
                    n++;
                    if (bitti && h.Sayi > 0) h.Dus();
                }
            }
            return n;
        }

        /// <summary>Saniyede hz kez çağrılacak sistemi kaydeder. Aynı sıklıktakiler farklı karelere dağılır.</summary>
        public void TikEkle(ITik t, float hz)
        {
            for (int i = 0; i < _tikN; i++) if (ReferenceEquals(_tik[i].t, t)) { _tik[i].ara = 1f / Math.Max(0.05f, hz); return; }
            if (_tikN == _tik.Length) Array.Resize(ref _tik, _tikN * 2);
            float ara = 1f / Math.Max(0.05f, hz);
            _faz = (_faz + 0.618034f) % 1f;
            _tik[_tikN++] = new Kayit { t = t, ara = ara, son = _saat - ara * _faz };
        }

        public void TikCikar(ITik t)
        {
            for (int i = 0; i < _tikN; i++) if (ReferenceEquals(_tik[i].t, t)) { _tik[i].t = null; return; }   // dizi, sıradaki TikKare'de sıkışır: Tik içinden çıkarmak güvenlidir
        }

        /// <summary>Her karede bir kez: süresi gelenleri çağırır.</summary>
        public void TikKare(float dt)
        {
            _saat += dt; int y = 0, n = _tikN;
            for (int i = 0; i < n; i++)
            {
                if (_tik[i].t == null) continue;
                float g = _saat - _tik[i].son;
                if (g >= _tik[i].ara) { _tik[i].son = _saat; try { _tik[i].t.Tik(g); } catch (Exception e) { _hata(e); } }
                if (_tik[i].t == null) continue;   // Tik içinde kendini çıkardı
                if (y != i) _tik[y] = _tik[i];
                y++;
            }
            for (int i = n; i < _tikN; i++) _tik[y++] = _tik[i];   // Tik sırasında eklenenler
            for (int i = y; i < _tikN; i++) _tik[i] = default;
            _tikN = y;
        }
    }
}
