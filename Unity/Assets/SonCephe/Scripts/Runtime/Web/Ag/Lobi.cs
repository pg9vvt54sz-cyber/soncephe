using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using SonCephe.Map;

namespace SonCephe.Web.Ag
{
    /// <summary>Oyuncunun görünümü: başkaları maçta ve lobide böyle görür (web/game.js kisiYolla).</summary>
    public sealed class KisiSecimi
    {
        public string Ad = "Oyuncu", Karakter = "Can", Silah = "M416";
        /// <summary>Kuşam kodu (web/kusam.js kodla) ve desen kodu (web/desen.js kodla).</summary>
        public string Kusam = "", Desen = "";
        /// <summary>Klavye ve fareyle oynuyor.</summary>
        public bool Bilgisayar;
    }

    public sealed class KlanEtiketi
    {
        public string Ad = "";
        public int Rol;
        public int[] Logo = new int[3];
        internal static KlanEtiketi Coz(object o)
        {
            if (!(o is Dictionary<string, object> d) || !(SCJson.Get(d, "a") is string a) || a.Length == 0) return null;
            var k = new KlanEtiketi { Ad = a.Length > 20 ? a.Substring(0, 20) : a, Rol = d.TryGetValue("r", out var r) && r is double rd && rd >= 0 && rd <= 2 ? (int)rd : 0 };
            if (SCJson.Get(d, "l") is List<object> l) for (int i = 0; i < 3 && i < l.Count; i++) if (l[i] is double v) k.Logo[i] = (int)v;
            return k;
        }
    }

    /// <summary>Takım odasındaki arkadaş (web/game.js sqRead).</summary>
    public sealed class TakimUyesi
    {
        public string Gid, Ad, Karakter, Silah, Kusam, Desen, Ulke, Harita, Mod;
        public int Seviye, Kademe;
        public bool Bilgisayar, Doldur, Hazir, MacaHazir;
        /// <summary>Bağlantısı koptu; bir süre daha takımda görünür.</summary>
        public bool Koptu;
        internal double KopmaMs;
        public KlanEtiketi Klan;
        /// <summary>Lobideki hareketi: [hareket, sayaç] ya da null.</summary>
        public int[] Jest;
    }

    public sealed class TakimDaveti { public string Gid, Ad, Takim; internal bool Yayindan; }
    public sealed class KatilmaIstegi { public string Gid, Ad; internal double Ms; }

    /// <summary>
    /// Lobi: kendi durumumuzun yayını, takım (en çok 4 kişi), davet, katılma isteği, hazır, harita ve kip seçimi (web/game.js, web/takim.js, web/sosyal.js).
    /// Takım liderini sunucu belirler.
    /// </summary>
    public sealed class Lobi
    {
        public const int TakimBoyu = 4;
        public static readonly string[] Haritalar = { "canakkale" };
        /// <summary>Yalnız web sürümünde duran haritalar: takım lideri ya da oda bunları gösterebilir, bu uygulamada oynanmaz.</summary>
        static readonly string[] Kaldirilan = { "ada", "arena", "ambar" };
        static readonly HashSet<string> Uzun = new HashSet<string> { "M416", "AKM", "M16", "AUG", "Groza", "M249", "Uzi", "UMP", "Kar98", "M24", "AWM", "R870" }; // web/silahlar.js UZUN
        static readonly Regex ModKural = new Regex("^(tekli|ikili|manga)1?$", RegexOptions.CultureInvariant);
        const double TakimSuresi = 15 * 60000, KopukSuresi = 200000, IstekSuresi = 25000;

        readonly AgBaglanti ag;
        readonly Hesap hesap;
        readonly Arkadaslar ark;
        readonly IDepo yerel;
        readonly Oda genel;
        Oda takimOda;
        readonly List<TakimUyesi> uyeler = new List<TakimUyesi>(), kopuk = new List<TakimUyesi>();
        readonly HashSet<string> davetli = new HashSet<string>(), yoksay = new HashSet<string>(), atildigim = new HashSet<string>();
        readonly List<TakimDaveti> davetler = new List<TakimDaveti>();
        readonly List<KatilmaIstegi> istekler = new List<KatilmaIstegi>();
        KisiSecimi secim = new KisiSecimi();
        string uid, gid, kisiSon = "", kayitSon = "", bekleyenCikis;
        string harita = "canakkale", mod = "manga";
        bool fpp, doldur = true, hazir, macaHazir = true, macta, kayitOkundu, kayitYolda, liderIlk;
        double kayitMs = double.MaxValue, takimYazMs, donBakMs = double.MaxValue;
        int[] jest;
        const int KayitAbone = 1;

        public event Action Degisti;
        public event Action<TakimDaveti> DavetGeldi;
        /// <summary>Takım liderine: bir oyuncu takıma katılmak istiyor (25 saniye geçerli).</summary>
        public event Action<KatilmaIstegi> IstekGeldi;
        public event Action<string> Bildirim;
        /// <summary>Takım odası değişti (katıldı, ayrıldı): ses odası jetonu yenilenmeli.</summary>
        public event Action TakimDegisti;

        internal Lobi(AgBaglanti ag, Hesap hesap, Arkadaslar ark, IDepo yerel)
        {
            this.ag = ag; this.hesap = hesap; this.ark = ark; this.yerel = yerel;
            genel = new Oda(ag, "") { Acik = true };
            ark.YayinGerek = Yayinla;
            ark.DavetSil = g => davetli.Remove(g);
            ag.Dinle("peers", m => { var r = m["room"].Metin(); if (r.Length == 0) { ark.Lobi(m, uid); DavetBak(); } else if (takimOda != null && takimOda.Ad == r) takimOda.Hepsi(m, uid); });
            ag.Dinle("pd", m => { if (takimOda != null && m["room"].Esit(takimOda.Ad)) takimOda.Fark(m, uid); });
            ag.Dinle("snap", Kayit);
            ag.Kisi = () => { SecimProfilden(); return KisiVeri(); };
        }

        public static bool HaritaMi(string h) => Array.IndexOf(Haritalar, h) >= 0;

        // ---------------------------------------------------------------- seçimler
        public string Harita { get => harita; set { if (HaritaMi(value) && value != harita) { harita = value; TakimYayin(); Degisti?.Invoke(); } } }
        /// <summary>"tekli", "ikili" ya da "manga".</summary>
        public string Mod { get => mod; set { if (ModKural.IsMatch(value ?? "") && !value.EndsWith("1", StringComparison.Ordinal) && value != mod) { mod = value; TakimYayin(); Degisti?.Invoke(); } } }
        /// <summary>Birinci şahıs kipi.</summary>
        public bool Fpp { get => fpp; set { if (value != fpp) { fpp = value; TakimYayin(); Degisti?.Invoke(); } } }
        /// <summary>Eksik takım yabancı oyuncuyla tamamlansın.</summary>
        public bool Doldur { get => doldur; set { if (value != doldur) { doldur = value; TakimYayin(); Degisti?.Invoke(); } } }
        public string ModKodu => mod + (fpp ? "1" : "");
        /// <summary>Hazır düğmesi (takım üyeleri görür).</summary>
        public bool Hazir { get => hazir; set { if (value != hazir) { hazir = value; TakimYayin(); Degisti?.Invoke(); } } }
        /// <summary>Oyun içeriği yüklendi ve lobideyiz: sunucu takımı ancak herkes böyleyken maça sokar.</summary>
        public bool MacaHazir { get => macaHazir; set { if (value != macaHazir) { macaHazir = value; TakimYayin(); } } }

        /// <summary>Maç açılıp kapandıkça oyun bildirir.</summary>
        public bool Macta
        {
            get => macta;
            set
            {
                if (value == macta) return;
                macta = value;
                TakimYayin();
                Yayinla();
                if (!macta && bekleyenCikis != null) { var y = bekleyenCikis; bekleyenCikis = null; TakimdanAyril(); Bildirim?.Invoke(y); } // maçtayken atıldıysa lobiye dönünce uygulanır
            }
        }

        bool secimYazildi;
        /// <summary>Oyun seçimini bildirene kadar profildeki ad, karakter ve silah kullanılır.</summary>
        void SecimProfilden()
        {
            if (secimYazildi) return;
            var p = hesap.Profil;
            if (p.Ad.Length > 0) secim.Ad = p.Ad; else if (hesap.Bilgi != null && hesap.Bilgi.Ad.Length > 0) secim.Ad = hesap.Bilgi.Ad;
            if (p.Karakter.Length > 0) secim.Karakter = p.Karakter;
            if (p.Silah != null && Uzun.Contains(p.Silah)) secim.Silah = p.Silah;
        }
        public void SecimYaz(KisiSecimi k) { secim = k ?? new KisiSecimi(); secimYazildi = k != null; if (!Uzun.Contains(secim.Silah)) secim.Silah = "M416"; KisiYolla(); TakimYayin(); }
        public KisiSecimi Secim => secim;
        /// <summary>Lobide yapılan hareketi takıma gösterir.</summary>
        public void JestYap(int hareket) { jest = new[] { hareket, (jest == null ? 0 : jest[1]) + 1 }; TakimYayin(); }

        // ---------------------------------------------------------------- takım
        public string TakimKodu => takimOda == null ? null : takimOda.Ad.Substring(6);
        public string Lider { get; private set; }
        public bool BenLider => takimOda == null || Lider == gid;
        public IReadOnlyList<TakimUyesi> Uyeler => uyeler;
        /// <summary>Bağlantısı kopan ama henüz takımdan düşmeyen üyeler.</summary>
        public IReadOnlyList<TakimUyesi> KopukUyeler => kopuk;
        public int KisiSayisi => 1 + (takimOda == null ? 0 : uyeler.Count);
        public IReadOnlyList<TakimDaveti> Davetler => davetler;
        public IReadOnlyList<KatilmaIstegi> Istekler => istekler;

        /// <summary>Çevrim içi oyuncuyu takıma davet eder; takım yoksa kurar. Sunucu yalnız arkadaşı ya da bugün birlikte oynananı kabul eder (sunucu/sosyal.js); ötekilere AgHata döner.</summary>
        public async Task DavetEt(string g)
        {
            if (ark.Arkadas(g) && !ark.Cevrimici.ContainsKey(g)) throw new AgHata("yok", "Arkadaşın şu an çevrim içi değil");
            if (takimOda == null) TakimaKatil(AgArac.TakimKodu(), gid);
            if (KisiSayisi >= TakimBoyu) throw new AgHata("dolu", "Takım dolu (4 kişi)");
            // Sunucu daveti takım üyeliğine bakarak iletir: odaya katılma iletisi aynı hattan önce gitti
            await ag.Istek(Ileti.Yeni("yz").Ek("is", "davet").Ek("gid", g));
            davetli.Add(g);
            Yayinla();
            Degisti?.Invoke();
        }

        public void DavetYanitla(TakimDaveti d, bool kabul)
        {
            davetler.Remove(d);
            if (kabul) TakimaKatil(d.Takim, d.Gid); else yoksay.Add(d.Gid + ":" + d.Takim);
            Degisti?.Invoke();
        }

        /// <summary>Başka bir oyuncunun takımına katılma isteği; takım lideri yanıtlar.</summary>
        public async Task KatilmaIste(string g) => await ag.Istek(Ileti.Yeni("yz").Ek("is", "istek").Ek("gid", g));

        public async Task IstekYanitla(KatilmaIstegi i, bool kabul)
        {
            istekler.Remove(i);
            Degisti?.Invoke();
            await ag.Istek(Ileti.Yeni("yz").Ek("is", "istekY").Ek("gid", i.Gid).Ek("ok", kabul));
        }

        public async Task LiderlikDevret(string g) => await ag.Istek(Ileti.Yeni("yz").Ek("is", "devret").Ek("gid", g));
        public async Task TakimdanCikar(string g) => await ag.Istek(Ileti.Yeni("yz").Ek("is", "at").Ek("gid", g));

        public void TakimaKatil(string kod, string lider)
        {
            if (!LobiKisi.TakimMi(kod)) throw new ArgumentException("takım kodu");
            if (TakimKodu == kod) return;
            Birak();
            takimOda = new Oda(ag, "takim-" + kod);
            takimOda.Degisti += TakimOku;
            Lider = lider;
            liderIlk = false;
            davetler.RemoveAll(d => d.Takim == kod);
            takimOda.Katil();
            TakimYayin();
            Yayinla();
            TakimDegisti?.Invoke();
            Degisti?.Invoke();
        }

        public void TakimdanAyril()
        {
            yerel.Sil("sc_sonTakim");
            if (takimOda == null) return;
            Birak();
            Yayinla();
            TakimDegisti?.Invoke();
            Degisti?.Invoke();
        }

        void Birak()
        {
            donBakMs = double.MaxValue;
            takimYazMs = 0;
            hazir = false;
            davetli.Clear();
            uyeler.Clear();
            kopuk.Clear();
            Lider = null;
            var o = takimOda;
            takimOda = null;
            if (o != null) { o.Degisti -= TakimOku; o.Ayril(); }
        }

        // ---------------------------------------------------------------- yayın
        Dictionary<string, object> KisiVeri() => new Dictionary<string, object>
        {
            ["n"] = Profil.AdTemiz(secim.Ad), ["ch"] = secim.Karakter, ["w"] = secim.Silah, ["eq"] = secim.Kusam, ["ds"] = secim.Desen, ["pc"] = secim.Bilgisayar ? 1 : 0
        };

        int kademeSon = -1;
        /// <summary>Takımdayken rütbe değişince arkadaşların gördüğü rozet, çerçeve ve ünvan da yenilenir.</summary>
        internal void RutbeYolla() { if (gid != null && kademeSon != hesap.Profil.Kademe) TakimYayin(); }

        void KisiYolla()
        {
            var k = KisiVeri();
            var s = JsonYaz.Yaz(k) + "|" + hesap.Profil.Kademe;   // rütbe değişince de yollanır: sunucu takıma bu iletideki anın rütbesini gösterir
            if (s == kisiSon || !ag.Bagli) return;
            kisiSon = s; kademeSon = hesap.Profil.Kademe;
            var i = Ileti.Yeni("kisi");
            foreach (var x in k) i.Nesne(x.Key, x.Value);
            ag.Gonder(i);
        }

        void TakimYayin()
        {
            KisiYolla();
            if (takimOda == null) return;
            takimOda.Yaz("hz", macaHazir && !macta ? (object)1 : null);
            takimOda.Yaz("je", jest);
            takimOda.Yaz("u", new Dictionary<string, object>
            {
                ["gid"] = gid, ["n"] = Profil.AdTemiz(secim.Ad), ["lv"] = hesap.Profil.Seviye, ["ch"] = secim.Karakter, ["w"] = secim.Silah, ["eq"] = secim.Kusam, ["ds"] = secim.Desen,
                ["kd"] = hesap.Profil.Kademe, ["pc"] = secim.Bilgisayar ? 1 : 0, ["hr"] = harita, ["md"] = ModKodu, ["ot"] = doldur ? 1 : 0, ["hd"] = hazir ? 1 : 0
            });
            takimOda.Yayinla();
        }

        Dictionary<string, object> Yayin()
        {
            var o = new Dictionary<string, object> { ["gid"] = gid, ["n"] = Profil.AdTemiz(secim.Ad), ["lv"] = hesap.Profil.Seviye };
            ark.Yayin(o);
            var inv = new List<object>();
            foreach (var g in davetli) if (inv.Count < 8) inv.Add(g);
            o["inv"] = inv;
            o["sq"] = TakimKodu;
            o["kd"] = hesap.Profil.Kademe;
            o["cr"] = Kademe.CerceveGor(hesap.Profil);
            o["pc"] = secim.Bilgisayar ? 1 : 0;
            o["ul"] = hesap.Bilgi == null ? "" : hesap.Bilgi.Ulke;
            return o;
        }

        /// <summary>Lobi durumunu ve değiştiyse kalıcı kaydı yollar (web/game.js pubNow).</summary>
        internal void Yayinla()
        {
            if (gid == null || !ag.Bagli) return;
            var o = Yayin();
            string k = JsonYaz.Yaz(o);
            var sc = new Dictionary<string, object>(o) { ["st"] = macta ? "mac" : "lobi" };
            genel.Yaz("sc", sc);
            genel.Yayinla();
            if (kayitOkundu && !kayitYolda && k != kayitSon) KayitYaz(o, k); // önce kendi kaydımız okunur: yeni cihaz eskisini ezmesin
        }

        async void KayitYaz(Dictionary<string, object> o, string k)
        {
            kayitYolda = true;
            kayitSon = k;
            o["nt"] = hesap.Profil.Sayi("adT");
            o["t"] = Math.Floor(AgSaat.Simdi);
            try { await ag.Istek(Ileti.Yeni("set").Ek("path", "oyuncular/" + uid).Nesne("data", o)); }
            catch (AgHata h) { if (h.Belirsiz) kayitSon = ""; else ag.Gunluk?.Invoke("lobi kaydı: " + h.Message); }
            kayitYolda = false;
            if (ag.Bagli && gid != null && kayitSon.Length > 0 && JsonYaz.Yaz(Yayin()) != kayitSon) Yayinla();
        }

        void Kayit(JsonDeger m)
        {
            if (m["id"].Tam() != KayitAbone) return;
            if (!kayitOkundu)
                foreach (var d in m["docs"])
                    if (d["id"].Esit(uid))
                    {
                        double nt = d["data"]["nt"].Sayi(); // ad en son hangi cihazda değiştiyse o geçerlidir
                        if (nt > hesap.Profil.Sayi("adT") && d["data"]["n"].Var) { hesap.Profil.Ham["adT"] = nt; hesap.Profil.Yaz("name", Profil.AdTemiz(d["data"]["n"].Metin())); }
                    }
            bool ilk = !kayitOkundu;
            kayitOkundu = true;
            kayitMs = double.MaxValue;
            ark.Kayitlar(m, uid);
            if (ilk) Yayinla();
        }

        // ---------------------------------------------------------------- takım odası
        static string M(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) ? v as string ?? "" : "";
        static double S(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) ? v is double x ? x : v is bool b && b ? 1 : 0 : 0;

        void TakimOku()
        {
            uyeler.Clear();
            foreach (var e in takimOda.Esler.Values)
            {
                if (uyeler.Count >= TakimBoyu - 1) break;
                if (!(e.Veri.TryGetValue("u", out var uo) && uo is Dictionary<string, object> u)) continue;
                string g = M(u, "gid");
                if (!LobiKisi.GidMi(g) || g == gid || e.Uid != null && AgArac.GidOf(e.Uid) != g) continue;
                var md = M(u, "md");
                var hr = M(u, "hr");
                var w = M(u, "w");
                var eq = M(u, "eq");
                int[] je = null;
                if (e.Veri.TryGetValue("je", out var jo) && jo is List<object> jl && jl.Count == 2 && jl[0] is double j0 && jl[1] is double j1) je = new[] { (int)j0, (int)j1 };
                uyeler.Add(new TakimUyesi
                {
                    Gid = g, Ad = Profil.AdTemiz(M(u, "n")), Seviye = (int)AgArac.Kistir(S(u, "lv"), 1, 999), Karakter = M(u, "ch"), Silah = Uzun.Contains(w) ? w : "M416",
                    Kusam = eq.Length > 200 ? eq.Substring(0, 200) : eq, Desen = M(u, "ds"), Kademe = Kademe.Duz(S(u, "kd")), Klan = KlanEtiketi.Coz(SCJson.Get(u, "kl")), Bilgisayar = S(u, "pc") != 0,
                    Ulke = LobiKisi.UlkeDuz(M(u, "ul")), Harita = HaritaMi(hr) || Array.IndexOf(Kaldirilan, hr) >= 0 ? hr : "canakkale", Mod = ModKural.IsMatch(md) ? md : "", Doldur = S(u, "ot") != 0, Hazir = S(u, "hd") != 0,
                    MacaHazir = S(e.Veri, "hz") != 0, Jest = je
                });
            }
            kopuk.RemoveAll(k => uyeler.Exists(u => u.Gid == k.Gid));
            bool davetBitti = false;
            foreach (var u in uyeler) davetBitti |= davetli.Remove(u.Gid); // katılan kişinin daveti biter
            if (davetBitti) Yayinla();
            if (uyeler.Count > 0 && donBakMs < double.MaxValue) { donBakMs = double.MaxValue; Bildirim?.Invoke("Takımına geri döndün"); }
            TakimYaz();
            Degisti?.Invoke();
        }

        /// <summary>Takımdayken harita, kip ve bakış açısı liderin seçimidir.</summary>
        public string GecerliHarita { get { var l = BenLider ? null : uyeler.Find(u => u.Gid == Lider); return l != null ? l.Harita : harita; } }
        public string GecerliMod { get { var l = BenLider ? null : uyeler.Find(u => u.Gid == Lider); return l != null && l.Mod.Length > 0 ? l.Mod : ModKodu; } }

        void TakimYaz()
        {
            if (takimOda == null || !(uyeler.Count > 0 || Lider == gid) || takimYazMs > 0 && AgSaat.Ms - takimYazMs < 20000) return;
            takimYazMs = AgSaat.Ms;
            yerel.Yaz("sc_sonTakim", JsonYaz.Yaz(new Dictionary<string, object> { ["g"] = gid, ["c"] = TakimKodu, ["l"] = Lider ?? "", ["t"] = Math.Floor(AgSaat.Simdi) }));
        }

        /// <summary>Uygulama kapanıp açıldıysa 15 dakika içinde aynı takıma dönülür; takım dağılmışsa sessizce vazgeçilir.</summary>
        void TakimaDon()
        {
            var s = yerel.Oku("sc_sonTakim");
            if (string.IsNullOrEmpty(s) || takimOda != null || macta) return;
            Dictionary<string, object> o;
            try { o = SCJson.Parse(s) as Dictionary<string, object>; } catch (Exception) { return; }
            if (o == null || M(o, "g") != gid || !LobiKisi.TakimMi(M(o, "c")) || AgSaat.Simdi - S(o, "t") > TakimSuresi) return;
            TakimaKatil(M(o, "c"), M(o, "l"));
            donBakMs = AgSaat.Ms + 3000;
        }

        void DavetBak()
        {
            atildigim.RemoveWhere(k => { var v = ark.Kisi(k.Substring(0, 9)); return v == null || !v.Cevrimici || v.Takim != k.Substring(10) || !v.Inv.Contains(gid); }); // yeni davet yeniden sorulur
            bool degisti = davetler.RemoveAll(d => { var v = ark.Kisi(d.Gid); return d.Yayindan && (v == null || !v.Cevrimici || v.Takim != d.Takim || !v.Inv.Contains(gid)); }) > 0;
            foreach (var v in ark.Cevrimici.Values)
            {
                if (v.Takim == null || v.Takim == TakimKodu || !v.Inv.Contains(gid) || !ark.Arkadas(v.Gid)) continue;
                string k = v.Gid + ":" + v.Takim;
                if (yoksay.Contains(k) || atildigim.Contains(k)) continue;
                degisti |= DavetEkle(v.Gid, v.Ad, v.Takim, true);
            }
            if (degisti) Degisti?.Invoke();
        }

        bool DavetEkle(string g, string ad, string takim, bool yayindan)
        {
            var e = davetler.Find(d => d.Gid == g && d.Takim == takim);
            if (e != null) return false;
            davetler.RemoveAll(d => d.Gid == g);
            e = new TakimDaveti { Gid = g, Ad = ad, Takim = takim, Yayindan = yayindan };
            davetler.Add(e);
            DavetGeldi?.Invoke(e);
            return true;
        }

        /// <summary>sosyal.js 'yz' iletilerinin takım bölümü. İşlenmediyse false.</summary>
        internal bool Yz(JsonDeger m)
        {
            string g = m["g"].Metin(), n = Profil.AdTemiz(m["n"].Metin());
            switch (m["k"].Metin())
            {
                case "davet":
                    if (LobiKisi.TakimMi(m["sq"].Metin()) && m["sq"].Metin() != TakimKodu) { yoksay.Remove(g + ":" + m["sq"].Metin()); DavetEkle(g, n, m["sq"].Metin(), false); }
                    break;
                case "istek":
                    if (istekler.Exists(i => i.Gid == g)) break;
                    var ist = new KatilmaIstegi { Gid = g, Ad = n, Ms = AgSaat.Ms };
                    istekler.Add(ist);
                    IstekGeldi?.Invoke(ist);
                    break;
                case "istekRed": if (!macta) Bildirim?.Invoke(n + " katılma isteğini kabul etmedi"); break;
                case "istekOk": if (!macta && LobiKisi.TakimMi(m["sq"].Metin())) TakimaKatil(m["sq"].Metin(), g); break;
                case "lider":
                    if (takimOda == null) break;
                    if (Lider != g)
                    {
                        Lider = g;
                        if (liderIlk || !m["sus"].Evet)
                        {
                            var l = uyeler.Find(u => u.Gid == g);
                            Bildirim?.Invoke(g == gid ? "Takım lideri artık sensin" : "Yeni takım lideri: " + (l != null ? l.Ad : "takım arkadaşın"));
                        }
                    }
                    liderIlk = true;
                    break;
                case "atildi":
                case "girilmedi":
                {
                    string neden = m["k"].Esit("atildi") ? (m["n"].Var ? n : "Oda sahibi") + " seni odadan çıkardı"
                        : m["neden"].Esit("dolu") ? "Takım dolu (4 kişi)" : "Oda sahibi seni yeniden davet etmeden bu takıma giremezsin";
                    string oda = m["oda"].Metin().Replace("takim-", "");
                    if (oda.Length > 0 && TakimKodu != oda) break;
                    foreach (var v in ark.Cevrimici.Values) if (v.Takim != null && v.Takim == TakimKodu && v.Inv.Contains(gid)) atildigim.Add(v.Gid + ":" + v.Takim);
                    if (macta) { bekleyenCikis = neden; break; }
                    TakimdanAyril();
                    Bildirim?.Invoke(neden);
                    break;
                }
                case "kop":
                {
                    var u = uyeler.Find(x => x.Gid == g);
                    if (u == null) break;
                    u.Koptu = true;
                    u.Jest = null;
                    u.KopmaMs = AgSaat.Ms;
                    uyeler.Remove(u);
                    kopuk.RemoveAll(x => x.Gid == g);
                    kopuk.Add(u);
                    break;
                }
                case "kopbit": kopuk.RemoveAll(x => x.Gid == g); break;
                case "cikti":
                    kopuk.RemoveAll(x => x.Gid == g);
                    davetli.Remove(g);
                    Yayinla();
                    if (Lider != gid) Bildirim?.Invoke(n + " odadan çıkarıldı");
                    break;
                default: return false;
            }
            Degisti?.Invoke();
            return true;
        }

        // ---------------------------------------------------------------- bağlantı
        internal void Hosgeldin(string uid_, string gid_)
        {
            bool ilk = gid != gid_;
            uid = uid_;
            gid = gid_;
            if (ilk) { kayitOkundu = false; kayitSon = ""; }
            kisiSon = JsonYaz.Yaz(KisiVeri()); // 'hello' ile gitti
            genel.Baglandi();
            takimOda?.Baglandi();
            ag.Gonder(Ileti.Yeni("sub").Ek("id", KayitAbone).Ek("coll", "oyuncular"));
            if (!kayitOkundu) kayitMs = AgSaat.Ms + 10000;
            Yayinla();
            if (ilk) TakimaDon();
            else if (takimOda != null) TakimYayin();
        }

        internal void Koptu() { Degisti?.Invoke(); }

        internal void Cikis()
        {
            Birak();
            gid = uid = null;
            kisiSon = kayitSon = "";
            kayitOkundu = false;
            davetler.Clear();
            istekler.Clear();
            yoksay.Clear();
            atildigim.Clear();
        }

        internal void Guncelle()
        {
            double ms = AgSaat.Ms;
            genel.Guncelle();
            takimOda?.Guncelle();
            if (ms > kayitMs) { kayitMs = double.MaxValue; kayitOkundu = true; Yayinla(); }
            if (kopuk.Count > 0 && kopuk.RemoveAll(k => ms - k.KopmaMs > KopukSuresi) > 0) Degisti?.Invoke();
            if (istekler.Count > 0 && istekler.RemoveAll(i => ms - i.Ms > IstekSuresi) > 0) Degisti?.Invoke();
            if (ms > donBakMs) { donBakMs = double.MaxValue; if (uyeler.Count == 0 && kopuk.Count == 0) TakimdanAyril(); }
        }
    }
}
