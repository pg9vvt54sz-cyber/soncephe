using System;

namespace SonCephe.Web.Hareket
{
    public enum YatHali { Yok = 0, Yatiyor = 1, Yerde = 2, Kalkiyor = 3 }
    public enum YatKaydi { YatCom, YatDik, KalkCom, KalkDik }

    /// <summary>
    /// Duruşlar arası geçişin ilerlemesi (web/aliAnim.js satır 80–82, web/aliYat.js yatKare). Çömelme ve yatma miktarı kayıtların kalça yolunu izler,
    /// yarıda geri dönebilir. Yatarken ve çömelirken gidiş yönü ya da depar bu sınıfa GİRMEZ: duruş yalnız istenince değişir.
    /// </summary>
    public sealed class DurusGecisi
    {
        // aliAnim.js COMSUR, aliYat.js SURUNME
        public static double ComelSure => .2 * HareketHizi.Gecis; public static double KalkSure => .22 * HareketHizi.Gecis; public static double Donus => HareketHizi.YerDonus;
        static readonly double[] YatSure = { .75, .92, .78, .95 };
        static readonly double[][] YeniEgri = { HareketVeri.YatCom, HareketVeri.YatDik, HareketVeri.KalkCom, HareketVeri.KalkDik }, WebEgri = { HareketVeri.WebYatCom, HareketVeri.WebYatDik, HareketVeri.WebKalkCom, HareketVeri.WebKalkDik };
        static double[][] YatEgri => HareketHizi.Web ? WebEgri : YeniEgri;
        static readonly double[] Normal = { 1, .86, .72, .7, .72 }, Hizli = { 1.55, 1.32, 1.06, 1, 1.1 };

        /// <summary>Çömelme miktarı: 0 ayakta – 1 çömelik.</summary>
        public double com;
        int _comH; bool _comGec; double _comU; double[] _comK;

        public YatHali hal; public YatKaydi kayit; bool _ilk, _dev, _devir;
        /// <summary>Kayıttaki yer (kare) ve yükselme; m: yerdelik 0 ayakta – 1 tam yerde.</summary>
        double _u, _c = 1, m;

        /// <summary>Yerdelik (aliYat.js yerdelik): kamera, çarpışma hacmi ve hız buna göre açılır.</summary>
        public double Yerdelik => hal == YatHali.Yok ? 0 : m;
        /// <summary>Yatma/kalkma kaydının evresi 0–1 (Animator'ın hareket zamanı).</summary>
        public double KayitEvresi => hal == YatHali.Yok || hal == YatHali.Yerde ? 1 : _u / (YatEgri[(int)kayit].Length - 1);
        /// <summary>Kalkmanın sonunda ayaktaki katmanın devraldığı pay.</summary>
        public double Devir => hal == YatHali.Kalkiyor ? HM.Yum(.7, 1, KayitEvresi) : hal == YatHali.Yok ? 1 : 0;

        /// <summary>Sürünme hızı (m/sn), gidiş açısına göre; hizli: depar basılı.</summary>
        public static double SurunHizi(double yon, bool hizli)
        {
            var t = hizli ? Hizli : Normal; double a = Math.Min(3.9999, Math.Abs(HM.Sar(yon)) / HM.PI * 4); int i = (int)Math.Floor(a);
            return t[i] + (t[i + 1] - t[i]) * (a - i);
        }

        static double ComBul(double[] k, double y, bool art)
        {
            int i = 0; while (i < k.Length - 2 && (art ? k[i + 1] < y : k[i + 1] > y)) i++;
            double a = k[i], b = k[i + 1]; return i + (Math.Abs(b - a) > 1e-6 ? HM.Kis((y - a) / (b - a), 0, 1) : 1);
        }

        static double YatBul(double[] k, double c)
        {
            int i = 0; bool inis = k[0] > k[k.Length - 1];
            while (i < k.Length - 2 && (inis ? k[i + 1] > c : k[i + 1] < c)) i++;
            double a = k[i], b = k[i + 1]; return i + (Math.Abs(b - a) > 1e-5 ? HM.Kis((c - a) / (b - a), 0, 1) : 0);
        }

        static double Oku(double[] k, double u) { int i = Math.Min(k.Length - 2, (int)Math.Floor(u)); return k[i] + (k[i + 1] - k[i]) * (u - i); }

        public void Sifirla(int durus = 0) { com = _comH = durus == 1 ? 1 : 0; _comGec = false; hal = durus == 2 ? YatHali.Yerde : YatHali.Yok; m = durus == 2 ? 1 : 0; _c = 0; }

        /// <summary>durus: 0 ayakta, 1 çömelik, 2 yerde.</summary>
        public void Kare(double dt, int durus)
        {
            dt = HM.Kis(dt, 1e-4, .25);
            bool yat = hal != YatHali.Yok || durus == 2;
            if (yat) Yat(dt, durus == 2, durus == 1);
            // yerdeyken çömelme katmanı durur; kalkışın son bölümünde ayaktaki katman hedef duruşla başlar
            if (yat && !_dev) return;
            Com(dt, durus == 1);
        }

        void Com(double dt, bool comel)
        {
            int h = comel ? 1 : 0;
            if (h != _comH) { _comH = h; _comK = comel ? HareketVeri.Comel : HareketVeri.Kalk; _comU = com > .001 && com < .999 ? ComBul(_comK, com, comel) : 0; _comGec = true; }
            if (!_comGec) return;
            int n = _comK.Length; _comU = Math.Min(n - 1, _comU + dt * (n - 1) / (_comH == 1 ? ComelSure : KalkSure));
            com = Oku(_comK, _comU);
            if (_comU >= n - 1) { com = _comH; _comGec = false; }
        }

        void Yat(double dt, bool yatik, bool comel)
        {
            if (hal == YatHali.Yok) { hal = YatHali.Yatiyor; kayit = com > .5 ? YatKaydi.YatCom : YatKaydi.YatDik; _u = 0; _c = 1; _ilk = true; }
            else if (hal == YatHali.Kalkiyor && yatik) { hal = YatHali.Yatiyor; kayit = comel || kayit == YatKaydi.KalkCom ? YatKaydi.YatCom : YatKaydi.YatDik; _u = YatBul(YatEgri[(int)kayit], _c); }
            else if (hal != YatHali.Kalkiyor && !yatik) { double c = hal == YatHali.Yerde ? 0 : _c; hal = YatHali.Kalkiyor; kayit = comel ? YatKaydi.KalkCom : YatKaydi.KalkDik; _u = c > .01 ? YatBul(YatEgri[(int)kayit], c) : 0; _devir = false; }
            _dev = false;
            if (hal != YatHali.Yerde)
            {
                var k = YatEgri[(int)kayit]; int n = k.Length;
                _u = Math.Min(n - 1, _u + dt * (n - 1) / (YatSure[(int)kayit] * HareketHizi.Gecis)); _c = Oku(k, _u);
                if (hal == YatHali.Yatiyor && _u >= n - 1) { hal = YatHali.Yerde; _c = 0; }
            }
            m += (1 - _c - m) * (_ilk ? 1 : HM.Pay(dt, 1 / .04)); _ilk = false;
            if (hal == YatHali.Kalkiyor && Devir > 0) { _dev = true; if (!_devir) { _devir = true; com = _comH = comel ? 1 : 0; _comGec = false; } }
            if (hal == YatHali.Kalkiyor && _u >= YatEgri[(int)kayit].Length - 1) { hal = YatHali.Yok; m = 0; }
        }
    }
}
