using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Veri/bekleme.json: bekleme alanının çarpışma kutuları, silah masaları ve haritaların uçak hızı (Tools/Aktarim/is_bekleme.mjs, giris.js). Web ekseni, alanın ortasına göre.</summary>
    public static class BeklemeVeri
    {
        public struct Kutu { public double x0, x1, y0, h, z0, z1; public string malzeme; } public struct Masa { public string silah; public double x, z; } public struct Model { public string ad; public double x, z, yon; }
        public static readonly List<Kutu> Kutular = new List<Kutu>(); public static readonly List<Masa> Masalar = new List<Masa>(); public static readonly List<Model> Modeller = new List<Model>(); static readonly Dictionary<string, double> s_Hiz = new Dictionary<string, double>();
        public static double X { get; private set; } public static double Z { get; private set; } = 6000; public static double Sure { get; private set; } = UcusHesap.Bekle; public static double MasaY { get; private set; } = .82;
        public static bool Hazir { get; private set; } static Task s_Is;
        /// <summary>Bundan ötesi bekleme alanıdır (game.js BEK_Z).</summary>
        public const double SinirZ = 5000;
#if UNITY_5_3_OR_NEWER
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/bekleme"); if (t != null) Kur(t); else s_Is = null; }
#endif
        static double D(object o) => o == null ? 0 : Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
        public static void Kur(string json)
        {
            Kutular.Clear(); Masalar.Clear(); Modeller.Clear(); s_Hiz.Clear(); var d = SCJson.O(SCJson.Parse(json)); var a = SCJson.L(SCJson.Get(d, "alan")); X = D(a[0]); Z = D(a[1]); Sure = D(SCJson.Get(d, "bekleSn")); MasaY = D(SCJson.Get(d, "masaY"));
            foreach (var o in SCJson.L(SCJson.Get(d, "kutular"))) { var k = SCJson.L(o); Kutular.Add(new Kutu { x0 = D(k[0]), x1 = D(k[1]), y0 = D(k[2]), h = D(k[3]), z0 = D(k[4]), z1 = D(k[5]), malzeme = SCJson.S(k[6]) }); }
            foreach (var o in SCJson.L(SCJson.Get(d, "masalar"))) { var k = SCJson.L(o); Masalar.Add(new Masa { silah = SCJson.S(k[0]), x = D(k[1]), z = D(k[2]) }); }
            foreach (var o in SCJson.L(SCJson.Get(d, "modeller"))) { var k = SCJson.O(o); Modeller.Add(new Model { ad = SCJson.S(SCJson.Get(k, "ad")), x = D(SCJson.Get(k, "x")), z = D(SCJson.Get(k, "z")), yon = D(SCJson.Get(k, "yon")) }); }
            foreach (var kv in SCJson.O(SCJson.Get(d, "ucakHizi"))) s_Hiz[kv.Key] = D(kv.Value); Hazir = true;
        }
        /// <summary>Haritanın uçak hızı (m/sn); tabloda yoksa 58.</summary>
        public static double UcakHizi(string harita) => harita != null && s_Hiz.TryGetValue(harita, out double h) ? h : UcusHesap.OlaganHiz;
    }

    /// <summary>Haritanın dünyası + haritadan uzaktaki bekleme alanı: z &gt; 5000 alanın kutularından, gerisi asıl dünyadan sorulur. OyuncuHareket.Kur'a verilir.</summary>
    public sealed class BeklemeDunyasi : IHareketDunyasi
    {
        public readonly IHareketDunyasi asil; readonly KutuDunyasi _k = new KutuDunyasi();
        public BeklemeDunyasi(IHareketDunyasi a) { asil = a; foreach (var b in BeklemeVeri.Kutular) _k.Ekle(new HareketKutu { x0 = BeklemeVeri.X + b.x0, x1 = BeklemeVeri.X + b.x1, z0 = BeklemeVeri.Z + b.z0, z1 = BeklemeVeri.Z + b.z1, y0 = double.NaN, h = b.h }); }
        IHareketDunyasi D(double z) => z > BeklemeVeri.SinirZ ? _k : asil;
        public double Zemin(double x, double z, double y) => D(z).Zemin(x, z, y); public void Carp(Nokta p, double r, double y, double boy) => D(p.z).Carp(p, r, y, boy); public double Tavan(double x, double z, double y) => D(z).Tavan(x, z, y); public double ZiplaTavan(double x, double z, double y) => D(z).ZiplaTavan(x, z, y);
        public double Derin(double x, double z) => D(z).Derin(x, z); public void Kenar(Nokta p, Nokta once, double dt) => D(p.z).Kenar(p, once, dt); public void Alti(Nokta p, double boy, Nokta once) => D(p.z).Alti(p, boy, once); public bool AltiDar(double x, double y, double z, double boy) => D(z).AltiDar(x, y, z, boy); public void Siper(Nokta p, double r, double y) => D(p.z).Siper(p, r, y); public void Kutular(double x, double z, double r, List<HareketKutu> L) => D(z).Kutular(x, z, r, L);
    }
}
