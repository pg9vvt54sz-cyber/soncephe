using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum SesTuru { Yok, Aktarma, LiveKit }
    /// <summary>Kime konuşuyorum: takım, yakındaki herkes (60 m) ya da maçtaki herkes.</summary>
    public enum SesKanali { Takim, Yakin, Tumu }
    public enum SesDurumu { Kapali, Baglaniyor, Bagli, Hata }
    public enum SesOdaSonu { Koptu, BaskaCihaz, Cikarildi }

    /// <summary>Uzak oyuncunun yayını; kanal adı yayının adıdır.</summary>
    public sealed class SesYayini { public string Gid; public SesKanali Kanal; public bool Sessiz, Abone; }

    /// <summary>LiveKit odası: SDK kuruluysa SonCephe.SesLiveKit derlemesi verir (<see cref="SesKonusma.OdaKur"/>).</summary>
    public interface ISesOda
    {
        bool Bagli { get; }
        event Action<SesOdaSonu> Kapandi;
        /// <summary>Otomatik abonelik kapalı bağlanılır.</summary>
        Task Baglan(string adres, string jeton);
        void Kapat();
        IReadOnlyList<SesYayini> Yayinlar { get; }
        /// <param name="duzey">0-2 kat.</param>
        void Dinle(SesYayini y, bool abone, float duzey);
        /// <summary>null: yayını durdurur, mikrofonu bırakır.</summary>
        Task Yayinla(SesKanali? kanal, float duzey);
        /// <summary>Şu an konuşanların oyuncu numaraları.</summary>
        void Konusanlar(HashSet<string> l);
    }

    /// <summary>Mikrofon ve hoparlör (Unity karşılığı <see cref="SesAygiti"/>).</summary>
    public interface ISesAygiti
    {
        /// <summary>İzin penceresini açar; yalnız oyuncunun dokunuşuyla çağrılır.</summary>
        Task<bool> IzinIste();
        /// <summary>16 kHz, tek kanal, 640'lık parçalar ana iş parçacığında gelir. false: mikrofon açılamadı.</summary>
        bool MikrofonAc(Action<float[]> parca);
        void MikrofonKapat();
        void Cal(string gid, SesKuyrugu kuyruk);
        void Duzey(string gid, float duzey);
        void HepsiniSustur();
    }

    /// <summary>
    /// Sesli konuşma (web/sesag.js, web/ses.js, sunucu/sesoda.js). Sunucu iki yoldan birini söyler: LiveKit odaları ya da sunucu üzerinden aktarma (yalnız takım).
    /// Mikrofon yalnız oyuncunun dokunuşuyla açılır, kapatılınca bırakılır; ses hiçbir yerde kaydedilmez.
    /// </summary>
    public sealed class SesKonusma
    {
        public const double TamDuyulma = 5, Kesilme = 60;
        const double Girme = 58;
        const int YakinCok = 8, TumuCok = 24, AktarmaEn = 32768;

        sealed class Hat { public bool Takim, Iste, Baglaniyor; public ISesOda Oda; public int Deneme, Nesil; public double SonrakiMs = double.MaxValue; public SesKanali? Yayin; }

        /// <summary>LiveKit bağlayıcısı; paket kurulu değilse null.</summary>
        public static Func<ISesOda> OdaKur;

        readonly AgBaglanti ag;
        readonly Mac mac;
        readonly Hat takim = new Hat { Takim = true }, macHat = new Hat();
        readonly Hat[] hatlar;
        readonly SesKodek kodek = new SesKodek();
        readonly byte[] giden = new byte[1 + SesKodek.PaketBoyu];
        readonly float[] cozulen = new float[2000];
        readonly Dictionary<uint, string> adlar = new Dictionary<uint, string>();
        readonly Dictionary<string, SesKuyrugu> kuyruklar = new Dictionary<string, SesKuyrugu>();
        readonly Dictionary<string, float> kisiDuzeyi = new Dictionary<string, float>();
        readonly HashSet<string> sessiz = new HashSet<string>(), konusan = new HashSet<string>();
        readonly Random rnd = new Random();
        SesKanali kanal = SesKanali.Takim;
        bool herkesiDuy = true, hoparlor = true, basKonus, basili, mikIste, aktarmaMik, arkada;
        float duzey = 1, mikDuzeyi = 1;
        double benMs = double.MinValue, degerMs, gizliMs;

        public ISesAygiti Aygit;
        public SesTuru Tur { get; private set; }
        /// <summary>Oyuncuya gösterilecek neden; sorun yoksa boş.</summary>
        public string Hata { get; private set; } = "";
        public event Action Degisti;

        internal SesKonusma(AgBaglanti ag, Mac mac) { this.ag = ag; this.mac = mac; hatlar = new[] { takim, macHat }; ag.Ikili += Gelen; }

        // ---------------------------------------------------------------- ayarlar
        public SesKanali Kanal { get => kanal; set { if (kanal == value) return; kanal = value; if (mikIste && !HedefVar) MikrofonKapat(); Uygula(); } }
        /// <summary>true: maçta bana duyurulan herkes; false: yalnız takım arkadaşlarım.</summary>
        public bool HerkesiDuy { get => herkesiDuy; set { herkesiDuy = value; Uygula(); } }
        public bool Hoparlor { get => hoparlor; set { hoparlor = value; Uygula(); } }
        /// <summary>Genel ses düzeyi 0-1.</summary>
        public float Duzey { get => duzey; set { duzey = (float)AgArac.Kistir(value, 0, 1); Uygula(); } }
        public float MikrofonDuzeyi { get => mikDuzeyi; set { mikDuzeyi = (float)AgArac.Kistir(value, 0, 1); Uygula(); } }
        /// <summary>Bas-konuş kipi; değişince mikrofon kapanır.</summary>
        public bool BasKonusKipi { get => basKonus; set { if (basKonus == value) return; MikrofonKapat(); basKonus = value; } }
        /// <summary>Tek oyuncunun sesi, 0-2 kat.</summary>
        public void KisiDuzeyi(string gid, float v) { kisiDuzeyi[gid] = (float)AgArac.Kistir(v, 0, 2); Uygula(); }
        public void Sustur(string gid, bool b) { if (b) sessiz.Add(gid); else sessiz.Remove(gid); Uygula(); }
        public bool Susturuldu(string gid) => sessiz.Contains(gid);
        float KisiKat(string gid) => sessiz.Contains(gid) || !hoparlor ? 0 : duzey * (kisiDuzeyi.TryGetValue(gid, out float v) ? v : 1);

        public bool MikrofonAcik => mikIste;
        public bool Konusabilir => mikIste && !Susuyor && (aktarmaMik || takim.Yayin != null || macHat.Yayin != null);
        public bool BenKonusuyorum => Tur == SesTuru.Aktarma ? AgSaat.Ms - benMs < 350 : Konusabilir && konusan.Contains(benGid ?? "");
        public bool Konusuyor(string gid) => Tur == SesTuru.Aktarma ? kuyruklar.TryGetValue(gid, out var q) && AgSaat.Ms - q.SonMs < 350 : konusan.Contains(gid) && !sessiz.Contains(gid);
        internal string benGid;

        /// <summary>5 metreye kadar tam, 60 metrede sessiz (web/sesag.js yakinDuzey).</summary>
        public static double YakinDuzey(double m) => m <= TamDuyulma ? 1 : m >= Kesilme ? 0 : Math.Pow((Kesilme - m) / (Kesilme - TamDuyulma), 2);

        public SesDurumu Durum
        {
            get
            {
                if (!takim.Iste && !macHat.Iste || Tur == SesTuru.Yok && Hata.Length == 0) return SesDurumu.Kapali;
                if (Hata.Length > 0) return SesDurumu.Hata;
                if (Tur == SesTuru.Aktarma) return ag.Bagli ? SesDurumu.Bagli : SesDurumu.Baglaniyor;
                var h = kanal == SesKanali.Takim ? takim : macHat;
                return h.Oda != null && h.Oda.Bagli ? SesDurumu.Bagli : SesDurumu.Baglaniyor;
            }
        }

        // ---------------------------------------------------------------- odalar
        /// <summary>Takımla konuşma: lobide takım varken ve maçta açık tutulur.</summary>
        public void TakimAc(bool ac) { takim.Iste = ac; if (!ac) HatKapat(takim); if (mikIste && !HedefVar) MikrofonKapat(); Uygula(); }
        /// <summary>Maçtaki herkesle konuşma ve dinleme.</summary>
        public void MacAc(bool ac) { macHat.Iste = ac; if (!ac) HatKapat(macHat); if (mikIste && !HedefVar) MikrofonKapat(); Uygula(); }
        bool HedefVar => kanal == SesKanali.Takim ? takim.Iste : macHat.Iste;
        /// <summary>Takım ya da maç değişti: yeni odanın jetonu alınır.</summary>
        public void OdalariYenile() { HatKapat(takim); HatKapat(macHat); Uygula(); }

        bool Gerek(Hat h) => h.Iste && ag.Bagli && (h.Takim || kanal != SesKanali.Takim || hoparlor && duzey > 0);

        void HatKapat(Hat h)
        {
            h.Nesil++;
            h.Deneme = 0; h.SonrakiMs = double.MaxValue; h.Baglaniyor = false; h.Yayin = null;
            var o = h.Oda; h.Oda = null;
            if (o != null) o.Kapat();
        }

        /// <summary>Sunucudan jeton: {tur, url, takim:{oda, jeton}, mac:{oda, jeton}} (sunucu/server.js 'ses').</summary>
        async Task Bagla(Hat h)
        {
            int n = ++h.Nesil;
            h.Baglaniyor = true;
            h.SonrakiMs = double.MaxValue;
            ISesOda oda = null;
            try
            {
                var d = await ag.Istek(Ileti.Yeni("ses"));
                if (n != h.Nesil) return;
                if (d["tur"].Esit("aktarma")) { Tur = SesTuru.Aktarma; Hata = ""; h.Baglaniyor = false; Degisti?.Invoke(); return; }
                Tur = SesTuru.LiveKit;
                var j = d[h.Takim ? "takim" : "mac"];
                if (!j["jeton"].Var) { h.Baglaniyor = false; Degisti?.Invoke(); return; } // takım ya da maç yok
                if (OdaKur == null) { h.Baglaniyor = false; Hata = "Sesli konuşma bu sürümde yok"; h.Iste = false; Degisti?.Invoke(); return; }
                string url = d["url"].Metin(), jeton = j["jeton"].Metin();
                if (url.Length == 0) url = ag.Adres.EndsWith("/ws", StringComparison.Ordinal) ? ag.Adres.Substring(0, ag.Adres.Length - 3) : ag.Adres;
                oda = OdaKur();
                await oda.Baglan(url, jeton);
                if (n != h.Nesil) { oda.Kapat(); return; }
                h.Oda = oda; h.Baglaniyor = false; h.Deneme = 0; Hata = "";
                oda.Kapandi += s => OdaKapandi(h, oda, s);
                Uygula();
            }
            catch (Exception e)
            {
                if (oda != null) oda.Kapat();
                if (n != h.Nesil) return;
                h.Baglaniyor = false;
                ag.Gunluk?.Invoke("ses: " + e.Message);
                Yeniden(h);
            }
        }

        void Yeniden(Hat h)
        {
            h.SonrakiMs = AgSaat.Ms + Math.Min(8000, 1000 * Math.Pow(2, h.Deneme++)) * (0.7 + rnd.NextDouble() * 0.6);
            if (h.Deneme > 4) Hata = "Ses sunucusuna ulaşılamıyor, yeniden deneniyor.";
            Degisti?.Invoke();
        }

        void OdaKapandi(Hat h, ISesOda oda, SesOdaSonu s)
        {
            if (h.Oda != oda) return;
            h.Oda = null; h.Yayin = null;
            if (s == SesOdaSonu.Koptu) { Yeniden(h); return; }
            h.Iste = false;
            if (s == SesOdaSonu.BaskaCihaz) Hata = "Sesli sohbet başka bir cihazda açıldı.";
            if (mikIste && !HedefVar) MikrofonKapat();
            Degisti?.Invoke();
        }

        // ---------------------------------------------------------------- mikrofon
        /// <summary>Mikrofonu açar; yalnız oyuncunun dokunuşuyla çağrılır. Bas-konuş kipinde ses <see cref="Bas"/> süresince gider.</summary>
        public async Task<bool> MikrofonAc()
        {
            if (mikIste) return true;
            if (!HedefVar) { Hata = kanal == SesKanali.Takim ? "Sesli konuşmak için bir takımda olmalısın." : "Bu kanal yalnız maçta çalışır."; Degisti?.Invoke(); return false; }
            if (Aygit == null) { Hata = "Bu cihazda mikrofon kullanılamıyor."; Degisti?.Invoke(); return false; }
            if (Tur == SesTuru.Aktarma && kanal != SesKanali.Takim) { Hata = "Bu sunucuda yalnız takımla konuşulur."; Degisti?.Invoke(); return false; }
            if (!await Aygit.IzinIste()) { Hata = "Mikrofon izni verilmedi. Ayarlardan açabilirsin."; Degisti?.Invoke(); return false; }
            mikIste = true;
            Hata = "";
            Uygula();
            return mikIste;
        }
        public void MikrofonKapat() { mikIste = false; basili = false; Uygula(); }
        public void Bas(bool b) { if (!basKonus || basili == b) return; basili = b; Uygula(); }
        bool Susuyor => basKonus && !basili || arkada;

        void Parca(float[] f)
        {
            if (Susuyor || !kodek.Konusuyor(f, 0)) return;
            if (mikDuzeyi < 1) for (int k = 0; k < SesKodek.Parca; k++) f[k] *= mikDuzeyi;
            benMs = AgSaat.Ms;
            giden[0] = 1;
            kodek.Kodla(f, 0, giden, 1);
            ag.GonderIkili(giden, 0, giden.Length, AktarmaEn);
        }

        void Gelen(byte[] b, int n, double ms)
        {
            if (n < 14 || b[0] != 1 || Tur == SesTuru.LiveKit) return;
            if (!hoparlor || Aygit == null || !SesPaketi.Coz(b, n, adlar, out string gid, out int bas) || sessiz.Contains(gid) || !SesKodek.Gecerli(b, bas, n - bas)) return;
            if (!kuyruklar.TryGetValue(gid, out var q)) { kuyruklar[gid] = q = new SesKuyrugu(); Aygit.Cal(gid, q); Aygit.Duzey(gid, KisiKat(gid)); }
            q.Ekle(cozulen, SesKodek.Coz(b, bas, n - bas, cozulen), ms);
        }

        // ---------------------------------------------------------------- eşitleme
        void Uygula()
        {
            foreach (var h in hatlar)
            {
                if (!Gerek(h)) { if (h.Oda != null || h.Baglaniyor) HatKapat(h); }
                else if (h.Oda == null && !h.Baglaniyor && h.SonrakiMs == double.MaxValue && (Tur != SesTuru.Aktarma || h.Takim)) Bagla(h).Unut(ag.Gunluk);
            }
            if (Aygit != null)
            {
                bool ist = mikIste && !arkada && Tur == SesTuru.Aktarma;
                if (ist && !aktarmaMik) { aktarmaMik = Aygit.MikrofonAc(Parca); if (!aktarmaMik) { mikIste = false; Hata = "Mikrofon açılamadı."; } }
                else if (!ist && aktarmaMik) { aktarmaMik = false; Aygit.MikrofonKapat(); }
                foreach (var k in kuyruklar.Keys) Aygit.Duzey(k, KisiKat(k));
            }
            YayinUygula(takim, mikIste && !Susuyor && kanal == SesKanali.Takim ? SesKanali.Takim : (SesKanali?)null);
            YayinUygula(macHat, mikIste && !Susuyor && kanal != SesKanali.Takim ? kanal : (SesKanali?)null);
            degerMs = 0;
            Degisti?.Invoke();
        }

        void YayinUygula(Hat h, SesKanali? k)
        {
            if (h.Oda == null || !h.Oda.Bagli || h.Yayin == k) return;
            h.Yayin = k;
            h.Oda.Yayinla(k, mikDuzeyi).Unut(ag.Gunluk);
        }

        readonly List<(SesYayini y, double d, double duzey)> yakin = new List<(SesYayini, double, double)>(), tumu = new List<(SesYayini, double, double)>();

        /// <summary>Maç odasında kime abone olunacağı: önce takım, sonra konuşanlar ve en yakınlar (web/sesag.js _degerIs).</summary>
        void Degerlendir(Hat h)
        {
            if (h.Oda == null || !h.Oda.Bagli) return;
            bool duy = hoparlor && duzey > 0;
            yakin.Clear(); tumu.Clear();
            foreach (var y in h.Oda.Yayinlar)
            {
                if (!duy || sessiz.Contains(y.Gid)) { h.Oda.Dinle(y, false, 0); continue; }
                if (h.Takim) { h.Oda.Dinle(y, true, KisiKat(y.Gid)); continue; }
                bool dost = mac.Uyeler.Exists(u => u.Gid == y.Gid);
                if (!herkesiDuy && !dost) { h.Oda.Dinle(y, false, 0); continue; }
                if (y.Kanal == SesKanali.Tumu) { tumu.Add((y, (y.Sessiz ? 2 : y.Abone ? 0 : 1) - (dost ? 3 : 0), 1)); continue; }
                double m = y.Kanal == SesKanali.Yakin ? Mesafe(y.Gid) : double.NaN;
                if (m < (y.Abone ? Kesilme : Girme)) yakin.Add((y, (y.Sessiz ? 1000 : 0) + m - (y.Abone ? 3 : 0), YakinDuzey(m)));
                else h.Oda.Dinle(y, false, 0);
            }
            Sec(h.Oda, yakin, YakinCok);
            Sec(h.Oda, tumu, TumuCok);
        }
        void Sec(ISesOda o, List<(SesYayini y, double d, double duzey)> l, int en)
        {
            l.Sort((a, b) => a.d.CompareTo(b.d));
            for (int k = 0; k < l.Count; k++) o.Dinle(l[k].y, k < en, k < en ? (float)l[k].duzey * KisiKat(l[k].y.Gid) : 0);
        }

        /// <summary>Kulağımın yeri (Unity ekseni): kendi yerim, izlerken izlenenin yeri.</summary>
        public Func<UnityEngine.Vector3> Kulak;
        double Mesafe(string gid)
        {
            if (Kulak == null || !mac.Acik) return double.NaN;
            foreach (var d in mac.Anlik)
            {
                var k = mac.Kisi(d.No);
                if (k == null || k.Gid != gid) continue;
                return AgSaat.Ms - d.SonPaket < 4000 ? UnityEngine.Vector3.Distance(d.Konum, Kulak()) : double.NaN;
            }
            return double.NaN;
        }

        internal void Guncelle()
        {
            double sm = AgSaat.Ms;
            if (gizliMs > 0 && sm > gizliMs) { gizliMs = 0; mikIste = false; takim.Iste = macHat.Iste = false; Uygula(); }
            foreach (var h in hatlar) if (sm >= h.SonrakiMs) { h.SonrakiMs = double.MaxValue; if (Gerek(h)) Bagla(h).Unut(ag.Gunluk); }
            if (Tur != SesTuru.LiveKit || sm < degerMs) return;
            degerMs = sm + 300;
            Degerlendir(takim); Degerlendir(macHat);
            konusan.Clear();
            if (takim.Oda != null) takim.Oda.Konusanlar(konusan);
            if (macHat.Oda != null) macHat.Oda.Konusanlar(konusan);
        }

        internal void Baglandi() { if (takim.Iste || macHat.Iste) Uygula(); }
        internal void Koptu() { if (Tur == SesTuru.LiveKit) return; kuyruklar.Clear(); if (Aygit != null) Aygit.HepsiniSustur(); }

        /// <summary>Uygulama arkaya gitti: mikrofon hemen susar, bir dakika dönülmezse odalar kapanır (web/sesag.js GIZLI_KAPA).</summary>
        internal void Arka(bool b)
        {
            if (arkada == b) return;
            arkada = b;
            gizliMs = b ? AgSaat.Ms + 60000 : 0;
            Uygula();
        }

        internal void Cikis()
        {
            mikIste = false; takim.Iste = macHat.Iste = false;
            HatKapat(takim); HatKapat(macHat);
            if (Aygit != null) { if (aktarmaMik) Aygit.MikrofonKapat(); Aygit.HepsiniSustur(); }
            aktarmaMik = false; Tur = SesTuru.Yok; Hata = ""; kuyruklar.Clear(); konusan.Clear();
        }
    }
}
