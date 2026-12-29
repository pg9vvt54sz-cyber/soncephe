using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Web.Oyun;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Uygulama akışı ve oyun sahneleri (Edit Mode). Akışın sunucuya karşı sınaması: Tools/Derleme/mantik/AkisTesti.cs.</summary>
    public class WebOyunTestleri
    {
        sealed class Isler : IAkisIsleri
        {
            public readonly List<string> iz = new List<string>(); public int nesil; public long KayitliMac { get; set; }
            public void KapiAc(string y) => iz.Add("kapi"); public void LobiAc(string y) => iz.Add("lobi"); public void SahneKur(int n, bool e) { nesil = n; iz.Add(e ? "egitim" : "mac"); } public void OyunBasladi() => iz.Add("oyun"); public void HataGoster(string y) => iz.Add("hata"); public void MacBirak() => iz.Add("birak"); public void MacaDon() => iz.Add("don");
        }

        [Test]
        public void SunucusuzEgitimAcilirVeGiriseDoner()
        {
            var i = new Isler(); var m = new AkisMakinesi(i); Assert.IsFalse(m.EgitimIste()); m.HazirlikBitti(); Assert.IsTrue(m.EgitimIste()); m.Kuruldu(i.nesil, null); Assert.AreEqual(AkisHali.Oyun, m.Hal); m.LobiyeDon(null); Assert.AreEqual(AkisHali.Kapi, m.Hal); CollectionAssert.AreEqual(new[] { "kapi", "egitim", "oyun", "kapi" }, i.iz);
        }
        [Test]
        public void GecGelenKurulumSonucuYokSayilir()
        {
            var i = new Isler(); var m = new AkisMakinesi(i); m.HazirlikBitti(); m.OturumAcildi(); m.MacBasladi(9, false); int eski = i.nesil; Assert.AreEqual(9, i.KayitliMac); m.LobiyeDon(null); m.EgitimIste(); m.Kuruldu(eski, null); Assert.AreEqual(AkisHali.Yukleme, m.Hal); m.Kuruldu(i.nesil, "x"); Assert.AreEqual(AkisHali.Hata, m.Hal); m.TekrarDene(); m.Kuruldu(i.nesil, null); Assert.AreEqual(AkisHali.Oyun, m.Hal); Assert.AreEqual(0, i.KayitliMac);
        }
        [Test]
        public void DerlemeListesiAcilisIleBaslar()
        {
            if (OyunSahneKurulumu.Eksik) Assert.Ignore("oyun sahneleri üretilmemiş (SCSetup)"); OyunSahneKurulumu.Listele(); var L = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(); Assert.AreEqual(OyunSahneKurulumu.IlkSahne, L[0]); foreach (var y in SCOyunAyar.Sahneler) CollectionAssert.Contains(L, y);
        }
        [Test]
        public void SahnelerEksiksiz()
        {
            if (OyunSahneKurulumu.Eksik) Assert.Ignore("oyun sahneleri üretilmemiş (SCSetup)"); foreach (var y in SCOyunAyar.Sahneler) { var s = EditorSceneManager.OpenScene(y, OpenSceneMode.Single); int k = 0; foreach (var g in s.GetRootGameObjects()) foreach (var t in g.GetComponentsInChildren<Transform>(true)) { Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject), Path.GetFileName(y) + " → " + t.name); if (t.GetComponent<Camera>() != null) k++; } Assert.AreEqual(1, k, y + ": kamera"); }
        }
    }
}
