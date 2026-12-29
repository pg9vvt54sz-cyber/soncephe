using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>Göz düğmesi, birinci şahıs (web/gozbak.js): yalnız kamera döner; bırakınca kısa yoldan öne gelir. Üçüncü şahısta KameraMotoru kendi serbest bakışını yapar.</summary>
    public sealed class GozBakis
    {
        public const double Sinir = 2.9; public bool tut; public double y, p; public bool Acik => y != 0 || p != 0;
        public void Bas() { y = HM.Sar(y); tut = true; } public void Birak() { tut = false; y = HM.Sar(y); } public void Sifirla() { tut = false; y = p = 0; }
        public void Cevir(double dyaw, double dpitch, double egim) { y = HM.Kis(y + dyaw, -Sinir, Sinir); p = HM.Kis(egim + p + dpitch, -1.2, 1) - egim; }
        public void Kare(double dt) { if (tut || y == 0 && p == 0) return; double e = Math.Exp(-dt * 13); y = Math.Abs(y) < .004 ? 0 : y * e; p = Math.Abs(p) < .004 ? 0 : p * e; }
    }

    /// <summary>Oyunun o anki hâli: hassasiyet ve düğme kuralları bunlara bakar. SilahGorunum ve oyun durumu doldurur.</summary>
    public struct KontrolBaglam
    {
        /// <summary>oyunda: maç sürüyor, menü kapalı · yaya, havada, aracta · fpp birinci şahıs · elDurbunu el dürbünü açık.</summary>
        public bool oyunda, yaya, havada, aracta, fpp, elDurbunu;
        /// <summary>silahElde: ateşli silah elde (sırtta, bıçak ya da boş değil) · optikAcik: dürbün görüntüsü geldi · yavasla: yardımcı nişan hedefin üstünde (isabet.js yavaslat).</summary>
        public bool silahElde, optikAcik, yavasla;
        /// <summary>Takılı dürbünün web adı (demir, kirmizi, yan, x2…x8) · fovOran: anlık/taban görüş açısı · buyutmeOran: 6x/8x kısılınca en çok/anlık büyütme.</summary>
        public string durbun; public double fovOran, buyutmeOran, aracDuyar;
    }

    /// <summary>
    /// Girdiyi oyuncuya bağlar (game.js look, ATS, adsOn, egilBas, gozBas, otoKos, bindTouch, onMotion): ateş kilidi, nişan ve eğilme biçimleri, serbest bakış, hassasiyetler, jiroskop. Ekran bilmez.
    /// Aynı anda hareket, ateş, nişan ve bakış çalışır; hiçbiri ötekini kesmez.
    /// </summary>
    public sealed class KontrolMantigi
    {
        public const double Dokunma = .0048, Fare = .0022, Yavas = .62, FppAsagi = -1.2, FppYukari = 1, KarmaSure = .26;
        public readonly KontrolAyari ayar; public readonly DokunmaMotoru dokunma; public readonly OyuncuMantigi oyuncu; public readonly KameraMotoru kamera; public readonly GozBakis goz = new GozBakis(); public KontrolBaglam b;
        double _simdi, _nisT0 = -1, _nisKilit; bool _fire, _bek, _bu; bool _nisTus;

        /// <summary>Nişan isteği açık mı · gerçekten nişan alınıyor mu (adsOn).</summary>
        public bool nisanIstek; public bool Nisan => nisanIstek && b.silahElde && oyuncu.p.yasiyor && b.oyunda && !b.havada;
        /// <summary>Ateş basılı. Kısa dokunuş da en az bir kare görünür.</summary>
        public bool Ates => _fire;
        /// <summary>Oyunun öteki düğmeleri: bReload, bKnife, bUse, bAct, bDur, bElD, bJest, bBag, sMed, sNade, s1…; web kimliğiyle.</summary>
        public event Action<string> Dugme, DugmeBirak; public event Action KameraDegis;

        public KontrolMantigi(KontrolAyari a, OyuncuMantigi o, KameraMotoru k, DokunmaMotoru d)
        {
            ayar = a; oyuncu = o; kamera = k; dokunma = d; d.Bas += Bas; d.Birak += Birak; d.Dokun += Dokun; d.Bak += (x, y, t) => Bak(x, y, Dokunma, t); o.EgilNisan += v => { if (v) nisanIstek = true; else NisanBirak(); }; Uygula();
        }
        /// <summary>Ayarlar değişince.</summary>
        public void Uygula()
        {
            dokunma.tur = ayar.joyTur; dokunma.olu = KontrolAyari.JoyOlu; dokunma.nisanKamera = ayar.nisKam; dokunma.egilKamera = ayar.egKam; oyuncu.egMod = ayar.egMod; oyuncu.egilNisanAl = ayar.leanAds; oyuncu.dikiz = ayar.dikiz; oyuncu.tirmanAcik = ayar.tirman;
        }

        public void NisanBirak() { nisanIstek = false; _nisT0 = -1; }
        /// <summary>Araçtan inince: basılı kalan parmaklar ateş ve nişan açmaz (0,45 sn), her şey bırakılır.</summary>
        public void Birakti() { _nisKilit = _simdi + .45; _fire = _bek = false; NisanBirak(); GozBirak(); }

        // ---- düğmeler
        public void AtesBas() { _fire = true; _bu = true; _bek = false; }
        public void AtesBirak() { if (_bu) _bek = true; else _fire = false; }
        public void NisanBas()
        {
            if (!b.aracta && _simdi < _nisKilit) return; _nisT0 = ayar.aimMode == "karma" && !nisanIstek ? _simdi : -1; nisanIstek = ayar.aimMode == "tut" || !nisanIstek;
        }
        public void NisanKalk() { if (ayar.aimMode == "tut" || _nisT0 >= 0 && _simdi - _nisT0 > KarmaSure) nisanIstek = false; }
        public void GozBas() { if (!b.oyunda || b.elDurbunu || Nisan || !ayar.gozB || !oyuncu.p.yasiyor) return; if (UcuncuSahis) kamera.tut = true; else goz.Bas(); }
        public void GozBirak() { goz.Birak(); if (kamera.tut) kamera.Birak(); }
        /// <summary>Kamera şu an KameraMotoru'nda mı (yaya, düşüş, paraşüt; üçüncü şahıs).</summary>
        public bool UcuncuSahis => !b.fpp && !b.aracta;
        /// <summary>KOŞ: açık kalan nişan kapanır, ağır yürüyüşte takılmaz.</summary>
        public void Kos() { if (!oyuncu.p.yasiyor || oyuncu.p.yarali) return; if (nisanIstek) { NisanBirak(); if (dokunma.cubuk.kos && dokunma.CubukTutuk) return; } dokunma.Kos(); }

        static bool Tutulan(string d) => d[0] == 'a' || d == "hvYuk" || d == "hvAl" || d == "hvBom" || d == "bTar"; // araç düğmeleri: basış ve bırakış ayrı bildirilir
        void Bas(string d)
        {
            if (d == "fire") { if (_simdi >= _nisKilit || b.aracta) AtesBas(); }
            else if (d == "bAim") NisanBas(); else if (d == "bLeanL" || d == "bLeanR") oyuncu.EgilBas(d == "bLeanL" ? -1 : 1, nisanIstek, b.silahElde); else if (d == "bGoz") GozBas(); else if (Tutulan(d) || d == "bMic") { if (Dugme != null) Dugme(d); }
        }
        void Birak(string d)
        {
            if (d == "fire") AtesBirak(); else if (d == "bAim") NisanKalk(); else if (d == "bLeanL" || d == "bLeanR") oyuncu.EgilBirak(d == "bLeanL" ? -1 : 1); else if (d == "bGoz") GozBirak(); else if (DugmeBirak != null) DugmeBirak(d);
        }
        /// <summary>Dokunulan düğme ya da eşleşen tuş.</summary>
        public void Dokun(string d)
        {
            if (!b.oyunda) return;
            switch (d)
            {
                case "bJump": case "bChute": oyuncu.Zipla(); break;
                case "bCrouch": oyuncu.DurusDugmesi(1); break;
                case "bProne": oyuncu.DurusDugmesi(2); break;
                case "bKos": Kos(); break;
                case "bCam": if (KameraDegis != null) KameraDegis(); break;
                default: if (!Tutulan(d) && Dugme != null) Dugme(d); break; // araç düğmeleri Bas ile bildirildi
            }
        }
        /// <summary>Klavye/fare sağ tuş: basılı tutulur.</summary>
        public void NisanTus(bool basili) { if (basili == _nisTus) return; _nisTus = basili; nisanIstek = basili; }

        // ---- bakış
        public double HassasSimdi => ayar.hassas.Simdi(b.elDurbunu, b.optikAcik, b.durbun, _fire, b.fpp, b.fovOran <= 0 ? 1 : b.fovOran) * (b.aracta && b.aracDuyar > 0 && !b.elDurbunu && !b.optikAcik ? b.aracDuyar : 1);

        /// <summary>game.js look. dx, dy: px (y aşağı); k: Dokunma ya da Fare × fareHiz; tutulan: parmağın tuttuğu düğme.</summary>
        public void Bak(double dx, double dy, double k, string tutulan)
        {
            if (!b.oyunda) return; double s = HassasSimdi * k * (b.yavasla && ayar.aimAssist ? Yavas : 1), y = -dx, d = -dy * ayar.hassas.dikey * (ayar.hassas.ters ? -1 : 1); var p = oyuncu.p;
            if (UcuncuSahis)
            {   // serbest bakışta ateş parmağı dışındaki bütün parmaklar yalnız kamerayı çevirir: karakterin yönü değişmez
                if (kamera.tut && tutulan != "fire") { double g = ayar.hassas.sx[0, 0] / 100 * k * 1.15; kamera.SerbestBak(y * g, d * g, p.pitch); return; }
                KameraMotoru.Bak(p, y * s, d * s); return;
            }
            if (goz.tut && (tutulan == "bGoz" || tutulan == "fare")) { double g = ayar.hassas.sx[b.fpp ? 1 : 0, 0] / 100 * k * 1.3; goz.Cevir(y * g, d * g, p.pitch); return; }
            p.yaw += y * s; p.pitch = HM.Kis(p.pitch + d * s, FppAsagi, FppYukari);
        }

        /// <summary>Jiroskop şu an kamerayı çeviriyor mu.</summary>
        public bool JiroAcik => b.oyunda && !b.aracta && (ayar.gyroMode == "her" || ayar.gyroMode == "nisan" && (Nisan || b.elDurbunu || b.havada));
        /// <summary>yaw, pitch: JiroskopMotoru çıktısı (derece/sn).</summary>
        public void Jiro(double yaw, double pitch, double dt)
        {
            if (!JiroAcik) return; double k = ayar.hassas.Jiro(b.elDurbunu, b.optikAcik, b.durbun, b.fpp, b.buyutmeOran) * dt; var p = oyuncu.p;
            p.yaw += yaw * k * (ayar.hassas.jiroTersX ? -1 : 1); p.pitch = HM.Kis(p.pitch + pitch * k * (ayar.hassas.jiroTersY ? -1 : 1), FppAsagi, FppYukari);
        }

        // ---- kare
        /// <summary>Karenin başında: o karenin oyuncu girdisini doldurur. tusX/tusY ve tusDepar klavyeden.</summary>
        public void Kare(double dt, double simdi, double tusX, double tusY, bool tusDepar, ref OyuncuGirdi g)
        {
            _simdi = simdi; goz.Kare(dt); if (kamera.tut && (Nisan || b.elDurbunu || b.fpp)) kamera.Birak(); if (goz.tut && Nisan) goz.Birak(); if (!oyuncu.p.yasiyor || oyuncu.p.suda) NisanBirak();
            dokunma.KipYap(!b.oyunda ? CubukKipi.Kapali : b.havada || b.aracta ? CubukKipi.Hava : CubukKipi.Yaya); var c = dokunma.cubuk;
            g.cubukX = b.aracta ? 0 : c.x; g.cubukY = b.aracta ? 0 : c.y; g.tusX = b.aracta ? 0 : tusX; g.tusY = b.aracta ? 0 : tusY; if (c.kilit && (tusX != 0 || tusY != 0)) c.Sifirla(); g.depar = tusDepar || c.depar; g.ates = _fire; g.nisan = Nisan;
            g.inTus = dokunma.Basili("bCrouch") || dokunma.Basili("bProne"); g.cikTus = dokunma.Basili("bJump");
        }
        /// <summary>Karenin sonunda (silah ateşi gördükten sonra): kısa dokunuşun bırakılması işlenir.</summary>
        public void KareSonu() { if (_bek) { _bek = false; _fire = false; } _bu = false; }
    }
}
