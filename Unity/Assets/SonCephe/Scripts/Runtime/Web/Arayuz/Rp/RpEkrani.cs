using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Royale Pass sayfası (web/rpui.js): 100 seviyelik iki sıralı ödül şeridi, görevler, tümünü alma, RP'yi UC ile açma, UC ile seviye alma, sıradaki büyük ödül, kutlamalar ve geçmiş sezonlar.
    /// Hiçbir sayı burada hesaplanıp kaydedilmez; her değişiklik sunucu yanıtıyla gelir.
    /// </summary>
    public sealed class RpEkrani : Sayfa
    {
        const float Huc = 92;
        static readonly (string k, string ad, string sim)[] Bolumler = { ("odul", "Ödüller", "rp_odul"), ("gun", "Günlük görevler", "rp_gun"), ("haf", "Haftalık görevler", "rp_haf"), ("sez", "Sezon görevleri", "rp_sez"), ("bil", "Sezon bilgileri", "rp_bil") };
        /// <summary>Açılışta gösterilecek ödülün hak anahtarı (envanterdeki "RP'YE GİT").</summary>
        public string hedef = "";
        string sek = "odul", hata = ""; int hafta = -1, onSv; bool onPr, yerlesti, sezonSoruldu, set;
        public override Konu Konular => Konu.Rp | Konu.Cuzdan | Konu.Hesap;
        Rp R => A.Rp;

        public override void Acildi() => Cek();
        public override void Geri() { if (onSv > 0) { onSv = 0; Yenile(); } else Kapat(); }
        public override void Saniye() { if (R.Durum == RpDurumu.Acik && AgSaat.Simdi >= R.Bitis + 1500 && !sezonSoruldu) { sezonSoruldu = true; Cek(); } }
        async void Cek()
        {
            hata = ""; if (!A.Baglanti.Bagli) hata = "RP sayfası için oyun sunucusuna bağlı olmalısın"; else try { await R.Yenile(); } catch (AgHata h) { hata = Hata(h); }
            if (!Acik) return; if (hata.Length == 0 && hedef.Length > 0) HedefAc(); if (R.SezonSonu != null) BittiPenceresi(); Yenile();
        }
        void HedefAc()
        {
            string k = hedef; hedef = ""; foreach (bool p in new[] { true, false }) { var L = p ? R.PremiumOduller : R.UcretsizOduller; for (int i = 1; i < L.Length; i++) if (L[i] != null && Array.IndexOf(L[i].Anahtarlar, k) >= 0) { sek = "odul"; onSv = i; onPr = p; Git(i); return; } }
        }
        void Git(int sv) { float g = SeritEn; kayma["serit"] = Math.Max(0, Math.Min(Huc * K * R.EnSeviye - g, (sv - .5f) * Huc * K - g / 2)); yerlesti = true; Yenile(); }
        float SeritEn => Y.En - Y.GS - Y.GR - 20 - (112 + 58) * K;

        // ---------------------------------------------------------------- sayılar
        RpOdulu Odul(bool pr, int i) { var L = pr ? R.PremiumOduller : R.UcretsizOduller; return i > 0 && i < L.Length ? L[i] : null; }
        int BekleyenOdul() { int n = 0; for (int i = 1; i <= R.Seviye; i++) { if (R.OdulAlinabilir(false, i)) n++; if (R.OdulAlinabilir(true, i)) n++; } return n; }
        RpGorev[] Gorevler(string s) => s == "gun" ? R.Gunluk : s == "sez" ? R.SezonGorevleri : R.Haftalik.SelectMany(h => h.Gorevler).ToArray();
        int BekleyenGorev(string s) { int n = 0; foreach (var g in Gorevler(s)) if (g.Durum == 1) n++; return n; }
        enum D { Alindi, Kilitli, PremiumKilitli, Hak }
        D Durum(bool pr, int i) => (pr ? R.AlinanPremium : R.AlinanUcretsiz).Contains(i) ? D.Alindi : R.Seviye < i ? D.Kilitli : pr && !R.Premium ? D.PremiumKilitli : D.Hak;
        string Foto => Oge.Foto(A.Profil.Metin("foto"));

        public override Dugum Ciz()
        {
            float u = K; bool acik = R.Durum == RpDurumu.Acik && R.OzetVar && R.PremiumOduller.Length > 0; if (acik && !yerlesti) { float g = SeritEn; kayma["serit"] = Math.Max(0, Math.Min(Huc * u * R.EnSeviye - g, (Math.Max(1, R.Seviye) - .5f) * Huc * u - g / 2)); yerlesti = true; }
            var bas = Dugum.Satir(Dugum.Yaz("RP", 30 * u, Tip.C7, "#ff8cc6").Italik().Lh(1).YGolge("0 1px 0 rgba(90,14,66,.9)").Tek(), Dugum.Sutun(Dugum.Yaz(Kit.Buyuk(R.SezonAdi.Length > 0 ? R.SezonAdi : "Pembe Kraliçe"), 17 * u, Tip.C7, "#fff").Lh(1).Ara(1).Tek(), Dugum.Yaz("SEZON " + Iki(Math.Max(1, R.SezonNo)), 11 * u, Tip.C6, "#ffb9dd").Lh(1.1f).Ara(1.7f).Tek()).Bosluk(u)).Diz(Hiza.Orta).Bosluk(9 * u);
            var sag = Dugum.Satir(Dugum.Satir(Dugum.Sim("saat", 16 * u, RpParca.Pm), Dugum.Yaz("", 15.6f * u, Tip.C7, "#ffe3f2").Lh(1).Tek().EnAz(104 * u).CanliYazi(() => R.Durum == RpDurumu.Acik ? Sayac(R.Bitis - AgSaat.Simdi) : R.Durum == RpDurumu.Bekliyor ? Sayac(R.Baslangic - AgSaat.Simdi) : R.Durum == RpDurumu.Bitti ? "Bitti" : "–")).Diz(Hiza.Orta).Bosluk(5),
                Dugum.Satir(Oge.Uc(A.Cuzdan.Uc, 16.7f * u)).Ortala().Ic(0, 11 * u).Boy(30 * u).Kose(15 * u).Zemin("rgba(40,10,48,.72)").Kenar(1, "rgba(255,190,226,.4)").Tikla(() => O.Sayfa("uc")).Ad("uc")).Diz(Hiza.Orta).Bosluk(10 * u);
            Dugum govde; if (!acik) govde = Kapali(u); else
            {
                var nav = Dugum.Sutun().Bosluk(4 * u).Ic(8 * u, 0).En(112 * u).Kucul(0);
                foreach (var b in Bolumler) { string k = b.k; int n = k == "odul" ? BekleyenOdul() : k == "bil" ? 0 : BekleyenGorev(k); bool s = sek == k; nav.Ekle(Dugum.Satir(Dugum.Sim(b.sim, 19 * u, s ? "#fff" : "#e9c9df"), Dugum.Yaz(b.ad, 14.4f * u, Tip.C6, s ? "#fff" : "#e9c9df").Lh(1.08f).Ara(.2f)).Diz(Hiza.Orta).Bosluk(7 * u).Ic(0, 14 * u, 0, 8 * u).Boy(40 * u).Zemin(s ? "linear-gradient(90deg,rgba(255,95,176,.62),rgba(255,95,176,.06))" : "linear-gradient(90deg,rgba(60,16,72,.62),rgba(60,16,72,.12))").KenarS(3, s ? RpParca.Pm : "transparent").Tikla(() => { if (sek == k) return; sek = k; onSv = 0; Yenile(); }).Ad("rs_" + k).Ekle(n > 0 ? Say(n).Mutlak(3, 4) : null)); }
                govde = Dugum.Satir(nav, (sek == "odul" ? Oduller(u) : sek == "bil" ? Bilgi(u) : Gorev(u)).Esne().EnAz(0)).Diz(Hiza.Esnet);
            }
            var kok = Kabuk(bas, sag, govde, null, "rgba(255,170,216,.28)", 44 * u); // 3B vitrin arkada durur; yazı sütunları koyu geçişle okunur
            return new Dugum().Mutlak(0, 0, 0, 0).Zemin("#1d0a26").Ekle(Dugum.Res("Arayuz/Rp/ar_saray").ResimYer(.5f, .4f).Dolu(), new Dugum().Dolu().Zemin("radial-gradient(60% 80% at 34% 44%,rgba(255,126,200,.2),transparent 70%),linear-gradient(90deg,rgba(24,7,36,.82),rgba(38,10,50,.38) 34%,rgba(26,8,40,.62) 66%,rgba(20,6,32,.93)),linear-gradient(rgba(20,6,30,.55),transparent 30%,rgba(16,4,26,.86) 74%)"), kok);
        }
        static Dugum Say(int n) => Dugum.Yaz(n.ToString(), 11, Tip.C7, "#fff").Lh(1.45f).Tek().YOrta().Ic(0, 4).EnAz(16).Kose(8).Zemin("#ff2f86");

        Dugum Kapali(float u)
        {
            var d = Dugum.Sutun().Ortala().Bosluk(12); Dugum Y1(string s) => Dugum.Yaz(s, 18 * u, Tip.C6, "#ffe3f2").Lh(1.35f).YOrta().EnCok(520 * u);
            if (hata.Length > 0) d.Ekle(Y1(hata), RpParca.Dugme("YENİDEN DENE", Cek, u)); else if (!R.OzetVar) d.Ekle(Kit.Halka(28, RpParca.Pm), Y1("Yükleniyor…"));
            else d.Ekle(Y1(R.Durum == RpDurumu.Bitti ? (R.SezonAdi.Length > 0 ? R.SezonAdi : "RP") + " sezonu bitti. Kazandığın kozmetikler envanterinde kalır." : R.Durum == RpDurumu.Bekliyor ? $"{R.SezonAdi} sezonu {Tarih(R.Baslangic)} tarihinde başlıyor." : "RP sezonu şu an kapalı."), R.Gecmis.Length > 0 ? Gecmis(u) : null); return d;
        }
        static string Tarih(double t) => Oge.GunAy(t) + " " + Oge.Saat(t);
        Dugum Gecmis(float u) { var d = Dugum.Sutun(Dugum.Yaz("GEÇMİŞ SEZONLAR", 14 * u, Tip.C7, "#f0bfdb").Lh(1.3f)).Bosluk(3); foreach (var g in R.Gecmis) d.Ekle(Dugum.Yaz($"Sezon {Iki(g.No)} · {g.Ad} · seviye {g.Seviye}{(g.Premium ? " · premium" : "")}", 14 * u, Tip.C6, "#fff4f8").Lh(1.35f)); return d; }

        // ---------------------------------------------------------------- ödüller
        Dugum Oduller(float u)
        {
            float alt = 156 * u, sagEn = 222 * u, en = Y.En - Y.GS - Y.GR - 20 - 112 * u, sEn = en - sagEn - 12 * u, sBoy = Y.Boy - Y.GU - Y.GA - 44 * u - alt - 2 * u; var d = new Dugum(); var o = onSv > 0 ? Odul(onPr, onSv) : null; if (o == null) onSv = 0;
            if (o != null) d.Ekle(Vitrin(o, sEn, sBoy, u).Mutlak(0, float.NaN, float.NaN, 4 * u)); else d.Ekle(Onizle(set ? "rpset" : "rp", sEn, sBoy, () => Dugum.Res("Arayuz/Rp/cabrio_ikon", Sigdir.Icer).En(sEn * .66f).Boy(sBoy * .7f)).Mutlak(0, float.NaN, float.NaN, 4 * u));
            d.Ekle((o != null ? OnizlemePano(o, u) : SagPano(u)).En(sagEn).Mutlak(8 * u, 4 * u)); int n = BekleyenOdul();
            var ser = Dugum.Serit(R.EnSeviye, 1, Huc * u, 0, i => Hucre(i + 1, u)).Kaydir("serit", 2).Zemin("rgba(26,6,38,.58)").Esne().EnAz(0);
            d.Ekle(Dugum.Sutun(Dugum.Satir(new Dugum().Esne(), RpParca.Dugme("MEVCUT SEVİYEYE GİT", () => Git(Math.Max(1, R.Seviye)), u, true, 27), RpParca.Etkin(RpParca.Dugme("TÜMÜNÜ AL" + (n > 0 ? $" ({n})" : ""), () => Al(() => R.OdullerinHepsiniAl()), u, false, 27).Ad("tumu"), n > 0 && !Mesgul)).Bosluk(8 * u).Ic(0, 4 * u, 0, 0).Boy(32 * u).Diz(Hiza.Bas),
                Dugum.Satir(Dugum.Sutun(Dugum.Satir(Dugum.Yaz("ÜCRETSİZ", 12.8f * u, Tip.C7, "#e7d6ef").Lh(1).Tek()).Ortala().Boy(50 * u), new Dugum().Boy(16 * u), Dugum.Satir(Dugum.Yaz("PREMIUM", 12.8f * u, Tip.C7, "#fff").Lh(1).Tek()).Ortala().Boy(54 * u).Zemin("linear-gradient(90deg,rgba(232,164,136,.72),rgba(255,95,176,.45))")).En(58 * u).Kucul(0).Zemin("rgba(26,6,38,.82)"), ser).Esne().Diz(Hiza.Esnet)).Boy(alt).Mutlak(float.NaN, 0, 0, 0));
            return d;
        }
        /// <summary>Seviye çizgisinin bu hücreye düşen parçası: hücre ortasından ortasına.</summary>
        Dugum Cizgi(int i, float u, float w)
        {
            float ilk = i == 1 ? .5f : 0, uc = i == R.EnSeviye ? .5f : 1, dolu = Math.Max(0, Math.Min(R.EnSeviye - .5f, R.Seviye - .5f + (R.SeviyePuani > 0 && R.Seviye < R.EnSeviye ? (float)R.SeviyeIciPuan / R.SeviyePuani : 0))) - (i - 1), d = Math.Max(0, Math.Min(uc, dolu));
            return new Dugum().Mutlak(56 * u, float.NaN, float.NaN, 0).En(w).Boy(4 * u).Ekle(new Dugum().Mutlak(0, float.NaN, float.NaN, ilk * w).En((uc - ilk) * w).Boy(4 * u).Zemin("rgba(255,255,255,.14)"), d > 0 ? new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(d * w).Boy(4 * u).Zemin("#ff5fb0") : null);
        }
        Dugum Hucre(int i, float u) => Dugum.Sutun(Cizgi(i, u, Huc * u), Yuva(false, i, 47 * u, u), Dugum.Satir(Dugum.Yaz(i.ToString(), 12 * u, Tip.C7, i == R.Seviye ? "#c02a7c" : i < R.Seviye ? "#fff" : "#d8bfe0").Lh(1.17f).Tek().YOrta().Ic(0, 5 * u).EnAz(26 * u).Kose(7 * u).Zemin(i == R.Seviye ? "#fff" : i < R.Seviye ? "#d9468f" : "#43204f")).Ortala().Boy(16 * u), Yuva(true, i, 51 * u, u)).Ic(0, 3 * u).En(Huc * u);
        Dugum Yuva(bool pr, int i, float boy, float u)
        {
            var o = Odul(pr, i); var d = new Dugum().Boy(boy).Dis(2 * u, 0, 1 * u, 0).Kucul(0); if (o == null) return d; var h = Durum(pr, i); bool hak = h == D.Hak; float en = (Huc - 6) * u, ic = hak ? 16 * u : 3 * u; string renk = RpParca.Renk(o.Nadirlik);
            d.Kose(3 * u).Zemin(RpParca.Kutu(o.Nadirlik)).KenarA(2.5f * u, renk).Kirp().Ad((pr ? "p" : "u") + i).Tikla(() => { set = false; onSv = i; onPr = pr; Yenile(); });
            d.Ekle(RpParca.Resim(o, en * .9f, boy - ic - 6 * u, Foto).Mutlak(2.5f * u, float.NaN, float.NaN, en * .05f).Saydam(h == D.Alindi ? .42f : hak ? 1 : .62f)); if (o.AnaOdul) d.Ekle(new Dugum().Dolu().Kenar(1, renk).Kose(3 * u).Zemin("radial-gradient(70% 70% at 50% 50%,transparent 55%,rgba(255,180,222,.28))"));
            if (h == D.Alindi) d.Ekle(Dugum.Satir(Dugum.Sim("so_tik", 25 * u, "#9dffc8")).Ortala().Dolu()); else if (hak) d.Ekle(Dugum.Yaz("AL", 11.5f * u, Tip.C7, "#fff").Lh(1.3f).Tek().YOrta().YGolge("0 1px 1px rgba(90,8,60,.7)").Mutlak(float.NaN, 0, 0, 0).Zemin("linear-gradient(90deg,#ff5fb0,#ff8fc9)").Tikla(() => Al(() => R.OdulAl(pr, i))).Ad("al_" + (pr ? "p" : "u") + i)); else d.Ekle(Dugum.Sim("kilit", 13 * u, "#fff").Mutlak(2, 2));
            return d;
        }
        Dugum SagPano(float u)
        {
            bool son = R.Seviye >= R.EnSeviye; float yu = son ? 1 : R.SeviyePuani > 0 ? (float)R.SeviyeIciPuan / R.SeviyePuani : 0; var d = Dugum.Sutun().Bosluk(7 * u);
            d.Ekle(Dugum.Satir(RpParca.Rozet(R.Seviye.ToString(), u), Dugum.Sutun(Dugum.Satir(Dugum.Yaz("RP SEVİYESİ", 13 * u, Tip.C7, "#fff4f8").Lh(1).Ara(.7f).Tek(), R.Premium ? Dugum.Yaz("PREMIUM", 9.5f * u, Tip.C7, "#5a1a3c").Lh(1.3f).Tek().Ic(0, 5).Kose(3).Zemin("linear-gradient(90deg,#ffe3b8,#ffb3da)") : null).Diz(Hiza.Orta).Bosluk(6), Kit.Cubuk(yu, 7 * u, RpParca.Dolgu, "rgba(12,2,20,.7)", 4).Dis(5 * u, 0, 4 * u, 0), Dugum.Yaz(son ? $"En yüksek seviye · {Kit.Sayi(R.Puan)} RP" : $"{Kit.Sayi(R.SeviyeIciPuan)} / {Kit.Sayi(R.SeviyePuani)} RP", 13.4f * u, Tip.C6, "#ffd0e8").Lh(1).Tek()).Esne()).Diz(Hiza.Orta).Bosluk(9 * u));
            bool dar = !R.Premium && !son && R.SeviyeFiyati > 0; if (!R.Premium) d.Ekle(AcDugme(u, dar ? 36 : 44, " UC")); if (!son && R.SeviyeFiyati > 0) d.Ekle(Dugum.Satir(Dugum.Yaz("SEVİYE SATIN AL", 14 * u, Tip.C7, "#ffe3f2").Lh(1).Ara(.4f).Tek(), Oge.Uc(R.SeviyeFiyati, 13 * u, "#ffd76a")).Ortala().Bosluk(8 * u).Boy((dar ? 26 : 30) * u).Kose(4 * u).Zemin(RpParca.Mor).Kenar(1, "rgba(255,190,226,.35)").Tikla(() => Y.Ac(new RpSeviyeEkrani())).Ad("seviyeal"));
            RpOdulu o = null; int an = 0; bool ap = false; for (int i = 1; i <= R.EnSeviye && o == null; i++) foreach (bool p in new[] { false, true }) { var x = Odul(p, i); if (o == null && x != null && x.AnaOdul && Durum(p, i) != D.Alindi) { o = x; an = i; ap = p; } }
            if (o != null) d.Ekle(Dugum.Satir(RpParca.Resim(o, (dar ? 44 : 62) * u, (dar ? 30 : 46) * u, Foto), Dugum.Sutun(Dugum.Yaz((R.Seviye >= an ? "ALINMAYI BEKLİYOR" : "SIRADAKİ BÜYÜK ÖDÜL") + (dar ? " · RP " + an : ""), 10.5f * u, Tip.C6, "#ffb9dd").Lh(1).Ara(.8f).Tek(), Dugum.Yaz(o.Ad, 14 * u, Tip.C7, "#fff").Lh(1.05f).Ara(.3f).Satirlar(dar ? 1 : 2), dar ? null : Dugum.Yaz("RP " + an, 12 * u, Tip.C6, "#c9b6ff").Lh(1).Tek()).Bosluk(2).Esne()).Diz(Hiza.Orta).Bosluk(8 * u).Ic(4 * u, 8 * u).Kose(4 * u).Zemin("rgba(44,12,54,.72)").Kenar(1, "rgba(255,190,226,.3)").Tikla(() => { onSv = an; onPr = ap; Git(an); }).Ad("buyuk"));
            return d;
        }
        Dugum AcDugme(float u, float boy, string uc) => Dugum.Satir(Dugum.Yaz("RP’Yİ AÇ", 18 * u, Tip.C7, "#fff").Lh(1).Ara(.5f).Tek().YGolge("0 1px 2px rgba(90,8,60,.75)"), Oge.UcSimge(12 * u), Dugum.Yaz(Kit.Sayi(R.Fiyat) + uc, 18 * u, Tip.C7, "#fff").Lh(1).Ara(.5f).Tek()).Ortala().Bosluk(8 * u).Boy(boy * u).Kose(4 * u).Zemin("linear-gradient(100deg,#ff9bd0,#ff4fa8 45%,#d93f9a 70%,#f2a98f)").Kenar(1, "#ffe1ef").Golge("0 3px 14px rgba(255,70,160,.38)").Tikla(SatinPenceresi).Ad("rpac").Canlandir(Canli.Parla, 4.2f);

        // ---------------------------------------------------------------- önizleme
        Dugum Vitrin(RpOdulu o, float en, float boy, float u)
        {
            string k = RpParca.AnaHak(o), a = k.IndexOf('.') > 0 ? k.Substring(k.IndexOf('.') + 1) : ""; if (EsyaResim.UcBoyutlu(k)) return Onizle("odul:" + string.Join(",", o.Anahtarlar), en, boy, () => RpParca.Resim(o, en * .6f, boy * .8f, Foto));
            float m = boy * .62f; var ad = Dugum.Yaz(A.Profil.Ad, 18 * u, Tip.C7, "#fff").Lh(1.1f).Tek().YOrta().YGolge("0 1px 3px #000"); Dugum Av(string f, string c) => Oge.Avatar(m, f, "", "", c, A.Rutbe.SezonNo, true); string cer = Kademe.CerceveGor(A.Profil); Dugum ic;
            switch (k[0]) { case 'v': ic = Dugum.Sutun(Av("Arayuz/Rp/av_" + a, cer), ad).Ortala().Bosluk(6); break; case 'c': ic = Dugum.Sutun(Av(Foto, a), ad).Ortala().Bosluk(6); break;
                case 'g': ic = Dugum.Sutun(Av(Foto, cer), ad).Ortala().Bosluk(6).En(en * .86f).Boy(boy * .9f).Kose(6).Kirp(); ic.cocuk.Insert(0, Dugum.Res("Arayuz/Rp/ar_" + a).Dolu()); break; case 'u' when o.Uc == 0: ic = Dugum.Sutun(Dugum.Yaz(EsyaResim.UnvanAdi(a), 22 * u, Tip.C7, "#fff").Lh(1.2f).Tek().Ic(3, 16).Kose(4).Zemin("linear-gradient(90deg,transparent,rgba(255,95,176,.75) 20%,rgba(255,95,176,.75) 80%,transparent)"), Av(Foto, cer), ad).Ortala().Bosluk(6); break; default: ic = RpParca.Resim(o, 150 * u, 150 * u, Foto).Canlandir(Canli.Nabiz, 2.6f); break; }
            return Dugum.Satir(ic).Ortala().En(en).Boy(boy);
        }
        Dugum OnizlemePano(RpOdulu o, float u)
        {
            int i = onSv; bool pr = onPr; var h = Durum(pr, i); string k = RpParca.AnaHak(o); var d = Dugum.Sutun().Bosluk(7 * u);
            d.Ekle(Dugum.Yaz($"RP {i} · {(pr ? "PREMIUM" : "ÜCRETSİZ")}", 12 * u, Tip.C6, "#ffb9dd").Lh(1).Ara(.9f).Tek(), Dugum.Yaz(o.Ad, 21 * u, Tip.C7, "#fff").Lh(1.02f), Dugum.Yaz(13 * u, Tip.C6, "#f3dcea", o.Uc > 0 ? Dugum.P("") : Dugum.P(RpParca.Nadirlik[Math.Max(0, Math.Min(5, o.Nadirlik))] + "  ", RpParca.Renk(o.Nadirlik), 0, Tip.C7), Dugum.P(RpParca.TurAdi(o.Tur) + (k.StartsWith("y.canta.ayi", StringComparison.Ordinal) ? " · üç seviyesi birlikte" : ""))).Lh(1.2f));
            if (k.StartsWith("o.", StringComparison.Ordinal) || k.StartsWith("e.", StringComparison.Ordinal) || o.Tur == "arac" || o.Tur == "kiyafet" || o.Tur == "kanat") d.Ekle(Dugum.Yaz("Yalnız görünüm değişir; hasar, hız ve dayanıklılık aynıdır.", 12.5f * u, Tip.C6, "#d9bcd6").Lh(1.2f));
            Dugum Not(string sim, string s) => Dugum.Satir(Dugum.Sim(sim, 15 * u, "#ffd0e8"), Dugum.Yaz(s, 14 * u, Tip.C6, "#ffd0e8").Lh(1.1f)).Diz(Hiza.Orta).Bosluk(7).Ic(0, 10 * u).Boy(34 * u).Zemin("rgba(26,6,38,.7)");
            if (h == D.Hak) d.Ekle(RpParca.Dugme("ÖDÜLÜ AL", () => Al(() => R.OdulAl(pr, i)), u, false, 40, 16).Etkin(!Mesgul).Ad("odulal")); else if (h == D.PremiumKilitli) d.Ekle(AcDugme(u, 40, "")); else if (h == D.Kilitli) d.Ekle(Not("kilit", $"RP {i} seviyesinde açılır")); else if (o.Uc > 0) d.Ekle(Not("so_tik", "Bakiyene eklendi"));
            else { char c = k.Length > 0 ? k[0] : ' '; d.Ekle(RpParca.Dugme("vguc".IndexOf(c) >= 0 ? "PROFİLDE KULLAN" : "mj".IndexOf(c) >= 0 ? "LOBİDE KULLAN" : "ENVANTERDE AÇ", () => Kullan(k), u)); }
            Dugum Yn(int y) => Dugum.Satir(Dugum.Sim("so_sol", 17 * u, "#fff").Don(y > 0 ? 180 : 0)).Ortala().Kare(32 * u).Kucul(0).Kose(3).Zemin(RpParca.Mor).Tikla(() => { int j = i; do j += y; while (j >= 1 && j <= R.EnSeviye && Odul(pr, j) == null); if (j < 1 || j > R.EnSeviye) return; onSv = j; Git(j); }).Ad(y < 0 ? "onceki" : "sonraki");
            Dugum Zm(string s, float kat) => Dugum.Satir(Dugum.Yaz(s, 18 * u, Tip.O7, "#fff").Lh(1)).Ortala().Kare(32 * u).Kucul(0).Kose(3).Zemin(RpParca.Mor).Tikla(() => O.Onizleme.Yakin("odul:" + string.Join(",", o.Anahtarlar), kat)); bool uc3 = O.Onizleme != null && EsyaResim.UcBoyutlu(k);
            return d.Ekle(Dugum.Satir(Yn(-1), uc3 ? Zm("+", 1.3f) : null, uc3 ? Zm("−", .77f) : null, Yn(1), RpParca.Dugme("KAPAT", () => { onSv = 0; Yenile(); }, u, true, 32).Esne().Ic(0, 4)).Bosluk(5 * u).Diz(Hiza.Orta));
        }
        void Kullan(string k) { char c = k[0]; if ("vguc".IndexOf(c) >= 0) { Kapat(); O.Sayfa("profil"); } else if ("mj".IndexOf(c) >= 0) { Kapat(); var l = Y.Bul<LobiEkrani>(); if (l != null) l.HareketAc(); } else { Kapat(); O.EnvanterAc(k); } }

        // ---------------------------------------------------------------- görevler ve bilgi
        Dugum Gorev(float u)
        {
            if (hafta < 0) { hafta = 0; for (int i = 0; i < R.Haftalik.Length; i++) if (R.Haftalik[i].Acik) hafta = i; } bool hf = sek == "haf"; var H = hf && hafta < R.Haftalik.Length ? R.Haftalik[hafta] : null; var L = sek == "gun" ? R.Gunluk : sek == "sez" ? R.SezonGorevleri : H != null ? H.Gorevler : new RpGorev[0];
            int n = 0, tp = 0, al = 0; foreach (var g in L) { tp += g.Puan; if (g.Durum == 1) n++; if (g.Durum == 2) al += g.Puan; } double son = sek == "gun" ? R.GunBitis : R.Bitis; string on = sek == "gun" ? "Yenilenmesine " : "Bitmesine ";
            var bas = Dugum.Satir(Dugum.Sutun(Dugum.Yaz(sek == "gun" ? "GÜNLÜK GÖREVLER" : hf ? "HAFTALIK GÖREVLER" : "SEZON GÖREVLERİ", 19 * u, Tip.C7, "#fff4f8").Lh(1).Ara(.7f).Tek(), Dugum.Yaz("", 13 * u, Tip.C6, "#f3cfe4").Lh(1).Tek().CanliYazi(() => on + Sayac(son - AgSaat.Simdi) + $" · {Kit.Sayi(al)} / {Kit.Sayi(tp)} RP alındı")).Bosluk(4 * u).Esne(),
                RpParca.Etkin(RpParca.Dugme("TÜMÜNÜ AL" + (n > 0 ? $" ({n})" : ""), () => HepsiniAl(L), u, false, 30, 15).Ad("gorevtumu"), n > 0 && !Mesgul)).Diz(Hiza.Orta).Bosluk(12 * u).Kucul(0);
            var d = Dugum.Sutun(bas).Bosluk(7 * u).Ic(8 * u, 0, 0, 12 * u);
            if (hf) { var t = Dugum.Satir().Bosluk(5 * u).Kucul(0); for (int i = 0; i < R.Haftalik.Length; i++) { int j = i; var h = R.Haftalik[i]; int b = 0; foreach (var g in h.Gorevler) if (g.Durum == 1) b++; bool s = i == hafta; t.Ekle(Dugum.Satir(h.Acik ? null : Dugum.Sim("kilit", 13 * u, "#e9c9df"), Dugum.Yaz(i + 1 + ". HAFTA", 14 * u, Tip.C7, s ? "#fff" : "#e9c9df").Lh(1).Tek()).Ortala().Bosluk(5).Boy(30 * u).Esne().Zemin(s ? "rgba(255,95,176,.34)" : "rgba(60,16,72,.7)").KenarA(2, s ? RpParca.Pm : "transparent").Tikla(() => { hafta = j; Yenile(); }).Ad("hf" + j).Ekle(b > 0 ? Say(b).Mutlak(3, 4) : null)); } d.Ekle(t); }
            var li = Dugum.Sutun().Bosluk(5 * u).Ic(0, 0, 10, 0).Kaydir("gorev_" + sek + hafta).Esne();
            if (H != null && !H.Acik) li.Ekle(Dugum.Yaz("", 15 * u, Tip.C6, "#ffe3f2").Lh(1.35f).Ic(12 * u).CanliYazi(() => $"Bu haftanın görevleri {Sayac(H.AcilisZamani - AgSaat.Simdi)} sonra açılır ({Tarih(H.AcilisZamani)})."));
            else foreach (var g in L.OrderBy(x => x.Durum == 1 ? 0 : x.Durum == 0 ? 1 : 2).ThenByDescending(x => x.Hedef > 0 ? x.Deger / x.Hedef : 0)) li.Ekle(GorevSatiri(g, u));
            return d.Ekle(li);
        }
        Dugum GorevSatiri(RpGorev g, float u)
        {
            double y(double v) => g.Sure ? Math.Floor(v / 60) : v; string k = g.Anahtar;
            return Dugum.Satir(Dugum.Sutun(Dugum.Yaz(g.Ad, 15 * u, Tip.C7, "#fff4f8").Lh(1.1f).Tek(), Dugum.Yaz(g.Aciklama, 12 * u, Tip.C6, "#e2c6dc").Lh(1.15f).Tek(), Kit.Cubuk(g.Hedef > 0 ? (float)Math.Min(1, g.Deger / g.Hedef) : 0, 5 * u, RpParca.Dolgu, "rgba(12,2,20,.7)", 4).Dis(4 * u, 0, 0, 0)).Esne(), Dugum.Yaz(g.Durum == 2 ? "" : $"{Kit.Sayi(y(g.Deger))} / {Kit.Sayi(y(g.Hedef))}{(g.Sure ? " dk" : "")}", 14 * u, Tip.C6, "#fff4f8").Lh(1).Tek().YSag().En(100 * u).Kucul(0),
                Dugum.Yaz(17 * u, Tip.C7, "#ffb0d8", Dugum.P("+" + g.Puan), Dugum.P("RP", null, 11 * u)).Lh(1).Tek().YSag().En(56 * u).Kucul(0), g.Durum == 1 ? RpParca.Dugme("AL", () => GorevAl(() => R.GorevAl(k)), u, false, 30, 15).En(78 * u).Ic(0).Etkin(!Mesgul).Ad("g_" + k) : Dugum.Satir(g.Durum == 2 ? Dugum.Sim("so_tik", 13 * u, "#9dffc8") : null, Dugum.Yaz(g.Durum == 2 ? "ALINDI" : "SÜRÜYOR", 12 * u, Tip.C7, g.Durum == 2 ? "#9dffc8" : "#cdb1d6").Lh(1).Tek()).Ortala().Bosluk(4).En(78 * u).Kucul(0))
                .Diz(Hiza.Orta).Bosluk(9 * u).Ic(4 * u, 10 * u).BoyAz(52 * u).Kucul(0).Zemin(g.Durum == 1 ? "linear-gradient(90deg,rgba(255,95,176,.42),rgba(60,16,72,.78))" : "rgba(42,12,54,.78)").Saydam(g.Durum == 2 ? .62f : 1);
        }
        void GorevAl(Func<Task<int>> f) => Is(async () => { int s0 = R.Seviye; int rp = await f(); Y.Cihaz.Tik(); if (rp > 0) Y.Uyari($"+{Kit.Sayi(rp)} RP"); if (R.Seviye > s0) SeviyePenceresi(s0, R.Seviye); }, s => Y.Uyari(s));
        /// <summary>Yalnız görünen listedeki biten görevler alınır; hepsi buradaysa tek istekle.</summary>
        void HepsiniAl(RpGorev[] L)
        {
            var b = new List<string>(); foreach (var g in L) if (g.Durum == 1) b.Add(g.Anahtar); if (b.Count == 0) return; int hep = BekleyenGorev("gun") + BekleyenGorev("haf") + BekleyenGorev("sez");
            GorevAl(hep == b.Count ? R.GorevlerinHepsiniAl : (Func<Task<int>>)(async () => { int t = 0; foreach (var k in b) t += await R.GorevAl(k); return t; }));
        }
        Dugum Bilgi(float u)
        {
            int uc = 0; foreach (var o in R.PremiumOduller) if (o != null) uc += o.Uc; foreach (var o in R.UcretsizOduller) if (o != null) uc += o.Uc;
            var t = new Dugum().Izgara(92 * u, -1, 92 * u, -1).Bosluk(9 * u).Ic(9 * u, 12 * u).Zemin("rgba(42,12,54,.78)").Kucul(0); void E(string a, string b) => t.Ekle(Dugum.Yaz(a, 14 * u, Tip.C6, "#f0bfdb").Lh(1.35f).Tek(), Dugum.Yaz(b, 14 * u, Tip.C7, "#fff4f8").Lh(1.35f));
            E("Süre", R.GunSayisi + " gün"); E("Seviye", $"{R.EnSeviye} (her biri {Kit.Sayi(R.SeviyePuani)} RP)"); E("RP’yi açma", Kit.Sayi(R.Fiyat) + " UC"); if (R.SeviyeFiyati > 0) E("Bir seviye", Kit.Sayi(R.SeviyeFiyati) + " UC"); E("Toplam RP’n", Kit.Sayi(R.Puan)); E("UC ile alınan", R.UcIleAlinan + " seviye");
            var l = Dugum.Sutun().Bosluk(5 * u).Ic(9 * u, 12 * u).Zemin("rgba(42,12,54,.6)").Kucul(0); void M(string s) => l.Ekle(Dugum.Satir(new Dugum().Kare(5 * u).Kose(3 * u).Zemin(RpParca.Pm).Dis(7 * u, 0, 0, 0).Kucul(0), Dugum.Yaz(s, 14 * u, Tip.C6, "#fff4f8").Lh(1.35f).Esne()).Bosluk(8 * u));
            M("RP’yi açmadan da görev yapar, seviye atlar ve ücretsiz satırı alırsın."); M("RP’yi sonradan açarsan ulaştığın bütün seviyelerin premium ödüllerini alabilirsin."); M("Sezon, rütbe sezonuyla aynı gün gece 03.00’te biter; ikisi birlikte sıfırlanır."); M("Günlük görevler her gece 00.00’da yenilenir. Biten ama almadığın günlük görevin puanı kaybolmaz."); M("Özel odada oynanan maçlar göreve sayılmaz."); M("Sezon bitince hak ettiğin ama almadığın ödüller hesabına kendiliğinden eklenir. Kozmetikler sende kalır; RP yalnız bu sezon geçerlidir."); M($"Bütün ödülleri alan RP’li oyuncu toplam {Kit.Sayi(uc)} UC kazanır. UC alındığı anda bakiyene eklenir."); M("RP eşyaları yalnız görünümdür, savaşta üstünlük vermez.");
            return Dugum.Sutun(Dugum.Yaz("SEZON BİLGİLERİ", 19 * u, Tip.C7, "#fff4f8").Lh(1).Ara(.7f).Tek().Kucul(0), Dugum.Yaz(Tarih(R.Baslangic) + " – " + Tarih(R.Bitis), 13 * u, Tip.C6, "#f3cfe4").Lh(1).Tek().Kucul(0), Dugum.Sutun(t, l, R.Gecmis.Length > 0 ? Gecmis(u).Kucul(0) : null).Bosluk(6 * u).Ic(0, 0, 10, 0).Kaydir("bilgi").Esne()).Bosluk(6 * u).Ic(8 * u, 0, 0, 12 * u);
        }

        // ---------------------------------------------------------------- alma, açma, kutlama
        void Al(Func<Task<(bool premium, int seviye)[]>> f) => Is(async () => { var L = await f(); if (L.Length == 0) return; bool son = false; foreach (var x in L) if (x.premium && x.seviye == R.EnSeviye) son = true; if (son) Kutlama(L); else Kazandin(L); }, s => Y.Uyari(s));
        List<RpOdulu> OdulList((bool premium, int seviye)[] L) { var o = new List<RpOdulu>(); foreach (var x in L) { var y = Odul(x.premium, x.seviye); if (y != null) o.Add(y); } return RpParca.Topla(o); }
        void Kazandin((bool premium, int seviye)[] L)
        {
            var O2 = OdulList(L); Y.Cihaz.Titret(20); Y.Ac(new RpPencere { kelebek = 12, kur = p => { float u = K; var g = Dugum.Satir().Sar().Bosluk(7 * u).Dagit(Dagit.Orta).EnCok(Math.Min(Y.En * .94f, 700 * u)); foreach (var o in O2) g.Ekle(RpParca.Kart(o, u, Foto)); return Dugum.Sutun(Dugum.Yaz(L.Length == 1 ? "ÖDÜL ALINDI" : L.Length + " ÖDÜL ALINDI", 42 * u, Tip.C7, "#fff").Lh(1).Ara(1).YGolge("0 0 18px rgba(255,95,176,.9),0 2px 0 #a82a74").Canlandir(Canli.Buyu, .5f), Dugum.Sutun(g).BoyCok(230 * u).Kaydir("kz"), RpParca.Dugme("TAMAM", p.Kapat, u, false, 40, 16).EnAz(140 * u)).Diz(Hiza.Orta).Bosluk(11 * u); } });
        }
        void Kutlama((bool premium, int seviye)[] L)
        {
            onSv = 0; set = true; Yenile(); Y.Cihaz.Titret(60); Y.Ac(new RpPencere { kelebek = 30, kapaninca = () => { set = false; Yenile(); }, kur = p => { float u = K; return Dugum.Sutun(Dugum.Yaz("TEBRİKLER!", 42 * u, Tip.C7, "#fff").Lh(1).YOrta().YGolge("0 0 18px rgba(255,95,176,.9),0 2px 0 #a82a74").Canlandir(Canli.Buyu, .5f), Dugum.Yaz($"RP {R.EnSeviye} SEVİYESİNE ULAŞTIN", 20 * u, Tip.C7, "#ffd0e8").Lh(1.1f).Ara(.6f).YOrta(), Dugum.Yaz(Kit.Buyuk(R.SezonAdi) + " SETİ", 28 * u, Tip.C7, "#ff9ed0").Lh(1).YOrta(), Dugum.Satir(RpParca.Dugme("ÖDÜLLERİ GÖR", () => { p.Kapat(); Kazandin(L); }, u, false, 40, 15), RpParca.Dugme("KAPAT", p.Kapat, u, true, 40, 15)).Dagit(Dagit.Orta).Bosluk(10)).Bosluk(12 * u).En(350 * u).Kendi(Hiza.Son).Dis(0, Y.En * .06f, 0, 0); } });
        }
        internal static void SeviyeGoster(Oturum O, int a, int b) => O.Y.Ac(new RpPencere { kelebek = 8, sure = 2.3f, dokunKapat = true, kur = p => { float u = Math.Min(1.7f, Math.Max(.76f, O.Y.Boy / 414f)); return Dugum.Sutun(Dugum.Yaz("RP SEVİYESİ", 16 * u, Tip.C7, "#ffc0e0").Lh(1).Ara(2.2f), Dugum.Satir(Dugum.Yaz(a.ToString(), 34 * u, Tip.C7, "#d8bfe0").Lh(1), Dugum.Sim("so_sol", 26, "#d8bfe0").Don(180), Dugum.Yaz(b.ToString(), 78 * u, Tip.C7, "#fff").Lh(1).YGolge("0 0 20px #ff5fb0").Canlandir(Canli.Buyu, .5f)).Diz(Hiza.Orta).Bosluk(14), O.Istemci.Rp.Bekleyen > 0 ? Dugum.Yaz("Yeni ödüllerin var", 15 * u, Tip.C6, "#9dffc8").Lh(1.2f) : null).Diz(Hiza.Orta).Bosluk(8); } });
        void SeviyePenceresi(int a, int b) => SeviyeGoster(O, a, b);
        void SatinPenceresi()
        {
            Y.Ac(new RpPencere { dokunKapat = true, kur = p =>
            {
                float u = K; bool az = A.Cuzdan.Uc < R.Fiyat && !R.BelirsizSatin; if (az) return RpPencere.Kutu(u, "YETERSİZ UC", RpPencere.Yazi(u, $"RP için {Kit.Sayi(R.Fiyat)} UC gerekli, bakiyen {Kit.Sayi(A.Cuzdan.Uc)} UC."), Dugum.Satir(RpParca.Dugme("İPTAL", p.Kapat, u, true, 40, 16).Esne(), RpParca.Dugme("UC AL", () => { p.Kapat(); O.Sayfa("uc"); }, u, false, 40, 16).Esne()).Bosluk(10));
                return RpPencere.Kutu(u, $"SEZON {Iki(R.SezonNo)} · {Kit.Buyuk(R.SezonAdi)}", RpPencere.Yazi(u, $"{Kit.Sayi(R.Fiyat)} UC karşılığında {R.SezonAdi} RP sezonunu açmak istiyor musunuz?"), Dugum.Satir(Dugum.Yaz("Bakiye:", 14 * u, Tip.C6, "#ffd0e8").Lh(1).Tek(), Oge.Uc(A.Cuzdan.Uc, 15 * u)).Ortala().Bosluk(8),
                    Dugum.Satir(RpParca.Dugme("İptal", p.Kapat, u, true, 40, 16).Esne(), RpParca.Dugme(p.Mesgul ? "Açılıyor…" : "Satın Al", () => p.Is(async () => { await R.PremiumAc(); p.Kapat(); Acildi2(); }, s => { p.Kapat(); Y.Uyari(R.BelirsizSatin ? "Satın alma tamamlanamadı. Yeniden denersen ikinci kez UC çekilmez." : s); }), u, false, 40, 16).Esne().Etkin(!p.Mesgul).Ad("satinal")).Bosluk(10));
            } });
        }
        void Acildi2()
        {
            Y.Cihaz.Titret(40); Y.Ac(new RpPencere { kelebek = 22, kur = p => { float u = K; int n = BekleyenOdul(); return Dugum.Sutun(Dugum.Satir(Dugum.Yaz("RP", 50 * u, Tip.C7, "#ff8cc6").Italik().Lh(1)).Ortala().En(96 * u).Boy(104 * u).Zemin("linear-gradient(150deg,#fff0f8,#ffa9d6 32%,#d8468f 68%,#ffd9c8)").Cokgen(RpParca.Altigen).Ekle(new Dugum().Yer(5 * u, 5 * u, 5 * u, 5 * u).Zemin("linear-gradient(#5a1a5c,#2c0c3a)").Cokgen(RpParca.Altigen), Dugum.Satir(Dugum.Yaz("RP", 50 * u, Tip.C7, "#ff8cc6").Italik().Lh(1)).Ortala().Dolu()).Canlandir(Canli.Buyu, .6f),
                Dugum.Yaz("RP AÇILDI", 42 * u, Tip.C7, "#fff").Lh(1).Ara(1).YGolge("0 0 18px rgba(255,95,176,.9),0 2px 0 #a82a74"), Dugum.Yaz($"{R.SezonAdi} · Sezon {Iki(R.SezonNo)}", 16 * u, Tip.C6, "#ffd0e8").Lh(1), Dugum.Satir(n > 0 ? RpParca.Dugme(n + " ÖDÜLÜ AL", () => { p.Kapat(); Al(() => R.OdullerinHepsiniAl()); }, u, false, 40, 16) : null, RpParca.Dugme("DEVAM", p.Kapat, u, true, 40, 16)).Bosluk(10)).Diz(Hiza.Orta).Bosluk(11 * u); } });
        }
        void BittiPenceresi()
        {
            var s = R.SezonSonu; Y.Ac(new RpPencere { kapaninca = () => Is(R.SezonSonuGordum, _ => { }), kur = p => { float u = K; int n = s.Oduller == null ? 0 : s.Oduller.Length; return RpPencere.Kutu(u, $"SEZON {Iki(s.No)} BİTTİ", RpPencere.Yazi(u, $"{s.Ad} sezonunu {s.Seviye}. seviyede bitirdin.{(n > 0 ? $" Almadığın {n} ödül hesabına eklendi." : "")}"), Dugum.Satir(RpParca.Dugme("TAMAM", p.Kapat, u, false, 40, 16).Esne())); } });
        }
    }
}
