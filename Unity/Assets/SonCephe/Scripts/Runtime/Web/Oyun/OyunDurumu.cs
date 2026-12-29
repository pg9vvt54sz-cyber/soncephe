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
        public readonly List<string> eklentiler = new List<string>();
        public bool Dolu => id.Length > 0;
    }
    public sealed class CantaSatiri { public string id = "", ad = ""; public int adet; public float agirlik; }
    public sealed class YerEsyasi { public string id = "", ad = "", anahtar = ""; public int adet; public float uzaklik; public bool sandikta, onerilen; }
    /// <summary>Duruma göre çıkan düğme: kapı, bin, in, kaldır, tırman, kapıyı kapat, topa geç…</summary>
    public struct EylemDugmesi { public string id, yazi, simge; }
    public struct IslemCubugu { public string yazi; public float gecen, sure; public bool Acik => sure > 0; }
    public struct OldurmeSatiri { public string olduren, olen, silah, desen; public bool kafadan, bayiltma, benOldurdum, benOldum, takimdan; public int metre; }
    public struct IsabetBilgisi { public float hasar; public bool kafadan, oldurdu, bayiltti; public Vector3 konum; }
    public struct SesIzi { public string tur; public Vector3 konum; public float siddet; }
    public sealed class AracGostergesi
    {
        public int no = -1, koltuk; public string ad = "";
        public float hizKmS, can = 1, yakit = 1, irtifa, topDolma; public int topMermi, patlakLastik; public bool turbo, hava, surucu, topcu;
        public bool Acik => no >= 0;
    }
    public struct AtlayisGostergesi { public bool ucakta, dususte, parasutte, atlayabilir; public float irtifa, hizKmS; public int ucaktakiler; }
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
        public int kaskSeviye, yelekSeviye, cantaSeviye; public float kaskDayanim, yelekDayanim, cantaDolu, cantaKapasite;
        public string cantaGorunum = "";
        public readonly SilahYuvasi[] yuvalar = { new SilahYuvasi(), new SilahYuvasi(), new SilahYuvasi(), new SilahYuvasi() };
        /// <summary>Eldeki yuva; -1: el boş, 4: bomba, 5: sis.</summary>
        public int secili = -1;
        public int bomba, sis; public bool bombaHazir;
        public bool nisanda, durbunde, tekrarDoluyor; public float durbunBuyutme = 1, sacilma, dolum;
        /// <summary>Nişangâhın altında düşman var.</summary>
        public bool dusmanUstunde; public float hedefUzaklik;
        public IslemCubugu islem;
        public readonly AracGostergesi arac = new AracGostergesi(); public AtlayisGostergesi atlayis; public BolgeGostergesi bolge;
        public int sagKalan, oldurme; public double sureSn;
        public Vector3 konum; public float yon;

        public readonly List<CantaSatiri> canta = new List<CantaSatiri>(); public readonly List<YerEsyasi> yakinda = new List<YerEsyasi>();
        public readonly List<EylemDugmesi> eylemler = new List<EylemDugmesi>();
        /// <summary>Çanta, yuva, yakındaki eşya ya da eylem listesi değişince artar; arayüz yalnız o zaman yeniden çizer.</summary>
        public int esyaSurumu, yakinSurumu, eylemSurumu;

        /// <summary>Hasar aldım: miktar ve geldiği yön (Unity y açısı; yönsüzse NaN).</summary>
        public event Action<float, float> HasarAldim; public event Action<IsabetBilgisi> Isabet; public event Action<OldurmeSatiri> Oldurme;
        public event Action<string, float> Duyuru; public event Action<SesIzi> SesDuyuldu;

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
