using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Yaya joystiğinin saf durumu (web/cubuk104.js cubukDurum, tempo104): 360° serbest yön, analog itiş, KOŞ düğmesi ve otomatik koşma kilidi.
    /// x sağ, y ileri; büyüklükleri hız oranıdır. Parmak takibi hh-hang/three-player-controller VirtualJoystick'ten uyarlanmıştır (MIT, © 2026 屈航; metin HareketMotoru.cs sonunda).
    /// </summary>
    public sealed class CubukMotoru
    {
        // CUBUK
        public const double Yaricap = .4, Yuru0 = .2, Yuru1 = .4, DeparGeri = 1.8; static double YuruSon => HareketHizi.YuruSon; static double KosTam => HareketHizi.KosTam;
        /// <summary>Tutma alanı: dairenin genişliğine oranı (cubuk104.js icinde / tut).</summary>
        public const double TutmaOran = .675;

        public double x, y, L, ax, ay;
        /// <summary>depar: şu an hızlı koşuyor · kos: KOŞ düğmesi açık · kilit: düğmeye çubuk boştayken basıldı, bakılan yöne kendiliğinden koşar.</summary>
        public bool depar, kos, kilit; bool one;
        /// <summary>Parmak dairenin çok önüne çekildi: bırakınca otomatik koşu sürer.</summary>
        public bool KilitHazir => one && L > HareketHizi.KilitItis;

        /// <summary>İtiş (0–1) → hız oranı. Kesintisizdir: yürüme ile koşma arasında sıçrama yok.</summary>
        public static double Tempo(double L, double olu)
        {
            if (L <= olu) return 0;
            if (L < YuruSon) return Yuru0 + (Yuru1 - Yuru0) * (L - olu) / (YuruSon - olu);
            return Math.Min(1, Yuru1 + (1 - Yuru1) * (L - YuruSon) / (KosTam - YuruSon));
        }

        public void Sifirla() { x = y = L = ax = ay = 0; one = depar = kos = kilit = false; }

        /// <summary>dx, dy: parmağın merkezden uzaklığı (y aşağı) · R: yarıçap · olu: ölü bölge.</summary>
        public void Cek(double dx, double dy, double R, double olu)
        {
            double d = HM.Boy(dx, dy); kilit = false; L = d / R;
            double g = Tempo(Math.Min(1, L), olu); double yon = Math.Abs(Math.Atan2(dx, -dy)); one = yon < HareketHizi.DeparAci; depar = g > 0 && (kos && yon < DeparGeri || one && L > (depar ? .95 : 1) * HareketHizi.DeparItis); // öne sonuna kadar itince KOŞ'a basmadan depar
            double k = depar ? 1 : g; x = d > 0 ? dx / d * k : 0; y = d > 0 ? -dy / d * k : 0;
            double m = d > 0 ? Math.Min(1, L) / d : 0; ax = dx * m; ay = dy * m;
        }

        /// <summary>KOŞ düğmesi. tutuk: parmak çubukta.</summary>
        public bool Dugme(bool tutuk)
        {
            if (kos) { if (tutuk) kos = depar = false; else Sifirla(); }
            else { kos = true; if (!tutuk) { kilit = depar = true; x = 0; y = 1; } }
            return kos;
        }
    }
}
