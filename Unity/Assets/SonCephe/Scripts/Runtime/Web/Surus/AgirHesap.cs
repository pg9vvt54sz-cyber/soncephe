using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Uçan ağır mermi (kurulu56.js): t &lt; 0 iken henüz namludan çıkmamıştır; T kestirilen varış, (tx,ty,tz) düşeceği yer.</summary>
    public sealed class AgirMermi
    {
        public string kimlik = ""; public double t, T, x0, y0, z0, vx, vy, vz, g, tx, ty, tz, perde = .94, bol = 22; public bool islik;
        public void Yer(double s, Nokta o) { o.x = x0 + vx * s; o.y = y0 + vy * s - g * s * s / 2; o.z = z0 + vz * s; }
    }

    /// <summary>Siper havanı (havan56.js; sunucu/havan56.js ile aynı sayılar).</summary>
    public static class HavanHesap
    {
        public const double Ara = 2.2, Aci = Math.PI / 3, En = 420, Az = 40, Yaricap = 7, AgizY = 1.12, Birak = .5, El = .28, Al = 1.42, Yakin = 2.1; public const int Mermi = 150;
        public static double Tepe(double d) => Math.Max(38, d * .45); public static double Sure(double d) => 2.6 + d / 85; public static double Yukselis(double d) => Math.Atan2(4 * Tepe(d), d);
        /// <summary>Atıştan sonra, mermi istenene kadar beklenen an (sn) ve dolum hareketinin hızı.</summary>
        public const float Bos = .84f, DolHiz = .74f;
        /// <summary>Atılan mermi: h havanın yeri ve yönü, a yana açı, u uzaklık, hedefY düşeceği yerin yüksekliği.</summary>
        public static void At(AgirMermi s, double hx, double hy, double hz, double yaw, double a, double u, double hedefY)
        {
            double w = yaw + a; s.x0 = hx + Math.Sin(w) * .2; s.z0 = hz + Math.Cos(w) * .2; s.y0 = hy + AgizY; s.tx = hx + Math.Sin(w) * u; s.tz = hz + Math.Cos(w) * u; s.ty = hedefY; double T = s.T = Sure(u), H = Tepe(u); s.t = -Birak; s.g = 8 * H / T / T; s.vx = (s.tx - s.x0) / T; s.vy = (hedefY - s.y0 + 4 * H) / T; s.vz = (s.tz - s.z0) / T; s.islik = false; s.perde = .94; s.bol = 22;
        }
        /// <summary>Nişan yayının k (0–1) noktası.</summary>
        public static void Yay(AgirMermi s, double tepe, double k, Nokta o) { o.x = s.x0 + (s.tx - s.x0) * k; o.y = s.y0 + (s.ty - s.y0) * k + 4 * tepe * k * (1 - k); o.z = s.z0 + (s.tz - s.z0) * k; }
        /// <summary>Yayın önünü kesen yamaç ya da ev varsa merminin patlayacağı oran; yoksa 1.</summary>
        public static double Kesme(ISurusDunyasi d, AgirMermi s, double tepe, Nokta a, Nokta b)
        {
            double son = 1; for (int i = 8; i < 14; i++) { double k0 = i / 14.0, k1 = (i + 1) / 14.0; Yay(s, tepe, k0, a); Yay(s, tepe, k1, b); double dx = b.x - a.x, dy = b.y - a.y, dz = b.z - a.z, L = Math.Sqrt(dx * dx + dy * dy + dz * dz), t = d.Isin(a.x, a.y, a.z, dx / L, dy / L, dz / L, L); if (t < L) { son = k0 + (k1 - k0) * t / L; break; } }
            for (int i = 8; i < 28 && i / 28.0 < son; i++) { Yay(s, tepe, i / 28.0, a); if (a.y < d.Zemin(a.x, a.z, a.y + 60) - .2) { son = i / 28.0; break; } }
            return son;
        }
    }

    /// <summary>Obüs (obus56.js; sunucu/obus56.js ile aynı sayılar). Dolum evreleri: kasaya git, mermiyi al, kamaya dön, sür, kamayı kapat, yerine dön.</summary>
    public static class ObusHesap
    {
        const double D2 = Math.PI / 180; public const double Hiz = 152, G = 12, Aci = 35 * D2, Az = -3 * D2, En = 45 * D2, Don = 22 * D2, Uz = 3.3, Yaricap = 10, Yakin = 2.8, Fov = 22, EksenY = 1.35; public const int Mermi = 40;
        /// <summary>Durma yerleri (yerel x, z): nişancı, doldurucu (kama), kasa.</summary>
        public static readonly double[][] Yerler = { new[] { .86, -.98 }, new[] { -.52, -1.62 }, new[] { -2.25, -.95 } }; public static readonly double[] Tek = { 1.6, 2.5, 4.2, 4.7, 5.9, 6.4, 7 }, Iki = { .8, 1.3, 2.3, 2.6, 3.4, 3.8, 4 };
        /// <summary>Namludan düşüşe kadar yol; s.T süre, s.tx.. düşeceği yer.</summary>
        public static void Yol(ISurusDunyasi d, AgirMermi s, double mx, double my, double mz, double yaw, double a, double e)
        {
            double w = yaw + a, c = Math.Cos(e), dx = Math.Sin(w) * c, dy = Math.Sin(e), dz = Math.Cos(w) * c; s.g = G; s.x0 = mx + dx * Uz; s.y0 = my + EksenY + dy * Uz; s.z0 = mz + dz * Uz; s.vx = dx * Hiz; s.vy = dy * Hiz; s.vz = dz * Hiz; double ox = s.x0, oy = s.y0, oz = s.z0;
            for (double t = .06; t < 26; t += .06 + (t > 1 ? .04 : 0))
            {
                double x = s.x0 + s.vx * t, y = s.y0 + s.vy * t - G * t * t / 2, z = s.z0 + s.vz * t; bool vur = y < d.Zemin(x, z, y + 2.5); if (!vur) { double ex = x - ox, ey = y - oy, ez = z - oz, L = Math.Sqrt(ex * ex + ey * ey + ez * ez); vur = d.Isin(ox, oy, oz, ex / L, ey / L, ez / L, L) < L; }
                if (vur) { double lo = 0, hi = 1; for (int k = 0; k < 5; k++) { double o = (lo + hi) / 2; if (oy + (y - oy) * o < d.Zemin(ox + (x - ox) * o, oz + (z - oz) * o, oy + (y - oy) * o + 2.5)) hi = o; else lo = o; } s.T = t; s.tx = ox + (x - ox) * hi; s.ty = oy + (y - oy) * hi; s.tz = oz + (z - oz) * hi; return; }
                ox = x; oy = y; oz = z;
            }
            s.T = 26; s.tx = ox; s.ty = oy; s.tz = oz;
        }
        /// <summary>Dolum sürerken durulacak yer (yerel, namluyla dönmüş). ca: namlunun yana açısı; doldurucu: ikinci kişi.</summary>
        public static void DolumYeri(double t, bool tekKisi, bool doldurucu, double ca, out double x, out double z)
        {
            var E = tekKisi ? Tek : Iki; double sc = Math.Sin(ca), cc = Math.Cos(ca); var ev = doldurucu ? Yerler[1] : Yerler[0]; double Bx = Yerler[1][0] * cc + Yerler[1][1] * sc, Bz = Yerler[1][1] * cc - Yerler[1][0] * sc, Sx = ev[0] * cc + ev[1] * sc, Sz = ev[1] * cc - ev[0] * sc, Gx = Yerler[2][0], Gz = Yerler[2][1], Ax = .35 * cc - 2.35 * sc, Az_ = -2.35 * cc - .35 * sc;
            if (t < E[0]) { if (doldurucu) Kay(Sx, Sz, Gx, Gz, t / E[0], out x, out z); else { double k = t / E[0]; if (k < .42) Kay(Sx, Sz, Ax, Az_, k / .42, out x, out z); else Kay(Ax, Az_, Gx, Gz, (k - .42) / .58, out x, out z); } }
            else if (t < E[1]) { x = Gx; z = Gz; } else if (t < E[2]) Kay(Gx, Gz, Bx, Bz, (t - E[1]) / (E[2] - E[1]), out x, out z); else if (t < E[5] || doldurucu) { x = Bx; z = Bz; }
            else { double k = (t - E[5]) / (E[6] - E[5]); if (k < .5) Kay(Bx, Bz, Ax, Az_, k * 2, out x, out z); else Kay(Ax, Az_, Sx, Sz, k * 2 - 1, out x, out z); }
        }
        static void Kay(double ax, double az, double bx, double bz, double k, out double x, out double z) { k = HM.Kis(k, 0, 1); k = k * k * (3 - 2 * k) * .5 + k * .5; x = ax + (bx - ax) * k; z = az + (bz - az) * k; }
    }

    /// <summary>Hava saldırısının uçakları ve füzeleri (hucum52.js; rota ve füze listesi sunucudan 'hc' ile gelir).</summary>
    public static class HucumHesap
    {
        public const double Hiz = 52, Ust = 42, FuzeHiz = 235, Bas = 170, Uyari = 7.5, G = 9.81, DusSure = 4.6, Cik = 14; public const int Adet = 4;
        public static readonly double[][] Kol = { new[] { 0.0, 0 }, new[] { -34.0, 42 }, new[] { 34.0, 42 } };
        /// <summary>i. uçağın t anındaki yeri. (x, z) hedef, yon uçuş yönü, Y uçuş yüksekliği, tg hedefin üstünden geçiş anı.</summary>
        public static void Ucak(double x, double z, double yon, double Y, double tg, int i, double t, Nokta o) { double sx = Math.Sin(yon), sz = Math.Cos(yon), l = Kol[i][0], k = Hiz * (t - tg) - Kol[i][1]; o.x = x + sx * k + sz * l; o.y = Y; o.z = z + sz * k - sx * l; }
        /// <summary>Vurulan uçağın düşüşü: (x0,z0) vurulduğu yer, b düşeceği yer, k 0–1.</summary>
        public static void Dusus(double x0, double z0, double yon, double Y, double bx, double by, double bz, double k, Nokta o) { double T = Hiz * DusSure, vx = Math.Sin(yon) * T, vz = Math.Cos(yon) * T; o.x = x0 + vx * k + (bx - x0 - vx) * k * k; o.y = Y + 5 * Math.Sin(Math.PI * Math.Min(1, k * 1.6)) * (1 - k) + (by + .6 - Y) * Math.Pow(k, 2.1); o.z = z0 + vz * k + (bz - z0 - vz) * k * k; }
        /// <summary>Füzenin u (0–1) anındaki yeri: yavaş başlar, hızlanır; yol namlu ucundan hedefe düzdür.</summary>
        public static void Fuze(double ax, double ay, double az, double hx, double hy, double hz, double u, Nokta o) { double k = u * (.7 + .3 * u); o.x = ax + (hx - ax) * k; o.y = ay + (hy - ay) * k; o.z = az + (hz - az) * k; }
        /// <summary>Serbest düşen bomba: yatay hızı uçağınkidir.</summary>
        public static void Bomba(double ax, double ay, double az, double hx, double hy, double hz, double t, double T, Nokta o) { double k = t / T; o.x = ax + (hx - ax) * k; o.y = ay - .5 * G * t * t; o.z = az + (hz - az) * k; }
    }
}
