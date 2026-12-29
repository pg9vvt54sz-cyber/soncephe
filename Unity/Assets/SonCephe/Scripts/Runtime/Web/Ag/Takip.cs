using System;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Bekleme alanında, uçakta ve havada takım arkadaşını takip (web/takip.js). Kimin kimi takip ettiğine sunucu karar verir;
    /// burada istek yollanır ve havada öndekinin yanına uçulacak hız hesaplanır.
    /// </summary>
    public sealed class Takip
    {
        readonly Mac mac;
        readonly AgBaglanti ag;
        double kop, gelenMs;
        /// <summary>Takip ettiğim kişi; yoksa -1.</summary>
        public int Lider { get; private set; } = -1;
        /// <summary>Beni takip edenler.</summary>
        public int[] Izleyenler { get; private set; } = Array.Empty<int>();
        /// <summary>Takip liderliğini devretmeyi önerdiğim kişi; yoksa boş.</summary>
        public string DevirBekleyen { get; private set; } = "";
        TakipDevri? gelen;
        /// <summary>Bana gelen, süresi dolmamış devir önerisi.</summary>
        public TakipDevri? GelenDevir => gelen.HasValue && AgSaat.Ms - gelenMs <= gelen.Value.Sn * 1000 ? gelen : null;
        public event Action Degisti;

        internal Takip(Mac mac, AgBaglanti ag) { this.mac = mac; this.ag = ag; }

        internal void Sifirla() { Lider = -1; Izleyenler = Array.Empty<int>(); DevirBekleyen = ""; gelen = null; kop = 0; }

        internal void Gelen()
        {
            int e = Lider;
            Lider = mac.BenUye != null ? mac.BenUye.Takip : -1;
            int n = 0;
            foreach (var u in mac.Uyeler) if (u.Takip == mac.Ben) n++;
            bool degisti = e != Lider || n != Izleyenler.Length;
            if (n != Izleyenler.Length) Izleyenler = new int[n];
            n = 0;
            foreach (var u in mac.Uyeler) if (u.Takip == mac.Ben) { degisti |= Izleyenler[n] != u.No; Izleyenler[n++] = u.No; }
            if (degisti) Degisti?.Invoke();
        }
        internal void Istek(TakipDevri d) { if (d.Durum.Length > 0) gelen = null; else { if (d.Sn <= 0) d.Sn = 15; gelen = d; gelenMs = AgSaat.Ms; } Degisti?.Invoke(); }
        internal void Sonuc(TakipDevri d) { DevirBekleyen = d.Durum == "bekle" ? d.Gid : ""; Degisti?.Invoke(); }

        static Ileti M(string k) => Ileti.Yeni("m").Ek("k", k);
        public void Et(int kisi) => ag.Gonder(M("tkp").Ek("i", kisi));
        public void Birak() { if (Lider < 0) return; Lider = -1; ag.Gonder(M("tkp").Ek("i", -1)); Degisti?.Invoke(); }
        /// <summary>Takip liderliğini devretmeyi önerir; -1 öneriyi geri alır.</summary>
        public void DevretOner(int kisi) => ag.Gonder(M("dvr").Ek("i", kisi));
        public void DevirYanitla(bool kabul)
        {
            if (!gelen.HasValue) return;
            ag.Gonder(M("dvrC").Ek("g", gelen.Value.Gid).Ek("ok", kabul ? 1 : 0));
            gelen = null;
            Degisti?.Invoke();
        }

        /// <summary>Uçaktaki takipçi, lideri atladıysa hemen atlar.</summary>
        public bool AtlamaZamani()
        {
            var d = Lider >= 0 ? mac.AnlikKisi(Lider) : null;
            return d != null && d.Yer >= MacYeri.Hava && AgSaat.Ms - d.SonPaket < 2500;
        }

        public struct Ucus
        {
            /// <summary>Yatay hız (m/sn; y = 0) ve liderin yüksekliğine olan fark (m).</summary>
            public Vector3 Hiz; public float YukseklikFarki;
            /// <summary>Liderin baktığı yön ve eğim (derece).</summary>
            public float Yon, Egim;
            /// <summary>Lider paraşütünü açtı: ben de açmalıyım.</summary>
            public bool ParasutAc;
        }

        /// <summary>Havadayken her kare: liderin yanına uçuş. false: serbest uçuş sürer. Lider inince ya da 1,5 sn görülmeyince takip kendiliğinden bırakılır.</summary>
        /// <param name="indi">Lider yere indi: inişi oyuncu yönlendirir.</param>
        public bool UcusAl(Vector3 yerim, float dt, out Ucus u, out bool indi)
        {
            u = default; indi = false;
            if (Lider < 0 || !mac.Acik) return false;
            var d = mac.AnlikKisi(Lider);
            var o = mac.Uye(Lider);
            if (o == null || o.DurumVar && !o.Sag || d == null || AgSaat.Ms - d.SonPaket > 2500)
            {
                if ((kop += dt) > 1.5) { kop = 0; Birak(); }
                return false;
            }
            kop = 0;
            if (d.Yer == MacYeri.Yer) { indi = true; Birak(); return false; }
            if (d.Yer != MacYeri.Hava) return false;
            // Hesap web ekseninde: takım numarası herkese ayrı bir yan verir
            var w = WebKoordinat.Nokta(d.Konum); var p = WebKoordinat.Nokta(yerim);
            int n = mac.Baslangic.TakimNo;
            double a = n * 2.1, dx = w.x + Math.Sin(a) * 5 - p.x, dz = w.z + Math.Cos(a) * 5 - p.z, L = Math.Sqrt(dx * dx + dz * dz);
            if (L == 0) L = 1;
            double h = Math.Min(33, L * 1.1 + 1);
            u = new Ucus { Hiz = MacCevir.Yer(dx / L * h, 0, dz / L * h), YukseklikFarki = w.y + (n % 2 != 0 ? 1.5f : -1.5f) - p.y, Yon = d.Yon, Egim = d.Egim, ParasutAc = d.Parasut };
            return true;
        }
    }
}
