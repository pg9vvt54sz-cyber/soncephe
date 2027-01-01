using System;
using System.Collections.Generic;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Üstünden geçilebilen küçük taş (game.js SEHIR.taslar): yeri, yarıçapı, üst ve alt yüksekliği.</summary>
    public struct SurusTasi { public double x, z, r, ust, alt; public SurusTasi(double x, double z, double r, double ust, double alt) { this.x = x; this.z = z; this.r = r; this.ust = ust; this.alt = alt; } }

    /// <summary>
    /// Sürüşün dünyaya sorduğu her şey, web koordinatında (game.js: groundAt, boxTopAt, collide, rayBoxes, SEHIR).
    /// SurusDunyasi bunu hareket kolunun IHareketDunyasi'sinden ve haritadan kurar; sınama kendi kutu dünyasını verir.
    /// </summary>
    public interface ISurusDunyasi
    {
        /// <summary>y + 0,45'ten yüksek olmayan en üst zemin (toprak, döşeme, rampa).</summary>
        double Zemin(double x, double z, double y);
        /// <summary>y + 0,45'ten yüksek olmayan kutu üstü; yoksa −99 ya da −1.</summary>
        double KutuUstu(double x, double z, double y);
        /// <summary>r yarıçaplı daireyi engellerden ve öteki araçlardan çıkarır.</summary>
        void Carp(Nokta p, double r, double y, AracDurum haric);
        void Taslar(double x, double z, double r, List<SurusTasi> L);
        /// <summary>İlk engele uzaklık; engel yoksa en.</summary>
        double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en);
        double Derin(double x, double z);
        /// <summary>Haritanın yarı genişliği ve yarı boyu (HALF, HALFZ).</summary>
        double SinirX { get; }
        double SinirZ { get; }
        /// <summary>Harita çizgisinin ne kadar dışında (m); içeride eksi.</summary>
        double Disari(double x, double z);
        /// <summary>Harita çizgisinin dışındaysa noktayı içeri taşır ve true döner.</summary>
        bool Icte(Nokta p);
    }

    /// <summary>Sürüşün dışarıya bildirdikleri. Sınamada boş bırakılabilir.</summary>
    public interface ISurusOlay
    {
        void Ses(string ad, double x, double y, double z, double ses, double perde, double menzil);
        void Sars(double siddet, double sure);
        void Yazi(string yazi, double sure);
        /// <summary>Çarpma hasarı: çevrim içinde sunucuya {k:'ac'}, çevrim dışında yerelde düşer.</summary>
        void CarpmaHasari(AracDurum v, int miktar);
        /// <summary>Turbo açıldı ya da kapandı ({k:'tur'}).</summary>
        void Turbo(AracDurum v, bool acik);
        /// <summary>Depo boşaldı: sürücü iner.</summary>
        void YakitBitti(AracDurum v);
        /// <summary>Araç bu hızla giderken önündeki canlıları ezer.</summary>
        void Ez(AracDurum v, double sin, double cos);
    }

    /// <summary>Sürücünün bu karedeki isteği. x: sağ +1, y: ileri +1, u: yüksel +1 (hava).</summary>
    public struct SurusGirdi { public double x, y, u; public bool fren; public SurusGirdi(double x, double y, bool fren = false, double u = 0) { this.x = x; this.y = y; this.fren = fren; this.u = u; } }

    /// <summary>Aracın değişen her şeyi (arac.js Vehicle). Konum, hız ve açılar web'in sağ el uzayında; yaw: ileri = (sin, cos).</summary>
    public sealed class AracDurum
    {
        public int no = -1; public string ad, gor;
        /// <summary>Sürüş değerleri (aracın kendisi) ve görünümün değerleri. Ölçüler görünümden gelir.</summary>
        public AracBilgi sur, bil; public SurusOlcu olcu;
        /// <summary>Sürüş sayıları (T0 ve DIREK); enHiz: görünümün en yüksek hızı (v.max, ses ve kamera için).</summary>
        public double max = 27, ivme = 5.2, fren = 12, enHiz = 27, turboHiz, turboIvme; public double[] direk = { .80, .21, .8, 17, 18, 25, 15 };
        public readonly Nokta pos = new Nokta(); public readonly SikismaDurumu sik = new SikismaDurumu();
        public double yaw, vx, vy, vz, yawV, speed, dir, aci, can = 1000, canM = 1000;
        /// <summary>Depo %; −1: yakıtsız çalışan araç.</summary>
        public double yakit = -1;
        public bool bozuk, patladi, havada, alcak, kon = true, tur, turU, dolu;
        /// <summary>Patlak lastikler: bit sırası teker sırası.</summary>
        public int las; public double lasY, lasX, lasZ, lasU;
        // gövde: zx/zz zemin eğimi, x/z yaylanma
        public double egX, egZ, egVx, egVz, zx, zz, ivm, havaT, yH, crT, frT, carT, simit;
        public double[] tekSus = new double[8], tekDon = new double[8];
        public double yaw0 = double.NaN, f0 = double.NaN; // uzak araç
        // hava
        public double rot, pi, ro, gaz, zp, zr, zk, yzS, tkS, tkT, suT, hizU = double.NaN, rotorAci, kuyrukAci, pervaneAci;
        // tank
        public double guc, ezT; public readonly double[] palet = new double[2], paletV = new double[2];
        // silah: kule yönü, namlu açısı, geri tepme (1→0), mermi, doldurma bitişi (ms)
        public double ky, kp, geri; public int mermi = -1; public double dolum; public int namlu;
        public double kyH = double.NaN, kpH, kT = -1e9;
        // motor sesi
        public int vites; public double vitesT, devir, yuk, gz, sh = double.NaN;
        // kasa pozu (Goruntu yazar)
        public double kasaRx, kasaRz, kasaY, yatRx, yatRz, gidonAci;

        /// <summary>Görünüm değişince (aynı sınıfta) ölçüler değişir, sürüş değerleri değişmez.</summary>
        public void Kur(string arac, string gorunum)
        {
            ad = arac; sur = AracVeri.Bul(arac); bil = AracVeri.Bul(string.IsNullOrEmpty(gorunum) ? arac : gorunum) ?? sur; gor = bil != null ? bil.id : arac; olcu = SurusVeri.Bul(gor) ?? SurusVeri.Bul(arac) ?? SurusOlcu.Bilgiden(bil);
            if (sur != null) { max = SurusVeri.Tam(sur.max); ivme = SurusVeri.Tam(sur.ivme); fren = SurusVeri.Tam(sur.fren); if (sur.direk.dur > 0) { var q = sur.direk; direk = new[] { SurusVeri.Tam(q.dur), SurusVeri.Tam(q.son), SurusVeri.Tam(q.egri), SurusVeri.Tam(q.kir), SurusVeri.Tam(q.topla), SurusVeri.Tam(q.yanIvme), SurusVeri.Tam(q.yanTut) }; } }
            enHiz = bil != null && bil.max > 0 ? SurusVeri.Tam(bil.max) : max; turboHiz = Araba ? 1.10 : KaraSurus.TurboHiz; turboIvme = Araba ? 1.35 : KaraSurus.TurboIvme; if (SurusHizi.Al(this, out var hz)) { max = enHiz = hz.max; ivme = hz.ivme; turboHiz = hz.turbo; turboIvme = hz.turboIvme; }
            canM = sur != null && sur.can > 0 ? sur.can : 1000; int n = Math.Max(8, olcu.tek.Length); if (tekSus.Length < n) { tekSus = new double[n]; tekDon = new double[n]; }
        }
        /// <summary>Yeniden gelen araç temiz kurulur (arac56.js yeni).</summary>
        public void Sifirla(double x, double y, double z, double yon)
        {
            sik.Sifirla(x, z); pos.x = x; pos.y = y; pos.z = z; yaw = yon; vx = vy = vz = yawV = speed = dir = aci = 0; can = canM; bozuk = patladi = havada = alcak = tur = turU = dolu = false; kon = true; las = 0; lasY = lasX = lasZ = lasU = 0; egX = egZ = egVx = egVz = zx = zz = ivm = havaT = yH = crT = frT = carT = simit = 0; yaw0 = f0 = hizU = kyH = sh = double.NaN;
            rot = pi = ro = gaz = zp = zr = zk = yzS = tkS = tkT = suT = guc = ezT = ky = kp = geri = dolum = 0; mermi = -1; vites = 0; vitesT = devir = yuk = gz = 0; Array.Clear(tekSus, 0, tekSus.Length); if (sur != null && sur.yakitli) yakit = 100;
            if (sur != null && sur.hava == 2) pi = HavaSurus.Ucus(this).yp;
        }
        public bool Hava => bil != null && bil.hava > 0; public bool Siper => bil != null && bil.siper; public bool Motor => bil != null && bil.tip == "motor"; public bool Araba => bil != null && bil.tip == "araba"; public bool Agir => bil != null && bil.tip == "agir";
        public double Olcek => olcu.olcek;
        /// <summary>Kasanın kökten yüksekliği (arac.js adaOto): otomobilde 0,085 m (ölçeksiz).</summary>
        public double KasaPay => Araba ? .085 : 0;
        /// <summary>Topu ya da taramalısı olan araç.</summary>
        public bool TopVar => olcu.kuleTop || bil != null && bil.makineli;
    }

    /// <summary>Modelden ölçülmüş sayılar (Veri/surus.json; is_surus.mjs). Uzay: web kökü; tek[i] = {x, y, z ölçeksiz, r ölçekli}.</summary>
    public sealed class SurusOlcu
    {
        public double len, wid, hgt, hx, hz, taban, alt, isinY, yb, yt, yuk, olcek = 1, kuleDin; public double[][] tek = Array.Empty<double[]>(), ucu = Array.Empty<double[]>(); public double[] yon = Array.Empty<double>(), goz, gozA, kuleG, kuleP, kuleUc; public bool[] gizli = Array.Empty<bool>(); public bool kuleTop, kok, tavan;
        /// <summary>Oturuş (arac.js ARACLAR): motosiklette tutacakların gidondaki yeri, şoförün öne eğilmesi (3. ve 1. şahıs), koltuğun geriye yatması, direksiyonun yarıçapı.</summary>
        public double[][] el = Array.Empty<double[]>(); public double one, onF = double.NaN, yat, simitR;
        /// <summary>Ölçüsü dökülmemiş araç (modeli yoksa) tablodaki değerlerle kurulur.</summary>
        public static SurusOlcu Bilgiden(AracBilgi b) => b == null ? new SurusOlcu { len = 4.4, wid = 1.7, hgt = 1.5, hx = .8, hz = 2.1, taban = 2.5, alt = .2 } : new SurusOlcu { len = b.boy, wid = b.en, hgt = b.yuk, hx = b.yariEn, hz = b.yariBoy, taban = b.taban, alt = .2, olcek = b.olcek, yon = new double[b.koltuk.Length], gizli = new bool[b.koltuk.Length] };
    }
}
