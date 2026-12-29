using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum RpDurumu { Yok, Bekliyor, Acik, Bitti }

    public sealed class RpGorev
    {
        public string Anahtar, Ad, Aciklama;
        public double Deger, Hedef;
        public int Puan;
        /// <summary>0 sürüyor, 1 bitti (puanı alınabilir), 2 alındı.</summary>
        public int Durum;
        /// <summary>Değer saniyedir, süre olarak gösterilir.</summary>
        public bool Sure;
        internal static RpGorev Coz(JsonDeger x) => new RpGorev { Anahtar = x[0].Metin(), Ad = x[1].Metin(), Aciklama = x[2].Metin(), Deger = x[3].Sayi(), Hedef = x[4].Sayi(), Puan = x[5].Tam(), Durum = x[6].Tam(), Sure = x[7].Evet };
    }

    public sealed class RpHafta { public bool Acik; public double AcilisZamani; public RpGorev[] Gorevler = Array.Empty<RpGorev>(); }

    public sealed class RpOdulu
    {
        public string[] Anahtarlar;
        public string Tur, Ad;
        /// <summary>1 sıradan … 5 Kraliçe.</summary>
        public int Nadirlik, Uc;
        public bool AnaOdul;
        internal static RpOdulu Coz(JsonDeger o) => o.Tur != JsonTur.Nesne ? null : new RpOdulu { Anahtarlar = o["k"].Metinler(), Tur = o["t"].Metin(), Ad = o["ad"].Metin(), Nadirlik = o["n"].Tam(1), Uc = o["uc"].Tam(), AnaOdul = o["ana"].Evet };
    }

    /// <summary>Sezon sonu bildirimi: biten sezonda kendiliğinden verilen ödüller.</summary>
    public sealed class RpSezonSonu { public int No, Seviye; public string Ad; public (bool premium, int seviye)[] Oduller; }
    public sealed class RpGecmisSezon { public int No, Seviye, Puan; public string Ad; public bool Premium; }

    /// <summary>
    /// Royale Pass (web/rpui.js, sunucu/rp.js, Belgeler/RP_SUNUCU.md). Seviye, puan, görev, ödül ve UC yalnız sunucuda hesaplanır.
    /// Satın almalarda işlem numarası yanıt kesinleşene kadar saklanır: bağlantı koparsa aynı numarayla yinelenir, ikinci kez UC çekilmez.
    /// </summary>
    public sealed class Rp
    {
        readonly AgBaglanti ag;
        readonly Cuzdan cuzdan;
        string satinNo, seviyeNo;
        int seviyeAdet;

        public RpDurumu Durum { get; private set; }
        public int SezonNo { get; private set; }
        public string SezonAdi { get; private set; } = "";
        public string SetAdi { get; private set; } = "";
        public double Baslangic { get; private set; }
        public double Bitis { get; private set; }
        public int GunSayisi { get; private set; }
        public int Gun { get; private set; }
        public double GunBitis { get; private set; }
        public int Fiyat { get; private set; }
        public int EnSeviye { get; private set; }
        public int SeviyePuani { get; private set; }
        public int SeviyeFiyati { get; private set; }
        public int Seviye { get; private set; }
        public int Puan { get; private set; }
        public bool Premium { get; private set; }
        public int UcIleAlinan { get; private set; }
        /// <summary>Lobideki kırmızı işaret: alınabilir ödül ve görev sayısı ('welcome' bilgisi, tam özet gelince yeniden sayılır).</summary>
        public int Bekleyen { get; private set; }
        public HashSet<int> AlinanUcretsiz { get; private set; } = new HashSet<int>();
        public HashSet<int> AlinanPremium { get; private set; } = new HashSet<int>();
        public RpGorev[] Gunluk { get; private set; } = Array.Empty<RpGorev>();
        public RpHafta[] Haftalik { get; private set; } = Array.Empty<RpHafta>();
        public RpGorev[] SezonGorevleri { get; private set; } = Array.Empty<RpGorev>();
        /// <summary>Seviye → ödül; o seviyede yoksa null. Dizinin 0. öğesi boştur.</summary>
        public RpOdulu[] UcretsizOduller { get; private set; } = Array.Empty<RpOdulu>();
        public RpOdulu[] PremiumOduller { get; private set; } = Array.Empty<RpOdulu>();
        public RpSezonSonu SezonSonu { get; private set; }
        public RpGecmisSezon[] Gecmis { get; private set; } = Array.Empty<RpGecmisSezon>();
        public bool OzetVar { get; private set; }

        public event Action Degisti;
        /// <summary>Sezonun bitmesine az kaldı (kalan gün, alınmamış ödül sayısı).</summary>
        public event Action<int, int> AzKaldi;
        public event Action SezonBitti;

        internal Rp(AgBaglanti ag, Cuzdan c)
        {
            this.ag = ag; cuzdan = c;
            ag.Dinle("rp", m =>
            {
                if (m["k"].Esit("kalan")) { AzKaldi?.Invoke(m["g"].Tam(), m["n"].Tam()); return; }
                if (m["k"].Esit("bitti")) SezonBitti?.Invoke();
                if (OzetVar || m["k"].Esit("bitti")) Yenile().Unut(ag.Gunluk);
            });
        }
        static Ileti I(string s) => Ileti.Yeni("rp").Ek("is", s);

        public bool OdulAlinabilir(bool premium, int sv)
        {
            var t = premium ? PremiumOduller : UcretsizOduller;
            return Durum == RpDurumu.Acik && sv >= 1 && sv <= Seviye && sv < t.Length && t[sv] != null && (!premium || Premium) && !(premium ? AlinanPremium : AlinanUcretsiz).Contains(sv);
        }

        /// <summary>Bir sonraki seviye için bu seviyede toplanan puan.</summary>
        public int SeviyeIciPuan => SeviyePuani > 0 && Seviye < EnSeviye ? Puan - Seviye * SeviyePuani : 0;

        public Task Yenile() => Iste(I("al").Ek("tb", 1));

        async Task<JsonDeger> Iste(Ileti i)
        {
            var d = await ag.Istek(i);
            Uygula(d);
            return d["s"];
        }

        /// <summary>RP'yi açar (660 UC). Belirsiz hatada (<see cref="AgHata.Belirsiz"/>) yeniden çağrılınca aynı işlem sürer.</summary>
        public async Task PremiumAc()
        {
            if (satinNo == null) satinNo = AgArac.YeniNo();
            try { await Iste(I("satin").Ek("no", satinNo)); satinNo = null; }
            catch (AgHata h) { if (!h.Belirsiz) satinNo = null; throw; }
        }

        /// <summary>UC ile seviye alır (seviye başına 50 UC). Belirsiz hatadan sonra aynı adetle çağrılırsa ikinci kez UC çekilmez.</summary>
        /// <returns>Yeni seviye.</returns>
        public async Task<int> SeviyeAl(int adet)
        {
            if (seviyeNo == null || seviyeAdet != adet) { seviyeNo = AgArac.YeniNo(); seviyeAdet = adet; }
            try { var s = await Iste(I("seviye").Ek("n", adet).Ek("no", seviyeNo)); seviyeNo = null; return s["sv"].Tam(Seviye); }
            catch (AgHata h) { if (!h.Belirsiz) seviyeNo = null; throw; }
        }
        /// <summary>Sonucu bilinmeyen seviye alımının adedi; yoksa 0. Bağlanınca önce bu yinelenir.</summary>
        public int BelirsizSeviye => seviyeNo != null ? seviyeAdet : 0;
        public bool BelirsizSatin => satinNo != null;

        /// <returns>Kazanılan puan.</returns>
        public async Task<int> GorevAl(string anahtar) => (await Iste(I("gorev").Ek("k", anahtar)))["rp"].Tam();
        public Task<int> GorevlerinHepsiniAl() => GorevAl("*");
        public async Task<(bool premium, int seviye)[]> OdulAl(bool premium, int seviye) => Oduller(await Iste(I("odul").Ek("s", premium ? "p" : "u").Ek("sv", seviye)));
        public async Task<(bool premium, int seviye)[]> OdullerinHepsiniAl() => Oduller(await Iste(I("odul").Ek("s", "*")));
        public async Task SezonSonuGordum() { await Iste(I("gordum")); }

        static (bool, int)[] Oduller(JsonDeger s) => s["L"].Liste(x => (x[0].Esit("p"), x[1].Tam()));

        static RpDurumu DurumCoz(JsonDeger d) => d.Esit("acik") ? RpDurumu.Acik : d.Esit("bekliyor") ? RpDurumu.Bekliyor : d.Esit("bitti") ? RpDurumu.Bitti : RpDurumu.Yok;

        /// <summary>'welcome'.acct.rp kısa özeti.</summary>
        internal void Kisa(JsonDeger r)
        {
            if (!r.Var) return;
            Temel(r);
            Bekleyen = r["b"].Tam();
            Degisti?.Invoke();
        }

        void Temel(JsonDeger r)
        {
            Durum = DurumCoz(r["d"]);
            SezonNo = r["no"].Tam(); SezonAdi = r["ad"].Metin(); Baslangic = r["bas"].Sayi(); Bitis = r["bit"].Sayi();
            Seviye = r["sv"].Tam(); Puan = r["p"].Tam(); Premium = r["pr"].Evet;
        }

        void Uygula(JsonDeger r)
        {
            cuzdan.Al(r);
            Temel(r);
            SetAdi = r["set"].Metin(); GunSayisi = r["gun"].Tam(); Fiyat = r["fiyat"].Tam(); EnSeviye = r["enSv"].Tam(); SeviyePuani = r["svRp"].Tam(); SeviyeFiyati = r["svUc"].Tam();
            UcIleAlinan = r["sa"].Tam(); Gun = r["gs1"].Tam(); GunBitis = r["gunBit"].Sayi();
            AlinanUcretsiz = new HashSet<int>(r["au"].Tamlar()); AlinanPremium = new HashSet<int>(r["ap"].Tamlar());
            Gunluk = r["gunluk"].Liste(RpGorev.Coz);
            Haftalik = r["haftalik"].Liste(h => new RpHafta { Acik = h["a"].Evet, AcilisZamani = h["t"].Sayi(), Gorevler = h["L"].Liste(RpGorev.Coz) });
            SezonGorevleri = r["sezon"].Liste(RpGorev.Coz);
            if (r["odul"].Var) { UcretsizOduller = r["odul"]["U"].Liste(RpOdulu.Coz); PremiumOduller = r["odul"]["P"].Liste(RpOdulu.Coz); }
            Gecmis = r["gs"].Liste(x => new RpGecmisSezon { No = x["no"].Tam(), Ad = x["ad"].Metin(), Seviye = x["sv"].Tam(), Puan = x["p"].Tam(), Premium = x["pr"].Evet });
            var son = r["son"];
            SezonSonu = son.Var ? new RpSezonSonu { No = son["no"].Tam(), Ad = son["ad"].Metin(), Seviye = son["sv"].Tam(), Oduller = Oduller(son) } : null;
            Bekleyen = 0;
            for (int i = 1; i <= Seviye; i++) { if (OdulAlinabilir(false, i)) Bekleyen++; if (OdulAlinabilir(true, i)) Bekleyen++; }
            foreach (var g in Gunluk) if (g.Durum == 1) Bekleyen++;
            foreach (var h in Haftalik) foreach (var g in h.Gorevler) if (g.Durum == 1) Bekleyen++;
            foreach (var g in SezonGorevleri) if (g.Durum == 1) Bekleyen++;
            OzetVar = true;
            Degisti?.Invoke();
        }

        internal void Cikis() { OzetVar = false; Durum = RpDurumu.Yok; satinNo = seviyeNo = null; Bekleyen = 0; SezonSonu = null; }
    }
}
