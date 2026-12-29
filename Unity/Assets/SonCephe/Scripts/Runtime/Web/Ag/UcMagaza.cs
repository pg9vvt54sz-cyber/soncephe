using System;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum UcTalepDurumu { Bekliyor, Onaylandi, Reddedildi, Vazgecildi }
    public sealed class UcPaketi { public int Uc, Hediye, Kurus; }
    public sealed class UcTalebi { public string No; public int Paket; public UcTalepDurumu Durum; public double Zaman, SonucZamani; }
    public sealed class UcBonusu { public int Esik; public string Esya; public bool Alindi; }
    /// <summary>Yönetici ekranındaki bekleyen talep.</summary>
    public sealed class UcBekleyen { public string No, Gid, HesapAdi, Ad; public int Paket; public double Zaman; public bool Cevrimici; }

    /// <summary>
    /// UC paketleri (web/uc.js, sunucu/uc.js). Oyun içinden ödeme alınmaz: oyuncu talep açar, yönetici onaylayınca bakiye sunucuda artar.
    /// Aynı paket için bekleyen talep varken yeni istek ikinci talep açmaz.
    /// </summary>
    public sealed class UcMagaza
    {
        readonly AgBaglanti ag;
        readonly Cuzdan cuzdan;
        public UcPaketi[] Paketler { get; private set; } = Array.Empty<UcPaketi>();
        public UcBonusu[] Bonuslar { get; private set; } = Array.Empty<UcBonusu>();
        public UcTalebi[] Talepler { get; private set; } = Array.Empty<UcTalebi>();
        /// <summary>Şimdiye kadar onaylanan toplam UC (bonus eşikleri için).</summary>
        public int ToplamAlinan { get; private set; }
        /// <summary>Arkadaşların en çok aldığı paket; yoksa -1.</summary>
        public int Gozde { get; private set; } = -1;
        public event Action Degisti;
        /// <summary>Talep sonuçlandı (onaylandı mı, paket numarası).</summary>
        public event Action<bool, int> TalepSonuclandi;
        /// <summary>Yöneticiye: yeni talep (ad, paket, bekleyen sayısı).</summary>
        public event Action<string, int, int> YeniTalep;

        internal UcMagaza(AgBaglanti ag, Cuzdan c)
        {
            this.ag = ag; cuzdan = c;
            ag.Dinle("uc", m =>
            {
                if (m["k"].Esit("yeni")) { YeniTalep?.Invoke(Profil.AdTemiz(m["n"].Metin()), m["p"].Tam(), m["s"].Tam()); return; }
                cuzdan.Al(m);
                TalepSonuclandi?.Invoke(m["k"].Esit("onay"), m["p"].Tam());
                Yenile().Unut(ag.Gunluk);
            });
        }
        static Ileti I(string s) => Ileti.Yeni("uc").Ek("is", s);

        async Task<JsonDeger> Iste(Ileti i)
        {
            var d = await ag.Istek(i);
            cuzdan.Al(d);
            ToplamAlinan = d["uca"].Tam();
            Gozde = d["fav"].Tam(-1);
            Paketler = d["paket"].Liste(p => new UcPaketi { Uc = p[0].Tam(), Hediye = p[1].Tam(), Kurus = p[2].Tam() });
            var alinan = new System.Collections.Generic.HashSet<int>(d["ucb"].Tamlar());
            int n = 0;
            Bonuslar = d["bonus"].Liste(b => new UcBonusu { Esik = b[0].Tam(), Esya = b[1].Metin(), Alindi = alinan.Contains(n++) });
            Talepler = d["L"].Liste(x => new UcTalebi { No = x["no"].Metin(), Paket = x["p"].Tam(), Durum = (UcTalepDurumu)Math.Max(0, Math.Min(3, x["d"].Tam())), Zaman = x["t"].Sayi(), SonucZamani = x["dt"].Sayi() });
            Degisti?.Invoke();
            return d;
        }

        public async Task Yenile() => await Iste(I("al"));
        public async Task TalepAc(int paket) => await Iste(I("iste").Ek("p", paket));
        public async Task TalepGeriAl(string no) => await Iste(I("vaz").Ek("no", no));
        /// <returns>Açılan eşya.</returns>
        public async Task<string> BonusAl(int sira) => (await Iste(I("bonus").Ek("i", sira)))["yeni"].Metin();

        // ---- yalnız yönetici hesabı; yetkiyi sunucu denetler
        static UcBekleyen[] Bekleyenler(JsonDeger d) => d["L"].Liste(x => new UcBekleyen { No = x["no"].Metin(), Gid = x["gid"].Metin(), HesapAdi = x["ad"].Metin(), Ad = Profil.AdTemiz(x["n"].Metin()), Paket = x["p"].Tam(), Zaman = x["t"].Sayi(), Cevrimici = x["on"].Evet });
        public async Task<UcBekleyen[]> BekleyenTalepler() => Bekleyenler(await ag.Istek(I("liste")));
        public async Task<UcBekleyen[]> Onayla(string no) => Bekleyenler(await ag.Istek(I("onay").Ek("no", no)));
        public async Task<UcBekleyen[]> Reddet(string no) => Bekleyenler(await ag.Istek(I("ret").Ek("no", no)));
    }
}
