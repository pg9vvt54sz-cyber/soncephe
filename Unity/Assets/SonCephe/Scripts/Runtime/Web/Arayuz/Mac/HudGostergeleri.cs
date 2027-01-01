using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Joystick: daire, oklar, topuz, koş/kilit rozeti (web/cubuk104.js). Parmak daireyi kaydırabilir; hepsi tek düğümle taşınır.</summary>
    public sealed class HudCubukEkrani : HudEkrani
    {
        public override int Kat => -9; Dugum kok, topuz, rozet, yay, kos, kilit; bool var; float cx, cy, cap, olcek; int hal = -1; float sx = -1, sy = -1, ss, sa;
        public override Dugum Ciz()
        {
            var y = Yuzey(); var = H.Gorunur("joy"); kok = null; if (!var) return y; bool v = H.YerBul("joy", out float x, out float yy, out float s, out float a); sx = x; sy = yy; ss = s; sa = a; if (!v && !H.Duzenleniyor) { var = true; return y; } if (!v) a *= .3f; cap = 124; cx = x; cy = yy; olcek = s; if (!H.Duzen.Ozel("joy")) a = .9f; hal = -1; const float t = 124 * .42f, r = 124 * .32f;
            kok = Kutu(x - 62, yy - 62, 124, 124).Olcek(s).Saydam(a).Ad("joy").Ekle(new Dugum().Dolu().Kose(62).Zemin("radial-gradient(circle,rgba(255,255,255,.08) 0,rgba(255,255,255,.08) 38%,rgba(255,255,255,.15) 72%,rgba(255,255,255,.22))").Golge("inset 0 0 0 1.5px rgba(255,255,255,.72),inset 0 0 16px rgba(255,255,255,.18),0 0 3px rgba(0,0,0,.2)"),
                Dugum.Sim("cub_ok", 124).Dolu(), yay = new Dugum { sonuk = true }.Dolu().Cizim(YayCiz), topuz = new Dugum().Mutlak(62 - t / 2, float.NaN, float.NaN, 62 - t / 2).Kare(t).Kose(t).Zemin("radial-gradient(circle at 38% 32%,rgba(255,255,255,.94),rgba(223,229,236,.816) 45%,rgba(169,180,192,.753))").Golge("0 2px 7px rgba(0,0,0,.467),inset 0 0 0 1px rgba(255,255,255,.69)").Solar(.8f),
                rozet = new Dugum { sonuk = true }.Mutlak(-124 * .37f, float.NaN, float.NaN, 62 - r / 2).Kare(r).Kose(r).Zemin("rgba(208,138,30,.85)").Golge("inset 0 0 0 1.5px #ffe2a8").Ekle(kos = Dugum.Sim("cub_ko", r * .64f).Mutlak(r * .18f, float.NaN, float.NaN, r * .18f), kilit = new Dugum { simge = "cub_kl", sonuk = true }.Kare(r * .64f).Mutlak(r * .18f, float.NaN, float.NaN, r * .18f)));
            if (H.Duzenleniyor) kok.Ekle(new Dugum().Mutlak(-3, -3, -3, -3).Kose(66).Kenar(H.Duzen.secili == "joy" ? 2 : 1, H.Duzen.secili == "joy" ? "#ffd36b" : "rgba(255,211,107,.55)")); return y.Ekle(kok);
        }
        readonly Kalem K = new Kalem(); Renk yayRenk = Renk.Beyaz; void YayCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 62, 62, 1.24f, px); K.Yay(0, 0, 47.3f, -Mathf.PI / 2 - .4f, -Mathf.PI / 2 + .4f, 3.2f, yayRenk); }
        public override void Kare(float dt)
        {
            bool v = H.Gorunur("joy"); bool g = H.YerBul("joy", out float x, out float y, out float s, out float a); if (v != var || x != sx || y != sy || s != ss || a != sa) { Yenile(); if (dt > 0) return; } if (kok == null || H.Duzenleniyor) return; var k = H.K; float mx = k.tutuk ? k.merkezX : 0, my = k.tutuk ? k.merkezY : 0; kok.YerKoy(cx - 62 + mx, cy - 62 + my);
            float r = 124 * k.yaricapOran, t = 124 * .21f; topuz.YerKoy(62 - t + k.topuzX * r, 62 - t + k.topuzY * r); bool git = k.tutuk && (k.topuzX != 0 || k.topuzY != 0); int h = (k.tutuk ? 1 : 0) | (git ? 2 : 0) | (k.depar ? 4 : 0) | (k.kilit ? 8 : 0); if (git) { yay.donme = Mathf.Atan2(k.topuzX, -k.topuzY) * Mathf.Rad2Deg; yay.Tasi(); }
            if (h == hal) return; hal = h; topuz.SolmaKoy(k.tutuk ? 1 : .8f); yay.Gorun(git || k.kilit); rozet.Gorun(k.kilit || k.depar); kos.Gorun(!k.kilit); kilit.Gorun(k.kilit); Renk c = k.depar || k.kilit ? "#ffc35a" : "#fff"; if (!c.Ayni(yayRenk)) { yayRenk = c; yay.CizimYenile(); }
        }
    }

    /// <summary>Nişangâh, isabet işareti, vuruş uzaklığı, ayak izi yönleri ve iyileşme halkası (game.js xhGap, .hit, #vurM; gosterge.js adimHalka; enerji.js halka).</summary>
    public sealed class HudNisanEkrani : HudEkrani
    {
        public override int Kat => -10; readonly Dugum[] cizgi = new Dugum[4]; readonly Dugum[] ayak = new Dugum[4]; Dugum xh, hit, hitA, hitB, vur, halka, halkaYay, halkaSn, halkaAd, bomba, bombaOk, bombaMt; int bombaM = -1; bool bombaYakin; float cx, cy, acilma, hitBit = -1, vurBit = -1, oran; string islemAd; int sonGap = -1; bool kirmizi; static readonly string[] Onda = new string[200];
        public override Dugum Ciz()
        {
            cx = H.Y.En / 2; cy = H.Y.Boy / 2; sonGap = -1; Dugum C(float x, float y, float w, float h) => Kutu(x, y, w, h).Kose(.5f).Zemin("#fff").Golge("0 0 1px rgba(0,0,0,.95)"); xh = new Dugum().Dolu(); for (int i = 0; i < 4; i++) xh.Ekle(cizgi[i] = i < 2 ? C(cx - .75f, cy, 1.5f, 10) : C(cx, cy - .75f, 10, 1.5f)); kirmizi = false;
            isilti = 0; hit = Kutu(cx - 20, cy - 20, 40, 40).Don(45).Solar(0).Ekle(hitA = new Dugum().Mutlak(5, float.NaN, float.NaN, 19).En(2).Boy(30).Zemin("#fff"), hitB = new Dugum().Mutlak(19, float.NaN, float.NaN, 5).En(30).Boy(2).Zemin("#fff")); vur = Dugum.Yaz("", 13, Tip.C6, "#fff").Tek().Lh(1).YGolge("0 1px 2px #000,0 0 3px #000").Mutlak(cy + 10, float.NaN, float.NaN, cx + 24).En(60).Solar(0);
            var y = Yuzey(xh, hit, vur); for (int i = 0; i < 4; i++) y.Ekle(ayak[i] = Kutu(cx - 15, cy - 15, 30, 30).Solar(0).Ekle(new Dugum().Mutlak(0, 0, 0, 0).Cizim(AyakCiz)));
            bombaM = -1; bombaYakin = false; y.Ekle(bomba = Kutu(cx - 30, cy - 30, 60, 60).Solar(0).Ekle(bombaOk = new Dugum().Mutlak(0, 0, 0, 0).Cizim(BombaOkCiz), new Dugum().Mutlak(13, float.NaN, float.NaN, 13).Kare(34).Kose(17).Zemin("rgba(30,8,6,.78)").Kenar(1.5f, "#ff4a30"), Dugum.Sim("bomba", 20).Mutlak(14.5f, float.NaN, float.NaN, 20), bombaMt = Dugum.Yaz("", 11, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge("0 1px 2px #000,0 0 3px #000").Mutlak(35, 0, float.NaN, 0)));
            string ad = D.islem.Acik ? D.islem.yazi : ""; islemAd = ad; oran = -1; halka = new Dugum { sonuk = !D.islem.Acik }.Mutlak(H.Y.Boy * .56f, float.NaN, float.NaN, cx - 150).En(300).Boy(76).Ekle(halkaYay = new Dugum().Mutlak(0, float.NaN, float.NaN, 121).Kare(58).Cizim(HalkaCiz), halkaSn = Dugum.Yaz("", 16, Tip.B5, "#fff").Tek().YOrta().Lh(1).YGolge("0 1px 3px #000").Mutlak(21, 0, float.NaN, 0), halkaAd = Dugum.Yaz(ad.Length > 0 ? ad + " · vazgeçmek için tekrar bas" : "", 11, Tip.B5, "#fff").Tek().YOrta().Lh(1.2f).YGolge("0 1px 3px #000").Mutlak(61, 0, float.NaN, 0)); return y.Ekle(halka);
        }
        static readonly Kalem K = new Kalem(); static void AyakCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 0, 0, 1, px); Renk g = "rgba(0,0,0,.5)", c = Renk.Beyaz; for (int i = 0; i < 2; i++) { float e = i == 0 ? 2.4f : 0; var r = i == 0 ? g : c; K.Cizgi(10, 8.6f, 10, 13.4f, 7.2f + e, r, true); K.Daire(10, 20.5f, 2.9f + e / 2, r); K.Cizgi(20, 5.6f, 20, 10.4f, 7.2f + e, r, true); K.Daire(20, 17.5f, 2.9f + e / 2, r); } }
        static readonly float[] BombaUc = { 0, -28.5f, 9, -19.5f, -9, -19.5f }; static void BombaOkCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 30, 30, 1, px); K.Cokgen(BombaUc, "#ff3b2a", 0, -22); }
        /// <summary>Yakındaki canlı el bombası: yönü gösteren ok, simge ve uzaklık; son saniyede hızlı yanıp söner.</summary>
        void BombaUyar()
        {
            if (!(D.sag && !H.Izle && !H.MacBitti && !H.Ucus && !H.Duzenleniyor && H.Tehlike != null && H.Tehlike(out var yer, out float kalan))) { bomba.SolmaKoy(0); return; }
            float x = yer.x - D.konum.x, z = yer.z - D.konum.z, u = Mathf.Sqrt(x * x + z * z), a = (Mathf.Atan2(x, z) * Mathf.Rad2Deg - H.KameraYon) * Mathf.Deg2Rad; bomba.x = cx - 30 + Mathf.Sin(a) * 112; bomba.y = cy - 30 - Mathf.Cos(a) * 112; bomba.solma = Mathf.Repeat(H.Zaman * (kalan < 1 ? 8 : 3), 1) < .62f ? 1 : kalan < 1 ? .3f : .72f; bomba.Tasi();
            bombaOk.donme = a * Mathf.Rad2Deg; bombaOk.Tasi(); int m = Mathf.RoundToInt(u); if (m != bombaM) { bombaM = m; bombaMt.YaziKoy(Sayilar.Metre(m)); } bool yk = u <= 8; if (yk != bombaYakin) { bombaYakin = yk; bombaMt.RenkKoy(yk ? "#ff8a78" : "#fff"); }
        }
        void HalkaCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 29, 29, 58 / 64f, px); K.Daire(0, 0, 27, "rgba(8,12,18,.42)"); K.Cember(0, 0, 27, 4, "rgba(255,255,255,.22)"); if (oran > 0) K.Yay(0, 0, 27, -Mathf.PI / 2, -Mathf.PI / 2 + 6.2831853f * Mathf.Min(1, oran), 4, "#ffc94d"); }

        /// <summary>Her atışta nişangâh açılır (game.js xhAc); kick silahın tepme değeridir.</summary>
        public void AtisYapildi(float kick) => acilma = Mathf.Min(30, acilma + 11 + kick * 4);
        /// <summary>İşaretin ışıması: kafadan isabette kırmızı, yoksa öldüren desenin rengi (web hitMarker drop-shadow).</summary>
        void Isilti(Color32 c) { int k = c.a == 0 ? 0 : c.r << 16 | c.g << 8 | c.b | 1 << 24; if (k == isilti) return; isilti = k; string g = k == 0 ? "none" : $"0 0 5px rgb({c.r},{c.g},{c.b})"; hitA.Golge(g); hitB.Golge(g); } int isilti;
        public void Isabet(in IsabetBilgisi b, int metre)
        {
            bool k = b.kafadan; Renk r = k ? "#ff1a12" : b.oldurdu || b.bayiltti ? "#ffd36b" : "#fff"; hitA.Duz(r); hitB.Duz(r); float u = k ? 40 : 30, q = k ? 4 : 2; hitA.w = hitB.h = q; hitA.h = hitB.w = u; hitA.x = hitB.y = 20 - q / 2; hitA.y = hitB.x = 20 - u / 2; Isilti(k ? new Color32(0xff, 0x1a, 0x12, 255) : b.renk); hitA.Tazele(); hitB.Tazele(); hit.SolmaKoy(1); hitBit = H.Zaman + (b.oldurdu ? .34f : .16f); if (metre > 0) { vur.YaziKoy(Sayilar.Metre(metre)); vur.SolmaKoy(1); vurBit = H.Zaman + 1; }
        }
        public override void Kare(float dt)
        {
            if (xh == null) return; if (hitBit >= 0) { float t = H.Zaman - hitBit; if (t > 0) { hit.SolmaKoy(1 - t / .15f); if (t > .15f) hitBit = -1; } } if (vurBit >= 0) { float t = H.Zaman - vurBit; if (t > 0) { vur.SolmaKoy(1 - t / .25f); if (t > .25f) vurBit = -1; } }
            bool gor = !(H.Izle || H.Ucus || H.Revirde || H.MacBitti || H.Duzenleniyor || !D.sag || D.yarali || H.Havanda || H.Kilitli || H.Top || H.Taramali || H.Sofor || H.K.goz || D.elDurbunu || D.durbunde || D.nisanda && H.K.fpp); xh.Gorun(gor);
            if (gor)
            {
                float sp = float.IsNaN(D.nisangahAcikligi) ? D.sacilma : D.nisangahAcikligi; if (!D.nisanda && !H.K.fpp) sp *= .85f; acilma *= Mathf.Exp(-Mathf.Min(.1f, dt) * 9); int g = Mathf.RoundToInt(8 + Mathf.Clamp(sp * (H.Y.Boy / 2) / Mathf.Tan((D.nisanda ? H.KameraFov : 58) * Mathf.PI / 360), 3, 56) + acilma);
                if (g != sonGap) { sonGap = g; cizgi[0].YerKoy(cx - .75f, cy - g - 10); cizgi[1].YerKoy(cx - .75f, cy + g); cizgi[2].YerKoy(cx - g - 10, cy - .75f); cizgi[3].YerKoy(cx + g, cy - .75f); } if (D.dusmanUstunde != kirmizi) { kirmizi = D.dusmanUstunde; var z = new[] { new Katman { duz = kirmizi ? "#ff4a3a" : "#fff" } }; foreach (var c in cizgi) { c.zemin = z; c.Tazele(); } }
            }
            int n = 0; if (D.sag && !H.Izle && !H.MacBitti) { float yaw = WebKoordinat.WebYon(D.yon) + Mathf.PI, sy = Mathf.Sin(yaw), cyw = Mathf.Cos(yaw); foreach (var q in H.HD.izler) { if (n > 3) break; if (q.tur != MacHaritaDurumu.IzTuru.Adim || q.d > MacHaritaDurumu.AdimYakin) continue; float o = (H.Zaman - q.t) / .9f; if (o < 0 || o >= 1) continue; float X = Mathf.Cos(q.aci), Z = Mathf.Sin(q.aci), a = Mathf.Atan2(X * cyw - Z * sy, -X * sy - Z * cyw); var e = ayak[n++]; e.x = cx - 15 + Mathf.Sin(a) * 84; e.y = cy - 15 - Mathf.Cos(a) * 84; e.donme = a * Mathf.Rad2Deg; e.solma = 1 - o * o; e.cocuk[0].BoyaKoy(q.d < 5 ? "#ff5a3c" : "#ffb43a"); e.Tasi(); } }
            for (; n < 4; n++) ayak[n].SolmaKoy(0); BombaUyar();
            var i = D.islem; if (i.Acik) { if (i.yazi != islemAd) { Yenile(); return; } halka.Gorun(true); float o = i.gecen / i.sure; if (Mathf.Abs(o - oran) > .004f) { oran = o; halkaYay.CizimYenile(); } int k = Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(0, i.sure - i.gecen) * 10), 0, 199); halkaSn.YaziKoy(Onda[k] ?? (Onda[k] = k / 10 + "." + k % 10)); } else halka.Gorun(false);
        }
    }

    /// <summary>Üstteki pusula şeridi (pusula.js): 15°'lik sayılar, yön harfleri, bakılan derece, takım işaretleri. Altında havadayken irtifa.</summary>
    public sealed class HudPusulaEkrani : HudEkrani
    {
        const int Ara = 78; public override int Kat => -10; static readonly string[] Yon = { "K", "KD", "D", "GD", "G", "GB", "B", "KB" }; readonly Dugum[] yaz = new Dugum[12]; readonly int[] der = new int[12]; Dugum serit, orta, alt; float W, sd = -999, yenile; bool var; readonly Kalem K = new Kalem();
        public override Dugum Ciz()
        {
            var y = Yuzey(); var = H.Gorunur("compass"); if (!var) { serit = null; return y; } H.YerBul("compass", out float x, out float yy, out float s, out float a); W = Mathf.Min(330, H.Y.En * .38f); sd = -999; var k = Kutu(x - W / 2, yy - 15, W, 30).Olcek(s).Saydam(H.Duzen.Ozel("compass") ? a : 1).Ad("compass").Zemin("linear-gradient(90deg,rgba(8,11,14,0),rgba(8,11,14,.34) 22%,rgba(8,11,14,.34) 78%,rgba(8,11,14,0))").Ekle(serit = new Dugum().Dolu().Cizim(Ciz));
            for (int i = 0; i < 12; i++) { der[i] = -1; k.Ekle(yaz[i] = Dugum.Yaz("", 11.5f, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge("0 0 2px rgba(0,0,0,.85)").Mutlak(0, float.NaN, float.NaN, 0).En(40).Boy(30).Solar(0)); } k.Ekle(new Dugum().Mutlak(0, 0, 0, 0).Cizim(Imlec), orta = Dugum.Yaz("", 16, Tip.C7, "#fff").Tek().YOrta().Lh(1).Mutlak(8, float.NaN, float.NaN, W / 2 - 17).En(34), alt = Dugum.Yaz("", 13, Tip.C7, "#eef0f2").Tek().YOrta().Lh(17 / 13f).Mutlak(31, float.NaN, float.NaN, W / 2 - 40).En(80)); return y.Ekle(k);
        }
        void Imlec(Dugum d, SekilAgi A, float px) { K.Bas(A, W / 2, 0, 1, px); K.Dik(-17, 6, 34, 18, "rgba(8,11,14,.78)"); K.Cokgen(Uc, "#ffcf57", 0, 2); } static readonly float[] Uc = { 0, 6.5f, -4.5f, 0, 4.5f, 0 };
        static float Solma(float u) { u = Mathf.Abs(u); return Mathf.Max(0, 1 - u * u * u); }
        void Ciz(Dugum d, SekilAgi A, float px)
        {
            K.Bas(A, 0, 0, 1, px); float k = W / 2 / Ara, o = W / 2; int b = Mathf.CeilToInt((sd - Ara) / 5) * 5; for (int q = b; q <= sd + Ara; q += 5) { float x = o + (q - sd) * k; int n = ((q % 360) + 360) % 360; bool ana = n % 45 == 0, y15 = n % 15 == 0; K.Dik(x - .5f, 0, ana ? 1.5f : 1, ana ? 7 : y15 ? 5 : 3, (n == 0 ? (Renk)"#ffcf57" : Renk.Beyaz).Alfa((ana ? 1 : y15 ? .85f : .45f) * Solma((x - o) / o))); }
            var ben = H.GorusYeri; if (H.Isaretim.HasValue) Isaret(H.Isaretim.Value, ben, H.BenimNo, 0); var U = H.M != null ? H.M.Uyeler : null; if (U != null) for (int i = 0; i < U.Count; i++) { var u = U[i]; if (u.No == H.M.Ben) continue; if (u.Isaret.HasValue) Isaret(u.Isaret.Value, ben, u.TakimNo, 0); if (u.Sag && H.KisiYeri(u.No, out var yer, out _)) Isaret(yer, ben, u.TakimNo, 1); }
        }
        static readonly float[] Isr = { 0, -.5f, -5, -9, 5, -9 };
        void Isaret(Vector3 v, Vector3 ben, int no, int tur)
        {
            float u = Mathf.Atan2(ben.x - v.x, ben.z - v.z) * Mathf.Rad2Deg - sd; u = ((u + 540) % 360 + 360) % 360 - 180; bool kn = Mathf.Abs(u) > Ara - 4; if (kn && tur == 1) return; float X = W / 2 + Mathf.Clamp(u, 4 - Ara, Ara - 4) * W / 2 / Ara, f = kn ? .55f : 1; Renk r = HaritaCizimi.TakimRengi(no).Alfa(f), s = ((Renk)"rgba(0,0,0,.7)").Alfa(f);
            if (tur == 1) { K.Daire(X, 26, 3.5f, s); K.Daire(X, 26, 2.7f, r); } else { K.Yer(X, 30); K.Yol(Isr, 1, s); K.Cokgen(Isr, r, 0, -6); K.Yer(0, 0); }
        }
        public override void Kare(float dt)
        {
            if (H.Gorunur("compass") != var) { Yenile(); if (dt > 0) return; } if (serit == null) return; float d = ((H.GorusYonu - 180) % 360 + 360) % 360; yenile -= dt; if (Mathf.Abs(d - sd) < .08f && yenile > 0) return; yenile = .25f; sd = d; float k = W / 2 / Ara; serit.CizimYenile(); int ilk = Mathf.CeilToInt((d - Ara) / 15);
            for (int m = ilk; m < ilk + 12; m++) { int i = ((m % 12) + 12) % 12; var t = yaz[i]; float u = m * 15 - d; if (u > Ara) { t.SolmaKoy(0); continue; } int n = ((m * 15 % 360) + 360) % 360; if (der[i] != n) { der[i] = n; bool ana = n % 45 == 0; t.yaziBoy = ana ? 16 : 11.5f; t.tip = ana ? Tip.C7 : Tip.C6; t.renk = n == 0 ? "#ffcf57" : "#fff"; t.yazi[0].yazi = ana ? Yon[n / 45] : Sayilar.Al(n); t.Tazele(); } t.solma = Solma(u / Ara) * (n % 45 == 0 ? 1 : .85f); t.x = W / 2 + u * k - 20; t.y = 0; t.Tasi(); }
            int y = Mathf.RoundToInt(d) % 360; orta.YaziKoy(y % 45 == 0 ? Yon[y / 45] : Sayilar.Al(y)); alt.YaziKoy(D.atlayis.dususte || D.atlayis.parasutte ? Sayilar.Metre(Mathf.RoundToInt(D.atlayis.irtifa)) : "");
        }
    }

    /// <summary>Yuvarlak mini harita ve altındaki bölge sayacı (game.js drawMap, bolgeciz.js #bolgeT). Görüntü ayrı ağda doku kaydırmasıyla ilerler.</summary>
    public sealed class HudMiniHaritaEkrani : HudEkrani
    {
        public override int Kat => -9; Dugum harita, ust, ses, bekle, sayac, sure, cubuk, yol, yolYazi; readonly HaritaCizimi C = new HaritaCizimi { mm = true, hw = 150, hh = 150 }; readonly Kalem K = new Kalem(); readonly YaziHavuzu Y_ = new YaziHavuzu(22); bool var, sesVar; float birik; const float B = 104 / 300f; ulong yer; float enCok = 1; int asama = -1; HaritaBilgisi son;
        ulong Yer(out float x, out float y, out float s, out float a) { bool v = H.YerBul("mm", out x, out y, out s, out a); return (ulong)(long)(x * 32) << 40 ^ (ulong)(long)(y * 32) << 16 ^ (ulong)(long)(s * 100) ^ (ulong)(long)(a * 100) << 52 ^ (v ? 1ul : 0) << 63 ^ (H.Duzen.secili == "mm" ? 1ul << 62 : 0); }
        public override Dugum Ciz()
        {
            var y = Yuzey(); var = H.Gorunur("mm") && !BuyukAcik; yer = Yer(out float x, out float yy, out float s, out float a); bool v = H.YerBul("mm", out _, out _, out _, out _); son = H.HD.harita; if (!var || !v && !H.Duzenleniyor) { harita = null; return y; } if (!H.Duzen.Ozel("mm")) a = .96f; if (!v) a *= .3f; birik = 1;
            var k = Kutu(x - 52, yy - 52, 104, 104).Olcek(s).Saydam(a).Ad("mm").Ekle(new Dugum().Duz(son != null ? son.zemin : (Renk)"#1a1d20").Dolu().Kose(52).Golge("0 0 0 2px rgba(8,11,15,.55),0 2px 8px rgba(0,0,0,.35)"), harita = new Dugum().Dolu().Cizim(Resim, son != null ? son.resim : null), ust = new Dugum().Dolu().Cizim(Ust).Onden()); Y_.Kur(k); k.Ekle(ses = new Dugum().Dolu().Cizim((d, A, px) => { K.Bas(A, 52, 52, B, px); C.Sesler(H, K); }), bekle = Dugum.Yaz("BEKLEME ALANI", 300 * .075f * B, Tip.B7, "#fff").Tek().YOrta().Lh(1.7f).Zemin("rgba(0,0,0,.55)").Mutlak(77, 6, float.NaN, 6), new Dugum().Dolu().Kose(52).Kenar(2, "rgba(255,255,255,.62)"));
            if (H.Duzenleniyor) k.Ekle(new Dugum().Mutlak(-3, -3, -3, -3).Kose(56).Kenar(H.Duzen.secili == "mm" ? 2 : 1, H.Duzen.secili == "mm" ? "#ffd36b" : "rgba(255,211,107,.55)")); y.Ekle(k);
            float w = 104 * s, sy = yy + 52 * s; if (sy + 20 > H.Y.Boy) sy = yy - 52 * s - 19; sure = Dugum.Yaz("00:00", 13, Tip.C7, "#fff").Tek().Lh(1); asama = -1; yolYazi = Dugum.Yaz("", 12, Tip.C7, "#fff").Tek().Lh(13 / 12f).YGolge("0 0 3px #000,0 1px 1px #000");
            sayac = Kutu(x - w / 2, sy, w, 21).Ekle(new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(4).Zemin("rgba(12,16,20,.72)").Ekle(cubuk = new Dugum().Mutlak(0, float.NaN, 0, 0).En(0).Zemin("#2f8dff"), new Dugum().Mutlak(0, 0, 0).En(5).Zemin("#fff")), yol = Dugum.Satir(Dugum.Sim("kos", 12), yolYazi.EnAz(36)).Bosluk(2).Diz(Hiza.Orta).Mutlak(-13, float.NaN, float.NaN, w / 2 - 25), Dugum.Satir(new Dugum().En(14).Boy(13).Cizim(Ucgen), sure).Bosluk(5).Diz(Hiza.Orta).Boy(17).Ic(0, 7, 0, 4).Zemin("rgba(14,17,20,.66)").Mutlak(4, float.NaN, float.NaN, 0)); return y.Ekle(sayac);
        }
        static readonly float[] Uc = { 12, 1.6f, 23, 20.6f, 1, 20.6f }; void Ucgen(Dugum d, SekilAgi A, float px) { K.Bas(A, 0, 0, 14 / 24f, px); K.Cokgen(Uc, "#c9ced2", 12, 14); K.Cizgi(12, 8, 12, 14.2f, 2.4f, "#12161a", true); K.Cizgi(12, 16.6f, 12, 18.5f, 2.4f, "#12161a", true); }
        bool BuyukAcik => H.Y.Bul<BuyukHaritaEkrani>() != null;
        void Resim(Dugum d, SekilAgi A, float px) { K.Bas(A, 52, 52, B, px); var h = H.HD.harita; if (h == null || h.resim == null) return; float uk = 1 / C.sx / h.dunya, vk = 1 / C.sz / (2 * h.yariZ); K.ResimDaire(148, C.px / h.dunya + .5f, C.pz / (2 * h.yariZ) + .5f, uk, vk, C.aci, Renk.Beyaz); }
        void Ust(Dugum d, SekilAgi A, float px) { K.Bas(A, 52, 52, B, px); C.Ciz(H, K, Y_, 52, 52, B); }
        public override void Kare(float dt)
        {
            if ((H.Gorunur("mm") && !BuyukAcik) != var || Yer(out _, out _, out _, out _) != yer || H.HD.harita != son) { Yenile(); if (dt > 0) return; } if (harita == null) return; birik += dt; if (birik < 1 / 30f) return; birik = 0;
            var ben = H.GorusYeri; float r = H.MiniMenzil(); var h = H.HD.harita; bool genel = r <= 0 && h != null; if (r <= 0) r = 85; C.sx = C.sz = genel ? 150 / (Mathf.Max(h.YariX, h.yariZ) * 1.16f) : 150 / r; C.px = genel ? 0 : -ben.x; C.pz = genel ? 0 : ben.z; C.aci = !genel && H.Yerel.HaritaDoner ? -(H.GorusYonu - 180) * Mathf.Deg2Rad : 0; C.yazi = Mathf.Min(26, 13 * C.sx);
            harita.CizimYenile(); ust.CizimYenile(); bool s = false; foreach (var q in H.HD.izler) if (H.Zaman - q.t < MacHaritaDurumu.Omur[(int)q.tur]) { s = true; break; } if (s || sesVar) ses.CizimYenile(); sesVar = s; bekle.Gorun(ben.z > 5000); Bolge(ben);
        }
        void Bolge(Vector3 ben)
        {
            var b = D.bolge; bool v = b.kalanSn > 0 && !H.Arena && !H.MacBitti; sayac.Gorun(v); if (!v) return; int an = b.asama * 2 + (b.daraliyor ? 1 : 0); if (an != asama) { asama = an; enCok = Mathf.Max(1, b.kalanSn); } if (b.kalanSn > enCok) enCok = b.kalanSn; cubuk.EnKoy(sayac.w * (1 - Mathf.Min(1, b.kalanSn / enCok))); sure.YaziKoy(H.IkiHaneli((int)b.kalanSn));
            float dx = -b.sonrakiMerkez.x + ben.x, dz = b.sonrakiMerkez.y - ben.z, u = b.var ? Mathf.Sqrt(dx * dx + dz * dz) - b.sonrakiYaricap : -1; bool dis = u > 0 && ben.z < 5000; yol.Gorun(dis); if (dis) yolYazi.YaziKoy(Sayilar.MetreBitisik(Mathf.CeilToInt(u)));
        }
    }

    /// <summary>Sol üstteki sayaç (Kalan, Öldürme, süre), bölge dışı ve kırmızı bölge uyarıları, geri sayım kutusu (#geri).</summary>
    public sealed class HudSayacEkrani : HudEkrani
    {
        public override int Kat => -9; Dugum kap, kalan, oldurme, sure, uyari, uyariYazi, kirmizi; float yt; int sonU = -1; Dugum ms, msYazi; int sonMs = int.MinValue;
        public override Dugum Ciz()
        {
            yt = 0; Dugum S(string ad, out Dugum b) => Dugum.Satir(Dugum.Yaz(ad, 11, Tip.C6, "#e9ebee").Tek().Lh(17 / 11f), b = Dugum.Yaz("0", 11, Tip.C7, "#fff").Tek().YOrta().Lh(17 / 11f).Ic(0, 5).EnAz(26).Zemin("rgba(0,0,0,.5)")).Bosluk(5).Ic(0, 0, 0, 5).Zemin("rgba(14,16,19,.55)"); bool eg = D.harita == "egitim";
            kap = Dugum.Satir(eg ? null : S("Kalan", out kalan), eg ? null : S("Öldürme", out oldurme), sure = Dugum.Yaz("00:00", 11, Tip.C6, "#e9ebee").Tek().Lh(17 / 11f).YGolge("0 1px 2px #000").Dis(0, 0, 0, 4).Saydam(.85f)).Bosluk(3).Diz(Hiza.Orta).Mutlak(4 + H.Y.GU, float.NaN, float.NaN, 10 + H.Y.GS); if (eg) kalan = oldurme = null;
            uyari = Dugum.Satir(uyariYazi = Dugum.Yaz("GÜVENLİ BÖLGEYE GİR · 000 m", 15, Tip.C7, "#fff").Tek().YOrta().Ara(.6f).Lh(24 / 15f)).Ic(0, 14).Zemin("linear-gradient(90deg,rgba(190,40,30,0),rgba(190,40,30,.85) 18%,rgba(190,40,30,.85) 82%,rgba(190,40,30,0))").Yer(new Olcu(56 + H.Y.GU), default, default, new Olcu(0, 50)).Otele(-50, 0); uyari.sonuk = true;
            kirmizi = Dugum.Yaz("KIRMIZI BÖLGEDESİN · KAÇ", 15, Tip.C7, "#fff").Tek().Ara(.6f).Lh(24 / 15f).Ic(0, 14).Zemin("linear-gradient(90deg,rgba(220,20,10,0),rgba(220,20,10,.92) 18%,rgba(220,20,10,.92) 82%,rgba(220,20,10,0))").Yer(new Olcu(112 + H.Y.GU), default, default, new Olcu(0, 50)).Otele(-50, 0).Canlandir(Canli.Nabiz, 1); kirmizi.sonuk = true; sonU = -1; sonMs = int.MinValue; ms = null;
            if (H.Istemci != null) ms = Dugum.Satir(new Dugum().En(14).Boy(11).Cizim(MsCiz), msYazi = Dugum.Yaz("bağlantı yok", 12, Tip.C6, "#fff").Tek().Lh(14 / 12f).YGolge("0 1px 2px #000")).Diz(Hiza.Orta).Bosluk(4).Ic(1, 4, 1, 3).Kose(4).Zemin("rgba(8,10,12,.5)").Mutlak(float.NaN, float.NaN, 3, Mathf.Max(6, H.Y.GS * .65f)); // stil19.css .ms
            yazS = H.Yazisma != null ? H.Yazisma.surum : 0; yazAcik = H.Y.Bul<YazismaEkrani>() != null; return Yuzey(kap, uyari, kirmizi, ms, Okunmamis());
        }
        int yazS; bool yazAcik;
        /// <summary>Okunmamış özel ileti (web/oyunyaz.js #yazO): gönderenin resmi ve sayı; dokununca yazışması açılır.</summary>
        Dugum Okunmamis()
        {
            var v = H.Yazisma; if (v == null || H.Istemci == null || yazAcik || H.MacBitti) return null; int n = v.OzelYeni(); if (n <= 0) return null; string gid = null; foreach (var g in v.Ozeller("")) if (v.Okunmadi(g) > 0) { gid = g; break; } if (gid == null) return null;
            var k = H.Istemci.Arkadaslar.Kisi(gid); return Dugum.Satir(Oge.Avatar(28, null, gid, k != null && k.Ad.Length > 0 ? k.Ad : v.Ad(gid), ""), Dugum.Yaz(Sayilar.Al(Mathf.Min(n, 99)), 11, Tip.C7, "#fff").Tek().YOrta().Lh(15 / 11f).Ic(0, 3).EnAz(15).Kose(8).Zemin("#e2483a").Mutlak(-3, -4)).Ortala().Kare(30).Mutlak(46 + H.Y.GU, 158 + H.Y.GR).Tikla(() => H.Pencere(new YazismaEkrani(gid))).Ad("yazO");
        }
        readonly Kalem msK = new Kalem(); Renk msRenk = "#ff5b4d";
        void MsCiz(Dugum d, SekilAgi A, float px) { msK.Bas(A, 0, 0, .875f, px); msK.Dik(1, 8, 2.6f, 3, msRenk); msK.Dik(5, 5.5f, 2.6f, 5.5f, msRenk); msK.Dik(9, 3, 2.6f, 8, msRenk); msK.Dik(13, .5f, 2.6f, 10.5f, msRenk); }
        /// <summary>Sunucu gecikmesi (web/game.js msGoster). Ölçüm yoksa sayı uydurulmaz.</summary>
        void MsYaz() { int v = H.Istemci.Baglanti.PingMs; v = v < 0 ? -1 : v < 1 ? 1 : v; if (v == sonMs) return; sonMs = v; msRenk = v < 0 ? "#ff5b4d" : v <= 40 ? "#53d86a" : v <= 80 ? "#a6e86c" : v <= 120 ? "#ffe14d" : v <= 180 ? "#ffa23a" : "#ff5b4d"; msYazi.RenkKoy(msRenk); msYazi.YaziKoy(v < 0 ? "bağlantı yok" : v < 1000 ? Sayilar.Al(v) + " ms" : v + " ms"); ms.CizimYenile(); }
        public override void Kare(float dt)
        {
            if (kap == null || (yt -= dt) > 0) return; yt = .1f; if (ms != null) MsYaz(); if (dt > 0 && H.Yazisma != null && (yazS != H.Yazisma.surum || yazAcik != (H.Y.Bul<YazismaEkrani>() != null))) { Yenile(); return; } bool buyuk = H.Y.Bul<BuyukHaritaEkrani>() != null; kap.Gorun(!H.Arena && !buyuk && !H.MacBitti && !H.Revirde); if (kalan != null) { kalan.YaziKoy(Sayilar.Al(D.sagKalan)); oldurme.YaziKoy(Sayilar.Al(H.GorulenOldurme)); } sure.YaziKoy(H.IkiHaneli((int)D.sureSn));
            var b = D.bolge; var y = H.GorusYeri; float u = b.var && D.sag ? Mathf.Sqrt((y.x - b.merkez.x) * (y.x - b.merkez.x) + (y.z - b.merkez.y) * (y.z - b.merkez.y)) - b.yaricap : -1; int m = u > 0 && !buyuk && !H.MacBitti && !H.Izle ? Mathf.CeilToInt(u) : 0; if (m != sonU) { sonU = m; uyari.Gorun(m > 0); if (m > 0) uyariYazi.YaziKoy("GÜVENLİ BÖLGEYE GİR · " + m + " m"); }
            var k = D.kirmiziBolge; kirmizi.Gorun(k.z > 0 && D.sag && !H.Izle && !H.MacBitti && (y.x - k.x) * (y.x - k.x) + (y.z - k.y) * (y.z - k.y) < k.z * k.z);
        }
    }

    /// <summary>Sol üstteki takım kartları (.trow): numara, ad, durum, can çubuğu; konuşanın yanında mikrofon. Kart yalnız içeriği değişince kurulur.</summary>
    public sealed class HudTakimEkrani : HudEkrani
    {
        public override int Kat => -9; readonly System.Collections.Generic.List<(MacUyesi u, Dugum can, Dugum mik)> L = new System.Collections.Generic.List<(MacUyesi, Dugum, Dugum)>(); int imza = -1; Dugum benCan, benMik; float yt;
        int Imza() { int h = 17; void K(int v) => h = unchecked(h * 31 + v); K(H.MacBitti ? 1 : 0); K(D.sag ? 1 : 0); K(D.yarali ? 1 : 0); K(H.BenimNo); bool tk = Uygun(); K(tk ? 1 : 0); if (H.M != null) K(H.M.Takip.Lider); var kl = H.Ekran<KaleEkrani>(); if (kl != null) K(Rl(kl, H.M.Ben)); if (H.M != null) foreach (var u in H.M.Uyeler) { if (tk) { K(u.Takip); K(Hal(u)); } if (kl != null) K(Rl(kl, u.No)); K(u.No); K(u.TakimNo); K(u.Sag ? 1 : 0); K(u.Yarali ? 2 : 0); K(u.Bagli ? 4 : 0); K(u.Kaldirildi ? 8 : 0); K(u.Ad.Length); } return h; }
        static int Rl(KaleEkrani k, int no) { var r = k.Rol(no); return r == null ? 0 : r.Length; }
        // takip (web/takip.js): bekleme alanında, uçakta ve havadayken kartın sağında takip et / bırak / devret; kimi takip ettiği kartın yanında
        bool Uygun() => H.M != null && H.M.Uyeler.Count > 0 && D.sag && !H.Arena && !H.Duzenleniyor && !H.Izle && (H.M.Faz == "bekle" || H.Ucus);
        /// <summary>0: yok · 1: takip et · 2: bırak · 3: devret · 4: yanıt bekleniyor.</summary>
        int Hal(MacUyesi u) { var T = H.M.Takip; return u.DurumVar && (!u.Sag || !u.Bagli) ? 0 : T.Lider == u.No ? 2 : System.Array.IndexOf(T.Izleyenler, u.No) >= 0 ? T.DevirBekleyen == u.Gid ? 4 : 3 : 1; }
        int Kimde(int lider) { if (lider < 0) return 0; if (lider == H.M.Ben) return H.BenimNo; var u = H.M.Uye(lider); return u != null ? u.TakimNo : 0; }
        void Yan(Dugum d, int no, int lider, bool ben, bool tk, KaleEkrani kl)
        {
            int n = tk ? Kimde(lider) : 0; if (n > 0) { d.Ekle(Dugum.Satir(Dugum.Yaz(Sayilar.Al(n), 14, Tip.C7, Hex(HaritaCizimi.TakimRengi(n))).Tek().Lh(1).YGolge("0 1px 1px #000,0 0 3px #000"), Dugum.Sim("parasut", 15)).Diz(Hiza.Orta).Bosluk(3).Boy(18).En(40).Mutlak(0, float.NaN, float.NaN, 101)); return; }
            string r = kl != null ? kl.Rol(no) : null; if (r != null) d.Ekle(Dugum.Satir(Dugum.Sim("rol_" + r, 10, "#ffe6a6"), ben ? Dugum.Yaz(KaleEkrani.RolAdi(r), 10, Tip.C6, "#ffe6a6").Tek().Lh(1).YGolge("0 1px 2px #000") : null).Diz(Hiza.Orta).Bosluk(3).Boy(18).Ic(0, ben ? 8 : 6).En(ben ? 29 + YaziOlcu.En(KaleEkrani.RolAdi(r), Tip.C6, 10) : 22).Zemin("rgba(9,12,16,.6)").Mutlak(0, float.NaN, float.NaN, 100));
        }
        Dugum TakipDugmesi(MacUyesi u)
        {
            int h = Hal(u), no = u.No; if (h == 0) return null; string s = h == 1 ? "tk_takip" : h == 2 ? "tk_birak" : h == 3 ? "tk_devret" : "tk_bek"; var g = Dugum.Satir(Dugum.Sim(s, 13, h == 2 ? "#ffcf4a" : h == 3 ? "#7fd0ff" : h == 4 ? "#c3cad0" : "rgba(255,255,255,.82)")).Ortala().En(16).Boy(15).Kucul(0).Dis(0, -5, 0, 1).Ad("tk:" + no); if (h == 4) g.Canlandir(Canli.Nabiz, 1.2f);
            else g.Tikla(() => { var T = H.M != null ? H.M.Takip : null; if (T == null) return; if (h == 1) T.Et(no); else if (h == 2) T.Birak(); else T.DevretOner(no); }); return g;
        }
        public override Dugum Ciz()
        {
            imza = Imza(); L.Clear(); benCan = benMik = null; var y = Yuzey(); if (H.MacBitti) return y; var k = Dugum.Sutun().Bosluk(3).Mutlak(28 + H.Y.GU, float.NaN, float.NaN, 8 + H.Y.GS).En(98); var U = H.M != null ? H.M.Uyeler : null; if (U == null || U.Count == 0) { k.Ekle(Satir(1, H.Istemci != null ? H.Istemci.Profil.Ad : "Asker", !D.sag ? "Öldü" : D.yarali ? "YARALI" : "", !D.sag, out benCan, out benMik)); return y.Ekle(k); }
            var s = new System.Collections.Generic.List<MacUyesi>(U); s.Sort((a, b) => a.TakimNo - b.TakimNo); if (H.M.BenUye != null) s.Insert(0, H.M.BenUye); bool tk = Uygun(); var kl = H.Ekran<KaleEkrani>(); foreach (var u in s) { bool ben = u.No == H.M.Ben; bool sag = ben ? D.sag : u.Sag, yar = ben ? D.yarali : u.Yarali; var d = Satir(u.TakimNo, u.Ad, !sag ? "Öldü" : yar ? "YARALI" : u.Bagli || ben ? "" : "Koptu", !sag, out var c, out var m); if (ben) { benCan = c; benMik = m; } if (tk && !ben) { var td = TakipDugmesi(u); if (td != null) d.Ekle(td); } Yan(d, u.No, ben ? H.M.Takip.Lider : u.Takip, ben, tk, kl); L.Add((u, c, m)); k.Ekle(d); } return y.Ekle(k);
        }
        static string Koyu(int no) { var r = HaritaCizimi.TakimRengi(no); return "rgba(" + (int)(r.r * .3f + 9) + "," + (int)(r.g * .35f + 9) + "," + (int)(r.b * .33f + 12) + ",.9)"; }
        static string Hex(Renk r) => "rgb(" + r.r + "," + r.g + "," + r.b + ")";
        static Dugum Satir(int no, string ad, string durum, bool olu, out Dugum can, out Dugum mik)
        {
            string r = Hex(HaritaCizimi.TakimRengi(no)); mik = Dugum.Sim("mik", 11, "#7dff9a"); mik.sonuk = true; can = new Dugum().Mutlak(0, float.NaN, 0, 0).En(86).Zemin("linear-gradient(90deg," + r + ",#fff)"); return Dugum.Satir(Dugum.Yaz(Sayilar.Al(no), 14, Tip.C7, r).Tek().Italik().YOrta().Lh(1).YGolge("0 1px 1px #000").En(19).Dis(0, 0, 0, 0), Dugum.Yaz(ad, 11, Tip.C6, "#fff").Tek().Ara(.22f).Lh(1).YGolge("0 1px 2px rgba(0,0,0,.95)").Esne(), mik, durum.Length > 0 ? Dugum.Yaz(durum, 9.5f, Tip.C6, "#ff9c90").Tek().Lh(1) : null)
                .Bosluk(4).Diz(Hiza.Orta).Boy(18).Ic(0, 6, 3, 0).Zemin("linear-gradient(90deg," + Koyu(no) + " 0,rgba(9,12,16,.78) 30%,rgba(9,12,16,.4))").Saydam(olu ? .55f : 1).Ekle(new Dugum().Mutlak(15, float.NaN, float.NaN, 5).En(86).Boy(2).Zemin("rgba(255,255,255,.16)").Ekle(can));
        }
        public override void Kare(float dt)
        {
            if ((yt -= dt) > 0 && dt > 0) return; yt = .1f; if (Imza() != imza) { Yenile(); if (dt > 0) return; } var z = H.Ses; if (benCan != null) benCan.EnKoy(86 * Mathf.Clamp01((D.sag ? D.can : 0) / 100)); if (benMik != null) benMik.Gorun(H.MikKonusuyor); for (int i = 0; i < L.Count; i++) { var (u, c, m) = L[i]; if (u.No == H.M.Ben) continue; var g = H.M.Uye(u.No); if (g == null) continue; c.EnKoy(86 * Mathf.Clamp01((g.Sag ? g.Can : 0) / 100f)); m.Gorun(z != null && z.Konusuyor(g.Gid)); }
        }
    }

    /// <summary>Dünyadaki takım etiketleri ve harita işaretleri (gosterge.js etiket): numara, ad, uzaklık, can. Görüş dışındakiler kenara dayanır.</summary>
    public sealed class HudEtiketEkrani : HudEkrani
    {
        sealed class Et { public Dugum kok, no, ad, mt, can, durum, yardim; public int kisi = -1, metre = -1, tno = -1; public string sonAd; public bool yarali, isaret; public Vector3 isV = Vector3.down * 9999; public float isY; }
        public override int Kat => -12; readonly Et[] L = new Et[8]; int n; readonly (Dugum d, int kisi, float bit)[] em = new (Dugum, int, float)[4];
        /// <summary>Kişinin başının üstünde 3 sn duran emoji (web/emoji.js).</summary>
        public void Emoji(int kisi, int no) { int s = 0; for (int i = 0; i < em.Length; i++) { if (em[i].kisi == kisi && em[i].bit > H.Zaman) { s = i; break; } if (em[i].bit < em[s].bit) s = i; } em[s].kisi = kisi; em[s].bit = H.Zaman + 3; var d = em[s].d; if (d == null) return; d.resim = EsyaResim.EmojiAdres(no); d.Tazele(); }
        void EmojiKare() { for (int i = 0; i < em.Length; i++) { var d = em[i].d; if (d == null) continue; bool v = em[i].bit > H.Zaman && !H.MacBitti && H.KisiYeri(em[i].kisi, out _, out _); if (v) { H.KisiYeri(em[i].kisi, out var y, out _); v = Vector3.Distance(y, H.KameraYer) < 120 && H.Ekrana(y + new Vector3(0, 2.5f, 0), out float x, out float e); if (v) { H.Ekrana(y + new Vector3(0, 2.5f, 0), out x, out e); d.YerKoy(x - 26, e - 56); } } d.Gorun(v); } }
        public override Dugum Ciz() { var y = Yuzey(); for (int i = 0; i < L.Length; i++) { L[i] = i < 4 ? Kur(false) : Kur(true); y.Ekle(L[i].kok); } for (int i = 0; i < em.Length; i++) { em[i].d = new Dugum { sonuk = true, resim = EsyaResim.EmojiAdres(0), sigdir = Sigdir.Icer }.Kare(52).Mutlak(0, float.NaN, float.NaN, 0); y.Ekle(em[i].d); } return y; }
        static Et Kur(bool isaret)
        {
            const string g = "0 1px 2px #000,0 0 3px #000"; var e = new Et { isaret = isaret }; e.kok = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).En(180).Boy(36).Solar(1); if (isaret) { e.kok.Ekle(e.no = Dugum.Yaz("▼", 15, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge("0 0 3px #000").Mutlak(7, 0, float.NaN, 0), e.mt = Dugum.Yaz("", 12, Tip.C6, "#fff").Tek().YOrta().Lh(1.1f).YGolge(g).Mutlak(21, 0, float.NaN, 0).Saydam(.85f)); return e; }
            e.kok.Ekle(e.no = Dugum.Yaz("1", 12, Tip.C7, "#111").Tek().YOrta().Lh(15 / 12f).En(15).Kose(2).Zemin("#fff").Mutlak(8, float.NaN, float.NaN, 40), e.ad = Dugum.Yaz("", 12, Tip.C7, "#fff").Tek().Lh(1.1f).YGolge(g).Mutlak(9, float.NaN, float.NaN, 59).En(120), e.mt = Dugum.Yaz("", 12, Tip.C6, "#fff").Tek().Lh(1.1f).YGolge(g).Mutlak(9, float.NaN, float.NaN, 100).En(50).Saydam(.85f), new Dugum().Mutlak(27, float.NaN, float.NaN, 40).En(100).Boy(3).Zemin("rgba(0,0,0,.55)").Ekle(e.can = new Dugum().Mutlak(0, float.NaN, 0, 0).En(100).Zemin("#fff")), e.durum = Dugum.Yaz("YARALI", 11, Tip.C6, "#ff6a50").Tek().YOrta().Lh(1.1f).YGolge(g).Mutlak(-6, 0, float.NaN, 0), e.yardim = Dugum.Yaz("YARDIM", 10, Tip.C7, "#fff").Tek().YOrta().Lh(1.4f).Ic(0, 5).Kose(2).Zemin("#d8362c").Mutlak(-22, float.NaN, float.NaN, 67).En(46)); return e;
        }
        void Yer(Et e, Vector3 v)
        {
            bool on = H.Ekrana(v, out float x, out float y); float W = H.Y.En, B = H.Y.Boy, X = x / W * 2 - 1, Yy = 1 - y / B * 2; if (!on) { float l = Mathf.Sqrt(X * X + Yy * Yy); if (l < 1e-4f) l = 1; X = -X / l * 3; Yy = -Mathf.Abs(Yy / l) * 3; } bool dis = !on || Mathf.Abs(X) > .94f || Mathf.Abs(Yy) > .88f; X = Mathf.Clamp(X, -.94f, .94f); Yy = Mathf.Clamp(Yy, -.7f, .86f); e.kok.solma = dis ? .72f : 1; e.kok.sonuk = false; e.kok.x = (X * .5f + .5f) * W - 90; e.kok.y = (.5f - Yy * .5f) * B - 36; e.kok.Tasi();
        }
        public override void Kare(float dt)
        {
            if (L[0] == null) return; EmojiKare(); n = 0; int k = 4; bool acik = !H.MacBitti && !H.Revirde && !H.Duzenleniyor && !D.atlayis.ucakta; if (acik)
            {
                var ben = H.GorusYeri; var U = H.M != null ? H.M.Uyeler : null; int gor = H.GorulenKisi; if (U != null) for (int i = 0; i < U.Count && n < 4; i++)
                {
                    var u = U[i]; if (u.No == gor || !u.Sag || H.AyniAracta(u.No) || !H.KisiYeri(u.No, out var yer, out _) || yer.z > 5000 != ben.z > 5000) continue; var e = L[n++]; if (e.kisi != u.No || e.tno != u.TakimNo || e.sonAd != u.Ad) { e.kisi = u.No; e.tno = u.TakimNo; e.sonAd = u.Ad; e.no.Duz(HaritaCizimi.TakimRengi(u.TakimNo)); e.no.yazi[0].yazi = Sayilar.Al(u.TakimNo); e.no.Tazele(); e.ad.YaziKoy(u.Ad); float w = YaziOlcu.En(u.Ad, Tip.C7, 12), t = 15 + 4 + w + 4 + 30, x0 = 90 - t / 2; e.no.YerKoy(x0, 8); e.ad.YerKoy(x0 + 19, 9); e.mt.YerKoy(x0 + 23 + w, 9); e.metre = -1; e.yarali = !u.Yarali; }
                    int m = Mathf.RoundToInt(Vector3.Distance(yer, ben)); if (m != e.metre) { e.metre = m; e.mt.YaziKoy(Sayilar.Metre(m)); } if (e.yarali != u.Yarali) { e.yarali = u.Yarali; e.durum.Gorun(u.Yarali); e.can.Duz(u.Yarali ? "#ff4a30" : "#fff"); e.can.Tazele(); } e.yardim.Gorun(u.Yarali && H.YardimIstedi(u.No) && (int)(H.Zaman * 4) % 2 == 0); e.can.EnKoy(Mathf.Clamp(u.Can, 0, 100)); Yer(e, yer + new Vector3(0, u.Yarali ? .9f : 2.3f, 0));
                }
                if (ben.z <= 5000) { if (H.Isaretim.HasValue) Isr(L[k++], H.Isaretim.Value, H.BenimNo, ben); if (U != null) for (int i = 0; i < U.Count && k < 8; i++) if (U[i].No != H.M.Ben && U[i].Isaret.HasValue) Isr(L[k++], U[i].Isaret.Value, U[i].TakimNo, ben); }
            }
            for (; n < 4; n++) L[n].kok.Gorun(false); for (; k < 8; k++) L[k].kok.Gorun(false);
        }
        void Isr(Et e, Vector3 v, int no, Vector3 ben) { if (e.tno != no) { e.tno = no; e.no.RenkKoy(HaritaCizimi.TakimRengi(no)); } float dx = v.x - ben.x, dz = v.z - ben.z; int m = Mathf.RoundToInt(Mathf.Sqrt(dx * dx + dz * dz)); if (m != e.metre) { e.metre = m; e.mt.YaziKoy(Sayilar.Metre(m)); } if (v != e.isV) { e.isV = v; e.isY = v.y != 0 ? v.y : H.YerY != null ? H.YerY(v) : 0; } /* haritadan ve takımdan gelen işaretin yüksekliği yoktur: tepede yerin altına çizilmesin */ Yer(e, new Vector3(v.x, e.isY + 2.4f, v.z)); }
    }
}
