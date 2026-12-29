using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    public struct Nokta { public float x, y, u, v; public Renk c; }

    /// <summary>Ağ biriktirici: Unity'de VertexHelper'a, sınamada PNG'ye gider. y aşağı doğrudur.</summary>
    public sealed class SekilAgi
    {
        public readonly List<Nokta> nokta = new List<Nokta>(); public readonly List<int> ucgen = new List<int>();
        public void Temizle() { nokta.Clear(); ucgen.Clear(); }
        public int N(float x, float y, Renk c, float u = .5f, float v = .5f) { nokta.Add(new Nokta { x = x, y = y, c = c, u = u, v = v }); return nokta.Count - 1; }
        public void U(int a, int b, int c) { ucgen.Add(a); ucgen.Add(b); ucgen.Add(c); }
    }

    /// <summary>
    /// Kutu şekilleri: yuvarlak köşe, eğik kenar, geçişli zemin, kenarlık ve yumuşak gölge, tek ağ olarak. Doku gerekmez; bütün kutular aynı malzemeyle tek çağrıda çizilebilir.
    /// Kenar yumuşatma ağın kendisindedir (1 fiziksel piksel).
    /// </summary>
    public static class Sekil
    {
        [ThreadStatic] static List<float> cp, ic, t1, t2;

        /// <summary>Düğümün kutusu. px: bir fiziksel pikselin boyu.</summary>
        public static void Kutu(Dugum d, SekilAgi A, float px, float saydam = 1)
        {
            if (cp == null) { cp = new List<float>(); ic = new List<float>(); t1 = new List<float>(); t2 = new List<float>(); }
            float w = d.w, h = d.h; if (w <= 0 || h <= 0) return;
            bool yuv = d.k1 > 0 || d.k2 > 0 || d.k3 > 0 || d.k4 > 0, egri = yuv || d.egik != 0 || d.cokgen != null;
            if (d.golge != null) for (int i = d.golge.Length - 1; i >= 0; i--) { var g = d.golge[i]; if (!g.ic && g.renk.a > 0) Golge(d, A, g, saydam); }
            Cevre(d, 0, cp);
            if (d.zemin != null) for (int i = d.zemin.Length - 1; i >= 0; i--) Doldur(A, cp, d.zemin[i], w, h, egri ? px : 0, saydam);
            if (d.golge != null) foreach (var g in d.golge) if (g.ic && g.renk.a > 0) IcGolge(d, A, g, egri ? px : 0, saydam);
            if (d.kU == d.kR && d.kU == d.kA && d.kU == d.kS && d.kenarRenkU.Ayni(d.kenarRenkR) && d.kenarRenkU.Ayni(d.kenarRenkA) && d.kenarRenkU.Ayni(d.kenarRenkS)) { if (d.kU > 0 && d.kenarRenkU.a > 0) Halka(d, A, d.kU, d.kenarRenkU.Alfa(saydam), egri ? px : 0); }
            else
            {
                float r = Math.Max(d.k1, 0);
                if (d.kU > 0) Dik(A, 0, 0, w, d.kU, d.kenarRenkU.Alfa(saydam)); if (d.kA > 0) Dik(A, 0, h - d.kA, w, d.kA, d.kenarRenkA.Alfa(saydam));
                if (d.kS > 0) { if (r > 0) SolSerit(d, A, saydam, px); else Dik(A, 0, d.kU, d.kS, h - d.kU - d.kA, d.kenarRenkS.Alfa(saydam)); }
                if (d.kR > 0) Dik(A, w - d.kR, d.kU, d.kR, h - d.kU - d.kA, d.kenarRenkR.Alfa(saydam));
            }
        }

        static void Dik(SekilAgi A, float x, float y, float w, float h, Renk c) { if (w <= 0 || h <= 0 || c.a == 0) return; int a = A.N(x, y, c); A.N(x + w, y, c); A.N(x + w, y + h, c); A.N(x, y + h, c); A.U(a, a + 1, a + 2); A.U(a, a + 2, a + 3); }
        // yuvarlak köşeli kutunun yalnız sol kenarı: kutunun kendi çevresi soldan kS kadar kesilir
        static void SolSerit(Dugum d, SekilAgi A, float saydam, float px) { t1.Clear(); t1.AddRange(cp); Kes(t1, t2, -1, 0, d.kS); Doldur(A, t2, new Katman { duz = d.kenarRenkS }, d.w, d.h, 0, saydam); }

        /// <summary>Kutunun çevresi (saat yönünde x, y…), her kenardan ice kadar içeride.</summary>
        static void Cevre(Dugum d, float ice, List<float> P)
        {
            P.Clear(); float w = d.w, h = d.h;
            if (d.cokgen != null) { P.AddRange(d.cokgen(w, h)); if (ice != 0) Icer(P, ice); return; }
            if (d.egik != 0) { float e = d.egik; P.Add(e); P.Add(0); P.Add(w); P.Add(0); P.Add(w - e); P.Add(h); P.Add(0); P.Add(h); if (ice != 0) Icer(P, ice); return; }
            float k = 1, m = Math.Max(Math.Max(d.k1 + d.k2, d.k4 + d.k3) / w, Math.Max(d.k1 + d.k4, d.k2 + d.k3) / h); if (m > 1) k = 1 / m;
            Kose(P, ice, ice, d.k1 * k, 0, ice); Kose(P, w - ice, ice, d.k2 * k, 1, ice); Kose(P, w - ice, h - ice, d.k3 * k, 2, ice); Kose(P, ice, h - ice, d.k4 * k, 3, ice);
        }
        static void Kose(List<float> P, float x, float y, float r, int c, float ice)
        {
            r -= ice; if (r <= .3f) { P.Add(x); P.Add(y); return; }
            int n = Math.Max(3, Math.Min(12, (int)(r * .45f) + 3)); float cx = c == 0 || c == 3 ? x + r : x - r, cy = c < 2 ? y + r : y - r;
            for (int i = 0; i <= n; i++) { double a = (c * 90 + 180 + 90.0 * i / n) * Math.PI / 180; P.Add(cx + (float)Math.Cos(a) * r); P.Add(cy + (float)Math.Sin(a) * r); }
        }
        /// <summary>Dışbükey çokgeni her kenarından m kadar içeri (eksi: dışarı) alır.</summary>
        static void Icer(List<float> P, float m)
        {
            int n = P.Count / 2; var s = P.ToArray();
            for (int i = 0; i < n; i++)
            {
                int a = (i + n - 1) % n, b = (i + 1) % n; Normal(s, a, i, out float ax, out float ay); Normal(s, i, b, out float bx, out float by);
                float k = 1 + ax * bx + ay * by; if (k < .15f) k = .15f; P[i * 2] = s[i * 2] - (ax + bx) / k * m; P[i * 2 + 1] = s[i * 2 + 1] - (ay + by) / k * m;
            }
        }
        // saat yönünde (y aşağı) dolaşılan kenarın dışa bakan dikmesi
        static void Normal(float[] P, int a, int b, out float nx, out float ny) { float dx = P[b * 2] - P[a * 2], dy = P[b * 2 + 1] - P[a * 2 + 1], l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 1e-5f) { nx = ny = 0; return; } nx = dy / l; ny = -dx / l; }

        static Renk Deger(Katman k, float x, float y, float w, float h, float saydam)
        {
            if (!k.gecis) return k.duz.Alfa(saydam);
            float t = Yer(k, x, y, w, h); var L = k.yer; int n = L.Length; if (t <= L[0]) return k.renk[0].Alfa(saydam); if (t >= L[n - 1]) return k.renk[n - 1].Alfa(saydam);
            int i = 1; while (t > L[i]) i++; float a = L[i] - L[i - 1]; return Renk.Ara(k.renk[i - 1], k.renk[i], a > 1e-6f ? (t - L[i - 1]) / a : 1).Alfa(saydam);
        }
        static float Yer(Katman k, float x, float y, float w, float h)
        {
            if (k.dairesel)
            {
                float cx = k.mx * w, cy = k.my * h, rx = Math.Max(cx, w - cx), ry = Math.Max(cy, h - cy); // farthest-corner
                if (k.daire) { rx = ry = (float)Math.Sqrt(rx * rx + ry * ry); } else { rx *= 1.41421f; ry *= 1.41421f; }
                float a = (x - cx) / Math.Max(rx, .01f), b = (y - cy) / Math.Max(ry, .01f); return (float)Math.Sqrt(a * a + b * b);
            }
            Dogru(k, w, h, out float dx, out float dy, out float u); return ((x - w / 2) * dx + (y - h / 2) * dy) / u + .5f;
        }
        static void Dogru(Katman k, float w, float h, out float dx, out float dy, out float u) { double a = k.aci * Math.PI / 180; dx = (float)Math.Sin(a); dy = -(float)Math.Cos(a); u = Math.Max(.01f, Math.Abs(w * dx) + Math.Abs(h * dy)); }

        /// <summary>Dışbükey çokgeni nx·x + ny·y + d ≥ 0 tarafında keser.</summary>
        static void Kes(List<float> P, List<float> C, float nx, float ny, float d)
        {
            C.Clear(); int n = P.Count / 2; if (n < 3) return;
            float x0 = P[n * 2 - 2], y0 = P[n * 2 - 1], s0 = nx * x0 + ny * y0 + d;
            for (int i = 0; i < n; i++)
            {
                float x = P[i * 2], y = P[i * 2 + 1], s = nx * x + ny * y + d;
                if (s >= 0 != s0 >= 0) { float t = s0 / (s0 - s); C.Add(x0 + (x - x0) * t); C.Add(y0 + (y - y0) * t); }
                if (s >= 0) { C.Add(x); C.Add(y); }
                x0 = x; y0 = y; s0 = s;
            }
        }
        static void Yelpaze(SekilAgi A, List<float> P, Katman k, float w, float h, float saydam)
        {
            int n = P.Count / 2; if (n < 3) return; int b = A.nokta.Count;
            for (int i = 0; i < n; i++) A.N(P[i * 2], P[i * 2 + 1], Deger(k, P[i * 2], P[i * 2 + 1], w, h, saydam));
            for (int i = 1; i < n - 1; i++) A.U(b, b + i, b + i + 1);
        }

        static void Doldur(SekilAgi A, List<float> cevre, Katman k, float w, float h, float px, float saydam)
        {
            if (!k.gecis && k.duz.a == 0) return;
            var P = cevre;
            if (px > 0)
            {
                ic.Clear(); ic.AddRange(cevre); Icer(ic, px * .5f); int n = cevre.Count / 2; P = ic; var dis = t2; dis.Clear(); dis.AddRange(cevre); Icer(dis, -px * .5f); int b = A.nokta.Count;
                for (int i = 0; i < n; i++) { var c = Deger(k, P[i * 2], P[i * 2 + 1], w, h, saydam); A.N(P[i * 2], P[i * 2 + 1], c); c.a = 0; A.N(dis[i * 2], dis[i * 2 + 1], c); }
                for (int i = 0; i < n; i++) { int j = (i + 1) % n; A.U(b + i * 2, b + i * 2 + 1, b + j * 2 + 1); A.U(b + i * 2, b + j * 2 + 1, b + j * 2); }
            }
            if (!k.gecis) { Yelpaze(A, P, k, w, h, saydam); return; }
            if (k.dairesel)
            {
                const int G = 10; var h1 = new List<float>(); var h2 = new List<float>();
                for (int gx = 0; gx < G; gx++)
                {
                    Kes(P, h1, 1, 0, -w * gx / G); Kes(h1, h2, -1, 0, w * (gx + 1) / G); if (h2.Count < 6) continue; var kol = new List<float>(h2);
                    for (int gy = 0; gy < G; gy++) { Kes(kol, h1, 0, 1, -h * gy / G); Kes(h1, h2, 0, -1, h * (gy + 1) / G); Yelpaze(A, h2, k, w, h, saydam); }
                }
                return;
            }
            // doğrusal geçiş: durak çizgilerinden dilimlenir, her dilimde köşe rengi tam doğrudur
            Dogru(k, w, h, out float dx, out float dy, out float u); float o = -(w / 2 * dx + h / 2 * dy) / u + .5f; float nx = dx / u, ny = dy / u; var L = k.yer; var par = new List<float>(P);
            for (int i = -1; i < L.Length; i++)
            {
                float a = i < 0 ? float.NegativeInfinity : L[i], b = i + 1 < L.Length ? L[i + 1] : float.PositiveInfinity; if (b <= a) continue;
                List<float> q = par; if (!float.IsInfinity(a)) { Kes(q, t1, nx, ny, o - a); q = t1; }
                if (!float.IsInfinity(b)) { var c2 = t2; Kes(q, c2, -nx, -ny, b - o); q = c2; }
                if (q.Count < 6) continue; int s = A.nokta.Count, n = q.Count / 2;
                for (int j = 0; j < n; j++) { float t = nx * q[j * 2] + ny * q[j * 2 + 1] + o; Renk c = i < 0 ? k.renk[0] : i + 1 >= L.Length ? k.renk[L.Length - 1] : Renk.Ara(k.renk[i], k.renk[i + 1], Math.Max(0, Math.Min(1, (t - a) / (b - a)))); A.N(q[j * 2], q[j * 2 + 1], c.Alfa(saydam)); }
                for (int j = 1; j < n - 1; j++) A.U(s, s + j, s + j + 1);
            }
        }

        /// <summary>Eşit kalınlıkta kenarlık.</summary>
        static void Halka(Dugum d, SekilAgi A, float kal, Renk c, float px)
        {
            float e = px * .5f; int S = px > 0 ? 4 : 2, n = 0, b = A.nokta.Count; var y = c; y.a = 0;
            // köşe sayısı aynı kalsın diye iç çevre, dış çevrenin içeri alınmış hâlidir
            Cevre(d, 0, t1);
            for (int s = 0; s < S; s++)
            {
                float m = px > 0 ? (s == 0 ? -e : s == 1 ? e : s == 2 ? kal - e : kal + e) : s * kal; ic.Clear(); ic.AddRange(t1); Icer(ic, m); n = ic.Count / 2;
                for (int i = 0; i < n; i++) A.N(ic[i * 2], ic[i * 2 + 1], px > 0 && (s == 0 || s == 3) ? y : c);
            }
            for (int s = 0; s < S - 1; s++) for (int i = 0; i < n; i++) { int j = (i + 1) % n; int p = b + s * n; A.U(p + i, p + j, p + n + j); A.U(p + i, p + n + j, p + n + i); }
        }

        static readonly float[] GY = { -1, -.6f, -.3f, 0, .3f, .6f, 1 }, GA = { 0, .06f, .23f, .5f, .77f, .94f, 1 }; // bulanıklığın (gauss) kenar kesiti
        static void Golge(Dugum d, SekilAgi A, Golge g, float saydam)
        {
            float R = Math.Max(g.bulanik, .5f), r = Math.Max(d.k1, 0) + g.yay; var s = new Dugum { w = d.w + g.yay * 2, h = d.h + g.yay * 2, egik = d.egik, cokgen = d.cokgen }; float enk = Math.Min(s.w, s.h) / 2 - .5f, ice = Math.Min(R, enk);
            s.k1 = s.k2 = s.k3 = s.k4 = Math.Max(r, Math.Min(ice + 1, enk)); if (s.w <= 0 || s.h <= 0) return;
            Cevre(s, 0, t1); int n = t1.Count / 2, b = A.nokta.Count; float ox = g.x - g.yay, oy = g.y - g.yay;
            for (int k = 0; k < GY.Length; k++) { ic.Clear(); ic.AddRange(t1); Icer(ic, GY[k] > 0 ? GY[k] * ice : GY[k] * R); var c = g.renk.Alfa(saydam * GA[k]); for (int i = 0; i < n; i++) A.N(ic[i * 2] + ox, ic[i * 2 + 1] + oy, c); }
            int son = GY.Length - 1; bool bos = d.zemin == null && d.resim == null; if (bos) for (int k = 1; k < son; k++) if ((GY[k] > 0 ? GY[k] * ice : GY[k] * R) >= g.yay - .01f) { son = k; break; } // zeminsiz kutuda gölge içeride görünmez (CSS)
            for (int k = 0; k < son; k++) for (int i = 0; i < n; i++) { int j = (i + 1) % n, p = b + k * n; A.U(p + i, p + j, p + n + j); A.U(p + i, p + n + j, p + n + i); }
            if (bos) return; int q = b + (GY.Length - 1) * n; for (int i = 1; i < n - 1; i++) A.U(q, q + i, q + i + 1);
        }
        /// <summary>inset gölge: kayan kenarda ince çizgi ya da içeri doğru solan şerit.</summary>
        static void IcGolge(Dugum d, SekilAgi A, Golge g, float px, float saydam)
        {
            var c = g.renk.Alfa(saydam);
            if (g.x == 0 && g.y == 0 && g.bulanik == 0) { Halka(d, A, g.yay, c, px); return; }
            var y = c; y.a = 0; float w = d.w, h = d.h, B = g.bulanik;
            if (B <= 0) { if (g.y != 0) Dik(A, d.egik, g.y > 0 ? 0 : h + g.y, w - d.egik, Math.Abs(g.y), c); if (g.x != 0) Dik(A, g.x > 0 ? 0 : w + g.x, 0, Math.Abs(g.x), h, c); return; }
            c.a = (byte)(c.a * .55f);
            if (g.x == 0 && g.y == 0 && d.k1 > B * .5f) // yuvarlak köşe: şerit çevreyi izler
            {
                Cevre(d, 0, t1); int n = t1.Count / 2, b = A.nokta.Count; float enc = Math.Min(B, Math.Min(w, h) / 2 - .5f); for (int s = 0; s < 3; s++) { ic.Clear(); ic.AddRange(t1); Icer(ic, enc * s * .5f); var q = c; q.a = (byte)(c.a * (s == 0 ? 1 : s == 1 ? .35f : 0)); for (int i = 0; i < n; i++) A.N(ic[i * 2], ic[i * 2 + 1], q); }
                for (int s = 0; s < 2; s++) for (int i = 0; i < n; i++) { int j = (i + 1) % n, p = b + s * n; A.U(p + i, p + j, p + n + j); A.U(p + i, p + n + j, p + n + i); } return;
            }
            float u = Math.Min(B + g.y, h), a = Math.Min(B - g.y, h), l = Math.Min(B + g.x, w), r = Math.Min(B - g.x, w);
            if (u > 0) Solan(A, 0, 0, w, 0, w, u, 0, u, c, y); if (a > 0) Solan(A, 0, h, w, h, w, h - a, 0, h - a, c, y); if (l > 0) Solan(A, 0, 0, 0, h, l, h, l, 0, c, y); if (r > 0) Solan(A, w, 0, w, h, w - r, h, w - r, 0, c, y);
        }
        static void Solan(SekilAgi A, float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, Renk c, Renk s) { int a = A.N(x0, y0, c); A.N(x1, y1, c); A.N(x2, y2, s); A.N(x3, y3, s); A.U(a, a + 1, a + 2); A.U(a, a + 2, a + 3); }

        /// <summary>Resim: köşeleri kutununki gibi kesilir. rw, rh: resmin (kesit varsa kesitin) boyu.</summary>
        public static void Resim(Dugum d, SekilAgi A, float rw, float rh, float px, float saydam = 1)
        {
            if (cp == null) { cp = new List<float>(); ic = new List<float>(); t1 = new List<float>(); t2 = new List<float>(); }
            float pl = d.icS + d.kS, pt = d.icU + d.kU, w = d.w - pl - d.icR - d.kR, h = d.h - pt - d.icA - d.kA; if (w <= 0 || h <= 0 || rw <= 0 || rh <= 0) return;
            float x = pl, y = pt, u0 = 0, v0 = 0, u1 = 1, v1 = 1, k = w / h, q = rw / rh; var c = d.boya.Alfa(saydam);
            if (d.sigdir == Sigdir.Icer) { float s = Math.Min(w / rw, h / rh); float iw = rw * s, ih = rh * s; x += (w - iw) * d.resimX; y += (h - ih) * d.resimY; w = iw; h = ih; }
            else if (d.sigdir == Sigdir.Kapla) { if (q > k) { float p = k / q; u0 = (1 - p) * d.resimX; u1 = u0 + p; } else { float p = q / k; v0 = (1 - p) * d.resimY; v1 = v0 + p; } }
            if (d.kesit != null) { float kx = d.kesit[0], ky = d.kesit[1], kw = d.kesit[2], kh = d.kesit[3]; u0 = kx + u0 * kw; u1 = kx + u1 * kw; v0 = ky + v0 * kh; v1 = ky + v1 * kh; }
            if (d.ayna) { float t = u0; u0 = u1; u1 = t; }
            bool egri = d.sigdir != Sigdir.Icer && (d.k1 > 0 || d.k2 > 0 || d.k3 > 0 || d.k4 > 0 || d.egik != 0 || d.cokgen != null);
            if (!egri) { int a = A.N(x, y, c, u0, v0); A.N(x + w, y, c, u1, v0); A.N(x + w, y + h, c, u1, v1); A.N(x, y + h, c, u0, v1); A.U(a, a + 1, a + 2); A.U(a, a + 2, a + 3); return; }
            Cevre(d, 0, cp); int n = cp.Count / 2; ic.Clear(); ic.AddRange(cp); Icer(ic, px * .5f); int b = A.nokta.Count; var c0 = c; c0.a = 0; Icer(cp, -px * .5f);
            for (int i = 0; i < n; i++) { float X = ic[i * 2], Y = ic[i * 2 + 1]; A.N(X, Y, c, u0 + (u1 - u0) * (X - x) / w, v0 + (v1 - v0) * (Y - y) / h); X = cp[i * 2]; Y = cp[i * 2 + 1]; A.N(X, Y, c0, u0 + (u1 - u0) * (X - x) / w, v0 + (v1 - v0) * (Y - y) / h); }
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; A.U(b + i * 2, b + i * 2 + 1, b + j * 2 + 1); A.U(b + i * 2, b + j * 2 + 1, b + j * 2); }
            for (int i = 1; i < n - 1; i++) A.U(b, b + i * 2, b + i * 2 + 2);
        }
    }
}
