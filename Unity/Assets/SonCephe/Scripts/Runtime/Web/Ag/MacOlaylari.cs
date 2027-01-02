using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    public sealed partial class Mac
    {
        // ---- kişi listesi ve sayılar
        public event Action<MacBekleme> BeklemeDegisti;
        /// <summary>Yeni ya da değişen kişiler (numara bottan oyuncuya geçmiş olabilir: eski gövde kaldırılır).</summary>
        public event Action<IReadOnlyList<MacKisi>> KisilerDegisti;
        /// <summary>Bekleme alanında bütün numaralar yeniden dağıtıldı: gövdeler baştan kurulur.</summary>
        public event Action NumaralarDegisti;
        /// <summary>Uçak kalktı: araçlar, havanlar ve karargâh kurulur.</summary>
        public event Action<SavasBilgisi> SavasBasladi;
        public event Action<int> UcakSayisi;
        public event Action<MacSayim> SayimDegisti;
        /// <summary>Takım arkadaşlarının canı, işareti ve takibi yenilendi.</summary>
        public event Action TakimDurumu;
        public event Action<MacSonucu> SonucGeldi;
        public event Action<TakimSonucu[]> TakimSonucuGeldi;

        // ---- can ve ölüm
        public event Action<CanOlayi> CanDegisti;
        public event Action<BayilmaOlayi> Bayildi;
        public event Action<KaldirmaOlayi> Kaldirildi;
        /// <summary>Beni kaldıran kişi değişti; -1 bıraktı.</summary>
        public event Action<int> KaldiranDegisti;
        /// <summary>Kaldırma isteğimin sonucu (oldu mu, kişi).</summary>
        public event Action<bool, int> KaldirmaSonucu;
        public event Action<OlumOlayi> Oldu;
        public event Action<IsabetOlayi> Isabet;
        /// <summary>Başka birinin vurulma tepkisi: yön 0 ön, 1 arka, 2 sol, 3 sağ.</summary>
        public event Action<TepkiOlayi> VurulmaTepkisi;
        /// <summary>İsabet efekti: vurulan kişi ve vuranın aletinin efekt kodu.</summary>
        public event Action<KisiMetni> IsabetEfekti;
        public event Action<AteskesOlayi> Ateskes;
        /// <summary>Atışım işlemedi: true karşıdaki yeni indi ve korunuyor, false benim korumam sürüyor (web/ates145.js vur).</summary>
        public event Action<bool> AtesEngellendi;
        /// <summary>Düşman dürbünde görüldü/işaretlendi: kişi, işaretleyen (Ek), yer.</summary>
        public event Action<KisiNoktasi> DusmanIsareti;
        /// <summary>Yakınımdan mermi geçti: atanın yaklaşık yeri (y = 0).</summary>
        public event Action<Vector3> Vizilti;

        // ---- yazı, jest, izleme, takip
        public event Action<MacYazisi> YaziGeldi;
        public event Action YaziCokHizli;
        /// <summary>Baş üstünde emoji (web/rpsus.js EMOJI sırası).</summary>
        public event Action<KisiDegeri> EmojiGeldi;
        public event Action<string[]> IzleyenlerDegisti;
        /// <summary>Bana takip liderliği devri önerildi ya da öneri düştü (Durum dolu).</summary>
        public event Action<TakipDevri> DevirIstegi;
        public event Action<TakipDevri> DevirSonucu;

        // ---- eşya
        public event Action<EsyaAlindi> EsyaKalkti;
        /// <summary>Alma isteğim kabul edilmedi; true: eşya artık yok.</summary>
        public event Action<string, bool> EsyaAlinamadi;
        public event Action<MacEsyasi> EsyaDustu;
        public event Action<MacSandigi> SandikKondu;
        public event Action<YardimUcagi> YardimYolda;
        /// <summary>Yardım sandığı yere indi; ikinci değer kaç saniye önce.</summary>
        public event Action<MacSandigi, float> YardimIndi;

        // ---- bomba ve ağır silahlar
        public event Action<AtilanBomba> BombaAtildi;
        public event Action<PatlamaOlayi> Patladi;
        public event Action<Vector3> SisAcildi;
        public event Action<KirmiziBolge> KirmiziBolgeAcildi;
        public event Action<DusenBomba> KirmiziBomba;
        public event Action<HavaHucumu> HavaHucumuBasladi;
        public event Action<SahraMermisi> SahraAtesi;
        public event Action<HavanDurumu> HavanDegisti;
        public event Action<HavanDurumu> HavanNisani;
        public event Action<HavanAtisi> HavanAtti;
        /// <summary>Kullanan kişi sandıktan yeni mermi almaya başladı (havanın no'su).</summary>
        public event Action<int> HavanDolduruluyor;
        public event Action<MermiPatladi> HavanPatladi;
        public event Action<ObusDurumu> ObusDegisti;
        public event Action<ObusNisani> ObusNisanDegisti;
        /// <summary>Obüs dolduruluyor (Deger: dolduran kişi, tek başına mı).</summary>
        public event Action<int, int, bool> ObusDolduruluyor;
        public event Action<ObusAtisi> ObusAtti;
        public event Action<MermiPatladi> ObusPatladi;
        // savaş gemileri (web/gemi1915.js) ve roketatar (web/roket1915.js)
        public event Action<GemiDurumu> GemiDegisti;
        /// <summary>Gemi bağlama yerinde yeniden doğdu.</summary>
        public event Action<GemiDurumu> GemiYenilendi;
        /// <summary>Koltuklar değişti: gemi, dokuz yerin kişi numaraları.</summary>
        public event Action<int, int[]> GemiKoltuklari;
        public event Action<GemiNisani> GemiKuleNisani;
        public event Action<GemiDolumu> GemiKuleDolumu;
        public event Action<GemiAtisi> GemiAtti;
        public event Action<MermiPatladi> GemiMermisiPatladi;
        /// <summary>Gemi ve batıran kişi (-1: yok).</summary>
        public event Action<int, int> GemiBatiyor;
        /// <summary>İstek geri çevrildi: binme batik, dolu, uzak · hedef hUzak, hYakin, hAci, hDolu, hMuh (ikinci sayı hedefin uzaklığı, m).</summary>
        public event Action<string, int> GemiReddi;
        public event Action<GemiHedefi> GemiHedefiDegisti;
        public event Action<GemiYangini> GemiYandi;
        public event Action<GemidenInis> GemidenIndi;
        public event Action<GemiIsabeti> GemiVuruldu;
        public event Action<int> GemiCarpti;
        public event Action<RoketDurumu> RoketDegisti;
        public event Action<RoketNisani> RoketNisanDegisti;
        public event Action<int> RoketDolduruluyor;
        public event Action<RoketAtisi> RoketAtti;
        public event Action<MermiPatladi> RoketPatladi;
        public event Action<BombaAlindi> BombaSandigi;
        public event Action<FuzeAtisi> FuzeAtildi;
        public event Action<PatlamaOlayi> FuzePatladi;
        /// <summary>Aracıma füze kilitlendi (1 kilitlendi, 2 füze geliyor, 0 bitti; web/fuzeatar52ui.js).</summary>
        public event Action<int> FuzeUyarisi;
        public event Action<int> FuzeSayisi;
        /// <summary>Füzemin kilidi koptu.</summary>
        public event Action FuzeKilidiKoptu;

        // ---- araçlar
        public event Action<BinmeSonucu> BinmeYaniti;
        /// <summary>Araç görünümü değişti.</summary>
        public event Action<int, string> AracGorunumu;
        public event Action<int, bool> AracTurbosu;
        public event Action<AracDegeri> AracCani;
        public event Action<AracDegeri> LastikPatladi;
        public event Action<AracDegeri> AracYakiti;
        public event Action<AracMermisi> AracMermiSayisi;
        public event Action<AracAtisi> TopAtesi;
        public event Action<AracAtisi> MakineliAtesi;
        public event Action<AracYeri> AracPatladi;
        /// <summary>Patlayan araç yenilendi.</summary>
        public event Action<AracYeri> AracYenilendi;
        public event Action<AracAtisi> HavaBombasi;
        public event Action<AracDegeri> HavaBombaSayisi;
        /// <summary>Yardım isteyen takım arkadaşı.</summary>
        public event Action<int> YardimIstendi;
        public event Action<int> Korna;
        /// <summary>Sunucu beni araçtan indirdi.</summary>
        public event Action AractanIndirildi;
        /// <summary>Yerim sunucuyla uyuşmadı: bu noktaya konurum.</summary>
        public event Action<Vector3> YerDuzeltildi;

        // ---- harita
        public event Action<KapiDegisimi> KapiDegisti;
        public event Action KapilarSifirlandi;
        public event Action<int[]> CamKirildi;
        public event Action CamlarSifirlandi;
        public event Action<int[]> TelEzildi;
        /// <summary>0 yok, 1 tam, 2 yarım kamuflaj.</summary>
        public event Action<KisiDegeri> KamuflajDegisti;
        public event Action<KisiDegeri> KaskDegisti;

        // ---- Çanakkale
        public event Action<CanSayisi> KalanCan;
        public event Action<RevirKaydi> RevireYatti;
        public event Action<int> RevirIptal;
        public event Action<DogmaOlayi> YenidenDogdu;
        /// <summary>Revirden kalktım, uçaksız doğdum.</summary>
        public event Action<RevirdenCikis> RevirdenKalktim;
        /// <summary>Revirden kalktım, kişisel uçaktayım (kalan can, uçak).</summary>
        public event Action<int, KisiselUcak> KisiselUcagaBindim;
        public event Action<KaleBilgisi> KaleDegisti;
        public event Action<KaleAlinma> KaleAlinmasi;
        public event Action<KaleYaniti> KaleOrtaklikYaniti;
        public event Action<KaleDaveti> KaleDestekDaveti;
        public event Action<KaleCagrisi> KaleDestekCagrisi;
        public event Action<KaleIstegi[]> KaleIstekleri;
        public event Action<KaleYonu> KaleYonuDegisti;

        // ---- Arena ve Ambar
        public event Action<ArenaFazi> ArenaDegisti;
        public event Action<ArenaSatiri[]> ArenaTablosu;
        public event Action<ArenaSonucu> ArenaBitti;
        public event Action<ArenaDogusu> ArenadaDogdum;
        /// <summary>Başka oyuncu üssünde yeniden doğdu (y = 0): eski gövdesi kalkar.</summary>
        public event Action<KisiNoktasi> ArenadaDogan;
        public event Action<ArenaSilahi> ArenaSilahSecimi;
        public event Action<AmbarMasasi> MasadanAlindi;

        /// <summary>
        /// Olayı çözer, durumu günceller, ilgili olayı doğurur. Bir dinleyicinin hatası ötekileri ve sıradaki iletileri etkilemez.
        /// </summary>
        void Isle(JsonDeger m)
        {
            try { Coz(m); }
            catch (Exception e) { ag.Gunluk?.Invoke("maç olayı " + m["k"].Metin() + ": " + e); }
        }

        void Coz(JsonDeger m)
        {
            string k = m["k"].Metin();
            int i = m["i"].Tam(-1);
            switch (k)
            {
                case "durum": BeklemeDegisti?.Invoke(new MacBekleme { Gercek = m["g"].Tam(), Bot = m["b"].Tam(), Kalan = m["kalan"].Sayi() }); return;
                case "kisi": KisiGeldi(m); return;
                case "savas":
                {
                    Baslangic.Faz = "savas";
                    var ek = new List<MacKisi>();
                    foreach (var q in m["kisi"]) ek.Add(MacKisi.Coz(q));
                    KisileriAl(ek);
                    var s = SavasBilgisi.Coz(m);
                    Baslangic.Savas = s;
                    if (m["uk"].Var) Baslangic.Giris.UcakKarti = m["uk"].Kopya() as Dictionary<string, object>;
                    if (m["un"].SayiMi) Ucakta = m["un"].Tam();
                    SavasAl(s);
                    if (ek.Count > 0) KisilerDegisti?.Invoke(ek); // Karayel: botlar bu iletiyle gelir
                    SavasBasladi?.Invoke(s);
                    return;
                }
                case "ucs": Ucakta = m["n"].Tam(); UcakSayisi?.Invoke(Ucakta); return;
                case "say": Sayim = new MacSayim { Sag = m["s"].Tam(), SagGercek = m["g"].Tam(), Takim = m["tk"].Tam() }; SayimDegisti?.Invoke(Sayim); return;
                case "tk":
                    foreach (var t in m["L"])
                    {
                        int n = t[0].Tam(-1);
                        if (n == Ben) BenUye?.Durum(t); else Uye(n)?.Durum(t);
                    }
                    Takip.Gelen();
                    TakimDurumu?.Invoke();
                    return;

                // ---- can ve ölüm
                case "can":
                    CanDegisti?.Invoke(new CanOlayi
                    {
                        Can = m["h"].F(), Enerji = m["en"].Tam(), Zirh = m["z"].Tam(), KaskSeviyesi = m["kl"].Tam(), KaskDayanimi = m["kd"].Tam(), Yarali = m["dn"].Evet, Kan = m["kan"].Tam(), Hasar = m["v"].F(), HasarTuru = m["vt"].Metin(),
                        YerVar = m["vx"].SayiMi, VuranYeri = MacCevir.Yer(m["vx"].Sayi(), 0, m["vz"].Sayi())
                    });
                    return;
                case "bayil": { var d = AnlikKisi(i); if (d != null) d.Yarali = true; Bayildi?.Invoke(new BayilmaOlayi { Kisi = i, Vuran = m["kim"].Tam(-1), Silah = m["s"].Tam(-1), Tur = m["tur"].Metin() }); return; }
                case "kalk": { var d = AnlikKisi(i); if (d != null) d.Yarali = false; if (i == Ben) Kaldiran = -1; Kaldirildi?.Invoke(new KaldirmaOlayi { Kisi = i, Kaldiran = m["kim"].Tam(-1) }); return; }
                case "kurt": Kaldiran = m["kim"].Tam(-1); KaldiranDegisti?.Invoke(Kaldiran); return;
                case "kurtS": KaldirmaSonucu?.Invoke(m["ok"].Evet, i); return;
                case "olum":
                {
                    int kim = m["kim"].Tam(-1);
                    var d = AnlikKisi(i);
                    if (d != null) d.Sag = false;
                    var o = new OlumOlayi { Kisi = i, Olduren = kim, Silah = m["s"].Tam(-1), Tur = m["tur"].Metin(), Kafadan = m["kf"].Evet, Konum = MacCevir.Yer(m), SandikSilahi = m["g"].Tam(-1), SandikDeseni = m["sk"].Metin(), Efekt = m["ef"].Metin(), Donecek = m["rv"].Evet, SandikNo = m["sn"].Tam(i) };
                    var q = Kisi(kim);
                    if (i == Ben && kim != i && q != null && q.Gid.Length > 0) SonOlduren = q.Gid;
                    Oldu?.Invoke(o);
                    // Bot ölünce sandığı ayrıca bildirilmez (web/mac.js olum)
                    var olen = Kisi(i);
                    if (olen != null && olen.Bot && !Baslangic.Arena)
                        SandikKondu?.Invoke(new MacSandigi { Id = "s" + o.SandikNo, Tur = SandikTuru.Bot, Kisi = o.SandikNo, Konum = o.Konum, Silah = o.SandikSilahi, Desen = o.SandikDeseni, IcerikTohumu = MacSandigi.Tohum(Baslangic.MacNo, o.SandikNo) });
                    return;
                }
                case "isb": { int o = m["o"].Tam(); Isabet?.Invoke(new IsabetOlayi { Hasar = m["n"].F(), Kafadan = m["kf"].Evet, Oldurdu = o == 1, Bayiltti = o == 2, Metre = m["m"].Tam() }); return; }
                case "vr": VurulmaTepkisi?.Invoke(new TepkiOlayi { Kisi = i, Yon = m["y"].Tam(), Hasar = m["n"].Tam() }); return;
                case "vi": IsabetEfekti?.Invoke(new KisiMetni { Kisi = i, Deger = m["e"].Metin() }); return;
                case "ats": Ateskes?.Invoke(new AteskesOlayi { KalanSn = m["s"].F(), AtisSerbest = !m["g"].Evet }); return;
                case "atk": AtesEngellendi?.Invoke(m["r"].Evet); return;
                case "dis": DusmanIsareti?.Invoke(new KisiNoktasi { Kisi = i, Ek = m["by"].Tam(-1), Konum = MacCevir.Yer(m) }); return;
                case "vz": Vizilti?.Invoke(MacCevir.Yer(m["x"].Sayi(), 0, m["z"].Sayi())); return;

                // ---- yazı, jest, izleme, takip
                case "yaz": YaziGeldi?.Invoke(new MacYazisi { Kisi = i, TakimNo = m["no"].Tam(), Ad = Profil.AdTemiz(m["n"].Metin()), Metin = m["m"].Metin() }); return;
                case "yazHiz": YaziCokHizli?.Invoke(); return;
                case "emj": EmojiGeldi?.Invoke(new KisiDegeri { Kisi = i, Deger = m["n"].Tam() }); return;
                case "bkn": Izleyenler = m["L"].Metinler(); IzleyenlerDegisti?.Invoke(Izleyenler); return;
                case "dvrI": { var d = Devir(m); Takip.Istek(d); DevirIstegi?.Invoke(d); return; }
                case "dvrS": { var d = Devir(m); Takip.Sonuc(d); DevirSonucu?.Invoke(d); return; }

                // ---- eşya
                case "al": EsyaKalkti?.Invoke(new EsyaAlindi { Id = m["id"].Metin(), Kisi = i, Elle = m["el"].Evet, Adet = m["n"].Tam(-1) }); return;
                case "alyok": EsyaAlinamadi?.Invoke(m["id"].Metin(), m["yok"].Evet); return;
                case "dr": EsyaDustu?.Invoke(MacEsyasi.Coz(m)); return;
                case "sn": SandikKondu?.Invoke(MacSandigi.Coz(m["s"], Baslangic.MacNo)); return;
                case "drop": { var d = m["d"]; YardimYolda?.Invoke(new YardimUcagi { No = d[0].Tam(), Hedef = MacCevir.Yer(d[1].Sayi(), d[2].Sayi(), d[3].Sayi()), Yon = MacCevir.Aci(d[4].Sayi()), GecenSn = m["yas"].F() }); return; }
                case "dropin": YardimIndi?.Invoke(MacSandigi.Coz(m["s"], Baslangic.MacNo), m["yas"].F()); return;

                // ---- bomba ve ağır silahlar
                case "nd": BombaAtildi?.Invoke(new AtilanBomba { Kisi = i, Konum = MacCevir.Yer(m), Hiz = MacCevir.Yon(m), Sis = m["sis"].Evet }); return;
                case "pat": Patladi?.Invoke(new PatlamaOlayi { Konum = MacCevir.Yer(m), Yaricap = m["r"].F(), Bombardiman = m["bm"].Evet }); return;
                case "sis": SisAcildi?.Invoke(MacCevir.Yer(m)); return;
                case "kb": { var b = SavasBilgisi.KirmiziCoz(m); if (b != null) KirmiziBolgeAcildi?.Invoke(b); return; }
                case "kbb": KirmiziBomba?.Invoke(new DusenBomba { Konum = MacCevir.Yer(m), Sn = m["s"].F() }); return;
                case "hc": { var h = HavaHucumu.Coz(m["hc"], m["hcy"].Sayi()); if (h != null) HavaHucumuBasladi?.Invoke(h); return; }
                case "sb":
                {
                    var a = m["a"]; var h = m["h"]; var b = m["b"];
                    SahraAtesi?.Invoke(new SahraMermisi { No = m["n"].Tam(), Baslangic = MacCevir.Yer(a[0].Sayi(), a[1].Sayi(), a[2].Sayi()), Hiz = MacCevir.Yer(h[0].Sayi(), h[1].Sayi(), h[2].Sayi()), Hedef = MacCevir.Yer(b[0].Sayi(), b[1].Sayi(), b[2].Sayi()), Sn = m["s"].F() });
                    return;
                }
                case "hvn":
                {
                    var o = new HavanDurumu { No = i, Kullanan = m["b"].Tam(-1), Mermi = m["n"].Tam(), Dolu = m["q"].Tam(-1), NisanYonu = MacCevir.Aci(m["a"].Sayi()), Uzaklik = m["d"].F() };
                    var h = Havan(i);
                    if (h != null) { h.Kullanan = o.Kullanan; h.Mermi = o.Mermi; if (o.Dolu >= 0) h.Dolu = o.Dolu; h.NisanYonu = o.NisanYonu; h.Uzaklik = o.Uzaklik; }
                    HavanDegisti?.Invoke(o);
                    return;
                }
                case "hvnN":
                {
                    var o = new HavanDurumu { No = i, Kullanan = -1, Mermi = -1, Dolu = -1, NisanYonu = MacCevir.Aci(m["a"].Sayi()), Uzaklik = m["d"].F() };
                    var h = Havan(i);
                    if (h != null) { h.NisanYonu = o.NisanYonu; h.Uzaklik = o.Uzaklik; }
                    HavanNisani?.Invoke(o);
                    return;
                }
                case "hvnA":
                {
                    var h = Havan(i);
                    if (h != null) { h.Mermi = m["n"].Tam(); h.Dolu = 0; }
                    HavanAtti?.Invoke(new HavanAtisi { No = i, Kullanan = m["b"].Tam(-1), Mermi = m["n"].Tam(), MermiNo = m["id"].Metin(), NisanYonu = MacCevir.Aci(m["a"].Sayi()), Uzaklik = m["d"].F(), HedefY = m["y"].F() });
                    return;
                }
                case "hvnD":
                {
                    var h = Havan(i);
                    if (h != null) h.Dolu = 2;
                    HavanDolduruluyor?.Invoke(i);
                    return;
                }
                case "hvnP": HavanPatladi?.Invoke(new MermiPatladi { MermiNo = m["id"].Metin(), Konum = MacCevir.Yer(m), Yaricap = m["r"].F() }); return;
                case "obs":
                {
                    var o = new ObusDurumu { No = i, Nisanci = m["b"].Tam(-1), Doldurucu = m["y"].Tam(-1), Mermi = m["n"].Tam(), Dolu = m["d"].Tam() };
                    var h = Obus(i);
                    if (h != null) { h.Nisanci = o.Nisanci; h.Doldurucu = o.Doldurucu; h.Mermi = o.Mermi; h.Dolu = o.Dolu; }
                    ObusDegisti?.Invoke(o);
                    return;
                }
                case "obsN":
                {
                    var o = new ObusNisani { No = i, Yon = MacCevir.Aci(m["a"].Sayi()), Egim = MacCevir.Egim(m["e"].Sayi()) };
                    var h = Obus(i);
                    if (h != null) { h.NisanYonu = o.Yon; h.NisanEgimi = o.Egim; }
                    ObusNisanDegisti?.Invoke(o);
                    return;
                }
                case "obsD":
                {
                    var h = Obus(i);
                    if (h != null) { h.Dolu = 2; h.SonDolduran = m["b"].Tam(-1); h.TekDolduruyor = m["s"].Evet; h.DolmaSn = 0; }
                    ObusDolduruluyor?.Invoke(i, m["b"].Tam(-1), m["s"].Evet);
                    return;
                }
                case "obsA":
                    if (Obus(i) != null) { Obus(i).Dolu = 0; Obus(i).Mermi = m["n"].Tam(); }
                    ObusAtti?.Invoke(new ObusAtisi { No = i, Nisanci = m["b"].Tam(-1), Mermi = m["n"].Tam(), MermiNo = m["id"].Metin(), Yon = MacCevir.Aci(m["a"].Sayi()), Egim = MacCevir.Egim(m["e"].Sayi()) }); return;
                case "obsP": ObusPatladi?.Invoke(new MermiPatladi { MermiNo = m["id"].Metin(), Konum = MacCevir.Yer(m), Yaricap = m["r"].F() }); return;
                case "gmS": case "gmG":
                {
                    var p = m["p"]; bool yeni = m["k"].Esit("gmG"); var o = new GemiDurumu { No = i, X = p[0].Sayi(), Z = p[1].Sayi(), Yon = p[2].Sayi(), Hiz = p[3].Sayi(), Donus = p[4].Sayi(), Gaz = p[5].Sayi(), Dumen = p[6].Sayi(), Can = yeni ? 100 : m["c"].Tam(), Hal = m["h"].Tam(), Sig = m["s"].Evet, BatmaSn = m["b"].Sayi(-1) };
                    var g = Gemi(i);
                    if (g != null) { g.X = o.X; g.Z = o.Z; g.Yon = o.Yon; g.Hiz = o.Hiz; g.Donus = o.Donus; g.Gaz = o.Gaz; g.Dumen = o.Dumen; g.Can = o.Can; g.Hal = o.Hal; if (o.BatmaSn >= 0) g.BatmaSn = o.BatmaSn; if (yeni) { g.Isabet = 0; g.Yanan = Array.Empty<double[]>(); } if (yeni) for (int t = 0; t < 2; t++) { g.KuleYon[t] = 0; g.KuleEgim[t] = 4 * Math.PI / 180; g.KuleMermi[t] = 60; } }
                    if (yeni) GemiYenilendi?.Invoke(o); else GemiDegisti?.Invoke(o);
                    return;
                }
                case "gmK": { var K = m["K"].Tamlar(); var g = Gemi(i); if (g != null) g.Koltuk = K; GemiKoltuklari?.Invoke(i, K); return; }
                case "gmN":
                {
                    var o = new GemiNisani { No = i, Kule = m["ku"].Tam(m["t"].Tam()), Yon = m["a"].Sayi(), Egim = m["e"].Sayi() };
                    var g = Gemi(i);
                    if (g != null && o.Kule >= 0 && o.Kule < 2) { g.KuleYon[o.Kule] = o.Yon; g.KuleEgim[o.Kule] = o.Egim; }
                    GemiKuleNisani?.Invoke(o);
                    return;
                }
                case "gmM":
                {
                    var o = new GemiDolumu { No = i, Kule = m["ku"].Tam(m["t"].Tam()), Mermi = m["n"].Tam(), DolmaSn = m["d"].Sayi() };
                    var g = Gemi(i);
                    if (g != null && o.Kule >= 0 && o.Kule < 2) g.KuleMermi[o.Kule] = o.Mermi;
                    GemiKuleDolumu?.Invoke(o);
                    return;
                }
                case "gmA":
                {
                    var A = m["A"]; var o = new GemiAtisi { No = i, Kule = m["ku"].Tam(m["t"].Tam()), Atan = m["b"].Tam(-1), Mermi = m["n"].Tam(), Yon = m["a"].Sayi(), Egim = m["e"].Sayi(), Kimlik = new string[A.Adet], Yol = new double[A.Adet][] };
                    for (int q = 0; q < A.Adet; q++) { var d = A[q]; o.Kimlik[q] = d[0].Metin(); o.Yol[q] = new[] { d[1].Sayi(), d[2].Sayi(), d[3].Sayi(), d[4].Sayi(), d[5].Sayi(), d[6].Sayi() }; }
                    var g = Gemi(i);
                    if (g != null && o.Kule >= 0 && o.Kule < 2) { g.KuleMermi[o.Kule] = o.Mermi; g.KuleYon[o.Kule] = o.Yon; g.KuleEgim[o.Kule] = o.Egim; }
                    GemiAtti?.Invoke(o);
                    return;
                }
                case "gmP": GemiMermisiPatladi?.Invoke(new MermiPatladi { MermiNo = m["id"].Metin(), Konum = MacCevir.Yer(m), Yaricap = m["r"].F() }); return;
                case "gmB": { var g = Gemi(i); if (g != null) { g.Hal = 1; g.BatmaSn = 0; } GemiBatiyor?.Invoke(i, m["b"].Tam(-1)); return; }
                case "gmR": GemiReddi?.Invoke(m["n"].Metin(), m["m"].Tam()); return;
                case "gmH": { int d = m["d"].Tam(); GemiHedefiDegisti?.Invoke(new GemiHedefi { No = i, Durum = d, X = m["x"].Sayi(), Z = m["z"].Sayi(), Sn = m["sn"].Sayi(), Veren = m["b"].Tam(-1), Kalan = d > 0 ? m["n"].Tam() : 0, Neden = d > 0 ? null : m["n"].Metin() }); return; }
                case "gmY": { var o = new GemiYangini { No = i, Isabet = m["n"].Tam(), Can = m["c"].Tam(), Yanan = MacGemisi.YananCoz(m["Y"]) }; var g = Gemi(i); if (g != null) { g.Isabet = o.Isabet; g.Yanan = o.Yanan; g.Can = o.Can; } GemiYandi?.Invoke(o); return; }
                case "gmI": GemidenIndi?.Invoke(new GemidenInis { No = i, Konum = MacCevir.Yer(m), Neden = m["n"].Metin() }); return;
                case "gmV": { var g = Gemi(i); if (g != null) g.Can = m["c"].Tam(); GemiVuruldu?.Invoke(new GemiIsabeti { No = i, Isabet = m["n"].Tam(), EnCok = m["e"].Tam(6), Can = m["c"].Tam() }); return; }
                case "gmC": GemiCarpti?.Invoke(i); return;
                case "rkt":
                {
                    var o = new RoketDurumu { No = i, Kullanan = m["b"].Tam(-1), Mermi = m["n"].Tam(), Dolu = m["d"].Tam() };
                    var h = Roketatar(i);
                    if (h != null) { h.Kullanan = o.Kullanan; h.Mermi = o.Mermi; h.Dolu = o.Dolu; }
                    RoketDegisti?.Invoke(o);
                    return;
                }
                case "rktN":
                {
                    var o = new RoketNisani { No = i, Yon = m["a"].Sayi(), Egim = m["e"].Sayi() };
                    var h = Roketatar(i);
                    if (h != null) { h.NisanYonu = o.Yon; h.NisanEgimi = o.Egim; }
                    RoketNisanDegisti?.Invoke(o);
                    return;
                }
                case "rktD": { var h = Roketatar(i); if (h != null) h.Dolu = 2; RoketDolduruluyor?.Invoke(i); return; }
                case "rktA": { var h = Roketatar(i); if (h != null) { h.Mermi = m["n"].Tam(); h.Dolu = 0; } RoketAtti?.Invoke(new RoketAtisi { No = i, Kullanan = m["b"].Tam(-1), Mermi = m["n"].Tam(), Kimlik = m["id"].Metin(), Yol = m["p"].Sayilar() }); return; }
                case "rktP": RoketPatladi?.Invoke(new MermiPatladi { MermiNo = m["id"].Metin(), Konum = MacCevir.Yer(m), Yaricap = m["r"].F() }); return;
                case "rktB": { var B = Baslangic != null && Baslangic.Savas != null ? Baslangic.Savas.BombaSandiklari : null; if (B != null && i >= 0 && i < B.Length) B[i] = m["s"].Tam(); BombaSandigi?.Invoke(new BombaAlindi { Sandik = i, Adet = m["n"].Tam(), Stok = m["s"].Tam(), Neden = m["r"].Metin() }); return; }
                case "fzA": FuzeAtildi?.Invoke(new FuzeAtisi { No = m["n"].Tam(), Atan = i, HedefArac = m["h"].Tam(-1), Konum = MacCevir.Yer(m), Yon = MacCevir.Yon(m) }); return;
                case "fzP": FuzePatladi?.Invoke(new PatlamaOlayi { No = m["n"].Tam(), Konum = MacCevir.Yer(m), Yaricap = m["r"].F() }); return;
                case "fzU": FuzeUyarisi?.Invoke(m["s"].Tam()); return;
                case "fzM": FuzeSayisi?.Invoke(m["n"].Tam()); return;
                case "fzK": FuzeKilidiKoptu?.Invoke(); return;

                // ---- araçlar
                case "binS": BinmeYaniti?.Invoke(new BinmeSonucu { Oldu = m["ok"].Evet, Arac = i, Koltuk = m["s"].Tam(), Neden = m["n"].Metin() }); return;
                case "agr": { var a = Arac(i); if (a != null) a.Gorunum = m["g"].Metin(); AracGorunumu?.Invoke(i, m["g"].Metin()); return; }
                case "aTur": { var a = Arac(i); if (a != null) a.Turbo = m["a"].Evet; AracTurbosu?.Invoke(i, m["a"].Evet); return; }
                case "aCan": { var a = Arac(i); if (a != null) a.Can = m["h"].Tam(); AracCani?.Invoke(new AracDegeri { Arac = i, Deger = m["h"].Tam() }); return; }
                case "aLas": { var a = Arac(i); if (a != null) a.PatlakLastik = m["m"].Tam(); LastikPatladi?.Invoke(new AracDegeri { Arac = i, Deger = m["m"].Tam() }); return; }
                case "yakit": { var a = Arac(i); if (a != null) a.Yakit = m["y"].Tam(); AracYakiti?.Invoke(new AracDegeri { Arac = i, Deger = m["y"].Tam() }); return; }
                case "muh": AracMermiSayisi?.Invoke(new AracMermisi { Arac = i, Mermi = m["n"].Tam(), DolmaMs = m["b"].F() }); return;
                case "topA": TopAtesi?.Invoke(new AracAtisi { Arac = i, Atan = m["b"].Tam(-1), Konum = MacCevir.Yer(m), Yon = MacCevir.Yer(m["a"].Sayi(), m["b2"].Sayi(), m["c"].Sayi()) }); return;
                case "mgA": MakineliAtesi?.Invoke(new AracAtisi { Arac = i, Atan = -1, Konum = MacCevir.Yer(m), Yon = MacCevir.Yon(m) }); return;
                case "hvP": { var a = Arac(i); if (a != null) { a.Patladi = true; a.Can = 0; } AracPatladi?.Invoke(new AracYeri { Arac = i, Konum = MacCevir.Yer(m), Yon = MacCevir.Aci(m["r"].Sayi()) }); return; }
                case "aYeni": { var a = Arac(i); var y = new AracYeri { Arac = i, Konum = MacCevir.Yer(m), Yon = MacCevir.Aci(m["r"].Sayi()) }; if (a != null) { a.Patladi = false; a.Can = null; a.Konum = y.Konum; a.Yon = y.Yon; a.Ara.Sifirla(); } AracYenilendi?.Invoke(y); return; }
                case "hbA": HavaBombasi?.Invoke(new AracAtisi { Arac = i, Atan = -1, Konum = MacCevir.Yer(m), Yon = MacCevir.Yon(m) }); return;
                case "hbM": HavaBombaSayisi?.Invoke(new AracDegeri { Arac = i, Deger = m["n"].Tam() }); return;
                case "yrd": YardimIstendi?.Invoke(i); return;
                case "kor": Korna?.Invoke(i); return;
                case "aIn": AractanIndirildi?.Invoke(); return;
                case "duz": YerDuzeltildi?.Invoke(MacCevir.Yer(m)); return;

                // ---- harita
                case "kp":
                    if (m["s"].Evet) { KapilarSifirlandi?.Invoke(); return; }
                    foreach (var q in m["L"]) KapiDegisti?.Invoke(new KapiDegisimi { Kapi = q[0].Tam(), Durum = q[1].Tam(), Kisi = q[2].Tam(-1) });
                    return;
                case "cm": if (m["s"].Evet) CamlarSifirlandi?.Invoke(); else CamKirildi?.Invoke(m["L"].Tamlar()); return;
                case "tel": TelEzildi?.Invoke(m["l"].Tamlar()); return;
                case "kamo": KamuflajDegisti?.Invoke(new KisiDegeri { Kisi = i, Deger = m["v"].Tam() }); return;
                case "kask55": KaskDegisti?.Invoke(new KisiDegeri { Kisi = i, Deger = m["v"].Tam() }); return;

                // ---- Çanakkale
                case "c55": KalanCan?.Invoke(new CanSayisi { Kalan = m["n"].Tam(), Kapandi = m["kp"].Evet }); return;
                case "rv": RevireYatti?.Invoke(RevirKaydi.Coz(m)); return;
                case "rvc": RevirIptal?.Invoke(i); return;
                case "dog55": { var o = new DogmaOlayi { Kisi = i, Konum = MacCevir.Yer(m), Yerde = m["yd"].Evet }; Dirildi(i, o.Konum); YenidenDogdu?.Invoke(o); return; }
                case "kalk55": RevirdenKalktim?.Invoke(new RevirdenCikis { KalanCan = m["n"].Tam(), Konum = MacCevir.Yer(m), Yon = MacCevir.Bakis(m["a"].Sayi()), Silah = m["sl"].Metin(), Sarjor = m["mr"].Tam(), Yedek = m["yd"].Tam() }); return;
                case "uc55": KisiselUcagaBindim?.Invoke(m["n"].Tam(), KisiselUcak.Coz(m)); return;
                case "kale": Kale = KaleBilgisi.Coz(m); KaleDegisti?.Invoke(Kale); return;
                case "kaleH": KaleAlinmasi?.Invoke(new KaleAlinma { Takim = m["tk"].Tam(-1), Oran = m["p"].F(), Cekisme = m["c"].Evet }); return;
                case "kaleC": KaleOrtaklikYaniti?.Invoke(new KaleYaniti { Durum = m["ok"].Tam(), Neden = m["n"].Metin(), Ad = m["ad"].Metin(), Sn = m["sn"].Tam() }); return;
                case "kaleD": KaleDestekDaveti?.Invoke(new KaleDaveti { Ad = m["ad"].Metin(), Son = m["son"].Metin(), Destek = m["ds"].Tam(), Sn = m["sn"].Tam() }); return;
                case "kaleG": KaleDestekCagrisi?.Invoke(new KaleCagrisi { Bekleyen = m["b"].Tam(), Destek = m["ds"].Tam(), Sayi = m["n"].Tam(), Bitis = m["bit"].Metin() }); return;
                case "kaleI": KaleIstekleri?.Invoke(m["L"].Liste(q => new KaleIstegi { Takim = q[0].Tam(-1), Ad = q[1].Metin(), Yasayan = q[2].Tam(), Sn = q[3].Tam() })); return;
                case "kaleY": KaleYonuDegisti?.Invoke(new KaleYonu { Yon = MacCevir.Aci(m["a"].Tam() * Math.PI / 8), Kat = m["kt"].Tam() }); return;

                // ---- maç sonu ve izleme
                case "sonT":
                    TakimSonucuGeldi?.Invoke(m["L"].Liste(q => new TakimSonucu
                    {
                        Kisi = q["i"].Tam(), Gid = q["gid"].Metin(), TakimNo = q["no"].Tam(), Ad = Profil.AdTemiz(q["n"].Metin()), Oldurme = q["kills"].Tam(), Hasar = q["dmg"].Sayi(), Olum = q["olum"].Tam(), YasamaSn = q["surv"].Sayi(), Sag = q["al"].Evet,
                        Ayrildi = q["terk"].Evet, Kademe = q["kn"].Tam(-1)
                    }));
                    return;
                case "son":
                    Sonuc = MacSonucu.Coz(m);
                    if (m["prof"].Var) profil.SunucudanAl(m["prof"]); // sayaçlar ve kademe hemen güncellenir
                    SonucGeldi?.Invoke(Sonuc);
                    return;
                case "izt":
                    if (izBit) return;
                    if (!m["L"].Var) { IzlemeBit(); return; }
                    Izlenen = new IzlenenTakim
                    {
                        Takim = m["tk"].Tam(-1), Neden = m["n"].Tam(), Kisi = m["h"].Tam(-1),
                        Uyeler = m["L"].Liste(q => new IzlenenUye { Kisi = q[0].Tam(), Can = q[1].Tam(), Sag = q[2].Evet, Yarali = q[3].Evet, Oldurme = q[4].Tam(), TakimNo = q[5].Tam() })
                    };
                    IzlemeDegisti?.Invoke(Izlenen);
                    return;
                case "izbit": Kapan(MacKapanisi.IzlemeBitti); return;
                case "bitti": if (izT > 0) IzlemeBit(); Kapan(MacKapanisi.Bitti); return;

                // ---- Arena ve Ambar
                case "ark":
                {
                    var l = new List<MacKisi>();
                    foreach (var q in m["L"]) l.Add(MacKisi.Coz(q));
                    KisileriAl(l);
                    UyeYaz(m["uye"]);
                    KisilerDegisti?.Invoke(l);
                    return;
                }
                case "ar":
                {
                    var s = m["sk"]; var a = m["al"]; var e = Arena;
                    Arena = new ArenaFazi
                    {
                        Faz = m["f"].Metin(), Kalan = m["kal"].Sayi(), MacKalan = m["mk"].Sayi(m["kal"].Sayi()), MacSn = m["ms"].Tam(300), Tur = m["tur"].Tam(), TurSayisi = m["tt"].Geldi ? m["tt"].Tam() : e.TurSayisi, Savunan = m["sav"].Tam(),
                        Hedef = m["am"].Geldi ? m["am"].Tam() : e.Hedef, Skor0 = s[0].Tam(), Skor1 = s[1].Tam(), Sag0 = a[0].Tam(), Sag1 = a[1].Tam()
                    };
                    ArenaDegisti?.Invoke(Arena);
                    return;
                }
                case "art":
                {
                    var l = new List<ArenaSatiri>();
                    for (int t = 0; t < 2; t++) foreach (var q in m["L"][t]) l.Add(new ArenaSatiri { Takim = t, Kisi = q[0].Tam(), Oldurme = q[1].Tam(), Olum = q[2].Tam(), Sag = q[4].Evet, Durum = q[5].Tam() });
                    ArenaTablosu?.Invoke(l.ToArray());
                    return;
                }
                case "ars": ArenaBitti?.Invoke(new ArenaSonucu { Kazanan = m["kz"].Tam(-1), Neden = m["n"].Metin(), Skor0 = m["sk"][0].Tam(), Skor1 = m["sk"][1].Tam(), Yildiz = m["mvp"].Tam(-1), YildizOldurme = m["mo"].Tam(), MacBitti = m["bit"].Evet, YariBitti = m["yari"].Evet }); return;
                case "arb": ArenadaDogdum?.Invoke(new ArenaDogusu { Sag = m["al"].Evet, Konum = MacCevir.Yer(m), Yon = MacCevir.Bakis(m["yaw"].Sayi()), Uzun = m["uz"].Metin(null), Uzun2 = m["uz2"].Metin(null), Bomba = m["nd"].Tam(), Sis = m["ss"].Tam(), Taraf = m["tar"].Tam() }); return;
                case "ard": { var o = new KisiNoktasi { Kisi = i, Konum = MacCevir.Yer(m["x"].Sayi(), 0, m["z"].Sayi()) }; if (i != Ben) { Dirildi(i, o.Konum); ArenadaDogan?.Invoke(o); } return; }
                case "aras": ArenaSilahSecimi?.Invoke(new ArenaSilahi { Oldu = m["ok"].Evet, Silah = m["e"].Metin(), Uzun = m["uz"].Metin(null), Bomba = m["nd"].Tam(), Sis = m["ss"].Tam(), Neden = m["n"].Metin() }); return;
                case "masa": MasadanAlindi?.Invoke(new AmbarMasasi { Id = m["id"].Metin(), Silah = m["e"].Metin(), Adet = m["n"].Tam() }); return;
                default: Bilinmeyen?.Invoke(k); return;
            }
        }

        static TakipDevri Devir(JsonDeger m) => new TakipDevri { Gid = m["g"].Metin(), Sn = m["sn"].Tam(), Durum = m["d"].Metin(), Oldu = m["ok"].Evet };

        void KisiGeldi(JsonDeger m)
        {
            var l = new List<MacKisi>();
            foreach (var q in m["L"])
            {
                var k = MacKisi.Coz(q);
                l.Add(k);
                var e = Kisi(k.No);
                if (e != null && e.Gid != k.Gid && anlik[k.No] != null) { gorunen.Remove(anlik[k.No]); anlik[k.No] = null; } // numara botundu, oyuncuya geçti
            }
            KisileriAl(l);
            if (m["uye"].Var) UyeYaz(m["uye"]);
            if (m["c55"].Var && Baslangic.Savas != null) foreach (var r in m["c55"]) if (r.Adet == 2) Baslangic.Savas.Roller[r[0].Tam()] = r[1].Metin();
            KisilerDegisti?.Invoke(l);
        }

        /// <summary>Üssünde ya da yerde yeniden doğan kişinin yolu sıfırdan başlar.</summary>
        void Dirildi(int i, Vector3 yer)
        {
            var d = AnlikKisi(i);
            if (d == null) return;
            d.Sag = true;
            d.Konum = yer;
            d.Ara.Sifirla();
        }
    }
}
