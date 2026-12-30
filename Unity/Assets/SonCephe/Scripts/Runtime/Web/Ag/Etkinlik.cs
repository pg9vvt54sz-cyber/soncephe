using System;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Etkinliğin sunucudaki hâli: tablo (fiyat, oran, yol) ve oyuncunun yeri.</summary>
    public sealed class EtkinlikDurumu
    {
        /// <summary>Yolun sonundaki ödülün anahtarı.</summary>
        public string Odul;
        public int Yol, Adim, Atis;
        /// <summary>Sıradaki atışın fiyatı; yol bittiyse 0.</summary>
        public int Fiyat;
        public int[] Fiyatlar = new int[0];
        /// <summary>Kırmızı (2 adım) gelme olasılığı, yüzde.</summary>
        public int Kirmizi;
        public long Harcanan;
        /// <summary>Ödül oyuncuda var.</summary>
        public bool Var;
        /// <summary>İlk n atışın toplam fiyatı.</summary>
        public long Toplam(int n) { long t = 0; for (int i = 0; i < n && i < Fiyatlar.Length; i++) t += Fiyatlar[i]; return t; }
    }

    /// <summary>Bir atışın sonucu: mavi 1, kırmızı 2 adım.</summary>
    public sealed class EtkinlikAtisi { public int Adim, Once, Sonra; public bool Bitti; public EtkinlikDurumu Durum; }

    /// <summary>
    /// Kızıl GT yarış yolu (sunucu/etkinlik.js). Fiyat, çekiliş ve adım sunucuda belirlenir. İstek numarası sonuç gelene kadar saklanır:
    /// bağlantı koparsa aynı atış yinelenir, sunucu aynı sonucu döndürür ve ikinci kez UC almaz.
    /// </summary>
    public sealed class Etkinlik
    {
        public const string Odul = "a.SporAraba";
        readonly AgBaglanti ag;
        readonly Cuzdan cuzdan;
        string no;

        /// <summary>Son bilinen durum; sunucudan hiç gelmediyse null.</summary>
        public EtkinlikDurumu Durum { get; private set; }
        /// <summary>Sonucu bilinmeyen bir atış var.</summary>
        public bool Belirsiz => no != null;
        public event Action Degisti;

        internal Etkinlik(AgBaglanti ag, Cuzdan c) { this.ag = ag; cuzdan = c; }

        void Al(JsonDeger d)
        {
            Durum = new EtkinlikDurumu
            {
                Odul = d["odul"].Metin(Odul), Yol = d["yol"].Tam(), Adim = d["p"].Tam(), Atis = d["n"].Tam(), Fiyat = d["f"].Tam(),
                Fiyatlar = d["fiyat"].Liste(x => x.Tam()), Kirmizi = d["kirmizi"].Tam(), Harcanan = d["har"].Uzun(), Var = d["var"].Tam() > 0
            };
            cuzdan.Al(d);
            Degisti?.Invoke();
        }

        public async Task Yenile() => Al(await ag.Istek(Ileti.Yeni("etk").Ek("is", "al")));

        public async Task<EtkinlikAtisi> At()
        {
            if (no == null) no = AgArac.YeniNo();
            JsonDeger d = default;
            for (int i = 0; ; i++)
            {
                try { d = await ag.Istek(Ileti.Yeni("etk").Ek("is", "at").Ek("no", no)); break; }
                catch (AgHata h)
                {
                    if (!h.Belirsiz) { if (h.Kod != "hiz") no = null; throw; }
                    if (i >= 3) throw new AgHata(AgHata.Yok, "Bağlantı koptu. Yeniden bastığında aynı atış sürer, ikinci kez UC alınmaz.");
                    await ag.Bekle(1200);
                }
            }
            no = null;
            Al(d);
            var s = d["s"];
            return new EtkinlikAtisi { Adim = s["z"].Tam(), Once = s["p0"].Tam(), Sonra = s["p"].Tam(), Bitti = Durum.Adim >= Durum.Yol, Durum = Durum };
        }

        internal void Cikis() { no = null; Durum = null; }
    }
}
