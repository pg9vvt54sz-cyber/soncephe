using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum BildirimNedeni { Hile, Kufur, Takim, Isim, Diger }

    public sealed class OyuncuBildirimi { public long No; public double Zaman; public string BildirenGid, BildirenAd, Ad, Neden, Not, Harita, Mod; }
    public sealed class BildirilenOyuncu { public OyuncuOzet Kisi; public int Acik, Toplam; public double SonZaman, BanBitis; public string BanNeden; public Dictionary<string, object> Nedenler; public OyuncuBildirimi[] Bildirimler; }
    public sealed class BanKaydi { public string Gid, HesapAdi, Ad, Neden, Banlayan; public double Bitis, Zaman; }
    public sealed class YetkiliKisi { public string Gid, Ad; public bool Cevrimici; }
    public sealed class BildirimListesi { public BildirilenOyuncu[] Oyuncular; public BanKaydi[] Banlilar; public YetkiliKisi[] Yetkililer; public bool Yonetici; }

    /// <summary>Yönetici hediyesinin sonucu. Yeni: oyuncuda önceden olmayan eşya sayısı; Bildirildi: oyuncu çevrim içiydi ve haberi gitti.</summary>
    public sealed class HediyeSonucu { public HesapDurumu Hesap; public int Yeni; public bool Bildirildi; }

    /// <summary>Yönetici ekranındaki hesap durumu (sunucu/yonet.js durum).</summary>
    public sealed class HesapDurumu { public OyuncuOzet Kisi; public bool Yonetici, Yetkili, Ozel; public double BanBitis; public string BanNeden = "", Banlayan = ""; public HashSet<string> Haklar = new HashSet<string>(); }

    /// <summary>Oyuncu bildirme, ayrıca yetkili hesapların bildirim, ban ve eşya gönderme işlemleri (web/bildir.js, web/yonetim.js, sunucu/bildir.js, sunucu/yonet.js).</summary>
    public sealed class Bildirme
    {
        static readonly string[] Kod = { "hile", "kufur", "takim", "isim", "diger" };
        public const int NotUzunlugu = 120;
        readonly AgBaglanti ag;
        /// <summary>Yetkiliye: yeni bildirim (ad, neden, açık sayısı).</summary>
        public event Action<string, string, int> YeniBildirim;
        /// <summary>Yetkim değişti.</summary>
        public event Action<bool> YetkiDegisti;
        /// <summary>Yönetici eşya gönderdi: anahtarlar.</summary>
        public event Action<string[]> HediyeGeldi;

        internal Bildirme(AgBaglanti ag, Hesap hesap, Cuzdan cuzdan)
        {
            this.ag = ag;
            ag.Dinle("yon", m =>
            {
                switch (m["k"].Metin())
                {
                    case "bildirim": YeniBildirim?.Invoke(Profil.AdTemiz(m["n"].Metin()), m["nd"].Metin(), m["s"].Tam()); break;
                    case "yetkili": if (hesap.Bilgi != null) hesap.Bilgi.Yetkili = m["a"].Evet; YetkiDegisti?.Invoke(m["a"].Evet); break;
                    case "hediye": if (hesap.Bilgi != null && m["oz"].Evet) hesap.Bilgi.Ozel = true; cuzdan.Al(m); HediyeGeldi?.Invoke(m["L"].Metinler()); break;
                }
            });
        }

        /// <summary>Yalnız aynı maçta oynanan oyuncu bildirilebilir; aynı maç için bir kez.</summary>
        public async Task Bildir(string gid, BildirimNedeni neden, string not = "")
            => await ag.Istek(Ileti.Yeni("bil").Ek("is", "gonder").Ek("gid", gid).Ek("nd", Kod[(int)neden]).Ek("not", not ?? ""));

        // ---- yetkili hesap; yetkiyi sunucu denetler
        static BildirimListesi Coz(JsonDeger d) => new BildirimListesi
        {
            Yonetici = d["yon"].Evet,
            Oyuncular = d["L"].Liste(x => new BildirilenOyuncu
            {
                Kisi = OyuncuOzet.Coz(x), Acik = x["say"].Tam(), Toplam = x["top"].Tam(), SonZaman = x["t"].Sayi(), BanBitis = x["ban"]["bit"].Sayi(), BanNeden = x["ban"]["neden"].Metin(), Nedenler = x["nd"].Kopya() as Dictionary<string, object>,
                Bildirimler = x["L"].Liste(b => new OyuncuBildirimi { No = b["no"].Uzun(), Zaman = b["t"].Sayi(), BildirenGid = b["kim"].Metin(), BildirenAd = b["kimAd"].Metin(), Ad = b["ad"].Metin(), Neden = b["nd"].Metin(), Not = b["not"].Metin(), Harita = b["hr"].Metin(), Mod = b["mod"].Metin() })
            }),
            Banlilar = d["B"].Liste(b => new BanKaydi { Gid = b["gid"].Metin(), HesapAdi = b["ad"].Metin(), Ad = b["n"].Metin(), Neden = b["neden"].Metin(), Bitis = b["bit"].Sayi(), Zaman = b["t"].Sayi(), Banlayan = b["kim"].Metin() }),
            Yetkililer = d["Y"].Liste(y => new YetkiliKisi { Gid = y["gid"].Metin(), Ad = y["n"].Metin(), Cevrimici = y["on"].Evet })
        };
        public async Task<BildirimListesi> Liste() => Coz(await ag.Istek(Ileti.Yeni("bil").Ek("is", "liste")));
        /// <param name="sonNo">Ekranda görülen son bildirim: sonradan gelen açık kalır.</param>
        public async Task<BildirimListesi> Kapat(string gid, long sonNo) => Coz(await ag.Istek(Ileti.Yeni("bil").Ek("is", "kapat").Ek("gid", gid).Ek("en", sonNo)));

        static HesapDurumu Durum(JsonDeger d)
        {
            var o = new HesapDurumu { Kisi = OyuncuOzet.Coz(d), Yonetici = d["yon"].Evet, Yetkili = d["yet"].Evet, Ozel = d["oz"].Evet, BanBitis = d["ban"]["bit"].Sayi(), BanNeden = d["ban"]["neden"].Metin(), Banlayan = d["ban"]["kim"].Metin() };
            foreach (var h in d["p"]["hk"]) o.Haklar.Add(h.Metin());
            return o;
        }
        static Ileti Yon(string s) => Ileti.Yeni("yon").Ek("is", s);
        public async Task<HesapDurumu> HesapBul(string adYaDaNo) => Durum(await ag.Istek(Yon("bul").Ek("q", adYaDaNo)));
        public async Task<HesapDurumu> HesapBak(string gid) => Durum(await ag.Istek(Yon("bak").Ek("gid", gid)));
        /// <param name="gun">1, 7 ya da 365.</param>
        public async Task<HesapDurumu> Banla(string gid, int gun, string neden) => Durum(await ag.Istek(Yon("ban").Ek("gid", gid).Ek("gun", gun).Ek("neden", neden)));
        public async Task<HesapDurumu> BanKaldir(string gid) => Durum(await ag.Istek(Yon("banac").Ek("gid", gid)));
        public async Task<HesapDurumu> YetkiliYap(string gid, bool ver) => Durum(await ag.Istek(Yon("yetkili").Ek("gid", gid).Ek("ver", ver)));
        public async Task<HediyeSonucu> HediyeGonder(string gid, string[] esyalar)
        {
            var d = await ag.Istek(Yon("hediye").Ek("gid", gid).Nesne("L", esyalar));
            return new HediyeSonucu { Hesap = Durum(d), Yeni = d["yeni"].Tam(), Bildirildi = d["bildirim"].Evet };
        }
    }
}
