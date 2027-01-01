using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Harita yükleme ekranı (web/index.html #load, game.js yukSahne ve yukTakim): haritanın görüntüsü, adı, takım kartları, ilerleme yazısı ve hata düğmeleri. Maç başlamadan açıldığı için MacHud'a bağlı değildir.
    /// </summary>
    public sealed class YuklemeEkrani : Ekran
    {
        public sealed class Kisi { public string gid = "", ad = "", ulke = "", cerceve = ""; public int kademe; }
        /// <summary>Boş: açılış görüntüsü.</summary>
        public string harita = ""; public readonly List<Kisi> takim = new List<Kisi>(); public Action yeniden, lobi, kayit; string yazi = ""; bool hata; float oran; Dugum cubuk;
        public override int Kat => 95; public override Canli Giris => Canli.Yok; public override void Geri() { if (hata && lobi != null) lobi(); }
        static float Kis(float a, float v, float b) => Mathf.Clamp(v, a, b);

        /// <summary>İlerleme (0-1): alttaki çubuk dolar. Yazı yalnız hata kaydı içindir, ekranda görünmez (kullanıcı kararı).</summary>
        public void Ilerle(string t, float o)
        {
            float y = o >= 0 ? Mathf.Clamp01(o) : oran; if (!hata && cubuk != null && y == oran) return; bool kur = hata || cubuk == null; hata = false; oran = y; yazi = ""; if (!Acik) return; if (kur) { Yenile(); return; } cubuk.EnKoy(Dolu());
        }
        /// <summary>Alt çubuk: ekranın iki yanından eşit boşluk, en altta.</summary>
        float Yan => Mathf.Max(Mathf.Max(Y.GS, Y.GR) + 14, Y.En * .05f); float Dolu() => Mathf.Max(CBoy, (Y.En - Yan * 2) * oran); const float CBoy = 6;
        public void Hata(string t) { hata = true; yazi = t; Yenile(); }
        public override Dugum Ciz()
        {
            cubuk = null; float W = Y.En, H = Y.Boy; bool ilk = harita.Length == 0; var h = ilk ? null : HaritaBilgi.Al(harita); var k = new Dugum().Zemin("#0b0d10").Ekle(ilk ? Dugum.Res("yerel:acilis").Dolu() : Dugum.Res(h.Yukleme, Sigdir.Doldur).ResimYer(.5f, .35f).Dolu());
            if (!ilk) // açılışta yalnız görsel ve alttaki çubuk (tasarım)
            {
                k.Ekle(new Dugum().Dolu().Zemin("linear-gradient(0deg,rgba(8,10,12,.82),rgba(8,10,12,0) 46%)"), new Dugum().Dolu().Zemin("linear-gradient(90deg,rgba(8,10,12,.72),rgba(8,10,12,.12) 52%,rgba(8,10,12,0))"));
                k.Ekle(Dugum.Sutun(Dugum.Yaz(h.Ad, Kis(34, H * .13f, 62), Tip.O7, "#fff").Lh(1).Ara(.8f).YGolge("0 3px 24px rgba(0,0,0,.6)"), Dugum.Yaz(h.Boy, 17, Tip.C6, "#e3e7ea").Lh(1.2f).Dis(8, 0, 0, 0)).EnCok(W * .56f).Mutlak(float.NaN, float.NaN, Mathf.Max(Y.GA + 24, H * .09f), Mathf.Max(Y.GS + 26, W * .05f)));
            }
            if (!ilk && takim.Count > 0) { var s = Dugum.Satir().Bosluk(12).Mutlak(float.NaN, Mathf.Max(Y.GR + 22, W * .04f), Mathf.Max(Y.GA + 22, H * .08f), float.NaN); for (int i = 0; i < takim.Count && i < 8; i++) { var u = takim[i]; s.Ekle(Dugum.Sutun(Dugum.Satir(Oge.Bayrak(u.ulke, 10), Dugum.Yaz(u.ad, 13, Tip.C6, "#fff").Tek().Lh(1.2f).EnAz(0).YGolge("0 1px 6px #000")).Diz(Hiza.Orta).Bosluk(3).EnCok(104), Dugum.Satir(Oge.Rozet(u.kademe, 20, false), Dugum.Yaz(Kademe.Ad(u.kademe), 11.5f, Tip.B5, "rgba(255,255,255,.88)").Tek().YGolge("0 1px 6px #000")).Diz(Hiza.Orta).Bosluk(3)).Diz(Hiza.Orta).Bosluk(1).En(104)); } k.Ekle(s); }
            if (!hata) k.Ekle(new Dugum().Ekle(cubuk = new Dugum().Mutlak(0, float.NaN, 0, 0).En(Dolu()).Kose(CBoy / 2).Zemin("#ffcf57")).Mutlak(float.NaN, Yan, Mathf.Max(Y.GA + 6, 12), Yan).Boy(CBoy).Kose(CBoy / 2).Zemin("rgba(255,255,255,.2)"));
            else k.Ekle(Dugum.Satir(Dugum.Yaz(yazi, 16, Tip.C6, "#fff").YOrta().Lh(1.35f).EnCok(Mathf.Min(560, W * .84f)).Ic(10, 18).Kose(4).Zemin("rgba(10,13,16,.82)")).Dagit(Dagit.Orta).Mutlak(Mathf.Max(Y.GU + 18, H * .12f), 0, float.NaN, 0));
            if (hata) { Dugum Dg(string t, bool altin, Action e) => Dugum.Yaz(t, 16, Tip.C7, altin ? "#15120a" : "#fff").Tek().YOrta().Ara(.64f).Lh(44 / 16f).EnAz(150).Kose(8).Kenar(1, altin ? "#e8b23a" : "rgba(255,255,255,.35)").Zemin(altin ? "#e8b23a" : "rgba(20,24,28,.8)").Tikla(e); k.Ekle(Dugum.Satir(yeniden != null ? Dg("TEKRAR DENE", true, yeniden).Ad("loadBtn") : null, lobi != null ? Dg("LOBİYE DÖN", false, lobi).Ad("loadLobi") : null, kayit != null ? Dg("KAYDI PAYLAŞ", false, kayit).Ad("loadKayit") : null).Bosluk(12).Dagit(Dagit.Orta).Mutlak(H * .46f, 0, float.NaN, 0)); } return k;
        }
    }

    /// <summary>Bağlantı koptu şeridi (#kopuk); 2,5 saniyeden uzun kopmada görünür.</summary>
    public sealed class KopukEkrani : HudEkrani
    {
        public override int Kat => 8; bool acik;
        public override Dugum Ciz() { acik = H.M != null && H.M.KopukGoster; if (!acik) return Yuzey(); return Yuzey(Dugum.Satir(Dugum.Satir(Kit.Halka(16, "#f2b632"), Dugum.Yaz("Bağlantı koptu, yeniden bağlanılıyor… Maçtaki yerin korunuyor.", 15, Tip.C6, "#fff").Lh(1.2f), Dugum.Yaz("LOBİ", 15, Tip.C6, "#fff").Tek().Lh(32 / 15f).Ic(0, 14).Kose(3).Kenar(1, "#59614f").Zemin("#2c322b").Tikla(() => { if (H.LobiyeDon != null) H.LobiyeDon(); }).Ad("kopLobi")).Diz(Hiza.Orta).Bosluk(10).Ic(7, 8, 7, 14).Kose(4).Kenar(1, "#6b5a2a").Zemin("rgba(14,17,15,.92)")).Dagit(Dagit.Orta).Mutlak(46 + H.Y.GU, 0, float.NaN, 0)); }
        public override void Kare(float dt) { if (dt > 0 && H.M != null && acik != H.M.KopukGoster) Yenile(); }
    }

    /// <summary>İzleme ekranı (web/izle121.js): solda Lobi, ortada izlenenin canı ve silahı, sağda oyuncu paneli. Önce takım arkadaşları, takım bitince bizi bitiren takım (Ag/Izleme).</summary>
    public sealed class IzleEkrani : HudEkrani
    {
        public override int Kat => -7; string imza = "x", kartGid, kartHata; OyuncuKarti kart; int kartNo, sonCan = -1, sonLes = -1; Dugum can, les; bool az;
        struct Durum { public int kisi, no, can, les, sayi; public string ad, gid, kim, silah, silahId; public bool yarali, dusman; } Durum d;
        static readonly string[] Kim = { "", "Sizi öldüren takım", "Onları öldüren takım", "Diğer takım" };

        bool Bul()
        {
            d = default; var c = H.Istemci; var m = H.M; if (m == null || c == null) return false; if (c.Izleme.Kisi < 0 && !c.Izleme.Sonraki()) return false; int i = c.Izleme.Kisi; if (i < 0) return false; d.kisi = i; d.sayi = c.Izleme.Adaylar().Count; var k = m.Kisi(i); d.ad = k != null ? k.Ad : H.KisiAdi(i); d.gid = k != null && !k.Bilgisayar ? k.Gid : ""; var a = m.AnlikKisi(i); d.silahId = a != null ? AgTablo.SilahAdi(a.Silah) : null; var sv = d.silahId != null ? Web.Silah.SilahVeri.Bul(d.silahId) : null; d.silah = sv != null ? sv.ad : "";
            var u = m.Uye(i); var z = m.Izlenen; if (z != null && z.Uyeler != null) { foreach (var q in z.Uyeler) if (q.Kisi == i) { d.can = q.Can; d.yarali = q.Yarali; d.les = q.Oldurme; d.no = q.TakimNo; } d.dusman = true; d.kim = Kim[Mathf.Clamp(z.Neden, 0, 3)]; }
            else if (u != null) { d.can = u.Can; d.yarali = u.Yarali; d.les = u.Oldurme; d.no = u.TakimNo; string s = m.Baslangic != null ? m.Baslangic.Izlenen : null; d.kim = string.IsNullOrEmpty(s) ? "Takım arkadaşın" : u.Gid == s ? "Arkadaşın" : "Arkadaşının takımı"; } if (a != null) { if (d.can <= 0) d.can = a.Can; d.yarali |= a.Yarali; } return true;
        }
        bool Var => H.Izle && !H.MacBitti && H.M != null; string Imza(bool v) => !Var ? "" : !v ? "ara" : d.kisi + "|" + d.no + "|" + d.kim + "|" + d.yarali + "|" + d.silahId + "|" + (d.sayi > 1) + "|" + Iliski() + "|" + (H.Bildirilebilir(d.kisi) ? 1 : 0);
        int Iliski() { if (d.gid.Length == 0) return 0; var A = H.Istemci.Arkadaslar; return H.Istemci.Hesap.Bilgi == null || d.gid == H.Istemci.Hesap.Bilgi.Gid || A.Arkadas(d.gid) ? 0 : A.IstekGitti(d.gid) ? 2 : 1; }

        public override Dugum Ciz()
        {
            can = les = null; sonCan = sonLes = -1; var y = Yuzey(); bool v = Var && Bul(); imza = Imza(v); if (!Var) return y; float En = H.Y.En; bool dar = En <= 760; float al = H.Y.GA;
            y.Ekle(Dugum.Satir(Dugum.Sim("cik", 22, "#ffcf57"), Dugum.Yaz("Lobi", dar ? 18 : 20, Tip.C7, "#fff").Tek().Lh(1)).Diz(Hiza.Orta).Bosluk(9).BoyAz(dar ? 40 : 44).Ic(0, dar ? 14 : 20, 0, dar ? 10 : 14).Kose(5).Kenar(1, "rgba(255,207,87,.55)").Zemin("linear-gradient(180deg,rgba(33,38,43,.92),rgba(14,17,20,.92))").Mutlak(float.NaN, float.NaN, 26 + al, Mathf.Max(16, H.Y.GS + 6)).Tikla(H.Lobi).Ad("izCik"));
            float w = dar ? 150 : Mathf.Min(230, En * .29f); const string G = "0 1px 3px #000"; Renk rk = d.no > 0 ? HaritaCizimi.TakimRengi(d.no) : (Renk)"#fff"; var o = Dugum.Sutun(Dugum.Yaz(v ? "İzleniyor: " + d.kim : "Takım aranıyor…", 13, Tip.C6, "#ffcf57").Tek().YOrta().Lh(16 / 13f).YGolge(G)).En(w).Mutlak(float.NaN, float.NaN, 12 + al, (En - w) / 2);
            Dugum No() => Dugum.Yaz(d.no > 0 ? Sayilar.Al(d.no) : "B", 14, Tip.C7, "#111").Tek().YOrta().Lh(18 / 14f).Kare(18).Kucul(0).Duz(rk);
            if (v)
            {
                o.Ekle(Dugum.Satir(No(), Dugum.Yaz(d.ad, 17, Tip.C7, "#fff").Tek().EnAz(0).YGolge(G), d.yarali ? Dugum.Yaz("YARALI", 12, Tip.C7, "#ff6a50").Tek().YGolge(G) : null).Ortala().Bosluk(6).Boy(22), new Dugum().Boy(8).Dis(2, 0, 4, 0).Kenar(1, "rgba(255,255,255,.3)").Zemin("rgba(10,13,16,.62)").Ekle(can = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#f1f3f4")), Dugum.Satir(d.silahId != null ? Dugum.Res(MacResim.Silah(d.silahId), Sigdir.Icer).En(66).Boy(22) : null, Dugum.Yaz(d.silah.Length > 0 ? d.silah : "Silahsız", 14, Tip.C6, "#fff").Tek().YGolge(G), les = Dugum.Yaz("", 14, Tip.C6, "rgba(255,255,255,.8)").Tek().YGolge(G)).Ortala().Bosluk(8).Boy(22)); az = false;
                float pw = dar ? 178 : Mathf.Min(236, En * .33f); int il = Iliski(); Dugum B(string sim, Action a) => Dugum.Satir(Dugum.Sim(sim, 22, "#eef1f3")).Ortala().En(40).Boy(40).Kucul(0).Zemin("rgba(255,255,255,.07)").Tikla(a); var ust = Dugum.Satir(Dugum.Satir(No(), Dugum.Yaz(d.ad, 17, Tip.C7, "#f1f4f6").Tek().Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(7).Ic(0, 9).Esne().EnAz(0), il == 0 ? null : Dugum.Satir(Dugum.Sim(il == 2 ? "bekle" : "ekle", 23, il == 2 ? "#9fe39a" : "#17130a")).Ortala().En(44).Kucul(0).Zemin(il == 2 ? "rgba(255,255,255,.12)" : "#ffcf57").Tikla(il == 2 ? (Action)null : Ekle_).Ad("izEkle")).Boy(38);
                var alt = Dugum.Satir(H.Bildirilebilir(d.kisi) ? B("bil", Bildir).Ad("izBil") : null, d.gid.Length > 0 ? B("kart", Kart).Ad("izKart") : null, Dugum.Satir(Dugum.Sim("degistir", 22, "#ffcf57"), Dugum.Yaz("Değiştir", 15, Tip.C7, "#ffcf57").Tek()).Ortala().Bosluk(4).Esne().Boy(40).Zemin("rgba(255,207,87,.16)").Saydam(d.sayi > 1 ? 1 : .4f).Tikla(d.sayi > 1 ? (Action)Degis : null).Ad("izDegis")).Bosluk(1).KenarU(1, "rgba(255,255,255,.1)");
                var s = Dugum.Sutun(Dugum.Sutun(ust, alt, Dugum.Yaz(d.gid.Length > 0 ? "ID " + d.gid : "Yapay oyuncu", 12, Tip.C6, "#b7bec4").Tek().Lh(14 / 12f).Ara(.36f).Ic(3, 9, 4, 9)).Kose(4).KenarU(2, "#ffcf57").Zemin("linear-gradient(180deg,rgba(30,35,40,.9),rgba(12,15,18,.92))").Kirp()).En(pw).Mutlak(float.NaN, Mathf.Max(14, H.Y.GR + 6), 14 + al, float.NaN); y.Ekle(s);
                if (kartGid != null) y.Ekle(KisiKarti.Ciz(kart, kartHata).Mutlak(float.NaN, Mathf.Max(14, H.Y.GR + 6) + (H.Y.Boy < 420 ? 0 : 0), 14 + al + 106, float.NaN).Tikla(() => { kartGid = null; Yenile(); }));
            }
            y.Ekle(o); return y;
        }
        void Ekle_() { if (d.gid.Length > 0 && H.Istemci.Arkadaslar.IstekYolla(d.gid, d.ad)) { H.Y.Uyari("Arkadaşlık isteği gönderildi"); Yenile(); } }
        void Degis() { kartGid = null; H.Istemci.Izleme.Sonraki(); Yenile(); } void Bildir() => H.Pencere(new BildirEkrani { secili = d.kisi });
        async void Kart() { if (kartGid == d.gid) { kartGid = null; Yenile(); return; } string g = kartGid = d.gid; kart = null; kartHata = null; int n = ++kartNo; Yenile(); try { var k = await H.Istemci.Istatistik.Kart(g); if (n == kartNo) kart = k; } catch (AgHata) { if (n == kartNo) kartHata = "Kart açılamadı"; } if (n == kartNo && Acik) Yenile(); }
        public override void Kare(float dt)
        {
            if (!Var) { if (imza.Length > 0) Yenile(); return; } if (dt > 0) { bool v = Bul(); if (kartGid != null && kartGid != d.gid) kartGid = null; if (Imza(v) != imza) { Yenile(); return; } } if (can == null) return; if (d.can != sonCan) { sonCan = d.can; float o = Mathf.Clamp01(d.can / 100f); can.EnKoy((dar_() - 2) * o); can.BoyaKoy(d.can < 30 || d.yarali ? "#ff4a30" : "#f1f3f4"); } if (d.les != sonLes) { sonLes = d.les; les.YaziKoy(d.les + " leş"); }
        }
        float dar_() => H.Y.En <= 760 ? 150 : Mathf.Min(230, H.Y.En * .29f);
    }

    /// <summary>Zafer töreninin yazısı ve sinema çerçevesi (zafer55.js #zf55); tören bitince sağ üstte LOBİYE DÖN ve ortada sonuç başlığı (sonuc57.js dugme, #sn57D).</summary>
    public sealed class ZaferEkrani : HudEkrani
    {
        public override int Kat => 11; public bool toren; public override void Geri() => H.Lobi(); float t; Dugum ust, alt;
        public override Dugum Ciz()
        {
            var y = Yuzey(); float He = H.Y.Boy, W = H.Y.En, c = He * .09f; ust = alt = null; if (H.Sonuc == null) return y; bool dar = W <= 760; var s = H.Sonuc;
            if (toren) y.Ekle(ust = new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(c * P()).Zemin("#0b0908"), alt = new Dugum().Mutlak(He - c * P(), 0, float.NaN, 0).Boy(c).Zemin("#0b0908"), Dugum.Sutun(Dugum.Yaz("ZAFER", Mathf.Clamp(He * .074f, 26, 54), Tip.O7, "#fff").Tek().Lh(1).Ara(3).YGolge("0 2px 12px rgba(0,0,0,.8)"), Dugum.Yaz(H.TakimAdlari(), Mathf.Clamp(He * .034f, 13, 20), Tip.C6, "#f1e6c8").Lh(1.2f).YGolge("0 1px 6px #000").Dis(4, 0, 0, 0)).EnCok(W * .7f).Mutlak(float.NaN, float.NaN, c + 14, Mathf.Max(26, H.Y.GS)).Canlandir(Canli.SolukBelir, .8f));
            else { var d = Dugum.Satir(Dugum.Yaz(H.SonucBasligi(), dar ? 18 : 21, Tip.C7, s.Kazandi ? "#ffd36b" : "#fff").Tek().Ara(1).Lh(1.2f), Dugum.Yaz(s.Arena ? Skor(s) : "#" + s.Yer, 23, Tip.O7, "#ffd36b").Tek().Lh(1)).Diz(Hiza.Orta).Bosluk(12).Ic(6, dar ? 26 : 44, 7, dar ? 12 : 44).Zemin(dar ? "linear-gradient(90deg,rgba(9,11,13,.8) 70%,rgba(9,11,13,0))" : "linear-gradient(90deg,rgba(9,11,13,0),rgba(9,11,13,.8) 18%,rgba(9,11,13,.8) 82%,rgba(9,11,13,0))"); y.Ekle(dar ? d.Mutlak(14 + H.Y.GU, float.NaN, float.NaN, 6 + H.Y.GS) : Dugum.Satir(d).Dagit(Dagit.Orta).Mutlak(14 + H.Y.GU, 0, float.NaN, 0)); }
            return y.Ekle(Dugum.Satir(Dugum.Sim("cik", 21, "#1b1305"), Dugum.Yaz("LOBİYE DÖN", 19, Tip.C7, "#1b1305").Tek().Ara(.95f).Lh(1)).Diz(Hiza.Orta).Bosluk(8).BoyAz(46).Ic(0, 18, 0, 14).Kose(6).Kenar(1, "#ffe39b").Zemin(Tema.AltinZemin).Golge("0 4px 18px rgba(0,0,0,.5)").Mutlak(10 + H.Y.GU, Mathf.Max(14, H.Y.GR + 6), float.NaN, float.NaN).Tikla(H.Lobi).Ad("sn57B"));
        }
        internal static string Skor(MacSonucu s) => s.Skor.Length > 1 ? s.Skor[0] + " – " + s.Skor[1] : "";
        float P() { float k = Mathf.Clamp01(t / .7f); return 1 - (1 - k) * (1 - k) * (1 - k); }
        public override void Kare(float dt) { if (dt <= 0 || ust == null || t > .7f) return; t += dt; float c = H.Y.Boy * .09f * P(); ust.YerKoy(0, c - H.Y.Boy * .09f); alt.YerKoy(0, H.Y.Boy - c); }
    }

    /// <summary>Maç sonu sayfası (web/sonuc57.js): solda sıra, sayılar, RP ve rütbe; sağda en çok dört oyuncu kartı ve üstlerinde 3B karakterler (Sahne "sonuc:gid"); altta LOBİ. Sayıların hepsi sunucudan gelir.</summary>
    public sealed class SonucEkrani : HudEkrani
    {
        public override int Kat => 12; public override bool Kaplar => true; public override Canli Giris => Canli.SolukBelir; bool tablo, kutlandi; float t; public override void Geri() { if (tablo) { tablo = false; Yenile(); } else Lobi_(); } void Lobi_() { if (H.LobiyeDon != null) H.LobiyeDon(); }
        sealed class K { public int no, kills = -1, kademe; public double hasar = -1; public string ad = "", gid = ""; public bool ben, sahada; }
        static float C(float a, float v, float b) => Mathf.Clamp(v, a, b);

        List<K> Kisiler(MacSonucu s)
        {
            var c = H.Istemci; var m = H.M; var L = new List<K>(); string bg = c != null && c.Hesap.Bilgi != null ? c.Hesap.Bilgi.Gid : ""; L.Add(new K { ben = true, no = H.BenimNo, gid = bg, ad = c != null ? c.Profil.Ad : H.KisiAdi(m.Ben), kills = s.Oldurme, hasar = s.Hasar, kademe = s.KademeSonra > 0 || c == null ? s.KademeSonra : c.Profil.Kademe }); var D_ = new List<K>();
            foreach (var u in m.Uyeler) { if (u.No == m.Ben || string.IsNullOrEmpty(u.Gid)) continue; var k = new K { no = u.TakimNo, gid = u.Gid, ad = u.Ad, kills = u.DurumVar ? u.Oldurme : -1, kademe = u.Kademe, sahada = u.Sag && !s.Kazandi && !s.Arena }; foreach (var q in H.TakimSonuclari) if (q.Gid == u.Gid) { k.kills = q.Oldurme; k.hasar = q.Hasar; if (q.Kademe > 0) k.kademe = q.Kademe; k.sahada = q.Sag && !q.Ayrildi && q.YasamaSn < 0; } D_.Add(k); }
            if (s.Arena) { D_.Sort((a, b) => b.kills - a.kills); if (D_.Count > 3) D_.RemoveRange(3, D_.Count - 3); } L.AddRange(D_); L.Sort((a, b) => a.no - b.no); if (L.Count > 4) L.RemoveRange(4, L.Count - 4); return L;
        }
        public override Dugum Ciz()
        {
            var s = H.Sonuc; if (s == null) return new Dugum(); float W = H.Y.En, He = H.Y.Boy; bool kaz = s.Kazandi, ber = s.Arena && s.Berabere; string kr = kaz || ber ? "#ffce5c" : "#c9d3dc", g2 = kaz ? "#3a2a12" : ber ? "#2f2b1e" : "#26303a", isik = kaz ? "217,164,65" : ber ? "201,178,106" : "143,163,181"; float vh = He / 100, vw = W / 100;
            var kok = new Dugum().Zemin("linear-gradient(#0a0d10 0%,#14171a 34%," + g2 + " 60%,#0e0d0b 78%,#070707)"); kok.Ekle(new Dugum().Dolu().Cizim((d, a, px) => Arka(d, a, px, kaz ? "#1b1712" : "#171b20", kaz ? "#0e0d0b" : "#0c0e11", isik)), new Dugum().Mutlak(He * .7f, 0, 0, 0).Zemin("linear-gradient(rgba(5,5,5,0),rgba(5,5,5,.86) 72%)"));
            bool uzun = !kaz && !s.Arena; float h2 = s.Arena ? C(20, 7 * vh, 38) : uzun ? C(17, 2.55f * vw, 30) : C(23, 8.6f * vh, 46); var u = Dugum.Sutun(Dugum.Yaz(H.SonucBasligi(), h2, Tip.O7, kaz ? "#ffce5c" : kr).Lh(uzun ? 1.12f : 1).Ara(h2 * .03f)); float p = C(13, 3.5f * vh, 17);
            if (s.Arena) { u.Ekle(Dugum.Yaz(ZaferEkrani.Skor(s), C(30, 10.5f * vh, 56), Tip.O7, "#fff").Tek().Lh(1).Dis(4, 0), Dugum.Yaz((s.OzelOda ? "Özel oda · " : "") + (s.Harita == "ambar" ? "Ambar" : "Kum Kale") + " · " + ArenaEkrani.Takim[Mathf.Clamp(H.M.Baslangic.Takim, 0, 1)].ad + " · gerçek oyuncu " + s.Gercek + ", bot " + s.Bot, p, Tip.C6, "#c3c6c6").Lh(1.22f), Kutular(vh, (Sayilar.Al(s.Oldurme), "Etkisiz hale getirme"), (Sayilar.Al(s.Olum), "Ölüm"), (Kit.Sayi(s.Hasar), "Hasar")).Dis(7, 0, 0, 0)); }
            else
            {
                if (kaz) u.Ekle(Dugum.Yaz("SON CEPHE SENİN", C(13, 3.9f * vh, 20), Tip.C6, "#efe3c4").Tek().Lh(1.1f).Ara(C(13, 3.9f * vh, 20) * .2f).Dis(2, 0, 0, 0)); u.Ekle(Dugum.Satir(Dugum.Yaz("#" + s.Yer, C(34, 12.4f * vh, 66), Tip.O7, "#fff").Tek().Lh(1).Kucul(0), Dugum.Yaz((s.TakimSayisi > 0 ? s.TakimSayisi : 52) + (s.TakimBoyu == 1 ? " oyuncu" : " takım") + " arasında\ngerçek " + s.Gercek + ", bot " + s.Bot, p, Tip.C6, "#c3c6c6").Lh(1.22f).EnAz(0)).Diz(Hiza.Orta).Bosluk(11).Dis(C(3, 1.4f * vh, 10), 0, C(5, 2 * vh, 13), 0));
                u.Ekle(Kutular(vh, (Sayilar.Al(s.Oldurme), "Etkisiz"), (Kit.Sayi(s.Hasar), "Hasar"), (Sayilar.Sure(s.YasamaSn), "Hayatta kalma"), ("+" + s.Xp, "XP")));
            }
            if (s.RpDokumu.Length > 0) { var r = Dugum.Sutun(Dugum.Yaz("RP görevi bitti", 12, Tip.C7, "#ff9bd0").Tek().Ara(.7f)).Bosluk(3).Dis(6, 0, 0, 0); for (int i = 0; i < s.RpDokumu.Length && i < 3; i++) r.Ekle(Dugum.Yaz(13, Tip.C6, "#ffd8ec", Dugum.P(s.RpDokumu[i].ad + " ", "#ffd8ec", 13), Dugum.P("+" + s.RpDokumu[i].rp, "#fff", 13)).Lh(1.15f)); if (s.RpDokumu.Length > 3) r.Ekle(Dugum.Yaz("ve " + (s.RpDokumu.Length - 3) + " görev daha", 13, Tip.C6, "#ffd8ec")); u.Ekle(r); }
            if (s.Arena) u.Ekle(Dugum.Yaz("SKOR TABLOSU", 16, Tip.C7, "#fff").Tek().YOrta().Ara(.96f).Lh(42 / 16f).Kose(4).Kenar(1, "rgba(255,255,255,.28)").Zemin("rgba(255,255,255,.08)").Dis(C(6, 2 * vh, 12), 0, 0, 0).Tikla(() => { tablo = true; H.M.ArenaTablosuIste(); Yenile(); }).Ad("m57Tb"));
            const string pz = "linear-gradient(100deg,rgba(15,17,19,.94),rgba(15,17,19,.66))"; var sol = Dugum.Sutun(u.Ic(C(8, 2.6f * vh, 18), 14, C(8, 2.4f * vh, 16), 14).KenarS(3, kr).Zemin(pz), Rutbe(s, vh, kr, pz)).Dagit(Dagit.Orta).Bosluk(C(6, 2 * vh, 14)).En(C(208, 31 * vw, 340)).Kucul(0);
            var L = Kisiler(s); var kk = Dugum.Satir().Dagit(Dagit.Orta).Bosluk(C(6, 1.1f * vw, 14)); foreach (var k in L) kk.Ekle(Kart(k, vh, vw, L.Count)); float lb = C(20, 6 * vh, 28), lh = C(44, 12.4f * vh, 58);
            var sag = Dugum.Sutun(kk.Esne().BoyAz(0), Dugum.Satir(Dugum.Yaz("LOBİ", lb, Tip.O7, "#1b1305").Tek().YOrta().Ara(lb * .14f).Lh(lh / lb).En(Mathf.Min(360, W * .6f)).Kose(4).Kenar(1, "#ffe39b").Zemin(Tema.AltinZemin).Golge("0 6px 22px rgba(0,0,0,.5)").Tikla(Lobi_).Ad("lobbyBtn")).Dagit(Dagit.Orta)).Esne().EnAz(0).Bosluk(C(6, 1.9f * vh, 12));
            kok.Ekle(Dugum.Satir(sol, sag).Bosluk(1.6f * vw).Ic(10 + H.Y.GU, Mathf.Max(14, H.Y.GR + 4), Mathf.Max(10, H.Y.GA * .6f), Mathf.Max(16, H.Y.GS + 4)).Dolu()); if (tablo) kok.Ekle(Tablo(s)); return kok;
        }
        Dugum Kutular(float vh, params (string v, string a)[] L) { float f = C(12, 3 * vh, 15), b = C(18, 5.4f * vh, 27); var g = new Dugum().Izgara(2).Bosluk(1, 1).Kenar(1, "rgba(255,255,255,.1)").Zemin("rgba(255,255,255,.1)"); foreach (var (v, a) in L) g.Ekle(Dugum.Sutun(Dugum.Yaz(v, b, Tip.O7, "#fff").Tek().Lh(1.1f), Dugum.Yaz(a, f, Tip.C6, "#a9aeb0").Tek().Lh(1.1f)).Ic(C(3, 1.1f * vh, 8), 9).Zemin("#15181a")); return g; }
        /// <summary>Rütbe satırı (kademe.js sonKart): puan farkı, dolum, sonraki kademeye kalan.</summary>
        Dugum Rutbe(MacSonucu s, float vh, string kr, string pz)
        {
            if (s.Puansiz || s.KademeModu.Length == 0 && s.PuanSonra <= 0) return null; int k = s.KademeSonra, k0 = s.KademeOnce; var (o, kalan) = Kademe.Ilerleme(s.PuanSonra, k); bool art = s.PuanFarki >= 0; float b = C(42, 13 * vh, 64), p = C(14, 3.9f * vh, 18), sm = C(12, 3.1f * vh, 15); string a = Kit.Sayi(s.PuanSonra) + " puan" + (kalan > 0 ? " · " + Kademe.Ad(k + 1) + " için " + kalan + " puan" : "") + (k < k0 ? " · rütbe düştü" : ""); foreach (var x in s.Kisintilar) if (Kademe.Kisitlar.TryGetValue(x, out var ks)) a += " · " + ks;
            return Dugum.Satir(Oge.Rozet(k, b), Dugum.Sutun(Dugum.Yaz(p, Tip.C6, "#f2efe6", Dugum.P((art ? "+" : "−") + Math.Abs(s.PuanFarki) + " ", art ? "#ffe23a" : "#ff6a5c", 24, Tip.O7), Dugum.P(s.KademeModu.Length > 0 ? Oge.Kucult(Kademe.ModAdi(s.KademeModu)) + " puanı" : "puan", "#f2efe6", p)).Tek(), new Dugum().Boy(7).Dis(6, 0, 4, 0).Kose(4).Kirp().Zemin("rgba(255,255,255,.14)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY((float)o * 100).Kose(4).Zemin("linear-gradient(90deg,#ff9b1f,#ffe05a)")), Dugum.Yaz(a, sm, Tip.B5, "rgba(242,239,230,.8)").Lh(1.18f)).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(9).Ic(C(6, 1.8f * vh, 11), 12, C(6, 1.8f * vh, 11), 8).KenarS(3, kr).Zemin(pz);
        }
        Dugum Kart(K k, float vh, float vw, int n)
        {
            float f = C(15, 4.3f * vh, 20), v = C(23, 7.4f * vh, 38); bool rz = k.kademe >= 0; var c = Dugum.Sutun(Dugum.Satir(k.no > 0 ? Dugum.Yaz(Sayilar.Al(k.no), 14, Tip.O7, "#14110a").Tek().YOrta().Lh(20 / 14f).Kare(20).Kose(10).Kucul(0).Duz(HaritaCizimi.TakimRengi(k.no)) : null, Dugum.Yaz(k.ad, f, Tip.C7, k.ben ? "#ffe09a" : "#f2efe6").Tek().Lh(1.15f).EnAz(0)).Ortala().Bosluk(7).Ic(C(3, vh, 7), 7, 2, 7),
                Dugum.Satir(rz ? Oge.Rozet(k.kademe, 46) : null, Dugum.Sutun(Dugum.Yaz(k.kills >= 0 ? Sayilar.Al(k.kills) : "–", v, Tip.O7, "#fff").Tek().YOrta().Lh(1), Dugum.Yaz("LEŞ", 12.5f, Tip.C6, "#b9bdbd").Tek().YOrta().Ara(1).Lh(1.1f)).Diz(Hiza.Orta)).Ortala().Bosluk(C(6, vw, 12)), Dugum.Satir(rz ? Dugum.Yaz(Kademe.Ad(k.kademe), 13, Tip.C6, "#ffd98a").Tek().Lh(15 / 13f) : null, k.sahada ? Dugum.Yaz("SAHADA", 13, Tip.C7, "#8fe08a").Tek().Lh(15 / 13f) : k.hasar >= 0 ? Dugum.Yaz(Kit.Sayi(k.hasar) + " hasar", 13, Tip.C6, "#b9bdbd").Tek().Lh(15 / 13f) : null).Ortala().Bosluk(8).BoyAz(15).Dis(3, 0, 0, 0).Ic(0, 5)).Ic(0, 0, C(4, 1.3f * vh, 9), 0).KenarU(2, k.ben ? "#ffce5c" : "rgba(255,255,255,.32)").Zemin("linear-gradient(rgba(27,29,30,.95),rgba(13,14,15,.95))"); if (k.ben) c.Golge("0 0 0 1px rgba(255,206,92,.42)");
            return Dugum.Sutun(new Dugum().Esne().BoyAz(0).Sahne("sonuc:" + k.gid).AyriCanvas(), c.Kucul(0)).Esne().EnAz(0).EnCok(250);
        }
        Dugum Tablo(MacSonucu s)
        {
            var y = Dugum.Satir().Ortala().Bosluk(10).Ic(10 + H.Y.GU, Mathf.Max(16, H.Y.GR), 10, Mathf.Max(16, H.Y.GS)).Dolu().Zemin("rgba(5,6,7,.8)").Tikla(() => { tablo = false; Yenile(); }, true).Ad("m57T"); for (int t = 0; t < 2; t++) { var T = ArenaEkrani.Takim[t]; var L = new List<ArenaSatiri>(); foreach (var q in H.SonTablo) if (q.Takim == t) L.Add(q); L.Sort((a, b) => a.Oldurme != b.Oldurme ? b.Oldurme - a.Oldurme : a.Olum - b.Olum); var k = Dugum.Sutun(Dugum.Satir(Dugum.Yaz(T.ad, 19, Tip.C7, T.renk).Tek().Lh(26 / 19f), Dugum.Bos(), Dugum.Yaz(s.Skor.Length > t ? Sayilar.Al(s.Skor[t]) : "", 23, Tip.C7, "#fff").Tek()).Diz(Hiza.Orta)).Esne().EnAz(0).EnCok(400).KenarU(3, T.renk).Ic(6, 11, 9, 11).Zemin("#101417"); Dugum St(string a, string o, string m, string r, float f) => Dugum.Satir(Dugum.Yaz(a, f, Tip.C6, r).Tek().Esne().EnAz(0), Dugum.Yaz(o, f, Tip.C6, r).Tek().YSag().En(38), Dugum.Yaz(m, f, Tip.C6, r).Tek().YSag().En(46)).BoyAz(22).Diz(Hiza.Orta); k.Ekle(St("Oyuncu", "Öld", "Ölüm", "#99a2a9", 12)); foreach (var q in L) k.Ekle(St(H.KisiAdi(q.Kisi), Sayilar.Al(q.Oldurme), Sayilar.Al(q.Olum), q.Kisi == H.M.Ben ? "#f4d27a" : "#eef1f3", 14.5f)); y.Ekle(k); } return y;
        }
        readonly Kalem Z = new Kalem(); static readonly float[] A1 = { 0, 214, 90, 176, 164, 198, 260, 132, 342, 180, 412, 158, 530, 218, 626, 184, 714, 224, 824, 150, 916, 202, 1000, 176, 1100, 220, 1200, 190, 1200, 400, 0, 400 }, B1 = { 0, 262, 120, 232, 216, 258, 346, 218, 450, 252, 570, 234, 700, 268, 840, 224, 950, 260, 1080, 234, 1200, 266, 1200, 400, 0, 400 };
        // arkadaki ışık huzmeleri ve iki sıra dağ (#sn57A svg)
        void Arka(Dugum d, SekilAgi A, float px, string ra, string rb, string isik)
        {
            float W = d.w, He = d.h, X = W * .66f, Y_ = He * .62f, R = W * .75f; Z.Bas(A, 0, 0, 1, px); for (int i = 0; i < 40; i++) { float a = (4 + i * 9) * Mathf.Deg2Rad, b = a + 3.6f * Mathf.Deg2Rad; Renk ic = "rgba(" + isik + ",.30)", ds = "rgba(" + isik + ",0)"; int n = A.N(X, Y_, ic); A.N(X + Mathf.Cos(a) * R, Y_ + Mathf.Sin(a) * R, ds); A.N(X + Mathf.Cos(b) * R, Y_ + Mathf.Sin(b) * R, ds); A.U(n, n + 1, n + 2); } Dag(A, A1, ra, W, He); Dag(A, B1, rb, W, He);
        }
        static void Dag(SekilAgi A, float[] p, Renk c, float W, float He) { float ky = He * .62f / 400, y0 = He * .38f; for (int i = 0; i + 3 < p.Length - 4; i += 2) { float x0 = p[i] / 1200 * W, x1 = p[i + 2] / 1200 * W; int n = A.N(x0, y0 + p[i + 1] * ky, c); A.N(x1, y0 + p[i + 3] * ky, c); A.N(x1, He, c); A.N(x0, He, c); A.U(n, n + 1, n + 2); A.U(n, n + 2, n + 3); } }
        public override void Kare(float dt)
        {
            if (dt <= 0 || kutlandi) return; t += dt; if (t < 1.1f) return; kutlandi = true; var s = H.Sonuc; if (s != null && !s.Puansiz && s.KademeSonra > s.KademeOnce && s.PuanSonra > 0) H.Y.Ac(new YukselmeEkrani { eski = s.KademeOnce, yeni = s.KademeSonra, puan0 = s.PuanOnce, puan = s.PuanSonra, cerceve = s.AcilanCerceve });
        }
    }
}
