using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Sandıktan çıkan tek sonuç: eşya ya da UC.</summary>
    public sealed class SansSonucu
    {
        public string Esya;
        /// <summary>Teselli olarak verilen UC; eşya çıktıysa 0.</summary>
        public int Uc;
        /// <summary>Nadirlik sınıfı.</summary>
        public int Sinif;
        /// <summary>Eşya zaten vardı: karşılığı UC olarak geri verildi.</summary>
        public int Iade;
    }

    /// <summary>Girişte verilen UC: "ilk" (ilk giriş) ya da "gun" (günlük).</summary>
    public readonly struct UcKazanci { public readonly string Neden; public readonly int Uc; public UcKazanci(string n, int u) { Neden = n; Uc = u; } }

    /// <summary>
    /// Mağaza sandığı (web/sans.js, sunucu/sans.js). Çekilişi sunucu yapar. İşlem numarası sonuç gelene kadar saklanır:
    /// bağlantı koparsa aynı çevirme yinelenir, sunucu aynı sonucu döndürür ve ikinci kez UC almaz.
    /// </summary>
    public sealed class Sans
    {
        readonly AgBaglanti ag;
        readonly Cuzdan cuzdan;
        string no;
        int adet;

        public int TekFiyat { get; private set; }
        public int BesFiyat { get; private set; }
        /// <summary>Sunucunun oran, teselli ve iade tabloları (ekranda gösterilir).</summary>
        public Dictionary<string, object> Tablolar { get; private set; } = new Dictionary<string, object>();
        /// <summary>Payların tamamı: bir eşyanın şansı kendi payı / Pay.</summary>
        public int Pay { get; private set; } = 100000;
        /// <summary>Çıkabilecek eşyalar: [anahtar, sınıf, pay].</summary>
        public List<object> Liste { get; private set; } = new List<object>();
        /// <summary>Sonucu bilinmeyen çevirmenin adedi; yoksa 0.</summary>
        public int Belirsiz => no != null ? adet : 0;
        public event Action Degisti;
        public event Action<UcKazanci> Kazanildi;

        internal Sans(AgBaglanti ag, Cuzdan c) { this.ag = ag; cuzdan = c; }

        internal void Giris(JsonDeger s)
        {
            cuzdan.Al(s);
            foreach (var k in s["K"]) Kazanildi?.Invoke(new UcKazanci(k[0].Metin(), k[1].Tam()));
        }

        public async Task Yenile()
        {
            var d = await ag.Istek(Ileti.Yeni("sa").Ek("is", "al"));
            Giris(d);
            TekFiyat = d["fiyat"]["1"].Tam();
            BesFiyat = d["fiyat"]["5"].Tam(250);
            Pay = Math.Max(1, d["pay"].Tam(100000));
            foreach (var k in new[] { "oran", "teselli", "iade", "kazanc" }) Tablolar[k] = d[k].Kopya();
            Liste = d["L"].Kopya() as List<object> ?? new List<object>();
            Degisti?.Invoke();
        }

        /// <param name="n">1 ya da 5.</param>
        public async Task<SansSonucu[]> Cevir(int n)
        {
            if (no == null || adet != n) { no = AgArac.YeniNo(); adet = n; }
            JsonDeger d = default;
            for (int i = 0; ; i++)
            {
                try { d = await ag.Istek(Ileti.Yeni("sa").Ek("is", "cevir").Ek("n", n).Ek("no", no)); break; }
                catch (AgHata h)
                {
                    if (!h.Belirsiz) { if (h.Kod != "hiz") no = null; throw; }
                    if (i >= 3) throw new AgHata(AgHata.Yok, "Bağlantı koptu. Yeniden bastığında aynı çevirme sürer, ikinci kez UC alınmaz.");
                    await ag.Bekle(1200);
                }
            }
            no = null;
            cuzdan.Al(d);
            Degisti?.Invoke();
            return d["S"].Liste(x => new SansSonucu { Esya = x["k"].Metin(null), Uc = x["uc"].Tam(), Sinif = x["sn"].Tam(), Iade = x["iade"].Tam() });
        }

        internal void Cikis() { no = null; }
    }
}
