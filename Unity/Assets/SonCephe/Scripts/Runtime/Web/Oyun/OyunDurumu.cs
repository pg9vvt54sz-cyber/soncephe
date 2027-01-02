using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Silah yuvası: 0 ve 1 ana silah, 2 tabanca, 3 bıçak.</summary>
    public sealed class SilahYuvasi
    {
        public string id = "", desen = "", durbun = "", kalibre = "", atisModu = "";
        public int mermi, sarjor, yedek;
        /// <summary>Atış modu tekli (düğmenin üstünde "Tekli" yazar, yoksa "Oto").</summary>
        public bool tek;
        public readonly List<string> eklentiler = new List<string>();
        public bool Dolu => id.Length > 0;
    }
    public sealed class CantaSatiri { public string id = "", ad = ""; public int adet; public float agirlik; }
    public sealed class YerEsyasi { public string id = "", ad = "", anahtar = ""; public int adet; public float uzaklik; public bool sandikta, onerilen; }
    /// <summary>Duruma göre çıkan düğme: kapı, bin, in, kaldır, tırman, kapıyı kapat, topa geç…</summary>
    public struct EylemDugmesi { public string id, yazi, simge; }
    public struct IslemCubugu { public string yazi; public float gecen, sure; public bool Acik => sure > 0; }
    public struct OldurmeSatiri { public string olduren, olen, silah, desen; /// <summary>tur: mermi, patlama, arac, bicak… (mac.js 'ol' iletisi) · ulke: iki harfli kod · sayi: benim toplam öldürmem.</summary>
        public string tur, oldurenUlke, olenUlke; public int sayi; public bool kafadan, bayiltma, benOldurdum, benOldum, takimdan; public int metre; }
    public struct IsabetBilgisi { public float hasar; public bool kafadan, oldurdu, bayiltti; public Vector3 konum; /* öldüren desenin rengi (işaretin ışıması); saydamsa yok */ public Color32 renk; }
    public struct SesIzi { public string tur; public Vector3 konum; public float siddet; /// <summary>Sesi çıkaran kişinin numarası + 1; 0: bilinmiyor.</summary>
        public int kisi; }
    public sealed class AracGostergesi
    {
        public int no = -1, koltuk; public string ad = "";
        public float hizKmS, can = 1, yakit = 1, irtifa, topDolma; public int topMermi, patlakLastik; public bool turbo, hava, surucu, topcu;
        public bool Acik => no >= 0;
        /// <summary>tur: motor, araba, tank, helikopter, ucak… (web T.tip) · gorunum: araç görünümünün kimliği · koltukSayisi: koltuk noktaları.</summary>
        public string tur = "", gorunum = ""; public int koltukSayisi = 1, bombaSayisi;
        /// <summary>Tekerlerin yeri: x web'in yanı, y ileri (patlakLastik bitleri bu sıradadır) · gaz: pilotun gazı 0-1.</summary>
        public Vector2[] tekerler = System.Array.Empty<Vector2>(); public float gaz;
        /// <summary>kilitli: bu koltuktan silah kullanılmaz · jet: bomba düğmesi çıkar · siper: üstü kapalı koltuk (nişan düğmesi topla birlikte görünür) · makineliVar: taramalıya geçilebilir · otoHiz: gaz kilitli · muhimmatVar: helikopter/uçak düğmeleri.</summary>
        public bool kilitli, jet, siper, makineliVar, otoHiz;
    }
    /// <summary>Tank topu ya da taret makinelisi (web/top51.js topH). namlu: merminin gerçekten düşeceği yer.</summary>
    public struct TopGostergesi { public bool var, top, hazir, donmez; public int mermi; public float kalanSn, dolum; public Vector3 namlu; }
    /// <summary>Araç üstü taramalı (web/tarama83.js mgK). dolum: şerit değişirken 0-1, değilse -1.</summary>
    public struct TaramaliGostergesi { public bool var, nisanda; public int mermi; public float dolum; }
    /// <summary>Havan ya da obüs başında (web/havan56.js, obus56.js). rol: obüste 0 nişancı, 1 doldurucu · dugme: ateş düğmesinin yazısı.</summary>
    /// <summary>Başında olunan ağır silahın türü; gösterge ve düğmeler buna göre çizilir.</summary>
    public enum AgirTuru : byte { Havan, Obus, Roket, GemiTopu, GemiDumen, GemiGuverte }
    /// <summary>Savaş gemisindeki oyuncunun göstergesi (web/gemi1915.js gosterge). yol: makine telgrafının sırası, dolu: ilk üç yerin doluluk bitleri, dumen: derece (eksi iskele).</summary>
    public sealed class GemiGostergesi { public bool var, dis; public int koltuk, tur, can, hiz, rota, dumen, yol, dolu; public string uyari = ""; public System.Action<int> koltukSec, gazVer; public System.Action disDegis;
        /// <summary>emir: haritadan verilmiş hedef sürüyor · hedef: üstteki sayaç yazısı (boşsa yok) · haritaHedef: dokunulan yere ateş ister, top atılamayacak yerde false · etiketler: görünen gemilerin üstündeki yazılar.</summary>
        public bool emir; public string hedef = ""; public System.Func<Vector3, bool> haritaHedef; public System.Action hedefBirak; public readonly List<GemiEtiketi> etiketler = new List<GemiEtiketi>(); }
    public struct GemiEtiketi { public Vector3 konum; public bool dost; public int metre; }
    public struct HavanGostergesi { public AgirTuru tur; public bool Gemide => var && tur >= AgirTuru.GemiTopu; public bool AtesYok => var && tur >= AgirTuru.GemiDumen; public bool var, obus, durbunde, hazir, isaretVar; public int rol, mermi, enCok; public float uzaklik, yukselis, dolum, yon; public Vector3 isaret; public string dugme; }
    /// <summary>Omuz füzesi (web/fuzeatar52.js). ilerleme: kilitlenme 0-1 · koni: arama açısı (radyan) · uyari: 1 bize kilitlendi, 2 füze geliyor.</summary>
    public struct FuzeGostergesi { public bool acik, durbunde, kilitli, hedefVar, doluyor; public int mermi, uyari; public float ilerleme, koni, uzaklik; public Vector3 hedef; }
    /// <summary>Büyütmesi ayarlanan dürbünün sürgüsü (web/optik.js zmK).</summary>
    public struct BuyutmeAyari { public bool var; public float az, cok, simdi; }
    /// <summary>Haritada gösterilecek nokta: havan, obus, sandik, tasit, kale, hedef… yon Unity y açısıdır.</summary>
    // kaynak: nişan çizgisinin başladığı yer · kenarda: mini haritanın dışındaysa çerçevede gösterilir · kalan, sure: gemi hedefinin sayacı (sn).
    public struct HaritaNoktasi { public string tur, yazi; public Vector3 konum, kaynak; public float yon, kalan, sure; public bool sonuk, benim, dost, dusman, kaynakVar, kenarda; }
    public struct AtlayisGostergesi
    {
        public bool ucakta, dususte, parasutte, atlayabilir; public float irtifa, hizKmS; public int ucaktakiler;
        /// <summary>Paraşüt açılabilir (AÇ düğmesi) · acilSn: kendiliğinden açılmasına kalan, -1: yok · enCokIrtifa: göstergenin tepesi · kapiSn: atlama kapısının açılmasına kalan.</summary>
        public bool acilabilir; public float acilSn, enCokIrtifa, kapiSn, dususHizi;
        /// <summary>Uçağın yolu (dünya x, z), anlık yeri ve yönü. ucakVar: uçak hâlâ havada (haritada çizilir).</summary>
        public bool rotaVar, ucakVar; public Vector2 rotaBas, rotaSon, ucak; public float ucakYon;
        /// <summary>Takımdan izlenen (birlikte atlanan) kişi; -1: yok.</summary>
        public int takipEdilen;
        /// <summary>beklemeSn: uçağa binmeye kalan (bekleme alanında; öteki hâllerde 0) · otoSn: uçaktan kendiliğinden atılmaya kalan · ucakKarti: kuyruk kartı çizilebilir (kamera yerleşti), yeri kartYeri.</summary>
        public float beklemeSn, otoSn; public bool ucakKarti; public Vector3 kartYeri, numaraYeri; public int ucakDeseni;
    }
    public struct BolgeGostergesi { public Vector2 merkez, sonrakiMerkez; public float yaricap, sonrakiYaricap, kalanSn, hasar; public int asama; public bool daraliyor, disarida, var; }

    /// <summary>
    /// Maçın ekrana yansıyan durumu. Yazan: çatışma, araç ve maç akışı. Okuyan: arayüz. Arayüz buraya yazmaz, isteğini IOyunIslem ile yapar.
    /// Değerler çevrim içinde sunucunun yanıtından gelir. Konumlar Unity eksenindedir.
    /// </summary>
    public sealed class OyunDurumu
    {
        /// <summary>Süren maç; lobide null.</summary>
        public static OyunDurumu Aktif;

        public string harita = "", mod = ""; public bool cevrimici, hazir, izliyor;
        public float can = 100, enerji; public bool yarali, sag = true; public float kanSn;
        public int kaskSeviye, yelekSeviye, cantaSeviye; /// <summary>Giyilen kamuflaj: 0 yok, 1 toprak, 2 yeşil.</summary>
        public int kamuflaj; public float kaskDayanim, yelekDayanim, cantaDolu, cantaKapasite;
        public string cantaGorunum = "";
        public readonly SilahYuvasi[] yuvalar = { new SilahYuvasi(), new SilahYuvasi(), new SilahYuvasi(), new SilahYuvasi() };
        /// <summary>Eldeki yuva; -1: el boş, 4: bomba, 5: sis.</summary>
        public int secili = -1;
        public int bomba, sis; public bool bombaHazir;
        public bool nisanda, durbunde, tekrarDoluyor; public float durbunBuyutme = 1, sacilma, dolum;
        /// <summary>Nişangâhın altında düşman var.</summary>
        public bool dusmanUstunde; public float hedefUzaklik;
        public IslemCubugu islem;
        /// <summary>Ateşkes sayacı (web/ates145.js): kalan sn, 0 yok · herkes: "ATEŞKES · Kimse kimseyi vuramaz · silahını topla", değilse "KORUMA · Kimse seni vuramaz, sen de vuramazsın · silahını topla".</summary>
        public float ateskesSn; public bool ateskesHerkes;
        public readonly AracGostergesi arac = new AracGostergesi(); public AtlayisGostergesi atlayis; public BolgeGostergesi bolge;
        public int sagKalan, oldurme; public double sureSn;
        public Vector3 konum; public float yon;
        public TopGostergesi top; public TaramaliGostergesi taramali; public HavanGostergesi havan; /// <summary>Savaş gemisi; kurulu silahların ortak dürbünü (null: yok).</summary>
        public readonly GemiGostergesi gemi = new GemiGostergesi(); public SonCephe.Web.Surus.Nisan15 nisan; public FuzeGostergesi fuze; public BuyutmeAyari buyutme;
        /// <summary>Kırmızı bölge ya da hava hücumu: merkez (x, z), yarıçap; yaricap 0: yok.</summary>
        public Vector3 kirmiziBolge;
        /// <summary>El dürbünü açık · suda: çömel/yat dalar, zıpla çıkar · yumrukta: elde silah yok.</summary>
        public bool elDurbunu, suda, geceGorusu, geceGorusuVar;
        /// <summary>Nişangâh boşluğu için web'deki spread() değeri (radyan); NaN: sacilma kullanılır.</summary>
        public float nisangahAcikligi = float.NaN;
        public readonly List<HaritaNoktasi> haritaNoktalari = new List<HaritaNoktasi>(); public int haritaSurumu;

        public readonly List<CantaSatiri> canta = new List<CantaSatiri>(); public readonly List<YerEsyasi> yakinda = new List<YerEsyasi>();
        public readonly List<EylemDugmesi> eylemler = new List<EylemDugmesi>();
        /// <summary>Açık ölüm/yardım sandığı: başlığı (kapalıysa boş) ve eşyaları. Almak: Al(anahtar) · kapatmak: Eylem("sandik_kapat").</summary>
        public string sandikAdi = "", sandikDeseni = ""; public readonly List<YerEsyasi> sandikta = new List<YerEsyasi>(); public int sandikSurumu;
        /// <summary>Çanta, yuva, yakındaki eşya ya da eylem listesi değişince artar; arayüz yalnız o zaman yeniden çizer.</summary>
        public int esyaSurumu, yakinSurumu, eylemSurumu;

        /// <summary>Hasar aldım: miktar ve geldiği yön (Unity y açısı; yönsüzse NaN).</summary>
        public event Action<float, float> HasarAldim; public event Action<IsabetBilgisi> Isabet; public event Action<OldurmeSatiri> Oldurme;
        public event Action<string, float> Duyuru; public event Action<SesIzi> SesDuyuldu;

        /// <summary>Çantaya eşya girdi: kimliği ve adedi ("aldın" bildirimi, 1,6 sn).</summary>
        public event Action<string, int> EsyaAlindi; public void AlindiYaz(string id, int adet) { if (EsyaAlindi != null) EsyaAlindi(id, adet); }

        public void HasarYaz(float miktar, float yonu) { if (HasarAldim != null) HasarAldim(miktar, yonu); }
        public void IsabetYaz(IsabetBilgisi b) { if (Isabet != null) Isabet(b); }
        public void OldurmeYaz(OldurmeSatiri s) { if (Oldurme != null) Oldurme(s); }
        public void DuyuruYaz(string yazi, float sn = 3) { if (Duyuru != null) Duyuru(yazi, sn); }
        public void SesYaz(SesIzi s) { if (SesDuyuldu != null) SesDuyuldu(s); }
    }

    /// <summary>Arayüzün maçtan istedikleri. Ateş, nişan, zıplama gibi basılı düğmeler buradan değil KontrolMantigi.Dugme'den geçer.</summary>
    public interface IOyunIslem
    {
        void YuvaSec(int yuva); void Doldur(); void AtisModu(); void DurbunDegistir(string id);
        void EsyaKullan(string id); void IslemIptal();
        void Al(string anahtar); void Birak(string id, int adet); void YuvaBirak(int yuva);
        void EklentiTak(string id, int yuva); void EklentiSok(string id, int yuva); void YuvaDegis(int a, int b);
        void Eylem(string id);
        void Atla(); void ParasutAc();
        void KoltukDegis(int koltuk); void AracIn(); void Korna(bool basili); void Turbo(bool basili);
        void Jest(string id); void HaritaIsareti(Vector3? yer); void MactanCik();
    }
}
