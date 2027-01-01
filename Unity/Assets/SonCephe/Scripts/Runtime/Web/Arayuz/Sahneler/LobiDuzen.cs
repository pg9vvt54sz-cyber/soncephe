using System;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Lobideki kamera ve kişilerin yeri (web/game.js DIZILIS, VLOBI, dizYer, lobbyCam; sayfalar.js BAKIS). Uzunluklar metre ve web ekseninde (x sağ, z kameraya doğru), ekran yerleri 0-1 (üstten). Motor kullanmaz.
    /// </summary>
    public sealed class LobiDuzen
    {
        /// <summary>Sahnenin ekrandaki yeri: cx yatay orta, ust/alt başın ve ayakların yüksekliği, z yakınlık, odak bakılan yer (boyun oranı).</summary>
        public struct Bakis
        {
            public double cx, ust, alt, z, odak;
            public Bakis(double cx, double ust, double alt, double z = 1, double odak = .5) { this.cx = cx; this.ust = ust; this.alt = alt; this.z = z; this.odak = odak; }
            /// <summary>Hedefe k payı kadar yaklaşır; kalan farkın toplamını döner.</summary>
            public double Yaklas(in Bakis h, double k) { double f = 0; f += Bir(ref cx, h.cx, k); f += Bir(ref ust, h.ust, k); f += Bir(ref alt, h.alt, k); f += Bir(ref z, h.z, k); f += Bir(ref odak, h.odak, k); return f; }
            static double Bir(ref double a, double h, double k) { double d = h - a; a += d * k; return Math.Abs(d); }
        }
        /// <summary>Kişinin yeri: dünya x ve z, yönü (radyan), arkada duruyor mu.</summary>
        public struct Yer { public double x, z, yon; public bool arka; }
        /// <summary>Kameranın yeri; bakış hep -z yönündedir, dikey görüş 30°.</summary>
        public struct Kamera { public double x, y, z; }

        static readonly double[][][] Dizilis = { new[] { new[] { 0d, 1 } }, new[] { new[] { -.17, 1 }, new[] { .17, 1.29 } }, new[] { new[] { -.26, 1 }, new[] { 0d, 1.6 }, new[] { .26, 1.29 } }, new[] { new[] { -.37, 1 }, new[] { -.12, 1.6 }, new[] { .125, 1.29 }, new[] { .365, 1.6 } } };
        public const double Gorus = 30; static readonly double T = Math.Tan(Math.PI / 12);

        /// <summary>Ekranın web pikseli cinsinden boyu ve sahnedeki kişi sayısı (kendin dahil), karakterin boyu.</summary>
        public double W = 844, H = 390, Boy = 1.8; public int Kisi = 1; /// <summary>Kendi başımın üstünde ünvan kartı var: tek kişiyken biraz geride durulur.</summary>
        public bool Unvan;
        /// <summary>Kişilere ayrılan yer: soldaki kartların sağı ile harita kartının solu (0-1) ve tek kişinin yatay yeri, başı ve ayağı. Ekran ölçüsünden (LobiOlcu) gelir.</summary>
        public double SolPay = .279, SagPay = .75; double _tekX = .382, _tekUst = .123, _tekUnvan = .2, _sX = .255, _sUst = .121, _sAlt = .884;
        /// <summary>Ekran ölçüsü değişti.</summary>
        public void Ekran(in LobiOlcu o) { W = o.En; H = o.Boy; SolPay = o.RpSag / o.En; SagPay = o.KartSol / o.En; _tekX = (o.Sol + 679 * o.K) / o.En; _tekUnvan = (o.UnvanBas + .035 * o.Boy) / o.Boy; _tekUst = TekAlt - Math.Min(.767, 786 * o.K / o.Boy); _sX = o.SayfaX / o.En; _sUst = o.SayfaBas / o.Boy; _sAlt = o.SayfaAyak / o.Boy; }
        const double TekAlt = .89;

        int N => Math.Max(1, Math.Min(4, Kisi));
        // kişiler ayrılan yerin ortasına dizilir; dar ekranda sıra sıkışır, kimse harita kartının altında kalmaz
        double DizX(int i) { int n = N; if (n == 1) return _tekX; double k = Math.Max(.6, Math.Min(Math.Min(1.08, W / H / 2), ((SagPay - SolPay) / 2 - .064) * W / H / .37)); return (SolPay + SagPay) / 2 + Dizilis[n - 1][i][0] * k * H / W; }
        double Ust => H < 340 ? .215 : H < 400 ? .2 : .185;
        double Alt => H < 340 ? .775 : H < 400 ? .795 : .805;

        /// <summary>Lobinin kendi görünümü: tek kişi ortada ve büyük, 2-4 kişide herkes geride.</summary>
        public Bakis Lobi => N == 1 ? new Bakis(_tekX, Unvan ? Math.Max(_tekUst, _tekUnvan) : _tekUst, TekAlt) : new Bakis(DizX(0), Ust, Alt);

        /// <summary>i. kişinin (0: kendin) yeri.</summary>
        public Yer Diz(int i)
        {
            int n = N, k = Math.Min(i, n - 1); double D = Boy / (2 * T * (Alt - Ust)), en = 2 * T * W / H, r = Dizilis[n - 1][k][1], kx = -(DizX(0) - .5) * en * D, x = kx + (DizX(k) - .5) * en * D * r, z = D * (1 - r);
            return new Yer { x = x, z = z, yon = Math.Atan2(kx - x, D - z) * .55, arka = r > 1.45 };
        }

        public Kamera KameraYeri(in Bakis v)
        {
            double oran = (v.alt - v.ust) * v.z, D = Boy / (2 * T * oran), yf = v.odak * Boy, q = Math.Max(0, Math.Min(1, v.z - 1)), pf = (v.alt - (v.alt - v.ust) * v.odak) * (1 - q) + .5 * q;
            return new Kamera { x = -(v.cx - .5) * 2 * D * T * (W / H), y = yf - (.5 - pf) * 2 * D * T, z = D };
        }
        /// <summary>Dünya noktasının ekrandaki yeri (web pikseli).</summary>
        public void Yansit(in Kamera k, double x, double y, double z, out float ex, out float ey) { double d = k.z - z; ex = (float)(((x - k.x) / (d * T * (W / H)) + 1) / 2 * W); ey = (float)((1 - (y - k.y) / (d * T)) / 2 * H); }

        /// <summary>Ekrandaki bir noktanın (ufkun altında) yerdeki karşılığı ve orada bir metrenin ekrandaki boyu (px).</summary>
        public void Zemin(in Kamera k, double ex, double ey, out double x, out double z, out double metre) { double d = k.y / (T * Math.Max(.02, 2 * ey / H - 1)); x = k.x + (2 * ex / W - 1) * d * T * (W / H); z = k.z - d; metre = H / (2 * T * d); }

        /// <summary>
        /// Sayfanın görünümü ve karakterin yönü (radyan). bolum: "inv:kategori", "char"; sirt: arkasını döner. Küçük eşya kategorilerinde kamera o bölgeye yaklaşır.
        /// </summary>
        public Bakis Sayfa(string bolum, bool sirt, out double yon)
        {
            yon = 0; if (bolum == null || !bolum.StartsWith("inv:", StringComparison.Ordinal)) return new Bakis(_sX, _sUst, _sAlt);
            string kat = bolum.Substring(4); yon = kat == "canta" ? Math.PI * .86 : kat == "parasut" ? Math.PI * .8 : kat == "aksesuar" ? -1.1 : kat == "bicak" ? .42 : 0; if (sirt) yon = Math.PI * .86; return kat == "eldd" ? new Bakis(_sX, _sUst, _sAlt, 2.3, .68) : new Bakis(_sX, _sUst, _sAlt);
        }
    }
}
