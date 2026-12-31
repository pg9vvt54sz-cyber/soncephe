using System;
using System.Collections.Generic;
using SonCephe.Web.Esya;
using SonCephe.Web.Oyun;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Sağ yarıda açılan çanta (web/canta.js ciz, stil 55): silah kartları ve parçaları, sırt çantası, süzgeçler. Solda oyun sürer.
    /// Yana çekince sürüklenir: sağa 54 px ya da panelin dışı yere atar, silahın üstü takar; takılı parça listeye çekilince sökülür.
    /// </summary>
    public sealed class CantaEkrani : HudEkrani
    {
        public override int Kat => -4; string suz, sec; int surum = -1, sonSec = -9; float bas; Dugum hayalet, cop, liste, hedef; readonly Dugum[] kart = new Dugum[3]; readonly float[] kartY = new float[6]; readonly List<Satir> S_ = new List<Satir>(); readonly Kalem K = new Kalem(); bool kisa;
        /// <summary>Çantanın bir satırı. kisi: aynı eşyanın birkaç satırı olabilir (140'lık mermi desteleri).</summary>
        struct Satir { public string id, ad, anahtar; public int n; public Renk renk; public bool mermi; }
        static readonly Dictionary<string, string> YuvaAd = new Dictionary<string, string> { { "namlu", "Namlu" }, { "kabza", "Kabza" }, { "sarjor", "Şarjör" }, { "dipcik", "Dipçik" } };
        static readonly string[] Suzgec = { "mermi", "saglik", "bomba", "parca" }, SuzSimge = { "ck_mermi", "ck_saglik", "ck_bomba", "ck_parca" };
        internal static string EkYuvasi(string id) { var e = SilahVeri.Eklentiler.Find(x => x.id == id); return e != null ? e.yuva : null; }
        internal static bool DurbunMu(string id) => id == "yan" || id != "kirmizi" && id != "fuze" && SilahVeri.Durbun(id) != null;
        static bool Mermi(string id) => id.StartsWith("m_", StringComparison.Ordinal) || id.StartsWith("mermi:", StringComparison.Ordinal);
        static bool Suzulur(string s, string id) => s == "mermi" ? Mermi(id) : s == "saglik" ? id == "med" || id == "bandaj" || id == "enerji" : s == "bomba" ? id == "nade" || id == "sis" : EkYuvasi(id) != null || DurbunMu(id);
        static string Kalibre(string id) { if (id.StartsWith("mermi:", StringComparison.Ordinal)) return id.Substring(6); var s = SilahVeri.Bul(id.Substring(2)); return s != null ? s.kalibre : ""; }
        internal static Renk MermiRengi(string kalibre) { var c = EsyaVeri.KalibreRengi(kalibre ?? ""); return new Renk((int)(c.r * 255 + .5f), (int)(c.g * 255 + .5f), (int)(c.b * 255 + .5f), 255); }
        /// <summary>Takılır mı: eklenti silahın yuvasına, dürbün silahın türüne bakar.</summary>
        internal static bool Uygun(string silah, string id) { var s = SilahVeri.Bul(silah); if (s == null) return false; string y = EkYuvasi(id); if (y != null) return s.yuvalar != null && Array.IndexOf(s.yuvalar, y) >= 0; return DurbunMu(id) && MacHud.DurbunUyar(silah, id); }

        // 140'tan çok mermi ayrı satırlara bölünür (canta.js satirlar)
        void Satirlar()
        {
            S_.Clear(); foreach (var c in D.canta) { if (c.adet <= 0) continue; if (!Mermi(c.id)) { S_.Add(new Satir { id = c.id, ad = Ad(c), anahtar = c.id, n = c.adet }); continue; } int k = 0; for (int n = c.adet; n > 0; n -= 140) S_.Add(new Satir { id = c.id, ad = Ad(c), anahtar = c.id + "#" + k++, n = Math.Min(140, n), mermi = true, renk = MermiRengi(Kalibre(c.id)) }); }
        }
        static string Ad(CantaSatiri c) => string.IsNullOrEmpty(c.ad) ? MacHud.EsyaAd(c.id) : c.ad;

        static string Mesafe(SilahBilgi s) => s.menzil >= 400 ? "Uzak Mesafe" : s.menzil >= 150 ? "Orta Mesafe" : "Yakın Mesafe";
        static string Nitelik(SilahBilgi s) => s.parca > 1 ? "Yakın Güç" : s.hasar >= 80 ? "Yüksek Hasar" : s.sarjor >= 75 ? "Büyük Şarjör" : s.hasar >= 33 ? "Güçlü Atış" : s.aralik < .11f ? "Seri Atış" : "Performans Dengesi";

        // ---------------------------------------------------------------- görünüm
        public override Dugum Ciz()
        {
            surum = D.esyaSurumu; sonSec = D.secili; Satirlar(); if (sec != null && !S_.Exists(x => x.anahtar == sec)) sec = null; if (suz != null && !S_.Exists(x => Suzulur(suz, x.id))) suz = null; hedef = null; float en = H.Y.En * .455f + H.Y.GR; kisa = H.Y.Boy < 560; bas = H.Y.En - en;
            var g = Dugum.Satir().Diz(Hiza.Esnet).Mutlak(0, 0, 0).En(en).Ic(0, H.Y.GR, 0, 0).Zemin("linear-gradient(90deg,rgba(11,14,15,.965),rgba(9,11,12,.98))").Tikla(() => { if (sec != null) { sec = null; Yenile(); } }, true);
            var w = Dugum.Sutun(SilahKarti(0), SilahKarti(1), Dugum.Satir(BicakKarti(), SilahKarti(2)).Diz(Hiza.Esnet).Esne(.5f)).Esne().EnAz(0);
            if (D.yuvalar[0].Dolu || D.yuvalar[1].Dolu) w.Ekle(Dugum.Satir(new Dugum().Cizim((d, A, px) => { K.Bas(A, 0, 0, 1, px); K.Cizgi(7, 18, 7, 5, 2.2f, "#fff", true); K.Cizgi(3, 9, 7, 5, 2.2f, "#fff", true); K.Cizgi(11, 9, 7, 5, 2.2f, "#fff", true); K.Cizgi(15, 4, 15, 17, 2.2f, "#fff", true); K.Cizgi(11, 13, 15, 17, 2.2f, "#fff", true); K.Cizgi(19, 13, 15, 17, 2.2f, "#fff", true); }).Kare(22).Olcek(.8f)).Ortala().Mutlak(H.Y.Boy / 2.5f - 11, float.NaN, float.NaN, 72).Kare(28).Kose(14).Zemin("rgba(20,24,27,.95)").Kenar(1.5f, "#f1b62c").Tikla(() => { YerDegis(); Yenile(); }).Ad("ckTakas"));
            g.Ekle(w, Canta(), Sutun()); hayalet = new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(64).Boy(44).Saydam(.9f).Ad("ckHay"); hayalet.sonuk = true; var gp = rp.Ciz(H.Y.En - en - 6, 14 + H.Y.GU, H.Y.Boy - 28 - H.Y.GU - H.Y.GA); var k = Yuzey(Ustundeki(gp != null ? en + GorevPaneli.En + 4 : en), g, gp); var x = S_.Find(q => q.anahtar == sec); if (sec != null && x.id != null) k.Ekle(Acilir(x)); return k.Ekle(hayalet);
        }

        // kask, yelek, çanta (adı, seviyesi, sağlamlığı) ve kamuflaj: düğmesine basınca ya da dışarı sürükleyince yere atılır; sağında RP günlük görevleri, sonra çanta
        const float UstEn = 66, UstBoy = 54; GorevPaneli rp; public override void Acildi() { rp = new GorevPaneli(H, "ckrp"); rp.Ac(); } public override void Kapandi() { if (rp != null) rp.Kapat(); }
        Dugum Ustundeki(float en)
        {
            float ust = 14 + H.Y.GU; var k = Dugum.Sutun().Bosluk(5).Mutlak(ust, en + 8).En(UstEn).Ad("ckUst"); int kd = Mathf.RoundToInt(D.kaskDayanim), yd = Mathf.RoundToInt(D.yelekDayanim); bool ks = D.kaskSeviye > 0 && kd > 0; int cs = Mathf.Max(1, D.cantaSeviye);
            k.Ekle(Parca(ks ? "helmet" + D.kaskSeviye : null, "kask", ks ? "Kask Sv." + D.kaskSeviye : "Kask yok", ks ? "%" + kd : null, ks ? kd : -1), Parca(yd > 0 ? D.yelekSeviye >= 3 ? "armor3" : "armor" : null, "yelek", yd > 0 ? "Yelek Sv." + D.yelekSeviye : "Yelek yok", yd > 0 ? "%" + yd : null, yd > 0 ? yd : -1), Parca(cs >= 2 ? "canta" + cs : null, "canta", "Çanta Sv." + cs, null, -1)); if (D.kamuflaj > 0) k.Ekle(Parca(D.kamuflaj == 1 ? "kamo_t" : "kamo_y", null, "Kamuflaj", null, -1, false));
            k.Ekle(Doluluk(H.Y.Boy - ust - H.Y.GA - 8 - k.cocuk.Count * (UstBoy + 5))); return k;
        }
        /// <summary>Çantanın doluluğu: panelin solunda dikey gösterge, yüzde ve dolu / toplam yer.</summary>
        Dugum Doluluk(float yer)
        {
            float o = D.cantaKapasite > 0 ? Mathf.Clamp01(D.cantaDolu / D.cantaKapasite) : 0, boy = Mathf.Clamp(yer - 34, 44, 118); string r = o > .9f ? "#ff5a3c" : o > .7f ? "#ffb33c" : "#e9ebee"; var c = new Dugum().En(20).Boy(boy).Zemin("rgba(10,13,15,.7)").Kenar(1.5f, "rgba(255,255,255,.55)").Kose(3).Kirp().Ekle(new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(Mathf.Max(1, (boy - 3) * o)).Zemin(r)); for (int i = 1; i < 4; i++) c.Ekle(new Dugum().Mutlak(boy * i / 4 - 2, 0, float.NaN, 0).Boy(1).Zemin("rgba(0,0,0,.5)"));
            return Dugum.Sutun(Dugum.Yaz("%" + Mathf.RoundToInt(o * 100), 13, Tip.C7, r).Tek().Lh(1).YGolge("0 0 3px #000,0 1px 1px #000"), c, Dugum.Yaz(Mathf.RoundToInt(D.cantaDolu) + "/" + Mathf.RoundToInt(D.cantaKapasite), 10, Tip.C7, "#fff").Tek().Lh(1).YGolge("0 0 3px #000,0 1px 1px #000")).Diz(Hiza.Orta).Bosluk(3).En(UstEn).Ad("ckDolu");
        }
        Dugum Parca(string id, string bos, string yazi, string deger, float olcu, bool atilir = true)
        {
            var d = new Dugum().En(UstEn).Boy(UstBoy).Kucul(0).Zemin("rgba(16,19,22,.72)").Kenar(1, "rgba(255,255,255,.2)").Ekle(Dugum.Yaz(yazi, 11, Tip.C7, id != null ? "#fff" : "rgba(255,255,255,.7)").Tek().Lh(1).YOrta().Mutlak(3, 0, float.NaN, 0).YGolge("0 0 3px #000,0 1px 1px #000"));
            if (id == null) { if (bos != null) d.Ekle(Dugum.Sim(bos, 26, "rgba(255,255,255,.35)").Mutlak(20, float.NaN, float.NaN, 19)); return d; }
            d.Ekle(Dugum.Res(MacResim.Esya(id), Sigdir.Icer).Mutlak(16, float.NaN, float.NaN, 3).En(38).Boy(33)); if (deger != null) d.Ekle(Dugum.Yaz(deger, 10, Tip.C7, "#fff").Tek().Lh(1).Mutlak(float.NaN, 4, 5).YGolge("0 0 3px #000,0 1px 1px #000")); if (olcu >= 0) d.Ekle(new Dugum().Mutlak(float.NaN, float.NaN, 0, 0).En((UstEn - 2) * Mathf.Clamp01(olcu / 100)).Boy(3).Zemin(olcu > 30 ? "#f0c04a" : "#ff5a3c"));
            if (!atilir) return d; d.Ekle(Dugum.Satir(Dugum.Sim("ck_birak", 14, "#dfe4e8")).Ortala().Mutlak(14, 1).En(24).Boy(24).Tikla(() => H.Islem.Birak(id, 1)).Ad("ckBirU:" + id)); return d.Cek(e => UstCek(id, d, e)).Ad("ckU:" + id);
        }
        void UstCek(string id, Dugum d, Cekme e)
        {
            if (e.basladi) { surukle = true; Basla(MacResim.Esya(id), e, null); return; } hayalet.YerKoy(e.ex - 32, e.ey - 22); bool dis = e.x < -8 || e.y < -8 || e.x > d.w + 8 || e.y > d.h + 8;
            if (dis != at) { at = dis; Vurgu(d, dis ? "#ff5a3c" : "rgba(255,255,255,.2)"); } if (!e.bitti) return; if (at) H.Islem.Birak(id, 1); Bitir();
        }

        Dugum Kutucuk(string resim, string yazi, float w, float h, bool ana, bool dolu) => Dugum.Sutun(resim != null ? Dugum.Res(resim, Sigdir.Icer).En(w - 6).Boy(yazi != null ? h - 14 : h - 6) : null, yazi != null ? Dugum.Yaz(yazi, resim != null ? 10 : 9.5f, Tip.C6, resim != null ? "#fff" : "rgba(233,235,238,.6)").YOrta().Lh(1) : null).Ortala().En(w).Boy(h).Kucul(0).Kose(2).Zemin(dolu ? "rgba(255,255,255,.1)" : "rgba(0,0,0,.34)").Kenar(1, ana ? "#e7a93c" : dolu ? "rgba(255,255,255,.4)" : "rgba(255,255,255,.18)");
        Dugum SilahKarti(int i)
        {
            var y = D.yuvalar[i]; bool tb = i == 2, bu = D.secili == i; var k = Dugum.Sutun().Esne().EnAz(0).BoyAz(0).Kirp().Kenar(1, "rgba(255,255,255,.09)"); kart[i] = k; if (tb) k.Esne(.56f);
            if (!y.Dolu) return k.Ekle(Dugum.Yaz(tb ? "Tabanca" : i + 1 + ". Silah", 12, Tip.C6, "rgba(233,235,238,.55)").Tek().Lh(21 / 12f).Ic(0, 6).Zemin("rgba(0,0,0,.42)"), tb ? null : Dugum.Satir(Dugum.Yaz("Boş", 15, Tip.C6, "rgba(233,235,238,.35)")).Ortala().Esne());
            var s = SilahVeri.Bul(y.id); int no = i; if (bu) k.Zemin("linear-gradient(120deg,rgba(255,200,61,.13),rgba(255,200,61,.03) 60%,rgba(255,200,61,0))"); k.Tikla(() => H.Islem.YuvaSec(no), true).Cek(e => SilahCek(no, e)).Ad("ckSil" + i);
            string kal = string.IsNullOrEmpty(y.kalibre) && s != null ? s.kalibre : y.kalibre; var bs = Dugum.Satir(Dugum.Yaz(s != null ? s.ad : y.id, tb ? 12 : 13, Tip.C7, bu ? "#ffcf57" : "#fff").Tek().Lh(1).Esne().EnAz(0), tb ? null : Dugum.Yaz(kal, 12, Tip.C6).Tek().Lh(1), Dugum.Yaz(y.mermi + "/" + y.yedek, tb ? 11 : 13, Tip.C7, "#fff").Tek().Lh(1), Dugum.Satir(Dugum.Sim("ck_birak", 14, "#dfe4e8")).Ortala().En(26).Boy(21).Tikla(() => H.Islem.YuvaBirak(no)).Ad("ckBir" + i)).Diz(Hiza.Orta).Bosluk(6).Boy(21).Kucul(0).Ic(0, 0, 0, 6).Zemin("rgba(0,0,0,.42)"); if (!tb) bs.cocuk[1].renk = MermiRengi(kal); k.Ekle(bs);
            var res = Dugum.Res(MacResim.Silah(y.id), Sigdir.Icer); var yv = s != null && s.yuvalar != null ? s.yuvalar : Array.Empty<string>(); var ek = Dugum.Satir().Bosluk(3); float kw = tb ? 29 : 38, kh = tb ? 20 : 29;
            foreach (var u in yv) { string bul = null; foreach (var q in y.eklentiler) if (EkYuvasi(q) == u) bul = q; if (bul == null) { ek.Ekle(Kutucuk(null, YuvaAd.TryGetValue(u, out var ya) ? ya : u, kw, kh, false, false)); continue; } string b = bul; ek.Ekle(Kutucuk(MacResim.Esya(b), null, kw, kh, false, true).Tikla(() => H.Islem.EklentiSok(b, no)).Cek(e => ParcaCek(no, b, e))); }
            if (tb) return k.Ekle(Dugum.Satir(res).Ortala().Esne().Ic(3, 6, 20, 6), ek.Mutlak(float.NaN, 4, 4)); res.Esne(); res.En(Tam100).BoyAz(0);
            var du = Dugum.Satir().Bosluk(3).Mutlak(25, 5); string d = string.IsNullOrEmpty(y.durbun) ? "kirmizi" : y.durbun; var dv = SilahVeri.Durbun(d); if (s == null || !s.fuze) { var ana = Kutucuk(MacResim.Esya(d), dv != null ? dv.kisaAd : "1x", 41, 31, true, d != "kirmizi"); if (d != "kirmizi") ana.Tikla(() => H.Islem.EklentiSok(d, no)).Cek(e => ParcaCek(no, d, e)); du.Ekle(ana); if (Uygun(y.id, "yan")) { bool yan = y.eklentiler.Contains("yan"); var yk = Kutucuk(yan ? MacResim.Esya("yan") : null, yan ? "Yan" : "Yan Nişangâh", 41, 31, false, yan); if (yan) yk.Tikla(() => H.Islem.EklentiSok("yan", no)).Cek(e => ParcaCek(no, "yan", e)); du.Ekle(yk); } }
            Dugum Et(string t) => Dugum.Yaz(t, 11.5f, Tip.C6, "#e9e6cf").Tek().Lh(1.15f).Ic(1, 4).Zemin("rgba(214,206,150,.17)");
            k.Ekle(Dugum.Satir(Dugum.Yaz(i == 0 ? "1. SIRA · SOL" : "2. SIRA · SAĞ", 10, Tip.C7, bu ? "#1b1305" : "#e9ebee").Tek().Lh(1)).Ortala().Boy(17).Ic(0, 6).Zemin(bu ? "#f1b62c" : "rgba(0,0,0,.5)").Mutlak(float.NaN, float.NaN, 5, 6)); // ekranın altındaki silah düğmelerinin sırası
            return k.Ekle(res.Dis(28, 30, 6, 10), s != null ? Dugum.Sutun(Et(Mesafe(s)).Kendi(Hiza.Bas), Et(Nitelik(s)).Kendi(Hiza.Bas)).Bosluk(3).Mutlak(25, float.NaN, float.NaN, 6) : null, du, ek.Mutlak(float.NaN, 5, 5));
        }
        static readonly Olcu Tam100 = new Olcu(0, 100);
        Dugum BicakKarti() => Dugum.Sutun(Dugum.Yaz("Bıçak", 12, Tip.C7, D.secili == 3 ? "#ffcf57" : "#fff").Tek().Lh(21 / 12f).Ic(0, 6).Zemin("rgba(0,0,0,.42)"), Dugum.Satir(Dugum.Res("Arayuz/Esya/bicak_Bicak", Sigdir.Icer).EnY(100).BoyY(100)).Ortala().Esne().Ic(4)).Esne(.44f).EnAz(0).Kirp().Kenar(1, "rgba(255,255,255,.09)").Tikla(() => H.Islem.YuvaSec(3), true);

        Dugum Canta()
        {
            var L = suz == null ? S_ : S_.FindAll(x => Suzulur(suz, x.id)); float y = D.cantaDolu, kp = D.cantaKapasite; var bas_ = Dugum.Satir(Dugum.Yaz("Sırt Çantası", 12.5f, Tip.C7, "#fff").Tek().Lh(1).Esne(), Dugum.Yaz(Mathf.RoundToInt(y) + "/" + Mathf.RoundToInt(kp), 12, Tip.C7, y > kp * .9f ? "#ff8a5c" : "#cfd5da").Tek().Lh(1)).Diz(Hiza.Orta).Boy(21).Kucul(0).Ic(0, 6);
            liste = Dugum.Sutun().Esne().BoyAz(0).Kaydir("ck").Ic(2, 3); foreach (var x in L) liste.Ekle(SatirCiz(x)); if (L.Count == 0) liste.Ekle(Dugum.Yaz("Çanta boş", 13, Tip.C6, "rgba(233,235,238,.55)").YOrta().Ic(14, 4)); return Dugum.Sutun(bas_, liste).EnY(31).EnCok(150).Kucul(0).Zemin("rgba(0,0,0,.3)");
        }
        Dugum SatirCiz(Satir x)
        {
            bool s = sec == x.anahtar; var d = new Dugum().Boy(kisa ? 36 : 44).Dis(0, 0, 2, 0).Kucul(0).Kirp().Zemin("linear-gradient(#b9bcbc,#a9adad)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(43).Zemin("linear-gradient(90deg,rgba(255,255,255,.34),rgba(255,255,255,0))"), Dugum.Res(MacResim.Esya(x.id), Sigdir.Icer).Mutlak(2, float.NaN, 2, 5).EnY(36), Dugum.Yaz(x.ad, 11.5f, Tip.C6, "#14181a").Satirlar(2).Lh(1.02f).Yer(new Olcu(4), new Olcu(5), default, new Olcu(0, 43)));
            if (x.n > 1 || x.mermi) d.Ekle(Dugum.Yaz(Sayilar.Al(x.n), 13, Tip.C7, "#14181a").Tek().Lh(1).Mutlak(float.NaN, 5, 3)); if (x.mermi) { var c = new Dugum().Mutlak(0, float.NaN, 0, 0).En(3); c.Duz(x.renk); d.Ekle(c); } if (s) d.Ekle(new Dugum().Dolu().Kenar(2, "#ffc83d")); return d.Tikla(() => { sec = s ? null : x.anahtar; Yenile(); }).CekYatay(e => EsyaCek(x, e)).Ad("ck:" + x.anahtar);
        }
        Dugum Sutun()
        {
            var k = Dugum.Sutun(Dugum.Satir(Dugum.Sim("hr_kapat", 20)).Ortala().Boy(44).Tikla(Kapat).Ad("ckKap")).En(40).Kucul(0).Zemin("rgba(0,0,0,.18)");
            for (int i = 0; i < 4; i++) { string s = Suzgec[i]; bool var = S_.Exists(x => Suzulur(s, x.id)), on = suz == s; var b = Dugum.Satir(Dugum.Sim(SuzSimge[i], 20, on ? "#ffc83d" : "#e9ebee")).Ortala().Boy(38); if (on) b.Zemin("rgba(255,200,61,.2)").KenarS(2, "#ffc83d"); if (var) b.Tikla(() => { suz = on ? null : s; sec = null; Yenile(); }); else b.saydam = .35f; k.Ekle(b); }
            return k.Ekle(Dugum.Bos(), cop = Dugum.Sutun(Dugum.Sim("ck_at", 22, "#cfd5da"), Dugum.Yaz("Yere at", 10, Tip.C6, "#cfd5da").Tek().Lh(1)).Ortala().Bosluk(3).Boy(56));
        }

        // seçili eşyanın işlemleri: satırın solunda
        Dugum Acilir(Satir x)
        {
            const float w = 172; var e = EsyaVeri.Bul(x.id); string alt = e != null ? e.aciklama : null; bool ek = EkYuvasi(x.id) != null || DurbunMu(x.id); var k = Dugum.Sutun(Dugum.Yaz(x.ad, 14, Tip.C7, "#fff").Lh(1.1f), string.IsNullOrEmpty(alt) ? null : Dugum.Yaz(alt, 11, Tip.C6, "rgba(255,255,255,.75)").Lh(1.2f)).Bosluk(4).Ic(8).Zemin("rgba(18,22,25,.97)").Kenar(1, "rgba(255,255,255,.22)").Golge("0 6px 20px rgba(0,0,0,.5)").Tikla(() => { }, true); int n = 0;
            void Dg(string t, bool altin, Action a) { k.Ekle(Dugum.Yaz(t, 13, Tip.C7, altin ? "#1b1305" : "#fff").Tek().YOrta().Lh(28 / 13f).Zemin(altin ? "#f1b62c" : "rgba(255,255,255,.12)").Tikla(a)); n++; }
            if (EsyaVeri.Iyilestir(x.id, out _)) Dg("KULLAN", true, () => { H.Islem.EsyaKullan(x.id); Kapat(); });
            if (ek) { int t = 0; for (int i = 0; i < 3; i++) { var y = D.yuvalar[i]; if (!y.Dolu || !Uygun(y.id, x.id)) continue; int no = i; Dg(MacHud.EsyaAd("w_" + y.id) + "’e TAK", true, () => { Tak(x.id, no); sec = null; }); t++; } if (t == 0) k.Ekle(Dugum.Yaz("Üzerindeki silahlara takılmaz", 11, Tip.C6, "rgba(255,255,255,.6)").Lh(1.2f)); }
            if (x.n > 1) { int yari = (x.n + 1) / 2; Dg("YARISINI AT · " + yari, false, () => H.Islem.Birak(x.id, yari)); } Dg(x.n > 1 ? "TÜMÜNÜ AT" : "AT", false, () => H.Islem.Birak(x.id, x.n));
            float boy = 34 + (string.IsNullOrEmpty(alt) ? 0 : 30) + n * 34 + 16; int sira = (suz == null ? S_ : S_.FindAll(q => Suzulur(suz, q.id))).FindIndex(q => q.anahtar == x.anahtar); kayma.TryGetValue("ck", out float kay); float ust = Mathf.Clamp(23 + sira * (kisa ? 38 : 46) - kay, 4, Mathf.Max(4, H.Y.Boy - boy - 4));
            float sag = H.Y.GR + 40 + Mathf.Min(150, H.Y.En * .455f * .31f) + 4; return k.Mutlak(ust, sag).En(w).Ad("ckX");
        }
        void Tak(string id, int yuva) { if (DurbunMu(id) && id != "yan") { if (D.secili != yuva) H.Islem.EklentiTak(id, yuva); else H.Islem.DurbunDegistir(id); } else H.Islem.EklentiTak(id, yuva); }

        // ---------------------------------------------------------------- sürükleme (canta.js oynat, birak)
        float tx; bool at; int ust_ = -1;
        void Basla(string resim, Cekme e, string id) { tx = e.ex; at = false; ust_ = -1; hayalet.resim = resim; hayalet.sigdir = Sigdir.Icer; hayalet.Gorun(true); hayalet.Tazele(); for (int i = 0; i < 3; i++) if (id != null && kart[i] != null && D.yuvalar[i].Dolu && Uygun(D.yuvalar[i].id, id)) Vurgu(kart[i], "#6be36f"); }
        static void Vurgu(Dugum d, string r) { d.kenarRenk = d.kenarRenkU = d.kenarRenkR = d.kenarRenkA = d.kenarRenkS = r; d.Tazele(); }
        int KartBul(float x, float y) { float w = H.Y.En * .455f - 40 - Mathf.Min(150, H.Y.En * .455f * .31f); if (x < bas || x > bas + w) return -1; float b = H.Y.Boy / 2.5f; if (y < b) return 0; if (y < 2 * b) return 1; return x > bas + w * .44f ? 2 : -1; }
        void Oynat(Cekme e, bool parca, string id)
        {
            hayalet.YerKoy(e.ex - 32, e.ey - 22); float dx = e.ex - tx; bool sg = !parca && dx >= 54; int k = sg || id == null ? -1 : KartBul(e.ex, e.ey); at = sg || k < 0 && (e.ex < bas || e.ex > H.Y.En - H.Y.GR - 40); if (at != copAt) { copAt = at; cop.zemin = at ? Css.Zemin("rgba(226,72,59,.75)") : null; cop.Tazele(); }
            if (k != ust_) { if (ust_ >= 0) Vurgu(kart[ust_], Uygun(D.yuvalar[ust_].id, id) ? "#6be36f" : "rgba(255,255,255,.09)"); ust_ = k; if (k >= 0 && Uygun(D.yuvalar[k].id, id)) Vurgu(kart[k], "#ffc83d"); }
        }
        bool copAt; void Bitir() { surukle = false; copAt = false; hayalet.Gorun(false); Yenile(); } bool surukle;
        void EsyaCek(Satir x, Cekme e)
        {
            if (e.basladi) { surukle = true; Basla(MacResim.Esya(x.id), e, EkYuvasi(x.id) != null || DurbunMu(x.id) ? x.id : null); return; } Oynat(e, false, EkYuvasi(x.id) != null || DurbunMu(x.id) ? x.id : null); if (!e.bitti) return;
            if (at) H.Islem.Birak(x.id, x.n); else if (ust_ >= 0) { var y = D.yuvalar[ust_]; if (y.Dolu && Uygun(y.id, x.id)) Tak(x.id, ust_); else H.Mesaj(y.Dolu ? MacHud.EsyaAd("w_" + y.id) + " silahına takılmaz" : "Bu yuva boş", 1.4f); } Bitir();
        }
        void ParcaCek(int yuva, string id, Cekme e)
        {
            if (e.basladi) { surukle = true; Basla(MacResim.Esya(id), e, id); return; } Oynat(e, true, id); if (!e.bitti) return;
            if (at) { H.Islem.EklentiSok(id, yuva); H.Islem.Birak(id, 1); } else if (ust_ >= 0 && ust_ != yuva) { var y = D.yuvalar[ust_]; if (y.Dolu && Uygun(y.id, id)) { H.Islem.EklentiSok(id, yuva); Tak(id, ust_); } else H.Mesaj(y.Dolu ? MacHud.EsyaAd("w_" + y.id) + " silahına takılmaz" : "Bu yuva boş", 1.4f); } else if (ust_ < 0) H.Islem.EklentiSok(id, yuva); Bitir();
        }
        /// <summary>Silah kartı her yöne sürüklenir: öteki uzun silahın kartına bırakılınca ikisi yer değiştirir (alttaki sol ve sağ silah düğmesi de değişir), panelin dışına ya da çöpe bırakılınca yere atılır.</summary>
        void SilahCek(int yuva, Cekme e)
        {
            if (e.basladi) { surukle = true; Basla(MacResim.Silah(D.yuvalar[yuva].id), e, null); silHed = -1; if (yuva < 2) Vurgu(kart[1 - yuva], "#6be36f"); return; }
            Oynat(e, true, null); int k = KartBul(e.ex, e.ey), h = yuva < 2 && k == 1 - yuva ? k : -1; if (h != silHed && yuva < 2) { silHed = h; Vurgu(kart[1 - yuva], h >= 0 ? "#ffc83d" : "#6be36f"); }
            if (!e.bitti) return; if (at) H.Islem.YuvaBirak(yuva); else if (h >= 0) YerDegis(); Bitir();
        }
        int silHed = -1; void YerDegis() { H.Islem.YuvaDegis(0, 1); H.Mesaj("Silahların yeri değişti", 1.2f); }

        public override void Kare(float dt)
        {
            if (!D.sag || H.MacBitti || H.Sofor || H.Izle) { Kapat(); return; } if (!surukle && dt > 0 && (rp.Kare(dt) | (surum != D.esyaSurumu || sonSec != D.secili))) Yenile();
        }
    }
}
