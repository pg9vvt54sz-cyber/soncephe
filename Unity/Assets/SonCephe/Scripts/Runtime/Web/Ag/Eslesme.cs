using System;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum EslesmeDurumu { Yok, Araniyor, Sirada }

    /// <summary>
    /// Maç arama, süren maça dönme ve arkadaşı izleme (web/mac.js bul). Takımda maçı yalnız lider başlatır; öteki üyelere maç kendiliğinden gelir (<see cref="Mac.Basladi"/>).
    /// </summary>
    public sealed class Eslesme
    {
        const double YanitMs = 15000;
        readonly AgBaglanti ag;
        readonly Mac mac;
        readonly Lobi lobi;
        TaskCompletionSource<MacBaslangic> bekleyen;
        double sonMs;

        public EslesmeDurumu Durum { get; private set; }
        /// <summary>Sunucu doluysa kuyruktaki yerim; yoksa 0.</summary>
        public int Sira { get; private set; }
        public event Action Degisti;

        internal Eslesme(AgBaglanti ag, Mac mac, Lobi lobi)
        {
            this.ag = ag; this.mac = mac; this.lobi = lobi;
            mac.SiraGeldi = y => { if (bekleyen == null) return; Sira = y; Durum = EslesmeDurumu.Sirada; Degisti?.Invoke(); };
        }

        /// <summary>
        /// Seçili harita ve kiple maç arar; maçın başlangıç bilgisi gelince biter. Hata kodları: mod, oda, macta, lider, boy, izliyor ve
        /// hazir (takım arkadaşı hazır değil: <paramref name="zorla"/> ile yeniden istenir).
        /// </summary>
        public Task<MacBaslangic> Ara(bool zorla = false) =>
            Iste(Ileti.Yeni("mac").Ek("is", "ara").Ek("hr", lobi.GecerliHarita).Ek("mod", lobi.GecerliMod).Ek("doldur", lobi.Doldur ? 1 : 0).Ek("zorla", zorla ? 1 : 0));

        /// <summary>Koptuğum maça döner. Kod "yok": maç sona ermiş.</summary>
        public Task<MacBaslangic> Don() => Iste(Ileti.Yeni("mac").Ek("is", "bagla"));

        /// <summary>Arkadaşımı maçta izlerim. Kodlar: macta, arkadas, oda, yok.</summary>
        public Task<MacBaslangic> Izle(string gid) => Iste(Ileti.Yeni("mac").Ek("is", "seyret").Ek("g", gid));

        public async Task Iptal()
        {
            Bitir(null, new AgHata("iptal", "Arama bırakıldı"));
            await ag.Istek(Ileti.Yeni("mac").Ek("is", "iptal"));
        }

        async Task<MacBaslangic> Iste(Ileti i)
        {
            if (mac.Acik) { i.Bitir(out _); return mac.Baslangic; }
            if (bekleyen != null) { i.Bitir(out _); throw new AgHata("suruyor", "Maç zaten aranıyor"); }
            var s = bekleyen = new TaskCompletionSource<MacBaslangic>();
            sonMs = AgSaat.Ms + YanitMs;
            Durum = EslesmeDurumu.Araniyor;
            Sira = 0;
            mac.Bekleyen = b => Bitir(b, null);
            Degisti?.Invoke();
            try { await ag.Istek(i); }
            catch (AgHata h)
            {
                // Maç, isteğin yanıtından önce başlamış olabilir
                if (bekleyen == s) Bitir(null, h);
            }
            return await s.Task;
        }

        void Bitir(MacBaslangic b, AgHata h)
        {
            var s = bekleyen;
            if (s == null) return;
            bekleyen = null;
            mac.Bekleyen = null;
            Durum = EslesmeDurumu.Yok;
            Sira = 0;
            Degisti?.Invoke();
            if (h != null) s.TrySetException(h); else s.TrySetResult(b);
        }

        internal void Koptu() => Bitir(null, new AgHata(AgHata.Yok, "Bağlantı koptu"));
        internal void Guncelle()
        {
            if (bekleyen != null && Durum == EslesmeDurumu.Araniyor && AgSaat.Ms > sonMs) Bitir(null, new AgHata(AgHata.Yok, "Maç sunucusu yanıt vermedi"));
        }
    }
}
