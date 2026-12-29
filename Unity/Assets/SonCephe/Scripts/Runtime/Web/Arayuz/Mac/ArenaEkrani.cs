using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Savas;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Kum Kale 8v8 ve Ambar 4v4 (web/arenaui.js): skor çubuğu, el süresi, silah seçme penceresi, puan tablosu, el sonucu şeridi, yeniden doğma sayacı.</summary>
    public sealed class ArenaEkrani : HudEkrani
    {
        public static readonly (string ad, string renk)[] Takim = { ("Mavi Takım", "#5b9cf0"), ("Kızıl Takım", "#ea5b4d") };
        // geçerli liste sunucudadır (sunucu/arena.js); AWM listede yoktur: haritanın ortasından alınır
        static readonly (string id, int grup, string tur, string ad)[] Mal = { ("Uzi", 0, "Hafif", "Uzi"), ("UMP", 0, "Hafif", "UMP45"), ("R870", 0, "Pompalı", "R870"), ("M16", 1, "Tüfek", null), ("AKM", 1, "Tüfek", null), ("M416", 1, "Tüfek", null), ("AUG", 1, "Tüfek", null), ("Groza", 1, "Tüfek", null), ("M249", 2, "Makineli", null), ("Kar98", 2, "Keskin", "Kar98k"), ("M24", 2, "Keskin", null) }; static readonly string[] Grup = { "HAFİF", "TÜFEKLER", "AĞIR" };
        static readonly Dictionary<string, string> Neden = new Dictionary<string, string> { { "eller", "Bütün eller bitti · daha çok el alan kazandı" }, { "eleme", "Rakip takım elendi" }, { "sayi", "Süre bitti · ayakta kalan daha çok" }, { "savunma", "Süre bitti · savunan taraf kazandı" }, { "sure", "Maç süresi doldu · daha çok tur alan kazandı" }, { "sureSag", "Maç süresi doldu · turlar eşit, ayakta kalanı çok olan kazandı" }, { "berabere", "Bütün eller bitti · eller eşit" }, { "amHedef", "Hedef sayıya ilk ulaşan takım" }, { "amSure", "Süre doldu · daha çok öldüren takım" }, { "amBer", "Süre doldu · sayılar eşit" } };
        public override int Kat => -6; ArenaFazi F; bool var, bitti; float bitT, macT, alT = -1, dogT, seritT, uiT, otoAc = -1; int otoTur = -1, sonM = -1, sonS = -1, sagImza; string elde; Vector3 dogYer; ArenaSatiri[] tab = new ArenaSatiri[0]; ArenaSonucu? sonuc; bool magaza, tablo, alinirdi; Dugum saat, alt, magSn, serit;
        int tk => H.M.Baslangic.Takim; int Rk(int t) => t ^ (var && F.Savunan == 1 ? 1 : 0); bool Bekle => !var || F.Faz == "bekle"; float Kalan => Mathf.Max(0, bitT - H.Zaman); int El => H.Ambar ? 4 : 8;

        public override void Acildi() { var m = H.M; if (m == null) return; m.ArenaDegisti += Degisti; m.ArenaTablosu += Tablo; m.ArenaBitti += Bitti; m.ArenadaDogdum += Dogdum; m.ArenaSilahSecimi += Secildi; m.Oldu += Oldu; }
        public override void Kapandi() { var m = H.M; if (m == null) return; m.ArenaDegisti -= Degisti; m.ArenaTablosu -= Tablo; m.ArenaBitti -= Bitti; m.ArenadaDogdum -= Dogdum; m.ArenaSilahSecimi -= Secildi; m.Oldu -= Oldu; }
        public override void Geri() { if (magaza) Dukkan(false); else if (tablo) TabloAc(false); else H.GeriTusu(); } /// <summary>Boş yere basıldı: liste kapanır.</summary>
        public void BosDokunus() { if (tablo) TabloAc(false); }

        void Degisti(ArenaFazi f)
        {
            string e = var ? F.Faz : ""; bool yeniFaz = e != f.Faz; int hedef = f.Hedef > 0 ? f.Hedef : F.Hedef, sayi = f.TurSayisi > 0 ? f.TurSayisi : F.TurSayisi; F = f; F.Hedef = hedef; F.TurSayisi = sayi; var = true; bitT = H.Zaman + (float)f.Kalan; macT = H.Zaman + (float)(f.MacKalan > 0 ? f.MacKalan : f.Kalan);
            if (yeniFaz) { if (f.Faz == "oyna") { magaza = false; alT = H.Zaman + Mathf.Max(0, 12 - (105 - (float)f.Kalan)); if (e == "don") H.Mesaj(H.Ambar ? "Maç başladı · " + (F.Hedef > 0 ? F.Hedef : 30) + " öldürmeye ulaşan kazanır" : f.Savunan == tk ? "El başladı · bölgeleri savun" : "El başladı · rakibi etkisiz hale getir", 2); } else if (f.Faz == "don") { sonuc = null; if (!H.Ambar && otoTur < 0) { otoTur = f.Tur; otoAc = H.Zaman + .5f; } } else magaza = false; } sonM = -1; Yenile();
        }
        void Tablo(ArenaSatiri[] L) { tab = L; if (tablo) Yenile(); }
        void Bitti(ArenaSonucu s) { F.Skor0 = s.Skor0; F.Skor1 = s.Skor1; bitti = s.MacBitti; sonuc = s; seritT = H.Zaman + 4.6f; magaza = false; Yenile(); }
        void Dogdum(ArenaDogusu d) { dogYer = d.Konum; elde = d.Uzun; if (d.Sag) dogT = 0; else if (var && F.Tur > 0 && !H.Ambar) H.Mesaj("Sıradaki elde oyuna gireceksin", 3); if (magaza) Yenile(); }
        void Secildi(ArenaSilahi s) { if (!s.Oldu) Y.Uyari(s.Neden.Length > 0 ? s.Neden : "Silah alınamadı"); else elde = s.Uzun; if (magaza) Yenile(); }
        void Oldu(OlumOlayi o) { if (o.Kisi == H.M.Ben && H.Ambar) dogT = H.Zaman + 4; }

        bool Alinir() { if (H.Ambar || !var || !D.sag || H.Izle || H.MacBitti) return false; if (F.Faz == "don") return true; var p = D.konum - dogYer; return F.Faz == "oyna" && H.Zaman < alT && Mathf.Abs(p.x) < 13 && Mathf.Abs(D.konum.z) < 21; }
        void Dukkan(bool v) { v = v && Alinir(); if (v == magaza) return; magaza = v; if (v) tablo = false; Yenile(); }
        void TabloAc(bool v) { if (v == tablo) return; tablo = v; if (v) { magaza = false; H.M.ArenaTablosuIste(); } Yenile(); }
        void Al(string id) { if (!Alinir()) { Dukkan(false); Y.Uyari("Silah seçme süresi bitti"); return; } H.M.ArenaSilahSec(id); }
        string Ad(int no) => no == H.M.Ben ? H.KisiAdi(no) : H.M.Kisi(no) != null && H.M.Kisi(no).Ad.Length > 0 ? H.M.Kisi(no).Ad : "Oyuncu";

        public override Dugum Ciz()
        {
            saat = alt = magSn = serit = null; sonM = -1; var y = Yuzey(); if (H.M == null || H.MacBitti) return y; bool izle = H.Izle; int a = 0, b = 1; sagImza = F.Sag0 * 10 + F.Sag1;
            Dugum Kart(int t, int skor) => Dugum.Yaz(Sayilar.Al(skor), 25, Tip.C7, "#fff").Tek().YOrta().Lh(32 / 25f).EnAz(36).Kose(3).YGolge("0 1px 2px rgba(0,0,0,.5)").Zemin(Rk(t) == 0 ? "#2f68b8" : "#b23a2e").KenarA(tk == t ? 3 : 0, "#f4d27a"); Dugum Canlar(int t, int sag, bool ters) { var s = Dugum.Satir().Bosluk(3); for (int i = 0; i < El; i++) { int j = ters ? El - 1 - i : i; s.Ekle(new Dugum().En(7).Boy(15).Kose(3).Zemin(j < sag ? Rk(t) == 0 ? "#5b9cf0" : "#ea5b4d" : "rgba(9,12,15,.5)").Kenar(1, "rgba(255,255,255,.25)")); } return s; }
            y.Ekle(Dugum.Satir(Dugum.Satir(Canlar(a, F.Sag0, true), Kart(a, F.Skor0), Dugum.Sutun(saat = Dugum.Yaz("5:00", 19, Tip.C7, "#fff").Tek().YOrta().Lh(1), alt = Dugum.Yaz("", 10.5f, Tip.C6, "#d5dade").Tek().YOrta().Ara(.42f).Lh(11 / 10.5f)).Dagit(Dagit.Orta).EnAz(112).Ic(1, 8, 2, 8).Kose(3).Zemin(tablo ? "rgba(74,57,18,.88)" : "rgba(9,12,15,.66)"), Kart(b, F.Skor1), Canlar(b, F.Sag1, false)).Diz(Hiza.Orta).Bosluk(7).Tikla(() => TabloAc(!tablo)).Ad("arU")).Dagit(Dagit.Orta).Mutlak(35 + H.Y.GU, 0, float.NaN, 0));
            alinirdi = Alinir(); if (alinirdi && !magaza && !izle) y.Ekle(Dugum.Sutun(Dugum.Yaz("SİLAH SEÇ", 16, Tip.C7, "#fff").Tek().YOrta().Ara(.64f).Lh(1)).Dagit(Dagit.Orta).En(124).Ic(5, 0, 4, 0).BoyAz(27).Kose(4).Kenar(1, "#f4d27a").Zemin("rgba(96,70,14,.82)").Mutlak(78 + H.Y.GU, float.NaN, float.NaN, H.Y.En / 2 - 62).Tikla(() => Dukkan(true)).Ad("arSb"));
            if (tablo) y.Ekle(Dugum.Satir(Dugum.Satir(Bolum(0), Bolum(1)).Bosluk(10).Diz(Hiza.Bas).En(Mathf.Min(680, H.Y.En - 150))).Dagit(Dagit.Orta).Mutlak(76 + H.Y.GU, 0, float.NaN, 0)); if (sonuc.HasValue && seritT > H.Zaman) y.Ekle(Sonuc(sonuc.Value)); if (magaza) y.Ekle(Magaza()); return y;
        }
        Dugum Bolum(int t)
        {
            var T = Takim[Rk(t)]; var L = new List<ArenaSatiri>(); foreach (var q in tab) if (q.Takim == t) L.Add(q); L.Sort((x, z) => z.Oldurme != x.Oldurme ? z.Oldurme - x.Oldurme : x.Olum - z.Olum); Dugum St(string ad, string ek, string o, string m, string renk, float boy, bool olu, bool cizgi) => Dugum.Satir(Dugum.Satir(Dugum.Yaz(ad, boy, Tip.C6, renk).Tek().Lh(boy > 13 ? 21 / 14.5f : 16 / 12f), ek != null ? Dugum.Yaz(ek, 10.5f, Tip.C6, "#99a2a9").Tek().Dis(0, 0, 0, 5) : null).Diz(Hiza.Orta).Esne().EnAz(0), Dugum.Yaz(o, boy, Tip.C6, renk).Tek().YSag().En(34), Dugum.Yaz(m, boy, Tip.C6, renk).Tek().YSag().En(42)).Diz(Hiza.Orta).Saydam(olu ? .48f : 1).KenarU(cizgi ? 1 : 0, "rgba(255,255,255,.07)");
            var s = Dugum.Sutun(Dugum.Satir(Dugum.Yaz(T.ad, 18, Tip.C7, T.renk).Tek().Lh(23 / 18f), H.Ambar ? null : Dugum.Yaz(F.Savunan == t ? "savunan" : "saldıran", 12, Tip.C6, "#aeb6bd").Tek(), Dugum.Bos(), Dugum.Yaz(Sayilar.Al(t == 0 ? F.Skor0 : F.Skor1), 22, Tip.C7, "#fff").Tek().Lh(23 / 22f)).Diz(Hiza.Orta).Bosluk(7), St("Oyuncu", null, "Öld", "Ölüm", "#99a2a9", 12, false, false)).Esne().EnAz(0).KenarU(3, T.renk).Ic(5, 9, 7, 9).Kose(0).Zemin("rgba(9,12,15,.86)"); foreach (var q in L) s.Ekle(St(Ad(q.Kisi), q.Durum == 1 ? "BOT" : q.Durum == 2 ? "KOPTU" : null, Sayilar.Al(q.Oldurme), Sayilar.Al(q.Olum), q.Kisi == H.M.Ben ? "#f4d27a" : "#eef1f3", 14.5f, !q.Sag, true)); return s;
        }
        Dugum Sonuc(ArenaSonucu s)
        {
            string t = s.Kazanan >= 0 ? Takim[Rk(s.Kazanan)].renk : "#f4d27a", bas = s.Kazanan < 0 ? "Berabere" : Takim[Rk(s.Kazanan)].ad + (s.MacBitti ? " maçı kazandı" : " eli kazandı"); string ned = Neden.TryGetValue(s.Neden ?? "", out var n) ? n : "";
            return Dugum.Satir(serit = Dugum.Sutun(Dugum.Yaz(bas, 29, Tip.C7, t).Tek().YOrta().Lh(32 / 29f), Dugum.Yaz(ned + " · " + s.Skor0 + " – " + s.Skor1, 16, Tip.C6, "#fff").YOrta().Lh(1.2f).Dis(1, 0, 0, 0), s.Yildiz >= 0 ? Dugum.Yaz((H.Ambar || s.MacBitti ? "Maçın" : "Elin") + " yıldızı: " + Ad(s.Yildiz) + " · " + s.YildizOldurme + " etkisiz hale getirme", 14, Tip.C6, "#e6dcc0").YOrta().Lh(1.2f).Dis(3, 0, 0, 0) : null,
                s.YariBitti ? Dugum.Yaz("TAKIMLAR YER DEĞİŞTİRİYOR · " + (tk == (F.Savunan == 1 ? 1 : 0) ? "artık Kızıl Takım’sın" : "artık Mavi Takım’sın"), 14, Tip.C7, "#f4d27a").YOrta().Lh(1.2f).Dis(3, 0, 0, 0) : null).EnAz(Mathf.Min(440, H.Y.En * .7f)).Ic(9, 46, 11, 46).Zemin("linear-gradient(90deg,rgba(8,11,14,0),rgba(8,11,14,.84) 16%,rgba(8,11,14,.84) 84%,rgba(8,11,14,0))").Canlandir(Canli.YukaridanGel, .2f)).Dagit(Dagit.Orta).Mutlak(H.Y.Boy * .24f, 0, float.NaN, 0);
        }
        Dugum Magaza()
        {
            float w = Mathf.Min(720, H.Y.En - 24); Dugum G(int g) { var s = Dugum.Satir().Bosluk(6); int n = 0; foreach (var m in Mal) { if (m.grup != g) continue; n++; string id = m.id; bool v = id == elde; var sv = Web.Silah.SilahVeri.Bul(id); var d = Dugum.Sutun(Dugum.Bos(), Dugum.Yaz(m.ad ?? (sv != null ? sv.ad : id), 14.5f, Tip.C7, "#fff").Tek().Lh(1), Dugum.Yaz(v ? "ELİNDE" : m.tur, 11.5f, Tip.C6, "#b9c1c7").Tek().Lh(1).Dis(2, 0, 0, 0)).Esne().EnAz(0).Boy(98).Ic(4).Kose(4).Kenar(1, v ? "#7fd06e" : "rgba(255,255,255,.16)").Zemin(v ? "rgba(74,130,58,.28)" : "linear-gradient(rgba(255,255,255,.1),rgba(255,255,255,.04))").Ekle(Dugum.Res(MacResim.Silah(id), Sigdir.Icer).Mutlak(8, 4, float.NaN, 4).Boy(40)).Ad("arS:" + id); if (!v) d.Tikla(() => Al(id)); s.Ekle(d); } return Dugum.Sutun(Dugum.Yaz(Grup[g], 13, Tip.C6, "#aeb6bd").Tek().Lh(15 / 13f).Dis(3, 0, 3, 0), s).Buyu(n, 0).EnAz(0); }
            return Dugum.Satir(Dugum.Sutun(Dugum.Satir(Dugum.Yaz("SİLAH SEÇ", 22, Tip.C7, "#fff").Tek().Lh(28 / 22f), magSn = Dugum.Yaz("", 16, Tip.C7, "#f4d27a").Tek(), Dugum.Bos(), Dugum.Yaz("KAPAT", 15, Tip.C7, "#fff").Tek().YOrta().Lh(34 / 15f).Ic(0, 16).Kose(4).Zemin("rgba(255,255,255,.12)").Tikla(() => Dukkan(false)).Ad("arSx")).Diz(Hiza.Orta).Bosluk(14), Dugum.Satir(G(0), G(1), G(2)).Bosluk(12), Dugum.Yaz("Bütün silahlar ücretsiz · yelek, kask ve bombalar her el verilir · AWM haritanın ortasında", 12.5f, Tip.C6, "#9aa3aa").Lh(1.2f).Dis(5, 0, 0, 0)).En(w).Ic(9, 12, 8, 12).Kose(6).Kenar(1, "rgba(244,210,122,.35)").Zemin("rgba(13,17,20,.95)").Tikla(() => { }, true)).Ortala().Dolu();
        }
        public override void Kare(float dt)
        {
            if (saat == null) return; float k = Kalan; int s = Mathf.CeilToInt(k); bool son = bitti || var && F.Faz == "son"; int m = H.Ambar && !Bekle ? Mathf.Max(0, Mathf.CeilToInt(macT - H.Zaman)) : s; if (dt > 0 && (sagImza != F.Sag0 * 10 + F.Sag1 || alinirdi != Alinir() || serit != null && seritT <= H.Zaman)) { if (!Alinir()) magaza = false; Yenile(); return; }
            if (m != sonM || s != sonS) { sonM = m; sonS = s; saat.YaziKoy(son ? "0:00" : Sayilar.Sure(m)); saat.RenkKoy(!son && !Bekle && m <= 30 ? "#ff6b57" : "#fff"); alt.YaziKoy(Bekle ? "OYUNCULAR BEKLENİYOR" : son ? "MAÇ BİTTİ" : H.Ambar ? F.Faz == "don" ? "BAŞLIYOR · " + s : "HEDEF " + (F.Hedef > 0 ? F.Hedef : 30) : "EL " + F.Tur + "/" + (F.TurSayisi > 0 ? F.TurSayisi : 8) + " · " + (F.Savunan == tk ? "SAVUNUYORSUN" : "SALDIRIYORSUN")); if (magSn != null) magSn.YaziKoy(Mathf.Max(0, Mathf.CeilToInt(F.Faz == "don" ? k : alT - H.Zaman)) + " sn"); }
            if (dt <= 0) return; if (otoAc > 0 && H.Zaman > otoAc) { otoAc = -1; if (var && F.Faz == "don") Dukkan(true); } if ((uiT -= dt) > 0 || H.MacBitti || bitti) return; uiT = .12f;
            if (Bekle) H.Mesaj("Oyuncular bekleniyor · boş yerleri botlar doldurur", .4f); else if (F.Faz == "don" && !H.Izle && !magaza) H.Mesaj((H.Ambar ? "Maç " : "El ") + s + " sn sonra başlıyor", .4f); else if (dogT > H.Zaman && F.Faz == "oyna" && !D.sag) H.Mesaj(Mathf.CeilToInt(dogT - H.Zaman) + " sn sonra yeniden doğacaksın", .4f);
        }
    }

    /// <summary>Eğitim Alanı'nın sayacı (web/egitimui.js #egU): atış, isabet, puan, son vuruş ve YENİLE.</summary>
    public sealed class EgitimEkrani : HudEkrani
    {
        public override int Kat => -9; int im = -1; string sonYazi = ""; int Imza() { var p = H.Poligon; return p == null ? -2 : p.AtisSayisi * 100003 + p.Isabet * 101 + p.Puan; }
        public override Dugum Ciz()
        {
            var p = H.Poligon; im = Imza(); sonYazi = p != null ? p.Son : ""; if (H.MacBitti || H.Duzenleniyor || p == null) return Yuzey(); Parca N(int v) => Dugum.P(v.ToString(), "#f4d27a", 14, Tip.C7); Parca T(string t) => Dugum.P(t, "#fff", 14, Tip.C6);
            var yz = Dugum.Yaz(14, Tip.C6, "#fff", T("Atış "), N(p.AtisSayisi), T(" · İsabet "), N(p.Isabet), T((p.AtisSayisi > 0 ? " (%" + Mathf.Min(100, Mathf.RoundToInt(p.Isabet * 100f / p.AtisSayisi)) + ")" : "") + " · Puan "), N(p.Puan)).Tek().Lh(17 / 14f);
            return Yuzey(Dugum.Satir(Dugum.Sutun(yz, p.Son.Length > 0 ? Dugum.Yaz(p.Son, 14, Tip.C6, "#9fe0a8").Tek().Lh(17 / 14f) : null).Ic(3, 10).Kose(3).Zemin("rgba(9,12,15,.66)"), H.Ek != null ? Dugum.Yaz("YENİLE", 13, Tip.C7, "#f4d27a").Tek().Lh(30 / 13f).Ic(0, 12).Kose(3).Kenar(1, "rgba(244,210,122,.55)").Zemin("rgba(9,12,15,.66)").Tikla(() => H.Ek.Egitim("yenile")).Ad("egY") : null).Bosluk(8).Diz(Hiza.Bas).Dagit(Dagit.Orta).Mutlak(38 + H.Y.GU, float.NaN, float.NaN, H.Y.En * .41f - 200).En(400));
        }
        public override void Kare(float dt) { if (dt > 0 && (im != Imza() || H.Poligon != null && sonYazi != H.Poligon.Son)) Yenile(); }
    }
}
