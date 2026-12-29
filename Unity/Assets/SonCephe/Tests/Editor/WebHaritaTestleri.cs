using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SonCephe.Map;
using SonCephe.Web.Harita;

namespace SonCephe.Tests
{
    /// <summary>Web'den aktarılan haritaların paketleri: açılıyor mu, doğma yerleri boşta mı, akış paketlerinin istediği malzemeler var mı.</summary>
    public class WebHaritaTestleri
    {
        const string Veri = "Assets/SonCephe/Art/Web/Veri/";
        static HaritaPaketi Al(string ad) => new HaritaPaketi(File.ReadAllBytes(Veri + ad + ".bytes"));

        [TestCase("ambar")] [TestCase("arena")] [TestCase("egitim")] [TestCase("canakkale")] [TestCase("ada")]
        public void CarpismaKurulur(string ad)
        {
            var p = Al("harita_" + ad); var c = new HaritaCarpisma(p); int n = 0;
            foreach (string k in new[] { "inis", "ganimet" }) foreach (var o in p.L(k)) { var q = HaritaPaketi.Dizi(o); if (q.Length > 2 && k == "ganimet") continue; double y = c.Yer(q[0], q[1]); Assert.IsTrue(y > -20 && y < 400, $"{ad} {k} ({q[0]}, {q[1]}): yer {y}"); Assert.GreaterOrEqual(c.Zemin(q[0], q[1], y + .1), y - .01); n++; }
            foreach (var t in p.L("dogus")) foreach (var o in SCJson.L(t)) { var q = HaritaPaketi.Dizi(o); double y = c.Yer(q[0], q[1]); Assert.Greater(c.Tavan(q[0], q[1], y + .1), y + 1.7, $"{ad}: doğma yeri ({q[0]}, {q[1]}) üstü kapalı"); n++; }
            Assert.Greater(n, 0);
        }

        [TestCase("canakkale")] [TestCase("ada")]
        public void AkisPaketlerininMalzemeleriVar(string ad)
        {
            var m = SCJson.O(SCJson.Parse(File.ReadAllText(Veri + "harita_malzeme_" + ad + ".json"))); var L = new List<string> { "harita_" + ad + "_nesne" }; foreach (string f in Directory.GetFiles(Veri, "harita_" + ad + "_e*_*.bytes")) L.Add(Path.GetFileNameWithoutExtension(f));
            foreach (string f in L) foreach (var o in Al(f).L("mal")) Assert.IsTrue(m.ContainsKey(SCJson.S(o)), f + ": malzeme yok: " + SCJson.S(o));
            foreach (string k in new[] { "arazi", "arazi_uzak", "gok", "bolge" }) Assert.IsTrue(m.ContainsKey(k), ad + ": " + k);
        }
    }
}
