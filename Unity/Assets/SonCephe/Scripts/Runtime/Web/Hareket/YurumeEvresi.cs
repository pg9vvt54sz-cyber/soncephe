using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Bir hız halkası: sekiz yöndeki klibin gerçek hızı ve süresi (0: ileri, sonra sağa 45° adımla).</summary>
    public sealed class Halka
    {
        public readonly string ad; public readonly double[] hiz, sure;
        public Halka(string ad, double[] hiz, double[] sure) { this.ad = ad; this.hiz = hiz; this.sure = sure; }
        public bool Al(double yon, out double h, out double yol)
        {
            double a = yon / (HM.PI / 4); a -= Math.Floor(a / 8) * 8; int i = (int)a % 8, j = (i + 1) % 8; double f = a - Math.Floor(a);
            if (double.IsNaN(hiz[i])) { i = j; } if (double.IsNaN(hiz[j])) j = i; if (double.IsNaN(hiz[i])) { h = yol = 0; return false; }
            h = hiz[i] + (hiz[j] - hiz[i]) * f; double a0 = hiz[i] * sure[i], a1 = hiz[j] * sure[j]; yol = a0 + (a1 - a0) * f; return true;
        }
    }

    /// <summary>
    /// Adım evresi (0–1): gövdenin gerçek yolu / klibin çevrim yolu kadar ilerler; bu yüzden ayak kaymaz ve bacaklar, silah kolları, sesler aynı evrede kalır.
    /// Animator'daki bütün gidiş ağaçları zamanını bu evreden alır (hareket zamanı). Evre 0 her klipte aynı ayağın basışıdır.
    /// </summary>
    public sealed class YurumeEvresi
    {
        const double BekleSure = 3.8;
        public double evre;
        /// <summary>Çevrimin yolu (m). Halkalar arasında hıza göre karışır; en yavaş halkanın altında adım kısalır, sıklık sabit kalır.</summary>
        static double Siklik(Halka[] L, double v, double yon)
        {
            double h0 = 0, y0 = 0; bool ilk = true;
            for (int i = 0; i < L.Length; i++)
            {
                if (!L[i].Al(yon, out double h, out double y)) continue;
                if (v <= h || i == L.Length - 1)
                {
                    if (ilk) { double s = h / y, k = HM.Yum(0, .3 * h, v); return v > h ? v / y : 1 / BekleSure + (s - 1 / BekleSure) * k; }
                    double f = h - h0 > 1e-6 ? HM.Kis((v - h0) / (h - h0), 0, 1) : 1; return v / (y0 + (y - y0) * f);
                }
                h0 = h; y0 = y; ilk = false;
            }
            return y0 > 0 ? v / y0 : 1 / BekleSure;
        }

        /// <summary>v: hız (m/sn), yon: gövdeye göre gidiş (rad, sağa +), com: çömelik payı, yat: yerde mi. Dönen: bu karede basan ayak (0 yok, 1 sol, 2 sağ).</summary>
        public int Kare(double dt, double v, double yon, double com, bool yat, bool havada)
        {
            double a = yat ? Siklik(HareketVeri.Sur, v, yon) : com <= 0 ? Siklik(HareketVeri.Dik, v, yon) : com >= 1 ? Siklik(HareketVeri.Com, v, yon) : Siklik(HareketVeri.Dik, v, yon) * (1 - com) + Siklik(HareketVeri.Com, v, yon) * com;
            double e0 = evre; evre += a * dt * (havada ? .12 : 1); evre -= Math.Floor(evre); if (v < .25 || havada) return 0;
            const double sol = .094, sag = .5; return Gecti(e0, evre, sol) ? 1 : Gecti(e0, evre, sag) ? 2 : 0;
        }
        static bool Gecti(double a, double b, double e) => a <= b ? a < e && b >= e : a < e || b >= e;
    }

    /// <summary>
    /// Yerinde dönüş (web/aliAnim.js): gövde bakışla birlikte döner, bacaklar yerinde kalır; açı büyüyünce ya da dönüş durunca ayak değiştirerek yetişir.
    /// </summary>
    public sealed class DonusTakibi
    {
        static readonly double[] Aci = { 45, 90, 135, 180 }, Sure = { .36, .52, .66, .78 };
        static readonly double[][] DikS = { HareketVeri.DonS45, HareketVeri.DonS90, HareketVeri.DonS135, HareketVeri.DonS180 }, DikL = { HareketVeri.DonL45, HareketVeri.DonL90, HareketVeri.DonL135, HareketVeri.DonL180 };
        static readonly double[][] ComS = { HareketVeri.ComDonS45, HareketVeri.ComDonS90, HareketVeri.ComDonS135 }, ComL = { HareketVeri.ComDonL45, HareketVeri.ComDonL90, HareketVeri.ComDonL135 };
        /// <summary>bir: bacakların gövdeye göre geride kaldığı açı (rad, web işareti); gövdenin altı −bir kadar döner.</summary>
        public double bir; double psi0 = double.NaN, sakin = 9, T; double[] k; double u, p; int i; double yo; bool com;
        public bool Var => k != null; public double Evre => k == null ? 1 : u / (k.Length - 1); public double Agirlik { get; private set; }
        public int Sinif => i; public bool Sola => yo > 0; public bool Com => com; public double Bacak => -HM.Kis(bir, -1.35, 1.35);
        /// <summary>Oynayan kaydın sırası değişti mi (Animator geçişi için).</summary>
        public int sayac;

        public void Sifirla(double psi) { psi0 = psi; bir = 0; k = null; Agirlik = 0; }
        static int SinifBul(double a) => a < 68 ? 0 : a < 113 ? 1 : a < 158 ? 2 : 3;
        static double Yol(double[] k, double u) { int j = Math.Min(k.Length - 2, (int)Math.Floor(u)); return HM.Kis(k[j] + (k[j + 1] - k[j]) * (u - j), 0, 1); }
        static double Bul(double[] k, double y) { int j = 0; while (j < k.Length - 2 && k[j + 1] < y) j++; double a = k[j], b = k[j + 1]; return j + (Math.Abs(b - a) > 1e-6 ? HM.Kis((y - a) / (b - a), 0, 1) : 1); }
        void Kur(int s, double m, double yon, bool c) { com = c; i = s; yo = yon; var L = c ? yon > 0 ? ComL : ComS : yon > 0 ? DikL : DikS; k = L[c ? Math.Min(s, 2) : s]; T = Sure[s] * (m < .4 ? .85 : 1); u = p = 0; sayac++; }

        public void Kare(double dt, double psi, bool duruyor, bool comelik)
        {
            if (double.IsNaN(psi0)) psi0 = psi; double d = HM.Sar(psi - psi0); psi0 = psi;
            if (!duruyor) { k = null; bir *= Math.Exp(-dt / .05); }
            else
            {
                bir += d; sakin = Math.Abs(d) / dt > .25 ? 0 : sakin + dt; double m = Math.Abs(bir), der = (m + Math.Min(1.6, Math.Abs(d) / dt * .03)) * 57.3;
                if (k != null && com != comelik) k = null;
                if (k == null && (m > .55 || m > .1 && sakin > .22)) Kur(SinifBul(der), m, HM.Isaret(bir), comelik);
                if (k != null)
                {
                    double top = m * 57.3 + Aci[i] * p; int y = bir * yo > 0 ? SinifBul(top) : 0;
                    if (y > i) { double g = Aci[i] * p; Kur(y, m, yo, comelik); u = Bul(k, g / Aci[y]); p = g / Aci[y]; }
                    u = Math.Min(k.Length - 1, u + dt * (k.Length - 1) / T); double q = Yol(k, u), pay = p < .999 ? (q - p) / (1 - p) : 1; p = Math.Max(p, q); bir -= bir * HM.Kis(pay, 0, 1); if (u >= k.Length - 1.01) k = null;
                }
                bir = HM.Kis(bir, -3.3, 3.3);
            }
            Agirlik += ((k != null ? 1 - HM.Yum(.8, 1, Evre) : 0) - Agirlik) * HM.Pay(dt, 25);
        }
    }

    public enum ZiplaHali { Yok, Cokus, Ucus, Inis }

    /// <summary>
    /// Zıplama, düşme ve iniş animasyonunun evresi (web/aliZip.js zipKare). Zamana değil gövdenin gerçek düşey hareketine bağlıdır: uçuşun evresi düşey hızdan, inişe hazırlık yere kalan süreden okunur.
    /// vy verilmezse (başka oyuncu) yükseklikten çıkarılır.
    /// </summary>
    public sealed class ZiplamaEvresi
    {
        const double Kalk = .2, YerSn = .35, G0 = 14;
        public ZiplaHali hal; public double p, kf, dus, vi; double p1, v0 = 5.2, ht, y0, tepe, iv, vyO, yO = double.NaN, vo, yz = double.NaN, bk, gw = 1; bool zip, yerdeO = true, ilkW;
        /// <summary>aile: koşuda tek ayakla kalkış; ad: Yuru, Kos, Depar; ayak: basan ayak S/L; w: durarak, ileri, yan, geri payları; yanS: yan zıplama sağa mı.</summary>
        public bool tekAyak, yanS = true; public string ad = "Yuru"; public char ayak = 'S'; public readonly double[] w = { 1, 0, 0, 0 };
        /// <summary>İniş: klip adı, süresi, zamanı, ağırlığı; giden: yürürken indi (adım çevrimi hemen sürer).</summary>
        public string inis = "In_Normal"; public double inisT, inisSure = 1, inisW; public bool giden; bool kac;
        /// <summary>İnişte adım evresi buraya alınır (NaN: dokunma).</summary>
        public double yeniEvre = double.NaN;

        public void Sifirla() { hal = ZiplaHali.Yok; yerdeO = true; vyO = vo = 0; yO = yz = double.NaN; bk = 0; }
        /// <summary>Çöküş kaydının evresi (0–1): düğmede yarıya, kalkışta sona.</summary>
        public double CokusEvre(double hazir) => hal == ZiplaHali.Cokus ? HM.Yum(.4, 1, hazir) * .5 : .5 + .5 * kf;
        public bool Yukseliyor => hal == ZiplaHali.Cokus || hal == ZiplaHali.Ucus && kf < 1;

        void Basla(double s, double ath, double evre) { tekAyak = s > 1 && ath < .7; ad = s < 2.7 ? "Yuru" : s < 6.2 ? "Kos" : "Depar"; ayak = evre > .42 && evre < .92 ? 'S' : 'L'; w[0] = 1; w[1] = w[2] = w[3] = 0; ilkW = true; dus = p = p1 = 0; }

        /// <summary>y: gövdenin yüksekliği, yerY: altındaki yüzey (bilinmiyorsa NaN), s: hız, yon: gövdeye göre gidiş (rad), evre: adım evresi, hedef: istenen hız (NaN: bilinmiyor), comel: çömeliyor.</summary>
        public void Kare(double dt, double y, double yerY, double s, double yon, double evre, bool yerde, double hazir, double vyG, double hedef, bool comel = false)
        {
            dt = HM.Kis(dt, 1e-4, .25); yeniEvre = double.NaN; bool uzak = double.IsNaN(vyG); double ath = Math.Abs(yon);
            if (uzak)
            {   // durum adı konumdan önce ulaşır: gövde yerden kesilene kadar çöker, yere değene kadar havada sayılır
                if (yerde && hal == 0 || double.IsNaN(yz)) yz = y; double yk = y - (double.IsNaN(yerY) ? yz : yerY);
                if (!yerde && hal != ZiplaHali.Ucus && hal != ZiplaHali.Inis && yk < .04 && (bk += dt) < .25) { yerde = true; hazir = Math.Min(1, bk / .1); }
                else if (yerde && hal == ZiplaHali.Ucus && yk > .06 && ht < (double.IsNaN(yerY) ? .8 : 6)) yerde = false; else if (yerde) bk = 0;
            }
            double vy = vyG; if (uzak) { double d = double.IsNaN(yO) ? 0 : y - yO; vo += ((Math.Abs(d) < 3 ? d / dt : 0) - vo) * (1 - Math.Exp(-dt / .03)); vy = vo; }
            double vOn = vyO, yOn = !double.IsNaN(yO) && Math.Abs(y - yO) < 1 ? yO : y; yO = y; vyO = vy;
            if (hal == ZiplaHali.Yok && yerde && !(hazir > 0)) return;
            if (hal != ZiplaHali.Cokus && yerde && hazir > 0) { Basla(s, ath, evre); hal = ZiplaHali.Cokus; }
            if (hal == ZiplaHali.Cokus && yerde && !(hazir > 0)) { hal = ZiplaHali.Yok; return; }
            if (hal != ZiplaHali.Ucus && !yerde)
            {
                bool z = uzak ? vy > -1 : vy > 1; if (hal != ZiplaHali.Cokus) Basla(s, ath, evre); hal = ZiplaHali.Ucus; zip = z; y0 = z ? yOn : y; v0 = uzak ? 5.2 : Math.Max(.6, Math.Sqrt(vy * vy + 2 * G0 * Math.Max(0, y - y0)));
                ht = 0; p = z ? 0 : .5; kf = z ? 0 : 1; tepe = y; iv = 0;
            }
            if (hal == ZiplaHali.Ucus && yerde)
            {   // değdi
                vi = Math.Max(Math.Max(iv, -vOn), Math.Sqrt(2 * G0 * Math.Max(0, tepe - y))); giden = double.IsNaN(hedef) ? s > 1 : hedef > .5; kac = false; inisT = 0;
                if (vi >= YuruyusHareketi.InisSert) inis = "In_Sert";
                else if (giden && s > 1 && ath < .9 && vi >= 2.2) { inis = s < 2.7 ? ayak == 'S' ? "In_Yuru_S" : "In_Yuru_L" : s < 6.2 ? ayak == 'S' ? "In_Kos_S" : "In_Kos_L" : ayak == 'S' ? "In_Depar_S" : "In_Depar_L"; yeniEvre = ayak == 'S' ? .03 : .53; }
                else { if (giden) yeniEvre = evre > .25 && evre < .75 ? .53 : .03; inis = vi < YuruyusHareketi.InisHafif ? "In_Hafif" : "In_Normal"; }
                inisSure = giden ? inis == "In_Sert" ? .7 : .34 : HareketVeri.Sure["zip|" + inis]; gw = 1; hal = ZiplaHali.Inis;
            }
            if (hal == ZiplaHali.Cokus || hal == ZiplaHali.Ucus)
            {
                if (!tekAyak)
                {   // iki ayakla: duruş, ileri, yan ve geri kayıtları gerçek gidiş yönüne göre karışır
                    double m = HM.Yum(.25, 1.3, s), ile = Math.Cos(yon), yan = Math.Abs(Math.Sin(yon)), tp = Math.Abs(ile) + yan, h = ilkW ? 1 : 1 - Math.Exp(-dt / .09); if (tp == 0) tp = 1;
                    w[0] += (1 - m - w[0]) * h; w[1] += (m * Math.Max(0, ile) / tp - w[1]) * h; w[2] += (m * yan / tp - w[2]) * h; w[3] += (m * Math.Max(0, -ile) / tp - w[3]) * h; if (yan > .1) yanS = yon > 0; ilkW = false;
                }
                if (hal == ZiplaHali.Cokus) return;
                ht += dt; if (uzak && ht < .3) { if (zip && ht > .09 && vy < .4 && y - y0 < .05) { zip = false; kf = 1; } else if (!zip && vy > 1.5) { zip = true; p = 0; } }
                iv = Math.Max(iv, -vy); tepe = Math.Max(tepe, y); if (kf < 1) { kf += HM.Kis((vy < 1 && (!uzak || ht > .12) ? 1 : HM.Kis((y - y0) / Kalk, 0, 1)) - kf, 0, dt / .06); p1 = .5 * (1 - HM.Kis(vy / v0, 0, 1)); }
                double tl = 9; if (!double.IsNaN(yerY)) tl = (vy + Math.Sqrt(vy * vy + 2 * G0 * Math.Max(0, y - yerY))) / G0; else if (vy < 0) tl = Math.Max(0, (vy + Math.Sqrt(Math.Max(0, vy * vy + 2 * G0 * (y - y0)))) / G0);
                if (vy > 0) p += HM.Kis(.5 * (1 - vy / v0 - p1 * 2) / Math.Max(.2, 1 - p1 * 2) - p, 0, dt * 6); else p += HM.Kis(1 - .5 * HM.Kis(tl / YerSn, 0, 1) - p, -dt * 1.2, dt * 5); p = HM.Kis(p, 0, 1);
                double q = HM.Yum(5.4, 8.2, -vy) * HM.Yum(.1, .34, tl); dus += (q - dus) * (1 - Math.Exp(-dt / .07));
            }
            else if (hal == ZiplaHali.Inis)
            {
                inisT += dt; double u = HM.Kis(inisT / inisSure, 0, 1); bool git = s > (hedef < .3 ? 2.6 : .6) || hedef > .3 || comel; // inerken çömelince iniş kaydı beklenmez
                if (!giden && git) { giden = true; kac = true; } if (kac) gw *= Math.Exp(-dt / .07);
                inisW = (1 - (giden && inis != "In_Sert" ? HM.Yum(.12, 1, u) : HM.Yum(.55, 1, u))) * gw; if (u >= 1 || inisW < .01) { inisW = 0; hal = ZiplaHali.Yok; kac = false; }
            }
        }
    }
}
