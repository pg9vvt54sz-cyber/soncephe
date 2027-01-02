using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    // MacHud'un akışı: ekranların kurulması, ağdan ve durumdan gelen olayların yazıya dökülmesi (web/mac.js EL, sag66.js, ates145.js, giris.js, bolgeciz.js).
    public sealed partial class MacHud
    {
        public KontrolAyari Ayar = new KontrolAyari(); /// <summary>Kontrol ayarı değişti: cihaza yazılır.</summary>
        public Action AyarKaydet; internal float emojiT = -9; public MacYazismasi Yazisma { get; private set; } readonly HashSet<string> bildirilen = new HashSet<string>(); public HashSet<string> Bildirilen => bildirilen;
        /// <summary>Kalan kişi, öldürme, süre, güvenli bölge ve kırmızı bölge OyunDurumu'na buradan (ağdan) yazılsın mı. Maç akışı kendisi yazıyorsa kapatır.</summary>
        public bool AgdanDoldur = true; /// <summary>Haritanın karada mı sorgusu (web x, z): güvenli bölge daireleri sunucuyla aynı çıkar.</summary>
        public Func<double, double, bool> Kara;
        /// <summary>Lobiye dönülmek istendi: ayrıl, sonuçtan çık, izlemeyi bırak.</summary>
        public Action LobiyeDon; bool ayrildim; readonly Bolgeler bolge = new Bolgeler(); sealed class Bolgeler { public Bolge B; public bool belli; }
        KirmiziBolge kirmizi; float kirmiziT; bool kirmiziIcte, yaraliydi, ateskesVar, beklemede; int oldurmem, gelenN; float gelenT = -9; IsabetBilgisi sonIsabet; float isabetT = -9;

        void EkranlariKur()
        {
            Yazisma = new MacYazismasi(Istemci); bildirilen.Clear(); HD.Temizle(); yardim.Clear(); ayrildim = false; kirmizi = null; hucum = null; bolge.B = null; bolge.belli = false; yaraliydi = ateskesVar = beklemede = false; oldurmem = 0; Isaretim = null; yaraliYaz = 0; IzlenenKisi = -1;
            Serit = Ekle(new SeritEkrani()); Secim = Ekle(new HudSecimEkrani()); Ekle(new HudEtiketEkrani()); Ekle(new HudNisanEkrani()); Ekle(new HudPusulaEkrani()); Ekle(new HudMiniHaritaEkrani()); Ekle(new HudSayacEkrani()); Ekle(new HudTakimEkrani()); Ekle(new HudCubukEkrani()); Ekle(new HudDugmeEkrani()); Ekle(new YerEkrani()); Ekle(new AracEkrani()); Ekle(new DurbunEkrani()); Ekle(new AgirSilahEkrani()); if (D.harita == "canakkale") { Ekle(new GemiEkrani()); Ekle(new GemiEtiketEkrani()); } Ekle(new IzleEkrani()); if (M != null) Ekle(new KopukEkrani());
            if (D.harita == "canakkale") Ekle(new KaleEkrani()); if (Arena) Ekle(new ArenaEkrani()); else if (D.harita != "egitim") Ekle(new UcakEkrani()); if (D.harita == "egitim") Ekle(new EgitimEkrani());
            var b = M != null ? M.Baslangic : null; if (b == null) return; if (b.Donus != null) { oldurmem = b.Donus.Oldurme; if (b.Donus.GeriDonus) Mesaj("Maça geri bağlandın", 1.6f); } if (b.Savas != null) SavasAl(b.Savas); if (Bolge.Var(b.Harita) && HD.harita != null) bolge.B = new Bolge(b.Harita, b.Tohum, HD.harita.YariX, HD.harita.yariZ, Kara);
        }

        // ---------------------------------------------------------------- bağlama
        void OlaylariBagla()
        { SonBagla();
            D.Duyuru += Mesaj; D.Oldurme += OldurmeGeldi; D.Isabet += IsabetYerel; D.HasarAldim += HasarGeldi; D.SesDuyuldu += SesGeldi; D.EsyaAlindi += AlindiGeldi; if (M == null) return;
            M.KisilerDegisti += KisilerGeldi; M.SavasBasladi += SavasAl; M.Bayildi += BayildiGeldi; M.Kaldirildi += KaldirildiGeldi; M.Oldu += OlduGeldi; M.Isabet += IsabetAg; M.AtesEngellendi += AtesEngel; M.DusmanIsareti += DusmanGeldi; M.YaziGeldi += YaziGeldi; M.YaziCokHizli += CokHizli; M.IzleyenlerDegisti += IzleyenGeldi;
            M.YardimYolda += YardimYolda; M.YardimIndi += YardimIndi; M.KirmiziBolgeAcildi += KirmiziGeldi; M.HavaHucumuBasladi += HucumGeldi; M.YardimIstendi += YardimIstedi_; M.DevirIstegi += DevirIstedi; M.DevirSonucu += DevirSonuc; M.EmojiGeldi += EmojiGeldi; M.CanDegisti += CanGeldi; if (Istemci != null) Istemci.Sohbet.OzelGeldi += OzelGeldi;
        }
        void OlaylariCoz()
        { SonCoz();
            D.Duyuru -= Mesaj; D.Oldurme -= OldurmeGeldi; D.Isabet -= IsabetYerel; D.HasarAldim -= HasarGeldi; D.SesDuyuldu -= SesGeldi; D.EsyaAlindi -= AlindiGeldi; if (M == null) return;
            M.KisilerDegisti -= KisilerGeldi; M.SavasBasladi -= SavasAl; M.Bayildi -= BayildiGeldi; M.Kaldirildi -= KaldirildiGeldi; M.Oldu -= OlduGeldi; M.Isabet -= IsabetAg; M.AtesEngellendi -= AtesEngel; M.DusmanIsareti -= DusmanGeldi; M.YaziGeldi -= YaziGeldi; M.YaziCokHizli -= CokHizli; M.IzleyenlerDegisti -= IzleyenGeldi;
            M.YardimYolda -= YardimYolda; M.YardimIndi -= YardimIndi; M.KirmiziBolgeAcildi -= KirmiziGeldi; M.HavaHucumuBasladi -= HucumGeldi; M.YardimIstendi -= YardimIstedi_; M.DevirIstegi -= DevirIstedi; M.DevirSonucu -= DevirSonuc; M.EmojiGeldi -= EmojiGeldi; M.CanDegisti -= CanGeldi; if (Istemci != null) Istemci.Sohbet.OzelGeldi -= OzelGeldi;
        }

        // ---------------------------------------------------------------- savaş olayları
        void SavasAl(SavasBilgisi s) { if (s.Kirmizi != null) KirmiziGeldi(s.Kirmizi); if (s.Hucum != null) HucumGeldi(s.Hucum); }
        void KirmiziGeldi(KirmiziBolge b) { kirmizi = b; kirmiziT = Zaman; kirmiziIcte = false; if (!KirmiziIcinde()) Mesaj("Kırmızı bölge açıldı · haritada kırmızı yere bomba yağacak", 3.6f); }
        void HucumGeldi(HavaHucumu h) { hucum = h; hucumT = Zaman; }
        bool KirmiziIcinde() { if (kirmizi == null) return false; var p = D.konum - kirmizi.Merkez; return p.x * p.x + p.z * p.z < kirmizi.Yaricap * kirmizi.Yaricap; }
        /// <summary>Kişinin görünen adı; ben: kendi adım.</summary>
        public string KisiAdi(int no) { if (M == null) return ""; if (no == M.Ben && Istemci != null) return Istemci.Profil.Ad; var u = M.Uye(no); return u != null && u.Ad.Length > 0 ? u.Ad : M.Ad(no); }
        bool Dost(int no) => M != null && (no == M.Ben || M.Uye(no) != null);
        /// <summary>Olay satırında gösterilir mi: gerçek oyuncu, takım ya da arena; yapay oyuncuların kendi aralarındaki olaylar yazılmaz.</summary>
        bool Onemli(int a, int b) { if (Arena || Dost(a) || Dost(b)) return true; var k = M.Kisi(a); return k != null && !k.Bot; }
        OldurmeSatiri SatirYap(int olen, int olduren, int silahNo, string tur, bool kafa)
        {
            var a = M.Kisi(olduren); var b = M.Kisi(olen); var o = new OldurmeSatiri { olen = KisiAdi(olen), olduren = olduren >= 0 && olduren != olen ? KisiAdi(olduren) : "", silah = AgTablo.SilahAdi(silahNo) ?? "", tur = string.IsNullOrEmpty(tur) ? "mermi" : tur, kafadan = kafa, benOldum = olen == M.Ben, benOldurdum = olduren == M.Ben && olen != M.Ben, takimdan = Dost(olduren) && olduren != M.Ben, oldurenUlke = a != null ? a.Ulke : "", olenUlke = b != null ? b.Ulke : "" };
            string gor = null; var k = M.AnlikKisi(olduren); if (k != null && k.Arac >= 0) { var v = M.Arac(k.Arac); if (v != null) gor = v.Gorunum; } if (a != null) o.desen = DesenVeri.Olduren(a.Desen, o.silah, o.tur, gor); return o;
        }
        void BayildiGeldi(BayilmaOlayi b)
        {
            if (b.Kisi == M.Ben) { Serit.Olay("Yaralandın! Takım arkadaşın seni kaldırabilir", true); Mesaj("YARALANDIN · arkadaşına doğru sürün", 3); return; }
            if (b.Vuran == M.Ben) { var o = SatirYap(b.Kisi, b.Vuran, b.Silah, b.Tur, false); o.bayiltma = true; OldurmeGeldi(o); } else if (Dost(b.Kisi)) Serit.Olay(KisiAdi(b.Kisi) + " yaralandı"); else if (Dost(b.Vuran)) { var o = SatirYap(b.Kisi, b.Vuran, b.Silah, b.Tur, false); o.bayiltma = true; OldurmeGeldi(o); }
            if (Dost(b.Kisi)) Mesaj(KisiAdi(b.Kisi) + " bayıldı · İLK YARDIM yap", 3);
        }
        void KaldirildiGeldi(KaldirmaOlayi k) { if (k.Kisi == M.Ben) Mesaj("Kaldırıldın! Ayağa kalk", 2); else if (Dost(k.Kisi)) Serit.Olay(KisiAdi(k.Kisi) + " kaldırıldı"); }
        void OlduGeldi(OlumOlayi o)
        {
            HD.DusmanSil(o.Kisi); if (o.Kisi == M.Ben && o.Donecek) { var kl = Ekran<KaleEkrani>(); if (kl != null) kl.RevireGotur(); } bool ben = o.Olduren == M.Ben && o.Kisi != M.Ben; if (ben) oldurmem++; if (Izle && o.Olduren == IzlenenKisi && o.Kisi != o.Olduren) IzlenenOldurme++; if (!Onemli(o.Kisi, o.Olduren)) return; var s = SatirYap(o.Kisi, o.Olduren, o.Silah, o.Tur, o.Kafadan); s.sayi = oldurmem; OldurmeGeldi(s);
        }
        void OldurmeGeldi(OldurmeSatiri s) { if (Serit != null) Serit.Oldurme(s); }
        // aynı isabet hem yerel hesaptan hem sunucudan gelebilir: 0,3 sn içinde ikincisi yalnız uzaklığı tamamlar
        void IsabetYerel(IsabetBilgisi b) => IsabetGoster(b, 0); void IsabetAg(IsabetOlayi o) => IsabetGoster(new IsabetBilgisi { hasar = o.Hasar, kafadan = o.Kafadan, oldurdu = o.Oldurdu, bayiltti = o.Bayiltti }, o.Metre);
        void IsabetGoster(IsabetBilgisi b, int metre) { if (metre == 0 && Zaman - isabetT < .3f && b.oldurdu == sonIsabet.oldurdu && b.bayiltti == sonIsabet.bayiltti && Mathf.Abs(b.hasar - sonIsabet.hasar) < .6f) return; if (metre > 0 && Zaman - isabetT < .3f && b.renk.a == 0) b.renk = sonIsabet.renk; sonIsabet = b; isabetT = Zaman; Ekran<HudNisanEkrani>().Isabet(b, metre); }
        void HasarGeldi(float n, float yonu) { Serit.Hasar(yonu); if (Ayar.vibrate) Y.Cihaz.Titret(Mathf.Clamp((int)(n * 3), 20, 120)); } int kaskOnce;
        void CanGeldi(CanOlayi c) { if (kaskOnce > 0 && c.KaskSeviyesi == 0 && c.Hasar > 0) Mesaj("Kask kırıldı!", 1.5f); kaskOnce = c.KaskSeviyesi; }
        void AtesEngel(bool yeni) { if (Zaman - engelT < 3) return; engelT = Zaman; Mesaj(yeni ? "Bu oyuncu yeni indi, birkaç saniye korunuyor" : "Koruman sürüyor · henüz kimseyi vuramazsın", 1.8f); } float engelT = -9;
        void SesGeldi(SesIzi s) { HD.SesEkle(s, GorusYeri, Zaman); if (s.kisi > 0 && M != null && M.Faz != "bekle" && M.Dusman(s.kisi - 1)) HD.AdamEkle(s.kisi - 1, s.konum, Zaman, true); } void DusmanGeldi(KisiNoktasi k) => HD.DusmanEkle(k.Kisi, k.Ek, k.Konum, Zaman); void AlindiGeldi(string id, int n) => Serit.Alindi(id, n);
        void YardimYolda(YardimUcagi u) => Mesaj("Yardım uçağı geliyor · gökyüzüne bak", 3); void YardimIndi(MacSandigi s, float yas) { HD.sandiklar.Add(new MacHaritaDurumu.Sandik { id = s.Id, yer = s.Konum, t = Zaman, yerde = true }); if (yas < 5) Mesaj("Yardım sandığı indi · haritadaki kırmızı işarete git", 3); }
        /// <summary>Yardım sandığı boşaldı: haritada soluk kalır.</summary>
        public void YardimBosaldi(string id) { foreach (var s in HD.sandiklar) if (s.id == id) s.bos = true; }
        void YardimIstedi_(int no) { if (no == M.Ben) { Mesaj("Takımına yardım çağrısı gitti", 1.6f); return; } if (!Dost(no)) return; yardim[no] = Zaman; string m = KisiYeri(no, out var y, out _) ? " · " + Sayilar.Metre(Mathf.RoundToInt(Vector3.Distance(y, D.konum))) : ""; Mesaj(KisiAdi(no) + " yardım istiyor" + m, 3); }

        // ---------------------------------------------------------------- kişiler, yazı, takip
        void KisilerGeldi(IReadOnlyList<MacKisi> L)
        {
            if (L == null || Arena) return; int n = 0; foreach (var k in L) { if (k.No == M.Ben || k.Bot || k.Ad.Length == 0) continue; if (++n > 2) return; if (Zaman - gelenT > 1) gelenN = 0; if (gelenN++ > 1) return; gelenT = Zaman; Serit.Olay(k.Ad + (M.Faz == "bekle" ? " bekleme alanına geldi" : Dost(k.No) ? " takımına katıldı" : " maça katıldı")); }
        }
        void YaziGeldi(MacYazisi y)
        {
            bool ben = y.Kisi == M.Ben; var e = Y.Bul<YazismaEkrani>(); Yazisma.Gelen(new MacYazismasi.Satir { kisi = y.Kisi, no = y.TakimNo, ad = y.Ad, metin = y.Metin }, ben, e != null && e.TakimGorunuyor); if (e == null) Serit.MacYazisi(y.Ad, y.Metin, HaritaCizimi.TakimRengi(y.TakimNo), false);
        }
        void OzelGeldi(string gid, SohbetIletisi m) { Yazisma.surum++; if (Y.Bul<YazismaEkrani>() == null) Serit.MacYazisi(Yazisma.Ad(gid), m.Metin, "#ffd777", true); }
        void CokHizli() => Mesaj("Çok hızlı yazıyorsun, biraz bekle", 1.6f); void IzleyenGeldi(string[] L) { Yazisma.izleyen = L; Yazisma.surum++; }
        void EmojiGeldi(KisiDegeri e) => Ekran<HudEtiketEkrani>().Emoji(e.Kisi, e.Deger);
        void DevirIstedi(TakipDevri d) { var u = Ekran<UcakEkrani>(); if (u != null) u.DevirGeldi(d); } string GidAd(string gid) { if (M != null) foreach (var u in M.Uyeler) if (u.Gid == gid) return u.Ad; return "Takım arkadaşın"; }
        void DevirSonuc(TakipDevri d) { string a = GidAd(d.Gid); Mesaj(d.Oldu ? "Takip liderliği " + a + " oyuncusuna geçti" : d.Durum == "bekle" ? a + " onayı bekleniyor" : d.Durum == "red" ? a + " devralmayı reddetti" : d.Durum == "sure" ? a + " yanıt vermedi" : d.Durum == "iptal" ? "Devretme iptal edildi" : "Devretme isteği artık geçerli değil", 1.8f); }

        float yaraliYaz; // yaralı yazısı karede değil 0,15 sn'de bir kurulur
        // ---------------------------------------------------------------- her kare
        void Akis(float dt)
        {
            SonKare(); if (D == null) return; UzunBasma(); HD.Eskit(Zaman); AdamBak(dt); if (AgdanDoldur && M != null) Doldur_(); if (D == null) return;
            if (kirmizi != null) { float g = kirmizi.GecenSn + Zaman - kirmiziT; if (g > kirmizi.UyariSn + kirmizi.SureSn) { kirmizi = null; if (AgdanDoldur) D.kirmiziBolge = default; } else { if (AgdanDoldur) D.kirmiziBolge = new Vector3(kirmizi.Merkez.x, kirmizi.Merkez.z, kirmizi.Yaricap); bool ic = D.sag && !Ucus && KirmiziIcinde(); if (ic && !kirmiziIcte) Mesaj("KIRMIZI BÖLGEDESİN · Buradan uzaklaş ya da bir eve gir", 3.6f); kirmiziIcte = ic; } }
            // ortadaki geri sayım: bekleme alanı, sonra ateşkes
            if (M != null && M.Faz == "bekle" && !Arena) { int sn = (int)Math.Ceiling(-M.SavasSn); if (sn > 0) { beklemede = true; Serit.GeriSay(sn, "saniye sonra uçağa bineceksiniz", "Silahları dene · atışlar can ve istatistiklere sayılmaz"); } else if (beklemede) { beklemede = false; Serit.GeriSay(0, "", ""); } }
            else if (D.ateskesSn > 0) { ateskesVar = true; bool h = D.ateskesHerkes; ateskesHerkesti = h; Serit.GeriSay(Mathf.CeilToInt(D.ateskesSn), h ? "ATEŞKES" : "KORUMA", h ? "Kimse kimseyi vuramaz · silahını topla" : "Kimse seni vuramaz, sen de vuramazsın · silahını topla"); }
            else if (ateskesVar || beklemede) { Serit.GeriSay(0, "", ""); if (ateskesVar) Mesaj(ateskesHerkesti ? "Ateşkes bitti · savaş başladı!" : "Koruman bitti", 2.4f); ateskesVar = beklemede = false; }
            if (D.yarali && D.sag && !Izle) { int k = M != null ? M.Kaldiran : -1; if (k >= 0) { if (k != sonKaldiran) { sonKaldiran = k; kaldirT = Zaman; yaraliYaz = 0; } if (Zaman >= yaraliYaz) Mesaj(KisiAdi(k) + " seni kaldırıyor · %" + Mathf.Min(99, (int)((Zaman - kaldirT) / 4 * 100)), .4f); } else { sonKaldiran = -1; if (Zaman - yaraliT > 3 && D.kanSn > 0 && Zaman >= yaraliYaz) Mesaj("YARALI · kaldırılmazsan " + Sayilar.Al(Mathf.CeilToInt(D.kanSn)) + " sn", .4f); } if (Zaman >= yaraliYaz) yaraliYaz = Zaman + .15f; if (!yaraliydi) yaraliT = Zaman; } else sonKaldiran = -1; yaraliydi = D.yarali;
        }
        /// <summary>Oyuncunun gözüyle gördüğü rakip haritada da görünür; duvarın arkasındaki görünmez. Karede en çok iki kişi yoklanır.</summary>
        void AdamBak(float dt)
        {
            if (M == null || Izle || !D.sag || M.Faz == "bekle" || Gorur == null) return; var L = M.Anlik; if (L.Count == 0) return; for (int n = 0, isin = 0; n < L.Count && isin < 2 && n < 24; n++)
            {
                if (++adamSira >= L.Count) adamSira = 0; var k = L[adamSira]; if (k == null || !k.Sag || !M.Dusman(k.No) || !KisiYeri(k.No, out var y, out _)) continue; if ((y - KameraYer).sqrMagnitude > 420f * 420f) continue; var g = y + new Vector3(0, k.Durus == 2 || k.Yarali ? .35f : 1.2f, 0); if (!Ekrana(g, out float ex, out float ey) || ex < 0 || ey < 0 || ex > Y.En || ey > Y.Boy) continue; isin++; if (Gorur(KameraYer, g)) HD.AdamEkle(k.No, y, Zaman, false);
            }
        }
        int adamSira; public Func<Vector3, Vector3, bool> Gorur;
        int sonKaldiran = -1; float kaldirT, yaraliT; bool ateskesHerkesti;
        void Doldur_()
        {
            if (M.Baslangic == null) return; if (M.Sayim.Sag > 0) D.sagKalan = M.Sayim.Sag; D.oldurme = oldurmem; D.sureSn = Math.Max(0, M.SavasSn); var b = bolge.B; if (b == null || M.Faz != "savas") return; var a = b.An(M.SavasSn); if (!a.Belli) { D.bolge.var = false; D.bolge.kalanSn = (float)a.Kalan; return; }
            if (!bolge.belli) { bolge.belli = true; if (M.SavasSn < 9000 && !Izle) Mesaj("ALAN BAŞLADI · Haritadaki beyaz çembere git", 4); } var m = a.Merkez; var s = a.SiradakiMerkez; float dx = D.konum.x - m.x, dz = D.konum.z - m.z; D.bolge = new BolgeGostergesi { var = true, merkez = new Vector2(m.x, m.z), yaricap = (float)a.R, sonrakiMerkez = new Vector2(s.x, s.z), sonrakiYaricap = (float)a.SiradakiR, kalanSn = (float)a.Kalan, hasar = (float)a.Hasar, asama = a.Asama, daraliyor = a.Daraliyor, disarida = !Ucus && dx * dx + dz * dz > a.R * a.R };
        }

        // ---------------------------------------------------------------- menü istekleri
        /// <summary>Düğme düzenleyicisini açar (Ayarlar › Kontroller).</summary>
        public void DuzenAc() => DuzenAc(false);
        /// <summary>arac: düzenleyici araç düğmeleriyle açılır.</summary>
        public void DuzenAc(bool arac) { if (D == null || Duzenleniyor) return; PencereleriKapat(); Pencere(new DuzenEkrani { arac = arac }); }
        /// <summary>Maçtan ayrılır; onay menüde alınır.</summary>
        public void MactanAyril() { if (ayrildim) return; ayrildim = true; if (Islem != null) Islem.MactanCik(); }
    }
}
