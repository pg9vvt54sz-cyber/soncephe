using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Arac;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>Veri/surus.json: sürüşün modelden ölçülen sayıları. Önce AracVeri, sonra SurusVeri yüklenir. Elle değiştirilmez (Tools/Aktarim/is_surus.mjs).</summary>
    public static class SurusVeri
    {
        static readonly Dictionary<string, SurusOlcu> s_O = new Dictionary<string, SurusOlcu>(); static Task s_Is;
        public static bool Hazir { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { await AracVeri.Yukle(); string t = await WebTablo.Metin("Veri/surus"); if (t != null) Kur(t); else s_Is = null; }
        public static SurusOlcu Bul(string id) => id != null && s_O.TryGetValue(id, out var o) ? o : null;

        public static void Kur(string json)
        {
            s_O.Clear();
            foreach (var kv in WebTablo.Alt(WebTablo.Coz(json), "araclar"))
            {
                var d = SCJson.O(kv.Value); var k = SCJson.O(SCJson.Get(d, "kule")); var b = AracVeri.Bul(kv.Key); double N(string a) => D(SCJson.Get(d, a));
                var o = new SurusOlcu { len = N("len"), wid = N("wid"), hgt = N("hgt"), hx = N("hx"), hz = N("hz"), taban = N("taban"), alt = N("alt"), isinY = N("isinY"), yb = N("yb"), yt = N("yt"), yuk = N("yuk"), kok = N("kok") > 0, olcek = b != null && b.olcek > 0 ? Tam(b.olcek) : 1, tek = Ikili(SCJson.Get(d, "tek")), yon = Dizi(SCJson.Get(d, "yon")) ?? Array.Empty<double>(), goz = Dizi(SCJson.Get(d, "goz")), gozA = Dizi(SCJson.Get(d, "gozA")), el = Ikili(SCJson.Get(d, "el")), one = N("one"), onF = SCJson.Get(d, "onF") == null ? double.NaN : N("onF"), yat = N("yat"), tavan = N("tavan") > 0, simitR = N("dR") };
                var g = Dizi(SCJson.Get(d, "gizli")) ?? Array.Empty<double>(); o.gizli = new bool[g.Length]; for (int i = 0; i < g.Length; i++) o.gizli[i] = g[i] > 0;
                if (k != null) { o.kuleTop = D(SCJson.Get(k, "top")) > 0; o.kuleDin = D(SCJson.Get(k, "din")); o.kuleG = Dizi(SCJson.Get(k, "G")); o.kuleP = Dizi(SCJson.Get(k, "P")); o.kuleUc = Dizi(SCJson.Get(k, "uc")); o.ucu = Ikili(SCJson.Get(k, "ucu")); }
                s_O[kv.Key] = o;
            }
            Hazir = true;
        }
        static double D(object o) => o == null ? 0 : Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
        /// <summary>Tablodaki tek duyarlıklı sayının yazıldığı onluk değer (5,2f → 5,2): web ile son basamağa kadar aynı hesap için.</summary>
        public static double Tam(float f) => (double)(decimal)f;
        static double[] Dizi(object o) { if (o == null) return null; var l = SCJson.L(o); var r = new double[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = D(l[i]); return r; }
        static double[][] Ikili(object o) { if (o == null) return Array.Empty<double[]>(); var l = SCJson.L(o); var r = new double[l.Count][]; for (int i = 0; i < r.Length; i++) r[i] = Dizi(l[i]); return r; }
    }
}
