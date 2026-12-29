using System;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Telefon seçilen hıza uzun süre yetişemiyorsa kareler eşit aralıkla yarı hızda çizilir (60 → 30, 120 → 60): 20-45 arasında zıplayan kare hızından
    /// hem daha akıcı görünür hem telefonu soğutur. Rahatlayınca seçilen hız yeniden denenir, tutmazsa sonraki deneme iki kat geç yapılır.
    /// Web karşılığı kalite.js Tempo; aynı girdide aynı sonucu verir (mantik/PerformansTesti.cs). Kayıtlı ayara dokunmaz.
    /// </summary>
    public sealed class Tempo
    {
        double _t, _isT, _kotu, _rahat, _yas; int _n, _zor;
        bool _denendi, _keskin = true;

        /// <summary>1 tam hız, 2 yarı hız.</summary>
        public int Bolen { get; private set; } = 1;
        public double Bekle { get; private set; } = 18;
        public double SonFps { get; private set; }
        /// <summary>1 tam hız; 2 yarı hız, keskin görüntü; 3 yarı hıza da yetişemiyor.</summary>
        public int Hal => Bolen == 1 ? 1 : _keskin ? 2 : 3;

        public void Sifirla() { Bolen = 1; _t = _isT = _kotu = _rahat = _yas = 0; _n = _zor = 0; Bekle = 18; _denendi = false; SonFps = 0; _keskin = true; }
        /// <summary>Son maç yarı hızda bittiyse yeni maç öyle başlar.</summary>
        public void Hazirla(bool yari) { Sifirla(); if (yari) Bolen = 2; }

        /// <param name="dt">İki kare arası (sn).</param>
        /// <param name="hedef">Seçilen kare hızı.</param>
        /// <param name="isMs">Karenin işlemci süresi (ms).</param>
        /// <param name="isi">Isınma kademesi (0 yok).</param>
        /// <param name="sonda">Geçici kalite basamaklarında kazanılacak bir şey kalmadı.</param>
        public int Kare(double dt, double hedef, double isMs, int isi, bool sonda)
        {
            if (!(dt > 0) || dt > 1) { _t = _isT = 0; _n = 0; return Bolen; }
            if (hedef < 55) { if (Bolen != 1) Sifirla(); return 1; }
            _t += dt; _n++; _isT += isMs;
            if (_t < 2) return Bolen;
            double sn = _t, fps = _n / sn, ort = _isT / _n;
            _t = _isT = 0; _n = 0; _yas += sn; SonFps = fps;
            if (Bolen == 1)
            {
                if (fps < hedef * (isi > 0 ? .85 : .7)) { if (sonda || isi > 0) _kotu += sn; } else _kotu = Math.Max(0, _kotu - sn);
                if (_denendi && _yas > 60) { _denendi = false; Bekle = 18; }
                if (_kotu >= (_denendi ? 5 : 10))
                {
                    Bolen = 2; _keskin = isi == 0 && fps >= hedef * .6;
                    if (_denendi) Bekle = Math.Min(320, Bekle * 2);
                    _kotu = _rahat = _yas = 0; _denendi = false;
                }
            }
            else
            {
                double y = hedef / 2;
                if (_keskin) { _zor = fps < y * .88 ? _zor + 1 : 0; if (isi > 0 || _zor > 2) _keskin = false; }
                if (isi == 0 && fps > y * .93 && ort < 740 / hedef) _rahat += sn; else _rahat = Math.Max(0, _rahat - sn);
                if (_rahat >= Bekle) { Bolen = 1; _keskin = true; _zor = 0; _denendi = true; _kotu = _rahat = _yas = 0; }
            }
            return Bolen;
        }

        /// <summary>
        /// Lobide kare hızı (kalite.js lobiHizi): dokunulmuyorsa 30, garajda duran görüntüde 15, üstünü sayfa kaplıyorsa 4. Pil ve ısınma için.
        /// </summary>
        public static int LobiHizi(int cap, double bosSn, bool ortulu, bool duran) =>
            duran && bosSn > 2.5 ? Math.Min(cap, 15) : ortulu ? (bosSn > .6 ? 4 : Math.Min(cap, 30)) : bosSn > 2.5 ? Math.Min(cap, 30) : cap;
    }
}
