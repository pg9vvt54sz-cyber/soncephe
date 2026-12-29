using System;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>Hatanın oyuncuya ne diyeceğimizi belirleyen türü (web karşılığı uygulama/ortak/guncelle.js GuncelleHatasi).</summary>
    public enum HataTuru { Ag, Dosya, Disk, Liste, Durduruldu }

    public sealed class GuncellemeHatasi : Exception
    {
        public readonly HataTuru Tur;
        public GuncellemeHatasi(HataTuru tur, string mesaj, Exception ic = null) : base(mesaj, ic) { Tur = tur; }

        /// <summary>Oyuncuya gösterilecek cümle.</summary>
        public static string Yazi(Exception e)
        {
            if (!(e is GuncellemeHatasi h)) return "İçerik güncellenemedi. Biraz sonra yeniden dene.";
            switch (h.Tur)
            {
                case HataTuru.Ag: return "Bağlantı kurulamadı. İnen kısım saklandı, kaldığı yerden sürer.";
                case HataTuru.Disk: return "Telefonda yeterli yer yok. Biraz yer açıp yeniden dene.";
                case HataTuru.Durduruldu: return "İndirme duraklatıldı.";
                case HataTuru.Liste: return "Sunucudaki içerik listesi okunamadı. Oyun telefondaki içerikle sürer.";
                default: return "Dosya sunucudakiyle aynı değil. Oyunu kapatıp açtıktan sonra yeniden dene.";
            }
        }
    }
}
