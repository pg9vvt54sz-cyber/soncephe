using System;
using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web.Esya;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Eklenme sırasını koruyan küçük tablo (JavaScript nesnesi gibi): sandık içeriğinin ve çanta kaydının sırası web ile aynı kalır.</summary>
    public sealed class SiraliTablo<T>
    {
        public readonly List<string> Ad = new List<string>(8); public readonly List<T> Deger = new List<T>(8);
        public int Sayi => Ad.Count;
        public int Yer(string k) { for (int i = 0; i < Ad.Count; i++) if (Ad[i] == k) return i; return -1; }
        public bool Var(string k) => Yer(k) >= 0;
        public T Al(string k, T yoksa = default) { int i = Yer(k); return i < 0 ? yoksa : Deger[i]; }
        public void Koy(string k, T v) { int i = Yer(k); if (i < 0) { Ad.Add(k); Deger.Add(v); } else Deger[i] = v; }
        public void Sil(string k) { int i = Yer(k); if (i >= 0) { Ad.RemoveAt(i); Deger.RemoveAt(i); } }
        public void Bosalt() { Ad.Clear(); Deger.Clear(); }
    }

    /// <summary>Ortak kalibre yedeği.</summary>
    public sealed class YedekKutu { public int n; }
    /// <summary>Bir silahın şarjöründeki mermi ve kalibresinin ortak yedeği.</summary>
    public sealed class SilahMermisi { public int sarjor; public YedekKutu kutu; public int Yedek { get => kutu.n; set => kutu.n = value; } }
    /// <summary>Silahtaki dürbünler: ana (null: refleks nişangâh) ve yan nişangâh.</summary>
    public sealed class DurbunTakimi { public string ana; public bool yan; }
    /// <summary>Aynı silahtan iki tane varken elde olmayanın durumu (web/ikiz.js).</summary>
    public sealed class IkizDurum { public int yuva, mermi; public SiraliTablo<string> ekler = new SiraliTablo<string>(); public DurbunTakimi durbun = new DurbunTakimi(); }

    /// <summary>
    /// Oyuncunun üstündekiler ve taşıma kuralları: yuvalar, ortak kalibre yedeği, eklentiler, dürbünler, kapasite, kask ve yelek
    /// (web/canta.js, otoal.js, ikiz.js, durbuncanta.js, game.js alinirMi/pickUp/silahAl/silahAt). Motordan bağımsızdır; sahne işini olayları dinleyen yapar.
    /// Aynı silahtan iki tane varken bekleyenin adı "M416~" diye yazılır.
    /// </summary>
    public sealed class SavasCantasi
    {
        public const int Tavan = 99, MermiTavan = 999;
        /// <summary>Elle bırakılan ya da sökülen eşya bu kadar ms kendiliğinden geri alınmaz.</summary>
        public const double ElleMs = 30000;
        static readonly string[] Ana = { "kirmizi", "holo", "x2", "x3", "x4", "x6", "x8" };
        static readonly string[] Taarruz = { "M416", "AKM", "M16", "AUG", "Groza", "M249", "UMP", "Kar98", "M24", "AWM" }, Nisanci = { "Kar98", "M24", "AWM" };
        public static readonly string[] Saglik = { "bandaj", "med", "enerji" };

        public readonly string[] Yuva = new string[3];
        public readonly SiraliTablo<SilahMermisi> Mermi = new SiraliTablo<SilahMermisi>();
        public readonly SiraliTablo<int> Esya = new SiraliTablo<int>();
        public readonly SiraliTablo<SiraliTablo<string>> Ekler = new SiraliTablo<SiraliTablo<string>>();
        /// <summary>Çantada boşta duran dürbünler.</summary>
        public readonly List<string> Bosta = new List<string>();
        public readonly SiraliTablo<DurbunTakimi> Takili = new SiraliTablo<DurbunTakimi>();
        public IkizDurum Ikiz;
        /// <summary>Şu an yan nişangâhtan bakılıyor.</summary>
        public bool YanAcik;
        /// <summary>Eldeki silah; yoksa null (web'deki YOK).</summary>
        public string Elde;
        public double Kapasite = 150;
        public int KaskSeviye = 1; public double KaskDayanim = 100, Yelek; public int Kamuflaj;
        double _zirhEn = 50;
        /// <summary>Atış modu yuvanındır: true tekli.</summary>
        public readonly bool[] Tekli = new bool[3];
        readonly Dictionary<string, double> _elle = new Dictionary<string, double>();
        readonly Dictionary<string, SilahDegeri> _deger = new Dictionary<string, SilahDegeri>();
        string _bombaTur;

        /// <summary>Çevrim dışıysa eşya hemen girer, çevrim içinde sunucunun onayı beklenir; süreler milisaniyedir.</summary>
        public Func<double> Simdi = () => 0;
        public event Action<string, float> Duyuru; public event Action<string, float, float> Ses;
        /// <summary>Çantada bir şey değişti (sayaçlar, yuvalar, dürbün).</summary>
        public event Action Degisti;
        /// <summary>Silahın takılı dürbünü ya da eklentisi değişti: görünüm yenilenir.</summary>
        public event Action<string> TakiliDegisti;

        void De(string y, float sn) { if (Duyuru != null) Duyuru(y, sn); }
        void Cal(string ad, float vol, float hiz = 1f) { if (Ses != null) Ses(ad, vol, hiz); }
        void Bildir(string g = null) { if (g != null && TakiliDegisti != null) TakiliDegisti(g); if (Degisti != null) Degisti(); }

        // ---------------------------------------------------------------- tanımlar
        public static bool SilahMi(string k) => k != null && k.Length > 2 && k[0] == 'w' && k[1] == '_';
        public static bool MermiMi(string k) => k != null && k.Length > 2 && k[0] == 'm' && k[1] == '_';
        public static bool DurbunMu(string k) => k == "yan" || Array.IndexOf(Ana, k) >= 0;
        public static string Kalibre(string g) { var s = SilahVeri.Bul(g); return s != null ? s.kalibre : ""; }
        static string SilahAd(string g) { var s = SilahVeri.Bul(g); return s != null ? s.ad : g; }
        static bool YuvaVar(string g, string y) { var s = SilahVeri.Bul(g); return s != null && s.yuvalar != null && Array.IndexOf(s.yuvalar, y) >= 0; }
        public static double Agirlik(string k) { var e = EsyaVeri.Bul(k); return e != null ? SilahDegeri.Tam(e.agirlik) : 0; }
        static double CantaKap(string k) => k == "canta2" ? 250 : k == "canta3" ? 350 : 0;

        /// <summary>Yerdeki eşyanın adı (web/game.js lootAd).</summary>
        public static string EsyaAdi(string k)
        {
            if (k == "m_Fuzeatar") return "Güdümlü füze";
            if (MermiMi(k)) return Kalibre(k.Substring(2)) + " mermi";
            if (SilahMi(k)) return SilahAd(k.Substring(2));
            switch (k)
            {
                case "ammo": return "Mermi kutusu"; case "armor": return "Zırh (Sv.2)"; case "armor3": return "Zırh (Sv.3)";
                case "helmet1": return "Kask Sv.1"; case "helmet2": return "Kask Sv.2"; case "helmet3": return "Kask Sv.3";
                case "kamo_t": return "Kamuflaj · Toprak"; case "kamo_y": return "Kamuflaj · Yeşil";
                case "canta2": return "Sırt çantası Sv.2"; case "canta3": return "Sırt çantası Sv.3";
            }
            var e = EsyaVeri.Bul(k); return e != null ? e.ad : k;
        }
        /// <summary>Yerde ve ağda 'fuze', çantada kalibresi Füze olan mermi (web/fuzeatar52.js).</summary>
        public static string YerelAd(string k) => k == "fuze" ? "m_Fuzeatar" : k;
        public static string AgAdi(string k) => k == "m_Fuzeatar" ? "fuze" : k;

        /// <summary>Dürbün bu silaha takılır mı (web/durbuncanta.js uyar).</summary>
        public static bool Uyar(string g, string k)
        {
            var s = SilahVeri.Bul(g); if (s == null || s.ray == null || !DurbunMu(k)) return false;
            switch (k) { case "x2": case "holo": return false; case "x3": case "x4": case "x6": case "yan": return Array.IndexOf(Taarruz, g) >= 0; case "x8": return Array.IndexOf(Nisanci, g) >= 0; default: return true; }
        }
        /// <summary>Dürbünün ağ kodu: 0-7 ana, 8 yan nişangâh.</summary>
        public static int Kod(DurbunTakimi t) => t == null ? 0 : (Array.IndexOf(Ana, t.ana) + 1) | (t.yan ? 8 : 0);
        /// <summary>Ağ kodundan ana dürbün; uymayan ya da yoksa "kirmizi".</summary>
        public static string KodAna(int kod, string silah) { int i = (kod & 7) - 1; string a = i >= 0 ? Ana[i] : null; return a != null && Uyar(silah, a) ? a : "kirmizi"; }

        // ---------------------------------------------------------------- başlangıç
        /// <summary>Uçağa binerken: üstündekiler sıfırlanır (web/game.js GIRIS.birak).</summary>
        public void Basla(IReadOnlyDictionary<string, int> esya, double kapasite, params string[] silahlar)
        {
            for (int i = 0; i < 3; i++) { Yuva[i] = i < silahlar.Length && !string.IsNullOrEmpty(silahlar[i]) ? silahlar[i] : null; Tekli[i] = false; }
            Mermi.Bosalt(); Esya.Bosalt(); Ekler.Bosalt(); Bosta.Clear(); Takili.Bosalt(); _elle.Clear(); _deger.Clear(); Ikiz = null; YanAcik = false; _bombaTur = null; Kapasite = kapasite; KaskSeviye = 1; KaskDayanim = 100; Yelek = 0; _zirhEn = 50; Kamuflaj = 0;
            if (esya != null) foreach (var kv in esya) Esya.Koy(kv.Key, kv.Value);
            foreach (var g in Yuva) if (g != null) MermiEkle(g, SilahVeri.Bul(g).sarjor, SilahVeri.Bul(g).yedek);
            Elde = Yuva[0] ?? Yuva[1] ?? Yuva[2]; IkizDuzelt(); Bildir();
        }

        // ---------------------------------------------------------------- mermi
        SilahMermisi KalibreKaydi(string g) { string c = Kalibre(g); for (int i = 0; i < Mermi.Sayi; i++) if (Kalibre(Mermi.Ad[i]) == c) return Mermi.Deger[i]; return null; }
        /// <summary>Aynı mermiyi kullanan silahlar yedeği paylaşır.</summary>
        public SilahMermisi MermiEkle(string g, int sarjor, int yedek)
        {
            var e = KalibreKaydi(g); var k = e != null ? e.kutu : new YedekKutu(); var v = Mermi.Al(g); k.n += yedek;
            var d = new SilahMermisi { sarjor = v != null ? v.sarjor : sarjor, kutu = k }; Mermi.Koy(g, d); return d;
        }
        public SilahMermisi MermiAl(string g) => g == null ? null : Mermi.Al(g);
        public int YedekSayisi(string kalibreSilahi) { var e = KalibreKaydi(kalibreSilahi); return e != null ? e.Yedek : 0; }
        public static int YedekSinir(string g) => g == "AWM" || g == "R870" ? 30 : g == "Fuzeatar" ? 10 : 130;
        string MermiSilahi(string k) { string c = Kalibre(k.Substring(2)); foreach (var g in Yuva) if (g != null && Kalibre(g) == c) return g; return null; }
        void MermiKirp(string k, bool el, int once)
        {
            string g = MermiSilahi(k); double s = el ? MermiTavan : g != null ? Math.Max(once, YedekSinir(g)) : double.PositiveInfinity;
            var q = g != null ? Mermi.Al(g) : KalibreKaydi(k.Substring(2)); if (q != null && q.Yedek > s) q.Yedek = (int)s;
        }
        public bool MermiDolu(string k) { string g = MermiSilahi(k); return g != null && Mermi.Al(g).Yedek >= YedekSinir(g); }

        /// <summary>Kalibre başına satır: [silah, yedek, taşınan silahlar].</summary>
        public void Mermiler(List<(string silah, int yedek, bool tasinan)> L)
        {
            L.Clear();
            for (int i = 0; i < Mermi.Sayi; i++)
            {
                string g = Mermi.Ad[i], c = Kalibre(g); int j = 0; while (j < L.Count && Kalibre(L[j].silah) != c) j++;
                bool var_ = Array.IndexOf(Yuva, g) >= 0;
                if (j == L.Count) L.Add((g, Mermi.Deger[i].Yedek, var_)); else if (var_ && !L[j].tasinan) L[j] = (g, L[j].yedek, true);
            }
        }
        readonly List<(string silah, int yedek, bool tasinan)> _ml = new List<(string, int, bool)>();

        // ---------------------------------------------------------------- ağırlık
        double YukHesapla(bool oto)
        {
            double t = 0;
            for (int i = 0; i < Esya.Sayi; i++) { int n = Esya.Deger[i]; if (oto) { int s = EsyaVeri.ToplamaSiniri(Esya.Ad[i]); if (s > 0 && n > s) n = s; } t += n * Agirlik(Esya.Ad[i]); }
            Mermiler(_ml);
            foreach (var m in _ml) t += (oto ? Math.Min(m.yedek, YedekSinir(m.silah)) : m.yedek) * SilahDegeri.Tam(EsyaVeri.MermiAgirligi(m.silah));
            return Math.Floor(t + .5);
        }
        /// <summary>Çantadaki toplam yer.</summary>
        public double Yuk => YukHesapla(false);
        /// <summary>Kendiliğinden toplamada kullanılan yük: elle alınan fazlalık sayılmaz.</summary>
        public double OtoYuk => YukHesapla(true);

        // ---------------------------------------------------------------- değerler, eklentiler
        public string Ek(string g, string yuva) { var e = Ekler.Al(g); return e == null ? null : e.Al(yuva); }
        public SilahDegeri Deger(string g)
        {
            if (g == null) return null; if (_deger.TryGetValue(g, out var d)) return d;
            var s = SilahVeri.Bul(g); if (s == null) return null; return _deger[g] = SilahDegeri.Hesapla(s, y => Ek(g, y));
        }
        /// <summary>Bekleyen ikizin ya da eldekinin şarjör kapasitesi.</summary>
        public int SarjorKapasite(int yuva) { var g = Yuva[yuva]; if (g == null) return 0; var z = Bekleyen(yuva); return z != null ? SilahDegeri.Hesapla(SilahVeri.Bul(g), y => z.ekler.Al(y)).Sarjor : Deger(g).Sarjor; }
        void EkDegisti(string g) { _deger.Remove(g); var a = Mermi.Al(g); if (a != null) { int f = a.sarjor - Deger(g).Sarjor; if (f > 0) { a.sarjor -= f; a.Yedek += f; } } Bildir(g); }
        SiraliTablo<string> EkTab(string g) { var e = Ekler.Al(g); if (e == null) Ekler.Koy(g, e = new SiraliTablo<string>()); return e; }
        void Artir(string k, int n) => Esya.Koy(k, Esya.Al(k) + n);
        void ElleYaz(string k) => _elle[Ganimet.EkYuva(k) ?? k] = Simdi() + ElleMs;
        bool ElleMi(string k) => _elle.TryGetValue(Ganimet.EkYuva(k) ?? k, out double t) && t > Simdi();

        public bool EkTak(string q, string k) => IkizleUygula(q, g =>
        {
            string y = Ganimet.EkYuva(k); if (y == null || Esya.Al(k) <= 0) return false;
            if (!YuvaVar(g, y)) { De(SilahAd(g) + " silahına takılmaz", 1.4f); return false; }
            var e = EkTab(g); string es = e.Al(y); Artir(k, -1); if (es != null) Artir(es, 1);
            e.Koy(y, k); _elle.Remove(y); EkDegisti(g); De(EsyaAdi(k) + " takıldı", 1.2f); return true;
        });
        /// <summary>Eklentiyi söker; çantaya iner. Dönen: sökülen eklenti ya da null.</summary>
        public string EkCikar(string q, string yuva, bool elle = true)
        {
            string r = null;
            IkizleUygula(q, g => { var e = Ekler.Al(g); string k = e == null ? null : e.Al(yuva); if (k == null) return false; Artir(k, 1); e.Sil(yuva); if (elle) ElleYaz(k); EkDegisti(g); r = k; return true; });
            return r;
        }
        void EkTasi(string g1, string g2, string y)
        {
            string k = Ek(g1, y); if (k == null || g1 == g2 || !YuvaVar(g2, y)) return;
            var a = EkTab(g1); var b = EkTab(g2); string e = b.Al(y); b.Koy(y, k); if (e != null) a.Koy(y, e); else a.Sil(y);
            EkDegisti(g1); EkDegisti(g2); De(EsyaAdi(k) + " · " + SilahAd(g2) + " silahına geçti", 1.4f);
        }
        /// <summary>Takılı parçayı silahtan silaha geçirir; ne: eklenti yuvası, "a" ana dürbün ya da "y" yan nişangâh (web/canta.js ikizTasi).</summary>
        public void ParcaTasi(string g1, string g2, string ne)
        {
            string a = Taban(g1), b = Taban(g2); bool dc = ne == "a" || ne == "y";
            if (a != b) { if (Dalga(g1) || Dalga(g2)) IkizIle(_ => { if (dc) DurbunTasi(a, b, ne == "y"); else EkTasi(a, b, ne); return true; }); else if (dc) DurbunTasi(g1, g2, ne == "y"); else EkTasi(g1, g2, ne); return; }
            var z = Ikiz; if (z == null) return;
            if (dc) { var t = Takim(a); if (ne == "y") { bool m = t.yan; t.yan = z.durbun.yan; z.durbun.yan = m; } else { string m = t.ana; t.ana = z.durbun.ana; z.durbun.ana = m; } }
            else { var e = EkTab(a); string m = e.Al(ne), n = z.ekler.Al(ne); if (n != null) e.Koy(ne, n); else e.Sil(ne); if (m != null) z.ekler.Koy(ne, m); else z.ekler.Sil(ne); }
            YanAcik = false; EkDegisti(a); De("Parça öbür " + SilahAd(a) + " silahına geçti", 1.4f);
        }

        // ---------------------------------------------------------------- ikiz (ikiz.js)
        static bool Dalga(string g) => g != null && g.EndsWith("~", StringComparison.Ordinal);
        public static string Taban(string g) => Dalga(g) ? g.Substring(0, g.Length - 1) : g;
        public bool IkizMi => Yuva[0] != null && Yuva[0] == Yuva[1];
        public IkizDurum Bekleyen(int i) => IkizMi && Ikiz != null && Ikiz.yuva == i ? Ikiz : null;
        /// <summary>Yuvadaki silahın arayüz adı: bekleyen ikizse sonunda ~ olur.</summary>
        public string Isaret(int i) => Bekleyen(i) != null ? Yuva[i] + "~" : Yuva[i];
        /// <summary>Eldeki silahın yuvası; elde silah yoksa -1.</summary>
        public int ElYuva => Elde == null ? -1 : IkizMi && Elde == Yuva[0] && Ikiz != null ? 1 - Ikiz.yuva : Array.IndexOf(Yuva, Elde);
        void IkizDuzelt() { if (!IkizMi) Ikiz = null; else if (Ikiz == null) Ikiz = new IkizDurum { yuva = 1, mermi = SilahVeri.Bul(Yuva[0]).sarjor }; }
        bool IkizDegis()
        {
            var z = Ikiz; if (z == null || !IkizMi) return false; string g = Yuva[0]; var a = Mermi.Al(g); int m = a.sarjor; a.sarjor = z.mermi; z.mermi = m;
            var e = Ekler.Al(g) ?? new SiraliTablo<string>(); Ekler.Koy(g, z.ekler); z.ekler = e; var t = Takili.Al(g) ?? new DurbunTakimi(); Takili.Koy(g, z.durbun); z.durbun = t; _deger.Remove(g); z.yuva = 1 - z.yuva; return true;
        }
        bool IkizIle(Func<string, bool> f) { if (!IkizDegis()) return false; try { return f(Yuva[0]); } finally { IkizDegis(); } }
        bool IkizleUygula(string g, Func<string, bool> f) => Dalga(g) ? IkizIle(f) : f(g);

        // ---------------------------------------------------------------- dürbün (durbuncanta.js)
        DurbunTakimi Takim(string g) { var t = Takili.Al(g); if (t == null) Takili.Koy(g, t = new DurbunTakimi()); return t; }
        public string AnaDurbun(string g) { var t = Takili.Al(g); return t != null && t.ana != null ? t.ana : "kirmizi"; }
        public bool YanVar(string g) { var t = Takili.Al(g); return t != null && t.yan; }
        /// <summary>Nişanda bakılan dürbün: demir (silahsız), yan, ya da ana dürbünün kimliği.</summary>
        public string Etkin => Elde == null ? "demir" : YanAcik && YanVar(Elde) ? "yan" : AnaDurbun(Elde);
        public int DurbunKodu => Kod(Takili.Al(Elde ?? ""));

        public bool DurbunTak(string q, string k, bool ses = true) => IkizleUygula(q, g => DurbunTakIc(g, k, ses));
        bool DurbunTakIc(string g, string k, bool ses)
        {
            if (!Uyar(g, k)) { De(k == "x8" ? "8x yalnız keskin nişancı tüfeğine takılır" : k == "x3" || k == "x4" || k == "x6" || k == "yan" ? SilahAd(g) + " silahına yalnız lazer nişangâh takılır" : "Bu silaha takılmaz", 1.6f); return false; }
            int i = Bosta.IndexOf(k); if (i < 0) return false; Bosta.RemoveAt(i); var t = Takim(g);
            if (k == "yan") t.yan = true; else { if (t.ana != null) Bosta.Add(t.ana); t.ana = k; }
            if (Elde == g) YanAcik = false; Bildir(g);
            if (ses) { Cal("silah_cek", .4f, 1.3f); De(EsyaAdi(k) + " · " + SilahAd(g) + " silahına takıldı", 1.4f); }
            return true;
        }
        public void DurbunCikar(string q, bool yan) => IkizleUygula(q, g =>
        {
            var t = Takili.Al(g); if (t == null) return false;
            if (yan) { if (!t.yan) return false; t.yan = false; Bosta.Add("yan"); if (Elde == g) YanAcik = false; } else { if (t.ana == null) return false; Bosta.Add(t.ana); t.ana = null; }
            Bildir(g); Cal("silah_cek", .35f, 1.15f); return true;
        });
        bool DurbunTasi(string g1, string g2, bool yan)
        {
            var t1 = Takili.Al(g1); string k = yan ? (t1 != null && t1.yan ? "yan" : null) : t1 != null ? t1.ana : null;
            if (k == null || g1 == g2 || !Uyar(g2, k)) { if (k != null && g1 != g2) { Bosta.Add(k); DurbunTakIc(g2, k, true); int s = Bosta.LastIndexOf(k); if (s >= 0) Bosta.RemoveAt(s); } return false; }
            var t2 = Takim(g2);
            if (yan) { if (t2.yan) return false; t1.yan = false; t2.yan = true; }
            else { string e = t2.ana; t2.ana = k; t1.ana = null; if (e != null) { if (Uyar(g1, e)) t1.ana = e; else Bosta.Add(e); } }
            YanAcik = false; Bildir(g1); Bildir(g2); Cal("silah_cek", .4f, 1.3f); De(EsyaAdi(k) + " · " + SilahAd(g2) + " silahına geçti", 1.4f); return true;
        }
        /// <summary>Bu dürbün öbür yuvadaki silahta takılı mı; o silahın adı ya da null.</summary>
        public string Oburde(string k)
        {
            if (k == "kirmizi") return null; if (IkizMi && Elde == Yuva[0] && Ikiz != null && Ikiz.durbun.ana == k) return Elde + "~";
            foreach (var g in Yuva) if (g != null && g != Elde) { var t = Takili.Al(g); if (t != null && t.ana == k) return g; } return null;
        }
        bool DurbunAktar(string k)
        {
            string g = Elde, o = Oburde(k); if (o == null || !Uyar(g, k)) return false; if (!Dalga(o)) return DurbunTasi(o, g, false);
            var t = Takim(g); Ikiz.durbun.ana = t.ana; t.ana = k; YanAcik = false; Bildir(g); return true;
        }
        string BosSilah(string k)
        {
            bool Bos(string g) { if (g == null || !Uyar(g, k)) return false; var t = Takili.Al(g); return k == "yan" ? t == null || !t.yan : t == null || t.ana == null; }
            if (Bos(Elde)) return Elde; foreach (var g in Yuva) if (Bos(g)) return g; return null;
        }
        bool IkizdeYer(string k) => IkizMi && Ikiz != null && Uyar(Yuva[0], k) && (k == "yan" ? !Ikiz.durbun.yan : Ikiz.durbun.ana == null);
        bool DurbunAlinir(string k) => !Bosta.Contains(k) || BosSilah(k) != null || IkizdeYer(k);
        void DurbunAl(string k)
        {
            string g = BosSilah(k); if (k == "kirmizi") return; bool z = g == null && IkizdeYer(k); Bosta.Add(k);
            if (g != null) DurbunTakIc(g, k, false); else if (z) { IkizIle(q => DurbunTakIc(q, k, false)); Bildir(); }
            De(EsyaAdi(k) + (g != null || z ? " · " + SilahAd(g ?? Yuva[0]) + " silahına takıldı" : " çantaya kondu"), 1.8f);
        }
        /// <summary>Seçme penceresindeki dürbünler (web/otoal.js liste).</summary>
        public void DurbunListesi(List<string> L)
        {
            L.Clear(); string g = Elde; if (g == null) return; var t = Takili.Al(g); L.Add("kirmizi");
            foreach (var k in Ana) if (k != "kirmizi" && (t != null && t.ana == k || Bosta.Contains(k) || Oburde(k) != null) && Uyar(g, k)) L.Add(k);
            if (t != null && t.yan) L.Add("yan");
        }
        /// <summary>Seçme penceresinden dürbün seçilir.</summary>
        public void DurbunSec(string k)
        {
            string g = Elde; if (g != null && Etkin == "yan" != (k == "yan")) YanDegis();
            if (k == "yan" || g == null || AnaDurbun(g) == k) return;
            if (k == "kirmizi") DurbunCikar(g, false); else if (!Bosta.Contains(k) && Oburde(k) != null) { if (!DurbunAktar(k)) return; } else if (!DurbunTakIc(g, k, false)) return;
            Cal("silah_cek", .4f, 1.3f); De(EsyaAdi(k), 1f);
        }
        /// <summary>Dürbün tuşu: dürbünsüz → çantadakiler sırayla.</summary>
        public void DurbunCevir()
        {
            string g = Elde; if (g == null) { De("Önce bir silah bul", 1.2f); return; } if (Etkin == "yan") { YanDegis(); return; }
            var t = Takim(g); var L = new List<string> { null }; foreach (var q in Ana) if (t.ana == q || Bosta.Contains(q) && Uyar(g, q)) L.Add(q);
            if (L.Count < 2) { De("Çantada takılacak dürbün yok", 1.2f); return; }
            string k = L[(L.IndexOf(t.ana) + 1) % L.Count]; if (k != null) DurbunTakIc(g, k, false); else DurbunCikar(g, false); Cal("silah_cek", .4f, 1.3f); De(EsyaAdi(k ?? "kirmizi"), 1f);
        }
        /// <summary>Yan nişangâha geçer ya da ana dürbüne döner.</summary>
        public void YanDegis()
        {
            string g = Elde; if (g == null) return;
            if (!YanVar(g)) { if (Bosta.Contains("yan") && Uyar(g, "yan")) DurbunTakIc(g, "yan", false); else { De("Bu silahta yan nişangâh yok", 1.2f); return; } }
            YanAcik = !YanAcik; Bildir(); Cal("ui_tik", .5f); De(EsyaAdi(Etkin), 1f);
        }

        // ---------------------------------------------------------------- silah seçme
        /// <summary>Eldeki silahı değiştirir (sahne işini çağıran yapar). Bekleyen ikizse yer değiştirir. Dönen: gerçekten değişti mi.</summary>
        public bool Sec(int i)
        {
            string g = i >= 0 && i < 3 ? Yuva[i] : null; if (g == null) return false;
            if (Bekleyen(i) != null) { IkizDegis(); EkDegisti(g); } else if (g == Elde) return false;
            Elde = g; YanAcik = false; Bildir(g); return true;
        }
        void YuvaBosalt(int i)
        {
            string g = Yuva[i]; if (Bekleyen(i) != null) IkizIle(q => { EkSok(q); return true; }); else { EkSok(g); if (IkizMi) IkizDegis(); }
            Yuva[i] = null; Ikiz = null; Tekli[i] = false;
        }
        void EkSok(string g)
        {
            var t = Takili.Al(g); if (t != null) { if (t.ana != null) Bosta.Add(t.ana); if (t.yan) Bosta.Add("yan"); Takili.Sil(g); }
            var e = Ekler.Al(g); if (e == null) return; for (int i = 0; i < e.Sayi; i++) Artir(e.Deger[i], 1); Ekler.Sil(g); _deger.Remove(g);
        }
        /// <summary>Çantadaki uyan parçaları silaha takar (web/otoal.js donat).</summary>
        public int Donat(string g)
        {
            int n = 0; var s = SilahVeri.Bul(g); if (s == null) return 0;
            if (s.yuvalar != null) foreach (var y in s.yuvalar) { if (Ek(g, y) != null) continue; string k = null; foreach (var q in Ganimet.Ekler) if (Ganimet.EkYuva(q) == y && Esya.Al(q) > 0) { k = q; break; } if (k != null) { Artir(k, -1); EkTab(g).Koy(y, k); n++; } }
            if (n > 0) EkDegisti(g); var t = Takili.Al(g);
            if (t == null || t.ana == null) for (int i = Ana.Length - 1; i >= 0; i--) if (Bosta.Contains(Ana[i]) && Uyar(g, Ana[i])) { DurbunTakIc(g, Ana[i], false); n++; break; }
            return n;
        }

        // ---------------------------------------------------------------- alma kuralları
        static bool Sinirli(string k) => k == "med" || k == "bandaj" || k == "enerji" || k == "nade" || k == "sis";
        /// <summary>Kendiliğinden toplansın mı (web/otoal.js otoAlinir).</summary>
        public bool OtoAlinir(string k)
        {
            if (ElleMi(k)) return false; if (Sinirli(k)) return Esya.Al(k) < EsyaVeri.ToplamaSiniri(k);
            if (MermiMi(k)) { string g = MermiSilahi(k); return g != null && Mermi.Al(g).Yedek < YedekSinir(g); }
            string y = Ganimet.EkYuva(k);
            if (y != null) { foreach (var g in Yuva) if (g != null && YuvaVar(g, y) && Ek(g, y) == null) return true; return IkizMi && YuvaVar(Yuva[0], y) && (Ikiz == null || Ikiz.ekler.Al(y) == null); }
            if (DurbunMu(k))
            {
                if (k == "kirmizi" || Bosta.Contains(k)) return false; bool uyan = false, ikizBos = IkizMi && (Ikiz == null || (k == "yan" ? !Ikiz.durbun.yan : Ikiz.durbun.ana == null));
                foreach (var g in Yuva) if (g != null) { var t = Takili.Al(g); if (t != null && (k == "yan" ? t.yan : t.ana == k) && !ikizBos) return false; if (Uyar(g, k)) uyan = true; }
                return uyan;
            }
            return true;
        }
        bool ElleDolu(string k)
        {
            if (k == "m_Fuzeatar") { var f = Mermi.Al("Fuzeatar"); return YedekSayisi("Fuzeatar") + (f != null ? f.sarjor : 0) >= 10; }
            return MermiMi(k) ? YedekSayisi(k.Substring(2)) >= MermiTavan : Sinirli(k) && Esya.Al(k) >= Tavan;
        }
        /// <summary>Yerden kendiliğinden alınacak silah: yalnız boş yuva varken.</summary>
        public bool SilahOto(string k) => !ElleMi(k) && (k == "w_M1911" ? Yuva[2] == null : Yuva[0] == null || Yuva[1] == null);

        public enum AlSonuc { Olur, Olmaz, CantaDolu }
        /// <summary>Eşya alınabilir mi; elle: oyuncu kendisi seçti ya da sandıktan alıyor (web/game.js alinirMi).</summary>
        public AlSonuc Alinir(string k, int n, bool elle, bool bildir = true)
        {
            void S(string y, float sn = 1.2f) { if (elle && bildir) De(y, sn); }
            if (SilahMi(k)) return AlSonuc.Olur;
            if (elle ? ElleDolu(k) : EsyaVeri.Kendiliginden(k) > 0 && Esya.Al(k) >= EsyaVeri.Kendiliginden(k) || MermiMi(k) && MermiDolu(k)) { S("Bundan daha fazla taşınmaz", 1.4f); return AlSonuc.Olmaz; }
            if (!elle && (EsyaVeri.Bul(k) != null && OtoYuk + n * Agirlik(k) > Kapasite || (k == "ammo" || MermiMi(k)) && OtoYuk >= Kapasite)) { if (bildir) De("Çanta dolu", 1.2f); return AlSonuc.CantaDolu; }
            if (k == "armor" && Yelek >= 50 || k == "armor3" && Yelek >= 100) { S("Zırhın sağlam"); return AlSonuc.Olmaz; }
            if (k.StartsWith("helmet", StringComparison.Ordinal)) { int s = k[k.Length - 1] - '0'; if (s <= KaskSeviye && KaskDayanim > (s == KaskSeviye ? 60 : 0)) { S("Daha iyi bir kaskın var"); return AlSonuc.Olmaz; } }
            if (DurbunMu(k) && !DurbunAlinir(k)) { S("Bu dürbün sende var"); return AlSonuc.Olmaz; }
            if (k == "kamo_t" && Kamuflaj == 1 || k == "kamo_y" && Kamuflaj == 2) { S("Bu kamuflaj üstünde"); return AlSonuc.Olmaz; }
            if (CantaKap(k) > 0 && CantaKap(k) <= Kapasite) { S("Çantan bundan küçük değil"); return AlSonuc.Olmaz; }
            return AlSonuc.Olur;
        }

        /// <summary>Silah dışındaki eşya çantaya girer. onay: sunucu onayladı (yerel kurallar engellemez). Dönen: alındı mı.</summary>
        public bool Ekle(string k, int n, bool elle, bool onay)
        {
            n = Math.Max(1, n);
            if (onay && k.StartsWith("helmet", StringComparison.Ordinal)) { KaskSeviye = 0; KaskDayanim = 0; }
            if (onay && (k == "armor" || k == "armor3")) Yelek = 0;
            if (!onay && Alinir(k, n, elle) != AlSonuc.Olur) return false;
            if (k == "ammo") { foreach (var g in Yuva) if (g != null) { var s = SilahVeri.Bul(g); if (!s.fuze) Mermi.Al(g).Yedek += (int)Math.Ceiling(s.sarjor * (g == "M249" ? .5 : 2)); } }
            else if (MermiMi(k)) { var m = MermiEkle(k.Substring(2), 0, n); MermiKirp(k, elle, m.Yedek - n); }
            else if (k == "armor") { Yelek = 50; _zirhEn = 50; } else if (k == "armor3") { Yelek = 100; _zirhEn = 100; }
            else if (EsyaVeri.Bul(k) != null && !DurbunMu(k))
            {
                int v = Esya.Al(k), si = EsyaVeri.Kendiliginden(k); Esya.Koy(k, Math.Max(v, Math.Min(elle || si == 0 ? Tavan : si, v + n))); string y = Ganimet.EkYuva(k);
                if (y != null)
                {
                    string g = null; if (Elde != null && YuvaVar(Elde, y) && Ek(Elde, y) == null) g = Elde; else foreach (var q in Yuva) if (q != null && YuvaVar(q, y) && Ek(q, y) == null) { g = q; break; }
                    if (g != null) { Artir(k, -1); EkTab(g).Koy(y, k); EkDegisti(g); De(EsyaAdi(k) + " · " + SilahAd(g) + " silahına takıldı", 1.6f); }
                    else if (IkizMi && YuvaVar(Yuva[0], y) && Ikiz != null && Ikiz.ekler.Al(y) == null) { Artir(k, -1); IkizIle(q => { EkTab(q).Koy(y, k); EkDegisti(q); return true; }); De(EsyaAdi(k) + " · ikinci " + SilahAd(Yuva[0]) + " silahına takıldı", 1.6f); }
                }
            }
            if (CantaKap(k) > 0) { if (CantaKap(k) <= Kapasite) return false; Kapasite = CantaKap(k); De(EsyaAdi(k) + " takıldı", 1.6f); }
            if (k == "kamo_t" || k == "kamo_y") { Kamuflaj = k == "kamo_t" ? 1 : 2; De(EsyaAdi(k) + " giyildi", 1.8f); }
            if (k.StartsWith("helmet", StringComparison.Ordinal)) { int s = k[k.Length - 1] - '0'; if (s <= KaskSeviye && KaskDayanim > 0 && !elle) return false; KaskSeviye = s; KaskDayanim = 100; De("Kask Sv." + s + " takıldı", 1.6f); }
            if (DurbunMu(k)) { if (!DurbunAlinir(k)) { if (!elle && !onay) return false; Bosta.Add(k); } else DurbunAl(k); }
            Cal("esya_al", .6f); Bildir(); return true;
        }

        public struct SilahAlma { public int yuva; /// <summary>Yere bırakılacak eski silah; yoksa null.</summary>
            public string eski; /// <summary>Alınan silah ele gelir.</summary>
            public bool ele, yalnizMermi; }
        /// <summary>Yerdeki silahı alır (web/game.js silahAl). yv: düğmeye basıldığı andaki el yuvası, yoksa -1. yardimAwm: Çanakkale yardım sandığındaki AWM (8x takılı gelir, yedeksiz).</summary>
        public SilahAlma SilahAl(string ad, int yv, bool elle, bool yardimAwm = false)
        {
            var g = SilahVeri.Bul(ad); var r = new SilahAlma { yuva = -1 }; Cal("esya_al", .7f); 
            if (Array.IndexOf(Yuva, ad) == 2) { var m = Mermi.Al(ad); int once = m.Yedek; m.Yedek += g.sarjor * 2; MermiKirp("m_" + ad, elle, once); De(g.ad + " mermisi alındı", 1.4f); r.yalnizMermi = true; Bildir(); return r; }
            int bosY = ad == "M1911" ? 2 : Yuva[0] != null ? (Yuva[1] != null ? -1 : 1) : 0, ey = yv >= 0 ? yv : ElYuva, i = bosY >= 0 ? bosY : ey == 1 ? 1 : 0; string eski = Yuva[i]; bool eldeki = Elde == null || eski != null && ey == i;
            if (eski != null) { YuvaBosalt(i); ElleYaz("w_" + eski); r.eski = eski; }
            Yuva[i] = ad; bool ikz = IkizMi;
            if (ikz) Ikiz = new IkizDurum { yuva = i, mermi = g.sarjor }; else if (Mermi.Al(ad) == null) MermiEkle(ad, g.fuze ? 0 : g.sarjor, yardimAwm ? 0 : Math.Min(60, (int)Math.Floor(g.yedek * .6 + .5)));
            if (yardimAwm) { Bosta.Add("x8"); if (Takili.Al("AWM") == null || Takili.Al("AWM").ana == null) DurbunTakIc("AWM", "x8", false); }
            IkizleUygula(Isaret(i), q => { Donat(q); return true; });
            if (eldeki) { if (ikz && Ikiz.yuva == i) IkizDegis(); Elde = ad; YanAcik = false; }
            if (ikz) De(g.ad + " · ikinci silah alındı", 1.4f);
            r.yuva = i; r.ele = eldeki; Bildir(ad); return r;
        }

        /// <summary>"Yakında" listesinde önerilen mi (web/game.js yerOner).</summary>
        public bool Onerilen(string k)
        {
            if (SilahMi(k)) return k == "w_M1911" ? Yuva[2] == null : Yuva[0] == null || Yuva[1] == null;
            if (MermiMi(k)) return MermiSilahi(k) != null && !MermiDolu(k); if (k == "armor") return Yelek < 50; if (k == "armor3") return Yelek < 100;
            if (k.StartsWith("helmet", StringComparison.Ordinal)) { int s = k[k.Length - 1] - '0'; return s > KaskSeviye || s == KaskSeviye && KaskDayanim <= 60; }
            if (CantaKap(k) > 0) return CantaKap(k) > Kapasite; if (DurbunMu(k)) return DurbunAlinir(k); return Sinirli(k) && Esya.Al(k) < 3;
        }

        // ---------------------------------------------------------------- bırakma, kullanma
        /// <summary>Üstte taşınan: kask, yelek, büyük çanta.</summary>
        public static bool Giyili(string k) => k != null && (k.StartsWith("helmet", StringComparison.Ordinal) || k == "armor" || k == "armor3" || CantaKap(k) > 0);
        public string UstKask => KaskSeviye > 0 && KaskDayanim > 0 ? "helmet" + KaskSeviye : null; public string UstYelek => YelekSeviye == 0 ? null : YelekSeviye >= 3 ? "armor3" : "armor"; public string UstCanta => CantaSeviye >= 2 ? "canta" + CantaSeviye : null;
        /// <summary>Çanta çıkınca kalan yük küçük çantaya sığar mı.</summary>
        public bool CantaCikar => Yuk <= CiplakKap;
        const double CiplakKap = 150;
        int GiyiliBirak(string k) { if (k == UstKask) { KaskSeviye = 0; KaskDayanim = 0; } else if (k == UstYelek) Yelek = 0; else if (k == UstCanta && CantaCikar) Kapasite = CiplakKap; else return 0; Bildir(); return 1; }
        /// <summary>Çantadan yere atılacak adet; çantadan düşülür. 0: yok (web/game.js CANTA.at).</summary>
        public int Birak(string id, int n)
        {
            ElleYaz(id); if (Giyili(id)) return GiyiliBirak(id);
            if (MermiMi(id)) { var a = KalibreKaydi(id.Substring(2)); if (a == null) return 0; n = Math.Min(n, a.Yedek); a.Yedek -= n; }
            else if (DurbunMu(id)) { int i = Bosta.IndexOf(id); if (i < 0) return 0; Bosta.RemoveAt(i); n = 1; }
            else { n = Math.Min(n, Esya.Al(id)); if (n > 0) Artir(id, -n); }
            Bildir(); return Math.Max(0, n);
        }
        /// <summary>Yuvadaki silahı bırakır; eklentileri çantada kalır. Dönen: silahın adı ya da null. Eldekiyse sıradaki silah ele gelir.</summary>
        public string YuvaBirak(int i, out bool eldeydi)
        {
            eldeydi = false; string g = i >= 0 && i < 3 ? Yuva[i] : null; if (g == null) return null; eldeydi = ElYuva == i; YuvaBosalt(i); ElleYaz("w_" + g);
            if (eldeydi) { Elde = Yuva[0] ?? Yuva[1] ?? Yuva[2]; YanAcik = false; } Bildir(); return g;
        }
        /// <summary>İki uzun silah yuvasını değiştirir.</summary>
        public void YuvaDegis(int a, int b)
        {
            if (a == b || a < 0 || b < 0 || a > 1 || b > 1) return;
            if (Ikiz != null) Ikiz.yuva = 1 - Ikiz.yuva; string g = Yuva[a]; Yuva[a] = Yuva[b]; Yuva[b] = g; bool t = Tekli[a]; Tekli[a] = Tekli[b]; Tekli[b] = t; Bildir();
        }
        public bool Kullan(string k) { if (Esya.Al(k) <= 0) return false; Artir(k, -1); Bildir(); return true; }
        public string BombaTur { get { string t = _bombaTur ?? "nade"; return Esya.Al(t) > 0 ? t : Esya.Al("sis") > 0 ? "sis" : "nade"; } set => _bombaTur = value; }
        /// <summary>Yelek dolu oranı: kendi seviyesinin yüzdesi.</summary>
        public int YelekYuzde { get { if (Yelek > 50) _zirhEn = 100; else if (Yelek <= 0) _zirhEn = 50; return (int)Math.Floor(Yelek / _zirhEn * 100 + .5); } }
        public int YelekSeviye => YelekYuzde == 0 ? 0 : _zirhEn >= 100 ? 3 : 2;
        public int CantaSeviye => Kapasite >= 350 ? 3 : Kapasite >= 250 ? 2 : 1;

        // ---------------------------------------------------------------- ölüm sandığı ve kayıt
        /// <summary>Oyuncunun üzerindekiler (web/sandik.js oyuncuIcerik); ağa giderken türler AgAdi ile çevrilir.</summary>
        public List<(string tur, int adet)> Icerik()
        {
            var L = new List<(string tur, int adet)>(); foreach (var g in Yuva) if (g != null) L.Add(("w_" + g, 1));
            var c = new List<string>(); var t = new List<(string g, int n)>();
            for (int i = 0; i < Mermi.Sayi; i++) { string g = Mermi.Ad[i]; int j = c.IndexOf(Kalibre(g)); if (j < 0) { j = c.Count; c.Add(Kalibre(g)); t.Add((g, Mermi.Deger[i].Yedek)); } var e = t[j]; if (Array.IndexOf(Yuva, g) >= 0) e.g = g; e.n += Mermi.Deger[i].sarjor; t[j] = e; }
            foreach (var e in t) if (e.n > 0) L.Add(("m_" + e.g, e.n));
            for (int i = 0; i < Esya.Sayi; i++) if (Esya.Deger[i] > 0) L.Add((Esya.Ad[i], Esya.Deger[i]));
            for (int i = 0; i < Ekler.Sayi; i++) foreach (var q in Ekler.Deger[i].Deger) L.Add((q, 1));
            foreach (var k in Bosta) L.Add((k, 1));
            for (int i = 0; i < Takili.Sayi; i++) { var d = Takili.Deger[i]; if (d.ana != null) L.Add((d.ana, 1)); if (d.yan) L.Add(("yan", 1)); }
            if (IkizMi && Ikiz != null)
            {
                foreach (var q in Ikiz.ekler.Deger) L.Add((q, 1)); if (Ikiz.durbun.ana != null) L.Add((Ikiz.durbun.ana, 1)); if (Ikiz.durbun.yan) L.Add(("yan", 1));
                int m = L.FindIndex(q => q.tur[0] == 'm' && q.tur != "med" && Kalibre(q.tur.Substring(2)) == Kalibre(Yuva[0])); if (m >= 0) L[m] = (L[m].tur, L[m].adet + Ikiz.mermi); else if (Ikiz.mermi > 0) L.Add(("m_" + Yuva[0], Ikiz.mermi));
            }
            if (Kamuflaj > 0) L.Add((Kamuflaj == 1 ? "kamo_t" : "kamo_y", 1)); if (Yelek > 5) L.Add(("armor", 1)); if (KaskSeviye > 1 && KaskDayanim > 0) L.Add(("helmet" + KaskSeviye, 1));
            return L;
        }

        static Dictionary<string, object> EkSozluk(SiraliTablo<string> e) { var d = new Dictionary<string, object>(); for (int i = 0; i < e.Sayi; i++) d[e.Ad[i]] = e.Deger[i]; return d; }
        static Dictionary<string, object> TkSozluk(DurbunTakimi t) { var d = new Dictionary<string, object>(); if (t.ana != null) d["a"] = t.ana; if (t.yan) d["y"] = 1; return d; }
        /// <summary>Sunucuda saklanan çanta kaydı (web/mac.js 'cnt'): web istemcisiyle aynı alanlar.</summary>
        public Dictionary<string, object> Kaydet()
        {
            var a = new Dictionary<string, object>(); for (int i = 0; i < Mermi.Sayi; i++) a[Mermi.Ad[i]] = new object[] { Mermi.Deger[i].sarjor, Mermi.Deger[i].Yedek };
            var e = new Dictionary<string, object>(); for (int i = 0; i < Esya.Sayi; i++) e[Esya.Ad[i]] = Esya.Deger[i];
            var k = new Dictionary<string, object>(); for (int i = 0; i < Ekler.Sayi; i++) k[Ekler.Ad[i]] = EkSozluk(Ekler.Deger[i]);
            var t = new Dictionary<string, object>(); for (int i = 0; i < Takili.Sayi; i++) t[Takili.Ad[i]] = TkSozluk(Takili.Deger[i]);
            var v = new Dictionary<string, object> { ["s"] = new object[] { Yuva[0], Yuva[1], Yuva[2] }, ["a"] = a, ["g"] = Elde ?? "YOK", ["e"] = e, ["k"] = k, ["d"] = Bosta.ToArray(), ["t"] = t, ["c"] = Etkin };
            if (IkizMi && Ikiz != null) v["z"] = new Dictionary<string, object> { ["i"] = Ikiz.yuva, ["mag"] = Ikiz.mermi, ["ek"] = EkSozluk(Ikiz.ekler), ["tk"] = TkSozluk(Ikiz.durbun) };
            return v;
        }
        static string YeniD(string k) => k == "x2" ? "x3" : k == "holo" ? "kirmizi" : k;
        /// <summary>Süren maça dönüşte sunucudaki kayıttan (web/mac.js geriDon).</summary>
        public void Yukle(Dictionary<string, object> v)
        {
            if (v == null) return; var s = SCJson.L(SCJson.Get(v, "s")); for (int i = 0; i < 3; i++) { string g = s != null && i < s.Count ? s[i] as string : null; Yuva[i] = SilahVeri.Bul(g) != null ? g : null; }
            Mermi.Bosalt(); var a = SCJson.O(SCJson.Get(v, "a")); var en = new Dictionary<string, int>();
            if (a != null)
            {
                foreach (var kv in a) if (SilahVeri.Bul(kv.Key) != null) { var l = SCJson.L(kv.Value); string c = Kalibre(kv.Key); int y = l != null && l.Count > 1 ? SCJson.I(l[1]) : 0; en[c] = Math.Max(en.TryGetValue(c, out int o) ? o : 0, y); }
                foreach (var kv in a) if (SilahVeri.Bul(kv.Key) != null) { var l = SCJson.L(kv.Value); string c = Kalibre(kv.Key); MermiEkle(kv.Key, l != null && l.Count > 0 ? SCJson.I(l[0]) : 0, en[c]); en[c] = 0; }
            }
            foreach (var g in Yuva) if (g != null && Mermi.Al(g) == null) MermiEkle(g, 0, 0);
            var e = SCJson.O(SCJson.Get(v, "e")); if (e != null) foreach (var kv in e) Esya.Koy(kv.Key, SCJson.I(kv.Value));
            Ekler.Bosalt(); _deger.Clear(); var k = SCJson.O(SCJson.Get(v, "k")); if (k != null) foreach (var kv in k) { if (SilahVeri.Bul(kv.Key) == null) continue; EkOku(SCJson.O(kv.Value), EkTab(kv.Key)); if (Mermi.Al(kv.Key) != null) EkDegisti(kv.Key); }
            string el = SCJson.S(SCJson.Get(v, "g")); Elde = Array.IndexOf(Yuva, el) >= 0 ? el : Yuva[0] ?? Yuva[1] ?? Yuva[2];
            Bosta.Clear(); Takili.Bosalt(); YanAcik = false; var d = SCJson.L(SCJson.Get(v, "d")); if (d != null) foreach (var o in d) { string q = YeniD(o as string); if (DurbunMu(q) && q != "kirmizi") Bosta.Add(q); }
            var t = SCJson.O(SCJson.Get(v, "t"));
            if (t != null) foreach (var kv in t) { var b = SilahVeri.Bul(kv.Key); if (b == null || b.ray == null) continue; var o = SCJson.O(kv.Value); string q = YeniD(SCJson.Get(o, "a") as string); if (q != null && q != "kirmizi") { if (Uyar(kv.Key, q)) Takim(kv.Key).ana = q; else if (DurbunMu(q)) Bosta.Add(q); } if (Dogru(SCJson.Get(o, "y"))) { if (Uyar(kv.Key, "yan")) Takim(kv.Key).yan = true; else Bosta.Add("yan"); } }
            Ikiz = null; var z = SCJson.O(SCJson.Get(v, "z"));
            if (IkizMi && z != null) { Ikiz = new IkizDurum { yuva = SCJson.I(SCJson.Get(z, "i")) == 0 ? 0 : 1, mermi = Math.Max(0, Math.Min(200, SCJson.I(SCJson.Get(z, "mag")))) }; EkOku(SCJson.O(SCJson.Get(z, "ek")), Ikiz.ekler); var o = SCJson.O(SCJson.Get(z, "tk")); if (o != null) { Ikiz.durbun.ana = SCJson.Get(o, "a") as string; Ikiz.durbun.yan = Dogru(SCJson.Get(o, "y")); } }
            IkizDuzelt(); Bildir();
        }
        static bool Dogru(object o) => o is bool b ? b : o != null && SCJson.F(o) != 0;
        static void EkOku(Dictionary<string, object> d, SiraliTablo<string> e) { if (d != null) foreach (var kv in d) if (kv.Value is string q && Ganimet.EkYuva(q) == kv.Key) e.Koy(kv.Key, q); }
    }
}
