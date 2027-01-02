using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>UC paketleri ve satın alma bonusu (web/uc.js). Oyun içinde ödeme alınmaz: seçilen paket yöneticiye talep olarak gider, onaylanınca UC sunucuda yüklenir.</summary>
    public sealed class UcEkrani : MagazaTabani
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
            Hesapla(); bool var = M.Paketler.Length > 0; var bas = new Dugum().Boy(66 * u).Ekle(Bas_("UC MAĞAZASI").Boy(66 * u), new Dugum().Boy(Math.Max(2, 6 * u)).Zemin("#ff9a1f").Golge("0 0 6px #ff6a00").Mutlak(float.NaN, -16 * u, 1 * u, -16 * u));
            var k = new Dugum().Dolu().Ekle(Zemin_("uc", Gece, "rgba(6,11,20,0)"));
            if (var)
            {
                var b = L(new Dugum(), 105, 500, 615, 340); b.Ekle(new Dugum().Mutlak(76 * u, -20 * u, float.NaN, -30 * u).Boy(Math.Max(2, 3 * u)).Zemin("linear-gradient(90deg,rgba(255,181,74,0),#ffb54a 6%,rgba(255,170,60,.35) 50%,#ffb54a 94%,rgba(255,181,74,0))").Golge("0 0 6px rgba(255,138,28,.7)"), T("SATIN ALMA BONUSU", 78, "#ffeebb").YGecis("#c58a37").Italik().Lh(1).YOrta().YGolge("0 2px 3px rgba(0,0,0,.8)").Mutlak(6 * u, -20 * u, float.NaN, -24 * u));
                for (int i = 0; i < M.Bonuslar.Length && i < 3; i++) b.Ekle(Bonus(i, M.Bonuslar[i]).Mutlak(102 * u, float.NaN, float.NaN, (7 + i * 207) * u)); k.Ekle(b); for (int i = 0; i < M.Paketler.Length && i < 6; i++) k.Ekle(R(Paket(i, M.Paketler[i]), 32 + (2 - i % 3) * 354.5f, i < 3 ? 97 : 448, 332, i < 3 ? 336 : 358));
            }
            else k.Ekle(Bekle(hata, Cek));
            k.Ekle(Serit_(bas, UcKutu(3, Tazele))); if (sec >= 0 && sec < M.Paketler.Length) k.Ekle(Kart(sec, M.Paketler[sec], Y.Boy / 100)); return k;
        }
        async void Tazele() { hata = ""; try { await M.Yenile(); if (Acik) Y.Uyari("Bakiyen güncellendi"); } catch (AgHata h) { if (Acik) Y.Uyari(Hata(h)); } if (Acik) Yenile(); }
        Dugum Bonus(int i, UcBonusu b)
        {
            bool hak = !b.Alindi && M.ToplamAlinan >= b.Esik; int no = i; float w = 184 * u, h = 182 * u, r = 9 * u; string[] bilinen = { "e.okyanus", "y.set.deniz", "d.okyanus" }; bool resimli = i < 3 && b.Esya == bilinen[i];
            var k = new Dugum().En(w).Boy(h).Kose(r).Zemin("#0b1322").Golge(hak ? "0 0 8px rgba(255,190,60,.85)" : "").Ad("bonus" + i).Ekle(resimli ? Rs("b" + i, Sigdir.Kapla).En(w).Boy(139 * u).Kose(r, r, 0, 0) : Dugum.Satir(EsyaResim.Hak(b.Esya, w * .86f, 110 * u)).Ortala().En(w).Boy(139 * u).Kose(r, r, 0, 0).Zemin("radial-gradient(60% 60% at 50% 46%,#4a3a78,#151430)"),
                Dugum.Yaz("ÜCRETSİZ", 24 * u, Tip.C6, "#fff").Italik().Lh(1).Tek().YOrta().Ic(0, 20 * u, 0, 11 * u).Boy(32 * u).Mutlak(0, float.NaN, float.NaN, 0).Zemin("linear-gradient(#2c9c3c,#157327)").Cokgen((a, c) => new[] { r * .6f, 0, a, 0, a - 11 * u, c, 0, c, 0, r * .6f }),
                Dugum.Satir(b.Alindi ? Dugum.Sim("mz_tik", 28 * u, "#6fdc4c") : null, T(b.Alindi ? "Alındı" : hak ? "AL" : Kit.Sayi(M.ToplamAlinan) + "/" + b.Esik, 28, hak ? "#1f1505" : b.Alindi ? "#fff1d2" : "#c9cdd4", hak ? Tip.C7 : Tip.C6).Lh(1)).Ortala().Bosluk(10 * u).Boy(43 * u).Mutlak(float.NaN, 0, 0, 0).Kose(0, 0, r, r).Zemin(hak ? "linear-gradient(#ffd24a,#f0a21c)" : "#0b1322").KenarU(1, "rgba(201,160,92,.5)"), new Dugum().Dolu().Kose(r).Kenar(Math.Max(1, 2 * u), hak ? "#ffd77a" : "#c9a05c"));
            if (hak) k.Tikla(() => Is(async () => { string y = await M.BonusAl(no); if (!string.IsNullOrEmpty(y)) { string ad = EsyaKatalogu.AdBul(y); Y.Uyari((ad.Length > 0 ? ad : "Bonus") + " envanterine eklendi"); } }, s => Y.Uyari(s)));
            return Dugum.Sutun(k, T(b.Esik + " UC", 30, "#fff1d2", Tip.C6).Lh(1).YOrta().Dis(9 * u, 0, 0, 0).YGolge("0 1px 3px #000")).En(w);
        }
        /// <summary>Paketin resmi: alt kenarı kartın zeminine karışır.</summary>
        Dugum PaketResmi(int i, float w, float h, string zemin, string saydam, float kose) => new Dugum().En(w).Boy(h).Ekle(Rs("p" + (i + 1), Sigdir.Kapla).ResimYer(.5f, .4f).Dolu().Cokgen(Kesik(kose, kose, 0, 0)), new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(h * .18f).Zemin($"linear-gradient({saydam},{zemin})"));
        Dugum Paket(int i, UcPaketi p)
        {
            var b = Bekleyen(i); int no = i; bool alt = i > 2; string et = i == M.Gozde ? "Arkadaşların Favorileri" : M.Gozde < 0 && i == 0 ? "Başlangıç Paketi" : null; float w = 332;
            var yz = Dugum.Yaz(45 * u, Tip.C7, "#fff3d8", p.Hediye > 0 ? new[] { Dugum.P(Kit.Sayi(p.Uc) + " + "), Dugum.P(Kit.Sayi(p.Hediye), "#ffc93a"), Dugum.P(" UC") } : new[] { Dugum.P(Kit.Sayi(p.Uc) + " UC") }).Italik().Lh(1).Ara(.3f).Tek().YOrta().YGolge("0 1px 3px #000").Mutlak(float.NaN, 0, (alt ? 96 : 84) * u, 0);
            var k = Ks(new Dugum(), 15, "#07111d", "#dcb063", 2.6f).Tikla(() => { sec = no; Yenile(); }).Ad("paket" + i).Ekle(PaketResmi(i, (w - 10) * u, (alt ? 222 : 211) * u, "#07111d", "rgba(7,17,29,0)", 13 * u).Mutlak(5 * u, float.NaN, float.NaN, 4 * u), yz,
                Ks(Dugum.Satir(T(b != null ? "ONAY BEKLİYOR" : Fiyat(p.Kurus), b != null ? 32 : 47, b != null ? "#fff" : "#171003").Lh(1)).Ortala(), 10, b != null ? "linear-gradient(#3c4a5c,#232e3c)" : "linear-gradient(#ffd75a,#f5a81f)", b != null ? "#8698ad" : "#ffe49a").Boy((alt ? 68 : 62) * u).Mutlak(float.NaN, 14 * u, 14 * u, 14 * u)); if (et == null) return k;
            // kurdelenin çatal uçları: iki dışbükey yarımdan
            Dugum Uc_(bool sol, bool alt2) => new Dugum().En(34 * u).Boy(42 * u).Mutlak(12 * u, sol ? float.NaN : 11 * u, float.NaN, sol ? 11 * u : float.NaN).Zemin("#8d1010").Cokgen((a, c) => { float o = c * .5f, n = sol ? a * .3f : a * .7f; return sol ? alt2 ? new[] { n, o, a, o, a, c, 0, c } : new[] { 0, 0, a, 0, a, o, n, o } : alt2 ? new[] { 0, o, n, o, a, c, 0, c } : new[] { 0, 0, a, 0, n, o, 0, o }; });
            return k.Ekle(Uc_(true, false), Uc_(true, true), Uc_(false, false), Uc_(false, true), Dugum.Satir(T(et, 30, "#fff4dc", Tip.C6).Italik().Lh(1)).Ortala().Boy(42 * u).Mutlak(3 * u, 29 * u, float.NaN, 29 * u).Zemin("linear-gradient(#d42720,#a51214)").Golge("0 1px 3px rgba(0,0,0,.5)"));
        }
        Dugum Kart(int i, UcPaketi p, float v)
        {
            float H(float az, float c, float cok) => Math.Max(az, Math.Min(cok, c)); var b = Bekleyen(i); float en = Math.Min(600, Y.En * .82f), y = H(13, 3.5f * v, 18), ic = H(10, 3.4f * v, 24); Dugum P(string s) => Dugum.Yaz(s, y, Tip.C6, "#dbe2e6").Lh(1.32f);
            Dugum D(string s, Action a, bool altin) => Dugum.Yaz(s, H(14, 3.8f * v, 19), Tip.C7, altin ? "#171003" : "#fff").Lh(1).Tek().YOrta().Boy(42).Esne().Zemin(altin ? "linear-gradient(#ffd75a,#f5a81f)" : "#25303f").Kenar(1, altin ? "#ffe39b" : "rgba(160,186,216,.35)").Tikla(a).Etkin(!Mesgul);
            var s2 = Dugum.Sutun(Dugum.Yaz(H(21, 7 * v, 40), Tip.C7, "#fff", p.Hediye > 0 ? new[] { Dugum.P(Kit.Sayi(p.Uc) + " + "), Dugum.P(Kit.Sayi(p.Hediye), "#ffc53a"), Dugum.P(" UC") } : new[] { Dugum.P(Kit.Sayi(p.Uc) + " UC") }).Italik().Lh(1), Dugum.Yaz(Fiyat(p.Kurus), y * 1.3f, Tip.C7, "#ffe53a").Italik().Lh(1.2f).Dis(3, 0, 5, 0)).Ic(ic).Esne(1.2f).EnAz(0);
            if (b != null) s2.Ekle(Dugum.Yaz(y, Tip.C6, "#dbe2e6", Dugum.P("Talebin yöneticide, onay bekliyor. Talep kodun: "), Dugum.P(b.No, "#ffe03a", 0, Tip.C7)).Lh(1.32f), P("Onaylanınca UC hesabına kendiliğinden yüklenir.").Dis(4, 0, 0, 0)); else s2.Ekle(P("Oyunun içinden ödeme alınmaz ve kart bilgisi istenmez. Talebin yöneticiye gider; ödemeyi onunla yaparsın, onaylayınca UC hesabına yüklenir."));
            s2.Ekle(Dugum.Satir(b != null ? D("VAZGEÇ", () => Is(async () => { await M.TalepGeriAl(b.No); sec = -1; Y.Uyari("Talepten vazgeçtin"); }, h => Y.Uyari(h)), false) : D("KAPAT", Geri, false), b != null ? D("TAMAM", Geri, true) : D("TALEP GÖNDER", () => Is(async () => { await M.TalepAc(i); Y.Uyari("Talebin yöneticiye gönderildi"); }, h => Y.Uyari(h)), true).Ad("talep")).Bosluk(8).Dis(y * .7f, 0, 0, 0));
            return Dugum.Sutun(Ks(Dugum.Satir(PaketResmi(i, en * .38f, en * .38f * .62f, "#0d1625", "rgba(13,22,37,0)", 12 * u).Kucul(0).Dis(0, 0, 0, 24 * u), s2).Diz(Hiza.Orta).En(en).BoyCok(Y.Boy * .92f), 20, "linear-gradient(#111c2e,#0a111d)", Cer, 2.6f).Tikla(() => { }, true)).Ortala().Dolu().Zemin("rgba(6,9,13,.74)").Tikla(Geri, true);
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
