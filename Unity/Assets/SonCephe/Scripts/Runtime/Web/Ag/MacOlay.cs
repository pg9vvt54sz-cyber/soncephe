using System;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    // Maç sunucusunun olayları. Konum ve yönler Unity eksenindedir; kişi numarası -1: kimse/alan.

    public struct MacSayim { public int Sag, SagGercek, Takim; }
    /// <summary>Bekleme alanı: gerçek oyuncu, bot sayısı ve kalan süre.</summary>
    public struct MacBekleme { public int Gercek, Bot; public double Kalan; }
    /// <summary>Kendi canım (sunucunun hesabı).</summary>
    public struct CanOlayi
    {
        public float Can; public int Enerji, Zirh, KaskSeviyesi, KaskDayanimi; public bool Yarali; public int Kan;
        /// <summary>Bu iletiyi doğuran hasar; 0: hasar değil (iyileşme, zırh).</summary>
        public float Hasar; public string HasarTuru; public bool YerVar; public Vector3 VuranYeri;
    }
    public struct BayilmaOlayi { public int Kisi, Vuran, Silah; public string Tur; }
    public struct KaldirmaOlayi { public int Kisi, Kaldiran; }
    public struct OlumOlayi
    {
        public int Kisi, Olduren, Silah, SandikSilahi; public string Tur; public bool Kafadan; public Vector3 Konum;
        /// <summary>Ölenin sandığının deseni ve öldürenin efekt kodu.</summary>
        public string SandikDeseni, Efekt;
        /// <summary>Çanakkale: ölen ben isem yeniden doğacağım (sunucu/can55.js).</summary>
        public bool Donecek;
        /// <summary>Ölen botun sandık numarası: ikinci canında kişi numarası + 1000 (mac.js olum sn).</summary>
        public int SandikNo;
    }
    /// <summary>Kendi atışımın sunucuca onaylanan sonucu.</summary>
    public struct IsabetOlayi { public float Hasar; public bool Kafadan, Oldurdu, Bayiltti; public int Metre; }
    public struct TepkiOlayi { public int Kisi, Yon, Hasar; }
    public struct KisiMetni { public int Kisi; public string Deger; }
    public struct KisiDegeri { public int Kisi, Deger; }
    public struct KisiNoktasi { public int Kisi, Ek; public Vector3 Konum; }
    public struct MacYazisi { public int Kisi, TakimNo; public string Ad, Metin; }
    public struct EsyaAlindi { public string Id; public int Kisi; public bool Elle; public int Adet; }
    public struct AtilanBomba { public int Kisi; public Vector3 Konum, Hiz; public bool Sis; }
    public struct PatlamaOlayi { public int No; public Vector3 Konum; public float Yaricap; public bool Bombardiman; }
    public struct YardimUcagi { public int No; public Vector3 Hedef; public float Yon, GecenSn; }
    public struct DusenBomba { public Vector3 Konum; public float Sn; }
    /// <summary>Çanakkale uzak top ateşi: yay başı, ilk hız, uçuş süresi ve düştüğü yer.</summary>
    public struct SahraMermisi { public int No; public Vector3 Baslangic, Hiz, Hedef; public float Sn; }
    /// <summary>Dolu: 0 boş (mermi elle istenir), 1 dolu, 2 dolduruluyor; -1 bu iletide yok.</summary>
    public struct HavanDurumu { public int No, Kullanan, Mermi, Dolu; public float NisanYonu, Uzaklik; }
    public struct HavanAtisi { public int No, Kullanan, Mermi; public string MermiNo; public float NisanYonu, Uzaklik, HedefY; }
    public struct ObusDurumu { public int No, Nisanci, Doldurucu, Mermi, Dolu; }
    public struct ObusNisani { public int No; public float Yon, Egim; }
    public struct ObusAtisi { public int No, Nisanci, Mermi; public string MermiNo; public float Yon, Egim; }
    /// <summary>Geminin anlık hâli; web ekseni, radyan (web/gemi1915.js gmS, gmG). BatmaSn eksiyse bu iletide yoktur.</summary>
    public struct GemiDurumu { public int No, Can, Hal; public bool Sig; public double X, Z, Yon, Hiz, Donus, Gaz, Dumen, BatmaSn; }
    public struct GemiNisani { public int No, Kule; public double Yon, Egim; }
    public struct GemiDolumu { public int No, Kule, Mermi; public double DolmaSn; }
    /// <summary>Kule salvosu: kimlikler ve her merminin çıkış yeri ile hızı [x, y, z, vx, vy, vz] (web ekseni).</summary>
    public struct GemiAtisi { public int No, Kule, Atan, Mermi; public double Yon, Egim; public string[] Kimlik; public double[][] Yol; }
    public struct GemidenInis { public int No; public Vector3 Konum; /// <summary>bat: gemi battı, dustu: düştü, boş: kendi indi.</summary>
        public string Neden; }
    /// <summary>Vurduğun gemi: aldığı isabet, kullanılmaz olduğu sayı ve kalan gövde (%).</summary>
    public struct GemiIsabeti { public int No, Isabet, EnCok, Can; }
    /// <summary>Geminin yanan yerleri (gmY): gemi ekseninde [x, y, z, boy].</summary>
    public struct GemiYangini { public int No, Isabet, Can; public double[][] Yanan; }
    /// <summary>Haritadan verilen hedef (gmH, yalnız mürettebata). Durum 1: kule dönüyor ya da doluyor, Sn atışa kalan · 2: atıldı, Sn varışa kalan, Kalan ikiz atış · 0: bitti, Neden bitti, iptal, aci, muh ya da sure.</summary>
    public struct GemiHedefi { public int No, Durum, Kalan, Veren; public double X, Z, Sn; public string Neden; }
    public struct RoketDurumu { public int No, Kullanan, Mermi, Dolu; }
    public struct RoketNisani { public int No; public double Yon, Egim; }
    public struct RoketAtisi { public int No, Kullanan, Mermi; public string Kimlik; public double[] Yol; }
    /// <summary>Sandıktan bomba: Adet 0 ise neden dolu, bos, bekle ya da uzak.</summary>
    public struct BombaAlindi { public int Sandik, Adet, Stok; public string Neden; }
    public struct MermiPatladi { public string MermiNo; public Vector3 Konum; public float Yaricap; }
    public struct FuzeAtisi { public int No, Atan, HedefArac; public Vector3 Konum, Yon; }
    public struct AracAtisi { public int Arac, Atan; public Vector3 Konum, Yon; }
    public struct AracDegeri { public int Arac, Deger; }
    public struct AracMermisi { public int Arac, Mermi; public float DolmaMs; }
    public struct AracYeri { public int Arac; public Vector3 Konum; public float Yon; }
    public struct BinmeSonucu { public bool Oldu; public int Arac, Koltuk; /// <summary>Olmadıysa neden: yakit, dolu, kale.</summary>
        public string Neden; }
    /// <summary>Kapı: 0 kapalı, 1 ve 2 iki yana açık, 3 kırık (web/kapi50.js).</summary>
    public struct KapiDegisimi { public int Kapi, Durum, Kisi; }
    public struct TakipDevri { public string Gid; /// <summary>İstek geldi: yanıt süresi. 0: istek geçersizleşti ya da sonuç.</summary>
        public int Sn; /// <summary>'' , bekle, red, sure, iptal.</summary>
        public string Durum; public bool Oldu; }
    public struct AteskesOlayi { public float KalanSn; public bool AtisSerbest; }
    public struct IzlenenUye { public int Kisi, Can, Oldurme, TakimNo; public bool Sag, Yarali; }
    /// <summary>Elendikten sonra izlenen takım; Uyeler null: izlenecek takım kalmadı. Neden 1 bizi öldüren, 2 onları öldüren, 3 başka takım.</summary>
    public sealed class IzlenenTakim { public int Takim, Neden, Kisi; public IzlenenUye[] Uyeler; }

    // ---- Çanakkale: yeniden doğma
    public struct CanSayisi { public int Kalan; public bool Kapandi; }
    public struct DogmaOlayi { public int Kisi; public Vector3 Konum; public bool Yerde; }
    public struct RevirdenCikis { public int KalanCan; public Vector3 Konum; public float Yon; /// <summary>Elinde doğduğu silah ("UMP", "Uzi"; yoksa boş), şarjörü ve yedeği.</summary>
        public string Silah; public int Sarjor, Yedek; }

    // ---- Çanakkale: karargâh
    public struct KaleAlinma { public int Takim; public float Oran; public bool Cekisme; }
    /// <summary>Ortaklık isteğimin yanıtı: gitti, red, sure, dolu, bekle, erken, kilit, dustu, kabul…</summary>
    public struct KaleYaniti { public int Durum; public string Neden, Ad; public int Sn; }
    /// <summary>Destek daveti (Son boş) ya da davetin sonu (Son: sure, gecti, dolu, dustu, kilit…).</summary>
    public struct KaleDaveti { public string Ad, Son; public int Destek, Sn; }
    public struct KaleCagrisi { public int Bekleyen, Destek, Sayi; public string Bitis; }
    public struct KaleIstegi { public int Takim, Yasayan, Sn; public string Ad; }
    /// <summary>Karargâha giden yön: 16 dilim (web ekseni) ve bina içindeyken kat farkı.</summary>
    public struct KaleYonu { public float Yon; public int Kat; }

    // ---- Arena ve Ambar
    /// <summary>Faz: bekle, don, oyna, ara, son.</summary>
    public struct ArenaFazi { public string Faz; public double Kalan, MacKalan; public int MacSn, Tur, TurSayisi, Savunan, Hedef, Skor0, Skor1, Sag0, Sag1; }
    /// <summary>Durum: 0 bağlı, 1 bot, 2 kopuk.</summary>
    public struct ArenaSatiri { public int Kisi, Takim, Oldurme, Olum, Durum; public bool Sag; }
    /// <summary>Neden: eller, berabere, sure, sureSag, amHedef, amSure, amBer ya da turu bitiren neden.</summary>
    public struct ArenaSonucu { public int Kazanan, Skor0, Skor1, Yildiz, YildizOldurme; public string Neden; public bool MacBitti, YariBitti; }
    /// <summary>Kendi doğuşum: yer, yön ve elimdekiler.</summary>
    public struct ArenaDogusu { public bool Sag; public Vector3 Konum; public float Yon; public string Uzun, Uzun2; public int Bomba, Sis, Taraf; }
    public struct ArenaSilahi { public bool Oldu; public string Silah, Uzun, Neden; public int Bomba, Sis; }
    public struct AmbarMasasi { public string Id, Silah; public int Adet; }

    /// <summary>Takım arkadaşının maç sonu satırı.</summary>
    public struct TakimSonucu { public int Kisi, TakimNo, Oldurme, Olum, Kademe; public string Gid, Ad; public double Hasar, YasamaSn; public bool Sag, Ayrildi; }

    /// <summary>Kişisel maç sonucu: XP, kademe ve RP yalnız sunucudan gelir.</summary>
    public sealed class MacSonucu
    {
        public bool Kazandi, Berabere, OzelOda, Puansiz, Fpp, Arena, Ayrildi;
        public int Yer, YasayanKisi, Gercek, Bot, TakimSayisi, TakimBoyu, Oldurme, GercekOldurme, KafadanOldurme, Olum, KurtarilanRehine, Kaldirma, YasamaSn, Xp;
        public double Hasar, GercekHasar;
        public string Harita = "", Tarih = "", KademeModu = "", AcilanCerceve;
        /// <summary>Kademe puanı: önce, sonra, fark; kademe önce ve sonra. Puansızsa fark 0.</summary>
        public int PuanOnce, PuanSonra, PuanFarki, KademeOnce, KademeSonra;
        /// <summary>Kademe puanını kısan nedenler: tekrar, az, kisa (sunucu/rank.js).</summary>
        public string[] Kisintilar = Array.Empty<string>();
        /// <summary>Kazanılan RP dökümü (ad, puan).</summary>
        public (string ad, int rp)[] RpDokumu = Array.Empty<(string, int)>();
        /// <summary>Arena skoru: biz, onlar.</summary>
        public int[] Skor = Array.Empty<int>();

        internal static MacSonucu Coz(JsonDeger m) => new MacSonucu
        {
            Kazandi = m["won"].Evet, Berabere = m["ber"].Evet, OzelOda = m["oda"].Evet, Puansiz = m["puansiz"].Evet, Fpp = m["fp"].Evet, Arena = m["arena"].Evet, Ayrildi = m["terk"].Evet, Yer = m["place"].Tam(), YasayanKisi = m["kisi"].Tam(),
            Gercek = m["g"].Tam(), Bot = m["b"].Tam(), TakimSayisi = m["takim"].Tam(), TakimBoyu = m["boy"].Tam(), Oldurme = m["kills"].Tam(), GercekOldurme = m["gk"].Tam(), GercekHasar = m["gd"].Sayi(), KafadanOldurme = m["z"].Tam(), Olum = m["olum"].Tam(),
            KurtarilanRehine = m["reh"].Tam(), Kaldirma = m["kal"].Tam(), YasamaSn = m["surv"].Tam(), Xp = m["xp"].Tam(), Hasar = m["dmg"].Sayi(), Harita = m["hr"].Metin(), Tarih = m["d"].Metin(), KademeModu = m["rm"].Metin(), AcilanCerceve = m["cy"].Metin(null),
            PuanOnce = m["kp0"].Tam(), PuanSonra = m["kp1"].Tam(), PuanFarki = m["kpd"].Tam(), KademeOnce = m["kn0"].Tam(), KademeSonra = m["kn1"].Tam(), RpDokumu = m["rpB"].Liste(x => (x[0].Metin(), x[1].Tam())), Skor = m["skor"].Tamlar(), Kisintilar = m["kis"].Metinler()
        };
    }
}
