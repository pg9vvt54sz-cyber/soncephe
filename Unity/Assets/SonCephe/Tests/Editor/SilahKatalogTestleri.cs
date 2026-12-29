using System.Collections.Generic;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Web.Arac;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Web'den aktarılan silah, araç, eşya ve ses içeriği: tablolar, dosyalar, içe aktarılmış malzemeler.</summary>
    public class SilahKatalogTestleri
    {
        const string KOK = SCPaths.Root + "/Art/Web";

        [Test]
        public void KatalogdakiHerKaydinDosyasiVar()
        {
            var l = new List<string>(); WebKatalogKontrol.Hepsi(KOK, l);
            Assert.That(l, Is.Empty, string.Join("\n", l));
        }

        [Test]
        public void ModellerinMalzemesiSaglam()
        {
            foreach (var k in new[] { "Silah", "Arac", "Esya", "Desen" })
                foreach (var g in AssetDatabase.FindAssets("t:GameObject", new[] { KOK + "/" + k }))
                {
                    string y = AssetDatabase.GUIDToAssetPath(g); var p = AssetDatabase.LoadAssetAtPath<GameObject>(y); Assert.That(p, Is.Not.Null, y);
                    foreach (var r in p.GetComponentsInChildren<Renderer>(true)) foreach (var m in r.sharedMaterials) { Assert.That(m, Is.Not.Null, y + " → " + r.name); Assert.That(m.shader.name, Does.Not.Contain("InternalError"), y + " → " + m.name); }
                }
        }

        [Test]
        public void BilinenDegerler()
        {
            WebKatalogKontrol.Hepsi(KOK, new List<string>());
            Assert.That(SilahVeri.Bul("M416"), Is.Not.Null); Assert.That(SilahVeri.Bul("KSR29"), Is.Null, "kaldırılan silah geri gelmemeli");
            Assert.That(AracVeri.Bul("KucukUcak").Modeli, Is.False); Assert.That(AracVeri.Bul("TaksiSpor"), Is.Null, "kaldırılan araç geri gelmemeli");
            Assert.That(SesKurallari.GrupSes(0, 1f, .5f, .5f, false), Is.EqualTo(.25f)); Assert.That(SesVeri.Bul("fon_canakkale"), Is.Not.Null);
        }
    }
}
