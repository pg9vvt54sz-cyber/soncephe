using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public sealed class SohbetIletisi
    {
        public long No;
        public string Gonderen, Ad, Metin;
        /// <summary>Sunucu saati (ms).</summary>
        public double Zaman;
        internal static SohbetIletisi Coz(JsonDeger m) => new SohbetIletisi { No = m["i"].Uzun(), Gonderen = m["f"].Metin(), Ad = Profil.AdTemiz(m["n"].Metin()), Metin = m["m"].Metin(), Zaman = m["t"].Sayi() };
    }

    public sealed class OzelYazisma
    {
        public string Gid, Ad;
        public readonly List<SohbetIletisi> Iletiler = new List<SohbetIletisi>();
        public int Okunmamis;
    }

    /// <summary>Son maçta birlikte oynananlar.</summary>
    public sealed class SonOynanan
    {
        public OyuncuOzet Kisi; public double Zaman;
        /// <summary>Maçın türü (tekli, ikili, manga…): sunucunun adıyla.</summary>
        public string Mod;
        /// <summary>true: takım arkadaşımdı, false: rakip.</summary>
        public bool TakimArkadasi;
    }

    /// <summary>
    /// Yazışma: Global kanal, arkadaşlarla özel yazışma, son oynananlar ve engelleme (web/sosyal.js, sunucu/sosyal.js).
    /// Global kanal her gece 00.00'da (Türkiye) sıfırlanır. Okundu bilgisi sunucudadır.
    /// </summary>
    public sealed class Sohbet
    {
        public const int EnUzun = 160, Sakla = 60;
        readonly AgBaglanti ag;
        readonly Arkadaslar ark;
        readonly List<SohbetIletisi> genel = new List<SohbetIletisi>();
        readonly Dictionary<string, OzelYazisma> ozel = new Dictionary<string, OzelYazisma>();
        readonly Dictionary<string, long> bekleyenOkundu = new Dictionary<string, long>();
        readonly List<SonOynanan> son = new List<SonOynanan>();
        readonly Dictionary<string, string> engelli = new Dictionary<string, string>();
        long genelOkunan;
        double yenileMs = double.MaxValue;
        string ben;
        internal Func<JsonDeger, bool> TakimIletisi;

        public IReadOnlyList<SohbetIletisi> Genel => genel;
        public int GenelOkunmamis { get; private set; }
        public IReadOnlyDictionary<string, OzelYazisma> Ozel => ozel;
        public IReadOnlyList<SonOynanan> SonOynananlar => son;
        /// <summary>Numara → ad.</summary>
        public IReadOnlyDictionary<string, string> Engelliler => engelli;
        public bool Hazir { get; private set; }
        /// <summary>Açık yazışma: "" yok, "global" ya da arkadaşın numarası. Açık kanala gelen ileti hemen okundu sayılır.</summary>
        public string AcikKanal { get; private set; } = "";
        public event Action Degisti;
        /// <summary>Özel ileti geldi (numara, ileti).</summary>
        public event Action<string, SohbetIletisi> OzelGeldi;

        internal Sohbet(AgBaglanti ag, Arkadaslar ark)
        {
            this.ag = ag; this.ark = ark;
            ag.Dinle("yz", Gelen);
        }
        static Ileti I(string s) => Ileti.Yeni("yz").Ek("is", s);

        public int OzelOkunmamis { get { int n = 0; foreach (var o in ozel.Values) if (ark.Arkadas(o.Gid)) n += o.Okunmamis; return n; } }

        public async Task Yenile()
        {
            Uygula(await ag.Istek(I("al")));
            Hazir = true;
            Oku();
            Degisti?.Invoke();
        }
        /// <summary>Son oynananlar ve engel listesini tazeler.</summary>
        public async Task ListeYenile() { Uygula(await ag.Istek(I("liste"))); Degisti?.Invoke(); }

        public async Task GenelYaz(string metin) => await ag.Istek(I("gonder").Ek("kime", "global").Ek("m", metin));
        /// <summary>Yalnız arkadaşa yazılabilir. İleti, sunucu onaylayınca 'yz' ile geri gelir ve listeye girer.</summary>
        public async Task OzelYaz(string gid, string metin) => await ag.Istek(I("gonder").Ek("kime", gid).Ek("m", metin));
        public async Task Sil(string gid, long no) { await ag.Istek(I("sil").Ek("kim", gid).Ek("i", no)); if (ozel.TryGetValue(gid, out var o)) o.Iletiler.RemoveAll(m => m.No == no); Degisti?.Invoke(); }
        public async Task YazismaSil(string gid) { await ag.Istek(I("sil").Ek("kim", gid)); ozel.Remove(gid); Degisti?.Invoke(); }
        public async Task HepsiniSil() { await ag.Istek(I("sil").Ek("kim", "hepsi")); ozel.Clear(); Degisti?.Invoke(); }
        public async Task Engelle(string gid) { Uygula(await ag.Istek(I("engel").Ek("gid", gid).Ek("ac", 1))); ark.Cikar(gid); ozel.Remove(gid); genel.RemoveAll(m => m.Gonderen == gid); if (AcikKanal == gid) AcikKanal = ""; Degisti?.Invoke(); }
        public async Task EngelKaldir(string gid) { Uygula(await ag.Istek(I("engel").Ek("gid", gid).Ek("ac", 0))); Degisti?.Invoke(); }

        public void KanalAc(string kanal) { AcikKanal = kanal ?? ""; Oku(); Degisti?.Invoke(); }
        public void KanalKapat() { AcikKanal = ""; }

        void Oku()
        {
            if (AcikKanal == "global")
            {
                GenelOkunmamis = 0;
                long i = genel.Count > 0 ? genel[genel.Count - 1].No : 0;
                if (i > genelOkunan) { genelOkunan = i; OkunduBildir("global", i); }
            }
            else if (AcikKanal.Length > 0 && ozel.TryGetValue(AcikKanal, out var o) && o.Okunmamis > 0)
            {
                o.Okunmamis = 0;
                if (o.Iletiler.Count > 0) OkunduBildir(AcikKanal, o.Iletiler[o.Iletiler.Count - 1].No);
            }
        }

        async void OkunduBildir(string kim, long i)
        {
            bekleyenOkundu[kim] = i;
            try { await ag.Istek(I("okundu").Ek("kim", kim).Ek("i", i)); if (bekleyenOkundu.TryGetValue(kim, out var b) && b == i) bekleyenOkundu.Remove(kim); }
            catch (AgHata) { } // bağlanınca Yenile yeniden bildirir
        }

        void Uygula(JsonDeger d)
        {
            if (d["son"].Var) { son.Clear(); foreach (var o in d["son"]) son.Add(new SonOynanan { Kisi = OyuncuOzet.Coz(o), Zaman = o["t"].Sayi(), Mod = o["m"].Metin(), TakimArkadasi = o["k"].Evet }); }
            if (d["eng"].Var) { engelli.Clear(); foreach (var o in d["eng"]) engelli[o["g"].Metin()] = Profil.AdTemiz(o["n"].Metin()); }
            if (d["gm"].Var)
            {
                genel.Clear();
                foreach (var m in d["gm"]) genel.Add(SohbetIletisi.Coz(m));
                genelOkunan = d["gmOk"].Uzun();
                if (bekleyenOkundu.TryGetValue("global", out var b) && b > genelOkunan) OkunduBildir("global", genelOkunan = b);
                GenelOkunmamis = 0;
                foreach (var m in genel) if (m.Gonderen != ben && m.No > genelOkunan) GenelOkunmamis++;
            }
            if (d["dm"].Var)
            {
                ozel.Clear();
                foreach (var k in d["dm"])
                {
                    var o = new OzelYazisma { Gid = k.Ad, Ad = Profil.AdTemiz(k["n"].Metin()), Okunmamis = k["yeni"].Tam() };
                    foreach (var m in k["L"]) o.Iletiler.Add(SohbetIletisi.Coz(m));
                    if (bekleyenOkundu.TryGetValue(o.Gid, out var b))
                    {
                        o.Okunmamis = 0;
                        foreach (var m in o.Iletiler) if (m.Gonderen == o.Gid && m.No > b) o.Okunmamis++;
                        OkunduBildir(o.Gid, b);
                    }
                    ozel[o.Gid] = o;
                }
            }
        }

        static long Gun(double t) => (long)Math.Floor((t + 10800000) / 864e5);
        void Bugun()
        {
            long n = Gun(ag.SunucuSaati);
            if (genel.RemoveAll(m => Gun(m.Zaman) < n) > 0) GenelOkunmamis = Math.Min(GenelOkunmamis, genel.Count);
        }

        void Gelen(JsonDeger m)
        {
            if (m["k"].Esit("msg"))
            {
                var q = SohbetIletisi.Coz(m["q"]);
                string kime = m["kime"].Metin();
                if (kime == "global")
                {
                    if (genel.Count > 0 && q.No <= genel[genel.Count - 1].No) return;
                    genel.Add(q);
                    if (genel.Count > Sakla) genel.RemoveAt(0);
                    if (q.Gonderen != ben) GenelOkunmamis++;
                }
                else
                {
                    if (!ozel.TryGetValue(kime, out var o)) ozel[kime] = o = new OzelYazisma { Gid = kime };
                    o.Ad = Profil.AdTemiz(m["ad"].Metin());
                    if (o.Iletiler.Exists(x => x.No == q.No)) return; // aynı ileti iki kez gelirse bir kez görünür
                    o.Iletiler.Add(q);
                    if (o.Iletiler.Count > Sakla) o.Iletiler.RemoveAt(0);
                    if (q.Gonderen != ben) { o.Okunmamis++; OzelGeldi?.Invoke(kime, q); }
                }
                Oku();
                Degisti?.Invoke();
                return;
            }
            if (m["k"].Esit("gun")) // gece yarısı: herkes aynı anda istemesin
            {
                Bugun();
                Degisti?.Invoke();
                yenileMs = AgSaat.Ms + new Random().NextDouble() * 15000;
                return;
            }
            TakimIletisi?.Invoke(m);
        }

        internal void Hosgeldin(string gid) { ben = gid; Yenile().Unut(ag.Gunluk); }
        internal void Guncelle() { if (AgSaat.Ms > yenileMs) { yenileMs = double.MaxValue; if (ag.Bagli) Yenile().Unut(ag.Gunluk); } }
        internal void Cikis()
        {
            ben = null; Hazir = false; AcikKanal = ""; genelOkunan = 0; GenelOkunmamis = 0;
            genel.Clear(); ozel.Clear(); bekleyenOkundu.Clear(); son.Clear(); engelli.Clear();
        }
    }
}
