using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Lobinin kuralları (web/game.js 2074-2100, 2317-2327): seçili harita ve tür, HAZIR OL / BAŞLAT, maç arama, davetler.</summary>
    public sealed partial class Oturum
    {
        static readonly string[] TurAdi = { "tekli", "ikili", "manga" }, TurYazi = { "Tekli", "İkili", "4’lü" }; static readonly int[] TurBoy = { 1, 2, 4 };
        bool egitim; double hazirUyari = -1e9;
        /// <summary>Maç aramasının başladığı an (Y.Zaman).</summary>
        public double AramaBasi { get; private set; }

        partial void Baglan(AgIstemci a)
        {
            egitim = a.Lobi != null && Y.Cihaz.Oku("egitim", "") == "1";
            a.Lobi.DavetGeldi += d => { if (a == Istemci) Soru(new DavetKutusu { baslik = "TAKIM DAVETİ", kim = d.Ad, yazi = " seni takımına çağırıyor.", evet = "KATIL", hayir = "REDDET", yanit = k => { a.Lobi.DavetYanitla(d, k); return Task.CompletedTask; } }); };
            a.Lobi.IstekGeldi += i => { if (a == Istemci) Soru(new DavetKutusu { baslik = "TAKIMA KATILMA İSTEĞİ", kim = i.Ad, yazi = " takımına katılmak istiyor.", evet = "KABUL ET", hayir = "REDDET", yanit = k => a.Lobi.IstekYanitla(i, k) }); };
            a.OzelOda.DavetGeldi += d => { if (a == Istemci) Soru(new DavetKutusu { baslik = "ÖZEL ODA DAVETİ", kim = d.Ad, yazi = " seni odasına çağırıyor · " + HaritaBilgi.AdBul(d.Harita) + " · " + d.Kisi + "/" + d.EnCok, evet = "GİR", hayir = "REDDET", yanit = async k => { if (!k) return; await a.OzelOda.Gir(d.No); OdaAc(); } }); };
            a.OzelOda.Kapandi += s => { if (a == Istemci) Y.Uyari(s); };
            a.Mac.DonusOnerisi += m => { if (a == Istemci) Y.Ac(new OnayPenceresi { baslik = "MAÇIN DEVAM EDİYOR", alt = HaritaBilgi.AdBul(m.Harita) + " maçından çıktın ama maç hâlâ sürüyor. Kaldığın yerden devam edebilirsin. Lobiyi seçersen maçtan ayrılırsın.", hayir = "LOBİ", hayirIsi = () => a.Mac.DonmeyiBirak(), evet = "MAÇA TEKRAR GİR", isi = async () => { await a.Eslesme.Don(); } }); };
            a.Profil.Yazildi += SecimYolla; a.Hesap.Degisti += SecimYolla; SecimYolla();
            BaglanSosyal(a); BaglanOdul(a); BaglanYonetim(a);
        }
        /// <summary>Takıma ve maça gösterilen ad, karakter, silah, kıyafet ve desen kodları.</summary>
        void SecimYolla()
        {
            var a = Istemci; if (a == null || a.Hesap.Bilgi == null) return; var p = a.Profil; var s = new KisiSecimi { Ad = p.Ad, Karakter = p.Karakter, Silah = p.Silah, Bilgisayar = Uygulama.Bilgisayar }; KodYaz(p, s);
            var e = a.Lobi.Secim; if (e != null && e.Ad == s.Ad && e.Karakter == s.Karakter && e.Silah == s.Silah && e.Kusam == s.Kusam && e.Desen == s.Desen && e.Bilgisayar == s.Bilgisayar) return; a.Lobi.SecimYaz(s);
        }
        partial void KodYaz(Profil p, KisiSecimi s);
        partial void BaglanSosyal(AgIstemci a);
        partial void BaglanOdul(AgIstemci a);

        // ---------------------------------------------------------------- üst üste gelen sorular sırayla gösterilir
        readonly Queue<DavetKutusu> sorular = new Queue<DavetKutusu>();
        void Soru(DavetKutusu k) { k.gelis = Y.Zaman; sorular.Enqueue(k); if (Y.Bul<DavetKutusu>() == null) SonrakiSoru(); }
        internal void SonrakiSoru() { while (sorular.Count > 0) { var k = sorular.Dequeue(); if (Y.Zaman - k.gelis > 25) continue; Y.Ac(k); return; } }

        // ---------------------------------------------------------------- harita ve tür
        public string HaritaAdi => egitim && Istemci.Lobi.KisiSayisi < 2 ? "egitim" : Istemci.Lobi.GecerliHarita;
        public HaritaBilgi Harita => HaritaBilgi.Al(HaritaAdi);
        public bool Takimda => Istemci.Lobi.TakimKodu != null;
        public bool Lider => Istemci.Lobi.BenLider;
        /// <summary>Kendi seçimim: 0 tekli, 1 ikili, 2 dörtlü. Takım büyükse takıma göre yükselir.</summary>
        public int Tur { get { string m = Istemci.Lobi.GecerliMod; int i = m.StartsWith("tekli", StringComparison.Ordinal) ? 0 : m.StartsWith("ikili", StringComparison.Ordinal) ? 1 : 2, n = Istemci.Lobi.KisiSayisi; return n > TurBoy[i] ? n > 2 ? 2 : 1 : i; } }
        public bool Fpp => Istemci.Lobi.GecerliMod.EndsWith("1", StringComparison.Ordinal);
        public static string TurunAdi(int i) => TurYazi[i];
        public static int TurunBoyu(int i) => TurBoy[i];
        /// <summary>Otomatik takım: takımda liderin seçimi geçerlidir.</summary>
        public bool OtoTakim { get { var l = Istemci.Lobi; if (!l.BenLider) foreach (var u in l.Uyeler) if (u.Gid == l.Lider && u.Mod.Length > 0) return u.Doldur; return l.Doldur; } }

        /// <summary>Haritayı seçer; yalnız lider.</summary>
        public void HaritaSec(string k)
        {
            if (!Lider) { Y.Uyari("Haritayı ve maç türünü takım lideri seçer."); return; }
            egitim = k == "egitim"; Y.Cihaz.Yaz("egitim", egitim ? "1" : ""); if (!egitim) Istemci.Lobi.Harita = k; Y.Cihaz.Tik(); Duyur(Konu.Lobi);
        }
        public void TurSec(int i)
        {
            if (!Lider) { Y.Uyari("Maç türünü takım lideri seçer."); return; }
            int n = Istemci.Lobi.KisiSayisi; if (TurBoy[i] < n) { Y.Uyari($"Takımın {n} kişi: {TurYazi[i]} seçilemez."); return; }
            Istemci.Lobi.Mod = TurAdi[i]; Y.Cihaz.Tik();
        }
        public void BakisSec(bool birinci) { if (!Lider) { Y.Uyari("Bakışı takım lideri seçer."); return; } Istemci.Lobi.Fpp = birinci; Y.Cihaz.Tik(); }
        public void OtoDegis() { if (!Lider) { Y.Uyari("Otomatik takımı takım lideri seçer."); return; } Istemci.Lobi.Doldur = !Istemci.Lobi.Doldur; Y.Cihaz.Tik(); }

        public string TurYazisi { get { var h = Harita; int n = Istemci.Lobi.KisiSayisi; return h.Yerel ? "Tek Kişilik" : h.Arena ? (h.Anahtar == "ambar" ? "Takım 4v4" : "Arena 8v8") + (Takimda ? $" ({n}/4)" : "") : TurYazi[Tur] + (Takimda ? $" ({n}/{TurBoy[Tur]})" : ""); } }
        public string EtiketYazisi { get { var h = Harita; return h.Yerel ? "Serbest Çalışma" : h.Arena ? "Takım Savaşı" : $"Klasik - {(Fpp ? 1 : 3)}. Şahıs"; } }
        public bool OtoGorunur { get { var h = Harita; return !h.Arena && !h.Yerel && TurBoy[Tur] > Istemci.Lobi.KisiSayisi; } }
        public string BaslaYazisi => Harita.Yerel || Lider ? "BAŞLAT" : Istemci.Lobi.Hazir ? "HAZIR" : "HAZIR OL";

        // ---------------------------------------------------------------- başlat
        /// <summary>BAŞLAT / HAZIR OL düğmesi.</summary>
        public void Basla()
        {
            var l = Istemci.Lobi; if (Istemci.OzelOda.Oda != null) { OdaAc(); return; }
            if (Istemci.Eslesme.Durum != EslesmeDurumu.Yok) return;
            if (Harita.Yerel) { if (l.KisiSayisi > 1) { Y.Uyari("Eğitim alanı tek kişilik · girmek için takımdan ayrıl ya da başka harita seç"); return; } HaritaHazirla(Uygulama.EgitimeGir); return; }
            if (!Istemci.Baglanti.Bagli) { Y.Uyari("Sunucuya bağlı değilsin. Bağlantı gelince yeniden dene."); return; }
            if (Takimda && !Lider) { l.Hazir = !l.Hazir; Y.Uyari(l.Hazir ? "Hazırsın · maçı takım lideri başlatır" : "Hazır değilsin"); return; }
            bool zorla = false;
            if (Takimda && l.KisiSayisi > 1)
            {
                string bek = ""; foreach (var u in l.Uyeler) if (!u.Hazir) bek += (bek.Length > 0 ? ", " : "") + u.Ad;
                if (bek.Length > 0 && Y.Zaman - hazirUyari > 5) { hazirUyari = Y.Zaman; Y.Uyari(bek + " hazır değil · yine de başlatmak için tekrar dokun"); return; }
                zorla = bek.Length > 0; hazirUyari = -1e9;
            }
            HaritaHazirla(() => MacAra(zorla));
        }
        async void MacAra(bool zorla)
        {
            AramaBasi = Y.Zaman; try { await Istemci.Eslesme.Ara(zorla); }
            catch (AgHata h) { if (h.Kod == "hazir") { hazirUyari = Y.Zaman; Y.Uyari(h.Message + " · yine de başlatmak için tekrar dokun"); } else if (h.Kod != "iptal") Y.Uyari(Ekran.Hata(h)); }
        }
        public async void AramayiBirak() { try { await Istemci.Eslesme.Iptal(); } catch (AgHata h) { if (!h.Belirsiz) Y.Uyari(h.Message); } }
        /// <summary>Arkadaşın maçını izler.</summary>
        public async void MacIzle(string gid) { try { await Istemci.Eslesme.Izle(gid); } catch (AgHata h) { Y.Uyari(Ekran.Hata(h)); } }

        /// <summary>Haritanın içeriği cihazda yoksa sorar, iner, sonra işi yapar.</summary>
        public void HaritaHazirla(Action sonra) => HaritaHazirla(HaritaAdi, sonra);
        public void HaritaHazirla(string harita, Action sonra)
        {
            var p = Uygulama.Paketler; var h = HaritaBilgi.Al(harita); long b = 0; if (p != null) foreach (var x in h.Birimler) b += p.Eksik(x);
            if (b <= 0) { sonra(); return; }
            if (p.Iniyor) { Y.Uyari("Paketler iniyor. Bitince maça girebilirsin."); Y.Ac(new IndirmelerEkrani()); return; }
            Y.Onayla($"{h.Ad} haritası bu cihazda yok. {Guncelleme.HizOlcer.BoyutYazi(b)} iner, bir kez indirmen yeterli.", "İndir ve gir", () => { Indir(h.Birimler, sonra); return Task.CompletedTask; });
        }
        async void Indir(string[] birimler, Action sonra)
        {
            var e = Y.Ac(new IndirmelerEkrani()); var p = Uygulama.Paketler;
            if (await p.Indir(birimler)) { if (e.Acik) e.Kapat(); sonra(); } else Y.Uyari(p.Hata.Length > 0 ? p.Hata : "İndirme durduruldu. İnen kısım saklandı.");
        }
        public void OdaAc() { if (Y.Bul<OdaEkrani>() == null) Y.Ac(new OdaEkrani()); }
    }

    /// <summary>Takım daveti, katılma isteği ve oda daveti kutusu: sağ üstte 25 sn durur (web #istToast).</summary>
    public sealed class DavetKutusu : Ekran
    {
        public string baslik, kim, yazi, evet, hayir; public Func<bool, Task> yanit; internal double gelis;
        public override bool Kaplar => false; public override int Kat => 120; public override void Geri() => Bitir(false);
        public override void Acildi() => Y.Cihaz.Titret(20);
        public override void Saniye() { if (Y.Zaman - gelis > 25) Bitir(false); }
        void Bitir(bool kabul) => Is(async () => { try { await yanit(kabul); } finally { Kapat(); ((Oturum)Y.Baglam).SonrakiSoru(); } });
        public override Dugum Ciz() => new Dugum().Ekle(Dugum.Sutun(
            Dugum.Yaz(baslik, 12, Tip.C7, Tema.Altin).Italik().Ara(1.2f).Lh(1.3f), Dugum.Yaz(14, Tip.B7, "#eef0f2", Dugum.P(kim, Tema.Altin2), Dugum.P(yazi)).Lh(1.4f).Dis(4, 0, 10, 0),
            Dugum.Satir(Kit.AltinDugme(evet, () => Bitir(true), 40).Esne(), Kit.Dugme(hayir, () => Bitir(false), 40).Esne()).Bosluk(10).Etkin(!Mesgul))
            .Mutlak(84, Y.GR + 14).En(Math.Min(330, Y.En * .8f)).Ic(12, 14).Zemin("linear-gradient(100deg,#1b1f24,#15181c)").Kenar(1, Tema.Altin).Golge("0 10px 30px rgba(0,0,0,.6)").Canlandir(Canli.SagdanGel, .25f).Tikla(() => { }, true));
    }
}
