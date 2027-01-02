using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Savaş gemisi göstergeleri (web/gemi1915.js #gm15): yer düğmeleri, makine telgrafı, köprü ve dış görüş, hız ya da mesafe kutuları, kule dolumu, uyarı; haritadan verilen hedefin düğmesi ve sayacı. Büyük harita açıkken yer düğmeleri, hedef düğmesi ve sayaç kalır.</summary>
    public sealed class GemiEkrani : HudEkrani
    {
        public override int Kat => -7; const string Golge = "0 1px 2px #000"; static readonly string[] Yer = { "DÜMEN", "BAŞ TOPU", "KIÇ TOPU", "GÜVERTE" }, Yol = { "TAM YOL", "YARIM YOL", "AĞIR YOL", "STOP", "TORNİSTAN" };
        int imza = -1; readonly Dugum[] b = new Dugum[4], s = new Dugum[4]; Dugum uyari, isr, isrYz, dol, cub, hedef; float sC = -1; bool sH;
        bool Var => D.gemi.var && !H.MacBitti && !H.Izle && !H.Revirde && !H.Duzenleniyor; bool HdfVar => D.gemi.tur < 2 && (D.gemi.emir || H.Isaretim.HasValue); int Imza() { var g = D.gemi; return !Var ? 0 : 1 | g.tur << 1 | g.koltuk << 3 | g.yol << 7 | (g.dis ? 1 : 0) << 10 | g.dolu << 11 | Takim << 15 | (H.HaritaAcik ? 1 : 0) << 20 | (HdfVar ? D.gemi.emir ? 2 : 1 : 0) << 21 | YerImza() << 23; } int YerImza() { H.GemiYerlesimi(); var a = H.GemiYerleri; var t = H.GemiTelgrafi; var h = H.GemiHedefi; return (int)(a.x * 3 + a.y * 7 + t.x * 11 + t.y * 13 + h.x * 17 + h.y * 19 + H.GemiSutun) & 255; }
        int Takim => H.M != null ? H.M.Uyeler.Count + 1 : 1;

        public override Dugum Ciz()
        {
            imza = Imza(); uyari = isr = isrYz = dol = cub = hedef = null; sC = -1; var y = Yuzey(); if (imza == 0) return y; var g = D.gemi; bool kisa = H.Y.Boy <= 450; H.GemiYerlesimi(); var yr = H.GemiYerleri; int su = H.GemiSutun; float x0 = yr.x, ky = yr.y, kw = kisa ? 84 : 96, kh = kisa ? 38 : 40, ar = kisa ? 6 : 7;
            for (int i = 0; i < 4; i++)
            {
                int k = i; bool ben = i < 3 ? g.koltuk == i : g.tur == 2, dolu = i < 3 && !ben && (g.dolu >> i & 1) != 0; var d = Kutu(x0 + i % su * (kw + ar), ky + i / su * (kh + ar), kw, kh).Zemin(ben ? "rgba(70,56,22,.78)" : "rgba(16,18,16,.62)").KenarS(4, ben ? "#f4d27a" : "rgba(255,255,255,.35)").Ad("gmK" + i).Ekle(Dugum.Yaz(Yer[i], kisa ? 16 : 17, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge(Golge).Mutlak((kh - (kisa ? 16 : 17)) / 2, 0, float.NaN, 0)).Tikla(() => { if (D.gemi.koltukSec != null) D.gemi.koltukSec(k); }); if (dolu) d.Saydam(.5f); y.Ekle(d);
            }
            bool har = H.HaritaAcik; float orta = har ? H.Y.En - BuyukHaritaEkrani.Sol(H) : 0;
            if (HdfVar)
            {
                float hy = kisa ? 16 : 17; y.Ekle(Kutu(H.GemiHedefi.x, H.GemiHedefi.y, 122, kh).Zemin("rgba(96,24,14,.8)").KenarS(4, "#ff5a3c").Ad("gmHdf").Ekle(Dugum.Yaz(g.emir ? "HEDEFİ BIRAK" : "İŞARETE ATEŞ", hy, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge(Golge).Mutlak((kh - hy) / 2, 0, float.NaN, 0)).Tikla(HedefBas));
            }
            y.Ekle(Dugum.Satir(hedef = Dugum.Yaz("", 18, Tip.C7, "#fff").Tek().Lh(1.2f).Ic(4, 14, 4, 14).Zemin("rgba(16,18,16,.72)").KenarS(4, "#ff5a3c")).Dagit(Dagit.Orta).Mutlak(72 + H.Y.GU, orta, float.NaN, 0)); hedef.sonuk = true;
            if (g.tur == 0 && !har)
            {
                float tx = H.GemiTelgrafi.x, ty = H.GemiTelgrafi.y, ih = (kisa ? 26 : 34) - ((kisa ? 196 : 242) - H.GemiTelgrafi.height) / 5, ip = kisa ? 4 : 6; y.Ekle(Kutu(tx, ty, 112, ip * 2 + 15 + ih * 5).Zemin("rgba(16,18,16,.62)").KenarR(4, "#d9a441").Ekle(Dugum.Yaz("MAKİNE", 12, Tip.C6, "#e2d9c0").Tek().YOrta().Lh(15 / 12f).Mutlak(ip, 4, float.NaN, 0)));
                for (int i = 0; i < 5; i++) { int k = i; bool on = g.yol == i; y.Ekle(Kutu(tx, ty + ip + 15 + i * ih, 108, ih).Zemin(on ? "#d9a441" : "rgba(0,0,0,.01)").Ad("gmT" + i).Ekle(Dugum.Yaz(Yol[i], kisa ? 16 : 17, Tip.C7, on ? "#17140c" : "#d8d2c0").Tek().YOrta().Lh(1).Mutlak((ih - (kisa ? 16 : 17)) / 2, 0, float.NaN, 0)).Tikla(() => { if (D.gemi.gazVer != null) D.gemi.gazVer(k); })); }
                float gh = kisa ? 32 : 36; y.Ekle(Kutu(tx, H.GemiTelgrafi.yMax - gh, 112, gh).Zemin("rgba(16,18,16,.62)").KenarR(4, "rgba(255,255,255,.35)").Ad("gmG").Ekle(Dugum.Yaz(g.dis ? "KÖPRÜDEN BAK" : "DIŞ GÖRÜŞ", 16, Tip.C7, "#fff").Tek().YOrta().Lh(1).Mutlak((gh - 16) / 2, 4, float.NaN, 0)).Tikla(() => { if (D.gemi.disDegis != null) D.gemi.disDegis(); }));
            }
            var kutu = Dugum.Satir().Bosluk(14).Ic(5, 16, 8, 16).Zemin("rgba(16,18,16,.66)").KenarA(3, "#d9a441"); for (int i = 0; i < 4; i++) kutu.Ekle(Dugum.Sutun(b[i] = Dugum.Yaz("", 21, Tip.C7, "#fff").Tek().YOrta().Lh(23 / 21f).YGolge(Golge).EnAz(i == 2 ? 66 : 58), s[i] = Dugum.Yaz("", 13, Tip.C6, "#e2d9c0").Tek().YOrta().Lh(14 / 13f).YGolge(Golge))); if (!har) y.Ekle(Dugum.Satir(kutu).Dagit(Dagit.Orta).Mutlak(float.NaN, 0, 12 + H.Y.GA, 0));
            y.Ekle(Dugum.Satir(uyari = Dugum.Yaz("", 20, Tip.C7, "#fff").Tek().Ara(.8f).Lh(1.2f).Ic(4, 16, 4, 16).Zemin("rgba(120,26,14,.78)")).Dagit(Dagit.Orta).Mutlak(Mathf.Max(H.Y.Boy * .23f, 72 + H.Y.GU + 36) /* hedef sayacının altında */, orta, float.NaN, 0)); uyari.sonuk = true;
            if (g.tur == 1 && !har)
            {
                y.Ekle(dol = Kutu(H.Y.En / 2 - 95, H.Y.Boy - H.Y.GA - 64 - 4, 190, 4).Zemin("rgba(255,255,255,.2)").Ekle(cub = new Dugum().Mutlak(0, float.NaN, 0, 0).Zemin("#f4d27a"))); y.Ekle(isr = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).En(90).Boy(32).Ekle(isrYz = Dugum.Yaz("", 19, Tip.C7, "#fff").Tek().YOrta().Lh(20 / 19f).YGolge(Golge).Mutlak(0, 0, float.NaN, 0), new Dugum().Mutlak(22, float.NaN, float.NaN, 39).En(12).Boy(8).Cizim(OkCiz)));
            }
            return y;
        }
        void HedefBas() { var g = D.gemi; if (g.emir) { if (g.hedefBirak != null) g.hedefBirak(); return; } if (H.Isaretim.HasValue && g.haritaHedef != null) g.haritaHedef(H.Isaretim.Value); }
        readonly Kalem K = new Kalem(); static readonly float[] s_Ok = { 0, 0, 12, 0, 6, 8 }; void OkCiz(Dugum d, SekilAgi A, float px) { K.Bas(A, 0, 0, 1, px); K.Cokgen(s_Ok, "#ff3a2a", 6, 3); }

        void Yaz(int i, string a, string c) { b[i].YaziKoy(a); s[i].YaziKoy(c); } readonly int[] _son = { int.MinValue, 0, 0, 0 };
        public override void Kare(float dt)
        {
            if (dt > 0 && imza != Imza()) { Yenile(); return; } if (imza == 0) return; var g = D.gemi; var h = D.havan; bool u = !string.IsNullOrEmpty(g.uyari); uyari.Gorun(u); if (u) uyari.YaziKoy(g.uyari); bool hv = !string.IsNullOrEmpty(g.hedef); hedef.Gorun(hv); if (hv) hedef.YaziKoy(g.hedef); if (H.HaritaAcik) return;
            int a = g.tur == 1 ? Mathf.RoundToInt(h.uzaklik) : g.hiz, c = g.tur == 1 ? Mathf.RoundToInt(h.yukselis * 10) : g.rota, e = g.tur == 1 ? h.mermi : g.dumen; if (dt <= 0 || a != _son[0] || c != _son[1] || e != _son[2] || g.can != _son[3])
            {
                _son[0] = a; _son[1] = c; _son[2] = e; _son[3] = g.can; Yaz(3, "%" + g.can, "Gövde"); if (g.tur == 1) { string m = a < 0 ? "–" : Sayilar.Metre(a); Yaz(0, m, "Mesafe"); isrYz.YaziKoy(m); Yaz(1, (c / 10f).ToString("0.0", Kit.Tr) + "°", "Yükseliş"); Yaz(2, h.mermi + " / " + h.enCok, "Mermi"); } else { Yaz(0, g.hiz + " mil", "Hız"); Yaz(1, g.rota + "°", "Rota"); Yaz(2, g.dumen == 0 ? "0" : Mathf.Abs(g.dumen) + (g.dumen < 0 ? " İ" : " S"), "Dümen"); }
            }
            if (g.tur != 1) return; float o = Mathf.Clamp01(h.dolum); if (Mathf.Abs(o - sC) > .004f) { sC = o; cub.EnKoy(190 * o); } if (h.hazir != sH || dt <= 0) { sH = h.hazir; cub.BoyaKoy(sH ? "#7fd07a" : "#f4d27a"); } bool gr = h.isaretVar && H.Ekrana(h.isaret, out _, out _); if (gr) { H.Ekrana(h.isaret, out float x, out float y); isr.YerKoy(x - 45, Mathf.Clamp(y, 40, H.Y.Boy - 96) - 34); } isr.Gorun(gr);
        }
    }

    /// <summary>Görünen gemilerin üstündeki yazı (web/gemi1915.js #gmE): düşman bindiyse kırmızı DÜŞMAN GEMİSİ, takım bindiyse yeşil DOST GEMİ; altında uzaklık. Kimin bindiği ve gövdesi yazmaz.</summary>
    public sealed class GemiEtiketEkrani : HudEkrani
    {
        public override int Kat => -12; const string Golge = "0 1px 2px #000,0 0 4px #000"; readonly Dugum[] L = new Dugum[6], ad = new Dugum[6], mt = new Dugum[6]; readonly int[] metre = new int[6];
        public override Dugum Ciz()
        {
            var y = Yuzey(); for (int i = 0; i < L.Length; i++) { L[i] = new Dugum { sonuk = true }.Mutlak(0, float.NaN, float.NaN, 0).En(180).Boy(36).Ekle(ad[i] = Dugum.Yaz("", 17, Tip.C7, "#ff5646").Tek().YOrta().Lh(1.1f).Ara(.4f).YGolge(Golge).Mutlak(0, 0, float.NaN, 0), mt[i] = Dugum.Yaz("", 13, Tip.C6, "#fff").Tek().YOrta().Lh(1.1f).YGolge(Golge).Mutlak(19, 0, float.NaN, 0)); metre[i] = -1; y.Ekle(L[i]); } return y;
        }
        public override void Kare(float dt)
        {
            if (L[0] == null) return; var E = D.gemi.etiketler; bool ac = !H.MacBitti && !H.Revirde && !H.Duzenleniyor && !H.HaritaAcik; for (int i = 0; i < L.Length; i++)
            {
                bool g = ac && i < E.Count; float x = 0, y = 0; if (g) { g = H.Ekrana(E[i].konum, out x, out y); g = g && x > -H.Y.En * .025f && x < H.Y.En * 1.025f && y > -H.Y.Boy * .05f && y < H.Y.Boy * 1.05f; } if (g) { ad[i].YaziKoy(E[i].dost ? "DOST GEMİ" : "DÜŞMAN GEMİSİ"); ad[i].RenkKoy(E[i].dost ? "#8fe6a0" : "#ff5646"); if (metre[i] != E[i].metre) { metre[i] = E[i].metre; mt[i].YaziKoy(Sayilar.Metre(metre[i])); } L[i].YerKoy(x - 90, Mathf.Clamp(y, 84, H.Y.Boy) - 36); } L[i].Gorun(g);
            }
        }
    }
}
