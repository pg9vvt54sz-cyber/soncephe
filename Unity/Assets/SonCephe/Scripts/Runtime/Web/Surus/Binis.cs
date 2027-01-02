using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Binme, inme, koltuk ve araç silahı kuralları (web/arac.js yakin, in, kilitli, silahli; hava51.js atla). Yetki her zaman sunucudadır.</summary>
    public static class Binis
    {
        public const double Erisim = 1.9, YukFark = 2.2;
        /// <summary>Gövdesine 1,9 m'den yakın en yakın sağlam araç; yoksa null.</summary>
        public static AracDurum Yakin(List<AracDurum> L, Nokta p)
        {
            AracDurum en = null; double d = 1e9; for (int i = 0; i < L.Count; i++) { var v = L[i]; if (v == null || v.bozuk || v.patladi || Math.Abs(v.pos.y - p.y) > YukFark) continue; double q = Uzaklik(v, p.x, p.z); if (q < Erisim && q < d) { d = q; en = v; } }
            return en;
        }
        public static double Uzaklik(AracDurum v, double x, double z) { double dx = x - v.pos.x, dz = z - v.pos.z, s = Math.Sin(v.yaw), c = Math.Cos(v.yaw); return HM.Boy(Math.Max(0, Math.Abs(dx * c - dz * s) - v.olcu.hx), Math.Max(0, Math.Abs(dx * s + dz * c) - v.olcu.hz)); }

        public static bool Sofor(AracDurum v, int koltuk) => v != null && !(koltuk > 0);
        /// <summary>Kendi silahını kullanamayan: şoför, topçu, hava aracındaki ve taramalı tanktaki herkes.</summary>
        public static bool Kilitli(AracDurum v, int koltuk) => v != null && (koltuk <= 0 || v.Hava || v.bil.makineli || koltuk == 1 && v.TopVar);
        public static bool Silahli(AracDurum v, int koltuk) => v != null && koltuk > 0 && !Kilitli(v, koltuk);
        /// <summary>Kapalı araçta (zırhlı, kamyon kabini) oturan dışarıdan çizilmez; kasada ve arkada açıkta oturan, sarkan ve binmekte olan çizilir.</summary>
        public static bool Gorunur(AracDurum v, int koltuk, double sark, double binme)
        {
            if (v == null || binme > .15 || sark > .3 || v.bil.makineli && koltuk == 1 && !v.bozuk) return true; var K = v.bil.koltuk; int s = koltuk >= 0 && koltuk < K.Length ? koltuk : 0; return !(v.bil.kapali && K[s].sark != 3 || s < v.olcu.gizli.Length && v.olcu.gizli[s]);
        }

        /// <summary>
        /// İnilecek yer: önce kendi yanı, sonra öteki yan, arka, ön, kendi yanının uzağı; 30 cm'den çok itilmeyen ilk yer seçilir, hiçbiri değilse son denenen yerin itilmiş hâli.
        /// </summary>
        public static void InisYeri(ISurusDunyasi d, AracDurum v, int koltuk, Nokta o, double geri = 0)
        {
            var K = v.bil.koltuk; var k = K[koltuk >= 0 && koltuk < K.Length ? koltuk : 0]; double kx = -SurusVeri.Tam(k.yer.x), kz = SurusVeri.Tam(k.yer.z), s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), y = v.pos.y, hx = v.olcu.hx, hz = v.olcu.hz; int yan = kx >= 0 ? 1 : -1; if (!SurusYardim.Web && AcikYer(d, v, yan, kz - geri, hx, hz, o)) return;
            for (int i = 0; i < 5; i++)
            {
                double dx = i == 0 ? yan * (hx + .65) : i == 1 ? -yan * (hx + .65) : i == 4 ? yan * (hx + 1.4) : 0, dz = i < 2 ? kz - geri : i == 2 ? -hz - .8 : i == 3 ? hz + .8 : 0; o.x = v.pos.x + dx * c + dz * s; o.y = y; o.z = v.pos.z - dx * s + dz * c; double x = o.x, z = o.z; d.Carp(o, .4, y, null); if (HM.Boy(o.x - x, o.z - z) < .3) break;
            }
            o.y = d.Zemin(o.x, o.z, y + .6);
        }
        // Araçla arasında duvar olmayan, ayakta durulabilen, yerden çok yüksekte ya da çukurda kalmayan ilk yer: ince duvarın öte yanına inilmez.
        static bool AcikYer(ISurusDunyasi d, AracDurum v, int yan, double kz, double hx, double hz, Nokta o)
        {
            double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), y = v.pos.y; for (int i = 0; i < 14; i++)
            {
                double u = i < 4 ? .65 : i < 8 ? 1.1 : 2, dx, dz; int q = i < 8 ? i % 4 : i - 8; if (q == 0) { dx = yan * (hx + u); dz = kz; } else if (q == 1) { dx = -yan * (hx + u); dz = kz; } else if (q == 2) { dx = 0; dz = -hz - u; } else if (q == 3) { dx = 0; dz = hz + u; } else { dx = yan * (hx + 1); dz = q == 4 ? -hz - 1 : hz + 1; }
                double x = v.pos.x + dx * c + dz * s, z = v.pos.z - dx * s + dz * c, g = d.Zemin(x, z, y + .6); if (Math.Abs(g - y) > 1.2) continue; o.x = x; o.y = g; o.z = z; d.Carp(o, .36, g, null); if (HM.Boy(o.x - x, o.z - z) > .12) continue;
                double L = HM.Boy(x - v.pos.x, z - v.pos.z); if (d.Isin(v.pos.x, y + 1.2, v.pos.z, (x - v.pos.x) / L, (g - y) / L, (z - v.pos.z) / L, L) < L - .05) continue; o.y = d.Zemin(o.x, o.z, g + .3); return true;
            }
            return false;
        }
        /// <summary>Hızlı giden araçtan inmenin hasarı: 9 m/sn'nin üstünde her m/sn 3 can, en çok 55.</summary>
        public static double InisHasari(double hiz) { hiz = Math.Abs(hiz); return hiz > 9 ? Math.Min(55, (hiz - 9) * 3) : 0; }
        /// <summary>Uçan araçtan atlama: 5 m'den yüksekse yanından çıkılır. Atlama hızı yarı uçuş hızı, en çok 24 m/sn.</summary>
        public static bool HavadanAtla(HavaSurus h, AracDurum v, int koltuk, Nokta yer, Nokta hiz)
        {
            if (h.Yukseklik(v) < 5) return false; double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw); var K = v.bil.koltuk; float kx = -K[koltuk >= 0 && koltuk < K.Length ? koltuk : 0].yer.x; int y = (kx == 0f ? 1 : kx) >= 0 ? 1 : -1; yer.x = v.pos.x + c * y * 3.2; yer.y = v.pos.y - .6; yer.z = v.pos.z - s * y * 3.2;
            double hx = (v.vx != 0 ? v.vx : s * v.speed) * .5, hz = (v.vz != 0 ? v.vz : c * v.speed) * .5, l = HM.Boy(hx, hz), k = l > 24 ? 24 / l : 1; hiz.x = hx * k; hiz.y = 0; hiz.z = hz * k; return true;
        }
        /// <summary>Binince görünen kısa bilgi (arac.js bindi, hava51.js ipucu).</summary>
        public static string Ipucu(AracDurum v, int s, bool dokunma)
        {
            if (v.bil.makineli) return s == 0 ? dokunma ? "Şoförsün: sen sür, yanındaki ateş etsin · sarı asker düğmesi: taramalıya geç" : "W/S gaz · A/D dönüş · X koltuk (taramalı) · F in" : s == 1 ? dokunma ? "Taramalı: baktığın yere döner · ATEŞ · NİŞAN gez-arpacık" : "Taramalı: fareyle döner · sol tık ateş · sağ tık nişan · X koltuk · F in" : "İçeridesin: zırh seni korur";
            if (v.Siper) return s == 0 ? dokunma ? "Paletler: sol ileri / geri, sağ yerinde dönüş · ATEŞ top · NİŞAN dürbün" : "W/S gaz · A/D yerinde dönüş · sol tık top · sağ tık dürbün · X koltuk · F in" : s == 1 ? dokunma ? "Topçu: baktığın yere kule döner · ATEŞ top · NİŞAN dürbün" : "Topçu: fareyle kule döner · sol tık top · sağ tık dürbün · X koltuk · F in" : "Tankın üstündesin, açıktasın · ateş edebilirsin";
            if (v.Hava || s == 1 && v.TopVar) return v.bil.jet ? (dokunma ? "Joystick ileri: gaz · hızlanınca YÜKSEL · bakış: dön · ATEŞ makineli · BOMBA" : "W gaz · hızlanınca Boşluk ile kalk · C alçal · fare dön · sol tık makineli · B bomba") : !v.Hava ? "Topçu · bakış yönüne kule döner, ATEŞ topu atar" : s > 0 ? (v.bil.hava == 1 && s == 1 ? "Topçu · burundaki makineli sende" : "Yolcu · havada İN: paraşütle atlarsın") : v.bil.hava == 1 ? (dokunma ? "YÜKSEL ile kalk · joystick: git · bakış: dön" : "Boşluk yüksel · C / Shift alçal · WASD git · fare dön · F in") : dokunma ? "Joystick ileri: gaz · hızlanınca YÜKSEL ile kalk · bakış: dön" : "W gaz · S yavaşla · hızlanınca Boşluk ile kalk · C alçal · fare dön";
            return s > 0 ? "Yolcu · ateş edince camdan sarkarsın" : dokunma ? "Sol: ileri / geri · Sağ: dön" : "W/S gaz · A/D dön · Shift turbo · Boşluk el freni · N iyileş · F in · V kamera · X koltuk";
        }
        /// <summary>Koltuk değişince görünen yazı (arac.js koltukOl).</summary>
        public static string KoltukYazisi(AracDurum v, int s) => s == 1 && v.bil.makineli ? "Taramalının başındasın" : s == 1 && (v.TopVar || v.bil.hava == 1) ? "Topçu koltuğu" : s > 0 ? "Yolcu koltuğu " + s : v.Hava ? "Pilot koltuğu" : "Şoför koltuğu";
        /// <summary>Sunucunun binmeyi reddetme nedeni (arac.js sonuc).</summary>
        public static string RetYazisi(string neden) => neden == "yakit" ? "Benzin yok" : neden == "kale" ? "Önce karargâhı ele geçirin · yalnız tutan takım ve ortakları biner" : neden == "dolu" ? "Boş koltuk yok" : "Bu araç dolu ya da uzakta";
    }

    /// <summary>
    /// Yolcunun camdan sarkması (arac.js disT, sark): ateş, nişan ve şarjörde 2,2 sn dışarıda kalır. Savaş kolu ateşten önce AtesHazir'a bakar.
    /// </summary>
    public sealed class YolcuSarkma
    {
        public double disT, sark;
        public void Adim(double dt, bool yolcuSilahli, bool ates, bool nisan, bool dolduruyor, bool silahElde)
        {
            if (!yolcuSilahli) disT = 0; else { if ((ates || nisan || dolduruyor) && silahElde) disT = 2.2; else if (disT > 0) disT -= dt; if (!silahElde && !ates) disT = 0; }
            double h = disT > 0 ? 1 : 0; sark += (h - sark) * Math.Min(1, dt * 9); if (Math.Abs(h - sark) < .01) sark = h;
        }
        public bool Disari => disT > 0; public bool AtesHazir => sark > .8;
    }

    /// <summary>
    /// Uzaktaki yolcu sarkıyor mu. Oturuş klibi gelmese de (1.1.2027 öncesi sürümler yolcudayken ayakta duruşu bildirir) nişan, ateş ya da şarjör yokken koltukta oturur.
    /// </summary>
    public struct UzakSarkma
    {
        int _atis; bool _var; double _t;
        public bool Kare(double dt, bool oturusKlibi, bool nisan, bool sarjor, int atis)
        {
            bool at = _var && atis != _atis; _var = true; _atis = atis; if (at || nisan || sarjor) _t = 2.2; else if (_t > 0) _t -= dt; if (oturusKlibi) _t = 0; return _t > 0;
        }
        public void Sifirla() { _var = false; _t = 0; }
    }
}
