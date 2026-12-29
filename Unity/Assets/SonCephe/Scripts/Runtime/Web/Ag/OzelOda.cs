using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public sealed class OdaOyuncusu
    {
        public OyuncuOzet Kisi;
        /// <summary>Takım ve takım içindeki yer.</summary>
        public int Takim, Yer;
        public bool Bagli, Macta;
    }

    public sealed class OdaDurumu
    {
        public string No, Sahip, Harita, Mod, Sifre;
        public bool Bot, Kilitli, Macta, Basliyor;
        /// <summary>Takım boyu ve takım sayısı.</summary>
        public int TakimBoyu, TakimSayisi;
        public OdaOyuncusu[] Oyuncular = Array.Empty<OdaOyuncusu>();

        internal static OdaDurumu Coz(JsonDeger o)
        {
            if (o.Tur != JsonTur.Nesne || !o["no"].Var) return null;
            return new OdaDurumu
            {
                No = o["no"].Metin(), Sahip = o["sahip"].Metin(), Harita = o["hr"].Metin(), Mod = o["mod"].Metin(), Sifre = o["sifre"].Metin(null), Bot = o["bot"].Evet, Kilitli = o["kilit"].Evet,
                Macta = o["mac"].Evet, Basliyor = o["bas"].Evet, TakimBoyu = o["boy"].Tam(), TakimSayisi = o["tk"].Tam(),
                Oyuncular = o["U"].Liste(u => new OdaOyuncusu { Kisi = OyuncuOzet.Coz(u), Takim = u["tk"].Tam(), Yer = u["s"].Tam(), Bagli = u["on"].Evet, Macta = u["mc"].Evet })
            };
        }
    }

    public sealed class OdaSatiri { public string No, Kuran, Harita, Mod; public int Kisi, EnCok; public bool Kilitli; }
    public sealed class OdaDaveti { public string No, Gid, Ad, Harita, Mod; public int Kisi, EnCok; }

    /// <summary>Özel oda (web/odaui.js, sunucu/oda.js). Maçı oda sahibi başlatır; 'basla' iletisi herkese <see cref="Mac"/> üzerinden gelir.</summary>
    public sealed class OzelOda
    {
        readonly AgBaglanti ag;
        public OdaDurumu Oda { get; private set; }
        public event Action Degisti;
        /// <summary>Oda kapandı ya da çıkarıldık: ayril, atildi, kop, basladi, bitti.</summary>
        public event Action<string> Kapandi;
        public event Action<OdaDaveti> DavetGeldi;

        internal OzelOda(AgBaglanti ag)
        {
            this.ag = ag;
            ag.Dinle("oda", m =>
            {
                switch (m["k"].Metin())
                {
                    case "durum": Yaz(OdaDurumu.Coz(m["o"])); break;
                    case "cikti": Oda = null; Degisti?.Invoke(); Kapandi?.Invoke(m["neden"].Metin()); break;
                    case "sahip": Yenile().Unut(); break;
                    case "davet": DavetGeldi?.Invoke(new OdaDaveti { No = m["no"].Metin(), Gid = m["g"].Metin(), Ad = Profil.AdTemiz(m["n"].Metin()), Harita = m["hr"].Metin(), Mod = m["mod"].Metin(), Kisi = m["x"].Tam(), EnCok = m["en"].Tam() }); break;
                }
            });
        }

        void Yaz(OdaDurumu o)
        {
            if (o != null && o.Sifre == null && Oda != null && Oda.No == o.No) o.Sifre = Oda.Sifre; // şifre yalnız sahibine ve yalnız bazı yanıtlarda gelir
            Oda = o;
            Degisti?.Invoke();
        }
        async Task Iste(Ileti i) { var d = await ag.Istek(i); if (d.Tur == JsonTur.Nesne && d["no"].Var) Yaz(OdaDurumu.Coz(d)); }
        static Ileti I(string s) => Ileti.Yeni("oda").Ek("is", s);

        public Task Kur(string harita, string mod, bool bot, string sifre = "") => Iste(I("kur").Ek("hr", harita).Ek("mod", mod).Ek("bot", bot).Ek("sifre", sifre ?? ""));
        public Task Gir(string no, string sifre = "") => Iste(I("gir").Ek("no", no).Ek("sifre", sifre ?? ""));
        public async Task Yenile() { var d = await ag.Istek(I("durum")); Yaz(OdaDurumu.Coz(d)); }
        public async Task Ayril() { await ag.Istek(I("ayril")); Oda = null; Degisti?.Invoke(); }
        public Task YerDegistir(int takim, int yer) => Iste(I("yer").Ek("tk", takim).Ek("s", yer));
        public async Task DavetEt(string gid) => await ag.Istek(I("davet").Ek("g", gid));
        /// <summary>null bırakılan ayar değişmez. Boş şifre kilidi kaldırır.</summary>
        public Task Ayarla(string harita = null, string mod = null, bool? bot = null, string sifre = null)
        {
            var i = I("ayar").Ek("hr", harita).Ek("mod", mod).Ek("sifre", sifre);
            if (bot.HasValue) i.Ek("bot", bot.Value);
            return Iste(i);
        }
        public Task Cikar(string gid) => Iste(I("at").Ek("g", gid));
        public Task Devret(string gid) => Iste(I("devret").Ek("g", gid));
        public async Task Baslat() => await ag.Istek(I("basla"));
        public async Task<OdaSatiri[]> Liste()
            => (await ag.Istek(I("liste"))).Liste(o => new OdaSatiri { No = o["no"].Metin(), Kuran = Profil.AdTemiz(o["n"].Metin()), Harita = o["hr"].Metin(), Mod = o["mod"].Metin(), Kisi = o["k"].Tam(), EnCok = o["en"].Tam(), Kilitli = o["kilit"].Evet });

        internal void Hosgeldin() => Yenile().Unut();
        internal void Cikis() { Oda = null; }
    }
}
