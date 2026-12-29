using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Sezon, sıralama, rütbeler, çerçeveler ve geçmiş sezonlar (web/rutbe.js). Bütün sayılar sunucudan gelir; çerçeve seçimini de sunucu doğrular.</summary>
    public sealed class RutbeEkrani : Sayfa
    {
        static readonly (string k, string ad)[] Tab = { ("sezon", "SEZON"), ("sira", "SIRALAMA"), ("rutbe", "RÜTBELER"), ("cer", "ÇERÇEVELER"), ("gec", "GEÇMİŞ SEZONLAR") };
        static readonly string[] Mod = { "tekli", "ikili", "manga" }; static readonly string[] RpCer = { "kelebek", "ractac", "sezon1" };
        sealed class Tablo { public Siralama s; public string hata = "", saat = ""; public double al; }
        string tab = "sezon", smod = "genel", mod = "manga", hata = "", fil = "hepsi", secC; bool bak; int sz, secG = -1; bool ilk = true; readonly Dictionary<string, Tablo> sira = new Dictionary<string, Tablo>();
        public override Konu Konular => Konu.Hesap; Ag.Rutbe R => A.Rutbe; bool Var => R.SezonNo > 0;
        public void Sekme(string t) { tab = t; secG = -1; kayma["iz"] = 0; if (Acik) Yenile(); }
        public override void Acildi() { bak = O.Fpp; Cek(); }
        async void Cek() { try { await R.Yenile(); hata = ""; } catch (AgHata h) { hata = Hata(h); } if (ilk && Var) { ilk = false; mod = R.AnaMod.TrimEnd('1'); if (mod.Length == 0) mod = "manga"; } if (Acik) Yenile(); }
        public override void Saniye() { if (++sn % 30 == 0 || tab == "sira" && sn % 20 == 0) Yenile(); }
        int sn;
        static string N(double v) => Kit.Sayi(v); static string Kd(double v) => v.ToString("0.00", Kit.Tr); static string Tarih(double t) { if (t <= 0) return ""; var d = Oge.Tarih(t); return Oge.GunAy(t) + " " + d.Year; }
        static string Kalan(double ms) => ms <= 0 ? "bitiyor" : ms > 86400000 ? $"{(int)(ms / 86400000)} gün {(int)(ms % 86400000 / 3600000)} sa" : $"{(int)(ms / 3600000)} sa {(int)(ms % 3600000 / 60000)} dk";
        static string Renk(int g) => "#" + Kademe.GrupRengi[g].ToString("x6"); static string Saydam_(string h, float a) { var c = Css.Renk(h); return $"rgba({c.r},{c.g},{c.b},{a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"; }
        static string CerOto(int g) => g < 4 ? "" : g == 6 || g == 7 ? "tac" : Kademe.GrupKodu[g]; static int Sonraki(int g) { int i = g + 1; while (i < 9 && CerOto(i) == CerOto(g)) i++; return i; }
        ModRutbesi M(string m) => R.Modlar.TryGetValue(m, out var q) && q != null ? q : new ModRutbesi();

        public override Dugum Ciz()
        {
            var nav = Dugum.Sutun().Bosluk(5).En(112).Kucul(0); foreach (var t in Tab) { string k = t.k; bool on = tab == k; nav.Ekle(Dugum.Yaz(t.ad, 13, Tip.C6, on ? "#fff" : "#eef0f2").Lh(1.1f).Ara(.4f).Boy(44).Ic(4, 6, 4, 9).KenarS(3, on ? "#ffd65a" : "transparent").Zemin(on ? "linear-gradient(90deg,rgba(255,200,70,.34),rgba(255,200,70,.05))" : "rgba(255,255,255,.06)").Tikla(() => Sekme(k)).Ad("t:" + k)); }
            var sag = !Var ? null : Dugum.Sutun(Dugum.Yaz(R.SezonNo + ". SEZON", 15, Tip.O7, "#ffd65a").Lh(1.1f).YSag(), Dugum.Yaz(12, Tip.B5, "rgba(238,240,242,.85)", Dugum.P(Tarih(R.SezonBitis) + " · "), Dugum.P(Kalan(R.SezonBitis - AgSaat.Simdi), "#ffe9a0")).Lh(1.2f).YSag()); Dugum g;
            if (!A.Baglanti.Bagli && !Var) g = Bos("Sezon, sıralama ve rütbe puanı oyun sunucusunda tutulur. Sunucuya bağlanınca burada görünür."); else if (tab == "sira") g = Sira(); else if (tab == "rutbe") g = Rutbeler(); else if (tab == "cer") g = Cerceveler(); else if (!Var) g = hata.Length > 0 ? Kit.Bilgi(hata, false, Cek) : Kit.Bilgi("Yükleniyor…", true); else g = tab == "gec" ? Gecmis() : Sezon();
            return Kabuk(Baslik(tab == "sira" ? "SIRALAMA" : "RÜTBE"), sag, Dugum.Satir(nav, g.Esne().EnAz(0)).Diz(Hiza.Esnet).Bosluk(10).Ic(6, 0), "radial-gradient(46% 100% at 18% 45%,rgba(70,82,98,.55),transparent),linear-gradient(#141920,#0a0c0f)");
        }
        static Dugum Bos(string s) => Dugum.Yaz(s, 14, Tip.B5, "rgba(238,240,242,.7)").Lh(1.4f).YOrta().Ic(24, 12);
        Dugum Sol(int g, Dugum ust, string ad, params Dugum[] alt) => Dugum.Sutun(ust, Dugum.Yaz(ad, Y.Boy >= 600 ? 32 : 24, Tip.O7, Renk(g)).Lh(1.1f).YOrta().YGolge("0 2px 6px #000")).Ekle(alt).Ortala().Bosluk(3).En(Math.Max(170, Math.Min(320, (Y.En - 142) * .31f))).Kucul(0).Zemin($"radial-gradient(66% 66% at 50% 40%,{Saydam_(Renk(g), .3f)},transparent)");
        Dugum Rozet3(int g) { float b = Math.Min(Math.Max(170, Math.Min(320, (Y.En - 142) * .31f)), Y.Boy * .46f); return Onizle("rutbe:" + g, b, b, () => Oge.Rozet(g == 9 ? 100 : g * 5, b * .82f, false)); }
        static Dugum Kc(string s, string renk = "rgba(238,240,242,.88)") => Dugum.Yaz(s, 12, Tip.B5, renk).Lh(1.3f).YOrta();
        Dugum Mb(string ad, bool on, Action a, string kimlik) => Dugum.Yaz(ad, 13, Tip.C6, on ? "#1b1305" : Tema.Yazi).Lh(1).Tek().YOrta().Boy(36).Ic(0, 14).Kucul(0).Kose(2).Zemin(on ? "linear-gradient(#ffd65a,#e09a1f)" : "rgba(255,255,255,.07)").Kenar(1, on ? "#ffe9a0" : "rgba(255,255,255,.14)").Tikla(a).Ad(kimlik);
        Dugum BakB() => Dugum.Satir(Mb("3. Şahıs", !bak, () => { bak = false; Yenile(); }, "bak0"), Mb("1. Şahıs", bak, () => { bak = true; Yenile(); }, "bak1")).Bosluk(4);

        // ---------------------------------------------------------------- sezon
        Dugum Sezon()
        {
            var m = M(mod + (bak ? "1" : "")); int g = Kademe.Grup(m.Kademe); var (o, kal) = Kademe.Ilerleme(m.Puan, m.Kademe); int odG = Kademe.Grup(R.SezonEnYuksek);
            Dugum H(string ad, string v, int roz = -1) => Dugum.Sutun(Dugum.Yaz(ad, 11.5f, Tip.B5, "rgba(238,240,242,.75)").Lh(1.2f).Tek(), Dugum.Satir(roz >= 0 ? Oge.Rozet(roz, 26, false) : null, Dugum.Yaz(v, 16, Tip.O7).Lh(1.25f).Tek()).Diz(Hiza.Orta).Bosluk(5)).Ic(5, 8).Zemin("rgba(255,255,255,.06)").KenarS(2, "rgba(255,214,90,.5)");
            var mb = Dugum.Satir().Bosluk(4); foreach (var x in Mod) { string k = x; mb.Ekle(Mb(Kademe.ModAdi(k), mod == k, () => { mod = k; Yenile(); }, "mod:" + k)); } bool macVar = false; foreach (var q in R.Modlar.Values) if (q != null && q.Mac > 0) macVar = true;
            var t = new Dugum().Izgara(4).Bosluk(5).Ekle(H("Mevcut rütbe", Kademe.Ad(m.Kademe), m.Kademe).Kapla(2), H("En yüksek rütbe", Kademe.Ad(R.EnYuksek), R.EnYuksek).Kapla(2), H("Rütbe puanı", N(m.Puan)), H("Sonraki rütbeye", kal > 0 ? N(kal) + " puan" : "—"), H("Sezon bitişi", Tarih(R.SezonBitis)), H("Sıralama", m.Sira > 0 ? "#" + N(m.Sira) : "—"), H("Galibiyet", N(m.Galibiyet)), H("Toplam maç", N(m.Mac)), H("K/D", Kd((double)m.Oldurme / Math.Max(1, m.Olum))), H("Etkisiz", N(m.Oldurme)));
            Dugum Od(Dugum cer, string ad, string ac, bool uz) => Dugum.Satir(cer, Dugum.Sutun(Dugum.Yaz(ad, 13.5f, Tip.C7).Lh(1.2f), Dugum.Yaz(ac, 11.5f, Tip.B5, "rgba(238,240,242,.82)").Lh(1.35f)).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(9).Ic(7, 9).Zemin(uz ? "rgba(255,255,255,.05)" : "linear-gradient(90deg,rgba(255,214,90,.16),rgba(255,255,255,.04))");
            var od = new List<Dugum>(); if (CerOto(odG).Length > 0) od.Add(Od(Oge.Cerceve(CerOto(odG) + "." + R.SezonNo, 64), $"{Kademe.CerceveAdi(CerOto(odG))} · {R.SezonNo}. Sezon çerçevesi", "Bu sezonki en yüksek rütbenin damgalı çerçevesi. Sezon bitince kalıcı olarak koleksiyonuna eklenir" + (macVar ? "." : " (en az bir rütbeli maç gerekir)."), false));
            if (odG < 9) { int s = Sonraki(odG); od.Add(Od(Oge.Cerceve(CerOto(Math.Max(4, s)), 64), "Sıradaki: " + Kademe.GrupAdi[s], odG == 8 ? $"As Hâkimi eşiğini geçip sezon sıralamasında ilk {R.FatihSayisi} içine gir." : CerOto(odG).Length > 0 ? "Yeni profil çerçevesi" : "Profil çerçeveleri Elmas rütbesinden başlar", true)); }
            Dugum H4(string s) => Dugum.Yaz(s, 13, Tip.C7, "#ffd65a").Lh(1.2f).Ara(1).Dis(3, 0, 0, 0); Dictionary<string, object> son = R.GecmisSezonlar.Count > 0 ? R.GecmisSezonlar[0] as Dictionary<string, object> : null;
            var gec = son != null ? Dugum.Satir(Oge.Rozet(S(son, "en"), 30, false), Dugum.Yaz(S(son, "no") + ". Sezon", 13, Tip.B7).Lh(1.2f), Dugum.Yaz("en yüksek " + Kademe.Ad(S(son, "en")), 13, Tip.B5).Lh(1.2f).Esne(), Dugum.Yaz("TÜMÜ", 13, Tip.B5, "#ffd65a").Lh(1.2f)).Diz(Hiza.Orta).Bosluk(9).BoyAz(44).Ic(4, 10).Kose(2).Zemin("rgba(255,255,255,.06)").Tikla(() => Sekme("gec")) : Dugum.Yaz("Bu, oynadığın ilk sezon. Bitince sonucun burada kalır.", 11.5f, Tip.B5, "rgba(238,240,242,.82)").Lh(1.3f);
            return Dugum.Satir(Sol(g, Rozet3(g), Kademe.Ad(m.Kademe), new Dugum().EnY(82).Boy(7).Kose(4).Kirp().Zemin("rgba(255,255,255,.16)").Ekle(new Dugum().EnY((float)o * 100).BoyY(100).Zemin("linear-gradient(90deg,#ff9a2b,#ffe04a)")), kal > 0 ? Dugum.Yaz(12, Tip.B5, "rgba(238,240,242,.88)", Dugum.P(Kademe.Ad(m.Kademe + 1) + " için "), Dugum.P(N(kal), "#ffe04a", 0, Tip.B7), Dugum.P(" puan")).Lh(1.3f).YOrta().Dis(3, 0, 0, 0) : Kc(m.Kademe >= Kademe.Fatih ? "Sezon sıralamasında ilk " + R.FatihSayisi : "En yüksek yıldız")),
                Dugum.Sutun(Dugum.Satir(BakB(), mb).Bosluk(14), t, H4("SEZON ÖDÜLLERİ"), new Dugum().Izgara(Math.Max(1, od.Count)).Bosluk(6).Ekle(od), H4("SEZON GEÇMİŞİ"), gec, Dugum.Yaz("Sezon, RP ile aynı gün gece 03.00’te biter ve bütün rütbe puanları sıfırlanır. Kazandığın çerçeveler silinmez.", 11.5f, Tip.B5, "rgba(238,240,242,.82)").Lh(1.3f)).Bosluk(7).Ic(0, 4, 8, 0).Kaydir("iz").Esne().EnAz(0)).Diz(Hiza.Esnet).Bosluk(10);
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
            var mb = Dugum.Satir().Bosluk(4); if (sz == 0) mb.Ekle(Mb("Genel", mo == "genel", () => { smod = "genel"; kayma["iz"] = 0; Yenile(); }, "smod:genel")); foreach (var x in Mod) { string q = x; mb.Ekle(Mb(Kademe.ModAdi(q), mo == q, () => { smod = q; kayma["iz"] = 0; Yenile(); }, "smod:" + q)); }
            Dugum sec = null; if (no > 1) sec = Dugum.Satir(Dugum.Sim("so_sol", 12), Dugum.Yaz(sz > 0 ? sz + ". Sezon" : "Bu sezon", 13, Tip.B7).Lh(1).Tek().EnAz(64).YOrta(), Dugum.Sim("ok_ince", 12)).Diz(Hiza.Orta).Bosluk(4).Boy(36).Ic(0, 10).Kose(2).Zemin("#222a33").Kenar(1, "rgba(255,255,255,.2)").Tikla(() => { int en = Math.Max(1, no - 11); sz = sz == 0 ? no - 1 : sz - 1 >= en ? sz - 1 : 0; kayma["iz"] = 0; Yenile(); }).Ad("sezonsec");
            bool dar = Y.En <= 760, buyuk = Y.Boy >= 600; float bh = buyuk ? 58 : 46; float[] kol = dar ? new[] { 30f, 50, -1.3f, -1.2f, -.7f, -.9f, -.5f } : buyuk ? new[] { 60f, 60, -1.5f, -1.3f, -.8f, -.9f, -.6f } : new[] { 40f, 54, -1.5f, -1.3f, -.8f, -.9f, -.6f };
            Dugum Bh(string s) => Dugum.Yaz(s, 12.5f, Tip.C6, "#b9c1c8").Lh(1).Tek(); var bas = new Dugum().Izgara(kol).Bosluk(6).Diz(Hiza.Orta).Boy(24).Ic(5.5f, 8).Kucul(0).Zemin("rgba(255,255,255,.08)").Ekle(Bh("Sıra"), new Dugum(), Bh("Oyuncu"), Bh("Rütbe"), Bh("Puan"), Bh("Galibiyet / Maç"), Bh("K/D"));
            Dugum Sat(SiralamaSatiri r, bool ben)
            {
                string gid = r.Kisi.Gid; string[] ur = { "", "#ffd65a", "#dfe7ef", "#e0a070" }, uz = { "", "linear-gradient(90deg,rgba(255,200,60,.3),transparent 60%)", "linear-gradient(90deg,rgba(205,218,232,.22),transparent 60%)", "linear-gradient(90deg,rgba(208,138,85,.26),transparent 60%)" }; int u = r.Sira > 0 && r.Sira < 4 ? r.Sira : 0; bool kendi = gid == O.Ben;
                return new Dugum().Izgara(kol).Bosluk(6).Diz(Hiza.Orta).Boy(bh).Ic(0, 8).Zemin(ben ? "rgba(90,170,255,.16)" : u > 0 ? uz[u] : null).KenarA(1, "rgba(255,255,255,.1)").Tikla(() => O.KartAc(gid)).Ad("s:" + gid).Ekle(Dugum.Yaz(r.Sira > 0 ? r.Sira.ToString() : "—", 19, Tip.O7, u > 0 ? ur[u] : "#eef1f3").Lh(1).YOrta().Tek(), kendi ? Oge.Benim(A, bh - 6) : Oge.Avatar(bh - 6, null, gid, r.Kisi.Ad, r.Kisi.Cerceve, R.SezonNo),
                    Dugum.Satir(Oge.Bayrak(r.Kisi.Ulke, 11), Dugum.Yaz(r.Kisi.Ad, 16, Tip.C6).Lh(1.15f).Tek()).Diz(Hiza.Orta).Bosluk(5).Kirp(), Dugum.Satir(Oge.Rozet(r.Kademe, 26, false), Dugum.Yaz(Kademe.Ad(r.Kademe), 14, Tip.C6).Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(6), Dugum.Yaz(N(r.Puan), 17, Tip.O7, "#ffe04a").Lh(1).Tek(), Dugum.Yaz(r.Mac > 0 ? N(r.GalibiyetOrani) + " / " + N(r.Mac) : "", 14, Tip.C6, "rgba(238,241,243,.85)").Lh(1).Tek(), Dugum.Yaz(r.Mac > 0 ? Kd(r.Kd) : "", 14, Tip.C6, "rgba(238,241,243,.85)").Lh(1).Tek());
            }
            Dugum L; if (!A.Baglanti.Bagli && v.s == null) L = Bos("Sezon, sıralama ve rütbe puanı oyun sunucusunda tutulur. Sunucuya bağlanınca burada görünür.").Esne(); else if (v.hata.Length > 0) L = Bos(v.hata).Esne(); else if (v.s == null) L = Bos("Yükleniyor…").Esne(); else if (v.s.Satirlar.Length == 0) L = Bos("Bu sezonda bu modda henüz rütbeli maç oynanmadı. İlk sıra seni bekliyor.").Esne(); else { var q = v.s.Satirlar; L = Dugum.Liste(q.Length, 1, bh, 0, i => Sat(q[i], q[i].Kisi.Gid == O.Ben)).Kaydir("iz").Esne().BoyAz(0); }
            return Dugum.Sutun(Dugum.Satir(BakB(), mb, sec, new Dugum().Esne(), Dugum.Yaz(v.s != null ? N(v.s.Toplam) + " oyuncu · " + v.saat + " güncellendi" : "", 12, Tip.B5, "rgba(238,240,242,.75)").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(16).Kucul(0), bas, L, v.s != null && v.s.Ben != null ? Dugum.Sutun(Sat(v.s.Ben, true)).KenarU(2, "#ffd65a").Kucul(0) : null).Bosluk(4);
        }

        // ---------------------------------------------------------------- rütbeler
        int EnGrup => Math.Max(Kademe.Grup(A.Profil.KademeEn), Kademe.Grup(Kademe.No(A.Profil.KademePuaniEn)));
        Dugum Rutbeler()
        {
            int g0 = Kademe.Grup(A.Profil.Kademe), g = secG >= 0 ? secG : g0, en = EnGrup; string fs = (R.FatihSayisi > 0 ? R.FatihSayisi : 100).ToString(); string es = g == 9 ? $"En az As Hâkimi ({N(Kademe.Hakim)} puan) ve sezon sıralamasında ilk {fs}. Yalnız sunucu verir." : N(Kademe.Taban(g * 5)) + " puandan başlar · " + (g < 6 ? "I–V alt kademe" : g < 8 ? "5 yıldız" : "her 150 puan bir yıldız");
            var iz = new Dugum().Izgara(5).Bosluk(6).Ic(1, 5, 8, 1).Kaydir("iz").Esne().EnAz(0); float rb = Math.Min(74, Y.Boy * .18f);
            for (int i = 0; i < 10; i++) { int j = i; var r = Oge.Rozet(i == 9 ? 100 : i * 5, rb, false); if (i > en) r.Saydam(.55f); iz.Ekle(Dugum.Sutun(r, Dugum.Yaz(Kademe.GrupAdi[i], 14, Tip.O7).Lh(1.2f).Tek(), Dugum.Yaz(i == 9 ? "İlk " + fs : N(Kademe.Taban(i * 5)), 11.5f, Tip.B5, "rgba(238,240,242,.75)").Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(1).Ic(7, 3, 6, 3).Kose(2).Zemin(i == g0 ? "linear-gradient(rgba(255,214,90,.3),rgba(30,26,14,.7))" : "linear-gradient(rgba(70,78,88,.36),rgba(20,24,29,.6))").Kenar(1, "rgba(255,255,255,.08)").KenarU(3, Renk(i)).Tikla(() => { secG = j; Yenile(); }).Ad("r:" + i).Ekle(i == g ? new Dugum().Mutlak(-4, -2, -2, -2).Kenar(2, "#ffd65a").Kose(3) : null)); }
            string od = CerOto(g); return Dugum.Satir(Sol(g, Rozet3(g), Kademe.GrupAdi[g], Kc(es), Kc((g > en ? "Açılacaklar" : "Açıldı") + ": " + (od.Length > 0 && od == Kademe.GrupKodu[g] ? Kademe.GrupAdi[g] + " çerçevesi" : od.Length > 0 ? Kademe.CerceveAdi(od) + " çerçevesi" : Kademe.GrupAdi[g] + " rozeti"))), iz).Diz(Hiza.Esnet).Bosluk(10);
        }

        // ---------------------------------------------------------------- çerçeveler
        Dugum Cerceveler()
        {
            var p = A.Profil; string su = p.Cerceve.Length > 0 && Kademe.CerceveAcik(p.Cerceve, p) ? p.Cerceve : "", s = secC ?? su, foto = Oge.Foto(p.Metin("foto")); string Gor(string c) => c == "" ? CerOto(Kademe.Grup(p.Kademe)) : c == "yok" ? "" : c; Dugum Av(string c, float b, bool tam) => Oge.Avatar(b, foto, O.Ben, p.Ad, Gor(c), R.SezonNo, tam);
            var L = new List<string>(); if (fil == "hepsi") { L.Add(""); L.Add("yok"); } if (fil != "sezon") { foreach (var c in new[] { "elmas", "tac", "ashakim", "fatih", RpCer[0], RpCer[1], RpCer[2] }) if (fil == "hepsi" || Kademe.CerceveAcik(c, p)) L.Add(c); } var es = new List<string>(p.SezonCerceveleri); es.Sort((a, b) => { Kademe.CerceveCoz(a, out _, out int g1, out int s1); Kademe.CerceveCoz(b, out _, out int g2, out int s2); return s1 != s2 ? s2 - s1 : g2 - g1; }); foreach (var c in es) if (Kademe.CerceveCoz(c, out _, out _, out _)) L.Add(c);
            bool ac = Kademe.CerceveAcik(s, p), dog = Kademe.CerceveCoz(s, out _, out int zg, out int zs); string fs = (R.FatihSayisi > 0 ? R.FatihSayisi : 100).ToString(), yz = s == "" ? "Güncel rütbenin çerçevesi kendiliğinden takılır (Elmas ve üstü)." : s == "yok" ? "Fotoğrafın çerçevesiz görünür." : ac ? zs > 0 ? zs + ". sezon başarın · kalıcı" : "Kazanıldı · kalıcı" : zg == 99 ? "Kilitli · RP sezon ödülü" : zg == 9 ? "Kilitli · sezon sıralamasında ilk " + fs : dog ? $"Kilitli · {Kademe.GrupAdi[zg]} rütbesine ulaş ({N(Kademe.Taban(zg * 5))} puan)" : "";
            Kademe.CerceveCoz(Gor(s), out _, out int gg, out _); if (gg < 0 || gg > 9) gg = 0; float cb = Math.Min(Math.Max(170, Math.Min(320, (Y.En - 142) * .31f)) * .7f, Y.Boy * .4f) * 1.2f; bool tak = ac && s != su && A.Baglanti.Bagli;
            var g = new Dugum().Izgara(5).Bosluk(6); float ab = Math.Min(80, Y.Boy * .2f); foreach (var x in L) { string c = x; bool a = Kademe.CerceveAcik(c, p); var av = Av(c, ab, false); if (!a) av.Saydam(.45f); g.Ekle(Dugum.Sutun(av, Dugum.Yaz(Kademe.CerceveAdi(c), 13, Tip.C6).Lh(1.2f).Tek().YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Bosluk(3).Ic(9, 3, 6, 3).Kirp().Kose(2).Zemin(c == s ? "rgba(255,214,90,.14)" : "rgba(255,255,255,.05)").Kenar(1, c == s ? "#ffd65a" : "rgba(255,255,255,.08)").Tikla(() => { secC = c; Yenile(); }).Ad("c:" + c).Ekle(c == su ? Dugum.Sim("onay", 11, "#ffe04a").Mutlak(5, 5) : !a ? Dugum.Sim("kilit", 12, "#cfd6dc").Mutlak(4, 5) : null)); }
            Dugum Fb(string k, string ad) => Mb(ad, fil == k, () => { fil = k; kayma["iz"] = 0; Yenile(); }, "f:" + k);
            var dg = Dugum.Yaz(s == su ? "TAKILI" : !ac ? "KİLİTLİ · ÖN İZLEME" : A.Baglanti.Bagli ? "KULLAN" : "SUNUCU GEREKLİ", 14, Tip.O7, "#1b1305").Lh(1).Tek().YOrta().Boy(42).Ic(0, 20).Dis(5, 0, 0, 0).Kose(4).Zemin(Tema.AltinZemin).Kenar(1, "#ffe39b").Tikla(() => Is(async () => { await R.CerceveSec(s); Y.Uyari(s == "yok" ? "Çerçeve çıkarıldı" : "Çerçeve takıldı"); O.Duyur(Konu.Hesap); }, h => Y.Uyari(h))).Etkin(tak && !Mesgul).Ad("cerTak");
            return Dugum.Satir(Sol(gg, Av(s, cb, true).Dis(0, 0, cb * .05f, 0), Kademe.CerceveAdi(s), Kc(yz).EnCok(220), dg), Dugum.Sutun(Dugum.Satir(Fb("hepsi", "Tümü"), Fb("acik", "Kazanılan"), Fb("sezon", "Geçmiş sezon")).Bosluk(4), L.Count > 0 ? g : Bos(fil == "sezon" ? "Sezon damgalı çerçeven henüz yok. Bir sezonu rütbeli maç oynayarak bitirince o sezonun çerçevesi buraya eklenir." : "Henüz yok.")).Bosluk(7).Ic(0, 4, 8, 0).Kaydir("iz").Esne().EnAz(0)).Diz(Hiza.Esnet).Bosluk(10);
        }

        // ---------------------------------------------------------------- geçmiş sezonlar
        Dugum Gecmis()
        {
            var L = Dugum.Sutun().Bosluk(6).Ic(0, 4, 8, 0).Kaydir("iz"); if (R.GecmisSezonlar.Count == 0) return L.Ekle(Bos("Tamamladığın sezon yok. Sezon bitince rütben, sıralaman ve çerçeven burada kalıcı olarak saklanır."));
            foreach (var x in R.GecmisSezonlar)
            {
                if (!(x is Dictionary<string, object> s)) continue; int en = S(s, "en"), kn = S(s, "kn"), no = S(s, "no"); var m = s.TryGetValue("m", out var mv) ? mv as Dictionary<string, object> : null; var gm = Dugum.Sutun().Bosluk(2).Esne().EnAz(0);
                if (m != null) foreach (var k in new[] { "tekli", "ikili", "manga", "tekli1", "ikili1", "manga1" }) if (m.TryGetValue(k, out var qv) && qv is Dictionary<string, object> q && (!k.EndsWith("1", StringComparison.Ordinal) || S(q, "mac") > 0)) gm.Ekle(Dugum.Yaz(12.5f, Tip.B5, "#eef0f2", Dugum.P(Kademe.ModAdi(k) + "  ", "#ffd65a", 0, Tip.B7), Dugum.P($"{Kademe.Ad(S(q, "kn"))} · {N(S(q, "kp"))} puan · {S(q, "win")}/{S(q, "mac")} galibiyet · K/D {Kd((double)S(q, "kill") / Math.Max(1, S(q, "olum")))}"), Dugum.P(S(q, "sira") > 0 ? " · #" + S(q, "sira") : "", "#ffe04a")).Lh(1.35f));
                Dugum Sr(int k, string t) => Dugum.Satir(Oge.Rozet(k, 26, false), Dugum.Yaz(t + " " + Kademe.Ad(k), 13, Tip.B5).Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(4); double b0 = Sd(s, "bas");
                L.Ekle(Dugum.Satir(Oge.Cerceve(CerOto(Kademe.Grup(en)) + "." + no, 64) ?? Oge.Rozet(en, 56, false).Dis(4), Dugum.Sutun(Dugum.Yaz(no + ". Sezon", 16, Tip.O7).Lh(1.2f), b0 > 0 ? Dugum.Yaz(Tarih(b0) + " – " + Tarih(Sd(s, "bit")), 11.5f, Tip.B5, "rgba(238,240,242,.7)").Lh(1.2f) : null, Sr(en, "En yüksek"), Sr(kn, "Bitiş")).Bosluk(1).EnAz(190).Kucul(0), gm).Diz(Hiza.Orta).Bosluk(12).Ic(6, 10).Zemin("rgba(255,255,255,.05)"));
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
            int g = Grup; string rk = "#" + Kademe.GrupRengi[g].ToString("x6"); var c = Css.Renk(rk); string Rk(float a) => $"rgba({c.r},{c.g},{c.b},{a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)})"; float W = Y.En, H = Y.Boy, b = Math.Min(H * .52f, W * .6f), vm = Math.Min(W, H) / 100, cx = W / 2, cy = H * .38f; string Kar(float o) { int K(int v, int z) => (int)(v * o + z * (1 - o)); return $"rgb({K(c.r, 10)},{K(c.g, 13)},{K(c.b, 18)})"; }
            var k = Dugum.Sutun().Ortala().Dolu().Zemin($"radial-gradient(60% 80% at 50% 38%,{Kar(.22f)},#05070a)").Tikla(Atla, true).Ad("yukselme").Solar(git ? 0 : 1);
            if (faz >= 2) { float rr = Math.Max(W, H) * .85f; k.Ekle(new Dugum().Kare(rr * 2).Mutlak(cy - rr, float.NaN, float.NaN, cx - rr).Saydam(g > 6 ? .34f : .2f).Cizim((d, m, o) => Isinlar(m, rr, c)).Canlandir(Canli.Don, 30)); }
            float hb = 40 * vm; k.Ekle(new Dugum().Kare(hb).Mutlak(cy - hb / 2, float.NaN, float.NaN, cx - hb / 2).Kose(hb / 2).Kenar(3, rk).Solar(0).Ad("halka")); int n = g > 6 ? 26 : 14; parca = new Dugum[n]; for (int i = 0; i < n; i++) k.Ekle(parca[i] = new Dugum().Kare(5).Mutlak(cy - 2, float.NaN, float.NaN, cx - 2).Kose(2.5f).Zemin(rk).Solar(0));
            float eb = Math.Min(H * .38f, 170); k.Ekle(new Dugum().Kare(b).Ekle(Dugum.Satir(Oge.Rozet(eski, eb)).Ortala().Dolu().Ad("eski").Solar(faz >= 2 ? 0 : 1), faz < 2 ? null : Dugum.Satir(Yeni3(g, b)).Ortala().Dolu().Ad("yeni").Solar(0)));
            Dugum Yz(Dugum d, int f) => f <= faz ? d.Canlandir(Canli.AsagidanGel, .4f) : d.Sonuk(); k.Ekle(Yz(Dugum.Yaz(yeni == Kademe.Fatih ? "ZİRVEDESİN" : YeniGrup ? "YENİ RÜTBE" : "RÜTBE YÜKSELDİ", 16, Tip.C7, rk).Italik().Lh(1.2f).Ara(4.2f).YOrta(), 3), Yz(Dugum.Yaz(Kademe.Ad(yeni), Math.Min(40, H * .11f), Tip.O7, "#fff").Lh(1.08f).YOrta().YGolge("0 0 24px " + rk), 3),
                Yz(Dugum.Satir(Dugum.Yaz(Kit.Sayi(faz >= 4 && sayT < 0 ? puan : puan0 >= 0 ? puan0 : puan), 21, Tip.O7, "#ffe04a").Lh(1).Tek().EnAz(70).YSag().Ad("puan"), Dugum.Yaz("puan", 15, Tip.B7).Lh(1)).Diz(Hiza.Orta).Bosluk(5), 4), string.IsNullOrEmpty(cerceve) ? null : Yz(Dugum.Satir(Oge.Avatar(Math.Min(74, H * .18f), Oge.Foto(A.Profil.Metin("foto")), O.Ben, A.Profil.Ad, cerceve, A.Rutbe.SezonNo, true), Dugum.Sutun(Dugum.Yaz("YENİ ÇERÇEVE AÇILDI", 11.5f, Tip.B7, rk).Lh(1.2f).Ara(.9f), Dugum.Yaz(Kademe.CerceveAdi(cerceve) + " çerçevesi", 16, Tip.O7).Lh(1.3f))).Diz(Hiza.Orta).Bosluk(20).Ic(5, 18, 5, 10).Dis(7, 0, 10, 0).Zemin("linear-gradient(90deg,transparent,rgba(255,255,255,.12) 20%,rgba(255,255,255,.12) 80%,transparent)"), 5));
            return k.Ekle(Dugum.Yaz(faz >= 5 ? "Devam etmek için dokun" : "Geçmek için dokun", 12, Tip.B5, "rgba(255,255,255,.6)").Lh(1).Mutlak(float.NaN, 14 + Y.GR, 8 + Y.GA));
        }
        Dugum Yeni3(int g, float b) { var o = O.Uygulama.Onizleme; string kim = "rutbe:" + g + ":giris"; return o != null && o.Var(kim) ? new Dugum().Kare(b).Sahne(kim).AyriCanvas() : Oge.Rozet(g == 9 ? 100 : g * 5, b * .82f, false); }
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
