using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// Güncelleme kuralları (Unity'den bağımsız; web karşılığı uygulama/ortak/guncelle.js):
    ///   - Yalnız değişen dosyalar iner; uygulamanın içinde ya da depoda aynı özetle duran dosya inmez.
    ///   - Yeni sürüm ancak bütün dosyaları inip doğrulanınca etkin olur.
    ///   - Yeni sürüm iki açılışta "hazır" demezse geri alınır, bir daha önerilmez.
    ///   - Sunucu yoksa ya da liste bozuksa eldeki içerikle sürülür.
    /// </summary>
    public sealed class GuncellemeMotoru
    {
        public enum Sonuc { Guncel, Var, UygulamaGerek }

        public struct Denetim
        {
            public Sonuc sonuc;
            public long boyut;
            public int dosya;
            public PaketListesi liste;
        }

        const int DenemeSiniri = 2, KotuSiniri = 8;
        const long TamAra = 7 * 86400;

        readonly IIndirici _ag;
        public readonly IcerikDeposu Depo;
        public readonly IndirmeCekirdegi Indirme;
        /// <summary>Uygulamayla gelen liste.</summary>
        public readonly PaketListesi Ic;
        /// <summary>Şu an kullanılan liste.</summary>
        public PaketListesi Etkin { get; private set; }
        public Func<long> Simdi = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public Action<string> Gunluk = _ => { };
        readonly string _taban;
        /// <summary>Uygulamayla gelen isteğe bağlı birimler: oyuncu indirmeden elindedir, güncellemesi de kendiliğinden iner.</summary>
        readonly HashSet<string> _icBirim = new HashSet<string>(StringComparer.Ordinal);
        readonly Dictionary<string, PaketListesi.Dosya> _icSha = new Dictionary<string, PaketListesi.Dosya>(StringComparer.Ordinal);
        /// <summary>Çalışırken inen dosyalar deponun durumunu değiştirir; bir anda tek iş yapılır.</summary>
        bool _mesgul;

        /// <param name="taban">Bu platformun klasörü ("https://…/Android/"); "" ise güncelleme kapalıdır.</param>
        public GuncellemeMotoru(IIndirici ag, IcerikDeposu depo, PaketListesi ic, string taban)
        {
            _ag = ag; Depo = depo; Ic = ic; _taban = taban; Etkin = ic; Indirme = new IndirmeCekirdegi(ag, depo) { Gunluk = m => Gunluk(m) };
            foreach (var d in ic.dosyalar.Values) if (d.yerel) { _icSha[d.sha] = d; _icBirim.Add(d.grup); }
        }

        /// <summary>Dosya uygulamanın içindeyse oradaki kaydı.</summary>
        public PaketListesi.Dosya Icteki(PaketListesi.Dosya d) => _icSha.TryGetValue(d.sha, out var y) ? y : null;
        bool Eldeki(PaketListesi.Dosya d) => _icSha.ContainsKey(d.sha) || Depo.Var(d);

        /// <summary>Bu sürümde telefonda olması gereken ama olmayan dosyalar. Seçilmemiş isteğe bağlı birimler sayılmaz.</summary>
        public List<PaketListesi.Dosya> Eksik(PaketListesi l, string birim = null)
        {
            var s = new List<PaketListesi.Dosya>(); var gor = new HashSet<string>(StringComparer.Ordinal);
            var kapsam = l.Kapsam(birim != null ? new[] { birim } : (IEnumerable<string>)Depo.D.paket);
            foreach (var d in l.dosyalar.Values)
            {
                bool gerek = kapsam.Contains(d.grup) || birim == null && (!l.istege.Contains(d.grup) || _icBirim.Contains(d.grup));
                if (gerek && !Eldeki(d) && gor.Add(d.sha)) s.Add(d);
            }
            s.Sort((a, b) => b.boyut != a.boyut ? b.boyut.CompareTo(a.boyut) : string.CompareOrdinal(a.ad, b.ad));   // büyükler önce: sonda tek dosya beklenmez
            return s;
        }

        static long Topla(List<PaketListesi.Dosya> l) { long t = 0; foreach (var d in l) t += d.boyut; return t; }

        /// <summary>Uygulama açılırken, hiçbir içerik yüklenmeden çağrılır: hangi sürümle açılacağına karar verir.</summary>
        public void Acilis()
        {
            Depo.DurumOku();
            var D = Depo.D; Etkin = Ic;
            if (D.uygulama != Ic.surum)
            {
                // yeni uygulama paketi: içindeki sürüm esas; inmiş dosyalar durur, sunucudaki sürüm yeniyse az veriyle geri gelir
                D.uygulama = Ic.surum; D.etkin = D.onceki = ""; D.deneme = -1; D.kotu.Clear();
                Depo.DurumYaz(); return;
            }
            if (D.etkin.Length == 0) return;
            if (D.deneme >= DenemeSiniri) { Gunluk("yeni içerik " + D.deneme + " açılışta hazır olmadı"); GeriAl(true); if (D.etkin.Length == 0) return; }
            while (D.etkin.Length > 0)
            {
                var l = Depo.SurumOku(D.etkin);
                if (l != null && Uygun(l) && Eksik(l).Count == 0) { Etkin = l; break; }
                Gunluk("etkin içerik eksik: " + D.etkin);
                GeriAl(false);
            }
            if (D.deneme >= 0) D.deneme++;
            Depo.DurumYaz();
        }

        bool Uygun(PaketListesi l) => l.kabuk <= Ic.kabuk && l.unity == Ic.unity && l.platform == Ic.platform;

        /// <summary>Son çalışan sürüme döner. kotu: bu sürüm bir daha önerilmesin.</summary>
        void GeriAl(bool kotu)
        {
            var D = Depo.D;
            if (kotu && !D.kotu.Contains(D.etkin)) { D.kotu.Add(D.etkin); while (D.kotu.Count > KotuSiniri) D.kotu.RemoveAt(0); }
            D.etkin = D.onceki; D.onceki = ""; D.deneme = -1; Etkin = Ic;
            Depo.DurumYaz();
        }

        /// <summary>Etkin sürümün kataloğu açılamadı: son çalışana dönülür ve hemen onunla sürülür.</summary>
        public void Basarisiz()
        {
            if (Depo.D.etkin.Length == 0) return;
            GeriAl(true);
            var l = Depo.D.etkin.Length > 0 ? Depo.SurumOku(Depo.D.etkin) : null;
            if (l != null && Uygun(l) && Eksik(l).Count == 0) Etkin = l;
            else if (Depo.D.etkin.Length > 0) { Depo.D.etkin = ""; Depo.DurumYaz(); }
        }

        /// <summary>Lobi açıldı, içerik çalışıyor: sürüm sağlam sayılır, kullanılmayan dosyalar silinir.</summary>
        public void Hazir()
        {
            if (Depo.D.deneme >= 0) { Depo.D.deneme = -1; Depo.DurumYaz(); }
            if (!_mesgul) Depo.Temizle(new[] { Etkin, Ic, Depo.D.onceki.Length > 0 ? Depo.SurumOku(Depo.D.onceki) : null }, null);
        }

        /// <summary>Sunucudaki listeye bakar. Bağlantı ya da liste hatasında GuncellemeHatasi atar.</summary>
        public async Task<Denetim> Denetle(CancellationToken dur)
        {
            if (_taban.Length == 0) return new Denetim { sonuc = Sonuc.Guncel, liste = Etkin };
            byte[] b = null; Exception hata = null;
            for (int k = 0; k < 3 && b == null; k++)
            {
                var a = new MetinAlici(8 << 20);
                try
                {
                    await _ag.Al(_taban + PaketListesi.DosyaAdi + "?t=" + Simdi(), 0, a, dur);
                    if (a.Tasti) throw new GuncellemeHatasi(HataTuru.Liste, "Liste çok büyük");
                    if (a.Durum == 200) { b = a.Bayt; break; }
                    if (a.Durum >= 400 && a.Durum < 500) throw new GuncellemeHatasi(HataTuru.Liste, "Liste yok (" + a.Durum + ")");
                    hata = new Exception("durum " + a.Durum);
                }
                catch (GuncellemeHatasi) { throw; }
                catch (Exception e) { if (dur.IsCancellationRequested) throw new GuncellemeHatasi(HataTuru.Durduruldu, "Durduruldu"); hata = e; }
                if (k < 2) try { await Task.Delay(Indirme.AraMs << k, dur); } catch (OperationCanceledException) { throw new GuncellemeHatasi(HataTuru.Durduruldu, "Durduruldu"); }
            }
            if (b == null) throw new GuncellemeHatasi(HataTuru.Ag, "Sunucuya ulaşılamadı", hata);
            var l = PaketListesi.Oku(Encoding.UTF8.GetString(b));
            if (l.platform != Ic.platform) throw new GuncellemeHatasi(HataTuru.Liste, "Liste başka platforma ait: " + l.platform);
            if (!Uygun(l)) return new Denetim { sonuc = Sonuc.UygulamaGerek, liste = l };
            if (Depo.D.kotu.Contains(l.surum)) { Gunluk("açılamayan sürüm atlandı: " + l.surum); return new Denetim { sonuc = Sonuc.Guncel, liste = Etkin }; }
            var e2 = Eksik(l);
            if (l.surum == Etkin.surum && e2.Count == 0) return new Denetim { sonuc = Sonuc.Guncel, liste = l };
            return new Denetim { sonuc = Sonuc.Var, liste = l, boyut = Topla(e2), dosya = e2.Count };
        }

        /// <summary>Eksikleri indirir ve sürümü etkin yapar. Yarıda kesilirse hiçbir şey değişmez; sonraki çağrı kaldığı yerden sürer.</summary>
        public async Task Guncelle(PaketListesi l, CancellationToken dur)
        {
            Kilitle();
            try
            {
                var e = Eksik(l);
                if (e.Count > 0) await Indirme.Indir(_taban, e, dur);
                if (l.surum == Etkin.surum) return;    // aynı sürümün eksik dosyaları tamamlandı
                if (Eksik(l).Count > 0) throw new GuncellemeHatasi(HataTuru.Dosya, "Dosyalar eksik kaldı");
                if (l.surum != Ic.surum) Depo.SurumYaz(l);
                var D = Depo.D;
                if (D.deneme < 0) D.onceki = D.etkin;   // henüz sağlam sayılmamış sürüm geri dönüş noktası olmaz
                D.etkin = l.surum == Ic.surum ? "" : l.surum; D.deneme = D.etkin.Length > 0 ? 0 : -1;
                Depo.DurumYaz(); Bekleyen = l;
            }
            finally { _mesgul = false; }
        }

        /// <summary>İnmiş ama bu oturumda henüz kullanılmayan sürüm.</summary>
        public PaketListesi Bekleyen { get; private set; }

        /// <summary>İnen sürümü bu oturumda kullanmaya başlar. Yalnız henüz içerik yüklenmemişken çağrılır; yoksa sonraki açılışta geçerli olur.</summary>
        public void Gec()
        {
            if (Bekleyen == null) return;
            Etkin = Bekleyen; Bekleyen = null;
            if (Depo.D.deneme >= 0) { Depo.D.deneme++; Depo.DurumYaz(); }
        }

        // ---- isteğe bağlı birimler (haritalar, araçlar…)
        public bool PaketHazir(string birim) => Eksik(Etkin, birim).Count == 0;
        public long PaketBoyutu(string birim) => Topla(Eksik(Etkin, birim));

        /// <summary>Birimleri indirir ve kalıcı olarak seçer (sonraki güncellemeler de bunları kapsar).</summary>
        public async Task PaketIndir(IReadOnlyList<string> birimler, CancellationToken dur)
        {
            Kilitle();
            try
            {
                var l = new List<PaketListesi.Dosya>(); var gor = new HashSet<string>(StringComparer.Ordinal);
                foreach (var b in birimler) foreach (var d in Eksik(Etkin, b)) if (gor.Add(d.sha)) l.Add(d);
                if (l.Count > 0) await Indirme.Indir(_taban, l, dur);
                bool yeni = false;
                foreach (var b in birimler) yeni |= Depo.D.paket.Add(b);
                if (yeni) Depo.DurumYaz();
            }
            finally { _mesgul = false; }
        }

        /// <summary>İnmiş birimi siler (yer açmak için). Hâlâ seçili birimlerin de kullandığı ortak dosyalar durur.</summary>
        public void PaketSil(string birim)
        {
            Depo.D.paket.Remove(birim); Depo.DurumYaz();
            var gerek = Etkin.Kapsam(Depo.D.paket); var sil = Etkin.Kapsam(new[] { birim }); var tut = new HashSet<string>(StringComparer.Ordinal);
            foreach (var d in Etkin.dosyalar.Values) if (!Etkin.istege.Contains(d.grup) || gerek.Contains(d.grup)) tut.Add(d.sha);
            foreach (var d in Etkin.dosyalar.Values) if (sil.Contains(d.grup) && !tut.Contains(d.sha)) IcerikDeposu.Sil(Depo.DepoYolu(d));
        }

        void Kilitle() { if (_mesgul) throw new InvalidOperationException("Başka indirme sürüyor"); _mesgul = true; }

        /// <summary>
        /// İnmiş dosyaların özetini haftada bir baştan denetler (depolama hatası). Bozuk dosya silinir; sonraki açılışta eksik görülür ve yeniden iner.
        /// Arka planda çalışır; silinen dosya sayısını döner.
        /// </summary>
        public async Task<int> TamDenetim(bool zorla, CancellationToken dur)
        {
            if (!zorla && Simdi() - Depo.D.tam < TamAra) return 0;
            var l = new List<PaketListesi.Dosya>(Etkin.dosyalar.Values);
            int n = await Task.Run(() =>
            {
                int k = 0;
                foreach (var d in l)
                {
                    if (dur.IsCancellationRequested) return -1;
                    if (_icSha.ContainsKey(d.sha) || !Depo.Var(d)) continue;
                    try { if (PaketListesi.Ozet(Depo.DepoYolu(d)) == d.sha) continue; } catch (System.IO.IOException) { continue; }
                    IcerikDeposu.Sil(Depo.DepoYolu(d)); k++;
                }
                return k;
            });
            if (n < 0) return 0;
            Depo.D.tam = Simdi(); Depo.DurumYaz();
            return n;
        }
    }
}
