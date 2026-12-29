using System.Collections.Generic;
using NUnit.Framework;
using SonCephe.Web.Hareket;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Web'den taşınan hareket: oyuncunun istediği davranışlar, paylaşım kodları, kurulan Animator ve Unity fiziğiyle zemin/duvar.</summary>
    public class WebHareketTestleri
    {
        sealed class Olay : IHareketOlay { public void Ses(string ad, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { } }
        static OyuncuMantigi Yeni() { var o = new OyuncuMantigi(new KutuDunyasi(), new Olay(), new HareketGovde()); o.Sifirla(0, 0, 0, 0); return o; }

        [Test]
        public void Comelikken_HerYoneVeDepar_AyagaKalkmaz()
        {
            var o = Yeni(); o.DurusDugmesi(1); double t = 0; for (int i = 0; i < 480; i++) { t += 1 / 60.0; double a = i * .05; o.Kare(1 / 60.0, t, new OyuncuGirdi { cubukX = System.Math.Sin(a), cubukY = System.Math.Cos(a), depar = i % 120 > 40, bos = true }); Assert.AreEqual(1, o.p.durus, "kare " + i); }
            Assert.Greater(o.yuruyus.durus.com, .99);
        }

        [Test]
        public void Surunurken_Depar_YerdeKalirVeHizlanir()
        {
            var o = Yeni(); o.DurusDugmesi(2); double t = 0; void K(int n, bool d) { for (int i = 0; i < n; i++) { t += 1 / 60.0; o.Kare(1 / 60.0, t, new OyuncuGirdi { cubukY = 1, depar = d, bos = true }); Assert.AreEqual(2, o.p.durus); } }
            K(180, false); double v = o.p.hiz; K(90, true); Assert.Greater(o.p.hiz, v * 1.3);
        }

        [Test]
        public void Ayarlar_WebBicimindeGidipGelir()
        {
            var a = new KontrolAyari { aimMode = "karma", gyroMode = "her" }; a.hassas.sx[9, 0] = 61; a.duzen.Ac(); a.duzen.Tasi("bFire", 400, 200, 844, 390); a.duzen.Kaydet(); var b = new KontrolAyari(); b.Oku(a.Yaz()); Assert.AreEqual(a.Yaz(), b.Yaz());
            var c = new KontrolAyari(); Assert.IsTrue(c.HassasKoduYukle(a.HassasKodu())); Assert.AreEqual(61, c.hassas.sx[9, 0], .01);
        }

        [Test]
        public void UnityFizigi_ZeminVeDuvar()
        {
            var k = GameObject.CreatePrimitive(PrimitiveType.Cube); var d = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                k.transform.position = new Vector3(500f, 499.5f, 500f); k.transform.localScale = new Vector3(20f, 1f, 20f); d.transform.position = new Vector3(502f, 501.5f, 500f); d.transform.localScale = new Vector3(1f, 3f, 20f); Physics.SyncTransforms();
                var f = new FizikDunyasi(); Assert.AreEqual(500, f.Zemin(-500, 500, 500.1), .01); var p = new Nokta(-501.35, 500, 500); f.Carp(p, .3, 500, 1.62); Assert.AreEqual(-501.2, p.x, .02, "duvar gövdeyi 30 cm açıkta tutar"); Assert.AreEqual(500, p.z, .001);
                var L = new List<HareketKutu>(); f.Kutular(-501, 500, 2, L); Assert.IsTrue(L.Exists(x => System.Math.Abs(x.h - 503) < .01 && System.Math.Abs(x.x1 + 501.5) < .01));
            }
            finally { Object.DestroyImmediate(k); Object.DestroyImmediate(d); }
        }

        [Test]
        public void Denetleyici_ButunDurumlarVeKlipler()
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(HareketAdlari.Denetleyici); if (c == null) Assert.Ignore("Denetleyici henüz kurulmadı (Son Cephe kurulumu çalıştırılmalı)"); Assert.AreEqual(3, c.layers.Length);
            var D = new HashSet<string>[3]; for (int i = 0; i < 3; i++) { D[i] = new HashSet<string>(); foreach (var s in c.layers[i].stateMachine.states) { D[i].Add(s.state.name); if (s.state.name != HareketAdlari.Bos) Assert.IsNotNull(s.state.motion, s.state.name); } }
            foreach (var s in new[] { HareketAdlari.Yer, HareketAdlari.Surun, HareketAdlari.ZipCokus, HareketAdlari.ZipUcus, HareketAdlari.Dusme, HareketAdlari.Yuzme, HareketAdlari.Dusus, HareketAdlari.Parasut, HareketAdlari.Merdiven }) Assert.IsTrue(D[0].Contains(s), s);
            foreach (var g in HareketAdlari.Zamanli) for (int i = 2; i < g.Length; i++) Assert.IsTrue(D[0].Contains(g[i]), g[i]); foreach (var g in HareketAdlari.Serbest) for (int i = 1; i < g.Length; i++) Assert.IsTrue(D[0].Contains(g[i]), g[i]); foreach (var g in HareketAdlari.Eylemler) for (int i = 1; i < g.Length; i++) Assert.IsTrue(D[2].Contains(g[i]), g[i]);
            foreach (var a in HareketAdlari.SilahAile) { Assert.IsTrue(D[1].Contains(a) && D[1].Contains(a + HareketAdlari.SilahYat), a); foreach (var i in HareketAdlari.SilahIs) Assert.IsTrue(D[1].Contains(a + "_" + i) || a == "fuze" && i == "Incele", a + "_" + i); }
        }
    }
}
