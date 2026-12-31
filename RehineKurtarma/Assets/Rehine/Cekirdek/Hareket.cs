using System;

namespace Rehine
{
    public struct Girdi { public uint no; public sbyte ix, iz; public float yaw, pitch; public Tus tus; public SilahNo silah; public BombaTur bomba; public uint gorulenAn; }

    /// <summary>Bir askerin hareket durumu. Telefon aynı adımı kendisi atar (gecikme hissedilmez), sunucu doğrular.</summary>
    public struct HareketDurum
    {
        public V3 p, v; public float yaw, pitch, yana, boy; public Durus durus; public bool yerde, kosuyor; public float ziplamaSoguma;
    }

    public static class Hareket
    {
        const float R = .30f, ADIM = .46f, YERCEKIMI = 15f;

        public static void Adim(ref HareketDurum s, in Girdi g, Harita h, float dt, bool agir = false)
        {
            s.yaw = g.yaw; s.pitch = Mat.Kis(g.pitch, -80, 80);
            var istenen = (g.tus & Tus.Yat) != 0 ? Durus.Yatik : (g.tus & Tus.Egil) != 0 ? Durus.Egik : Durus.Ayakta;
            if (istenen != s.durus && (istenen > s.durus || !h.Dolu(s.p.x, s.p.z, s.p.y + .5f, s.p.y + Kural.Boy(istenen), .24f))) s.durus = istenen;
            s.boy = Kural.Boy(s.durus);
            float ix = g.ix / 127f, iz = g.iz / 127f, l = (float)Math.Sqrt(ix * ix + iz * iz); if (l > 1) { ix /= l; iz /= l; l = 1; }
            bool nisan = (g.tus & Tus.Nisan) != 0;
            s.kosuyor = (g.tus & Tus.Kos) != 0 && s.durus == Durus.Ayakta && iz > .5f && !nisan && !agir && (g.tus & Tus.Ates) == 0;
            float hiz = s.durus == Durus.Yatik ? 1.05f : s.durus == Durus.Egik ? 2.3f : s.kosuyor ? 6.7f : nisan ? 2.6f : 4.5f; if (iz < -.3f) hiz *= .8f; if (agir) hiz *= .6f;
            float cs = Mat.Cos(s.yaw * Mat.DER), sn = Mat.Sin(s.yaw * Mat.DER), hx = (ix * cs + iz * sn) * hiz, hz = (-ix * sn + iz * cs) * hiz, iv = (s.yerde ? 45f : 9f) * dt;
            float fx = hx - s.v.x, fz = hz - s.v.z, f = (float)Math.Sqrt(fx * fx + fz * fz); if (f > iv) { fx *= iv / f; fz *= iv / f; } s.v.x += fx; s.v.z += fz;
            float yh = 0; if (s.durus != Durus.Yatik && !s.kosuyor) yh = ((g.tus & Tus.SagaEgil) != 0 ? 1 : 0) - ((g.tus & Tus.SolaEgil) != 0 ? 1 : 0); s.yana = Mat.Yaklas(s.yana, yh, dt * 6f);
            s.ziplamaSoguma = Math.Max(0, s.ziplamaSoguma - dt);
            if ((g.tus & Tus.Zipla) != 0 && s.yerde && s.durus == Durus.Ayakta && s.ziplamaSoguma <= 0 && !agir) { s.v.y = 5.3f; s.yerde = false; s.ziplamaSoguma = .5f; }

            int n = Math.Max(1, (int)Math.Ceiling(s.v.YatayBoy * dt / .22f)); float d = dt / n;
            for (int i = 0; i < n; i++)
            {
                float x = s.p.x + s.v.x * d, z = s.p.z + s.v.z * d, x0 = x, z0 = z;
                if (h.It(ref x, ref z, s.p.y, s.p.y + s.boy, R, ADIM)) { float cx = x - x0, cz = z - z0, cb = (float)Math.Sqrt(cx * cx + cz * cz); if (cb > 1e-4f) { cx /= cb; cz /= cb; float ic = s.v.x * cx + s.v.z * cz; if (ic < 0) { s.v.x -= ic * cx; s.v.z -= ic * cz; } } }
                s.p.x = x; s.p.z = z;
                float zy = h.ZeminY(x, z, s.p.y + ADIM + .02f);
                if (s.yerde)
                {
                    if (s.p.y - zy < .48f) s.p.y = zy > s.p.y ? Math.Min(zy, s.p.y + d * 7f + (zy - s.p.y) * .35f) : zy; else { s.yerde = false; s.v.y = 0; }
                }
                else
                {
                    s.v.y -= YERCEKIMI * d; float y = s.p.y + s.v.y * d; if (s.v.y > 0 && h.Dolu(x, z, s.p.y + s.boy - .1f, y + s.boy, .2f)) { s.v.y = 0; y = s.p.y; }
                    if (y <= zy) { y = zy; s.yerde = true; s.v.y = 0; }
                    s.p.y = y;
                }
            }
        }

        /// <summary>Göz (mermi çıkış) noktası; yana eğilince kayar.</summary>
        public static V3 Goz(in HareketDurum s) { float a = s.yaw * Mat.DER, k = s.yana * .42f; return new V3(s.p.x + Mat.Cos(a) * k, s.p.y + Kural.Goz(s.durus) - Math.Abs(s.yana) * .06f, s.p.z - Mat.Sin(a) * k); }

        /// <summary>Işın gövdeye değiyor mu? 0 yok, 1 gövde, 2 baş, 3 bacak.</summary>
        public static int Vurus(V3 a, V3 d, V3 p, float yaw, Durus durus, float yana, float enUzak, out float t)
        {
            t = enUzak; int s = 0; float ca = Mat.Cos(yaw * Mat.DER), sa = Mat.Sin(yaw * Mat.DER);
            if (durus == Durus.Yatik)
            {
                V3 on = new V3(sa, 0, ca);
                if (Kapsul(a, d, p + on * .10f + new V3(0, .2f, 0), p + on * -.85f + new V3(0, .15f, 0), .22f, ref t)) s = 1;
                if (Kapsul(a, d, p + on * .42f + new V3(0, .32f, 0), p + on * .44f + new V3(0, .34f, 0), .15f, ref t)) s = 2; return s;
            }
            float b = Kural.Boy(durus), k = yana * .40f; V3 bas = new V3(p.x + ca * k, p.y + b - .15f, p.z - sa * k), bel = new V3(p.x, p.y + b * .52f, p.z);
            if (Kapsul(a, d, bel, V3.Ara(bel, bas, .72f), .23f, ref t)) s = 1;
            if (Kapsul(a, d, p + new V3(0, .15f, 0), bel, .19f, ref t)) s = 3;
            if (Kapsul(a, d, bas, bas + new V3(0, .03f, 0), .145f, ref t)) s = 2; return s;
        }
        static bool Kapsul(V3 a, V3 d, V3 p, V3 q, float r, ref float t)
        {
            // iki doğru arasındaki en yakın nokta; ışın birim uzunlukta
            V3 u = q - p, w = a - p; float B = V3.Nokta(d, u), C = u.Kare, D = V3.Nokta(d, w), E = V3.Nokta(u, w), pay = C - B * B, s1, s2;
            s1 = pay < 1e-6f ? 0 : (B * E - C * D) / pay; s2 = C < 1e-8f ? 0 : Mat.Kis((E + B * s1) / C, 0, 1); s1 = B * s2 - D; if (s1 < 0) return false;
            V3 x = w + d * s1 - u * s2; float k = x.Kare; if (k > r * r) return false; float g = s1 - (float)Math.Sqrt(r * r - k); if (g < 0) g = 0; if (g >= t) return false; t = g; return true;
        }
    }
}
