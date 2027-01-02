using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    public enum MacDurumu
    {
        Yok,
        /// <summary>Sunucu maçı açtı, sahne kuruluyor: olaylar <see cref="Mac.SahneHazir"/> çağrılana kadar sırada bekler.</summary>
        Yukleniyor,
        Oyunda,
        /// <summary>Maç bitti ya da kapandı; sonuç ekranı açık olabilir.</summary>
        Kapandi
    }

    public enum MacKapanisi { Bitti, IzlemeBitti, SenYokkenBitti, IzlemeKoptu }

    /// <summary>Süren maça dönüş önerisi ('welcome' iletisindeki mac).</summary>
    public sealed class SurenMac { public long MacNo; public string Mod = "", Harita = "", Faz = ""; }

    /// <summary>
    /// Maçın ağ tarafı (web/mac.js). Can, hasar, ölüm, eşya ve sonuç yalnız sunucunun olaylarıyla değişir; burada hiçbiri hesaplanmaz.
    /// Kullanım: <see cref="Basladi"/> gelince sahne kurulur, <see cref="SahneHazir"/> çağrılır, sonra her kare <see cref="DurumGonder(in YerelDurum)"/>.
    /// </summary>
    public sealed partial class Mac
    {
        readonly AgBaglanti ag;
        public AgBaglanti Baglanti => ag;
        readonly Profil profil;
        readonly AgKisi[] anlik = new AgKisi[256];
        readonly List<AgKisi> gorunen = new List<AgKisi>(128);
        readonly Queue<JsonDeger> kuyruk = new Queue<JsonDeger>();
        MacKisi[] kisiler = Array.Empty<MacKisi>();
        MacAraci[] araclar = Array.Empty<MacAraci>();

        public MacDurumu Durum { get; private set; }
        public bool Acik => Durum == MacDurumu.Yukleniyor || Durum == MacDurumu.Oyunda;
        public MacBaslangic Baslangic { get; private set; }
        public int Ben => Baslangic != null ? Baslangic.Ben : -1;
        /// <summary>bekle, savas (arenada da savas); maç yoksa boş.</summary>
        public string Faz => Baslangic != null ? Baslangic.Faz : "";
        /// <summary>Kişi numarasına göre dizin; boşluklar null olabilir.</summary>
        public IReadOnlyList<MacKisi> Kisiler => kisiler;
        /// <summary>Takım arkadaşlarım; kendim hariç.</summary>
        public List<MacUyesi> Uyeler { get; private set; } = new List<MacUyesi>();
        /// <summary>Kendi satırım ('tk' iletisi): takımın gördüğü can, işaret ve takip.</summary>
        public MacUyesi BenUye { get; private set; }
        /// <summary>Anlık görüntüde şimdiye kadar geçen herkes; kendim hariç. Bayat olanlar için <see cref="AgKisi.SonPaket"/> bakılır.</summary>
        public IReadOnlyList<AgKisi> Anlik => gorunen;
        public IReadOnlyList<MacAraci> Araclar => araclar;
        public MacSayim Sayim { get; private set; }
        public MacSonucu Sonuc { get; private set; }
        public KaleBilgisi Kale { get; private set; }
        public ArenaFazi Arena { get; private set; }
        public IzlenenTakim Izlenen { get; private set; }
        /// <summary>Beni izleyen gerçek oyuncuların oyuncu numaraları.</summary>
        public string[] Izleyenler { get; private set; } = Array.Empty<string>();
        /// <summary>Uçakta kalan kişi sayısı; bilinmiyorsa -1.</summary>
        public int Ucakta { get; private set; } = -1;
        /// <summary>Beni en son öldüren gerçek oyuncu (bildirme ekranı için); yoksa boş.</summary>
        public string SonOlduren { get; private set; } = "";
        /// <summary>Beni kaldıran kişi; yoksa -1.</summary>
        public int Kaldiran { get; private set; } = -1;
        /// <summary>Bağlantı koptu ve 2,5 saniyedir gelmedi: "yeniden bağlanıyor" ekranı.</summary>
        public bool KopukGoster { get; private set; }

        /// <summary>Uçakta ve havada takım arkadaşını takip.</summary>
        public Takip Takip { get; }

        // ---- maçın akışı
        public event Action<MacBaslangic> Basladi;
        /// <summary>Kısa kopmadan sonra süren maça dönüldü: yalnız kaçırılanlar uygulanır.</summary>
        public event Action<MacBaslangic> GeriDonuldu;
        public event Action<MacKapanisi> Kapandi;
        /// <summary>Giriş yapıldı ve süren bir maçım var: dönmek ister misin?</summary>
        public event Action<SurenMac> DonusOnerisi;
        /// <summary>Tanınmayan olay türü (yeni sunucu).</summary>
        public event Action<string> Bilinmeyen;

        internal Mac(AgBaglanti ag, Profil profil)
        {
            this.ag = ag;
            this.profil = profil;
            Takip = new Takip(this, ag);
            ag.Dinle("m", Gelen);
            ag.Ikili += Ikili;
            ag.BaglantiDegisti += b => { if (!b) kopMs = AgSaat.Ms; };
        }

        // ---------------------------------------------------------------- saat ve kimlik
        /// <summary>Sunucu saatiyle cihaz saatinin farkı; bağlantının ölçümü yoksa maçın verdiği.</summary>
        double Fark => ag.SaatVar ? ag.SaatFarki : macFark;
        double macFark;
        /// <summary>Uçağa binildiğinden (uçaksız haritada çatışmadan) beri geçen saniye; bekleme alanında eksi.</summary>
        public double SavasSn => Baslangic == null ? 0 : (AgSaat.Simdi + Fark - Baslangic.Baslangic) / 1000 - Baslangic.BeklemeSn;

        public MacKisi Kisi(int i) => i >= 0 && i < kisiler.Length ? kisiler[i] : null;
        public string Ad(int i) { var k = Kisi(i); return k != null && k.Ad.Length > 0 ? k.Ad : i >= 0 && Baslangic != null ? BotAdlari.Ad(Baslangic.MacNo, i) : "Düşman"; }
        public MacUyesi Uye(int i) { foreach (var u in Uyeler) if (u.No == i) return u; return null; }
        public AgKisi AnlikKisi(int i) => i >= 0 && i < 256 ? anlik[i] : null;
        public MacAraci Arac(int i) => i >= 0 && i < araclar.Length ? araclar[i] : null;
        /// <summary>Havanın ve obüsün güncel durumu (kullanan, mermi, nişan, dolum): <see cref="SavasBilgisi"/> listesi gelen iletilerle güncel tutulur. Yoksa null.</summary>
        public MacHavani Havan(int i) => Baslangic?.Savas != null && i >= 0 && i < Baslangic.Savas.Havanlar.Length ? Baslangic.Savas.Havanlar[i] : null;
        public MacObusu Obus(int i) => Baslangic?.Savas != null && i >= 0 && i < Baslangic.Savas.Obusler.Length ? Baslangic.Savas.Obusler[i] : null;
        /// <summary>Savaş gemisi ve roketatar; yoksa null.</summary>
        public MacGemisi Gemi(int i) => Baslangic?.Savas != null && i >= 0 && i < Baslangic.Savas.Gemiler.Length ? Baslangic.Savas.Gemiler[i] : null;
        public MacRoketatari Roketatar(int i) => Baslangic?.Savas != null && i >= 0 && i < Baslangic.Savas.Roketatarlar.Length ? Baslangic.Savas.Roketatarlar[i] : null;
        /// <summary>Benim takımım ya da karargâhtaki ortağım değilse düşmandır (web/kale56ui.js dost).</summary>
        public bool Dusman(int i) => i != Ben && Uye(i) == null && !KaleDostu(i);
        bool KaleDostu(int i)
        {
            var k = Kisi(i);
            if (k == null || Kale == null || Kale.Durum != KaleDurumu.Alindi || Baslangic == null) return false;
            return Kale.Ortaklar.Length > 0 && Tarafta(k.Takim) && Tarafta(Baslangic.Takim);
        }
        bool Tarafta(int tk) => tk >= 0 && (tk == Kale.Sahip || Array.IndexOf(Kale.Ortaklar, tk) >= 0);

        // ---------------------------------------------------------------- akış
        internal Action<MacBaslangic> Bekleyen;
        internal Action<int> SiraGeldi;
        /// <summary>false dönerse kendiliğinden gelen maç reddedilir (oyuncu lobide değil). Boşsa hep kabul edilir.</summary>
        public Func<bool> KendiligindenKabul;

        void Gelen(JsonDeger m)
        {
            var k = m["k"];
            if (k.Esit("sira")) { SiraGeldi?.Invoke(m["yer"].Tam()); return; }
            if (k.Esit("basla")) { Basla(m); return; }
            if (!Acik && Durum != MacDurumu.Kapandi || Baslangic == null) return;
            if (k.Esit("yeniden")) { Yeniden(m); return; }
            if (Durum == MacDurumu.Yukleniyor)
            {
                if (kuyruk.Count < 4000) { kuyruk.Enqueue(m); ag.BelgeyiSakla(); }
                return;
            }
            Isle(m);
        }

        void Basla(JsonDeger m)
        {
            if (Acik)
            {
                if (!m["don"].Evet || m["mi"].Uzun() != Baslangic.MacNo) return;
                var b = MacBaslangic.Coz(m);
                b.Giris = Baslangic.Giris;
                Baslangic = b;
                KisileriAl(b.Kisiler);
                UyeYaz(m["uye"]);
                if (b.Savas != null) SavasAl(b.Savas);
                Yaralar(b);
                if (Durum == MacDurumu.Oyunda) GeriDonuldu?.Invoke(b);
                return;
            }
            if (Bekleyen == null && KendiligindenKabul != null && !KendiligindenKabul())
            {
                ag.Istek(Ileti.Yeni("mac").Ek("is", "birak")).Unut(ag.Gunluk);
                return;
            }
            Sifirla();
            var y = MacBaslangic.Coz(m);
            Baslangic = y;
            macFark = y.SunucuSaati - AgSaat.Simdi;
            KisileriAl(y.Kisiler);
            UyeYaz(m["uye"]);
            if (y.Savas != null) SavasAl(y.Savas);
            Durum = MacDurumu.Yukleniyor;
            SurenMac = null;
            var bek = Bekleyen;
            Bekleyen = null;
            Basladi?.Invoke(y); // önce abone modüller; bekleyen Task'ın devamı aynı anda çalışabilir
            bek?.Invoke(y);
        }

        void Yaralar(MacBaslangic b)
        {
            if (b.Donus == null) return;
            foreach (int i in b.Donus.Olenler) { var d = AnlikKisi(i); if (d != null) d.Sag = false; }
        }

        /// <summary>Sahne kuruldu: bekleyen olaylar sırayla doğar, konum gönderimi başlar.</summary>
        public void SahneHazir()
        {
            if (Durum != MacDurumu.Yukleniyor) return;
            Durum = MacDurumu.Oyunda;
            while (kuyruk.Count > 0) { var m = kuyruk.Dequeue(); Isle(m); m.BelgeBirak(); }
        }

        /// <summary>Maçtan ayrılır: sunucu sonucu yollar (<see cref="SonucGeldi"/>).</summary>
        public void Ayril()
        {
            if (!Acik || ayrildi) return;
            ayrildi = true;
            ag.Gonder(M("ayril"));
        }

        /// <summary>Sahneyi bırakır (lobiye dönüldü). Maç sürüyorsa önce ayrılır.</summary>
        public void Birak()
        {
            Ayril();
            Sifirla();
        }

        void Sifirla()
        {
            Durum = MacDurumu.Yok;
            Baslangic = null; Sonuc = null; Kale = null; Izlenen = null; BenUye = null;
            Izleyenler = Array.Empty<string>();
            Ucakta = -1; SonOlduren = ""; Kaldiran = -1; KopukGoster = false; ayrildi = false; izT = 0; izBit = false; izlenenNo = -1; isaret = "null"; mikrofon = false; sonCanta = null; sonVar = false;
            Sayim = default; Arena = default;
            kisiler = Array.Empty<MacKisi>(); araclar = Array.Empty<MacAraci>();
            Uyeler = new List<MacUyesi>();
            Array.Clear(anlik, 0, anlik.Length);
            gorunen.Clear();
            while (kuyruk.Count > 0) kuyruk.Dequeue().BelgeBirak();
            Takip.Sifirla();
        }
        bool ayrildi, izBit;
        double kopMs, izT;

        void KisileriAl(List<MacKisi> l)
        {
            int en = 0;
            foreach (var k in l) en = Math.Max(en, k.No + 1);
            if (en > kisiler.Length) Array.Resize(ref kisiler, en);
            foreach (var k in l) if (k.No >= 0) kisiler[k.No] = k;
            // sonradan gelenler (Karayel'de botlar 'savas' iletisiyle, bekleme alanında oyuncular 'kisi' ile) başlangıç listesine de girer: savaş, kıyafet ve desen yüklemesi oraya bakar
            var L = Baslangic != null ? Baslangic.Kisiler : null; if (L == null || ReferenceEquals(L, l)) return;
            foreach (var k in l) { int i = L.FindIndex(q => q.No == k.No); if (i >= 0) L[i] = k; else L.Add(k); }
        }

        void UyeYaz(JsonDeger l)
        {
            var y = new List<MacUyesi>();
            foreach (var u in l)
            {
                var n = MacUyesi.Coz(u);
                bool ben = n.No == Ben;
                var e = ben ? BenUye : Uyeler.Find(o => o.Gid == n.Gid);
                if (e != null && e.Gid == n.Gid) n.DurumAl(e);
                if (ben) BenUye = n; else y.Add(n);
            }
            Uyeler = y;
        }

        void SavasAl(SavasBilgisi s)
        {
            // Yeniden bağlanınca araçların ara değerleri sürer
            foreach (var a in s.Araclar)
            {
                var e = Arac(a.No);
                if (e != null) { a.Turbo = e.Turbo; }
            }
            int en = 0;
            foreach (var a in s.Araclar) en = Math.Max(en, a.No + 1);
            araclar = new MacAraci[en];
            foreach (var a in s.Araclar) araclar[a.No] = a;
            if (s.Kale != null) Kale = s.Kale;
        }

        /// <summary>Bekleme alanında numaralar yeniden dağıtıldı.</summary>
        void Yeniden(JsonDeger m)
        {
            Baslangic.Ben = m["ben"].Tam(); Baslangic.Takim = m["tk"].Tam(); Baslangic.TakimNo = m["no"].Tam(1);
            var l = new List<MacKisi>();
            foreach (var k in m["kisi"]) l.Add(MacKisi.Coz(k));
            Baslangic.Kisiler = l;
            kisiler = Array.Empty<MacKisi>();
            KisileriAl(l);
            Array.Clear(anlik, 0, anlik.Length);
            gorunen.Clear();
            UyeYaz(m["uye"]);
            if (Durum == MacDurumu.Oyunda) NumaralarDegisti?.Invoke();
        }

        // ---------------------------------------------------------------- bağlantı
        /// <summary>Lobideyken bilinen süren maç; yoksa null.</summary>
        public SurenMac SurenMac { get; private set; }

        internal void Hosgeldin(JsonDeger mac)
        {
            KopukGoster = false;
            kopMs = 0;
            var s = mac.Var ? new SurenMac { MacNo = mac["mi"].Uzun(), Mod = mac["mod"].Metin(), Harita = mac["hr"].Metin(), Faz = mac["faz"].Metin() } : null;
            if (Durum == MacDurumu.Yok || Durum == MacDurumu.Kapandi && Baslangic == null) { Oner(s); return; }
            if (Durum == MacDurumu.Kapandi) return;
            if (Baslangic.Izlenen != null) { Kapan(MacKapanisi.IzlemeKoptu); return; }
            if (s != null && s.MacNo == Baslangic.MacNo) { sonVar = false; ag.Istek(Ileti.Yeni("mac").Ek("is", "bagla")).Unut(ag.Gunluk); return; }
            if (Sonuc != null && izT > 0) { IzlemeBit(); return; }
            if (Sonuc == null) { Kapan(MacKapanisi.SenYokkenBitti); Oner(s); }
        }
        void Oner(SurenMac s) { SurenMac = s; if (s != null) DonusOnerisi?.Invoke(s); }

        /// <summary>Süren maça dönmek istemiyorum: sunucu beni maçtan çıkarır.</summary>
        public async Task DonmeyiBirak() { SurenMac = null; await ag.Istek(Ileti.Yeni("mac").Ek("is", "birak")); }

        void Kapan(MacKapanisi n)
        {
            if (Durum == MacDurumu.Kapandi) return;
            Durum = MacDurumu.Kapandi;
            Kapandi?.Invoke(n);
        }

        internal void Cikis() { Sifirla(); SurenMac = null; }

        internal void Guncelle()
        {
            double sm = AgSaat.Ms;
            if (Acik && !ag.Bagli && kopMs > 0 && sm - kopMs > 2500) KopukGoster = true;
            if (izT > 0 && Izlenen == null && !izBit && sm - izT > 3000) IzlemeBit();
            if (Durum == MacDurumu.Oyunda && sm >= cantaMs)
            {
                cantaMs = sm + 3000;
                CantaYolla();
            }
        }
        double cantaMs;
        string sonCanta;

        // ---------------------------------------------------------------- takım bittikten sonra izleme
        /// <summary>
        /// Takımım elendi: beni öldüren takım, sonra sıradaki takımlar izlenir. <see cref="IzlemeDegisti"/> ile takım gelir, izlenecek kimse kalmayınca <see cref="IzlemeSonu"/>.
        /// </summary>
        /// <returns>false: izleme yok, sonuç ekranı doğrudan açılır.</returns>
        public bool DigerTakimlariIzle()
        {
            if (Durum != MacDurumu.Oyunda || Sonuc == null || Sonuc.Kazandi || Sonuc.Ayrildi || Baslangic.Izlenen != null || Baslangic.Arena || izBit || ayrildi) return false;
            if (izT <= 0) { izT = AgSaat.Ms; ag.Gonder(M("izt")); }
            return true;
        }
        void IzlemeBit() { if (izBit) return; izBit = true; Izlenen = null; IzlemeSonu?.Invoke(); }
        public event Action<IzlenenTakim> IzlemeDegisti;
        public event Action IzlemeSonu;

        /// <summary>Teşhis: karşı oyuncunun yazılı özeti.</summary>
        public override string ToString()
        {
            var sb = new StringBuilder().Append(Durum);
            if (Baslangic != null) sb.Append(' ').Append(Baslangic.Harita).Append(' ').Append(Baslangic.Mod).Append(" mi=").Append(Baslangic.MacNo).Append(" ben=").Append(Ben).Append(" görünen=").Append(gorunen.Count);
            return sb.ToString();
        }

        static Ileti M(string k) => Ileti.Yeni("m").Ek("k", k);
    }
}
