using System;

namespace SonCephe.Web.Oyun
{
    public enum AkisHali { Acilis, Kapi, Lobi, Yukleme, Oyun, Hata }

    /// <summary>Akışın yaptırdığı işler. Unity'de UygulamaAkisi, sınamada düz bir sınıf yerine getirir.</summary>
    public interface IAkisIsleri
    {
        /// <summary>Giriş ekranını açar (yazi: üstte kısa bildirim ya da null).</summary>
        void KapiAc(string yazi);
        void LobiAc(string yazi);
        /// <summary>Oyun sahnesini yükler ve kurar; bitince AkisMakinesi.Kuruldu(nesil, hata) çağrılır.</summary>
        void SahneKur(int nesil, bool egitim);
        void OyunBasladi();
        /// <summary>Yükleme ekranında hata: TEKRAR DENE ve LOBİYE DÖN.</summary>
        void HataGoster(string yazi);
        /// <summary>Maçı bırakır (Mac.Birak): sürüyorsa sunucuya ayrıldığı bildirilir.</summary>
        void MacBirak();
        /// <summary>Süren maça sormadan döner (Eslesme.Don).</summary>
        void MacaDon();
        /// <summary>Uygulama maç ortasında kapanırsa bilinsin diye saklanan maç numarası; 0: yok.</summary>
        long KayitliMac { get; set; }
    }

    /// <summary>
    /// Uygulamanın akışı: açılış → giriş → lobi → yükleme → oyun → lobi. Unity'den bağımsızdır; bütün geçişler buradan geçer.
    /// Her sahne kurulumunun bir numarası (nesil) vardır: yarıda bırakılan kurulumun geç gelen sonucu yok sayılır.
    /// </summary>
    public sealed class AkisMakinesi
    {
        readonly IAkisIsleri I;
        public AkisHali Hal { get; private set; } = AkisHali.Acilis;
        public bool Oturum { get; private set; }
        /// <summary>Yüklenen ya da oynanan sahne sunucusuz Eğitim'dir.</summary>
        public bool Egitim { get; private set; }
        public int Nesil { get; private set; }
        /// <summary>Hal değişti.</summary>
        public event Action<AkisHali> Degisti;
        /// <summary>Oyun sahnesi var ya da kuruluyor.</summary>
        public bool Oyunda => Hal == AkisHali.Yukleme || Hal == AkisHali.Oyun || Hal == AkisHali.Hata;
        /// <summary>Kendiliğinden gelen (takım liderinin başlattığı, özel oda) maç kabul edilir mi.</summary>
        public bool MacAlir => Hal == AkisHali.Lobi || Hal == AkisHali.Kapi;

        public AkisMakinesi(IAkisIsleri i) { I = i; }
        void Yaz(AkisHali h) { if (Hal == h) return; Hal = h; var e = Degisti; if (e != null) e(h); }

        /// <summary>İçerik hazır: giriş ekranı açılır.</summary>
        public void HazirlikBitti() { if (Hal != AkisHali.Acilis) return; Yaz(AkisHali.Kapi); I.KapiAc(null); }

        /// <summary>Oturum açıldı. true: lobi ekranı şimdi açılsın; false: oyun sahnesi açık, lobi sonra gelecek.</summary>
        public bool OturumAcildi() { Oturum = true; if (Oyunda) return false; Yaz(AkisHali.Lobi); return true; }

        /// <summary>Çıkış yapıldı, oturum sona erdi (başka cihaz, yeni sürüm) ya da sunucu değişti: giriş ekranına dönülür. İnternetin kopması oturumu bitirmez, Eğitim'i de etkilemez.</summary>
        public void OturumBitti()
        {
            Oturum = false; if (Hal == AkisHali.Acilis || Hal == AkisHali.Kapi) return;
            if (Oyunda) { Nesil++; if (!Egitim) I.MacBirak(); Egitim = false; Yaz(AkisHali.Kapi); I.KapiAc(null); return; }
            Yaz(AkisHali.Kapi); // giriş ekranını oturum yönetimi kendisi öne alır
        }

        /// <summary>Sunucu maça aldı (ya da izlenen maç açıldı).</summary>
        public bool MacBasladi(long no, bool seyirci) { if (!MacAlir) return false; if (!seyirci) I.KayitliMac = no; Kur(false); return true; }
        /// <summary>Sunucusuz Eğitim: giriş ekranından da lobiden de açılır.</summary>
        public bool EgitimIste() { if (Hal != AkisHali.Kapi && Hal != AkisHali.Lobi) return false; Kur(true); return true; }
        void Kur(bool egitim) { Egitim = egitim; Nesil++; Yaz(AkisHali.Yukleme); I.SahneKur(Nesil, egitim); }

        /// <summary>Sahne kurulumu bitti. hata null: oldu; boş: kurulum yarıda bırakıldı; dolu: gösterilecek yazı.</summary>
        public void Kuruldu(int nesil, string hata)
        {
            if (nesil != Nesil || Hal != AkisHali.Yukleme || hata != null && hata.Length == 0) return;
            if (hata == null) { Yaz(AkisHali.Oyun); I.OyunBasladi(); } else { Yaz(AkisHali.Hata); I.HataGoster(hata); }
        }
        public void TekrarDene() { if (Hal == AkisHali.Hata) Kur(Egitim); }

        /// <summary>Maçın sahnesi kurulurken maç kapandı (sunucu bitirdi, izleme koptu). Oyun içindeyken bunu arayüz gösterir.</summary>
        public void MacKapandi(string yazi) { if (!Egitim && (Hal == AkisHali.Yukleme || Hal == AkisHali.Hata)) LobiyeDon(yazi); }

        /// <summary>Lobiye (oturum yoksa giriş ekranına) dönülür.</summary>
        public void LobiyeDon(string yazi)
        {
            if (!Oyunda) return; bool mac = !Egitim; Nesil++; Egitim = false; if (mac) { I.KayitliMac = 0; I.MacBirak(); }
            if (Oturum) { Yaz(AkisHali.Lobi); I.LobiAc(yazi); } else { Yaz(AkisHali.Kapi); I.KapiAc(yazi); }
        }

        /// <summary>Girişte süren bir maç bulundu. Uygulama o maçın ortasında kapanmışsa sormadan dönülür (true); değilse oyuncuya sorulur.</summary>
        public bool DonusOnerisi(long no) { if (!MacAlir || no == 0 || I.KayitliMac != no) return false; I.MacaDon(); return true; }
    }
}
