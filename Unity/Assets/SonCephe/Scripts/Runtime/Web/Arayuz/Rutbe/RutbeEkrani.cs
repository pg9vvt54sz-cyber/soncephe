using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Sezon, sıralama, rütbeler, çerçeveler ve geçmiş sezonlar (web/rutbe.js). Bütün sayılar sunucudan gelir; çerçeve seçimini de sunucu doğrular.</summary>
    public sealed class RutbeEkrani : TasarimEkrani
    {
        static readonly (string k, string ad, string sim)[] Tab = { ("sezon", "Sezon", "tas_takvim"), ("sira", "Sıralama", "tas_kupa"), ("rutbe", "Rütbeler", "tas_rozet"), ("cer", "Çerçeveler", "tas_cerceve"), ("gec", "Geçmiş Sezonlar", "tas_gecmis") };
        static string ModAd(string k) => k == "manga" ? "4’lü" : Kademe.ModAdi(k);
        static readonly string[] Mod = { "tekli", "ikili", "manga" }; static readonly string[] RpCer = { "kelebek", "ractac", "sezon1" };
        sealed class Tablo { public Siralama s; public string hata = "", saat = ""; public double al; }
        string tab = "sezon", onceki = "sezon", smod = "genel", mod = "manga", hata = "", fil = "hepsi", secC; bool bak; int sz; bool ilk = true; readonly Dictionary<string, Tablo> sira = new Dictionary<string, Tablo>();
        public override Konu Konular => Konu.Hesap; Ag.Rutbe R => A.Rutbe; bool Var => R.SezonNo > 0;
        public void Sekme(string t) { if (t == "rutbe" && tab != t) onceki = tab; tab = t; kayma["iz"] = 0; if (Acik) Yenile(); }
        public override void Acildi() { bak = O.Fpp; Cek(); }
        async void Cek() { try { await R.Yenile(); hata = ""; } catch (AgHata h) { hata = Hata(h); } if (ilk && Var) { ilk = false; mod = R.AnaMod.TrimEnd('1'); if (mod.Length == 0) mod = "manga"; } if (Acik) Yenile(); }
        public override void Saniye() { if (++sn % 30 == 0 || tab == "sira" && sn % 20 == 0) Yenile(); }
        int sn;
        /// <summary>Rütbeler sayfası tam ekrandır: geri, gelinen sekmeye döner.</summary>
        public override void Geri() { if (tab == "rutbe") Sekme(onceki); else base.Geri(); }
        static string N(double v) => Kit.Sayi(v); static string Kd(double v) => v.ToString("0.00", Kit.Tr); static string Tarih(double t) { if (t <= 0) return ""; var d = Oge.Tarih(t); return Oge.GunAy(t) + " " + d.Year; }
        static string Kalan(double ms) => ms <= 0 ? "bitiyor" : ms > 86400000 ? $"{(int)(ms / 86400000)} gün {(int)(ms % 86400000 / 3600000)} sa" : $"{(int)(ms / 3600000)} sa {(int)(ms % 3600000 / 60000)} dk";
        static string Renk(int g) => "#" + Kademe.GrupRengi[g].ToString("x6"); static string Saydam_(string h, float a) { var c = Css.Renk(h); return $"rgba({c.r},{c.g},{c.b},{a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"; }
        static string CerOto(int g) => g < 4 ? "" : g == 6 || g == 7 ? "tac" : Kademe.GrupKodu[g]; static int Sonraki(int g) { int i = g + 1; while (i < 9 && CerOto(i) == CerOto(g)) i++; return i; }
        ModRutbesi M(string m) => R.Modlar.TryGetValue(m, out var q) && q != null ? q : new ModRutbesi();

        public override Dugum Ciz()
        {
            Olc(); if (tab == "rutbe") return Rutbeler(); float son = Alt - 15; var sol = Koy(Pano(34), X0 - 3, 110, 340, son - 110).Ekle(Koy(Dugum.Res("Arayuz/Lobi/tas_migfer", Sigdir.Doldur), -2, -28, 344, 209)); int i = 0; string ad = "";
            foreach (var t in Tab) { string k = t.k; if (tab == k) ad = t.ad; sol.Ekle(Koy(Menu(t.ad, t.sim, tab == k, () => Sekme(k), 86, 30), 16, 182 + i++ * 90.5f, 310, 86).Ad("t:" + k)); }
            var sag = !Var ? null : Dugum.Sutun(T(R.SezonNo + ". SEZON", 30, "#ffcf3f").Lh(1).YSag(), T(Tarih(R.SezonBitis) + " · " + Kalan(R.SezonBitis - AgSaat.Simdi), 25, Krem, Tip.C6).Lh(1.1f).YSag()).Dagit(Dagit.Orta).Bosluk(1); Dugum g; bool ic = true;
            if (!A.Baglanti.Bagli && !Var) g = Bos("Sezon, sıralama ve rütbe puanı oyun sunucusunda tutulur. Sunucuya bağlanınca burada görünür."); else if (tab == "sira") { g = Sira(); ic = false; } else if (tab == "cer") g = Cerceveler(); else if (!Var) g = hata.Length > 0 ? Kit.Bilgi(hata, false, Cek) : Kit.Bilgi("Yükleniyor…", true); else g = tab == "gec" ? Gecmis() : Sezon();
            float w = X1 + 9 - X0 - 337; var p = Koy(Pano(36, false), X0 + 337, 142, w, son - 142).Ekle(ic ? g.Mutlak(16 * u, 26 * u, 16 * u, 28 * u) : g.Mutlak(15 * u, 18 * u, 22 * u, 18 * u));
            return new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_salon"), UstSerit(ad, sag), p, sol);
        }
        /// <summary>Sağdaki panonun eni (px).</summary>
        float PanoEn => (X1 - X0 - 328) * u;
        static Dugum Bos(string s) => Dugum.Yaz(s, 14, Tip.B5, "rgba(243,234,216,.7)").Lh(1.4f).YOrta().Ic(24, 12);
        Dugum Sol(int g, Dugum ust, string ad, params Dugum[] alt) => Dugum.Sutun(ust, Dugum.Yaz(ad, Y.Boy >= 600 ? 32 : 24, Tip.O7, Renk(g)).Lh(1.1f).YOrta().YGolge("0 2px 6px #000")).Ekle(alt).Ortala().Bosluk(3).En(Math.Max(170, Math.Min(320, PanoEn * .31f))).Kucul(0).Zemin($"radial-gradient(66% 66% at 50% 40%,{Saydam_(Renk(g), .3f)},transparent)");
        Dugum Rozet3(int g) { float b = Math.Min(Math.Max(170, Math.Min(320, PanoEn * .31f)), Y.Boy * .46f); return Onizle("rutbe:" + g, b, b, () => Oge.Rozet(g == 9 ? 100 : g * 5, b * .82f, false)); }
        static Dugum Kc(string s, string renk = "rgba(243,234,216,.88)") => Dugum.Yaz(s, 12, Tip.B5, renk).Lh(1.3f).YOrta();
        Dugum Mb(string ad, bool on, Action a, string kimlik) => Dugum.Satir(T(ad, 31, on ? "#151006" : Krem).Lh(1)).Ortala().Boy(Math.Max(26, 57 * u)).Ic(0, 31 * u).Kucul(0).Kose(7 * u).Zemin(on ? SariZemin : Cam).Kenar(on ? Math.Max(1.4f, 2.6f * u) : 1, on ? "#ffd277" : Ince).Golge(on ? "0 0 6px rgba(255,160,30,.55)" : "").Tikla(a).Ad(kimlik);
        Dugum BakB() => Dugum.Satir(Mb("3. Şahıs", !bak, () => { bak = false; Yenile(); }, "bak0"), Mb("1. Şahıs", bak, () => { bak = true; Yenile(); }, "bak1")).Bosluk(8 * u);

        // ---------------------------------------------------------------- sezon
        Dugum Sezon()
        {
            var m = M(mod + (bak ? "1" : "")); int g = Kademe.Grup(m.Kademe); var (o, kal) = Kademe.Ilerleme(m.Puan, m.Kademe); int odG = Kademe.Grup(R.SezonEnYuksek);
            Dugum H(string ad, string v, int roz = -1) => Dugum.Sutun(Dugum.Yaz(ad, 11.5f, Tip.B5, "rgba(243,234,216,.75)").Lh(1.2f).Tek(), Dugum.Satir(roz >= 0 ? Oge.Rozet(roz, 26, false) : null, Dugum.Yaz(v, 16, Tip.O7).Lh(1.25f).Tek()).Diz(Hiza.Orta).Bosluk(5)).Ic(5, 8).Zemin("rgba(38,54,58,.62)").KenarS(2, "rgba(255,214,90,.5)");
            var mb = Dugum.Satir().Bosluk(9 * u); foreach (var x in Mod) { string k = x; mb.Ekle(Mb(ModAd(k), mod == k, () => { mod = k; Yenile(); }, "mod:" + k)); } bool macVar = false; foreach (var q in R.Modlar.Values) if (q != null && q.Mac > 0) macVar = true;
            var t = new Dugum().Izgara(4).Bosluk(5).Ekle(H("Mevcut rütbe", Kademe.Ad(m.Kademe), m.Kademe).Kapla(2), H("En yüksek rütbe", Kademe.Ad(R.EnYuksek), R.EnYuksek).Kapla(2), H("Rütbe puanı", N(m.Puan)), H("Sonraki rütbeye", kal > 0 ? N(kal) + " puan" : "—"), H("Sezon bitişi", Tarih(R.SezonBitis)), H("Sıralama", m.Sira > 0 ? "#" + N(m.Sira) : "—"), H("Galibiyet", N(m.Galibiyet)), H("Toplam maç", N(m.Mac)), H("K/D", Kd((double)m.Oldurme / Math.Max(1, m.Olum))), H("Etkisiz", N(m.Oldurme)));
            Dugum Od(Dugum cer, string ad, string ac, bool uz) => Dugum.Satir(cer, Dugum.Sutun(Dugum.Yaz(ad, 13.5f, Tip.C7).Lh(1.2f), Dugum.Yaz(ac, 11.5f, Tip.B5, "rgba(243,234,216,.82)").Lh(1.35f)).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(9).Ic(7, 9).Zemin(uz ? "rgba(38,54,58,.5)" : "linear-gradient(90deg,rgba(255,214,90,.16),rgba(255,255,255,.04))");
            var od = new List<Dugum>(); if (CerOto(odG).Length > 0) od.Add(Od(Oge.Cerceve(CerOto(odG) + "." + R.SezonNo, 64), $"{Kademe.CerceveAdi(CerOto(odG))} · {R.SezonNo}. Sezon çerçevesi", "Bu sezonki en yüksek rütbenin damgalı çerçevesi. Sezon bitince kalıcı olarak koleksiyonuna eklenir" + (macVar ? "." : " (en az bir rütbeli maç gerekir)."), false));
            if (odG < 9) { int s = Sonraki(odG); od.Add(Od(Oge.Cerceve(CerOto(Math.Max(4, s)), 64), "Sıradaki: " + Kademe.GrupAdi[s], odG == 8 ? $"{Kademe.GrupAdi[8]} eşiğini geçip sezon sıralamasında ilk {R.FatihSayisi} içine gir." : CerOto(odG).Length > 0 ? "Yeni profil çerçevesi" : $"Profil çerçeveleri {Kademe.GrupAdi[4]} rütbesinden başlar", true)); }
            Dugum H4(string s) => Dugum.Yaz(s, 14, Tip.C7, Sari).Lh(1.2f).Ara(.3f).Dis(3, 0, 0, 0); Dictionary<string, object> son = R.GecmisSezonlar.Count > 0 ? R.GecmisSezonlar[0] as Dictionary<string, object> : null;
            var gec = son != null ? Dugum.Satir(Oge.Rozet(S(son, "en"), 30, false), Dugum.Yaz(S(son, "no") + ". Sezon", 13, Tip.B7).Lh(1.2f), Dugum.Yaz("en yüksek " + Kademe.Ad(S(son, "en")), 13, Tip.B5).Lh(1.2f).Esne(), Dugum.Yaz("TÜMÜ", 13, Tip.B5, Sari).Lh(1.2f)).Diz(Hiza.Orta).Bosluk(9).BoyAz(44).Ic(4, 10).Kose(2).Zemin("rgba(38,54,58,.62)").Tikla(() => Sekme("gec")) : Dugum.Yaz("Bu, oynadığın ilk sezon. Bitince sonucun burada kalır.", 11.5f, Tip.B5, "rgba(243,234,216,.82)").Lh(1.3f);
            return Dugum.Satir(Sol(g, Rozet3(g), Kademe.Ad(m.Kademe), new Dugum().EnY(82).Boy(7).Kose(4).Kirp().Zemin("rgba(255,255,255,.16)").Ekle(new Dugum().EnY((float)o * 100).BoyY(100).Zemin("linear-gradient(90deg,#ff9a2b,#ffe04a)")), kal > 0 ? Dugum.Yaz(12, Tip.B5, "rgba(243,234,216,.88)", Dugum.P(Kademe.Ad(m.Kademe + 1) + " için "), Dugum.P(N(kal), "#ffe04a", 0, Tip.B7), Dugum.P(" puan")).Lh(1.3f).YOrta().Dis(3, 0, 0, 0) : Kc(m.Kademe >= Kademe.Fatih ? "Sezon sıralamasında ilk " + R.FatihSayisi : "En yüksek yıldız")),
                Dugum.Sutun(Dugum.Satir(BakB(), mb).Bosluk(30 * u), t, H4("Sezon Ödülleri"), new Dugum().Izgara(Math.Max(1, od.Count)).Bosluk(6).Ekle(od), H4("Sezon Geçmişi"), gec, Dugum.Yaz("Sezon, RP ile aynı gün gece 03.00’te biter ve bütün rütbe puanları sıfırlanır. Kazandığın çerçeveler silinmez.", 11.5f, Tip.B5, "rgba(243,234,216,.82)").Lh(1.3f)).Bosluk(7).Ic(0, 4, 8, 0).Kaydir("iz").Esne().EnAz(0)).Diz(Hiza.Esnet).Bosluk(10);
        }
        static int S(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) && v is double x ? (int)x : 0; static double Sd(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) && v is double x ? x : 0;

        // ---------------------------------------------------------------- sıralama
        async void SiraCek(string km, string k, Tablo v)
        {
            v.al = Y.Zaman; try { v.s = await R.SiralamaAl(km, sz); v.hata = ""; v.saat = Oge.Saat(AgSaat.Simdi); } catch (AgHata h) { if (v.s == null || v.s.Satirlar.Length == 0) v.hata = Hata(h); } if (Acik) Yenile();
        }
        Dugum Sira()
        {
            int no = R.SezonNo; if (sz >= no) sz = 0; string mo = sz > 0 && smod == "genel" ? "manga" : smod, km = mo + (bak ? "1" : ""), k = km + "." + sz; if (!sira.TryGetValue(k, out var v)) sira[k] = v = new Tablo { al = -1e9 }; if (Y.Zaman - v.al > 20 && A.Baglanti.Bagli) SiraCek(km, k, v);
            var mb = Dugum.Satir().Bosluk(9 * u); if (sz == 0) mb.Ekle(Mb("Genel", mo == "genel", () => { smod = "genel"; kayma["iz"] = 0; Yenile(); }, "smod:genel")); foreach (var x in Mod) { string q = x; mb.Ekle(Mb(ModAd(q), mo == q, () => { smod = q; kayma["iz"] = 0; Yenile(); }, "smod:" + q)); }
            Dugum sec = null; if (no > 1) sec = Mb(sz > 0 ? sz + ". Sezon" : "Bu sezon", false, () => { int en = Math.Max(1, no - 11); sz = sz == 0 ? no - 1 : sz - 1 >= en ? sz - 1 : 0; kayma["iz"] = 0; Yenile(); }, "sezonsec");
            float bh = 76 * u; float[] kol = { 142 * u, 88 * u, -282, -254, -141, -201, -115 };
            Dugum Bh(string s) => T(s, 27, Krem, Tip.C6).Lh(1); var bas = new Dugum().Izgara(kol).Bosluk(11 * u).Diz(Hiza.Orta).Dagit(Dagit.Orta).Boy(44 * u).Ic(9 * u, 0).Kucul(0).Kose(6 * u).Zemin("rgba(44,60,64,.75)").Kenar(1, "rgba(243,234,216,.14)").Ekle(Bh("Sıra").YOrta(), new Dugum(), Bh("Oyuncu"), Bh("Rütbe"), Bh("Puan"), Bh("Galibiyet / Maç"), Bh("K/D"));
            Dugum Sat(SiralamaSatiri r, bool alt)
            {
                string gid = r.Kisi.Gid; int n = r.Sira > 0 && r.Sira < 4 ? r.Sira : 0; bool kendi = gid == O.Ben; float ab = (alt ? 82 : 70) * u, h = alt ? 92 * u : bh;
                string[] ur = { Krem, "#ffd23c", "#e4eaef", "#f3b58c" }, uz = { kendi && !alt ? "rgba(255,160,40,.14)" : null, "linear-gradient(90deg,rgba(116,94,30,.9),rgba(84,68,24,.62))", "linear-gradient(90deg,rgba(50,76,94,.9),rgba(34,54,68,.62))", "linear-gradient(90deg,rgba(104,48,40,.9),rgba(76,36,32,.62))" };
                var sr = Dugum.Satir(n > 0 ? Dugum.Res("Arayuz/Lobi/tas_defne", Sigdir.Doldur).Kesit(0, (n - 1) / 3f, 1, 1 / 3f).En(84 * u).Boy(69 * u).Yer(new Olcu(3 * u), default, default, new Olcu(0, 50)).Otele(-50, 0) : null, T(r.Sira > 0 ? r.Sira.ToString() : "—", n > 0 ? 48 : 44, ur[n]).Lh(1)).Ortala().Boy(h);
                return new Dugum().Izgara(kol).Bosluk(11 * u).Diz(Hiza.Orta).Boy(h).Zemin(alt ? null : uz[n]).KenarA(alt ? 0 : 1, "rgba(217,200,160,.5)").Tikla(() => O.ProfilAc(gid)).Ad("s:" + gid).Ekle(sr, Dugum.Satir(kendi ? Oge.Benim(A, ab) : Oge.Avatar(ab, null, gid, r.Kisi.Ad, r.Kisi.Cerceve, R.SezonNo)).Ortala().Boy(h),
                    Dugum.Satir(Oge.Bayrak(r.Kisi.Ulke, 24 * u), T(r.Kisi.Ad, 32)).Diz(Hiza.Orta).Bosluk(14 * u).Ic(0, 0, 0, 20 * u).Kirp(), Dugum.Satir(Oge.Rozet(r.Kademe, 56 * u, false), T(Kademe.Ad(r.Kademe), Math.Min(31, 420f / Kademe.Ad(r.Kademe).Length), Krem, Tip.C6)).Diz(Hiza.Orta).Bosluk(14 * u), T(N(r.Puan), 39, "#ffd23c").Lh(1), T(!r.Gizli ? N(r.Galibiyet) + " / " + N(r.Mac) : "", 31, Krem, Tip.C6).Ic(0, 0, 0, 16 * u), T(!r.Gizli ? Kd(r.Kd) : "", 31, Krem, Tip.C6));
            }
            Dugum L; if (!A.Baglanti.Bagli && v.s == null) L = Bos("Sezon, sıralama ve rütbe puanı oyun sunucusunda tutulur. Sunucuya bağlanınca burada görünür.").Esne(); else if (v.hata.Length > 0) L = Bos(v.hata).Esne(); else if (v.s == null) L = Bos("Yükleniyor…").Esne(); else if (v.s.Satirlar.Length == 0) L = Bos("Bu sezonda bu modda henüz rütbeli maç oynanmadı. İlk sıra seni bekliyor.").Esne(); else { var q = v.s.Satirlar; L = Dugum.Liste(q.Length, 1, bh, 0, i => Sat(q[i], false)).Kaydir("iz").Esne().BoyAz(0); }
            return Dugum.Sutun(Dugum.Satir(BakB(), mb, sec, new Dugum().Esne(), T(v.s != null ? N(v.s.Toplam) + " oyuncu · " + v.saat + " güncellendi" : "", 28, Krem, Tip.C6)).Diz(Hiza.Orta).Bosluk(30 * u).Ic(0, 14 * u, 0, 22 * u).Kucul(0), bas.Dis(17 * u, 0, 10 * u, 0), L, v.s != null && v.s.Ben != null ? Dugum.Sutun(Sat(v.s.Ben, true)).Kose(13 * u).Zemin("rgba(6,24,28,.92)").Kenar(Math.Max(1.5f, 2.8f * u), "#ffc94a").Golge("0 0 8px rgba(255,170,40,.5)").Dis(6 * u, -2 * u, 0, -2 * u).Kucul(0) : null);
        }

        // ---------------------------------------------------------------- rütbeler
        // kart rengi: üstteki ışık, kenar, üst zemin, alt zemin
        static readonly string[,] KartRenk = {
            { "#e08a45", "#a98a5c", "#2c231a", "#07151a" }, { "#a8d8f0", "#8fa3a6", "#183440", "#06171e" }, { "#e0a030", "#a98f52", "#2e2b16", "#07161a" }, { "#58c8ff", "#8a9c94", "#0f3b55", "#04161e" }, { "#35d080", "#9a9a5e", "#114636", "#04191a" },
            { "#9a5cff", "#9a8a78", "#2a2358", "#071320" }, { "#ff5a30", "#a98058", "#38201f", "#0a1319" }, { "#4f8dff", "#9a9070", "#0e3266", "#041424" }, { "#f0a030", "#b08f50", "#2e2818", "#07151a" }, { "#ff5a30", "#ffb45e", "#46131c", "#240d14" } };
        /// <summary>On rütbe kartı: rozet, ad ve başladığı puan.</summary>
        Dugum Rutbeler()
        {
            float x0 = Math.Max(olcu.Sol / u + 8, W * .0725f), x1 = W - Math.Max(olcu.Sag / u + 8, W * .0725f), y0 = 144, y1 = H - Math.Max(20, Y.GA / u + 4), k = 19, ar = 13, ew = (x1 - x0 - 2 * k - 4 * ar) / 5, eh = (y1 - y0 - 2 * k - ar) / 2;
            float b = Math.Min(eh * .7f, ew * .97f), fa = Math.Min(eh * .125f, ew * .145f), fp = fa * .76f; string fs = (R.FatihSayisi > 0 ? R.FatihSayisi : 100).ToString(); var p = Koy(Pano(30, false), x0, y0, x1 - x0, y1 - y0).Ad("rutbeler");
            for (int i = 0; i < 10; i++)
            {
                var kes = Kesik(19 * u); string isik = KartRenk[i, 0]; Dugum Cz(bool sol) => new Dugum().En(Math.Min(44, ew * .15f) * u).Boy(1).Kucul(0).Zemin(sol ? "linear-gradient(90deg,rgba(255,200,110,0),rgba(255,200,110,.85))" : "linear-gradient(90deg,rgba(255,200,110,.85),rgba(255,200,110,0))");
                p.Ekle(Koy(new Dugum().Ekle(new Dugum().Dolu().Zemin($"linear-gradient({KartRenk[i, 2]},{KartRenk[i, 3]})").Cokgen(kes), new Dugum().Dolu().Zemin($"radial-gradient(60% 52% at 50% 36%,{Saydam_(isik, .16f)},{Saydam_(isik, 0)})").Cokgen(kes), new Dugum().Dolu().Kenar(Math.Max(1, (i == 9 ? 2.4f : 1.5f) * u), KartRenk[i, 1]).Cokgen(kes),
                    new Dugum().Boy(Math.Max(1.5f, 3 * u)).Mutlak(0, ew * .14f * u, float.NaN, ew * .14f * u).Zemin($"linear-gradient(90deg,{Saydam_(isik, 0)},{isik} 50%,{Saydam_(isik, 0)})"),
                    Koy(Oge.Rozet(i == 9 ? 100 : i * 5, b * u, false), (ew - b) / 2, eh * .372f - b / 2, b, b), Koy(Dugum.Satir(T(Kademe.GrupAdi[i], fa, "#fbefdc").Lh(1.2f).YGolge("0 2px 3px rgba(0,0,0,.7)")).Ortala(), 0, eh * .775f - fa, ew, fa * 2),
                    Koy(Dugum.Satir(Cz(true), T(i == 9 ? "İlk " + fs : N(Kademe.Taban(i * 5)) + " puan", fp, "#f5c05a").Lh(1.2f).YGolge("0 1px 3px rgba(0,0,0,.7)"), Cz(false)).Ortala().Bosluk(14 * u), 0, eh * .905f - fp, ew, fp * 2)), k + i % 5 * (ew + ar), k + i / 5 * (eh + ar), ew, eh).Ad("r:" + i));
            }
            return new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_rutbe"), UstSerit("Rütbeler", Var ? Dugum.Satir(T(R.SezonNo + ". SEZON", 38, "#ffcf3f").Lh(1)).Diz(Hiza.Orta) : null), p);
        }

        // ---------------------------------------------------------------- çerçeveler
        Dugum Cerceveler()
        {
            var p = A.Profil; string su = p.Cerceve.Length > 0 && Kademe.CerceveAcik(p.Cerceve, p) ? p.Cerceve : "", s = secC ?? su, foto = Oge.Foto(p.Metin("foto")); string Gor(string c) => c == "" ? CerOto(Kademe.Grup(p.Kademe)) : c == "yok" ? "" : c; Dugum Av(string c, float b, bool tam) => Oge.Avatar(b, foto, O.Ben, p.Ad, Gor(c), R.SezonNo, tam);
            var L = new List<string>(); if (fil == "hepsi") { L.Add(""); L.Add("yok"); } if (fil != "sezon") { foreach (var c in new[] { "elmas", "tac", "ashakim", "fatih", RpCer[0], RpCer[1], RpCer[2] }) if (fil == "hepsi" || Kademe.CerceveAcik(c, p)) L.Add(c); } var es = new List<string>(p.SezonCerceveleri); es.Sort((a, b) => { Kademe.CerceveCoz(a, out _, out int g1, out int s1); Kademe.CerceveCoz(b, out _, out int g2, out int s2); return s1 != s2 ? s2 - s1 : g2 - g1; }); foreach (var c in es) if (Kademe.CerceveCoz(c, out _, out _, out _)) L.Add(c);
            bool ac = Kademe.CerceveAcik(s, p), dog = Kademe.CerceveCoz(s, out _, out int zg, out int zs); string fs = (R.FatihSayisi > 0 ? R.FatihSayisi : 100).ToString(), yz = s == "" ? $"Güncel rütbenin çerçevesi kendiliğinden takılır ({Kademe.GrupAdi[4]} ve üstü)." : s == "yok" ? "Fotoğrafın çerçevesiz görünür." : ac ? zs > 0 ? zs + ". sezon başarın · kalıcı" : "Kazanıldı · kalıcı" : zg == 99 ? "Kilitli · RP sezon ödülü" : zg == 9 ? "Kilitli · sezon sıralamasında ilk " + fs : dog ? $"Kilitli · {Kademe.GrupAdi[zg]} rütbesine ulaş ({N(Kademe.Taban(zg * 5))} puan)" : "";
            Kademe.CerceveCoz(Gor(s), out _, out int gg, out _); if (gg < 0 || gg > 9) gg = 0; float cb = Math.Min(Math.Max(170, Math.Min(320, PanoEn * .31f)) * .7f, Y.Boy * .4f) * 1.2f; bool tak = ac && s != su && A.Baglanti.Bagli;
            var g = new Dugum().Izgara(5).Bosluk(6); float ab = Math.Min(80, Y.Boy * .2f); foreach (var x in L) { string c = x; bool a = Kademe.CerceveAcik(c, p); var av = Av(c, ab, false); if (!a) av.Saydam(.45f); g.Ekle(Dugum.Sutun(av, Dugum.Yaz(Kademe.CerceveAdi(c), 13, Tip.C6).Lh(1.2f).Tek().YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Bosluk(3).Ic(9, 3, 6, 3).Kirp().Kose(2).Zemin(c == s ? "rgba(255,214,90,.14)" : "rgba(38,54,58,.5)").Kenar(1, c == s ? Sari : "rgba(255,255,255,.08)").Tikla(() => { secC = c; Yenile(); }).Ad("c:" + c).Ekle(c == su ? Dugum.Sim("onay", 11, "#ffe04a").Mutlak(5, 5) : !a ? Dugum.Sim("kilit", 12, "#cfd6dc").Mutlak(4, 5) : null)); }
            Dugum Fb(string k, string ad) => Mb(ad, fil == k, () => { fil = k; kayma["iz"] = 0; Yenile(); }, "f:" + k);
            var dg = Dugum.Yaz(s == su ? "TAKILI" : !ac ? "KİLİTLİ · ÖN İZLEME" : A.Baglanti.Bagli ? "KULLAN" : "SUNUCU GEREKLİ", 14, Tip.O7, "#1b1305").Lh(1).Tek().YOrta().Boy(36).Ic(0, 20).Dis(5, 0, 0, 0).Kose(4).Zemin(SariZemin).Kenar(1, "#ffe39b").Tikla(() => Is(async () => { await R.CerceveSec(s); Y.Uyari(s == "yok" ? "Çerçeve çıkarıldı" : "Çerçeve takıldı"); O.Duyur(Konu.Hesap); }, h => Y.Uyari(h))).Etkin(tak && !Mesgul).Ad("cerTak");
            return Dugum.Satir(Sol(gg, Av(s, cb, true).Dis(0, 0, cb * .05f, 0), Kademe.CerceveAdi(s), Kc(yz).EnCok(220), dg), Dugum.Sutun(Dugum.Satir(Fb("hepsi", "Tümü"), Fb("acik", "Kazanılan"), Fb("sezon", "Geçmiş sezon")).Bosluk(4), L.Count > 0 ? g : Bos(fil == "sezon" ? "Sezon damgalı çerçeven henüz yok. Bir sezonu rütbeli maç oynayarak bitirince o sezonun çerçevesi buraya eklenir." : "Henüz yok.")).Bosluk(7).Ic(0, 4, 8, 0).Kaydir("iz").Esne().EnAz(0)).Diz(Hiza.Esnet).Bosluk(10);
        }

        // ---------------------------------------------------------------- geçmiş sezonlar
        Dugum Gecmis()
        {
            var L = Dugum.Sutun().Bosluk(6).Ic(0, 4, 8, 0).Kaydir("iz"); if (R.GecmisSezonlar.Count == 0) return L.Ekle(Bos("Tamamladığın sezon yok. Sezon bitince rütben, sıralaman ve çerçeven burada kalıcı olarak saklanır."));
            foreach (var x in R.GecmisSezonlar)
            {
                if (!(x is Dictionary<string, object> s)) continue; int en = S(s, "en"), kn = S(s, "kn"), no = S(s, "no"); var m = s.TryGetValue("m", out var mv) ? mv as Dictionary<string, object> : null; var gm = Dugum.Sutun().Bosluk(2).Esne().EnAz(0);
                if (m != null) foreach (var k in new[] { "tekli", "ikili", "manga", "tekli1", "ikili1", "manga1" }) if (m.TryGetValue(k, out var qv) && qv is Dictionary<string, object> q && (!k.EndsWith("1", StringComparison.Ordinal) || S(q, "mac") > 0)) gm.Ekle(Dugum.Yaz(12.5f, Tip.B5, "#eef0f2", Dugum.P(ModAd(k) + "  ", Sari, 0, Tip.B7), Dugum.P($"{Kademe.Ad(S(q, "kn"))} · {N(S(q, "kp"))} puan · {S(q, "win")}/{S(q, "mac")} galibiyet · K/D {Kd((double)S(q, "kill") / Math.Max(1, S(q, "olum")))}"), Dugum.P(S(q, "sira") > 0 ? " · #" + S(q, "sira") : "", "#ffe04a")).Lh(1.35f));
                Dugum Sr(int k, string t) => Dugum.Satir(Oge.Rozet(k, 26, false), Dugum.Yaz(t + " " + Kademe.Ad(k), 13, Tip.B5).Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(4); double b0 = Sd(s, "bas");
                L.Ekle(Dugum.Satir(Oge.Cerceve(CerOto(Kademe.Grup(en)) + "." + no, 64) ?? Oge.Rozet(en, 56, false).Dis(4), Dugum.Sutun(Dugum.Yaz(no + ". Sezon", 16, Tip.O7).Lh(1.2f), b0 > 0 ? Dugum.Yaz(Tarih(b0) + " – " + Tarih(Sd(s, "bit")), 11.5f, Tip.B5, "rgba(243,234,216,.7)").Lh(1.2f) : null, Sr(en, "En yüksek"), Sr(kn, "Bitiş")).Bosluk(1).EnAz(190).Kucul(0), gm).Diz(Hiza.Orta).Bosluk(12).Ic(6, 10).Zemin("rgba(38,54,58,.5)"));
            }
            return L;
        }
    }

    /// <summary>Oyuncu kartı (web/rutbe.js kart).</summary>
    public sealed class OyuncuKartEkrani : OyunEkrani
    {
        public string gid; OyuncuKarti k; string hata = ""; bool bak; public override bool Kaplar => false; public override int Kat => 100;
        public override void Acildi() { bak = O.Fpp; Cek(); }
        async void Cek() { try { k = await A.Istatistik.Kart(gid); } catch (AgHata h) { hata = Hata(h); Y.Uyari(hata); Kapat(); return; } if (Acik) Yenile(); }
        public override Dugum Ciz()
        {
            var z = Dugum.Sutun().Ortala().Dolu().Zemin("rgba(5,7,9,.72)").Tikla(Kapat, true); if (k == null) return z.Ekle(Kit.Halka(30)); string rk = "#" + Kademe.GrupRengi[Kademe.Grup(k.Kademe)].ToString("x6"); var c = Css.Renk(rk); float av = Math.Min(140, Y.Boy * .32f), en = Math.Min(660, Y.En * .94f); bool ben = gid == O.Ben; string N(double v) => Kit.Sayi(v);
            Dugum I(string a, string b) => Dugum.Sutun(Dugum.Yaz(a, 11.5f, Tip.B5, "rgba(238,241,243,.78)").Lh(1.35f).Tek(), Dugum.Yaz(b, 17, Tip.O7).Lh(1.1f).Tek()); Dugum Kc(string s) => Dugum.Yaz(s, 11.5f, Tip.B5, "rgba(238,241,243,.78)").Lh(1.35f).YOrta();
            var s = Dugum.Sutun(ben ? Oge.Benim(A, av * 1.18f, true) : Oge.Avatar(av * 1.18f, null, gid, k.Kisi.Ad, k.Kisi.Cerceve, A.Rutbe.SezonNo, true), Dugum.Satir(Oge.Bayrak(k.Kisi.Ulke, 13), Dugum.Yaz(k.Kisi.Ad, 19, Tip.O7).Lh(1.2f).Tek()).Ortala().Bosluk(5).Dis(6, 0, 0, 0), Kc("ID " + k.Kisi.Gid), Kit.AltinDugme("PROFİLİ GÖR", () => { string g = gid; Kapat(); O.ProfilAc(g); }, 44).Dis(3, 0, 0, 0).Ad("profil")).Diz(Hiza.Orta).Bosluk(3);
            var o = Dugum.Sutun(Oge.Rozet(k.Kademe, Math.Min(112, Y.Boy * .28f)), Dugum.Yaz(Kademe.Ad(k.Kademe), 19, Tip.O7).Lh(1.2f).Tek().Dis(6, 0, 0, 0), Kc("En yüksek: " + Kademe.Ad(k.EnYuksek)), k.SonSezonNo > 0 ? Kc(k.SonSezonNo + ". Sezon: " + Kademe.Ad(k.SonSezonKademe)) : null).Diz(Hiza.Orta).Bosluk(2);
            var d = Dugum.Sutun(k.Gizli ? I("İstatistik", "Gizli") : new Dugum().Izgara(4).Bosluk(4).Ekle(I("Maç", N(k.Mac)), I("Galibiyet", N(k.Galibiyet)), I("Etkisiz", N(k.Oldurme)), I("K/D", k.Kd.ToString("0.00", Kit.Tr)))).Bosluk(5).Esne().EnAz(0).Ic(0, 26, 0, 0);
            Dugum Bb(string a, bool f) => Dugum.Yaz(a, 13, Tip.C6, bak == f ? "#1b1305" : Tema.Yazi).Lh(1).Tek().YOrta().Boy(30).Ic(0, 12).Kose(8).Zemin(bak == f ? "#ffc94d" : "rgba(255,255,255,.08)").Kenar(1, "rgba(255,255,255,.18)").Tikla(() => { bak = f; Yenile(); }); d.Ekle(Dugum.Satir(Bb("3. Şahıs", false), Bb("1. Şahıs", true)).Bosluk(4));
            foreach (var m in new[] { "tekli", "ikili", "manga" }) { if (!k.Modlar.TryGetValue(m + (bak ? "1" : ""), out var q) || q == null) q = new ModRutbesi(); d.Ekle(Dugum.Satir(Dugum.Yaz(Kademe.ModAdi(m), 13.5f, Tip.C7, "#ffd65a").Lh(1.15f).En(44), Oge.Rozet(q.Kademe, 26, false), Dugum.Sutun(Dugum.Yaz(Kademe.Ad(q.Kademe), 13.5f, Tip.C6).Lh(1.15f).Tek(), Dugum.Yaz(N(q.Puan) + " puan" + (q.Sira > 0 ? " · #" + N(q.Sira) : ""), 11.5f, Tip.B5, "rgba(238,241,243,.78)").Lh(1.35f).Tek()).Esne(), Dugum.Yaz(k.Gizli ? "Gizli" : q.Galibiyet + "/" + q.Mac, 13.5f, Tip.C6, "rgba(238,241,243,.85)").Lh(1.15f).Tek()).Diz(Hiza.Orta).Bosluk(7).Ic(3, 8).Zemin("rgba(255,255,255,.06)")); }
            return z.Ekle(Dugum.Satir(s, o, d).Diz(Hiza.Orta).Bosluk(16).Ic(16, 18).En(en).BoyCok(Y.Boy * .92f).Kose(4).Kenar(1, rk).Zemin($"radial-gradient(52% 90% at 22% 40%,rgba({c.r},{c.g},{c.b},.26),transparent),linear-gradient(150deg,#2b343e,#12171c)").Tikla(() => { }, true).Ekle(Kit.Carpi(Kapat, 40).Mutlak(6, 6).Ad("kartkapat")));
        }
    }

    /// <summary>Rütbe yükselme sahnesi (web/rutbe.js kutla): eski rozet, ışık patlaması, dönen yeni rozet, puan sayacı ve açılan çerçeve. Dokununca sona atlar, ikinci dokunuş kapatır.</summary>
    public sealed class YukselmeEkrani : OyunEkrani
    {
        public int eski, yeni, puan0 = -1, puan; public string cerceve; public Action kapaninca; double t; int faz; bool git; double gt; Dugum[] parca; public override bool Kaplar => false; public override int Kat => 130; public override Canli Giris => Canli.SolukBelir;
        static readonly double[] Zaman = { .65, 1.65, 2.5, 3, 3.7 }; double fazT, sayT = -1; bool atladi; int Grup => Kademe.Grup(yeni); bool YeniGrup => Grup > Kademe.Grup(eski);
        public override void Acildi() { int g = Grup; bool y = YeniGrup; SesBasla(g, y); }
        async void SesBasla(int g, bool y) { float[] s = await Task.Run(() => RutbeSesi.Uret(g, y)); if (Acik && !atladi) Y.Cihaz.SesCal(s, RutbeSesi.Hz); }
        public override void Kapandi() { Y.Cihaz.SesSus(); if (kapaninca != null) kapaninca(); }
        public override void Geri() => Atla();
        void Atla() { if (faz >= 5) { Bit(); return; } atladi = true; Y.Cihaz.SesSus(); Faz(5); t = Math.Max(t, 3.7); }
        void Bit() { if (git) return; git = true; gt = t; }
        void Faz(int n) { if (n <= faz) return; bool iki = faz < 2 && n >= 2; if (faz < 4 && n >= 4) sayT = t; faz = n; if (iki) fazT = t; Yenile(); }
        public override void Kare(double dt)
        {
            t += dt; if (git) { if (Kok != null) Kok.SolmaKoy(1 - (float)((t - gt) / .32)); if (t - gt > .32) Kapat(); return; } for (int i = faz; i < 5; i++) if (t >= Zaman[i]) Faz(i + 1); if (t > (atladi ? 12.7 : 11)) { Bit(); return; } if (Kok == null) return; float u = Math.Min(Y.En, Y.Boy) / 100;
            var e = Kok.Bul("eski"); if (e != null) { float s = faz == 0 ? 1 : (float)Math.Min(1, (t - .65) / 1); e.otePx = faz == 0 ? 0 : (float)Math.Sin(t * 70) * 3 * s; e.olcek = 1 + .12f * s; e.solma = faz >= 2 ? Math.Max(0, 1 - (float)(t - fazT) / .28f) : 1; e.Tasi(); }
            var y = Kok.Bul("yeni"); if (y != null && faz >= 2) { float s = (float)Math.Min(1, (t - fazT) / .6), b = s < .7f ? .3f + .85f * (s / .7f) : 1.15f - .15f * ((s - .7f) / .3f); y.olcek = b; y.solma = Math.Min(1, s * 4); y.Tasi(); }
            var h = Kok.Bul("halka"); if (h != null) { if (faz == 1) { float s = (float)Math.Min(1, (t - .65) / 1); h.olcek = 2.4f - 1.9f * s * s; h.solma = s; } else if (faz >= 2) { float s = (float)Math.Min(1, (t - fazT) / .7); h.olcek = .7f + 3.3f * s; h.solma = 1 - s; } h.Tasi(); }
            for (int i = 0; parca != null && i < parca.Length; i++) { var p = parca[i]; float a0 = i * 360f / parca.Length + i % 3 * 9, uz = (24 + i * 7 % 22) * u, g = i % 5 * .07f, a = a0, r = uz, s0 = 0; if (faz == 1) { float s = (float)Math.Max(0, Math.Min(1, (t - .65 - g) / .9)); s0 = s > 0 ? Math.Min(1, s * 3) : 0; a = a0 - 70 * (1 - s); r = uz * (1.7f * (1 - s) + .12f * s); } else if (faz >= 2) { float s = (float)Math.Min(1, (t - fazT) / 1.2), k = 1 - (1 - s) * (1 - s); s0 = 1 - s; r = 3 * u + uz * 2.1f * k; } float d = a * (float)Math.PI / 180; p.otePx = r * (float)Math.Cos(d); p.otePy = r * (float)Math.Sin(d); p.solma = s0; p.Tasi(); }
            if (sayT >= 0) { var q = Kok.Bul("puan"); double o = Math.Min(1, (t - sayT) / .7), a = puan0 >= 0 ? puan0 : puan; if (q != null) { q.yazi[0].yazi = Kit.Sayi(a + (puan - a) * o); q.Tazele(); } if (o >= 1) sayT = -1; }
        }
        public override Dugum Ciz()
        {
            int g = Grup; string rk = "#" + Kademe.GrupRengi[g].ToString("x6"); var c = Css.Renk(rk); float W = Y.En, H = Y.Boy, b = Math.Min(H * .52f, W * .6f), vm = Math.Min(W, H) / 100, cx = W / 2, cy = H * .38f; string Kar(float o) { int K(int v, int z) => (int)(v * o + z * (1 - o)); return $"rgb({K(c.r, 10)},{K(c.g, 13)},{K(c.b, 18)})"; }
            var k = Dugum.Sutun().Ortala().Dolu().Zemin($"radial-gradient(60% 80% at 50% 38%,{Kar(.22f)},#05070a)").Tikla(Atla, true).Ad("yukselme").Solar(git ? 0 : 1);
            if (faz >= 2) { float rr = Math.Max(W, H) * .85f; k.Ekle(new Dugum().Kare(rr * 2).Mutlak(cy - rr, float.NaN, float.NaN, cx - rr).Saydam(g > 6 ? .34f : .2f).Cizim((d, m, o) => Isinlar(m, rr, c)).Canlandir(Canli.Don, 30)); }
            float hb = 40 * vm; k.Ekle(new Dugum().Kare(hb).Mutlak(cy - hb / 2, float.NaN, float.NaN, cx - hb / 2).Kose(hb / 2).Kenar(3, rk).Solar(0).Ad("halka")); int n = g > 6 ? 26 : 14; parca = new Dugum[n]; for (int i = 0; i < n; i++) k.Ekle(parca[i] = new Dugum().Kare(5).Mutlak(cy - 2, float.NaN, float.NaN, cx - 2).Kose(2.5f).Zemin(rk).Solar(0));
            float eb = Math.Min(H * .38f, 170); k.Ekle(new Dugum().Kare(b).Ekle(Dugum.Satir(Oge.Rozet(eski, eb)).Ortala().Dolu().Ad("eski").Solar(faz >= 2 ? 0 : 1), faz < 2 ? null : Dugum.Satir(Yeni3(g, b)).Ortala().Dolu().Ad("yeni").Solar(0)));
            Dugum Yz(Dugum d, int f) => f <= faz ? d.Canlandir(Canli.AsagidanGel, .4f) : d.Sonuk(); k.Ekle(Yz(Dugum.Yaz(yeni == Kademe.Fatih ? "ZİRVEDESİN" : YeniGrup ? "YENİ RÜTBE" : "RÜTBE YÜKSELDİ", 16, Tip.C7, rk).Italik().Lh(1.2f).Ara(4.2f).YOrta(), 3), Yz(Dugum.Yaz(Kademe.Ad(yeni), Math.Min(40, H * .11f), Tip.O7, "#fff").Lh(1.08f).YOrta().YGolge("0 0 24px " + rk), 3),
                Yz(Dugum.Satir(Dugum.Yaz(Kit.Sayi(faz >= 4 && sayT < 0 ? puan : puan0 >= 0 ? puan0 : puan), 21, Tip.O7, "#ffe04a").Lh(1).Tek().EnAz(70).YSag().Ad("puan"), Dugum.Yaz("puan", 15, Tip.B7).Lh(1)).Diz(Hiza.Orta).Bosluk(5), 4), string.IsNullOrEmpty(cerceve) ? null : Yz(Dugum.Satir(Oge.Avatar(Math.Min(74, H * .18f), Oge.Foto(A.Profil.Metin("foto")), O.Ben, A.Profil.Ad, cerceve, A.Rutbe.SezonNo, true), Dugum.Sutun(Dugum.Yaz("YENİ ÇERÇEVE AÇILDI", 11.5f, Tip.B7, rk).Lh(1.2f).Ara(.9f), Dugum.Yaz(Kademe.CerceveAdi(cerceve) + " çerçevesi", 16, Tip.O7).Lh(1.3f))).Diz(Hiza.Orta).Bosluk(20).Ic(5, 18, 5, 10).Dis(7, 0, 10, 0).Zemin("linear-gradient(90deg,transparent,rgba(255,255,255,.12) 20%,rgba(255,255,255,.12) 80%,transparent)"), 5));
            return k.Ekle(Dugum.Yaz(faz >= 5 ? "Devam etmek için dokun" : "Geçmek için dokun", 12, Tip.B5, "rgba(255,255,255,.6)").Lh(1).Mutlak(float.NaN, 14 + Y.GR, 8 + Y.GA));
        }
        Dugum Yeni3(int g, float b) { var o = O.Onizleme; string kim = "rutbe:" + g + ":giris"; return o != null && o.Var(kim) ? new Dugum().Kare(b).Sahne(kim).AyriCanvas() : Oge.Rozet(g == 9 ? 100 : g * 5, b * .82f, false); }
        static void Isinlar(SekilAgi m, float r, Renk c)
        {
            const int n = 20; for (int i = 0; i < n; i++) { double a = i * 2 * Math.PI / n, b = a + 5 * Math.PI / 180; float x1 = r + (float)Math.Cos(a) * r * .8f, y1 = r + (float)Math.Sin(a) * r * .8f, x2 = r + (float)Math.Cos(b) * r * .8f, y2 = r + (float)Math.Sin(b) * r * .8f; m.U(m.N(r, r, c), m.N(x1, y1, c.Alfa(0)), m.N(x2, y2, c.Alfa(0))); }
        }
    }

    /// <summary>Rütbe yükselme müziği (web/rutbe.js sesCal): dosyası yoktur, burada üretilir.</summary>
    public static class RutbeSesi
    {
        public const int Hz = 24000;
        public static float[] Uret(int g, bool yeni)
        {
            var o = new float[(int)(Hz * 6.2)]; int kok = new[] { 196, 208, 220, 233, 247, 262, 262, 277, 294, 294 }[g]; double[] C = g > 5 ? new[] { 1, 1.25, 1.5, 2, 2.5 } : new[] { 1, 1.25, 1.5, 2 }, N = { 1, 1.25, 1.5, 2, 2.5, 3, 4, 5, 6 }; Ruzgar(o);
            Nota(o, kok / 4.0, 1.62, 1.5, .5, 1, 400); for (int i = 0; i < C.Length; i++) Nota(o, kok * C[i], 1.62 + i * (yeni ? .07 : .04), 1.9, .1, 0, 2600); for (int i = 0; i < 4 + g / 2.0; i++) Nota(o, kok * 4 * N[i % 9], 2.15 + i * .075, .9, .05, 2, 9000);
            if (g > 5) { foreach (var c in C) { Nota(o, kok * 1.335 * c, 2.7, 1.1, .07, 0, 2600); Nota(o, kok * 1.5 * c, 3.2, 2.4, .1, 0, 2600); } Nota(o, kok / 2.0, 3.2, 2.2, .3, 1, 500); } for (int i = 0; i < o.Length; i++) { double v = o[i] * .32; o[i] = (float)(v > 1 ? 1 : v < -1 ? -1 : v); } return o;
        }
        /// <summary>tur 0 testere, 1 sinüs, 2 üçgen; süzgeç kesimi .12 sn'de açılır.</summary>
        static void Nota(float[] o, double f, double a, double s, double v, int tur, double kes)
        {
            int n0 = (int)(a * Hz), n = (int)((s + .05) * Hz); double faz = 0, x1 = 0, x2 = 0, y1 = 0, y2 = 0, b0 = 0, b1 = 0, a1 = 0, a2 = 0; for (int i = 0; i < n && n0 + i < o.Length; i++)
            {
                double t = (double)i / Hz, k = t < .03 ? v * t / .03 : v * Math.Pow(.0008 / v, Math.Min(1, (t - .03) / (s - .03))); if ((i & 63) == 0) { double fc = Math.Min(Hz * .45, kes * (.3 + .7 * Math.Min(1, t / .12))), w = 2 * Math.PI * fc / Hz, c = Math.Cos(w), q = Math.Sin(w) / (2 * Math.Pow(10, .05)), a0 = 1 + q; b1 = (1 - c) / a0; b0 = b1 / 2; a1 = -2 * c / a0; a2 = (1 - q) / a0; }
                double x = tur == 0 ? 2 * faz - 1 : tur == 1 ? Math.Sin(2 * Math.PI * faz) : 1 - 4 * Math.Abs(faz - .5); faz += f / Hz; faz -= Math.Floor(faz); double y = b0 * x + b1 * x1 + b0 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; o[n0 + i] += (float)(y * k);
            }
        }
        static void Ruzgar(float[] o)
        {
            var r = new Random(7); double x1 = 0, x2 = 0, y1 = 0, y2 = 0, b0 = 0, a1 = 0, a2 = 0; int n = (int)(1.7 * Hz); for (int i = 0; i < n; i++) { double t = (double)i / Hz, k = t < 1.55 ? .001 * Math.Pow(550, t / 1.55) : .55 * (1 - (t - 1.55) / .15); if ((i & 63) == 0) { double w = 2 * Math.PI * 240 * Math.Pow(3800.0 / 240, Math.Min(1, t / 1.6)) / Hz, q = Math.Sin(w) / 4.4, a0 = 1 + q; b0 = q / a0; a1 = -2 * Math.Cos(w) / a0; a2 = (1 - q) / a0; } double x = r.NextDouble() * 2 - 1, y = b0 * (x - x2) - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; o[i] += (float)(y * k); }
        }
    }

    public sealed partial class Oturum
    {
        RutbeOlayi bekleyenRutbe;
        /// <summary>Kendiliğinden gelen rütbe haberi: Fatih alındı ya da bırakıldı, sezon döndü (web/rutbe.js mesaj).</summary>
        void BaglanRutbe(AgIstemci a)
        {
            a.Rutbe.Degisti += () => { if (a != Istemci) return; var h = a.Profil.Ham; var r = a.Rutbe; h["kn"] = (double)r.EnIyiKademe; h["enk"] = (double)r.EnYuksek; if (r.Modlar.TryGetValue(r.AnaMod, out var m) && m != null) h["kp"] = (double)m.Puan; Duyur(Konu.Hesap); }; // gösterim alanları (web/rutbe.js al): kaydı sunucu yazar
            a.Rutbe.Olay += e => { if (a != Istemci) return; if (e.YeniSezon) { Y.Uyari(e.Sezon > 0 ? e.Sezon + ". sezon başladı" : "Yeni sezon başladı"); return; } if (e.YeniKademe > e.EskiKademe) { bekleyenRutbe = e; YukselmeGoster(); } else Y.Uyari($"Sezon sıralamasında ilk {Math.Max(1, a.Rutbe.FatihSayisi)} dışına çıktın · {Kademe.Ad(e.YeniKademe)}"); };
        }
        /// <summary>Maçtayken gelen yükselme lobiye dönünce gösterilir.</summary>
        public void YukselmeGoster() { if (bekleyenRutbe == null || !Lobide) return; var e = bekleyenRutbe; bekleyenRutbe = null; YukselmeAc(e.EskiKademe, e.YeniKademe, -1, e.Puan, e.AcilanCerceve); }
        /// <summary>Yükselme sahnesi; maç sonucu ekranı da bunu kullanır.</summary>
        public YukselmeEkrani YukselmeAc(int eski, int yeni, int puan0, int puan, string cerceve, Action bitince = null) { if (yeni <= eski) return null; return Y.Ac(new YukselmeEkrani { eski = eski, yeni = yeni, puan0 = puan0, puan = puan, cerceve = cerceve, kapaninca = bitince }); }
        public bool Lobide { get { foreach (var e in Y.Yigin) if (e is LobiEkrani) return true; return false; } }
    }
}
