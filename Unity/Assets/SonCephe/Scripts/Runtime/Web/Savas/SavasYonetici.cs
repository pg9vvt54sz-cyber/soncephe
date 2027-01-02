using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Esya;
using SonCephe.Performance;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Bir maçın ya da Eğitim'in savaş kökü: yerel oyuncu, ağdaki kişiler, mermi, bomba, sis, füze, eşya, sandık, dürbün ve efektler tek yerden yürür. Çevrim içinde can, öldürme ve eşya yalnız sunucudan gelir (Mac olayları), çevrim dışında (mac null) Eğitim kuralları işler.
    /// Kurma: Olustur(...) → Hazirla() → Basla(). Hareket yöneticisinden (−40) sonra, arayüzden önce çalışır.
    /// </summary>
    [DefaultExecutionOrder(-30)]
    public sealed partial class SavasYonetici : MonoBehaviour
    {
        public static SavasYonetici Aktif { get; private set; }
        public OyuncuHareket oyuncu; public Ag.Mac mac; public OyunDurumu durum; public OyuncuSavas oyuncuSavas; public BombaYonetici bomba; public FuzeYonetici fuze; public OlumSandiklari sandik; public YardimSandiklari yardim; public YerEsyalari yer;
        public readonly MermiYonetici mermi = new MermiYonetici(); public Poligon poligon; /// <summary>Yalnız Eğitim'de dolu.</summary>
        public EgitimSavas egitimSavas; public readonly DusmanIsaretleri isaret = new DusmanIsaretleri(); public readonly CesetYonetici ceset = new CesetYonetici(); public readonly DusenSilahlar dusen = new DusenSilahlar(); public SavasEkrani ekran; BulaniklikGecisi _bulanik;
        /// <summary>Kendi silah desenlerimin kodu (web DS.kod).</summary>
        public string desenKodu = ""; /// <summary>Arenada geri sayım ve ara: ateş, bomba yok (AR.don).</summary>
        public bool donmus; public bool egitim, cnk; internal bool atisVar;
        readonly Dictionary<int, UzakSavas> _kisi = new Dictionary<int, UzakSavas>(); readonly List<int> _gid = new List<int>(); readonly Dictionary<int, bool> _attigi = new Dictionary<int, bool>(); bool _bagli, _cantaKirli, _kapandi, _hazir; double _kanSon; float _eyT; int _eyImza; float _kareSn = 1f / 60f; readonly List<EylemDugmesi> _ey = new List<EylemDugmesi>();

        /// <summary>Koltuktaki kişinin yeri: sürüş kolu verir. Yoksa paketteki yer kullanılır.</summary>
        public delegate bool KoltukYeri(int arac, int koltuk, out Vector3 yer, out float yon); public KoltukYeri Koltuk; /// <summary>Koltuk kapalı mı: içindeki vurulmaz (tarama83.js).</summary>
        public Func<int, int, bool> Zirhta; /// <summary>Basılan zeminin türü (asfalt, beton, toprak…); harita verir.</summary>
        public Func<Vector3, string> Zemin; /// <summary>Başka kolların düğmeleri (kapı, araca bin, havan…): listeye ekler.</summary>
        public event Action<List<EylemDugmesi>> EylemTopla; /// <summary>Savaşın tanımadığı eylem düğmesine basıldı.</summary>
        public event Action<string> EylemIstendi; /// <summary>Kask (0–3), yelek (0–2), çanta (1–3), kamuflaj değişti: karakter giyinir.</summary>
        public event Action<int, int, int, int> GiyimDegisti; /// <summary>Oyuncu öldü (kişi olayı arayüz ve izleme için Mac.Oldu'dadır).</summary>
        public event Action OyuncuOldu; /// <summary>Çevrim dışı kukla ya da hedef sonucu.</summary>
        public event Action<string> PoligonYazisi; /// <summary>Uzak kişi ilk kez göründü ya da gitti: maç akışı gövdeyi kurar, GovdeBagla'yı çağırır.</summary>
        public event Action<UzakSavas> KisiGeldi, KisiGitti;

        public double Ms => Ag.AgSaat.Ms; public double An => Time.timeAsDouble; public int Ben => mac != null ? mac.Ben : 0;
        /// <summary>Savaş başladı: vuruşlar sayılır (web sahada()).</summary>
        public bool Sahada => mac == null || mac.Baslangic != null && mac.Baslangic.Faz == "savas";
        public Vector3 KameraYeri { get { var k = KareYonetici.Kamera; return k != null ? k.transform.position : oyuncu != null ? oyuncu.transform.position : Vector3.zero; } }
        public double KareHizi => 1.0 / Math.Max(.004, _kareSn);
        public IReadOnlyDictionary<int, UzakSavas> Kisiler => _kisi; public UzakSavas Kisi(int no) => _kisi.TryGetValue(no, out var k) ? k : null;

        public static SavasYonetici Olustur(OyuncuHareket oyuncu, Ag.Mac mac, OyunDurumu durum, string harita)
        {
            if (Aktif != null) Aktif.Kapat(); var g = new GameObject("Savas"); var s = g.AddComponent<SavasYonetici>(); s.oyuncu = oyuncu; s.mac = mac; s.durum = durum ?? new OyunDurumu(); s.egitim = harita == "egitim"; s.cnk = harita == "canakkale"; var k = g.transform; Aktif = s;
            s.bomba = new BombaYonetici(k); s.fuze = new FuzeYonetici(k) { Cevrimici = mac != null, Kamera = oyuncu != null ? oyuncu.kamera : null }; s.sandik = new OlumSandiklari(k); s.yardim = new YardimSandiklari(k, s.sandik); s.yer = new YerEsyalari(k) { Egitim = s.egitim }; s.oyuncuSavas = new OyuncuSavas(s) { }; s.oyuncuSavas.hedef.no = s.Ben; SavasHedefi.Hepsi.Add(s.oyuncuSavas.hedef); if (s.egitim && mac == null) s.egitimSavas = new EgitimSavas(s);
            s.ceset.Duvar = oyuncu != null ? oyuncu.Fizik : null; return s;
        }
        /// <summary>Tabloları, modelleri ve efektleri yükler. Maç yükleme ekranında beklenir.</summary>
        public async Task Hazirla(IEnumerable<string> desenler = null)
        {
            await Task.WhenAll(SilahVeri.Yukle(), EsyaVeri.Yukle(), DesenVeri.Yukle(), TutusVeri.Yukle(), GozSilahi.Hazirla()); if (_kapandi) return; await EfektYonetici.Hazirla(null, desenler); if (_kapandi) return; await Task.WhenAll(bomba.Hazirla(), fuze.Hazirla(), sandik.Hazirla(), yardim.Hazirla()); if (_kapandi) return;
            var e = await SavasEkrani.Olustur(); if (_kapandi) { if (e != null) Destroy(e.gameObject); return; } ekran = e; var o = oyuncuSavas; if (e != null) { e.optik = o.optik; e.elDurbunu = o.elDurbunu; e.bulanik = o.bulanik; e.kilit = o.kilit; e.fuze = fuze; e.isaret = isaret; } o.bulanik.Telefon = PerfState.Mobile;
            var k = KareYonetici.Kamera != null ? KareYonetici.Kamera : Camera.main; if (k != null) { var b = await BulaniklikGecisi.Olustur(o.bulanik, k); if (_kapandi) { if (b != null) b.Kapat(); return; } _bulanik = b; } if (egitimSavas != null) { await egitimSavas.Hazirla(); if (_kapandi) return; } _hazir = true;
        }
        /// <summary>Olayları bağlar, oyuncuyu başlangıç durumuna getirir. ganimet: maç tohumundan üretilen yerdeki eşya (Ganimet.Mac).</summary>
        public void Basla(List<GanimetEsyasi> ganimet, string uzun = "M416", string uzun2 = null)
        {
            Bagla(); ceset.Duvar = oyuncu.Fizik; yer.Temizle(); if (ganimet != null) yer.Ekle(ganimet); if (egitimSavas != null) egitimSavas.Masalar(); oyuncuSavas.toplama.Cevrimici = mac != null; if (egitim || mac != null && mac.Baslangic != null && mac.Baslangic.Faz == "savas") Silahsiz(); else oyuncuSavas.Basla(EsyaVeri.Baslangic, EsyaVeri.Kapasite(""), SilahVeri.Bul(uzun) != null ? uzun : "M416", uzun2, "M1911");
            if (mac != null) { EkleKisiler(); var d = mac.Baslangic != null ? mac.Baslangic.Donus : null; if (d != null) Don(d); } GiyimYaz(); CantaDegisti();
        }
        /// <summary>Uçaktan silahsız atlanır: can malzemesi ve bıçak kalır, bomba yoktur. Çanakkale'de birer bomba da verilir (sunucu/mac.js başlangıç).</summary>
        public void Silahsiz() => Donat(null);
        void Donat(string silah)
        {
            var e = new Dictionary<string, int>(); foreach (var kv in EsyaVeri.Baslangic) e[kv.Key] = kv.Key == "nade" ? cnk ? 2 : 0 : kv.Key == "sis" ? cnk ? 1 : 0 : cnk && kv.Key == "med" ? 1 : kv.Value; if (silah != null) oyuncuSavas.Basla(e, EsyaVeri.Kapasite(""), silah); else oyuncuSavas.Basla(e, EsyaVeri.Kapasite("")); GiyimYaz();
        }
        // hat kopup aynı maça dönülünce (web/mac.js geriDon): kaçırılan eşya, sandık ve ölümler işlenir, çanta sunucudaki kayıttan gelir
        void GeriDonuldu(Ag.MacBaslangic b) { if (b.Donus == null) return; EkleKisiler(); Don(b.Donus); GiyimYaz(); CantaDegisti(); }
        void Don(Ag.DonusBilgisi d)
        {
            sandik.AlinanYaz(d.AlinanEsyalar); foreach (var i in d.AlinanEsyalar) { yer.Sil(i); sandik.Cikar(i); } foreach (var l in d.Yerdekiler) EsyaDustu(l); foreach (var s in d.Sandiklar) if (s.Tur == Ag.SandikTuru.Yardim) YardimIndi(s, 60f); else SandikKondu(s); foreach (int i in d.Olenler) { var u = Kisi(i); if (u != null) u.Oldu(null, null); }
            if (d.Canta != null) oyuncuSavas.Yukle(d.Canta, d.Yarali, oyuncuSavas.can); if (!d.Sag) oyuncuSavas.sag = false;
        }

        // ------------------------------------------------------------------ ağ olayları
        void Bagla()
        {
            if (_bagli) return; _bagli = true; oyuncu.Kontrol.Dugme += Dugme; oyuncu.Hasar += Dustu; oyuncu.Govde.IsBirak += IsBirak; bomba.Bitti += BombaBitti; fuze.CevrimdisiPatladi += FuzeCevrimdisi; sandik.Degisti += oyuncuSavas.SandikYaz; yardim.Duyuru += Duyur; mermi.Gecti += MermiGecti; if (mac == null) return; mac.CantaKaynagi = () => oyuncuSavas.sag && Sahada ? oyuncuSavas.canta.Kaydet() : null;
            mac.CanDegisti += CanDegisti; mac.Bayildi += Bayildi; mac.Kaldirildi += Kaldirildi; mac.KaldirmaSonucu += KaldirmaSonucu; mac.Oldu += Oldu; mac.Isabet += Isabet; mac.VurulmaTepkisi += Tepki; mac.IsabetEfekti += IsabetEfekti; mac.Ateskes += Ateskes; mac.AtesEngellendi += AtesEngellendi; mac.DusmanIsareti += DusmanIsareti; mac.Vizilti += Vizilti;
            mac.EsyaKalkti += EsyaKalkti; mac.EsyaAlinamadi += EsyaAlinamadi; mac.EsyaDustu += EsyaDustu; mac.SandikKondu += SandikKondu; mac.YardimYolda += YardimYolda; mac.YardimIndi += YardimIndi; mac.BombaAtildi += BombaAtildi; mac.Patladi += Patladi; mac.SisAcildi += SisAcildi; mac.FuzeAtildi += FuzeAtildi; mac.FuzePatladi += FuzePatladi; mac.FuzeUyarisi += fuze.UyariYaz; mac.FuzeSayisi += FuzeSayisi; mac.FuzeKilidiKoptu += KilitKoptu;
            mac.KisilerDegisti += KisilerDegisti; mac.NumaralarDegisti += NumaralarDegisti; mac.GeriDonuldu += GeriDonuldu; mac.ArenadaDogan += ArenadaDogan; mac.YenidenDogdu += YenidenDogdu; mac.SavasBasladi += SavasBasladi; mac.ArenadaDogdum += ArenadaDogdum; mac.ArenaDegisti += ArenaDegisti; mac.ArenaSilahSecimi += ArenaSilahSecimi; mac.MasadanAlindi += MasadanAlindi; mac.RevirdenKalktim += RevirdenKalktim; mac.AracPatladi += AracPatladi;
        }
        void Coz()
        {
            if (!_bagli) return; _bagli = false; if (oyuncu != null && oyuncu.Kontrol != null) { oyuncu.Kontrol.Dugme -= Dugme; oyuncu.Hasar -= Dustu; oyuncu.Govde.IsBirak -= IsBirak; } bomba.Bitti -= BombaBitti; fuze.CevrimdisiPatladi -= FuzeCevrimdisi; sandik.Degisti -= oyuncuSavas.SandikYaz; yardim.Duyuru -= Duyur; mermi.Gecti -= MermiGecti; if (mac == null) return; mac.CantaKaynagi = null;
            mac.CanDegisti -= CanDegisti; mac.Bayildi -= Bayildi; mac.Kaldirildi -= Kaldirildi; mac.KaldirmaSonucu -= KaldirmaSonucu; mac.Oldu -= Oldu; mac.Isabet -= Isabet; mac.VurulmaTepkisi -= Tepki; mac.IsabetEfekti -= IsabetEfekti; mac.Ateskes -= Ateskes; mac.AtesEngellendi -= AtesEngellendi; mac.DusmanIsareti -= DusmanIsareti; mac.Vizilti -= Vizilti;
            mac.EsyaKalkti -= EsyaKalkti; mac.EsyaAlinamadi -= EsyaAlinamadi; mac.EsyaDustu -= EsyaDustu; mac.SandikKondu -= SandikKondu; mac.YardimYolda -= YardimYolda; mac.YardimIndi -= YardimIndi; mac.BombaAtildi -= BombaAtildi; mac.Patladi -= Patladi; mac.SisAcildi -= SisAcildi; mac.FuzeAtildi -= FuzeAtildi; mac.FuzePatladi -= FuzePatladi; mac.FuzeUyarisi -= fuze.UyariYaz; mac.FuzeSayisi -= FuzeSayisi; mac.FuzeKilidiKoptu -= KilitKoptu;
            mac.KisilerDegisti -= KisilerDegisti; mac.NumaralarDegisti -= NumaralarDegisti; mac.GeriDonuldu -= GeriDonuldu; mac.ArenadaDogan -= ArenadaDogan; mac.YenidenDogdu -= YenidenDogdu; mac.SavasBasladi -= SavasBasladi; mac.ArenadaDogdum -= ArenadaDogdum; mac.ArenaDegisti -= ArenaDegisti; mac.ArenaSilahSecimi -= ArenaSilahSecimi; mac.MasadanAlindi -= MasadanAlindi; mac.RevirdenKalktim -= RevirdenKalktim; mac.AracPatladi -= AracPatladi;
        }

        // kişiler
        void KisilerDegisti(IReadOnlyList<Ag.MacKisi> l) { foreach (var k in l) { var u = Kisi(k.No); if (u == null) continue; if (u.Gid != k.Gid) KisiSil(k.No); /* numara başkasına geçti (bot yerine oyuncu): görünümü baştan kurulur */ else u.DesenYaz(k.Desen); } EkleKisiler(); }
        void EkleKisiler()
        {
            if (mac.Baslangic == null) return; foreach (var k in mac.Baslangic.Kisiler) if (k.No != mac.Ben && !_kisi.ContainsKey(k.No)) { var u = new UzakSavas(this, k.No); u.hedef.dusman = mac.Dusman(k.No); _kisi[k.No] = u; if (KisiGeldi != null) KisiGeldi(u); }
        }
        void KisiSil(int no) { if (!_kisi.TryGetValue(no, out var u)) return; _kisi.Remove(no); if (KisiGitti != null) KisiGitti(u); u.Kapat(); }
        // bekleme alanında biri çıkınca numaralar kayar: görünümler yeni numaralarla yeniden kurulur
        void NumaralarDegisti() { _gid.Clear(); foreach (var kv in _kisi) _gid.Add(kv.Key); foreach (int i in _gid) KisiSil(i); _attigi.Clear(); isaret.Temizle(); oyuncuSavas.hedef.no = Ben; EkleKisiler(); }
        void ArenadaDogan(Ag.KisiNoktasi o) => Diril(o.Kisi); void YenidenDogdu(Ag.DogmaOlayi o) => Diril(o.Kisi); void Diril(int no) { var u = Kisi(no); if (u != null) u.Dirildi(); }
        internal bool Atilan(int no) => _attigi.TryGetValue(no, out bool s) && s;
        Vector3? YerOf(int no) { if (no < 0) return null; if (no == Ben) return oyuncu.transform.position; var u = Kisi(no); return u != null ? u.Yer : (Vector3?)null; }

        // can
        void CanDegisti(Ag.CanOlayi o) { if (mac.Baslangic != null && mac.Baslangic.Faz == "bekle") return; oyuncuSavas.CanGeldi(o); }
        void Bayildi(Ag.BayilmaOlayi o)
        {
            if (o.Kisi == Ben) oyuncuSavas.Bayildim(); else { var u = Kisi(o.Kisi); if (u != null) u.hedef.yarali = true; } if (o.Vuran == Ben && o.Kisi != Ben) oyuncuSavas.Isaret(true, false);
        }
        void Kaldirildi(Ag.KaldirmaOlayi o) { if (o.Kisi == Ben) oyuncuSavas.Kaldirildim(); else { var u = Kisi(o.Kisi); if (u != null) u.hedef.yarali = false; } if (o.Kaldiran == Ben) oyuncuSavas.KaldirmaBitti(o.Kisi); }
        void KaldirmaSonucu(bool oldu, int kisi) { if (!oldu) { oyuncuSavas.KaldirmaBitti(kisi); Duyur("İptal edildi", 1.2f); } }
        void Oldu(Ag.OlumOlayi o)
        {
            isaret.Sil(o.Kisi); if (o.Olduren >= 0 && o.Olduren != o.Kisi) { string ef = o.Efekt; if (string.IsNullOrEmpty(ef)) { var k = mac.Kisi(o.Olduren); ef = DesenVeri.Olduren(k != null ? k.Desen : "", Ag.AgTablo.SilahAdi(o.Silah), o.Tur, null); } EfektYonetici.Oldurme(o.Konum, ef); }
            if (o.Olduren == Ben && o.Kisi != Ben && o.Tur != "aracPatlama") oyuncuSavas.Isaret(true, false); var vuran = o.Olduren != o.Kisi ? YerOf(o.Olduren) : null; if (o.Kisi == Ben) oyuncuSavas.Ol(vuran, o.Tur); else { var u = Kisi(o.Kisi); if (u != null) u.Oldu(vuran, o.Tur); }
        }
        void Isabet(Ag.IsabetOlayi o) { oyuncuSavas.Isaret(o.Oldurdu, o.Kafadan); durum.hedefUzaklik = o.Metre; if (IsabetMetre != null) IsabetMetre(o); }
        /// <summary>Sunucunun onayladığı isabetim: hasar ve uzaklık (nişangâhın yanında 1 sn).</summary>
        public event Action<Ag.IsabetOlayi> IsabetMetre;
        void Tepki(Ag.TepkiOlayi o) { if (o.Kisi == Ben) return; var u = Kisi(o.Kisi); if (u != null) u.Vuruldu(o.Yon, o.Hasar); }
        void IsabetEfekti(Ag.KisiMetni o) { if (o.Kisi == Ben) return; var u = Kisi(o.Kisi); if (u != null) u.Isabet(o.Deger, Ms); }
        // ates145.js: süreyi sunucu bildirir; durum.ateskesSn'yi arayüz sayaç olarak gösterir
        void Ateskes(Ag.AteskesOlayi o) { durum.ateskesSn = Mathf.Max(0f, o.KalanSn); durum.ateskesHerkes = !o.AtisSerbest; }
        void AteskesKare(float dt) { if (!(durum.ateskesSn > 0f)) return; durum.ateskesSn -= dt; if (durum.ateskesSn > 0f) return; durum.ateskesSn = 0f; Duyur(durum.ateskesHerkes ? "Ateşkes bitti · savaş başladı!" : "Koruman bitti", 2.4f); }
        double _engelT = -9e9; void AtesEngellendi(bool karsi) { if (Ms - _engelT < 3000) return; _engelT = Ms; Duyur(karsi ? "Bu oyuncu maça yeni girdi, birkaç saniye korunuyor" : "Ateşkes sürüyor · henüz kimse yaralanmaz", 1.8f); }
        void DusmanIsareti(Ag.KisiNoktasi o) => isaret.Ekle(o.Kisi, o.Ek, o.Konum, An);
        void Vizilti(Vector3 v) => SesCalar.Cal("mermi_vizilti", oyuncu.transform.position + new Vector3(UnityEngine.Random.Range(-1.5f, 1.5f), 1.6f, UnityEngine.Random.Range(-1.5f, 1.5f)), .6f);

        // eşya
        void EsyaKalkti(Ag.EsyaAlindi o)
        {
            if (o.Kisi == Ben) { var l = yer.Bul(o.Id) ?? sandik.Bul(o.Id); if (l != null) oyuncuSavas.Verildi(l, o.Adet, o.Elle); } else { var l = yer.Bul(o.Id); var u = Kisi(o.Kisi); if (l != null && u != null && u.Govde != null && u.Govde.animator != null) u.Govde.animator.Eylem(l.Silah ? "Al_Silah" : "Al", u.Hiz > .5f ? .5f : l.Silah ? 1f : .9f); }
            sandik.AlinanYaz(_tek(o.Id)); yer.Sil(o.Id); sandik.Cikar(o.Id);
        }
        /// <summary>Yaralının başında onu kaldıran biri var mı (ağda yalnız kaldıranın hareketi bildirilir).</summary>
        internal bool KaldiranVar(UzakSavas y) { if (oyuncuSavas.Kaldirilan == y.No) return true; foreach (var k in _kisi) { var u = k.Value; if (u != y && u.Kaldiriyor && (u.Yer - y.Yer).sqrMagnitude < 9f) return true; } return false; }
        readonly string[] _t1 = new string[1]; string[] _tek(string s) { _t1[0] = s; return _t1; }
        void EsyaAlinamadi(string id, bool yok) { var l = yer.Bul(id) ?? sandik.Bul(id); if (l != null) l.istekMs = 0; if (yok) { yer.Sil(id); sandik.Cikar(id); } }
        void EsyaDustu(Ag.MacEsyasi o) { string k = SavasCantasi.YerelAd(o.Tur); if (SavasCantasi.SilahMi(k) && SilahVeri.Bul(k.Substring(2)) == null) return; var l = yer.Dustu(o.Id, k, o.Adet, o.Konum, o.Desen); if (l != null) l.alindi = true; }
        void SandikKondu(Ag.MacSandigi s) => sandik.Ekle(s, cnk);
        void YardimYolda(Ag.YardimUcagi o) => yardim.Yolda(o.No, o.Hedef, o.Yon, o.GecenSn);
        void YardimIndi(Ag.MacSandigi s, float gecen) => yardim.Indi(s.Id, s.Konum, s.Icerik, gecen);

        // bomba, füze
        void BombaAtildi(Ag.AtilanBomba o) { if (o.Kisi == Ben) return; _attigi[o.Kisi] = o.Sis; var u = Kisi(o.Kisi); if (u != null) u.BombaAtti(); var k = mac.Kisi(o.Kisi); /* paketteki Hiz birim atış yönüdür (sunucu/mac.js nd) */ bomba.At(o.Konum, o.Hiz, o.Sis, DesenVeri.Bomba(k != null ? k.Desen : "", o.Sis), o.Kisi, false); }
        void BombaBitti(Vector3 y, bool sis, int atan, bool yerel) { if (mac != null) return; if (sis) SisYonetici.Ekle(y); else { Patlat(y, 8f, false); PatlamaHasari(y, 8f, 120f, atan == Ben); } }
        void Patladi(Ag.PatlamaOlayi o) => Patlat(o.Konum, o.Yaricap > 0f ? o.Yaricap : 8f, o.Bombardiman);
        /// <summary>Patlama görüntüsü ve kamera/bulanıklık etkisi: havan, obüs, uçak bombası gibi başka kolların patlamaları da bunu çağırır.</summary>
        public void Patlat(Vector3 y, float r, bool buyuk) { if (buyuk) EfektYonetici.BuyukPatlama(y, r); else EfektYonetici.Patlama(y, r); PatlamaEtkisi(y); }
        /// <summary>Yakın patlama: kamera sarsılır, görüntü bulanır.</summary>
        public void PatlamaEtkisi(Vector3 y) { if (oyuncu.kamera != null) oyuncu.kamera.Patlama(y); if (oyuncuSavas.sag) oyuncuSavas.bulanik.Patlama(Vector3.Distance(y, oyuncu.transform.position), KareHizi); }
        void SisAcildi(Vector3 y) => SisYonetici.Ekle(y);
        internal void PatlamaHasari(Vector3 y, float r, float en, bool benim)
        {
            bool vurdu = false; var L = SavasHedefi.Hepsi; for (int i = 0; i < L.Count; i++) { var h = L[i]; if (!h.yasiyor) continue; float d = Vector3.Distance(h.konum + Vector3.up * .8f, y); double n = HasarHesabi.Patlama(d, r, en); if (n <= 0 || !SavasDunyasi.Gorur(y + Vector3.up * .6f, h.Gogus)) continue; if (h.ben) oyuncuSavas.HasarAl((float)n, "patlama", y); else { YerelHasar(h, (float)n, "patlama", false, null, Vector3.Distance(h.konum, oyuncu.transform.position)); vurdu = true; } } if (vurdu && benim) oyuncuSavas.Isaret(false, false);
        }
        void FuzeAtildi(Ag.FuzeAtisi o) => fuze.Atildi(o.No, o.Atan, o.Konum, o.Yon, o.HedefArac, o.Atan == Ben);
        void FuzePatladi(Ag.PatlamaOlayi o) { fuze.Patladi(o.No, o.Konum, o.Yaricap); PatlamaEtkisi(o.Konum); }
        void FuzeCevrimdisi(Vector3 y, int arac) { PatlamaEtkisi(y); PatlamaHasari(y, 7f, 130f, true); if (arac >= 0 && SavasAraclari.Aktif != null) SavasAraclari.Aktif.Vuruldu(arac, 1400f, Vector3.down, -1); }
        void FuzeSayisi(int n) { var m = oyuncuSavas.canta.MermiAl("Fuzeatar"); if (m == null) return; m.sarjor = Mathf.Min(m.sarjor, n); m.Yedek = n - m.sarjor; CantaDegisti(); }
        void KilitKoptu() => oyuncuSavas.kilit.Dusur();
        void AracPatladi(Ag.AracYeri o) { EfektYonetici.BuyukPatlama(o.Konum + Vector3.up * .5f, 9f); PatlamaEtkisi(o.Konum); }

        // maç ve arena
        void SavasBasladi(Ag.SavasBilgisi b) { Silahsiz(); GiyimYaz(); }
        /// <summary>Arenada en çok taşınan mermi (web/arenaui.js TOP): şarjör + yedek.</summary>
        static int Toplam(string g) { switch (g) { case "M1911": return 35; case "Uzi": return 125; case "R870": return 32; case "M249": return 200; case "Kar98": case "M24": return 30; case "AWM": return 10; default: return 120; } }
        void ArenaDoldur(string g) { if (g == null) return; var m = oyuncuSavas.canta.MermiAl(g); var s = SilahVeri.Bul(g); if (m == null || s == null) return; m.sarjor = s.sarjor; m.Yedek = Mathf.Max(m.Yedek, Toplam(g) - s.sarjor); }
        void ArenaDonat(string uz, string uz2, int nade, int sis)
        {
            var o = oyuncuSavas; if (SilahVeri.Bul(uz) == null) uz = null; if (SilahVeri.Bul(uz2) == null) uz2 = null; o.Basla(null, 999, uz, uz2, "M1911"); foreach (var g in o.canta.Yuva) if (g != null) { var m = o.canta.MermiAl(g); m.Yedek = 0; } foreach (var g in o.canta.Yuva) ArenaDoldur(g); o.canta.Esya.Koy("nade", nade); o.canta.Esya.Koy("sis", sis); if (o.canta.Elde != null) { o.canta.Donat(o.canta.Elde); o.Kina(false); } CantaDegisti();
        }
        void ArenadaDogdum(Ag.ArenaDogusu o)
        {
            if (!o.Sag) { oyuncuSavas.sag = false; oyuncuSavas.can = 0; return; } oyuncuSavas.Dirilt(); ArenaDonat(o.Uzun, o.Uzun2, o.Bomba, o.Sis); oyuncu.Isinlan(o.Konum, o.Yon); if (mac.Baslangic.Harita == "ambar" && mac.Arena.Faz == "oyna") return; /* arenaui.js dogur: Ambar'da el sürerken yer temizlenmez */ yer.Temizle(); SisYonetici.Temizle(); dusen.Temizle();
        }
        void ArenaDegisti(Ag.ArenaFazi o) => donmus = o.Faz == "don" || o.Faz == "ara" || o.Faz == "son";
        void ArenaSilahSecimi(Ag.ArenaSilahi o) { if (!o.Oldu || !oyuncuSavas.sag) return; ArenaDonat(o.Uzun, oyuncuSavas.canta.Yuva[1], o.Bomba, o.Sis); }
        void MasadanAlindi(Ag.AmbarMasasi o)
        {
            var l = yer.Bul(o.Id); if (l != null) { oyuncuSavas.Verildi(l, o.Adet, true); if (l.Silah) { ArenaDoldur(l.tur.Substring(2)); CantaDegisti(); } }
        }
        /// <summary>Yeniden doğdum: sunucu silah verdiyse o silah şarjörü ve yedeğiyle elimdedir (web/can55.js kalk55), vermediyse silahsız başlarım.</summary>
        void RevirdenKalktim(Ag.RevirdenCikis o)
        {
            string g = !string.IsNullOrEmpty(o.Silah) && SilahVeri.Bul(o.Silah) != null ? o.Silah : null; oyuncuSavas.Dirilt(); Donat(g); var m = g != null ? oyuncuSavas.canta.MermiAl(g) : null; if (m != null) { m.sarjor = o.Sarjor; m.Yedek = o.Yedek; CantaDegisti(); } oyuncu.Isinlan(o.Konum, o.Yon);
        }

        // ------------------------------------------------------------------ oyuncudan gelenler
        void Dustu(float n) => oyuncuSavas.HasarAl(n, "dusme"); void IsBirak() => oyuncuSavas.IsBirak();
        void MermiGecti(Vector3 a, Vector3 b, bool ben) { if (ben || mac != null) return; var d = b - a; float l = d.magnitude; if (l > .1f) MermiYonetici.Vizilti(a, d / l, l, oyuncu.transform.position); }
        internal bool YerelHasar(SavasHedefi h, float n, string tur, bool kafa, string silah, float mesafe = -1f) { if (poligon != null && h.kukla) { poligon.KuklaVuruldu(Mathf.RoundToInt(mesafe >= 0f ? mesafe : Vector3.Distance(h.konum, oyuncu.transform.position)), n, kafa); PoligonYaz(); } return false; }
        internal void PoligonIsabet(in Poligon.Vurus v, in Poligon.Sonuc r) { if (egitimSavas != null) egitimSavas.Vuruldu(v, r); PoligonYaz(); }
        /// <summary>Üstteki sayaç yazısı (Atış, İsabet, Puan, son sonuç).</summary>
        internal void PoligonYaz() { if (poligon != null && PoligonYazisi != null) PoligonYazisi(poligon.Ozet); }
        internal void OldumYaz() { if (OyuncuOldu != null) OyuncuOldu(); }
        internal string ZeminTuru(Vector3 y) { if (Zemin != null) return Zemin(y); return SavasDunyasi.Aktif.Isin(y + Vector3.up * .5f, Vector3.down, 1.5f, out var v) && v.malzeme != null ? v.malzeme : "toprak"; }
        public void Duyur(string yazi, float sn) => durum.DuyuruYaz(yazi, sn);
        internal void DuyurKan(double kan) { double s = Math.Ceiling(kan); if (s == _kanSon) return; _kanSon = s; Duyur("YARALI · kaldırılmazsan " + s.ToString("0") + " sn", 1.2f); }
        internal void CantaDegisti() => _cantaKirli = true;
        internal void GiyimYaz()
        {
            var c = oyuncuSavas.canta; int cs = c.CantaSeviye; bool ayi = CantaTuru == "ayi", fir = CantaTuru == "firavun"; durum.cantaGorunum = cs < 2 ? "" : CantaTuru == "turk" ? "turk" : ayi ? cs == 2 ? "ayi1" : "ayi3" : fir ? cs == 2 ? "firavun1" : "firavun3" : cs == 2 ? "kucuk_siyah" : "buyuk_col"; durum.kamuflaj = c.Kamuflaj; if (GiyimDegisti != null) GiyimDegisti(c.KaskDayanim > 0 ? c.KaskSeviye : 0, c.YelekSeviye, cs, c.Kamuflaj);
        }
        /// <summary>Karakterin çanta görünümü: "ayi", "firavun", "turk" ya da boş; bulunan çantanın deseni buna göre seçilir.</summary>
        public string CantaTuru = "";

        // ------------------------------------------------------------------ kare
        readonly HashSet<int> _kisiHata = new HashSet<int>();
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f || oyuncu == null || oyuncu.Mantik == null || !_bagli) return; _kareSn += (Time.unscaledDeltaTime - _kareSn) * .05f; double ms = Ms;
            foreach (var kv in _kisi) try { kv.Value.Kare(dt, ms); } catch (Exception e) { if (_kisiHata.Add(kv.Key)) Debug.LogException(e, this); } // bir kişideki hata savaşın geri kalanını durdurmaz
            oyuncuSavas.Kare(dt); bomba.Kare(dt); fuze.Kare(dt); yardim.Kare(dt); if (egitimSavas != null) egitimSavas.Kare(dt); isaret.Kare(An); AteskesKare(dt); dusen.Kare(dt); sandik.Kare(dt, oyuncu.transform.position, oyuncuSavas.sag && !oyuncuSavas.yarali && !oyuncu.baglam.aracta); if ((_eyT -= dt) <= 0f) { _eyT = .1f; EylemYaz(); }
        }
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f || oyuncu == null || oyuncu.Mantik == null || !_bagli) return; if (atisVar) { oyuncu.atisOldu = true; atisVar = false; } ceset.Kare(dt); oyuncuSavas.Son(dt); if (_cantaKirli) { _cantaKirli = false; oyuncuSavas.CantaYaz(); }
            if (ekran != null) { var e = ekran; var o = oyuncuSavas; e.fpp = oyuncu.baglam.fpp; var f = durum.fuze; e.fuzeGoster = f.acik && !durum.yarali; e.fuzeDurbun = f.durbunde; e.fuzeDoluyor = f.doluyor; e.fuzeSayi = f.mermi; e.duvar = o.DuvarVar; e.gizli = !o.sag; e.an = An; e.oyuncu = oyuncu.transform.position; e.Kare(dt); }
        }
        void EylemYaz()
        {
            _ey.Clear(); oyuncuSavas.Eylemler(_ey); if (EylemTopla != null) EylemTopla(_ey); int im = 7; for (int i = 0; i < _ey.Count; i++) im = im * 31 + _ey[i].id.GetHashCode() * 3 + (_ey[i].yazi != null ? _ey[i].yazi.GetHashCode() : 0); if (im == _eyImza) return; _eyImza = im; durum.eylemler.Clear(); durum.eylemler.AddRange(_ey); durum.eylemSurumu++;
        }

        public void Kapat()
        {
            if (_kapandi) return; _kapandi = true; Coz(); _gid.Clear(); foreach (var kv in _kisi) _gid.Add(kv.Key); foreach (int i in _gid) KisiSil(i); oyuncuSavas.Kapat(); if (egitimSavas != null) egitimSavas.Kapat(); SavasHedefi.Hepsi.Clear(); ceset.Temizle(); dusen.Temizle(); bomba.Kapat(); fuze.Kapat(); yer.Kapat(); yardim.Kapat(); sandik.Kapat(); SisYonetici.Temizle(); EfektYonetici.Temizle(); if (_bulanik != null) _bulanik.Kapat(); if (ekran != null) Destroy(ekran.gameObject); if (Aktif == this) Aktif = null; Destroy(gameObject);
        }
        void OnDestroy() { if (!_kapandi) Kapat(); }
        /// <summary>Hazirla bitti.</summary>
        public bool Hazir => _hazir;
    }
}
