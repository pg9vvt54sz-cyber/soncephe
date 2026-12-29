using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Profil sayfasının küçük pencereleri (web/profil50.js PN): düzenleme, bayrak, seviye ve başarımlar, beğeni, görünürlük, bildirme, sergi, fotoğraf.</summary>
    public sealed partial class ProfilEkrani
    {
        const string Etk = "#9fc6e2", Alt_ = "#b9c2d4", Kutu_ = "rgba(255,255,255,.07)";
        static readonly (string yol, string ad)[] Fotolar = { ("img/avatar.jpg", "Komutan"), ("img/esya/foto_asker.webp", "Asker"), ("img/esya/foto_elif.webp", "Kobra"), ("img/esya/foto_ali.webp", "Ali"), ("img/esya/foto_askim.webp", "Esma"), ("img/ikon192.png", "Arma") };
        static readonly string[] RpAvatar = { "kelebek", "tac", "ayi", "kanat", "gul", "kalkan", "kralice", "tomurcuk", "inci" }, RpUnvan = { "kristal", "kelebek", "muhafiz", "kralice", "sezon1" };
        string ad = "", adDurum = "", q = "", bilNot = "", bilDurum = "", bekleyen; int adNo; bool bilOldu; BildirimNedeni? neden; byte[] foto;

        void Ac(string k, string deger = null)
        {
            if (pn == "sec") { kay = 0; if (S3 != null) S3.Sec('\0', 0); } pn = k; pnDeger = deger; kayma.Remove("psG"); if (k == "duzen") { ad = P.Ad; adDurum = "Yazdıkça kaydedilir."; } else if (k == "bayrak") q = ""; else if (k == "bildir") { bilNot = bilDurum = ""; neden = null; bilOldu = false; } Yenile();
        }
        void Kapa()
        {
            if (pn == "duzen" && !AdYaz(false)) { AdYaz(true); return; } if (pn == "sec") { kay = 0; if (S3 != null) S3.Sec('\0', 0); } pn = pn == "fotoGor" ? "" : pn; pn = ""; foto = null; Yenile();
        }
        /// <summary>Ad kutusundaki yazıyı kaydeder; sesli değilse bildirim çıkmaz.</summary>
        bool AdYaz(bool sesli)
        {
            string v = ad.Trim(); if (v.Length > 0) v = Profil.AdTemiz(v); if (v.Length < 2) { adDurum = "Ad en az 2 karakter olmalı"; if (sesli) { Y.Uyari(adDurum); Yenile(); } return false; }
            if (v != P.Ad) { P.Ad = v; O.Duyur(Konu.Hesap | Konu.Lobi); } adDurum = "Kaydedildi: " + P.Ad; if (sesli) Y.Uyari("Ad kaydedildi: " + P.Ad); return true;
        }
        async void AdDegisti(string s) { ad = s; int n = ++adNo; await A.Baglanti.Bekle(350); if (Acik && n == adNo && pn == "duzen") { AdYaz(false); Yenile(); } }

        // ---------------------------------------------------------------- parçalar
        Dugum Pencere(string baslik, float en, params Dugum[] ic) => Dugum.Sutun(Dugum.Sutun(Dugum.Satir(Dugum.Yaz(baslik, 17, Tip.C7, "#eef1f7").Lh(1).Ara(.5f).Tek().Esne(), Kit.Carpi(Kapa, 40).Ad("pkapat")).Diz(Hiza.Orta).Boy(40).Ic(0, 0, 0, 14).Kucul(0).KenarA(1, "rgba(255,255,255,.12)"), Dugum.Sutun(ic).Bosluk(9).Ic(10, 14, 12, 14).Kaydir("psG").Kucul(1).BoyAz(0))
            .En(Math.Min(en, Y.En - Y.GS - Y.GR - 24)).BoyCok(Y.Boy - Y.GU - Y.GA - 16).Zemin("linear-gradient(#242b3d,#171b27)").Kenar(1, "rgba(160,178,226,.45)").KenarU(3, "#86b9d6").Golge("0 12px 40px rgba(0,0,0,.55)").Tikla(() => { }, true)).Ortala().Dolu().Ic(Y.GU + 8, Y.GR + 12, Y.GA + 8, Y.GS + 12).Zemin("rgba(8,10,16,.5)").Tikla(Kapa, true);
        static Dugum Et(string s) => Dugum.Yaz(s, 14, Tip.C6, Etk).Lh(1.1f).Kucul(0); static Dugum H4(string s) => Dugum.Yaz(s, 14, Tip.C7, Etk).Lh(1.2f).Ara(.4f).Dis(4, 0, 0, 0).Kucul(0); static Dugum Not(string s) => Dugum.Yaz(s, 14, Tip.C6, Alt_).Lh(1.35f).Kucul(0);
        static Dugum Dg(string s, Action a, string k, string z = "linear-gradient(#ffd45e,#f0b02c)", string r = "#1b1503") => Dugum.Yaz(s, 15, Tip.C7, r).Lh(1).Ara(.4f).Tek().YOrta().Boy(42).Ic(13, 16).Kucul(0).Zemin(z).Tikla(a).Ad(k);
        Dugum Pencereler()
        {
            switch (pn)
            {
                case "duzen": return Duzen(); case "bayrak": return BayrakP(); case "seviye": return Seviye(); case "gorunur": return Gorunur(); case "bildir": return BildirP(); case "incele": return Incele(); case "arac": return Sergi(); case "yonet": return Pencere("YÖNETİM", 760, yonet.Ciz());
                case "begeni": return Pencere("BEĞENİ", 380, Dugum.Satir(Dugum.Sim("pf_beg", 46, "#eef1f7"), Dugum.Yaz(ben != null ? Kisa(ben.Begeni) : "–", 36, Tip.C7).Lh(1)).Ortala().Bosluk(10), Not("Diğer oyuncular profiline girip seni beğenir. Bir oyuncu seni günde bir kez beğenebilir."));
            }
            return null;
        }

        // ---------------------------------------------------------------- düzenleme
        Dugum Duzen()
        {
            var L = new List<Dugum> { Et("Oyuncu adı"), Dugum.Satir(Kit.Alan("pfAd", ad, "", AdDegisti, 16, GirisTuru.Yazi, _ => AdBitir()).Boy(42).Esne().Zemin("#0f131d").Kenar(1, "rgba(160,178,226,.4)").Kose(0), Dg("KAYDET", AdBitir, "pfKay")).Bosluk(8).Kucul(0), Dugum.Yaz(adDurum, 13, Tip.C6, Alt_).Lh(1.3f) };
            string ul = A.Hesap.Bilgi.Ulke, ulA = Oge.UlkeAdi(ul); L.Add(Et("Bayrak")); L.Add(Dugum.Satir(Oge.Bayrak(ul, 26), Dugum.Yaz(ulA.Length > 0 ? ulA : "Seçilmedi", 15, Tip.C6, "#dfe5f2").Lh(1.2f).Esne(), Dg("BAYRAĞI DEĞİŞTİR", () => { if (AdYaz(true)) Ac("bayrak"); }, "by1")).Diz(Hiza.Orta).Bosluk(10).Kucul(0));
            L.Add(Et("Fotoğraf")); string sf = P.Metin("foto"); if (sf.Length == 0) sf = Fotolar[0].yol; var F = Dugum.Satir().Sar().Bosluk(8).Kucul(0); void Fo(string yol) { bool on = sf == yol; F.Ekle(Dugum.Res(yol == "img/ikon192.png" ? "yerel:amblem" : Oge.Foto(yol)).ResimYer(.5f, .15f).Kare(50).Kucul(0).Kenar(2, on ? "#ffc94d" : "rgba(255,255,255,.25)").Tikla(() => { AdYaz(false); P.Yaz("foto", yol); O.Duyur(Konu.Hesap | Konu.Lobi); }).Ad("fo:" + yol)); }
            foreach (var f in Fotolar) Fo(f.yol); foreach (var a in RpAvatar) if (P.HakVar("v." + a)) Fo("img/rp/av_" + a + ".webp"); L.Add(F);
            L.Add(Et("Çerçeve")); L.Add(Dugum.Satir(Oge.Benim(A, 60), Dugum.Yaz(Kademe.CerceveAdi(P.Cerceve), 14, Tip.C6).Lh(1.2f).Esne(), Dg("ÇERÇEVE SEÇ", () => { if (!AdYaz(true)) return; Ac(""); O.Sayfa("rutbe"); var r = Y.Bul<RutbeEkrani>(); if (r != null) r.Sekme("cer"); }, "cg")).Diz(Hiza.Orta).Bosluk(16).Ic(4, 12).Kucul(0));
            Dugum Su(string s, bool on, string k, Action a) => Dugum.Yaz(s, 14, Tip.C6, "#fff").Lh(1).Tek().YOrta().Boy(44).Ic(15, 14).Kucul(0).Zemin("#1a2030").Kenar(2, on ? "#ff8fcf" : "rgba(160,178,226,.3)").Tikla(a).Ad(k); void Se(string alan, string v) { AdYaz(false); P.Yaz(alan, v); O.Duyur(Konu.Hesap); }
            var ar = Dugum.Satir().Sar().Bosluk(8).Kucul(0); string sa = ArkaGor; int an = 0; ar.Ekle(Su("Standart", sa.Length == 0, "ar:", () => Se("pa", ""))); foreach (var kv in RpArka) if (P.HakVar("g." + kv.Key)) { string k = kv.Key; an++; ar.Ekle(Dugum.Res("Arayuz/Rp/ar_" + k).En(132).Boy(66).Kucul(0).Kirp().Kenar(2, sa == k ? "#ff8fcf" : "rgba(160,178,226,.3)").Ekle(Dugum.Yaz(kv.Value, 12, Tip.C6, "#fff").Lh(1.1f).YOrta().Ic(3, 6).Mutlak(float.NaN, 0, 0, 0).Zemin("rgba(40,8,38,.62)")).Tikla(() => Se("pa", k)).Ad("ar:" + k)); } if (an > 0) { L.Add(Et("Profil arka planı")); L.Add(ar); }
            var un = Dugum.Satir().Sar().Bosluk(8).Kucul(0); string su = UnvanGor; int nn = 0; un.Ekle(Su("Yok", su.Length == 0, "un:", () => Se("un", ""))); foreach (var x in RpUnvan) if (P.HakVar("u." + x)) { string k = x; nn++; un.Ekle(Su(EsyaResim.UnvanAdi(k), su == k, "un:" + k, () => Se("un", k))); } if (nn > 0) { L.Add(Et("Ünvan")); L.Add(un); }
            Dugum Lk(string s, string sim, string k, Action a) => Dugum.Satir(Dugum.Sim(sim, 17, "#d9ad4e"), Dugum.Yaz(s, 14, Tip.C6).Lh(1.05f).Tek()).Ortala().Bosluk(7).Boy(42).Zemin(Kutu_).Tikla(() => { if (AdYaz(true)) a(); }).Ad(k);
            L.Add(new Dugum().Izgara(2).Bosluk(6).Ic(4, 0, 0, 0).Kucul(0).KenarU(1, "rgba(255,255,255,.1)").Ekle(Lk("Görünürlük", "pf_gor", "gorunur", () => Ac("gorunur")), Lk("Fotoğraf çek", "pf_kam", "kam", FotoAc))); return Pencere("PROFİLİ DÜZENLE", 560, L.ToArray());
        }
        void AdBitir() { if (AdYaz(true)) { pn = ""; Yenile(); } }

        // ---------------------------------------------------------------- bayrak
        List<(string kod, string ad)> ulkeler; static string Duz(string s) { var b = new System.Text.StringBuilder(); foreach (char c in Oge.Kucult(s)) b.Append(c == 'ı' ? 'i' : c == 'ş' ? 's' : c == 'ğ' ? 'g' : c == 'ü' || c == 'û' ? 'u' : c == 'ö' || c == 'ô' ? 'o' : c == 'ç' ? 'c' : c == 'â' || c == 'å' || c == 'ã' ? 'a' : c == 'é' ? 'e' : c == 'í' ? 'i' : c); return b.ToString(); }
        Dugum BayrakP()
        {
            if (ulkeler == null) ulkeler = Oge.Ulkeler(); string s = (A.Hesap.Bilgi.Ulke ?? "").ToLowerInvariant(), ar = Duz(q.Trim()); var M = new List<(string kod, string ad)>(); if (ar.Length == 0) { foreach (var x in ulkeler) if (x.kod == s) M.Add(x); foreach (var x in ulkeler) if (x.kod == "tr" && s != "tr") M.Add(x); foreach (var x in ulkeler) if (x.kod != s && x.kod != "tr") M.Add(x); } else foreach (var x in ulkeler) if (Duz(x.ad).Contains(ar) || x.kod == ar) M.Add(x);
            float en = Math.Min(760, Y.En - Y.GS - Y.GR - 24) - 30; int k = Math.Max(1, (int)((en + 6) / 174)); float h = Math.Max(120, Y.Boy - Y.GU - Y.GA - 16 - 40 - 42 - 36);
            Dugum U_(int i) { var x = M[i]; return Dugum.Satir(Oge.Bayrak(x.kod, 24), Dugum.Yaz(x.ad, 15, Tip.C6, x.kod == s ? "#ffe9b5" : "#eef1f7").Lh(1.1f).Satirlar(2).Esne()).Diz(Hiza.Orta).Bosluk(10).Ic(4, 10).Zemin(x.kod == s ? "rgba(255,212,94,.14)" : "rgba(255,255,255,.06)").Kenar(1, x.kod == s ? "#ffd45e" : "rgba(160,178,226,.18)").Saydam(bekleyen == x.kod ? .5f : 1).Tikla(() => BayrakSec(x.kod)).Ad("by:" + x.kod); }
            return Pencere("BAYRAK SEÇ", 760, Kit.Alan("ulke", q, "Ülke ara", v => { q = v; kayma.Remove("ul"); Yenile(); }, 24, GirisTuru.Yazi).Boy(42).Zemin("#0f131d").Kenar(1, "rgba(160,178,226,.4)").Kose(0).Kucul(0), M.Count == 0 ? Not("Bu adda ülke yok.") : Dugum.Liste(M.Count, k, 44, 6, U_).Boy(h).Kaydir("ul").Kucul(0));
        }
        void BayrakSec(string kod) { if (bekleyen != null) return; if (kod == (A.Hesap.Bilgi.Ulke ?? "").ToLowerInvariant()) { Kapa(); return; } bekleyen = kod; Is(async () => { try { await A.Istatistik.BayrakSec(kod); pn = ""; Y.Uyari("Bayrağın değişti: " + Oge.UlkeAdi(kod)); O.Duyur(Konu.Hesap | Konu.Lobi); } finally { bekleyen = null; } }); }

        // ---------------------------------------------------------------- seviye ve başarımlar
        static int XpGer(int l) => 400 + (l - 1) * 150;
        Dugum Cub(float o) => Kit.Cubuk(o, 6, "#e0a02a", "rgba(255,255,255,.12)", 0);
        Dugum Seviye()
        {
            int lv = Sv, xg = XpGer(lv), xp = Math.Min(xg, baska != null ? baska.Xp : P.Xp); bool giz = baska != null && baska.Gizli; double kill = baska != null ? baska.Oldurme : P.Oldurme, win = baska != null ? baska.Galibiyet : P.Galibiyet, dmg = baska != null ? baska.Hasar : P.Hasar, sure = baska != null ? baska.SureSn : P.SureSn, mac = baska != null ? baska.Mac : P.Mac, best = baska != null ? baska.EnIyi : P.EnIyi;
            var L = new List<Dugum> { Dugum.Satir(Dugum.Sim("pf_alev", 44), Dugum.Sutun(Dugum.Yaz($"{Kit.Sayi(xp)} / {Kit.Sayi(xg)} deneyim", 15, Tip.C7).Lh(1.3f), Cub(xp / (float)xg), Dugum.Yaz(lv >= 100 ? "En yüksek seviye" : $"{lv + 1}. seviyeye {Kit.Sayi(xg - xp)} deneyim", 13, Tip.C6, Alt_).Lh(1.3f)).Bosluk(4).Esne()).Diz(Hiza.Orta).Bosluk(12).Kucul(0), H4("BAŞARIMLAR") };
            if (giz) L.Add(Not("Bu oyuncu istatistiklerini gizledi.")); else
            {
                Dugum B(string sim, string ad, double v, int[] H, string br)
                {
                    int k = 0; foreach (int h in H) if (v >= h) k++; int son = H[Math.Min(k, H.Length - 1)]; var yl = Dugum.Satir().Ortala().Mutlak(float.NaN, -4, -2, -4); for (int i = 0; i < k; i++) yl.Ekle(Dugum.Sim("yildiz", 9, "#ffd66a"));
                    return Dugum.Satir(new Dugum().En(44).Boy(50).Kucul(0).Ekle(Dugum.Sim(k > 0 ? "pf_alti" : "pf_alti0", 50).Mutlak(0, float.NaN, float.NaN, -3), Dugum.Sim(sim, 22, k > 0 ? "#f3c9c4" : "#948078").Mutlak(14, float.NaN, float.NaN, 11), yl), Dugum.Sutun(Dugum.Yaz(ad, 15, Tip.C7).Lh(1.3f), Dugum.Yaz(Kit.Sayi(v) + " " + br + (k >= 4 ? " · tamamlandı" : " · sıradaki: " + Kit.Sayi(son)), 13, Tip.C6, Alt_).Lh(1.3f).Tek(), Cub((float)Math.Min(1, v / son))).Bosluk(3).Esne()).Diz(Hiza.Orta).Bosluk(10).Ic(6, 8).Zemin("rgba(255,255,255,.05)");
                }
                L.Add(new Dugum().Izgara(2).Bosluk(8).Kucul(0).Ekle(B("pi_kill", "Avcı", kill, new[] { 10, 50, 200, 1000 }, "leş"), B("pi_kupa", "Galip", win, new[] { 1, 5, 20, 100 }, "galibiyet"), B("pi_hasar", "Yıkıcı", dmg, new[] { 1000, 10000, 50000, 250000 }, "hasar"), B("pi_sure", "Kıdemli", Math.Floor(sure / 60), new[] { 60, 600, 3000, 12000 }, "dakika"), B("pi_gec", "Savaşçı", mac, new[] { 10, 50, 250, 1000 }, "maç"), B("pi_yil", "Rekortmen", best, new[] { 3, 7, 12, 20 }, "leş (tek maç)")));
                Dugum K(string ad, string v) => Dugum.Sutun(Dugum.Yaz(ad, 13, Tip.C6, Alt_).Lh(1.3f).Tek(), Dugum.Yaz(v, 19, Tip.C7).Lh(1).Tek()).Bosluk(3).Ic(8, 10).Zemin("rgba(255,255,255,.06)"); int? bg = baska != null ? bas?.Begeni : ben?.Begeni;
                L.Add(H4("TOPLAM")); L.Add(new Dugum().Izgara(3).Bosluk(6).Kucul(0).Ekle(K("Kazanma oranı", "%" + (mac > 0 ? Math.Round(win / mac * 100) : 0)), K("Etkisiz", Kit.Sayi(kill)), K("En çok leş (tek maç)", Kit.Sayi(best)), K("Toplam hasar", Kisa(dmg)), K("Oynama süresi", sure >= 3600 ? Math.Floor(sure / 3600) + " sa" : Math.Round(sure / 60) + " dk"), K("Beğeni", bg != null ? Kisa(bg.Value) : "–")));
            }
            return Pencere("SEVİYE " + lv, 560, L.ToArray());
        }

        // ---------------------------------------------------------------- görünürlük
        Dugum Gorunur()
        {
            if (ben == null) return Pencere("GÖRÜNÜRLÜK", 560, Not(Bagli ? "Yükleniyor…" : "Bu ayar sunucuya bağlıyken değiştirilir.")); string[] ad = { "Herkes", "Arkadaşlar", "Kimse" };
            Dugum Sk(string on, int s, Action<int> f) { var d = Dugum.Satir().Bosluk(4).Kucul(0); for (int i = 0; i < 3; i++) { int n = i; d.Ekle(Dugum.Yaz(ad[i], 15, Tip.C6, s == i ? "#fff" : "#c5cddd").Lh(1).Tek().YOrta().Boy(38).Ic(12, 0).Esne().Zemin(s == i ? "#4f79bd" : Kutu_).Tikla(() => f(n)).Ad(on + n)); } return d; }
            void Kay(int i, int v) => Is(async () => { await A.Istatistik.GorunurlukYaz(i, v); ben.IstatistikGorunurlugu = i; ben.VitrinGorunurlugu = v; Y.Uyari("Görünürlük kaydedildi"); });
            return Pencere("GÖRÜNÜRLÜK", 560, H4("İstatistiklerimi ve maç geçmişimi kim görsün?"), Sk("gi:", ben.IstatistikGorunurlugu, i => Kay(i, ben.VitrinGorunurlugu)), H4("Vitrinimi kim görsün?"), Sk("gv:", ben.VitrinGorunurlugu, i => Kay(ben.IstatistikGorunurlugu, i)), Not("Rütben, sıralaman, beğenin ve itibarın herkese görünür. Yönetim ekibi bildirimleri inceleyebilmek için hepsini görür."));
        }

        // ---------------------------------------------------------------- bildirme ve engelleme
        Dugum BildirP()
        {
            var N = Dugum.Satir().Sar().Bosluk(6).Kucul(0); foreach (var x in BildirimNedenleri.Hepsi) { var n = x.n; bool on = neden == n; N.Ekle(Dugum.Yaz(x.ad, 15, Tip.C6).Lh(1).Tek().YOrta().Boy(40).Ic(12, 14).Kucul(0).Zemin(on ? "#a8322a" : "rgba(255,255,255,.08)").Tikla(() => { neden = n; Yenile(); }).Ad("nd:" + n)); }
            return Pencere("BİLDİR VE ENGELLE", 560, N, Dugum.Satir(Kit.Alan("bilnot", bilNot, "Kısa not (isteğe bağlı)", s => bilNot = s, Bildirme.NotUzunlugu).Boy(42).Esne().Zemin("#0f131d").Kenar(1, "rgba(160,178,226,.4)").Kose(0), Dg("BİLDİR", () => Is(async () => { bilDurum = ""; await A.Bildirme.Bildir(baska.Gid, neden.Value, bilNot.Trim()); bilOldu = true; bilDurum = "Bildirimin yönetime iletildi."; Y.Uyari("Bildirimin yönetime iletildi"); }, h => bilDurum = h), "bilyolla").Etkin(neden != null && !Mesgul && !bilOldu)).Bosluk(8).Kucul(0),
                Not(bilDurum.Length > 0 ? bilDurum : "Yalnız aynı maçta oynadığın oyuncu bildirilebilir."), Dg("ENGELLE", () => Y.Onayla(baska.Ad + " engellensin mi? Arkadaşınsa listenden de çıkar.", "Engelle", async () => { await A.Sohbet.Engelle(baska.Gid); if (A.Arkadaslar.Arkadas(baska.Gid)) A.Arkadaslar.Cikar(baska.Gid); Y.Uyari("Engellendi"); Kapat(); }), "engelle", "#a8322a", "#fff"), Not("Engellenen oyuncu sana mesaj, davet ve istek gönderemez. Engeli Arkadaşlar sayfasından kaldırabilirsin."));
        }

        // ---------------------------------------------------------------- başkasının rafı ve araçları
        Dugum Incele()
        {
            Ayir(pnDeger ?? "", out var a, out var k); var e = k.Length > 0 ? Dolap.DesenBul(a, k) : null; bool bende = k.Length == 0 || e != null && D.Acik(e); float w = Math.Min(300, Y.En * .7f);
            return Pencere(Kit.Buyuk(AletAdi(a)), 380, Dugum.Satir(RafResim(pnDeger).En(w).Boy(w * .42f)).Ortala().Ic(8).Kucul(0).Zemin("linear-gradient(#ef5265,#c9293f)"), Dugum.Sutun(Dugum.Yaz(k.Length > 0 ? e != null ? e.Ad : "Desen" : "Standart", 14, Tip.C7, "#fff").Lh(1.35f).YOrta(), Not(bende ? "Bu görünüm sende de var." : "Bu görünüm sende yok.").YOrta()).Kucul(0),
                bende ? Dg("ENVANTERİMDE AÇ", () => { Kapat(); O.EnvanterAc(a == "Bicak" ? k.Length > 0 ? "o.Bicak." + k : "b." + BicakTuru : k.Length > 0 && e != null ? e.Hak : "s." + a); }, "ev") : null);
        }
        Dugum Sergi() => Pencere("SERGİDEKİ ARAÇLAR", 560, Dugum.Sutun(Dugum.Res("Arayuz/Esya/arac_" + pnDeger, Sigdir.Icer).En(200).Boy(80), Dugum.Yaz(EsyaResim.AracAdi(pnDeger), 13, Tip.C6).Lh(1.1f)).Diz(Hiza.Orta).Bosluk(4).Ic(6).Kucul(0).Zemin("rgba(255,255,255,.06)"));

        // ---------------------------------------------------------------- fotoğraf
        void FotoAc() { if (S3 == null || !S3.Hazir) { Y.Uyari("Garaj henüz açılıyor"); return; } pn = "foto"; Yenile(); }
        Dugum FotoCubugu() => Dugum.Satir(Dg("KAPAT", Kapa, "fkapat", "rgba(15,19,29,.85)", "#fff"), new Dugum().Kare(58).Kose(29).Kucul(0).Zemin("#fff").Kenar(1, "#222").Ekle(new Dugum().Mutlak(4, 4, 4, 4).Kose(25).Kenar(2, "#222")).Tikla(FotoCek).Ad("fcek"), Dugum.Yaz("Karakteri parmağınla çevir", 14, Tip.C6).Lh(1.15f).EnCok(130).YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Bosluk(14).Mutlak(float.NaN, 0, Y.GA + 8, 0).Dagit(Dagit.Orta);
        async void FotoCek() { foto = await S3.Foto(P.Ad, $"{Kademe.Ad(P.Kademe)} · Seviye {P.Seviye}"); if (!Acik) return; if (foto == null) { Y.Uyari("Fotoğraf çekilemedi"); return; } pn = "fotoGor"; Yenile(); }
        Dugum FotoPencere()
        {
            float h = Y.Boy * .58f; string dosya = "SonCephe_" + new string(Array.ConvertAll(P.Ad.ToCharArray(), c => char.IsLetterOrDigit(c) ? c : '_')) + ".jpg";
            return Pencere("FOTOĞRAF", 760, Dugum.Satir(new Dugum().En(h * Y.En / Y.Boy).Boy(h).Sahne(S3.FotoKimlik)).Ortala().Kucul(0), Dugum.Satir(Dg("PAYLAŞ", () => { if (!S3.Paylas(foto, dosya)) Y.Uyari("Bu cihazda paylaşma penceresi açılamadı"); }, "fpaylas").Esne(), Dg("YENİDEN ÇEK", () => { foto = null; pn = "foto"; Yenile(); }, "fyeni", "#3b465f", "#fff").Esne()).Bosluk(8).Kucul(0));
        }
    }

    /// <summary>Bildirme nedenleri ve yazıları (web/bildir.js NEDEN).</summary>
    public static class BildirimNedenleri
    {
        public static readonly (BildirimNedeni n, string kod, string ad)[] Hepsi = { (BildirimNedeni.Hile, "hile", "Hile"), (BildirimNedeni.Kufur, "kufur", "Küfür / hakaret"), (BildirimNedeni.Takim, "takim", "Takım arkadaşına zarar"), (BildirimNedeni.Isim, "isim", "Uygunsuz isim"), (BildirimNedeni.Diger, "diger", "Diğer") };
        public static string Ad(string kod) { foreach (var x in Hepsi) if (x.kod == kod) return x.ad; return kod; }
    }
}
