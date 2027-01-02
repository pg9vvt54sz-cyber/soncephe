using System;
using System.Collections.Generic;
using SonCephe.Map;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Haritanın çarpışması: sunucunun kullandığı kutu, döşeme, arazi ve siper verisinin aynısı (harita.js, buyukharita.js) ile aynı sorgular. Motor bağımsızdır; koordinatlar WEB düzenindedir.
    /// Unity tarafı HaritaDunyasi üzerinden Vector3 ile sorar. Kapı ve yerleştirilen siper gibi değişen kutular EkleKutu ile katılır.
    /// </summary>
    public sealed class HaritaCarpisma
    {
        const int Ho = 8;            // ızgara hücresi (m)
        public const int YokKutu = -1, YerKutu = -2;

        public readonly string Ad; public readonly bool Buyuk;
        public readonly double X, Z;
        public readonly AraziVeri Arazi;
        public readonly string[] MalzemeAdlari;
        /// <summary>Kutular: x0, x1, z0, z1, y0, h (6'lı).</summary>
        public readonly float[] B; public readonly byte[] Mat, Ray; public readonly int Sayi;
        /// <summary>Döşeme ve rampalar: x0, x1, z0, z1, y0, y1 (6'lı); Eksen & 3: 0 düz, 1 x, 2 z rampası; & 4: merdiven (yanından düşülmez), & 8: yanında döşeme varsa oradan çıkılır. Bas: görünen basamak sayısı (0: düz rampa), yoksa null.</summary>
        public readonly double[] Kat; public readonly byte[] Eksen, Bas;
        readonly byte[] _yok;
        /// <summary>Kutu başına: altı tanımsız (web y0 yok); hiç yoksa null. Ek kutuları da kapsar.</summary>
        internal byte[] Yok => _yok;
        readonly int _gw, _gh; readonly double _ox, _oz;
        readonly int[] _kb, _kl, _fb, _fl;
        readonly uint[] _damga; uint _dn;

        /// <summary>Çalışırken eklenen kutu (kapı, yerleştirilen siper, araç enkazı).</summary>
        public sealed class EkKutu { public double X0, X1, Z0, Z1, Y0, H; public byte Mat; public bool Acik = true, YalnizMermi; public object Sahip; internal uint damga; }
        readonly Dictionary<int, List<EkKutu>> _ek = new Dictionary<int, List<EkKutu>>();

        /// <summary>Son ışının uzaklığı ve değdiği kutu (YerKutu: arazi/zemin); SonEk: değen eklenmiş kutu.</summary>
        public double SonIsinT { get; private set; } public int SonIsinKutu { get; private set; } = YokKutu; public EkKutu SonEk { get; private set; }

        public HaritaCarpisma(HaritaPaketi p)
        {
            Ad = p.Yazi("ad"); Buyuk = p.Yazi("tur") == "buyuk"; X = p.S("X"); Z = p.S("Z");
            var m = p.L("mat"); MalzemeAdlari = new string[m.Count]; for (int i = 0; i < m.Count; i++) MalzemeAdlari[i] = SCJson.S(m[i]);
            B = p.F4("kutu"); Mat = p.U1("mat"); Ray = p.U1("ray"); _yok = p.Var("yok") ? p.U1("yok") : null; _asil = Mat.Length; if (!Web && p.Var("ekKutu")) EkKutular(p.F4("ekKutu"), ref B, ref Mat, ref Ray, ref _yok, MalzemeAdlari); Sayi = Mat.Length;
            Kat = p.F8("kat"); Eksen = p.U1("eksen"); Bas = p.Var("bas") ? p.U1("bas") : null;
            if (Buyuk) Arazi = new AraziVeri(p);
            _ox = X + 40; _oz = Z + 40; _gw = (int)Math.Ceiling((2 * X + 80) / Ho); _gh = (int)Math.Ceiling((2 * Z + 80) / Ho);
            Izgara(Sayi, false, out _kb, out _kl); Izgara(Eksen.Length, true, out _fb, out _fl);
            _damga = new uint[Sayi];
        }

        readonly int _asil;
        /// <summary>Yalnız web ile karşılaştırma sınamalarında true: ek kutular okunmaz.</summary>
        public static bool Web;
        // Web'de görünen ama içinden geçilen kütleler (moloz yığını, uçurum, enkaz kenarı): Tools/Aktarim/harita_onar.py. Betondur, bastığı ve tırmandığı yer sayılır.
        static void EkKutular(float[] e, ref float[] B, ref byte[] Mat, ref byte[] Ray, ref byte[] yok, string[] adlar)
        {
            int n = Mat.Length, m = e.Length / 6; var b = new float[(n + m) * 6]; Array.Copy(B, b, n * 6); Array.Copy(e, 0, b, n * 6, m * 6); var t = new byte[n + m]; Array.Copy(Mat, t, n); var r = new byte[n + m]; Array.Copy(Ray, r, n); byte bt = (byte)Math.Max(0, Array.IndexOf(adlar, "beton")); for (int i = n; i < n + m; i++) t[i] = bt;
            if (yok != null) Array.Resize(ref yok, n + m); B = b; Mat = t; Ray = r;
        }

        int Hx(double x) => (int)WebSayi.Kis(Math.Floor((x + _ox) / Ho), -2, _gw + 1);
        int Hz(double z) => (int)WebSayi.Kis(Math.Floor((z + _oz) / Ho), -2, _gh + 1);
        static int Sin(int v, int a, int b) => v < a ? a : v > b ? b : v;

        void Izgara(int n, bool kat, out int[] bas, out int[] lis)
        {
            bas = new int[_gw * _gh + 1]; lis = null; int[] yer = null;
            for (int gec = 0; gec < 2; gec++)
            {
                for (int i = 0; i < n; i++)
                {
                    int j = i * 6; double a = kat ? Kat[j] : B[j], b = kat ? Kat[j + 1] : B[j + 1], c = kat ? Kat[j + 2] : B[j + 2], d = kat ? Kat[j + 3] : B[j + 3];
                    int z1 = Sin(Hz(d), 0, _gh - 1), x0 = Sin(Hx(a), 0, _gw - 1), x1 = Sin(Hx(b), 0, _gw - 1);
                    for (int z = Sin(Hz(c), 0, _gh - 1); z <= z1; z++) for (int x = x0; x <= x1; x++) if (gec == 0) bas[z * _gw + x + 1]++; else lis[yer[z * _gw + x]++] = i;
                }
                if (gec > 0) return;
                for (int i = 1; i < bas.Length; i++) bas[i] += bas[i - 1];
                lis = new int[bas[bas.Length - 1]]; yer = (int[])bas.Clone();
            }
        }

        // ------------------------------------------------------------ değişen kutular
        public void EkleKutu(EkKutu k) { for (int z = Hz(k.Z0); z <= Hz(k.Z1); z++) for (int x = Hx(k.X0); x <= Hx(k.X1); x++) { int h = z * 4096 + x; if (!_ek.TryGetValue(h, out var l)) _ek[h] = l = new List<EkKutu>(); l.Add(k); } }
        public void CikarKutu(EkKutu k) { for (int z = Hz(k.Z0); z <= Hz(k.Z1); z++) for (int x = Hx(k.X0); x <= Hx(k.X1); x++) if (_ek.TryGetValue(z * 4096 + x, out var l)) l.Remove(k); }
        /// <summary>Dikdörtgene değen eklenmiş kutular (Unity fiziği için).</summary>
        public void EkleriAl(double x0, double z0, double x1, double z1, List<EkKutu> hedef) { if (_ek.Count == 0) return; for (int z = Hz(z0); z <= Hz(z1); z++) for (int x = Hx(x0); x <= Hx(x1); x++) { var l = Ek(x, z); if (l != null) foreach (var k in l) if (!hedef.Contains(k)) hedef.Add(k); } }
        List<EkKutu> Ek(int x, int z) => _ek.Count > 0 && _ek.TryGetValue(z * 4096 + x, out var l) ? l : null;

        // ------------------------------------------------------------ zemin
        /// <summary>Ayağı y'de olanın bastığı en yüksek yüzey (0,45 m'ye kadar basamak çıkılır).</summary>
        public double Zemin(double x, double z, double y)
        {
            if (double.IsNaN(x + z) || double.IsInfinity(x + z)) return 0;
            double g = Buyuk ? Arazi.YerY(x, z, y) : 0; int a = Hx(x), b = Hz(z);
            if (a < 0 || b < 0 || a >= _gw || b >= _gh) return g;
            int h = b * _gw + a;
            for (int q = _fb[h]; q < _fb[h + 1]; q++)
            {
                int i = _fl[q], j = i * 6; double x0 = Kat[j], x1 = Kat[j + 1], z0 = Kat[j + 2], z1 = Kat[j + 3];
                if (x < x0 || x > x1 || z < z0 || z > z1) continue;
                int e = Eksen[i] & 3; double t = e == 0 ? Kat[j + 4] : Kat[j + 4] + (Kat[j + 5] - Kat[j + 4]) * WebSayi.Kis(e == 1 ? (x - x0) / (x1 - x0) : (z - z0) / (z1 - z0), 0, 1);
                if (t <= y + .45 && t > g) g = t;
            }
            return g;
        }

        /// <summary>Yukarıdan inenin bastığı yer (kutu üstleri hariç).</summary>
        public double Yer(double x, double z) { double t = Buyuk ? Arazi.Yer(x, z) : 0; return Buyuk ? Zemin(x, z, t) : 0; }

        /// <summary>Üstüne basılan kutunun tepesi; yoksa -∞ (boxTopAt: kutu üstünde durma payı 0,3 m).</summary>
        public double KutuTepe(double x, double z, double y, double r = .3)
        {
            double en = double.NegativeInfinity;
            for (int b = Hz(z - r); b <= Hz(z + r); b++) for (int a = Hx(x - r); a <= Hx(x + r); a++)
            {
                if (a < 0 || b < 0 || a >= _gw || b >= _gh) continue; int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++) { int i = _kl[q], j = i * 6; if (Ray[i] == 1) continue; if (x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r && B[j + 5] <= y + .45 && B[j + 5] > en) en = B[j + 5]; }
                var L = Ek(a, b); if (L != null) for (int n = 0; n < L.Count; n++) { var k = L[n]; if (k.Acik && !k.YalnizMermi && x > k.X0 - r && x < k.X1 + r && z > k.Z0 - r && z < k.Z1 + r && k.H <= y + .45 && k.H > en) en = k.H; }
            }
            return en;
        }

        public bool Suda(double x, double z) => Buyuk && Arazi.Suda(x, z) && Arazi.KopruY(x, z) < -90;
        /// <summary>Su yüzeyi: büyük haritada deniz y = 0.</summary>
        public double SuYuksekligi(double x, double z) => Buyuk && Arazi.DenizVar && Arazi.Al(x, z) < 0 ? 0 : double.NegativeInfinity;
        /// <summary>Tünel tavanı ya da başın üstündeki ilk kutunun altı.</summary>
        public double Tavan(double x, double z, double y, double r = .25)
        {
            double en = Buyuk && Arazi.Siper != null ? Arazi.Siper.Tavan(x, z, y) : double.PositiveInfinity;
            for (int b = Hz(z - r); b <= Hz(z + r); b++) for (int a = Hx(x - r); a <= Hx(x + r); a++)
            {
                if (a < 0 || b < 0 || a >= _gw || b >= _gh) continue; int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++) { int i = _kl[q], j = i * 6; if (Ray[i] != 0) continue; if (x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r && B[j + 4] > y + .5 && B[j + 4] < en) en = B[j + 4]; }
            }
            return en;
        }

        // ------------------------------------------------------------ kutular
        /// <summary>(x, z)'de yürümeye engel kutu var mı (engel).</summary>
        public bool Engel(double x, double z, double r = .4, double y = 0) => EngelSor(x, z, r, y, Sayi);
        /// <summary>Ganimet yerleri sunucuyla aynı hesaptan çıkar: sonradan eklenen kutular (EkKutular) sayılmaz.</summary>
        public bool AsilEngel(double x, double z, double r, double y) => EngelSor(x, z, r, y, _asil);
        bool EngelSor(double x, double z, double r, double y, int son)
        {
            for (int b = Hz(z - r); b <= Hz(z + r); b++) for (int a = Hx(x - r); a <= Hx(x + r); a++)
            {
                if (a < 0 || b < 0 || a >= _gw || b >= _gh) continue; int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++)
                {
                    int i = _kl[q], j = i * 6; if (i >= son || (Buyuk ? Ray[i] == 1 : Ray[i] != 0)) continue;
                    if (!(B[j + 5] > y + .12) || (_yok == null || _yok[i] == 0) && B[j + 4] > y + .7) continue;
                    if (x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r) return true;
                }
                var L = Ek(a, b); if (L != null) for (int n = 0; n < L.Count; n++) { var k = L[n]; if (k.Acik && !k.YalnizMermi && k.H > y + .12 && k.Y0 <= y + .7 && x > k.X0 - r && x < k.X1 + r && z > k.Z0 - r && z < k.Z1 + r) return true; }
            }
            return false;
        }

        /// <summary>Gövde (yarıçap r, ayak y, boy) orada durabilir mi: kutuya değmiyorsa.</summary>
        public bool Bos(double x, double y, double z, double r, double boy)
        {
            for (int b = Hz(z - r); b <= Hz(z + r); b++) for (int a = Hx(x - r); a <= Hx(x + r); a++)
            {
                if (a < 0 || b < 0 || a >= _gw || b >= _gh) continue; int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++) { int i = _kl[q], j = i * 6; if (Ray[i] == 1) continue; if (B[j + 5] > y + .3 && B[j + 4] < y + boy && Degiyor(x, z, r, B[j], B[j + 1], B[j + 2], B[j + 3])) return false; }
                var L = Ek(a, b); if (L != null) for (int n = 0; n < L.Count; n++) { var k = L[n]; if (k.Acik && !k.YalnizMermi && k.H > y + .3 && k.Y0 < y + boy && Degiyor(x, z, r, k.X0, k.X1, k.Z0, k.Z1)) return false; }
            }
            return true;
        }
        static bool Degiyor(double x, double z, double r, double x0, double x1, double z0, double z1) { double dx = x - WebSayi.Kis(x, x0, x1), dz = z - WebSayi.Kis(z, z0, z1); return dx * dx + dz * dz < r * r; }

        static void Itis(ref double x, ref double z, double r, double x0, double x1, double z0, double z1)
        {
            double cx = WebSayi.Kis(x, x0, x1), cz = WebSayi.Kis(z, z0, z1), dx = x - cx, dz = z - cz, d2 = dx * dx + dz * dz; if (d2 >= r * r) return;
            if (d2 > 1e-6) { double d = Math.Sqrt(d2); x = cx + dx / d * r; z = cz + dz / d * r; return; }
            double l = x - x0, o = x1 - x, t = z - z0, u = z1 - z, m = Math.Min(Math.Min(l, o), Math.Min(t, u));
            if (m == l) x = x0 - r; else if (m == o) x = x1 + r; else if (m == t) z = z0 - r; else z = z1 + r;
        }

        /// <summary>Dairesel itme (it / collide). boy: duruşa göre gövde yüksekliği; citten: bot gibi çitin içinden geçer (sunucu davranışı). arac: 0 yaya, 1 araç (siperin üstünden geçer), 2 ağır araç (dikenli teli de ezer).</summary>
        public void It(ref double x, ref double z, double r, double y, double boy = 1.6, bool citten = false, int arac = 0)
        {
            double ix = x, iz = z;   // büyük haritada hücreler ilk konumdan, küçükte itilen konumdan seçilir (buyukharita.js yakinda / harita.js it)
            for (int b = Hz(z - r); b <= Hz((Buyuk ? iz : z) + r); b++) for (int a = Hx((Buyuk ? ix : x) - r); a <= Hx((Buyuk ? ix : x) + r); a++)
            {
                if (a < 0 || b < 0 || a >= _gw || b >= _gh) continue; int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++)
                {
                    int i = _kl[q], j = i * 6; if (Ray[i] == 1 || Ray[i] == 2 && citten || y > B[j + 5] - .3 || (_yok == null || _yok[i] == 0) && y + boy < B[j + 4]) continue;
                    Itis(ref x, ref z, r, B[j], B[j + 1], B[j + 2], B[j + 3]);
                }
                var L = Ek(a, b); if (L != null) for (int n = 0; n < L.Count; n++) { var k = L[n]; if (k.Acik && !k.YalnizMermi && y <= k.H - .3 && y + boy >= k.Y0) Itis(ref x, ref z, r, k.X0, k.X1, k.Z0, k.Z1); }
            }
            if (Buyuk && Arazi.Siper != null) { if (arac > 0) Arazi.Siper.ItArac(ref x, ref z, r, y); else Arazi.Siper.It(ref x, ref z, r, y); Arazi.Siper.EngelIt(ref x, ref z, r, y, arac == 2); }
            x = WebSayi.Kis(x, -X + 1, X - 1); z = WebSayi.Kis(z, -Z + 1, Z - 1);
        }

        static bool Dilim(double o, double d, double lo, double hi, ref double t0, ref double t1)
        {
            if (Math.Abs(d) < 1e-8) return !(o < lo || o > hi);
            double a = (lo - o) / d, c = (hi - o) / d; if (a > c) { double w = a; a = c; c = w; }
            if (a > t0) t0 = a; if (c < t1) t1 = c; return t0 <= t1;
        }

        /// <summary>İlk engelin uzaklığı (kutular, sonra arazi). Yön birim uzunlukta olmalı; engel yoksa enCok döner. Ayrıntı: SonIsinKutu, SonEk.</summary>
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double enCok)
        {
            double en = enCok; int kim = YokKutu; EkKutu ek = null; if (_dn == uint.MaxValue) { Array.Clear(_damga, 0, _damga.Length); _dn = 0; } uint st = ++_dn;
            int gx = Hx(ox), gz = Hz(oz), sx = dx > 0 ? 1 : -1, sz = dz > 0 ? 1 : -1; double ax = Math.Abs(dx), az = Math.Abs(dz), tdx = ax > 1e-9 ? Ho / ax : double.PositiveInfinity, tdz = az > 1e-9 ? Ho / az : double.PositiveInfinity;
            double tmx = ax > 1e-9 ? (sx > 0 ? (gx + 1) * Ho - (ox + _ox) : ox + _ox - gx * Ho) / ax : double.PositiveInfinity, tmz = az > 1e-9 ? (sz > 0 ? (gz + 1) * Ho - (oz + _oz) : oz + _oz - gz * Ho) / az : double.PositiveInfinity, tc = 0;
            while (tc <= en)
            {
                if (gx < 0 || gz < 0 || gx >= _gw || gz >= _gh) break; int h = gz * _gw + gx;
                for (int q = _kb[h]; q < _kb[h + 1]; q++)
                {
                    int i = _kl[q]; if (_damga[i] == st) continue; _damga[i] = st; if (Ray[i] == 2) continue; int j = i * 6; double t0 = 0, t1 = en;
                    if (Dilim(ox, dx, B[j], B[j + 1], ref t0, ref t1) && Dilim(oz, dz, B[j + 2], B[j + 3], ref t0, ref t1) && Dilim(oy, dy, B[j + 4], B[j + 5], ref t0, ref t1) && t0 < en) { en = t0; kim = i; ek = null; }
                }
                var L = Ek(gx, gz); if (L != null) for (int n = 0; n < L.Count; n++) { var k = L[n]; if (!k.Acik || k.damga == st) continue; k.damga = st; double t0 = 0, t1 = en; if (Dilim(ox, dx, k.X0, k.X1, ref t0, ref t1) && Dilim(oz, dz, k.Z0, k.Z1, ref t0, ref t1) && Dilim(oy, dy, k.Y0, k.H, ref t0, ref t1) && t0 < en) { en = t0; ek = k; kim = YokKutu; } }
                if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; }
            }
            if (Buyuk) { if (Math.Abs(ox) < X && Math.Abs(oz) < Z) { double t = Arazi.Isin(ox, oy, oz, dx, dy, dz, en); if (t < en) { en = t; kim = YerKutu; ek = null; } } }
            else if (dy < 0) { double t = -oy / dy; if (t < en) { en = t; kim = YerKutu; ek = null; } }
            SonIsinT = en; SonIsinKutu = kim; SonEk = ek; return en;
        }

        /// <summary>İki nokta arasında engel yok mu (gorur).</summary>
        public bool Gorur(double ax, double ay, double az, double bx, double by, double bz, double pay = .3)
        {
            double dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.Sqrt(dx * dx + dy * dy + dz * dz);
            return L < .01 || Isin(ax, ay, az, dx / L, dy / L, dz / L, L) >= L - pay;
        }

        /// <summary>Kareye değen kutu numaraları (Unity fizik havuzu için).</summary>
        public void KutulariAl(double x0, double z0, double x1, double z1, HashSet<int> hedef)
        {
            for (int b = Sin(Hz(z0), 0, _gh - 1); b <= Sin(Hz(z1), 0, _gh - 1); b++) for (int a = Sin(Hx(x0), 0, _gw - 1); a <= Sin(Hx(x1), 0, _gw - 1); a++)
            {
                int h = b * _gw + a;
                for (int q = _kb[h]; q < _kb[h + 1]; q++) { int i = _kl[q], j = i * 6; if (B[j + 1] >= x0 && B[j] <= x1 && B[j + 3] >= z0 && B[j + 2] <= z1) hedef.Add(i); }
            }
        }
        public void KatlariAl(double x0, double z0, double x1, double z1, HashSet<int> hedef)
        {
            for (int b = Sin(Hz(z0), 0, _gh - 1); b <= Sin(Hz(z1), 0, _gh - 1); b++) for (int a = Sin(Hx(x0), 0, _gw - 1); a <= Sin(Hx(x1), 0, _gw - 1); a++)
            {
                int h = b * _gw + a;
                for (int q = _fb[h]; q < _fb[h + 1]; q++) { int i = _fl[q], j = i * 6; if (Kat[j + 1] >= x0 && Kat[j] <= x1 && Kat[j + 3] >= z0 && Kat[j + 2] <= z1) hedef.Add(i); }
            }
        }
    }
}
