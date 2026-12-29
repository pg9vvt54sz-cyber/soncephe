using System;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Bir kelebek: yer (web ekseni), kanat genişliği (eksi: dik duran büyük kelebek), yön, çırpma evresi ve hızı, saydamlık (kelebek.js koy).</summary>
    public struct Kelebek { public double x, y, z, boy, yon, evre, hiz, a; }

    /// <summary>Kelebek sürüsünün hareketi (kelebek.js): öldürme sahnesi, kutu ve silah çevresindeki halka, anlık savrulma. Bellek ayırmaz.</summary>
    public static class KelebekHareketi
    {
        public const int Kucuk = 20, SahneSayisi = Kucuk + 1; const double TAU = Math.PI * 2;
        static double Kis(double v) => Math.Min(1, Math.Max(0, v));
        static double Git(double v) { v = Kis(v); return v * v; }
        static double Cik(double v) { v = 1 - Kis(v); return 1 - v * v * v; }
        static double Asi(double v) { v = Kis(v) - 1; return 1 + 2.7 * v * v * v + 1.7 * v * v; }

        /// <summary>Öldürme sahnesi: küçükler yerden helezonla yükselir, büyük kristal kelebekte birleşir, sonra dağılır. t 0–1, i 0 = büyük kelebek.</summary>
        public static Kelebek Sahne(int i, double t)
        {
            if (i == 0) { double U = Asi((t - .34) / .16), p = Kis((t - .74) / .14); return new Kelebek { y = 1.36 + .06 * Math.Sin(t * 11) + .22 * Git((t - .5) / .3), z = .1, boy = -.80 * Math.Max(.01, U) * (1 + .4 * p), yon = .16 * Math.Sin(t * 7), evre = .75, hiz = 9, a = t < .34 ? 0 : 1 - Git(p) }; }
            int k = i - 1; double e = k * 2.399; var o = new Kelebek { evre = k * .37, hiz = 22 + k % 4 * 3 };
            if (t < .47) { double b = k * .008, u = Kis((t - b) / (.44 - b)); if (t >= b && u < 1) { double r = 1.05 * (1 - u * u) + .12, w = e + u * 7.5; o.x = Math.Sin(w) * r; o.z = Math.Cos(w) * r; o.y = .05 + 1.45 * u; o.yon = w + 1.6; o.boy = .085 + .05 * Math.Sin(u * Math.PI); o.a = Math.Min(1, u * 9) * (1 - Git((u - .88) / .12)); } }
            else { double b = .73 + k * .003, u = Kis((t - b) / (1 - b)); if (t >= b) { double r = 1.9 * Cik(u) * (.6 + k * 7 % 5 * .11); o.x = Math.Sin(e) * r; o.z = Math.Cos(e) * r * .8; o.y = 1.45 + (k * 5 % 7 * .17 - .3) * Cik(u) + .07 * Math.Sin(u * 16 + k) + .35 * u; o.yon = e; o.boy = .13 * (1 - .3 * u); o.a = Math.Min(1, u * 14) * (1 - Git((u - .6) / .4)); } }
            return o;
        }

        /// <summary>Bir nesnenin çevresinde dönen kelebek (sandık, lobideki silah). t saniye.</summary>
        public static Kelebek Halka(int i, double t, double r, double y, double boy)
        {
            double e = i * 2.399, h = i % 2 == 1 ? 1 : -1, a = e + t * (.55 + i % 3 * .12) * h, q = r * (.82 + .22 * Math.Sin(t * .9 + e));
            return new Kelebek { x = Math.Cos(a) * q, z = Math.Sin(a) * q, y = y + .16 * Math.Sin(t * 1.3 + e * 2) + i % 3 * r * .22, boy = boy * (.8 + i % 3 * .2), yon = Math.Atan2(-Math.Sin(a) * h, Math.Cos(a) * h), evre = i * .37, hiz = 13 + i % 4 * 2, a = 1 };
        }
    }

    /// <summary>Anlık savrulan kelebekler (kelebek.js kelebekKur sac): şarjör takma, silah inceleme, Kelebek Dansı. Yerler Unity eksenindedir.</summary>
    public sealed class KelebekSavrulma
    {
        public struct Uye { public double x, y, z, vx, vy, vz, b, e, h, t, T, s; }
        readonly Uye[] _l; int _bas; public int Sayi { get; private set; }
        public KelebekSavrulma(int enCok) { _l = new Uye[enCok]; }
        public ref Uye this[int i] => ref _l[(_bas + i) % _l.Length];

        public void Sac(Vector3 p, int n, double boy = .045, double hiz = .55, double sure = 1.5, double yay = .08)
        {
            for (int i = 0; i < n; i++)
            {
                if (Sayi >= _l.Length) { _bas = (_bas + 1) % _l.Length; Sayi--; }
                double a = Zar.Arasi(0, TAU), h = hiz * Zar.Arasi(.5, 1.3); Sayi++;
                this[Sayi - 1] = new Uye { x = p.x + Zar.Arasi(-.5, .5) * yay, y = p.y + Zar.Arasi(-.5, .5) * yay, z = p.z + Zar.Arasi(-.5, .5) * yay, vx = Math.Cos(a) * h, vy = hiz * Zar.Arasi(.5, 1.4), vz = Math.Sin(a) * h, b = boy * Zar.Arasi(.7, 1.4), e = Zar.Arasi(0, 1), h = Zar.Arasi(20, 30), t = -i * .03, T = sure * Zar.Arasi(.75, 1.25), s = Zar.Arasi(0, TAU) };
            }
        }
        const double TAU = Math.PI * 2;

        public void Kare(double dt)
        {
            int n = 0; double f = Math.Exp(-dt * 1.5);
            for (int i = 0; i < Sayi; i++)
            {
                var k = this[i]; k.t += dt; if (k.t >= k.T) continue;
                if (k.t >= 0) { k.vx = k.vx * f + Math.Sin(k.t * 7 + k.s) * dt * .9; k.vz = k.vz * f + Math.Cos(k.t * 6 + k.s) * dt * .9; k.vy = k.vy * f + dt * .16; k.x += k.vx * dt; k.y += (k.vy + Math.Sin(k.t * 11 + k.s) * .10) * dt; k.z += k.vz * dt; }
                this[n++] = k;
            }
            Sayi = n;
        }
        public void Temizle() { Sayi = 0; }
    }
}
