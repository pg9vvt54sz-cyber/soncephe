using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Profil sayfasının ölçüleri: 1844 × 853'lük tasarım pikseli. Solda dört raflı silah dolabı, ortada karakter, sağda kimlik kartı ve kaide üstünde araç; başkasının profilinde arkada ikinci bir araç durur.
    /// Dolap sola, kart ve araç sağa dayanır; ekran eni değişince araları açılır ya da daralır. Ekran da 3B sahne de aynı hesabı kullanır.
    /// </summary>
    public sealed class GarajDuzen
    {
        /// <summary>Odak (tasarım pikseli), göz yüksekliği (m) ve ufuk noktası.</summary>
        public const float Odak = 2600, Goz = .918f, Cx = 922, Cy = 430;
        /// <summary>Kaidenin üst yüzü (m).</summary>
        public const float KaideH = .07f;
        public struct SilahYeri { public float Y, En, Boy, Uzak; }
        public struct AracYeri { public float X, Y, Don, En, Boy, Motor, Kx, Ky, Kk; }
        /// <summary>Dolabın dört rafı, yukarıdan aşağı.</summary>
        public static readonly SilahYeri[] Silahlar = { new SilahYeri { Y = 262, En = 370, Boy = 118, Uzak = 7 }, new SilahYeri { Y = 413, En = 370, Boy = 118, Uzak = 7 }, new SilahYeri { Y = 562, En = 370, Boy = 118, Uzak = 7 }, new SilahYeri { Y = 701, En = 370, Boy = 108, Uzak = 7 } };
        // öndeki araç, arkadaki araç; Kx, Ky, Kk: kaidenin ortası ve ölçeği
        static readonly AracYeri[] Benim = { new AracYeri { X = 1482, Y = 697, Don = -.72f, En = 700, Boy = 232, Motor = .62f, Kx = 1463, Ky = 702, Kk = 1.114f } }, Baskasi = { new AracYeri { X = 1500, Y = 680, Don = -.72f, En = 660, Boy = 214, Motor = .6f, Kx = 1481, Ky = 683, Kk = 1 }, new AracYeri { X = 1118, Y = 578, Don = -.72f, En = 340, Boy = 142, Motor = .5f, Kx = 1107, Ky = 582, Kk = .44f } };
        const float SilahX0 = 302;
        /// <summary>Karakterin bastığı yer; başının üstünde ünvan kartı varsa biraz geride durur, kart üst çubuğun altına sığar.</summary>
        public readonly float KarY = 755; public const float UnvanEn = 270;

        public readonly float X, Y, En, Boy, U, SolKay, SagKay, KarakterX; public readonly bool Baska; public readonly AracYeri[] Araclar;
        public GarajDuzen(ArayuzYonetici y, bool baska, bool unvan) : this(new LobiOlcu(y), baska, unvan) { }
        public GarajDuzen(in LobiOlcu o, bool baska, bool unvan)
        {
            if (unvan) KarY = 700;
            U = o.K; Baska = baska; En = o.En / U; Boy = o.Boy / U; X = Cx - En / 2; Y = -(Boy - 853) * .5f; SolKay = X + o.Sol / U - 42; SagKay = X + En - Math.Max(o.Sag / U, 46) - 1776;
            float a = 544 + SolKay, b = 1240 + SagKay; KarakterX = a + (b - a) * (baska ? .37f : .42f); var s = baska ? Baskasi : Benim; Araclar = new AracYeri[s.Length]; for (int i = 0; i < s.Length; i++) { var v = s[i]; float k = i == 0 ? SagKay : Math.Max(SagKay, KarakterX + 300 - v.X); v.X += k; v.Kx += k; Araclar[i] = v; }
        }
        /// <summary>Seçim şeridi altta açılınca seçilen yer görünsün diye görüntü yukarı kayar.</summary>
        public static float SecimKaymasi(char tur, int i) => tur == 's' ? i == 2 ? 130 : i == 3 ? 275 : 0 : tur == 'a' ? i == 0 ? 245 : 120 : 0;
        /// <summary>Resimle çizilen karakterin boyu (sahne yokken).</summary>
        public float KarBoy => 655 * (KarY - Cy) / (755 - Cy);
        public float YKaydir(float kay) => Y + kay;
        public float SilahX => SilahX0 + SolKay;
        /// <summary>Boyu verilen karakterin tepesinin ekrandaki yeri.</summary>
        public void Kafa(float boy, float kay, out float x, out float y) { float d = Odak * Goz / (KarY - Cy), h = boy + .1f; x = (KarakterX - X) * U; y = (Cy - (h - Goz) * Odak / d - YKaydir(kay)) * U; }
        /// <summary>Modeller açılmadan önceki dokunma alanı (ekran pikseli).</summary>
        public void Alan(char tur, int i, float kay, out float x, out float y, out float w, out float h)
        {
            float y0 = YKaydir(kay); if (tur == 's') { var s = Silahlar[i]; w = 440 * U; h = 140 * U; x = (SilahX - X) * U - w / 2; y = (s.Y - y0) * U - h / 2; return; }
            var a = Araclar[i]; w = a.En * U * .9f; h = a.Boy * U * .9f; x = (a.X - X) * U - w / 2; y = (a.Y - a.Boy * .9f - y0) * U;
        }
    }

    /// <summary>Profil garajının 3B sahnesi. Arka planı, silahları, araçları ve karakteri kendisi çizer; ekran yalnız ne dizileceğini söyler.</summary>
    public interface IGarajSahne
    {
        /// <summary>Sahne açıldı, karakter görünüyor.</summary>
        bool Hazir { get; }
        /// <summary>Açar ya da yeni dizilişe geçer. raf: "silah|desen" ×4, arac ×3 ("" boş yer; kendi profilimde yalnız ilki, başkasında ilk ikisi görünür), bicak: bıçak modeli, kim null: kendim.</summary>
        void Diz(string[] raf, string[] arac, string bicak, Ag.OyuncuProfili kim);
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
