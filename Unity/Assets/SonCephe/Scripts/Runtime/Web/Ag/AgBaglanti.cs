using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    public enum BaglantiDurumu { Kapali, Baglaniyor, Bagli, Bekliyor }

    /// <summary>Bağlantının kendiliğinden yeniden kurulmayacağı sonlar.</summary>
    public enum BaglantiSonu
    {
        /// <summary>Oturum geçersiz: giriş ekranı açılır.</summary>
        Oturum,
        /// <summary>Hesap başka cihazda açıldı.</summary>
        BaskaCihaz,
        /// <summary>Uygulama sürümü eski.</summary>
        EskiSurum
    }

    /// <summary>
    /// Oyun sunucusuyla tek WebSocket hattı: bağlanma, artan beklemeyle yeniden bağlanma, ping ve gecikme, sunucu saati, istek/yanıt eşleme.
    /// Karşılığı web/net-vps.js. Bütün olaylar <see cref="Guncelle"/> çağrılan iş parçacığında doğar.
    /// </summary>
    public sealed class AgBaglanti : IDisposable
    {
        public const int ProtokolSurumu = 9; // sunucu/server.js hello
        const double OluMs = 16000, UykuPayi = 6000, OnPayi = 5000, IstekMs = 10000, IlkBaglantiMs = 26000;

        struct Bekleyen { public TaskCompletionSource<JsonDeger> S; public double Son; }

        readonly ConcurrentQueue<AgGelen> gelen = new ConcurrentQueue<AgGelen>();
        readonly Dictionary<int, Bekleyen> istekler = new Dictionary<int, Bekleyen>();
        readonly Dictionary<string, Action<JsonDeger>> dinleyen = new Dictionary<string, Action<JsonDeger>>();
        readonly List<int> dolan = new List<int>();
        readonly Random rnd = new Random();
        readonly double[] olcum = new double[3];
        int olcumN, istekNo, kurN;
        bool bitti = true, aciliyor, kapatildi;
        AgHat hat;
        double backoff = 400, bekleMs = double.MaxValue, kurMs = double.MaxValue, sonGel, sonTik, pingMs, enAz = -1, ilkMs;
        TaskCompletionSource<bool> ilk;

        public string Adres { get; private set; }
        public BaglantiDurumu Durum { get; private set; } = BaglantiDurumu.Kapali;
        public bool Bagli => Durum == BaglantiDurumu.Bagli;
        /// <summary>Gidiş-dönüş süresi: son üç ölçümün ortancası; ölçüm yoksa -1. Hat takıldıysa yanıtı gelmeyen ölçümün şimdiye kadar beklediği süre: gösterge takılmayı o an gösterir.</summary>
        public int PingMs { get { if (pingOrta < 0 || yolda < 0) return pingOrta; double b = AgSaat.Ms - yolda; return b > pingOrta + 250 ? (int)Math.Min(9999, b) / 50 * 50 : pingOrta; } }
        int pingOrta = -1;
        /// <summary>Yanıtı beklenen en eski ölçümün anı; yoksa -1.</summary>
        double yolda = -1;
        /// <summary>Sunucu saati - cihaz saati (ms).</summary>
        public double SaatFarki { get; private set; }
        public bool SaatVar => enAz >= 0;
        public double SunucuSaati => AgSaat.Simdi + SaatFarki;
        /// <summary>Gönderilmeyi bekleyen bayt.</summary>
        public int BekleyenBayt => hat == null ? 0 : hat.Bekleyen;
        public string SonKapanis { get; private set; } = "";
        public long GelenPaket { get; private set; }
        /// <summary>Hattın en son takılıp açıldığı an (<see cref="AgSaat.Ms"/>): önceki paketten en az 0,9 sn sonra gelen ilk paket.</summary>
        public double SonTakilma { get; private set; } = -1e9;
        void Geldi(double ms) { if (Bagli && ms - sonGelen > 900) SonTakilma = ms; sonGelen = sonGel = ms; }
        double sonGelen;

        /// <summary>Geçerli erişim anahtarını verir, gerekirse yeniler. 401 hatası oturumun bittiğini söyler.</summary>
        public Func<Task<string>> ErisimAnahtari;
        /// <summary>Sunucu anahtarı kabul etmedi ('oturum_yok'): sıradaki bağlantıdan önce yenilenmeli.</summary>
        public Action AnahtarGecersiz;
        /// <summary>'hello' iletisine eklenecek karakter ve kuşam (yoksa null).</summary>
        public Func<object> Kisi;
        public Action<string> Gunluk;

        public event Action<JsonDeger> Hosgeldin;
        public event Action<bool> BaglantiDegisti;
        public event Action<BaglantiSonu, string> Bitti;
        /// <summary>İkili paket: dizi, uzunluk, varış anı. Dizi yalnız çağrı süresince geçerlidir.</summary>
        public event Action<byte[], int, double> Ikili;
        /// <summary>Hiçbir modülün dinlemediği ileti türü.</summary>
        public event Action<string, JsonDeger> Bilinmeyen;

        /// <summary>Sunucunun kendiliğinden yolladığı ileti türünü dinler (t alanı).</summary>
        public void Dinle(string tur, Action<JsonDeger> f)
        {
            dinleyen.TryGetValue(tur, out var e);
            dinleyen[tur] = e + f;
        }

        /// <summary>Hattı açar; ilk bağlantı kurulunca biter. 26 saniyede kurulamazsa hata verir ama arkada denemeyi sürdürür.</summary>
        public Task Baglan(string adres)
        {
            if (kapatildi) throw new ObjectDisposedException(nameof(AgBaglanti));
            Adres = adres;
            bitti = false;
            if (Bagli) return Task.CompletedTask;
            if (ilk != null) IlkBitir(new AgHata(AgHata.Yok, "Bağlantı yeniden başlatıldı"));
            ilk = new TaskCompletionSource<bool>();
            ilkMs = AgSaat.Ms + IlkBaglantiMs;
            var t = ilk.Task;
            Hemen();
            return t;
        }

        /// <summary>Hattı bırakır ve yeniden bağlanmaz (çıkış).</summary>
        public void Kapat()
        {
            bitti = true;
            bekleMs = double.MaxValue;
            Kop("kapatıldı");
            Durum = BaglantiDurumu.Kapali;
        }

        public void Dispose() { Kapat(); kapatildi = true; }

        /// <summary>Beklemeden yeniden bağlanmayı dener (uygulama öne geldi, internet geri geldi).</summary>
        public void Hemen()
        {
            if (bitti || hat != null || aciliyor) return;
            backoff = 400;
            bekleMs = 0;
            Durum = BaglantiDurumu.Bekliyor;
        }

        /// <summary>Uygulama öne geldi: ölü hat için 5 saniye tanınır, bağlı değilse hemen denenir (net-vps.js visibilitychange).</summary>
        public void OneGeldi()
        {
            double sm = AgSaat.Ms;
            sonTik = sm;
            sonGel = Math.Max(sonGel, sm - OluMs + OnPayi);
            if (Bagli) Pingle(sm); else Hemen();
        }

        // ---------------------------------------------------------------- her kare
        public void Guncelle()
        {
            double sm = AgSaat.Ms;
            int en = gelen.Count; // bu karede gelenler; işlerken eklenenler sonraki kareye kalır
            while (en-- > 0 && gelen.TryDequeue(out var g)) Isle(ref g);
            if (hat != null && !Bagli && sm > kurMs) Kop("bağlantı kurulamadı");
            if (sm - sonTik >= 1000)
            {
                if (sonTik > 0 && sm - sonTik > 2500) sonGel = Math.Max(sonGel, sm - OluMs + UykuPayi); // telefon uykudan döndü
                sonTik = sm;
                if (Bagli && sm - sonGel > OluMs) Kop("sunucudan yanıt yok");
            }
            if (Bagli && sm - pingMs >= 1000) Pingle(sm);
            if (istekler.Count > 0)
            {
                foreach (var k in istekler) if (sm > k.Value.Son) dolan.Add(k.Key);
                foreach (int k in dolan) if (istekler.Remove(k, out var b)) b.S.TrySetException(new AgHata(AgHata.Yok, "zaman aşımı"));
                dolan.Clear();
            }
            for (int i = 0; i < uyuyan.Count;)
            {
                if (sm < uyuyan[i].ms) { i++; continue; }
                var s = uyuyan[i].s;
                uyuyan.RemoveAt(i);
                s.TrySetResult(true);
            }
            if (!bitti && hat == null && !aciliyor && sm >= bekleMs) { bekleMs = double.MaxValue; Ac(); }
            if (ilk != null && sm > ilkMs) IlkBitir(new AgHata(AgHata.Yok, "Oyun sunucusuna bağlanılamadı"));
        }

        /// <summary>İşi ana iş parçacığının sıradaki <see cref="Guncelle"/> çağrısında çalıştırır; her iş parçacığından çağrılabilir.</summary>
        public void AnadaYap(Action a) => gelen.Enqueue(new AgGelen { T = AgGelen.Tur.Is, Yap = a });

        /// <summary>Ana iş parçacığında süren bekleme (Task.Delay başka iş parçacığında uyanır).</summary>
        public Task Bekle(double ms)
        {
            var s = new TaskCompletionSource<bool>();
            uyuyan.Add((AgSaat.Ms + ms, s));
            return s.Task;
        }
        readonly List<(double ms, TaskCompletionSource<bool> s)> uyuyan = new List<(double, TaskCompletionSource<bool>)>();

        async void Ac()
        {
            aciliyor = true;
            Durum = BaglantiDurumu.Baglaniyor;
            string et = null;
            try { et = await ErisimAnahtari(); }
            catch (Exception e)
            {
                aciliyor = false;
                if (bitti) return;
                if (e is AgHata h && (h.Durum == 401 || h.Durum == 403)) { Son(BaglantiSonu.Oturum, h.Message, h); return; }
                Gunluk?.Invoke("ağ: anahtar yenilenemedi: " + e.Message);
                Yeniden();
                return;
            }
            aciliyor = false;
            if (bitti || hat != null) return;
            anahtar = et;
            kurN++;
            kurMs = AgSaat.Ms + Math.Min(6000 + 3000 * (kurN - 1), 15000);
            try { hat = new AgHat(Adres, gelen); }
            catch (Exception e) { Gunluk?.Invoke("ağ: " + e.Message); hat = null; Yeniden(); }
        }
        string anahtar;

        void Isle(ref AgGelen g)
        {
            if (g.T == AgGelen.Tur.Is)
            {
                try { g.Yap(); } catch (Exception e) { Gunluk?.Invoke("ağ işi: " + e); }
                return;
            }
            bool bu = g.Hat == hat;
            switch (g.T)
            {
                case AgGelen.Tur.Acildi:
                    if (!bu) return;
                    sonGel = g.Ms;
                    var h = Ileti.Yeni("hello").Ek("et", anahtar).Ek("v", ProtokolSurumu);
                    var kisi = Kisi?.Invoke();
                    if (kisi != null) h.Nesne("kisi", kisi);
                    Yolla(h);
                    return;
                case AgGelen.Tur.Kapandi:
                    if (bu) Kop(g.Neden);
                    return;
                case AgGelen.Tur.Ikili:
                    if (bu)
                    {
                        Geldi(g.Ms);
                        GelenPaket++;
                        try { Ikili?.Invoke(g.Bayt, g.Uz, g.Ms); } catch (Exception e) { Gunluk?.Invoke("ikili paket: " + e); }
                    }
                    ArrayPool<byte>.Shared.Return(g.Bayt);
                    return;
                case AgGelen.Tur.Yazi:
                    bool sakla = false;
                    if (bu)
                    {
                        Geldi(g.Ms);
                        GelenPaket++;
                        try { sakla = Yazi(g.Belge.Kok, g.Ms); } catch (Exception e) { Gunluk?.Invoke("ileti: " + e); }
                    }
                    if (!sakla) g.Belge.Birak();
                    return;
            }
        }

        /// <returns>true: belge yanıtı bekleyene verildi, havuza dönmez.</returns>
        bool Yazi(JsonDeger m, double ms)
        {
            var t = m["t"];
            if (t.Esit("ack"))
            {
                if (!istekler.Remove(m["id"].Tam(), out var b)) return false;
                if (m["ok"].Evet) { b.S.TrySetResult(m["data"]); return true; }
                b.S.TrySetException(new AgHata(m["code"].Metin("invalid_argument"), m["msg"].Metin()));
                return false;
            }
            if (t.Esit("pong")) { double c = m["c"].Sayi(); yolda = c < pingMs - .5 ? Math.Min(pingMs, c + 1000) : -1; MsYaz(ms - c, m["s"]); return false; }
            if (t.Esit("welcome"))
            {
                Durum = BaglantiDurumu.Bagli;
                kurN = 0; olcumN = 0; pingOrta = -1; yolda = -1; backoff = 400; kurMs = double.MaxValue;
                if (!SaatVar && m["s"].SayiMi) SaatFarki = Math.Round(m["s"].Sayi() - AgSaat.Simdi);
                Pingle(ms);
                Hosgeldin?.Invoke(m);
                BaglantiDegisti?.Invoke(true);
                IlkBitir(null);
                return false;
            }
            if (t.Esit("oturum_yok")) { AnahtarGecersiz?.Invoke(); return false; } // sunucu hattı kapatır; sıradaki denemede anahtar yenilenir
            if (t.Esit("baska")) { Son(BaglantiSonu.BaskaCihaz, "Hesabın başka bir cihazda açıldı"); return false; }
            if (t.Esit("eski_surum")) { Son(BaglantiSonu.EskiSurum, "Oyunun yeni sürümü var"); return false; }
            // gemi kulesi iletilerinde (gmN, gmM, gmA) "t" kule numarasıdır ve sunucunun sarmalındaki t:'m' alanının yerine geçer: maç iletisi sayılır
            var ad = t.SayiMi && m["k"].Var ? "m" : t.Metin();
            saklanacak = false;
            if (dinleyen.TryGetValue(ad, out var f)) f(m);
            else Bilinmeyen?.Invoke(ad, m);
            return saklanacak;
        }

        bool saklanacak;
        /// <summary>İşlenmekte olan iletinin belgesi havuza dönmez: dinleyen onu sonraya saklıyor.</summary>
        internal void BelgeyiSakla() => saklanacak = true;

        void Son(BaglantiSonu s, string mesaj, AgHata h = null)
        {
            bitti = true;
            bekleMs = double.MaxValue;
            Kop(mesaj);
            Durum = BaglantiDurumu.Kapali;
            IlkBitir(h ?? new AgHata(s == BaglantiSonu.BaskaCihaz ? "baska" : s == BaglantiSonu.EskiSurum ? "surum" : "oturum", mesaj));
            Bitti?.Invoke(s, mesaj);
        }

        void IlkBitir(AgHata h)
        {
            var i = ilk;
            ilk = null;
            if (i == null) return;
            if (h == null) i.TrySetResult(true); else i.TrySetException(h);
        }

        void Kop(string neden)
        {
            bool idi = Bagli;
            var e = hat;
            hat = null;
            kurMs = double.MaxValue;
            SonKapanis = neden;
            pingOrta = -1; yolda = -1;
            if (e != null) { e.Kapat(); Gunluk?.Invoke("ağ: hat kapandı: " + neden); }
            if (!bitti) Durum = BaglantiDurumu.Bekliyor; else Durum = BaglantiDurumu.Kapali;
            if (istekler.Count > 0)
            {
                var l = new List<Bekleyen>(istekler.Values);
                istekler.Clear();
                foreach (var b in l) b.S.TrySetException(new AgHata(AgHata.Yok, "bağlantı koptu"));
            }
            if (idi) BaglantiDegisti?.Invoke(false);
            if (e != null) Yeniden();
        }

        void Yeniden()
        {
            if (bitti) return;
            Durum = BaglantiDurumu.Bekliyor;
            bekleMs = AgSaat.Ms + backoff * (0.8 + rnd.NextDouble() * 0.4); // herkes aynı anda yüklenmesin
            backoff = Math.Min(backoff * 1.7, 6000);
        }

        // ---------------------------------------------------------------- gecikme ve saat
        void Pingle(double sm)
        {
            pingMs = sm;
            if (yolda < 0) yolda = sm;
            Yolla(Ileti.Yeni("ping").Ek("c", sm));
        }

        void MsYaz(double g, JsonDeger s)
        {
            if (!(g >= 0 && g < 60000)) return;
            if (olcumN < 3) olcum[olcumN++] = g; else { olcum[0] = olcum[1]; olcum[1] = olcum[2]; olcum[2] = g; }
            double a = olcum[0], b = olcumN > 1 ? olcum[1] : a, c = olcumN > 2 ? olcum[2] : Math.Max(a, b);
            pingOrta = (int)Math.Round(olcumN < 3 ? Math.Max(a, b) : Math.Max(Math.Min(a, b), Math.Min(Math.Max(a, b), c)));
            if (!s.SayiMi || enAz >= 0 && !(g < enAz + 5)) return;
            enAz = enAz < 0 ? g : Math.Min(enAz, g);
            // Yanıt kuyrukta beklemiş olabilir: varış anına (sonGel) göre düzeltilir
            SaatFarki = Math.Round(s.Sayi() + g / 2 - (AgSaat.Simdi - (AgSaat.Ms - sonGel)));
        }

        // ---------------------------------------------------------------- gönderme
        void Yolla(Ileti i)
        {
            var b = i.Bitir(out int n);
            if (hat == null) { ArrayPool<byte>.Shared.Return(b); return; }
            hat.Gonder(b, n, false);
        }

        /// <summary>Yanıtı olmayan ileti. Bağlı değilken sessizce atılır.</summary>
        public bool Gonder(Ileti i)
        {
            if (!Bagli) { ArrayPool<byte>.Shared.Return(i.Bitir(out _)); return false; }
            Yolla(i);
            return true;
        }

        /// <summary>
        /// İstek yollar, sunucunun 'ack' verisini döndürür. Yanıt 10 saniyede gelmezse ya da hat koparsa <see cref="AgHata.Belirsiz"/> hata verir.
        /// </summary>
        public Task<JsonDeger> Istek(Ileti i)
        {
            if (!Bagli)
            {
                ArrayPool<byte>.Shared.Return(i.Bitir(out _));
                return Task.FromException<JsonDeger>(new AgHata(AgHata.Yok, "bağlantı yok"));
            }
            int no = ++istekNo;
            var s = new TaskCompletionSource<JsonDeger>();
            istekler[no] = new Bekleyen { S = s, Son = AgSaat.Ms + IstekMs };
            Yolla(i.Ek("id", no));
            return s.Task;
        }

        /// <summary>İkili paket. Hat doluysa (enCok bayt) gönderilmez ve false döner; konum paketi 4000, ses 32768 kullanır.</summary>
        public bool GonderIkili(byte[] b, int bas, int n, int enCok)
        {
            if (!Bagli || hat.Bekleyen >= enCok) return false;
            var k = ArrayPool<byte>.Shared.Rent(n);
            Buffer.BlockCopy(b, bas, k, 0, n);
            hat.Gonder(k, n, true);
            return true;
        }
    }
}
