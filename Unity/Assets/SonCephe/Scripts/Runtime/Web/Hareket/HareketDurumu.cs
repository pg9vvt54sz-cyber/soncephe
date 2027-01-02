using System;

namespace SonCephe.Web.Hareket
{
    public enum GovdeHali { Yer, Yat, Tirman, Merdiven, Yuzme, Dusus, Parasut, Olu, Arac }
    public enum ElHali { Bos, Silah, Bicak, Bomba }

    /// <summary>
    /// Bir karakterin o karedeki hareketinin tamamı. Yerel oyuncu, uzak oyuncu ve bot AYNI yapıyı doldurur; HareketAnimator ve HareketIK yalnız bunu okur.
    /// Açılar web işaretiyle radyandır (yön: +sola, eğim: +yukarı); hızlar gövdeye göredir (sağ +, ileri +, m/sn).
    /// </summary>
    public struct HareketDurumu
    {
        public GovdeHali hal; public ElHali el; public SilahSinifi sinif;
        /// <summary>Kökün yönü (web açısı) ve bakış.</summary>
        public double kok, yaw, pitch;
        public double sag, ileri, hiz, dikeyHiz, hedefHiz;
        public bool yerde, yarali, ben;
        /// <summary>Çömelik payı, yerdelik ve yatma kaydı.</summary>
        public double com, yerdelik; public YatHali yat; public YatKaydi yatKayit; public double yatEvre;
        /// <summary>Basamak yumuşatması (m) ve zıplama çöküşü 0–1.</summary>
        public double basamak, hazir;
        /// <summary>Tırmanma: klip adı ve evresi 0–1 · merdiven: basamak çevriminin evresi.</summary>
        public string tirKayit; public double tirEvre, merEvre;
        /// <summary>Tırmanılan kenar (web ekseni): ön yüzde bir nokta, içeri yön, üst yükseklik, duvarın kalınlığı ve ellerin kenarda oluşu 0–1.</summary>
        public double kenX, kenZ, kenNx, kenNz, kenY, kenW, kenSol, kenSag;
        /// <summary>Yüzme: gidiş hızı, dalış payı, dikey hız, kulaç evresi, eğim, yatış.</summary>
        public double yuzHiz, yuzDal, yuzDik, yuzEvre, yuzEg, yuzRo;
        /// <summary>Uçuş (HavaDurusu): dalış, ileri süzülme, fren, yana yatış −1…1, paraşüt açılalı geçen süre.</summary>
        public double havaDal, havaIl, havaFr, havaYan, kanatSure;
        /// <summary>nisan: silah omuzda (nişan, ateş) · ads: dürbün/nişangâh açık · egil −1…1 · atis: bu karede ateş etti · geriCek: 0–1 dolum evresi, yoksa −1.</summary>
        public bool nisan, ads, atis; public double egil;

        /// <summary>Hız bileşenlerini dünya hızından (web) doldurur.</summary>
        public void HizYaz(double vx, double vz) { double si = Math.Sin(kok), co = Math.Cos(kok); hiz = HM.Boy(vx, vz); ileri = vx * si + vz * co; sag = -(vx * co - vz * si); }

        /// <summary>Yerel oyuncu (ya da motoru bu makinede koşan bot).</summary>
        public static HareketDurumu Yerel(OyuncuMantigi M)
        {
            var p = M.p; var Y = M.yuruyus; var d = new HareketDurumu { ben = true, kok = p.kok, yaw = p.yaw, pitch = p.pitch, yerde = p.yerde, yarali = p.yarali, dikeyHiz = p.vy, hedefHiz = Y.hedef, com = Y.durus.com, yerdelik = Y.durus.Yerdelik, yat = Y.durus.hal, yatKayit = Y.durus.kayit, yatEvre = Y.durus.KayitEvresi, egil = M.egilS };
            if (!p.yasiyor) { d.hal = GovdeHali.Olu; return d; }
            if (M.hal == HareketHali.Hava) { var h = M.havaDurus; d.hal = M.parasut ? GovdeHali.Parasut : GovdeHali.Dusus; d.hiz = p.hiz; d.havaDal = h.dal; d.havaIl = h.il; d.havaFr = h.fr; d.havaYan = h.yan; d.kanatSure = h.ac; return d; }
            if (M.hal == HareketHali.Merdiven && M.merdiven.Var) { d.hal = GovdeHali.Merdiven; double t = (p.pos.y - M.merdiven.m.y0) / (2 * M.merdiven.m.basamak); d.merEvre = t - Math.Floor(t); return d; }
            if (p.suda) { var y = M.yuzme.durum; d.hal = GovdeHali.Yuzme; d.HizYaz(M.yuzme.vx, M.yuzme.vz); d.yuzHiz = y.git * y.hz; d.yuzDal = y.dal; d.yuzDik = p.dalV; d.yuzEvre = y.f - Math.Floor(y.f); d.yuzEg = y.eg; d.yuzRo = y.ro; return d; }
            if (Y.tir != null) { d.hal = GovdeHali.Tirman; d.tirKayit = Y.tir.kayit; d.tirEvre = Y.tir.Evre(Y.tirT); d.kenX = Y.tir.x; d.kenZ = Y.tir.z; d.kenNx = Y.tir.nx; d.kenNz = Y.tir.nz; d.kenY = Y.tir.s; d.kenW = Y.tir.w; d.kenSol = Y.tir.ElPayi(0, Y.tirT); d.kenSag = Y.tir.ElPayi(1, Y.tirT); return d; }
            d.HizYaz(Y.S.vx, Y.S.vz); d.basamak = Y.S.gorY; d.hazir = Y.hazir; d.hal = Y.durus.hal != YatHali.Yok || p.yarali ? GovdeHali.Yat : GovdeHali.Yer; return d;
        }
    }

    /// <summary>
    /// Uzak oyuncu ve sunucu botu: konum, yön ve ağdaki durum adından (web/ali103.js A.durum) aynı HareketDurumu'nu çıkarır. Çömelme, yatma ve tırmanma geçişleri burada da kendi kayıtlarıyla oynar.
    /// </summary>
    public sealed class UzakHareket
    {
        readonly DurusGecisi durus = new DurusGecisi(); readonly YuzmeDurumu yuz = new YuzmeDurumu(); readonly HavaDurusu hava = new HavaDurusu(); double x, y, z, vx, vy, vz, tirT, yw; string tirAd = "", kayit = "", ad0 = ""; bool ilk = true;
        public void Sifirla() { ilk = true; durus.Sifirla(); yuz.var = false; hava.var = false; tirAd = ""; }

        /// <summary>ad: ağdaki durum adı ("Run_F", "Crouch_Idle", "Jump_Air", "Swim_F"…). Konum web koordinatında; kok: gövdenin yönü, yaw/pitch: bakış.</summary>
        public HareketDurumu Kare(double dt, double nx, double ny, double nz, double kok, double yaw, double pitch, string ad, bool yarali, bool yasiyor)
        {
            if (ad == null) ad = ""; dt = Math.Max(dt, 1e-4); if (ilk || HM.Boy(nx - x, nz - z) > Math.Max(1.3, dt * 40)) { vx = vy = vz = 0; if (ilk) durus.Sifirla(yarali || Bas(ad, "Prone") ? 2 : Bas(ad, "Crouch") ? 1 : 0); ilk = false; }
            else { double e = HM.Pay(dt, 14); vx += ((nx - x) / dt - vx) * e; vz += ((nz - z) / dt - vz) * e; vy += ((ny - y) / dt - vy) * e; }
            x = nx; y = ny; z = nz; bool yatik = yarali || Bas(ad, "Prone"), comel = Bas(ad, "Crouch") || Bas(ad, "Revive"); durus.Kare(dt, yatik ? 2 : comel ? 1 : 0);
            var d = new HareketDurumu { kok = kok, yaw = yaw, pitch = pitch, yerde = ad != "Jump_Air", yarali = yarali, dikeyHiz = double.NaN, hedefHiz = double.NaN, com = durus.com, yerdelik = durus.Yerdelik, yat = durus.hal, yatKayit = durus.kayit, yatEvre = durus.KayitEvresi }; d.HizYaz(vx, vz);
            string t = ad == "Climb_1m" ? "Engel_Dur" : ad == "Pencere_Gec" ? "Pencere_Dur" : ad == "Kenar_Cik" ? "Tir_Orta_Dur" : "";
            if (t.Length > 0) { if (ad0 != ad) { tirT = 0; kayit = d.hiz > 3 && ad != "Kenar_Cik" ? t.Replace("Dur", ad == "Climb_1m" ? "Kos_S" : "Kos") : t; } tirT += dt / HareketVeri.Sure["tir|" + kayit]; tirAd = kayit; } else tirAd = ""; ad0 = ad;
            if (!yasiyor) d.hal = GovdeHali.Olu;
            else if (tirAd.Length > 0 && tirT < 1) { d.hal = GovdeHali.Tirman; d.tirKayit = tirAd; d.tirEvre = tirT; }
            else if (ad == "Merdiven_Tirman") { d.hal = GovdeHali.Merdiven; double q = ny / .56; d.merEvre = q - Math.Floor(q); }
            else if (Bas(ad, "Swim")) { d.hal = GovdeHali.Yuzme; double dal = Math.Max(0, -ny - YuzmeHareketi.Kok); yuz.Kare(d.hiz, Math.Abs(vy) < .25 ? 0 : vy, dal, kok, dt); d.yuzHiz = yuz.git * yuz.hz; d.yuzDal = yuz.dal; d.yuzDik = Math.Abs(vy) < .25 ? 0 : vy; d.yuzEvre = yuz.f - Math.Floor(yuz.f); d.yuzEg = yuz.eg; d.yuzRo = yuz.ro; }
            else if (ad == "Parachute" || ad == "Freefall" || ad == "Dive")
            {   // hareket.js havaUzak
                bool par = ad == "Parachute"; double s = Math.Sin(kok), c = Math.Cos(kok), on = vx * s + vz * c, yan = -vx * c + vz * s, hd = d.hiz > 3 && on > -.35 * d.hiz ? HM.Kis(Math.Atan2(-yan, on), -1.5, 1.5) : 0, w = hd - yw; yw += w * HM.Pay(dt, 3.5);
                hava.Kare(d.hiz, -vy, HM.Kis(-w * 14, -13, 13) + yan * .3, par, par ? (1 - HM.Yum(1, 3, d.hiz)) * .6 : 0, double.NaN, dt); d.hal = par ? GovdeHali.Parasut : GovdeHali.Dusus; d.havaDal = hava.dal; d.havaIl = hava.il; d.havaFr = hava.fr; d.havaYan = hava.yan; d.kanatSure = hava.ac;
            }
            else d.hal = durus.hal != YatHali.Yok ? GovdeHali.Yat : GovdeHali.Yer;
            if (d.hal != GovdeHali.Yuzme && yuz.var) yuz.Bitti(); if (d.hal != GovdeHali.Dusus && d.hal != GovdeHali.Parasut) hava.var = false; return d;
        }
        static bool Bas(string a, string b) => a.StartsWith(b, StringComparison.Ordinal);
    }
}
