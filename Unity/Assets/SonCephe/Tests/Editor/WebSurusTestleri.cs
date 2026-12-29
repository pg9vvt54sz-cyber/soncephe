using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Sürüş ve atlayış: oyuncunun istediği davranışlar. Web ile kare kare karşılaştırma Tools/Derleme/mantik (SurusTesti, UcusTesti) içindedir.</summary>
    public class WebSurusTestleri
    {
        sealed class Yer : ISurusDunyasi
        {
            public Func<double, double, double> y = (x, z) => 0; public List<SurusTasi> tas = new List<SurusTasi>(); public double Zemin(double x, double z, double u) => y(x, z); public double KutuUstu(double x, double z, double u) => -99; public void Carp(Nokta p, double r, double u, AracDurum h) { } public void Taslar(double x, double z, double r, List<SurusTasi> L) { foreach (var t in tas) L.Add(t); }
            public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en) => en; public double Derin(double x, double z) => 0; public double SinirX => 2000; public double SinirZ => 2000; public double Disari(double x, double z) => -1000; public bool Icte(Nokta p) => false;
        }
        static string Metin(string a) => File.ReadAllText("Assets/SonCephe/Art/Web/Veri/" + a + ".json");
        [OneTimeSetUp] public void Kur() { AracVeri.Kur(Metin("araclar")); SurusVeri.Kur(Metin("surus")); BeklemeVeri.Kur(Metin("bekleme")); }
        static AracDurum Arac(string ad, Yer y) { var v = new AracDurum(); v.Kur(ad, null); v.Sifirla(0, y.y(0, 0), 0, 0); return v; }
        static void Sur(KaraSurus k, AracDurum v, SurusGirdi g, double sn) { for (int i = 0; i < sn * 60; i++) { k.simdi += 1000 / 60.0; k.Sur(v, 1 / 60.0, g, true); } }

        [Test]
        public void KaraAraci_Hizlanir_ElFreniyleDurur()
        {
            var y = new Yer(); var v = Arac("Toros", y); var k = new KaraSurus(y); Sur(k, v, new SurusGirdi(0, 1, false), 5); double h = Math.Abs(v.speed); Assert.Greater(h, 10); Sur(k, v, new SurusGirdi(0, 0, true), 6); Assert.Less(Math.Abs(v.speed), .5);
        }

        [Test]
        public void KaraAraci_Yamacta_Devrilmez([Values("Toros", "Uaz", "ZirhliArac", "Motosiklet")] string ad)
        {
            var y = new Yer { y = (x, z) => 3 * Math.Sin(x * .09) + 3 * Math.Sin(z * .07) }; var v = Arac(ad, y); var k = new KaraSurus(y); for (int i = 0; i < 40; i++) { Sur(k, v, new SurusGirdi(i % 3 - 1, 1, i % 5 == 0), .5); Assert.Less(Math.Abs(v.zx), 1.1); Assert.Less(Math.Abs(v.zz), 1.1); Assert.Less(Math.Abs(v.pos.y - y.y(v.pos.x, v.pos.z)), 3); }
        }

        [Test]
        public void YakitBitince_AracDurur() { var y = new Yer(); var v = Arac("Toros", y); var k = new KaraSurus(y); v.yakit = .2; Sur(k, v, new SurusGirdi(0, 1, false), 25); Assert.LessOrEqual(v.yakit, 0); Assert.Less(Math.Abs(v.speed), 2); }

        [Test]
        public void Ucak_HaritayiGecer_KapiAltinciSaniyedeAcilir()
        {
            var r = new System.Random(5); for (int i = 0; i < 50; i++) { var u = new UcusHesap(UcusHesap.Rota(2048, 2048, r.NextDouble), 92); var p = new Nokta(); u.Konum(UcusHesap.Atla, p); Assert.AreEqual(u.r[0], p.x, 1e-6); u.Konum(u.oto, p); Assert.LessOrEqual(Math.Max(Math.Abs(p.x), Math.Abs(p.z)), 2048.01); Assert.AreEqual(1500, p.y, 1e-9); Assert.Greater(u.r[3], 2048); }
        }

        [Test]
        public void Dususte_Parasut88MetredeAcilir_YumusakIner()
        {
            var m = new OyuncuMantigi(new KutuDunyasi(), new Olay(), new HareketGovde()); m.Sifirla(0, 700, 0, 0); m.HavayaBirak(10, -6, 0); double t = 0, ac = 0; m.KanatAcildi += () => ac = m.p.pos.y; double son = 0; while (m.hal == HareketHali.Hava && t < 200) { t += 1 / 60.0; son = -m.dusus; m.Kare(1 / 60.0, t, new OyuncuGirdi { cubukY = t < 5 ? 1 : 0 }); } Assert.That(ac, Is.InRange(84, 88.01)); Assert.Less(son, 4); Assert.AreEqual(0, m.p.pos.y, 1e-6);
        }
        sealed class Olay : IHareketOlay { public void Ses(string ad, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { } }

        [Test]
        public void BeklemeAlani_KutulariYurumeyiDurdurur_HaritaninGerisiniBozmaz()
        {
            var a = new KutuDunyasi { taban = (x, z) => 12 }; var d = new BeklemeDunyasi(a); Assert.AreEqual(12, d.Zemin(0, 0, 13)); Assert.AreEqual(0, d.Zemin(BeklemeVeri.X, BeklemeVeri.Z, 1)); var p = new Nokta(BeklemeVeri.X + 43.7, 0, BeklemeVeri.Z); d.Carp(p, .4, 0, 0); Assert.Less(p.x - BeklemeVeri.X, 43.5);
        }

        [Test]
        public void HavanVeObusModelleri_Parcalari_Bulunur() { var L = new List<string>(); foreach (var m in typeof(SCWebSurusDenetim).GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)) if (m.IsDefined(typeof(WebDenetimAttribute), false)) m.Invoke(null, new object[] { L }); Assert.IsEmpty(L, string.Join("\n", L)); }
    }
}
