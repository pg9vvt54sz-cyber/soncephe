using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Savaş gemisi göstergeleri (web/gemi1915.js #gm15): yer düğmeleri, makine telgrafı, köprü ve dış görüş, hız ya da mesafe kutuları, kule dolumu, uyarı.</summary>
    public sealed class GemiEkrani : HudEkrani
    {
        public override int Kat => -7; const string Golge = "0 1px 2px #000"; static readonly string[] Yer = { "DÜMEN", "BAŞ TOPU", "KIÇ TOPU", "GÜVERTE" }, Yol = { "TAM YOL", "YARIM YOL", "AĞIR YOL", "STOP", "TORNİSTAN" };
        int imza = -1; readonly Dugum[] b = new Dugum[4], s = new Dugum[4]; Dugum uyari, isr, isrYz, dol, cub; float sC = -1; bool sH;
        bool Var => D.gemi.var && !H.MacBitti && !H.Izle && !H.Revirde && !H.Duzenleniyor && !H.HaritaAcik; int Imza() { var g = D.gemi; return !Var ? 0 : 1 | g.tur << 1 | g.koltuk << 3 | g.yol << 7 | (g.dis ? 1 : 0) << 10 | g.dolu << 11 | Takim << 15; }
        int Takim => H.M != null ? H.M.Uyeler.Count + 1 : 1;

        public override Dugum Ciz()
        {
            imza = Imza(); uyari = isr = isrYz = dol = cub = null; sC = -1; var y = Yuzey(); if (imza == 0) return y; var g = D.gemi; bool kisa = H.Y.Boy <= 450; float x0 = 14 + H.Y.GS, ky = kisa ? Mathf.Max(54, 32 + H.Y.GU + 21 * Takim) /* web'de 54: takım kartlarının üstüne biniyordu */ : H.Y.Boy * .36f, kw = kisa ? 84 : 96, kh = kisa ? 38 : 40, ar = kisa ? 6 : 7;
            for (int i = 0; i < 4; i++)
            {
                int k = i; bool ben = i < 3 ? g.koltuk == i : g.tur == 2, dolu = i < 3 && !ben && (g.dolu >> i & 1) != 0; var d = Kutu(x0 + (kisa ? i % 2 * (kw + ar) : 0), ky + (kisa ? i / 2 : i) * (kh + ar), kw, kh).Zemin(ben ? "rgba(70,56,22,.78)" : "rgba(16,18,16,.62)").KenarS(4, ben ? "#f4d27a" : "rgba(255,255,255,.35)").Ad("gmK" + i).Ekle(Dugum.Yaz(Yer[i], kisa ? 16 : 17, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge(Golge).Mutlak((kh - (kisa ? 16 : 17)) / 2, 0, float.NaN, 0)).Tikla(() => { if (D.gemi.koltukSec != null) D.gemi.koltukSec(k); }); if (dolu) d.Saydam(.5f); y.Ekle(d);
            }
            if (g.tur == 0)
            {
                float tx = H.Y.En - H.Y.GR - 20 - 112, ty = kisa ? 144 : H.Y.Boy * .30f, ih = kisa ? 26 : 34, ip = kisa ? 4 : 6; y.Ekle(Kutu(tx, ty, 112, ip * 2 + 15 + ih * 5).Zemin("rgba(16,18,16,.62)").KenarR(4, "#d9a441").Ekle(Dugum.Yaz("MAKİNE", 12, Tip.C6, "#e2d9c0").Tek().YOrta().Lh(15 / 12f).Mutlak(ip, 4, float.NaN, 0)));
                for (int i = 0; i < 5; i++) { int k = i; bool on = g.yol == i; y.Ekle(Kutu(tx, ty + ip + 15 + i * ih, 108, ih).Zemin(on ? "#d9a441" : "rgba(0,0,0,.01)").Ad("gmT" + i).Ekle(Dugum.Yaz(Yol[i], kisa ? 16 : 17, Tip.C7, on ? "#17140c" : "#d8d2c0").Tek().YOrta().Lh(1).Mutlak((ih - (kisa ? 16 : 17)) / 2, 0, float.NaN, 0)).Tikla(() => { if (D.gemi.gazVer != null) D.gemi.gazVer(k); })); }
                float gh = kisa ? 32 : 36; y.Ekle(Kutu(tx, kisa ? 308 : H.Y.Boy * .30f + 206, 112, gh).Zemin("rgba(16,18,16,.62)").KenarR(4, "rgba(255,255,255,.35)").Ad("gmG").Ekle(Dugum.Yaz(g.dis ? "KÖPRÜDEN BAK" : "DIŞ GÖRÜŞ", 16, Tip.C7, "#fff").Tek().YOrta().Lh(1).Mutlak((gh - 16) / 2, 4, float.NaN, 0)).Tikla(() => { if (D.gemi.disDegis != null) D.gemi.disDegis(); }));
            }
            var kutu = Dugum.Satir().Bosluk(20).Ic(5, 16, 8, 16).Zemin("rgba(16,18,16,.66)").KenarA(3, "#d9a441"); for (int i = 0; i < 4; i++) kutu.Ekle(Dugum.Sutun(b[i] = Dugum.Yaz("", 21, Tip.C7, "#fff").Tek().YOrta().Lh(23 / 21f).YGolge(Golge).EnAz(50), s[i] = Dugum.Yaz("", 13, Tip.C6, "#e2d9c0").Tek().YOrta().Lh(14 / 13f).YGolge(Golge))); y.Ekle(Dugum.Satir(kutu).Dagit(Dagit.Orta).Mutlak(float.NaN, 0, 12 + H.Y.GA, 0));
            y.Ekle(Dugum.Satir(uyari = Dugum.Yaz("", 20, Tip.C7, "#fff").Tek().Ara(.8f).Lh(1.2f).Ic(4, 16, 4, 16).Zemin("rgba(120,26,14,.78)")).Dagit(Dagit.Orta).Mutlak(H.Y.Boy * .23f, 0, float.NaN, 0)); uyari.sonuk = true;
            if (g.tur == 1)
            {
                y.Ekle(dol = Kutu(H.Y.En / 2 - 95, H.Y.Boy - H.Y.GA - 64 - 4, 190, 4).Zemin("rgba(255,255,255,.2)").Ekle(cub = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#f4d27a"))); y.Ekle(isr = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).En(90).Boy(32).Ekle(isrYz = Dugum.Yaz("", 19, Tip.C7, "#fff").Tek().YOrta().Lh(20 / 19f).YGolge(Golge).Mutlak(0, 0, float.NaN, 0), new Dugum().Mutlak(22, float.NaN, float.NaN, 39).En(12).Boy(8).Cizim(OkCiz)));
            }
            return y;
        }
        readonly Kalem K = new Kalem(); static readonly float[] s_Ok = { 0, 0, 12, 0, 6, 8 }; void OkCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 0, 0, 1, px); K.Cokgen(s_Ok, "#ff3a2a", 6, 3); }

        void Yaz(int i, string a, string c) { b[i].YaziKoy(a); s[i].YaziKoy(c); } readonly int[] _son = { int.MinValue, 0, 0, 0 };
        public override void Kare(float dt)
        {
            if (dt > 0 && imza != Imza()) { Yenile(); return; } if (imza == 0) return; var g = D.gemi; var h = D.havan; bool u = !string.IsNullOrEmpty(g.uyari); uyari.Gorun(u); if (u) uyari.YaziKoy(g.uyari);
            int a = g.tur == 1 ? Mathf.RoundToInt(h.uzaklik) : g.hiz, c = g.tur == 1 ? Mathf.RoundToInt(h.yukselis * 10) : g.rota, e = g.tur == 1 ? h.mermi : g.dumen; if (dt <= 0 || a != _son[0] || c != _son[1] || e != _son[2] || g.can != _son[3])
            {
                _son[0] = a; _son[1] = c; _son[2] = e; _son[3] = g.can; Yaz(3, "%" + g.can, "Gövde"); if (g.tur == 1) { string m = Sayilar.Metre(a); Yaz(0, m, "Mesafe"); isrYz.YaziKoy(m); Yaz(1, (c / 10f).ToString("0.0", Kit.Tr) + "°", "Yükseliş"); Yaz(2, h.mermi + " / " + h.enCok, "Mermi"); } else { Yaz(0, g.hiz + " mil", "Hız"); Yaz(1, g.rota + "°", "Rota"); Yaz(2, g.dumen == 0 ? "0" : Mathf.Abs(g.dumen) + (g.dumen < 0 ? " İ" : " S"), "Dümen"); }
            }
            if (g.tur != 1) return; float o = Mathf.Clamp01(h.dolum); if (Mathf.Abs(o - sC) > .004f) { sC = o; cub.EnKoy(190 * o); } if (h.hazir != sH || dt <= 0) { sH = h.hazir; cub.BoyaKoy(sH ? "#7fd07a" : "#f4d27a"); } bool gr = h.isaretVar && H.Ekrana(h.isaret, out _, out _); if (gr) { H.Ekrana(h.isaret, out float x, out float y); isr.YerKoy(x - 45, Mathf.Clamp(y, 40, H.Y.Boy - 96) - 34); } isr.Gorun(gr);
        }
    }
}
