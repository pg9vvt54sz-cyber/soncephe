using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Şans sandığı (web/sans.js): olasılıklar, eşya ızgarası, 1 ve 10 çevirme, ışığın dolaştığı sahne ve sonuç. Çıkan eşya sunucudan gelir.
    /// Web'de sandık şimdilik kapalıdır (SANS_ACIK = false); lobide düğmesi yoktur, yalnız envanterdeki "SANDIĞA GİT" açar.
    /// </summary>
    public sealed class SansEkrani : Sayfa
    {
        static readonly (string k, string ad)[] Kat_ = { ("", "Tümü"), ("d", "Silah"), ("a", "Araç"), ("k", "Ganimet sandığı"), ("b", "Bıçak"), ("e", "Eldiven"), ("y", "Kıyafet") };
        static readonly string[] Renk = { "#7d8a94", "#a9bac8", "#4fb3ff", "#c77dff", "#ffb02e" };
        public string sec = ""; string kat = "", hata = ""; public override Konu Konular => Konu.Cuzdan | Konu.Hesap;
        // çevirme: 0 yok, 1 dönüyor, 2 yavaşlıyor, 3 sonuç
        int asama, isik, adet, kalanAdim, toplamAdim; double sonraki, bas; bool atla; SansSonucu[] sonuc; (Esya e, int uc)[] halka;
        Sans S => A.Sans; bool Hazir => S.Liste.Count > 0;
        public override void Acildi() => Cek();
        async void Cek() { hata = ""; if (!A.Baglanti.Bagli) hata = "Şans sandığı oyun sunucusuna bağlıyken çalışır."; else try { await S.Yenile(); } catch (AgHata h) { hata = Hata(h); } if (Acik) Yenile(); }
        public override void Geri() { if (asama == 1 || asama == 2) { atla = true; return; } if (asama == 3) { asama = 0; Yenile(); return; } Kapat(); }

        static double Say(object o) => o is double d ? d : 0;
        double Oran(int sn) => S.Tablolar.TryGetValue("oran", out var o) ? o is List<object> l ? sn < l.Count ? Say(l[sn]) : 0 : o is Dictionary<string, object> d && d.TryGetValue(sn.ToString(), out var v) ? Say(v) : 0 : 0;
        double Iade(int sn) => S.Tablolar.TryGetValue("iade", out var o) ? o is List<object> l ? sn < l.Count ? Say(l[sn]) : 0 : o is Dictionary<string, object> d && d.TryGetValue(sn.ToString(), out var v) ? Say(v) : 0 : 0;
        static string Yuz(double p) => "%" + (p / 100).ToString("0.###", Kit.Tr);
        List<(Esya e, int sn)> Esyalar() { var L = new List<(Esya, int)>(); foreach (var x in S.Liste) if (x is List<object> l && l.Count > 1) { var e = EsyaKatalogu.Hak(l[0] as string); if (e != null) L.Add((e, (int)Say(l[1]))); } return L; }
        int Adet(int sn) { int n = 0; foreach (var x in S.Liste) if (x is List<object> l && l.Count > 1 && (int)Say(l[1]) == sn) n++; return n; }
        int Fiyat(int n) => n == 1 ? S.TekFiyat : S.OnFiyat;

        public override Dugum Ciz()
        {
            var bas = Baslik("ŞANS SANDIĞI"); var sag = Dugum.Satir(Dugum.Sim("uc_yildiz", 15), Dugum.Yaz(A.Cuzdan.Biliniyor ? Kit.Sayi(A.Cuzdan.Uc) : "–", 16, Tip.C7, "#ffe2a0").Lh(1).Tek(), Dugum.Yaz("UC", 16, Tip.C7, "#ffe2a0").Lh(1).Tek()).Ortala().Bosluk(5).Ic(0, 12).Boy(32).Kose(16).Zemin("rgba(255,201,77,.14)");
            if (!Hazir) return Kabuk(bas, sag, Kit.Bilgi(hata.Length > 0 ? hata : "Sandık açılıyor…", hata.Length == 0, hata.Length > 0 ? Cek : (Action)null)); var k = Kabuk(bas, sag, Dugum.Satir(Sol(), Sag()).Bosluk(12).Diz(Hiza.Esnet).Ic(8, 0)); if (asama == 1 || asama == 2) k.Ekle(Sahne_()); else if (asama == 3) k.Ekle(Sonuc()); return k;
        }
        Dugum Sol()
        {
            Dugum H(string s, string kk = null) => Dugum.Yaz(14, Tip.C7, "#ffd98a", Dugum.P(s), Dugum.P(kk == null ? "" : "  " + kk, "#aeb7be", 0, Tip.C6)).Lh(1.2f).Ara(.4f).Dis(8, 0, 3, 0); Dugum P(string s) => Dugum.Yaz(s, 12.5f, Tip.B5, "#c3cad0").Lh(1.4f).Dis(4, 0);
            var t = Dugum.Sutun(); void Sr(string a, string b, string c, string r) => t.Ekle(Dugum.Satir(Dugum.Yaz(a, 13, Tip.B7, r ?? "#c3cad0").Lh(1.2f).Tek().Esne(r == null ? 2 : 1), b == null ? null : Dugum.Yaz(b, 13, Tip.B5, "#c3cad0").Lh(1.2f).Tek().Esne(), Dugum.Yaz(c, 13, Tip.B7, "#fff").Lh(1.2f).Tek()).Ic(3, 4).KenarA(1, "rgba(255,255,255,.08)")); for (int s = 4; s > 0; s--) Sr(EsyaKatalogu.Nadirlik[s], Adet(s) + " eşya", Yuz(Oran(s)), Renk[s]);
            if (S.Tablolar.TryGetValue("teselli", out var te) && te is List<object> tl) foreach (var x in tl) if (x is List<object> l && l.Count > 1) Sr(Kit.Sayi(Say(l[0])) + " UC teselli", null, Yuz(Say(l[1])), null); double gun = S.Tablolar.TryGetValue("kazanc", out var kz) && kz is Dictionary<string, object> kd && kd.TryGetValue("gun", out var gv) ? Say(gv) : 0;
            return Dugum.Sutun(Dugum.Satir(Dugum.Sim("sans_sandik", 84)).Ortala().Boy(92).Kose(6).Zemin("radial-gradient(50% 50% at 50% 60%,rgba(255,176,46,.38),transparent 68%)").Kucul(0), H("OLASILIKLAR", "her çevirmede"), t, P($"Aynı nadirlikteki eşyaların şansı eşittir. Sende olan bir eşya yeniden çıkarsa UC iadesi alırsın: Sıradan {Iade(1)}, Nadir {Iade(2)}, Destansı {Iade(3)}, Efsane {Iade(4)}."), H("UC NASIL KAZANILIR"), P($"Oyuna her gün girince {gun} UC. RP ödüllerinde de UC var. Maçlar UC vermez.")).En(Math.Max(178, Math.Min(290, Y.En * .27f))).Kucul(0).Ic(0, 8, 8, 0).Kaydir("sol");
        }
        Dugum Sag()
        {
            var L = Esyalar(); int top = L.Count, var = 0; Esya s = null; int ssn = 0; foreach (var x in L) { if (O.Dolap.Acik(x.e)) var++; if (x.e.Hak == sec) { s = x.e; ssn = x.sn; } } if (kat.Length > 0) L.RemoveAll(x => x.e.Hak[0] != kat[0]); L.Sort((a, b) => b.sn - a.sn);
            var nav = Dugum.Satir().Bosluk(2).Kaydir("kat", 2).Kucul(0); foreach (var k in Kat_) { string kk = k.k; nav.Ekle(Dugum.Yaz(k.ad, 14, Tip.C6, kat == kk ? "#fff" : "#b9c1c8").Lh(1).Tek().YOrta().Ic(0, 11).Boy(36).Kucul(0).KenarA(2, kat == kk ? "#ffc94d" : "transparent").Tikla(() => { kat = kk; kayma["iz"] = 0; Yenile(); })); }
            var iz = new Dugum().IzgaraEn(98).Bosluk(6).Ic(6, 4, 6, 2).Kaydir("iz").Esne().BoyAz(0); foreach (var x in L) { var e = x.e; iz.Ekle(Kutu(e, 0, x.sn, 84, O.Dolap.Acik(e) ? "SENDE" : null, "#2f8a48", "#fff").Kenar(e.Hak == sec ? 2 : 1, e.Hak == sec ? "#ffc94d" : "rgba(255,255,255,.1)").Tikla(() => { sec = e.Hak; Yenile(); })); }
            Dugum Cv(int n) { bool az = A.Cuzdan.Uc < Fiyat(n) && S.Belirsiz != n; return Dugum.Sutun(Dugum.Yaz(n + " ÇEVİR", 17, Tip.C7, n == 10 ? "#1b1305" : Tema.Yazi).Lh(1).Ara(.5f).Tek(), Dugum.Satir(Dugum.Sim("uc_yildiz", 15), Dugum.Yaz(Kit.Sayi(Fiyat(n)) + " UC", 13, Tip.C7, n == 10 ? "#1b1305" : Tema.Yazi).Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(4)).Ortala().Bosluk(3).EnAz(118).Boy(48).Kucul(0).Ic(0, 14).Kose(5).Zemin(n == 10 ? Tema.AltinZemin : Tema.DugmeZemin).Kenar(1, n == 10 ? "#ffe39b" : Tema.Cizgi).Saydam(az ? .55f : 1).Tikla(() => Cevir(n)).Ad("cevir" + n); }
            var bilgi = s != null ? Dugum.Sutun(Dugum.Yaz(s.Ad, 15, Tip.C7).Lh(1.2f).Tek(), Dugum.Yaz(EsyaKatalogu.Nadirlik[ssn] + " · çıkma şansı " + Yuz(Oran(ssn) / Math.Max(1, Adet(ssn))) + (O.Dolap.Acik(s) ? " · sende var" : ""), 12, Tip.B5, Renk[ssn]).Lh(1.25f)) : Dugum.Sutun(Dugum.Yaz($"{var}/{top} eşya sende", 15, Tip.C7).Lh(1.2f), Dugum.Yaz("Bir eşyaya dokun: çıkma şansını gör", 12, Tip.B5, "#b9c1c8").Lh(1.25f));
            return Dugum.Sutun(nav, iz, Dugum.Satir(bilgi.Esne().EnAz(0), Cv(1), Cv(10)).Diz(Hiza.Orta).Bosluk(8).Ic(6, 0, 0, 0).KenarU(1, "rgba(255,255,255,.12)").Kucul(0)).Esne().EnAz(0);
        }
        Dugum Kutu(Esya e, int uc, int sn, float boy, string et, string etZ, string etR, float yazi = 12)
        {
            string r = Renk[Math.Max(0, Math.Min(4, sn))]; float rb = boy - yazi * 1.25f - 10; return Dugum.Sutun(Dugum.Satir(e != null ? EsyaResim.Hak(e.Hak, rb * 1.35f, rb) : Dugum.Sim("uc_yildiz", Math.Min(38, rb))).Ortala().Esne().BoyAz(0), Dugum.Yaz(e != null ? e.Ad : uc + " UC", yazi, Tip.C6, "#eef1f4").Lh(1.25f).Tek().YOrta()).Ic(4, 4, 3, 4).Boy(boy).Kose(5).Kirp().Zemin($"linear-gradient({r}22,transparent),radial-gradient(70% 60% at 50% 36%,#2a323b,#15191e 78%)").Kenar(1, "rgba(255,255,255,.1)").Ekle(new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(3).Zemin(r), et == null ? null : Dugum.Yaz(et, 10.5f, Tip.C7, etR).Lh(1.43f).Tek().Ic(0, 5).Kose(3).Mutlak(3, 3).Zemin(etZ));
        }

        // ---------------------------------------------------------------- çevirme
        void Cevir(int n)
        {
            if (asama == 1 || asama == 2) return; if (!A.Baglanti.Bagli) { Y.Uyari("Sunucuya bağlı değilsin"); return; } if (A.Cuzdan.Uc < Fiyat(n) && S.Belirsiz != n) { Y.Uyari($"Yeterli UC yok: {Kit.Sayi(A.Cuzdan.Uc)}/{Kit.Sayi(Fiyat(n))}"); return; }
            var L = Esyalar(); var r = new Random(); halka = new (Esya, int)[14]; for (int i = 0; i < 14; i++) halka[i] = i % 4 == 3 || L.Count == 0 ? (null, new[] { 5, 10, 15, 20 }[i >> 2]) : (L[r.Next(L.Count)].e, 0); adet = n; asama = 1; atla = false; sonuc = null; isik = 0; bas = sonraki = Y.Zaman; Yenile(); Iste(n);
        }
        async void Iste(int n) { try { sonuc = await S.Cevir(n); } catch (AgHata h) { asama = 0; Y.Uyari(Hata(h)); if (Acik) Cek(); return; } }
        int Sinif(SansSonucu s) => s.Sinif;
        public override void Kare(double dt)
        {
            if (asama != 1 && asama != 2) return; double t = Y.Zaman; if (sonuc != null && atla) { Bitti(); return; } if (t < sonraki) return;
            if (asama == 1) { if (sonuc != null && t - bas > 1.1) { asama = 2; var r = new Random(); int son = (isik + 15 + r.Next(10)) % 14; SansSonucu en = sonuc[0]; foreach (var x in sonuc) if (x.Sinif > en.Sinif) en = x; halka[son] = (en.Esya != null ? EsyaKatalogu.Hak(en.Esya) : null, en.Uc); kalanAdim = toplamAdim = (son - isik + 14) % 14 + 14; Yenile(); } else { isik = (isik + 1) % 14; sonraki = t + .055; Isik(); } return; }
            if (kalanAdim == 0) { if (t - bas > .65) Bitti(); return; } isik = (isik + 1) % 14; kalanAdim--; double o = 1 - (double)kalanAdim / toplamAdim; sonraki = t + .05 + .26 * o * o * o; if (kalanAdim == 0) bas = t; Isik();
        }
        void Isik() { if (isik % 2 == 0) Y.Cihaz.Ses("ui_tik"); if (Kok == null) return; for (int i = 0; i < 14; i++) { var h = Kok.Bul("h" + i); if (h != null) h.SolmaKoy(i == isik ? 1 : .6f); var y = Kok.Bul("hy" + i); if (y != null) y.Gorun(i == isik); } }
        void Bitti() { asama = 3; bool yeni = false; foreach (var x in sonuc) if (x.Esya != null && x.Iade == 0) yeni = true; if (yeni) Y.Cihaz.Ses("esya_al"); Y.Cihaz.Titret(yeni ? 40 : 15); Yenile(); }
        Dugum Sahne_()
        {
            float en = Math.Min(860, Y.En - 24), boy = Math.Min(430, Y.Boy - 16), g = (en - 5 * 7) / 6, h = (boy - 2 * 7) / 3; var k = new Dugum().En(en).Boy(boy); int[] kx = { 0, 1, 2, 3, 4, 5, 5, 5, 4, 3, 2, 1, 0, 0 }, ky = { 0, 0, 0, 0, 0, 0, 1, 2, 2, 2, 2, 2, 2, 1 };
            for (int i = 0; i < 14; i++) k.Ekle(new Dugum().Mutlak(ky[i] * (h + 7), float.NaN, float.NaN, kx[i] * (g + 7)).En(g).Boy(h).Solar(i == isik ? 1 : .6f).Ad("h" + i).Ekle(Kutu(halka[i].e, halka[i].uc, halka[i].e != null ? halka[i].e.Sn : 0, h, null, null, null).En(g), new Dugum().Dolu().Kenar(2, "#ffe08a").Kose(5).Golge("0 0 22px rgba(255,208,90,.8)").Ad("hy" + i).Sonuk(i != isik)));
            k.Ekle(Dugum.Sutun(Dugum.Sim("sans_sandik", Math.Min(h * 1.1f, 150)), Dugum.Yaz("Geçmek için dokun", 12, Tip.B5, "#cfd5da").Lh(1)).Ortala().Bosluk(4).Mutlak(h + 7, g + 7, h + 7, g + 7)); return Dugum.Sutun(k).Ortala().Dolu().Zemin("radial-gradient(50% 50% at 50% 50%,#4a2413,#0d0f12 72%)").Tikla(() => atla = true, true).Ad("sahne");
        }
        Dugum Sonuc()
        {
            int yeni = 0, top = 0; foreach (var r in sonuc) { top += r.Esya == null ? r.Uc : r.Iade; if (r.Esya != null && r.Iade == 0) yeni++; } bool tek = sonuc.Length == 1; var g = tek ? Dugum.Satir().Dagit(Dagit.Orta) : new Dugum().Izgara(5).Bosluk(8).En(Math.Min(692, Y.En - 24)); float kb = tek ? 160 : Math.Min(104, (Y.Boy - 170) / 2);
            for (int i = 0; i < sonuc.Length; i++) { var r = sonuc[i]; var e = r.Esya != null ? EsyaKatalogu.Hak(r.Esya) : null; g.Ekle(Kutu(e, r.Uc, r.Esya != null ? r.Sinif : 0, kb, r.Esya == null ? null : r.Iade > 0 ? $"SENDE VAR · +{r.Iade} UC" : "YENİ", r.Iade > 0 ? "#4a5561" : "#ffc94d", r.Iade > 0 ? "#fff" : "#241703", tek ? 17 : 12).En(tek ? 220 : float.NaN).Canlandir(Canli.Buyu, .28f, i * .07f)); } int n = adet; bool az = A.Cuzdan.Uc < Fiyat(n);
            return Dugum.Sutun(Dugum.Yaz(yeni > 0 ? yeni + " YENİ EŞYA KAZANDIN" : "BU SEFER EŞYA ÇIKMADI", 24, Tip.C7, "#ffe2a0").Lh(1).Ara(1), g, Dugum.Yaz((top > 0 ? $"Toplam +{Kit.Sayi(top)} UC geri geldi · " : "") + $"Bakiye {Kit.Sayi(A.Cuzdan.Uc)} UC", 14, Tip.B5, "#d5dade").Lh(1.2f), Dugum.Satir(Kit.Dugme("TAMAM", Geri, 48).EnAz(118), Kit.AltinDugme($"{n} ÇEVİR · {Kit.Sayi(Fiyat(n))} UC", () => Cevir(n), 48).EnAz(150).Saydam(az ? .55f : 1)).Bosluk(10)).Ortala().Bosluk(10).Dolu().Zemin("radial-gradient(50% 50% at 50% 50%,#4a2413,#0d0f12 72%)").Tikla(() => { }, true);
        }
    }
}
