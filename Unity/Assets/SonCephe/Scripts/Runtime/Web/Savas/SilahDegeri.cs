using System;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Silahın eklentilerle birlikte geçerli değerleri (web/canta.js silahDegeri).</summary>
    public sealed class SilahDegeri
    {
        public SilahBilgi Bilgi;
        public int Sarjor;
        public double Tepme, Sacilma, Dolum;
        /// <summary>Namlu eki: "", susturucu, telafi, alev.</summary>
        public string Namlu = "";
        /// <summary>Eklentilerin tepmeye etkisi (web/game.js tepEk).</summary>
        public double TepmeOrani => Tepme / Tam(Bilgi.geriTepme == 0 ? 1 : Bilgi.geriTepme);

        /// <summary>JSON'dan float okunan sayının yazıldığı onluk değeri: web'in double hesabıyla aynı sonuç çıkar.</summary>
        public static double Tam(float f) => Math.Round((double)f, 6);

        /// <param name="ek">ek(yuva): o yuvadaki eklentinin kimliği ya da null; null verilirse eklentisiz.</param>
        public static SilahDegeri Hesapla(SilahBilgi g, Func<string, string> ek)
        {
            var v = new SilahDegeri { Bilgi = g, Sarjor = g.sarjor, Dolum = g.dolum > 0 ? Tam(g.dolum) : 2.2 };
            double k = g.geriTepme == 0 ? 1 : Tam(g.geriTepme), s = Tam(g.sacilma);
            string na = ek != null ? ek("namlu") : null, ka = ek != null ? ek("kabza") : null, di = ek != null ? ek("dipcik") : null, sa = ek != null ? ek("sarjor") : null;
            v.Namlu = na ?? "";
            if (na == "telafi") k *= .78;
            if (na == "susturucu") k *= .95;
            if (na == "alev") s *= .9;
            if (ka == "dikey") k *= .85;
            if (ka == "acili") s *= .88;
            if (!string.IsNullOrEmpty(di)) { k *= .9; s *= .9; }
            if (sa == "genis") v.Sarjor = (int)Math.Floor(g.sarjor * 4 / 3.0 + .5);
            if (sa == "hizli") v.Dolum *= .7;
            v.Tepme = k; v.Sacilma = s;
            return v;
        }
    }
}
