using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Oyuncu bildirme kartı (web/bildir.js): bu maçtaki gerçek oyuncular; önce beni öldüren, sonra yakındakiler, son görülenler ve takım arkadaşlarım.</summary>
    public sealed class BildirEkrani : HudEkrani
    {
        sealed class Kisi { public MacKisi k; public double sira; public string yazi; public bool olduren; }
        static readonly (BildirimNedeni n, string ad)[] Nedenler = { (BildirimNedeni.Hile, "Hile"), (BildirimNedeni.Kufur, "Küfür / hakaret"), (BildirimNedeni.Isim, "Uygunsuz isim"), (BildirimNedeni.Diger, "Diğer"), (BildirimNedeni.Takim, "Takım arkadaşına zarar") };
        public override int Kat => -3; List<Kisi> L; int neden = -1; string not = "", mesaj; float bit; bool yol; string sec;
        /// <summary>İzleme ekranından gelen oyuncu seçili açılır.</summary>
        public int secili = -1;
        string Anahtar(string gid) => H.M.Baslangic.MacNo + ":" + gid;
        public override void Acildi()
        {
            var a = H.Istemci; if (a == null || H.M == null || !H.M.Acik || !a.Baglanti.Bagli) { Mesajla("Bildirmek için çevrim içi olmalısın", 2.4f); return; } Topla(); if (L.Count == 0) { Mesajla("Bu maçta senden başka gerçek oyuncu yok", 2.4f); return; } foreach (var q in L) if ((secili >= 0 ? q.k.No == secili : q.olduren) && !H.Bildirilen.Contains(Anahtar(q.k.Gid))) { sec = q.k.Gid; break; }
        }
        void Mesajla(string t, float sn) { mesaj = t; bit = H.Zaman + sn; Yenile(); }
        void Topla()
        {
            L = new List<Kisi>(); var M = H.M; var ben = H.GorusYeri; double ms = AgSaat.Ms; foreach (var k in M.Kisiler)
            {
                if (k == null || k.Bot || k.Gid.Length == 0 || k.No == M.Ben) continue; var q = new Kisi { k = k, sira = 4e9, yazi = "" }; var d = M.AnlikKisi(k.No); double yas = d != null && d.SonPaket > 0 ? ms - d.SonPaket : 1e9; if (k.Gid == M.SonOlduren) { q.sira = -1; q.yazi = "Seni öldürdü"; q.olduren = true; } else if (M.Uye(k.No) != null) { q.sira = 2e9; q.yazi = "Takım arkadaşın"; }
                else if (yas < 4000) { float x = d.Konum.x - ben.x, z = d.Konum.z - ben.z; q.sira = Mathf.Sqrt(x * x + z * z); q.yazi = Mathf.RoundToInt((float)q.sira) + " m uzakta"; } else if (yas < 1e8) { q.sira = 1e6 + yas; q.yazi = yas < 60000 ? "Az önce görüldü" : Math.Round(yas / 60000) + " dk önce görüldü"; } L.Add(q);
            }
            L.Sort((a, b) => { int c = a.sira.CompareTo(b.sira); return c != 0 ? c : Oge.Karsilastir(a.k.Ad, b.k.Ad); });
        }
        public override Dugum Ciz()
        {
            if (mesaj != null) return Yuzey(Dugum.Yaz(mesaj, 17, Tip.C6, "#f1f4f6").Tek().Ic(13, 22).Zemin("rgba(12,16,20,.97)").Kenar(1, "rgba(255,255,255,.16)").Yer(6 + H.Y.GU, default, default, new Olcu(0, 50)).Otele(-50, 0)); if (L == null) return Yuzey();
            float w = Math.Min(500, H.Y.En - 16 - H.Y.GS - H.Y.GR); var bas = Dugum.Satir(Dugum.Yaz("OYUNCU BİLDİR", 16, Tip.C7, "#fff").Tek().Ara(.5f).Lh(1), Dugum.Yaz("Bu maçta " + L.Count + " gerçek oyuncu", 13, Tip.C6, "#a7b0b8").Tek().Lh(1).Esne(), Dugum.Satir(Dugum.Sim("carpi", 15)).Ortala().En(46).Boy(38).Tikla(Kapat).Ad("blX")).Diz(Hiza.Orta).Bosluk(9).Boy(38).Kucul(0).Ic(0, 0, 0, 12).KenarA(1, "rgba(255,255,255,.12)");
            var li = Dugum.Sutun().Esne().EnAz(0).Kaydir("bl").KenarR(1, "rgba(255,255,255,.12)"); foreach (var q in L) { string g = q.k.Gid; bool gon = H.Bildirilen.Contains(Anahtar(g)), on = sec == g; var s = Dugum.Satir(Oge.Rozet(q.k.Kademe, 24, false), Dugum.Sutun(Dugum.Satir(Oge.Bayrak(q.k.Ulke, 9), Dugum.Yaz(q.k.Ad.Length > 0 ? q.k.Ad : "Oyuncu", 15, Tip.C6, "#fff").Tek().Lh(1.1f).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(5), Dugum.Yaz(gon ? "Bildirildi" : q.yazi.Length > 0 ? q.yazi : "ID " + g, 12.5f, Tip.C6, q.olduren ? "#ff9a8f" : "#a7b0b8").Tek().Lh(1.1f)).Bosluk(3).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(8).BoyAz(44).Kucul(0).Ic(3, 9).KenarS(3, on ? "#ffd36b" : "rgba(0,0,0,0)").Ad("bl:" + g); if (on) s.Zemin("rgba(255,205,70,.14)"); if (gon) s.saydam = .45f; else s.Tikla(() => { sec = g; Yenile(); }); li.Ekle(s); }
            var nd = new Dugum().Izgara(2).Bosluk(6); for (int i = 0; i < Nedenler.Length; i++) { int n = i; bool on = neden == i; var b = Dugum.Yaz(Nedenler[i].ad, 14, Tip.C6, on ? "#fff" : "#e9edf0").YOrta().Lh(1.05f).BoyAz(40).Ic(12, 6).Kose(4).Kenar(1, on ? "#ffd36b" : "rgba(255,255,255,.2)").Zemin(on ? "rgba(255,205,70,.2)" : "rgba(255,255,255,.05)").Tikla(() => { neden = n; Yenile(); }); if (i == 4) b.Kapla(2); nd.Ekle(b); }
            bool hazir = sec != null && neden >= 0 && !yol; var gb = Kit.AltinDugme(yol ? "GÖNDERİLİYOR…" : sec == null ? "OYUNCU SEÇ" : neden < 0 ? "NEDEN SEÇ" : "GÖNDER", Gonder, 42); if (!hazir) { gb.tikla = null; gb.saydam = .5f; }
            var f = Dugum.Sutun(nd, Kit.Alan("not", not, "Kısa not (isteğe bağlı)", v => not = v, Bildirme.NotUzunlugu).Boy(40), gb).Bosluk(7).Ic(8).Esne(1.12f).EnAz(0); return Yuzey(Dugum.Sutun(bas, Dugum.Satir(li, f).Diz(Hiza.Esnet).Esne().BoyAz(0)).En(w).Boy(Math.Min(286, H.Y.Boy - 12)).Zemin("rgba(12,16,20,.97)").Kenar(1, "rgba(255,255,255,.16)").Tikla(() => { }, true).Yer(6 + H.Y.GU, default, default, new Olcu(0, 50)).Otele(-50, 0));
        }
        void Gonder()
        {
            if (sec == null || neden < 0 || yol) return; string g = sec, a = Anahtar(g); yol = true; Yenile(); Is(async () => { try { await H.Istemci.Bildirme.Bildir(g, Nedenler[neden].n, not); H.Bildirilen.Add(a); Mesajla("Bildirimin yönetime iletildi", 1.8f); } catch (AgHata h) { if (h.Kod == "ayni") H.Bildirilen.Add(a); Mesajla(Hata(h), 2.8f); } finally { yol = false; } }, h => Mesajla(h, 2.8f));
        }
        public override void Kare(float dt) { if (H.MacBitti || mesaj != null && H.Zaman > bit) Kapat(); }
    }
}
