// Arayüz ağacını Unity olmadan gerçek çizim listesine (üçgenler, yazılar) döker; arayuz_png.mjs bunu PNG'ye çevirir. Üçgenler Unity'deki KutuGrafik'in çizdiğinin aynısıdır.
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Text; using SonCephe.Web.Arayuz;

public sealed class SinamaCihaz : IArayuzCihaz
{
    public int tik; public string pano = ""; public Dictionary<string, string> kayit = new Dictionary<string, string>();
    public void Tik() => tik++; public void Titret(int ms) { } public void PanoYaz(string s) => pano = s; public string PanoOku() => pano; public bool InternetVar => true;
    public string Oku(string ad, string yoksa) => kayit.TryGetValue(ad, out var v) ? v : yoksa; public void Yaz(string ad, string d) => kayit[ad] = d;
}

public sealed class Dokum : ICizici
{
    public readonly List<Ekran> L = new List<Ekran>(); readonly HashSet<Ekran> gizli = new HashSet<Ekran>(); public int uygulama; readonly string kok; public ArayuzYonetici Y; public readonly HashSet<string> eksik = new HashSet<string>();
    public Dokum(string unityKok) { kok = unityKok; }
    public void Uygula(Ekran e, Dugum k) { uygulama++; if (!L.Contains(e)) L.Add(e); }
    public void Kaldir(Ekran e) { L.Remove(e); gizli.Remove(e); }
    public void Goster(Ekran e, bool g) { if (g) gizli.Remove(e); else gizli.Add(e); }
    public void OdakBirak() { }

    StringBuilder s; SekilAgi A = new SekilAgi(); readonly Dictionary<string, (string yol, int w, int h)> R = new Dictionary<string, (string, int, int)>(); bool ilk;
    static string F(float v) => Math.Round(v, 2).ToString(CultureInfo.InvariantCulture);
    static string T(string v) { var b = new StringBuilder("\""); foreach (char c in v) if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < 32) b.Append(' '); else b.Append(c); return b.Append('"').ToString(); }
    /// <summary>Resmin dosyası ve boyu: Resources/&lt;ad&gt; ya da Art/Web/&lt;ad&gt;.</summary>
    (string yol, int w, int h) Resim(string ad)
    {
        if (R.TryGetValue(ad, out var r)) return r; string y0 = ad; if (ad.StartsWith("yerel:")) y0 = "Arayuz/" + ad.Substring(6);
        foreach (var k in new[] { "/Assets/SonCephe/Resources/", "/Assets/SonCephe/Art/Web/" }) foreach (var u in new[] { ".png", ".jpg" }) { var y = kok + k + y0 + u; if (File.Exists(y)) { Boy(y, out int w, out int h); return R[ad] = (y, w, h); } }
        eksik.Add(ad); return R[ad] = (null, 0, 0);
    }
    static void Boy(string y, out int w, out int h)
    {
        var b = File.ReadAllBytes(y); if (b[0] == 137) { w = b[16] << 24 | b[17] << 16 | b[18] << 8 | b[19]; h = b[20] << 24 | b[21] << 16 | b[22] << 8 | b[23]; return; }
        for (int i = 2; ;) { int m = b[i + 1], n = b[i + 2] << 8 | b[i + 3]; if (m >= 0xC0 && m <= 0xCF && m != 0xC4 && m != 0xC8 && m != 0xCC) { h = b[i + 5] << 8 | b[i + 6]; w = b[i + 7] << 8 | b[i + 8]; return; } i += 2 + n; }
    }
    public string Json(float olcek)
    {
        s = new StringBuilder("{\"en\":" + F(Y.En) + ",\"boy\":" + F(Y.Boy) + ",\"olcek\":" + F(olcek) + ",\"kok\":" + T(kok) + ",\"L\":["); ilk = true;
        foreach (var e in Y.Yigin) if (!gizli.Contains(e) && e.Kok != null) Ciz(e.Kok, 0, 0, 1, new float[] { 1, 0, 0, 1, 0, 0 }, new float[] { 0, 0, Y.En, Y.Boy }, 1 / olcek);
        return s.Append("]}").ToString();
    }
    static float[] Carp(float[] m, float[] n) => new[] { m[0] * n[0] + m[2] * n[1], m[1] * n[0] + m[3] * n[1], m[0] * n[2] + m[2] * n[3], m[1] * n[2] + m[3] * n[3], m[0] * n[4] + m[2] * n[5] + m[4], m[1] * n[4] + m[3] * n[5] + m[5] };
    void Ag(string doku, float[] M, float[] k, bool gri = false, bool parlak = false)
    {
        if (A.ucgen.Count == 0) return; if (!ilk) s.Append(','); ilk = false; s.Append("{\"k\":\"m\",\"t\":").Append(doku == null ? "null" : T(doku)).Append(gri ? ",\"g\":1" : parlak ? ",\"g\":2" : "").Append(",\"c\":[").Append(string.Join(",", Array.ConvertAll(k, F))).Append("],\"v\":[");
        for (int i = 0; i < A.nokta.Count; i++) { var p = A.nokta[i]; if (i > 0) s.Append(','); s.Append(F(M[0] * p.x + M[2] * p.y + M[4])).Append(',').Append(F(M[1] * p.x + M[3] * p.y + M[5])).Append(',').Append(p.c.r).Append(',').Append(p.c.g).Append(',').Append(p.c.b).Append(',').Append(p.c.a).Append(',').Append(p.u.ToString("0.#####", CultureInfo.InvariantCulture)).Append(',').Append(p.v.ToString("0.#####", CultureInfo.InvariantCulture)); }
        s.Append("],\"i\":[").Append(string.Join(",", A.ucgen)).Append("]}");
    }
    void Ciz(Dugum d, float ox, float oy, float sd, float[] M, float[] k, float px)
    {
        if (d.gizli || d.sonuk) return; sd *= d.saydam; if (!float.IsNaN(d.solma)) sd *= d.solma; if (sd <= 0) return;
        float x = d.x + d.oteX * .01f * d.w + d.otePx, y = d.y + d.oteY * .01f * d.h + d.otePy; M = Carp(M, new[] { 1f, 0, 0, 1, x, y });
        if (d.donme != 0 || d.olcek != 1) { float a = d.donme * (float)Math.PI / 180, c = (float)Math.Cos(a) * d.olcek, n = (float)Math.Sin(a) * d.olcek, w = d.w / 2, h = d.h / 2; M = Carp(M, new[] { c, n, -n, c, w - c * w + n * h, h - n * w - c * h }); }
        A.Temizle(); Sekil.Kutu(d, A, px, sd); Ag(null, M, k);
        if (d.resim != null) { var r = Resim(d.resim); A.Temizle(); float rw = r.w, rh = r.h; if (d.kesit != null) { rw *= d.kesit[2]; rh *= d.kesit[3]; } if (r.yol != null) { Sekil.Resim(d, A, rw, rh, px, sd); Ag(r.yol, M, k, d.gri, d.parlak); } }
        if (d.cizim != null) { string yol = null; if (d.cizimResim != null) yol = Resim(d.cizimResim).yol; if (d.cizimResim == null || yol != null) { A.Temizle(); Dugum.gecis = !d.onden; d.cizim(d, A, px); Dugum.gecis = false; if (sd < 1) for (int i = 0; i < A.nokta.Count; i++) { var n = A.nokta[i]; n.c = n.c.Alfa(sd); A.nokta[i] = n; } Ag(yol, M, k); } }
        if (d.simge != null)
        {
            if (Simgeler.Al(d.simge, out var q)) { var e = d.sigdir; d.sigdir = Sigdir.Icer; d.kesit = new[] { (float)q.x / Simgeler.En(q.atlas), (float)q.y / Simgeler.Boy(q.atlas), (float)q.w / Simgeler.En(q.atlas), (float)q.h / Simgeler.Boy(q.atlas) }; A.Temizle(); Sekil.Resim(d, A, q.w, q.h, px, sd); d.sigdir = e; Ag(kok + "/Assets/SonCephe/Resources/" + Simgeler.Dosya(q.atlas) + ".png", M, k); } else eksik.Add("simge:" + d.simge);
        }
        if (d.satirlar != null) foreach (var p in d.satirlar) Yaz(d, p.yazi, p.x, p.taban, p.boy, p.tip, p.renkli ? p.renk : d.renk, sd, M, k);
        if (d.giris != null) { var g = d.giris; bool b = g.deger.Length == 0; float gy = d.kU + d.icU, gh = d.h - gy - d.icA - d.kA; string yz = b ? g.yer ?? "" : g.tur == GirisTuru.Sifre ? new string('•', g.deger.Length) : g.deger; float gw = YaziOlcu.En(yz, g.tip, g.boy), gx = g.hiza == 1 ? (d.w - gw) / 2 : d.icS + d.kS; float tb = g.tur == GirisTuru.CokSatir ? gy + YaziOlcu.Ust(g.tip) * g.boy : gy + gh / 2 + (YaziOlcu.Ust(g.tip) - YaziOlcu.Alt(g.tip)) * g.boy / 2; Yaz(d, yz, gx, tb, g.boy, g.tip, b ? g.yerRenk : g.renk, sd, M, k); }
        if (d.sahne != null) { if (!ilk) s.Append(','); ilk = false; s.Append("{\"k\":\"s\",\"s\":").Append(T(d.sahne)).Append(",\"d\":[").Append(F(M[4])).Append(',').Append(F(M[5])).Append(',').Append(F(d.w)).Append(',').Append(F(d.h)).Append("]}"); }
        var kc = k; if (d.kirp) kc = new[] { Math.Max(k[0], M[4]), Math.Max(k[1], M[5]), Math.Min(k[2], M[4] + d.w), Math.Min(k[3], M[5] + d.h) };
        var N = d.kaydir != 0 && d.kayma != 0 ? Carp(M, new[] { 1f, 0, 0, 1, d.kaydir == 2 ? -d.kayma : 0, d.kaydir == 1 ? -d.kayma : 0 }) : M;
        foreach (var c in d.cocuk) Ciz(c, 0, 0, sd, N, kc, px);
    }
    void Yaz(Dugum d, string y, float x, float t, float boy, Tip tip, Renk r, float sd, float[] M, float[] k)
    {
        if (y.Length == 0) return; if (!ilk) s.Append(','); ilk = false; s.Append("{\"k\":\"t\",\"s\":").Append(T(y)).Append(",\"m\":[").Append(string.Join(",", Array.ConvertAll(M, F))).Append("],\"x\":").Append(F(x)).Append(",\"y\":").Append(F(t)).Append(",\"b\":").Append(F(boy)).Append(",\"f\":").Append((int)tip).Append(",\"a\":").Append(F(d.harfAra)).Append(d.italik ? ",\"i\":1" : "").Append(",\"r\":[").Append(r.r).Append(',').Append(r.g).Append(',').Append(r.b).Append(',').Append(F(r.a / 255f * sd)).Append("],\"c\":[").Append(string.Join(",", Array.ConvertAll(k, F))).Append(']');
        if (d.yaziGolge != null) { s.Append(",\"g\":["); for (int i = 0; i < d.yaziGolge.Length; i++) { var g = d.yaziGolge[i]; if (i > 0) s.Append(','); s.Append('[').Append(F(g.x)).Append(',').Append(F(g.y)).Append(',').Append(F(g.bulanik)).Append(",\"rgba(").Append(g.renk.r).Append(',').Append(g.renk.g).Append(',').Append(g.renk.b).Append(',').Append(F(g.renk.a / 255f * sd)).Append(")\"]"); } s.Append(']'); }
        if (d.yaziGecis) s.Append(",\"r2\":[").Append(d.renkAlt.r).Append(',').Append(d.renkAlt.g).Append(',').Append(d.renkAlt.b).Append(',').Append(F(d.renkAlt.a / 255f * sd)).Append(']');
        s.Append('}');
    }
    public void Kaydet(string yol, float olcek = 1.5f) { File.WriteAllText(yol, Json(olcek)); if (Environment.GetEnvironmentVariable("AR_UST") != null) Ustuste(Path.GetFileNameWithoutExtension(yol)); }

    // ---- üst üste binen ve çentiğin altında kalan düğmeler (AR_UST=1)
    sealed class Yer { public Dugum d; public float x0, y0, x1, y1; public List<Dugum> ust; public string Ad => (d.ad ?? "") + "«" + Kisa(d.Metin().Trim()) + "»"; static string Kisa(string m) => m.Length > 22 ? m.Substring(0, 22) : m; public float Alan => (x1 - x0) * (y1 - y0); }
    static readonly HashSet<string> s_Yazilan = new HashSet<string>();
    void Ustuste(string sahne)
    {
        var L = new List<Yer>(); foreach (var e in Y.Yigin) if (!gizli.Contains(e) && e.Kok != null) { var l = new List<Yer>(); Topla(e.Kok, 0, 0, new float[] { 0, 0, Y.En, Y.Boy }, new List<Dugum>(), l); bool perde = e.Kok.tikla != null && e.Kok.w * e.Kok.h > Y.En * Y.Boy * .8f; if (perde) L.Clear(); L.AddRange(l); }
        void Yazdir(string s) { if (s_Yazilan.Add(s)) Console.WriteLine("  ÜST " + sahne + ": " + s); }
        for (int i = 0; i < L.Count; i++)
        {
            var a = L[i]; if (a.Alan > Y.En * Y.Boy * .2f) continue; if (a.x0 < Y.GS - 9 || a.x1 > Y.En - Y.GR + 9 || a.y0 < -3 || a.y1 > Y.Boy + 3) Yazdir($"{a.Ad} kenarda [{a.x0:F0},{a.y0:F0}–{a.x1:F0},{a.y1:F0}]");
            for (int j = i + 1; j < L.Count; j++) { var b = L[j]; if (b.Alan > Y.En * Y.Boy * .2f || b.ust.Contains(a.d) || a.ust.Contains(b.d)) continue; float w = Math.Min(a.x1, b.x1) - Math.Max(a.x0, b.x0), h = Math.Min(a.y1, b.y1) - Math.Max(a.y0, b.y0); if (w > 3 && h > 3 && w * h > .12f * Math.Min(a.Alan, b.Alan)) Yazdir($"{a.Ad} ile {b.Ad} %{100 * w * h / Math.Min(a.Alan, b.Alan):F0} [{a.x0:F0},{a.y0:F0}–{a.x1:F0},{a.y1:F0}] [{b.x0:F0},{b.y0:F0}–{b.x1:F0},{b.y1:F0}]"); }
        }
    }
    static void Topla(Dugum d, float ox, float oy, float[] k, List<Dugum> ust, List<Yer> L)
    {
        if (d.gizli || d.sonuk || d.saydam <= .02f) return; float x = ox + d.x + d.oteX * .01f * d.w + d.otePx, y = oy + d.y + d.oteY * .01f * d.h + d.otePy; float m = d.w * (1 - d.olcek) / 2, n = d.h * (1 - d.olcek) / 2; var kk = k;
        if (d.tikla != null || d.basili != null) { var r = new Yer { d = d, x0 = Math.Max(k[0], x + m), y0 = Math.Max(k[1], y + n), x1 = Math.Min(k[2], x + d.w - m), y1 = Math.Min(k[3], y + d.h - n), ust = new List<Dugum>(ust) }; if (r.x1 - r.x0 > 2 && r.y1 - r.y0 > 2) L.Add(r); }
        if (d.kirp) kk = new[] { Math.Max(k[0], x), Math.Max(k[1], y), Math.Min(k[2], x + d.w), Math.Min(k[3], y + d.h) }; ust.Add(d); float sx = d.kaydir == 2 ? d.kayma : 0, sy = d.kaydir == 1 ? d.kayma : 0; foreach (var c in d.cocuk) Topla(c, x - sx, y - sy, kk, ust, L); ust.RemoveAt(ust.Count - 1);
    }
}

/// <summary>Sınamada dokunma: adı ya da yazısı verilen en üstteki dokunulur düğümü bulur ve çalıştırır.</summary>
public static class Dokun
{
    public static Dugum Bul(ArayuzYonetici Y, string ne) { for (int i = Y.Yigin.Count - 1; i >= 0; i--) { var k = Y.Yigin[i].Kok; if (k == null) continue; var d = Ara(k, ne, true) ?? Ara(k, ne, false); if (d != null) return d; } return null; }
    static Dugum Ara(Dugum d, string ne, bool tam) { if (d.gizli) return null; for (int i = d.cocuk.Count - 1; i >= 0; i--) { var r = Ara(d.cocuk[i], ne, tam); if (r != null) return r; } if (d.tikla == null) return null; if (d.ad == ne) return d; var m = d.Metin().Trim(); return (tam ? m == ne : m.Contains(ne)) ? d : null; }
    public static bool Tikla(ArayuzYonetici Y, string ne) { var d = Bul(Y, ne); if (d == null || !d.etkin) return false; d.tikla(); return true; }
    public static bool Yaz(ArayuzYonetici Y, string ad, string deger) { for (int i = Y.Yigin.Count - 1; i >= 0; i--) { var d = Y.Yigin[i].Kok?.Bul(ad); if (d?.giris != null) { if (d.giris.enCok > 0 && deger.Length > d.giris.enCok) deger = deger.Substring(0, d.giris.enCok); d.giris.deger = deger; d.giris.degisti?.Invoke(deger); return true; } } return false; }
}
