using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>UC paketleri ve satın alma bonusu (web/uc.js). Oyun içinde ödeme alınmaz: seçilen paket yöneticiye talep olarak gider, onaylanınca UC sunucuda yüklenir.</summary>
    public sealed class UcEkrani : Sayfa
    {
        int sec = -1; string hata = "";
        public override Konu Konular => Konu.Cuzdan;
        UcMagaza M => A.Uc;
        public override void Acildi() => Cek();
        async void Cek() { hata = ""; try { await M.Yenile(); } catch (AgHata h) { hata = Hata(h); } if (Acik) Yenile(); }
        public override void Geri() { if (sec >= 0) { sec = -1; Yenile(); } else Kapat(); }
        UcTalebi Bekleyen(int i) { foreach (var t in M.Talepler) if (t.Paket == i && t.Durum == UcTalepDurumu.Bekliyor) return t; return null; }
        public static string Fiyat(int kurus) => "₺" + (kurus / 100.0).ToString("#,0.00", Kit.Tr);

        public override Dugum Ciz()
        {
            float v = Y.Boy / 100, sal = Math.Max(Y.En * .015f, Y.GS), sar = Math.Max(Y.En * .037f, Y.GR + 6), en = Y.En - sal - sar, solEn = en * .43f; bool var = M.Paketler.Length > 0;
            float H(float az, float c, float cok) => Math.Max(az, Math.Min(cok, c)); float kahB = Y.Boy * .96f;
            var od = Dugum.Satir().Bosluk(H(5, Y.En * .011f, 14)).Dagit(Dagit.Orta); for (int i = 0; i < M.Bonuslar.Length; i++) od.Ekle(Bonus(i, M.Bonuslar[i], v));
            var sol = new Dugum().En(solEn).Kucul(0).Ekle(Dugum.Res("Arayuz/Uc/kahraman", Sigdir.Icer).ResimYer(.5f, 1).Mutlak(float.NaN, 0, 0, 0).Boy(kahB),
                !var ? null : Dugum.Sutun(Dugum.Yaz("SATIN ALMA BONUSU", H(20, 8.2f * v, 48), Tip.C7, "#ffd93f").Lh(1).Tek().YOrta().YGolge("0 2px 2px rgba(0,0,0,.75)"), Dugum.Yaz("Yeterince UC aldıktan sonra", H(10, 2.9f * v, 16), Tip.C6, "#eef2f4").Lh(1.2f).YOrta().Dis(3, 0, 6, 0).YGolge("0 1px 2px #000"), od).Ic(14, 0, Math.Max(5, 2.4f * v), 0).Mutlak(float.NaN, 0, 0, 0).Zemin("linear-gradient(180deg,transparent,rgba(16,22,30,.72) 30%,rgba(16,22,30,.9))"));
            Dugum sag; if (var) { float ust = Math.Max(38, 10.5f * v), alt = Math.Max(8, 3 * v) + Y.GA, bs = H(5, 2.1f * v, 14), by = Math.Min((Y.Boy - ust - alt), 760); var g = new Dugum().Izgara(3).Bosluk(H(5, Y.En * .0115f, 14), bs).Boy(by); for (int i = 0; i < M.Paketler.Length; i++) g.Ekle(Paket(i, M.Paketler[i], (by - bs) / 2, v)); sag = Dugum.Sutun(g).Dagit(Dagit.Orta).Ic(ust, 0, alt, 0).Esne().EnAz(0); }
            else sag = Dugum.Sutun(Kit.Bilgi(hata.Length > 0 ? hata : "UC paketleri yükleniyor…", hata.Length == 0, hata.Length > 0 ? Cek : (Action)null)).Esne();
            var kok = Dugum.Satir(sol, sag).Diz(Hiza.Esnet).Ic(0, sar, 0, sal).Dolu();
            var ust2 = Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 16), Dugum.Yaz("GERİ", 14, Tip.C7, "#eef0f2").Italik().Lh(1).Ara(.3f).Tek()).Diz(Hiza.Orta).Bosluk(6).Ic(0, 12).Boy(36).Tikla(Kapat).Ad("geri"), new Dugum().Esne(), Oge.Uc(A.Cuzdan.Uc, H(15, 4.4f * v, 24))).Diz(Hiza.Orta).Mutlak(Y.GU, 10 + Y.GR, float.NaN, 10 + Y.GS).Boy(Math.Max(38, 10.5f * v));
            var k0 = new Dugum().Mutlak(0, 0, 0, 0).Zemin("radial-gradient(46% 80% at 25% 62%,rgba(52,96,118,.55),transparent 70%),linear-gradient(104deg,#1b2430,#28333f 46%,#1d2531 74%,#151b24)").Ekle(new Dugum().Dolu().Zemin("linear-gradient(112deg,transparent 21%,rgba(196,36,62,.2) 21.2%,rgba(196,36,62,.05) 24.5%,transparent 24.7%,transparent 88%,rgba(196,36,62,.22) 88.2%,transparent 97%)"), kok, ust2);
            if (sec >= 0 && sec < M.Paketler.Length) k0.Ekle(Kart(sec, M.Paketler[sec], v)); return k0;
        }
        Dugum Bonus(int i, UcBonusu b, float v)
        {
            float H(float az, float c, float cok) => Math.Max(az, Math.Min(cok, c)); float en = H(56, 19.5f * v, 118), boy = H(58, 20.5f * v, 124); bool hak = !b.Alindi && M.ToplamAlinan >= b.Esik; int no = i;
            var k = new Dugum().En(en).Boy(boy).Kirp().Kenar(1, i == 0 ? "#5b77a8" : "#8257b8").Zemin(i == 0 ? "linear-gradient(180deg,#16233b,#2d4f88 76%)" : i == 1 ? "linear-gradient(180deg,#1c1030,#4b2b78 76%)" : "linear-gradient(180deg,#1c1030,#5a2f96 76%)").Ad("bonus" + i);
            k.Ekle(EsyaResim.Hak(b.Esya, en * .88f, boy * .59f).Mutlak(boy * .14f, float.NaN, float.NaN, en * .06f).Saydam(b.Alindi ? .5f : 1), Dugum.Yaz("ÜCRETSİZ", H(8, 2.2f * v, 12), Tip.C7, "#eafff0").Lh(1.4f).Tek().Ic(0, 3).Mutlak(0, float.NaN, float.NaN, 0).Zemin("#1f9a55"), Dugum.Yaz("1", H(9, 2.6f * v, 14), Tip.C7, "#fff").Lh(1).Tek().Mutlak(float.NaN, 4, boy * .26f).YGolge("0 1px 2px #000"),
                Dugum.Satir(b.Alindi ? Dugum.Sim("onay", 11, "#c5ccd2") : null, Dugum.Yaz(b.Alindi ? "Alındı" : hak ? "AL" : Kit.Sayi(M.ToplamAlinan) + "/" + b.Esik, H(9, 2.7f * v, 15), Tip.C7, hak ? "#14120a" : "#c5ccd2").Lh(1).Tek()).Ortala().Bosluk(3).Boy(boy * .24f).Mutlak(float.NaN, 0, 0, 0).Zemin(hak ? "linear-gradient(180deg,#fff34d,#ffe01f)" : "rgba(12,16,22,.82)"));
            if (hak) k.Tikla(() => Is(async () => { string y = await M.BonusAl(no); if (!string.IsNullOrEmpty(y)) { string ad = EsyaKatalogu.AdBul(y); Y.Uyari((ad.Length > 0 ? ad : "Bonus") + " envanterine eklendi"); } }, s => Y.Uyari(s)));
            return Dugum.Sutun(k, Dugum.Yaz(b.Esik + " UC", H(10, 2.9f * v, 16), Tip.C6, "#d5dce0").Lh(1.2f).YOrta().Tek().Dis(3, 0, 0, 0).YGolge("0 1px 2px #000")).En(en).Kucul(0);
        }
        Dugum Paket(int i, UcPaketi p, float boy, float v)
        {
            float H(float az, float c, float cok) => Math.Max(az, Math.Min(cok, c)); var b = Bekleyen(i); int no = i; float yz = H(11, 3.9f * v, 22), alt = Math.Max(24, boy * .185f); string et = i == M.Gozde ? "Arkadaşların Favorileri" : M.Gozde < 0 && i == 0 ? "Başlangıç Paketi" : null; Dugum Us(string s, string r) => Dugum.Satir(Oge.UcSimge(yz * .78f), Dugum.Yaz(s, yz, Tip.C6, r).Lh(1.1f).Tek()).Diz(Hiza.Orta).Bosluk(yz * .16f);
            return Dugum.Sutun(Dugum.Res("Arayuz/Uc/p" + (i + 1), Sigdir.Icer).Esne().BoyAz(0).Dis(4, 0, 0, 0), Dugum.Satir(Us(p.Uc.ToString(), "#c9d0d6"), p.Hediye > 0 ? Dugum.Yaz("+", yz, Tip.C6, "#c9d0d6").Lh(1.1f) : null, p.Hediye > 0 ? Us(p.Hediye.ToString(), "#ffc53a") : null).Ortala().Bosluk(1).Ic(yz * .12f, 0, yz * .3f, 0),
                Dugum.Satir(Dugum.Yaz(b != null ? "ONAY BEKLİYOR" : Fiyat(p.Kurus), b != null ? H(11, 3.2f * v, 18) : H(13, 4.3f * v, 25), Tip.C7, b != null ? "#dfe6ea" : "#15140c").Lh(1).Tek()).Ortala().Boy(alt).Kucul(0).Zemin(b != null ? "#3d6f7a" : "linear-gradient(92deg,#ffe94e,#ffe31f 82%,#d9ec5a 90%,#ffe22a)"))
                .Boy(boy).Kirp().Kenar(1, "rgba(10,14,20,.9)").Zemin("radial-gradient(80% 55% at 50% 40%,#46515e,#29323d 72%,#222a34)").Tikla(() => { sec = no; Yenile(); }).Ad("paket" + i)
                .Ekle(et == null ? null : Dugum.Yaz(et, H(9, 3 * v, 16), Tip.C7, "#1a120c").Lh(1.2f).Tek().Ic(2, 5).Mutlak(0, 0, float.NaN, 0).Zemin("linear-gradient(90deg,#ffb63e,#f58a5c)"));
        }
        Dugum Kart(int i, UcPaketi p, float v)
        {
            float H(float az, float c, float cok) => Math.Max(az, Math.Min(cok, c)); var b = Bekleyen(i); float en = Math.Min(600, Y.En * .82f), y = H(13, 3.5f * v, 18), ic = H(10, 3.4f * v, 24); Dugum P(string s) => Dugum.Yaz(s, y, Tip.C6, "#dbe2e6").Lh(1.32f);
            Dugum D(string s, Action a, bool altin) => Dugum.Yaz(s, H(14, 3.8f * v, 19), Tip.C7, altin ? "#0c0c0a" : Tema.Yazi).Lh(1).Tek().YOrta().Boy(42).Esne().Zemin(altin ? "linear-gradient(180deg,#fff34d,#ffe01f)" : Tema.DugmeZemin).Kenar(1, altin ? "#ffe39b" : Tema.Cizgi).Tikla(a).Etkin(!Mesgul);
            var s2 = Dugum.Sutun(Dugum.Yaz(H(21, 7 * v, 40), Tip.C7, "#fff", p.Hediye > 0 ? new[] { Dugum.P(Kit.Sayi(p.Uc) + " + "), Dugum.P(Kit.Sayi(p.Hediye), "#ffc53a"), Dugum.P(" UC") } : new[] { Dugum.P(Kit.Sayi(p.Uc) + " UC") }).Lh(1), Dugum.Yaz(Fiyat(p.Kurus), y * 1.3f, Tip.C7, "#ffe53a").Lh(1.2f).Dis(3, 0, 5, 0)).Ic(ic).Esne(1.2f).EnAz(0);
            if (b != null) s2.Ekle(Dugum.Yaz(y, Tip.C6, "#dbe2e6", Dugum.P("Talebin yöneticide, onay bekliyor. Talep kodun: "), Dugum.P(b.No, "#ffe03a", 0, Tip.C7)).Lh(1.32f), P("Onaylanınca UC hesabına kendiliğinden yüklenir.").Dis(4, 0, 0, 0)); else s2.Ekle(P("Oyunun içinden ödeme alınmaz ve kart bilgisi istenmez. Talebin yöneticiye gider; ödemeyi onunla yaparsın, onaylayınca UC hesabına yüklenir."));
            s2.Ekle(Dugum.Satir(b != null ? D("VAZGEÇ", () => Is(async () => { await M.TalepGeriAl(b.No); sec = -1; Y.Uyari("Talepten vazgeçtin"); }, h => Y.Uyari(h)), false) : D("KAPAT", Geri, false), b != null ? D("TAMAM", Geri, true) : D("TALEP GÖNDER", () => Is(async () => { await M.TalepAc(i); Y.Uyari("Talebin yöneticiye gönderildi"); }, h => Y.Uyari(h)), true).Ad("talep")).Bosluk(8).Dis(y * .7f, 0, 0, 0));
            return Dugum.Sutun(Dugum.Satir(Dugum.Res("Arayuz/Uc/p" + (i + 1), Sigdir.Icer).Boy(en * .3f).Esne(.8f).Dis(0, 0, 0, 8), s2).Diz(Hiza.Orta).En(en).BoyCok(Y.Boy * .92f).Zemin("linear-gradient(180deg,#2c3642,#1d242d)").KenarU(3, "#ffd21f").Tikla(() => { }, true)).Ortala().Dolu().Zemin("rgba(6,9,13,.74)").Tikla(Geri, true);
        }
    }

    public sealed partial class Oturum
    {
        partial void BaglanOdul(AgIstemci a)
        {
            BaglanRutbe(a);
            string Paket(int i) => i >= 0 && i < a.Uc.Paketler.Length ? Kit.Sayi(a.Uc.Paketler[i].Uc + a.Uc.Paketler[i].Hediye) + " UC" : "UC";
            a.Uc.Degisti += () => { if (a == Istemci) Duyur(Konu.Cuzdan); };
            a.Uc.TalepSonuclandi += (ok, i) => { if (a != Istemci) return; Y.Uyari(ok ? Paket(i) + " hesabına yüklendi" : Paket(i) + " talebin onaylanmadı"); Duyur(Konu.Cuzdan); var e = Y.Bul<UcEkrani>(); if (e != null) e.Acildi(); };
            a.Uc.YeniTalep += (ad, i, n) => { if (a == Istemci) Y.Uyari($"UC talebi: {ad} · {Paket(i)}. Ayarlar › Yönetim"); };
            a.Rp.AzKaldi += (gun, odul) => { if (a == Istemci) Y.Uyari($"RP sezonunun bitmesine {gun} gün kaldı" + (odul > 0 ? $" · {odul} ödülün alınmayı bekliyor" : "")); };
        }
    }
}
