// Yerleşim motorunu tarayıcıyla karşılaştırmak için rastgele ağaçlar kurar; aynı ağacı HTML ve kendi sonucuyla yazar. Karşılaştırma: yerlesim_web.mjs
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Text; using SonCephe.Web.Arayuz;
static class YerlesimTesti
{
    static Random R; static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture); static bool S(double p) => R.NextDouble() < p; static readonly string[] K = { "Son", "Cephe", "Envanter", "ve", "Sezon", "görevleri", "150", "UC", "ışık", "Şampiyon", "bir", "a" };
    static string Oz(Olcu o) => o.yuzde == 0 ? F(o.px) + "px" : $"calc({F(o.yuzde)}% + {F(o.px)}px)";
    static Dugum Uret(int der)
    {
        Dugum d; bool yaz = der == 0 || S(.3);
        if (yaz) { var b = new StringBuilder(); int n = R.Next(1, 9); for (int i = 0; i < n; i++) b.Append(i > 0 ? " " : "").Append(K[R.Next(K.Length)]); d = Dugum.Yaz(b.ToString(), 10 + R.Next(12), (Tip)R.Next(6)).Lh(1.2f + R.Next(4) * .1f); if (S(.3)) d.Tek(); if (S(.4)) d.yaziHiza = R.Next(3); if (S(.2)) d.Ara(R.Next(3)); }
        else
        {
            d = new Dugum(); int t = R.Next(5); if (t == 0) { d.Izgara(R.Next(1, 5)); if (der == 3 && S(.3)) d.IzgaraEn(60 + R.Next(80)); d.kolonlar = d.kolonAz > 0 ? null : d.kolonlar; } else if (t < 3) d.dizim = Dizim.Satir;
            d.Bosluk(R.Next(4) * 4); if (S(.2)) d.satirBosluk = R.Next(10); if (d.dizim != Dizim.Izgara) { d.Dagit((Dagit)R.Next(6)); d.Diz((Hiza)R.Next(1, 5)); if (d.dizim == Dizim.Satir && S(.3)) d.Sar(); }
            int n = R.Next(1, 5); for (int i = 0; i < n; i++) { var c = Uret(der - 1); if (d.dizim == Dizim.Izgara) { if (float.IsNaN(c.disR)) c.disR = 0; if (float.IsNaN(c.disS)) c.disS = 0; } d.Ekle(c); }
            if (S(.25)) { var m = Uret(0); m.Mutlak(S(.5) ? R.Next(9) : float.NaN, S(.5) ? R.Next(9) : float.NaN, S(.5) ? R.Next(9) : float.NaN, S(.5) ? R.Next(9) : float.NaN); if (!m.ust.var && !m.alt.var) m.ust = 0f; if (!m.sol.var && !m.sag.var) m.sol = 0f; if (S(.3)) m.Boy(30); m.kendi = Hiza.Kendiliginden; m.Dis(0); d.Ekle(m); }
        }
        if (S(.3)) d.Ic(R.Next(8), R.Next(12), R.Next(8), R.Next(12)); if (S(.2)) d.Kenar(R.Next(1, 4), "#fff"); if (S(.2)) d.Dis(R.Next(6), S(.2) ? float.NaN : R.Next(6), R.Next(6), S(.2) ? float.NaN : R.Next(6));
        if (S(.2)) d.En(40 + R.Next(160)); if (S(.2)) d.Boy(16 + R.Next(80)); if (S(.25)) d.Esne(R.Next(1, 3)); else if (S(.15)) d.Buyu(R.Next(1, 3)); if (S(.12)) d.EnCok(60 + R.Next(100)); if (S(.12)) d.EnAz(30 + R.Next(60)); if (S(.1)) d.BoyAz(20 + R.Next(40)); if (S(.12)) d.Kendi((Hiza)R.Next(1, 5));
        return d;
    }
    static readonly string[] J = { "flex-start", "center", "flex-end", "space-between", "space-around", "space-evenly" }, H = { "auto", "stretch", "flex-start", "center", "flex-end", "baseline" };
    static void Html(Dugum d, StringBuilder b, Dizim ust)
    {
        b.Append("<div style=\""); string M(float v) => float.IsNaN(v) ? "auto" : F(v) + "px";
        if (d.yazi != null) b.Append($"font:{F(d.yaziBoy)}px/{F(d.satirYuk * d.yaziBoy)}px T{(int)d.tip};letter-spacing:{F(d.harfAra)}px;text-align:{(d.yaziHiza == 0 ? "left" : d.yaziHiza == 1 ? "center" : "right")};{(d.tek ? "white-space:nowrap;overflow:hidden;text-overflow:ellipsis;" : "")}");
        else if (d.dizim == Dizim.Izgara) b.Append($"display:grid;grid-template-columns:{(d.kolonAz > 0 ? $"repeat(auto-fill,minmax({F(d.kolonAz)}px,1fr))" : $"repeat({d.kolonlar.Length},minmax(0,1fr))")};align-content:start;"); else b.Append($"display:flex;flex-direction:{(d.dizim == Dizim.Satir ? "row" : "column")};justify-content:{J[(int)d.dagit]};align-items:{H[(int)d.hiza]};{(d.sar ? "flex-wrap:wrap;" : "")}");
        b.Append($"gap:{(float.IsNaN(d.satirBosluk) ? F(d.bosluk) : F(d.satirBosluk))}px {F(d.bosluk)}px;padding:{M(d.icU)} {M(d.icR)} {M(d.icA)} {M(d.icS)};margin:{M(d.disU)} {M(d.disR)} {M(d.disA)} {M(d.disS)};border:{F(d.kU)}px solid;");
        if (d.en.var) b.Append("width:" + Oz(d.en) + ";"); if (d.boy.var) b.Append("height:" + Oz(d.boy) + ";"); if (d.enAz.var) b.Append("min-width:" + Oz(d.enAz) + ";"); if (d.enCok.var) b.Append("max-width:" + Oz(d.enCok) + ";"); if (d.boyAz.var) b.Append("min-height:" + Oz(d.boyAz) + ";");
        b.Append($"flex:{F(d.buyu)} {F(d.kucul)} {(d.taban.var ? Oz(d.taban) : "auto")};"); if (d.kendi != Hiza.Kendiliginden) b.Append("align-self:" + H[(int)d.kendi] + ";"); if (d.mutlak) { b.Append("position:absolute;"); if (d.ust.var) b.Append("top:" + Oz(d.ust) + ";"); if (d.sag.var) b.Append("right:" + Oz(d.sag) + ";"); if (d.alt.var) b.Append("bottom:" + Oz(d.alt) + ";"); if (d.sol.var) b.Append("left:" + Oz(d.sol) + ";"); }
        b.Append("\">"); if (d.yazi != null) b.Append(d.yazi[0].yazi); foreach (var c in d.cocuk) Html(c, b, d.dizim); b.Append("</div>");
    }
    static void Sonuc(Dugum d, float x, float y, List<string> l) { x += d.x; y += d.y; l.Add($"[{F(x)},{F(y)},{F(d.w)},{F(d.h)}]"); foreach (var c in d.cocuk) Sonuc(c, x, y, l); }
    static int Main(string[] a)
    {
        int n = int.Parse(a[1]); var b = new StringBuilder("["); for (int i = 0; i < n; i++) { R = new Random(1000 + i); var k = Uret(a.Length > 2 ? int.Parse(a[2]) : 1 + i % 3); k.mutlak = false; k.Dis(0); k.en = k.enAz = k.enCok = k.boy = k.boyAz = default; Yerlesim.Coz(k, 500, 300); var h = new StringBuilder(); k.En(500).Boy(300); Html(k, h, Dizim.Sutun); var l = new List<string>(); Sonuc(k, 0, 0, l); b.Append(i > 0 ? "," : "").Append("{\"h\":\"").Append(h.ToString().Replace("\"", "\\\"")).Append("\",\"r\":[").Append(string.Join(",", l)).Append("]}"); }
        File.WriteAllText(a[0], b.Append("]").ToString()); return 0;
    }
}
