using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Ayarlar › Yönetim (web/bildir.js bakimKur, web/uc.js talepler): oyuncu arama, bildirimler, ban listesi, yetkililer, UC talepleri. Yetkili hesap yalnız bakar; işlemler yöneticidedir ve sunucuda denetlenir.</summary>
    public sealed class YonetimBolumu
    {
        readonly OyunEkrani e; readonly Oturum O; BildirimListesi D; UcBekleyen[] uc; string hata = "", ucHata = "", q = "", araDurum = "", ban = ""; HesapYonetimi hesap, banP; AgIstemci A => O.Istemci; ArayuzYonetici Y => e.Y; bool Yon => A.Hesap.Bilgi.Yonetici;
        public YonetimBolumu(OyunEkrani e) { this.e = e; O = (Oturum)e.Y.Baglam; Cek(); if (Yon) UcCek(); }
        async void Cek() { try { D = await A.Bildirme.Liste(); hata = ""; } catch (AgHata h) { hata = Ekran.Hata(h); } e.Yenile(); }
        async void UcCek() { try { uc = await A.Uc.BekleyenTalepler(); ucHata = ""; } catch (AgHata h) { ucHata = Ekran.Hata(h); } e.Yenile(); }
        /// <summary>Yeni bildirim ya da talep geldi. Ban formu açıkken yazı silinmesin diye liste yenilenmez.</summary>
        public void Yeni() { if (ban.Length == 0) Cek(); if (Yon) UcCek(); }
        async void Ara() { string v = q.Trim(); if (v.Length == 0) return; hesap = null; araDurum = "Aranıyor…"; e.Yenile(); try { var d = await A.Bildirme.HesapBul(v); araDurum = ""; hesap = new HesapYonetimi(e, d.Kisi.Gid, false, "", Yeni); } catch (AgHata h) { araDurum = Ekran.Hata(h); } e.Yenile(); }

        static string HaritaAd(string k) => string.IsNullOrEmpty(k) ? "" : HaritaBilgi.Al(k).Ad; static Dugum Alt(string s, string r = "#b9c1c8") => Dugum.Yaz(s, 13, Tip.C6, r).Lh(1.3f);
        public void Ciz(Dugum K)
        {
            K.Bosluk(10); if (Yon) { K.Ekle(Dugum.Satir(HesapYonetimi.Alan("yonQ", q, "Oyuncu ID'si ya da kullanıcı adı", s => q = s, 20, _ => Ara()).Esne(), HesapYonetimi.Dg("BUL", Ara, "yonBul", 'a').En(96).Kucul(0)).Bosluk(8).Kucul(0)); if (araDurum.Length > 0) K.Ekle(HesapYonetimi.Not(araDurum)); if (hesap != null) K.Ekle(hesap.Ciz()); }
            if (D == null) { K.Ekle(HesapYonetimi.Not(hata.Length > 0 ? hata : A.Baglanti.Bagli ? "Yükleniyor…" : "Bildirimler sunucuya bağlıyken açılır.")); return; }
            if (!D.Yonetici) K.Ekle(HesapYonetimi.Not("Yetkilisin: bildirimlere ve ban listesine bakabilir, maçları izleyebilirsin. Ban ve bildirim kapatma yöneticidedir.")); double simdi = A.Baglanti.SunucuSaati;
            K.Ekle(HesapYonetimi.H4("Bildirimler", D.Oyuncular.Length)); if (D.Oyuncular.Length == 0) K.Ekle(HesapYonetimi.Not("Açık bildirim yok.")); foreach (var x in D.Oyuncular) K.Ekle(Kart(x, simdi));
            Dugum S(params Dugum[] c) => Dugum.Satir(c).Diz(Hiza.Orta).Bosluk(12).Ic(7, 11).Kose(4).Kucul(0).Zemin("rgba(10,13,16,.62)"); Dugum Ad(string a, string b) => Dugum.Sutun(Dugum.Yaz(a, 15, Tip.C6).Lh(1.3f), Alt(b)).Esne();
            K.Ekle(HesapYonetimi.H4("Banlı hesaplar", D.Banlilar.Length)); if (D.Banlilar.Length == 0) K.Ekle(HesapYonetimi.Not("Banlı hesap yok."));
            foreach (var b in D.Banlilar) { string g = b.Gid, ad = b.Ad; double kal = b.Bitis - simdi; K.Ekle(S(Ad(ad, "ID " + g + (b.Banlayan.Length > 0 ? " · " + b.Banlayan + " banladı" : "")), Ad(b.Neden, "Bitiş: " + HesapYonetimi.Tarih(b.Bitis) + (kal > 0 ? $" ({(kal > 864e5 ? Math.Ceiling(kal / 864e5) + " gün" : Math.Max(1, Math.Ceiling(kal / 36e5)) + " saat")})" : "")).Esne(1.3f), D.Yonetici ? HesapYonetimi.Dg("BANI KALDIR", () => Y.Onayla(ad + " oyuncusunun banı kaldırılsın mı?", "Banı kaldır", async () => { await A.Bildirme.BanKaldir(g); Y.Uyari("Ban kaldırıldı"); Cek(); }), "ac:" + g).Kucul(0) : null)); }
            if (!D.Yonetici) return; K.Ekle(HesapYonetimi.H4("Yetkililer", D.Yetkililer.Length)); if (D.Yetkililer.Length == 0) K.Ekle(HesapYonetimi.Not("Yetkili yok. Yukarıdan oyuncuyu bulup YETKİ VER ile ekleyebilirsin. Yetkili yalnız bakar: banlayamaz, eşya gönderemez."));
            foreach (var y in D.Yetkililer) { string g = y.Gid, ad = y.Ad; K.Ekle(S(Ad(ad, "ID " + g + (y.Cevrimici ? " · çevrim içi" : " · çevrim dışı")), HesapYonetimi.Dg("YETKİYİ AL", () => Y.Onayla(ad + " oyuncusunun yetkisi alınsın mı?", "Yetkiyi al", async () => { await A.Bildirme.YetkiliYap(g, false); Y.Uyari("Yetki alındı"); Cek(); }), "al:" + g).Kucul(0))); }
            K.Ekle(new Dugum().Boy(1).Kucul(0).Zemin("rgba(255,255,255,.14)"), HesapYonetimi.H4("UC talepleri", uc != null ? uc.Length : 0)); if (uc == null) { K.Ekle(HesapYonetimi.Not(ucHata.Length > 0 ? ucHata : "Yükleniyor…")); return; } if (uc.Length == 0) K.Ekle(HesapYonetimi.Not("Bekleyen talep yok."));
            foreach (var t in uc)
            {
                var x = t; var P = t.Paket >= 0 && t.Paket < A.Uc.Paketler.Length ? A.Uc.Paketler[t.Paket] : null; int top = P != null ? P.Uc + P.Hediye : 0; string fi = P != null ? (P.Kurus / 100.0).ToString("0.00", Kit.Tr) + " ₺" : "", ad = P != null ? Kit.Sayi(top) + " UC" : (t.Paket + 1) + ". paket";
                K.Ekle(S(Ad(t.Ad, $"ID {t.Gid} · kod {t.No} · {HesapYonetimi.Tarih(t.Zaman)}"), Dugum.Sutun(Dugum.Yaz(P != null ? Kit.Sayi(P.Uc) + (P.Hediye > 0 ? "+" + Kit.Sayi(P.Hediye) : "") + " UC" : ad, 15, Tip.C6, "#ffd94a").Lh(1.2f).YSag(), Alt(fi).YSag()).Kucul(0),
                    HesapYonetimi.Dg("REDDET", () => Y.Onayla($"{x.Ad} oyuncusunun {ad} talebi reddedilsin mi?", "Reddet", async () => { uc = await A.Uc.Reddet(x.No); Y.Uyari("Talep reddedildi"); e.Yenile(); }), "rt:" + x.No).Kucul(0), HesapYonetimi.Dg("ONAYLA", () => Y.Onayla($"{x.Ad} (ID {x.Gid}) hesabına {ad} yüklensin mi?{(fi.Length > 0 ? " Tutar " + fi + "," : "")} kod {x.No}.", "Onayla", async () => { uc = await A.Uc.Onayla(x.No); Y.Uyari($"{x.Ad}: {ad} yüklendi"); e.Yenile(); }), "on:" + x.No, 'a').Kucul(0)));
            }
        }
        Dugum Kart(BildirilenOyuncu x, double simdi)
        {
            var k = x.Kisi; string g = k.Gid; bool lob = O.Lobide, banli = x.BanBitis > simdi; var ne = new List<(string k, int n)>(); if (x.Nedenler != null) foreach (var kv in x.Nedenler) ne.Add((kv.Key, kv.Value is double d ? (int)d : 1)); ne.Sort((a, b) => b.n - a.n); var et = Dugum.Satir().Sar().Bosluk(5);
            void Et(string s, string z, string r) => et.Ekle(Dugum.Yaz(s, 14, Tip.C6, r).Lh(1.3f).Tek().Ic(2, 8).Kose(3).Zemin(z)); foreach (var n in ne) Et(BildirimNedenleri.Ad(n.k) + (n.n > 1 ? " ×" + n.n : ""), "rgba(226,87,76,.26)", "#ffd2cd"); if (banli) Et("BANLI", "#a8322a", "#fff");
            var L = Dugum.Sutun().Bosluk(5).BoyCok(132).Kaydir("bl:" + g).Kucul(0); foreach (var b in x.Bildirimler) L.Ekle(Dugum.Sutun(Dugum.Yaz(14, Tip.C6, "#eef1f4", Dugum.P(BildirimNedenleri.Ad(b.Neden), "#fff"), Dugum.P(b.Not.Length > 0 ? $" “{b.Not}”" : "")).Lh(1.3f), Alt($"{b.BildirenAd} · {Oge.GunAy(b.Zaman)} {Oge.Saat(b.Zaman)} · {HaritaAd(b.Harita)}{(b.Ad != k.Ad ? " · o anki adı: " + b.Ad : "")}")).Kucul(0));
            var dg = Dugum.Satir().Bosluk(7); if (lob) dg.Ekle(HesapYonetimi.Dg("PROFİL", () => O.ProfilAc(g), "prof:" + g).Esne()); if (lob && k.Cevrimici == 2) dg.Ekle(HesapYonetimi.Dg("MAÇINI İZLE", () => O.MacIzle(g), "izle:" + g).Esne()); if (D.Yonetici && !banli) dg.Ekle(HesapYonetimi.Dg("BANLA", () => { if (ban == g) { ban = ""; banP = null; } else { ban = g; string s = ""; for (int i = 0; i < ne.Count && i < 2; i++) s += (i > 0 ? ", " : "") + BildirimNedenleri.Ad(ne[i].k); banP = new HesapYonetimi(e, g, true, s, () => { ban = ""; banP = null; Cek(); }); } e.Yenile(); }, "banla:" + g, 'k').Esne());
            if (D.Yonetici) dg.Ekle(HesapYonetimi.Dg("KAPAT", () => Y.Onayla($"{k.Ad} (ID {g}) hakkındaki {x.Acik} bildirim çözüldü sayılsın mı?", "Kapat", async () => { long en = 0; foreach (var b in x.Bildirimler) en = Math.Max(en, b.No); D = await A.Bildirme.Kapat(g, en); if (ban == g) { ban = ""; banP = null; } Y.Uyari("Bildirim kapatıldı"); e.Yenile(); }), "kapat:" + g, 'a').Esne());
            return Dugum.Sutun(Dugum.Satir(Oge.Avatar(46, null, g, k.Ad, k.Cerceve), Dugum.Sutun(Dugum.Satir(Oge.Bayrak(k.Ulke, 12), Dugum.Yaz(k.Ad, 17, Tip.C7).Lh(1.15f).Tek().Kucul(1), Oge.Rozet(k.Kademe, 22, false)).Diz(Hiza.Orta).Bosluk(6), Alt($"ID {g} · Seviye {k.Seviye}"), Alt(k.Cevrimici == 2 ? "Maçta" : k.Cevrimici > 0 ? "Çevrim içi · lobide" : "Çevrim dışı", k.Cevrimici == 2 ? "#ffd777" : k.Cevrimici > 0 ? "#8ee08f" : "#b9c1c8")).Bosluk(1).Esne(), Dugum.Sutun(Dugum.Yaz(x.Acik.ToString(), 24, Tip.C6).Lh(1), Dugum.Yaz("bildirim", 13, Tip.C6, "#ffb4ac").Lh(1.1f), x.Toplam > x.Acik ? Alt("toplam " + x.Toplam) : null).Diz(Hiza.Orta).Kucul(0)).Diz(Hiza.Orta).Bosluk(10), et, L, dg, ban == g && banP != null ? banP.Ciz() : null)
                .Bosluk(8).Ic(9, 11).Kose(4).Kucul(0).Zemin("rgba(10,13,16,.7)").KenarS(3, "#e2574c");
        }
    }
}
