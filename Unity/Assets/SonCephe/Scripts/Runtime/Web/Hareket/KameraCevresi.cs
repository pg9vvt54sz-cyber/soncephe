using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>Kameranın ve ayakların baktığı döşemeler, siper toprağı (harita verir; yoksa boş).</summary>
    public interface IDosemeKaynagi
    {
        /// <summary>Dikdörtgene değen döşeme ve rampaları listeye ekler.</summary>
        void Dosemeler(double x0, double z0, double x1, double z1, List<KutuDunyasi.Doseme> L);
        /// <summary>Siperi olan haritada toprağın yüksekliği; siper yoksa NaN.</summary>
        double Toprak(double x, double z);
    }

    /// <summary>
    /// Kameranın katı dünyası (web/game.js kamIt, katKes, katYer, basEg): kutular, döşemeler, rampalar ve siper toprağı. Kamera bunların içine girmez, öbür yanına geçmez.
    /// Harita köprüsü ve KutuDunyasi aynı hesabı kullanır; motor bağımsızdır, web koordinatında çalışır.
    /// </summary>
    public sealed class KameraCevresi
    {
        readonly IHareketDunyasi H; readonly IKameraDunyasi K; readonly IDosemeKaynagi F; readonly List<HareketKutu> _k = new List<HareketKutu>(32); readonly List<KutuDunyasi.Doseme> _f = new List<KutuDunyasi.Doseme>(16); readonly List<double> _l = new List<double>(16); readonly Nokta _s = new Nokta(), _y = new Nokta();
        public KameraCevresi(IHareketDunyasi h, IKameraDunyasi k, IDosemeKaynagi f) { H = h; K = k; F = f; }

        /// <summary>Kamera duvardan, kirişten, siper toprağından r kadar açıkta tutulur: geri çekilmez, yalnız yana kayar.</summary>
        public void It(Nokta c, double r)
        {
            for (int n = 0; n < 3; n++)
            {
                bool v = false; _k.Clear(); H.Kutular(c.x, c.z, r, _k); for (int i = 0; i < _k.Count; i++)
                {
                    var b = _k[i]; double y0 = b.Asili ? b.y0 : -1, dx = c.x - HM.Kis(c.x, b.x0, b.x1), dy = c.y - HM.Kis(c.y, y0, b.h), dz = c.z - HM.Kis(c.z, b.z0, b.z1), d = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (d >= r - 1e-4 || d < 1e-5) continue;
                    double k = (r - d) / d; c.x += dx * k; c.y += dy * k; c.z += dz * k; v = true;
                }
                if (!v) break;
            }
            double h = F.Toprak(c.x, c.z); if (double.IsNaN(h) || c.y > h + .48) return; /* torba sırtı .35 */ bool ust = c.y > h - .46; _s.Al(c); H.Siper(_s, r, ust ? h - .46 : c.y); // gözü siper ağzının hizasında olan da: yakın düzlemin altı toprağa değmesin
            double u = HM.Boy(_s.x - c.x, _s.z - c.z); if (u > 0 && u < (ust ? r + .02 : .4)) { c.x = _s.x; c.z = _s.z; }
        }

        /// <summary>a döşemenin hangi yanındaysa a'dan b'ye giden nokta o yanda, pay kadar açıkta kalır. Dönen: gidilebilen oran (0–1).</summary>
        public double Kat(Nokta a, Nokta b, double pay)
        {
            _f.Clear(); F.Dosemeler(Math.Min(a.x, b.x), Math.Min(a.z, b.z), Math.Max(a.x, b.x), Math.Max(a.z, b.z), _f); double k = 1, dx = b.x - a.x, dy = b.y - a.y, dz = b.z - a.z;
            for (int i = 0; i < _f.Count; i++)
            {
                var f = _f[i]; double t0 = 0, t1 = 1; if (!Dilim(a.x, dx, f.x0, f.x1, ref t0, ref t1) || !Dilim(a.z, dz, f.z0, f.z1, ref t0, ref t1) || t0 > t1) continue;
                double p = a.y + dy * t0 - f.Ust(a.x + dx * t0, a.z + dz * t0), q = a.y + dy * t1 - f.Ust(a.x + dx * t1, a.z + dz * t1);
                if (t0 > 0 && Math.Abs(p) < pay) { if (p > 0 ? q < p : q > p) k = Math.Min(k, t0); continue; } // kenarına çok yakın girer: yaklaşıyorsa döşemeye girmez
                if (p > 0 ? q < pay : q > -pay && p < 0) k = Math.Min(k, p == q ? 1 : HM.Kis(t0 + (t1 - t0) * (p - (p > 0 ? pay : -pay)) / (p - q), t0, 1));
            }
            return k;
        }
        static bool Dilim(double o, double d, double a, double b, ref double t0, ref double t1) { if (Math.Abs(d) < 1e-9) return o >= a && o <= b; double u = (a - o) / d, v = (b - o) / d; t0 = Math.Max(t0, Math.Min(u, v)); t1 = Math.Min(t1, Math.Max(u, v)); return true; }

        void Ek(double d) { if (Math.Abs(d) > 1.1) return; for (int i = 0; i < _l.Count; i++) if (Math.Abs(_l[i] - d) < .04) return; _l.Add(d); }
        /// <summary>Kameranın yolunu (a→b) döşeme ya da ince kiriş kesiyorsa b en çok 1,1 m yükseltilip alçaltılarak açık yol aranır, şimdikine (h) en yakın olan seçilir. Duvarda yol bulunmaz.</summary>
        public bool KatYer(Nokta a, Nokta b, double h, out double kay)
        {
            _l.Clear(); _f.Clear(); F.Dosemeler(b.x - .3, b.z - .3, b.x + .3, b.z + .3, _f); for (int i = 0; i < _f.Count; i++) { double t = _f[i].Ust(b.x, b.z); Ek(t + .21 - b.y); Ek(t - .21 - b.y); }
            _k.Clear(); if (HareketHizi.Web) H.Kutular((Math.Floor(b.x / 40) + .5) * 40, (Math.Floor(b.z / 40) + .5) * 40, 20, _k); /* web bütün hücreye bakar; burada yalnız yoldaki kiriş sayılır */ else H.Kutular(b.x, b.z, .2, _k); for (int i = 0; i < _k.Count; i++) { var q = _k[i]; double y0 = q.Asili ? q.y0 : -1; if (q.isin || q.h - y0 > .4) continue; Ek(q.h + .21 - b.y); Ek(y0 - .21 - b.y); }
            for (int i = 1; i < _l.Count; i++) { double v = _l[i], u = Math.Abs(v - h); int j = i - 1; while (j >= 0 && Math.Abs(_l[j] - h) > u) { _l[j + 1] = _l[j]; j--; } _l[j + 1] = v; }
            _y.x = b.x; _y.z = b.z; for (int i = 0; i < _l.Count; i++)
            {
                _y.y = b.y + _l[i]; if (Kat(a, _y, .2) < 1) continue; double x = _y.x - a.x, y = _y.y - a.y, z = _y.z - a.z, l = Math.Sqrt(x * x + y * y + z * z); if (l > .01 && K.Isin(a, x / l, y / l, z / l, l + .1) >= l + .1) { kay = _l[i]; return true; }
            }
            kay = 0; return false;
        }

        /// <summary>Birinci şahısta alçak döşemenin, kirişin, lentonun altından geçerken gözün ineceği yükseklik (c.y: inmesi gerekmez). ayak: gövdenin bastığı yer.</summary>
        public double BasEgik(Nokta c, double ayak)
        {
            double y = c.y; _k.Clear(); H.Kutular(c.x, c.z, .45, _k); for (int i = 0; i < _k.Count; i++) { var b = _k[i]; if (b.Asili && b.h > c.y - .1) Alcak(b.y0, Math.Max(Math.Max(b.x0 - c.x, c.x - b.x1), Math.Max(b.z0 - c.z, c.z - b.z1)), c.y, ayak, ref y); }
            _f.Clear(); F.Dosemeler(c.x - .45, c.z - .45, c.x + .45, c.z + .45, _f); for (int i = 0; i < _f.Count; i++) { var f = _f[i]; if (f.eksen != 0) Alcak(f.Ust(c.x, c.z) - .1, Math.Max(Math.Max(f.x0 - c.x, c.x - f.x1), Math.Max(f.z0 - c.z, c.z - f.z1)), c.y, ayak, ref y); } return y;
        }
        static void Alcak(double a, double d, double c, double ayak, ref double y) { if (d < 0) d = 0; if (d < .45 && a > ayak + 1.2 && a - .17 < y) y = Math.Min(y, c - (c - a + .17) * HM.Kis((.45 - d) / .28, 0, 1)); }

        bool Basamakli(double x, double z, double y, out KutuDunyasi.Doseme f)
        {
            _f.Clear(); F.Dosemeler(x, z, x, z, _f); for (int i = 0; i < _f.Count; i++) { f = _f[i]; if (f.bas > 0 && f.Icinde(x, z) && Math.Abs(f.Ust(x, z) - y) < .03) return true; } f = default; return false;
        }
        /// <summary>Basamaklı merdivende (çarpışması düz rampadır) ayağın bastığı görünen basamağın üstü. y: rampada bulunan yükseklik; merdiven değilse aynısı döner.</summary>
        public double BasamakUstu(double x, double z, double y) { if (!Basamakli(x, z, y, out var f)) return y; double a = Math.Min(f.y0, f.y1), h = (Math.Max(f.y0, f.y1) - a) / f.bas; return a + h * Math.Min(f.bas, Math.Floor((y - a) / h + 1e-6) + 1); }
        /// <summary>Merdivende gövde görüntüsü yarım basamak yukarıda durur, diz çökük kalmaz.</summary>
        public double BasamakPayi(double x, double y, double z) { if (!Basamakli(x, z, y, out var f)) return 0; double a = Math.Min(f.y0, f.y1), b = Math.Max(f.y0, f.y1), h = (b - a) / f.bas; return h * .5 * HM.Kis(Math.Min(y - a, b - y) / h, 0, 1); }
    }

    /// <summary>Gövdelerin ayakları ve kalçası için o anki haritanın basamaklı merdivenleri; harita yoksa null.</summary>
    public static class Basamaklar { public static KameraCevresi Aktif; }
}
