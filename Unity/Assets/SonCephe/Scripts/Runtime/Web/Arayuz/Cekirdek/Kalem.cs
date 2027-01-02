using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Serbest çizim yardımcısı: tuval (canvas) çizimlerinin ağ karşılığı. Harita katmanı, pusula ve yön halkaları bununla çizilir. Bellek ayırmaz; kenarlar bir fiziksel piksel yumuşatılır.
    /// Birim: çağıranın kendi birimi; Yer() ile düğüm pikseline çevrilir. Yuvarlak alan verilirse (KirpDaire) çizgi ve dolgular o dairenin dışına taşmaz.
    /// </summary>
    public sealed class Kalem
    {
        public SekilAgi A; float ox, oy, k = 1, px = 1, cr; bool kirp; float gx, gy, gs = 0, gc = 1, gk = 1;
        /// <summary>x0, y0: birimlerin başlangıcı (düğüm pikseli) · olcek: birim → piksel · fizik: bir fiziksel piksel.</summary>
        public void Bas(SekilAgi a, float x0, float y0, float olcek, float fizik) { A = a; ox = x0; oy = y0; k = olcek; px = fizik; kirp = false; Yer(0, 0, 0, 1); }
        /// <summary>Başlangıç çevresindeki r yarıçaplı daireye kırpar (birim).</summary>
        public void KirpDaire(float r) { kirp = r > 0; cr = r; }
        /// <summary>Sonraki şekillerin yeri, dönüşü (radyan, tuvaldeki rotate) ve ölçeği.</summary>
        public void Yer(float x, float y, float aci = 0, float olcek = 1) { gx = x; gy = y; gs = aci == 0 ? 0 : (float)Math.Sin(aci); gc = aci == 0 ? 1 : (float)Math.Cos(aci); gk = olcek; }

        int N(float x, float y, Renk c) => A.N(ox + x * k, oy + y * k, c);
        static Renk Sifir(Renk c) { c.a = 0; return c; }
        void D(ref float x, ref float y) { float a = x * gk, b = y * gk; x = gx + a * gc - b * gs; y = gy + a * gs + b * gc; }

        // ---------------------------------------------------------------- çizgi
        public void Cizgi(float x0, float y0, float x1, float y1, float en, Renk c, bool yuvarlak = false)
        {
            D(ref x0, ref y0); D(ref x1, ref y1); Dogru(x0, y0, x1, y1, en * gk, c, yuvarlak);
        }
        void Dogru(float x0, float y0, float x1, float y1, float en, Renk c, bool yuvarlak)
        {
            if (kirp && !DaireyeKirp(ref x0, ref y0, ref x1, ref y1)) return; float dx = x1 - x0, dy = y1 - y0, L = (float)Math.Sqrt(dx * dx + dy * dy); if (L < 1e-5f) { if (yuvarlak) Disk(x0, y0, en / 2, c); return; }
            float f = px / k, h = en / 2, ha = Math.Max(0, h - f / 2), hb = h + f / 2, nx = -dy / L, ny = dx / L; if (en < f) { c = c.Alfa(en / f); }
            var s = Sifir(c); int a = N(x0 + nx * hb, y0 + ny * hb, s); N(x0 + nx * ha, y0 + ny * ha, c); N(x0 - nx * ha, y0 - ny * ha, c); N(x0 - nx * hb, y0 - ny * hb, s); N(x1 + nx * hb, y1 + ny * hb, s); N(x1 + nx * ha, y1 + ny * ha, c); N(x1 - nx * ha, y1 - ny * ha, c); N(x1 - nx * hb, y1 - ny * hb, s);
            for (int i = 0; i < 3; i++) { A.U(a + i, a + i + 4, a + i + 5); A.U(a + i, a + i + 5, a + i + 1); }
            if (yuvarlak && en > 2 * f) { Disk(x0, y0, h, c); Disk(x1, y1, h, c); }
        }
        bool DaireyeKirp(ref float x0, ref float y0, ref float x1, ref float y1)
        {
            float dx = x1 - x0, dy = y1 - y0, a = dx * dx + dy * dy, b = 2 * (x0 * dx + y0 * dy), c = x0 * x0 + y0 * y0 - cr * cr; if (a < 1e-9f) return c <= 0; float q = b * b - 4 * a * c; if (q <= 0) return false; q = (float)Math.Sqrt(q); float t0 = (-b - q) / (2 * a), t1 = (-b + q) / (2 * a); if (t0 < 0) t0 = 0; if (t1 > 1) t1 = 1; if (t0 >= t1) return false;
            float X = x0, Y = y0; x0 = X + dx * t0; y0 = Y + dy * t0; x1 = X + dx * t1; y1 = Y + dy * t1; return true;
        }
        public void KesikCizgi(float x0, float y0, float x1, float y1, float en, float dolu, float bos, Renk c)
        {
            float dx = x1 - x0, dy = y1 - y0, L = (float)Math.Sqrt(dx * dx + dy * dy); if (L < .01f) return; int n = 0; for (float t = 0; t < L && n < 80; t += dolu + bos, n++) { float u = Math.Min(L, t + dolu) / L, v = t / L; Cizgi(x0 + dx * v, y0 + dy * v, x0 + dx * u, y0 + dy * u, en, c); }
        }

        // ---------------------------------------------------------------- daire ve yay (açılar tuvaldeki gibi: 0 sağ, artı yön saat yönü)
        public void Daire(float x, float y, float r, Renk c) { D(ref x, ref y); Disk(x, y, r * gk, c); }
        void Disk(float x, float y, float r, Renk c)
        {
            if (kirp) { float u = (float)Math.Sqrt(x * x + y * y); if (u > cr + r) return; if (u + r > cr) { Kesisim(x, y, r, r, true, c); return; } }
            int n = Bol(r); float f = px / k, ra = Math.Max(0, r - f / 2), rb = r + f / 2; var s = Sifir(c); int m = N(x, y, c); for (int i = 0; i < n; i++) { float a = 6.2831853f * i / n, X = (float)Math.Cos(a), Y = (float)Math.Sin(a); N(x + X * ra, y + Y * ra, c); N(x + X * rb, y + Y * rb, s); }
            for (int i = 0; i < n; i++) { int p = m + 1 + i * 2, q = m + 1 + (i + 1) % n * 2; A.U(m, p, q); A.U(p, p + 1, q + 1); A.U(p, q + 1, q); }
        }
        int Bol(float r) { int n = (int)(6 + Math.Sqrt(Math.Max(0, r * k)) * 4.5f); return n > 96 ? 96 : n; }
        public void Yay(float x, float y, float r, float a0, float a1, float en, Renk c)
        {
            D(ref x, ref y); r *= gk; en *= gk; float d = (float)Math.Atan2(gs, gc); a0 += d; a1 += d; if (kirp && Math.Sqrt(x * x + y * y) + r > cr) { ElipsCiz(x, y, r, r, a0, a1, en, c); return; }
            int n = Math.Max(2, (int)Math.Ceiling(Bol(r) * Math.Abs(a1 - a0) / 6.2831853f)); float f = px / k, h = en / 2; if (en < f) c = c.Alfa(en / f); var s = Sifir(c); int b = A.nokta.Count;
            for (int i = 0; i <= n; i++) { float a = a0 + (a1 - a0) * i / n, X = (float)Math.Cos(a), Y = (float)Math.Sin(a), r0 = r - h - f / 2, r1 = Math.Min(r, r - h + f / 2), r2 = Math.Max(r, r + h - f / 2), r3 = r + h + f / 2; N(x + X * r0, y + Y * r0, s); N(x + X * r1, y + Y * r1, c); N(x + X * r2, y + Y * r2, c); N(x + X * r3, y + Y * r3, s); }
            for (int i = 0; i < n; i++) for (int j = 0; j < 3; j++) { int p = b + i * 4 + j; A.U(p, p + 4, p + 5); A.U(p, p + 5, p + 1); }
        }
        public void Cember(float x, float y, float r, float en, Renk c) => Yay(x, y, r, 0, 6.2831853f, en, c);
        /// <summary>Eksenleri ayrı ölçekli çember (büyük haritada iki eksenin ölçeği farklıdır).</summary>
        public void Elips(float x, float y, float rx, float ry, float en, Renk c) { if (rx == ry) { Cember(x, y, rx, en, c); return; } D(ref x, ref y); ElipsCiz(x, y, rx * gk, ry * gk, 0, 6.2831853f, en * gk, c); }
        void ElipsCiz(float x, float y, float rx, float ry, float a0, float a1, float en, Renk c)
        {
            // kırpılan daire çok büyük olabilir: yalnız görünen yayın çevresi sık bölünür
            int n = Math.Max(24, Math.Min(240, Bol(Math.Max(rx, ry)) * 2)); float X = x + rx * (float)Math.Cos(a0), Y = y + ry * (float)Math.Sin(a0); for (int i = 1; i <= n; i++) { float a = a0 + (a1 - a0) * i / n, X1 = x + rx * (float)Math.Cos(a), Y1 = y + ry * (float)Math.Sin(a); Dogru(X, Y, X1, Y1, en, c, false); X = X1; Y = Y1; }
        }

        /// <summary>Işık konisi: ortadan r'ye, saydamlığı ortadan kenara azalan dilim.</summary>
        public void Koni(float x, float y, float r, float a0, float a1, Renk ic, Renk ara, Renk dis, float oran)
        {
            D(ref x, ref y); float d = (float)Math.Atan2(gs, gc); a0 += d; a1 += d; r *= gk; const int n = 10; int m = N(x, y, ic); for (int i = 0; i <= n; i++) { float a = a0 + (a1 - a0) * i / n, X = (float)Math.Cos(a), Y = (float)Math.Sin(a), rr = r; if (kirp) rr = Kisalt(x, y, X, Y, r); float ro = Math.Min(rr, r * oran); N(x + X * ro, y + Y * ro, ara); N(x + X * rr, y + Y * rr, rr < r ? Arayuz.Renk.Ara(ara, dis, (rr - ro) / Math.Max(.001f, r - r * oran)) : dis); }
            for (int i = 0; i < n; i++) { int p = m + 1 + i * 2; A.U(m, p, p + 2); A.U(p, p + 1, p + 3); A.U(p, p + 3, p + 2); }
        }
        float Kisalt(float x, float y, float dx, float dy, float r) { float b = x * dx + y * dy, c = x * x + y * y - cr * cr; if (c > 0) return 0; float t = -b + (float)Math.Sqrt(b * b - c); return t < r ? t : r; }

        // ---------------------------------------------------------------- çokgen
        public void Dik(float x, float y, float w, float h, Renk c) { if (gs == 0 && !kirp) { D(ref x, ref y); w *= gk; h *= gk; int a = N(x, y, c); N(x + w, y, c); N(x + w, y + h, c); N(x, y + h, c); A.U(a, a + 1, a + 2); A.U(a, a + 2, a + 3); return; } Cizgi(x, y + h / 2, x + w, y + h / 2, h, c); }
        /// <summary>Dolu çokgen (x, y, x, y…). Yıldızımsı olabilir: (mx, my) noktasından bütün köşeler görünmelidir.</summary>
        public void Cokgen(float[] p, Renk c, float mx = 0, float my = 0)
        {
            int n = p.Length / 2; float f = px / k; var s = Sifir(c); D(ref mx, ref my); if (kirp && mx * mx + my * my > cr * cr) return; int m = N(mx, my, c), b = m + 1; float al = 0; for (int i = 0; i < n; i++) { int j = (i + 1) % n; al += p[i * 2] * p[j * 2 + 1] - p[j * 2] * p[i * 2 + 1]; }
            float yon = al > 0 ? 1 : -1;
            for (int i = 0; i < n; i++) { float x = p[i * 2], y = p[i * 2 + 1]; D(ref x, ref y); int a = (i + n - 1) % n, d = (i + 1) % n; float ax = p[a * 2], ay = p[a * 2 + 1], dx = p[d * 2], dy = p[d * 2 + 1]; D(ref ax, ref ay); D(ref dx, ref dy); Normal(ax, ay, x, y, dx, dy, yon, out float nx, out float ny); N(x - nx * f / 2, y - ny * f / 2, c); N(x + nx * f / 2, y + ny * f / 2, s); }
            for (int i = 0; i < n; i++) { int q = b + i * 2, r = b + (i + 1) % n * 2; A.U(m, q, r); A.U(q, q + 1, r + 1); A.U(q, r + 1, r); }
        }
        static void Normal(float ax, float ay, float x, float y, float dx, float dy, float yon, out float nx, out float ny)
        {
            float e1 = x - ax, e2 = y - ay, l = (float)Math.Sqrt(e1 * e1 + e2 * e2) + 1e-6f, n1 = e2 / l * yon, n2 = -e1 / l * yon; e1 = dx - x; e2 = dy - y; l = (float)Math.Sqrt(e1 * e1 + e2 * e2) + 1e-6f; float m1 = e2 / l * yon, m2 = -e1 / l * yon, bx = n1 + m1, by = n2 + m2, bl = (float)Math.Sqrt(bx * bx + by * by); if (bl < .1f) { nx = n1; ny = n2; return; } bx /= bl; by /= bl; float c = bx * n1 + by * n2; c = Math.Max(.35f, c); nx = bx / c; ny = by / c;
        }
        /// <summary>Kenarı yumuşatılmayan üçgen: saydam dilimler birleşim yerinde iki kez boyanmaz.</summary>
        public void Ucgen(float x0, float y0, float x1, float y1, float x2, float y2, Renk c) { D(ref x0, ref y0); D(ref x1, ref y1); D(ref x2, ref y2); int a = N(x0, y0, c); N(x1, y1, c); N(x2, y2, c); A.U(a, a + 1, a + 2); }
        /// <summary>Kapalı ya da açık yol çizgisi; birleşimler yuvarlaktır.</summary>
        public void Yol(float[] p, float en, Renk c, bool kapali = true)
        {
            int n = p.Length / 2, s = kapali ? n : n - 1; for (int i = 0; i < s; i++) { int j = (i + 1) % n; Cizgi(p[i * 2], p[i * 2 + 1], p[j * 2], p[j * 2 + 1], en, c); } if (en * gk * k > 1.6f) for (int i = kapali ? 0 : 1; i < (kapali ? n : n - 1); i++) Daire(p[i * 2], p[i * 2 + 1], en / 2, c);
        }

        // ---------------------------------------------------------------- alan kesişimi: görünür alan (kırpma dairesi) ile elipsin içi ya da dışı. Yatay şeritlerle, saydam dolgu iki kez binmez.
        /// <summary>icte: elipsin içi boyanır; değilse alanın elips dışında kalan bölümü.</summary>
        public void AlanDaire(float x, float y, float rx, float ry, bool icte, Renk c) { D(ref x, ref y); Kesisim(x, y, rx * gk, ry * gk, icte, c); }
        void Kesisim(float x, float y, float rx, float ry, bool icte, Renk c)
        {
            float u0 = -cr, u1 = cr; if (icte) { u0 = Math.Max(u0, y - ry); u1 = Math.Min(u1, y + ry); } if (u1 <= u0) return; int n = Math.Max(4, Math.Min(64, (int)((u1 - u0) * k / 2.2f))); float h = (u1 - u0) / n; Serit(u0, cr, x, y, rx, ry, out float a0, out float a1, out float b0, out float b1);
            for (int i = 1; i <= n; i++)
            {
                float v0 = u0 + h * (i - 1), v1 = u0 + h * i; Serit(v1, cr, x, y, rx, ry, out float c0, out float c1, out float d0, out float d1);
                if (icte) Yamuk(Math.Max(a0, b0), Math.Min(a1, b1), v0, Math.Max(c0, d0), Math.Min(c1, d1), v1, c);
                else { bool y0 = b1 > b0, y1 = d1 > d0; if (!y0 && !y1) Yamuk(a0, a1, v0, c0, c1, v1, c); else { if (!y0) b0 = b1 = x; if (!y1) d0 = d1 = x; Yamuk(a0, Math.Min(a1, Math.Max(a0, b0)), v0, c0, Math.Min(c1, Math.Max(c0, d0)), v1, c); Yamuk(Math.Max(a0, Math.Min(a1, b1)), a1, v0, Math.Max(c0, Math.Min(c1, d1)), c1, v1, c); } }
                a0 = c0; a1 = c1; b0 = d0; b1 = d1;
            }
        }
        static void Serit(float v, float R, float x, float y, float rx, float ry, out float a0, out float a1, out float b0, out float b1)
        {
            float q = (float)Math.Sqrt(Math.Max(0, R * R - v * v)); a0 = -q; a1 = q; float t = (v - y) / ry; if (t <= -1 || t >= 1) { b0 = b1 = x; return; } t = rx * (float)Math.Sqrt(1 - t * t); b0 = x - t; b1 = x + t;
        }
        void Yamuk(float a0, float a1, float v0, float c0, float c1, float v1, Renk c) { if (a1 <= a0 && c1 <= c0) return; if (a1 < a0) a0 = a1 = (a0 + a1) / 2; if (c1 < c0) c0 = c1 = (c0 + c1) / 2; int a = N(a0, v0, c); N(a1, v0, c); N(c1, v1, c); N(c0, v1, c); A.U(a, a + 1, a + 2); A.U(a, a + 2, a + 3); }
        /// <summary>Dikdörtgen alanın (yarı en, yarı boy) elips dışında kalan bölümü: büyük haritada bölgenin dışı.</summary>
        public void KutuDisi(float hw, float hh, float x, float y, float rx, float ry, Renk c)
        {
            int n = Math.Max(8, Math.Min(90, (int)(2 * hh * k / 3))); float h = 2 * hh / n; float p0 = x, p1 = x; bool pv = false; for (int i = 0; i <= n; i++) { float v = -hh + h * i, t = (v - y) / ry; bool var = t > -1 && t < 1; float q = var ? rx * (float)Math.Sqrt(1 - t * t) : 0, b0 = Kis(x - q, hw), b1 = Kis(x + q, hw); if (i > 0) { float w = v - h; if (!pv && !var) Yamuk(-hw, hw, w, -hw, hw, v, c); else { Yamuk(-hw, pv ? p0 : Kis(x, hw), w, -hw, var ? b0 : Kis(x, hw), v, c); Yamuk(pv ? p1 : Kis(x, hw), hw, w, var ? b1 : Kis(x, hw), hw, v, c); } } p0 = b0; p1 = b1; pv = var; }
        }
        static float Kis(float v, float h) => v < -h ? -h : v > h ? h : v;

        /// <summary>Resimli daire: (u, v) merkezi, (uk, vk) birim başına doku adımı, aci: haritanın dönüşü. Düğümün cizimResim'i boyanır.</summary>
        public void ResimDaire(float r, float u, float v, float uk, float vk, float aci, Renk c)
        {
            // dokunun dışına taşan köşeler doku kenarına çekilir: harita dairenin içinde kendi kenarında biter
            const int n = 96; float s = (float)Math.Sin(aci), cs = (float)Math.Cos(aci), f = px / k, mu = u < 0 ? 0 : u > 1 ? 1 : u, mv = v < 0 ? 0 : v > 1 ? 1 : v; int m = Nk(mu, mv, u, v, uk, vk, s, cs, c); var z = Sifir(c);
            for (int i = 0; i < n; i++) { float a = 6.2831853f * i / n, X = (float)Math.Cos(a), Y = (float)Math.Sin(a); for (int j = 0; j < 2; j++) { float q = r + (j == 0 ? -f / 2 : f / 2), x = X * q, y = Y * q, U = u + (x * cs + y * s) * uk, V = v + (-x * s + y * cs) * vk, t = 1; if (U < 0 && mu > U) t = Math.Min(t, mu / (mu - U)); else if (U > 1 && mu < U) t = Math.Min(t, (1 - mu) / (U - mu)); if (V < 0 && mv > V) t = Math.Min(t, mv / (mv - V)); else if (V > 1 && mv < V) t = Math.Min(t, (1 - mv) / (V - mv)); Nk(mu + (U - mu) * t, mv + (V - mv) * t, u, v, uk, vk, s, cs, j == 0 ? c : z); } }
            for (int i = 0; i < n; i++) { int p = m + 1 + i * 2, q = m + 1 + (i + 1) % n * 2; A.U(m, p, q); A.U(p, p + 1, q + 1); A.U(p, q + 1, q); }
        }
        int Nk(float U, float V, float u, float v, float uk, float vk, float s, float cs, Renk c) { float wx = (U - u) / uk, wy = (V - v) / vk; return A.N(ox + (wx * cs - wy * s) * k, oy + (wx * s + wy * cs) * k, c, U, V); }
    }
}
