using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    public enum HareketHali { Yer, Hava, Merdiven }

    /// <summary>Bir karenin oyuncu girdisi; klavye, çubuk ve düğmeler burada birleşir.</summary>
    public struct OyuncuGirdi
    {
        /// <summary>Çubuk: x sağ, y ileri, −1…1 (CubukMotoru).</summary>
        public double cubukX, cubukY;
        /// <summary>Klavye yönü −1, 0, 1.</summary>
        public double tusX, tusY;
        /// <summary>depar: Shift ya da çubuğun/KOŞ'un deparı.</summary>
        public bool depar, ates, nisan, inTus, cikTus;
        /// <summary>Silahın hâli: silahli elde silah; bos: eller boş, silah sırtta ya da bıçak; iyi: iyileştirme sürüyor; bombaAt: bomba atışı.</summary>
        public bool silahli, bos, iyi, bombaAt, silahHazir; /// <summary>Koşu çarpanı (HareketHizi.Silah); 0: yok.</summary>
        public double silahHiz;
        public double enerji;
        /// <summary>Tur başı gibi: yer değiştirilemez.</summary>
        public bool kilitli;
    }

    /// <summary>Takip edilenin yanına uçuş (web/takip.js ucus): yatay hız, yükseklik farkı, gövde yönü. Web ekseni.</summary>
    public struct UcusHedefi { public double vx, vz, dy, yaw; public bool parasut; }
    /// <summary>Uçuşa karışan kurallar (Surus kolu): takip ve haritanın kenarı (game.js sinirCek).</summary>
    public interface IUcusKurali { bool Takip(double dt, out UcusHedefi h); void TakipBirak(); void Sinir(OyuncuMantigi m, double alt, double dt); }

    /// <summary>
    /// Oyuncunun bir karesi (web/game.js updatePlayer, jump, setStance, leanTo, egilBas): merdiven, yüzme, karada hareket, uçuş ve paraşüt arasında geçişi yönetir.
    /// Motor bağımsızdır; web koordinatında çalışır.
    /// </summary>
    public sealed class OyuncuMantigi
    {
        // eksik98.js BOY98: ayakta, çömelik, yerde kaplanan yükseklik
        public static readonly double[] Boy98 = { 1.62, 1.25, .75 };
        const double EgilKisa = .26, KanatAcilis = 88;

        public readonly HareketGovde p; public readonly YuruyusHareketi yuruyus; public readonly YuzmeHareketi yuzme; public readonly MerdivenHareketi merdiven; public readonly HavaHareketi hava = new HavaHareketi(); public readonly HavaDurusu havaDurus = new HavaDurusu();
        readonly IHareketDunyasi C; readonly IHareketOlay O; readonly List<HareketKutu> _k = new List<HareketKutu>(32); readonly Nokta _q = new Nokta();

        public HareketHali hal; public bool parasut;
        /// <summary>Uçarken yatay hız (m/sn) ve dikey hız (yukarı +).</summary>
        public double avX, avZ, dusus; public IUcusKurali ucusKurali;
        /// <summary>Eğilme: −1 sol, 1 sağ; egilS yumuşatılmış hâli.</summary>
        public int egil; public double egilS; public bool egilKilit; double _egT; bool _egNisan;
        /// <summary>Bu karede depar isteniyor mu.</summary>
        public bool depar;
        double _merT, _sayac;

        /// <summary>Oyuncuya ileti (ör. "Üstün alçak: ayağa kalkamazsın").</summary>
        public event Action<string> Ileti;
        /// <summary>Uçuş bitti: yatay iniş hızı. 7,5'ten hızlıysa takla.</summary>
        public event Action<double> Indi; public event Action KanatAcildi;
        /// <summary>Eğilme dürbünü açtı/kapattı (ayar: eğilince nişan al).</summary>
        public event Action<bool> EgilNisan;
        /// <summary>egMod: 'dokun', 'tut', 'karma'; leanAds; dikiz: eğilme açık.</summary>
        public string egMod = "tut"; public bool egilNisanAl = true, dikiz = true, tirmanAcik = true;

        public OyuncuMantigi(IHareketDunyasi c, IHareketOlay o, HareketGovde g) { C = c; O = o; p = g; yuruyus = new YuruyusHareketi(c, o); yuzme = new YuzmeHareketi(c, o); merdiven = new MerdivenHareketi(c); }

        /// <summary>Yeni can, ışınlanma: bütün geçişler baştan.</summary>
        public void Sifirla(double x, double y, double z, double yaw)
        {
            p.pos.x = x; p.pos.y = y; p.pos.z = z; p.yaw = yaw; p.durus = 0; p.hiz = p.vy = p.legYaw = 0; p.suda = false; p.yerde = true; p.kosu = false;
            _kurT = _sikT = 0; hal = HareketHali.Yer; parasut = false; merdiven.Birak(); yuzme.Birak(p); yuzme.dalis.Sifirla(p); yuruyus.S.Tasindi(p.pos); yuruyus.tir = null; yuruyus.durus.Sifirla(); egil = 0; egilS = 0; egilKilit = false; _merT = 0;
        }

        /// <summary>Uçaktan ya da araçtan atlama.</summary>
        public void HavayaBirak(double vx, double vy, double vz) { hal = HareketHali.Hava; parasut = false; avX = vx; avZ = vz; dusus = vy; p.durus = 0; p.yerde = false; merdiven.Birak(); yuzme.Birak(p); hava.y = double.NaN; hava.w = hava.dal = 0; havaDurus.Basla(false, -vy, HM.Boy(vx, vz)); egil = 0; }
        public void KanatAc() { if (hal != HareketHali.Hava || parasut) return; parasut = true; dusus = -5; O.Ses("parasut", .7); if (KanatAcildi != null) KanatAcildi(); }

        // ---- duruş
        bool DerinSuda => C.Derin(p.pos.x, p.pos.z) > 1.15 && p.pos.y < -.85;

        /// <summary>Üstünde s duruşuna yer var mı (eksik98.js yerVar98, game.js altta).</summary>
        public bool YerVar(int s)
        {
            double r = p.radius - .03, u = p.pos.y + Boy98[s]; _k.Clear(); C.Kutular(p.pos.x, p.pos.z, .3, _k);
            for (int i = 0; i < _k.Count; i++) { var b = _k[i]; if (!b.isin && b.Asili && b.y0 > p.pos.y + .3 && b.y0 < u && b.h > p.pos.y + .4 && p.pos.x > b.x0 - r && p.pos.x < b.x1 + r && p.pos.z > b.z0 - r && p.pos.z < b.z1 + r) return false; }
            if (C.Tavan(p.pos.x, p.pos.z, p.pos.y) < u) return false;
            if (C.AltiDar(p.pos.x, p.pos.y, p.pos.z, p.durus == 2 && s != 0 ? 1.36 : 1.78)) return false;
            _q.Al(p.pos); C.Alti(_q, p.durus == 2 && s != 0 ? 1.36 : 1.78, p.pos); return HM.Boy(_q.x - p.pos.x, _q.z - p.pos.z) <= .01;
        }

        /// <summary>Duruş düğmesi: 0 ayakta, 1 çömelik, 2 yerde. Joystick, yan gidiş ve depar bunu ÇAĞIRMAZ: duruş yalnız düğmeyle (ya da derin suya girince) değişir.</summary>
        public bool DurusYap(int s)
        {
            if (!p.yasiyor || hal == HareketHali.Hava) return false;
            if (hal == HareketHali.Merdiven) { if (s != 0) merdiven.Kay(); return false; }
            if (p.suda) { if (s != 0) yuzme.dalis.Asagi(); return false; }
            if (p.yarali || s == p.durus || s != 0 && (!yuruyus.S.yerde || DerinSuda || yuruyus.tir != null)) return false;
            if (s < p.durus && !YerVar(s)) { if (Ileti != null) Ileti(s != 0 ? "Üstün alçak: çömelemezsin" : "Üstün alçak: ayağa kalkamazsın"); return false; }
            p.durus = s; if (s == 2 && egil != 0) EgilYap(egil); return true;
        }
        /// <summary>Çömelme/yatma düğmesi aynı duruştaysa ayağa kaldırır.</summary>
        public bool DurusDugmesi(int s) => DurusYap(p.durus == s && !p.suda && hal == HareketHali.Yer ? 0 : s);

        public void Zipla()
        {
            if (!p.yasiyor) return;
            if (hal == HareketHali.Merdiven) { merdiven.Zipla(); return; }
            if (hal == HareketHali.Hava) { KanatAc(); return; }
            if (p.suda) { if (p.dalD < .3 && yuruyus.Tirman(p)) { yuzme.Birak(p); p.suda = false; } else yuzme.dalis.Yukari(); return; }
            if (p.yarali || _kurT > 0) return;
            if (_sikT > .8 && yuruyus.tir == null && Kurtul()) return;
            if (p.durus == 0 && yuruyus.S.yerde && merdiven.liste.Count > 0)
            {   // siper merdiveninin önünde zıpla: kendiliğinden çıkar
                var m = merdiven.Bul(p.pos, -Math.Sin(p.yaw), -Math.Cos(p.yaw), out bool u); if (m != null && m.ahsap && !u) { Tutun(m, false); merdiven.oto = true; return; }
            }
            int s0 = p.durus; if (s0 != 0) DurusYap(0);
            if (p.durus == 0 && s0 != 2) yuruyus.Zipla(p, s0 == 1);
        }

        // ---- sıkışma: iki kayanın ya da kutunun arasına düşen oyuncu joystiği iter ama kıpırdayamazsa zıplama düğmesi onu en yakın boş yere çıkarır. Önünde yalnız duvar olan oyuncuya dokunmaz: hiçbir yöne yol yoksa çalışır
        double _sikT, _kurT, _kurS; public bool KurtulSuruyor => _kurT > 0; readonly Nokta _sikY = new Nokta(), _kurA = new Nokta(), _kurB = new Nokta();
        void Sikisma(double dt, double L)
        {
            if (L < .3 || hal != HareketHali.Yer || p.suda || HM.Boy(p.pos.x - _sikY.x, p.pos.z - _sikY.z) > .3) { _sikY.Al(p.pos); _sikT = 0; return; }
            _sikT += dt;
        }
        bool Sigar(double x, double y, double z, double r)
        {
            _q.x = x; _q.y = y; _q.z = z; C.Carp(_q, r, y, 0); if (Math.Abs(_q.x - x) + Math.Abs(_q.z - z) > .02) return false; // iki kutunun itmesi birbirini götürebilir: ayrıca tek tek bakılır
            _k.Clear(); C.Kutular(x, z, r, _k); for (int i = 0; i < _k.Count; i++) { var b = _k[i]; if (b.isin || y > b.h - .3 || b.Asili && y + 1.6 < b.y0) continue; double dx = x - HM.Kis(x, b.x0, b.x1), dz = z - HM.Kis(z, b.z0, b.z1); if (dx * dx + dz * dz < (r - .02) * (r - .02)) return false; }
            return true;
        }
        bool Kurtul()
        {
            var P = p.pos; if (!yuruyus.S.dik) for (int i = 0; i < 8; i++) { double a = i * HM.PI / 4, x = P.x + Math.Sin(a) * .45, z = P.z + Math.Cos(a) * .45, g = C.Zemin(x, z, P.y); if (Math.Abs(g - P.y) <= .45 && Sigar(x, Math.Max(g, P.y), z, p.radius)) return false; }
            for (int duz = 1; duz >= 0; duz--) // önce durulabilen yer: dik yamaca çıkarılan oyuncu aynı çukura geri kayıyordu
            for (double u = .5; u < 3.1; u += .2) for (double k = 0; k < 2.7; k += .5) for (int i = 0; i < 16; i++)
            {
                double a = p.yaw + HM.PI + (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2) * HM.PI / 8, x = P.x + Math.Sin(a) * u, z = P.z + Math.Cos(a) * u, g = C.Zemin(x, z, P.y + k); if (g > P.y + 2.7 || g < P.y - 3 || C.Derin(x, z) > 1.1 || !Sigar(x, g, z, p.radius) || C.Tavan(x, z, g) < g + 1.75 || C.AltiDar(x, g, z, 1.78) || Math.Abs(C.Zemin(x + .15, z, g) - C.Zemin(x - .15, z, g)) > .32 || Math.Abs(C.Zemin(x, z + .15, g) - C.Zemin(x, z - .15, g)) > .32) continue;
                double ust = Math.Max(g, P.y) + .32; if (C.Tavan(P.x, P.z, P.y) < ust + 1.6) continue; bool yol = true; for (double t = .1; t < 1 && yol; t += .1) yol = Sigar(P.x + (x - P.x) * t, ust, P.z + (z - P.z) * t, .16); if (!yol) continue; if (duz == 1) { _q.x = x; _q.y = g; _q.z = z; if (yuruyus.S.Kayar(_q)) continue; }
                _kurA.Al(P); _kurB.x = x; _kurB.y = g; _kurB.z = z; _kurT = _kurS = .35 + .16 * Math.Abs(g - P.y) + .06 * u; _sikT = 0; p.durus = 0; p.Birak(); O.Ses("tirman", .5); return true;
            }
            return false;
        }
        void KurtulKare(double dt)
        {
            _kurT = Math.Max(0, _kurT - dt); double t = 1 - _kurT / _kurS, y = HM.Yum(0, .6, t), h = HM.Yum(.25, 1, t); double ust = Math.Max(_kurA.y, _kurB.y) + .12; var P = p.pos;
            P.x = _kurA.x + (_kurB.x - _kurA.x) * h; P.z = _kurA.z + (_kurB.z - _kurA.z) * h; P.y = t < .7 ? _kurA.y + (ust - _kurA.y) * y : ust + (_kurB.y - ust) * HM.Yum(.7, 1, t); p.hiz = 0; p.yerde = true; p.vy = 0; if (_kurT <= 0) { double b = yuruyus.S.bak; P.Al(_kurB); yuruyus.S.Tasindi(P); yuruyus.S.bak = b; _sikY.Al(P); }
        }

        void Tutun(Merdiven m, bool ustten) { yuruyus.tir = null; /* engele tırmanırken merdivene tutunan: yarım kalan plan merdivenden sonra sürüyor, gövdenin açısı NaN oluyordu */ merdiven.Basla(m, ustten, p.pos, yuruyus.S.BakVar ? yuruyus.S.bak : p.yaw + HM.PI); hal = HareketHali.Merdiven; p.hiz = 0; p.kosu = false; p.Birak(); }

        // ---- eğilme
        void EgilYap(int d) { egil = egil == d ? 0 : d; }
        void EgilKapa() { if (_egNisan) { _egNisan = false; if (EgilNisan != null) EgilNisan(false); } }
        public void EgilBas(int d, bool nisanda, bool silahElde)
        {
            if (!dikiz || hal != HareketHali.Yer || !p.yasiyor || p.yarali || p.suda) return;
            if (egil == d && egilKilit) { EgilYap(d); egilKilit = false; EgilKapa(); return; }
            if (egil != d) EgilYap(d); egilKilit = egMod == "dokun"; _egT = _sayac;
            if (!egilNisanAl || !silahElde || nisanda) return; _egNisan = true; if (EgilNisan != null) EgilNisan(true);
        }
        public void EgilBirak(int d)
        {
            if (egil != d) { if (egil == 0) EgilKapa(); return; }
            if (egilKilit) return; if (egMod == "karma" && _sayac - _egT < EgilKisa) { egilKilit = true; return; }
            EgilYap(d); EgilKapa();
        }

        /// <summary>game.js enerji.js enHiz.</summary>
        public static double EnerjiHiz(double e) => e >= 60 ? 1.06 : e >= 20 ? 1.03 : 1;

        /// <summary>Bir kare. simdi: oyun saati (sn).</summary>
        public void Kare(double dt, double simdi, in OyuncuGirdi g)
        {
            _sayac = simdi; double mx = g.kilitli ? 0 : g.tusX + g.cubukX, my = g.kilitli ? 0 : g.tusY + g.cubukY, L = HM.Boy(mx, my); if (L > 1) { mx /= L; my /= L; }
            if (hal == HareketHali.Hava) { HavaKare(dt, simdi, mx, my); return; }
            if (hal == HareketHali.Merdiven) { MerdivenKare(dt, simdi, my, L, g.depar); return; }
            if (_kurT > 0) { KurtulKare(dt); return; }
            Sikisma(dt, L);
            double si = Math.Sin(p.yaw), co = Math.Cos(p.yaw);
            if (L > .12 && merdiven.liste.Count > 0 && p.durus == 0 && !p.yarali && !p.suda && !(my < -.5 && g.nisan) && simdi > _merT && yuruyus.tir == null && yuruyus.S.yerde)
            {   // merdivene yürüyünce tutunur
                double h = HM.Boy(mx, my); if (h == 0) h = 1; var m = merdiven.Bul(p.pos, (-si * my + co * mx) / h, (-co * my - si * mx) / h, out bool ust);
                if (m != null && !(ust && g.depar) && (!m.ahsap || my > .5)) { Tutun(m, ust); return; }
            }
            depar = L > .05 && g.depar && !g.ates && !g.nisan && !p.yarali && !g.iyi;
            if (p.durus != 0 && (p.yarali || DerinSuda)) p.durus = 0;
            if (!yuzme.Kare(p, dt, simdi, my, mx, yuruyus, depar, g.inTus, g.cikTus, !p.yarali && yuruyus.tir == null))
            {
                bool bos = g.bos; var i = new HareketIstek { ileri = my, sag = mx, hizli = depar, ates = g.ates, nisan = g.nisan, dik = g.ates || g.nisan || g.silahHazir || g.bombaAt, bos = bos, silahli = !bos && g.silahli && !g.iyi, yavas = (g.iyi ? .55 : 1) * EnerjiHiz(g.enerji) * (g.silahHiz > 0 && g.silahli && !bos && !g.ates && !g.nisan && p.durus == 0 ? g.silahHiz : 1) };
                yuruyus.tirmanAcik = tirmanAcik; yuruyus.Kare(p, dt, simdi, i);
            }
            if (depar && egil != 0) { EgilYap(egil); egilKilit = false; EgilKapa(); }
            egilS += (egil - egilS) * Math.Min(1, dt * HareketHizi.Egil);
        }

        void MerdivenKare(double dt, double simdi, double my, double L, bool hizli)
        {
            double y0 = p.pos.y, v; var s = merdiven.Kare(p.pos, p.yaw, dt, my, L, hizli, p.radius, p.yasiyor && !p.yarali); v = (p.pos.y - y0) / Math.Max(dt, 1e-4);
            if (merdiven.Var) { double a = merdiven.Aci(); p.kok = a; p.legYaw = HM.Sar(p.yaw + HM.PI - a); }
            yuruyus.durus.Kare(dt, 0); p.vy = v; p.hiz = 0; p.yerde = false; if (s == MerdivenSonu.Suruyor) return;
            hal = HareketHali.Yer; _merT = simdi + .45; yuruyus.S.Sifirla(); yuruyus.S.Tasindi(p.pos); p.yerde = s == MerdivenSonu.Yer; if (s == MerdivenSonu.Hava) { yuruyus.S.yerde = false; yuruyus.S.vy = Math.Min(0, v); }
        }

        void HavaKare(double dt, double simdi, double mx, double my)
        {
            var P = p.pos; double yer = C.Zemin(P.x, P.z, P.y), alt = P.y - yer; const double rz = .9;
            var hd = default(UcusHedefi); bool tk = ucusKurali != null && ucusKurali.Takip(dt, out hd); if (tk && hd.parasut) KanatAc();
            hava.Sur(mx, my, p.yaw, p.pitch, alt, parasut, dt); double hx = hava.vx + Math.Sin(simdi * .11) * rz, hz = hava.vz + Math.Cos(simdi * .13) * rz, k = HM.Pay(dt, tk ? 4 : hava.k); if (tk) { hx = hd.vx; hz = hd.vz; hava.y = hd.yaw; }
            avX += (hx - avX) * k; avZ += (hz - avZ) * k; P.x += avX * dt; P.z += avZ * dt; if (ucusKurali != null) ucusKurali.Sinir(this, alt, dt);
            if (tk) { double ys = HM.Kis(hd.dy * HM.Pay(dt, 2.6), -72 * dt, 6 * dt); dusus += (ys / Math.Max(dt, 1e-3) - dusus) * Math.Min(1, dt * 4); P.y += ys; if (alt < 22) ucusKurali.TakipBirak(); }
            else { dusus += (-hava.vy - dusus) * HM.Pay(dt, hava.kd); P.y += dusus * dt; }
            if (!parasut && alt < KanatAcilis) KanatAc();
            double fren = Math.Max(hava.fren, alt < 5 && parasut ? .8 : 0), yw = hava.y;
            havaDurus.Kare(HM.Boy(avX, avZ), -dusus, avX * Math.Cos(yw) - avZ * Math.Sin(yw) - hava.w * (parasut ? 5 : 9), parasut, fren, parasut ? tk ? mx : hava.yon : 0, dt);
            p.kok = yw + HM.PI; p.legYaw = HM.Sar(p.yaw - yw); p.hiz = HM.Boy(avX, avZ); p.vy = dusus; p.yerde = false; p.kosu = false;
            if (parasut) C.Carp(P, .45, P.y, 0);
            double lg = C.Zemin(P.x, P.z, P.y); if (P.y > lg) return;
            P.y = lg; hal = HareketHali.Yer; parasut = false; havaDurus.var = false; C.Carp(P, .6, lg, 0); double iv = HM.Boy(avX, avZ); avX = avZ = dusus = 0; p.yerde = true; p.vy = 0;
            yuruyus.S.Sifirla(); yuruyus.S.Tasindi(P); yuruyus.S.bak = p.kok; if (iv > 7.5) { yuruyus.S.vx = -Math.Sin(p.kok + HM.PI) * 4.5; yuruyus.S.vz = -Math.Cos(p.kok + HM.PI) * 4.5; }
            O.Ses("inis_sert", .7); if (Indi != null) Indi(iv);
        }
    }
}
