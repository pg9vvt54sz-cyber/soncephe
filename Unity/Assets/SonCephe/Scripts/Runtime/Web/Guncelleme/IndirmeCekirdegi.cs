using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// Dosyaları indirir: yarım kalan yerden sürer (HTTP Range), bitince SHA-256 özeti doğrulanır, ancak ondan sonra depo/ klasörüne geçer.
    /// Bozuk inen dosya bir kez baştan indirilir. Bağlantı kopunca artan aralıkla yeniden denenir; baytlar geldikçe deneme sayısı sıfırlanır.
    /// </summary>
    public sealed class IndirmeCekirdegi
    {
        readonly IIndirici _ag;
        readonly IcerikDeposu _depo;
        /// <summary>Aynı anda inen dosya.</summary>
        public int Es = 3;
        public int EnCokDeneme = 5;
        public int AraMs = 500;
        /// <summary>Bu süre hiç bayt gelmezse bağlantı kesilmiş sayılır.</summary>
        public int TakilmaMs = 20000;
        public Action<string> Gunluk = _ => { };

        long _inen; int _biten;
        public long Toplam { get; private set; }
        public int Dosya { get; private set; }
        public long Inen => Math.Max(0, Interlocked.Read(ref _inen));
        public int Biten => Volatile.Read(ref _biten);
        /// <summary>Bu oturumda ağdan gelen bayt (yarım kalanın devamı ve boşa giden tekrarlar için ölçüm).</summary>
        public long AgdanGelen => Interlocked.Read(ref _ag_bayt);
        long _ag_bayt;

        public IndirmeCekirdegi(IIndirici ag, IcerikDeposu depo) { _ag = ag; _depo = depo; }

        /// <summary>taban + "dosya/" + özet: sunucuda dosya adı içeriğidir, eski sürümün dosyası yenisiyle karışmaz.</summary>
        public static string Adres(string taban, PaketListesi.Dosya d) => taban + "dosya/" + d.DepoAdi;

        public async Task Indir(string taban, IReadOnlyList<PaketListesi.Dosya> liste, CancellationToken dur)
        {
            Interlocked.Exchange(ref _inen, 0); Interlocked.Exchange(ref _biten, 0); Dosya = liste.Count; Toplam = 0;
            foreach (var d in liste) { Toplam += d.boyut; Interlocked.Add(ref _inen, Math.Max(0, Math.Min(d.boyut, IcerikDeposu.Boy(_depo.InenYolu(d))))); }
            using (var ic = CancellationTokenSource.CreateLinkedTokenSource(dur))
            {
                int sira = -1; Exception hata = null;
                async Task Isci()
                {
                    while (!ic.IsCancellationRequested)
                    {
                        int i = Interlocked.Increment(ref sira);
                        if (i >= liste.Count) return;
                        try { await Bir(taban, liste[i], ic.Token); Interlocked.Increment(ref _biten); }
                        catch (Exception e) { if (Interlocked.CompareExchange(ref hata, e, null) == null) ic.Cancel(); return; }
                    }
                }
                var isler = new Task[Math.Max(1, Math.Min(Es, liste.Count))];
                for (int i = 0; i < isler.Length; i++) isler[i] = Isci();
                await Task.WhenAll(isler);
                if (dur.IsCancellationRequested) throw new GuncellemeHatasi(HataTuru.Durduruldu, "Durduruldu");
                if (hata != null) throw hata;
            }
        }

        async Task Bir(string taban, PaketListesi.Dosya d, CancellationToken dur)
        {
            string g = _depo.InenYolu(d), son = _depo.DepoYolu(d);
            if (_depo.Var(d)) { Interlocked.Add(ref _inen, d.boyut - Math.Max(0, IcerikDeposu.Boy(g))); return; }
            int bozuk = 0; Exception hata = null;
            for (int k = 0; k < EnCokDeneme;)
            {
                if (dur.IsCancellationRequested) throw new GuncellemeHatasi(HataTuru.Durduruldu, "Durduruldu");
                long n = Math.Max(0, IcerikDeposu.Boy(g));
                if (n > d.boyut) { IcerikDeposu.Sil(g); Interlocked.Add(ref _inen, -d.boyut); n = 0; }
                if (n < d.boyut || d.boyut == 0)
                {
                    try { await Parca(taban, d, g, n, dur); }
                    catch (GuncellemeHatasi h) when (h.Tur == HataTuru.Disk || h.Tur == HataTuru.Dosya || h.Tur == HataTuru.Durduruldu) { throw; }
                    catch (Exception e)
                    {
                        if (dur.IsCancellationRequested) throw new GuncellemeHatasi(HataTuru.Durduruldu, "Durduruldu");
                        hata = e; k = IcerikDeposu.Boy(g) > n ? 0 : k + 1;
                        Gunluk("indirme kesildi (" + d.ad + "): " + e.Message);
                        if (k < EnCokDeneme) try { await Task.Delay(AraMs << k, dur); } catch (OperationCanceledException) { }
                        continue;
                    }
                }
                if (IcerikDeposu.Boy(g) == d.boyut && await Task.Run(() => PaketListesi.Ozet(g)) == d.sha)
                {
                    try { IcerikDeposu.Sil(son); File.Move(g, son); }
                    catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { throw new GuncellemeHatasi(HataTuru.Disk, "Dosya yerine taşınamadı: " + e.Message, e); }
                    return;
                }
                Interlocked.Add(ref _inen, -Math.Max(0, IcerikDeposu.Boy(g))); IcerikDeposu.Sil(g); k++;
                Gunluk("özet tutmadı, baştan iniyor: " + d.ad);
                if (++bozuk > 1) throw new GuncellemeHatasi(HataTuru.Dosya, "Dosya sunucudakiyle aynı değil: " + d.ad);
            }
            throw hata as GuncellemeHatasi ?? new GuncellemeHatasi(HataTuru.Ag, "İndirme kesildi: " + d.ad, hata);
        }

        sealed class Alici : IIndirmeAlici, IDisposable
        {
            readonly IndirmeCekirdegi _c; readonly PaketListesi.Dosya _d; readonly string _g; readonly long _bas; readonly Action _canli;
            FileStream _f; long _n;
            public Exception Hata;
            public bool Tamam => _n == _d.boyut;
            public Alici(IndirmeCekirdegi c, PaketListesi.Dosya d, string g, long bas, Action canli) { _c = c; _d = d; _g = g; _bas = bas; _canli = canli; }

            public bool Basla(int durum, long aralikBasi)
            {
                _canli();
                if (durum == 416) { Geri(_bas); IcerikDeposu.Sil(_g); Hata = new IOException("aralık geçersiz"); return false; }
                if (durum >= 400 && durum < 500 && durum != 408 && durum != 429) { Hata = new GuncellemeHatasi(HataTuru.Dosya, "Dosya sunucuda yok (" + durum + "): " + _d.ad); return false; }
                if (durum != 200 && durum != 206) { Hata = new IOException("durum " + durum); return false; }
                bool bastan = durum == 200;   // sunucu aralık desteklemiyor: baştan
                if (!bastan && aralikBasi >= 0 && aralikBasi != _bas) { Hata = new IOException("yanlış aralık"); return false; }
                try
                {
                    _f = new FileStream(_g, bastan ? FileMode.Create : FileMode.Append, FileAccess.Write, FileShare.Read, 1 << 16);
                    if (bastan) Geri(_bas);
                    _n = bastan ? 0 : _f.Position;
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Hata = Disk(e); return false; }
                return true;
            }

            void Geri(long b) => Interlocked.Add(ref _c._inen, -b);
            static GuncellemeHatasi Disk(Exception e) => new GuncellemeHatasi(HataTuru.Disk, "Dosya yazılamadı: " + e.Message, e);

            public bool Veri(byte[] b, int n)
            {
                _canli();
                if (_n + n > _d.boyut) { Hata = new GuncellemeHatasi(HataTuru.Dosya, "Dosya beklenenden büyük: " + _d.ad); return false; }
                try { _f.Write(b, 0, n); }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { Hata = Disk(e); return false; }
                _n += n; Interlocked.Add(ref _c._inen, n); Interlocked.Add(ref _c._ag_bayt, n);
                return true;
            }

            /// <summary>İnen kısım diske geçer; sonraki deneme oradan sürer.</summary>
            public void Dispose() { if (_f == null) return; try { _f.Dispose(); } catch (IOException e) { if (Hata == null) Hata = Disk(e); } _f = null; }
        }

        async Task Parca(string taban, PaketListesi.Dosya d, string g, long bas, CancellationToken dur)
        {
            using (var k = CancellationTokenSource.CreateLinkedTokenSource(dur))
            {
                long son = Environment.TickCount & int.MaxValue; bool bitti = false, takildi = false;
                var a = new Alici(this, d, g, bas, () => Interlocked.Exchange(ref son, Environment.TickCount & int.MaxValue));
                async Task Bekci()
                {
                    while (!bitti)
                    {
                        try { await Task.Delay(Math.Max(50, TakilmaMs / 8), k.Token); } catch (OperationCanceledException) { return; }
                        if (!bitti && ((Environment.TickCount & int.MaxValue) - Interlocked.Read(ref son) & int.MaxValue) > TakilmaMs) { takildi = true; k.Cancel(); return; }
                    }
                }
                var bekci = Bekci();
                try { await _ag.Al(Adres(taban, d), bas, a, k.Token); }
                catch (Exception e) when (!(e is GuncellemeHatasi)) { if (a.Hata == null) a.Hata = takildi ? new IOException("sunucudan veri gelmiyor", e) : e; }
                finally { bitti = true; k.Cancel(); a.Dispose(); await bekci; }
                if (a.Hata is GuncellemeHatasi h && h.Tur == HataTuru.Dosya && IcerikDeposu.Boy(g) >= 0 && h.Message.StartsWith("Dosya beklenenden")) { Interlocked.Add(ref _inen, -IcerikDeposu.Boy(g)); IcerikDeposu.Sil(g); }
                if (a.Hata != null) throw a.Hata;
                if (!a.Tamam) throw new IOException("bağlantı erken kapandı");
            }
        }
    }
}
