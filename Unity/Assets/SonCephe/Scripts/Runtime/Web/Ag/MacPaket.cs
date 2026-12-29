using System;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    public enum MacYeri : byte { Bekleme, Ucak, Hava, Yer }

    /// <summary>
    /// Yerel oyuncunun o anki durumu, Unity eksenlerinde. Oyun her kare doldurur; gönderim sıklığına <see cref="Mac"/> karar verir.
    /// Araç kullanan oyuncunun konumu ve yönü aracın konumu ve yönüdür (web/mac.js gonder).
    /// </summary>
    public struct YerelDurum
    {
        public MacYeri Yer;
        public Vector3 Konum;
        /// <summary>Bakılan yön (araç kullanırken aracın önü): Unity y açısı, derece; 0 iken +Z'ye bakar.</summary>
        public float Yon;
        /// <summary>Bakış yüksekliği: derece, yukarı artı.</summary>
        public float Egim;
        /// <summary>Bakış yönünün bacaklara göre farkı, derece: gövde kökünün yönü Yon - BacakYonu olur (web'deki legYaw).</summary>
        public float BacakYonu;
        /// <summary>Oynayan klip (<see cref="AgTablo.KlipNo"/>); sürücüde kendiliğinden Vehicle_Driver olur.</summary>
        public int Klip;
        /// <summary><see cref="AgTablo.SilahNo"/>; eli boşsa -1.</summary>
        public int Silah;
        /// <summary>Maç boyunca artan atış sayısı: ötekiler farktan namlu ateşini oynatır.</summary>
        public int AtisSayisi;
        public bool Lamba, Nisan, Parasut, GeceGorusu, Susturucu, SilahSirtta, BicakElde, YumrukModu, BombaElde;
        /// <summary>Şarjör değişimi: 0 yok, 0-1 ilerleme.</summary>
        public float SarjorIlerleme;
        public bool SarjorSuruyor, SarjorBostu;
        /// <summary>Dürbün kodu, web/durbun.js kodu(): 0-15.</summary>
        public int Durbun;
        /// <summary>-1 sola, 0, 1 sağa eğilme.</summary>
        public int Egilme;
        /// <summary>Bindiği aracın numarası; yaya ise -1.</summary>
        public int Arac;
        public bool Surucu;
        /// <summary>Aracın ileri hızı (m/sn).</summary>
        public float AracHizi;
        /// <summary>Hava aracı pilotu ya da kule nişancısı: ek alanlar da gönderilir (web/arac.js ek).</summary>
        public bool Pilot, KuleNisancisi;
        /// <summary>Hava aracının burun açısı (derece, yukarı artı) ve yatışı (Unity z açısı, derece).</summary>
        public float AracEgim, AracYatis;
        /// <summary>Kule yönü (Unity y açısı, derece) ve namlu yüksekliği (derece, yukarı artı).</summary>
        public float KuleYonu, KuleEgim;
        /// <summary>Rotor hızı 0-1.</summary>
        public float Rotor;
    }

    /// <summary>Paketin web eksenlerindeki ham değerleri; bayt düzeni buradan yazılır.</summary>
    public struct WebDurum
    {
        public int Ds, Bayrak, Klip, Silah, Atis, Arac, Durbun;
        public double X, Y, Z, Yaw, Pitch, Leg, Sarjor, SurHiz;
        public bool SarjorVar, SarjorBos, Bomba;
        /// <summary>Ek: 29 baytlık paket (pilot ya da kule nişancısı).</summary>
        public bool Ek, Pilot;
        public int Lean;
        public double Pi, Ro, KuleYaw, KulePitch, Rot, Hiz;
    }

    /// <summary>Konum paketleri: gönderilen 22/29 bayt ve gelen anlık görüntü (web/mac.js gonder ve ikili, sunucu/mac.js konum ve anlik).</summary>
    public static class MacPaket
    {
        public const int Kisa = 22, Uzun = 29;
        const double Tur = 6.28319; // web'deki yuvarlak değer: baytlar aynı çıksın

        static void I8(byte[] b, int o, double v) => b[o] = unchecked((byte)(sbyte)(int)AgArac.Kistir(AgArac.Yuvarla(v), -127, 127));
        static void I16(byte[] b, int o, int v) { b[o] = (byte)v; b[o + 1] = (byte)(v >> 8); }
        static double Mod(double v) => (v % Tur + Tur) % Tur;

        public static WebDurum Cevir(in YerelDurum d)
        {
            var p = WebKoordinat.Nokta(d.Konum);
            bool sof = d.Arac >= 0 && d.Surucu;
            return new WebDurum
            {
                Ds = (int)d.Yer,
                Bayrak = (d.Lamba ? 1 : 0) | (d.Nisan ? 2 : 0) | (d.Parasut ? 4 : 0) | (d.GeceGorusu ? 8 : 0) | (d.Susturucu ? 16 : 0) | (d.SilahSirtta ? 32 : 0) | (d.BicakElde ? 64 : 0) | (d.YumrukModu ? 128 : 0),
                X = p.x, Y = p.y, Z = p.z, Yaw = WebKoordinat.WebYon(d.Yon) - (sof ? 0 : Math.PI), Pitch = d.Egim * Mathf.Deg2Rad, Leg = WebKoordinat.WebYon(Mathf.DeltaAngle(0, d.BacakYonu)),
                Klip = sof ? SurucuKlip : d.Klip, Silah = d.Silah, Atis = d.AtisSayisi, SarjorVar = d.SarjorSuruyor, Sarjor = d.SarjorIlerleme, SarjorBos = d.SarjorBostu,
                Arac = d.Arac, SurHiz = sof ? d.AracHizi : 0, Durbun = d.Durbun, Bomba = d.BombaElde, Lean = d.Egilme, Ek = d.Arac >= 0 && (d.Pilot || d.KuleNisancisi), Pilot = d.Arac >= 0 && d.Pilot,
                Pi = d.AracEgim * Mathf.Deg2Rad, Ro = WebKoordinat.WebYon(Mathf.DeltaAngle(0, d.AracYatis)), KuleYaw = WebKoordinat.WebYon(d.KuleYonu), KulePitch = d.KuleEgim * Mathf.Deg2Rad, Rot = d.Rotor, Hiz = d.AracHizi
            };
        }
        static readonly int SurucuKlip = AgTablo.KlipNo("Vehicle_Driver");

        /// <returns>Gönderilecek bayt sayısı: 22 ya da 29.</returns>
        public static int Yaz(byte[] b, in WebDurum d)
        {
            b[0] = 2;
            b[1] = (byte)d.Ds;
            b[2] = (byte)d.Bayrak;
            int X = (int)AgArac.Yuvarla(d.X * 20), Z = (int)AgArac.Yuvarla(d.Z * 20);
            I16(b, 3, X);
            I16(b, 5, (int)AgArac.Yuvarla(AgArac.Kistir(d.Y, -50, 1600) * 20));
            I16(b, 7, Z);
            I16(b, 9, (int)AgArac.Yuvarla(Mod(d.Yaw) / Tur * 65535));
            I8(b, 11, d.Pitch * 80);
            b[12] = (byte)Math.Max(0, d.Klip);
            I8(b, 13, d.Leg * 70);
            b[14] = (byte)(d.Silah & 255);
            b[15] = (byte)(d.Atis & 255);
            b[16] = d.SarjorVar ? (byte)((int)AgArac.Kistir(AgArac.Yuvarla(d.Sarjor * 255), 2, 255) & 254 | (d.SarjorBos ? 1 : 0)) : (byte)0;
            b[17] = (byte)(d.Arac >= 0 ? d.Arac : 255);
            I8(b, 18, d.SurHiz * 4);
            b[19] = (byte)(d.Durbun | 128 | (d.Bomba ? 16 : 0) | (d.Lean > 0 ? 32 : d.Lean < 0 ? 64 : 0));
            b[20] = (byte)(X >> 16 & 15 | (Z >> 16 & 15) << 4);
            b[21] = 51; // hareket tablosunun sürümü
            for (int i = 22; i < Uzun; i++) b[i] = 0;
            if (!d.Ek) return Kisa;
            I8(b, 21, d.Pi * 80);
            I8(b, 22, d.Ro * 80);
            I16(b, 23, (int)AgArac.Yuvarla(Mod(d.KuleYaw) / Tur * 65535));
            I8(b, 25, d.KulePitch * 80);
            b[26] = (byte)(int)AgArac.Kistir(AgArac.Yuvarla(d.Rot * 255), 0, 255);
            I16(b, 27, (int)AgArac.Kistir(AgArac.Yuvarla(d.Hiz * 50), -32000, 32000));
            return Uzun;
        }

        // ---------------------------------------------------------------- okuma
        internal static int U16(byte[] b, int o) => b[o] | b[o + 1] << 8;
        internal static int S16(byte[] b, int o) => (short)(b[o] | b[o + 1] << 8);
        internal static int S8(byte[] b, int o) => (sbyte)b[o];
        internal static uint U32(byte[] b, int o) => (uint)(b[o] | b[o + 1] << 8 | b[o + 2] << 16 | b[o + 3] << 24);
        /// <summary>20 bitlik konum: 8 km'lik harita sığar.</summary>
        internal static double S20(byte[] b, int o, int h) => (h << 28 >> 12 | U16(b, o)) / 20.0;
        internal static double Aci(byte[] b, int o) => U16(b, o) / 65535.0 * Tur;
        internal static float F32(byte[] b, int o)
        {
            if (BitConverter.IsLittleEndian) return BitConverter.ToSingle(b, o);
            return BitConverter.ToSingle(new[] { b[o + 3], b[o + 2], b[o + 1], b[o] }, 0);
        }
    }
}
