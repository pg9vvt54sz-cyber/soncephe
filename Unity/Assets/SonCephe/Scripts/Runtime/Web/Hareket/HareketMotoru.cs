using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Oyuncu hareket motoru (web/hareketMotoru.js'in bire bir karşılığı). Animasyon, joystick ve IK bilmez: dünya yönü ve hedef hız alır, konum ve hız üretir.
    /// Yöntem hh-hang/three-player-controller 0.6.3'ten uyarlanmıştır (MIT, © 2026 屈航; tam metin dosyanın sonunda).
    /// </summary>
    public sealed class HareketMotoru
    {
        // hareketMotoru.js MOTOR
        public const double Adim = 1.0 / 120, EnDt = .1, HavaIvme = 5, HavaSap = 1.6, HavaDon = 3.2, G = 14, EnDusus = 55, Zipla = 5.2,
            Basamak = .45, Egim = 50, Kay = 9, Yokla = .4, Gor = 16, CikHiz = 4.5;
        static double Ivme => HareketHizi.Ivme; static double DonIvme => HareketHizi.DonIvme; static double Fren => HareketHizi.Fren; static double Don => HareketHizi.Don; static double EnDon => HareketHizi.EnDon;
        static readonly double KosEgim = Math.Cos(Egim * Math.PI / 180);

        public interface IDunya
        {
            double Zemin(double x, double z, double y);
            void It(Nokta p, double r, double y);
            /// <summary>Yalnız siper ve tünel duvarı.</summary>
            void Siper(Nokta p, double r, double y);
            double Tavan(double x, double z, double y);
            void Son(Nokta p, Nokta once, double dt);
        }

        /// <summary>Girdi: dünya yönü (0–1), hedef hız (m/sn), kalkış hızı (0: zıplama yok), yerinde zıplamada yatay itiş.</summary>
        public sealed class Girdi { public double x, z, hiz, zipla; public bool it; public double itx, itz; }

        readonly IDunya D;
        public double vx, vy, vz, hiz, bak = double.NaN, egim, gorY, inis, yol, kx, kz;
        public bool yerde = true, dik, hizliDon, kalkti;
        /// <summary>Gövdeye göre gidiş yönü: 0 ileri, saat yönünde sekizde bir; −1: duruyor.</summary>
        public int yon8 = -1;

        readonly Nokta once = new Nokta(), D0 = new Nokta();
        double Nx, Ny = 1, Nz; bool Nbas; double nx = double.NaN, ny, nz;

        public HareketMotoru(IDunya d) { D = d; }

        public bool BakVar => !double.IsNaN(bak);

        public void Sifirla()
        {
            kx = kz = 0; vx = vy = vz = hiz = gorY = inis = egim = 0;
            yerde = true; dik = false; bak = double.NaN; yon8 = -1;
        }

        // bir eksende eğim: iki ayrı aralıkta aynı eğim okunuyorsa yamaç, okunmuyorsa basamak kenarı
        double Eks(Nokta p, double y, double x, double z)
        {
            const double a = .12;
            double i1 = D.Zemin(p.x + x * a, p.z + z * a, y) - y, i2 = D.Zemin(p.x + x * 2 * a, p.z + z * 2 * a, y) - y, g1 = y - D.Zemin(p.x + -x * a, p.z + -z * a, y), g2 = y - D.Zemin(p.x + -x * 2 * a, p.z + -z * 2 * a, y);
            double u = i1 / a, v = i2 / (2 * a), s = g1 / a, t = g2 / (2 * a), pay = .25 + .25 * Math.Abs(u);
            bool i = Math.Abs(u - v) < pay, g = Math.Abs(s - t) < .25 + .25 * Math.Abs(s);
            if (!i || !g || Math.Abs(u - s) > .6 + .3 * Math.Abs(u)) Nbas = true;
            return i && g ? (u + s) / 2 : i ? u : g ? s : 0;
        }

        /// <summary>Orada durulamaz mı: dik yamaç, kayar.</summary>
        public bool Kayar(Nokta p) { Normal(p, p.y); nx = double.NaN; return !Nbas && Ny < KosEgim; }
        void Normal(Nokta p, double y)
        {
            Nbas = false; double gx = Eks(p, y, 1, 0), gz = Eks(p, y, 0, 1), l = Math.Sqrt(gx * gx + 1 + gz * gz);
            Nx = -gx / l; Ny = 1 / l; Nz = -gz / l;
        }

        // merkez yakın yer bulamazsa (dar aralık, kenar) çevrede dört nokta yoklanır: iki tahta arasından düşülmez; yürürken boşluğun öbür yanı bir basamak yüksekse ona basar
        double Yer(Nokta p, double r)
        {
            double g = D.Zemin(p.x, p.z, p.y);
            if (p.y - g <= Basamak) return g;
            double k = r * Yokla;
            for (int i = 0; i < 4; i++)
            {
                double h = D.Zemin(p.x + (i == 0 ? k : i == 1 ? -k : 0), p.z + (i == 2 ? k : i == 3 ? -k : 0), p.y);
                if (h > g && h <= p.y + (yerde ? Basamak : .05)) g = h;
            }
            return g;
        }

        // Koşarken tek adımda 12-45 cm yükselten yer basamak mı, yoksa kesintisiz dik yamaç mı (65-83°)? Basamağın önü de üstü de düzdür, yamaç adımın ortasında ve ilerisinde aynı eğimle sürer; yamaca koşarak çıkılmaz
        bool Ucurum(Nokta p, double x0, double z0, double y1)
        {
            if (y1 - p.y < .01) return false; double y0 = yerde ? p.y : D.Zemin(x0, z0, p.y), cik = y1 - y0, dx = p.x - x0, dz = p.z - z0, l = HM.Boy(dx, dz); if (cik < (yerde ? .1 : .02) || l < 1e-5 || cik < l * 1.8) return false;
            if (Math.Abs(D.Zemin(x0 + dx * .5, z0 + dz * .5, p.y) - y0 - cik * .5) > cik * .2) return false; double k = .1 / l, ileri = D.Zemin(p.x + dx * k, p.z + dz * k, y1) - y1, e = cik / l * .1; return ileri > e * .5 && ileri < e * 2;
        }

        bool Yarda(double x, double z, double y) => D.Zemin(x, z, y) - y > Basamak;

        // Yarım metreden dik yükselen arazi duvardır: koşarak ya da zıplayarak içinden tepesine çıkılmaz, boyunca kayılır (kutu ve döşeme Zemin'de zaten bir basamağı aşamaz)
        void Yamac(Nokta p, double x0, double z0)
        {
            double y1 = D.Zemin(p.x, p.z, p.y); if (y1 - p.y <= Basamak && !Ucurum(p, x0, z0, y1)) return; _degdi = true; const double a = .15;
            double gx = D.Zemin(p.x + a, p.z, p.y) - D.Zemin(p.x - a, p.z, p.y), gz = D.Zemin(p.x, p.z + a, p.y) - D.Zemin(p.x, p.z - a, p.y), l = HM.Boy(gx, gz); if (l < 1e-6) { p.x = x0; p.z = z0; return; }
            gx /= l; gz /= l; double q = (p.x - x0) * gx + (p.z - z0) * gz; if (q > 0) { p.x -= gx * q; p.z -= gz * q; double w = vx * gx + vz * gz; if (w > 0) { vx -= gx * w; vz -= gz * w; } if (!yerde && (w = kx * gx + kz * gz) > 0) { kx -= gx * w; kz -= gz * w; } }
            if (D.Zemin(p.x, p.z, p.y) - p.y > Basamak) { p.x = x0; p.z = z0; }
        }

        // Basamağın üstünde baş sığmıyorsa (alçak pencere, kiriş altı) çıkılmaz, önünde durulur. Yoksa gövde çıkar, üstteki duvar geri iter, yine çıkar: yerinde titrerdi
        double BasSigar(Nokta p, double r, double g0)
        {
            D0.x = p.x; D0.y = g0; D0.z = p.z; D.It(D0, r, g0); double ix = D0.x - p.x, iz = D0.z - p.z, l = HM.Boy(ix, iz); if (l < .01) return g0; D0.y = p.y; if (Yer(D0, r) > g0 - .05) return g0; // itilen yer de basamağın üstünde: yana kayarak çıkar
            ix /= l; iz /= l; double q = (p.x - once.x) * ix + (p.z - once.z) * iz, w = vx * ix + vz * iz; if (q < 0) { p.x -= ix * q; p.z -= iz * q; } if (w < 0) { vx -= ix * w; vz -= iz * w; }
            double g = Yer(p, r); if (g - p.y > .05) { p.x = once.x; p.z = once.z; g = Yer(p, r); } return g;
        }

        // Dar köşeye dayanan gövde iki duvarın arasında gidip gelmesin: çubuk aynıyken bir önceki karenin tersine dönen küçük adım atılmaz.
        // Oyuncu tutulmaz: istenen yön son atılan adımdan beri döndüyse (duvarda yavaşça bakış çevirmek) ya da ters yön 0,12 sn sürerse adım atılır; yine geri dönüyorsa titremedir, bekleme iki katına çıkar
        bool _degdi, _degdiO; double _adX, _adZ, _gdX, _gdZ, _gdH, _geriT, _geriEn = .12; readonly Nokta _kare = new Nokta();
        void Durul(Nokta p, Girdi g, double dt, bool yerdeydi)
        {
            double dx = p.x - _kare.x, dz = p.z - _kare.z; bool ayni = g.hiz > 0 && Math.Abs(g.x - _gdX) + Math.Abs(g.z - _gdZ) < .03 && Math.Abs(g.hiz - _gdH) < .3, degdi = _degdi || _degdiO; _degdiO = _degdi; if (!ayni) { _geriT = 0; _geriEn = .12; }
            if (ayni && degdi && yerde && yerdeydi && dx * _adX + dz * _adZ < 0 && HM.Boy(dx, dz) < Math.Min(.06, 3 * dt))
            {
                _geriT += dt; if (_geriT < _geriEn) { p.Al(_kare); nx = double.NaN; gorY *= .5; vx *= .5; vz *= .5; return; } _geriEn = Math.Min(4, _geriEn * 2);
            }
            _geriT = 0; _adX = dx; _adZ = dz; _gdX = g.x; _gdZ = g.z; _gdH = g.hiz;
        }

        void IcAdim(Nokta p, Girdi g, double r, double h)
        {
            double L = HM.Boy(g.x, g.z); bool ileri = L > 1e-3 && g.hiz > 0;
            double tx = ileri ? g.x / L * g.hiz : 0, tz = ileri ? g.z / L * g.hiz : 0, v0x = vx, v0z = vz, dx = tx - vx, dz = tz - vz, d = HM.Boy(dx, dz);
            if (d > 0 && !dik)
            {
                bool ters = ileri && vx * tx + vz * tz < 0;
                double a = yerde ? ileri ? ters ? DonIvme : Ivme : Fren : ileri ? HavaIvme : 0, k = Math.Min(1, a * h / d);
                vx += dx * k; vz += dz * k;
                if (!yerde)
                {
                    double ax = vx - kx, az = vz - kz, m1 = HM.Boy(ax, az);
                    if (m1 > HavaSap) { vx = kx + ax / m1 * HavaSap; vz = kz + az / m1 * HavaSap; }
                }
            }
            if (g.zipla > 0 && yerde && !dik)
            {
                vy = g.zipla; yerde = false; g.zipla = 0; kalkti = true;
                if (g.it) { vx = g.itx; vz = g.itz; g.it = false; }
                kx = vx; kz = vz;
            }
            if (dik)
            {
                vx += Nx * Kay * h; vz += Nz * Kay * h; double v = HM.Boy(vx, vz);
                if (v > 7) { vx *= 7 / v; vz *= 7 / v; }
            }
            once.Al(p);
            // yatay yol: iki uç hızın ortalaması; yokuşta yüzey boyunca gidilir, yatay hız eğimin kosinüsüyle kısalır
            double mx = (v0x + vx) / 2 * h, mz = (v0z + vz) / 2 * h, m = HM.Boy(mx, mz);
            if (m > 0 && yerde && !Nbas) { double e = -(Nx * mx + Nz * mz) / m / Ny, c = 1 / Math.Sqrt(1 + e * e); mx *= c; mz *= c; }
            double parca = Math.Min(6, Math.Max(1, Math.Ceiling(m / (r * .5))));
            for (int i = 0; i < parca; i++)
            {
                double x0 = p.x, z0 = p.z; p.x += mx / parca; p.z += mz / parca;
                if (yerde && m > 0)
                {
                    // dik yamaca tırmanılmaz: yokuş yukarı bileşen silinir, yamaç boyunca kayarak gidilir
                    double y1 = D.Zemin(p.x, p.z, p.y), cik = y1 - p.y, dl = HM.Boy(p.x - x0, p.z - z0);
                    if (dl > 1e-5 && cik > dl * 1.19 && cik < .12)
                    {
                        Normal(p, y1);
                        if (!Nbas && Ny < KosEgim)
                        {
                            double l = HM.Boy(Nx, Nz); if (l == 0) l = 1;
                            double ux = Nx / l, uz = Nz / l, q = (p.x - x0) * ux + (p.z - z0) * uz;
                            if (q < 0) { p.x -= ux * q; p.z -= uz * q; double w = vx * ux + vz * uz; if (w < 0) { vx -= ux * w; vz -= uz * w; } }
                        }
                    }
                }
                if (m > 0 && !HareketHizi.Web) Yamac(p, x0, z0);
                double hx = p.x, hz = p.z; D.It(p, r, p.y);
                // engel basamak mı: bir basamak yukarıdan yol açıksa ve gidilen yönde basılacak yüzey varsa geçilir
                double it = HM.Boy(p.x - hx, p.z - hz); if (yerde && m > 0 && it > 1e-4)
                {
                    double ux = mx / m, uz = mz / m, c = 0; for (int j = 1; j <= 2; j++) { double q = D.Zemin(hx + ux * r * j * .55, hz + uz * r * j * .55, p.y) - p.y; if (q > c && q <= Basamak) c = q; }
                    if (c > .02)
                    {   // iten şeyin üstü, aradaki basamaktan bir basamaktan fazla yüksekse (fıçı, sandık, alçak duvar) basamak değildir: içinden geçilmez
                        double k = (r + .02) / it, t = D.Zemin(p.x + (hx - p.x) * k, p.z + (hz - p.z) * k, p.y + .3) - p.y; if (t <= c + Basamak)
                        {
                            D0.x = hx; D0.y = p.y; D0.z = hz; D.It(D0, r, p.y + (HareketHizi.Web ? Basamak : c + .02)); // yalnız basılacak yüzey kadar yükselir: yokuşta yarım metrelik kayanın içine girilmez
                            D.Siper(D0, r, p.y); // siper ve tünel duvarı basamak değildir: yukarıdan bakınca yok sayılmaz
                            if (HM.Boy(D0.x - hx, D0.z - hz) < it - 1e-4) { p.x = D0.x; p.z = D0.z; }
                        }
                    }
                }
                // dik toprak (uçurum, krater yarı): bir adımda basamaktan çok yükseliyorsa duvardır, içine girilip tepesine ışınlanılmaz; kenarı boyunca kayılır
                if (m > 0 && Yarda(p.x, p.z, p.y) && !Yarda(x0, z0, p.y)) { if (!Yarda(p.x, z0, p.y)) p.z = z0; else if (!Yarda(x0, p.z, p.y)) p.x = x0; else { p.x = x0; p.z = z0; } }
                // engelin içinde kalan gövde (siperin kıyısından düşme, kutunun kenarına iniş) tek karede metrelerce atılmaz, en çok 9 m/sn ile dışarı kayar
                if (!HareketHizi.Web)
                {
                    double bx = p.x - hx, bz = p.z - hz, bl = HM.Boy(bx, bz);
                    if (bl > 1e-6)
                    {   // kutudan inerken gövdenin kenarda kalan yarısı kutunun içindedir: duvara doğru gidilen yol geri alınır, gerisi yumuşak çıkar (bir karede 30 cm yana atlama olmaz)
                        _degdi = true; double q = -((hx - x0) * bx + (hz - z0) * bz) / bl, en = Math.Max(0, q) * 1.05 + CikHiz * h; if (bl > en) { p.x = hx + bx / bl * en; p.z = hz + bz / bl * en; }
                    }
                }
                // itilme yönündeki hız silinir: duvara sürtünerek gidilir, duvarda hız birikmez
                double ix = p.x - hx, iz = p.z - hz, il = HM.Boy(ix, iz);
                if (il > 1e-6)
                {
                    double ux = ix / il, uz = iz / il, w = vx * ux + vz * uz;
                    if (w < 0) { vx -= ux * w; vz -= uz * w; }
                    if (!yerde) { double q = kx * ux + kz * uz; if (q < 0) { kx -= ux * q; kz -= uz * q; } }
                }
            }
            // düşey
            double g0 = Yer(p, r); if (yerde && !HareketHizi.Web && g0 - p.y > .05 && g0 - p.y <= Basamak) g0 = BasSigar(p, r, g0);
            if (!yerde)
            {
                double vy0 = vy; vy = Math.Max(-EnDusus, vy - G * h); p.y += (vy0 + vy) / 2 * h;
                if (vy > 0) { double t = D.Tavan(p.x, p.z, p.y); if (p.y > t) { p.y = Math.Max(g0, t); vy = 0; } }
                double g1 = Math.Max(g0, Yer(p, r));
                if (vy <= 0 && p.y <= g1)
                {
                    inis = Math.Max(inis, -vy);
                    double b = g1 - p.y + vy * h; if (b > .03) gorY -= b; // basamak payıyla üste çıktı: görüntü ve kamera sıçramaz
                    p.y = g1; vy = 0; yerde = true;
                }
                else if (vy > 0 && p.y < g1) { double b = g1 - p.y, v = vy * vy - 2 * G * b; gorY -= b; p.y = g1; if (v > 0) vy = Math.Sqrt(v); else { vy = 0; yerde = true; } } // yokuş yukarı zıplayan toprağa gömülmez; çıkabileceği yükseklik artmaz
            }
            else if (p.y - g0 > Basamak) { yerde = false; vy = 0; kx = vx; kz = vz; } // kenardan çıktı
            else if (g0 - p.y > Basamak + .15 && !HareketHizi.Web) p.y += Math.Min(g0 - p.y, 7 * h); // siper içindeki yüksek sete itildi: bir karede bir metre zıplamaz, çıkar
            else { gorY += p.y - g0; p.y = g0; }                                     // basamak ve yamaç: yere yapışık
            dik = false; egim = 0;
            if (yerde)
            {
                if (p.x != nx || p.y != ny || p.z != nz) { Normal(p, p.y); nx = p.x; ny = p.y; nz = p.z; } // duran karakterde yeniden ölçülmez
                egim = Nbas ? 0 : Math.Acos(Math.Min(1, Ny));
                if (!Nbas && Ny < KosEgim) dik = true;
            }
            else { nx = double.NaN; Nx = Nz = 0; Ny = 1; Nbas = false; }
            D.Son(p, once, h);
            if (yerde) yol += HM.Boy(p.x - once.x, p.z - once.z);
        }

        /// <summary>Bir kare. bakis: gövdenin döneceği yön (rad, 0 = +z).</summary>
        public void Kare(Nokta p, Girdi g, double dt, double r, double bakis)
        {
            dt = Math.Min(EnDt, Math.Max(0, dt)); kalkti = false; inis = 0;
            if (!(dt > 0)) return;
            int n = (int)Math.Max(1, Math.Ceiling(dt / Adim - 1e-6)); double h = dt / n; bool yerdeydi = yerde; _kare.Al(p); _degdi = false;
            for (int i = 0; i < n; i++) IcAdim(p, g, r, h);
            if (!HareketHizi.Web) Durul(p, g, dt, yerdeydi);
            g.zipla = 0;
            hiz = HM.Boy(vx, vz);
            if (hiz < .02 && !(g.hiz > 0 && (g.x != 0 || g.z != 0))) vx = vz = hiz = 0;
            if (!BakVar) bak = bakis;
            {
                double f = HM.Sar(bakis - bak), a = Math.Abs(f), k = Math.Min(Math.Min(a, a * (1 - Math.Exp(-dt * Don))), (yerde || hizliDon ? EnDon : HavaDon) * dt);
                bak = HM.Sar(bak + HM.Isaret(f) * (a < .002 ? a : k));
            }
            if (hiz < .15) yon8 = -1;
            else
            {
                double a = HM.Sar(bak - Math.Atan2(vx, vz)); // sınırda gidip gelmesin diye 4° pay
                if (yon8 < 0 || Math.Abs(HM.Sar(a - yon8 * Math.PI / 4)) > Math.PI / 8 + .07) yon8 = ((int)HM.Yuvarla(a * 4 / Math.PI) + 8) % 8;
            }
            gorY = Math.Abs(gorY) > .6 ? 0 : gorY * Math.Exp(-dt * Gor);
        }

        /// <summary>Sunucu düzeltmesi, ışınlanma, doğuş: konum dışarıdan yazılınca eski hız taşınmaz.</summary>
        public void Tasindi(Nokta p) { Sifirla(); p.y = Math.Max(p.y, D.Zemin(p.x, p.z, p.y)); }
    }
}
/*
three-player-controller — MIT License
Copyright (c) 2026 屈航
Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:
The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
*/
