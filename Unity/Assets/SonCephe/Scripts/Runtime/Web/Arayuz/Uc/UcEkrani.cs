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
            k.Ekle(Serit_(bas, UcKutu(3, Tazele))); if (sec >= 0 && sec < M.Paketler.Length) k.Ekle(Kart(sec, M.Paketler[sec])); return k;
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
        /// <summary>UC talebi penceresi; talep gönderildiyse kodu ve vazgeçme düğmesi durur.</summary>
        Dugum Kart(int i, UcPaketi k)
        {
            var b = Bekleyen(i); var d = new Pencere(Y, "tl"); float p = d.p; string top = Kit.Sayi(k.Uc + k.Hediye) + " UC"; Dugum Sol(Dugum c) => Dugum.Satir(c).Diz(Hiza.Orta);
            d.Koy(d.Sira(0, d.Krem("UC SATIN ALMA TALEBİ", 77)), 574, 144, 696, 88); d.Koy(Pencere.R("pk" + (i + 1), Sigdir.Icer), 330, 254, 484, 298); d.Koy(d.Sira(14, d.T("Toplam", 44).Italik(), d.T(top, 48, "#ffc53a").Italik()), 340, 556, 460, 58);
            d.Koy(Sol(d.Krem(Kit.Sayi(k.Uc) + " UC", 82).Italik()).Ekle(k.Hediye > 0 ? d.Sira(10, d.Sim("mz_hediye", 44, "#ffc53a"), d.T($"+ {Kit.Sayi(k.Hediye)} UC BONUS", 42, "#ffc53a").Italik().Lh(1)).Boy(64 * p).Ic(0, 24 * p).Dis(0, 0, 0, 38 * p).Kose(16 * p).Zemin("rgba(24,20,10,.55)").Kenar(Math.Max(1, 2.4f * p), "#f0bd5e").Golge("0 0 6px rgba(255,170,40,.45)").Kucul(0) : null), 852, 240, 660, 84); d.Koy(Sol(d.Altin(Fiyat(k.Kurus), 68).Italik()), 858, 322, 640, 70);
            Dugum Yz(string s) => d.T(s, 31.5f, "#f4f1e8", Tip.C6); d.Koy(Sol(Yz(b != null ? "Talebin yöneticide, onay bekliyor." : "Oyun içinde ödeme alınmaz, kart bilgisi istenmez.")), 945, 411, 585, 52);
            d.Koy(Sol(Yz(b != null ? "Talep kodun: " : "Talebin yöneticiye iletilir. Ödemeyi onunla yaparsın.")).Ekle(b != null ? Dugum.Satir(Dugum.Yaz(b.No, 33 * p, Tip.C7, "#1a1400").Lh(1).Ara(2).Tek()).Ortala().Ic(0, 10 * p).Boy(40 * p).Dis(0, 0, 0, 10 * p).Zemin("#ffe03a").Kose(4 * p).Kucul(0) : null), 945, 463, 585, 52); d.Koy(Sol(Yz($"{(b != null ? "Onaylanınca" : "Onaydan sonra")} hesabına {top} yüklenir.")), 945, 516, 585, 52);
            Action vaz = () => Is(async () => { await M.TalepGeriAl(b.No); sec = -1; Y.Uyari("Talepten vazgeçtin"); }, h => Y.Uyari(h)), iste = () => Is(async () => { await M.TalepAc(i); Y.Uyari("Talebin yöneticiye gönderildi"); }, h => Y.Uyari(h));
            d.Koy(d.Sira(22, d.Sim("carpi", 50, "#f3deb0"), d.Krem(b != null ? "VAZGEÇ" : "KAPAT", 54)).Kose(12 * p).Tikla(b != null ? vaz : Geri).Etkin(!Mesgul), 373, 636, 528, 95); d.Koy(d.Sira(20, d.Sim(b != null ? "mz_tik" : "mz_ucak", 58, "#171003"), d.T(b != null ? "TAMAM" : "TALEP GÖNDER", 56, "#171003").Italik().YGolge("")).Kose(12 * p).Tikla(b != null ? Geri : iste).Etkin(!Mesgul), 931, 633, 546, 99).Ad(b != null ? null : "talep");
            return d.Bitir(Gece, Geri, Geri, Dugum.Satir(Oge.UcSimge(36 * p), d.T(A.Cuzdan.Biliniyor ? Kit.Sayi(A.Cuzdan.Uc) : "–", 43, "#fff")).Diz(Hiza.Orta).Bosluk(12 * p));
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
