using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Maç geçmişi (web/sayfalar.js gecmis): takım sırası, mod, sıralama, etkisiz, puan ve değerlendirme; satıra dokununca ayrıntılar açılır.</summary>
    public sealed class MacGecmisiEkrani : TasarimEkrani
    {
        /// <summary>null: kendi geçmişim.</summary>
        public OyuncuProfili baska; int ac = -1;
        public override Konu Konular => baska == null ? Konu.Hesap : Konu.Yok;
        static double S(Dictionary<string, object> h, string k, double yok = 0) => h.TryGetValue(k, out var v) ? v is double d ? d : v is int i ? i : v is long l ? l : v is bool b ? b ? 1 : 0 : yok : yok;
        static string M(Dictionary<string, object> h, string k) => h.TryGetValue(k, out var v) && v is string s ? s : "";
        static string HaritaAd(string k) { switch (k) { case "canakkale": return "Çanakkale"; case "ada": return "Karayel Adası"; case "vadi": return "Yeşil Vadi"; case "arena": return "Kum Kale"; case "ambar": return "Ambar"; } return "Eski harita"; }
        static string TurAd(int n) => n == 1 ? "Tekli" : n == 2 ? "İkili" : n == 8 ? "Arena 8v8" : "4’lü";
        /// <summary>Sıralamanın takım sayısına oranı.</summary>
        public static string Derece(Dictionary<string, object> h) { double boy = S(h, "boy"), n = S(h, "takim"), yer = S(h, "place"); if (n <= 0) n = boy > 0 ? Math.Ceiling(100 / boy) : 100; double o = (yer - 1) / Math.Max(1, n - 1); return S(h, "won") != 0 || yer == 1 ? "SSS" : o <= .08 ? "SS" : o <= .2 ? "S" : o <= .4 ? "A" : o <= .7 ? "B" : "C"; }
        /// <summary>O maçta gerçekten yapılanlar.</summary>
        public static (string ad, int renk) Unvan(Dictionary<string, object> h) { double k = S(h, "kills"); return S(h, "won") != 0 ? ("Son Cephe Galibi", 3) : k >= 10 ? ("Avcı", 3) : k >= 5 ? ("Keskin Göz", 2) : S(h, "kal") > 0 ? ("Can Dostu", 2) : S(h, "dmg") >= 500 ? ("Ağır Ateş", 2) : S(h, "surv") >= 1200 ? ("Dayanıklı", 2) : k > 0 ? ("Çarpışan", 1) : ("Gözcü", 1); }

        /// <summary>Tasarımdaki sütun ortaları (panonun solundan, pano eni 1706); Mod sola yaslıdır.</summary>
        const float PanoEn = 1706; const float Satir = 108;
        public override Dugum Ciz()
        {
            Olc(); var L = (baska != null ? baska.Ham.TryGetValue("history", out var hv) ? hv : null : A.Profil.Al("history")) as List<object> ?? new List<object>(); float x0 = Math.Max(X0 - 22, 20), pw = Math.Min(X1, W - 20) - x0, ph = H - 155 - Math.Max(75, Y.GA / u + 4), q = pw / PanoEn, fs = Math.Min(1, q * 1.03f);
            Dugum Orta(Dugum d, float cx, float en, float boy, float y = 0) => Dugum.Satir(d).Ortala().En(en * u).Boy(boy * u).Mutlak(y * u, float.NaN, float.NaN, (cx * q - en / 2) * u);
            var bas = new Dugum().Boy(59 * u).Kucul(0).KenarA(1, "rgba(217,190,140,.75)").Zemin("rgba(6,40,40,.55)"); foreach (var (b, cx) in new[] { ("Takım sırası", 156f), ("Sıralama", 731f), ("Etkisiz", 902f), ("Puan", 1123f), ("Değerlendirme", 1447f) }) bas.Ekle(Orta(T(b, 34).Lh(1), cx, 300, 58)); bas.Ekle(Dugum.Satir(T("Mod", 34).Lh(1)).Diz(Hiza.Orta).Boy(58 * u).Mutlak(0, float.NaN, float.NaN, 320 * q * u));
            var G = Dugum.Sutun().Kaydir("gL").Dolu(); int no = 0;
            if (L.Count == 0) G.Ekle(T(baska != null ? baska.Gizli ? "Bu oyuncu maç geçmişini gizledi." : "Bu oyuncunun kayıtlı maçı yok." : "Henüz maç yok. İlk maçını oynayınca sonucu burada görünür.", 31, Krem, Tip.C6).YOrta().Dis(200 * u, 30 * u, 0, 30 * u));
            foreach (var o in L)
            {
                if (!(o is Dictionary<string, object> h)) continue; int n = no++; bool acik = ac == n; string de = Derece(h); var (ua, ur) = Unvan(h); int boy = (int)S(h, "boy"), yer = (int)S(h, "place"), kn = h.ContainsKey("kp") && h["kp"] is double kp0 ? (int)S(h, "kn", Kademe.No((int)kp0)) : -1, kpd = (int)S(h, "kpd"); string hr = M(h, "hr");
                string dz = de == "A" ? "linear-gradient(90deg,#e2a437,#f5c85c)" : de == "B" ? "linear-gradient(90deg,#b9bdbf,#dfe2e3)" : de == "C" ? "linear-gradient(90deg,#9da1a3,#d3d6d7)" : "linear-gradient(90deg,#ffe11c,#ffd000)", sz = de == "B" || de == "C" ? null : de == "A" ? "linear-gradient(90deg,rgba(58,46,16,.5),rgba(52,42,18,.62) 45%,rgba(20,30,24,.25))" : "linear-gradient(90deg,rgba(74,54,12,.7),rgba(66,50,18,.72) 45%,rgba(20,30,24,.25))";
                bool bir = yer == 1 || S(h, "won") != 0; Dugum Defne(float sol, float kx) => Dugum.Res("Arayuz/Lobi/tas_defne", Sigdir.Doldur).Kesit(kx, 0, .5f, 1 / 3f).En(42 * u).Boy(72 * u).Mutlak(25 * u, float.NaN, float.NaN, (177 * q + sol) * u);
                string altYazi = (boy > 0 ? hr == "ambar" ? "4v4" : TurAd(boy) + (M(h, "rm").EndsWith("1", StringComparison.Ordinal) ? " · 1. Şahıs" : "") : "Tekli") + " · " + HaritaAd(hr); const string gri = "#aaa79d";
                int md = ur == 3 && S(h, "won") != 0 ? 1 : ur >= 2 ? 0 : 2; float mw = md == 1 ? 100 : 80, re = Math.Max(104, ua.Length * 10.4f + mw * .44f + 14), top = mw * .62f + re; var s = new Dugum().Boy(Satir * u).Kucul(0).Zemin(acik ? "rgba(255,190,80,.13)" : sz).Ekle(
                    Dugum.Yaz(de, 33 * u, Tip.C7, "#15140a").Lh(1).Tek().YOrta().Ic(0, 20 * u, 0, 10 * u).En(95 * u).Boy(32 * u).Lh(1).Zemin(dz).Cokgen((w, hh) => new[] { 0, 0, w, 0, w - 21 * u, hh, 0, hh }).Mutlak(9 * u, float.NaN, float.NaN, 31 * q * u), bir ? Defne(-66, 0) : null, bir ? Defne(24, .5f) : null,
                    Orta(T("#" + yer, bir ? 48 : 56, "#ffdc2e").Lh(1), 177, 190, 72, 24),
                    Dugum.Sutun(T("Klasik Mod" + (kn >= 0 ? " (Dereceli)" : ""), 34), T(altYazi, 27.5f, gri, Tip.C6), T(M(h, "d"), 27.5f, gri, Tip.C6)).Dagit(Dagit.Orta).Boy(Satir * u).En(355 * u).Mutlak(0, float.NaN, float.NaN, 300 * q * u),
                    Orta(T("#" + (S(h, "kisi") > 0 ? (int)S(h, "kisi") : yer), 44).Lh(1), 737, 160, Satir), Orta(T(((int)S(h, "kills")).ToString(), 44).Lh(1), 902, 140, Satir));
                if (kn >= 0) s.Ekle(Orta(Oge.Rozet(kn, 66 * fs * u, false), 1036 - (1 - fs) * 60, 66, 66, 10), Orta(T(Kademe.Ad(kn), Math.Min(34, 400f / Kademe.Ad(kn).Length) * fs).Lh(1), 1170, 230, 42, 12), Orta(Dugum.Yaz(35 * fs * u, Tip.C7, Krem, Dugum.P(Kit.Sayi(S(h, "kp")) + " "), Dugum.P($"({(kpd < 0 ? "−" : "+")}{Math.Abs(kpd)})", kpd < 0 ? "#ff7a5e" : "#a6ee35")).Lh(1).Tek(), 1145, 250, 42, 55));
                else s.Ekle(Orta(T("Derecesiz", 35).Lh(1), 1129, 230, 42, S(h, "uc") > 0 ? 12 : 33), S(h, "uc") > 0 ? Orta(T($"+{(int)S(h, "uc")} UC", 32, "#ffd23c").Lh(1), 1129, 230, 42, 55) : null);
                // madalya ve şerit birlikte ortalanır
                s.Ekle(Orta(new Dugum().En(top * u).Boy(84 * u).Ekle(Dugum.Satir(Dugum.Yaz(ua, 26.5f * u, Tip.C7, "#17130a").Lh(1).Tek()).Ortala().En(re * u).Boy(43 * u).Ic(0, 4 * u, 0, mw * .42f * u).Zemin(md == 2 ? "linear-gradient(#e6e8ea,#a9adb0)" : "linear-gradient(#ffd766,#e3a92c)").Kenar(1, md == 2 ? "#f5f6f7" : "#ffe9a0").Mutlak(21 * u, 0), Dugum.Res("Arayuz/Lobi/tas_madalya", Sigdir.Doldur).Kesit(md / 3f, 0, 1 / 3f, 1).En(mw * 1.08f * u).Boy(mw * .97f * u).Mutlak((42 - mw * .485f) * u, float.NaN, float.NaN, -2 * u)), 1418, 300, 84, 12),
                    Dugum.Satir(Dugum.Sim("lb_cift", 36 * u, "#f0cd7c").Don(acik ? 90 : 0)).Ortala().En(56 * u).Boy(Satir * u).Mutlak(0, 18 * u));
                Dugum I(string a, string b) => Dugum.Yaz(28 * u, Tip.C6, "#b9bdb8", Dugum.P(a + "  "), Dugum.P(b, "#fff", 30 * u, Tip.C7)).Lh(1.3f).Tek(); Dugum D = null;
                if (acik) { int sn = (int)Math.Round(S(h, "surv")); D = Dugum.Satir(I("Hasar", Kit.Sayi(S(h, "dmg"))), I("Hayatta kalma", sn / 60 + ":" + (sn % 60).ToString("00")), h.ContainsKey("kal") ? I("Kaldırdığın arkadaş", ((int)S(h, "kal")).ToString()) : null, S(h, "takim") > 0 ? I("Takım sayısı", ((int)S(h, "takim")).ToString()) : null, S(h, "g") > 0 ? I("Gerçek oyuncu", ((int)S(h, "g")).ToString()) : null, S(h, "g") > 0 ? I("Bot", ((int)S(h, "b")).ToString()) : null, h.ContainsKey("uc") ? I("Kazanılan UC", ((int)S(h, "uc")).ToString()) : null, I("Sonuç", S(h, "won") != 0 ? "Zafer" : S(h, "ber") != 0 ? "Berabere" : "Elendin")).Sar().Bosluk(44 * u, 10 * u).Ic(12 * u, 90 * u, 14 * u, 300 * q * u).Zemin("rgba(0,0,0,.3)").KenarU(1, "rgba(217,190,140,.3)"); }
                G.Ekle(Dugum.Sutun(s, D).Kucul(0).KenarA(1, "rgba(217,190,140,.6)").Tikla(() => { ac = ac == n ? -1 : n; Yenile(); }).Ad("mac:" + n));
            }
            var p = Koy(Pano(32, false), x0, 155, pw, ph).Ekle(Dugum.Sutun(bas, new Dugum().Esne().BoyAz(0).Ekle(G)).Mutlak(0, 42 * u, 22 * u, 17 * u), Koy(KaydirmaCubugu(G), pw - 25, 72, 8, ph - 72 - 36));
            return new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_gecmis"), UstSerit("Maç Geçmişi"), p);
        }
    }
}
