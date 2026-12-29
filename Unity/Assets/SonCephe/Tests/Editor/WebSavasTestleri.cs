using System.IO;
using NUnit.Framework;
using SonCephe.Web.Esya;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Savaşın Unity'de denetlenebilen kısmı: malzemeler ve gölgelendiriciler, çanta kaydı, zırh. Sayıların web'le karşılaştırması Tools/Derleme/mantik/SavasTesti.cs'tedir.</summary>
    public class WebSavasTestleri
    {
        const string Kok = "Assets/SonCephe/Art/Web/";
        [OneTimeSetUp]
        public void Veri() { SilahVeri.Kur(File.ReadAllText(Kok + "Veri/silahlar.json")); EsyaVeri.Kur(File.ReadAllText(Kok + "Veri/esyalar.json"), File.ReadAllText(Kok + "Veri/esya_yer.json")); }

        [Test]
        public void EfektMalzemeleri_GolgelendiricisiVarVeDestekleniyor()
        {
            var L = Directory.GetFiles(Kok + "Efekt", "*.mat"); Assert.Greater(L.Length, 10);
            foreach (var y in L) { var m = AssetDatabase.LoadAssetAtPath<Material>(y.Replace('\\', '/')); Assert.IsTrue(m != null, y); Assert.IsTrue(m.shader != null && m.shader.isSupported, y + ": " + (m.shader != null ? m.shader.name : "gölgelendirici yok")); Assert.IsFalse(ShaderUtil.ShaderHasError(m.shader), m.shader.name); }
        }

        [Test]
        public void Canta_KaydedilipYuklenince_Aynidir()
        {
            var c = new SavasCantasi(); c.Basla(EsyaVeri.Baslangic, EsyaVeri.Kapasite(""), "M416", "Kar98", "M1911"); c.DurbunTak("Kar98", "x6"); string a = c.Elde; var k = c.Kaydet(); var d = new SavasCantasi(); d.Basla(null, 999); d.Yukle(k);
            Assert.AreEqual(a, d.Elde); CollectionAssert.AreEqual(c.Yuva, d.Yuva); Assert.AreEqual(c.MermiAl("M416").sarjor, d.MermiAl("M416").sarjor); Assert.AreEqual(c.AnaDurbun("Kar98"), d.AnaDurbun("Kar98")); Assert.AreEqual(c.Esya.Al("bandaj"), d.Esya.Al("bandaj"));
        }

        [Test]
        public void Zirh_HasariKeser_AwmTekMermiOldurur()
        {
            var u = new CanDurumu { Can = 100, Yelek = 50 }; HasarHesabi.Uygula(ref u, 30, "mermi", false, "M416"); Assert.AreEqual(85, u.Can, .01); Assert.AreEqual(35, u.Yelek, .01); HasarHesabi.Uygula(ref u, 60, "mermi", false, "AWM"); Assert.AreEqual(0, u.Can, .01);
        }
    }
}
