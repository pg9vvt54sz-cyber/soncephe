using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Profil garajının ölçüleri (web/profilsalon.js). Arka plan önceden çizilmiş tek resimdir; kamera o çizimin kamerasıyla aynıdır ve her yer "tasarım pikseli" ile (1815×866) anlatılır.
    /// Ekran da 3B sahne de aynı hesabı kullanır.
    /// </summary>
    public sealed class GarajDuzen
    {
        /// <summary>Odak (tasarım pikseli), göz yüksekliği, ufuk noktası; resmin kapladığı dikdörtgen.</summary>
        public const float Odak = 1510, Goz = 1.36f, Cx = 907.5f, Cy = 258, ResX = -75, ResY = -150, ResEn = 1965, ResBoy = 1190;
        /// <summary>Alt ve üst rampanın yüksekliği (m).</summary>
        public const float Rampa1 = .451f, Rampa2 = .81f;
        public struct SilahYeri { public float X, Y, En, Uzak, Egim, Yon, Kay, Gx, Gy, Gen; }
        public struct AracYeri { public float X, Y, H, Don, En, Boy, Motor; }
        /// <summary>Sol üst, sol alt, sağ alt, sağ üst. Yon 1: namlu sağa. Gen 0: yerde gölgesi yok.</summary>
        public static readonly SilahYeri[] Silahlar = {
            new SilahYeri { X = 325, Y = 408, En = 392, Uzak = 4.2f, Egim = 17, Yon = 1, Kay = 178 }, new SilahYeri { X = 330, Y = 588, En = 440, Uzak = 4, Egim = 8.5f, Yon = 1, Kay = 182, Gx = 300, Gy = 668, Gen = 400 },
            new SilahYeri { X = 1185, Y = 748, En = 505, Uzak = 3.7f, Egim = 8, Yon = 1, Kay = 15, Gx = 1155, Gy = 828, Gen = 505 }, new SilahYeri { X = 1212, Y = 160, En = 345, Uzak = 5.6f, Egim = -3, Yon = -1, Kay = -8 } };
        /// <summary>Önde, alt rampada, üst rampada.</summary>
        public static readonly AracYeri[] Araclar = { new AracYeri { X = 1318, Y = 588, H = 0, Don = .74f, En = 690, Boy = 262, Motor = .62f }, new AracYeri { X = 1580, Y = 409, H = Rampa1, Don = -.8f, En = 330, Boy = 150, Motor = .5f }, new AracYeri { X = 1212, Y = 343, H = Rampa2, Don = 1.12f, En = 345, Boy = 146, Motor = .4f } };
        public const float KarX = 697, KarY = 712, KarKay = 95;

        /// <summary>Görünen tasarım dikdörtgeni; T: dar ekranda 1'e yaklaşır; U: bir tasarım pikselinin ekrandaki boyu.</summary>
        public float X, Y, En, Boy, T, U; float kart;
        /// <summary>Geniş ekranda yükseklik, dar ekranda en belirler; taşan yer resmin payından gelir. kartX: rütbe kartının sol kenarı (ekran pikseli).</summary>
        public GarajDuzen(float ekEn, float ekBoy)
        {
            float o = ekEn / ekBoy, h = Math.Min(1110, Math.Max(866, 1640 / o)), w = h * o; if (w > ResEn) { w = ResEn; h = w / o; } float sag = w > 1815 ? Math.Min(ResX + ResEn, 1815 + (w - 1815) / 2) : 1815 - (1815 - w) * .135f;
            En = w; Boy = h; X = Math.Max(ResX, sag - w); Y = h > 866 ? -(h - 866) * .5f : (866 - h) * .5f; T = Math.Min(1, Math.Max(0, (1815 - w) / 335)); U = ekBoy / h;
        }
        public GarajDuzen Kart(float x) { kart = X + x / U; return this; }
        /// <summary>Alttaki silah ya da öndeki araç seçiliyken görüntü yukarı kayar (şerit altta açılır).</summary>
        public static float SecimKaymasi(char tur, int i) => tur == 's' && (i == 1 || i == 2) ? 170 : tur == 'a' && i == 0 ? 90 : 0;
        public float YKaydir(float kay) => Math.Min(ResY + ResBoy - Boy, Math.Max(ResY, Y + kay));
        /// <summary>Silahın yatay yeri (tasarım pikseli); sağ üstteki rütbe kartına değmez. en: silahın görünen eni, 0 bilinmiyor.</summary>
        public float SilahX(int i, float en = 0) { var s = Silahlar[i]; float x = s.X + s.Kay * T; return i == 3 && kart > 0 ? Math.Min(x, kart - 14 - (en > 0 ? en : s.En) / 2 * SilahKat) : x; }
        public float SilahKat => 1 - .2f * T;
        public float KarakterX => KarX + KarKay * T;
        /// <summary>Boyu verilen karakterin tepesinin ekrandaki yeri (ünvan buraya yazılır).</summary>
        public void Kafa(float boy, float kay, out float x, out float y) { float d = Odak * Goz / (KarY - Cy), h = boy + .1f; x = (KarakterX - X) * U; y = (Cy - (h - Goz) * Odak / d - YKaydir(kay)) * U; }
        /// <summary>Modeller açılmadan önceki dokunma alanı (ekran pikseli).</summary>
        public void Alan(char tur, int i, float kay, out float x, out float y, out float w, out float h)
        {
            float y0 = YKaydir(kay); if (tur == 's') { var s = Silahlar[i]; w = s.En * .9f * SilahKat * U; h = Math.Max(44, 110 * SilahKat * U + w * (float)Math.Abs(Math.Sin(s.Egim * Math.PI / 180)) * .8f); x = (SilahX(i) - X) * U - w / 2; y = (s.Y - y0) * U - h / 2; return; }
            var a = Araclar[i]; w = a.En * U * .86f; h = a.Boy * U * .84f; x = (a.X - X) * U - w / 2; y = (a.Y - a.Boy * .92f - y0) * U;
        }
    }

    /// <summary>Profil garajının 3B sahnesi. Arka planı, silahları, araçları ve karakteri kendisi çizer; ekran yalnız ne dizileceğini söyler.</summary>
    public interface IGarajSahne
    {
        /// <summary>Sahne açıldı, karakter görünüyor.</summary>
        bool Hazir { get; }
        /// <summary>Açar ya da yeni dizilişe geçer. raf: "silah|desen" ×4, arac ×3 ("" boş yer), bicak: bıçak modeli, kim null: kendim, kartX: rütbe kartının sol kenarı.</summary>
        void Diz(string[] raf, string[] arac, string bicak, Ag.OyuncuProfili kim, float kartX);
        /// <summary>Seçilen yer parlar ve görüntü kayar; tur '\0': seçim yok.</summary>
        void Sec(char tur, int i);
        /// <summary>Dokunulan silah ('s') ya da araç ('a'); yok: modeli telefonda değil.</summary>
        bool Dokun(float x, float y, out char tur, out int i, out bool yok);
        bool Kafa(out float x, out float y);
        void Cevir(float dx);
        /// <summary>Sahnenin fotoğrafı (JPEG), altında ad ve rütbe yazılı; olmazsa null.</summary>
        System.Threading.Tasks.Task<byte[]> Foto(string ad, string alt);
        /// <summary>Son fotoğrafın önizleme kimliği (Dugum.Sahne).</summary>
        string FotoKimlik { get; }
        /// <summary>Telefonun paylaşma penceresi; false: bu cihazda yok.</summary>
        bool Paylas(byte[] jpg, string dosyaAdi);
        void Kapat();
    }
}
