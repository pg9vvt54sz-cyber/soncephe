using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public class KlanOzet
    {
        public string Id, Ad, Etiket, Aciklama, Tur, SahipAd, DavetEden;
        /// <summary>Logo: [sembol 0-15, renk 0-11, zemin 0-11].</summary>
        public int[] Logo = new int[3];
        public int Seviye, Xp, HaftaPuani, Uye, EnCokUye;
        public bool IstekGonderdim, DavetliyimBuKlana;

        internal T Al<T>(JsonDeger o) where T : KlanOzet
        {
            Id = o["id"].Metin(); Ad = o["ad"].Metin(); Etiket = o["et"].Metin(); Aciklama = o["ac"].Metin(); Tur = o["tur"].Metin(); SahipAd = o["sahip"].Metin(); DavetEden = o["kim"].Metin();
            Logo = new[] { o["lg"]["s"].Tam(), o["lg"]["r"].Tam(), o["lg"]["z"].Tam() };
            Seviye = o["sv"].Tam(1); Xp = o["xp"].Tam(); HaftaPuani = o["hp"].Tam(); Uye = o["n"].Tam(); EnCokUye = o["en"].Tam();
            IstekGonderdim = o["ist"].Evet; DavetliyimBuKlana = o["dav"].Evet;
            return (T)this;
        }
    }

    public sealed class KlanUyesi
    {
        public OyuncuOzet Kisi;
        /// <summary>0 üye, 1 yönetici, 2 lider.</summary>
        public int Rol;
        public double Katilma, SonGorulme;
        public int Xp, HaftaPuani, Mac, Oldurme, Galibiyet;
        internal static KlanUyesi Coz(JsonDeger u) => new KlanUyesi
        {
            Kisi = OyuncuOzet.Coz(u), Rol = u["r"].Tam(), Katilma = u["t"].Sayi(), SonGorulme = u["son"].Sayi(), Xp = u["xp"].Tam(), HaftaPuani = u["hp"].Tam(), Mac = u["mac"].Tam(), Oldurme = u["kl"].Tam(), Galibiyet = u["gal"].Tam()
        };
    }

    public sealed class KlanTam : KlanOzet
    {
        public int Rolum, SeviyeAlt, SeviyeUst, Sira, ToplamMac, ToplamOldurme, ToplamGalibiyet, CevrimiciUye;
        public string Duyuru = "";
        public double Kurulus;
        public KlanUyesi[] Uyeler = Array.Empty<KlanUyesi>();
        /// <summary>Katılmak isteyenler ve davet edilenler: yalnız yönetici ve lidere gelir.</summary>
        public KlanUyesi[] Istekler = Array.Empty<KlanUyesi>(), Davetler = Array.Empty<KlanUyesi>();
        public (double zaman, string metin)[] Kayitlar = Array.Empty<(double, string)>();
        public readonly List<SohbetIletisi> Iletiler = new List<SohbetIletisi>();
        public long OkunanIleti;

        internal static KlanTam Coz(JsonDeger o)
        {
            var k = new KlanTam().Al<KlanTam>(o);
            k.Rolum = o["ben"].Tam(); k.SeviyeAlt = o["alt"].Tam(); k.SeviyeUst = o["ust"].Tam(); k.Sira = o["sira"].Tam(); k.Duyuru = o["dy"].Metin(); k.Kurulus = o["t"].Sayi();
            var t = o["top"];
            k.ToplamMac = t["mac"].Tam(); k.ToplamOldurme = t["kl"].Tam(); k.ToplamGalibiyet = t["gal"].Tam(); k.CevrimiciUye = t["on"].Tam();
            k.Uyeler = o["uye"].Liste(KlanUyesi.Coz);
            k.Istekler = o["istek"].Liste(KlanUyesi.Coz);
            k.Davetler = o["davet"].Liste(KlanUyesi.Coz);
            k.Kayitlar = o["kay"].Liste(x => (x["t"].Sayi(), x["m"].Metin()));
            foreach (var m in o["msj"]) k.Iletiler.Add(SohbetIletisi.Coz(m));
            k.OkunanIleti = o["ok"].Uzun();
            return k;
        }
    }

    /// <summary>Klan kurma ve düzenleme alanları. null bırakılan alan değişmez.</summary>
    public sealed class KlanBicimi
    {
        public string Ad, Etiket, Aciklama, Duyuru;
        /// <summary>"acik", "onay" ya da "kapali".</summary>
        public string Tur;
        public int[] Logo;
    }

    /// <summary>Klanlar (web/ajans.js, sunucu/ajans.js). Bütün yetkileri sunucu denetler; her işlemin yanıtı klanın yeni durumudur.</summary>
    public sealed class Klan
    {
        readonly AgBaglanti ag;
        string ben;
        /// <summary>Klanım; klanda değilsem null.</summary>
        public KlanTam Benim { get; private set; }
        /// <summary>Klanda değilken: gelen davetler ve gönderdiğim istekler.</summary>
        public KlanOzet[] GelenDavetler { get; private set; } = Array.Empty<KlanOzet>();
        public KlanOzet[] Isteklerim { get; private set; } = Array.Empty<KlanOzet>();
        public int Okunmamis { get { int n = 0; if (Benim != null) foreach (var m in Benim.Iletiler) if (m.Gonderen != ben && m.No > Benim.OkunanIleti) n++; return n; } }
        public event Action Degisti;
        public event Action<string> Bildirim;
        public event Action<SohbetIletisi> IletiGeldi;

        internal Klan(AgBaglanti ag) { this.ag = ag; ag.Dinle("aj", Gelen); }
        static Ileti I(string s) => Ileti.Yeni("aj").Ek("is", s);

        void Uygula(JsonDeger d)
        {
            if (!d["a"].Geldi) return;
            Benim = d["a"].Var ? KlanTam.Coz(d["a"]) : null;
            GelenDavetler = d["dav"].Liste(o => new KlanOzet().Al<KlanOzet>(o));
            Isteklerim = d["ist"].Liste(o => new KlanOzet().Al<KlanOzet>(o));
            Degisti?.Invoke();
        }
        async Task Yap(Ileti i) => Uygula(await ag.Istek(i));

        static Ileti Bicim(Ileti i, KlanBicimi b)
        {
            i.Ek("ad", b.Ad).Ek("et", b.Etiket).Ek("ac", b.Aciklama).Ek("tur", b.Tur).Ek("dy", b.Duyuru);
            if (b.Logo != null) i.Nesne("lg", new Dictionary<string, object> { ["s"] = b.Logo[0], ["r"] = b.Logo[1], ["z"] = b.Logo[2] });
            return i;
        }

        public Task Yenile() => Yap(I("al"));
        public Task Kur(KlanBicimi b) => Yap(Bicim(I("kur"), b));
        public Task Duzenle(KlanBicimi b) => Yap(Bicim(I("duzen"), b));
        /// <summary>Boş metin: katılınabilecek klanlar.</summary>
        public async Task<KlanOzet[]> Ara(string metin) => (await ag.Istek(I("ara").Ek("q", metin ?? "")))["L"].Liste(o => new KlanOzet().Al<KlanOzet>(o));
        public async Task<KlanTam> Bak(string id) => KlanTam.Coz((await ag.Istek(I("bak").Ek("id_", id)))["b"]);
        /// <returns>İlk 50 klan ve kendi klanımın sırası (0: yok).</returns>
        public async Task<(KlanOzet[] liste, int benim)> Siralama(bool haftalik)
        {
            var d = await ag.Istek(I("sira").Ek("tur", haftalik ? "hafta" : "toplam"));
            return (d["L"].Liste(o => new KlanOzet().Al<KlanOzet>(o)), d["ben"].Tam());
        }
        /// <summary>Açık klana hemen girer, onaylı klana istek yollar, davetliyse kabul eder.</summary>
        public Task Katil(string id) => Yap(I("katil").Ek("id_", id));
        public Task IstekGeriAl(string id) => Yap(I("geri").Ek("id_", id));
        public Task DavetReddet(string id) => Yap(I("davetret").Ek("id_", id));
        public Task IstekKabul(string gid) => Yap(I("kabul").Ek("gid", gid));
        public Task IstekReddet(string gid) => Yap(I("ret").Ek("gid", gid));
        public Task DavetEt(string gid) => Yap(I("davet").Ek("gid", gid));
        public Task DavetEtAra(string adYaDaNo) => Yap(I("davet").Ek("q", adYaDaNo));
        public Task DavetGeriAl(string gid) => Yap(I("davetgeri").Ek("gid", gid));
        public Task Ayril() => Yap(I("ayril"));
        public Task Cikar(string gid) => Yap(I("cikar").Ek("gid", gid));
        /// <param name="rol">0 üye, 1 yönetici.</param>
        public Task RolVer(string gid, int rol) => Yap(I("rol").Ek("gid", gid).Ek("r", rol));
        public Task Devret(string gid) => Yap(I("devret").Ek("gid", gid));
        /// <param name="ad">Onay için klan adı aynen yazılır.</param>
        public Task Dagit(string ad) => Yap(I("sil").Ek("ad", ad));
        public async Task Yaz(string metin) { var d = await ag.Istek(I("yaz").Ek("m", metin)); Uygula(d); }
        public async Task TakimaDavet(string gid) => await ag.Istek(I("takim").Ek("gid", gid));

        public async Task Okundu()
        {
            if (Benim == null || Benim.Iletiler.Count == 0) return;
            long i = Benim.Iletiler[Benim.Iletiler.Count - 1].No;
            if (i <= Benim.OkunanIleti) return;
            Benim.OkunanIleti = i;
            Degisti?.Invoke();
            await ag.Istek(I("okundu").Ek("i", i));
        }

        void Gelen(JsonDeger m)
        {
            string ad = m["ad"].Metin(), n = Profil.AdTemiz(m["n"].Metin());
            switch (m["k"].Metin())
            {
                case "msj":
                    if (Benim == null) return;
                    var q = SohbetIletisi.Coz(m["q"]);
                    if (Benim.Iletiler.Exists(x => x.No == q.No)) return;
                    Benim.Iletiler.Add(q);
                    IletiGeldi?.Invoke(q);
                    Degisti?.Invoke();
                    return;
                case "bitti": Bildirim?.Invoke(ad + " klanı dağıtıldı"); break;
                case "istek": Bildirim?.Invoke(n + " klanına katılmak istiyor"); break;
                case "girdin": Bildirim?.Invoke(ad + " klanına katıldın"); break;
                case "davet": Bildirim?.Invoke(n + " seni " + ad + " klanına davet etti"); break;
                case "sahip": Bildirim?.Invoke(ad + " klanının lideri artık sensin"); break;
                case "atildi": Bildirim?.Invoke(ad + " klanından çıkarıldın"); break;
            }
            Yenile().Unut(ag.Gunluk);
        }

        internal void Hosgeldin(string gid) { ben = gid; Yenile().Unut(ag.Gunluk); }
        internal void Cikis() { ben = null; Benim = null; GelenDavetler = Isteklerim = Array.Empty<KlanOzet>(); }
    }
}
