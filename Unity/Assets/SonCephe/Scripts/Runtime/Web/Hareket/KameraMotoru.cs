using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Kameranın dünyaya sorduğu: ışın (ilk engelin uzaklığı; yoksa en), döşeme kesişimi (a→b yolunun açık oranı 0–1) ve altındaki yer. Döşemeli ve siperli dünyalar bunları KameraCevresi ile yanıtlar.</summary>
    public interface IKameraDunyasi
    {
        double Isin(Nokta o, double dx, double dy, double dz, double en);
        double Kat(Nokta a, Nokta b, double pay);
        double Zemin(double x, double z, double y);
        /// <summary>Yolu döşeme ya da kiriş kesiyorsa b'yi açığa çıkaran düşey kayma (h: şimdiki); yoksa false.</summary>
        bool KatYer(Nokta a, Nokta b, double h, out double kay);
        /// <summary>p'yi duvardan ve siper toprağından r kadar açığa iter.</summary>
        void It(Nokta p, double r);
        /// <summary>Birinci şahısta alçak tavanda gözün ineceği yükseklik; gerekmezse c.y.</summary>
        double BasEgik(Nokta c, double ayak);
    }

    /// <summary>
    /// Üçüncü şahıs kamerası (web/kamera105.js). Dönüş hiç yumuşatılmaz; engelde hemen yaklaşır, açılınca saniyeye bağlı uzaklaşır; omuz da ayrıca denetlenir.
    /// Yöntem hh-hang/three-player-controller CameraSystem'den uyarlanmıştır (MIT, © 2026 屈航; metin HareketMotoru.cs sonunda).
    /// </summary>
    public sealed class KameraMotoru
    {
        // KAMERA
        public const double Uzak = 3.6, Omuz = .56, Ust = .3, Goz = 1.66, GozComel = 1.18, GozSurun = .66, GozYat = .7, TabanY = 1.15, Asagi = -1.15, Yukari = 1, Dikey = .85, YakinAsagi = .25, /* m: kameranın çevresinde boş kalan küre (yakın düzlemin köşesi .15-.18 uzakta) */ Kure = .18, PayY = .2, EnX = .17, EnY = .13,
            /* kapalı yer: tavan bu kadar yukarıya kadar aranır (m), kamera tavandan en az bu kadar aşağıda (m), omuz noktasının üstünde bırakılan boşluk (m), yörüngenin yatıklaşma sınırı (rad), geçiş (1/sn) */ TavanEn = 3.4, TavanPay = .26, TavanOda = .3, TavanEgim = .32, TavanHiz = 12,
            /* 1/sn: döşemenin öbür yanına kayma */ KatHiz = 26, Acil = 9, YanAcil = 11, OmuzHiz = 12, GozHiz = 11, HavaHiz = 5, Donus = 15, DonusEn = 2.2, Gizle = .4, Goster = .5;

        /// <summary>Karenin girdisi (web'deki g).</summary>
        public sealed class Girdi { public double x, y, z, yaw, pitch, omuz = 1, uzak = 1, gec, geri, comel, surun, hava, havaUzak = 3.9, acele, taban; public bool yat; }
        /// <summary>k: arkaya, y: omuza açıklık oranı · h: düşey kayma · a: tavanın ağırlığı (-1: daha ölçülmedi) · t: tavanın altındaki sınır yükseklik · e: yörüngenin yatıklaşması.</summary>
        sealed class Hafiza { public double k = 1, y = 1, h, a = -1, t, e; }

        readonly IKameraDunyasi D; public IKameraDunyasi Dunya => D; readonly Nokta O = new Nokta(), A = new Nokta(), B = new Nokta(), C = new Nokta(); readonly Hafiza s1 = new Hafiza(), s0 = new Hafiza();
        /// <summary>poz: çizilen kamera; asil: serbest bakış olmasa duracağı yer (nişan ve mermi hep buradan).</summary>
        public readonly Nokta poz = new Nokta(), asil = new Nokta(); /// <summary>Dönülen nokta (baş).</summary>
        public readonly Nokta bas = new Nokta();
        public double yaw, pitch, d = Uzak, gy, gp; public bool gizli, serbest, tut; double om = double.NaN, goz = double.NaN, hava;

        public KameraMotoru(IKameraDunyasi dunya) { D = dunya; }
        public void Sifirla() { om = goz = double.NaN; hava = 0; s1.k = s1.y = s0.k = s0.y = 1; s1.h = s0.h = 0; s1.a = s0.a = -1; s1.e = s0.e = 0; tut = serbest = false; gy = gp = 0; gizli = false; }

        /// <summary>Her dokunuş aynı anda ve tam uygulanır (piksel başına açı; kare hızıyla ilgisi yoktur).</summary>
        public static void Bak(HareketGovde p, double dyaw, double dpitch) { p.yaw += dyaw; p.pitch = HM.Kis(p.pitch + dpitch * Dikey, Asagi, Yukari); }
        public void SerbestBak(double dyaw, double dpitch, double egim) { gy += dyaw; gp = HM.Kis(egim + gp + dpitch * Dikey, Asagi, Yukari) - egim; }
        /// <summary>Serbest bakış bitti: kısa yoldan geri döner.</summary>
        public void Birak() { tut = false; gy = HM.Sar(gy); }

        double Yerles(double yw, double pt, Girdi g, Hafiza s, double dt, Nokta c)
        {
            double sy = Math.Sin(yw), cy = Math.Cos(yw), sp = Math.Sin(pt), cp = Math.Cos(pt), fx = -sy * cp, fy = sp, fz = -cy * cp, rx = cy, rz = -sy, ux = sy * sp, uy = cp, uz = cy * sp;
            // baş üstü: alçak tavanda dönülen nokta iner
            A.x = g.x; A.z = g.z; A.y = g.y + goz; double tb = g.taban > 0 ? g.taban : TabanY;
            O.x = g.x; O.z = g.z; O.y = g.y + Math.Min(tb, goz); double ye = double.PositiveInfinity; bool ilk = s.a < 0;
            {   // kapalı yer (çadır, tünel, sığınak, kemer, kat, çatı arası): üstte tavan varsa kamera onun altında kalır; dışarıdan çatının üstünü ya da göğü göstermez
                double u = D.Isin(O, 0, 1, 0, TavanEn); A.y = Math.Min(A.y, O.y + Math.Max(0, u - PayY)); bool v = u < TavanEn && hava == 0; if (ilk) s.a = v ? 1 : 0; else s.a += ((v ? 1 : 0) - s.a) * HM.Pay(dt, TavanHiz);
                if (v) { s.t = Math.Max(O.y + u - TavanPay, A.y); if (s.a > .98) s.a = 1; } else if (s.a < .02) s.a = 0; if (s.a != 0) ye = s.t + (1 - s.a) * 2.2;
            }
            // omuz
            double gec = 1 - .6 * g.gec, yan = Omuz * om * gec * (1 - hava), ust = (Ust + .28 * HM.Kis((-pt - .2) / .6, 0, 1) * (1 - g.gec)) * (1 - hava) + hava * 1.15, bx = rx * yan, by = Math.Min(ust, Math.Max(0, ye - A.y - TavanOda)), bz = rz * yan, bl = Math.Sqrt(bx * bx + by * by + bz * bz);
            double b = 1; if (bl > .01) { double u = D.Isin(A, bx / bl, by / bl, bz / bl, bl + PayY); b = Math.Max(0, Math.Min(1, (u - PayY) / bl)); C.x = A.x + bx * b; C.y = A.y + by * b; C.z = A.z + bz * b; b *= D.Kat(A, C, PayY); }
            s.y = b < s.y ? b : s.y + (b - s.y) * HM.Pay(dt, YanAcil); if (b - s.y < .002) s.y = b;
            B.x = A.x + bx * s.y; B.y = A.y + by * s.y; B.z = A.z + bz * s.y; D.It(B, Kure);
            // arka: ortadan ve yakın düzlemin dört köşesinden
            double uzak = (Uzak * g.uzak * (1 - YakinAsagi * HM.Kis((-pt - .2) / .6, 0, 1) * (1 - g.gec)) - g.geri) * (1 - .72 * Math.Min(1, g.gec / .6)) * (1 - hava) + hava * g.havaUzak, sinr = double.PositiveInfinity;
            {   // alçak tavanda yörünge yatıklaşır (bakış açısı değişmez): kamera karaktere yapışmadan tavanın altında kalır. Uzaklık sınırı varılacak yörüngeye göredir: geçerken kamera ileri geri atlamaz
                bool ta = !double.IsInfinity(ye); double a = ta && pt < 0 ? HM.Kis(-pt - Math.Asin(HM.Kis((ye - B.y) / Math.Max(.1, uzak), 0, 1)), 0, TavanEgim) : 0; s.e = ilk ? a : s.e + (a - s.e) * HM.Pay(dt, TavanHiz); if (s.e < .002) s.e = 0;
                if (ta && pt + a < 0) sinr = Math.Max(0, ye - B.y) / Math.Sin(-pt - a); if (s.e != 0) { double p = pt + s.e, c1 = Math.Cos(p); fx = -sy * c1; fy = Math.Sin(p); fz = -cy * c1; }
            }
            double t = Math.Min(D.Isin(B, -fx, -fy, -fz, uzak + PayY), sinr + PayY);
            for (int i = 0; i < 4; i++)
            {   // köşe duvarın ya da kirişin içinden başlamaz: yoksa kamera karaktere yapışır
                double a = (i & 1) != 0 ? EnX : -EnX, e = (i & 2) != 0 ? EnY : -EnY, kx = rx * a + ux * e, ky = uy * e, kz = rz * a + uz * e, kl = Math.Sqrt(kx * kx + ky * ky + kz * kz), q = Math.Max(0, Math.Min(1, (D.Isin(B, kx / kl, ky / kl, kz / kl, kl + .02) - .02) / kl));
                O.x = B.x + kx * q; O.y = B.y + ky * q; O.z = B.z + kz * q; t = Math.Min(t, D.Isin(O, -fx, -fy, -fz, uzak + PayY));
            }
            double k = Math.Max(0, Math.Min(uzak, t - PayY)) / uzak, ek = 0; C.x = B.x - fx * uzak * k; C.y = B.y - fy * uzak * k; C.z = B.z - fz * uzak * k;
            { double q = D.Kat(B, C, PayY), u = 0; bool var_ = false; if (k * q < .999) { C.x = B.x - fx * uzak; C.y = B.y - fy * uzak; C.z = B.z - fz * uzak; var_ = D.KatYer(A, C, s.h, out u) && !(C.y + u > ye); } if (!var_) k *= q; else { k = 1; ek = u; } }
            s.h += (ek - s.h) * HM.Pay(dt, ek != 0 ? KatHiz : YanAcil); if (Math.Abs(ek - s.h) < .002) s.h = ek; if (s.h != ek && !Acik(fx, fy, fz, uzak * k, k > 0 ? s.h : 0)) s.h = ek; // ara yer duvarın içindeyse beklemeden geçer
            s.k = k < s.k ? k : s.k + (k - s.k) * HM.Pay(dt, Acil); if (k - s.k < .002) s.k = k; double m = uzak * s.k; // engelde hemen yaklaşır, açılınca yumuşak uzaklaşır
            c.x = B.x - fx * m; c.y = B.y - fy * m; c.z = B.z - fz * m; if (s.h != 0) c.y += s.h * Math.Min(1, m / Math.Max(.01, uzak * k)); D.It(c, Kure); double z = D.Zemin(c.x, c.z, c.y) + PayY; if (c.y < z && z <= ye) c.y = z; if (c.y > ye) c.y = ye;
            if (s == s1) bas.Al(A);
            {   // baş ile kamera arasında duvar köşesi, kiriş kalmaz: görüş kesiliyorsa kamera kesildiği yerin önüne gelir, açılınca yumuşak geri gider
                double x = c.x - A.x, y = c.y - A.y, v = c.z - A.z, l = Math.Sqrt(x * x + y * y + v * v); if (l > .05)
                {
                    double u = D.Isin(A, x / l, y / l, v / l, l + .05), q = u < l + .05 ? Math.Max(0, Math.Min(1, (u - PayY) / l)) : 1; if (!HareketHizi.Web) q = Math.Min(q, D.Kat(A, c, .12)); /* merdivenin yan kenarının arkasında da kalmaz */ if (q < 1 || u < l + .05) { c.x = A.x + x * q; c.y = A.y + y * q; c.z = A.z + v * q; s.k *= q; s.h *= q; D.It(c, Kure); return m * q; }
                }
            }
            return m;
        }
        bool Acik(double fx, double fy, double fz, double u, double h) { double x = B.x - fx * u - A.x, y = B.y - fy * u + h - A.y, z = B.z - fz * u - A.z, l = Math.Sqrt(x * x + y * y + z * z); if (l < .01) return true; if (D.Isin(A, x / l, y / l, z / l, l + .05) < l + .05) return false; if (HareketHizi.Web) return true; O.x = A.x + x; O.y = A.y + y; O.z = A.z + z; return D.Kat(A, O, .05) >= 1; } // geçerken döşemenin arkasında da kalmaz

        public void Kare(Girdi g, double dt)
        {
            double cm = Goz - (Goz - GozComel) * g.comel, gw = g.yat ? GozYat : cm + (GozSurun - cm) * g.surun;
            goz = double.IsNaN(goz) ? gw : goz + (gw - goz) * HM.Pay(dt, GozHiz); om = double.IsNaN(om) ? g.omuz : om + (g.omuz - om) * HM.Pay(dt, OmuzHiz * (1 + 2.5 * g.acele)); if (Math.Abs(g.omuz - om) < .001) om = g.omuz;
            hava += (g.hava - hava) * HM.Pay(dt, HavaHiz); if (Math.Abs(g.hava - hava) < .001) hava = g.hava;
            if (!tut && (gy != 0 || gp != 0)) { double u = HM.Boy(gy, gp), a = Math.Min(u, Math.Max(u * HM.Pay(dt, Donus), DonusEn * dt)), o = u - a < .002 ? 0 : 1 - a / u; gy *= o; gp *= o; }
            bool sb = gy != 0 || gp != 0; if (sb && !serbest) { s0.k = s1.k; s0.y = s1.y; s0.h = s1.h; s0.a = s1.a; s0.t = s1.t; s0.e = s1.e; }
            serbest = sb; yaw = g.yaw + gy; pitch = g.pitch + gp;
            d = Yerles(yaw, pitch, g, s1, dt, poz); if (sb) Yerles(g.yaw, g.pitch, g, s0, dt, asil); else asil.Al(poz);
            double e2 = HM.Boy(poz.x - g.x, poz.z - g.z); bool ic = poz.y > g.y - .1 && poz.y < g.y + goz + .35; gizli = ic && e2 < (gizli ? Goster : Gizle);
        }
    }

    /// <summary>
    /// Kameranın gövdeyi izleyişi (web/game.js aliKamera): zıplamada yükselişin bir kısmı izlenir, tırmanmada yumuşar, pencerede omuzdan ortaya geçip açıklıktan bakar; paraşütte uzaklaşır.
    /// </summary>
    public sealed class KameraTakip
    {
        double y, k, r, py, c, p, a, f1, h, f = .35, b, u, pr; bool yd = true; TirmanPlani W, T; double wYaw, wPitch;
        public readonly KameraMotoru.Girdi g = new KameraMotoru.Girdi();
        public void Sifirla() { y = k = r = c = p = a = f1 = h = b = u = pr = 0; py = 0; f = .35; yd = true; W = T = null; }

        /// <summary>gec: nişana geçiş 0–1 · hava: serbest düşüş/paraşüt · omuzSol · uzakAyar .7–1.6 · tepme: geri itme (m) · atesBek: ateş sonrası bekleme · yerY: altındaki zemin · havaDal: dalış payı.</summary>
        public KameraMotoru.Girdi Kare(HareketGovde o, YuruyusHareketi Y, double dt, double gec, bool fpp, bool hava, bool parasut, double egilme, bool omuzSol, double uzakAyar, double tepme, double atesBek, double yerY, double havaDal)
        {
            var P = o.pos; bool yaya = !hava; var tr = yaya ? Y.tir : null; double tt = Y.tirT;
            c += ((tr != null && tr.dus && tt > .08 ? .85 : 0) - c) * HM.Pay(dt, 5);
            var pn = tr != null && tr.tip == EngelTipi.Pencere ? tr : null; if (pn != null && W != pn) { W = pn; wYaw = o.yaw; wPitch = o.pitch; }
            if (W != null && pn == null)
            {
                double d = (P.x - W.x) * W.nx + (P.z - W.z) * W.nz;
                if (tr != null || hava || fpp || gec > .02 || d > W.w + 1.9 || d < -.8 || Math.Abs(P.y - W.g) > 1 || Math.Abs(HM.Sar(o.yaw + HM.PI - W.psi)) > 1.1) W = null;
            }
            p += ((W != null ? 1 : 0) - p) * HM.Pay(dt, W != null ? 11 + 3 * Math.Min(4, W.hiz) : 4); if (p < .001) p = 0;
            {   // pencerede kamera omuzdan ortaya geçer ve pencereye hizalanır; geçince bakış eski yönüne döner
                double hd = W != null && (pn != null || !(o.hiz > 2.6) && !(atesBek > .1) && Math.Abs(HM.Sar(o.yaw - wYaw)) + Math.Abs(o.pitch - wPitch) < .04) ? 1 : 0;
                a += (hd - a) * HM.Pay(dt, hd > 0 ? 11 : 8); if (a < .002) a = 0; if (W != null) f1 = HM.Sar(W.psi - HM.PI - o.yaw);
            }
            if (tr != null)
            {
                if (T != tr) { T = tr; b = py - k; }
                if (tr.dus && tr.h < 1.45) { double s = HM.Kis(tt / tr.sure, 0, 1); k = P.y - (b + (tr.g - b) * s * s * (3 - 2 * s)); f = 1; y = tr.g; r = 0; yd = false; }
                else { k = HM.Kis((k + P.y - py) * Math.Exp(-dt * 9), -.6, .6); r = k; y = P.y; yd = true; }
            }
            else
            {
                bool yer = hava || Y.S.yerde; T = null; if (yer) { y = P.y; f = .35; }
                double q = yer ? 0 : f * HM.Kis(P.y - y, 0, 1.2); if (yer != yd) { yd = yer; r = k - q; }
                r *= Math.Exp(-dt * 9); if (hava) k = r = 0; else k = q + r;
            }
            py = P.y;
            g.x = P.x; g.y = P.y - k + (hava ? 0 : Y.S.gorY); g.z = P.z; g.yaw = o.yaw + f1 * a; g.pitch = o.pitch * (1 - .85 * a);
            g.omuz = (egilme != 0 ? egilme : omuzSol ? -1 : 1) * (1 - p); g.uzak = HM.Kis(uzakAyar, .7, 1.6) * (1 - .5 * p); g.gec = gec; g.geri = tepme;
            g.comel = hava ? 0 : Math.Max(Y.durus.com, c); g.surun = hava ? 0 : Y.durus.Yerdelik;
            if (p > 0 && W != null) h = HM.Kis(W.s + .5 - (g.y + 1.96 - .48 * g.comel), -.8, .4);
            if (p > 0) g.y += h * p;
            g.acele = W != null ? 1 : 0; g.taban = W != null ? Math.Max(1.15, W.s + .15 - g.y) : 0;
            if (tr != null)
            {   // duvarı aşarken dönülen nokta duvarın içinde kalmaz
                double d = (P.x - tr.x) * tr.nx + (P.z - tr.z) * tr.nz, w = tr.w < 5 ? tr.w : 0, e = HM.Kis(1 - Math.Max(Math.Max(-d, d - w), 0) / .45, 0, 1), v = tr.s + .3; if (e > 0) { g.y += Math.Max(0, v - 1.66 + .48 * g.comel - g.y) * e * e * (3 - 2 * e); g.taban = Math.Max(g.taban != 0 ? g.taban : 1.15, v - .15 - g.y); }
            }
            g.yat = o.yarali || !o.yasiyor; g.hava = hava ? 1 : 0;
            { double q = hava && !parasut ? 1 : 0; u += (q - u) * HM.Pay(dt, 4); if (!hava) u = 0; g.y -= .95 * u; double c0 = hava && parasut ? HM.Kis((P.y - yerY - 6) / 20, 0, 1) : 0; pr = hava ? pr + (c0 - pr) * HM.Pay(dt, 2) : 0; g.y += 2.45 * pr; }
            if (!hava && o.suda && o.dalD > 0) g.y -= 1.05 * HM.Kis(o.dalD / .9, 0, 1);
            g.havaUzak = parasut ? 6.4 + 3.9 * pr : 4.5 + .7 * havaDal; return g;
        }
    }

    /// <summary>Görüş açısı ve hassasiyet (web/game.js tabanFov, optikFov, sensNow).</summary>
    public static class Gorus
    {
        // boy59.js GOZ: göz yüksekliği ayakta, çömelik, yerde
        public static readonly double[] Goz = { 1.8, 1.2, .46 };
        public const double FovGecis = 14, EgilmeKay = .66, EgilmeYat = .21;
        /// <summary>Ayar yatay (16:9) derecedir, dikeye çevrilir.</summary>
        public static double TabanFov(bool fpp, double fovT, double fovF) { double y = fpp ? HM.Kis(fovF, 80, 103) : HM.Kis(fovT, 70, 95); return 2 * Math.Atan(Math.Tan(y * HM.PI / 360) * 9 / 16) * 180 / HM.PI; }
        public static double OptikFov(double taban, double buyutme) => buyutme == 1 ? taban : 2 * Math.Atan(Math.Tan(taban * HM.PI / 360) / buyutme) * 180 / HM.PI;
    }
}
