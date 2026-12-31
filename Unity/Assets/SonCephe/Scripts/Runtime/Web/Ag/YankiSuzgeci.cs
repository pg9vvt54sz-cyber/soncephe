using System;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Mikrofona hoparlörden giren oyun ve arkadaş seslerini siler (16 kHz, tek kanal). Çalınan son karışım başvurudur: 0,5 saniyelik uyarlanan süzgeç yankıyı öğrenip çıkarır,
    /// kalanını bölge bölge kısar; yalnız hoparlör konuşuyorsa parça tamamen susar. Unity'ye bağlı değildir, mantık sınaması YankiTesti.
    /// </summary>
    public sealed class YankiSuzgeci
    {
        public const int B = 128; const int N = 2 * B, K = B + 1, M = 64; const float Olcek = 32768f, On = .9f;
        readonly float[] _Xr = new float[M * K], _Xi = new float[M * K], _Wr = new float[M * K], _Wi = new float[M * K], _Fr = new float[M * K], _Fi = new float[M * K];
        readonly float[] _x = new float[N], _guc = new float[K], _g1 = new float[K], _Eh = new float[K], _Yh = new float[K], _pay = new float[M], _re = new float[N], _im = new float[N], _yb = new float[B], _yf = new float[B], _e = new float[B], _d = new float[B], _Er = new float[K], _Ei = new float[K], _Y2 = new float[K];
        readonly float[] _eP = new float[N], _yP = new float[N], _ust = new float[B], _pen = new float[N], _S = new float[K], _R = new float[K], _G = new float[K];
        static readonly float[] Cos = new float[B], Sin = new float[B]; static readonly int[] Ters = new int[N];
        int _bas, _sira; float _onX, _onD, _sonE, _Pey = 1f, _Pyy = 1f, _toplam, _d1, _d2, _v1, _v2, _kapi = 1f; bool _ogrendi, _eski; int _bozuk, _uzakN, _uzakK, _ogrN, _sessiz; float _payY, _payD; readonly float[] _h = new float[K], _xO = new float[K], _yO = new float[K], _xK = new float[K];
        /// <summary>Süzgeç yankı yolunu öğrendi mi · son parçada hoparlör sesi var mıydı.</summary>
        public bool Ogrendi => _ogrendi; public bool Uzak { get; private set; }

        static YankiSuzgeci()
        {
            for (int i = 0; i < B; i++) { Cos[i] = (float)Math.Cos(2 * Math.PI * i / N); Sin[i] = (float)Math.Sin(2 * Math.PI * i / N); }
            for (int i = 0, b = 0; i < N; i++) { Ters[i] = b; int m = N >> 1; while (m > 0 && (b & m) != 0) { b ^= m; m >>= 1; } b |= m; }
        }
        public YankiSuzgeci() { for (int i = 0; i < N; i++) _pen[i] = (float)Math.Sin(Math.PI * (i + .5) / N); Sifirla(); }
        public void Sifirla()
        {
            foreach (var a in new[] { _Xr, _Xi, _Wr, _Wi, _Fr, _Fi, _x, _Eh, _Yh, _eP, _yP, _ust, _S, _R }) Array.Clear(a, 0, a.Length);
            for (int k = 0; k < K; k++) { _guc[k] = 1f; _g1[k] = 1f; _G[k] = 1f; }
            float c = (float)Math.Exp(-2.4 / M), t = 0; _pay[0] = .7f; for (int j = 0; j < M; j++) { if (j > 0) _pay[j] = _pay[j - 1] * c; t += _pay[j]; } for (int j = 0; j < M; j++) _pay[j] *= .8f / t;
            _bas = _sira = _bozuk = _uzakN = _uzakK = _ogrN = _sessiz = 0; _payY = _payD = 0; Array.Clear(_xK, 0, K); Array.Clear(_xO, 0, K); Array.Clear(_yO, 0, K); _onX = _onD = _sonE = _toplam = _d1 = _d2 = _v1 = _v2 = 0; _Pey = _Pyy = 1; _kapi = 1; _ogrendi = false; Uzak = false;
        }

        // yerinde FFT; ters: bölmesiz
        static void Fft(float[] r, float[] m, bool ters)
        {
            for (int i = 0; i < N; i++) { int j = Ters[i]; if (j > i) { float t = r[i]; r[i] = r[j]; r[j] = t; t = m[i]; m[i] = m[j]; m[j] = t; } }
            for (int L = 2; L <= N; L <<= 1)
            {
                int y = L >> 1, a = N / L; for (int j = 0; j < y; j++)
                {
                    float c = Cos[j * a], s = ters ? Sin[j * a] : -Sin[j * a];
                    for (int i = j; i < N; i += L) { int q = i + y; float tr = r[q] * c - m[q] * s, ti = r[q] * s + m[q] * c; r[q] = r[i] - tr; m[q] = m[i] - ti; r[i] += tr; m[i] += ti; }
                }
            }
        }
        void Geri(float[] cik) // yarım tayf (_re,_im) → son B örnek
        {
            for (int k = 1; k < B; k++) { _re[N - k] = _re[k]; _im[N - k] = -_im[k]; } _im[0] = _im[B] = 0f; Fft(_re, _im, true); const float o = 1f / N; for (int i = 0; i < B; i++) cik[i] = _re[B + i] * o;
        }
        void Yanki(float[] wr, float[] wi)
        {
            Array.Clear(_re, 0, N); Array.Clear(_im, 0, N);
            for (int j = 0; j < M; j++) { int w = j * K, x = (_bas + j) % M * K; for (int k = 0; k < K; k++) { float a = wr[w + k], b = wi[w + k], c = _Xr[x + k], d = _Xi[x + k]; _re[k] += a * c - b * d; _im[k] += a * d + b * c; } }
        }

        /// <summary>uzak: hoparlöre giden B örnek; mik: mikrofonun B örneği, yerinde temizlenir (çıkış B örnek gecikir).</summary>
        public void Isle(float[] uzak, int ub, float[] mik, int mb)
        {
            float Sxx = 0, Sdd = 0; for (int i = 0; i < B; i++) { float u = uzak[ub + i] * Olcek, m = mik[mb + i] * Olcek; _x[i] = _x[B + i]; _x[B + i] = u - On * _onX; _onX = u; _d[i] = m - On * _onD; _onD = m; Sxx += _x[B + i] * _x[B + i]; Sdd += _d[i] * _d[i]; }
            Uzak = Sxx > B * 60f; if (Uzak) { _uzakN++; _uzakK = 60; _sessiz = 0; if (_ogrendi) _ogrN++; } else { if (_uzakK > 0) _uzakK--; _sessiz++; } _bas = (_bas + M - 1) % M; Array.Copy(_x, _re, N); Array.Clear(_im, 0, N); Fft(_re, _im, false); Array.Copy(_re, 0, _Xr, _bas * K, K); Array.Copy(_im, 0, _Xi, _bas * K, K);
            // geçen parçanın hatasıyla uyarlama
            if (_sessiz > 90) { Array.Clear(_yf, 0, B); Array.Clear(_Y2, 0, K); _ogr = false; Kalan(mik, mb, .1f); return; } // hoparlör 0,7 sn'dir sessiz: hesap yapılmaz
            if (Sxx > 0 && _ogr) for (int j = 0; j < M; j++)
            {
                int w = j * K, x = (_bas + j + 1) % M * K; if (j == M - 1) break; float p = _pay[j]; for (int k = 0; k < K; k++) { float g = p * _g1[k], c = _Xr[x + k], d = _Xi[x + k]; _Wr[w + k] += g * (c * _Er[k] + d * _Ei[k]); _Wi[w + k] += g * (c * _Ei[k] - d * _Er[k]); }
            }
            // döngüsel sarma: her parçada sırayla birkaç dilimin ikinci yarısı sıfırlanır
            for (int q = 0; q < 3; q++) { int j = q == 0 ? 0 : 1 + (_sira = (_sira + 1) % (M - 1)); Kisitla(j * K); }
            Yanki(_Fr, _Fi); Geri(_yf); Yanki(_Wr, _Wi); for (int k = 0; k < K; k++) _Y2[k] = _re[k] * _re[k] + _im[k] * _im[k]; Geri(_yb);
            float Sff = 0, See = 0, Dbf = 10; for (int i = 0; i < B; i++) { float f = _d[i] - _yf[i], b = _d[i] - _yb[i], c = _yf[i] - _yb[i]; Sff += f * f; See += b * b; Dbf += c * c; }
            float T(float v) => v * Math.Abs(v); float s = Sff - See; _d1 = .6f * _d1 + .4f * s; _d2 = .85f * _d2 + .15f * s; _v1 = .36f * _v1 + .16f * Sff * Dbf; _v2 = .7225f * _v2 + .0225f * Sff * Dbf;
            if (T(s) > Sff * Dbf || T(_d1) > .5f * _v1 || T(_d2) > .25f * _v2)
            {   // öğrenen süzgeç daha iyi: çıkışa geçer
                _d1 = _d2 = _v1 = _v2 = 0; Array.Copy(_Wr, _Fr, _Wr.Length); Array.Copy(_Wi, _Fi, _Wi.Length); for (int i = 0; i < B; i++) { float a = (i + 1f) / B; _yf[i] += (_yb[i] - _yf[i]) * a; }
            }
            else if (-T(s) > 4 * Sff * Dbf || -T(_d1) > 4 * _v1 || -T(_d2) > 4 * _v2)
            {   // bozuldu (iki kişi birden konuştu): çıkıştakinden sürer
                _d1 = _d2 = _v1 = _v2 = 0; Array.Copy(_Fr, _Wr, _Wr.Length); Array.Copy(_Fi, _Wi, _Wi.Length); Array.Copy(_yf, _yb, B); See = Sff;
            }
            float Syy = 0, Sey = 0, Sf = 0; for (int i = 0; i < B; i++) { _e[i] = _d[i] - _yb[i]; Syy += _yb[i] * _yb[i]; Sey += _e[i] * _yb[i]; float f = _d[i] - _yf[i]; Sf += f * f; }
            if (Sf > 4f * Sdd + B * 400f) { if (++_bozuk > 25) { Sifirla(); return; } } else _bozuk = 0;
            // hatanın tayfı ve öğrenme hızı
            for (int i = 0; i < B; i++) { _re[i] = 0f; _re[B + i] = _e[i]; } Array.Clear(_im, 0, N); Fft(_re, _im, false); Array.Copy(_re, _Er, K); Array.Copy(_im, _Ei, K);
            float ss = .35f / M, Pey = 1, Pyy = 1; for (int k = 0; k < K; k++) { int x = _bas * K + k; _guc[k] = (1 - ss) * _guc[k] + 1 + ss * (_Xr[x] * _Xr[x] + _Xi[x] * _Xi[x]); float r = _Er[k] * _Er[k] + _Ei[k] * _Ei[k], a = r - _Eh[k], b = _Y2[k] - _Yh[k]; Pey += a * b * 1e-6f; Pyy += b * b * 1e-6f; _Eh[k] += .008f * a; _Yh[k] += .008f * b; }
            Pyy = (float)Math.Sqrt(Pyy); Pey /= Pyy; float al = Math.Min(.016f * Syy, .004f * See) / Math.Max(See, 1f); _Pey += al * (Pey - _Pey); _Pyy += al * (Pyy - _Pyy); if (_Pyy < 1) _Pyy = 1; _Pey = Math.Max(.005f * _Pyy, Math.Min(_Pyy, _Pey)); float sizma = _Pey / _Pyy;
            float RER = (.0001f * Sxx + 3f * sizma * Syy) / Math.Max(See, 1f); RER = Math.Min(.5f, Math.Max(RER, Sey * Sey / (1 + See * Syy))); if (!_ogrendi && _toplam > M && sizma * Syy > .03f * Syy) _ogrendi = true; _ogr = true;
            if (_ogrendi) for (int k = 0; k < K; k++) { float e = _Er[k] * _Er[k] + _Ei[k] * _Ei[k] + 1f, r = Math.Min(.5f * e, sizma * _Y2[k]); r = .7f * r + .3f * RER * e; _g1[k] = r / (e * (_guc[k] + 10f)); }
            else { float a = Sxx > N * 1000f * .1f ? Math.Min(.25f * Sxx, .25f * See) / Math.Max(See, 1f) : 0f; for (int k = 0; k < K; k++) _g1[k] = a / (_guc[k] + 10f); _toplam += a; }
            // yolun bölge bölge gücü: mikrofon bir daha açılınca süzgeç öğrenene kadar bununla kısılır
            _payY += (Syy - _payY) * .01f; _payD += (Sdd - _payD) * .01f; for (int k = 0; k < K; k++) { int x = _bas * K + k; float g = _Xr[x] * _Xr[x] + _Xi[x] * _Xi[x]; _xK[k] = Math.Max(g, _xK[k] * .94f); if (_ogrN > 20) { float a = Math.Max(.004f, 1f / (_ogrN - 19)); _xO[k] += (_xK[k] - _xO[k]) * a; _yO[k] += (_Y2[k] - _yO[k]) * a; if (_ogrN > 90) _h[k] = 1.1f * _yO[k] / (_xO[k] + 1f); } }
            if (_ogrN > 600) _eski = true; Pay(); Kalan(mik, mb, _ogrendi ? Math.Min(1f, 2f * sizma) : 1f);
        }
        bool _ogr; int _paySay;
        void Kisitla(int w)
        {
            for (int k = 0; k < K; k++) { _re[k] = _Wr[w + k]; _im[k] = _Wi[w + k]; } for (int k = 1; k < B; k++) { _re[N - k] = _re[k]; _im[N - k] = -_im[k]; } _im[0] = _im[B] = 0f; Fft(_re, _im, true); const float o = 1f / N;
            for (int i = 0; i < B; i++) { _re[i] *= o; _re[B + i] = 0f; } Array.Clear(_im, 0, N); Fft(_re, _im, false); for (int k = 0; k < K; k++) { _Wr[w + k] = _re[k]; _Wi[w + k] = _im[k]; }
        }
        void Pay() // yankının yoğun olduğu dilim hızlı öğrenir
        {
            if (!_ogrendi || ++_paySay % 8 != 0) return; float en = 1, t = 1; for (int j = 0; j < M; j++) { float g = 1; int w = j * K; for (int k = 0; k < K; k++) g += _Wr[w + k] * _Wr[w + k] + _Wi[w + k] * _Wi[w + k]; _pay[j] = (float)Math.Sqrt(g); if (_pay[j] > en) en = _pay[j]; }
            for (int j = 0; j < M; j++) { _pay[j] += .1f * en; t += _pay[j]; } for (int j = 0; j < M; j++) _pay[j] = .99f * _pay[j] / t;
        }

        /// <summary>Çıkarılamayan yankı (hoparlörün bozması, odanın kuyruğu) bölge bölge kısılır.</summary>
        void Kalan(float[] cik, int cb, float sizma)
        {
            for (int i = 0; i < B; i++) { _eP[i] = _eP[B + i]; _yP[i] = _yP[B + i]; _eP[B + i] = _d[i] - _yf[i]; _yP[B + i] = _yf[i]; }
            for (int i = 0; i < N; i++) { _re[i] = _eP[i] * _pen[i]; _im[i] = _yP[i] * _pen[i]; } Fft(_re, _im, false); // iki gerçek işaret tek FFT'de
            float top = 0, kalan = 0, yay = 0; for (int k = 0; k < K; k++) yay += _Y2[k]; yay *= .012f * sizma / K; /* hoparlörün bozması yankıyı komşu bölgelere yayar */ for (int k = 0; k < K; k++)
            {
                int q = (N - k) % N; float er = .5f * (_re[k] + _re[q]), ei = .5f * (_im[k] - _im[q]), yr = .5f * (_im[k] + _im[q]), yi = .5f * (_re[q] - _re[k]), e2 = er * er + ei * ei, y2 = yr * yr + yi * yi; _Er2[k] = er; _Ei2[k] = ei;
                _S[k] += (e2 - _S[k]) * (e2 > _S[k] ? .7f : .35f); float r = Math.Max(sizma, .06f) * y2 + yay; if (_ogrN < 320 && (_eski || _ogrN > 90)) r = Math.Max(r, _h[k] * _xK[k]); _R[k] = Math.Max(r, _R[k] * .80f); // kuyruk
                float g = Math.Max(0f, 1f - 4f * _R[k] / (_S[k] + 1f)); g = g * g * (3f - 2f * g); _G[k] = g > _G[k] ? _G[k] + (g - _G[k]) * .45f : g; if (k >= 4 && k <= 56) { top += e2; kalan += e2 * _G[k] * _G[k]; }
            }
            bool ilk = !_eski && _uzakK > 0 && _ogrN < 190 && _uzakN < 600 && !(_toplam > M && _payY < .02f * _payD); /* ilk açılışta yankı yolu öğrenilene kadar (en çok 5 sn) hoparlör konuşurken mikrofon susar; kulaklıkta yankı görülmez, hemen açılır */ float hedef = ilk ? 0f : Uzak || _R[16] > 2000f ? kalan < .045f * top || kalan < B * 900f * .5f ? 0f : 1f : 1f; _kapi += (hedef - _kapi) * (hedef > _kapi ? .5f : .3f);
            for (int k = 0; k < K; k++) { int a = Math.Max(0, k - 1), b = Math.Min(K - 1, k + 1); float g = (_G[a] + 2f * _G[k] + _G[b]) * .25f * _kapi; _re[k] = _Er2[k] * g; _im[k] = _Ei2[k] * g; }
            for (int k = 1; k < B; k++) { _re[N - k] = _re[k]; _im[N - k] = -_im[k]; } _im[0] = _im[B] = 0f; Fft(_re, _im, true); const float o = 1f / N;
            for (int i = 0; i < B; i++) { float v = _ust[i] + _re[i] * o * _pen[i]; _ust[i] = _re[B + i] * o * _pen[B + i]; _sonE = v + On * _sonE; if (_sonE < 1e-6f && _sonE > -1e-6f) _sonE = 0f; cik[cb + i] = Math.Max(-1f, Math.Min(1f, _sonE / Olcek)); }
        }
        readonly float[] _Er2 = new float[K], _Ei2 = new float[K];
    }

    /// <summary>İstenen hızdan 16 kHz tek kanala: ikinci dereceden iki alçak geçiren, sonra ortalama.</summary>
    public sealed class Seyreltici
    {
        double _oran, _kesir, _top; int _n, _hz; float _b0, _b1, _a1, _a2, _c1, _c2, _p1, _p2, _q1, _q2, _r1, _r2, _s1, _s2; bool _suz;
        public void Kur(int hz)
        {
            if (hz == _hz) return; _hz = hz; _oran = hz / 16000.0; _suz = hz > 17600; _kesir = _top = 0; _n = 0; _p1 = _p2 = _q1 = _q2 = _r1 = _r2 = _s1 = _s2 = 0; double w = 2 * Math.PI * 6900 / hz, c = Math.Cos(w), s = Math.Sin(w), a = s / (2 * .541), b = s / (2 * 1.307);
            // iki kat ortak pay; paydaları ayrı
            _b1 = (float)(1 - c); _b0 = _b1 * .5f; _k1 = (float)(1 / (1 + a)); _k2 = (float)(1 / (1 + b)); _a1 = (float)(-2 * c) * _k1; _a2 = (float)(1 - a) * _k1; _c1 = (float)(-2 * c) * _k2; _c2 = (float)(1 - b) * _k2;
        }
        float _k1, _k2;
        public bool Ver(float x, out float y)
        {
            if (_suz)
            {
                float v = (_b0 * x + _b1 * _p1 + _b0 * _p2) * _k1 - _a1 * _q1 - _a2 * _q2; _p2 = _p1; _p1 = x; _q2 = _q1; _q1 = v;
                float u = (_b0 * v + _b1 * _r1 + _b0 * _r2) * _k2 - _c1 * _s1 - _c2 * _s2; _r2 = _r1; _r1 = v; _s2 = _s1; _s1 = Math.Abs(u) < 1e-15f ? 0f : u; x = u;
            }
            _top += x; _n++; if (++_kesir < _oran) { y = 0f; return false; } _kesir -= _oran; y = (float)(_top / _n); _top = 0; _n = 0; return true;
        }
    }

    /// <summary>
    /// Hoparlör karışımı (ses iş parçacığı) ile mikrofonu (ana iş parçacığı) aynı zamana dizer. Başvuru yetişmediyse mikrofon biraz bekletilir; 100 ms'den çok kayarsa yeniden hizalanır.
    /// </summary>
    public static class HoparlorKaydi
    {
        const int Boy = 1 << 16; static readonly float[] s_h = new float[Boy]; static long s_yaz; static readonly Seyreltici s_s = new Seyreltici();
        /// <summary>Yalnız mikrofon açıkken dinlenir.</summary>
        public static volatile bool Acik;
        public static long Yazilan => System.Threading.Interlocked.Read(ref s_yaz);
        public static void Yaz(float[] d, int kanal, int hz)
        {
            if (!Acik || kanal < 1) return; s_s.Kur(hz); long y = s_yaz; float o = 1f / Math.Min(2, kanal);
            for (int i = 0; i + kanal <= d.Length; i += kanal) if (s_s.Ver(kanal > 1 ? (d[i] + d[i + 1]) * o : d[i], out float v)) { s_h[y & (Boy - 1)] = v; y++; }
            System.Threading.Interlocked.Exchange(ref s_yaz, y);
        }
        /// <summary>bas'tan n örnek; olmayanlar sıfır.</summary>
        public static void Al(long bas, float[] o, int n) { long y = Yazilan; for (int i = 0; i < n; i++) { long k = bas + i; o[i] = k >= 0 && k < y && k > y - Boy + 4096 ? s_h[k & (Boy - 1)] : 0f; } }
    }

    /// <summary>Mikrofon örneklerini alır, yankısı silinmiş 640'lık parçalar verir.</summary>
    public sealed class YankiHatti
    {
        const int Pay = 320, EnCok = 3200; readonly YankiSuzgeci _s = new YankiSuzgeci(); readonly float[] _k = new float[16000], _u = new float[YankiSuzgeci.B], _p = new float[SesKodek.Parca]; int _n, _pn; long _mik, _fark; bool _hizali;
        public YankiSuzgeci Suzgec => _s;
        public void Basla() { _s.Sifirla(); _n = _pn = 0; _mik = 0; _hizali = false; }
        /// <summary>Bu karede okunan mikrofon örnekleri: önce hepsi Ekle ile, sonra bir kez Isle.</summary>
        public void Ekle(float v) { if (_n < _k.Length) _k[_n++] = v; }
        public void Isle(Action<float[]> cik)
        {
            long y = HoparlorKaydi.Yazilan, son = _mik + _n; if (!_hizali) { if (_n == 0) return; _fark = y - son - Pay; _hizali = true; }
            else if (Math.Abs(y - son - Pay - _fark) > 1600 + 3200) { _fark = y - son - Pay; } // duraklama ya da ses aygıtı değişti
            int b = 0; const int B = YankiSuzgeci.B; while (_n - b >= B && (_mik + _fark + B <= y || _n - b > EnCok))
            {
                HoparlorKaydi.Al(_mik + _fark, _u, B); _s.Isle(_u, 0, _k, b);
                for (int i = 0; i < B; i++) { _p[_pn++] = _k[b + i]; if (_pn == _p.Length) { _pn = 0; if (cik != null) cik(_p); } }
                b += B; _mik += B;
            }
            if (b > 0) { _n -= b; Array.Copy(_k, b, _k, 0, _n); }
        }
    }
}
