using System;
using System.Collections.Generic;
using System.Globalization;

namespace SonCephe.Web.Arayuz
{
    /// <summary>sRGB renk (0-255), alfa çarpılmamış.</summary>
    public struct Renk
    {
        public byte r, g, b, a;
        public Renk(int r, int g, int b, int a = 255) { this.r = (byte)r; this.g = (byte)g; this.b = (byte)b; this.a = (byte)a; }
        public static readonly Renk Beyaz = new Renk(255, 255, 255);
        public Renk Alfa(float k) { var c = this; c.a = (byte)Math.Max(0, Math.Min(255, Math.Round(a * k))); return c; }
        public static Renk Ara(Renk x, Renk y, float t)
        {
            // CSS alfa çarpılmış ara değer alır: saydam uç, öbür ucun rengini solduramaz
            if (x.a == 0) { x.r = y.r; x.g = y.g; x.b = y.b; } else if (y.a == 0) { y.r = x.r; y.g = x.g; y.b = x.b; }
            return new Renk((int)(x.r + (y.r - x.r) * t + .5f), (int)(x.g + (y.g - x.g) * t + .5f), (int)(x.b + (y.b - x.b) * t + .5f), (int)(x.a + (y.a - x.a) * t + .5f));
        }
        public bool Ayni(Renk o) => r == o.r && g == o.g && b == o.b && a == o.a;
        public static implicit operator Renk(string css) => Css.Renk(css);
    }

    /// <summary>Tek zemin katmanı: düz renk, doğrusal ya da dairesel geçiş.</summary>
    public sealed class Katman
    {
        public Renk duz; public bool gecis, dairesel;
        /// <summary>Doğrusal: CSS açısı (derece, 0 yukarı, saat yönü).</summary>
        public float aci = 180;
        /// <summary>Dairesel: merkez (0-1) ve yarıçap oranları (kutunun en ve boyuna göre).</summary>
        public float mx = .5f, my = .5f; public bool daire;
        public Renk[] renk; public float[] yer;
    }

    /// <summary>Kutu gölgesi: kayma, bulanıklık, yayılma.</summary>
    public struct Golge { public float x, y, bulanik, yay; public Renk renk; public bool ic; }

    /// <summary>
    /// Web stillerindeki renk, geçiş ve gölge yazımını çözer ("#e8b23a", "rgba(16,19,23,.86)", "linear-gradient(100deg,#ffd21f,#ffb10f 55%,#ff8a00)", "0 6px 24px rgba(…)").
    /// Sonuçlar yazıya göre saklanır: aynı stil bir kez çözülür.
    /// </summary>
    public static class Css
    {
        static readonly Dictionary<string, Renk> R = new Dictionary<string, Renk>(StringComparer.Ordinal);
        static readonly Dictionary<string, Katman[]> K = new Dictionary<string, Katman[]>(StringComparer.Ordinal);
        static readonly Dictionary<string, Golge[]> G = new Dictionary<string, Golge[]>(StringComparer.Ordinal);

        public static Renk Renk(string s)
        {
            if (string.IsNullOrEmpty(s)) return default;
            if (!R.TryGetValue(s, out var c)) R[s] = c = Coz(s.Trim());
            return c;
        }
        public static float Sayi(string s)
        {
            int n = s.Length; while (n > 0 && !(char.IsDigit(s[n - 1]) || s[n - 1] == '.')) n--;
            return float.TryParse(s.Substring(0, n), NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : 0;
        }
        static Renk Coz(string s)
        {
            if (s[0] == '#')
            {
                int H(int i) { char c = s[i]; return c <= '9' ? c - '0' : (c | 32) - 'a' + 10; }
                if (s.Length <= 5) return new Renk(H(1) * 17, H(2) * 17, H(3) * 17, s.Length == 5 ? H(4) * 17 : 255);
                return new Renk(H(1) * 16 + H(2), H(3) * 16 + H(4), H(5) * 16 + H(6), s.Length == 9 ? H(7) * 16 + H(8) : 255);
            }
            int p = s.IndexOf('(');
            if (p > 0)
            {
                var d = s.Substring(p + 1, s.Length - p - 2).Split(',');
                float a = d.Length > 3 ? Sayi(d[3]) * (d[3].EndsWith("%") ? .01f : 1) : 1;
                return new Renk((int)Sayi(d[0]), (int)Sayi(d[1]), (int)Sayi(d[2]), (int)Math.Round(a * 255));
            }
            switch (s) { case "transparent": case "none": return default; case "white": return new Renk(255, 255, 255); case "black": return new Renk(0, 0, 0); }
            throw new ArgumentException("bilinmeyen renk: " + s);
        }

        /// <summary>Parantez dışındaki ayraçtan böler.</summary>
        static List<string> Bol(string s, char ayrac)
        {
            var l = new List<string>(); int d = 0, b = 0;
            for (int i = 0; i < s.Length; i++) { char c = s[i]; if (c == '(') d++; else if (c == ')') d--; else if (c == ayrac && d == 0) { if (i > b) l.Add(s.Substring(b, i - b).Trim()); b = i + 1; } }
            if (b < s.Length) l.Add(s.Substring(b).Trim());
            return l;
        }

        /// <summary>Zemin katmanları; ilk yazılan en üsttedir.</summary>
        public static Katman[] Zemin(string s)
        {
            if (string.IsNullOrEmpty(s) || s == "none") return null;
            if (K.TryGetValue(s, out var k)) return k;
            var l = Bol(s, ','); k = new Katman[l.Count];
            for (int i = 0; i < k.Length; i++) k[i] = KatmanCoz(l[i]);
            return K[s] = k;
        }
        static Katman KatmanCoz(string s)
        {
            bool dog = s.StartsWith("linear-gradient(", StringComparison.Ordinal), dai = s.StartsWith("radial-gradient(", StringComparison.Ordinal);
            if (!dog && !dai) return new Katman { duz = Renk(s) };
            int p = s.IndexOf('('); var d = Bol(s.Substring(p + 1, s.LastIndexOf(')') - p - 1), ','); var k = new Katman { gecis = true, dairesel = dai }; int i = 0;
            if (dog && (d[0].EndsWith("deg") || d[0].StartsWith("to "))) { k.aci = d[0].EndsWith("deg") ? (d[0][0] == '-' ? -Sayi(d[0].Substring(1)) : Sayi(d[0])) : Yon(d[0]); i = 1; }
            else if (dai && (d[0].Contains("circle") || d[0].Contains("ellipse") || d[0].Contains("at ")))
            {
                k.daire = d[0].Contains("circle"); int at = d[0].IndexOf("at ", StringComparison.Ordinal);
                if (at >= 0) { var m = d[0].Substring(at + 3).Split(' '); k.mx = Konum(m[0]); k.my = m.Length > 1 ? Konum(m[1]) : .5f; }
                i = 1;
            }
            var rk = new List<Renk>(); var yr = new List<float>();
            for (; i < d.Count; i++) { var q = Bol(d[i], ' '); var c = Renk(q[0]); rk.Add(c); yr.Add(q.Count > 1 ? Sayi(q[1]) / 100 : float.NaN); if (q.Count > 2) { rk.Add(c); yr.Add(Sayi(q[2]) / 100); } }
            if (float.IsNaN(yr[0])) yr[0] = 0; if (float.IsNaN(yr[yr.Count - 1])) yr[yr.Count - 1] = 1;
            for (i = 1; i < yr.Count; i++) if (float.IsNaN(yr[i])) { int j = i; while (float.IsNaN(yr[j])) j++; float a = yr[i - 1], b = yr[j]; int n = j - i + 1; for (int t = i; t < j; t++) yr[t] = a + (b - a) * (t - i + 1) / n; }
            for (i = 1; i < yr.Count; i++) if (yr[i] < yr[i - 1]) yr[i] = yr[i - 1];
            k.renk = rk.ToArray(); k.yer = yr.ToArray(); return k;
        }
        static float Konum(string s) => s == "left" || s == "top" ? 0 : s == "right" || s == "bottom" ? 1 : s == "center" ? .5f : (s[0] == '-' ? -Sayi(s.Substring(1)) : Sayi(s)) / 100;
        static float Yon(string s) { switch (s) { case "to top": return 0; case "to right": return 90; case "to left": return 270; case "to top right": return 45; case "to bottom right": return 135; case "to bottom left": return 225; case "to top left": return 315; default: return 180; } }

        public static Golge[] Golge(string s)
        {
            if (string.IsNullOrEmpty(s) || s == "none") return null;
            if (G.TryGetValue(s, out var g)) return g;
            var l = Bol(s, ','); g = new Golge[l.Count];
            for (int i = 0; i < g.Length; i++)
            {
                var o = new Golge(); int n = 0;
                foreach (var p in Bol(l[i], ' '))
                    if (p == "inset") o.ic = true;
                    else if (p[0] == '#' || p.StartsWith("rgb") || char.IsLetter(p[0])) o.renk = Renk(p);
                    else { float v = p[0] == '-' ? -Sayi(p.Substring(1)) : Sayi(p); if (n == 0) o.x = v; else if (n == 1) o.y = v; else if (n == 2) o.bulanik = v; else o.yay = v; n++; }
                g[i] = o;
            }
            return G[s] = g;
        }
    }
}
