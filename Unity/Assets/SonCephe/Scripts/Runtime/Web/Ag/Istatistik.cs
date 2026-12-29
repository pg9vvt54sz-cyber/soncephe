using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Dokununca açılan küçük oyuncu kartı.</summary>
    public sealed class OyuncuKarti
    {
        public OyuncuOzet Kisi;
        public bool Gizli;
        public int Kademe, EnYuksek, Mac, Galibiyet, Oldurme, SonSezonNo, SonSezonKademe;
        public double Kd;
        public Dictionary<string, ModRutbesi> Modlar;
    }

    public sealed class MacGecmisi
    {
        public string Tarih, Harita, Mod;
        public bool Kazandi, Berabere;
        /// <summary>false: puansız maç (Kademe, Puan ve PuanFarki gelmez). OzelOda: yalnız geçmişe yazılan maç.</summary>
        public bool Dereceli, OzelOda;
        /// <summary>Boy: takım boyu (1, 2, 4; Arena 8). Gercek, Bot: maçtaki gerçek ve bilgisayar oyuncu sayısı.</summary>
        public int Yer, Oldurme, Xp, Uc, Takim, Kisi, Kademe, Puan, PuanFarki, Boy, Gercek, Bot;
        /// <summary>Kaldırdığım arkadaş sayısı; eski kayıtta yoksa null.</summary>
        public int? Kaldirma;
        public double Hasar, YasamaSn;
        internal static MacGecmisi Coz(JsonDeger h) => new MacGecmisi
        {
            Tarih = h["d"].Metin(), Harita = h["hr"].Metin(), Mod = h["rm"].Metin(), Kazandi = h["won"].Evet, Yer = h["place"].Tam(), Oldurme = h["kills"].Tam(), Xp = h["xp"].Tam(), Uc = h["uc"].Tam(), Takim = h["takim"].Tam(),
            Kisi = h["kisi"].Tam(), Kademe = h["kn"].Tam(), Puan = h["kp"].Tam(), PuanFarki = h["kpd"].Tam(), Berabere = h["ber"].Evet, Dereceli = h["kp"].Var, OzelOda = h["oda"].Evet, Boy = h["boy"].Tam(), Gercek = h["g"].Tam(), Bot = h["b"].Tam(), Kaldirma = h["kal"].Var ? h["kal"].Tam() : (int?)null, Hasar = h["dmg"].Sayi(), YasamaSn = h["surv"].Sayi()
        };
    }

    public sealed class OyuncuProfili
    {
        public string Gid, Ad, Ulke, Foto, Karakter, Silah, Silah2, Cerceve, Arkaplan, Unvan, SilahDeseni, AnaMod;
        public int Seviye, Xp, Mac, Galibiyet, Oldurme, Olum, EnIyi, Puan, Kademe, EnYuksek, SonSezonNo, SonSezonKademe;
        public double Hasar, SureSn;
        /// <summary>İstatistikleri gizli.</summary>
        public bool Gizli, Bilgisayar;
        /// <summary>0 çevrimdışı, 1 lobide, 2 maçta.</summary>
        public int Cevrimici;
        public Dictionary<string, object> Kusam, Desenler;
        public Dictionary<string, ModRutbesi> Modlar;
        public MacGecmisi[] Gecmis;
        /// <summary>Yanıtın bütün alanları (bm, ed, sk gibi kuşam ekleri).</summary>
        public Dictionary<string, object> Ham;
    }

    public sealed class Vitrin
    {
        /// <summary>Raf: en çok 9 öğe, "alet|desen".</summary>
        public string[] Raf = Array.Empty<string>();
        public string[] Araclar = Array.Empty<string>();
        internal static Vitrin Coz(JsonDeger v) => v.Var ? new Vitrin { Raf = v["r"].Metinler(), Araclar = v["a"].Metinler() } : null;
    }

    public sealed class GelenHediye { public OyuncuOzet Kisi; public string Tur; public double Zaman; public int Puan; }

    /// <summary>Kendi salonum: beğeni, popülerlik, itibar, hediyeler, görünürlük ve vitrin.</summary>
    public sealed class SalonBilgisi
    {
        public int Begeni, Populerlik, Itibar, ItibarSayisi, YeniHediye, KalanHediyeHakki;
        /// <summary>0 herkes, 1 arkadaşlar, 2 kimse.</summary>
        public int IstatistikGorunurlugu, VitrinGorunurlugu;
        public Vitrin Vitrin;
        public GelenHediye[] Hediyeler = Array.Empty<GelenHediye>();
    }

    /// <summary>Başka bir oyuncunun salonu.</summary>
    public sealed class SalonGorunumu { public int Begeni, Populerlik, Itibar, KalanHediyeHakki; public Vitrin Vitrin; public bool VitrinGizli, IstatistikGizli, BugunBegendim; }

    /// <summary>Oyuncu kartı, profil sayfası ve salon (web/profil*.js, sunucu/rank.js 'kart' ve 'profil', sunucu/salon.js).</summary>
    public sealed class Istatistik
    {
        readonly AgBaglanti ag;
        readonly Hesap hesap;
        /// <summary>Beğeni geldi (kimden, toplam).</summary>
        public event Action<string, int> BegeniGeldi;
        /// <summary>Hediye geldi (kimden, tür: cicek, kahve, kupa; toplam popülerlik).</summary>
        public event Action<string, string, int> HediyeGeldi;

        internal Istatistik(AgBaglanti ag, Hesap h)
        {
            this.ag = ag; hesap = h;
            ag.Dinle("sl", m =>
            {
                string n = Profil.AdTemiz(m["n"].Metin());
                if (m["k"].Esit("begeni")) BegeniGeldi?.Invoke(n, m["bg"].Tam());
                else if (m["k"].Esit("hediye")) HediyeGeldi?.Invoke(n, m["h"].Metin(), m["pop"].Tam());
            });
        }

        public async Task<OyuncuKarti> Kart(string gid)
        {
            var d = await ag.Istek(Ileti.Yeni("rk").Ek("is", "kart").Ek("gid", gid));
            return new OyuncuKarti
            {
                Kisi = OyuncuOzet.Coz(d), Gizli = d["gz"].Evet, Kademe = d["kn"].Tam(), EnYuksek = d["en"].Tam(), Mac = d["mac"].Tam(), Galibiyet = d["win"].Tam(), Oldurme = d["kill"].Tam(), Kd = d["kd"].Sayi(),
                Modlar = ModRutbesi.Hepsi(d["m"]), SonSezonNo = d["gs"]["no"].Tam(), SonSezonKademe = d["gs"]["en"].Tam()
            };
        }

        public async Task<OyuncuProfili> ProfilAl(string gid)
        {
            var d = await ag.Istek(Ileti.Yeni("rk").Ek("is", "profil").Ek("gid", gid));
            return new OyuncuProfili
            {
                Gid = d["id"].Metin(), Ad = Profil.AdTemiz(d["name"].Metin()), Ulke = d["ul"].Metin(), Foto = d["foto"].Metin(), Karakter = d["char"].Metin(), Silah = d["weapon"].Metin(), Silah2 = d["weapon2"].Metin(),
                Cerceve = d["cr"].Metin(), Arkaplan = d["pa"].Metin(), Unvan = d["un"].Metin(), SilahDeseni = d["sk"].Metin(), AnaMod = d["ana"].Metin(), Seviye = d["level"].Tam(1), Xp = d["xp"].Tam(), Mac = d["matches"].Tam(),
                Galibiyet = d["wins"].Tam(), Oldurme = d["kills"].Tam(), Olum = d["deaths"].Tam(), EnIyi = d["best"].Tam(), Puan = d["kp"].Tam(), Kademe = d["kn"].Tam(), EnYuksek = d["enk"].Tam(), Hasar = d["dmg"].Sayi(),
                SureSn = d["time"].Sayi(), Gizli = d["gz"].Evet, Bilgisayar = d["pc"].Evet, Cevrimici = d["on"].Tam(), SonSezonNo = d["gs"]["no"].Tam(), SonSezonKademe = d["gs"]["en"].Tam(),
                Kusam = d["eq"].Kopya() as Dictionary<string, object>, Desenler = d["sd"].Kopya() as Dictionary<string, object>, Modlar = ModRutbesi.Hepsi(d["m"]), Gecmis = d["history"].Liste(MacGecmisi.Coz),
                Ham = d.Kopya() as Dictionary<string, object>
            };
        }

        /// <summary>Bayrak seçimi: iki harfli ülke kodu, "" bayraksız.</summary>
        public async Task<string> BayrakSec(string ulke)
        {
            var d = await ag.Istek(Ileti.Yeni("bayrak").Ek("k", ulke ?? ""));
            string u = d["ul"].Metin();
            hesap.UlkeYaz(u);
            return u;
        }

        static Ileti Sl(string s) => Ileti.Yeni("sl").Ek("is", s);

        public async Task<SalonBilgisi> Salonum()
        {
            var d = await ag.Istek(Sl("al"));
            return new SalonBilgisi
            {
                Begeni = d["bg"].Tam(), Populerlik = d["pop"].Tam(), Itibar = d["it"].Tam(), ItibarSayisi = d["itN"].Tam(), YeniHediye = d["yeni"].Tam(), KalanHediyeHakki = d["hak"].Tam(),
                IstatistikGorunurlugu = d["gv"]["i"].Tam(), VitrinGorunurlugu = d["gv"]["v"].Tam(), Vitrin = Vitrin.Coz(d["vit"]),
                Hediyeler = d["gel"].Liste(x => new GelenHediye { Kisi = OyuncuOzet.Coz(x), Tur = x["k"].Metin(), Zaman = x["t"].Sayi(), Puan = x["p"].Tam() })
            };
        }

        public async Task<SalonGorunumu> Salon(string gid)
        {
            var d = await ag.Istek(Sl("profil").Ek("gid", gid));
            return new SalonGorunumu { Begeni = d["bg"].Tam(), Populerlik = d["pop"].Tam(), Itibar = d["it"].Tam(), KalanHediyeHakki = d["hak"].Tam(), Vitrin = Vitrin.Coz(d["vit"]), VitrinGizli = d["vg"].Evet, IstatistikGizli = d["ig"].Evet, BugunBegendim = d["bn"].Evet };
        }

        /// <returns>Oyuncunun yeni beğeni sayısı.</returns>
        public async Task<int> Begen(string gid) => (await ag.Istek(Sl("begen").Ek("gid", gid)))["bg"].Tam();
        /// <param name="tur">cicek, kahve ya da kupa.</param>
        public async Task<(int populerlik, int kalanHak)> HediyeYolla(string gid, string tur)
        {
            var d = await ag.Istek(Sl("hediye").Ek("gid", gid).Ek("k", tur));
            return (d["pop"].Tam(), d["hak"].Tam());
        }
        public async Task HediyeleriGordum() => await ag.Istek(Sl("gordum"));
        public async Task GorunurlukYaz(int istatistik, int vitrin) => await ag.Istek(Sl("gorunur").Ek("i", istatistik).Ek("v", vitrin));
        public async Task<Vitrin> VitrinYaz(string[] raf, string[] araclar) => Vitrin.Coz((await ag.Istek(Sl("vitrin").Nesne("r", raf).Nesne("a", araclar)))["vit"]);
    }
}
