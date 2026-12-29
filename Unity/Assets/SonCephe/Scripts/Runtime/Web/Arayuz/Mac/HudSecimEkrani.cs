using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Düğmelerin yanında açılan küçük seçimler: dürbün (otoal.js), sağlık ve bomba türü (iyisec.js), ses kanalı ve susturma menüsü (sohbet.js), araç görünümü (aracsec.js). Aynı anda biri açıktır; süresi dolunca ya da başka yere dokununca kapanır.</summary>
    public sealed class HudSecimEkrani : HudEkrani
    {
        enum Tur : byte { Yok, Durbun, Saglik, Bomba, Mik, Hop, SesMenusu, Garaj }
        public override int Kat => -7; Tur acik; float bit; float bekUyari = -1, sonGorunum = -9; string bekId; int garajAracNo = -1;
        public bool GarajAcik => acik == Tur.Garaj;
        void Ac(Tur t, float sn) { acik = acik == t && t != Tur.SesMenusu ? Tur.Yok : t; bit = H.Zaman + sn; Yenile(); }
        public void Kapa() { if (acik == Tur.Yok) return; acik = Tur.Yok; Yenile(); }

        public override void Kare(float dt)
        {
            bool gor = H.Sofor && H.GarajListesi().Count > 1; H.AracGorunumuVar = gor; if (acik == Tur.Yok) return; if (H.Zaman > bit) { Kapa(); return; }
            if (acik == Tur.Garaj && (!gor || D.arac.no != garajAracNo || bit < 1e8f && D.arac.hizKmS > 18)) Kapa(); if (bekUyari >= 0 && H.Zaman > bekUyari) { bekUyari = -1; bekId = null; Yenile(); }
        }
        public override Dugum Ciz()
        {
            switch (acik) { case Tur.Durbun: return Yuzey(Durbunler()); case Tur.Saglik: return Yuzey(Sutun(true)); case Tur.Bomba: return Yuzey(Sutun(false)); case Tur.Mik: case Tur.Hop: return Yuzey(Kanal(acik == Tur.Mik)); case Tur.SesMenusu: return Yuzey(SesMenu()); case Tur.Garaj: return Yuzey(Garaj()); default: return Yuzey(); }
        }

        // ---------------------------------------------------------------- dürbün
        readonly List<(string id, bool obur)> dl = new List<(string, bool)>();
        public void DurbunAc()
        {
            int i = D.secili == 0 || D.secili == 1 ? D.secili : D.yuvalar[0].Dolu ? 0 : D.yuvalar[1].Dolu ? 1 : -1; if (i < 0 || !D.yuvalar[i].Dolu) { H.Mesaj("Önce bir silah bul", 1.2f); return; } dl.Clear(); var y = D.yuvalar[i]; dl.Add(("kirmizi", false));
            foreach (var d in SilahVeri.Durbunler) { if (d.id == "kirmizi" || d.id == "yan" || d.id == "fuze" || !MacHud.DurbunUyar(y.id, d.id)) continue; bool bende = y.durbun == d.id || H.Adet(d.id) > 0, obur = !bende && D.yuvalar[1 - i].durbun == d.id; if (bende || obur) dl.Add((d.id, obur)); }
            if (dl.Count < 2 && H.Adet("yan") == 0 && !y.eklentiler.Contains("yan")) { H.Mesaj("Bu silaha uyan başka dürbün bulmadın", 1.4f); if (acik == Tur.Durbun) Kapa(); return; } if (H.Adet("yan") > 0 || y.eklentiler.Contains("yan")) dl.Add(("yan", false)); Ac(Tur.Durbun, 2);
        }
        Dugum Durbunler()
        {
            int i = D.secili == 1 ? 1 : 0; string id = i == 0 ? "s1" : "s2"; if (H.Ambar) id = "bDur"; H.YerBul(id, out float x, out float yy, out float s, out _); float w = dl.Count * 56 - 4 + 12, ust = (H.Ambar ? yy - 20 * s : yy - 21.5f * s) - 8, sag = H.Ambar ? x + 20 * s : x + 40.5f * s; var simdi = string.IsNullOrEmpty(D.yuvalar[i].durbun) ? "kirmizi" : D.yuvalar[i].durbun; var sat = Dugum.Satir().Bosluk(4).Dagit(Dagit.Orta).Ic(5).Zemin("rgba(14,17,21,.86)").Kenar(1, "rgba(255,255,255,.16)").Kose(6);
            foreach (var (d, obur) in dl) { var v = SilahVeri.Durbun(d); string k = d; sat.Ekle(Dugum.Sutun(Dugum.Res(MacResim.Esya(d), Sigdir.Icer).En(40).Boy(28), Dugum.Yaz(v != null ? v.kisaAd : d, 14, Tip.C7, "#fff").Tek().Lh(1), obur ? Dugum.Yaz("Öbür silahta", 9.5f, Tip.C6, "#ffd97a").Tek().Lh(1).Mutlak(-13, -6, float.NaN, -6).YOrta() : null).Ortala().En(52).Boy(50).Kose(4).Zemin(d == simdi ? "rgba(255,201,40,.18)" : "rgba(255,255,255,.06)").Kenar(1, d == simdi ? "#ffc928" : "rgba(255,255,255,.12)").Tikla(() => { H.Islem.DurbunDegistir(k); Kapa(); })); }
            float bas = System.Math.Max(4, System.Math.Min(H.Y.En - w - 4, sag - w)); return sat.Mutlak(ust - 62, float.NaN, float.NaN, bas).En(w).Boy(62);
        }

        // ---------------------------------------------------------------- sağlık / bomba türü
        public void TurAc(bool saglik) => Ac(saglik ? Tur.Saglik : Tur.Bomba, 5);
        Dugum Sutun(bool saglik)
        {
            var L = MacHud.TurSirasi(saglik); H.YerBul(saglik ? "sMed" : "sNade", out float x, out float y, out float s, out _); float ust = y - 21 * s, boy = 44 * L.Length + 4, yy = ust < 40 + 46 * L.Length ? y + 21 * s + 4 : ust - 19 - boy; string sec = saglik ? H.Iyi() : H.BombaTuru(); var k = Kutu(x - 23, yy, 46, boy).Kose(5).Ic(2, 0).Zemin("linear-gradient(rgba(14,18,22,.55),rgba(14,18,22,.82))").Golge("0 0 0 1px rgba(255,255,255,.13),0 6px 16px rgba(0,0,0,.35)").Canlandir(Canli.AsagidanGel, .17f);
            for (int i = 0; i < L.Length; i++)
            {
                string id = L[i]; int n = H.Adet(id); var o = new Dugum().Boy(44).Tikla(() => { if (H.Adet(id) == 0) { H.Mesaj(MacHud.EsyaAd(id) + " yok", 1.2f); return; } Kapa(); H.TurSec(saglik, id); }); if (id == sec) o.Zemin("linear-gradient(90deg,rgba(255,200,50,.3),rgba(255,200,50,.05))").Ekle(new Dugum().Mutlak(6, float.NaN, 6, 0).En(2).Kose(2).Zemin("#ffd36b"));
                if (i > 0) o.Ekle(new Dugum().Mutlak(0, 9, float.NaN, 9).Boy(1).Zemin("rgba(255,255,255,.12)")); var r = Dugum.Res(MacResim.Esya(id), Sigdir.Icer).Kare(33).Mutlak(5.5f, float.NaN, float.NaN, 6.5f); if (n == 0) { r.gri = true; r.saydam = .28f; } k.Ekle(o.Ekle(r, Dugum.Yaz(Sayilar.Al(n), 12, Tip.C7, "#fff").Tek().Lh(1).YSag().YGolge("0 0 3px #000,0 1px 1px #000").Mutlak(float.NaN, 5, 3, 0).Saydam(n == 0 ? .45f : 1)));
            }
            return k;
        }

        // ---------------------------------------------------------------- ses kanalı
        public void SesAc(bool mik) => Ac(mik ? Tur.Mik : Tur.Hop, 5);
        Dugum Kanal(bool mik)
        {
            string id = mik ? "bMic" : "bSpk"; H.YerBul(id, out float x, out float y, out float s, out _); float b = 15 * s, xx = x - b - 100 - 8; if (xx < 4) xx = x + b + 8; var z = H.Ses; bool lk = z != null && z.Tur == SesTuru.LiveKit; bool yok = !lk || H.M == null || !H.M.Acik; int sec = z == null ? -1 : mik ? z.MikrofonAcik || lk && z.BasKonusKipi ? lk && z.Kanal == SesKanali.Tumu ? 0 : 1 : -1 : !z.Hoparlor ? -1 : lk && z.HerkesiDuy ? 0 : 1;
            Dugum D_(int n) { bool on = sec == n, kapali = n == 0 && yok; var d = Dugum.Sutun(Dugum.Sim(mik ? "mik" : "spk", 22), Dugum.Yaz(n == 0 ? "Tümü" : "Takım", 11.5f, Tip.C6, on ? "#fff" : "#eceae2").Tek().Lh(1).YGolge("0 1px 2px #000")).Ortala().Bosluk(1).En(46).Boy(44).Kose(6).Zemin(on ? "rgba(24,34,26,.86)" : "rgba(12,15,18,.72)").Tikla(() => KanalSec(mik, n == 0, kapali)); if (kapali) d.saydam = .45f; if (on) d.Ekle(new Dugum().Mutlak(21, 7).Kare(8).Kose(4).Zemin("#48d35f").Golge("0 0 5px #48d35f")); return d; }
            return Dugum.Satir(D_(0), D_(1)).Bosluk(4).Mutlak(System.Math.Max(4, y - 22), float.NaN, float.NaN, xx).Kose(8).Zemin("rgba(10,13,16,.92)").Golge("0 2px 10px rgba(0,0,0,.5)");
        }
        async void KanalSec(bool mik, bool tumu, bool kapali)
        {
            Kapa(); var z = H.Ses; if (z == null) { H.Mesaj("Sesli konuşma yalnız kendi sunucunda çalışır", 2.5f); return; } bool lk = z.Tur == SesTuru.LiveKit; if (kapali) { H.Mesaj(lk ? "Tümü maç başlayınca açılır" : "Bu sunucuda yalnız takım kanalı var", 2.5f); return; }
            if (!mik) { if (z.Hoparlor && (!lk || z.HerkesiDuy == tumu)) { z.Hoparlor = false; H.Mesaj("Oyuncu sesleri kapalı · oyun sesleri sürüyor", 2.5f); } else { z.Hoparlor = true; z.HerkesiDuy = tumu; H.Mesaj(tumu ? "Maçtaki herkesi duyuyorsun" : "Yalnız takımını duyuyorsun", 2.5f); } return; }
            var k = tumu ? SesKanali.Tumu : SesKanali.Takim; if (z.MikrofonAcik && (!lk || z.Kanal == k)) { z.MikrofonKapat(); H.Mesaj("Mikrofon kapandı"); return; } z.Kanal = k; if (z.MikrofonAcik) { H.Mesaj(tumu ? "Mikrofon açık · maçtaki herkes duyar" : "Mikrofon takımında", 2.5f); return; }
            if (z.BasKonusKipi) { H.Mesaj("Bas-konuş · " + (tumu ? "Tümü" : "Takım") + ": konuşurken mikrofon butonunu basılı tut", 3); return; } bool ok = await z.MikrofonAc(); if (!Acik) return; H.Mesaj(ok ? tumu ? "Mikrofon açık · maçtaki herkes duyuyor" : "Mikrofon açık · takımın duyuyor" : string.IsNullOrEmpty(z.Hata) ? "Mikrofon açılamadı" : z.Hata, 3);
        }

        // ---------------------------------------------------------------- mikrofona basılı tutunca: konuşma şekli ve oyuncu susturma
        public void SesMenusu() { if (H.Ses == null) { H.Mesaj("Sesli konuşma yalnız kendi sunucunda çalışır", 2.5f); return; } Ac(Tur.SesMenusu, 9); }
        Dugum SesMenu()
        {
            var z = H.Ses; bit = H.Zaman + 9; Dugum Bt(string y, bool on, System.Action a, float boy = 11) => Dugum.Yaz(y, boy, Tip.C6, on ? "#181207" : "#ddd").Tek().YOrta().Lh(1.2f).Ic(6, 4).Kose(4).Esne().Zemin(on ? "#d9a12a" : "rgba(255,255,255,.08)").Tikla(() => { a(); Yenile(); });
            var k = Dugum.Sutun(Dugum.Satir(Bt("Sürekli", !z.BasKonusKipi, () => z.BasKonusKipi = false), Bt("Bas-konuş", z.BasKonusKipi, () => z.BasKonusKipi = true)).Bosluk(4).Dis(0, 0, 5, 0)).Kaydir("sesMenu").Mutlak(8 + H.Y.GU, 104 + 58 + H.Y.GR).En(230).BoyCok(H.Y.Boy * .62f).Ic(7).Zemin("rgba(14,17,19,.86)").Kenar(1, "rgba(255,255,255,.14)").Kose(6); var U = H.M != null ? H.M.Uyeler : null; if (U == null) return k;
            foreach (var u in U) { if (u.No == H.M.Ben || u.Bilgisayar) continue; string g = u.Gid; bool sus = z.Susturuldu(g); string ad = u.Ad; k.Ekle(Dugum.Satir(Dugum.Yaz(ad, 11, Tip.C6, "#eee").Tek().Esne(1.4f), Bt(sus ? "Aç" : "Sustur", false, () => { z.Sustur(g, !sus); H.Mesaj(sus ? ad + " yeniden duyulacak" : ad + " susturuldu"); }, 10), Bt("Şikâyet", false, () => { Kapa(); H.Pencere(new BildirEkrani { secili = u.No }); }, 10)).Bosluk(3).Diz(Hiza.Orta).Dis(3, 0, 0, 0), Kit.Surgu(H.SesDuzeyi(g) / 2, v => { bit = H.Zaman + 9; H.SesDuzeyiKoy(g, System.Math.Min(2, (float)System.Math.Round(v * 40) / 20)); }).Boy(26)); }
            return k;
        }

        // ---------------------------------------------------------------- araç görünümü
        static readonly HashSet<string> Kirmizi = new HashSet<string> { "TorosAlev", "TorosAy", "HiperAltin", "HiperLav", "UstuAcikBuz", "UstuAcikGun", "PembeCabrio", "SporAraba", "TaksiLuks", "MotoSpor", "TankKutup", "TankKizil" }, Mor = new HashSet<string> { "TorosBuz", "TorosGalaksi", "HiperNeon", "HiperAraba", "Hatchback", "TaksiSpor", "TaksiKlasik", "MotoKafe", "MotoKros", "TankCol" };
        public void GarajAc() { if (H.GarajListesi().Count < 2) return; garajAracNo = D.arac.no; Ac(Tur.Garaj, 1e9f); int s = 0; var L = H.GarajListesi(); for (int i = 0; i < L.Count; i++) if (L[i].id == D.arac.gorunum) s = i; kayma["garaj"] = System.Math.Max(0, s * 58 - 44); }
        Dugum Garaj()
        {
            var L = H.GarajListesi(); bool dar = H.Y.En <= 760; float w = dar ? 120 : 138, h = dar ? 48 : 56; var k = Dugum.Sutun().Bosluk(2).Kaydir("garaj").BoyCok(System.Math.Min(172, H.Y.Boy - 150)).Zemin("rgba(10,12,16,.55)");
            foreach (var a in L) { var b = a; var o = new Dugum().Boy(h).Kucul(0).Zemin(Kirmizi.Contains(a.id) ? "linear-gradient(#6d1a1c,#b43a34)" : Mor.Contains(a.id) ? "linear-gradient(#4a1a58,#8a2f8c)" : "linear-gradient(#3c4450,#59636f)").Ekle(Dugum.Res(MacResim.Arac(a.id), Sigdir.Icer).Mutlak(3, 8, 3, 8)); if (a.id == D.arac.gorunum) o.Ekle(new Dugum().Dolu().Kenar(2, "#ffcf57")); if (bekId == a.id) o.Ekle(Dugum.Yaz("Sürekli değiştiremezsin", 13, Tip.C7, "#ff4b45").YOrta().Dolu().Zemin("rgba(20,4,6,.82)")); k.Ekle(o.Tikla(() => Gorunum(b))); }
            return Dugum.Sutun(Dugum.Satir(Dugum.Sim("gor", 19, "#cfd6e2"), Dugum.Satir(Dugum.Sim("carpi", 13)).Ortala().En(34).Boy(24).Tikla(Kapa)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Boy(24).Ic(0, 2, 0, 8).Zemin("#1b1f2a").KenarA(2, "#7e63ff"), k).Mutlak(8 + H.Y.GU, 104 + 92 + H.Y.GR).En(w).Golge("0 3px 8px rgba(0,0,0,.5)");
        }
        void Gorunum(AracBilgi a)
        {
            bit = H.Zaman + 6; if (a.id == D.arac.gorunum) return; if (a.ikiKisilik && ArkadaVar()) { H.Mesaj("Bu araba 2 kişilik: arkadaki yolcular inmeli", 2.5f); return; } if (H.Zaman - sonGorunum < .9f) { bekId = a.id; bekUyari = H.Zaman + .9f; Yenile(); return; }
            if (a.id == "TankCol" && D.arac.patlakLastik != 0) { H.Mesaj("Lastiği patlak araç tank görünümüne geçmez", 2.5f); return; } sonGorunum = H.Zaman; var c = H.Istemci; if (D.harita != "egitim" && c != null) { c.Profil.Kusam[a.sinif] = a.id; c.Profil.Isaretle(); _ = c.ProfilKaydet(); }
            if (H.M != null && H.M.Acik) H.M.AracGorunumuYaz(a.id); else if (H.Ek != null) H.Ek.AracGorunumu(a.id); Yenile();
        }
        bool ArkadaVar() { if (H.M == null) return false; foreach (var k in H.M.Anlik) if (k.Arac == D.arac.no && k.Koltuk > 1 && k.Sag) return true; return false; }
    }
}
