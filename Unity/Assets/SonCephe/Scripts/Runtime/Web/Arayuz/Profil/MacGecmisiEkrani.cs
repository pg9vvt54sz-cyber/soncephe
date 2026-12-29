using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Maç geçmişi (web/sayfalar.js gecmis): takım sırası, mod, sıralama, etkisiz, puan ve değerlendirme; satıra dokununca ayrıntılar açılır.</summary>
    public sealed class MacGecmisiEkrani : OyunEkrani
    {
        /// <summary>null: kendi geçmişim.</summary>
        public OyuncuProfili baska; int ac = -1;
        public override Konu Konular => baska == null ? Konu.Hesap : Konu.Yok;
        static double S(Dictionary<string, object> h, string k, double yok = 0) => h.TryGetValue(k, out var v) ? v is double d ? d : v is int i ? i : v is long l ? l : v is bool b ? b ? 1 : 0 : yok : yok;
        static string M(Dictionary<string, object> h, string k) => h.TryGetValue(k, out var v) && v is string s ? s : "";
        static string HaritaAd(string k) { switch (k) { case "canakkale": return "Çanakkale"; case "ada": return "Karayel Adası"; case "vadi": return "Yeşil Vadi"; case "arena": return "Kum Kale"; case "ambar": return "Ambar"; } return "Eski harita"; }
        static string TurAd(int n) => n == 1 ? "Tekli" : n == 2 ? "İkili" : n == 8 ? "Arena 8v8" : "4’lü";
        static readonly float[] Sut = { 14, 25, 11, 10, 17, 17, 6 };
        /// <summary>Sıralamanın takım sayısına oranı.</summary>
        public static string Derece(Dictionary<string, object> h) { double boy = S(h, "boy"), n = S(h, "takim"), yer = S(h, "place"); if (n <= 0) n = boy > 0 ? Math.Ceiling(100 / boy) : 100; double o = (yer - 1) / Math.Max(1, n - 1); return S(h, "won") != 0 || yer == 1 ? "SSS" : o <= .08 ? "SS" : o <= .2 ? "S" : o <= .4 ? "A" : o <= .7 ? "B" : "C"; }
        /// <summary>O maçta gerçekten yapılanlar.</summary>
        public static (string ad, int renk) Unvan(Dictionary<string, object> h) { double k = S(h, "kills"); return S(h, "won") != 0 ? ("Son Cephe Galibi", 3) : k >= 10 ? ("Avcı", 3) : k >= 5 ? ("Keskin Göz", 2) : S(h, "kal") > 0 ? ("Can Dostu", 2) : S(h, "dmg") >= 500 ? ("Ağır Ateş", 2) : S(h, "surv") >= 1200 ? ("Dayanıklı", 2) : k > 0 ? ("Çarpışan", 1) : ("Gözcü", 1); }

        public override Dugum Ciz()
        {
            var L = (baska != null ? baska.Ham.TryGetValue("history", out var hv) ? hv : null : A.Profil.Al("history")) as List<object> ?? new List<object>(); float sol = Math.Max(Y.GS, 8), en = Y.En - sol - 48 - Math.Max(Y.GR, 10) - 14; float W(int i) => en * Sut[i] / 100; var T = Dugum.Sutun().Kaydir("gL").Esne().BoyAz(0);
            Dugum H(int i, Dugum d) => Dugum.Satir(d).Ortala().En(W(i)).Kucul(0); Dugum Bs(string s, int i, bool so = false) => Dugum.Yaz(s, 12.5f, Tip.C6, "#c6c8ca").Lh(1).Ara(.25f).Tek().En(W(i)).Kucul(0).YOrta();
            var ust = Dugum.Satir().Diz(Hiza.Orta).Boy(30).Kucul(0).Zemin("rgba(74,76,78,.55)"); string[] ba = { "Takım sırası", "Mod", "Sıralama", "Etkisiz", "Puan", "Değerlendirme" }; for (int i = 0; i < 6; i++) { var b = Bs(ba[i], i); if (i == 1) b = Dugum.Satir(Dugum.Yaz(ba[1], 12.5f, Tip.C6, "#c6c8ca").Lh(1).Ara(.25f).Tek()).En(W(1)).Kucul(0); ust.Ekle(b); }
            if (L.Count == 0) T.Ekle(Dugum.Yaz(baska != null ? baska.Gizli ? "Bu oyuncu maç geçmişini gizledi." : "Bu oyuncunun kayıtlı maçı yok." : "Henüz maç yok. İlk maçını oynayınca sonucu burada görünür.", 13.5f, Tip.B5, "rgba(238,240,242,.65)").Lh(1.4f).Ic(14)); int no = 0;
            foreach (var o in L)
            {
                if (!(o is Dictionary<string, object> h)) continue; int n = no++; bool acik = ac == n; string de = Derece(h); var (ua, ur) = Unvan(h); int boy = (int)S(h, "boy"), kn = h.ContainsKey("kp") && h["kp"] is double kp0 ? (int)S(h, "kn", Kademe.No((int)kp0)) : -1, kpd = (int)S(h, "kpd"); string hr = M(h, "hr");
                string dz = de == "A" ? "#f0c95a" : de == "B" ? "#d5d9dc" : de == "C" ? "#969ca0" : "#fff01f", zu = ur == 3 ? "linear-gradient(180deg,#c3a400,#fff36a 45%,#d8bd12)" : ur == 2 ? "linear-gradient(180deg,#8f5c2c,#f1c08d 45%,#a9713c)" : "linear-gradient(180deg,#8e9397,#eef0f1 45%,#a6abaf)";
                var s = Dugum.Satir(new Dugum().En(W(0)).Boy(66).Kucul(0).Ekle(Dugum.Satir(Dugum.Yaz("#" + (int)S(h, "place"), 28, Tip.C7, "#ffe81f").Lh(1).Tek()).Ortala().Ic(13, 0, 0, 0).Dolu(), Dugum.Yaz(de, 14, Tip.O7, "#15140a").Lh(1.14f).Tek().YOrta().Ic(0, 18, 0, 12).EnAz(W(0) * .5f).Zemin(dz).Cokgen((w, hh) => new[] { 0, 0, w, 0, w - 12, hh, 0, hh }).Mutlak(0, float.NaN, float.NaN, 0)),
                    Dugum.Sutun(Dugum.Yaz("Klasik Mod" + (kn >= 0 ? " (Dereceli)" : ""), 15, Tip.C6, "#f3f4f4").Lh(1.25f).Tek(), Dugum.Yaz((boy > 0 ? hr == "ambar" ? "4v4" : TurAd(boy) + (M(h, "rm").EndsWith("1", StringComparison.Ordinal) ? " · 1. Şahıs" : "") : "Tekli") + " · " + HaritaAd(hr), 13, Tip.C6, "#96999b").Lh(1.3f).Tek(), Dugum.Yaz(M(h, "d"), 13, Tip.C6, "#96999b").Lh(1.3f).Tek()).En(W(1)).Kucul(0),
                    H(2, Dugum.Yaz("#" + (S(h, "kisi") > 0 ? (int)S(h, "kisi") : (int)S(h, "place")), 19, Tip.C6, "#e9ebec").Lh(1).Tek()), H(3, Dugum.Yaz(((int)S(h, "kills")).ToString(), 19, Tip.C6, "#e9ebec").Lh(1).Tek()),
                    H(4, Dugum.Sutun(Dugum.Satir(kn >= 0 ? Oge.Rozet(kn, 20, false) : null, Dugum.Yaz(kn >= 0 ? Kademe.Ad(kn) : "Derecesiz", 14, Tip.C6, "#eceeef").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(4), kn >= 0 ? Dugum.Yaz(16, Tip.C6, "#d9dcdd", Dugum.P(Kit.Sayi(S(h, "kp")) + " "), Dugum.P($"({(kpd < 0 ? "−" : "+")}{Math.Abs(kpd)})", kpd < 0 ? "#ff8a7a" : "#ffe04a")).Lh(1).Tek() : S(h, "uc") > 0 ? Dugum.Yaz($"+{(int)S(h, "uc")} UC", 16, Tip.C6, "#ffe04a").Lh(1).Tek() : null).Diz(Hiza.Orta).Bosluk(3)),
                    H(5, Dugum.Satir(Dugum.Yaz(ua, 11.5f, Tip.C6, "#17181a").Lh(1).Tek(), ur == 3 ? Dugum.Sim("pf_madalya", 32).Mutlak(-6, float.NaN, float.NaN, -17) : null).Ortala().Boy(20).Ic(0, 6, 0, ur == 3 ? 17 : 6).Dis(0, 0, 0, ur == 3 ? 14 : 0).Zemin(zu)), H(6, Dugum.Sim("pf_ileri", 15, "#fff").Don(acik ? 90 : 0))).Diz(Hiza.Orta).BoyAz(66);
                Dugum I(string a, string b) => Dugum.Yaz(13, Tip.C6, "#b9bec3", Dugum.P(a + "  "), Dugum.P(b, "#fff", 14, Tip.O7)).Lh(1.3f).Tek(); Dugum D = null;
                if (acik) { int sn = (int)Math.Round(S(h, "surv")); D = Dugum.Satir(I("Hasar", Kit.Sayi(S(h, "dmg"))), I("Hayatta kalma", sn / 60 + ":" + (sn % 60).ToString("00")), h.ContainsKey("kal") ? I("Kaldırdığın arkadaş", ((int)S(h, "kal")).ToString()) : null, S(h, "takim") > 0 ? I("Takım sayısı", ((int)S(h, "takim")).ToString()) : null, S(h, "g") > 0 ? I("Gerçek oyuncu", ((int)S(h, "g")).ToString()) : null, S(h, "g") > 0 ? I("Bot", ((int)S(h, "b")).ToString()) : null, h.ContainsKey("uc") ? I("Kazanılan UC", ((int)S(h, "uc")).ToString()) : null, I("Sonuç", S(h, "won") != 0 ? "Zafer" : S(h, "ber") != 0 ? "Berabere" : "Elendin")).Sar().Bosluk(22, 6).Ic(7, 12, 9, en * .17f).Zemin("rgba(0,0,0,.3)"); }
                T.Ekle(Dugum.Sutun(s, D).Kucul(0).KenarA(1, "rgba(255,255,255,.17)").Zemin(acik ? "rgba(255,255,255,.05)" : null).Tikla(() => { ac = ac == n ? -1 : n; Yenile(); }).Ad("mac:" + n));
            }
            return new Dugum().Dolu().Zemin("#121314").Ekle(Dugum.Res("Arayuz/Esya/foto_asker", Sigdir.Kapla).ResimYer(.5f, .22f).Yer(default, new Olcu(0, 22), new Olcu(0, -20), new Olcu(0, 16)).Boya("#3a3a3a").Saydam(.3f), new Dugum().Dolu().Zemin("linear-gradient(90deg,rgba(18,19,20,.94),rgba(24,25,26,.42) 40%,rgba(18,19,20,.9))"),
                Dugum.Satir(Dugum.Sim("so_sol", 20, "#fff")).Ortala().En(40).Boy(46).Zemin("rgba(14,19,26,.86)").Kenar(1, "rgba(255,255,255,.16)").Mutlak(Y.GU + 6, float.NaN, float.NaN, sol).Tikla(Geri).Ad("geri"), Dugum.Sutun(ust, T).Mutlak(Y.GU, Math.Max(Y.GR, 10), 0, sol + 48).Ic(0, 14, 0, 0).Zemin("rgba(38,39,40,.42)"));
        }
    }
}
