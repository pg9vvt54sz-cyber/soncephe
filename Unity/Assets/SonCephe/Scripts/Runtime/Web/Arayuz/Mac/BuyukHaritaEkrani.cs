using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Ekranın sağ yarısındaki büyük harita (web/harita.js): solda oyun sürer. Açılınca bütün bölge görünür; iki parmak, + / − ve çubukla yakınlaşır, sürükleme yoktur. Dokununca takım renginde işaret konur, kendi işaretine dokununca kalkar.
    /// </summary>
    public sealed class BuyukHaritaEkrani : HudEkrani
    {
        const int Kare_ = 8; public override int Kat => -5; float zoom = 1, cx, cz, W = 332; bool oto, isr = true, simge = true, lej; Dugum resim, ust, topuz, cubuk; readonly HaritaCizimi C = new HaritaCizimi(); readonly Kalem K = new Kalem(); readonly YaziHavuzu Y_ = new YaziHavuzu(56), I = new YaziHavuzu(16); float birik; int tkS = -1, tkSay = -1; bool isaretVar; HaritaBilgisi son;
        float yarX = 50, yarZ = 50; float EnCok => yarX > 2000 ? 24 : yarX > 700 ? 10 : 6; float OlX => W / (2 * yarX) * zoom; float OlZ => W / (2 * yarZ) * zoom;
        public static float HaritaBoyu(ArayuzYonetici y) => Mathf.Min(y.Boy - 58, y.En * .56f - 50);
        /// <summary>Panelin sol kenarı (px): ortadaki yazılar ona göre kayar.</summary>
        public static float Sol(MacHud h) => h.Y.En - HaritaBoyu(h.Y) - 62 - Mathf.Max(6, h.Y.GR);
        GorevPaneli rp; public override void Acildi() { lej = H.Yerel.Oku("hrtLej", "1") == "1"; rp = new GorevPaneli(H, "fmrp"); rp.Ac(); }
        public override void Kapandi() { if (rp != null) rp.Kapat(); }

        // ---------------------------------------------------------------- çevirme (harita.js dunya, ekran, sinirla, yakin)
        void Sinirla() { float gx = Mathf.Max(0, yarX - W / 2 / OlX), gz = Mathf.Max(0, yarZ - W / 2 / OlZ); cx = Mathf.Clamp(cx, -gx, gx); cz = Mathf.Clamp(cz, -gz, gz); }
        Vector2 Dunya(float X, float Y) => new Vector2(cx + (X - W / 2) / OlX, cz + (Y - W / 2) / OlZ);
        bool Benim(out Vector2 p) { var v = H.GorusYeri; p = new Vector2(-v.x, v.z); return Mathf.Abs(p.y) <= yarZ * 1.02f && Mathf.Abs(p.x) <= yarX * 1.02f; }
        /// <summary>(X, Y) noktasındaki yer sabit kalarak yakınlaşır.</summary>
        void Yakin(float z, float X, float Y, Vector2 d) { zoom = Mathf.Clamp(z, 1, EnCok); var e = Dunya(X, Y); cz += d.y - e.y; cx += d.x - e.x; Sinirla(); Yaz(); }
        void Dugme(float k) { bool ben = Benim(out var p); Yakin(zoom * k, W / 2, W / 2, zoom <= 1.01f && ben ? p : Dunya(W / 2, W / 2)); }
        /// <summary>İki parmakla yakınlaştırma: MacArayuzu parmakları harita düğümünün pikselinde verir. İlk çağrıda oran 1 olur.</summary>
        public void IkiParmak(float X, float Y, float oran, bool basladi) { if (basladi) { kisZ = zoom; kisD = Dunya(X, Y); kisX = X; kisY = Y; dok = false; } Yakin(kisZ * oran, kisX, kisY, kisD); }
        float kisZ, kisX, kisY; Vector2 kisD; bool dok; Vector2 dok0;
        /// <summary>Fare tekerleği.</summary>
        public void Teker(float adim) => Dugme(Mathf.Exp(adim * .16f));
        /// <summary>Harita karesinin sol üstü ve boyu (px).</summary>
        public Rect HaritaAlani => new Rect(Sol(H) + 8, (H.Y.Boy - (W + 46)) / 2 + 2, W, W);

        void Dokun(Cekme e)
        {
            if (e.basladi) { dok = true; dok0 = new Vector2(e.x, e.y); return; } if (dok && (new Vector2(e.x, e.y) - dok0).sqrMagnitude > 144) dok = false; if (e.bitti && dok) { dok = false; Isaretle(e.x, e.y); }
        }
        internal void Isaretle(float X, float Y)
        {
            var d = Dunya(X, Y); if (Mathf.Abs(d.x) > yarX || Mathf.Abs(d.y) > yarZ) return; var gh = D.gemi.var ? D.gemi.haritaHedef : null; if (gh != null && gh(new Vector3(-d.x, 0, d.y))) { H.IsaretKoy(new Vector3(-Mathf.Round(d.x), 0, Mathf.Round(d.y))); Kirli(); return; } /* gemide: toplar oraya döner ve atar */ var m = H.Isaretim; if (m.HasValue) { float ex = W / 2 + (-m.Value.x - cx) * OlX - X, ey = W / 2 + (m.Value.z - cz) * OlZ - 10 - Y; if (ex * ex + ey * ey < 484) { H.IsaretKoy(null); Kirli(); return; } }
            if (!isr) { H.Y.Uyari("İşaret koyma kapalı: alttaki işaret butonuyla aç"); return; } H.IsaretKoy(new Vector3(-Mathf.Round(d.x), 0, Mathf.Round(d.y))); Kirli();
        }
        // takım arkadaşının işareti: her basışta sıradaki arkadaşınki benim olur
        readonly List<MacUyesi> tk = new List<MacUyesi>(); List<MacUyesi> TakimIsr() { tk.Clear(); var M = H.M; if (M == null) return tk; foreach (var u in M.Uyeler) if (u.No != M.Ben && u.Isaret.HasValue) tk.Add(u); return tk; }
        void Takimdan() { var L = TakimIsr(); if (L.Count == 0) return; tkS = (tkS + 1) % L.Count; var k = L[tkS]; H.IsaretKoy(new Vector3(k.Isaret.Value.x, 0, k.Isaret.Value.z)); H.Y.Uyari(k.TakimNo + " numaranın işareti alındı"); Kirli(); }
        void Kirli() { isaretVar = H.Isaretim.HasValue; Yenile(); }

        // ---------------------------------------------------------------- görünüm
        Dugum Dg(string simge, float boy, float s, Action a, string ad, string renk = "#fff", bool etkin = true) { var d = Dugum.Satir(Dugum.Sim(simge, s, etkin ? renk : "rgba(255,255,255,.3)")).Ortala().Boy(boy).Ad(ad); return etkin ? d.Tikla(a) : d; }
        public override Dugum Ciz()
        {
            son = H.HD.harita; if (son != null) { yarX = son.YariX; yarZ = son.yariZ; } W = HaritaBoyu(H.Y); Sinirla(); isaretVar = H.Isaretim.HasValue; tkSay = TakimIsr().Count; birik = 1;
            var r = HaritaAlani; float sol = Sol(H); var p = Kutu(sol, 0, H.Y.En - sol, H.Y.Boy).Zemin("linear-gradient(90deg,rgba(13,16,19,.86),rgba(13,16,19,.95) 12%)").KenarS(1, "rgba(255,255,255,.16)").Tikla(() => { }, true);
            var h = Kutu(r.x - sol, r.y, W, W).Zemin("#232a22").Kirp().Cek(Dokun).Ad("fm").Ekle(resim = son != null && son.resim != null ? new Dugum { resim = son.resim, sigdir = Sigdir.Doldur, kesit = new float[] { 0, 0, 1, 1 } }.Dolu() : null, ust = new Dugum().Dolu().Cizim(Ust).Onden()); I.Kur(h, "0 0 2px rgba(0,0,0,.75),0 0 1.2px rgba(0,0,0,.75)"); Y_.Kur(h); if (lej) h.Ekle(Lejant());
            float x = r.xMax - sol + 4, w = 44; var s = Dugum.Sutun(Dg("hr_kapat", 46, 28, Kapat, "fmKapat"), Dg("hr_tum", 40, 24, () => { oto = false; zoom = 1; cx = cz = 0; Yenile(); }, "fmTum"), Dugum.Satir(Dugum.Yaz("+", 30, Tip.C6, "#fff").Lh(1)).Ortala().Boy(32).Ad("fmArti").Tikla(() => Dugme(1.6f)), cubuk = new Dugum().Esne().Cek(Cubuk).Ad("fmCub").Ekle(new Dugum().Mutlak(4, float.NaN, 4, w / 2 - 1).En(2).Zemin("rgba(255,255,255,.5)"), topuz = new Dugum().Mutlak(0, float.NaN, float.NaN, w / 2 - 11).En(22).Boy(10).Kose(2).Zemin("#fff").Golge("0 1px 4px rgba(0,0,0,.7)")),
                Dugum.Satir(Dugum.Yaz("−", 30, Tip.C6, "#fff").Lh(1)).Ortala().Boy(32).Ad("fmEksi").Tikla(() => Dugme(1 / 1.6f)), Dugum.Satir(Dugum.Yaz("OTO", 15, Tip.C7, oto ? "#f0b232" : "#dfe4e8").Tek().Lh(1).Ara(.45f)).Ortala().Boy(30).Dis(4, 3, 2, 3).Kenar(2, oto ? "#f0b232" : "rgba(255,255,255,.55)").Ad("fmOto").Tikla(() => { oto = !oto; if (oto && zoom <= 1.01f) zoom = Mathf.Min(4, EnCok); Yenile(); }),
                Dg("hr_ben", 40, 24, Ortala, "fmBen")).Mutlak(r.y, float.NaN, float.NaN, x).En(w).Boy(W + 42);
            var ok = new Dugum().Cizim((d, A, px) => { const float o = 17 / 24f; K.Bas(A, 0, 0, o, px); K.Cizgi(5, 9, 12, 16, 2.4f, "#f0b232", true); K.Cizgi(12, 16, 19, 9, 2.4f, "#f0b232", true); }).Kare(17).Don(lej ? 0 : -90); Dugum Grup(params Dugum[] c) => Dugum.Satir(c).Boy(36).Zemin("rgba(30,35,40,.92)"); Dugum Ayrac(Dugum d) => d.Ekle(new Dugum().Mutlak(10, float.NaN, 10, 0).En(1).Zemin("rgba(255,255,255,.35)"));
            var a = Dugum.Satir(Grup(Dugum.Satir(Dugum.Yaz("Açıklama", 16, Tip.C7, "#f0b232").Tek().Lh(1), ok).Diz(Hiza.Orta).Bosluk(8).Ic(0, 10, 0, 12).Boy(36).Ad("fmLejB").Tikla(() => { lej = !lej; H.Yerel.Yaz("hrtLej", lej ? "1" : "0"); Yenile(); }), Ayrac(Dg("hr_goz", 36, 24, () => { simge = !simge; Yenile(); }, "fmGoz", simge ? "#fff" : "#9aa3ab").En(48).Ekle(simge ? null : new Dugum().Cizim((d, A, px) => { K.Bas(A, 0, 0, 1, px); K.Cizgi(4, 4, 20, 20, 1.8f, "#9aa3ab", true); }).Mutlak(6, float.NaN, float.NaN, 12).Kare(24)))), Dugum.Bos(),
                Grup(Dg("hr_isr", 36, 24, () => { isr = !isr; Yenile(); }, "fmIsr", isr ? "#f5a81c" : "#fff").En(48), Ayrac(Dg("hr_tk", 36, 24, Takimdan, "fmTk", "#fff", tkSay > 0).En(48)), Ayrac(Dg("hr_sil", 36, 24, () => { H.IsaretKoy(null); Kirli(); }, "fmSil", "#fff", isaretVar).En(48)))).Mutlak(r.yMax + 6, float.NaN, float.NaN, r.x - sol).En(W);
            return Yuzey(p.Ekle(h, s, a), rp.Ciz(sol - 6, r.y, W + 42));
        }
        void Ortala() { if (!Benim(out var p)) { H.Y.Uyari("Bekleme alanındasın: maç başlayınca yerin görünür"); return; } zoom = zoom <= 1.01f ? Mathf.Min(4, EnCok) : zoom; cx = p.x; cz = p.y; Sinirla(); Yaz(); }
        Vector2 cubD; void Cubuk(Cekme e) { if (e.basladi) { bool ben = Benim(out var p); cubD = zoom <= 1.01f && ben ? p : Dunya(W / 2, W / 2); } float o = 1 - Mathf.Clamp01((e.y - 8) / Mathf.Max(1, e.boy - 16)); Yakin(Mathf.Pow(EnCok, o), W / 2, W / 2, cubD); }

        Dugum Lejant()
        {
            var L = Dugum.Sutun().Bosluk(1).Ic(5, 12, 5, 7).Zemin("linear-gradient(90deg,rgba(10,13,16,.66),rgba(10,13,16,.4) 75%,rgba(10,13,16,0))").Mutlak(float.NaN, float.NaN, 0, 0);
            void S(string ad, float w, float hh, Func<Dugum, Dugum> f) => L.Ekle(Dugum.Satir(new Dugum().En(16).Boy(14).Kucul(0).Ekle(f(new Dugum()).Mutlak((14 - hh) / 2, float.NaN, float.NaN, (16 - w) / 2).En(w).Boy(hh)), Dugum.Yaz(ad, 12, Tip.C6, "#fff").Tek().Lh(16 / 12f).YGolge("0 1px 2px #000")).Bosluk(7).Diz(Hiza.Orta));
            if (H.Arena) S("Sen ve takımın", 13, 13, d => d.Zemin("#f2c230").Kenar(2, "#fff").Kose(6.5f));
            else { S("Uçak yolu", 16, 2.5f, d => d.Zemin("#fff").Golge("0 0 0 1px rgba(0,0,0,.6)")); S("Güvenli alan", 12, 12, d => d.Kenar(2, "#fff").Kose(6)); S("Kırmızı bölge", 12, 12, d => d.Zemin("rgba(255,45,30,.55)").Kenar(1.5f, "#ff4a36").Kose(6)); S("Yardım sandığı", 12, 11, d => d.Zemin("linear-gradient(#2f6fc8 45%,#c93a2c 45%)").Kenar(1, "#fff")); }
            S("İşaret", 10, 10, d => d.Zemin("#f2c230").Kenar(1, "#111").Kose(5, 5, 5, 0).Don(-45)); return L;
        }

        // ---------------------------------------------------------------- çizim
        void Yaz() { if (ust == null || !Acik) return; if (resim != null) { var k = resim.kesit; k[2] = 1 / zoom; k[3] = 1 / zoom; k[0] = cx / (2 * yarX) + .5f - k[2] / 2; k[1] = cz / (2 * yarZ) + .5f - k[3] / 2; resim.Tazele(); } ust.CizimYenile(); if (cubuk != null && cubuk.h > 0) { float o = Mathf.Log(zoom) / Mathf.Log(EnCok); topuz.YerKoy(topuz.x, 8 + (cubuk.h - 16) * (1 - o) - 5); } }
        void Ust(Dugum d, SekilAgi A, float px)
        {
            K.Bas(A, W / 2, W / 2, 1, px); float w = W / 2, ax = 2 * yarX / Kare_, az = 2 * yarZ / Kare_; I.Bas(); for (int i = 1; i < Kare_; i++) { float X = (-yarX + i * ax - cx) * OlX, Z = (-yarZ + i * az - cz) * OlZ; if (Mathf.Abs(X) < w) K.Cizgi(X, -w, X, w, 1, "rgba(226,226,150,.34)"); if (Mathf.Abs(Z) < w) K.Cizgi(-w, Z, w, Z, 1, "rgba(226,226,150,.34)"); }
            for (int i = 0; i < Kare_; i++) { if (Orta((-yarX + i * ax - cx) * OlX, (-yarX + (i + 1) * ax - cx) * OlX, w, out float X)) I.Koy(Harf[i], w + X, 9, 10.5f, "rgba(255,255,255,.92)"); if (Orta((-yarZ + i * az - cz) * OlZ, (-yarZ + (i + 1) * az - cz) * OlZ, w, out float Z)) I.Koy(Harf[Kare_ + i], 8, w + Z, 10.5f, "rgba(255,255,255,.92)"); } I.Bit();
            C.simgeler = simge; C.px = cx; C.pz = cz; C.sx = OlX; C.sz = OlZ; C.hw = C.hh = w; C.yazi = Mathf.Max(9, Mathf.Min(16, 13 * OlX)); C.Ciz(H, K, Y_, w, w, 1);
        }
        static readonly string[] Harf = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P" };
        static bool Orta(float a, float b, float s, out float o) { float l = Mathf.Max(a, -s), r = Mathf.Min(b, s); o = (l + r) / 2; return r - l > 11; }
        public override void Kare(float dt)
        {
            if (rp.Kare(dt)) Yenile();
            if (H.HD.harita != son || H.MacBitti) { if (H.MacBitti) Kapat(); else Yenile(); return; } birik += dt; if (birik < 1 / 20f) return; birik = 0; if (H.Isaretim.HasValue != isaretVar || TakimIsr().Count != tkSay) { Kirli(); if (dt > 0) return; } if (oto && Benim(out var p)) { cx = p.x; cz = p.y; Sinirla(); } Yaz();
        }
    }
}
