using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Surus;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Haritanın çarpışmasını (HaritaCarpisma: sunucunun kullandığı kutu, döşeme, arazi, siper verisi) hareketin, kameranın ve sürüşün sorduğu biçime çevirir. Motor bağımsızdır; web koordinatında çalışır.
    /// Kurallar web/game.js groundAt, boxTopAt, collide, ustEngel, suDerin, merdivenAlti ve web/merdiven56.js ile aynıdır. z &gt; 5000 bekleme alanıdır (BEK_Z), orada <see cref="bekleme"/> yanıtlar.
    /// </summary>
    public class HaritaCarpismaKoprusu : IHareketDunyasi, IKameraDunyasi, IDosemeKaynagi, IAracDunyasi, IEngelDunyasi
    {
        public const double BekZ = 5000;
        public readonly HaritaCarpisma C; readonly HashSet<int> _k = new HashSet<int>(), _f = new HashSet<int>(); readonly List<HaritaCarpisma.EkKutu> _e = new List<HaritaCarpisma.EkKutu>(); readonly byte[] _yok;
        /// <summary>Maç başı bekleme alanı; yoksa düz zemin.</summary>
        public IHareketDunyasi bekleme; public IKameraDunyasi beklemeKamera;
        /// <summary>Oyuncu harita sınırına dayandı ("Harita sınırı").</summary>
        public event Action SinirdaDurdu;
        /// <summary>Haritanın kendi kenarından sonra uygulanan ek engel (araçlar, havan, obüs; AracYonetici).</summary>
        public Action<Nokta, Nokta, double> kenarEk;
        /// <summary>Karargâhın kalkanı (Çanakkale); yoksa null.</summary>
        public KalkanHesabi kalkan;
        /// <summary>Savaş gemileri (Çanakkale): gövdeleri yürüyeni, yüzeni, kamerayı ve mermiyi geçirmez; yoksa null.</summary>
        public List<Gemi> gemiler;

        public HaritaCarpismaKoprusu(HaritaCarpisma c, HaritaPaketi veri) { C = c; _yok = veri != null && veri.Var("yok") ? veri.U1("yok") : null; Cevre = new KameraCevresi(this, this, this); }

        static bool Bek(double z) => z > BekZ;
        /// <summary>Kameranın katı dünyası ve basamaklı merdivenler.</summary>
        public readonly KameraCevresi Cevre;
        public void Siper(Nokta p, double r, double y) { if (Bek(p.z) || !C.Buyuk || C.Arazi.Siper == null) return; double x = p.x, z = p.z; C.Arazi.Siper.It(ref x, ref z, r, y); p.x = x; p.z = z; }
        public double Toprak(double x, double z) => Bek(z) || !C.Buyuk || C.Arazi.Siper == null ? double.NaN : C.Arazi.Al(x, z);
        readonly HashSet<int> _dk = new HashSet<int>();
        public void Dosemeler(double x0, double z0, double x1, double z1, List<KutuDunyasi.Doseme> L)
        {
            if (Bek(z0)) return; _dk.Clear(); C.KatlariAl(x0, z0, x1, z1, _dk); var K = C.Kat; foreach (int i in _dk) { int j = i * 6, e = C.Eksen[i]; L.Add(new KutuDunyasi.Doseme { x0 = K[j], x1 = K[j + 1], z0 = K[j + 2], z1 = K[j + 3], y0 = K[j + 4], y1 = K[j + 5], eksen = e & 3, mer = (e & 4) != 0, yan = (e & 8) != 0, bas = C.Bas != null ? C.Bas[i] : 0 }); }
        }
        public double Zemin(double x, double z, double y)
        {
            if (Bek(z)) return bekleme != null ? bekleme.Zemin(x, z, y) : 0; double g = C.Zemin(x, z, y), t = C.KutuTepe(x, z, y, 0); return t > g ? t : g;
        }
        public void Carp(Nokta p, double r, double y, double boy)
        {
            if (Bek(p.z)) { if (bekleme != null) bekleme.Carp(p, r, y, boy); return; }
            double x = p.x, z = p.z; C.It(ref x, ref z, r, y, boy > 0 ? boy : 1.6); if (C.Buyuk && C.Arazi.SinirIcine(ref x, ref z) && SinirdaDurdu != null) SinirdaDurdu(); p.x = x; p.z = z; if (kalkan != null) kalkan.It(p, r, y, true); if (gemiler != null) GemiHesap.It(gemiler, p, r, y);
        }
        /// <summary>Araç siper duvarına takılmaz; ağır olanı dikenli teli ezer (buyuk.js siperIt).</summary>
        public void AracCarp(Nokta p, double r, double y, bool agir)
        {
            if (Bek(p.z)) { if (bekleme != null) bekleme.Carp(p, r, y, 0); return; }
            double x = p.x, z = p.z; C.It(ref x, ref z, r, y, 1.6, false, agir ? 2 : 1); if (C.Buyuk) C.Arazi.SinirIcine(ref x, ref z); p.x = x; p.z = z; if (kalkan != null) kalkan.It(p, r, y, false); if (gemiler != null) GemiHesap.It(gemiler, p, r, y);
        }

        // ---- siper duvarı, dikenli tel ve demir engel (buyuk.js siperTirman; siper52.js tirman, engelTir)
        SiperSorgu.BosMu _bos; bool AyaktaBos(double x, double y, double z, double r) { _q.x = x; _q.y = y; _q.z = z; Carp(_q, r, y, 0); double a = _q.x - x, b = _q.z - z; return a * a + b * b < .0009; }
        public Engel EkEngel(Nokta p, double yaw, double r, double hiz, out bool yok)
        {
            yok = false; if (Bek(p.z) || !C.Buyuk || C.Arazi.Siper == null) return null; var S = C.Arazi.Siper; if (_bos == null) _bos = AyaktaBos; var t = S.Tirman(p.x, p.y, p.z, yaw, r, _bos, false, out yok); if (yok) return null; if (t != null && t.Merdivenle) { yok = true; return null; }
            if (t == null) t = S.EngelTir(p.x, p.y, p.z, yaw, r, hiz, _bos); if (t == null) return null;
            var o = new Engel { tip = t.Tel ? EngelTipi.Atla : EngelTipi.Tirman, h = t.H, s = t.Ust, g = t.G, yaw = t.Yaw, uc = t.Tel ? t.Uc : double.NaN, dus = t.UzunDusus, d0 = t.D[0], d1 = t.D[1], d2 = t.D[2] }; Yaz(o.P0, t.P, 0); Yaz(o.P1, t.P, 3); Yaz(o.P2, t.P, 6); Yaz(o.P3, t.P, 9); return o;
        }
        static void Yaz(Nokta n, double[] P, int i) { n.x = P[i]; n.y = P[i + 1]; n.z = P[i + 2]; }
        double KatY(int i, double x, double z)
        {
            int j = i * 6, e = C.Eksen[i] & 3; var K = C.Kat; return e == 0 ? K[j + 4] : K[j + 4] + (K[j + 5] - K[j + 4]) * HM.Kis(e == 1 ? (x - K[j]) / (K[j + 1] - K[j]) : (z - K[j + 2]) / (K[j + 3] - K[j + 2]), 0, 1);
        }
        bool KatIci(int i, double x, double z) { int j = i * 6; var K = C.Kat; return x >= K[j] && x <= K[j + 1] && z >= K[j + 2] && z <= K[j + 3]; }
        public double Tavan(double x, double z, double y)
        {
            if (Bek(z)) return bekleme != null ? bekleme.Tavan(x, z, y) : 1e9; double t = Math.Min(1e9, C.Tavan(x, z, y + .7, .2)); // asılı kutu: y0 > y + 1,2 (ustEngel)
            if (C.Buyuk && C.Arazi.Siper != null) t = Math.Min(t, C.Arazi.Siper.Tavan(x, z, y)); _f.Clear(); C.KatlariAl(x, z, x, z, _f); foreach (int i in _f) { if (!KatIci(i, x, z)) continue; double a = KatY(i, x, z) - .12; if (a > y + 1.6 && a < t) t = a; } return t;
        }
        public double ZiplaTavan(double x, double z, double y)
        {
            if (Bek(z)) return bekleme != null ? bekleme.ZiplaTavan(x, z, y) : y + 9; double s = C.Buyuk && C.Arazi.Siper != null ? C.Arazi.Siper.ZiplaTavan(x, z, y) : y + 9; return Math.Min(s, Tavan(x, z, y) - 1.93);
        }
        /// <summary>Su derinliği: deniz yüzü y = 0 (buyuk.js derin = −arazi).</summary>
        public double Derin(double x, double z) => Bek(z) || !C.Buyuk || !C.Arazi.DenizVar ? 0 : -C.Arazi.Al(x, z);

        // ---- merdiven yanları ve altı (merdiven56.js; yalnız 'mer' işaretli rampalar)
        const double MPay = .3, MAlcak = .2, MUst = 1.15;
        public void Kenar(Nokta p, Nokta o, double dt) { HaritaKenari(p, o, dt); if (kenarEk != null) kenarEk(p, o, dt); }
        // 'yan' işaretli merdivenin o yanında basılacak döşeme var mı (sahanlık, üst kat): varsa oradan çıkılır
        bool YanAcik(bool X, double k, int s, Nokta o, double y) => Zemin(X ? o.x : k + s * .1, X ? k + s * .1 : o.z, y) > y - .45 || Zemin(X ? o.x : k + s * .25, X ? k + s * .25 : o.z, y) > y - .45;
        void HaritaKenari(Nokta p, Nokta o, double dt)
        {
            if (Bek(p.z)) { if (bekleme != null) bekleme.Kenar(p, o, dt); return; } if (!C.Buyuk) return; _f.Clear(); C.KatlariAl(o.x, o.z, o.x, o.z, _f); var K = C.Kat; foreach (int i in _f)
            {
                if ((C.Eksen[i] & 4) == 0 || !KatIci(i, o.x, o.z)) continue; int j = i * 6; double y = KatY(i, o.x, o.z); if (o.y < y - .35 || o.y > y + MUst || y - Math.Min(K[j + 4], K[j + 5]) < MAlcak) continue; bool X = (C.Eksen[i] & 3) == 1;
                double e0 = K[X ? j + 2 : j] + MPay, e1 = K[X ? j + 3 : j + 1] - MPay; if ((C.Eksen[i] & 8) != 0) { if (YanAcik(X, e0 - MPay, -1, o, y)) e0 = -1e9; if (YanAcik(X, e1 + MPay, 1, o, y)) e1 = 1e9; } double v = X ? o.z : o.x, q = X ? p.z : p.x; if (v < e0) q = Math.Min(e0, Math.Max(q, v + 1.6 * dt)); else if (v > e1) q = Math.Max(e1, Math.Min(q, v - 1.6 * dt)); else q = q < e0 ? e0 : q > e1 ? e1 : q; if (X) p.z = q; else p.x = q; return;
            }
        }
        bool Yasak(int i, double x, double y, double z, double boy) { if (!KatIci(i, x, z)) return false; double t = KatY(i, x, z); int j = i * 6; return y <= t - .5 && y + boy >= t - ((C.Eksen[i] & 8) != 0 ? .5 : .36) && y >= Math.Min(C.Kat[j + 4], C.Kat[j + 5]) - 1; }
        readonly Nokta _q = new Nokta(); readonly List<int> _al = new List<int>();
        public void Alti(Nokta p, double boy, Nokta o)
        {
            if (Bek(p.z)) { if (bekleme != null) bekleme.Alti(p, boy, o); return; } _f.Clear(); C.KatlariAl(p.x, p.z, p.x, p.z, _f); if (_f.Count == 0) return; _al.Clear(); foreach (int i in _f) if ((C.Eksen[i] & 3) != 0) _al.Add(i); // düz döşeme merdiven değildir
            for (int n = 0; n < _al.Count; n++)
            {
                int i = _al[n], j = i * 6; var K = C.Kat; if (!Yasak(i, p.x, p.y, p.z, boy)) continue;
                if (o != null && !Yasak(i, o.x, p.y, o.z, boy)) { if (!Yasak(i, o.x, p.y, p.z, boy)) p.x = o.x; else if (!Yasak(i, p.x, p.y, o.z, boy)) p.z = o.z; else { p.x = o.x; p.z = o.z; } continue; }
                bool X = (C.Eksen[i] & 3) == 1; double a = K[X ? j + 2 : j] - .06, b = K[X ? j + 3 : j + 1] + .06, v = X ? p.z : p.x, x = p.x, z = p.z; if (Math.Abs(b - v) < Math.Abs(a - v)) { double w = a; a = b; b = w; }
                for (int t = 0; t < 2; t++) { double h = t == 0 ? a : b; _q.x = X ? x : h; _q.y = p.y; _q.z = X ? h : z; Carp(_q, .3, p.y, 0); if (Math.Abs((X ? _q.z : _q.x) - h) < .35 && !Yasak(i, _q.x, p.y, _q.z, boy)) { double ix = _q.x - p.x, iz = _q.z - p.z, l = Math.Sqrt(ix * ix + iz * iz), k = o != null && l > .05 && !HareketHizi.Web ? .05 / l : 1; p.x += ix * k; p.z += iz * k; break; } } // yürürken bir adımda en çok 5 cm: gövde metrelerce yana atılmaz
            }
        }
        readonly Nokta _sg = new Nokta();
        /// <summary>Ayakta duran gövde oraya sığıyor mu.</summary>
        public bool Sigar(double x, double y, double z) { _sg.x = x; _sg.y = y; _sg.z = z; Carp(_sg, .28, y, 1.6); return Math.Abs(_sg.x - x) + Math.Abs(_sg.z - z) < .03; }
        /// <summary>Boydan derin suda mı.</summary>
        public bool Derinde(double x, double z) => Derin(x, z) > 1.1;
        public bool AltiDar(double x, double y, double z, double boy)
        {
            if (Bek(z)) return bekleme != null && bekleme.AltiDar(x, y, z, boy); _f.Clear(); C.KatlariAl(x, z, x, z, _f); foreach (int i in _f) if ((C.Eksen[i] & 3) != 0 && Yasak(i, x, y, z, boy)) return true; return false;
        }
        public void Kutular(double x, double z, double r, List<HareketKutu> L)
        {
            if (Bek(z)) { if (bekleme != null) bekleme.Kutular(x, z, r, L); return; } _k.Clear(); C.KutulariAl(x - r, z - r, x + r, z + r, _k); var B = C.B;
            foreach (int i in _k) { int j = i * 6; L.Add(new HareketKutu { x0 = B[j], x1 = B[j + 1], z0 = B[j + 2], z1 = B[j + 3], y0 = _yok != null && _yok[i] != 0 ? double.NaN : B[j + 4], h = B[j + 5], isin = C.Ray[i] == 1 }); }
            _e.Clear(); C.EkleriAl(x - r, z - r, x + r, z + r, _e); for (int i = 0; i < _e.Count; i++) { var k = _e[i]; if (k.Acik) L.Add(new HareketKutu { x0 = k.X0, x1 = k.X1, z0 = k.Z0, z1 = k.Z1, y0 = k.Y0, h = k.H, isin = k.YalnizMermi, kapi = k.Sahip != null }); }
        }

        // ---- kamera ve araç ışını
        double IKameraDunyasi.Isin(Nokta o, double dx, double dy, double dz, double en) => Bek(o.z) ? beklemeKamera != null ? beklemeKamera.Isin(o, dx, dy, dz, en) : dy < 0 ? Math.Min(en, o.y / -dy) : en : KatiIsin(o.x, o.y, o.z, dx, dy, dz, en);
        double KatiIsin(double x, double y, double z, double dx, double dy, double dz, double en) { en = Math.Min(en, C.Isin(x, y, z, dx, dy, dz, en)); if (kalkan != null) en = kalkan.Isin(x, y, z, dx, dy, dz, en); return gemiler != null ? GemiHesap.Isin(gemiler, x, y, z, dx, dy, dz, en) : en; }
        double IKameraDunyasi.Kat(Nokta a, Nokta b, double pay) => Cevre.Kat(a, b, pay);
        double IKameraDunyasi.Zemin(double x, double z, double y) => Bek(z) ? beklemeKamera != null ? beklemeKamera.Zemin(x, z, y) : 0 : C.Zemin(x, z, y - .3);
        bool IKameraDunyasi.KatYer(Nokta a, Nokta b, double h, out double kay) => Cevre.KatYer(a, b, h, out kay); void IKameraDunyasi.It(Nokta p, double r) => Cevre.It(p, r); double IKameraDunyasi.BasEgik(Nokta c, double ayak) => Cevre.BasEgik(c, ayak);

        // ---- merdivenler
        /// <summary>Haritanın dik merdivenleri. Küçük haritalarda verinin içindedir; Ada'nınkiler web/merdiven95.js ADA, Çanakkale'ninkiler siper merdivenleridir (SiperSorgu.Merdivenler).</summary>
        public static void Merdivenler(HaritaCarpisma c, HaritaPaketi veri, List<Merdiven> L)
        {
            L.Clear(); foreach (var o in veri.L("merdiven")) { var q = HaritaPaketi.Dizi(o); if (q.Length >= 6) L.Add(new Merdiven(q[0], q[1], q[2], q[3], q[4], q[5])); }
            if (c.Ad == "ada" && L.Count == 0) for (int i = 0; i < Ada.GetLength(0); i++) L.Add(new Merdiven(Ada[i, 0], Ada[i, 1], Ada[i, 2], Ada[i, 3], Ada[i, 4], Ada[i, 5]));
            var S = c.Buyuk ? c.Arazi.Siper : null; if (S == null) return; foreach (var m in S.Merdivenler) foreach (double dl in new[] { .95, 1.2, 1.5, .75 }) // siper52.js tirman: üstte ayakta durulan ilk yer
            {
                double qx = m.X + m.Nx * dl, qz = m.Z + m.Nz * dl, g = S.Yuz(qx, qz), x = qx, z = qz; if (g > m.Ust + .4) continue; c.It(ref x, ref z, .38, g, 1.6); if ((x - qx) * (x - qx) + (z - qz) * (z - qz) >= .0009) continue;
                L.Add(Merdiven.Siper(m.X, m.Z, m.Nx, m.Nz, m.Y, m.Ust, dl, g)); break;
            }
        }
        static readonly double[,] Ada =
        {
            { 1301.48, -19, 1, 0, 3.41, 8.59 }, { 1301.48, 106, 1, 0, 3.41, 8.59 }, { 1321.62, -38.71, -1, 0, 3.41, 8.59 }, { 1316.48, -14, 1, 0, 3.41, 8.59 }, { 1321.62, 10.78, -1, 0, 3.41, 8.59 }, { 1316.48, 86, 1, 0, 3.41, 8.59 }, { 1321.62, 136.83, -1, 0, 3.41, 8.59 }, { 1331.48, 6, 1, 0, 3.41, 8.59 }, { 1336.62, 80.64, -1, 0, 3.41, 8.59 }, { 1336.62, 105.29, -1, 0, 3.41, 8.59 }, { 1357.62, -13.4, -1, 0, 3.41, 8.59 }, { 1352.48, 86, 1, 0, 3.41, 8.59 }, { 1352.48, 161, 1, 0, 3.41, 8.59 }, { 1367.48, 31, 1, 0, 3.41, 8.59 }, { 1372.62, 105.3, -1, 0, 3.41, 8.59 }, { 1382.48, 36, 1, 0, 3.41, 8.59 }, { 1382.48, 111, 1, 0, 3.41, 8.59 }, { 1303, 188, 1, 0, 3.41, 11.4 }, { 1325, 188, 1, 0, 3.41, 11.4 }, { 138.78, 1426, 1, 0, 6, 11.19 }, { 156.78, 1394, 1, 0, 6, 11.19 }, { 165.78, 1394, 1, 0, 6, 11.19 }, { 174.78, 1394, 1, 0, 6, 11.19 }, { 246.7, 1420, -1, 0, 6, 8.6 }, { 1202.7, -382, -1, 0, 23.97, 26.57 }, { 290.7, -978, -1, 0, 104.25, 106.85 }
        };
    }
}
