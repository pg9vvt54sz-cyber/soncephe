using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Maç izleme (web/izle121.js, web/mac.js, sunucu/izle.js, sunucu/izle63.js): ölünce takım arkadaşı, takım elenince öldüren takım, lobiden arkadaşın maçı.
    /// Kimin izlenebileceğine sunucu karar verir.
    /// </summary>
    public sealed class Izleme
    {
        readonly Mac mac;
        readonly Eslesme eslesme;
        readonly List<int> adaylar = new List<int>();

        /// <summary>İzlenen kişi; yoksa -1.</summary>
        public int Kisi { get; private set; } = -1;
        public event Action<int> Degisti;

        internal Izleme(Mac mac, Eslesme e)
        {
            this.mac = mac; eslesme = e;
            mac.Basladi += b => Yaz(-1);
            mac.Oldu += o => { if (o.Kisi == Kisi) Sonraki(); };
            mac.TakimDurumu += () => { if (Kisi >= 0 && !Uygun(Kisi)) Sonraki(); };
            mac.IzlemeDegisti += t => { if (!Uygun(Kisi)) Sonraki(); };
            mac.IzlemeSonu += () => Yaz(-1);
            mac.Kapandi += n => Yaz(-1);
        }

        /// <summary>Arkadaşımın maçını lobiden izlerim.</summary>
        public Task<MacBaslangic> ArkadasIzle(string gid) => eslesme.Izle(gid);

        /// <summary>Şu an izlenebilenler: önce yaşayan takım arkadaşları, takım bittiyse izlenen takım.</summary>
        public IReadOnlyList<int> Adaylar()
        {
            adaylar.Clear();
            if (!mac.Acik) return adaylar;
            if (mac.Izlenen != null) { foreach (var u in mac.Izlenen.Uyeler) if (u.Sag) adaylar.Add(u.Kisi); return adaylar; }
            foreach (var u in mac.Uyeler) if (!u.DurumVar ? AnlikSag(u.No) : u.Sag) adaylar.Add(u.No);
            return adaylar;
        }
        bool AnlikSag(int i) { var d = mac.AnlikKisi(i); return d != null && d.Sag; }
        bool Uygun(int i) { var l = Adaylar(); foreach (int k in l) if (k == i) return true; return false; }

        /// <summary>İzlemeyi başlatır ya da sıradaki kişiye geçer.</summary>
        /// <returns>false: izlenecek kimse yok.</returns>
        public bool Sonraki(int yon = 1)
        {
            var l = Adaylar();
            if (l.Count == 0) { Yaz(-1); return false; }
            int k = -1;
            for (int n = 0; n < l.Count; n++) if (l[n] == Kisi) k = n;
            Yaz(l[k < 0 ? 0 : ((k + yon) % l.Count + l.Count) % l.Count]);
            return true;
        }
        public bool Izle(int kisi) { if (!Uygun(kisi)) return false; Yaz(kisi); return true; }
        public void Birak() => Yaz(-1);

        void Yaz(int k)
        {
            if (k == Kisi) return;
            Kisi = k;
            mac.IzleyiciYaz(k);
            Degisti?.Invoke(k);
        }
    }
}
