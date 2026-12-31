using System;
using System.Collections.Generic;
using SonCephe.Web.Oyun;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Kayan öldürme şeridi ve kısa olay satırları (web/serit.js, #feed), ortadaki "ETKİSİZ" şeridi (#srB), kısa yazı (#msg), geri sayım kutusu (#geri), "aldın" satırları (#aldin),
    /// gelen maç içi yazılar (#yazL), hasar kararması (#vig) ve hasarın geldiği yön. Yeni satır gelince ağaç bir kez kurulur; kayma ve solma düğüm taşıyarak yapılır.
    /// </summary>
    public sealed class SeritEkrani : HudEkrani
    {
        const int EnCok = 4; public override int Kat => -6;
        sealed class Satir { public OldurmeSatiri o; public string yazi; public bool ben; public float t, w; public Dugum kok, kok2, parla, zemin; }
        sealed class Alinan { public string ad; public int n; public float bit; public Dugum d; }
        sealed class Yazi { public string ad, metin; public Renk renk; public bool ozel; public float t; public Dugum d; }
        readonly List<Satir> L = new List<Satir>(); readonly List<Alinan> A = new List<Alinan>(); readonly List<Yazi> Z = new List<Yazi>();
        Satir buyuk; Dugum buy, buyEm, msg, geri, geriB, geriS, geriK, vig; readonly Dugum[] yon = new Dugum[4]; readonly float[] yonAci = new float[4], yonT = { -9, -9, -9, -9 }; float msgBit = -1, vigT = -9, buyT = -9; string geriYazi = "", geriAlt = ""; int geriSn = -1; bool aracta, geriVar;

        // ---------------------------------------------------------------- girişler
        public void Mesaj(string yazi, float sn) { msgYazi = yazi ?? ""; msgBit = H.Zaman + Mathf.Max(.1f, sn); if (msg != null) { msg.YaziKoy(msgYazi); MsgYer(); msg.Gorun(msgYazi.Length > 0); } } string msgYazi = "";
        /// <summary>Soldaki küçük olay satırı (web feed()).</summary>
        public void Olay(string yazi, bool ben = false) => Ekle(new Satir { yazi = yazi, ben = ben });
        public void Oldurme(OldurmeSatiri o)
        {
            foreach (var s in L) if (s.yazi == null && s.o.olen == o.olen && s.o.olduren == o.olduren && s.o.bayiltma == o.bayiltma && H.Zaman - s.t < 1.5f) return; // aynı olay hem ağdan hem durumdan gelebilir
            var y = new Satir { o = o }; Ekle(y); if (o.benOldurdum && !o.bayiltma) { buyuk = y; buyT = H.Zaman; }
        }
        void Ekle(Satir s) { s.t = H.Zaman; L.Add(s); while (L.Count > EnCok) L.RemoveAt(0); Yenile(); }
        public void Alindi(string id, int adet) { string ad = MacHud.EsyaAd(id); var s = A.Count > 0 ? A[A.Count - 1] : null; if (s != null && s.ad == ad && s.bit - H.Zaman > 1.2f) { s.n += adet; s.bit = H.Zaman + 1.6f; } else A.Add(new Alinan { ad = ad, n = adet, bit = H.Zaman + 1.6f }); if (A.Count > 2) A.RemoveAt(0); Yenile(); }
        public void MacYazisi(string ad, string metin, Renk renk, bool ozel) { Z.Add(new Yazi { ad = ad, metin = metin, renk = renk, ozel = ozel, t = H.Zaman }); while (Z.Count > 4) Z.RemoveAt(0); Yenile(); }
        public void Hasar(float yonu) { vigT = H.Zaman; if (float.IsNaN(yonu)) return; int e = 0; for (int i = 1; i < 4; i++) if (yonT[i] < yonT[e]) e = i; yonAci[e] = yonu; yonT[e] = H.Zaman; }
        /// <summary>Ortadaki geri sayım kutusu; sn 0: gizle.</summary>
        public void GeriSay(int sn, string yazi, string alt)
        {
            bool v = sn > 0; if (geriSn == sn && geriYazi == yazi && geriVar == v) return; bool kur = yazi != geriYazi || alt != geriAlt; geriSn = sn; geriYazi = yazi ?? ""; geriAlt = alt ?? ""; if (v != geriVar) { geriVar = v; MsgYer(); } if (geri == null) return; if (kur) { Yenile(); return; } geri.Gorun(v); if (v) geriB.YaziKoy(Sayilar.Al(sn));
        }

        // ---------------------------------------------------------------- çizim
        static Renk R(Color c) => new Renk((int)(c.r * 255), (int)(c.g * 255), (int)(c.b * 255));
        static readonly Renk VarA = "#c9d2da"; static Renk VurguRengi(string desen) { var e = DesenVeri.Efekt(desen); if (e == null || e.renk == null || e.renk.Length == 0) return VarA; return R(e.renk[0]); }
        static string TurSimge(string t) { switch (t) { case "patlama": case "bomba": case "kirmizi": case "heli": return "sr_bomba"; case "bicak": return "sr_bicak"; case "yumruk": return "sr_yumruk"; case "havan": case "obus": return "sr_havan"; case "arac": return "sr_arac"; case "mermi": case "fuze": case "": case null: return null; default: return "sr_alan"; } }
        static Dugum Silah(in OldurmeSatiri o, string desen, float en, float boy, float sim) { string t = TurSimge(o.tur); if (t == null && string.IsNullOrEmpty(o.silah)) t = "sr_alan"; if (t != null) return Dugum.Sim(t, sim); return (o.silah == "Fuzeatar" ? Dugum.Res(MacResim.Silah(o.silah), Sigdir.Icer) : EsyaResim.Desen(o.silah, desen)).En(en).Boy(boy).Kucul(0); }
        static Dugum Bayrak(string u) => string.IsNullOrEmpty(u) ? null : Oge.Bayrak(u, 10);
        static float[] SagKesik(float w, float h) => new[] { 0, 0, w, 0, w - 13, h, 0, h };
        Dugum SatirKur(Satir s)
        {
            if (s.yazi != null) { s.kok2 = Dugum.Yaz(s.yazi, 13, Tip.B7, "#eef0f2").Tek().Lh(17 / 13f).YGolge("0 1px 3px #000").Ic(4, 12, 4, 10).KenarS(3, s.ben ? "#e5483b" : "#f2b632").Zemin("linear-gradient(90deg,rgba(10,14,12,.78),rgba(10,14,12,.42) 78%,rgba(10,14,12,0))").Kendi(Hiza.Bas).Solar(1); return s.kok = Dugum.Satir(s.kok2).Boy(25).Dis(0, 0, 4, 0).Solar(1); }
            var o = s.o; string id = DesenVeri.Efekt(o.desen) != null ? o.desen : ""; var a = VurguRengi(id); Renk ad1 = o.benOldurdum ? "#ffe04a" : o.takimdan ? "#8fe08f" : "#f2f4f5", ad2 = o.benOldum ? "#ffe04a" : "#f2f4f5"; const string g = "0 1px 2px #000,0 0 5px rgba(0,0,0,.9)"; Dugum Ad(string y, Renk r) { var d = Dugum.Yaz(y, 14, Tip.C7).Tek().Lh(1).Ara(.28f).YGolge(g).EnCok(112); d.renk = r; return d; }
            var zem = id.Length > 0 ? EsyaResim.Serit(id) : null; if (zem != null) { zem.Mutlak(0, -50, 0, -50).Saydam(o.bayiltma ? .45f : .92f); s.zemin = zem; }
            s.parla = new Dugum().Mutlak(0, float.NaN, 0, -80).En(64).Zemin("linear-gradient(100deg,rgba(255,255,255,0),rgba(255,255,255," + (id.Length > 0 ? ".62" : ".22") + ") 50%,rgba(255,255,255,0))");
            s.kok = Dugum.Satir(new Dugum().Dolu().Cokgen(SagKesik).Zemin("linear-gradient(90deg,rgba(9,12,15,.86),rgba(9,12,15,.66) 72%,rgba(9,12,15,.1))"), zem, zem != null ? new Dugum().Dolu().Zemin("linear-gradient(90deg,rgba(9,12,15,.28),rgba(9,12,15,0) 38%,rgba(9,12,15,.1) 70%,rgba(9,12,15,.75))") : null, new Dugum().Duz(o.benOldum ? (Renk)"#ff3d30" : a).Mutlak(0, float.NaN, 0, 0).En(4),
                string.IsNullOrEmpty(o.olduren) ? null : Bayrak(o.oldurenUlke), string.IsNullOrEmpty(o.olduren) ? null : Ad(o.olduren, ad1), Dugum.Satir(Silah(o, id, 65, 27, 19)).Ortala().Boy(25).Ic(0, 5).Egik(5.8f).Zemin("rgba(5,7,9,.7)").Kucul(0), o.kafadan ? Dugum.Sim("sr_kafa", 17) : null, o.bayiltma ? Dugum.Sim("sr_bayil", 17, "#ffb0a4") : null, Bayrak(o.olenUlke), Ad(o.olen, ad2), s.parla)
                .Bosluk(7).Diz(Hiza.Orta).Boy(25).Ic(0, 24, 0, 12).Dis(3, 0, 0, 0).Kirp().Kendi(Hiza.Bas).Saydam(o.bayiltma ? .92f : 1).Solar(1); return s.kok;
        }
        Dugum BuyukKur()
        {
            var o = buyuk.o; string id = DesenVeri.Efekt(o.desen) != null ? o.desen : ""; string a = "rgb(" + VurguRengi(id).r + "," + VurguRengi(id).g + "," + VurguRengi(id).b + ")"; var zem = id.Length > 0 ? EsyaResim.Serit(id) : null; bool kisa = H.Y.Boy <= 340; float h = kisa ? 38 : 46;
            float[] K(float w, float b) => new[] { 16, 0, w, 0, w - 16, b, 0, b }; return buy = Dugum.Satir(new Dugum().Dolu().Cokgen(K).Zemin("linear-gradient(90deg,rgba(8,10,13,0),rgba(8,10,13,.82) 16%,rgba(8,10,13,.82) 84%,rgba(8,10,13,0))"), zem != null ? zem.Mutlak(0, 26, 0, 26).Saydam(.8f) : null, zem != null ? new Dugum().Mutlak(0, 26, 0, 26).Zemin("linear-gradient(90deg,rgba(8,10,13,.85),rgba(8,10,13,.05) 22%,rgba(8,10,13,.05) 78%,rgba(8,10,13,.85))") : null, new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(2).Zemin("linear-gradient(90deg,transparent," + a + ",transparent)"),
                Silah(o, id, kisa ? 82 : 100, kisa ? 34 : 42, 30), Dugum.Sutun(Dugum.Satir(Dugum.Yaz("ETKİSİZ", kisa ? 19 : 23, Tip.C7, "#fff").Tek().Italik().Ara(1.4f).Lh(1).YGolge("0 1px 3px #000"), o.kafadan ? Dugum.Sim("sr_kafa", 17) : null).Bosluk(5).Diz(Hiza.Orta), Dugum.Yaz(o.olen, 13, Tip.B7, "#fff").Tek().Lh(1.1f).EnCok(130).YGolge("0 1px 3px #000").Dis(2, 0, 0, 0)), o.sayi > 0 ? buyEm = Dugum.Yaz(Sayilar.Al(o.sayi), kisa ? 30 : 38, Tip.O7, "#ffe04a").Tek().Lh(1).YGolge("0 2px 4px #000") : null)
                .Bosluk(10).Diz(Hiza.Orta).Boy(h).Ic(0, 26, 0, 20).Yer(new Olcu(0, 64), default, default, new Olcu(0, 50)).Otele(-50, 0).Solar(1);
        }
        public override Dugum Ciz()
        {
            aracta = H.Aracta; buy = buyEm = null; foreach (var s in L) s.kok = s.parla = s.zemin = s.kok2 = null; var y = Yuzey();
            vig = new Dugum().Dolu().Golge("inset 0 0 110px rgba(0,0,0,.62)").Solar(0); y.Ekle(vig); for (int i = 0; i < 4; i++) y.Ekle(yon[i] = Kutu(H.Y.En / 2 - 90, H.Y.Boy / 2 - 90, 180, 180).Solar(0).Ekle(new Dugum().Dolu().Cizim(YonCiz)));
            { var f = Dugum.Sutun().Dagit(Dagit.Son).Diz(Hiza.Bas).Mutlak(float.NaN, float.NaN, (aracta ? 266 : 180) + H.Y.GA, (solY = Sol())).EnCok(new Olcu(0, 62)); foreach (var s in L) f.Ekle(SatirKur(s)); y.Ekle(f); }
            if (buyuk != null) y.Ekle(BuyukKur());
            if (A.Count > 0) { var a = Dugum.Sutun().Bosluk(2).Diz(Hiza.Orta).Yer(new Olcu(40 + H.Y.GU), default, default, new Olcu(0, 50)).Otele(-62, 0); foreach (var q in A) a.Ekle(q.d = Dugum.Yaz(13, Tip.C6, "#fff", Dugum.P(q.ad, "#ffce3d", 13, Tip.C7), Dugum.P((q.n > 1 ? " ×" + q.n : "") + " aldın")).Tek().Lh(1).Ic(4, 26).Zemin("linear-gradient(90deg,transparent,rgba(10,13,16,.62) 22%,rgba(10,13,16,.62) 78%,transparent)").Solar(0)); y.Ekle(a); }
            if (Z.Count > 0) { var z = Dugum.Sutun().Bosluk(2).Diz(Hiza.Son).Mutlak((H.Arena ? 76 : 46) + H.Y.GU, 104 + 52 + H.Y.GR).En(Mathf.Min(250, H.Y.En * .28f)); foreach (var q in Z) { string c = q.ozel ? "#e3b8ff" : "rgb(" + q.renk.r + "," + q.renk.g + "," + q.renk.b + ")"; z.Ekle(q.d = Dugum.Yaz(13, Tip.B5, "#eef2f5", Dugum.P(q.ad + " ", c, 13, Tip.B7), Dugum.P(q.metin)).Lh(1.25f).Ic(2, 7, 3, 7).Kose(3).Zemin(q.ozel ? "rgba(66,33,92,.78)" : "rgba(8,11,14,.6)").Solar(1)); } y.Ekle(z); }
            geri = Dugum.Satir(geriB = Dugum.Yaz(Sayilar.Al(Mathf.Max(0, geriSn)), 34, Tip.C7, "#ffc94d").Tek().YOrta().Lh(1).EnAz(42), Dugum.Sutun(geriS = Dugum.Yaz(geriYazi, 14, Tip.C6, "#fff").Tek().Lh(1.15f), geriK = Dugum.Yaz(geriAlt, 11, Tip.B5, "#fff").Lh(1.35f).Saydam(.75f))).Bosluk(10).Diz(Hiza.Orta).Ic(6, 14, 6, 12).KenarS(3, "#ffc94d").Zemin("rgba(12,14,17,.72)").Yer(new Olcu((BuyukAcik ? 8 : 58) + H.Y.GU), default, default, new Olcu(BuyukAcik ? BuyukHaritaEkrani.Sol(H) / 2 + 52 : 0, BuyukAcik ? 0 : 50)).Otele(-50, 0); geri.sonuk = !geriVar;
            msg = Dugum.Yaz(msgYazi, H.Ucus ? 17 : 22, Tip.O7, "#fff").YOrta().Lh(1.2f).YGolge("0 2px 8px #000").Mutlak(0, float.NaN, float.NaN, 0).En(H.Ucus ? H.Y.En * .52f : H.Y.En * .7f); msg.sonuk = msgYazi.Length == 0 || H.Zaman > msgBit; return y.Ekle(geri, msg);
        }
        /// <summary>Öldürme satırları ekranın sol kenarına yapışır; çentik soldaysa hemen yanından başlar. Araçta takım kartlarının sağındadır.</summary>
        float Sol() => aracta ? 118 + H.Y.GS : H.Y.CentikS; float solY;
        bool BuyukAcik => H.Y.Bul<BuyukHaritaEkrani>() != null; bool msgGenis;
        void MsgYer() { if (msg == null) return; float orta = BuyukAcik ? BuyukHaritaEkrani.Sol(H) / 2 : H.Y.En / 2; msg.YerKoy(orta - msg.w / 2, geriVar ? 118 + H.Y.GU : H.Y.Boy * .24f); }
        static readonly Kalem K = new Kalem(); static void YonCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 90, 90, 1, px); K.Yay(0, 0, 78, -Mathf.PI / 2 - .42f, -Mathf.PI / 2 + .42f, 7, "rgba(0,0,0,.35)"); K.Yay(0, 0, 78, -Mathf.PI / 2 - .38f, -Mathf.PI / 2 + .38f, 4.5f, "rgba(255,58,42,.9)"); }

        // ---------------------------------------------------------------- her kare
        static float Cik(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return 1 - (1 - x) * (1 - x) * (1 - x); }
        public override void Kare(float dt)
        {
            if (vig == null) return; if (aracta != H.Aracta || solY != Sol() || msgGenis != BuyukAcik) { msgGenis = BuyukAcik; Yenile(); if (dt > 0) return; } float z = H.Zaman;
            for (int i = L.Count - 1; i >= 0; i--)
            {
                var s = L[i]; float t = z - s.t; if (t > 3.1f) { L.RemoveAt(i); if (s.kok != null) s.kok.Gorun(false); continue; } if (s.kok == null) continue; if (s.w <= 0) s.w = s.kok.w; float g = Cik(0, .42f, t), c = Mathf.Clamp01((t - 2.62f) / .42f); c *= c; s.kok.otePx = 0; float bx = -1.12f * s.kok.w * (1 - g) + 150 * c; if (s.kok.x != bx) { s.kok.x = bx; s.kok.solma = 1 - c; s.kok.Tasi(); }
                if (s.parla != null) { float p = Mathf.Clamp01((t - .3f) / .75f); s.parla.YerKoy(-80 + 500 * (1 - (1 - p) * (1 - p)), 0); } if (s.zemin != null) s.zemin.YerKoy(-50 + (t / 3 - .5f) * .18f * s.kok.w, 0);
            }
            if (buyuk != null) { float t = z - buyT; if (t > 2.1f) { buyuk = null; if (buy != null) buy.Gorun(false); } else if (buy != null) { float g = Cik(0, .38f, t), c = Mathf.Clamp01((t - 1.72f) / .34f); c *= c; buy.x = H.Y.En / 2 - buy.w / 2 - .46f * H.Y.En * (1 - g) + .34f * H.Y.En * c; buy.solma = g * (1 - c); buy.Tasi(); if (buyEm != null) { float e = Mathf.Clamp01((t - .18f) / .4f); buyEm.olcek = 2.4f - 1.4f * Cik(0, 1, e); buyEm.Tasi(); } } }
            if (msg != null) { MsgYer(); msg.Gorun(z < msgBit && msgYazi.Length > 0); }
            for (int i = A.Count - 1; i >= 0; i--) { float k = A[i].bit - z; if (k <= 0) { if (A[i].d != null) A[i].d.Gorun(false); A.RemoveAt(i); } else if (A[i].d != null) A[i].d.SolmaKoy(Mathf.Min((1.6f - k) / .13f, k / .35f)); }
            for (int i = Z.Count - 1; i >= 0; i--) { float t = z - Z[i].t; if (t > 7) { if (Z[i].d != null) Z[i].d.Gorun(false); Z.RemoveAt(i); } else if (Z[i].d != null && !float.IsNaN(Z[i].d.solma)) Z[i].d.SolmaKoy(t / .18f); }
            vig.SolmaKoy(1 - (z - vigT - .22f) / .25f); for (int i = 0; i < 4; i++) { float o = (z - yonT[i]) / 1.1f; if (o >= 1) { yon[i].SolmaKoy(0); continue; } yon[i].donme = Mathf.DeltaAngle(H.KameraYon, yonAci[i]); yon[i].solma = 1 - o * o; yon[i].Tasi(); }
        }
    }
}
