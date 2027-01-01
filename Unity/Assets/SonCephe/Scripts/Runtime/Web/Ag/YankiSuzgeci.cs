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

        /// <summary>Son parçanın mikrofonu ve yankı tahmini (ön vurgulu): kaymayı YankiHatti bunlardan ölçer.</summary>
        internal float[] Mik => _d; internal float[] Tahmin => _yf; internal float[] UzakVurgu => _x;
        /// <summary>Hoparlör konuşurken yankının ne kadarı çıkarılamıyor (0–1, ~0,2 sn ortalama).</summary>
        internal float Kalinti => _sddO > 1f ? Math.Min(1f, _sffO / _sddO) : 0f; float _sddO, _sffO;
        /// <summary>
        /// Hoparlör konuşurken duyulan şey yalnız yankı olabilir mi. Süzgecin yankıyı gerçekten sildiği son an yakınsa hayır; değilse mikrofon, hoparlörün o anki gücünden beklenen yankıyı belirgin geçmelidir
        /// (telefon takıldı, ses aygıtı atladı: süzgeç o an yankıyı silemez). Beklenen oran yalnız yankının silindiği anlardan öğrenilir.
        /// </summary>
        internal bool YankiOlabilir => _uzakK > 0 && _kanit > KanitB && !(Acilis && _eski && _ogrN < 320) && _sddK < 2.5f * Math.Min(_bagN > 12 ? _bag : 1e9f, 2f * _alt) * _xZ;
        /// <summary>Mikrofon yeniden açıldı: süzgeç öğrenene kadar yankı, önceki açılışın bölge güçleriyle kısılır.</summary>
        internal bool Acilis;
        const int KanitB = 40; int _kanit = 9999, _bagN; float _bag, _xZ, _sddK, _alt = 1e9f, _xT, _dT, _xO2, _dO2; int _altN; // _alt: hoparlör gürken mikrofonun gördüğü en düşük oranlar; kulaklıkta yankı hiç yoktur, konuşma kesilmez
        void Kanit(float Sxx, float Sdd, float Sff)
        {
            _xZ = Math.Max(Sxx, _xZ * .985f); _sddK += (Sdd - _sddK) * .25f; if (Sxx > _xT) _xT = Sxx; if (_sddK > _dT) _dT = _sddK; if (++_altN >= 75)
            {   // 0,6 sn'lik dilim: hoparlörün tepesi ile aynı ve sonraki dilimde mikrofonun tepesi (yankı en çok bir dilim gecikir)
                if (_xO2 > B * 4000f) { float a = Math.Max(_dT, _dO2) / _xO2; if (_alt > 1e8f) _alt = a; else if (a < _alt) _alt += (a - _alt) * .5f; else _alt = Math.Min(a, _alt * 1.15f); } _xO2 = _xT; _dO2 = _dT; _xT = _dT = 0; _altN = 0;
            } bool iyi = Uzak && _ogrendi && Sdd > B * 400f && Sff < .12f * Sdd; if (!iyi) { if (_kanit < 9999) _kanit++; return; }
            _kanit = 0; float o = Sdd / (_xZ + 1f); _bagN++; _bag += (o - _bag) * (o > _bag ? .12f : .01f);
        }
        /// <summary>Başvuru yeniden hizalandı: öğrenilen yankı yolu geçerlidir, yalnız geçmiş değişti.</summary>
        internal void Kaydi() { _d1 = _d2 = _v1 = _v2 = 0; Array.Copy(_Fr, _Wr, _Wr.Length); Array.Copy(_Fi, _Wi, _Wi.Length); _sffO = 0; _ogr = false; }
        /// <summary>Hizalanan başvurunun geçmiş bir parçası: yalnız tayfı yazılır.</summary>
        internal void Gecmis(float[] uzak, int ub)
        {
            for (int i = 0; i < B; i++) { float u = uzak[ub + i] * Olcek; _x[i] = _x[B + i]; _x[B + i] = u - On * _onX; _onX = u; } _bas = (_bas + M - 1) % M; Array.Copy(_x, _re, N); Array.Clear(_im, 0, N); Fft(_re, _im, false); Array.Copy(_re, 0, _Xr, _bas * K, K); Array.Copy(_im, 0, _Xi, _bas * K, K);
        }
        internal void Atladi() { _ogr = false; _uzakK = 60; _sessiz = 0; _kanit = 9999; }
        internal const int Dilim = M;

        static YankiSuzgeci()
        {
            for (int i = 0; i < B; i++) { Cos[i] = (float)Math.Cos(2 * Math.PI * i / N); Sin[i] = (float)Math.Sin(2 * Math.PI * i / N); }
            for (int i = 0, b = 0; i < N; i++) { Ters[i] = b; int m = N >> 1; while (m > 0 && (b & m) != 0) { b ^= m; m >>= 1; } b |= m; }
        }
        public YankiSuzgeci() { for (int i = 0; i < N; i++) _pen[i] = (float)Math.Sin(Math.PI * (i + .5) / N); Sifirla(); }
        public void Sifirla()
        {
            _sddO = _sffO = _xZ = _sddK = 0; _kanit = 9999; _altN = 0; _xT = _dT = _xO2 = _dO2 = 0; /* _bag ve _alt kalır: mikrofon kapanıp açılınca telefon aynıdır */ for (int k = 0; k < K; k++) _art[k] = .06f; foreach (var a in new[] { _Xr, _Xi, _Wr, _Wi, _Fr, _Fi, _x, _Eh, _Yh, _eP, _yP, _ust, _S, _R, _yK }) Array.Clear(a, 0, a.Length);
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
            Kanit(Sxx, Sdd, Sff); if (Uzak) { _sddO += (Sdd - _sddO) * .04f; _sffO += (Sff - _sffO) * .04f; }
            if (T(s) > Sff * Dbf || T(_d1) > .5f * _v1 || T(_d2) > .25f * _v2)
            {   // öğrenen süzgeç daha iyi: çıkışa geçer
                _d1 = _d2 = _v1 = _v2 = 0; Array.Copy(_Wr, _Fr, _Wr.Length); Array.Copy(_Wi, _Fi, _Wi.Length); for (int i = 0; i < B; i++) { float a = (i + 1f) / B; _yf[i] += (_yb[i] - _yf[i]) * a; }
            }
            else if (-T(s) > 4 * Sff * Dbf || -T(_d1) > 4 * _v1 || -T(_d2) > 4 * _v2)
            {   // bozuldu (iki kişi birden konuştu): çıkıştakinden sürer
                _d1 = _d2 = _v1 = _v2 = 0; Array.Copy(_Fr, _Wr, _Wr.Length); Array.Copy(_Fi, _Wi, _Wi.Length); Array.Copy(_yf, _yb, B); See = Sff;
            }
            float Syy = 0, Sey = 0, Sf = 0; for (int i = 0; i < B; i++) { _e[i] = _d[i] - _yb[i]; Syy += _yb[i] * _yb[i]; Sey += _e[i] * _yb[i]; float f = _d[i] - _yf[i]; Sf += f * f; }
            if (Sf > 4f * Sdd + B * 400f) { if (++_bozuk > 25) { Sifirla(); Acilis = false; return; } } else _bozuk = 0;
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
                _S[k] += (e2 - _S[k]) * (e2 > _S[k] ? .7f : .35f); _yK[k] = Math.Max(y2, _yK[k] * .88f); if (Uzak && _ogrendi && y2 > 2000f && y2 > .1f * _yK[k]) { float o_ = e2 / y2; _art[k] *= o_ < _art[k] ? .97f : 1.0075f; _art[k] = Math.Max(.02f, Math.Min(1.2f, _art[k])); } float r = Math.Max(Math.Max(sizma, .06f) * y2, 1.8f * _art[k] * _yK[k]) + yay; if (_ogrN < 320 && (_eski || _ogrN > 90)) r = Math.Max(r, _h[k] * _xK[k]); _R[k] = Math.Max(r, _R[k] * .80f); // kuyruk
                float g = Math.Max(0f, 1f - 4f * _R[k] / (_S[k] + 1f)); g = g * g * (3f - 2f * g); _G[k] = g > _G[k] ? _G[k] + (g - _G[k]) * .45f : g; if (k >= 4 && k <= 56) { top += e2; kalan += e2 * _G[k] * _G[k]; }
            }
            bool ilk = !_eski && _uzakK > 0 && _ogrN < 190 && _uzakN < 600 && !(_toplam > M && _payY < .02f * _payD); /* ilk açılışta yankı yolu öğrenilene kadar (en çok 5 sn) hoparlör konuşurken mikrofon susar; kulaklıkta yankı görülmez, hemen açılır */ float hedef = ilk ? 0f : Uzak || _R[16] > 2000f ? kalan < .045f * top || kalan < B * 900f * .5f ? 0f : 1f : 1f; _kapi += (hedef - _kapi) * (hedef > _kapi ? .5f : .3f);
            for (int k = 0; k < K; k++) { int a = Math.Max(0, k - 1), b = Math.Min(K - 1, k + 1); float g = (_G[a] + 2f * _G[k] + _G[b]) * .25f * _kapi; _re[k] = _Er2[k] * g; _im[k] = _Ei2[k] * g; }
            for (int k = 1; k < B; k++) { _re[N - k] = _re[k]; _im[N - k] = -_im[k]; } _im[0] = _im[B] = 0f; Fft(_re, _im, true); const float o = 1f / N;
            for (int i = 0; i < B; i++) { float v = _ust[i] + _re[i] * o * _pen[i]; _ust[i] = _re[B + i] * o * _pen[B + i]; _sonE = v + On * _sonE; if (_sonE < 1e-6f && _sonE > -1e-6f) _sonE = 0f; cik[cb + i] = Math.Max(-1f, Math.Min(1f, _sonE / Olcek)); }
        }
        readonly float[] _Er2 = new float[K], _Ei2 = new float[K], _art = new float[K], _yK = new float[K];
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

    /// <summary>
    /// Mikrofon örneklerini alır, yankısı silinmiş 640'lık parçalar verir. Telefon takılınca ya da ses aygıtı bir parça atlayınca hoparlörle mikrofonun zamanı kayar; kayma süzgecin tahminiyle
    /// mikrofonun çapraz bağıntısından bulunur ve başvuru o kadar kaydırılır: süzgeç yeniden öğrenmek zorunda kalmaz.
    /// </summary>
    public sealed class YankiHatti
    {
        const int Pay = 320, EnCok = 3200, G = 8192, F = 2 * G, EnKayma = 7000, EnGec = 14000; readonly YankiSuzgeci _s = new YankiSuzgeci(); readonly float[] _k = new float[16000], _u = new float[YankiSuzgeci.B], _p = new float[SesKodek.Parca]; int _n, _pn; long _mik, _fark; bool _hizali;
        readonly float[] _dG = new float[G], _yG = new float[G], _ar = new float[F], _ai = new float[F]; int _gi, _bak, _kotu, _sus, _aday = int.MinValue; float[] _uG; static float[] s_c, s_s; static int[] s_t;
        /// <summary>Mikrofonun yeri okunduğu anda hoparlöre yazılmış örnek sayısı (−1: Isle anındaki).</summary>
        public long An = -1; bool _atladi;
        void Oteleme(long k)
        {
            _fark += k; _kotu = 0; _bak = 40; _gi = 0; _aday = int.MinValue; Hizalama++; Doldur(_mik); _s.Kaydi();
        }
        /* son: geçmişin son diliminin başı */ void Doldur(long son) { for (int j = YankiSuzgeci.Dilim - 1; j >= 0; j--) { HoparlorKaydi.Al(son + _fark - j * YankiSuzgeci.B, _u, YankiSuzgeci.B); _s.Gecmis(_u, 0); } }
        public YankiSuzgeci Suzgec => _s; /// <summary>Kaç kez yeniden hizalandı (sınama).</summary>
        public int Hizalama { get; private set; }
        public void Basla() { _s.Sifirla(); _s.Acilis = true; _n = _pn = 0; _mik = 0; _hizali = false; _atladi = false; An = -1; _gi = _bak = _kotu = _sus = 0; _aday = int.MinValue; Array.Clear(_dG, 0, G); Array.Clear(_yG, 0, G); }
        /// <summary>Bu karede okunan mikrofon örnekleri: önce hepsi Ekle ile, sonra bir kez Isle.</summary>
        public void Ekle(float v) { if (_n < _k.Length) _k[_n++] = v; }
        /// <summary>Uzun takılmada işlenmeden geçilen mikrofon örnekleri: sayılır, zaman kaymaz.</summary>
        public void Atla(int n) { if (n <= 0) return; _mik += _n + n; _n = 0; _gi = 0; _atladi = true; }
        public void Isle(Action<float[]> cik)
        {
            long y = An >= 0 ? An : HoparlorKaydi.Yazilan, son = _mik + _n; if (!_hizali) { if (_n == 0) return; _fark = y - son - Pay; _hizali = true; }
            else if (Math.Abs(y - son - Pay - _fark) > 6400) { _fark = y - son - Pay; _gi = 0; } // duraklama ya da ses aygıtı değişti
            if (_atladi) { _atladi = false; Doldur(_mik - YankiSuzgeci.B); _s.Atladi(); } int b = 0; const int B = YankiSuzgeci.B; while (_n - b >= B && (_mik + _fark + B <= y || _n - b > EnCok))
            {
                HoparlorKaydi.Al(_mik + _fark, _u, B); _s.Isle(_u, 0, _k, b); Kayma(); if (_sus > 0) _sus--; if (_s.YankiOlabilir) Array.Clear(_k, b, B);
                for (int i = 0; i < B; i++) { _p[_pn++] = _k[b + i]; if (_pn == _p.Length) { _pn = 0; if (cik != null) cik(_p); } }
                b += B; _mik += B;
            }
            if (b > 0) { _n -= b; Array.Copy(_k, b, _k, 0, _n); }
        }

        // ---- kayma: son 0,5 sn'nin mikrofonu ile tahmini (süzgeç daha öğrenmediyse hoparlörün kendisi) karşılaştırılır
        void Kayma()
        {
            const int B = YankiSuzgeci.B; var d = _s.Mik; var y = _s.Tahmin; if (_gi == G) { Array.Copy(_dG, B, _dG, 0, G - B); Array.Copy(_yG, B, _yG, 0, G - B); _gi -= B; } Array.Copy(d, 0, _dG, _gi, B); Array.Copy(y, 0, _yG, _gi, B); _gi += B;
            if (_s.Uzak && _s.Kalinti > .3f) _kotu++; else if (_s.Kalinti < .2f) _kotu = 0; if (_bak > 0) _bak--; if (_gi < G || _bak > 0 || !_s.Uzak || _kotu < 6) return; _bak = 20;
            bool ham = !_s.Ogrendi; long bas = _mik + B - G; int ek = 0; if (ham) { _uG ??= new float[G]; }
            Array.Clear(_ar, 0, F); Array.Clear(_ai, 0, F); for (int i = 0; i < G; i++) _ar[i] = _dG[i];
            if (ham) { ek = G / 2; HoparlorKaydi.Al(bas + _fark - ek, _uG, G); for (int i = 1; i < G; i++) _ai[i] = (_uG[i] - .9f * _uG[i - 1]) * 32768f; } else for (int i = 0; i < G; i++) _ai[i] = _yG[i];
            double dd = 1, yy = 1; for (int i = 0; i < G; i++) { dd += (double)_ar[i] * _ar[i]; yy += (double)_ai[i] * _ai[i]; } if (dd < G * 900.0 || yy < G * 900.0) return;
            Fft(_ar, _ai); // iki gerçek işaret: D ve Y ayrılır, D·Y* hafif beyazlatılır
            for (int k = 0; k <= G; k++)
            {
                int q = (F - k) & (F - 1); float dr = .5f * (_ar[k] + _ar[q]), di = .5f * (_ai[k] - _ai[q]), yr = .5f * (_ai[k] + _ai[q]), yi = .5f * (_ar[q] - _ar[k]), r = dr * yr + di * yi, m = di * yr - dr * yi, g = (float)(1.0 / Math.Pow(r * r + m * m + 1e6f, .35)); r *= g; m *= g;
                _ar[k] = r; _ai[k] = -m; _ar[q] = r; _ai[q] = m; // eşlenik: aynı FFT ters dönüşüm olur
            }
            Fft(_ar, _ai); int en = 0; float eb = 0, e0 = 0; double top = 0; int alt = ham ? -G / 2 : -EnKayma, ust = ham ? G - 1 : EnKayma; for (int t = alt; t <= ust; t++) { float v = Math.Abs(_ar[t & (F - 1)]); top += v; if (v > eb) { eb = v; en = t; } if (t >= -3 && t <= 3 && v > e0) e0 = v; } top /= ust - alt + 1; if (eb < 9 * top) return;
            if (ham) { int gec = en + ek; if (gec >= 160 && gec < 4200 || gec > EnGec) { _aday = int.MinValue; return; } en = gec - 480; } // yankı süzgecin penceresinde değil: 30 ms payla başa alınır
            else if (en >= -6 && en <= 6 || eb < 2f * e0) { _aday = int.MinValue; return; }
            _sus = 45; /* yankı başka zamanda: düzelene kadar hiçbir şey gitmez */ if (Math.Abs(en - _aday) > 4) { _aday = en; _bak = 12; return; } _aday = int.MinValue; // iki ölçüm aynı kaymayı bulunca hizalanır
            Oteleme(-en);
        }
        static void Fft(float[] r, float[] m)
        {
            if (s_t == null) { var t = new int[F]; for (int i = 0, b = 0; i < F; i++) { t[i] = b; int w = F >> 1; while (w > 0 && (b & w) != 0) { b ^= w; w >>= 1; } b |= w; } var co = new float[G]; var si = new float[G]; for (int i = 0; i < G; i++) { co[i] = (float)Math.Cos(2 * Math.PI * i / F); si[i] = (float)-Math.Sin(2 * Math.PI * i / F); } s_c = co; s_s = si; s_t = t; }
            for (int i = 0; i < F; i++) { int j = s_t[i]; if (j > i) { float t = r[i]; r[i] = r[j]; r[j] = t; t = m[i]; m[i] = m[j]; m[j] = t; } }
            for (int L = 2; L <= F; L <<= 1) { int y = L >> 1, a = F / L; for (int i = 0; i < F; i += L) for (int j = 0, w = 0; j < y; j++, w += a) { int p = i + j, q = p + y; float c = s_c[w], s = s_s[w], tr = r[q] * c - m[q] * s, ti = r[q] * s + m[q] * c; r[q] = r[p] - tr; m[q] = m[p] - ti; r[p] += tr; m[p] += ti; } }
        }
    }

    /// <summary>
    /// Yalnız insan sesini geçirir: ses tellerinin titreşimi (70–400 Hz) iki parça üst üste duyulunca açılır, son titreşimden 0,4 sn sonra kapanır. Ayak sesi, silah, tıkırtı ve hışırtı gitmez; açılırken önceki iki parça da gönderilir, ilk hece yutulmaz.
    /// </summary>
    public sealed class SesKapisi
    {
        const int P = SesKodek.Parca, Sn = 10, Az = P / 4 * 2; readonly float[] _x = new float[Az], _o1 = new float[P], _o2 = new float[P]; float _l1, _l2; double _guc2; int _tut, _var, _dol; bool _acik;
        public bool Acik => _acik; public float Titresim { get; private set; }
        public void Sifirla() { Array.Clear(_x, 0, Az); _l1 = _l2 = 0; _guc2 = 0; _tut = _var = _dol = 0; _acik = false; }
        /// <summary>f'yi değerlendirir; gönderilecek parçaları sırayla cik'e verir (verilen dizi sonra değişir).</summary>
        public void Ver(float[] f, Action<float[]> cik)
        {
            double ge = _guc2; bool t = Titrer(f); if (!_acik && t && _guc2 < ge * .2) t = false; /* vurup sönen tok ses: adım, kapı */ _var = (_var << 1 | (t ? 1 : 0)) & 7; if (_acik) { if (t) _tut = Sn; else if (--_tut <= 0) { _acik = false; _dol = 0; } }
            else if ((_var & 1) != 0 && (_var & 6) != 0) { _acik = true; _tut = Sn; if (_dol > 1) cik(_o2); if (_dol > 0) cik(_o1); _dol = 0; }
            if (_acik) { cik(f); return; } Array.Copy(_o1, _o2, P); Array.Copy(f, _o1, P); if (_dol < 2) _dol++;
        }
        bool Titrer(float[] f)
        {
            Array.Copy(_x, P / 4, _x, 0, Az - P / 4); double e = 0; for (int i = 0, j = Az - P / 4; i < P; i += 4, j++) { float v = 0; for (int k = 0; k < 4; k++) { float q = f[i + k]; e += q * q; _l1 += (q - _l1) * .35f; _l2 += (_l1 - _l2) * .35f; v += _l2; } _x[j] = v * .25f; } // 900 Hz'e kadar, 4 kHz
            _guc2 = e; Titresim = 0; if (Math.Sqrt(e / P) < .006) return false; int n = Az - 58; double en = 0, ort = 0; for (int i = 0; i < Az; i++) ort += _x[i]; ort /= Az; double a0 = 1e-9; for (int i = 0; i < n; i++) { double v = _x[i] - ort; a0 += v * v; }
            double once = 1; bool indi = false; for (int L = 10; L <= 57; L++) { double ab = 0, bb = 1e-9; for (int i = 0; i < n; i++) { double u = _x[i] - ort, v = _x[i + L] - ort; ab += u * v; bb += v * v; } double c = ab / Math.Sqrt(a0 * bb); if (c < .4) indi = true; if (indi && c > en && c >= once) en = c; once = c; } Titresim = (float)en; return en > .62;
        }
    }
}
