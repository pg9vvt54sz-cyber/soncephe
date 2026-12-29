using System;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>İndirme hızı ve kalan süre: son birkaç saniyenin ortalaması (anlık dalgalanma ekranda zıplamaz). Saat dışarıdan verilir; bellek ayırmaz.</summary>
    public sealed class HizOlcer
    {
        const int N = 32;
        readonly double[] _t = new double[N];
        readonly long[] _b = new long[N];
        readonly double _pencere;
        int _bas, _n;
        double _sonT; long _sonB;

        public HizOlcer(double pencereSn = 5) { _pencere = pencereSn; }
        public void Sifirla() { _bas = _n = 0; }

        /// <summary>sn: artan saat, inen: şimdiye kadar inen toplam bayt.</summary>
        public void Ekle(double sn, long inen)
        {
            if (_n > 0 && inen < _sonB) Sifirla();   // bozuk dosya baştan iniyor: eski hız geçersiz
            _sonT = sn; _sonB = inen;
            if (_n > 0 && sn - _t[(_bas + _n - 1) % N] < _pencere / (N - 2)) return;   // çapa örnekleri eşit aralıklı
            if (_n == N) { _bas = (_bas + 1) % N; _n--; }
            int y = (_bas + _n) % N; _t[y] = sn; _b[y] = inen; _n++;
            while (_n > 1 && sn - _t[_bas] > _pencere) { _bas = (_bas + 1) % N; _n--; }
        }

        /// <summary>Bayt/sn; yeterli örnek yoksa 0. simdi verilirse bağlantı takıldığında hız zamanla düşer.</summary>
        public double Hiz(double simdi = -1)
        {
            if (_n == 0) return 0;
            double sn = Math.Max(_sonT, simdi) - _t[_bas];
            return sn > 0.2 ? (_sonB - _b[_bas]) / sn : 0;
        }

        /// <summary>Kalan saniye; bilinmiyorsa -1.</summary>
        public double Kalan(long kalanBayt, double simdi = -1) { double h = Hiz(simdi); return kalanBayt <= 0 ? 0 : h > 1 ? kalanBayt / h : -1; }

        public static string BoyutYazi(double b) => b >= 1073741824 ? (b / 1073741824).ToString("0.0", Tr) + " GB" : b >= 10485760 ? (b / 1048576).ToString("0", Tr) + " MB" : b >= 1048576 ? (b / 1048576).ToString("0.0", Tr) + " MB" : Math.Ceiling(b / 1024).ToString("0", Tr) + " KB";
        public static string SureYazi(double sn) => sn < 0 ? "hesaplanıyor" : sn >= 3600 ? (int)(sn / 3600) + " sa " + (int)(sn % 3600 / 60) + " dk" : sn >= 60 ? (int)(sn / 60) + " dk " + (int)(sn % 60) + " sn" : (int)Math.Ceiling(sn) + " sn";
        static readonly System.Globalization.NumberFormatInfo Tr = new System.Globalization.NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };
    }
}
