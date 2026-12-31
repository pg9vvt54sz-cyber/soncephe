using System;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    public sealed partial class MacHud
    {
        /// <summary>Sürüş düğmelerinin durumu ve biçimi; dokunuş onundur, burada yalnız çizilir. Araç sistemi yoksa boş kalır.</summary>
        public AracKontrol Surus; Func<string, bool> aracGorunur;
        /// <summary>Hangi araç düğmesi görünür (sınamada elle verilir).</summary>
        /// <summary>Araç düğmesinin ortası (px, y aşağı), ölçeği ve saydamlığı: oyuncunun düzeni, yoksa varsayılan. Dönen: oyuncu gizlemedi.</summary>
        public bool AracYer(AracKontrol.Dugme d, bool pilot, out float x, out float y, out float s, out float a)
        {
            bool v = AracKontrol.Yer(AracDuzeni, d, pilot, new HudDuzeni.Kutu(0, 0, Y.En, Y.Boy), new HudDuzeni.Kutu(Y.GS, Y.GU, Y.En - Y.GS - Y.GR, Y.Boy - Y.GU - Y.GA), out double dx, out double dy, out double ds, out double da); x = (float)dx; y = (float)dy; s = (float)ds; a = (float)da; return v;
        }
        public Func<string, bool> AracDugmesi { get => aracGorunur ?? (Surus != null ? Surus.Gorunur : (Func<string, bool>)null); set => aracGorunur = value; }
    }

    /// <summary>Araç düğmeleri (arac.css .arcO), alttaki hız ve can şeridi (#aGos), lastik göstergesi (#aSim).</summary>
    public sealed class AracEkrani : HudEkrani
    {
        public override int Kat => -8;
        static readonly (string id, string sim)[] Simge = { ("aIleri", "a_ileri"), ("aGeri", "a_geri"), ("aFren", "a_fren"), ("aTurbo", "a_turbo"), ("aKoltuk", "a_koltuk"), ("aKam", "a_kam"), ("aSol", "a_sol"), ("aSag", "a_sag"), ("aDir", null), ("aOto", "a_oto"), ("aKorna", "a_korna"), ("aIn", "a_in"), ("hvYuk", "hv_yuk"), ("hvAl", "hv_al"), ("hvBom", "hv_bom"), ("bTar", "tar"), ("hCik", "a_in") };
        sealed class Dg { public Dugum kok, acik, simge; public int son = -1; public AracKontrol.Dugme d; } readonly Dg[] L = new Dg[Simge.Length]; readonly Kalem K = new Kalem();
        Dugum hiz, birim, ad, can, irt; long imza = -1; int sonHiz = -1, sonIrt = -1; float sonCan = -1, sonDir = 9; int lastik = -1; bool acik;

        bool Var => H.Aracta && !H.Izle && !H.Ucus && !H.MacBitti && !H.Revirde || H.Havanda && !H.MacBitti; bool Pilot => D.arac.Acik && D.arac.surucu && (D.arac.hava || D.arac.siper && !D.arac.makineliVar);
        long Imza()
        {
            if (H.AracDuzenleniyor) { long q = 1L << 62; foreach (var o in AracOge.Ogeler) { H.AracYer(AracKontrol.Bul(o.id), false, out float x, out float yy, out float s, out float sa); q = q * 31 + (long)(x * 8) * 7 + (long)(yy * 8) * 13 + (long)(s * 100) * 17 + (long)(sa * 100); } return (q * 31 + (H.AracDuzeni.secili ?? "").GetHashCode()) | 1; }
            if (!Var || H.Duzenleniyor) return 0; long m = 1; var g = H.AracDugmesi; if (g != null) for (int i = 0; i < Simge.Length; i++) if (g(Simge[i].id)) m |= 2L << i; var a = D.arac; m |= (long)(H.K.fpp ? 1 : 0) << 20 | (long)(a.koltuk & 7) << 21 | (long)(a.koltukSayisi & 15) << 24 | (long)(Pilot ? 1 : 0) << 28 | (long)(a.surucu ? 1 : 0) << 29 | (long)(a.Acik ? 1 : 0) << 30 | (long)((a.no + 1) & 255) << 31 | (long)(a.patlakLastik & 63) << 40; return m;
        }
        public override Dugum Ciz()
        {
            imza = Imza(); Array.Clear(L, 0, L.Length); hiz = can = irt = ad = null; sonHiz = sonIrt = -1; sonCan = -1; sonDir = 9; acik = imza != 0; var y = Yuzey(); if (!acik) return y; var gor = H.AracDugmesi; bool pilot = Pilot;
            if (H.AracDuzenleniyor) { for (int i = 0; i < Simge.Length; i++) { var (id, sim) = Simge[i]; if (Array.Exists(AracOge.Ogeler, o => o.id == id)) y.Ekle((L[i] = Kur(AracKontrol.Bul(id), sim, false)).kok); } return y; }
            for (int i = 0; i < Simge.Length; i++) { var (id, sim) = Simge[i]; if (gor == null || !gor(id)) continue; var d = AracKontrol.Bul(id); if (d == null) continue; y.Ekle((L[i] = Kur(d, sim, pilot)).kok); }
            if (D.arac.Acik) { y.Ekle(Serit()); if (!D.arac.hava && !D.arac.siper && D.arac.tekerler != null && D.arac.tekerler.Length > 0) y.Ekle(Lastikler()); } return y;
        }
        Dg Kur(AracKontrol.Dugme d, string sim, bool pilot)
        {
            float b = d.en; bool gor = H.AracYer(d, pilot, out float X, out float Z, out float ol, out float sa); var g = new Dg { d = d }; bool tar = d.id == "bTar", kam = d.id == "aKam";
            g.kok = Kutu(X - b / 2, Z - b / 2, b, b).Olcek(ol).Saydam(gor ? sa : H.Duzenleniyor ? sa * .3f : 0).Ad(d.id); if (H.AracDuzenleniyor) { bool sec = H.AracDuzeni.secili == d.id; g.kok.Ekle(new Dugum().Mutlak(-3, -3, -3, -3).Kenar(sec ? 2 : 1, sec ? "#ffd36b" : "rgba(255,211,107,.55)").Kose(b)); } if (d.id == "aDir") { g.simge = new Dugum().Dolu().Cizim(DireksiyonCiz); g.kok.Ekle(g.simge); return g; }
            g.kok.Ekle(new Dugum().Dolu().Kose(b).Zemin(tar ? "rgba(12,14,18,.34)" : "rgba(58,60,62,.5)"), g.acik = new Dugum { sonuk = true }.Dolu().Kose(b).Zemin("rgba(34,36,38,.62)")); float s = tar ? 44 : kam ? b * .92f : b * .52f; g.simge = Dugum.Sim(sim, s, "#fff").Mutlak((b - s) / 2, float.NaN, float.NaN, (b - s) / 2); if (kam) g.simge.Saydam(.55f); g.kok.Ekle(g.simge);
            if (kam) g.kok.Ekle(Dugum.Yaz(H.K.fpp ? "1. Şahıs" : "3. Şahıs", 9.5f, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge("0 0 3px #000").Mutlak(b / 2 - 4.75f, -8, float.NaN, -8)); else if (d.id != "aKoltuk" && !tar) { float f = d.id == "aTurbo" ? 13.5f : 11; g.kok.Ekle(Dugum.Yaz(d.ad, f, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge("0 1px 2px #000").Mutlak(b + 2, -20, float.NaN, -20)); } return g;
        }
        /// <summary>Direksiyon: çember, göbek ve üç kol; dümen açısıyla döner.</summary>
        void DireksiyonCiz(Dugum d, SekilAgi A, float px) { float r = d.w / 2, a = H.Surus != null ? H.Surus.DireksiyonYeri * 1.75f : 0; K.Bas(A, r, r, 1, px); K.Daire(0, 0, r, "rgba(12,14,18,.28)"); K.Yer(0, 0, a); Renk c = "rgba(255,255,255,.78)"; K.Cember(0, 0, r * .84f, r * .15f, c); K.Cizgi(-r * .78f, 0, r * .78f, 0, r * .16f, c); K.Cizgi(0, 0, 0, r * .78f, r * .16f, c); K.Daire(0, 0, r * .24f, "#e7eaec"); K.Yer(0, 0); }

        Dugum Serit()
        {
            var a = D.arac; bool yolcu = !a.surucu, dar = H.Y.En <= 680, kucuk = !yolcu && H.Y.En <= 600; var kol = Dugum.Satir().Bosluk(3); for (int i = 0; i < a.koltukSayisi; i++) kol.Ekle(new Dugum().Kare(9).Kose(2).Zemin(i == a.koltuk ? "#f2b632" : null).Kenar(1, i == a.koltuk ? "#f2b632" : "rgba(255,255,255,.7)"));
            hiz = Dugum.Yaz("0", 25, Tip.C7, "#fff").Tek().YSag().Lh(1).EnAz(38).YGolge("0 1px 3px #000"); ad = Dugum.Yaz(a.ad ?? "", 12, Tip.C6, "rgba(255,255,255,.9)").Tek().Lh(1).YGolge("0 1px 3px #000"); if (a.hava) { ad.YaziKoy(Irtifa()); irt = ad; }
            can = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#e9e6da"); var s = Dugum.Satir(hiz, birim = Dugum.Yaz("km/sa", 11, Tip.C6, "rgba(255,255,255,.75)").Tek().Lh(1).YGolge("0 1px 3px #000"), Dugum.Satir(ad, new Dugum().En(yolcu ? 40 : 62).Boy(5).Kose(2).Kirp().Zemin("rgba(255,255,255,.22)").Ekle(can), kol).Diz(Hiza.Orta).Bosluk(7)).Diz(Hiza.Orta).Bosluk(dar ? 5 : 7).Boy(27).Ic(0, yolcu ? 10 : dar ? 8 : 14).Zemin("linear-gradient(90deg,rgba(10,13,15,0),rgba(10,13,15,.6) 14%,rgba(10,13,15,.6) 86%,rgba(10,13,15,0))"); if (kucuk) s.Olcek(.85f);
            return yolcu ? s.Mutlak(float.NaN, float.NaN, 58 + H.Y.GA, 14 + H.Y.GS) : Dugum.Satir(s).Dagit(Dagit.Orta).Mutlak(float.NaN, kucuk ? 16 : 0, 25 + H.Y.GA, 0);
        }
        int irtM = -1, gazY = -1; string Irtifa() { int m = Mathf.RoundToInt(D.arac.irtifa), g = D.arac.jet && D.arac.surucu ? Mathf.RoundToInt(D.arac.gaz * 100) : -1; irtM = m; gazY = g; return g >= 0 ? "YÜKSEKLİK " + m + " m · GAZ %" + g : "YÜKSEKLİK " + m + " m"; } // hava51.js H.yazi
        Dugum Lastikler() { bool kisa = H.Y.Boy <= 380; float w = kisa ? 32 : 36; lastik = D.arac.patlakLastik; return Dugum.Sutun(new Dugum().En(w).Boy(w * 49 / 36).Cizim(LastikCiz)).Diz(Hiza.Orta).En(kisa ? 40 : 42).Ic(3, 3, 4, 3).Kose(6).Zemin("rgba(8,10,12,.42)").Mutlak(float.NaN, float.NaN, 22, Mathf.Max(6, H.Y.GS * .65f)); }
        void LastikCiz(Dugum d, SekilAgi A, float px)
        {
            float k = Mathf.Min(d.w / 40, d.h / 54); K.Bas(A, (d.w - 40 * k) / 2, (d.h - 54 * k) / 2, k, px); var T = D.arac.tekerler; bool mt = D.arac.tur == "motor"; float gx = .01f, gz = .01f; int n = 0; foreach (var t in T) { gx = Mathf.Max(gx, Mathf.Abs(t.x)); gz = Mathf.Max(gz, Mathf.Abs(t.y)); } for (int i = 0; i < T.Length; i++) if ((D.arac.patlakLastik >> i & 1) != 0) n++;
            for (int i = 0; i < T.Length; i++) { float x = mt ? 20 : 20 - Mathf.Sign(T[i].x) * 11.5f * Mathf.Min(1, Mathf.Abs(T[i].x) / gx + .001f), y = 27 - T[i].y / gz * (mt ? 17 : 14); bool p = (D.arac.patlakLastik >> i & 1) != 0; Yastik(x - 3, y - 5.4f, 6, 10.8f, 2, p ? "#fff" : "#15191c"); Yastik(x - 2.6f, y - 5, 5.2f, 10, 1.8f, p ? "#ff2d20" : "#dfe5e9"); }
            Renk g = n >= 2 ? "#ffb3ab" : "rgba(236,240,243,.92)", c = "#2b3338"; if (mt) { K.Cokgen(s_Motor, g, 20, 26); K.Cizgi(12.5f, 17.5f, 27.5f, 17.5f, 1.6f, c, true); } else { K.Cokgen(s_Govde, g, 20, 26); K.Cokgen(s_On, c, 20, 22); K.Cokgen(s_Arka, c, 20, 42); }
        }
        static readonly float[] s_Motor = { 18, 15, 22, 15, 23.5f, 24, 22.5f, 37, 17.5f, 37, 16.5f, 24 }, s_Govde = { 13, 9, 13.9f, 6, 16.2f, 4.2f, 20, 3.5f, 23.8f, 4.2f, 26.1f, 6, 27, 9, 28, 21, 28, 43, 27.2f, 46.8f, 25, 49, 15, 49, 12.8f, 46.8f, 12, 43, 12, 21 }, s_On = { 14.5f, 20, 17, 18.9f, 20, 18.5f, 23, 18.9f, 25.5f, 20, 24.2f, 25, 15.8f, 25 }, s_Arka = { 15.8f, 40, 24.2f, 40, 25.4f, 44, 20, 45, 14.6f, 44 };
        void Yastik(float x, float y, float w, float h, float r, Renk c) { K.Dik(x, y + r, w, h - 2 * r, c); K.Dik(x + r, y, w - 2 * r, r, c); K.Dik(x + r, y + h - r, w - 2 * r, r, c); K.Daire(x + r, y + r, r, c); K.Daire(x + w - r, y + r, r, c); K.Daire(x + r, y + h - r, r, c); K.Daire(x + w - r, y + h - r, r, c); }

        public override void Kare(float dt)
        {
            if (dt > 0 && imza != Imza()) { Yenile(); return; } if (!acik) return;
            if (H.AracDuzenleniyor) return; for (int i = 0; i < L.Length; i++) { var g = L[i]; if (g == null) continue; if (g.acik == null) { float d = H.Surus != null ? H.Surus.DireksiyonYeri : 0; if (Mathf.Abs(d - sonDir) > .004f) { sonDir = d; g.simge.CizimYenile(); } continue; } bool b = g.d.basili || g.d.id == "aOto" && D.arac.otoHiz || g.d.id == "aTurbo" && D.arac.turbo; int v = b ? 1 : 0; if (v == g.son) continue; g.son = v; g.acik.Gorun(b); g.simge.RenkKoy(b ? "#ffc233" : "#fff"); }
            if (hiz == null) return; var a = D.arac; int h = Mathf.RoundToInt(Mathf.Abs(a.hizKmS)); if (h != sonHiz) { sonHiz = h; hiz.YaziKoy(Sayilar.Al(h)); } float c = Mathf.Clamp01(a.can); if (Mathf.Abs(c - sonCan) > .004f && can != null) { sonCan = c; can.EnKoy((a.surucu ? 62 : 40) * c); can.BoyaKoy(c < .3f ? "#ff5a3c" : "#e9e6da"); }
            if (irt != null && (Mathf.RoundToInt(a.irtifa) != irtM || gazY >= 0 && Mathf.RoundToInt(a.gaz * 100) != gazY)) irt.YaziKoy(Irtifa());
        }
    }

    /// <summary>Tank topu ve taret (#topH), kasadaki taramalı (#mgK, #mgN), havan (#hvH) ve obüs (#obH) göstergeleri.</summary>
    public sealed class AgirSilahEkrani : HudEkrani
    {
        public override int Kat => -9; const string Golge = "0 1px 2px #000"; readonly Kalem K = new Kalem(); int tur = -1; Dugum namlu, mermi, cubuk, alt, mg, mgSim, mgCub, mgAd, mgN, isr, isrYz, uz, yk, dur; string sM, sA; int iU = -99999, iY, iN = -99999, iS = -99999; float sC = -1, dK = -999, dE = -999; bool sH, topSifir;
        int Tur() => H.Izle || H.MacBitti || H.Revirde || H.Duzenleniyor ? 0 : D.havan.var ? D.havan.obus ? D.havan.rol == 1 ? 6 : D.havan.durbunde ? 5 : 4 : 3 : D.taramali.var ? 2 : D.top.var ? 1 : 0;

        public override Dugum Ciz()
        {
            tur = Tur(); namlu = mermi = cubuk = alt = mg = mgSim = mgCub = mgAd = mgN = isr = isrYz = uz = yk = dur = null; sM = sA = null; iU = iN = iS = -99999; iY = -99999; sC = -1; dK = dE = -999; var y = Yuzey(); switch (tur) { case 1: Top(y); break; case 2: Mg(y); break; case 3: Havan(y, false); break; case 4: case 5: case 6: Havan(y, true); break; } return y;
        }
        // ---- tank topu: ortada nişan, namlunun gerçekten baktığı yerde halka, altta doldurma çubuğu
        void Top(Dugum y)
        {
            float cx = H.Y.En / 2, cy = H.Y.Boy / 2; if (!H.K.nisan) y.Ekle(Dugum.Sim("top_nisan", 92, "rgba(255,255,255,.82)").Mutlak(cy - 46, float.NaN, float.NaN, cx - 46)); y.Ekle(namlu = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).Kare(22).Kose(11).Kenar(2, "#ff6a4a").Golge("0 0 2px rgba(0,0,0,.9)"));
            y.Ekle(Dugum.Sutun(mermi = Dugum.Yaz("", 16, Tip.C7, "#fff").Tek().YOrta().Ara(.4f).Lh(1).YGolge(Golge).Kendi(Hiza.Esnet), new Dugum().En(112).Boy(5).Kose(2).Kirp().Kenar(1, "rgba(255,255,255,.35)").Zemin("rgba(0,0,0,.5)").Ekle(cubuk = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#ffb52e")), alt = Dugum.Yaz("", 12, Tip.C6, "#ffe9b8").Tek().YOrta().Lh(1).YGolge(Golge).Kendi(Hiza.Esnet)).Diz(Hiza.Orta).Bosluk(4).En(220).Mutlak(H.K.nisan ? cy + H.Y.Boy * .21f : cy + 62, float.NaN, float.NaN, cx - 110)); topSifir = H.K.nisan;
        }
        // ---- kasadaki taramalı
        void Mg(Dugum y)
        {
            float w = 158, h = 46; mgAd = Dugum.Yaz("ŞERİT DEĞİŞİYOR", 13, Tip.C6, "#ffe9b8").Tek().YOrta().Lh(1).YGolge(Golge).Mutlak(-19, 0, float.NaN, 0); mgAd.sonuk = true; mgCub = new Dugum { sonuk = true }.Mutlak(float.NaN, float.NaN, 0, 0).Boy(3).Zemin("#e2c65c");
            y.Ekle(mg = Kutu((H.Y.En - w) / 2, H.Y.Boy - H.Y.GA - 20 - h, w, h).Kose(3).Kenar(1.5f, "rgba(226,198,92,.85)").Zemin("linear-gradient(180deg,rgba(18,20,24,.52),rgba(18,20,24,.72))").Ekle(mgSim = Dugum.Sim("mg_k", 112, "#fff").Mutlak(5 - 41, 7, float.NaN, float.NaN), mermi = Dugum.Yaz("", 19, Tip.C7, "#fff").Tek().Lh(1).YGolge(Golge).Mutlak(float.NaN, float.NaN, 5, 8), mgCub, mgAd)); if (!H.K.nisan && !D.taramali.nisanda) y.Ekle(mgN = Dugum.Sim("mg_n", 54, "#fff").Mutlak(H.Y.Boy / 2 - 27, float.NaN, float.NaN, H.Y.En / 2 - 27)); topSifir = H.K.nisan || D.taramali.nisanda;
        }
        // ---- havan ve obüs: işaretin uzaklığı, mermi, doldurma
        void Havan(Dugum y, bool ob)
        {
            if (tur == 5) { y.Ekle(dur = new Dugum().Dolu().Cizim(DurbunCiz)); Olcek_(y); } float b = ob ? 19 : 22; isr = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).En(90).Boy(32).Ekle(isrYz = Dugum.Yaz("", b, Tip.C7, "#fff").Tek().YOrta().Lh(ob ? 20 / 19f : 1).YGolge(Golge).Mutlak(0, 0, float.NaN, 0), new Dugum().Mutlak(b + 3, float.NaN, float.NaN, 39).En(12).Boy(8).Cizim(OkCiz)); y.Ekle(isr);
            Dugum Yz(string t, float f, float lh, string r, Tip tip) => Dugum.Yaz(t, f, tip, r).Tek().Lh(lh / f).YGolge(Golge); var yol = new Dugum().Boy(4).Dis(5, 0, 0, 0).Kirp().Zemin("rgba(255,255,255,.2)").Ekle(cubuk = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#f4d27a")); alt = yol; Dugum k;
            if (ob) { Dugum St(ref Dugum n, string t) => Dugum.Sutun(n = Yz("", 21, 23, "#fff", Tip.C7).YOrta().EnAz(52), Yz(t, 13, 14, "#e2d9c0", Tip.C6).YOrta()); k = Dugum.Sutun(Dugum.Satir(St(ref uz, "Mesafe"), St(ref yk, "Yükseliş"), St(ref mermi, "Mermi")).Bosluk(18), yol).Ic(5, 14, 7, 14); }
            else k = Dugum.Sutun(Dugum.Satir(uz = Yz("", 23, 25, "#fff", Tip.C7), Dugum.Bos(), mermi = Yz("", 23, 25, "#fff", Tip.C7).YSag()).Bosluk(16), Dugum.Satir(Yz("Uzaklık", 13, 14, "#e2d9c0", Tip.C6), Dugum.Bos(), Yz("Mermi", 13, 14, "#e2d9c0", Tip.C6)), yol).EnAz(H.Y.En <= 820 ? 160 : 178).Ic(6, 14, 8, 14);
            y.Ekle(Dugum.Satir(k.Zemin("rgba(16,18,16,.66)").KenarA(3, "#d9a441")).Dagit(Dagit.Orta).Mutlak(float.NaN, 0, (ob ? 12 : 16) + H.Y.GA, 0));
        }
        static readonly float[] s_Ok = { 0, 0, 12, 0, 6, 8 }; void OkCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 0, 0, 1, px); K.Cokgen(s_Ok, "#ff3a2a", 6, 3); }

        // ---- obüs dürbünü (obus56.js durbun): yuvarlak karartma, artı, derece taksimatı, üstte dönen yön şeridi
        void DurbunCiz(Dugum d, SekilAgi A, float px)
        {
            float W = d.w, He = d.h, R = Mathf.Max(He * .62f, W * .4f), g = He / Mathf.Max(2, H.KameraFov); K.Bas(A, W / 2, He / 2, 1, px); Renk koyu = "rgba(10,10,8,.92)"; const int N = 64; int i0 = A.nokta.Count; float en = Mathf.Sqrt(W * W + He * He); // karartma halkaları: R*.8 saydam, ortası yarı, R*1.06 siyah
            float[] r = { R * .8f, R * .943f, R * 1.06f, en }; Renk[] c = { "rgba(6,6,4,0)", "rgba(6,6,4,.55)", "rgba(4,4,3,.985)", "rgba(4,4,3,.985)" }; for (int j = 0; j <= N; j++) { float a = j * Mathf.PI * 2 / N, s = Mathf.Sin(a), k = Mathf.Cos(a); for (int q = 0; q < 4; q++) A.N(W / 2 + k * r[q], He / 2 + s * r[q], c[q]); } for (int j = 0; j < N; j++) for (int q = 0; q < 3; q++) { int a = i0 + j * 4 + q, b = a + 4; A.U(a, a + 1, b); A.U(a + 1, b + 1, b); }
            K.Dik(-W / 2, -He / 2, W, He, "rgba(70,52,24,.07)"); K.Dik(-.6f, -He / 2, 1.2f, He, koyu); K.Dik(-R, -.6f, 2 * R, 1.2f, koyu); K.Dik(-3, Mathf.Max(-He / 2, -R), 6, R * .3f, koyu); K.Dik(-R, -3, R * .3f, 6, koyu); K.Dik(R * .7f, -3, R * .3f, 6, koyu);
            int nx = Mathf.FloorToInt(R * .68f / g); for (int i = 1; i <= nx * 2; i++) { float x = i * .5f * g, u = i % 2 != 0 ? 5 : i % 10 != 0 ? 9 : 14; K.Dik(-x - .6f, 0, 1.2f, u, koyu); K.Dik(x - .6f, 0, 1.2f, u, koyu); } int ny = Mathf.FloorToInt(He * .36f / g) * 2; for (int i = 1; i <= ny; i++) { float q = i * .5f * g, u = i % 2 != 0 ? 4 : i % 10 != 0 ? 7 : 12; K.Dik(-u, -q - .6f, 2 * u, 1.2f, koyu); K.Dik(-u, q - .6f, 2 * u, 1.2f, koyu); }
            float yb = (74 / 414f * He < 60 ? He * .17f : 74) - He / 2, y0 = -D.havan.yon, gen = Mathf.Min(150, R * .5f), Q = 9; Renk f = "rgba(240,226,186,.95)"; K.Dik(-gen, yb - 2, gen * 2, 32, "rgba(12,12,10,.42)"); for (int i = Mathf.CeilToInt(y0 - gen / Q); i <= y0 + gen / Q; i++) { float x = -(i - y0) * Q, u = i % 5 != 0 ? 7 : 13; K.Dik(x - .6f, yb + 28 - u, 1.2f, u, f); } K.Dik(-1, yb + 13, 2, 17, "#ff4a34");
        }

        readonly Dugum[] serit = new Dugum[7]; Dugum No(int n, float x, float y, string r, bool orta) => Dugum.Yaz(Sayilar.Al(n), 12, Tip.C6, r).Tek().Lh(1).YOrta().Mutlak(y, float.NaN, float.NaN, orta ? x - 20 : x).En(orta ? 40 : 20);
        void Olcek_(Dugum y) { float W = H.Y.En, He = H.Y.Boy, R = Mathf.Max(He * .62f, W * .4f), g = He / Mathf.Max(2, H.KameraFov); for (int i = 5; i <= Mathf.FloorToInt(R * .68f / g); i += 5) y.Ekle(No(i, W / 2 - i * g, He / 2 + 16, "#0a0a08", true), No(i, W / 2 + i * g, He / 2 + 16, "#0a0a08", true)); for (int i = 5; i <= Mathf.FloorToInt(He * .36f / g); i += 5) y.Ekle(No(i, W / 2 + 16, He / 2 - i * g - 6, "#0a0a08", false), No(i, W / 2 + 16, He / 2 + i * g - 6, "#0a0a08", false)); for (int i = 0; i < 7; i++) y.Ekle(serit[i] = No(0, 0, 74 / 414f * He < 60 ? He * .17f : 74, "rgba(240,226,186,.95)", true)); }
        void SeritKare() { float y0 = -D.havan.yon, gen = Mathf.Min(150, Mathf.Max(H.Y.Boy * .62f, H.Y.En * .4f) * .5f), yb = 74 / 414f * H.Y.Boy < 60 ? H.Y.Boy * .17f : 74; int a = Mathf.CeilToInt((y0 - gen / 9) / 5) * 5; for (int i = 0; i < 7; i++) { int n = a + i * 5; bool v = n <= y0 + gen / 9; serit[i].Gorun(v); if (!v) continue; serit[i].YaziKoy(Sayilar.Al(((180 - n) % 360 + 360) % 360)); serit[i].YerKoy(H.Y.En / 2 - (n - y0) * 9 - 20, yb); } }

        public override void Kare(float dt)
        {
            if (dt > 0 && (tur != Tur() || (tur == 1 && topSifir != H.K.nisan) || tur == 2 && topSifir != (H.K.nisan || D.taramali.nisanda))) { Yenile(); return; } if (tur <= 0) return;
            if (tur == 1)
            {
                var t = D.top; if (iN != t.mermi * 2 + (t.top ? 1 : 0)) { iN = t.mermi * 2 + (t.top ? 1 : 0); mermi.YaziKoy((t.top ? "TOP " : "MAKİNELİ ") + t.mermi); } Cub(t.dolum, 110); int k = t.top ? t.mermi <= 0 ? -1 : Mathf.CeilToInt(t.kalanSn * 10 - .01f) : t.donmez ? -2 : -3; if (k != iS) { iS = k; alt.YaziKoy(k == -1 ? "MERMİ YOK" : k > 0 ? "DOLDURULUYOR " + k / 10 + "," + k % 10 + " sn" : k == 0 ? "ATEŞE HAZIR" : k == -2 ? "NAMLU BU YÖNE DÖNMEZ" : ""); }
                if (t.hazir != sH || dt <= 0) { sH = t.hazir; Renk r = sH ? "#8fe06a" : "#ff6a4a"; cubuk.BoyaKoy(sH ? "#8fe06a" : "#ffb52e"); namlu.kenarRenkU = namlu.kenarRenkR = namlu.kenarRenkA = namlu.kenarRenkS = r; namlu.Tazele(); } bool g = H.Ekrana(t.namlu, out float x, out float y); namlu.Gorun(g); if (g) namlu.YerKoy(x - 11, y - 11);
            }
            else if (tur == 2) { var t = D.taramali; if (t.mermi != iN) { iN = t.mermi; mermi.YaziKoy(Sayilar.Al(t.mermi)); mermi.RenkKoy(t.mermi <= 40 ? "#ff8a6a" : "#fff"); } bool dol = t.dolum >= 0; if (dol != sH || dt <= 0) { sH = dol; mgCub.Gorun(dol); mgAd.Gorun(dol); mgSim.RenkKoy(dol ? "rgba(255,255,255,.45)" : "#fff"); } if (dol) { cubuk = mgCub; Cub(t.dolum, 155); } }
            else
            {
                var h = D.havan; int u = Mathf.RoundToInt(h.uzaklik); if (u != iU) { iU = u; string m = Sayilar.Metre(u); uz.YaziKoy(m); isrYz.YaziKoy(m); } int n = h.mermi * 4096 + h.enCok; if (n != iN) { iN = n; mermi.YaziKoy(h.mermi + " / " + h.enCok); } if (yk != null) { int e = Mathf.RoundToInt(h.yukselis * 10); if (e != iY) { iY = e; yk.YaziKoy((e / 10f).ToString("0.0", Kit.Tr) + "°"); } } if (alt.w > 0) Cub(h.dolum, alt.w); if (h.hazir != sH || dt <= 0) { sH = h.hazir; cubuk.BoyaKoy(sH ? "#7fd07a" : "#f4d27a"); }
                bool g = h.isaretVar && tur != 6 && H.Ekrana(h.isaret, out _, out _); if (g) { H.Ekrana(h.isaret, out float x, out float y); bool ob = tur >= 4; if (ob && tur == 5) { x = H.Y.En / 2; y = Mathf.Clamp(y, 74, H.Y.Boy - 96); } x = Mathf.Clamp(x, ob ? 40 : 60, H.Y.En - (ob ? 40 : 60)); y = Mathf.Clamp(y, ob ? 40 : 74, H.Y.Boy - (ob ? 96 : 110)); isr.YerKoy(x - 45, y - 34); } isr.Gorun(g); if (dur != null && (Mathf.Abs(Mathf.DeltaAngle(h.yon, dK)) > .05f || Mathf.Abs(h.yukselis - dE) > .05f)) { dK = h.yon; dE = h.yukselis; dur.CizimYenile(); SeritKare(); }
            }
        }
        void Cub(float o, float w) { o = Mathf.Clamp01(o); if (Mathf.Abs(o - sC) < .004f) return; sC = o; cubuk.EnKoy(w * o); }
    }
}
