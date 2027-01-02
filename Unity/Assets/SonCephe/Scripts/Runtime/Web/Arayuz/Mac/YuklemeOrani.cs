using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Yükleme çubuğunun sayısı (web/game.js YUK): 0–100, hiç geri gitmez. Her aşamanın çubuktaki payı vardır; ölçülen iş payın içinde gerçek oranıyla ilerler.
    /// Ölçülemeyen işte çubuk aşamanın sonuna yavaşça yaklaşır ama onu aşmaz. Motordan bağımsızdır.
    /// </summary>
    public sealed class YuklemeOrani
    {
        double g, a, h, z = 1;
        /// <summary>Çubuğun dolu kısmı, 0–100.</summary>
        public double Deger => g;
        /// <summary>Ekrana yazılan tam sayı: çubuk tam dolmadan 100 olmaz.</summary>
        public int Sayi => (int)Math.Floor(g + .001);

        /// <summary>Yeni yükleme: sıfırdan başlar.</summary>
        public void Sifirla() { g = a = h = 0; z = 1; }
        /// <summary>Aşamayı açar: çubuktaki payı x–y. Payın sonu küçülmez.</summary>
        public void Bas(double x, double y) { a = Math.Max(x, 0); z = Math.Max(Math.Min(y, 100), z); h = Math.Max(h, a); }
        /// <summary>Açık aşamanın ne kadarı bitti (0–1).</summary>
        public void Oran(double k) { if (double.IsNaN(k)) return; h = Math.Max(h, a + (z - a) * Math.Max(0, Math.Min(1, k))); }
        /// <summary>Aşamayı açar ve içindeki oranını yazar; aynı aşama yeniden bildirilebilir.</summary>
        public void Bildir(double x, double y, double k) { Bas(x, y); Oran(k); }
        /// <summary>Yükleme bitti.</summary>
        public void Bitti() => g = h = z = 100;
        /// <summary>Gösterilen sayıyı gerçek ilerlemeye yaklaştırır.</summary>
        public void Kare(double sn)
        {
            double d = Math.Max(0, Math.Min(.5, sn)), ust = z - .6; g = Math.Max(g, Math.Min(z, g + Math.Max(0, h - g) * (1 - Math.Exp(-d * 7)))); if (g < ust) g += (ust - g) * (1 - Math.Exp(-d * .05));
        }
    }
}
