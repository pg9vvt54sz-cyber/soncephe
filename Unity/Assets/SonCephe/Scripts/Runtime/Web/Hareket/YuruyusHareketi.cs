using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Hareket eden gövde: yerel oyuncu ve botlar için aynı (web'deki p). yaw: bakış; öne bakış yönü (−sin yaw, −cos yaw).</summary>
    public sealed class HareketGovde
    {
        public readonly Nokta pos = new Nokta();
        public double yaw, pitch, radius = .3;
        public bool yasiyor = true, yarali;
        /// <summary>0 ayakta, 1 çömelik, 2 yerde.</summary>
        public int durus;
        // motorun yazdıkları
        public double hiz, vy, legYaw, kok;
        /// <summary>Gövdeye göre gidiş yönü (birim): x sağ, y ileri.</summary>
        public double yonX, yonY = 1;
        public bool yerde = true, kosu, suda;
        /// <summary>Su altı derinliği ve dikey yüzme hızı (dalis97.js dalD, dalV); suY: su yüzündeki kök yüksekliği.</summary>
        public double dalD, dalV, suY;
        /// <summary>Tırmanma, zıplama gibi iş başlayınca silah ve iyileştirme katmanı doldurmayı ve kullanımı bırakır.</summary>
        public event Action IsBirak;
        internal void Birak() { var o = IsBirak; if (o != null) o(); }
    }

    /// <summary>Hareketin dışarıya bildirdikleri: ses, hasar, ayak basışı.</summary>
    public interface IHareketOlay
    {
        void Ses(string ad, double siddet);
        void Hasar(double n);
        void Ayak(Nokta p, double hiz);
    }

    public struct HareketIstek
    {
        /// <summary>Çubuk: −1…1 (ileri +, sağ +).</summary>
        public double ileri, sag;
        /// <summary>hizli: depar · ates/nisan · bos: eller boş · dik: gövde bakışa dönük kalsın (ateş, nişan) · silahli.</summary>
        public bool hizli, ates, nisan, bos, dik, silahli;
        /// <summary>Hız çarpanı: iyileştirme .55, enerji 1,03–1,06.</summary>
        public double yavas;
    }

    /// <summary>
    /// Karadaki hareket (web/ali103.js): gidiş, çömelme, yatma ve sürünme, zıplama ve iniş, engelden geçme ve tırmanma.
    /// DEPAR DURUŞU DEĞİŞTİRMEZ: çömelikken yalnız sınırlı hızlandırır, yerdeyken hızlı süründürür. Yan gidiş de duruşa dokunmaz.
    /// </summary>
    public sealed class YuruyusHareketi : HareketMotoru.IDunya
    {
        // ali103.js HIZ103 (m/sn)
        public const double Kosu = 24 / 3.6, KosuBos = 25 / 3.6, HizliKosu = 25.5 / 3.6, HizliBos = 26.5 / 3.6, GeriHiz = 5.7, GeriBos = 6, Yarali = .9;
        public static double Ates => HareketHizi.Ates; public static double Nisan => HareketHizi.Nisan; public static double ComelHiz => HareketHizi.Comel; public static double ComelBos => HareketHizi.ComelBos; public static double ComelHizli => HareketHizi.ComelHizli;
        public static double ComelHizliBos => HareketHizi.ComelHizliBos; public static double ComelAtes => HareketHizi.ComelAtes; public static double ComelNisan => HareketHizi.ComelNisan;
        // COMEL, YATAK
        public const double ComelAlt = 1.78, ComelAltC = 1.36, YatAlt = .73;
        static readonly double[] DaireU = { .77, .22, -.36, -.86 }, DaireR = { .22, .3, .24, .17 };
        // ZIPLA
        public static double ZDur => HareketHizi.ZipDur; public static double ZYuru => HareketHizi.ZipYuru; public static double ZKos => HareketHizi.ZipKos; public static double ZAra => HareketHizi.ZipAra;
        public const double ZIleri = 2.4, ZYan = 2.1, ZGeri = 1.8, ZSert = .5, ZBekle = .9;
        const double Boy = 2, Su = 1.15, HasarEsik = 11;
        // aliZip.js INIS
        public const double InisHafif = 4.2, InisSert = 8.8;

        readonly IHareketDunyasi C; readonly IHareketOlay O; readonly EngelBul _engel;
        public readonly HareketMotoru S; public readonly DurusGecisi durus = new DurusGecisi();
        /// <summary>Oyuncu ayarı: zıplama düğmesiyle tırmanma açık mı (settings.tirman).</summary>
        public bool tirmanAcik = true;
        /// <summary>Koşu evresi 0–1; tırmanmada hangi ayağın önde olduğunu belirler (Animator yazar).</summary>
        public double faz;

        readonly HareketMotoru.Girdi G = new HareketMotoru.Girdi(); readonly Nokta yer = new Nokta(), D1 = new Nokta(), D2 = new Nokta(), _g = new Nokta();
        double sure, hzT, bek, tusT, araT, sertT, sapK, adimT, boyK, yatK, gvd, dhiz, sonT = double.NegativeInfinity; bool hzD, havada, yanG, geri, donuk; HareketGovde kim, kimY;

        /// <summary>Zıplama çöküşünün evresi 0–1; hedef: istenen hız (animasyon yalnız bilir).</summary>
        public double hazir, hedef;
        /// <summary>Süren tırmanma ve içindeki an (sn).</summary>
        public TirmanPlani tir; public double tirT; double tirBek;
        /// <summary>Bu karede yere inildiyse düşüş hızı.</summary>
        public double Inis => S.inis;
        public bool Kalkti => S.kalkti;
        public bool HizliInis => sertT > 0;

        public YuruyusHareketi(IHareketDunyasi c, IHareketOlay o) { C = c; O = o; S = new HareketMotoru(this); _engel = new EngelBul(c); }

        // ---- motorun dünyası
        // web/game.js collide: çarpışma boyu duruşun kendisinden gelir (BOY98 − 0,02); çömelme düğmesine basılır basılmaz alçak engelin altına girilir
        double GovdeBoy => kim == null || kim.durus == 0 ? 1.6 : OyuncuMantigi.Boy98[kim.durus] - .02;
        double ZeminSu(double x, double z, double y) { double g = C.Zemin(x, z, y), d = C.Derin(x, z); return d > Su ? Math.Max(g, -Su) : g; } // derin suda omza kadar batar
        double HareketMotoru.IDunya.Zemin(double x, double z, double y) => ZeminSu(x, z, y);
        void HareketMotoru.IDunya.It(Nokta p, double r, double y) { if (yatK > .02) YatIt(p, gvd); else C.Carp(p, r, y, GovdeBoy); }
        void HareketMotoru.IDunya.Siper(Nokta p, double r, double y) => C.Siper(p, r, y);
        double HareketMotoru.IDunya.Tavan(double x, double z, double y) => C.Tavan(x, z, y) - Boy - .1; // sıçrarken gövde uzar
        void HareketMotoru.IDunya.Son(Nokta p, Nokta once, double dt) { C.Kenar(p, once, dt); double boy = yatK > .02 ? ComelAltC - (ComelAltC - YatAlt) * yatK : ComelAlt - (ComelAlt - ComelAltC) * boyK; if (S.yerde) C.Alti(p, boy, once); else if (!HareketHizi.Web) HavaAlti(p, boy, once); }

        // zıplayan da merdivenin yanından altına giremez: girerse inişte 1–3 m yana atılıyordu. Yalnız geri alma sayılır; uzağa itme burada uygulanmaz
        void HavaAlti(Nokta p, double boy, Nokta once)
        {
            _g.Al(p); C.Alti(_g, boy, once); double ix = _g.x - p.x, iz = _g.z - p.z, l = HM.Boy(ix, iz); if (l < 1e-6 || l > HM.Boy(p.x - once.x, p.z - once.z) + .02) return;
            p.x = _g.x; p.z = _g.z; ix /= l; iz /= l; double w = S.vx * ix + S.vz * iz, q = S.kx * ix + S.kz * iz; if (w < 0) { S.vx -= ix * w; S.vz -= iz * w; } if (q < 0) { S.kx -= ix * q; S.kz -= iz * q; }
        }

        // yatan gövde: baş, göğüs, kalça ve ayaklar ayrı ayrı engelden çıkarılır; kök toplam itmeyi alır
        double YatIt(Nokta p, double yon)
        {
            double sx = Math.Sin(yon) * yatK, sz = Math.Cos(yon) * yatK, top = 0, x0 = p.x, z0 = p.z, it = 0;
            for (int t = 0; t < 3; t++)
            {
                it = 0;
                for (int i = 0; i < 4; i++)
                {
                    D1.x = p.x + sx * DaireU[i]; D1.z = p.z + sz * DaireU[i];
                    double g = ZeminSu(D1.x, D1.z, p.y); D1.y = Math.Max(p.y, Math.Min(g, p.y + .45));
                    double x = D1.x, z = D1.z; C.Carp(D1, DaireR[i], D1.y, GovdeBoy);
                    double a = D1.x - x, b = D1.z - z; if (a != 0 || b != 0) { p.x += a; p.z += b; it += HM.Boy(a, b); }
                }
                top += it; if (it < 1e-4) break;
            }
            // iki yandan sıkışan gövde sığmıyorsa itmeler birbirini duvarın öbür yanına kadar taşırdı: yalnız kök duvarın dışında tutulur
            if (!HareketHizi.Web && (it > .02 || HM.Boy(p.x - x0, p.z - z0) > .12)) { p.x = x0; p.z = z0; C.Carp(p, .25, p.y, GovdeBoy); return top + 1; }
            return top;
        }

        void Birak() { tirBek = 0; hzT = sure = bek = tusT = hazir = 0; hzD = false; }
        double Pay(Nokta p) => C.ZiplaTavan(p.x, p.z, p.y) - p.y;

        /// <summary>Önünde uygun engel varsa üstünden geçer, pencereden geçer ya da tırmanır. Gövde ve gidiş engele dönük, engel yakın olmalı.</summary>
        public bool Tirman(HareketGovde p)
        {
            if (!tirmanAcik || p.yarali) return false;
            double b = S.BakVar ? S.bak : p.yaw + HM.PI; bool git = S.hiz > .6; double yon = git ? Math.Atan2(S.vx, S.vz) : b;
            if (git && Math.Abs(HM.Sar(yon - b)) > (yanG || !HareketHizi.Web ? 1.9 : 1.05)) return false; // ateşte ve nişanda gittiği yöndeki engele tırmanır
            var o = _engel.Ali(p.pos, yon - HM.PI, S.hiz, p.radius);
            if (o == null || Math.Abs(HM.Sar(o.yaw + HM.PI - yon)) > TirmanPlani.Aci) return false;
            if (o.yuz - p.radius > Math.Min(TirmanPlani.EnUzak, TirmanPlani.Uzak + TirmanPlani.UzakHiz * S.hiz)) return false;
            if (!HareketHizi.Web && !p.suda && S.hiz > 2.6 && o.yuz > TirmanPlani.Basla(o) + S.hiz * .02) { tirBek = Math.Max(tirBek, .01); return true; } // koşarken erken basıldı: engele o kadar yaklaşınca başlar
            double v = Math.Max(0, -S.vx * Math.Sin(o.yaw) - S.vz * Math.Cos(o.yaw));
            if (!S.BakVar) S.bak = b; /* doğar doğmaz ya da sıkışmadan kurtulur kurtulmaz tırmanan: yön yoktu, gövdenin açısı NaN oluyordu */ tir = TirmanPlani.Yap(o, p.pos, v, faz > .5); tirT = 0; Birak(); p.Birak(); O.Ses("tirman", .55); return true;
        }

        // tırmanırken gövde plandaki yolu izler; joystick yolu bozmaz. Bitince hız ve denetim aynı karede motora döner
        void TirKare(HareketGovde p, double dt, double L)
        {
            var P = p.pos; var T = tir; double x = P.x, z = P.z, yy = P.y; tirT = Math.Min(T.sure, tirT + dt); T.Yer(tirT, P);
            bool son = tirT >= T.sure || !T.dus && L > .05 && tirT > T.sure - .12 && Math.Abs(P.y - T.g) < .03;
            { double f = HM.Sar(T.psi - S.bak), a = Math.Abs(f); S.bak = HM.Sar(S.bak + HM.Isaret(f) * Math.Min(a, a * HM.Pay(dt, 18))); }
            S.yon8 = -1; S.gorY = S.inis = 0; S.kalkti = false; S.yerde = true; S.vy = 0;
            S.hiz = Math.Min(HM.Boy(P.x - x, P.z - z) / Math.Max(dt, 1e-4), 7); S.vx = T.nx * S.hiz; S.vz = T.nz * S.hiz;
            if (son)
            {
                tir = null; double e = T.e1 * (T.dus || L > .05 ? 1 : 0); S.vx = T.nx * e; S.vz = T.nz * e; S.kx = S.vx; S.kz = S.vz; S.hiz = e; sapK = HM.Sar(p.yaw + HM.PI - T.psi);
                if (T.dus) { double g = ZeminSu(P.x, P.z, P.y); S.yerde = P.y - g < .06; if (S.yerde) P.y = Math.Max(P.y, g); else S.vy = Math.Max(-2.2, (P.y - yy) / Math.Max(dt, 1e-4)); }
                else P.y = Math.Max(P.y, ZeminSu(P.x, P.z, T.s));
                havada = !S.yerde; if (T.dus && S.yerde || !T.dus) araT = ZAra;
                C.Carp(P, p.radius, P.y, 0);
            }
            yer.Al(P); hedef = L > .05 ? Kosu : 0; p.yerde = true; p.vy = 0; p.hiz = S.hiz; p.kosu = false; p.suda = false; YonYaz(p);
        }

        void YonYaz(HareketGovde p) { p.legYaw = HM.Sar(p.yaw + HM.PI - S.bak); p.kok = S.bak; }

        /// <summary>Zıplama düğmesi: kısa çöküş, sonra kalkış. Çift zıplama yoktur. kalkarak: çömelikten; gövde doğrulunca kendiliğinden zıplar.</summary>
        public bool Zipla(HareketGovde p, bool kalkarak = false)
        {
            if (S.yerde && araT > 0 && !kalkarak) { tusT = .2; return false; } // inişin hemen ardından basıldı: birazdan zıplar
            if (tir != null || !S.yerde || S.dik || sure > 0 || bek > 0 || araT > 0 || durus.Yerdelik > 0 || Pay(p.pos) < .1) return false;
            if (kalkarak) { bek = ZBekle; return true; }
            if (Tirman(p)) return true;
            hzD = S.hiz < 1.2; sure = hzD ? ZDur : S.hiz < 3.2 ? ZYuru : ZKos; hzT = 0; hazir = .01;
            double b = S.BakVar ? S.bak : p.yaw + HM.PI; sapK = HM.Sar(p.yaw + HM.PI - b); return true;
        }

        /// <summary>Bir kare. simdi: oyun saati (sn). Duruş geçişi (çömelme, yatma) karenin sonunda ilerler; hız bir önceki karenin duruşunu okur (web'deki sıra).</summary>
        public void Kare(HareketGovde p, double dt, double simdi, in HareketIstek i)
        {
            Ic(p, dt, simdi, i);
            durus.Kare(dt, p.yarali ? 0 : p.durus);
        }

        void Ic(HareketGovde p, double dt, double simdi, in HareketIstek g)
        {
            var P = p.pos; double ux = P.x - yer.x, uy = P.y - yer.y, uz = P.z - yer.z, uzk = Math.Sqrt(ux * ux + uy * uy + uz * uz);
            if (kim != p || simdi - sonT > (uzk < .02 ? 1.5 : .4) || uzk > 1.5) { kim = p; G.zipla = 0; G.it = false; Birak(); tir = null; araT = sertT = 0; havada = false; S.Tasindi(P); }
            sonT = simdi;
            bool comel = p.durus == 1, yatik = p.durus == 2, hizli = g.hizli, ates = g.ates, nisan = g.nisan, bos = g.bos, dik = g.dik; double yavas = g.yavas > 0 ? g.yavas : 1;
            double ileri = g.ileri, sag = g.sag, L = HM.Boy(ileri, sag), k = Math.Min(1, L), si = Math.Sin(p.yaw), co = Math.Cos(p.yaw);
            G.x = L > 0 ? (-si * ileri + co * sag) / L : 0; G.z = L > 0 ? (-co * ileri - si * sag) / L : 0;
            if (tirBek > 0 && tir == null) { tirBek += dt; if (tirBek > .6 || !S.yerde || L < .05 || !Tirman(p)) tirBek = 0; }
            if (tir != null) { if (!p.yarali && p.yasiyor) { TirKare(p, dt, L); return; } tir = null; S.Tasindi(P); }
            // gövde gittiği yöne döner; ateşte ve nişanda kameraya bakar. Geri giderken arkasını dönmez; geriye depar yoktur
            double yon = L > .05 ? Math.Atan2(sag, ileri) : 0; geri = Math.Abs(yon) > (geri ? 1.65 : 1.8); if (geri && !yatik) hizli = false; yanG = g.silahli && dik;
            double sap = dik || p.yarali || geri || yatik ? 0 : havada || hzD ? sapK : yon; // havada gövde kalkıştaki yönünü korur
            double c = durus.com, yd = durus.Yerdelik; boyK = comel ? yd > 0 && !HareketHizi.Web ? 1 : c : yatik && !HareketHizi.Web ? c : 0; /* çömelikten yatarken ve yerden çömelmeye kalkarken gövde tam boy sayılmaz: merdiven altından atılmaz */ bool yat = yatik || yd > 0; yatK = yatik ? yd : 0; // kalkarken yer zaten denetlendiği için hemen tam boydur
            bool suda = C.Derin(P.x, P.z) > Su && P.y < -Su + .3;
            double hc = (nisan ? ComelNisan : ates ? ComelAtes : hizli ? bos ? ComelHizliBos : ComelHizli : bos ? ComelBos : ComelHiz) * (!geri && !dik ? 1 : 1 - .15 * Math.Min(1, Math.Abs(yon) / 1.571) - .07 * Math.Max(0, Math.Abs(yon) / 1.571 - 1));
            G.hiz = L < .05 ? 0 : k * yavas * (p.yarali ? Yarali : nisan ? Nisan : ates ? Ates : hizli ? bos ? HizliBos : HizliKosu : geri || dik ? bos ? GeriBos : GeriHiz : bos ? KosuBos : Kosu);
            if (c > 0 && !p.yarali && !suda) G.hiz += (Math.Min(G.hiz, L < .05 ? 0 : k * yavas * hc) - G.hiz) * c;
            // yerde: depar ayağa kaldırmaz, yalnız daha hızlı süründürür. Yatarken ve kalkarken gövde yer değiştirmez, hız yerdeliğe göre açılır
            if (yat && !p.yarali)
            {
                double s = L < .05 ? 0 : k * yavas * HareketHizi.Surun * DurusGecisi.SurunHizi(yon, hizli && !ates && !nisan) * (ates || nisan ? .7 : 1);
                if (yatik) G.hiz = s * HM.Kis((yd - .75) / .25, 0, 1); else G.hiz *= HM.Kis((.45 - yd) / .45, 0, 1);
                G.zipla = 0;
            }
            // zıplama: çöküş sürer, bitince gövde kalkar. Dururken basılınca ayaklar kalkışa kadar yerde kalır, joystick yönüne ayak değiştirmeden sıçrar
            araT = Math.Max(0, araT - dt); if (sertT > 0) { sertT = Math.Max(0, sertT - dt); G.hiz *= 1 - .7 * Math.Min(1, sertT / (ZSert * .6)); }
            if ((sure > 0 || bek > 0) && (p.yarali || comel || yatik || !S.yerde || S.dik || suda)) Birak();
            if (tusT > 0 && (tusT -= dt) > -dt && araT <= 0) { tusT = 0; if (!comel && !yatik && !p.yarali) Zipla(p); }
            if (bek > 0) { bek -= dt; if (c < .22) { bek = 0; Zipla(p); } else if (bek <= 0) bek = 0; }
            if (sure > 0)
            {
                hzT += dt; if (hzD) G.hiz = 0; hazir = Math.Min(1, hzT / sure);
                if (hzT >= sure)
                {
                    double t = Pay(P); bool d = hzD; Birak();
                    if (t >= .1)
                    {
                        G.zipla = t > .97 ? 5.2 : Math.Sqrt(28 * t);
                        if (d && L > .05) { double a = Math.Abs(HM.Sar(yon - sapK)), v = k * yavas * (a < 1.571 ? ZIleri + (ZYan - ZIleri) * a / 1.571 : ZYan + (ZGeri - ZYan) * (a - 1.571) / 1.571); G.it = true; G.itx = G.x * v; G.itz = G.z * v; }
                        sapK = HM.Sar(p.yaw + HM.PI - S.bak);
                    }
                }
            }
            // yatan gövde bakışa kendi hızıyla döner. Duvara değecekse kök kayar; dar yerde dönüş durur, titremez
            double hedefY = p.yaw + HM.PI - sap;
            if (yatik && !p.yarali)
            {
                if (kimY != p || !(yd > 0)) { gvd = S.BakVar ? S.bak : hedefY; dhiz = 0; kimY = p; }
                double f = HM.Sar(hedefY - gvd), m = Math.Abs(f);
                if (m > (L > .05 || ates || nisan ? .01 : .12) || Math.Abs(dhiz) > .05) donuk = true;
                if (m < .012) donuk = false;
                double h = donuk && yd > .9 ? HM.Isaret(f) * Math.Min(DurusGecisi.Donus, m * 6) : 0; dhiz += (h - dhiz) * (1 - Math.Exp(-dt / .06));
                double a = dhiz * dt; if (Math.Abs(a) > m && a * f > 0) a = f;
                if (a != 0)
                {
                    D2.Al(P); double it = YatIt(D2, gvd + a), d = HM.Boy(D2.x - P.x, D2.z - P.z);
                    if (it < .002) gvd = HM.Sar(gvd + a);
                    else { double son = D2.x, soz = D2.z; if (d < .05 && YatIt(D2, gvd + a) < .002) { P.x = son; P.z = soz; gvd = HM.Sar(gvd + a); } else dhiz = 0; }
                }
                hedefY = gvd; S.bak = gvd;
            }
            else { kimY = null; if (yd > .3) hedefY = S.BakVar ? S.bak : hedefY; }
            if (p.yarali) G.zipla = 0;
            hedef = G.hiz; S.hizliDon = dik; bool yerdeydi = S.yerde;
            S.Kare(P, G, dt, p.radius, hedefY); G.it = false;
            if (yerdeydi && !S.yerde && !S.kalkti) sapK = HM.Sar(p.yaw + HM.PI - S.bak);
            havada = !S.yerde; if (S.inis > 0) { araT = ZAra; if (S.inis >= InisSert) sertT = ZSert; }
            yer.Al(P);
            p.yerde = S.yerde; p.vy = S.vy; p.hiz = S.hiz; p.kosu = !comel && !yat && S.hiz > (p.kosu ? 2.6 : 3); p.suda = false;
            if (S.hiz > .05) { p.yonY = (-S.vx * si - S.vz * co) / S.hiz; p.yonX = (S.vx * co - S.vz * si) / S.hiz; }
            if (S.kalkti) O.Ses("zipla", .4);
            if (S.inis > 4) { if (S.inis > HasarEsik && !suda) O.Hasar(Math.Min(60, (S.inis - HasarEsik) * 9)); if (!suda) O.Ses(S.inis > 9 ? "inis_sert" : "inis", .55); }
            if (S.yerde && S.hiz > .6 && !comel && !yat && (adimT -= dt * (.7 + S.hiz * .36)) <= 0) { adimT = .92; O.Ayak(P, S.hiz); }
            YonYaz(p);
        }

        /// <summary>Yüzmeden dönüş: hız ve gövde yönü sürer.</summary>
        public void Devral(HareketGovde p, double vx, double vz, double yon, double simdi)
        {
            var P = p.pos; kim = p; sonT = simdi; Birak(); tir = null; S.Sifirla(); S.vx = vx; S.vz = vz; S.hiz = HM.Boy(vx, vz); S.bak = yon;
            double y0 = P.y; P.y = Math.Max(P.y, ZeminSu(P.x, P.z, P.y + .4)); if (!HareketHizi.Web) S.gorY = Math.Max(-.59, y0 - P.y); yer.Al(P); havada = false; // dipten doğrulan gövde yarım metre sıçramaz, yükselir
        }

        /// <summary>Yüzerken motorun bildiği yer güncel kalır.</summary>
        public void Yerlestir(HareketGovde p, double simdi)
        {
            kim = p; sonT = simdi; yer.Al(p.pos); S.yerde = true; S.gorY = S.inis = S.vy = 0; S.hiz = p.hiz; S.vx = S.vz = 0; S.bak = HM.Sar(p.yaw + HM.PI - p.legYaw); hedef = 0;
            if (tir != null || sure > 0) { tir = null; Birak(); }
        }

        /// <summary>Ağa giden durum adı (web/ali103.js A.durum): öteki istemciler animasyonu bundan ve konumdan çıkarır.</summary>
        public string Durum(HareketGovde p, bool silahSirtta)
        {
            if (p.yarali) return "Prone_Idle"; if (tir != null) return tir.klip;
            if (p.durus == 2) return S.hiz < .12 ? "Prone_Idle" : "Prone_Crawl_F";
            if (!S.yerde) return "Jump_Air";
            if (p.durus == 1) { if (S.hiz < .15) return "Crouch_Idle"; switch ("FFRBBBLF"[Math.Max(0, S.yon8)]) { case 'F': return "Crouch_Walk_F"; case 'R': return "Crouch_Walk_R"; case 'B': return "Crouch_Walk_B"; default: return "Crouch_Walk_L"; } }
            return S.hiz < .15 ? silahSirtta ? "Idle" : "Rifle_Hold" : p.kosu ? "Run_F" : "Walk_F";
        }
    }
}
